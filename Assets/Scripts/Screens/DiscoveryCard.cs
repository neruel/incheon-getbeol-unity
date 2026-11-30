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
            bool first = kind == Discovery.New;
            string ribbonText = first ? "새로운 생물 발견!" : kind == Discovery.Revisited ? "다시 만난 생물" : "관찰 기록";
            string ribbonColor = first ? "coral" : kind == Discovery.Revisited ? "ocean" : "green";

            var panel = UIKit.Panel(layer, Panel.Paper, Anchor.Center, new Vector2(0, -16), new Vector2(940, 520)).rectTransform;

            // left: specimen medallion with light rays
            var stagePt = new Vector2(-232, 22);
            var rays = UIKit.Img(panel, "rays", Anchor.Center, stagePt, new Vector2(560, 560), Theme.Alpha(Theme.Gold, first ? .55f : .22f));
            rays.gameObject.AddComponent<Spin>().speed = 9;
            var glow = UIKit.Img(panel, "glow", Anchor.Center, stagePt, new Vector2(380, 380), Theme.Alpha(Color.white, .9f));
            var disc = UIKit.Img(panel, "disc", Anchor.Center, stagePt, new Vector2(300, 300), Theme.Hex("#FFFBF1"));
            UIKit.Img(panel, "ring", Anchor.Center, stagePt, new Vector2(316, 316), first ? Theme.Gold : Theme.Line);
            var art = UIKit.Img(panel, "Creatures/" + c.id, Anchor.Center, stagePt + new Vector2(0, 6), new Vector2(262, 250), null, true);
            Tween.Pop(art.transform, .6f, .12f, .3f);
            if (first)
            {
                // a "NEW" sticker on the medallion's rim
                var sticker = UIKit.Img(panel, "disc", Anchor.Center, stagePt + new Vector2(108, 110), new Vector2(76, 76), Theme.Coral);
                UIKit.Img(sticker.transform, "ring", Anchor.Center, Vector2.zero, new Vector2(66, 66), Theme.Alpha(Color.white, .55f));
                UIKit.Text(sticker.transform, "NEW", Anchor.Fill, default, default, 22, Color.white, true, TextAlignmentOptions.Center);
                sticker.rectTransform.localRotation = Quaternion.Euler(0, 0, -12);
                Tween.Pop(sticker.transform, .5f, .55f, 0);
                Burst.Play(panel, stagePt, 22, Theme.Gold, 260);
            }
            // name plaque under the medallion
            var plaque = UIKit.Sliced(panel, "btn_navy", Anchor.Center, stagePt + new Vector2(0, -186), new Vector2(330, 74), null, 74f / 112f);
            UIKit.Text(plaque.transform, c.name, Anchor.Fill, default, default, 36, Theme.Ivory, true, TextAlignmentOptions.Center).rectTransform.offsetMax = new Vector2(0, 3);

            // right: science
            float top = -70;
            var col = UIKit.Node(panel, "Science", Anchor.TopRight, new Vector2(-40, top), new Vector2(470, 420)).Pivot(1, 1);
            UIKit.Text(col, c.sci, Anchor.TopLeft, new Vector2(0, 0), new Vector2(470, 28), 19, Theme.Muted).fontStyle = FontStyles.Italic;
            var chips = UIKit.Node(col, "Chips", Anchor.TopLeft, new Vector2(0, -36), new Vector2(470, 34)).Pivot(0, 1);
            float cx = 0;
            cx += Chip(chips, null, c.category, Theme.Green, cx) + 8;
            cx += Chip(chips, "pin", Theme.RegionShort[region], Theme.Ocean, cx) + 8;
            if (!string.IsNullOrEmpty(c.status)) Chip(chips, "leaf", Short(c.status), Theme.Coral, cx);

            // the scientific feature is the headline fact
            var feature = UIKit.Panel(col, Panel.Card, Anchor.TopLeft, new Vector2(0, -84), new Vector2(470, 112), Theme.Hex("#FFF4D8")).Pivot(0, 1);
            UIKit.Img(feature.transform, "i_feature", Anchor.TopLeft, new Vector2(18, -16), new Vector2(26, 26), Theme.Coral).Pivot(0, 1);
            UIKit.Text(feature.transform, "관찰 포인트", Anchor.TopLeft, new Vector2(52, -14), new Vector2(300, 28), 16, Theme.Coral).Pivot(0, 1);
            var ft = UIKit.Text(feature.transform, c.feature, Anchor.TopLeft, new Vector2(20, -44), new Vector2(430, 62), 20, Theme.Navy).Pivot(0, 1);
            ft.enableAutoSizing = true; ft.fontSizeMin = 15; ft.fontSizeMax = 20;

            // description and habitat flow under the feature box with an even 16px rhythm
            float y = -212;
            var desc = UIKit.Text(col, c.description, Anchor.TopLeft, new Vector2(4, y), new Vector2(462, 80), 18, Theme.Ink).Pivot(0, 1);
            float dh = Mathf.Min(80, desc.GetPreferredValues(c.description, 462, 0).y);
            if (dh >= 80) { desc.enableAutoSizing = true; desc.fontSizeMin = 14; desc.fontSizeMax = 18; }
            desc.rectTransform.sizeDelta = new Vector2(462, dh);
            y -= dh + 16;
            UIKit.Img(col, "i_habitat", Anchor.TopLeft, new Vector2(4, y + 1), new Vector2(20, 20), Theme.Green).Pivot(0, 1);
            var hab = UIKit.Text(col, c.habitat, Anchor.TopLeft, new Vector2(32, y + 2), new Vector2(434, 44), 15, Theme.Muted).Pivot(0, 1);
            hab.enableAutoSizing = true; hab.fontSizeMin = 12; hab.fontSizeMax = 15;

            // footer: collection progress + continue
            int count = G.Journal.found.Count;
            var foot = UIKit.Node(panel, "Footer", Anchor.BottomRight, new Vector2(-40, 34), new Vector2(470, 64)).Pivot(1, 0);
            UIKit.Img(foot, first ? "i_check" : "i_book", Anchor.Left, new Vector2(14, 12), new Vector2(22, 22), first ? Theme.Green : Theme.Ocean);
            UIKit.Text(foot, first ? "도감 등록 완료" : "도감에 기록된 생물", Anchor.Left, new Vector2(44, 12), new Vector2(200, 26), 16, first ? Theme.Green : Theme.Ocean).Pivot(0, .5f);
            UIKit.Text(foot, count + " / 18", Anchor.Left, new Vector2(44, -12), new Vector2(120, 26), 20, Theme.Navy, true).Pivot(0, .5f);
            UIKit.Bar(foot, Anchor.Left, new Vector2(124, -12), new Vector2(84, 10), count / 18f, Theme.Gold).transform.parent.GetComponent<RectTransform>().Pivot(0, .5f);

            Action close = () => { G.CloseModal(); onContinue?.Invoke(); };
            G.ModalEscape = close;
            UIKit.Pill(foot, kind == Discovery.AlreadyFound ? "닫기" : "계속 탐험", kind == Discovery.AlreadyFound ? null : "compass", Skin.Gold, Anchor.Right,
                Vector2.zero, new Vector2(230, 64), close, 26).Pivot(1, .5f);

            UIKit.Ribbon(panel, ribbonText, ribbonColor, Anchor.Top, new Vector2(0, 58), 520, 36);
            // the otter peeks over the top-left corner: magnifier for a new find, a smile for an old friend
            var otter = UIKit.Mascot(panel, first ? "discover" : "smile", Anchor.TopLeft, new Vector2(-34, 74), 136).Pivot(0, 1);
            Tween.Pop(otter.transform, .5f, .35f, .4f);
            Tween.Pop(panel, .45f, 0, .82f);
            glow.transform.localScale = Vector3.one;
            disc.raycastTarget = false;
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
