using System;

namespace Yeonmo
{
    // State at a command boundary is all that is needed to resume, even before an enemy action.
    [Serializable] public sealed class Battle
    {
        public static readonly string[] Foes={"크림빵 수호령","목소리를 훔친 테이프","철망에 걸린 종","유리 속 한결"};
        public static readonly int[] Days={4,2,7,9};
        public static readonly int[] Vitality={56,63,59,68,74};
        public static readonly string[] Names={"서린","도윤","이솔","해준","한결"};
        public static readonly string[] Roles={"사진부원  ·  약점","녹음 담당  ·  차단","부장  ·  회복","발명가  ·  충전","기록 담당  ·  보호"};
        public static readonly string[] Calls={"거기, 웃어 봐!","잠깐. 소리 끌게.","다들 내 뒤로 와.","출력 올립니다!","일지에 적힌 대로야."};
        public static readonly int[] Thresholds={6,7,8,9};
        public static readonly int[] VitalBoss={145,178,238,304};
        static readonly int[] Power={10,11,9,13,12};
        static readonly string[] Moves={
            "빵 부스러기","크림 폭탄","설탕 회오리","매점 습격",
            "잡음","역재생","비상 방송","비명 복제",
            "철망 긁기","점호","열두 번째 종","무단 결석",
            "반사광","이름 지우기","단체 사진","네 차례야"
        };
        public int boss,partner,round=1,health,maximum,selected,used,stagger,marked,silenced,burn;
        public int target,pattern,power;
        public bool training,assist,enemyTurn,rage;
        public int[] hp=new int[5],sp=new int[5],shield=new int[5],cooldown=new int[10];
        public string log="",last="";
        public bool Won=>health<=0;
        public bool Lost=>Alive==0;
        public bool Over=>Won||Lost;
        public int Alive {get{int n=0;foreach(int v in hp)if(v>0)n++;return n;}}
        public int Limit=>Thresholds[boss];
        public bool Broken=>stagger>=Limit;
        public bool All=>pattern==2||pattern==3&&boss>=2;
        public string MoveName=>Moves[boss*4+pattern];
        public string TargetName=>All?"전원":Names[target];
        public int Incoming=>Broken?0:silenced>0?(power+1)/2:power;
        public static Battle Start(int id,int buddy,bool practice=false,bool help=false)
        {
            var b=new Battle{boss=id,partner=buddy,training=practice,assist=help,selected=buddy};
            b.maximum=b.health=VitalBoss[id];
            for(int i=0;i<5;i++){b.hp[i]=Vitality[i];b.sp[i]=help?5:i==buddy?3:2;}
            b.Intent();
            b.log="한 라운드에 두 명이 한 번씩 행동해요. 균열을 채우면 적의 다음 행동을 막아요.";
            return b;
        }
        public string Skill(int i,int k)
        {
            if(k==0)return "일반 공격";
            if(k==1)return "방어";
            switch(i)
            {
                case 0:return k==2?"심령 셔터":"세 컷 연사";
                case 1:return k==2?"역위상":"무음 구간";
                case 2:return k==2?"평안 부적":"혼 부르기";
                case 3:return k==2?"과전류":"보조 배터리";
                default:return k==2?"붉은 밑줄":"결계 노트";
            }
        }
        public string Description(int i,int k)
        {
            if(k==0)return "피해 "+Power[i]+"   균열 +1";
            if(k==1)return "자신 보호막 45";
            switch(i)
            {
                case 0:return k==2?"피해 13 · 약점 3회 (+50%)":"3연타 33 · 약점 시 45";
                case 1:return k==2?"피해 16 · 적 위력 ½":"피해 10 · 즉시 행동 차단";
                case 2:return k==2?"전원 체력 +17":"1명 소생 또는 42 회복";
                case 3:return k==2?"피해 32 · 감전 6씩 2회":"동료 기력 +2 · 피해 12";
                default:return k==2?"피해 20 · 균열 +3":"전원 보호막 22";
            }
        }
        public int Cost(int k)=>k<2?0:k;
        public int Wait(int i,int k)=>k<2?0:cooldown[i*2+k-2];
        public bool Ready(int i)=>i>=0&&i<5&&!Over&&!enemyTurn&&hp[i]>0&&(used&(1<<i))==0;
        public bool Can(int i,int k)=>k>=0&&k<=3&&Ready(i)&&sp[i]>=Cost(k)&&Wait(i,k)==0;
        public int Next(int i,int direction=1)
        {
            for(int j=1;j<=5;j++){int n=(i+j*direction+5)%5;if(Ready(n))return n;}
            return i;
        }
        public bool Pick(int i){if(!Ready(i))return false;selected=i;return true;}
        void Note(string text){last=log;log=text;}
        void Charge(int i,int v){sp[i]=Math.Min(5,sp[i]+v);}
        void Heal(int i,int v){hp[i]=Math.Min(Vitality[i],hp[i]+v);}
        int Weakest(bool dead)
        {
            int best=-1;
            for(int i=0;i<5;i++)if((hp[i]>0||dead)&&(best<0||hp[i]*Vitality[best]<hp[best]*Vitality[i]))best=i;
            return best;
        }
        void Intent()
        {
            pattern=new[]{0,2,1,3}[(round-1)%4];
            if(boss==2&&round>1)pattern=new[]{0,1,3,2}[(round-1)%4];
            if(boss==3&&round>=2)pattern=new[]{1,2,0,3}[(round-2)%4];
            target=(boss+round*2+partner)%5;
            if(hp[target]==0||pattern==1)target=Weakest(false);
            int raw=(All?new[]{9,12,14,16}[boss]:new[]{20,24,29,33}[boss])+
                (pattern==1?13:pattern==3?6:0)+(rage?5:0)+Math.Max(0,round-8)*3;
            power=assist?(raw+1)/2:raw;
        }
        public bool Act(int k)
        {
            int i=selected;
            if(!Can(i,k))return false;
            used|=1<<i;
            sp[i]-=Cost(k);
            if(k>=2)cooldown[i*2+k-2]=k==2?2:3;
            int strike=0,crack=0;
            string result="";
            if(k==0){strike=Power[i];crack=1;Charge(i,1);}
            else if(k==1){shield[i]+=45;Charge(i,2);result="방어 +45";}
            else if(i==0)
            {
                if(k==2){strike=13;crack=1;result="약점 3회";}
                else{strike=marked>0?30:33;crack=2;result="3연타";}
            }
            else if(i==1)
            {
                if(k==2){strike=16;silenced=1;crack=2;result="적 위력 절반";}
                else{strike=10;crack=Limit;result="행동 차단";}
            }
            else if(i==2)
            {
                if(k==2){for(int n=0;n<5;n++)if(hp[n]>0)Heal(n,17);result="전원 회복 +17";}
                else{int n=Weakest(true);result=Names[n]+(hp[n]==0?" 소생":" 회복")+" +42";Heal(n,42);}
            }
            else if(i==3)
            {
                if(k==2){strike=32;burn=2;crack=1;result="감전 2회";}
                else{strike=12;crack=1;for(int n=0;n<5;n++)if(n!=i&&hp[n]>0)Charge(n,2);result="동료 기력 +2";}
            }
            else if(k==2){strike=20;crack=3;}
            else{for(int n=0;n<5;n++)if(hp[n]>0)shield[n]+=22;result="전원 보호 +22";}
            if(strike>0)
            {
                if(marked>0){strike+=strike/2;marked--;}
                if(i==0&&k==2)marked=3;
                health=Math.Max(0,health-strike);
                stagger=Math.Min(Limit,stagger+crack);
                result="피해 "+strike+"   "+result;
            }
            Note(Names[i]+"  ·  "+Skill(i,k)+"     "+result);
            if(!Won)
            {
                int after=Next(i);
                enemyTurn=used!=(1<<i)||!Ready(after);
                if(!enemyTurn)selected=after;
            }
            return true;
        }
        public bool Resolve()
        {
            if(!enemyTurn||Over)return false;
            string report="";
            if(burn>0){health=Math.Max(0,health-6);burn--;report="감전 -6    ";}
            if(Won){Note(report+"마지막 불꽃이 꺼졌다.");enemyTurn=false;return true;}
            if(Broken){stagger=0;report+="균열 완성!  "+MoveName+" 차단";}
            else
            {
                int damage=0;
                for(int n=0;n<5;n++)
                {
                    if(hp[n]<=0||(!All&&n!=target))continue;
                    int hit=Math.Min(hp[n],Math.Max(0,Incoming-shield[n]));
                    damage+=hit;hp[n]-=hit;
                    if(hit>0&&boss==1&&pattern==2)sp[n]=Math.Max(0,sp[n]-1);
                }
                report+=MoveName+"   ·   "+TargetName+(damage==0?" 방어 성공":" 피해 합계 "+damage);
                if(boss==1&&pattern==2&&damage>0)report+="  ·  기력 -1";
                if(boss==3&&pattern==1&&damage>0){health=Math.Min(maximum,health+12);report+="  ·  흡수 +12";}
            }
            if(!rage&&health*2<=maximum){rage=true;report+="     /     폭주!";}
            Array.Clear(shield,0,shield.Length);
            for(int i=0;i<10;i++)if(cooldown[i]>0)cooldown[i]--;
            silenced=used=0;enemyTurn=false;
            Note(report);
            if(!Lost)
            {
                round++;
                selected=Ready(4)?4:Next(4);
                Intent();
            }
            return true;
        }
    }
}

