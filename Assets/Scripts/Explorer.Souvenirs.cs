using System.IO;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using static Getbeol.FieldUI;

namespace Getbeol
{
    public partial class Explorer
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void SaveFieldPrint(byte[] data,int length,string filename);
        #endif
        void Export(string kind,Species entry)
        {
            int width=1080,height=kind=="wallpaper"?1920:kind=="card"?1350:1080;
            var rig=new GameObject("Print studio");
            var camera=rig.AddComponent<Camera>();camera.enabled=false;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Paper;camera.cullingMask=1<<30;
            camera.orthographic=true;camera.orthographicSize=height/2f;camera.transform.position=new Vector3(0,0,-10);
            var rt=RenderTexture.GetTemporary(width,height,24);camera.targetTexture=rt;
            var canvas=new GameObject("Print",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            var root=(RectTransform)canvas.transform;root.sizeDelta=new Vector2(width,height);
            var previous=RenderTexture.active;
            Texture2D image=null;
            try
            {
                ui.Box(root,0,0,width,height,Paper,false);
                bool item=entry!=null, complete=kind=="certificate"||kind=="wallpaper";
                int coast=item?System.Array.FindIndex(catalog.stages,s=>s.id==entry.stage):region;
                ui.Pic(root,"Art/"+catalog.stages[coast].id,0,0,width,height*.50f,Color.white);
                ui.Pic(root,"UI/wash",0,0,width,height*.50f,Color.white);
                ui.Text(root,"INCHEON   /   COASTAL FIELD JOURNAL",54,46,980,72,33,Milk);
                ui.Text(root,item?entry.name:complete?"인천 갯벌 탐험가":Short[region]+" 탐험 배지",48,138,987,143,78,Milk,true);
                float cy=height*.38f;
                ui.Box(root,57,cy,966,height-cy-95,Milk);
                ui.Pic(root,item?"Creatures/"+entry.id:"Art/mascot",135,cy+24,810,height*.29f,Color.white,true);
                float y=cy+height*.30f+35;
                ui.Text(root,item?entry.sci:complete?"도감 완성   ·   18 / 18":"지역 관찰 완료   ·   6 / 6",94,y,887,72,40,Teal,true);
                ui.Text(root,item?entry.feature:complete?"송도 · 강화 남단 · 영종과 장봉의 생물을 기록했습니다.":Theme[region],94,y+83,887,126,36,Ink);
                ui.Text(root,"인천 갯벌 탐험 2.0   /   2026",64,height-80,947,50,27,Moss);
                foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=30;
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                image=new Texture2D(width,height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();byte[] bytes=image.EncodeToPNG();
                string file="getbeol-"+kind+"-"+(item?entry.id:complete?"18":Stage.id)+".png";
                #if UNITY_WEBGL && !UNITY_EDITOR
                SaveFieldPrint(bytes,bytes.Length,file);
                #else
                File.WriteAllBytes(Path.Combine(Application.persistentDataPath,file),bytes);
                #endif
            }
            finally {RenderTexture.active=previous;camera.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(canvas.gameObject);Destroy(rig);if(image)Destroy(image);}
        }
    }
}
