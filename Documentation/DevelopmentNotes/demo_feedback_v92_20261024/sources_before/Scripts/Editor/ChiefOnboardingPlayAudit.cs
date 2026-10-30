#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class ChiefOnboardingPlayAudit
    {
        const string Key = "UDT3.ChiefOnboardingAudit.";
        static int checks;
        static ChiefOnboardingPlayAudit() { if (SessionState.GetBool(Key + "Active", false)) EditorApplication.update += Tick; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            if (File.Exists("Tools/chief-onboarding-in-game.png")) File.Delete("Tools/chief-onboarding-in-game.png");
            EditorSettings.enterPlayModeOptionsEnabled = false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title), OpenSceneMode.Single);
            Debug.Log("[UDT3] CHIEF ONBOARDING AUDIT START");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                view.position = new Rect(80, 60, 1280, 800); view.Show(); view.Focus();
            }
            SessionState.SetBool(Key + "Active", true);
            SessionState.SetInt(Key + "Stage", 0);
            SessionState.SetFloat(Key + "Start", (float)EditorApplication.timeSinceStartup);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowSceneController.ScenePath(GameFlowScreen.Title));
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }
        static void Check(bool condition, string message) { checks++; if (!condition) throw new InvalidOperationException(message); }
        static void Tick()
        {
            if (!SessionState.GetBool(Key + "Active", false)) return;
            try
            {
                if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + "Start", 0) > 180) throw new TimeoutException();
                int stage = SessionState.GetInt(Key + "Stage", 0);
                EditorApplication.QueuePlayerLoopUpdate();
                if (stage == 5 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    File.WriteAllText("Tools/chief-onboarding-validation.json", "{\"status\":\"PASS\",\"routes\":9,\"checks\":" + SessionState.GetInt(Key+"Checks",0) + ",\"actualPlay\":true,\"zeroSlot\":true,\"noRewards\":true,\"lockedAndUnlockedDiskResume\":true}");
                    SessionState.SetBool(Key + "Active", false); Debug.Log("[UDT3] CHIEF ONBOARDING PLAY AUDIT PASS | Routes9 | NoCosts | Resume | Checks:" + SessionState.GetInt(Key+"Checks",0)); EditorApplication.Exit(0); return;
                }
                if (!EditorApplication.isPlaying) return;
                var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if (flow == null || !flow.IsReady || FlowScreenFade.Get().IsBusy) return;
                if (stage == 0 && flow.screen == GameFlowScreen.Title) { SessionState.SetInt(Key + "Stage", 1); flow.NewGame(); }
                else if (stage == 1 && flow.screen == GameFlowScreen.CharacterCreation)
                { flow.nameInput.text = "촌장검수"; flow.monthInput.value = 2; flow.dayInput.value = 4; SessionState.SetInt(Key + "Stage", 2); flow.ConfirmCharacter(); }
                else if (stage == 2 && flow.screen == GameFlowScreen.Prologue)
                { SessionState.SetInt(Key + "Stage", 3); flow.BeginLife(); }
                else if (stage == 3 && flow.screen == GameFlowScreen.Life && flow.ActiveLife != null)
                {
                    Check(flow.ActiveLife.IsChiefOnboardingPending, "Flow bypassed chief gate");
                    Check(flow.ActiveLife.Player.Gold == 0 && flow.ActiveLife.Player.Fatigue == 0 && flow.ActiveLife.Player.EnergyBudgetCurrent == 100, "Initial resources");
                    for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) AuditRoute(flow.lifeTemplate, a, b);
                    SessionState.SetInt(Key + "Checks", checks);
                    SessionState.SetInt(Key + "Stage", 4);
                    if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                        ScreenCapture.CaptureScreenshot("Tools/chief-onboarding-in-game.png");
                }
                else if (stage == 4)
                {
                    if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null && !File.Exists("Tools/chief-onboarding-in-game.png")) return;
                    SessionState.SetInt(Key + "Stage", 5); EditorApplication.ExitPlaymode();
                }
            }
            catch (Exception e) { SessionState.SetBool(Key + "Active", false); Debug.LogError("[UDT3] CHIEF ONBOARDING PLAY AUDIT FAIL: " + e); EditorApplication.Exit(1); }
        }
        static HalfMonthPlanPlayTest Spawn(HalfMonthPlanPlayTest template, string file)
        {
            var life = UnityEngine.Object.Instantiate(template, template.transform.parent);
            var serialized = new SerializedObject(life);
            serialized.FindProperty("lifeSaveFileName").stringValue = file;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            life.ConfigureFlowOnboarding(); life.ConfigureInitialIdentity("분기검수", 3, 5);
            life.gameObject.SetActive(true);
            Check(!life.IsSaveBlocked, "Spawn/restore failed");
            return life;
        }
        static void Stop(HalfMonthPlanPlayTest life) { life.gameObject.SetActive(false); UnityEngine.Object.Destroy(life.gameObject); }
        static void AuditRoute(HalfMonthPlanPlayTest template, int first, int second)
        {
            string file = "chief_audit_" + Guid.NewGuid().ToString("N") + ".json";
            var life = Spawn(template, file);
            Check(life.IsChiefOnboardingPending && !life.OpenSchedule() && !life.SelectMode("TRAIN_SELF") && !life.ConfirmPlan(), "Actions bypassed gate");
            Check(life.IsActivityModeOpen("VISIT"), "First visit button disabled");
            foreach (var mode in new[] { "TRAIN_SELF", "WORK", "LEARN", "REST_HOME", "REST_FRIEND", "EXPLORE", "REQUEST_WORK" })
                Check(!life.IsActivityModeOpen(mode), "First menu exposed " + mode);
            Check(!life.StartChiefOnboarding() && !life.ChooseChiefOnboarding(0) && !life.AdvanceChiefOnboarding(), "Premature completion");
            Check(life.OpenChiefOnboardingVisitPicker() && life.StartChiefOnboarding(), "Chief entry");
            Check(life.CurrentPresentationNpcId == "NPC_CHIEF", "Chief media owner");
            if (first == 0 && second == 0)
            {
                Stop(life); life = Spawn(template, file);
                Check(life.IsChiefOnboardingPending && !life.OpenSchedule() && life.ChiefOnboardingNodeId == null, "Incomplete resume unlocked menus");
                Check(life.OpenChiefOnboardingVisitPicker() && life.StartChiefOnboarding(), "Incomplete re-entry");
            }
            string beforePlayer = JsonUtility.ToJson(life.Player);
            string beforeLife = JsonUtility.ToJson(life.Progression.CaptureState());
            string beforeRelation = JsonUtility.ToJson(life.LifeRunState.RelationStates);
            string beforeDialogue = JsonUtility.ToJson(life.LifeRunState.RoutineDialogue);
            string beforeJob = JsonUtility.ToJson(life.LifeRunState.JobEvidenceState);
            int guard = 0;
            while (life.IsChiefOnboardingPending && guard++ < 200)
            {
                if (life.IsChiefOnboardingChoosing)
                    Check(life.ChooseChiefOnboarding(life.ChiefOnboardingNodeId == "FIRST" ? first : second), "Choice failed");
                else Check(life.AdvanceChiefOnboarding(), "Advance failed");
            }
            Check(!life.IsChiefOnboardingPending && life.OpenSchedule(), "Menus did not open");
            Check(life.IsActivityModeOpen("TRAIN_SELF") && life.IsActivityModeOpen("VISIT") && life.IsActivityModeOpen("REST_HOME"), "Available modes stayed disabled");
            foreach (var mode in new[] { "WORK", "REST_FRIEND", "EXPLORE", "REQUEST_WORK" })
                Check(!life.IsActivityModeOpen(mode) && !life.SelectMode(mode), "Empty mode was clickable: " + mode);
            Check(life.CurrentPresentationNpcId == "", "Chief media did not return to life");
            Check(!life.AdvanceChiefOnboarding(), "Duplicate completion");
            Check(beforePlayer == JsonUtility.ToJson(life.Player) && beforeLife == JsonUtility.ToJson(life.Progression.CaptureState()), "Cost/time/XP changed");
            Check(beforeRelation == JsonUtility.ToJson(life.LifeRunState.RelationStates) && beforeDialogue == JsonUtility.ToJson(life.LifeRunState.RoutineDialogue) && beforeJob == JsonUtility.ToJson(life.LifeRunState.JobEvidenceState), "General visit/relationship/job rewards changed");
            Check(!life.LifeRunState.MemoryState.ContainsGlobalTag("TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED"), "Empathy unlocked");
            Stop(life); life = Spawn(template, file);
            Check(!life.IsChiefOnboardingPending && life.OpenSchedule(), "Completed resume relocked menus");
            Check(life.Player.Gold == 0 && life.Settlement == null && life.HalfMonthOffset == 0, "Resume state changed");
            Stop(life);
        }
    }
}
#endif
