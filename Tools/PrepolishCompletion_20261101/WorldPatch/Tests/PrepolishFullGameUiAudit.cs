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
    /// <summary>GUI-only isolated harness. Synthetic world fixtures are declared; finale fixtures are actual480-run checkpoints.
    /// Uses production template/OnGUI/native battle APIs. No Owner save path is read or written.</summary>
    [InitializeOnLoad] public static class PrepolishFullGameUiAudit
    {
        const string Key="UDT3.PrepolishFullUi.",Root="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        static HalfMonthPlanPlayTest ui;static EditorWindow game;static double due;static int step,drawBaseline,visualReadyDraw=-1,readerReadyDraw=-1;
        static string readerReadyKey;
        static MemoryCombatPlayTest observedNative;static int nativeReadyDraw=-1;
        static int titleReadyFrame=-1;
        static int finalResultReadyFrame=-1;
        static bool finalResultNativeControls,finalResultVisualPass;
        static float finalResultPalePixelFraction;
        static bool finalBirthdayHandoffPassed,finalBirthdayAcknowledged,finalBirthdayC19NativeTextVisible;
        static int finalBirthdayMemoryLines,finalBirthdayMemoryResults;
        static int endingEvidenceEvents,endingEvidenceChoices;
        static string finalBirthdayPlayerBefore,finalBirthdayOccurrenceBefore;
        static string reflectionChoiceId,reflectionNodeId;static int reflectionVisitedBefore;
        static string lastProgress;static double lastProgressAt;
        static readonly string[] Cases={"return-dialogue","festival-dialogue","festival-selection","festival-playback","team-selection","team-battle","team-escaped","martial-battle","return-result","c19-start","c19-reflection","c20-start","final-birthday-handoff","joint-hub","joint-cards","final-result"};
        static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
        static bool Active=>SessionState.GetBool(Key+"Active",false);
        static int Case{get=>SessionState.GetInt(Key+"Case",0);set=>SessionState.SetInt(Key+"Case",value);}
        [Serializable] sealed class Report {public string status,error,scope,finalResultFixture,finalBirthdayPresentationScope;public int checks,cases,screenshots,finalBirthdayMemoryLines,finalBirthdayMemoryResults,endingEvidenceEvents,endingEvidenceChoices;public bool ownerSaveAccess,usesSyntheticWorldFixtures,usesActualFinaleFixtures,nativeOnGUI,finalResultNativeControls,finalResultVisualPass,finalBirthdayHandoffPassed,finalBirthdayAcknowledged,finalBirthdayC19NativeTextVisible;public float finalResultPalePixelFraction;public List<string> images=new List<string>();}
        [Serializable] sealed class EvidenceProbe {public string eventId,jobId,responsibilityId;}
        [Serializable] sealed class EvidenceTextRow {public string eventId,eventTitle,choiceId,text;}
        [Serializable] sealed class EvidenceTextReport {public string status,scope;public int events,choices;public List<EvidenceTextRow> rows=new List<EvidenceTextRow>();}
        static PrepolishFullGameUiAudit(){if(Active)Attach();}
        public static void Execute()
        {
            string assets=Path.GetFullPath(Application.dataPath).Replace('\\','/');
            if(Application.companyName!="UDT3_AutomatedAudit"||Application.productName!="C02ResponsibilityConfirm"||
                !assets.StartsWith("D:/Temp/",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Only the owned isolated audit clone may render these fixtures.");
            if(EditorApplication.isPlayingOrWillChangePlaymode||Active)throw new InvalidOperationException("Edit mode required");
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)throw new InvalidOperationException("This audit requires GUI rendering; -nographics cannot prove screenshots.");
            SessionState.SetBool(Key+"OldFullAlpha",GameReleaseProfile.IsFullAlpha);SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            SessionState.SetString(Key+"OldAuditSlot",SessionState.GetString("UDT3.Audit.SaveFileOverride",""));
            SessionState.SetString("UDT3.Audit.SaveFileOverride","birthday_integration_audit_prepolish_ui_"+Guid.NewGuid().ToString("N")+".json");
            SessionState.SetBool(Key+"OldPlayOptions",EditorSettings.enterPlayModeOptionsEnabled);EditorSettings.enterPlayModeOptionsEnabled=false;
            string folder=Root+"/native-ui-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);SessionState.SetString(Key+"Output",folder);
            Need(!Active,"Active already");SessionState.SetInt(Key+"Checks",0);SessionState.SetString(Key+"Error","");SessionState.SetString(Key+"Capture","");SessionState.SetInt(Key+"Captures",0);
            // Open only the isolated clone's scene in memory; never save modifications to its scene asset.
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);
            foreach(var flow in UnityEngine.Object.FindObjectsByType<FlowSceneController>(FindObjectsInactive.Include,FindObjectsSortMode.None))flow.enabled=false;
            foreach(var life in UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {Set(life,"persistLifeProgress",false);Set(life,"requireChiefOnboarding",false);life.gameObject.SetActive(false);}
            game=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));game.position=new Rect(60,50,1280,800);game.Show();game.Focus();
            Case=0;titleReadyFrame=finalResultReadyFrame=-1;finalResultNativeControls=finalResultVisualPass=false;finalResultPalePixelFraction=0;
            finalBirthdayHandoffPassed=finalBirthdayAcknowledged=finalBirthdayC19NativeTextVisible=false;finalBirthdayMemoryLines=finalBirthdayMemoryResults=0;
            endingEvidenceEvents=endingEvidenceChoices=0;
            SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+900);SessionState.SetBool(Key+"Active",true);Attach();EditorApplication.EnterPlaymode();
        }
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Log(string text,string stack,LogType type){if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(Key+"Error",text+"\n"+stack);}
        static void Need(bool yes,string text){SessionState.SetInt(Key+"Checks",SessionState.GetInt(Key+"Checks",0)+1);if(!yes)throw new InvalidOperationException(text);}
        static void Tick()
        {
            if(!Active)return;
            try
            {
                Need(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"UI audit timeout");
                Need(string.IsNullOrEmpty(SessionState.GetString(Key+"Error","")),SessionState.GetString(Key+"Error",""));
                EditorApplication.QueuePlayerLoopUpdate();
                if(Case>=Cases.Length){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish(true,"");return;}
                if(!EditorApplication.isPlaying){if(Case>=Cases.Length)Finish(true,"");return;}
                if(Cases[Case]=="final-result"&&step==3)
                {
                    TrackProgress("title-return:"+step+":"+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
                    var title=UnityEngine.Object.FindObjectsByType<FlowSceneController>(FindObjectsSortMode.None).FirstOrDefault(x=>x.screen==GameFlowScreen.Title&&x.IsReady);
                    if(title==null)return;
                    var titleView=title.GetComponentInChildren<TitleScreenView>(true);
                    var menu=titleView==null?null:(CanvasGroup)typeof(TitleScreenView).GetField("menuGroup",Flags).GetValue(titleView);
                    if(title.IsUiTransitioning||titleView==null||titleView.IsMenuTransitioning||menu==null||menu.alpha<.999f||
                        !menu.interactable||!menu.blocksRaycasts||!titleView.titlePanel.activeInHierarchy||SceneFlowCurtain.Get().Alpha>.001f)
                    {titleReadyFrame=-1;return;}
                    if(titleReadyFrame<0){titleReadyFrame=Time.frameCount;return;}
                    if(Time.frameCount<=titleReadyFrame+1)return;
                    Need(SessionState.GetBool(Key+"QueuedRan",false),"Title action did not run in OnGUI");
                    if(!Capture("final-title-return"))return;Next();return;
                }
                if(ui==null){Spawn();return;}
                ui.GetComponentInParent<FlowSceneController>()?.ApplyPresentation();
                TrackProgress(ProgressKey());
                if(ui.DrawCount<2||Time.realtimeSinceStartupAsDouble<due)return;
                Need(!ui.PersistenceEnabled,"Owner persistence must stay disabled");Need(!ui.IsSaveBlocked,"UI blocked: "+ui.Feedback);
                string name=Cases[Case];
                if(step==0){Bind(name);drawBaseline=ui.DrawCount;due=Time.realtimeSinceStartupAsDouble+.3;step=1;return;}
                if(ui.IsScreenTransitioning){visualReadyDraw=-1;readerReadyDraw=-1;readerReadyKey=null;return;}
                var native=ui.WorldCombatView;
                bool nativeOwnsFrame=(name.EndsWith("battle",StringComparison.Ordinal)||name=="team-escaped")&&
                    WorldEventService.GetView(ui.LifeRunState)?.Phase==WorldEventPhase.Battle;
                if(nativeOwnsFrame)
                {
                    // The parent deliberately returns before its own OnGUI draw counter
                    // when the shared native battle owns the frame. Wait on that owner.
                    if(native==null)return;
                    if(observedNative!=native){observedNative=native;nativeReadyDraw=native.DrawCount;return;}
                    if(native.DrawCount<=nativeReadyDraw+1)return;
                }
                else
                {
                // A transition can finish between Editor ticks. Require an actual later OnGUI repaint
                // before queuing a control or capturing its newly visible contents.
                    if(visualReadyDraw<0){visualReadyDraw=ui.DrawCount;return;}
                    if(ui.DrawCount<=drawBaseline+1||ui.DrawCount<=visualReadyDraw)return;
                }
                if(name.EndsWith("dialogue",StringComparison.Ordinal)||name=="c19-start"||name=="c20-start")
                {
                    var reader=ui.GetComponentInChildren<PrologueScreenView>(true);
                    if(!ReaderReadyForCapture(reader))return;
                    Need(!string.IsNullOrEmpty(ui.FullGamePresentationKey),"Full story reader identity missing");
                    Need(!reader.IsPageTransitioning&&reader.TextComplete&&!string.IsNullOrEmpty(reader.PresentedText)&&
                        reader.RevealedText==reader.PresentedText&&ui.DrawCount>readerReadyDraw,"Reader not fully painted before capture");
                    if(!Capture(name))return;
                    if(name.StartsWith("c",StringComparison.Ordinal))Need(ui.AdvanceFinale(),"Finale reader action");else Need(ui.AdvanceWorldStory(),"World reader action");
                    Next();return;
                }
                if(name=="festival-selection")
                {
                    if(step==1)
                    {
                        var v=WorldEventService.GetView(ui.LifeRunState);Need(v?.Choices.Count==4,"Four contest menu choices");if(!Capture(name))return;
                        QueueOwned(()=>Need(ui.ChooseWorldActivity("FESTIVAL_CONTEST:0"),"Queued native festival choice"));step=2;drawBaseline=ui.DrawCount;return;
                    }
                    Need(ui.DrawCount>drawBaseline&&SessionState.GetBool(Key+"QueuedRan",false),"Festival queued action not consumed by OnGUI");
                    Need(WorldEventService.GetView(ui.LifeRunState).Phase==WorldEventPhase.CompetitionPlayback,"Queued festival action was guarded away");Next();return;
                }
                if(name=="festival-playback")
                {
                    var c=WorldEventService.GetCompetitionView(ui.LifeRunState);Need(c!=null&&c.Rows.Count==6,"Competition rows");
                    Need(c.Rows.All(r=>r.First>=0&&r.Rank>=1),"Counter/rank display");if(c.Tick<10)return;
                    if(!Capture(name))return;Next();return;
                }
                if(name=="team-selection")
                {
                    if(step==1){QueueOwned(()=>Need(ui.ChooseWorldActivity("TEAM_PICK:FRIEND_URIYA"),"Queued first companion"));step=2;drawBaseline=ui.DrawCount;return;}
                    if(step==2)
                    {
                        Need(ui.DrawCount>drawBaseline&&SessionState.GetBool(Key+"QueuedRan",false),"Team queued action not consumed by OnGUI");
                        Need(WorldEventService.GetView(ui.LifeRunState).Choices.Count(c=>c.Selected)==1,"Queued team choice was guarded away");
                        QueueOwned(()=>Need(ui.ChooseWorldActivity("TEAM_PICK:FRIEND_DEBORAH"),"Queued second companion"));step=3;drawBaseline=ui.DrawCount;return;
                    }
                    Need(ui.DrawCount>drawBaseline&&SessionState.GetBool(Key+"QueuedRan",false),"Second queued companion action");
                    Need(WorldEventService.GetView(ui.LifeRunState).Choices.Count(c=>c.Selected)==2,"Two selected companions");
                    Need(!ui.ChooseWorldActivity("TEAM_PICK:FRIEND_TIMOTHY"),"Third companion accepted");if(!Capture(name))return;
                    Need(ui.ChooseWorldActivity("TEAM_START"),"Native team start");Next();return;
                }
                if(name=="team-escaped")
                {
                    if(step==1)
                    {
                        var escaped=ui.WorldCombatView;if(escaped==null||escaped.DrawCount<2||escaped.IsCombatInputBlocked)return;
                        Need(escaped.Session.IsFinished&&escaped.Session.Outcome==CombatOutcome.Retreat&&escaped.ShowingOutcome,"Saved successful escape did not restore native outcome");
                        if(!Capture(name))return;
                        var completed=(Action)typeof(MemoryCombatPlayTest).GetField("runCompleted",Flags).GetValue(escaped);
                        Need(completed!=null,"Native outcome footer delegate");completed();step=2;drawBaseline=ui.DrawCount;return;
                    }
                    Need(WorldEventService.GetView(ui.LifeRunState)?.CanComplete==true,"Native outcome footer did not advance to world result");
                    if(!Capture(name+"-result"))return;Next();return;
                }
                if(name.EndsWith("battle",StringComparison.Ordinal)){BattleCase(name);return;}
                if(name=="return-result")
                {Need(WorldEventService.GetView(ui.LifeRunState)?.CanAcknowledge==true,"Result phase");if(!Capture(name))return;Next();return;}
                if(name=="c19-reflection")
                {
                    if(step==1)
                    {
                        var view=EndingSequenceService.GetView(ui.LifeRunState);
                        Need(view?.IsChoice==true&&view.Choices.Length==3,"C19 native reflection must show three choices");
                        if(!Capture(name))return;
                        reflectionChoiceId=view.Choices[0].id;reflectionNodeId=view.NodeId;
                        reflectionVisitedBefore=ui.LifeRunState.EndingProgress.VisitedNodes.Count;
                        QueueOwned(()=>Need(ui.ChooseFinaleReflection(reflectionChoiceId),"Queued C19 reflection choice"));
                        step=2;drawBaseline=ui.DrawCount;return;
                    }
                    Need(ui.DrawCount>drawBaseline&&SessionState.GetBool(Key+"QueuedRan",false),"C19 queued reflection not consumed by OnGUI");
                    var state=ui.LifeRunState.EndingProgress;
                    Need(state.ReflectionChoiceId==reflectionChoiceId&&state.VisitedNodes.Count==reflectionVisitedBefore+1&&
                        state.VisitedNodes.Last()==reflectionNodeId&&state.NodeId!=reflectionNodeId,"C19 reflection choice/history not committed exactly once");
                    Need(!EndingSequenceService.TryChooseReflection(ui.LifeRunState,reflectionNodeId,reflectionChoiceId,out _),"Duplicate C19 reflection accepted");
                    Next();return;
                }
                if(name=="final-result")
                {
                    Need(EndingSequenceService.GetView(ui.LifeRunState)?.IsResult==true,"Final result phase");
                    if(!FinalResultReadyForCapture())return;
                    if(!Capture(name))return;
                    VerifyFinalResultImage();
                    QueueOwned(()=>Need(ui.FinishFinaleToTitle(),"Queued finale title return"));step=3;return;
                }
                if(name=="final-birthday-handoff"){FinalBirthdayHandoffCase();return;}
                if(name=="joint-hub")
                {Need(ui.IsRequestWorkHubOpen,"Request/work hub hidden");if(!Capture(name))return;Need(ui.OpenJointWorkChoices(),"Native joint submenu");Next();return;}
                if(name=="joint-cards")
                {
                    Need(ui.IsActivityPopupOpen&&ui.SelectedModeId==JointWorkPresentation.ModeId&&ui.RenderedPopupActivityCount==3,"Native joint three cards");
                    foreach(string id in JointWorkPresentation.ActivityIds)
                    {
                        var card=ui.Catalog.FindCard(id);Need(card!=null&&JointWorkPresentation.GrowthInput(card).TotalXp==20,"Joint XP20");
                        var resource=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset").Resolve(ui.Catalog,id);
                        Need(resource.EnergyCost==30&&resource.FatigueDelta==8&&resource.GoldDeltaBase==16,"Joint cost/reward");
                        Need(ActivityIllustrationMedia.ResourcePathFor(id).EndsWith("ART_COOPERATION_GENERIC",StringComparison.Ordinal),"Joint action image");
                    }
                    Need(ui.ActivityCardTextFits,"Joint card text overlap");if(!Capture(name))return;Next();return;
                }
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Spawn()
        {
            var template=Resources.FindObjectsOfTypeAll<HalfMonthPlanPlayTest>().FirstOrDefault(x=>x.gameObject.scene.IsValid()&&x.name!="Prepolish native UI fixture");
            Need(template!=null,"Production life template missing");ui=UnityEngine.Object.Instantiate(template,template.transform.parent);ui.name="Prepolish native UI fixture";
            Set(ui,"persistLifeProgress",false);Set(ui,"requireChiefOnboarding",false);ui.gameObject.SetActive(true);
            if(ui.CoreHost!=null)ui.CoreHost.enabled=false;
            var flow=ui.GetComponentInParent<FlowSceneController>();if(flow!=null)
            {
                var session=FlowSession.Get();session.masterVolume=0;session.effectsVolume=0;
                Set(flow,"activeLife",ui);Set(flow,"session",session);
                // The isolated controller is deliberately disabled before Start, so its
                // normal LifeSceneView.Initialize is not called. Bind only the route
                // owner references; Initialize/OpenLife would open/create save storage.
                var lifeView=flow.GetComponentInChildren<LifeSceneView>(true);
                Need(lifeView!=null,"Production life route owner missing");
                Set(lifeView,"flow",flow);Set(lifeView,"session",session);Set(lifeView,"activeLife",ui);
                Need(lifeView.ActiveLife==ui,"Life route owner must reference isolated fixture");
                var director=flow.TransitionPlan;
                if(director!=null)
                {
                    Set(director,"flow",flow);Set(director,"runtimeCurtain",SceneFlowCurtain.Get());
                    Need(!director.IsBusy,"Fixture route director unexpectedly busy");
                }
            }
            due=Time.realtimeSinceStartupAsDouble+.5;step=0;
        }
        static void Bind(string name)
        {
            visualReadyDraw=readerReadyDraw=-1;readerReadyKey=null;
            observedNative=null;nativeReadyDraw=-1;lastProgress=null;lastProgressAt=EditorApplication.timeSinceStartup;
            ui.StopAllCoroutines();Call(ui,"ReleaseFullStoryReader");Call(ui,"ReleaseWorldCombatPresentation");Set(ui,"fullStoryLocation",null);Set(ui,"fullStoryFading",false);
            RunState run;HalfMonthXpProgression progress;var cal=new LifeCalendar(3,5,4);var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            bool synthetic=!name.StartsWith("c",StringComparison.Ordinal)&&name!="final-result"&&name!="final-birthday-handoff"&&!name.StartsWith("joint",StringComparison.Ordinal);
            if(name.StartsWith("joint",StringComparison.Ordinal))
            {
                var p=PlayerState.CreateLifeInitialState(0);p.TrySetBirthday(cal,3,1);run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",p);
                progress=new HalfMonthXpProgression(cal,p,ui.Catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(ui.Catalog.FindCard(id),p.GrowthProfile),StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(ui.Catalog,id));
            }
            else
            {
                // Pick the original May-birthday controlled run explicitly. The later
                // FINAL_BIRTHDAY domain-only fixture has already completed C19/C20,
                // but deliberately contains no native birthday-result ACK at half119.
                // It therefore cannot serve as a coherent final-result UI checkpoint.
                // Never fabricate that ACK merely to make an ending screenshot pass.
                string file=name=="final-result"?Root+"/five-year-final-seed17-strategy0.json":name=="final-birthday-handoff"?Root+"/ui-fixtures/final-birthday-before-c19.json":
                    name.StartsWith("c",StringComparison.Ordinal)?Root+"/ui-fixtures/"+(name=="c19-reflection"?"c19-start":name)+".json":Root+"/world-events/ui-fixtures/"+name+".json";
                Need(File.Exists(file),"Fixture missing: "+file);string text=File.ReadAllText(file);
                if(synthetic)run=JsonUtility.FromJson<RunState>(text);else {Need(RunStateJsonSerializer.TryDeserialize(text,out run),"Actual finale checkpoint");}
                if(name=="final-result")
                {
                    Need(run.EndingProgress?.C20Completed==true&&run.Birthdays.FindAt(run.HalfMonthIndex)==null,
                        "Final-result fixture must not hide an unacknowledged same-half birthday presentation");
                }
                var policy=synthetic?new LifeResourcePolicy(100,0,100,30,0,80,new[]{100,100,100,100,100},Array.Empty<int>(),0,new[]{30,60,80},new[]{20,50,80}):resources.CreatePolicy();
                CoreXpPlanBaseline baseline=null;
                if(!synthetic){Need(CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out var owned,out _),"Actual XP baseline");baseline=owned;}
                Need(HalfMonthXpProgression.TryRestore(cal,run.PlayerState,ui.Catalog.IsKnownActivity,
                    id=>synthetic?new ActivityGrowthInput(id,(string)null,0):ProgressionActivityRules.ResolveGrowth(ui.Catalog.FindCard(id),run.ProgressionProfile),
                    StatXpOverflowPolicy.Discard,run.LifeProgress,policy,id=>synthetic?new ActivityResourceInput(id,0,5,0):resources.Resolve(ui.Catalog,id),
                    out progress,out var reason,LifeResourceCheckpoint.AllowsCoreResourceChanges(run,run.LifeProgress),baseline),"UI fixture life restore: "+reason);
            }
            if(name=="c19-reflection")
            {
                // Declared service prelude: deserialize the actual C19 entrance checkpoint
                // afresh, then advance its legal authored prefix. Never rewind node/history.
                int pages=0;
                while(true)
                {
                    var view=EndingSequenceService.GetView(run);
                    Need(view!=null&&view.EventId==EndingSequenceService.C19,"C19 reflection prelude left C19");
                    if(view.IsChoice)break;
                    Need(++pages<=100&&view.CanAdvance,"C19 reflection prelude has no reachable choice");
                    Need(EndingSequenceService.TryAdvance(run,view.NodeId,out var reason),"C19 declared service prelude: "+reason);
                }
                Need(pages>0&&string.IsNullOrEmpty(run.EndingProgress.ReflectionChoiceId),"C19 choice fixture must be unchosen after a forward-only prelude");
            }
            foreach(string tag in new[]{HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.MemoryGuideCompleteTag})run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
            Set(ui,"lifeRunState",run);Set(ui,"progression",progress);Set(ui,"configuredResources",resources.CreatePolicy());Set(ui,"saveBlocked",false);Set(ui,"loadBlocked",false);
            Call(ui,"ResetEditingUi");Set(ui,"currentScreen",name.StartsWith("joint",StringComparison.Ordinal)?PlanScreen.ActivityKinds:PlanScreen.Results);
            Set(ui,"resultActivitySlot",3);Set(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble-100);Set(ui,"visualReceiptCount",progress.Settlement?.Receipts.Count??0);
            if(name=="final-result")AuditEndingEvidenceTexts();
            if(name=="final-birthday-handoff")
            {
                var birthday=run.Birthdays.FindAt(119);
                Need(run.HalfMonthIndex==119&&progress.IsComplete&&progress.Settlement?.Receipts.Count==4&&
                    birthday?.RewardsCommitted==true&&birthday.CelebrationNumber==5&&!run.EndingProgress.HasPayload,
                    "Final-birthday checkpoint must retain actual completed480 state and unstarted C19");
                Need(!run.MemoryState.ContainsGlobalTag("TAG_UI_BIRTHDAY_RESULTS_ACK_V1_119"),"Final birthday native ACK must not be fabricated by fixture setup");
                finalBirthdayPlayerBefore=JsonUtility.ToJson(run.PlayerState);finalBirthdayOccurrenceBefore=JsonUtility.ToJson(birthday);
            }
            if(name.StartsWith("joint",StringComparison.Ordinal))
            {Need(ui.OpenRequestWorkHub(),"Open native hub");if(name=="joint-cards")Need(ui.OpenJointWorkChoices(),"Open native joint cards");}
            step=1;
        }
        static void AuditEndingEvidenceTexts()
        {
            var catalog=ui.CoreHost?.EventCatalog;Need(catalog?.CoreEvents?.Count==18,"Actual host Core18 catalog missing for ending evidence");
            var method=typeof(HalfMonthPlanPlayTest).GetMethod("EndingEvidenceText",Flags);Need(method!=null,"Actual ending evidence presenter missing");
            string snapshotBefore=JsonUtility.ToJson(ui.LifeRunState.EndingProgress.Snapshot);
            var report=new EvidenceTextReport{status="PASS",scope="Actual production EndingEvidenceText over 18 host-catalog definitions and current C01 saved-version resolution. Pure presentation probes for all72 responsibility IDs; no run history, rewards, immutable snapshot or source text changed."};
            var events=new HashSet<string>(StringComparer.Ordinal);var choices=new HashSet<string>(StringComparer.Ordinal);
            foreach(var scheduled in catalog.CoreEvents)
            {
                var definition=C01ContentVersionResolver.ForSavedState(scheduled,ui.LifeRunState);
                Need(definition!=null&&events.Add(definition.EventId.Value),"Ending evidence duplicated/missing event definition");
                if(definition.EventId.Value=="EV_CORE_C01")Need(C01SequentialContent.IsSequential(definition),"Actual current saved C01 evidence must resolve to SequentialV3");
                foreach(var set in definition.ResponsibilityChoiceSets)foreach(var choice in set.Options)
                {
                    string original=PresentationTextResolver.Resolve(definition,choice.ChoiceId.Value,"");
                    Need(!string.IsNullOrWhiteSpace(original)&&System.Text.RegularExpressions.Regex.IsMatch(original,"[가-힣]"),"Missing registered Korean responsibility source: "+choice.ChoiceId.Value);
                    Need(choices.Add(choice.ChoiceId.Value),"Duplicate actual responsibility ID in ending evidence");
                    var probe=JsonUtility.FromJson<EndingEvidence>(JsonUtility.ToJson(new EvidenceProbe{eventId=definition.EventId.Value,jobId=choice.JobId.Value,responsibilityId=choice.ChoiceId.Value}));
                    string displayed=(string)method.Invoke(ui,new object[]{probe});
                    string expected="《"+definition.DisplayName+"》 "+DialogueTextTokenResolver.Resolve(original,ui.LifeRunState);
                    Need(displayed==expected&&!displayed.Contains("의 책임을 맡았던 순간")&&!displayed.Contains("CHO_")&&!displayed.Contains("TEXT_"),"Ending evidence did not display exact registered source: "+choice.ChoiceId.Value);
                    report.rows.Add(new EvidenceTextRow{eventId=definition.EventId.Value,eventTitle=definition.DisplayName,choiceId=choice.ChoiceId.Value,text=displayed});
                }
            }
            Need(events.Count==18&&choices.Count==72,"Ending evidence must cover 18 events and 72 responsibilities");
            Need(snapshotBefore==JsonUtility.ToJson(ui.LifeRunState.EndingProgress.Snapshot),"Presentation lookup changed immutable ending snapshot");
            endingEvidenceEvents=report.events=events.Count;endingEvidenceChoices=report.choices=choices.Count;
            File.WriteAllText(SessionState.GetString(Key+"Output",Root)+"/ending-evidence-texts.json",JsonUtility.ToJson(report,true));
        }
        static void FinalBirthdayHandoffCase()
        {
            var run=ui.LifeRunState;
            if(step==1)
            {
                Need(!run.EndingProgress.HasPayload,"C19 started before native final-birthday result ACK");
                if(!ui.HasBirthdayActivityResults||ui.BirthdayVisualStage!="Results"||ui.IsBirthdayResultAnimationPlaying)return;
                if(!ui.LastPageLabels.Contains("생일 축하 결과")||ui.LastBottomActionRects.Count==0)return;
                if(!Capture("final-birthday-results"))return;
                // BirthdayResults uses the general pending-layout queue, rather
                // than the ending/world/memory identity queue. Keep that owner.
                var queue=typeof(HalfMonthPlanPlayTest).GetMethod("Queue",Flags);Need(queue!=null,"Native birthday result queue missing");
                SessionState.SetBool(Key+"QueuedRan",false);
                queue.Invoke(ui,new object[]{(Action)(()=>{Need(ui.DismissBirthdayRewards(),"Queued native fifth-birthday result Continue");SessionState.SetBool(Key+"QueuedRan",true);})});
                Need(typeof(HalfMonthPlanPlayTest).GetField("pendingUiAction",Flags).GetValue(ui)!=null,"Native birthday result action not queued");
                step=2;drawBaseline=ui.DrawCount;return;
            }
            if(!finalBirthdayAcknowledged)
            {
                Need(SessionState.GetBool(Key+"QueuedRan",false),"Native final-birthday result queue did not run");
                Need(run.MemoryState.ContainsGlobalTag("TAG_UI_BIRTHDAY_RESULTS_ACK_V1_119"),"Native final-birthday result ACK not persisted in owned fixture");
                finalBirthdayAcknowledged=true;
            }
            Need(JsonUtility.ToJson(run.PlayerState)==finalBirthdayPlayerBefore&&
                JsonUtility.ToJson(run.Birthdays.FindAt(119))==finalBirthdayOccurrenceBefore,
                "Birthday result ACK/exit or memory handoff repeated numerical birthday rewards");
            if(ui.IsBirthdayPresentation)return;
            if(ui.IsMemorySupplyPresentation)
            {
                if(ui.IsMemorySupplyResult)
                {
                    QueueOwned(()=>Need(ui.AcknowledgeMemorySupplyResult(),"Final native vested-memory result ACK"));
                    finalBirthdayMemoryResults++;drawBaseline=ui.DrawCount;return;
                }
                var memoryReader=ui.GetComponentInChildren<PrologueScreenView>(true);
                if(!ReaderReadyForCapture(memoryReader))return;
                QueueOwned(()=>Need(ui.AdvanceMemorySupplyScene(),"Final native vested-memory authored line"));
                Need(++finalBirthdayMemoryLines<=120,"Final native vested-memory handoff did not terminate");drawBaseline=ui.DrawCount;return;
            }
            if(!ui.IsFinalePresentation)
            {
                Need(!ui.IsWorldPresentation,"Final-birthday checkpoint unexpectedly contains an unhandled world occurrence");
                // A memory result returns to its real underlying activity-results
                // footer. Press its native queue again to drain the next claim/C19.
                var queue=typeof(HalfMonthPlanPlayTest).GetMethod("QueueResultProgress",Flags);Need(queue!=null,"Native final-results progress queue missing");
                queue.Invoke(ui,new object[]{(Action)(()=>Need(ui.CompleteFullCalendar(),"Native final-results Continue toward C19"))});
                drawBaseline=ui.DrawCount;return;
            }
            Need(run.EndingProgress.Phase==EndingSequencePhase.C19,"Final birthday must hand off to C19 before C20");
            Need(FullGameMemorySupply.GetNextNpcBeat(run,out var pending,out var reason)&&pending==null,"C19 started with unconsumed vested NPC memory: "+reason);
            var reader=ui.GetComponentInChildren<PrologueScreenView>(true);if(!ReaderReadyForCapture(reader))return;
            Need(!ui.IsBirthdayPresentation&&ui.BirthdayVisualStage=="None",
                "Final birthday visual owner survived C19 handoff: IsBirthdayPresentation="+ui.IsBirthdayPresentation+" Stage="+ui.BirthdayVisualStage);
            // Narrative content bypasses the general Label wrapper, so its text
            // intentionally does not populate LastPageLabels. Inspect the actual
            // active native story control rather than that unrelated label list.
            var storyText=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .FirstOrDefault(x=>x.key!=null&&x.key.Contains("/FullGameStoryText/")&&x.label!=null&&
                    x.label.text==reader.RevealedText&&NativeControlVisible(x));
            if(storyText==null)
            {
                File.WriteAllText(SessionState.GetString(Key+"Output",Root)+"/final-birthday-c19-native-diagnostic.txt",
                    "birthday="+ui.IsBirthdayPresentation+" stage="+ui.BirthdayVisualStage+" reader="+reader.RevealedText+" scene="+ui.FullGamePresentationKey);
                return;
            }
            finalBirthdayC19NativeTextVisible=true;
            if(!Capture("final-birthday-c19"))return;
            finalBirthdayHandoffPassed=true;Next();
        }
        static void BattleCase(string name)
        {
            var battle=ui.WorldCombatView;if(battle==null||battle.DrawCount<2||battle.IsCombatInputBlocked)return;
            Need(battle.IsExplorationPresentation&&battle.PresentationTextFits,"Native world combat adapter/text");
            Need((bool)battle.GetType().GetField("explorationEscapeAllowed",Flags).GetValue(battle)==(name=="team-battle"),"Native tournament/team escape availability mismatch");
            foreach(var r in battle.LastEssentialUiRects)Need(r.xMin>=-1&&r.yMin>=-1&&r.xMax<=Screen.width+1&&r.yMax<=Screen.height+1,"Native combat control outside viewport");
            if(step==1)
            {
                if(!Capture(name))return;
                    Need(battle.ChooseAxis(battle.Session.CurrentAction.Axis),"Native axis selection");Need(battle.ConfirmReviewPrimary(),"Native decision");
                    nativeReadyDraw=battle.DrawCount;step=2;due=Time.realtimeSinceStartupAsDouble+.4;return;
            }
            Need(battle.Session.CompletedTurnCount==1,"Native decision not recorded once");
            // Production motion acknowledges the reaction and advances automatically.
            // Waiting until input is unblocked means a second manual advance is invalid.
            Need(battle.Session.TurnIndex==1&&!battle.Session.AwaitingAdvance,"Native automatic turn advance missing");
            Need(WorldEventService.GetBattle(ui.LifeRunState,out var owned,out _)&&owned.TurnIndex==battle.Session.TurnIndex&&
                owned.CompletedTurnCount==battle.Session.CompletedTurnCount&&owned.AwaitingAdvance==battle.Session.AwaitingAdvance&&
                owned.Composure==battle.Session.Composure&&owned.EnemyVigor==battle.Session.EnemyVigor,"Native/owned automatic-turn state mismatch");
            if(!Capture(name+"-receipt"))return;Next();
        }
        static bool Capture(string name)
        {
            string folder=SessionState.GetString(Key+"Output",""),path=folder+"/"+name+".png";
            if(SessionState.GetString(Key+"Capture","")!=name)
            {SessionState.SetString(Key+"Capture",name);ScreenCapture.CaptureScreenshot(path);return false;}
            if(!File.Exists(path))return false;byte[] bytes;try{bytes=File.ReadAllBytes(path);}catch(IOException){return false;}
            if(bytes.Length<4000)return false;
            SessionState.SetInt(Key+"Captures",SessionState.GetInt(Key+"Captures",0)+1);return true;
        }
        static bool ReaderReadyForCapture(PrologueScreenView reader)
        {
            if(reader==null||!reader.gameObject.activeInHierarchy||reader.IsPageTransitioning)
            {readerReadyKey=null;readerReadyDraw=-1;return false;}
            // RevealNow is intentionally ignored by production while transitioning.
            // Wait first, reveal only on the settled page, then let the real reader paint.
            if(!reader.TextComplete||reader.RevealedText!=reader.PresentedText)
            {reader.RevealNow();readerReadyKey=null;readerReadyDraw=-1;return false;}
            if(string.IsNullOrEmpty(reader.PresentedText)||string.IsNullOrEmpty(reader.RevealedText))return false;
            string key=ui.FullGamePresentationKey+"|"+reader.PresentedText;
            if(readerReadyKey!=key){readerReadyKey=key;readerReadyDraw=ui.DrawCount;return false;}
            return ui.DrawCount>readerReadyDraw;
        }
        static bool FinalResultReadyForCapture()
        {
            // A domain Result plus a generic life DrawCount also passed while the
            // captured frame still contained only the outgoing joint-menu residue.
            // Require the exact result controls, their effective native opacity,
            // and two later player frames before scheduling a screenshot.
            var controls=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(x=>x.key!=null&&(x.key.Contains("/DrawFinalePresentation/")||x.key.Contains("/BottomButton/"))).ToArray();
            bool labels=ui.LastPageLabels.Contains("당신이 걸어온 길")&&ui.LastPageLabels.Contains("이제 우리가 갈 차례야.");
            var heading=controls.FirstOrDefault(x=>x.label!=null&&x.label.text=="당신이 걸어온 길");
            var resultText=controls.FirstOrDefault(x=>x.label!=null&&x.label.text.Contains(" 성향 · ")&&NativeControlVisible(x));
            var bodyText=controls.FirstOrDefault(x=>x.label!=null&&x.label.text.StartsWith("5년 동안 선택한 책임의 순간들이",StringComparison.Ordinal)&&NativeControlVisible(x));
            var footer=controls.FirstOrDefault(x=>x.button!=null&&x.label!=null&&x.label.text=="타이틀로 돌아가기"&&NativeControlVisible(x));
            bool ready=labels&&ui.LastBottomActionRects.Count>0&&NativeControlVisible(heading)&&
                NativeControlVisible(resultText)&&NativeControlVisible(bodyText)&&NativeControlVisible(footer)&&footer.button.IsInteractable();
            if(!ready)
            {
                finalResultReadyFrame=-1;
                var dump=new System.Text.StringBuilder("labels=").Append(string.Join(" | ",ui.LastPageLabels)).Append("\n");
                dump.Append("owned=").Append(ui.IsFinalePresentation).Append(" transitioning=").Append(ui.IsScreenTransitioning)
                    .Append(" contentAlpha=").Append(ui.sceneUi?.ContentOpacity).Append(" curtain=").Append(SceneFlowCurtain.Get().Alpha).Append("\n");
                foreach(var c in controls)dump.Append(c.key).Append(" active=").Append(c.gameObject.activeInHierarchy).Append(" visible=").Append(NativeControlVisible(c))
                    .Append(" text=").Append(c.label?.text).Append(" parent=").Append(c.transform.parent?.name).Append("\n");
                File.WriteAllText(SessionState.GetString(Key+"Output",Root)+"/final-result-native-diagnostic.txt",dump.ToString());
                return false;
            }
            if(finalResultReadyFrame<0){finalResultReadyFrame=Time.frameCount;return false;}
            if(Time.frameCount<=finalResultReadyFrame+2)return false;
            finalResultNativeControls=true;return true;
        }
        static bool NativeControlVisible(SceneUiControl control)
        {
            if(control==null||!control.gameObject.activeInHierarchy)return false;
            float alpha=control.label!=null?control.label.color.a:control.image!=null?control.image.color.a:1;
            for(Transform t=control.transform;t!=null;t=t.parent)
            {
                var group=t.GetComponent<CanvasGroup>();if(group!=null)alpha*=group.alpha;
                var canvas=t.GetComponent<Canvas>();if(canvas!=null&&!canvas.enabled)return false;
            }
            return alpha>=.95f;
        }
        static void VerifyFinalResultImage()
        {
            string path=SessionState.GetString(Key+"Output",Root)+"/final-result.png";
            var image=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                Need(image.LoadImage(File.ReadAllBytes(path)),"Final-result PNG did not decode");
                // The approved central result panel occupies this inner area across
                // the fixed landscape layout. Background art alone cannot satisfy
                // a mostly pale neutral panel even when it is a nonblack valid PNG.
                int x0=Mathf.FloorToInt(image.width*.24f),x1=Mathf.CeilToInt(image.width*.76f);
                int y0=Mathf.FloorToInt(image.height*.27f),y1=Mathf.CeilToInt(image.height*.73f);
                int pale=0,total=0;var pixels=image.GetPixels32();
                for(int y=y0;y<y1;y+=2)for(int x=x0;x<x1;x+=2)
                {var p=pixels[y*image.width+x];int min=Mathf.Min(p.r,Mathf.Min(p.g,p.b)),max=Mathf.Max(p.r,Mathf.Max(p.g,p.b));if(min>=214&&max-min<=40)pale++;total++;}
                finalResultPalePixelFraction=total==0?0:(float)pale/total;
                finalResultVisualPass=finalResultPalePixelFraction>=.5f;
                File.WriteAllText(SessionState.GetString(Key+"Output",Root)+"/final-result-pixel-proof.txt","paleNeutralFraction="+finalResultPalePixelFraction+"; required>=0.5; decoded="+image.width+"x"+image.height+"; exact native title/body/footer controls also required.");
                Need(finalResultVisualPass,"Final-result image has no visible central result panel: pale neutral fraction="+finalResultPalePixelFraction);
            }finally{UnityEngine.Object.Destroy(image);}
        }
        static string ProgressKey()
        {
            var world=WorldEventService.GetView(ui.LifeRunState);var battle=ui.WorldCombatView;
            var reader=ui.GetComponentInChildren<PrologueScreenView>(true);
            var contest=WorldEventService.GetCompetitionView(ui.LifeRunState);
            // Draw counters are diagnostic only: repainting a stuck screen must not
            // keep refreshing the timeout. Count semantic state/text progress instead.
            return Case+"|"+step+"|"+ui.CurrentScreen+"|"+ui.IsScreenTransitioning+"|"+world?.Phase+"|"+world?.LineIndex+
                "|"+contest?.Tick+"|"+(reader?.IsPageTransitioning??false)+"|"+(reader?.TextComplete??false)+"|"+(reader?.RevealedText?.Length??0)+
                "|"+(battle!=null)+"|"+(battle?.IsCombatInputBlocked??false)+"|"+(battle?.ShowingOutcome??false)+"|"+
                battle?.Session?.TurnIndex+"|"+battle?.Session?.CompletedTurnCount+"|"+battle?.Session?.Outcome;
        }
        static void TrackProgress(string key)
        {
            double now=EditorApplication.timeSinceStartup;
            if(lastProgress!=key){lastProgress=key;lastProgressAt=now;return;}
            if(now-lastProgressAt<=45)return;
            var battle=ui?.WorldCombatView;var reader=ui?.GetComponentInChildren<PrologueScreenView>(true);
            throw new TimeoutException("45s without semantic UI progress. Case="+Cases[Case]+" Step="+step+
                " ParentDraw="+(ui?.DrawCount??-1)+" ParentBaseline="+drawBaseline+
                " NativeDraw="+(battle?.DrawCount??-1)+" NativeBaseline="+nativeReadyDraw+
                " Transition="+(ui?.IsScreenTransitioning??false)+" ReaderTransition="+(reader?.IsPageTransitioning??false)+
                " TextComplete="+(reader?.TextComplete??false)+" Revealed="+(reader?.RevealedText?.Length??0)+
                "/"+(reader?.PresentedText?.Length??0)+" Semantic="+key);
        }
        static void Next(){Case++;step=0;SessionState.SetString(Key+"Capture","");if(Case>=Cases.Length)EditorApplication.ExitPlaymode();else due=Time.realtimeSinceStartupAsDouble+.25;}
        static void Set(object target,string name,object value){var field=target.GetType().GetField(name,Flags);Need(field!=null,"Fixture field: "+name);field.SetValue(target,value);}
        static void Call(object target,string name){var method=target.GetType().GetMethod(name,Flags);Need(method!=null,"Fixture method: "+name);method.Invoke(target,null);}
        static void QueueOwned(Action action)
        {
            var method=typeof(HalfMonthPlanPlayTest).GetMethod("QueueOwnedStoryAction",Flags);Need(method!=null,"Owned story queue missing");
            SessionState.SetBool(Key+"QueuedRan",false);method.Invoke(ui,new object[]{(Action)(()=>{action();SessionState.SetBool(Key+"QueuedRan",true);})});
            Need(typeof(HalfMonthPlanPlayTest).GetField("pendingUiAction",Flags).GetValue(ui)!=null,"Owned action was rejected before queue");
        }
        static void Finish(bool ok,string error)
        {
            if(ok&&(Case!=Cases.Length||SessionState.GetInt(Key+"Captures",0)!=Cases.Length+5||!finalBirthdayHandoffPassed||!finalResultVisualPass||endingEvidenceEvents!=18||endingEvidenceChoices!=72)){ok=false;error="Required cases/screenshots, exact ending evidence or final visual handoff proof missing.";}
            string folder=SessionState.GetString(Key+"Output",Root);var report=new Report{status=ok?"PASS":"FAIL",error=error,
                checks=SessionState.GetInt(Key+"Checks",0),cases=Case,screenshots=SessionState.GetInt(Key+"Captures",0),usesSyntheticWorldFixtures=true,usesActualFinaleFixtures=true,nativeOnGUI=true,
                finalResultNativeControls=finalResultNativeControls,finalResultVisualPass=finalResultVisualPass,finalResultPalePixelFraction=finalResultPalePixelFraction,
                finalBirthdayHandoffPassed=finalBirthdayHandoffPassed,finalBirthdayAcknowledged=finalBirthdayAcknowledged,
                finalBirthdayC19NativeTextVisible=finalBirthdayC19NativeTextVisible,
                finalBirthdayMemoryLines=finalBirthdayMemoryLines,finalBirthdayMemoryResults=finalBirthdayMemoryResults,
                endingEvidenceEvents=endingEvidenceEvents,endingEvidenceChoices=endingEvidenceChoices,
                finalResultFixture="five-year-final-seed17-strategy0.json",
                finalBirthdayPresentationScope="Final-result image uses the original May-birthday actual480-run checkpoint. Separate actual final-birthday-before-c19 checkpoint replays only native result Continue, exit and C19 handoff, without reward replay, rewind or fabricated birthday ACK. Its domain source already drained vested NPC claims; native memory line/result counts are reported as observed, including zero. Physical device input remains outside this proof.",
                scope="Actual production life template, native full-story reader/world panels/native combat UI and joint menu3 cards; world inputs are synthetic0XP service fixtures; C19/C20/result inputs are actual controlled480-run checkpoints. C19 reflection uses a declared forward-only legal service prelude, then the native queued choice. No Owner save or natural-player acceptance claim."};
            report.images=Directory.Exists(folder)?Directory.GetFiles(folder,"*.png").Select(Path.GetFileName).OrderBy(x=>x).ToList():new List<string>();
            File.WriteAllText(folder+"/ui-audit.json",JsonUtility.ToJson(report,true));
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,SessionState.GetBool(Key+"OldFullAlpha",false));EditorSettings.enterPlayModeOptionsEnabled=SessionState.GetBool(Key+"OldPlayOptions",false);
            SessionState.SetString("UDT3.Audit.SaveFileOverride",SessionState.GetString(Key+"OldAuditSlot",""));
            Debug.Log("PREPOLISH_FULL_UI "+report.status+" Cases="+Case+" PNG="+report.screenshots+" "+error);EditorApplication.Exit(ok?0:1);
        }
    }
}
#endif
