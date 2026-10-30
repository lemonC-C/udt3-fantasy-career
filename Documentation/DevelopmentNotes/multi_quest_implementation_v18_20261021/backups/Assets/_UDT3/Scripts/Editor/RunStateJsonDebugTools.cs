#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class RunStateJsonDebugTools
    {
        [MenuItem("UDT3/Debug/Save/Auto Test C01 JSON Round Trip")]
        public static void AutoTestC01JsonRoundTrip()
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
                    "[UDT3] JSON Round Trip용 CoreEventRunner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] JSON Round Trip 자동 테스트는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 Completion → RunState JSON Round Trip");

            // Reuse the already-passed U2-14 reference path.
            C01RuntimeDebugTools.AutoTestADeepCompletionTransaction();

            RunState original =
                runner.RunState;

            if (original.CurrentNodeId.Value !=
                    "N_C01_COMPLETE" ||
                !original.EventStates.IsCompleted(
                    "EV_CORE_C01") ||
                original.MemoryState.EventMemoryRecords.Count !=
                    1)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | JSON Serialize 전 C01 완료 상태가 준비되지 않았습니다. | Node: {original.CurrentNodeId} | C01Completed: {original.EventStates.IsCompleted("EV_CORE_C01")} | EventMemoryRecords: {original.MemoryState.EventMemoryRecords.Count}");

                return;
            }

            if (!RunStateJsonSerializer.TrySerialize(
                original,
                out string json))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | RunState JSON Serialize 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] RunState JSON Serialized | Characters: {json.Length} | SaveVersion: {original.SaveVersion} | Event: {original.CurrentEventId} | Node: {original.CurrentNodeId}");

            if (!RunStateJsonSerializer.TryDeserialize(
                json,
                out RunState restored))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | RunState JSON Deserialize 실패");

                return;
            }

            if (ReferenceEquals(
                original,
                restored))
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | JSON Round Trip 결과가 원본과 같은 객체 참조입니다.");

                return;
            }

            EventMemoryRecord record =
                restored.MemoryState.FindEventMemoryRecord(
                    "EV_CORE_C01");

            bool craftRestored =
                restored.PlayerState.TryGetStatValue(
                    "STAT_CRAFT",
                    out int craftValue);

            bool corePositionOk =
                restored.SaveVersion == RunState.CurrentSaveVersion &&
                restored.RunId == "DEBUG_U2" &&
                restored.CurrentEventId.Value ==
                    "EV_CORE_C01" &&
                restored.CurrentNodeId.Value ==
                    "N_C01_COMPLETE";

            bool activeProgressOk =
                restored.ActiveCoreEventState != null &&
                restored.ActiveCoreEventState.EventId.Value ==
                    "EV_CORE_C01" &&
                restored.ActiveCoreEventState.ChosenResponsibilityId.Value ==
                    "CHO_C01_RESP_A" &&
                restored.ActiveCoreEventState.PrimaryJobId.Value ==
                    "JOB_ARTISAN" &&
                restored.ActiveCoreEventState.ChosenStyleChoiceId.Value ==
                    "CHO_C01_A_STYLE_J" &&
                restored.ActiveCoreEventState.StyleAxis.Value ==
                    "AXIS_JP" &&
                restored.ActiveCoreEventState.StyleSide.Value ==
                    "STYLE_J" &&
                restored.ActiveCoreEventState.StatDepthReached.Value ==
                    "DEEP" &&
                restored.ActiveCoreEventState.StatIdUsed.Value ==
                    "STAT_CRAFT" &&
                restored.ActiveCoreEventState.ResultNodeId.Value ==
                    "N_C01_A_RESULT_DEEP";

            bool memoryOk =
                restored.MemoryState != null &&
                restored.MemoryState.ContainsGlobalTag(
                    "MEM_C01_WATERWAY_RESPONSIBILITY") &&
                restored.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL") &&
                restored.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                record != null &&
                record.EventId.Value ==
                    "EV_CORE_C01" &&
                record.CoreOrder == 1 &&
                record.ChosenResponsibilityId.Value ==
                    "CHO_C01_RESP_A" &&
                record.PrimaryJobId.Value ==
                    "JOB_ARTISAN" &&
                record.ChosenStyleChoiceId.Value ==
                    "CHO_C01_A_STYLE_J" &&
                record.StyleAxis.Value ==
                    "AXIS_JP" &&
                record.StyleSide.Value ==
                    "STYLE_J" &&
                record.StatDepthReached.Value ==
                    "DEEP" &&
                record.StatIdUsed.Value ==
                    "STAT_CRAFT" &&
                record.StatVariantId.Value ==
                    "RES_C01_A_DEEP" &&
                record.ResultStateId.Value ==
                    "RES_C01_A_DEEP" &&
                record.NotableMemoryTags.Count ==
                    2 &&
                record.NotableMemoryTags[0].Value ==
                    "MEM_C01_WATERWAY_RESPONSIBILITY" &&
                record.NotableMemoryTags[1].Value ==
                    "MEM_C01_NAME_RECOGNIZED_LOCAL";

            bool eventStateOk =
                restored.EventStates != null &&
                restored.EventStates.CompletedEventIds.Count ==
                    1 &&
                restored.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !restored.EventStates.IsCompleted(
                    "EV_CORE_C02");

            bool jobEvidenceOk =
                restored.JobEvidenceState != null &&
                restored.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                restored.JobEvidenceState.PrimarySelections[0].EventId.Value ==
                    "EV_CORE_C01" &&
                restored.JobEvidenceState.PrimarySelections[0].ResponsibilityChoiceId.Value ==
                    "CHO_C01_RESP_A" &&
                restored.JobEvidenceState.PrimarySelections[0].JobId.Value ==
                    "JOB_ARTISAN";

            bool styleOk =
                restored.StyleState != null &&
                restored.StyleState.Observations.Count ==
                    1 &&
                restored.StyleState.Observations[0].EventId.Value ==
                    "EV_CORE_C01" &&
                restored.StyleState.Observations[0].StyleChoiceId.Value ==
                    "CHO_C01_A_STYLE_J" &&
                restored.StyleState.Observations[0].Axis.Value ==
                    "AXIS_JP" &&
                restored.StyleState.Observations[0].Side.Value ==
                    "STYLE_J" &&
                restored.StyleState.GetCount(
                    "STYLE_J") ==
                    1;

            bool playerOk =
                restored.PlayerState != null &&
                craftRestored &&
                craftValue == 28;

            if (!corePositionOk ||
                !activeProgressOk ||
                !memoryOk ||
                !eventStateOk ||
                !jobEvidenceOk ||
                !styleOk ||
                !playerOk)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | RunState JSON Round Trip Payload 불일치 | CorePosition: {corePositionOk} | ActiveProgress: {activeProgressOk} | Memory: {memoryOk} | EventState: {eventStateOk} | JobEvidence: {jobEvidenceOk} | Style: {styleOk} | Player: {playerOk} | Craft: {craftValue}");

                return;
            }

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    restored,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    restored,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | JSON 복원 후 C02 Event prerequisite 판독 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | JSON Core Position: PASS | Event: {restored.CurrentEventId} | Node: {restored.CurrentNodeId} | SaveVersion: {restored.SaveVersion}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | JSON EventMemory: PASS | Records: {restored.MemoryState.EventMemoryRecords.Count} | Result: {record.ResultStateId} | NameMemory: {restored.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL")}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | JSON Evidence: PASS | JobSelections: {restored.JobEvidenceState.PrimarySelections.Count} | StyleObservations: {restored.StyleState.Observations.Count} | STYLE_J: {restored.StyleState.GetCount("STYLE_J")}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | JSON EventState: PASS | C01Completed: {restored.EventStates.IsCompleted("EV_CORE_C01")} | C02NotCompleted: {!restored.EventStates.IsCompleted("EV_CORE_C02")}");

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | JSON PlayerState: PASS | STAT_CRAFT: {craftValue}");

            Debug.Log(
                "[UDT3] AUTO TEST PASS | RunState JSON Round Trip | C01 Completion State Restored");
        }
    }
}
#endif
