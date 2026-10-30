#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Actual Editor Play Mode smoke audit in a disposable project copy.
    /// Invoke with -executeMethod and WITHOUT -quit; this audit exits Unity.
    /// Optional: -calendarScreenshotPath <absolute PNG output path>.
    /// </summary>
    [InitializeOnLoad]
    public static class LifeCalendarPlayModeAudit
    {
        private const string Prefix = "UDT3.CalendarPlayAudit.";
        private const string ScenePath = "Assets/_UDT3/Scenes/CalendarPlayTest.unity";
        private const string BootstrapPath = "Assets/Scenes/Bootstrap.unity";
        private const int FirstEntry = 1, FirstPlay = 2, Capture = 3, FirstExit = 4;
        private const int SecondEntry = 5, SecondPlay = 6, FinalExit = 7, FailedExit = 99;
        private const int BootstrapEntry = 8, BootstrapPlay = 9, BootstrapExit = 10;

        static LifeCalendarPlayModeAudit()
        {
            if (SessionState.GetBool(Prefix + "Active", false)) Attach();
        }

        public static void Execute()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != "UDT3_AutomatedAudit" ||
                Application.productName != "C02ResponsibilityConfirm" ||
                Path.GetFileName(persistent) != "C02ResponsibilityConfirm" ||
                Path.GetFileName(Path.GetDirectoryName(persistent)) != "UDT3_AutomatedAudit")
            {
                throw new InvalidOperationException(
                    "Calendar Play audit requires a disposable batch project with the isolated audit product identity.");
            }
            if (SessionState.GetBool(Prefix + "Active", false))
                throw new InvalidOperationException("Calendar Play audit is already running.");

            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetString(Prefix + "Error", "");
            SessionState.SetString(Prefix + "PreviousStartScene",
                AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetString(Prefix + "ScreenshotStatus", "NOT_REQUESTED");
            SessionState.SetString(Prefix + "ScreenshotPath", "");
            SessionState.SetBool(Prefix + "FirstUiDrawn", false);
            SessionState.SetBool(Prefix + "SecondUiDrawn", false);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 120f);
            Attach();
            try
            {
                SessionState.SetString(Prefix + "SaveSnapshot", SaveSnapshot());
                SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
                Check(scene != null, "Calendar Play scene missing");
                string screenshot = Argument("-calendarScreenshotPath");
                if (!string.IsNullOrEmpty(screenshot))
                {
                    Check(Path.IsPathRooted(screenshot) &&
                        string.Equals(Path.GetExtension(screenshot), ".png", StringComparison.OrdinalIgnoreCase),
                        "Screenshot output must be an absolute .png path");
                    SessionState.SetString(Prefix + "ScreenshotPath", Path.GetFullPath(screenshot));
                }
                ShowGameView();
                SetStage(FirstEntry);
                EditorApplication.delayCall += EnterPlay;
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            Application.logMessageReceived -= CaptureLog;
            Application.logMessageReceived += CaptureLog;
        }

        private static void EnterPlay()
        {
            int stage = SessionState.GetInt(Prefix + "Stage", 0);
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            try
            {
                if (stage != FirstEntry && stage != SecondEntry && stage != BootstrapEntry) return;
                Check(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) ==
                    SessionState.GetString(Prefix + "PreviousStartScene", ""),
                    "Calendar test menu did not restore the prior Play start scene");
                if (stage == BootstrapEntry)
                {
                    SceneAsset bootstrap = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapPath);
                    Check(bootstrap != null, "Bootstrap regression scene missing");
                    EditorSceneManager.playModeStartScene = bootstrap;
                    EditorApplication.isPlaying = true;
                }
                else LifeCalendarPlayTestMenu.StartCalendarTest();
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            try
            {
                int stage = SessionState.GetInt(Prefix + "Stage", 0);
                if (stage != FailedExit)
                    Check(string.IsNullOrEmpty(SessionState.GetString(Prefix + "Error", "")),
                        "Unexpected Unity Error/Exception before Play Mode transition");
                if (change == PlayModeStateChange.EnteredPlayMode)
                {
                    Check(stage == FirstEntry || stage == SecondEntry || stage == BootstrapEntry,
                        "Unexpected Play Mode entry");
                    ShowGameView();
                    SetStage(stage == FirstEntry ? FirstPlay : stage == SecondEntry ? SecondPlay : BootstrapPlay);
                }
                else if (change == PlayModeStateChange.EnteredEditMode)
                {
                    if (stage == FirstExit)
                    {
                        CheckSaveUnchanged();
                        SetStage(SecondEntry);
                        EditorApplication.delayCall += EnterPlay;
                    }
                    else if (stage == FinalExit)
                    {
                        CheckSaveUnchanged();
                        SetStage(BootstrapEntry);
                        EditorApplication.delayCall += EnterPlay;
                    }
                    else if (stage == BootstrapExit) Finish(true);
                    else if (stage == FailedExit) Finish(false);
                }
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            try
            {
                int stage = SessionState.GetInt(Prefix + "Stage", 0);
                if (stage == FailedExit)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode) Finish(false);
                    else if (Elapsed() > 10) Finish(false);
                    return;
                }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0),
                    "Play Mode audit timed out");
                Check(string.IsNullOrEmpty(SessionState.GetString(Prefix + "Error", "")),
                    "Unexpected Unity Error/Exception");
                if (stage != FirstPlay && stage != SecondPlay && stage != Capture && stage != BootstrapPlay) return;
                if (!EditorApplication.isPlaying || Elapsed() < 0.3) return;

                if (stage == BootstrapPlay)
                {
                    AuditBootstrapUi();
                    SetStage(BootstrapExit);
                    EditorApplication.isPlaying = false;
                    return;
                }
                LifeCalendarPlayTest controller = FindController();
                if (stage == Capture)
                {
                    PollScreenshot(controller);
                    return;
                }
                // Give GameView a chance to paint, but a headless run remains a logic-only smoke test.
                if (controller.DrawCount == 0 && Elapsed() < 3) return;
                SessionState.SetBool(Prefix + (stage == FirstPlay ? "FirstUiDrawn" : "SecondUiDrawn"),
                    controller.DrawCount > 0);
                if (stage == FirstPlay)
                {
                    AuditControls(controller);
                    CheckSaveUnchanged();
                    BeginScreenshot(controller);
                }
                else
                {
                    Check(controller.Offset == 0, "Second Play entry retained the previous session offset");
                    CheckDate(controller, 1, 3, 1, 1, 4);
                    CheckSaveUnchanged();
                    SetStage(FinalExit);
                    EditorApplication.isPlaying = false;
                }
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void AuditBootstrapUi()
        {
            Check(SceneManager.GetActiveScene().path == BootstrapPath, "Bootstrap regression loaded the wrong scene");
            CoreEventRunner[] runners = UnityEngine.Object.FindObjectsByType<CoreEventRunner>(
                FindObjectsInactive.Include);
            CoreEventMinimalUiController[] views = UnityEngine.Object.FindObjectsByType<CoreEventMinimalUiController>(
                FindObjectsInactive.Include);
            Check(runners.Length == 1 && runners[0].isActiveAndEnabled && runners[0].RunState != null &&
                runners[0].CoreEvent != null, "Bootstrap runner did not boot");
            Check(views.Length == 1 && views[0].isActiveAndEnabled &&
                views[0].TryGetCurrentUiState(out _, out _, out _), "Bootstrap must create exactly one usable Core UI");
            Check(UnityEngine.Object.FindObjectsByType<LifeCalendarPlayTest>(
                FindObjectsInactive.Include).Length == 0,
                "Calendar test controller leaked into Bootstrap");
            Debug.Log("[UDT3] BOOTSTRAP CORE UI PLAY PASS | Instances:1 | BootMode:" + runners[0].LastBootMode);
        }

        private static LifeCalendarPlayTest FindController()
        {
            Scene scene = SceneManager.GetActiveScene();
            Check(scene.path == ScenePath, "Wrong scene entered Play Mode: " + scene.path);
            LifeCalendarPlayTest[] controllers = UnityEngine.Object.FindObjectsByType<LifeCalendarPlayTest>(
                FindObjectsInactive.Include);
            Check(controllers.Length == 1 && controllers[0].isActiveAndEnabled && controllers[0].Calendar != null,
                "Calendar controller/data did not initialize | " + DescribeCalendarState(scene, controllers));
            Check(UnityEngine.Object.FindObjectsByType<CoreEventRunner>(
                FindObjectsInactive.Include).Length == 0, "Core runner leaked into Calendar Play");
            Check(UnityEngine.Object.FindObjectsByType<CoreEventMinimalUiController>(
                FindObjectsInactive.Include).Length == 0, "Core UI leaked into Calendar Play");
            Camera camera = UnityEngine.Object.FindAnyObjectByType<Camera>();
            Check(camera != null && camera.isActiveAndEnabled, "Calendar Play camera missing");
            return controllers[0];
        }

        private static string DescribeCalendarState(Scene scene, LifeCalendarPlayTest[] controllers)
        {
            string detail = "Count:" + controllers.Length + " | Scene:" + scene.path +
                " | RootCount:" + scene.rootCount + " | IsPlaying:" + Application.isPlaying +
                " | IsPaused:" + EditorApplication.isPaused + " | Frame:" + Time.frameCount;
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
                detail += " | Root[" + i + "]:" + roots[i].name + "(Active:" + roots[i].activeInHierarchy + ")";
            for (int i = 0; i < controllers.Length; i++)
            {
                LifeCalendarPlayTest controller = controllers[i];
                SerializedProperty definition = new SerializedObject(controller).FindProperty("definition");
                UnityEngine.Object data = definition?.objectReferenceValue;
                detail += " | Controller[" + i + "]:" + controller.name +
                    "(Scene:" + controller.gameObject.scene.path +
                    ",ActiveSelf:" + controller.gameObject.activeSelf +
                    ",ActiveInHierarchy:" + controller.gameObject.activeInHierarchy +
                    ",Enabled:" + controller.enabled + ",IsActiveAndEnabled:" + controller.isActiveAndEnabled +
                    ",Calendar:" + (controller.Calendar == null ? "NULL" : "READY") +
                    ",Definition:" + (data == null ? "NULL" : AssetDatabase.GetAssetPath(data)) +
                    ",DrawCount:" + controller.DrawCount + ")";
            }
            return detail;
        }

        private static void AuditControls(LifeCalendarPlayTest controller)
        {
            LifeCalendar calendar = controller.Calendar;
            Check(controller.Offset == 0 && calendar.StartMonth == 3 && calendar.YearCount == 5 &&
                calendar.ActivitiesPerHalfMonth == 4 && calendar.TotalHalfMonths == 120 &&
                calendar.TotalActivitySlots == 480, "Calendar definition/start state mismatch");
            Check(!controller.PreviousHalfMonth() && controller.Offset == 0, "Previous moved before the first half-month");

            int expectedYear = 1, expectedMonth = 3, expectedHalf = 1;
            for (int offset = 0; offset < 120; offset++)
            {
                Check(controller.Offset == offset, "Forward control skipped or repeated a half-month");
                CheckDate(controller, expectedYear, expectedMonth, expectedHalf, offset * 4 + 1, offset * 4 + 4);
                Check(calendar.GetOffset(expectedYear, expectedMonth, expectedHalf) == offset, "Date inverse mismatch");
                if (offset == 119) break;
                Check(controller.NextHalfMonth(), "Next stopped before the final half-month");
                if (expectedHalf == 1) expectedHalf = 2;
                else
                {
                    expectedHalf = 1;
                    expectedMonth = expectedMonth == 12 ? 1 : expectedMonth + 1;
                    if (expectedMonth == 3) expectedYear++;
                }
            }
            CheckDate(controller, 5, 2, 2, 477, 480);
            Check(!controller.NextHalfMonth() && controller.Offset == 119, "Final half-month overflowed");
            for (int offset = 118; offset >= 0; offset--)
                Check(controller.PreviousHalfMonth() && controller.Offset == offset, "Rewind skipped a half-month");
            Check(!controller.PreviousHalfMonth() && controller.Offset == 0, "Rewind underflowed");

            controller.ShowDate(1, 2, 2);
            Check(controller.Offset == 23, "Year-end shortcut mismatch");
            Check(controller.NextHalfMonth(), "Could not cross year boundary");
            CheckDate(controller, 2, 3, 1, 97, 100);
            controller.ShowDate(5, 2, 2);
            Check(controller.Offset == 119 && !controller.NextHalfMonth(), "Final-date shortcut mismatch");
            controller.ResetPreview();
            Check(controller.Offset == 0, "Reset control failed");
            CheckDate(controller, 1, 3, 1, 1, 4);
            Debug.Log("[UDT3] CALENDAR PLAY CONTROLS PASS | ForwardDates:120 | Rewind:119" +
                " | Start/YearEnd/RunEnd:PASS | Reset:PASS | CoreRunner/UI:ABSENT");
        }

        private static void CheckDate(LifeCalendarPlayTest controller, int year, int month, int half, int first, int last)
        {
            LifeCalendarDate date = controller.Calendar.GetDate(controller.Offset);
            Check(date.Year == year && date.Month == month && date.Half == half &&
                date.FirstActivitySlotNumber == first && date.LastActivitySlotNumber == last,
                "Displayed calendar data mismatch at offset " + controller.Offset);
        }

        private static void BeginScreenshot(LifeCalendarPlayTest controller)
        {
            string path = SessionState.GetString(Prefix + "ScreenshotPath", "");
            if (string.IsNullOrEmpty(path)) { LeaveFirstPlay(controller); return; }
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || controller.DrawCount == 0)
            {
                SessionState.SetString(Prefix + "ScreenshotStatus", "UNAVAILABLE_HEADLESS_OR_NO_GUI_DRAW");
                LeaveFirstPlay(controller);
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            SessionState.SetString(Prefix + "ScreenshotPriorStamp", File.Exists(path)
                ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "ABSENT");
            SessionState.SetString(Prefix + "ScreenshotStatus", "PENDING");
            SetStage(Capture);
            ScreenCapture.CaptureScreenshot(path);
        }

        private static void PollScreenshot(LifeCalendarPlayTest controller)
        {
            string path = SessionState.GetString(Prefix + "ScreenshotPath", "");
            if (File.Exists(path) && new FileInfo(path).Length > 8 &&
                File.GetLastWriteTimeUtc(path).Ticks.ToString() !=
                    SessionState.GetString(Prefix + "ScreenshotPriorStamp", ""))
            {
                byte[] header = new byte[8];
                using (FileStream input = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    input.Read(header, 0, header.Length);
                if (header[0] == 137 && header[1] == 80 && header[2] == 78 && header[3] == 71)
                {
                    SessionState.SetString(Prefix + "ScreenshotStatus", "CAPTURED");
                    Debug.Log("[UDT3] CALENDAR PLAY SCREENSHOT | " + path);
                    LeaveFirstPlay(controller);
                    return;
                }
            }
            if (Elapsed() > 12)
            {
                SessionState.SetString(Prefix + "ScreenshotStatus", "UNAVAILABLE_CAPTURE_TIMEOUT");
                LeaveFirstPlay(controller);
            }
        }

        private static void LeaveFirstPlay(LifeCalendarPlayTest controller)
        {
            // Exit from a nonzero position so the second entry proves a fresh session.
            controller.ShowDate(3, 10, 2);
            Check(controller.Offset != 0, "Restart fixture setup failed");
            CheckSaveUnchanged();
            SetStage(FirstExit);
            EditorApplication.isPlaying = false;
        }

        private static void CheckSaveUnchanged()
        {
            Check(SaveSnapshot() == SessionState.GetString(Prefix + "SaveSnapshot", ""),
                "Calendar Play changed save existence or bytes");
        }

        private static string SaveSnapshot()
        {
            string path = RunStateFileStore.GetDebugSavePath();
            return FileFingerprint(path) + "|" + FileFingerprint(path + ".tmp") + "|" + FileFingerprint(path + ".bak");
        }

        private static string FileFingerprint(string path)
        {
            if (!File.Exists(path)) return "ABSENT";
            using (SHA256 hash = SHA256.Create())
                return Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)));
        }

        private static void ShowGameView()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Type gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            if (gameView == null) return;
            EditorWindow window = EditorWindow.GetWindow(gameView);
            window.Show();
            window.Focus();
            window.Repaint();
        }

        private static string Argument(string name)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            for (int i = 0; i < arguments.Length; i++)
                if (arguments[i] == name)
                {
                    if (i + 1 >= arguments.Length) throw new ArgumentException("Missing value for " + name);
                    return arguments[i + 1];
                }
            return "";
        }

        private static void SetStage(int stage)
        {
            SessionState.SetInt(Prefix + "Stage", stage);
            SessionState.SetFloat(Prefix + "StageStarted", (float)EditorApplication.timeSinceStartup);
        }

        private static double Elapsed() => EditorApplication.timeSinceStartup -
            SessionState.GetFloat(Prefix + "StageStarted", 0);

        private static void CaptureLog(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert) &&
                string.IsNullOrEmpty(SessionState.GetString(Prefix + "Error", "")))
                SessionState.SetString(Prefix + "Error", message);
        }

        private static void Fail(string message)
        {
            string prior = SessionState.GetString(Prefix + "Error", "");
            SessionState.SetString(Prefix + "Error", string.IsNullOrEmpty(prior) ? message : prior);
            SetStage(FailedExit);
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false;
            else Finish(false);
        }

        private static void Finish(bool passed)
        {
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            if (!string.IsNullOrEmpty(SessionState.GetString(Prefix + "Error", ""))) passed = false;
            SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            Application.logMessageReceived -= CaptureLog;
            string previous = SessionState.GetString(Prefix + "PreviousStartScene", "");
            EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(previous)
                ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
            if (passed)
                Debug.Log("[UDT3] LIFE CALENDAR PLAY MODE AUDIT PASS | CalendarPlayEntries:2 | BootstrapPlayEntries:1 | Dates:120" +
                    " | Controls:PASS | ReentryReset:PASS | CalendarCoreRunner/UI:ABSENT | CalendarSaveFiles:UNCHANGED" +
                    " | BootstrapCoreUI:1" +
                    " | FirstOnGUI:" + SessionState.GetBool(Prefix + "FirstUiDrawn", false) +
                    " | SecondOnGUI:" + SessionState.GetBool(Prefix + "SecondUiDrawn", false) +
                    " | Screenshot:" + SessionState.GetString(Prefix + "ScreenshotStatus", "") + " | Errors:0");
            else Debug.LogError("[UDT3] LIFE CALENDAR PLAY MODE AUDIT FAIL | " + SessionState.GetString(Prefix + "Error", ""));
            EditorApplication.Exit(passed ? 0 : 1);
        }

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
