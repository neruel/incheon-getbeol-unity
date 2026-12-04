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
        readonly JournalBook.Selection selection;
        readonly Action back;
        public JournalScreen(int region, Action back)
        {
            selection = new JournalBook.Selection(Mathf.Max(0, region));
            this.back = back;
        }
        public override void Build()
        {
            UIKit.Img(Root, "white", Anchor.Fill, default, default, Theme.Hex("#1F3B46"));
            var map = UIKit.Img(Root, "Art/map", Anchor.Center, Vector2.zero, new Vector2(1672, 941), new Color(1, 1, 1, .16f));
            var fit = map.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 1672f / 941f;
            UIKit.Img(Root, "vignette", Anchor.Fill, default, default, new Color(1, 1, 1, .8f));
            JournalBook.Build(Safe, selection, back ?? (() => G.Show(new MapScreen())), false);
        }
    }

    /// <summary>
    /// The explorer's notebook: region bookmarks and specimen frames on the left page,
    /// the selected specimen's science on the right page. Usable as a screen or as an overlay.
    /// </summary>
    public static class JournalBook
    {
        internal sealed class Selection
        {
            public int region, filterMode, catIndex, index = -1;

            public Selection(int region, int filterMode = 0, int catIndex = 0)
            {
                this.region = region;
                this.filterMode = filterMode;
                this.catIndex = catIndex;
            }
        }

        static readonly string[] Categories = { "갑각류", "연체동물", "조류", "어류·기타" };
        static readonly Color[] CategoryColors = { Theme.Ocean, Theme.Green, Theme.Coral, Theme.Bark };
        static bool auditingOverflow;
        static GameRoot G => GameRoot.I;

        public static Species[] FilterSpecies(Catalog catalog, int filterMode, int region, int catIndex)
        {
            if (catalog?.creatures == null) return Array.Empty<Species>();
            if (filterMode == 1)
            {
                if (catIndex < 0 || catIndex >= Categories.Length) return Array.Empty<Species>();
                return catalog.creatures.Where(species => catIndex == 3
                    ? species.category == "어류" || species.category == "환형동물" || species.category == "염생식물"
                    : species.category == Categories[catIndex]).ToArray();
            }

            if (catalog.stages == null || region < 0 || region >= catalog.stages.Length) return Array.Empty<Species>();
            return catalog.stages[region].creatures
                .Select(spot => Array.Find(catalog.creatures, species => species.id == spot.id))
                .Where(species => species != null).ToArray();
        }

        public static void Build(RectTransform parent, int region, Action close, int filterMode = 0, int catIndex = 0)
            => Build(parent, new Selection(Mathf.Clamp(region, 0, Theme.RegionShort.Length - 1), filterMode,
                Mathf.Clamp(catIndex, 0, Categories.Length - 1)), close, G.ModalOpen);

        internal static void Build(RectTransform parent, Selection selection, Action close, bool modal)
        {
            if (modal)
            {
                G.RebuildModal = () => Build(G.OpenModal(.88f), selection, close, true);
                G.ModalEscape = close;
            }
            var host = UIKit.Node(parent, "Journal");
            Draw(host, selection, close, modal, true);
        }

        static void Draw(RectTransform host, Selection selection, Action close, bool modal, bool animate)
        {
            UIKit.Clear(host);
            bool portrait = UIKit.Portrait;
            int total = G.Journal.found.Count;
            Header(host, portrait, total, close);

            var book = UIKit.Node(host, "Book", Anchor.Center, new Vector2(0, portrait ? -34 : -38),
                portrait ? new Vector2(676, 1136) : new Vector2(1200, 604));
            UIKit.Sliced(book, "card", Anchor.Fill, default, default, Theme.Bark, 1.4f);
            RectTransform grid = UIKit.Panel(book, Panel.Paper, portrait ? Anchor.Center : Anchor.Left,
                portrait ? Vector2.zero : new Vector2(14, 0), portrait ? new Vector2(650, 1110) : new Vector2(576, 576)).rectTransform;
            RectTransform page = grid;
            if (portrait)
            {
                UIKit.Img(grid, "white", Anchor.Top, new Vector2(0, -414), new Vector2(606, 2), Theme.Line);
            }
            else
            {
                var right = UIKit.Panel(book, Panel.Paper, Anchor.Right, new Vector2(-14, 0), new Vector2(576, 576));
                page = UIKit.Node(right.transform, "Specimen detail", Anchor.Top, Vector2.zero, new Vector2(576, 550));
                UIKit.Img(book, "fade_left", Anchor.Center, new Vector2(16, 0), new Vector2(36, 570), new Color(.35f, .22f, .1f, .35f));
                var spine = UIKit.Img(book, "fade_left", Anchor.Center, new Vector2(-16, 0), new Vector2(36, 570), new Color(.35f, .22f, .1f, .35f));
                spine.rectTransform.localScale = new Vector3(-1, 1, 1);
            }

            var species = FilterSpecies(G.Catalog, selection.filterMode, selection.region, selection.catIndex);
            if (selection.index < 0 || selection.index >= species.Length)
                selection.index = Mathf.Max(0, Array.FindIndex(species, s => G.Journal.found.Contains(s.id)));
            Filters(grid, selection, species, portrait, (mode, value) =>
            {
                selection.filterMode = mode;
                if (mode == 0) selection.region = value;
                else selection.catIndex = value;
                selection.index = -1;
                Draw(host, selection, close, modal, false);
            });

            Specimens(grid, species, selection.index, portrait, animate, index =>
            {
                selection.index = index;
                Draw(host, selection, close, modal, false);
            });
            if (species.Length > 0)
                Detail(page, species[selection.index], portrait, total,
                    () => { if (modal) Dialogs.Rewards(() => Build(G.OpenModal(.88f), selection, close, true)); else Dialogs.Rewards(); });
        }

        static void Header(RectTransform host, bool portrait, int total, Action close)
        {
            if (portrait)
            {
                UIKit.Ribbon(host, "생태 도감", "green", Anchor.TopLeft, new Vector2(6, -4), 250, 30);
                var progress = UIKit.Panel(host, Panel.Glass, Anchor.Top, new Vector2(30, -14), new Vector2(290, 54));
                UIKit.Img(progress.transform, "i_medal", Anchor.Left, new Vector2(14, 0), new Vector2(26, 26), Theme.Gold);
                UIKit.Text(progress.transform, ExplorerRank.Name(G.Journal), Anchor.Left, new Vector2(52, 0), new Vector2(142, 32), 19, Theme.Ivory, true);
                UIKit.Text(progress.transform, total + " / 18", Anchor.Right, new Vector2(-16, 0), new Vector2(80, 32),
                    23, Theme.Gold, true, TextAlignmentOptions.Right);
                UIKit.Round(host, "close", Skin.Navy, Anchor.TopRight, new Vector2(-14, -14), 54, close);
                return;
            }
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
        }

        static void Filters(RectTransform page, Selection selection, Species[] species, bool portrait, Action<int, int> select)
        {
            bool byCategory = selection.filterMode == 1;
            for (int i = 0; i < 3; i++)
            {
                int region = i;
                bool active = !byCategory && i == selection.region;
                UIKit.Pill(page, Theme.RegionShort[i], null, active ? (i == 0 ? Skin.Ocean : i == 1 ? Skin.Green : Skin.Coral) : Skin.Ivory,
                    Anchor.TopLeft, new Vector2(portrait ? 15 + i * 210 : 28 + i * 178, portrait ? -16 : -20),
                    portrait ? new Vector2(200, 44) : new Vector2(164, 42), () => select(0, region), 20);
            }
            for (int i = 0; i < Categories.Length; i++)
            {
                int category = i;
                bool active = byCategory && i == selection.catIndex;
                float height = portrait ? 32 : 30;
                var chip = UIKit.Sliced(page, "bar", Anchor.TopLeft, new Vector2(portrait ? 14 + i * 158 : 26 + i * 134, portrait ? -68 : -70),
                    new Vector2(portrait ? 148 : 122, height), active ? CategoryColors[i] : Theme.Hex("#EFE4CB"), height / 24);
                chip.name = Categories[i];
                chip.raycastTarget = true;
                var button = chip.gameObject.AddComponent<Button>();
                button.targetGraphic = chip;
                chip.gameObject.AddComponent<ButtonFeel>();
                button.onClick.AddListener(() => select(1, category));
                UIKit.Text(chip.transform, Categories[i], Anchor.Fill, default, default, 17, active ? Color.white : Theme.Navy,
                    true, TextAlignmentOptions.Midline);
            }
            int got = species.Count(s => G.Journal.found.Contains(s.id));
            string title = byCategory ? Categories[selection.catIndex] : G.Catalog.stages[selection.region].name;
            Color color = byCategory ? CategoryColors[selection.catIndex] : Theme.RegionColor[selection.region];
            float y = portrait ? -119 : -121;
            UIKit.Text(page, title, Anchor.TopLeft, new Vector2(portrait ? 20 : 30, y), new Vector2(330, 34),
                portrait ? 24 : 28, Theme.Navy, true, TextAlignmentOptions.MidlineLeft).Pivot(0, .5f);
            UIKit.Bar(page, Anchor.TopRight, new Vector2(-98, y), new Vector2(portrait ? 140 : 120, 10),
                got / (float)Mathf.Max(1, species.Length), color).transform.parent.Pivot(1, .5f);
            UIKit.Text(page, got + " / " + species.Length, Anchor.TopRight, new Vector2(-28, y), new Vector2(66, 34),
                24, Theme.Navy, true, TextAlignmentOptions.MidlineRight).Pivot(1, .5f);
        }

        static void Specimens(RectTransform page, Species[] species, int index, bool portrait, bool animate, Action<int> select)
        {
            int stampCount = 0;
            for (int i = 0; i < species.Length; i++)
            {
                int k = i;
                var c = species[i];
                bool known = G.Journal.found.Contains(c.id);
                bool sel = i == index;
                var frame = UIKit.Panel(page, Panel.Card, Anchor.TopLeft,
                    portrait ? new Vector2(11 + i % 3 * 212, -142 - i / 3 * 132) : new Vector2(27 + i % 3 * 178, -148 - i / 3 * 194),
                    portrait ? new Vector2(204, 124) : new Vector2(166, 180),
                    sel ? Theme.Hex("#FFE9B0") : known ? Color.white : Theme.Hex("#EFE4CB"));
                var b = frame.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; frame.gameObject.AddComponent<ButtonFeel>();
                b.onClick.AddListener(() => select(k));
                if (sel) UIKit.Sliced(frame.transform, "card", Anchor.Fill, default, default, Theme.Gold, .9f).color = new Color(.94f, .75f, .35f, .9f);
                UIKit.Img(frame.transform, "glow", Anchor.Top, new Vector2(0, -8), new Vector2(150, portrait ? 84 : 120), new Color(1, 1, 1, known ? .9f : .3f));
                UIKit.Img(frame.transform, "Creatures/" + c.id, Anchor.Top, new Vector2(0, portrait ? -8 : -12),
                    portrait ? new Vector2(136, 80) : new Vector2(136, 116), known ? Color.white : Theme.Locked, true);
                if (!known) UIKit.Text(frame.transform, "?", Anchor.Top, new Vector2(0, portrait ? -22 : -40), new Vector2(60, 60),
                    portrait ? 34 : 44, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
                var name = UIKit.Text(frame.transform, known ? c.name : "미발견", Anchor.Bottom, new Vector2(0, portrait ? 7 : 18),
                    portrait ? new Vector2(190, 30) : new Vector2(156, 36), known ? 19 : 16,
                    known ? Theme.Navy : Theme.Muted, known, TextAlignmentOptions.Center);
                FitSingleLine(name, 13);
                UIKit.Text(frame.transform, SpecimenNumber(c, SpeciesRegion(c)).ToString("00"), Anchor.TopLeft,
                    new Vector2(10, -6), new Vector2(40, 20), 12, Theme.Muted);
                if (known)
                {
                    var check = UIKit.Img(frame.transform, "disc", Anchor.TopRight, new Vector2(-8, -8), new Vector2(24, 24), Theme.Green).Pivot(1, 1);
                    UIKit.Img(check.transform, "i_check", Anchor.Center, Vector2.zero, new Vector2(15, 15), Color.white);
                }
                if (!auditingOverflow && known && G.Journal.MarkSeen(c.id))
                {
                    // sits on the card's lower-right edge so the specimen illustration stays visible
                    var stamp = UIKit.Sliced(frame.transform, "bar", Anchor.BottomRight, new Vector2(10, portrait ? 35 : 46), new Vector2(72, 30),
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
            else if (!animate && !auditingOverflow) G.Sound("page", .7f);
        }

        static void Detail(RectTransform page, Species entry, bool portrait, int total, Action openRewards)
        {
            int region = SpeciesRegion(entry);
            int number = SpecimenNumber(entry, region);
            bool has = G.Journal.found.Contains(entry.id);
            float topOffset = portrait ? -426 : 0;

            float medalSize = portrait ? 118 : 150;
            var medal = UIKit.Node(page, "Medal", Anchor.TopLeft,
                new Vector2(portrait ? 22 : 34, topOffset + (portrait ? -10 : -30)), Vector2.one * medalSize).Pivot(0, 1);
            UIKit.Img(medal, "disc", Anchor.Fill, default, default, Theme.Hex("#FFFBF1"));
            UIKit.Img(medal, "ring", Anchor.Fill, default, default, has ? Theme.Gold : Theme.Line);
            UIKit.Img(medal, "Creatures/" + entry.id, Anchor.Center, Vector2.zero,
                portrait ? new Vector2(98, 92) : new Vector2(126, 118), has ? Color.white : Theme.Locked, true);
            if (!has) UIKit.Img(medal, "i_lock", Anchor.Center, Vector2.zero, Vector2.one * (portrait ? 28 : 34), Theme.Alpha(Theme.Ivory, .9f));

            float tx = portrait ? 156 : 204;
            float tw = portrait ? 470 : 350;
            UIKit.Text(page, "생물 표본  " + number.ToString("00") + "  ·  " + entry.category, Anchor.TopLeft,
                new Vector2(tx, topOffset + (portrait ? -10 : -38)), new Vector2(tw, 22), 14, Theme.Green).Pivot(0, 1);
            var name = UIKit.Text(page, has ? entry.name : "아직 만나지 못한 생물", Anchor.TopLeft,
                new Vector2(tx - 2, topOffset + (portrait ? -32 : -60)), new Vector2(tw + 10, portrait ? 44 : 50),
                has ? (portrait ? 34 : 40) : (portrait ? 24 : 28), Theme.Navy, true).Pivot(0, 1);
            name.enableAutoSizing = true; name.fontSizeMin = 20; name.fontSizeMax = has ? (portrait ? 34 : 40) : (portrait ? 24 : 28); name.textWrappingMode = TextWrappingModes.NoWrap;
            if (has)
            {
                UIKit.Text(page, entry.sci, Anchor.TopLeft, new Vector2(tx, topOffset + (portrait ? -78 : -110)), new Vector2(tw, 22), 15, Theme.Muted).Pivot(0, 1).fontStyle = FontStyles.Italic;
                var chip = UIKit.Chip(page, "pin", Theme.RegionShort[region], Theme.RegionColor[region], Color.white, Anchor.TopLeft,
                    new Vector2(tx, topOffset + (portrait ? -104 : -140)), 28, 13).Pivot(0, 1);
                if (!string.IsNullOrEmpty(entry.status))
                    UIKit.Chip(page, "leaf", ShortStatus(entry.status), Theme.Coral, Color.white, Anchor.TopLeft,
                        new Vector2(tx + 8 + chip.sizeDelta.x, topOffset + (portrait ? -104 : -140)), 28, 13).Pivot(0, 1);
            }
            else UIKit.Text(page, Theme.RegionShort[region] + " 갯벌을 탐험해 찾으면 기록이 채워져요.", Anchor.TopLeft,
                new Vector2(tx, topOffset + (portrait ? -82 : -112)), new Vector2(tw, 48), 15, Theme.Muted).Pivot(0, 1);

            float divY = topOffset + (portrait ? -144 : -198);
            UIKit.Img(page, "white", Anchor.TopLeft, new Vector2(portrait ? 22 : 34, divY), new Vector2(portrait ? 606 : 510, 2), Theme.Line).Pivot(0, 1);
            float y = divY - (portrait ? 18 : 16);
            if (has)
            {
                y = Fact(page, "feature", "관찰 포인트", entry.feature, y, Theme.Coral, portrait, true);
                y = Fact(page, "habitat", "사는 곳", entry.habitat, y, Theme.Green, portrait);
                y = Fact(page, "food", "먹이", entry.food, y, Theme.Ocean, portrait);
                Fact(page, "leaf", "생태 이야기", entry.description, y, Theme.Bark, portrait);
                if (entry.sources != null && entry.sources.Length > 0)
                    UIKit.Text(page, "출처  " + string.Join(" · ", entry.sources.Take(2)), Anchor.BottomLeft,
                        new Vector2(portrait ? 24 : 30, 84), new Vector2(portrait ? 602 : 516, 20), 12, Theme.Muted).Pivot(0, 0)
                        .textWrappingMode = TextWrappingModes.NoWrap;
                if (portrait)
                {
                    float bw = total >= 18 ? 194 : 292;
                    UIKit.Pill(page, "종 자료", "link", Skin.Ivory, Anchor.BottomLeft, new Vector2(22, 20), new Vector2(bw, 54), () => Platform.OpenUrl(entry.url), 19).Pivot(0, 0);
                    UIKit.Pill(page, "카드 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(22 + bw + 12, 20), new Vector2(bw, 54),
                        () => Souvenir.Export(Souvenir.Kind.Card, entry, region), 19).Pivot(0, 0);
                    if (total >= 18) UIKit.Pill(page, "완성 기념품", "medal", Skin.Gold, Anchor.BottomRight, new Vector2(-22, 20), new Vector2(bw, 54), openRewards, 19).Pivot(1, 0);
                }
                else
                {
                    UIKit.Pill(page, "종 자료", "link", Skin.Ivory, Anchor.BottomLeft, new Vector2(24, 10), new Vector2(150, 52), () => Platform.OpenUrl(entry.url), 19).Pivot(0, 0);
                    UIKit.Pill(page, "카드 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(186, 10), new Vector2(170, 52),
                        () => Souvenir.Export(Souvenir.Kind.Card, entry, region), 19).Pivot(0, 0);
                    if (total >= 18) UIKit.Pill(page, "완성 기념품", "medal", Skin.Gold, Anchor.BottomRight, new Vector2(-24, 10), new Vector2(180, 52), openRewards, 19).Pivot(1, 0);
                }
            }
            else Fact(page, "search", "관찰 단서", entry.hint, y, Theme.Green, portrait, true);
        }

        /// <summary>One row of the fact table: icon + label in a fixed column, text beside it. Returns the next row's y.</summary>
        static float Fact(Transform page, string icon, string label, string text, float y, Color color, bool portrait, bool highlight = false)
        {
            float textX = portrait ? 152 : 148;
            float textW = portrait ? 472 : 398;
            float maxH = portrait ? 78 : 70;
            var t = UIKit.Text(page, text, Anchor.TopLeft, new Vector2(textX, y), new Vector2(textW, 60), portrait ? 17 : 16, Theme.Ink).Pivot(0, 1);
            float h = Mathf.Clamp(t.GetPreferredValues(text, textW, 0).y, 24, maxH);
            if (h >= maxH) { t.enableAutoSizing = true; t.fontSizeMin = 12; t.fontSizeMax = portrait ? 17 : 16; }
            t.rectTransform.sizeDelta = new Vector2(textW, h);
            if (highlight)
            {
                var band = UIKit.Sliced(page, "bar", Anchor.TopLeft, new Vector2(portrait ? 18 : 22, y + 8), new Vector2(portrait ? 614 : 532, h + 16), Theme.Alpha(color, .1f), 1.4f).Pivot(0, 1);
                band.transform.SetSiblingIndex(t.transform.GetSiblingIndex());
            }
            UIKit.Img(page, "i_" + icon, Anchor.TopLeft, new Vector2(portrait ? 26 : 30, y - 1), new Vector2(20, 20), color).Pivot(0, 1);
            UIKit.Text(page, label, Anchor.TopLeft, new Vector2(portrait ? 52 : 56, y + 1), new Vector2(94, 24), 15, color).Pivot(0, 1).textWrappingMode = TextWrappingModes.NoWrap;
            LowestY = Mathf.Min(LowestY, y - h);
            return y - h - (portrait ? 16 : 16);
        }

        /// <summary>Lowest text edge drawn on the specimen page (QA overflow check).</summary>
        public static float LowestY;

        /// <summary>QA: draws every entry and returns the ids whose fact table runs into the footer.</summary>
        public static string AuditOverflow(RectTransform parent)
        {
            var host = UIKit.Node(parent, "Audit");
            var bad = new System.Collections.Generic.List<string>();
            float limit = UIKit.Portrait ? -1006f : -462f;
            auditingOverflow = true;
            try
            {
                for (int r = 0; r < 3; r++)
                    for (int i = 0; i < 6; i++)
                    {
                        LowestY = 0;
                        var sel = new Selection(r, 0, 0) { index = i };
                        Draw(host, sel, () => { }, false, false);
                        if (LowestY < limit) bad.Add(G.Catalog.stages[r].creatures[i].id + "(" + Mathf.RoundToInt(LowestY) + ")");
                    }
            }
            finally
            {
                auditingOverflow = false;
                UnityEngine.Object.Destroy(host.gameObject);
            }
            return string.Join(",", bad);
        }

        static int SpeciesRegion(Species entry) => Mathf.Max(0, G.RegionIndex(entry.stage));

        static int SpecimenNumber(Species entry, int region)
        {
            var list = G.Catalog.stages[region].creatures;
            int idx = Array.FindIndex(list, s => s.id == entry.id);
            return region * 6 + Mathf.Max(0, idx) + 1;
        }

        static void FitSingleLine(TextMeshProUGUI text, float minSize)
        {
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true;
            text.fontSizeMin = minSize;
            text.fontSizeMax = text.fontSize;
        }

        static string ShortStatus(string status)
        {
            int cut = status.IndexOfAny(new[] { '·', ',', '(' });
            var s = cut > 0 ? status.Substring(0, cut).Trim() : status;
            return s.Length > 14 ? s.Substring(0, 14) + "…" : s;
        }
    }
}
