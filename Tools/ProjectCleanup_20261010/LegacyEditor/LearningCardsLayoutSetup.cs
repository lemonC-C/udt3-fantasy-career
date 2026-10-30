#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class LearningCardsLayoutSetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            const string group="Activity Cards · LEARN";
            var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(SceneUiSceneBuilder.CaptureFolder+"/Life.json"));
            var descriptions=archive.controls.Where(x=>x.group==group).ToArray();
            if(!descriptions.Any(x=>x.text=="기초 체력훈련\n배우기"))throw new System.InvalidOperationException("Verified learning capture required");
            var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            var renderer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).First(x=>x.channel=="Life");
            foreach(var node in renderer.GetComponentsInChildren<SceneUiControl>(true).Where(x=>x.group==group && !x.key.Contains("BottomButton")).ToArray())
                if(node!=null)Object.DestroyImmediate(node.gameObject);
            renderer.BindAuthoredControls();
            foreach(var description in descriptions)renderer.Author(description);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Debug.Log("[UDT3] LEARNING CARDS SCENE SETUP PASS | LearningGroupOnly | Controls="+descriptions.Length);
        }
    }
}
#endif
