using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UDT3.State;

namespace UDT3.Runtime
{
    // Technical outcomes only; never serialized as content IDs.
    public enum PlanXpSettlementFailure
    {
        None, NotConfirmed, AlreadyStarted, InvalidContent, InvalidPlayerState,
        InvalidPolicy, CapPolicyPending, OutOfOrder, AlreadyCompleted, PlayerStateChanged, ArithmeticOverflow,
        InsufficientGold, InsufficientEnergy, InvalidResources, PlanIncomplete, NotEditable, ActivityLocked
    }

    public sealed class PlanXpReceipt
    {
        public int SlotIndex { get; }
        public string ActivityId { get; }
        public string StatId { get; }
        public int AwardedXp { get; }
        public bool HasStat => !string.IsNullOrEmpty(StatId);
        public StatXpChange Change { get; }
        public IReadOnlyList<StatXpChange> StatChanges { get; }
        public int TotalAwardedXp
        { get { int total = 0; foreach (var change in StatChanges) total = checked(total + change.AwardedXp); return total; } }
        public bool HasResources => ResourceChange != null;
        public ActivityResourceChange ResourceChange { get; }
        internal PlanXpReceipt(int slot, ActivityGrowthInput input, StatXpChange change, ActivityResourceChange resources = null)
            : this(slot, input, string.IsNullOrEmpty(input.StatId) ? Array.Empty<StatXpChange>() : new[] { change }, resources) { }
        internal PlanXpReceipt(int slot, ActivityGrowthInput input, IReadOnlyList<StatXpChange> changes, ActivityResourceChange resources = null)
        {
            SlotIndex = slot; ActivityId = input.ActivityId; StatId = input.StatId;
            var copy = new StatXpChange[changes.Count];
            for (int i = 0; i < copy.Length; i++) copy[i] = changes[i];
            StatChanges = Array.AsReadOnly(copy);
            AwardedXp = input.PrimaryXp; Change = copy.Length == 0 ? default : copy[0];
            ResourceChange = resources;
        }
    }

    /// <summary>
    /// Applies XP with optional explicitly configured resources. All slots are validated before a plan is claimed.
    /// Captured sessions restore frozen effects without replay. No calendar advance or disk write is implied.
    /// Call on the Unity main thread. A plan object can be claimed once; a new plan may repeat its content.
    /// </summary>
    public sealed class PlanXpSettlement
    {
        private static readonly ConditionalWeakTable<HalfMonthPlan, PlanXpSettlement> Claims =
            new ConditionalWeakTable<HalfMonthPlan, PlanXpSettlement>();
        private readonly PlayerState player;
        private readonly ProgressionProfile growthProfile;
        private readonly StatXpOverflowPolicy policy;
        private readonly Dictionary<string, StatGrowthProgress> expected;
        private readonly List<PlanXpReceipt> receipts = new List<PlanXpReceipt>();
        private readonly LifeResourcePolicy resourcePolicy;
        private readonly ActivityResourceInput[] resourceInputs;
        private readonly ResourceProgress resourceStart;
        private readonly ActivityResourceChange[] resourceChanges;
        private readonly List<LifePlanPurchaseState> purchases = new List<LifePlanPurchaseState>();
        private bool abandoned;
        private readonly ActivityGrowthInput[] mutableEntries;
        private readonly List<ExplorationXpOutcomeState> explorationOutcomes = new List<ExplorationXpOutcomeState>();
        public IReadOnlyList<ActivityGrowthInput> Entries { get; }
        public IReadOnlyList<PlanXpReceipt> Receipts { get; }
        public int SlotCount => Entries.Count;
        public int NextSlotIndex => receipts.Count;
        public bool IsComplete => NextSlotIndex == SlotCount;
        public bool HasResources => resourcePolicy != null;
        public ProgressionProfile GrowthProfile => growthProfile;
        public IReadOnlyList<ActivityResourceChange> ResourceChanges { get; }
        public IReadOnlyList<LifePlanPurchaseState> Purchases => purchases.AsReadOnly();
        internal bool IsPlayer(PlayerState value) => ReferenceEquals(player, value);

        private PlanXpSettlement(PlayerState player, StatXpOverflowPolicy policy,
            ActivityGrowthInput[] entries, Dictionary<string, StatGrowthProgress> expected,
            LifeResourcePolicy resources = null, ActivityResourceInput[] resourceEntries = null,
            ActivityResourceChange[] changes = null, ResourceProgress initial = default)
        {
            this.player = player; growthProfile = player.GrowthProfile; this.policy = policy; this.expected = expected;
            mutableEntries = entries;
            Entries = Array.AsReadOnly(entries);
            Receipts = receipts.AsReadOnly();
            resourcePolicy = resources; resourceInputs = resourceEntries; resourceStart = initial;
            resourceChanges = changes ?? Array.Empty<ActivityResourceChange>();
            ResourceChanges = Array.AsReadOnly(resourceChanges);
        }

        public static bool TryCreate(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure,
            Func<int, ActivityGrowthInput, ActivityGrowthInput> decorateGrowth = null)
            => TryCreateInternal(plan, player, resolve, policy, null, null, 0, 0, true, out session, out failure,
                decorateGrowth, null);

        public static bool TryCreate(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources, int year, int budget,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure,
            Func<int, ActivityGrowthInput, ActivityGrowthInput> decorateGrowth = null,
            Func<int, ActivityResourceInput, ActivityResourceInput> decorateResources = null)
            => TryCreateInternal(plan, player, resolve, policy, resourcePolicy, resolveResources, year, budget, true, out session, out failure,
                decorateGrowth, decorateResources);

        internal static bool TryPreview(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resources, Func<string, ActivityResourceInput> resolveResources, int year, int budget,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure,
            Func<int, ActivityGrowthInput, ActivityGrowthInput> decorateGrowth = null,
            Func<int, ActivityResourceInput, ActivityResourceInput> decorateResources = null)
            => TryCreateInternal(plan, player, resolve, policy, resources, resolveResources, year, budget, false, out session, out failure,
                decorateGrowth, decorateResources);

        private static bool TryCreateInternal(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources, int year, int budget, bool claim,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure,
            Func<int, ActivityGrowthInput, ActivityGrowthInput> decorateGrowth,
            Func<int, ActivityResourceInput, ActivityResourceInput> decorateResources)
        {
            session = null;
            if (plan == null || !plan.TryGetConfirmed(out IReadOnlyList<string> confirmed, out _))
                return Fail(PlanXpSettlementFailure.NotConfirmed, out failure);
            if (claim && Claims.TryGetValue(plan, out _)) return Fail(PlanXpSettlementFailure.AlreadyStarted, out failure);
            if (player == null) return Fail(PlanXpSettlementFailure.InvalidPlayerState, out failure);
            if (!Enum.IsDefined(typeof(StatXpOverflowPolicy), policy))
                return Fail(PlanXpSettlementFailure.InvalidPolicy, out failure);
            bool useResources = resourcePolicy != null;
            if ((useResources && (resolveResources == null || !ActivityResourceRules.Valid(ResourceProgress.Read(player), resourcePolicy, budget) ||
                player.EnergyBudgetCurrent != budget || year < 1 || year > resourcePolicy.WageYearPercents.Count)) ||
                (!useResources && resolveResources != null))
                return Fail(PlanXpSettlementFailure.InvalidResources, out failure);
            PlanGrowthPreview projection;
            try { projection = PlanGrowthPreviewCalculator.Evaluate(confirmed, resolve,
                _ => new StatGrowthProgress(StatGrowthCalculator.StartingValue, 0), player.GrowthProfile); }
            catch (ArgumentException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
            catch (InvalidOperationException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
            catch (OverflowException) { return Fail(PlanXpSettlementFailure.ArithmeticOverflow, out failure); }

            var entries = new ActivityGrowthInput[projection.Steps.Count];
            var originals = new Dictionary<string, StatGrowthProgress>(StringComparer.Ordinal);
            var projected = new Dictionary<string, StatGrowthProgress>(StringComparer.Ordinal);
            var resourceEntries = useResources ? new ActivityResourceInput[entries.Length] : null;
            var changes = useResources ? new ActivityResourceChange[entries.Length] : null;
            ResourceProgress resourceInitial = useResources ? ResourceProgress.Read(player) : default;
            ResourceProgress resourceProjected = resourceInitial;
            for (int i = 0; i < entries.Length; i++)
            {
                ActivityGrowthStep step = projection.Steps[i];
                try
                {
                    entries[i] = decorateGrowth == null ? step.Input : decorateGrowth(i, step.Input);
                    if (entries[i] == null || !string.Equals(entries[i].ActivityId, step.ActivityId, StringComparison.Ordinal))
                        return Fail(PlanXpSettlementFailure.InvalidContent, out failure);
                    entries[i].Validate();
                }
                catch (ArgumentException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
                catch (InvalidOperationException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
                catch (OverflowException) { return Fail(PlanXpSettlementFailure.ArithmeticOverflow, out failure); }
                if (useResources)
                {
                    ActivityResourceInput resource;
                    try
                    {
                        resource = resolveResources(step.ActivityId);
                        if (resource != null && decorateResources != null) resource = decorateResources(i, resource);
                    }
                    catch (ArgumentException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
                    catch (InvalidOperationException) { return Fail(PlanXpSettlementFailure.InvalidContent, out failure); }
                    catch (OverflowException) { return Fail(PlanXpSettlementFailure.ArithmeticOverflow, out failure); }
                    if (resource == null || !string.Equals(resource.ActivityId, step.ActivityId, StringComparison.Ordinal))
                        return Fail(PlanXpSettlementFailure.InvalidContent, out failure);
                    resourceEntries[i] = resource;
                    if (resource.IsWage && !EnsureStat(resource.EfficiencyStatId, player, originals, projected))
                        return Fail(PlanXpSettlementFailure.InvalidPlayerState, out failure);
                    if (!ActivityResourceRules.TryCalculate(resource, resourcePolicy, year, budget, resourceProjected, projected,
                        out ActivityResourceChange resourceChange, out failure)) return false;
                    changes[i] = resourceChange;
                    resourceProjected = resourceChange.After;
                }
                foreach (var grant in entries[i].XpGrants)
                {
                    if (!EnsureStat(grant.StatId, player, originals, projected))
                        return Fail(PlanXpSettlementFailure.InvalidPlayerState, out failure);
                    StatGrowthProgress before = projected[grant.StatId];
                    if (!StatXpRules.TryCalculate(grant.StatId, before.Value, before.ProgressXp, grant.Xp,
                        policy, out StatXpChange change, out StatXpFailure statFailure, player.GrowthProfile))
                        return Fail(Map(statFailure), out failure);
                    projected[grant.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
                }
            }
            session = new PlanXpSettlement(player, policy, entries, originals, resourcePolicy, resourceEntries, changes, resourceInitial);
            // No player mutation or claim occurs until the entire XP/resource projection succeeds.
            if (claim) Claims.Add(plan, session);
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        // Resolve only the next exploration. Original wages/costs were confirmed before the outing;
        // lowering actual XP must not retroactively lower an already promised later wage.
        public bool TryResolveExplorationSlot(RunState run, out PlanXpSettlementFailure failure)
        {
            var source = run?.ExplorationProgress;
            if (run == null || run.SaveVersion != RunState.CurrentSaveVersion || !ReferenceEquals(player, run.PlayerState) ||
                source == null || !source.IsFinished || source.IsSettled || source.HalfMonthOffset != run.HalfMonthIndex ||
                !ExplorationProgressState.Validate(run)) return Fail(PlanXpSettlementFailure.InvalidContent, out failure);
            return ResolveExplorationSlot(source.SlotIndex, source.AwardedXp, source, out failure);
        }

        // Retained only for existing callers/legacy policy0 contracts. New runtime UI uses the owner-bound overload.
        // A numeric quote cannot manufacture policy1 provenance; both save boundaries reject that mismatch.
        public bool TryResolveExplorationSlot(int slotIndex, int actualXp, out PlanXpSettlementFailure failure)
            => ResolveExplorationSlot(slotIndex, actualXp, null, out failure);

        private bool ResolveExplorationSlot(int slotIndex, int actualXp, ExplorationProgressState source,
            out PlanXpSettlementFailure failure)
        {
            if (abandoned || slotIndex != NextSlotIndex || slotIndex < 0 || slotIndex >= SlotCount)
                return Fail(PlanXpSettlementFailure.OutOfOrder, out failure);
            var old = explorationOutcomes.Find(x => x.SlotIndex == slotIndex);
            if (old != null)
            {
                bool same = old.AwardedXp == actualXp && (source == null
                    ? old.XpPolicyVersion == ExplorationXpPolicy.LegacyTime
                    : source.XpPolicyVersion == ExplorationXpPolicy.LegacyTime
                        ? old.XpPolicyVersion == ExplorationXpPolicy.LegacyTime
                        : old.MatchesSource(source));
                failure = same ? PlanXpSettlementFailure.None : PlanXpSettlementFailure.InvalidContent;
                return same;
            }
            var original = Entries[slotIndex];
            if (original.ActivityId != ExplorationXpOutcomeState.ActivityId || original.TotalXp != ExplorationXpPolicy.Cap ||
                actualXp < 0 || actualXp > ExplorationXpPolicy.Cap)
                return Fail(PlanXpSettlementFailure.InvalidContent, out failure);
            var outcome = source == null ? new ExplorationXpOutcomeState(slotIndex, actualXp, original)
                : new ExplorationXpOutcomeState(source, original);
            var actual = ExplorationXpOutcomeState.Scale(original, actualXp);
            if (!outcome.Matches(actual)) return Fail(PlanXpSettlementFailure.InvalidContent, out failure);
            mutableEntries[slotIndex] = actual;
            explorationOutcomes.Add(outcome);
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        public bool TryApplySlot(int expectedSlotIndex, out PlanXpReceipt receipt,
            out PlanXpSettlementFailure failure)
        {
            receipt = null;
            if (!ReferenceEquals(growthProfile, player.GrowthProfile))
                return Fail(PlanXpSettlementFailure.PlayerStateChanged, out failure);
            if (abandoned) return Fail(PlanXpSettlementFailure.NotEditable, out failure);
            if (IsComplete) return Fail(PlanXpSettlementFailure.AlreadyCompleted, out failure);
            if (expectedSlotIndex != NextSlotIndex) return Fail(PlanXpSettlementFailure.OutOfOrder, out failure);
            foreach (KeyValuePair<string, StatGrowthProgress> pair in expected)
                if (!player.TryGetStatProgress(pair.Key, out int value, out int xp) ||
                    value != pair.Value.Value || xp != pair.Value.ProgressXp)
                    return Fail(PlanXpSettlementFailure.PlayerStateChanged, out failure);

            ActivityGrowthInput input = Entries[expectedSlotIndex];
            ActivityResourceChange resources = HasResources ? ResourceChanges[expectedSlotIndex] : null;
            if (resources != null && !resources.Before.Matches(player)) return Fail(PlanXpSettlementFailure.PlayerStateChanged, out failure);
            if (!player.TryApplyGrowthInput(input, policy, resources, out var changes, out StatXpFailure statFailure))
                return Fail(Map(statFailure), out failure);
            foreach (var change in changes) expected[change.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
            receipt = new PlanXpReceipt(expectedSlotIndex, input, changes, resources);
            receipts.Add(receipt);
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        internal bool TryAbandonUnapplied()
        {
            if (receipts.Count != 0 || abandoned) return false;
            abandoned = true;
            return true;
        }

        // Generic unique-item transaction. Content/seller/visit eligibility belongs to the caller.
        // Completed activity receipts stay immutable; only future frozen projections move by the price.
        internal bool TryPurchaseUniqueItem(string itemId, string sellerNpcId, int price, out string reason)
        {
            if (!CanPurchaseUniqueItem(itemId, sellerNpcId, price, out reason)) return false;
            int gold = player.Gold;
            var purchase = new LifePlanPurchaseState(NextSlotIndex, itemId, sellerNpcId, price, gold);
            var rebased = new ActivityResourceChange[SlotCount - NextSlotIndex];
            for (int i = NextSlotIndex; i < SlotCount; i++)
            {
                ActivityResourceChange old = resourceChanges[i];
                rebased[i - NextSlotIndex] = new ActivityResourceChange(
                    new ResourceProgress(old.BeforeGold - price, old.BeforeEnergy, old.BeforeFatigue),
                    new ResourceProgress(old.AfterGold - price, old.AfterEnergy, old.AfterFatigue), old.BonusGoldDelta);
            }
            if (!player.TryPurchaseUniqueItem(itemId, price, gold)) { reason = "PURCHASE_STATE_CHANGED"; return false; }
            purchases.Add(purchase);
            for (int i = NextSlotIndex; i < SlotCount; i++) resourceChanges[i] = rebased[i - NextSlotIndex];
            reason = null;
            return true;
        }

        internal bool CanPurchaseUniqueItem(string itemId, string sellerNpcId, int price, out string reason)
        {
            reason = "PURCHASE_BOUNDARY_REQUIRED";
            if (abandoned || !HasResources || NextSlotIndex < 1 || NextSlotIndex > SlotCount ||
                !ValidId(itemId) || !ValidId(sellerNpcId) || price <= 0) return false;
            if (player.OwnsItem(itemId)) { reason = "ITEM_ALREADY_OWNED"; return false; }
            ResourceProgress boundary = receipts[NextSlotIndex - 1].ResourceChange.After;
            foreach (LifePlanPurchaseState purchase in purchases)
                if (purchase.BoundarySlotCount == NextSlotIndex)
                    boundary = new ResourceProgress(purchase.AfterGold, boundary.Energy, boundary.Fatigue);
            if (!boundary.Matches(player)) { reason = "PURCHASE_STATE_CHANGED"; return false; }
            if (player.Gold < price) { reason = "INSUFFICIENT_GOLD"; return false; }
            for (int i = NextSlotIndex; i < SlotCount; i++)
                if (resourceChanges[i].BeforeGold < price || resourceChanges[i].AfterGold < price)
                { reason = "REMAINING_PLAN_GOLD_REQUIRED"; return false; }
            reason = null;
            return true;
        }

        internal LifeXpSettlementState CaptureState()
        {
            var inputs = new LifeXpInputState[Entries.Count];
            for (int i = 0; i < inputs.Length; i++)
                inputs[i] = new LifeXpInputState(Entries[i]);
            var issued = new LifeXpReceiptState[receipts.Count];
            for (int i = 0; i < issued.Length; i++)
            {
                PlanXpReceipt r = receipts[i];
                issued[i] = new LifeXpReceiptState(r);
            }
            var current = new LifeXpStatState[expected.Count];
            int index = 0;
            // Stable ordering makes snapshots deterministic without relying on dictionary enumeration.
            var ids = new List<string>(expected.Keys);
            ids.Sort(StringComparer.Ordinal);
            foreach (string id in ids)
            {
                StatGrowthProgress progress = expected[id];
                current[index++] = new LifeXpStatState(id, progress.Value, progress.ProgressXp);
            }
            LifeResourceInputState[] resources = null;
            if (HasResources)
            {
                resources = new LifeResourceInputState[resourceInputs.Length];
                for (int i = 0; i < resources.Length; i++) resources[i] = new LifeResourceInputState(resourceInputs[i]);
            }
            return new LifeXpSettlementState((int)policy, inputs, issued, current, resources,
                HasResources ? new LifeResourceValueState(resourceStart) : null, purchases.ToArray(), explorationOutcomes.ToArray());
        }

        internal static bool TryRestore(HalfMonthPlan plan, PlayerState player, StatXpOverflowPolicy policy,
            LifeXpSettlementState saved, out PlanXpSettlement session, out string reason)
            => TryRestore(plan, player, policy, saved, null, 0, 0, out session, out reason);

        internal static bool TryRestore(HalfMonthPlan plan, PlayerState player, StatXpOverflowPolicy policy,
            LifeXpSettlementState saved, LifeResourcePolicy resourcePolicy, int year, int budget,
            out PlanXpSettlement session, out string reason, bool allowCompletedPlanResourceChanges = false,
            CoreXpPlanBaseline coreXpBaseline = null)
        {
            session = null;
            reason = null;
            if (plan == null || !plan.TryGetConfirmed(out IReadOnlyList<string> confirmed, out _) ||
                saved == null || player == null || Claims.TryGetValue(plan, out _))
                return RestoreFail("XP settlement requires an unclaimed confirmed plan and player.", out reason);
            if (!Enum.IsDefined(typeof(StatXpOverflowPolicy), policy) || saved.OverflowPolicy != (int)policy)
                return RestoreFail("Saved XP policy does not match the active policy.", out reason);
            if (saved.Entries == null || saved.Entries.Count != confirmed.Count || saved.Receipts == null ||
                saved.ExpectedStats == null || saved.NextSlotIndex != saved.Receipts.Count ||
                saved.NextSlotIndex < 0 || saved.NextSlotIndex > confirmed.Count)
                return RestoreFail("XP entries, receipts, or cursor are inconsistent.", out reason);
            if (saved.PurchaseSchemaVersion != 1 || saved.Purchases == null)
                return RestoreFail("Inventory purchase schema is missing or invalid.", out reason);
            if (!saved.HasValidXpGrantEnvelope)
                return RestoreFail("Activity XP grant schema is missing or invalid.", out reason);

            var inputs = new ActivityGrowthInput[confirmed.Count];
            var touched = new HashSet<string>(StringComparer.Ordinal);
            bool useResources = resourcePolicy != null;
            if (!useResources && saved.Purchases.Count != 0)
                return RestoreFail("XP-only plans cannot contain purchases.", out reason);
            var ownedPurchases = new HashSet<string>(StringComparer.Ordinal);
            int previousBoundary = 1;
            foreach (LifePlanPurchaseState purchase in saved.Purchases)
            {
                if (purchase == null || purchase.BoundarySlotCount < previousBoundary ||
                    purchase.BoundarySlotCount > saved.NextSlotIndex || !ValidId(purchase.ItemId) ||
                    !ValidId(purchase.SellerNpcId) || purchase.Price <= 0 || purchase.BeforeGold < purchase.Price ||
                    purchase.AfterGold != purchase.BeforeGold - purchase.Price || !ownedPurchases.Add(purchase.ItemId))
                    return RestoreFail("Inventory purchase receipt is invalid.", out reason);
                int ownedCount = 0;
                if (player.InventoryIds != null) foreach (var item in player.InventoryIds)
                    if (item.Value == purchase.ItemId) ownedCount++;
                if (ownedCount != 1) return RestoreFail("Purchased inventory is missing or duplicated.", out reason);
                previousBoundary = purchase.BoundarySlotCount;
            }
            if ((!useResources && saved.HasResourcePayload) || (useResources &&
                (saved.ResourceInputs == null || saved.ResourceInputs.Count != confirmed.Count || saved.ResourceStart == null ||
                 year < 1 || year > resourcePolicy.WageYearPercents.Count)))
                return RestoreFail("Resource settlement mode or frozen inputs are inconsistent.", out reason);
            var resourceEntries = useResources ? new ActivityResourceInput[confirmed.Count] : null;
            ResourceProgress initialResources = useResources ? saved.ResourceStart.ToProgress() : default;
            if (useResources && (!ActivityResourceRules.Valid(initialResources, resourcePolicy, budget) || initialResources.Energy != budget))
                return RestoreFail("Resource settlement initial values are invalid.", out reason);
            for (int i = 0; i < inputs.Length; i++)
            {
                LifeXpInputState e = saved.Entries[i];
                if (e == null || !string.Equals(e.ActivityId, confirmed[i], StringComparison.Ordinal) ||
                    e.PrimaryXp < 0 || (!string.IsNullOrEmpty(e.StatId) && !ValidId(e.StatId)) ||
                    (string.IsNullOrEmpty(e.StatId) && e.PrimaryXp != 0))
                    return RestoreFail("Frozen XP input does not match its activity or stat binding.", out reason);
                try { inputs[i] = e.ToInput(); }
                catch (ArgumentException) { return RestoreFail("Frozen XP grants are invalid.", out reason); }
                catch (InvalidOperationException) { return RestoreFail("Frozen XP grants are invalid.", out reason); }
                catch (OverflowException) { return RestoreFail("Frozen XP grant total exceeds the range.", out reason); }
                foreach (var grant in inputs[i].XpGrants) touched.Add(grant.StatId);
                if (useResources)
                {
                    LifeResourceInputState r = saved.ResourceInputs[i];
                    if (r == null || !string.Equals(r.ActivityId, confirmed[i], StringComparison.Ordinal))
                        return RestoreFail("Frozen resource input does not match its activity.", out reason);
                    try { resourceEntries[i] = r.ToInput(); }
                    catch (ArgumentException) { return RestoreFail("Frozen resource input is invalid.", out reason); }
                    if (resourceEntries[i].IsWage) touched.Add(resourceEntries[i].EfficiencyStatId);
                }
            }

            // Keep original confirmation inputs for resource projections, actual inputs for XP receipts.
            var wageProjectionInputs = (ActivityGrowthInput[])inputs.Clone();
            var outcomeSlots = new HashSet<int>();
            if (saved.ExplorationOutcomes != null) foreach (var outcome in saved.ExplorationOutcomes)
            {
                if (outcome == null || outcome.SlotIndex < 0 || outcome.SlotIndex >= inputs.Length ||
                    outcome.SlotIndex > saved.NextSlotIndex || !outcomeSlots.Add(outcome.SlotIndex) ||
                    !outcome.Matches(inputs[outcome.SlotIndex]))
                    return RestoreFail("Actual exploration XP receipt is invalid.", out reason);
                wageProjectionInputs[outcome.SlotIndex] = outcome.ConfirmedInput;
            }

            // A Core reward may legally follow a fully paid plan. Its validated,
            // exact checkpoint baseline reconciles the two ledgers; frozen life
            // receipts and their original ExpectedStats remain authoritative.
            if (coreXpBaseline != null && (!coreXpBaseline.IsApplicableTo(player, saved) || saved.NextSlotIndex != inputs.Length))
                return RestoreFail("External Core XP baseline does not match this completed plan.", out reason);
            bool ReadCheckpointStat(string id, out int value, out int xp) => coreXpBaseline != null
                ? coreXpBaseline.TryGetExpectedStat(id, out value, out xp)
                : player.TryGetStatProgress(id, out value, out xp);
            var expected = new Dictionary<string, StatGrowthProgress>(StringComparer.Ordinal);
            foreach (LifeXpStatState stat in saved.ExpectedStats)
            {
                if (stat == null || !ValidId(stat.StatId) || !touched.Contains(stat.StatId) ||
                    expected.ContainsKey(stat.StatId) ||
                    !ReadCheckpointStat(stat.StatId, out int value, out int xp) ||
                    value != stat.Value || xp != stat.Xp || !ValidProgress(stat.Value, stat.Xp, player.GrowthProfile))
                    return RestoreFail("Saved touched stat differs from the player or is invalid.", out reason);
                expected.Add(stat.StatId, new StatGrowthProgress(stat.Value, stat.Xp));
            }
            if (expected.Count != touched.Count)
                return RestoreFail("Saved XP settlement is missing touched stats.", out reason);

            var issued = new List<PlanXpReceipt>();
            var chain = new Dictionary<string, StatGrowthProgress>(StringComparer.Ordinal);
            for (int i = 0; i < saved.Receipts.Count; i++)
            {
                LifeXpReceiptState r = saved.Receipts[i];
                ActivityGrowthInput input = inputs[i];
                if (r == null || r.SlotIndex != i ||
                    !string.Equals(r.ActivityId, input.ActivityId, StringComparison.Ordinal) ||
                    !string.Equals(r.StatId, input.StatId, StringComparison.Ordinal) || r.AwardedXp != input.PrimaryXp)
                    return RestoreFail("XP receipt order or frozen effect is invalid.", out reason);
                if (r.HasUndeclaredResourceData || r.HasResources != useResources || (useResources && r.Resources == null))
                    return RestoreFail("Receipt resource presence does not match the plan mode.", out reason);
                var changes = new List<StatXpChange>();
                var statReceipts = r.StatReceipts();
                if (statReceipts.Count != input.XpGrants.Count)
                    return RestoreFail("XP receipt grant count differs from its frozen input.", out reason);
                if (input.XpGrants.Count == 0)
                {
                    if (r.BeforeValue != 0 || r.BeforeXp != 0 || r.AfterValue != 0 || r.AfterXp != 0 || r.DiscardedXp != 0)
                        return RestoreFail("A no-XP receipt contains an unexpected stat change.", out reason);
                }
                for (int j = 0; j < input.XpGrants.Count; j++)
                {
                    var grant = input.XpGrants[j]; var issuedStat = statReceipts[j];
                    if (issuedStat == null || issuedStat.StatId != grant.StatId || issuedStat.AwardedXp != grant.Xp)
                        return RestoreFail("XP receipt has the wrong grant identity or amount.", out reason);
                    if (chain.TryGetValue(grant.StatId, out StatGrowthProgress previous) &&
                        (previous.Value != issuedStat.BeforeValue || previous.ProgressXp != issuedStat.BeforeXp))
                        return RestoreFail("XP receipt history is not continuous.", out reason);
                    if (!StatXpRules.TryCalculate(grant.StatId, issuedStat.BeforeValue, issuedStat.BeforeXp, grant.Xp,
                        policy, out StatXpChange change, out _, player.GrowthProfile) || change.AfterValue != issuedStat.AfterValue ||
                        change.AfterXp != issuedStat.AfterXp || change.DiscardedXp != issuedStat.DiscardedXp)
                        return RestoreFail("XP receipt does not match the growth rules.", out reason);
                    chain[grant.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
                    changes.Add(change);
                }
                issued.Add(new PlanXpReceipt(i, input, changes));
            }
            foreach (KeyValuePair<string, StatGrowthProgress> pair in chain)
                if (expected[pair.Key].Value != pair.Value.Value || expected[pair.Key].ProgressXp != pair.Value.ProgressXp)
                    return RestoreFail("XP receipt history does not end at the saved player state.", out reason);

            // Validate all remaining effects before claiming. Never re-resolve frozen XP from a changed catalog.
            var projected = new Dictionary<string, StatGrowthProgress>(expected, StringComparer.Ordinal);
            for (int i = saved.NextSlotIndex; i < inputs.Length; i++)
            {
                ActivityGrowthInput input = inputs[i];
                foreach (var grant in input.XpGrants)
                {
                    StatGrowthProgress before = projected[grant.StatId];
                    if (!StatXpRules.TryCalculate(grant.StatId, before.Value, before.ProgressXp, grant.Xp,
                        policy, out StatXpChange change, out _, player.GrowthProfile))
                        return RestoreFail("Remaining XP cannot be applied with the current rules and policy.", out reason);
                    projected[grant.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
                }
            }

            ActivityResourceChange[] resourceChanges = null;
            if (useResources)
            {
                // Recover the original stat inputs from the first receipt for each awarded stat.
                // Efficiency-only stats are also observed, but never awarded XP by inference.
                var initialStats = new Dictionary<string, StatGrowthProgress>(expected, StringComparer.Ordinal);
                var rewound = new HashSet<string>(StringComparer.Ordinal);
                foreach (LifeXpReceiptState receipt in saved.Receipts)
                    foreach (var statReceipt in receipt.StatReceipts())
                        if (rewound.Add(statReceipt.StatId))
                            initialStats[statReceipt.StatId] = new StatGrowthProgress(statReceipt.BeforeValue, statReceipt.BeforeXp);
                ResourceProgress projectedResources = initialResources;
                ResourceProgress currentResources = initialResources;
                int purchaseIndex = 0;
                resourceChanges = new ActivityResourceChange[inputs.Length];
                for (int i = 0; i < inputs.Length; i++)
                {
                    if (!ApplySavedPurchases(saved.Purchases, i, ref purchaseIndex, ref projectedResources))
                        return RestoreFail("Purchase payment does not match the resource chain.", out reason);
                    if (i == saved.NextSlotIndex) currentResources = projectedResources;
                    if (!ActivityResourceRules.TryCalculate(resourceEntries[i], resourcePolicy, year, budget, projectedResources,
                        initialStats, out ActivityResourceChange change, out _))
                        return RestoreFail("Frozen resource projection cannot be settled.", out reason);
                    resourceChanges[i] = change;
                    projectedResources = change.After;
                    if (i < saved.Receipts.Count)
                    {
                        if (!saved.Receipts[i].Resources.Matches(change))
                            return RestoreFail("Resource receipt arithmetic or history is invalid.", out reason);
                        issued[i] = new PlanXpReceipt(i, inputs[i], issued[i].StatChanges, change);
                    }
                    foreach (var grant in wageProjectionInputs[i].XpGrants)
                    {
                        StatGrowthProgress before = initialStats[grant.StatId];
                        if (!StatXpRules.TryCalculate(grant.StatId, before.Value, before.ProgressXp, grant.Xp,
                            policy, out StatXpChange statChange, out _, player.GrowthProfile)) return RestoreFail("Frozen XP projection is invalid.", out reason);
                        initialStats[grant.StatId] = new StatGrowthProgress(statChange.AfterValue, statChange.AfterXp);
                    }
                }
                if (!ApplySavedPurchases(saved.Purchases, inputs.Length, ref purchaseIndex, ref projectedResources) ||
                    purchaseIndex != saved.Purchases.Count)
                    return RestoreFail("Final purchase boundary is invalid.", out reason);
                if (saved.NextSlotIndex == inputs.Length) currentResources = projectedResources;
                // Legacy completed plans keep their prior compatibility contract. A new purchase ledger
                // must still end at the player's balance after slot four, unless the caller establishes
                // that this exact completed plan has handed control to Core (or returned from it).
                if (!ActivityResourceRules.Valid(ResourceProgress.Read(player), resourcePolicy, budget) ||
                    ((saved.NextSlotIndex < inputs.Length ||
                      (saved.Purchases.Count > 0 && !allowCompletedPlanResourceChanges)) && !currentResources.Matches(player)))
                    return RestoreFail("Pending resource settlement differs from the current player.", out reason);
            }

            var restored = new PlanXpSettlement(player, policy, inputs, expected, resourcePolicy, resourceEntries,
                resourceChanges, initialResources);
            restored.receipts.AddRange(issued);
            if (saved.ExplorationOutcomes != null) restored.explorationOutcomes.AddRange(saved.ExplorationOutcomes);
            foreach (LifePlanPurchaseState purchase in saved.Purchases) restored.purchases.Add(purchase);
            Claims.Add(plan, restored);
            session = restored;
            return true;
        }

        private static bool ApplySavedPurchases(IReadOnlyList<LifePlanPurchaseState> saved, int boundary,
            ref int index, ref ResourceProgress resources)
        {
            while (index < saved.Count && saved[index].BoundarySlotCount == boundary)
            {
                LifePlanPurchaseState purchase = saved[index++];
                if (resources.Gold != purchase.BeforeGold) return false;
                resources = new ResourceProgress(purchase.AfterGold, resources.Energy, resources.Fatigue);
            }
            return true;
        }

        private static bool EnsureStat(string id, PlayerState player, Dictionary<string, StatGrowthProgress> originals,
            Dictionary<string, StatGrowthProgress> projected)
        {
            if (projected.ContainsKey(id)) return true;
            if (!player.TryGetStatProgress(id, out int value, out int xp) || !ValidProgress(value, xp, player.GrowthProfile)) return false;
            var progress = new StatGrowthProgress(value, xp);
            originals.Add(id, progress); projected.Add(id, progress);
            return true;
        }

        internal static bool ValidId(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;
            for (int i = 0; i < id.Length; i++) if (char.IsWhiteSpace(id[i])) return false;
            return true;
        }

        internal static bool ValidProgress(int value, int xp, ProgressionProfile profile = null)
        {
            try { StatGrowthCalculator.EvaluateFromProgress(value, xp, 0, profile); return true; }
            catch (ArgumentOutOfRangeException) { return false; }
            catch (OverflowException) { return false; }
        }

        private static bool RestoreFail(string message, out string reason)
        { reason = message; return false; }

        private static PlanXpSettlementFailure Map(StatXpFailure failure)
        {
            switch (failure)
            {
                case StatXpFailure.CapPolicyPending: return PlanXpSettlementFailure.CapPolicyPending;
                case StatXpFailure.InvalidPolicy: return PlanXpSettlementFailure.InvalidPolicy;
                case StatXpFailure.Overflow: return PlanXpSettlementFailure.ArithmeticOverflow;
                default: return PlanXpSettlementFailure.InvalidPlayerState;
            }
        }
        private static bool Fail(PlanXpSettlementFailure result, out PlanXpSettlementFailure failure)
        {
            failure = result;
            return false;
        }
    }
}
