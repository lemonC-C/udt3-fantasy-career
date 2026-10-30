using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    [Serializable] public sealed class MaterialBalance
    {
        [SerializeField] private string resourceId;
        [SerializeField] private int quantity;
        public string ResourceId => resourceId;
        public int Quantity => quantity;
        internal MaterialBalance(string id, int count) { resourceId = id; quantity = count; }
        internal void SetQuantity(int count) { quantity = count; }
    }

    [Serializable] public sealed class MaterialPickupReceipt
    {
        [SerializeField] private string occurrenceId, resourceId, sourceRegionId;
        [SerializeField] private int quantity, inventoryRevision, halfMonthOffset;
        public string OccurrenceId => occurrenceId;
        public string ResourceId => resourceId;
        public string SourceRegionId => sourceRegionId;
        public int Quantity => quantity;
        public int InventoryRevision => inventoryRevision;
        public int HalfMonthOffset => halfMonthOffset;
        internal MaterialPickupReceipt(string occurrence, string resource, string region, int count, int revision, int offset)
        { occurrenceId = occurrence; resourceId = resource; sourceRegionId = region; quantity = count; inventoryRevision = revision; halfMonthOffset = offset; }
    }

    [Serializable] public sealed class TrustQuestArrivalReceipt
    {
        [SerializeField] private string questId, sourceOccurrenceId;
        [SerializeField] private int definitionVersion, halfMonthOffset;
        [SerializeField] private bool read, tracked, arrivalAcknowledged;
        public string QuestId => questId;
        public string SourceOccurrenceId => sourceOccurrenceId;
        public int DefinitionVersion => definitionVersion;
        public int HalfMonthOffset => halfMonthOffset;
        public bool Read => read;
        public bool Tracked => tracked;
        public bool ArrivalAcknowledged => arrivalAcknowledged;
        internal TrustQuestArrivalReceipt(string quest, string source, int offset)
        { questId = quest; sourceOccurrenceId = source; definitionVersion = 1; halfMonthOffset = offset; }
        internal void MarkRead() { read = true; }
        internal void SetTracked(bool value) { tracked = value; }
        internal void AcknowledgeArrival() { arrivalAcknowledged = true; }
    }

    [Serializable] public sealed class TrustQuestCompletionReceipt
    {
        [SerializeField] private string completionId, questId, npcId, sceneId, sessionId;
        [SerializeField] private string resourceId;
        [SerializeField] private int quantityConsumed, inventoryBefore, inventoryAfter, inventoryRevision;
        [SerializeField] private int affinityBefore, affinityAfter, actualAffinityDelta, halfMonthOffset;
        [SerializeField] private bool feedbackAcknowledged;
        public string CompletionId => completionId;
        public string QuestId => questId;
        public string NpcId => npcId;
        public string SceneId => sceneId;
        public string SessionId => sessionId;
        public string ResourceId => resourceId;
        public int QuantityConsumed => quantityConsumed;
        public int InventoryBefore => inventoryBefore;
        public int InventoryAfter => inventoryAfter;
        public int InventoryRevision => inventoryRevision;
        public int AffinityBefore => affinityBefore;
        public int AffinityAfter => affinityAfter;
        public int ActualAffinityDelta => actualAffinityDelta;
        public int HalfMonthOffset => halfMonthOffset;
        public bool FeedbackAcknowledged => feedbackAcknowledged;
        internal TrustQuestCompletionReceipt(string runId, string scene, string session, int beforeStock, int revision,
            int beforeAffinity, int actualDelta, int offset)
        {
            questId = TrustQuestState.GaiusQuestId; npcId = TrustQuestState.GaiusNpcId;
            completionId = runId + ":" + questId + ":COMPLETED";
            sceneId = scene; sessionId = session; resourceId = TrustQuestState.SoftDryGrassId;
            quantityConsumed = 3; inventoryBefore = beforeStock; inventoryAfter = beforeStock - 3;
            inventoryRevision = revision; affinityBefore = beforeAffinity; actualAffinityDelta = actualDelta;
            affinityAfter = beforeAffinity + actualDelta; halfMonthOffset = offset;
        }
        internal void AcknowledgeFeedback() { feedbackAcknowledged = true; }
    }

    // This is a durable entitlement, not an owned card. No fake card/scene IDs are manufactured.
    [Serializable] public sealed class PendingNpcMemoryCardClaim
    {
        [SerializeField] private string claimId, npcId, sourceOccurrenceId;
        [SerializeField] private int affinityBefore, affinityAfter, halfMonthOffset;
        public string ClaimId => claimId;
        public string NpcId => npcId;
        public string SourceOccurrenceId => sourceOccurrenceId;
        public int AffinityBefore => affinityBefore;
        public int AffinityAfter => affinityAfter;
        public int HalfMonthOffset => halfMonthOffset;
        internal PendingNpcMemoryCardClaim(string run, string npc, string source, int before, int after, int offset)
        { claimId = run + ":NPC_AFFINITY_100:" + npc; npcId = npc; sourceOccurrenceId = source;
            affinityBefore = before; affinityAfter = after; halfMonthOffset = offset; }
    }

    [Serializable] public sealed class AffinityGainReceipt
    {
        [SerializeField] private string receiptId, npcId, sourceOccurrenceId;
        [SerializeField] private int requestedAmount, affinityBefore, affinityAfter, actualDelta, interactionIndex, halfMonthOffset;
        [SerializeField] private bool alreadyRecordedInteraction, feedbackAcknowledged;
        public string ReceiptId => receiptId;
        public string NpcId => npcId;
        public string SourceOccurrenceId => sourceOccurrenceId;
        public int RequestedAmount => requestedAmount;
        public int AffinityBefore => affinityBefore;
        public int AffinityAfter => affinityAfter;
        public int ActualDelta => actualDelta;
        public int InteractionIndex => interactionIndex;
        public int HalfMonthOffset => halfMonthOffset;
        public bool AlreadyRecordedInteraction => alreadyRecordedInteraction;
        public bool FeedbackAcknowledged => feedbackAcknowledged;
        internal AffinityGainReceipt(string run, string npc, string source, int amount, int before, int delta, int index, int offset, bool already)
        { receiptId = run + ":AFFINITY:" + npc + ":" + source; npcId = npc; sourceOccurrenceId = source;
            requestedAmount = amount; affinityBefore = before; actualDelta = delta; affinityAfter = before + delta;
            interactionIndex = index; halfMonthOffset = offset; alreadyRecordedInteraction = already; }
        internal void AcknowledgeFeedback() { feedbackAcknowledged = true; }
    }

    /// <summary>Save21 quantity inventory and quest receipts. Deliberately separate from unique InventoryIds and old Stage.</summary>
    [Serializable] public sealed class TrustQuestState
    {
        public const string GaiusQuestId = "QUEST_GAIUS_TRUST_01";
        public const string GaiusNpcId = "NPC_COACHMAN";
        public const string SoftDryGrassId = "RESOURCE_SOFT_DRY_GRASS";
        public const string GaiusHandoverSceneId = "DLG_COACHMAN_TRUST_01_HANDOVER";
        [SerializeField] private int schemaVersion = 1;
        [SerializeField] private int inventoryRevision;
        [SerializeField] private List<MaterialBalance> materials = new List<MaterialBalance>();
        [SerializeField] private List<MaterialPickupReceipt> pickups = new List<MaterialPickupReceipt>();
        [SerializeField] private List<TrustQuestArrivalReceipt> arrivals = new List<TrustQuestArrivalReceipt>();
        [SerializeField] private List<TrustQuestCompletionReceipt> completions = new List<TrustQuestCompletionReceipt>();
        [SerializeField] private List<PendingNpcMemoryCardClaim> pendingMemoryCardClaims = new List<PendingNpcMemoryCardClaim>();
        [SerializeField] private List<AffinityGainReceipt> affinityGains = new List<AffinityGainReceipt>();
        public int InventoryRevision => inventoryRevision;
        public IReadOnlyList<MaterialBalance> Materials => materials?.AsReadOnly();
        public IReadOnlyList<MaterialPickupReceipt> Pickups => pickups?.AsReadOnly();
        public IReadOnlyList<TrustQuestArrivalReceipt> Arrivals => arrivals?.AsReadOnly();
        public IReadOnlyList<TrustQuestCompletionReceipt> Completions => completions?.AsReadOnly();
        public IReadOnlyList<PendingNpcMemoryCardClaim> PendingMemoryCardClaims => pendingMemoryCardClaims?.AsReadOnly();
        public IReadOnlyList<AffinityGainReceipt> AffinityGains => affinityGains?.AsReadOnly();
        public bool HasPayload => schemaVersion != 1 || materials == null || pickups == null || arrivals == null ||
            completions == null || pendingMemoryCardClaims == null || affinityGains == null || inventoryRevision != 0 || (materials?.Count ?? 0) != 0 || (pickups?.Count ?? 0) != 0 ||
            (arrivals?.Count ?? 0) != 0 || (completions?.Count ?? 0) != 0 || (pendingMemoryCardClaims?.Count ?? 0) != 0 || (affinityGains?.Count ?? 0) != 0;
        public TrustQuestArrivalReceipt GaiusArrival => arrivals?.Find(x => x != null && x.QuestId == GaiusQuestId);
        public TrustQuestCompletionReceipt GaiusCompletion => completions?.Find(x => x != null && x.QuestId == GaiusQuestId);
        public bool IsGaiusAvailable => GaiusArrival != null && GaiusCompletion == null;
        public bool IsGaiusCompleted => GaiusCompletion != null;
        public bool IsGaiusTracked => IsGaiusAvailable && GaiusArrival.Tracked;
        public bool HasPendingArrivalNotice => IsGaiusAvailable && !GaiusArrival.ArrivalAcknowledged;
        public int GetQuantity(string resourceId) => materials?.Find(x => x != null && x.ResourceId == resourceId)?.Quantity ?? 0;
        public int GetTrustStars(string npcId) => npcId == GaiusNpcId && IsGaiusCompleted ? 1 : 0;
        public bool IsBasicLessonUnlocked(string npcId) => GetTrustStars(npcId) >= 1;
        public MaterialPickupReceipt FindPickup(string occurrence) => pickups?.Find(x => x != null && x.OccurrenceId == occurrence);
        public PendingNpcMemoryCardClaim FindMemoryClaim(string npcId) => pendingMemoryCardClaims?.Find(x => x != null && x.NpcId == npcId);
        public AffinityGainReceipt FindAffinityGain(string npcId, string source) => affinityGains?.Find(x => x != null && x.NpcId == npcId && x.SourceOccurrenceId == source);
        public AffinityGainReceipt FindScheduledAffinityGain(string npcId, int index) => affinityGains?.Find(x => x != null && x.NpcId == npcId && x.InteractionIndex == index && index >= 0);
        public AffinityGainReceipt NextPendingAffinityGain => affinityGains?.Find(x => x != null && x.ActualDelta > 0 && !x.FeedbackAcknowledged);

        internal void AddArrival(TrustQuestArrivalReceipt receipt) { arrivals.Add(receipt); }
        internal void ApplyPickup(MaterialPickupReceipt receipt)
        {
            SetQuantity(receipt.ResourceId, checked(GetQuantity(receipt.ResourceId) + receipt.Quantity));
            pickups.Add(receipt); inventoryRevision = receipt.InventoryRevision;
        }
        internal void ApplyCompletion(TrustQuestCompletionReceipt receipt)
        {
            SetQuantity(receipt.ResourceId, receipt.InventoryAfter); completions.Add(receipt);
            inventoryRevision = receipt.InventoryRevision; GaiusArrival.SetTracked(false);
        }
        internal void AddMemoryClaim(PendingNpcMemoryCardClaim claim) { pendingMemoryCardClaims.Add(claim); }
        internal void AddAffinityGain(AffinityGainReceipt gain) { affinityGains.Add(gain); }
        private void SetQuantity(string id, int count)
        {
            var existing = materials.Find(x => x.ResourceId == id);
            if (existing == null) materials.Add(new MaterialBalance(id, count)); else existing.SetQuantity(count);
        }

        public bool ValidateEnvelope(RunState run)
        {
            if (run == null || schemaVersion != 1 || inventoryRevision < 0 || materials == null || pickups == null ||
                arrivals == null || completions == null || pendingMemoryCardClaims == null || affinityGains == null || arrivals.Count > 1 || completions.Count > 1)
                return false;
            var balances = new Dictionary<string, long>(StringComparer.Ordinal);
            var revisions = new HashSet<int>(); var occurrences = new HashSet<string>(StringComparer.Ordinal);
            foreach (var pickup in pickups)
            {
                if (pickup == null || string.IsNullOrWhiteSpace(pickup.OccurrenceId) || string.IsNullOrWhiteSpace(pickup.ResourceId) ||
                    string.IsNullOrWhiteSpace(pickup.SourceRegionId) || pickup.Quantity <= 0 || pickup.HalfMonthOffset < 0 ||
                    pickup.HalfMonthOffset > run.HalfMonthIndex || pickup.InventoryRevision < 1 || pickup.InventoryRevision > inventoryRevision ||
                    !revisions.Add(pickup.InventoryRevision) || !occurrences.Add(pickup.OccurrenceId)) return false;
                if (!balances.ContainsKey(pickup.ResourceId)) balances.Add(pickup.ResourceId, 0);
                balances[pickup.ResourceId] += pickup.Quantity;
            }
            foreach (var arrival in arrivals)
                if (arrival == null || arrival.QuestId != GaiusQuestId || arrival.DefinitionVersion != 1 ||
                    string.IsNullOrWhiteSpace(arrival.SourceOccurrenceId) || arrival.HalfMonthOffset < 0 ||
                    arrival.HalfMonthOffset > run.HalfMonthIndex || run.RelationStates == null ||
                    run.RelationStates.GetFamiliarityOrDefault(GaiusNpcId) < 30) return false;
            foreach (var completion in completions)
            {
                if (completion == null || GaiusArrival == null || completion.QuestId != GaiusQuestId ||
                    completion.NpcId != GaiusNpcId || completion.CompletionId != run.RunId + ":" + GaiusQuestId + ":COMPLETED" ||
                    completion.SceneId != GaiusHandoverSceneId || string.IsNullOrWhiteSpace(completion.SessionId) ||
                    completion.ResourceId != SoftDryGrassId || completion.QuantityConsumed != 3 || completion.InventoryBefore < 3 ||
                    completion.InventoryAfter != completion.InventoryBefore - 3 || completion.InventoryRevision < 1 ||
                    completion.InventoryRevision > inventoryRevision || !revisions.Add(completion.InventoryRevision) ||
                    completion.AffinityBefore < 30 || completion.ActualAffinityDelta != Math.Min(2, Math.Max(0, 100 - completion.AffinityBefore)) ||
                    completion.AffinityAfter != completion.AffinityBefore + completion.ActualAffinityDelta ||
                    run.RelationStates.GetFamiliarityOrDefault(GaiusNpcId) < completion.AffinityAfter ||
                    completion.HalfMonthOffset < GaiusArrival.HalfMonthOffset || completion.HalfMonthOffset > run.HalfMonthIndex ||
                    GaiusArrival.Tracked) return false;
                if (!balances.ContainsKey(completion.ResourceId)) return false;
                balances[completion.ResourceId] -= completion.QuantityConsumed;
                long beforeAtRevision = 0;
                foreach (var pickup in pickups)
                    if (pickup.ResourceId == completion.ResourceId && pickup.InventoryRevision < completion.InventoryRevision) beforeAtRevision += pickup.Quantity;
                if (beforeAtRevision != completion.InventoryBefore) return false;
            }
            if (inventoryRevision != pickups.Count + completions.Count || revisions.Count != inventoryRevision) return false;
            var resourceIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var material in materials)
                if (material == null || string.IsNullOrWhiteSpace(material.ResourceId) || material.Quantity < 0 ||
                    !resourceIds.Add(material.ResourceId) || !balances.TryGetValue(material.ResourceId, out long expected) ||
                    expected != material.Quantity || expected > int.MaxValue) return false;
            if (balances.Count != materials.Count) return false;
            var claimedNpcs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var claim in pendingMemoryCardClaims)
                if (claim == null || string.IsNullOrWhiteSpace(claim.NpcId) || !claimedNpcs.Add(claim.NpcId) ||
                    claim.ClaimId != run.RunId + ":NPC_AFFINITY_100:" + claim.NpcId || string.IsNullOrWhiteSpace(claim.SourceOccurrenceId) ||
                    claim.AffinityBefore < 0 || claim.AffinityBefore >= 100 || claim.AffinityAfter != 100 ||
                    claim.HalfMonthOffset < 0 || claim.HalfMonthOffset > run.HalfMonthIndex ||
                    run.RelationStates == null || run.RelationStates.GetFamiliarityOrDefault(claim.NpcId) < 100) return false;
            var handover = GaiusCompletion;
            if (handover != null)
            {
                var handoverGain = FindAffinityGain(GaiusNpcId, handover.CompletionId);
                if (handoverGain == null || handoverGain.RequestedAmount != 2 || handoverGain.InteractionIndex != -1 ||
                    handoverGain.AffinityBefore != handover.AffinityBefore || handoverGain.AffinityAfter != handover.AffinityAfter ||
                    handoverGain.ActualDelta != handover.ActualAffinityDelta || handoverGain.HalfMonthOffset != handover.HalfMonthOffset) return false;
            }
            if (handover != null && handover.AffinityBefore < 100 && handover.AffinityAfter == 100)
            {
                var claim = FindMemoryClaim(GaiusNpcId);
                if (claim == null || claim.SourceOccurrenceId != handover.CompletionId || claim.AffinityBefore != handover.AffinityBefore ||
                    claim.HalfMonthOffset != handover.HalfMonthOffset) return false;
            }
            var gainKeys = new HashSet<string>(StringComparer.Ordinal);
            var scheduledKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var gain in affinityGains)
            {
                if (gain == null || string.IsNullOrWhiteSpace(gain.NpcId) || string.IsNullOrWhiteSpace(gain.SourceOccurrenceId) ||
                    gain.ReceiptId != run.RunId + ":AFFINITY:" + gain.NpcId + ":" + gain.SourceOccurrenceId || !gainKeys.Add(gain.ReceiptId) ||
                    gain.RequestedAmount < 0 || gain.AffinityBefore < 0 || gain.InteractionIndex < -1 || gain.HalfMonthOffset < 0 ||
                    gain.HalfMonthOffset > run.HalfMonthIndex || (gain.AlreadyRecordedInteraction && gain.InteractionIndex < 0) ||
                    gain.ActualDelta != (gain.AlreadyRecordedInteraction ? 0 : Math.Min(gain.RequestedAmount, Math.Max(0, 100 - gain.AffinityBefore))) ||
                    gain.AffinityAfter != gain.AffinityBefore + gain.ActualDelta || run.RelationStates == null ||
                    run.RelationStates.GetFamiliarityOrDefault(gain.NpcId) < gain.AffinityAfter ||
                    (gain.InteractionIndex >= 0 && !scheduledKeys.Add(gain.NpcId + ":" + gain.InteractionIndex))) return false;
                if (gain.AffinityBefore < 100 && gain.AffinityAfter == 100)
                {
                    var claim = FindMemoryClaim(gain.NpcId);
                    if (claim == null || claim.SourceOccurrenceId != gain.SourceOccurrenceId || claim.AffinityBefore != gain.AffinityBefore ||
                        claim.HalfMonthOffset != gain.HalfMonthOffset) return false;
                }
            }
            return true;
        }
    }
}
