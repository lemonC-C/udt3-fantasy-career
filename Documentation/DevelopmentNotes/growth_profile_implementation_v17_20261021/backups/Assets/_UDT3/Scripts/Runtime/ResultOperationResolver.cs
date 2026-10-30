using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class ResultOperationResolver
    {
        public static void ApplyNodeOperations(
            CoreNode node,
            CoreEventDefinition coreEvent,
            RunState runState,
            Object logContext)
        {
            if (node == null ||
                coreEvent == null ||
                runState == null ||
                node.ResultOperationIds == null)
            {
                return;
            }

            for (int i = 0;
                 i < node.ResultOperationIds.Count;
                 i++)
            {
                string operationId =
                    node.ResultOperationIds[i].Value;

                if (string.IsNullOrWhiteSpace(operationId))
                {
                    continue;
                }

                ResultOperationData operation =
                    coreEvent.FindResultOperation(
                        operationId);

                if (operation == null)
                {
                    Debug.LogError(
                        $"[UDT3] ResultOperation 데이터를 찾지 못했습니다. | Operation: {operationId} | Node: {node.NodeId}",
                        logContext);

                    continue;
                }

                ApplyOperation(
                    operation,
                    runState,
                    logContext);
            }
        }

        public static bool ApplySingleOperation(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            if (operation == null ||
                runState == null)
            {
                return false;
            }

            return ApplyOperation(
                operation,
                runState,
                logContext);
        }

        private static bool ApplyOperation(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            string type =
                operation.Type.Value;

            if (type ==
                ResultOperationTypeIds.AddJobSelection)
            {
                return ApplyJobSelection(
                    operation,
                    runState,
                    logContext);
            }

            if (type ==
                ResultOperationTypeIds.AddStyleObservation)
            {
                return ApplyStyleObservation(
                    operation,
                    runState,
                    logContext);
            }

            if (type ==
                ResultOperationTypeIds.SetMemoryTag)
            {
                return ApplyMemoryTag(
                    operation,
                    runState,
                    logContext);
            }

            if (type ==
                ResultOperationTypeIds.SetNpcMemoryTag)
            {
                return ApplyNpcMemoryTag(
                    operation,
                    runState,
                    logContext);
            }

            Debug.LogWarning(
                $"[UDT3] 아직 구현되지 않은 ResultOperation Type입니다. | Operation: {operation.OperationId} | Type: {operation.Type}",
                logContext);

            return false;
        }

        private static bool ApplyJobSelection(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            JobEvidenceState state =
                runState.JobEvidenceState;

            if (state == null)
            {
                Debug.LogError(
                    "[UDT3] RunState에 JobEvidenceState가 없습니다.",
                    logContext);

                return false;
            }

            bool added =
                state.TryAddPrimarySelection(
                    operation.OperationId,
                    operation.SourceEventId,
                    operation.SourceChoiceId,
                    operation.Key,
                    out string resultCode);

            if (added)
            {
                if (runState.ActiveCoreEventState != null &&
                    runState.ActiveCoreEventState.EventId.Value ==
                    operation.SourceEventId.Value)
                {
                    runState.ActiveCoreEventState.RecordPrimaryJob(
                        operation.Key);
                }

                int selectedForJob =
                    state.GetSelectedCount(
                        operation.Key.Value);

                Debug.Log(
                    $"[UDT3] JobEvidence Added | Operation: {operation.OperationId} | Event: {operation.SourceEventId} | Choice: {operation.SourceChoiceId} | Job: {operation.Key} | SelectedForJob: {selectedForJob} | TotalPrimarySelections: {state.PrimarySelections.Count}",
                    logContext);

                return true;
            }

            if (resultCode ==
                JobEvidenceState.AddResultDuplicateOperation)
            {
                Debug.Log(
                    $"[UDT3] JobEvidence Duplicate Skipped | Operation: {operation.OperationId} | TotalPrimarySelections: {state.PrimarySelections.Count}",
                    logContext);

                return false;
            }

            if (resultCode ==
                JobEvidenceState.AddResultEventAlreadyHasPrimaryJob)
            {
                Debug.LogError(
                    $"[UDT3] 한 Core에서 Primary Job을 두 번 기록하려고 했습니다. | Event: {operation.SourceEventId} | Operation: {operation.OperationId}",
                    logContext);

                return false;
            }

            Debug.LogError(
                $"[UDT3] JobEvidence 기록에 실패했습니다. | Operation: {operation.OperationId} | Result: {resultCode}",
                logContext);

            return false;
        }

        private static bool ApplyMemoryTag(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            MemoryState state =
                runState.MemoryState;

            if (state == null)
            {
                Debug.LogError(
                    "[UDT3] RunState에 MemoryState가 없습니다.",
                    logContext);

                return false;
            }

            bool enabled = true;

            if (!string.IsNullOrWhiteSpace(
                operation.Value))
            {
                if (!bool.TryParse(
                    operation.Value,
                    out enabled))
                {
                    Debug.LogError(
                        $"[UDT3] SET_MEMORY_TAG value를 bool로 해석할 수 없습니다. | Operation: {operation.OperationId} | Value: {operation.Value}",
                        logContext);

                    return false;
                }
            }

            bool changed =
                state.SetGlobalTag(
                    operation.Key,
                    enabled,
                    out string resultCode);

            if (changed)
            {
                Debug.Log(
                    $"[UDT3] MemoryTag Set | Operation: {operation.OperationId} | Tag: {operation.Key} | Value: {enabled} | GlobalTags: {state.GlobalTags.Count}",
                    logContext);

                return true;
            }

            if (resultCode ==
                MemoryState.SetResultAlreadySet ||
                resultCode ==
                MemoryState.SetResultAlreadyAbsent)
            {
                Debug.Log(
                    $"[UDT3] MemoryTag Idempotent Skip | Operation: {operation.OperationId} | Tag: {operation.Key} | Value: {enabled} | Result: {resultCode} | GlobalTags: {state.GlobalTags.Count}",
                    logContext);

                return false;
            }

            Debug.LogWarning(
                $"[UDT3] MemoryTag 상태가 변경되지 않았습니다. | Operation: {operation.OperationId} | Tag: {operation.Key} | Result: {resultCode}",
                logContext);

            return false;
        }

        private static bool ApplyNpcMemoryTag(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            StableId npcId =
                operation.Key;

            StableId tagId =
                new StableId(
                    operation.Value);

            bool ready =
                NpcMemoryStateWriter.TryEnsureTag(
                    runState,
                    operation.OperationId,
                    npcId,
                    tagId,
                    logContext,
                    out _,
                    out _);

            return ready;
        }

        private static bool ApplyStyleObservation(
            ResultOperationData operation,
            RunState runState,
            Object logContext)
        {
            StyleState state =
                runState.StyleState;

            if (state == null)
            {
                Debug.LogError(
                    "[UDT3] RunState에 StyleState가 없습니다.",
                    logContext);

                return false;
            }

            StableId styleSide =
                new StableId(
                    operation.Value);

            bool added =
                state.TryAddObservation(
                    operation.OperationId,
                    operation.SourceEventId,
                    operation.SourceChoiceId,
                    operation.Key,
                    styleSide,
                    out string resultCode);

            if (added)
            {
                Debug.Log(
                    $"[UDT3] StyleObservation Added | Operation: {operation.OperationId} | Event: {operation.SourceEventId} | Choice: {operation.SourceChoiceId} | Axis: {operation.Key} | Side: {styleSide} | SideCount: {state.GetCount(styleSide.Value)} | TotalObservations: {state.Observations.Count}",
                    logContext);

                return true;
            }

            if (resultCode ==
                StyleState.AddResultDuplicateOperation)
            {
                Debug.Log(
                    $"[UDT3] StyleObservation Duplicate Skipped | Operation: {operation.OperationId} | TotalObservations: {state.Observations.Count}",
                    logContext);

                return false;
            }

            if (resultCode ==
                StyleState.AddResultEventAlreadyHasStyle)
            {
                Debug.LogWarning(
                    $"[UDT3] StyleObservation Already Exists For Event | Event: {operation.SourceEventId} | AttemptedChoice: {operation.SourceChoiceId} | TotalObservations: {state.Observations.Count}",
                    logContext);

                return false;
            }

            Debug.LogError(
                $"[UDT3] StyleObservation 기록에 실패했습니다. | Operation: {operation.OperationId} | Result: {resultCode}",
                logContext);

            return false;
        }
    }
}
