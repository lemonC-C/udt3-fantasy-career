#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.Core;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class C01RuntimeDebugTools
    {
        [MenuItem("UDT3/Debug/C01/Auto Test A Deep To Recovery")]
        public static void AutoTestADeepToRecovery()
        {
            CoreEventRunner runner =
                GetReadyRunner();

            if (runner == null)
            {
                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] Auto Test는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 A Deep → Recovery");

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

            runner.DebugSetCurrentGateStatToRequired();
            runner.DebugTakeCurrentStatGateOption();

            runner.DebugAdvanceToNextNode();

            // A Deep Result → Common Recovery
            runner.DebugAdvanceToNextNode();

            string finalNode =
                runner.RunState.CurrentNodeId.Value;

            if (finalNode ==
                "N_C01_RECOVERY_00")
            {
                Debug.Log(
                    "[UDT3] AUTO TEST PASS | C01 A Deep → N_C01_RECOVERY_00");
            }
            else
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Expected: N_C01_RECOVERY_00 | Actual: {finalNode}");
            }
        }

        [MenuItem("UDT3/Debug/C01/Auto Test A Deep Completion Transaction")]
        public static void AutoTestADeepCompletionTransaction()
        {
            CoreEventRunner runner =
                GetReadyRunner();

            if (runner == null)
            {
                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] Auto Test는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 A Deep → Completion Transaction");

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

            runner.DebugSetCurrentGateStatToRequired();
            runner.DebugTakeCurrentStatGateOption();

            runner.DebugAdvanceToNextNode();

            // A Deep Result → Recovery
            runner.DebugAdvanceToNextNode();

            // Recovery → Name
            runner.DebugAdvanceToNextNode();

            bool hasNameMemory =
                runner.RunState.MemoryState.ContainsGlobalTag(
                    "MEM_C01_NAME_RECOGNIZED_LOCAL");

            if (!hasNameMemory)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | Name Memory Tag가 기록되지 않았습니다.");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Name Memory: PASS | Tag: MEM_C01_NAME_RECOGNIZED_LOCAL | GlobalTags: {runner.RunState.MemoryState.GlobalTags.Count}");

            // Name → Complete
            runner.DebugAdvanceToNextNode();

            string finalNode =
                runner.RunState.CurrentNodeId.Value;

            if (finalNode !=
                "N_C01_COMPLETE")
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Expected: N_C01_COMPLETE | Actual: {finalNode}");

                return;
            }

            ActiveCoreEventState progress =
                runner.RunState.ActiveCoreEventState;

            bool progressOk =
                progress != null &&
                progress.EventId.Value ==
                    "EV_CORE_C01" &&
                progress.ChosenResponsibilityId.Value ==
                    "CHO_C01_RESP_A" &&
                progress.PrimaryJobId.Value ==
                    "JOB_ARTISAN" &&
                progress.ChosenStyleChoiceId.Value ==
                    "CHO_C01_A_STYLE_J" &&
                progress.StyleAxis.Value ==
                    "AXIS_JP" &&
                progress.StyleSide.Value ==
                    "STYLE_J" &&
                progress.StatDepthReached.Value ==
                    "DEEP" &&
                progress.StatIdUsed.Value ==
                    "STAT_CRAFT" &&
                progress.ResultNodeId.Value ==
                    "N_C01_A_RESULT_DEEP";

            if (!progressOk)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Active Progress Snapshot 불일치 | Resp: {progress?.ChosenResponsibilityId} | Job: {progress?.PrimaryJobId} | Style: {progress?.ChosenStyleChoiceId} | Axis: {progress?.StyleAxis} | Side: {progress?.StyleSide} | Depth: {progress?.StatDepthReached} | Stat: {progress?.StatIdUsed} | ResultNode: {progress?.ResultNodeId}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Active Progress: PASS | Resp: {progress.ChosenResponsibilityId} | Job: {progress.PrimaryJobId} | StyleChoice: {progress.ChosenStyleChoiceId} | Axis: {progress.StyleAxis} | Side: {progress.StyleSide} | Depth: {progress.StatDepthReached} | Stat: {progress.StatIdUsed} | ResultNode: {progress.ResultNodeId}");

            if (runner.RunState.MemoryState.EventMemoryRecords.Count !=
                0)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Commit 전 EventMemoryRecords는 0이어야 합니다. | Records: {runner.RunState.MemoryState.EventMemoryRecords.Count}");

                return;
            }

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
                Array.Empty<StableId>();

            bool c01Before =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    runner.RunState,
                    "EV_CORE_C01");

            bool c02NotCompletedBefore =
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    runner.RunState,
                    "EV_CORE_C02");

            if (c01Before ||
                !c02NotCompletedBefore)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Completion 초기 상태 불일치 | C01Completed: {c01Before} | C02NotCompleted: {c02NotCompletedBefore}");

                return;
            }

            bool committed =
                runner.TryCommitCurrentEventCompletion(
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    out EventMemoryRecord record);

            if (!committed ||
                record == null)
            {
                Debug.LogError(
                    "[UDT3] AUTO TEST FAIL | 첫 EventMemory Commit이 실패했습니다.");

                return;
            }

            bool recordOk =
                runner.RunState.MemoryState.EventMemoryRecords.Count == 1 &&
                runner.RunState.EventStates.CompletedEventIds.Count == 1 &&
                runner.RunState.EventStates.IsCompleted("EV_CORE_C01") &&
                record.EventId.Value == "EV_CORE_C01" &&
                record.CoreOrder == 1 &&
                record.ChosenResponsibilityId.Value == "CHO_C01_RESP_A" &&
                record.PrimaryJobId.Value == "JOB_ARTISAN" &&
                record.ChosenStyleChoiceId.Value == "CHO_C01_A_STYLE_J" &&
                record.StyleAxis.Value == "AXIS_JP" &&
                record.StyleSide.Value == "STYLE_J" &&
                record.StatDepthReached.Value == "DEEP" &&
                record.StatIdUsed.Value == "STAT_CRAFT" &&
                record.StatVariantId.Value == "RES_C01_A_DEEP" &&
                record.ResultStateId.Value == "RES_C01_A_DEEP" &&
                record.NotableMemoryTags.Count == 1 &&
                record.NotableMemoryTags[0].Value ==
                    "MEM_C01_NAME_RECOGNIZED_LOCAL" &&
                record.StoryRevealIds.Count == 0 &&
                record.CompletedAtHalfMonthIndex ==
                    runner.RunState.HalfMonthIndex;

            if (!recordOk)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | EventMemoryRecord v3 Payload 불일치 | Event: {record.EventId} | CoreOrder: {record.CoreOrder} | Resp: {record.ChosenResponsibilityId} | Job: {record.PrimaryJobId} | Style: {record.ChosenStyleChoiceId} | Axis: {record.StyleAxis} | Side: {record.StyleSide} | Depth: {record.StatDepthReached} | Stat: {record.StatIdUsed} | StatVariant: {record.StatVariantId} | Result: {record.ResultStateId} | MemoryTags: {record.NotableMemoryTags.Count} | Reveals: {record.StoryRevealIds.Count} | HalfMonth: {record.CompletedAtHalfMonthIndex}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | EventMemory v3: PASS | Event: {record.EventId} | Resp: {record.ChosenResponsibilityId} | Job: {record.PrimaryJobId} | Style: {record.ChosenStyleChoiceId}/{record.StyleSide} | Depth: {record.StatDepthReached} | StatVariant: {record.StatVariantId} | Result: {record.ResultStateId} | Memory: {record.NotableMemoryTags[0]} | HalfMonth: {record.CompletedAtHalfMonthIndex}");

            bool c01Completed =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    runner.RunState,
                    "EV_CORE_C01");

            bool c02NotCompleted =
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    runner.RunState,
                    "EV_CORE_C02");

            if (!c01Completed ||
                !c02NotCompleted)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | EVENT_COMPLETED prerequisite read 실패 | C01Completed: {c01Completed} | C02NotCompleted: {c02NotCompleted}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | C02 Event Prerequisite Read: PASS | EVENT_COMPLETED EV_CORE_C01: {c01Completed} | NOT EVENT_COMPLETED EV_CORE_C02: {c02NotCompleted}");

            bool duplicateCommit =
                runner.TryCommitCurrentEventCompletion(
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    out EventMemoryRecord existingRecord);

            if (duplicateCommit ||
                existingRecord == null ||
                runner.RunState.MemoryState.EventMemoryRecords.Count != 1 ||
                runner.RunState.EventStates.CompletedEventIds.Count != 1)
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Completion 중복 방지 실패 | DuplicateReturned: {duplicateCommit} | Records: {runner.RunState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runner.RunState.EventStates.CompletedEventIds.Count}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST CHECK | Completion Idempotence: PASS | Event: {existingRecord.EventId} | Records: {runner.RunState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runner.RunState.EventStates.CompletedEventIds.Count}");

            Debug.Log(
                "[UDT3] AUTO TEST PASS | C01 Completion Transaction | EventMemory=1 | CompletedEvents=1 | C02 Event Prerequisite Readable");
        }

        [MenuItem("UDT3/Debug/C01/Auto Test C Direct Result To Recovery")]
        public static void AutoTestCDirectResultToRecovery()
        {
            CoreEventRunner runner =
                GetReadyRunner();

            if (runner == null)
            {
                return;
            }

            if (runner.RunState.CurrentNodeId.Value !=
                "N_C01_OPEN_00")
            {
                Debug.LogWarning(
                    $"[UDT3] Auto Test는 새 Play의 Opening Node에서 시작해야 합니다. | Current: {runner.RunState.CurrentNodeId}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST START | C01 C Direct Result → Recovery");

            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();
            runner.DebugAdvanceToNextNode();

            runner.DebugSelectResponsibilityC();

            runner.DebugAdvanceToNextNode();
            runner.DebugSelectStyleLeft();

            runner.DebugAdvanceToNextNode();

            // C Result → Common Recovery
            runner.DebugAdvanceToNextNode();

            string finalNode =
                runner.RunState.CurrentNodeId.Value;

            if (finalNode ==
                "N_C01_RECOVERY_00")
            {
                Debug.Log(
                    "[UDT3] AUTO TEST PASS | C01 C → N_C01_RECOVERY_00");
            }
            else
            {
                Debug.LogError(
                    $"[UDT3] AUTO TEST FAIL | Expected: N_C01_RECOVERY_00 | Actual: {finalNode}");
            }
        }

        private static CoreEventRunner GetReadyRunner()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] 먼저 Bootstrap Scene에서 Play를 시작하세요.");

                return null;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null)
            {
                Debug.LogError(
                    "[UDT3] Play 중인 CoreEventRunner를 찾지 못했습니다.");

                return null;
            }

            if (runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] CoreEventRunner의 RunState가 아직 준비되지 않았습니다.");

                return null;
            }

            return runner;
        }
    }
}
#endif
