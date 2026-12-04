using System;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>
    /// Boots the game: loads data and progress, builds the canvas, routes between screens,
    /// hosts modal panels and plays audio. Screens never talk to each other directly.
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        public static GameRoot I { get; private set; }
        public const float RefW = 1280, RefH = 720;
        public static Vector2 RefSize(bool portrait) => portrait ? new Vector2(RefH, RefW) : new Vector2(RefW, RefH);

        public Catalog Catalog { get; private set; }
        public Dictionary<string, Species> Species { get; private set; }
        public Journal Journal { get; set; }
        public GameScreen Current { get; private set; }
        public bool ModalOpen => modal;
        /// <summary>True while a screen-change wipe is running; screens ignore gameplay input and timers meanwhile.</summary>
        public bool Transitioning => curtain;
        public RectTransform Canvas { get; private set; }
        public bool Portrait => UIKit.Portrait;

        CanvasScaler scaler;
        RectTransform screenLayer, modalLayer, modal, modalSafe, curtainLayer, curtain;
        GameScreen pending;
        /// <summary>Tide-wave wipe between screens (off for reduced motion and for automated QA).</summary>
        public static bool Transitions = true;
        AudioSource music, ambience, sfx;
        /// <summary>What Esc / Android back does while a modal is open (defaults to closing it).</summary>
        public System.Action ModalEscape;
        /// <summary>Optional re-builder for the open modal when the screen rotates or switches compact layout.</summary>
        public System.Action RebuildModal;
        bool audioUnlocked, lastPortrait, layoutDirty, landscapeHintShown;
        const float MusicVolume = .22f;
        string trackKey; AudioClip pendingClip; float pendingAt, musicTarget = MusicVolume;
        Rect lastSafe;
        Vector2Int lastSize;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        void Awake()
        {
            I = this;
            Application.targetFrameRate = 60;
            Input.multiTouchEnabled = true;
            Catalog = JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("Data/catalog").text);
            Species = Catalog.creatures.ToDictionary(c => c.id);
            Journal = Journal.Read();
            Journal.found.RemoveAll(id => !Species.ContainsKey(id));
            Journal.seen.RemoveAll(id => !Species.ContainsKey(id));
            Journal.records.RemoveAll(r => System.Array.FindIndex(Catalog.stages, s => s.id == r.id) < 0);
            Tween.Reduced = Journal.still;
            UIKit.Portrait = lastPortrait = Screen.height > Screen.width;
            int css = Platform.ViewportCssMin();
            UIKit.Compact = css > 0 && css < 520;
            if (UIKit.Compact) Debug.Log("GETBEOL_COMPACT " + css);
            if (UIKit.Portrait) Debug.Log("GETBEOL_PORTRAIT " + Screen.width + "x" + Screen.height);

            var canvas = new GameObject("Game Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = RefSize(UIKit.Portrait);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            Canvas = (RectTransform)canvas.transform;
            screenLayer = UIKit.Node(Canvas, "Screens");
            modalLayer = UIKit.Node(Canvas, "Modals");
            curtainLayer = UIKit.Node(Canvas, "Transition");
            if (!FindAnyObjectByType<EventSystem>())
                new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));

            music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.volume = .22f; music.playOnAwake = false;
            ambience = gameObject.AddComponent<AudioSource>(); ambience.loop = true; ambience.volume = .32f; ambience.playOnAwake = false;
            ambience.clip = Resources.Load<AudioClip>("Audio/ambience");
            sfx = gameObject.AddComponent<AudioSource>(); sfx.volume = .34f; sfx.playOnAwake = false;
            UIKit.Click = () => Sound("tap", .55f);
            Show(new TitleScreen());
            if (UIKit.Portrait) StartCoroutine(Later(.65f, MaybeHintLandscape));
        }

        void Update()
        {
            FadeMusic();
            if (!audioUnlocked && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || Input.anyKeyDown)) { audioUnlocked = true; SyncMusic(); }
            if (Screen.safeArea != lastSafe || Screen.width != lastSize.x || Screen.height != lastSize.y) ApplySafeArea();
            if (Input.GetKeyDown(KeyCode.Escape) && modal) { var esc = ModalEscape; if (esc != null) esc(); else CloseModal(); }
            Current?.Tick(Time.unscaledDeltaTime);
        }

        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea; lastSize = new Vector2Int(Screen.width, Screen.height);
            if (Current != null) Fit(Current.Safe);
            if (modalSafe) Fit(modalSafe);
            RefreshResponsive();
        }

        /// <summary>Updates Portrait/Landscape reference resolution and phone compact scaling live on resize/rotation,
        /// rebuilding the current screen (and any open modal) in place without losing play progress.</summary>
        void RefreshResponsive()
        {
            bool portrait = Screen.height > Screen.width;
            int css = Platform.ViewportCssMin();
            bool compact = css > 0 ? css < 520 : UIKit.Compact;
            bool orientChanged = portrait != lastPortrait;
            bool compactChanged = compact != UIKit.Compact;
            if (!orientChanged && !compactChanged) return;
            lastPortrait = portrait;
            UIKit.Portrait = portrait;
            UIKit.Compact = compact;
            if (scaler) scaler.referenceResolution = RefSize(portrait);
            if (orientChanged) Debug.Log("GETBEOL_ORIENT " + (portrait ? "portrait" : "landscape") + " " + Screen.width + "x" + Screen.height);
            if (compactChanged) Debug.Log("GETBEOL_COMPACT " + (compact ? css.ToString() : "off"));
            if (curtain) { layoutDirty = true; return; }
            if (Current == null) return;
            layoutDirty = false;
            RebuildCurrent();
            if (portrait) MaybeHintLandscape();
        }

        /// <summary>Rebuilds the active screen (and reopens a rebuildable modal) for a new layout without losing state.</summary>
        public void RebuildCurrent()
        {
            if (Current == null) return;
            var reopen = modal ? RebuildModal : null;
            Current.BeforeRebuild();
            CloseModal();
            UIKit.Clear(screenLayer);
            Current.Root = UIKit.Node(screenLayer, Current.GetType().Name);
            Current.Safe = UIKit.Node(Current.Root, "Safe area");
            Current.Build();
            Current.Safe.SetAsLastSibling();
            Fit(Current.Safe);
            reopen?.Invoke();
        }

        void Fit(RectTransform safe)
        {
            if (!safe || Screen.width <= 0 || Screen.height <= 0) return;
            var r = Screen.safeArea;
            safe.anchorMin = new Vector2(r.xMin / Screen.width, r.yMin / Screen.height);
            safe.anchorMax = new Vector2(r.xMax / Screen.width, r.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        /// <summary>Replaces the current screen with a short fade.</summary>
        /// <summary>
        /// Moves to another screen. With transitions on, a tide wave sweeps in from the left, the screen is swapped
        /// while covered, and the wave rolls on to the right. A second request during the sweep replaces the first.
        /// </summary>
        public void Show(GameScreen next)
        {
            if (curtain) { pending = next; return; }   // a wipe is already running: it will show the latest request
            if (!Transitions || Tween.Reduced || Current == null) { ShowNow(next); return; }
            pending = next;
            CloseModal();
            // input is blocked from the first frame, not only once the wave reaches the pointer
            var blocker = UIKit.Img(curtainLayer, "white", Anchor.Fill, default, default, Color.clear);
            blocker.raycastTarget = true;
            float w = Canvas.rect.width, edge = 220;
            curtain = UIKit.Node(curtainLayer, "Tide wipe", Anchor.Left, Vector2.zero, new Vector2(w + edge * 2, Canvas.rect.height + 40)).Pivot(0, .5f);
            var band = UIKit.Img(curtain, "white", Anchor.Fill, default, default, Theme.Ocean);
            band.raycastTarget = true;   // swallow taps while the screen changes
            band.rectTransform.offsetMin = new Vector2(edge - 2, 0); band.rectTransform.offsetMax = new Vector2(-edge + 2, 0);
            UIKit.Img(curtain, "Kit/wave_edge", Anchor.Right, Vector2.zero, new Vector2(edge, Canvas.rect.height + 40)).Pivot(1, .5f);
            var trail = UIKit.Img(curtain, "Kit/wave_edge", Anchor.Left, Vector2.zero, new Vector2(edge, Canvas.rect.height + 40)).Pivot(0, .5f);
            trail.rectTransform.localScale = new Vector3(-1, 1, 1); trail.rectTransform.pivot = new Vector2(1, .5f);
            var c = curtain;
            float from = -(w + edge * 2), cover = -edge, to = w;
            Sound("page", .6f);
            Tween.Run(c, .3f, k => c.anchoredPosition = new Vector2(Mathf.LerpUnclamped(from, cover, k), 0), Tween.InOut, 0, () =>
            {
                var target = pending; pending = null;
                if (target != null) ShowNow(target);
                Tween.Run(c, .36f, k => c.anchoredPosition = new Vector2(Mathf.LerpUnclamped(cover, to, k), 0), Tween.InOut, .04f, () =>
                {
                    if (c) Destroy(c.gameObject);
                    if (blocker) Destroy(blocker.gameObject);
                    curtain = null;
                    if (pending != null) { var again = pending; pending = null; Show(again); }
                    else if (layoutDirty) { layoutDirty = false; RebuildCurrent(); }
                });
            });
        }

        void ShowNow(GameScreen next)
        {
            CloseModal();
            Current?.Exit();
            UIKit.Clear(screenLayer);
            Current = next;
            next.Root = UIKit.Node(screenLayer, next.GetType().Name);
            var group = next.Root.gameObject.AddComponent<CanvasGroup>();
            next.Safe = UIKit.Node(next.Root, "Safe area");
            next.Build();
            if (next.Track != null) Music(next.Track);
            next.Safe.SetAsLastSibling();
            Fit(next.Safe);
            group.alpha = 0; Tween.Fade(group, 1, .35f);
        }

        /// <summary>Opens a dimmed modal layer; returns the container to build into.</summary>
        public RectTransform OpenModal(float dim = .62f)
        {
            CloseModal();
            modal = UIKit.Node(modalLayer, "Modal");
            UIKit.Shade(modal, dim);
            modalSafe = UIKit.Node(modal, "Safe area"); Fit(modalSafe);
            var g = modal.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; Tween.Fade(g, 1, .2f);
            ModalEscape = null;
            RebuildModal = null;
            Current?.ModalChanged(true);
            return modalSafe;
        }

        public void CloseModal()
        {
            if (!modal) return;
            modal.gameObject.SetActive(false); Destroy(modal.gameObject); modal = null; modalSafe = null;
            ModalEscape = null;
            RebuildModal = null;
            Current?.ModalChanged(false);
        }

        void MaybeHintLandscape()
        {
            if (landscapeHintShown || !UIKit.Portrait || modal) return;
            landscapeHintShown = true;
            ShowLandscapeTip();
        }

        void ShowLandscapeTip()
        {
            if (!UIKit.Portrait) return;
            Dialogs.Message("가로 화면 추천",
                "기기를 가로로 돌리면 넓은 인천 갯벌을\n한눈에 보며 더 편하게 탐험할 수 있어요!\n세로 화면으로도 바로 플레이할 수 있어요.",
                "세로로 계속하기", null, "compass", "hint");
            // Auto-close when the player rotates to landscape; re-layout only if still in portrait.
            RebuildModal = () => { if (UIKit.Portrait) ShowLandscapeTip(); };
        }

        /// <summary>Short confirmation at the bottom of the screen, delivered by the otter.</summary>
        public RectTransform Toast(string text, string pose = "photo", float duration = 2.6f)
        {
            float bw = text.Length > 14 ? 446 : 334;
            var t = UIKit.Node(Canvas, "Toast", Anchor.Bottom, new Vector2(0, 26), new Vector2(bw + 96, 104)).Pivot(.5f, 0);
            t.SetAsLastSibling();
            var bubble = UIKit.Panel(t, Panel.Card, Anchor.BottomLeft, new Vector2(96, 14), new Vector2(bw, 64)).Pivot(0, 0);
            var label = UIKit.Text(bubble.transform, text, Anchor.Center, Vector2.zero, new Vector2(bw - 32, 42), 19, Theme.Navy, true, TextAlignmentOptions.Center);
            label.enableAutoSizing = true; label.fontSizeMin = 15; label.fontSizeMax = 19;
            UIKit.Mascot(t, pose, Anchor.BottomLeft, new Vector2(0, 0), 104).Pivot(0, 0);
            foreach (var g in t.GetComponentsInChildren<UnityEngine.UI.Graphic>()) g.raycastTarget = false;
            Tween.Slide(t, new Vector2(0, -150), .4f);
            StartCoroutine(Later(duration, () =>
            {
                if (!t) return;
                if (Tween.Reduced) { Destroy(t.gameObject); return; }
                Tween.Run(t, .4f, k => t.anchoredPosition = new Vector2(0, 26 - 150 * k * k), Tween.Linear, 0, () => { if (t) Destroy(t.gameObject); });
            }));
            return t;
        }

        public void SaveJournal() { Journal.Save(); Tween.Reduced = Journal.still; }

        /// <summary>Per-screen background music: fades the current loop out and the new one in (optionally after a pause).</summary>
        public void Music(string key, float delay = 0)
        {
            if (key == trackKey && !pendingClip) return;
            trackKey = key;
            pendingClip = Resources.Load<AudioClip>("Audio/bgm_" + key);
            pendingAt = Time.unscaledTime + delay;
            musicTarget = 0;
        }

        void FadeMusic()
        {
            if (pendingClip && (music.volume <= .001f || !music.isPlaying) && Time.unscaledTime >= pendingAt)
            {
                music.clip = pendingClip; pendingClip = null; music.volume = 0; musicTarget = MusicVolume;
                Debug.Log("GETBEOL_MUSIC " + (music.clip ? music.clip.name : "none"));
                if (Journal.music && audioUnlocked) music.Play();
            }
            music.volume = Mathf.MoveTowards(music.volume, musicTarget, Time.unscaledDeltaTime * (musicTarget > music.volume ? .25f : .6f));
        }

        public void SyncMusic()
        {
            if (Journal.music && audioUnlocked)
            {
                if (!music.isPlaying) music.Play();
                if (!ambience.isPlaying) ambience.Play();
            }
            else { music.Stop(); ambience.Stop(); }
        }

        public void Sound(string name, float volume = 1)
        {
            if (!Journal.sound || !audioUnlocked) return;
            if (!clips.TryGetValue(name, out var clip)) clips[name] = clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip) sfx.PlayOneShot(clip, volume);
        }

        static readonly string[] Birds = { "jeoeosae", "geommeorigalmaegi", "noranburibaengno", "geommeorimultteosae" };
        static readonly string[] Crabs = { "chilge", "bangge", "nongge", "huinbalnongge", "yeopnangge" };
        /// <summary>Short creature cue played on discovery (bird call, crab clicks, shell bubbles, splash or rustle).</summary>
        public void Voice(string id, float delay = .35f)
        {
            string clip = System.Array.IndexOf(Birds, id) >= 0 ? "voice_bird" : System.Array.IndexOf(Crabs, id) >= 0 ? "voice_crab"
                : id == "malttukmangdungeo" ? "voice_splash" : id == "chilmyeoncho" || id == "huinippalchamgaetjireongi" ? "voice_rustle" : "voice_shell";
            StartCoroutine(Later(delay, () => Sound(clip, .8f)));
        }
        static System.Collections.IEnumerator Later(float s, System.Action a) { yield return new WaitForSecondsRealtime(s); a(); }

        public int Collected(Coast coast) => coast.creatures.Count(c => Journal.found.Contains(c.id));
        public int RegionIndex(string stageId) => Array.FindIndex(Catalog.stages, s => s.id == stageId);
    }

    /// <summary>One full-screen state (title, map, field, journal, result, tide lab).</summary>
    public abstract class GameScreen
    {
        protected static GameRoot G => GameRoot.I;
        /// <summary>Full-bleed root (backgrounds) and the safe-area child (interactive UI).</summary>
        public RectTransform Root, Safe;
        public abstract void Build();
        public virtual void BeforeRebuild() { }
        public virtual void Tick(float dt) { }
        public virtual void ModalChanged(bool open) { }
        public virtual void Exit() { }
        /// <summary>Background music loop for this screen (Resources/Audio/bgm_<key>); null leaves the music to the screen.</summary>
        public virtual string Track => "title";
    }
}
