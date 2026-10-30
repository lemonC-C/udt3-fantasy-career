#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class BranchDialoguePresentationDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Verify U3-04 Branch Dialogue Data")]
        public static void VerifyBranchDialogueData()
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
                    "[UDT3] U3-04 CoreEventRunner / CoreEvent를 찾지 못했습니다.");

                return;
            }

            CoreEventDefinition eventDefinition =
                runner.CoreEvent;

            bool basicDataOk =
                eventDefinition.DialoguePresentationBlocks.Count ==
                    15 &&
                eventDefinition.FindDialoguePresentationBlockForNode(
                    eventDefinition.FindNode("N_C01_B_APPROACH")) !=
                    null &&
                eventDefinition.FindDialoguePresentationBlockForNode(
                    eventDefinition.FindNode("N_C01_C_EXECUTE")) !=
                    null &&
                eventDefinition.FindDialoguePresentationBlockForNode(
                    eventDefinition.FindNode("N_C01_D_RESULT")) !=
                    null &&
                eventDefinition.FindDialoguePresentationBlockForNode(
                    eventDefinition.FindNode("N_C01_RECOVERY_00")) !=
                    null;

            if (!basicDataOk)
            {
                Debug.LogError(
                    "[UDT3] U3-04 Branch Dialogue 기본 데이터 검증 실패");

                return;
            }

            // Resolve C-P using only already existing ActiveCoreEventState fields.
            RunState testState =
                RunState.CreateDebugInitialState(
                    "EV_CORE_C01",
                    "N_C01_C_EXECUTE");

            testState.ActiveCoreEventState.RecordResponsibility(
                new StableId("CHO_C01_RESP_C"));

            testState.ActiveCoreEventState.RecordStyle(
                new StableId("CHO_C01_C_STYLE_P"),
                new StableId("AXIS_JP"),
                new StableId("STYLE_P"));

            bool cResolved =
                DialoguePresentationResolver.TryResolve(
                    eventDefinition,
                    testState,
                    eventDefinition.FindNode("N_C01_C_EXECUTE"),
                    out DialoguePresentationBlock cBlock,
                    out DialoguePresentationVariant cVariant);

            bool cOk =
                cResolved &&
                cBlock.SourceNodeId.Value ==
                    "N_C01_C_EXECUTE" &&
                cVariant.Lines.Count ==
                    2 &&
                cVariant.Lines[1].Text ==
                    "이 정도면 한 번 더 받을 수 있어.";

            bool recoveryResolved =
                DialoguePresentationResolver.TryResolve(
                    eventDefinition,
                    testState,
                    eventDefinition.FindNode("N_C01_RECOVERY_00"),
                    out DialoguePresentationBlock recoveryBlock,
                    out DialoguePresentationVariant recoveryVariant);

            bool recoveryOk =
                recoveryResolved &&
                recoveryBlock.SourceNodeId.Value ==
                    "N_C01_RECOVERY_00" &&
                recoveryVariant.Lines.Count ==
                    4 &&
                recoveryVariant.Lines[3].Text ==
                    "내려갈 짐은 먼저 갔네. 수레는 여기서 기다리고.";

            if (!cOk ||
                !recoveryOk)
            {
                Debug.LogError(
                    $"[UDT3] U3-04 Branch Dialogue Resolver 검증 실패 | C-P: {cOk} | Recovery-C: {recoveryOk}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U3-04 Branch Dialogue Data | DialogueBlocks: 15 | NodeBacked: 10 | C-P Resolve: PASS | Recovery-C Resolve: PASS");
        }
    }
}
#endif
