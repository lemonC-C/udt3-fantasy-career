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
    /// <summary>Six actual life plans, scheduled C01, a real Play restart, and return to date6.</summary>
    [InitializeOnLoad]
    public static class LifeCoreSchedulePlayModeAudit
    {
        private const string Prefix = "UDT3.LifeCoreSchedulePlayAudit.";
        private const string C01 = "EV_CORE_C01";
        private const string C02 = "EV_CORE_C02";
        private const string Prologue = "FLAG_PROLOGUE_COMPLETE";
        private static readonly string[] Activities = { "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_AGILITY_BASIC", "ACT_REST_HOME" };
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static int Stage => SessionState.GetInt(Prefix + "Stage", 0);
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStart", 0);
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");

        static LifeCoreSchedulePlayModeAudit() { if (Active) Attach(); }

        // Graphics enabled. No manual-Core or memory-only override is allowed in this audit.
        public static void Execute()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Check(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !Active &&
                Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "C02ResponsibilityConfirm" &&
                Path.GetFileName(persistent) == "C02ResponsibilityConfirm" && Path.GetFileName(Path.GetDirectoryName(persistent)) == "UDT3_AutomatedAudit",
                "Schedule Play audit requires the disposable isolated audit project.");
            string[] args = Environment.GetCommandLineArgs();
            Check(Array.IndexOf(args, "-udtLifeMemoryAudit") < 0 && Array.IndexOf(args, "-udtLifeManualCoreAudit") < 0,
                "Schedule Play audit cannot use a manual Core or memory-only override.");
            Check(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Schedule Play audit requires actual rendering.");
            Put("Error", ""); Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("DefaultBefore", Fingerprint(RunStateFileStore.GetDebugSavePath())); Put("LifeBefore", Fingerprint(LifePath));
            string screenshots = Argument("-lifeScheduleScreenshotDirectory");
            Check(screenshots == "" || Path.IsPathRooted(screenshots), "Schedule screenshot path must be absolute.");
            Put("Screenshots", screenshots == "" ? "" : Path.GetFullPath(screenshots));
            foreach (string name in new[] { "01-due-after24", "02-scheduled-core-opening", "03-next-date6" })
            { Put("Capture." + name, ""); SessionState.SetBool(Prefix + "Captured." + name, false); }
            SessionState.SetInt(Prefix + "ScreenshotCount", 0); SessionState.SetInt(Prefix + "EntryCount", 0);
            SessionState.SetInt(Prefix + "Applied", 0); SessionState.SetInt(Prefix + "Half", 0);
            SessionState.SetBool(Prefix + "BeforeReviewGuard", false);
            for (int i = 0; i < 3; i++) Backup(FileAt(i), i);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 240f);
            Attach();
            try
            {
                for (int i = 0; i < 3; i++) if (File.Exists(FileAt(i))) File.Delete(FileAt(i));
                SetStage(10); EditorApplication.delayCall += EnterPlay;
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }
        private static void EnterPlay()
        { if (!Active) return; try { ShowGameView(); HalfMonthPlanPlayTestMenu.StartPlanTest(); } catch (Exception exception) { Fail(exception.Message); } }
        private static void OnPlay(PlayModeStateChange state)
        {
            if (!Active || state != PlayModeStateChange.EnteredPlayMode) return;
            try
            {
                Check(Stage == 10 || Stage == 20, "Unexpected schedule audit Play entry.");
                SessionState.SetInt(Prefix + "EntryCount", SessionState.GetInt(Prefix + "EntryCount", 0) + 1);
                SetStage(Stage + 1); ShowGameView();
            }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void Tick()
        {
            if (!Active) return;
            try
            {
                if (Stage == 99) { if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed > 12) Finish(false); return; }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "Scheduled life Play audit timed out.");
                Check(Get("Error") == "", "Unexpected Unity error: " + Get("Error"));
                if (Stage == 14 || Stage == 25)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .5) return;
                    Check(Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultBefore"), "Schedule Play touched the default Core slot.");
                    if (Stage == 25) { Finish(true); return; }
                    SetStage(20); EditorApplication.delayCall += EnterPlay; return;
                }
                if (!EditorApplication.isPlaying || Stage == 10 || Stage == 20 || Elapsed < .3) return;
                HalfMonthPlanPlayTest ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                if (ui == null || ui.Progression == null || ui.LifeRunState == null || ui.CoreHost == null)
                { Check(Elapsed < 15, "Persistent scheduled life controller did not initialize."); return; }
                Check(ui.PersistenceEnabled && ui.UsesLifeResources && !ui.IsSaveBlocked && ui.CoreHost.IsScheduleEnabled && ui.LifeSavePath == LifePath,
                    "The real persistent resource/schedule configuration is not active.");
                Check(!ui.LifeRunState.MemoryState.ContainsGlobalTag(Prologue) && !JsonUtility.ToJson(ui.LifeRunState).Contains(Prologue),
                    "The test-only prerequisite leaked into persisted RunState.");
                Check(!ui.LifeRunState.EventStates.IsCompleted(C02), "Unfinished C02 was completed by schedule testing.");
                if (Stage == 11) AdvanceLife(ui);
                else if (Stage == 13) CaptureEnteredCore(ui);
                else if (Stage == 21) ResumeCore(ui);
                else if (Stage == 22) ReturnToLife(ui);
                else if (Stage == 23) AdvanceAfterCore(ui);
                else if (Stage == 24) CaptureNextDate(ui);
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void AdvanceLife(HalfMonthPlanPlayTest ui)
        {
            int half = SessionState.GetInt(Prefix + "Half", 0);
            Check(ui.HalfMonthOffset == half && half <= 5 && !ui.CoreHost.IsCoreActive && !ui.LifeRunState.EventStates.IsCompleted(C01),
                "C01 entered early or the six-plan sequence skipped a date.");
            if (ui.DrawCount == 0) return;
            if (ui.Settlement == null)
            {
                Check(!ui.CoreHost.TryEnterCore(ui.Plan) && !ui.ContinueAfterResults() && !ui.StartNextPlan(),
                    "An empty scheduled plan bypassed its activities.");
                Check(ui.OpenSchedule(), "Could not open the real schedule.");
                for (int slot = 0; slot < 4; slot++)
                    Check(ui.OpenSlotPicker(slot) && ui.OpenActivityPopup(slot == 3 ? "REST_HOME" : "TRAIN_SELF") && ui.PickActivityAndReturn(Activities[slot]),
                        "Actual activity picker failed: half" + half + " slot" + slot);
                Check(ui.ExecuteSelectedPlan() && ui.Settlement.NextSlotIndex == 1, "Actual execute did not apply exactly the first activity.");
                CountActivity(); CheckDisk(ui);
                Check(!ui.CoreHost.TryEnterCore(ui.Plan) && !ui.ContinueAfterResults() && !ui.StartNextPlan(),
                    "One activity bypassed the remaining slots.");
                return;
            }
            if (!ui.Settlement.IsComplete)
            {
                Check(!ui.CoreHost.TryEnterCore(ui.Plan) && !ui.ContinueAfterResults() && !ui.StartNextPlan(),
                    "Incomplete activity results allowed Core entry or calendar advance.");
                if (!ui.CanAdvanceActivity) return;
                int next = ui.Settlement.NextSlotIndex;
                Check(ui.AdvanceActivity() && ui.Settlement.NextSlotIndex == next + 1 && ui.ResultActivitySlot == next,
                    "Actual sequential activity progression failed.");
                CountActivity(); CheckDisk(ui);
                if (half == 5 && next == 3)
                {
                    Check(!ui.IsResultReviewComplete && !ui.CoreHost.TryEnterCore(ui.Plan) && !ui.ContinueAfterResults() && !ui.StartNextPlan(),
                        "C01/date6 bypassed the last result presentation.");
                    SessionState.SetBool(Prefix + "BeforeReviewGuard", true);
                }
                return;
            }
            Check(ui.Player.Gold == 60 && ui.Player.Fatigue == 0 && ui.Player.EnergyBudgetCurrent == 46,
                "The settled six-plan loop changed its expected resource balance.");
            if (half < 5)
            {
                Check(!ui.CoreHost.CanEnterCore && !ui.CoreHost.TryEnterCore(ui.Plan), "C01 was available before offset5.");
                if (!ui.IsResultReviewComplete) { Check(!ui.ContinueAfterResults(), "Next bypassed current result review."); return; }
                Check(ui.CoreHost.CanAdvanceCalendar && ui.ContinueAfterResults() && ui.HalfMonthOffset == half + 1 && ui.Settlement == null,
                    "An earlier complete plan could not advance through its real Next action.");
                Check(ui.Player.EnergyBudgetCurrent == 100, "Next life plan did not replenish energy exactly once.");
                SessionState.SetInt(Prefix + "Half", half + 1); CheckDisk(ui);
                return;
            }
            Check(!ui.CoreHost.CanAdvanceCalendar && !ui.StartNextPlan(), "A due uncompleted C01 was skipped by direct date advance.");
            if (!ui.IsResultReviewComplete) return;
            Check(ui.CoreHost.PendingSchedule.Status == LifeCoreScheduleStatus.Due && ui.CoreHost.CanEnterCore &&
                SessionState.GetInt(Prefix + "Applied", 0) == 24 && SessionState.GetBool(Prefix + "BeforeReviewGuard", false),
                "C01 did not become available after exactly24 activities and the final result review.");
            Progress(ui.Player, "STAT_STAMINA", 19, 8); Progress(ui.Player, "STAT_AGILITY", 15, 4);
            if (!CaptureOnce("01-due-after24")) return;
            Put("BeforeCorePlayer", JsonUtility.ToJson(ui.Player)); Put("BeforeCorePlan", JsonUtility.ToJson(ui.Progression.CaptureState()));
            Put("FirstController", ui.GetEntityId().ToString());
            Check(ui.ContinueAfterResults() && ui.CoreHost.IsCoreActive && ui.LifeRunState.LifeCoreVisitActive && ui.HalfMonthOffset == 5,
                "The due Next action did not enter C01 while keeping date5.");
            Check(!ui.ContinueAfterResults() && !ui.StartNextPlan() && !ui.CoreHost.TryEnterCore(ui.Plan), "Active scheduled Core allowed duplicate entry or date bypass.");
            CheckDisk(ui);
            Put("EnteredCore", JsonUtility.ToJson(ui.LifeRunState)); Put("EnteredNode", ui.CoreHost.Definition.OpeningNodeId.Value);
            Check(ui.LifeRunState.CurrentNodeId.Value == Get("EnteredNode"), "Scheduled Core skipped its data-owned opening.");
            Debug.Log("[UDT3] LIFE CORE SCHEDULE PLAY CHECK | Entry:1 | Activities:24 | DueOffset:5 | NextAction:CORE_ENTERED" +
                " | DirectAdvance:BLOCKED | FinalReview:REQUIRED | Prerequisite:UNSAVED_TEST_CONTEXT");
            SetStage(13);
        }

        private static void CaptureEnteredCore(HalfMonthPlanPlayTest ui)
        {
            Check(ui.CoreHost.IsCoreActive && JsonUtility.ToJson(ui.LifeRunState) == Get("EnteredCore"), "Entered Core changed before the restart.");
            if (ui.CoreHost.CoreUi == null || ui.CoreHost.CoreUi.DrawCount == 0) { Check(Elapsed < 15, "Scheduled Core opening never rendered."); return; }
            if (!CaptureOnce("02-scheduled-core-opening")) return;
            SetStage(14); EditorApplication.isPlaying = false;
        }

        private static void ResumeCore(HalfMonthPlanPlayTest ui)
        {
            LifeCorePlayTest host = ui.CoreHost;
            if (!host.IsCoreActive || host.CoreRunner == null || host.CoreUi == null || host.CoreUi.DrawCount == 0)
            { Check(Elapsed < 15, "The persisted scheduled Core did not restore its runner and visible UI."); return; }
            Check(ui.GetEntityId().ToString() != Get("FirstController") && ui.HalfMonthOffset == 5 &&
                JsonUtility.ToJson(ui.LifeRunState) == Get("EnteredCore") && JsonUtility.ToJson(ui.Player) == Get("BeforeCorePlayer") &&
                JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("BeforeCorePlan") &&
                ReferenceEquals(ui.Player, host.CoreRunState.PlayerState), "Play restart re-applied a scheduled event/activity or changed the shared player.");
            Check(host.GetComponentsInChildren<CoreEventRunner>(true).Length == 1 &&
                host.GetComponentsInChildren<CoreEventMinimalUiController>(true).Length == 1,
                "Scheduled restart created duplicate Core runners or UI.");
            Check(!ui.ContinueAfterResults() && !ui.StartNextPlan() && !host.TryReturnToLife(), "Resumed unfinished C01 allowed life return or date advance.");
            CompleteC01(host.CoreRunner);
            Check(host.CanReturnToLife && ui.LifeRunState.EventStates.IsCompleted(C01) &&
                ui.LifeRunState.MemoryState.FindEventMemoryRecord(C01) != null &&
                ui.LifeRunState.JobEvidenceState.PrimarySelections.Count == 1 && ui.LifeRunState.StyleState.Observations.Count == 1,
                "Scheduled C01 did not produce exactly one real completion/evidence pair.");
            CheckDisk(ui); SetStage(22);
        }
        private static void ReturnToLife(HalfMonthPlanPlayTest ui)
        {
            Check(ui.CoreHost.TryReturnToLife() && !ui.CoreHost.TryReturnToLife() && !ui.CoreHost.IsCoreActive && ui.HalfMonthOffset == 5 &&
                JsonUtility.ToJson(ui.Player) == Get("BeforeCorePlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("BeforeCorePlan"),
                "C01 completion did not return exactly once to its original date5 activity plan.");
            CheckDisk(ui); SetStage(23);
        }
        private static void AdvanceAfterCore(HalfMonthPlanPlayTest ui)
        {
            Check(ui.CoreHost.PendingSchedule.Status == LifeCoreScheduleStatus.None && ui.CoreHost.CanAdvanceCalendar &&
                !ui.CoreHost.CanEnterCore && !ui.CoreHost.TryEnterCore(ui.Plan), "Completed C01 remained pending or could run twice.");
            if (!ui.IsResultReviewComplete) return;
            HalfMonthPlan oldPlan = ui.Plan;
            Check(ui.ContinueAfterResults() && ui.HalfMonthOffset == 6 && ui.Settlement == null && !ui.Plan.IsConfirmed &&
                !ui.ContinueAfterResults(oldPlan) && !ui.StartNextPlan(oldPlan), "Post-Core Next did not advance exactly once to date6.");
            Check(ui.Player.Gold == 60 && ui.Player.Fatigue == 0 && ui.Player.EnergyBudgetCurrent == 100,
                "Post-Core calendar transition changed resources beyond the new energy budget.");
            Progress(ui.Player, "STAT_STAMINA", 19, 8); Progress(ui.Player, "STAT_AGILITY", 15, 4);
            CheckDisk(ui); SetStage(24);
        }
        private static void CaptureNextDate(HalfMonthPlanPlayTest ui)
        {
            Check(ui.CurrentScreen == PlanScreen.Calendar && ui.HalfMonthOffset == 6 && ui.CoreHost.PendingSchedule.Status == LifeCoreScheduleStatus.None &&
                !ui.CoreHost.IsCoreActive && ui.LifeRunState.EventStates.IsCompleted(C01) && !ui.LifeRunState.EventStates.IsCompleted(C02),
                "Date6 started another event or lost completed C01.");
            if (!CaptureOnce("03-next-date6")) return;
            Debug.Log("[UDT3] LIFE CORE SCHEDULE PLAY CHECK | Entry:2 | SavedOpening:RESTORED | NodeOperationsReapplied:False" +
                " | CoreCompletion:ONCE | ReturnOffset:5 | NextOffset:6 | C02:NOT_SCHEDULED | ResourcesAndGrowth:PRESERVED");
            SetStage(25); EditorApplication.isPlaying = false;
        }

        private static void CompleteC01(CoreEventRunner runner)
        {
            for (int steps = 0; steps < 32; steps++)
            {
                CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value); Check(node != null, "Existing C01 node missing.");
                if (node.NodeType.Value == CoreNodeTypeIds.Complete) return;
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Check(runner.SelectResponsibilityBranch("C"), "Existing C01 responsibility failed.");
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) Check(runner.SelectStyleOption(true), "Existing C01 Style failed.");
                else Check(runner.AdvanceToNextNode(), "Existing C01 could not advance.");
            }
            throw new InvalidOperationException("Existing C01 never completed.");
        }
        private static void CheckDisk(HalfMonthPlanPlayTest ui)
        {
            Check(RunStateFileStore.TryLoad(LifePath, out RunState saved, out long bytes) && bytes > 0 &&
                saved.SaveVersion == RunState.CurrentSaveVersion && JsonUtility.ToJson(saved) == JsonUtility.ToJson(ui.LifeRunState),
                "Actual schedule checkpoint differs from its saved state.");
            Check(!JsonUtility.ToJson(saved).Contains(Prologue), "The test prerequisite was written to disk.");
        }
        private static void CountActivity() => SessionState.SetInt(Prefix + "Applied", SessionState.GetInt(Prefix + "Applied", 0) + 1);
        private static void Progress(PlayerState player, string id, int value, int xp)
        { Check(player.TryGetStatProgress(id, out int actual, out int remaining) && actual == value && remaining == xp, "Unexpected 24-activity growth: " + id); }
        private static void CaptureLog(string message, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", message); }
        private static void Fail(string message)
        { if (Get("Error") == "") Put("Error", message); SetStage(99); if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false; }
        private static void Finish(bool success)
        {
            string error = Get("Error"); SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlay; Application.logMessageReceived -= CaptureLog;
            try
            {
                for (int i = 0; i < 3; i++) RestoreFile(FileAt(i), i);
                string scene = Get("OriginalStartScene"); EditorSceneManager.playModeStartScene = scene == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
                Check(Fingerprint(LifePath) == Get("LifeBefore") && Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultBefore"), "Schedule Play audit did not restore original isolated saves.");
                Check(!success || (SessionState.GetInt(Prefix + "EntryCount", 0) == 2 && SessionState.GetInt(Prefix + "Applied", 0) == 24 &&
                    SessionState.GetBool(Prefix + "BeforeReviewGuard", false)), "Actual schedule sequence was incomplete.");
                Check(!success || Get("Screenshots") == "" || SessionState.GetInt(Prefix + "ScreenshotCount", 0) == 3, "Required schedule screenshots were not captured.");
            }
            catch (Exception exception) { success = false; error += " | Cleanup: " + exception.Message; }
            if (success) Debug.Log("[UDT3] LIFE CORE SCHEDULE PLAY AUDIT PASS | ActualPlayEntries:2 | LifePlans:6 | Activities:24" +
                " | DueOffset:5 | FinalReviewGate:PASS | DirectSkip:REJECTED | ScheduledCoreSaveResume:PASS" +
                " | NoRepeatedOperations:PASS | Completion:ONCE | ReturnDate:5 | NextDate:6 | C02:NOT_SCHEDULED" +
                " | TestPrerequisite:NOT_SAVED | Screenshots:" + SessionState.GetInt(Prefix + "ScreenshotCount", 0) + " | OriginalSaves:RESTORED | Errors:0");
            else Debug.LogError("[UDT3] LIFE CORE SCHEDULE PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("Screenshots") == "" || SessionState.GetBool(Prefix + "Captured." + name, false)) return true;
            string path = Path.Combine(Get("Screenshots"), name + ".png"), key = "Capture." + name;
            if (Get(key) == "")
            {
                Directory.CreateDirectory(Get("Screenshots")); Put(key, File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "ABSENT");
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup); ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Schedule screenshot timed out: " + name);
            if (!File.Exists(path) || new FileInfo(path).Length < 32 || File.GetLastWriteTimeUtc(path).Ticks.ToString() == Get(key)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Texture2D png = new Texture2D(2, 2);
            try { Check(ImageConversion.LoadImage(png, bytes) && png.width >= 320 && png.height >= 240, "Schedule screenshot is invalid: " + name); }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "Captured." + name, true);
            SessionState.SetInt(Prefix + "ScreenshotCount", SessionState.GetInt(Prefix + "ScreenshotCount", 0) + 1);
            Debug.Log("[UDT3] LIFE CORE SCHEDULE SCREENSHOT | " + path); return true;
        }
        private static void ShowGameView()
        { Type type = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"); Check(type != null, "GameView type missing."); EditorWindow window = EditorWindow.GetWindow(type); window.position = new Rect(80, 60, 1100, 820); window.Show(); window.Focus(); window.Repaint(); }
        private static string Argument(string key)
        { string[] args = Environment.GetCommandLineArgs(); for (int i = 0; i < args.Length; i++) if (args[i] == key) { Check(i + 1 < args.Length && !args[i + 1].StartsWith("-"), "Missing argument: " + key); return args[i + 1]; } return ""; }
        private static void Backup(string path, int index)
        { bool exists = File.Exists(path); SessionState.SetBool(Prefix + "Exists" + index, exists); Put("Bytes" + index, exists ? Convert.ToBase64String(File.ReadAllBytes(path)) : ""); Put("Time" + index, exists ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "0"); }
        private static void RestoreFile(string path, int index)
        { if (!SessionState.GetBool(Prefix + "Exists" + index, false)) { if (File.Exists(path)) File.Delete(path); return; } Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, Convert.FromBase64String(Get("Bytes" + index))); File.SetLastWriteTimeUtc(path, new DateTime(long.Parse(Get("Time" + index)), DateTimeKind.Utc)); }
        private static string FileAt(int index) => LifePath + (index == 0 ? "" : index == 1 ? ".tmp" : ".bak");
        private static string Fingerprint(string path) => Hash(path) + "|" + Hash(path + ".tmp") + "|" + Hash(path + ".bak");
        private static string Hash(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (SHA256 sha = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
        private static void SetStage(int stage) { SessionState.SetInt(Prefix + "Stage", stage); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
