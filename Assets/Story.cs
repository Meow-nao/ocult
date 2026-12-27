using System;
using System.Linq;

namespace Yeonmo
{
    [Serializable] public class Line
    {
        // 0-3 club members, 4 Hangyeol, 5 narrator, 6 echo, 7 current partner
        public int speaker, face;
        public string text;
        public Line() {}
        public Line(int who, string words, int expression=0) { speaker=who; text=words; face=expression; }
    }
    [Serializable] public class DateEvent { public string ask,heart,joke,love,fun; }
    [Serializable] public class Member
    {
        public string name,nick,role,gender,skill,skillText,line;
        public int grade;
        public string[] comments,gift;
        public DateEvent[] dates;
    }
    [Serializable] public class Chapter { public string title,day,time,note; public Line[] intro,outro; }
    [Serializable] public class Question { public string q,mark; public Line[] lines; }
    [Serializable] public class Spot { public string name,desc; public float x,y; }
    [Serializable] public class Prompt { public string q,answer,who,say; public string[] choices; }
    [Serializable] public class Fortune { public string dir,col,msg; }
    [Serializable] public class Room
    {
        public string name,quiz,stamp;
        public float[] x,y,slots;
        public Spot[] items;
        public string[] choices;
        public int solution;
    }
    [Serializable] public class Night
    {
        public int day,room;
        public string title,first,last,trace;
        public float[] xy;
        public Line[] intro,outro;
    }
    [Serializable] public class Finale { public string name,tag,end; public Line[] lines; }
    [Serializable] public class Story
    {
        public string title,subtitle;
        public int threshold;
        public float warningSeconds;
        public Member[] crew;
        public Chapter[] days;
        public Room[] campus;
        public Night[] nights;
        public Finale[] endings;
        public Question[] pencil;
        public Spot[] shots;
        public Prompt[] sounds,orders;
        public Fortune[] fortunes;
        public string[] drinks,letterParts;
        public int NightIndex(int day) => Array.FindIndex(nights,n=>n.day==day);
        public void Check()
        {
            void Need(bool ok,string name) {if(!ok)throw new FormatException(name+" 항목을 확인하세요.");}
            void CheckLines(Line[] lines,string where)
            {
                Need(lines!=null&&lines.Length>0&&lines.All(l=>l!=null&&l.speaker>=0&&l.speaker<=7&&l.face>=0&&l.face<6&&!string.IsNullOrWhiteSpace(l.text)),where);
            }
            Need(days.Length==10&&crew.Length==4&&campus.Length==4&&endings.Length==7&&nights.Length==5,"일정 / 인원 / 장소 / 결말 / 괴담");
            Need(threshold>=1&&threshold<=22&&warningSeconds>=1&&warningSeconds<=30,"난이도");
            foreach(var c in crew) Need(c.comments.Length==10&&c.dates.Length==10&&c.gift.Length==3&&c.dates.All(d=>!string.IsNullOrEmpty(d.ask)&&!string.IsNullOrEmpty(d.heart)&&!string.IsNullOrEmpty(d.joke)&&!string.IsNullOrEmpty(d.fun)&&!string.IsNullOrEmpty(d.love)),c.name);
            foreach(var d in days){CheckLines(d.intro,d.title);CheckLines(d.outro,d.title);}
            foreach(var c in campus)Need(c.items.Length==4&&c.choices.Length==3&&c.slots.Length==8&&c.solution>=0&&c.solution<3&&c.x.Length==2&&c.y.Length==2,c.name);
            Need(nights.Select(x=>x.day).Distinct().Count()==nights.Length,"괴담 날짜 중복");
            foreach(var n in nights)
            {
                Need(n.day>=0&&n.day<10&&n.room>=0&&n.room<4&&n.xy.Length==4&&n.xy.All(x=>x>=0&&x<=100),n.title);
                CheckLines(n.intro,n.title);CheckLines(n.outro,n.title);
            }
            foreach(var e in endings)CheckLines(e.lines,e.name);
            Need(shots.Length==3&&pencil.Length==3&&sounds.Length==3&&orders.Length==3&&fortunes.Length==4&&letterParts.Length==4&&drinks.Length==4,"활동");
            foreach(var p in pencil)CheckLines(p.lines,p.q);
            Need(sounds.All(s=>s.choices.Length==3&&s.choices.Contains(s.answer))&&orders.All(o=>drinks.Contains(o.answer)),"정답");
        }
    }

    public enum Page { Field, Intro, Play, Recap, Date, Reply, Shadow, Hunt, Caught, After, Choose, Ending, Credits, Fight }
    [Serializable] public class Game
    {
        public int version=2,day,room,dir,friend=-1,ending=-1,line;
        public float x=50,y=77;
        public Page page;
        public int[] bond=new int[4], gifts=new int[4];
        public bool[] stamps=new bool[4],traces=new bool[5];
        public string[] notes=new string[10];
        public bool kind,lastWalk;
        public Battle battle;
        public void BeginBattle(int boss,bool practice=false,int buddy=-1)
        {
            battle=Battle.Start(boss,buddy<0?friend:buddy,practice);
            Set(Page.Fight);
        }
        public void Retry(bool help)
        {
            if(page==Page.Fight&&battle!=null)
                battle=Battle.Start(battle.boss,battle.partner,battle.training,help);
        }
        public void FinishBattle(Story book)
        {
            if(page!=Page.Fight||battle==null)return;
            if(battle.training){Set(Page.Field);}
            else if(!battle.Won)return;
            else if(battle.boss==0){task.round=battle.round;task.done=true;Set(Page.Recap);}
            else {traces[Night(book)]=true;Set(Page.After);}
            battle=null;
        }
        public void Upgrade()
        {
            if(version==1)
            {
                if(page==Page.Play&&day==4)BeginBattle(0);
                if(day>=4&&notes!=null&&notes.Length>4&&!string.IsNullOrEmpty(notes[4]))
                    notes[4]="크림빵 수호령  ·  예전 일지";
                version=2;
            }
        }
        public TaskState task=new TaskState();
        public int Night(Story book)=>book.NightIndex(day);
        public int FriendRoom(int id)=>day==0?0:(day+id)%4;
        public int Marks=>stamps.Count(v=>v);
        public int Clues=>traces.Count(v=>v);
        public bool Available(Story book,int e)=>e<4?bond[e]>=book.threshold:e==4||e==5&&Marks==4||e==6&&Clues==5;
        public void Set(Page next){page=next;line=0;}
        public void Travel(int r){room=r;x=50;y=77;dir=0;}
        public void PickUp(){if(gifts[room]==0)gifts[room]=1;}
        public bool Give(int i)
        {
            if(gifts[i]!=1)return false;
            gifts[i]=2;bond[i]+=2;return true;
        }
        public void Partner(int i)
        {
            if(lastWalk||page!=Page.Field||FriendRoom(i)!=room)return;
            friend=i;bond[i]++;task=new TaskState();task.Reset();Set(Page.Intro);
        }
        public void Reply(Story b,bool affection)
        {
            if(page!=Page.Date)return;
            kind=affection;if(kind)bond[friend]++;
            notes[day]=b.crew[friend].nick+"  ·  "+task.Record(b,day);
            Set(Page.Reply);
        }
        public Line[] Speech(Story b)
        {
            switch(page)
            {
                case Page.Intro:return b.days[day].intro;
                case Page.Recap:
                    return day==0?b.pencil[task.choice].lines.Concat(b.days[0].outro).ToArray():b.days[day].outro;
                case Page.Reply:
                    var t=b.crew[friend].dates[day];
                    return new[]{new Line(4,kind?t.heart:t.joke,kind?1:4),new Line(friend,kind?t.love:t.fun,kind?1:(day+friend)%2==0?4:5)};
                case Page.Shadow:return b.nights[Night(b)].intro;
                case Page.After:return b.nights[Night(b)].outro;
                case Page.Ending:return b.endings[ending].lines;
            }
            return Array.Empty<Line>();
        }
        public void Advance(Story b)
        {
            var lines=Speech(b);
            if(lines.Length==0)return;
            if(++line<lines.Length)return;
            switch(page)
            {
                case Page.Intro:if(day==4)BeginBattle(0);else Set(Page.Play);break;
                case Page.Recap:Set(Page.Date);break;
                case Page.Reply:if(Night(b)>=0)Set(Page.Shadow);else Tomorrow();break;
                case Page.Shadow:StartHunt();break;
                case Page.After:Tomorrow();break;
                case Page.Ending:Set(Page.Credits);break;
            }
        }
        public void StartHunt(){task.ResetHunt();Set(Page.Hunt);}
        public void Tomorrow()
        {
            if(day==9){lastWalk=true;Set(Page.Choose);return;}
            day++;friend=-1;Travel(0);Set(Page.Field);
        }
        public void Attack()
        {
            if(page!=Page.Hunt)return;
            task.panic++;
            task.threat=false;task.dark=0;task.delay=0;task.flash=0.52f;
            if(task.panic>=3)Set(Page.Caught);
        }
        public void Search(Story b,float px,float py)
        {
            if(page!=Page.Hunt||task.threat||task.dark>0||task.flash>0)return;
            var n=b.nights[Night(b)];int j=task.found*2;
            float dx=(px-n.xy[j])*1.77778f,dy=py-n.xy[j+1];
            float radius=(friend==0?13:10)+Math.Min(task.misses,5);
            if(dx*dx+dy*dy<=radius*radius)
            {
                task.misses=0;
                if(++task.found==2)
                {
                    int enemy=Array.IndexOf(Battle.Days,day);
                    if(enemy>0)BeginBattle(enemy);
                    else {traces[Night(b)]=true;Set(Page.After);}
                }
                else task.threat=true;
            }
            else { task.misses++;task.delay+=1.25f; }
        }
        // Holding the light key during an encounter is the only way to stay hidden.
        public void Tick(Story b,float dt,bool hiding)
        {
            if(page!=Page.Hunt)return;
            if(task.flash>0){task.flash=Math.Max(0,task.flash-dt);return;}
            if(task.threat)
            {
                task.delay=0;
                if(hiding)
                {
                    task.dark+=dt;
                    if(task.dark>=1.15f){task.threat=false;task.dark=0;task.clock=0;task.evaded++;}
                }
                else
                {
                    if(task.dark>0)task.dark=0;
                    task.clock+=dt;
                    if(task.clock>=b.warningSeconds+(friend==1?1.5f:0)){task.clock=0;Attack();}
                }
            }
            else if(!hiding)
            {
                task.delay+=dt;
                if(task.delay>=8.5f+(friend==3?3:0)){task.threat=true;task.clock=0;}
            }
        }
    }

    [Serializable] public class TaskState
    {
        public int choice=-1,round,first=-1,second=-1,score,spot,count;
        public int[] cards={0,1,2,3,0,1,2,3},lockState={0,0,0},parts=new int[4];
        public bool[] matched=new bool[8];
        public bool done,answered;
        public string report="";
        public int found,panic,evaded,misses;
        public float clock,delay,dark,flash;
        public bool threat;
        public void ResetHunt(){found=panic=evaded=misses=0;delay=clock=dark=flash=0;threat=false;}
        public void Reset()
        {
            var rand=new Random();
            for(int i=7;i>0;i--){int j=rand.Next(i+1);int tmp=cards[i];cards[i]=cards[j];cards[j]=tmp;}
            spot=rand.Next(9);
        }
        public string Record(Story b,int d)
        {
            switch(d)
            {
                case 0:return b.pencil[choice].q+"  "+b.pencil[choice].mark;
                case 1:return "칠판의 달만 미해결";
                case 2:return "거꾸로 듣기 "+score+"문제 정답";
                case 3:return b.fortunes[(choice+count)%4].msg;
                case 4:return "크림빵 수호령 봉인  "+round+"라운드";
                case 5:return "타로 네 쌍, "+count+"회 시도";
                case 6:return "사라진 푸딩의 범인";
                case 7:return "도깨비불 다섯 개";
                case 8:return "양철 상자 속 매점 쿠폰";
                default:return "성불 대신 음료 세 잔";
            }
        }
        public void Flip(int i)
        {
            if(matched[i]||i==first||second>=0)return;
            if(first<0){first=i;return;}
            count++;
            if(cards[first]==cards[i])
            {
                matched[first]=matched[i]=true;first=-1;score++;done=score==4;
            }
            else second=i;
        }
        public void Guess(Story b,int day,int i)
        {
            if(answered||done)return;
            var p=day==2?b.sounds[round]:b.orders[round];
            bool right=(day==2?p.choices:b.drinks)[i]==p.answer;
            if(day==9&&!right){report="주문과 달라요. 다른 잔을 골라 주세요.";return;}
            if(right)score++;
            report=(right?"정답!  ":"정답은 "+p.answer+".  ")+(day==2?p.who+"   ":"")+p.say;
            answered=true;done=round==2;
        }
        public void PickPart(int i)
        {
            if(count>=4||Array.IndexOf(parts,i,0,count)>=0)return;
            parts[count++]=i;
            if(count==4)done=parts.SequenceEqual(new[]{0,1,2,3});
        }
        public void Turn(int i){lockState[i]=(lockState[i]+1)%4;done=lockState.SequenceEqual(new[]{2,3,1});}
    }
}
