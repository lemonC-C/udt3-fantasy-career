#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class CurrentScenePlayPolicy
    {
        static CurrentScenePlayPolicy() { EditorApplication.update += ClearWhenIdle; EditorApplication.playModeStateChanged += PlayState; }
        static void ClearWhenIdle()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)return;
            EditorApplication.update -= ClearWhenIdle;Reset();
        }
        static void PlayState(PlayModeStateChange state)
        {
            if(Application.isBatchMode)return;
            if(state==PlayModeStateChange.ExitingEditMode)
            {
                var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                if(EditorSceneManager.playModeStartScene==null && active.path.StartsWith(UDT3.UI.FlowSceneController.Folder))
                    EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(active.path);
            }
            if(state==PlayModeStateChange.EnteredEditMode)Reset();
        }
        [MenuItem("UDT3/게임 흐름/현재 열린 씬에서 플레이")]
        public static void Reset()
        {
            if(Application.isBatchMode)return;
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            EditorSettings.enterPlayModeOptionsEnabled=false;
            string previous=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene);
            EditorSceneManager.playModeStartScene=null;
            Directory.CreateDirectory("Tools/SceneUiObjects_20261008");
            File.WriteAllText("Tools/SceneUiObjects_20261008/current-scene-play.json",JsonUtility.ToJson(new Report {previous=previous}));
            if(previous!="")Debug.Log("[UDT3] 고정 플레이 시작 씬 해제: "+previous+". 현재 열린 씬에서 플레이합니다.");
        }
        [System.Serializable] class Report { public string previous;public string policy="CurrentOpenScene"; }
    }
}
#endif
