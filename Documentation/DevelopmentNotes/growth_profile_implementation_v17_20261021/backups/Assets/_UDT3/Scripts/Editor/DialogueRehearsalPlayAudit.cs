#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.State;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class DialogueRehearsalPlayAudit
    {
        private const string P="UDT3.RehearsalAudit.";
        private static bool Active=>SessionState.GetBool(P+"active",false);
        private static int priorDraw=-1,priorFrame=-1;
        static DialogueRehearsalPlayAudit(){if(Active)Attach();}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            DialogueRehearsalSceneBuilder.EnsureScene();
            string directory=DialogueRehearsalAudit.Argument("-gaiusScreenshots");
            Check(Path.IsPathRooted(directory),"Screenshot directory required.");Directory.CreateDirectory(directory);
            SessionState.SetString(P+"directory",directory);
            SessionState.SetString(P+"saves",SaveFingerprint());
            SessionState.SetString(P+"error","");
            foreach(string key in new[]{"scene","take","phase","takes","lines","choices","captures"})Set(key,0);
            for(int i=0;i<43;i++)foreach(string suffix in new[]{"line","choice"})SessionState.SetBool(P+i+"-0-"+suffix,false);
            SessionState.SetFloat(P+"deadline",(float)EditorApplication.timeSinceStartup+600);
            SessionState.SetBool(P+"active",true);Attach();View(0);HalfMonthPlanPlayTestMenu.StartGaiusRehearsal();
        }
        private static void Attach()
        {EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        private static void Log(string message,string stack,LogType type)
        {if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(P+"error",message);}
        private static int Get(string key)=>SessionState.GetInt(P+key,0);
        private static void Set(string key,int value)=>SessionState.SetInt(P+key,value);
        private static void Mark(DialogueRehearsalPlayTest ui){priorDraw=ui.DrawCount;priorFrame=Time.frameCount;}
        private static void Tick()
        {
            if(!Active)return;
            try
            {
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(P+"deadline",0),"Play audit timeout.");
                Check(SessionState.GetString(P+"error","")=="",SessionState.GetString(P+"error",""));
                if(Get("phase")==9)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                    Check(SaveFingerprint()==SessionState.GetString(P+"saves",""),"Rehearsal touched a save.");
                    SessionState.SetBool(P+"active",false);
                    Debug.Log("[UDT3] GAIUS REHEARSAL PLAY AUDIT PASS | Takes:"+Get("takes")+" | Lines:"+Get("lines")+" | Decisions:"+Get("choices")+" | Screenshots:"+Get("captures")+" | Viewports:3 | SaveFiles:UNCHANGED");
                    EditorApplication.Exit(0);return;
                }
                if(!EditorApplication.isPlaying)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<DialogueRehearsalPlayTest>();
                if(ui?.Catalog==null)return;
                if(ui.DrawCount<=priorDraw||Time.frameCount<=priorFrame+1)return;
                Check(ui.TextFits,"Rehearsal text overflow: scene="+Get("scene")+" take="+Get("take")+" node="+ui.Playback?.NodeId+" line="+ui.Playback?.LineIndex+" | "+ui.OverflowDetail);
                foreach(var rect in ui.DrawnRects)Check(rect.x>=0&&rect.y>=0&&rect.xMax<=1101&&rect.yMax<=661,"Element outside viewport.");
                if(Get("phase")==0)
                {ui.SelectScene(Get("scene"));ui.SelectTake(Get("take"));Set("phase",1);Mark(ui);return;}
                if(Get("phase")==1)
                {ui.BeginReview();Set("phase",2);SessionState.SetFloat(P+"started",(float)EditorApplication.timeSinceStartup);Mark(ui);return;}
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(P+"started",0)<.4)return;
                var graph=ui.Playback;
                if(Get("phase")==3)
                {
                    string path=SessionState.GetString(P+"capture","");
                    if(!File.Exists(path)||new FileInfo(path).Length<100)return;
                    Set("phase",2);Set("captures",Get("captures")+1);
                }
                if(graph.Complete)
                {
                    Set("takes",Get("takes")+1);int scene=Get("scene"),take=Get("take")+1;
                    if(take>=ui.Catalog.scenes[scene].takes.Length){scene++;take=0;}
                    if(scene>=ui.Catalog.scenes.Length){Check(Get("takes")==73,"Missing takes.");Set("phase",9);EditorApplication.isPlaying=false;return;}
                    Set("scene",scene);Set("take",take);Set("phase",0);View(scene%3);ui.BackToList();Mark(ui);return;
                }
                string captureName=Get("scene")+"-"+Get("take")+"-"+(graph.Node.choices.Length>0?"choice":"line");
                if(Get("take")==0 && (Get("scene")%5==0||Get("scene")==34) &&
                    !SessionState.GetBool(P+captureName,false))
                {
                    SessionState.SetBool(P+captureName,true);
                    string path=Path.Combine(SessionState.GetString(P+"directory",""),captureName+".png");
                    SessionState.SetString(P+"capture",path);ScreenCapture.CaptureScreenshot(path);Set("phase",3);Mark(ui);return;
                }
                if(graph.Node.choices.Length>0){Check(ui.Choose(graph.Node.choices[0].id),"UI choice failed.");Set("choices",Get("choices")+1);}
                else{Check(!string.IsNullOrEmpty(ui.PresentedText),"Dialogue did not render.");Check(ui.Next(),"UI advance failed.");Set("lines",Get("lines")+1);}
                Mark(ui);
            }
            catch(Exception e){SessionState.SetBool(P+"active",false);Debug.LogError("[UDT3] GAIUS REHEARSAL PLAY AUDIT FAIL | "+e.Message);EditorApplication.Exit(1);}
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
            int[] w={1100,980,800},h={660,510,480};
            var type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var window=EditorWindow.GetWindow(type);window.position=new Rect(70,60,w[index],h[index]+21);window.Show();window.Focus();window.Repaint();
        }
        private static void Check(bool condition,string message)=>DialogueRehearsalAudit.Check(condition,message);
    }
}
#endif
