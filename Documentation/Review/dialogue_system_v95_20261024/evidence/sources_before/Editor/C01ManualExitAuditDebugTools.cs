#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>
    /// U4-04 final C01 manual EXIT audit.
    ///
    /// The tool prepares stats only. The player must use the actual Game View
    /// UI from Opening to COMPLETE. Completion and Resume are then verified
    /// without changing the saved state.
    /// </summary>
    public static class C01ManualExitAuditDebugTools
    {
        private const string EventId =
            "EV_CORE_C01";

        private const string WaterwayMemory =
            "MEM_C01_WATERWAY_RESPONSIBILITY";

        private const string NameMemory =
            "MEM_C01_NAME_RECOGNIZED_LOCAL";

        [MenuItem("UDT3/Debug/C01/U4-04 Prepare Manual A Deep Playthrough")]
        public static void PrepareManualADeepPlaythrough()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play한 뒤 준비 메뉴를 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            if (!RunStateFileStore.TryDeleteDebugSave())
            {
                Debug.LogError(
                    "[UDT3] U4-04 준비 실패 | 기존 Debug Save를 삭제하지 못했습니다.");

                return;
            }

            runner.DebugResetRuntimeSessionForResumeTest();

            RunState state =
                runner.RunState;

            if (state == null ||
                state.CurrentNodeId.Value !=
                    "N_C01_OPEN_00" ||
                !state.PlayerState.SetStatValueForDebug(
                    "STAT_CRAFT",
                    28))
            {
                Debug.LogError(
                    "[UDT3] U4-04 준비 실패 | Fresh Opening / Craft28 설정 실패");

                return;
            }

            if (!ValidateFreshState(
                state))
            {
                Debug.LogError(
                    "[UDT3] U4-04 준비 실패 | Fresh Run 상태가 깨끗하지 않습니다.");

                return;
            }

            Debug.Log(
                "[UDT3] MANUAL AUDIT READY | U4-04 | Node: N_C01_OPEN_00 | PlayerName: 테스트 | Craft: 28 | 직접 플레이: Opening → A 물길 → J/P 아무거나 → [재주16] 행동 → [재주28] 행동 → Recovery → Name → COMPLETE");
        }

        [MenuItem("UDT3/Debug/C01/U4-04 Verify Manual Completion Save")]
        public static void VerifyManualCompletionSave()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] COMPLETE 화면이 열린 Play 상태에서 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            if (!ValidateADeepCompletedState(
                runner.RunState,
                out string runtimeReason))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Manual Completion 검증 실패 | Runtime | {runtimeReason}");

                return;
            }

            if (!ValidateCompleteUi(
                out string uiReason))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Manual Completion 검증 실패 | UI | {uiReason}");

                return;
            }

            string path =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.DebugSaveExists() ||
                !RunStateFileStore.TryLoad(
                    path,
                    out RunState diskState,
                    out long bytesRead))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Manual Completion 검증 실패 | 완료 Save 파일을 읽지 못했습니다. | Path: {path}");

                return;
            }

            if (!ValidateADeepCompletedState(
                diskState,
                out string diskReason))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Manual Completion 검증 실패 | Disk Save | {diskReason}");

                return;
            }

            Debug.Log(
                $"[UDT3] MANUAL TEST PASS | U4-04 C01 Full Playthrough | GameView: PASS | Route: A Deep | Result: RES_C01_A_DEEP | EventMemory:1 | CompletedEvents:1 | GlobalMemory:2 | EventMemoryTags:2 | JobEvidence:1 | Style:1 | Completion Disk Save: PASS | Bytes: {bytesRead}");

            Debug.Log(
                "[UDT3] U4-04 NEXT CHECK | 이제 Play를 종료한 뒤 다시 Play하세요. 완료 Save는 삭제하지 마세요. 다음 Play에서 Auto Boot Resume 후 U4-04 Verify Resume After Restart를 실행합니다.");
        }

        [MenuItem("UDT3/Debug/C01/U4-04 Verify Resume After Restart")]
        public static void VerifyResumeAfterRestart()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] 완료 Save를 남긴 채 Bootstrap Scene을 다시 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            if (runner.LastBootMode !=
                CoreEventRunner.BootModeResume)
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Resume 검증 실패 | Expected BootMode: RESUME | Actual: {runner.LastBootMode}");

                return;
            }

            if (!ValidateADeepCompletedState(
                runner.RunState,
                out string runtimeReason))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Resume 검증 실패 | Restored RunState | {runtimeReason}");

                return;
            }

            if (!ValidateCompleteUi(
                out string uiReason))
            {
                Debug.LogError(
                    $"[UDT3] U4-04 Resume 검증 실패 | Restored UI | {uiReason}");

                return;
            }

            bool prerequisiteOk =
                CorePrerequisiteEvaluator.IsEventCompleted(
                    runner.RunState,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    runner.RunState,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] U4-04 Resume 검증 실패 | C02 prerequisite 판독 불일치");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U4-04 Resume After Restart | BootMode: RESUME | Node: N_C01_COMPLETE | Result: RES_C01_A_DEEP | EventMemory:1 | CompletedEvents:1 | GlobalMemory:2 | EventMemoryTags:2 | JobEvidence:1 | Style:1 | NoDuplicateEvidence: PASS | C02Prerequisite: PASS");

            Debug.Log(
                "[UDT3] U4 EXIT AUDIT READY FOR OWNER CONFIRMATION | C01 실제 처음→끝 플레이 + 완료 Disk Save + 재실행 Resume까지 기술 검증 완료");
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
                    "[UDT3] U4-04 CoreEventRunner / RunState / CoreEvent를 찾지 못했습니다.");

                return null;
            }

            return runner;
        }

        private static bool ValidateFreshState(
            RunState state)
        {
            return state != null &&
                   state.CurrentEventId.Value ==
                       EventId &&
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
                       0 &&
                   state.PlayerState.PlayerName ==
                       "테스트" &&
                   state.PlayerState.TryGetStatValue(
                       "STAT_CRAFT",
                       out int craft) &&
                   craft ==
                       28;
        }

        private static bool ValidateADeepCompletedState(
            RunState state,
            out string reason)
        {
            reason = "";

            if (state == null ||
                state.ActiveCoreEventState == null)
            {
                reason =
                    "RunState / ActiveCoreEventState null";

                return false;
            }

            EventMemoryRecord record =
                state.MemoryState.FindEventMemoryRecord(
                    EventId);

            string styleSide =
                state.ActiveCoreEventState.StyleSide.Value;

            bool styleSideOk =
                styleSide ==
                    "STYLE_J" ||
                styleSide ==
                    "STYLE_P";

            bool ok =
                state.SaveVersion ==
                    RunState.CurrentSaveVersion &&
                state.CurrentEventId.Value ==
                    EventId &&
                state.CurrentNodeId.Value ==
                    "N_C01_COMPLETE" &&
                state.ActiveCoreEventState.ChosenResponsibilityId.Value ==
                    "CHO_C01_RESP_A" &&
                state.ActiveCoreEventState.PrimaryJobId.Value ==
                    "JOB_ARTISAN" &&
                styleSideOk &&
                state.ActiveCoreEventState.StatDepthReached.Value ==
                    "DEEP" &&
                state.ActiveCoreEventState.StatIdUsed.Value ==
                    "STAT_CRAFT" &&
                state.ActiveCoreEventState.ResultNodeId.Value ==
                    "N_C01_A_RESULT_DEEP" &&
                state.EventStates.CompletedEventIds.Count ==
                    1 &&
                state.EventStates.IsCompleted(
                    EventId) &&
                state.MemoryState.GlobalTags.Count ==
                    2 &&
                state.MemoryState.ContainsGlobalTag(
                    WaterwayMemory) &&
                state.MemoryState.ContainsGlobalTag(
                    NameMemory) &&
                state.MemoryState.EventMemoryRecords.Count ==
                    1 &&
                record != null &&
                record.ResultStateId.Value ==
                    "RES_C01_A_DEEP" &&
                record.StatVariantId.Value ==
                    "RES_C01_A_DEEP" &&
                record.StatDepthReached.Value ==
                    "DEEP" &&
                record.StatIdUsed.Value ==
                    "STAT_CRAFT" &&
                record.NotableMemoryTags.Count ==
                    2 &&
                ContainsTag(
                    record,
                    WaterwayMemory) &&
                ContainsTag(
                    record,
                    NameMemory) &&
                state.JobEvidenceState.PrimarySelections.Count ==
                    1 &&
                state.JobEvidenceState.GetSelectedCount(
                    "JOB_ARTISAN") ==
                    1 &&
                state.StyleState.Observations.Count ==
                    1 &&
                state.StyleState.GetCount(
                    styleSide) ==
                    1 &&
                state.PlayerState.PlayerName ==
                    "테스트";

            if (!ok)
            {
                reason =
                    $"Node={state.CurrentNodeId}, Resp={state.ActiveCoreEventState.ChosenResponsibilityId}, Job={state.ActiveCoreEventState.PrimaryJobId}, Style={styleSide}, Depth={state.ActiveCoreEventState.StatDepthReached}, ResultNode={state.ActiveCoreEventState.ResultNodeId}, GlobalTags={state.MemoryState.GlobalTags.Count}, EventMemory={state.MemoryState.EventMemoryRecords.Count}, Completed={state.EventStates.CompletedEventIds.Count}, JobEvidence={state.JobEvidenceState.PrimarySelections.Count}, StyleObs={state.StyleState.Observations.Count}";
            }

            return ok;
        }

        private static bool ValidateCompleteUi(
            out string reason)
        {
            reason = "";

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            if (ui == null)
            {
                reason =
                    "CoreEventMinimalUiController not found";

                return false;
            }

            if (!ui.TryGetCurrentUiState(
                    out string nodeId,
                    out string nodeType,
                    out int actionCount))
            {
                reason =
                    "TryGetCurrentUiState false";

                return false;
            }

            bool ok =
                nodeId ==
                    "N_C01_COMPLETE" &&
                nodeType ==
                    "COMPLETE" &&
                actionCount ==
                    0;

            if (!ok)
            {
                reason =
                    $"Node={nodeId}, Type={nodeType}, Actions={actionCount}";
            }

            return ok;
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
    }
}
#endif
