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
        public float EffectStartedAt {get;private set;}=-1;
        Vector3 expeditionScale,gameScale;bool scalesCaptured;
        void CaptureScales(){if(scalesCaptured)return;expeditionScale=expeditionTitle.rectTransform.localScale;gameScale=gameTitle.rectTransform.localScale;scalesCaptured=true;}
        public const float EffectDuration=4,MenuRevealDelay=2;
        public static float HeartbeatScale(float seconds){float t=Mathf.Clamp(seconds,0,EffectDuration);if(t>=EffectDuration)return 1;int beat=Mathf.FloorToInt(t);float phase=t-beat;return beat*.25f+.25f*Mathf.SmoothStep(0,1,phase)+.08f*Mathf.Sin(Mathf.PI*phase);}
        public void PrepareForPlan(bool keepText){
            if(backgroundDim!=null){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=keepText?1:0;}
            if(keepText)ShowImmediately();else{expeditionTitle.text=gameTitle.text="";IsFinished=false;}
        }
        public void ShowImmediately(){CaptureScales();expeditionTitle.text=expeditionText;gameTitle.text=gameText;expeditionTitle.rectTransform.localScale=expeditionScale;gameTitle.rectTransform.localScale=gameScale;IsFinished=true;}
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
            StartCoroutine(PlayText());
            yield return new WaitForSecondsRealtime(MenuRevealDelay);
            var view=flow!=null ? flow.GetComponentInChildren<TitleScreenView>(true) : null;
            if(view!=null)yield return view.RevealInitialMenu(0,menuFadeSeconds);
        }
        public IEnumerator PlayText(){
            CaptureScales();IsFinished=false;EffectStartedAt=Time.unscaledTime;
            expeditionTitle.text=expeditionText;gameTitle.text=gameText;
            float elapsed=0;
            while(elapsed<EffectDuration){float scale=HeartbeatScale(elapsed);expeditionTitle.rectTransform.localScale=expeditionScale*scale;gameTitle.rectTransform.localScale=gameScale*scale;yield return null;elapsed=Time.unscaledTime-EffectStartedAt;}
            expeditionTitle.rectTransform.localScale=expeditionScale;gameTitle.rectTransform.localScale=gameScale;IsFinished=true;
        }
    }
}
