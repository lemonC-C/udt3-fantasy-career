#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Four real Play entries through the production life UI, with isolated save backup/restore.</summary>
    [InitializeOnLoad]
    public static class LifePersistencePlayModeAudit
    {
        private const string Prefix = "UDT3.LifePersistencePlayAudit.";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string C01 = "EV_CORE_C01";
        private static readonly string[] Activities = { Training, Training, Agility, Rest };
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");
        private static int Stage => SessionState.GetInt(Prefix + "Stage", 0);
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStart", 0);
        static LifePersistencePlayModeAudit()
        {
            if (!Active) return;
            if (SessionState.GetBool(Prefix + "ReloadRequested", false))
                SessionState.SetBool(Prefix + "ReloadObserved", true);
            Attach();
        }

        // Invoke with a graphics device, without -quit and without -udtLifeMemoryAudit.
        public static void Execute()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Check(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "C02ResponsibilityConfirm" &&
                Path.GetFileName(persistent) == "C02ResponsibilityConfirm" && Path.GetFileName(Path.GetDirectoryName(persistent)) == "UDT3_AutomatedAudit",
                "Persistence Play audit requires the disposable isolated audit project.");
            Check(Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeMemoryAudit") < 0, "Persistence Play audit cannot run with memory-only override.");
            Check(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Persistence Play audit requires a graphics device.");
            Check(!Active, "Persistence Play audit already running.");
            Put("Error", "");
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("DefaultSaveBefore", Fingerprint(RunStateFileStore.GetDebugSavePath()));
            Put("LifeBefore", Fingerprint(LifePath));
            string screenshotDirectory = Argument("-lifeScreenshotDirectory");
            Check(string.IsNullOrEmpty(screenshotDirectory) || Path.IsPathRooted(screenshotDirectory), "Life screenshot directory must be absolute.");
            Put("ScreenshotDirectory", string.IsNullOrEmpty(screenshotDirectory) ? "" : Path.GetFullPath(screenshotDirectory));
            SessionState.SetInt(Prefix + "ScreenshotCount", 0);
            foreach (string name in new[] { "01-life-new-calendar", "02-life-resumed-resource-result", "03-life-next-date-calendar" })
            { SessionState.SetBool(Prefix + "Captured." + name, false); Put("CaptureRequested." + name, ""); }
            for (int i = 0; i < 3; i++) Backup(FileAt(i), i);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 240f);
            SessionState.SetInt(Prefix + "EntryCount", 0);
            SessionState.SetBool(Prefix + "IoRetryPass", false);
            SessionState.SetBool(Prefix + "ReloadRequested", false);
            SessionState.SetBool(Prefix + "ReloadObserved", false);
            SessionState.SetBool(Prefix + "ReturnReloadPass", false);
            Attach();
            try
            {
                for (int i = 0; i < 3; i++) if (File.Exists(FileAt(i))) File.Delete(FileAt(i));
                SetStage(10);
                EditorApplication.delayCall += EnterPlay;
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlayState; EditorApplication.playModeStateChanged += OnPlayState;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }
        private static void EnterPlay()
        {
            if (!Active) return;
            try { ShowGameView(); HalfMonthPlanPlayTestMenu.StartPlanTest(); }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void OnPlayState(PlayModeStateChange state)
        {
            if (!Active || state != PlayModeStateChange.EnteredPlayMode) return;
            try
            {
                if (Stage == 31 && SessionState.GetBool(Prefix + "ReloadRequested", false)) return;
                Check(Stage == 10 || Stage == 20 || Stage == 30 || Stage == 40, "Unexpected Play entry.");
                SessionState.SetInt(Prefix + "EntryCount", SessionState.GetInt(Prefix + "EntryCount", 0) + 1);
                SessionState.SetInt(Prefix + "Substage", 0);
                SetStage(Stage + 1);
                ShowGameView();
            }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void Tick()
        {
            if (!Active) return;
            try
            {
                if (Stage == 99)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed > 12) Finish(false);
                    return;
                }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "Four-entry persistence Play audit timed out.");
                Check(Get("Error") == "", "Unexpected Unity error: " + Get("Error"));
                if (Stage == 12 || Stage == 22 || Stage == 32 || Stage == 42)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .5) return;
                    Check(Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultSaveBefore"), "Life Play wrote the original Core debug slot.");
                    if (Stage == 42) { Finish(true); return; }
                    SetStage(Stage + 8);
                    EditorApplication.delayCall += EnterPlay;
                    return;
                }
                if (!EditorApplication.isPlaying || Elapsed < .35 || Stage % 10 == 0) return;
                bool awaitingReload = Stage == 31 && SessionState.GetInt(Prefix + "Substage", 0) == 10;
                if (awaitingReload && !SessionState.GetBool(Prefix + "ReloadObserved", false))
                { Check(Elapsed < 30, "Requested script reload was not observed by InitializeOnLoad."); return; }
                HalfMonthPlanPlayTest ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                if (awaitingReload && (ui == null || !ui.PersistenceEnabled || ui.IsSaveBlocked || ui.Progression == null ||
                    ui.LifeRunState == null || ui.CoreHost == null || !ui.CoreHost.IsCoreActive || ui.CoreHost.CoreRunner == null ||
                    ui.CoreHost.CoreUi == null || !ui.CoreHost.CanReturnToLife))
                { Check(Elapsed < 30, "Return-failure script reload did not restore the active completed Core and unblock its return."); return; }
                Check(ui != null && ui.PersistenceEnabled && !ui.IsSaveBlocked && ui.Progression != null && ui.LifeRunState != null,
                    "Live persistent plan controller did not initialize.");
                Check(ui.LifeSavePath == LifePath, "UI uses an unexpected life save path.");
                // Core mode disables plan drawing; its own draw loop is checked at entry3.
                if (Stage != 31 && ui.DrawCount == 0) { Check(Elapsed < 15, "Actual life OnGUI did not repaint."); return; }
                if (Stage == 11) FirstEntry(ui);
                else if (Stage == 21) SecondEntry(ui);
                else if (Stage == 31) ThirdEntry(ui);
                else if (Stage == 41) FourthEntry(ui);
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void FirstEntry(HalfMonthPlanPlayTest ui)
        {
            Check(ui.HalfMonthOffset == 0 && ui.Settlement == null && !ui.Plan.IsConfirmed && ui.Player.Gold == 60,
                "Fresh life state is not date0/empty/60G.");
            Resources(ui.Player, 60, 0, 100);
            if (SessionState.GetInt(Prefix + "Substage", 0) == 0)
            {
                Check(ui.OpenSchedule(), "Schedule opening failed.");
                SessionState.SetInt(Prefix + "Substage", 1);
                SessionState.SetInt(Prefix + "CalendarDraw", ui.DrawCount);
                return;
            }
            if (ui.DrawCount <= SessionState.GetInt(Prefix + "CalendarDraw", 0)) return;
            if (!CaptureOnce("01-life-new-calendar")) return;
            Put("FirstController", ui.GetEntityId().ToString());
            for (int i = 0; i < 4; i++)
            {
                string mode = i == 3 ? "REST_HOME" : "TRAIN_SELF";
                Check(ui.OpenSlotPicker(i) && ui.OpenActivityPopup(mode) && ui.PickActivityAndReturn(Activities[i]), "Real card selection failed at " + i);
                RunState draft = ReadLife();
                Check(!draft.LifeProgress.IsConfirmed && draft.LifeProgress.ActivityIds[i] == Activities[i] && draft.LifeProgress.Settlement == null,
                    "Draft interaction did not persist without XP.");
            }
            Check(ui.ExecuteSelectedPlan() && ui.Settlement.NextSlotIndex == 1 && ui.ResultActivitySlot == 0,
                "Execute did not settle exactly the first activity.");
            Check(!ui.AdvanceActivity(), "Next activity bypassed first presentation.");
            Progress(ui.Player, "STAT_STAMINA", 11, 0);
            Resources(ui.Player, 60, 4, 82);
            CheckDiskEqualsUi(ui);
            Put("FirstPlayer", JsonUtility.ToJson(ui.Player));
            Put("FirstSnapshot", JsonUtility.ToJson(ui.Progression.CaptureState()));
            Debug.Log("[UDT3] LIFE PERSISTENCE PLAY CHECK | Entry:1 | DraftSaved:4 | AppliedSlots:1 | NextBlockedDuringAnimation:PASS");
            ExitPlay(12);
        }

        private static void SecondEntry(HalfMonthPlanPlayTest ui)
        {
            int sub = SessionState.GetInt(Prefix + "Substage", 0);
            if (sub == 0)
            {
                Check(ui.GetEntityId().ToString() != Get("FirstController"), "Play restart reused the old controller object.");
                Check(ui.HalfMonthOffset == 0 && ui.CurrentScreen == PlanScreen.Results && ui.ResultActivitySlot == 0 &&
                    ui.Settlement != null && ui.Settlement.NextSlotIndex == 1 && JsonUtility.ToJson(ui.Player) == Get("FirstPlayer") &&
                    JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FirstSnapshot"), "First receipt/date/player did not resume unchanged.");
                string before = JsonUtility.ToJson(ui.Player);
                Resources(ui.Player, 60, 4, 82);
                Check(!ui.ApplySlotXp(0) && JsonUtility.ToJson(ui.Player) == before, "Repeated first activity awarded XP after restart.");
                CheckDiskEqualsUi(ui);
                SessionState.SetInt(Prefix + "Substage", 1);
            }
            if (!CaptureOnce("02-life-resumed-resource-result")) return;
            if (!ui.Settlement.IsComplete)
            {
                if (!ui.CanAdvanceActivity) return;
                int next = ui.Settlement.NextSlotIndex;
                if (next == 1 && !SessionState.GetBool(Prefix + "IoRetryPass", false))
                {
                    AuditSaveFailureAndRetry(ui);
                    return;
                }
                Check(ui.AdvanceActivity() && ui.Settlement.NextSlotIndex == next + 1 && ui.ResultActivitySlot == next,
                    "Resumed sequential next activity failed.");
                Resources(ui.Player, 60, next == 2 ? 12 : 0, 46);
                CheckDiskEqualsUi(ui);
                return;
            }
            if (!ui.IsResultReviewComplete) return;
            Progress(ui.Player, "STAT_STAMINA", 12, 0);
            Progress(ui.Player, "STAT_AGILITY", 11, 0);
            Resources(ui.Player, 60, 0, 46);
            LifeCorePlayTest host = ui.CoreHost;
            Check(host != null && host.TryEnterCore(ui.Plan) && host.IsCoreActive, "Settled life plan cannot enter existing C01.");
            AdvanceUntil(host.CoreRunner, CoreNodeTypeIds.ResponsibilityChoice);
            Check(host.CoreRunner.SelectResponsibilityBranch("C"), "C01 responsibility selection failed.");
            // The confirmed responsibility is a checkpoint. Scene/Style navigation is not.
            // Read its real data-owned node ID rather than guessing an ENTER/APPROACH name.
            string confirmedNode = host.CoreRunState.CurrentNodeId.Value;
            Check(host.CoreRunner.CoreEvent.FindNode(confirmedNode) != null, "Responsibility checkpoint node is missing from C01 data.");
            RunState confirmedCore = ReadLife();
            Check(confirmedCore.CurrentNodeId.Value == confirmedNode &&
                JsonUtility.ToJson(confirmedCore) == JsonUtility.ToJson(host.CoreRunState), "Responsibility confirm checkpoint was not persisted.");
            string confirmedCoreJson = JsonUtility.ToJson(confirmedCore);
            AdvanceUntil(host.CoreRunner, CoreNodeTypeIds.StyleChoice);
            RunState midCore = ReadLife();
            RunState currentAtCheckpoint = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(host.CoreRunState));
            currentAtCheckpoint.SetCurrentNodeId(confirmedNode);
            Check(midCore.LifeCoreVisitActive && JsonUtility.ToJson(midCore) == confirmedCoreJson &&
                midCore.CurrentNodeId.Value != host.CoreRunState.CurrentNodeId.Value &&
                JsonUtility.ToJson(currentAtCheckpoint) == confirmedCoreJson,
                "Non-checkpoint navigation overwrote the confirmed checkpoint or changed Core evidence.");
            Check(midCore.JobEvidenceState.PrimarySelections.Count == 1 && midCore.StyleState.Observations.Count == 0,
                "Mid-Core checkpoint has incorrect evidence boundary.");
            Put("MidCore", JsonUtility.ToJson(midCore));
            Put("MidNode", midCore.CurrentNodeId.Value);
            Put("FullPlayer", JsonUtility.ToJson(ui.Player));
            Put("FullPlan", JsonUtility.ToJson(ui.Progression.CaptureState()));
            Debug.Log("[UDT3] LIFE PERSISTENCE PLAY CHECK | Entry:2 | AppliedSlots:4 | MidCoreCheckpoint:PASS | Node:" + midCore.CurrentNodeId.Value);
            ExitPlay(22);
        }

        private static void ThirdEntry(HalfMonthPlanPlayTest ui)
        {
            LifeCorePlayTest host = ui.CoreHost;
            int sub = SessionState.GetInt(Prefix + "Substage", 0);
            if (sub == 0)
            {
                Check(host != null && host.IsCoreActive && host.CoreRunner != null && host.CoreUi != null,
                    "Saved active Core did not restore its actual host/runner/UI.");
                if (host.CoreUi.DrawCount == 0) { Check(Elapsed < 15, "Restored Core UI never repainted."); return; }
                Check(host.CoreRunState.CurrentNodeId.Value == Get("MidNode") && JsonUtility.ToJson(host.CoreRunState) == Get("MidCore") &&
                    JsonUtility.ToJson(ui.Player) == Get("FullPlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FullPlan") &&
                    ReferenceEquals(ui.Player, host.CoreRunState.PlayerState), "Core resume changed state, reapplied evidence, or split the shared player.");
                Check(!ui.ApplySlotXp(3) && !ui.StartNextPlan(), "Life input was not blocked during the resumed Core.");
                AdvanceUntil(host.CoreRunner, CoreNodeTypeIds.StyleChoice);
                Check(host.CoreRunner.SelectStyleOption(true), "Resumed real C01 Style choice failed.");
                AdvanceUntil(host.CoreRunner, CoreNodeTypeIds.Complete);
                BeginReturnFailureReload(ui, host);
                return;
            }
            if (sub == 10)
            {
                Check(SessionState.GetBool(Prefix + "ReloadObserved", false), "Hot reload was not observed.");
                // FindObjectsByType excludes DontSave objects. Visit objects deliberately use
                // that flag, so traverse their actual owner to count active and inactive orphans.
                int runnerCount = host.GetComponentsInChildren<CoreEventRunner>(true).Length;
                int uiCount = host.GetComponentsInChildren<CoreEventMinimalUiController>(true).Length;
                if (host.CoreUi.DrawCount == 0 || runnerCount != 1 || uiCount != 1)
                { Check(Elapsed < 30, "Hot reload retained an orphan runner/UI or never repainted the restored Core. Runners:" +
                    runnerCount + " UI:" + uiCount + " Draws:" + host.CoreUi.DrawCount + " Active:" + host.CoreUi.gameObject.activeInHierarchy +
                    " Enabled:" + host.CoreUi.enabled); return; }
                Check(host.IsCoreActive && host.CanReturnToLife && ui.LifeRunState.LifeCoreVisitActive &&
                    JsonUtility.ToJson(host.CoreRunState) == Get("ReturnFailureDisk") &&
                    JsonUtility.ToJson(ui.Player) == Get("FullPlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FullPlan") &&
                    ReferenceEquals(ui.Player, host.CoreRunState.PlayerState) && Fingerprint(LifePath) == Get("ReturnFailureFingerprint"),
                    "Hot reload lost the last active completed Core checkpoint, replayed XP/evidence, or changed its file.");
                Check(host.CoreRunner.GetEntityId().ToString() != Get("PreReloadRunner"), "Hot reload reused the stale runner instead of restoring its saved session.");
                Check(host.TryReturnToLife() && !host.TryReturnToLife(), "Restored completed Core did not return exactly once.");
                Check(!host.IsCoreActive && !ui.LifeRunState.LifeCoreVisitActive && ui.HalfMonthOffset == 0 && ui.Settlement.IsComplete &&
                    JsonUtility.ToJson(ui.Player) == Get("FullPlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FullPlan"),
                    "Core return lost the settled life plan/date/player.");
                Check(ui.LifeRunState.EventStates.IsCompleted(C01) && ui.LifeRunState.MemoryState.FindEventMemoryRecord(C01) != null &&
                    ui.LifeRunState.JobEvidenceState.PrimarySelections.Count == 1 && ui.LifeRunState.StyleState.Observations.Count == 1,
                    "Resumed C01 did not keep exactly one completion and evidence pair.");
                CheckDiskEqualsUi(ui);
                SessionState.SetBool(Prefix + "ReloadRequested", false);
                SessionState.SetBool(Prefix + "ReturnReloadPass", true);
                SessionState.SetInt(Prefix + "Substage", 1);
                Debug.Log("[UDT3] LIFE PERSISTENCE RETURN RELOAD PASS | ActualScriptReload:OBSERVED | ReturnSaveIOException:1" +
                    " | DiskCompletedCore:RESTORED | CoreRunner:1 | CoreUI:1 | Orphans:0 | XPAndEvidence:PRESERVED | Return:EXACTLY_ONCE");
                return;
            }
            if (!ui.IsResultReviewComplete) return;
            Check(ui.StartNextPlan() && ui.HalfMonthOffset == 1 && ui.Settlement == null && !ui.Plan.IsConfirmed,
                "Life return could not advance to the next half-month.");
            Resources(ui.Player, 60, 0, 100);
            Check(JsonUtility.ToJson(ui.Player) == NextDatePlayerJson(), "Next date changed more than the new energy budget.");
            Put("NextPlayer", JsonUtility.ToJson(ui.Player));
            CheckDiskEqualsUi(ui);
            Put("NextDateState", JsonUtility.ToJson(ui.LifeRunState));
            Debug.Log("[UDT3] LIFE PERSISTENCE PLAY CHECK | Entry:3 | CoreResume:PASS | NodeOperationsReapplied:False | CoreReturn:PASS | NextDate:1");
            ExitPlay(32);
        }

        private static void FourthEntry(HalfMonthPlanPlayTest ui)
        {
            Check(ui.HalfMonthOffset == 1 && ui.CurrentScreen == PlanScreen.Calendar && ui.Settlement == null && !ui.Plan.IsConfirmed,
                "Next-date restart did not restore an empty new plan.");
            for (int i = 0; i < 4; i++) Check(string.IsNullOrEmpty(ui.Plan.GetSlot(i)), "Next date retained a previous activity slot.");
            Check(JsonUtility.ToJson(ui.LifeRunState) == Get("NextDateState") && JsonUtility.ToJson(ui.Player) == Get("NextPlayer") &&
                ui.LifeRunState.EventStates.IsCompleted(C01) && ui.LifeRunState.MemoryState.FindEventMemoryRecord(C01) != null &&
                !ui.LifeRunState.LifeCoreVisitActive && !ui.CoreHost.IsCoreActive && !ui.CoreHost.CanEnterCore,
                "Next-date restart lost completed C01, changed XP, or allowed duplicate C01 entry.");
            Resources(ui.Player, 60, 0, 100);
            CheckDiskEqualsUi(ui);
            if (!CaptureOnce("03-life-next-date-calendar")) return;
            Debug.Log("[UDT3] LIFE PERSISTENCE PLAY CHECK | Entry:4 | NextDateResume:PASS | EmptySlots:4 | GrowthAndC01Memory:PRESERVED");
            ExitPlay(42);
        }

        private static void BeginReturnFailureReload(HalfMonthPlanPlayTest ui, LifeCorePlayTest host)
        {
            Check(host.CanReturnToLife && host.IsCoreActive, "Return reload fixture requires actual completed Core.");
            RunState completedDisk = ReadLife();
            Check(completedDisk.LifeCoreVisitActive && completedDisk.EventStates.IsCompleted(C01) &&
                completedDisk.MemoryState.FindEventMemoryRecord(C01) != null &&
                JsonUtility.ToJson(completedDisk) == JsonUtility.ToJson(host.CoreRunState), "Completed active Core checkpoint was not saved.");
            Put("ReturnFailureDisk", JsonUtility.ToJson(completedDisk));
            Put("ReturnFailureFingerprint", Fingerprint(LifePath));
            Put("PreReloadRunner", host.CoreRunner.GetEntityId().ToString());
            var expectedError = new ExpectedLifeSaveError(Debug.unityLogger.logHandler, LifePath);
            Debug.unityLogger.logHandler = expectedError;
            try
            {
                using (new FileStream(LifePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Check(!host.TryReturnToLife() && ui.IsSaveBlocked && !host.CanReturnToLife,
                        "Failed return save did not block the half-completed return transition.");
                    Check(Fingerprint(LifePath) == Get("ReturnFailureFingerprint") && !File.Exists(LifePath + ".tmp") &&
                        JsonUtility.ToJson(ui.Player) == Get("FullPlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FullPlan"),
                        "Failed return save changed the active disk checkpoint or life XP/plan.");
                    Check(!ui.StartNextPlan() && !ui.AdvanceActivity() && !host.TryReturnToLife(), "Input proceeded through a failed return save.");
                }
            }
            finally { Debug.unityLogger.logHandler = expectedError.Original; }
            Check(expectedError.Count == 1, "Expected exactly one real return-save I/O refusal.");
            // The handle and scoped logger have been released before any domain reload is requested.
            SessionState.SetInt(Prefix + "Substage", 10);
            SessionState.SetBool(Prefix + "ReloadRequested", true);
            SessionState.SetBool(Prefix + "ReloadObserved", false);
            SetStage(31);
            Debug.Log("[UDT3] LIFE PERSISTENCE RETURN RELOAD START | CompletedCoreDisk:ACTIVE | ReturnSave:BLOCKED | FileHandle:RELEASED");
            EditorUtility.RequestScriptReload();
        }

        private static void AuditSaveFailureAndRetry(HalfMonthPlanPlayTest ui)
        {
            Check(ui.CanAdvanceActivity && ui.Settlement.NextSlotIndex == 1, "I/O retry fixture requires the ready second activity.");
            string diskBefore = Fingerprint(LifePath);
            string beforePlayer = JsonUtility.ToJson(ui.Player);
            string afterPlayer = null, afterProgress = null;
            var expectedError = new ExpectedLifeSaveError(Debug.unityLogger.logHandler, LifePath);
            Debug.unityLogger.logHandler = expectedError;
            try
            {
                // Windows allows reads but denies replacement while this handle is held.
                // This reaches the real atomic replace path; no production file or resource values are changed.
                using (new FileStream(LifePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Check(!ui.AdvanceActivity() && ui.IsSaveBlocked && ui.Settlement.NextSlotIndex == 2 && ui.ResultActivitySlot == 1,
                        "Failed disk save did not keep the applied receipt and block input.");
                    Progress(ui.Player, "STAT_STAMINA", 12, 0);
                    Resources(ui.Player, 60, 8, 64);
                    Resources(ReadLife().PlayerState, 60, 4, 82);
                    afterPlayer = JsonUtility.ToJson(ui.Player);
                    afterProgress = JsonUtility.ToJson(ui.Progression.CaptureState());
                    Check(afterPlayer != beforePlayer && Fingerprint(LifePath) == diskBefore && !File.Exists(LifePath + ".tmp"),
                        "Failed replace changed the prior checkpoint or left a partial file.");
                    Check(!ui.CanAdvanceActivity && !ui.AdvanceActivity() && !ui.ApplySlotXp(1) && !ui.StartNextPlan() &&
                        afterPlayer == JsonUtility.ToJson(ui.Player) && afterProgress == JsonUtility.ToJson(ui.Progression.CaptureState()),
                        "Blocked persistence input changed XP, cursor, or date.");
                }
            }
            finally { Debug.unityLogger.logHandler = expectedError.Original; }
            Check(expectedError.Count == 1, "Expected exactly one real disk replacement failure.");
            Check(ui.SaveLifeProgress("SAVE_RETRY") && !ui.IsSaveBlocked && ui.Settlement.NextSlotIndex == 2 &&
                afterPlayer == JsonUtility.ToJson(ui.Player) && afterProgress == JsonUtility.ToJson(ui.Progression.CaptureState()),
                "Successful save retry replayed the already-applied activity or left input blocked.");
            CheckDiskEqualsUi(ui);
            Check(ui.SaveLifeProgress("SAVE_RETRY") && !ui.ApplySlotXp(1) &&
                afterPlayer == JsonUtility.ToJson(ui.Player) && afterProgress == JsonUtility.ToJson(ui.Progression.CaptureState()),
                "Repeated save retry or stale activity input awarded duplicate XP.");
            CheckDiskEqualsUi(ui);
            SessionState.SetBool(Prefix + "IoRetryPass", true);
            Resources(ui.Player, 60, 8, 64);
            Debug.Log("[UDT3] LIFE PERSISTENCE IO RETRY PASS | ExpectedIOException:1 | PreviousCheckpoint:UNCHANGED" +
                " | InputWhileBlocked:REJECTED | SavedCursor:2 | RetryXPReapplied:False | RetryResourcesReapplied:False | RepeatedRetry:IDEMPOTENT");
        }

        private static void AdvanceUntil(CoreEventRunner runner, string nodeType)
        {
            for (int i = 0; i < 24; i++)
            {
                CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                Check(node != null, "Existing Core node missing.");
                if (node.NodeType.Value == nodeType) return;
                Check(runner.AdvanceToNextNode(), "Existing Core cannot advance to " + nodeType);
            }
            throw new InvalidOperationException("Expected Core node type not reached: " + nodeType);
        }
        private static RunState ReadLife()
        { Check(RunStateFileStore.TryLoad(LifePath, out RunState state, out long bytes) && bytes > 0 && state.SaveVersion == RunState.CurrentSaveVersion && state.LifeProgress != null, "Life checkpoint unreadable."); return state; }
        private static void CheckDiskEqualsUi(HalfMonthPlanPlayTest ui)
        { RunState state = ReadLife(); Check(JsonUtility.ToJson(state) == JsonUtility.ToJson(ui.LifeRunState), "Live life checkpoint differs from disk."); }
        private static void Progress(PlayerState player, string id, int value, int xp)
        { Check(player.TryGetStatProgress(id, out int current, out int remainder) && current == value && remainder == xp, "Unexpected saved growth: " + id); }
        private static void Resources(PlayerState player, int gold, int fatigue, int energy)
        { Check(player.Gold == gold && player.Fatigue == fatigue && player.EnergyBudgetCurrent == energy,
            "Unexpected resources. Gold/Fatigue/Energy=" + player.Gold + "/" + player.Fatigue + "/" + player.EnergyBudgetCurrent +
            ", expected " + gold + "/" + fatigue + "/" + energy); }
        private static string NextDatePlayerJson()
        {
            PlayerState expected = JsonUtility.FromJson<PlayerState>(Get("FullPlayer"));
            JsonUtility.FromJsonOverwrite("{\"energyBudgetCurrent\":100}", expected);
            return JsonUtility.ToJson(expected);
        }
        private static void ExitPlay(int stage) { SetStage(stage); EditorApplication.isPlaying = false; }
        private static void SetStage(int stage) { SessionState.SetInt(Prefix + "Stage", stage); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static void CaptureLog(string message, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", message); }
        private static void Fail(string reason)
        {
            if (Get("Error") == "") Put("Error", reason);
            SetStage(99);
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false;
        }
        private static void Finish(bool success)
        {
            string error = Get("Error");
            SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayState;
            Application.logMessageReceived -= CaptureLog;
            try
            {
                for (int i = 0; i < 3; i++) RestoreBackup(FileAt(i), i);
                string scene = Get("OriginalStartScene");
                EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(scene) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
                Check(Fingerprint(LifePath) == Get("LifeBefore") && Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultSaveBefore"),
                    "Audit did not restore isolated original saves exactly.");
                Check(!success || SessionState.GetInt(Prefix + "EntryCount", 0) == 4, "Audit did not execute all four Play entries.");
                Check(!success || SessionState.GetBool(Prefix + "IoRetryPass", false), "Actual I/O failure/retry was not verified.");
                Check(!success || SessionState.GetBool(Prefix + "ReturnReloadPass", false), "Return-failure actual script reload was not verified.");
                Check(!success || Get("ScreenshotDirectory") == "" || SessionState.GetInt(Prefix + "ScreenshotCount", 0) == 3,
                    "Required persistent resource UI screenshots were not captured.");
            }
            catch (Exception exception) { success = false; error += " | Cleanup: " + exception.Message; }
            if (success) Debug.Log("[UDT3] LIFE PERSISTENCE PLAY AUDIT PASS | ActualPlayEntries:4 | DraftDiskSave:PASS | ActivityResume:PASS" +
                " | SequentialActivity:PASS | IoFailureRetry:PASS | CoreCheckpointResume:PASS | ReturnFailureScriptReload:PASS" +
                " | NoDuplicateEvidence:PASS | ResourceResumeAndRetry:PASS | NextDateEnergyReset:ONCE | NextDateResume:PASS" +
                " | ResourceScreenshots:" + SessionState.GetInt(Prefix + "ScreenshotCount", 0) + " | OriginalSaves:RESTORED | Errors:0");
            else Debug.LogError("[UDT3] LIFE PERSISTENCE PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static void ShowGameView()
        {
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type);
            window.position = new Rect(80, 60, 1100, 820);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("ScreenshotDirectory") == "" || SessionState.GetBool(Prefix + "Captured." + name, false)) return true;
            string path = Path.Combine(Get("ScreenshotDirectory"), name + ".png");
            string stampKey = "CaptureRequested." + name;
            if (Get(stampKey) == "")
            {
                Directory.CreateDirectory(Get("ScreenshotDirectory"));
                Put(stampKey, File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "ABSENT");
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup);
                ScreenCapture.CaptureScreenshot(path);
                return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Required life screenshot timed out: " + name);
            if (!File.Exists(path) || new FileInfo(path).Length < 32 || File.GetLastWriteTimeUtc(path).Ticks.ToString() == Get(stampKey)) return false;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 ||
                bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Texture2D png = new Texture2D(2, 2);
            try { Check(ImageConversion.LoadImage(png, bytes) && png.width >= 320 && png.height >= 240, "Invalid persistent resource screenshot: " + name); }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "Captured." + name, true);
            SessionState.SetInt(Prefix + "ScreenshotCount", SessionState.GetInt(Prefix + "ScreenshotCount", 0) + 1);
            Debug.Log("[UDT3] LIFE RESOURCE PLAY SCREENSHOT | " + path);
            return true;
        }
        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++) if (args[i] == name)
            { Check(i + 1 < args.Length && !args[i + 1].StartsWith("-"), "Missing value for " + name); return args[i + 1]; }
            return "";
        }
        private static string FileAt(int index) => LifePath + (index == 0 ? "" : index == 1 ? ".tmp" : ".bak");
        private static void Backup(string path, int index)
        {
            bool exists = File.Exists(path);
            SessionState.SetBool(Prefix + "BackupExists" + index, exists);
            Put("BackupBytes" + index, exists ? Convert.ToBase64String(File.ReadAllBytes(path)) : "");
            Put("BackupTime" + index, exists ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "0");
        }
        private static void RestoreBackup(string path, int index)
        {
            if (!SessionState.GetBool(Prefix + "BackupExists" + index, false)) { if (File.Exists(path)) File.Delete(path); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, Convert.FromBase64String(Get("BackupBytes" + index)));
            File.SetLastWriteTimeUtc(path, new DateTime(long.Parse(Get("BackupTime" + index)), DateTimeKind.Utc));
        }
        private static string Fingerprint(string path) => Hash(path) + "|" + Hash(path + ".tmp") + "|" + Hash(path + ".bak");
        private static string Hash(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (SHA256 hash = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path))); }

        // Expected file-lock refusal only. Every other error still reaches Unity and fails the audit.
        private sealed class ExpectedLifeSaveError : ILogHandler
        {
            public ILogHandler Original { get; }
            public int Count { get; private set; }
            private readonly string expectedPrefix;
            public ExpectedLifeSaveError(ILogHandler original, string path)
            { Original = original; expectedPrefix = "[UDT3] Disk Save 실패 | Path: " + path + " | IOException:"; }
            public void LogFormat(LogType type, UnityEngine.Object context, string format, params object[] args)
            {
                string message = string.Format(format, args);
                if (type == LogType.Error && message.StartsWith(expectedPrefix, StringComparison.Ordinal)) { Count++; return; }
                Original.LogFormat(type, context, format, args);
            }
            public void LogException(Exception exception, UnityEngine.Object context) { Original.LogException(exception, context); }
        }
        private static void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
#endif
