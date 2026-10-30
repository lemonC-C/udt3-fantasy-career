#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class C01CoachmanBranchMemoryDebugTools
    {
        private const string EventId =
            "EV_CORE_C01";

        private const string CoachmanId =
            "NPC_COACHMAN";

        private static readonly string[] AllBranchTags =
        {
            "MEM_NPC_COACHMAN_C01_ARTISAN",
            "MEM_NPC_COACHMAN_C01_GUARDIAN",
            "MEM_NPC_COACHMAN_C01_TRADER",
            "MEM_NPC_COACHMAN_C01_MESSENGER"
        };

        [MenuItem("UDT3/Debug/Relation/U5-02 Auto Test Gaius Branch Memory")]
        public static void AutoTestGaiusBranchMemory()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            if (!ValidateSevenPayloadMappings(
                    runner.CoreEvent))
            {
                return;
            }

            if (!AuditADeep(
                    runner) ||
                !AuditBBasic(
                    runner) ||
                !AuditC(
                    runner) ||
                !AuditD(
                    runner))
            {
                return;
            }

            RunState live =
                runner.RunState;

            bool serialized =
                RunStateJsonSerializer.TrySerialize(
                    live,
                    out string json,
                    false);

            RunState restored =
                null;

            bool jsonOk =
                serialized &&
                RunStateJsonSerializer.TryDeserialize(
                    json,
                    out restored) &&
                restored != null &&
                ValidateBranchMemoryState(
                    restored,
                    "MEM_NPC_COACHMAN_C01_MESSENGER",
                    out _);

            string savePath =
                RunStateFileStore.GetDebugSavePath();

            RunState diskState =
                null;

            long bytesRead =
                0;

            bool diskOk =
                RunStateFileStore.DebugSaveExists() &&
                RunStateFileStore.TryLoad(
                    savePath,
                    out diskState,
                    out bytesRead) &&
                ValidateBranchMemoryState(
                    diskState,
                    "MEM_NPC_COACHMAN_C01_MESSENGER",
                    out _);

            if (!jsonOk ||
                !diskOk)
            {
                Debug.LogError(
                    $"[UDT3] U5-02 Save RoundTrip 실패 | JSON: {jsonOk} | Disk: {diskOk}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U5-02 Gaius Branch Memory | StableIDs: MEM_NPC_COACHMAN_C01_* | PayloadRoutes: 7/7 | RuntimeBranches: A/B/C/D PASS | MemoryStateMirror: PASS | RelationStateMirror: PASS | FamiliarityUnchanged: 0 | StageUnchanged: 0 | JSONRoundTrip: PASS | DiskSave: PASS | Bytes: {bytesRead} | SaveVersion: {RunState.CurrentSaveVersion}");
        }

        private static bool ValidateSevenPayloadMappings(
            CoreEventDefinition coreEvent)
        {
            bool ok =
                ValidatePayload(
                    coreEvent,
                    "N_C01_A_RESULT_BASIC_SKIPPED",
                    "MEM_NPC_COACHMAN_C01_ARTISAN") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_A_RESULT_BASIC",
                    "MEM_NPC_COACHMAN_C01_ARTISAN") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_A_RESULT_DEEP",
                    "MEM_NPC_COACHMAN_C01_ARTISAN") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_B_RESULT_STYLE_ONLY",
                    "MEM_NPC_COACHMAN_C01_GUARDIAN") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_B_RESULT_BASIC",
                    "MEM_NPC_COACHMAN_C01_GUARDIAN") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_C_RESULT",
                    "MEM_NPC_COACHMAN_C01_TRADER") &&
                ValidatePayload(
                    coreEvent,
                    "N_C01_D_RESULT",
                    "MEM_NPC_COACHMAN_C01_MESSENGER");

            if (!ok)
            {
                Debug.LogError(
                    "[UDT3] U5-02 7개 Completion Payload Branch Memory 매핑이 일치하지 않습니다.");

                return false;
            }

            Debug.Log(
                "[UDT3] U5-02 Payload Mapping PASS | Routes: 7/7 | A=ARTISAN | B=GUARDIAN | C=TRADER | D=MESSENGER");

            return true;
        }

        private static bool ValidatePayload(
            CoreEventDefinition coreEvent,
            string resultNodeId,
            string memoryTagId)
        {
            CoreCompletionPayloadData payload =
                coreEvent.FindCompletionPayload(
                    resultNodeId);

            return payload != null &&
                   payload.NpcMemoryOperationId.Value ==
                       "OP_C01_SET_COACHMAN_BRANCH_MEMORY" &&
                   payload.NpcMemoryNpcId.Value ==
                       CoachmanId &&
                   payload.NpcMemoryTagId.Value ==
                       memoryTagId;
        }

        private static bool AuditADeep(
            CoreEventRunner runner)
        {
            ResetFresh(
                runner);

            if (!EnterResponsibility(
                    runner,
                    "A") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(true) ||
                !runner.AdvanceToNextNode() ||
                !runner.RunState.PlayerState.SetStatValueForDebug(
                    "STAT_CRAFT",
                    16) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !runner.RunState.PlayerState.SetStatValueForDebug(
                    "STAT_CRAFT",
                    28) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(
                    runner))
            {
                return Fail(
                    "A Deep flow",
                    runner);
            }

            return ValidateAndLog(
                runner,
                "A",
                "MEM_NPC_COACHMAN_C01_ARTISAN");
        }

        private static bool AuditBBasic(
            CoreEventRunner runner)
        {
            ResetFresh(
                runner);

            if (!EnterResponsibility(
                    runner,
                    "B") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.RunState.PlayerState.SetStatValueForDebug(
                    "STAT_STAMINA",
                    16) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(
                    runner))
            {
                return Fail(
                    "B Basic flow",
                    runner);
            }

            return ValidateAndLog(
                runner,
                "B",
                "MEM_NPC_COACHMAN_C01_GUARDIAN");
        }

        private static bool AuditC(
            CoreEventRunner runner)
        {
            ResetFresh(
                runner);

            if (!EnterResponsibility(
                    runner,
                    "C") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(
                    runner))
            {
                return Fail(
                    "C flow",
                    runner);
            }

            return ValidateAndLog(
                runner,
                "C",
                "MEM_NPC_COACHMAN_C01_TRADER");
        }

        private static bool AuditD(
            CoreEventRunner runner)
        {
            ResetFresh(
                runner);

            if (!EnterResponsibility(
                    runner,
                    "D") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(
                    runner))
            {
                return Fail(
                    "D flow",
                    runner);
            }

            return ValidateAndLog(
                runner,
                "D",
                "MEM_NPC_COACHMAN_C01_MESSENGER");
        }

        private static bool ValidateAndLog(
            CoreEventRunner runner,
            string branch,
            string expectedTag)
        {
            if (!ValidateBranchMemoryState(
                    runner.RunState,
                    expectedTag,
                    out string reason))
            {
                Debug.LogError(
                    $"[UDT3] U5-02 Runtime Branch Memory FAIL | Branch: {branch} | {reason}");

                return false;
            }

            Debug.Log(
                $"[UDT3] U5-02 Runtime Branch PASS | Branch: {branch} | NPC: {CoachmanId} | Tag: {expectedTag} | MemoryStateTags: 1 | RelationTags: 1 | Familiarity: 0 | Stage: 0");

            return true;
        }

        private static bool ValidateBranchMemoryState(
            RunState state,
            string expectedTag,
            out string reason)
        {
            reason =
                "";

            if (state == null ||
                state.MemoryState == null ||
                state.RelationStates == null)
            {
                reason =
                    "Required state missing";

                return false;
            }

            NPCRelationState coachman =
                state.RelationStates.Find(
                    CoachmanId);

            bool exactlyOneExpected =
                state.MemoryState.GetNpcMemoryTagCount(
                    CoachmanId) ==
                    1 &&
                state.RelationStates.GetNpcMemoryTagCount(
                    CoachmanId) ==
                    1 &&
                state.MemoryState.ContainsNpcMemoryTag(
                    CoachmanId,
                    expectedTag) &&
                state.RelationStates.ContainsNpcMemoryTag(
                    CoachmanId,
                    expectedTag);

            bool noOtherTag =
                true;

            for (int i = 0;
                 i < AllBranchTags.Length;
                 i++)
            {
                string tag =
                    AllBranchTags[i];

                if (tag ==
                    expectedTag)
                {
                    continue;
                }

                if (state.MemoryState.ContainsNpcMemoryTag(
                        CoachmanId,
                        tag) ||
                    state.RelationStates.ContainsNpcMemoryTag(
                        CoachmanId,
                        tag))
                {
                    noOtherTag =
                        false;

                    break;
                }
            }

            bool relationUnchanged =
                coachman != null &&
                coachman.Familiarity ==
                    0 &&
                coachman.Stage ==
                    0;

            bool completionReady =
                state.CurrentNodeId.Value ==
                    "N_C01_COMPLETE" &&
                state.EventStates.IsCompleted(
                    EventId) &&
                state.EventStates.CompletedEventIds.Count ==
                    1 &&
                state.MemoryState.EventMemoryRecords.Count ==
                    1;

            bool ok =
                exactlyOneExpected &&
                noOtherTag &&
                relationUnchanged &&
                completionReady;

            if (!ok)
            {
                reason =
                    $"ExpectedTag={expectedTag}, MemoryCount={state.MemoryState.GetNpcMemoryTagCount(CoachmanId)}, RelationCount={state.RelationStates.GetNpcMemoryTagCount(CoachmanId)}, Familiarity={(coachman == null ? -1 : coachman.Familiarity)}, Stage={(coachman == null ? -1 : coachman.Stage)}, Completed={state.EventStates.CompletedEventIds.Count}";
            }

            return ok;
        }

        private static void ResetFresh(
            CoreEventRunner runner)
        {
            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();
        }

        private static bool EnterResponsibility(
            CoreEventRunner runner,
            string branchId)
        {
            return runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode() &&
                   runner.SelectResponsibilityBranch(
                       branchId);
        }

        private static bool AdvanceResultToComplete(
            CoreEventRunner runner)
        {
            return runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode();
        }

        private static CoreEventRunner FindRunner()
        {
            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null ||
                runner.CoreEvent == null)
            {
                Debug.LogError(
                    "[UDT3] U5-02 CoreEventRunner / RunState / CoreEvent를 찾지 못했습니다.");

                return null;
            }

            return runner;
        }

        private static bool Fail(
            string label,
            CoreEventRunner runner)
        {
            string node =
                runner?.RunState == null
                    ? "<null>"
                    : runner.RunState.CurrentNodeId.Value;

            Debug.LogError(
                $"[UDT3] U5-02 Unexpected Flow Failure | Label: {label} | Node: {node}");

            return false;
        }
    }
}
#endif
