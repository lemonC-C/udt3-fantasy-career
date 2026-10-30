#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    /// <summary>Separate save slot for the explicit situation selection and repeat visits.</summary>
    [InitializeOnLoad]
    public static class Stage1MicroPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/Stage1MicroPlayTest.unity";
        public const string SaveFileName = "stage1_micro_slot0.json";
        private const string Pending = "UDT3.Stage1MicroMenu.Pending";
        private const string Previous = "UDT3.Stage1MicroMenu.Previous";
        static Stage1MicroPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += state =>
            { if (state == PlayModeStateChange.EnteredEditMode) Restore(); };
            EditorApplication.update += () =>
            { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating) Restore(); };
        }

        [MenuItem("UDT3/Play Tests/가이오 Stage1 짧은 방문 테스트 실행 (별도 상황 설정)")]
        public static void StartTest()
        {
            if (!CanStart()) return;
            // Only a fresh, explicitly labelled test slot receives a synthetic fixture.
            // Existing saves are loaded by the normal host; never reset or promote them here.
            string path=System.IO.Path.Combine(UnityEngine.Application.persistentDataPath,
                UDT3.Runtime.RunStateFileStore.DebugFolderName,SaveFileName);
            if(!System.IO.File.Exists(path) && !System.IO.File.Exists(path+".bak") && !System.IO.File.Exists(path+".tmp"))
            {
                if(!UDT3.Runtime.RunStateFileStore.TrySave(Stage1MicroAudit.NewFixture(),path,out _))
                    throw new System.InvalidOperationException("Stage1 test fixture save failed.");
            }
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null) throw new System.InvalidOperationException("Stage1 routine test scene is missing.");
            SessionState.SetString(Previous, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Pending, true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("UDT3/Play Tests/가이오 Stage1 짧은 방문 테스트 실행 (별도 상황 설정)", true)]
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
