using System;
using System.Collections.Generic;
using UnityEngine;

namespace Getbeol
{
    /// <summary>
    /// Allocation-light tween runner for UI transitions. Tweens on destroyed objects are dropped.
    /// When reduced motion is on, every tween snaps to its end value.
    /// </summary>
    public sealed class Tween : MonoBehaviour
    {
        struct Job { public UnityEngine.Object owner; public float delay, duration, age; public Action<float> step; public Func<float, float> ease; public Action done; }
        static Tween runner;
        readonly List<Job> jobs = new List<Job>(64);
        public static bool Reduced;

        public static float OutBack(float t) { const float c = 1.70158f; t -= 1; return 1 + t * t * ((c + 1) * t + c); }
        public static float OutCubic(float t) { t = 1 - t; return 1 - t * t * t; }
        public static float InOut(float t) => t < .5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
        public static float Linear(float t) => t;

        static Tween Runner
        {
            get
            {
                if (!runner) { var go = new GameObject("Tweens"); DontDestroyOnLoad(go); runner = go.AddComponent<Tween>(); }
                return runner;
            }
        }

        public static void Run(UnityEngine.Object owner, float duration, Action<float> step, Func<float, float> ease = null, float delay = 0, Action done = null)
        {
            if (Reduced) { step(1); done?.Invoke(); return; }
            step(0);
            Runner.jobs.Add(new Job { owner = owner, delay = delay, duration = Mathf.Max(.001f, duration), step = step, ease = ease ?? OutCubic, done = done });
        }

        public static void Pop(Transform t, float duration = .42f, float delay = 0, float from = .6f)
        {
            Run(t, duration, k => { float s = Mathf.LerpUnclamped(from, 1, k); t.localScale = new Vector3(s, s, 1); }, OutBack, delay);
        }

        public static void Fade(CanvasGroup g, float to, float duration = .25f, float delay = 0, Action done = null)
        {
            float from = g.alpha;
            Run(g, duration, k => g.alpha = Mathf.Lerp(from, to, k), OutCubic, delay, done);
        }

        public static void Slide(RectTransform r, Vector2 offset, float duration = .4f, float delay = 0)
        {
            var end = r.anchoredPosition;
            Run(r, duration, k => r.anchoredPosition = Vector2.LerpUnclamped(end + offset, end, k), OutCubic, delay);
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            for (int i = jobs.Count - 1; i >= 0; i--)
            {
                var j = jobs[i];
                if (!j.owner) { jobs.RemoveAt(i); continue; }
                if (j.delay > 0) { j.delay -= dt; jobs[i] = j; continue; }
                j.age += dt;
                float t = Mathf.Clamp01(j.age / j.duration);
                j.step(j.ease(t));
                if (t >= 1) { jobs.RemoveAt(i); j.done?.Invoke(); }
                else jobs[i] = j;
            }
        }
    }

    /// <summary>Continuous gentle rotation (discovery rays, title compass).</summary>
    public sealed class Spin : MonoBehaviour
    {
        public float speed = 12;
        void Update() { if (!Tween.Reduced) transform.Rotate(0, 0, -speed * Time.unscaledDeltaTime); }
    }

    /// <summary>Slow breathing scale used on primary call-to-action buttons.</summary>
    public sealed class Breathe : MonoBehaviour
    {
        public float amount = .025f, speed = 2.2f;
        float t;
        void Update()
        {
            if (Tween.Reduced) return;
            t += Time.unscaledDeltaTime;
            float s = 1 + Mathf.Sin(t * speed) * amount;
            transform.localScale = new Vector3(s, s, 1);
        }
    }

    /// <summary>One-shot sparkle burst for discoveries and rewards.</summary>
    public sealed class Burst : MonoBehaviour
    {
        public static void Play(Transform parent, Vector2 at, int count, Color color, float radius = 220)
        {
            if (Tween.Reduced) return;
            for (int i = 0; i < count; i++)
            {
                var img = UIKit.Img(parent, i % 3 == 0 ? "dot" : "sparkle", Anchor.Center, at, Vector2.one * UnityEngine.Random.Range(14f, 30f), color);
                float a = i * Mathf.PI * 2 / count + UnityEngine.Random.Range(-.2f, .2f);
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * UnityEngine.Random.Range(radius * .55f, radius);
                var r = img.rectTransform; float spin = UnityEngine.Random.Range(-180f, 180f);
                Tween.Run(r, UnityEngine.Random.Range(.7f, 1.1f), k =>
                {
                    r.anchoredPosition = at + dir * k;
                    r.localRotation = Quaternion.Euler(0, 0, spin * k);
                    var c = img.color; c.a = 1 - k * k; img.color = c;
                    float s = Mathf.Sin(k * Mathf.PI) * 1.2f + .2f; r.localScale = new Vector3(s, s, 1);
                }, Tween.OutCubic, 0, () => { if (r) Destroy(r.gameObject); });
            }
        }
    }
}
