using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class EventMemoryCommitter
    {
        public static bool TryCommit(
            CoreEventDefinition eventDefinition,
            RunState runState,
            StableId resultStateId,
            StableId statVariantId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            Object logContext,
            out EventMemoryRecord committedRecord)
        {
            committedRecord = null;

            if (eventDefinition == null ||
                runState == null ||
                runState.MemoryState == null ||
                runState.ActiveCoreEventState == null)
            {
                Debug.LogError(
                    "[UDT3] EventMemory Commit에 필요한 Runtime 상태가 없습니다.",
                    logContext);

                return false;
            }

            string eventId =
                eventDefinition.EventId.Value;

            if (string.IsNullOrWhiteSpace(eventId) ||
                runState.CurrentEventId.Value != eventId ||
                runState.ActiveCoreEventState.EventId.Value != eventId)
            {
                Debug.LogError(
                    $"[UDT3] EventMemory Commit Event 불일치 | Definition: {eventDefinition.EventId} | RunState: {runState.CurrentEventId} | Active: {runState.ActiveCoreEventState.EventId}",
                    logContext);

                return false;
            }

            if (eventDefinition.CoreOrder <= 0)
            {
                Debug.LogError(
                    $"[UDT3] EventMemory Commit coreOrder가 올바르지 않습니다. | Event: {eventDefinition.EventId} | CoreOrder: {eventDefinition.CoreOrder}",
                    logContext);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                resultStateId.Value))
            {
                Debug.LogError(
                    $"[UDT3] EventMemory Commit resultStateId가 비어 있습니다. | Event: {eventDefinition.EventId}",
                    logContext);

                return false;
            }

            ActiveCoreEventState progress =
                runState.ActiveCoreEventState;

            if (progress.StatDepthReached.Value != "NONE" &&
                string.IsNullOrWhiteSpace(
                    statVariantId.Value))
            {
                Debug.LogError(
                    $"[UDT3] Stat Depth가 있는데 statVariantId가 비어 있습니다. | Event: {eventDefinition.EventId} | Depth: {progress.StatDepthReached}",
                    logContext);

                return false;
            }

            EventMemoryRecord existing =
                runState.MemoryState.FindEventMemoryRecord(
                    eventId);

            if (existing != null)
            {
                committedRecord =
                    existing;

                Debug.Log(
                    $"[UDT3] EventMemory Commit Idempotent Skip | Event: {eventDefinition.EventId} | ExistingRecords: {runState.MemoryState.EventMemoryRecords.Count}",
                    logContext);

                return false;
            }

            List<StableId> notable =
                CopyIds(
                    notableMemoryTags);

            for (int i = 0;
                 i < notable.Count;
                 i++)
            {
                string tagId =
                    notable[i].Value;

                if (!runState.MemoryState.ContainsGlobalTag(
                    tagId))
                {
                    Debug.LogError(
                        $"[UDT3] EventMemory notableMemoryTag가 실제 MemoryState에 없습니다. | Event: {eventDefinition.EventId} | Tag: {tagId}",
                        logContext);

                    return false;
                }
            }

            List<StableId> reveals =
                CopyIds(
                    storyRevealIds);

            EventMemoryRecord record =
                new EventMemoryRecord(
                    eventDefinition.EventId,
                    eventDefinition.CoreOrder,
                    progress.ChosenResponsibilityId,
                    progress.PrimaryJobId,
                    progress.ChosenStyleChoiceId,
                    progress.StyleAxis,
                    progress.StyleSide,
                    progress.StatDepthReached,
                    progress.StatIdUsed,
                    statVariantId,
                    resultStateId,
                    notable,
                    reveals,
                    runState.HalfMonthIndex);

            bool added =
                runState.MemoryState.TryAddEventMemoryRecord(
                    record,
                    out string resultCode);

            if (!added)
            {
                Debug.LogError(
                    $"[UDT3] EventMemory Commit 실패 | Event: {eventDefinition.EventId} | Result: {resultCode}",
                    logContext);

                return false;
            }

            committedRecord =
                record;

            Debug.Log(
                $"[UDT3] EventMemory Commit Added | Event: {record.EventId} | CoreOrder: {record.CoreOrder} | Resp: {record.ChosenResponsibilityId} | Job: {record.PrimaryJobId} | StyleChoice: {record.ChosenStyleChoiceId} | Axis: {record.StyleAxis} | Side: {record.StyleSide} | Depth: {record.StatDepthReached} | Stat: {record.StatIdUsed} | StatVariant: {record.StatVariantId} | Result: {record.ResultStateId} | MemoryTags: {record.NotableMemoryTags.Count} | Reveals: {record.StoryRevealIds.Count} | HalfMonth: {record.CompletedAtHalfMonthIndex} | Records: {runState.MemoryState.EventMemoryRecords.Count}",
                logContext);

            return true;
        }

        private static List<StableId> CopyIds(
            IEnumerable<StableId> source)
        {
            List<StableId> result =
                new List<StableId>();

            if (source == null)
            {
                return result;
            }

            foreach (StableId id in source)
            {
                result.Add(
                    new StableId(
                        id.Value ?? ""));
            }

            return result;
        }
    }
}
