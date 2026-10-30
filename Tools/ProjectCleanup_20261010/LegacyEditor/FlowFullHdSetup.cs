#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class FlowFullHdSetup
    {
        [MenuItem("UDT3/게임 흐름/1920×1080 기준 적용")]
        public static void Apply()
        {
            foreach(GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen)))
            {
                var path=FlowSceneController.ScenePath(screen); var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path); bool close=!scene.isLoaded;
                if(close) scene=EditorSceneManager.OpenScene(path,Application.isBatchMode ? OpenSceneMode.Single : OpenSceneMode.Additive);
                var flow=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null);
                foreach(var scaler in flow.GetComponentsInChildren<CanvasScaler>(true))
                {
                    float scale=1920/scaler.referenceResolution.x;
                    if(Mathf.Abs(scale-1)>.001f)
                    {
                        foreach(var rect in scaler.GetComponentsInChildren<RectTransform>(true)) { if(rect.gameObject==scaler.gameObject) continue; rect.anchoredPosition*=scale; rect.sizeDelta*=scale; }
                        foreach(var text in scaler.GetComponentsInChildren<Text>(true)) text.fontSize=Mathf.RoundToInt(text.fontSize*scale);
                        foreach(var layout in scaler.GetComponentsInChildren<LayoutElement>(true)) { if(layout.minWidth>0) layout.minWidth*=scale; if(layout.minHeight>0) layout.minHeight*=scale; if(layout.preferredWidth>0) layout.preferredWidth*=scale; if(layout.preferredHeight>0) layout.preferredHeight*=scale; }
                    }
                    scaler.referenceResolution=new Vector2(1920,1080); scaler.name="Screens · 1920×1080";
                }
                flow.ApplyBootLogoSize(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                if(close&&!Application.isBatchMode) EditorSceneManager.CloseScene(scene,true);
            }
            PlayerSettings.defaultScreenWidth=1920; PlayerSettings.defaultScreenHeight=1080; PlayerSettings.defaultIsNativeResolution=false;
            Debug.Log("[UDT3] FULL HD SETUP PASS | Scenes5 | 1920x1080 | BootLogoInspector");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated(); Apply(); }
        [InitializeOnLoadMethod]
        static void Request()
        {
            const string request="Tools/TestWorkbench_20261007/apply-full-hd.request";
            if(Application.isBatchMode||!File.Exists(request)) return;
            EditorApplication.delayCall+=()=> { if(!File.Exists(request)) return; File.Delete(request); Apply(); SplitFlowSceneBuilder.OpenBoot(); };
        }
    }
}
#endif
