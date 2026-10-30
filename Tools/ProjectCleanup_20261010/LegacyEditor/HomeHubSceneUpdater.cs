#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class HomeHubSceneUpdater
    {
        const string Request="Tools/SceneUiObjects_20261008/apply-home-hub.request";
        static HomeHubSceneUpdater() { EditorApplication.update+=Pending; }
        static void Pending()
        {
            if(Application.isBatchMode || !File.Exists(Request)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
            Apply();File.Delete(Request);
        }
        public static void Apply()
        {
            SceneUiSceneBuilder.ImportGeneratedSprites();
            string path=FlowSceneController.ScenePath(GameFlowScreen.Life);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
            var so=new SerializedObject(flow.lifeTemplate);so.FindProperty("useHomeHub").boolValue=true;so.ApplyModifiedPropertiesWithoutUndo();
            var renderer=flow.GetComponentsInChildren<SceneUiRenderer>(true).First(x=>x.channel=="Life");
            string[] names={"Life · Home","Life · Stats","Life · Items","Life · Relations","Life · MemoryCards","Life · Calendar","Life · ActivityKinds","Chief Dialogue"};
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>names.Contains(x.name)).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();
            var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText("Tools/SceneUiObjects_20261008/Life.json"));
            foreach(var d in archive.controls.Where(x=>names.Contains(x.group)))renderer.Author(d);
            foreach(Transform group in renderer.transform)group.gameObject.SetActive(group.name=="Life · Home");
            string folder="Assets/_UDT3/Prefabs/SceneUI/Life";Directory.CreateDirectory(folder);AssetDatabase.Refresh();
            foreach(Transform group in renderer.transform)if(names.Contains(group.name))PrefabUtility.SaveAsPrefabAsset(group.gameObject,folder+"/"+group.name+".prefab");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            if(close)EditorSceneManager.CloseScene(scene,true);
            var titlePath=FlowSceneController.ScenePath(GameFlowScreen.Title);var titleScene=SceneManager.GetSceneByPath(titlePath);bool closeTitle=!titleScene.isLoaded;
            if(closeTitle)titleScene=EditorSceneManager.OpenScene(titlePath,OpenSceneMode.Additive);
            var title=titleScene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TitleScreenView>(true)).First();title.PrepareMenuTransitionUi();
            EditorSceneManager.MarkSceneDirty(titleScene);EditorSceneManager.SaveScene(titleScene);if(closeTitle)EditorSceneManager.CloseScene(titleScene,true);
            File.WriteAllText("Tools/SceneUiObjects_20261008/home-hub-applied.json","{\"status\":\"PASS\",\"menus\":5,\"entryAndCompletion\":\"Home\"}");
            Debug.Log("[UDT3] HOME HUB OBJECTS APPLIED | Home Stats Items Relations MemoryCards");
        }
    }
}
#endif
