using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Getbeol
{
    // Layout units are points on the landscape field sheet, measured from its upper left.
    public sealed class FieldUI
    {
        public static readonly Color Ink = Hex("#183D45"), Teal = Hex("#23665E"), Sea = Hex("#387F99"),
            Paper = Hex("#FFF4DB"), Milk = Hex("#FFFBED"), Gold = Hex("#F2C363"), Rust = Hex("#A84F36"), Moss = Hex("#526D5D");
        public static Color Hex(string value) { ColorUtility.TryParseHtmlString(value, out var c); return c; }
        public TMP_FontAsset body, heading;
        readonly Dictionary<string,Sprite> cache = new Dictionary<string,Sprite>();
        public FieldUI()
        {
            body = Resources.Load<TMP_FontAsset>("Type/Body");
            heading = Resources.Load<TMP_FontAsset>("Type/Heading");
        }
        public Sprite Sprite(string key)
        {
            if (!cache.TryGetValue(key,out var sprite)) cache[key] = sprite = Resources.Load<Sprite>(key);
            return sprite;
        }
        public RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
        {
            var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0,1);
            r.anchoredPosition = new Vector2(x,-y); r.sizeDelta = new Vector2(w,h); return r;
        }
        public Image Pic(Transform p,string key,float x,float y,float w,float h,Color tint,bool fit=false)
        {
            var r = Rect(p,key ?? "Paper",x,y,w,h);
            var i = r.gameObject.AddComponent<Image>(); i.raycastTarget = false;
            if (key != null) i.sprite = Sprite(key);
            i.color=tint; i.preserveAspect=fit;
            if (key=="UI/panel") i.type=Image.Type.Sliced;
            return i;
        }
        public Image Box(Transform p,float x,float y,float w,float h,Color c,bool rounded=true) =>
            Pic(p,rounded ? "UI/panel":null,x,y,w,h,c);
        public TextMeshProUGUI Text(Transform p,string s,float x,float y,float w,float h,float size,Color color,
            bool display=false,TextAlignmentOptions align=TextAlignmentOptions.MidlineLeft)
        {
            var t=Rect(p,"Text",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font=display ? heading:body; t.fontSize=size; t.color=color; t.alignment=align;
            t.text=s; t.raycastTarget=false; t.richText=false; t.margin=Vector4.zero;
            return t;
        }
        public Button Button(Transform p,string label,float x,float y,float w,float h,Action action,Color bg,Color fg,float size=21,string icon=null)
        {
            var im=Box(p,x,y,w,h,bg);
            im.name=label; im.raycastTarget=true;
            var b=im.gameObject.AddComponent<Button>(); b.targetGraphic=im;
            var colors=b.colors; colors.highlightedColor=new Color(1,.93f,.80f); colors.pressedColor=new Color(.78f,.85f,.82f); b.colors=colors;
            if(icon!=null) Pic(im.transform,"UI/"+icon,15,(h-25)/2,25,25,fg,true);
            float left=icon==null?4:43;
            Text(im.transform,label,left,0,w-left-4,h,size,fg,false,TextAlignmentOptions.Center);
            b.onClick.AddListener(()=>action()); return b;
        }
        public static void Clear(Transform parent)
        {
            foreach(Transform child in parent) { child.gameObject.SetActive(false); UnityEngine.Object.Destroy(child.gameObject); }
        }
    }
}
