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
        internal void MarkLegacyCalendar() => previousPlanActivityIds = Array.Empty<string>();
        internal bool IsPreviousPlanValid(Func<string, bool> known = null)
        {
            if (previousPlanActivityIds == null || activityIds == null) return false;
            if (previousPlanActivityIds.Length == 0) return true; // Old saves have no ordered history.
            if (halfMonthOffset <= 0 || previousPlanActivityIds.Length != activityIds.Length) return false;
            foreach (string id in previousPlanActivityIds)
                if (string.IsNullOrWhiteSpace(id) || (known != null && !known(id))) return false;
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

        internal bool IsActivityHistoryValid() => activityHistory != null && activityIds != null &&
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
            LifeActivityHistoryState history = null, string[] previousActivities = null)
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

        public int OverflowPolicy => overflowPolicy;
        public int NextSlotIndex => nextSlotIndex;
        public IReadOnlyList<LifeXpInputState> Entries => entries == null ? null : Array.AsReadOnly(entries);
        public IReadOnlyList<LifeXpReceiptState> Receipts => receipts == null ? null : Array.AsReadOnly(receipts);
        public IReadOnlyList<LifeXpStatState> ExpectedStats => expectedStats == null ? null : Array.AsReadOnly(expectedStats);
        public IReadOnlyList<LifeResourceInputState> ResourceInputs => resourceInputs == null ? null : Array.AsReadOnly(resourceInputs);
        public LifeResourceValueState ResourceStart => resourceStart;
        public int PurchaseSchemaVersion => purchaseSchemaVersion;
        public IReadOnlyList<LifePlanPurchaseState> Purchases => purchases == null ? null : Array.AsReadOnly(purchases);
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
            (expectedStats != null && expectedStats.Length != 0) || HasResourcePayload || HasPurchasePayload;

        internal LifeXpSettlementState(int policy, LifeXpInputState[] inputs,
            LifeXpReceiptState[] issued, LifeXpStatState[] expected,
            LifeResourceInputState[] resources = null, LifeResourceValueState resourceInitial = null,
            LifePlanPurchaseState[] itemPurchases = null)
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
        }
    }

    [Serializable]
    public sealed class LifeXpInputState
    {
        [SerializeField] private string activityId;
        [SerializeField] private string statId;
        [SerializeField] private int primaryXp;
        public string ActivityId => activityId;
        public string StatId => statId;
        public int PrimaryXp => primaryXp;
        internal LifeXpInputState(string activity, string stat, int xp)
        { activityId = activity; statId = stat; primaryXp = xp; }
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
        internal bool HasUndeclaredResourceData => !hasResources && resources != null && resources.HasPayload;
        internal LifeXpReceiptState(int slot, string activity, string stat, int award,
            int oldValue, int oldXp, int newValue, int newXp, long discarded, ActivityResourceChange resourceChange = null)
        {
            slotIndex = slot; activityId = activity; statId = stat; awardedXp = award;
            beforeValue = oldValue; beforeXp = oldXp; afterValue = newValue;
            afterXp = newXp; discardedXp = discarded;
            hasResources = resourceChange != null;
            resources = resourceChange == null ? null : new LifeResourceReceiptState(resourceChange);
        }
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
