#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    /// <summary>Separate save slot for the explicit situation selection and repeat visits.</summary>
    [InitializeOnLoad]
    public static class NpcVisitWorkPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/NpcVisitWorkPlayTest.unity";
        public const string SaveFileName = "npc_work_slot0.json";
        private const string Pending = "UDT3.NpcVisitWorkMenu.Pending";
        private const string Previous = "UDT3.NpcVisitWorkMenu.Previous";
        static NpcVisitWorkPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += state =>
            { if (state == PlayModeStateChange.EnteredEditMode) Restore(); };
            EditorApplication.update += () =>
            { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating) Restore(); };
        }

        [MenuItem("UDT3/Play Tests/NPC 업무 도입 테스트 실행 (첫 방문 활동)")]
        public static void StartTest()
        {
            if (!CanStart()) return;
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null) throw new System.InvalidOperationException("13 NPC Stage0 test scene is missing.");
            SessionState.SetString(Previous, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Pending, true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("UDT3/Play Tests/NPC 업무 도입 테스트 실행 (첫 방문 활동)", true)]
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
