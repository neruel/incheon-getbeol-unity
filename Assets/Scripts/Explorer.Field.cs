using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Getbeol.FieldUI;

namespace Getbeol
{
    public partial class Explorer
    {
        const float FieldHeight=525;
        RectTransform field,world,reeds,hud,ring;
        RectTransform[] targets=new RectTransform[6];
        Image[] spots=new Image[6];
        Vector2 pan, press, last;
        float zoom=1;
        bool tracking, dragging, multi;
        TextMeshProUGUI clock, clue;
        int shownSecond=-1;
        Material landscape;
        void StartRun(int index)
        {
            region=index; found.Clear(); elapsed=0; used=0; selected=0;
            timedOut=reveal=tracking=dragging=multi=false; hintUntil=0;
            FitWorld(); FieldPage();
            if(!journal.introduced) Message("첫 탐험","관찰 단서에 맞는 생물을 눌러 보세요. 그림을 끌거나 두 손가락으로 벌리면 가까이 볼 수 있어요.","탐험하기",()=>{journal.introduced=true;journal.Save();Close();});
        }
        void FitWorld() { zoom=1; pan=Vector2.zero; }
        void FieldPage()
        {
            Page("explore"); tracking=false; shownSecond=-1;
            field=ui.Rect(page,"Observation area",0,75,W,FieldHeight); field.gameObject.AddComponent<RectMask2D>();
            world=ui.Rect(field,"Tidal flat",0,0,W,FieldHeight);
            var scene=ui.Pic(world,"Art/"+Stage.id,0,0,W,FieldHeight,Color.white);
            if(!landscape) landscape=new Material(Resources.Load<Shader>("CoastalLight"));
            scene.material=landscape;
            for(int i=0;i<6;i++)
            {
                var spot=Stage.creatures[i]; var size=Mathf.Max(51,spot.size*W/100);
                var im=ui.Pic(world,"Creatures/"+spot.id,0,0,size,size,new Color(1,1,1,spot.alpha),true);
                spots[i]=im; targets[i]=im.rectTransform; targets[i].pivot=new Vector2(.5f,.5f);
            }
            ring=ui.Pic(world,"UI/ring",0,0,110,90,Gold).rectTransform; ring.pivot=new Vector2(.5f,.5f);
            reeds=ui.Pic(world,"Art/reeds",-28,FieldHeight-100,240,124,Color.white,true).rectTransform;
            hud=ui.Rect(page,"Field controls",0,0,W,H);
            DrawHud(); UpdateWorld();
        }
        void DrawHud()
        {
            FieldUI.Clear(hud);
            ui.Box(hud,0,0,W,75,Ink,false);
            ui.Text(hud,"탐사  0"+(region+1),26,5,155,24,16,Gold);
            ui.Text(hud,Short[region]+" 갯벌",25,27,280,41,28,Milk,true);
            ui.Text(hud,"발견  "+found.Count+" / 6",324,15,165,44,22,Paper);
            clock=ui.Text(hud,"",493,15,170,44,25,Gold); shownSecond=-1;
            ui.Button(hud,"도감",895,13,125,48,()=>Book(FieldPage),Teal,Milk,19,"book");
            ui.Button(hud,"설정",1031,13,94,48,Settings,Teal,Milk,19);
            ui.Button(hud,"지도",1135,13,117,48,()=>Confirm("지도로 갈까요?","발견한 생물은 도감에 남아요. 이번 탐험 시간은 종료됩니다.",Map),Teal,Milk,19);
            ui.Box(hud,0,600,W,120,Paper,false);
            ui.Text(hud,"관찰 단서",24,604,130,32,19,Teal);
            clue=ui.Text(hud,species[Stage.creatures[selected].id].hint,23,637,490,68,22,Ink);
            for(int i=0;i<6;i++)
            {
                int k=i; var c=species[Stage.creatures[i].id]; bool done=found.Contains(c.id);
                var b=ui.Button(hud,done?"":(i+1).ToString(),523+i*60,636,53,51,()=>{
                    if(found.Contains(c.id)) Card(c,"관찰 기록",Close); else {selected=k;DrawHud();}
                },done?Hex("#D6E4CE"):i==selected?Teal:Hex("#E4D8B8"),i==selected?Milk:Ink,23);
                if(done) ui.Pic(b.transform,"Creatures/"+c.id,3,3,47,45,Color.white,true);
            }
            var hint=ui.Button(hud,"위치 힌트  "+(3-used),918,616,158,67,Locate,Gold,Ink,20);
            hint.interactable=used<3;
            ui.Button(hud,"−",1090,614,55,48,()=>ZoomAt(zoom/1.4f,new Vector2(W/2,-FieldHeight/2)),Teal,Milk,27);
            ui.Button(hud,"+",1151,614,55,48,()=>ZoomAt(zoom*1.4f,new Vector2(W/2,-FieldHeight/2)),Teal,Milk,27);
            ui.Button(hud,"전체 보기",1090,667,116,43,FitWorld,Ink,Milk,17);
        }
        Vector2 Position(int i) {var s=Stage.creatures[i]; return new Vector2(s.x*W/100,-s.y*FieldHeight/100);}
        void Locate()
        {
            if(used>=3) return;
            used++;Sound("hint"); hintUntil=elapsed+3;
            var pos=Position(selected);
            if(zoom>1) pan=new Vector2(W/2,-FieldHeight/2)-pos*zoom;
            DrawHud();
        }
        void TickField()
        {
            elapsed+=Time.unscaledDeltaTime;
            int second=Mathf.CeilToInt(Mathf.Max(0,Stage.timeLimit-elapsed));
            if(shownSecond!=second) {shownSecond=second;clock.text=timedOut?"자유 탐험":Clock(second);}
            if(!timedOut && second<=0)
            {
                timedOut=true;
                Choice("물때가 바뀌었어요","이제 시간 제한 없이 남은 생물을 찾아볼 수 있어요.","계속 찾기",Close,"남은 위치 보기",()=>{reveal=true;FitWorld();Close();});
                return;
            }
            Gestures(); if(screen=="explore" && !overlay) UpdateWorld();
        }
        void UpdateWorld()
        {
            pan.x=Mathf.Clamp(pan.x,W*(1-zoom),0); pan.y=Mathf.Clamp(pan.y,0,FieldHeight*(zoom-1));
            world.localScale=Vector3.one*zoom; world.anchoredPosition=pan;
            float t=journal.still?0:elapsed;
            landscape.SetFloat("_Breeze",journal.still?0:1);
            landscape.SetFloat("_Parallax",pan.x/(W*zoom));
            for(int i=0;i<6;i++)
            {
                var s=Stage.creatures[i]; var art=targets[i]; var motion=species[s.id].motion;
                float phase=t*2+i; Vector2 pos=Position(i); float angle=-s.rotate;
                if(!journal.still)
                {
                    if(motion=="scuttle") pos.x+=Mathf.Sin(phase*.6f)*6;
                    if(motion=="jump") pos.y+=Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase)),5)*9;
                    if(motion=="bob"||motion=="wave"||motion=="sway"||motion=="wriggle") angle+=Mathf.Sin(phase)*(motion=="bob"?2:4);
                }
                bool hidden=motion=="burrow"&&!journal.still&&(t+i)%8>6.7f;
                art.gameObject.SetActive(!hidden&&!found.Contains(s.id));
                art.anchoredPosition=pos; art.localRotation=Quaternion.Euler(0,0,angle);
                if(reveal && !found.Contains(s.id) && art.childCount==0)
                {
                    float w=art.sizeDelta.x; ui.Pic(art,"UI/ring",-6,-6,w+12,w+12,Gold);
                }
            }
            reeds.anchoredPosition=new Vector2(-28+pan.x/zoom*.07f,-FieldHeight+100);
            reeds.localRotation=Quaternion.Euler(0,0,Mathf.Sin(t*.85f)*.7f);
            ring.gameObject.SetActive(elapsed<hintUntil);
            ring.anchoredPosition=Position(selected)+new Vector2(15,9);
        }
        Vector2 Local(Vector2 screenPoint) {RectTransformUtility.ScreenPointToLocalPointInRectangle(field,screenPoint,null,out var p);return p;}
        bool InField(Vector2 p)=>RectTransformUtility.RectangleContainsScreenPoint(field,p,null);
        void ZoomAt(float value,Vector2 point)
        {
            float next=Mathf.Clamp(value,1,4); pan=point-(point-pan)*(next/zoom);zoom=next;
        }
        void Gestures()
        {
            if(Input.touchCount>=2)
            {
                var a=Input.GetTouch(0);var b=Input.GetTouch(1);
                multi=true;tracking=false;
                if(!InField(a.position)||!InField(b.position))return;
                float before=Vector2.Distance(a.position-a.deltaPosition,b.position-b.deltaPosition);
                if(before>2) ZoomAt(zoom*Vector2.Distance(a.position,b.position)/before,Local((a.position+b.position)*.5f));
                return;
            }
            if(multi) {if(Input.touchCount==0&&!Input.GetMouseButton(0))multi=false;return;}
            Vector2 pointer=Input.mousePosition;
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0&&InField(pointer))ZoomAt(zoom*Mathf.Pow(1.15f,wheel),Local(pointer));
            if(Input.GetMouseButtonDown(0)) {tracking=InField(pointer);dragging=false;press=last=Local(pointer);}
            if(!tracking)return;
            var now=Local(pointer);
            if(Vector2.Distance(now,press)>7)dragging=true;
            if(dragging)pan+=now-last;
            last=now;
            if(!Input.GetMouseButtonUp(0))return;
            tracking=false;if(dragging||!InField(pointer))return;
            for(int i=0;i<6;i++) if(targets[i].gameObject.activeSelf&&RectTransformUtility.RectangleContainsScreenPoint(targets[i],pointer,null))
            { Discover(i);return; }
        }
        void Discover(int index)
        {
            var c=species[Stage.creatures[index].id]; if(!found.Add(c.id))return;
            bool first=journal.Collect(c.id);Sound("found");hintUntil=0;
            targets[index].gameObject.SetActive(false);
            if(found.Contains(Stage.creatures[selected].id)&&found.Count<6)
                selected=Array.FindIndex(Stage.creatures,s=>!found.Contains(s.id));
            DrawHud();
            Card(c,first?"새로운 생물 발견  ·  도감 등록":"다시 만난 생물",()=>{
                Close();if(found.Count==6){rating=timedOut?1:used<=1?3:2;journal.Finish(Stage.id,rating,(int)elapsed);Sound("clear");Result();}
            });
        }
    }
}
