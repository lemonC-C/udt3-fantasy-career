#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class FlowTransitionTimingUpdater
    {
        const string Request="Tools/SceneUiObjects_20261008/apply-transition-timing-v2.request";
        static FlowTransitionTimingUpdater() { EditorApplication.update+=ApplyPending; }
        static void ApplyPending()
        {
            if(Application.isBatchMode || !File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            foreach(var flow in Object.FindObjectsByType<FlowSceneController>(FindObjectsInactive.Include))
            {
                var settings=flow.GetComponentInChildren<FlowTransitionSettings>(true);
                if(settings!=null) { Undo.RecordObject(settings,"Update flow timing");settings.fadeOut=2;settings.fadeIn=2;settings.musicDelay=1;settings.musicFadeIn=1;settings.Apply(flow);EditorUtility.SetDirty(settings); }
                Undo.RecordObject(flow,"Update flow timing");flow.screenFadeOut=2;flow.screenFadeIn=2;flow.bgmFadeIn=1;
                var logo=flow.GetComponentInChildren<BootLogoView>(true);if(logo!=null){Undo.RecordObject(logo,"Update logo timing");logo.appear=1;logo.disappear=1;EditorUtility.SetDirty(logo);}EditorUtility.SetDirty(flow);
                EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            }
            File.Delete(Request);
            File.WriteAllText("Tools/SceneUiObjects_20261008/transition-timing-applied.json","{\"status\":\"PASS\",\"screenFadeOut\":2,\"screenFadeIn\":2,\"musicFadeIn\":1}");
            Debug.Log("[UDT3] All flow scenes: screen fade 2s / menu and music fades 1s");
        }
    }
}
#endif
