using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Created by the actual receiver scene owner, never by remote quest-menu inspection.</summary>
    public sealed class TrustQuestHandoverContext
    {
        public string RunId { get; }
        public string NpcId { get; }
        public string SceneId { get; }
        public string SessionId { get; }
        public bool IsVillageSafe { get; }
        public bool ReceiverPresent { get; }
        public bool FieldActive { get; }
        public bool CoreActive { get; }
        public bool CombatActive { get; }
        public bool RecoveryPending { get; }
        public bool SavePending { get; }
        public TrustQuestHandoverContext(string runId, string npcId, string sceneId, string sessionId,
            bool isVillageSafe, bool receiverPresent, bool fieldActive = false, bool coreActive = false,
            bool combatActive = false, bool recoveryPending = false, bool savePending = false)
        { RunId = runId; NpcId = npcId; SceneId = sceneId; SessionId = sessionId; IsVillageSafe = isVillageSafe;
            ReceiverPresent = receiverPresent; FieldActive = fieldActive; CoreActive = coreActive;
            CombatActive = combatActive; RecoveryPending = recoveryPending; SavePending = savePending; }
    }

    /// <summary>
    /// Applies one synchronous command to the caller-owned RunState. It performs no disk I/O or UI callbacks.
    /// The life owner must persist the whole applied snapshot, block on save failure and retry that same snapshot.
    /// </summary>
    public static class TrustQuestService
    {
        public const string GaiusQuestId = TrustQuestState.GaiusQuestId;
        public const string GaiusNpcId = TrustQuestState.GaiusNpcId;
        public const string SoftDryGrassId = TrustQuestState.SoftDryGrassId;
        public const string GaiusHandoverSceneId = TrustQuestState.GaiusHandoverSceneId;

        private static bool ValidateRun(RunState run, out string reason)
        {
            reason = "";
            if (run == null || run.SaveVersion != RunState.CurrentSaveVersion || string.IsNullOrWhiteSpace(run.RunId) ||
                run.RelationStates == null || run.TrustQuests == null || run.TrustQuests.SchemaVersion != 2 || !run.ValidateTrustQuestEnvelope())
            { reason = "신뢰 의뢰 저장 상태를 확인할 수 없습니다."; return false; }
            return true;
        }

        // Eligibility is independent of current field/Core/KO context; only the eventual notice waits for a safe UI boundary.
        public static bool SynchronizeArrival(RunState run, string sourceOccurrenceId, out bool issued, out string reason)
        {
            issued = false;
            if (!SynchronizeArrivals(run, sourceOccurrenceId, out var arrivals, out reason)) return false;
            issued = arrivals.Count != 0; return true;
        }

        public static bool SynchronizeArrivals(RunState run, string sourceOccurrenceId,
            out IReadOnlyList<TrustQuestArrivalReceipt> issued, out string reason)
        {
            issued = Array.Empty<TrustQuestArrivalReceipt>();
            if (!ValidateRun(run, out reason)) return false;
            var pending = EligibleArrivals(run, sourceOccurrenceId);
            if (pending.Count > 0 && string.IsNullOrWhiteSpace(sourceOccurrenceId))
            { reason = "의뢰 도착의 실제 발생 근거가 필요합니다."; return false; }
            foreach (var arrival in pending) run.TrustQuests.AddArrival(arrival);
            issued = pending.AsReadOnly(); return true;
        }

        private static List<TrustQuestArrivalReceipt> EligibleArrivals(RunState run, string source,
            string changedNpc = null, int changedAffinity = 0, string completingQuest = null)
        {
            var result = new List<TrustQuestArrivalReceipt>();
            foreach (var definition in TrustQuestDefinitions.All)
            {
                if (run.TrustQuests.FindArrival(definition.QuestId) != null) continue;
                int affinity = definition.NpcId == changedNpc ? changedAffinity : run.RelationStates.GetFamiliarityOrDefault(definition.NpcId);
                if (affinity < definition.AffinityThreshold || (!string.IsNullOrEmpty(definition.PreviousQuestId) &&
                    definition.PreviousQuestId != completingQuest && run.TrustQuests.FindCompletion(definition.PreviousQuestId) == null)) continue;
                result.Add(new TrustQuestArrivalReceipt(definition, source, run.HalfMonthIndex));
            }
            return result;
        }

        public static bool TryMarkGaiusRead(RunState run, out string reason)
            => TryMarkRead(run, GaiusQuestId, out reason);
        public static bool TryMarkRead(RunState run, string questId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            var arrival = run.TrustQuests.FindArrival(questId);
            if (arrival == null) { reason = "아직 도착한 의뢰가 없습니다."; return false; }
            arrival.MarkRead(); return true;
        }
        public static bool TrySetGaiusTracked(RunState run, bool tracked, out string reason)
            => TrySetTracked(run, GaiusQuestId, tracked, out reason);
        public static bool TrySetTracked(RunState run, string questId, bool tracked, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            if (!run.TrustQuests.IsAvailable(questId)) { reason = "현재 추적할 수 있는 의뢰가 없습니다."; return false; }
            var arrival = run.TrustQuests.FindArrival(questId);
            if (tracked && !arrival.Tracked)
            {
                int count = 0;
                foreach (var item in run.TrustQuests.Arrivals) if (run.TrustQuests.IsTracked(item.QuestId)) count++;
                if (count >= 3) { reason = "추적 의뢰는 최대 3개까지 선택할 수 있습니다."; return false; }
            }
            arrival.SetTracked(tracked); return true;
        }
        public static bool TryAcknowledgeArrival(RunState run, out string reason)
            => TryAcknowledgeArrival(run, GaiusQuestId, out reason);
        public static bool TryAcknowledgeArrival(RunState run, string questId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            var arrival = run.TrustQuests.FindArrival(questId);
            if (arrival == null) { reason = "도착 안내가 없습니다."; return false; }
            arrival.AcknowledgeArrival(); return true;
        }
        public static bool TryAcknowledgeCompletion(RunState run, out string reason)
            => TryAcknowledgeCompletion(run, GaiusQuestId, out reason);
        public static bool TryAcknowledgeCompletion(RunState run, string questId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            var completion = run.TrustQuests.FindCompletion(questId);
            if (completion == null) { reason = "완료 안내가 없습니다."; return false; }
            completion.AcknowledgeFeedback(); return true;
        }

        public static bool TrySetExplorationTarget(RunState run, int slot, string regionId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            var life = run.LifeProgress;
            if (slot < 0 || slot > 3 || !TrustQuestState.IsRegisteredExplorationRegion(regionId) || life == null ||
                life.HalfMonthOffset != run.HalfMonthIndex || life.IsConfirmed || life.HasSettlement || run.LifeCoreVisitActive)
            { reason = "현재 편집 중인 반달의 탐방 지역만 선택할 수 있습니다."; return false; }
            run.TrustQuests.SetExplorationTarget(run.HalfMonthIndex, slot, regionId); return true;
        }

        public static bool TryAcknowledgeAffinity(RunState run, string receiptId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            foreach (var gain in run.TrustQuests.AffinityGains)
                if (gain.ReceiptId == receiptId) { gain.AcknowledgeFeedback(); return true; }
            reason = "친밀 변화 영수증을 찾을 수 없습니다."; return false;
        }

        public static bool CanRecordScheduledAffinity(RunState run, string npcId, int amount, int interactionIndex,
            string sourceOccurrenceId, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            if (string.IsNullOrWhiteSpace(npcId) || amount < 0 || interactionIndex < 0 || string.IsNullOrWhiteSpace(sourceOccurrenceId))
            { reason = "친밀 변화의 실제 활동 근거가 필요합니다."; return false; }
            var existing = run.TrustQuests.FindAffinityGain(npcId, sourceOccurrenceId);
            if (existing != null && (existing.RequestedAmount != amount || existing.InteractionIndex != interactionIndex))
            { reason = "같은 친밀 변화 영수증의 내용이 다릅니다."; return false; }
            if ((run.RelationStates.Find(npcId)?.Familiarity ?? 0) < 0)
            { reason = "현재 친밀 수치를 확인할 수 없습니다."; return false; }
            return true;
        }

        public static bool TryRecordScheduledAffinity(RunState run, string npcId, int amount, int interactionIndex,
            string sourceOccurrenceId, out AffinityGainReceipt receipt, out string reason)
        {
            receipt = null;
            if (!CanRecordScheduledAffinity(run, npcId, amount, interactionIndex, sourceOccurrenceId, out reason)) return false;
            return ApplyAffinity(run, npcId, amount, interactionIndex, sourceOccurrenceId, out receipt, out reason);
        }

        public static bool TryRecordUnscheduledAffinity(RunState run, string npcId, int amount, string sourceOccurrenceId,
            out AffinityGainReceipt receipt, out string reason)
        {
            receipt = null;
            if (!ValidateRun(run, out reason)) return false;
            if (string.IsNullOrWhiteSpace(npcId) || amount < 0 || string.IsNullOrWhiteSpace(sourceOccurrenceId) ||
                (run.RelationStates.Find(npcId)?.Familiarity ?? 0) < 0)
            { reason = "친밀 변화의 실제 장면 근거가 필요합니다."; return false; }
            return ApplyAffinity(run, npcId, amount, -1, sourceOccurrenceId, out receipt, out reason);
        }

        private static bool ApplyAffinity(RunState run, string npcId, int amount, int index, string source,
            out AffinityGainReceipt receipt, out string reason)
        {
            reason = "";
            receipt = run.TrustQuests.FindAffinityGain(npcId, source);
            if (receipt != null)
            {
                if (receipt.RequestedAmount == amount && receipt.InteractionIndex == index) return true;
                receipt = null; reason = "같은 친밀 변화 영수증의 내용이 다릅니다."; return false;
            }
            if (index >= 0)
            {
                receipt = run.TrustQuests.FindScheduledAffinityGain(npcId, index);
                if (receipt != null) return true;
            }
            var relation = run.RelationStates.Find(npcId);
            int before = relation?.Familiarity ?? 0;
            bool already = index >= 0 && relation != null && relation.LastMeaningfulInteractionIndex >= index;
            int delta = already ? 0 : Math.Min(amount, Math.Max(0, 100 - before));
            receipt = new AffinityGainReceipt(run.RunId, npcId, source, amount, before, delta, index, run.HalfMonthIndex, already);
            PendingNpcMemoryCardClaim claim = null;
            if (before < 100 && before + delta == 100 && run.TrustQuests.FindMemoryClaim(npcId) == null)
                claim = new PendingNpcMemoryCardClaim(run.RunId, npcId, source, before, 100, run.HalfMonthIndex);
            var arrivals = EligibleArrivals(run, source, npcId, before + delta);
            relation = relation ?? run.RelationStates.GetOrCreate(npcId);
            if (!already)
            {
                if (index >= 0) relation.TryAddFamiliarity(delta, index);
                else relation.TryAddCappedUnscheduledFamiliarity(amount, out _, out _);
            }
            run.TrustQuests.AddAffinityGain(receipt);
            if (claim != null) run.TrustQuests.AddMemoryClaim(claim);
            foreach (var arrival in arrivals) run.TrustQuests.AddArrival(arrival);
            return true;
        }

        public static bool TryAcquireMaterial(RunState run, string resourceId, int quantity, string pickupOccurrenceId,
            string sourceRegionId, out MaterialPickupReceipt receipt, out string reason)
        {
            receipt = null;
            if (!ValidateRun(run, out reason)) return false;
            if (string.IsNullOrWhiteSpace(resourceId) || quantity <= 0 || string.IsNullOrWhiteSpace(pickupOccurrenceId) ||
                string.IsNullOrWhiteSpace(sourceRegionId)) { reason = "실제 발견의 품목·수량·발생 근거가 필요합니다."; return false; }
            receipt = run.TrustQuests.FindPickup(pickupOccurrenceId);
            if (receipt != null)
            {
                if (receipt.ResourceId == resourceId && receipt.Quantity == quantity && receipt.SourceRegionId == sourceRegionId)
                    return true;
                receipt = null; reason = "같은 발견 영수증의 내용이 달라 재지급할 수 없습니다."; return false;
            }
            if (run.TrustQuests.InventoryRevision == int.MaxValue || run.TrustQuests.GetQuantity(resourceId) > int.MaxValue - quantity)
            { reason = "재료 수량 범위를 초과합니다."; return false; }
            receipt = new MaterialPickupReceipt(pickupOccurrenceId, resourceId, sourceRegionId, quantity,
                run.TrustQuests.InventoryRevision + 1, run.HalfMonthIndex);
            run.TrustQuests.ApplyPickup(receipt); return true;
        }

        public static bool CanHandOverGaius(RunState run, TrustQuestHandoverContext context, out string reason)
            => CanHandOver(run, GaiusQuestId, context, out reason);

        public static bool CanHandOver(RunState run, string questId, TrustQuestHandoverContext context, out string reason)
        {
            if (!ValidateRun(run, out reason)) return false;
            var definition = TrustQuestDefinitions.Find(questId);
            if (definition == null || !run.TrustQuests.IsAvailable(questId))
            { reason = run.TrustQuests.FindCompletion(questId) != null ? "이미 인계한 의뢰입니다." : "아직 의뢰가 도착하지 않았습니다."; return false; }
            if (context == null || context.RunId != run.RunId || context.NpcId != definition.NpcId ||
                context.SceneId != definition.HandoverSceneId || string.IsNullOrWhiteSpace(context.SessionId) ||
                !context.IsVillageSafe || !context.ReceiverPresent || context.FieldActive || context.CoreActive ||
                context.CombatActive || context.RecoveryPending || context.SavePending || run.LifeCoreVisitActive ||
                (run.CombatProgress != null && run.CombatProgress.Phase != CombatFlowPhase.Completed) ||
                (run.ExplorationProgress != null && run.ExplorationProgress.HasPayload &&
                    (!run.ExplorationProgress.IsSettled || run.ExplorationProgress.IsRecoveryPending)))
            { reason = "해당 NPC가 마을에서 물품을 받을 수 있을 때 인계할 수 있습니다."; return false; }
            if (PreparedQuestCollection.IsPrepared(questId) && !PreparedQuestCollection.HasRequiredReceipts(run,questId))
            { reason="지정된 인수처에서 물품을 확인하고 받아야 합니다.";return false; }
            if (run.TrustQuests.GetQuantity(definition.ResourceId) < definition.Quantity)
            { reason = definition.ResourceName + " " + definition.Quantity + definition.Unit + "이 필요합니다."; return false; }
            if (run.TrustQuests.InventoryRevision == int.MaxValue) { reason = "재료 거래 이력 범위를 초과합니다."; return false; }
            var relation = run.RelationStates.Find(definition.NpcId);
            if (relation == null || relation.Familiarity < definition.AffinityThreshold)
            { reason = "현재 관계를 확인할 수 없습니다."; return false; }
            return true;
        }

        public static bool TryCompleteGaius(RunState run, TrustQuestHandoverContext context, int expectedInventoryRevision,
            out TrustQuestCompletionReceipt receipt, out string reason)
            => TryComplete(run, GaiusQuestId, context, expectedInventoryRevision, out receipt, out reason);

        public static bool TryComplete(RunState run, string questId, TrustQuestHandoverContext context, int expectedInventoryRevision,
            out TrustQuestCompletionReceipt receipt, out string reason)
        {
            receipt = null;
            if (!ValidateRun(run, out reason)) return false;
            // Durable business identity wins over click UUID/context and protects stale buttons and save retries.
            var existing = run.TrustQuests.FindCompletion(questId);
            if (existing != null) { receipt = existing; return true; }
            if (!CanHandOver(run, questId, context, out reason)) return false;
            if (expectedInventoryRevision != run.TrustQuests.InventoryRevision)
            { reason = "재료 수량이 바뀌었습니다. 현재 수량을 확인한 뒤 다시 인계해 주세요."; return false; }
            var definition = TrustQuestDefinitions.Find(questId);
            var relation = run.RelationStates.Find(definition.NpcId);
            int before = relation.Familiarity;
            int delta = Math.Min(definition.CompletionAffinityGain, Math.Max(0, 100 - before));
            receipt = new TrustQuestCompletionReceipt(definition, run.RunId, context.SceneId, context.SessionId,
                run.TrustQuests.GetQuantity(definition.ResourceId), run.TrustQuests.InventoryRevision + 1,
                before, delta, run.HalfMonthIndex);
            PendingNpcMemoryCardClaim claim = null;
            if (before < 100 && before + delta == 100 && run.TrustQuests.FindMemoryClaim(definition.NpcId) == null)
                claim = new PendingNpcMemoryCardClaim(run.RunId, definition.NpcId, receipt.CompletionId, before, 100, run.HalfMonthIndex);
            var affinityGain = new AffinityGainReceipt(run.RunId, definition.NpcId, receipt.CompletionId,
                definition.CompletionAffinityGain, before, delta, -1, run.HalfMonthIndex, false);
            var arrivals = EligibleArrivals(run, receipt.CompletionId, definition.NpcId, before + delta, definition.QuestId);
            // All fallible checks and allocations precede this section. No UI/event/async calls can interleave it.
            if (!relation.TryAddCappedUnscheduledFamiliarity(definition.CompletionAffinityGain, out int actualBefore, out int actualDelta) ||
                actualBefore != before || actualDelta != delta)
            { receipt = null; reason = "관계 변경을 적용할 수 없습니다."; return false; }
            run.TrustQuests.ApplyCompletion(receipt);
            run.TrustQuests.AddAffinityGain(affinityGain);
            if (claim != null) run.TrustQuests.AddMemoryClaim(claim);
            foreach (var arrival in arrivals) run.TrustQuests.AddArrival(arrival);
            return true;
        }

        // Call alongside the actual affinity transaction. Content not registered => durable pending claim only.
        public static bool TryRecordAffinity100(RunState run, string npcId, int before, int after, string sourceOccurrenceId,
            out bool recorded, out string reason)
        {
            recorded = false;
            if (!ValidateRun(run, out reason)) return false;
            if (before >= 100 || after != 100) return true;
            if (before < 0 || string.IsNullOrWhiteSpace(npcId) || string.IsNullOrWhiteSpace(sourceOccurrenceId) ||
                run.RelationStates.GetFamiliarityOrDefault(npcId) < after)
            { reason = "친밀 100에 도달한 실제 변화 근거가 필요합니다."; return false; }
            if (run.TrustQuests.FindMemoryClaim(npcId) != null) return true;
            run.TrustQuests.AddMemoryClaim(new PendingNpcMemoryCardClaim(run.RunId, npcId, sourceOccurrenceId, before, after, run.HalfMonthIndex));
            recorded = true; return true;
        }
    }
}
