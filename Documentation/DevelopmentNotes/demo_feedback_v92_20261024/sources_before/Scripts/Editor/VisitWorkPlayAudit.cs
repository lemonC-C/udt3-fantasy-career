#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class VisitWorkPlayAudit
    {
        const string Key="UDT3.WorkPreludeAudit.";
        static bool Active=>SessionState.GetBool(Key+"Active",false);
        static int Phase{get=>SessionState.GetInt(Key+"Phase",0);set=>SessionState.SetInt(Key+"Phase",value);}
        static int Npc{get=>SessionState.GetInt(Key+"Npc",0);set=>SessionState.SetInt(Key+"Npc",value);}
        static string PathName=>Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName,NpcVisitWorkPlayTestMenu.SaveFileName);
        static VisitWorkPlayAudit(){if(Active)Attach();}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();Check(!Active&&!EditorApplication.isPlayingOrWillChangePlaymode,"Edit mode required.");
            for(int i=0;i<3;i++)
            {
                string p=PathName+(i==0?"":i==1?".tmp":".bak");Check(!Directory.Exists(p),"Unexpected save directory.");
                SessionState.SetBool(Key+"Exists"+i,File.Exists(p));Put("Bytes"+i,File.Exists(p)?Convert.ToBase64String(File.ReadAllBytes(p)):"");
            }
            var args=Environment.GetCommandLineArgs();string folder="";for(int i=0;i+1<args.Length;i++)if(args[i]=="-stage0Screenshots")folder=args[i+1];
            Check(Path.IsPathRooted(folder),"Screenshot path required.");Directory.CreateDirectory(folder);Put("Screens",folder);Put("Error","");
            foreach(string k in new[]{"Captures","Resumes","Retries","RenderedLines"})Set(k,0);
            SessionState.SetBool(Key+"Active",true);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+900);
            Npc=0;Attach();Prepare();Enter();
        }
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Prepare()
        {
            var d=VisitPreludeAudit.Definitions()[Npc];var s=Npc13Stage0Audit.NewFixture(d.NpcId);var life=RoutineSituationAudit.RestoreLife(s);
            while(!life.Settlement.IsComplete)Check(life.TryApplySlot(life.Plan,life.Settlement.NextSlotIndex,out _,out _),"Fixture finish failed.");
            Check(life.TryStartNextPlan(life.Plan,out _),"Fixture calendar failed.");
            for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,d.ActivityId,out _),"Fixture slot failed.");
            Check(life.TryConfirmPlan(out _),"Fixture confirm failed.");s.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            Check(RunStateFileStore.TrySave(s,PathName,out _),"Fixture checkpoint failed.");Set("Half",s.HalfMonthIndex);Phase=0;
        }
        static void Enter()
        {
            Type type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);
            view.position=new Rect(80,60,Npc%2==0?1100:800,Npc%2==0?820:501);view.Show();view.Focus();
            NpcVisitWorkPlayTestMenu.StartTest();
        }
        static void Restart(int next){Set("ResumePhase",next);Phase=10;Set("Resumes",GetInt("Resumes")+1);EditorApplication.isPlaying=false;}
        static void Tick()
        {
            if(!Active)return;
            try
            {
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"Work Play timed out.");Check(Get("Error")=="",Get("Error"));
                if(Phase==10||Phase==20)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                    if(Phase==20){Npc++;if(Npc==12){Finish(true,"");return;}Prepare();}else Phase=GetInt("ResumePhase");
                    Enter();return;
                }
                if(!EditorApplication.isPlaying)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>();if(ui?.Progression==null||ui.DrawCount<2)return;
                Check(ui.VisitWorkTestEnabled&&ui.LifeSavePath==PathName,"Work test scene missing.");
                if(ui.IsScreenTransitioning||ui.IsGrowthAnimationPlaying)return;
                if(Phase==0)
                {
                    var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                    Debug.Log("[UDT3] Work fixture content | Situation:"+typeof(HalfMonthPlanPlayTest).GetField("enableRoutineSituationTest",flags).GetValue(ui)+" | Npc13:"+typeof(HalfMonthPlanPlayTest).GetField("enableNpc13SituationTest",flags).GetValue(ui)+" | Assets:"+Resources.LoadAll<TextAsset>("Npc13SituationTests").Length);
                    FailedSave(ui,()=>ui.ApplySlotXp(0));
                    Check(ui.HasPendingVisitPrelude&&ui.RoutineDialogue!=null,"Prelude and main were not selected together.");
                    Put("Effects",Effects(ui));Put("Target",JsonUtility.ToJson(ui.RoutineDialogue.Progress));Phase=1;return;
                }
                Check(!ui.IsSaveBlocked,"Unexpected save block.");
                if(ui.IsVisitPurchaseOpen){Check(ui.CloseVisitPurchaseMenu(),"Leave optional book shop without purchase failed.");return;}
                if(Phase==1||Phase==2)
                {
                    if(!ui.IsVisitReady)return;Check(ui.HasPendingVisitPrelude,"Pending prelude disappeared.");
                    var prelude=ui.VisitPrelude;int line=prelude.Progress.LineIndex;
                    if(ui.PresentedActivityResultText!=prelude.CurrentLine.Text)return;
                    Check(Effects(ui)==Get("Effects")&&JsonUtility.ToJson(ui.RoutineDialogue.Progress)==Get("Target"),"Prelude changed target/effects.");
                    Check(!ui.AdvanceActivity()&&!ui.ContinueAfterResults()&&!ui.ChooseRoutineDialogueOption("invalid"),"Prelude bypassed.");
                    foreach(Rect r in ui.LastEssentialUiRects)Check(r.xMin>=-1&&r.yMin>=-1&&r.xMax<=Screen.width+1&&r.yMax<=Screen.height+1,"Prelude control outside viewport.");
                    if(!Capture("work-"+Npc+"-"+line))return;
                    if(Phase==1)
                    {
                        Check(line==0&&ui.AdvanceVisitPrelude(),"First prelude advance failed.");Restart(2);return;
                    }
                    if(line==prelude.Definition.Lines.Count-1)
                    {
                        FailedSave(ui,()=>ui.AdvanceVisitPrelude());Check(!ui.HasPendingVisitPrelude,"Prelude did not finish.");
                        Check(Effects(ui)==Get("Effects")&&JsonUtility.ToJson(ui.RoutineDialogue.Progress)==Get("Target"),"Prelude completion granted effects.");
                        Restart(3);return;
                    }
                    Check(ui.AdvanceVisitPrelude(),"Prelude advance failed.");return;
                }
                if(Phase==3)
                {
                    if(!ui.IsVisitReady)return;
                    Check(!ui.HasPendingVisitPrelude&&ui.LifeRunState.VisitPrelude.Completed&&Effects(ui)==Get("Effects")&&
                        JsonUtility.ToJson(ui.RoutineDialogue.Progress)==Get("Target"),"Completed prelude replayed or target moved.");
                    Check(!ui.AdvanceVisitPrelude(),"Completed prelude advanced again.");Phase=4;
                }
                if(Phase!=4)return;
                if(ui.CurrentScreen==PlanScreen.Calendar)
                {
                    Check(ui.HalfMonthOffset==GetInt("Half")+1&&ui.LifeRunState.RoutineDialogue.Completed.Count==3&&ui.LifeRunState.VisitPrelude.Completed,"Calendar/regular/Micro completion differs.");
                    Phase=20;EditorApplication.isPlaying=false;return;
                }
                if(!ui.IsVisitReady)return;Check(!ui.HasPendingVisitPrelude,"Prelude repeated later in the plan.");
                var dialogue=ui.RoutineDialogue;
                if(dialogue==null){Check(ui.ResultActivitySlot>=2&&ui.FinishVisitPresentation(),"Later visit return failed.");return;}
                if(dialogue.IsComplete)return;
                if(ui.PresentedActivityResultText!=dialogue.CurrentText&&dialogue.CurrentNode.Kind!="Choice")return;
                if(dialogue.CurrentNode.Kind=="Choice")Check(ui.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId),"Choice failed.");
                else Check(ui.AdvanceRoutineDialogue(),"Main dialogue advance failed.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void FailedSave(HalfMonthPlanPlayTest ui,Func<bool> action)
        {
            string tmp=PathName+".tmp",disk=RoutineDialogueAudit.Fingerprint(PathName);Check(!File.Exists(tmp)&&!Directory.Exists(tmp),"Temporary path occupied.");Directory.CreateDirectory(tmp);
            try
            {
                SessionState.SetBool(Key+"ExpectedError",true);
                Check(!ui.IsSaveBlocked,"Checkpoint already blocked before injected failure.");
                bool acted=action();
                var fields=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                Check(!(bool)typeof(HalfMonthPlanPlayTest).GetField("loadBlocked",fields).GetValue(ui),"Unexpected restore block: "+typeof(HalfMonthPlanPlayTest).GetField("persistenceError",fields).GetValue(ui));
                Check(!acted&&ui.IsSaveBlocked&&!ui.AdvanceVisitPrelude()&&!ui.AdvanceRoutineDialogue()&&!ui.AdvanceActivity(),"Failed checkpoint did not block input.");
                Check(disk==RoutineDialogueAudit.Fingerprint(PathName),"Failed checkpoint modified disk.");
            }
            finally{SessionState.SetBool(Key+"ExpectedError",false);Directory.Delete(tmp,false);}
            string snapshot=JsonUtility.ToJson(ui.LifeRunState);
            Check(ui.SaveLifeProgress("WORK_PRELUDE_RETRY")&&snapshot==JsonUtility.ToJson(ui.LifeRunState),"Retry applied effects twice.");Set("Retries",GetInt("Retries")+1);
        }
        static bool Capture(string name)
        {
            string path=Path.Combine(Get("Screens"),name+".png");
            if(Get("Capture")!=name){Check(!File.Exists(path),"Use fresh evidence folder.");Put("Capture",name);ScreenCapture.CaptureScreenshot(path);return false;}
            if(!File.Exists(path))return false;byte[] bytes;try{bytes=File.ReadAllBytes(path);}catch(IOException){return false;}
            if(bytes.Length<100||bytes[bytes.Length-8]!=73||bytes[bytes.Length-7]!=69||bytes[bytes.Length-6]!=78||bytes[bytes.Length-5]!=68)return false;
            Set("Captures",GetInt("Captures")+1);return true;
        }
        static string Effects(HalfMonthPlanPlayTest ui)=>JsonUtility.ToJson(ui.Player)+JsonUtility.ToJson(ui.LifeRunState.MemoryState)+JsonUtility.ToJson(ui.LifeRunState.RelationStates)+ui.LifeRunState.RoutineDialogue.Completed.Count;
        static void Log(string text,string stack,LogType type)
        {
            if(!Active||(type!=LogType.Error&&type!=LogType.Exception&&type!=LogType.Assert))return;
            if(SessionState.GetBool(Key+"ExpectedError",false)&&text.StartsWith("[UDT3] Disk Save",StringComparison.Ordinal))return;Put("Error",text);
        }
        static void Finish(bool ok,string error)
        {
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            for(int i=0;i<3;i++)
            {
                string p=PathName+(i==0?"":i==1?".tmp":".bak");
                if(SessionState.GetBool(Key+"Exists"+i,false))File.WriteAllBytes(p,Convert.FromBase64String(Get("Bytes"+i)));else if(File.Exists(p))File.Delete(p);
            }
            if(ok&&(GetInt("Captures")!=32||GetInt("Resumes")!=24||GetInt("Retries")!=24)){ok=false;error="Required evidence missing.";}
            if(ok)Debug.Log("[UDT3] VISIT WORK PLAY AUDIT PASS | NPCs:12 | VerbatimLinesAndScreens:32 | Restarts:24 | SaveFailureRetries:24 | PreludeEffects:NONE | Regular+Micro+Calendar:12 | SaveVersion:17");
            else Debug.LogError("[UDT3] VISIT WORK PLAY AUDIT FAIL | "+error);
            EditorApplication.Exit(ok?0:1);
        }
        static void Check(bool value,string text)=>RoutineDialogueAudit.Check(value,text);
        static int GetInt(string key)=>SessionState.GetInt(Key+key,0);
        static void Set(string key,int value)=>SessionState.SetInt(Key+key,value);
        static string Get(string key)=>SessionState.GetString(Key+key,"");
        static void Put(string key,string value)=>SessionState.SetString(Key+key,value);
    }
}
#endif
