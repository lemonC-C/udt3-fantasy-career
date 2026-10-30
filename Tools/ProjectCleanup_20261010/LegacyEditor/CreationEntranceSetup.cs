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
    public static class CreationEntranceSetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();var titleScene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));var title=titleScene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TitleScreenView>(true)).First();var tint=title.titlePanel.transform.Find("Title Readability · 배경 명도").GetComponent<Image>();Color shade=tint.color;var bg=title.GetComponentInParent<FlowSceneController>().GetComponentInChildren<FlowScenePresentation>(true).background;
            var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.CharacterCreation));var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();var view=flow.GetComponentInChildren<CharacterCreationView>(true);var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);presentation.background=bg;presentation.Show(null,bg,true);
            var parent=view.nameInput.transform.parent;var found=parent.Find("Entrance Readability · 타이틀과 같은 배경 명도");var obj=found!=null ? found.gameObject : new GameObject("Entrance Readability · 타이틀과 같은 배경 명도",typeof(RectTransform),typeof(Image));obj.transform.SetParent(parent,false);obj.transform.SetAsFirstSibling();var rect=obj.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;var image=obj.GetComponent<Image>();image.color=shade;image.raycastTarget=false;
            foreach(var text in parent.GetComponentsInChildren<Text>(true).Where(x=>x.text=="당신의 이름은?" || x.text=="당신의 생일은?"))text.color=Color.white;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("[UDT3] CHARACTER CREATION SHARES ENTRANCE BACKGROUND AND SHADE");
        }
    }
}
#endif
