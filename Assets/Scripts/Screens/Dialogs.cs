using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>Modal panels shared by several screens: messages, choices, settings, credits and field visits.</summary>
    public static class Dialogs
    {
        static GameRoot G => GameRoot.I;

        /// <summary>Paper panel with a ribbon title and an optional close button. Returns the panel.</summary>
        public static RectTransform Frame(string title, string ribbon, Vector2 size, bool close = true, Action onClose = null)
        {
            var layer = G.OpenModal();
            if (UIKit.Portrait) size.x = Mathf.Min(size.x, 660);
            var panel = UIKit.Panel(layer, Panel.Paper, Anchor.Center, new Vector2(0, -14), size).rectTransform;
            if (!string.IsNullOrEmpty(title))
                UIKit.Ribbon(panel, title, ribbon, Anchor.Top, new Vector2(0, 46), Mathf.Min(size.x * (UIKit.Portrait ? .76f : .72f), UIKit.Portrait ? 480 : 520), 32);
            if (close)
                UIKit.Round(panel, "close", Skin.Navy, Anchor.TopRight, new Vector2(UIKit.Portrait ? 8 : 16, 16), 52, () => { G.CloseModal(); onClose?.Invoke(); });
            Tween.Pop(panel, .38f, 0, .85f);
            return panel;
        }

        /// <summary>The otter stands beside the panel's lower-left corner, reacting to the message.</summary>
        static void Otter(RectTransform panel, string pose)
        {
            if (string.IsNullOrEmpty(pose)) return;
            var o = UIKit.Portrait
                ? UIKit.Mascot(panel, pose, Anchor.BottomLeft, new Vector2(10, 8), 104).Pivot(0, 0)
                : UIKit.Mascot(panel, pose, Anchor.BottomLeft, new Vector2(-118, -6), 168).Pivot(0, 0);
            Tween.Pop(o.transform, .5f, .2f, .5f);
        }

        public static void Message(string title, string body, string label, Action action, string icon = "compass", string mascot = null)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame(title, "green", portrait ? new Vector2(636, 380) : new Vector2(700, 330), false);
            G.RebuildModal = () => Message(title, body, label, action, icon, mascot);
            Otter(p, mascot);
            UIKit.Text(p, body, Anchor.Top, new Vector2(0, -82), new Vector2(portrait ? 560 : 600, portrait ? 170 : 140), portrait ? 21 : 22, Theme.Ink, false, TextAlignmentOptions.Center);
            Action go = () => { G.CloseModal(); action?.Invoke(); };
            UIKit.Pill(p, label, icon, Skin.Gold, Anchor.Bottom, new Vector2(portrait && !string.IsNullOrEmpty(mascot) ? 34 : 0, 34), new Vector2(280, 68), go, 26);
            G.ModalEscape = go;
        }

        public static void Choice(string title, string body, string first, Action a, string second, Action b, string ribbon = "ocean", string mascot = null)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame(title, ribbon, portrait ? new Vector2(644, 410) : new Vector2(720, 340), false);
            G.RebuildModal = () => Choice(title, body, first, a, second, b, ribbon, mascot);
            if (!portrait) Otter(p, mascot);
            UIKit.Text(p, body, Anchor.Top, new Vector2(0, -84), new Vector2(portrait ? 568 : 620, portrait ? 150 : 130), portrait ? 21 : 22, Theme.Ink, false, TextAlignmentOptions.Center);
            Action firstAction = () => { G.CloseModal(); a?.Invoke(); };
            float btnW = portrait ? 264 : 270, dx = portrait ? 144 : 150;
            UIKit.Pill(p, first, null, Skin.Ivory, Anchor.Bottom, new Vector2(-dx, 34), new Vector2(btnW, 66), firstAction, 23);
            G.ModalEscape = firstAction;
            UIKit.Pill(p, second, null, Skin.Gold, Anchor.Bottom, new Vector2(dx, 34), new Vector2(btnW, 66), () => { G.CloseModal(); b?.Invoke(); }, 23);
        }

        public static void Confirm(string title, string body, Action yes, Action back = null) => Choice(title, body, "취소", back, "확인", yes, "coral", "worried");

        public static void Settings(Action afterReset = null)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame("탐험 설정", "green", portrait ? new Vector2(636, 440) : new Vector2(660, 400));
            G.RebuildModal = () => Settings(afterReset);
            var j = G.Journal;
            Row(p, "music", "배경 음악", -98, j.music, v => { j.music = v; G.SaveJournal(); G.SyncMusic(); });
            Row(p, "sound", "효과음", -178, j.sound, v => { j.sound = v; G.SaveJournal(); G.Sound("tap"); });
            Row(p, "motion", "움직임 줄이기", -258, j.still, v => { j.still = v; G.SaveJournal(); });
            float dx = portrait ? 142 : 146;
            UIKit.Pill(p, "기록 초기화", "refresh", Skin.Coral, Anchor.Bottom, new Vector2(-dx, 34), new Vector2(240, 62), () =>
                Confirm("탐험 기록을 지울까요?", "도감, 별점과 최고 기록이 모두 지워져요.\n소리와 움직임 설정은 그대로 유지돼요.", () =>
                {
                    G.Journal = new Journal { music = j.music, sound = j.sound, still = j.still };
                    G.SaveJournal();
                    (afterReset ?? (() => G.Show(new TitleScreen())))();
                }, () => Settings(afterReset)), 21);
            UIKit.Pill(p, "게임 정보", "info", Skin.Ivory, Anchor.Bottom, new Vector2(dx, 34), new Vector2(240, 62), () => About(() => Settings(afterReset)), 21);
        }

        static void Row(RectTransform p, string icon, string label, float y, bool on, Action<bool> change)
        {
            UIKit.Img(p, "i_" + icon, Anchor.TopLeft, new Vector2(54, y), new Vector2(34, 34), Theme.Green).rectTransform.pivot = new Vector2(0, .5f);
            UIKit.Text(p, label, Anchor.TopLeft, new Vector2(104, y), new Vector2(300, 50), 25, Theme.Ink).rectTransform.pivot = new Vector2(0, .5f);
            var sw = UIKit.Img(p, on ? "switch_on" : "switch_off", Anchor.TopRight, new Vector2(-54, y), new Vector2(104, 56));
            sw.rectTransform.pivot = new Vector2(1, .5f); sw.raycastTarget = true;
            var state = new[] { on };
            var b = sw.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            sw.gameObject.AddComponent<ButtonFeel>();
            var stateText = UIKit.Text(sw.transform, on ? "켜짐" : "꺼짐", Anchor.Left, new Vector2(-70, 0), new Vector2(60, 40), 17, Theme.Muted, false, TextAlignmentOptions.Right);
            stateText.rectTransform.pivot = new Vector2(1, .5f);
            b.onClick.AddListener(() =>
            {
                state[0] = !state[0];
                sw.sprite = UIKit.Sprite(state[0] ? "switch_on" : "switch_off");
                stateText.text = state[0] ? "켜짐" : "꺼짐";
                change(state[0]);
            });
        }

        public static void About() => About(null);

        public static void About(Action back)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame("게임 정보", "ocean", portrait ? new Vector2(650, 960) : new Vector2(960, 560), true, back);
            G.RebuildModal = () => About(back);
            if (back != null) G.ModalEscape = () => { G.CloseModal(); back(); };
            string body =
                "<b>기획·개발</b>  @nerueldev  ·  2026 인천과학상점 공모전 출품작\n" +
                "<size=15><color=#6E6A5E>버전 2.1.0 (Unity · 세로/가로 반응형)</color></size>\n" +
                "<b>제작 목적</b>  인천 갯벌의 생물다양성과 과학적 가치를 어린이와 시민이 관찰하며 배우는 지역 과학문화 게임\n" +
                "<b>과학 자료</b>  해양생명자원통합정보시스템(MBRIS), 국립생태원, WoRMS, 인천 지역 연구 보고서 — 생물별 출처는 도감에 표기\n" +
                "<b>그림</b>  배경·지도·생물은 생성형 AI(OpenAI 이미지 생성)로 만든 교육용 재현 그림이며, 실제 지형·건물·출현 시기와 다를 수 있습니다. 탐험가 수달 마스코트와 로고는 제작자가 생성형 AI로 디자인, UI·아이콘은 이 게임용 벡터 작업\n" +
                "<b>소리</b>  합성 배경음과 효과음  ·  <b>글꼴</b>  Jua, Pretendard (SIL Open Font License 1.1)\n" +
                "<b>AI 활용</b>  그림 생성과 코드 작성에 생성형 AI 도구를 활용했고, 과학 내용은 공개 자료와 대조했습니다.";
            if (portrait)
            {
                UIKit.Img(p, "Kit/logo", Anchor.Top, new Vector2(0, -56), new Vector2(236, 173), null, true).Pivot(.5f, 1);
                UIKit.Pill(p, "공식 유튜브", "music", Skin.Coral, Anchor.Top, new Vector2(-148, -244), new Vector2(276, 58), () => Platform.OpenUrl(SiteUrl("youtube.html")), 20).Pivot(.5f, 1);
                UIKit.Pill(p, "개발자 정보", "link", Skin.Ivory, Anchor.Top, new Vector2(148, -244), new Vector2(276, 58), () => Platform.OpenUrl(DeveloperUrl), 20).Pivot(.5f, 1);
                UIKit.Img(p, "white", Anchor.Top, new Vector2(0, -320), new Vector2(584, 2), Theme.Alpha(Theme.Muted, .3f));
                UIKit.Text(p, "인천의 자연에서 과학을 발견하다.", Anchor.Top, new Vector2(0, -338), new Vector2(584, 34), 22, Theme.Green, true, TextAlignmentOptions.Center).Pivot(.5f, 1);
                var t = UIKit.Text(p, body, Anchor.Top, new Vector2(0, -384), new Vector2(584, 530), 17, Theme.Ink).Pivot(.5f, 1);
                t.lineSpacing = 11; t.enableAutoSizing = true; t.fontSizeMin = 13; t.fontSizeMax = 17; t.alignment = TextAlignmentOptions.TopLeft;
                return;
            }
            // left column: logo + the two official links
            UIKit.Img(p, "Kit/logo", Anchor.TopLeft, new Vector2(48, -58), new Vector2(214, 157), null, true).Pivot(0, 1);
            UIKit.Pill(p, "공식 유튜브", "music", Skin.Coral, Anchor.TopLeft, new Vector2(46, -248), new Vector2(218, 60), () => Platform.OpenUrl(SiteUrl("youtube.html")), 20).Pivot(0, 1);
            UIKit.Pill(p, "개발자 정보", "link", Skin.Ivory, Anchor.TopLeft, new Vector2(46, -322), new Vector2(218, 60), () => Platform.OpenUrl(DeveloperUrl), 20).Pivot(0, 1);
            UIKit.Text(p, "@nerueldev", Anchor.TopLeft, new Vector2(46, -396), new Vector2(218, 26), 16, Theme.Muted, true, TextAlignmentOptions.Center).Pivot(0, 1);
            UIKit.Img(p, "white", Anchor.TopLeft, new Vector2(290, -62), new Vector2(2, 420), Theme.Alpha(Theme.Muted, .3f)).Pivot(0, 1);
            UIKit.Text(p, "인천의 자연에서 과학을 발견하다.", Anchor.TopLeft, new Vector2(318, -60), new Vector2(600, 34), 22, Theme.Green, true).Pivot(0, 1);
            var tl = UIKit.Text(p, body, Anchor.TopLeft, new Vector2(318, -106), new Vector2(600, 380), 16, Theme.Ink).Pivot(0, 1);
            tl.lineSpacing = 10; tl.enableAutoSizing = true; tl.fontSizeMin = 12; tl.fontSizeMax = 16; tl.alignment = TextAlignmentOptions.TopLeft;
        }

        const string DeveloperUrl = "https://github.com/nerueldev/incheon-getbeol-unity";

        /// <summary>A page next to the game (e.g. youtube.html, a redirect that can be updated without rebuilding).</summary>
        static string SiteUrl(string page)
        {
            try { return new Uri(new Uri(Application.absoluteURL), page).ToString(); }
            catch { return "https://nerueldev.github.io/incheon-getbeol-unity/" + page; }
        }

        public static void Visit(int region, Action back = null)
        {
            bool portrait = UIKit.Portrait;
            var stage = G.Catalog.stages[region]; var v = stage.place;
            var p = Frame("현장 방문 안내", "green", portrait ? new Vector2(650, 680) : new Vector2(880, 520), true, back);
            G.RebuildModal = () => Visit(region, back);
            if (back != null) G.ModalEscape = () => { G.CloseModal(); back(); };
            if (portrait)
            {
                UIKit.Img(p, "badge_" + Theme.RegionKey[region], Anchor.TopLeft, new Vector2(30, -62), new Vector2(96, 96)).Pivot(0, 1);
                UIKit.Text(p, Theme.RegionShort[region] + "  ·  " + Theme.RegionTheme[region], Anchor.TopLeft, new Vector2(144, -66), new Vector2(474, 28), 16, Theme.Green).Pivot(0, 1);
                var vt = UIKit.Text(p, v.title, Anchor.TopLeft, new Vector2(144, -96), new Vector2(474, 62), 28, Theme.Navy, true).Pivot(0, 1);
                vt.enableAutoSizing = true; vt.fontSizeMin = 20; vt.fontSizeMax = 28;
                UIKit.Chip(p, "pin", v.address, Theme.Alpha(Theme.Mud, .25f), Theme.Ink, Anchor.TopLeft, new Vector2(30, -172), 36, 16).Pivot(0, 1);
                var info = UIKit.Text(p, v.tip + "\n\n" + v.observation, Anchor.TopLeft, new Vector2(32, -224), new Vector2(586, 190), 19, Theme.Ink).Pivot(0, 1);
                info.enableAutoSizing = true; info.fontSizeMin = 15; info.fontSizeMax = 19;
                var safe = UIKit.Panel(p, Panel.Card, Anchor.Bottom, new Vector2(0, 118), new Vector2(590, 108), Theme.Hex("#EAF4EE"));
                UIKit.Img(safe.transform, "i_leaf", Anchor.Left, new Vector2(26, 0), new Vector2(28, 28), Theme.Green);
                UIKit.Text(safe.transform, "물때를 꼭 확인하고 보호구역 안내를 따라 주세요. 생물은 잡거나 옮기지 말고 눈으로만 관찰하고, 새가 놀라지 않게 거리를 두어요.",
                    Anchor.Left, new Vector2(62, 0), new Vector2(504, 92), 16, Theme.Ink).rectTransform.pivot = new Vector2(0, .5f);
                UIKit.Pill(p, "시설 안내", "link", Skin.Green, Anchor.Bottom, new Vector2(-200, 30), new Vector2(188, 60), () => Platform.OpenUrl(v.visitUrl), 19);
                UIKit.Pill(p, "지도 보기", "map", Skin.Ocean, Anchor.Bottom, new Vector2(0, 30), new Vector2(188, 60),
                    () => Platform.OpenUrl("https://map.naver.com/p/search/" + Uri.EscapeDataString(v.mapQuery)), 19);
                UIKit.Pill(p, "물때 확인", "tide", Skin.Ivory, Anchor.Bottom, new Vector2(200, 30), new Vector2(188, 60), () => Platform.OpenUrl("https://www.khoa.go.kr/swtc/"), 19);
                return;
            }
            UIKit.Img(p, "badge_" + Theme.RegionKey[region], Anchor.TopLeft, new Vector2(44, -64), new Vector2(110, 110));
            UIKit.Text(p, Theme.RegionShort[region] + "  ·  " + Theme.RegionTheme[region], Anchor.TopLeft, new Vector2(176, -70), new Vector2(640, 30), 18, Theme.Green);
            UIKit.Text(p, v.title, Anchor.TopLeft, new Vector2(176, -100), new Vector2(640, 52), 34, Theme.Navy, true);
            UIKit.Chip(p, "pin", v.address, Theme.Alpha(Theme.Mud, .25f), Theme.Ink, Anchor.TopLeft, new Vector2(176, -160), 34, 16);
            UIKit.Text(p, v.tip + "\n" + v.observation, Anchor.TopLeft, new Vector2(48, -204), new Vector2(780, 120), 20, Theme.Ink);
            var safeL = UIKit.Panel(p, Panel.Card, Anchor.Bottom, new Vector2(0, 112), new Vector2(784, 74), Theme.Hex("#EAF4EE"));
            UIKit.Img(safeL.transform, "i_leaf", Anchor.Left, new Vector2(34, 0), new Vector2(30, 30), Theme.Green);
            UIKit.Text(safeL.transform, "물때를 꼭 확인하고 보호구역 안내를 따라 주세요. 생물은 잡거나 옮기지 말고 눈으로만 관찰하고, 새가 놀라지 않게 거리를 두어요.",
                Anchor.Left, new Vector2(66, 0), new Vector2(690, 64), 16, Theme.Ink).rectTransform.pivot = new Vector2(0, .5f);
            UIKit.Pill(p, "시설 안내", "link", Skin.Green, Anchor.Bottom, new Vector2(-250, 30), new Vector2(220, 60), () => Platform.OpenUrl(v.visitUrl), 21);
            UIKit.Pill(p, "지도 보기", "map", Skin.Ocean, Anchor.Bottom, new Vector2(0, 30), new Vector2(220, 60),
                () => Platform.OpenUrl("https://map.naver.com/p/search/" + Uri.EscapeDataString(v.mapQuery)), 21);
            UIKit.Pill(p, "물때 확인", "tide", Skin.Ivory, Anchor.Bottom, new Vector2(250, 30), new Vector2(220, 60), () => Platform.OpenUrl("https://www.khoa.go.kr/swtc/"), 21);
        }

        /// <summary>Postcard album: one illustrated otter postcard per region, unlocked by finishing that region.</summary>
        public static void Postcards(Action back = null)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame("탐험가 수달의 엽서함", "ocean", portrait ? new Vector2(650, 900) : new Vector2(900, 540), true, back);
            G.RebuildModal = () => Postcards(back);
            if (back != null) G.ModalEscape = () => { G.CloseModal(); back(); };
            int have = 0;
            for (int i = 0; i < 3; i++) if (Souvenir.HasPostcard(i)) have++;
            UIKit.Text(p, "갯벌 탐험을 마칠 때마다 탐험가 수달이 탐사 엽서를 보내 줘요.  " + have + " / 3", Anchor.Top,
                new Vector2(0, -68), new Vector2(portrait ? 590 : 800, portrait ? 48 : 30), portrait ? 18 : 19, Theme.Muted, false, TextAlignmentOptions.Center);
            for (int i = 0; i < 3; i++)
            {
                int region = i; bool open = Souvenir.HasPostcard(i);
                Vector2 pos = portrait
                    ? (i < 2 ? new Vector2(i == 0 ? -152 : 152, -134) : new Vector2(0, -456))
                    : new Vector2((i - 1) * 272, -120);
                var slot = UIKit.Img(p, "white", Anchor.Top, pos, new Vector2(portrait ? 276 : 240, portrait ? 302 : 300), Color.white).Pivot(.5f, 1);
                var art = UIKit.Node(slot.transform, "Art", Anchor.Top, new Vector2(0, -10), new Vector2(portrait ? 256 : 220, 200));
                art.gameObject.AddComponent<RectMask2D>();
                UIKit.Img(art, "Art/" + Theme.RegionKey[i], Anchor.Center, new Vector2(-14, 0), new Vector2(200 * 1.7787f, 200), open ? Color.white : new Color(.45f, .5f, .52f));
                if (open)
                {
                    UIKit.Img(art, "Creatures/" + Souvenir.PostcardStar[i], Anchor.BottomRight, new Vector2(-12, 22), new Vector2(84, 84), null, true).Pivot(1, 0);
                    UIKit.Mascot(art, Souvenir.PostcardPose[i], Anchor.BottomLeft, new Vector2(10, 4), 118).Pivot(0, 0);
                }
                else
                {
                    UIKit.Img(art, "white", Anchor.Fill, default, default, new Color(.06f, .14f, .18f, .35f));
                    UIKit.Img(art, "i_lock", Anchor.Center, new Vector2(0, 6), new Vector2(54, 54), Theme.Ivory);
                }
                UIKit.Text(slot.transform, Theme.RegionShort[i] + " 엽서", Anchor.Bottom, new Vector2(0, 50), new Vector2(240, 34), 22, Theme.Navy, true, TextAlignmentOptions.Center);
                UIKit.Text(slot.transform, open ? "눌러서 보기 · 저장" : "탐험을 마치면 도착", Anchor.Bottom, new Vector2(0, 22), new Vector2(240, 26), 15, open ? Theme.Green : Theme.Muted, false, TextAlignmentOptions.Center);
                if (open)
                {
                    slot.raycastTarget = true;
                    var b = slot.gameObject.AddComponent<Button>();
                    b.onClick.AddListener(() => { G.Sound("tap", .6f); Postcard(region, () => Postcards(back)); });
                }
            }
            Otter(p, have == 3 ? "cheer" : have > 0 ? "item" : "curious");
            UIKit.Pill(p, "확인", "check", Skin.Gold, Anchor.Bottom, new Vector2(0, 30), new Vector2(240, 62), () => { G.CloseModal(); back?.Invoke(); }, 22);
        }

        /// <summary>One postcard, rendered at print size and shown in-game, with a save button.</summary>
        public static void Postcard(int region, Action back = null)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame(back != null ? "탐사 엽서" : "새 탐사 엽서", "coral", portrait ? new Vector2(650, 960) : new Vector2(860, 560), true, back);
            G.RebuildModal = () => Postcard(region, back);
            if (back != null) G.ModalEscape = () => { G.CloseModal(); back(); };
            var tex = Souvenir.Render(Souvenir.Kind.Postcard, null, region);
            if (portrait)
            {
                if (tex)
                {
                    UIKit.Img(p, "shadow", Anchor.Top, new Vector2(0, -68), new Vector2(396, 488), new Color(0, 0, 0, .25f)).Pivot(.5f, 1);
                    var raw = new GameObject("Postcard", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                    raw.transform.SetParent(p, false); raw.texture = tex;
                    UIKit.Place(raw.rectTransform, Anchor.Top, new Vector2(0, -76), new Vector2(368, 460)); raw.rectTransform.pivot = new Vector2(.5f, 1);
                    raw.rectTransform.localRotation = Quaternion.Euler(0, 0, 1.2f);
                    raw.gameObject.AddComponent<OwnedTexture>().texture = tex;
                    Tween.Pop(raw.transform, .5f, .15f, .6f);
                }
                UIKit.Text(p, Theme.RegionShort[region] + " 갯벌 탐사 기록", Anchor.Top, new Vector2(0, -562), new Vector2(580, 46), 32, Theme.Navy, true, TextAlignmentOptions.Center).Pivot(.5f, 1);
                UIKit.Text(p, Souvenir.PostcardLine[region], Anchor.Top, new Vector2(0, -612), new Vector2(580, 30), 20, Theme.Green, true, TextAlignmentOptions.Center).Pivot(.5f, 1);
                var note = UIKit.Text(p, "탐험을 마친 기념으로 탐험가 수달이 보낸 일러스트 엽서예요.\n저장해서 배경화면이나 SNS에 써 보세요.", Anchor.Top,
                    new Vector2(0, -654), new Vector2(560, 96), 18, Theme.Ink, false, TextAlignmentOptions.Center).Pivot(.5f, 1);
                note.enableAutoSizing = true; note.fontSizeMin = 14; note.fontSizeMax = 18; note.lineSpacing = 6;
                UIKit.Pill(p, "엽서 저장", "download", Skin.Green, Anchor.Bottom, new Vector2(-148, 36), new Vector2(276, 64), () => Souvenir.Export(Souvenir.Kind.Postcard, null, region), 21).Pivot(.5f, 0);
                UIKit.Pill(p, "엽서함", "camera", Skin.Ivory, Anchor.Bottom, new Vector2(148, 36), new Vector2(276, 64), () => { if (back != null) back(); else Postcards(); }, 21).Pivot(.5f, 0);
                return;
            }
            if (tex)
            {
                UIKit.Img(p, "shadow", Anchor.Left, new Vector2(46, -14), new Vector2(380, 470), new Color(0, 0, 0, .25f)).Pivot(0, .5f);
                var raw = new GameObject("Postcard", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                raw.transform.SetParent(p, false); raw.texture = tex;
                UIKit.Place(raw.rectTransform, Anchor.Left, new Vector2(52, -8), new Vector2(352, 440)); raw.rectTransform.pivot = new Vector2(0, .5f);
                raw.rectTransform.localRotation = Quaternion.Euler(0, 0, 1.5f);
                raw.gameObject.AddComponent<OwnedTexture>().texture = tex;
                Tween.Pop(raw.transform, .5f, .15f, .6f);
            }
            UIKit.Text(p, Theme.RegionShort[region] + " 갯벌 탐사 기록", Anchor.TopLeft, new Vector2(446, -84), new Vector2(380, 50), 32, Theme.Navy, true).Pivot(0, 1);
            UIKit.Text(p, Souvenir.PostcardLine[region], Anchor.TopLeft, new Vector2(448, -138), new Vector2(380, 30), 19, Theme.Green, true).Pivot(0, 1);
            var noteL = UIKit.Text(p, "탐험을 마친 기념으로\n탐험가 수달이 보낸 일러스트 엽서예요.\n저장해서 배경화면이나 SNS에 써 보세요.", Anchor.TopLeft,
                new Vector2(448, -182), new Vector2(372, 96), 18, Theme.Ink).Pivot(0, 1);
            noteL.enableAutoSizing = true; noteL.fontSizeMin = 14; noteL.fontSizeMax = 18; noteL.lineSpacing = 6;
            UIKit.Mascot(p, "photo", Anchor.BottomRight, new Vector2(-40, 118), 150).Pivot(1, 0);
            UIKit.Pill(p, "엽서 저장", "download", Skin.Green, Anchor.BottomLeft, new Vector2(448, 36), new Vector2(178, 62), () => Souvenir.Export(Souvenir.Kind.Postcard, null, region), 21).Pivot(0, 0);
            UIKit.Pill(p, "엽서함", "camera", Skin.Ivory, Anchor.BottomLeft, new Vector2(638, 36), new Vector2(178, 62), () => { if (back != null) back(); else Postcards(); }, 21).Pivot(0, 0);
        }

        public static void Rewards() => Rewards(null);
        public static void Rewards(Action back) => Rewards(back, true);

        public static void Rewards(Action back, bool otter)
        {
            bool portrait = UIKit.Portrait;
            var p = Frame("18종 도감 완성!", "coral", portrait ? new Vector2(640, 490) : new Vector2(720, 400), true, back);
            G.RebuildModal = () => Rewards(back, otter);
            if (back != null) G.ModalEscape = () => { G.CloseModal(); back(); };
            if (otter && !portrait) Otter(p, "success");
            UIKit.Img(p, "laurel", Anchor.Top, new Vector2(-120, -80), new Vector2(80, 130));
            var r = UIKit.Img(p, "laurel", Anchor.Top, new Vector2(120, -80), new Vector2(80, 130)); r.rectTransform.localScale = new Vector3(-1, 1, 1);
            UIKit.Img(p, "star_on", Anchor.Top, new Vector2(0, -70), new Vector2(130, 130));
            UIKit.Text(p, "인천의 세 갯벌 생물을 모두 기록했어요.\n완성 기념품을 이미지로 저장할 수 있어요.", Anchor.Top, new Vector2(0, -214), new Vector2(portrait ? 580 : 620, 80), 21, Theme.Ink, false, TextAlignmentOptions.Center);
            if (portrait)
            {
                UIKit.Pill(p, "휴대폰 배경화면", "download", Skin.Green, Anchor.Bottom, new Vector2(0, 114), new Vector2(480, 64), () => Souvenir.Export(Souvenir.Kind.Wallpaper, null, 0), 22);
                UIKit.Pill(p, "도감 완성 인증서", "medal", Skin.Gold, Anchor.Bottom, new Vector2(0, 34), new Vector2(480, 64), () => Souvenir.Export(Souvenir.Kind.Certificate, null, 0), 22);
            }
            else
            {
                UIKit.Pill(p, "휴대폰 배경화면", "download", Skin.Green, Anchor.Bottom, new Vector2(-150, 34), new Vector2(270, 64), () => Souvenir.Export(Souvenir.Kind.Wallpaper, null, 0), 21);
                UIKit.Pill(p, "도감 완성 인증서", "medal", Skin.Gold, Anchor.Bottom, new Vector2(150, 34), new Vector2(270, 64), () => Souvenir.Export(Souvenir.Kind.Certificate, null, 0), 21);
            }
        }
    }

    /// <summary>Destroys a runtime texture together with the UI that shows it.</summary>
    public sealed class OwnedTexture : MonoBehaviour
    {
        public Texture texture;
        void OnDestroy() { if (texture) Destroy(texture); }
    }
}
