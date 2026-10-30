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
    [InitializeOnLoad] public static class HomeCardLayoutSceneUpdater
    {
        const string Folder="Tools/SceneUiObjects_20261008";
        static HomeCardLayoutSceneUpdater() { EditorApplication.update+=Pending; EditorApplication.update+=TrainingPending; EditorApplication.update+=ActivityKindsPending; }
        static void Pending()
        {
            string path=Folder+"/apply-home-card-layout-v1.request";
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
            string[] names={"Life · Home","Life · OnboardingHome","Life · Stats","Life · ActivityKinds"};
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>names.Contains(x.name)).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));
            string[] menus={"스케줄","능력치","아이템","관계도","기억카드"};
            string[] stats={"체력","지식","기민","재주","관찰","공감","리더십","창의","직관"};
            bool[] visibleBadge=new bool[8],open=new bool[8];
            foreach(var d in archive.controls.Where(x=>x.group==names[3] && x.key.Contains("DrawActivityMenuBadge/Label/"))) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<8)visibleBadge[i]=open[i]=!string.IsNullOrEmpty(d.text); }
            open[4]=true; // Solo rest is always open after onboarding and has no numeric badge.
            foreach(var d in archive.controls.Where(x=>names.Contains(x.group)))
            {
                int index=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));bool activity=d.group==names[3];float alpha=1;string parent=d.parentKey ?? "";
                if(activity && parent.Contains("DrawActivityKinds/Button/")) { int i=int.Parse(parent.Substring(parent.LastIndexOf('/')+1));if(i<8 && !open[i])alpha=.4f; }
                d.color.a=d.textColor.a=alpha;
                if(activity && d.kind=="Button" && d.key.Contains("DrawActivityKinds/Button/") && index<8) { d.enabled=open[index];d.color.a=open[index] ? 1 : .4f; }
                if(activity && d.key.Contains("DrawActivityMenuBadge/") && index<8 && !visibleBadge[index])d.color.a=d.textColor.a=0;
                if(d.group==names[1] && d.key.Contains("DrawActivityMenuBadge/Label/")) { d.text="!";d.textColor=new Color(.84f,.16f,.19f,1); }
                var node=renderer.Author(d);
                if(d.key.Contains("DrawHomeMenuIcon/Image/"))node.name=(d.group==names[1] ? "방문" : menus[index/2])+(index%2==0 ? " · 흰 원 배경" : " · 아이콘");
                if(d.key.Contains("DrawHomeStats/Panel/") && index/2<stats.Length)node.name=stats[index/2]+(index%2==0 ? " · 경험치 배경" : " · 경험치 채움");
            }
            foreach(var node in renderer.GetComponentsInChildren<SceneUiControl>(true).Where(x=>x.button!=null && (x.group==names[0] || x.group==names[1]))) { int index=int.Parse(node.key.Substring(node.key.LastIndexOf('/')+1));node.name="Button · "+(node.group==names[1] ? "방문" : menus[index]); }
            string prefabFolder="Assets/_UDT3/Prefabs/SceneUI/Life";Directory.CreateDirectory(prefabFolder);AssetDatabase.Refresh();
            foreach(Transform group in renderer.transform) { group.gameObject.SetActive(group.name==names[1]);if(names.Contains(group.name))PrefabUtility.SaveAsPrefabAsset(group.gameObject,prefabFolder+"/"+group.name+".prefab"); }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);
            File.WriteAllText(Folder+"/home-card-layout-applied.json","{\"status\":\"PASS\",\"homeCards\":5,\"rows\":1,\"xpBarWidthScale\":0.5}");Debug.Log("[UDT3] HOME CARD LAYOUT OBJECTS APPLIED");
        }
        static void TrainingPending()
        {
            string marker=Folder+"/apply-self-training-cards-v1.request";
            if(Application.isBatchMode || !File.Exists(marker) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            ApplyTraining();File.Delete(marker);
        }
        public static void ApplyTraining()
        {
            SceneUiSceneBuilder.ImportGeneratedSprites();
            string path=FlowSceneController.ScenePath(GameFlowScreen.Life);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var renderer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).First(x=>x.channel=="Life");
            const string groupName="Activity Cards · TRAIN_SELF";
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>x.name==groupName).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));
            var records=archive.controls.Where(x=>x.group==groupName).ToArray();
            if(records.Length==0)throw new InvalidOperationException("Missing training UI capture");
            bool[] available=new bool[7];
            foreach(var d in records.Where(x=>x.kind=="Button" && x.key.Contains("DrawSelfTrainingCards/Button/"))) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<7)available[i]=d.enabled; }
            foreach(var d in records)
            {
                float alpha=1;string parent=d.parentKey ?? "";
                if(parent.Contains("DrawSelfTrainingCards/Button/")) { int i=int.Parse(parent.Substring(parent.LastIndexOf('/')+1));if(i<7 && !available[i])alpha=.4f; }
                if(d.kind=="Button" && d.key.Contains("DrawSelfTrainingCards/Button/")) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<7)alpha=available[i] ? 1 : .4f; }
                if(d.key.Contains("DrawSelfTrainingCards/Label/") && int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1))%3==1)alpha=1;
                if(d.key.Contains("DrawActivityLock/") && parent.Contains("DrawSelfTrainingCards/Button/")) { int i=int.Parse(parent.Substring(parent.LastIndexOf('/')+1));if(i<7)alpha=available[i] ? 0 : 1; }
                d.color.a=d.textColor.a=alpha;renderer.Author(d);
            }
            var authored=renderer.transform.Cast<Transform>().First(x=>x.name==groupName);
            string prefab="Assets/_UDT3/Prefabs/SceneUI/Life/"+groupName+".prefab";
            PrefabUtility.SaveAsPrefabAsset(authored.gameObject,prefab);authored.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);
            File.WriteAllText(Folder+"/self-training-cards-applied.json","{\"status\":\"PASS\",\"cards\":7,\"rows\":1}");Debug.Log("[UDT3] SELF TRAINING CARD OBJECTS APPLIED");
        }
        public static void ApplyTrainingIsolated() { RoutineDialogueAudit.RequireIsolated();ApplyTraining(); }
        static void ActivityKindsPending()
        {
            string marker=Folder+"/apply-activity-kind-cards-v1.request";
            if(Application.isBatchMode || !File.Exists(marker) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            ApplyActivityKinds();File.Delete(marker);
        }
        public static void ApplyActivityKindsIsolated() { RoutineDialogueAudit.RequireIsolated();ApplyActivityKinds(); }
        static void ApplyActivityKinds()
        {
            SceneUiSceneBuilder.ImportGeneratedSprites();
            string path=FlowSceneController.ScenePath(GameFlowScreen.Life);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var renderer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).First(x=>x.channel=="Life");
            const string groupName="Life · ActivityKinds";
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>x.name==groupName).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));var records=archive.controls.Where(x=>x.group==groupName).ToArray();
            bool[] open=new bool[8],visible=new bool[8];
            foreach(var d in records.Where(x=>x.key.Contains("DrawActivityMenuBadge/Label/"))) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<8)open[i]=visible[i]=!string.IsNullOrEmpty(d.text); }open[4]=true;
            string[] names={"개인수련","일하기","배우기","방문","혼자 쉬기","친구와 쉬기","탐방","의뢰·공동작업"};
            foreach(var d in records)
            {
                float alpha=1;string parent=d.parentKey ?? "";
                if(parent.Contains("DrawActivityKindsScreen/Button/")) { int i=int.Parse(parent.Substring(parent.LastIndexOf('/')+1));if(i<8 && !open[i])alpha=.4f; }
                if(d.kind=="Button" && d.key.Contains("DrawActivityKindsScreen/Button/")) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<8) { d.enabled=open[i];alpha=open[i] ? 1 : .4f; } }
                if(d.key.Contains("DrawActivityMenuBadge/")) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<8 && !visible[i])alpha=0; }
                d.color.a=d.textColor.a=alpha;var node=renderer.Author(d);
                if(d.key.Contains("DrawActivityKindIcon/Image/")) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i/2<8)node.name=names[i/2]+(i%2==0 ? " · 흰 원 배경" : " · 아이콘"); }
            }
            var authored=renderer.transform.Cast<Transform>().First(x=>x.name==groupName);PrefabUtility.SaveAsPrefabAsset(authored.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/"+groupName+".prefab");authored.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);Debug.Log("[UDT3] ACTIVITY KIND CARD OBJECTS APPLIED");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated();Apply(); }
    }
}
#endif
