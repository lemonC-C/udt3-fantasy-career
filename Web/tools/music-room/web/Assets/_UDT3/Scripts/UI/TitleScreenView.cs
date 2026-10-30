using System.IO;
using System.Collections;
using UnityEngine.UI;
using UDT3.Runtime;
using UnityEngine;
namespace UDT3.UI
{
    public sealed partial class TitleScreenView : MonoBehaviour
    {
        public GameObject titlePanel,continuePanel;
        public UnityEngine.UI.Button continueButton,resumeButton;
        public UnityEngine.UI.Text feedback,continueSummary;
        public FlowSaveSlotPanel slotPanel;
        public string openContinueTransition="이어하기 메뉴 열기",closeContinueTransition="타이틀 메뉴로 돌아가기";
private CanvasGroup menuGroup,continueGroup,titleGroup;
        private bool switchingMenu,waitingForEntrance;
        private FlowSceneController flow; private FlowSession session; private static string SavePath => FlowSceneController.SavePath;
        public void Initialize(FlowSceneController owner)
        {
            flow=owner; session=FlowSession.Get();PrepareMenuTransitionUi();InitializeQuitButton();InitializeMusicRoomButton();waitingForEntrance=!owner.SeamlessEntry && flow.GetComponentInChildren<TitleTextEntrance>(true)!=null;menuGroup.alpha=waitingForEntrance ? 0 : 1;menuGroup.interactable=menuGroup.blocksRaycasts=!waitingForEntrance;continueGroup.alpha=0; continueButton.interactable=continuePanel!=null||File.Exists(SavePath);
            if(continuePanel!=null)continuePanel.SetActive(false);if(titlePanel!=null)titlePanel.SetActive(true);feedback.text=session.feedback;session.feedback="";if(owner.SeamlessEntry)flow.GetComponentInChildren<TitleTextEntrance>(true)?.ShowImmediately();
            if(owner.TransitionPlan!=null&&flow.GetComponentInChildren<TitleTextEntrance>(true)?.controlledByTransitionPlan==true){
                waitingForEntrance=true;menuGroup.alpha=0;menuGroup.interactable=menuGroup.blocksRaycasts=false;StartCoroutine(WaitForEntrance());
            }
        }
        IEnumerator WaitForEntrance(){while(flow!=null&&flow.TransitionPlan!=null&&!flow.TransitionPlan.EntranceFinished)yield return null;waitingForEntrance=false;}
        public void NewGame() { if(IsMenuTransitioning)return;session.startFresh=false; flow.Navigate(GameFlowScreen.CharacterCreation); }
        public void Bind(FlowSceneController f) { f.titlePanel=titlePanel; f.continuePanel=continuePanel; f.continueButton=continueButton; f.resumeButton=resumeButton; f.feedback=feedback; f.continueSummary=continueSummary; }
        public void ContinueLife()
        {
            if(IsMenuTransitioning)return;
            if(!File.Exists(SavePath)) { feedback.text="이어갈 저장이 없습니다."; return; }
            session.startFresh=false; flow.Navigate(GameFlowScreen.Life);
        }
        public void ShowContinueScreen()
        {
            if(continuePanel==null) { ContinueLife(); return; }
            if(IsMenuTransitioning || FlowScreenFade.Get().IsBusy) return;
            if(slotPanel!=null)slotPanel.Present(false,choice=>{if(IsMenuTransitioning)return;if(FlowSaveSlots.Restore(choice))ContinueLife();else slotPanel.feedback.text="저장을 불러오지 못했습니다.";});
            switchingMenu=true;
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
        IEnumerator SwitchMenu(bool showContinue){
            if(flow.TransitionPlan!=null){
                string name=showContinue?openContinueTransition:closeContinueTransition;
                if(!flow.TransitionPlan.HasLocalRoute(name)){Debug.LogError("[UDT3] 타이틀 메뉴 전환 연결 없음: "+name,this);switchingMenu=false;yield break;}
                yield return flow.TransitionPlan.PlayLocalAndWait(name);
            }else{titleGroup.alpha=showContinue?0:1;titleGroup.interactable=titleGroup.blocksRaycasts=!showContinue;continuePanel.SetActive(showContinue);continueGroup.alpha=showContinue?1:0;continueGroup.interactable=continueGroup.blocksRaycasts=showContinue;}
            switchingMenu=false;
        }
        public bool IsMenuTransitioning=>switchingMenu || waitingForEntrance || (flow!=null && flow.IsUiTransitioning);
        public IEnumerator RevealInitialMenu(float delay,float seconds){if(delay>0)yield return new WaitForSecondsRealtime(delay);float started=Time.unscaledTime;menuGroup.interactable=menuGroup.blocksRaycasts=false;while(Time.unscaledTime-started<seconds){menuGroup.alpha=Mathf.Clamp01((Time.unscaledTime-started)/Mathf.Max(.01f,seconds));yield return null;}menuGroup.alpha=1;menuGroup.interactable=menuGroup.blocksRaycasts=true;waitingForEntrance=false;}
        public void BackFromContinue()
        {
            if(!IsMenuTransitioning){switchingMenu=true;StartCoroutine(SwitchMenu(false));}
        }
    }
}



