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
        public bool HasResources => ResourceChange != null;
        public ActivityResourceChange ResourceChange { get; }
        internal PlanXpReceipt(int slot, ActivityGrowthInput input, StatXpChange change, ActivityResourceChange resources = null)
        {
            SlotIndex = slot; ActivityId = input.ActivityId; StatId = input.StatId;
            AwardedXp = input.PrimaryXp; Change = change;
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
        private readonly StatXpOverflowPolicy policy;
        private readonly Dictionary<string, StatGrowthProgress> expected;
        private readonly List<PlanXpReceipt> receipts = new List<PlanXpReceipt>();
        private readonly LifeResourcePolicy resourcePolicy;
        private readonly ActivityResourceInput[] resourceInputs;
        private readonly ResourceProgress resourceStart;
        private readonly ActivityResourceChange[] resourceChanges;
        private readonly List<LifePlanPurchaseState> purchases = new List<LifePlanPurchaseState>();
        private bool abandoned;
        public IReadOnlyList<ActivityGrowthInput> Entries { get; }
        public IReadOnlyList<PlanXpReceipt> Receipts { get; }
        public int SlotCount => Entries.Count;
        public int NextSlotIndex => receipts.Count;
        public bool IsComplete => NextSlotIndex == SlotCount;
        public bool HasResources => resourcePolicy != null;
        public IReadOnlyList<ActivityResourceChange> ResourceChanges { get; }
        public IReadOnlyList<LifePlanPurchaseState> Purchases => purchases.AsReadOnly();
        internal bool IsPlayer(PlayerState value) => ReferenceEquals(player, value);

        private PlanXpSettlement(PlayerState player, StatXpOverflowPolicy policy,
            ActivityGrowthInput[] entries, Dictionary<string, StatGrowthProgress> expected,
            LifeResourcePolicy resources = null, ActivityResourceInput[] resourceEntries = null,
            ActivityResourceChange[] changes = null, ResourceProgress initial = default)
        {
            this.player = player; this.policy = policy; this.expected = expected;
            Entries = Array.AsReadOnly(entries);
            Receipts = receipts.AsReadOnly();
            resourcePolicy = resources; resourceInputs = resourceEntries; resourceStart = initial;
            resourceChanges = changes ?? Array.Empty<ActivityResourceChange>();
            ResourceChanges = Array.AsReadOnly(resourceChanges);
        }

        public static bool TryCreate(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure)
            => TryCreateInternal(plan, player, resolve, policy, null, null, 0, 0, true, out session, out failure);

        public static bool TryCreate(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources, int year, int budget,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure)
            => TryCreateInternal(plan, player, resolve, policy, resourcePolicy, resolveResources, year, budget, true, out session, out failure);

        internal static bool TryPreview(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resources, Func<string, ActivityResourceInput> resolveResources, int year, int budget,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure)
            => TryCreateInternal(plan, player, resolve, policy, resources, resolveResources, year, budget, false, out session, out failure);

        private static bool TryCreateInternal(HalfMonthPlan plan, PlayerState player,
            Func<string, ActivityGrowthInput> resolve, StatXpOverflowPolicy policy,
            LifeResourcePolicy resourcePolicy, Func<string, ActivityResourceInput> resolveResources, int year, int budget, bool claim,
            out PlanXpSettlement session, out PlanXpSettlementFailure failure)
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
            try { projection = PlanGrowthPreviewCalculator.Evaluate(confirmed, resolve); }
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
                entries[i] = new ActivityGrowthInput(step.ActivityId, step.StatId, step.AwardedXp);
                if (useResources)
                {
                    ActivityResourceInput resource;
                    try { resource = resolveResources(step.ActivityId); }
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
                if (string.IsNullOrEmpty(step.StatId)) continue;
                if (!projected.TryGetValue(step.StatId, out StatGrowthProgress before))
                {
                    if (!player.TryGetStatProgress(step.StatId, out int value, out int xp))
                        return Fail(PlanXpSettlementFailure.InvalidPlayerState, out failure);
                    before = new StatGrowthProgress(value, xp);
                    originals.Add(step.StatId, before);
                }
                if (!StatXpRules.TryCalculate(step.StatId, before.Value, before.ProgressXp, step.AwardedXp,
                    policy, out StatXpChange change, out StatXpFailure statFailure))
                    return Fail(Map(statFailure), out failure);
                projected[step.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
            }
            session = new PlanXpSettlement(player, policy, entries, originals, resourcePolicy, resourceEntries, changes, resourceInitial);
            // No player mutation or claim occurs until the entire XP/resource projection succeeds.
            if (claim) Claims.Add(plan, session);
            failure = PlanXpSettlementFailure.None;
            return true;
        }

        public bool TryApplySlot(int expectedSlotIndex, out PlanXpReceipt receipt,
            out PlanXpSettlementFailure failure)
        {
            receipt = null;
            if (abandoned) return Fail(PlanXpSettlementFailure.NotEditable, out failure);
            if (IsComplete) return Fail(PlanXpSettlementFailure.AlreadyCompleted, out failure);
            if (expectedSlotIndex != NextSlotIndex) return Fail(PlanXpSettlementFailure.OutOfOrder, out failure);
            foreach (KeyValuePair<string, StatGrowthProgress> pair in expected)
                if (!player.TryGetStatProgress(pair.Key, out int value, out int xp) ||
                    value != pair.Value.Value || xp != pair.Value.ProgressXp)
                    return Fail(PlanXpSettlementFailure.PlayerStateChanged, out failure);

            ActivityGrowthInput input = Entries[expectedSlotIndex];
            StatXpChange change = default;
            ActivityResourceChange resources = HasResources ? ResourceChanges[expectedSlotIndex] : null;
            if (resources != null)
            {
                if (!resources.Before.Matches(player)) return Fail(PlanXpSettlementFailure.PlayerStateChanged, out failure);
                if (!player.TryApplyActivityEffect(input, policy, resources, out change, out StatXpFailure statFailure))
                    return Fail(Map(statFailure), out failure);
                if (!string.IsNullOrEmpty(input.StatId)) expected[input.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
            }
            else if (!string.IsNullOrEmpty(input.StatId))
            {
                if (!player.TryApplyStatXp(input.StatId, input.PrimaryXp, policy, out change, out StatXpFailure statFailure))
                    return Fail(Map(statFailure), out failure);
                expected[input.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
            }
            receipt = new PlanXpReceipt(expectedSlotIndex, input, change, resources);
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
                    new ResourceProgress(old.AfterGold - price, old.AfterEnergy, old.AfterFatigue));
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
                inputs[i] = new LifeXpInputState(Entries[i].ActivityId, Entries[i].StatId, Entries[i].PrimaryXp);
            var issued = new LifeXpReceiptState[receipts.Count];
            for (int i = 0; i < issued.Length; i++)
            {
                PlanXpReceipt r = receipts[i];
                issued[i] = new LifeXpReceiptState(r.SlotIndex, r.ActivityId, r.StatId, r.AwardedXp,
                    r.Change.BeforeValue, r.Change.BeforeXp, r.Change.AfterValue, r.Change.AfterXp, r.Change.DiscardedXp, r.ResourceChange);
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
                HasResources ? new LifeResourceValueState(resourceStart) : null, purchases.ToArray());
        }

        internal static bool TryRestore(HalfMonthPlan plan, PlayerState player, StatXpOverflowPolicy policy,
            LifeXpSettlementState saved, out PlanXpSettlement session, out string reason)
            => TryRestore(plan, player, policy, saved, null, 0, 0, out session, out reason);

        internal static bool TryRestore(HalfMonthPlan plan, PlayerState player, StatXpOverflowPolicy policy,
            LifeXpSettlementState saved, LifeResourcePolicy resourcePolicy, int year, int budget,
            out PlanXpSettlement session, out string reason, bool allowCompletedPlanResourceChanges = false)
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
                inputs[i] = new ActivityGrowthInput(e.ActivityId, e.StatId, e.PrimaryXp);
                if (!string.IsNullOrEmpty(e.StatId)) touched.Add(e.StatId);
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

            var expected = new Dictionary<string, StatGrowthProgress>(StringComparer.Ordinal);
            foreach (LifeXpStatState stat in saved.ExpectedStats)
            {
                if (stat == null || !ValidId(stat.StatId) || !touched.Contains(stat.StatId) ||
                    expected.ContainsKey(stat.StatId) ||
                    !player.TryGetStatProgress(stat.StatId, out int value, out int xp) ||
                    value != stat.Value || xp != stat.Xp || !ValidProgress(stat.Value, stat.Xp))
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
                StatXpChange change = default;
                if (string.IsNullOrEmpty(input.StatId))
                {
                    if (r.BeforeValue != 0 || r.BeforeXp != 0 || r.AfterValue != 0 || r.AfterXp != 0 || r.DiscardedXp != 0)
                        return RestoreFail("A no-XP receipt contains an unexpected stat change.", out reason);
                }
                else
                {
                    if (chain.TryGetValue(input.StatId, out StatGrowthProgress previous) &&
                        (previous.Value != r.BeforeValue || previous.ProgressXp != r.BeforeXp))
                        return RestoreFail("XP receipt history is not continuous.", out reason);
                    if (!StatXpRules.TryCalculate(input.StatId, r.BeforeValue, r.BeforeXp, r.AwardedXp,
                        policy, out change, out _) || change.AfterValue != r.AfterValue ||
                        change.AfterXp != r.AfterXp || change.DiscardedXp != r.DiscardedXp)
                        return RestoreFail("XP receipt does not match the growth rules.", out reason);
                    chain[input.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
                }
                issued.Add(new PlanXpReceipt(i, input, change));
            }
            foreach (KeyValuePair<string, StatGrowthProgress> pair in chain)
                if (expected[pair.Key].Value != pair.Value.Value || expected[pair.Key].ProgressXp != pair.Value.ProgressXp)
                    return RestoreFail("XP receipt history does not end at the saved player state.", out reason);

            // Validate all remaining effects before claiming. Never re-resolve frozen XP from a changed catalog.
            var projected = new Dictionary<string, StatGrowthProgress>(expected, StringComparer.Ordinal);
            for (int i = saved.NextSlotIndex; i < inputs.Length; i++)
            {
                ActivityGrowthInput input = inputs[i];
                if (string.IsNullOrEmpty(input.StatId)) continue;
                StatGrowthProgress before = projected[input.StatId];
                if (!StatXpRules.TryCalculate(input.StatId, before.Value, before.ProgressXp, input.PrimaryXp,
                    policy, out StatXpChange change, out _))
                    return RestoreFail("Remaining XP cannot be applied with the current rules and policy.", out reason);
                projected[input.StatId] = new StatGrowthProgress(change.AfterValue, change.AfterXp);
            }

            ActivityResourceChange[] resourceChanges = null;
            if (useResources)
            {
                // Recover the original stat inputs from the first receipt for each awarded stat.
                // Efficiency-only stats are also observed, but never awarded XP by inference.
                var initialStats = new Dictionary<string, StatGrowthProgress>(expected, StringComparer.Ordinal);
                var rewound = new HashSet<string>(StringComparer.Ordinal);
                foreach (LifeXpReceiptState receipt in saved.Receipts)
                    if (!string.IsNullOrEmpty(receipt.StatId) && rewound.Add(receipt.StatId))
                        initialStats[receipt.StatId] = new StatGrowthProgress(receipt.BeforeValue, receipt.BeforeXp);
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
                        issued[i] = new PlanXpReceipt(i, inputs[i], issued[i].Change, change);
                    }
                    if (!string.IsNullOrEmpty(inputs[i].StatId))
                    {
                        StatGrowthProgress before = initialStats[inputs[i].StatId];
                        if (!StatXpRules.TryCalculate(inputs[i].StatId, before.Value, before.ProgressXp, inputs[i].PrimaryXp,
                            policy, out StatXpChange statChange, out _)) return RestoreFail("Frozen XP projection is invalid.", out reason);
                        initialStats[inputs[i].StatId] = new StatGrowthProgress(statChange.AfterValue, statChange.AfterXp);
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
            if (!player.TryGetStatProgress(id, out int value, out int xp) || !ValidProgress(value, xp)) return false;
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

        internal static bool ValidProgress(int value, int xp)
        {
            try { StatGrowthCalculator.EvaluateFromProgress(value, xp, 0); return true; }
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
