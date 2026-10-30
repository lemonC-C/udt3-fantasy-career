#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class CoreEventMinimalUiDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Verify Minimal UI Binding")]
        public static void VerifyMinimalUiBinding()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play를 시작한 뒤 실행하세요.");

                return;
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            if (ui == null)
            {
                Debug.LogError(
                    "[UDT3] U3-01 Minimal UI Controller를 찾지 못했습니다.");

                return;
            }

            if (!ui.TryGetCurrentUiState(
                out string nodeId,
                out string nodeType,
                out int actionCount))
            {
                Debug.LogError(
                    "[UDT3] U3-01 Minimal UI가 현재 Runner 상태를 읽지 못했습니다.");

                return;
            }

            if (string.IsNullOrWhiteSpace(nodeId) ||
                string.IsNullOrWhiteSpace(nodeType))
            {
                Debug.LogError(
                    $"[UDT3] U3-01 Minimal UI State 불일치 | Node: {nodeId} | Type: {nodeType}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U3-01 Minimal UI Binding | Node: {nodeId} | Type: {nodeType} | VisibleActions: {actionCount}");
        }
    }
}
#endif
