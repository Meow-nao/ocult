using UnityEngine;
using System.Linq;

namespace Yeonmo
{
    public sealed partial class Club
    {
        static readonly string[] Tips={
            "종이를 사이에 두고 궁금한 걸 고르자.",
            "사진 속 세 군데를 눌러서 조사하자.",
            "거꾸로 읽으면 무슨 말일까?",
            "방향을 정한 뒤 접었다 펼 횟수를 골라 보자.",
            "두 판을 먼저 이기면 크림빵은 우리 거!",
            "카드 두 장씩 뒤집어 같은 그림을 찾자.",
            "흩어진 네 조각을 순서대로 눌러 보자.",
            "불빛이 있는 칸을 다섯 번 누르자.",
            "다이얼을 눌러서 달의 모양을 바꾸자.",
            "주문서에 맞는 음료를 골라 보자."
        };
        void Activity()
        {
            Box(full,Alpha(ink,.52f));MenuButton();
            Text(R(60,25,900,52),chapter.title,34,cream,true);
            Card(R(53,96,333,554));Face(g.friend,t.done?5:g.day==4?4:0,R(84,130,270,270));
            Text(R(80,421,290,45),mate.name+"     ♥ "+g.bond[g.friend],23,accents[g.friend],true);
            Text(R(80,477,275,80),g.day==4?mate.skill+"  ·  "+mate.skillText:Tips[g.day],20,cream);
            Text(R(80,569,279,53),t.done?"활동 완료":chapter.note,16,gold,true);
            Card(R(413,96,816,554));
            Text(R(450,116,738,40),"ACT   "+(g.day+1).ToString("00")+"       /       "+chapter.note,19,rose,true);
            Box(R(449,166,741,1),lineColor);
            switch(g.day)
            {
                case 0:Planchette();break;
                case 1:CameraGame();break;
                case 2:case 9:Orders();break;
                case 3:Paper();break;
                case 4:Battle();break;
                case 5:Memory();break;
                case 6:Letter();break;
                case 7:Lantern();break;
                case 8:Moon();break;
            }
            if(t.done&&Btn(R(900,570,285,55),"일지에 적기    ›",true))Go(Page.Recap);
        }
        void Planchette()
        {
            if(t.choice<0)
            {
                Text(R(457,203,720,85),"“여기 계신다면 대답해 주세요.”",27,gold,true,true);
                for(int i=0;i<3;i++)
                    if(Btn(R(473,306+i*83,698,65),book.pencil[i].q))
                    {t.choice=i;lightTimer=0;Sfx(5);Save();return;}
                return;
            }
            var p=book.pencil[t.choice];
            Text(R(442,201,752,53),p.q,25,cream,true,true);
            Rect paper=R(492,275,648,248);
            Box(paper,Hex("eddacb"),8);
            for(int j=0;j<7;j++)Box(R(514,301+j*32,603,1),Hex("d7c3c4"));
            for(int j=0;j<2;j++)Text(R(516+j*299,329,296,122),j==0?"있다":"없다",42,ink,true,true);
            float ratio=t.done||quiet?1:Mathf.Clamp01(lightTimer/1.3f);
            float dx=p.mark=="있다"?664:963;
            for(int k=0;k<ratio*95;k++)
            {
                float angle=k*.067f;
                Box(R(dx+87*Mathf.Cos(angle),389+62*Mathf.Sin(angle),5,5),Hex("b33050"),2);
            }
            float px=dx+87*Mathf.Cos(ratio*6.3f),py=389+62*Mathf.Sin(ratio*6.3f);
            Box(R(px,py-116,11,117),Hex("a01b38"),5);Box(R(px+2,py-15,7,17),ink,2);
            Text(R(453,565,435,62),t.done?"펜이 멈췄다.   “"+p.mark+".”":"잠깐, 네가 미는 거지?",19,rose,true);
        }
        void CameraGame()
        {
            var picture=R(516,180,609,342);Pic("room",picture,0,1,1,Tone(.84f,.95f));
            for(int i=0;i<3;i++)
            {
                var s=book.shots[i];var pos=R(picture.x+s.x*6.09f-28,picture.y+s.y*3.42f-24,56,48);
                if(Btn(pos,t.matched[i]?"✓":"?",true,true,24,t.matched[i]?mint:gold))
                {
                    if(!t.matched[i]){t.score++;t.matched[i]=true;}
                    t.report=s.desc;t.done=t.score>=3;Sfx(1);Save();
                }
            }
            Text(R(448,532,t.done?426:733,97),t.score+"/3    "+t.report,18,cream);
        }
        void Orders()
        {
            bool cafe=g.day==9;var q=cafe?book.orders[t.round]:book.sounds[t.round];
            string[] items=cafe?book.drinks:q.choices;
            Text(R(445,194,750,40),(cafe?"주문서":"녹음 파일")+"     0"+(t.round+1)+" / 03",18,mutedInk,true,true);
            Text(R(477,246,682,103),"“"+q.q+"”",cafe?26:38,gold,true,true);
            for(int i=0;i<items.Length;i++)
            {
                float width=732f/items.Length;
                if(Btn(R(455+width*i,370,width-13,70),items[i],false,!t.answered))
                {t.Guess(book,g.day,i);Save();}
            }
            Text(R(453,462,725,86),t.report,20,cream,false,true);
            if(t.answered&&!t.done&&Btn(R(900,570,285,55),"다음으로",true))
            {t.round++;t.report="";t.answered=false;Save();}
        }
        void Paper()
        {
            Text(R(450,215,737,70),t.choice<0?"어느 방향으로 갈까?":"몇 번 접었다 펼까?",27,cream,true,true);
            for(int i=0;i<4;i++)
            {
                if(Btn(R(473+i*175,317,158,107),t.choice<0?book.fortunes[i].dir:(i+1)+"번",true,!t.done,25,accents[i]))
                {
                    if(t.choice<0)t.choice=i;
                    else{t.count=i+1;t.done=true;}Sfx(5);Save();return;
                }
            }
            if(t.done){var r=book.fortunes[(t.choice+t.count)%4];Text(R(452,461,741,79),r.col+"    "+r.msg,22,gold,true,true);}
        }
        void Battle()
        {
            Text(R(465,211,712,72),"한결  "+t.win+"     :     "+t.loss+"  수호령",36,gold,true,true);
            Text(R(460,308,710,56),t.done?(t.win>=2?"우리 조 승리!":"다 같이 나눠 먹기로 했다."):g.friend==0?"서린의 연사   /   이번에는 "+book.hands[t.other]+"!":"제 "+(t.round+1)+" 판   /   최대 6판",21,mint,true,true);
            for(int i=0;i<3;i++)if(Btn(R(471+238*i,398,221,79),book.hands[i],false,!t.done,24))
            {t.Hand(book,g.friend,i,Random.Range(0,3));Save();}
            Text(R(447,483,748,73),t.report,20,cream,true,true);
        }
        void Memory()
        {
            string[] suit={"초승달","카메라","별사탕","유령"};
            for(int i=0;i<8;i++)
            {
                bool open=i==t.first||i==t.second||t.matched[i];
                Rect r=R(500+(i%4)*166,191+i/4*169,142,151);
                if(Btn(r,open?suit[t.cards[i]]:"◇",open,true,open?23:42,open?accents[t.cards[i]]:mutedInk))
                {t.Flip(i);lightTimer=0;Sfx(5);Save();}
            }
            Text(R(465,559,383,54),"찾은 짝   "+t.score+"/4      시도   "+t.count,19,gold,true);
        }
        void Letter()
        {
            Text(R(447,231,745,81),t.count==0?"―    ―    ―    ―":string.Join("   ",t.parts.Take(t.count).Select(i=>book.letterParts[i])),33,cream,true,true);
            for(int j=0;j<4;j++)
            {
                int i=new[]{2,1,3,0}[j];
                if(Btn(R(461+183*j,339,166,88),book.letterParts[i],false,t.count<4&&!t.parts.Take(t.count).Contains(i),22))
                {t.PickPart(i);Sfx(5);Save();}
            }
            if(!t.done&&t.count==4)Text(R(448,450,745,56),"뭔가 말이 안 된다. 다시 붙여 보자.",20,rose,true,true);
            if(!t.done&&Btn(R(464,548,195,53),"다시 섞기",false,t.count>0)) {t.count=0;Save();}
        }
        void Lantern()
        {
            for(int i=0;i<9;i++)
            {
                Rect cell=R(559+i%3*177,191+i/3*115,162,104);
                bool lit=t.spot==i&&!t.done;
                if(Btn(cell,lit?"불빛":"·",lit,!t.done,lit?23:19,mint))
                {
                    if(lit){t.score++;t.done=t.score>=5;t.spot=(i+Random.Range(1,9))%9;Sfx(1);lightTimer=0;}
                    else t.count++;
                    Save();return;
                }
            }
            Text(R(464,554,400,60),"포착    "+t.score+" / 5",20,gold,true);
        }
        void Moon()
        {
            Text(R(461,203,724,81),"둥근 보름달    →    왼쪽 반달    →    오른쪽 반달",22,gold,true,true);
            string[] phases={"그믐","오른쪽 반달","보름달","왼쪽 반달"};
            for(int i=0;i<3;i++)
            {
                float x=466+239*i;int s=t.lockState[i];
                if(Btn(R(x,311,221,173),"",false,!t.done)){t.Turn(i);Save();}
                Box(R(x+69,329,83,83),ink,42);
                if(s>0)Box(R(x+69,329,83,83),gold,42);
                if(s==1||s==3)Box(R(x+69+(s==3?41.5f:0),329,42,83),ink);
                Text(R(x+5,425,211,48),phases[s],20,gold,true,true);
            }
            if(t.done)Text(R(462,568,400,64),"철컥. 상자가 열렸다.",21,mint);
        }
        void HuntView()
        {
            float x=Mathf.Clamp(pointer.x,0,1280),y=Mathf.Clamp(pointer.y,0,720);
            Color soot=new Color(.02f,.012f,.05f,.91f);
            if(hideLight)Box(full,Alpha(soot,.985f));
            else
            {
                float w=480;
                if(x>w)Box(R(0,0,x-w,720),Alpha(soot,.865f));
                if(x+w<1280)Box(R(x+w,0,1280-x-w,720),Alpha(soot,.865f));
                if(y>w)Box(R(x-w,0,2*w,y-w),Alpha(soot,.865f));
                if(y+w<720)Box(R(x-w,y+w,2*w,720-y-w),Alpha(soot,.865f));
                Draw(beam,R(x-w,y-w,2*w,2*w),soot);
            }
            if(t.threat||t.flash>0)
            {
                if(!hideLight)
                {
                    Box(full,Alpha(Hex("751632"),quiet?.18f:.19f+.05f*Mathf.Sin(tick*6)));
                    float l=Mathf.Clamp01(t.clock/(book.warningSeconds+(g.friend==1?1.5f:0)));
                    float gap=54+105*l;
                    for(int side=-1;side<=1;side+=2)
                    {
                        Draw(foot,R(640+side*gap-63,258,126,70),Alpha(red,.6f));
                        Box(R(640+side*gap-6,284,12,17),cream,6);
                    }
                    Box(R(389,393,502,7),Alpha(ink,.92f));
                    Box(R(389,393,502*(1-l),7),red);
                }
                if(t.flash>0)Text(R(320,302,640,112),"네 얼굴을 외웠어.",37,red,true,true);
                else if(hideLight)
                {Text(R(230,290,820,90),"아직 놓지 마.",27,cream,true,true);Box(R(420,389,440*t.dark/1.15f,5),mint);}
                else Text(R(142,310,996,76),"불 꺼!     스페이스나 우클릭을 길게",30,cream,true,true);
            }
            else if(!hideLight)
            {
                int k=t.found*2;
                var spot=new Vector2(night.xy[k]*12.8f,night.xy[k+1]*7.2f);
                if(g.friend==2||t.misses>=2||Vector2.Distance(spot,pointer)<64)
                {
                    Draw(foot,R(spot.x-27,spot.y-27,54,54),Alpha(gold,.8f));
                    Text(R(spot.x-20,spot.y-23,40,46),"◇",24,cream,true,true);
                }
                Box(R(x-10,y,20,1),cream);Box(R(x,y-10,1,20),cream);
            }
            Box(R(20,15,592,61),Alpha(ink,.86f),9);
            Text(R(40,18,553,53),"18:06    /    "+night.title+"       "+(3-t.panic)+"회 남음",20,rose,true);
            MenuButton();
            if(Age<.24f)return;
            // Leave the picture itself clickable under the hint bar.
            Box(R(32,605,1216,98),Alpha(ink,.91f),10);
            Text(R(56,610,1132,41),t.threat?"발소리가 멎을 때까지 스페이스 또는 마우스 오른쪽 버튼을 누르고 버티세요.":hideLight?"주위가 조용하다. 이제 불을 켜도 된다.":"0"+(t.found+1)+" / 02      "+(t.found==0?night.first:night.last)+"   ·   빛을 비추고 클릭",22,gold,true);
            Text(R(56,652,1137,38),mate.nick+"     "+assists[g.friend]+"      /      발소리가 들리면 즉시 불을 끄세요.",17,mutedInk);
            if(!hideLight&&!t.threat&&Hit(full))
            {
                int n=t.found;g.Search(book,x/12.8f,y/7.2f);
                if(t.found>n)Sfx(1);else Sfx(4);
                if(g.page!=Page.Hunt)Change();
                else {if(t.threat)Sfx(3);Save();}
            }
        }
        void Caught()
        {
            Box(full,Alpha(ink,.79f));
            Text(R(150,154,980,99),"한결아, 거기 있었네.",43,rose,true,true);
            Text(R(167,276,950,100),"세 번이나 얼굴을 들켰다. 짝이 내 손을 잡고 계단으로 달렸다.\n다시 조사하면 오늘 밤의 흔적을 챙길 수 있어요.",21,cream,false,true);
            if(Btn(R(308,427,316,67),"다시 조사하기",true)){g.StartHunt();Change();}
            if(Btn(R(645,427,316,67),"흔적 없이 탈출하기")){g.Tomorrow();Change();}
        }
    }
}
