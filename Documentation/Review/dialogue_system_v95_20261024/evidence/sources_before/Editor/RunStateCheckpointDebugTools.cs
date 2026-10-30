#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class RunStateCheckpointDebugTools
    {
        [MenuItem("UDT3/Debug/Save/Auto Test C01 Checkpoint Save Resume")]
        public static void AutoTestC01CheckpointSaveResume()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] 먼저 Bootstrap Scene에서 Play를 시작하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null)
            {
                Debug.LogError(
                    "[UDT3] Checkpoint 테스트용 CoreEventRunner를 찾지 못했습니다.");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 Confirmed Checkpoints → Disk Save → Resume");

            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Checkpoint 테스트 시작 전 Save 정리 실패");

                return;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            if (!IsFreshOpening(
                runner.RunState))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Fresh Opening 준비 실패");

                return;
            }

            // ------------------------------------------------
            // Responsibility checkpoint.
            // ------------------------------------------------
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugSelectResponsibilityA();

            if (!RestartAndResume(
                runner,
                "RESPONSIBILITY",
                "N_C01_A_APPROACH",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "",
                "NONE",
                "",
                1,
                0,
                10))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Responsibility Checkpoint Resume: PASS | Node: N_C01_A_APPROACH | JobSelections: 1");

            // ------------------------------------------------
            // Style checkpoint.
            // ------------------------------------------------
            runner.DebugAdvanceToNextNode();
            runner.DebugSelectStyleLeft();

            if (!RestartAndResume(
                runner,
                "STYLE",
                "N_C01_A_STYLE_RESULT",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "NONE",
                "",
                1,
                1,
                10))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Style Checkpoint Resume: PASS | Node: N_C01_A_STYLE_RESULT | STYLE_J: 1");

            // ------------------------------------------------
            // Basic Stat checkpoint.
            // ------------------------------------------------
            runner.DebugAdvanceToNextNode();
            runner.DebugSetCurrentGateStatToRequired();
            runner.DebugTakeCurrentStatGateOption();

            if (!RestartAndResume(
                runner,
                "STAT_BASIC",
                "N_C01_A_BASIC_ACTION",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "BASIC",
                "",
                1,
                1,
                16))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Basic Stat Checkpoint Resume: PASS | Node: N_C01_A_BASIC_ACTION | Depth: BASIC | STAT_CRAFT: 16");

            // ------------------------------------------------
            // Deep Stat checkpoint.
            // ------------------------------------------------
            runner.DebugAdvanceToNextNode();
            runner.DebugSetCurrentGateStatToRequired();
            runner.DebugTakeCurrentStatGateOption();

            if (!RestartAndResume(
                runner,
                "STAT_DEEP",
                "N_C01_A_DEEP_ACTION",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "DEEP",
                "",
                1,
                1,
                28))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Deep Stat Checkpoint Resume: PASS | Node: N_C01_A_DEEP_ACTION | Depth: DEEP | STAT_CRAFT: 28");

            // ------------------------------------------------
            // Finish the Deep path and verify completion also
            // writes the final checkpoint.
            // ------------------------------------------------
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();

            StableId resultStateId =
                new StableId(
                    "RES_C01_A_DEEP");

            StableId statVariantId =
                new StableId(
                    "RES_C01_A_DEEP");

            StableId[] notableMemoryTags =
            {
                new StableId(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL")
            };

            StableId[] storyRevealIds =
                new StableId[0];

            bool completed =
                runner.TryCommitCurrentEventCompletion(
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    out EventMemoryRecord record);

            if (!completed ||
                record == null)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Event Completion Checkpoint Commit 실패");

                return;
            }

            if (!RestartAndResume(
                runner,
                "EVENT_COMPLETED",
                "N_C01_COMPLETE",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "DEEP",
                "N_C01_A_RESULT_DEEP",
                1,
                1,
                28,
                true))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Event Completion Checkpoint Resume: PASS | Node: N_C01_COMPLETE | EventMemory: 1 | CompletedEvents: 1");

            // ------------------------------------------------
            // Separate scenario for Stat Continue checkpoint.
            // ------------------------------------------------
            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Continue 시나리오 전 Save 정리 실패");

                return;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugSelectResponsibilityA();
            runner.DebugAdvanceToNextNode();
            runner.DebugSelectStyleLeft();
            runner.DebugAdvanceToNextNode();
            runner.DebugSetCurrentGateStatToRequired();
            runner.DebugTakeCurrentStatGateOption();
            runner.DebugAdvanceToNextNode();

            // Craft remains 16, so the Deep route is unavailable.
            runner.DebugContinueCurrentStatGate();

            if (!RestartAndResume(
                runner,
                "STAT_CONTINUE",
                "N_C01_A_RESULT_BASIC",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "BASIC",
                "N_C01_A_RESULT_BASIC",
                1,
                1,
                16))
            {
                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Stat Continue Checkpoint Resume: PASS | Node: N_C01_A_RESULT_BASIC | Depth: BASIC | ResultNode: N_C01_A_RESULT_BASIC");

            // Leave the next stage with a clean NEW_RUN boot.
            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | 마지막 Debug Save 정리 실패");

                return;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            Debug.Log(
                "[UDT3] AUTO TEST PASS | C01 Checkpoint Save Resume | Responsibility + Style + Basic + Deep + Continue + Completion");
        }

        private static bool RestartAndResume(
            CoreEventRunner runner,
            string label,
            string expectedNodeId,
            string expectedResponsibilityId,
            string expectedJobId,
            string expectedStyleChoiceId,
            string expectedDepth,
            string expectedResultNodeId,
            int expectedJobSelections,
            int expectedStyleObservations,
            int expectedCraft,
            bool expectedCompleted = false)
        {
            string path =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.DebugSaveExists())
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | {label} Checkpoint 파일이 없습니다. | Path: {path}");

                return false;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            if (!IsFreshOpening(
                runner.RunState))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | {label} Restart Fresh Runtime 준비 실패");

                return false;
            }

            if (!RunStateFileStore.TryLoad(
                path,
                out RunState loaded,
                out long bytesRead))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | {label} Checkpoint Load 실패");

                return false;
            }

            if (!runner.TryRestoreRunState(
                loaded))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | {label} Runner Resume 실패");

                return false;
            }

            RunState state =
                runner.RunState;

            bool craftOk =
                state.PlayerState.TryGetStatValue(
                    "STAT_CRAFT",
                    out int craft) &&
                craft == expectedCraft;

            bool completedOk =
                state.EventStates.IsCompleted(
                    "EV_CORE_C01") ==
                expectedCompleted;

            bool eventMemoryOk =
                state.MemoryState.EventMemoryRecords.Count ==
                (expectedCompleted ? 1 : 0);

            bool globalMemoryOk =
                expectedCompleted
                    ? state.MemoryState.ContainsGlobalTag(
                        "MEM_C01_NAME_RECOGNIZED_LOCAL")
                    : !state.MemoryState.ContainsGlobalTag(
                        "MEM_C01_NAME_RECOGNIZED_LOCAL");

            bool ok =
                state.CurrentEventId.Value ==
                    "EV_CORE_C01" &&
                state.CurrentNodeId.Value ==
                    expectedNodeId &&
                state.ActiveCoreEventState.ChosenResponsibilityId.Value ==
                    expectedResponsibilityId &&
                state.ActiveCoreEventState.PrimaryJobId.Value ==
                    expectedJobId &&
                state.ActiveCoreEventState.ChosenStyleChoiceId.Value ==
                    expectedStyleChoiceId &&
                state.ActiveCoreEventState.StatDepthReached.Value ==
                    expectedDepth &&
                state.ActiveCoreEventState.ResultNodeId.Value ==
                    expectedResultNodeId &&
                state.JobEvidenceState.PrimarySelections.Count ==
                    expectedJobSelections &&
                state.StyleState.Observations.Count ==
                    expectedStyleObservations &&
                craftOk &&
                completedOk &&
                eventMemoryOk &&
                globalMemoryOk;

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | {label} Checkpoint Payload 불일치 | Node: {state.CurrentNodeId} | Resp: {state.ActiveCoreEventState.ChosenResponsibilityId} | Job: {state.ActiveCoreEventState.PrimaryJobId} | Style: {state.ActiveCoreEventState.ChosenStyleChoiceId} | Depth: {state.ActiveCoreEventState.StatDepthReached} | ResultNode: {state.ActiveCoreEventState.ResultNodeId} | JobSelections: {state.JobEvidenceState.PrimarySelections.Count} | StyleObservations: {state.StyleState.Observations.Count} | Craft: {craft} | Completed: {state.EventStates.IsCompleted("EV_CORE_C01")} | EventMemory: {state.MemoryState.EventMemoryRecords.Count} | Bytes: {bytesRead}");

                return false;
            }

            Debug.Log(
                $"[UDT3] Checkpoint Resume PASS | Label: {label} | Node: {state.CurrentNodeId} | Depth: {state.ActiveCoreEventState.StatDepthReached} | ResultNode: {state.ActiveCoreEventState.ResultNodeId} | Bytes: {bytesRead} | NodeOperationsReapplied: False");

            return true;
        }

        private static bool IsFreshOpening(
            RunState state)
        {
            return state != null &&
                   state.CurrentEventId.Value ==
                       "EV_CORE_C01" &&
                   state.CurrentNodeId.Value ==
                       "N_C01_OPEN_00" &&
                   state.MemoryState.GlobalTags.Count ==
                       0 &&
                   state.MemoryState.EventMemoryRecords.Count ==
                       0 &&
                   state.EventStates.CompletedEventIds.Count ==
                       0 &&
                   state.JobEvidenceState.PrimarySelections.Count ==
                       0 &&
                   state.StyleState.Observations.Count ==
                       0;
        }
    }
}
#endif
