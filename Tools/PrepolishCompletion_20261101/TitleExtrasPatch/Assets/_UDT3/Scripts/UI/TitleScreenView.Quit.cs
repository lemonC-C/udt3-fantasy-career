using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
 public sealed partial class TitleScreenView {
  GameObject quitDialog;Button titleQuitButton;Font quitFont;Texture2D quitTexture;Sprite quitSprite;
  public bool IsQuitConfirmationOpen=>quitDialog!=null&&quitDialog.activeSelf;
  public bool QuitRequested{get;private set;}
  void InitializeQuitButton(){foreach(var b in titlePanel.GetComponentsInChildren<Button>(true))if(b.name=="Quit"){titleQuitButton=b;b.interactable=true;var label=b.GetComponentInChildren<Text>();if(label!=null){label.color=GameGuiTheme.Ink;quitFont=label.font;}b.onClick.RemoveListener(ShowQuitConfirmation);b.onClick.AddListener(ShowQuitConfirmation);}}
  public void ShowQuitConfirmation(){if(IsMenuTransitioning||IsQuitConfirmationOpen)return;if(quitDialog==null)BuildQuitDialog();quitDialog.SetActive(true);menuGroup.interactable=menuGroup.blocksRaycasts=false;}
  public void CancelQuit(){if(quitDialog!=null)quitDialog.SetActive(false);if(menuGroup!=null)menuGroup.interactable=menuGroup.blocksRaycasts=true;}
  public void ConfirmQuit(){if(!IsQuitConfirmationOpen)return;QuitRequested=true;
#if UNITY_EDITOR
   if(Application.isPlaying)UnityEditor.EditorApplication.isPlaying=false;
#else
   Application.Quit();
#endif
  }
  RectTransform QuitRect(string name,Transform parent,Vector2 min,Vector2 max){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
  Text QuitLabel(string value,Transform parent,Vector2 min,Vector2 max,int size,Color color){var r=QuitRect(value,parent,min,max);var t=r.gameObject.AddComponent<Text>();t.font=quitFont!=null?quitFont:feedback.font;t.text=value;t.fontSize=size;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;return t;}
  void QuitChoice(string caption,Transform parent,Vector2 min,Vector2 max,Color color,UnityEngine.Events.UnityAction action){var r=QuitRect("종료 · "+caption,parent,min,max);var image=r.gameObject.AddComponent<Image>();image.color=new Color(1,1,1,.9f);image.sprite=quitSprite;image.type=Image.Type.Sliced;var button=r.gameObject.AddComponent<Button>();var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.92f,.92f,.92f);colors.pressedColor=new Color(.78f,.78f,.78f);colors.selectedColor=Color.white;button.colors=colors;button.navigation=new Navigation{mode=Navigation.Mode.None};button.onClick.AddListener(action);r.gameObject.AddComponent<FlowButtonPressFeedback>();QuitLabel(caption,r,Vector2.zero,Vector2.one,26,new Color(.32f,.35f,.33f));}
  void BuildQuitDialog(){
   quitTexture=GameGuiTheme.CreateTexture(Color.white,true,12);quitSprite=Sprite.Create(quitTexture,new Rect(0,0,64,64),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(12,12,12,12));
   quitDialog=new GameObject("타이틀 · 게임 종료 확인",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var canvas=quitDialog.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=400;var scale=quitDialog.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;GameAspectRatio.ConstrainCanvas(canvas);
   var shade=QuitRect("종료 확인 Dim",quitDialog.transform,Vector2.zero,Vector2.one).gameObject.AddComponent<Image>();shade.color=new Color(0,0,0,.65f);
   var panel=QuitRect("종료 확인 팝업",quitDialog.transform,new Vector2(.31f,.38f),new Vector2(.69f,.62f));var paper=panel.gameObject.AddComponent<Image>();paper.sprite=quitSprite;paper.type=Image.Type.Sliced;paper.color=new Color(1,1,1,.94f);QuitLabel("게임을 그만하겠습니까?",panel,new Vector2(.06f,.48f),new Vector2(.94f,.93f),28,GameGuiTheme.Ink);
   QuitChoice("예",panel,new Vector2(.08f,.1f),new Vector2(.47f,.38f),GameUiPalette.Navy,ConfirmQuit);QuitChoice("아니오",panel,new Vector2(.53f,.1f),new Vector2(.92f,.38f),GameUiPalette.Blue,CancelQuit);
  }
  void OnDestroy(){DisposeExtraMenus();DisposeMusicRoom();if(quitDialog!=null)Destroy(quitDialog);if(quitSprite!=null)Destroy(quitSprite);if(quitTexture!=null)Destroy(quitTexture);}
 }
}
