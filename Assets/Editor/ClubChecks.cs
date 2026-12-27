using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Yeonmo;
public static class ClubChecks
{

    static Story b;
    static int checks, saves,lines;
    static void Assert(bool c,string label){checks++;if(!c)throw new Exception(label);}
    static Game RoundTrip(Game g)
    {
        saves++;
        var clone=JsonUtility.FromJson<Game>(JsonUtility.ToJson(g));
        Assert(g.page==clone.page&&g.bond.SequenceEqual(clone.bond)&&g.line==clone.line&&g.task.found==clone.task.found,"save");
        return clone;
    }
    static void Speech(Game g)
    {
        var current=g.page;
        for(int i=0;i<60&&current==g.page;i++)
        {
            var a=g.Speech(b);
            Assert(a.Length>g.line&&!string.IsNullOrEmpty(a[g.line].text),"speech");
            lines++;
            g.Advance(b);
        }
        Assert(current!=g.page,"advance");
    }
    static int fights, samples;
    static int[] wins=new int[4],actions=new int[4];
    static Game Win(Game g)
    {
        int id=g.battle.boss;
        for(int k=0;k<120&&!g.battle.Over;k++)
        {
            Battle a=g.battle;
            if(a.enemyTurn)Assert(a.Resolve(),"enemy");
            else
            {
                int[] order={0,3,4,1,2};
                bool acted=false;
                foreach(int i in order)
                {
                    if(!a.Ready(i))continue;
                    if(i==0&&a.Can(i,2)&&a.marked==0){a.Pick(i);a.Act(2);acted=true;break;}
                    if(i==3&&a.Can(i,2)){a.Pick(i);a.Act(2);acted=true;break;}
                    if(i==4&&a.Can(i,2)){a.Pick(i);a.Act(2);acted=true;break;}
                    if(i==1&&a.Can(i,3)&&!a.Broken&&a.All){a.Pick(i);a.Act(3);acted=true;break;}
                    if(i==0&&a.Can(i,3)){a.Pick(i);a.Act(3);acted=true;break;}
                }
                if(!acted){foreach(int i in new[]{3,4,1,0,2})if(a.Pick(i)){Assert(a.Act(0),"basic");acted=true;break;}}
                Assert(acted,"at least one actor");
            }
            g=RoundTrip(g);
            var z=g.battle;
            Assert(z.enemyTurn==a.enemyTurn&&a.hp.SequenceEqual(z.hp)&&a.health==z.health&&z.round==a.round&&z.used==a.used&&a.shield.SequenceEqual(z.shield)&&a.cooldown.SequenceEqual(z.cooldown)&&a.sp.SequenceEqual(z.sp),"battle save");
        }
        Assert(g.battle.Won,"fight "+id);
        actions[id]+=g.battle.round;wins[id]++;
        g.FinishBattle(b);fights++;
        return g;
    }
    static void Skills()
    {
        var a=Battle.Start(1,1);
        Assert(a.Act(3)&&a.Broken&&a.Incoming==0&&!a.Pick(1),"interrupt");
        Assert(a.Pick(0)&&a.Act(2)&&a.marked==3&&a.enemyTurn,"photo");
        Assert(!a.Act(1)&&!a.Pick(3)&&a.Resolve()&&!a.Resolve()&&a.hp.SequenceEqual(Battle.Vitality),"skip");
        Assert(a.Pick(3),"swap");
        int hp=a.health;
        Assert(a.Act(2)&&hp-a.health==48&&a.burn==2&&a.marked==2,"combo");
        Assert(a.Pick(4)&&a.Act(0)&&a.Resolve(),"hit");
        a=Battle.Start(2,2);a.hp[3]=0;Assert(a.Act(3)&&a.hp[3]==42,"revive");
        Assert(a.Pick(4)&&a.Act(2)&&a.stagger==3,"notebook");
        a=Battle.Start(3,0);Assert(a.Act(3)&&a.health==a.maximum-33,"multi");
        Assert(a.Pick(2)&&a.Act(2),"heal");
        a=Battle.Start(0,3);Assert(a.Act(3)&&a.sp[0]==4&&a.sp[3]==0,"charge");
        Assert(a.Pick(1)&&a.Act(2)&&a.Incoming==10,"reduce");
        a=Battle.Start(0,3);a.sp[4]=4;Assert(a.Pick(4)&&a.Act(3)&&a.Pick(2)&&a.Act(0)&&a.Resolve()&&a.hp.SequenceEqual(Battle.Vitality),"shield");
        var old=new Game{version=1,day=4,friend=1,page=Page.Play};
        old.Upgrade();Assert(old.page==Page.Fight&&old.battle.partner==1&&old.version==2,"legacy");
        var g=new Game{day=8,room=3,friend=-1};
        g.BeginBattle(3,true,1);
        for(int z=0;z<245&&!g.battle.Over;z++){if(g.battle.enemyTurn)g.battle.Resolve();else g.battle.Act(1);}
        Assert(g.battle.Lost,"defeat");
        g.Retry(true);Assert(!g.battle.Lost&&g.battle.assist&&g.battle.sp[4]==5,"assist");
        g.FinishBattle(b);Assert(g.day==8&&g.room==3&&g.friend==-1&&g.page==Page.Field,"safe training");
        var rnd=new System.Random(303);
        for(int id=0;id<4;id++)
        {
            int victory=0;
            for(int n=0;n<400;n++)
            {
                Battle m=Battle.Start(id,n%4);
                for(int k=0;k<250&&!m.Over;k++)
                {
                    if(m.enemyTurn)Assert(m.Resolve(),"resolve");
                    else{
                        var choices=Enumerable.Range(0,5).Where(i=>m.Ready(i)).ToArray();
                        Assert(choices.Length>0,"ready set");
                        m.Pick(choices[rnd.Next(choices.Length)]);
                        var skills=Enumerable.Range(0,4).Where(i=>m.Can(m.selected,i)).ToArray();
                        Assert(m.Act(skills[rnd.Next(skills.Length)]),"move");
                    }
                    Assert(m.sp.All(x=>x>=0&&x<=5)&&m.hp.All(x=>x>=0)&&m.health>=0&&m.health<=m.maximum,"ranges");
                }
                Assert(m.Over,"softlock");samples++;if(m.Won)victory++;
            }
            Debug.Log("Boss "+id+" random wins "+victory+"/400. Strategy wins "+wins[id]+" with "+(actions[id]/(double)wins[id])+" rounds");
        }
    }


    [MenuItem("Ocult/05  진행과 전투 자동 검사")]
    public static void VerifyRoutes()
    {
        checks=saves=lines=fights=samples=0;
        wins=new int[4];actions=new int[4];
        b=JsonUtility.FromJson<Story>(File.ReadAllText(Path.Combine(Application.streamingAssetsPath,"Story.json")));b.Check();
        for(int route=0;route<4;route++)
        {
            foreach(bool love in new[]{true,false})
            {
                var g=new Game();
                Assert(!g.Available(b,5)&&!g.Available(b,6)&&!g.Available(b,route)&&g.Available(b,4),"lock");
                for(int k=0;k<4;k++){g.Travel(k);g.PickUp();g.PickUp();Assert(g.Give(k)&&!g.Give(k)&&g.bond[k]==2,"gift");g.stamps[k]=true;}
                for(int day=0;day<10;day++)
                {
                    Assert(g.day==day&&g.page==Page.Field,"day");
                    g.Travel(g.FriendRoom(route));g.Partner(route);g=RoundTrip(g);
                    Assert(g.page==Page.Intro,"partner");
                    Speech(g);
                    if(day==4){Assert(g.page==Page.Fight,"guardian");g=Win(g);}else Assert(g.page==Page.Play,"play");var t=g.task;
                    switch(day)
                    {
                        case 0:t.choice=route%3;t.done=true;break;
                        case 1:for(int i=0;i<3;i++){t.matched[i]=true;t.score++;}t.done=t.score==3;break;
                        case 2:case 9:
                        for(int i=0;i<3;i++)
                        {
                            t.round=i;t.answered=false;
                            var q=day==2?b.sounds[i]:b.orders[i];
                            var a=day==2?q.choices:b.drinks;
                            int yes=Array.IndexOf(a,q.answer);
                            if(day==9){t.Guess(b,day,(yes+1)%4);Assert(!t.answered&&!t.done,"cafe retry");}
                            t.Guess(b,day,yes);
                        }
                        Assert(t.score==3,"correct");break;
                        case 3:t.choice=route;t.count=1+route;t.done=true;break;
                        case 4:Assert(g.page==Page.Recap,"recap");break;
                        case 5:
                        for(int i=0;i<4;i++){t.Flip(Array.IndexOf(t.cards,i));t.Flip(Array.LastIndexOf(t.cards,i));}
                        break;
                        case 6:t.PickPart(2);t.PickPart(2);Assert(t.count==1,"duplicates");t.count=0;for(int i=0;i<4;i++)t.PickPart(i);break;
                        case 7:t.score=5;t.done=true;break;
                        case 8:foreach(int i in new[]{0,0,1,1,1,2})t.Turn(i);break;
                    }
                    Assert(t.done,"mini "+day);g.Set(Page.Recap);g=RoundTrip(g);Speech(g);
                    Assert(g.page==Page.Date,"date");g.Reply(b,love);Speech(g);
                    if(g.page==Page.Shadow)
                    {
                        var n=b.nights[g.Night(b)];Speech(g);
                        Assert(g.page==Page.Hunt,"hunt");
                        for(int i=0;i<3;i++){g.Tick(b,14,false);g.Tick(b,35,false);g.Tick(b,1,false);}
                        Assert(g.page==Page.Caught,"caught");
                        g.StartHunt();g.Search(b,n.xy[0],n.xy[1]);g=RoundTrip(g);
                        Assert(g.task.threat,"ambush");g.Search(b,n.xy[2],n.xy[3]);Assert(g.task.found==1,"block");
                        g.Tick(b,.8f,true);g.Tick(b,.2f,false);Assert(g.task.dark==0&&g.task.threat,"release");
                        for(int f=0;f<72;f++)g.Tick(b,.016667f,true);
                        Assert(!g.task.threat,"survive");g.Search(b,n.xy[2],n.xy[3]);
                        if(day==2||day==7||day==9){Assert(g.page==Page.Fight,"night");g=Win(g);}Assert(g.page==Page.After,"finish");Speech(g);
                    }
                }
                Assert(g.page==Page.Choose&&g.Clues==5&&g.Marks==4&&g.bond[route]==(love?22:12),"final");
                foreach(int e in new[]{route,4,5,6}){Assert(g.Available(b,e)==(e>=4||g.bond[e]>=b.threshold),"gate");g.ending=e;g.Set(Page.Ending);Speech(g);Assert(g.page==Page.Credits,"credits");}
            }
        }
        Skills();Debug.Log(fights+" story fights; "+samples+" random fights");Debug.Log("PASS "+checks+" assertions; "+lines+" dialogue advances; "+saves+" serialized state roundtrips; 8 full story paths, each 10 days; 40 hunts plus retries; 7 distinct endings");
    }
}
