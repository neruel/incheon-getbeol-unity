using System;
using TMPro;
using UnityEngine;
using static Getbeol.FieldUI;

namespace Getbeol
{
    public partial class Explorer
    {
        int bookRegion, bookIndex;
        Action returnFromBook;
        void Book(Action back)
        {
            returnFromBook=back;bookRegion=region;bookIndex=0;
            var first=Array.FindIndex(catalog.stages[bookRegion].creatures,s=>journal.found.Contains(s.id));
            if(first>=0)bookIndex=first;
            JournalPage();
        }
        void JournalPage()
        {
            Page("book");ui.Box(page,0,0,W,H,Ink,false);
            Banner(page,"FIELD JOURNAL  /  INCHEON","생태 도감");
            ui.Text(page,"전체 수집  "+journal.found.Count+" / 18",757,26,270,45,22,Paper);
            ui.Button(page,"돌아가기",1075,25,167,50,returnFromBook,Teal,Milk);
            ui.Box(page,24,112,1232,580,Hex("#9C7857"));
            ui.Box(page,34,104,559,580,Paper);ui.Box(page,595,104,650,580,Milk);
            for(int i=0;i<3;i++)
            {
                int n=i;
                ui.Button(page,Short[i],51+i*174,125,162,46,()=>{bookRegion=n;bookIndex=0;JournalPage();},i==bookRegion?Teal:Hex("#E5D9BC"),i==bookRegion?Milk:Ink,19);
            }
            var coast=catalog.stages[bookRegion];
            ui.Text(page,coast.name+"   ·   "+Count(coast)+" / 6",58,182,500,44,27,Ink,true);
            for(int i=0;i<6;i++)
            {
                int n=i; var id=coast.creatures[i].id; var c=species[id]; bool known=journal.found.Contains(id);
                float x=56+i%3*173,y=245+i/3*193;
                var b=ui.Button(page,"",x,y,157,174,()=>{bookIndex=n;JournalPage();},bookIndex==i?Hex("#C6D8BE"):Hex("#E9DFC8"),Ink);
                ui.Pic(b.transform,"Creatures/"+id,12,8,133,109,known?Color.white:new Color(.26f,.34f,.32f,.48f),true);
                ui.Text(b.transform,known?c.name:"미발견",4,120,149,47,known?18:16,Ink,false,TextAlignmentOptions.Center);
            }
            var entry=species[coast.creatures[bookIndex].id]; bool has=journal.found.Contains(entry.id);
            ui.Text(page,"SPECIMEN   /   "+(bookRegion*6+bookIndex+1).ToString("00")+"     ·     "+entry.category,631,126,560,29,17,Teal);
            ui.Text(page,has?entry.name:"아직 만나지 못한 생물",630,158,585,58,39,Ink,true);
            ui.Pic(page,"Creatures/"+entry.id,651,220,236,190,has?Color.white:new Color(.26f,.34f,.32f,.55f),true);
            ui.Text(page,has?entry.sci:"관찰 단서",906,227,300,53,20,Teal);
            ui.Text(page,has?entry.description:entry.hint,906,284,303,117,21,Ink);
            ui.Box(page,635,421,565,2,Hex("#D3C8A9"),false);
            if(has)
            {
                ui.Text(page,"서식지   "+entry.habitat+"\n먹이   "+entry.food,636,432,568,96,19,Ink);
                ui.Text(page,entry.feature+(string.IsNullOrEmpty(entry.status)?"":"\n"+entry.status),636,526,568,74,19,Moss);
                ui.Button(page,"종 자료",638,610,132,47,()=>Application.OpenURL(entry.url),Teal,Milk,18);
                ui.Button(page,"카드 받기",785,610,155,47,()=>Export("card",entry),Ink,Milk,18);
            }
            else ui.Text(page,"이 지역을 탐험해 표본과 생태 기록을 채워 보세요.",637,450,551,92,22,Moss);
            if(journal.found.Count==18) ui.Button(page,"완성 기념품",983,610,210,47,Merch,Gold,Ink,19);
        }
        void Card(Species c,string caption,Action done)
        {
            var p=Modal(880,498);
            ui.Box(p,0,0,880,72,Teal);ui.Text(p,caption,31,10,821,51,24,Milk);
            ui.Pic(p,"UI/ring",33,101,309,305,Hex("#CDBC95"),true);
            ui.Pic(p,"Creatures/"+c.id,43,109,292,282,Color.white,true);
            ui.Text(p,c.category+"   /   "+Short[region],378,90,480,36,18,Teal);
            ui.Text(p,c.name,376,124,476,62,38,Ink,true);
            ui.Text(p,c.sci,378,188,466,34,20,Moss);
            ui.Text(p,c.description+"\n\n"+c.feature,379,228,464,169,23,Ink);
            ui.Text(p,"도감 수집   "+journal.found.Count+" / 18",42,422,330,48,20,Teal);
            ui.Button(p,"계속 탐험하기",579,418,263,56,done,Gold,Ink,22,"compass");
            if(!journal.still) p.gameObject.AddComponent<PageArrival>();
        }
        void Result()
        {
            Page("result");ui.Pic(page,"Art/"+Stage.id,0,0,W,H,Color.white);
            ui.Pic(page,"UI/wash",0,0,1050,H,Color.white);
            ui.Text(page,"FIELD REPORT   /   "+Short[region],64,71,850,44,22,Gold);
            ui.Text(page,"탐험 완료",58,131,730,111,81,Milk,true);
            for(int i=0;i<3;i++)ui.Pic(page,"UI/star",66+i*75,254,60,60,i<rating?Gold:new Color(1,1,1,.3f),true);
            ui.Text(page,"생물  6 / 6       탐험 시간  "+Clock(elapsed)+"       최고  "+Clock(journal.Best(Stage.id).seconds),65,329,1000,54,24,Milk);
            for(int i=0;i<6;i++)
            {
                var c=species[Stage.creatures[i].id]; var tile=ui.Box(page,64+i*132,405,122,129,Paper);
                ui.Pic(tile.transform,"Creatures/"+c.id,7,6,108,82,Color.white,true);
                ui.Text(tile.transform,c.name,3,88,116,35,15,Ink,false,TextAlignmentOptions.Center);
            }
            ui.Button(page,"다음 탐험",65,565,193,62,Map,Gold,Ink,23,"compass");
            ui.Button(page,"다시 탐험",271,565,157,62,()=>StartRun(region),Paper,Ink,20);
            ui.Button(page,"생태 도감",441,565,166,62,()=>Book(Result),Paper,Ink,20,"book");
            ui.Button(page,"지역 배지",620,565,153,62,()=>Export("badge",null),Teal,Milk,20);
            ui.Button(page,"방문 안내",787,565,153,62,Visit,Teal,Milk,20);
            ui.Text(page,"현장에서는 물때를 확인하고 생물과 거리를 두고 관찰해요.",65,650,1110,44,19,Milk);
        }
        void Visit()
        {
            var p=Modal(840,465);var v=Stage.place;
            ui.Text(p,"현장 관찰   /   "+Short[region],30,17,775,35,19,Teal);
            ui.Text(p,v.title,29,58,780,67,32,Ink,true);
            ui.Text(p,v.address+"\n"+v.tip+"\n\n"+v.observation,32,133,774,168,22,Ink);
            ui.Text(p,"출발 전 물때와 출입 가능 구역을 확인하고, 새와 생물의 굴을 보호해요.",32,302,770,68,18,Moss);
            ui.Button(p,"시설 안내",31,391,170,49,()=>Application.OpenURL(v.visitUrl),Teal,Milk,19);
            ui.Button(p,"지도",215,391,139,49,()=>Application.OpenURL("https://map.naver.com/p/search/"+Uri.EscapeDataString(v.mapQuery)),Teal,Milk,19);
            ui.Button(p,"물때",369,391,139,49,()=>Application.OpenURL("https://www.khoa.go.kr/swtc/"),Teal,Milk,19);
            ui.Button(p,"닫기",641,391,159,49,Close,Ink,Milk,20);
        }
        void Merch()
        {
            Choice("18종 도감 완성","인천의 세 갯벌을 모두 기록했어요. 완성 기념품을 보관하세요.","휴대폰 배경화면",()=>{Close();Export("wallpaper",null);},"도감 인증서",()=>{Close();Export("certificate",null);});
        }
    }
}
