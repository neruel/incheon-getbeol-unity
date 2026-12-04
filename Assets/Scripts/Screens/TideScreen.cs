using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>
    /// Tide lab (educational concept, not a tide prediction): water floods and drains across the
    /// southern Ganghwa flats so players can see which ground is covered at high tide and exposed at low tide.
    /// </summary>
    public sealed class TideScreen : GameScreen
    {
        CoastScene scene;
        TideWater water;
        float level, goal, phase, drawnLevel = -1;
        int shownPct = -1;
        bool auto;
        TextMeshProUGUI caption, state, gaugeText;
        RectTransform gaugeFill;
        Button lowButton, highButton, autoButton;

        public override void Build()
        {
            bool p = UIKit.Portrait;
            drawnLevel = -1; shownPct = -1;
            scene = CoastScene.Create(Root, 1, false);
            var flats = UIKit.Node(scene.World, "Tide water", Anchor.Fill);
            flats.offsetMax = new Vector2(0, -CoastScene.H * .27f);   // from just under the horizon to the bottom edge
            water = flats.gameObject.AddComponent<TideWater>(); water.raycastTarget = false;
            UIKit.Img(Root, "fade_top", Anchor.Top, Vector2.zero, new Vector2(4000, 180), new Color(.08f, .2f, .26f, .5f));

            UIKit.Ribbon(Safe, "밀물과 썰물", "ocean", Anchor.TopLeft, new Vector2(6, -4), p ? 300 : 330, p ? 32 : 34).Pivot(0, 1);
            UIKit.Chip(Safe, "info", "교육용 개념 체험 · 실제 물때 예측이 아니에요", new Color(.15f, .27f, .33f, .85f), Theme.Ivory,
                Anchor.TopLeft, new Vector2(p ? 20 : 30, -92), 32, p ? 13 : 14).Pivot(0, 1);
            UIKit.Round(Safe, "map", Skin.Navy, Anchor.TopRight, new Vector2(p ? -18 : -20, -16), 58, () => G.Show(new MapScreen()), "지도").Pivot(1, 1);

            // gauge
            var gauge = UIKit.Panel(Safe, Panel.Glass, Anchor.Right, new Vector2(p ? -16 : -24, p ? 70 : 30), new Vector2(84, 340)).Pivot(1, .5f);
            UIKit.Text(gauge.transform, "만조", Anchor.Top, new Vector2(0, -16), new Vector2(80, 20), 14, Theme.Ivory, false, TextAlignmentOptions.Center);
            UIKit.Text(gauge.transform, "간조", Anchor.Bottom, new Vector2(0, 14), new Vector2(80, 20), 14, Theme.Ivory, false, TextAlignmentOptions.Center);
            UIKit.Sliced(gauge.transform, "bar", Anchor.Center, new Vector2(0, 0), new Vector2(22, 200), new Color(1, 1, 1, .16f), .92f);
            gaugeFill = UIKit.Sliced(gauge.transform, "bar", Anchor.Bottom, new Vector2(0, 50), new Vector2(22, 22), Theme.Sky, .92f).rectTransform;
            gaugeText = UIKit.Text(gauge.transform, "", Anchor.Bottom, new Vector2(0, -32), new Vector2(84, 22), 14, Theme.Gold, true, TextAlignmentOptions.Center);

            // bottom panel
            if (p)
            {
                var panel = UIKit.Panel(Safe, Panel.Paper, Anchor.Bottom, new Vector2(0, 16), new Vector2(672, 272)).Pivot(.5f, 0);
                state = UIKit.Text(panel.transform, "", Anchor.TopLeft, new Vector2(28, -18), new Vector2(616, 40), 28, Theme.Navy, true).Pivot(0, 1);
                caption = UIKit.Text(panel.transform, "", Anchor.TopLeft, new Vector2(28, -62), new Vector2(616, 86), 17, Theme.Ink).Pivot(0, 1);
                caption.enableAutoSizing = true; caption.fontSizeMin = 14; caption.fontSizeMax = 17;
                lowButton = UIKit.Pill(panel.transform, "썰물", "wave", Skin.Ivory, Anchor.Bottom, new Vector2(-208, 56), new Vector2(194, 64), () => { auto = false; goal = 0; Refresh(); }, 22).Pivot(.5f, 0);
                highButton = UIKit.Pill(panel.transform, "밀물", "tide", Skin.Ocean, Anchor.Bottom, new Vector2(0, 56), new Vector2(194, 64), () => { auto = false; goal = 1; Refresh(); }, 22).Pivot(.5f, 0);
                autoButton = UIKit.Pill(panel.transform, "자동", "refresh", Skin.Ivory, Anchor.Bottom, new Vector2(208, 56), new Vector2(194, 64), () => { auto = !auto; Refresh(); }, 22).Pivot(.5f, 0);
                UIKit.Text(panel.transform, "하루에 두 번씩, 약 12시간 25분 간격으로 반복돼요.", Anchor.Bottom, new Vector2(0, 18), new Vector2(620, 24), 14, Theme.Muted, false, TextAlignmentOptions.Center).Pivot(.5f, 0);
            }
            else
            {
                var panel = UIKit.Panel(Safe, Panel.Paper, Anchor.Bottom, new Vector2(0, 12), new Vector2(980, 150)).Pivot(.5f, 0);
                state = UIKit.Text(panel.transform, "", Anchor.TopLeft, new Vector2(32, -18), new Vector2(480, 36), 28, Theme.Navy, true).Pivot(0, 1);
                caption = UIKit.Text(panel.transform, "", Anchor.TopLeft, new Vector2(32, -58), new Vector2(490, 80), 16, Theme.Ink).Pivot(0, 1);
                caption.enableAutoSizing = true; caption.fontSizeMin = 13; caption.fontSizeMax = 16;
                lowButton = UIKit.Pill(panel.transform, "썰물", "wave", Skin.Ivory, Anchor.Right, new Vector2(-280, 14), new Vector2(150, 62), () => { auto = false; goal = 0; Refresh(); }, 23).Pivot(1, .5f);
                highButton = UIKit.Pill(panel.transform, "밀물", "tide", Skin.Ocean, Anchor.Right, new Vector2(-122, 14), new Vector2(150, 62), () => { auto = false; goal = 1; Refresh(); }, 23).Pivot(1, .5f);
                autoButton = UIKit.Pill(panel.transform, "자동", "refresh", Skin.Ivory, Anchor.Right, new Vector2(-24, 14), new Vector2(92, 62), () => { auto = !auto; Refresh(); }, 18).Pivot(1, .5f);
                UIKit.Text(panel.transform, "하루에 두 번씩, 약 12시간 25분 간격으로 반복돼요.", Anchor.BottomRight, new Vector2(-34, 22), new Vector2(410, 20), 13, Theme.Muted, false, TextAlignmentOptions.Center).Pivot(1, 0);
            }
            Refresh();
        }

        void Refresh()
        {
            bool high = goal > .5f;
            state.text = auto ? "물때 흐름 보기" : high ? "밀물 — 바닷물이 들어와요" : "썰물 — 갯벌이 드러나요";
            caption.text = high
                ? "바닷물이 갯골을 따라 먼저 차오른 뒤 펄 전체를 덮어요. 이때 게와 조개는 굴 속에 숨고, 물고기가 먹이를 찾아 들어와요. 도요새들은 높은 곳에서 쉬어요."
                : "바닷물이 빠지면 넓은 펄과 갯골이 드러나요. 갯벌 생물은 굴 밖으로 나와 먹이를 먹고, 도요새들이 이때를 노려요.";
            lowButton.image.sprite = UIKit.Sprite(!auto && !high ? "btn_green" : "btn_ivory");
            highButton.image.sprite = UIKit.Sprite(!auto && high ? "btn_ocean" : "btn_ivory");
            autoButton.image.sprite = UIKit.Sprite(auto ? "btn_gold" : "btn_ivory");
            Tint(lowButton, !auto && !high); Tint(highButton, !auto && high); Tint(autoButton, false);
        }

        static void Tint(Button b, bool on)
        {
            var c = on ? Color.white : Theme.Navy;
            foreach (var g in b.GetComponentsInChildren<Graphic>()) if (g != b.image) g.color = c;
        }

        public override void Tick(float dt)
        {
            bool still = G.Journal.still;
            scene.Tick(dt, still);
            if (auto) { phase += dt * .16f; goal = .5f - .5f * Mathf.Cos(phase); }
            level = Mathf.MoveTowards(level, goal, dt * (still ? 8 : auto ? 1 : .32f));
            if (!still || !Mathf.Approximately(level, drawnLevel)) { water.Draw(level, still ? 0 : Time.unscaledTime); drawnLevel = level; }
            gaugeFill.sizeDelta = new Vector2(22, Mathf.Lerp(22, 200, level));
            int pct = Mathf.RoundToInt(level * 100);
            if (pct != shownPct) { shownPct = pct; gaugeText.text = pct + "%"; }
            if (auto)
            {
                bool rising = Mathf.Sin(phase) > 0;
                state.text = rising ? "밀물 — 물이 차오르는 중" : "썰물 — 물이 빠지는 중";
            }
        }
    }
}
