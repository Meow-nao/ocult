using System;
using System.Linq;
using UnityEngine;

namespace Yeonmo
{
    public sealed partial class Club
    {
        static Rect map=>R(16,90,992,558);
        Room location=>book.campus[g.room];
        string DateName=>((g.day/5)+1)+"주차   "+chapter.day+"요일   "+chapter.time;
        string[] assists={"초점 보정  ·  단서 범위 확대","발소리 감청  ·  1.5초 추가","부적  ·  단서 위치 표시","예비 전지  ·  수색 시간 연장"};
        string[] talkback={"카메라가 자꾸 네 뒤에 초점을 잡아. 한 발만 옆으로 와 봐.","녹음은 껐어. 이제 너한테만 들리게 얘기할게.","오늘 일지는 내가 쓸게. 너는 잠깐 여기 있어.","선배, 잠깐만요. 저 지금 대사 까먹었어요."};
        void TitleView()
        {
            Draw(shade,R(0,0,660,720),Alpha(ink,.94f));Motes();
            Text(R(66,88,430,30),"연 모 고 등 학 교     /     동 아 리   일 지     06",15,gold,true);
            Box(R(68,138,44,3),rose);
            Text(R(61,150,500,77),"방과 후",57,cream,true);
            Text(R(57,209,520,103),"오컬트부",78,cream,true);
            Text(R(69,315,455,40),"―   "+book.subtitle,23,rose,true);
            bool exists=g!=null;
            if(Btn(R(67,390,331,58),exists?"이어하기      ·      "+(g.day+1)+"일차":"새로 시작",true))
            {if(exists){title=false;Change();}else StartRun();return;}
            if(exists&&Btn(R(67,459,331,50),"새로 시작"))modal="reset";
            float y=exists?522:460;
            if(Btn(R(67,y,160,49),"사진첩"))modal="album";
            if(Btn(R(238,y,160,49),"설정"))modal="settings";
            if(Btn(R(67,y+61,331,46),"게임 종료",false,true,17))modal="exit";
            Text(R(68,657,690,34),"BETA  0.1     /     한결의 열흘     ·     자동 저장     ·     F5  그림과 대사 새로 읽기",15,mutedInk);
        }
        Vector2 Point(int i)
        {
            if(i>=4){Spot s=location.items[i-4];return new Vector2(s.x,s.y);}
            if(g.day==0)return new Vector2(location.slots[i*2],location.slots[i*2+1]);
            return g.room==0?new Vector2(42,58):g.room==1?new Vector2(54,63):g.room==2?new Vector2(62,59):new Vector2(49,61);
        }
        Vector2 ScreenPoint(Vector2 p)=>new Vector2(map.x+p.x*map.width/100,map.y+p.y*map.height/100);
        Vector2 Bound(Vector2 p)
        {
            float x=Mathf.Clamp(p.x,location.x[0],location.x[1]),min=location.y[0];
            if(g.room==0&&x<32)min=46;else if(g.room==0&&x>81)min=59;
            if(g.room==3&&x<23)min=43;
            return new Vector2(x,Mathf.Clamp(p.y,min,location.y[1]));
        }
        Vector2 Approach(int i)
        {
            var p=Point(i);
            if(i<4){p.x+=g.x<p.x?-8:8;p.y+=4;}
            return Bound(p);
        }
        string TargetName(int i)=>i<4?book.crew[i].nick:location.items[i-4].name;
        bool Visible(int i)=>i>=4||g.FriendRoom(i)==g.room;
        void Interact(int i)
        {
            going=walking=false;activeTarget=-1;Sfx(5);
            if(i<4){person=i;modal="person";}
            else
            {
                objectIndex=i-4;modal="object";
                if(objectIndex==0&&g.gifts[g.room]==0){g.PickUp();Save();}
            }
        }
        void Move(float dt)
        {
            Vector2 a=new Vector2(g.x,g.y),v=new Vector2((Held(KeyCode.RightArrow)||Held(KeyCode.D)?1:0)-(Held(KeyCode.LeftArrow)||Held(KeyCode.A)?1:0),(Held(KeyCode.DownArrow)||Held(KeyCode.S)?1:0)-(Held(KeyCode.UpArrow)||Held(KeyCode.W)?1:0));
            float speed=dt*32;Vector2 next=a;
            if(v.sqrMagnitude>.1f)
            {
                going=false;activeTarget=-1;v=v.normalized*speed;next=Bound(a+new Vector2(v.x,v.y*16/9));
            }
            else if(going)
            {
                // Walk out around the side desks before going up the center aisle.
                Vector2 dest=goal;
                if(Mathf.Abs(a.x-goal.x)>.15f&&Bound(new Vector2(a.x,goal.y)).y>goal.y+.01f)dest.y=a.y;
                v=dest-a;v.y*=9f/16;v=Vector2.ClampMagnitude(v,speed);
                next=Bound(a+new Vector2(v.x,v.y*16/9));
                if((next-goal).sqrMagnitude<.1f||(next-a).sqrMagnitude<.000001f)
                {
                    going=false;
                    if((next-goal).sqrMagnitude<.1f&&activeTarget>=0){g.x=next.x;g.y=next.y;Interact(activeTarget);return;}
                    activeTarget=-1;
                }
            }
            walking=(a-next).sqrMagnitude>.0001f;
            if(walking)
            {
                g.x=next.x;g.y=next.y;g.dir=Mathf.Abs(v.x)>Mathf.Abs(v.y)?(v.x>0?1:3):(v.y>0?0:2);
                step+=dt*9.6f;if((pulse-=dt)<=0){Sfx(4);pulse=.33f;}dirty=true;
            }
            hot=-1;float best=13;
            for(int i=0;i<8;i++)if(Visible(i))
            {
                Vector2 diff=(i>=4?Bound(Point(i)):Point(i))-next;diff.y*=.5625f;
                if(diff.magnitude<best){hot=i;best=diff.magnitude;}
            }
            if(Key(KeyCode.E)||Key(KeyCode.Space))
            {if(hot>=0)Interact(hot);else Toast("조금 더 가까이 가거나 대상을 클릭하세요.");}
        }
        void Field()
        {
            Box(full,ink);
            Text(R(22,9,260,27),DateName,16,rose,true);
            Text(R(21,32,315,50),g.lastWalk?"축제가 끝난 뒤":chapter.title,26,cream,true);
            for(int i=0;i<4;i++)
            {
                string names="";
                for(int j=0;j<4;j++)if(g.FriendRoom(j)==i)names+=" "+book.crew[j].nick;
                if(g.day==0&&i==0)names=" 전원";
                if(Btn(R(320+174*i,20,164,49),book.campus[i].name+(names.Length>0?"  ·"+names:""),i==g.room,true,17))
                {g.Travel(i);hot=-1;Change();return;}
            }
            if(Btn(R(1031,20,106,49),"일지  J",false,true,17))modal="journal";
            if(Btn(R(1147,20,113,49),"메뉴  Esc",false,true,17))modal="pause";
            Box(In(map,-2),lineColor);
            Pic("fields",map,g.room,2,2,Tone(.73f,.91f),.004f);
            if(!quiet)Motes();
            if(going){var to=ScreenPoint(goal);Draw(foot,R(to.x-28,to.y-14,56,28),gold);}
            for(int i=4;i<8;i++)
            {
                var p=ScreenPoint(Point(i));bool took=i==4&&g.gifts[g.room]>0||i==5&&g.stamps[g.room];
                Rect btn=R(Mathf.Clamp(p.x-57,map.x+4,map.xMax-118),p.y-18,114,36);
                if(Btn(btn,(took?"✓ ":i==5?"?  ":"+  ")+TargetName(i),hot==i,true,16,took?mint:gold))
                {activeTarget=i;goal=Approach(i);going=true;return;}
            }
            bool player=false;
            for(int rank=0;rank<4;rank++)
            {
                int i=g.day==0?new[]{1,2,0,3}[rank]:rank;
                if(!Visible(i))continue;
                Vector2 coord=Point(i),p=ScreenPoint(coord);
                if(!player&&g.y<coord.y){DrawPlayer();player=true;}
                float lift=quiet?0:Mathf.Sin(tick*1.5f+i*3)*2;
                Rect r=R(p.x-51,p.y-135+lift,102,136);
                Draw(foot,R(p.x-46,p.y-14,92,27),Alpha(ink,.77f));
                GUI.color=Tone(.95f,1);
                GUI.DrawTextureWithTexCoords(r,art["friends"],R(new[]{.039f,.27f,.489f,.727f}[i],0,.239f,1));
                GUI.color=Color.white;
                Rect tag=R(p.x-46,p.y+4,92,32);
                if(Btn(tag,TargetName(i)+(g.gifts[i]==1?" !":""),hot==i,true,16,accents[i])||Hit(r))
                {activeTarget=i;goal=Approach(i);going=true;return;}
            }
            if(!player)DrawPlayer();
            if(Hit(map)){activeTarget=-1;going=true;goal=Bound(new Vector2((pointer.x-map.x)*100/map.width,(pointer.y-map.y)*100/map.height));}
            Card(R(1027,90,235,558));
            Text(R(1047,107,208,38),"오늘의 짝",21,gold,true);
            Text(R(1047,151,202,45),g.lastWalk?"못다 한 일은 지금 마무리하자.":"친구에게 말을 걸고\n같이 활동을 시작하세요.",16,mutedInk);
            for(int i=0;i<4;i++)
            {
                float top=215+i*72;
                Face(i,0,R(1049,top,52,52));var who=book.crew[i];
                Text(R(1114,top-3,132,27),who.name+"   ♥ "+g.bond[i],17,accents[i],true);
                Text(R(1114,top+24,134,28),book.campus[g.FriendRoom(i)].name+(g.gifts[i]==1?"  ·  분실물":""),15,cream);
                if(Hit(R(1040,top-4,203,60)))
                {
                    int rr=g.FriendRoom(i);if(rr!=g.room)g.Travel(rr);
                    activeTarget=i;goal=Approach(i);going=true;hot=-1;return;
                }
            }
            Box(R(1045,510,198,1),lineColor);
            Text(R(1047,521,201,46),"도장 "+g.Marks+"/4    밤의 흔적 "+g.Clues+"/5",16,gold,true);
            if(g.lastWalk){if(Btn(R(1046,578,195,49),"하교하기",true))Go(Page.Choose);}
            else if(Btn(R(1046,578,195,49),"조사 수첩",false,true,18))modal="journal";
            Text(R(25,661,816,37),"WASD · 방향키   이동       E · 스페이스   조사       대상 클릭   다가가서 대화       바닥 클릭   이동",16,mutedInk);
            Text(R(855,660,400,40),hot>=0?"E    "+TargetName(hot):"한결    /    2학년 기록 담당",18,gold,true,true);
        }
        void DrawPlayer()
        {
            var p=ScreenPoint(new Vector2(g.x,g.y));Draw(foot,R(p.x-42,p.y-14,84,28),Alpha(ink,.8f));
            int frame=walking?(int)step%4:0;
            Pic("walkerMale",R(p.x-72,p.y-140,144,144),g.dir*4+frame,4,4,Tone(.96f,1),.003f);
            Box(R(p.x-21,p.y+4,42,4),gold,2);
        }
        void MenuButton(){if(Btn(R(1130,25,120,43),"메뉴  Esc",false,true,17))modal="pause";}
        void Dialogue()
        {
            bool finale=g.page==Page.Ending;bool dark=g.page==Page.Shadow||g.page==Page.After;
            if(showCG){if(Hit(full))showCG=false;return;}
            Line[] lines=g.Speech(book);var now=lines[Mathf.Clamp(g.line,0,lines.Length-1)];
            int who=now.speaker==7?g.friend:now.speaker;
            string name=who==4?"한결":who==5?"활동 일지":who==6?"나와 같은 목소리":book.crew[who].name;
            if(!finale&&!dark){Box(full,Alpha(ink,.21f));Motes();}
            string section=finale?book.endings[g.ending].name:dark?"18:06    /    "+night.title:g.page==Page.Reply?"집에 가는 길":chapter.title;
            Box(R(25,24,485,49),Alpha(ink,.87f),10);
            Text(R(44,26,456,44),((g.day+1).ToString("00"))+"   /   "+section,19,dark?red:cream,true);
            MenuButton();
            if(finale&&Btn(R(970,25,145,43),"그림만 보기",false,true,16))showCG=true;
            bool showFace=who<=4&&!finale;
            if(showFace)
            {
                var faceRect=R(74,157+(quiet?0:12*Mathf.Exp(-Age*14)),394,394);
                Box(In(faceRect,-12),ink,8);Face(who,now.face,faceRect);
            }
            if(dark&&who==6&&!quiet)Box(full,Alpha(Hex("370920"),.14f+.08f*Mathf.Sin(5*tick)));
            Card(R(53,490,1174,201),Alpha(ink,.965f));
            Text(R(84,505,863,40),name+(g.page==Page.Reply&&g.kind&&g.line==1?"    ♥ +1":""),23,accents[who],true);
            int n=quiet?now.text.Length:Mathf.Clamp((int)((tick-letterTime)*44),0,now.text.Length);
            Text(R(84,553,1105,82),now.text.Substring(0,n),25,who==6?rose:cream);
            Text(R(87,643,745,31),(g.line+1)+" / "+lines.Length+"     ·     클릭하거나 스페이스",16,mutedInk);
            Text(R(978,642,203,32),g.page==Page.Shadow&&g.line==lines.Length-1?"손전등 켜기  ›":"계속  ›",17,gold,true,true);
            if(Hit(full))Continue();
        }
        void DateView()
        {
            Box(full,Alpha(ink,.43f));MenuButton();
            var date=mate.dates[g.day];
            Face(g.friend,1,R(91,162,396,396));
            Card(R(530,131,670,460));Text(R(566,157,570,48),mate.name+"     /     둘만 남은 시간",23,accents[g.friend],true);
            Text(R(566,228,595,105),date.ask,25);
            // Alternate placement; the response text carries the intent.
            bool top=(g.day+g.friend)%2==0;
            if(Btn(R(560,376,610,80),top?date.heart:date.joke)){g.Reply(book,top);Change();}
            else if(Btn(R(560,469,610,80),top?date.joke:date.heart)){g.Reply(book,!top);Change();}
        }
        void Choose()
        {
            Box(full,Alpha(ink,.75f));MenuButton();
            Text(R(70,52,970,59),"마지막 하굣길",41,cream,true);
            Text(R(72,113,1010,40),"누구와 돌아갈까?    ♥ "+book.threshold+" 이상이면 둘이서 하교할 수 있어요.",19,mutedInk);
            for(int i=0;i<7;i++)
            {
                bool ready=g.Available(book,i);
                bool top=i<4;
                float x=top?74+i*286:74+(i-4)*382;
                if(top)Face(i,ready?5:0,R(x+26,185,210,210));
                string button=top?book.crew[i].name+"    ♥ "+g.bond[i]:i==4?"다 같이 떡볶이 먹기":i==5?"일지 끝장 펼치기  "+g.Marks+"/4":"내 목소리에 답하기  "+g.Clues+"/5";
                if(Btn(R(x,top?417:518,top?262:359,60),button,ready,ready,19,top?accents[i]:i==6?red:gold))
                {g.ending=i;Go(Page.Ending);return;}
            }
            if(Btn(R(74,612,289,51),"학교 더 둘러보기"))Go(Page.Field);
            Text(R(394,614,760,50),"장소별 물음표를 조사해 도장을 모으세요. 밤의 흔적을 전부 찾으면 다른 선택이 열려요.",16,mutedInk);
        }
        void Credits()
        {
            if(showCG){if(Hit(full))showCG=false;return;}
            var e=book.endings[g.ending];
            Card(R(50,469,1180,213),Alpha(ink,.94f));
            Text(R(80,493,835,48),e.name,30,g.ending==6?red:gold,true);
            Text(R(80,547,797,90),e.end,22);
            Text(R(82,638,750,29),"END  0"+(g.ending+1)+"    /    "+e.tag+"     ·     사진첩에 보관했어요.",16,mutedInk);
            if(Btn(R(917,489,278,47),"그림만 보기"))showCG=true;
            if(Btn(R(917,550,278,47),"다른 결말 고르기",true))Go(Page.Choose);
            if(Btn(R(917,611,278,47),"처음 화면으로"))Home();
        }
        void Popup()
        {
            Box(full,Alpha(ink,.78f));
            if(modal=="album"&&albumPreview>=0)
            {EndingArt(full,albumPreview);if(Btn(R(1044,647,208,49),"사진첩으로")||Hit(full))albumPreview=-1;return;}
            if(modal=="journal"||modal=="album"){Collection();return;}
            if(modal=="person"||modal=="gift")
            {
                var f=book.crew[person];bool gift=modal=="gift";
                Card(R(105,123,1070,466));Face(person,gift?1:g.lastWalk?5:(g.day+person)%3==0?4:0,R(143,170,365,365));
                Text(R(550,157,576,43),f.name+"      "+f.grade+"학년   /   "+f.role+"     ♥ "+g.bond[person],24,accents[person],true);
                Text(R(550,222,578,113),gift?f.gift[1]+"\n"+f.gift[2]:g.lastWalk?talkback[person]:f.comments[g.day],23);
                Text(R(550,353,577,42),gift?"분실물 전달    ♥ +2":assists[person],17,gold);
                if(!gift&&g.gifts[person]==1&&Btn(R(550,414,574,50),f.gift[0]+" 돌려주기",false,true,19,mint))
                {g.Give(person);Save();modal="gift";return;}
                if(Btn(R(550,488,357,56),g.lastWalk?"하굣길 고르기":"오늘의 짝으로 정하기",true))
                {if(g.lastWalk)Go(Page.Choose);else{g.Partner(person);Change();}return;}
                if(Btn(R(920,488,204,56),"돌아가기"))modal="";
                return;
            }
            if(modal=="object")
            {
                var obj=location.items[objectIndex];Card(R(204,128,872,467));Text(R(248,160,775,46),location.name+"   /   "+obj.name,27,gold,true);
                Text(R(248,228,780,90),obj.desc,22);
                if(objectIndex==1&&!g.stamps[g.room])
                {
                    Text(R(248,321,780,70),location.quiz,20,rose,true);
                    for(int j=0;j<3;j++)if(Btn(R(248+263*j,408,251,65),location.choices[j],false,true,18))
                    {
                        if(j==location.solution){g.stamps[g.room]=true;Toast(location.stamp+" 도장 획득");Save();modal="";}
                        else {modal="";Toast("도장이 고개를 젓는다. 다시 조사해 보자.");}
                        return;
                    }
                }
                else Text(R(248,349,780,89),objectIndex==0?(g.gifts[g.room]==2?"이미 주인을 찾았다.":"습득   ·   "+book.crew[g.room].gift[0]+"    →    "+book.crew[g.room].name):objectIndex==1?"찍은 도장   ·   "+location.stamp:"",21,mint,true);
                if(Btn(R(812,510,213,51),"닫기"))modal="";return;
            }
            Card(R(369,109,542,502));
            if(modal=="reset"||modal=="exit")
            {
                bool quit=modal=="exit";Text(R(406,164,468,82),quit?"게임을 종료할까요?":"새 일지를 시작할까요?",28,cream,true,true);
                Text(R(405,256,470,100),quit?"진행 기록을 저장하고 종료합니다.":"기존 진행 기록을 덮어씁니다.\n사진첩에 모은 결말은 남아요.",20,mutedInk,false,true);
                if(Btn(R(425,410,202,60),"취소"))modal="";
                if(Btn(R(652,410,202,60),quit?"종료":"새로 시작",true))
                {
                    if(quit){Save();modal="";Application.Quit();
#if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying=false;
#endif
                    }else StartRun();
                }
                return;
            }
            if(modal=="settings")
            {
                Text(R(419,135,442,54),"환경 설정",29,cream,true);
                if(Btn(R(419,214,442,59),"효과음    "+(muted?"끔":"켬"))){muted=!muted;Save();}
                if(Btn(R(419,290,442,59),"움직임 줄이기    "+(quiet?"켬":"끔"))){quiet=!quiet;Save();}
                if(Btn(R(419,366,442,59),"화면 밝기    "+new[]{"밤","저녁","밝게"}[brightness])){brightness=(brightness+1)%3;Save();}
                Text(R(420,433,440,57),"감소 모드에서는 글자가 바로 표시되고 도깨비불이 기다려 줘요.",16,mutedInk);
                if(Btn(R(419,502,442,58),"돌아가기",true))modal=title?"":"pause";
                return;
            }
            Text(R(418,137,441,62),"잠깐 쉬기",30,cream,true);
            if(Btn(R(418,214,444,56),"계속하기",true))modal="";
            if(Btn(R(418,283,444,56),"활동 일지"))modal="journal";
            if(Btn(R(418,352,444,56),"설정"))modal="settings";
            if(Btn(R(418,421,444,56),"저장하고 처음 화면으로"))Home();
            if(Btn(R(418,490,444,56),"게임 종료"))modal="exit";
        }
        void Collection()
        {
            bool album=modal=="album";Card(R(46,47,1188,628));
            Text(R(78,70,919,48),album?"사진첩     /     마지막 하굣길":"한결의 활동 일지     /     연모고 2학년",28,cream,true);
            if(Btn(R(1064,71,137,44),"닫기")){modal="";return;}
            if(album)
            {
                for(int i=0;i<7;i++)
                {
                    float x=80+282*(i%4),y=144+240*(i/4);bool got=(seen&(1<<i))!=0;
                    var frame=R(x,y,258,145);
                    if(got)EndingArt(frame,i);else{Box(frame,ink,8);Text(frame,"?  0"+(i+1),30,lineColor,true,true);}
                    if(Btn(R(x,y+154,258,47),got?book.endings[i].name:"미발견",false,got,17)||got&&Hit(frame))albumPreview=i;
                }
                Text(R(932,420,251,140),"둘만의 하교  4장\n다 함께, 비밀 부원, 잔류\n\n결말을 보면 사진이 열려요.",17,mutedInk);
                return;
            }
            for(int i=0;i<10;i++)
            {
                var d=book.days[i];float y=143+47*i;
                Text(R(78,y,206,42),(i+1).ToString("00")+"   "+d.title,17,i==g.day?gold:cream,true);
                Text(R(287,y,368,42),string.IsNullOrEmpty(g.notes[i])?i==g.day?"오늘 활동 중":"―":g.notes[i],16,mutedInk);
            }
            Box(R(672,145,1,462),lineColor);
            for(int i=0;i<4;i++)
            {
                Text(R(699,147+i*50,488,45),book.crew[i].name+"   ♥ "+g.bond[i]+"     "+(g.gifts[i]==2?"분실물 전달":g.gifts[i]==1?book.crew[i].gift[0]:"분실물 미발견")+"    /    "+book.campus[i].name+(g.stamps[i]?" 도장 완료":" ?"),17,accents[i],true);
            }
            Text(R(697,367,487,43),"18:06      흔적   "+g.Clues+" / 5",20,red,true);
            for(int i=0;i<5;i++)Text(R(700,411+i*38,492,36),book.nights[i].title+"   ·   "+(g.traces[i]?book.nights[i].trace:"……"),17,g.traces[i]?cream:mutedInk);
            Text(R(78,618,1100,32),"말 걸기 +1    /    마음을 전하면 +1    /    분실물 돌려주기 +2     ·     네 장소의 물음표를 조사하세요.",16,gold);
        }
    }
}
