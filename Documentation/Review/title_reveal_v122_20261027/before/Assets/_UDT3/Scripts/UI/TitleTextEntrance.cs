using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class TitleTextEntrance : MonoBehaviour
    {
        [Header("타이틀 텍스트 · RectTransform에서 위치와 크기 조절")]
        public Text expeditionTitle,gameTitle;
        [Header("타이틀 이미지 · 비어 있으면 기존 텍스트 사용")]
        public Sprite titleArtwork;
        public Vector2 artworkSize=new Vector2(960,343),artworkOffset=new Vector2(0,-300);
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
        Image artworkImage;
        void CaptureScales(){if(scalesCaptured)return;expeditionScale=expeditionTitle!=null?expeditionTitle.rectTransform.localScale:Vector3.one;gameScale=gameTitle!=null?gameTitle.rectTransform.localScale:Vector3.one;scalesCaptured=true;}
        void SetTitleContent(bool visible)
        {
            bool useArtwork=titleArtwork!=null;
            if(useArtwork)
            {
                if(artworkImage==null)
                {
                    var obj=new GameObject("Title Artwork · 내 판타지 직업은?",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                    obj.transform.SetParent(transform,false);artworkImage=obj.GetComponent<Image>();
                    artworkImage.raycastTarget=false;artworkImage.preserveAspect=true;
                }
                artworkImage.sprite=titleArtwork;
                var rect=artworkImage.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,.5f);
                rect.anchoredPosition=artworkOffset;rect.sizeDelta=artworkSize;
            }
            if(artworkImage!=null)artworkImage.enabled=useArtwork&&visible;
            if(expeditionTitle!=null){expeditionTitle.enabled=!useArtwork;expeditionTitle.text=visible?expeditionText:"";}
            if(gameTitle!=null){gameTitle.enabled=!useArtwork;gameTitle.text=visible?gameText:"";}
        }
        void SetTitleScale(float scale)
        {
            if(expeditionTitle!=null)expeditionTitle.rectTransform.localScale=expeditionScale*scale;
            if(gameTitle!=null)gameTitle.rectTransform.localScale=gameScale*scale;
            if(artworkImage!=null)artworkImage.rectTransform.localScale=Vector3.one*scale;
        }
        public const float EffectDuration=4,MenuRevealDelay=2;
        public static float HeartbeatScale(float seconds){float t=Mathf.Clamp(seconds,0,EffectDuration);if(t>=EffectDuration)return 1;int beat=Mathf.FloorToInt(t);float phase=t-beat;return beat*.25f+.25f*Mathf.SmoothStep(0,1,phase)+.08f*Mathf.Sin(Mathf.PI*phase);}
        public void PrepareForPlan(bool keepText){
            if(backgroundDim!=null){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=keepText?1:0;}
            if(keepText)ShowImmediately();else{SetTitleContent(false);IsFinished=false;}
        }
        public void ShowImmediately(){CaptureScales();SetTitleContent(true);SetTitleScale(1);IsFinished=true;}
        void Awake() { if(backgroundDim!=null){dimColor=backgroundDim.color;
                if(controlledByTransitionPlan){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=FlowSession.Get().seamlessSceneEntryPending?1:0;}
                else if(!FlowSession.Get().seamlessSceneEntryPending)backgroundDim.color=new Color(dimColor.r,dimColor.g,dimColor.b,0);}
            if(FlowSession.Get().seamlessSceneEntryPending)ShowImmediately();else SetTitleContent(false); }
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
            SetTitleContent(true);
            float elapsed=0;
            while(elapsed<EffectDuration){SetTitleScale(HeartbeatScale(elapsed));yield return null;elapsed=Time.unscaledTime-EffectStartedAt;}
            SetTitleScale(1);IsFinished=true;
        }
    }
}
