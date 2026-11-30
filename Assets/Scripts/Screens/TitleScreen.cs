using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>
    /// SCREEN 01 — living Songdo coast with the illustrated logo (and its waving otter) on the left,
    /// one clear call to action on the right.
    /// </summary>
    public sealed class TitleScreen : GameScreen
    {
        CoastScene scene;
        RectTransform logo, shine;
        float t;

        public override void Build()
        {
            scene = CoastScene.Create(Root, 0);
            UIKit.Img(Root, "fade_left", Anchor.Left, Vector2.zero, new Vector2(760, 4000), new Color(.08f, .2f, .26f, .38f)).Pivot(0, .5f);
            var bottom = UIKit.Img(Root, "fade_top", Anchor.Bottom, Vector2.zero, new Vector2(4000, 200), new Color(.06f, .14f, .18f, .72f));
            bottom.rectTransform.localScale = new Vector3(1, -1, 1); bottom.rectTransform.pivot = new Vector2(.5f, 1);

            // logo (masked so a light sweep can glint across it)
            var logoImg = UIKit.Img(Safe, "Kit/logo", Anchor.Left, new Vector2(28, 16), new Vector2(580, 426), null, true).Pivot(0, .5f);
            logo = logoImg.rectTransform;
            logoImg.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            shine = UIKit.Img(logo, "white", Anchor.Center, new Vector2(-900, 0), new Vector2(70, 900), new Color(1, 1, .92f, .38f)).rectTransform;
            shine.localRotation = Quaternion.Euler(0, 0, -24);
            Tween.Pop(logo, .7f, .1f, .7f);

            // speech bubble beside the otter's raised paw
            int found = G.Journal.found.Count;
            var bubble = UIKit.Panel(Safe, Panel.Card, Anchor.Left, new Vector2(520, 196), new Vector2(236, 58)).Pivot(0, .5f);
            bubble.raycastTarget = false;
            UIKit.Text(bubble.transform, found == 0 ? "같이 갯벌을 탐험해 볼까?" : "다음 갯벌도 기다리고 있어!", Anchor.Fill, default, default, 17,
                Theme.Navy, false, TextAlignmentOptions.Midline);
            Tween.Pop(bubble.transform, .5f, 1.1f, .3f);

            // action column
            var col = UIKit.Node(Safe, "Actions", Anchor.Right, new Vector2(-70, -6), new Vector2(420, 330)).Pivot(1, .5f);
            var sloganBack = UIKit.Sliced(col, "bar", Anchor.Top, new Vector2(0, 0), new Vector2(420, 50), new Color(.1f, .2f, .25f, .62f), 50f / 24f);
            UIKit.Text(sloganBack.transform, "인천의 자연에서 과학을 발견하다.", Anchor.Fill, default, default, 20, Theme.Ivory, false, TextAlignmentOptions.Midline);
            Tween.Slide(sloganBack.rectTransform, new Vector2(0, -16), .6f, .35f);
            var start = UIKit.Pill(col, "탐험 시작", "compass", Skin.Gold, Anchor.Top, new Vector2(0, -84), new Vector2(380, 96), () => G.Show(new MapScreen()), 40);
            start.gameObject.AddComponent<Breathe>();
            UIKit.Pill(col, "생태 도감", "book", Skin.Ivory, Anchor.Top, new Vector2(-98, -206), new Vector2(182, 64),
                () => G.Show(new JournalScreen(-1, () => G.Show(new TitleScreen()))), 24);
            UIKit.Pill(col, "설정", "gear", Skin.Ivory, Anchor.Top, new Vector2(98, -206), new Vector2(182, 64), () => Dialogs.Settings(), 24);
            if (found > 0)
                UIKit.Chip(col, "medal", ExplorerRank.Name(G.Journal) + "   ·   도감 " + found + " / 18", new Color(.15f, .27f, .33f, .85f), Theme.Ivory,
                    Anchor.Top, new Vector2(0, -292), 36, 15).Pivot(.5f, 1);

            UIKit.Text(Safe, "기획·개발  @nerueldev   ·   인천대학교 창의인재개발학과   ·   2026 개인 제작 프로젝트", Anchor.Bottom, new Vector2(0, 16),
                new Vector2(900, 28), 15, Theme.Alpha(Theme.Ivory, .9f), false, TextAlignmentOptions.Midline, Theme.BodyShadow);
            UIKit.Round(Safe, "info", Skin.Navy, Anchor.BottomRight, new Vector2(-30, 40), 54, Dialogs.About, "게임 정보");
        }

        public override void Tick(float dt)
        {
            t += dt;
            scene.Drift(dt, G.Journal.still);
            if (G.Journal.still) { shine.gameObject.SetActive(false); return; }
            logo.anchoredPosition = new Vector2(28, 16 + Mathf.Sin(t * 1.3f) * 4);
            float sweep = Mathf.Repeat(t, 5f);   // a glint crosses the logo every five seconds
            shine.anchoredPosition = new Vector2(Mathf.Lerp(-420, 420, Mathf.Clamp01((sweep - 1.2f) / .9f)), 0);
        }
    }
}
