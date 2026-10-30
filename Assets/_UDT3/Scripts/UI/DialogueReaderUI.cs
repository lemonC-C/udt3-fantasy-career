using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace UDT3.UI {
 public sealed class DialogueReaderUI:MonoBehaviour {
  [Serializable] public sealed class Entry {
   public string identity,speaker,text,npcId;public bool isPlayer;
   public Sprite portrait;public Rect faceCrop;
  }
  const int LogDialogueFontSize=22,LogNarrationFontSize=21;
  static readonly Rect DefaultFaceCrop=new Rect(.25f,.035f,.5f,.25f);
  static NpcMediaCatalog sharedPortraits;
  static DialogueReaderUI instance;
  public static DialogueReaderUI Existing=>instance;
  public readonly List<Entry> History=new List<Entry>();
  public bool AutoOn{get;private set;} public bool Skipping{get;private set;}
  public bool LogOpen=>log!=null&&log.activeSelf;
  public static bool ModalOpen=>instance!=null&&(instance.LogOpen||instance.confirm!=null&&instance.confirm.activeSelf);
  public static bool BlocksPointer {
   get{if(instance==null)return false;if(ModalOpen||Time.frameCount<=instance.suppressedFrame)return true;
    var touch=Touchscreen.current?.primaryTouch;Vector2 p=touch!=null&&touch.press.isPressed?touch.position.ReadValue():Mouse.current!=null?Mouse.current.position.ReadValue():new Vector2(-1,-1);
    return instance.toolbar!=null&&instance.toolbar.gameObject.activeInHierarchy&&RectTransformUtility.RectangleContainsScreenPoint(instance.toolbar,p,null);
   }
  }
  UnityEngine.Object owner;string identity,speaker,full,lastIdentity,npcId;bool complete,ready,isPlayer;Sprite portrait;Rect faceCrop;Action reveal,advance;float builtLogWidth=-1;
  // Explicit Unity references keep recorded portraits alive while their source scene is unloaded.
  [SerializeField] List<Sprite> retainedPortraits=new List<Sprite>();
  Sprite portraitCircle;
  int boundFrame=-10,choiceFrame=-10,suppressedFrame=-10;float completedAt=-1,nextSkip;Canvas canvas;RectTransform toolbar;GameObject log,confirm;RectTransform content;ScrollRect logScroll;Font font;Image autoImage;Button autoButton,skipButton;Texture2D panelTexture;Sprite panelSprite;readonly List<Texture2D> ownedTextures=new List<Texture2D>();readonly List<Sprite> ownedSprites=new List<Sprite>();
  static DialogueReaderUI Get(){if(instance!=null)return instance;var go=new GameObject("대화 도구 · 자동·로그·스킵");DontDestroyOnLoad(go);instance=go.AddComponent<DialogueReaderUI>();instance.Build();SceneManager.activeSceneChanged+=instance.SceneChanged;return instance;}
  public static void Bind(UnityEngine.Object owner,string key,string speaker,string full,bool complete,bool ready,Action reveal,Action advance,Rect panel,Vector2 size,bool isPlayer=false,string npcId="",Sprite portrait=null,Rect? faceCrop=null){
   var ui=Get();ui.owner=owner;ui.boundFrame=Time.frameCount;ui.speaker=speaker??"";ui.full=full??"";ui.complete=complete;ui.ready=ready;ui.isPlayer=isPlayer||IsPlayerSpeaker(npcId,speaker);ui.reveal=reveal;ui.advance=advance;
   ui.npcId=ui.isPlayer?"":npcId??"";ui.portrait=ui.isPlayer?null:portrait;ui.faceCrop=ValidFaceCrop(faceCrop??DefaultFaceCrop);
   if(ui.identity!=key){ui.identity=key;ui.completedAt=-1;}
   if(complete){if(ui.completedAt<0)ui.completedAt=Time.unscaledTime;ui.Record();}
   ui.PlaceHeaderToolbar(size);
  }
  // Keep the same dialogue owner alive while its current line finishes a sound fade
  // or hands off to the next authored page. This never advances gameplay by itself.
  public static void Hold(UnityEngine.Object owner){
   if(instance==null||owner==null||instance.owner!=owner)return;
   instance.boundFrame=Time.frameCount;instance.ready=false;
  }
  // Authored identity wins over display text: a player can share an NPC's name.
  public static bool IsPlayerSpeaker(string speakerId,string speaker,string playerName=null){
   if(!string.IsNullOrWhiteSpace(speakerId))return string.Equals(speakerId.Trim(),"PLAYER",StringComparison.Ordinal);
   string label=(speaker??"").Trim();
   return label=="PLAYER"||label=="나"||label=="[PLAYER_NAME]"||
    !string.IsNullOrWhiteSpace(playerName)&&string.Equals(label,playerName.Trim(),StringComparison.Ordinal);
  }
  public static void PauseAtChoice(){if(instance==null)return;instance.boundFrame=Time.frameCount;instance.choiceFrame=Time.frameCount;instance.Skipping=false;instance.ready=false;instance.confirm.SetActive(false);}
  public static void PauseAtChoice(Rect panel,Vector2 size){var ui=Get();if(ui.owner==null)ui.owner=ui;PauseAtChoice();if(panel.width<=0)panel=DialogueVisuals.Panel(size,false);ui.PlaceHeaderToolbar(size);}
  void PlaceHeaderToolbar(Vector2 size){var menu=UiAccentPalette.HeaderMenuRect(size);toolbar.pivot=Vector2.one;toolbar.anchorMin=toolbar.anchorMax=new Vector2(menu.xMin/size.x,1-menu.y/size.y);toolbar.anchoredPosition=new Vector2(-12,0);}
  public static void PlaceChoiceToolbar(Rect popup,Vector2 size){if(instance!=null)instance.PlaceHeaderToolbar(size);}
  public static void ClearHistory(){if(instance==null)return;instance.History.Clear();instance.retainedPortraits.Clear();instance.portrait=null;instance.ClearLogRows();instance.lastIdentity=null;instance.AutoOn=instance.Skipping=false;instance.CloseModal();}
  void SceneChanged(Scene before,Scene after){if(after.name=="01_Title"||after.name=="02_CharacterCreation")ClearHistory();}
  void Record(){
   if(string.IsNullOrEmpty(identity)||string.IsNullOrEmpty(full)||lastIdentity==identity)return;
   lastIdentity=identity;
   bool player=isPlayer||IsPlayerSpeaker(npcId,speaker);
   bool narration=IsNarration(speaker,player);
   var image=narration||player?null:portrait;
   History.Add(new Entry{identity=identity,speaker=speaker,text=full,isPlayer=player,npcId=narration||player?"":npcId,portrait=image,faceCrop=faceCrop});
   if(image!=null&&!retainedPortraits.Contains(image))retainedPortraits.Add(image);
   if(History.Count>400){History.RemoveAt(0);retainedPortraits.RemoveAll(sprite=>!History.Exists(entry=>entry.portrait==sprite));}
  }
  // Look up media by authored identity only. The displayed name may also be the player's name.
  public static NpcMediaEntry FindPortraitMedia(string id,NpcMediaCatalog primary=null){
   if(string.IsNullOrEmpty(id)||id=="PLAYER")return null;
   var entry=primary?.Find(id);if(entry!=null)return entry;
   if(sharedPortraits==null)sharedPortraits=Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits");
   return sharedPortraits?.Find(id);
  }
  static bool IsNarration(string name,bool player)=>!player&&(string.IsNullOrWhiteSpace(name)||name=="나레이션");
  static Rect ValidFaceCrop(Rect crop){
   if(crop.width<=0||crop.height<=0)return DefaultFaceCrop;
   float x=Mathf.Clamp01(crop.x),y=Mathf.Clamp01(crop.y);
   return new Rect(x,y,Mathf.Min(crop.width,1-x),Mathf.Min(crop.height,1-y));
  }
  void LateUpdate(){
   bool live=owner!=null&&Time.frameCount-boundFrame<=1;toolbar.gameObject.SetActive(live&&(ready||Time.frameCount-choiceFrame<=1));canvas.enabled=live;
   if(!live){Skipping=false;return;}
   if(LogOpen&&Mathf.Abs(logScroll.viewport.rect.width-builtLogWidth)>.5f)RebuildLog();
   if(Keyboard.current?.escapeKey.wasPressedThisFrame==true&&ModalOpen)CloseModal();
   autoButton.interactable=skipButton.interactable=Time.frameCount-choiceFrame>1;
   autoImage.color=AutoOn?GameUiPalette.Blue:Color.white;
   TickAutomaticPlayback(Application.isFocused);
  }
  void TickAutomaticPlayback(bool focused){
   if(!ready||Time.frameCount-choiceFrame<=1||ModalOpen||Time.frameCount<=suppressedFrame||!focused)return;
   var menu=FindAnyObjectByType<LifeMenuView>();if(menu!=null&&menu.IsOpen)return;
   if(Skipping&&Time.unscaledTime>=nextSkip){nextSkip=Time.unscaledTime+.16f;if(complete)advance?.Invoke();else reveal?.Invoke();}
   else if(AutoOn&&complete&&completedAt>=0&&Time.unscaledTime-completedAt>=Mathf.Clamp(1.1f+full.Length*.035f,1.3f,4.5f))advance?.Invoke();
  }
  public void OpenLog(){Suppress();Skipping=false;log.SetActive(true);RebuildLog();}
  void CloseModal(){log.SetActive(false);confirm.SetActive(false);Suppress();completedAt=Time.unscaledTime;}
  void Suppress(){suppressedFrame=Time.frameCount+2;}
  void Build(){
   var typography=Resources.FindObjectsOfTypeAll<GameTypography>();font=typography.Length>0?typography[0].InterfaceFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
   canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=240;
   var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;gameObject.AddComponent<GraphicRaycaster>();GameAspectRatio.ConstrainCanvas(canvas);
   panelTexture=GameGuiTheme.CreateTexture(Color.white,true,12);panelSprite=Sprite.Create(panelTexture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(12,12,12,12));
   toolbar=Rect("대사창 우측 상단 도구",transform,Vector2.one,Vector2.one);toolbar.pivot=new Vector2(1,0);toolbar.sizeDelta=new Vector2(179.2f,51.2f);
   autoImage=IconButton("자동 진행",toolbar,0,()=>{Suppress();AutoOn=!AutoOn;Skipping=false;completedAt=Time.unscaledTime;});
   autoButton=autoImage.GetComponent<Button>();
   IconButton("대화 로그",toolbar,1,OpenLog);var skipImage=IconButton("스킵",toolbar,2,()=>{Suppress();if(Skipping){Skipping=false;return;}confirm.SetActive(true);});
   skipButton=skipImage.GetComponent<Button>();
   log=Overlay("대화 로그 팝업");var logPanel=Panel("로그 종이",log.transform,new Vector2(.335f,.12f),new Vector2(.665f,.86f));logPanel.color=GameUiPalette.Alpha(Color.white,.94f);Label("대화 로그",logPanel.transform,new Vector2(.06f,.90f),new Vector2(.94f,.98f),30,TextAnchor.MiddleLeft);
   var view=Rect("로그 스크롤",logPanel.transform,new Vector2(.055f,.145f),new Vector2(.945f,.885f));view.gameObject.AddComponent<RectMask2D>();var scroll=view.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=42;var hit=view.gameObject.AddComponent<Image>();hit.color=Color.clear;
   content=Rect("읽은 대화",view,new Vector2(0,1),new Vector2(1,1));content.pivot=new Vector2(.5f,1);var layout=content.gameObject.AddComponent<VerticalLayoutGroup>();layout.spacing=20;layout.padding=new RectOffset(2,2,12,16);layout.childControlHeight=layout.childControlWidth=true;layout.childForceExpandHeight=false;var fitter=content.gameObject.AddComponent<ContentSizeFitter>();fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;scroll.viewport=view;scroll.content=content;logScroll=scroll;
   LogFooterButton(logPanel.transform);
   confirm=Overlay("스킵 확인 팝업");var panel=Panel("스킵 확인",confirm.transform,new Vector2(.31f,.39f),new Vector2(.69f,.62f));Label("다음 선택지까지 대화를 넘길까요?",panel.transform,new Vector2(.06f,.49f),new Vector2(.94f,.94f),28,TextAnchor.MiddleCenter);TextButton("스킵",panel.transform,new Vector2(.09f,.1f),new Vector2(.47f,.4f),()=>{Suppress();AutoOn=false;Skipping=true;nextSkip=Time.unscaledTime+.1f;confirm.SetActive(false);});TextButton("취소",panel.transform,new Vector2(.53f,.1f),new Vector2(.91f,.4f),CloseModal);
   log.SetActive(false);confirm.SetActive(false);
  }
  Image IconButton(string name,RectTransform parent,int index,Action action){var r=Rect("대화 · "+name,parent,Vector2.zero,Vector2.zero);r.pivot=Vector2.zero;r.anchoredPosition=new Vector2(index*64,0);r.sizeDelta=new Vector2(51.2f,51.2f);var image=r.gameObject.AddComponent<Image>();image.sprite=panelSprite;image.type=Image.Type.Sliced;image.color=GameUiPalette.Alpha(Color.white,.96f);var b=r.gameObject.AddComponent<Button>();BlueBackgroundForeground.Attach(r.gameObject);r.gameObject.AddComponent<FlowButtonPressFeedback>();b.onClick.AddListener(()=>action());var icon=Rect("아이콘 · "+name,r,new Vector2(.16f,.16f),new Vector2(.84f,.84f));var ii=icon.gameObject.AddComponent<Image>();var texture=DialogueVisuals.Icon(index,true);ownedTextures.Add(texture);var sprite=Sprite.Create(texture,new Rect(0,0,96,96),new Vector2(.5f,.5f));ownedSprites.Add(sprite);ii.sprite=sprite;ii.color=GameUiPalette.Navy;ii.raycastTarget=false;return image;}
  GameObject Overlay(string name){var r=Rect(name,transform,Vector2.zero,Vector2.one);var image=r.gameObject.AddComponent<Image>();image.color=new Color(0,0,0,.65f);return r.gameObject;}
  Image Panel(string name,Transform parent,Vector2 min,Vector2 max){var r=Rect(name,parent,min,max);var i=r.gameObject.AddComponent<Image>();i.sprite=panelSprite;i.type=Image.Type.Sliced;i.color=new Color(.98f,.97f,.94f,1);return i;}
  Text Label(string value,Transform parent,Vector2 min,Vector2 max,int size,TextAnchor anchor){var r=Rect(value,parent,min,max);var text=r.gameObject.AddComponent<Text>();text.font=font;text.text=value;text.fontSize=size;text.color=GameGuiTheme.Ink;text.alignment=anchor;text.raycastTarget=false;return text;}
  void TextButton(string value,Transform parent,Vector2 min,Vector2 max,Action action){var p=Panel(value,parent,min,max);p.color=GameGuiTheme.ButtonColor;BlueBackgroundForeground.Attach(p.gameObject);p.gameObject.AddComponent<Button>().onClick.AddListener(()=>action());p.gameObject.AddComponent<FlowButtonPressFeedback>();Label(value,p.transform,Vector2.zero,Vector2.one,25,TextAnchor.MiddleCenter);}
  void LogFooterButton(Transform parent){
   var image=Panel("닫기",parent,new Vector2(.25f,.03f),new Vector2(.75f,.105f));image.color=GameUiPalette.Alpha(Color.white,.94f);
   var button=image.gameObject.AddComponent<Button>();var colors=button.colors;colors.normalColor=colors.selectedColor=Color.white;colors.highlightedColor=new Color(.90f,.91f,.93f,1);colors.pressedColor=new Color(.82f,.84f,.88f,1);button.colors=colors;button.onClick.AddListener(CloseModal);
   Label("닫기",image.transform,Vector2.zero,Vector2.one,25,TextAnchor.MiddleCenter).color=GameUiPalette.Navy;image.gameObject.AddComponent<FlowButtonPressFeedback>();
  }
  static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
  void RebuildLog(){
   ClearLogRows();
   Canvas.ForceUpdateCanvases();builtLogWidth=logScroll.viewport.rect.width;float width=Mathf.Max(80,builtLogWidth-4);
   if(History.Count==0)LogMessage(new Entry{text="아직 읽은 대화가 없습니다."},width);
   foreach(var entry in History)LogMessage(entry,width);
   LayoutRebuilder.ForceRebuildLayoutImmediate(content);Canvas.ForceUpdateCanvases();content.anchoredPosition=Vector2.zero;logScroll.verticalNormalizedPosition=0;
  }
  void ClearLogRows(){if(content==null)return;for(int i=content.childCount-1;i>=0;i--){content.GetChild(i).gameObject.SetActive(false);Destroy(content.GetChild(i).gameObject);}}
  void LogMessage(Entry entry,float width){
   bool player=entry.isPlayer||IsPlayerSpeaker(entry.npcId,entry.speaker),narration=IsNarration(entry.speaker,player);string name=narration?"나레이션":entry.speaker;
   const float avatarSize=56,avatarGap=12,headingHeight=30;
   float side=narration?.5f:player?1:0;
   float inset=!player&&!narration?avatarSize+avatarGap:0;
   float messageWidth=width-inset;
   var row=Rect("기록 · "+name,content,new Vector2(0,1),Vector2.one);
   if(!narration&&!player){
    var heading=Label(name,row,new Vector2(side,1),new Vector2(side,1),21,player?TextAnchor.UpperRight:TextAnchor.UpperLeft);heading.name="발화자";heading.supportRichText=false;heading.fontStyle=FontStyle.Bold;heading.color=GameUiPalette.Navy;heading.rectTransform.pivot=new Vector2(side,1);heading.rectTransform.sizeDelta=new Vector2(messageWidth,headingHeight);heading.rectTransform.anchoredPosition=new Vector2(inset,0);
    if(!player)LogPortrait(entry,row,avatarSize);
   }
   var bubble=Panel(narration?"나레이션 말풍선":player?"내 말풍선":"말풍선",row,new Vector2(side,1),new Vector2(side,1));bubble.raycastTarget=false;bubble.color=player?GameUiPalette.Blue:GameUiPalette.Alpha(GameUiPalette.Navy,narration?.045f:.075f);var bubbleRect=bubble.rectTransform;bubbleRect.pivot=new Vector2(side,1);bubbleRect.anchoredPosition=new Vector2(inset,narration||player?0:-headingHeight);
   var body=Label(entry.text??"",bubble.transform,Vector2.zero,Vector2.one,narration?LogNarrationFontSize:LogDialogueFontSize,narration?TextAnchor.MiddleCenter:TextAnchor.UpperLeft);body.name="대사 본문";body.supportRichText=false;body.color=player?Color.white:GameUiPalette.Navy;body.horizontalOverflow=HorizontalWrapMode.Wrap;body.verticalOverflow=VerticalWrapMode.Overflow;body.lineSpacing=1.12f;body.rectTransform.offsetMin=new Vector2(18,14);body.rectTransform.offsetMax=new Vector2(-18,-14);
   float maxWidth=Mathf.Max(84,messageWidth*(narration?.94f:player?.88f:1));
   float bubbleWidth=Mathf.Clamp(body.preferredWidth+36,84,maxWidth);var settings=body.GetGenerationSettings(new Vector2(bubbleWidth-36,0));float bodyHeight=body.cachedTextGeneratorForLayout.GetPreferredHeight(body.text,settings)/body.pixelsPerUnit;float bubbleHeight=Mathf.Max(56,Mathf.Ceil(bodyHeight)+28);bubbleRect.sizeDelta=new Vector2(bubbleWidth,bubbleHeight);
   var size=row.gameObject.AddComponent<LayoutElement>();size.minHeight=size.preferredHeight=(narration||player?0:headingHeight)+bubbleHeight;size.flexibleHeight=0;
  }
  void LogPortrait(Entry entry,Transform row,float diameter){
   var frame=Rect("NPC 프로필",row,new Vector2(0,1),new Vector2(0,1));frame.pivot=new Vector2(0,1);frame.sizeDelta=new Vector2(diameter,diameter);
   var maskImage=frame.gameObject.AddComponent<Image>();maskImage.sprite=PortraitCircle();maskImage.color=GameUiPalette.Alpha(GameUiPalette.Navy,.09f);maskImage.raycastTarget=false;frame.gameObject.AddComponent<Mask>().showMaskGraphic=true;
   if(entry.portrait!=null){
    var imageRect=Rect("얼굴 사진",frame,Vector2.zero,Vector2.one);var image=imageRect.gameObject.AddComponent<RawImage>();image.texture=entry.portrait.texture;image.raycastTarget=false;
    // Same top-left crop used by the relationship screen, without copying or editing portrait pixels.
    var region=entry.portrait.textureRect;var source=entry.portrait.texture;var crop=ValidFaceCrop(entry.faceCrop);
    image.uvRect=new UnityEngine.Rect((region.x+region.width*crop.x)/source.width,(region.y+region.height*(1-crop.y-crop.height))/source.height,region.width*crop.width/source.width,region.height*crop.height/source.height);
   } else {
    var fallback=Rect("미등록 인물",frame,Vector2.zero,Vector2.one);
    PortraitShape("머리",fallback,new Vector2(.35f,.48f),new Vector2(.65f,.78f));
    PortraitShape("어깨",fallback,new Vector2(.18f,-.13f),new Vector2(.82f,.51f));
   }
  }
  void PortraitShape(string name,Transform parent,Vector2 min,Vector2 max){var shape=Rect(name,parent,min,max).gameObject.AddComponent<Image>();shape.sprite=PortraitCircle();shape.color=GameUiPalette.Alpha(GameUiPalette.Navy,.42f);shape.raycastTarget=false;}
  Sprite PortraitCircle(){
   if(portraitCircle!=null)return portraitCircle;
   const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="대화 로그 원형 마스크",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var pixels=new Color[size*size];
   for(int y=0;y<size;y++)for(int x=0;x<size;x++){float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(size*.5f,size*.5f));pixels[y*size+x]=new Color(1,1,1,Mathf.Clamp01(size*.5f-distance));}
   texture.SetPixels(pixels);texture.Apply();ownedTextures.Add(texture);portraitCircle=Sprite.Create(texture,new UnityEngine.Rect(0,0,size,size),new Vector2(.5f,.5f));ownedSprites.Add(portraitCircle);return portraitCircle;
  }
  void OnDestroy(){SceneManager.activeSceneChanged-=SceneChanged;foreach(var s in ownedSprites)Destroy(s);foreach(var t in ownedTextures)Destroy(t);if(panelSprite!=null)Destroy(panelSprite);if(panelTexture!=null)Destroy(panelTexture);if(instance==this)instance=null;}
 }
}
