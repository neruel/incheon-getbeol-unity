using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>SCREEN 05 — the field journal as its own screen (from title or map).</summary>
    public sealed class JournalScreen : GameScreen
    {
        readonly int region; readonly Action back;
        public JournalScreen(int region, Action back) { this.region = region; this.back = back; }
        public override void Build()
        {
            UIKit.Img(Root, "white", Anchor.Fill, default, default, Theme.Hex("#1F3B46"));
            var map = UIKit.Img(Root, "Art/map", Anchor.Center, Vector2.zero, new Vector2(1672, 941), new Color(1, 1, 1, .16f));
            var fit = map.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 1672f / 941f;
            UIKit.Img(Root, "vignette", Anchor.Fill, default, default, new Color(1, 1, 1, .8f));
            JournalBook.Build(Safe, region, back ?? (() => G.Show(new MapScreen())));
        }
    }

    /// <summary>
    /// The explorer's notebook: region bookmarks and specimen frames on the left page,
    /// the selected specimen's science on the right page. Usable as a screen or as an overlay.
    /// </summary>
    public static class JournalBook
    {
        static GameRoot G => GameRoot.I;

        public static void Build(RectTransform parent, int region, Action close)
        {
            var host = UIKit.Node(parent, "Journal");
            int r = region >= 0 ? region : 0;
            int index = Array.FindIndex(G.Catalog.stages[r].creatures, s => G.Journal.found.Contains(s.id));
            Draw(host, r, Mathf.Max(0, index), close, true);
        }

        static void Draw(RectTransform host, int region, int index, Action close, bool animate)
        {
            UIKit.Clear(host);
            int total = G.Journal.found.Count;

            // header
            UIKit.Ribbon(host, "생태 도감", "green", Anchor.TopLeft, new Vector2(6, -2), 320, 34).Pivot(0, 1);
            var prog = UIKit.Panel(host, Panel.Glass, Anchor.Top, new Vector2(110, -18), new Vector2(380, 56)).Pivot(.5f, 1);
            UIKit.Text(prog.transform, "전체 수집", Anchor.Left, new Vector2(30, 0), new Vector2(100, 30), 16, Theme.Alpha(Theme.Ivory, .8f)).Pivot(0, .5f);
            UIKit.Bar(prog.transform, Anchor.Left, new Vector2(118, 0), new Vector2(150, 12), total / 18f, Theme.Gold, new Color(1, 1, 1, .16f)).transform.parent.GetComponent<RectTransform>().Pivot(0, .5f);
            UIKit.Text(prog.transform, total + " / 18", Anchor.Right, new Vector2(-26, 0), new Vector2(90, 34), 23, Theme.Gold, true, TextAlignmentOptions.Right).Pivot(1, .5f);
            UIKit.Round(host, "close", Skin.Navy, Anchor.TopRight, new Vector2(-20, -16), 58, close, "닫기").Pivot(1, 1);

            // the book
            var book = UIKit.Node(host, "Book", Anchor.Center, new Vector2(0, -38), new Vector2(1200, 590));
            UIKit.Sliced(book, "card", Anchor.Fill, default, default, Theme.Hex("#7A5634"), 1.4f);
            var left = UIKit.Panel(book, Panel.Paper, Anchor.Left, new Vector2(14, 0), new Vector2(588, 566)).Pivot(0, .5f);
            var right = UIKit.Panel(book, Panel.Paper, Anchor.Right, new Vector2(-14, 0), new Vector2(588, 566)).Pivot(1, .5f);
            UIKit.Img(book, "fade_left", Anchor.Center, new Vector2(16, 0), new Vector2(36, 560), new Color(.35f, .22f, .1f, .35f));
            var spine = UIKit.Img(book, "fade_left", Anchor.Center, new Vector2(-16, 0), new Vector2(36, 560), new Color(.35f, .22f, .1f, .35f));
            spine.rectTransform.localScale = new Vector3(-1, 1, 1);

            // left page: bookmarks
            for (int i = 0; i < 3; i++)
            {
                int k = i; bool on = i == region;
                var tab = UIKit.Pill(left.transform, Theme.RegionShort[i], null, on ? (i == 0 ? Skin.Ocean : i == 1 ? Skin.Green : Skin.Coral) : Skin.Ivory,
                    Anchor.TopLeft, new Vector2(30 + i * 180, -26), new Vector2(170, 50), () => Draw(host, k, FirstFound(k), close, false), 20).Pivot(0, 1);
                if (!on) tab.transform.localScale = new Vector3(.96f, .96f, 1);
            }
            var coast = G.Catalog.stages[region];
            int got = G.Collected(coast);
            UIKit.Text(left.transform, coast.name, Anchor.TopLeft, new Vector2(34, -92), new Vector2(330, 40), 28, Theme.Navy, true).Pivot(0, 1);
            UIKit.Bar(left.transform, Anchor.TopRight, new Vector2(-100, -104), new Vector2(120, 12), got / 6f, Theme.RegionColor[region]).transform.parent.GetComponent<RectTransform>().Pivot(1, 1);
            UIKit.Text(left.transform, got + " / 6", Anchor.TopRight, new Vector2(-32, -92), new Vector2(66, 36), 22, Theme.Navy, true, TextAlignmentOptions.Right).Pivot(1, 1);

            for (int i = 0; i < 6; i++)
            {
                int k = i;
                var id = coast.creatures[i].id; var c = G.Species[id]; bool known = G.Journal.found.Contains(id); bool sel = i == index;
                var frame = UIKit.Panel(left.transform, Panel.Card, Anchor.TopLeft, new Vector2(30 + i % 3 * 178, -146 - i / 3 * 200), new Vector2(166, 186),
                    sel ? Theme.Hex("#FFE9B0") : known ? Color.white : Theme.Hex("#EFE4CB")).Pivot(0, 1);
                var b = frame.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; frame.gameObject.AddComponent<ButtonFeel>();
                b.onClick.AddListener(() => Draw(host, region, k, close, false));
                if (sel) UIKit.Sliced(frame.transform, "card", Anchor.Fill, default, default, Theme.Gold, .9f).color = new Color(.94f, .75f, .35f, .9f);
                UIKit.Img(frame.transform, "glow", Anchor.Top, new Vector2(0, -8), new Vector2(150, 120), new Color(1, 1, 1, known ? .9f : .3f));
                UIKit.Img(frame.transform, "Creatures/" + id, Anchor.Top, new Vector2(0, -12), new Vector2(136, 116), known ? Color.white : Theme.Locked, true);
                if (!known) UIKit.Text(frame.transform, "?", Anchor.Top, new Vector2(0, -40), new Vector2(60, 60), 44, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
                UIKit.Text(frame.transform, known ? c.name : "미발견", Anchor.Bottom, new Vector2(0, 18), new Vector2(156, 40), known ? 19 : 16,
                    known ? Theme.Navy : Theme.Muted, known, TextAlignmentOptions.Center);
                UIKit.Text(frame.transform, (region * 6 + i + 1).ToString("00"), Anchor.TopLeft, new Vector2(10, -6), new Vector2(40, 20), 12, Theme.Muted);
                if (known)
                {
                    var check = UIKit.Img(frame.transform, "disc", Anchor.TopRight, new Vector2(-8, -8), new Vector2(24, 24), Theme.Green).Pivot(1, 1);
                    UIKit.Img(check.transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(15, 15), Color.white);
                }
                if (animate) Tween.Pop(frame.transform, .35f, .05f * i, .85f);
            }

            // right page: specimen
            var entry = G.Species[coast.creatures[index].id];
            bool has = G.Journal.found.Contains(entry.id);
            var page = right.transform;
            UIKit.Text(page, "SPECIMEN  " + (region * 6 + index + 1).ToString("00") + "  ·  " + entry.category, Anchor.TopLeft, new Vector2(36, -30), new Vector2(500, 24), 15, Theme.Green).Pivot(0, 1);
            UIKit.Text(page, has ? entry.name : "아직 만나지 못한 생물", Anchor.TopLeft, new Vector2(34, -54), new Vector2(520, 52), has ? 40 : 30, Theme.Navy, true).Pivot(0, 1);
            if (has) UIKit.Text(page, entry.sci, Anchor.TopLeft, new Vector2(36, -106), new Vector2(520, 26), 17, Theme.Muted).Pivot(0, 1).fontStyle = FontStyles.Italic;

            var medal = UIKit.Node(page, "Medal", Anchor.TopLeft, new Vector2(36, -140), new Vector2(200, 200)).Pivot(0, 1);
            UIKit.Img(medal, "disc", Anchor.Fill, default, default, Theme.Hex("#FFFBF1"));
            UIKit.Img(medal, "ring", Anchor.Fill, default, default, has ? Theme.Gold : Theme.Line);
            UIKit.Img(medal, "Creatures/" + entry.id, Anchor.Center, Vector2.zero, new Vector2(170, 160), has ? Color.white : Theme.Locked, true);

            float y = -144;
            if (has)
            {
                y = Fact(page, "feature", "관찰 포인트", entry.feature, y, Theme.Coral);
                y = Fact(page, "habitat", "사는 곳", entry.habitat, y, Theme.Green);
                y = Fact(page, "food", "먹이", entry.food, y, Theme.Ocean);
                var about = UIKit.Text(page, entry.description, Anchor.TopLeft, new Vector2(38, Mathf.Min(y, -352)), new Vector2(512, 66), 16, Theme.Ink).Pivot(0, 1);
                float statusY = Mathf.Min(y, -352) - 72;
                about.enableAutoSizing = true; about.fontSizeMin = 13; about.fontSizeMax = 16;
                if (!string.IsNullOrEmpty(entry.status))
                    UIKit.Chip(page, "leaf", entry.status.Length > 38 ? entry.status.Substring(0, 38) + "…" : entry.status, Theme.Alpha(Theme.Coral, .16f), Theme.Hex("#9A4630"),
                        Anchor.TopLeft, new Vector2(36, statusY), 30, 14).Pivot(0, 1);
                if (entry.sources != null && entry.sources.Length > 0)
                    UIKit.Text(page, "출처  " + string.Join(" · ", entry.sources.Take(2)), Anchor.BottomLeft, new Vector2(38, 84), new Vector2(512, 22), 12, Theme.Muted).Pivot(0, 0)
                        .textWrappingMode = TextWrappingModes.NoWrap;
                UIKit.Pill(page, "종 자료", "link", Skin.Ivory, Anchor.BottomLeft, new Vector2(34, 22), new Vector2(150, 52), () => Platform.OpenUrl(entry.url), 19).Pivot(0, 0);
                UIKit.Pill(page, "카드 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(196, 22), new Vector2(170, 52),
                    () => Souvenir.Export(Souvenir.Kind.Card, entry, region), 19).Pivot(0, 0);
                if (total >= 18) UIKit.Pill(page, "완성 기념품", "medal", Skin.Gold, Anchor.BottomRight, new Vector2(-30, 22), new Vector2(180, 52), Dialogs.Rewards, 19).Pivot(1, 0);
            }
            else
            {
                Fact(page, "search", "관찰 단서", entry.hint, y, Theme.Green);
                UIKit.Text(page, Theme.RegionShort[region] + " 갯벌을 탐험해 이 생물을 찾으면\n그림과 생태 기록이 채워져요.", Anchor.TopLeft, new Vector2(258, -260), new Vector2(290, 80), 17, Theme.Muted).Pivot(0, 1);
                UIKit.Img(page, "i_lock", Anchor.Center, new Vector2(0, -170), new Vector2(40, 40), Theme.Alpha(Theme.Muted, .4f));
            }
        }

        static float Fact(Transform page, string icon, string label, string text, float y, Color color)
        {
            UIKit.Img(page, "i_" + icon, Anchor.TopLeft, new Vector2(258, y), new Vector2(22, 22), color).Pivot(0, 1);
            UIKit.Text(page, label, Anchor.TopLeft, new Vector2(288, y + 2), new Vector2(200, 24), 15, color).Pivot(0, 1);
            var t = UIKit.Text(page, text, Anchor.TopLeft, new Vector2(258, y - 26), new Vector2(300, 46), 16, Theme.Ink).Pivot(0, 1);
            float h = Mathf.Min(66, t.GetPreferredValues(text, 300, 0).y);
            t.rectTransform.sizeDelta = new Vector2(300, h);
            return y - 26 - h - 12;
        }

        static int FirstFound(int region)
        {
            int i = Array.FindIndex(G.Catalog.stages[region].creatures, s => G.Journal.found.Contains(s.id));
            return Mathf.Max(0, i);
        }
    }
}
