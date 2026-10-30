#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    // Disposable batch project only. Invoke without -quit; Execute exits Unity.
    // Optional: -planScreenshotDirectory <absolute directory> for required rendered PNGs.
    [InitializeOnLoad]
    public static class HalfMonthPlanPlayModeAudit
    {
        private const string Prefix = "UDT3.PlanPlayAudit.";
        private const string Bootstrap = "Assets/Scenes/Bootstrap.unity";
        private const string Stamina = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const int FirstEntry = 1, FirstPlay = 2, EditingRedraw = 3, EditingCapture = 4;
        private const int ConfirmedRedraw = 5, ConfirmedCapture = 6, FirstExit = 7;
        private const int SecondEntry = 8, SecondPlay = 9, FinalExit = 10, FailedExit = 99;
        private const int InvalidCatalogRedraw = 11, InvalidCatalogCapture = 12;
        private const int PartialXpRedraw = 13, PartialXpCapture = 14, CompleteXpRedraw = 15;
        private const int CompleteXpCapture = 16, NextPlanRedraw = 17, NextPlanCapture = 18;
        private const int YearEndRedraw = 19, YearEndCapture = 20, YearStartRedraw = 21, YearStartCapture = 22;
        private const int CalendarEndRedraw = 23, CalendarEndCapture = 24;
        private const int CoreOpeningRedraw = 25, CoreOpeningCapture = 26, CoreChoiceRedraw = 27, CoreChoiceCapture = 28;
        private const int CoreCompleteRedraw = 29, CoreCompleteCapture = 30, LifeReturnRedraw = 31, LifeReturnCapture = 32;
        private const int NavCalendarRedraw = 33, NavCalendarCapture = 34, NavKindsRedraw = 35, NavKindsCapture = 36;
        private const int NavTrainingRedraw = 37, NavTrainingCapture = 38, NavUnavailableRedraw = 39, NavUnavailableCapture = 40;
        private const int NavReadyRedraw = 41, NavReadyCapture = 42, NavHomeRedraw = 43, NavHomeCapture = 44;
        private const int NavResultsRedraw = 45, NavResultsCapture = 46, NavMinimumCalendarRedraw = 47, NavMinimumCalendarCapture = 48;
        private const int NavMinimumPopupRedraw = 49, NavMinimumPopupCapture = 50;
        private const int CompactCalendarRedraw = 100, CompactCalendarCapture = 101;
        private const int CompactKindsRedraw = 102, CompactKindsCapture = 103;
        private const int CompactPopupRedraw = 104, CompactPopupCapture = 105;
        private const int CompactResultsRedraw = 106, CompactResultsCapture = 107;
        private const int GaugeObserve = 108, GaugeFinalRedraw = 109, GaugeFinalCapture = 110;
        private static HalfMonthPlan compactStalePlan;

        static HalfMonthPlanPlayModeAudit() { if (Active) Attach(); }
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);

        public static void Execute()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Check(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm" &&
                Path.GetFileName(persistent) == "C02ResponsibilityConfirm" &&
                Path.GetFileName(Path.GetDirectoryName(persistent)) == "UDT3_AutomatedAudit",
                "Plan Play audit requires a disposable batch project with isolated audit product identity.");
            Check(!Active, "Plan Play audit is already running.");
            SessionState.SetBool(Prefix + "Active", true);
            Put("Error", "");
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("OriginalScene", SceneState());
            Put("ScreenshotDirectory", "");
            Put("Screenshots", "NOT_REQUESTED");
            Put("CatalogOriginalPath", "");
            SessionState.SetBool(Prefix + "FirstOnGUI", false);
            SessionState.SetBool(Prefix + "SecondOnGUI", false);
            SessionState.SetBool(Prefix + "NavigationPass", false);
            SessionState.SetBool(Prefix + "CompactLayoutPass", false);
            SessionState.SetBool(Prefix + "GaugeAnimationPass", false);
            SessionState.SetBool(Prefix + "SequentialActivityPass", false);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 240f);
            Attach();
            try
            {
                Put("SaveSnapshot", SaveSnapshot());
                string directory = Argument("-planScreenshotDirectory");
                if (directory != "")
                {
                    Check(Path.IsPathRooted(directory), "Screenshot directory must be absolute.");
                    Put("ScreenshotDirectory", Path.GetFullPath(directory));
                    Put("Screenshots", "PENDING");
                }
                bool renderedRequested = directory != "" || Array.IndexOf(
                    Environment.GetCommandLineArgs(), "-planRequireRenderedUi") >= 0;
                Check(!renderedRequested || SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null,
                    "Rendered Plan audit requires a graphics device.");
                SceneAsset fixture = AssetDatabase.LoadAssetAtPath<SceneAsset>(Bootstrap);
                Check(fixture != null, "Non-null previous-start-scene fixture missing.");
                EditorSceneManager.playModeStartScene = fixture;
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
            if (!Active) return;
            try
            {
                int stage = SessionState.GetInt(Prefix + "Stage", 0);
                if (stage != FirstEntry && stage != SecondEntry) return;
                CheckEditorRestored();
                HalfMonthPlanPlayTestMenu.StartPlanTest();
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (!Active || change != PlayModeStateChange.EnteredPlayMode) return;
            try
            {
                int stage = SessionState.GetInt(Prefix + "Stage", 0);
                Check(stage == FirstEntry || stage == SecondEntry, "Unexpected Play entry.");
                ShowGameView();
                SetStage(stage == FirstEntry ? FirstPlay : SecondPlay);
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Tick()
        {
            if (!Active) return;
            try
            {
                int stage = SessionState.GetInt(Prefix + "Stage", 0);
                if (stage == FailedExit)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed() > 10) Finish(false);
                    return;
                }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0),
                    "Plan Play audit timed out.");
                Check(Get("Error") == "", "Unexpected Unity Error/Exception: " + Get("Error"));
                if (stage == FirstExit || stage == FinalExit)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed() < .3) return;
                    CheckEditorRestored(); // Menu restoration callbacks have completed by this update.
                    CheckSaveUnchanged();
                    if (stage == FinalExit) Finish(true);
                    else { SetStage(SecondEntry); EditorApplication.delayCall += EnterPlay; }
                    return;
                }
                if (!EditorApplication.isPlaying || Elapsed() < .3 || stage == FirstEntry || stage == SecondEntry) return;
                HalfMonthPlanPlayTest c = Controller();
                if (stage == FirstPlay || stage == SecondPlay)
                {
                    if (c.DrawCount == 0) { Check(Elapsed() < 15, "Actual OnGUI Repaint was not observed."); return; }
                    SessionState.SetBool(Prefix + (stage == FirstPlay ? "FirstOnGUI" : "SecondOnGUI"), true);
                    CheckFresh(c);
                    if (stage == FirstPlay)
                    {
                        Put("DataSnapshot", DataSnapshot(c));
                        BeginNavigation(c);
                    }
                    else
                    {
                        Check(DataSnapshot(c) == Get("DataSnapshot"), "Catalog/calendar data changed across Play entries.");
                        CheckSaveUnchanged();
                        SetStage(FinalExit);
                        EditorApplication.isPlaying = false;
                    }
                }
                else if (stage >= CompactCalendarRedraw && stage <= GaugeFinalCapture)
                {
                    TickCompactAudit(c, stage);
                }
                else if (stage >= NavCalendarRedraw && stage <= NavMinimumPopupCapture)
                {
                    bool capture = (stage - NavCalendarRedraw) % 2 != 0;
                    if (capture)
                    {
                        if (ScreenshotReady()) AfterNavigationCapture(c, stage - 1);
                        else Check(Elapsed() < 15, "Required navigation PNG was not captured.");
                    }
                    else
                    {
                        if (!HasRepainted(c)) return;
                        CheckNavigationScreen(c, stage);
                        if (Get("ScreenshotDirectory") == "") AfterNavigationCapture(c, stage);
                        else BeginCapture(NavigationCaptureName(stage), stage + 1);
                    }
                }
                else if (stage == CoreOpeningRedraw || stage == CoreChoiceRedraw || stage == CoreCompleteRedraw || stage == LifeReturnRedraw)
                {
                    LifeCorePlayTest host = c.GetComponent<LifeCorePlayTest>();
                    Check(host != null, "Life/Core host disappeared.");
                    if (Time.frameCount < SessionState.GetInt(Prefix + "FrameBefore", 0) + 2) return;
                    if (stage == LifeReturnRedraw)
                    {
                        if (!HasRepainted(c)) return;
                        Check(c.isActiveAndEnabled && !host.IsCoreActive && host.Visit.HasReturned &&
                            !host.CoreUi.isActiveAndEnabled, "Return did not switch to only the life screen.");
                    }
                    else
                    {
                        if (host.CoreUi.DrawCount <= SessionState.GetInt(Prefix + "CoreDrawBefore", 0)) return;
                        Check(host.IsCoreActive && !c.isActiveAndEnabled && host.CoreUi.isActiveAndEnabled &&
                            host.CoreRunner.IsMemoryOnly && ReferenceEquals(host.CoreRunState.PlayerState, c.Player),
                            "Core UI did not render the bound memory-only player.");
                        Check(host.CanReturnToLife == (stage == CoreCompleteRedraw), "Return availability did not match actual Core completion.");
                    }
                    CheckDate(c, 0, 1, 3, 1);
                    CheckProgress(c, "STAT_STAMINA", 13, 7);
                    Check(DataSnapshot(c) == Get("DataSnapshot"), "Core visit changed content assets.");
                    CheckSaveUnchanged();
                    if (Get("ScreenshotDirectory") == "") AfterCoreCapture(c, stage);
                    else BeginCapture(stage == CoreOpeningRedraw ? "core-opening.png" :
                        stage == CoreChoiceRedraw ? "core-responsibility.png" :
                        stage == CoreCompleteRedraw ? "core-complete.png" : "life-return.png",
                        stage == CoreOpeningRedraw ? CoreOpeningCapture : stage == CoreChoiceRedraw ? CoreChoiceCapture :
                        stage == CoreCompleteRedraw ? CoreCompleteCapture : LifeReturnCapture);
                }
                else if (stage == CoreOpeningCapture || stage == CoreChoiceCapture || stage == CoreCompleteCapture || stage == LifeReturnCapture)
                {
                    if (ScreenshotReady()) AfterCoreCapture(c, stage == CoreOpeningCapture ? CoreOpeningRedraw :
                        stage == CoreChoiceCapture ? CoreChoiceRedraw : stage == CoreCompleteCapture ? CoreCompleteRedraw : LifeReturnRedraw);
                    else Check(Elapsed() < 15, "Required life/Core PNG was not captured.");
                }
                else if (stage == YearEndRedraw || stage == YearStartRedraw || stage == CalendarEndRedraw)
                {
                    if (!HasRepainted(c)) return;
                    Check(DataSnapshot(c) == Get("DataSnapshot"), "Date progression changed catalog/calendar assets.");
                    CheckProgress(c, "STAT_STAMINA", 16, 10);
                    CheckSaveUnchanged();
                    if (stage == YearEndRedraw) CheckDate(c, 23, 1, 2, 2);
                    else if (stage == YearStartRedraw) CheckDate(c, 24, 2, 3, 1);
                    else
                    {
                        CheckDate(c, 119, 5, 2, 2);
                        Check(c.IsCalendarComplete && c.Settlement.IsComplete, "Last-half-month completion was lost during Repaint.");
                    }
                    if (Get("ScreenshotDirectory") == "") AfterCalendarCapture(c, stage);
                    else BeginCapture(stage == YearEndRedraw ? "year-end.png" :
                        stage == YearStartRedraw ? "year-start.png" : "calendar-end.png",
                        stage == YearEndRedraw ? YearEndCapture : stage == YearStartRedraw ? YearStartCapture : CalendarEndCapture);
                }
                else if (stage == YearEndCapture || stage == YearStartCapture || stage == CalendarEndCapture)
                {
                    if (ScreenshotReady()) AfterCalendarCapture(c, stage == YearEndCapture ? YearEndRedraw :
                        stage == YearStartCapture ? YearStartRedraw : CalendarEndRedraw);
                    else Check(Elapsed() < 15, "Required calendar progression PNG was not captured.");
                }
                else if (stage == PartialXpRedraw || stage == CompleteXpRedraw || stage == NextPlanRedraw)
                {
                    if (!HasRepainted(c)) return;
                    Check(DataSnapshot(c) == Get("DataSnapshot"), "XP application mutated content assets.");
                    CheckSaveUnchanged();
                    if (stage == NextPlanRedraw)
                    {
                        CheckDate(c, 1, 1, 3, 2);
                        Check(c.GrowthDrawCount > SessionState.GetInt(Prefix + "GrowthBefore", 0),
                            "Current-player next-plan preview did not render.");
                        CheckPreview(c, 32, 1, "STAT_STAMINA", 64, 16, 10);
                        Check(c.TryPreviewGrowth(out PlanGrowthPreview preview) &&
                            preview.Stats[0].Before.Value == 13 && preview.Stats[0].Before.XpIntoCurrentValue == 7 &&
                            preview.Stats[0].AwardedXp == 32, "Next-plan preview lost existing remainder or misreported awarded XP.");
                    }
                    else
                    {
                        CheckDate(c, 0, 1, 3, 1);
                        Check(c.SettlementDrawCount > SessionState.GetInt(Prefix + "SettlementBefore", 0),
                            "Actual XP result UI did not render.");
                        CheckProgress(c, "STAT_STAMINA", stage == PartialXpRedraw ? 11 : 13,
                            stage == PartialXpRedraw ? 0 : 7);
                    }
                    if (Get("ScreenshotDirectory") == "") AfterXpCapture(c, stage);
                    else BeginCapture(stage == PartialXpRedraw ? "xp-partial.png" :
                        stage == CompleteXpRedraw ? "xp-complete.png" : "next-plan-preview.png",
                        stage == PartialXpRedraw ? PartialXpCapture :
                        stage == CompleteXpRedraw ? CompleteXpCapture : NextPlanCapture);
                }
                else if (stage == PartialXpCapture || stage == CompleteXpCapture || stage == NextPlanCapture)
                {
                    if (ScreenshotReady()) AfterXpCapture(c, stage == PartialXpCapture ? PartialXpRedraw :
                        stage == CompleteXpCapture ? CompleteXpRedraw : NextPlanRedraw);
                    else Check(Elapsed() < 15, "Required XP PNG screenshot was not captured.");
                }
                else if (stage == EditingRedraw || stage == ConfirmedRedraw || stage == InvalidCatalogRedraw)
                {
                    if (!HasRepainted(c)) return;
                    if (stage == InvalidCatalogRedraw)
                    {
                        Check(!c.Plan.TryGetConfirmed(out IReadOnlyList<string> invalid, out HalfMonthPlanFailure failure) &&
                            invalid == null && failure == HalfMonthPlanFailure.UnknownActivity && c.Plan.IsConfirmed,
                            "Removed Card did not invalidate confirmed snapshot retrieval.");
                        Check(c.Feedback == "활동 정보가 변경됐어요. 다시 편집해 활동을 골라 주세요.",
                            "Actual confirmation Repaint retained success feedback after catalog invalidation.");
                        Check(!c.TryPreviewGrowth(out _), "Invalid catalog exposed a stale growth preview.");
                        if (Get("ScreenshotDirectory") == "") RestoreCatalogAndLeave(c);
                        else BeginCapture("catalog-invalid.png", InvalidCatalogCapture);
                    }
                    else
                    {
                        Check(DataSnapshot(c) == Get("DataSnapshot"), "Plan controls mutated catalog/calendar data.");
                        if (stage == ConfirmedRedraw)
                        {
                            Check(c.GrowthDrawCount > 0, "Growth preview did not render in the actual confirmed screen.");
                            CheckPreview(c, 24, 2, "STAT_STAMINA", 16, 12, 0);
                        }
                        if (Get("ScreenshotDirectory") == "") AfterCapture(c, stage == EditingRedraw);
                        else BeginCapture(stage == EditingRedraw ? "editing.png" : "confirmed.png",
                            stage == EditingRedraw ? EditingCapture : ConfirmedCapture);
                    }
                }
                else if (stage == EditingCapture || stage == ConfirmedCapture || stage == InvalidCatalogCapture)
                {
                    if (ScreenshotReady())
                    {
                        if (stage == InvalidCatalogCapture) RestoreCatalogAndLeave(c);
                        else AfterCapture(c, stage == EditingCapture);
                    }
                    else Check(Elapsed() < 15, "Required PNG screenshot was not captured.");
                }
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static HalfMonthPlanPlayTest Controller()
        {
            Check(SceneManager.GetActiveScene().path == HalfMonthPlanPlayTestMenu.ScenePath, "Wrong Plan Play scene.");
            HalfMonthPlanPlayTest[] found = UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
            Check(found.Length == 1 && found[0].Plan != null &&
                found[0].Calendar != null && found[0].Catalog != null, "Plan controller/data did not initialize.");
            LifeCorePlayTest host = found[0].GetComponent<LifeCorePlayTest>();
            Check(host != null && (found[0].isActiveAndEnabled || host.IsCoreActive), "Plan/Core screen state is invalid.");
            // Runtime hosts use DontSave. Ordinary FindObjectsByType intentionally excludes them.
            // Include hidden objects, but constrain inspection to the actual test scene.
            CoreEventRunner[] runners = FindSceneObjects<CoreEventRunner>();
            CoreEventMinimalUiController[] ui = FindSceneObjects<CoreEventMinimalUiController>();
            if (host.CoreRunner == null)
                Check(runners.Length == 0 && ui.Length == 0, "Unrequested Core runner/UI leaked into Plan Play.");
            else
                Check(runners.Length == 1 && ui.Length == 1 && runners[0] == host.CoreRunner && ui[0] == host.CoreUi &&
                    runners[0].IsMemoryOnly && ui[0].isActiveAndEnabled == host.IsCoreActive,
                    $"Unexpected hosted Core objects/mode: runners={runners.Length}, ui={ui.Length}, active={host.IsCoreActive}, uiActive={host.CoreUi != null && host.CoreUi.isActiveAndEnabled}.");
            Check(found[0].Calendar.StartMonth == 3 && found[0].Calendar.YearCount == 5 &&
                found[0].Calendar.ActivitiesPerHalfMonth == 4 && found[0].Calendar.TotalActivitySlots == 480,
                "Calendar 3/5/4 configuration changed.");
            return found[0];
        }

        private static T[] FindSceneObjects<T>() where T : Component
        {
            var found = new List<T>();
            Scene scene = SceneManager.GetActiveScene();
            foreach (T item in Resources.FindObjectsOfTypeAll<T>())
                if (item != null && item.gameObject.scene == scene) found.Add(item);
            return found.ToArray();
        }

        private static void CheckFresh(HalfMonthPlanPlayTest c)
        {
            Check(c.Plan.SlotCount == 4 && !c.Plan.IsConfirmed && c.SelectedSlot == 0 &&
                c.SelectedModeId == "TRAIN_SELF", "Fresh/reset Plan state mismatch.");
            for (int i = 0; i < 4; i++) Check(c.Plan.GetSlot(i) == null, "Fresh/reset Plan retained an activity.");
            c.Catalog.Validate();
            Check(c.Catalog.Modes.Count == 8 && c.Catalog.Cards.Count == 33, "Expected eight Modes and thirty-three Cards.");
            Check(!c.TryPreviewGrowth(out _), "Unconfirmed plan exposed a growth preview.");
            Check(c.Player != null && c.Settlement == null, "Fresh/reset player or settlement mismatch.");
            CheckProgress(c, "STAT_STAMINA", 10, 0);
            CheckProgress(c, "STAT_AGILITY", 10, 0);
            CheckDate(c, 0, 1, 3, 1);
            Check(!c.IsCalendarComplete, "Fresh/reset test calendar is marked complete.");
            Check(c.CurrentScreen == PlanScreen.Calendar && !c.IsActivityPopupOpen && !c.CanExecutePlan,
                "Fresh/reset navigation did not start at the empty calendar.");
            LifeCorePlayTest host = c.GetComponent<LifeCorePlayTest>();
            Check(host != null && !host.IsCoreActive && host.CoreRunState == null, "Fresh/reset plan retained Core visit state.");
        }

        private static void BeginNavigation(HalfMonthPlanPlayTest c)
        {
            int visits = 0;
            foreach (var card in c.Catalog.Cards)
            {
                if (card.EffectiveVisitsPerHalfMonth == 0) continue;
                string before = JsonUtility.ToJson(c.Player);
                Check(c.OpenSlotPicker(0) && c.ChooseActivityKind("VISIT") && c.PickActivityAndReturn(card.ActivityId.Value) &&
                    c.Plan.GetSlot(0) == card.ActivityId.Value && c.Settlement == null && JsonUtility.ToJson(c.Player) == before,
                    "Visit selection failed or granted resources before execution.");
                Check(c.OpenSlotPicker(0) && c.ClearSelectedSlot() && c.BackToCalendar(), "Visit draft could not be cleared.");
                visits++;
            }
            Check(visits == 13, "Thirteen approved visits must be selectable.");
            foreach (string id in new[] { "ACT_TRAIN_SELF_KNOWLEDGE_BASIC", "ACT_TRAIN_SELF_OBSERVATION_BASIC", "ACT_TRAIN_SELF_EMPATHY_BASIC" })
            {
                string before = JsonUtility.ToJson(c.Player) + JsonUtility.ToJson(c.Progression.CaptureState());
                Check(c.OpenSlotPicker(0) && c.ChooseActivityKind("TRAIN_SELF") && !c.IsActivityAvailable(id) &&
                    !c.PickActivityAndReturn(id) && c.IsActivityPopupOpen && c.Plan.GetSlot(0) == null &&
                    JsonUtility.ToJson(c.Player) + JsonUtility.ToJson(c.Progression.CaptureState()) == before,
                    "Locked training selection mutated the draft or resources.");
                Check(c.CloseActivityPopup() && c.BackToCalendar(), "Locked training could not return to calendar.");
            }
            string playerBeforeRestChoice = JsonUtility.ToJson(c.Player);
            Check(c.OpenSlotPicker(0) && c.ChooseActivityKind("REST_HOME") &&
                c.CurrentScreen == PlanScreen.Calendar && !c.IsActivityPopupOpen && c.Plan.GetSlot(0) == Rest &&
                !c.Plan.IsConfirmed && c.Settlement == null && JsonUtility.ToJson(c.Player) == playerBeforeRestChoice,
                "Rest kind must select its sole activity and return without settling resources.");
            Check(!c.ChooseActivityKind("REST_HOME") && c.OpenSlotPicker(0) && c.ClearSelectedSlot() && c.BackToCalendar(),
                "Rest choice accepted a stale category command or could not clear its draft.");
            string calendarBefore = JsonUtility.ToJson(c.Progression.CaptureState());
            Check(!c.OpenCalendarDay(0) && !c.OpenCalendarDay(16) && !c.OpenCalendarDay(32), "Out-of-period calendar day was interactive.");
            for (int day = 1; day <= 15; day++)
            {
                Check(c.OpenCalendarDay(day) && c.SelectedSlot == (day - 1) / 4 && c.BackToCalendar(), "Calendar dates did not target the matching activity.");
            }
            Check(c.OpenCalendarDay(1) && c.BackToCalendar() && JsonUtility.ToJson(c.Progression.CaptureState()) == calendarBefore,
                "Calendar selection changed the plan, resources or history.");
            Check(!c.ExecuteSelectedPlan() && !c.Plan.IsConfirmed && c.Settlement == null,
                "Empty calendar execution confirmed or settled a plan.");
            Check(!c.OpenSlotPicker(-1) && !c.OpenSlotPicker(c.Plan.SlotCount) &&
                c.CurrentScreen == PlanScreen.Calendar && c.SelectedSlot == 0,
                "Invalid slot navigation moved the selected slot or screen.");
            AwaitRedraw(c, NavCalendarRedraw);
        }

        private static void CheckNavigationScreen(HalfMonthPlanPlayTest c, int stage)
        {
            PlanScreen expected = stage == NavHomeRedraw ? PlanScreen.Home :
                stage == NavResultsRedraw ? PlanScreen.Results :
                stage == NavKindsRedraw || stage == NavTrainingRedraw || stage == NavUnavailableRedraw ||
                stage == NavMinimumPopupRedraw ? PlanScreen.ActivityKinds : PlanScreen.Calendar;
            bool popup = stage == NavTrainingRedraw || stage == NavUnavailableRedraw || stage == NavMinimumPopupRedraw;
            Check(c.CurrentScreen == expected && c.IsActivityPopupOpen == popup,
                "Rendered navigation screen/modal state mismatch at stage " + stage);
            CheckDate(c, 0, 1, 3, 1);
            CheckProgress(c, "STAT_STAMINA", stage == NavResultsRedraw ? 11 : 10, 0);
            Check(DataSnapshot(c) == Get("DataSnapshot"), "Navigation changed the authored catalog/calendar.");
            CheckSaveUnchanged();
            if (stage == NavReadyRedraw) Check(c.CanExecutePlan, "Filled calendar execution is not enabled.");
            if (stage == NavCalendarRedraw || stage == NavResultsRedraw || stage == NavMinimumCalendarRedraw)
                Check(!c.CanExecutePlan, "Empty or already-executed plan permits execution.");
            if (stage == NavMinimumCalendarRedraw || stage == NavMinimumPopupRedraw)
                Check(Mathf.Abs(Screen.width - 800) <= 2 && Mathf.Abs(Screen.height - 480) <= 2,
                    "Game View did not render the requested minimum landscape calendar/modal size.");
        }

        private static string NavigationCaptureName(int stage)
        {
            switch (stage)
            {
                case NavCalendarRedraw: return "schedule-calendar.png";
                case NavKindsRedraw: return "activity-kinds.png";
                case NavTrainingRedraw: return "training-popup.png";
                case NavUnavailableRedraw: return "unavailable-popup.png";
                case NavReadyRedraw: return "schedule-ready.png";
                case NavHomeRedraw: return "home-cancelled.png";
                case NavResultsRedraw: return "schedule-results.png";
                case NavMinimumCalendarRedraw: return "schedule-minimum-landscape.png";
                case NavMinimumPopupRedraw: return "training-popup-minimum-landscape.png";
                default: throw new InvalidOperationException("Unknown navigation capture stage.");
            }
        }

        private static void AfterNavigationCapture(HalfMonthPlanPlayTest c, int stage)
        {
            CheckSaveUnchanged();
            if (stage == NavCalendarRedraw)
            {
                Check(c.OpenSlotPicker(0) && c.SelectedSlot == 0 &&
                    c.CurrentScreen == PlanScreen.ActivityKinds && !c.IsActivityPopupOpen,
                    "Calendar slot did not open the activity kinds screen.");
                Check(c.Catalog.Modes.Count == 8 && !c.OpenActivityPopup("@audit-only/missing") &&
                    !c.IsActivityPopupOpen, "Unknown activity kind opened a popup.");
                AwaitRedraw(c, NavKindsRedraw);
            }
            else if (stage == NavKindsRedraw)
            {
                Check(c.OpenActivityPopup("TRAIN_SELF") && c.IsActivityPopupOpen,
                    "Training kind did not open its activity popup.");
                AwaitRedraw(c, NavTrainingRedraw);
            }
            else if (stage == NavTrainingRedraw)
            {
                string before = NavigationDraft(c);
                Check(!c.PickActivityAndReturn(Rest) && !c.PickActivityAndReturn("@audit-only/missing") &&
                    !c.OpenSlotPicker(1) && !c.OpenActivityPopup("REST_HOME") &&
                    !c.BackToCalendar() && !c.CancelSchedule() && c.IsActivityPopupOpen &&
                    c.CurrentScreen == PlanScreen.ActivityKinds && NavigationDraft(c) == before,
                    "Modal accepted a wrong-mode card or a background navigation command.");
                Check(c.CloseActivityPopup() && !c.CloseActivityPopup() &&
                    c.CurrentScreen == PlanScreen.ActivityKinds && !c.IsActivityPopupOpen &&
                    c.BackToCalendar() && NavigationDraft(c) == before,
                    "Closing/back navigation changed the draft or failed to restore the calendar.");
                Check(c.OpenSlotPicker(0) && c.OpenActivityPopup("TRAIN_SELF") &&
                    c.PickActivityAndReturn("ACT_TRAIN_SELF_CRAFT_BASIC") &&
                    c.Plan.GetSlot(0) == "ACT_TRAIN_SELF_CRAFT_BASIC" && c.CurrentScreen == PlanScreen.Calendar,
                    "Approved craft selection did not return to the correct calendar slot.");
                Check(c.OpenSlotPicker(0) && c.ClearSelectedSlot() && c.BackToCalendar() && NavigationDraft(c) == before,
                    "Clearing the craft draft changed unrelated state.");
                string unavailable = FindUnavailableMode(c);
                Check(c.OpenSlotPicker(0) && c.OpenActivityPopup(unavailable) && c.IsActivityPopupOpen,
                    "An unconnected activity kind did not show its informational popup.");
                AwaitRedraw(c, NavUnavailableRedraw);
            }
            else if (stage == NavUnavailableRedraw)
            {
                Check(!c.PickActivityAndReturn(Stamina) && c.Plan.GetSlot(0) == null &&
                    c.CloseActivityPopup() && c.BackToCalendar(),
                    "An unconnected kind manufactured an activity or could not close.");
                for (int slot = 0; slot < c.Plan.SlotCount; slot++)
                {
                    string before = NavigationDraft(c);
                    Check(!c.CanExecutePlan && !c.ExecuteSelectedPlan() && !c.Plan.IsConfirmed &&
                        c.Settlement == null && NavigationDraft(c) == before,
                        "A partially filled calendar executed or changed its draft.");
                    Check(c.OpenSlotPicker(slot) && c.OpenActivityPopup("TRAIN_SELF") &&
                        c.PickActivityAndReturn(Stamina) && c.CurrentScreen == PlanScreen.Calendar &&
                        !c.IsActivityPopupOpen && c.SelectedSlot == slot && c.Plan.GetSlot(slot) == Stamina,
                        "Activity selection did not fill the requested slot and return to the calendar.");
                }
                Check(c.CanExecutePlan, "Four selected activities did not enable execution.");
                AwaitRedraw(c, NavReadyRedraw);
            }
            else if (stage == NavReadyRedraw)
            {
                HalfMonthPlan plan = c.Plan;
                string before = NavigationDraft(c);
                Check(c.CancelSchedule() && c.CurrentScreen == PlanScreen.Home && !c.IsActivityPopupOpen &&
                    ReferenceEquals(plan, c.Plan) && NavigationDraft(c) == before &&
                    !c.Plan.IsConfirmed && c.Settlement == null,
                    "Cancel did not return home with the unconfirmed draft intact.");
                Put("NavigationDraft", before);
                AwaitRedraw(c, NavHomeRedraw);
            }
            else if (stage == NavHomeRedraw)
            {
                var player = c.Player;
                Check(c.OpenSchedule() && c.CurrentScreen == PlanScreen.Calendar &&
                    NavigationDraft(c) == Get("NavigationDraft") && c.CanExecutePlan,
                    "Reopening the schedule lost its draft or execution availability.");
                Check(c.ExecuteSelectedPlan() && c.CurrentScreen == PlanScreen.Results &&
                    c.Plan.IsConfirmed && c.Settlement != null && !c.Settlement.IsComplete &&
                    c.Settlement.Receipts.Count == 1 && c.ResultActivitySlot == 0 && ReferenceEquals(player, c.Player),
                    "Execution did not confirm the plan and settle only its first activity.");
                CheckProgress(c, "STAT_STAMINA", 11, 0);
                var settled = c.Settlement;
                string after = JsonUtility.ToJson(c.Player);
                Check(!c.CanExecutePlan && !c.ExecuteSelectedPlan() && ReferenceEquals(settled, c.Settlement) &&
                    c.Settlement.Receipts.Count == 1 && JsonUtility.ToJson(c.Player) == after,
                    "Duplicate execution reapplied XP or replaced its receipts.");
                AwaitRedraw(c, NavResultsRedraw);
            }
            else if (stage == NavResultsRedraw)
            {
                c.ResetPlan();
                CheckFresh(c);
                ShowGameView(800, 501);
                AwaitRedraw(c, NavMinimumCalendarRedraw);
            }
            else if (stage == NavMinimumCalendarRedraw)
            {
                Check(c.OpenSlotPicker(0) && c.OpenActivityPopup("TRAIN_SELF"), "Minimum landscape popup setup failed.");
                AwaitRedraw(c, NavMinimumPopupRedraw);
            }
            else
            {
                Check(c.CloseActivityPopup() && c.BackToCalendar(), "Minimum landscape popup could not return to calendar.");
                SessionState.SetBool(Prefix + "NavigationPass", true);
                Debug.Log("[UDT3] PLAN PLAY NAVIGATION PASS | Screens:HOME_CALENDAR_KINDS_RESULTS | Kinds:8" +
                    " | PopupClose/Back:PASS | ModalBackground/WrongMode:REJECTED | CancelDraft:PRESERVED" +
                    " | IncompleteExecution:REJECTED | ExecuteFirstOnly:8XP_11/0 | DuplicateExecution:REJECTED" +
                    " | MinimumLandscapeCalendarAndPopup:RENDERED | DateAndSave:UNCHANGED");
                BeginCompactProfile(c, 0);
            }
        }

        private static void BeginCompactProfile(HalfMonthPlanPlayTest c, int profile)
        {
            SessionState.SetInt(Prefix + "CompactProfile", profile);
            compactStalePlan = c.Plan;
            c.ResetPlan();
            CheckFresh(c);
            if (profile == 1) ShowGameView(980, 531);
            else if (profile == 2) ShowGameView(800, 501);
            else ShowGameView();
            AwaitRedraw(c, CompactCalendarRedraw);
        }

        private static string CompactProfileName()
        {
            switch (SessionState.GetInt(Prefix + "CompactProfile", 0))
            {
                case 0: return "wide";
                case 1: return "low";
                case 2: return "minimum-landscape";
                default: throw new InvalidOperationException("Unknown compact layout profile.");
            }
        }

        private static void TickCompactAudit(HalfMonthPlanPlayTest c, int stage)
        {
            int viewportProfile = SessionState.GetInt(Prefix + "CompactProfile", 0);
            int viewportWidth = viewportProfile == 1 ? 980 : viewportProfile == 2 ? 800 : 1100;
            int viewportHeight = viewportProfile == 1 ? 510 : viewportProfile == 2 ? 480 : 799;
            if (Mathf.Abs(Screen.width - viewportWidth) > 2 || Mathf.Abs(Screen.height - viewportHeight) > 2)
            {
                Check(Elapsed() < 10, "Game View did not stabilize at the requested compact viewport.");
                return;
            }
            if (stage == GaugeObserve)
            {
                CheckGaugeStateUnchanged(c);
                Check(Elapsed() < 10, "Growth presentation did not finish.");
                int count = c.Settlement.Receipts.Count;
                CheckUnrelatedPresentedStats(c, count);
                if (count < 4)
                {
                    string stat = count == 3 ? "STAT_AGILITY" : "STAT_STAMINA";
                    float finalValue = count == 2 ? 12f : 11f;
                    Check(c.TryGetPresentedStatProgress(stat, out float presented),
                        "The current receipt's rendered gauge disappeared during animation.");
                    float previous = SessionState.GetFloat(Prefix + "GaugePrevious", 10f);
                    Check(presented >= previous - .001f && presented <= finalValue + .001f,
                        "The current receipt's gauge went backwards or passed its endpoint.");
                    SessionState.SetFloat(Prefix + "GaugePrevious", presented);
                }
                if (c.IsGrowthAnimationPlaying) return;
                AwaitRedraw(c, GaugeFinalRedraw);
                return;
            }
            if (stage == GaugeFinalRedraw)
            {
                if (!HasRepainted(c)) return;
                CheckCompactLayout(c, CompactResultsRedraw);
                CheckGaugeStateUnchanged(c);
                int count = c.Settlement.Receipts.Count;
                float expectedStamina = count == 1 ? 11f : 12f;
                float expectedAgility = count < 3 ? 10f : 11f;
                Check(!c.IsGrowthAnimationPlaying &&
                    c.TryGetPresentedStatProgress("STAT_STAMINA", out float stamina) && Mathf.Abs(stamina - expectedStamina) < .001f &&
                    c.TryGetPresentedStatProgress("STAT_AGILITY", out float agility) && Mathf.Abs(agility - expectedAgility) < .001f,
                    "Completed gauges do not match only the activities reviewed so far.");
                if (count < 4)
                {
                    float finalValue = count == 3 ? 11f : expectedStamina;
                    Check(finalValue > SessionState.GetFloat(Prefix + "GaugeInitial", finalValue) + .001f,
                        "The current receipt's gauge did not advance from its captured intermediate value.");
                    Check(c.CanAdvanceActivity && !c.IsResultReviewComplete,
                        "Completed animation did not enable exactly the next activity.");
                }
                else Check(c.IsResultReviewComplete && !c.CanAdvanceActivity,
                    "The fourth reviewed activity did not complete the result review.");
                if (Get("ScreenshotDirectory") == "") AdvanceCompactActivity(c);
                else BeginCapture(CompactResultCaptureName(c, true), GaugeFinalCapture);
                return;
            }
            if (stage == GaugeFinalCapture)
            {
                CheckGaugeStateUnchanged(c);
                if (ScreenshotReady()) AdvanceCompactActivity(c);
                else Check(Elapsed() < 15, "Required final gauge PNG was not captured.");
                return;
            }

            bool capture = (stage - CompactCalendarRedraw) % 2 != 0;
            if (capture)
            {
                if (ScreenshotReady()) AfterCompactCapture(c, stage - 1);
                else Check(Elapsed() < 15, "Required compact layout PNG was not captured.");
                return;
            }
            if (!HasRepainted(c)) return;
            CheckCompactLayout(c, stage);
            if (stage == CompactResultsRedraw)
            {
                CheckGaugeStateUnchanged(c);
                int count = c.Settlement.Receipts.Count;
                CheckUnrelatedPresentedStats(c, count);
                if (count < 4)
                {
                    string stat = count == 3 ? "STAT_AGILITY" : "STAT_STAMINA";
                    float before = count == 2 ? 11f : 10f;
                    float after = before + 1;
                    Check(c.IsGrowthAnimationPlaying &&
                        c.TryGetPresentedStatProgress(stat, out float presented) && presented > before && presented < after,
                        "No intermediate gauge between the current receipt's own endpoints was rendered.");
                    Check(c.TryGetPresentedStatProgress(stat, out presented), "Current receipt gauge missing.");
                    SessionState.SetFloat(Prefix + "GaugeInitial", presented);
                    SessionState.SetFloat(Prefix + "GaugePrevious", presented);
                    CheckEarlyAdvanceRejected(c);
                }
            }
            string name = stage == CompactCalendarRedraw ? "calendar" : stage == CompactKindsRedraw ? "kinds" :
                stage == CompactPopupRedraw ? "popup" : "results";
            if (Get("ScreenshotDirectory") == "") AfterCompactCapture(c, stage);
            else BeginCapture(stage == CompactResultsRedraw ? CompactResultCaptureName(c, false) :
                "compact-" + CompactProfileName() + "-" + name + ".png", stage + 1);
        }

        private static string CompactResultCaptureName(HalfMonthPlanPlayTest c, bool final) =>
            "compact-" + CompactProfileName() + "-result-" + c.Settlement.Receipts.Count +
            (final ? "-final" : "-animating") + ".png";

        private static bool HasRepainted(HalfMonthPlanPlayTest c)
        {
            if (c.IsScreenTransitioning)
            {
                Check(Elapsed() < 15, "Screen transition did not finish before capture.");
                SessionState.SetBool(Prefix + "OpaqueRedrawPending", true);
                return false;
            }
            if (SessionState.GetBool(Prefix + "OpaqueRedrawPending", false))
            {
                // Capture an actual fully visible repaint, not the last frame from the fade.
                SessionState.SetBool(Prefix + "OpaqueRedrawPending", false);
                SessionState.SetInt(Prefix + "DrawBefore", c.DrawCount);
                SessionState.SetInt(Prefix + "FrameBefore", Time.frameCount);
                return false;
            }
            // Do not wait for the 1.8-second growth animation: its intermediate frames are audit evidence.
            return c.DrawCount > SessionState.GetInt(Prefix + "DrawBefore", 0) &&
                Time.frameCount >= SessionState.GetInt(Prefix + "FrameBefore", 0) + 2;
        }

        private static void CheckCompactLayout(HalfMonthPlanPlayTest c, int stage)
        {
            int profile = SessionState.GetInt(Prefix + "CompactProfile", 0);
            int expectedWidth = profile == 1 ? 980 : profile == 2 ? 800 : 1100;
            int expectedHeight = profile == 1 ? 510 : profile == 2 ? 480 : 799;
            Check(Mathf.Abs(Screen.width - expectedWidth) <= 2 && Mathf.Abs(Screen.height - expectedHeight) <= 2,
                "Game View did not reach the requested compact profile: " + CompactProfileName() +
                " actual=" + Screen.width + "x" + Screen.height);
            PlanScreen screen = stage == CompactCalendarRedraw ? PlanScreen.Calendar :
                stage == CompactResultsRedraw ? PlanScreen.Results : PlanScreen.ActivityKinds;
            Check(c.CurrentScreen == screen && c.IsActivityPopupOpen == (stage == CompactPopupRedraw),
                "Compact fixture rendered an unexpected screen or popup.");
            if (screen == PlanScreen.Calendar) Check(c.RenderedSlotCount == 4, "Four calendar slots were not rendered.");
            if (screen == PlanScreen.ActivityKinds && stage != CompactPopupRedraw) Check(c.RenderedModeCount == 8, "All eight activity kinds were not rendered.");
            if (stage == CompactPopupRedraw)
                Check(c.RenderedPopupActivityCount == 7 && c.RenderedModeCount == 0,
                    "The dedicated training screen must show all seven cards without the underlying mode grid.");
            IReadOnlyList<Rect> bounds = c.LastEssentialUiRects;
            Check(bounds != null && bounds.Count > 0, "No rendered UI bounds were recorded.");
            for (int i = 0; i < bounds.Count; i++)
            {
                Rect item = bounds[i];
                Check(!float.IsNaN(item.x) && !float.IsNaN(item.y) && item.width > 0 && item.height > 0 &&
                    item.xMin >= -.5f && item.yMin >= -.5f &&
                    item.xMax <= Screen.width + .5f && item.yMax <= Screen.height + .5f,
                    "Required UI extends outside the screen: " + CompactProfileName() + " " + screen +
                    " rect[" + i + "]=" + item + " viewport=" + Screen.width + "x" + Screen.height);
            }
            CheckDate(c, 0, 1, 3, 1);
            Check(DataSnapshot(c) == Get("DataSnapshot"), "Compact presentation changed authored content.");
            CheckSaveUnchanged();
            Debug.Log("[UDT3] PLAN UI FIT PASS | Profile:" + CompactProfileName() +
                " | Viewport:" + Screen.width + "x" + Screen.height + " | Screen:" + screen +
                " | Popup:" + c.IsActivityPopupOpen + " | RequiredRects:" + bounds.Count + " | AllInside:True");
        }

        private static void AfterCompactCapture(HalfMonthPlanPlayTest c, int stage)
        {
            if (stage == CompactCalendarRedraw)
            {
                Check(c.OpenSlotPicker(0), "Compact calendar did not open activity kinds.");
                AwaitRedraw(c, CompactKindsRedraw);
            }
            else if (stage == CompactKindsRedraw)
            {
                Check(c.OpenActivityPopup("TRAIN_SELF"), "Compact activity kind did not open a popup.");
                AwaitRedraw(c, CompactPopupRedraw);
            }
            else if (stage == CompactPopupRedraw)
            {
                Check(c.PickActivityAndReturn(Stamina), "Compact popup could not select training.");
                Choose(c, 1, Stamina);
                Choose(c, 2, Agility);
                Choose(c, 3, Rest);
                Check(c.ExecuteSelectedPlan() && c.Settlement != null && !c.Settlement.IsComplete &&
                    c.Settlement.Receipts.Count == 1 && c.ResultActivitySlot == 0,
                    "Compact results execution did not apply only its first activity.");
                SnapshotCurrentActivity(c);
                CheckEarlyAdvanceRejected(c);
                AwaitRedraw(c, CompactResultsRedraw);
            }
            else
            {
                CheckGaugeStateUnchanged(c);
                SetStage(GaugeObserve);
            }
        }

        private static void SnapshotCurrentActivity(HalfMonthPlanPlayTest c)
        {
            SessionState.SetInt(Prefix + "GaugeReceiptCount", c.Settlement.Receipts.Count);
            Put("GaugePlayer", JsonUtility.ToJson(c.Player));
            Put("GaugeReceipts", ReceiptSnapshot(c));
            CheckSequentialProgress(c);
        }

        private static void CheckSequentialProgress(HalfMonthPlanPlayTest c)
        {
            int count = c.Settlement.Receipts.Count;
            Check(count >= 1 && count <= 4 && c.CurrentScreen == PlanScreen.Results &&
                c.ResultActivitySlot == count - 1 && c.Settlement.IsComplete == (count == 4),
                "The result scene did not follow exactly the latest applied receipt.");
            CheckProgress(c, "STAT_STAMINA", count == 1 ? 11 : 12, 0);
            CheckProgress(c, "STAT_AGILITY", count < 3 ? 10 : 11, 0);
            string[] ids = { Stamina, Stamina, Agility, Rest };
            for (int i = 0; i < count; i++)
            {
                PlanXpReceipt receipt = c.Settlement.Receipts[i];
                Check(receipt.SlotIndex == i && receipt.ActivityId == ids[i] &&
                    receipt.AwardedXp == (i == 3 ? 0 : 8) && receipt.HasStat == (i < 3),
                    "Sequential result produced an out-of-order, repeated, or incorrect XP receipt.");
            }
            CheckDate(c, 0, 1, 3, 1);
            if (count < 4)
                Check(!c.CoreHost.CanEnterCore, "A partially reviewed plan enabled Core entry.");
            if (count < 4) Check(!c.IsResultReviewComplete, "Review completion ignored a pending activity.");
        }

        private static void CheckUnrelatedPresentedStats(HalfMonthPlanPlayTest c, int count)
        {
            if (count < 3)
                Check(c.TryGetPresentedStatProgress("STAT_AGILITY", out float agility) && Mathf.Abs(agility - 10f) < .001f,
                    "A future agility activity appeared in the current activity's growth.");
            else
            {
                Check(c.TryGetPresentedStatProgress("STAT_STAMINA", out float stamina) && Mathf.Abs(stamina - 12f) < .001f,
                    "A later activity replayed or changed the already-completed stamina growth.");
                if (count == 4)
                    Check(c.TryGetPresentedStatProgress("STAT_AGILITY", out float restAgility) && Mathf.Abs(restAgility - 11f) < .001f,
                        "Rest replayed or changed an earlier activity's agility growth.");
            }
        }

        private static void CheckEarlyAdvanceRejected(HalfMonthPlanPlayTest c)
        {
            Check(c.IsGrowthAnimationPlaying && !c.CanAdvanceActivity && !c.IsResultReviewComplete &&
                !c.AdvanceActivity() && !c.AdvanceActivity(c.Plan, c.Settlement.NextSlotIndex),
                "A next-activity command was accepted while the current activity was still animating.");
            CheckGaugeStateUnchanged(c);
        }

        private static void AdvanceCompactActivity(HalfMonthPlanPlayTest c)
        {
            CheckGaugeStateUnchanged(c);
            int next = c.Settlement.NextSlotIndex;
            Check(!c.AdvanceActivity(compactStalePlan, next) && !c.AdvanceActivity(c.Plan, next - 1) &&
                !c.AdvanceActivity(c.Plan, next + 1),
                "A stale plan, previously-applied slot, or future slot was accepted by next activity.");
            CheckGaugeStateUnchanged(c);
            if (next == 4)
            {
                Check(c.IsResultReviewComplete && !c.CanAdvanceActivity && !c.AdvanceActivity() &&
                    !c.AdvanceActivity(c.Plan, next), "A finished result review accepted a fifth activity.");
                CheckGaugeStateUnchanged(c);
                SessionState.SetBool(Prefix + "GaugeAnimationPass", true);
                Debug.Log("[UDT3] PLAN UI GROWTH ANIMATION PASS | Profile:" + CompactProfileName() +
                    " | ReceiptEndpoints:10_TO_11,11_TO_12,AGILITY_10_TO_11,REST_UNCHANGED" +
                    " | IntermediateRepaints:OBSERVED | Progress:MONOTONIC | PlayerAndIssuedReceipts:UNCHANGED" +
                    " | FutureStats:UNTOUCHED | Award:ONCE_BEFORE_EACH_ANIMATION | SaveFiles:UNCHANGED");
                Check(c.StartNextPlan(), "A completed result review did not allow the next half-month.");
                CheckDate(c, 1, 1, 3, 2);
                CheckProgress(c, "STAT_STAMINA", 12, 0);
                CheckProgress(c, "STAT_AGILITY", 11, 0);
                AdvanceCompactProfile(c);
                return;
            }
            Check(c.CanAdvanceActivity && !c.IsGrowthAnimationPlaying,
                "The next activity was unavailable after the previous animation completed.");
            HalfMonthPlan currentPlan = c.Plan;
            PlanXpSettlement currentSettlement = c.Settlement;
            Check(c.CancelSchedule() && c.CurrentScreen == PlanScreen.Home &&
                !c.CanAdvanceActivity && !c.AdvanceActivity() && !c.AdvanceActivity(currentPlan, next),
                "Home allowed a hidden next-activity command.");
            Check(c.OpenSchedule() && c.CurrentScreen == PlanScreen.Results &&
                ReferenceEquals(currentPlan, c.Plan) && ReferenceEquals(currentSettlement, c.Settlement) &&
                c.Settlement.Receipts.Count == next && c.ResultActivitySlot == next - 1 &&
                c.CanAdvanceActivity && !c.IsGrowthAnimationPlaying,
                "Reopening a partial result lost its position or replayed the completed activity animation.");
            CheckGaugeStateUnchanged(c);
            Check(!c.StartNextPlan(), "An incomplete activity review advanced to the next half-month.");
            CheckGaugeStateUnchanged(c);
            string before = JsonUtility.ToJson(c.Player);
            Check(c.AdvanceActivity(currentPlan, next) && ReferenceEquals(currentPlan, c.Plan) &&
                ReferenceEquals(currentSettlement, c.Settlement) && c.Settlement.Receipts.Count == next + 1 &&
                c.ResultActivitySlot == next,
                "Next activity did not apply exactly one ordered receipt on the same plan.");
            if (next == 3) Check(JsonUtility.ToJson(c.Player) == before, "The zero-XP rest activity changed Player state.");
            SnapshotCurrentActivity(c);
            Check(!c.AdvanceActivity(currentPlan, next), "Repeating the same next-activity command applied XP twice.");
            CheckGaugeStateUnchanged(c);
            if (c.IsGrowthAnimationPlaying) CheckEarlyAdvanceRejected(c);
            AwaitRedraw(c, CompactResultsRedraw);
        }

        private static void CheckGaugeStateUnchanged(HalfMonthPlanPlayTest c)
        {
            Check(JsonUtility.ToJson(c.Player) == Get("GaugePlayer") && c.Settlement != null &&
                c.Settlement.Receipts.Count == SessionState.GetInt(Prefix + "GaugeReceiptCount", 0) &&
                ReceiptSnapshot(c) == Get("GaugeReceipts"),
                "Presentation animation changed the Player or its already-issued XP receipts.");
            CheckSequentialProgress(c);
            CheckSaveUnchanged();
        }

        private static string ReceiptSnapshot(HalfMonthPlanPlayTest c)
        {
            if (c.Settlement == null) return "ABSENT";
            var entries = new List<string>();
            foreach (PlanXpReceipt receipt in c.Settlement.Receipts)
            {
                StatXpChange change = receipt.Change;
                entries.Add(receipt.SlotIndex + ":" + receipt.ActivityId + ":" + receipt.StatId + ":" +
                    receipt.AwardedXp + ":" + change.StatId + ":" + change.BeforeValue + ":" + change.BeforeXp +
                    ":" + change.AfterValue + ":" + change.AfterXp + ":" + change.AwardedXp + ":" + change.DiscardedXp);
            }
            return string.Join("|", entries);
        }

        private static void AdvanceCompactProfile(HalfMonthPlanPlayTest c)
        {
            int profile = SessionState.GetInt(Prefix + "CompactProfile", 0);
            if (profile < 2) { BeginCompactProfile(c, profile + 1); return; }
            SessionState.SetBool(Prefix + "CompactLayoutPass", true);
            SessionState.SetBool(Prefix + "SequentialActivityPass", true);
            Debug.Log("[UDT3] PLAN UI COMPACT LAYOUT PASS | Viewports:1100x799,980x510,800x480" +
                " | Screens:CALENDAR_KINDS_POPUP_RESULTS | Slots:4 | Kinds:8 | TrainingOptions:2" +
                " | RequiredBounds:WITHIN_VIEWPORT | AuthoredDataAndSave:UNCHANGED");
            Debug.Log("[UDT3] PLAN UI SEQUENTIAL ACTIVITY PASS | Viewports:3 | StepsPerPlan:4" +
                " | Awards:8_8_8_0 | ReceiptsAndScenes:ORDERED_ONCE | FutureGrowth:ABSENT" +
                " | Early/Duplicate/WrongSlot/StaleCommands:REJECTED | FinalReview:REQUIRED" +
                " | HomeReentry:SAME_RECEIPTS_SCENE_NO_REPLAY | HiddenNext:REJECTED" +
                " | Date:ADVANCED_ONLY_AFTER_FOUR | LegacySettlementAndCore:FOLLOWING_REGRESSION");
            ShowGameView();
            c.ResetPlan();
            CheckFresh(c);
            AuditControls(c);
            AwaitRedraw(c, EditingRedraw);
        }

        private static string NavigationDraft(HalfMonthPlanPlayTest c)
        {
            var values = new string[c.Plan.SlotCount];
            for (int i = 0; i < values.Length; i++) values[i] = c.Plan.GetSlot(i) ?? "";
            return string.Join("|", values);
        }

        private static string FindUnavailableMode(HalfMonthPlanPlayTest c)
        {
            foreach (PlanActivityMode mode in c.Catalog.Modes)
            {
                bool any = false;
                foreach (PlanActivityCard card in c.Catalog.Cards)
                    if (card.ModeId.Value == mode.ModeId.Value) { any = true; break; }
                if (!any) return mode.ModeId.Value;
            }
            throw new InvalidOperationException("No unconnected activity kind is available for the popup fixture.");
        }

        private static void AuditControls(HalfMonthPlanPlayTest c)
        {
            Check(!c.ConfirmPlan() && !c.Plan.IsConfirmed, "Blank plan confirmed.");
            Check(!c.SelectSlot(-1) && !c.SelectSlot(4) && c.SelectedSlot == 0, "Invalid slot accepted/moved selection.");
            Check(!c.SelectMode("@audit-only/missing") && c.SelectedModeId == "TRAIN_SELF", "Unknown Mode accepted.");
            Check(!c.ChooseActivity("@audit-only/missing") && c.Plan.GetSlot(0) == null, "Unknown Card accepted.");
            Choose(c, 0, Stamina);
            Check(!c.ConfirmPlan() && !c.Plan.IsConfirmed, "Partial plan confirmed.");
            foreach (string mode in new[] { "WORK", "LEARN", "REST_FRIEND", "EXPLORE", "REQUEST_WORK" })
            {
                Check(c.SelectMode(mode), "Unconnected Mode could not be selected: " + mode);
                foreach (var card in c.Catalog.Cards) Check(card.ModeId.Value != mode, "Unapproved child Card in " + mode);
                Check(!c.ChooseActivity(Stamina) && c.Plan.GetSlot(0) == Stamina, "Card from another Mode was accepted.");
            }
            Check(c.SelectMode("REST_HOME") && !c.ChooseActivity(Agility), "Training Card accepted under Rest.");
            Check(c.ClearSelectedSlot() && c.Plan.GetSlot(0) == null, "Clear selected slot failed.");
            Fill(c);
            Choose(c, 1, Agility);
            Check(c.SelectSlot(2) && c.ClearSelectedSlot() && !c.ConfirmPlan(), "Cleared plan confirmed.");
            Choose(c, 2, Stamina);
            Check(c.ConfirmPlan(), "Full plan failed confirmation.");
            Check(c.Plan.TryGetConfirmed(out IReadOnlyList<string> snapshot, out _), "Confirmed snapshot missing.");
            Values(snapshot, Stamina, Agility, Stamina, Rest);
            int selected = c.SelectedSlot;
            CheckPreview(c, 24, 2, "STAT_STAMINA", 16, 12, 0);
            Check(!c.SelectSlot(0) && !c.SelectMode("REST_HOME") && !c.ChooseActivity(Rest) &&
                !c.ClearSelectedSlot() && !c.ConfirmPlan() && c.SelectedSlot == selected,
                "Confirmed Plan accepted an edit or repeated confirmation.");
            c.BeginEdit();
            Check(!c.Plan.IsConfirmed, "BeginEdit failed.");
            Check(!c.TryPreviewGrowth(out _), "Editing retained a stale growth preview.");
            Choose(c, 0, Rest);
            Values(snapshot, Stamina, Agility, Stamina, Rest);
            Check(c.SelectSlot(1) && c.ClearSelectedSlot() && !c.ConfirmPlan(), "Incomplete revised plan confirmed.");
            Choose(c, 1, Stamina);
            Check(c.ConfirmPlan(), "Reconfirmation failed.");
            Check(c.Plan.TryGetConfirmed(out IReadOnlyList<string> revised, out _), "Revised snapshot missing.");
            Values(revised, Rest, Stamina, Stamina, Rest);
            CheckPreview(c, 16, 1, "STAT_STAMINA", 16, 12, 0);
            Values(snapshot, Stamina, Agility, Stamina, Rest);
            c.ResetPlan();
            CheckFresh(c);
            for (int i = 0; i < 4; i++) Choose(c, i, Stamina);
            Check(c.ConfirmPlan(), "Repeated training growth fixture failed.");
            CheckPreview(c, 32, 1, "STAT_STAMINA", 32, 13, 7);
            c.BeginEdit();
            for (int i = 0; i < 4; i++) Choose(c, i, Rest);
            Check(c.ConfirmPlan(), "Rest-only preview fixture failed.");
            Check(c.TryPreviewGrowth(out PlanGrowthPreview restOnly) && restOnly.TotalXp == 0 &&
                restOnly.Stats.Count == 0 && restOnly.Steps.Count == 4, "Rest invented growth.");
            c.ResetPlan();
            Fill(c);
            Check(c.SelectSlot(1) && c.SelectMode("TRAIN_SELF"), "Editing screenshot fixture failed.");
            CheckSaveUnchanged();
            Debug.Log("[UDT3] PLAN PLAY CONTROLS PASS | EightModes:PASS | ThreeCards:PASS | Partial/Invalid:REJECTED" +
                " | Repeat/Replace/Clear/Reconfirm:PASS | ConfirmedEdits:REJECTED | PriorSnapshot:INDEPENDENT | Reset:PASS");
        }

        private static void CheckPreview(HalfMonthPlanPlayTest c, long totalXp, int statCount,
            string statId, long statXp, int value, long remainder)
        {
            Check(c.Plan.TryGetConfirmed(out IReadOnlyList<string> before, out _), "Preview fixture is not confirmed.");
            string data = DataSnapshot(c);
            for (int i = 0; i < 20; i++)
            {
                Check(c.TryPreviewGrowth(out PlanGrowthPreview preview) && preview.TotalXp == totalXp &&
                    preview.Stats.Count == statCount && preview.Steps.Count == before.Count,
                    "Growth preview totals/counts failed or accumulated on repeated reads.");
                bool found = false;
                foreach (StatGrowthPreview stat in preview.Stats)
                {
                    if (stat.StatId != statId) continue;
                    found = true;
                    Check(stat.Growth.TotalXp == statXp && stat.Growth.Value == value &&
                        stat.Growth.XpIntoCurrentValue == remainder, "Growth preview stat/remainder mismatch.");
                }
                Check(found, "Expected growth stat missing.");
            }
            Check(c.Plan.TryGetConfirmed(out IReadOnlyList<string> after, out _) && ReferenceEquals(before, after),
                "Reading growth preview replaced/mutated the confirmed plan.");
            Check(DataSnapshot(c) == data, "Growth preview modified content data.");
            CheckSaveUnchanged();
        }

        private static void Fill(HalfMonthPlanPlayTest c)
        {
            Choose(c, 0, Stamina); Choose(c, 1, Stamina); Choose(c, 2, Agility); Choose(c, 3, Rest);
        }
        private static void Choose(HalfMonthPlanPlayTest c, int slot, string id)
        {
            Check(c.SelectSlot(slot) && c.SelectMode(id == Rest ? "REST_HOME" : "TRAIN_SELF") &&
                c.ChooseActivity(id) && c.Plan.GetSlot(slot) == id && c.SelectedSlot == slot,
                "Card selection failed or auto-advanced at slot " + slot);
        }
        private static void Values(IReadOnlyList<string> actual, params string[] expected)
        {
            Check(actual != null && actual.Count == expected.Length, "Snapshot size mismatch.");
            for (int i = 0; i < expected.Length; i++) Check(actual[i] == expected[i], "Snapshot changed at slot " + i);
        }
        private static void AwaitRedraw(HalfMonthPlanPlayTest c, int stage)
        {
            SessionState.SetInt(Prefix + "DrawBefore", c.DrawCount);
            SessionState.SetInt(Prefix + "FrameBefore", Time.frameCount);
            SessionState.SetBool(Prefix + "OpaqueRedrawPending", true);
            SetStage(stage);
        }
        private static void AfterCapture(HalfMonthPlanPlayTest c, bool editing)
        {
            CheckSaveUnchanged();
            if (editing)
            {
                Check(c.SelectSlot(3) && c.SelectMode("REST_HOME") && c.ConfirmPlan(), "Confirmed screenshot fixture failed.");
                AwaitRedraw(c, ConfirmedRedraw);
            }
            else
            {
                BeginCatalogInvalidation(c);
            }
        }
        private static void BeginCatalogInvalidation(HalfMonthPlanPlayTest c)
        {
            Put("CatalogOriginalPath", AssetDatabase.GetAssetPath(c.Catalog));
            Put("CatalogOriginalJson", EditorJsonUtility.ToJson(c.Catalog));
            Check(Get("CatalogOriginalPath") != "", "Catalog invalidation fixture requires an asset-backed original.");
            ActivityPlanCatalog clone = UnityEngine.Object.Instantiate(c.Catalog);
            clone.hideFlags = HideFlags.HideAndDontSave;
            SetCatalog(c, clone);
            c.ResetPlan();
            Fill(c);
            Check(c.ConfirmPlan(), "Catalog invalidation fixture did not confirm.");
            SerializedObject serialized = new SerializedObject(clone);
            SerializedProperty cards = serialized.FindProperty("cards");
            int index = -1;
            for (int i = 0; i < clone.Cards.Count; i++) if (clone.Cards[i].ActivityId.Value == Rest) index = i;
            Check(cards != null && index >= 0 && !EditorUtility.IsPersistent(clone), "Unsafe catalog mutation fixture.");
            cards.DeleteArrayElementAtIndex(index);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Check(clone.FindCard(Rest) == null, "Memory-only Card removal failed.");
            AwaitRedraw(c, InvalidCatalogRedraw);
        }
        private static void RestoreCatalogAndLeave(HalfMonthPlanPlayTest c)
        {
            c.BeginEdit();
            Check(!c.Plan.IsConfirmed && c.SelectSlot(3) && c.ClearSelectedSlot(), "Invalid confirmation could not be edited.");
            RestoreCatalog(c);
            Check(DataSnapshot(c) == Get("DataSnapshot"), "Catalog/calendar asset changed during invalidation test.");
            Fill(c);
            Check(c.ConfirmPlan() && c.SelectedSlot == 3 && c.SelectedModeId == "REST_HOME",
                "First exit must retain a populated confirmed plan and non-default selection.");
            CheckSaveUnchanged();
            Debug.Log("[UDT3] PLAN PLAY CATALOG REVALIDATION PASS | RemovedCard:REJECTED | ActualOnGUI:RECOVERY_MESSAGE" +
                " | Reedit:PASS | OriginalAsset:UNCHANGED_AND_RESTORED");
            AuditXpControls(c);
        }

        private static void AuditXpControls(HalfMonthPlanPlayTest c)
        {
            string before = JsonUtility.ToJson(c.Player);
            Check(!c.StartNextPlan() && !c.ApplySlotXp(1) && c.Settlement == null &&
                JsonUtility.ToJson(c.Player) == before, "Invalid first slot claimed or changed the plan/player.");
            CheckDate(c, 0, 1, 3, 1);
            Check(c.ApplySlotXp(0), "First mixed-plan XP application failed.");
            CheckProgress(c, "STAT_STAMINA", 11, 0);
            string afterFirst = JsonUtility.ToJson(c.Player);
            Check(!c.ApplySlotXp(0) && !c.ApplySlotXp(2) && c.Settlement.NextSlotIndex == 1 &&
                JsonUtility.ToJson(c.Player) == afterFirst, "Duplicate/skipped slot changed XP or cursor.");
            c.BeginEdit();
            Check(c.Plan.IsConfirmed && !c.SelectSlot(0) && !c.SelectMode("REST_HOME") &&
                !c.ChooseActivity(Rest) && !c.ClearSelectedSlot() && !c.ConfirmPlan() &&
                !c.StartNextPlan() && !c.TryPreviewGrowth(out _), "Started XP plan accepted editing or projected XP twice.");
            Check(c.ApplySlotXp(1) && c.ApplySlotXp(2), "Mixed-plan training XP failed.");
            string beforeRest = JsonUtility.ToJson(c.Player);
            Check(c.ApplySlotXp(3) && c.Settlement.IsComplete && c.Settlement.Receipts.Count == 4 &&
                !c.Settlement.Receipts[3].HasStat && JsonUtility.ToJson(c.Player) == beforeRest,
                "Rest XP0 changed player or did not complete its slot.");
            CheckProgress(c, "STAT_STAMINA", 12, 0);
            CheckProgress(c, "STAT_AGILITY", 11, 0);
            Check(!c.ApplySlotXp(3) && !c.ApplySlotXp(4) && JsonUtility.ToJson(c.Player) == beforeRest,
                "Completed plan awarded XP again.");
            CheckDate(c, 0, 1, 3, 1); // Finishing XP alone never advances the date.
            c.ResetPlan();
            CheckFresh(c);
            for (int i = 0; i < 4; i++) Choose(c, i, Stamina);
            Check(c.ConfirmPlan() && c.ApplySlotXp(0), "Repeated-card XP screenshot fixture failed.");
            SessionState.SetInt(Prefix + "SettlementBefore", c.SettlementDrawCount);
            AwaitRedraw(c, PartialXpRedraw);
        }

        private static void AfterXpCapture(HalfMonthPlanPlayTest c, int stage)
        {
            CheckSaveUnchanged();
            if (stage == PartialXpRedraw)
            {
                for (int i = 1; i < 4; i++) Check(c.ApplySlotXp(i), "Remaining repeated-card XP failed.");
                Check(c.Settlement.IsComplete, "Four-slot XP plan did not complete.");
                CheckProgress(c, "STAT_STAMINA", 13, 7);
                SessionState.SetInt(Prefix + "SettlementBefore", c.SettlementDrawCount);
                AwaitRedraw(c, CompleteXpRedraw);
            }
            else if (stage == CompleteXpRedraw)
            {
                var grownPlayer = c.Player;
                var oldPlan = c.Plan;
                Check(c.StartNextPlan() && ReferenceEquals(grownPlayer, c.Player) && !ReferenceEquals(oldPlan, c.Plan) &&
                    c.Settlement == null && !c.Plan.IsConfirmed, "New plan did not retain Player or clear execution state.");
                CheckDate(c, 1, 1, 3, 2);
                Check(!c.StartNextPlan(oldPlan) && !c.StartNextPlan() && !c.ApplySlotXp(oldPlan, 0) && c.Settlement == null,
                    "A stale/double next-plan or stale XP command changed the new half-month.");
                for (int i = 0; i < 4; i++) Check(c.Plan.GetSlot(i) == null, "New plan retained prior choices.");
                CheckProgress(c, "STAT_STAMINA", 13, 7);
                for (int i = 0; i < 4; i++) Choose(c, i, Stamina);
                Check(c.ConfirmPlan(), "Grown-player next plan confirmation failed.");
                SessionState.SetInt(Prefix + "GrowthBefore", c.GrowthDrawCount);
                AwaitRedraw(c, NextPlanRedraw);
            }
            else
            {
                for (int i = 0; i < 4; i++) Check(c.ApplySlotXp(i), "Second plan XP application failed.");
                CheckProgress(c, "STAT_STAMINA", 16, 10);
                CheckProgress(c, "STAT_AGILITY", 10, 0);
                Check(c.Settlement.IsComplete && c.Player.Gold == 0 && c.Player.Fatigue == 0 && c.Player.EnergyBudgetCurrent == 0,
                    "Second plan incomplete or touched unconnected resources.");
                Check(DataSnapshot(c) == Get("DataSnapshot"), "XP test changed catalog/calendar data.");
                CheckSaveUnchanged();
                Debug.Log("[UDT3] PLAN PLAY XP SETTLEMENT PASS | Mixed:12/0+11/0 | Rest:XP0" +
                    " | RepeatedCards:13/7 | ContinuedPlan:16/10 | Duplicate/Skip:REJECTED | StartedEdits:REJECTED" +
                    " | CurrentPlayerPreview:PASS | Reset:10/0 | Resources/Save:UNCHANGED");
                BeginCalendarBoundaries(c);
            }
        }

        private static void BeginCalendarBoundaries(HalfMonthPlanPlayTest c)
        {
            CheckDate(c, 1, 1, 3, 2);
            HalfMonthPlan marchPlan = c.Plan;
            Check(c.StartNextPlan(marchPlan), "Completed March second half did not advance.");
            CheckDate(c, 2, 1, 4, 1);
            while (c.HalfMonthOffset < 23)
            {
                CompleteRestPlan(c);
                Check(!c.StartNextPlan(marchPlan), "Stale next command advanced a later completed plan.");
                Check(c.StartNextPlan(), "Rest plan did not advance toward the year boundary.");
            }
            CheckDate(c, 23, 1, 2, 2);
            CompleteRestPlan(c);
            Check(!c.IsCalendarComplete, "First year end was treated as the calendar end.");
            AwaitRedraw(c, YearEndRedraw);
        }

        private static void CompleteRestPlan(HalfMonthPlanPlayTest c)
        {
            int offset = c.HalfMonthOffset;
            string before = JsonUtility.ToJson(c.Player);
            Check(!c.Plan.IsConfirmed && c.Settlement == null && !c.StartNextPlan(), "Blank half-month advanced.");
            for (int i = 0; i < c.Plan.SlotCount; i++) Choose(c, i, Rest);
            Check(c.ConfirmPlan() && !c.StartNextPlan(), "Confirmation alone advanced a half-month.");
            for (int i = 0; i < c.Plan.SlotCount; i++)
            {
                Check(!c.StartNextPlan(), "An incomplete XP plan advanced.");
                Check(c.ApplySlotXp(i) && c.HalfMonthOffset == offset, "XP button changed date or failed.");
            }
            Check(c.Settlement.IsComplete && JsonUtility.ToJson(c.Player) == before,
                "Zero-XP calendar fixture changed stats/resources or did not finish.");
        }

        private static void AfterCalendarCapture(HalfMonthPlanPlayTest c, int stage)
        {
            CheckSaveUnchanged();
            if (stage == YearEndRedraw)
            {
                HalfMonthPlan prior = c.Plan;
                Check(c.StartNextPlan(prior), "Year-end plan did not advance.");
                CheckDate(c, 24, 2, 3, 1);
                Check(!c.StartNextPlan(prior) && !c.ApplySlotXp(prior, 0), "Year-change stale command was accepted.");
                AwaitRedraw(c, YearStartRedraw);
            }
            else if (stage == YearStartRedraw)
            {
                while (c.HalfMonthOffset < 119)
                {
                    CompleteRestPlan(c);
                    Check(c.StartNextPlan(), "Calendar stopped before its configured final half-month.");
                }
                CheckDate(c, 119, 5, 2, 2);
                Check(!c.IsCalendarComplete, "Entering the final half-month completed it prematurely.");
                CompleteRestPlan(c);
                Check(c.IsCalendarComplete, "Final XP slot did not mark test calendar completion.");
                var finalPlan = c.Plan;
                var finalSettlement = c.Settlement;
                string finalPlayer = JsonUtility.ToJson(c.Player);
                for (int i = 0; i < 3; i++)
                    Check(!c.StartNextPlan() && !c.ApplySlotXp(3) && ReferenceEquals(finalPlan, c.Plan) &&
                        ReferenceEquals(finalSettlement, c.Settlement) && c.HalfMonthOffset == 119 &&
                        JsonUtility.ToJson(c.Player) == finalPlayer, "End-of-calendar retry changed final state or created a sixth year.");
                Check(!c.SelectSlot(0) && !c.ConfirmPlan(), "Final calendar accepted plan editing.");
                AwaitRedraw(c, CalendarEndRedraw);
            }
            else
            {
                Check(c.CurrentDate.LastActivitySlotNumber == 480 && c.Player.Gold == 0 && c.Player.Fatigue == 0 &&
                    c.Player.EnergyBudgetCurrent == 0, "Final slot numbering or untouched resources failed.");
                Debug.Log("[UDT3] PLAN PLAY CALENDAR PROGRESSION PASS | HalfMonths:120 | Slots:480" +
                    " | MarchHalfAndMonthTransitions:PASS | YearBoundary:23_TO_24 | FinalOffset:119" +
                    " | Incomplete/Duplicate/StaleCommands:REJECTED | Growth:RETAINED | SixthYear:ABSENT" +
                    " | Resources/Core/Save:UNCHANGED | ActualBoundaryUi:RENDERED");
                if (Get("ScreenshotDirectory") != "") Put("Screenshots", "PLAN_XP_NEXT_HALF_YEAR_BOUNDARIES_CALENDAR_END_CAPTURED");
                BeginCoreVisit(c);
            }
        }

        private static void BeginCoreVisit(HalfMonthPlanPlayTest c)
        {
            c.ResetPlan();
            CheckFresh(c);
            LifeCorePlayTest host = c.GetComponent<LifeCorePlayTest>();
            Check(!host.CanEnterCore && !host.TryEnterCore(c.Plan) && host.CoreRunner == null,
                "An empty plan entered Core or created a runner.");
            for (int i = 0; i < 4; i++) Choose(c, i, Stamina);
            Check(c.ConfirmPlan() && !host.TryEnterCore(c.Plan), "Confirmation alone entered Core.");
            for (int i = 0; i < 3; i++) Check(c.ApplySlotXp(i), "Life/Core XP fixture failed.");
            Check(!host.TryEnterCore(c.Plan), "Partial XP settlement entered Core.");
            Check(c.ApplySlotXp(3) && host.CanEnterCore, "Completed plan did not permit a manual test visit.");
            var plan = c.Plan;
            var settlement = c.Settlement;
            string player = JsonUtility.ToJson(c.Player);
            Check(host.TryEnterCore(plan) && host.IsCoreActive && host.CoreRunner.IsMemoryOnly &&
                ReferenceEquals(host.CoreRunState.PlayerState, c.Player), "Manual memory Core entry failed.");
            Check(!host.TryEnterCore(plan) && !host.TryReturnToLife(), "Duplicate entry or premature return was accepted.");
            Check(!c.SelectSlot(0) && !c.SelectMode("REST_HOME") && !c.ChooseActivity(Rest) && !c.ClearSelectedSlot() &&
                !c.ConfirmPlan() && !c.StartNextPlan() && !c.ApplySlotXp(0), "Life mutation accepted during Core.");
            Check(!c.OpenSchedule() && !c.OpenSlotPicker(0) && !c.OpenActivityPopup("TRAIN_SELF") &&
                !c.CancelSchedule() && !c.ExecuteSelectedPlan(), "Life navigation/execution accepted during Core.");
            c.BeginEdit();
            c.ResetPlan();
            Check(ReferenceEquals(plan, c.Plan) && ReferenceEquals(settlement, c.Settlement) && c.Plan.IsConfirmed &&
                JsonUtility.ToJson(c.Player) == player, "A hidden life reset/edit altered the return context.");
            Check(host.CoreRunner.TryAutoBoot() && ReferenceEquals(host.CoreRunState.PlayerState, c.Player) &&
                host.CoreRunner.LastBootMode == CoreEventRunner.BootModeMemoryOnly, "Core auto boot escaped memory mode.");
            Put("LifeVisitPlayer", player);
            Put("LifeVisitPlan", string.Join("|", c.Plan.TryGetConfirmed(out IReadOnlyList<string> ids, out _) ? ids : Array.Empty<string>()));
            AwaitCoreRedraw(c, CoreOpeningRedraw);
        }

        private static void AwaitCoreRedraw(HalfMonthPlanPlayTest c, int stage)
        {
            SessionState.SetInt(Prefix + "CoreDrawBefore", c.GetComponent<LifeCorePlayTest>().CoreUi.DrawCount);
            AwaitRedraw(c, stage);
        }

        private static void FinishDialogue(CoreEventMinimalUiController ui)
        {
            int count = 0;
            while (ui.TryAdvanceDialogueLine()) Check(++count < 100, "Dialogue cursor did not reach the last line.");
            if (ui.TryGetCurrentDialogueState(out _, out _, out int line, out int total, out _, out _))
                Check(line == total - 1, "Core action screenshot is not at the last dialogue line.");
        }

        private static CoreNode CurrentCoreNode(CoreEventRunner runner) => runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);

        private static void AfterCoreCapture(HalfMonthPlanPlayTest c, int stage)
        {
            LifeCorePlayTest host = c.GetComponent<LifeCorePlayTest>();
            CoreEventRunner runner = host.CoreRunner;
            if (stage == CoreOpeningRedraw)
            {
                int steps = 0;
                while (CurrentCoreNode(runner).NodeType.Value != CoreNodeTypeIds.ResponsibilityChoice)
                {
                    Check(++steps < 20, "Responsibility node was not reached.");
                    FinishDialogue(host.CoreUi);
                    Check(runner.AdvanceToNextNode(), "C01 opening did not advance.");
                }
                FinishDialogue(host.CoreUi);
                AwaitCoreRedraw(c, CoreChoiceRedraw);
            }
            else if (stage == CoreChoiceRedraw)
            {
                Check(runner.SelectResponsibilityBranch("A"), "Existing C01 responsibility selection failed.");
                int steps = 0;
                while (CurrentCoreNode(runner).NodeType.Value != CoreNodeTypeIds.StyleChoice)
                {
                    Check(++steps < 20, "Style node was not reached.");
                    FinishDialogue(host.CoreUi);
                    Check(runner.AdvanceToNextNode(), "C01 responsibility path did not advance.");
                }
                FinishDialogue(host.CoreUi);
                Check(runner.SelectStyleOption(true), "Existing C01 Style selection failed.");
                steps = 0;
                while (CurrentCoreNode(runner).NodeType.Value != CoreNodeTypeIds.Complete)
                {
                    Check(++steps < 30, "C01 did not complete.");
                    FinishDialogue(host.CoreUi);
                    bool ok = CoreNodeTypeIds.RequiresStatResolution(CurrentCoreNode(runner).NodeType.Value)
                        ? runner.ContinueCurrentStatGate() : runner.AdvanceToNextNode();
                    Check(ok, "Existing C01 base path did not advance.");
                }
                FinishDialogue(host.CoreUi);
                Check(host.CanReturnToLife && host.CoreRunState.EventStates.IsCompleted("EV_CORE_C01") &&
                    !host.CoreRunState.EventStates.IsCompleted("EV_CORE_C02") &&
                    host.CoreRunState.MemoryState.EventMemoryRecords.Count == 1 &&
                    host.CoreRunState.JobEvidenceState.PrimarySelections.Count == 1 &&
                    host.CoreRunState.StyleState.Observations.Count == 1,
                    "Actual C01 completion/evidence was not produced exactly once.");
                Check(JsonUtility.ToJson(c.Player) == Get("LifeVisitPlayer"), "Core base path lost life growth or changed resources.");
                Put("LifeVisitCompleted", JsonUtility.ToJson(host.CoreRunState));
                AwaitCoreRedraw(c, CoreCompleteRedraw);
            }
            else if (stage == CoreCompleteRedraw)
            {
                Check(host.TryReturnToLife() && !host.IsCoreActive && host.Visit.HasReturned && !host.TryReturnToLife(),
                    "Actual completion did not return once to life.");
                Check(!host.CanEnterCore && !host.TryEnterCore(c.Plan), "Completed Core could be entered again.");
                Check(c.Plan.TryGetConfirmed(out IReadOnlyList<string> ids, out _) && string.Join("|", ids) == Get("LifeVisitPlan") &&
                    c.Settlement.IsComplete && c.Settlement.Receipts.Count == 4 &&
                    JsonUtility.ToJson(host.CoreRunState) == Get("LifeVisitCompleted"), "Return re-created the plan, XP or Core record.");
                AwaitCoreRedraw(c, LifeReturnRedraw);
            }
            else
            {
                Check(c.StartNextPlan(), "Returned life plan could not advance normally.");
                CheckDate(c, 1, 1, 3, 2);
                CheckProgress(c, "STAT_STAMINA", 13, 7);
                Check(!host.CanEnterCore, "Next half-month reset the completed Core visit.");
                for (int i = 0; i < 4; i++) Choose(c, i, Stamina);
                Check(c.ConfirmPlan(), "Post-Core life plan failed confirmation.");
                for (int i = 0; i < 4; i++) Check(c.ApplySlotXp(i), "Post-Core life XP failed.");
                CheckProgress(c, "STAT_STAMINA", 16, 10);
                Check(host.CoreRunState.MemoryState.EventMemoryRecords.Count == 1 &&
                    host.CoreRunState.JobEvidenceState.PrimarySelections.Count == 1 && !host.CanEnterCore,
                    "Post-Core life changed event records or enabled a repeat visit.");
                CheckSaveUnchanged();
                Debug.Log("[UDT3] LIFE CORE PLAY VISIT PASS | Entry:MANUAL_AFTER_XP | Player:SHARED_13/7" +
                    " | Core:C01_ACTUAL_COMPLETE | EventMemory/Job/Style:1/1/1 | Return:SAME_PLAN_DATE" +
                    " | HiddenLifeControls:BLOCKED | RepeatEntry/Return:REJECTED | ContinuedLife:16/10" +
                    " | CoreUi:BOUND_AND_RENDERED | DiskSave:UNCHANGED | C02:UNTOUCHED");
                if (Get("ScreenshotDirectory") != "") Put("Screenshots", "PLAN_CALENDAR_CORE_OPENING_CHOICE_COMPLETE_LIFE_RETURN_CAPTURED");
                SetStage(FirstExit);
                EditorApplication.isPlaying = false;
            }
            CheckSaveUnchanged();
        }

        private static void CheckDate(HalfMonthPlanPlayTest c, int offset, int year, int month, int half)
        {
            LifeCalendarDate date = c.CurrentDate;
            Check(c.HalfMonthOffset == offset && date.HalfMonthOffset == offset && date.Year == year &&
                date.Month == month && date.Half == half && date.FirstActivitySlotNumber == offset * 4 + 1 &&
                date.LastActivitySlotNumber == (offset + 1) * 4, "Plan date or absolute slot range mismatch at " + offset);
        }

        private static void CheckProgress(HalfMonthPlanPlayTest c, string statId, int expectedValue, int expectedXp)
        {
            Check(c.Player.TryGetStatProgress(statId, out int value, out int xp) &&
                value == expectedValue && xp == expectedXp, "Player progress mismatch: " + statId);
        }
        private static void RestoreCatalog(HalfMonthPlanPlayTest c)
        {
            ActivityPlanCatalog original = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(Get("CatalogOriginalPath"));
            Check(original != null && EditorJsonUtility.ToJson(original) == Get("CatalogOriginalJson"),
                "Original catalog asset was altered by the memory-only fixture.");
            ActivityPlanCatalog clone = c.Catalog;
            SetCatalog(c, original);
            c.ResetPlan();
            if (clone != original && !EditorUtility.IsPersistent(clone)) UnityEngine.Object.DestroyImmediate(clone);
            Put("CatalogOriginalPath", "");
        }
        private static void SetCatalog(HalfMonthPlanPlayTest c, ActivityPlanCatalog catalog)
        {
            SerializedObject serialized = new SerializedObject(c);
            serialized.FindProperty("catalog").objectReferenceValue = catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void BeginCapture(string name, int stage)
        {
            Check(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Required screenshot has no graphics device.");
            string directory = Get("ScreenshotDirectory");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, name);
            Put("ScreenshotPath", path);
            Put("PriorStamp", File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "ABSENT");
            SetStage(stage);
            ScreenCapture.CaptureScreenshot(path);
        }
        private static bool ScreenshotReady()
        {
            string path = Get("ScreenshotPath");
            if (!File.Exists(path) || new FileInfo(path).Length < 32 ||
                File.GetLastWriteTimeUtc(path).Ticks.ToString() == Get("PriorStamp")) return false;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 ||
                bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
            for (int i = 0; i < signature.Length; i++) if (bytes[i] != signature[i]) return false;
            Texture2D png = new Texture2D(2, 2);
            try
            {
                if (!ImageConversion.LoadImage(png, bytes)) return false;
                Check(png.width >= 320 && png.height >= 240, "Required screenshot dimensions are too small.");
            }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            Debug.Log("[UDT3] PLAN PLAY SCREENSHOT | " + path);
            return true;
        }

        private static string DataSnapshot(HalfMonthPlanPlayTest c)
        {
            var property = new SerializedObject(c).FindProperty("calendarDefinition");
            Check(property != null && property.objectReferenceValue != null, "Serialized calendarDefinition missing.");
            return EditorJsonUtility.ToJson(c.Catalog) + "|" + EditorJsonUtility.ToJson(property.objectReferenceValue);
        }
        private static string SceneState() => SceneManager.GetActiveScene().path + "|" + SceneManager.GetActiveScene().isDirty;
        private static void CheckEditorRestored()
        {
            Check(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == Bootstrap,
                "Plan menu did not preserve the non-null previous Play start scene.");
            Check(SceneState() == Get("OriginalScene"), "Plan menu changed the original scene or dirty state.");
        }
        private static void CheckSaveUnchanged() => Check(SaveSnapshot() == Get("SaveSnapshot"), "Plan Play changed save existence/bytes.");
        private static string SaveSnapshot()
        {
            string path = RunStateFileStore.GetDebugSavePath();
            return Fingerprint(path) + "|" + Fingerprint(path + ".tmp") + "|" + Fingerprint(path + ".bak");
        }
        private static string Fingerprint(string path)
        {
            if (!File.Exists(path)) return "ABSENT";
            using (SHA256 hash = SHA256.Create()) return Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)));
        }
        private static void ShowGameView(float width = 1100, float height = 820)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Type type = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type, true);
            window.position = new Rect(80, 60, width, height);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++) if (args[i] == name)
            {
                Check(i + 1 < args.Length && !args[i + 1].StartsWith("-"), "Missing value for " + name);
                return args[i + 1];
            }
            return "";
        }
        private static void SetStage(int stage)
        {
            SessionState.SetInt(Prefix + "Stage", stage);
            SessionState.SetFloat(Prefix + "StageStarted", (float)EditorApplication.timeSinceStartup);
        }
        private static double Elapsed() => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStarted", 0);
        private static void CaptureLog(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", message);
        }
        private static void Fail(string message)
        {
            if (Get("Error") == "") Put("Error", message);
            if (Get("CatalogOriginalPath") != "" && EditorApplication.isPlaying)
            {
                HalfMonthPlanPlayTest c = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>();
                if (c != null) try { RestoreCatalog(c); } catch (Exception) { /* Preserve the first audit failure. */ }
            }
            SetStage(FailedExit);
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false;
            else Finish(false);
        }
        private static void Finish(bool passed)
        {
            if (!Active) return;
            passed = passed && Get("Error") == "" && SessionState.GetBool(Prefix + "NavigationPass", false) &&
                SessionState.GetBool(Prefix + "CompactLayoutPass", false) &&
                SessionState.GetBool(Prefix + "GaugeAnimationPass", false) &&
                SessionState.GetBool(Prefix + "SequentialActivityPass", false);
            SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            Application.logMessageReceived -= CaptureLog;
            EditorApplication.delayCall -= EnterPlay;
            EditorSceneManager.playModeStartScene = Get("OriginalStartScene") == "" ? null :
                AssetDatabase.LoadAssetAtPath<SceneAsset>(Get("OriginalStartScene"));
            if (passed) Debug.Log("[UDT3] HALF MONTH PLAN PLAY MODE AUDIT PASS | Entries:2 | Controls:PASS" +
                " | FirstOnGUI:" + SessionState.GetBool(Prefix + "FirstOnGUI", false) +
                " | SecondOnGUI:" + SessionState.GetBool(Prefix + "SecondOnGUI", false) +
                " | Reentry:EMPTY_DEFAULTS_DATE_ZERO | CalendarConfig:UNCHANGED_3/5/4 | CalendarProgression:PASS | CoreRunner/UI:HOSTED_MEMORY_ONLY | LifeCoreVisit:PASS" +
                " | SaveFiles:UNCHANGED | PreviousStartScene:RESTORED | CatalogRevalidation:PASS | GrowthPreview:PASS | XpSettlement:PASS | Navigation:PASS" +
                " | CompactLayout:PASS | GaugeAnimation:PASS | SequentialActivity:PASS" +
                " | Screenshots:" + Get("Screenshots") + " | Errors:0");
            else Debug.LogError("[UDT3] HALF MONTH PLAN PLAY MODE AUDIT FAIL | " + Get("Error"));
            EditorApplication.Exit(passed ? 0 : 1);
        }
        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
