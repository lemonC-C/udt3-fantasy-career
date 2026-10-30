using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine.UI;
using UDT3.Runtime;
using UnityEngine;
namespace UDT3.UI
{
    public sealed class TitleScreenView : MonoBehaviour
    {
        public GameObject titlePanel,continuePanel;
        public UnityEngine.UI.Button continueButton,resumeButton;
        public UnityEngine.UI.Text feedback,continueSummary;
        public FlowSaveSlotPanel slotPanel;
private CanvasGroup menuGroup,continueGroup,titleGroup;
        private bool switchingMenu,waitingForEntrance;
        private FlowSceneController flow; private FlowSession session; private static string SavePath => FlowSceneController.SavePath;
        public void Initialize(FlowSceneController owner)
        {
            flow=owner; session=FlowSession.Get();PrepareMenuTransitionUi();waitingForEntrance=!owner.SeamlessEntry && (flow.GetComponentsInChildren<TitleLogoEntrance>(true).Any(x=>x.isActiveAndEnabled) || flow.GetComponentInChildren<TitleTextEntrance>(true)!=null);menuGroup.alpha=waitingForEntrance ? 0 : 1;menuGroup.interactable=menuGroup.blocksRaycasts=!waitingForEntrance;continueGroup.alpha=0; continueButton.interactable=continuePanel!=null||File.Exists(SavePath);
            if(continuePanel!=null)continuePanel.SetActive(false);if(titlePanel!=null)titlePanel.SetActive(true);feedback.text=session.feedback;session.feedback="";if(owner.SeamlessEntry)flow.GetComponentInChildren<TitleTextEntrance>(true)?.ShowImmediately();
        }
        public void NewGame() { if(IsMenuTransitioning)return;session.startFresh=false; flow.Navigate(GameFlowScreen.CharacterCreation); }
        public void Bind(FlowSceneController f) { f.titlePanel=titlePanel; f.continuePanel=continuePanel; f.continueButton=continueButton; f.resumeButton=resumeButton; f.feedback=feedback; f.continueSummary=continueSummary; }
        public void ContinueLife()
        {
            if(!File.Exists(SavePath)) { feedback.text="이어갈 저장이 없습니다."; return; }
            session.startFresh=false; flow.Navigate(GameFlowScreen.Life);
        }
        public void ShowContinueScreen()
        {
            if(continuePanel==null) { ContinueLife(); return; }
            if(switchingMenu || waitingForEntrance || FlowScreenFade.Get().IsBusy) return;
            if(slotPanel!=null)slotPanel.Present(false,choice=>{if(FlowSaveSlots.Restore(choice))ContinueLife();else slotPanel.feedback.text="저장을 불러오지 못했습니다.";});
            StartCoroutine(SwitchMenu(true));
        }
        public void PrepareMenuTransitionUi()
        {
            if(titlePanel==null || continuePanel==null)return;
            var root=titlePanel.transform.Find("Title Menu · 버튼");
            if(root==null)
            {
                var obj=new GameObject("Title Menu · 버튼",typeof(RectTransform),typeof(CanvasGroup));obj.transform.SetParent(titlePanel.transform,false);root=obj.transform;
                var rect=(RectTransform)root;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
                foreach(var button in titlePanel.GetComponentsInChildren<Button>(true))button.transform.SetParent(root,false);
            }
            titleGroup=titlePanel.GetComponent<CanvasGroup>();if(titleGroup==null)titleGroup=titlePanel.AddComponent<CanvasGroup>();
            menuGroup=root.GetComponent<CanvasGroup>();if(menuGroup==null)menuGroup=root.gameObject.AddComponent<CanvasGroup>();
            continueGroup=continuePanel.GetComponent<CanvasGroup>();if(continueGroup==null)continueGroup=continuePanel.AddComponent<CanvasGroup>();
            var background=continuePanel.GetComponent<Image>();if(background!=null)background.enabled=false;
        }
        IEnumerator SwitchMenu(bool showContinue){titleGroup.alpha=showContinue?0:1;titleGroup.interactable=titleGroup.blocksRaycasts=!showContinue;continuePanel.SetActive(showContinue);continueGroup.alpha=showContinue?1:0;continueGroup.interactable=continueGroup.blocksRaycasts=showContinue;switchingMenu=false;yield break;}
        public bool IsMenuTransitioning=>switchingMenu || waitingForEntrance || (flow!=null && flow.IsUiTransitioning);
        public IEnumerator RevealInitialMenu(float delay,float seconds){menuGroup.alpha=1;menuGroup.interactable=menuGroup.blocksRaycasts=true;waitingForEntrance=false;yield break;}
        public void BackFromContinue()
        {
            if(!switchingMenu && !waitingForEntrance)StartCoroutine(SwitchMenu(false));
        }
    }
}



