using UnityEngine;
using UnityEngine.UI;
namespace Getbeol
{
    public sealed class TideWater : MaskableGraphic
    {
        float level,time;
        public void Draw(float amount,float t) {level=amount;time=t;SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect; const int steps=64;
            for(int i=0;i<=steps;i++)
            {
                float u=i/(float)steps;
                float edge=(.05f+.79f*level)+.035f*Mathf.Sin(u*13+level*4)+.005f*Mathf.Sin(u*61+time*1.5f);
                float x=r.xMin+r.width*u,y=r.yMax-r.height*edge;
                vh.AddVert(new Vector3(x,r.yMax),new Color32(62,137,160,65),Vector2.zero);
                vh.AddVert(new Vector3(x,y+3),new Color32(66,143,160,177),Vector2.zero);
                vh.AddVert(new Vector3(x,y),new Color32(227,240,221,217),Vector2.zero);
                if(i>0) for(int j=0;j<2;j++){int k=(i-1)*3+j;vh.AddTriangle(k,k+3,k+1);vh.AddTriangle(k+1,k+3,k+4);}
            }
        }
    }
}
