#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class RunStateBootDebugTools
    {
        [MenuItem("UDT3/Debug/Save/Delete Debug Save For New Run Boot")]
        public static void DeleteDebugSaveForNewRunBoot()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Play를 종료한 뒤 Debug Save를 삭제하세요.");

                return;
            }

            string path =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    $"[UDT3] AUTO BOOT PREP FAIL | Debug Save 삭제 실패 | Path: {path}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO BOOT PREP PASS | Debug Save Deleted | Next Play Expected: NEW_RUN | Path: {path}");
        }

        [MenuItem("UDT3/Debug/Save/Verify Current Auto Boot")]
        public static void VerifyCurrentAutoBoot()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play 중에 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Auto Boot Runner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.LastBootMode ==
                CoreEventRunner.BootModeNewRun)
            {
                VerifyNewRun(
                    runner);

                return;
            }

            if (runner.LastBootMode ==
                CoreEventRunner.BootModeResume)
            {
                VerifyResume(
                    runner);

                return;
            }

            Debug.LogError(
                $"[UDT3] AUTO TEST FAIL | 알 수 없는 Auto Boot 상태 | Mode: {runner.LastBootMode}");
        }

        [MenuItem("UDT3/Debug/Save/Create C01 Completed Save For Next Auto Boot")]
        public static void CreateC01CompletedSaveForNextAutoBoot()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play 중에 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] AUTO BOOT PREP FAIL | CoreEventRunner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.LastBootMode !=
                    CoreEventRunner.BootModeNewRun ||
                runner.RunState.CurrentNodeId.Value !=
                    "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] C01 Completed Save 준비는 NEW_RUN Opening에서 실행하세요. | BootMode: {runner.LastBootMode} | Node: {runner.RunState.CurrentNodeId}");

                return;
            }

            C01RuntimeDebugTools.AutoTestADeepCompletionTransaction();

            RunState state =
                runner.RunState;

            if (state.CurrentNodeId.Value !=
                    "N_C01_COMPLETE" ||
                !state.EventStates.IsCompleted(
                    "EV_CORE_C01") ||
                state.MemoryState.EventMemoryRecords.Count !=
                    1)
            {
                Debug.LogError(
                    "[UDT3] AUTO BOOT PREP FAIL | C01 완료 상태 생성 실패");

                return;
            }

            string path =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.TrySave(
                state,
                path,
                out long bytesWritten))
            {
                Debug.LogError(
                    "[UDT3] AUTO BOOT PREP FAIL | 다음 Play용 Save 작성 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO BOOT PREP PASS | C01 Completed Save Ready | Next Play Expected: RESUME | Event: {state.CurrentEventId} | Node: {state.CurrentNodeId} | Bytes: {bytesWritten} | Path: {path}");
        }

        private static void VerifyNewRun(
            CoreEventRunner runner)
        {
            RunState state =
                runner.RunState;

            bool ok =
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

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Auto Boot NEW_RUN Payload 불일치 | Event: {state.CurrentEventId} | Node: {state.CurrentNodeId} | GlobalTags: {state.MemoryState.GlobalTags.Count} | EventMemory: {state.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {state.EventStates.CompletedEventIds.Count} | Job: {state.JobEvidenceState.PrimarySelections.Count} | Style: {state.StyleState.Observations.Count}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | Auto Boot NEW_RUN | Save Missing → Fresh N_C01_OPEN_00");
        }

        private static void VerifyResume(
            CoreEventRunner runner)
        {
            RunState state =
                runner.RunState;

            EventMemoryRecord record =
                state.MemoryState.FindEventMemoryRecord(
                    "EV_CORE_C01");

            bool ok =
                state.CurrentEventId.Value ==
                    "EV_CORE_C01" &&
                state.CurrentNodeId.Value ==
                    "N_C01_COMPLETE" &&
                state.MemoryState.GlobalTags.Count ==
                    2 &&
                state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_WATERWAY_RESPONSIBILITY") &&
                state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") &&
                state.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                record != null &&
                record.ResultStateId.Value ==
                    "RES_C01_A_DEEP" &&
                record.NotableMemoryTags.Count ==
                    2 &&
                state.EventStates.CompletedEventIds.Count ==
                    1 &&
                state.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !state.EventStates.IsCompleted(
                    "EV_CORE_C02") &&
                state.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                state.StyleState.Observations.Count ==
                    1 &&
                state.StyleState.GetCount(
                    "STYLE_J") ==
                    1;

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Auto Boot RESUME Payload 불일치 | Event: {state.CurrentEventId} | Node: {state.CurrentNodeId} | GlobalTags: {state.MemoryState.GlobalTags.Count} | EventMemory: {state.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {state.EventStates.CompletedEventIds.Count} | Job: {state.JobEvidenceState.PrimarySelections.Count} | Style: {state.StyleState.Observations.Count}");

                return;
            }

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    state,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    state,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Auto Boot RESUME 후 C02 Event prerequisite 판독 실패");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Auto Boot Resume No Reapply: PASS | GlobalTags: 2 | EventMemory: 1 | EventMemoryTags: 2 | JobSelections: 1 | StyleObservations: 1");

            Debug.Log(
                "[UDT3] AUTO TEST CHECK | Auto Boot Resume C02 Prerequisite: PASS | C01Completed: True | C02NotCompleted: True");

            Debug.Log(
                "[UDT3] AUTO TEST PASS | Auto Boot RESUME | Save Found → Loaded N_C01_COMPLETE");
        }
    }
}
#endif
