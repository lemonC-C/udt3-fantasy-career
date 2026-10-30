#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class LifeCalendarPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/CalendarPlayTest.unity";
        private const string PendingKey = "UDT3.CalendarPlayTest.RestorePending";
        private const string PreviousKey = "UDT3.CalendarPlayTest.PreviousStartScene";

        static LifeCalendarPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += RestoreAfterCancelledStart;
        }

        [MenuItem("UDT3/Play Tests/시간 흐름 테스트 실행")]
        public static void StartCalendarTest()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null) throw new System.InvalidOperationException("Calendar test scene missing.");
            SessionState.SetString(PreviousKey,
                AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(PendingKey, true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("UDT3/Play Tests/시간 흐름 테스트 실행", true)]
        private static bool CanStartCalendarTest()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(PendingKey, false))
                return;
            RestoreStartScene();
        }

        private static void RestoreAfterCancelledStart()
        {
            if (SessionState.GetBool(PendingKey, false) &&
                !EditorApplication.isPlayingOrWillChangePlaymode &&
                !EditorApplication.isCompiling && !EditorApplication.isUpdating)
                RestoreStartScene();
        }

        private static void RestoreStartScene()
        {
            string previousPath = SessionState.GetString(PreviousKey, "");
            EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(previousPath)
                ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(previousPath);
            SessionState.EraseBool(PendingKey);
            SessionState.EraseString(PreviousKey);
        }
    }
}
#endif
