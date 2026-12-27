using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using Yeonmo;

public class ClubStudio:EditorWindow
{
    const string Scene="Assets/Club.unity";
    static string FileName=>Path.Combine(Application.streamingAssetsPath,"Story.json");
    static string Backup=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"UserSettings","Story.before-edit.json");
    static string[] Faces={"기본","수줍음","놀람","공포","장난 / 의심","웃음"};
    static string[] Names={"서린","도윤","이솔","해준","한결","서술","목소리","오늘의 짝"};
    static string[] Pages={"활동 대사","짝 이벤트","밤 조사","엔딩","규칙과 그림"};
    int tab,day,who,end,night,test,foe;
    Story book;
    string loaded,info;
    Vector2 scroll;
    [MenuItem("Ocult/01  시작 씬 열기")]
    public static void OpenScene()
    {
        if(!EditorApplication.isPlaying&&EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(Scene);
    }
    // Entry point used by PlayBeta.cmd on a fresh editor launch.
    public static void PlayBeta()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        Verify();
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(Scene);
        EditorApplication.isPlaying=true;
    }
    [MenuItem("Ocult/02  대사와 표정 편집")]
    static void Edit(){var w=GetWindow<ClubStudio>("오컬트부 일지");w.minSize=new Vector2(600,450);w.Show();}
    void OnEnable(){Read();}
    static Story Decode(string json)
    {
        var b=JsonUtility.FromJson<Story>(json);b.Check();return b;
    }
    void Read()
    {
        try{string s=File.ReadAllText(FileName);book=Decode(s);loaded=s;info="파일을 읽었습니다.";}
        catch(Exception ex){info=ex.Message;}
    }
    void Write()
    {
        try
        {
            if(File.ReadAllText(FileName)!=loaded)throw new IOException("다른 편집기가 파일을 바꿨습니다. 먼저 다시 읽어 주세요.");
            string next=JsonUtility.ToJson(book,true);
            Decode(next);
            Directory.CreateDirectory(Path.GetDirectoryName(Backup));
            File.WriteAllText(Backup,loaded);
            File.WriteAllText(FileName,next);loaded=next;AssetDatabase.Refresh();info="저장했습니다. 게임 첫 화면에서 F5로 반영하세요.";
        }catch(Exception ex){info=ex.Message;}
    }
    static void Speak(string heading,Line[] items)
    {
        GUILayout.Space(10);
        EditorGUILayout.LabelField(heading,EditorStyles.boldLabel);
        for(int i=0;i<items.Length;i++)
        {
            Line l=items[i];EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label((i+1).ToString("00"),GUILayout.Width(32));
            l.speaker=EditorGUILayout.Popup(l.speaker,Names,GUILayout.Width(115));
            l.face=EditorGUILayout.Popup(l.face,Faces,GUILayout.Width(150));
            EditorGUILayout.EndHorizontal();
            l.text=EditorGUILayout.TextArea(l.text??"",GUILayout.MinHeight(38));
            EditorGUILayout.EndVertical();
        }
    }
    static string Field(string title,string value)
    {
        EditorGUILayout.LabelField(title);return EditorGUILayout.TextArea(value??"",GUILayout.MinHeight(35));
    }
    void OnGUI()
    {
        GUILayout.Space(10);
        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("파일 다시 읽기")&&EditorUtility.DisplayDialog("다시 읽기","편집 중인 변경 내용을 버리고 파일을 다시 읽을까요?","다시 읽기","취소"))Read();
        if(GUILayout.Button("저장하기")&&book!=null)Write();
        if(GUILayout.Button("이전 저장본 복구")&&File.Exists(Backup)&&EditorUtility.DisplayDialog("복구","바로 전 파일을 편집창에 불러옵니다. 저장해야 적용됩니다.","복구","취소"))
        {
            try{book=Decode(File.ReadAllText(Backup));info="이전 버전을 불러왔습니다. 저장하기를 눌러 적용하세요.";}catch(Exception ex){info=ex.Message;}
        }
        if(GUILayout.Button("소재 폴더"))EditorUtility.RevealInFinder(FileName);
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.HelpBox(info??"",MessageType.Info);if(book==null)return;
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("저장하지 않는 장면 테스트",EditorStyles.boldLabel);
        test=GUILayout.Toolbar(test,new[]{"학교","활동 대사","밤 조사","엔딩","전투"});
        EditorGUILayout.BeginHorizontal();
        if(test<=1)day=EditorGUILayout.IntSlider(day+1,1,10)-1;
        if(test==2)night=EditorGUILayout.IntSlider(night+1,1,5)-1;
        if(test==3)end=EditorGUILayout.IntSlider(end+1,1,7)-1;
        if(test==4)foe=EditorGUILayout.IntSlider(foe+1,1,4)-1;
        GUILayout.Label(test==4?Battle.Foes[foe]:test==2?book.nights[night].title:test==3?book.endings[end].name:book.days[day].title,GUILayout.Width(160));
        if(test!=3)who=EditorGUILayout.Popup(who,new[]{"서린","도윤","이솔","해준"},GUILayout.Width(80));
        using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            if(GUILayout.Button("저장한 장면 실행",GUILayout.Width(142)))PlayTest();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
        int choice=GUILayout.Toolbar(tab,Pages);
        if(tab!=choice){tab=choice;scroll=Vector2.zero;GUI.FocusControl(null);}
        if(tab<=1)day=EditorGUILayout.IntSlider("활동일",day+1,1,10)-1;
        scroll=EditorGUILayout.BeginScrollView(scroll);
        switch(tab)
        {
            case 0:
                Chapter d=book.days[day];
                d.title=EditorGUILayout.TextField("제목",d.title);d.note=EditorGUILayout.TextField("부제",d.note);d.time=EditorGUILayout.TextField("시간",d.time);
                Speak("활동 전",d.intro);
                if(day==0)foreach(Question q in book.pencil){q.q=Field("분신사바 질문",q.q);Speak(q.mark,q.lines);}
                Speak("활동 후",d.outro);break;
            case 1:
                who=GUILayout.Toolbar(who,new[]{"서린","도윤","이솔","해준"});
                var m=book.crew[who];m.comments[day]=Field("학교에서 처음 건네는 말",m.comments[day]);var a=m.dates[day];
                a.ask=Field("활동이 끝난 뒤",a.ask);a.heart=Field("호감도 +1 선택지",a.heart);a.love=Field("그때의 대답",a.love);
                a.joke=Field("장난 선택지",a.joke);a.fun=Field("그때의 대답",a.fun);break;
            case 2:
                night=EditorGUILayout.IntSlider("괴담 번호",night+1,1,5)-1;
                Night n=book.nights[night];n.title=EditorGUILayout.TextField("제목",n.title);n.first=Field("첫 번째 단서",n.first);n.last=Field("두 번째 단서",n.last);
                EditorGUILayout.LabelField("화면 왼쪽 위부터 가로, 세로 위치 (%)");
                for(int k=0;k<4;k++)n.xy[k]=EditorGUILayout.Slider((k/2+1)+(k%2==0?" X":" Y"),n.xy[k],0,100);
                n.trace=EditorGUILayout.TextField("획득한 흔적",n.trace);
                Speak("수색 시작",n.intro);Speak("수색 완료",n.outro);break;
            case 3:
                end=EditorGUILayout.IntSlider("결말",end+1,1,7)-1;Finale f=book.endings[end];f.name=EditorGUILayout.TextField("이름",f.name);
                f.tag=EditorGUILayout.TextField("사진첩 분류",f.tag);Speak("마지막 장면",f.lines);f.end=Field("후일담",f.end);break;
            case 4:
                book.subtitle=EditorGUILayout.TextField("부제",book.subtitle);book.threshold=EditorGUILayout.IntSlider("개인 엔딩 호감도",book.threshold,1,22);
                book.warningSeconds=EditorGUILayout.Slider("추격 반응 시간 (초)",book.warningSeconds,1,30);
                EditorGUILayout.HelpBox("원본 PNG와 같은 비율로 교체하세요. 얼굴은 가로 3칸, 세로 2칸입니다. 바꾸기 전에 원본을 따로 보관하세요.",MessageType.Info);
                foreach(var key in Club.files)
                {
                    string file=Path.Combine(Application.streamingAssetsPath,key+".png");
                    if(GUILayout.Button(key+".png   /   파일 위치 열기"))EditorUtility.RevealInFinder(file);
                }
                break;
        }
        EditorGUILayout.EndScrollView();
    }
    void PlayTest()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        Verify();
        EditorSceneManager.OpenScene(Scene);
        int index=test==4?foe:test==2?night:test==3?end:day;
        SessionState.SetInt("Yeonmo.ScenePreview",test*1000+index*10+who);
        EditorApplication.isPlaying=true;
    }
    [MenuItem("Ocult/03  데이터 검사")]
    public static void Verify()
    {
        var s=Decode(File.ReadAllText(FileName));
        foreach(var name in Club.files)if(!File.Exists(Path.Combine(Application.streamingAssetsPath,name+".png")))throw new FileNotFoundException(name);
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene)==null)throw new Exception("Club.unity 씬을 찾을 수 없습니다.");
        Debug.Log("일지 검사 통과 · "+s.days.Length+"일, "+s.nights.Length+"편, "+s.endings.Length+"개 엔딩");
    }
    [MenuItem("Ocult/04  Windows x64 빌드")]
    public static void BuildWindows()
    {
        Verify();
        string gamePath="Builds/Windows/ClubDays.exe";
        Directory.CreateDirectory("Builds/Windows");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{Scene},locationPathName=gamePath,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
        });
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows 빌드 실패 · "+report.summary.result);
        Debug.Log("Windows build complete: "+Path.GetFullPath(gamePath));
        if(!Application.isBatchMode)EditorUtility.RevealInFinder(Path.GetFullPath(gamePath));
    }
}
