using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>One undistorted 16:9 presentation; surplus display space stays black and blocks input.</summary>
    [DefaultExecutionOrder(32000)]
    public sealed class GameAspectRatio : MonoBehaviour
    {
        private readonly Image[] borders=new Image[4];
        private const string OverlayName="16:9 · 검정 여백과 외부 입력 차단";
        private static readonly string[] BorderNames={"위","아래","왼쪽","오른쪽"};
        private Canvas overlay;
        private Vector2 lastSize;
        private int normalizeFrames;
        public Rect ActiveFrame { get; private set; }
        public static Rect Fit(float width,float height)
        {
            width=Mathf.Max(1,width);height=Mathf.Max(1,height);
            float scale=Mathf.Min(width/16f,height/9f);
            return new Rect((width-16*scale)/2,(height-9*scale)/2,16*scale,9*scale);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            if(FindAnyObjectByType<GameAspectRatio>()!=null)return;
            var root=new GameObject("Presentation · 16:9 고정 화면");
            DontDestroyOnLoad(root);root.AddComponent<GameAspectRatio>();
        }
        private void OnEnable(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;normalizeFrames=4;UpdateFrame();}
        private void OnDisable(){SceneManager.sceneLoaded-=Loaded;if(overlay!=null)overlay.gameObject.SetActive(false);}
        private void Loaded(Scene scene,LoadSceneMode mode){normalizeFrames=4;}
        private void Ensure()
        {
            // Hot reload preserves the generated hierarchy, but not the readonly reference array.
            // Rebind those children before deciding whether anything needs to be created.
            if(overlay==null){
                var existing=transform.Find(OverlayName);
                if(existing!=null)overlay=existing.GetComponent<Canvas>();
                if(overlay==null){
                    var root=existing!=null?existing.gameObject:new GameObject(OverlayName,typeof(RectTransform));
                    if(existing==null)root.transform.SetParent(transform,false);
                    overlay=root.AddComponent<Canvas>();
                }
            }
            overlay.gameObject.SetActive(true);overlay.renderMode=RenderMode.ScreenSpaceOverlay;overlay.sortingOrder=32767;
            if(overlay.GetComponent<GraphicRaycaster>()==null)overlay.gameObject.AddComponent<GraphicRaycaster>();
            for(int i=0;i<4;i++){
                if(borders[i]==null){
                    var existing=overlay.transform.Find(BorderNames[i]);
                    if(existing!=null)borders[i]=existing.GetComponent<Image>();
                    if(borders[i]==null){
                        var edge=existing!=null?existing.gameObject:new GameObject(BorderNames[i],typeof(RectTransform));
                        if(existing==null)edge.transform.SetParent(overlay.transform,false);
                        borders[i]=edge.AddComponent<Image>();
                    }
                }
                borders[i].color=Color.black;borders[i].raycastTarget=true;
                borders[i].rectTransform.anchorMin=borders[i].rectTransform.anchorMax=borders[i].rectTransform.pivot=new Vector2(0,1);
            }
        }
        private void LateUpdate()
        {
            if(lastSize!=new Vector2(Screen.width,Screen.height)){UpdateFrame();normalizeFrames=4;}
            if(normalizeFrames>0){NormalizeScalers();normalizeFrames--;}
        }
        private void UpdateFrame()
        {
            Ensure();lastSize=new Vector2(Screen.width,Screen.height);ActiveFrame=Fit(Screen.width,Screen.height);
            SetBorder(0,new Rect(0,0,Screen.width,ActiveFrame.yMin));
            SetBorder(1,new Rect(0,ActiveFrame.yMax,Screen.width,Screen.height-ActiveFrame.yMax));
            SetBorder(2,new Rect(0,ActiveFrame.yMin,ActiveFrame.xMin,ActiveFrame.height));
            SetBorder(3,new Rect(ActiveFrame.xMax,ActiveFrame.yMin,Screen.width-ActiveFrame.xMax,ActiveFrame.height));
        }
        private void SetBorder(int index,Rect rect)
        {
            var edge=borders[index];edge.gameObject.SetActive(rect.width>.05f&&rect.height>.05f);
            edge.rectTransform.anchoredPosition=new Vector2(rect.x,-rect.y);edge.rectTransform.sizeDelta=rect.size;
        }
        private static void NormalizeScalers()
        {
            foreach(var scaler in FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include))
                if(scaler.uiScaleMode==CanvasScaler.ScaleMode.ScaleWithScreenSize&&scaler.referenceResolution.y>0&&
                    Mathf.Abs(scaler.referenceResolution.x/scaler.referenceResolution.y-16f/9f)<.01f)ConstrainCanvas(scaler.GetComponent<Canvas>());
        }
        public static void ConstrainCanvas(Canvas canvas)
        {
            if(canvas==null||canvas.renderMode!=RenderMode.ScreenSpaceOverlay)return;
            var scaler=canvas.GetComponent<CanvasScaler>();if(scaler==null)return;
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            // Generated life/Core controls already project the centered 16:9 viewport into screen coordinates.
            foreach(var renderer in FindObjectsByType<SceneUiRenderer>(FindObjectsInactive.Include))if(renderer.canvas==canvas)return;
            if(canvas.GetComponent<LifeMenuView>()!=null||canvas.GetComponentInParent<SceneFlowCurtain>()!=null||canvas.transform.Find("16:9 · 화면 구성 영역")!=null)return;
            var children=new System.Collections.Generic.List<RectTransform>();foreach(Transform child in canvas.transform)if(child is RectTransform rect)children.Add(rect);
            var frame=new GameObject("16:9 · 화면 구성 영역",typeof(RectTransform)).GetComponent<RectTransform>();frame.SetParent(canvas.transform,false);
            frame.anchorMin=frame.anchorMax=frame.pivot=new Vector2(.5f,.5f);frame.anchoredPosition=Vector2.zero;frame.sizeDelta=scaler.referenceResolution;
            foreach(var rect in children){
                var min=rect.anchorMin;var max=rect.anchorMax;var pivot=rect.pivot;var position=rect.anchoredPosition3D;var size=rect.sizeDelta;var rotation=rect.localRotation;var scale=rect.localScale;
                rect.SetParent(frame,false);rect.anchorMin=min;rect.anchorMax=max;rect.pivot=pivot;rect.sizeDelta=size;rect.anchoredPosition3D=position;rect.localRotation=rotation;rect.localScale=scale;
            }
        }
    }
}
