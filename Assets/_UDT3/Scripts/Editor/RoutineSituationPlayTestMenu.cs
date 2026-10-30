#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    /// <summary>Separate save slot for the explicit situation selection and repeat visits.</summary>
    [InitializeOnLoad]
    public static class RoutineSituationPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/RoutineSituationPlayTest.unity";
        public const string SaveFileName = "routine_situation_slot0.json";
        private const string Pending = "UDT3.RoutineSituationMenu.Pending";
        private const string Previous = "UDT3.RoutineSituationMenu.Previous";
        static RoutineSituationPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += state =>
            { if (state == PlayModeStateChange.EnteredEditMode) Restore(); };
            EditorApplication.update += () =>
            { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating) Restore(); };
        }

        [MenuItem("UDT3/Play Tests/가이오 Stage0 재방문 테스트 실행")]
        public static void StartTest()
        {
            if (!CanStart()) return;
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null) throw new System.InvalidOperationException("13 NPC first-visit test scene is missing.");
            SessionState.SetString(Previous, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Pending, true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("UDT3/Play Tests/가이오 Stage0 재방문 테스트 실행", true)]
        private static bool CanStart() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;

        private static void Restore()
        {
            if (!SessionState.GetBool(Pending, false)) return;
            string path = SessionState.GetString(Previous, "");
            EditorSceneManager.playModeStartScene = path == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            SessionState.EraseBool(Pending); SessionState.EraseString(Previous);
        }
    }
}
#endif
