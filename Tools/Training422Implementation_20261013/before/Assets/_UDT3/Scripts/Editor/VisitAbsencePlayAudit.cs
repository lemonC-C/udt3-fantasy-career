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
    public static class VisitAbsencePlayAudit
    {
        const string Key="UDT3.AbsenceAudit.";
        static bool Active=>SessionState.GetBool(Key+"Active",false);
        static int Phase { get=>SessionState.GetInt(Key+"Phase",0); set=>SessionState.SetInt(Key+"Phase",value); }
        static int Npc { get=>SessionState.GetInt(Key+"Npc",0); set=>SessionState.SetInt(Key+"Npc",value); }
        static string PathName=>System.IO.Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName,NpcVisitAbsencePlayTestMenu.SaveFileName);
        static VisitAbsencePlayAudit(){if(Active)Attach();}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!Active && !EditorApplication.isPlayingOrWillChangePlaymode,"Edit mode required.");
            // Dedicated audit save is backed up byte-for-byte across domain reloads.
            for(int i=0;i<3;i++)
            {
                string p=PathName+(i==0?"":i==1?".tmp":".bak");Check(!Directory.Exists(p),"Unexpected save directory.");
                SessionState.SetBool(Key+"Exists"+i,File.Exists(p));SessionState.SetString(Key+"Bytes"+i,File.Exists(p)?Convert.ToBase64String(File.ReadAllBytes(p)):"");
            }
            var args=Environment.GetCommandLineArgs();string screenshots="";
            for(int i=0;i+1<args.Length;i++)if(args[i]=="-stage0Screenshots")screenshots=args[i+1];
            Check(System.IO.Path.IsPathRooted(screenshots),"Screenshots path required.");Directory.CreateDirectory(screenshots);
            SessionState.SetString(Key+"Screens",screenshots);SessionState.SetString(Key+"Error","");
            SessionState.SetBool(Key+"Active",true);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+900);
            Npc=0;Attach();Prepare();Enter();
        }
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Prepare()
        {
            var d=Npc13Stage0Audit.ForNpc(Npc13Stage0Audit.Npcs()[Npc],false)[0];var s=Npc13Stage0Audit.NewFixture(d.NpcId);
            var life=RoutineSituationAudit.RestoreLife(s);
            while(!life.Settlement.IsComplete)Check(life.TryApplySlot(life.Plan,life.Settlement.NextSlotIndex,out _,out _),"Fixture completion failed.");
            Check(life.TryStartNextPlan(life.Plan,out _),"Fixture calendar failed.");
            for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,d.ActivityId,out _),"Fixture visit slot failed.");
            Check(life.TryConfirmPlan(out _),"Fixture confirm failed.");s.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            Check(RunStateFileStore.TrySave(s,PathName,out _),"Fixture save failed.");Phase=0;
            SessionState.SetInt(Key+"Half",life.HalfMonthOffset);
        }
        static void Enter()
        {
            SessionState.SetFloat(Key+"RenderDeadline",(float)EditorApplication.timeSinceStartup+20);
            Type type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var view=EditorWindow.GetWindow(type);view.position=new Rect(80,60,1100,820);view.Show();view.Focus();
            NpcVisitAbsencePlayTestMenu.StartTest();
        }
        static void Tick()
        {
            if(!Active)return;
            try
            {
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"Play audit timed out.");
                Check(SessionState.GetString(Key+"Error","")=="",SessionState.GetString(Key+"Error",""));
                if(Phase==10 || Phase==20)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                    if(Phase==20){Npc++;if(Npc==13){Finish(true,"");return;}Prepare();}else Phase=2;
                    Enter();return;
                }
                if(!EditorApplication.isPlaying)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>();
                if(ui?.Progression==null || ui.DrawCount<2)return;
                Check(ui.VisitAbsenceTestEnabled && ui.LifeSavePath==PathName,"Absence scene not loaded.");
                if(Phase==0)
                {
                    if(ui.IsScreenTransitioning)return;
                    string tmp=PathName+".tmp", disk=RoutineDialogueAudit.Fingerprint(PathName);
                    Check(!File.Exists(tmp)&&!Directory.Exists(tmp),"Temporary path occupied.");Directory.CreateDirectory(tmp);
                    try
                    {
                        SessionState.SetBool(Key+"ExpectedError",true);
                        Check(!ui.ApplySlotXp(0) && ui.IsSaveBlocked && !ui.ApplySlotXp(0) && !ui.AdvanceActivity(),"Failure did not block input.");
                        Check(disk==RoutineDialogueAudit.Fingerprint(PathName),"Failed checkpoint overwrote disk.");
                    }
                    finally{SessionState.SetBool(Key+"ExpectedError",false);Directory.Delete(tmp,false);}
                    string player=JsonUtility.ToJson(ui.Player);
                    Check(ui.SaveLifeProgress("ABSENCE_RETRY") && player==JsonUtility.ToJson(ui.Player),"Retry repeated costs.");
                    SessionState.SetString(Key+"Paid",player);Phase=1;return;
                }
                Check(!ui.IsSaveBlocked,"Unexpected save block.");
                if(ui.IsVisitPurchaseOpen){Check(ui.CloseVisitPurchaseMenu(),"Leave optional book shop without purchase failed.");return;}
                if(ui.IsScreenTransitioning || ui.IsGrowthAnimationPlaying)return;
                if(Phase==1 || Phase==2)
                {
                    if(!ui.IsVisitReady)return;
                    Check(ui.IsCurrentVisitAbsent && ui.RoutineDialogue==null && !ui.HasPendingRoutineDialogue && ui.CurrentVisitFacts.DialogueVisitOrdinal==0,"Absent NPC started dialogue.");
                    if(ui.PresentedActivityResultText!=ui.RoutineUnavailableNotice)
                    {Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"RenderDeadline",0),"Absence notice not rendered: "+ui.PresentedActivityResultText+" | Unavailable:"+ui.IsRoutineDialogueUnavailable+" | Draw:"+ui.DrawCount+" | Screen:"+ui.CurrentScreen);return;}
                    Check(ui.LifeRunState.VisitAbsences.Count==1 && ui.LifeRunState.RoutineDialogue.Completed.Count==1 && JsonUtility.ToJson(ui.Player)==SessionState.GetString(Key+"Paid",""),"Absence effects/reload differ.");
                    if(Phase==1)
                    {
                        string png=System.IO.Path.Combine(SessionState.GetString(Key+"Screens",""),"absence-"+Npc+".png");
                        ScreenCapture.CaptureScreenshot(png);SessionState.SetString(Key+"Png",png);Phase=3;return;
                    }
                    Check(ui.FinishVisitPresentation(),"Absence return failed.");Phase=4;return;
                }
                if(Phase==3)
                {
                    string png=SessionState.GetString(Key+"Png","");if(!File.Exists(png) || new FileInfo(png).Length<100)return;
                    Phase=10;EditorApplication.isPlaying=false;return;
                }
                if(Phase!=4)return;
                if(ui.CurrentScreen==PlanScreen.Calendar)
                {
                    Check(ui.HalfMonthOffset==SessionState.GetInt(Key+"Half",0)+1 && ui.LifeRunState.RoutineDialogue.Completed.Count==3 && ui.LifeRunState.VisitAbsences.Count==1,"Dialogue opportunities or calendar lost.");
                    Phase=20;EditorApplication.isPlaying=false;return;
                }
                if(!ui.IsVisitReady)return;
                if(ui.ResultActivitySlot==3)
                {
                    Check(ui.RoutineDialogue==null && ui.CurrentVisitFacts.DialogueVisitOrdinal==3,"Third actual visit replayed.");
                    Check(ui.FinishVisitPresentation(),"Final visit return failed.");return;
                }
                var session=ui.RoutineDialogue;Check(session!=null,"Actual visit dialogue missing after absence.");
                Check(session.Definition.RequiredVisitOrdinal==ui.ResultActivitySlot,"Absence consumed regular/Micro opportunity.");
                if(session.IsComplete)return;
                if(session.CurrentNode.Kind=="Choice")Check(ui.ChooseRoutineDialogueOption(session.Choices[0].ChoiceId),"Choice failed.");
                else Check(ui.AdvanceRoutineDialogue(),"Dialogue advance failed.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Log(string text,string stack,LogType type)
        {
            if(!Active || (type!=LogType.Error && type!=LogType.Exception && type!=LogType.Assert))return;
            if(SessionState.GetBool(Key+"ExpectedError",false) && text.StartsWith("[UDT3] Disk Save",StringComparison.Ordinal))return;
            SessionState.SetString(Key+"Error",text);
        }
        static void Finish(bool ok,string error)
        {
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            for(int i=0;i<3;i++)
            {
                string p=PathName+(i==0?"":i==1?".tmp":".bak");
                if(SessionState.GetBool(Key+"Exists"+i,false))File.WriteAllBytes(p,Convert.FromBase64String(SessionState.GetString(Key+"Bytes"+i,"")));
                else if(File.Exists(p))File.Delete(p);
            }
            if(ok)Debug.Log("[UDT3] VISIT ABSENCE PLAY AUDIT PASS | NPCs:13 | Restarts:13 | FailedSaveRetries:13 | Screenshots:13 | Regular+MicroAfterAbsence:13 | CalendarReturn:13 | SaveVersion:16");
            else Debug.LogError("[UDT3] VISIT ABSENCE PLAY AUDIT FAIL | "+error);
            EditorApplication.Exit(ok?0:1);
        }
        static void Check(bool value,string text)=>RoutineDialogueAudit.Check(value,text);
    }
}
#endif
