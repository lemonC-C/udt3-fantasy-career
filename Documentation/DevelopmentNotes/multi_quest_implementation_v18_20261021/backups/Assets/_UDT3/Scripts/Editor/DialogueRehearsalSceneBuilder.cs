#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class DialogueRehearsalSceneBuilder
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/GaiusDialogueRehearsal.unity";
        public static void EnsureScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null) return;
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var camera=new GameObject("Rehearsal Camera").AddComponent<Camera>();
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.16f,.18f);
                camera.orthographic=true;
                var ui=new GameObject("Dialogue Rehearsal").AddComponent<DialogueRehearsalPlayTest>();
                ui.typography=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                ui.typography.Validate();
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new System.InvalidOperationException("Could not save rehearsal scene.");
            }
            finally {EditorSceneManager.CloseScene(scene,true);if(previous.IsValid())SceneManager.SetActiveScene(previous);}
        }
    }
}
#endif
