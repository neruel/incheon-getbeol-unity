using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    /// <summary>A loose skein of distant shorebirds crossing the sky band; purely decorative, never hit-tested.</summary>
    public sealed class CoastalFlock : MaskableGraphic
    {
        float time;
        public void Pose(float t) { time = t; SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            float span = r.width + 260;
            for (int i = 0; i < 7; i++)
            {
                float x = r.xMin + Mathf.Repeat(time * 9 + 120 + i * 26 + (i % 3) * 9, span) - 130;
                float y = r.yMin + r.height * .42f - Mathf.Abs(i - 3) * 7 + Mathf.Sin(time * .7f + i) * 2.5f;
                float lift = 3.5f + Mathf.Sin(time * 3.1f + i * 1.7f) * 2.4f;
                float k = i % 2 == 0 ? 1f : .8f;
                int v = vh.currentVertCount; Color32 tint = new Color32(46, 64, 72, 190);
                vh.AddVert(new Vector2(x - 8 * k, y + lift), tint, Vector2.zero); vh.AddVert(new Vector2(x - 3 * k, y + 2), tint, Vector2.zero);
                vh.AddVert(new Vector2(x, y - 1.2f), tint, Vector2.zero); vh.AddVert(new Vector2(x + 3 * k, y + 2), tint, Vector2.zero);
                vh.AddVert(new Vector2(x + 8 * k, y + lift), tint, Vector2.zero); vh.AddVert(new Vector2(x, y + 1), tint, Vector2.zero);
                vh.AddTriangle(v, v + 1, v + 5); vh.AddTriangle(v + 1, v + 2, v + 5); vh.AddTriangle(v + 2, v + 3, v + 5); vh.AddTriangle(v + 3, v + 4, v + 5);
            }
        }
    }
}
