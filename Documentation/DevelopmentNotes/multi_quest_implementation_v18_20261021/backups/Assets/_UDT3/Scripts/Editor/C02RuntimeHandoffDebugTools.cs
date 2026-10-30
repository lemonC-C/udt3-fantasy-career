#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class C02RuntimeHandoffDebugTools
    {
        [MenuItem("UDT3/Debug/C02/C02-02 Auto Test C01 Complete → C02 Handoff")]
        public static void AutoTestC01ToC02Handoff()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] C02-02 Runner / RunState를 찾지 못했습니다.");

                return;
            }

            if (runner.EventCatalog == null ||
                runner.EventCatalog.FindEvent(
                    "EV_CORE_C01") == null ||
                runner.EventCatalog.FindEvent(
                    "EV_CORE_C02") == null)
            {
                Debug.LogError(
                    "[UDT3] C02-02 Event Catalog가 준비되지 않았습니다.");

                return;
            }

            // Force a clean C01 start using the catalog, without depending on
            // any previously persisted C01/C02 debug save.
            RunStateFileStore.TryDeleteDebugSave();

            if (!runner.TryActivateEventDefinition(
                    "EV_CORE_C01",
                    out string activateC01Reason))
            {
                Debug.LogError(
                    $"[UDT3] C02-02 C01 activation FAIL | {activateC01Reason}");

                return;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            if (runner.RunState.CurrentEventId.Value !=
                    "EV_CORE_C01" ||
                runner.RunState.CurrentNodeId.Value !=
                    "N_C01_OPEN_00")
            {
                Debug.LogError(
                    "[UDT3] C02-02 Fresh C01 준비 실패");

                return;
            }

            if (!CompleteC01ADeep(
                    runner))
            {
                return;
            }

            RunState c01Completed =
                runner.RunState;

            bool c01Ready =
                c01Completed.CurrentNodeId.Value ==
                    "N_C01_COMPLETE" &&
                c01Completed.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !c01Completed.EventStates.IsCompleted(
                    "EV_CORE_C02") &&
                c01Completed.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                c01Completed.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                c01Completed.StyleState.Observations.Count ==
                    1;

            if (!c01Ready)
            {
                Debug.LogError(
                    "[UDT3] C02-02 C01 완료 준비 상태 불일치");

                return;
            }

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    c01Completed,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    c01Completed,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] C02-02 Prerequisite FAIL | C01 completed / C02 not completed 필요");

                return;
            }

            int globalTagsBefore =
                c01Completed.MemoryState.GlobalTags.Count;

            int eventMemoryBefore =
                c01Completed.MemoryState.EventMemoryRecords.Count;

            int jobBefore =
                c01Completed.JobEvidenceState.PrimarySelections.Count;

            int styleBefore =
                c01Completed.StyleState.Observations.Count;

            int relationCountBefore =
                c01Completed.RelationStates.NpcRelations.Count;

            int coachmanMemoryBefore =
                c01Completed.RelationStates.GetNpcMemoryTagCount(
                    "NPC_COACHMAN");

            if (!runner.TryBeginCoreEvent(
                    "EV_CORE_C02",
                    out string handoffReason))
            {
                Debug.LogError(
                    $"[UDT3] C02-02 Runtime Handoff FAIL | {handoffReason}");

                return;
            }

            RunState c02State =
                runner.RunState;

            bool activeReset =
                c02State.ActiveCoreEventState != null &&
                c02State.ActiveCoreEventState.EventId.Value ==
                    "EV_CORE_C02" &&
                string.IsNullOrWhiteSpace(
                    c02State.ActiveCoreEventState.ChosenResponsibilityId.Value) &&
                string.IsNullOrWhiteSpace(
                    c02State.ActiveCoreEventState.PrimaryJobId.Value) &&
                string.IsNullOrWhiteSpace(
                    c02State.ActiveCoreEventState.ChosenStyleChoiceId.Value) &&
                c02State.ActiveCoreEventState.StatDepthReached.Value ==
                    "NONE" &&
                string.IsNullOrWhiteSpace(
                    c02State.ActiveCoreEventState.ResultNodeId.Value);

            bool preserved =
                c02State.CurrentEventId.Value ==
                    "EV_CORE_C02" &&
                c02State.CurrentNodeId.Value ==
                    "N_C02_OPEN_00" &&
                runner.CoreEvent.EventId.Value ==
                    "EV_CORE_C02" &&
                c02State.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !c02State.EventStates.IsCompleted(
                    "EV_CORE_C02") &&
                c02State.MemoryState.GlobalTags.Count ==
                    globalTagsBefore &&
                c02State.MemoryState.EventMemoryRecords.Count ==
                    eventMemoryBefore &&
                c02State.JobEvidenceState.PrimarySelections.Count ==
                    jobBefore &&
                c02State.StyleState.Observations.Count ==
                    styleBefore &&
                c02State.RelationStates.NpcRelations.Count ==
                    relationCountBefore &&
                c02State.RelationStates.GetNpcMemoryTagCount(
                    "NPC_COACHMAN") ==
                    coachmanMemoryBefore;

            if (!activeReset ||
                !preserved)
            {
                Debug.LogError(
                    $"[UDT3] C02-02 Handoff State Guard FAIL | ActiveReset: {activeReset} | Preserved: {preserved}");

                return;
            }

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
                diskState != null &&
                diskState.CurrentEventId.Value ==
                    "EV_CORE_C02" &&
                diskState.CurrentNodeId.Value ==
                    "N_C02_OPEN_00" &&
                diskState.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !diskState.EventStates.IsCompleted(
                    "EV_CORE_C02") &&
                diskState.MemoryState.EventMemoryRecords.Count ==
                    eventMemoryBefore &&
                diskState.JobEvidenceState.PrimarySelections.Count ==
                    jobBefore &&
                diskState.StyleState.Observations.Count ==
                    styleBefore;

            if (!diskOk)
            {
                Debug.LogError(
                    "[UDT3] C02-02 EVENT_HANDOFF Disk Save 검증 실패");

                return;
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            bool uiOk =
                ui != null &&
                ui.TryGetCurrentUiState(
                    out string nodeId,
                    out string nodeType,
                    out int actionCount) &&
                nodeId ==
                    "N_C02_OPEN_00" &&
                nodeType ==
                    "SCENE" &&
                actionCount ==
                    1 &&
                runner.CoreEvent.DisplayName ==
                    "내 이름을 걸고";

            if (!uiOk)
            {
                Debug.LogError(
                    "[UDT3] C02-02 GameView Opening Binding FAIL");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | C02-02 C01→C02 Runtime Handoff | Catalog: C01+C02 PASS | C01CompletedPreserved: PASS | C01EventMemoryPreserved: {eventMemoryBefore} | JobEvidencePreserved: {jobBefore} | StyleEvidencePreserved: {styleBefore} | RelationStatePreserved: PASS | C02ActiveProgressReset: PASS | CurrentEvent: EV_CORE_C02 | Node: N_C02_OPEN_00 | EVENT_HANDOFF DiskSave: PASS | GameView C02 Opening: PASS | Bytes: {bytesRead} | SaveVersion: {RunState.CurrentSaveVersion}");

            Debug.Log(
                "[UDT3] C02-02 NEXT CHECK | 완료 Save를 삭제하지 말고 Play 종료 → 다시 Play → UDT3/Debug/C02/C02-02 Verify C02 Resume After Restart 실행");
        }

        [MenuItem("UDT3/Debug/C02/C02-02 Verify C02 Resume After Restart")]
        public static void VerifyC02ResumeAfterRestart()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] C02 Handoff Save를 남긴 채 Bootstrap을 다시 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] C02-02 Resume Runner / RunState를 찾지 못했습니다.");

                return;
            }

            RunState state =
                runner.RunState;

            bool ok =
                runner.LastBootMode ==
                    CoreEventRunner.BootModeResume &&
                runner.CoreEvent != null &&
                runner.CoreEvent.EventId.Value ==
                    "EV_CORE_C02" &&
                state.CurrentEventId.Value ==
                    "EV_CORE_C02" &&
                state.CurrentNodeId.Value ==
                    "N_C02_OPEN_00" &&
                state.ActiveCoreEventState.EventId.Value ==
                    "EV_CORE_C02" &&
                state.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                !state.EventStates.IsCompleted(
                    "EV_CORE_C02") &&
                state.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                state.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                state.StyleState.Observations.Count ==
                    1;

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] C02-02 Resume After Restart FAIL | BootMode: {runner.LastBootMode} | Definition: {runner.CoreEvent?.EventId} | StateEvent: {state.CurrentEventId} | Node: {state.CurrentNodeId}");

                return;
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            bool uiOk =
                ui != null &&
                ui.TryGetCurrentUiState(
                    out string nodeId,
                    out string nodeType,
                    out int actionCount) &&
                nodeId ==
                    "N_C02_OPEN_00" &&
                nodeType ==
                    "SCENE" &&
                actionCount ==
                    1;

            if (!uiOk)
            {
                Debug.LogError(
                    "[UDT3] C02-02 Resume GameView Binding FAIL");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | C02-02 Resume After Restart | BootMode: RESUME | CatalogResolved: EV_CORE_C02 | Node: N_C02_OPEN_00 | C01Completed: True | C02Completed: False | PreservedEventMemory: 1 | PreservedJobEvidence: 1 | PreservedStyleEvidence: 1 | ActiveC02Progress: CLEAN | GameView: PASS | NodeOperationsReapplied: False | SaveVersion: {RunState.CurrentSaveVersion}");
        }

        private static bool CompleteC01ADeep(
            CoreEventRunner runner)
        {
            if (!runner.AdvanceToNextNode() ||
                !runner.AdvanceToNextNode() ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectResponsibilityBranch(
                    "A") ||
                !runner.AdvanceToNextNode() ||
                !runner.SelectStyleOption(
                    true) ||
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
                !runner.AdvanceToNextNode() ||
                !runner.AdvanceToNextNode() ||
                !runner.AdvanceToNextNode())
            {
                Debug.LogError(
                    $"[UDT3] C02-02 C01 A Deep 완료 흐름 실패 | Node: {runner.RunState.CurrentNodeId}");

                return false;
            }

            bool ok =
                runner.RunState.CurrentNodeId.Value ==
                    "N_C01_COMPLETE" &&
                runner.RunState.EventStates.IsCompleted(
                    "EV_CORE_C01") &&
                runner.RunState.MemoryState.FindEventMemoryRecord(
                    "EV_CORE_C01") !=
                    null;

            if (!ok)
            {
                Debug.LogError(
                    "[UDT3] C02-02 C01 Completion Transaction 확인 실패");

                return false;
            }

            return true;
        }
    }
}
#endif
