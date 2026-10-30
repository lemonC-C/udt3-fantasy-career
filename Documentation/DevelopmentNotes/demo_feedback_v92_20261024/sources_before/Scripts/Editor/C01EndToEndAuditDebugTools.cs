#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class C01EndToEndAuditDebugTools
    {
        private const string EventId =
            "EV_CORE_C01";

        private const string WaterwayMemory =
            "MEM_C01_WATERWAY_RESPONSIBILITY";

        private const string NameMemory =
            "MEM_C01_NAME_RECOGNIZED_LOCAL";

        [MenuItem("UDT3/Debug/C01/Auto Audit U4-03 Completion Memory")]
        public static void AutoAuditAllCompletionRoutes()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play를 시작한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.CoreEvent == null)
            {
                Debug.LogError(
                    "[UDT3] U4-02 CoreEventRunner / CoreEvent를 찾지 못했습니다.");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO AUDIT START | U4-03 C01 Completion Memory | Expected: 7/7 COMPLETE + 2 Common Memory Tags");

            if (!AuditAStyleOnly(runner) ||
                !AuditABasic(runner) ||
                !AuditADeep(runner) ||
                !AuditBStyleOnly(runner) ||
                !AuditBBasic(runner) ||
                !AuditC(runner) ||
                !AuditD(runner))
            {
                return;
            }

            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U4-03 C01 Completion Memory | All Routes COMPLETE: 7/7 | WaterwayResponsibility: PASS | NameRecognized: PASS | GlobalMemoryTags: 2 | EventMemoryNotableTags: 2 | EventMemory1x: PASS | CompletedEvents1x: PASS | JobEvidence1x: PASS | Style1x: PASS | Recovery+Name: PASS | GaiusBranchMemory: DEFERRED_TO_U5_STABLE_ID_LOCK | U4 Completion Memory Blockers: 0");
        }

        private static bool AuditAStyleOnly(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "A") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(true) ||
                !runner.AdvanceToNextNode() ||
                !runner.ContinueCurrentStatGate() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("A StyleOnly flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "A StyleOnly",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "STYLE_J",
                "NONE",
                "",
                "N_C01_A_RESULT_BASIC_SKIPPED",
                "RES_C01_A_STYLE_ONLY",
                "");
        }

        private static bool AuditABasic(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "A") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.AdvanceToNextNode() ||
                !runner.RunState.PlayerState.SetStatValueForDebug("STAT_CRAFT", 16) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !runner.ContinueCurrentStatGate() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("A Basic flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "A Basic",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_P",
                "STYLE_P",
                "BASIC",
                "STAT_CRAFT",
                "N_C01_A_RESULT_BASIC",
                "RES_C01_A_BASIC",
                "RES_C01_A_BASIC");
        }

        private static bool AuditADeep(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "A") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(true) ||
                !runner.AdvanceToNextNode() ||
                !runner.RunState.PlayerState.SetStatValueForDebug("STAT_CRAFT", 16) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !runner.RunState.PlayerState.SetStatValueForDebug("STAT_CRAFT", 28) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("A Deep flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "A Deep",
                "CHO_C01_RESP_A",
                "JOB_ARTISAN",
                "CHO_C01_A_STYLE_J",
                "STYLE_J",
                "DEEP",
                "STAT_CRAFT",
                "N_C01_A_RESULT_DEEP",
                "RES_C01_A_DEEP",
                "RES_C01_A_DEEP");
        }

        private static bool AuditBStyleOnly(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "B") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(true) ||
                !runner.ContinueCurrentStatGate() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("B StyleOnly flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "B StyleOnly",
                "CHO_C01_RESP_B",
                "JOB_GUARDIAN",
                "CHO_C01_B_STYLE_S",
                "STYLE_S",
                "NONE",
                "",
                "N_C01_B_RESULT_STYLE_ONLY",
                "RES_C01_B_STYLE_ONLY",
                "");
        }

        private static bool AuditBBasic(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "B") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.RunState.PlayerState.SetStatValueForDebug("STAT_STAMINA", 16) ||
                !runner.TakeCurrentStatGateOption() ||
                !runner.AdvanceToNextNode() ||
                runner.RunState.CurrentNodeId.Value != "N_C01_B_RESULT_BASIC" ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("B Basic flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "B Basic",
                "CHO_C01_RESP_B",
                "JOB_GUARDIAN",
                "CHO_C01_B_STYLE_N",
                "STYLE_N",
                "BASIC",
                "STAT_STAMINA",
                "N_C01_B_RESULT_BASIC",
                "RES_C01_B_BASIC",
                "RES_C01_B_BASIC");
        }

        private static bool AuditC(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "C") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("C flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "C",
                "CHO_C01_RESP_C",
                "JOB_TRADER",
                "CHO_C01_C_STYLE_P",
                "STYLE_P",
                "NONE",
                "",
                "N_C01_C_RESULT",
                "RES_C01_C_BASE",
                "");
        }

        private static bool AuditD(
            CoreEventRunner runner)
        {
            ResetFresh(runner);

            if (!EnterResponsibility(runner, "D") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(false) ||
                !runner.AdvanceToNextNode() ||
                !AdvanceResultToComplete(runner))
            {
                return Fail("D flow", runner);
            }

            return ValidateCompletedRoute(
                runner,
                "D",
                "CHO_C01_RESP_D",
                "JOB_MESSENGER",
                "CHO_C01_D_STYLE_F",
                "STYLE_F",
                "NONE",
                "",
                "N_C01_D_RESULT",
                "RES_C01_D_BASE",
                "");
        }

        private static bool ValidateCompletedRoute(
            CoreEventRunner runner,
            string label,
            string responsibilityChoice,
            string jobId,
            string styleChoice,
            string styleSide,
            string depth,
            string statId,
            string resultNodeId,
            string resultStateId,
            string statVariantId)
        {
            RunState state =
                runner.RunState;

            EventMemoryRecord record =
                state.MemoryState.FindEventMemoryRecord(
                    EventId);

            bool evidenceOk =
                state.ActiveCoreEventState.ChosenResponsibilityId.Value == responsibilityChoice &&
                state.ActiveCoreEventState.PrimaryJobId.Value == jobId &&
                state.ActiveCoreEventState.ChosenStyleChoiceId.Value == styleChoice &&
                state.ActiveCoreEventState.StyleSide.Value == styleSide &&
                state.ActiveCoreEventState.StatDepthReached.Value == depth &&
                state.ActiveCoreEventState.StatIdUsed.Value == statId &&
                state.ActiveCoreEventState.ResultNodeId.Value == resultNodeId &&
                state.JobEvidenceState.PrimarySelections.Count == 1 &&
                state.JobEvidenceState.GetSelectedCount(jobId) == 1 &&
                state.StyleState.Observations.Count == 1 &&
                state.StyleState.GetCount(styleSide) == 1;

            bool completionOk =
                state.CurrentNodeId.Value == "N_C01_COMPLETE" &&
                state.EventStates.IsCompleted(EventId) &&
                state.EventStates.CompletedEventIds.Count == 1 &&
                state.MemoryState.EventMemoryRecords.Count == 1 &&
                state.MemoryState.GlobalTags.Count == 2 &&
                state.MemoryState.ContainsGlobalTag(WaterwayMemory) &&
                state.MemoryState.ContainsGlobalTag(NameMemory) &&
                record != null &&
                record.ResultStateId.Value == resultStateId &&
                record.StatVariantId.Value == statVariantId &&
                record.StatDepthReached.Value == depth &&
                record.StatIdUsed.Value == statId &&
                record.NotableMemoryTags.Count == 2 &&
                ContainsTag(record, WaterwayMemory) &&
                ContainsTag(record, NameMemory);

            if (!evidenceOk ||
                !completionOk)
            {
                Debug.LogError(
                    $"[UDT3] U4-02 Route Validation FAIL | Route: {label} | EvidenceOk: {evidenceOk} | CompletionOk: {completionOk} | Node: {state.CurrentNodeId} | ResultNode: {state.ActiveCoreEventState.ResultNodeId} | EventMemoryRecords: {state.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {state.EventStates.CompletedEventIds.Count}");

                return false;
            }

            Debug.Log(
                $"[UDT3] U4-02 Route PASS | {label} | ResultNode: {resultNodeId} | ResultState: {resultStateId} | StatVariant: {(string.IsNullOrWhiteSpace(statVariantId) ? "NONE" : statVariantId)} | Depth: {depth} | EventMemory:1 | CompletedEvents:1 | JobEvidence:1 | Style:1 | GlobalMemory:2 | EventMemoryTags:2 | Recovery+Name:PASS");

            return true;
        }

        private static bool ContainsTag(
            EventMemoryRecord record,
            string tagId)
        {
            if (record == null ||
                record.NotableMemoryTags == null)
            {
                return false;
            }

            for (int i = 0;
                 i < record.NotableMemoryTags.Count;
                 i++)
            {
                if (record.NotableMemoryTags[i].Value ==
                    tagId)
                {
                    return true;
                }
            }

            return false;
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
                   runner.SelectResponsibilityBranch(branchId);
        }

        private static bool AdvanceResultToComplete(
            CoreEventRunner runner)
        {
            return runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode() &&
                   runner.AdvanceToNextNode();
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
                $"[UDT3] U4-02 Audit Unexpected Failure | Label: {label} | CurrentNode: {node}");

            return false;
        }
    }
}
#endif
