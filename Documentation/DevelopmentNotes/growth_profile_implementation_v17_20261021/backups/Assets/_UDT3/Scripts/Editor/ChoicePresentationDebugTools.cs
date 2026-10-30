#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class ChoicePresentationDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Verify U3-03 Choice Presentation Text")]
        public static void VerifyChoicePresentationText()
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
                    "[UDT3] U3-03 CoreEventRunner / CoreEvent를 찾지 못했습니다.");

                return;
            }

            bool ok =
                runner.CoreEvent.PresentationTexts.Count == 15 &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_RESP_A") ==
                    "물길을 되살린다." &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_RESP_D") ==
                    "위험한 길의 소식을 이어준다." &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_A_STYLE_J") ==
                    "먼저 풀 순서를 정하고 하나씩 하자." &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_B_STYLE_N") ==
                    "이어진 물자국을 따라 막자." &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_C_STYLE_P") ==
                    "한 묶음씩 옮기며 흐름을 맞추자." &&
                runner.CoreEvent.FindPresentationText(
                    "CHO_C01_D_STYLE_F") ==
                    "어디로 가는지부터 먼저 묻는다." &&
                runner.CoreEvent.FindPresentationText(
                    "GATE_C01_A_CRAFT_BASIC") ==
                    "[재주 16] 걸린 힘을 풀어서 빼낼 수 있을 것 같다." &&
                runner.CoreEvent.FindPresentationText(
                    "GATE_C01_A_CRAFT_DEEP") ==
                    "[재주 28] 수문이 다시 부드럽게 움직이도록 맞춰둘 수 있겠다." &&
                runner.CoreEvent.FindPresentationText(
                    "GATE_C01_B_STAMINA_BASIC") ==
                    "[체력 16] 큰 들돌을 옮겨 약해진 밑부분까지 받쳐둘 수 있겠다.";

            if (!ok)
            {
                Debug.LogError(
                    "[UDT3] U3-03 Choice Presentation Text 검증 실패");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U3-03 Choice Presentation Text | Responsibility: 4 | Style: 8 | StatGate: 3 | Total: 15");
        }
    }
}
#endif
