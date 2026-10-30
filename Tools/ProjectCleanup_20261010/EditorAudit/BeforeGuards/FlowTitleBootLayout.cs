#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class FlowTitleBootLayout
    {
        [MenuItem("UDT3/게임 흐름/타이틀·부트 구성 적용")]
        public static void Apply()
        {
            UpdateScene(GameFlowScreen.Boot,PatchBoot); UpdateScene(GameFlowScreen.Title,PatchTitle);
            Debug.Log("[UDT3] TITLE BOOT LAYOUT PASS | WhiteBoot | LogoOnly | BottomCenterBoxes | SeparateContinuePanel");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated(); Apply(); }
        static void UpdateScene(GameFlowScreen screen,System.Action<FlowSceneController> patch)
        {
            var path=FlowSceneController.ScenePath(screen); var scene=SceneManager.GetSceneByPath(path);
            bool close=!scene.isLoaded;
            if(close) scene=EditorSceneManager.OpenScene(path,Application.isBatchMode ? OpenSceneMode.Single : OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null);
            patch(flow); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            if(close&&!Application.isBatchMode) EditorSceneManager.CloseScene(scene,true);
        }
        static void PatchBoot(FlowSceneController flow)
        {
            var logo=flow.GetComponentsInChildren<Text>(true).First(x=>x.gameObject.name.StartsWith("Logo"));
            foreach(var text in flow.GetComponentsInChildren<Text>(true)) if(text!=logo) Object.DestroyImmediate(text.gameObject);
            foreach(var button in flow.GetComponentsInChildren<Button>(true)) Object.DestroyImmediate(button.gameObject);
            var rect=logo.rectTransform; rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f); rect.anchoredPosition=Vector2.zero; rect.sizeDelta=new Vector2(900,150); logo.alignment=TextAnchor.MiddleCenter;
            logo.color=Color.black;
            flow.bootLogo=logo.GetComponent<CanvasGroup>(); if(flow.bootLogo==null) flow.bootLogo=logo.gameObject.AddComponent<CanvasGroup>(); flow.bootLogo.alpha=1;
            var panel=logo.transform.parent.GetComponent<Image>(); if(panel!=null) panel.color=Color.white;
            var camera=flow.GetComponentInChildren<Camera>(true); camera.backgroundColor=Color.white;
            flow.background=null; if(flow.backgroundView!=null) { flow.backgroundView.texture=null; flow.backgroundView.gameObject.SetActive(false); }
        }
        static void PatchTitle(FlowSceneController flow)
        {
            var canvas=flow.GetComponentInChildren<Canvas>(true);
            var panel=flow.continueButton.transform.parent.gameObject;
            if(flow.titlePanel!=null) panel=flow.titlePanel;
            flow.titlePanel=panel;
            var newGame=panel.GetComponentsInChildren<Button>(true).First(x=>x.name=="New Game");
            Transform box=panel.transform.Find("Menu Box · 새 게임과 이어하기");
            if(box==null)
            {
                var obj=new GameObject("Menu Box · 새 게임과 이어하기",typeof(RectTransform),typeof(Image),typeof(Outline)); obj.transform.SetParent(panel.transform,false); box=obj.transform;
                obj.GetComponent<Image>().color=new Color(.10f,.16f,.15f,.88f); obj.GetComponent<Outline>().effectColor=new Color(.8f,.85f,.77f,1);
            }
            BottomRect(box.GetComponent<RectTransform>(),60,340,160);
            BoxButton(newGame,box,86); BoxButton(flow.continueButton,box,16);
            ReplaceAction(flow.continueButton,flow.ShowContinueScreen);
            var title=panel.GetComponentsInChildren<Text>(true).FirstOrDefault(x=>x.name=="Game Title");
            if(title!=null) CenterTop(title,180,1000,100);
            var subtitle=panel.GetComponentsInChildren<Text>(true).FirstOrDefault(x=>x.name=="Subtitle");
            if(subtitle!=null) CenterTop(subtitle,280,1000,50);
            BottomRect(flow.feedback.rectTransform,230,1000,70); flow.feedback.alignment=TextAnchor.MiddleCenter;
            if(flow.continuePanel==null)
            {
                var obj=new GameObject("Continue Screen · 저장 확인",typeof(RectTransform)); obj.transform.SetParent(canvas.transform,false); Stretch(obj.GetComponent<RectTransform>()); flow.continuePanel=obj;
                var font=title!=null ? title.font : flow.feedback.font;
                var heading=Label(obj.transform,"Continue Heading","이어하기",font,38); CenterTop(heading,90,1000,75);
                var summaryBox=new GameObject("Save Box",typeof(RectTransform),typeof(Image),typeof(Outline)); summaryBox.transform.SetParent(obj.transform,false);
                var rect=summaryBox.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f); rect.anchoredPosition=new Vector2(0,15); rect.sizeDelta=new Vector2(640,250); summaryBox.GetComponent<Image>().color=new Color(.94f,.95f,.91f,.96f);
                flow.continueSummary=Label(summaryBox.transform,"Save Summary","저장 정보를 확인합니다.",font,25); Stretch(flow.continueSummary.rectTransform);
                var resume=MakeButton(obj.transform,"Resume Saved Game","이 저장으로 계속",font,flow.ContinueLife); BottomRect(resume.GetComponent<RectTransform>(),145,340,58); flow.resumeButton=resume;
                var back=MakeButton(obj.transform,"Back To Title","타이틀로",font,flow.BackFromContinue); BottomRect(back.GetComponent<RectTransform>(),65,340,58);
            }
            flow.continuePanel.SetActive(false);
            if(flow.backgroundView!=null) { flow.backgroundView.transform.SetParent(canvas.transform,false); flow.backgroundView.transform.SetAsFirstSibling(); Stretch(flow.backgroundView.rectTransform); }
            var image=panel.GetComponent<Image>(); if(image!=null) image.color=Color.clear;
        }
        static void BottomRect(RectTransform rect,float y,float width,float height) { rect.anchorMin=rect.anchorMax=new Vector2(.5f,0); rect.pivot=new Vector2(.5f,0); rect.anchoredPosition=new Vector2(0,y); rect.sizeDelta=new Vector2(width,height); }
        static void CenterTop(Text text,float y,float width,float height) { var rect=text.rectTransform; rect.anchorMin=rect.anchorMax=new Vector2(.5f,1); rect.pivot=new Vector2(.5f,1); rect.anchoredPosition=new Vector2(0,-y); rect.sizeDelta=new Vector2(width,height); text.alignment=TextAnchor.MiddleCenter; }
        static void Stretch(RectTransform rect) { rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; }
        static void BoxButton(Button button,Transform parent,float y) { button.transform.SetParent(parent,false); BottomRect(button.GetComponent<RectTransform>(),y,300,58); foreach(var text in button.GetComponentsInChildren<Text>(true)) { Stretch(text.rectTransform); text.alignment=TextAnchor.MiddleCenter; } }
        static void ReplaceAction(Button button,UnityAction action) { for(int i=button.onClick.GetPersistentEventCount()-1;i>=0;i--) UnityEventTools.RemovePersistentListener(button.onClick,i); UnityEventTools.AddPersistentListener(button.onClick,action); }
        static Text Label(Transform parent,string name,string text,Font font,int size) { var obj=new GameObject(name,typeof(RectTransform),typeof(Text)); obj.transform.SetParent(parent,false); var label=obj.GetComponent<Text>(); label.text=text; label.font=font; label.fontSize=size; label.color=new Color(.16f,.25f,.24f); label.alignment=TextAnchor.MiddleCenter; label.raycastTarget=false; return label; }
        static Button MakeButton(Transform parent,string name,string caption,Font font,UnityAction action) { var obj=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)); obj.transform.SetParent(parent,false); obj.GetComponent<Image>().color=new Color(.19f,.43f,.39f); var button=obj.GetComponent<Button>(); ReplaceAction(button,action); var label=Label(obj.transform,"Label",caption,font,22); label.color=Color.white; Stretch(label.rectTransform); return button; }
        [InitializeOnLoadMethod]
        static void Request()
        {
            const string path="Tools/TestWorkbench_20261007/apply-title-boot.request";
            if(Application.isBatchMode||!File.Exists(path)) return;
            EditorApplication.delayCall+=()=> { if(!File.Exists(path)) return; File.Delete(path); Apply(); SplitFlowSceneBuilder.OpenTitle(); };
        }
    }
}
#endif
