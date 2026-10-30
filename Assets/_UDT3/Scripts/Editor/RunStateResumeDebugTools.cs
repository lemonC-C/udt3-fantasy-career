#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class RunStateResumeDebugTools
    {
        [MenuItem("UDT3/Debug/Save/Auto Test C01 Resume From Save")]
        public static void AutoTestC01ResumeFromSave()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] 먼저 Bootstrap Scene에서 Play를 시작하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] Resume 테스트용 CoreEventRunner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] Resume 자동 테스트는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 Save → Fresh Runtime → Resume From Save");

            // 1. Build the already-validated C01 completed state.
            C01RuntimeDebugTools.AutoTestADeepCompletionTransaction();

            RunState completedState =
                runner.RunState;

            if (!IsCompletedReferenceState(
                completedState))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Resume Save 작성 전 C01 완료 상태가 올바르지 않습니다.");

                return;
            }

            // 2. Write an actual disk save.
            string path =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Resume용 기존 Debug Save 정리에 실패했습니다.");

                return;
            }

            if (!RunStateFileStore.TrySave(
                completedState,
                path,
                out long bytesWritten))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Resume용 Disk Save 작성 실패");

                return;
            }

            // 3. Simulate a brand-new runtime session in the same Play run.
            runner.DebugResetRuntimeSessionForResumeTest();

            RunState freshState =
                runner.RunState;

            bool freshOk =
                freshState != null &&
                freshState.CurrentEventId.Value ==
                    "EV_CORE_C01" &&
                freshState.CurrentNodeId.Value ==
                    "N_C01_OPEN_00" &&
                freshState.MemoryState.EventMemoryRecords.Count ==
                    0 &&
                freshState.EventStates.CompletedEventIds.Count ==
                    0 &&
                !freshState.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") &&
                freshState.JobEvidenceState.PrimarySelections.Count ==
                    0 &&
                freshState.StyleState.Observations.Count ==
                    0;

            if (!freshOk)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Fresh Runtime Reset 실패 | Event: {freshState?.CurrentEventId} | Node: {freshState?.CurrentNodeId} | EventMemoryRecords: {freshState?.MemoryState?.EventMemoryRecords.Count} | CompletedEvents: {freshState?.EventStates?.CompletedEventIds.Count}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Fresh Runtime Before Resume: PASS | Node: N_C01_OPEN_00 | EventMemoryRecords: 0 | CompletedEvents: 0");

            // 4. Read a completely new RunState object from the file.
            if (!RunStateFileStore.TryLoad(
                path,
                out RunState loadedState,
                out long bytesRead))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Resume용 Disk Load 실패");

                return;
            }

            if (ReferenceEquals(
                freshState,
                loadedState))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Disk Load RunState가 Fresh Runtime과 같은 객체 참조입니다.");

                return;
            }

            // 5. Inject the loaded state into the real runner.
            if (!runner.TryRestoreRunState(
                loadedState))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | CoreEventRunner RunState 주입 실패");

                return;
            }

            if (!ReferenceEquals(
                runner.RunState,
                loadedState))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Runner가 Loaded RunState를 현재 상태로 사용하지 않습니다.");

                return;
            }

            RunState resumed =
                runner.RunState;

            if (!IsCompletedReferenceState(
                resumed))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Runner Resume 후 C01 완료 상태가 복원되지 않았습니다.");

                return;
            }

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    resumed,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    resumed,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Resume 후 C02 Event prerequisite 판독 실패");

                return;
            }

            // Resume must NOT re-run result operations.
            bool noReapplyOk =
                resumed.MemoryState.GlobalTags.Count ==
                    1 &&
                resumed.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                resumed.EventStates.CompletedEventIds.Count ==
                    1 &&
                resumed.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                resumed.StyleState.Observations.Count ==
                    1;

            if (!noReapplyOk)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Resume 중 Node Operation 중복 실행 의심 | GlobalTags: {resumed.MemoryState.GlobalTags.Count} | EventMemory: {resumed.MemoryState.EventMemoryRecords.Count} | Completed: {resumed.EventStates.CompletedEventIds.Count} | Job: {resumed.JobEvidenceState.PrimarySelections.Count} | Style: {resumed.StyleState.Observations.Count}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Resume Runner State: PASS | Event: {resumed.CurrentEventId} | Node: {resumed.CurrentNodeId} | SaveVersion: {resumed.SaveVersion}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Resume No Operation Reapply: PASS | GlobalTags: {resumed.MemoryState.GlobalTags.Count} | EventMemory: {resumed.MemoryState.EventMemoryRecords.Count} | JobSelections: {resumed.JobEvidenceState.PrimarySelections.Count} | StyleObservations: {resumed.StyleState.Observations.Count}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Resume C02 Prerequisite: PASS | C01Completed: {resumed.EventStates.IsCompleted("EV_CORE_C01")} | C02NotCompleted: {!resumed.EventStates.IsCompleted("EV_CORE_C02")}");

            // A completion call after resume must remain idempotent.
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

            bool duplicateCommit =
                runner.TryCommitCurrentEventCompletion(
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    out EventMemoryRecord existingRecord);

            if (duplicateCommit ||
                existingRecord == null ||
                resumed.MemoryState.EventMemoryRecords.Count !=
                    1 ||
                resumed.EventStates.CompletedEventIds.Count !=
                    1)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Resume 후 Completion Idempotence 실패 | DuplicateReturned: {duplicateCommit} | EventMemory: {resumed.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {resumed.EventStates.CompletedEventIds.Count}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Resume Completion Idempotence: PASS | EventMemory: {resumed.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {resumed.EventStates.CompletedEventIds.Count}");

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | Resume From Save | Fresh OPEN → Loaded COMPLETE | Path: {path} | Bytes: {bytesRead}");
        }

        private static bool IsCompletedReferenceState(
            RunState state)
        {
            if (state == null ||
                state.SaveVersion !=
                    RunState.CurrentSaveVersion ||
                state.CurrentEventId.Value !=
                    "EV_CORE_C01" ||
                state.CurrentNodeId.Value !=
                    "N_C01_COMPLETE")
            {
                return false;
            }

            if (state.ActiveCoreEventState == null ||
                state.ActiveCoreEventState.ChosenResponsibilityId.Value !=
                    "CHO_C01_RESP_A" ||
                state.ActiveCoreEventState.PrimaryJobId.Value !=
                    "JOB_ARTISAN" ||
                state.ActiveCoreEventState.ChosenStyleChoiceId.Value !=
                    "CHO_C01_A_STYLE_J" ||
                state.ActiveCoreEventState.StyleAxis.Value !=
                    "AXIS_JP" ||
                state.ActiveCoreEventState.StyleSide.Value !=
                    "STYLE_J" ||
                state.ActiveCoreEventState.StatDepthReached.Value !=
                    "DEEP" ||
                state.ActiveCoreEventState.StatIdUsed.Value !=
                    "STAT_CRAFT" ||
                state.ActiveCoreEventState.ResultNodeId.Value !=
                    "N_C01_A_RESULT_DEEP")
            {
                return false;
            }

            EventMemoryRecord record =
                state.MemoryState?.FindEventMemoryRecord(
                    "EV_CORE_C01");

            if (state.MemoryState == null ||
                state.MemoryState.GlobalTags.Count !=
                    1 ||
                !state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") ||
                state.MemoryState.EventMemoryRecords.Count !=
                    1 ||
                record == null ||
                record.ResultStateId.Value !=
                    "RES_C01_A_DEEP")
            {
                return false;
            }

            if (state.EventStates == null ||
                state.EventStates.CompletedEventIds.Count !=
                    1 ||
                !state.EventStates.IsCompleted(
                    "EV_CORE_C01") ||
                state.EventStates.IsCompleted(
                    "EV_CORE_C02"))
            {
                return false;
            }

            if (state.JobEvidenceState == null ||
                state.JobEvidenceState.PrimarySelections.Count !=
                    1 ||
                state.JobEvidenceState.PrimarySelections[0].JobId.Value !=
                    "JOB_ARTISAN")
            {
                return false;
            }

            if (state.StyleState == null ||
                state.StyleState.Observations.Count !=
                    1 ||
                state.StyleState.GetCount(
                    "STYLE_J") != 1)
            {
                return false;
            }

            return state.PlayerState != null &&
                   state.PlayerState.TryGetStatValue(
                       "STAT_CRAFT",
                       out int craftValue) &&
                   craftValue == 28;
        }
    }
}
#endif
