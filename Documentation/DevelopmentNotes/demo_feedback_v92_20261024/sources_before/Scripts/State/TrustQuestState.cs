using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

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
        [SerializeField] private string definitionHash;
        [SerializeField] private int definitionVersion, halfMonthOffset;
        [SerializeField] private bool read, tracked, arrivalAcknowledged;
        public string QuestId => questId;
        public string SourceOccurrenceId => sourceOccurrenceId;
        public int DefinitionVersion => definitionVersion;
        public string DefinitionHash => definitionHash;
        public int HalfMonthOffset => halfMonthOffset;
        public bool Read => read;
        public bool Tracked => tracked;
        public bool ArrivalAcknowledged => arrivalAcknowledged;
        internal TrustQuestArrivalReceipt(string quest, string source, int offset)
        { questId = quest; sourceOccurrenceId = source; definitionVersion = 1; halfMonthOffset = offset; }
        internal TrustQuestArrivalReceipt(TrustQuestDefinition definition, string source, int offset)
            : this(definition.QuestId, source, offset)
        { definitionVersion = definition.DefinitionVersion; definitionHash = definition.DefinitionHash; }
        internal void BindLegacyDefinition(TrustQuestDefinition definition)
        { definitionHash = definition.DefinitionHash; }
        internal void MarkRead() { read = true; }
        internal void SetTracked(bool value) { tracked = value; }
        internal void AcknowledgeArrival() { arrivalAcknowledged = true; }
    }

    [Serializable] public sealed class TrustQuestCompletionReceipt
    {
        [SerializeField] private string completionId, questId, npcId, sceneId, sessionId;
        [SerializeField] private string resourceId;
        [SerializeField] private string definitionHash;
        [SerializeField] private int definitionVersion;
        [SerializeField] private int quantityConsumed, inventoryBefore, inventoryAfter, inventoryRevision;
        [SerializeField] private int affinityBefore, affinityAfter, actualAffinityDelta, halfMonthOffset;
        [SerializeField] private bool feedbackAcknowledged;
        public string CompletionId => completionId;
        public string QuestId => questId;
        public string NpcId => npcId;
        public string SceneId => sceneId;
        public string SessionId => sessionId;
        public string ResourceId => resourceId;
        public string DefinitionHash => definitionHash;
        public int DefinitionVersion => definitionVersion;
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
        internal TrustQuestCompletionReceipt(TrustQuestDefinition definition, string runId, string scene, string session,
            int beforeStock, int revision, int beforeAffinity, int actualDelta, int offset)
        {
            questId = definition.QuestId; npcId = definition.NpcId;
            completionId = runId + ":" + questId + ":COMPLETED";
            sceneId = scene; sessionId = session; resourceId = definition.ResourceId;
            quantityConsumed = definition.Quantity; inventoryBefore = beforeStock;
            inventoryAfter = checked(beforeStock - definition.Quantity); inventoryRevision = revision;
            affinityBefore = beforeAffinity; actualAffinityDelta = actualDelta;
            affinityAfter = checked(beforeAffinity + actualDelta); halfMonthOffset = offset;
            definitionVersion = definition.DefinitionVersion; definitionHash = definition.DefinitionHash;
        }
        internal void BindLegacyDefinition(TrustQuestDefinition definition)
        { definitionVersion = definition.DefinitionVersion; definitionHash = definition.DefinitionHash; }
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

    [Serializable] public sealed class QuestExplorationTarget
    {
        [SerializeField] private int halfMonthOffset, slotIndex;
        [SerializeField] private string regionId;
        public int HalfMonthOffset => halfMonthOffset;
        public int SlotIndex => slotIndex;
        public string RegionId => regionId;
        internal QuestExplorationTarget(int offset, int slot, string region)
        { halfMonthOffset = offset; slotIndex = slot; regionId = region; }
        internal void SetRegion(string region) { regionId = region; }
    }

    /// <summary>Quantity inventory and quest receipts, separate from unique InventoryIds and old dialogue Stage.</summary>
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
        [SerializeField] private List<QuestExplorationTarget> plannedExplorations = new List<QuestExplorationTarget>();
        public int SchemaVersion => schemaVersion;
        public int InventoryRevision => inventoryRevision;
        public IReadOnlyList<MaterialBalance> Materials => materials?.AsReadOnly();
        public IReadOnlyList<MaterialPickupReceipt> Pickups => pickups?.AsReadOnly();
        public IReadOnlyList<TrustQuestArrivalReceipt> Arrivals => arrivals?.AsReadOnly();
        public IReadOnlyList<TrustQuestCompletionReceipt> Completions => completions?.AsReadOnly();
        public IReadOnlyList<PendingNpcMemoryCardClaim> PendingMemoryCardClaims => pendingMemoryCardClaims?.AsReadOnly();
        public IReadOnlyList<AffinityGainReceipt> AffinityGains => affinityGains?.AsReadOnly();
        public IReadOnlyList<QuestExplorationTarget> PlannedExplorations => plannedExplorations?.AsReadOnly();
        // Missing fields in old JSON still construct the old empty schema. New run factories select schema2 explicitly.
        public static TrustQuestState CreateCurrent() => new TrustQuestState { schemaVersion = 2 };
        public bool HasPayload => (schemaVersion != 1 && schemaVersion != 2) || materials == null || pickups == null || arrivals == null ||
            completions == null || pendingMemoryCardClaims == null || affinityGains == null || inventoryRevision != 0 || (materials?.Count ?? 0) != 0 || (pickups?.Count ?? 0) != 0 ||
            (arrivals?.Count ?? 0) != 0 || (completions?.Count ?? 0) != 0 || (pendingMemoryCardClaims?.Count ?? 0) != 0 || (affinityGains?.Count ?? 0) != 0 ||
            (plannedExplorations?.Count ?? 0) != 0 || (schemaVersion == 2 && plannedExplorations == null);
        public TrustQuestArrivalReceipt FindArrival(string questId) => arrivals?.Find(x => x != null && x.QuestId == questId);
        public TrustQuestCompletionReceipt FindCompletion(string questId) => completions?.Find(x => x != null && x.QuestId == questId);
        public bool IsAvailable(string questId) => FindArrival(questId) != null && FindCompletion(questId) == null;
        public bool IsTracked(string questId) => IsAvailable(questId) && FindArrival(questId).Tracked;
        public TrustQuestArrivalReceipt NextPendingArrival => arrivals?.Find(x => x != null && !x.ArrivalAcknowledged && IsAvailable(x.QuestId));
        public TrustQuestCompletionReceipt NextPendingCompletion => completions?.Find(x => x != null && !x.FeedbackAcknowledged);
        public TrustQuestArrivalReceipt GaiusArrival => FindArrival(GaiusQuestId);
        public TrustQuestCompletionReceipt GaiusCompletion => FindCompletion(GaiusQuestId);
        public bool IsGaiusAvailable => GaiusArrival != null && GaiusCompletion == null;
        public bool IsGaiusCompleted => GaiusCompletion != null;
        public bool IsGaiusTracked => IsGaiusAvailable && GaiusArrival.Tracked;
        public bool HasPendingArrivalNotice => NextPendingArrival != null;
        public int GetQuantity(string resourceId) => materials?.Find(x => x != null && x.ResourceId == resourceId)?.Quantity ?? 0;
        public int GetTrustStars(string npcId)
        {
            int stars = 0;
            for (int stage = 1; stage <= 3; stage++)
            {
                TrustQuestDefinition next = null;
                foreach (var definition in TrustQuestDefinitions.All)
                    if (definition.NpcId == npcId && definition.Stage == stage) { next = definition; break; }
                if (next == null || FindCompletion(next.QuestId) == null) break;
                stars = stage;
            }
            return stars;
        }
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
            inventoryRevision = receipt.InventoryRevision; FindArrival(receipt.QuestId).SetTracked(false);
        }
        public string GetExplorationRegion(int offset, int slot) =>
            plannedExplorations?.Find(x => x != null && x.HalfMonthOffset == offset && x.SlotIndex == slot)?.RegionId ?? "W1";
        public static bool IsRegisteredExplorationRegion(string region) => region == "N2" || region == "N3" || region == "N4" || region == "W3" || region == "W4" || region == "S3" || region == "E3" || region == "W2" || region == "E1" || region == "N1" || region == "W1" || region == "S1" || region == "S2" || region == "E2";
        internal void SetExplorationTarget(int offset, int slot, string region)
        {
            var existing = plannedExplorations.Find(x => x.HalfMonthOffset == offset && x.SlotIndex == slot);
            if (existing == null) plannedExplorations.Add(new QuestExplorationTarget(offset, slot, region));
            else existing.SetRegion(region);
        }
        internal void AddMemoryClaim(PendingNpcMemoryCardClaim claim) { pendingMemoryCardClaims.Add(claim); }
        internal void AddAffinityGain(AffinityGainReceipt gain) { affinityGains.Add(gain); }
        private void SetQuantity(string id, int count)
        {
            var existing = materials.Find(x => x.ResourceId == id);
            if (existing == null) materials.Add(new MaterialBalance(id, count)); else existing.SetQuantity(count);
        }

        public bool ValidateEnvelope(RunState run) => schemaVersion == 1 ? ValidateLegacyEnvelope(run) : ValidateCurrentEnvelope(run);

        private bool ValidateLegacyEnvelope(RunState run)
        {
            if (run == null || schemaVersion != 1 || inventoryRevision < 0 || materials == null || pickups == null ||
                arrivals == null || completions == null || pendingMemoryCardClaims == null || affinityGains == null || arrivals.Count > 1 || completions.Count > 1)
                return false;
            if ((plannedExplorations?.Count ?? 0) != 0) return false;
            foreach (var arrival in arrivals) if (arrival != null && !string.IsNullOrEmpty(arrival.DefinitionHash)) return false;
            foreach (var completion in completions)
                if (completion != null && (completion.DefinitionVersion != 0 || !string.IsNullOrEmpty(completion.DefinitionHash))) return false;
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

        internal bool TryUpgradeLegacySchema(RunState run)
        {
            if (schemaVersion == 2) return ValidateCurrentEnvelope(run);
            if (!ValidateLegacyEnvelope(run)) return false;
            var definition = TrustQuestDefinitions.Find(GaiusQuestId);
            if (definition == null) return false;
            // Only version metadata is attached. No arrival, material, completion, star or affinity is invented.
            foreach (var arrival in arrivals) arrival.BindLegacyDefinition(definition);
            foreach (var completion in completions) completion.BindLegacyDefinition(definition);
            plannedExplorations = new List<QuestExplorationTarget>();
            schemaVersion = 2;
            return ValidateCurrentEnvelope(run);
        }

        private bool ValidateCurrentEnvelope(RunState run)
        {
            if (run == null || schemaVersion != 2 || inventoryRevision < 0 || materials == null || pickups == null ||
                arrivals == null || completions == null || pendingMemoryCardClaims == null || affinityGains == null ||
                plannedExplorations == null || run.RelationStates == null) return false;
            var arrivalIds = new HashSet<string>(StringComparer.Ordinal);
            var pendingNpcs = new HashSet<string>(StringComparer.Ordinal);
            int trackedCount = 0;
            foreach (var arrival in arrivals)
            {
                var definition = arrival == null ? null : TrustQuestDefinitions.Find(arrival.QuestId);
                if (definition == null || !arrivalIds.Add(arrival.QuestId) ||
                    arrival.DefinitionVersion != definition.DefinitionVersion || !TrustQuestRegionHistory.AcceptsSavedHash(definition, arrival.DefinitionHash) ||
                    string.IsNullOrWhiteSpace(arrival.SourceOccurrenceId) || arrival.HalfMonthOffset < 0 ||
                    arrival.HalfMonthOffset > run.HalfMonthIndex ||
                    run.RelationStates.GetFamiliarityOrDefault(definition.NpcId) < definition.AffinityThreshold) return false;
                if (!string.IsNullOrEmpty(definition.PreviousQuestId))
                {
                    var previous = FindCompletion(definition.PreviousQuestId);
                    var previousDefinition = TrustQuestDefinitions.Find(definition.PreviousQuestId);
                    if (previous == null || previousDefinition == null || previousDefinition.NpcId != definition.NpcId ||
                        previousDefinition.Stage + 1 != definition.Stage || previous.HalfMonthOffset > arrival.HalfMonthOffset) return false;
                }
                else if (definition.Stage != 1) return false;
                if (FindCompletion(arrival.QuestId) == null)
                {
                    if (!pendingNpcs.Add(definition.NpcId)) return false;
                    if (arrival.Tracked && ++trackedCount > 3) return false;
                }
                else if (arrival.Tracked) return false;
            }
            var completionIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var completion in completions)
            {
                var definition = completion == null ? null : TrustQuestDefinitions.Find(completion.QuestId);
                var arrival = completion == null ? null : FindArrival(completion.QuestId);
                if (definition == null || arrival == null || !completionIds.Add(completion.QuestId) ||
                    completion.DefinitionVersion != definition.DefinitionVersion || !TrustQuestRegionHistory.AcceptsSavedHash(definition, completion.DefinitionHash) ||
                    completion.NpcId != definition.NpcId || completion.CompletionId != run.RunId + ":" + definition.QuestId + ":COMPLETED" ||
                    completion.SceneId != definition.HandoverSceneId || string.IsNullOrWhiteSpace(completion.SessionId) ||
                    completion.ResourceId != definition.ResourceId || completion.QuantityConsumed != definition.Quantity ||
                    completion.InventoryBefore < definition.Quantity || completion.InventoryAfter != completion.InventoryBefore - definition.Quantity ||
                    completion.AffinityBefore < definition.AffinityThreshold ||
                    completion.ActualAffinityDelta != Math.Min(definition.CompletionAffinityGain, Math.Max(0, 100 - completion.AffinityBefore)) ||
                    completion.AffinityAfter != completion.AffinityBefore + completion.ActualAffinityDelta ||
                    run.RelationStates.GetFamiliarityOrDefault(definition.NpcId) < completion.AffinityAfter ||
                    completion.HalfMonthOffset < arrival.HalfMonthOffset || completion.HalfMonthOffset > run.HalfMonthIndex) return false;
                if(UDT3.Runtime.PreparedQuestCollection.IsPrepared(definition.QuestId)&&!UDT3.Runtime.PreparedQuestCollection.HasRequiredReceipts(run,definition.QuestId))return false;
                var gain = FindAffinityGain(definition.NpcId, completion.CompletionId);
                if (gain == null || gain.RequestedAmount != definition.CompletionAffinityGain || gain.InteractionIndex != -1 ||
                    gain.AffinityBefore != completion.AffinityBefore || gain.AffinityAfter != completion.AffinityAfter ||
                    gain.ActualDelta != completion.ActualAffinityDelta || gain.HalfMonthOffset != completion.HalfMonthOffset) return false;
            }
            // Every quantity mutation occupies exactly one revision. Replay both incoming and outgoing events;
            // summing pickups alone would allow one physical resource to satisfy multiple quests.
            if ((long)pickups.Count + completions.Count != inventoryRevision) return false;
            var revisions = new Dictionary<int, object>();
            var occurrences = new HashSet<string>(StringComparer.Ordinal);
            foreach (var pickup in pickups)
            {
                if (pickup == null || string.IsNullOrWhiteSpace(pickup.OccurrenceId) || string.IsNullOrWhiteSpace(pickup.ResourceId) ||
                    string.IsNullOrWhiteSpace(pickup.SourceRegionId) || pickup.Quantity <= 0 || pickup.HalfMonthOffset < 0 ||
                    pickup.HalfMonthOffset > run.HalfMonthIndex || pickup.InventoryRevision < 1 || pickup.InventoryRevision > inventoryRevision ||
                    revisions.ContainsKey(pickup.InventoryRevision) || !occurrences.Add(pickup.OccurrenceId)) return false;
                revisions.Add(pickup.InventoryRevision, pickup);
            }
            foreach (var completion in completions)
            {
                if (completion.InventoryRevision < 1 || completion.InventoryRevision > inventoryRevision ||
                    revisions.ContainsKey(completion.InventoryRevision)) return false;
                revisions.Add(completion.InventoryRevision, completion);
            }
            var balances = new Dictionary<string, long>(StringComparer.Ordinal);
            for (int revision = 1; revision <= inventoryRevision; revision++)
            {
                if (!revisions.TryGetValue(revision, out var operation)) return false;
                if (operation is MaterialPickupReceipt pickup)
                {
                    balances.TryGetValue(pickup.ResourceId, out long before);
                    long after = before + pickup.Quantity;
                    if (after > int.MaxValue) return false;
                    balances[pickup.ResourceId] = after;
                }
                else
                {
                    var completion = (TrustQuestCompletionReceipt)operation;
                    if (!balances.TryGetValue(completion.ResourceId, out long before) ||
                        before != completion.InventoryBefore || before - completion.QuantityConsumed != completion.InventoryAfter ||
                        completion.InventoryAfter < 0) return false;
                    balances[completion.ResourceId] = completion.InventoryAfter;
                }
            }
            var resourceIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var material in materials)
                if (material == null || string.IsNullOrWhiteSpace(material.ResourceId) || material.Quantity < 0 ||
                    !resourceIds.Add(material.ResourceId) || !balances.TryGetValue(material.ResourceId, out long expected) ||
                    expected != material.Quantity) return false;
            if (balances.Count != materials.Count) return false;
            var targets = new HashSet<string>(StringComparer.Ordinal);
            foreach (var target in plannedExplorations)
                if (target == null || target.HalfMonthOffset < 0 || target.HalfMonthOffset > run.HalfMonthIndex ||
                    target.SlotIndex < 0 || target.SlotIndex > 3 || !IsRegisteredExplorationRegion(target.RegionId) ||
                    !targets.Add(target.HalfMonthOffset + ":" + target.SlotIndex)) return false;
            return ValidateAffinityAndClaims(run);
        }

        private bool ValidateAffinityAndClaims(RunState run)
        {
            var claimedNpcs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var claim in pendingMemoryCardClaims)
                if (claim == null || string.IsNullOrWhiteSpace(claim.NpcId) || !claimedNpcs.Add(claim.NpcId) ||
                    claim.ClaimId != run.RunId + ":NPC_AFFINITY_100:" + claim.NpcId || string.IsNullOrWhiteSpace(claim.SourceOccurrenceId) ||
                    claim.AffinityBefore < 0 || claim.AffinityBefore >= 100 || claim.AffinityAfter != 100 ||
                    claim.HalfMonthOffset < 0 || claim.HalfMonthOffset > run.HalfMonthIndex ||
                    run.RelationStates.GetFamiliarityOrDefault(claim.NpcId) < 100) return false;
            var gainKeys = new HashSet<string>(StringComparer.Ordinal);
            var scheduledKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var gain in affinityGains)
            {
                if (gain == null || string.IsNullOrWhiteSpace(gain.NpcId) || string.IsNullOrWhiteSpace(gain.SourceOccurrenceId) ||
                    gain.ReceiptId != run.RunId + ":AFFINITY:" + gain.NpcId + ":" + gain.SourceOccurrenceId || !gainKeys.Add(gain.ReceiptId) ||
                    gain.RequestedAmount < 0 || gain.AffinityBefore < 0 || gain.InteractionIndex < -1 || gain.HalfMonthOffset < 0 ||
                    gain.HalfMonthOffset > run.HalfMonthIndex || (gain.AlreadyRecordedInteraction && gain.InteractionIndex < 0) ||
                    gain.ActualDelta != (gain.AlreadyRecordedInteraction ? 0 : Math.Min(gain.RequestedAmount, Math.Max(0, 100 - gain.AffinityBefore))) ||
                    gain.AffinityAfter != gain.AffinityBefore + gain.ActualDelta ||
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
