using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class BootLogoView : MonoBehaviour
    {
        [Header("로고 이미지와 크기")]
        public Sprite sprite;
        public Vector2 size=new Vector2(1350,225);
        [Range(.1f,4)] public float scale=1;
        [HideInInspector] public float appear=1;
        [HideInInspector] public float hold=2;
        [HideInInspector] public float disappear=1;
        [Header("UI 오브젝트 연결")]
        public Image image;
        public CanvasGroup logo;
        private FlowSceneController flow;
        private float started;
        private bool finished,playing,backgroundRevealed;
        public void Begin(FlowSceneController controller) { flow=controller; started=Time.unscaledTime; finished=false; playing=true;backgroundRevealed=false; Apply(); if(logo!=null)logo.alpha=0; }
        public void Apply()
        {
            if(logo==null)return;
            var rect=logo.GetComponent<RectTransform>(); rect.sizeDelta=new Vector2(Mathf.Max(1,size.x),Mathf.Max(1,size.y)); rect.localScale=Vector3.one*Mathf.Max(.1f,scale);
            if(image!=null) { image.sprite=sprite; image.preserveAspect=true; image.enabled=sprite!=null; image.raycastTarget=false; }
            var text=logo.GetComponent<Text>(); if(text!=null)text.enabled=sprite==null;
        }
        private void Update()
        {
            if(GetComponentInParent<FlowSceneController>()?.TransitionPlan!=null)return;
            if(!playing || finished || flow==null || !flow.IsReady)return;
            if(!backgroundRevealed)
            {
                if(FlowScreenFade.Get().IsBusy) { logo.alpha=0;return; }
                backgroundRevealed=true;started=Time.unscaledTime;
            }
            float t=Time.unscaledTime-started;
            logo.alpha=1;
            // The logo stays visible for the hold time, then the title scene opens immediately.
            if(t>=hold) { finished=true; flow.ShowTitle(); }
        }
        private void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall+=()=> { if(this!=null && gameObject.scene.IsValid() && gameObject.scene.isLoaded)Apply(); };
#endif
        }
    }
}
