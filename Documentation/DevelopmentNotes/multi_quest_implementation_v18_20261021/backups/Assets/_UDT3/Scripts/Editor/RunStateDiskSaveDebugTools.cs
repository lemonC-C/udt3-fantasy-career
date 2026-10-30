#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class RunStateDiskSaveDebugTools
    {
        [MenuItem("UDT3/Debug/Save/Auto Test C01 Disk Save Load")]
        public static void AutoTestC01DiskSaveLoad()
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
                    "[UDT3] Disk Save/Load용 CoreEventRunner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] Disk Save/Load 자동 테스트는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 Completion → Disk Save → Disk Load");

            C01RuntimeDebugTools.AutoTestADeepCompletionTransaction();

            RunState original =
                runner.RunState;

            if (!IsCompletedReferenceState(
                original,
                out string originalReason))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Disk Save 전 상태 불일치 | {originalReason}");

                return;
            }

            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | 기존 Debug Save 정리에 실패했습니다.");

                return;
            }

            string path =
                RunStateFileStore.GetDebugSavePath();

            if (File.Exists(path))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Save 전 파일이 남아 있습니다. | Path: {path}");

                return;
            }

            if (!RunStateFileStore.TrySave(
                original,
                path,
                out long bytesWritten))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Disk Save 쓰기 실패");

                return;
            }

            if (!File.Exists(path) ||
                bytesWritten <= 0)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Save 파일 검증 실패 | Exists: {File.Exists(path)} | Bytes: {bytesWritten}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk File Written: PASS | Path: {path} | Bytes: {bytesWritten}");

            if (!RunStateFileStore.TryLoad(
                path,
                out RunState loaded,
                out long bytesRead))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Disk Load 읽기 실패");

                return;
            }

            if (ReferenceEquals(
                original,
                loaded))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Disk Load 결과가 원본과 같은 객체 참조입니다.");

                return;
            }

            if (bytesRead != bytesWritten)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Disk byte 수 불일치 | Written: {bytesWritten} | Read: {bytesRead}");

                return;
            }

            if (!IsCompletedReferenceState(
                loaded,
                out string loadedReason))
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Disk Load 후 상태 불일치 | {loadedReason}");

                return;
            }

            EventMemoryRecord record =
                loaded.MemoryState.FindEventMemoryRecord(
                    "EV_CORE_C01");

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    loaded,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    loaded,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Disk Load 후 C02 Event prerequisite 판독 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk Load Core Position: PASS | Event: {loaded.CurrentEventId} | Node: {loaded.CurrentNodeId} | SaveVersion: {loaded.SaveVersion}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk Load EventMemory: PASS | Records: {loaded.MemoryState.EventMemoryRecords.Count} | Result: {record.ResultStateId} | NameMemory: {loaded.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL")}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk Load Evidence: PASS | JobSelections: {loaded.JobEvidenceState.PrimarySelections.Count} | StyleObservations: {loaded.StyleState.Observations.Count} | STYLE_J: {loaded.StyleState.GetCount("STYLE_J")}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk Load EventState: PASS | C01Completed: {loaded.EventStates.IsCompleted("EV_CORE_C01")} | C02NotCompleted: {!loaded.EventStates.IsCompleted("EV_CORE_C02")}");

            loaded.PlayerState.TryGetStatValue(
                "STAT_CRAFT",
                out int craftValue);

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Disk Load PlayerState: PASS | STAT_CRAFT: {craftValue}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | SaveVersion: PASS | File: {loaded.SaveVersion} | Runtime: {RunState.CurrentSaveVersion}");

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | RunState Disk Save Load | Path: {path} | Bytes: {bytesRead} | C01 Completion State Restored");
        }

        private static bool IsCompletedReferenceState(
            RunState state,
            out string reason)
        {
            reason = "";

            if (state == null)
            {
                reason = "RunState null";
                return false;
            }

            if (state.SaveVersion !=
                RunState.CurrentSaveVersion)
            {
                reason =
                    $"SaveVersion {state.SaveVersion} != {RunState.CurrentSaveVersion}";

                return false;
            }

            if (state.CurrentEventId.Value !=
                    "EV_CORE_C01" ||
                state.CurrentNodeId.Value !=
                    "N_C01_COMPLETE")
            {
                reason =
                    $"Core position {state.CurrentEventId}/{state.CurrentNodeId}";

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
                reason = "ActiveCoreEventState mismatch";
                return false;
            }

            EventMemoryRecord record =
                state.MemoryState?.FindEventMemoryRecord(
                    "EV_CORE_C01");

            if (state.MemoryState == null ||
                !state.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") ||
                state.MemoryState.EventMemoryRecords.Count != 1 ||
                record == null ||
                record.ResultStateId.Value !=
                    "RES_C01_A_DEEP" ||
                record.StatVariantId.Value !=
                    "RES_C01_A_DEEP")
            {
                reason = "Memory/EventMemory mismatch";
                return false;
            }

            if (state.EventStates == null ||
                state.EventStates.CompletedEventIds.Count != 1 ||
                !state.EventStates.IsCompleted(
                    "EV_CORE_C01") ||
                state.EventStates.IsCompleted(
                    "EV_CORE_C02"))
            {
                reason = "EventStates mismatch";
                return false;
            }

            if (state.JobEvidenceState == null ||
                state.JobEvidenceState.PrimarySelections.Count != 1 ||
                state.JobEvidenceState.PrimarySelections[0].JobId.Value !=
                    "JOB_ARTISAN")
            {
                reason = "JobEvidence mismatch";
                return false;
            }

            if (state.StyleState == null ||
                state.StyleState.Observations.Count != 1 ||
                state.StyleState.GetCount(
                    "STYLE_J") != 1)
            {
                reason = "StyleState mismatch";
                return false;
            }

            if (state.PlayerState == null ||
                !state.PlayerState.TryGetStatValue(
                    "STAT_CRAFT",
                    out int craftValue) ||
                craftValue != 28)
            {
                reason =
                    $"PlayerState STAT_CRAFT mismatch";

                return false;
            }

            return true;
        }
    }
}
#endif
