using TMPro;
using UnityEngine;

namespace Getbeol
{
    /// <summary>SCREEN 01 — living Songdo coast, logo, one clear call to action.</summary>
    public sealed class TitleScreen : GameScreen
    {
        CoastScene scene;
        RectTransform mascot;
        float t;

        public override void Build()
        {
            scene = CoastScene.Create(Root, 0);
            var top = UIKit.Img(Root, "fade_top", Anchor.Top, Vector2.zero, new Vector2(4000, 260), new Color(.08f, .2f, .26f, .55f));
            var bottom = UIKit.Img(Root, "fade_top", Anchor.Bottom, Vector2.zero, new Vector2(4000, 230), new Color(.06f, .14f, .18f, .78f));
            bottom.rectTransform.localScale = new Vector3(1, -1, 1); bottom.rectTransform.pivot = new Vector2(.5f, 1);

            var logo = UIKit.Img(Safe, "Kit/logo", Anchor.Top, new Vector2(0, -18), new Vector2(640, 251), null, true);
            Tween.Pop(logo.transform, .7f, .1f, .7f);
            var sloganBack = UIKit.Sliced(Safe, "bar", Anchor.Top, new Vector2(0, -272), new Vector2(430, 46), new Color(.1f, .2f, .25f, .55f), 46f / 24f);
            UIKit.Text(sloganBack.transform, "인천의 자연에서 과학을 발견하다.", Anchor.Fill, default, default, 23,
                Theme.Ivory, false, TextAlignmentOptions.Center);
            Tween.Slide(sloganBack.rectTransform, new Vector2(0, -16), .6f, .35f);

            var start = UIKit.Pill(Safe, "탐험 시작", "compass", Skin.Gold, Anchor.Center, new Vector2(0, -78), new Vector2(340, 88),
                () => G.Show(new MapScreen()), 36);
            start.gameObject.AddComponent<Breathe>();
            UIKit.Pill(Safe, "생태 도감", "book", Skin.Ivory, Anchor.Center, new Vector2(-92, -178), new Vector2(170, 62),
                () => G.Show(new JournalScreen(-1, () => G.Show(new TitleScreen()))), 23);
            UIKit.Pill(Safe, "설정", "gear", Skin.Ivory, Anchor.Center, new Vector2(92, -178), new Vector2(170, 62), () => Dialogs.Settings(), 23);

            int found = G.Journal.found.Count;
            if (found > 0)
            {
                var chip = UIKit.Chip(Safe, "medal", ExplorerRank.Name(G.Journal) + "   ·   도감 " + found + " / 18", new Color(.15f, .27f, .33f, .82f), Theme.Ivory,
                    Anchor.TopRight, new Vector2(-22, -22), 40, 17);
                chip.pivot = new Vector2(1, 1);
            }

            mascot = UIKit.Img(Safe, "Art/mascot", Anchor.BottomLeft, new Vector2(26, 34), new Vector2(270, 182), null, true).rectTransform;
            var bubble = UIKit.Panel(Safe, Panel.Card, Anchor.BottomLeft, new Vector2(60, 214), new Vector2(250, 60)).Pivot(0, 0);
            bubble.raycastTarget = false;
            UIKit.Text(bubble.transform, found == 0 ? "갯벌 친구들을 찾으러 가 볼까?" : "다음 갯벌도 기다리고 있어!", Anchor.Fill, default, default, 17,
                Theme.Navy, false, TextAlignmentOptions.Center);
            Tween.Pop(bubble.transform, .5f, 1.1f, .3f);

            UIKit.Text(Safe, "기획·개발  @nerueldev   ·   인천대학교 창의인재개발학과   ·   2026 개인 제작 프로젝트", Anchor.Bottom, new Vector2(0, 16),
                new Vector2(900, 28), 15, Theme.Alpha(Theme.Ivory, .9f), false, TextAlignmentOptions.Center, Theme.BodyShadow);
            UIKit.Round(Safe, "info", Skin.Navy, Anchor.BottomRight, new Vector2(-30, 40), 54, Dialogs.About, "게임 정보");
        }

        public override void Tick(float dt)
        {
            t += dt;
            scene.Drift(dt, G.Journal.still);
            if (!G.Journal.still) mascot.anchoredPosition = new Vector2(26, 34 + Mathf.Abs(Mathf.Sin(t * 1.6f)) * 6);
        }
    }
}
