#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class CreationPrologueUiUpdater
    {
        const string Request="Tools/SceneUiObjects_20261008/apply-creation-prologue.request";
        static CreationPrologueUiUpdater() { EditorApplication.update+=Pending; }
        static void Pending()
        {
            if(Application.isBatchMode || !File.Exists(Request)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
            Apply();File.Delete(Request);
        }
        public static void Apply()
        {
            string cp=FlowSceneController.ScenePath(GameFlowScreen.CharacterCreation),pp=FlowSceneController.ScenePath(GameFlowScreen.Prologue);
            var c=SceneManager.GetSceneByPath(cp);bool closeC=!c.isLoaded;if(closeC)c=EditorSceneManager.OpenScene(cp,OpenSceneMode.Additive);
            var character=c.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
            if(character.nameInput.GetComponent<InputPlaceholderOnFocus>()==null)character.nameInput.gameObject.AddComponent<InputPlaceholderOnFocus>();
            if(character.nameInput.placeholder.GetComponent<CanvasGroup>()==null)character.nameInput.placeholder.gameObject.AddComponent<CanvasGroup>();
            EditorSceneManager.MarkSceneDirty(c);EditorSceneManager.SaveScene(c);
            var pro=SceneManager.GetSceneByPath(pp);bool closeP=!pro.isLoaded;if(closeP)pro=EditorSceneManager.OpenScene(pp,OpenSceneMode.Additive);
            var flow=pro.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
            var panel=flow.prologueSummary.transform.parent;
            var original=character.nameInput.transform.parent.GetComponent<Image>();var background=panel.GetComponent<Image>();
            if(original!=null&&background!=null) { background.sprite=original.sprite;background.color=original.color;background.type=original.type; }
            var template=character.nameInput.transform.parent.GetComponentsInChildren<Button>(true).First(x=>x.name=="Confirm");
            foreach(var button in panel.GetComponentsInChildren<Button>(true))Object.DestroyImmediate(button.gameObject);
            var start=Object.Instantiate(template,panel);start.name="Enter Life";start.onClick=new Button.ButtonClickedEvent();UnityEventTools.AddPersistentListener(start.onClick,flow.BeginLife);
            var rect=start.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,0);rect.pivot=new Vector2(.5f,0);rect.anchoredPosition=new Vector2(0,100);rect.sizeDelta=new Vector2(360,64);
            var label=start.GetComponentInChildren<Text>();label.text="생활 시작";label.fontSize=24;label.alignment=TextAnchor.MiddleCenter;
            var ink=new Color(.16f,.25f,.24f);var font=character.nameInput.textComponent.font;
            foreach(var text in panel.GetComponentsInChildren<Text>(true))
            {
                if(text==label)continue;
                text.font=font;text.color=ink;text.alignment=TextAnchor.MiddleCenter;text.resizeTextForBestFit=false;
                var r=text.rectTransform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(900,60);
                if(text==flow.prologueSummary) { text.fontSize=28;r.anchoredPosition=new Vector2(0,160); }
                else if(text.name=="Heading") { text.fontSize=36;r.anchoredPosition=new Vector2(0,230); }
                else { text.fontSize=24;r.anchoredPosition=new Vector2(0,-40);r.sizeDelta=new Vector2(900,260);text.text="프롤로그 테스트 화면입니다.\n생활 시작 버튼으로 인게임에 진입합니다."; }
            }
            if(panel.GetComponentsInChildren<Button>(true).Length!=1)throw new System.InvalidOperationException("Prologue must have one button");
            EditorSceneManager.MarkSceneDirty(pro);EditorSceneManager.SaveScene(pro);
            if(closeP)EditorSceneManager.CloseScene(pro,true);if(closeC)EditorSceneManager.CloseScene(c,true);
            File.WriteAllText("Tools/SceneUiObjects_20261008/creation-prologue-applied.json","{\"status\":\"PASS\",\"focusPlaceholder\":true,\"prologueButtons\":1}");
            Debug.Log("[UDT3] Creation focus placeholder and unified one-button Prologue applied");
        }
    }
}
#endif
