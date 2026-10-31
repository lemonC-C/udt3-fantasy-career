#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class CoreXpLivePlayAudit
    {
        private const string Review = "D:/unity/project/UDT3/Review/core_xp_apply_20261031";
        private const string Key = "UDT3.CoreXpLivePlayAudit.";
        private const string OverrideKey = "UDT3.Audit.SaveFileOverride";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static HalfMonthPlanPlayTest life;
        private static Receipt result;
        private static string error = "", cursor = "", birthdayCursor = "";
        private static string combatStats = "";
        private static string pendingAckEvent = "", pendingAckStats = "";
        private static double pendingAckStarted;
        private static double birthdayReadyAt;
        private static int birthdayDrawAt;
        private static double finalHomeReadyAt = -1;
        private static int finalHomeDrawBaseline = -1;
        private static readonly Dictionary<string, CaptureRequest> captures = new Dictionary<string, CaptureRequest>(StringComparer.Ordinal);
        private static readonly HashSet<string> completed = new HashSet<string>(StringComparer.Ordinal);
        private static readonly HashSet<string> acknowledged = new HashSet<string>(StringComparer.Ordinal);
        private static int Phase { get => SessionState.GetInt(Key + "phase", 0); set => SessionState.SetInt(Key + "phase", value); }
        private static double Started { get => SessionState.GetFloat(Key + "started", 0); set => SessionState.SetFloat(Key + "started", (float)value); }
        private static double Progressed { get => SessionState.GetFloat(Key + "progressed", 0); set => SessionState.SetFloat(Key + "progressed", (float)value); }

        [Serializable] private sealed class CoreResult
        { public string eventId, depth; public int xp, sourceHalfMonth; public bool returned, acknowledged, nineStatEndpointsVerified; }
        private sealed class CaptureRequest
        { public int frame; public double time; public DateTime utc, previousWriteUtc; public CaptureEvidence evidence; }
        [Serializable] private sealed class CaptureEvidence
        {
            public string path, requestedUtc, previousWriteUtc, completedWriteUtc;
            public int requestedFrame, completedFrame;
            public double waitedSeconds;
            public long bytes;
            public bool freshlyWritten;
        }
        [Serializable] private sealed class Receipt
        {
            public string status = "RUNNING", failure = "", startedUtc, finishedUtc, stage, saveFile, runId;
            public int assertions, appliedActivitySlots, firstCombatCount, birthdayLines, diskResumes, endingHalfMonth = -1;
            public bool actualEditorPlay = true, approvedPrologueMemoryFixture, naturalOnboardingFinished;
            public bool firstCombatCompleted, firstCombatXpZero, birthdayCompleted, pendingC02RestartVerified, c04ReturnedHome;
            public string c02GrowthScreenshot = "", finalHomeScreenshot = "";
            public bool finalHomeScheduleVisible, finalHomeMemoryVisible;
            public int finalHomeObservedRepaints;
            public double finalHomeStableSeconds;
            public List<CaptureEvidence> captureEvidence = new List<CaptureEvidence>();
            public string pendingAckEvent = "", nativeContinueCandidates = "", rendererClickedKey = "", lastNativeClickedKey = "";
            public bool rewardCanContinue, rewardScreenTransitioning, rewardLocalBusy, rewardUiActionPending;
            public bool rewardDialogueModal, rewardSaveBlocked, rewardCoreActive, rewardLifeCoreVisitActive;
            public int rewardFrame, rewardDrawCount, nativeContinueCount, nativeContinueInteractable, lastNativeClickFrame;
            public double rewardElapsed, pendingAckAge;
            public List<string> rewardTrace = new List<string>();
            public List<CoreResult> cores = new List<CoreResult>();
            public string scope = "Fresh GUID isolated FullAlpha save. Starts at the actual Life scene with only the approved prologue completion memory supplied as a labelled fixture; it does not claim the prologue UI was played. Drives onboarding, public activity/Core/combat/birthday controls and actual rendered result ACKs through C01-C04. Selects one first-responsibility/left-style/explicit-fallback route per Core; it does not cover all branches. Post-onboarding plans use home rest for a connectivity smoke test, not a growth/economy balance sample or real pointer-input test. No owner save slot, synthetic high stats, fabricated receipt or calendar jump is used.";
        }

        static CoreXpLivePlayAudit()
        {
            if (SessionState.GetBool(Key + "active", false))
            { EditorApplication.update += Tick; Application.logMessageReceived += Log; }
        }
        public static void Execute()
        {
            SessionState.SetBool(Key + "active", false); EditorApplication.update -= Tick;
            result = new Receipt { startedUtc = DateTime.UtcNow.ToString("o") };
            try
            {
                Check(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                    Path.GetFullPath(Application.dataPath).Replace('\\', '/') == "D:/Temp/UDT3TrustQuestAudit_20261020/Assets" &&
                    Application.companyName == "UDT3_AutomatedAudit", "Owned isolated idle batch clone required.");
                Check(SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, "Actual graphical PlayMode is required.");
                result.saveFile = "birthday_integration_audit_" + Guid.NewGuid().ToString("N") + ".json";
                SessionState.SetString(OverrideKey, result.saveFile);
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey, true);
                Check(GameReleaseProfile.SaveFileName == result.saveFile && !DemoExperiencePolicy.Enabled, "FullAlpha audit override unavailable.");
                Check(Path.GetFileName(FlowSceneController.SavePath) == result.saveFile && !File.Exists(FlowSceneController.SavePath), "Fresh unique audit slot required.");
                Directory.CreateDirectory(Review);
                EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life), OpenSceneMode.Single);
                var template = UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
                Check(template.ConfigureInitialIdentity("코어실플레이검수", 5, 31), "Fresh May31 identity fixture failed.");
                var settings = new SerializedObject(template);
                settings.FindProperty("dialogueCharactersPerSecond").floatValue = 100000;
                var timing = settings.FindProperty("transitionSettings"); var end = timing.GetEndProperty(); var item = timing.Copy();
                while (item.NextVisible(true) && !SerializedProperty.EqualContents(item, end))
                    if (item.propertyType == SerializedPropertyType.Float) item.floatValue = 0;
                settings.ApplyModifiedPropertiesWithoutUndo();
                var gameView = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                gameView.position = new Rect(20, 20, 1280, 780); gameView.Show(); gameView.Focus();
                life = null; cursor = birthdayCursor = error = combatStats = pendingAckEvent = pendingAckStats = ""; completed.Clear(); acknowledged.Clear();
                captures.Clear(); finalHomeReadyAt = -1; finalHomeDrawBaseline = -1;
                Started = Progressed = EditorApplication.timeSinceStartup; Phase = 0;
                SessionState.SetBool(Key + "active", true); Write();
                EditorApplication.update += Tick; Application.logMessageReceived += Log;
                EditorSettings.enterPlayModeOptionsEnabled = true;
                EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
                EditorApplication.EnterPlaymode();
            }
            catch (Exception e) { Finish(false, e.ToString()); }
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(Key + "active", false)) return;
            if (result == null) result = JsonUtility.FromJson<Receipt>(SessionState.GetString(Key + "receipt", "{}"));
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if (Phase == 9 && !EditorApplication.isPlayingOrWillChangePlaymode)
                { SessionState.SetBool(Key + "active", false); SessionState.EraseString(OverrideKey); EditorApplication.Exit(result.status == "PASS" ? 0 : 1); return; }
                Check(error == "", "Unexpected Unity error: " + error);
                Check(EditorApplication.timeSinceStartup - Started < 1200, "Live-play deadline: " + result.stage);
                if (!EditorApplication.isPlaying)
                { if (Phase == 1) { Phase = 2; EditorApplication.EnterPlaymode(); } return; }
                var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if (flow == null || !flow.IsReady || flow.ActiveLife == null) return;
                life = flow.ActiveLife; var run = life.LifeRunState; if (run == null) return;
                RefreshRewardDiagnostics();
                Check(Path.GetFileName(life.LifeSavePath) == result.saveFile && Path.GetFileName(FlowSceneController.SavePath) == result.saveFile, "Storage escaped own audit slot.");
                Check(!life.IsSaveBlocked, "Life save/restore blocked: " + life.Feedback);
                Check(run.PlayerState.Birthday == "05-31" && run.PlayerState.PlayerName == "코어실플레이검수", "Fresh identity changed.");
                Check(run.CoreXpRewards.OwnedFullAlphaEnabled, "Live FullAlpha has not enabled Core rewards.");
                result.runId = run.RunId;
                string next = life.HalfMonthOffset + ":" + life.CurrentScreen + ":" + run.CurrentEventId.Value + ":" + run.CurrentNodeId.Value +
                    ":" + life.Settlement?.NextSlotIndex + ":" + run.CombatProgress?.Phase + ":birthday=" + life.BirthdayLineIndex + ":xp=" + life.CoreXpRewardEventId + ":phase=" + Phase;
                if (next != cursor) { cursor = next; Progressed = EditorApplication.timeSinceStartup; result.stage = next; Write(); }
                Check(EditorApplication.timeSinceStartup - Progressed < 65, "Live-play stalled: " + cursor + " | " + life.Feedback);
                Check(pendingAckEvent == "" || EditorApplication.timeSinceStartup - pendingAckStarted < 12,
                    "Native growth ACK click did not commit: " + pendingAckEvent + " | " + result.nativeContinueCandidates +
                    " | CanContinue=" + result.rewardCanContinue + " Busy=" + result.rewardLocalBusy +
                    " Queued=" + result.rewardUiActionPending + " Clicked=" + result.rendererClickedKey + " | " + life.Feedback);
                if (Phase == 2)
                {
                    Check(run.RunId == SessionState.GetString(Key + "run", "") && life.HalfMonthOffset == SessionState.GetInt(Key + "half", -1), "C02 restart lost run or date.");
                    Check(Stats(run.PlayerState) == SessionState.GetString(Key + "stats", "") &&
                        JsonUtility.ToJson(run.CoreXpRewards) == SessionState.GetString(Key + "rewards", ""), "C02 restart replayed or lost XP receipt.");
                    Check(life.HasPendingCoreXpReward && run.CoreXpRewards.PendingPresentation?.EventId == "EV_CORE_C02" &&
                        !run.LifeCoreVisitActive && life.CoreHost?.IsCoreActive != true, "C02 pending result did not restore after actual return.");
                    result.diskResumes++; result.pendingC02RestartVerified = true; Phase = 0; Write();
                }
                if (pendingAckEvent != "" && run.CoreXpRewards.Find(pendingAckEvent)?.FeedbackAcknowledged == true)
                {
                    Check(Stats(run.PlayerState) == pendingAckStats && !life.HasPendingCoreXpReward,
                        "Native growth Continue did not save ACK exactly once.");
                    Check(!life.ContinueCoreXpReward(), "Duplicate growth Continue was accepted.");
                    Check(acknowledged.Add(pendingAckEvent), "Core reward was acknowledged twice.");
                    result.cores.Single(c => c.eventId == pendingAckEvent).acknowledged = true;
                    pendingAckEvent = pendingAckStats = ""; Write();
                }
                if (run.MemoryCards.Entries.Count == 0)
                {
                    var memory = Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent").completionMemory;
                    Check(memory != null && memory.Complete, "Approved prologue memory fixture missing.");
                    Check(run.MemoryCards.TryCapture(MemoryCardLibrary.Find(memory.cardId), memory.routeId, memory.sceneOccurrenceId,
                        memory.completionEvidenceId, out _) == MemoryCaptureResult.Captured, "Approved prologue memory fixture capture failed.");
                    result.approvedPrologueMemoryFixture = true;
                    Check(life.SaveLifeProgress("CORE_XP_LIVE_PROLOGUE_MEMORY_FIXTURE"), "Memory fixture save failed."); return;
                }
                var combat = flow.GetComponentInChildren<DemoCombatFlow>(true);
                foreach (string eventId in new[] { "EV_CORE_C01", "EV_CORE_C02", "EV_CORE_C03", "EV_CORE_C04" })
                    if (run.EventStates.IsCompleted(eventId) && completed.Add(eventId))
                        Check(run.CoreXpRewards.Find(eventId) != null, "Durable Core completion has no XP receipt: " + eventId);
                if (life.IsBirthdayPresentation) { DriveBirthday(); return; }
                if (life.HasPendingCoreXpReward && life.IsCoreXpRewardPresentationReady)
                {
                    Check(combat?.Presenting != true && life.CoreHost?.IsCoreActive != true, "Growth result overlapped Core/combat.");
                    DriveCoreReward(); return;
                }
                foreach (var common in UnityEngine.Object.FindObjectsByType<CommonDialoguePlayback>(FindObjectsSortMode.None))
                    if (common.Active) { DriveSharedSkip(common); return; }
                if (combat != null && combat.Presenting) { DriveCombat(combat); return; }
                if (life.CoreHost?.IsCoreActive == true) { DriveCore(); return; }
                if (run.CombatProgress?.Phase == CombatFlowPhase.Completed && !result.firstCombatCompleted)
                {
                    Check(combatStats != "" && Stats(run.PlayerState) == combatStats, "First mandatory battle changed stat XP.");
                    result.firstCombatCompleted = result.firstCombatXpZero = true; Write();
                }
                var c04 = run.CoreXpRewards.Find("EV_CORE_C04");
                if (c04?.FeedbackAcknowledged == true && !life.HasPendingCoreXpReward && life.HalfMonthOffset > c04.SourceHalfMonth)
                {
                    var homeControls = Controls();
                    result.finalHomeScheduleVisible = homeControls.Any(c => VisibleHomeMenu(c, "스케줄"));
                    result.finalHomeMemoryVisible = homeControls.Any(c => VisibleHomeMenu(c, "기억카드"));
                    bool stableHome = !life.IsScreenTransitioning && life.CurrentScreen == PlanScreen.Home &&
                        life.PresentedHomeHudAlpha >= .99f && life.PresentedLocalBlackAlpha <= .01f &&
                        UnityEngine.Object.FindAnyObjectByType<FlowScreenFade>()?.IsBusy != true &&
                        result.finalHomeScheduleVisible && result.finalHomeMemoryVisible;
                    if (!stableHome)
                    { finalHomeReadyAt = -1; finalHomeDrawBaseline = -1; return; }
                    if (finalHomeReadyAt < 0)
                    { finalHomeReadyAt = EditorApplication.timeSinceStartup; finalHomeDrawBaseline = life.DrawCount; return; }
                    result.finalHomeObservedRepaints = life.DrawCount - finalHomeDrawBaseline;
                    result.finalHomeStableSeconds = EditorApplication.timeSinceStartup - finalHomeReadyAt;
                    if (result.finalHomeObservedRepaints < 2 || result.finalHomeStableSeconds < .5) return;
                    Check(result.cores.Count == 4 && result.cores.All(c => c.returned && c.acknowledged && c.nineStatEndpointsVerified),
                        "Four Core return/ACK/nine-stat rendering observations missing.");
                    Check(result.firstCombatCompleted && result.birthdayCompleted && result.pendingC02RestartVerified, "Combat/birthday/pending reload was skipped.");
                    Check(result.firstCombatCount == 1 && result.firstCombatXpZero && result.naturalOnboardingFinished &&
                        result.approvedPrologueMemoryFixture && result.appliedActivitySlots > 8, "Actual onboarding or single-battle coverage missing.");
                    Check(run.CoreXpRewards.Receipts.Count == 4 && run.CoreXpRewards.Receipts.All(r => r.FeedbackAcknowledged), "Duplicate or unacknowledged reward remains.");
                    result.finalHomeScreenshot = Review + "/live-c04-next-home.png";
                    if (!CaptureReady(result.finalHomeScreenshot)) return;
                    result.c04ReturnedHome = true; result.endingHalfMonth = life.HalfMonthOffset;
                    Finish(true, ""); return;
                }
                if (life.IsScreenTransitioning) return;
                if (life.IsChiefFirstGuidePopupOpen || life.IsChiefFreeGuidePopupOpen) { life.AcknowledgeChiefFirstGuide(); return; }
                if (life.IsChiefOnboardingPending)
                {
                    if (life.ChiefOnboardingNodeId == null) { if (life.OpenChiefOnboardingVisitPicker()) life.StartChiefOnboarding(); }
                    else if (life.IsChiefOnboardingChoosing) life.ChooseChiefOnboarding(0);
                    else life.AdvanceChiefOnboarding(); return;
                }
                if (life.IsMemoryGuidePending)
                {
                    if (life.IsMemoryGuidePopupOpen) life.AcknowledgeMemoryGuide();
                    else if (life.CurrentScreen != PlanScreen.MemoryCards) life.OpenHomePanel(PlanScreen.MemoryCards);
                    else if (!life.IsMemoryGuideAwaitingSave) life.ToggleMemoryCard(run.MemoryCards.Entries[0].CardId);
                    else if (life.SaveMemoryDeck()) life.ReturnHome(); return;
                }
                if (life.HalfMonthOffset >= 2) result.naturalOnboardingFinished = true;
                if (life.IsDemoModalOpen)
                {
                    Set(life, "demoToastStarted", Time.realtimeSinceStartupAsDouble - 6);
                    if ((bool)Get(life, "demoFatigueGuide"))
                    {
                        run.MemoryState.SetGlobalTag(new StableId("TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"), true, out _);
                        Set(life, "demoFatigueGuide", false); Check(life.SaveLifeProgress("CORE_XP_LIVE_FATIGUE_GUIDE_ACK"), "Guide checkpoint failed.");
                    }
                    return;
                }
                if (life.IsDeferredTrustQuestGuidePending)
                { if (life.CurrentScreen == PlanScreen.Home) life.OpenSchedule(); else life.AcknowledgeDeferredQuestGuide(); return; }
                if (life.IsVisitPresentation)
                {
                    var dialogue = life.RoutineDialogue;
                    if (dialogue != null && !dialogue.IsComplete && dialogue.CurrentNode.Kind == "Choice") life.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId);
                    else life.FinishVisitPresentation(); return;
                }
                if (life.Settlement == null) { Plan(); return; }
                if (life.IsActivityDayPresentation) life.CompleteActivityDayPresentation();
                if (life.IsGrowthAnimationPlaying) return;
                if (!life.Settlement.IsComplete)
                { if (life.CanAdvanceActivity) life.AdvanceActivity(); return; }
                if (!life.IsResultReviewComplete) return;
                result.appliedActivitySlots = Math.Max(result.appliedActivitySlots, life.HalfMonthOffset * 4 + life.Settlement.Receipts.Count);
                ClickNative("계속하기");
            }
            catch (Exception e) { Finish(false, e.ToString()); }
        }

        private static void DriveCoreReward()
        {
            if (pendingAckEvent != "") return;
            var run = life.LifeRunState; var receipt = run.CoreXpRewards.PendingPresentation;
            Check(receipt != null && completed.Contains(receipt.EventId), "Growth panel has no completed event.");
            Check(receipt.StatChanges.Count == 9 && receipt.StatChanges.Sum(s => s.AwardedXp) == receipt.TotalXp &&
                (receipt.TotalXp == 18 || receipt.TotalXp == 24 || receipt.TotalXp == 30), "Core receipt totals do not match the approved growth reward.");
            if (life.CoreXpRewardDrawCount == 0 || life.PresentedCoreXpRewardTotalXp != receipt.TotalXp) return;
            life.CompleteCoreXpRewardPresentation();
            if (life.PresentedCoreXpRewardContinueRect.width <= 0) return;
            var row = result.cores.FirstOrDefault(c => c.eventId == receipt.EventId);
            if (row == null)
            {
                row = new CoreResult { eventId = receipt.EventId, depth = receipt.Depth, xp = receipt.TotalXp,
                    sourceHalfMonth = receipt.SourceHalfMonth, returned = true };
                result.cores.Add(row); Write();
            }
            foreach (var change in receipt.StatChanges)
            {
                Check(life.TryGetPresentedCoreXpProgress(change.StatId, out float shown), "Actual Core UI did not render stat " + change.StatId);
                float expected = change.AfterValue + (change.AfterValue == StatGrowthCalculator.MaximumValue ? 0 :
                    (float)change.AfterXp / StatGrowthCalculator.NextXp(change.AfterValue, run.PlayerState.GrowthProfile));
                Check(Mathf.Abs(shown - expected) < .0001f, "Actual Core UI endpoint differs from receipt: " + change.StatId);
            }
            Check(life.PresentedCoreXpRewardDiscardedXp == receipt.StatChanges.Sum(c => c.DiscardedXp), "Actual Core UI cap-loss total differs from receipt.");
            row.nineStatEndpointsVerified = true;
            if (receipt.EventId == "EV_CORE_C02" && !result.pendingC02RestartVerified)
            {
                result.c02GrowthScreenshot = Review + "/live-c02-growth-before-reload.png";
                if (!CaptureReady(result.c02GrowthScreenshot)) return;
                Check(life.SaveLifeProgress("CORE_XP_LIVE_PENDING_C02_RESTART"), "Pending C02 checkpoint failed.");
                SessionState.SetString(Key + "run", run.RunId); SessionState.SetInt(Key + "half", life.HalfMonthOffset);
                SessionState.SetString(Key + "stats", Stats(run.PlayerState));
                SessionState.SetString(Key + "rewards", JsonUtility.ToJson(run.CoreXpRewards));
                Write(); Phase = 1; life = null; EditorApplication.ExitPlaymode(); return;
            }
            string before = Stats(run.PlayerState);
            if (!ClickNative("계속하기")) return;
            // SceneUiRenderer consumes the native click in the next Layout, then
            // the queued owner command runs. Observe its durable result later.
            pendingAckEvent = receipt.EventId; pendingAckStats = before; pendingAckStarted = EditorApplication.timeSinceStartup;
            RefreshRewardDiagnostics(); Write();
        }

        private static void DriveSharedSkip(CommonDialoguePlayback common)
        {
            var reader = DialogueReaderUI.Existing;
            if (reader == null || !ReferenceEquals(Get(reader, "owner"), common) || !(bool)Get(reader, "ready")) return;
            if (!reader.Skipping)
            {
                if (Time.frameCount - (int)Get(reader, "choiceFrame") <= 1) return;
                var button = (UnityEngine.UI.Button)Get(reader, "skipButton");
                if (!button.IsInteractable()) return;
                button.onClick.Invoke(); var confirm = (GameObject)Get(reader, "confirm");
                Check(confirm.activeSelf, "Shared skip confirmation did not open.");
                confirm.GetComponentsInChildren<UnityEngine.UI.Button>(true)[0].onClick.Invoke();
                Check(reader.Skipping, "Shared skip confirmation failed.");
            }
            Set(reader, "nextSkip", -1f);
            reader.GetType().GetMethod("TickAutomaticPlayback", Private).Invoke(reader, new object[] { true });
        }
        private static void DriveCore()
        {
            var host = life.CoreHost; var view = host.ProductionCoreUi;
            if (view == null || view.DrawCount == 0) return;
            var node = host.CoreRunner.CoreEvent.FindNode(life.LifeRunState.CurrentNodeId.Value);
            view.StepTextReveal(100, true);
            if (node.NodeType.Value == CoreNodeTypeIds.Complete)
            { if (host.CoreRunner.UsesDeferredPerformance) view.TryAdvancePresentation(); else ClickNative("계속"); return; }
            if (!view.IsChoicePopupReady) { view.TryAdvancePresentation(); return; }
            if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
            { var choices = host.CoreRunner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value); view.TrySelectResponsibility(choices.Options[0].BranchId); }
            else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) view.TrySelectStyle(true);
            else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value)) view.TryResolveStatGate(false);
        }
        private static void DriveCombat(DemoCombatFlow flow)
        {
            if (combatStats == "") { combatStats = Stats(life.Player); result.firstCombatCount++; Write(); }
            var state = life.LifeRunState.CombatProgress;
            if (flow.EntryNarrationPending) { Set(flow, "revealTime", 1000f); flow.ContinuePresentation(); return; }
            if (state.Phase != CombatFlowPhase.Battle) { Set(flow, "revealTime", 1000f); flow.ContinuePresentation(); return; }
            var battle = flow.Battle; if (battle == null) return;
            if (battle.IsCombatGuideActive) { battle.ContinueCombatGuide(); return; }
            if (battle.ShowingIntro) { battle.StartEncounter(); return; }
            if (battle.IsCombatInputBlocked) return;
            if (battle.ShowingOutcome) { ClickNative("계속"); return; }
            if (battle.ResultPending) { battle.AdvanceTurn(); return; }
            if (battle.ChooseAxis(CombatAxis.Execution)) battle.ConfirmReviewPrimary();
        }
        private static void DriveBirthday()
        {
            if (life.IsBirthdayTransitioning) return;
            if (life.BirthdayLineIndex < 0)
            {
                if (life.IsBirthdayResultAnimationPlaying) return;
                if (life.DismissBirthdayRewards()) { result.birthdayCompleted = true; Write(); }
                return;
            }
            string identity = life.LifeRunState.Birthdays.Active.OccurrenceId + ":" + life.BirthdayLineIndex;
            if (identity != birthdayCursor)
            { birthdayCursor = identity; birthdayReadyAt = EditorApplication.timeSinceStartup + .1; birthdayDrawAt = life.DrawCount; life.RevealBirthdayLine(); return; }
            var reader = Get(life, "birthdayReader") as PrologueScreenView;
            if (reader == null || !reader.TextComplete) { life.RevealBirthdayLine(); return; }
            if (EditorApplication.timeSinceStartup < birthdayReadyAt || life.DrawCount <= birthdayDrawAt) return;
            result.birthdayLines++; life.AdvanceBirthdayLine(); Write();
        }
        private static void Plan()
        {
            if (life.IsChiefGuidedSelectionPending)
            {
                string mode = life.ChiefActiveGuideModeId;
                if (life.CurrentScreen == PlanScreen.Home) { life.OpenSchedule(); return; }
                if (life.CurrentScreen == PlanScreen.Calendar) { life.OpenSlotPicker(life.ChiefGuideSlotIndex); return; }
                if (!life.IsActivityPopupOpen) { life.ChooseActivityKind(mode); return; }
                foreach (var card in life.Catalog.Cards.Where(c => c.ModeId.Value == mode).OrderBy(c => c.ActivityId.Value == "ACT_VISIT_BLACKSMITH" ? 0 : 1))
                    if (life.PickActivityAndReturn(card.ActivityId.Value)) return;
                return;
            }
            if (life.CurrentScreen != PlanScreen.Calendar && !life.IsActivityPopupOpen)
            { if (life.CurrentScreen == PlanScreen.ActivityKinds) life.BackToCalendar(); else life.OpenSchedule(); return; }
            for (int slot = 0; slot < 4; slot++)
            {
                if (life.IsChiefGuidedSlotLocked(slot)) continue;
                Check(life.OpenSlotPicker(slot), "Open activity slot failed: " + life.Feedback);
                string desired = life.HalfMonthOffset < 2 ? new[] { "WORK", "TRAIN_SELF", "VISIT", "REST_HOME" }[slot] : "REST_HOME";
                bool selected = false;
                foreach (string mode in desired == "REST_HOME" ? new[] { "REST_HOME" } : new[] { desired, "TRAIN_SELF", "REST_HOME" })
                {
                    if (!life.ChooseActivityKind(mode)) continue;
                    if (life.CurrentScreen == PlanScreen.Calendar) { selected = true; break; }
                    foreach (var card in life.Catalog.Cards.Where(c => c.ModeId.Value == mode).OrderBy(c => c.ActivityId.Value))
                        if (life.PickActivityAndReturn(card.ActivityId.Value)) { selected = true; break; }
                    if (selected) break;
                    if (life.IsActivityPopupOpen) Check(life.CloseActivityPopup(), "Close unavailable activity list.");
                }
                Check(selected, "No permitted activity selected: " + life.Feedback);
                if (life.HalfMonthOffset >= 2) Check(life.Plan.GetSlot(slot) == "ACT_REST_HOME", "Smoke route must use home rest after onboarding.");
            }
            Check(life.ExecuteSelectedPlan(), "Execute actual plan failed: " + life.Feedback);
        }
        private static SceneUiControl[] Controls() => UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Where(c => c.gameObject.activeInHierarchy && (c.label == null || (c.label.enabled && c.label.canvasRenderer.GetInheritedAlpha() > .01f))).ToArray();
        private static bool VisibleHomeMenu(SceneUiControl control, string text)
        {
            if (control.label == null || control.label.text != text || control.label.canvasRenderer.GetInheritedAlpha() <= .95f) return false;
            var native = control.button != null ? control.button : control.label.GetComponentInParent<UnityEngine.UI.Button>();
            return native != null && native.enabled && native.IsInteractable();
        }
        private static bool ClickNative(string text, string key = null)
        {
            var button = Controls().FirstOrDefault(c => c.button != null && c.label != null && c.label.text == text &&
                c.button.IsInteractable() && (key == null || c.key != null && c.key.Contains(key)));
            if (button == null) return false;
            if (life?.HasPendingCoreXpReward == true)
            { result.lastNativeClickedKey = button.key; result.lastNativeClickFrame = Time.frameCount; }
            button.button.onClick.Invoke(); return true;
        }
        private static void RefreshRewardDiagnostics()
        {
            if (life == null || result == null || !life.HasPendingCoreXpReward && pendingAckEvent == "") return;
            result.pendingAckEvent = pendingAckEvent;
            result.pendingAckAge = pendingAckEvent == "" ? 0 : EditorApplication.timeSinceStartup - pendingAckStarted;
            result.rewardFrame = Time.frameCount;
            result.rewardDrawCount = life.CoreXpRewardDrawCount;
            result.rewardElapsed = (double)Get(life, "coreXpResultElapsed");
            result.rewardCanContinue = (bool)typeof(HalfMonthPlanPlayTest).GetProperty("CanContinueCoreXpReward", Private).GetValue(life);
            result.rewardScreenTransitioning = life.IsScreenTransitioning;
            result.rewardLocalBusy = (bool)Get(life, "localPresentationBusy");
            result.rewardUiActionPending = Get(life, "pendingUiAction") != null;
            result.rewardDialogueModal = DialogueReaderUI.ModalOpen;
            result.rewardSaveBlocked = life.IsSaveBlocked;
            result.rewardCoreActive = life.CoreHost?.IsCoreActive == true;
            result.rewardLifeCoreVisitActive = life.LifeRunState?.LifeCoreVisitActive == true;
            var buttons = Controls().Where(c => c.button != null && c.label != null && c.label.text == "계속하기").ToArray();
            result.nativeContinueCount = buttons.Length;
            result.nativeContinueInteractable = buttons.Count(c => c.button.IsInteractable());
            result.nativeContinueCandidates = string.Join(" | ", buttons.Select(c => c.key + " group=" + c.group +
                " enabled=" + c.button.enabled + " interactable=" + c.button.IsInteractable() +
                " alpha=" + c.label.canvasRenderer.GetInheritedAlpha()));
            result.rendererClickedKey = life.sceneUi == null ? "NO_RENDERER" : (string)Get(life.sceneUi, "clicked") ?? "";
            string trace = "ack=" + pendingAckEvent + ";can=" + result.rewardCanContinue + ";busy=" + result.rewardLocalBusy +
                ";transition=" + result.rewardScreenTransitioning + ";queued=" + result.rewardUiActionPending +
                ";clicked=" + result.rendererClickedKey + ";buttons=" + result.nativeContinueCount + "/" + result.nativeContinueInteractable;
            if (result.rewardTrace.Count == 0 || !result.rewardTrace[result.rewardTrace.Count - 1].EndsWith(trace, StringComparison.Ordinal))
            {
                result.rewardTrace.Add("frame=" + Time.frameCount + " " + trace);
                if (result.rewardTrace.Count > 32) result.rewardTrace.RemoveAt(0);
            }
        }
        private static bool CaptureReady(string path)
        {
            if (!captures.TryGetValue(path, out var capture))
            {
                capture = new CaptureRequest { frame = Time.frameCount, time = EditorApplication.timeSinceStartup,
                    utc = DateTime.UtcNow, previousWriteUtc = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue };
                capture.evidence = new CaptureEvidence { path = path, requestedFrame = capture.frame,
                    requestedUtc = capture.utc.ToString("o"), previousWriteUtc = capture.previousWriteUtc.ToString("o") };
                captures.Add(path, capture); result.captureEvidence.Add(capture.evidence);
                ScreenCapture.CaptureScreenshot(path); Write(); return false;
            }
            if (Time.frameCount < capture.frame + 3 || EditorApplication.timeSinceStartup - capture.time < .3 || !File.Exists(path)) return false;
            var file = new FileInfo(path);
            if (file.Length == 0 || file.LastWriteTimeUtc < capture.utc || file.LastWriteTimeUtc <= capture.previousWriteUtc) return false;
            capture.evidence.completedFrame = Time.frameCount;
            capture.evidence.completedWriteUtc = file.LastWriteTimeUtc.ToString("o");
            capture.evidence.waitedSeconds = EditorApplication.timeSinceStartup - capture.time;
            capture.evidence.bytes = file.Length; capture.evidence.freshlyWritten = true;
            return true;
        }
        private static string Stats(PlayerState player) => string.Join("|", player.Stats.OrderBy(s => s.StatId.Value).Select(s => s.StatId.Value + ":" + s.Value + ":" + s.Xp));
        private static object Get(object target, string name) => target.GetType().GetField(name, Private).GetValue(target);
        private static void Set(object target, string name, object value) => target.GetType().GetField(name, Private).SetValue(target, value);
        private static void Check(bool condition, string reason) { if (result != null) result.assertions++; if (!condition) throw new InvalidOperationException(reason); }
        private static void Log(string message, string trace, LogType type)
        { if (SessionState.GetBool(Key + "active", false) && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && error == "") error = message; }
        private static void Write()
        { string json = JsonUtility.ToJson(result, true); SessionState.SetString(Key + "receipt", json); File.WriteAllText(Review + "/live-play-audit.json", json); }
        private static void Finish(bool passed, string failure)
        {
            if (Phase == 9) return;
            if (result == null) result = new Receipt { startedUtc = DateTime.UtcNow.ToString("o") };
            result.status = passed ? "PASS" : "FAIL"; result.failure = failure; result.finishedUtc = DateTime.UtcNow.ToString("o");
            Directory.CreateDirectory(Review); Write(); Application.logMessageReceived -= Log; Phase = 9;
            if (!passed) Debug.LogError("[UDT3 CoreXP Live] " + failure); else Debug.Log("[UDT3 CoreXP Live] C01-C04/ACK/combat/birthday/reload/home PASS");
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.ExitPlaymode();
            else { SessionState.SetBool(Key + "active", false); SessionState.EraseString(OverrideKey); EditorApplication.Exit(passed ? 0 : 1); }
        }
    }
}
#endif
