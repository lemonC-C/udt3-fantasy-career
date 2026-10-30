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
        [Header("이전 텍스트 설정 · 기존 씬 연결 유지")]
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

        public const float EffectDuration=2,MenuRevealDelay=2;
        const float InitialOpacity=.30f;
        Vector3 expeditionScale,gameScale;
        bool scalesCaptured;
        int effectGeneration;
        Image artworkImage;
        TitleRevealSparkles sparkleGraphic;
        TextClip expeditionClip,gameClip;

        sealed class TextClip
        {
            public Text text;
            public RectMask2D mask;
            public CanvasGroup opacity;
        }

        void CaptureScales()
        {
            if(scalesCaptured)return;
            expeditionScale=expeditionTitle!=null?expeditionTitle.rectTransform.localScale:Vector3.one;
            gameScale=gameTitle!=null?gameTitle.rectTransform.localScale:Vector3.one;
            scalesCaptured=true;
        }

        TextClip PrepareTextClip(Text text,TextClip existing)
        {
            if(text==null || existing!=null)return existing;
            var authored=text.rectTransform;
            var parent=authored.parent as RectTransform;
            if(parent==null)return null;
            var corners=new Vector3[4];authored.GetWorldCorners(corners);
            Vector3 center=parent.InverseTransformPoint((corners[0]+corners[2])*.5f);
            Vector2 textSize=authored.rect.size;
            Vector3 scale=authored.localScale;
            Vector2 pivot=authored.pivot;
            Quaternion rotation=authored.localRotation;
            int sibling=authored.GetSiblingIndex();
            var root=new GameObject("Title text reveal · "+text.name,typeof(RectTransform),typeof(RectMask2D),typeof(CanvasGroup));
            var rect=(RectTransform)root.transform;rect.SetParent(parent,false);rect.SetSiblingIndex(sibling);
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.pivot=new Vector2(.5f,.5f);
            rect.sizeDelta=new Vector2(textSize.x*Mathf.Abs(scale.x),textSize.y*Mathf.Abs(scale.y));
            rect.anchoredPosition=new Vector2(center.x-parent.rect.center.x,center.y-parent.rect.center.y);
            rect.localRotation=rotation;
            authored.SetParent(rect,false);authored.anchorMin=authored.anchorMax=new Vector2(.5f,.5f);
            authored.pivot=pivot;authored.sizeDelta=textSize;authored.localScale=scale;authored.localRotation=Quaternion.identity;
            authored.anchoredPosition=new Vector2((pivot.x-.5f)*textSize.x*scale.x,(pivot.y-.5f)*textSize.y*scale.y);
            var group=root.GetComponent<CanvasGroup>();group.interactable=group.blocksRaycasts=false;
            return new TextClip{text=text,mask=root.GetComponent<RectMask2D>(),opacity=group};
        }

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
                artworkImage.type=Image.Type.Filled;artworkImage.fillMethod=Image.FillMethod.Horizontal;
                artworkImage.fillOrigin=(int)Image.OriginHorizontal.Left;
                var rect=artworkImage.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,.5f);
                rect.anchoredPosition=artworkOffset;rect.sizeDelta=artworkSize;
                if(sparkleGraphic==null)
                {
                    var obj=new GameObject("Title reveal · 작은 별빛",typeof(RectTransform),typeof(CanvasRenderer),typeof(TitleRevealSparkles));
                    obj.transform.SetParent(transform,false);sparkleGraphic=obj.GetComponent<TitleRevealSparkles>();
                    sparkleGraphic.raycastTarget=false;
                }
                var sparkleRect=sparkleGraphic.rectTransform;
                sparkleRect.anchorMin=sparkleRect.anchorMax=rect.anchorMin;sparkleRect.pivot=rect.pivot;
                sparkleRect.anchoredPosition=rect.anchoredPosition;sparkleRect.sizeDelta=rect.sizeDelta;
                sparkleRect.localScale=Vector3.one;sparkleGraphic.transform.SetAsLastSibling();
            }
            else
            {
                expeditionClip=PrepareTextClip(expeditionTitle,expeditionClip);
                gameClip=PrepareTextClip(gameTitle,gameClip);
            }
            if(artworkImage!=null)artworkImage.enabled=useArtwork&&visible;
            if(expeditionTitle!=null){expeditionTitle.enabled=!useArtwork;expeditionTitle.text=visible?expeditionText:"";}
            if(gameTitle!=null){gameTitle.enabled=!useArtwork;gameTitle.text=visible?gameText:"";}
            if(!visible || !useArtwork)sparkleGraphic?.Clear();
        }

        void RestoreAuthoredScales()
        {
            if(expeditionTitle!=null)expeditionTitle.rectTransform.localScale=expeditionScale;
            if(gameTitle!=null)gameTitle.rectTransform.localScale=gameScale;
            if(artworkImage!=null)artworkImage.rectTransform.localScale=Vector3.one;
        }

        void ApplyTextReveal(TextClip clip,float progress,float alpha)
        {
            if(clip==null || clip.mask==null)return;
            clip.mask.padding=new Vector4(0,0,clip.mask.rectTransform.rect.width*(1-progress),0);
            clip.opacity.alpha=alpha;
        }

        // The coroutine and static UI verification/rendering use this same presentation path.
        void ApplyRevealProgress(float progress)
        {
            progress=Mathf.Clamp01(progress);
            float alpha=Mathf.Lerp(InitialOpacity,1,progress);
            RestoreAuthoredScales();
            if(artworkImage!=null)
            {
                artworkImage.fillAmount=progress;
                var tint=artworkImage.color;tint.a=alpha;artworkImage.color=tint;
            }
            ApplyTextReveal(expeditionClip,progress,alpha);
            ApplyTextReveal(gameClip,progress,alpha);
            if(titleArtwork!=null && artworkImage!=null && artworkImage.enabled)sparkleGraphic?.SetProgress(progress);
            else sparkleGraphic?.Clear();
        }

        void HideTitle()
        {
            if(artworkImage!=null){artworkImage.enabled=false;artworkImage.fillAmount=1;var tint=artworkImage.color;tint.a=1;artworkImage.color=tint;}
            if(expeditionTitle!=null)expeditionTitle.text="";
            if(gameTitle!=null)gameTitle.text="";
            ApplyTextReveal(expeditionClip,1,1);ApplyTextReveal(gameClip,1,1);
            sparkleGraphic?.Clear();RestoreAuthoredScales();
        }

        public void PrepareForPlan(bool keepText)
        {
            effectGeneration++;
            if(backgroundDim!=null){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=keepText?1:0;}
            if(keepText)ShowImmediately();else{CaptureScales();HideTitle();IsFinished=false;}
        }

        public void ShowImmediately()
        {
            effectGeneration++;CaptureScales();SetTitleContent(true);ApplyRevealProgress(1);IsFinished=true;
        }

        void Awake()
        {
            CaptureScales();
            if(backgroundDim!=null)
            {
                dimColor=backgroundDim.color;
                if(controlledByTransitionPlan){var group=backgroundDim.GetComponent<CanvasGroup>();if(group!=null)group.alpha=FlowSession.Get().seamlessSceneEntryPending?1:0;}
                else if(!FlowSession.Get().seamlessSceneEntryPending)backgroundDim.color=new Color(dimColor.r,dimColor.g,dimColor.b,0);
            }
            if(FlowSession.Get().seamlessSceneEntryPending)ShowImmediately();else HideTitle();
        }

        IEnumerator Start()
        {
            if(controlledByTransitionPlan)yield break;
            var flow=GetComponentInParent<FlowSceneController>();
            while(flow!=null && (!flow.IsReady || FlowScreenFade.Get().IsBusy || flow.IsUiTransitioning))yield return null;
            if(flow!=null && flow.SeamlessEntry){ShowImmediately();yield break;}
            if(backgroundWait>0)yield return new WaitForSecondsRealtime(backgroundWait);
            if(backgroundDim!=null)backgroundDim.color=dimColor;
            StartCoroutine(PlayText());
            yield return new WaitForSecondsRealtime(MenuRevealDelay);
            var view=flow!=null ? flow.GetComponentInChildren<TitleScreenView>(true) : null;
            if(view!=null)yield return view.RevealInitialMenu(0,menuFadeSeconds);
        }

        public IEnumerator PlayText()
        {
            CaptureScales();int generation=++effectGeneration;
            IsFinished=false;EffectStartedAt=Time.unscaledTime;SetTitleContent(true);
            float elapsed=0;
            try
            {
                while(generation==effectGeneration && elapsed<EffectDuration)
                {
                    ApplyRevealProgress(elapsed/EffectDuration);yield return null;
                    elapsed=Time.unscaledTime-EffectStartedAt;
                }
                if(generation==effectGeneration){ApplyRevealProgress(1);IsFinished=true;}
            }
            finally
            {
                if(generation==effectGeneration && !IsFinished){effectGeneration++;HideTitle();}
            }
        }

        void OnDisable(){effectGeneration++;CaptureScales();HideTitle();IsFinished=false;}
    }
}
