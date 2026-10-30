#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class ResultLayoutSetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(SceneUiSceneBuilder.CaptureFolder+"/Life.json"));
            var descriptions=archive.controls.Where(x=>x.group=="Life · Results").ToArray();
            if(!descriptions.Any(x=>x.key.Contains("DrawResultSchedule/Label/0") && x.text=="일정"))throw new System.InvalidOperationException("Verified result capture required");
            var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            var renderer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).First(x=>x.channel=="Life");
            renderer.BindAuthoredControls();
            foreach(var description in descriptions)
            {
                var node=renderer.Author(description);
                node.positionOffset=node.sizeOffset=Vector2.zero;
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Debug.Log("[UDT3] RESULT LAYOUT SCENE SETUP PASS | ResultsOnly | Controls="+descriptions.Length);
        }
    }
}
#endif
