#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class MemoryCombatFourMenuPlayTestMenu
    {
        public const string ScenePath="Assets/_UDT3/Scenes/MemoryCombatFourMenuPlayTest.unity";
        private const string Key="UDT3.CombatFourMenu.";
        static MemoryCombatFourMenuPlayTestMenu()
        { EditorApplication.playModeStateChanged+=state=> { if(state==PlayModeStateChange.EnteredEditMode)Restore(); }; }
        [MenuItem("UDT3/Play Tests/기억 전투 4메뉴 REVIEW/8장 테스트")]
        public static void StartEight()=>Start(8);
        [MenuItem("UDT3/Play Tests/기억 전투 4메뉴 REVIEW/1장 테스트")]
        public static void StartOne()=>Start(1);
        [MenuItem("UDT3/Play Tests/기억 전투 4메뉴 REVIEW/0장 테스트")]
        public static void StartZero()=>Start(0);
        public static void Start(int count)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
            if(count<0 || count>8)throw new ArgumentOutOfRangeException(nameof(count));
            var scene=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if(scene==null)throw new InvalidOperationException("Four-menu scene missing.");
            SessionState.SetInt(Key+"CardCount",count);
            SessionState.SetString(Key+"Previous",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Key+"Pending",true); EditorSceneManager.playModeStartScene=scene;
            EditorApplication.EnterPlaymode();
        }
        private static void Restore()
        {
            if(!SessionState.GetBool(Key+"Pending",false))return;
            string previous=SessionState.GetString(Key+"Previous","");
            EditorSceneManager.playModeStartScene=previous==""?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
            SessionState.EraseBool(Key+"Pending");SessionState.EraseString(Key+"Previous");SessionState.EraseInt(Key+"CardCount");
        }
    }
}
#endif
