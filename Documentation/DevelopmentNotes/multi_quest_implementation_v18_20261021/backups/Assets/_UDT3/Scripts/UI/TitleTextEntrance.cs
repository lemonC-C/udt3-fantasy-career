using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class TitleTextEntrance : MonoBehaviour
    {
        [Header("타이틀 텍스트 · RectTransform에서 위치와 크기 조절")]
        public Text expeditionTitle,gameTitle;
        public string expeditionText="우당탕원정대",gameText="내 판타지 직업은?";
        [Header("타이핑 순서와 속도")]
        [Min(0)] public float backgroundWait=1,lineWait=.5f;
        [HideInInspector] public float menuWait=1;
        [Min(1)] public float charactersPerSecond=16;
        [HideInInspector] public float menuFadeSeconds=1;
        public Image backgroundDim;
        [HideInInspector] public float dimFadeSeconds=1;
        private Color dimColor;
        [HideInInspector] public bool controlledByTransitionPlan;
        public bool IsFinished { get; private set; }
        public void PrepareForPlan(bool keepText){
            if(backgroundDim!=null){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=keepText?1:0;}
            if(keepText)ShowImmediately();else{expeditionTitle.text=gameTitle.text="";IsFinished=false;}
        }
        public void ShowImmediately(){expeditionTitle.text=expeditionText;gameTitle.text=gameText;IsFinished=true;}
        void Awake() { if(backgroundDim!=null){dimColor=backgroundDim.color;
                if(controlledByTransitionPlan){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=FlowSession.Get().seamlessSceneEntryPending?1:0;}
                else if(!FlowSession.Get().seamlessSceneEntryPending)backgroundDim.color=new Color(dimColor.r,dimColor.g,dimColor.b,0);}
            if(FlowSession.Get().seamlessSceneEntryPending)ShowImmediately();else expeditionTitle.text=gameTitle.text=""; }
        IEnumerator Start()
        {
            if(controlledByTransitionPlan)yield break;
            var flow=GetComponentInParent<FlowSceneController>();while(flow!=null && (!flow.IsReady || FlowScreenFade.Get().IsBusy || flow.IsUiTransitioning))yield return null;
            if(flow!=null && flow.SeamlessEntry){ShowImmediately();yield break;}
            if(backgroundWait>0)yield return new WaitForSecondsRealtime(backgroundWait);
            if(backgroundDim!=null)backgroundDim.color=dimColor;
            yield return PlayText();
            var view=flow!=null ? flow.GetComponentInChildren<TitleScreenView>(true) : null;
            if(view!=null)yield return view.RevealInitialMenu(menuWait,menuFadeSeconds);
        }
        public IEnumerator PlayText(){
            IsFinished=false;expeditionTitle.text=gameTitle.text="";
            yield return Type(expeditionTitle,expeditionText);
            if(lineWait>0)yield return new WaitForSecondsRealtime(lineWait);
            yield return Type(gameTitle,gameText);IsFinished=true;
        }
        IEnumerator Type(Text label,string text)
        {
            for(int i=1;i<=text.Length;i++) { label.text=text.Substring(0,i);yield return new WaitForSecondsRealtime(1/Mathf.Max(1,charactersPerSecond)); }
        }
    }
}


