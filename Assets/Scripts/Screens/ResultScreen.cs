using TMPro;
using UnityEngine;

namespace Getbeol
{
    /// <summary>SCREEN 06 — expedition complete: achievement first, then next steps and field etiquette.</summary>
    public sealed class ResultScreen : GameScreen
    {
        readonly int region, stars, hints, rankBefore; readonly float seconds; readonly bool newBest, completedJournal, firstClear;
        CoastScene scene;
        RectTransform mascot;
        Vector2 mascotHome;
        bool postcardSeen, builtOnce;
        float t;

        public ResultScreen(int region, int stars, float seconds, int hints, bool newBest, int rankBefore = -1, bool completedJournal = false, bool firstClear = false)
        { this.firstClear = firstClear; this.region = region; this.stars = stars; this.seconds = seconds; this.hints = hints; this.newBest = newBest; this.rankBefore = rankBefore; this.completedJournal = completedJournal; }

        public override string Track => null;

        public override void Build()
        {
            bool p = UIKit.Portrait;
            bool firstBuild = !builtOnce;
            builtOnce = true;
            if (firstBuild)
            {
                // victory fanfare over a short silence, then the explorer theme comes back
                G.Music("title", 2.8f); G.Sound("fanfare", .9f);
            }
            var stage = G.Catalog.stages[region];
            scene = CoastScene.Create(Root, region);
            UIKit.Img(Root, "white", Anchor.Fill, default, default, new Color(.06f, .14f, .18f, .42f));
            UIKit.Img(Root, "vignette", Anchor.Fill, default, default, new Color(1, 1, 1, .7f));

            // ribbon + laurels + stars
            var head = UIKit.Node(Safe, "Head", Anchor.Top, new Vector2(0, p ? -24 : -26), new Vector2(p ? 660 : 700, 200)).Pivot(.5f, 1);
            float lx = p ? 248 : 282;
            var lL = UIKit.Img(head, "laurel", Anchor.Top, new Vector2(-lx, -8), new Vector2(84, 138));
            var lRHolder = UIKit.Node(head, "Laurel right", Anchor.Top, new Vector2(lx, -8), new Vector2(84, 138));
            var lR = UIKit.Img(lRHolder, "laurel", Anchor.Fill, default, default); lR.rectTransform.localScale = new Vector3(-1, 1, 1);
            var ribbon = UIKit.Ribbon(head, "탐험 완료!", "coral", Anchor.Top, new Vector2(0, -12), p ? 460 : 540, p ? 40 : 44);
            if (firstBuild) { Tween.Pop(ribbon, .55f, .05f, .5f); Tween.Pop(lL.transform, .5f, .2f, .3f); Tween.Pop(lRHolder, .5f, .2f, .3f); }
            for (int i = 0; i < 3; i++)
            {
                bool on = i < stars; float size = i == 1 ? 92 : 76;
                var s = UIKit.Img(head, on ? "star_on" : "star_off", Anchor.Top, new Vector2((i - 1) * 96, i == 1 ? -112 : -122), new Vector2(size, size));
                if (firstBuild) Tween.Pop(s.transform, .5f, .45f + i * .18f, 0);
            }

            int rankNow = ExplorerRank.Index(G.Journal);
            bool rankUp = rankBefore >= 0 && rankNow > rankBefore;
            var best = G.Journal.Best(stage.id);

            if (p)
            {
                // portrait report panel: badge header + divider + 4 stats + 6-creature strip
                var panel = UIKit.Panel(Safe, Panel.Paper, Anchor.Center, new Vector2(0, 26), new Vector2(656, 540));
                if (firstBuild) Tween.Slide(panel.rectTransform, new Vector2(0, -40), .5f, .2f);
                var pt = panel.transform;
                var badge = UIKit.Img(pt, "badge_" + stage.id, Anchor.TopLeft, new Vector2(36, -34), new Vector2(146, 146)).Pivot(0, 1);
                StampBadge(badge, panel.rectTransform, pt, new Vector2(-218, 160), firstBuild);
                UIKit.Text(pt, "탐험 보고서  ·  " + stage.name, Anchor.TopLeft, new Vector2(206, -38), new Vector2(420, 24), 15, Theme.Green).Pivot(0, 1);
                UIKit.Text(pt, Theme.RegionShort[region] + " 탐험 배지", Anchor.TopLeft, new Vector2(206, -68), new Vector2(420, 36), 28, Theme.Navy, true).Pivot(0, 1);
                UIKit.Text(pt, Theme.RegionTheme[region], Anchor.TopLeft, new Vector2(206, -108), new Vector2(420, 24), 15, Theme.Muted).Pivot(0, 1);
                var rankChip = UIKit.Chip(pt, "medal", rankUp ? "등급 상승!  " + ExplorerRank.Names[rankNow] : ExplorerRank.Names[rankNow],
                    rankUp ? Theme.Gold : Theme.Alpha(Theme.Navy, .85f), rankUp ? Theme.Hex("#4A2E0C") : Theme.Ivory,
                    Anchor.TopLeft, new Vector2(206, -142), 34, 15).Pivot(0, 1);
                if (rankUp && firstBuild) { Tween.Pop(rankChip, .6f, 1.4f, .2f); G.Sound("clear", .5f); }

                UIKit.Img(pt, "white", Anchor.Top, new Vector2(0, -200), new Vector2(592, 2), Theme.Line);
                Stat(pt, "check", "발견한 생물", "6 / 6", -220, Theme.Green);
                Stat(pt, "clock", "탐험 시간", Theme.Clock(seconds), -268, Theme.Ocean);
                Stat(pt, "star", "최고 기록", best != null ? Theme.Clock(best.seconds) + "  ·  ★" + best.stars : "-", -316, Theme.Gold);
                Stat(pt, "search", "위치 힌트", hints + " / " + FieldRun.MaxHints + " 사용", -364, Theme.Coral);
                if (newBest)
                {
                    var chip = UIKit.Chip(pt, "star", "새 기록!", Theme.Coral, Color.white, Anchor.TopLeft, new Vector2(360, -266), 30, 15).Pivot(0, 1);
                    if (firstBuild) Tween.Pop(chip, .5f, 1.1f, .3f);
                }
                for (int i = 0; i < stage.creatures.Length; i++)
                {
                    var slot = UIKit.Img(pt, "slot", Anchor.BottomLeft, new Vector2(42 + i * 96, 24), new Vector2(84, 84)).Pivot(0, 0);
                    UIKit.Img(slot.transform, "Creatures/" + stage.creatures[i].id, Anchor.Center, new Vector2(0, 2), new Vector2(62, 62), null, true);
                    if (firstBuild) Tween.Pop(slot.transform, .35f, .9f + i * .07f, .4f);
                }

                mascotHome = new Vector2(18, 228);
                mascot = UIKit.Mascot(Safe, rankUp ? "jump" : stars >= 3 ? "success" : "smile", Anchor.BottomLeft, mascotHome, 156).Pivot(0, 0).rectTransform;

                // portrait two-row actions
                var row = UIKit.Node(Safe, "Actions", Anchor.Bottom, new Vector2(0, 56), new Vector2(656, 156)).Pivot(.5f, 0);
                UIKit.Pill(row, "다음 탐험", "map", Skin.Gold, Anchor.TopLeft, new Vector2(0, 0), new Vector2(266, 72), () => G.Show(new MapScreen()), 26).Pivot(0, 1)
                    .gameObject.AddComponent<Breathe>();
                UIKit.Pill(row, "다시 탐험", "refresh", Skin.Ivory, Anchor.TopLeft, new Vector2(278, -3), new Vector2(183, 66), () => G.Show(new FieldScreen(region)), 21).Pivot(0, 1);
                UIKit.Pill(row, "생태 도감", "book", Skin.Ivory, Anchor.TopRight, new Vector2(0, -3), new Vector2(183, 66),
                    () => G.Show(new JournalScreen(region, () => G.Show(new ResultScreen(region, stars, seconds, hints, false)))), 21).Pivot(1, 1);

                UIKit.Pill(row, "배지 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(0, 6), new Vector2(210, 62), () => Souvenir.Export(Souvenir.Kind.Badge, null, region), 20).Pivot(0, 0);
                var postcard = UIKit.Pill(row, "탐사 엽서", "camera", Skin.Coral, Anchor.Bottom, new Vector2(0, 6), new Vector2(210, 62), () => { postcardSeen = true; Dialogs.Postcard(region); }, 20).Pivot(.5f, 0);
                UIKit.Pill(row, "현장 안내", "pin", Skin.Ocean, Anchor.BottomRight, new Vector2(0, 6), new Vector2(210, 62), () => Dialogs.Visit(region), 20).Pivot(1, 0);
                if (firstClear)
                {
                    var fresh = UIKit.Chip(row, null, "NEW", Theme.Coral, Theme.Ivory, Anchor.Bottom, new Vector2(88, 54), 24, 13);
                    fresh.localRotation = Quaternion.Euler(0, 0, 8);
                    postcard.gameObject.AddComponent<Breathe>().amount = .04f;
                    if (!completedJournal && firstBuild && !postcardSeen)
                        Tween.Run(row, 2.3f, k => { }, Tween.Linear, 0, () => { if (row && !G.ModalOpen && !postcardSeen && G.Current == this) { postcardSeen = true; Dialogs.Postcard(region); } });
                }

                UIKit.Text(Safe, "실제 갯벌에서는 물때를 먼저 확인하고, 생물은 잡지 말고 눈으로만 관찰해요.", Anchor.Bottom, new Vector2(0, 14), new Vector2(660, 36), 14,
                    Theme.Ivory, false, TextAlignmentOptions.Center, Theme.BodyShadow);
            }
            else
            {
                // landscape report panel
                var panel = UIKit.Panel(Safe, Panel.Paper, Anchor.Center, new Vector2(40, -44), new Vector2(820, 344));
                if (firstBuild) Tween.Slide(panel.rectTransform, new Vector2(0, -40), .5f, .2f);
                var pt = panel.transform;
                UIKit.Text(pt, "탐험 보고서  ·  " + stage.name, Anchor.TopLeft, new Vector2(40, -26), new Vector2(500, 24), 15, Theme.Green).Pivot(0, 1);
                Stat(pt, "check", "발견한 생물", "6 / 6", -62, Theme.Green);
                Stat(pt, "clock", "탐험 시간", Theme.Clock(seconds), -112, Theme.Ocean);
                Stat(pt, "star", "최고 기록", best != null ? Theme.Clock(best.seconds) + "  ·  ★" + best.stars : "-", -162, Theme.Gold);
                Stat(pt, "search", "위치 힌트", hints + " / " + FieldRun.MaxHints + " 사용", -212, Theme.Coral);
                if (newBest)
                {
                    var chip = UIKit.Chip(pt, "star", "새 기록!", Theme.Coral, Color.white, Anchor.TopLeft, new Vector2(300, -110), 28, 14).Pivot(0, 1);
                    if (firstBuild) Tween.Pop(chip, .5f, 1.1f, .3f);
                }
                UIKit.Img(pt, "white", Anchor.TopRight, new Vector2(-290, -40), new Vector2(2, 210), Theme.Line).Pivot(1, 1);
                var badge = UIKit.Img(pt, "badge_" + stage.id, Anchor.TopRight, new Vector2(-70, -40), new Vector2(150, 150)).Pivot(1, 1);
                StampBadge(badge, panel.rectTransform, pt, new Vector2(275, 75), firstBuild);
                UIKit.Text(pt, Theme.RegionShort[region] + " 탐험 배지", Anchor.TopRight, new Vector2(-40, -196), new Vector2(210, 30), 19, Theme.Navy, true, TextAlignmentOptions.Center).Pivot(1, 1);
                UIKit.Text(pt, Theme.RegionTheme[region], Anchor.TopRight, new Vector2(-40, -222), new Vector2(210, 24), 14, Theme.Muted, false, TextAlignmentOptions.Center).Pivot(1, 1);
                for (int i = 0; i < stage.creatures.Length; i++)
                {
                    var slot = UIKit.Img(pt, "slot", Anchor.BottomLeft, new Vector2(38 + i * 62, 26), new Vector2(56, 56)).Pivot(0, 0);
                    UIKit.Img(slot.transform, "Creatures/" + stage.creatures[i].id, Anchor.Center, new Vector2(0, 2), new Vector2(40, 40), null, true);
                    if (firstBuild) Tween.Pop(slot.transform, .35f, .9f + i * .07f, .4f);
                }

                var row = UIKit.Node(Safe, "Actions", Anchor.Bottom, new Vector2(40, 52), new Vector2(880, 70)).Pivot(.5f, 0);
                UIKit.Pill(row, "다음 탐험", "map", Skin.Gold, Anchor.Left, new Vector2(0, 0), new Vector2(220, 70), () => G.Show(new MapScreen()), 28).Pivot(0, .5f)
                    .gameObject.AddComponent<Breathe>();
                UIKit.Pill(row, "다시 탐험", "refresh", Skin.Ivory, Anchor.Left, new Vector2(234, 0), new Vector2(178, 62), () => G.Show(new FieldScreen(region)), 21).Pivot(0, .5f);
                UIKit.Pill(row, "생태 도감", "book", Skin.Ivory, Anchor.Left, new Vector2(424, 0), new Vector2(178, 62),
                    () => G.Show(new JournalScreen(region, () => G.Show(new ResultScreen(region, stars, seconds, hints, false)))), 21).Pivot(0, .5f);
                UIKit.Round(row, "download", Skin.Green, Anchor.Left, new Vector2(648, 6), 58, () => Souvenir.Export(Souvenir.Kind.Badge, null, region), "배지 저장");
                var postcard = UIKit.Round(row, "camera", Skin.Coral, Anchor.Left, new Vector2(730, 6), 58, () => { postcardSeen = true; Dialogs.Postcard(region); }, "탐사 엽서");
                UIKit.Round(row, "pin", Skin.Ocean, Anchor.Left, new Vector2(812, 6), 58, () => Dialogs.Visit(region), "현장 안내");
                if (firstClear)
                {
                    var fresh = UIKit.Chip(row, null, "NEW", Theme.Coral, Theme.Ivory, Anchor.Left, new Vector2(744, 40), 24, 13);
                    fresh.localRotation = Quaternion.Euler(0, 0, 8);
                    postcard.gameObject.AddComponent<Breathe>().amount = .06f;
                    if (!completedJournal && firstBuild && !postcardSeen)
                        Tween.Run(row, 2.3f, k => { }, Tween.Linear, 0, () => { if (row && !G.ModalOpen && !postcardSeen && G.Current == this) { postcardSeen = true; Dialogs.Postcard(region); } });
                }

                UIKit.Text(Safe, "실제 갯벌에서는 물때를 먼저 확인하고, 생물은 잡지 말고 눈으로만 관찰해요.", Anchor.Bottom, new Vector2(40, 12), new Vector2(900, 26), 15,
                    Theme.Ivory, false, TextAlignmentOptions.Center, Theme.BodyShadow);

                mascotHome = new Vector2(40, 70);
                mascot = UIKit.Mascot(Safe, rankUp ? "jump" : stars >= 3 ? "success" : "smile", Anchor.BottomLeft, mascotHome, 230).Pivot(0, 0).rectTransform;
                var rankChip = UIKit.Chip(pt, "medal", rankUp ? "등급 상승!  " + ExplorerRank.Names[rankNow] : ExplorerRank.Names[rankNow], rankUp ? Theme.Gold : Theme.Alpha(Theme.Navy, .85f),
                    rankUp ? Theme.Hex("#4A2E0C") : Theme.Ivory, Anchor.TopRight, new Vector2(-145, -258), 30, 14);
                rankChip.pivot = new Vector2(.5f, 1); rankChip.anchoredPosition = new Vector2(-145, -258);
                if (rankUp && firstBuild) { Tween.Pop(rankChip, .6f, 1.4f, .2f); G.Sound("clear", .5f); }
            }

            if (completedJournal && firstBuild) Dialogs.Rewards(null, false);
        }

        void StampBadge(UnityEngine.UI.Image badge, RectTransform panelRt, Transform parent, Vector2 burstAt, bool animate)
        {
            var bt = badge.rectTransform;
            if (!animate) { bt.gameObject.AddComponent<Breathe>().amount = .02f; return; }
            Tween.Run(bt, .42f, k =>
            {
                float s = Mathf.LerpUnclamped(1.9f, 1f, k);
                bt.localScale = new Vector3(s, s, 1); bt.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(16, 0, k));
                badge.color = new Color(1, 1, 1, Mathf.Clamp01(k * 2.5f));
            }, Tween.OutBack, .9f, () =>
            {
                G.Sound("found", .5f);
                var home = panelRt.anchoredPosition;
                Tween.Run(panelRt, .22f, k => panelRt.anchoredPosition = home + new Vector2(0, Mathf.Sin(k * Mathf.PI * 3) * 5 * (1 - k)), Tween.Linear, 0,
                    () => { if (panelRt) panelRt.anchoredPosition = home; });
                Burst.Play(parent, burstAt, 12, Theme.Gold, 120);
                if (bt) bt.gameObject.AddComponent<Breathe>().amount = .02f;
            });
        }

        void Stat(Transform p, string icon, string label, string value, float y, Color color)
        {
            UIKit.Img(p, "i_" + icon, Anchor.TopLeft, new Vector2(42, y - 6), new Vector2(24, 24), color).Pivot(0, 1);
            UIKit.Text(p, label, Anchor.TopLeft, new Vector2(78, y), new Vector2(130, 36), 18, Theme.Muted).Pivot(0, 1);
            UIKit.Text(p, value, Anchor.TopLeft, new Vector2(196, y - 2), new Vector2(200, 36), 24, Theme.Navy, true).Pivot(0, 1);
        }

        public override void Tick(float dt)
        {
            t += dt;
            scene.Drift(dt, G.Journal.still, .6f);
            if (!G.Journal.still && mascot) mascot.anchoredPosition = mascotHome + new Vector2(0, Mathf.Abs(Mathf.Sin(t * 3f)) * 12);
        }
    }
}
