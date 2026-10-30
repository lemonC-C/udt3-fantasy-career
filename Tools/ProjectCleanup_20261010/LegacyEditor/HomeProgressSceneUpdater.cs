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
    [InitializeOnLoad] public static class HomeProgressSceneUpdater
    {
        const string Folder="Tools/SceneUiObjects_20261008";
        static HomeProgressSceneUpdater() { EditorApplication.update+=Pending; }
        static void Pending()
        {
            string path=Folder+"/apply-home-progress-v1.request";
            if(Application.isBatchMode || !File.Exists(path) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            Apply();File.Delete(path);
        }
        public static void Apply()
        {
            SceneUiSceneBuilder.ImportGeneratedSprites();
            string path=FlowSceneController.ScenePath(GameFlowScreen.Life);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
            var renderer=flow.GetComponentsInChildren<SceneUiRenderer>(true).First(x=>x.channel=="Life");
            string[] names={"Life · Stats","Life · Relations"};
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>names.Contains(x.name)).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));
            string[] stats={"체력","지식","기민","재주","관찰","공감","리더십","창의","직관"};
            foreach(var d in archive.controls.Where(x=>names.Contains(x.group)))
            {
                var node=renderer.Author(d);int index=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));
                if(d.key.Contains("DrawHomeStats/Panel/") && index/2<stats.Length)node.name=stats[index/2]+(index%2==0 ? " · 경험치 배경" : " · 경험치 채움");
                if(d.key.Contains("DrawHomeRelations/Image/") && index/6<flow.npcMedia.entries.Count)node.name=flow.npcMedia.entries[index/6].displayName+(index%6==0 ? " · 초상화" : " · 신뢰 별 "+(index%6));
            }
            string prefabFolder="Assets/_UDT3/Prefabs/SceneUI/Life";Directory.CreateDirectory(prefabFolder);AssetDatabase.Refresh();
            foreach(Transform group in renderer.transform)if(names.Contains(group.name)) { group.gameObject.SetActive(false);PrefabUtility.SaveAsPrefabAsset(group.gameObject,prefabFolder+"/"+group.name+".prefab"); }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);
            File.WriteAllText(Folder+"/stats-relations-applied.json","{\"status\":\"PASS\",\"groups\":[\"Life · Stats\",\"Life · Relations\"]}");Debug.Log("[UDT3] STATS RELATIONS OBJECTS APPLIED");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated();Apply(); }
    }
}
#endif
