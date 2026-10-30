using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class NpcMemoryStateWriter
    {
        public static bool TryEnsureTag(
            RunState runState,
            StableId operationId,
            StableId npcId,
            StableId tagId,
            Object logContext,
            out bool memoryStateChanged,
            out bool relationStateChanged)
        {
            memoryStateChanged =
                false;

            relationStateChanged =
                false;

            if (runState == null ||
                runState.MemoryState == null ||
                runState.RelationStates == null ||
                string.IsNullOrWhiteSpace(
                    npcId.Value) ||
                string.IsNullOrWhiteSpace(
                    tagId.Value))
            {
                Debug.LogError(
                    $"[UDT3] NPC Memory write에 필요한 상태/ID가 없습니다. | Operation: {operationId} | NPC: {npcId} | Tag: {tagId}",
                    logContext);

                return false;
            }

            memoryStateChanged =
                runState.MemoryState.SetNpcMemoryTag(
                    npcId,
                    tagId,
                    true,
                    out string memoryResult);

            bool memoryReady =
                memoryStateChanged ||
                memoryResult ==
                    MemoryState.SetResultAlreadySet;

            if (!memoryReady)
            {
                Debug.LogError(
                    $"[UDT3] MemoryState NPC Memory write 실패 | Operation: {operationId} | NPC: {npcId} | Tag: {tagId} | Result: {memoryResult}",
                    logContext);

                return false;
            }

            relationStateChanged =
                runState.RelationStates.SetNpcMemoryTag(
                    npcId,
                    tagId,
                    true,
                    out string relationResult);

            bool relationReady =
                relationStateChanged ||
                relationResult ==
                    MemoryState.SetResultAlreadySet;

            if (!relationReady)
            {
                if (memoryStateChanged)
                {
                    runState.MemoryState.SetNpcMemoryTag(
                        npcId,
                        tagId,
                        false,
                        out _);
                }

                Debug.LogError(
                    $"[UDT3] RelationState NPC Memory write 실패 — MemoryState rollback | Operation: {operationId} | NPC: {npcId} | Tag: {tagId} | Result: {relationResult}",
                    logContext);

                return false;
            }

            bool synced =
                runState.MemoryState.ContainsNpcMemoryTag(
                    npcId.Value,
                    tagId.Value) &&
                runState.RelationStates.ContainsNpcMemoryTag(
                    npcId.Value,
                    tagId.Value);

            if (!synced)
            {
                Debug.LogError(
                    $"[UDT3] NPC Memory mirror 불일치 | Operation: {operationId} | NPC: {npcId} | Tag: {tagId}",
                    logContext);

                return false;
            }

            Debug.Log(
                $"[UDT3] NPC Memory Tag Ready | Operation: {operationId} | NPC: {npcId} | Tag: {tagId} | MemoryStateChanged: {memoryStateChanged} | RelationStateChanged: {relationStateChanged} | MemoryStateTags: {runState.MemoryState.GetNpcMemoryTagCount(npcId.Value)} | RelationTags: {runState.RelationStates.GetNpcMemoryTagCount(npcId.Value)}",
                logContext);

            return true;
        }

        public static void RollbackAddedTag(
            RunState runState,
            StableId operationId,
            StableId npcId,
            StableId tagId,
            bool memoryStateChanged,
            bool relationStateChanged,
            Object logContext)
        {
            if (runState == null)
            {
                return;
            }

            if (memoryStateChanged &&
                runState.MemoryState != null)
            {
                runState.MemoryState.SetNpcMemoryTag(
                    npcId,
                    tagId,
                    false,
                    out _);
            }

            if (relationStateChanged &&
                runState.RelationStates != null)
            {
                runState.RelationStates.SetNpcMemoryTag(
                    npcId,
                    tagId,
                    false,
                    out _);
            }

            Debug.Log(
                $"[UDT3] NPC Memory Transaction Rollback | Operation: {operationId} | NPC: {npcId} | Tag: {tagId} | MemoryStateRollback: {memoryStateChanged} | RelationStateRollback: {relationStateChanged}",
                logContext);
        }
    }
}
