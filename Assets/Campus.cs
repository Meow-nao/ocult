using UnityEngine;

namespace Yeonmo
{
    public sealed partial class Club
    {
        // Coordinates use the original 1774 x 887 canvas, measured from the upper left.
        static readonly float[] margins={84,388,711,1035,1378,1675};
        static readonly float[] centers={236,544,882,1207,1520};
        void Figure(int id,float x,float floor,float height,Color color)
        {
            float z=height/881f,left=margins[id],width=margins[id+1]-left;
            GUI.color=color;
            var dst=R(x+(left-centers[id])*z,floor-height,width*z,887*z);
            GUI.DrawTextureWithTexCoords(dst,art["friends"],R(left/1774f,0,width/1774f,1),true);
            GUI.color=Color.white;
        }
        int previewMember=-1;
        static readonly string[] expressionNames={"기본","수줍음","놀람","공포","의심","웃음"};
        string CastName(int id)=>id==4?"한결":book.crew[id].nick;
        void CastView()
        {
            Card(R(46,36,1188,648));
            Text(R(83,60,620,48),previewMember<0?"인물첩    /    연모고 오컬트부":"인물첩    /    "+CastName(previewMember),27,cream,true);
            if(Btn(R(1071,60,125,44),"닫기",false,true,18)){modal="";return;}
            if(previewMember>=0&&Btn(R(901,60,155,44),"전체 보기",false,true,18)){previewMember=-1;return;}
            if(previewMember<0)
            {
                Text(R(592,61,456,44),"인물을 선택하면 표정 여섯 가지를 볼 수 있어요.",16,mutedInk,false,true);
                for(int i=0;i<5;i++)
                {
                    float x=194+223*i;
                    Draw(foot,R(x-85,560,170,32),Alpha(accents[i],.45f));
                    Figure(i,x,577,449,Color.white);
                    if(Hit(R(x-100,123,200,464))){previewMember=i;return;}
                }
            }
            else
            {
                Draw(foot,R(155,558,190,32),Alpha(accents[previewMember],.5f));
                Figure(previewMember,250,576,458,Color.white);
                for(int n=0;n<6;n++)
                {
                    float x=446+n%3*256,y=124+n/3*236;
                    Face(previewMember,n,R(x,y,193,193));
                    Text(R(x,y+198,193,30),expressionNames[n],16,mutedInk,false,true);
                }
            }
            for(int i=0;i<5;i++)
                if(Btn(R(96+223*i,606,196,49),CastName(i),i==previewMember,true,19,accents[i])){previewMember=i;return;}
        }
        void Dot(float x,float y,float size,Color c)
        {
            Box(R(x-size*.5f-2,y-size*.5f-2,size+4,size+4),ink,size);
            Box(R(x-size*.5f,y-size*.5f,size,size),c,size);
        }
        void Gauge(Rect r,float v,Color c)
        {
            Box(r,Alpha(Color.black,.46f),r.height/2);
            if(v>0)Box(R(r.x,r.y,Mathf.Max(2,r.width*Mathf.Clamp01(v)),r.height),c,r.height/2);
        }
        void Visit(int i)
        {
            if(g.page!=Page.Field)return;
            if(g.room!=i)g.Travel(i);
            Change();
        }
        void WalkToFriend(int i)
        {
            Visit(g.FriendRoom(i));
            activeTarget=i;goal=Approach(i);going=true;
        }
        string Occupants(int id)
        {
            if(g.day==0)return id==0?"전원":"";
            for(int i=0;i<4;i++)if(g.FriendRoom(i)==id)return Battle.Names[i];
            return "";
        }
        void FloorPlan(Rect r,int room,bool large)
        {
            var area=book.campus[room];
            Pic("fields",r,room,2,2,Tone(.67f,.83f),.008f);
            Box(r,Alpha(ink,.23f));
            for(int i=0;i<4;i++)
            {
                var obj=area.items[i];
                if(large)
                {
                    bool done=i==0&&g.gifts[room]>0||i==1&&g.stamps[room];
                    float px=r.x+obj.x*r.width/100,py=r.y+obj.y*r.height/100;
                    Box(R(px-11,py-11,22,22),done?mint:gold,11);
                    Text(R(px-11,py-12,22,23),done?"✓":i==1?"?":"+",15,ink,true,true);
                }
                if(g.FriendRoom(i)!=room)continue;
                var p=FriendPoint(i,room);
                Dot(r.x+p.x*r.width/100,r.y+p.y*r.height/100,large?12:5,accents[i]);
            }
            if(g.room==room)
            {
                float x=r.x+g.x*r.width/100,y=r.y+g.y*r.height/100;
                float glow=quiet?15:17+4*Mathf.Sin(4*tick);
                Draw(foot,R(x-glow,y-glow,glow*2,glow*2),gold);
                Dot(x,y,large?16:9,gold);
                Dot(x,y,large?6:3,cream);
            }
        }
        void MapBar()
        {
            Text(R(19,7,243,27),"DAY  "+(g.day+1).ToString("00")+"    "+DateName,15,rose,true);
            Text(R(18,34,243,41),g.lastWalk?"축제가 끝난 뒤":chapter.title,23,cream,true);
            Rect mini=R(267,11,119,67);
            Box(In(mini,-2),gold,4);
            FloorPlan(mini,g.room,false);
            if(Hit(mini)){modal="map";return;}
            Box(R(388,44,592,2),lineColor);
            for(int i=0;i<4;i++)
            {
                Rect r=R(402+i*155,12,140,64);
                bool here=i==g.room,focus=r.Contains(pointer);
                Color c=here?gold:focus?rose:lineColor;
                Box(r,c,11);Box(In(r,here?2:1),here?Hex("403349"):panel,10);
                Box(R(r.x+10,22,21,21),c,7);
                Text(R(r.x+10,20,21,24),(i+1).ToString(),14,here||focus?ink:cream,true,true);
                Text(R(r.x+39,17,66,28),book.campus[i].name,19,here?gold:cream,true);
                if(g.stamps[i])Text(R(r.x+100,16,31,27),"✓",17,mint,true,true);
                string names=Occupants(i);
                Text(R(r.x+11,45,120,25),(here?"현재  ·  ":"")+(names==""?(here?"한결":"조사 가능"):names),14,here?gold:mutedInk);
                if(Hit(r)){Visit(i);return;}
            }
            if(Btn(R(1027,15,113,57),"지도  Tab",false,true,16,gold))modal="map";
            if(Btn(R(1149,15,113,57),"메뉴  Esc",false,true,16))modal="pause";
        }
        void CampusMap()
        {
            Card(R(62,44,1156,632),ink);
            Text(R(102,64,508,52),"연모고등학교   /   교내 지도",29,cream,true);
            Text(R(620,68,406,41),"장소를 누르면 이동해요.   금색 원은 내 위치예요.",16,gold);
            if(Btn(R(1060,65,118,45),"닫기")){modal="";return;}
            Box(R(191,249,897,2),lineColor);
            Box(R(191,495,897,2),lineColor);
            Box(R(637,249,3,248),lineColor);
            Dot(638,250,7,gold);Dot(638,496,7,gold);
            for(int i=0;i<4;i++)
            {
                float x=100+i%2*566,y=133+i/2*240;
                Rect tile=R(x,y,513,220);
                Color edge=g.room==i?gold:tile.Contains(pointer)?rose:lineColor;
                Box(tile,edge,13);Box(In(tile,2),panel,11);
                FloorPlan(R(x+17,y+20,299,168),i,true);
                Text(R(x+337,y+19,160,36),book.campus[i].name+(g.room==i?"   ·   현재":""),21,g.room==i?gold:cream,true);
                string names=Occupants(i);
                Text(R(x+337,y+58,164,33),names==""?"부원 없음":names=="전원"?"부원 전원":names+" 대기 중",17,rose,true);
                Text(R(x+337,y+100,166,34),g.stamps[i]?book.campus[i].stamp+" 도장 완료":"?    도장 미발견",16,g.stamps[i]?mint:mutedInk);
                Text(R(x+337,y+131,166,34),g.gifts[i]==0?"분실물 미발견":g.gifts[i]==1?"분실물 보관 중":"분실물 전달 완료",16,mutedInk);
                Text(R(x+337,y+171,156,33),"여기로 이동   ›",18,gold,true);
                if(Hit(tile)){Visit(i);return;}
            }
            Text(R(103,614,1065,37),"1~4   빠른 이동          +   조사 가능          ?   도장 퀴즈          ✓   완료          오른쪽 명단에서 친구를 누르면 자동으로 찾아가요.",17,mutedInk);
        }
        void Roster()
        {
            Card(R(1027,90,235,558));
            Text(R(1046,103,194,34),g.lastWalk?"마지막 하굣길":"오늘의 짝",21,cream,true);
            Text(R(1046,139,205,31),g.lastWalk?"남은 도장을 모아 보세요.":"친구를 누르면 찾아가요.",15,mutedInk);
            for(int i=0;i<4;i++)
            {
                float top=186+i*74;Color c=accents[i];
                var card=R(1038,top-8,212,69);
                Box(card,card.Contains(pointer)?Hex("514260"):Hex("211D35"),9);
                Face(i,g.bond[i]>=book.threshold?1:0,R(1049,top+2,46,46));
                Text(R(1109,top-5,132,27),book.crew[i].name+"   ♥ "+g.bond[i],17,c,true);
                Text(R(1109,top+17,134,24),book.campus[g.FriendRoom(i)].name+(g.gifts[i]==1?"  ·  분실물":""),15,mutedInk);
                Gauge(R(1109,top+46,124,4),g.bond[i]/(float)book.threshold,c);
                if(Hit(card)){WalkToFriend(i);return;}
            }
            Text(R(1046,480,202,36),"도장  "+g.Marks+"/4     밤의 흔적  "+g.Clues+"/5",16,gold,true);
            if(Btn(R(1045,528,198,43),g.lastWalk?"하교하기":"활동 일지     J",g.lastWalk,true,17))
            {if(g.lastWalk)Go(Page.Choose);else modal="journal";return;}
            if(Btn(R(1045,584,198,46),"모의 전투     B",true,true,17,rose))modal="training";
        }
        void FieldMarker(int i)
        {
            var p=ScreenPoint(Point(i));
            bool done=i==4&&g.gifts[g.room]>0||i==5&&g.stamps[g.room];
            bool active=hot==i||activeTarget==i;
            float y=p.y+(quiet?0:Mathf.Sin(tick*2+i)*2.4f);
            Rect btn=R(Mathf.Clamp(p.x-55,map.x+5,map.xMax-115),y-16,110,32);
            bool bright=active||btn.Contains(pointer);
            Color c=done?mint:gold;
            Box(btn,bright?c:Alpha(ink,.88f),16);
            Box(R(btn.x+5,btn.y+5,22,22),bright?ink:c,11);
            Text(R(btn.x+5,btn.y+3,22,25),done?"✓":i==5?"?":"+",15,bright?c:ink,true,true);
            Text(R(btn.x+27,btn.y+2,79,28),TargetName(i),15,bright?ink:cream,true,true);
            if(Hit(btn)){activeTarget=i;goal=Approach(i);going=true;}
        }
    }
}
