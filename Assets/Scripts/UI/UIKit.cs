using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Getbeol
{
    public enum Anchor { TopLeft, Top, TopRight, Left, Center, Right, BottomLeft, Bottom, BottomRight, Fill }
    public enum Skin { Gold, Green, Ocean, Ivory, Coral, Navy }
    public enum Panel { Paper, Card, Glass }

    /// <summary>
    /// Builds the game's uGUI hierarchy from the illustrated kit in Resources/Kit.
    /// Positions are anchoredPosition values in reference points (1280 x 720 canvas, y up).
    /// </summary>
    public static class UIKit
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        /// <summary>True when the viewport is taller than wide (720 x 1280 reference layout).</summary>
        public static bool Portrait;
        /// <summary>Small screens (phones in either orientation): small text is enlarged so it stays readable.</summary>
        public static bool Compact;
        public static float Readable(float size) => Compact && size < 20 ? Mathf.Min(20, size * 1.22f) : size;

        /// <summary>The game's type scale. Every text size snaps to the nearest step so screens share one hierarchy.</summary>
        public static readonly float[] TypeScale = { 12, 13, 15, 17, 20, 24, 28, 34, 40, 44, 56, 64, 76, 84 };
        public static float Snap(float size)
        {
            float best = TypeScale[0];
            foreach (var s in TypeScale) if (Mathf.Abs(s - size) < Mathf.Abs(best - size)) best = s;
            return best;
        }
        public static Action Click;   // played by every button

        public static Sprite Sprite(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (!cache.TryGetValue(key, out var s) || !s) cache[key] = s = Resources.Load<Sprite>(key.Contains("/") ? key : "Kit/" + key);
            return s;
        }

        static Vector2 Point(Anchor a)
        {
            switch (a)
            {
                case Anchor.TopLeft: return new Vector2(0, 1);
                case Anchor.Top: return new Vector2(.5f, 1);
                case Anchor.TopRight: return new Vector2(1, 1);
                case Anchor.Left: return new Vector2(0, .5f);
                case Anchor.Right: return new Vector2(1, .5f);
                case Anchor.BottomLeft: return new Vector2(0, 0);
                case Anchor.Bottom: return new Vector2(.5f, 0);
                case Anchor.BottomRight: return new Vector2(1, 0);
                default: return new Vector2(.5f, .5f);
            }
        }

        public static RectTransform Node(Transform parent, string name, Anchor a = Anchor.Fill, Vector2 pos = default, Vector2 size = default)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            Place(r, a, pos, size);
            return r;
        }

        public static void Place(RectTransform r, Anchor a, Vector2 pos, Vector2 size)
        {
            if (a == Anchor.Fill)
            {
                r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(.5f, .5f);
                r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero; return;
            }
            var p = Point(a); r.anchorMin = r.anchorMax = r.pivot = p;
            r.anchoredPosition = pos; r.sizeDelta = size;
        }

        public static Image Img(Transform parent, string key, Anchor a, Vector2 pos, Vector2 size, Color? tint = null, bool fit = false)
        {
            var r = Node(parent, key ?? "Fill", a, pos, size);
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = Sprite(key); i.color = tint ?? Color.white; i.raycastTarget = false; i.preserveAspect = fit;
            return i;
        }

        /// <summary>9-sliced kit sprite (panels, pills, ribbons) drawn at half its 2x source resolution.</summary>
        public static Image Sliced(Transform parent, string key, Anchor a, Vector2 pos, Vector2 size, Color? tint = null, float scale = 1)
        {
            var i = Img(parent, key, a, pos, size, tint);
            i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 2f / scale;
            return i;
        }

        public static Image Panel(Transform parent, Panel kind, Anchor a, Vector2 pos, Vector2 size, Color? tint = null)
        {
            string key = kind == Getbeol.Panel.Paper ? "paper" : kind == Getbeol.Panel.Card ? "card" : "glass";
            var i = Sliced(parent, key, a, pos, size, tint, kind == Getbeol.Panel.Glass ? Mathf.Min(size.y, 96) / 96f : 1);
            i.raycastTarget = true;   // panels swallow taps so the scene below is not touched
            return i;
        }

        public static TextMeshProUGUI Text(Transform parent, string text, Anchor a, Vector2 pos, Vector2 size, float fontSize,
            Color color, bool display = false, TextAlignmentOptions align = TextAlignmentOptions.Left, Material preset = null)
        {
            var t = Node(parent, "Text", a, pos, size).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = display ? Theme.Display : Theme.Body;
            if (preset) t.fontSharedMaterial = preset;
            t.fontSize = Readable(Snap(fontSize)); t.color = color; t.alignment = align; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal; t.overflowMode = TextOverflowModes.Overflow;
            t.lineSpacing = display ? 0 : 8; t.richText = true; t.text = text;
            return t;
        }

        static readonly Dictionary<Skin, (string sprite, Color text)> skins = new Dictionary<Skin, (string, Color)>
        {
            { Skin.Gold, ("btn_gold", Theme.Hex("#4A2E0C")) }, { Skin.Green, ("btn_green", Color.white) },
            { Skin.Ocean, ("btn_ocean", Color.white) }, { Skin.Ivory, ("btn_ivory", Theme.Navy) },
            { Skin.Coral, ("btn_coral", Color.white) }, { Skin.Navy, ("btn_navy", Theme.Ivory) },
        };
        public static Color TextOn(Skin s) => skins[s].text;

        /// <summary>Pill button with optional leading icon.</summary>
        public static Button Pill(Transform parent, string label, string icon, Skin skin, Anchor a, Vector2 pos, Vector2 size,
            Action onClick, float fontSize = 24, bool display = true)
        {
            var bg = Sliced(parent, skins[skin].sprite, a, pos, size, null, size.y / 112f);
            bg.name = label; bg.raycastTarget = true;
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.ColorTint;
            var colors = b.colors; colors.highlightedColor = new Color(1, .97f, .9f); colors.pressedColor = new Color(.86f, .86f, .86f);
            colors.disabledColor = new Color(.62f, .62f, .62f, .75f); b.colors = colors;
            float lift = size.y * .04f;
            var fg = skins[skin].text;
            var content = Node(bg.transform, "Content", Anchor.Fill);
            content.offsetMax = new Vector2(0, lift);
            // Midline centres the rendered glyphs, not the font's line box, so Korean labels sit optically centred
            var label3 = Text(content, label, Anchor.Fill, default, default, fontSize, fg, display, TextAlignmentOptions.Midline);
            label3.textWrappingMode = TextWrappingModes.NoWrap;
            if (!string.IsNullOrEmpty(icon))
            {
                float s = Mathf.Min(size.y * .44f, 34);
                float textWidth = Mathf.Min(label3.GetPreferredValues(label).x, size.x - 40);
                float startX = -(textWidth + s + 10) / 2 + s / 2;
                Img(content, "i_" + icon, Anchor.Center, new Vector2(startX, 0), new Vector2(s, s), fg);
                label3.rectTransform.anchoredPosition = new Vector2((s + 10) / 2, 0);
            }
            b.gameObject.AddComponent<ButtonFeel>();
            if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        /// <summary>Round icon button, optionally with a small caption under it.</summary>
        public static Button Round(Transform parent, string icon, Skin skin, Anchor a, Vector2 pos, float d, Action onClick, string caption = null)
        {
            var bg = Img(parent, skins[skin].sprite, a, pos, new Vector2(d, d));
            bg.name = caption ?? icon; bg.raycastTarget = true;
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
            var colors = b.colors; colors.pressedColor = new Color(.86f, .86f, .86f); colors.disabledColor = new Color(.6f, .6f, .6f, .7f); b.colors = colors;
            Img(bg.transform, "i_" + icon, Anchor.Center, new Vector2(0, d * .03f), new Vector2(d * .46f, d * .46f), skins[skin].text);
            if (Compact)   // invisible padding so small round buttons still get a finger-sized hit area on phones
            {
                var pad = Img(bg.transform, "white", Anchor.Center, Vector2.zero, new Vector2(d + 20, d + 20), Color.clear);
                pad.raycastTarget = true; pad.transform.SetAsFirstSibling();
            }
            if (caption != null)
            {
                // caption on a small dark pill so it stays legible over bright sky or map
                var tag = Sliced(bg.transform, "bar", Anchor.Bottom, new Vector2(0, -26), new Vector2(d, 22), new Color(.1f, .2f, .25f, .72f), 22f / 24f);
                var t = Text(tag.transform, caption, Anchor.Fill, default, default, 13, Theme.Ivory, false, TextAlignmentOptions.Midline);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.ForceMeshUpdate();
                tag.rectTransform.sizeDelta = new Vector2(Mathf.Max(d * .8f, t.preferredWidth + 18), 22);
            }
            b.gameObject.AddComponent<ButtonFeel>();
            if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        /// <summary>Folded banner ribbon with a title in display type.</summary>
        public static RectTransform Ribbon(Transform parent, string text, string color, Anchor a, Vector2 pos, float width, float fontSize = 34)
        {
            float h = width * 132f / 560f;
            h = Mathf.Clamp(h, 74, 116);
            var img = Img(parent, "ribbon_" + color, a, pos, new Vector2(width, h));
            img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 264f / h;
            var t = Text(img.transform, text, Anchor.Fill, default, default, fontSize, Color.white, true, TextAlignmentOptions.Midline, Theme.DisplayShadow);
            t.rectTransform.offsetMin = new Vector2(width * .14f, h * .26f); t.rectTransform.offsetMax = new Vector2(-width * .14f, -h * .06f);
            t.textWrappingMode = TextWrappingModes.NoWrap; t.enableAutoSizing = true; t.fontSizeMax = fontSize; t.fontSizeMin = 18;
            return img.rectTransform;
        }

        public static Image Bar(Transform parent, Anchor a, Vector2 pos, Vector2 size, float value, Color fill, Color? back = null)
        {
            var bg = Sliced(parent, "bar", a, pos, size, back ?? new Color(0, 0, 0, .18f), size.y / 24f);
            var f = Sliced(bg.transform, "bar", Anchor.Left, Vector2.zero, new Vector2(Mathf.Max(size.y, size.x * Mathf.Clamp01(value)), size.y), fill, size.y / 24f);
            f.enabled = value > 0;
            return f;
        }

        /// <summary>Small rounded chip: icon + text, sized to fit.</summary>
        public static RectTransform Chip(Transform parent, string icon, string text, Color bg, Color fg, Anchor a, Vector2 pos, float height = 34, float fontSize = 17)
        {
            var back = Sliced(parent, "bar", a, pos, new Vector2(100, height), bg, height / 24f);
            var t = Text(back.transform, text, Anchor.Left, new Vector2(icon == null ? 14 : height * .5f + 18, 0), new Vector2(400, height), fontSize, fg);
            t.textWrappingMode = TextWrappingModes.NoWrap; t.alignment = TextAlignmentOptions.MidlineLeft;
            t.ForceMeshUpdate();
            float w = t.preferredWidth + (icon == null ? 28 : height * .5f + 32);
            t.rectTransform.sizeDelta = new Vector2(t.preferredWidth + 4, height);
            t.rectTransform.pivot = new Vector2(0, .5f);
            back.rectTransform.sizeDelta = new Vector2(w, height);
            if (icon != null) Img(back.transform, "i_" + icon, Anchor.Left, new Vector2(12 + height * .25f, 0), new Vector2(height * .56f, height * .56f), fg).rectTransform.pivot = new Vector2(.5f, .5f);
            return back.rectTransform;
        }

        /// <summary>Otter mascot pose (Resources/Mascot) at a given height, keeping the sprite's aspect ratio.</summary>
        public static Image Mascot(Transform parent, string pose, Anchor a, Vector2 pos, float height)
        {
            var sp = Sprite("Mascot/" + pose);
            float w = sp ? height * sp.rect.width / sp.rect.height : height;
            var img = Img(parent, "Mascot/" + pose, a, pos, new Vector2(w, height), null, true);
            img.name = "Otter " + pose;
            return img;
        }

        public static Image Shade(Transform parent, float alpha = .62f)
        {
            var i = Img(parent, "white", Anchor.Fill, default, default, new Color(.05f, .12f, .15f, alpha));
            i.raycastTarget = true;
            return i;
        }

        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var c = parent.GetChild(i).gameObject; c.SetActive(false); UnityEngine.Object.Destroy(c);
            }
        }
    }

    public static class UIExtensions
    {
        /// <summary>Changes the pivot (keeps anchoredPosition), e.g. to pin a corner at the given offset.</summary>
        public static T Pivot<T>(this T c, Vector2 pivot) where T : Component { ((RectTransform)c.transform).pivot = pivot; return c; }
        public static T Pivot<T>(this T c, float x, float y) where T : Component => c.Pivot(new Vector2(x, y));
    }

    /// <summary>Tactile press/hover response shared by every button.</summary>
    public sealed class ButtonFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        float target = 1, current = 1;
        Selectable selectable;
        void Awake() { selectable = GetComponent<Selectable>(); }
        public void OnPointerDown(PointerEventData e) { if (selectable && selectable.interactable) target = .94f; }
        public void OnPointerUp(PointerEventData e) { target = 1; }
        public void OnPointerEnter(PointerEventData e) { if (selectable && selectable.interactable && e.pointerId < 0) target = 1.04f; }
        public void OnPointerExit(PointerEventData e) { target = 1; }
        public void OnPointerClick(PointerEventData e) { if (selectable && selectable.interactable) UIKit.Click?.Invoke(); }
        void Update()
        {
            if (Mathf.Approximately(current, target)) return;
            current = Mathf.MoveTowards(current, target, Time.unscaledDeltaTime * 2.2f);
            transform.localScale = new Vector3(current, current, 1);
        }
    }
}
