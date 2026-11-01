using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    // Presentation navigation only; these values are not saved content IDs.
    public enum PlanScreen { Home, Calendar, ActivityKinds, Results, Stats, Items, Relations, MemoryCards, Quests, Exploration, TrustHandover }

    /// <summary>Life plan presentation with optional unified RunState persistence and Core visits.</summary>
    public sealed partial class HalfMonthPlanPlayTest : MonoBehaviour
    {
        [SerializeField] private ActivityPlanCatalog catalog;
        [SerializeField] private LifeCalendarDefinition calendarDefinition;
        [SerializeField] private bool persistLifeProgress;
        [SerializeField] private string lifeSaveFileName = "life_slot0.json";
        [SerializeField] private int startingGold = 60;
        [SerializeField] private string initialPlayerName = "";
        [SerializeField] private int initialBirthMonth = 1, initialBirthDay = 1;
        [SerializeField] private LifeResourceDefinition resourceDefinition;
        [SerializeField] private GameTypography typography;
        [SerializeField] private Texture2D backgroundImage;
        [NonSerialized] private LifeResourcePolicy configuredResources;
        [NonSerialized] private RunState lifeRunState;
        [NonSerialized] private bool saveBlocked, loadBlocked;
        private string persistenceError;
        public bool PersistenceEnabled => persistLifeProgress &&
            Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeMemoryAudit") < 0;
        public RunState LifeRunState => lifeRunState;
        public void ConfigureFlowStorage()
        {
            if(gameObject.activeInHierarchy)throw new InvalidOperationException("생활 활성화 전에 저장 프로필을 설정해야 합니다.");
            lifeSaveFileName=GameReleaseProfile.SaveFileName;
        }
        public bool IsSaveBlocked => saveBlocked || loadBlocked;
        public void BlockLifeRestore(string reason)
        {
            loadBlocked = true;
            persistenceError = reason;
            enabled = true;
        }
        public string LifeSavePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(lifeSaveFileName) ||
                    System.IO.Path.GetFileName(lifeSaveFileName) != lifeSaveFileName ||
                    !lifeSaveFileName.EndsWith(".json", StringComparison.Ordinal))
                    throw new InvalidOperationException("생활 테스트 저장 파일 이름이 올바르지 않습니다.");
                return System.IO.Path.Combine(Application.persistentDataPath,
                    RunStateFileStore.DebugFolderName, lifeSaveFileName);
            }
        }
        private HalfMonthXpProgression progression;
        private HalfMonthPlan plan => progression?.Plan;
        private LifeCalendar calendar => progression?.Calendar;
        private PlayerState player => progression?.Player;
        private PlanXpSettlement settlement => progression?.Settlement;
        [NonSerialized] private bool suspendedForCore;
        private bool confirmationContentWasInvalid;
        private int selectedSlot;
        private string selectedModeId;
        private string feedback;
        private Action pendingUiAction;
        [SerializeField] private bool useHomeHub;
        private PlanScreen currentScreen = PlanScreen.Calendar;
        private bool activityPopupOpen;
        private Font koreanFont;
        private Texture2D pageTexture, panelTexture, hoverTexture, tealTexture;
        private GUIStyle title, section, body, small, card, button, primaryButton;

        public ActivityPlanCatalog Catalog => catalog;
        public GameTypography Typography => typography;
        public HalfMonthPlan Plan => plan;
        public LifeCalendar Calendar => calendar;
        public PlayerState Player => player;
        public PlanXpSettlement Settlement => settlement;
        public HalfMonthXpProgression Progression => progression;
        public LifeCorePlayTest CoreHost => GetComponent<LifeCorePlayTest>();
        public LifeCalendarDate CurrentDate => progression == null ? default : progression.CurrentDate;
        public int HalfMonthOffset => progression == null ? 0 : progression.HalfMonthOffset;
        public bool IsCalendarComplete => progression != null && progression.IsComplete;
        public bool UsesLifeResources => progression != null && progression.ResourceMode == LifeResourceMode.Resources;
        public int SelectedSlot => selectedSlot;
        public string SelectedModeId => selectedModeId;
        public int DrawCount { get; private set; }
        public int GrowthDrawCount { get; private set; }
        public int SettlementDrawCount { get; private set; }
        public string Feedback => feedback;
        public PlanScreen CurrentScreen => currentScreen;
        public bool IsActivityPopupOpen => activityPopupOpen;
        public bool CanExecutePlan
        {
            get
            {
                if (!CanEdit() || activityPopupOpen || currentScreen != PlanScreen.Calendar || catalog == null)
                    return false;
                try
                {
                    catalog.Validate();
                    for (int i = 0; i < plan.SlotCount; i++)
                        if (!catalog.IsKnownActivity(plan.GetSlot(i))) return false;
                    if (UsesLifeResources && !progression.TryPreviewResourcePlan(out _, out _)) return false;
                    return true;
                }
                catch (ArgumentException) { return false; }
                catch (InvalidOperationException) { return false; }
            }
        }

        private void Awake() => InitializeSafely();

        private void Start()
        {
            if (PersistenceEnabled && !IsSaveBlocked && lifeRunState != null &&
                lifeRunState.LifeCoreVisitActive && (CoreHost == null || !CoreHost.RestorePersistedVisit()))
            {
                loadBlocked = true;
                persistenceError = "저장된 사건을 복원하지 못했습니다. 저장 파일은 유지됩니다.";
            }
        }

        private void OnEnable()
        {
            // A script reload can restore this component without Awake, while losing these plain C# objects.
            if (!loadBlocked && (plan == null || calendar == null || player == null)) InitializeSafely();
        }

        private void InitializeSafely()
        {
            try
            {
                suspendedForCore = false;
                saveBlocked = loadBlocked = false;
                lifeRunState = null;
                ResetChiefOnboardingCursor();
                routineDialogue = null;
                routineDefinitions = null;
                visitPrelude = null;
                visitPreludes = null;
                configuredResources = null;
                if (PersistenceEnabled && System.IO.File.Exists(LifeSavePath))
                {
                    ValidateCatalogForPlan();
                    if (calendarDefinition == null) throw new InvalidOperationException("달력 데이터가 없습니다.");
                    if (!RunStateFileStore.TryLoad(LifeSavePath, out RunState loaded, out _) ||
                        loaded.LifeProgress == null || loaded.HalfMonthIndex != loaded.LifeProgress.HalfMonthOffset)
                        throw new InvalidOperationException("생활 저장 상태가 올바르지 않습니다. 원본은 덮어쓰지 않습니다.");
                    if(!BirthdayService.ValidateCalendarBinding(loaded,calendarDefinition.CreateCalendar(),out string birthdayReason))
                        throw new InvalidOperationException("생일 달력 복원 실패: "+birthdayReason);
                    if (GameReleaseProfile.IsFullAlpha && loaded.ProgressionProfile.UsesCurrentCurriculum &&
                        !CoreXpRewardService.TryEnableOwnedFullAlpha(loaded, out string coreXpReason))
                        throw new InvalidOperationException("성장 보상 복원 실패: " + coreXpReason);
                    if (!TryRestoreProgress(calendarDefinition.CreateCalendar(), loaded.PlayerState,
                        loaded.LifeProgress, out HalfMonthXpProgression restored, out string reason,
                        LifeResourceCheckpoint.AllowsCoreResourceChanges(loaded, loaded.LifeProgress), loaded))
                        throw new InvalidOperationException("생활 저장 복원 실패: " + reason);
                    if (CoreHost == null || !CoreHost.TryPrepareSavedState(loaded, out reason))
                        throw new InvalidOperationException("사건 저장 상태를 확인할 수 없습니다: " + reason);
                    CoreHost.PrepareCalendar(loaded, calendarDefinition.CreateCalendar(), false);
                    progression = restored;
                    lifeRunState = loaded;
                    saveBlocked = loadBlocked = false;
                    ResetEditingUi();
                    if (plan.IsConfirmed || settlement != null) ShowScreen(PlanScreen.Results);
                    ObserveResults();
                    if(automaticSelectionNeedsCheckpoint && !SaveLifeProgress("ROUTINE_AUTOMATIC_SELECTED"))return;
                    feedback = "저장한 날짜와 활동부터 이어갑니다.";
                    if(!RestoreChiefOnboardingFamiliarity())return;
                    RestoreChiefFirstGuidePresentation();
                    RestoreMemoryGuidePresentation();
                    RestoreTrustQuestPresentation();
                    return;
                }
                ResetPlan();
            }
            catch (Exception exception)
            {
                loadBlocked = true;
                persistenceError = exception.Message;
                Debug.LogError("[UDT3] Plan Play Test: " + exception.Message, this);
            }
        }

        public bool SaveLifeProgress(string reason)
        {
            if (lifeRunState != null && !TrustQuestService.SynchronizeArrival(lifeRunState,
                "CHECKPOINT:" + HalfMonthOffset + ":" + reason, out _, out string questReason))
            { BlockLifeRestore(questReason); return false; }
            if (!PersistenceEnabled) return true;
            if (loadBlocked) return false;
            if (progression == null || lifeRunState == null ||
                !ReferenceEquals(lifeRunState.PlayerState, player))
            {
                BlockLifeRestore("생활 상태와 저장 상태가 일치하지 않아 진행을 멈췄습니다. 기존 파일은 유지됩니다.");
                return false;
            }
            LifeProgressState snapshot = progression.CaptureState();
            bool coreVisitActive = CoreHost != null && CoreHost.Visit != null
                ? CoreHost.IsCoreActive : lifeRunState.LifeCoreVisitActive;
            if (!TryRestoreProgress(calendar, player, snapshot, out _, out string validationReason,
                LifeResourceCheckpoint.AllowsCoreResourceChanges(lifeRunState, snapshot, coreVisitActive), lifeRunState))
            {
                BlockLifeRestore("저장 전 상태 확인 실패: " + validationReason);
                if (CoreHost != null) CoreHost.SetPersistenceInputBlocked(true);
                return false;
            }
            lifeRunState.SetLifeProgress(snapshot, HalfMonthOffset, coreVisitActive);
            if(!BirthdayService.ValidateCalendarBinding(lifeRunState,calendar,out string birthdayValidationReason))
            { BlockLifeRestore(birthdayValidationReason); return false; }
            bool saved = RunStateFileStore.TrySave(lifeRunState, LifeSavePath, out _);
            saveBlocked = !saved;
            if(saved)automaticSelectionNeedsCheckpoint=false;
            persistenceError = saved ? "" : "저장하지 못해 진행을 멈췄어요. 다시 저장하면 이어갈 수 있어요.";
            if (CoreHost != null) CoreHost.SetPersistenceInputBlocked(!saved);
            if (!saved) enabled = true;
            Debug.Log($"[UDT3] Life Checkpoint | Reason:{reason} | Saved:{saved} | HalfMonth:{HalfMonthOffset} | AppliedSlots:{settlement?.NextSlotIndex ?? 0}", this);
            return saved;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) { dialoguePointerSnapshot = null; }
            // Core resumes from its established decision checkpoint. An unconfirmed
            // dialogue/Style anchor must not replace that cursor merely because the app paused.
            if (paused && PersistenceEnabled && !loadBlocked && progression != null &&
                lifeRunState != null && !lifeRunState.LifeCoreVisitActive)
                SaveLifeProgress("APPLICATION_PAUSED");
        }

        public bool SelectSlot(int index)
        {
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen || IsChiefGuidedSlotLocked(index) ||
                (IsChiefGuidedSelectionPending && (currentScreen != PlanScreen.Calendar || index != ChiefGuideSlotIndex))) return false;
            if (!CanEdit()) return false;
            if (index < 0 || index >= plan.SlotCount) return false;
            selectedSlot = index;
            feedback = "";
            return true;
        }

        public bool SelectMode(string modeId)
        {
            if (IsChiefScheduleGuideBlocking && (!IsChiefGuidedSelectionPending || IsChiefFirstGuidePopupOpen ||
                currentScreen != PlanScreen.ActivityKinds || selectedSlot != ChiefGuideSlotIndex)) return false;
            if (!CanEdit() || catalog.FindMode(modeId) == null || !IsActivityModeOpen(modeId)) return false;
            selectedModeId = modeId;
            feedback = "";
            return true;
        }

        public bool IsExplorationUnlocked => DemoExperiencePolicy.ExplorationAvailable &&
            lifeRunState?.CombatProgress?.Phase==CombatFlowPhase.Completed;

        public bool ChooseActivity(string activityId)
        {
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen || IsChiefGuidedSlotLocked(selectedSlot) ||
                (IsChiefGuidedSelectionPending && (currentScreen != PlanScreen.ActivityKinds || !activityPopupOpen ||
                    selectedSlot != ChiefGuideSlotIndex || selectedModeId != ChiefActiveGuideModeId))) return false;
            if (!CanEdit()) return false;
            PlanActivityCard activity = catalog.FindCard(activityId);
            // Retain the v117 activity for frozen saves; new plans choose a named friend.
            if (activityId == FriendRestPresentation.ActivityId) return false;
            if(activity?.ModeId.Value=="EXPLORE" && !IsExplorationUnlocked)return false;
            if (activity == null || !string.Equals(activity.ModeId.Value, selectedModeId, StringComparison.Ordinal))
                return false;
            if (!IsAllowedFirstGuideVisit(activityId) && activity.ModeId.Value == "VISIT") return false;
            if (!IsActivityAvailable(activityId))
            { feedback = activity.LockReason; return false; }
            if (!IsActivityGoldAffordable(activity, out int availableGold))
                return RejectActivityGold(activity, availableGold);
            if (!IsActivityEnergyAffordable(activity,out int availableEnergy))return RejectActivityEnergy(activity,availableEnergy);
            if (activityId == ExplorationXpOutcomeState.ActivityId && !assigningQuestExploration)
            {
                if (progression != null) lifeRunState.SetLifeProgress(progression.CaptureState(), HalfMonthOffset, false);
                if (!TrustQuestService.TrySetExplorationTarget(lifeRunState, selectedSlot, selectedExplorationDirection, out string targetReason))
                { feedback = targetReason; return false; }
            }
            if (!plan.TrySetSlot(selectedSlot, activityId, out HalfMonthPlanFailure failure))
                return Reject(failure);
            goldShortageStarted = energyShortageStarted = -1;
            if (IsChiefGuidedSelectionPending && !CompleteChiefFirstGuide()) return false;
            // Keep the chosen slot selected; moving to another slot is an explicit player action.
            feedback = $"{selectedSlot + 1}번째 자리에 ‘{PlanActivityName(selectedSlot)}’을 배치했어요.";
            return SaveLifeProgress("PLAN_DRAFT_CHANGED");
        }

        public bool CanCopyPreviousSchedule
        {
            get {
                if(IsChiefScheduleGuideBlocking || !CanEdit() || progression==null || progression.PreviousPlanActivityIds.Count!=plan.SlotCount)return false;
                for(int i=0;i<plan.SlotCount;i++)if(IsChiefGuidedSlotLocked(i))return false;
                foreach(string id in progression.PreviousPlanActivityIds)if(string.IsNullOrEmpty(id) || id==FriendRestPresentation.ActivityId || (!IsExplorationUnlocked && catalog.FindCard(id)?.ModeId.Value=="EXPLORE"))return false;
                return true;
            }
        }

        // Copy an editable draft only. It never confirms, executes, or awards an activity.
        public bool CopyPreviousSchedule()
        {
            if (!CanCopyPreviousSchedule) return false;
            for (int i = 0; i < plan.SlotCount; i++)
                if (catalog.FindCard(progression.PreviousPlanActivityIds[i]) == null ||
                    !IsActivityAvailable(progression.PreviousPlanActivityIds[i])) return false;
            if (!CanAffordCopiedSchedule()) return false;
            for (int i = 0; i < plan.SlotCount; i++)
                if (!plan.TrySetSlot(i, progression.PreviousPlanActivityIds[i], out _)) return false;
            for (int i = 0; i < plan.SlotCount; i++)
                if (plan.GetSlot(i) == ExplorationXpOutcomeState.ActivityId &&
                    !TrustQuestService.TrySetExplorationTarget(lifeRunState, i,
                        lifeRunState.TrustQuests.GetExplorationRegion(Math.Max(0, HalfMonthOffset - 1), i), out _)) return false;
            feedback = "직전 일정을 복사했어요. 활동을 눌러 바꿀 수 있어요.";
            return SaveLifeProgress("PLAN_DRAFT_COPIED");
        }

        public bool ClearSelectedSlot()
        {
            if (IsChiefGuidedSlotLocked(selectedSlot)) return false;
            if(IsChiefScheduleGuideBlocking)return false;
            if (!CanEdit()) return false;
            if (!plan.TryClearSlot(selectedSlot, out HalfMonthPlanFailure failure)) return Reject(failure);
            feedback = $"{selectedSlot + 1}번째 자리를 비웠어요.";
            return SaveLifeProgress("PLAN_DRAFT_CHANGED");
        }

        public bool ConfirmPlan()
        {
            BindBirthdayRewardDecorators();
            if(IsChiefScheduleGuideBlocking)return false;
            if (!CanEdit()) return false;
            if (PersistenceEnabled)
            {
                if (!progression.TryConfirmPlan(out PlanXpSettlementFailure failure)) return RejectSettlement(failure);
            }
            else if (!plan.TryConfirm(out _, out HalfMonthPlanFailure failure)) return Reject(failure);
            confirmationContentWasInvalid = false;
            feedback = "계획을 확정했어요. 현재 능력으로 성장 미리보기를 확인할 수 있어요.";
            ShowScreen(PlanScreen.Results);
            return SaveLifeProgress("PLAN_CONFIRMED");
        }

        public void BeginEdit()
        {
            if(IsMemoryGuidePending)return;
            if(IsChiefScheduleGuideBlocking)return;
            if (IsCoreInputLocked() || plan == null || (settlement != null && settlement.NextSlotIndex != 0)) return;
            if (PersistenceEnabled)
            {
                if (!progression.TryBeginEdit(out PlanXpSettlementFailure failure)) { RejectSettlement(failure); return; }
            }
            else plan.BeginEdit();
            confirmationContentWasInvalid = false;
            feedback = "배치한 활동을 유지한 채 다시 편집합니다.";
            ShowScreen(PlanScreen.Calendar);
            SaveLifeProgress("PLAN_EDITED");
        }

        public bool TryPreviewGrowth(out PlanGrowthPreview preview)
        {
            BindBirthdayRewardDecorators();
            preview = null;
            if (plan == null || catalog == null || player == null || (settlement != null && settlement.NextSlotIndex != 0) ||
                !plan.TryGetConfirmed(out IReadOnlyList<string> snapshot, out _))
                return false;
            try
            {
                catalog.Validate();
                int frozenIndex = 0;
                Func<string, ActivityGrowthInput> previewInput = settlement == null
                    ? id => DecorateBirthdayXp(frozenIndex++, ResolveInput(id))
                    : id => settlement.Entries[frozenIndex++];
                preview = PlanGrowthPreviewCalculator.Evaluate(snapshot, previewInput, statId =>
                {
                    if (!player.TryGetStatProgress(statId, out int value, out int xp))
                        throw new InvalidOperationException("The preview stat is missing or ambiguous.");
                    return new StatGrowthProgress(value, xp);
                }, player.GrowthProfile);
                return true;
            }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
            catch (OverflowException) { return false; }
        }

        public void ResetPlan()
        {
            if (IsCoreInputLocked() || IsExplorationRecoveryPending) return;
            DidCapturePrologueMemory=false;
            ResetChiefOnboardingCursor();
            ValidateCatalogForPlan();
            if (calendarDefinition == null)
                throw new InvalidOperationException("달력 테스트 데이터가 연결되지 않았습니다.");
            LifeCalendar freshCalendar = calendarDefinition.CreateCalendar();
            configuredResources = PersistenceEnabled ? resourceDefinition.CreatePolicy() : null;
            var freshProgression = PersistenceEnabled
                ? new HalfMonthXpProgression(freshCalendar, CreateInitialPlayer(freshCalendar),
                    catalog.IsKnownActivity, ResolveInput, StatXpOverflowPolicy.Discard,
                    configuredResources, ResolveResources)
                : new HalfMonthXpProgression(freshCalendar, PlayerState.CreateDebugInitialState(),
                    catalog.IsKnownActivity, ResolveInput, StatXpOverflowPolicy.Discard);
            LifeCorePlayTest host = CoreHost;
            if (host != null && !host.ResetCoreVisit()) return;
            progression = freshProgression;
            if (PersistenceEnabled)
            {
                if (host == null || host.Definition == null)
                    throw new InvalidOperationException("생활 저장에 연결할 사건 정의가 없습니다.");
                lifeRunState = host.UsesSeedPlacement
                    ? RunState.CreateSeededLifeInitialState(host.Definition.EventId.Value, host.Definition.OpeningNodeId.Value, player)
                    : RunState.CreateDebugInitialState(host.Definition.EventId.Value, host.Definition.OpeningNodeId.Value, player);
                if (GameReleaseProfile.IsFullAlpha && lifeRunState.ProgressionProfile.UsesCurrentCurriculum &&
                    !CoreXpRewardService.TryEnableOwnedFullAlpha(lifeRunState, out string coreXpReason))
                    throw new InvalidOperationException("성장 보상 준비 실패: " + coreXpReason);
                if (!lifeRunState.TryRegisterFreshCoreContent(host.Definition, out string contentReason))
                    throw new InvalidOperationException(contentReason);
                host.PrepareCalendar(lifeRunState, freshCalendar, true);
            }
            ResetEditingUi();
            if (requireChiefOnboarding)
            {
                lifeRunState.MemoryState.SetGlobalTag(new StableId("FLAG_PROLOGUE_COMPLETE"), true, out _);
                lifeRunState.MemoryState.SetGlobalTag(new StableId(ChiefOnboardingRequiredTag), true, out _);
            }
            if(completedPrologueMemory!=null){
                var request=completedPrologueMemory;
                if(!request.Complete)throw new InvalidOperationException("첫 기억 지급 연결이 비어 있습니다.");
                var result=lifeRunState.MemoryCards.TryCapture(MemoryCardLibrary.Find(request.cardId),request.routeId,request.sceneOccurrenceId,request.completionEvidenceId,out _);
                if(result!=MemoryCaptureResult.Captured && result!=MemoryCaptureResult.AlreadyOwned)throw new InvalidOperationException("첫 기억 지급 실패: "+result);
                completedPrologueMemory=null;DidCapturePrologueMemory=result==MemoryCaptureResult.Captured;
            }
            SaveLifeProgress("LIFE_STARTED");
        }

        public bool ConfigureInitialIdentity(string playerName, int month, int day)
        {
            if (gameObject.activeInHierarchy || string.IsNullOrWhiteSpace(playerName) || playerName.Trim().Length > 20 ||
                calendarDefinition == null || !calendarDefinition.CreateCalendar().IsValidBirthday(month, day)) return false;
            initialPlayerName = playerName.Trim(); initialBirthMonth = month; initialBirthDay = day;
            return true;
        }

        private PlayerState CreateInitialPlayer(LifeCalendar freshCalendar)
        {
            var result = PlayerState.CreateLifeInitialState(startingGold);
            if (!result.BindGrowthProfile(requireChiefOnboarding ? ProgressionProfiles.Current : ProgressionProfiles.Legacy))
                throw new InvalidOperationException("새 회차의 성장 규칙을 적용하지 못했습니다.");
            if (string.IsNullOrEmpty(initialPlayerName)) return result;
            if (!result.SetPlayerName(initialPlayerName) || !result.TrySetBirthday(freshCalendar, initialBirthMonth, initialBirthDay))
                throw new InvalidOperationException("캐릭터 이름 또는 생일이 올바르지 않습니다.");
            return result;
        }

        public void SuspendForCore()
        {
            if (CoreHost == null || !CoreHost.IsCoreActive) return;
            pendingUiAction = null;
            suspendedForCore = true;
            enabled = false;
        }

        public void ResumeFromCore()
        {
            if (CoreHost != null && CoreHost.IsCoreActive) return;
            pendingUiAction = null;
            suspendedForCore = false;
            // Core entry suspends this component while its background fade is black.
            // That coroutine stops on disable; the completed RETURN releases its held overlay.
            localBlackAlpha = 0;
            ShowScreen(plan != null && (plan.IsConfirmed || settlement != null)
                ? PlanScreen.Results : useHomeHub ? PlanScreen.Home : PlanScreen.Calendar);
            enabled = true;
        }

        public bool StartNextPlan() => StartNextPlan(plan);

        public bool StartNextPlan(HalfMonthPlan expectedPlan)
        {
            if (HasPendingCoreXpReward || IsCoreInputLocked() || IsExplorationRecoveryPending || HasPendingRoutineDialogue || progression == null ||
                !ReferenceEquals(expectedPlan, plan)) return false;
            // C01's introduction encounter owns this handoff until its aftermath
            // is complete. A fast click must not bypass it or start a birthday early.
            if(!DemoExperiencePolicy.Enabled && lifeRunState?.CurrentEventId.Value=="EV_CORE_C01" &&
                lifeRunState.EventStates.IsCompleted("EV_CORE_C01") &&
                lifeRunState.MemoryState.FindEventMemoryRecord("EV_CORE_C01")?.CompletedAtHalfMonthIndex==HalfMonthOffset &&
                lifeRunState.CombatProgress?.Phase!=CombatFlowPhase.Completed) return false;
            LifeCorePlayTest host = CoreHost;
            if (host != null && host.IsScheduleEnabled && !host.CanAdvanceCalendar)
            {
                feedback = "예정된 이야기를 먼저 확인해 주세요.";
                return false;
            }
            try
            {
                ValidateCatalogForPlan();
                if (!AcknowledgeActivityResultAffinity()) return false;
                if (TryOpenBirthdayBeforeNextPlan()) return true;
                if (IsSaveBlocked) return false;
                if(!TryOpenWorldAtBoundary(out bool worldOpened))return false;
                if(worldOpened)return true;
                if (!progression.TryStartNextPlan(expectedPlan, out PlanCalendarFailure failure))
                    return RejectCalendar(failure);
                // A returned visit belongs to the previous plan; release its host before a later reservation.
                if (host != null && !host.ResetCoreVisit())
                    throw new InvalidOperationException("Previous Core visit could not be released.");
                ResetEditingUi();
                feedback = useHomeHub ? "다음 반달이 시작되었어요." : "성장한 능력을 유지하고 다음 반달로 이동했어요. 새 계획을 골라 주세요.";
                return SaveLifeProgress("HALF_MONTH_ADVANCED");
            }
            catch (ArgumentException) { feedback = "새 계획의 활동 정보를 확인해 주세요."; return false; }
            catch (InvalidOperationException) { feedback = "새 계획의 활동 정보를 확인해 주세요."; return false; }
            catch (OverflowException) { feedback = "새 계획의 달력 설정을 확인해 주세요."; return false; }
        }

        public bool ContinueAfterResults() => ContinueAfterResults(plan);

        public bool ContinueAfterResults(HalfMonthPlan expectedPlan)
        {
            if (!IsResultReviewComplete || !ReferenceEquals(expectedPlan, plan)) return false;
            if (!AcknowledgeActivityResultAffinity()) return false;
            if(!TryOpenMemorySupplyAtBoundary(out bool memoryOpened,out string memoryReason)){if(!string.IsNullOrEmpty(memoryReason))BlockLifeRestore(memoryReason);return false;}
            if(memoryOpened)return true;
            if (IsCalendarComplete && GameReleaseProfile.IsFullAlpha) return CompleteFullCalendar();
            LifeCorePlayTest host = CoreHost;
            if (host != null && host.IsScheduleEnabled)
            {
                LifeCoreScheduleResult scheduled = host.PendingSchedule;
                if (scheduled.Status == LifeCoreScheduleStatus.Due)
                {
                    bool entered = host.TryEnterCore(expectedPlan);
                    if (!entered) feedback = host.Feedback;
                    return entered;
                }
                if (!host.CanAdvanceCalendar)
                {
                    feedback = "예정된 이야기의 준비 상태를 확인해 주세요. " + scheduled.Reason;
                    return false;
                }
            }
            return StartNextPlan(expectedPlan);
        }

        public bool ApplySlotXp(int expectedSlotIndex) => ApplySlotXp(plan, expectedSlotIndex);

        public bool ApplySlotXp(HalfMonthPlan expectedPlan, int expectedSlotIndex)
        {
            BindBirthdayRewardDecorators();
            if (IsCoreInputLocked() || IsExplorationRecoveryPending || HasPendingRoutineDialogue || progression == null) return false;
            if (settlement != null && ReferenceEquals(expectedPlan, plan) && expectedSlotIndex > 0 &&
                expectedSlotIndex == settlement.NextSlotIndex && !AcknowledgeActivityResultAffinity()) return false;
            if (!settlingExploration && expectedPlan != null && expectedSlotIndex >= 0 && expectedSlotIndex < expectedPlan.SlotCount &&
                expectedPlan.GetSlot(expectedSlotIndex) == ExplorationXpOutcomeState.ActivityId)
                return BeginExplorationActivity(expectedPlan, expectedSlotIndex);
            var workCard = expectedPlan == null || expectedSlotIndex < 0 || expectedSlotIndex >= expectedPlan.SlotCount
                ? null : catalog.FindCard(expectedPlan.GetSlot(expectedSlotIndex));
            if (workCard != null && workCard.FamiliarityGain > 0 && (lifeRunState?.RelationStates == null ||
                !(lifeRunState.RelationStates.Find(workCard.OwnerNpcId.Value)?.CanRecordInteraction(HalfMonthOffset * expectedPlan.SlotCount + expectedSlotIndex) ?? true)))
                return RejectSettlement(PlanXpSettlementFailure.InvalidContent);
            if (settlement == null)
            {
                try
                {
                    if (catalog == null) return RejectSettlement(PlanXpSettlementFailure.InvalidContent);
                    catalog.Validate();
                }
                catch (ArgumentException) { return RejectSettlement(PlanXpSettlementFailure.InvalidContent); }
                catch (InvalidOperationException) { return RejectSettlement(PlanXpSettlementFailure.InvalidContent); }
                catch (OverflowException) { return RejectSettlement(PlanXpSettlementFailure.ArithmeticOverflow); }
            }

            // The progression rejects an old plan command; its session owns frozen XP inputs.
            if (!progression.TryApplySlot(expectedPlan, expectedSlotIndex, out PlanXpReceipt receipt,
                out PlanXpSettlementFailure failure)) return RejectSettlement(failure);
            if (!CommitBirthdayActivityBonus(workCard, receipt)) return false;
            if (workCard != null && workCard.FamiliarityGain > 0)
            {
                var relation=lifeRunState.RelationStates.GetOrCreate(workCard.OwnerNpcId.Value);int before=relation.Familiarity;
                int gain = workCard.ModeId.Value == "WORK" ? 2 : workCard.ModeId.Value == "LEARN" ? 4 : workCard.FamiliarityGain;
                if (!TrustQuestService.TryRecordScheduledAffinity(lifeRunState, workCard.OwnerNpcId.Value, gain,
                    HalfMonthOffset * plan.SlotCount + expectedSlotIndex,
                    workCard.ModeId.Value + ":" + HalfMonthOffset + ":" + expectedSlotIndex + ":" + workCard.ActivityId.Value,
                    out _, out string affinityReason)) { BlockLifeRestore(affinityReason); return false; }
                Debug.Log($"[UDT3] NPC Familiarity | Source:{workCard.ModeId.Value} | NPC:{workCard.OwnerNpcId.Value} | HalfMonth:{HalfMonthOffset} | Slot:{expectedSlotIndex} | Before:{before} | After:{relation.Familiarity}",this);
            }
            // Isolated fixture only: no actual event/absence schedule is invented here.
            if(enableVisitAbsenceTest && expectedSlotIndex==0 && PersistenceEnabled &&
                catalog.FindCard(receipt.ActivityId)?.EffectiveVisitsPerHalfMonth>0)
            {
                lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
                if(!VisitOutcomeRecorder.TryRecordAbsence(lifeRunState,catalog,receipt.ActivityId,expectedSlotIndex,
                    "",true,out string absenceReason))
                {BlockLifeRestore("방문 결과 저장 준비 실패: "+absenceReason);return false;}
            }
            feedback = receipt.HasStat
                ? $"{receipt.SlotIndex + 1}번째 경험치 +{receipt.TotalAwardedXp}를 반영했어요."
                : $"{receipt.SlotIndex + 1}번째 XP 처리를 마쳤어요. 경험치 변화는 없어요.";
            if (receipt.HasResources)
                feedback = $"{receipt.SlotIndex + 1}번째 활동을 마쳤어요. " + ResourceChangeText(receipt.ResourceChange);
            DemoActivityTendency.RecordCompleted(lifeRunState, progression, receipt, IsChiefGuidedSlotLocked(receipt.SlotIndex));
            ShowScreen(PlanScreen.Results);
            ObserveResults(true);
            return settlingExploration || SaveLifeProgress("ACTIVITY_XP_APPLIED");
        }

        public bool OpenSchedule()
        {
            if (IsExplorationUnsettled || IsTrustHandoverOpen) return false;
            if(IsMemoryGuidePending)return false;
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen ||
                (IsChiefGuidedSelectionPending && (!ChiefGuideStartsFromHome || currentScreen != PlanScreen.Home))) return false;
            if (IsChiefOnboardingPending || IsCoreInputLocked() || activityPopupOpen || plan == null) return false;
            
            ShowScreen(plan.IsConfirmed || settlement != null ? PlanScreen.Results : PlanScreen.Calendar);
            TryStartDemoFatigueGuide();
            return true;
        }

        public bool OpenSlotPicker(int index)
        {
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen || IsChiefGuidedSlotLocked(index) ||
                (IsChiefGuidedSelectionPending && index != ChiefGuideSlotIndex)) return false;
            if (activityPopupOpen || currentScreen != PlanScreen.Calendar) return false;
            if(IsChiefOnboardingPending) { if(IsCoreInputLocked() || index<0 || index>=plan.SlotCount)return false;selectedSlot=index; }
            else if(!SelectSlot(index))return false;
            ShowScreen(PlanScreen.ActivityKinds);
            return true;
        }

        public bool ChooseActivityKind(string modeId)
        {
            if (modeId == "REQUEST_WORK")
            {
                return OpenRequestWorkHub();
            }
            if (!OpenActivityPopup(modeId)) return false;
            if (modeId == "REST_HOME" && ActivityCount(modeId) == 1)
                foreach (PlanActivityCard activity in catalog.Cards)
                    if (activity.ModeId.Value == modeId) return PickActivityAndReturn(activity.ActivityId.Value);
            return true;
        }

        public bool OpenActivityPopup(string modeId)
        {
            if(modeId=="EXPLORE" && !IsExplorationUnlocked)return false;
            if (activityPopupOpen || currentScreen != PlanScreen.ActivityKinds || !SelectMode(modeId)) return false;
            if(!AcknowledgeActivityMenu(modeId))return false;
            activityUnlockHint = "";
            popupPage = 0;
            activityPopupOpen = true;
            ResetVisitMapFocus();
            pendingUiAction = null;
            BeginViewReveal();
            return GrantLessonTrialOnEntry(modeId);
        }

        public bool CloseActivityPopup()
        {
            if (IsChiefScheduleGuideBlocking) return false;
            if (IsCoreInputLocked() || !activityPopupOpen) return false;
            activityPopupOpen = false;
            ResetVisitMapFocus();
            pendingUiAction = null;
            BeginViewReveal();
            return true;
        }

        public bool BackToCalendar()
        {
            if(IsChiefScheduleGuideBlocking)return false;
            if ((!CanEdit() && !IsChiefOnboardingPending) || IsCoreInputLocked() || activityPopupOpen || (IsChiefOnboardingPending && chiefNodeId!=null)) return false;
            chiefVisitPicker=false;ShowScreen(PlanScreen.Calendar);
            return true;
        }

        public bool CancelSchedule()
        {
            if (IsExplorationUnsettled || IsTrustHandoverOpen) return false;
            if(DemoGuideBackLocked)return false;
            if(IsChiefScheduleGuideBlocking)return false;
            if (IsCoreInputLocked() || activityPopupOpen || plan == null) return false;
            if (currentScreen == PlanScreen.Results && !AcknowledgeActivityResultAffinity()) return false;
            ShowScreen(PlanScreen.Home);
            return true;
        }

        public bool PickActivityAndReturn(string activityId)
        {
            if (currentScreen != PlanScreen.ActivityKinds || !activityPopupOpen || !ChooseActivity(activityId))
                return false;
            ShowScreen(PlanScreen.Calendar);
            return true;
        }

        public bool ExecuteSelectedPlan()
        {
            if (!CanExecutePlan) return false;
            if (!ConfirmPlan()) return false;
            // The existing settlement preflights the whole plan, then applies only this activity.
            // Later activities are applied by an explicit Next action after the current presentation.
            return ApplySlotXp(plan, 0);
        }

        public int ResultActivitySlot => resultActivitySlot;
        public bool CanAdvanceActivity => !HasPendingCoreXpReward && !IsCalendarComplete && !IsCoreInputLocked() && !HasPendingRoutineDialogue && currentScreen == PlanScreen.Results &&
            settlement != null && settlement.Receipts.Count > 0 && !settlement.IsComplete &&
            ReferenceEquals(visualPlan, plan) && visualReceiptCount == settlement.Receipts.Count &&
            resultActivitySlot == settlement.Receipts.Count - 1 && !IsGrowthAnimationPlaying;
        public bool IsResultReviewComplete => !HasPendingCoreXpReward && !IsCoreInputLocked() && !HasPendingRoutineDialogue && currentScreen == PlanScreen.Results &&
            settlement != null && (settlement.IsComplete || IsCalendarComplete) && ReferenceEquals(visualPlan, plan) &&
            visualReceiptCount == settlement.Receipts.Count && resultActivitySlot == settlement.Receipts.Count - 1 &&
            !IsGrowthAnimationPlaying;

        public bool AdvanceActivity() => AdvanceActivity(plan, settlement == null ? -1 : settlement.NextSlotIndex);

        public bool AdvanceActivity(HalfMonthPlan expectedPlan, int expectedNextSlot)
        {
            if (!CanAdvanceActivity || !ReferenceEquals(expectedPlan, plan) ||
                expectedNextSlot != settlement.NextSlotIndex) return false;
            if (!AcknowledgeActivityResultAffinity()) return false;
            if(!TryOpenMemorySupplyAtBoundary(out bool memoryOpened,out string memoryReason)){if(!string.IsNullOrEmpty(memoryReason))BlockLifeRestore(memoryReason);return false;}
            if(memoryOpened)return true;
            return ApplySlotXp(expectedPlan, expectedNextSlot);
        }

        private void ShowScreen(PlanScreen screen)
        {
            // Leaving the result reveals settled values; returning must not count them backwards again.
            if (currentScreen == PlanScreen.Results && screen != PlanScreen.Results)
                growthAnimationStart = Time.realtimeSinceStartupAsDouble - CurrentResultAnimationDuration;
            currentScreen = screen;
            ResetVisitMapFocus();
            activityPopupOpen = false;
            pendingUiAction = null;
            BeginViewReveal();
            if(screen==PlanScreen.Home)TryStartMemoryGuideOnHome();
            if (screen == PlanScreen.Results)
            {
                resultContentTransition = false;
            }
        }

        private ActivityGrowthInput ResolveInput(string activityId)
        {
            return ResolveInput(activityId, player?.GrowthProfile ?? ProgressionProfiles.Legacy);
        }

        private ActivityGrowthInput ResolveInput(string activityId, ProgressionProfile profile) =>
            ProgressionActivityRules.ResolveGrowth(catalog.FindCard(activityId), profile);

        public ActivityGrowthInput GetActivityGrowthInput(string activityId) => ResolveInput(activityId);

        private ActivityResourceInput ResolveResources(string activityId) => resourceDefinition.Resolve(catalog, activityId);

        private bool TryRestoreProgress(LifeCalendar restoredCalendar, PlayerState restoredPlayer,
            LifeProgressState saved, out HalfMonthXpProgression restored, out string reason,
            bool allowCompletedPlanResourceChanges = false, RunState rewardContext = null)
        {
            try
            {
                var restoredProfile = restoredPlayer?.GrowthProfile ?? ProgressionProfiles.Legacy;
                Func<string, ActivityGrowthInput> restoredInput = id => ResolveInput(id, restoredProfile);
                if (PersistenceEnabled)
                {
                    if (!CoreXpPlanBaseline.TryCreate(rewardContext ?? lifeRunState, saved, restoredPlayer,
                        out CoreXpPlanBaseline coreXpBaseline, out reason))
                    { restored = null; return false; }
                    // Keep the immutable policy loaded for this session. Editing authoring data
                    // must not break saving a previously frozen plan after an activity was applied.
                    if (configuredResources == null) configuredResources = resourceDefinition.CreatePolicy();
                    return HalfMonthXpProgression.TryRestore(restoredCalendar, restoredPlayer, catalog.IsKnownActivity,
                        restoredInput, StatXpOverflowPolicy.Discard, saved, configuredResources,
                        ResolveResources, out restored, out reason, allowCompletedPlanResourceChanges, coreXpBaseline);
                }
                return HalfMonthXpProgression.TryRestore(restoredCalendar, restoredPlayer, catalog.IsKnownActivity,
                    restoredInput, StatXpOverflowPolicy.Discard, saved, out restored, out reason);
            }
            catch (ArgumentException exception) { restored = null; reason = exception.Message; return false; }
            catch (InvalidOperationException exception) { restored = null; reason = exception.Message; return false; }
            catch (OverflowException exception) { restored = null; reason = exception.Message; return false; }
        }

        private void ValidateCatalogForPlan()
        {
            if (catalog == null) throw new InvalidOperationException("계획 테스트 데이터가 연결되지 않았습니다.");
            catalog.Validate();
            if (catalog.Modes.Count == 0)
                throw new InvalidOperationException("표시할 활동 종류가 없습니다.");
            if (PersistenceEnabled)
            {
                if (resourceDefinition == null) throw new InvalidOperationException("생활 자원 데이터가 연결되지 않았습니다.");
                resourceDefinition.Validate(catalog);
            }
        }

        private void ResetEditingUi()
        {
            progression.SetActivityAvailability(IsActivityAvailable);
            confirmationContentWasInvalid = false;
            selectedSlot = 0;
            selectedModeId = catalog.Modes[0].ModeId.Value;
            feedback = "";
            homePage=0;
            // Restore older required guides before deciding whether home is free for a new guide.
            preparingMemoryGuideHome=true;
            try{
                ShowScreen(useHomeHub ? PlanScreen.Home : PlanScreen.Calendar);
                ObserveResults();
                RestoreChiefFirstGuidePresentation();
            }finally{preparingMemoryGuideHome=false;}
            TryStartMemoryGuideOnHome();
            RestoreMemoryGuidePresentation();
        }

        public bool IsActivityAvailable(string id)
        {
            var card = catalog.FindCard(id);
            if(card?.ModeId.Value=="EXPLORE" && !IsExplorationUnlocked && plan?.IsConfirmed!=true)return false;
            // Old confirmed lessons keep their frozen20XP contract; editing makes the new star gate apply.
            if (card != null && card.OwnerNpcId.Value == TrustQuestService.GaiusNpcId && card.ModeId.Value == "LEARN" &&
                plan != null && plan.IsConfirmed && settlement != null)
                foreach (var frozen in settlement.Entries)
                    if (frozen.ActivityId == id && frozen.TotalXp == 20) return true;
            return ActivityAccessEvaluator.IsAvailable(card, player, lifeRunState?.MemoryState, lifeRunState?.RelationStates,
                lifeRunState?.RoutineDialogue, HalfMonthOffset, lifeRunState?.TrustQuests);
        }

        private bool IsOwnedLifeStory=>IsBirthdayPresentation||IsWorldPresentation||IsFinalePresentation||IsCallbackPresentation||IsMemorySupplyPresentation;
        private bool IsCoreInputLocked() => IsOwnedLifeStory || IsSaveBlocked || suspendedForCore ||
            (CoreHost != null && CoreHost.IsCoreActive) ||
            (PersistenceEnabled && lifeRunState != null && lifeRunState.LifeCoreVisitActive);

        private bool CanEdit() => !IsExplorationUnsettled && !IsMemoryGuidePending && !IsChiefOnboardingPending && !IsCoreInputLocked() && plan != null && settlement == null &&
            !plan.IsConfirmed && !IsCalendarComplete;

        private bool RejectCalendar(PlanCalendarFailure failure)
        {
            feedback = failure == PlanCalendarFailure.InvalidResources
                ? "다음 반달의 자원 정보를 확인해 주세요. 날짜는 그대로 유지됩니다."
                : failure == PlanCalendarFailure.EndOfCalendar
                ? "달력 진행 테스트를 마쳤어요. 마지막 날짜와 결과를 유지합니다."
                : failure == PlanCalendarFailure.NotSettled
                    ? "모든 자리의 XP를 반영한 뒤 다음 반달로 이동할 수 있어요."
                    : "이전 계획의 요청이에요. 현재 반달의 계획을 확인해 주세요.";
            return false;
        }

        private bool RejectSettlement(PlanXpSettlementFailure failure)
        {
            feedback = SettlementFailureText(failure);
            return false;
        }

        private static string SettlementFailureText(PlanXpSettlementFailure failure)
        {
            if (failure == PlanXpSettlementFailure.InsufficientGold) return "활동 순서에 필요한 돈이 부족해요. 계획을 바꿔 주세요.";
            if (failure == PlanXpSettlementFailure.InsufficientEnergy) return "기력이 모자라요. 휴식 활동을 늘려 계획을 바꿔 주세요.";
            if (failure == PlanXpSettlementFailure.InvalidResources) return "활동의 자원 정보를 확인해 주세요. 아직 반영하지 않았어요.";
            if (failure == PlanXpSettlementFailure.PlanIncomplete) return "빈 활동 자리가 있어요. 모든 자리에 활동을 골라 주세요.";
            if (failure == PlanXpSettlementFailure.NotEditable) return "이미 시작한 활동 계획은 편집할 수 없어요.";
            return failure == PlanXpSettlementFailure.CapPolicyPending
                ? "능력 상한을 넘는 경험치의 처리 기준이 필요해요. 아직 반영하지 않았어요."
                : failure == PlanXpSettlementFailure.OutOfOrder || failure == PlanXpSettlementFailure.AlreadyCompleted
                    ? "이미 처리했거나 아직 차례가 아닌 자리예요. 현재 순서를 확인해 주세요."
                    : failure == PlanXpSettlementFailure.PlayerStateChanged
                        ? "반영 중인 능력 정보가 달라졌어요. 처음부터 다시 시험해 주세요."
                        : failure == PlanXpSettlementFailure.NotConfirmed
                            ? "유효한 계획을 먼저 확정해 주세요."
                            : "XP를 반영할 수 없어요. 계획과 능력 정보를 확인해 주세요.";
        }

        private bool Reject(HalfMonthPlanFailure failure)
        {
            feedback = failure == HalfMonthPlanFailure.IncompletePlan
                ? "빈 활동 자리가 있어요. 모든 자리에 활동을 골라 주세요."
                : failure == HalfMonthPlanFailure.AlreadyConfirmed
                    ? "확정한 계획은 ‘다시 편집’을 눌러 바꿀 수 있어요."
                    : "활동을 다시 골라 주세요.";
            return false;
        }


        private string StatLabel(string statId)
        {
            if (statId == "STAT_INTUITION") return "예측";
            if (catalog == null) return "능력";
            foreach (PlanActivityCard activity in catalog.Cards)
            {
                if (activity != null && string.Equals(activity.PrimaryStatId.Value, statId, StringComparison.Ordinal))
                    return activity.PrimaryStatLabel;
                if (activity != null)
                    foreach (var reward in activity.SecondaryXpRewards)
                        if (string.Equals(reward.StatId.Value, statId, StringComparison.Ordinal))
                            return reward.StatLabel;
            }
            return "능력";
        }

        private string ActivityName(string activityId)
        {
            PlanActivityCard activity = catalog == null ? null : catalog.FindCard(activityId);
            return activity == null ? "활동을 다시 선택해 주세요" :
                activity.EffectiveVisitsPerHalfMonth > 0 ? activity.Description : activity.DisplayName;
        }

        private void Queue(Action action)
        {
            if (pendingUiAction == null) pendingUiAction = action;
        }

        // Keep presentation and Unity callbacks with the scene-bound MonoScript.
        [Serializable]
        private sealed class ActivityVisual
        {
            public string activityId = "";
            public Texture2D image = null;
            public Texture2D npcPortrait = null;
            public Texture2D[] animationFrames = Array.Empty<Texture2D>();
            [Min(1)] public float framesPerSecond = 8;
        }

        [SerializeField] private ActivityVisual[] activityVisuals = Array.Empty<ActivityVisual>();
        public const float GrowthAnimationDuration = 1f;
        private readonly List<Texture2D> presentationTextures = new List<Texture2D>();
        private readonly List<Rect> essentialUiRects = new List<Rect>();
        private readonly Dictionary<string, float> presentedStats = new Dictionary<string, float>(StringComparer.Ordinal);
        private GUIStyle centeredTitle, centeredBody, centeredSmall, calendarActiveDay, quietButton, emptyCard, gaugeTrack, gaugeFill;
        private GUIStyle[] pastelCards, scheduleCards, completedCalendarCards;
        private GUIStyle scheduleQuiet;
        private Texture2D overlayTexture, decorationTexture, countBadgeTexture;
        private float viewWidth, viewHeight, viewScale = 1;
        private Vector2 viewOrigin;
        private HalfMonthPlan visualPlan;
        private int visualReceiptCount = -1, resultActivitySlot, popupPage;
        private double growthAnimationStart;
        private bool showTestTools;
        public IReadOnlyList<Rect> LastEssentialUiRects => essentialUiRects.AsReadOnly();
        private readonly List<Rect> resourceHeaderRects = new List<Rect>();
        private readonly List<Rect> activityModeRects = new List<Rect>();
        private readonly List<Rect> activityKindActionRects = new List<Rect>();
        private readonly List<string> activityResultLabels = new List<string>();
        private readonly List<string> pageLabels = new List<string>();
        private readonly List<Rect> bottomActionRects = new List<Rect>();
        private readonly List<Rect> resultPanelRects = new List<Rect>();
        private float viewOpacity = 1, viewOffsetY, viewPopScale = 1;
        private float resultAnimationProgress;
        public IReadOnlyList<Rect> LastResourceHeaderRects => resourceHeaderRects.AsReadOnly();
        public IReadOnlyList<Rect> LastActivityModeRects => activityModeRects.AsReadOnly();
        public IReadOnlyList<Rect> LastActivityKindActionRects => activityKindActionRects.AsReadOnly();
        public IReadOnlyList<string> LastActivityResultLabels => activityResultLabels.AsReadOnly();
        public IReadOnlyList<string> LastPageLabels => pageLabels.AsReadOnly();
        public IReadOnlyList<Rect> LastBottomActionRects => bottomActionRects.AsReadOnly();
        public IReadOnlyList<Rect> LastResultPanelRects => resultPanelRects.AsReadOnly();
        public Rect LastContentFrameRect { get; private set; }
        public Rect LastActivityMediaRect { get; private set; }
        public bool IsScreenTransitioning => fullStoryFading || IsBirthdayTransitioning || IsLocalPresentationBusy || IsAuthoredPageTransitioning || IsDialogueSceneTransitioning ||
            (visitReturnStart >= 0 && Time.realtimeSinceStartupAsDouble - visitReturnStart < DialogueScenePresentation.BackgroundRevealDuration);
        public float PresentedScreenOpacity { get; private set; } = 1;
        public float PresentedScreenOffsetY { get; private set; }
        public int PresentedGold { get; private set; }
        public int PresentedEnergy { get; private set; }
        public int PresentedFatigue { get; private set; }
        public float PresentedResultAnimationProgress { get; private set; }
        public string PresentedDateLabel => DateLabel();
        public int PresentedFatigueLevel { get; private set; }
        public int PresentedNextEnergyBudget { get; private set; }
        public Color PresentedFatigueColor { get; private set; }
        public string PresentedActivityResultText { get; private set; } = "";
        public string PresentedActivityDescription { get; private set; } = "";
        public int RenderedSlotCount { get; private set; }
        public int RenderedModeCount { get; private set; }
        public int RenderedPopupActivityCount { get; private set; }
        public bool ActivityCardTextFits { get; private set; } = true;
        public bool IsGrowthAnimationPlaying => currentScreen == PlanScreen.Results && settlement != null &&
            settlement.Receipts.Count > 0 && CurrentResultAnimationElapsed < CurrentResultAnimationDuration;
        public bool TryGetPresentedStatProgress(string statId, out float valueWithProgress) =>
            presentedStats.TryGetValue(statId, out valueWithProgress);

        public SceneUiRenderer sceneUi;
        private void OnGUI()
        {
            if(OwnsExplorationCombatPresentation||OwnsWorldCombatPresentation)return;
            var menu=FindAnyObjectByType<UDT3.UI.LifeMenuView>();if(menu!=null && menu.IsOpen){HandleEscape();return;}
            if(sceneUi==null) { DrawPresentationLayout(); return; }
            if(IsCoreInputLocked() && !IsSaveBlocked && !IsOwnedLifeStory) return;
            string group=IsBirthdayPresentation ? "Visit Birthday" : IsExplorationRecoveryPending ? "Visit Exploration Recovery" : currentScreen == PlanScreen.TrustHandover ? "Visit Trust Handover" :
                currentScreen == PlanScreen.Quests ? "Life · Quests" : currentScreen == PlanScreen.Exploration ?
                (lifeRunState?.ExplorationProgress?.InCombat == true ? "Combat Exploration" : "Life · Exploration") :
                PresentChiefOnboarding ? (IsChiefOnboardingChoosing ? "Chief Choices" : "Chief Dialogue") :
                IsVisitPresentation ? (visitPurchaseOpen ? "Visit Shop" : "Visit Dialogue") :
                activityPopupOpen ? "Activity Cards · "+selectedModeId : IsChiefOnboardingPending && currentScreen==PlanScreen.Home ? "Life · OnboardingHome" : "Life · "+currentScreen;
            using(sceneUi.Begin(this,group)) DrawPresentationLayout();
        }
        private void DrawPresentationLayout()
        {
            BeginChiefGuideFrame();
            if (IsSaveBlocked)
            {
                pendingUiAction = null;
                SceneUiDrawing.Box(new Rect(20, 20, Mathf.Max(280, Screen.width - 40), 140), "생활 저장 확인");
                SceneUiDrawing.Label(new Rect(36, 58, Mathf.Max(260, Screen.width - 72), 48), persistenceError);
                if (!loadBlocked && SceneUiDrawing.Button(new Rect(36, 108, 160, 36), "다시 저장"))
                {
                    if (SaveLifeProgress("SAVE_RETRY") && CoreHost != null && CoreHost.IsCoreActive)
                        enabled = false;
                }
                return;
            }
            if ((IsCoreInputLocked() && !IsOwnedLifeStory) || plan == null || calendar == null || player == null) return;
            if (Event.current.type == EventType.Layout)
            {
                Action command = pendingUiAction;
                pendingUiAction = null;
                command?.Invoke();
                if (visitExitAction != null && visitExitBlackPresented && Time.realtimeSinceStartupAsDouble - visitExitStart >= CurrentDialogueExitDuration)
                {
                    bool wasChief = IsChiefDialogueScene;
                    Action exit = visitExitAction;
                    visitExitAction = null;
                    visitExitBlackPresented = false;
                    visitExitStart = -1;
                    exit();
                    AfterDialogueSceneExit(wasChief);
                }
                if (!isActiveAndEnabled || (IsCoreInputLocked() && !IsOwnedLifeStory)) return;
                // One landscape layout. Smaller windows scale it instead of switching to portrait panels.
                Rect viewport = LifeLandscapeViewport.Resolve(Screen.width, Screen.height, Screen.safeArea,
                    out viewScale, out Vector2 viewSize);
                viewWidth = viewSize.x; viewHeight = viewSize.y; viewOrigin = viewport.position;
                ObserveResults();
            }
            EnsureStyles();
            ConfigureLifePresentationLayers();
            buttonVisuals.Clear();
            CalculateViewPresentation();
            resultAnimationProgress = CurrentResultAnimationProgress;
            bool repaint = Event.current.type == EventType.Repaint;
            if (repaint)
            {
                DrawCount++;
                essentialUiRects.Clear();
                resourceHeaderRects.Clear();
                activityModeRects.Clear();
                activityKindActionRects.Clear();
                activityResultLabels.Clear();
                pageLabels.Clear();
                bottomActionRects.Clear();
                resultPanelRects.Clear();
                LastActivityMediaRect = default;
                LastContentFrameRect = default;
                presentedStats.Clear();
                PresentedActivityResultText = "";
                PresentedActivityDescription = "";
                PresentedResultAnimationProgress = resultAnimationProgress;
                PresentedScreenOpacity = viewOpacity;
                PresentedScreenOffsetY = viewOffsetY;
                RenderedSlotCount = RenderedModeCount = RenderedPopupActivityCount = 0;
            }
            Matrix4x4 oldMatrix = GUI.matrix;
            Color oldColor = GUI.color;
            bool oldEnabled = GUI.enabled;
            GUI.color = Color.white;
            if(IsManualExplorationMapVisible && manualExplorationView?.MapTexture!=null)
                SceneUiDrawing.DrawTexture(new Rect(0,0,Screen.width,Screen.height),manualExplorationView.MapTexture,ScaleMode.ScaleAndCrop,"DrawManualExplorationMap");
            else if(sceneBackgroundSprite==null && backgroundImage==null)SceneUiDrawing.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), pageTexture, ScaleMode.StretchToFill, "DrawLifeFallback");
            if(!IsManualExplorationMapVisible && sceneBackgroundSprite!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,Screen.width,Screen.height),sceneBackgroundSprite,ScaleMode.ScaleAndCrop,"DrawLifeBackground");
            else if (!IsManualExplorationMapVisible && backgroundImage != null)
                SceneUiDrawing.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backgroundImage, ScaleMode.ScaleAndCrop,"DrawLifeBackground");
            if (TryDrawCoreXpRewardPresentation())
            {
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;
                return;
            }
            if(IsExplorationRecoveryPending)
            {
                if(sceneUi!=null)sceneUi.ContentOpacity=1;
                DrawExplorationRecovery();
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;
                return;
            }
            if (IsBirthdayPresentation)
            {
                DrawBirthdayPresentation();
                GUI.matrix=oldMatrix; GUI.color=oldColor; GUI.enabled=oldEnabled;
                return;
            }
            if (IsFinalePresentation)
            {
                DrawFinalePresentation();
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;
                DrawLocalPresentationBlack();return;
            }
            if(IsWorldPresentation)
            {
                DrawWorldPresentation();
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;
                return;
            }
            if(IsMemorySupplyPresentation)
            {
                DrawMemorySupplyPresentation();
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;return;
            }
            if(IsCallbackPresentation)
            {
                DrawCallbackPresentation();
                GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;return;
            }
            if (IsVisitPresentation || IsChiefDialogueScene)
            {
                if(authoredDialogue!=null && authoredDialogue.Active)DrawAuthoredLifeDialogue();
                else if (IsChiefDialogueScene) DrawFullChiefOnboarding();
                else DrawFullVisit();
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
                GUI.enabled = oldEnabled;
                DrawLocalPresentationBlack();
                return;
            }
            DrawLocalPresentationDim();
            GUI.matrix = BaseViewMatrix();
            HandleEscape();
            Rect popupRect = ActivityPopupRect();
            bool trainingScreen = activityPopupOpen && HasSelectedActivities();
            if (activityPopupOpen && !trainingScreen && !popupRect.Contains(Event.current.mousePosition) &&
                (Event.current.type == EventType.MouseDown || Event.current.type == EventType.ScrollWheel)) Event.current.Use();


            if ((!activityPopupOpen || trainingScreen) && !resultContentTransition) ApplyViewPresentation(CommonContentFrame().center);
            GUI.enabled = oldEnabled && (!activityPopupOpen || trainingScreen) && !IsScreenTransitioning && !ShouldPresentTrustNotice;
            if (PresentChiefOnboarding) DrawChiefOnboarding();
            else if (trainingScreen) DrawTrainingScreen();
            else switch (currentScreen)
            {
                case PlanScreen.Home: DrawHomeScreen(); break;
                case PlanScreen.Stats: case PlanScreen.Items: case PlanScreen.Relations: case PlanScreen.MemoryCards: DrawHomeDetailScreen(); break;
                case PlanScreen.ActivityKinds: DrawActivityKindsScreen(); break;
                case PlanScreen.Results: DrawResultsScreen(); break;
                case PlanScreen.Quests: DrawTrustQuestScreen(); break;
                case PlanScreen.Exploration: DrawExplorationScreen(); break;
                case PlanScreen.TrustHandover: DrawTrustHandoverScreen(); break;
                default: DrawCalendarScreen(); break;
            }
            GUI.enabled = oldEnabled && !IsScreenTransitioning;
            if (activityPopupOpen && !trainingScreen)
            {
                GUI.matrix = BaseViewMatrix();
                GUI.color = new Color(1, 1, 1, viewOpacity);
                SceneUiDrawing.DrawTexture(new Rect(0, 0, viewWidth, viewHeight), overlayTexture, ScaleMode.StretchToFill,"DrawActivityPickerDim");
                ApplyViewPresentation(popupRect.center);
                DrawActivityPopup(popupRect);
            }
            GUI.enabled = oldEnabled;
            GUI.matrix = BaseViewMatrix();
            if (!ShouldPresentTrustNotice) DrawChiefGuidePresentation();
            DrawTrustNotices();
            DrawDemoFeedbackOverlays();
            // Submit HUD and footer after the complete map dim; the scenery stays dim behind them.
            if(IsVisitMapPresentation){PageBody("");DrawVisitMapBackButton(GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1));}
            GUI.matrix = oldMatrix;
            DrawVisitReturnFade();
            DrawLocalPresentationBlack();
            GUI.color = oldColor;
        }

        private Matrix4x4 BaseViewMatrix() => Matrix4x4.TRS(viewOrigin, Quaternion.identity, new Vector3(viewScale, viewScale, 1));

        private void BeginViewReveal()
        {
            resultContentTransition = false;
        }

        private void CalculateViewPresentation(){viewOpacity=1;viewOffsetY=0;viewPopScale=1;}

        private void ApplyViewPresentation(Vector2 pivot)
        {
            GUI.matrix = BaseViewMatrix() * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y + viewOffsetY, 0)) *
                Matrix4x4.Scale(new Vector3(viewPopScale, viewPopScale, 1)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0));
            GUI.color = new Color(1, 1, 1, viewOpacity);
        }

        private Rect CommonContentFrame()
        {
            const float top = 94;
            Rect available = new Rect(20, top, viewWidth - 40, Mathf.Min(viewHeight - top - 24, UDT3.UI.GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1).y-top-12));
            float width = Mathf.Min(676, available.width);
            float height = Mathf.Min(currentScreen == PlanScreen.Results ? 56 + (300 - 56) * 1.5f : 300, available.height);
            return new Rect(available.center.x - width * .5f, available.center.y - height * .5f, width, height);
        }

        private Rect ContentFrame()
        {
            Rect frame = CommonContentFrame();
            if (Event.current.type == EventType.Repaint) LastContentFrameRect = ScreenRect(frame);
            return frame;
        }

        private static Rect FrameContent(Rect frame) => new Rect(frame.x, frame.y, frame.width, frame.height - 56);
        private static Rect FrameActions(Rect frame) => new Rect(frame.x, frame.yMax - 40, frame.width, 40);

        private void ObserveResults(bool newActivity=false)
        {
            int count = settlement == null ? 0 : settlement.Receipts.Count;
            if (ReferenceEquals(visualPlan, plan) && visualReceiptCount == count) return;
            visualPlan = plan;
            visualReceiptCount = count;
            resultActivitySlot = count == 0 ? 0 : settlement.Receipts[count - 1].SlotIndex;
            // A loaded/previously viewed receipt stays settled; only a newly applied slot plays its days.
            growthAnimationStart = Time.realtimeSinceStartupAsDouble - (newActivity ? 0 : CurrentResultAnimationDuration);
            activityDayLastTick = Time.realtimeSinceStartupAsDouble;
            visitExitFailure = "";
            visitResultReady = false;
            visitResultFadeStart = -1;
            visitPreview = null;
            ResetVisitPurchasePresentation();
            routineDialogue = null;
            visitPrelude = null;
            visitGreeting = null;
            IsRoutineDialogueUnavailable = false;
            CurrentVisitFacts = null;
            situationCandidates.Clear();
            if (count > 0)
            {
                PlanActivityCard activity = catalog.FindCard(ResultActivityId(resultActivitySlot));
                if (activity != null && activity.EffectiveVisitsPerHalfMonth > 0)
                {
                    BindRoutineDialogue(activity, resultActivitySlot);
                    BindVisitPrelude(activity,resultActivitySlot,newActivity);
                    IsRoutineDialogueUnavailable = IsCurrentVisitAbsent || (routineDialogue == null && HasApprovedRoutineContent(activity));
                    // Final manuscripts replace older activity-planning NPC quotations.
                    // An unconnected revisit may advance the itinerary, but supplies no invented dialogue or completion.
                    string text = IsRoutineDialogueUnavailable ? "" : ResultTextAt(resultActivitySlot, activity);
                    visitPreview = new VisitDialoguePreview(string.IsNullOrWhiteSpace(text)
                        ? Array.Empty<string>() : new[] { text });
                    BindVisitGreeting(activity);
                    if (lifeRunState?.MemoryState?.ContainsGlobalTag(VisitResultReadyTag(resultActivitySlot)) == true)
                    {
                        visitResultReady = true;
                        visitGreetingReviewed = true;
                        visitPreview?.TryClose();
                        visitPurchaseReviewed = true;
                    }
                }
            }
            visitEntryStart = Time.realtimeSinceStartupAsDouble;
            visitExitAction = null;
            visitExitBlackPresented = false;
            visitExitStart = -1;
        }

        private Rect PageBody(string heading)
        {
            Matrix4x4 contentMatrix = GUI.matrix;
            Color contentColor = GUI.color;
            GUI.matrix = BaseViewMatrix();
            GUI.color = Color.white;
            float resourceBoxWidth=((372f-16)/3)*.8f;
            float resourceWidth=Mathf.Min(resourceBoxWidth*3+16,viewWidth-40);
            var dateStyle=new GUIStyle(centeredBody){fontSize=26,wordWrap=false,alignment=TextAnchor.MiddleCenter};
            float dateWidth=Mathf.Ceil(new GUIStyle(dateStyle){fontSize=45}.CalcSize(new GUIContent(DateLabel())).x)/(1920f/1120f)+10;
            var dateBox=new Rect(24,15,dateWidth+30,54);Box(dateBox,resourcePanel);
            var nameBox=new Rect((viewWidth-resourceBoxWidth)*.5f,15,resourceBoxWidth,54);Box(nameBox,resourcePanel);
            Label(new Rect(dateBox.x+4,dateBox.y,dateBox.width-8,dateBox.height),DateLabel(),dateStyle);
            string name=player.PlayerName;var elements=new System.Collections.Generic.List<string>();
            var iterator=System.Globalization.StringInfo.GetTextElementEnumerator(name ?? "");while(iterator.MoveNext())elements.Add(iterator.GetTextElement());
            while(centeredBody.CalcSize(new GUIContent(name)).x>nameBox.width-18 && elements.Count>0){elements.RemoveAt(elements.Count-1);name=string.Concat(elements)+"…";}
            SceneUiDrawing.Label(new Rect(nameBox.x+9,nameBox.y,nameBox.width-18,nameBox.height),name,centeredBody,"PlayerNameHeader");
            Rect resourceArea = new Rect(viewWidth-82-resourceWidth,15,resourceWidth,54);
            DrawResourceHeader(resourceArea);
            GUI.matrix = contentMatrix;
            GUI.color = contentColor;
            return new Rect(20, 94, viewWidth - 40, viewHeight - 118);
        }

        public int PlanningEnergyRemaining { get { int energy=player.EnergyBudgetCurrent;if(UsesLifeResources && plan!=null && settlement==null){for(int i=0;i<plan.SlotCount;i++){var id=plan.GetSlot(i);if(!string.IsNullOrEmpty(id))energy-=ResolveResources(id).EnergyCost;}}return Mathf.Max(0,energy);} }
        private void DrawResourceHeader(Rect area)
        {
            float width = (area.width - 16) / 3;
            int gold = player.Gold, energy = PlanningEnergyRemaining, fatigue = player.Fatigue;
            if (currentScreen == PlanScreen.Results && UsesLifeResources && settlement != null &&
                resultActivitySlot >= 0 && resultActivitySlot < settlement.Receipts.Count)
            {
                PlanXpReceipt receipt = settlement.Receipts[resultActivitySlot];
                ActivityResourceChange change = receipt.HasResources ? receipt.ResourceChange : null;
                // A Core reward may change the endpoint. Never rewind that newer state for a receipt animation.
                if (change != null && gold == change.AfterGold && energy == change.AfterEnergy && fatigue == change.AfterFatigue)
                {
                    gold = AnimatedResourceValue(change.BeforeGold, change.AfterGold);
                    energy = AnimatedResourceValue(change.BeforeEnergy, change.AfterEnergy);
                    fatigue = AnimatedResourceValue(change.BeforeFatigue, change.AfterFatigue);
                }
            }
            int nextBudget = configuredResources == null ? 0 : configuredResources.GetEnergyBudget(fatigue);
            int level = configuredResources == null ? 0 : Mathf.Clamp(configuredResources.GetFatigueLevel(fatigue),0,3);
            Color fatigueColor = fatigueColors[level];
            if (Event.current.type == EventType.Repaint)
            {
                PresentedFatigueLevel = level;
                PresentedNextEnergyBudget = nextBudget;
                PresentedFatigueColor = fatigueColor;
                PresentedGold = gold;
                PresentedEnergy = energy;
                PresentedFatigue = fatigue;
            }
            for (int i = 0; i < 3; i++)
            {
                if(currentScreen==PlanScreen.Exploration && i!=2)continue;
                Rect rect = new Rect(area.x + i * (width + 8), area.y, width, area.height);
                Box(rect, resourcePanel);
                if(i==0)demoEnergyHeader=rect;else if(i==1)demoFatigueHeader=rect;
                if (Event.current.type == EventType.Repaint)
                    resourceHeaderRects.Add(ScreenRect(rect));
                Color accent = i == 0 ? energyColor : i == 1 ? fatigueColor : goldColor;
                float goldPulse = i == 0 ? EnergyShortagePulse : i == 2 ? GoldShortagePulse : 0;
                if (i == 0 || i == 2) accent = Color.Lerp(accent, new Color(.88f, .18f, .23f), goldPulse);
                string label = i == 0 ? "기력" : i == 1 ? "피로" : "소지 금액";
                string value = i == 2 ? $"{gold} G" : !UsesLifeResources ? "—" : i == 0
                    ? $"{energy}/{progression.ResourceBudgetLimit}"
                    : $"{fatigue} · {fatigueLabels[level]}";
                var numberStyle = (i == 0 || i == 2) && goldPulse > 0 ? new GUIStyle(resourceValue) {
                    fontSize = Mathf.RoundToInt(resourceValue.fontSize * (1 + .125f * goldPulse))
                } : resourceValue;
                SetTextColors(numberStyle, accent);
                Label(new Rect(rect.x + 9, rect.y + 4, rect.width - 18, 20), label, resourceLabel);
                Label(new Rect(rect.x + 9, rect.y + 27, rect.width - 18, 23), value, numberStyle);
                if (i == 0 && Event.current.type == EventType.Repaint)
                { PresentedEnergyAlertScale = 1 + .125f * goldPulse; PresentedEnergyAlertColor = accent; }
                if (i == 2 && Event.current.type == EventType.Repaint)
                { PresentedGoldAlertScale = 1 + .125f * goldPulse; PresentedGoldAlertColor = accent; }
            }
        }

        private int AnimatedResourceValue(int before, int after) => resultAnimationProgress >= 1 ? after :
            (int)Math.Round(before + ((double)after - before) * resultAnimationProgress, MidpointRounding.AwayFromZero);

        private void DrawCalendarScreen()
        {
            PageBody("이번 달 일정");
            Rect frame = ContentFrame();
            Rect area = FrameContent(frame);
            const float gap = 12;
            float calendarWidth = (area.width - gap) * .61f;
            DrawMonthCalendar(new Rect(area.x, area.y, calendarWidth, area.height));
            Rect activityArea = new Rect(area.x + calendarWidth + gap, area.y, area.width - calendarWidth - gap, area.height);
            Box(activityArea, glassCard);
            Rect slots = Inset(activityArea, 10);
            float h = (slots.height - (plan.SlotCount - 1) * 8) / plan.SlotCount;
            for (int i = 0; i < plan.SlotCount; i++)
            {
                Rect rect = new Rect(slots.x, slots.y + i * (h + 8), slots.width, h);
                PlanActivityCard activity = catalog.FindCard(plan.GetSlot(i));
                GUIStyle style = activity == null ? emptyCard : ModeStyle(activity.ModeId.Value);
                if (IsChiefGuidedSelectionPending && !IsChiefFirstGuidePopupOpen && i == ChiefGuideSlotIndex)
                    RegisterChiefGuideTarget(rect);
                bool before = GUI.enabled;
                GUI.enabled = before && (CanEdit() || IsChiefOnboardingPending) && !IsChiefGuidedSlotLocked(i);
                if (Button(rect, "", style)) { int index = i; QueueView(() => OpenSlotPicker(index)); }
                GUI.enabled = before;
                if (activity == null) Label(Inset(rect, 6), SlotLabel(i), centeredBody);
                else
                {
                    string birthdayPreview=BirthdayPlanBonusPreviewText(i);
                    if(string.IsNullOrEmpty(birthdayPreview)) Label(Inset(rect,6),PlanActivityName(i),centeredBody);
                    else
                    {
                        Label(new Rect(rect.x+6,rect.y+3,rect.width-12,rect.height-24),PlanActivityName(i),centeredBody);
                        Label(new Rect(rect.x+6,rect.yMax-23,rect.width-12,20),birthdayPreview,centeredSmall,"BirthdayPlanBonusPreview");
                    }
                    if (IsChiefGuidedSlotLocked(i)) DrawActivityLock(new Rect(rect.xMax - 20, rect.y + 8, 10, 12), 1);
                }
                if (Event.current.type == EventType.Repaint) RenderedSlotCount++;
            }
            Rect actions = FrameActions(frame);
            float half = (actions.width - gap) / 2;
            Rect cancel = new Rect(actions.x, actions.y, half, actions.height);
            if (BottomButton(cancel, "뒤로가기", quietButton)) QueueView(() => CancelSchedule());
            bool enabledBefore = GUI.enabled;
            GUI.enabled = enabledBefore && CanExecutePlan;
            string executeLabel = "계획 실행";
            if (UsesLifeResources && FilledSlotCount() == plan.SlotCount &&
                !progression.TryPreviewResourcePlan(out _, out PlanXpSettlementFailure reason))
                executeLabel = reason == PlanXpSettlementFailure.InsufficientEnergy ? "기력이 부족해요" :
                    reason == PlanXpSettlementFailure.InsufficientGold ? "골드가 부족해요" : "계획을 확인해 주세요";
            if (BottomButton(new Rect(cancel.xMax + gap, cancel.y, half, actions.height), executeLabel, primaryButton))
                Queue(() => StartActivityTransition(() => ExecuteSelectedPlan()));
            GUI.enabled = enabledBefore;
        }

        private void DrawMonthCalendar(Rect area)
        {
            Box(area, glassCard);
            Rect inner = Inset(area, 10);
            LifeCalendarDate date = CurrentDate;
            int days = calendar.DaysInMonth(date.Month);
            int firstWeekday = (int)calendar.GetDayOfWeek(date.CalendarYear, date.Month, 1);
            int start = date.Half == 1 ? 1 : 16;
            int end = date.Half == 1 ? 15 : days;
            string[] weekdays = { "일", "월", "화", "수", "목", "금", "토" };
            float width = inner.width / 7;
            float gridY = inner.y + 25;
            int weeks = (firstWeekday + days + 6) / 7;
            float height = (inner.height - 25) / weeks;
            Color incoming = GUI.color;
            for (int column = 0; column < 7; column++)
            {
                GUI.color = incoming * (column == 0 ? new Color(.8f, .45f, .45f) : column == 6 ? new Color(.45f, .6f, .8f) : Color.white);
                Label(new Rect(inner.x + column * width, inner.y, width, 20), weekdays[column], centeredSmall);
            }
            GUI.color = incoming;
            for (int day = 1; day <= days;)
            {
                int cell = firstWeekday + day - 1;
                bool active = day >= start && day <= end;
                int slot = CalendarSlotForDay(day, days);
                int last = day;
                while (last < days && (firstWeekday + last) / 7 == cell / 7 &&
                    (last < 15) == (day < 16) && CalendarSlotForDay(last + 1, days) == slot) last++;
                Rect segment = new Rect(inner.x + cell % 7 * width + 3, gridY + cell / 7 * height + 3,
                    (last - day + 1) * width - 6, height - 6);
                string activityId = active && slot < plan.SlotCount ? plan.GetSlot(slot) :
                    day < start && slot < progression.PreviousPlanActivityIds.Count ? progression.PreviousPlanActivityIds[slot] : "";
                PlanActivityCard cardData = catalog.FindCard(activityId);
                GUIStyle style = cardData == null ? emptyCard : ModeStyle(cardData.ModeId.Value);
                if (active)
                {
                    if (IsChiefGuidedSelectionPending && !IsChiefFirstGuidePopupOpen && slot == ChiefGuideSlotIndex)
                        RegisterChiefGuideTarget(segment);
                    bool enabledBefore = GUI.enabled;
                    GUI.enabled = enabledBefore && (CanEdit() || IsChiefOnboardingPending) && slot < plan.SlotCount && !IsChiefGuidedSlotLocked(slot);
                    int selectedDay = day;
                    if (Button(segment, "", style)) QueueView(() => OpenCalendarDay(selectedDay));
                    GUI.enabled = enabledBefore;
                }
                else if (day < start) Box(segment, cardData == null ? style : CompletedCalendarStyle(cardData.ModeId.Value));
                for (int number = day; number <= last; number++) {
                    if(IsCoreCalendarMarker(date,number)) { Rect star=new Rect(inner.x+(cell%7+number-day)*width+width*.18f,gridY+cell/7*height+height*.18f,width*.64f,height*.64f); Color tint=GUI.color;GUI.color=new Color(1,.83f,.19f);SceneUiDrawing.DrawTexture(star,HomeTrustStar(),ScaleMode.ScaleToFit,"CoreEventDateStar");GUI.color=tint; }
                    Label(new Rect(inner.x + (cell % 7 + number - day) * width, gridY + cell / 7 * height,
                        width, height), number.ToString(), centeredSmall);
                }
                day = last + 1;
            }
            GUI.color = incoming;
        }

        public static int CalendarSlotForDay(int day, int daysInMonth)
        {
            int offset = day <= 15 ? day - 1 : day - 16;
            if (day > 15 && daysInMonth == 28) return offset < 4 ? 0 : 1 + (offset - 4) / 3;
            return Mathf.Min(3, offset / 4);
        }

        public bool OpenCalendarDay(int day)
        {
            int days = calendar.DaysInMonth(CurrentDate.Month);
            if (currentScreen != PlanScreen.Calendar || day < 1 || day > days ||
                (day <= 15 ? 1 : 2) != CurrentDate.Half) return false;
            return OpenSlotPicker(CalendarSlotForDay(day, days));
        }

        private void DrawActivityKindsScreen()
        {
            PageBody("무엇을 해 볼까요?");
            Rect frame = ContentFrame();
            Rect area = FrameContent(frame);
            const float gap = 10;
            int columns = Mathf.Max(1,catalog.Modes.Count);
            float gridWidth = Mathf.Min(976,viewWidth-96);
            float w = (gridWidth - (columns - 1) * gap) / columns;
            modeTitle.fontSize = 16;
            modeTitle.alignment = TextAnchor.MiddleCenter;
            modeTitle.wordWrap = true;
            const float titleHeight = 44;
            const float h = 212;
            float gridX = (viewWidth-gridWidth)*.5f;
            float gridY = area.center.y-h*.5f;
            for (int i = 0; i < catalog.Modes.Count; i++)
            {
                PlanActivityMode mode = catalog.Modes[i];
                Rect rect = new Rect(gridX + i * (w + gap), gridY, w, h);
                bool modeEnabled = IsActivityModeOpen(mode.ModeId.Value);
                bool modeInput = GUI.enabled;
                Color modeColor = GUI.color;
                DrawChiefGuideHighlight(rect,mode.ModeId.Value);
                GUI.enabled = modeInput && modeEnabled;
                if (!modeEnabled) GUI.color = new Color(modeColor.r, modeColor.g, modeColor.b, modeColor.a * .4f);
                if (Button(rect, "", ModeStyle(mode.ModeId.Value)))
                {
                    string id = mode.ModeId.Value;
                    QueueView(() => { if (IsChiefOnboardingPending) OpenChiefOnboardingVisitPicker(); else { popupPage = 0; ChooseActivityKind(id); } }, false);
                }
                DrawActivityKindIcon(rect,i);
                Label(new Rect(rect.x + 8, rect.y + 120, rect.width - 16, titleHeight), mode.DisplayName, modeTitle);
                DrawActivityMenuBadge(new Rect(rect.center.x-12,rect.yMax-32,24,24),mode.ModeId.Value);
                GUI.enabled = modeInput;
                GUI.color = modeColor;
                if (Event.current.type == EventType.Repaint)
                {
                    RenderedModeCount++;
                    activityModeRects.Add(ScreenRect(rect));
                }
            }
            float half = (gridWidth - gap) / 2;
            Rect back = UDT3.UI.GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,2);
            Rect clear = UDT3.UI.GameFooterLayout.LogicalRect(viewWidth,viewHeight,1,2);
            if (Event.current.type == EventType.Repaint)
            {
                activityKindActionRects.Add(ScreenRect(back));
                activityKindActionRects.Add(ScreenRect(clear));
            }
            bool guideBefore=GUI.enabled;GUI.enabled=guideBefore&&!IsChiefScheduleGuideBlocking;
            if (BottomButton(back, "뒤로가기", quietButton)) QueueView(() => BackToCalendar());
            GUI.enabled=guideBefore;
            bool before = GUI.enabled;
            GUI.enabled = before && CanEdit() && !IsChiefScheduleGuideBlocking && !string.IsNullOrEmpty(plan.GetSlot(selectedSlot));
            if (BottomButton(clear, "이 자리 비우기", button))
                QueueView(() => { if (ClearSelectedSlot()) BackToCalendar(); });
            GUI.enabled = before;
        }

        private Rect ScreenRect(Rect rect)
        {
            Vector3 first = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMin, rect.yMin, 0));
            Vector3 last = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMax, rect.yMax, 0));
            return Rect.MinMaxRect(first.x, first.y, last.x, last.y);
        }

        private bool HasSelectedActivities()
        {
            foreach (PlanActivityCard activity in catalog.Cards)
                if (IsListedActivity(activity)) return true;
            return false;
        }

        private bool IsListedActivity(PlanActivityCard activity) =>
            activity.ModeId.Value == selectedModeId &&
            activity.ActivityId.Value != FriendRestPresentation.ActivityId &&
            (!IsChiefOnboardingPending || activity.OwnerNpcId.Value == "NPC_CHIEF") &&
            ((selectedModeId != "LEARN" && selectedModeId != "WORK") || IsActivityAvailable(activity.ActivityId.Value));

        private string CompactActivityCost(PlanActivityCard activity)
        {
            string text = ActivityXpSummary(activity, " · ");
            if (!UsesLifeResources) return text;
            ActivityResourceInput cost = ResolveResources(activity.ActivityId.Value);
            return text + " · 기력" + cost.EnergyCost + " · 피로" + Signed(cost.FatigueDelta) +
                (cost.GoldDeltaBase == 0 ? "" : " · " + Signed(cost.GoldDeltaBase) + "G");
        }

        public static Rect ActivityGridCardRect(float width, float height, int count, int index)
        {
            const int columns = 4;
            const float gap = 6;
            float gridWidth = Mathf.Min(1060, width - 40);
            float cardWidth = (gridWidth - gap * 3) / columns * .8f + 10;
            // Two rows of long, gated cards need the available width on compact displays.
            if (count > 4 && count <= 8 && width <= 900)
                cardWidth = (gridWidth - gap * 3) / columns;
            float cardHeight = Mathf.Min(168, (height - 138 - gap * (Mathf.Max(1, (count + columns - 1) / columns) - 1)) / Mathf.Max(1, (count + columns - 1) / columns));
            int rows = Mathf.Max(1, (count + columns - 1) / columns);
            cardHeight -= 3;
            int row = index / columns;
            int rowCount = Mathf.Min(columns, count - row * columns);
            float rowWidth = rowCount * cardWidth + (rowCount - 1) * gap;
            float totalHeight = rows * cardHeight + (rows - 1) * gap;
            float centerY = (78 + height - 60) * .5f;
            return new Rect((width - rowWidth) * .5f + index % columns * (cardWidth + gap),
                centerY - totalHeight * .5f + row * (cardHeight + gap), cardWidth, cardHeight);
        }

        private string activityUnlockHint = "";
        private void DrawTrainingScreen()
        {
            if(selectedModeId==JointWorkPresentation.ModeId){DrawRequestWorkActivityScreen();return;}
            if (selectedModeId == "VISIT") { DrawVisitMap(); return; }
            if (selectedModeId == "TRAIN_SELF" || selectedModeId == "LEARN" || selectedModeId == "WORK" || selectedModeId == "REST_FRIEND")
            { DrawGrowthActivityCards(); return; }
            if(selectedModeId=="EXPLORE"){DrawExplorationDirectionCards();return;}
            if (Event.current.type == EventType.Repaint) ActivityCardTextFits = true;
            PageBody(catalog.FindMode(selectedModeId)?.DisplayName ?? "활동");
            var activities = new List<PlanActivityCard>();
            foreach (PlanActivityCard activity in catalog.Cards)
                if (IsListedActivity(activity)) activities.Add(activity);
            bool visitScreen = activities.Count > 0 && activities.TrueForAll(x => x.EffectiveVisitsPerHalfMonth > 0);
            int perPage = visitScreen ? 16 : Mathf.Clamp(Mathf.FloorToInt((viewHeight - 132) / 140), 1, 4) * 4;
            int pages = Mathf.Max(1, (activities.Count + perPage - 1) / perPage);
            int page = Mathf.Clamp(popupPage, 0, pages - 1);
            int count = Mathf.Min(perPage, activities.Count - page * perPage);
            var cardTitle = new GUIStyle(section) { fontSize = 16};
            var cardDescription = new GUIStyle(small) { fontSize = 16};
            var cardLock = new GUIStyle(small) { fontSize = 14};
            var cardCost = new GUIStyle(small) { fontSize = 14};
            var placeTitle = new GUIStyle(cardTitle) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
            float placeWidth = 0;
            foreach (PlanActivityCard item in activities)
                placeWidth = Mathf.Max(placeWidth, placeTitle.CalcSize(new GUIContent(item.Description)).x + 32);
            placeWidth = Mathf.Min(placeWidth, (viewWidth - 72) / 5);
            float placeHeight = Mathf.Max(44, placeTitle.CalcHeight(new GUIContent("마을 광장"), placeWidth - 16) + 20);
            for (int i = 0; i < count; i++)
            {
                PlanActivityCard activity = activities[page * perPage + i];
                // Keep paged long cards as tall/wide as the first page; a final row must not shrink.
                Rect rect = ActivityGridCardRect(viewWidth, viewHeight, pages > 1 ? perPage : count, i);
                if(selectedModeId == "LEARN")
                {
                    int rows=Mathf.Max(1,(count+3)/4);
                    float bottom=UDT3.UI.GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1).y-12;
                    float height=Mathf.Min(rect.height,(bottom-78-(rows-1)*6)/rows);
                    rect.y=78+i/4*(height+6);rect.height=height;
                }
                if (visitScreen)
                {
                    int row = i < 5 ? 0 : i < 9 ? 1 : 2;
                    int rowCount = IsChiefOnboardingPending ? 1 : row == 0 ? 5 : 4;
                    int column = i - (row == 0 ? 0 : row == 1 ? 5 : 9);
                    float rowWidth = rowCount * placeWidth + (rowCount - 1) * 8;
                    float totalHeight = IsChiefOnboardingPending ? placeHeight : placeHeight * 3 + 16;
                    rect = new Rect((viewWidth - rowWidth) * .5f + column * (placeWidth + 8),
                        (78 + viewHeight - 60 - totalHeight) * .5f + row * (placeHeight + 8), placeWidth, placeHeight);
                }
                bool available = IsChiefOnboardingPending ? activity.OwnerNpcId.Value == "NPC_CHIEF" : IsActivityAvailable(activity.ActivityId.Value);
                bool cardInput = GUI.enabled;
                Color cardColor = GUI.color;
                GUI.enabled = cardInput && available;
                if (!available) GUI.color = new Color(cardColor.r, cardColor.g, cardColor.b, cardColor.a * .4f);
                if (Button(rect, "", available ? ModeStyle(selectedModeId) : quietButton))
                {
                    if (available) { string id = activity.ActivityId.Value; QueueView(() => { if (IsChiefOnboardingPending) StartChiefOnboarding(); else PickActivityAndReturn(id); }); }
                    else activityUnlockHint = activity.UnlockHint;
                }
                GUI.enabled = cardInput;
                if (!available && rect.Contains(Event.current.mousePosition)) activityUnlockHint = activity.UnlockHint;
                Color originalContentColor = GUI.contentColor;
                if (!available) GUI.contentColor = originalContentColor * new Color(1, 1, 1, .52f);
                if (visitScreen)
                {
                    Rect titleRect = new Rect(rect.x + 8, rect.y, rect.width - 16, rect.height);
                    Label(titleRect, activity.Description, placeTitle);
                    GUI.contentColor = originalContentColor;
                    GUI.color = cardColor;
                    if (Event.current.type == EventType.Repaint)
                    {
                        if (placeTitle.CalcSize(new GUIContent(activity.Description)).x > titleRect.width)
                            ActivityCardTextFits = false;
                        RenderedPopupActivityCount++;
                    }
                    continue;
                }
                if (selectedModeId == "LEARN")
                {
                    DrawLearnCardContent(rect, activity, available, cardColor, originalContentColor);
                    GUI.contentColor = originalContentColor;
                    GUI.color = cardColor;
                    if (Event.current.type == EventType.Repaint) RenderedPopupActivityCount++;
                    continue;
                }
                float titleHeight = cardTitle.CalcHeight(new GUIContent(activity.DisplayName), rect.width - 16);
                float textY = rect.y + (visitScreen ? 5 : 11);
                Label(new Rect(rect.x + 8, textY, rect.width - 16, titleHeight), activity.DisplayName, cardTitle);
                textY += titleHeight + (visitScreen ? 2 : 4);
                float descriptionHeight = cardDescription.CalcHeight(new GUIContent(activity.Description), rect.width - 16);
                Label(new Rect(rect.x + 8, textY, rect.width - 16, descriptionHeight), activity.Description, cardDescription);
                textY += descriptionHeight;
                float costHeight = cardCost.CalcHeight(new GUIContent(CompactActivityCost(activity)), rect.width - 16);
                float costY = rect.yMax - (visitScreen ? 5 : 8) - costHeight;
                bool contentFits = textY + 3 <= costY;
                if (!available)
                {
                    float lockHeight = cardLock.CalcHeight(new GUIContent(activity.LockReason), rect.width - 31);
                    float lockY = textY + (costY - textY - lockHeight) * .5f;
                    DrawActivityLock(new Rect(rect.x + 9, lockY + 3, 10, 12));
                    Label(new Rect(rect.x + 23, lockY, rect.width - 31, lockHeight), activity.LockReason, cardLock);
                    contentFits = lockY >= textY + 3 && lockY + lockHeight <= costY - 3;
                }
                Label(new Rect(rect.x + 8, costY, rect.width - 16, costHeight), CompactActivityCost(activity), cardCost);
                GUI.contentColor = originalContentColor;
                GUI.color = cardColor;
                if (Event.current.type == EventType.Repaint && !contentFits) ActivityCardTextFits = false;
                if (Event.current.type == EventType.Repaint) RenderedPopupActivityCount++;
            }
            float gridWidth = (Mathf.Min(1060, viewWidth - 40) - 18) * .8f + 18 + 40;
            Rect actions = new Rect((viewWidth - gridWidth) * .5f, viewHeight - 48, gridWidth, 36);
            if (BottomButton(new Rect(actions.x, actions.y, 150, actions.height), "뒤로가기", quietButton))
                QueueView(() => { if (IsChiefOnboardingPending) { chiefVisitPicker=false;ShowScreen(PlanScreen.Home); } else CloseActivityPopup(); });
            if (pages > 1)
            {
                if (BottomButton(new Rect(actions.center.x - 70, actions.y, 120, actions.height), "이전", quietButton))
                    QueueView(() => popupPage = Mathf.Max(0, page - 1));
                if (BottomButton(new Rect(actions.xMax - 120, actions.y, 120, actions.height), "다음", quietButton))
                    QueueView(() => popupPage = Mathf.Min(pages - 1, page + 1));
            }
            else Label(new Rect(actions.x + 166, actions.y, actions.width - 166, actions.height),
                IsChiefOnboardingPending ? "먼저 촌장과 대화해 보세요." : string.IsNullOrEmpty(activityUnlockHint) ? "선택하면 달력으로 넘어갑니다." : activityUnlockHint, rightSmall);
        }

        private void DrawLearnCardContent(Rect rect, PlanActivityCard activity, bool available, Color normalColor, Color normalContentColor)
        {
            var titleStyle = new GUIStyle(section) { fontSize=16, alignment=TextAnchor.MiddleCenter, wordWrap=true };
            var infoStyle = new GUIStyle(small) { fontSize=14, alignment=TextAnchor.MiddleCenter, wordWrap=true };
            string title = activity.DisplayName.Trim();
            if(title.EndsWith("배우기", StringComparison.Ordinal)) title=title.Substring(0,title.Length-3).TrimEnd();
            title += "\n배우기";
            float width=rect.width-16;
            float titleHeight=titleStyle.CalcHeight(new GUIContent(title),width);
            Label(new Rect(rect.x+8,rect.y+8,width,titleHeight),title,titleStyle);
            ActivityResourceInput cost=ResolveResources(activity.ActivityId.Value);
            string costs=$"비용 {Mathf.Max(0,-cost.GoldDeltaBase)}G\n기력 {cost.EnergyCost}\n피로 {Signed(cost.FatigueDelta)}";
            float costHeight=infoStyle.CalcHeight(new GUIContent(costs),width);
            float costY=rect.yMax-costHeight-8;
            Label(new Rect(rect.x+8,costY,width,costHeight),costs,infoStyle);
            GUI.color=normalColor; GUI.contentColor=normalContentColor;
            float contentEnd=rect.y+8+titleHeight;
            if(!available)
            {
                string condition=string.IsNullOrEmpty(activity.LockReason) ? activity.UnlockHint : activity.LockReason;
                float hintHeight=infoStyle.CalcHeight(new GUIContent(condition),width-18);
                float hintY=contentEnd+(costY-contentEnd-hintHeight)*.5f;
                DrawActivityLock(new Rect(rect.x+9,hintY+3,10,12),1);
                Label(new Rect(rect.x+23,hintY,rect.width-31,hintHeight),condition,infoStyle);
                if(Event.current.type==EventType.Repaint && (hintY<contentEnd || hintY+hintHeight>costY))ActivityCardTextFits=false;
            }
            if(Event.current.type==EventType.Repaint && contentEnd>costY)ActivityCardTextFits=false;
        }

        private static void DrawActivityLock(Rect rect, float opacity = .65f)
        {
            // Draw the icon without relying on emoji glyph support in the selected font.
            Color previous = GUI.color;
            GUI.color = previous * new Color(.48f, .49f, .43f, opacity);
            float unitX = rect.width / 10, unitY = rect.height / 12;
            SceneUiDrawing.DrawTexture(new Rect(rect.x + 2 * unitX, rect.y, 6 * unitX, 2 * unitY), Texture2D.whiteTexture);
            SceneUiDrawing.DrawTexture(new Rect(rect.x + 2 * unitX, rect.y, 2 * unitX, 6 * unitY), Texture2D.whiteTexture);
            SceneUiDrawing.DrawTexture(new Rect(rect.x + 6 * unitX, rect.y, 2 * unitX, 6 * unitY), Texture2D.whiteTexture);
            SceneUiDrawing.DrawTexture(new Rect(rect.x, rect.y + 5 * unitY, 10 * unitX, 7 * unitY), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void DrawActivityPopup(Rect area)
        {
            Box(area, card);
            Rect inner = Inset(area, 22);
            PlanActivityMode mode = catalog.FindMode(selectedModeId);
            Label(new Rect(inner.x, inner.y, inner.width - 82, 42), mode == null ? "활동" : mode.DisplayName, section);
            if (Button(new Rect(inner.xMax - 72, inner.y, 72, 40), "닫기", quietButton)) QueueView(() => CloseActivityPopup());
            var activities = new List<PlanActivityCard>();
            foreach (PlanActivityCard activity in catalog.Cards)
                if (IsListedActivity(activity)) activities.Add(activity);
            float availableHeight = inner.height - 136;
            int perPage = Mathf.Max(1, Mathf.FloorToInt(availableHeight / 126));
            int pages = Mathf.Max(1, (activities.Count + perPage - 1) / perPage);
            int page = Mathf.Clamp(popupPage, 0, pages - 1);
            int end = Mathf.Min(activities.Count, (page + 1) * perPage);
            for (int i = page * perPage; i < end; i++)
            {
                PlanActivityCard activity = activities[i];
                Rect rect = new Rect(inner.x, inner.y + 60 + (i - page * perPage) * 126, inner.width, 116);
                if (Button(rect, "", ModeStyle(selectedModeId)))
                { string id = activity.ActivityId.Value; QueueView(() => PickActivityAndReturn(id)); }
                Label(new Rect(rect.x + 16, rect.y + 9, rect.width - 32, 30), activity.DisplayName, section);
                Label(new Rect(rect.x + 16, rect.y + 41, rect.width - 32, 38), activity.Description, small);
                Label(new Rect(rect.x + 16, rect.y + 84, rect.width - 32, 23), ActivityCostText(activity), small);
                if (Event.current.type == EventType.Repaint) RenderedPopupActivityCount++;
            }
            if (activities.Count == 0)
            {
                Label(new Rect(inner.x, inner.y + 90, inner.width, 42), "준비 중이에요", centeredTitle);
                Label(new Rect(inner.x + 8, inner.y + 145, inner.width - 16, 64),
                    "아직 고를 수 있는 활동이 없어요.\n다른 활동 종류를 둘러봐 주세요.", centeredBody);
            }
            if (pages > 1)
            {
                if (Button(new Rect(inner.x, inner.yMax - 76, 76, 34), "이전", quietButton)) QueueView(() => popupPage = Mathf.Max(0, page - 1));
                Label(new Rect(inner.x + 80, inner.yMax - 76, inner.width - 160, 34), $"{page + 1} / {pages}", centeredSmall);
                if (Button(new Rect(inner.xMax - 76, inner.yMax - 76, 76, 34), "다음", quietButton)) QueueView(() => popupPage = Mathf.Min(pages - 1, page + 1));
            }
            Label(new Rect(inner.x, inner.yMax - 29, inner.width, 29), "선택하면 달력으로 넘어갑니다.", centeredSmall);
        }

        private void DrawResultsScreen()
        {
            if (TryGetActivityDayReceipt(out var dayActivity, out var dayReceipt))
            { DrawActivityDayScreen(dayActivity, dayReceipt); return; }
            if (TryDrawRecoveryResults()) return;
            PageBody("이번 달의 기록");
            Rect frame = ContentFrame();
            Rect content = FrameContent(frame);
            content.y = (viewHeight - content.height) * .5f;
            float side = (content.width - 12) * .44f;
            Rect left = new Rect(content.x, content.y, side, content.height);
            Rect scene = new Rect(left.xMax + 12, content.y, content.width - side - 12, content.height);
            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(left));
                resultPanelRects.Add(ScreenRect(scene));
            }
            Box(left, glassCard);
            Rect inner = Inset(left, 10);
            float scheduleHeight = 32 + plan.SlotCount * 30;
            Rect schedule = new Rect(inner.x, inner.y, inner.width, scheduleHeight);
            DrawResultSchedule(schedule);
            DrawStatGauges(new Rect(inner.x, schedule.yMax + 16, inner.width, inner.yMax - schedule.yMax - 16));
            DrawActivityScene(scene);
            DrawResultActions(FrameActions(frame), true);
            if (Event.current.type == EventType.Repaint && settlement != null) SettlementDrawCount++;
            if (settlement == null && plan.IsConfirmed)
            {
                bool valid = plan.TryGetConfirmed(out _, out _);
                if (!valid)
                {
                    feedback = "활동 정보가 변경됐어요. 다시 편집해 활동을 골라 주세요.";
                    confirmationContentWasInvalid = true;
                }
                else if (confirmationContentWasInvalid)
                {
                    feedback = "활동 정보를 다시 확인했어요. XP를 반영하기 전에는 다시 편집할 수 있어요.";
                    confirmationContentWasInvalid = false;
                }
            }
        }

        private void DrawStatGauges(Rect area)
        {
            PlanGrowthPreview preview = null;
            bool previewing = currentScreen == PlanScreen.Results && (settlement == null || settlement.NextSlotIndex == 0) && TryPreviewGrowth(out preview);
            Label(new Rect(area.x, area.y, area.width, 26), "능력", section);
            if (previewing && Event.current.type == EventType.Repaint) GrowthDrawCount++;
            var stats = new List<string>();
            for (int slot = 0; slot < plan.SlotCount; slot++)
            {
                PlanActivityCard activity = catalog.FindCard(plan.GetSlot(slot));
                if (activity == null) continue;
                var input = settlement == null ? ResolveInput(activity.ActivityId.Value) : settlement.Entries[slot];
                foreach (var grant in input.XpGrants)
                    if (!string.IsNullOrEmpty(grant.StatId) && !stats.Contains(grant.StatId))
                        stats.Add(grant.StatId);
            }
            int columns = stats.Count > 3 || (area.width >= 330 && area.height < 130) ? Mathf.Min(2, stats.Count) : 1;
            columns = Mathf.Max(1, columns);
            int rows = Mathf.Max(1, (stats.Count + columns - 1) / columns);
            float rowHeight = (area.height - 31) / rows;
            float cellWidth = (area.width - 14 * (columns - 1)) / columns;
            for (int i = 0; i < stats.Count; i++)
            {
                string id = stats[i];
                if (!player.TryGetStatProgress(id, out int value, out int xp)) continue;
                double total = StatGrowthCalculator.CumulativeXpForValue(value, player.GrowthProfile) + xp;
                int beforeValue = value;
                long gained = 0;
                if (previewing)
                    foreach (StatGrowthPreview projected in preview.Stats)
                        if (string.Equals(projected.StatId, id, StringComparison.Ordinal))
                        { total = projected.Growth.TotalXp; gained = projected.AwardedXp; break; }
                if (currentScreen == PlanScreen.Results && settlement != null)
                {
                    PlanXpReceipt receipt = resultActivitySlot >= 0 && resultActivitySlot < settlement.Receipts.Count
                        ? settlement.Receipts[resultActivitySlot] : null;
                    // Core can legitimately change current state; animate only an unchanged receipt endpoint.
                    if (receipt != null)
                        foreach (var change in receipt.StatChanges)
                            if (string.Equals(change.StatId, id, StringComparison.Ordinal) &&
                                value == change.AfterValue && xp == change.AfterXp)
                            {
                                beforeValue = change.BeforeValue;
                                gained = change.AwardedXp;
                                double start = StatGrowthCalculator.CumulativeXpForValue(beforeValue, player.GrowthProfile) + change.BeforeXp;
                                total = start + (total - start) * resultAnimationProgress;
                                break;
                            }
                }
                StatGrowthResult shown = StatGrowthCalculator.Evaluate((long)Math.Floor(total), player.GrowthProfile);
                float fraction = shown.IsAtCap ? 1 : (float)((shown.XpIntoCurrentValue + total - Math.Floor(total)) / shown.XpToNextValue);
                if (Event.current.type == EventType.Repaint) presentedStats[id] = shown.Value + (shown.IsAtCap ? 0 : fraction);
                float y = area.y + 31 + i / columns * rowHeight;
                float x = area.x + i % columns * (cellWidth + 14);
                float labelHeight = Mathf.Min(23, Mathf.Max(13, rowHeight - 13));
                Label(new Rect(x, y, cellWidth * .56f, labelHeight),
                    gained > 0 ? $"{StatLabel(id)}  {beforeValue} → {shown.Value}" : $"{StatLabel(id)}  {shown.Value}", columns > 1 ? small : body);
                Label(new Rect(x + cellWidth * .56f, y, cellWidth * .44f, labelHeight),
                    shown.IsAtCap ? "MAX" : $"{shown.XpIntoCurrentValue}/{shown.XpToNextValue} XP", rightSmall);
                Rect track = new Rect(x, y + labelHeight + 3, cellWidth, Mathf.Min(10, Mathf.Max(4, rowHeight - labelHeight - 7)));
                Box(track, gaugeTrack);
                if (fraction > 0)
                {
                    // Clip short fills: a nine-slice border must never draw outside the actual XP width.
                    if(SceneUiRenderer.Current!=null)
                        SceneUiDrawing.Box(new Rect(track.x,track.y,track.width*Mathf.Clamp01(fraction),track.height),GUIContent.none,gaugeFill);
                    else
                    {
                    GUI.BeginGroup(track);
                    float fillWidth = track.width * Mathf.Clamp01(fraction);
                    GUI.BeginGroup(new Rect(0, 0, fillWidth, track.height));
                    SceneUiDrawing.Box(new Rect(0, 0, Mathf.Max(12, fillWidth), track.height), GUIContent.none, gaugeFill);
                    GUI.EndGroup();
                    GUI.EndGroup();
                    }
                }
            }
        }

        private void DrawResultSchedule(Rect area)
        {
            Label(new Rect(area.x, area.y, area.width, 27), "일정", section);
            const int columns = 1;
            int rows = (plan.SlotCount + columns - 1) / columns;
            float h = (area.height - 32) / rows;
            float w = (area.width - (columns - 1) * 8) / columns;
            for (int i = 0; i < plan.SlotCount; i++)
            {
                string id = ResultActivityId(i);
                PlanActivityCard activity = catalog.FindCard(id);
                Rect row = new Rect(area.x + i % columns * (w + 8), area.y + 32 + h * (i / columns), w, h - 3);
                Box(row, scheduleQuiet);
                bool processed = settlement != null && i < settlement.Receipts.Count;
                bool current = processed && i == resultActivitySlot;
                if (processed && activity != null)
                {
                    GUIStyle style = scheduleQuiet;
                    for (int modeIndex = 0; modeIndex < catalog.Modes.Count; modeIndex++)
                        if (string.Equals(catalog.Modes[modeIndex].ModeId.Value, activity.ModeId.Value, StringComparison.Ordinal))
                            style = scheduleCards[modeIndex % scheduleCards.Length];
                    Color previous = GUI.color;
                    float reveal = current ? Mathf.SmoothStep(0, 1,
                        Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - growthAnimationStart) / .35f)) : 1;
                    GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * reveal);
                    SceneUiDrawing.Box(row, GUIContent.none, style);
                    GUI.color = previous;
                }
                Label(new Rect(row.x + 10, row.y, row.width - 78, row.height), $"{i + 1}. {PlanActivityName(i)}", scheduleText);
                Label(new Rect(row.xMax - 65, row.y, 55, row.height),
                    current && IsGrowthAnimationPlaying ? "확인 중" : processed ? "완료" : "대기", rightSmall);
            }
        }

        private void DrawActivityScene(Rect area)
        {
            Box(area, glassCard);
            Color stableColor = GUI.color;
            if (resultContentTransition) GUI.color = new Color(stableColor.r, stableColor.g, stableColor.b, stableColor.a * viewOpacity);
            Rect inner = Inset(area, 16);
            inner.height += 8;
            const float titleSpace = 32;
            Label(new Rect(inner.x, area.y + 10, inner.width, 27), "결과", section);
            int index = Mathf.Clamp(resultActivitySlot, 0, plan.SlotCount - 1);
            string id = ResultActivityId(index);
            PlanActivityCard activity = catalog.FindCard(id);
            bool hasResourceReceipt = settlement != null && index < settlement.Receipts.Count && settlement.Receipts[index].HasResources;
            string resultText = ResultTextAt(index, activity);
            float resultHeight = string.IsNullOrEmpty(resultText) ? 0 : centeredBody.CalcHeight(new GUIContent(resultText), inner.width);
            float proseHeight = Mathf.Max(32, resultHeight);
            float textHeight = titleSpace + 6 + proseHeight + 8 + 32 + 28;
            float mediaHeight = Mathf.Min(inner.width * 9f / 16f, inner.height - textHeight);
            float mediaWidth = mediaHeight * 16f / 9f;
            Rect media = new Rect(inner.center.x - mediaWidth * .5f, inner.y + titleSpace, mediaWidth, mediaHeight);
            if (Event.current.type == EventType.Repaint) LastActivityMediaRect = ScreenRect(media);
            Box(media, activity == null ? emptyCard : ModeStyle(activity.ModeId.Value));
            Texture2D texture = DemoExperiencePolicy.Enabled ? null : ResolveActivityTexture(id);
            if (texture != null) SceneUiDrawing.DrawTexture(media, texture, ScaleMode.ScaleToFit);
            else
            {
                if(DemoExperiencePolicy.Enabled) Label(media,"이미지 준비 중",centeredSmall,"ActivityResultPlaceholder");
                float size = DemoExperiencePolicy.Enabled ? 0 : Mathf.Clamp(media.height * .30f, 22, 44);
                float bounce = Mathf.Sin((float)Time.realtimeSinceStartupAsDouble * 2) * 3;
                SceneUiDrawing.DrawTexture(new Rect(media.center.x - size * .5f, media.center.y - size * .5f + bounce, size, size), decorationTexture);
            }
            float textY = media.yMax + 6;
            if (resultHeight > 0)
                ResultLabel(new Rect(inner.x, textY, inner.width, proseHeight), resultText, centeredBody);
            textY += proseHeight + 8;
            Label(new Rect(inner.x, textY, inner.width, 26), "보상", section);
            textY += 32;
            bool completed = settlement != null && index < settlement.Receipts.Count;
            int xp = completed ? settlement.Receipts[index].TotalAwardedXp : settlement != null
                ? settlement.Entries[index].TotalXp : activity == null ? 0 : ResolveInput(activity.ActivityId.Value).TotalXp;
            string detail = (completed ? "" : "예상 ") + Signed(xp) + " XP";
            if (completed && activity != null && activity.FamiliarityGain > 0)
                detail += " · 익숙함 +" + activity.FamiliarityGain;
            string gold = hasResourceReceipt ? Signed(settlement.Receipts[index].ResourceChange.GoldDelta) + " G" : "— G";
            ResultLabel(new Rect(inner.x, textY, inner.width * .5f, 28), detail, centeredSmall);
            ResultLabel(new Rect(inner.center.x, textY, inner.width * .5f, 28), gold, centeredSmall);
            if (Event.current.type == EventType.Repaint)
                PresentedActivityResultText = resultText;
            GUI.color = stableColor;
        }

        private void ResultLabel(Rect rect, string text, GUIStyle style)
        {
            if(currentScreen==PlanScreen.Results && (visitGreeting!=null || routineDialogue!=null || HasPendingVisitPrelude || IsChiefOnboardingPending)){
                style=DialogueVisuals.TextStyle(style);
                while(style.fontSize>10 && style.CalcHeight(new GUIContent(FullVisitText()),rect.width)>rect.height)style.fontSize--;
            }
            Label(rect, text, style);
            if (Event.current.type == EventType.Repaint) activityResultLabels.Add(text);
        }

        // Independent full-screen presentation; settlement/receipts remain owned by progression.
        private double visitEntryStart, visitExitStart = -1, visitReturnStart = -1;
        private Action visitExitAction;
        private VisitDialoguePreview visitPreview;
        private string visitExitFailure = "";
        private bool visitResultReady;
        private string VisitResultReadyTag(int slot) => "TAG_UI_VISIT_RESULT_READY_" + HalfMonthOffset + "_" + slot;
        public bool IsVisitResultPresentation => visitResultReady && currentScreen == PlanScreen.Results &&
            settlement != null && resultActivitySlot >= 0 && resultActivitySlot < settlement.Receipts.Count &&
            catalog.FindCard(ResultActivityId(resultActivitySlot))?.ModeId.Value == "VISIT";
        public int VisitDialogueLineIndex => visitPreview?.LineIndex ?? 0;
        public int VisitDialogueLineCount => visitPreview?.LineCount ?? 0;
        public bool IsVisitPresentation => !visitResultReady && !visitPausedForAffinity && currentScreen == PlanScreen.Results && settlement != null &&
            settlement.Receipts.Count > 0 && catalog.FindCard(ResultActivityId(resultActivitySlot))?.EffectiveVisitsPerHalfMonth > 0;
        public bool IsVisitDialogueVisible => IsVisitPresentation && DialogueSceneFrame.ContentAlpha > 0;
        public string CurrentPresentationNpcId => IsBirthdayPresentation ? "" : IsExplorationRecoveryPending ? ExplorationSlotSession.RecoveryNpcId :
            currentScreen == PlanScreen.TrustHandover ? ActiveTrustQuest?.NpcId ?? "" : IsChiefDialogueScene ? "NPC_CHIEF" :
            (currentScreen == PlanScreen.Results && settlement?.Receipts.Count > 0)
                ? catalog.FindCard(ResultActivityId(resultActivitySlot))?.OwnerNpcId.Value ?? "" : "";
        private Sprite sceneBackgroundSprite;
        public void SetPresentationBackground(Texture2D image) => backgroundImage = image;
        public void SetPresentationBackgroundSprite(Sprite image) => sceneBackgroundSprite=image;
        public bool IsVisitReady => !visitPurchaseOpen && IsVisitInteractionReady && IsVisitTextComplete &&
            (CurrentLifeChoiceKey() == null || IsLifeChoiceInputReady);
        private bool IsVisitInteractionReady => IsVisitDialogueVisible && DialogueSceneFrame.CanInteract &&
            !IsGrowthAnimationPlaying && visitExitAction == null && !IsSaveBlocked &&
            (routineDialogue != null || (visitPreview != null && !visitPreview.IsClosed));

        private void BlackOverlay(float alpha)
        {
            Color before = GUI.color;
            GUI.color = new Color(0, 0, 0, Mathf.Clamp01(alpha));
            SceneUiDrawing.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = before;
        }

        private void DrawVisitReturnFade() { }

        public bool FinishVisitPresentation()
        {
            if(authoredDialogue!=null && authoredDialogue.Active)return false;
            if (!IsVisitReady || IsCoreInputLocked()) return false;
            if (IsAwaitingRoutineSituation) return false;
            if (routineDialogue != null) return AdvanceRoutineDialogue();
            if (VisitDialogueLineIndex >= VisitDialogueLineCount - 1 && TryOpenVisitPurchaseMenu()) return true;
            if (visitPreview.TryAdvance()) return true;
            if(visitGreeting!=null && CurrentVisitFacts!=null && CurrentVisitFacts.CanMeetUnderCurrentPolicy)
            {
                var relation=lifeRunState.RelationStates.GetOrCreate(visitGreeting.NpcId);
                if(!TrustQuestService.TryRecordScheduledAffinity(lifeRunState, visitGreeting.NpcId, 4,
                    HalfMonthOffset*plan.SlotCount+resultActivitySlot,
                    "VISIT_GREETING:"+HalfMonthOffset+":"+resultActivitySlot+":"+visitGreeting.GreetingId, out _, out _))
                { BlockLifeRestore("친밀도 기록 범위를 확인해 주세요.");return false; }
                if(!SaveLifeProgress("NPC_INTERACTION_COMPLETED"))return false;
            }
            visitGreetingReviewed = true;
            return BeginVisitResultPresentation();
        }

        // The dialogue/visit owner already committed its effects. This boundary only
        // remembers the reviewed dialogue/shop and reveals the result over the same scene.
        private bool BeginVisitResultPresentation()
        {
            if (IsCoreInputLocked() || currentScreen != PlanScreen.Results || settlement == null ||
                resultActivitySlot < 0 || resultActivitySlot >= settlement.Receipts.Count ||
                catalog.FindCard(ResultActivityId(resultActivitySlot))?.ModeId.Value != "VISIT") return false;
            if (visitResultReady) return true;
            if(TryBeginCallbackBeforeVisitResult())return true;
            visitResultReady = true;
            visitGreetingReviewed = true;
            visitPreview?.TryClose();
            visitPausedForAffinity = false;
            afterTrustNotices = null;
            visitExitAction = null;
            visitExitBlackPresented = false;
            visitExitStart = -1;
            activityPresentationStart = -1;
            localBlackAlpha = 0;
            menuPresentationAlpha = 1;
            visitResultFadeStart = Time.realtimeSinceStartupAsDouble;
            growthAnimationStart = visitResultFadeStart + TransitionSeconds(TransitionSettings.menuFade);
            lifeRunState?.MemoryState?.SetGlobalTag(new StableId(VisitResultReadyTag(resultActivitySlot)), true, out _);
            return SaveLifeProgress("VISIT_RESULT_READY");
        }

        private void DrawFullVisit()
        {
            PlanActivityCard activity = catalog.FindCard(ResultActivityId(resultActivitySlot));
            var frame = DialogueSceneFrame;
            ObserveDialogueScene(frame);
            Rect full = new Rect(0, 0, Screen.width, Screen.height);
            Texture2D background = backgroundImage != null ? backgroundImage : ResolveActivityTexture(activity.ActivityId.Value);
            {
                if(sceneBackgroundSprite!=null)SceneUiDrawing.DrawSprite(full,sceneBackgroundSprite,ScaleMode.ScaleAndCrop);
                else if (background != null) SceneUiDrawing.DrawTexture(full, background, ScaleMode.ScaleAndCrop);
                else
                {
                    GUI.color = new Color(.78f, .83f, .79f);
                    SceneUiDrawing.DrawTexture(full, Texture2D.whiteTexture);
                    GUI.color = Color.white;
                    SceneUiDrawing.Label(new Rect(24, 24, Screen.width - 48, 48), activity.Description, centeredTitle);
                }
                BlackOverlay(visitPurchaseOpen ? 0 : frame.DimAlpha);
                if (IsVisitDialogueVisible && !HasAuthoredVisitLine())
                {
                    GUI.matrix = BaseViewMatrix();
                    GUI.color = new Color(1, 1, 1, frame.ContentAlpha);
                    bool sceneEnabled = GUI.enabled;
                    GUI.enabled = sceneEnabled && frame.CanInteract && !IsScreenTransitioning;
                    if (visitPurchaseOpen) DrawVisitPurchasePanel();
                    else
                    {
                    Rect portrait = DialogueScenePresentation.PortraitRect(new Vector2(viewWidth, viewHeight));
                    Texture2D npc = null;
                    foreach (ActivityVisual visual in activityVisuals)
                        if (visual != null && visual.activityId == activity.ActivityId.Value) { npc = visual.npcPortrait; break; }
                    var actor=FlowNpcActor.Find(activity.OwnerNpcId.Value); if (IsVisitNpcSpeaking && actor?.portrait!=null)SceneUiDrawing.DrawSprite(portrait,actor.portrait);
                    else if (IsVisitNpcSpeaking && npc != null) SceneUiDrawing.DrawTexture(portrait, npc, ScaleMode.ScaleToFit);
                    else if(IsVisitNpcSpeaking)
                    {
                        Box(portrait, glassCard);
                        Label(portrait, activity.DisplayName + "\n이미지 준비 중", centeredBody);
                    }
                    if (IsAwaitingRoutineSituation)
                    {
                        DrawRoutineSituationPicker();
                    }
                    else if (visitGreeting != null)
                    {
                        DrawVisitGreeting();
                    }
                    else if (routineDialogue != null)
                    {
                        DrawRoutineDialoguePanel();
                    }
                    else
                    {
                    Rect panel = VisitTextPanel(IsRoutineDialogueUnavailable);
                    Box(panel, DialogueVisuals.Surface);
                    Label(new Rect(panel.x + 20, panel.y + 12, panel.width - 40, 26), IsRoutineDialogueUnavailable ? "방문 안내" : activity.DisplayName, section);
                    string line = IsRoutineDialogueUnavailable ? RoutineUnavailableNotice : visitPreview?.CurrentText ?? "";
                    var dialogue = new GUIStyle(DialogueVisuals.TextStyle(body)) { font = IsRoutineDialogueUnavailable ? typography.InterfaceFont : typography.StoryFont, fontSize = IsRoutineDialogueUnavailable ? 11 : 13, wordWrap = true };
                    line = RevealVisitText(line);
                    ResultLabel(new Rect(panel.x + 20, panel.y + 44, panel.width - 78, 80), line, dialogue);
                    if (!string.IsNullOrEmpty(visitExitFailure))
                        Label(new Rect(panel.x + 20, panel.yMax - 24, panel.width - 78, 20), visitExitFailure, small);
                    bool enabled = GUI.enabled;
                    GUI.enabled = enabled && IsVisitReady;
                    DrawVisitNextHint(new Rect(panel.xMax - 130, panel.yMax - 52, 110, 36));
                    GUI.enabled = enabled;
                    if (Event.current.type == EventType.Repaint) PresentedActivityResultText = line;
                    }
                    }
                    GUI.enabled = sceneEnabled;
                }
            }
            GUI.matrix = Matrix4x4.identity;
            GUI.color = Color.white;
            if (Event.current.type == EventType.Repaint) LastActivityMediaRect = full;


            BlackOverlay(frame.BlackAlpha);
            DrawVisitReturnFade();
        }

        private string ResultTextAt(int slot, PlanActivityCard activity)
        {
            if (activity == null || settlement == null || slot < 0 || slot >= settlement.Receipts.Count ||
                !progression.TryGetActivityOccurrence(slot, out int count, out bool completeHistory)) return "";
            PlanXpReceipt receipt = settlement.Receipts[slot];
            return ActivityResultResolver.Resolve(activity, lifeRunState == null ? 0 : lifeRunState.RunSeed,
                count, completeHistory, receipt.HasStat ? receipt.Change.AfterValue : 0,
                receipt.HasResources ? (int?)receipt.ResourceChange.BeforeFatigue : null,
                progression.CompletedVisitsTo(catalog, activity.OwnerNpcId.Value, slot));
        }

        private void DrawResultActions(Rect area, bool wide)
        {
            if (settlement != null && settlement.Receipts.Count > 0 &&
                !CanContinueActivityDay(!IsGrowthAnimationPlaying)) return;
            if(useHomeHub && settlement!=null && (settlement.IsComplete || IsCalendarComplete))
            {
                bool before=GUI.enabled; var host=CoreHost;
                GUI.enabled=before && IsResultReviewComplete && (IsCalendarComplete || host==null || !host.IsScheduleEnabled || host.CanAdvanceCalendar || host.PendingSchedule.Status==LifeCoreScheduleStatus.Due);
                if(BottomButton(new Rect(area.center.x-105,area.y,210,40),"계속하기",primaryButton)) { var homePlan=plan; QueueResultProgress(()=> { if(IsCalendarComplete&&GameReleaseProfile.IsFullAlpha)CompleteFullCalendar();else if(IsCalendarComplete)CancelSchedule();else ContinueAfterResults(homePlan); }); }
                GUI.enabled=before;return;
            }
            float gap = 8;
            float w = (area.width-gap)/2;
            Rect ActionRect(int i) => new Rect(area.x+(i-2)*(w+gap),area.y,w,40);
            HalfMonthPlan expected = plan;
            if (settlement != null && (settlement.IsComplete || IsCalendarComplete))
            {
                LifeCorePlayTest host = CoreHost;
                bool enabledBefore = GUI.enabled;
                if (host != null && host.IsScheduleEnabled)
                {
                    Label(ActionRect(2), $"{settlement.SlotCount} / {settlement.SlotCount} 활동", centeredSmall);
                    GUI.enabled = enabledBefore && IsResultReviewComplete && (!IsCalendarComplete||GameReleaseProfile.IsFullAlpha) &&
                        (host.CanAdvanceCalendar || host.PendingSchedule.Status == LifeCoreScheduleStatus.Due);
                    if (BottomButton(ActionRect(3), IsCalendarComplete ? "마지막 이야기" : "다음", primaryButton))
                        QueueResultProgress(() => ContinueAfterResults(expected));
                    GUI.enabled = enabledBefore;
                    return;
                }
                GUI.enabled = enabledBefore && IsResultReviewComplete && host != null && host.CanEnterCore;
                if (BottomButton(ActionRect(2), "사건 연결 테스트", button)) QueueView(() =>
                { if (IsResultReviewComplete && ReferenceEquals(expected, plan) && !host.TryEnterCore(expected)) feedback = host.Feedback; });
                GUI.enabled = enabledBefore && IsResultReviewComplete && !IsCalendarComplete;
                if (BottomButton(ActionRect(3), IsCalendarComplete ? "달력 진행 완료" : "다음 반달", primaryButton)) QueueView(() =>
                { if (IsResultReviewComplete && ReferenceEquals(expected, plan)) StartNextPlan(expected); });
                GUI.enabled = enabledBefore;
            }
            else
            {
                bool before = GUI.enabled;
                if (settlement == null || settlement.NextSlotIndex == 0)
                {
                    if (BottomButton(ActionRect(2), "다시 편집", button)) QueueView(BeginEdit);
                    if (BottomButton(ActionRect(3), "활동 시작", primaryButton)) QueueView(() => ApplySlotXp(expected, 0));
                }
                else
                {
                    Label(ActionRect(2), $"{resultActivitySlot + 1} / {settlement.SlotCount} 활동", centeredSmall);
                    int expectedIndex = settlement.NextSlotIndex;
                    GUI.enabled = before && CanAdvanceActivity;
                    if (BottomButton(ActionRect(3), "다음", primaryButton)) QueueActivityResult(() => AdvanceActivity(expected, expectedIndex));
                    GUI.enabled = before;
                }
            }
        }

        private string ActivityCostText(PlanActivityCard activity)
        {
            string xp = ActivityXpText(activity);
            if (!UsesLifeResources) return xp;
            try
            {
                ActivityResourceInput resources = ResolveResources(activity.ActivityId.Value);
                string cost = resources.GoldDeltaBase < 0 ? $" · {-resources.GoldDeltaBase}G" : "";
                return xp + cost + $" · 기력 {resources.EnergyCost} · 피로 {Signed(resources.FatigueDelta)}";
            }
            catch (ArgumentException) { return xp + " · 자원 정보 확인 필요"; }
            catch (InvalidOperationException) { return xp + " · 자원 정보 확인 필요"; }
        }

        private static string Signed(int value) => value > 0 ? "+" + value : value.ToString();
        private static string ResourceChangeText(ActivityResourceChange change) =>
            $"돈 {Signed(change.GoldDelta)}G · 기력 {Signed(change.EnergyDelta)} · 피로 {Signed(change.FatigueDelta)}";

        private void DrawTools(Rect rect)
        {
            if (Button(rect, showTestTools ? "날짜와 능력을 초기화하고 처음부터" : "테스트 도구", quietButton))
                QueueView(() => { if (showTestTools) { showTestTools = false; ResetPlan(); } else showTestTools = true; });
        }

        public string CurrentPresentationActivityModeId => !IsBirthdayPresentation && currentScreen==PlanScreen.Results && settlement!=null
            ? PresentationModeForActivity(catalog.FindCard(ResultActivityId(Mathf.Clamp(resultActivitySlot,0,plan.SlotCount-1))), resultActivitySlot) : "";
        private Texture2D ResolveActivityTexture(string id)
        {
            if (activityVisuals != null)
            foreach (ActivityVisual visual in activityVisuals)
            {
                if (visual == null || !string.Equals(visual.activityId, id, StringComparison.Ordinal)) continue;
                if (visual.animationFrames != null && visual.animationFrames.Length > 0)
                {
                    double frame = Math.Floor(Math.Max(0, Time.realtimeSinceStartupAsDouble - growthAnimationStart) *
                        Mathf.Max(1, visual.framesPerSecond));
                    Texture2D animated = visual.animationFrames[(int)(frame % visual.animationFrames.Length)];
                    if (animated != null) return animated;
                }
                if(visual.image!=null)return visual.image;
                break;
            }
            return Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia")?.ForMode(catalog.FindCard(id)?.ModeId.Value,CurrentDate.Month)?.texture;
        }

        private string ResultActivityId(int slot) => settlement == null ? plan.GetSlot(slot) : settlement.Entries[slot].ActivityId;
        private string ActivityXpSummary(PlanActivityCard activity, string separator)
        {
            if (activity == null || string.IsNullOrEmpty(activity.PrimaryStatLabel)) return "XP 0";
            var parts = new List<string>();
            foreach (var grant in ResolveInput(activity.ActivityId.Value).XpGrants)
                if (grant.Xp > 0) parts.Add($"{StatLabel(grant.StatId)} +{grant.Xp} XP");
            return parts.Count == 0 ? "XP 0" : string.Join(separator, parts);
        }
        private string ActivityXpText(PlanActivityCard activity) => activity == null || string.IsNullOrEmpty(activity.PrimaryStatLabel)
            ? "성장 경험치 없음" : ActivityXpSummary(activity, " · ");
        private static string SlotLabel(int index)
        {
            string[] labels = { "첫번째 활동", "두번째 활동", "세번째 활동", "네번째 활동" };
            return index >= 0 && index < labels.Length ? labels[index] : $"{index + 1}번째 활동";
        }
        private string DateLabel()
        {
            LifeCalendarDate date = CurrentDate;
            return $"{date.CalendarYear}년 {date.Month}월";
        }
        private int FilledSlotCount()
        {
            int count = 0;
            for (int i = 0; i < plan.SlotCount; i++) if (!string.IsNullOrEmpty(plan.GetSlot(i))) count++;
            return count;
        }
        private int ActivityCount(string modeId)
        {
            int count = 0;
            foreach (PlanActivityCard activity in catalog.Cards)
                if (string.Equals(activity.ModeId.Value, modeId, StringComparison.Ordinal)) count++;
            return count;
        }
        private GUIStyle ModeStyle(string modeId)
        {
            for (int i = 0; i < catalog.Modes.Count; i++)
                if (string.Equals(catalog.Modes[i].ModeId.Value, modeId, StringComparison.Ordinal)) return pastelCards[i % pastelCards.Length];
            return emptyCard;
        }
        private GUIStyle CompletedCalendarStyle(string modeId)
        {
            for (int i = 0; i < catalog.Modes.Count; i++)
                if (string.Equals(catalog.Modes[i].ModeId.Value, modeId, StringComparison.Ordinal))
                    return completedCalendarCards[i % completedCalendarCards.Length];
            return emptyCard;
        }
        private Rect ActivityPopupRect()
        {
            float w = Mathf.Min(560, viewWidth - 40), h = Mathf.Min(480, viewHeight - 48);
            return new Rect((viewWidth - w) * .5f, (viewHeight - h) * .5f, w, h);
        }
        private static Rect Inset(Rect rect, float amount) => new Rect(rect.x + amount, rect.y + amount, rect.width - amount * 2, rect.height - amount * 2);
        private void Track(Rect rect)
        {
            if (Event.current.type == EventType.Repaint)
                essentialUiRects.Add(ScreenRect(rect));
        }
        private void Label(Rect rect, string text, GUIStyle style, [System.Runtime.CompilerServices.CallerMemberName]string caller="")
        {
            Track(rect);
            if (Event.current.type == EventType.Repaint) pageLabels.Add(text);
            GUIContent content = new GUIContent(text);
            GUIStyle fit = style;
            Matrix4x4 savedMatrix = GUI.matrix;
            for (int i = buttonVisuals.Count - 1; i >= 0; i--)
                if (buttonVisuals[i].Area.Contains(rect.center))
                { ApplyButtonPress(buttonVisuals[i].Area, buttonVisuals[i].Amount); break; }
            SceneUiDrawing.Label(rect, content, fit,caller);
            GUI.matrix = savedMatrix;
        }
        private void Box(Rect rect, GUIStyle style, [System.Runtime.CompilerServices.CallerMemberName]string caller="") { Track(rect); SceneUiDrawing.Box(rect, GUIContent.none, style,caller); }
        private struct ButtonVisual { public Rect Area; public float Amount; }
        private readonly List<ButtonVisual> buttonVisuals = new List<ButtonVisual>();
        private readonly Dictionary<Rect, float> buttonPress = new Dictionary<Rect, float>();
        private int pressedControl;
        private Rect pressedButton;
        private void ApplyButtonPress(Rect rect, float amount)
        {
            float scale = 1 - .035f * amount;
            GUI.matrix = GUI.matrix * Matrix4x4.Translate(new Vector3(rect.center.x, rect.center.y + 2 * amount, 0)) *
                Matrix4x4.Scale(new Vector3(scale, scale, 1)) * Matrix4x4.Translate(new Vector3(-rect.center.x, -rect.center.y, 0));
        }
        private bool Button(Rect rect, string text, GUIStyle style, [System.Runtime.CompilerServices.CallerMemberName]string caller="")
        {
            bool guideEnabled = GUI.enabled;
            GUI.enabled = guideEnabled && (IsDemoModalOpen ? DemoFeedbackAllowsButton(rect,caller,text) : ChiefGuideAllowsButton(rect, caller) && DemoFeedbackAllowsButton(rect,caller,text));
            Track(rect);
            if (IsDialogueSceneTransitioning)
            {
                // A fading choice is presentation only; a disabled native button has its own opaque tint.
                SceneUiDrawing.Box(rect, GUIContent.none, style, caller);
                SceneUiDrawing.Label(rect, text, style, caller);
                GUI.enabled = guideEnabled;
                return false;
            }
            if(SceneUiRenderer.Current!=null)
            {
                bool nativeClicked = SceneUiRenderer.Current.Button(rect,text,style,caller);
                GUI.enabled = guideEnabled;
                return nativeClicked;
            }
            bool hover = GUI.enabled && rect.Contains(Event.current.mousePosition);
            int before = GUIUtility.hotControl;
            bool down = Event.current.type == EventType.MouseDown && Event.current.button == 0;
            // Native IMGUI keeps capture, release-outside cancellation and disabled-input semantics.
            bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            if (down && before != GUIUtility.hotControl && GUIUtility.hotControl != 0)
            { pressedControl = GUIUtility.hotControl; pressedButton = rect; buttonPress[rect] = 1; }
            bool held = GUI.enabled && GUIUtility.hotControl != 0 && GUIUtility.hotControl == pressedControl && pressedButton == rect;
            buttonPress.TryGetValue(rect, out float amount);
            if (Event.current.type == EventType.Repaint)
            {
                amount = held && hover ? 1 : Mathf.MoveTowards(amount, 0, Time.unscaledDeltaTime * 12);
                if (amount > 0) buttonPress[rect] = amount; else buttonPress.Remove(rect);
                Matrix4x4 saved = GUI.matrix;
                Color color = GUI.color;
                ApplyButtonPress(rect, amount);
                if (hover) GUI.color = color * new Color(.96f, .96f, .96f, 1);
                style.Draw(rect, new GUIContent(text), hover, held && hover, false, false);
                GUI.matrix = saved;
                GUI.color = color;
            }
            buttonVisuals.Add(new ButtonVisual { Area = rect, Amount = amount });
            GUI.enabled = guideEnabled;
            return DialogueAdvanceAudio.Click(clicked);
        }
        private bool BottomButton(Rect rect, string text, GUIStyle style, [System.Runtime.CompilerServices.CallerMemberName]string caller="")
        {
            int count=1,index=0;
            if(caller=="DrawExplorationScreen" && lifeRunState?.ExplorationProgress!=null &&
                !lifeRunState.ExplorationProgress.IsFinished)
            {count=2;index=text=="싸운다"||text=="6시간 쉬기"?0:1;}
            if(caller=="DrawManualExplorationScreen" && lifeRunState?.ExplorationProgress!=null &&
                !lifeRunState.ExplorationProgress.IsFinished)
            {
                var exploration=lifeRunState.ExplorationProgress;
                if(exploration.EncounterPending){count=2;index=text=="싸운다"?0:1;}
                else
                {
                    count=exploration.MapState?.Field==UDT3.ExplorationPreview.PreviewMapId.Village?3:2;
                    index=text=="전체 지도 · M"?0:text=="6시간 쉬기"?1:2;
                }
            }
            if(caller=="DrawCalendarScreen" || caller=="DrawActivityKindsScreen" || caller=="DrawModeScreen" || caller=="DrawMemoryCardsScreen" || text=="계획 실행" || text=="이 자리 비우기"){count=2;index=text=="뒤로가기"?0:1;}
            if(caller=="DrawTrainingScreen"){int total=0;foreach(var activity in catalog.Cards)if(IsListedActivity(activity))total++;bool visit=selectedModeId=="VISIT";int perPage=visit?16:Mathf.Clamp(Mathf.FloorToInt((viewHeight-132)/140),1,4)*4;if(total>perPage){count=3;index=text=="뒤로가기"?0:text=="이전"?1:2;}}
            if(caller=="DrawResultActions"){
                bool preparing=settlement==null||settlement.NextSlotIndex==0;
                bool pairedReview=settlement!=null&&settlement.IsComplete&&!useHomeHub&&!(CoreHost?.IsScheduleEnabled??false);
                if(preparing||pairedReview){count=2;index=text=="사건 연결 테스트"||text=="다시 편집"?0:1;}
            }
            rect=UDT3.UI.GameFooterLayout.LogicalRect(viewWidth,viewHeight,index,count);
            if (Event.current.type == EventType.Repaint) bottomActionRects.Add(ScreenRect(rect));
            var footerStyle=new GUIStyle(button);SetButtonColors(footerStyle,resourcePanel.normal.background,resourcePanel.normal.background,GameGuiTheme.Ink);return Button(rect, text, footerStyle);
        }
        private GUIStyle MakeScheduleStyle(Color color, Color text)
        {
            var style = new GUIStyle(button)
            { fontSize = 16, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(10, 10, 0, 0), border = new RectOffset(8, 8, 8, 8) };
            color.a *= .72f;
            Color hover = Color.Lerp(color, Color.white, .18f); hover.a = color.a;
            SetButtonColors(style, MakePresentationTexture(color, true, 8, 24, 24),
                MakePresentationTexture(hover, true, 8, 24, 24), text);
            return style;
        }

        private void HandleEscape()
        {
            var menu=FindAnyObjectByType<UDT3.UI.LifeMenuView>();if(menu!=null && menu.IsOpen){if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape){menu.Close();Event.current.Use();}return;}
            if (Event.current.type != EventType.KeyDown || Event.current.keyCode != KeyCode.Escape) return;
            if (IsChiefGuideInputLocked || IsDemoModalOpen || DemoGuideBackLocked) { Event.current.Use(); return; }
            if (IsScreenTransitioning) { Event.current.Use(); return; }
            if (ShouldPresentTrustNotice || currentScreen == PlanScreen.Exploration || currentScreen == PlanScreen.TrustHandover)
            { Event.current.Use(); return; }
            if (currentScreen == PlanScreen.Quests) { QueueView(() => CloseTrustQuestMenu()); Event.current.Use(); return; }
            if (activityPopupOpen) QueueView(() => CloseActivityPopup());
            else if (currentScreen == PlanScreen.ActivityKinds) QueueView(() => BackToCalendar());
            else if (currentScreen != PlanScreen.Home) QueueView(() => CancelSchedule());
            Event.current.Use();
        }
        private bool resultContentTransition;
        private void QueueActivityResult(Action action)
        {
            if (IsScreenTransitioning || pendingUiAction != null) return;
            Queue(()=>{
                if(!TryOpenMemorySupplyAtBoundary(out bool opened,out string reason)){if(!string.IsNullOrEmpty(reason))BlockLifeRestore(reason);return;}
                if(opened)return;
                if(NextActivityChangesBackground())StartCoroutine(BackgroundTransition(action, TransitionSettings.dialogue.backgroundFadeOut, false));else action();
            });
        }
        private void QueueResultProgress(Action action)
        {
            if(IsScreenTransitioning||pendingUiAction!=null)return;
            Queue(()=>{
                if(!TryOpenMemorySupplyAtBoundary(out bool opened,out string reason)){if(!string.IsNullOrEmpty(reason))BlockLifeRestore(reason);return;}
                if(opened)return;
                if(IsCalendarComplete)
                {
                    if(!TryOpenFinalVestedMemory(out opened,out reason)){if(!string.IsNullOrEmpty(reason))BlockLifeRestore(reason);return;}
                    if(opened)return;
                }
                QueueView(action);
            });
        }

        private void QueueView(Action action, bool fadeOut = true,
            [System.Runtime.CompilerServices.CallerMemberName] string caller = "")
        {
            if (IsScreenTransitioning || pendingUiAction != null) return;
            resultContentTransition = currentScreen == PlanScreen.Results;
            HalfMonthPlan expectedPlan = plan;
            PlanScreen expectedScreen = currentScreen;
            bool expectedPopup = activityPopupOpen;
            int expectedSlot = selectedSlot;
            string expectedMode = selectedModeId;
            Action guarded = () =>
            {
                if (!IsCoreInputLocked() && ReferenceEquals(expectedPlan, plan) && currentScreen == expectedScreen &&
                    activityPopupOpen == expectedPopup && selectedSlot == expectedSlot &&
                    string.Equals(expectedMode, selectedModeId, StringComparison.Ordinal)) action();
            };
            bool popup = caller == nameof(DrawChiefFirstGuidePopup) || caller == nameof(DrawMemoryGuidePopup);
            bool chiefMapExit = IsChiefOnboardingPending && chiefVisitPicker && chiefNodeId == null &&
                (caller == nameof(ActivateVisitMapLocation) || caller == nameof(ConfirmDemoVisit) || caller == nameof(DrawTrainingScreen));
            bool chiefMapEntry = IsChiefOnboardingPending && !chiefVisitPicker && currentScreen == PlanScreen.Home;
            Queue(() =>
            {
                if (popup) guarded();
                else if (chiefMapExit) StartCoroutine(BackgroundTransition(guarded, TransitionSettings.chiefDialogue.backgroundFadeOut, true));
                else if (expectedScreen == PlanScreen.Results && settlement != null && settlement.IsComplete) StartCoroutine(BackgroundTransition(guarded, TransitionSettings.dialogue.backgroundFadeOut, false));
                else StartMenuTransition(guarded, chiefMapEntry);
            });
        }

        private GUIStyle centeredSection, rightSmall, scheduleText, modeTitle;
        private GUIStyle glassCard, resourcePanel, resourceLabel, resourceValue;
        private static readonly string[] fatigueLabels = { "양호", "피곤", "지침", "탈진" };
        private static readonly Color[] fatigueColors = {
            new Color32(73, 111, 85, 255), new Color32(155, 116, 10, 255),
            new Color32(184, 94, 25, 255), new Color32(183, 58, 52, 255) };
        private static readonly Color goldColor = new Color32(139, 105, 36, 255);
        private static readonly Color energyColor = new Color32(48, 121, 121, 255);
        private void EnsureStyles()
        {
            if (title != null && koreanFont != null) return;
            ReleaseVisuals();
            if (typography == null) throw new InvalidOperationException("화면 폰트 데이터가 연결되지 않았습니다.");
            typography.Validate();
            koreanFont = typography.InterfaceFont;
            Color ink = GameGuiTheme.Ink, muted = GameGuiTheme.MutedInk;
            pageTexture = MakePresentationTexture(GameGuiTheme.PageColor, false);
            panelTexture = MakePresentationTexture(GameGuiTheme.PanelColor);
            hoverTexture = MakePresentationTexture(GameGuiTheme.ButtonColor, true, 12);
            tealTexture = MakePresentationTexture(GameGuiTheme.PrimaryColor, true, 12);
            overlayTexture = MakePresentationTexture(new Color32(42, 54, 44, 112), false);
            decorationTexture = MakePresentationTexture(new Color32(220, 214, 235, 180), true, 32);
            countBadgeTexture = MakePresentationTexture(new Color32(255, 253, 249, 215), true, 16, 32, 32);
            body = new GUIStyle(GUI.skin.label) { font = koreanFont, fontSize = 16, wordWrap = true, alignment = TextAnchor.MiddleLeft, padding = new RectOffset() };
            SetTextColors(body, ink);
            small = new GUIStyle(body) { fontSize = 14}; SetTextColors(small, muted);
            title = new GUIStyle(body) { font = typography.TitleFont, fontSize = 21, fontStyle = FontStyle.Normal };
            section = new GUIStyle(body) { font = typography.TitleFont, fontSize = 16, fontStyle = FontStyle.Normal };
            centeredTitle = new GUIStyle(title) { fontSize = 21, alignment = TextAnchor.MiddleCenter };
            centeredSection = new GUIStyle(section) { alignment = TextAnchor.MiddleCenter };
            modeTitle = new GUIStyle(centeredSection);
            centeredBody = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter };
            centeredSmall = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            calendarActiveDay = new GUIStyle(centeredSmall);
            SetTextColors(calendarActiveDay, Color.white);
            rightSmall = new GUIStyle(small) { alignment = TextAnchor.MiddleRight };
            scheduleText = new GUIStyle(body) { fontSize = 16};
            card = new GUIStyle { border = new RectOffset(24, 24, 24, 24) }; card.normal.background = panelTexture;
            glassCard = new GUIStyle(card);
            glassCard.normal.background = MakePresentationTexture(new Color32(255, 253, 249, 230));
            resourcePanel = new GUIStyle(card) { border = new RectOffset(12, 12, 12, 12) };
            resourcePanel.normal.background = MakePresentationTexture(new Color32(255, 253, 249, 230), true, 12);
            resourceLabel = new GUIStyle(small) { fontSize = 14};
            resourceValue = new GUIStyle(section) { fontSize = 16};
            button = new GUIStyle(GUI.skin.button)
            { font = koreanFont, fontSize = 16, wordWrap = true, alignment = TextAnchor.MiddleCenter,
                border = new RectOffset(12, 12, 12, 12), padding = new RectOffset(10, 10, 4, 4), margin = new RectOffset() };
            SetButtonColors(button, hoverTexture, MakePresentationTexture(new Color32(255, 253, 249, 255), true, 12), ink);
            quietButton = new GUIStyle(button);
            SetButtonColors(quietButton, MakePresentationTexture(new Color32(238, 237, 231, 255), true, 12), hoverTexture, ink);
            emptyCard = new GUIStyle(button);
            SetButtonColors(emptyCard, MakePresentationTexture(new Color32(219, 221, 220, 138), true, 12),
                MakePresentationTexture(new Color32(228, 230, 226, 200), true, 12), ink);
            primaryButton = new GUIStyle(button) { font = typography.TitleFont, fontStyle = FontStyle.Normal };
            SetButtonColors(primaryButton, tealTexture, MakePresentationTexture(new Color32(69, 105, 83, 255), true, 12), Color.white);
            Color32[] colors =
            {
                new Color32(218, 234, 212, 255), new Color32(250, 224, 197, 255),
                new Color32(226, 218, 246, 255), new Color32(247, 214, 221, 255),
                new Color32(246, 237, 193, 255), new Color32(199, 232, 231, 255),
                new Color32(204, 222, 247, 255), new Color32(232, 218, 198, 255)
            };
            pastelCards = new GUIStyle[colors.Length];
            completedCalendarCards = new GUIStyle[colors.Length];
            scheduleCards = new GUIStyle[colors.Length];
            scheduleQuiet = MakeScheduleStyle(new Color32(238, 237, 231, 255), ink);
            for (int i = 0; i < colors.Length; i++)
            {
                pastelCards[i] = new GUIStyle(button);
                Color normal = colors[i]; normal.a = .9f;
                Color hovered = Color.Lerp(colors[i], ink, .10f); hovered.a = .9f;
                SetButtonColors(pastelCards[i], MakePresentationTexture(normal, true, 12),
                    MakePresentationTexture(hovered, true, 12), ink);
                scheduleCards[i] = MakeScheduleStyle(colors[i], ink);
                completedCalendarCards[i] = new GUIStyle(pastelCards[i]);
                Color completed = Color.Lerp(colors[i], Color.black, .25f);
                completed.a = .94f;
                Texture2D completedTexture = MakePresentationTexture(completed, true, 12);
                SetButtonColors(completedCalendarCards[i], completedTexture, completedTexture, ink);
            }
            gaugeTrack = new GUIStyle { border = new RectOffset(6, 6, 6, 6) };
            gaugeTrack.normal.background = MakePresentationTexture(new Color32(230, 232, 223, 255), true, 6, 24, 12);
            gaugeFill = new GUIStyle(gaugeTrack);
            gaugeFill.normal.background = MakePresentationTexture(new Color32(121, 160, 124, 255), true, 6, 24, 12);
        }
        private static void SetTextColors(GUIStyle style, Color text) =>
            style.normal.textColor = style.hover.textColor = style.active.textColor = style.focused.textColor = text;
        private static void SetButtonColors(GUIStyle style, Texture2D normal, Texture2D hover, Color text)
        {
            style.normal.background = style.focused.background = normal;
            style.hover.background = style.active.background = hover;
            SetTextColors(style, text);style.normal.textColor=style.focused.textColor=UiAccentPalette.TextOn(normal,text);style.hover.textColor=style.active.textColor=UiAccentPalette.TextOn(hover,text);
        }
        private Texture2D MakePresentationTexture(Color color, bool rounded = true, float radius = 20, int width = 64, int height = 64)
        {
            Texture2D texture = GameGuiTheme.CreateTexture(color, rounded, radius, width, height);
            presentationTextures.Add(texture); return texture;
        }
        private void OnDisable() { PauseBirthdayPresentationClock(); ReleaseBirthdayReader();ResetMemorySupplyPresentation();StopCallbackPresentation();ResetWorldPresentation(); ReleaseFullStoryReader();fullStoryFading=false;fullStoryLocation=null; if(manualExplorationView!=null)manualExplorationView.gameObject.SetActive(false); StopAllCoroutines();localPresentationBusy=false;menuEntering=false;menuPresentationAlpha=1;authoredDialogue?.ResetContext();dialoguePointerSnapshot = null; pendingUiAction = null; ResetVisitMapFocus(); }
        private void OnDestroy() { ReleaseManualExplorationView(); ReleaseExplorationCombatPresentation(); ReleaseVisuals(); }
        private void ReleaseVisuals()
        {
            ReleaseActivityDayVisuals();
            ReleaseVisitMapSprites();
            // Fonts are imported shared assets, not owned runtime objects.
            foreach (Texture2D texture in presentationTextures) if (texture != null) Destroy(texture);
            presentationTextures.Clear(); koreanFont = null; title = null;
        }
    }
}




