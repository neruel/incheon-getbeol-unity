using TMPro;
using UnityEngine;

namespace Getbeol
{
    /// <summary>Shared palette, fonts and text presets for every screen.</summary>
    public static class Theme
    {
        public static readonly Color Sky = Hex("#83C9E8"), Ocean = Hex("#397F9D"), Green = Hex("#438E80"),
            Mud = Hex("#C4A27F"), Ivory = Hex("#FFF3DB"), Gold = Hex("#EFC15A"), Coral = Hex("#D97558"),
            Navy = Hex("#274653"), Ink = Hex("#22343B"), Paper = Hex("#FFF8E9"), Bark = Hex("#7A5634"),
            Muted = Hex("#6E6A5E"), Line = Hex("#E2CB9E"), Locked = new Color(.15f, .24f, .27f, .62f);

        public static readonly string[] RegionShort = { "송도", "강화 남단", "영종 · 장봉" };
        public static readonly string[] RegionTheme = { "도시와 자연의 공존", "조석과 갯벌의 과학", "섬과 철새의 생명길" };
        public static readonly string[] RegionKey = { "songdo", "ganghwa", "yeongjong" };
        public static readonly Color[] RegionColor = { Hex("#397F9D"), Hex("#438E80"), Hex("#D97558") };

        static TMP_FontAsset body, display;
        static Material displayOutline, bodyShadow, displayShadow;
        public static TMP_FontAsset Body => body ? body : body = Resources.Load<TMP_FontAsset>("Type/Body");
        public static TMP_FontAsset Display => display ? display : display = Resources.Load<TMP_FontAsset>("Type/Display");
        /// <summary>Display type with a navy outline, for titles placed over paintings.</summary>
        public static Material DisplayOutline => displayOutline ? displayOutline : displayOutline = Resources.Load<Material>("Type/Display Outline");
        public static Material DisplayShadow => displayShadow ? displayShadow : displayShadow = Resources.Load<Material>("Type/Display Shadow");
        /// <summary>Body type with a soft underlay, for small text placed over paintings.</summary>
        public static Material BodyShadow => bodyShadow ? bodyShadow : bodyShadow = Resources.Load<Material>("Type/Body Shadow");

        public static Color Hex(string value) { ColorUtility.TryParseHtmlString(value, out var c); return c; }
        public static Color Alpha(Color c, float a) { c.a = a; return c; }
        public static string Clock(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
    }
}
