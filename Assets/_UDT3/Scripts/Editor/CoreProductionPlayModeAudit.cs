#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Disposable graphical audit. Invoke with graphics, without -quit; the audit exits Unity.</summary>
    [InitializeOnLoad]
    public static class CoreProductionPlayModeAudit
    {
        private const string Prefix = "UDT3.CoreProductionPlayAudit.";
        private const string C01 = "EV_CORE_C01", C02 = "EV_CORE_C02";
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static int Stage => SessionState.GetInt(Prefix + "Stage", 0);
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageTime", 0);
        private static CoreEventRunner routeRunner;
        private static CorePresentationView routeView;
        private static GameObject routeObject;
        private static readonly string[] Activities = { "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_AGILITY_BASIC", "ACT_REST_HOME" };
        private static string CorePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "core_phase7_owner.json");
        private static bool SeedCalendar => Array.IndexOf(Environment.GetCommandLineArgs(), "-udtSeedCalendarAudit") >= 0;
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName,
            SeedCalendar ? "life_phase7_seed_owner.json" : "life_phase7_owner.json");
        private static Report CurrentReport { get { var json = Get("Report"); return json == "" ? new Report() : JsonUtility.FromJson<Report>(json); } }

        [Serializable] private sealed class Route
        {
            public string eventId, branch; public bool left; public int depth;
            public string resultId; public int displayedLines, silentScenes, drawCount;
        }
        [Serializable] private sealed class Capture
        {
            public string name, file; public int width, height, decodedWidth, decodedHeight, guiDrawCount;
            public bool coreLayoutChecked; public float presentationScale; public Rect presentationViewport;
        }
        [Serializable] private sealed class Report
        {
            public string status = "RUNNING", error = "", physicalInputStatus = "PENDING";
            public int saveVersion = RunState.CurrentSaveVersion, assertions, actualPlayEntries, sourceC01Lines, sourceC02Lines;
            public int checkpointRestarts, lifePlans, activities, silentSeedChecks, roleChecks, partialAdvanceRejects, heldRevealChecks, coreLayoutCaptures, outsidePointerCancelChecks;
            public int seedCalendarAssertions, resolvedC02Offset;
            public bool sameLifeContextReturned, latestCatalogResolved, noRepeatedOperations;
            public string ownerPlayApproval = "PENDING_OWNER_PLAY", c02CalendarScheduling = "NOT_IMPLEMENTED_IN_THIS_SCOPE";
            public List<Route> routes = new List<Route>(); public List<Capture> captures = new List<Capture>();
        }

        static CoreProductionPlayModeAudit() { if (Active) Attach(); }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !Active,
                "Graphical audit requires an idle isolated batch project.");
            Require(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "An actual graphics device is required.");
            string directory = Argument("-corePlayEvidenceDirectory");
            Require(directory != "" && Path.IsPathRooted(directory), "An absolute -corePlayEvidenceDirectory is required.");
            directory = Path.GetFullPath(directory);
            Require(!Directory.Exists(directory) || Directory.GetFileSystemEntries(directory).Length == 0, "Evidence directory must be fresh.");
            Directory.CreateDirectory(directory);
            Put("Directory", directory); Put("Error", ""); Put("Report", JsonUtility.ToJson(new Report()));
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("ProtectedDefault", Fingerprint(RunStateFileStore.GetDebugSavePath()));
            Put("ProtectedLife", Fingerprint(Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json")));
            for (int i = 0; i < 6; i++) Backup(FileAt(i), i);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 600f);
            Attach();
            try
            {
                for (int i = 0; i < 6; i++) if (File.Exists(FileAt(i))) File.Delete(FileAt(i));
                VerifySourceRoles();
                if (SeedCalendar)
                {
                    var report = CurrentReport;
                    report.seedCalendarAssertions = CoreSeedCalendarAudit.Verify();
                    report.c02CalendarScheduling = "RUNNING";
                    SaveReport(report);
                }
                ResizeGameView(1280, 720);
                SetStage(10); EditorApplication.delayCall += EnterCore;
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }
        private static void EnterCore() { if (Active) try { CoreProductionImport.StartCurrentCorePlayTest(); } catch (Exception ex) { Fail(ex.Message); } }
        private static void EnterLife() { if (Active) try { if (SeedCalendar) CoreProductionImport.StartSeedLifePlayTest(); else CoreProductionImport.StartCurrentLifePlayTest(); } catch (Exception ex) { Fail(ex.Message); } }
        private static void OnPlay(PlayModeStateChange change)
        {
            if (!Active || change != PlayModeStateChange.EnteredPlayMode) return;
            try
            {
                var report = CurrentReport; report.actualPlayEntries++; SaveReport(report);
                if (Stage == 10) SetStage(11);
                else if (Stage == 20) SetStage(21);
                else if (Stage == 30) SetStage(31);
                else if (Stage == 60) SetStage(61);
                else if (Stage == 70) SetStage(71);
                else throw new InvalidOperationException("Unexpected Play entry stage " + Stage);
            }
            catch (Exception ex) { Fail(ex.Message); }
        }

        private static void Tick()
        {
            if (!Active) return;
            try
            {
                if (Stage == 99) { if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed > 15) Finish(false); return; }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "Graphical audit timed out.");
                Check(Get("Error") == "", "Unexpected Unity error: " + Get("Error"));
                if (Stage == 19 || Stage == 29 || Stage == 59 || Stage == 69 || Stage == 79)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .4) return;
                    if (Stage == 19) { SetStage(20); EditorApplication.delayCall += EnterCore; }
                    else if (Stage == 29) { SetStage(30); EditorApplication.delayCall += EnterCore; }
                    else if (Stage == 59) { ResizeGameView(1280, 720); SetStage(60); EditorApplication.delayCall += EnterLife; }
                    else if (Stage == 69) { SetStage(70); EditorApplication.delayCall += EnterLife; }
                    else Finish(true);
                    return;
                }
                if (!EditorApplication.isPlaying || Elapsed < .15) return;
                if (Stage >= 61 && Stage <= 78) { DriveLife(); return; }
                if (Stage == 41) { DriveAllRoutes(); return; }
                var host = UnityEngine.Object.FindAnyObjectByType<CoreProductionPlayTest>();
                if (host == null) { Check(Elapsed < 15, "The actual current Core scene did not load."); return; }
                Check(!host.IsBlocked && host.SavePath == CorePath, "Actual Core rehearsal is blocked or uses the wrong slot.");
                if (Stage == 11)
                {
                    if (host.State == null) Check(host.TryStartFresh(true), "Could not start actual current Core at explicit stat28.");
                    Check(host.State.CurrentEventId.Value == C01, "Fresh catalog did not resolve C01: SaveVersion=" + host.State.SaveVersion +
                        ", Event=" + host.State.CurrentEventId.Value + ", Node=" + host.State.CurrentNodeId.Value +
                        ", Runner=" + (host.Runner != null) + ", View=" + (host.View != null) + ", SlotExists=" + File.Exists(CorePath) + ".");
                    if (host.View == null || host.View.DrawCount < 2) return;
                    if (!CaptureOnce("01-c01-opening-1280", host.View.DrawCount, host.View)) return;
                    CheckRevealAndInput(host.View); SetStage(12);
                }
                else if (Stage == 12)
                {
                    if (!CaptureActionWhenReady(host.View, "09-c01-responsibility-1280", CoreNodeTypeIds.ResponsibilityChoice) ||
                        !CaptureActionWhenReady(host.View, "10-c01-style-1280", CoreNodeTypeIds.StyleChoice)) return;
                    bool selectedStyle;
                    DrivePresentation(host.View, new Route { eventId = C01, branch = "A", left = true, depth = 2 }, out selectedStyle);
                    if (!selectedStyle) return;
                    CheckDisk(host.State, CorePath); Put("C01Checkpoint", JsonUtility.ToJson(host.State));
                    Put("C01Node", host.State.CurrentNodeId.Value); SetStage(19); EditorApplication.ExitPlaymode();
                }
                else if (Stage == 21)
                {
                    if (host.View == null || host.View.DrawCount < 2) return;
                    Check(JsonUtility.ToJson(host.State) == Get("C01Checkpoint") && host.State.CurrentNodeId.Value == Get("C01Node"),
                        "Actual scene restart changed the C01 checkpoint or reapplied operations.");
                    CountRestart(); ResizeGameView(1920, 1080); SetStage(22);
                }
                else if (Stage == 22)
                {
                    if (!CaptureOnce("02-c01-resumed-1920", host.View.DrawCount, host.View)) return;
                    if (!CaptureActionWhenReady(host.View, "11-c01-basic-gate-1920", "BASIC")) return;
                    bool style;
                    if (!DrivePresentation(host.View, new Route { eventId = C01, branch = "A", left = true, depth = 2 }, out style)) return;
                    ValidateCompleted(host.Runner, C01, 1);
                    Put("PreservedC01", CompletedEventSnapshot(host.State, C01));
                    Check(host.TryContinueCompletedEvent() && host.State.CurrentEventId.Value == C02 &&
                        host.State.CurrentNodeId.Value == "N_C02_OPEN_00" && !host.State.EventStates.IsCompleted(C02),
                        "Actual completed-event action did not hand off to clean C02.");
                    CheckDisk(host.State, CorePath); SetStage(23);
                }
                else if (Stage == 23)
                {
                    if (host.View == null || host.View.DrawCount < 2) return;
                    if (!CaptureOnce("03-c02-opening-1920", host.View.DrawCount, host.View)) return;
                    if (!CaptureActionWhenReady(host.View, "12-c02-responsibility-1920", CoreNodeTypeIds.ResponsibilityChoice) ||
                        !CaptureActionWhenReady(host.View, "13-c02-style-1920", CoreNodeTypeIds.StyleChoice)) return;
                    bool selectedStyle;
                    DrivePresentation(host.View, new Route { eventId = C02, branch = "A", left = true, depth = 2 }, out selectedStyle);
                    Check(CompletedEventSnapshot(host.State, C01) == Get("PreservedC01"), "C02 handoff changed C01 history.");
                    if (!selectedStyle) return;
                    CheckDisk(host.State, CorePath); Put("C02Checkpoint", JsonUtility.ToJson(host.State));
                    SetStage(29); EditorApplication.ExitPlaymode();
                }
                else if (Stage == 31)
                {
                    if (host.View == null || host.View.DrawCount < 2) return;
                    Check(JsonUtility.ToJson(host.State) == Get("C02Checkpoint") && host.State.CurrentEventId.Value == C02 &&
                        host.State.EventStates.IsCompleted(C01), "Actual restart did not resolve C02 and preserve completed C01.");
                    CountRestart(); SetStage(32);
                }
                else if (Stage == 32)
                {
                    if (!CaptureActionWhenReady(host.View, "14-c02-basic-gate-1920", "BASIC")) return;
                    bool style;
                    if (!DrivePresentation(host.View, new Route { eventId = C02, branch = "A", left = true, depth = 2 }, out style)) return;
                    ValidateCompleted(host.Runner, C02, 2);
                    Check(CompletedEventSnapshot(host.State, C01) == Get("PreservedC01"), "C02 completion changed C01 history.");
                    CheckDisk(host.State, CorePath);
                    if (!CaptureOnce("04-c02-completed-1920", host.View.DrawCount, host.View)) return;
                    Check(host.TryContinueCompletedEvent() && host.IsAllCompleted, "Actual rehearsal completion action failed.");
                    host.enabled = false;
                    var report = CurrentReport; report.latestCatalogResolved = report.noRepeatedOperations = true; SaveReport(report);
                    SessionState.SetInt(Prefix + "RouteIndex", 0); SetStage(41);
                }
            }
            catch (Exception exception) { Fail(exception.ToString()); }
        }

        private static void DriveAllRoutes()
        {
            var routes = ExpectedRoutes(); int index = SessionState.GetInt(Prefix + "RouteIndex", 0);
            if (index == routes.Count) { SetStage(59); EditorApplication.ExitPlaymode(); return; }
            Route route = routes[index];
            if (routeRunner == null)
            {
                var definition = Definition(route.eventId);
                var state = RunState.CreateDebugInitialState(route.eventId, definition.OpeningNodeId.Value);
                foreach (var stat in state.PlayerState.Stats)
                    Check(state.PlayerState.SetStatValueForDebug(stat.StatId.Value, route.depth == 2 ? 28 : route.depth == 1 ? 16 : 10), "Route stat context failed.");
                routeObject = new GameObject("Graphical Route " + index); routeObject.SetActive(false);
                routeObject.hideFlags = HideFlags.DontSave;
                routeRunner = routeObject.AddComponent<CoreEventRunner>(); routeView = routeObject.AddComponent<CorePresentationView>();
                Check(routeRunner.TryInitializeMemorySession(definition, state, out string reason), "Graphical route initialization: " + reason);
                routeView.BindRunner(routeRunner, Typography()); routeObject.SetActive(true);
                Put("RoutePlayer", JsonUtility.ToJson(state.PlayerState)); Put("RouteCurrent", JsonUtility.ToJson(route));
                Put("RouteSeen", ""); Put("RouteLastLine", ""); return;
            }
            if (routeView.DrawCount == 0) return;
            route = JsonUtility.FromJson<Route>(Get("RouteCurrent"));
            if (route.eventId == C02 && route.branch == "C" &&
                !CaptureActionWhenReady(routeView, "15-c02-trader-style-1920", CoreNodeTypeIds.StyleChoice)) return;
            bool style;
            if (!DrivePresentation(routeView, route, out style)) { Put("RouteCurrent", JsonUtility.ToJson(route)); return; }
            Check(JsonUtility.ToJson(routeRunner.RunState.PlayerState) == Get("RoutePlayer"), "Core presentation changed resources/stats.");
            ValidateCompleted(routeRunner, route.eventId, 1);
            route.resultId = routeRunner.RunState.MemoryState.FindEventMemoryRecord(route.eventId).ResultStateId.Value;
            route.drawCount = routeView.DrawCount;
            var report = CurrentReport; report.routes.Add(route); SaveReport(report);
            Debug.Log("[UDT3] CORE PRESENTATION ROUTE PASS | Event:" + route.eventId + " | Branch:" + route.branch +
                " | Left:" + route.left + " | Depth:" + route.depth + " | Lines:" + route.displayedLines + " | Draws:" + route.drawCount);
            routeObject.SetActive(false); UnityEngine.Object.Destroy(routeObject);
            routeObject = null; routeRunner = null; routeView = null;
            SessionState.SetInt(Prefix + "RouteIndex", index + 1);
        }

        private static bool DrivePresentation(CorePresentationView view, Route route, out bool selectedStyle)
        {
            selectedStyle = false;
            Check(view != null && view.Runner != null && view.Runner.RunState != null, "Visible presentation runner is missing.");
            if (view.IsEntryTransitionActive) return false;
            view.StepTextReveal(0, false);
            var runner = view.Runner; var state = runner.RunState; var node = runner.CoreEvent.FindNode(state.CurrentNodeId.Value);
            Check(node != null && runner.CoreEvent.ContentSchemaVersion == 2, "Presentation is not using current content.");
            if (node.NodeType.Value == CoreNodeTypeIds.Complete) return true;
            if (view.CurrentLineCount > 0)
            {
                Check(DialoguePresentationResolver.TryResolve(runner.CoreEvent, state, node, out _, out var variant), "Displayed source variant failed to resolve.");
                var line = variant.Lines[view.CurrentLineIndex];
                Check(view.CurrentText == DialogueTextTokenResolver.Resolve(line.Text, state) && view.CurrentDisplayRole == line.DisplayRole,
                    "Presentation text/role differs from the actual approved source line.");
                bool portrait = !view.IsChoicePopupOpen && line.DisplayRole == "NPC_DIALOGUE" && line.SpeakerId.Value != "PLAYER";
                Check(view.IsPortraitVisible == portrait, "Portrait visibility does not match the speaker's own NPC turn.");
                var report = CurrentReport; report.roleChecks++; SaveReport(report);
                string lineKey = route.eventId + ":" + node.NodeId.Value + ":" + view.CurrentLineIndex;
                if (Get("RouteLastLine") != lineKey) { route.displayedLines++; Put("RouteLastLine", lineKey); }
                if (!view.IsTextComplete)
                {
                    string before = state.CurrentNodeId.Value + ":" + view.CurrentLineIndex;
                    Check(!view.TryAdvancePresentation() && before == state.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                        "An incomplete displayed line advanced.");
                }
                view.StepTextReveal(100, false);
                if (view.CurrentGroupEndIndex + 1 < view.CurrentLineCount)
                { Check(view.TryAdvancePresentation(), "A completed non-final source line failed to advance."); return false; }
            }
            string type = node.NodeType.Value;
            bool choice = type == CoreNodeTypeIds.ResponsibilityChoice || type == CoreNodeTypeIds.StyleChoice || CoreNodeTypeIds.RequiresStatResolution(type);
            if (choice && !EnsureChoicePopupReady(view)) return false;
            if (type == CoreNodeTypeIds.ResponsibilityChoice)
                Check(view.TrySelectResponsibility(route.branch), "Visible responsibility confirmation failed.");
            else if (type == CoreNodeTypeIds.StyleChoice)
            { Check(view.TrySelectStyle(route.left), "Visible method confirmation failed."); selectedStyle = true; }
            else if (CoreNodeTypeIds.RequiresStatResolution(type))
            {
                Check(node.ConditionRoutes.Count == 1, "Visible stat node lacks its exact route.");
                var gate = runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value);
                Check(gate != null && state.PlayerState.TryGetStatValue(gate.StatId.Value, out _), "Visible stat gate failed to resolve.");
                bool take = gate.Stage.Value == "DEEP" ? route.depth == 2 : route.depth >= 1;
                Check(view.TryResolveStatGate(take), "Visible stat gate take/continue action failed.");
            }
            else if (type == CoreNodeTypeIds.Scene && view.CurrentLineCount == 0)
            {
                // Empty scenes are advanced only by actual MonoBehaviour.Update, including the .8s silent cue.
                if (node.SceneCueIds.Count > 0)
                {
                    Check(view.CurrentText == "" && !view.IsPortraitVisible, "A silent cue invented narration or a portrait.");
                    string key = "Silent." + runner.GetEntityId() + ":" + route.eventId + ":" + node.NodeId.Value;
                    string memory = JsonUtility.ToJson(state.MemoryState);
                    if (Get(key) == "") { Put(key, memory); route.silentScenes++; }
                    else Check(Get(key) == memory, "A visual seed created a memory/flag/discovery effect.");
                    var report = CurrentReport; report.silentSeedChecks++; SaveReport(report);
                }
                return false;
            }
            else Check(view.TryAdvancePresentation(), "A completed visible ordinary node failed to advance: " + node.NodeId.Value);
            return false;
        }

        private static void CheckRevealAndInput(CorePresentationView view)
        {
            ResetTextReveal(view);
            Check(view.CurrentText.Length >= 12 && !view.IsTextComplete, "Opening typewriter fixture is too short or already complete.");
            string before = view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex;
            Check(!view.TryAdvancePresentation(), "A fresh partial line can be skipped.");
            view.StepTextReveal(.1f, false); float normal = Shown(view);
            view.StepTextReveal(.3f, true); float accelerated = Shown(view);
            Check(Mathf.Abs(accelerated-normal*4)<.02f,"Holding changed the ordinary reveal speed.");
            view.StepTextReveal(100, true);
            Check(view.IsTextComplete && before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                "Finishing while held advanced the text automatically.");
            var report = CurrentReport; report.partialAdvanceRejects++; report.heldRevealChecks++; SaveReport(report);
            var existingMouse = Mouse.current; Mouse auditMouse = null;
            try
            {
                if (!Application.isFocused)
                { report = CurrentReport; report.physicalInputStatus = "PUBLIC_REVEAL_AND_ADVANCE_GUARDS_PASSED; FOCUS_REQUIRED_FOR_POINTER_PROBE"; SaveReport(report); return; }
                ResetTextReveal(view);
                auditMouse = InputSystem.AddDevice<Mouse>("CoreProductionAuditMouse");
                Pointer(view, auditMouse, true);
                view.StepTextReveal(100, true); Pointer(view, auditMouse, false);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "The release that completed a partial line also skipped it.");
                string canceledState = JsonUtility.ToJson(view.Runner.RunState);
                Vector2 outside = new Vector2(-24, Screen.height * .5f);
                Pointer(view, auditMouse, true); Pointer(view, auditMouse, true, outside);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "Moving a physically held pointer outside was mistaken for a release.");
                Pointer(view, auditMouse, false, outside);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "Releasing a canceled pointer outside advanced the presentation.");
                Pointer(view, auditMouse, true); Pointer(view, auditMouse, true, outside);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "The second outside drag advanced before its physical release.");
                Pointer(view, auditMouse, true);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "Reentering while physically held advanced the canceled gesture.");
                Pointer(view, auditMouse, false);
                Check(before == view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex &&
                    JsonUtility.ToJson(view.Runner.RunState) == canceledState,
                    "Reentering without a fresh press rearmed the canceled gesture or changed saved state.");
                report = CurrentReport; report.outsidePointerCancelChecks += 2; SaveReport(report);
                Pointer(view, auditMouse, true); Pointer(view, auditMouse, false);
                Check(before != view.Runner.RunState.CurrentNodeId.Value + ":" + view.CurrentLineIndex,
                    "A fresh press/release after complete text did not advance.");
                report = CurrentReport; report.physicalInputStatus = "SYNTHETIC_INPUTSYSTEM_MOUSE_ACTUAL_UPDATE_RELEASE_AND_OUTSIDE_CANCEL_GUARDS_PASSED"; SaveReport(report);
            }
            finally
            {
                if (auditMouse != null && auditMouse.added) InputSystem.RemoveDevice(auditMouse);
                if (existingMouse != null && existingMouse.added) existingMouse.MakeCurrent();
            }
        }
        private static void ResetTextReveal(CorePresentationView view)
        {
            typeof(CorePresentationView).GetField("textIdentity", InstanceFlags).SetValue(view, "");
            view.StepTextReveal(0, false);
        }
        private static void Pointer(CorePresentationView view, Mouse mouse, bool down, Vector2? position = null)
        {
            var mouseState = new MouseState { position = position ?? new Vector2(Screen.width * .5f, Screen.height * .5f) };
            mouseState = mouseState.WithButton(MouseButton.Left, down);
            InputSystem.QueueStateEvent(mouse, mouseState); InputSystem.Update(); mouse.MakeCurrent();
            typeof(CorePresentationView).GetMethod("Update", InstanceFlags).Invoke(view, null);
        }
        private static float Shown(CorePresentationView view) => (float)typeof(CorePresentationView).GetField("shownElements", InstanceFlags).GetValue(view);

        private static void DriveLife()
        {
            var ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
            if (ui == null || ui.Progression == null || ui.LifeRunState == null || ui.CoreHost == null)
            { Check(Elapsed < 15, "Latest actual life scene did not initialize."); return; }
            Check(ui.PersistenceEnabled && ui.UsesLifeResources && !ui.IsSaveBlocked && ui.LifeSavePath == LifePath && ui.CoreHost.IsScheduleEnabled,
                "Latest life scene is not using its isolated persistent resource/schedule context.");
            Check(!JsonUtility.ToJson(ui.LifeRunState).Contains("FLAG_PROLOGUE_COMPLETE"), "Unsaved schedule prerequisite was persisted.");
            if (Stage == 61)
            {
                if (ui.DrawCount < 2 || !CaptureOnce("05-life-calendar-1280", ui.DrawCount)) return;
                SetStage(62);
            }
            if (Stage == 62)
            {
                int half = ui.HalfMonthOffset;
                Check(half <= 5 && !ui.CoreHost.IsCoreActive && !ui.LifeRunState.EventStates.IsCompleted(C01), "Scheduled C01 entered early.");
                if (ui.Settlement == null)
                {
                    Check(ui.OpenSchedule(), "Could not open the actual latest schedule.");
                    for (int slot = 0; slot < 4; slot++)
                    {
                        Check(ui.OpenSlotPicker(slot) && ui.ChooseActivityKind(slot == 3 ? "REST_HOME" : "TRAIN_SELF"),
                            "Actual activity-kind picker failed at activity " + slot);
                        if (slot == 3)
                            Check(ui.CurrentScreen == PlanScreen.Calendar && !ui.IsActivityPopupOpen && ui.Plan.GetSlot(slot) == Activities[slot],
                                "The single home-rest activity did not return directly to the calendar.");
                        else Check(ui.PickActivityAndReturn(Activities[slot]), "Actual training picker failed at activity " + slot);
                    }
                    Check(ui.ExecuteSelectedPlan() && ui.Settlement.NextSlotIndex == 1, "Actual plan did not settle activity1 once.");
                    CountActivity(); CheckDisk(ui.LifeRunState, LifePath); return;
                }
                if (!ui.Settlement.IsComplete)
                {
                    Check(!ui.CoreHost.TryEnterCore(ui.Plan) && !ui.StartNextPlan(), "Incomplete plan bypassed remaining activities.");
                    if (!ui.CanAdvanceActivity) return;
                    int next = ui.Settlement.NextSlotIndex;
                    Check(ui.AdvanceActivity() && ui.Settlement.NextSlotIndex == next + 1, "Sequential activity settlement failed.");
                    CountActivity(); CheckDisk(ui.LifeRunState, LifePath); return;
                }
                if (!ui.IsResultReviewComplete) { Check(!ui.ContinueAfterResults(), "Result review was skipped."); return; }
                if (half < 5)
                {
                    Check(!ui.CoreHost.CanEnterCore && ui.ContinueAfterResults() && ui.HalfMonthOffset == half + 1 && ui.Player.EnergyBudgetCurrent == 100,
                        "Early plan either entered Core or failed to advance/replenish energy.");
                    var report = CurrentReport; report.lifePlans++; SaveReport(report); return;
                }
                var schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(SeedCalendar ? CoreProductionImport.SeedLifeSchedulePath : CoreProductionImport.CurrentLifeSchedulePath);
                Check(schedule != null && schedule.Entries.Count == (SeedCalendar ? 2 : 1) && schedule.Entries[0].Year == 1 && schedule.Entries[0].Month == 5 &&
                    schedule.Entries[0].Half == 2 && ui.CoreHost.PendingSchedule.Status == LifeCoreScheduleStatus.Due && !ui.StartNextPlan(),
                    "C01 reservation is not exactly first-year May second-half at offset5.");
                Put("LifePlayerBeforeCore", JsonUtility.ToJson(ui.Player)); Put("LifePlanBeforeCore", JsonUtility.ToJson(ui.Progression.CaptureState()));
                Check(ui.ContinueAfterResults() && ui.CoreHost.IsCoreActive && ui.LifeRunState.LifeCoreVisitActive && ui.HalfMonthOffset == 5,
                    "Scheduled Next did not enter current C01 with the same life context.");
                var countReport = CurrentReport; countReport.lifePlans++; SaveReport(countReport); SetStage(63);
            }
            else if (Stage == 63)
            {
                var view = ui.CoreHost.ProductionCoreUi;
                if (view == null || view.DrawCount < 2) { Check(Elapsed < 15, "Latest scheduled Core view never rendered."); return; }
                if (!CaptureOnce("06-life-scheduled-core-1280", view.DrawCount, view)) return;
                bool style;
                if (!DrivePresentation(view, new Route { eventId = C01, branch = "A", left = true, depth = 0 }, out style)) return;
                ValidateCompleted(ui.CoreHost.CoreRunner, C01, 1);
                Check(ui.CoreHost.TryReturnToLife() && !ui.CoreHost.TryReturnToLife() && ui.HalfMonthOffset == 5 &&
                    JsonUtility.ToJson(ui.Player) == Get("LifePlayerBeforeCore") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("LifePlanBeforeCore"),
                    "Scheduled C01 did not return exactly once to its same date/plan/resources.");
                Check(!ui.LifeRunState.EventStates.IsCompleted(C02), "Life test claimed an unimplemented C02 calendar completion.");
                var report = CurrentReport; report.sameLifeContextReturned = true; SaveReport(report);
                ResizeGameView(1920, 1080); SetStage(64);
            }
            else if (Stage == 64)
            {
                if (!CaptureOnce("07-life-return-1920", ui.DrawCount)) return;
                if (!ui.IsResultReviewComplete) return;
                Check(ui.ContinueAfterResults() && ui.HalfMonthOffset == 6 && ui.Settlement == null && ui.Player.EnergyBudgetCurrent == 100,
                    "Post-Core Next did not advance once to offset6.");
                CheckDisk(ui.LifeRunState, LifePath); SetStage(65);
            }
            else if (Stage == 65)
            {
                if (!CaptureOnce("08-life-next-calendar-1920", ui.DrawCount)) return;
                Check(ui.HalfMonthOffset == 6 && ui.LifeRunState.EventStates.IsCompleted(C01) && !ui.LifeRunState.EventStates.IsCompleted(C02),
                    "Latest life calendar lost C01 or invented C02 scheduling.");
                if (SeedCalendar)
                {
                    var report = CurrentReport;
                    report.resolvedC02Offset = ui.LifeRunState.CalendarPlacements.Find(C02).HalfMonthOffset;
                    Check(report.resolvedC02Offset >= 6 && report.resolvedC02Offset <= 11, "Actual C02 placement is outside summer.");
                    Put("SavedPlacements", JsonUtility.ToJson(ui.LifeRunState.CalendarPlacements));
                    SaveReport(report); SetStage(66);
                }
                else { SetStage(79); EditorApplication.ExitPlaymode(); }
            }
            else if (Stage >= 66) DriveSeedLife(ui);
        }

        private static void DriveSeedLife(HalfMonthPlanPlayTest ui)
        {
            Check(JsonUtility.ToJson(ui.LifeRunState.CalendarPlacements) == Get("SavedPlacements"), "Immutable calendar placements changed.");
            int offset = CurrentReport.resolvedC02Offset;
            if (Stage == 66)
            {
                Check(ui.HalfMonthOffset <= offset && ui.LifeRunState.EventStates.IsCompleted(C01) && !ui.CoreHost.IsCoreActive,
                    "C02 life prerequisites/date were lost.");
                if (ui.Settlement == null)
                {
                    Check(ui.OpenSchedule(), "Could not open next summer plan.");
                    for (int slot = 0; slot < 4; slot++)
                    {
                        Check(ui.OpenSlotPicker(slot) && ui.ChooseActivityKind(slot == 3 ? "REST_HOME" : "TRAIN_SELF"), "Summer picker failed.");
                        if (slot != 3) Check(ui.PickActivityAndReturn(Activities[slot]), "Summer training selection failed.");
                    }
                    Check(ui.ExecuteSelectedPlan(), "Summer plan execution failed."); CountActivity(); return;
                }
                if (!ui.Settlement.IsComplete)
                {
                    Check(!ui.CoreHost.TryEnterCore(ui.Plan) && !ui.StartNextPlan(), "C02 bypassed remaining activity.");
                    if (!ui.CanAdvanceActivity) return;
                    Check(ui.AdvanceActivity(), "Summer sequential activity failed."); CountActivity(); return;
                }
                if (!ui.IsResultReviewComplete) return;
                var report = CurrentReport; report.lifePlans++; SaveReport(report);
                if (ui.HalfMonthOffset < offset)
                {
                    Check(ui.ContinueAfterResults() && !ui.CoreHost.IsCoreActive, "C02 entered before its saved date."); return;
                }
                Put("C02LifePlayer", JsonUtility.ToJson(ui.Player)); Put("C02LifePlan", JsonUtility.ToJson(ui.Progression.CaptureState()));
                Check(!ui.StartNextPlan() && ui.ContinueAfterResults() && ui.CoreHost.IsCoreActive && ui.LifeRunState.CurrentEventId.Value == C02,
                    "Scheduled C02 did not enter through the actual life UI.");
                SetStage(67);
            }
            else if (Stage == 67)
            {
                var view = ui.CoreHost.ProductionCoreUi;
                if (view == null || view.DrawCount < 2) return;
                if (!CaptureOnce("16-seed-life-c02-1920", view.DrawCount, view)) return;
                bool style;
                DrivePresentation(view, new Route { eventId = C02, branch = "A", left = true, depth = 0 }, out style);
                if (!style) return;
                CheckDisk(ui.LifeRunState, LifePath); Put("SeedC02Checkpoint", JsonUtility.ToJson(ui.LifeRunState));
                SetStage(69); EditorApplication.ExitPlaymode();
            }
            else if (Stage == 71)
            {
                var view = ui.CoreHost.ProductionCoreUi;
                if (view == null || view.DrawCount < 2) { Check(Elapsed < 15, "Actual saved C02 life visit failed to restore."); return; }
                Check(JsonUtility.ToJson(ui.LifeRunState) == Get("SeedC02Checkpoint"), "C02 resume reapplied operations or changed placements.");
                if (!CaptureOnce("17-seed-life-c02-resume-1920", view.DrawCount, view)) return;
                var report = CurrentReport; report.checkpointRestarts++; SaveReport(report); SetStage(72);
            }
            else if (Stage == 72)
            {
                bool style;
                if (!DrivePresentation(ui.CoreHost.ProductionCoreUi, new Route { eventId = C02, branch = "A", left = true, depth = 0 }, out style)) return;
                ValidateCompleted(ui.CoreHost.CoreRunner, C02, 2);
                Check(ui.CoreHost.TryReturnToLife() && !ui.CoreHost.TryReturnToLife() && ui.HalfMonthOffset == offset &&
                    JsonUtility.ToJson(ui.Player) == Get("C02LifePlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("C02LifePlan"),
                    "C02 failed same-date/plan/player exactly-once life return.");
                Check(ui.LifeRunState.EventStates.IsCompleted(C01) && ui.LifeRunState.EventStates.IsCompleted(C02), "C01/C02 completion was lost.");
                CheckDisk(ui.LifeRunState, LifePath); SetStage(73);
            }
            else if (Stage == 73)
            {
                if (!CaptureOnce("18-seed-life-c02-return-1920", ui.DrawCount) || !ui.IsResultReviewComplete) return;
                Check(ui.ContinueAfterResults() && ui.HalfMonthOffset == offset + 1 && ui.CoreHost.PendingSchedule.Status == LifeCoreScheduleStatus.None,
                    "C02 was repeated or next life plan failed.");
                var report = CurrentReport; report.c02CalendarScheduling = "PASS_SEEDED_SAVED_RESUMED_RETURNED"; SaveReport(report);
                SetStage(79); EditorApplication.ExitPlaymode();
            }
        }

        private static void VerifySourceRoles()
        {
            var report = CurrentReport;
            foreach (string eventId in new[] { C01, C02 })
            {
                var definition = Definition(eventId); int count = 0;
                foreach (var block in definition.DialoguePresentationBlocks)
                    foreach (var variant in block.Variants)
                        foreach (var line in variant.Lines)
                        {
                            Check(line != null && !string.IsNullOrWhiteSpace(line.Text) &&
                                (line.DisplayRole == "NPC_DIALOGUE" || line.DisplayRole == "PLAYER_DIALOGUE" || line.DisplayRole == "NARRATION" || line.DisplayRole == "WORLD_TEXT"),
                                "Actual promoted content contains an absent/unsupported source display role."); count++;
                        }
                Check(count == (eventId == C01 ? 179 : 208), "Actual promoted source line count changed.");
                if (eventId == C01) report.sourceC01Lines = count; else report.sourceC02Lines = count;
            }
            SaveReport(report);
        }
        private static List<Route> ExpectedRoutes()
        {
            var result = new List<Route>();
            foreach (string eventId in new[] { C01, C02 })
                foreach (string branch in new[] { "A", "B", "C", "D" })
                {
                    int depths = branch == "A" ? 3 : eventId == C01 && branch == "B" ? 2 : 1;
                    for (int depth = 0; depth < depths; depth++)
                        foreach (bool left in new[] { true, false }) result.Add(new Route { eventId = eventId, branch = branch, left = left, depth = depth });
                }
            return result;
        }
        private static CoreEventDefinition Definition(string eventId)
        {
            var value = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(eventId == C01 ? CoreProductionImport.C01Path : CoreProductionImport.C02Path);
            Require(value != null && value.EventId.Value == eventId && value.ContentSchemaVersion == 2 && value.ContentVersion == 2, "Current imported definition is missing.");
            return value;
        }
        private static GameTypography Typography() => AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        private static void ValidateCompleted(CoreEventRunner runner, string eventId, int total)
        {
            var state = runner.RunState;
            Check(state.EventStates.IsCompleted(eventId) && state.MemoryState.FindEventMemoryRecord(eventId) != null &&
                state.EventStates.CompletedEventIds.Count == total && state.MemoryState.EventMemoryRecords.Count == total &&
                state.JobEvidenceState.PrimarySelections.Count == total && state.StyleState.Observations.Count == total &&
                state.JobEvidenceState.PrimarySelections.Count(item => item.EventId.Value == eventId) == 1 &&
                state.StyleState.Observations.Count(item => item.EventId.Value == eventId) == 1,
                "Visible route did not complete with exactly one Job, Style, Memory and completion.");
            Check(state.JobEvidenceState.HistoricalSelections.Count == 0 && state.StyleState.HistoricalObservations.Count == 0,
                "Fresh visible route created historical evidence.");
        }
        private static void CheckDisk(RunState state, string path)
        {
            Check(RunStateFileStore.TryLoad(path, out var loaded, out _) && loaded.SaveVersion == RunState.CurrentSaveVersion &&
                JsonUtility.ToJson(loaded) == JsonUtility.ToJson(state), "Actual saved checkpoint differs from the live unified state.");
        }
        private static string CompletedEventSnapshot(RunState state, string eventId) =>
            JsonUtility.ToJson(state.MemoryState.FindEventMemoryRecord(eventId)) + "|" +
            string.Join("|", state.JobEvidenceState.PrimarySelections.Where(item => item.EventId.Value == eventId).Select(item => JsonUtility.ToJson(item))) + "|" +
            string.Join("|", state.StyleState.Observations.Where(item => item.EventId.Value == eventId).Select(item => JsonUtility.ToJson(item)));
        private static void CountRestart() { var r = CurrentReport; r.checkpointRestarts++; SaveReport(r); }
        private static void CountActivity() { var r = CurrentReport; r.activities++; SaveReport(r); }

        private static bool CaptureOnce(string name, int drawCount, CorePresentationView coreView = null)
        {
            if (SessionState.GetBool(Prefix + "Captured." + name, false)) return true;
            string path = Path.Combine(Get("Directory"), name + ".png"), key = "Capture." + name;
            if (coreView != null && coreView.IsEntryTransitionActive) return false;
            if (Get(key) == "")
            {
                if (coreView != null)
                {
                    Put(key, "WAIT_REPAINT");
                    SessionState.SetInt(Prefix + "CaptureDraw." + name, coreView.DrawCount);
                    SessionState.SetFloat(Prefix + "CaptureTime", (float)EditorApplication.timeSinceStartup);
                    return false;
                }
            }
            if (Get(key) == "WAIT_REPAINT")
            {
                Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureTime", 0) < 20, "Fresh layout repaint timed out.");
                if (coreView.DrawCount <= SessionState.GetInt(Prefix + "CaptureDraw." + name, 0)) return false;
                CheckPresentedLayout(coreView);
            }
            if (Get(key) == "" || Get(key) == "WAIT_REPAINT")
            {
                Check(Screen.width == SessionState.GetInt(Prefix + "Width", 0) && Screen.height == SessionState.GetInt(Prefix + "Height", 0),
                    "GameView render resolution did not match the requested landscape profile.");
                Check(drawCount > 0 && Screen.width >= 1280 && Screen.height >= 720, "Actual OnGUI never rendered.");
                Put(key, "REQUESTED"); SessionState.SetFloat(Prefix + "CaptureTime", (float)EditorApplication.timeSinceStartup);
                ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureTime", 0) < 20, "Rendered screenshot timed out.");
            if (!File.Exists(path) || new FileInfo(path).Length <= 100) return false;
            var texture = new Texture2D(2, 2);
            try
            {
                if (!ImageConversion.LoadImage(texture, File.ReadAllBytes(path))) return false;
                Check(texture.width == Screen.width && texture.height == Screen.height, "Captured PNG does not match actual render resolution.");
                var colors = texture.GetPixels32();
                Check(colors.Any(item => item.r != colors[0].r || item.g != colors[0].g || item.b != colors[0].b), "Rendered screenshot is a blank uniform image.");
                if (coreView != null) CheckPresentedLayout(coreView);
                var report = CurrentReport;
                report.captures.Add(new Capture { name = name, file = path, width = Screen.width, height = Screen.height,
                    decodedWidth = texture.width, decodedHeight = texture.height, guiDrawCount = drawCount,
                    coreLayoutChecked = coreView != null, presentationScale = coreView == null ? 0 : coreView.PresentedScale,
                    presentationViewport = coreView == null ? default : coreView.PresentedViewport });
                if (coreView != null) report.coreLayoutCaptures++;
                SaveReport(report);
            }
            finally { UnityEngine.Object.DestroyImmediate(texture); }
            SessionState.SetBool(Prefix + "Captured." + name, true); return true;
        }
        private static void CheckPresentedLayout(CorePresentationView view)
        {
            Check(!view.IsEntryTransitionActive && view.LayoutElementCount > 0, "Core capture did not render a complete visible layout.");
            Check(view.IsPresentedLayoutInsideSafeArea, "An actual Core label, portrait or button exceeds the display safe area.");
            Check(view.ArePresentedTextsFitting, "An actual Core full-content label or choice caption is clipped. " + view.PresentedLayoutFailure);
            if (view.IsChoicePopupOpen)
            {
                Check(view.IsChoicePopupReady && view.ChoicePopupRect.width > 0 && view.AreChoicePopupTextsFitting,
                    "The separate Core popup did not render its complete ready option layout.");
                Check(view.PresentedRetainedPanelRect.width <= 0 || !view.ChoicePopupRect.Overlaps(view.PresentedRetainedPanelRect),
                    "The separate Core popup overlaps its retained approved dialogue or narration.");
            }
            Rect viewport = view.PresentedViewport;
            Check(view.PresentedScale > 0 && view.PresentedScale <= 1.0001f && viewport.width > 0 && viewport.height > 0 &&
                viewport.xMin >= -.1f && viewport.yMin >= -.1f && viewport.xMax <= Screen.width + .1f && viewport.yMax <= Screen.height + .1f,
                "The rendered Core landscape viewport is invalid or exceeds the screen.");
        }
        private static bool CaptureActionWhenReady(CorePresentationView view, string name, string nodeTypeOrGateStage)
        {
            if (SessionState.GetBool(Prefix + "Captured." + name, false)) return true;
            Check(view != null && view.Runner != null && view.Runner.RunState != null, "Action capture lacks its current view.");
            if (view.IsEntryTransitionActive) return false;
            view.StepTextReveal(0, false);
            var runner = view.Runner;
            var node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
            Check(node != null, "Action capture could not resolve its current node.");
            bool matches = node.NodeType.Value == nodeTypeOrGateStage;
            if (nodeTypeOrGateStage == "BASIC" && CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
            {
                var gate = node.ConditionRoutes.Count == 1 ? runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value) : null;
                matches = gate != null && gate.Stage.Value == nodeTypeOrGateStage;
            }
            if (!matches || view.CurrentLineCount > 0 && view.CurrentGroupEndIndex + 1 < view.CurrentLineCount) return true;
            view.StepTextReveal(100, false);
            if (!EnsureChoicePopupReady(view)) return false;
            Check(view.IsChoicePopupOpen && view.IsChoicePopupReady, "The separate Core popup did not finish its input delay.");
            return CaptureOnce(name, view.DrawCount, view);
        }
        private static bool EnsureChoicePopupReady(CorePresentationView view)
        {
            if (!view.IsSceneInteractionReady || !view.IsTextComplete) return false;
            if (!view.IsChoicePopupOpen)
            {
                string before = JsonUtility.ToJson(view.Runner.RunState);
                Check(view.TryAdvancePresentation() && view.IsChoicePopupOpen,
                    "The completed final choice line did not open its separate popup through the presentation API.");
                Check(JsonUtility.ToJson(view.Runner.RunState) == before,
                    "Opening a separate choice popup changed the authoritative saved state.");
                Check(!view.IsChoicePopupReady, "A newly opened popup accepted input before its reveal completed.");
                return false;
            }
            return view.IsChoicePopupReady;
        }
        private static void ResizeGameView(int width, int height)
        {
            var assembly = typeof(EditorWindow).Assembly;
            Type gameView = assembly.GetType("UnityEditor.GameView"), sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            Type groupType = assembly.GetType("UnityEditor.GameViewSizeGroupType"), sizeType = assembly.GetType("UnityEditor.GameViewSize"), kindType = assembly.GetType("UnityEditor.GameViewSizeType");
            Require(gameView != null && sizesType != null && groupType != null && sizeType != null && kindType != null, "Fixed GameView size reflection API is unavailable.");
            var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            var group = sizesType.GetMethod("GetGroup", InstanceFlags).Invoke(sizes, new[] { Enum.Parse(groupType, "Standalone") });
            var add = group.GetType().GetMethod("AddCustomSize", InstanceFlags);
            var constructor = sizeType.GetConstructor(InstanceFlags, null, new[] { kindType, typeof(int), typeof(int), typeof(string) }, null);
            Require(add != null && constructor != null, "Fixed GameView custom-size API is unavailable.");
            var size = constructor.Invoke(new[] { Enum.Parse(kindType, "FixedResolution"), (object)width, height, "UDT3 isolated " + width + "x" + height });
            add.Invoke(group, new[] { size });
            int total = (int)group.GetType().GetMethod("GetTotalCount", InstanceFlags).Invoke(group, null);
            EditorWindow window = EditorWindow.GetWindow(gameView, true); window.position = new Rect(90, 70, 1100, 700);
            var indexProperty = gameView.GetProperty("selectedSizeIndex", InstanceFlags);
            Require(indexProperty != null, "Fixed GameView selection API is unavailable."); indexProperty.SetValue(window, total - 1);
            window.Show(); window.Focus(); window.Repaint();
            SessionState.SetInt(Prefix + "Width", width); SessionState.SetInt(Prefix + "Height", height);
        }

        private static string FileAt(int index) => (index < 3 ? CorePath : LifePath) + new[] { "", ".bak", ".tmp" }[index % 3];
        private static void Backup(string file, int index)
        {
            SessionState.SetBool(Prefix + "Existed." + index, File.Exists(file));
            if (File.Exists(file)) File.Copy(file, Path.Combine(Get("Directory"), "isolated-before-" + index + ".bin"), false);
        }
        private static void RestoreFiles()
        {
            for (int i = 0; i < 6; i++)
            {
                string file = FileAt(i);
                if (SessionState.GetBool(Prefix + "Existed." + i, false))
                { Directory.CreateDirectory(Path.GetDirectoryName(file)); File.Copy(Path.Combine(Get("Directory"), "isolated-before-" + i + ".bin"), file, true); }
                else if (File.Exists(file)) File.Delete(file);
            }
        }
        private static string Fingerprint(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (var hash = SHA256.Create()) return Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path))); }
        private static void CaptureLog(string message, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", message + " | " + stack); }
        private static void Fail(string reason)
        { Put("Error", reason); SetStage(99); if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.ExitPlaymode(); else Finish(false); }
        private static void Finish(bool success)
        {
            if (!Active) return;
            string error = Get("Error"); var report = CurrentReport;
            EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlay; Application.logMessageReceived -= CaptureLog;
            try
            {
                RestoreFiles();
                string original = Get("OriginalStartScene"); EditorSceneManager.playModeStartScene = original == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(original);
                Require(Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("ProtectedDefault") &&
                    Fingerprint(Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json")) == Get("ProtectedLife"),
                    "Graphical audit changed a protected isolated default/legacy-life slot.");
                if (success) Require(report.routes.Count == 26 && report.actualPlayEntries == (SeedCalendar ? 5 : 4) && report.checkpointRestarts == (SeedCalendar ? 3 : 2) &&
                    report.activities == (SeedCalendar ? (report.resolvedC02Offset + 1) * 4 : 24) && report.lifePlans == (SeedCalendar ? report.resolvedC02Offset + 1 : 6) && report.sameLifeContextReturned && report.latestCatalogResolved &&
                    report.noRepeatedOperations && report.captures.Count == (SeedCalendar ? 18 : 15) && report.coreLayoutCaptures == (SeedCalendar ? 14 : 12) &&
                    (!SeedCalendar || report.seedCalendarAssertions > 10000 && report.c02CalendarScheduling == "PASS_SEEDED_SAVED_RESUMED_RETURNED") &&
                    report.roleChecks > 500 && report.silentSeedChecks > 0,
                    "Graphical audit scope did not finish completely.");
            }
            catch (Exception ex) { success = false; error += " | Cleanup/scope: " + ex.Message; }
            report.status = success ? "PASS_PLAYTEST_READY_OWNER_APPROVAL_PENDING" : "FAIL"; report.error = error;
            Put("Report", JsonUtility.ToJson(report));
            File.WriteAllText(Path.Combine(Get("Directory"), "core-production-play-report.json"), JsonUtility.ToJson(report, true));
            File.WriteAllText(Path.Combine(Get("Directory"), "core-production-play-report.md"),
                "# Current Core graphical integration audit\n\nStatus: " + report.status + "\n\n" +
                "Actual Unity Play entries: " + report.actualPlayEntries + "; presentation routes: " + report.routes.Count +
                "; source lines C01/C02: " + report.sourceC01Lines + "/" + report.sourceC02Lines + "; checkpoint restarts: " + report.checkpointRestarts +
                "; actual life activities: " + report.activities + "; landscape screenshots: " + report.captures.Count +
                "; actual Core repaint layout/text-fit checks: " + report.coreLayoutCaptures + ".\n\n" +
                "Input probe: " + report.physicalInputStatus + ". This is synthetic InputSystem delivery; physical device and subjective readability approval remain Owner play tasks.\n\n" +
                "C02 calendar scheduling: " + report.c02CalendarScheduling + "; seeded offset: " + report.resolvedC02Offset + "; seed assertions: " + report.seedCalendarAssertions + ". C01 stays at offset5.\n\n" +
                "Owner play approval: PENDING. Workflow W4 completion is assessed separately; W5 is not counted complete here.\n\nError: " + error + "\n");
            SessionState.SetBool(Prefix + "Active", false);
            if (success) Debug.Log("[UDT3] CORE PRODUCTION PLAY AUDIT PASS | ActualPlayEntries:" + report.actualPlayEntries + " | ViewRoutes:26 | SourceLines:179/208 | Restart:" + report.checkpointRestarts + " | Activities:" + report.activities + " | Screenshots:" + report.captures.Count + " | CoreLayoutCaptures:" + report.coreLayoutCaptures + " | SeedCalendar:" + report.c02CalendarScheduling + " | OwnerPlay:PENDING | Errors:0");
            else Debug.LogError("[UDT3] CORE PRODUCTION PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static void SaveReport(Report report)
        {
            report.assertions = Math.Max(report.assertions, CurrentReport.assertions);
            Put("Report", JsonUtility.ToJson(report));
        }
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static void SetStage(int stage) { SessionState.SetInt(Prefix + "Stage", stage); SessionState.SetFloat(Prefix + "StageTime", (float)EditorApplication.timeSinceStartup); }
        private static string Argument(string name)
        { var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, name); return index >= 0 && index + 1 < args.Length ? args[index + 1] : ""; }
        private static void Require(bool condition, string reason) { if (!condition) throw new InvalidOperationException("Current Core graphical audit: " + reason); }
        private static void Check(bool condition, string reason)
        { Require(condition, reason); var report = CurrentReport; report.assertions++; SaveReport(report); }
    }
}
#endif
