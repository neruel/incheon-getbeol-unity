using TMPro;
using UnityEngine;

namespace Getbeol
{
    /// <summary>
    /// Optional "science note" per coast: a three-step concept diagram plus a few lines of text.
    /// Never forced on the player; opened from the expedition brief. Diagrams are schematic, not maps.
    /// </summary>
    public static class ScienceNotes
    {
        struct Step { public string icon, title, text; public Step(string i, string t, string x) { icon = i; title = t; text = x; } }
        struct Note { public string title, lead, closing; public Step[] steps; }

        static readonly Note[] Notes =
        {
            new Note
            {
                title = "도시 옆 갯벌",
                lead = "송도는 바다를 메워 만든 도시 바로 옆에 갯벌이 남아 있는 곳이에요.",
                steps = new[]
                {
                    new Step("home", "도시와 맞닿은 갯벌", "고층 건물 앞에서도\n밀물과 썰물이 오가요"),
                    new Step("leaf", "보호하는 습지", "송도 갯벌 일부는 람사르\n습지로 등록되었어요"),
                    new Step("bird", "새들의 쉼터", "멸종위기 저어새가\n근처 인공섬에서 번식해요"),
                },
                closing = "갯벌 생물은 유기물을 먹고 분해해 바닷물을 맑게 하는 데 도움을 줘요. 도시와 갯벌이 함께 살아가려면 갯벌을 지키는 노력이 필요해요.",
            },
            new Note
            {
                title = "갯벌이 만들어지는 과정",
                lead = "강화 남단에는 넓은 펄 갯벌이 펼쳐져 있어요. 어떻게 생겼을까요?",
                steps = new[]
                {
                    new Step("wave", "강이 실어 온 흙", "한강·임진강 같은 큰 강이\n고운 흙을 바다로 날라요"),
                    new Step("tide", "큰 밀물과 썰물", "서해는 밀물과 썰물의\n높이 차이가 아주 커요"),
                    new Step("habitat", "넓은 갯벌", "완만한 바닥에 흙이 쌓여\n넓은 갯벌이 드러나요"),
                },
                closing = "물이 빠질 때마다 드러나는 펄에는 게·조개·갯지렁이가 굴을 파고 살아요. 갯골(물길)은 밀물 때 바닷물이 가장 먼저 들어오는 길이에요.",
            },
            new Note
            {
                title = "철새의 생명길",
                lead = "도요새와 물떼새는 해마다 아주 먼 거리를 날아 이동해요.",
                steps = new[]
                {
                    new Step("bird", "북쪽 번식지", "시베리아·알래스카 같은\n먼 북쪽에서 새끼를 길러요"),
                    new Step("pin", "서해 갯벌 쉼터", "이동하는 길에 서해 갯벌에서\n먹이를 먹고 힘을 채워요"),
                    new Step("compass", "남쪽 월동지", "호주·뉴질랜드 같은\n먼 남쪽에서 겨울을 나요"),
                },
                closing = "영종도와 장봉도 갯벌은 이 먼 여행길의 중요한 중간 기착지예요. 갯벌이 사라지면 쉬어 갈 곳이 없어져 철새가 살아가기 어려워져요.",
            },
        };

        public static void Show(int region, System.Action back = null)
        {
            var note = Notes[region];
            var color = Theme.RegionColor[region];
            bool portrait = UIKit.Portrait;
            var p = Dialogs.Frame("과학 노트", region == 0 ? "ocean" : region == 1 ? "green" : "coral",
                portrait ? new Vector2(654, 940) : new Vector2(940, 540), true, back);
            GameRoot.I.RebuildModal = () => Show(region, back);
            if (back != null) GameRoot.I.ModalEscape = () => { GameRoot.I.CloseModal(); back(); };
            float width = portrait ? 596 : 840;
            UIKit.Text(p, note.title, Anchor.Top, new Vector2(0, -62), new Vector2(width, 44), 32, Theme.Navy, true, TextAlignmentOptions.Center);
            UIKit.Text(p, note.lead, Anchor.Top, new Vector2(0, -108), new Vector2(width, portrait ? 48 : 30), 18, Theme.Ink, false, TextAlignmentOptions.Center);

            // three-step concept diagram
            for (int i = 0; i < 3; i++)
            {
                var s = note.steps[i];
                if (portrait)
                {
                    PortraitStep(p, s, i, color);
                    continue;
                }
                float x = (i - 1) * 290;
                var node = UIKit.Node(p, "Step " + (i + 1), Anchor.Top, new Vector2(x, -156), new Vector2(250, 220)).Pivot(.5f, 1);
                var card = UIKit.Panel(node, Panel.Card, Anchor.Fill, default, default, Theme.Hex("#FFF9EC"));
                card.raycastTarget = false;
                var disc = UIKit.Img(node, "disc", Anchor.Top, new Vector2(0, -18), new Vector2(78, 78), color);
                UIKit.Img(disc.transform, "i_" + s.icon, Anchor.Center, Vector2.zero, new Vector2(40, 40), Color.white);
                UIKit.Img(node, "disc", Anchor.TopLeft, new Vector2(14, -14), new Vector2(30, 30), Theme.Gold);
                UIKit.Text(node, (i + 1).ToString(), Anchor.TopLeft, new Vector2(14, -14), new Vector2(30, 30), 17, Theme.Hex("#4A2E0C"), true, TextAlignmentOptions.Center);
                UIKit.Text(node, s.title, Anchor.Top, new Vector2(0, -106), new Vector2(230, 30), 21, Theme.Navy, true, TextAlignmentOptions.Center);
                var t = UIKit.Text(node, s.text, Anchor.Top, new Vector2(0, -140), new Vector2(230, 66), 15, Theme.Ink, false, TextAlignmentOptions.Center);
                t.enableAutoSizing = true; t.fontSizeMin = 12; t.fontSizeMax = UIKit.Readable(15);
                Tween.Pop(node, .4f, .1f + i * .12f, .85f);
                if (i < 2) UIKit.Img(p, "i_next", Anchor.Top, new Vector2(x + 145, -250), new Vector2(30, 30), Theme.Alpha(color, .8f));
            }
            var closing = UIKit.Text(p, note.closing, Anchor.Top, new Vector2(0, portrait ? -754 : -392),
                new Vector2(width, portrait ? 110 : 70), 17, Theme.Ink, false, TextAlignmentOptions.Center);
            closing.enableAutoSizing = true; closing.fontSizeMin = 13; closing.fontSizeMax = UIKit.Readable(17);
            UIKit.Text(p, "개념도 — 실제 지도나 이동 경로를 그대로 나타낸 그림이 아니에요.", Anchor.Bottom, new Vector2(0, 22), new Vector2(width, 28), 13, Theme.Muted, false,
                TextAlignmentOptions.Center);
        }

        static void PortraitStep(RectTransform panel, Step step, int index, Color color)
        {
            float y = -162 - index * 198;
            var card = UIKit.Panel(panel, Panel.Card, Anchor.Top, new Vector2(0, y), new Vector2(596, 170), Theme.Hex("#FFF9EC"));
            card.raycastTarget = false;
            var node = card.rectTransform;
            var disc = UIKit.Img(node, "disc", Anchor.Left, new Vector2(45, 0), new Vector2(96, 96), color);
            UIKit.Img(disc.transform, "i_" + step.icon, Anchor.Center, Vector2.zero, new Vector2(50, 50), Color.white);
            var badge = UIKit.Img(node, "disc", Anchor.TopLeft, new Vector2(20, -18), new Vector2(34, 34), Theme.Gold);
            UIKit.Text(badge.transform, (index + 1).ToString(), Anchor.Fill, default, default, 17, Theme.Bark, true, TextAlignmentOptions.Center);
            UIKit.Text(node, step.title, Anchor.TopLeft, new Vector2(174, -30), new Vector2(396, 36), 24, Theme.Navy, true);
            UIKit.Text(node, step.text.Replace('\n', ' '), Anchor.TopLeft, new Vector2(174, -76), new Vector2(390, 64), 18, Theme.Ink);
            Tween.Pop(node, .4f, .1f + index * .12f, .85f);
            if (index < 2)
            {
                var arrow = UIKit.Img(panel, "i_next", Anchor.Top, new Vector2(0, y - 173), new Vector2(22, 22), Theme.Alpha(color, .8f));
                arrow.Pivot(.5f, .5f).rectTransform.anchoredPosition = new Vector2(0, y - 184);
                arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, -90);
            }
        }
    }
}
