using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class CoreCompletionCommitter
    {
        public static bool TryCommit(
            CoreEventDefinition eventDefinition,
            RunState runState,
            StableId resultStateId,
            StableId statVariantId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            StableId npcMemoryOperationId,
            StableId npcMemoryNpcId,
            StableId npcMemoryTagId,
            Object logContext,
            out EventMemoryRecord committedRecord)
        {
            committedRecord = null;

            if (eventDefinition == null ||
                runState == null ||
                runState.MemoryState == null ||
                runState.EventStates == null)
            {
                Debug.LogError(
                    "[UDT3] Core Completion Commit에 필요한 Runtime 상태가 없습니다.",
                    logContext);

                return false;
            }

            string eventId =
                eventDefinition.EventId.Value;

            EventMemoryRecord existingMemory =
                runState.MemoryState.FindEventMemoryRecord(
                    eventId);

            bool alreadyCompleted =
                runState.EventStates.IsCompleted(
                    eventId);

            // A completed Core must never have only one half of the pair.
            if ((existingMemory != null) !=
                alreadyCompleted)
            {
                Debug.LogError(
                    $"[UDT3] Core Completion 상태 불일치 | Event: {eventDefinition.EventId} | EventMemory: {existingMemory != null} | EventCompleted: {alreadyCompleted}",
                    logContext);

                return false;
            }

            // Quote first, before either half of completion is changed. Disabled and historical
            // runs receive a no-op quote; an eligible frozen entry must resolve exactly.
            if (!CoreXpRewardService.TryPrepareCompletion(runState, eventDefinition,
                out CoreXpPreparedReward preparedReward, out string rewardReason))
            {
                Debug.LogError("[UDT3] Core XP completion preflight rejected | " + rewardReason, logContext);
                return false;
            }

            if (existingMemory != null &&
                alreadyCompleted)
            {
                if (!string.IsNullOrWhiteSpace(
                        npcMemoryTagId.Value))
                {
                    bool npcMemoryReady =
                        runState.MemoryState.ContainsNpcMemoryTag(
                            npcMemoryNpcId.Value,
                            npcMemoryTagId.Value) &&
                        runState.RelationStates != null &&
                        runState.RelationStates.ContainsNpcMemoryTag(
                            npcMemoryNpcId.Value,
                            npcMemoryTagId.Value);

                    if (!npcMemoryReady)
                    {
                        Debug.LogError(
                            $"[UDT3] Completed Core의 NPC Branch Memory가 누락되었습니다. | Event: {eventDefinition.EventId} | NPC: {npcMemoryNpcId} | Tag: {npcMemoryTagId}",
                            logContext);

                        return false;
                    }
                }

                committedRecord =
                    existingMemory;

                Debug.Log(
                    $"[UDT3] Core Completion Idempotent Skip | Event: {eventDefinition.EventId} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                    logContext);

                return false;
            }

            bool memoryCommitted =
                EventMemoryCommitter.TryCommit(
                    eventDefinition,
                    runState,
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    logContext,
                    out EventMemoryRecord newRecord);

            if (!memoryCommitted ||
                newRecord == null)
            {
                return false;
            }

            bool npcMemoryStateChanged =
                false;

            bool npcRelationStateChanged =
                false;

            if (!string.IsNullOrWhiteSpace(
                    npcMemoryTagId.Value))
            {
                bool npcMemoryCommitted =
                    NpcMemoryStateWriter.TryEnsureTag(
                        runState,
                        npcMemoryOperationId,
                        npcMemoryNpcId,
                        npcMemoryTagId,
                        logContext,
                        out npcMemoryStateChanged,
                        out npcRelationStateChanged);

                if (!npcMemoryCommitted)
                {
                    bool rolledBackMemory =
                        runState.MemoryState.TryRemoveEventMemoryRecord(
                            eventId);

                    Debug.LogError(
                        $"[UDT3] Core Completion NPC Memory 기록 실패 — EventMemory Rollback | Event: {eventDefinition.EventId} | MemoryRollback: {rolledBackMemory}",
                        logContext);

                    return false;
                }
            }

            // Preserve the existing PlayerState and its stat objects. The prepared service has
            // checked the whole vector and appends one receipt only after all inputs agree.
            if (!CoreXpRewardService.TryApplyPrepared(runState, preparedReward, newRecord,
                out _, out rewardReason))
            {
                runState.MemoryState.TryRemoveEventMemoryRecord(eventId);
                if (!string.IsNullOrWhiteSpace(npcMemoryTagId.Value))
                    NpcMemoryStateWriter.RollbackAddedTag(runState, npcMemoryOperationId,
                        npcMemoryNpcId, npcMemoryTagId, npcMemoryStateChanged, npcRelationStateChanged, logContext);
                Debug.LogError("[UDT3] Core Completion XP rejected — memory rollback | " + rewardReason, logContext);
                return false;
            }

            bool completionAdded =
                runState.EventStates.TryMarkCompleted(
                    eventDefinition.EventId,
                    out string completionResult);

            if (!completionAdded)
            {
                bool rewardRolledBack = CoreXpRewardService.TryRollbackPrepared(
                    runState, preparedReward, out rewardReason);
                bool rolledBack =
                    runState.MemoryState.TryRemoveEventMemoryRecord(
                        eventId);

                if (!string.IsNullOrWhiteSpace(
                        npcMemoryTagId.Value))
                {
                    NpcMemoryStateWriter.RollbackAddedTag(
                        runState,
                        npcMemoryOperationId,
                        npcMemoryNpcId,
                        npcMemoryTagId,
                        npcMemoryStateChanged,
                        npcRelationStateChanged,
                        logContext);
                }

                Debug.LogError(
                    $"[UDT3] Core Completion EventState 기록 실패 — Transaction Rollback | Event: {eventDefinition.EventId} | EventStateResult: {completionResult} | MemoryRollback: {rolledBack} | XpRollback: {rewardRolledBack} | XpReason: {rewardReason}",
                    logContext);

                return false;
            }

            committedRecord =
                newRecord;

            Debug.Log(
                $"[UDT3] Core Completion Transaction Added | Event: {eventDefinition.EventId} | Result: {newRecord.ResultStateId} | NPCMemory: {(string.IsNullOrWhiteSpace(npcMemoryTagId.Value) ? "NONE" : npcMemoryTagId.Value)} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                logContext);

            return true;
        }
    }
}
