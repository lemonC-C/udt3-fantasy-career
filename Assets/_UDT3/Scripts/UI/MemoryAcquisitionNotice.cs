using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UDT3.DebugTools;
namespace UDT3.UI {
    public sealed class MemoryAcquisitionNotice : MonoBehaviour {
        private HalfMonthPlanPlayTest preparingLife;private bool prepared;
        private Action completed;private double ready,end;private bool dismissed;private Texture2D texture;private Sprite sprite;
        public bool Visible=>gameObject.activeSelf;
        public void Dismiss(){if(!dismissed&&Time.realtimeSinceStartupAsDouble>=ready){DialogueAdvanceAudio.Play();dismissed=true;}}
        public static void Show(MonoBehaviour caller,HalfMonthPlanPlayTest life,Action done){var root=new GameObject("Memory Acquisition Notice",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));var c=root.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=30000;var n=root.AddComponent<MemoryAcquisitionNotice>();n.completed=done;n.preparingLife=life;n.Build(life.sceneUi!=null?life.sceneUi.fallbackFont:null);}
        private void Build(Font font){
            var root=GetComponent<RectTransform>();var black=Box("Black",root,Vector2.zero,Vector2.one,Color.black);black.raycastTarget=true;var b=black.gameObject.AddComponent<Button>();b.targetGraphic=black;b.onClick.AddListener(Dismiss);
            var panel=Box("Notice Panel",root,new Vector2(.28f,.44f),new Vector2(.72f,.56f),new Color(.98f,.98f,.95f));texture=GameGuiTheme.CreateTexture(Color.white,true,20);sprite=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(20,20,20,20));panel.sprite=sprite;panel.type=Image.Type.Sliced;
            var text=new GameObject("Text",typeof(RectTransform),typeof(Text));var tr=text.GetComponent<RectTransform>();tr.SetParent(panel.transform,false);tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;var label=text.GetComponent<Text>();label.font=font!=null?font:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.fontSize=Mathf.Max(14,Mathf.RoundToInt(Screen.height*28f/1080));label.color=new Color(.2f,.26f,.23f);label.alignment=TextAnchor.MiddleCenter;label.text="기억카드를 획득했습니다.";label.raycastTarget=false;
            ready=end=double.PositiveInfinity;StartCoroutine(Wait());
        }
        private void OnGUI(){
            if(prepared)return;
            preparingLife.PreparePostProloguePresentation();prepared=true;
            ready=Time.realtimeSinceStartupAsDouble+.25;end=Time.realtimeSinceStartupAsDouble+5;
        }
        private Image Box(string name,Transform parent,Vector2 min,Vector2 max,Color color){var go=new GameObject(name,typeof(RectTransform),typeof(Image));var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;var i=go.GetComponent<Image>();i.color=color;i.raycastTarget=false;return i;}
        private IEnumerator Wait(){while(!dismissed&&Time.realtimeSinceStartupAsDouble<end)yield return null;transform.Find("Notice Panel").gameObject.SetActive(false);yield return new WaitForSecondsRealtime(1);completed?.Invoke();Destroy(gameObject);}
        private void OnDestroy(){if(sprite!=null)Destroy(sprite);if(texture!=null)Destroy(texture);}
    }
}
