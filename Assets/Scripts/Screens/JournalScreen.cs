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
        private static bool auditingOverflow;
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
            var rank = UIKit.Panel(host, Panel.Glass, Anchor.Top, new Vector2(-190, -18), new Vector2(230, 56)).Pivot(.5f, 1);
            UIKit.Img(rank.transform, "i_medal", Anchor.Left, new Vector2(22, 0), new Vector2(26, 26), Theme.Gold);
            UIKit.Text(rank.transform, ExplorerRank.Name(G.Journal), Anchor.Left, new Vector2(54, 7), new Vector2(170, 26), 18, Theme.Ivory, true).Pivot(0, .5f);
            int toNext = ExplorerRank.ToNext(G.Journal);
            UIKit.Text(rank.transform, toNext > 0 ? "다음 등급까지 " + toNext + "점" : "최고 등급!", Anchor.Left, new Vector2(54, -13), new Vector2(170, 18), 12,
                Theme.Alpha(Theme.Ivory, .7f)).Pivot(0, .5f);
            var prog = UIKit.Panel(host, Panel.Glass, Anchor.Top, new Vector2(150, -18), new Vector2(380, 56)).Pivot(.5f, 1);
            UIKit.Text(prog.transform, "전체 수집", Anchor.Left, new Vector2(30, 0), new Vector2(100, 30), 16, Theme.Alpha(Theme.Ivory, .8f)).Pivot(0, .5f);
            UIKit.Bar(prog.transform, Anchor.Left, new Vector2(118, 0), new Vector2(150, 12), total / 18f, Theme.Gold, new Color(1, 1, 1, .16f)).transform.parent.GetComponent<RectTransform>().Pivot(0, .5f);
            UIKit.Text(prog.transform, total + " / 18", Anchor.Right, new Vector2(-26, 0), new Vector2(90, 34), 23, Theme.Gold, true, TextAlignmentOptions.Right).Pivot(1, .5f);
            UIKit.Round(host, "close", Skin.Navy, Anchor.TopRight, new Vector2(-20, -16), 58, close, "닫기").Pivot(1, 1);
            UIKit.Mascot(host, "write", Anchor.TopRight, new Vector2(-92, -4), 84).Pivot(1, 1);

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
            // region title row: name, progress bar and count share one centre line (y = -112)
            UIKit.Text(left.transform, coast.name, Anchor.TopLeft, new Vector2(34, -112), new Vector2(330, 40), 28, Theme.Navy, true, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
            UIKit.Bar(left.transform, Anchor.TopRight, new Vector2(-104, -112), new Vector2(120, 12), got / 6f, Theme.RegionColor[region]).transform.parent.GetComponent<RectTransform>().Pivot(1, .5f);
            UIKit.Text(left.transform, got + " / 6", Anchor.TopRight, new Vector2(-32, -112), new Vector2(66, 36), 24, Theme.Navy, true, TextAlignmentOptions.MidlineRight).Pivot(1, .5f);

            int stampCount = 0;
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
                if (!auditingOverflow && known && G.Journal.MarkSeen(id))
                {
                    // sits on the card's lower-right edge so the specimen illustration stays visible
                    var stamp = UIKit.Sliced(frame.transform, "bar", Anchor.BottomRight, new Vector2(10, 46), new Vector2(72, 30),
                        Theme.Alpha(Theme.Coral, .94f), 30f / 24f).Pivot(1, 0).rectTransform;
                    UIKit.Text(stamp, "발견!", Anchor.Fill, default, default, 17, Color.white, true, TextAlignmentOptions.Midline);
                    stamp.gameObject.SetActive(false);
                    bool firstStamp = stampCount == 0;
                    Tween.Run(stamp, .24f, progress =>
                    {
                        float scale = Mathf.LerpUnclamped(1.6f, 1f, progress);
                        stamp.localScale = new Vector3(scale, scale, 1);
                        stamp.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(-22f, -14f, progress));
                        if (progress > 0 && !stamp.gameObject.activeSelf)
                        {
                            stamp.gameObject.SetActive(true);
                            if (firstStamp) G.Sound("page", .8f);
                        }
                    }, Tween.OutBack, .25f + .12f * stampCount);
                    stampCount++;
                }
                if (animate) Tween.Pop(frame.transform, .35f, .05f * i, .85f);
            }
            if (stampCount > 0) G.SaveJournal();
            else if (!animate) G.Sound("page", .7f);

            // right page: specimen — header (medal + identity), then a two-column fact table
            var entry = G.Species[coast.creatures[index].id];
            bool has = G.Journal.found.Contains(entry.id);
            var page = right.transform;
            var medal = UIKit.Node(page, "Medal", Anchor.TopLeft, new Vector2(34, -30), new Vector2(150, 150)).Pivot(0, 1);
            UIKit.Img(medal, "disc", Anchor.Fill, default, default, Theme.Hex("#FFFBF1"));
            UIKit.Img(medal, "ring", Anchor.Fill, default, default, has ? Theme.Gold : Theme.Line);
            UIKit.Img(medal, "Creatures/" + entry.id, Anchor.Center, Vector2.zero, new Vector2(126, 118), has ? Color.white : Theme.Locked, true);
            if (!has) UIKit.Img(medal, "i_lock", Anchor.Center, Vector2.zero, new Vector2(34, 34), Theme.Alpha(Theme.Ivory, .9f));

            UIKit.Text(page, "SPECIMEN  " + (region * 6 + index + 1).ToString("00") + "  ·  " + entry.category, Anchor.TopLeft, new Vector2(204, -38), new Vector2(350, 22), 14, Theme.Green).Pivot(0, 1);
            var name = UIKit.Text(page, has ? entry.name : "아직 만나지 못한 생물", Anchor.TopLeft, new Vector2(202, -60), new Vector2(360, 50), has ? 40 : 28, Theme.Navy, true).Pivot(0, 1);
            name.enableAutoSizing = true; name.fontSizeMin = 24; name.fontSizeMax = has ? 40 : 28; name.textWrappingMode = TextWrappingModes.NoWrap;
            if (has)
            {
                UIKit.Text(page, entry.sci, Anchor.TopLeft, new Vector2(204, -110), new Vector2(350, 24), 16, Theme.Muted).Pivot(0, 1).fontStyle = FontStyles.Italic;
                var chip = UIKit.Chip(page, "pin", Theme.RegionShort[region], Theme.RegionColor[region], Color.white, Anchor.TopLeft, new Vector2(204, -140), 28, 13).Pivot(0, 1);
                if (!string.IsNullOrEmpty(entry.status))
                    UIKit.Chip(page, "leaf", ShortStatus(entry.status), Theme.Coral, Color.white, Anchor.TopLeft, new Vector2(212 + chip.sizeDelta.x, -140), 28, 13).Pivot(0, 1);
            }
            else UIKit.Text(page, Theme.RegionShort[region] + " 갯벌을 탐험해 찾으면 기록이 채워져요.", Anchor.TopLeft, new Vector2(204, -112), new Vector2(350, 48), 15, Theme.Muted).Pivot(0, 1);

            UIKit.Img(page, "white", Anchor.TopLeft, new Vector2(34, -198), new Vector2(520, 2), Theme.Line).Pivot(0, 1);
            float y = -214;
            if (has)
            {
                y = Fact(page, "feature", "관찰 포인트", entry.feature, y, Theme.Coral, true);
                y = Fact(page, "habitat", "사는 곳", entry.habitat, y, Theme.Green);
                y = Fact(page, "food", "먹이", entry.food, y, Theme.Ocean);
                Fact(page, "leaf", "생태 이야기", entry.description, y, Theme.Bark);
                if (entry.sources != null && entry.sources.Length > 0)
                    UIKit.Text(page, "출처  " + string.Join(" · ", entry.sources.Take(2)), Anchor.BottomLeft, new Vector2(36, 84), new Vector2(516, 20), 12, Theme.Muted).Pivot(0, 0)
                        .textWrappingMode = TextWrappingModes.NoWrap;
                UIKit.Pill(page, "종 자료", "link", Skin.Ivory, Anchor.BottomLeft, new Vector2(30, 22), new Vector2(150, 52), () => Platform.OpenUrl(entry.url), 19).Pivot(0, 0);
                UIKit.Pill(page, "카드 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(192, 22), new Vector2(170, 52),
                    () => Souvenir.Export(Souvenir.Kind.Card, entry, region), 19).Pivot(0, 0);
                if (total >= 18) UIKit.Pill(page, "완성 기념품", "medal", Skin.Gold, Anchor.BottomRight, new Vector2(-30, 22), new Vector2(180, 52),
                    // inside the field the journal is itself a modal: come back to it after the rewards panel
                    () => { if (G.ModalOpen) Dialogs.Rewards(() => Build(G.OpenModal(.88f), region, close)); else Dialogs.Rewards(); }, 19).Pivot(1, 0);
            }
            else Fact(page, "search", "관찰 단서", entry.hint, y, Theme.Green, true);
        }

        /// <summary>One row of the fact table: icon + label in a fixed column, text beside it. Returns the next row's y.</summary>
        static float Fact(Transform page, string icon, string label, string text, float y, Color color, bool highlight = false)
        {
            var t = UIKit.Text(page, text, Anchor.TopLeft, new Vector2(156, y), new Vector2(396, 60), 16, Theme.Ink).Pivot(0, 1);
            float h = Mathf.Clamp(t.GetPreferredValues(text, 396, 0).y, 24, 72);
            if (h >= 72) { t.enableAutoSizing = true; t.fontSizeMin = 12; t.fontSizeMax = 16; }
            t.rectTransform.sizeDelta = new Vector2(396, h);
            if (highlight)
            {
                var band = UIKit.Sliced(page, "bar", Anchor.TopLeft, new Vector2(26, y + 8), new Vector2(536, h + 16), Theme.Alpha(color, .1f), 1.4f).Pivot(0, 1);
                band.transform.SetSiblingIndex(t.transform.GetSiblingIndex());
            }
            UIKit.Img(page, "i_" + icon, Anchor.TopLeft, new Vector2(36, y - 1), new Vector2(20, 20), color).Pivot(0, 1);
            UIKit.Text(page, label, Anchor.TopLeft, new Vector2(62, y + 1), new Vector2(96, 24), 15, color).Pivot(0, 1).textWrappingMode = TextWrappingModes.NoWrap;
            LowestY = Mathf.Min(LowestY, y - h);
            return y - h - 18;
        }

        /// <summary>Lowest text edge drawn on the specimen page (QA overflow check; buttons start at -480).</summary>
        public static float LowestY;

        /// <summary>QA: draws every entry and returns the ids whose fact table runs into the footer.</summary>
        public static string AuditOverflow(RectTransform parent)
        {
            var host = UIKit.Node(parent, "Audit");
            var bad = new System.Collections.Generic.List<string>();
            auditingOverflow = true;
            try
            {
                for (int r = 0; r < 3; r++)
                    for (int i = 0; i < 6; i++)
                    {
                        LowestY = 0; Draw(host, r, i, () => { }, false);
                        if (LowestY < -476) bad.Add(G.Catalog.stages[r].creatures[i].id + "(" + Mathf.RoundToInt(LowestY) + ")");
                    }
            }
            finally
            {
                auditingOverflow = false;
                UnityEngine.Object.Destroy(host.gameObject);
            }
            return string.Join(",", bad);
        }

        static string ShortStatus(string status)
        {
            int cut = status.IndexOfAny(new[] { '·', ',', '(' });
            var s = cut > 0 ? status.Substring(0, cut).Trim() : status;
            return s.Length > 14 ? s.Substring(0, 14) + "…" : s;
        }

        static int FirstFound(int region)
        {
            int i = Array.FindIndex(G.Catalog.stages[region].creatures, s => G.Journal.found.Contains(s.id));
            return Mathf.Max(0, i);
        }
    }
}
