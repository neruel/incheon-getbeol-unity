using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>Digital goods: specimen cards, region badges, a phone wallpaper and the completion certificate (PNG).</summary>
    public static class Souvenir
    {
        public enum Kind { Card, Badge, Wallpaper, Certificate }
        const int Layer = 30;
        static GameRoot G => GameRoot.I;

        public static void Export(Kind kind, Species entry, int region)
        {
            int w = 1080, h = kind == Kind.Wallpaper ? 1920 : kind == Kind.Card ? 1350 : 1080;
            var rig = new GameObject("Print studio");
            var cam = rig.AddComponent<Camera>(); cam.enabled = false;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Theme.Paper; cam.cullingMask = 1 << Layer;
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.transform.position = new Vector3(0, 0, -10);
            var rt = RenderTexture.GetTemporary(w, h, 24);
            cam.targetTexture = rt;
            var canvas = new GameObject("Print", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var root = (RectTransform)canvas.transform; root.sizeDelta = new Vector2(w, h); root.position = Vector3.zero;
            var previous = RenderTexture.active; Texture2D image = null;
            try
            {
                string file;
                switch (kind)
                {
                    case Kind.Card: Card(root, entry, w, h); file = "getbeol-card-" + entry.id + ".png"; break;
                    case Kind.Badge: Badge(root, region, w, h); file = "getbeol-badge-" + Theme.RegionKey[region] + ".png"; break;
                    case Kind.Wallpaper: Wallpaper(root, w, h); file = "getbeol-wallpaper-18.png"; break;
                    default: Certificate(root, w, h); file = "getbeol-certificate-18.png"; break;
                }
                foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
                Canvas.ForceUpdateCanvases();
                foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(true)) tmp.ForceMeshUpdate();
                cam.Render(); RenderTexture.active = rt;
                image = new Texture2D(w, h, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, w, h), 0, 0); image.Apply();
                Platform.SavePng(image.EncodeToPNG(), file);
                G.Sound("clear", .6f);
            }
            catch (Exception e) { Debug.LogException(e); }
            finally
            {
                RenderTexture.active = previous; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
                UnityEngine.Object.Destroy(canvas.gameObject); UnityEngine.Object.Destroy(rig);
                if (image) UnityEngine.Object.Destroy(image);
            }
        }

        static void Art(RectTransform root, string stage, float w, float height)
        {
            // envelope: keep the painting's aspect and crop what falls outside the print
            float width = Mathf.Max(w, height * 1.7787f);
            var mask = UIKit.Node(root, "Art mask", Anchor.Top, Vector2.zero, new Vector2(w, height));
            mask.gameObject.AddComponent<RectMask2D>();
            UIKit.Img(mask, "Art/" + stage, Anchor.Top, Vector2.zero, new Vector2(width, width / 1.7787f));
        }

        static void Footer(RectTransform root, float h)
        {
            UIKit.Img(root, "Kit/logo", Anchor.Bottom, new Vector2(0, 52), new Vector2(204, 150), null, true);
            UIKit.Text(root, "인천의 자연에서 과학을 발견하다  ·  2026", Anchor.Bottom, new Vector2(0, 16), new Vector2(900, 30), 22, Theme.Muted, false, TextAlignmentOptions.Center);
        }

        static void Card(RectTransform root, Species c, int w, int h)
        {
            UIKit.Img(root, "white", Anchor.Fill, default, default, Theme.Paper);
            int region = G.RegionIndex(c.stage);
            Art(root, c.stage, w, 560);
            UIKit.Img(root, "fade_top", Anchor.Top, new Vector2(0, -360), new Vector2(w, 200), Theme.Paper).rectTransform.localScale = new Vector3(1, -1, 1);
            UIKit.Ribbon(root, Theme.RegionShort[region] + " 갯벌", region == 0 ? "ocean" : region == 1 ? "green" : "coral", Anchor.Top, new Vector2(0, -30), 520, 40);
            UIKit.Img(root, "disc", Anchor.Top, new Vector2(0, -250), new Vector2(480, 480), Theme.Hex("#FFFBF1"));
            UIKit.Img(root, "ring", Anchor.Top, new Vector2(0, -242), new Vector2(496, 496), Theme.Gold);
            UIKit.Img(root, "Creatures/" + c.id, Anchor.Top, new Vector2(0, -290), new Vector2(420, 400), null, true);
            UIKit.Text(root, c.name, Anchor.Top, new Vector2(0, -760), new Vector2(980, 100), 84, Theme.Navy, true, TextAlignmentOptions.Center);
            var sci = UIKit.Text(root, c.sci + "  ·  " + c.category, Anchor.Top, new Vector2(0, -862), new Vector2(980, 44), 32, Theme.Muted, false, TextAlignmentOptions.Center);
            sci.fontStyle = FontStyles.Italic;
            var box = UIKit.Sliced(root, "card", Anchor.Top, new Vector2(0, -930), new Vector2(940, 210), Theme.Hex("#FFF2D2"), 2.2f);
            UIKit.Text(box.transform, "관찰 포인트", Anchor.TopLeft, new Vector2(40, -26), new Vector2(400, 40), 28, Theme.Coral);
            var f = UIKit.Text(box.transform, c.feature, Anchor.TopLeft, new Vector2(40, -70), new Vector2(860, 120), 34, Theme.Ink);
            f.enableAutoSizing = true; f.fontSizeMin = 22; f.fontSizeMax = 34;
            Footer(root, h);
        }

        static void Badge(RectTransform root, int region, int w, int h)
        {
            Art(root, Theme.RegionKey[region], w, h);
            UIKit.Img(root, "white", Anchor.Fill, default, default, new Color(.06f, .14f, .18f, .45f));
            UIKit.Img(root, "rays", Anchor.Center, new Vector2(0, 60), new Vector2(900, 900), Theme.Alpha(Theme.Gold, .45f));
            UIKit.Img(root, "badge_" + Theme.RegionKey[region], Anchor.Center, new Vector2(0, 70), new Vector2(520, 520));
            UIKit.Ribbon(root, Theme.RegionShort[region] + " 탐험 배지", "coral", Anchor.Center, new Vector2(0, -260), 720, 52);
            UIKit.Text(root, Theme.RegionTheme[region], Anchor.Center, new Vector2(0, -360), new Vector2(900, 60), 38, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
            var best = G.Journal.Best(G.Catalog.stages[region].id);
            for (int i = 0; i < 3; i++)
                UIKit.Img(root, best != null && i < best.stars ? "star_on" : "star_off", Anchor.Top, new Vector2((i - 1) * 120, -40), new Vector2(110, 110));
            UIKit.Text(root, "인천 갯벌 탐험 2.0", Anchor.Bottom, new Vector2(0, 40), new Vector2(900, 50), 34, Theme.Ivory, true, TextAlignmentOptions.Center, Theme.DisplayOutline);
        }

        static void Wallpaper(RectTransform root, int w, int h)
        {
            UIKit.Img(root, "white", Anchor.Fill, default, default, Theme.Hex("#F6E9CC"));
            Art(root, "yeongjong", w, 760);
            UIKit.Img(root, "fade_top", Anchor.Top, new Vector2(0, -560), new Vector2(w, 220), Theme.Hex("#F6E9CC")).rectTransform.localScale = new Vector3(1, -1, 1);
            UIKit.Img(root, "Kit/logo", Anchor.Top, new Vector2(0, -110), new Vector2(560, 411), null, true);
            for (int i = 0; i < 18; i++)
            {
                var c = G.Catalog.creatures[i];
                var cell = UIKit.Img(root, "slot", Anchor.Top, new Vector2(-330 + i % 3 * 330, -760 - i / 3 * 168), new Vector2(160, 160));
                UIKit.Img(cell.transform, "Creatures/" + c.id, Anchor.Center, new Vector2(0, 4), new Vector2(118, 118), null, true);
            }
            UIKit.Text(root, "18 / 18  ·  인천 갯벌 탐험가", Anchor.Bottom, new Vector2(0, 70), new Vector2(980, 60), 44, Theme.Navy, true, TextAlignmentOptions.Center);
        }

        static void Certificate(RectTransform root, int w, int h)
        {
            UIKit.Img(root, "white", Anchor.Fill, default, default, Theme.Hex("#2E4F5B"));
            UIKit.Sliced(root, "paper", Anchor.Center, Vector2.zero, new Vector2(1000, 1000), null, 2f);
            UIKit.Img(root, "laurel", Anchor.Top, new Vector2(-300, -80), new Vector2(150, 250));
            UIKit.Img(root, "laurel", Anchor.Top, new Vector2(300, -80), new Vector2(150, 250)).rectTransform.localScale = new Vector3(-1, 1, 1);
            UIKit.Img(root, "star_on", Anchor.Top, new Vector2(0, -100), new Vector2(200, 200));
            UIKit.Text(root, "도감 완성 인증서", Anchor.Top, new Vector2(0, -330), new Vector2(900, 100), 76, Theme.Navy, true, TextAlignmentOptions.Center);
            UIKit.Text(root, "인천의 송도 · 강화 남단 · 영종과 장봉 갯벌에서\n18종의 생물을 모두 관찰하고 기록했습니다.", Anchor.Top, new Vector2(0, -450), new Vector2(880, 130), 36,
                Theme.Ink, false, TextAlignmentOptions.Center);
            for (int i = 0; i < 3; i++)
                UIKit.Img(root, "badge_" + Theme.RegionKey[i], Anchor.Top, new Vector2((i - 1) * 230, -620), new Vector2(190, 190));
            UIKit.Text(root, "인천 갯벌 탐험가  ·  " + DateTime.Now.ToString("yyyy. MM. dd."), Anchor.Top, new Vector2(0, -840), new Vector2(880, 50), 32, Theme.Green, true, TextAlignmentOptions.Center);
            UIKit.Text(root, "인천 갯벌 탐험 2.0  ·  게임 속 기념 인증서", Anchor.Bottom, new Vector2(0, 70), new Vector2(880, 40), 24, Theme.Muted, false, TextAlignmentOptions.Center);
        }
    }
}
