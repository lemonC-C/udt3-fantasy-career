#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
namespace UDT3.EditorTools {
    public static class DialogueAdvanceAudioEditor {
        [MenuItem("UDT3/오디오/대화 다음 효과음 설정")]
        public static void SelectSettings() {
            var asset=Resources.Load<UDT3.UI.DialogueAdvanceAudio>("DialogueAdvanceAudio");
            Selection.activeObject=asset;EditorGUIUtility.PingObject(asset);
        }
    }
}
#endif
