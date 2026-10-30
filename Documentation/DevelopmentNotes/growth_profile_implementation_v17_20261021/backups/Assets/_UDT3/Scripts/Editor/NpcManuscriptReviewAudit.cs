#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class NpcManuscriptReviewAudit
    {
        private const string P="UDT3.ManuscriptAudit.";
        private static int priorDraw=-1,priorFrame=-1;
        private static bool Active=>SessionState.GetBool(P+"active",false);
        static NpcManuscriptReviewAudit(){if(Active)Attach();}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            EditorSceneManager.OpenScene(HalfMonthPlanPlayTestMenu.ScenePath);
            NpcManuscriptReviewMenu.EnsureScene();
            string directory=DialogueRehearsalAudit.Argument("-npcManuscriptScreenshots");
            Check(Path.IsPathRooted(directory),"Screenshot path required.");Directory.CreateDirectory(directory);
            SessionState.SetString(P+"directory",directory);SessionState.SetString(P+"saves",SaveFingerprint());
            SessionState.SetString(P+"error","");SessionState.SetFloat(P+"deadline",(float)EditorApplication.timeSinceStartup+800);
            foreach(string key in new[]{"scene","phase","pages","captures","npc","views"})Set(key,0);
            SessionState.SetBool(P+"active",true);Attach();View(0);
            EditorSceneManager.OpenScene(NpcManuscriptReviewMenu.ScenePath);EditorApplication.isPlaying=true;
        }
        private static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        private static void Log(string message,string stack,LogType type)
        {if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(P+"error",message);}
        private static int Get(string key)=>SessionState.GetInt(P+key,0);
        private static void Set(string key,int value)=>SessionState.SetInt(P+key,value);
        private static void Mark(NpcManuscriptBrowser ui){priorDraw=ui.DrawCount;priorFrame=Time.frameCount;}
        private static void Tick()
        {
            if(!Active)return;
            try
            {
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(P+"deadline",0),"Manuscript Play timeout.");
                Check(SessionState.GetString(P+"error","")=="",SessionState.GetString(P+"error",""));
                if(Get("phase")==9)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                    Check(SaveFingerprint()==SessionState.GetString(P+"saves",""),"Source reader changed a save.");
                    SessionState.SetBool(P+"active",false);
                    Debug.Log("[UDT3] NPC MANUSCRIPT PLAY AUDIT PASS | Scenes:"+Get("scene")+" | SourcePages:"+Get("pages")+" | NPCs:13 | Viewports:3 | Screenshots:"+Get("captures")+" | SaveFiles:UNCHANGED");
                    EditorApplication.Exit(0);return;
                }
                if(!EditorApplication.isPlaying)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<NpcManuscriptBrowser>();
                if(ui?.Catalog==null)return;
                Check(ui.Failure=="",ui.Failure);
                if(ui.DrawCount<=priorDraw||Time.frameCount<=priorFrame+1)return;
                Check(ui.TextFits,"Manuscript layout overflow scene="+Get("scene")+" phase="+Get("phase"));
                if(Get("phase")==0)
                {
                    Check(ui.Npcs.Count==13,"NPC coverage mismatch: "+ui.Npcs.Count+" ["+string.Join(",",ui.Npcs)+"], scenes="+ui.Catalog.scenes.Length);Check(ui.Catalog.scenes.Length==686,"Scene source coverage mismatch.");
                    ui.SelectNpc(Get("npc"));Set("phase",5);Mark(ui);return;
                }
                if(Get("phase")==5)
                {
                    int npc=Get("npc");
                    Check(ui.Selected==null && ui.VisibleSceneCount>0,"NPC list did not render its scenes.");
                    if(npc==0 && Get("views")<3)
                    {
                        int view=Get("views");View(view);Set("views",view+1);
                        Capture("npc-list-"+view);Set("phase",6);Mark(ui);return;
                    }
                    Set("npc",npc+1);if(npc+1<13)Set("phase",0);else Set("phase",1);Mark(ui);return;
                }
                if(Get("phase")==6){if(!Captured())return;Set("phase",5);Mark(ui);return;}
                if(Get("phase")==1){ui.SelectScene(Get("scene"));View(Get("scene")%3);Set("phase",2);Mark(ui);return;}
                if(Get("phase")==2)
                {
                    Check(ui.ValidatePagination(),"Pagination lost, changed or clipped source text: "+ui.Selected.sourceLabel);
                    Set("pages",Get("pages")+ui.Pages.Count);
                    if(Get("scene")%53==0){Capture("source-"+Get("scene"));Set("phase",3);Mark(ui);return;}
                    ui.SetPage(ui.Pages.Count-1);Set("phase",4);Mark(ui);return;
                }
                if(Get("phase")==3){if(!Captured())return;ui.SetPage(ui.Pages.Count-1);Set("phase",4);Mark(ui);return;}
                if(Get("phase")==4)
                {
                    Check(ui.ValidatePagination(),"Last page changed source.");
                    bool rejected=false;try{ui.SetPage(ui.Pages.Count);}catch(ArgumentOutOfRangeException){rejected=true;}
                    Check(rejected,"Invalid page accepted.");ui.SetPage(0);ui.Back();
                    int scene=Get("scene")+1;Set("scene",scene);
                    if(scene>=ui.Catalog.scenes.Length){Set("phase",9);EditorApplication.isPlaying=false;}
                    else Set("phase",1);
                    Mark(ui);
                }
            }
            catch(Exception error){SessionState.SetBool(P+"active",false);Debug.LogError("[UDT3] NPC MANUSCRIPT PLAY AUDIT FAIL | "+error);EditorApplication.Exit(1);}
        }
        private static void Capture(string name)
        {
            string path=Path.Combine(SessionState.GetString(P+"directory",""),name+".png");
            SessionState.SetString(P+"capture",path);ScreenCapture.CaptureScreenshot(path);
        }
        private static bool Captured()
        {
            string path=SessionState.GetString(P+"capture","");
            if(!File.Exists(path)||new FileInfo(path).Length<100)return false;
            Set("captures",Get("captures")+1);return true;
        }
        private static string SaveFingerprint()
        {
            string root=Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName);
            if(!Directory.Exists(root))return "ABSENT";
            var files=Directory.GetFiles(root);Array.Sort(files,StringComparer.Ordinal);string result="";
            foreach(var file in files)result+=Path.GetFileName(file)+":"+RoutineDialogueAudit.Fingerprint(file)+"\n";
            return result;
        }
        private static void View(int index)
        {
            int[] width={1100,980,800},height={660,510,480};
            var type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var window=EditorWindow.GetWindow(type);window.position=new Rect(70,60,width[index],height[index]+21);window.Show();window.Focus();window.Repaint();
        }
        private static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
#endif
