#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class FlowBootSpriteSetup
    {
        [MenuItem("UDT3/게임 흐름/Boot 로고 Sprite 슬롯 준비")]
        public static void Apply()
        {
            var path=FlowSceneController.ScenePath(GameFlowScreen.Boot);
            var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            if(!scene.isLoaded) scene=EditorSceneManager.OpenScene(path,Application.isBatchMode ? OpenSceneMode.Single : OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null);
            if(flow.bootLogoImage==null)
            {
                var obj=new GameObject("Logo Sprite · 이미지 로고",typeof(RectTransform),typeof(Image)); obj.transform.SetParent(flow.bootLogo.transform,false);
                var rect=obj.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
                flow.bootLogoImage=obj.GetComponent<Image>();
            }
            flow.ApplyBootLogoSize(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Debug.Log("[UDT3] BOOT SPRITE SETUP PASS | SpriteSlot | PreserveAspect | SharedLogoFade");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated(); Apply(); }
        [InitializeOnLoadMethod]
        static void Request()
        {
            const string request="Tools/TestWorkbench_20261007/apply-boot-sprite.request";
            if(Application.isBatchMode||!File.Exists(request)) return;
            EditorApplication.delayCall+=()=> { if(!File.Exists(request)) return; File.Delete(request); Apply(); SplitFlowSceneBuilder.OpenBoot(); };
        }
    }
}
#endif
