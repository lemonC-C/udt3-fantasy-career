#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class CoreReturnPlayAudit
    {
        const string Review="D:/unity/project/UDT3/Review/c02_return_20261030";
        const string Key="UDT3.CoreReturn.Audit.";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static HalfMonthPlanPlayTest life;
        static Receipt result;
        static double start {get=>SessionState.GetFloat(Key+"start",0);set=>SessionState.SetFloat(Key+"start",(float)value);}
        static double lastProgress {get=>SessionState.GetFloat(Key+"progress",0);set=>SessionState.SetFloat(Key+"progress",(float)value);}
        static string cursor {get=>SessionState.GetString(Key+"cursor","");set=>SessionState.SetString(Key+"cursor",value);}
        static string error="";
        static string demoHash {get=>SessionState.GetString(Key+"demoHash","");set=>SessionState.SetString(Key+"demoHash",value);}
        static string savePath;
        static int resumePhase {get=>SessionState.GetInt(Key+"phase",0);set=>SessionState.SetInt(Key+"phase",value);}
        static bool battleResumed {get=>SessionState.GetBool(Key+"battleResume",false);set=>SessionState.SetBool(Key+"battleResume",value);}
        static bool coreResumed {get=>SessionState.GetBool(Key+"coreResume",false);set=>SessionState.SetBool(Key+"coreResume",value);}
        static bool yearResumed {get=>SessionState.GetBool(Key+"yearResume",false);set=>SessionState.SetBool(Key+"yearResume",value);}
        static readonly HashSet<string> completed=new HashSet<string>();
        [Serializable] sealed class Point {public int halfMonth,gold,fatigue,activityReceipts,observations;public string date,type,stats;}
        [Serializable] sealed class Receipt {
            public string status="RUNNING",failure,startedUtc,finishedUtc,stage;
            public int assertions,activities,cores,diskResumes;
            public bool actualEditorPlay=true,fullMode=true,secondYearReached,demoSaveUnchanged,firstCombatCompleted;
            public string limits="Life-entry fixture includes the approved completed-prologue memory. Public UI methods drive guides, activities, Core and combat. Activity display waits are shortened through the presentation-only completion API. Prologue/boot input, all39quests, all core branches, touch/mobile and final balance approval are not claimed.";
            public List<Point> checkpoints=new List<Point>();
            public List<string> completedCores=new List<string>();
        }
        static CoreReturnPlayAudit(){if(SessionState.GetBool(Key+"active",false)&&SessionState.GetString(Key+"receipt","")!=""){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
        static void Check(bool ok,string reason){if(result!=null)result.assertions++;if(!ok)throw new InvalidOperationException(reason);}
        public static void Execute()
        {
            SessionState.SetBool(Key+"active",false);EditorApplication.update-=Tick;
            bool resumeAudit=Array.IndexOf(Environment.GetCommandLineArgs(),"-udt3AlphaResumeAudit")>=0;
            string prior=resumeAudit?File.ReadAllText(Review+"/first-year-play.json"):null;
            if(resumeAudit)File.WriteAllText(Review+"/first-year-prior-control-failure.json",prior);
            result=new Receipt{startedUtc=DateTime.UtcNow.ToString("o")};
            Check(Application.isBatchMode && Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets","Owned clone required.");
            Check(Application.companyName=="UDT3_AutomatedAudit","Isolated persistent-data identity required.");
            FullReleaseAlphaContracts.Execute();
            FullReleaseAlphaBalanceAudit.Execute();
            Directory.CreateDirectory(Review);
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,false);
            Check(DemoExperiencePolicy.Enabled && !DemoExperiencePolicy.ExplorationAvailable,"Demo profile changed.");
            demoHash=RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath);
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            Check(!DemoExperiencePolicy.Enabled && DemoExperiencePolicy.ExplorationAvailable,"Alpha profile not selected.");
            Check(GameReleaseProfile.SaveFileName=="full_alpha_slot0.json","Alpha save identity.");
            savePath=FlowSceneController.SavePath;
            if(File.Exists(savePath)&&!resumeAudit)File.Move(savePath,savePath+"."+DateTime.UtcNow.Ticks+".previous");
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);
            var template=UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include,FindObjectsSortMode.None).First();
            var so=new SerializedObject(template);so.FindProperty("dialogueCharactersPerSecond").floatValue=100000;
            var timing=so.FindProperty("transitionSettings");var end=timing.GetEndProperty();var item=timing.Copy();
            while(item.NextVisible(true)&&!SerializedProperty.EqualContents(item,end))if(item.propertyType==SerializedPropertyType.Float)item.floatValue=0;
            so.ApplyModifiedPropertiesWithoutUndo();
            var view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));view.position=new Rect(20,20,1280,780);view.Show();view.Focus();
            result=resumeAudit?JsonUtility.FromJson<Receipt>(prior):new Receipt{startedUtc=DateTime.UtcNow.ToString("o")};
            result.status="RUNNING";result.failure="";result.finishedUtc="";start=lastProgress=EditorApplication.timeSinceStartup;
            life=null;error="";cursor="";resumePhase=0;battleResumed=result.diskResumes>=1;coreResumed=result.diskResumes>=2;yearResumed=false;completed.Clear();foreach(var id in result.completedCores)completed.Add(id);
            SessionState.SetBool(Key+"active",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;
            Write();
            Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            EditorApplication.EnterPlaymode();
        }
        static void Log(string message,string trace,LogType type){if(SessionState.GetBool(Key+"active",false)&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)&&error=="")error=message;}
        static void Restart(string reason)
        {
            Check(life.SaveLifeProgress("FULL_ALPHA_AUDIT_RESTART"),"Save before restart: "+reason);
            SessionState.SetString(Key+"event",life.LifeRunState.CurrentEventId.Value);
            SessionState.SetString(Key+"node",life.LifeRunState.CurrentNodeId.Value);
            SessionState.SetString(Key+"player",JsonUtility.ToJson(life.Player));
            SessionState.SetString(Key+"styles",JsonUtility.ToJson(life.LifeRunState.StyleState));
            SessionState.SetInt(Key+"half",life.HalfMonthOffset);
            resumePhase=1;life=null;EditorApplication.ExitPlaymode();
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"active",false))return;
            if(result==null){result=JsonUtility.FromJson<Receipt>(SessionState.GetString(Key+"receipt","{}"));completed.Clear();foreach(var id in result.completedCores)completed.Add(id);}
            try{
                EditorApplication.QueuePlayerLoopUpdate();
                if(resumePhase==9 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key+"active",false);EditorApplication.Exit(result.status=="PASS"?0:1);return;}
                if(!string.IsNullOrEmpty(error))throw new Exception(error);
                if(EditorApplication.timeSinceStartup-start>1500)throw new TimeoutException("First-year audit deadline: "+result.stage);
                if(!EditorApplication.isPlaying){if(resumePhase==1){resumePhase=2;EditorApplication.EnterPlaymode();}return;}
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if(flow==null || !flow.IsReady || flow.ActiveLife==null)return;
                life=flow.ActiveLife;var run=life.LifeRunState;
                Check(!life.IsSaveBlocked,"Restore/save blocked: "+life.Feedback);
                if(run==null)return;
                string next=life.HalfMonthOffset+":"+life.CurrentScreen+":"+run.CurrentEventId.Value+":"+run.CurrentNodeId.Value+":"+life.Settlement?.NextSlotIndex+":"+run.CombatProgress?.Phase;
                if(next!=cursor){cursor=next;lastProgress=EditorApplication.timeSinceStartup;result.stage=next;Write();}
                if(EditorApplication.timeSinceStartup-lastProgress>40)throw new TimeoutException("Stalled: "+cursor+" | "+life.Feedback+" | guide="+life.ChiefActiveGuideModeId+" modal="+life.IsDemoModalOpen+
                    " enabled="+life.enabled+" localBusy="+life.IsLocalPresentationBusy+" pageBusy="+life.IsDialogueSceneTransitioning+
                    " lifeStarted="+Get(life,"lifePresentationStarted")+" homeStart="+Get(life,"homePresentationStart")+" entrance="+flow.TransitionPlan?.EntranceFinished+" transition="+flow.TransitionPlan?.IsBusy+" chief="+life.IsChiefOnboardingPending);
                if(resumePhase==2){
                    Check(life.HalfMonthOffset==SessionState.GetInt(Key+"half",-1)&&run.CurrentEventId.Value==SessionState.GetString(Key+"event", "")&&run.CurrentNodeId.Value==SessionState.GetString(Key+"node", ""),"Restart lost exact event cursor.");
                    Check(JsonUtility.ToJson(life.Player)==SessionState.GetString(Key+"player", "")&&JsonUtility.ToJson(run.StyleState)==SessionState.GetString(Key+"styles", ""),"Restart reapplied resources/evidence.");
                    result.diskResumes++;resumePhase=0;
                }
                if(run.MemoryCards.Entries.Count==0){
                    var req=Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent").completionMemory;
                    Check(req!=null && req.Complete,"Approved prologue completion fixture.");
                    Check(run.MemoryCards.TryCapture(MemoryCardLibrary.Find(req.cardId),req.routeId,req.sceneOccurrenceId,req.completionEvidenceId,out _)==MemoryCaptureResult.Captured,"Fixture capture.");
                    Check(life.SaveLifeProgress("ALPHA_AUDIT_PROLOGUE_FIXTURE"),"Fixture save.");return;
                }
                foreach(var common in UnityEngine.Object.FindObjectsByType<CommonDialoguePlayback>(FindObjectsSortMode.None))
                    if(common.Active){common.Presentation.RevealNow();common.Presentation.Advance();return;}
                var combat=flow.GetComponentInChildren<DemoCombatFlow>(true);
                if(combat!=null && combat.Presenting){DriveCombat(combat);return;}
                if(life.CoreHost?.IsCoreActive==true){DriveCore();return;}
                if(life.HalfMonthOffset>=24){
                    Check(completed.Count==4 && completed.Contains("EV_CORE_C04"),"First year must finish all four Core events.");
                    Check(run.ValidateCombatProgress()&&run.CombatProgress?.Phase==CombatFlowPhase.Completed,"Completed introduction invalid at year2.");
                    Check(run.CombatProgress.TryReplay(out var completedBattle)&&completedBattle.IsFinished&&!run.CombatProgress.DirectDemoEnding,"Ordinary introduction replay.");
                    result.firstCombatCompleted=true;
                    if(!yearResumed){yearResumed=true;Restart("second-year entry");return;}
                    if(life.IsScreenTransitioning || life.PresentedHomeHudAlpha<.99f)return;
                    string shot=Review+"/second-year-home.png";
                    if(!File.Exists(shot)){ScreenCapture.CaptureScreenshot(shot);return;}
                    Check(result.diskResumes>=2,"Real restarts incomplete.");result.secondYearReached=true;Finish(true,"");return;
                }
                if(life.IsScreenTransitioning)return;
                if(life.IsChiefFirstGuidePopupOpen||life.IsChiefFreeGuidePopupOpen){life.AcknowledgeChiefFirstGuide();return;}
                if(life.IsChiefOnboardingPending){
                    if(life.ChiefOnboardingNodeId==null){if(life.OpenChiefOnboardingVisitPicker())life.StartChiefOnboarding();}
                    else if(life.IsChiefOnboardingChoosing)life.ChooseChiefOnboarding(0);
                    else life.AdvanceChiefOnboarding();return;
                }
                if(life.IsMemoryGuidePending){
                    if(life.IsMemoryGuidePopupOpen)life.AcknowledgeMemoryGuide();
                    else if(life.CurrentScreen!=PlanScreen.MemoryCards)life.OpenHomePanel(PlanScreen.MemoryCards);
                    else if(!life.IsMemoryGuideAwaitingSave)life.ToggleMemoryCard(run.MemoryCards.Entries[0].CardId);
                    else if(life.SaveMemoryDeck())life.ReturnHome();return;
                }
                if(life.IsDemoModalOpen){
                    Set(life,"demoToastStarted",Time.realtimeSinceStartupAsDouble-6);
                    // The audit acknowledges the existing first-fatigue guide; no resource changes.
                    if((bool)Get(life,"demoFatigueGuide")){run.MemoryState.SetGlobalTag(new StableId("TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"),true,out _);Set(life,"demoFatigueGuide",false);life.SaveLifeProgress("ALPHA_AUDIT_FATIGUE_ACK");}
                    return;
                }
                if(life.IsDeferredTrustQuestGuidePending){if(life.CurrentScreen==PlanScreen.Home)life.OpenSchedule();else life.AcknowledgeDeferredQuestGuide();return;}
                if(life.IsVisitPresentation){
                    var d=life.RoutineDialogue;
                    if(d!=null&&!d.IsComplete&&d.CurrentNode.Kind=="Choice")life.ChooseRoutineDialogueOption(d.Choices[0].ChoiceId);
                    else life.FinishVisitPresentation();return;
                }
                if(life.Settlement==null){Plan();return;}
                if((life.HalfMonthOffset>=3||Array.IndexOf(Environment.GetCommandLineArgs(),"-udt3AlphaFastVisuals")>=0)&&life.IsActivityDayPresentation)life.CompleteActivityDayPresentation();
                if(life.IsGrowthAnimationPlaying)return;
                if(!life.Settlement.IsComplete){if(life.CanAdvanceActivity)life.AdvanceActivity();return;}
                if(!life.IsResultReviewComplete)return;
                CapturePoint();var finished=run.MemoryState.FindEventMemoryRecord(run.CurrentEventId.Value);if(run.CurrentEventId.Value!="EV_CORE_C01"&&!run.LifeCoreVisitActive&&finished?.CompletedAtHalfMonthIndex==life.HalfMonthOffset)return;ClickNative("계속하기");
            }catch(Exception e){Finish(false,e.ToString());}
        }
        static void Plan()
        {
            if(life.IsChiefGuidedSelectionPending){
                string mode=life.ChiefActiveGuideModeId;
                if(life.CurrentScreen==PlanScreen.Home){life.OpenSchedule();return;}
                if(life.CurrentScreen==PlanScreen.Calendar){life.OpenSlotPicker(life.ChiefGuideSlotIndex);return;}
                if(!life.IsActivityPopupOpen){life.ChooseActivityKind(mode);return;}
                foreach(var c in life.Catalog.Cards.Where(c=>c.ModeId.Value==mode).OrderBy(c=>c.ActivityId.Value=="ACT_VISIT_BLACKSMITH"?0:1))
                    if(life.PickActivityAndReturn(c.ActivityId.Value))return;
                return;
            }
            if(life.CurrentScreen!=PlanScreen.Calendar && !life.IsActivityPopupOpen){if(life.CurrentScreen==PlanScreen.ActivityKinds)life.BackToCalendar();else life.OpenSchedule();return;}
            string[] modes=life.HalfMonthOffset%4==0?new[]{"WORK","TRAIN_SELF","REST_FRIEND","REST_HOME"}:
                life.HalfMonthOffset%4==1?new[]{"WORK","TRAIN_SELF","VISIT","REST_HOME"}:
                life.HalfMonthOffset%4==2?new[]{"WORK","WORK","LEARN","REST_HOME"}:new[]{"TRAIN_SELF","TRAIN_SELF","TRAIN_SELF","REST_HOME"};
            for(int slot=0;slot<4;slot++){
                if(life.IsChiefGuidedSlotLocked(slot))continue;
                Check(life.OpenSlotPicker(slot),"Open slot "+slot+" "+life.Feedback);
                bool chosen=false;
                foreach(string mode in new[]{modes[slot],"TRAIN_SELF","REST_HOME"}){
                    if(!life.ChooseActivityKind(mode))continue;
                    if(life.CurrentScreen==PlanScreen.Calendar){chosen=true;break;}
                    foreach(var card in life.Catalog.Cards.Where(c=>c.ModeId.Value==mode).OrderBy(c=>c.ActivityId.Value))
                        if(life.PickActivityAndReturn(card.ActivityId.Value)){chosen=true;break;}
                    if(chosen)break;
                    if(life.IsActivityPopupOpen)Check(life.CloseActivityPopup(),"Close unaffordable activity list.");
                }
                Check(chosen,"Affordable activity unavailable: "+life.Feedback);
            }
            Check(life.ExecuteSelectedPlan(),"Execute: "+life.Feedback);
        }
        static bool ClickNative(string text){var c=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsSortMode.None).FirstOrDefault(x=>x.button!=null&&x.label!=null&&x.label.text==text&&x.button.IsInteractable());if(c==null)return false;c.button.onClick.Invoke();return true;}
        static void DriveCore()
        {
            var host=life.CoreHost;var view=host.ProductionCoreUi;if(view==null||view.DrawCount==0)return;
            Check(!life.enabled,"A completed C01 combat re-enabled life during a later Core.");
            var node=host.CoreRunner.CoreEvent.FindNode(life.LifeRunState.CurrentNodeId.Value);
            view.StepTextReveal(100,true);
            if(node.NodeType.Value==CoreNodeTypeIds.Complete){
                if(completed.Add(host.CoreRunner.CoreEvent.EventId.Value)){result.cores++;result.completedCores.Add(host.CoreRunner.CoreEvent.EventId.Value);Write();}
                if(host.CoreRunner.UsesDeferredPerformance)view.TryAdvancePresentation();else ClickNative("계속");return;
            }
            if(view.IsChoicePopupReady){
                string shot=Review+"/"+host.CoreRunner.CoreEvent.EventId.Value+"-choices.png";
                if(!File.Exists(shot)){ScreenCapture.CaptureScreenshot(shot);return;}
                if(node.NodeType.Value==CoreNodeTypeIds.ResponsibilityChoice){var choices=host.CoreRunner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);view.TrySelectResponsibility(choices.Options[0].BranchId);}
                else if(node.NodeType.Value==CoreNodeTypeIds.StyleChoice){
                    if(view.TrySelectStyle(true)&&host.CoreRunner.CoreEvent.EventId.Value=="EV_CORE_C02"&&!coreResumed){coreResumed=true;Restart("C02 method");}
                } else if(CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))view.TryResolveStatGate(false);
            }else view.TryAdvancePresentation();
        }
        static void DriveCombat(DemoCombatFlow flow)
        {
            var run=life.LifeRunState;var state=run.CombatProgress;
            if(flow.EntryNarrationPending){Set(flow,"revealTime",1000f);flow.ContinuePresentation();return;}
            if(state.Phase==CombatFlowPhase.Battle){
                var b=flow.Battle;if(b==null)return;
                if(b.IsCombatGuideActive){b.ContinueCombatGuide();return;}
                if(b.ShowingIntro){b.StartEncounter();return;}
                if(b.IsCombatInputBlocked)return;
                if(false && !battleResumed && b.Session.CompletedTurnCount>=1){battleResumed=true;Restart("C01 combat");return;}
                if(b.ShowingOutcome){var control=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(c=>c.button!=null&&c.label!=null&&c.label.text=="계속"&&c.group.Contains("Outcome"));if(control!=null&&control.button.IsInteractable())control.button.onClick.Invoke();return;}
                if(b.ResultPending){b.AdvanceTurn();return;}
                if(b.ChooseAxis(CombatAxis.Execution))b.ConfirmReviewPrimary();
            }else if(state.Phase==CombatFlowPhase.AdvanceCalendar){result.firstCombatCompleted=true;}
            else {Set(flow,"revealTime",1000f);flow.ContinuePresentation();}
        }
        static void CapturePoint()
        {
            int half=life.HalfMonthOffset;if(result.checkpoints.Any(p=>p.halfMonth==half))return;
            result.activities+=life.Settlement.Receipts.Count;
            var s=DemoLifeTendency.BuildSnapshot(life.LifeRunState);
            result.checkpoints.Add(new Point{halfMonth=half,gold=life.Player.Gold,fatigue=life.Player.Fatigue,activityReceipts=life.Settlement.Receipts.Count,observations=s.observations.Count,date=life.CurrentDate.ToString(),type=s.type,stats=JsonUtility.ToJson(life.Player)});
            Write();
        }
        static object Get(object target,string name)=>target.GetType().GetField(name,Private).GetValue(target);
        static void Set(object target,string name,object value)=>target.GetType().GetField(name,Private).SetValue(target,value);
        static void Write(){if(result!=null){string json=JsonUtility.ToJson(result,true);SessionState.SetString(Key+"receipt",json);File.WriteAllText(Review+"/first-year-play.json",json);}}
        static void Finish(bool pass,string failure)
        {
            if(resumePhase==9)return;
            if(result==null)result=new Receipt{startedUtc=DateTime.UtcNow.ToString("o")};
            result.status=pass?"PASS":"FAIL";result.failure=failure;result.finishedUtc=DateTime.UtcNow.ToString("o");
            result.demoSaveUnchanged=demoHash==RoutineDialogueAudit.Fingerprint(Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName,"game_flow_prototype_slot0.json"));
            if(!result.demoSaveUnchanged){result.status="FAIL";result.failure+=" Demo slot changed.";}
            Write();Application.logMessageReceived-=Log;resumePhase=9;
            if(!pass)Debug.LogError("[UDT3 FULL ALPHA] "+failure);else Debug.Log("[UDT3 FULL ALPHA] First year PASS.");
            EditorApplication.ExitPlaymode();
        }
    }
}
#endif
