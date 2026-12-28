using UnityEngine;

namespace Yeonmo
{
    public sealed partial class Club
    {
        Battle battle=>g.battle;
        int drillPartner,fxActor=-1,fxKind,foeHit;
        float fxLeft,fxLength;
        readonly int[] hpDiff=new int[5];
        readonly int[] lineup={4,0,1,2,3};
        static readonly string[] foreshadow={
            "내 빵이야. 내 거라고.","이 목소리도 네 거였지?",
            "결석 한 명. 다 같이 남아.","너보다 내가 더 너 같지 않아?"
        };
        void ResetFX()
        {
            fxActor=-1;fxLeft=0;fxLength=1;foeHit=0;
            System.Array.Clear(hpDiff,0,5);
        }
        void Training()
        {
            Card(R(60,52,1160,612),ink);
            Text(R(100,76,730,51),"모의 전투    /    괴담 기록실",31,cream,true);
            Text(R(101,131,955,37),"상대를 눌러 시작하세요. 날짜와 호감도는 그대로예요.  첫 짝은 기력 1을 더 받고 시작해요.",18,mutedInk);
            if(Btn(R(1061,79,120,45),"닫기")){modal="";return;}
            for(int i=0;i<4;i++)
            {
                float x=99+i*274;Rect tile=R(x,193,257,304);
                bool over=tile.Contains(pointer);
                Box(tile,over?gold:lineColor,12);Box(In(tile,2),panel,10);
                Draw(foot,R(x+4,197,249,226),Alpha(accents[i],.34f));
                Pic("enemies",R(x+24,204,209,209),i,2,2,null,.004f);
                Text(R(x+13,416,230,32),Battle.Foes[i],20,over?gold:cream,true,true);
                Text(R(x+12,450,232,32),"체력 "+Battle.VitalBoss[i]+"     균열 "+Battle.Thresholds[i],15,mutedInk,true,true);
                if(Hit(tile)){g.BeginBattle(i,true,drillPartner);Change();Sfx(3);return;}
            }
            Text(R(103,534,159,66),"시작할 짝",20,gold,true);
            for(int i=0;i<4;i++)
            {
                float x=266+i*226;
                if(Btn(R(x,535,208,61),Battle.Names[i]+"   ·   "+book.crew[i].skill,drillPartner==i,true,17,accents[i]))drillPartner=i;
            }
            Text(R(104,608,998,32),"다섯 명 모두 참전합니다.  전투 중에 도움말을 열면 각자의 기술과 조합을 볼 수 있어요.",16,mutedInk);
        }
        void BattleHelp()
        {
            Card(R(123,42,1034,635),ink);
            Text(R(166,65,666,52),"괴담 봉인법",31,gold,true);
            if(Btn(R(986,68,129,46),"닫기")){modal="";return;}
            Text(R(166,126,944,80),"매 라운드 두 명이 한 번씩 행동하고 적이 반격해요. 남은 한 명도 혼자 싸울 수 있어요. 공격과 방어로 기력을 모으세요. 보호막과 위력 감소는 이번 적 행동까지 유지돼요.",19,cream);
            Text(R(166,211,944,55),"균열이 차면 적의 다음 행동을 차단해요. 체력 절반 이하로 몰아붙이면 적이 폭주하고, 9라운드부터는 매번 더 강해져요.",18,rose,true);
            for(int k=0;k<5;k++)
            {
                int i=lineup[k];float y=294+k*59;
                Face(i,0,R(170,y,43,43));
                Text(R(234,y-3,83,46),Battle.Names[i],20,accents[i],true);
                for(int a=2;a<=3;a++)
                {
                    float x=326+(a-2)*393;
                    Text(R(x,y-6,374,27),battle.Skill(i,a)+"   ·   기력 "+a,17,accents[i],true);
                    Text(R(x,y+18,377,28),battle.Description(i,a),16,cream);
                }
            }
            Text(R(167,596,927,53),"약점에는 연사를, 전체 공격에는 결계 노트를 써 보세요. 혼 부르기는 쓰러진 친구를 먼저, 그다음 체력 비율이 가장 낮은 친구를 도와요.",16,mutedInk);
        }
        void SelectUnit(int i)
        {
            if(fxLeft>0||!battle.Pick(i))return;
            Save();
        }
        void Execute(int action)
        {
            Battle b=battle;
            if(fxLeft>0||b.Over)return;
            int actor=action<0?5:b.selected;
            int old=b.health;
            var before=(int[])b.hp.Clone();
            bool blocked=b.Broken;
            if(!(action<0?b.Resolve():b.Act(action)))return;
            for(int i=0;i<5;i++)hpDiff[i]=b.hp[i]-before[i];
            foeHit=old-b.health;
            fxLeft=fxLength=quiet?.14f:action<0?.85f:action>=2?.68f:.46f;
            fxKind=action;fxActor=actor;
            Sfx(actor==5?(blocked?8:7):action==1||foeHit==0?8:actor==0&&action>1?1:6);
            Save();
        }
        void EndEncounter(){g.FinishBattle(book);Change();}
        void UpdateBattle(float dt)
        {
            Battle b=battle;
            if(fxLeft>0){fxLeft=Mathf.Max(0,fxLeft-dt);return;}
            if(b.Over)
            {
                if(Key(KeyCode.Return)&&b.Won)EndEncounter();
                return;
            }
            if(b.enemyTurn){Execute(-1);return;}
            if(Key(KeyCode.Q)||Key(KeyCode.E))
            {SelectUnit(b.Next(b.selected,Key(KeyCode.Q)?-1:1));Sfx();return;}
            for(int k=0;k<4;k++)if(Key((KeyCode)((int)KeyCode.Alpha1+k)))
            {
                if(b.Can(b.selected,k))Execute(k);
                else Toast(b.Wait(b.selected,k)>0?"기술을 다시 쓰려면 더 기다려야 해요.":"기력이 부족해요. 공격이나 방어로 모으세요.");
                return;
            }
        }
        void FightView()
        {
            var b=battle;
            Box(full,Alpha(ink,b.rage?.18f:.24f));
            if(b.rage)Box(full,Alpha(Hex("8C144D"),.13f));
            Draw(shade,R(0,0,660,470),Alpha(ink,.53f));Motes();
            bool locked=b.Over||b.enemyTurn||fxLeft>0;
            float u=quiet||fxLeft<=0?1:1-fxLeft/fxLength;
            float swing=quiet||fxLeft<=0?0:Mathf.Sin(u*Mathf.PI);
            // Keep the enemy's next intention visible while planning both commands.
            Box(R(0,0,1280,99),Alpha(ink,.96f));
            Box(R(0,98,1280,1),lineColor);
            Text(R(24,10,250,30),(b.training?"모의 전투":"괴담 봉인")+(b.assist?"  ·  도움 모드":""),17,gold,true);
            Text(R(22,40,261,46),"ROUND  "+b.round.ToString("00"),29,cream,true);
            Text(R(245,11,349,36),Battle.Foes[b.boss]+(b.rage?"   ·   폭주":""),22,b.rage?red:cream,true);
            Text(R(594,12,123,33),b.health+" / "+b.maximum,18,rose,true,true);
            Gauge(R(246,51,454,9),b.health/(float)b.maximum,red);
            Text(R(245,63,110,27),"균열  "+b.stagger+" / "+b.Limit,15,gold,true);
            float w=345f/b.Limit;
            for(int k=0;k<b.Limit;k++)Box(R(356+k*w,75,w-4,5),k<b.stagger?gold:lineColor,2);
            Box(R(726,13,315,73),b.Broken?Hex("213e43"):Hex("422539"),12);
            string extra=b.boss==1&&b.pattern==2?"  ·  기력 -1":b.boss==3&&b.pattern==1?"  ·  흡수":"";
            Text(R(743,18,285,29),"예고   /   "+b.MoveName+extra,16,b.Broken?mint:rose,true);
            Text(R(742,45,280,35),b.Broken?"차단 성공":b.TargetName+"   ·   피해 "+b.Incoming+(b.silenced>0?"   (감소)":""),20,cream,true);
            if(Btn(R(1059,24,92,50),"도움말",false,true,16))modal="battleHelp";
            if(Btn(R(1161,24,99,50),b.training?"연습 끝":"메뉴",false,true,16))
            {if(b.training){EndEncounter();return;}modal="pause";}
            // Floating ghost and two staggered ranks of club members.
            float move=fxActor==5?-swing*114:foeHit>0?Mathf.Sin(u*33)*swing*11:0;
            float ex=982+move,ey=240+(quiet?0:Mathf.Sin(3*tick)*6);
            Draw(foot,R(779,338,412,55),Alpha(ink,.86f));
            Draw(foot,R(ex-196,ey-159,392,318),Alpha(b.Broken?mint:b.rage?red:rose,.43f));
            Pic("enemies",R(ex-136,ey-136,272,272),b.boss,2,2,b.Broken?Hex("a5bdcf"):Color.white,.004f);
            if(b.marked>0||b.burn>0)
            {
                Box(R(1086,105,173,37),Alpha(ink,.94f),12);
                Text(R(1087,105,171,37),(b.marked>0?"약점 "+b.marked+"  ":"")+(b.burn>0?"감전 "+b.burn:""),17,gold,true,true);
            }
            if(Age<3&&fxActor==-1&&!quiet)
            {
                Box(R(525,114,322,41),Alpha(ink,.94f),20);
                Text(R(530,115,312,38),foreshadow[b.boss],17,rose,true,true);
            }
            for(int j=0;j<5;j++)
            {
                int i=j==0?2:j==1?1:j==2?0:j==3?3:4;
                float x=j<2?211+j*244:90+(j-2)*244;
                float y=j<2?297:371,h=j<2?188:216;
                bool acting=fxActor==i;
                float dx=acting?swing*102:hpDiff[i]<0?-swing*27:0;
                float dy=acting?-swing*(j<2?7:26):quiet||b.hp[i]<=0?0:Mathf.Sin(3*tick+i)*2;
                bool active=!locked&&b.selected==i,threat=!b.Broken&&!b.Over&&b.hp[i]>0&&(b.All||b.target==i);
                Draw(foot,R(x-54,y-12,108,26),active?gold:threat?red:ink);
                if(active)Box(R(x-31,y-1,62,4),gold,2);
                if(b.hp[i]>0)
                {
                    if(b.shield[i]>0)Draw(foot,R(x-74,y-h-10,148,h+22),mint);
                    Figure(i,x+dx,y+dy,h,b.Ready(i)||acting?Color.white:Hex("b1a7c4"));
                    if(threat)Text(R(x+44,y-h+7,31,35),"!",27,red,true,true);
                }
                else Text(R(x-39,y-54,78,36),"기절",17,rose,true,true);
                if(!locked&&b.Ready(i)&&Hit(R(x-47,y-h,94,h))){SelectUnit(i);return;}
                if(fxLeft>0&&hpDiff[i]!=0)
                {
                    if(hpDiff[i]<0&&!quiet)Slash(x,y-h*.46f,u,red,.35f);
                    Floating(x,y-h*.67f-43*u,hpDiff[i]);
                }
                if(!quiet&&fxLeft>0&&fxKind>=2&&b.hp[i]>0&&(fxActor==2||fxActor==4&&fxKind==3))
                    Ward(x,y-h*.48f,u,fxActor==2?mint:gold);
            }
            if(!quiet&&fxLeft>0&&fxActor>=0&&fxActor<5&&fxKind>=2)
            {
                Box(R(515,114,309,41),Alpha(ink,.9f),19);
                Text(R(518,114,303,41),Battle.Calls[fxActor],18,accents[fxActor],true,true);
                SkillFx(ex,ey,u);
            }
            if(fxLeft>0&&foeHit!=0)
            {
                if(!quiet&&foeHit>0&&(fxKind<2||fxActor==4))Slash(ex,ey,u,accents[fxActor<=4?fxActor:6]);
                Floating(ex+66,ey-55-54*u,-foeHit);
            }
            Box(R(0,386,1280,334),Alpha(ink,.975f));
            Box(R(0,386,1280,1),lineColor);
            Text(R(25,393,247,37),b.Over?"전투 종료":b.enemyTurn?"괴담의 차례":b.used==0?"행동  1 / 2":"행동  2 / 2",19,gold,true);
            Text(R(229,393,1027,38),b.log,18,cream,true);
            Text(R(230,428,1015,23),b.last,14,mutedInk);
            for(int j=0;j<5;j++)
            {
                int i=lineup[j];
                float x=22+249*j;
                bool current=b.selected==i&&!b.enemyTurn,ready=b.Ready(i);
                var cell=R(x,462,238,91);
                var color=accents[i];
                Box(cell,current?color:ready&&cell.Contains(pointer)?cream:lineColor,10);
                Box(In(cell,current?2:1),current?Hex("413654"):ready?panel:Hex("211e31"),9);
                int face=b.hp[i]==0?3:b.Won?5:hpDiff[i]<0&&fxLeft>0?2:current?4:0;
                Face(i,face,R(x+12,478,58,58));
                string status=b.hp[i]==0?"기절":b.shield[i]>0?"보호 "+b.shield[i]:!ready?"행동 끝":i==b.partner?"오늘의 짝":"";
                Text(R(x+84,465,58,30),Battle.Names[i],18,color,true);
                Text(R(x+147,468,83,26),status,14,b.shield[i]>0?mint:mutedInk,true);
                Text(R(x+84,493,131,22),"HP  "+b.hp[i]+" / "+Battle.Vitality[i],14,cream,true);
                Gauge(R(x+84,519,139,5),b.hp[i]/(float)Battle.Vitality[i],b.hp[i]<20?red:mint);
                for(int k=0;k<5;k++)Box(R(x+84+29*k,533,23,6),k<b.sp[i]?gold:lineColor,3);
                if(!locked&&ready&&Hit(cell)){SelectUnit(i);return;}
            }
            int actor=b.selected;
            Text(R(23,568,206,32),Battle.Names[actor]+"   /   기력 "+b.sp[actor],21,accents[actor],true);
            Text(R(24,603,206,27),Battle.Roles[actor],16,cream);
            Text(R(24,641,209,24),"Q · E   부원 선택",15,mutedInk);
            Text(R(24,668,209,24),"1~4    행동 선택",15,mutedInk);
            for(int k=0;k<4;k++)
            {
                float x=234+257*k;
                var slot=R(x,570,246,120);
                bool live=b.Can(actor,k)&&!locked;
                int wait=b.Wait(actor,k);
                Color col=k<2?cream:accents[actor];
                Box(slot,live&&slot.Contains(pointer)?cream:live&&k>=2?col:lineColor,11);
                Box(In(slot,live&&slot.Contains(pointer)?3:1),live?k<2?panel:Hex("443654"):Hex("241f33"),10);
                Text(R(x+14,577,219,32),(k+1)+"   "+b.Skill(actor,k),19,live?col:mutedInk,true);
                Text(R(x+15,615,218,28),b.Description(actor,k),16,live?cream:mutedInk);
                string cost=wait>0?wait+"라운드 대기":k<2?"기력 +"+(k+1):"기력 -"+k+(b.sp[actor]<k?"   ·   부족":"");
                Text(R(x+15,649,216,28),cost,15,wait>0||b.sp[actor]<b.Cost(k)?rose:gold,true);
                if(live&&Hit(slot)){Execute(k);return;}
            }
            if(b.Over&&fxLeft<=0)ResultView();
        }
        void Ward(float x,float y,float u,Color c)
        {
            float t=Mathf.Sin(u*Mathf.PI);
            for(int j=0;j<12;j++)
            {
                float a=j*Mathf.PI/6+u*2;
                float cx=x+Mathf.Cos(a)*(41+25*u),cy=y+Mathf.Sin(a)*(43+24*u)-23*u;
                Draw(foot,R(cx-14,cy-14,28,28),Alpha(c,t));
                Box(R(cx-1,cy-6,2,12),Alpha(cream,t));
                Box(R(cx-4,cy-1,8,2),Alpha(cream,t));
            }
        }
        void SkillFx(float x,float y,float u)
        {
            float t=Mathf.Sin(u*Mathf.PI);
            Color c=Alpha(accents[fxActor],t);
            if(fxActor==0)
            {
                float flash=fxKind==3?Mathf.Abs(Mathf.Sin(u*3*Mathf.PI)):t;
                Draw(foot,R(x-180,y-150,360,300),Alpha(cream,flash*.83f));
                for(int a=-1;a<=1;a+=2)for(int k=-1;k<=1;k+=2)
                {
                    float px=x+a*(120-41*u),py=y+k*(110-41*u);
                    Box(R(px-(a>0?36:0),py,39,4),c,2);Box(R(px,py-(k>0?36:0),4,39),c,2);
                }
            }
            else if(fxActor==1)
            {
                for(int k=0;k<46;k++)
                {
                    float h=4+Mathf.Abs(Mathf.Sin(u*18+k*.43f))*(k%4+1)*18*t;
                    Box(R(x-180+k*8,y-h/2,5,h),c,3);
                }
            }
            else if(fxActor==3)
            {
                for(int j=-1;j<=1;j++)
                {
                    for(int k=0;k<84;k++)
                    {
                        float px=x+47*j+(k-41)*.76f+(k%17)*2+Mathf.Cos(u*22+k*.34f)*7;
                        Box(R(px,y-129+k*3,9,6),c,3);
                        Box(R(px+2,y-129+k*3,4,5),Alpha(cream,t),2);
                    }
                }
            }
        }
        void Slash(float x,float y,float t01,Color c,float scale=1)
        {
            var old=GUI.matrix;
            float a=Mathf.Sin(Mathf.PI*t01)*scale;
            Draw(foot,R(x-130*scale,y-130*scale,260*scale,260*scale),Alpha(c,.65f*a));
            for(int k=0;k<3;k++)
            {
                float oy=y+23*(k-1);
                GUIUtility.RotateAroundPivot(k==2?32:-39,new Vector2(x,oy));
                Box(R(x-a*157,oy-3,314*a,7),Alpha(c,.7f*a),4);
                Box(R(x-a*144,oy-1,288*a,2),Alpha(cream,a));
                GUI.matrix=old;
            }
        }
        void Floating(float x,float y,int delta)
        {
            string n=(delta>0?"+":"")+delta;
            Text(R(x-58,y+3,120,50),n,34,ink,true,true);
            Text(R(x-60,y,120,50),n,34,delta>0?mint:rose,true,true);
        }
        void ResultView()
        {
            var b=battle;
            Box(full,Alpha(ink,.72f));Card(R(281,148,718,415));
            Face(b.partner,b.Won?5:3,R(319,193,172,172));
            Text(R(529,187,414,59),b.Won?"봉인 성공":"다시 모이자",36,b.Won?gold:rose,true);
            Text(R(529,254,427,50),Battle.Foes[b.boss]+"    ·    "+b.round+"라운드",20,cream,true);
            Text(R(529,304,420,95),b.Won?(b.training?"연습을 마쳤어요. 오늘의 활동을 계속할 수 있어요.":b.boss==0?"이제야 크림빵을 나눠 먹을 수 있겠다.":"괴담이 흔적으로 변해 일지에 남았다."):"기력이 모자라면 방어로 채워 봐요. 도움 모드에서는 기력이 가득 차고 적이 주는 피해가 절반이 돼요.",18,mutedInk);
            if(b.Won)
            {
                if(Btn(R(320,447,640,65),b.training?"학교로 돌아가기":"이어서 보기     ↵",true))EndEncounter();
            }
            else
            {
                if(Btn(R(320,447,308,65),"다시 도전")){g.Retry(false);Change();}
                else if(Btn(R(651,447,310,65),"도움 모드로 도전",true)){g.Retry(true);Change();}
            }
        }
    }
}
