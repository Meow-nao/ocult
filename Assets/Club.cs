using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using U=UnityEngine;
using Random=UnityEngine.Random;

namespace Yeonmo
{
    // Main Camera carries the only runtime behaviour. No browser or packages needed.
    [DisallowMultipleComponent]
    public sealed partial class Club:MonoBehaviour
    {
        public static readonly string[] files={"title","room","fields","friends","walkerMale","seorin","doyun","isol","haejun","hero","couples","gather","double","paranormal","echoSong","cinema","heart","sixth","enemies"};
        static readonly string[] portraits={"seorin","doyun","isol","haejun","hero"};
        const string Slot="ocult.beta2.slot", LegacySlot="ocult.beta1.slot", Album="ocult.beta1.gallery";
        Story book;
        Game g;
        TaskState t=>g.task;
        Chapter chapter=>book.days[g.day];
        Member mate=>book.crew[g.friend];
        Night night=>book.nights[g.Night(book)];
        bool title=true,showCG,walking,muted,quiet,dirty,hideLight;
        string modal="",error="",tip="";
        int seen,albumPreview=-1,person,objectIndex,activeTarget=-1,hot=-1,brightness=1;
        float tick,startTime,tipUntil,pulse,step,autosave,beat,lightTimer,letterTime;
        Vector2 goal,pointer;
        bool going;
        Font type;
        GUIStyle label;
        GUIContent words=new GUIContent();
        AudioSource output;
        AudioClip[] fx=new AudioClip[9];
        Texture2D beam,shade,foot;
        readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
        static readonly Color ink=Hex("151327"),panel=Hex("27233F"),lineColor=Hex("5d5275"),cream=Hex("fff1e7"),rose=Hex("ffadc5"),mutedInk=Hex("cdbfd8"),red=Hex("ff788e"),gold=Hex("f8d99f"),mint=Hex("99e2d0");
        static readonly Color[] accents={Hex("f7b4df"),Hex("abc9ff"),Hex("ffdb97"),Hex("a8e4c5"),gold,cream,red};
        static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
        static Color Alpha(Color c,float a){c.a=a;return c;}
        static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        static Rect full=>R(0,0,1280,720);
        static Rect In(Rect a,float d)=>R(a.x+d,a.y+d,a.width-2*d,a.height-2*d);
        float Scale=>Mathf.Min(Screen.width/1280f,Screen.height/720f);
        Vector2 Origin=>new Vector2((Screen.width-1280*Scale)/2,(Screen.height-720*Scale)/2);
        float Glow=>brightness==0?0.80f:brightness==1?1f:1.13f;
        Color Tone(float r=1,float b=1)=>new Color(r*Glow,(r*.89f+b*.11f)*Glow,b*Glow,1);
        float Age=>tick-startTime;
        bool Key(KeyCode k)=>Input.GetKeyDown(k);
        bool Held(KeyCode k)=>Input.GetKey(k);
        void Awake()
        {
            Application.targetFrameRate=60;
            type=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","맑은 고딕","Apple SD Gothic Neo","Noto Sans CJK KR","Noto Sans KR","Arial"},30);
            seen=PlayerPrefs.GetInt(Album,0);muted=PlayerPrefs.GetInt("club.muted")==1;quiet=PlayerPrefs.GetInt("club.quiet")==1;brightness=PlayerPrefs.GetInt("club.light",1);
            output=gameObject.AddComponent<AudioSource>();output.playOnAwake=false;output.spatialBlend=0;
            for(int i=0;i<fx.Length;i++)fx[i]=Sound(i);
            beam=Mask(256,0);shade=Mask(128,1);foot=Mask(64,2);
            LoadArt();
#if UNITY_EDITOR
            if(book!=null&&LoadPreview())return;
#endif
            Resume();
        }
        void OnDestroy()
        {
            foreach(var p in art)Destroy(p.Value);
            foreach(var c in fx)if(c!=null)Destroy(c);
            Destroy(beam);Destroy(shade);Destroy(foot);if(type!=null)Destroy(type);
        }
        void LoadArt()
        {
            string dir=Application.streamingAssetsPath;
            var fresh=new Dictionary<string,Texture2D>();
            try
            {
                var next=JsonUtility.FromJson<Story>(File.ReadAllText(Path.Combine(dir,"Story.json")));
                next.Check();
                foreach(string key in files)
                {
                    var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
                    fresh.Add(key,tex);
                    if(!ImageConversion.LoadImage(tex,File.ReadAllBytes(Path.Combine(dir,key+".png")),true))throw new Exception(key+".png");
                    tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
                }
                foreach(var p in art)Destroy(p.Value);
                art.Clear();foreach(var p in fresh)art.Add(p.Key,p.Value);
                book=next;error="";
            }
            catch(Exception ex){foreach(var p in fresh)Destroy(p.Value);error="데이터를 확인해 주세요.\n"+ex.Message;}
        }
        static Texture2D Mask(int size,int mode)
        {
            var a=new Texture2D(size,size,TextureFormat.RGBA32,false);
            var colors=new Color32[size*size];
            for(int i=0;i<colors.Length;i++)
            {
                float x=(i%size+.5f)/size,y=(i/size+.5f)/size;
                float d=2*Vector2.Distance(new Vector2(x,y),new Vector2(.5f,.5f));
                float v=mode==0?Mathf.SmoothStep(0,.95f,Mathf.InverseLerp(.09f,.44f,d)):
                    mode==1?1-Mathf.SmoothStep(0,1,x):1-Mathf.SmoothStep(0,1,d);
                colors[i]=new Color(1,1,1,v);
            }
            a.SetPixels32(colors);a.wrapMode=TextureWrapMode.Clamp;a.Apply(false,true);return a;
        }
        // Original short effects: button, shutter, heartbeat, floorboard, footsteps, paper.
        static AudioClip Sound(int i)
        {
            const int hz=22050;
            float duration=new[]{.075f,.28f,.55f,.84f,.13f,.21f,.24f,.41f,.31f}[i];
            var data=new float[(int)(duration*hz)];
            var rng=new System.Random(94+i);
            float prev=0;
            for(int j=0;j<data.Length;j++)
            {
                float x=j/(float)hz,noise=(float)rng.NextDouble()*2-1;
                prev=Mathf.Lerp(prev,noise,.23f);
                float p=i==0?Mathf.Sin(x*3400)*Mathf.Exp(-72*x)*.28f:
                  i==1?noise*(Mathf.Exp(-60*x)+Mathf.Exp(-90*Mathf.Abs(x-.12f)))*.45f:
                  i==2?Mathf.Sin(x*443)*(Mathf.Exp(-20*Mathf.Abs(x-.06f))+.63f*Mathf.Exp(-29*Mathf.Abs(x-.225f))):
                  i==3?(Mathf.Sin(x*236+x*x*45)*.37f+prev*.5f+Mathf.Sin(x*1722-x*x*328)*.12f)*Mathf.Sin(x/duration*Mathf.PI):
                  i==4?(.65f*prev+Mathf.Sin(690*x)*.29f)*Mathf.Exp(-24*x):
                  i==5?noise*Mathf.Sin(x/duration*Mathf.PI)*.12f:
                  i==6?(noise*.49f+Mathf.Sin(1390*x/(1+x*13)))*Mathf.Exp(-18*x):
                  i==7?(prev*.7f+Mathf.Sin(490*x/(1+3*x))*.64f)*Mathf.Exp(-7*x):
                  (prev*.43f+Mathf.Sin(2900*x+1500*x*x)*.35f)*Mathf.Sin(x/duration*Mathf.PI);
                data[j]=p*Mathf.Min(j/35f,1)*Mathf.Min((data.Length-j)/90f,1);
            }
            var c=AudioClip.Create("Club_"+i,data.Length,1,hz,false);c.SetData(data,0);return c;
        }
        void Sfx(int i=0){if(!muted&&output)output.PlayOneShot(fx[i],i==4?.18f:.46f);}
        void Save()
        {
#if UNITY_EDITOR
            if(testRun)return;
#endif
            if(g!=null&&!title)PlayerPrefs.SetString(Slot,JsonUtility.ToJson(g));
            PlayerPrefs.SetInt(Album,seen);PlayerPrefs.SetInt("club.muted",muted?1:0);PlayerPrefs.SetInt("club.quiet",quiet?1:0);PlayerPrefs.SetInt("club.light",brightness);
            PlayerPrefs.Save();dirty=false;autosave=tick+2;
        }
        void Resume()
        {
            string key=PlayerPrefs.HasKey(Slot)?Slot:LegacySlot;
            if(!PlayerPrefs.HasKey(key))return;
            try{
                var save=JsonUtility.FromJson<Game>(PlayerPrefs.GetString(key));
                if(save!=null&&(save.version==1||save.version==2)&&save.day>=0&&save.day<10&&save.bond.Length==4&&save.traces.Length==5&&save.task!=null){save.Upgrade();if(save.page!=Page.Fight||save.battle!=null)g=save;}
            }catch{g=null;}
        }
        void OnApplicationQuit(){Save();}
        void OnApplicationFocus(bool hasFocus)
        {
            if(!hasFocus&&g!=null&&!title){if(g.page==Page.Hunt&&modal=="")modal="pause";Save();}
        }
        void Change()
        {
            modal="";walking=going=false;activeTarget=-1;startTime=letterTime=tick;showCG=false;
            lightTimer=0;beat=0;hot=-1;ResetFX();
            if(g.page==Page.Credits)seen|=1<<g.ending;
            if(g.page==Page.Shadow||g.page==Page.Caught)Sfx(3);
            Save();
        }
        void Go(Page next){g.Set(next);Change();}
        void StartRun(){title=false;g=new Game();Change();}
        void Home(){Save();title=true;modal="";albumPreview=-1;startTime=tick;going=walking=false;}
        void Toast(string s){tip=s;tipUntil=tick+2.1f;}
        void Back()
        {
            if(albumPreview>=0){albumPreview=-1;return;}
            if(showCG){showCG=false;return;}
            if(modal!=""){modal="";return;}
            if(!title)modal="pause";else modal="exit";
        }
        void Continue()
        {
            if(g.page==Page.Credits){Go(Page.Choose);return;}
            if(g.page==Page.Play){if(t.done)Go(Page.Recap);return;}
            Line[] s=g.Speech(book);if(s.Length==0)return;
            g.line=Mathf.Clamp(g.line,0,s.Length-1);
            if(!quiet&&(tick-letterTime)*44<s[g.line].text.Length){letterTime=-999;return;}
            g.Advance(book);Change();
        }
        void Update()
        {
            float dt=Mathf.Min(Time.unscaledDeltaTime,.08f);tick+=dt;
            Vector3 m=Input.mousePosition;
            pointer=(new Vector2(m.x,Screen.height-m.y)-Origin)/Mathf.Max(.01f,Scale);
            if(Key(KeyCode.F5)&&title){LoadArt();Toast("그림과 대사를 다시 읽었어요.");return;}
            if(error!="")return;
            if(Key(KeyCode.Escape)){Back();return;}
            if(Key(KeyCode.M)){muted=!muted;Save();Toast(muted?"효과음 끔":"효과음 켬");}
            if(!title&&g.page==Page.Field&&Key(KeyCode.Tab)&&(modal==""||modal=="map")){modal=modal==""?"map":"";Sfx(5);return;}
            if(modal!=""||title)return;
            if(Key(KeyCode.J)){modal="journal";return;}
            if(dirty&&tick>autosave)Save();
            if(g.page==Page.Field)
            {
                if(Key(KeyCode.B)){modal="training";return;}
                for(int i=0;i<4;i++)if(Key((KeyCode)((int)KeyCode.Alpha1+i))){Visit(i);return;}
                Move(dt);return;
            }
            if(g.page==Page.Fight){UpdateBattle(dt);return;}
            if(g.page==Page.Hunt)
            {
                bool before=t.threat;int old=t.panic;
                hideLight=Held(KeyCode.Space)||Input.GetMouseButton(1);
                g.Tick(book,dt,hideLight);
                if(g.page!=Page.Hunt){Change();return;}
                if(before!=t.threat||old!=t.panic){Sfx(t.threat||old!=t.panic?3:5);dirty=true;}
                if((beat-=dt)<=0){Sfx(2);beat=t.threat?.48f:1.24f;}
                return;
            }
            if(g.page==Page.Play)
            {
                if(g.day==7&&!t.done&&!quiet&&t.count<7&&(lightTimer+=dt)>1.55f)
                {t.spot=(t.spot+Random.Range(1,9))%9;t.count++;lightTimer=0;}
                if(g.day==5&&t.second>=0&&(lightTimer+=dt)>.88f){t.first=t.second=-1;lightTimer=0;}
                if(g.day==0&&t.choice>=0&&!t.done&&(lightTimer+=dt)>1.32f){t.done=true;Sfx(5);Save();}
            }
            if((Key(KeyCode.Space)||Key(KeyCode.Return))&&!showCG)Continue();
        }
        void Draw(Texture2D tex,Rect r,Color c)
        {
            GUI.color=c;GUI.DrawTexture(r,tex);GUI.color=Color.white;
        }
        void Box(Rect r,Color c,float radius=0)
        {
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        }
        void Card(Rect r,Color? fill=null,float radius=14)
        {
            Box(R(r.x,r.y+5,r.width,r.height),Alpha(Color.black,.19f),radius);
            Box(r,lineColor,radius);Box(In(r,1),fill??Alpha(panel,.985f),radius-1);
        }
        void Pic(string name,Rect r,int index=0,int cols=1,int rows=1,Color? tint=null,float trim=0)
        {
            float x=index%cols/(float)cols,y=1-(index/cols+1)/(float)rows;
            float w=1f/cols,h=1f/rows;
            GUI.color=tint??Color.white;
            GUI.DrawTextureWithTexCoords(r,art[name],R(x+w*trim,y+h*trim,w*(1-2*trim),h*(1-2*trim)),true);
            GUI.color=Color.white;
        }
        void Face(int id,int expression,Rect r)
        {
            Box(In(r,-4),Alpha(accents[id],.7f),6);Box(In(r,-3),ink,5);
            Pic(portraits[id],r,Mathf.Clamp(expression,0,5),3,2,Tone(.97f,1),.005f);
        }
        void Text(Rect r,string s,int size=22,Color? c=null,bool bold=false,bool center=false)
        {
            if(string.IsNullOrEmpty(s)||Event.current.type!=EventType.Repaint)return;
            if(label==null)label=new GUIStyle(GUI.skin.label){font=type,richText=false,wordWrap=true,clipping=TextClipping.Clip,padding=new RectOffset(0,0,0,0)};
            label.normal.textColor=c??cream;label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.fontSize=size;words.text=s;
            while(label.fontSize>13&&label.CalcHeight(words,r.width)>r.height+2)label.fontSize--;
            GUI.Label(r,words,label);
        }
        bool Hit(Rect r)
        {
            Event e=Event.current;
            if(e.type!=EventType.MouseDown||e.button!=0||!r.Contains(pointer))return false;
            e.Use();Sfx();return true;
        }
        bool Btn(Rect r,string s,bool main=false,bool enabled=true,int size=20,Color? tint=null)
        {
            bool hover=enabled&&r.Contains(pointer);
            Color baseColor=tint??rose;
            if(enabled&&main)Box(R(r.x,r.y+3,r.width,r.height),Color.Lerp(baseColor,ink,.65f),10);
            Box(r,!enabled?Hex("383046"):hover?cream:main?baseColor:lineColor,10);
            if(enabled&&!main&&!hover)Box(In(r,1),Hex("302b48"),9);
            Text(In(r,4),s,size,!enabled?Hex("a898b1"):hover||main?ink:tint??cream,true,true);
            return enabled&&Hit(r);
        }
        void Motes()
        {
            if(quiet)return;
            for(int i=0;i<28;i++)
            {
                float x=Mathf.Repeat(i*167+tick*(9+i%8),1280),y=Mathf.Repeat(i*313+tick*(6+i%10),720);
                float a=.35f+.27f*Mathf.Sin(tick+i);
                Draw(foot,R(x-5,y-5,15,12),Alpha(gold,a));Box(R(x,y,2+i%3,2),Alpha(cream,a));
            }
        }
        void EndingArt(Rect target,int i)
        {
            Pic(endingKeys[i],target,0,1,1,Tone());
        }
        static readonly string[] endingKeys={"couples","echoSong","cinema","heart","gather","sixth","double"};
        void Backdrop()
        {
            if(!title&&g.page==Page.Fight)Pic("paranormal",full,new[]{0,1,3,0}[g.battle.boss],2,2,Tone(.57f,.75f),.005f);
            else if(!title&&(g.page==Page.Ending||g.page==Page.Credits))EndingArt(full,g.ending);
            else if(!title&&(g.page==Page.Shadow||g.page==Page.After||g.page==Page.Hunt||g.page==Page.Caught))
                Pic("paranormal",full,night.room,2,2,Tone(),.004f);
            else if(title||g.page==Page.Choose)Pic("title",full,0,1,1,Tone(.94f,1));
            else Pic("room",full,0,1,1,Tone(.68f,.85f));
        }
        void OnGUI()
        {
            if(Screen.width<=0||Screen.height<=0)return;
            GUI.matrix=Matrix4x4.TRS(Origin,Quaternion.identity,new Vector3(Scale,Scale,1));
            if(error!=""){Box(full,ink);Text(R(100,160,1080,280),error+"\nF5로 다시 읽기",24,rose);return;}
            bool popup=modal!="";
            if(popup&&Event.current.type!=EventType.Repaint){Popup();return;}
            if(!title&&g.page==Page.Field)Field();
            else
            {
                Backdrop();
                if(title)TitleView();
                else switch(g.page)
                {
                    case Page.Hunt:HuntView();break;
                    case Page.Fight:FightView();break;
                    case Page.Caught:Caught();break;
                    case Page.Play:Activity();break;
                    case Page.Date:DateView();break;
                    case Page.Choose:Choose();break;
                    case Page.Credits:Credits();break;
                    default:Dialogue();break;
                }
            }
            if(popup)Popup();
#if UNITY_EDITOR
            if(testRun)Text(R(856,694,406,24),"장면 테스트   /   저장하지 않음",14,gold,true,true);
#endif
            if(tick<tipUntil&&modal==""){Card(R(345,20,590,52));Text(R(355,23,570,45),tip,19,gold,true,true);}
        }
#if UNITY_EDITOR
        bool testRun;
        bool LoadPreview()
        {
            const string key="Yeonmo.ScenePreview";
            int code=UnityEditor.SessionState.GetInt(key,-1);
            if(code<0)return false;
            UnityEditor.SessionState.EraseInt(key);
            testRun=true;
            int id=code%10, index=code/10%100, screen=code/1000;
            g=new Game();title=false;
            g.day=screen==2?book.nights[index].day:screen==3?9:index;
            g.Travel(g.FriendRoom(id));
            if(screen==4){g.day=Battle.Days[index];g.friend=id;g.BeginBattle(index);}
            if(screen==1)g.Partner(id);
            if(screen==2){g.friend=id;g.Set(Page.Shadow);}
            if(screen==3){g.friend=id;g.lastWalk=true;g.ending=index;g.Set(Page.Ending);}
            Change();return true;
        }
#endif
    }
}
