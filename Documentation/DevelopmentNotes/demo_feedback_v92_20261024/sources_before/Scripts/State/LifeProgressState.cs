using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    /// <summary>Detached save data. Content references remain exact Stable String IDs.</summary>
    [Serializable]
    public sealed class LifeProgressState
    {
        [SerializeField] private int halfMonthOffset;
        [SerializeField] private string[] activityIds;
        [SerializeField] private bool confirmed;
        [SerializeField] private bool hasSettlement;
        [SerializeField] private LifeXpSettlementState settlement;
        [SerializeField] private LifeResourceMode resourceMode;
        [SerializeField] private LifeResourcePlanState resources;
        [SerializeField] private LifeActivityHistoryState activityHistory;
        [SerializeField] private string[] previousPlanActivityIds;
        // Final-calendar interruption retains the actual settlement cursor. Skipped slots are never receipts.
        [SerializeField] private int terminalInterruptionSchemaVersion;
        [SerializeField] private int terminalSettledSlots;
        [SerializeField] private int terminalSkippedSlots;

        public int HalfMonthOffset => halfMonthOffset;
        public IReadOnlyList<string> ActivityIds => activityIds == null ? null : Array.AsReadOnly(activityIds);
        public bool IsConfirmed => confirmed;
        // Unity can deserialize a null inline class as an empty instance. Presence is explicit.
        public bool HasSettlement => hasSettlement;
        public LifeXpSettlementState Settlement => hasSettlement ? settlement : null;
        internal bool HasUndeclaredSettlementData => !hasSettlement && settlement != null && settlement.HasPayload;
        public LifeResourceMode ResourceMode => resourceMode;
        public LifeResourcePlanState Resources => resourceMode == LifeResourceMode.Resources ? resources : null;
        internal bool HasUndeclaredResourceData => resourceMode != LifeResourceMode.Resources && resources != null && resources.HasPayload;
        public LifeActivityHistoryState ActivityHistory => activityHistory;
        public IReadOnlyList<string> PreviousPlanActivityIds => previousPlanActivityIds == null ? null : Array.AsReadOnly(previousPlanActivityIds);
        public bool IsTerminalInterrupted => terminalInterruptionSchemaVersion == 1;
        public int TerminalSettledSlots => terminalSettledSlots;
        public int TerminalSkippedSlots => terminalSkippedSlots;
        internal bool HasTerminalInterruptionPayload => terminalInterruptionSchemaVersion != 0 || terminalSettledSlots != 0 || terminalSkippedSlots != 0;
        internal bool IsTerminalInterruptionEnvelopeValid()
        {
            if (!HasTerminalInterruptionPayload) return true;
            if (terminalInterruptionSchemaVersion != 1 || !confirmed || !hasSettlement || settlement == null ||
                activityIds == null || settlement.Entries == null || settlement.Entries.Count != activityIds.Length ||
                settlement.Receipts == null || terminalSettledSlots < 0 || terminalSettledSlots > activityIds.Length ||
                terminalSettledSlots != settlement.NextSlotIndex || terminalSettledSlots != settlement.Receipts.Count ||
                terminalSkippedSlots != activityIds.Length - terminalSettledSlots) return false;
            return true;
        }
        internal void MarkLegacyCalendar() => previousPlanActivityIds = Array.Empty<string>();
        internal bool IsPreviousPlanValid(Func<string, bool> known = null)
        {
            if (previousPlanActivityIds == null || activityIds == null) return false;
            if (previousPlanActivityIds.Length == 0) return true; // Old saves have no ordered history.
            if (halfMonthOffset <= 0 || previousPlanActivityIds.Length != activityIds.Length) return false;
            int skipped = 0;
            foreach (string id in previousPlanActivityIds)
            {
                if (string.IsNullOrEmpty(id)) { skipped++; continue; }
                if (string.IsNullOrWhiteSpace(id) || (known != null && !known(id))) return false;
            }
            if(skipped>(activityHistory?.SkippedSlots??0))return false;
            return true;
        }

        internal bool CanMarkLegacyActivityHistory => halfMonthOffset >= 0 && activityIds != null && activityIds.Length > 0 &&
            (activityHistory == null || !activityHistory.HasPayload);

        internal void MarkLegacyActivityHistory()
        {
            // Earlier plans were never recorded by Save3-6. Preserve their unknown status.
            activityHistory = LifeActivityHistoryState.BeginAt(halfMonthOffset);
            MarkLegacyCalendar();
        }

        internal bool IsActivityHistoryValid() => IsTerminalInterruptionEnvelopeValid() && activityHistory != null && activityIds != null &&
            activityHistory.TryCopyCounts(halfMonthOffset, activityIds.Length, null, out _);

        internal bool TryMarkLegacyResources()
        {
            if (resourceMode != LifeResourceMode.Unspecified || (resources != null && resources.HasPayload) ||
                (settlement != null && settlement.HasResourcePayload)) return false;
            resourceMode = LifeResourceMode.LegacyXpOnly;
            resources = null;
            return true;
        }

        internal LifeProgressState(int offset, string[] ids, bool isConfirmed, LifeXpSettlementState xpSettlement,
            LifeResourceMode mode = LifeResourceMode.LegacyXpOnly, LifeResourcePlanState resourceState = null,
            LifeActivityHistoryState history = null, string[] previousActivities = null,
            bool terminalInterrupted = false, int terminalSettledCount = 0, int terminalSkippedCount = 0)
        {
            halfMonthOffset = offset;
            activityIds = (string[])ids.Clone();
            confirmed = isConfirmed;
            hasSettlement = xpSettlement != null;
            settlement = xpSettlement;
            resourceMode = mode;
            resources = resourceState;
            activityHistory = history;
            previousPlanActivityIds = previousActivities == null ? Array.Empty<string>() : (string[])previousActivities.Clone();
            terminalInterruptionSchemaVersion = terminalInterrupted ? 1 : 0;
            terminalSettledSlots = terminalSettledCount;
            terminalSkippedSlots = terminalSkippedCount;
        }
    }

    [Serializable]
    public sealed class LifeXpSettlementState
    {
        // Technical save schema value, never a content identity.
        [SerializeField] private int overflowPolicy;
        [SerializeField] private int nextSlotIndex;
        [SerializeField] private LifeXpInputState[] entries;
        [SerializeField] private LifeXpReceiptState[] receipts;
        [SerializeField] private LifeXpStatState[] expectedStats;
        [SerializeField] private LifeResourceInputState[] resourceInputs;
        [SerializeField] private LifeResourceValueState resourceStart;
        [SerializeField] private int purchaseSchemaVersion;
        [SerializeField] private LifePlanPurchaseState[] purchases;
        [SerializeField] private int xpGrantSchemaVersion;
        [SerializeField] private ExplorationXpOutcomeState[] explorationOutcomes = Array.Empty<ExplorationXpOutcomeState>();
        public IReadOnlyList<ExplorationXpOutcomeState> ExplorationOutcomes => explorationOutcomes == null ? null : Array.AsReadOnly(explorationOutcomes);

        public int OverflowPolicy => overflowPolicy;
        public int NextSlotIndex => nextSlotIndex;
        public IReadOnlyList<LifeXpInputState> Entries => entries == null ? null : Array.AsReadOnly(entries);
        public IReadOnlyList<LifeXpReceiptState> Receipts => receipts == null ? null : Array.AsReadOnly(receipts);
        public IReadOnlyList<LifeXpStatState> ExpectedStats => expectedStats == null ? null : Array.AsReadOnly(expectedStats);
        public IReadOnlyList<LifeResourceInputState> ResourceInputs => resourceInputs == null ? null : Array.AsReadOnly(resourceInputs);
        public LifeResourceValueState ResourceStart => resourceStart;
        public int PurchaseSchemaVersion => purchaseSchemaVersion;
        public IReadOnlyList<LifePlanPurchaseState> Purchases => purchases == null ? null : Array.AsReadOnly(purchases);
        public int XpGrantSchemaVersion => xpGrantSchemaVersion;
        internal bool HasXpGrantPayload
        {
            get
            {
                if (xpGrantSchemaVersion != 0) return true;
                if (entries != null) foreach (var entry in entries) if (entry != null && entry.HasAdditionalXpPayload) return true;
                if (receipts != null) foreach (var receipt in receipts) if (receipt != null && receipt.HasAdditionalXpPayload) return true;
                return false;
            }
        }
        internal bool UpgradeLegacyXpGrants()
        {
            if (HasXpGrantPayload || entries == null || receipts == null) return false;
            foreach (var entry in entries) if (entry == null) return false;
            foreach (var receipt in receipts) if (receipt == null) return false;
            foreach (var entry in entries) entry.MarkLegacySingleStat();
            foreach (var receipt in receipts) receipt.MarkLegacySingleStat();
            xpGrantSchemaVersion = 1;
            return true;
        }
        internal bool HasValidXpGrantEnvelope
        {
            get
            {
                if (xpGrantSchemaVersion != 1 || entries == null || receipts == null) return false;
                foreach (var entry in entries) if (entry == null || entry.AdditionalXpInputs == null) return false;
                foreach (var receipt in receipts) if (receipt == null || receipt.AdditionalStatReceipts == null) return false;
                return true;
            }
        }
        internal bool HasPurchasePayload => purchaseSchemaVersion != 0 || (purchases != null && purchases.Length != 0);
        internal bool UpgradeLegacyPurchases()
        {
            if (HasPurchasePayload) return false;
            purchaseSchemaVersion = 1;
            purchases = Array.Empty<LifePlanPurchaseState>();
            return true;
        }
        internal bool HasResourcePayload => (resourceInputs != null && resourceInputs.Length != 0) ||
            (resourceStart != null && resourceStart.HasPayload) || HasResourceReceipts() ||
            (purchases != null && purchases.Length != 0);
        private bool HasResourceReceipts()
        {
            if (receipts != null) foreach (LifeXpReceiptState receipt in receipts)
                if (receipt != null && (receipt.HasResources || receipt.HasUndeclaredResourceData)) return true;
            return false;
        }
        internal bool HasPayload => overflowPolicy != 0 || nextSlotIndex != 0 ||
            (entries != null && entries.Length != 0) || (receipts != null && receipts.Length != 0) ||
            (expectedStats != null && expectedStats.Length != 0) || (explorationOutcomes != null && explorationOutcomes.Length != 0) || HasResourcePayload || HasPurchasePayload || HasXpGrantPayload;

        internal LifeXpSettlementState(int policy, LifeXpInputState[] inputs,
            LifeXpReceiptState[] issued, LifeXpStatState[] expected,
            LifeResourceInputState[] resources = null, LifeResourceValueState resourceInitial = null,
            LifePlanPurchaseState[] itemPurchases = null, ExplorationXpOutcomeState[] actualExplorations = null)
        {
            overflowPolicy = policy;
            nextSlotIndex = issued.Length;
            entries = (LifeXpInputState[])inputs.Clone();
            receipts = (LifeXpReceiptState[])issued.Clone();
            expectedStats = (LifeXpStatState[])expected.Clone();
            resourceInputs = resources == null ? null : (LifeResourceInputState[])resources.Clone();
            resourceStart = resourceInitial;
            purchaseSchemaVersion = 1;
            purchases = itemPurchases == null ? Array.Empty<LifePlanPurchaseState>() : (LifePlanPurchaseState[])itemPurchases.Clone();
            xpGrantSchemaVersion = 1;
            explorationOutcomes = actualExplorations == null ? Array.Empty<ExplorationXpOutcomeState>() : (ExplorationXpOutcomeState[])actualExplorations.Clone();
        }
    }

    [Serializable]
    public sealed class LifeXpInputState
    {
        [SerializeField] private string activityId;
        [SerializeField] private string statId;
        [SerializeField] private int primaryXp;
        [SerializeField] private LifeXpGrantState[] additionalXpInputs;
        public string ActivityId => activityId;
        public string StatId => statId;
        public int PrimaryXp => primaryXp;
        public IReadOnlyList<LifeXpGrantState> AdditionalXpInputs => additionalXpInputs == null ? null : Array.AsReadOnly(additionalXpInputs);
        internal bool HasAdditionalXpPayload => additionalXpInputs != null && additionalXpInputs.Length != 0;
        internal void MarkLegacySingleStat() => additionalXpInputs = Array.Empty<LifeXpGrantState>();
        internal LifeXpInputState(string activity, string stat, int xp)
        { activityId = activity; statId = stat; primaryXp = xp; additionalXpInputs = Array.Empty<LifeXpGrantState>(); }
        internal LifeXpInputState(ActivityGrowthInput input) : this(input.ActivityId, input.StatId, input.PrimaryXp)
        {
            additionalXpInputs = new LifeXpGrantState[Math.Max(0, input.XpGrants.Count - 1)];
            for (int i = 0; i < additionalXpInputs.Length; i++) additionalXpInputs[i] = new LifeXpGrantState(input.XpGrants[i + 1]);
        }
        internal ActivityGrowthInput ToInput()
        {
            if (additionalXpInputs == null) throw new ArgumentException("XP grants are missing.");
            if (additionalXpInputs.Length == 0)
            { var legacyInput = new ActivityGrowthInput(activityId, statId, primaryXp); legacyInput.Validate(); return legacyInput; }
            var grants = new List<ActivityStatXpGrant>();
            if (!string.IsNullOrEmpty(statId)) grants.Add(new ActivityStatXpGrant(statId, primaryXp));
            else if (primaryXp != 0 || additionalXpInputs.Length != 0) throw new ArgumentException("No-stat input contains XP.");
            foreach (var grant in additionalXpInputs)
            {
                if (grant == null) throw new ArgumentException("Null additional XP grant.");
                grants.Add(new ActivityStatXpGrant(grant.StatId, grant.Xp));
            }
            var input = new ActivityGrowthInput(activityId, grants); input.Validate(); return input;
        }
    }

    [Serializable]
    public sealed class LifeXpGrantState
    {
        [SerializeField] private string statId;
        [SerializeField] private int xp;
        public string StatId => statId;
        public int Xp => xp;
        internal LifeXpGrantState(ActivityStatXpGrant grant) { statId = grant.StatId; xp = grant.Xp; }
    }

    [Serializable]
    public sealed class LifeXpReceiptState
    {
        [SerializeField] private int slotIndex;
        [SerializeField] private string activityId;
        [SerializeField] private string statId;
        [SerializeField] private int awardedXp;
        [SerializeField] private int beforeValue;
        [SerializeField] private int beforeXp;
        [SerializeField] private int afterValue;
        [SerializeField] private int afterXp;
        [SerializeField] private long discardedXp;
        [SerializeField] private bool hasResources;
        [SerializeField] private LifeResourceReceiptState resources;
        [SerializeField] private LifeXpStatReceiptState[] additionalStatReceipts;
        public int SlotIndex => slotIndex;
        public string ActivityId => activityId;
        public string StatId => statId;
        public int AwardedXp => awardedXp;
        public int BeforeValue => beforeValue;
        public int BeforeXp => beforeXp;
        public int AfterValue => afterValue;
        public int AfterXp => afterXp;
        public long DiscardedXp => discardedXp;
        public bool HasResources => hasResources;
        public LifeResourceReceiptState Resources => hasResources ? resources : null;
        public IReadOnlyList<LifeXpStatReceiptState> AdditionalStatReceipts => additionalStatReceipts == null ? null : Array.AsReadOnly(additionalStatReceipts);
        internal bool HasAdditionalXpPayload => additionalStatReceipts != null && additionalStatReceipts.Length != 0;
        internal void MarkLegacySingleStat() => additionalStatReceipts = Array.Empty<LifeXpStatReceiptState>();
        internal bool HasUndeclaredResourceData => !hasResources && resources != null && resources.HasPayload;
        internal LifeXpReceiptState(int slot, string activity, string stat, int award,
            int oldValue, int oldXp, int newValue, int newXp, long discarded, ActivityResourceChange resourceChange = null)
        {
            slotIndex = slot; activityId = activity; statId = stat; awardedXp = award;
            beforeValue = oldValue; beforeXp = oldXp; afterValue = newValue;
            afterXp = newXp; discardedXp = discarded;
            hasResources = resourceChange != null;
            resources = resourceChange == null ? null : new LifeResourceReceiptState(resourceChange);
            additionalStatReceipts = Array.Empty<LifeXpStatReceiptState>();
        }
        internal LifeXpReceiptState(PlanXpReceipt receipt) : this(receipt.SlotIndex, receipt.ActivityId, receipt.StatId,
            receipt.AwardedXp, receipt.Change.BeforeValue, receipt.Change.BeforeXp, receipt.Change.AfterValue,
            receipt.Change.AfterXp, receipt.Change.DiscardedXp, receipt.ResourceChange)
        {
            additionalStatReceipts = new LifeXpStatReceiptState[Math.Max(0, receipt.StatChanges.Count - 1)];
            for (int i = 0; i < additionalStatReceipts.Length; i++) additionalStatReceipts[i] = new LifeXpStatReceiptState(receipt.StatChanges[i + 1]);
        }
        internal IReadOnlyList<LifeXpStatReceiptState> StatReceipts()
        {
            var result = new List<LifeXpStatReceiptState>();
            if (!string.IsNullOrEmpty(statId)) result.Add(new LifeXpStatReceiptState(statId, awardedXp,
                beforeValue, beforeXp, afterValue, afterXp, discardedXp));
            if (additionalStatReceipts != null) result.AddRange(additionalStatReceipts);
            return result.AsReadOnly();
        }
    }

    [Serializable]
    public sealed class LifeXpStatReceiptState
    {
        [SerializeField] private string statId;
        [SerializeField] private int awardedXp, beforeValue, beforeXp, afterValue, afterXp;
        [SerializeField] private long discardedXp;
        public string StatId => statId;
        public int AwardedXp => awardedXp;
        public int BeforeValue => beforeValue;
        public int BeforeXp => beforeXp;
        public int AfterValue => afterValue;
        public int AfterXp => afterXp;
        public long DiscardedXp => discardedXp;
        internal LifeXpStatReceiptState(string stat, int award, int oldValue, int oldXp, int newValue, int newXp, long discarded)
        { statId = stat; awardedXp = award; beforeValue = oldValue; beforeXp = oldXp; afterValue = newValue; afterXp = newXp; discardedXp = discarded; }
        internal LifeXpStatReceiptState(StatXpChange change) : this(change.StatId, change.AwardedXp,
            change.BeforeValue, change.BeforeXp, change.AfterValue, change.AfterXp, change.DiscardedXp) { }
    }

    [Serializable]
    public sealed class LifeXpStatState
    {
        [SerializeField] private string statId;
        [SerializeField] private int value;
        [SerializeField] private int xp;
        public string StatId => statId;
        public int Value => value;
        public int Xp => xp;
        internal LifeXpStatState(string stat, int statValue, int progressXp)
        { statId = stat; value = statValue; xp = progressXp; }
    }
}
