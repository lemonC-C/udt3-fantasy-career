#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class DialoguePresentationDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Verify U3-02 Dialogue Presentation")]
        public static void VerifyDialoguePresentation()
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
                    "[UDT3] U3-02 Minimal UI Controller를 찾지 못했습니다.");

                return;
            }

            if (!ui.TryGetCurrentDialogueState(
                out string dialogueBlockId,
                out string variantId,
                out int lineIndex,
                out int lineCount,
                out string speaker,
                out string text))
            {
                Debug.LogError(
                    "[UDT3] U3-02 현재 Dialogue Presentation을 읽지 못했습니다.");

                return;
            }

            bool ok =
                dialogueBlockId ==
                    "DLG_C01_OPEN_WALK" &&
                string.IsNullOrWhiteSpace(
                    variantId) &&
                lineIndex ==
                    0 &&
                lineCount ==
                    4 &&
                speaker ==
                    "디모데" &&
                text ==
                    "비는 그쳤는데 물은 아직 많네.";

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] U3-02 Dialogue Presentation Payload 불일치 | Block: {dialogueBlockId} | Variant: {variantId} | Line: {lineIndex + 1}/{lineCount} | Speaker: {speaker} | Text: {text}");

                return;
            }

            Debug.Log(
                "[UDT3] AUTO TEST PASS | U3-02 Dialogue Presentation | Block: DLG_C01_OPEN_WALK | Lines: 4 | FirstSpeaker: 디모데 | FirstLine: 비는 그쳤는데 물은 아직 많네.");
        }
    }
}
#endif
