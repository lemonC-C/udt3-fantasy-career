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
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Owned PlayMode smoke: actual new-game identity/prologue, both first-guide
    /// orders, eight native activities per run, April memory guide and first free draft.
    /// Native commands plus real OnGUI observations; no hardware pointer or stat edits.</summary>
    [InitializeOnLoad] public static class OnboardingPrepolishAudit
    {
        const string Key="UDT3.PrepolishOnboarding.";
        const string Output="D:/unity/project/UDT3/Review/prepolish_completion_20261101/onboarding-prepolish-play-audit.json";
        const string ProgressOutput="D:/unity/project/UDT3/Review/prepolish_completion_20261101/onboarding-prepolish-progress.json";
        static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        [Serializable] sealed class Receipt
        {public int half,slot,xp,goldDelta,energyDelta,fatigueDelta;public string activity;}
        [Serializable] sealed class Route
        {
            public string order,status="RUNNING",runId,savePath,freeDraftActivity;
            public int initialGold,initialFatigue,initialEnergy,guiDraws,guideAcks,receiptCount;
            public bool initialAllStats10Xp0,memoryGuideCompleted,freeDraftRegistered,sourceCardFromPrologue;
            public List<Receipt> receipts=new List<Receipt>();
        }
        [Serializable] sealed class Report
        {
            public string status="RUNNING",failure,lastState,scope="PlayMode native API + actual OnGUI observations; physical mouse/touch input and visual pixel correctness are not tested.";
            public bool ownerSaveRead=false,playerStatsEdited=false,seedEdited=false,physicalPointerInput=false;
            public bool actualTitleAndPrologue=true,presentationOnlyFastForward=true;
            public int assertions,sequenceAdvances,queuedResultCommands;
            public int navigationAttempts;
            public string callbackUiScope="Separate in-memory host adapter over exported first-active domain fixture; synthetic Core witness. Not a natural onboarding event or disk-save integration claim.";
            public bool callbackUiPassed;
            public int callbackUiRenderedLines,callbackUiAdvances,callbackUiNextReceipts,callbackFixtureGoldAtImport;
            public List<Route> routes=new List<Route>();
        }
        [Serializable] sealed class ReaderProgress
        {
            public string objectName,owner,identity,textPreview;
            public int page,reading,readingCount;public bool enabled,transitioning,textComplete,exiting;
        }
        [Serializable] sealed class Progress
        {
            public string status="RUNNING",utc,activeScene,flowScreen,earlyWait,transitionScreen,entranceStepCandidate,transitionValidationError,lifeState;
            public int stage,route,frame,transitionStep=-1,lifeDraws,navigationAttempts;
            public double elapsedSeconds,unchangedSeconds;
            public bool editorPlaying,editorChangingPlayMode,hasFlow,flowReady,flowUiTransitioning,fadeBusy,navigationReady,transitionBusy,entranceFinished,noticeVisible;
            public bool curtainAnimating;public float curtainAlpha;
            public List<string> routeStepCandidates=new List<string>();
            public List<ReaderProgress> readers=new List<ReaderProgress>();
        }
        static Report report;
        static string lastProgressKey;
        static double lastProgressAt,nextCommandAt;
        static bool resultCommandQueued,freeDraftMode;
        static int lastHalf=-1,lastSlot=-1;
        static string callbackRewardBefore,callbackLastRenderedKey;
        static bool callbackNextQueued;
        static int callbackRevealDraw=-1;
        static string allStageProgressKey;
        static double allStageProgressAt=-1,nextHeartbeatAt;
        static OnboardingPrepolishAudit(){if(SessionState.GetBool(Key+"Active",false))EditorApplication.update+=Tick;}
        public static void Execute()
        {
            RequireOwned();
            SessionState.SetBool(Key+"OldAlpha",SessionState.GetBool(GameReleaseProfile.EditorSelectionKey,false));
            SessionState.SetString(Key+"OldOverride",SessionState.GetString("UDT3.Audit.SaveFileOverride",""));
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            SessionState.SetString(Key+"RunNonce",Guid.NewGuid().ToString("N"));
            SetSaveOverride(0);
            SessionState.SetBool(Key+"Active",true);SessionState.SetInt(Key+"Stage",0);SessionState.SetInt(Key+"Route",0);
            SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup);
            EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title),OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowSceneController.ScenePath(GameFlowScreen.Title));
            if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                var window=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                window.position=new Rect(80,60,1280,800);window.Show();window.Focus();
            }
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void RequireOwned()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||
                !Application.dataPath.Replace('\\','/').Equals("D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Owned isolated batch clone required.");
        }
        static void SetSaveOverride(int route)=>SessionState.SetString("UDT3.Audit.SaveFileOverride",
            "birthday_integration_audit_onboarding_prepolish_"+SessionState.GetString(Key+"RunNonce","")+"_"+route+".json");
        static void Need(bool ok,string why){report.assertions++;if(!ok)throw new InvalidOperationException(why);}
        static void Write(){Directory.CreateDirectory(Path.GetDirectoryName(Output));File.WriteAllText(Output,JsonUtility.ToJson(report,true));}
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"Active",false))return;
            try
            {
                RequireOwned();int stage=SessionState.GetInt(Key+"Stage",0);
                if(stage==90&&!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,SessionState.GetBool(Key+"OldAlpha",false));
                    SessionState.SetString("UDT3.Audit.SaveFileOverride",SessionState.GetString(Key+"OldOverride",""));
                    SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;EditorApplication.Exit(0);return;
                }
                if(report==null){report=new Report();lastProgressAt=EditorApplication.timeSinceStartup;}
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                MonitorAllStages(stage,flow);
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>480)throw new TimeoutException("Onboarding total timeout.");
                EditorApplication.QueuePlayerLoopUpdate();if(!EditorApplication.isPlaying)return;
                // A memory-acquisition notice can itself be what the Life scene host
                // is waiting for. Its own ready guard still controls native dismissal.
                var notice=UnityEngine.Object.FindAnyObjectByType<MemoryAcquisitionNotice>();
                if(notice!=null&&notice.Visible){notice.Dismiss();return;}
                if(!NavigationReady(flow))return;
                if(EditorApplication.timeSinceStartup<nextCommandAt)return;nextCommandAt=EditorApplication.timeSinceStartup+.04;
                int route=SessionState.GetInt(Key+"Route",0);
                if(stage==0&&flow.screen==GameFlowScreen.CharacterCreation){SessionState.SetInt(Key+"Stage",1);stage=1;}
                if(stage==1&&flow.screen==GameFlowScreen.Prologue){SessionState.SetInt(Key+"Stage",2);stage=2;}
                if(stage==0&&flow.screen==GameFlowScreen.Title)
                {
                    if(flow.GetComponentInChildren<TitleScreenView>(true)?.IsMenuTransitioning==true)return;
                    SetSaveOverride(route);Need(GameReleaseProfile.IsFullAlpha,"FullAlpha selection lost");
                    Need(GameReleaseProfile.SaveFileName.Contains("onboarding_prepolish_"),"Save override escaped isolated name");
                    if(report.routes.Count<=route)
                    {
                        report.routes.Add(new Route{order=route==0?"VISIT then TRAIN_SELF":"TRAIN_SELF then VISIT"});
                        lastHalf=lastSlot=-1;freeDraftMode=resultCommandQueued=false;lastProgressKey=null;lastProgressAt=EditorApplication.timeSinceStartup;
                    }
                    // Stage changes only after the destination is actually observed.
                    // A rejected void Navigate request is retried on the same screen.
                    report.navigationAttempts++;flow.NewGame();return;
                }
                if(stage==0)
                {if(route>0&&flow.screen==GameFlowScreen.Life){report.navigationAttempts++;flow.ReturnToTitle();}return;}
                if(stage==1&&flow.screen==GameFlowScreen.CharacterCreation)
                {
                    flow.nameInput.text="온보딩검수";flow.monthInput.value=7;flow.dayInput.value=14;
                    // ConfirmCharacter commits the native wheels back to their data
                    // fields. Keep both views aligned; dropdown writes alone can be lost.
                    var creation=flow.GetComponentInChildren<CharacterCreationView>(true);
                    creation?.month?.SetValue(8,false);creation?.day?.SetValue(15,false);
                    report.navigationAttempts++;flow.ConfirmCharacter();return;
                }
                if(stage==1)return;
                if(stage==2&&flow.screen==GameFlowScreen.Prologue)
                {
                    var prologue=flow.GetComponentInChildren<PrologueScreenView>(true);
                    if(prologue!=null&&!prologue.IsPageTransitioning)
                    {if(!prologue.TextComplete)prologue.RevealNow();else {prologue.Advance();report.sequenceAdvances++;}}
                    return;
                }
                if(flow.screen!=GameFlowScreen.Life||flow.ActiveLife==null)return;
                var life=flow.ActiveLife;var row=report.routes[route];
                if(!life.gameObject.activeInHierarchy||life.LifeRunState==null)return;
                if(stage==4)
                {
                    string callbackProgress=life.CallbackPresentationKey+":"+life.IsCallbackPresentation+":"+life.Settlement?.NextSlotIndex;
                    if(callbackProgress!=lastProgressKey){lastProgressKey=callbackProgress;lastProgressAt=EditorApplication.timeSinceStartup;}
                    if(EditorApplication.timeSinceStartup-lastProgressAt>35)throw new TimeoutException("Callback native UI made no progress: "+callbackProgress);
                    DriveCallbackUi(life);return;
                }
                if(stage==2)
                {
                    Need(life.PersistenceEnabled&&Path.GetFileName(life.LifeSavePath)==GameReleaseProfile.SaveFileName,"Actual life storage is not isolated");
                    row.runId=life.LifeRunState.RunId;row.savePath=life.LifeSavePath;row.initialGold=life.Player.Gold;
                    row.initialFatigue=life.Player.Fatigue;row.initialEnergy=life.Player.EnergyBudgetCurrent;
                    row.initialAllStats10Xp0=life.Player.Stats.All(s=>s.Value==10&&s.Xp==0);
                    row.sourceCardFromPrologue=life.LifeRunState.MemoryCards.Entries.Count==1;
                    Need(life.Player.Birthday=="08-15","Native character wheel confirmation lost the intended non-onboarding birthday");
                    Need(row.initialGold==0&&row.initialFatigue==0&&row.initialEnergy==100&&row.initialAllStats10Xp0,"Fresh identity starts with modified resources/stats");
                    Need(row.sourceCardFromPrologue,"Actual prologue did not supply its first memory card");
                    SessionState.SetInt(Key+"Stage",3);
                }
                Need(!life.IsSaveBlocked,"Native onboarding save/restore blocked: "+life.Feedback);
                Observe(life,row);
                string progress=State(life);report.lastState=progress;
                if(progress!=lastProgressKey){lastProgressKey=progress;lastProgressAt=EditorApplication.timeSinceStartup;Write();}
                if(EditorApplication.timeSinceStartup-lastProgressAt>35)throw new TimeoutException("No onboarding progress: "+progress);
                if(life.DrawCount==0)return;
                if(life.IsDemoModalOpen)return;
                if(life.IsChiefOnboardingPending)
                {
                    if(life.IsChiefVisitGuidePopupOpen){if(!life.IsScreenTransitioning&&life.AcknowledgeChiefFirstGuide())row.guideAcks++;return;}
                    if(life.ChiefOnboardingNodeId==null){if(life.OpenChiefOnboardingVisitPicker())life.StartChiefOnboarding();else life.StartChiefOnboarding();return;}
                    if(life.IsChiefOnboardingChoosing){life.ChooseChiefOnboarding(life.ChiefOnboardingNodeId=="FIRST"?0:route);return;}
                    if(DriveSequence())return;
                    if(!life.IsVisitTextComplete){Call(life,"CompleteLifeReader");return;}
                    life.AdvanceChiefOnboarding();return;
                }
                if(life.IsChiefFirstGuidePopupOpen||life.IsChiefFreeGuidePopupOpen)
                {if(!life.IsScreenTransitioning&&life.AcknowledgeChiefFirstGuide())row.guideAcks++;return;}
                if(life.IsMemoryGuidePending){DriveMemoryGuide(life);return;}
                if(life.HalfMonthOffset>=2)
                {
                    Need(row.receipts.Count==8,"First two native plans did not contain exactly8 receipts");
                    Need(life.LifeRunState.MemoryState.ContainsGlobalTag(HalfMonthPlanPlayTest.MemoryGuideCompleteTag),"April memory-card guide missing");
                    row.memoryGuideCompleted=true;
                    if(life.IsScreenTransitioning)return;
                    if(life.CurrentScreen==PlanScreen.MemoryCards){life.ReturnHome();return;}
                    if(life.CurrentScreen==PlanScreen.Home){life.OpenSchedule();freeDraftMode=true;return;}
                    if(life.CurrentScreen==PlanScreen.Calendar&&freeDraftMode)
                    {
                        if(!string.IsNullOrEmpty(life.Plan.GetSlot(0)))
                        {
                            row.freeDraftActivity=life.Plan.GetSlot(0);row.freeDraftRegistered=true;
                            Need(life.Settlement==null&&!life.IsChiefGuideInputLocked,"Free planning remains tutorial-locked or was prematurely settled");
                            Need(RunStateFileStore.TryLoad(row.savePath,out var saved,out _)&&saved.HalfMonthIndex==2&&
                                saved.CallbackProgress!=null&&!saved.CallbackProgress.IsActive&&saved.EndingProgress?.HasPayload==false,"Actual isolated Save26 roundtrip failed");
                            row.status="PASS";Write();
                            if(route==0){SessionState.SetInt(Key+"Route",1);SessionState.SetInt(Key+"Stage",0);flow.ReturnToTitle();return;}
                            PrepareCallbackUi(life);SessionState.SetInt(Key+"Stage",4);return;
                        }
                        life.OpenSlotPicker(0);return;
                    }
                    if(life.CurrentScreen==PlanScreen.ActivityKinds){FillSelection(life,"TRAIN_SELF");return;}
                }
                if(life.IsCallbackPresentation){life.RevealCallbackPresentation();life.AdvanceCallbackPresentation();return;}
                if(life.IsMemorySupplyPresentation)
                {if(life.IsMemorySupplyResult)life.AcknowledgeMemorySupplyResult();else {life.RevealMemorySupplyText();life.AdvanceMemorySupplyScene();}return;}
                if(life.IsWorldPresentation||life.IsFinalePresentation)throw new InvalidOperationException("Unexpected event before first8 onboarding activities: "+progress);
                if(life.CurrentScreen==PlanScreen.Results){DriveResults(life);return;}
                if(life.IsScreenTransitioning)return;
                if(life.CurrentScreen==PlanScreen.Home){life.OpenSchedule();return;}
                if(life.CurrentScreen==PlanScreen.Calendar)
                {
                    if(life.CanExecutePlan){Need(life.ExecuteSelectedPlan(),"Native plan execution rejected: "+life.Feedback);return;}
                    int slot=life.IsChiefGuidedSelectionPending?life.ChiefGuideSlotIndex:Enumerable.Range(0,life.Plan.SlotCount).First(i=>string.IsNullOrEmpty(life.Plan.GetSlot(i)));
                    life.OpenSlotPicker(slot);return;
                }
                if(life.CurrentScreen==PlanScreen.ActivityKinds)
                {FillSelection(life,life.IsChiefGuidedSelectionPending?life.ChiefActiveGuideModeId:"REST_HOME");return;}
            }
            catch(Exception error)
            {
                Fail(error);
            }
        }
        static bool NavigationReady(FlowSceneController flow)=>flow!=null&&flow.IsReady&&!flow.IsUiTransitioning&&
            flow.TransitionPlan?.IsBusy!=true&&(flow.TransitionPlan==null||flow.TransitionPlan.EntranceFinished)&&
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().path==FlowSceneController.ScenePath(flow.screen)&&
            UnityEngine.Object.FindAnyObjectByType<FlowScreenFade>()?.IsBusy!=true;
        static void MonitorAllStages(int stage,FlowSceneController flow)
        {
            double now=EditorApplication.timeSinceStartup;var p=new Progress{utc=DateTime.UtcNow.ToString("o"),stage=stage,
                route=SessionState.GetInt(Key+"Route",0),frame=Time.frameCount,editorPlaying=EditorApplication.isPlaying,
                editorChangingPlayMode=EditorApplication.isPlayingOrWillChangePlaymode,
                elapsedSeconds=now-SessionState.GetFloat(Key+"Start",0),activeScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                hasFlow=flow!=null,flowScreen=flow==null?"MISSING":flow.screen.ToString(),flowReady=flow?.IsReady==true,
                flowUiTransitioning=flow?.IsUiTransitioning==true,fadeBusy=UnityEngine.Object.FindAnyObjectByType<FlowScreenFade>()?.IsBusy==true,
                navigationReady=NavigationReady(flow),noticeVisible=UnityEngine.Object.FindAnyObjectByType<MemoryAcquisitionNotice>()?.Visible==true,
                navigationAttempts=report.navigationAttempts};
            var director=flow?.TransitionPlan;
            if(director!=null)
            {
                p.transitionScreen=director.screenName;p.transitionStep=director.CurrentStep;p.transitionBusy=director.IsBusy;p.entranceFinished=director.EntranceFinished;
                p.transitionValidationError=director.ValidationError();var entrance=flow.SeamlessEntry&&director.useSeamlessEntrance?director.seamlessEntrance:director.entrance;
                if(p.transitionStep>=0&&entrance!=null&&p.transitionStep<entrance.Length)
                    p.entranceStepCandidate=entrance[p.transitionStep].label+" / "+entrance[p.transitionStep].effect+" / "+entrance[p.transitionStep].seconds+"s";
                if(p.transitionStep>=0&&director.routes!=null)foreach(var route in director.routes)
                    if(route?.steps!=null&&p.transitionStep<route.steps.Length)
                        p.routeStepCandidates.Add(route.destination+": "+route.steps[p.transitionStep].label+" / "+route.steps[p.transitionStep].effect);
            }
            var curtain=UnityEngine.Object.FindAnyObjectByType<SceneFlowCurtain>();p.curtainAlpha=curtain?.Alpha??0;p.curtainAnimating=curtain?.IsAnimating==true;
            foreach(var reader in UnityEngine.Object.FindObjectsByType<PrologueScreenView>(FindObjectsInactive.Include))
            {
                if(reader==null)continue;string full=reader.PresentedText??"";
                p.readers.Add(new ReaderProgress{objectName=reader.name,owner=reader.SequenceReaderOwner==null?"STANDALONE":reader.SequenceReaderOwner.GetType().Name,
                    identity=reader.SequenceReaderIdentity??"",enabled=reader.isActiveAndEnabled,page=reader.PageIndex,
                    reading=(int)(typeof(PrologueScreenView).GetField("readingIndex",Private)?.GetValue(reader)??-1),readingCount=reader.ReadingCount,
                    transitioning=reader.IsPageTransitioning,textComplete=reader.TextComplete,
                    exiting=(bool)(typeof(PrologueScreenView).GetField("exiting",Private)?.GetValue(reader)??false),textPreview=full.Length>100?full.Substring(0,100):full});
            }
            if(flow?.ActiveLife!=null&&flow.ActiveLife.LifeRunState!=null){p.lifeState=State(flow.ActiveLife);p.lifeDraws=flow.ActiveLife.DrawCount;}
            p.earlyWait=!EditorApplication.isPlaying?"ENTER_PLAYMODE":flow==null?"FLOW_MISSING":!p.flowReady?"FLOW_NOT_READY":
                p.flowUiTransitioning||p.transitionBusy?"SCENE_TRANSITION_BUSY":p.fadeBusy?"LEGACY_FADE_BUSY":
                flow.screen==GameFlowScreen.Title&&flow.GetComponentInChildren<TitleScreenView>(true)?.IsMenuTransitioning==true?"TITLE_MENU_NOT_READY":
                p.noticeVisible?"MEMORY_NOTICE":"NATIVE_STAGE_COMMAND";
            string key=stage+"|"+p.route+"|"+p.editorPlaying+"|"+p.activeScene+"|"+p.flowScreen+"|"+p.flowReady+"|"+p.flowUiTransitioning+"|"+
                p.transitionStep+"|"+p.entranceFinished+"|"+Mathf.RoundToInt(p.curtainAlpha*10)+"|"+p.noticeVisible+"|"+p.lifeState+"|"+
                string.Join(";",p.readers.Where(r=>r.enabled).Select(r=>r.identity+":"+r.page+":"+r.reading+":"+r.transitioning+":"+r.textComplete+":"+r.exiting));
            if(key!=allStageProgressKey){allStageProgressKey=key;allStageProgressAt=now;}
            if(allStageProgressAt<0)allStageProgressAt=now;p.unchangedSeconds=now-allStageProgressAt;
            bool stalled=p.unchangedSeconds>35;
            if(now>=nextHeartbeatAt||stalled)
            {
                p.status=stalled?"STALLED":"RUNNING";Directory.CreateDirectory(Path.GetDirectoryName(ProgressOutput));
                File.WriteAllText(ProgressOutput,JsonUtility.ToJson(p,true));report.lastState=p.earlyWait+" | stage="+stage+" | scene="+p.flowScreen+" | step="+p.transitionStep+" | "+p.lifeState;Write();
                Debug.Log("[UDT3] ONBOARDING PROGRESS | "+report.lastState+" | unchanged="+p.unchangedSeconds.ToString("F1")+"s");nextHeartbeatAt=now+10;
            }
            if(stalled)throw new TimeoutException("35s stage stall: "+JsonUtility.ToJson(p));
        }
        static void FillSelection(HalfMonthPlanPlayTest life,string mode)
        {
            if(!life.IsActivityPopupOpen){life.OpenActivityPopup(mode);return;}
            if(life.IsChiefFirstGuidePopupOpen)return;
            var candidates=life.Catalog.Cards.Where(c=>c.ModeId.Value==mode&&life.IsActivityAvailable(c.ActivityId.Value));
            if(mode=="VISIT")candidates=candidates.Where(v=>life.Catalog.Cards.Any(w=>w.ModeId.Value=="WORK"&&w.RequiredEvidenceId.Value==v.ActivityId.Value&&w.OwnerNpcId.Value==v.OwnerNpcId.Value));
            var selected=mode=="LEARN"?candidates.FirstOrDefault(c=>c.OwnerNpcId.Value=="NPC_INSTRUCTOR"):
                mode=="VISIT"?candidates.FirstOrDefault(c=>c.OwnerNpcId.Value=="NPC_BLACKSMITH"):null;
            selected=selected??candidates.FirstOrDefault();Need(selected!=null,"No actual available "+mode+" activity");
            Need(life.PickActivityAndReturn(selected.ActivityId.Value),"Native draft selection failed: "+mode+" / "+selected.ActivityId.Value+" / "+life.Feedback);
        }
        static void DriveMemoryGuide(HalfMonthPlanPlayTest life)
        {
            if(life.IsScreenTransitioning)return;
            if(life.IsMemoryGuidePopupOpen){life.AcknowledgeMemoryGuide();return;}
            if(life.CurrentScreen==PlanScreen.Home){life.OpenHomePanel(PlanScreen.MemoryCards);return;}
            if(life.CurrentScreen!=PlanScreen.MemoryCards)return;
            if(!life.IsMemoryGuideAwaitingSave){Need(life.ToggleMemoryCard(life.LifeRunState.MemoryCards.Entries[0].CardId),"Native guide memory selection failed");return;}
            Need(life.SaveMemoryDeck(),"Native guide memory save failed");
        }
        static void DriveResults(HalfMonthPlanPlayTest life)
        {
            if(life.IsVisitPurchaseOpen){life.CloseVisitPurchaseMenu();return;}
            if(life.IsVisitPresentation)
            {
                if(DriveSequence())return;
                if(!life.IsVisitTextComplete){Call(life,"CompleteLifeReader");return;}
                var routine=typeof(HalfMonthPlanPlayTest).GetField("routineDialogue",Private).GetValue(life) as RoutineDialogueSession;
                if(routine!=null&&!routine.IsComplete&&routine.CurrentNode.Kind=="Choice")
                {life.ChooseRoutineDialogueOption(routine.Choices[0].ChoiceId);return;}
                life.FinishVisitPresentation();return;
            }
            if(life.IsScreenTransitioning)return;
            if(life.IsActivityDayPresentation&&life.IsGrowthAnimationPlaying){life.CompleteActivityDayPresentation();return;}
            if(life.IsGrowthAnimationPlaying||resultCommandQueued)return;
            if(life.CanAdvanceActivity)QueueResult(life,"QueueActivityResult",()=>life.AdvanceActivity());
            else if(life.IsResultReviewComplete)QueueResult(life,"QueueResultProgress",()=>life.ContinueAfterResults());
        }
        static void QueueResult(HalfMonthPlanPlayTest life,string method,Func<bool> action)
        {
            resultCommandQueued=true;report.queuedResultCommands++;
            Call(life,method,(Action)(()=>{try{resultCommandQueued=false;Need(action(),"Native queued result command rejected in "+method+": "+State(life));}catch(Exception e){Fail(e);}}));
        }
        static bool DriveSequence()
        {
            var reader=UnityEngine.Object.FindObjectsByType<PrologueScreenView>()
                .FirstOrDefault(p=>p!=null&&p.isActiveAndEnabled&&p.SequenceReaderOwner!=null);
            if(reader==null)return false;
            if(!reader.IsPageTransitioning){if(!reader.TextComplete)reader.RevealNow();else {reader.Advance();report.sequenceAdvances++;}}return true;
        }
        static object Call(HalfMonthPlanPlayTest life,string name,params object[] args)
        {
            var method=typeof(HalfMonthPlanPlayTest).GetMethod(name,Private);
            if(method==null)throw new MissingMethodException("Native presentation method "+name);return method.Invoke(life,args);
        }
        static void Observe(HalfMonthPlanPlayTest life,Route row)
        {
            row.guiDraws=Math.Max(row.guiDraws,life.DrawCount);
            if(life.Settlement==null)return;
            foreach(var r in life.Settlement.Receipts)
            {
                if(row.receipts.Any(x=>x.half==life.HalfMonthOffset&&x.slot==r.SlotIndex))continue;
                row.receipts.Add(new Receipt{half=life.HalfMonthOffset,slot=r.SlotIndex,activity=r.ActivityId,xp=r.TotalAwardedXp,
                    goldDelta=r.HasResources?r.ResourceChange.GoldDelta:0,energyDelta=r.HasResources?r.ResourceChange.EnergyDelta:0,
                    fatigueDelta=r.HasResources?r.ResourceChange.FatigueDelta:0});row.receiptCount=row.receipts.Count;
            }
            if(lastHalf!=life.HalfMonthOffset||lastSlot!=life.ResultActivitySlot){resultCommandQueued=false;lastHalf=life.HalfMonthOffset;lastSlot=life.ResultActivitySlot;}
        }
        static string State(HalfMonthPlanPlayTest life)
        {
            var routine=typeof(HalfMonthPlanPlayTest).GetField("routineDialogue",Private).GetValue(life) as RoutineDialogueSession;
            return life.HalfMonthOffset+":"+life.CurrentScreen+":"+(life.Settlement?.NextSlotIndex??0)+":"+life.SelectedSlot+":"+life.IsActivityPopupOpen+":"+
                life.ChiefOnboardingNodeId+":"+life.ChiefOnboardingLine+":"+life.IsChiefOnboardingChoosing+":"+life.IsChiefGuidedSelectionPending+":"+
                life.ChiefActiveGuideModeId+":"+life.IsChiefFirstGuidePopupOpen+":"+life.IsChiefFreeGuidePopupOpen+":"+
                life.IsMemoryGuidePending+":"+life.IsMemoryGuideAwaitingSave+":"+routine?.Progress.NodeId+":"+routine?.Progress.LineIndex+":"+life.IsCallbackPresentation;
        }
        static void PrepareCallbackUi(HalfMonthPlanPlayTest life)
        {
            const string exported="D:/unity/project/UDT3/Review/prepolish_completion_20261101/callback-active-domain-fixture.json";
            Need(File.Exists(exported),"First ACTIVE CallbackDomainAudit export is missing; run that module audit before this UI case.");
            string json=File.ReadAllText(exported);var source=JsonUtility.FromJson<RunState>(json);
            Need(CallbackSaveEnvelope.ValidateRaw(json,source,out var why)&&source.CallbackProgress.IsActive,"Exact active domain checkpoint rejected: "+why);
            Need(source.CallbackProgress.Active.LineIndex==0&&source.CallbackProgress.Completed.Count==0,"Callback export is no longer its first untouched active occurrence");
            report.callbackFixtureGoldAtImport=source.PlayerState.Gold;
            var resources=(LifeResourceDefinition)typeof(HalfMonthPlanPlayTest).GetField("resourceDefinition",Private).GetValue(life);
            Need(HalfMonthXpProgression.TryRestore(life.Calendar,source.PlayerState,life.Catalog.IsKnownActivity,
                id=>life.Catalog.FindCard(id)?.CreateGrowthInput(),StatXpOverflowPolicy.RequireDecision,source.LifeProgress,
                resources.CreatePolicy(),id=>resources.Resolve(life.Catalog,id),out var restored,out why),"Native callback fixture progression restore: "+why);
            life.enabled=false;
            Set(life,"lifeRunState",source);Set(life,"progression",restored);
            // Technical host attachment only: import the exact source snapshot, never
            // alter any Player, Core, reward, source or callback occurrence field.
            Set(life,"persistLifeProgress",false);Set(life,"requireChiefOnboarding",false);
            Set(life,"currentScreen",PlanScreen.Results);Set(life,"visualPlan",null);Set(life,"visualReceiptCount",-1);
            Set(life,"routineDialogue",null);Set(life,"visitResultReady",false);Set(life,"visitPreview",null);
            Set(life,"saveBlocked",false);Set(life,"loadBlocked",false);
            callbackRewardBefore=RewardState(source);callbackLastRenderedKey=null;callbackNextQueued=false;callbackRevealDraw=-1;
            life.enabled=true;
        }
        static void DriveCallbackUi(HalfMonthPlanPlayTest life)
        {
            Need(!life.IsSaveBlocked,"Callback native host was blocked: "+life.Feedback);
            if(life.IsCallbackPresentation)
            {
                var view=CallbackService.GetView(life.LifeRunState);Need(view!=null,"Callback native view missing");
                string key=life.CallbackPresentationKey;
                if(string.IsNullOrEmpty(key)||life.PresentedActivityResultText!=view.Text)return;
                var reader=typeof(HalfMonthPlanPlayTest).GetField("callbackReader",Private).GetValue(life) as PrologueScreenView;
                if(reader==null)return;
                if(callbackLastRenderedKey!=key){callbackLastRenderedKey=key;callbackRevealDraw=life.DrawCount;life.RevealCallbackPresentation();return;}
                if(life.DrawCount<=callbackRevealDraw||!reader.TextComplete||reader.RevealedText!=view.Text)return;
                report.callbackUiRenderedLines++;
                Need(RewardState(life.LifeRunState)==callbackRewardBefore,"Native callback altered Player/Job/Style/relationships");
                if(life.AdvanceCallbackPresentation())report.callbackUiAdvances++;
                return;
            }
            Need(life.LifeRunState.CallbackProgress.Completed.Count==1&&life.LifeRunState.MemoryState.CallbackConsumedIds.Count==1,"Native callback final consume is not exactly once");
            if(life.IsScreenTransitioning||life.IsGrowthAnimationPlaying)return;
            if(life.Settlement.NextSlotIndex==1)
            {
                Need(RewardState(life.LifeRunState)==callbackRewardBefore,"Native callback completion altered rewards");
                if(callbackNextQueued||!life.CanAdvanceActivity)return;
                callbackNextQueued=true;QueueResult(life,"QueueActivityResult",()=>life.AdvanceActivity());return;
            }
            Need(life.Settlement.NextSlotIndex==2,"Native callback result did not continue to exactly the next activity");
            report.callbackUiNextReceipts=2;report.callbackUiPassed=true;report.status="PASS";Write();
            SessionState.SetInt(Key+"Stage",90);EditorApplication.ExitPlaymode();
        }
        static string RewardState(RunState run)=>JsonUtility.ToJson(run.PlayerState)+JsonUtility.ToJson(run.JobEvidenceState)+JsonUtility.ToJson(run.StyleState)+JsonUtility.ToJson(run.RelationStates);
        static void Set(HalfMonthPlanPlayTest life,string name,object value)
        {var field=typeof(HalfMonthPlanPlayTest).GetField(name,Private);if(field==null)throw new MissingFieldException(name);field.SetValue(life,value);}
        static void Fail(Exception error)
        {
            if(report==null)report=new Report();report.status="FAIL";report.failure=error.ToString();Write();
            SessionState.SetBool(Key+"Active",false);Debug.LogError("[UDT3] PREPOLISH ONBOARDING FAIL: "+error);EditorApplication.Exit(1);
        }
    }
}
#endif
