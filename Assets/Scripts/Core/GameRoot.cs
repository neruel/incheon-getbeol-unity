using System;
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

        public Catalog Catalog { get; private set; }
        public Dictionary<string, Species> Species { get; private set; }
        public Journal Journal { get; set; }
        public GameScreen Current { get; private set; }
        public bool ModalOpen => modal;
        public RectTransform Canvas { get; private set; }

        RectTransform screenLayer, modalLayer, modal;
        AudioSource music, sfx;
        bool audioUnlocked;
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
            Tween.Reduced = Journal.still;

            var canvas = new GameObject("Game Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefW, RefH);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            Canvas = (RectTransform)canvas.transform;
            screenLayer = UIKit.Node(Canvas, "Screens");
            modalLayer = UIKit.Node(Canvas, "Modals");
            if (!FindAnyObjectByType<EventSystem>())
                new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));

            music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.volume = .22f; music.playOnAwake = false;
            music.clip = Resources.Load<AudioClip>("Audio/bgm");
            sfx = gameObject.AddComponent<AudioSource>(); sfx.volume = .34f; sfx.playOnAwake = false;
            UIKit.Click = () => Sound("tap", .55f);
            Show(new TitleScreen());
        }

        void Update()
        {
            if (!audioUnlocked && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || Input.anyKeyDown)) { audioUnlocked = true; SyncMusic(); }
            if (Screen.safeArea != lastSafe || Screen.width != lastSize.x || Screen.height != lastSize.y) ApplySafeArea();
            Current?.Tick(Time.unscaledDeltaTime);
        }

        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea; lastSize = new Vector2Int(Screen.width, Screen.height);
            if (Current != null) Fit(Current.Safe);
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
        public void Show(GameScreen next)
        {
            CloseModal();
            Current?.Exit();
            UIKit.Clear(screenLayer);
            Current = next;
            next.Root = UIKit.Node(screenLayer, next.GetType().Name);
            var group = next.Root.gameObject.AddComponent<CanvasGroup>();
            next.Safe = UIKit.Node(next.Root, "Safe area");
            next.Build();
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
            var safe = UIKit.Node(modal, "Safe area"); Fit(safe);
            var g = modal.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; Tween.Fade(g, 1, .2f);
            Current?.ModalChanged(true);
            return safe;
        }

        public void CloseModal()
        {
            if (!modal) return;
            modal.gameObject.SetActive(false); Destroy(modal.gameObject); modal = null;
            Current?.ModalChanged(false);
        }

        public void SaveJournal() { Journal.Save(); Tween.Reduced = Journal.still; }

        public void SyncMusic()
        {
            if (Journal.music && audioUnlocked) { if (!music.isPlaying) music.Play(); }
            else music.Stop();
        }

        public void Sound(string name, float volume = 1)
        {
            if (!Journal.sound || !audioUnlocked) return;
            if (!clips.TryGetValue(name, out var clip)) clips[name] = clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip) sfx.PlayOneShot(clip, volume);
        }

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
        public virtual void Tick(float dt) { }
        public virtual void ModalChanged(bool open) { }
        public virtual void Exit() { }
    }
}
