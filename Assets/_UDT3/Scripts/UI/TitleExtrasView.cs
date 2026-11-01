using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>Title-only settings and collected-memory viewer. No LifeSceneView dependency.</summary>
    public sealed class TitleExtrasView:MonoBehaviour
    {
        CanvasGroup group;Font font;Sprite rounded;Texture2D roundedTexture;
        Action closed;Coroutine transition;RectTransform optionsRoot,galleryRoot,preview,grid;
        Text musicValue,effectsValue,galleryCount,galleryNotice,detailTitle,detailCopy,detailImprint;
        readonly List<GameObject> gridRows=new List<GameObject>();
        readonly Dictionary<string,Button> cardButtons=new Dictionary<string,Button>(StringComparer.Ordinal);
        TitleMemoryGallerySnapshot snapshot;
        bool built;
        public bool IsOpen {get;private set;}
        public bool IsTransitioning {get;private set;}
        public bool IsGallery {get;private set;}
        public Slider MusicSlider {get;private set;}
        public Slider EffectsSlider {get;private set;}
        public int OwnedCount=>snapshot?.OwnedCount??0;
        public int TotalCount=>snapshot?.Entries.Count??0;
        public int LockedCount=>TotalCount-OwnedCount;
        public string DataStatus=>snapshot?.Status??"";
        public string SelectedCardId {get;private set;}="";
        public string DisplayedImprint=>detailImprint!=null?detailImprint.text:"";
        public IReadOnlyList<string> OwnedCardIds=>snapshot==null?Array.Empty<string>():snapshot.Entries.Where(x=>x.IsOwned).Select(x=>x.Id).ToArray();
        public IReadOnlyList<string> LockedCardIds=>snapshot==null?Array.Empty<string>():snapshot.Entries.Where(x=>!x.IsOwned).Select(x=>x.Id).ToArray();

        public void Build(Font interfaceFont,Action onClosed)
        {
            if(built)return;built=true;closed=onClosed;
            font=interfaceFont!=null?interfaceFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=360;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            gameObject.AddComponent<GraphicRaycaster>();group=gameObject.AddComponent<CanvasGroup>();
            roundedTexture=GameGuiTheme.CreateTexture(Color.white,true,12);
            rounded=Sprite.Create(roundedTexture,new Rect(0,0,64,64),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(12,12,12,12));
            var shade=Stretch("타이틀 메뉴 Dim",transform).gameObject.AddComponent<Image>();shade.color=new Color(0,0,0,.48f);
            BuildOptions();BuildGallery();
            CaptionButton("닫기","닫기",transform,780,78,360,64,RequestClose,26);
            GameAspectRatio.ConstrainCanvas(canvas);
            group.alpha=0;group.interactable=group.blocksRaycasts=false;gameObject.SetActive(false);
        }
        void BuildOptions()
        {
            optionsRoot=Panel("옵션 패널",transform,520,266,880,560);
            Label("옵션 제목","옵션",optionsRoot,36,468,808,54,36,GameUiPalette.Navy,TextAnchor.MiddleCenter,true);
            Label("옵션 안내","음량을 조절하면 바로 적용되고 저장됩니다.",optionsRoot,40,420,800,34,23,Muted,TextAnchor.MiddleCenter);
            Label("배경음악 이름","배경음악",optionsRoot,56,314,320,42,27,GameUiPalette.Navy,TextAnchor.MiddleLeft,true);
            musicValue=Label("배경음악 수치","",optionsRoot,660,314,162,42,25,GameUiPalette.Navy,TextAnchor.MiddleRight);
            MusicSlider=SliderControl("배경음악 음량",optionsRoot,64,275,752,18,GameUiPalette.Blue);
            MusicSlider.onValueChanged.AddListener(value=>{FlowSession.Get().SetMusicVolume(value);RefreshVolumes();});
            Label("효과음 이름","효과음",optionsRoot,56,178,320,42,27,GameUiPalette.Navy,TextAnchor.MiddleLeft,true);
            effectsValue=Label("효과음 수치","",optionsRoot,660,178,162,42,25,GameUiPalette.Navy,TextAnchor.MiddleRight);
            EffectsSlider=SliderControl("효과음 음량",optionsRoot,64,139,752,18,GameUiPalette.Navy);
            EffectsSlider.onValueChanged.AddListener(value=>{FlowSession.Get().SetEffectsVolume(value);RefreshVolumes();});
        }
        void BuildGallery()
        {
            galleryRoot=Fixed("기억 갤러리",transform,0,0,1920,1080);
            Label("갤러리 제목","기억 갤러리",galleryRoot,200,928,1520,58,38,Color.white,TextAnchor.MiddleLeft,true);
            Label("갤러리 소개","여정에서 간직한 기억카드를 다시 만나보세요.",galleryRoot,202,886,1516,34,23,Color.white);
            var left=Panel("기억카드 자세히",galleryRoot,200,180,520,690);
            var right=Panel("기억카드 목록",galleryRoot,744,180,976,690);
            detailTitle=Label("선택한 기억 이름","기억카드를 선택해 주세요",left,30,622,460,46,27,GameUiPalette.Navy,TextAnchor.MiddleCenter,true);
            preview=Fixed("기억카드 원본 표시",left,155,280,210,315);
            detailCopy=Label("선택한 기억 설명","",left,36,98,448,152,22,GameUiPalette.Navy,TextAnchor.MiddleCenter);
            detailImprint=Label("첫 각인 수치","",left,28,42,464,44,22,GameUiPalette.Navy,TextAnchor.MiddleCenter,true);
            galleryCount=Label("기억 수집 수","",right,30,628,916,42,28,GameUiPalette.Navy,TextAnchor.MiddleLeft,true);
            galleryNotice=Label("저장 안내","",right,30,581,916,36,21,Muted);
            var viewport=Fixed("기억 목록 스크롤",right,28,30,920,532);
            var maskImage=viewport.gameObject.AddComponent<Image>();maskImage.color=Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            grid=Fixed("기억 목록 내용",viewport,0,0,920,532);grid.anchorMin=grid.anchorMax=grid.pivot=new Vector2(0,1);
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.content=grid;scroll.viewport=viewport;
            scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=45;
        }
        public void ShowOptions()
        {
            if(!built||IsOpen)return;IsGallery=false;optionsRoot.gameObject.SetActive(true);galleryRoot.gameObject.SetActive(false);
            MusicSlider.SetValueWithoutNotify(FlowSession.Get().masterVolume);EffectsSlider.SetValueWithoutNotify(FlowSession.Get().effectsVolume);
            RefreshVolumes();Show();
        }
        public void ShowGallery()
        {
            if(!built||IsOpen)return;IsGallery=true;optionsRoot.gameObject.SetActive(false);galleryRoot.gameObject.SetActive(true);
            snapshot=TitleMemoryGallerySnapshot.LoadCurrentProfile();RebuildGallery();Show();
        }
        void Show()
        {
            gameObject.SetActive(true);IsOpen=true;IsTransitioning=true;
            group.interactable=false;group.blocksRaycasts=true;transition=StartCoroutine(Fade(true));
        }
        public void RequestClose()
        {
            if(!IsOpen||IsTransitioning)return;
            IsTransitioning=true;group.interactable=false;transition=StartCoroutine(Fade(false));
        }
        public bool RequestCloseFromEscape()
        {
            if(!IsOpen||IsTransitioning)return false;RequestClose();return true;
        }
        IEnumerator Fade(bool opening)
        {
            float from=opening?0:group.alpha,to=opening?1:0,start=Time.unscaledTime;
            while(Time.unscaledTime-start<.22f)
            {group.alpha=Mathf.Lerp(from,to,Mathf.SmoothStep(0,1,(Time.unscaledTime-start)/.22f));yield return null;}
            group.alpha=to;group.interactable=group.blocksRaycasts=opening;IsTransitioning=false;transition=null;
            if(!opening){IsOpen=false;gameObject.SetActive(false);closed?.Invoke();}
        }
        void RefreshVolumes()
        {
            var session=FlowSession.Get();musicValue.text=Mathf.RoundToInt(session.masterVolume*100)+"%";
            effectsValue.text=Mathf.RoundToInt(session.effectsVolume*100)+"%";
        }
        void RebuildGallery()
        {
            foreach(var row in gridRows){row.SetActive(false);Destroy(row);}gridRows.Clear();cardButtons.Clear();ClearPreview();SelectedCardId="";
            galleryCount.text="획득한 기억  "+OwnedCount+" / "+TotalCount;galleryNotice.text=snapshot.Notice;
            const float w=218,h=158,gap=16;int count=snapshot.Entries.Count;
            grid.sizeDelta=new Vector2(920,Mathf.Max(532,((count+3)/4)*(h+gap)));grid.anchoredPosition=Vector2.zero;
            for(int i=0;i<count;i++)
            {
                var entry=snapshot.Entries[i];string id=entry.Id;
                var button=CaptionButton("갤러리 카드 "+id,"",grid,i%4*(w+gap),-((i/4+1)*h+i/4*gap),w,h,()=>SelectCard(id),20);
                var cell=(RectTransform)button.transform;cell.anchorMin=cell.anchorMax=new Vector2(0,1);
                cell.anchoredPosition=new Vector2(i%4*(w+gap),-((i/4+1)*h+i/4*gap));
                gridRows.Add(button.gameObject);cardButtons[id]=button;button.interactable=entry.IsOwned;
                Label("카드 이름",entry.Title,button.transform,10,8,w-20,42,20,entry.IsOwned?GameUiPalette.Navy:Muted,TextAnchor.MiddleCenter,entry.IsOwned);
                if(entry.IsOwned)
                {
                    var art=MemoryCardLibrary.Artwork(id);
                    if(art!=null){var image=Fixed("획득한 카드 그림",button.transform,12,58,w-24,88).gameObject.AddComponent<Image>();image.sprite=art;image.preserveAspect=true;image.raycastTarget=false;}
                }
                else
                {
                    var locked=Fixed("미수집 잠금",button.transform,(w-42)*.5f,80,42,42).gameObject.AddComponent<MusicRoomIcon>();
                    locked.Shape=MusicRoomIcon.Kind.Lock;locked.color=Muted;locked.raycastTarget=false;
                }
            }
            var first=snapshot.Entries.FirstOrDefault(x=>x.IsOwned);
            if(first!=null)SelectCard(first.Id);
            else {detailTitle.text="간직할 기억을 기다리고 있어요";detailCopy.text=snapshot.Notice;detailImprint.text="";}
        }
        public bool SelectCard(string id)
        {
            var entry=snapshot?.Entries.FirstOrDefault(x=>x.Id==id&&x.IsOwned);if(entry==null)return false;
            SelectedCardId=id;ClearPreview();detailTitle.text=entry.Title;detailCopy.text=entry.Description;
            var value=entry.FirstImprint;detailImprint.text="첫 각인  ·  실행 "+value.Execution+"   통찰 "+value.Insight+"   연결 "+value.Connection;
            MemoryCardFace.Draw(new Rect(0,0,210,315),entry.Title,value,MemoryCardLibrary.Artwork(id),1.45f,false,
                (name,area,color,diamond)=>{var image=CardRect(name,area).gameObject.AddComponent<Image>();image.sprite=rounded;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=false;if(diamond)image.rectTransform.localEulerAngles=new Vector3(0,0,45);},
                (name,text,area,size,color)=>{var r=CardRect(name,area);var label=r.gameObject.AddComponent<Text>();label.font=font;label.text=text;label.fontSize=Mathf.RoundToInt(size*1.45f);label.color=color;label.alignment=TextAnchor.MiddleCenter;label.raycastTarget=false;label.resizeTextForBestFit=true;label.resizeTextMinSize=10;label.resizeTextMaxSize=label.fontSize;},
                (area,art)=>{var image=CardRect("기억카드 그림",area).gameObject.AddComponent<Image>();image.sprite=art;image.preserveAspect=true;image.raycastTarget=false;});
            foreach(var pair in cardButtons)
            {var colors=pair.Value.colors;colors.normalColor=colors.selectedColor=pair.Key==id?Color.Lerp(Color.white,GameUiPalette.Blue,.14f):Color.white;pair.Value.colors=colors;}
            return true;
        }
        RectTransform CardRect(string name,Rect area)=>Fixed(name,preview,area.x,315-area.y-area.height,area.width,area.height);
        void ClearPreview(){foreach(Transform child in preview){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
        void Update()
        {
            if(!IsOpen||IsTransitioning)return;
#if ENABLE_INPUT_SYSTEM
            var keyboard=UnityEngine.InputSystem.Keyboard.current;if(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame)RequestCloseFromEscape();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if(Input.GetKeyDown(KeyCode.Escape))RequestCloseFromEscape();
#endif
        }
        void OnDestroy(){if(rounded!=null)Destroy(rounded);if(roundedTexture!=null)Destroy(roundedTexture);}
        static Color Muted=>GameUiPalette.Alpha(GameUiPalette.Navy,.66f);
        RectTransform Fixed(string name,Transform parent,float x,float y,float w,float h)
        {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=Vector2.zero;r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return r;}
        RectTransform Stretch(string name,Transform parent)
        {var r=Fixed(name,parent,0,0,0,0);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
        RectTransform Panel(string name,Transform parent,float x,float y,float w,float h)
        {var r=Fixed(name,parent,x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.sprite=rounded;image.type=Image.Type.Sliced;image.color=new Color(1,1,1,.94f);return r;}
        Text Label(string name,string value,Transform parent,float x,float y,float w,float h,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool bold=false)
        {var text=Fixed(name,parent,x,y,w,h).gameObject.AddComponent<Text>();text.font=font;text.text=value;text.fontSize=size;text.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;text.color=color;text.alignment=align;text.raycastTarget=false;text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Truncate;return text;}
        Button CaptionButton(string name,string text,Transform parent,float x,float y,float w,float h,UnityAction action,int size)
        {
            var rect=Fixed(name,parent,x,y,w,h);var image=rect.gameObject.AddComponent<Image>();image.sprite=rounded;image.type=Image.Type.Sliced;image.color=Color.white;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=image;button.navigation=new Navigation{mode=Navigation.Mode.None};
            var colors=button.colors;colors.normalColor=colors.selectedColor=Color.white;colors.highlightedColor=colors.pressedColor=GameUiPalette.Blue;colors.disabledColor=new Color(1,1,1,.64f);colors.fadeDuration=.12f;button.colors=colors;
            button.onClick.AddListener(action);if(!string.IsNullOrEmpty(text))Label("버튼 글씨",text,rect,8,0,w-16,h,size,GameUiPalette.Navy,TextAnchor.MiddleCenter);
            rect.gameObject.AddComponent<FlowButtonPressFeedback>();return button;
        }
        Slider SliderControl(string name,Transform parent,float x,float y,float w,float h,Color color)
        {
            var rect=Fixed(name,parent,x,y,w,h);rect.gameObject.AddComponent<Image>().color=Color.clear;
            var back=Stretch("게이지 배경",rect).gameObject.AddComponent<Image>();back.sprite=rounded;back.type=Image.Type.Sliced;back.color=GameUiPalette.Alpha(GameUiPalette.Navy,.12f);
            var fill=Stretch("게이지",rect).gameObject.AddComponent<Image>();fill.sprite=rounded;fill.type=Image.Type.Sliced;fill.color=color;
            var travel=Stretch("손잡이 이동 영역",rect);travel.anchorMin=new Vector2(0,.5f);travel.anchorMax=new Vector2(1,.5f);travel.sizeDelta=travel.anchoredPosition=Vector2.zero;
            var handle=Fixed("손잡이",travel,0,0,h+12,h+12).gameObject.AddComponent<Image>();handle.rectTransform.pivot=Vector2.one*.5f;handle.rectTransform.anchorMin=handle.rectTransform.anchorMax=Vector2.one*.5f;handle.sprite=rounded;handle.type=Image.Type.Sliced;handle.color=color;
            var slider=rect.gameObject.AddComponent<Slider>();slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.transition=Selectable.Transition.None;return slider;
        }
    }
}
