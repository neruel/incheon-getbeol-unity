using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>SCREEN 02 — illustrated Incheon coastal atlas with three expedition sites.</summary>
    public sealed class MapScreen : GameScreen
    {
        // Pin positions as percentages of the map painting (from the top-left).
        static readonly Vector2[] Pins = { new Vector2(70, 77), new Vector2(27, 31), new Vector2(23, 52) };
        // Where the label card sits relative to its pin.
        static readonly Vector2[] CardOffset = { new Vector2(-196, 40), new Vector2(190, 6), new Vector2(-12, -122) };
        RectTransform[] pins = new RectTransform[3];
        float t;

        public override void Build()
        {
            bool p = UIKit.Portrait;
            pins = new RectTransform[3];
            var holder = UIKit.Node(Root, "Atlas");
            var map = UIKit.Img(holder, "Art/map", Anchor.Center, Vector2.zero, new Vector2(1672, 941));
            var fit = map.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 1672f / 941f;
            UIKit.Img(Root, "vignette", Anchor.Fill, default, default, new Color(1, 1, 1, p ? .68f : .55f));
            UIKit.Img(Root, "fade_top", Anchor.Top, Vector2.zero, new Vector2(4000, p ? 210 : 170), new Color(.08f, .2f, .26f, .55f));

            UIKit.Ribbon(Safe, "탐험 지도", "green", Anchor.TopLeft, new Vector2(p ? 6 : 10, -6), p ? 260 : 340, p ? 32 : 34).pivot = new Vector2(0, 1);
            UIKit.Chip(Safe, "info", "교육용 일러스트 지도 · 실제 축척과 지형은 다를 수 있어요", new Color(.1f, .2f, .25f, .82f), Theme.Ivory,
                Anchor.TopLeft, new Vector2(p ? 18 : 30, p ? -92 : -90), 30, 13).Pivot(0, 1);

            if (p)
            {
                UIKit.Round(Safe, "home", Skin.Navy, Anchor.TopRight, new Vector2(-16, -18), 54, () => G.Show(new TitleScreen()), "처음으로").Pivot(1, 1);
                UIKit.Round(Safe, "gear", Skin.Navy, Anchor.TopRight, new Vector2(-84, -18), 54, () => Dialogs.Settings(), "설정").Pivot(1, 1);
                UIKit.Round(Safe, "book", Skin.Ivory, Anchor.TopRight, new Vector2(-152, -18), 54, () => G.Show(new JournalScreen(-1, () => G.Show(new MapScreen()))), "도감").Pivot(1, 1);
                UIKit.Round(Safe, "camera", Skin.Coral, Anchor.TopRight, new Vector2(-220, -18), 54, () => Dialogs.Postcards(), "엽서함").Pivot(1, 1);

                BuildPortraitStages();

                int total = G.Journal.found.Count;
                otter = UIKit.Mascot(Safe, asleep ? "sleep" : "walk2", Anchor.BottomLeft, new Vector2(26, 114), 104).Pivot(0, 0);
                zzz = UIKit.Text(otter.transform, "Zz", Anchor.TopRight, new Vector2(18, 10), new Vector2(60, 34), 24, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
                zzz.gameObject.SetActive(asleep);

                var card = UIKit.Panel(Safe, Panel.Glass, Anchor.BottomLeft, new Vector2(20, 20), new Vector2(328, 80));
                card.rectTransform.pivot = Vector2.zero;
                UIKit.Img(card.transform, "i_book", Anchor.Left, new Vector2(36, 0), new Vector2(32, 32), Theme.Gold);
                UIKit.Text(card.transform, "생태 도감", Anchor.TopLeft, new Vector2(70, -12), new Vector2(140, 26), 17, Theme.Alpha(Theme.Ivory, .85f));
                UIKit.Text(card.transform, total + " / 18", Anchor.TopRight, new Vector2(-24, -10), new Vector2(110, 30), 22, Theme.Gold, true, TextAlignmentOptions.Right);
                UIKit.Bar(card.transform, Anchor.BottomLeft, new Vector2(70, 18), new Vector2(232, 12), total / 18f, Theme.Gold, new Color(1, 1, 1, .16f));

                UIKit.Pill(Safe, "밀물과 썰물 실험", "tide", Skin.Ocean, Anchor.BottomRight, new Vector2(-20, 20), new Vector2(328, 80), () => G.Show(new TideScreen()), 23).Pivot(1, 0);
            }
            else
            {
                UIKit.Round(Safe, "home", Skin.Navy, Anchor.TopRight, new Vector2(-24, -20), 58, () => G.Show(new TitleScreen()), "처음으로").Pivot(1, 1);
                UIKit.Round(Safe, "gear", Skin.Navy, Anchor.TopRight, new Vector2(-104, -20), 58, () => Dialogs.Settings(), "설정").Pivot(1, 1);
                UIKit.Round(Safe, "book", Skin.Ivory, Anchor.TopRight, new Vector2(-184, -20), 58, () => G.Show(new JournalScreen(-1, () => G.Show(new MapScreen()))), "생태 도감").Pivot(1, 1);
                UIKit.Round(Safe, "camera", Skin.Coral, Anchor.TopRight, new Vector2(-264, -20), 58, () => Dialogs.Postcards(), "엽서함").Pivot(1, 1);

                Route(map.rectTransform);
                for (int i = 0; i < 3; i++) Marker(map.rectTransform, i);

                int total = G.Journal.found.Count;
                otter = UIKit.Mascot(Safe, asleep ? "sleep" : "walk2", Anchor.BottomLeft, new Vector2(300, 60), 112).Pivot(0, 0);
                zzz = UIKit.Text(otter.transform, "Zz", Anchor.TopRight, new Vector2(18, 10), new Vector2(60, 34), 26, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
                zzz.gameObject.SetActive(asleep);
                var card = UIKit.Panel(Safe, Panel.Glass, Anchor.BottomLeft, new Vector2(22, 22), new Vector2(330, 76));
                card.rectTransform.pivot = Vector2.zero;
                UIKit.Img(card.transform, "i_book", Anchor.Left, new Vector2(40, 0), new Vector2(34, 34), Theme.Gold);
                UIKit.Text(card.transform, "생태 도감", Anchor.TopLeft, new Vector2(76, -10), new Vector2(160, 26), 17, Theme.Alpha(Theme.Ivory, .85f));
                UIKit.Text(card.transform, total + " / 18", Anchor.TopRight, new Vector2(-28, -8), new Vector2(120, 30), 22, Theme.Gold, true, TextAlignmentOptions.Right);
                UIKit.Bar(card.transform, Anchor.BottomLeft, new Vector2(76, 16), new Vector2(226, 12), total / 18f, Theme.Gold, new Color(1, 1, 1, .16f));

                UIKit.Pill(Safe, "밀물과 썰물 실험", "tide", Skin.Ocean, Anchor.BottomRight, new Vector2(-22, 22), new Vector2(290, 72), () => G.Show(new TideScreen()), 24).Pivot(1, 0);
            }
        }

        void BuildPortraitStages()
        {
            float[] ys = { 236, 26, -184 };
            // vertical dotted expedition trail between stage cards
            for (int s = 0; s < 2; s++)
            {
                var dotColor = G.Journal.Best(G.Catalog.stages[s + 1].id) != null ? Theme.Gold : Theme.Ivory;
                for (int k = 0; k < 3; k++)
                {
                    float y = Mathf.Lerp(ys[s] - 90, ys[s + 1] + 90, (k + 1) / 4f);
                    UIKit.Img(Safe, "dot", Anchor.Center, new Vector2(0, y), new Vector2(13, 13), Theme.Alpha(Theme.Navy, .38f));
                    UIKit.Img(Safe, "dot", Anchor.Center, new Vector2(0, y), new Vector2(9, 9), Theme.Alpha(dotColor, .9f));
                }
            }
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var stage = G.Catalog.stages[i];
                int found = G.Collected(stage);
                var best = G.Journal.Best(stage.id);
                var color = Theme.RegionColor[i];

                var card = UIKit.Panel(Safe, Panel.Card, Anchor.Center, new Vector2(0, ys[i]), new Vector2(624, 164));
                var button = card.gameObject.AddComponent<Button>(); card.gameObject.AddComponent<ButtonFeel>();
                button.onClick.AddListener(() => Brief(idx));

                var badge = UIKit.Img(card.transform, "badge_" + stage.id, Anchor.Left, new Vector2(24, 0), new Vector2(104, 104));
                if (best != null)
                {
                    var check = UIKit.Img(badge.transform, "disc", Anchor.TopRight, new Vector2(4, 4), new Vector2(28, 28), Theme.Green);
                    UIKit.Img(check.transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(16, 16), Color.white);
                }
                UIKit.Sliced(card.transform, "bar", Anchor.TopLeft, new Vector2(148, -38), new Vector2(52, 26), color, 1f).Pivot(0, .5f);
                UIKit.Text(card.transform, "0" + (i + 1), Anchor.TopLeft, new Vector2(148, -38), new Vector2(52, 26), 14, Color.white, true, TextAlignmentOptions.Midline).Pivot(0, .5f);
                UIKit.Text(card.transform, Theme.RegionShort[i], Anchor.TopLeft, new Vector2(212, -38), new Vector2(300, 44), 32, Theme.Navy, true, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
                UIKit.Text(card.transform, Theme.RegionTheme[i], Anchor.TopLeft, new Vector2(148, -66), new Vector2(440, 28), 17, Theme.Muted).Pivot(0, 1);
                UIKit.Bar(card.transform, Anchor.BottomLeft, new Vector2(148, 30), new Vector2(204, 14), found / 6f, color);
                UIKit.Text(card.transform, found + " / 6", Anchor.BottomLeft, new Vector2(364, 22), new Vector2(70, 28), 18, Theme.Ink, true).rectTransform.pivot = Vector2.zero;
                for (int s = 0; s < 3; s++)
                    UIKit.Img(card.transform, best != null && s < best.stars ? "star_on" : "star_off", Anchor.BottomRight, new Vector2(-22 - (2 - s) * 32, 20), new Vector2(32, 32),
                        best != null && s < best.stars ? Color.white : new Color(.55f, .5f, .4f, .55f));
                if (best == null)
                {
                    var tag = UIKit.Chip(card.transform, null, "NEW", Theme.Coral, Color.white, Anchor.TopRight, new Vector2(10, 12), 26, 14);
                    tag.pivot = new Vector2(1, 1);
                    tag.localRotation = Quaternion.Euler(0, 0, -6);
                }
                Tween.Pop(card.transform, .45f, .08f + i * .1f, .86f);
            }
        }

        static Vector2 PinFrac(int i) => new Vector2(Pins[i].x / 100f, 1f - Pins[i].y / 100f);

        static Vector2 QuadBezier(Vector2 a, Vector2 c, Vector2 b, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * c + t * t * b;
        }

        void Route(RectTransform map)
        {
            var route = UIKit.Node(map, "Route");
            // the painting's own pixel size: map.sizeDelta is unusable here because the AspectRatioFitter
            // switches the image to stretch anchors (sizeDelta ~ 0), which made every dot position NaN
            var mapSize = new Vector2(1672, 941);
            var dots = new List<(Vector2 uv, Color color)>();
            const int samples = 64;
            const float spacing = 22f;
            const float margin = 20f;

            for (int s = 0; s < 2; s++)
            {
                var a = Vector2.Scale(PinFrac(s), mapSize);
                var b = Vector2.Scale(PinFrac(s + 1), mapSize);
                var delta = b - a;
                float len = delta.magnitude;
                if (len < 1f) continue;

                float side = s % 2 == 0 ? 1f : -1f;
                var perp = new Vector2(-delta.y, delta.x) / len;
                var ctrl = (a + b) * .5f + perp * (len * .18f * side);

                var pts = new Vector2[samples + 1];
                var arc = new float[samples + 1];
                pts[0] = a;
                for (int k = 1; k <= samples; k++)
                {
                    pts[k] = QuadBezier(a, ctrl, b, k / (float)samples);
                    arc[k] = arc[k - 1] + Vector2.Distance(pts[k - 1], pts[k]);
                }

                float totalLen = arc[samples];
                float usable = totalLen - margin * 2f;
                if (usable <= 0f) continue;

                int count = Mathf.Max(1, Mathf.RoundToInt(usable / spacing));
                float step = usable / count;
                var color = G.Journal.Best(G.Catalog.stages[s + 1].id) != null ? Theme.Gold : Theme.Ivory;

                int j = 1;
                for (int k = 0; k <= count; k++)
                {
                    float target = margin + k * step;
                    while (j < samples && arc[j] < target) j++;
                    float segLen = arc[j] - arc[j - 1];
                    float frac = segLen > 0f ? (target - arc[j - 1]) / segLen : 0f;
                    var pos = Vector2.Lerp(pts[j - 1], pts[j], frac);
                    dots.Add((new Vector2(pos.x / mapSize.x, pos.y / mapSize.y), color));
                }
            }

            float delayStep = dots.Count > 1 ? Mathf.Min(.02f, .85f / dots.Count) : 0f;
            for (int k = 0; k < dots.Count; k++)
            {
                var node = UIKit.Node(route, "Dot", Anchor.Center, Vector2.zero, Vector2.zero);
                node.anchorMin = node.anchorMax = dots[k].uv;
                var backColor = Theme.Alpha(Theme.Navy, .35f);
                var frontColor = Theme.Alpha(dots[k].color, .85f);
                var back = UIKit.Img(node, "dot", Anchor.Center, Vector2.zero, new Vector2(13, 13), backColor);
                var front = UIKit.Img(node, "dot", Anchor.Center, Vector2.zero, new Vector2(9, 9), frontColor);
                Tween.Run(front, .25f, a =>
                {
                    var bc = backColor; bc.a *= a; back.color = bc;
                    var fc = frontColor; fc.a *= a; front.color = fc;
                }, Tween.OutCubic, k * delayStep);
            }
        }

        void Marker(RectTransform map, int i)
        {
            var stage = G.Catalog.stages[i];
            var anchor = UIKit.Node(map, stage.id, Anchor.Center, Vector2.zero, Vector2.zero);
            anchor.anchorMin = anchor.anchorMax = PinFrac(i);
            pins[i] = anchor;
            var holder = UIKit.Node(anchor, "Holder", Anchor.Center, Vector2.zero, Vector2.zero);

            int found = G.Collected(stage);
            var best = G.Journal.Best(stage.id);
            var color = Theme.RegionColor[i];

            var cardPos = CardOffset[i];
            var card = UIKit.Panel(holder, Panel.Card, Anchor.Center, cardPos, new Vector2(272, 118));
            var button = card.gameObject.AddComponent<Button>(); card.gameObject.AddComponent<ButtonFeel>();
            button.onClick.AddListener(() => Brief(i));
            // header row: number chip and region name centred on the same line (y = -32)
            UIKit.Sliced(card.transform, "bar", Anchor.TopLeft, new Vector2(18, -32), new Vector2(46, 24), color, 1f).Pivot(0, .5f);
            UIKit.Text(card.transform, "0" + (i + 1), Anchor.TopLeft, new Vector2(18, -32), new Vector2(46, 24), 13, Color.white, true, TextAlignmentOptions.Midline).Pivot(0, .5f);
            UIKit.Text(card.transform, Theme.RegionShort[i], Anchor.TopLeft, new Vector2(74, -32), new Vector2(180, 40), 28, Theme.Navy, true, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
            UIKit.Text(card.transform, Theme.RegionTheme[i], Anchor.TopLeft, new Vector2(18, -54), new Vector2(240, 22), 15, Theme.Muted).Pivot(0, 1);
            UIKit.Bar(card.transform, Anchor.BottomLeft, new Vector2(18, 22), new Vector2(116, 12), found / 6f, color);
            UIKit.Text(card.transform, found + "/6", Anchor.BottomLeft, new Vector2(142, 14), new Vector2(50, 26), 16, Theme.Ink).rectTransform.pivot = Vector2.zero;
            for (int s = 0; s < 3; s++)
                UIKit.Img(card.transform, best != null && s < best.stars ? "star_on" : "star_off", Anchor.BottomRight, new Vector2(-16 - (2 - s) * 25, 12), new Vector2(26, 26),
                    best != null && s < best.stars ? Color.white : new Color(.55f, .5f, .4f, .55f));
            if (best == null)
            {
                // corner tag sits on the card's edge so it never collides with long region names
                var badge = UIKit.Chip(card.transform, null, "NEW", Theme.Coral, Color.white, Anchor.TopRight, new Vector2(10, 12), 24, 13);
                badge.pivot = new Vector2(1, 1);
                badge.localRotation = Quaternion.Euler(0, 0, -6);
            }

            var pin = UIKit.Img(holder, "mappin", Anchor.Center, new Vector2(0, 34), new Vector2(64, 80));
            pin.raycastTarget = true; pin.gameObject.AddComponent<Button>().onClick.AddListener(() => Brief(i));
            UIKit.Img(pin.transform, "badge_" + stage.id, Anchor.Top, new Vector2(0, -4), new Vector2(50, 50));
            if (best != null)
            {
                var check = UIKit.Img(pin.transform, "disc", Anchor.TopRight, new Vector2(4, 4), new Vector2(24, 24), Theme.Green);
                UIKit.Img(check.transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(14, 14), Color.white);
            }
            Tween.Pop(holder, .5f, .15f + i * .12f, .4f);
        }

        public void QABrief(int i) => Brief(i);

        /// <summary>Expedition brief: what this coast teaches, its six targets, record and start.</summary>
        void Brief(int i)
        {
            var stage = G.Catalog.stages[i];
            bool portrait = UIKit.Portrait;
            var p = Dialogs.Frame(stage.name, i == 0 ? "ocean" : i == 1 ? "green" : "coral", portrait ? new Vector2(652, 920) : new Vector2(900, 500));
            G.RebuildModal = () => Brief(i);
            var best = G.Journal.Best(stage.id);
            string record = best == null ? "아직 기록이 없어요" : "최고 기록  " + Theme.Clock(best.seconds) + "   ·   별 " + best.stars + "개";
            if (portrait)
            {
                UIKit.Sliced(p, "card", Anchor.Top, new Vector2(0, -56), new Vector2(588, 264), null, 1f).Pivot(.5f, 1);
                var art = UIKit.Img(p, "Art/" + stage.id, Anchor.Top, new Vector2(0, -66), new Vector2(568, 244)).Pivot(.5f, 1);
                art.preserveAspect = false;
                UIKit.Img(p, "badge_" + stage.id, Anchor.TopLeft, new Vector2(18, -42), new Vector2(80, 80)).Pivot(0, 1);
                UIKit.Text(p, "STAGE 0" + (i + 1) + "  ·  " + Theme.RegionTheme[i], Anchor.TopLeft, new Vector2(32, -334), new Vector2(588, 26), 16, Theme.RegionColor[i]).Pivot(0, 1);
                var sub = UIKit.Text(p, stage.subtitle, Anchor.TopLeft, new Vector2(32, -364), new Vector2(588, 42), 26, Theme.Navy, true).Pivot(0, 1);
                float sh = Mathf.Min(56, sub.GetPreferredValues(stage.subtitle, 588, 0).y);
                sub.rectTransform.sizeDelta = new Vector2(588, sh);
                UIKit.Text(p, Lesson(i), Anchor.TopLeft, new Vector2(32, -364 - sh - 12), new Vector2(588, 86), 18, Theme.Ink).Pivot(0, 1);

                UIKit.Text(p, "찾아야 할 생물", Anchor.TopLeft, new Vector2(32, -504), new Vector2(300, 26), 17, Theme.Muted).Pivot(0, 1);
                for (int k = 0; k < stage.creatures.Length; k++)
                {
                    var id = stage.creatures[k].id; bool known = G.Journal.found.Contains(id);
                    var slot = UIKit.Img(p, "slot", Anchor.TopLeft, new Vector2(36 + k * 98, -536), new Vector2(86, 86)).Pivot(0, 1);
                    UIKit.Img(slot.transform, "Creatures/" + id, Anchor.Center, new Vector2(0, 2), new Vector2(62, 62), known ? Color.white : Theme.Locked, true);
                }
                UIKit.Chip(p, "clock", record, Theme.Alpha(Theme.Mud, .22f), Theme.Ink, Anchor.TopLeft, new Vector2(32, -640), 38, 16).pivot = new Vector2(0, 1);
                UIKit.Chip(p, "clock", "제한 시간 " + (stage.timeLimit / 60) + "분 · 시간이 지나도 계속 탐험", Theme.Alpha(Theme.Sky, .3f), Theme.Ink, Anchor.TopLeft, new Vector2(32, -688), 38, 16).pivot = new Vector2(0, 1);

                UIKit.Pill(p, "현장 안내", "pin", Skin.Ivory, Anchor.BottomLeft, new Vector2(32, 114), new Vector2(286, 62), () => Dialogs.Visit(i, () => Brief(i)), 21).Pivot(0, 0);
                UIKit.Pill(p, "과학 노트", "leaf", Skin.Ivory, Anchor.BottomRight, new Vector2(-32, 114), new Vector2(286, 62), () => ScienceNotes.Show(i, () => Brief(i)), 21).Pivot(1, 0);
                UIKit.Pill(p, "탐험 출발", "compass", Skin.Gold, Anchor.Bottom, new Vector2(0, 28), new Vector2(588, 74), () => G.Show(new FieldScreen(i)), 30).Pivot(.5f, 0);
                return;
            }
            // framed painting (card frame + inset image), badge pinned to its top-left corner
            UIKit.Sliced(p, "card", Anchor.TopLeft, new Vector2(32, -58), new Vector2(396, 230), null, 1f).Pivot(0, 1);
            var artL = UIKit.Img(p, "Art/" + stage.id, Anchor.TopLeft, new Vector2(42, -68), new Vector2(376, 210)).Pivot(0, 1);
            artL.preserveAspect = false;
            UIKit.Img(p, "badge_" + stage.id, Anchor.TopLeft, new Vector2(16, -44), new Vector2(76, 76)).Pivot(0, 1);
            UIKit.Text(p, "STAGE 0" + (i + 1) + "  ·  " + Theme.RegionTheme[i], Anchor.TopLeft, new Vector2(452, -66), new Vector2(410, 26), 16, Theme.RegionColor[i]).Pivot(0, 1);
            var subL = UIKit.Text(p, stage.subtitle, Anchor.TopLeft, new Vector2(452, -94), new Vector2(410, 64), 26, Theme.Navy, true).Pivot(0, 1);
            float shL = Mathf.Min(64, subL.GetPreferredValues(stage.subtitle, 410, 0).y);
            subL.rectTransform.sizeDelta = new Vector2(410, shL);
            UIKit.Text(p, Lesson(i), Anchor.TopLeft, new Vector2(452, -94 - shL - 14), new Vector2(410, 100), 17, Theme.Ink).Pivot(0, 1);

            UIKit.Text(p, "찾아야 할 생물", Anchor.TopLeft, new Vector2(44, -300), new Vector2(300, 26), 17, Theme.Muted);
            for (int k = 0; k < stage.creatures.Length; k++)
            {
                var id = stage.creatures[k].id; bool known = G.Journal.found.Contains(id);
                var slot = UIKit.Img(p, "slot", Anchor.TopLeft, new Vector2(40 + k * 66, -330), new Vector2(60, 60));
                UIKit.Img(slot.transform, "Creatures/" + id, Anchor.Center, new Vector2(0, 2), new Vector2(42, 42), known ? Color.white : Theme.Locked, true);
            }
            UIKit.Chip(p, "clock", record, Theme.Alpha(Theme.Mud, .22f), Theme.Ink, Anchor.TopLeft, new Vector2(450, -300), 36, 16).pivot = new Vector2(0, 1);
            UIKit.Chip(p, "clock", "제한 시간 " + (stage.timeLimit / 60) + "분 · 시간이 지나도 계속 탐험", Theme.Alpha(Theme.Sky, .3f), Theme.Ink, Anchor.TopLeft, new Vector2(450, -344), 36, 16).pivot = new Vector2(0, 1);

            UIKit.Pill(p, "탐험 출발", "compass", Skin.Gold, Anchor.BottomRight, new Vector2(-40, 32), new Vector2(260, 72), () => G.Show(new FieldScreen(i)), 30).Pivot(1, 0);
            UIKit.Pill(p, "현장 안내", "pin", Skin.Ivory, Anchor.BottomLeft, new Vector2(40, 34), new Vector2(200, 62), () => Dialogs.Visit(i, () => Brief(i)), 21).Pivot(0, 0);
            UIKit.Pill(p, "과학 노트", "leaf", Skin.Ivory, Anchor.BottomLeft, new Vector2(252, 34), new Vector2(200, 62), () => ScienceNotes.Show(i, () => Brief(i)), 21).Pivot(0, 0);
        }

        static string Lesson(int i)
        {
            switch (i)
            {
                case 0: return "고층 빌딩 바로 앞 갯벌에서 저어새와 게들이 살아가요. 도시와 자연이 어떻게 함께 지낼 수 있을지 관찰해 보세요.";
                case 1: return "하루 두 번 밀물과 썰물이 오가며 넓은 펄과 구불구불한 갯골을 만들어요. 물이 빠진 갯벌의 생물을 찾아보세요.";
                default: return "섬과 갯벌은 먼 길을 나는 철새의 쉼터예요. 모래와 펄이 섞인 섬 갯벌에서 다양한 생물을 만나 보세요.";
            }
        }

        Image otter; TextMeshProUGUI zzz; float idle; bool asleep; Vector3 lastMouse;

        void Doze(float dt)
        {
            bool active = Input.anyKey || Input.touchCount > 0 || (Input.mousePosition - lastMouse).sqrMagnitude > .5f || G.ModalOpen;
            lastMouse = Input.mousePosition;
            idle = active ? 0 : idle + dt;
            bool sleep = idle > 20;
            if (sleep == asleep || !otter) return;
            asleep = sleep;
            otter.sprite = UIKit.Sprite("Mascot/" + (sleep ? "sleep" : "walk2"));
            var r = otter.sprite.rect; otter.rectTransform.sizeDelta = new Vector2(112 * r.width / r.height, 112);
            zzz.gameObject.SetActive(sleep);
            Tween.Pop(otter.transform, .35f, 0, .85f);
        }

        public override void Tick(float dt)
        {
            t += dt;
            Doze(dt);
            if (zzz && asleep && !G.Journal.still) zzz.rectTransform.anchoredPosition = new Vector2(18, 10 + Mathf.Sin(t * 2f) * 6);
            if (G.Journal.still) return;
            for (int i = 0; i < 3; i++)
            {
                if (!pins[i]) continue;
                var holder = pins[i].GetChild(0);
                var pin = holder.GetChild(holder.childCount - 1) as RectTransform;
                pin.anchoredPosition = new Vector2(0, 34 + Mathf.Abs(Mathf.Sin(t * 2.2f + i)) * 7);
            }
        }
    }
}
