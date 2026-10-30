#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class HalfMonthPlanPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/HalfMonthPlanPlayTest.unity";
        public const string GaiusScenePath = "Assets/_UDT3/Scenes/GaiusFirstVisitPlayTest.unity";
        private const string PendingKey = "UDT3.PlanPlayTest.RestorePending";
        private const string PreviousKey = "UDT3.PlanPlayTest.PreviousStartScene";

        static HalfMonthPlanPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += RestoreAfterCancelledStart;
        }

        [MenuItem("UDT3/Play Tests/반달 활동 계획 테스트 실행")]
        public static void StartPlanTest()
        {
            StartSceneTest(ScenePath);
        }

        [MenuItem("UDT3/Play Tests/가이오 첫 방문 테스트 실행")]
        public static void StartGaiusTest()
        {
            StartSceneTest(GaiusScenePath);
        }

        [MenuItem("UDT3/Play Tests/가이오 첫 방문 테스트 실행", true)]
        private static bool CanStartGaiusTest() => CanStartPlanTest();

        [MenuItem("UDT3/Play Tests/가이오 전체 대화 원고 검토")]
        public static void StartGaiusRehearsal()
        {
            if (!CanStartPlanTest()) return;
            DialogueRehearsalSceneBuilder.EnsureScene();
            StartSceneTest(DialogueRehearsalSceneBuilder.ScenePath);
        }

        [MenuItem("UDT3/Play Tests/가이오 전체 대화 원고 검토", true)]
        private static bool CanStartGaiusRehearsal() => CanStartPlanTest();

        private static void StartSceneTest(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            if (scene == null) throw new System.InvalidOperationException("Plan Play test scene missing.");
            SessionState.SetString(PreviousKey, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(PendingKey, true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("UDT3/Play Tests/반달 활동 계획 테스트 실행", true)]
        private static bool CanStartPlanTest()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(PendingKey, false))
                RestoreStartScene();
        }

        private static void RestoreAfterCancelledStart()
        {
            if (SessionState.GetBool(PendingKey, false) && !EditorApplication.isPlayingOrWillChangePlaymode &&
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
