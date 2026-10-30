#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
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
    /// <summary>Actual repaint, navigation and screenshots in a disposable project; original saves are restored.</summary>
    [InitializeOnLoad]
    public static class LifePresentationPlayModeAudit
    {
        private const string Prefix = "UDT3.LifePresentationPlayAudit.";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        // Independent approved-v09 oracle: RunSeed 0, occurrence 9/10, skilled pool.
        private const string SkilledStaminaResult = "힘든 동작 뒤에도 자세를 다시 회복하는 시간이 짧아졌다.";
        private static readonly int[] Fatigues = { 0, 30, 60, 79, 80, 100 };
        private static readonly int[] Budgets = { 100, 90, 80, 80, 70, 70 };
        private static readonly int[] Levels = { 0, 1, 2, 2, 3, 3 };
        private static readonly int[] Widths = { 1100, 980, 800 };
        private static readonly int[] Heights = { 799, 510, 480 };
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static int Stage => SessionState.GetInt(Prefix + "Stage", 0);
        private static int Fixture => SessionState.GetInt(Prefix + "Fixture", 0);
        private static int Profile => SessionState.GetInt(Prefix + "Profile", 0);
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStart", 0);
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");

        static LifePresentationPlayModeAudit() { if (Active) Attach(); }

        public static void ExecuteFoundationWithRegression()
        {
            LifeCoreScheduleAudit.ExecuteWithRegression();
            TypographyAudit.Execute();
            FatiguePolicyAudit.Execute();
            ActivityHistoryAudit.Execute();
            ActivityResultAudit.Execute();
            Debug.Log("[UDT3] LIFE PRESENTATION FOUNDATION AUDIT PASS");
        }

        // Invoke with graphics, without -quit and without the memory-only override.
        public static void Execute()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Check(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "C02ResponsibilityConfirm" &&
                Path.GetFileName(persistent) == "C02ResponsibilityConfirm" &&
                Path.GetFileName(Path.GetDirectoryName(persistent)) == "UDT3_AutomatedAudit",
                "Presentation audit requires the disposable isolated audit project.");
            Check(Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeMemoryAudit") < 0,
                "Presentation audit requires real isolated persistence.");
            Check(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null && !Active,
                "Presentation audit requires graphics and no active presentation audit.");
            string directory = Argument("-lifePresentationScreenshotDirectory");
            Check(directory == "" || Path.IsPathRooted(directory), "Presentation screenshot directory must be absolute.");
            CheckVisitPreviewCursor();
            SessionState.SetInt(Prefix + "VisitRestarts", 0);
            SessionState.SetBool(Prefix + "VisitRestartPending", false);
            Put("Error", "");
            Put("CaptureToken", "");
            Put("ScreenshotDirectory", directory == "" ? "" : Path.GetFullPath(directory));
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("DefaultBefore", Fingerprint(RunStateFileStore.GetDebugSavePath()));
            Put("LifeBefore", Fingerprint(LifePath));
            SessionState.SetInt(Prefix + "ScreenshotCount", 0);
            SessionState.SetInt(Prefix + "EntryCount", 0);
            SessionState.SetInt(Prefix + "Fixture", 0);
            SessionState.SetBool(Prefix + "RevealObserved", false);
            SessionState.SetBool(Prefix + "FadeOutObserved", false);
            SessionState.SetInt(Prefix + "QueuedCommitCount", 0);
            for (int i = 0; i < 3; i++) Backup(FileAt(i), i);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 540f);
            Attach();
            try { PrepareFixture(); SetStage(10); EditorApplication.delayCall += EnterPlay; }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlayState; EditorApplication.playModeStateChanged += OnPlayState;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }

        private static void PrepareFixture()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode, "Fixtures must be generated before Play.");
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            string[] schedules = AssetDatabase.FindAssets("t:LifeCoreScheduleDefinition");
            Check(catalog != null && calendarData != null && resources != null && schedules.Length == 1,
                "Presentation fixture requires the existing life content and single schedule asset.");
            LifeCoreScheduleDefinition schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(AssetDatabase.GUIDToAssetPath(schedules[0]));
            LifeCalendar calendar = calendarData.CreateCalendar();
            schedule.Validate(calendar); resources.Validate(catalog);
            Check(schedule.Entries.Count == 1 && schedule.Entries[0].CoreEvent.EventId.Value == "EV_CORE_C01",
                "Presentation fixture requires the scheduled C01.");
            CoreEventDefinition core = schedule.Entries[0].CoreEvent;
            PlayerState player = PlayerState.CreateLifeInitialState(60);
            int fatigue = Fixture < Fatigues.Length ? Fatigues[Fixture] : 0;
            // Isolated initial conditions, before a real progression freezes the new plan's budget.
            JsonUtility.FromJsonOverwrite("{\"fatigue\":" + fatigue + "}", player);
            Func<string, ActivityGrowthInput> growth = id =>
            {
                PlanActivityCard card = catalog.FindCard(id);
                return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
            };
            // Numeric-only test input: production cards currently grant no Gold. Frozen inputs let the
            // real UI exercise all three counters without editing content or inventing an activity ID.
            Func<string, ActivityResourceInput> resourceInput = id => Fixture == Fatigues.Length + 3 && id == Training
                ? new ActivityResourceInput(id, 12, 18, 4) : resources.Resolve(catalog, id);
            var progression = new HalfMonthXpProgression(calendar, player, catalog.IsKnownActivity, growth,
                StatXpOverflowPolicy.RequireDecision, resources.CreatePolicy(), resourceInput);
            if (Fixture == Fatigues.Length)
            {
                int due = calendar.GetOffset(schedule.Entries[0].Year, schedule.Entries[0].Month, schedule.Entries[0].Half);
                for (int date = 0; date <= due; date++)
                {
                    for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                        Check(progression.Plan.TrySetSlot(slot, "ACT_REST_HOME", out _), "Core fixture activity failed.");
                    Check(progression.TryConfirmPlan(out _), "Core fixture confirmation failed.");
                    for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                        Check(progression.TryApplySlot(progression.Plan, slot, out _, out _), "Core fixture receipt failed.");
                    if (date < due) Check(progression.TryStartNextPlan(progression.Plan, out _), "Core fixture date failed.");
                }
            }
            else if (Fixture == Fatigues.Length + 1)
            {
                // Eight real completed training activities become prior-half-month history.
                for (int date = 0; date < 2; date++)
                {
                    for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                        Check(progression.Plan.TrySetSlot(slot, Training, out _), "History fixture training selection failed.");
                    Check(progression.TryConfirmPlan(out _), "History fixture confirmation failed.");
                    for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                        Check(progression.TryApplySlot(progression.Plan, slot, out _, out _), "History fixture activity failed.");
                    Check(progression.TryStartNextPlan(progression.Plan, out _), "History fixture date transition failed.");
                }
                string[] current = { Training, Training, "ACT_TRAIN_SELF_AGILITY_BASIC", "ACT_REST_HOME" };
                for (int slot = 0; slot < current.Length; slot++)
                    Check(progression.Plan.TrySetSlot(slot, current[slot], out _), "History fixture current selection failed.");
                Check(progression.TryConfirmPlan(out _) && progression.TryApplySlot(progression.Plan, 0, out _, out _),
                    "History fixture did not issue the ninth training receipt.");
                Check(progression.TryGetActivityOccurrence(0, out int occurrence, out bool complete) && occurrence == 9 && complete,
                    "History fixture did not retain eight previous training activities.");
            }
            else if (Fixture == Fatigues.Length + 3)
            {
                for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                    Check(progression.Plan.TrySetSlot(slot, Training, out _), "Animation fixture activity selection failed.");
                Check(progression.TryConfirmPlan(out _) && progression.TryApplySlot(progression.Plan, 0, out _, out _),
                    "Animation fixture did not freeze and issue its first resource receipt.");
                Check(player.Gold == 72 && player.EnergyBudgetCurrent == 82 && player.Fatigue == 4,
                    "Animation fixture has unexpected initial resources.");
            }
            LifeProgressState snapshot = progression.CaptureState();
            Check(HalfMonthXpProgression.TryRestore(calendar, player, catalog.IsKnownActivity, growth,
                StatXpOverflowPolicy.RequireDecision, snapshot, resources.CreatePolicy(), id => resources.Resolve(catalog, id),
                out _, out string reason), "Generated presentation fixture is invalid: " + reason);
            RunState state = RunState.CreateDebugInitialState(core.EventId.Value, core.OpeningNodeId.Value, player);
            state.SetLifeProgress(snapshot, progression.HalfMonthOffset, false);
            Check(RunStateFileStore.TrySave(state, LifePath, out long written) && written > 0, "Could not save isolated presentation fixture.");
            Put("FixturePlayer", JsonUtility.ToJson(player));
            Put("FixtureProgress", JsonUtility.ToJson(snapshot));
        }

        private static void EnterPlay()
        {
            if (!Active) return;
            try { ShowGameView(0); HalfMonthPlanPlayTestMenu.StartPlanTest(); }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void OnPlayState(PlayModeStateChange state)
        {
            if (!Active || state != PlayModeStateChange.EnteredPlayMode) return;
            try
            {
                Check(Stage == 10, "Unexpected presentation Play entry.");
                SessionState.SetInt(Prefix + "EntryCount", SessionState.GetInt(Prefix + "EntryCount", 0) + 1);
                SessionState.SetInt(Prefix + "Profile", 0);
                SessionState.SetInt(Prefix + "Phase", 0);
                if (Fixture == 0 && SessionState.GetInt(Prefix + "VisitRestarts", 0) > 0)
                {
                    SessionState.SetInt(Prefix + "Profile", 2);
                    SessionState.SetInt(Prefix + "Phase", 6);
                    ShowGameView(2);
                }
                else ShowGameView(0);
                SetStage(11);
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
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "Presentation Play audit timed out.");
                Check(Get("Error") == "", "Unexpected Unity error: " + Get("Error"));
                if (Stage == 12)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .5) return;
                    Check(Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultBefore"), "Presentation touched the original Core slot.");
                    if (SessionState.GetBool(Prefix + "VisitRestartPending", false))
                    {
                        SessionState.SetBool(Prefix + "VisitRestartPending", false);
                        SetStage(10); EditorApplication.delayCall += EnterPlay; return;
                    }
                    if (Fixture == Fatigues.Length + 3) { Finish(true); return; }
                    SessionState.SetInt(Prefix + "Fixture", Fixture + 1);
                    // The history-resume entry loads the checkpoint written by the real Next action.
                    if (Fixture != Fatigues.Length + 2) PrepareFixture();
                    SetStage(10); EditorApplication.delayCall += EnterPlay; return;
                }
                if (Stage != 11 || !EditorApplication.isPlaying || Elapsed < .35) return;
                HalfMonthPlanPlayTest ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                Check(ui != null && ui.PersistenceEnabled && !ui.IsSaveBlocked && ui.Progression != null && ui.LifeRunState != null &&
                    ui.LifeSavePath == LifePath && ui.UsesLifeResources, "Persistent presentation did not initialize.");
                if (ui.DrawCount == 0) { Check(Elapsed < 15, "Life presentation did not repaint."); return; }
                if (ui.IsVisitPurchaseOpen) { Check(ui.CloseVisitPurchaseMenu(), "Leave optional book shop without purchase failed."); MarkDraw(ui); return; }
                if (Fixture == Fatigues.Length) CheckCore(ui);
                else if (Fixture == Fatigues.Length + 1) CheckHistoryResults(ui);
                else if (Fixture == Fatigues.Length + 2) CheckHistoryResume(ui);
                else if (Fixture == Fatigues.Length + 3) CheckResourceAnimation(ui);
                else CheckLife(ui);
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void CheckLife(HalfMonthPlanPlayTest ui)
        {
            int phase = SessionState.GetInt(Prefix + "Phase", 0);
            if (phase == 0)
            {
                Check(ui.OpenSchedule(), "Calendar did not open.");
                ShowGameView(Profile); MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 1); return;
            }
            if (phase == 2 && ui.DrawCount > SessionState.GetInt(Prefix + "WaitDraw", 0)) ObserveNavigation(ui);
            if (!RepaintReady(ui) || !StablePresentation(ui)) return;
            if (phase == 8)
            {
                if (ui.IsVisitPresentation) return;
                Check(ui.CurrentScreen == PlanScreen.Calendar && ui.HalfMonthOffset == 1,
                    "Last visit must return to the next calendar exactly once.");
                CheckVisitNoEvidence(ui);
                ExitPlay(); return;
            }
            if (phase == 7)
            {
                CheckVisitNoEvidence(ui);
                if (ui.IsGrowthAnimationPlaying) return;
                if (ui.IsVisitPresentation)
                {
                    if (!ui.IsVisitReady) return;
                    bool last = ui.Settlement.IsComplete;
                    Check(ui.FinishVisitPresentation() && !ui.FinishVisitPresentation(), "Visit exit must reject duplicate presses.");
                    if (last) SessionState.SetInt(Prefix + "Phase", 8);
                }
                else
                {
                    Check(ui.Settlement.Receipts.Count == 3 && ui.ResultActivitySlot == 2,
                        "Consecutive visits must lead to the third (rest) activity.");
                    Check(ui.AdvanceActivity(), "Rest must lead to the final visit.");
                }
                MarkDraw(ui); return;
            }
            if (phase == 6)
            {
                if (!ui.IsVisitReady) return;
                Check(ui.CurrentScreen == PlanScreen.Results && ui.Settlement.Receipts.Count == 1 &&
                    !string.IsNullOrEmpty(ui.PresentedActivityResultText), "Visit dialogue result did not render.");
                CheckBounds(ui.LastEssentialUiRects, "visit dialogue");
                Check(ui.IsVisitPresentation && ui.IsVisitReady && ui.LastResourceHeaderRects.Count == 0 &&
                    ui.LastResultPanelRects.Count == 0 && ui.LastActivityMediaRect.width == Screen.width &&
                    ui.LastActivityMediaRect.height == Screen.height, "Visit must use a separate fullscreen background without result panels.");
                CheckVisitNoEvidence(ui);
                int restarts = SessionState.GetInt(Prefix + "VisitRestarts", 0);
                if (restarts > 0)
                    Check(JsonUtility.ToJson(ui.Player) == Get("VisitPlayer") &&
                        JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("VisitProgress") &&
                        ui.PresentedActivityResultText == Get("VisitText") && ui.VisitDialogueLineIndex == 0 &&
                        Fingerprint(LifePath) == Get("VisitDisk"),
                        "Visit restart changed receipt, resources, text or disk state.");
                if (restarts < 2)
                {
                    Put("VisitPlayer", JsonUtility.ToJson(ui.Player));
                    Put("VisitProgress", JsonUtility.ToJson(ui.Progression.CaptureState()));
                    Put("VisitText", ui.PresentedActivityResultText);
                    Put("VisitDisk", Fingerprint(LifePath));
                    if (restarts == 1)
                        Check(ui.FinishVisitPresentation() && !ui.FinishVisitPresentation(), "Pending exit must reject duplicate input.");
                    SessionState.SetInt(Prefix + "VisitRestarts", restarts + 1);
                    SessionState.SetBool(Prefix + "VisitRestartPending", true);
                    ExitPlay(); return;
                }
                if (!CaptureOnce("visit-dialogue-minimum.png")) return;
                Check(ui.FinishVisitPresentation() && !ui.FinishVisitPresentation(), "Visit exit must reject duplicate presses.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 7); return;
            }
            Check(Mathf.Abs(Screen.width - Widths[Profile]) <= 2 && Mathf.Abs(Screen.height - Heights[Profile]) <= 2,
                "Requested viewport was not reached: " + Screen.width + "x" + Screen.height);
            Check(ui.PresentedDateLabel == "1225년 3월" && ui.HalfMonthOffset == 0,
                "Date header must show calendar year/month without first/second-half suffix.");
            Check(JsonUtility.ToJson(ui.Player) == Get("FixturePlayer") && JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FixtureProgress"),
                "Presentation navigation changed resources, XP, date or plan state.");
            Check(ui.Player.Gold == 60 && ui.Player.Fatigue == Fatigues[Fixture] && ui.Player.EnergyBudgetCurrent == Budgets[Fixture] &&
                ui.Progression.ResourceBudgetLimit == Budgets[Fixture] && ui.PresentedNextEnergyBudget == Budgets[Fixture] &&
                ui.PresentedFatigueLevel == Levels[Fixture], "Fatigue status, available energy or next budget is incorrect.");
            CheckPresentedResources(ui, 60, Budgets[Fixture], Fatigues[Fixture]);
            CheckFatigueColor(ui.PresentedFatigueColor, Levels[Fixture]);
            CheckTypography(ui);
            CheckBounds(ui.LastEssentialUiRects, "required UI");
            Check(ui.LastResourceHeaderRects.Count == 3, "Gold/energy/fatigue header requires three visible panels.");
            CheckBounds(ui.LastResourceHeaderRects, "resource header");
            if (phase == 3)
            {
                foreach (int total in new[] { 7, 13, 16 })
                    for (int index = 0; index < total; index++)
                    {
                        Rect cell = HalfMonthPlanPlayTest.ActivityGridCardRect(Screen.width, Screen.height, total, index);
                        Check(cell.xMin >= 19 && cell.xMax <= Screen.width - 19 && cell.yMin >= 77 &&
                            cell.yMax <= Screen.height - 59 && cell.height >= 77,
                            "Expanded activity grid overlaps the header/footer or leaves the viewport.");
                        for (int previous = 0; previous < index; previous++)
                            Check(!cell.Overlaps(HalfMonthPlanPlayTest.ActivityGridCardRect(Screen.width, Screen.height, total, previous)),
                                "Expanded activity cards overlap.");
                    }
                Check(ui.CurrentScreen == PlanScreen.ActivityKinds && ui.IsActivityPopupOpen &&
                    ui.RenderedModeCount == 0 && ui.RenderedPopupActivityCount == 7,
                    "Training must render seven cards as a dedicated screen.");
                Check(ui.ActivityCardTextFits, "Training title/cost/description/lock text exceeds its card.");
                foreach (string reason in new[] { "책 필요 · 《기초 학문 입문서》", "책 필요 · 《관찰 기록법》", "실제 대화 경험 1회 이상 필요" })
                {
                    bool found = false;
                    foreach (string label in ui.LastPageLabels) if (label == reason) found = true;
                    Check(found, "The original v09 lock reason was not rendered: " + reason);
                }
                foreach (string stat in new[] { "체력", "지식", "기민", "재주", "관찰", "공감", "창의" })
                {
                    bool found = false;
                    foreach (string label in ui.LastPageLabels)
                        if (label == stat + " +8XP · 기력18 · 피로+4") found = true;
                    Check(found, "Training resource line is missing: " + stat);
                }
                for (int i = 0; i < 3; i++) CheckSameRect(ui.LastResourceHeaderRects[i], LoadRect(i), i);
                if (!CaptureOnce(CaptureName("training"))) return;
                Check(ui.CloseActivityPopup() && ui.BackToCalendar(), "Training back navigation failed.");
                Check(ui.OpenSlotPicker(0) && ui.OpenActivityPopup("VISIT"), "Visit screen failed to open.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 4);
                return;
            }
            if (phase == 4 || phase == 5)
            {
                int perPage = 16;
                int expected = phase == 4 ? Mathf.Min(13, perPage) : 13 - perPage;
                Check(ui.RenderedPopupActivityCount == expected && ui.ActivityCardTextFits, "Visit cards are clipped or missing.");
                if (!CaptureOnce(CaptureName(phase == 4 ? "visits" : "visits-page2"))) return;
                if (phase == 4 && perPage < 13)
                {
                    typeof(HalfMonthPlanPlayTest).GetField("popupPage", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(ui, 1);
                    MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 5); return;
                }
                Check(ui.CloseActivityPopup() && ui.BackToCalendar(), "Visit back navigation failed.");
                if (Profile == Widths.Length - 1)
                {
                    if (Fixture == 0)
                    {
                        for (int slot = 0; slot < 4; slot++)
                        {
                            Check(ui.OpenSlotPicker(slot), "Visit dialogue fixture slot failed.");
                            if (slot != 2)
                                Check(ui.ChooseActivityKind("VISIT") && ui.PickActivityAndReturn("ACT_VISIT_MERCHANT"), "Visit dialogue fixture selection failed.");
                            else Check(ui.ChooseActivityKind("REST_HOME"), "Visit dialogue rest fixture failed.");
                        }
                        Put("VisitMemory", JsonUtility.ToJson(ui.LifeRunState.MemoryState));
                        Check(ui.ConfirmPlan() && ui.ApplySlotXp(0), "Visit dialogue fixture execution failed.");
                        Check(!ui.FinishVisitPresentation(), "Visit must reject input before the dialogue appears.");
                        MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 6); return;
                    }
                    ExitPlay(); return;
                }
                SessionState.SetInt(Prefix + "Profile", Profile + 1);
                SessionState.SetInt(Prefix + "Phase", 0); return;
            }
            if (phase == 1)
            {
                Check(ui.CurrentScreen == PlanScreen.Calendar && ui.RenderedSlotCount == 4, "Calendar did not render all four activities.");
                CheckCommonFrame(ui, true);
                if (!CaptureOnce(CaptureName("calendar"))) return;
                for (int i = 0; i < 3; i++) SaveRect(i, ui.LastResourceHeaderRects[i]);
                Put("NavigationState", JsonUtility.ToJson(ui.LifeRunState) + JsonUtility.ToJson(ui.Progression.CaptureState()));
                Put("NavigationDisk", Fingerprint(LifePath));
                bool queued = Fixture == 0 && Profile == 0;
                SessionState.SetBool(Prefix + "QueuedNavigation", queued);
                if (queued)
                {
                    MethodInfo queue = typeof(HalfMonthPlanPlayTest).GetMethod("QueueView", BindingFlags.NonPublic | BindingFlags.Instance);
                    Check(queue != null, "The production UI queue is missing.");
                    Action navigation = () =>
                    {
                        SessionState.SetInt(Prefix + "QueuedCommitCount", SessionState.GetInt(Prefix + "QueuedCommitCount", 0) + 1);
                        Check(ui.OpenSlotPicker(0), "Queued calendar activity did not open activity kinds.");
                    };
                    queue.Invoke(ui, new object[] { navigation, true });
                    Check(ui.CurrentScreen == PlanScreen.Calendar && SessionState.GetInt(Prefix + "QueuedCommitCount", 0) == 0,
                        "The production UI queue committed navigation before its fade-out.");
                }
                else Check(ui.OpenSlotPicker(0), "Calendar activity did not open activity kinds.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 2); return;
            }
            Check(ui.CurrentScreen == PlanScreen.ActivityKinds && ui.RenderedModeCount == 8,
                "Activity kinds did not render all eight buttons.");
            CheckKindGrid(ui);
            CheckCommonFrame(ui, false);
            if (SessionState.GetBool(Prefix + "QueuedNavigation", false))
                Check(SessionState.GetInt(Prefix + "QueuedCommitCount", 0) == 1, "Queued navigation must commit exactly once.");
            for (int i = 0; i < 3; i++) CheckSameRect(ui.LastResourceHeaderRects[i], LoadRect(i), i);
            if (!CaptureOnce(CaptureName("kinds"))) return;
            Debug.Log("[UDT3] LIFE PRESENTATION VIEW PASS | Fatigue:" + Fatigues[Fixture] + " | NextEnergy:" + Budgets[Fixture] +
                " | Viewport:" + Screen.width + "x" + Screen.height + " | HeaderPosition:UNCHANGED | Date:1225년 3월 | RequiredRects:INSIDE");
            Check(ui.OpenActivityPopup("TRAIN_SELF"), "Training screen did not open.");
            MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 3);
        }

        private static void CheckCore(HalfMonthPlanPlayTest ui)
        {
            int phase = SessionState.GetInt(Prefix + "Phase", 0);
            if (phase == 0)
            {
                if (!ui.IsResultReviewComplete || !StablePresentation(ui)) return;
                CheckMinimalResultLabels(ui, ui.PresentedActivityResultText, "0 XP", "0 G");
                Check(ui.ContinueAfterResults() && ui.CoreHost.IsCoreActive, "Scheduled story did not open after the final activity review.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 1); return;
            }
            CoreEventMinimalUiController core = ui.CoreHost.CoreUi;
            if (core == null || core.DrawCount == 0 || Time.frameCount < SessionState.GetInt(Prefix + "WaitFrame", 0) + 2) return;
            Check(core.Typography == ui.Typography && ui.Typography.StoryFont ==
                AssetDatabase.LoadAssetAtPath<Font>("Assets/_UDT3/UI/Fonts/학교안심 알림장/Hakgyoansim Allimjang TTF R.ttf"),
                "Core dialogue did not retain the shared project story font.");
            Check(core.TryGetCurrentDialogueState(out _, out _, out _, out int lines, out _, out string text) &&
                lines > 0 && !string.IsNullOrWhiteSpace(text), "C01 opening did not render connected dialogue.");
            Check(ui.LifeRunState.CurrentEventId.Value == "EV_CORE_C01" && ui.LifeRunState.LifeCoreVisitActive,
                "Core screenshot is not the saved scheduled C01 visit.");
            if (!CaptureOnce("07-c01-story-font")) return;
            Debug.Log("[UDT3] LIFE PRESENTATION CORE PASS | C01Opening:RENDERED | SharedStoryFont:Allimjang_R");
            ExitPlay();
        }

        private static void CheckHistoryResults(HalfMonthPlanPlayTest ui)
        {
            int phase = SessionState.GetInt(Prefix + "Phase", 0);
            if (phase == 0)
            {
                ShowGameView(Profile); MarkDraw(ui);
                SessionState.SetInt(Prefix + "Phase", 1); return;
            }
            if (!RepaintReady(ui) || !StablePresentation(ui)) return;
            if (phase == 1)
            {
                CheckHistoryFacts(ui, 9);
                Check(JsonUtility.ToJson(ui.Player) == Get("FixturePlayer") &&
                    JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("FixtureProgress"),
                    "Rendering occurrence9 changed its loaded player, plan or history.");
                if (!CaptureOnce("08-result-nine-" + Widths[Profile] + "x" + Heights[Profile])) return;
                if (Profile < Widths.Length - 1)
                {
                    SessionState.SetInt(Prefix + "Profile", Profile + 1);
                    SessionState.SetInt(Prefix + "Phase", 0); return;
                }
                // Drive the production Next action, including its animation gate and disk checkpoint.
                if (!ui.CanAdvanceActivity) return;
                Put("HistoryController", ui.GetEntityId().ToString());
                Check(ui.AdvanceActivity() && ui.Settlement.NextSlotIndex == 2 && ui.ResultActivitySlot == 1,
                    "Actual result Next did not issue exactly the tenth training receipt.");
                CheckHistoryDisk(ui);
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 2); return;
            }
            CheckHistoryFacts(ui, 10);
            if (!CaptureOnce("08-result-ten-before-restart")) return;
            CheckHistoryDisk(ui);
            Put("HistoryResult", ui.PresentedActivityResultText);
            Put("HistoryDescription", ui.PresentedActivityDescription);
            Put("HistoryPlayer", JsonUtility.ToJson(ui.Player));
            Put("HistoryProgress", JsonUtility.ToJson(ui.Progression.CaptureState()));
            Put("HistoryRun", JsonUtility.ToJson(ui.LifeRunState));
            Debug.Log("[UDT3] ACTIVITY RESULT PLAY CHECK | Occurrence9:THREE_VIEWPORTS | PriorTrainingLedger:8" +
                " | ActualNextOccurrence:10 | MinimalLabelsAndSkilledOriginal:PASS | ResultFont:KERISKEDU_R_13 | DiskCheckpoint:PASS");
            ExitPlay();
        }

        private static void CheckHistoryResume(HalfMonthPlanPlayTest ui)
        {
            int phase = SessionState.GetInt(Prefix + "Phase", 0);
            if (phase == 0)
            {
                Check(ui.GetEntityId().ToString() != Get("HistoryController"), "History restart reused the preceding controller.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 1); return;
            }
            if (!RepaintReady(ui) || !StablePresentation(ui)) return;
            CheckHistoryFacts(ui, 10);
            Check(ui.PresentedActivityResultText == Get("HistoryResult") &&
                ui.PresentedActivityDescription == Get("HistoryDescription") &&
                JsonUtility.ToJson(ui.Player) == Get("HistoryPlayer") &&
                JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("HistoryProgress") &&
                JsonUtility.ToJson(ui.LifeRunState) == Get("HistoryRun"),
                "Play restart changed the tenth result text, XP/resources, receipts or cumulative history.");
            CheckHistoryDisk(ui);
            if (!CaptureOnce("09-result-ten-resumed")) return;
            string before = JsonUtility.ToJson(ui.Player) + JsonUtility.ToJson(ui.Progression.CaptureState());
            Check(!ui.ApplySlotXp(1) &&
                JsonUtility.ToJson(ui.Player) + JsonUtility.ToJson(ui.Progression.CaptureState()) == before,
                "A resumed duplicate command charged or counted the tenth activity again.");
            Debug.Log("[UDT3] ACTIVITY RESULT RESUME PASS | Occurrence:10 | CurrentSlot:1 | SameMinimalResult:PASS" +
                " | PlayerAndFullProgress:UNCHANGED | DuplicateXPResourcesAndHistory:REJECTED");
            ExitPlay();
        }

        private static void CheckHistoryFacts(HalfMonthPlanPlayTest ui, int occurrence)
        {
            Check(Mathf.Abs(Screen.width - Widths[Profile]) <= 2 && Mathf.Abs(Screen.height - Heights[Profile]) <= 2,
                "History result viewport did not reach the requested dimensions.");
            int slot = occurrence - 9;
            Check(ui.CurrentScreen == PlanScreen.Results && ui.HalfMonthOffset == 2 && ui.LifeRunState.RunSeed == 0 &&
                ui.ResultActivitySlot == slot && ui.Settlement != null && ui.Settlement.NextSlotIndex == slot + 1 &&
                !ui.LifeRunState.LifeCoreVisitActive, "Cumulative result opened an unexpected date, receipt or Core.");
            Check(ui.Progression.TryGetActivityOccurrence(slot, out int count, out bool complete) && count == occurrence && complete &&
                ui.Progression.TryGetActivityOccurrence(0, out int firstCount, out bool firstComplete) && firstCount == 9 && firstComplete,
                "Cumulative history lost prior dates or counted later receipts in an earlier result.");
            LifeActivityHistoryState history = ui.Progression.CaptureState().ActivityHistory;
            Check(history != null && history.HistoryKnownFromOffset == 0 && history.Counts.Count == 1 &&
                history.Counts[0].ActivityId == Training && history.Counts[0].Count == 8,
                "The prior-half-month ledger must contain exactly eight completed stamina activities.");
            Check(ui.Player.Gold == 60 && ui.Player.Fatigue == (occurrence == 9 ? 36 : 40) &&
                ui.Player.EnergyBudgetCurrent == (occurrence == 9 ? 72 : 54) && ui.Progression.ResourceBudgetLimit == 90,
                "Cumulative result changed its expected Gold, fatigue or v09 energy cost.");
            Check(ui.Player.TryGetStatProgress("STAT_STAMINA", out int stat, out int xp) &&
                stat == (occurrence == 9 ? 17 : 18) && xp == (occurrence == 9 ? 7 : 4),
                "Cumulative training XP differs from the locked growth arithmetic.");
            Check(ui.PresentedActivityDescription == "" && ui.PresentedActivityResultText == SkilledStaminaResult,
                "Rendered result must keep the approved skilled-pool original and omit the activity description.");
            CheckTypography(ui);
            GUIStyle result = typeof(HalfMonthPlanPlayTest).GetField("centeredSmall", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(ui) as GUIStyle;
            Check(result != null && result.font == ui.Typography.InterfaceFont && result.fontSize == 13 && result.alignment == TextAnchor.MiddleCenter,
                "Result prose must reuse the centered size13 KERISKEDU_R explanation style.");
            CheckMinimalResultLabels(ui, SkilledStaminaResult, "+8 XP", "0 G");
            CheckCommonFrame(ui, false);
            CheckResultLayout(ui);
            CheckBounds(ui.LastEssentialUiRects, "activity result UI");
        }

        private static void CheckMinimalResultLabels(HalfMonthPlanPlayTest ui, string prose, string xp, string gold)
        {
            Check(ui.PresentedActivityDescription == "" && !string.IsNullOrEmpty(prose),
                "The right result panel must retain result prose and omit the activity description.");
            int proseCount = 0, xpCount = 0, goldCount = 0;
            foreach (string label in ui.LastActivityResultLabels)
            {
                if (label == prose) proseCount++;
                else if (label == xp) xpCount++;
                else if (label == gold) goldCount++;
                else Check(false, "The right result panel must contain only prose, XP and Gold: " + label);
            }
            Check(proseCount == 1 && xpCount == 1 && goldCount == 1 && ui.LastActivityResultLabels.Count == 3,
                "The right result panel must show its original result, XP and Gold exactly once without a scene heading or placeholder.");
            foreach (string label in ui.LastPageLabels)
                Check((string.IsNullOrEmpty(ui.Feedback) || label != ui.Feedback) && label.IndexOf("저장", StringComparison.Ordinal) < 0 &&
                    label.IndexOf("Play", StringComparison.Ordinal) < 0 && label.IndexOf("활동을 마쳤", StringComparison.Ordinal) < 0,
                    "A removed bottom save/activity-completion message is still rendered: " + label);
        }

        private static void CheckKindGrid(HalfMonthPlanPlayTest ui)
        {
            IReadOnlyList<Rect> modes = ui.LastActivityModeRects;
            IReadOnlyList<Rect> actions = ui.LastActivityKindActionRects;
            Check(modes.Count == 8 && actions.Count == 2, "Activity kinds requires eight card and two action bounds.");
            CheckBounds(modes, "activity mode grid"); CheckBounds(actions, "activity kind actions");
            for (int i = 0; i < modes.Count; i++)
            {
                Rect rect = modes[i];
                Check(Mathf.Abs(rect.width - modes[0].width) < .5f && Mathf.Abs(rect.height - modes[0].height) < .5f &&
                    Mathf.Abs(rect.y - modes[i < 4 ? 0 : 4].y) < .5f &&
                    Mathf.Abs(rect.x - modes[i % 4].x) < .5f,
                    "Activity kinds must remain four equal columns and two rows in every viewport.");
                if (i % 4 > 0) Check(rect.xMin > modes[i - 1].xMax, "Activity kind columns overlap.");
            }
            Check(modes[4].yMin > modes[0].yMax && actions[0].yMin > modes[4].yMax &&
                Mathf.Abs(actions[0].y - actions[1].y) < .5f && actions[1].xMin > actions[0].xMax &&
                Mathf.Abs(actions[0].width - actions[1].width) < .5f &&
                Mathf.Abs(actions[0].xMin - modes[0].xMin) < .5f && Mathf.Abs(actions[1].xMax - modes[3].xMax) < .5f,
                "Activity kind actions must align with the full grid width without overlapping either row.");
        }

        private static bool StablePresentation(HalfMonthPlanPlayTest ui) => !ui.IsScreenTransitioning &&
            ui.PresentedScreenOpacity >= .999f && Mathf.Abs(ui.PresentedScreenOffsetY) < .025f;

        private static void ObserveNavigation(HalfMonthPlanPlayTest ui)
        {
            Check(JsonUtility.ToJson(ui.LifeRunState) + JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("NavigationState") &&
                Fingerprint(LifePath) == Get("NavigationDisk"), "A screen fade changed XP, resources, receipts, history or disk state.");
            float opacity = ui.PresentedScreenOpacity;
            Check(opacity >= 0 && opacity <= 1 && !float.IsNaN(ui.PresentedScreenOffsetY), "Screen transition has invalid rendered values.");
            if (ui.CurrentScreen == PlanScreen.Calendar && opacity > 0 && opacity < .999f)
            {
                Check(SessionState.GetBool(Prefix + "QueuedNavigation", false) &&
                    SessionState.GetInt(Prefix + "QueuedCommitCount", 0) == 0,
                    "The outgoing page faded after its navigation had already committed.");
                SessionState.SetBool(Prefix + "FadeOutObserved", true);
            }
            if (ui.CurrentScreen == PlanScreen.ActivityKinds && opacity > 0 && opacity < .999f && ui.PresentedScreenOffsetY > .025f)
                SessionState.SetBool(Prefix + "RevealObserved", true);
        }

        private static void CheckCommonFrame(HalfMonthPlanPlayTest ui, bool rememberCalendar)
        {
            Rect frame = ui.LastContentFrameRect;
            CheckBounds(new[] { frame }, "common content frame");
            Check(frame.width <= 676.5f && Mathf.Abs(frame.width / frame.height - 676f / 300f) < .01f &&
                Mathf.Abs(frame.center.x - Screen.width * .5f) < .5f,
                "The three life pages must share a centered, uniformly scaled 676x300 frame.");
            IReadOnlyList<Rect> actions = ui.LastBottomActionRects;
            Check(actions.Count >= 2 && actions.Count <= 4, "The common bottom action row is missing.");
            CheckBounds(actions, "common bottom actions");
            float left = float.MaxValue, right = float.MinValue;
            for (int i = 0; i < actions.Count; i++)
            {
                Check(Mathf.Abs(actions[i].y - actions[0].y) < .5f && Mathf.Abs(actions[i].height - actions[0].height) < .5f,
                    "Common bottom actions must remain in one aligned row.");
                left = Mathf.Min(left, actions[i].xMin); right = Mathf.Max(right, actions[i].xMax);
            }
            Rect band = new Rect(left, actions[0].y, right - left, actions[0].height);
            Check(Mathf.Abs(left - frame.xMin) < .5f && Mathf.Abs(right - frame.xMax) < .5f && Mathf.Abs(band.yMax - frame.yMax) < .5f &&
                Mathf.Abs(band.height / frame.height - 40f / 300f) < .01f,
                "The bottom action row must match the frame width and its scaled 40px height.");
            if (rememberCalendar)
            {
                SaveRect(100 + Profile, frame); SaveRect(200 + Profile, band);
            }
            else
            {
                CheckSameRect(frame, LoadRect(100 + Profile), 100 + Profile);
                CheckSameRect(band, LoadRect(200 + Profile), 200 + Profile);
            }
        }

        private static void CheckResultLayout(HalfMonthPlanPlayTest ui)
        {
            Rect frame = ui.LastContentFrameRect;
            IReadOnlyList<Rect> panels = ui.LastResultPanelRects;
            Check(panels.Count == 2, "The result page requires two panels inside the common frame.");
            CheckBounds(panels, "result panels");
            for (int i = 0; i < panels.Count; i++) CheckContains(frame, panels[i], "result panel");
            Check(panels[0].xMax < panels[1].xMin && Mathf.Abs(panels[0].y - panels[1].y) < .5f &&
                Mathf.Abs(panels[0].height - panels[1].height) < .5f,
                "The result panels must share one row without overlap.");
            Rect media = ui.LastActivityMediaRect;
            CheckBounds(new[] { media }, "result image area");
            CheckContains(panels[1], media, "result image area");
            Check(Mathf.Abs(media.width / media.height - 16f / 9f) < .005f,
                "The actual result image viewport must preserve a 16:9 aspect ratio.");
        }

        private static void CheckContains(Rect outer, Rect inner, string label)
        {
            Check(inner.xMin >= outer.xMin - .5f && inner.yMin >= outer.yMin - .5f &&
                inner.xMax <= outer.xMax + .5f && inner.yMax <= outer.yMax + .5f,
                label + " lies outside its containing panel.");
        }

        private static void CheckResourceAnimation(HalfMonthPlanPlayTest ui)
        {
            int phase = SessionState.GetInt(Prefix + "Phase", 0);
            if (phase == 0)
            {
                if (!ui.CanAdvanceActivity) return;
                Check(ui.ResultActivitySlot == 0 && ui.Player.Gold == 72 && ui.Player.EnergyBudgetCurrent == 82 && ui.Player.Fatigue == 4,
                    "Frozen numeric animation fixture did not restore its first receipt.");
                Check(ui.AdvanceActivity() && ui.ResultActivitySlot == 1 && ui.Settlement.NextSlotIndex == 2,
                    "Animation fixture Next did not settle its second activity.");
                RememberAnimationCheckpoint(ui);
                SessionState.SetFloat(Prefix + "PreviousAnimationProgress", 0);
                SessionState.SetInt(Prefix + "PreviousGold", 72);
                SessionState.SetInt(Prefix + "PreviousEnergy", 82);
                SessionState.SetInt(Prefix + "PreviousFatigue", 4);
                SessionState.SetBool(Prefix + "AnimationMidStarted", false);
                SessionState.SetBool(Prefix + "AnimationMidCaptured", false);
                SessionState.SetBool(Prefix + "ExternalRewardObserved", false);
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 1); return;
            }
            if (!RepaintReady(ui)) return;
            if ((phase == 3 || phase == 4) && !StablePresentation(ui)) return;
            CheckAnimationCheckpoint(ui);
            float progress = ui.PresentedResultAnimationProgress;
            Check(progress >= 0 && progress <= 1, "Presented animation progress left the common 0..1 interval.");
            if (phase == 1)
            {
                Check(ui.Player.Gold == 84 && ui.Player.EnergyBudgetCurrent == 64 && ui.Player.Fatigue == 8,
                    "Resource settlement must already be committed while the header is counting.");
                CheckInterpolated(ui.PresentedGold, 72, 84, progress, "Gold");
                CheckInterpolated(ui.PresentedEnergy, 82, 64, progress, "energy");
                CheckInterpolated(ui.PresentedFatigue, 4, 8, progress, "fatigue");
                Check(ui.TryGetPresentedStatProgress("STAT_STAMINA", out float stat) && Mathf.Abs(stat - (11 + progress)) < .001f,
                    "XP gauge and all resource counters must use the same rendered progress.");
                Check(progress >= SessionState.GetFloat(Prefix + "PreviousAnimationProgress", 0) &&
                    ui.PresentedGold >= SessionState.GetInt(Prefix + "PreviousGold", 72) &&
                    ui.PresentedEnergy <= SessionState.GetInt(Prefix + "PreviousEnergy", 82) &&
                    ui.PresentedFatigue >= SessionState.GetInt(Prefix + "PreviousFatigue", 4),
                    "A resource counter reversed direction during one receipt animation.");
                SessionState.SetFloat(Prefix + "PreviousAnimationProgress", progress);
                SessionState.SetInt(Prefix + "PreviousGold", ui.PresentedGold);
                SessionState.SetInt(Prefix + "PreviousEnergy", ui.PresentedEnergy);
                SessionState.SetInt(Prefix + "PreviousFatigue", ui.PresentedFatigue);
                CheckMinimalResultLabels(ui, ui.PresentedActivityResultText, "+8 XP", "+12 G");
                if (!SessionState.GetBool(Prefix + "AnimationMidStarted", false) && progress > .2f && progress < .8f)
                {
                    Check(ui.PresentedGold > 72 && ui.PresentedGold < 84 && ui.PresentedEnergy < 82 && ui.PresentedEnergy > 64 &&
                        ui.PresentedFatigue > 4 && ui.PresentedFatigue < 8, "All three counters must visibly pass through intermediate values.");
                    SessionState.SetBool(Prefix + "AnimationMidStarted", true);
                }
                if (SessionState.GetBool(Prefix + "AnimationMidStarted", false) && !SessionState.GetBool(Prefix + "AnimationMidCaptured", false))
                {
                    if (!CaptureOnce("10-resource-animation-middle")) return;
                    SessionState.SetBool(Prefix + "AnimationMidCaptured", true);
                }
                if (progress < 1) return;
                Check(SessionState.GetBool(Prefix + "AnimationMidCaptured", false), "No rendered intermediate resource values were observed.");
                CheckPresentedResources(ui, 84, 64, 8);
                if (!CaptureOnce("10-resource-animation-complete")) return;
                Check(ui.CanAdvanceActivity && ui.AdvanceActivity() && ui.ResultActivitySlot == 2,
                    "Could not start the third receipt for the Home-return presentation check.");
                RememberAnimationCheckpoint(ui);
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 2); return;
            }
            if (phase == 2)
            {
                if (progress < .15f) return;
                Check(progress < .9f && ui.IsGrowthAnimationPlaying, "Home-return check missed the active animation.");
                Check(ui.CancelSchedule(), "Could not leave an animating result for Home.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 3); return;
            }
            if (phase == 3)
            {
                Check(ui.CurrentScreen == PlanScreen.Home, "Cancel did not render Home.");
                CheckPresentedResources(ui, 96, 46, 12);
                Check(ui.OpenSchedule(), "Could not reopen the same result from Home.");
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 4); return;
            }
            if (phase == 4)
            {
                Check(ui.CurrentScreen == PlanScreen.Results && progress == 1 && !ui.IsGrowthAnimationPlaying,
                    "Returning from Home must not restart the previous resource animation.");
                CheckPresentedResources(ui, 96, 46, 12);
                if (!CaptureOnce("10-resource-home-return")) return;
                Check(ui.CanAdvanceActivity && ui.AdvanceActivity() && ui.ResultActivitySlot == 3 && ui.Settlement.NextSlotIndex == 4,
                    "Could not finish the isolated plan for the external reward presentation check.");
                RememberAnimationCheckpoint(ui);
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 5); return;
            }
            if (phase == 5)
            {
                if (progress < .1f) return;
                Check(progress < .7f && ui.Player.Gold == 108 && ui.Player.EnergyBudgetCurrent == 28 && ui.Player.Fatigue == 16,
                    "External reward check requires a freshly completed, still-animating final receipt.");
                // A completed plan may receive a later Core reward. This isolated +1 changes only
                // the shared runtime Player and is validated/saved through the production path.
                JsonUtility.FromJsonOverwrite("{\"gold\":109}", ui.Player);
                Check(ui.SaveLifeProgress("PRESENTATION_EXTERNAL_REWARD_FIXTURE"), "Completed-plan external Gold reward did not save.");
                RememberAnimationCheckpoint(ui);
                MarkDraw(ui); SessionState.SetInt(Prefix + "Phase", 6); return;
            }
            Check(phase == 6, "Unexpected animation fixture phase.");
            if (!SessionState.GetBool(Prefix + "ExternalRewardObserved", false))
            {
                Check(progress < 1, "External reward protection was not observed during active receipt animation.");
                SessionState.SetBool(Prefix + "ExternalRewardObserved", true);
            }
            // Only Gold differs from the receipt endpoint: all three counters must show current state.
            CheckPresentedResources(ui, 109, 28, 16);
            if (!CaptureOnce("10-resource-external-reward")) return;
            Debug.Log("[UDT3] LIFE RESOURCE PRESENTATION PASS | GoldEnergyFatigue:MIDDLE_AND_END" +
                " | XpProgress:SHARED | StateAndDisk:SETTLED_BEFORE_ANIMATION_UNCHANGED" +
                " | HomeReturn:NO_REWIND | ExternalReward:CURRENT_VALUES | NumericFixture:ISOLATED");
            ExitPlay();
        }

        private static void RememberAnimationCheckpoint(HalfMonthPlanPlayTest ui)
        {
            CheckHistoryDisk(ui);
            Put("AnimationRun", JsonUtility.ToJson(ui.LifeRunState));
            Put("AnimationProgress", JsonUtility.ToJson(ui.Progression.CaptureState()));
            Put("AnimationDisk", Fingerprint(LifePath));
        }

        private static void CheckAnimationCheckpoint(HalfMonthPlanPlayTest ui)
        {
            Check(JsonUtility.ToJson(ui.LifeRunState) == Get("AnimationRun") &&
                JsonUtility.ToJson(ui.Progression.CaptureState()) == Get("AnimationProgress") &&
                Fingerprint(LifePath) == Get("AnimationDisk"),
                "Rendering, counting resources or switching presentation screens changed a settled state/save.");
        }

        private static void CheckInterpolated(int actual, int before, int after, float progress, string label)
        {
            Check(actual >= Math.Min(before, after) && actual <= Math.Max(before, after) &&
                Math.Abs(actual - (before + (after - before) * (double)progress)) <= .501,
                label + " does not display the shared progress between receipt Before/After.");
        }

        private static void CheckPresentedResources(HalfMonthPlanPlayTest ui, int gold, int energy, int fatigue)
        {
            Check(ui.PresentedGold == gold && ui.PresentedEnergy == energy && ui.PresentedFatigue == fatigue,
                "Presented Gold/energy/fatigue differs from the expected values: " +
                ui.PresentedGold + "/" + ui.PresentedEnergy + "/" + ui.PresentedFatigue + " expected " + gold + "/" + energy + "/" + fatigue);
        }

        private static void CheckHistoryDisk(HalfMonthPlanPlayTest ui)
        {
            Check(RunStateFileStore.TryLoad(LifePath, out RunState saved, out long bytes) && bytes > 0 &&
                saved.SaveVersion == RunState.CurrentSaveVersion && JsonUtility.ToJson(saved) == JsonUtility.ToJson(ui.LifeRunState),
                "Actual activity result checkpoint differs from the live unified RunState.");
        }

        private static void CheckTypography(HalfMonthPlanPlayTest ui)
        {
            GameTypography typography = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
            Check(ui.Typography == typography && typography.TitleFont ==
                AssetDatabase.LoadAssetAtPath<Font>("Assets/_UDT3/UI/Fonts/케리스 케듀체/KERISKEDU_B.ttf") &&
                typography.InterfaceFont == AssetDatabase.LoadAssetAtPath<Font>("Assets/_UDT3/UI/Fonts/케리스 케듀체/KERISKEDU_R.ttf"),
                "Presentation does not reference the supplied title/interface font assets.");
            foreach (string name in new[] { "title", "body", "button" })
            {
                FieldInfo field = typeof(HalfMonthPlanPlayTest).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
                GUIStyle style = field?.GetValue(ui) as GUIStyle;
                Check(style != null && style.font == (name == "title" ? typography.TitleFont : typography.InterfaceFont),
                    "The rendered " + name + " style does not use its project font.");
            }
        }
        private static void CheckFatigueColor(Color color, int level)
        {
            Color.RGBToHSV(color, out float hue, out float saturation, out float value);
            bool correctHue = level == 0 ? hue > .20f && hue < .48f : level == 1 ? hue >= .105f && hue <= .19f :
                level == 2 ? hue > .035f && hue < .105f : hue < .035f || hue > .96f;
            Check(correctHue && saturation > .2f && value > .2f && color.a > .95f,
                "Fatigue color is not green/yellow/orange/red at level " + level + ": " + color);
        }
        private static void CheckBounds(IReadOnlyList<Rect> rects, string label)
        {
            Check(rects != null && rects.Count > 0, "Missing " + label + " repaint bounds.");
            for (int i = 0; i < rects.Count; i++)
            {
                Rect rect = rects[i];
                Check(!float.IsNaN(rect.x) && !float.IsNaN(rect.y) && rect.width > 0 && rect.height > 0 &&
                    rect.xMin >= -.5f && rect.yMin >= -.5f && rect.xMax <= Screen.width + .5f && rect.yMax <= Screen.height + .5f,
                    label + " falls outside viewport: " + rect + " in " + Screen.width + "x" + Screen.height);
            }
        }
        private static void SaveRect(int index, Rect rect)
        {
            SessionState.SetFloat(Prefix + "Rect" + index + "X", rect.x); SessionState.SetFloat(Prefix + "Rect" + index + "Y", rect.y);
            SessionState.SetFloat(Prefix + "Rect" + index + "W", rect.width); SessionState.SetFloat(Prefix + "Rect" + index + "H", rect.height);
        }
        private static Rect LoadRect(int index) => new Rect(SessionState.GetFloat(Prefix + "Rect" + index + "X", 0),
            SessionState.GetFloat(Prefix + "Rect" + index + "Y", 0), SessionState.GetFloat(Prefix + "Rect" + index + "W", 0),
            SessionState.GetFloat(Prefix + "Rect" + index + "H", 0));
        private static void CheckSameRect(Rect actual, Rect before, int index)
        { Check(Mathf.Abs(actual.x - before.x) < .5f && Mathf.Abs(actual.y - before.y) < .5f &&
            Mathf.Abs(actual.width - before.width) < .5f && Mathf.Abs(actual.height - before.height) < .5f,
            "Resource header moved between calendar and activity kinds: panel " + index); }
        private static void MarkDraw(HalfMonthPlanPlayTest ui)
        { SessionState.SetInt(Prefix + "WaitDraw", ui.DrawCount); SessionState.SetInt(Prefix + "WaitFrame", Time.frameCount); }
        private static bool RepaintReady(HalfMonthPlanPlayTest ui)
        {
            // GameView resize is asynchronous; a repaint can still belong to the old viewport.
            if (Mathf.Abs(Screen.width - Widths[Profile]) > 2 || Mathf.Abs(Screen.height - Heights[Profile]) > 2)
            {
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "ViewportDeadline", 0),
                    "Requested viewport resize timed out.");
                return false;
            }
            return ui.DrawCount > SessionState.GetInt(Prefix + "WaitDraw", 0) && Time.frameCount >= SessionState.GetInt(Prefix + "WaitFrame", 0) + 2;
        }
        private static string CaptureName(string screen) => "fatigue-" + Fatigues[Fixture].ToString("D3") + "-" + Widths[Profile] + "x" + Heights[Profile] + "-" + screen;
        private static void ShowGameView(int profile)
        {
            SessionState.SetFloat(Prefix + "ViewportDeadline", (float)EditorApplication.timeSinceStartup + 10);
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type);
            window.position = new Rect(80, 60, Widths[profile], Heights[profile] + 21);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("ScreenshotDirectory") == "") return true;
            string token = Get("CaptureToken");
            if (token == name && SessionState.GetBool(Prefix + "CaptureDone", false)) return true;
            string path = Path.Combine(Get("ScreenshotDirectory"), name + ".png");
            if (token != name)
            {
                Directory.CreateDirectory(Get("ScreenshotDirectory"));
                Put("CaptureToken", name); SessionState.SetBool(Prefix + "CaptureDone", false);
                Put("CaptureStamp", File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "ABSENT");
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup);
                ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Screenshot timed out: " + name);
            if (!File.Exists(path) || File.GetLastWriteTimeUtc(path).Ticks.ToString() == Get("CaptureStamp")) return false;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 ||
                bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Texture2D png = new Texture2D(2, 2);
            try
            {
                Check(ImageConversion.LoadImage(png, bytes) && png.width == Screen.width && png.height == Screen.height,
                    "Screenshot dimensions do not match the rendered viewport: " + name);
                Color32[] pixels = png.GetPixels32();
                int min = 765, max = 0;
                for (int i = 0; i < pixels.Length; i += Math.Max(1, pixels.Length / 5000))
                { int sum = pixels[i].r + pixels[i].g + pixels[i].b; min = Math.Min(min, sum); max = Math.Max(max, sum); }
                Check(max - min > 60, "Rendered screenshot is blank or nearly uniform: " + name);
            }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "CaptureDone", true);
            SessionState.SetInt(Prefix + "ScreenshotCount", SessionState.GetInt(Prefix + "ScreenshotCount", 0) + 1);
            Debug.Log("[UDT3] LIFE PRESENTATION SCREENSHOT | " + path); return true;
        }

        private static void ExitPlay() { SetStage(12); EditorApplication.isPlaying = false; }
        private static void SetStage(int value) { SessionState.SetInt(Prefix + "Stage", value); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static void CaptureLog(string message, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", message); }
        private static void Fail(string reason)
        { if (Get("Error") == "") Put("Error", reason); SetStage(99); if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false; }
        private static void Finish(bool success)
        {
            string error = Get("Error");
            SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlayState; Application.logMessageReceived -= CaptureLog;
            try
            {
                for (int i = 0; i < 3; i++) RestoreBackup(FileAt(i), i);
                string scene = Get("OriginalStartScene");
                EditorSceneManager.playModeStartScene = scene == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
                Check(Fingerprint(LifePath) == Get("LifeBefore") && Fingerprint(RunStateFileStore.GetDebugSavePath()) == Get("DefaultBefore"),
                    "Presentation audit did not restore isolated saves exactly.");
                Check(!success || SessionState.GetInt(Prefix + "EntryCount", 0) == Fatigues.Length + 6, "Missing presentation Play entries.");
                Check(!success || Get("ScreenshotDirectory") == "" || SessionState.GetInt(Prefix + "ScreenshotCount", 0) == 83,
                    "Missing required presentation screenshots.");
                Check(!success || (SessionState.GetBool(Prefix + "FadeOutObserved", false) &&
                    SessionState.GetBool(Prefix + "RevealObserved", false) && SessionState.GetInt(Prefix + "QueuedCommitCount", 0) == 1),
                    "The actual screen fade-out/reveal and single navigation commit were not observed.");
            }
            catch (Exception exception) { success = false; error += " | Cleanup: " + exception.Message; }
            if (success) Debug.Log("[UDT3] LIFE PRESENTATION PLAY AUDIT PASS | PlayEntries:12 | VisitRestarts:2 | PreviewEvidence:NONE | Viewports:3 | FatigueCases:6" +
                " | CalendarToKinds:STABLE | KindGrid:4x2 | Date:MONTH_ONLY | RequiredRects:INSIDE | Fonts:B/R/Story | C01:RENDERED" +
                " | CommonFrameAndActions:ALIGNED | Media:16x9 | ScreenFadeAndRise:PASS | ResultProseXpGoldOnly:PASS" +
                " | MinimalActivityResult9To10:PASS | ResultSaveResume:UNCHANGED | ResourceAnimation:PASS | Saves:RESTORED");
            else Debug.LogError("[UDT3] LIFE PRESENTATION PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static void CheckVisitNoEvidence(HalfMonthPlanPlayTest ui)
        {
            Check(JsonUtility.ToJson(ui.LifeRunState.MemoryState) == Get("VisitMemory") &&
                !ui.LifeRunState.MemoryState.ContainsGlobalTag("TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED") &&
                !ui.IsActivityAvailable("ACT_TRAIN_SELF_EMPATHY_BASIC"),
                "Visit preview must not record conversation evidence or unlock empathy training.");
        }

        private static void CheckVisitPreviewCursor()
        {
            // Use existing authored lines; no test dialogue is imported into production content.
            var data = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            string text = data.FindCard(Training).Description;
            var source = new[] { text, text };
            var cursor = new VisitDialoguePreview(source);
            source[0] = "";
            Check(cursor.CurrentText == text && cursor.LineCount == 2 && !cursor.TryClose() &&
                cursor.TryAdvance() && !cursor.TryAdvance() && cursor.LineIndex == 1 &&
                cursor.TryClose() && !cursor.TryClose() && !cursor.TryAdvance(),
                "Preview cursor must freeze its text, require all lines and reject duplicate close.");
            var empty = new VisitDialoguePreview(Array.Empty<string>());
            Check(empty.CurrentText == "" && !empty.TryAdvance() && empty.TryClose(), "Empty preview must be safely closable.");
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
            bool exists = File.Exists(path); SessionState.SetBool(Prefix + "BackupExists" + index, exists);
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
        private static void Check(bool value, string reason) { if (!value) throw new InvalidOperationException(reason); }
    }
}
#endif
