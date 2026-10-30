#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.UI;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class FirstWorkPlayAudit
    {
        const string Key = "UDT3.FirstWorkAudit.";
        const string Work = "ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT";
        static HalfMonthPlanPlayTest life;
        static HalfMonthPlanPlayTest template;
        static string file;
        static int checks, testCase;
        static int phase { get => SessionState.GetInt(Key+"Phase",0); set => SessionState.SetInt(Key+"Phase",value); }
        static double deadline;
        static string expectedPlayer, expectedRelation, expectedJob;
        static FirstWorkPlayAudit() { if (SessionState.GetBool(Key, false)) EditorApplication.update += Tick; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            EditorSettings.enterPlayModeOptionsEnabled = false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life), OpenSceneMode.Single);
            if (File.Exists("Tools/first-work-result.png")) File.Delete("Tools/first-work-result.png");
            var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
            view.position = new Rect(80,60,1280,800); view.Show(); view.Focus();
            SessionState.SetBool(Key, true);
            phase=0;
            SessionState.SetFloat(Key+"Start", (float)EditorApplication.timeSinceStartup);
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }
        static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
        static HalfMonthPlanPlayTest Spawn()
        {
            var ui = UnityEngine.Object.Instantiate(template, template.transform.parent);
            var serialized = new SerializedObject(ui);
            serialized.FindProperty("lifeSaveFileName").stringValue = file;
            serialized.FindProperty("dialogueCharactersPerSecond").floatValue = 100000;
            serialized.FindProperty("enableVisitAbsenceTest").boolValue = testCase == 1;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            ui.ConfigureFlowOnboarding(); ui.ConfigureInitialIdentity("첫품삯검수",3,5);
            ui.gameObject.SetActive(true);
            Check(!ui.IsSaveBlocked,"Save restore blocked");
            return ui;
        }
        static void Stop() { life.gameObject.SetActive(false); UnityEngine.Object.Destroy(life.gameObject); }
        static void Fill(params string[] activities)
        {
            Check(life.OpenSchedule(),"Schedule did not open");
            for (int i=0;i<activities.Length;i++)
                Check(life.SelectSlot(i) && life.SelectMode(life.Catalog.FindCard(activities[i]).ModeId.Value) &&
                    life.ChooseActivity(activities[i]),"Card placement failed: "+activities[i]);
            Check(life.ConfirmPlan(),"Plan confirmation failed: "+life.Feedback);
            Check(life.ApplySlotXp(0),"First action failed: "+life.Feedback);
        }
        static void Tick()
        {
            if (!SessionState.GetBool(Key,false)) return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key+"Start",0)>240) throw new TimeoutException("First work audit timeout");
                if (phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    File.WriteAllText("Tools/first-work-validation.json","{\"status\":\"PASS\",\"cases\":3,\"checks\":"+SessionState.GetInt(Key+"Checks",0)+",\"actualPlay\":true,\"diskResume\":true,\"duplicateRewardsBlocked\":true}");
                    SessionState.SetBool(Key,false); Debug.Log("[UDT3] FIRST WORK PLAY AUDIT PASS | Checks:"+SessionState.GetInt(Key+"Checks",0));
                    EditorApplication.Exit(0); return;
                }
                if (!EditorApplication.isPlaying) return;
                if (life == null)
                {
                    var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                    if (flow == null || !flow.IsReady || flow.ActiveLife == null || FlowScreenFade.Get().IsBusy) return;
                    template=flow.lifeTemplate; flow.ActiveLife.gameObject.SetActive(false);
                    file="first_work_"+Guid.NewGuid().ToString("N")+".json";
                    life=Spawn(); phase=0;
                }
                if(life.IsSaveBlocked) throw new InvalidOperationException("Unexpected save block: "+life.Feedback);
                if(phase==0)
                {
                    Check(life.CurrentScreen==PlanScreen.Home,"Fresh life must enter Home");
                    string beforeHome=JsonUtility.ToJson(life.Player);
                    Check(!life.OpenHomePanel(PlanScreen.Stats) && !life.OpenSchedule(),"Onboarding must only allow Visit");
                    Check(life.HasUnreadActivityMenu("VISIT") && life.ActivityMenuEventCount("VISIT")==1 && life.ActivityMenuEventCount("WORK")==0,"Initial notification must be Visit only");
                    Check(beforeHome==JsonUtility.ToJson(life.Player) && life.HalfMonthOffset==0,"Home navigation mutated resources or date");
                    Check(life.Player.Gold==0 && !life.IsActivityAvailable(Work),"Initial work/Gold invalid");
                    Check(life.OpenChiefOnboardingVisitPicker(),"Chief picker entry");
                    Check(!life.HasUnreadActivityMenu("VISIT") && life.ActivityMenuEventCount("VISIT")==1,"Opening the chief menu must acknowledge its badge");
                    Check(RunStateFileStore.TryLoad(life.LifeSavePath,out var readSave,out _) && readSave.MemoryState.ContainsGlobalTag(HalfMonthPlanPlayTest.ChiefVisitMenuSeenTag),"Chief badge acknowledgement must survive saving");
                    Check(beforeHome==JsonUtility.ToJson(life.Player) && life.HalfMonthOffset==0,"Reading an alert must not consume resources or time");
                    Check(life.StartChiefOnboarding(),"Chief dialogue entry");
                    int guard=0;
                    while(life.IsChiefOnboardingPending && guard++<200)
                        Check(life.IsChiefOnboardingChoosing ? life.ChooseChiefOnboarding(0) : life.AdvanceChiefOnboarding(),"Chief progression");
                    foreach(var panel in new[]{PlanScreen.Stats,PlanScreen.Items,PlanScreen.Relations,PlanScreen.MemoryCards}) { Check(life.OpenHomePanel(panel) && life.ReturnHome(),"Read-only home navigation after chief"); }
                    Check(life.HasUnreadActivityMenu("VISIT") && life.ActivityMenuEventCount("VISIT")==13,"Chief completion must reveal new regular visits");
                    Check(!life.HasUnreadActivityMenu("WORK"),"Locked work must not produce unread alert");
                    Check(!life.IsActivityAvailable(Work) && !life.SelectMode("WORK"),"Chief opened paid work");
                    Fill(testCase==2 ? "ACT_VISIT_INNKEEPER" : "ACT_VISIT_BLACKSMITH", "ACT_REST_HOME", "ACT_REST_HOME", "ACT_REST_HOME");
                    Check(!life.IsActivityAvailable(Work),"Visit reservation opened work");
                    phase=1; return;
                }
                if(phase==1)
                {
                    Check(!life.IsActivityAvailable(Work),"Work became usable in the same half-month");
                    if(life.IsVisitPresentation)
                    {
                        if(!life.IsVisitReady) return;
                        var dialogue=life.RoutineDialogue;
                        if(dialogue!=null && !dialogue.IsComplete && dialogue.CurrentNode.Kind=="Choice")
                            Check(life.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId),"Visit choice");
                        else Check(life.FinishVisitPresentation(),"Visit advance: "+life.Feedback);
                        return;
                    }
                    if(life.IsGrowthAnimationPlaying || life.IsScreenTransitioning) return;
                    if(!life.Settlement.IsComplete) { Check(life.AdvanceActivity(),"Rest progression"); return; }
                    Check(life.ContinueAfterResults() && life.HalfMonthOffset==1,"Next half-month failed");
                    Check(life.CurrentScreen==PlanScreen.Home,"Finished activities must return Home");
                    Check(life.Player.Gold==0,"Visiting paid Gold");
                    if(testCase!=0)
                    {
                        Check(!life.IsActivityAvailable(Work) && !life.SelectMode("WORK"),"Absence/other NPC opened work");
                        Stop(); testCase++;
                        if(testCase==3) { SessionState.SetInt(Key+"Checks",checks); phase=99; EditorApplication.ExitPlaymode(); return; }
                        file="first_work_"+Guid.NewGuid().ToString("N")+".json"; life=Spawn(); phase=0; return;
                    }
                    Check(life.IsActivityAvailable(Work) && life.IsActivityModeOpen("WORK"),"Actual first visit did not unlock next plan");
                    Check(life.HasUnreadActivityMenu("WORK") && life.ActivityMenuEventCount("WORK")==1,"Newly unlocked work must show unread alert with one event");
                    Check(life.OpenSchedule() && life.OpenSlotPicker(0) && life.ChooseActivityKind("WORK"),"Work picker failed");
                    Check(!life.HasUnreadActivityMenu("WORK") && life.ActivityMenuEventCount("WORK")==1,"Viewed work must show its numeric count");
                    deadline=EditorApplication.timeSinceStartup+.5; phase=7; return;
                }
                if(phase==7 || phase==8 || phase==9)
                {
                    if(EditorApplication.timeSinceStartup<deadline || life.IsScreenTransitioning) return;
                    Check(life.RenderedPopupActivityCount>0 && life.ActivityCardTextFits,"Role typography card text overflow, phase "+phase);
                    if(phase==7) ScreenCapture.CaptureScreenshot("Tools/work-picker-role-fonts.png");
                    Check(life.CloseActivityPopup(),"Picker close failed");
                    if(phase<9)
                    {
                        Check(life.ChooseActivityKind(phase==7 ? "LEARN" : "TRAIN_SELF"),"Learning/training picker failed");
                        phase++; deadline=EditorApplication.timeSinceStartup+.5; return;
                    }
                    expectedJob=JsonUtility.ToJson(life.LifeRunState.JobEvidenceState);
                    Fill(Work,Work,"ACT_REST_HOME","ACT_REST_HOME");
                    Check(life.Player.Gold==14 && life.Player.Fatigue==8 && life.Player.EnergyBudgetCurrent==77,"First work resource result");
                    Check(life.Settlement.Receipts[0].AwardedXp==10,"First work XP");
                    Check(life.LifeRunState.RelationStates.GetFamiliarityOrDefault("NPC_BLACKSMITH")==2,"Work familiarity not applied");
                    Check(life.LifeRunState.RelationStates.GetStageOrDefault("NPC_BLACKSMITH")==0 &&
                        life.LifeRunState.RelationStates.Find("NPC_BLACKSMITH").TrustEvidenceIds.Count==0,"Work invented Trust/Stage");
                    Check(expectedJob==JsonUtility.ToJson(life.LifeRunState.JobEvidenceState),"Work awarded Job evidence");
                    Check(life.CurrentPresentationNpcId=="NPC_BLACKSMITH","Work media owner");
                    expectedPlayer=JsonUtility.ToJson(life.Player); expectedRelation=JsonUtility.ToJson(life.LifeRunState.RelationStates);
                    Check(!life.ApplySlotXp(0) && expectedPlayer==JsonUtility.ToJson(life.Player) && expectedRelation==JsonUtility.ToJson(life.LifeRunState.RelationStates),"Duplicate work rewards");
                    deadline=EditorApplication.timeSinceStartup+2; phase=2; return;
                }
                if(phase==2)
                {
                    if(EditorApplication.timeSinceStartup<deadline || life.IsGrowthAnimationPlaying) return;
                    ScreenCapture.CaptureScreenshot("Tools/first-work-result.png"); phase=3; return;
                }
                if(phase==3)
                {
                    if(!File.Exists("Tools/first-work-result.png"))return;
                    Stop(); life=Spawn();
                    Check(expectedPlayer==JsonUtility.ToJson(life.Player) && expectedRelation==JsonUtility.ToJson(life.LifeRunState.RelationStates),"Disk resume changed rewards");
                    Check(life.IsActivityAvailable(Work) && !life.ApplySlotXp(0),"Resume relocked/repaid work");
                    Check(!life.HasUnreadActivityMenu("WORK"),"Disk resume must not repeat a read work notification");
                    phase=4; return;
                }
                if(phase==4)
                {
                    if(life.IsGrowthAnimationPlaying || life.IsScreenTransitioning) return;
                    Check(life.AdvanceActivity(),"Repeat work failed");
                    Check(life.Player.Gold==28 && life.Player.Fatigue==16 && life.Player.EnergyBudgetCurrent==54 && life.Settlement.Receipts[1].AwardedXp==10,"Repeat work decayed/cost mismatch");
                    Check(life.LifeRunState.RelationStates.GetFamiliarityOrDefault("NPC_BLACKSMITH")==4,"Repeat familiarity failed");
                    expectedPlayer=JsonUtility.ToJson(life.Player); expectedRelation=JsonUtility.ToJson(life.LifeRunState.RelationStates);
                    Stop(); life=Spawn();
                    Check(expectedPlayer==JsonUtility.ToJson(life.Player) && expectedRelation==JsonUtility.ToJson(life.LifeRunState.RelationStates) && !life.ApplySlotXp(1),"Repeat disk resume/duplicate mismatch");
                    Stop(); testCase=1; file="first_work_"+Guid.NewGuid().ToString("N")+".json"; life=Spawn(); phase=0;
                }
            }
            catch(Exception e) { SessionState.SetBool(Key,false); Debug.LogError("[UDT3] FIRST WORK PLAY AUDIT FAIL: "+e); EditorApplication.Exit(1); }
        }
    }
}
#endif
