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
        FieldRun run;
        CoastScene scene;
        RectTransform[] targets;
        Image[] arts;
        RectTransform hintRing, trayRoot;
        TextMeshProUGUI clock, foundText, clueText, clueLabel;
        Button hintButton;
        TextMeshProUGUI hintCount;
        Image[] slotRings, slotArts, slotChecks;
        float hintUntil, time;
        bool reveal, paused;
        int shownSecond = -1;
        // gestures
        bool tracking, dragging, multi;
        Vector2 press, last;

        Coast Stage => run.Stage;

        public FieldScreen(int region) { this.region = region; }

        public override void Build()
        {
            run = new FieldRun(G.Catalog.stages[region], G.Journal);
            scene = CoastScene.Create(Root, region);
            int n = Stage.creatures.Length;
            targets = new RectTransform[n]; arts = new Image[n];
            for (int i = 0; i < n; i++)
            {
                var spot = Stage.creatures[i];
                float size = Mathf.Max(51, spot.size * CoastScene.W / 100);
                var img = UIKit.Img(scene.Creatures, "Creatures/" + spot.id, Anchor.Center, CoastScene.FromPercent(spot.x, spot.y), new Vector2(size, size),
                    new Color(1, 1, 1, spot.alpha <= 0 ? 1 : spot.alpha), true);
                // soft contact shadow so specimens sit in the mud instead of floating on it
                var shadow = UIKit.Img(img.transform, "shadow", Anchor.Bottom, new Vector2(0, size * .08f), new Vector2(size * .9f, size * .2f), new Color(0, 0, 0, .35f));
                shadow.transform.SetAsFirstSibling();
                targets[i] = img.rectTransform; arts[i] = img;
            }
            hintRing = UIKit.Img(scene.Creatures, "ring", Anchor.Center, Vector2.zero, new Vector2(120, 120), Theme.Gold).rectTransform;
            hintRing.gameObject.SetActive(false);
            BuildHud();
            if (!G.Journal.introduced)
                Dialogs.Message("첫 탐험", "아래 <b>관찰 단서</b>를 읽고 단서에 맞는 생물을 찾아 눌러 보세요.\n그림을 끌어 움직이고, 휠이나 두 손가락으로 확대할 수 있어요.", "탐험 시작",
                    () => { G.Journal.introduced = true; G.SaveJournal(); });
        }

        // ------------------------------------------------------------------ HUD
        void BuildHud()
        {
            // top-left status pill
            var status = UIKit.Panel(Safe, Panel.Glass, Anchor.TopLeft, new Vector2(16, -14), new Vector2(470, 68)).Pivot(0, 1);
            UIKit.Img(status.transform, "badge_" + Stage.id, Anchor.Left, new Vector2(8, 0), new Vector2(58, 58));
            UIKit.Text(status.transform, "STAGE 0" + (region + 1), Anchor.TopLeft, new Vector2(76, -9), new Vector2(160, 20), 13, Theme.Gold);
            UIKit.Text(status.transform, Theme.RegionShort[region] + " 갯벌", Anchor.TopLeft, new Vector2(76, -26), new Vector2(170, 34), 24, Theme.Ivory, true);
            UIKit.Img(status.transform, "white", Anchor.Left, new Vector2(240, 0), new Vector2(2, 40), new Color(1, 1, 1, .2f));
            UIKit.Img(status.transform, "i_clock", Anchor.Left, new Vector2(256, 0), new Vector2(24, 24), Theme.Gold);
            clock = UIKit.Text(status.transform, "05:00", Anchor.Left, new Vector2(286, 0), new Vector2(110, 40), 25, Theme.Gold, true).Pivot(0, .5f);
            clock.textWrappingMode = TextWrappingModes.NoWrap;
            UIKit.Img(status.transform, "i_check", Anchor.Left, new Vector2(386, 0), new Vector2(22, 22), Theme.Sky);
            foundText = UIKit.Text(status.transform, "0/6", Anchor.Left, new Vector2(414, 0), new Vector2(70, 40), 24, Theme.Ivory, true).Pivot(0, .5f);

            // top-right actions
            UIKit.Round(Safe, "map", Skin.Navy, Anchor.TopRight, new Vector2(-20, -16), 56, LeaveToMap, "지도").Pivot(1, 1);
            UIKit.Round(Safe, "gear", Skin.Navy, Anchor.TopRight, new Vector2(-96, -16), 56, () => Dialogs.Settings(), "설정").Pivot(1, 1);
            UIKit.Round(Safe, "book", Skin.Ivory, Anchor.TopRight, new Vector2(-172, -16), 56,
                () => { var layer = G.OpenModal(.88f); JournalBook.Build(layer, region, G.CloseModal); }, "도감").Pivot(1, 1);

            // right-side view controls
            UIKit.Round(Safe, "plus", Skin.Navy, Anchor.Right, new Vector2(-24, 64), 50, () => scene.ZoomAt(scene.Zoom * 1.4f, Vector2.zero)).Pivot(1, .5f);
            UIKit.Round(Safe, "minus", Skin.Navy, Anchor.Right, new Vector2(-24, 6), 50, () => scene.ZoomAt(scene.Zoom / 1.4f, Vector2.zero)).Pivot(1, .5f);
            UIKit.Round(Safe, "fit", Skin.Navy, Anchor.Right, new Vector2(-24, -52), 50, () => scene.SetView(1, Vector2.zero), "전체").Pivot(1, .5f);

            // bottom tray: clue + specimen slots + hint
            var tray = UIKit.Panel(Safe, Panel.Paper, Anchor.Bottom, new Vector2(0, 10), new Vector2(640, 126)).Pivot(.5f, 0);
            trayRoot = tray.rectTransform;
            clueLabel = UIKit.Text(tray.transform, "관찰 단서", Anchor.TopLeft, new Vector2(30, -16), new Vector2(120, 24), 15, Theme.Green);
            clueText = UIKit.Text(tray.transform, "", Anchor.TopLeft, new Vector2(30, -36), new Vector2(480, 30), 21, Theme.Navy, true);
            clueText.textWrappingMode = TextWrappingModes.NoWrap; clueText.enableAutoSizing = true; clueText.fontSizeMin = 15; clueText.fontSizeMax = 21;
            int n = Stage.creatures.Length;
            slotRings = new Image[n]; slotArts = new Image[n]; slotChecks = new Image[n];
            for (int i = 0; i < n; i++)
            {
                int k = i;
                var slot = UIKit.Img(tray.transform, "slot", Anchor.BottomLeft, new Vector2(26 + i * 64, 12), new Vector2(58, 58)).Pivot(0, 0);
                slot.raycastTarget = true;
                var b = slot.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; slot.gameObject.AddComponent<ButtonFeel>();
                b.onClick.AddListener(() => SlotPressed(k));
                slotRings[i] = UIKit.Img(slot.transform, "ring", Anchor.Center, new Vector2(0, 1), new Vector2(62, 62), Theme.Gold);
                slotArts[i] = UIKit.Img(slot.transform, "Creatures/" + Stage.creatures[i].id, Anchor.Center, new Vector2(0, 2), new Vector2(42, 42), Theme.Locked, true);
                slotChecks[i] = UIKit.Img(slot.transform, "disc", Anchor.TopRight, new Vector2(4, 4), new Vector2(22, 22), Theme.Green);
                UIKit.Img(slotChecks[i].transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(14, 14), Color.white);
            }
            hintButton = UIKit.Round(tray.transform, "search", Skin.Gold, Anchor.BottomRight, new Vector2(-22, 20), 68, UseHint).Pivot(1, 0);
            var badge = UIKit.Img(hintButton.transform, "disc", Anchor.TopRight, new Vector2(6, 6), new Vector2(28, 28), Theme.Coral);
            hintCount = UIKit.Text(badge.transform, "3", Anchor.Fill, default, default, 16, Color.white, true, TextAlignmentOptions.Center);
            UIKit.Text(tray.transform, "위치 힌트", Anchor.BottomRight, new Vector2(-17, 2), new Vector2(80, 16), 12, Theme.Muted, false, TextAlignmentOptions.Center).Pivot(1, 0);
            Tween.Slide(trayRoot, new Vector2(0, -160), .5f, .2f);
            RefreshHud();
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
            hintButton.interactable = run.HintsLeft > 0 && !run.Complete;
        }

        void SlotPressed(int i)
        {
            if (run.IsFound(i)) { DiscoveryCard.Show(G.Species[Stage.creatures[i].id], region, Discovery.AlreadyFound, null); return; }
            run.Selected = i; RefreshHud();
        }

        void UseHint()
        {
            if (!run.UseHint()) return;
            G.Sound("hint");
            hintUntil = run.Elapsed + 3.2f;
            var pos = CoastScene.FromPercent(Stage.creatures[run.Selected].x, Stage.creatures[run.Selected].y);
            if (scene.Zoom > 1.01f) scene.Focus(pos);
            RefreshHud();
        }

        void LeaveToMap()
        {
            Dialogs.Choice("지도로 돌아갈까요?", "발견한 생물은 도감에 그대로 남아요.\n이번 탐험의 시간 기록은 종료됩니다.", "계속 탐험", null, "지도로", () => G.Show(new MapScreen()));
        }

        public override void ModalChanged(bool open) { paused = open; tracking = false; }

        // ------------------------------------------------------------------ loop
        public override void Tick(float dt)
        {
            bool still = G.Journal.still;
            scene.Tick(dt, still);
            if (!still) time += dt;
            if (!paused && Application.isFocused && !run.Complete)
            {
                if (run.Tick(dt)) OnTimeout();
                Gestures();
            }
            int second = Mathf.CeilToInt(run.Remaining);
            if (second != shownSecond || run.TimedOut)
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
                "계속 찾기", null, "남은 위치 보기", () => { reveal = true; scene.SetView(1, Vector2.zero); }, "ocean");
        }

        void Animate(bool still)
        {
            for (int i = 0; i < run.Total; i++)
            {
                var spot = Stage.creatures[i]; var art = targets[i];
                string motion = G.Species[spot.id].motion;
                float phase = time * 2 + i;
                Vector2 pos = CoastScene.FromPercent(spot.x, spot.y);
                float angle = -spot.rotate;
                if (!still)
                {
                    if (motion == "scuttle") pos.x += Mathf.Sin(phase * .6f) * 6;
                    if (motion == "jump") pos.y += Mathf.Pow(Mathf.Max(0, Mathf.Sin(phase)), 5) * 9;
                    if (motion == "bob" || motion == "wave" || motion == "sway" || motion == "wriggle") angle += Mathf.Sin(phase) * (motion == "bob" ? 2 : 4);
                }
                // burrowers duck into their holes briefly; never while a hint or reveal points at them
                bool hidden = motion == "burrow" && !still && !reveal && !(i == run.Selected && run.Elapsed < hintUntil) && (time + i) % 8 > 6.9f;
                art.gameObject.SetActive(!run.IsFound(i));
                arts[i].enabled = !hidden;
                art.anchoredPosition = pos; art.localRotation = Quaternion.Euler(0, 0, angle);
                if (reveal && !run.IsFound(i) && art.childCount < 2)
                    UIKit.Img(art, "ring", Anchor.Center, Vector2.zero, art.sizeDelta * 1.5f, Theme.Gold);
            }
            bool hint = run.Elapsed < hintUntil && !run.IsFound(run.Selected);
            hintRing.gameObject.SetActive(hint);
            if (hint)
            {
                var s = Stage.creatures[run.Selected];
                hintRing.anchoredPosition = CoastScene.FromPercent(s.x, s.y);
                float k = 1 + Mathf.Sin(Time.unscaledTime * 6) * .08f;
                float size = Mathf.Max(90, s.size * CoastScene.W / 100 * 1.8f);
                hintRing.sizeDelta = new Vector2(size, size) * k;
            }
        }

        // ------------------------------------------------------------------ QA hooks (developer only, see QAHooks)
        public void QADiscover(int slot) { if (slot >= 0 && slot < run.Total && !run.IsFound(slot)) Discover(slot); }
        public void QAHint() => UseHint();
        public void QAZoom(float zoom) => scene.SetView(zoom, Vector2.zero);
        public void QASkip(int seconds) { for (int i = 0; i < seconds; i++) if (run.Tick(1)) { OnTimeout(); break; } }
        /// <summary>Screen position of a creature (for automated click tests).</summary>
        public Vector2 QAScreenPoint(int slot) => RectTransformUtility.WorldToScreenPoint(null, targets[slot].position);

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
            if (best >= 0) Discover(best);
        }

        void Discover(int i)
        {
            var c = G.Species[Stage.creatures[i].id];
            var result = run.Discover(i);
            if (result == Discovery.AlreadyFound) return;
            G.Sound("found");
            hintUntil = 0;
            // pop where the creature was
            var screenPos = RectTransformUtility.WorldToScreenPoint(null, targets[i].position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Safe, screenPos, null, out var local);
            Burst.Play(Safe, local, 14, Theme.Gold, 120);
            RefreshHud();
            DiscoveryCard.Show(c, region, result, () =>
            {
                if (!run.Complete) return;
                bool newBest = run.Finish();
                G.Sound("clear");
                G.Show(new ResultScreen(region, run.Stars, run.Elapsed, run.HintsUsed, newBest));
            });
        }
    }
}
