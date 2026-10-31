using System;
using UDT3.Core;
using System.Collections.Generic;
using UDT3.State;

namespace UDT3.Runtime
{
    // In-memory API outcomes, not serialized content IDs.
    public enum PlanCalendarFailure
    {
        None,
        StalePlan,
        NotSettled,
        EndOfCalendar,
        InvalidResources,
        InvalidActivityHistory
    }

    /// <summary>
    /// Coordinates XP, optional resources and calendar progress, with detached save snapshots and validated restore.
    /// It does not schedule events or write files.
    /// Content lookup callbacks must be synchronous and free of side effects.
    /// </summary>
    public sealed class HalfMonthXpProgression
    {
        private readonly Func<string, bool> isKnownActivity;
        private readonly Func<string, ActivityGrowthInput> resolve;
        private readonly StatXpOverflowPolicy policy;
        private Func<string, bool> isActivityAvailable;
        public void SetActivityAvailability(Func<string, bool> evaluator) => isActivityAvailable = evaluator;
        private Func<int, ActivityGrowthInput, ActivityGrowthInput> decorateSlotGrowth;
        private Func<int, ActivityResourceInput, ActivityResourceInput> decorateSlotResources;

        // A pure projection hook. Confirm/preview may call this repeatedly; applying an
        // actual receipt and consuming a reward remain the caller's separate transaction.
        // Restored settlements always keep their saved inputs, without invoking this hook.
        public void SetSlotRewardDecorators(
            Func<int, ActivityGrowthInput, ActivityGrowthInput> growth,
            Func<int, ActivityResourceInput, ActivityResourceInput> resources)
        { decorateSlotGrowth = growth; decorateSlotResources = resources; }

        private bool CheckActivityAvailability(out PlanXpSettlementFailure failure)
        {
            if (isActivityAvailable != null)
                for (int i = 0; i < Plan.SlotCount; i++)
                {
                    string id = Plan.GetSlot(i);
                    if (!string.IsNullOrEmpty(id) && !isActivityAvailable(id))
                    { failure = PlanXpSettlementFailure.ActivityLocked; return false; }
                }
            failure = PlanXpSettlementFailure.None;
            return true;
        }
        private LifeResourcePolicy configuredResourcePolicy, activeResourcePolicy;
        private Func<string, ActivityResourceInput> resolveResources;
        private Dictionary<string, int> activityCountsBeforePlan = new Dictionary<string, int>(StringComparer.Ordinal);
        private int historyKnownFromOffset;
        private int skippedSlotsBeforePlan;
        private bool terminalInterrupted;
        private int terminalSettledSlots, terminalSkippedSlots;
        private string[] previousPlanActivityIds = Array.Empty<string>();
        public IReadOnlyList<string> PreviousPlanActivityIds => Array.AsReadOnly(previousPlanActivityIds);

        public LifeCalendar Calendar { get; }
        public PlayerState Player { get; }
        public HalfMonthPlan Plan { get; private set; }
        public PlanXpSettlement Settlement { get; private set; }
        public int HalfMonthOffset { get; private set; }
        public LifeResourceMode ResourceMode { get; private set; }
        public int ResourceBudgetLimit { get; private set; }
        public int HistoryKnownFromOffset => historyKnownFromOffset;
        public LifeCalendarDate CurrentDate => Calendar.GetDate(HalfMonthOffset);
        public bool IsTerminalInterrupted => terminalInterrupted;
        public int TerminalSkippedSlots => terminalSkippedSlots;
        public bool IsComplete => HalfMonthOffset == Calendar.TotalHalfMonths - 1 &&
            Settlement != null && (Settlement.IsComplete || terminalInterrupted);

        public HalfMonthXpProgression(LifeCalendar calendar, PlayerState player,
            Func<string, bool> isKnownActivity, Func<string, ActivityGrowthInput> resolve,
            StatXpOverflowPolicy policy)
        {
            Calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            Player = player ?? throw new ArgumentNullException(nameof(player));
            this.isKnownActivity = isKnownActivity ?? throw new ArgumentNullException(nameof(isKnownActivity));
            this.resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));
            if (!Enum.IsDefined(typeof(StatXpOverflowPolicy), policy))
                throw new ArgumentOutOfRangeException(nameof(policy));
            this.policy = policy;
            Plan = new HalfMonthPlan(Calendar.ActivitiesPerHalfMonth, this.isKnownActivity);
            HalfMonthOffset = 0;
            ResourceMode = LifeResourceMode.LegacyXpOnly;
        }

        /// <summary>Start a NEW resource plan. Initializes energy once; restore never calls this overload.</summary>
        public HalfMonthXpProgression(LifeCalendar calendar, PlayerState player,
            Func<string, bool> isKnownActivity, Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources)
            : this(calendar, player, isKnownActivity, resolve, policy)
        {
            configuredResourcePolicy = resourcePolicy ?? throw new ArgumentNullException(nameof(resourcePolicy));
            this.resolveResources = resolveResources ?? throw new ArgumentNullException(nameof(resolveResources));
            if (player.Gold < 0 || resourcePolicy.WageYearPercents.Count < calendar.YearCount)
                throw new ArgumentException("Invalid player resources or insufficient year tuning.");
            int budget = resourcePolicy.GetEnergyBudget(player.Fatigue);
            activeResourcePolicy = resourcePolicy;
            ResourceBudgetLimit = budget;
            ResourceMode = LifeResourceMode.Resources;
            player.SetLifeEnergyBudget(budget);
        }

        public bool TryConfirmPlan(out PlanXpSettlementFailure failure)
        {
            if (Settlement != null || Plan.IsConfirmed) { failure = PlanXpSettlementFailure.AlreadyStarted; return false; }
            if (!CheckActivityAvailability(out failure)) return false;
            if (!TryCloneDraft(out HalfMonthPlan candidate, out failure)) return false;
            if (!candidate.TryConfirm(out _, out _)) { failure = PlanXpSettlementFailure.PlanIncomplete; return false; }
            PlanXpSettlement created = null;
            if (ResourceMode == LifeResourceMode.Resources &&
                !PlanXpSettlement.TryCreate(candidate, Player, resolve, policy, activeResourcePolicy, resolveResources,
                    CurrentDate.Year, ResourceBudgetLimit, out created, out failure,
                    decorateSlotGrowth, decorateSlotResources)) return false;
            // Publish only after full validation; a failed confirmation leaves the editable draft intact.
            Plan = candidate;
            Settlement = created;
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        public bool TryBeginEdit(out PlanXpSettlementFailure failure)
        {
            if (terminalInterrupted) { failure = PlanXpSettlementFailure.NotEditable; return false; }
            if (Settlement != null && Settlement.NextSlotIndex != 0)
            { failure = PlanXpSettlementFailure.NotEditable; return false; }
            if (!TryCloneDraft(out HalfMonthPlan draft, out failure)) return false;
            if (Settlement != null && !Settlement.TryAbandonUnapplied())
            { failure = PlanXpSettlementFailure.NotEditable; return false; }
            Plan = draft;
            Settlement = null;
            // The resource mode and current half-month budget are unchanged, including migrated drafts.
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        public bool TryPreviewResourcePlan(out IReadOnlyList<ActivityResourceChange> changes, out PlanXpSettlementFailure failure)
        {
            changes = null;
            if (ResourceMode != LifeResourceMode.Resources) { failure = PlanXpSettlementFailure.InvalidResources; return false; }
            if (Settlement != null) { changes = Settlement.ResourceChanges; failure = PlanXpSettlementFailure.None; return true; }
            if (!TryCloneDraft(out HalfMonthPlan candidate, out failure)) return false;
            if (!candidate.TryConfirm(out _, out _)) { failure = PlanXpSettlementFailure.PlanIncomplete; return false; }
            if (!PlanXpSettlement.TryPreview(candidate, Player, resolve, policy, activeResourcePolicy, resolveResources,
                CurrentDate.Year, ResourceBudgetLimit, out PlanXpSettlement preview, out failure,
                decorateSlotGrowth, decorateSlotResources)) return false;
            changes = preview.ResourceChanges;
            return true;
        }

        private bool TryCloneDraft(out HalfMonthPlan draft, out PlanXpSettlementFailure failure)
        {
            draft = new HalfMonthPlan(Calendar.ActivitiesPerHalfMonth, isKnownActivity);
            for (int i = 0; i < Plan.SlotCount; i++)
            {
                string id = Plan.GetSlot(i);
                if (!string.IsNullOrEmpty(id) && !draft.TrySetSlot(i, id, out _))
                { failure = PlanXpSettlementFailure.InvalidContent; return false; }
            }
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        public bool TryApplySlot(HalfMonthPlan expectedPlan, int expectedSlotIndex,
            out PlanXpReceipt receipt, out PlanXpSettlementFailure failure)
        {
            receipt = null;
            if (terminalInterrupted) { failure = PlanXpSettlementFailure.OutOfOrder; return false; }
            if (!ReferenceEquals(expectedPlan, Plan))
            {
                failure = PlanXpSettlementFailure.OutOfOrder;
                return false;
            }
            if (Settlement == null)
            {
                if (!CheckActivityAvailability(out failure)) return false;
                // Reject a stale or out-of-order command before claiming a plan.
                if (expectedSlotIndex != 0)
                {
                    failure = PlanXpSettlementFailure.OutOfOrder;
                    return false;
                }
                PlanXpSettlement created;
                bool success = ResourceMode == LifeResourceMode.Resources
                    ? PlanXpSettlement.TryCreate(Plan, Player, resolve, policy, activeResourcePolicy, resolveResources,
                        CurrentDate.Year, ResourceBudgetLimit, out created, out failure,
                        decorateSlotGrowth, decorateSlotResources)
                    : PlanXpSettlement.TryCreate(Plan, Player, resolve, policy, out created, out failure,
                        decorateSlotGrowth);
                if (!success) return false;
                Settlement = created;
            }
            if (expectedSlotIndex >= 0 && expectedSlotIndex < Plan.SlotCount && isActivityAvailable != null &&
                !isActivityAvailable(Plan.GetSlot(expectedSlotIndex)))
            { failure = PlanXpSettlementFailure.ActivityLocked; return false; }
            return Settlement.TryApplySlot(expectedSlotIndex, out receipt, out failure);
        }

        public bool TryStartNextPlan(HalfMonthPlan expectedPlan, out PlanCalendarFailure failure)
            => TryAdvancePlan(expectedPlan, false, out failure);

        // Explicit interruption: only already-settled receipts become completed history.
        // Future activity costs, XP, visits and wages are never applied.
        public bool TryInterruptAndStartNextPlan(HalfMonthPlan expectedPlan, out PlanCalendarFailure failure)
            => TryAdvancePlan(expectedPlan, true, out failure);

        private bool TryAdvancePlan(HalfMonthPlan expectedPlan, bool interrupted, out PlanCalendarFailure failure)
        {
            if (!ReferenceEquals(expectedPlan, Plan))
                return Fail(PlanCalendarFailure.StalePlan, out failure);
            if (terminalInterrupted)
            {
                failure = interrupted ? PlanCalendarFailure.None : PlanCalendarFailure.EndOfCalendar;
                return interrupted;
            }
            if (Settlement == null || (!interrupted && !Settlement.IsComplete))
                return Fail(PlanCalendarFailure.NotSettled, out failure);
            if (!Calendar.TryGetNextOffset(HalfMonthOffset, out int nextOffset))
            {
                if (!interrupted || HalfMonthOffset != Calendar.TotalHalfMonths - 1)
                    return Fail(PlanCalendarFailure.EndOfCalendar, out failure);
                // Preserve the final plan, actual paid cursor, stats, Gold, energy and inventory.
                // Earlier history continues to describe only earlier half-months.
                int actualCount = Settlement.Receipts.Count;
                if (actualCount != Settlement.NextSlotIndex || actualCount < 0 || actualCount > Plan.SlotCount)
                    return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure);
                terminalSettledSlots = actualCount;
                terminalSkippedSlots = Plan.SlotCount - actualCount;
                terminalInterrupted = true;
                failure = PlanCalendarFailure.None;
                return true;
            }

            // Build the detached next ledger before any date, plan, or resource write.
            Dictionary<string, int> nextCounts;
            try
            {
                var currentHistory = new LifeActivityHistoryState(historyKnownFromOffset, activityCountsBeforePlan, skippedSlotsBeforePlan);
                if (!currentHistory.TryCopyCounts(HalfMonthOffset, Calendar.ActivitiesPerHalfMonth, isKnownActivity, out nextCounts))
                    return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure);
                foreach (PlanXpReceipt receipt in Settlement.Receipts)
                {
                    if (!isKnownActivity(receipt.ActivityId)) return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure);
                    nextCounts.TryGetValue(receipt.ActivityId, out int count);
                    nextCounts[receipt.ActivityId] = checked(count + 1);
                }
            }
            catch (ArgumentException) { return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure); }
            catch (InvalidOperationException) { return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure); }
            catch (OverflowException) { return Fail(PlanCalendarFailure.InvalidActivityHistory, out failure); }

            // Prepare before committing. The same Player and Calendar remain authoritative.
            // At the final half-month the guard above preserves its plan and XP receipts.
            HalfMonthPlan nextPlan = new HalfMonthPlan(Calendar.ActivitiesPerHalfMonth, isKnownActivity);
            int nextSkipped = checked(skippedSlotsBeforePlan + Plan.SlotCount - Settlement.Receipts.Count);
            var completedIds = new string[Plan.SlotCount];
            for (int i = 0; i < Settlement.Receipts.Count; i++) completedIds[i] = Settlement.Receipts[i].ActivityId;
            int nextBudget = 0;
            if (configuredResourcePolicy != null)
            {
                if (Player.Gold < 0 || Player.Fatigue < configuredResourcePolicy.FatigueMinimum ||
                    Player.Fatigue > configuredResourcePolicy.FatigueMaximum ||
                    configuredResourcePolicy.WageYearPercents.Count < Calendar.YearCount)
                    return Fail(PlanCalendarFailure.InvalidResources, out failure);
                nextBudget = configuredResourcePolicy.GetEnergyBudget(Player.Fatigue);
            }
            // No operation after the first state write can reject this transition.
            if (configuredResourcePolicy != null)
            {
                Player.SetLifeEnergyBudget(nextBudget);
                activeResourcePolicy = configuredResourcePolicy;
                ResourceBudgetLimit = nextBudget;
                ResourceMode = LifeResourceMode.Resources;
            }
            Plan = nextPlan;
            previousPlanActivityIds = completedIds;
            HalfMonthOffset = nextOffset;
            activityCountsBeforePlan = nextCounts;
            skippedSlotsBeforePlan = nextSkipped;
            Settlement = null;
            failure = PlanCalendarFailure.None;
            return true;
        }

        public LifeProgressState CaptureState()
        {
            var ids = new string[Plan.SlotCount];
            for (int i = 0; i < ids.Length; i++) ids[i] = Plan.GetSlot(i);
            return new LifeProgressState(HalfMonthOffset, ids, Plan.IsConfirmed, Settlement?.CaptureState(), ResourceMode,
                ResourceMode == LifeResourceMode.Resources ? new LifeResourcePlanState(ResourceBudgetLimit, activeResourcePolicy) : null,
                new LifeActivityHistoryState(historyKnownFromOffset, activityCountsBeforePlan, skippedSlotsBeforePlan), previousPlanActivityIds,
                terminalInterrupted, terminalSettledSlots, terminalSkippedSlots);
        }

        /// <summary>
        /// Returns the recorded occurrence number as of this completed slot, never including later receipts.
        /// If completeHistory is false, earlier unrecorded activities remain unknown; knownCount is not a lifetime total.
        /// </summary>
        public bool TryGetActivityOccurrence(int slotIndex, out int knownCount, out bool completeHistory)
        {
            knownCount = 0;
            completeHistory = false;
            if (Settlement == null || slotIndex < 0 || slotIndex >= Settlement.Receipts.Count) return false;
            string id = Settlement.Receipts[slotIndex].ActivityId;
            activityCountsBeforePlan.TryGetValue(id, out int count);
            for (int i = 0; i <= slotIndex; i++)
                if (string.Equals(Settlement.Receipts[i].ActivityId, id, StringComparison.Ordinal)) count = checked(count + 1);
            knownCount = count;
            completeHistory = historyKnownFromOffset == 0;
            return true;
        }

        // Completed receipts only: selection and future slots never count as visits.
        public int CompletedVisitsTo(ActivityPlanCatalog catalog, string npcId, int throughSlot)
        {
            if (catalog == null || string.IsNullOrEmpty(npcId) || Settlement == null || throughSlot < 0) return 0;
            int count = 0;
            for (int i = 0; i <= throughSlot && i < Settlement.Receipts.Count; i++)
            {
                PlanActivityCard card = catalog.FindCard(Settlement.Receipts[i].ActivityId);
                if (card != null && card.EffectiveVisitsPerHalfMonth > 0 && card.OwnerNpcId.Value == npcId) count++;
            }
            return count;
        }

        /// <summary>
        /// Restore a new plan/session without applying any XP to the supplied player.
        /// Frozen effects are save-authoritative after settlement starts; catalog membership still must be valid.
        /// All validation precedes publication of the restored progression.
        /// </summary>
        public static bool TryRestore(LifeCalendar calendar, PlayerState player,
            Func<string, bool> isKnownActivity, Func<string, ActivityGrowthInput> resolve,
            StatXpOverflowPolicy policy, LifeProgressState saved,
            out HalfMonthXpProgression progression, out string reason, CoreXpPlanBaseline coreXpBaseline = null)
            => TryRestore(calendar, player, isKnownActivity, resolve, policy, saved, null, null, out progression, out reason, false, coreXpBaseline);

        /// <summary>
        /// Resource restore requires purchased plans to match their last paid boundary, including slot four.
        /// Pass allowCompletedPlanResourceChanges only after LifeResourceCheckpoint establishes a Core handoff.
        /// Plans without purchases retain the legacy completed-plan resource compatibility contract.
        /// </summary>
        public static bool TryRestore(LifeCalendar calendar, PlayerState player,
            Func<string, bool> isKnownActivity, Func<string, ActivityGrowthInput> resolve,
            StatXpOverflowPolicy policy, LifeProgressState saved,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources,
            out HalfMonthXpProgression progression, out string reason, bool allowCompletedPlanResourceChanges = false,
            CoreXpPlanBaseline coreXpBaseline = null)
        {
            progression = null;
            reason = null;
            if (calendar == null || player == null || isKnownActivity == null || resolve == null || saved == null)
                return RestoreFail("Life restore requires calendar, player, catalog, and saved progress.", out reason);
            if (saved.HalfMonthOffset < 0 || saved.HalfMonthOffset >= calendar.TotalHalfMonths ||
                saved.ActivityIds == null || saved.ActivityIds.Count != calendar.ActivitiesPerHalfMonth)
                return RestoreFail("Saved calendar offset or activity slot count is invalid.", out reason);
            if (!Enum.IsDefined(typeof(StatXpOverflowPolicy), policy))
                return RestoreFail("Unknown XP overflow policy.", out reason);
            if (saved.Settlement != null && !saved.IsConfirmed)
                return RestoreFail("An unconfirmed plan cannot contain an XP settlement.", out reason);
            if (saved.HasSettlement && saved.Settlement == null)
                return RestoreFail("Saved life progress is missing its declared XP settlement.", out reason);
            if (saved.HasUndeclaredSettlementData)
                return RestoreFail("Saved life progress hides an existing XP settlement.", out reason);
            if (!saved.IsTerminalInterruptionEnvelopeValid() ||
                (saved.IsTerminalInterrupted && saved.HalfMonthOffset != calendar.TotalHalfMonths - 1))
                return RestoreFail("Saved terminal interruption is not at the final paid boundary.", out reason);
            if (saved.ResourceMode != LifeResourceMode.LegacyXpOnly && saved.ResourceMode != LifeResourceMode.Resources)
                return RestoreFail("Saved life resource mode is missing or unknown.", out reason);
            if ((resourcePolicy == null) != (resolveResources == null) || saved.HasUndeclaredResourceData ||
                (saved.ResourceMode == LifeResourceMode.LegacyXpOnly && saved.Settlement != null && saved.Settlement.HasResourcePayload))
                return RestoreFail("Saved resource payload or configured resolver is inconsistent.", out reason);
            if (saved.ResourceMode == LifeResourceMode.Resources && (resourcePolicy == null || saved.Resources == null ||
                (saved.IsConfirmed && saved.Settlement == null)))
                return RestoreFail("A resource plan requires its policy and a frozen settlement after confirmation.", out reason);

            // The existing PlayerState definition owns stat identities. Do not repair missing, duplicate,
            // or invented entries in a saved player while reconstructing a life plan.
            PlayerState canonical = PlayerState.CreateDebugInitialState();
            if (player.Stats == null || player.Stats.Count != canonical.Stats.Count)
                return RestoreFail("Saved player has an invalid stat collection.", out reason);
            foreach (StatStateEntry stat in canonical.Stats)
                if (!player.TryGetStatProgress(stat.StatId.Value, out int value, out int xp) ||
                    !PlanXpSettlement.ValidProgress(value, xp, player.GrowthProfile))
                    return RestoreFail("Saved player has unknown, duplicate, or invalid stat progress.", out reason);

            try
            {
                if (!saved.IsPreviousPlanValid(isKnownActivity))
                    return RestoreFail("Saved previous calendar activities are invalid.", out reason);
                if (saved.ActivityHistory == null || !saved.ActivityHistory.TryCopyCounts(saved.HalfMonthOffset,
                    calendar.ActivitiesPerHalfMonth, isKnownActivity, out Dictionary<string, int> counts))
                    return RestoreFail("Saved activity history is missing, inconsistent, or contains unknown IDs.", out reason);
                var restored = new HalfMonthXpProgression(calendar, player, isKnownActivity, resolve, policy);
                restored.previousPlanActivityIds = new string[saved.PreviousPlanActivityIds.Count];
                for (int i = 0; i < restored.previousPlanActivityIds.Length; i++)
                    restored.previousPlanActivityIds[i] = saved.PreviousPlanActivityIds[i];
                restored.activityCountsBeforePlan = counts;
                restored.historyKnownFromOffset = saved.ActivityHistory.HistoryKnownFromOffset;
                restored.skippedSlotsBeforePlan = saved.ActivityHistory.SkippedSlots;
                restored.configuredResourcePolicy = resourcePolicy;
                restored.resolveResources = resolveResources;
                restored.ResourceMode = saved.ResourceMode;
                restored.HalfMonthOffset = saved.HalfMonthOffset;
                if (saved.ResourceMode == LifeResourceMode.Resources)
                {
                    restored.activeResourcePolicy = saved.Resources.ToPolicy();
                    restored.ResourceBudgetLimit = saved.Resources.EnergyBudgetLimit;
                    if (restored.activeResourcePolicy == null ||
                        restored.activeResourcePolicy.WageYearPercents.Count < calendar.YearCount ||
                        !ActivityResourceRules.Valid(ResourceProgress.Read(player), restored.activeResourcePolicy, restored.ResourceBudgetLimit) ||
                        (saved.Settlement == null && (player.EnergyBudgetCurrent != restored.ResourceBudgetLimit ||
                         restored.activeResourcePolicy.GetEnergyBudget(player.Fatigue) != restored.ResourceBudgetLimit)))
                        return RestoreFail("Saved resource policy, budget, or player values are invalid.", out reason);
                }
                for (int i = 0; i < saved.ActivityIds.Count; i++)
                {
                    string id = saved.ActivityIds[i];
                    // Unity JSON can represent an unset string slot as either null or empty.
                    // Both mean no selection, never a replacement for a content ID.
                    if (string.IsNullOrEmpty(id))
                    {
                        if (saved.IsConfirmed) return RestoreFail("A confirmed plan contains an empty slot.", out reason);
                        continue;
                    }
                    if (!PlanXpSettlement.ValidId(id) || !restored.Plan.TrySetSlot(i, id, out _))
                        return RestoreFail("Saved activity ID cannot be resolved exactly.", out reason);
                    ActivityGrowthInput catalogEntry = resolve(id);
                    if (catalogEntry == null || !string.Equals(catalogEntry.ActivityId, id, StringComparison.Ordinal))
                        return RestoreFail("Saved activity ID differs from the current catalog identity.", out reason);
                }
                if (saved.IsConfirmed && !restored.Plan.TryConfirm(out _, out _))
                    return RestoreFail("Saved plan cannot be confirmed against the current catalog.", out reason);
                if (saved.Settlement != null)
                {
                    var frozenPolicy = (StatXpOverflowPolicy)saved.Settlement.OverflowPolicy;
                    if (!Enum.IsDefined(typeof(StatXpOverflowPolicy), frozenPolicy) ||
                        (frozenPolicy != policy && !(ReferenceEquals(player.GrowthProfile, ProgressionProfiles.Legacy) &&
                            frozenPolicy == StatXpOverflowPolicy.RequireDecision && policy == StatXpOverflowPolicy.Discard)))
                        return RestoreFail("Saved XP policy is not an allowed frozen-to-future transition.", out reason);
                    if (!PlanXpSettlement.TryRestore(restored.Plan, player, frozenPolicy, saved.Settlement,
                        restored.activeResourcePolicy, restored.CurrentDate.Year, restored.ResourceBudgetLimit,
                        out PlanXpSettlement settlement, out reason, allowCompletedPlanResourceChanges, coreXpBaseline)) return false;
                    restored.Settlement = settlement;
                }
                restored.terminalInterrupted = saved.IsTerminalInterrupted;
                restored.terminalSettledSlots = saved.TerminalSettledSlots;
                restored.terminalSkippedSlots = saved.TerminalSkippedSlots;
                progression = restored;
                return true;
            }
            catch (ArgumentException) { return RestoreFail("Saved life progress contains invalid data.", out reason); }
            catch (InvalidOperationException) { return RestoreFail("The activity catalog cannot resolve saved life progress.", out reason); }
            catch (OverflowException) { return RestoreFail("Saved life progress exceeds supported numeric limits.", out reason); }
        }

        private static bool RestoreFail(string message, out string reason)
        { reason = message; return false; }

        private static bool Fail(PlanCalendarFailure result, out PlanCalendarFailure failure)
        {
            failure = result;
            return false;
        }
    }
}
