using System;
using TMPro;
using UnityEngine;

namespace Getbeol
{
    /// <summary>
    /// SCREEN 04 — the discovery moment. First discoveries get the full reward (rays, sparkles, ribbon);
    /// creatures already in the journal are greeted as a re-encounter, never "registered" twice.
    /// </summary>
    public static class DiscoveryCard
    {
        static GameRoot G => GameRoot.I;

        public static void Show(Species c, int region, Discovery kind, Action onContinue)
        {
            var layer = G.OpenModal(.7f);
            G.RebuildModal = () => Show(c, region, kind, onContinue);
            bool portrait = UIKit.Portrait;
            bool first = kind == Discovery.New;
            string ribbonText = first ? "새로운 생물 발견!" : kind == Discovery.Revisited ? "다시 만난 생물" : "관찰 기록";
            string ribbonColor = first ? "coral" : kind == Discovery.Revisited ? "ocean" : "green";

            var panel = UIKit.Panel(layer, Panel.Paper, Anchor.Center, new Vector2(0, portrait ? -10 : -16),
                portrait ? new Vector2(656, 1020) : new Vector2(940, 548)).rectTransform;

            var stagePt = portrait ? new Vector2(0, 348) : new Vector2(-232, 22);
            var medal = UIKit.Node(panel, "Medallion", Anchor.Center, stagePt, Vector2.one * (portrait ? 236 : 316));
            var rays = UIKit.Img(medal, "rays", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 400 : 560),
                Theme.Alpha(Theme.Gold, first ? .55f : .22f));
            rays.gameObject.AddComponent<Spin>().speed = 9;
            UIKit.Img(medal, "glow", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 290 : 380), Theme.Alpha(Color.white, .9f));
            UIKit.Img(medal, "disc", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 224 : 300), Theme.Hex("#FFFBF1"));
            UIKit.Img(medal, "ring", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 238 : 316), first ? Theme.Gold : Theme.Line);
            var art = UIKit.Img(medal, "Creatures/" + c.id, Anchor.Center, new Vector2(0, 6),
                portrait ? new Vector2(192, 184) : new Vector2(262, 250), null, true);
            Tween.Pop(art.transform, .6f, .12f, .3f);
            if (first)
            {
                // a "NEW" sticker on the medallion's rim
                var sticker = UIKit.Img(medal, "disc", Anchor.Center, portrait ? new Vector2(84, 84) : new Vector2(108, 110),
                    Vector2.one * (portrait ? 64 : 76), Theme.Coral);
                UIKit.Img(sticker.transform, "ring", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 56 : 66), Theme.Alpha(Color.white, .55f));
                UIKit.Text(sticker.transform, "NEW", Anchor.Fill, default, default, portrait ? 19 : 22, Color.white, true, TextAlignmentOptions.Center);
                sticker.rectTransform.localRotation = Quaternion.Euler(0, 0, -12);
                Tween.Pop(sticker.transform, .5f, .55f, 0);
                Burst.Play(medal, Vector2.zero, 22, Theme.Gold, portrait ? 174 : 260);
            }
            // name plaque under the medallion
            var plaqueSize = portrait ? new Vector2(320, 62) : new Vector2(330, 74);
            var plaque = UIKit.Sliced(panel, "btn_navy", Anchor.Center, portrait ? new Vector2(0, 200) : stagePt + new Vector2(0, -186),
                plaqueSize, null, plaqueSize.y / 112f);
            var name = UIKit.Text(plaque.transform, c.name, Anchor.Fill, default, default, portrait ? 32 : 36, Theme.Ivory, true, TextAlignmentOptions.Center);
            name.rectTransform.offsetMax = new Vector2(-10, 3);
            name.rectTransform.offsetMin = new Vector2(10, 0);
            name.textWrappingMode = TextWrappingModes.NoWrap;
            Fit(name, 22, portrait ? 32 : 36);

            Science(panel, c, region, portrait);

            Action close = () => { G.CloseModal(); onContinue?.Invoke(); };
            G.ModalEscape = close;
            Footer(panel, kind, first, portrait, close);

            UIKit.Ribbon(panel, ribbonText, ribbonColor, Anchor.Top, new Vector2(0, portrait ? 48 : 58), portrait ? 480 : 520, 36);
            var otter = UIKit.Mascot(panel, first ? "discover" : "smile", Anchor.TopLeft,
                portrait ? new Vector2(-8, 56) : new Vector2(-34, 74), portrait ? 118 : 136);
            Tween.Pop(otter.transform, .5f, .35f, .4f);
            Tween.Pop(panel, .45f, 0, .82f);
        }

        static void Science(RectTransform panel, Species c, int region, bool portrait)
        {
            float width = portrait ? 592 : 470;
            var col = UIKit.Node(panel, "Science", portrait ? Anchor.Top : Anchor.TopRight,
                portrait ? new Vector2(0, -352) : new Vector2(-40, -70), new Vector2(width, 420));
            UIKit.Text(col, c.sci, Anchor.TopLeft, Vector2.zero, new Vector2(width, 28), 19, Theme.Muted, false,
                portrait ? TextAlignmentOptions.Center : TextAlignmentOptions.Left).fontStyle = FontStyles.Italic;
            var chips = UIKit.Node(col, "Chips", Anchor.TopLeft, new Vector2(0, portrait ? -33 : -36), new Vector2(width, 34));
            float cx = 0;
            cx += Chip(chips, null, c.category, Theme.Green, cx) + 8;
            cx += Chip(chips, "pin", Theme.RegionShort[region], Theme.Ocean, cx) + 8;
            if (!string.IsNullOrEmpty(c.status)) cx += Chip(chips, "leaf", Short(c.status), Theme.Coral, cx) + 8;
            if (portrait) chips.anchoredPosition = new Vector2(Mathf.Max(0, (width - cx + 8) * .5f), -33);

            // the scientific feature is the headline fact
            var feature = UIKit.Panel(col, Panel.Card, Anchor.TopLeft, new Vector2(0, portrait ? -96 : -84),
                new Vector2(width, portrait ? 96 : 112), Theme.Hex("#FFF4D8"));
            UIKit.Img(feature.transform, "i_feature", Anchor.TopLeft, new Vector2(18, -16), new Vector2(26, 26), Theme.Coral).Pivot(0, 1);
            UIKit.Text(feature.transform, "관찰 포인트", Anchor.TopLeft, new Vector2(52, -14), new Vector2(300, 28), 16, Theme.Coral).Pivot(0, 1);
            Fit(UIKit.Text(feature.transform, c.feature, Anchor.TopLeft, new Vector2(20, -44),
                new Vector2(width - 40, portrait ? 46 : 62), 20, Theme.Navy), 15, 20);

            Fit(UIKit.Text(col, c.description, Anchor.TopLeft, new Vector2(4, portrait ? -206 : -212),
                new Vector2(width - 8, portrait ? 76 : 68), 18, Theme.Ink, false, TextAlignmentOptions.TopLeft), 14, 18);
            Fact(col, "habitat", c.habitat, portrait ? -294 : -292, portrait ? 548 : 434, portrait ? 44 : 36, Theme.Green, portrait);
            Fact(col, "food", "먹이  " + c.food, portrait ? -350 : -338, portrait ? 548 : 434, portrait ? 44 : 38, Theme.Ocean, portrait);
        }

        static void Fact(RectTransform col, string icon, string text, float y, float width, float height, Color color, bool portrait)
        {
            UIKit.Img(col, "i_" + icon, Anchor.TopLeft, new Vector2(4, y - 5), Vector2.one * (portrait ? 24 : 20), color);
            Fit(UIKit.Text(col, text, Anchor.TopLeft, new Vector2(portrait ? 40 : 32, y),
                new Vector2(width, height), portrait ? 17 : 15, Theme.Muted), 12, portrait ? 17 : 15);
        }

        static void Footer(RectTransform panel, Discovery kind, bool first, bool portrait, Action close)
        {
            int count = G.Journal.found.Count;
            var foot = UIKit.Node(panel, "Footer", portrait ? Anchor.Bottom : Anchor.BottomRight,
                portrait ? new Vector2(0, 28) : new Vector2(-40, 30), portrait ? new Vector2(592, 112) : new Vector2(470, 64));
            var color = first ? Theme.Green : Theme.Ocean;
            float rowY = portrait ? 32 : 12;
            UIKit.Img(foot, first ? "i_check" : "i_book", Anchor.Left, new Vector2(14, rowY), new Vector2(22, 22), color);
            UIKit.Text(foot, first ? "도감 등록 완료" : "도감에 기록된 생물", Anchor.Left, new Vector2(44, rowY),
                new Vector2(200, 26), 16, color);
            UIKit.Text(foot, count + " / 18", Anchor.Left, portrait ? new Vector2(252, rowY) : new Vector2(44, -12),
                new Vector2(80, 26), 20, Theme.Navy, true);
            UIKit.Bar(foot, Anchor.Left, portrait ? new Vector2(344, rowY) : new Vector2(124, -12),
                portrait ? new Vector2(220, 10) : new Vector2(84, 10), count / 18f, Theme.Gold);

            bool closeOnly = kind == Discovery.AlreadyFound;
            var button = UIKit.Pill(foot, closeOnly ? "닫기" : "계속 탐험", closeOnly ? null : "compass", Skin.Gold,
                portrait ? Anchor.Bottom : Anchor.Right, Vector2.zero, portrait ? new Vector2(580, 66) : new Vector2(230, 64), close, 26);
            if (portrait) button.GetComponentInChildren<TextMeshProUGUI>().fontSize = 26;
        }

        static void Fit(TMP_Text text, float min, float max)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = min;
            text.fontSizeMax = max;
        }

        static float Chip(RectTransform parent, string icon, string text, Color color, float x)
        {
            var chip = UIKit.Chip(parent, icon, text, color, Color.white, Anchor.Left, new Vector2(x, 0), 32, 15);
            chip.pivot = new Vector2(0, .5f); chip.anchoredPosition = new Vector2(x, 0);
            return chip.sizeDelta.x;
        }

        static string Short(string status)
        {
            int cut = status.IndexOfAny(new[] { '·', ',', '(' });
            var s = cut > 0 ? status.Substring(0, cut).Trim() : status;
            return s.Length > 16 ? s.Substring(0, 16) + "…" : s;
        }
    }
}
