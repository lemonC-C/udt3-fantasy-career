using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
    // One persistent curtain spans scene loads; local scene plans never create a second one.
    public sealed class SceneFlowCurtain : MonoBehaviour {
        Image image;
        bool inputBlockRequested;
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
        void RefreshInputBlock(){image.raycastTarget=inputBlockRequested||IsAnimating||Alpha>0;}
        public void Set(float alpha) {Ensure();image.color=new Color(0,0,0,Mathf.Clamp01(alpha));RefreshInputBlock();}
        public void Block(bool value){Ensure();inputBlockRequested=value;RefreshInputBlock();}
        public void Cancel(){IsAnimating=false;inputBlockRequested=false;Set(0);}
        public IEnumerator Fade(float alpha,float seconds,AnimationCurve curve) {
            Ensure();IsAnimating=true;float from=Alpha;float elapsed=0;
            while(elapsed<seconds){Set(Mathf.Lerp(from,alpha,curve.Evaluate(Mathf.Clamp01(elapsed/seconds))));yield return null;elapsed+=Time.unscaledDeltaTime;}
            // Recompute raycast blocking after animation ownership ends. An invisible
            // curtain must release the pointer unless the route explicitly holds it.
            IsAnimating=false;Set(alpha);
        }
    }
}
