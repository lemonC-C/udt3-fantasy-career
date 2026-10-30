#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class MemoryCombatPlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/MemoryCombatPlayTest.unity";
        private const string Pending="UDT3.MemoryCombatTest.Pending", Previous="UDT3.MemoryCombatTest.Previous";
        static MemoryCombatPlayTestMenu()
        {
            EditorApplication.playModeStateChanged += state =>
            { if(state==PlayModeStateChange.EnteredEditMode)Restore(); };
        }
        [MenuItem("UDT3/Play Tests/기억 전투 T01 테스트 (독립·저장 없음)")]
        public static void StartTest()
        {
            if(!CanStart())return;
            var scene=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if(scene==null)throw new InvalidOperationException("Memory combat test scene is missing.");
            SessionState.SetString(Previous,AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Pending,true);EditorSceneManager.playModeStartScene=scene;
            EditorApplication.EnterPlaymode();
        }
        [MenuItem("UDT3/Play Tests/기억 전투 T01 테스트 (독립·저장 없음)",true)]
        private static bool CanStart()=>!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling;
        private static void Restore()
        {
            if(!SessionState.GetBool(Pending,false))return;
            string prior=SessionState.GetString(Previous,"");
            EditorSceneManager.playModeStartScene=prior==""?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(prior);
            SessionState.EraseBool(Pending);SessionState.EraseString(Previous);
        }
    }
}
#endif
