#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class EntranceMenuSetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach(var screen in new[]{GameFlowScreen.Title,GameFlowScreen.CharacterCreation})
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
                var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
                var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);
                var canvas=presentation.backgroundImage.GetComponentInParent<Canvas>().transform;
                var bg=presentation.backgroundImage.transform.parent;
                bg.SetParent(canvas,false);bg.SetAsFirstSibling();Stretch((RectTransform)bg);
                var shade=flow.GetComponentsInChildren<Image>(true).First(x=>x.name.Contains("Readability"));
                shade.transform.SetParent(canvas,false);shade.transform.SetSiblingIndex(1);Stretch(shade.rectTransform);
                // Only the sprite background is needed. A second background inside a fading panel would fade too.
                if(flow.backgroundView!=null){flow.backgroundView.gameObject.SetActive(false);flow.backgroundView=null;}
                Transform panel;
                if(screen==GameFlowScreen.Title)
                {
                    var title=flow.GetComponentInChildren<TitleScreenView>(true);panel=title.titlePanel.transform;
                    var slots=(RectTransform)title.slotPanel.transform;slots.anchoredPosition=Vector2.zero;
                    title.PrepareMenuTransitionUi();
                }
                else {panel=flow.GetComponentInChildren<CharacterCreationView>(true).nameInput.transform.parent;var panelImage=panel.GetComponent<Image>();if(panelImage!=null)panelImage.enabled=false;}
                var group=panel.GetComponent<CanvasGroup>();if(group==null)group=panel.gameObject.AddComponent<CanvasGroup>();group.alpha=1;group.interactable=group.blocksRaycasts=true;
                var transition=panel.GetComponent<FlowUiTransition>()??panel.gameObject.AddComponent<FlowUiTransition>();transition.content=group;
                if(shade.transform.IsChildOf(panel) || bg.IsChildOf(panel))throw new System.InvalidOperationException("Background must remain outside UI fade group");
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("[UDT3] ENTRANCE MENU SETUP PASS | BackgroundOutsideFade | CenteredSlots | AuthoredCanvasGroups");
        }
        static void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
    }
}
#endif
