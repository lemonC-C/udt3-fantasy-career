#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class AutoCompletionDebugTools
    {
        [MenuItem("UDT3/Debug/Completion/Auto Test U3-06 A Style-Only Completion")]
        public static void AutoTestAStyleOnlyCompletion()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play를 시작한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null)
            {
                Debug.LogError(
                    "[UDT3] U3-06 CoreEventRunner를 찾지 못했습니다.");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | U3-06 A Style-Only → COMPLETE → Auto Completion");

            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();

            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();

            runner.DebugSelectResponsibilityA();
            runner.DebugAdvanceToNextNode();
            runner.DebugSelectStyleLeft();
            runner.DebugAdvanceToNextNode();

            // Craft remains 10; continue without the Craft16 bonus.
            runner.DebugContinueCurrentStatGate();

            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();

            RunState state =
                runner.RunState;

            EventMemoryRecord record =
                state.MemoryState.FindEventMemoryRecord(
                    "EV_CORE_C01");

            bool completed =
                state.EventStates.IsCompleted(
                    "EV_CORE_C01");

            bool memoryOk =
                record != null &&
                record.ResultStateId.Value ==
                    "RES_C01_A_STYLE_ONLY" &&
                string.IsNullOrWhiteSpace(
                    record.StatVariantId.Value) &&
                record.StatDepthReached.Value ==
                    "NONE" &&
                state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_WATERWAY_RESPONSIBILITY") &&
                state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") &&
                record.NotableMemoryTags.Count ==
                    2 &&
                record.NotableMemoryTags[0].Value ==
                    "MEM_C01_WATERWAY_RESPONSIBILITY" &&
                record.NotableMemoryTags[1].Value ==
                    "MEM_C01_NAME_RECOGNIZED_LOCAL";

            bool countsOk =
                state.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                state.EventStates.CompletedEventIds.Count ==
                    1 &&
                state.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                state.StyleState.Observations.Count ==
                    1;

            bool saveOk =
                RunStateFileStore.DebugSaveExists();

            if (!completed ||
                !memoryOk ||
                !countsOk ||
                !saveOk ||
                state.CurrentNodeId.Value !=
                    "N_C01_COMPLETE")
            {
                Debug.LogError(
                    $"[UDT3] U3-06 Auto Completion 검증 실패 | Node: {state.CurrentNodeId} | Completed: {completed} | MemoryOk: {memoryOk} | CountsOk: {countsOk} | SaveOk: {saveOk}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U3-06 Auto Completion | A Style-Only | Result: RES_C01_A_STYLE_ONLY | Depth: NONE | EventMemory: 1 | CompletedEvents: 1 | Completion Save: PASS");
        }
    }
}
#endif
