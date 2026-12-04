using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>
    /// Layered 2.5D tidal-flat scene: far sky band → drifting clouds and birds → near mudflat
    /// (with water shimmer) → creature layer → foreground reeds. The near layer and creature layer
    /// share one transform, so hit-testing always matches what the player sees; only the far band,
    /// clouds and foreground get bounded parallax offsets.
    /// </summary>
    public sealed class CoastScene : MonoBehaviour
    {
        public const float W = 1280, H = 720;
        public RectTransform World { get; private set; }
        public RectTransform Creatures { get; private set; }
        RectTransform viewport, far, foreLeft, foreRight;
        RectTransform[] clouds;
        CoastalFlock flock;
        Material light;
        float time, baseScale = 1;
        bool flockPosed;
        Vector2 fittedSize;

        // browser resize / phone rotation: keep the painting covering the view
        void LateUpdate()
        {
            if (!viewport) return;
            var size = viewport.rect.size;
            if (size != fittedSize && size.x > 1 && size.y > 1) { fittedSize = size; SetView(Zoom, Pan); }
        }
        public float Zoom { get; private set; } = 1;
        public Vector2 Pan { get; private set; }
        public float WorldScale => baseScale * Zoom;
        public bool CanPan => WorldScale * W > ViewSize.x + 1f || WorldScale * H > ViewSize.y + 1f;
        static readonly float[] FarFraction = { .375f, .345f, .365f };   // far band height as a fraction of the painting

        public static CoastScene Create(RectTransform parent, int region, bool foreground = true)
        {
            var host = UIKit.Node(parent, "Coast scene");
            host.gameObject.AddComponent<RectMask2D>();
            var scene = host.gameObject.AddComponent<CoastScene>();
            scene.Build(host, region, foreground);
            return scene;
        }

        void Build(RectTransform host, int region, bool foreground)
        {
            viewport = host;
            string key = Theme.RegionKey[region];
            World = UIKit.Node(host, "World", Anchor.Center, Vector2.zero, new Vector2(W, H));
            float farH = H * FarFraction[region];
            far = UIKit.Img(World, "Scene/" + key + "_far", Anchor.Top, new Vector2(0, 14), new Vector2(W * 1.08f, farH * 1.08f + 14)).rectTransform;
            far.pivot = new Vector2(.5f, 1);
            var sky = UIKit.Node(World, "Sky life", Anchor.Top, Vector2.zero, new Vector2(W, farH));
            clouds = new RectTransform[3];
            for (int i = 0; i < 3; i++)
            {
                var c = UIKit.Img(sky, "cloud", Anchor.TopLeft, new Vector2(i * 470 + 60, -18 - i % 2 * 34), new Vector2(260 - i * 30, 105 - i * 12), new Color(1, 1, 1, .42f));
                clouds[i] = c.rectTransform;
            }
            flock = UIKit.Node(sky, "Distant birds", Anchor.Fill).gameObject.AddComponent<CoastalFlock>();
            flock.raycastTarget = false; flock.color = Color.white;
            var near = UIKit.Img(World, "Scene/" + key + "_near", Anchor.Fill, default, default);
            light = new Material(Resources.Load<Shader>("CoastalLight"));
            near.material = light;
            Creatures = UIKit.Node(World, "Creatures", Anchor.Fill);
            if (foreground)
            {
                foreLeft = UIKit.Img(World, "Art/reeds", Anchor.BottomLeft, new Vector2(-34, -10), new Vector2(250, 125), null, true).rectTransform;
                foreRight = UIKit.Img(World, "Art/reeds", Anchor.BottomRight, new Vector2(34, -14), new Vector2(230, 115), null, true).rectTransform;
                foreRight.localScale = new Vector3(-1, 1, 1);
                foreLeft.pivot = new Vector2(.25f, 0); foreRight.pivot = new Vector2(.25f, 0);
            }
            SetView(1, Vector2.zero);
        }

        void OnDestroy() { if (light) Destroy(light); }

        Vector2 ViewSize => viewport.rect.size;

        /// <summary>Sets zoom (≥1) and pan (world centre offset in viewport points), clamped so the painting always covers the view.</summary>
        public void SetView(float zoom, Vector2 pan)
        {
            var v = ViewSize;
            baseScale = Mathf.Max(v.x / W, v.y / H, .01f);
            Zoom = Mathf.Clamp(zoom, 1, 4);
            float s = WorldScale;
            float mx = Mathf.Max(0, (W * s - v.x) / 2), my = Mathf.Max(0, (H * s - v.y) / 2);
            Pan = new Vector2(Mathf.Clamp(pan.x, -mx, mx), Mathf.Clamp(pan.y, -my, my));
            World.localScale = new Vector3(s, s, 1);
            World.anchoredPosition = Pan;
            Layout();
        }

        /// <summary>Zooms around a viewport point (centre-origin viewport coordinates).</summary>
        public void ZoomAt(float zoom, Vector2 point)
        {
            float before = WorldScale;
            float target = Mathf.Clamp(zoom, 1, 4) * baseScale;
            SetView(zoom, point - (point - Pan) * (target / before));
        }

        public Vector2 ViewportPoint(Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screen, null, out var p);
            return p;
        }

        public Vector2 WorldPoint(Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(World, screen, null, out var p);
            return p;
        }

        public bool Contains(Vector2 screen) => RectTransformUtility.RectangleContainsScreenPoint(viewport, screen, null);

        /// <summary>Converts painting percentages (0–100, from the top-left) to world-local points.</summary>
        public static Vector2 FromPercent(float x, float y) => new Vector2(x * W / 100 - W / 2, H / 2 - y * H / 100);

        /// <summary>Centres the view on a world point at the current zoom.</summary>
        public void Focus(Vector2 worldPoint) => SetView(Zoom, -worldPoint * WorldScale);

        void Layout()
        {
            float s = WorldScale;
            var p = Pan / s;   // pan in world units
            // Far band lags behind the flats, foreground runs slightly ahead. Bounded so seams never show.
            far.anchoredPosition = new Vector2(Mathf.Clamp(-p.x * .18f, -40, 40), Mathf.Clamp(-p.y * .06f, -8, 8) + 14);
            if (foreLeft)
            {
                var f = new Vector2(Mathf.Clamp(p.x * .10f, -28, 28), Mathf.Clamp(p.y * .05f, -10, 10));
                foreLeft.anchoredPosition = new Vector2(-34, -10) + f;
                foreRight.anchoredPosition = new Vector2(34, -14) + f;
            }
        }

        public void Tick(float dt, bool still)
        {
            if (!still) time += dt;
            light.SetFloat("_Breeze", still ? 0 : 1);
            light.SetFloat("_Parallax", Pan.x / Mathf.Max(1, W * WorldScale));
            for (int i = 0; i < clouds.Length; i++)
            {
                var c = clouds[i];
                float x = Mathf.Repeat(i * 470 + 60 + time * (5 + i * 2.2f), W + 300) - 280;
                c.anchoredPosition = new Vector2(x, c.anchoredPosition.y);
            }
            if (!still || !flockPosed) { flock.Pose(time); flockPosed = true; }
            if (foreLeft && !still)
            {
                foreLeft.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(time * .9f) * 1.2f);
                foreRight.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(time * .8f + 1) * 1.2f);
            }
        }

        /// <summary>Slow cinematic drift for non-interactive scenes (title, result).</summary>
        public void Drift(float dt, bool still, float amount = 1)
        {
            Tick(dt, still);
            if (still) return;
            float z = 1.06f;
            SetView(z, new Vector2(Mathf.Sin(time * .05f) * 30 * amount, Mathf.Sin(time * .037f) * 8 * amount));
        }
    }
}
