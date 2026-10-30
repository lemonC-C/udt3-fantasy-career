#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class FullReleaseAlphaTools
    {
        [MenuItem("UDT3/정식판 알파/새 게임·이어하기 화면 열기")]
        public static void OpenAlpha() => Open(true);
        [MenuItem("UDT3/정식판 알파/데모 화면으로 돌아가기")]
        public static void OpenDemo() => Open(false);
        private static void Open(bool alpha)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,alpha);
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot),OpenSceneMode.Single);
        }
    }
}
#endif
