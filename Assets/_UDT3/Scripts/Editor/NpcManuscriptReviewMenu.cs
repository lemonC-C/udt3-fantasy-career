#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class NpcManuscriptReviewMenu
    {
        public const string ScenePath="Assets/_UDT3/Scenes/NpcManuscriptReview.unity";
        [MenuItem("UDT3/Play Tests/13인 생활대화 승인 원문 확인")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EnsureScene();EditorSceneManager.OpenScene(ScenePath);EditorApplication.isPlaying=true;
        }
        public static void EnsureScene()
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)return;
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var camera=new GameObject("Manuscript Camera").AddComponent<Camera>();
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.14f,.18f,.20f);camera.orthographic=true;
                var reader=new GameObject("NPC Manuscript Reader").AddComponent<NpcManuscriptBrowser>();
                reader.typography=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");reader.typography.Validate();
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new System.InvalidOperationException("Cannot save manuscript scene.");
            }
            finally{EditorSceneManager.CloseScene(scene,true);if(previous.IsValid())SceneManager.SetActiveScene(previous);}
        }
    }
}
#endif
