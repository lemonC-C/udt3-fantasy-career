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
    [InitializeOnLoad] public static class OnboardingNotificationSceneUpdater
    {
        const string Folder="Tools/SceneUiObjects_20261008";
        static OnboardingNotificationSceneUpdater() { EditorApplication.update+=Pending; }
        static void Pending()
        {
            string path=Folder+"/apply-onboarding-notifications-v1.request";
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
            string[] names={"Life · OnboardingHome","Life · ActivityKinds"};
            foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>names.Contains(x.name)).ToArray())UnityEngine.Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));
            string[] modeNames={"개인수련","일하기","배우기","방문","혼자 쉬기","친구와 쉬기","탐방","의뢰·공동작업"};
            bool[] open=new bool[8];foreach(var d in archive.controls.Where(x=>x.group=="Life · ActivityKinds" && x.key.Contains("DrawActivityMenuBadge/Label/"))) { int i=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));if(i<open.Length)open[i]=!string.IsNullOrEmpty(d.text); }
            foreach(var d in archive.controls.Where(x=>names.Contains(x.group)))
            {
                int index=int.Parse(d.key.Substring(d.key.LastIndexOf('/')+1));bool onboarding=d.group==names[0];float alpha=1;
                string parent=d.parentKey ?? "";if(!onboarding && parent.Contains("DrawActivityKinds/Button/")) { int i=int.Parse(parent.Substring(parent.LastIndexOf('/')+1));if(i<open.Length && !open[i])alpha=.4f; }
                d.color.a=d.textColor.a=alpha;
                if(d.key.Contains("DrawActivityMenuBadge"))
                {
                    if(onboarding && d.kind=="Label") { d.text="!";d.textColor=new Color(.84f,.16f,.19f,1); }
                    if(!onboarding && index<open.Length && !open[index])d.color.a=d.textColor.a=0;
                }
                renderer.Author(d);
            }
            foreach(var node in renderer.GetComponentsInChildren<SceneUiControl>(true).Where(x=>names.Contains(x.group)))
            {
                int index=int.Parse(node.key.Substring(node.key.LastIndexOf('/')+1));string label=node.group==names[0] ? "방문" : index<modeNames.Length ? modeNames[index] : "";
                if(node.key.Contains("DrawActivityMenuBadge/"))node.name=label+(node.kind=="Image" ? " · 알림 원" : " · 알림 표시");
                if(node.button!=null && node.key.Contains("DrawHomeScreen/"))node.name="Button · 방문";
                if(node.button!=null && node.key.Contains("DrawActivityKinds/") && index<modeNames.Length) { node.name="Button · "+modeNames[index];node.button.interactable=open[index]; }
            }
            string prefabFolder="Assets/_UDT3/Prefabs/SceneUI/Life";Directory.CreateDirectory(prefabFolder);AssetDatabase.Refresh();
            foreach(Transform group in renderer.transform) { group.gameObject.SetActive(group.name==names[0]);if(names.Contains(group.name))PrefabUtility.SaveAsPrefabAsset(group.gameObject,prefabFolder+"/"+group.name+".prefab"); }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);
            File.WriteAllText(Folder+"/onboarding-notifications-applied.json","{\"status\":\"PASS\",\"onboardingHomeButtons\":1,\"badge\":\"unread ! then event count\"}");Debug.Log("[UDT3] ONBOARDING NOTIFICATION OBJECTS APPLIED");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated();Apply(); }
    }
}
#endif
