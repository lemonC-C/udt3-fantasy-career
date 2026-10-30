using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class TitleLogoEntrance : MonoBehaviour
    {
        [Header("타이틀 이미지 · 위치와 크기는 각 RectTransform에서 조정")]
        public Image expeditionLogo,gameNameLogo,questionMark;
        [Header("등장 순서와 시간")]
        [HideInInspector] public float gameNameDelay=.22f;
        [HideInInspector] public float questionDelay=.55f;
        [Min(0)] public float firstLogoWait=2;
        [Min(0)] public float betweenLogoDelay=.5f;
        [Min(0)] public float beforeQuestionDelay=1;
        [Min(0)] public float menuDelay=1;
        [Min(.01f)] public float menuFadeSeconds=1;
        [Min(.01f)] public float stampSeconds=.35f,questionSeconds=.75f;
        [Header("물음표 · 시계방향 회전과 튀어나오기")]
        public float clockwiseDegrees=300f;
        [Tooltip("스프라이트 안의 축. (0,0)은 왼쪽 아래, (1,1)은 오른쪽 위")]
        public Vector2 questionDotOrigin=new Vector2(.5f,.16f);
        [Min(.01f)] public float questionPopSeconds=.18f;
        [Range(.1f,.9f)] public float rotationArrivalRatio=.55f;
        [Range(0,25)] public float settleDegrees=9f;
        [Range(1,4)] public float settleCycles=2f;
        [HideInInspector] public float bounceDistance=45f;
        public bool IsFinished { get; private set; }
        double startedAt=-1;
        public float Elapsed => startedAt<0 ? -1 : (float)(Time.realtimeSinceStartupAsDouble-startedAt);
        CanvasGroup expeditionGroup,nameGroup,questionGroup;
        Vector3 expeditionScale,nameScale,questionScale;
        Vector2 questionPosition;
        Quaternion questionRotation;
        Vector3 questionLocalOrigin,questionFinalOrigin;
        void Awake()
        {
            expeditionGroup=Group(expeditionLogo);nameGroup=Group(gameNameLogo);questionGroup=Group(questionMark);
            expeditionScale=expeditionLogo.rectTransform.localScale;nameScale=gameNameLogo.rectTransform.localScale;questionScale=questionMark.rectTransform.localScale;
            questionPosition=questionMark.rectTransform.anchoredPosition;questionRotation=questionMark.rectTransform.localRotation;
            Rect drawn=questionMark.rectTransform.rect;
            if(questionMark.preserveAspect && questionMark.sprite!=null)
            {
                float aspect=questionMark.sprite.rect.width/questionMark.sprite.rect.height;Vector2 center=drawn.center;
                if(drawn.width/drawn.height>aspect)drawn.width=drawn.height*aspect;else drawn.height=drawn.width/aspect;
                drawn.position=center-drawn.size*.5f;
            }
            questionLocalOrigin=new Vector3(drawn.x+drawn.width*questionDotOrigin.x,drawn.y+drawn.height*questionDotOrigin.y,0);
            questionFinalOrigin=questionRotation*Vector3.Scale(questionScale,questionLocalOrigin);
            expeditionGroup.alpha=nameGroup.alpha=questionGroup.alpha=0;
        }
        static CanvasGroup Group(Image image)
        {
            var group=image.GetComponent<CanvasGroup>();if(group==null)group=image.gameObject.AddComponent<CanvasGroup>();
            group.interactable=group.blocksRaycasts=false;image.raycastTarget=false;return group;
        }
        IEnumerator Start()
        {
            var flow=GetComponentInParent<FlowSceneController>();
            while(flow!=null && (!flow.IsReady || FlowScreenFade.Get().IsBusy))yield return null;
            if(firstLogoWait>0)yield return new WaitForSecondsRealtime(firstLogoWait);
            float gameNameDelay=betweenLogoDelay,questionDelay=betweenLogoDelay+beforeQuestionDelay;
            startedAt=Time.realtimeSinceStartupAsDouble;
            float end=Mathf.Max(stampSeconds,gameNameDelay+stampSeconds,questionDelay+questionSeconds);
            for(float t=0;t<end;t+=Time.unscaledDeltaTime)
            {
                Stamp(expeditionLogo,expeditionGroup,expeditionScale,t);
                Stamp(gameNameLogo,nameGroup,nameScale,t-gameNameDelay);
                float q=(t-questionDelay)/Mathf.Max(.01f,questionSeconds);
                if(q>=0)
                {
                    float elapsed=t-questionDelay;
                    q=Mathf.Clamp01(q);questionGroup.alpha=elapsed>0 ? 1 : 0;
                    float pop=Mathf.Clamp01(elapsed/Mathf.Min(questionPopSeconds,questionSeconds));
                    float back=1+2.70158f*Mathf.Pow(pop-1,3)+1.70158f*Mathf.Pow(pop-1,2);
                    float arrival=Mathf.Clamp(rotationArrivalRatio,.1f,.9f);
                    float angle;
                    if(q<arrival)angle=Mathf.Lerp(clockwiseDegrees,-settleDegrees,Mathf.SmoothStep(0,1,q/arrival));
                    else { float settle=(q-arrival)/(1-arrival);angle=-settleDegrees*Mathf.Cos(settle*Mathf.PI*2*settleCycles)*Mathf.Pow(1-settle,2); }
                    var rect=questionMark.rectTransform;
                    rect.localScale=questionScale*Mathf.Max(0,back);
                    rect.localRotation=questionRotation*Quaternion.Euler(0,0,angle);
                    Vector3 animatedOrigin=rect.localRotation*Vector3.Scale(rect.localScale,questionLocalOrigin);
                    // Keep the dot fixed without changing the authored pivot or final pose.
                    rect.anchoredPosition=questionPosition+(Vector2)(questionFinalOrigin-animatedOrigin);
                }
                yield return null;
            }
            expeditionGroup.alpha=nameGroup.alpha=questionGroup.alpha=1;
            expeditionLogo.rectTransform.localScale=expeditionScale;gameNameLogo.rectTransform.localScale=nameScale;questionMark.rectTransform.localScale=questionScale;
            questionMark.rectTransform.localRotation=questionRotation;questionMark.rectTransform.anchoredPosition=questionPosition;IsFinished=true;
            var title=flow!=null ? flow.GetComponentInChildren<TitleScreenView>(true) : null;
            if(title!=null)yield return title.RevealInitialMenu(menuDelay,menuFadeSeconds);
        }
        void Stamp(Image image,CanvasGroup group,Vector3 scale,float seconds)
        {
            if(seconds<0)return;group.alpha=1;float t=Mathf.Clamp01(seconds/Mathf.Max(.01f,stampSeconds));
            float amount=t<.72f ? Mathf.Lerp(1.65f,.94f,Mathf.SmoothStep(0,1,t/.72f)) : Mathf.Lerp(.94f,1,Mathf.SmoothStep(0,1,(t-.72f)/.28f));
            image.rectTransform.localScale=scale*amount;
        }
    }
}