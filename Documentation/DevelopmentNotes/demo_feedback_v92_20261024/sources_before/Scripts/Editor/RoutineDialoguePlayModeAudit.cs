#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Actual life-host rendering, checkpoint failure/retry and two domain-reload resumes.</summary>
    [InitializeOnLoad]
    public static class RoutineDialoguePlayModeAudit
    {
        private const string Prefix = "UDT3.RoutinePlayAudit.";
        private static readonly int[] Widths = { 1100, 980, 800 };
        private static readonly int[] Heights = { 799, 510, 480 };
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static int Stage => Int("Stage");
        private static int Phase => Int("Phase");
        private static int Fixture => Int("Fixture");
        private static int Profile => Int("Profile");
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStart", 0);
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "gaius_first_visit_slot0.json");
        private static string OrdinaryLifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");
        static RoutineDialoguePlayModeAudit() { if (Active) Attach(); }

        // With graphics, no -quit. -routineDialogueScreenshotDirectory <absolute directory> is required.
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && !Active && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null,
                "Routine Play audit requires graphics and edit mode.");
            Check(Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeMemoryAudit") < 0, "Routine Play audit requires disk persistence.");
            string directory = Argument("-routineDialogueScreenshotDirectory");
            Check(!string.IsNullOrEmpty(directory) && Path.IsPathRooted(directory), "Provide an absolute routine screenshot directory.");
            Put("ScreenshotDirectory", Path.GetFullPath(directory));
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("OriginalCore", RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()));
            Put("OriginalLife", RoutineDialogueAudit.Fingerprint(LifePath));
            Put("OrdinaryLife", RoutineDialogueAudit.Fingerprint(OrdinaryLifePath));
            Put("Error", ""); Put("CaptureToken", "");
            foreach (string key in new[] { "Fixture", "Profile", "Phase", "Entries", "Restarts", "Captures", "ExpectedErrors" }) Set(key, 0);
            SessionState.SetBool(Prefix + "RestartPending", false);
            SessionState.SetBool(Prefix + "ExpectSaveError", false);
            for (int i = 0; i < 3; i++) Backup(i);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 300);
            Attach();
            try { Prepare(); SetStage(10); EditorApplication.delayCall += Enter; }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }
        private static void Prepare()
        {
            RunState state = RoutineDialogueAudit.NewFixture();
            Check(RunStateFileStore.TrySave(state, LifePath, out _), "Could not prepare routine life fixture.");
            Put("InitialPlayer", JsonUtility.ToJson(state.PlayerState));
            Put("InitialRelations", JsonUtility.ToJson(state.RelationStates));
            Set("Phase", 0); Set("Profile", 0);
        }
        private static void Enter()
        {
            if (!Active) return;
            try { ShowGameView(Profile); HalfMonthPlanPlayTestMenu.StartGaiusTest(); }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void OnPlay(PlayModeStateChange change)
        {
            if (!Active || change != PlayModeStateChange.EnteredPlayMode) return;
            Set("Entries", Int("Entries") + 1); SetStage(11); ShowGameView(Profile);
            Set("WaitDraw", 0); Set("WaitFrame", 0);
        }
        private static void Tick()
        {
            if (!Active) return;
            try
            {
                if (Stage == 99)
                { if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed > 12) Finish(false); return; }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "Routine Play audit timed out.");
                Check(Get("Error") == "", Get("Error"));
                if (Stage == 12)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .5) return;
                    if (SessionState.GetBool(Prefix + "RestartPending", false))
                    { SessionState.SetBool(Prefix + "RestartPending", false); SetStage(10); EditorApplication.delayCall += Enter; return; }
                    if (Fixture == 2) { Finish(true); return; }
                    Set("Fixture", Fixture + 1); Prepare(); SetStage(10); EditorApplication.delayCall += Enter; return;
                }
                if (Stage != 11 || !EditorApplication.isPlaying || Elapsed < .35) return;
                var ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                Check(ui != null && ui.Progression != null && ui.PersistenceEnabled && ui.LifeSavePath == LifePath, "Persistent life UI missing.");
                if (!RepaintReady(ui)) return;
                if (Phase == 6) { CheckTail(ui); return; }
                Check(!ui.IsSaveBlocked, "Unexpected blocked routine save.");
                if (!ui.IsVisitReady || ui.IsScreenTransitioning) return;
                var dialogue = ui.RoutineDialogue;
                Check(dialogue != null && ui.IsVisitPresentation && ui.LastResultPanelRects.Count == 0 && ui.LastResourceHeaderRects.Count == 0,
                    "First visit must render as a separate fullscreen dialogue.");
                Check(ui.LastActivityMediaRect.width == Screen.width && ui.LastActivityMediaRect.height == Screen.height,
                    "Visit background is not fullscreen.");
                CheckBounds(ui);
                if (Phase == 0)
                {
                    CheckNoCompletion(ui);
                    Check(!ui.AdvanceActivity() && !ui.StartNextPlan() && !ui.ContinueAfterResults(), "Pending dialogue was bypassed by activity navigation.");
                    if (dialogue.CurrentNode.Kind != "Choice")
                    { Check(ui.AdvanceRoutineDialogue(), "Opening advance failed."); Mark(ui); return; }
                    Check(dialogue.Choices.Count == 3, "Three first-visit options missing.");
                    Set("Phase", 1); Mark(ui); return;
                }
                if (Phase == 1)
                {
                    Check(dialogue.CurrentNode.Kind == "Choice" && ui.LastActivityResultLabels.Count >= 3,
                        "Approved choice buttons did not render.");
                    foreach (string text in RoutineDialogueAudit.ChoiceTexts)
                        Check(Contains(ui, text), "Approved choice text missing from rendered view.");
                    if (!CaptureOnce("choice-" + Fixture + "-" + Widths[Profile] + "x" + Heights[Profile])) return;
                    if (Profile < 2) { Set("Profile", Profile + 1); ShowGameView(Profile); Mark(ui); return; }
                    if (Fixture == 0) CheckFailedSaveAndRetry(ui);
                    else Check(ui.ChooseRoutineDialogueOption(RoutineDialogueAudit.ChoiceIds[Fixture]), "Choice checkpoint failed.");
                    Check(!ui.ChooseRoutineDialogueOption(RoutineDialogueAudit.ChoiceIds[(Fixture + 1) % 3]), "Old choice overwrote the selected reply.");
                    Put("SelectedProgress", JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue));
                    Put("SelectedPlayer", JsonUtility.ToJson(ui.Player));
                    Put("SelectedLife", JsonUtility.ToJson(ui.Progression.CaptureState()));
                    Set("Phase", 2);
                    if (Fixture == 0) Restart(); else Mark(ui);
                    return;
                }
                if (Phase == 2)
                {
                    Check(JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue) == Get("SelectedProgress") &&
                        JsonUtility.ToJson(ui.Player) == Get("SelectedPlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("SelectedLife"),
                        "Selected reply resume changed cursor, choice or activity costs.");
                    Check(dialogue.Progress.ChoiceId == RoutineDialogueAudit.ChoiceIds[Fixture] && dialogue.Progress.LineIndex == 0,
                        "Actual choice did not resume at the response checkpoint.");
                    if (Fixture == 0 && !CaptureOnce("resumed-selected-reply")) return;
                    Set("Phase", 3); Mark(ui); return;
                }
                if (Phase == 3)
                {
                    CheckNoCompletion(ui);
                    if (!dialogue.CanComplete) { Check(ui.AdvanceRoutineDialogue(), "Reply/closing advance failed."); Mark(ui); return; }
                    Check(ui.PresentedActivityResultText == "“한가하면 또 들러. 수레 안 탈 때도.”", "Final authored line did not render.");
                    if (!CaptureOnce("final-line-" + Fixture)) return;
                    Put("FinalProgress", JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue));
                    Set("Phase", 4);
                    if (Fixture == 0) Restart(); else Mark(ui);
                    return;
                }
                if (Phase == 4)
                {
                    CheckNoCompletion(ui);
                    Check(dialogue.CanComplete && JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue) == Get("FinalProgress"),
                        "Restart silently completed the last line or changed its cursor.");
                    if (Fixture == 0 && !CaptureOnce("resumed-final-line")) return;
                    if (Fixture == 1) CheckFailedCompletionAndRetry(ui);
                    Check(ui.AdvanceRoutineDialogue() && !ui.AdvanceRoutineDialogue(), "Completion exit must reject a duplicate press.");
                    Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 1 && ui.LifeRunState.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag) &&
                        ui.IsActivityAvailable("ACT_TRAIN_SELF_EMPATHY_BASIC"), "Real completion did not persist once/unlock empathy.");
                    Check(JsonUtility.ToJson(ui.Player) == Get("InitialPlayer") && JsonUtility.ToJson(ui.LifeRunState.RelationStates) == Get("InitialRelations"),
                        "First conversation granted resources, Trust or Stage.");
                    Put("CompletedDialogue", JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue.Completed[0]));
                    Set("Phase", 6); Mark(ui); return;
                }
                throw new InvalidOperationException("Unknown routine audit phase.");
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void CheckFailedSaveAndRetry(HalfMonthPlanPlayTest ui)
        {
            string temp = LifePath + ".tmp";
            Check(!Directory.Exists(temp) && !File.Exists(temp), "Unexpected pre-existing temporary checkpoint.");
            string disk = RoutineDialogueAudit.Fingerprint(LifePath);
            Directory.CreateDirectory(temp);
            try
            {
                SessionState.SetBool(Prefix + "ExpectSaveError", true);
                Check(!ui.ChooseRoutineDialogueOption(RoutineDialogueAudit.ChoiceIds[0]) && ui.IsSaveBlocked,
                    "Failed checkpoint did not block choice/navigation.");
                Check(Int("ExpectedErrors") > 0, "Failure injection did not exercise a real disk write error.");
                Check(ui.RoutineDialogue.Progress.ChoiceId == RoutineDialogueAudit.ChoiceIds[0] &&
                    !ui.AdvanceRoutineDialogue() && !ui.AdvanceActivity() && !ui.StartNextPlan(),
                    "Pending unsaved choice advanced or lost the selected branch.");
                Check(RoutineDialogueAudit.Fingerprint(LifePath) == disk, "Failed checkpoint changed the previous durable save.");
            }
            finally
            { SessionState.SetBool(Prefix + "ExpectSaveError", false); Directory.Delete(temp, false); }
            Check(ui.SaveLifeProgress("ROUTINE_AUDIT_RETRY") && !ui.IsSaveBlocked, "Same-state checkpoint retry failed.");
            Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 0 && !ui.LifeRunState.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag),
                "Save retry inferred conversation completion.");
        }

        private static void CheckTail(HalfMonthPlanPlayTest ui)
        {
            Check(!ui.IsSaveBlocked && ui.LifeRunState.RoutineDialogue.Completed.Count == 1 &&
                JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue.Completed[0]) == Get("CompletedDialogue"), "Preview visit changed first-visit completion.");
            if (ui.IsScreenTransitioning || ui.IsGrowthAnimationPlaying) return;
            if (ui.CurrentScreen == PlanScreen.Calendar)
            {
                Check(ui.HalfMonthOffset == 1 && !ui.HasPendingRoutineDialogue, "Final visit did not return to the next calendar.");
                Check(RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("OriginalCore"), "Routine Play touched Core save.");
                Exit(); return;
            }
            if (ui.IsVisitPresentation)
            {
                if (!ui.IsVisitReady) return;
                if (ui.RoutineDialogue != null && ui.RoutineDialogue.IsComplete) return; // outbound black transition
                Check(ui.RoutineDialogue == null && (ui.ResultActivitySlot == 1 || ui.ResultActivitySlot == 3),
                    "Consecutive/other NPC visit replayed the first conversation.");
                Check(ui.FinishVisitPresentation() && !ui.FinishVisitPresentation(), "Preview exit duplicated activity navigation.");
            }
            else
            {
                Check(ui.ResultActivitySlot == 2 && ui.Settlement.Receipts.Count == 3, "Visit did not return to the scheduled rest activity.");
                Check(ui.AdvanceActivity(), "Rest did not advance to the last visit.");
            }
            Mark(ui);
        }
        private static void CheckFailedCompletionAndRetry(HalfMonthPlanPlayTest ui)
        {
            string temp = LifePath + ".tmp";
            Check(!Directory.Exists(temp) && !File.Exists(temp), "Unexpected temporary completion checkpoint.");
            string disk = RoutineDialogueAudit.Fingerprint(LifePath);
            Directory.CreateDirectory(temp);
            try
            {
                SessionState.SetBool(Prefix + "ExpectSaveError", true);
                Check(!ui.AdvanceRoutineDialogue() && ui.IsSaveBlocked && ui.RoutineDialogue.IsComplete &&
                    ui.LifeRunState.RoutineDialogue.Completed.Count == 1 && !ui.AdvanceRoutineDialogue() && !ui.AdvanceActivity(),
                    "Failed completion checkpoint did not retain one pending completion and block exit.");
                Check(RoutineDialogueAudit.Fingerprint(LifePath) == disk && ui.ResultActivitySlot == 0,
                    "Failed completion checkpoint advanced the activity or changed its durable prior cursor.");
            }
            finally { SessionState.SetBool(Prefix + "ExpectSaveError", false); Directory.Delete(temp, false); }
            Check(ui.SaveLifeProgress("ROUTINE_AUDIT_COMPLETION_RETRY") && !ui.IsSaveBlocked &&
                ui.LifeRunState.RoutineDialogue.Completed.Count == 1, "Completion retry applied duplicate effects.");
        }
        private static void CheckNoCompletion(HalfMonthPlanPlayTest ui)
        { Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 0 && !ui.LifeRunState.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag) &&
                !ui.IsActivityAvailable("ACT_TRAIN_SELF_EMPATHY_BASIC"), "Unfinished dialogue granted completion/tag/unlock."); }
        private static bool Contains(HalfMonthPlanPlayTest ui, string text)
        { foreach (string rendered in ui.LastActivityResultLabels) if (rendered == text) return true; return false; }
        private static void CheckBounds(HalfMonthPlanPlayTest ui)
        { foreach (Rect r in ui.LastEssentialUiRects) Check(r.xMin >= -1 && r.yMin >= -1 && r.xMax <= Screen.width + 1 && r.yMax <= Screen.height + 1,
                "Dialogue control escaped the viewport: " + r); }
        private static void Mark(HalfMonthPlanPlayTest ui) { Set("WaitDraw", ui.DrawCount); Set("WaitFrame", Time.frameCount); }
        private static bool RepaintReady(HalfMonthPlanPlayTest ui)
        {
            if (Math.Abs(Screen.width - Widths[Profile]) > 2 || Math.Abs(Screen.height - Heights[Profile]) > 2)
            { Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "ViewportDeadline", 0), "Requested GameView resize timed out."); return false; }
            return ui.DrawCount > Int("WaitDraw") && Time.frameCount >= Int("WaitFrame") + 2;
        }
        private static void ShowGameView(int profile)
        {
            SessionState.SetFloat(Prefix + "ViewportDeadline", (float)EditorApplication.timeSinceStartup + 12);
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type);
            window.position = new Rect(80, 60, Widths[profile], Heights[profile] + 21);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("CaptureToken") == name && SessionState.GetBool(Prefix + "CaptureDone", false)) return true;
            string path = Path.Combine(Get("ScreenshotDirectory"), name + ".png");
            if (Get("CaptureToken") != name)
            {
                Directory.CreateDirectory(Get("ScreenshotDirectory"));
                Check(!File.Exists(path), "Screenshot evidence already exists: " + name);
                Put("CaptureToken", name); SessionState.SetBool(Prefix + "CaptureDone", false);
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup);
                ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Screenshot timed out.");
            if (!File.Exists(path)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Texture2D png = new Texture2D(2, 2);
            try
            {
                Check(ImageConversion.LoadImage(png, bytes) && png.width == Screen.width && png.height == Screen.height, "Screenshot size mismatch.");
                Color32[] pixels = png.GetPixels32(); int min = 765, max = 0;
                for (int i = 0; i < pixels.Length; i += Math.Max(1, pixels.Length / 5000))
                { int sum = pixels[i].r + pixels[i].g + pixels[i].b; min = Math.Min(min, sum); max = Math.Max(max, sum); }
                Check(max - min > 60, "Dialogue screenshot is blank.");
            }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "CaptureDone", true); Set("Captures", Int("Captures") + 1);
            Debug.Log("[UDT3] ROUTINE DIALOGUE SCREENSHOT | " + path); return true;
        }
        private static void Restart() { Set("Restarts", Int("Restarts") + 1); SessionState.SetBool(Prefix + "RestartPending", true); Exit(); }
        private static void Exit() { SetStage(12); EditorApplication.isPlaying = false; }
        private static void SetStage(int stage) { Set("Stage", stage); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static int Int(string key) => SessionState.GetInt(Prefix + key, 0);
        private static void Set(string key, int value) => SessionState.SetInt(Prefix + key, value);
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static void CaptureLog(string message, string stack, LogType type)
        {
            if (!Active || (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)) return;
            if (SessionState.GetBool(Prefix + "ExpectSaveError", false) && message.Contains("Disk Save")) { Set("ExpectedErrors", Int("ExpectedErrors") + 1); return; }
            if (Get("Error") == "") Put("Error", message);
        }
        private static void Fail(string message) { if (Get("Error") == "") Put("Error", message); SetStage(99); if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false; }
        private static void Finish(bool success)
        {
            string error = Get("Error");
            SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlay; Application.logMessageReceived -= CaptureLog;
            try
            {
                for (int i = 0; i < 3; i++) Restore(i);
                EditorSceneManager.playModeStartScene = Get("OriginalStartScene") == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(Get("OriginalStartScene"));
                Check(RoutineDialogueAudit.Fingerprint(LifePath) == Get("OriginalLife") && RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("OriginalCore") &&
                    RoutineDialogueAudit.Fingerprint(OrdinaryLifePath) == Get("OrdinaryLife"), "Audit saves were not restored exactly.");
                Check(!success || (Int("Entries") == 5 && Int("Restarts") == 2 && Int("Captures") == 14 && Int("ExpectedErrors") > 0), "Required Play entries, resumes, screenshots or disk failure case missing.");
            }
            catch (Exception exception) { success = false; error += " | Cleanup: " + exception.Message; }
            if (success) Debug.Log("[UDT3] ROUTINE DIALOGUE PLAY AUDIT PASS | PlayEntries:5 | Restarts:2 | Choices:3 | Viewports:3 | Screenshots:14" +
                " | DiskFailureRetry:PASS | Completion:ONCE | PreviewEvidence:NONE | FinalVisitToCalendar:PASS | SaveVersion:17 | Saves:RESTORED");
            else Debug.LogError("[UDT3] ROUTINE DIALOGUE PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static string FileAt(int i) => LifePath + (i == 0 ? "" : i == 1 ? ".tmp" : ".bak");
        private static void Backup(int i)
        {
            string path = FileAt(i); bool exists = File.Exists(path);
            SessionState.SetBool(Prefix + "BackupExists" + i, exists);
            Put("BackupBytes" + i, exists ? Convert.ToBase64String(File.ReadAllBytes(path)) : "");
            Put("BackupTime" + i, exists ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "0");
        }
        private static void Restore(int i)
        {
            string path = FileAt(i);
            if (!SessionState.GetBool(Prefix + "BackupExists" + i, false)) { if (File.Exists(path)) File.Delete(path); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, Convert.FromBase64String(Get("BackupBytes" + i)));
            File.SetLastWriteTimeUtc(path, new DateTime(long.Parse(Get("BackupTime" + i)), DateTimeKind.Utc));
        }
        private static string Argument(string name)
        { string[] args = Environment.GetCommandLineArgs(); for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1]; return ""; }
        private static void Check(bool value, string reason) => RoutineDialogueAudit.Check(value, reason);
    }
}
#endif
