using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class FlowScreenFade : MonoBehaviour
    {
        [Min(0)] public float fadeOutSeconds=0, fadeInSeconds=0;
        [SerializeField] private float opacity;
        [SerializeField] private Image overlay;
        private bool initialBlackHeld;
        public bool IsBusy { get; private set; }
        public float Opacity => opacity;
        public static event Action InitialBlackFrameRendered;
        public static FlowScreenFade Get()
        {
            var session=FlowSession.Get(); var fade=session.GetComponent<FlowScreenFade>();
            return fade!=null ? fade : session.gameObject.AddComponent<FlowScreenFade>();
        }
        private void Awake()
        {
            var canvasObject=new GameObject("Black Fade · 전환 중 입력 차단",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform,false);
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=32767;
            var imageObject=new GameObject("Black Overlay",typeof(RectTransform),typeof(Image)); imageObject.transform.SetParent(canvasObject.transform,false);
            var rect=imageObject.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
            overlay=imageObject.GetComponent<Image>(); SetOpacity(0);
        }
        private void OnEnable()
        {
            if(overlay==null||opacity<=0||IsBusy) return;
            IsBusy=true; StartCoroutine(RevealRoutine());
        }
        public void HoldBlack(){initialBlackHeld=false;IsBusy=false;SetOpacity(0);} public void Reveal(){StopAllCoroutines();initialBlackHeld=false;IsBusy=false;SetOpacity(0);} public bool Transition(Action switchScreen){StopAllCoroutines();IsBusy=false;SetOpacity(0);switchScreen();return true;} private IEnumerator RevealRoutine(){IsBusy=false;SetOpacity(0);yield break;} private IEnumerator FadeTo(float target,float seconds)
        {
            float start=opacity,elapsed=0;
            while(elapsed<seconds) { elapsed+=Time.unscaledDeltaTime; SetOpacity(Mathf.Lerp(start,target,Mathf.Clamp01(elapsed/seconds))); yield return null; }
            SetOpacity(target);
        }
        private void SetOpacity(float value)
        {
            opacity=value;
            if(overlay==null) return;
            overlay.color=new Color(0,0,0,value); overlay.raycastTarget=IsBusy || value>0; overlay.gameObject.SetActive(IsBusy||value>0);
        }
        private void OnGUI()
        {
            if(opacity<=0) return;
            int depth=GUI.depth; var color=GUI.color; var matrix=GUI.matrix;
            GUI.depth=-32768; GUI.matrix=Matrix4x4.identity; GUI.color=new Color(0,0,0,opacity);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.depth=depth; GUI.color=color; GUI.matrix=matrix;
        }
    }
}
