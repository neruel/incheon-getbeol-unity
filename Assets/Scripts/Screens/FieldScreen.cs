using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>
    /// SCREEN 03 — the expedition. The painting fills the screen; HUD floats in compact pills.
    /// Read the clue, observe the flat, tap the creature that matches.
    /// </summary>
    public sealed class FieldScreen : GameScreen
    {
        readonly int region;
        public override string Track => Theme.RegionKey[region];
        FieldRun run;
        CoastScene scene;
        RectTransform[] targets;
        Image[] arts;
        RectTransform hintRing, trayRoot;
        TextMeshProUGUI clock, foundText, clueText, clueLabel;
        Button hintButton;
        TextMeshProUGUI hintCount;
        GameObject hintBadge, hintLock;
        Image[] slotRings, slotArts, slotChecks;
        float hintUntil, time, lastProgress, helperUntil;
        float nextTapAt, lastTapAt = -10f;
        Vector2 lastTapView;
        float savedZoom = 1f; Vector2 savedPan; bool hasSavedView;
        Species pendingCardSpecies; Discovery pendingCardKind; bool pendingCard;
        int hintSlot = -1;
        bool finished, finishFirstClear, finishNewBest;
        bool reveal, paused, celebrating;
        int celebratingSlot = -1, misses;
        RectTransform helper;
        int shownSecond = -1;
        // gestures
        bool tracking, dragging, multi;
        Vector2 press, last;

        Coast Stage => run.Stage;
        int rankAtStart, journalAtStart;
        Vector2[] home;   // this run's hiding spot per creature (world points)
        /// <summary>QA: -1 = normal (alternates only on replays), 0 = always usual spots, 1 = always alternates.</summary>
        public static int ForceVariant = -1;
        static readonly Color[] Light = { new Color(1f, .99f, .96f), new Color(1f, .95f, .87f), new Color(.98f, .95f, .97f) };

        public FieldScreen(int region) { this.region = region; }

        public override void BeforeRebuild()
        {
            if (scene) { savedZoom = scene.Zoom; savedPan = scene.Pan; hasSavedView = true; }
            if (celebrating) { celebrating = false; celebratingSlot = -1; }
            helper = null;
            tracking = dragging = multi = false;
        }

        public override void Build()
        {
            bool firstBuild = run == null;
            if (firstBuild)
            {
                run = new FieldRun(G.Catalog.stages[region], G.Journal);
                rankAtStart = ExplorerRank.Index(G.Journal);
                journalAtStart = G.Journal.found.Count;
                int count = Stage.creatures.Length;
                bool replay = G.Journal.Best(Stage.id) != null;
                home = new Vector2[count];
                for (int i = 0; i < count; i++)
                {
                    var sp = Stage.creatures[i];
                    bool alt = sp.HasAlt && (ForceVariant == 1 || (ForceVariant == -1 && replay && Random.value < .5f));
                    home[i] = alt ? CoastScene.FromPercent(sp.ax, sp.ay) : CoastScene.FromPercent(sp.x, sp.y);
                }
            }
            shownSecond = -1;
            scene = CoastScene.Create(Root, region);
            int n = Stage.creatures.Length;
            targets = new RectTransform[n]; arts = new Image[n];
            for (int i = 0; i < n; i++)
            {
                var spot = Stage.creatures[i];
                float size = Mathf.Max(51, spot.size * CoastScene.W / 100);
                // tinted to each coast's light so specimens sit in the painting rather than on top of it
                var light = Light[region]; light.a = spot.alpha <= 0 ? 1 : spot.alpha;
                var img = UIKit.Img(scene.Creatures, "Creatures/" + spot.id, Anchor.Center, home[i], new Vector2(size, size), light, true);
                // soft contact shadow so specimens sit in the mud instead of floating on it
                var shadow = UIKit.Img(img.transform, "shadow", Anchor.Bottom, new Vector2(0, size * .08f), new Vector2(size * .9f, size * .2f), new Color(0, 0, 0, .35f));
                shadow.transform.SetAsFirstSibling();
                targets[i] = img.rectTransform; arts[i] = img;
            }
            hintRing = UIKit.Img(scene.Creatures, "ring", Anchor.Center, Vector2.zero, new Vector2(120, 120), Theme.Gold).rectTransform;
            hintRing.gameObject.SetActive(false);
            if (hasSavedView) scene.SetView(savedZoom, savedPan);
            BuildHud();
            if (firstBuild && !G.Journal.introduced)
                Dialogs.Message("첫 탐험", "아래 <b>관찰 단서</b>를 읽고 단서에 맞는 생물을 찾아 눌러 보세요.\n두 손가락이나 두 번 탭(PC는 휠)으로 확대하고, 그림을 끌어 움직일 수 있어요.", "탐험 시작",
                    () => { G.Journal.introduced = true; G.SaveJournal(); }, "compass", "greet");
            if (pendingCard)
            {
                var sp = pendingCardSpecies; var kind = pendingCardKind;
                pendingCard = false; pendingCardSpecies = null;
                ShowCard(sp, kind);
            }
        }

        // ------------------------------------------------------------------ HUD
        void BuildHud()
        {
            bool p = UIKit.Portrait;
            // top-left status pill
            var status = UIKit.Panel(Safe, Panel.Glass, Anchor.TopLeft, new Vector2(p ? 14 : 16, -14), new Vector2(p ? 450 : 470, p ? 72 : 68)).Pivot(0, 1);
            UIKit.Img(status.transform, "badge_" + Stage.id, Anchor.Left, new Vector2(8, 0), new Vector2(56, 56));
            UIKit.Text(status.transform, "STAGE 0" + (region + 1), Anchor.TopLeft, new Vector2(72, -9), new Vector2(150, 20), 13, Theme.Gold);
            UIKit.Text(status.transform, Theme.RegionShort[region] + " 갯벌", Anchor.TopLeft, new Vector2(72, -26), new Vector2(166, 34), p ? 22 : 24, Theme.Ivory, true);
            UIKit.Img(status.transform, "white", Anchor.Left, new Vector2(p ? 230 : 240, 0), new Vector2(2, 40), new Color(1, 1, 1, .2f));
            UIKit.Img(status.transform, "i_clock", Anchor.Left, new Vector2(p ? 244 : 256, 0), new Vector2(22, 22), Theme.Gold);
            clock = UIKit.Text(status.transform, "05:00", Anchor.Left, new Vector2(p ? 272 : 286, 0), new Vector2(104, 40), p ? 23 : 25, Theme.Gold, true).Pivot(0, .5f);
            clock.textWrappingMode = TextWrappingModes.NoWrap;
            UIKit.Img(status.transform, "i_check", Anchor.Left, new Vector2(p ? 370 : 386, 0), new Vector2(20, 20), Theme.Sky);
            foundText = UIKit.Text(status.transform, "0/6", Anchor.Left, new Vector2(p ? 396 : 414, 0), new Vector2(60, 40), p ? 22 : 24, Theme.Ivory, true).Pivot(0, .5f);

            // top-right actions
            float btnD = p ? 54 : 56, btnStep = p ? 68 : 76, btnX = p ? -16 : -20;
            UIKit.Round(Safe, "map", Skin.Navy, Anchor.TopRight, new Vector2(btnX, -16), btnD, LeaveToMap, "지도").Pivot(1, 1);
            UIKit.Round(Safe, "gear", Skin.Navy, Anchor.TopRight, new Vector2(btnX - btnStep, -16), btnD, () => Dialogs.Settings(), "설정").Pivot(1, 1);
            UIKit.Round(Safe, "book", Skin.Ivory, Anchor.TopRight, new Vector2(btnX - btnStep * 2, -16), btnD, OpenFieldJournal, "도감").Pivot(1, 1);

            // right-side view controls
            float zoomD = p ? 54 : 50, zoomX = p ? -18 : -24, zoomBase = p ? 26 : 6;
            UIKit.Round(Safe, "plus", Skin.Navy, Anchor.Right, new Vector2(zoomX, zoomBase + 64), zoomD, () => scene.ZoomAt(scene.Zoom * 1.4f, Vector2.zero)).Pivot(1, .5f);
            UIKit.Round(Safe, "minus", Skin.Navy, Anchor.Right, new Vector2(zoomX, zoomBase), zoomD, () => scene.ZoomAt(scene.Zoom / 1.4f, Vector2.zero)).Pivot(1, .5f);
            UIKit.Round(Safe, "fit", Skin.Navy, Anchor.Right, new Vector2(zoomX, zoomBase - 64), zoomD, () => scene.SetView(1, Vector2.zero), "전체").Pivot(1, .5f);

            // bottom tray: clue + specimen slots + hint
            int n = Stage.creatures.Length;
            slotRings = new Image[n]; slotArts = new Image[n]; slotChecks = new Image[n];
            if (p)
            {
                var tray = UIKit.Panel(Safe, Panel.Paper, Anchor.Bottom, new Vector2(0, 14), new Vector2(684, 198)).Pivot(.5f, 0);
                trayRoot = tray.rectTransform;
                clueLabel = UIKit.Text(tray.transform, "관찰 단서", Anchor.TopLeft, new Vector2(24, -22), new Vector2(220, 24), 15, Theme.Green, false, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
                clueText = UIKit.Text(tray.transform, "", Anchor.TopLeft, new Vector2(24, -38), new Vector2(544, 54), 20, Theme.Navy, true, TextAlignmentOptions.TopLeft).Pivot(0, 1);
                clueText.enableAutoSizing = true; clueText.fontSizeMin = 16; clueText.fontSizeMax = 21;
                for (int i = 0; i < n; i++)
                {
                    int k = i;
                    var slot = UIKit.Img(tray.transform, "slot", Anchor.BottomLeft, new Vector2(20 + i * 86, 16), new Vector2(78, 78)).Pivot(0, 0);
                    slot.raycastTarget = true;
                    var b = slot.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; slot.gameObject.AddComponent<ButtonFeel>();
                    b.onClick.AddListener(() => SlotPressed(k));
                    slotRings[i] = UIKit.Img(slot.transform, "ring", Anchor.Center, new Vector2(0, 1), new Vector2(82, 82), Theme.Gold);
                    slotArts[i] = UIKit.Img(slot.transform, "Creatures/" + Stage.creatures[i].id, Anchor.Center, new Vector2(0, 2), new Vector2(56, 56), Theme.Locked, true);
                    slotChecks[i] = UIKit.Img(slot.transform, "disc", Anchor.TopRight, new Vector2(4, 4), new Vector2(24, 24), Theme.Green);
                    UIKit.Img(slotChecks[i].transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(15, 15), Color.white);
                }
                hintButton = UIKit.Round(tray.transform, "search", Skin.Gold, Anchor.BottomRight, new Vector2(-20, 16), 84, UseHint).Pivot(1, 0);
                var badge = UIKit.Img(hintButton.transform, "disc", Anchor.TopRight, new Vector2(0, 0), new Vector2(28, 28), Theme.Coral);
                hintCount = UIKit.Text(badge.transform, "3", Anchor.Fill, default, default, 16, Color.white, true, TextAlignmentOptions.Midline);
                hintBadge = badge.gameObject;
                var lockDisc = UIKit.Img(hintButton.transform, "disc", Anchor.TopRight, new Vector2(0, 0), new Vector2(28, 28), Theme.Navy);
                UIKit.Img(lockDisc.transform, "i_lock", Anchor.Center, Vector2.zero, new Vector2(15, 15), Theme.Ivory);
                hintLock = lockDisc.gameObject;
                UIKit.Text(tray.transform, "위치 힌트", Anchor.TopRight, new Vector2(-18, -22), new Vector2(94, 24), 14, Theme.Muted, false, TextAlignmentOptions.Midline).Pivot(1, .5f);
            }
            else
            {
                var tray = UIKit.Panel(Safe, Panel.Paper, Anchor.Bottom, new Vector2(0, 10), new Vector2(640, 136)).Pivot(.5f, 0);
                trayRoot = tray.rectTransform;
                clueLabel = UIKit.Text(tray.transform, "관찰 단서", Anchor.TopLeft, new Vector2(30, -26), new Vector2(200, 22), 13, Theme.Green, false, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
                clueText = UIKit.Text(tray.transform, "", Anchor.TopLeft, new Vector2(30, -50), new Vector2(480, 30), 20, Theme.Navy, true, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
                clueText.textWrappingMode = TextWrappingModes.NoWrap; clueText.enableAutoSizing = true; clueText.fontSizeMin = 15; clueText.fontSizeMax = 21;
                for (int i = 0; i < n; i++)
                {
                    int k = i;
                    var slot = UIKit.Img(tray.transform, "slot", Anchor.BottomLeft, new Vector2(26 + i * 64, 10), new Vector2(58, 58)).Pivot(0, 0);
                    slot.raycastTarget = true;
                    var b = slot.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; slot.gameObject.AddComponent<ButtonFeel>();
                    b.onClick.AddListener(() => SlotPressed(k));
                    slotRings[i] = UIKit.Img(slot.transform, "ring", Anchor.Center, new Vector2(0, 1), new Vector2(62, 62), Theme.Gold);
                    slotArts[i] = UIKit.Img(slot.transform, "Creatures/" + Stage.creatures[i].id, Anchor.Center, new Vector2(0, 2), new Vector2(42, 42), Theme.Locked, true);
                    slotChecks[i] = UIKit.Img(slot.transform, "disc", Anchor.TopRight, new Vector2(4, 4), new Vector2(22, 22), Theme.Green);
                    UIKit.Img(slotChecks[i].transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(14, 14), Color.white);
                }
                hintButton = UIKit.Round(tray.transform, "search", Skin.Gold, Anchor.BottomRight, new Vector2(-22, 12), 72, UseHint).Pivot(1, 0);
                var badge = UIKit.Img(hintButton.transform, "disc", Anchor.TopRight, new Vector2(0, 0), new Vector2(26, 26), Theme.Coral);
                hintCount = UIKit.Text(badge.transform, "3", Anchor.Fill, default, default, 15, Color.white, true, TextAlignmentOptions.Midline);
                hintBadge = badge.gameObject;
                var lockDisc = UIKit.Img(hintButton.transform, "disc", Anchor.TopRight, new Vector2(0, 0), new Vector2(26, 26), Theme.Navy);
                UIKit.Img(lockDisc.transform, "i_lock", Anchor.Center, Vector2.zero, new Vector2(14, 14), Theme.Ivory);
                hintLock = lockDisc.gameObject;
                UIKit.Text(tray.transform, "위치 힌트", Anchor.TopRight, new Vector2(-18, -26), new Vector2(84, 22), 13, Theme.Muted, false, TextAlignmentOptions.Midline).Pivot(1, .5f);
            }
            if (!hasSavedView) Tween.Slide(trayRoot, new Vector2(0, -160), .5f, .2f);
            RefreshHud();
        }

        void OpenFieldJournal()
        {
            var layer = G.OpenModal(.88f);
            JournalBook.Build(layer, region, G.CloseModal);
        }

        void RefreshHud()
        {
            foundText.text = run.FoundCount + "/" + run.Total;
            for (int i = 0; i < run.Total; i++)
            {
                bool done = run.IsFound(i), selected = i == run.Selected && !done;
                slotRings[i].enabled = selected;
                slotArts[i].color = done ? Color.white : selected ? new Color(.16f, .27f, .3f, .8f) : Theme.Locked;
                slotChecks[i].gameObject.SetActive(done);
            }
            var c = G.Species[Stage.creatures[run.Selected].id];
            clueText.text = run.Complete ? "모든 생물을 찾았어요!" : c.hint;
            clueLabel.text = "관찰 단서  " + (run.Selected + 1) + " / " + run.Total;
            hintCount.text = run.HintsLeft.ToString();
            hintBadge.SetActive(run.HintsLeft > 0);
            hintLock.SetActive(run.HintsLeft == 0);
            hintButton.interactable = run.HintsLeft > 0 && !run.Complete;
        }

        void SlotPressed(int i)
        {
            if (celebrating) return;
            if (run.IsFound(i)) { DiscoveryCard.Show(G.Species[Stage.creatures[i].id], region, Discovery.AlreadyFound, null); return; }
            run.Selected = i; RefreshHud();
        }

        void UseHint()
        {
            if (celebrating) return;
            if (!run.UseHint()) return;
            G.Sound("hint");
            lastProgress = run.Elapsed; HideHelper();
            hintUntil = run.Elapsed + 3.2f; hintSlot = run.Selected;
            var pos = home[run.Selected];
            if (scene.CanPan) scene.Focus(pos);
            RefreshHud();
        }

        void LeaveToMap()
        {
            if (celebrating) return;
            Dialogs.Choice("지도로 돌아갈까요?", "발견한 생물은 도감에 그대로 남아요.\n이번 탐험의 시간 기록은 여기서 끝나요.", "계속 탐험", null, "지도로", () => G.Show(new MapScreen()), "ocean", "curious");
        }

        public override void ModalChanged(bool open) { paused = open; tracking = false; }

        // ------------------------------------------------------------------ loop
        public override void Tick(float dt)
        {
            bool still = G.Journal.still;
            scene.Tick(dt, still);
            if (!still) time += dt;
            // the clock, input and guide pause for modals, screen wipes and the discovery glide
            if (!paused && !celebrating && !G.Transitioning && Application.isFocused && !run.Complete)
            {
                if (run.Tick(dt)) OnTimeout();
                Gestures(); Keys(dt);
                Helper();
            }
            int second = run.TimedOut ? -1 : Mathf.CeilToInt(run.Remaining);
            if (second != shownSecond)
            {
                shownSecond = second;
                clock.text = run.TimedOut ? "자유 탐험" : Theme.Clock(second);
                clock.fontSize = run.TimedOut ? 19 : 25;
                clock.color = !run.TimedOut && second <= 30 ? Theme.Coral : Theme.Gold;
            }
            Animate(still);
        }

        void OnTimeout()
        {
            Dialogs.Choice("물때가 바뀌었어요", "정해진 탐험 시간이 끝났어요. 실패가 아니에요!\n이제 시간 제한 없이 남은 생물을 찾아볼 수 있어요.",
                "계속 찾기", null, "남은 위치 보기", () => { reveal = true; scene.SetView(1, Vector2.zero); }, "ocean", "cheer");
        }

        void Animate(bool still)
        {
            for (int i = 0; i < run.Total; i++)
            {
                var spot = Stage.creatures[i]; var art = targets[i];
                string motion = G.Species[spot.id].motion;
                float phase = time * 2 + i;
                Vector2 pos = home[i];
                float angle = -spot.rotate;
                if (!still)
                {
                    if (motion == "scuttle") pos.x += Mathf.Sin(phase * .6f) * 6;
                    if (motion == "jump") pos.y += Mathf.Pow(Mathf.Max(0, Mathf.Sin(phase)), 5) * 9;
                    if (motion == "bob" || motion == "wave" || motion == "sway" || motion == "wriggle") angle += Mathf.Sin(phase) * (motion == "bob" ? 2 : 4);
                }
                // burrowers duck into their holes briefly; never while a hint or reveal points at them
                bool hidden = motion == "burrow" && !still && !reveal && !(i == hintSlot && run.Elapsed < hintUntil) && (time + i) % 8 > 6.9f;
                art.gameObject.SetActive(!run.IsFound(i) || i == celebratingSlot);
                // up close, creatures give themselves away with a small twitch now and then
                float s = 1;
                if (!still && scene.Zoom >= 1.6f && !run.IsFound(i))
                {
                    float cycle = Mathf.Repeat(time * .9f + i * .37f, 3f);
                    if (cycle < .35f) { float k = Mathf.Sin(cycle / .35f * Mathf.PI); s += k * .1f; angle += Mathf.Sin(cycle * 40) * 5 * k; }
                }
                if (i == celebratingSlot) s = 1.15f + Mathf.Sin(Time.unscaledTime * 12) * .05f;
                art.localScale = new Vector3(s, s, 1);
                arts[i].enabled = !hidden;
                art.anchoredPosition = pos; art.localRotation = Quaternion.Euler(0, 0, angle);
                if (reveal && !run.IsFound(i) && art.childCount < 2)
                    UIKit.Img(art, "ring", Anchor.Center, Vector2.zero, art.sizeDelta * 1.5f, Theme.Gold);
            }
            bool hint = hintSlot >= 0 && run.Elapsed < hintUntil && !run.IsFound(hintSlot);
            hintRing.gameObject.SetActive(hint);
            if (hint)
            {
                var s = Stage.creatures[hintSlot];
                hintRing.anchoredPosition = home[hintSlot];
                float k = 1 + Mathf.Sin(Time.unscaledTime * 6) * .08f;
                float size = Mathf.Max(90, s.size * CoastScene.W / 100 * 1.8f);
                hintRing.sizeDelta = new Vector2(size, size) * k;
            }
        }

        // ------------------------------------------------------------------ QA hooks (developer only, see QAHooks)
        public void QADiscover(int slot) { if (slot >= 0 && slot < run.Total && !run.IsFound(slot)) Discover(slot); }
        public void QAHint() => UseHint();
        public void QAReveal() { reveal = true; scene.SetView(1, Vector2.zero); }
        public void QAZoom(float zoom) => scene.SetView(zoom, Vector2.zero);
        public void QASkip(int seconds) { for (int i = 0; i < seconds; i++) if (run.Tick(1)) { OnTimeout(); break; } }
        /// <summary>Screen position of a creature (for automated click tests).</summary>
        public Vector2 QAScreenPoint(int slot) => RectTransformUtility.WorldToScreenPoint(null, targets[slot].position);
        public string QAState() => run.FoundCount + "/" + run.Total + " " + Mathf.RoundToInt(run.Elapsed) + " " + scene.Zoom.ToString("0.00");
        public void QAFocus(int slot) { if (slot >= 0 && slot < home.Length) scene.Focus(home[slot]); }

        // ------------------------------------------------------------------ input
        bool OverUI(Vector2 screen)
        {
            var es = EventSystem.current;
            if (!es) return false;
            if (Input.touchCount > 0) { for (int i = 0; i < Input.touchCount; i++) if (es.IsPointerOverGameObject(Input.GetTouch(i).fingerId)) return true; return false; }
            return es.IsPointerOverGameObject();
        }

        void Gestures()
        {
            if (Input.touchCount >= 2)
            {
                var a = Input.GetTouch(0); var b = Input.GetTouch(1);
                multi = true; tracking = false;
                float before = Vector2.Distance(a.position - a.deltaPosition, b.position - b.deltaPosition);
                if (before > 2)
                {
                    var mid = scene.ViewportPoint((a.position + b.position) * .5f);
                    var midPrev = scene.ViewportPoint((a.position - a.deltaPosition + b.position - b.deltaPosition) * .5f);
                    scene.ZoomAt(scene.Zoom * Vector2.Distance(a.position, b.position) / before, mid);
                    scene.SetView(scene.Zoom, scene.Pan + (mid - midPrev));
                }
                return;
            }
            if (multi) { if (Input.touchCount == 0 && !Input.GetMouseButton(0)) multi = false; return; }
            Vector2 pointer = Input.mousePosition;
            float wheel = Input.mouseScrollDelta.y;
            if (wheel != 0 && scene.Contains(pointer) && !OverUI(pointer)) scene.ZoomAt(scene.Zoom * Mathf.Pow(1.15f, wheel), scene.ViewportPoint(pointer));
            if (Input.GetMouseButtonDown(0))
            {
                tracking = scene.Contains(pointer) && !OverUI(pointer);
                dragging = false; press = last = scene.ViewportPoint(pointer);
            }
            if (!tracking) return;
            var now = scene.ViewportPoint(pointer);
            if (Vector2.Distance(now, press) > 9) dragging = true;
            if (dragging) scene.SetView(scene.Zoom, scene.Pan + (now - last));
            last = now;
            if (!Input.GetMouseButtonUp(0)) return;
            tracking = false;
            if (!dragging) TryTap(pointer);
        }

        void TryTap(Vector2 screen)
        {
            // Double-tap on bare mud toggles zoom cleanly (feature F08) using reference-scaled viewport distance (DPR-independent)
            var vp = scene.ViewportPoint(screen);
            if (Time.unscaledTime - lastTapAt <= .32f && Vector2.Distance(vp, lastTapView) <= 56f)
            {
                lastTapAt = -10f;
                if (scene.Zoom < 1.8f) scene.ZoomAt(2.4f, vp);
                else scene.SetView(1f, Vector2.zero);
                G.Sound("tap", .55f);
                return;
            }
            if (Time.unscaledTime < nextTapAt) return;
            var p = scene.WorldPoint(screen);
            int best = -1; float bestDist = float.MaxValue;
            float minRadius = 26 / Mathf.Max(.01f, scene.WorldScale);   // finger-sized minimum in world units
            for (int i = 0; i < run.Total; i++)
            {
                if (run.IsFound(i) || !arts[i].enabled) continue;
                var spot = Stage.creatures[i];
                float r = Mathf.Max(targets[i].sizeDelta.x * .5f, minRadius);
                float d = Vector2.Distance(p, targets[i].anchoredPosition);
                if (d <= r && d < bestDist) { best = i; bestDist = d; }
            }
            if (best >= 0) { lastTapAt = -10f; Discover(best); }
            else { lastTapAt = Time.unscaledTime; lastTapView = vp; Miss(p); }
        }

        /// <summary>A tap on bare mud: a ripple and a soft plip. After three misses the clue tray nudges.</summary>
        void Miss(Vector2 worldPoint)
        {
            nextTapAt = Time.unscaledTime + 0.5f;
            G.Sound("miss", .7f);
            var ring = UIKit.Img(scene.Creatures, "ring", Anchor.Center, worldPoint, new Vector2(16, 16), new Color(1, 1, 1, .85f));
            var r = ring.rectTransform; float scale = 1 / Mathf.Max(.01f, scene.WorldScale);
            Tween.Run(r, .55f, k => { float d = Mathf.Lerp(16, 80, k) * scale * 1.2f; r.sizeDelta = new Vector2(d, d * .55f); ring.color = new Color(1, 1, 1, .85f * (1 - k)); },
                Tween.OutCubic, 0, () => { if (r) Object.Destroy(r.gameObject); });
            if (++misses < 3) return;
            misses = 0;
            var trayHome = new Vector2(0, UIKit.Portrait ? 14 : 10);
            Tween.Run(trayRoot, .4f, k => trayRoot.anchoredPosition = trayHome + new Vector2(Mathf.Sin(k * Mathf.PI * 6) * 8 * (1 - k), 0), Tween.Linear, 0,
                () => { if (trayRoot) trayRoot.anchoredPosition = trayHome; });
        }

        void Keys(float dt)
        {
            var move = Vector2.zero;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) move.x += 1;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) move.x -= 1;
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) move.y -= 1;
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) move.y += 1;
            if (move != Vector2.zero) scene.SetView(scene.Zoom, scene.Pan + move * 520 * dt);
            if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus)) scene.ZoomAt(scene.Zoom * 1.4f, Vector2.zero);
            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus)) scene.ZoomAt(scene.Zoom / 1.4f, Vector2.zero);
            if (Input.GetKeyDown(KeyCode.H)) UseHint();
            if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.F)) scene.SetView(1, Vector2.zero);
        }

        // ------------------------------------------------------------------ guide crab
        static string Tip(string motion)
        {
            switch (motion)
            {
                case "burrow": return "굴 근처를 가까이 확대해 봐! 잠깐 숨었다가 다시 나와.";
                case "scuttle": return "옆으로 걷는 게를 찾아봐. 돌 틈과 갈대 근처도 살펴봐!";
                case "jump": return "펄 위에서 폴짝 뛰는 친구가 보이니? 물가를 살펴봐!";
                case "wave": return "커다란 집게발을 흔드는 친구를 찾아봐!";
                case "bob": return "물가에서 먹이를 찾는 새를 찾아봐. 부리 모양이 단서야!";
                case "sway": case "wriggle": return "살랑살랑 움직이는 걸 찾아봐. 확대하면 더 잘 보여!";
                default: return "껍데기 무늬가 단서야! 확대해서 펄 위를 천천히 훑어봐.";
            }
        }

        void Helper()
        {
            if (helper && run.Elapsed > helperUntil) HideHelper();
            if (helper || run.Complete || run.Elapsed - lastProgress < 45) return;
            lastProgress = run.Elapsed; helperUntil = run.Elapsed + 8;
            string tip = Tip(G.Species[Stage.creatures[run.Selected].id].motion) + (run.HintsLeft > 0 ? "\n그래도 어려우면 돋보기 힌트를 눌러 봐." : "\n힌트는 다 썼지만, 천천히 보면 찾을 수 있어!");
            bool p = UIKit.Portrait;
            helper = p
                ? UIKit.Node(Safe, "Guide", Anchor.Bottom, new Vector2(0, 222), new Vector2(676, 120)).Pivot(.5f, 0)
                : UIKit.Node(Safe, "Guide", Anchor.BottomLeft, new Vector2(14, 146), new Vector2(520, 120)).Pivot(0, 0);
            UIKit.Mascot(helper, run.HintsLeft > 0 ? "point" : "oops", Anchor.BottomLeft, new Vector2(0, -6), p ? 116 : 128).Pivot(0, 0);
            var bubble = UIKit.Panel(helper, Panel.Card, Anchor.BottomLeft, new Vector2(p ? 118 : 128, p ? 24 : 36), new Vector2(p ? 550 : 380, p ? 86 : 80)).Pivot(0, 0);
            var t = UIKit.Text(bubble.transform, tip, Anchor.Fill, default, default, p ? 16 : 15, Theme.Navy, false, TextAlignmentOptions.Center);
            t.rectTransform.offsetMin = new Vector2(16, 8); t.rectTransform.offsetMax = new Vector2(-16, -8);
            t.enableAutoSizing = true; t.fontSizeMin = 11; t.fontSizeMax = 15;
            var b = bubble.gameObject.AddComponent<Button>(); b.onClick.AddListener(HideHelper);
            Tween.Slide(helper, new Vector2(-460, 0), .5f);
        }

        void HideHelper()
        {
            if (!helper) return;
            var h = helper; helper = null;
            var start = h.anchoredPosition;
            Tween.Run(h, .35f, k => h.anchoredPosition = start + new Vector2(-460 * k, 0), Tween.InOut, 0, () => { if (h) Object.Destroy(h.gameObject); });
        }

        void Discover(int i)
        {
            var c = G.Species[Stage.creatures[i].id];
            var result = run.Discover(i);
            if (result == Discovery.AlreadyFound) return;
            G.Sound("found"); G.Voice(c.id);
            if (run.Complete && !finished)
            {   // record the clear right away, so closing or reloading on the last card cannot lose it
                finished = true;
                finishFirstClear = G.Journal.Best(G.Catalog.stages[region].id) == null;
                finishNewBest = run.Finish();
            }
            hintUntil = 0; hintSlot = -1; misses = 0; lastProgress = run.Elapsed; HideHelper();
            RefreshHud();
            // the camera glides to the creature, which bounces with a sparkle burst, then the card opens
            celebrating = true; celebratingSlot = i;
            pendingCard = true; pendingCardSpecies = c; pendingCardKind = result;
            var shield = UIKit.Img(Safe, "white", Anchor.Fill, default, default, Color.clear);
            shield.raycastTarget = true;
            var target = targets[i].anchoredPosition;
            float z0 = scene.Zoom, z1 = Mathf.Max(scene.Zoom, 2f); var p0 = scene.Pan;
            float baseScale = scene.WorldScale / scene.Zoom;
            Tween.Run(scene, .55f, k =>
            {
                float z = Mathf.Lerp(z0, z1, k);
                scene.SetView(z, Vector2.Lerp(p0, -target * baseScale * z1, k));
            }, Tween.InOut, 0, () =>
            {
                var screenPos = RectTransformUtility.WorldToScreenPoint(null, targets[i].position);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(Safe, screenPos, null, out var local);
                Burst.Play(Safe, local, 16, Theme.Gold, 140);
                Tween.Run(scene, .35f, _ => { }, Tween.Linear, 0, () =>
                {
                    if (shield) Object.Destroy(shield.gameObject);
                    celebrating = false; celebratingSlot = -1;
                    pendingCard = false; pendingCardSpecies = null;
                    ShowCard(c, result);
                });
            });
        }

        void ShowCard(Species c, Discovery result)
        {
            DiscoveryCard.Show(c, region, result, () =>
            {
                if (!run.Complete || !finished) return;
                G.Show(new ResultScreen(region, run.Stars, run.Elapsed, run.HintsUsed, finishNewBest, rankAtStart,
                    journalAtStart < G.Catalog.creatures.Length && G.Journal.found.Count >= G.Catalog.creatures.Length, finishFirstClear));
            });
        }
    }
}
