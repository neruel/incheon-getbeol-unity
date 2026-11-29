using System;
using UnityEngine;
using static Getbeol.FieldUI;

namespace Getbeol
{
    public partial class Explorer
    {
        void Message(string heading,string body,string label,Action action)
        {
            var p=Modal(710,315);
            ui.Text(p,heading,34,25,640,64,35,Ink,true);
            ui.Text(p,body,36,99,636,113,22,Ink);
            ui.Button(p,label,440,233,233,58,action,Teal,Milk,22);
        }
        void Choice(string heading,string body,string first,Action a,string second,Action b)
        {
            var p=Modal(746,324);
            ui.Text(p,heading,34,26,683,66,35,Ink,true);
            ui.Text(p,body,36,108,674,101,22,Ink);
            ui.Button(p,first,36,240,302,56,a,Teal,Milk,21);
            ui.Button(p,second,357,240,352,56,b,Gold,Ink,21);
        }
        void Confirm(string title,string message,Action yes) => Choice(title,message,"돌아가기",Close,"확인",yes);
        void Settings()
        {
            var p=Modal(680,465);
            ui.Text(p,"탐험 설정",33,22,610,64,37,Ink,true);
            ToggleRow(p,"배경 음악",105,journal.music,()=>{journal.music=!journal.music;SyncMusic();});
            ToggleRow(p,"효과음",184,journal.sound,()=>{journal.sound=!journal.sound;if(journal.sound)Sound("hint");});
            ToggleRow(p,"움직임 줄이기",263,journal.still,()=>journal.still=!journal.still);
            ui.Button(p,"기록 초기화",36,380,207,57,()=>Confirm("탐험 기록을 지울까요?","도감, 별점과 최고 기록이 지워집니다. 소리와 움직임 설정은 유지됩니다.",()=>{
                journal=new Journal{music=journal.music,sound=journal.sound,still=journal.still};journal.Save();Title();
            }),Rust,Milk,19);
            ui.Button(p,"닫기",455,380,188,57,Close,Teal,Milk);
        }
        void ToggleRow(Transform p,string name,int y,bool on,Action change)
        {
            ui.Text(p,name,38,y,330,53,24,Ink);
            ui.Button(p,on?"켜짐":"꺼짐",463,y,176,53,()=>{change();journal.Save();Settings();},on?Teal:Moss,Milk,20);
        }
        void About()
        {
            var p=Modal(850,505);
            ui.Text(p,"인천 갯벌 탐험 2.0",34,22,774,68,42,Ink,true);
            ui.Text(p,"인천의 자연에서 과학을 발견하다.",36,100,769,48,25,Teal);
            ui.Text(p,"기획·개발  @nerueldev   /   인천대학교 창의인재개발학과\n2026년 개인 제작   ·   Incheon Getbeol Explorer 2.0\n\n인천의 세 갯벌을 관찰하며 생물다양성을 알아보는 지역 과학문화 게임입니다. 배경과 생물은 AI로 제작한 교육용 재현 그림이며, 지점별 출현 시기와 현장 지형에는 차이가 있습니다.",36,163,768,203,21,Ink);
            ui.Text(p,"생물 자료  MBRIS · 국립생태원 · WoRMS    /    글꼴  나눔글꼴 (OFL)\n그림  OpenAI ImageGen   /   음원  합성 멜로디·효과음   /   개발  생성형 AI 활용",36,365,774,65,17,Moss);
            ui.Button(p,"닫기",634,437,175,49,Close,Teal,Milk,20);
        }
        TideWater tideWater;
        float tideLevel,tideGoal;
        TMPro.TextMeshProUGUI tideCaption;
        void Tide()
        {
            Page("tide");tideLevel=tideGoal=0;
            ui.Pic(page,"Art/ganghwa",0,0,W,H,Color.white);
            var r=ui.Rect(page,"Changing tidal surface",0,150,W,450);
            tideWater=r.gameObject.AddComponent<TideWater>(); tideWater.raycastTarget=false;
            ui.Box(page,0,0,W,96,Ink,false);
            Banner(page,"COASTAL LAB   /   교육용 개념 체험","밀물과 썰물");
            ui.Button(page,"탐험 지도",1070,22,178,52,Map,Teal,Milk,20);
            ui.Box(page,0,571,W,149,Paper,false);
            tideCaption=ui.Text(page,"",35,592,700,100,23,Ink);
            ui.Button(page,"썰물",815,616,182,62,()=>tideGoal=0,Teal,Milk,22,"wave");
            ui.Button(page,"밀물",1010,616,182,62,()=>tideGoal=1,Sea,Milk,22,"wave");
            TideLabel();
        }
        void TideLabel() {tideCaption.text=tideGoal>.5f?"밀물  ·  바닷물이 들어와 펄과 낮은 굴을 덮어요.":"썰물  ·  바닷물이 빠지면 갯벌과 굴이 드러나요."; }
        void TickTide()
        {
            tideLevel=Mathf.MoveTowards(tideLevel,tideGoal,Time.unscaledDeltaTime*(journal.still?8:.30f));
            tideWater.Draw(tideLevel,journal.still?0:Time.unscaledTime);TideLabel();
        }
    }
}
