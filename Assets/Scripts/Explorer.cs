using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static Getbeol.FieldUI;

namespace Getbeol
{
    public partial class Explorer : MonoBehaviour
    {
        const float W=1280, H=720;
        FieldUI ui;
        RectTransform sheet, page, overlay;
        Catalog catalog;
        Dictionary<string,Species> species;
        Journal journal;
        int region, selected, used, rating;
        float elapsed, hintUntil;
        bool timedOut, reveal, focused=true, audioUnlocked;
        string screen;
        HashSet<string> found = new HashSet<string>();
        Coast Stage => catalog.stages[region];
        static readonly string[] Short = {"송도","강화 남단","영종 · 장봉"};
        static readonly string[] Theme = {"도시와 자연의 공존","조석과 갯벌의 과학","섬과 철새의 생명길"};
        AudioSource music, effects;
        Rect lastSafe;
        Vector2Int resolution;
        void Awake()
        {
            Application.targetFrameRate=60;
            ui=new FieldUI();
            catalog=JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("Data/catalog").text);
            species=catalog.creatures.ToDictionary(c=>c.id);
            journal=Journal.Read();
            var canvas=new GameObject("Expedition Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            sheet=ui.Rect(canvas.transform,"Safe landscape",0,0,W,H);
            sheet.anchorMin=sheet.anchorMax=sheet.pivot=new Vector2(.5f,.5f);
            page=ui.Rect(sheet,"Page",0,0,W,H);
            var eventSystem=new GameObject("Input",typeof(EventSystem),typeof(StandaloneInputModule));
            music=gameObject.AddComponent<AudioSource>(); music.loop=true; music.volume=.23f; music.clip=Resources.Load<AudioClip>("Audio/bgm");
            effects=gameObject.AddComponent<AudioSource>(); effects.volume=.32f;
            Fit(); Title();
        }
        void Fit()
        {
            lastSafe=Screen.safeArea; resolution=new Vector2Int(Screen.width,Screen.height);
            float scale=Mathf.Min(lastSafe.width/W,lastSafe.height/H);
            sheet.localScale=new Vector3(scale,scale,1);
            sheet.anchoredPosition=lastSafe.center-new Vector2(Screen.width,Screen.height)*.5f;
        }
        void Update()
        {
            if(lastSafe!=Screen.safeArea || resolution.x!=Screen.width || resolution.y!=Screen.height) Fit();
            if (!audioUnlocked && (Input.GetMouseButtonDown(0)||Input.touchCount>0||Input.anyKeyDown)) {audioUnlocked=true; SyncMusic();}
            if(screen=="explore" && !overlay && focused) TickField();
            if(screen=="tide") TickTide();
            if(screen=="title" && titleCompass && !journal.still)
                titleCompass.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.unscaledTime*.65f)*3);
        }
        void OnApplicationFocus(bool value) { focused=value; }
        void SyncMusic() { if(journal.music && audioUnlocked) {if(!music.isPlaying) music.Play();} else music.Stop(); }
        void Sound(string name) { if(journal.sound) effects.PlayOneShot(Resources.Load<AudioClip>("Audio/"+name)); }
        void Page(string id)
        {
            Close(); FieldUI.Clear(page); screen=id; titleCompass=null;
        }
        void Close() { if(overlay) {overlay.gameObject.SetActive(false); Destroy(overlay.gameObject); overlay=null;} }
        RectTransform Modal(float w,float h)
        {
            Close();
            var shade=ui.Box(sheet,0,0,W,H,new Color(.035f,.12f,.15f,.72f),false);
            shade.raycastTarget=true; overlay=shade.rectTransform;
            var paper=ui.Box(overlay,(W-w)/2,(H-h)/2,w,h,Paper);
            return paper.rectTransform;
        }
        void Banner(Transform p,string eyebrow,string title)
        {
            ui.Text(p,eyebrow,32,18,740,22,15,Gold);
            ui.Text(p,title,30,40,780,52,36,Milk,true);
        }
        RectTransform titleCompass;
        void Title()
        {
            Page("title");
            ui.Pic(page,"Art/songdo",0,0,W,H,Color.white);
            ui.Pic(page,"UI/wash",0,0,1050,H,Color.white);
            titleCompass=ui.Pic(page,"UI/compass",64,92,67,67,Gold,true).rectTransform;
            ui.Text(page,"INCHEON  /  FIELD EXPLORER",150,102,520,44,20,Paper);
            ui.Text(page,"인천 갯벌",60,176,660,111,91,Milk,true);
            ui.Text(page,"탐험",59,280,370,131,117,Paper,true);
            ui.Text(page,"2.0",312,311,160,79,53,Gold,true);
            ui.Box(page,66,423,75,3,Gold,false);
            ui.Text(page,"인천의 자연에서 과학을 발견하다.",65,445,660,53,28,Milk);
            ui.Button(page,"탐험 시작",65,532,255,68,Map,Gold,Ink,27,"compass");
            ui.Button(page,"생태 도감",335,532,175,68,()=>Book(Title),Paper,Ink,22,"book");
            ui.Button(page,"설정",525,532,98,68,()=>Settings(),Ink,Milk,20);
            ui.Pic(page,"Art/mascot",860,424,336,237,Color.white,true);
            ui.Box(page,0,657,W,63,Ink,false);
            ui.Text(page,"기획·개발  @nerueldev     /     인천대학교 창의인재개발학과     ·     2026 개인 프로젝트",55,665,950,44,17,Paper);
            ui.Button(page,"게임 정보",1100,667,137,42,About,Teal,Milk,17);
        }
        string Clock(float t) { int sec=Mathf.Max(0,Mathf.FloorToInt(t)); return (sec/60).ToString("00")+":"+(sec%60).ToString("00"); }
        int Count(Coast coast)=>coast.creatures.Count(c=>journal.found.Contains(c.id));
        void Map()
        {
            Page("map");
            ui.Pic(page,"Art/map",0,0,W,H,Color.white);
            ui.Box(page,0,0,W,105,Ink,false); Banner(page,"INCHEON  /  COASTAL ATLAS","탐험 지도");
            ui.Button(page,"생태 도감",901,26,174,52,()=>Book(Map),Paper,Ink,19,"book");
            ui.Button(page,"타이틀",1090,26,145,52,Title,Teal,Milk);
            Vector2[] pins={new Vector2(905,502),new Vector2(330,166),new Vector2(250,374)};
            for(int i=0;i<3;i++)
            {
                int n=i; var pos=pins[i]; var s=catalog.stages[i]; var best=journal.Best(s.id);
                var tab=ui.Box(page,pos.x,pos.y,264,103,Paper);
                ui.Pic(tab.transform,"UI/pin",15,17,36,43,Rust,true);
                ui.Text(tab.transform,Short[i],64,6,190,42,29,Ink,true);
                ui.Text(tab.transform,"도감 "+Count(s)+" / 6"+(best==null?"   ·   탐험 가능":"   ·   ★"+best.stars+"  "+Clock(best.seconds)),17,55,240,36,17,Teal);
                tab.raycastTarget=true; tab.gameObject.AddComponent<Button>().onClick.AddListener(()=>StartRun(n));
            }
            ui.Box(page,0,642,W,78,Ink,false);
            ui.Text(page,"교육용 탐험 지도   /   지역을 눌러 탐험을 시작하세요.",40,655,744,48,22,Milk);
            ui.Button(page,"밀물과 썰물",962,655,272,49,Tide,Gold,Ink,21,"wave");
        }
    }
}
