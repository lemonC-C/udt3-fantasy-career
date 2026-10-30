#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class StatActionResultPresentationDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Verify U3-05 Stat Action Result Data")]
        public static void VerifyStatActionResultData()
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
                    "[UDT3] U3-05 CoreEventRunner / CoreEvent를 찾지 못했습니다.");

                return;
            }

            CoreEventDefinition eventDefinition =
                runner.CoreEvent;

            bool aBasic =
                HasLine(
                    eventDefinition,
                    "N_C01_A_BASIC_ACTION",
                    "좋아. 수문 쪽은 안 상했네.");

            bool aDeep =
                HasLine(
                    eventDefinition,
                    "N_C01_A_DEEP_ACTION",
                    "응. 이 정도면 내일 다시 볼 때도 편하겠어.");

            bool aSkipped =
                HasPresentation(
                    eventDefinition,
                    "N_C01_A_RESULT_BASIC_SKIPPED");

            bool aBasicResult =
                HasPresentation(
                    eventDefinition,
                    "N_C01_A_RESULT_BASIC");

            bool aDeepResult =
                HasPresentation(
                    eventDefinition,
                    "N_C01_A_RESULT_DEEP");

            bool bBasic =
                HasLine(
                    eventDefinition,
                    "N_C01_B_BASIC_ACTION",
                    "됐다. 이제 여기선 빠져나오자.");

            bool bStyleOnly =
                HasPresentation(
                    eventDefinition,
                    "N_C01_B_RESULT_STYLE_ONLY");

            CoreNode bAction =
                eventDefinition.FindNode(
                    "N_C01_B_BASIC_ACTION");

            bool bUnresolvedProtected =
                bAction != null &&
                string.IsNullOrWhiteSpace(
                    bAction.NextNodeId.Value);

            if (!aBasic ||
                !aDeep ||
                !aSkipped ||
                !aBasicResult ||
                !aDeepResult ||
                !bBasic ||
                !bStyleOnly ||
                !bUnresolvedProtected)
            {
                Debug.LogError(
                    $"[UDT3] U3-05 검증 실패 | A Basic: {aBasic} | A Deep: {aDeep} | A SkipResult: {aSkipped} | A BasicResult: {aBasicResult} | A DeepResult: {aDeepResult} | B Basic: {bBasic} | B StyleOnly: {bStyleOnly} | B Success Result Protected: {bUnresolvedProtected}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U3-05 Stat Action Result Data | A Basic+Deep+3 Results: PASS | B Basic+StyleOnly: PASS | B Success Result ID: UNRESOLVED_PROTECTED");
        }

        private static bool HasPresentation(
            CoreEventDefinition eventDefinition,
            string nodeId)
        {
            CoreNode node =
                eventDefinition.FindNode(
                    nodeId);

            DialoguePresentationBlock block =
                eventDefinition.FindDialoguePresentationBlockForNode(
                    node);

            return block != null &&
                   block.Variants.Count > 0 &&
                   block.Variants[0].Lines.Count > 0;
        }

        private static bool HasLine(
            CoreEventDefinition eventDefinition,
            string nodeId,
            string expectedLine)
        {
            CoreNode node =
                eventDefinition.FindNode(
                    nodeId);

            DialoguePresentationBlock block =
                eventDefinition.FindDialoguePresentationBlockForNode(
                    node);

            if (block == null ||
                block.Variants.Count == 0)
            {
                return false;
            }

            var lines =
                block.Variants[0].Lines;

            for (int i = 0;
                 i < lines.Count;
                 i++)
            {
                if (lines[i].Text ==
                    expectedLine)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
#endif
