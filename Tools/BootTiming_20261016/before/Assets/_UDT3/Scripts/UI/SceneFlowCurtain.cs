using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
    // One persistent curtain spans scene loads; local scene plans never create a second one.
    public sealed class SceneFlowCurtain : MonoBehaviour {
        Image image;
        public bool IsAnimating { get; private set; }
        public float Alpha => image==null?0:image.color.a;
        public static SceneFlowCurtain Get() {
            var root=FlowSession.Get();return root.GetComponent<SceneFlowCurtain>()??root.gameObject.AddComponent<SceneFlowCurtain>();
        }
        void Ensure() {
            if(image!=null)return;
            var go=new GameObject("공통 · 검정 전환막 [실행 중 생성]",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            go.transform.SetParent(transform,false);
            var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
            var cover=new GameObject("검정막 · 입력 보호",typeof(RectTransform),typeof(Image));cover.transform.SetParent(go.transform,false);
            var rect=cover.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            image=cover.GetComponent<Image>();image.color=Color.clear;image.raycastTarget=false;
        }
        public void Set(float alpha) {Ensure();image.color=new Color(0,0,0,Mathf.Clamp01(alpha));image.raycastTarget=IsAnimating||alpha>0;}
        public void Block(bool value){Ensure();image.raycastTarget=value||Alpha>0;}
        public void Cancel(){IsAnimating=false;Set(0);Block(false);}
        public IEnumerator Fade(float alpha,float seconds,AnimationCurve curve) {
            Ensure();IsAnimating=true;float from=Alpha;float elapsed=0;
            while(elapsed<seconds){elapsed+=Time.unscaledDeltaTime;Set(Mathf.Lerp(from,alpha,curve.Evaluate(Mathf.Clamp01(elapsed/seconds))));yield return null;}
            Set(alpha);IsAnimating=false;
        }
    }
}
