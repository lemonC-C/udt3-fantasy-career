#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class VisitPurchasePlayAudit
    {
        private const string Key = "UDT3.PurchasePlay.";
        private static bool Active => SessionState.GetBool(Key + "Active", false);
        private static int Phase { get => GetInt("Phase"); set => Set("Phase", value); }
        private static int Case { get => GetInt("Case"); set => Set("Case", value); }
        private static string SavePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, VisitPurchasePlayTestMenu.SaveFileName);
        static VisitPurchasePlayAudit() { if (Active) Attach(); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); Check(!Active && !EditorApplication.isPlayingOrWillChangePlaymode, "Edit mode required.");
            for (int i = 0; i < 3; i++)
            {
                string file = SavePath + (i == 0 ? "" : i == 1 ? ".tmp" : ".bak");
                Check(!Directory.Exists(file), "Audit save unexpectedly is a directory.");
                SessionState.SetBool(Key + "Exists" + i, File.Exists(file));
                Put("Bytes" + i, File.Exists(file) ? Convert.ToBase64String(File.ReadAllBytes(file)) : "");
            }
            string[] args = Environment.GetCommandLineArgs(); string folder = "";
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-stage0Screenshots") folder = args[i + 1];
            Check(Path.IsPathRooted(folder), "Fresh screenshot folder required."); Directory.CreateDirectory(folder);
            Put("Screens", folder); Put("Error", "");
            foreach (string counter in new[] { "Captures", "Restarts", "Retries", "Case" }) Set(counter, 0);
            SessionState.SetBool(Key + "Active", true); SessionState.SetFloat(Key + "Deadline", (float)EditorApplication.timeSinceStartup + 600);
            Attach(); Prepare(); Enter();
        }
        private static void Attach()
        { EditorApplication.update -= Tick; EditorApplication.update += Tick; Application.logMessageReceived -= Log; Application.logMessageReceived += Log; }
        private static void Prepare()
        {
            Check(RunStateFileStore.TrySave(VisitPurchaseAudit.NewFixture(240, applyFirst: false), SavePath, out _), "Purchase Play fixture failed.");
            Phase = 0;
        }
        private static void Enter()
        {
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); var view = EditorWindow.GetWindow(type);
            view.position = Case == 0 ? new Rect(80, 60, 1100, 820) : new Rect(80, 60, 800, 501);
            view.Show(); view.Focus(); VisitPurchasePlayTestMenu.StartTest();
        }
        private static void Tick()
        {
            if (!Active) return;
            try
            {
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "Deadline", 0), "Purchase Play timed out.");
                Check(Get("Error") == "", Get("Error"));
                if (Phase == 50 || Phase == 55 || Phase == 60)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    if (Phase == 50) Phase = 3;
                    else if (Phase == 55) Phase = 9;
                    else { Case++; if (Case == 2) { Finish(true, ""); return; } Prepare(); }
                    Enter(); return;
                }
                if (!EditorApplication.isPlaying) return;
                Application.runInBackground = true;
                var ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>();
                if (ui?.Progression == null || ui.DrawCount < 2) return;
                Check(ui.LifeSavePath == SavePath, "Unexpected purchase test save.");
                Check(!ui.IsSaveBlocked, "Unexpected checkpoint block.");
                if (ui.IsScreenTransitioning || ui.IsGrowthAnimationPlaying)
                {
                    if (Phase == 11 || Phase == 12) ResetMenuRepaint();
                    return;
                }
                if (Phase == 0) { Check(ui.ApplySlotXp(0), "Market visit did not begin."); Phase = 1; return; }
                if (Phase == 1 || Phase == 3)
                {
                    Check(ui.IsVisitPresentation, "Market exit skipped the purchase menu before any purchase: " + ui.Feedback);
                    if (!ui.IsVisitPurchaseOpen) { ProgressDialogue(ui); return; }
                    Check(!ui.AdvanceActivity() && !ui.ContinueAfterResults(), "Shopping allowed itinerary bypass.");
                    PointerCannotAdvance(ui);
                    if (Phase == 1)
                    {
                        Check(ui.Player.Gold == 240, "Initial gold differs.");
                        if (!Capture("shop-before")) return;
                        FailedPurchaseSave(ui); Phase = 2; return;
                    }
                    Check(ui.Player.Gold == 208 && ui.Player.OwnsItem(VisitPurchaseAudit.Knowledge), "Purchase not restored atomically.");
                    Check(!ui.PurchaseVisitItem(VisitPurchaseAudit.Knowledge), "Restored duplicate charged again.");
                    Check(ui.PurchaseVisitItem(VisitPurchaseAudit.Observation) && ui.Player.Gold == 176, "Second book purchase failed.");
                    Phase = 4; return;
                }
                if (Phase == 2)
                {
                    Check(ui.IsVisitPurchaseOpen && ui.Player.Gold == 208, "Retry changed purchase.");
                    if (!Capture("shop-first-owned")) return;
                    Set("Restarts", GetInt("Restarts") + 1); Phase = 50; EditorApplication.isPlaying = false; return;
                }
                if (Phase == 4)
                {
                    if (!Capture("shop-both-owned")) return;
                    Check(ui.CloseVisitPurchaseMenu(), "Shopping exit failed."); Phase = 5; return;
                }
                if (Phase == 5)
                {
                    if (ui.CurrentScreen != PlanScreen.Calendar) { ProgressResults(ui); return; }
                    Check(ui.HalfMonthOffset == 1 && ui.Player.Gold == 176 && ui.Player.InventoryIds.Count == 2, "Shopping calendar result differs.");
                    if (!Capture("calendar-unlocked")) return;
                    Check(ui.OpenSlotPicker(0) && ui.ChooseActivityKind("LEARN"), "Lesson menu did not open.");
                    ResetMenuRepaint(); Phase = 11; return;
                }
                if (Phase == 11 || Phase == 12)
                {
                    if (!FreshMenuRepaint(ui)) return;
                    Check(ui.ActivityCardTextFits, "Lesson title, description, condition or result overflows.");
                    foreach (Rect rect in ui.LastEssentialUiRects)
                        Check(rect.xMin >= -1 && rect.yMin >= -1 && rect.xMax <= Screen.width + 1 && rect.yMax <= Screen.height + 1, "Lesson UI outside viewport.");
                    VerifyLessonPageLabels(ui);
                    if (!Capture(Phase == 11 ? "lesson-menu-first" : "lesson-menu-last")) return;
                    if (Phase == 11)
                    {
                        // This fixture has only the instructor's lesson unlocked. Capture another
                        // fresh repaint of the actual first page rather than inventing a locked page.
                        ResetMenuRepaint(); EditorApplication.QueuePlayerLoopUpdate(); Phase = 12; return;
                    }
                    Check(ui.CloseActivityPopup() && ui.BackToCalendar(), "Lesson menu close failed."); Phase = 13; return;
                }
                if (Phase == 13)
                {
                    string learn = ui.Catalog.Cards.First(c => c.ModeId.Value == "LEARN" && c.OwnerNpcId.Value == "NPC_INSTRUCTOR").ActivityId.Value;
                    string[] activities = { "ACT_TRAIN_SELF_KNOWLEDGE_BASIC", "ACT_TRAIN_SELF_OBSERVATION_BASIC", learn, learn };
                    for (int i = 0; i < 4; i++)
                        Check(ui.SelectSlot(i) && ui.SelectMode(ui.Catalog.FindCard(activities[i]).ModeId.Value) && ui.ChooseActivity(activities[i]), "Unlocked activity selection failed.");
                    Check(ui.ConfirmPlan() && ui.ApplySlotXp(0), "Unlocked plan did not execute."); Phase = 6; return;
                }
                if (Phase == 6)
                {
                    if (!Capture("knowledge-training")) return;
                    Check(ui.AdvanceActivity(), "Knowledge training advance failed."); Phase = 7; return;
                }
                if (Phase == 7) { Check(ui.AdvanceActivity(), "Observation training advance failed."); Phase = 8; return; }
                if (Phase == 8)
                {
                    Check(ui.ResultActivitySlot == 2 && ui.Player.Gold == 116, "Lesson did not consume only 60G.");
                    if (!Capture("instructor-lesson")) return;
                    Check(ui.AdvanceActivity(), "Lesson result advance failed."); Phase = 14; return;
                }
                if (Phase == 14)
                {
                    Check(ui.ResultActivitySlot == 3 && ui.Player.Gold == 56, "Second lesson did not consume exactly 60G.");
                    if (!Capture("instructor-lesson-repeat")) return;
                    Set("Restarts", GetInt("Restarts") + 1); Phase = 55; EditorApplication.isPlaying = false; return;
                }
                if (Phase == 9)
                {
                    Check(ui.ContinueAfterResults(), "Final calendar return failed."); Phase = 10; return;
                }
                if (Phase == 10)
                {
                    Check(ui.CurrentScreen == PlanScreen.Calendar && ui.HalfMonthOffset == 2 && ui.Player.Gold == 56, "Final life flow differs.");
                    Check(ui.Player.TryGetStatProgress("STAT_KNOWLEDGE", out int knowledge, out _) && knowledge > 10 &&
                        ui.Player.TryGetStatProgress("STAT_OBSERVATION", out int observation, out _) && observation > 10, "Purchased training XP missing.");
                    foreach (Rect rect in ui.LastEssentialUiRects)
                        Check(rect.xMin >= -1 && rect.yMin >= -1 && rect.xMax <= Screen.width + 1 && rect.yMax <= Screen.height + 1, "Landscape control outside viewport.");
                    if (!Capture("calendar-complete")) return;
                    Phase = 60; EditorApplication.isPlaying = false;
                }
            }
            catch (Exception e) { Finish(false, e.ToString()); }
        }
        private static void ProgressDialogue(HalfMonthPlanPlayTest ui)
        {
            if (!ui.IsVisitReady) return;
            var session = ui.RoutineDialogue;
            if (session != null && !session.IsComplete && session.CurrentNode.Kind == "Choice")
                Check(ui.ChooseRoutineDialogueOption(session.Choices[0].ChoiceId), "Visit choice failed.");
            else Check(ui.FinishVisitPresentation(), "Visit progression failed.");
        }
        private static void ProgressResults(HalfMonthPlanPlayTest ui)
        {
            if (ui.IsVisitPresentation) return; // The queued black fade exits on the next rendered frame.
            if (ui.Settlement.IsComplete) Check(ui.ContinueAfterResults(), "Rest itinerary return failed.");
            else Check(ui.AdvanceActivity(), "Rest itinerary progression failed.");
        }
        private static void PointerCannotAdvance(HalfMonthPlanPlayTest ui)
        {
            var method = typeof(HalfMonthPlanPlayTest).GetMethod("ProcessDialoguePointer", BindingFlags.Instance | BindingFlags.NonPublic);
            string before = JsonUtility.ToJson(ui.LifeRunState); int slot = ui.ResultActivitySlot;
            foreach (bool touch in new[] { false, true })
            {
                method.Invoke(ui, new object[] { true, false, touch, 1, new Vector2(Screen.width * .5f, Screen.height * .5f), false });
                method.Invoke(ui, new object[] { false, true, touch, 1, new Vector2(Screen.width * .5f, Screen.height * .5f), false });
            }
            Check(ui.IsVisitPurchaseOpen && ui.ResultActivitySlot == slot && before == JsonUtility.ToJson(ui.LifeRunState), "Mouse/touch leaked through shop into dialogue.");
        }
        private static void FailedPurchaseSave(HalfMonthPlanPlayTest ui)
        {
            string tmp = SavePath + ".tmp", disk = RoutineDialogueAudit.Fingerprint(SavePath);
            Check(!Directory.Exists(tmp) && !File.Exists(tmp), "Temporary save path occupied."); Directory.CreateDirectory(tmp);
            try
            {
                SessionState.SetBool(Key + "ExpectedError", true);
                Check(!ui.PurchaseVisitItem(VisitPurchaseAudit.Knowledge) && ui.IsSaveBlocked, "Injected write failure did not block UI.");
                Check(ui.Player.Gold == 208 && ui.Player.OwnsItem(VisitPurchaseAudit.Knowledge), "Pending purchase is not atomic.");
                Check(!ui.PurchaseVisitItem(VisitPurchaseAudit.Observation) && !ui.CloseVisitPurchaseMenu(), "Failed save allowed more actions.");
                Check(disk == RoutineDialogueAudit.Fingerprint(SavePath), "Failed save changed previous disk bytes.");
            }
            finally { SessionState.SetBool(Key + "ExpectedError", false); Directory.Delete(tmp, false); }
            string before = JsonUtility.ToJson(ui.LifeRunState);
            Check(ui.SaveLifeProgress("PURCHASE_RETRY") && before == JsonUtility.ToJson(ui.LifeRunState), "Retry repeated purchase effects.");
            Set("Retries", GetInt("Retries") + 1);
        }
        private static bool Capture(string label)
        {
            string name = "case" + Case + "-" + label;
            string path = Path.Combine(Get("Screens"), name + ".png");
            if (Get("Capture") != name)
            { Check(!File.Exists(path), "Fresh screenshot evidence required."); Put("Capture", name); ScreenCapture.CaptureScreenshot(path); return false; }
            if (!File.Exists(path)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 100 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Set("Captures", GetInt("Captures") + 1); return true;
        }
        private static void ResetMenuRepaint() => Set("MenuStableDraw", -1);
        private static bool FreshMenuRepaint(HalfMonthPlanPlayTest ui)
        {
            int requestedPage = (int)typeof(HalfMonthPlanPlayTest).GetField("popupPage", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ui);
            if (requestedPage != 0 || ui.PresentedScreenOpacity < .999f)
            { ResetMenuRepaint(); return false; }
            // Tick already waits for the production fade to finish. Then require two new,
            // fully opaque frames so checks and screenshot cannot inspect the previous page.
            if (GetInt("MenuStableDraw") < 0)
            {
                Set("MenuStableDraw", ui.DrawCount); Set("MenuStableFrame", Time.frameCount);
                EditorApplication.QueuePlayerLoopUpdate();
                return false;
            }
            return ui.DrawCount >= GetInt("MenuStableDraw") + 2 && Time.frameCount >= GetInt("MenuStableFrame") + 2;
        }
        private static void VerifyLessonPageLabels(HalfMonthPlanPlayTest ui)
        {
            var lessons = ui.Catalog.Cards.Where(c => c.ModeId.Value == "LEARN").ToArray();
            Check(lessons.Length == 12, "Approved lesson catalog must contain twelve lessons.");
            var visible = lessons.Where(c => ui.IsActivityAvailable(c.ActivityId.Value)).ToArray();
            Check(visible.Length > 0 && ui.RenderedPopupActivityCount == visible.Length,
                "Lesson menu must render exactly the currently unlocked lessons.");
            foreach (var card in visible)
            {
                string title = card.DisplayName;
                Check(ui.LastPageLabels.Contains(title), "Unlocked lesson title missing: " + card.ActivityId.Value);
                Check(ui.LastPageLabels.Contains("돈 -60G") && ui.LastPageLabels.Contains("기력 -24") &&
                    ui.LastPageLabels.Contains("피로 +6") && ui.LastPageLabels.Contains(card.PrimaryStatLabel + " +20 XP"),
                    "Separated lesson cost and expected result missing: " + card.ActivityId.Value);
            }
            foreach (var card in lessons.Where(c => !ui.IsActivityAvailable(c.ActivityId.Value)))
            {
                Check(!ui.LastPageLabels.Contains(card.DisplayName),
                    "Locked lesson title leaked into the menu: " + card.ActivityId.Value);
                Check(string.IsNullOrEmpty(card.LockReason) || !ui.LastPageLabels.Contains(card.LockReason),
                    "Locked lesson condition leaked into the menu: " + card.ActivityId.Value);
            }
            Check(!lessons.Any(card => ui.LastPageLabels.Contains(card.Description)),
                "Lesson descriptions must remain omitted from the current compact layout.");
        }
        private static string LessonTitle(string displayName)
        {
            string title = displayName.Trim();
            if (title.EndsWith("배우기", StringComparison.Ordinal)) title = title.Substring(0, title.Length - 3).TrimEnd();
            return title + "\n배우기";
        }
        private static void Log(string text, string stack, LogType type)
        {
            if (!Active || (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)) return;
            if (SessionState.GetBool(Key + "ExpectedError", false) && text.StartsWith("[UDT3] Disk Save", StringComparison.Ordinal)) return;
            Put("Error", text);
        }
        private static void Finish(bool okay, string error)
        {
            SessionState.SetBool(Key + "Active", false); EditorApplication.update -= Tick; Application.logMessageReceived -= Log;
            for (int i = 0; i < 3; i++)
            {
                string file = SavePath + (i == 0 ? "" : i == 1 ? ".tmp" : ".bak");
                if (SessionState.GetBool(Key + "Exists" + i, false)) File.WriteAllBytes(file, Convert.FromBase64String(Get("Bytes" + i)));
                else if (File.Exists(file)) File.Delete(file);
            }
            if (okay && (GetInt("Captures") != 20 || GetInt("Restarts") != 4 || GetInt("Retries") != 2)) { okay = false; error = "Required evidence incomplete."; }
            if (okay) Debug.Log("[UDT3] VISIT PURCHASE PLAY AUDIT PASS | LandscapeLayouts:2 | Screenshots:20 | Restarts:4 | SaveFailureRetries:2 | MouseTouchLeakage:REJECTED | LearnMenuTextAndBounds:PASS | LearnMenuUnlockedOnly:PASS | FreshOpaqueMenuRepaints:2 | TwoLessonsPerPlan:PASS | BookTrainingLessonCalendar:PASS | SaveVersion:17");
            else Debug.LogError("[UDT3] VISIT PURCHASE PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(okay ? 0 : 1);
        }
        private static int GetInt(string key) => SessionState.GetInt(Key + key, 0);
        private static void Set(string key, int value) => SessionState.SetInt(Key + key, value);
        private static string Get(string key) => SessionState.GetString(Key + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Key + key, value);
        private static void Check(bool okay, string reason) => RoutineDialogueAudit.Check(okay, reason);
    }
}
#endif
