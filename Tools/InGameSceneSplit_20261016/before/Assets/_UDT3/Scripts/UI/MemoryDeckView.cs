using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UDT3.DebugTools;
using UDT3.Runtime;
namespace UDT3.UI {
    public sealed class MemoryDeckView : MonoBehaviour {
        private HalfMonthPlanPlayTest owner;private GameObject root;private RectTransform frame,left,right,storage;private ScrollRect scroll;
        private Sprite panelSprite,dotSprite,cardSprite;private Texture2D panelTexture,dotTexture,cardTexture;private Font font;private string signature;private float scale;
        private readonly List<GameObject> cells=new List<GameObject>();
        private readonly List<RectTransform> storageCards=new List<RectTransform>();
        private GameObject guideRoot;
        private readonly List<Image> guideImages=new List<Image>();
        public bool IsGuideSpotlightVisible=>guideRoot!=null&&guideRoot.activeSelf;
        public int StorageCellCount {get;private set;} public int SlotCount=>8;public ScrollRect StorageScroll=>scroll;
        private RectTransform Rect(string name,Transform parent){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);return r;}
        private void Area(RectTransform r,float x,float y,float w,float h){r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);}
        private Image Box(RectTransform r,Color color){var i=r.gameObject.AddComponent<Image>();i.sprite=panelSprite;i.type=Image.Type.Sliced;i.color=color;return i;}
        private Text Text(RectTransform parent,string value,int size,TextAnchor align=TextAnchor.MiddleCenter){var r=Rect("Text",parent);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(5,4);r.offsetMax=new Vector2(-5,-4);var t=r.gameObject.AddComponent<Text>();t.font=font;t.fontSize=Mathf.Max(10,Mathf.RoundToInt(size*scale));t.alignment=align;t.color=new Color(.2f,.28f,.26f);t.text=value;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;return t;}
        public void Present(HalfMonthPlanPlayTest host,Rect rect,Font typeface,float uiScale){
            owner=host;font=typeface;scale=uiScale;if(root==null)Build();root.SetActive(true);
            var fade=root.GetComponent<CanvasGroup>();if(fade==null)fade=root.AddComponent<CanvasGroup>();fade.alpha=owner.PresentedMenuAlpha;fade.interactable=fade.blocksRaycasts=!owner.IsScreenTransitioning;
            Area(frame,rect.x,rect.y,rect.width,rect.height);float gap=18*scale,w=(rect.width-gap)*.46f;
            Area(left,0,0,w,rect.height);Area(right,w+gap,0,rect.width-w-gap,rect.height);
            string current=JsonUtility.ToJson(owner.LifeRunState.MemoryCards)+"|"+rect+"|"+owner.MemoryUnreadRevision+"|"+owner.IsMemoryGuidePending+"|"+owner.IsMemoryGuideAwaitingSave;
            if(current!=signature){signature=current;Rebuild(w,rect.width-w-gap,rect.height);}
            PresentGuide();
        }
        private void Build(){
            panelTexture=GameGuiTheme.CreateTexture(Color.white,true,14,64,64);panelSprite=Sprite.Create(panelTexture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));
            cardTexture=GameGuiTheme.CreateTexture(Color.white,true,3,64,64);cardSprite=Sprite.Create(cardTexture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(3,3,3,3));
            dotTexture=GameGuiTheme.CreateTexture(Color.white,true,32,64,64);dotSprite=Sprite.Create(dotTexture,new Rect(0,0,64,64),new Vector2(.5f,.5f));
            root=new GameObject("Memory Cards · Equipped and Storage",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));var c=root.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=50;
            frame=Rect("Memory Frame",root.transform);left=Rect("Equipped Panel",frame);right=Rect("Storage Panel",frame);Box(left,new Color(.99f,.98f,.95f,.9f));Box(right,new Color(.99f,.98f,.95f,.9f));
        }
        private void ClearCells(){foreach(var cell in cells){cell.SetActive(false);Destroy(cell);}cells.Clear();storageCards.Clear();}
        private RectTransform Cell(string name,Transform parent,float x,float y,float w,float h){var r=Rect(name,parent);Area(r,x,y,w,h);cells.Add(r.gameObject);return r;}
        private void Button(RectTransform r,Color color,Action click,bool storageCard=false){var image=Box(r,color);image.sprite=cardSprite;var b=r.gameObject.AddComponent<Button>();b.targetGraphic=image;var colors=b.colors;colors.highlightedColor=new Color(.95f,1,.95f);colors.pressedColor=new Color(.82f,.9f,.82f);b.colors=colors;b.interactable=!owner.IsMemoryGuidePending || (storageCard&&!owner.IsMemoryGuideAwaitingSave&&!owner.IsMemoryGuidePopupOpen);b.onClick.AddListener(()=>{if(owner!=null&&owner.isActiveAndEnabled&&owner.CurrentScreen==PlanScreen.MemoryCards&&!owner.IsScreenTransitioning&&(!owner.IsMemoryGuidePending || (storageCard&&!owner.IsMemoryGuideAwaitingSave&&!owner.IsMemoryGuidePopupOpen)))click();});r.gameObject.AddComponent<FlowButtonPressFeedback>();}
        private string Title(string id)=>MemoryCardLibrary.Find(id)?.Title??"기억카드";
        public static Color BorderColor(int execution,int insight,int connection){
            string hex=execution>insight&&execution>connection?"#F15F5F":insight>execution&&insight>connection?"#4BA0FF":connection>execution&&connection>insight?"#F2CB61":"#47C83E";
            ColorUtility.TryParseHtmlString(hex,out var color);return color;
        }
        private RectTransform Detail(string name,RectTransform parent,float x,float y,float w,float h){var r=Rect(name,parent);Area(r,x,y,w,h);return r;}
        private Image Ornament(string name,RectTransform parent,float x,float y,float w,float h,Color color){var r=Detail(name,parent,x,y,w,h);var image=Box(r,color);image.sprite=cardSprite;image.raycastTarget=false;return image;}
        private void CardLabel(string name,RectTransform parent,string value,float x,float y,float w,float h,int size,Color color){
            var r=Detail(name,parent,x,y,w,h);var t=Text(r,value,size);t.rectTransform.offsetMin=Vector2.zero;t.rectTransform.offsetMax=Vector2.zero;t.color=color;t.resizeTextForBestFit=true;t.resizeTextMinSize=7;t.resizeTextMaxSize=Mathf.Max(9,Mathf.RoundToInt(size*scale));t.verticalOverflow=VerticalWrapMode.Truncate;
        }
        private void DecorateCard(RectTransform r,CapturedMemory card,bool registered){
            float w=r.sizeDelta.x,h=r.sizeDelta.y,inset=Mathf.Max(2,2.5f*scale);var ink=new Color(.28f,.21f,.15f);var gold=new Color(.65f,.49f,.26f);
            Ornament("Parchment",r,inset,inset,w-2*inset,h-2*inset,new Color(.98f,.94f,.84f));
            float pad=inset+3*scale,header=h*.19f,footer=h*.27f,artY=header,artH=h-header-footer;
            var artFrame=Detail("Card Artwork",r,pad,artY,w-2*pad,artH);var art=MemoryCardLibrary.Artwork(card.CardId);
            if(art!=null){var image=artFrame.gameObject.AddComponent<RawImage>();image.texture=art.texture;image.raycastTarget=false;float source=(float)art.texture.width/art.texture.height,target=(w-2*pad)/artH;image.uvRect=source>target?new UnityEngine.Rect((1-target/source)*.5f,0,target/source,1):new UnityEngine.Rect(0,(1-source/target)*.5f,1,source/target);image.color=new Color(1,.97f,.91f);}
            else Ornament("Unassigned Artwork",r,pad,artY,w-2*pad,artH,new Color(.88f,.82f,.69f));
            Ornament("Upper Engraved Rule",r,pad,header-2*scale,w-2*pad,Mathf.Max(1,scale),gold);
            Ornament("Lower Engraved Rule",r,pad,h-footer,w-2*pad,Mathf.Max(1,scale),gold);
            CardLabel("Card Name",r,Title(card.CardId),pad,inset,w-2*pad,header-inset-2*scale,13,ink);
            float col=(w-2*pad)/3,labelY=h-footer+4*scale;
            string[] names={"실행","통찰","연결"};int[] values={card.Imprint.Execution,card.Imprint.Insight,card.Imprint.Connection};
            for(int i=0;i<3;i++){CardLabel("Axis "+i,r,names[i],pad+i*col,labelY,col,footer*.34f,10,ink);CardLabel("Value "+i,r,values[i].ToString(),pad+i*col,labelY+footer*.34f,col,footer*.4f,14,ink);}
            float d=3*scale;
            foreach(float x in new[]{inset+2*scale,w-inset-2*scale-d})foreach(float y in new[]{inset+2*scale,h-inset-2*scale-d}){var corner=Ornament("Corner Engraving",r,x,y,d,d,gold);corner.rectTransform.localEulerAngles=new Vector3(0,0,45);}
            if(registered){float badgeH=14*scale;Ornament("Registered Ribbon",r,pad,artY+artH-badgeH,w-2*pad,badgeH,new Color(.24f,.29f,.22f,.92f));CardLabel("Registered Label",r,"등록카드",pad,artY+artH-badgeH,w-2*pad,badgeH,10,new Color(1,.96f,.83f));}
        }
        private void Rebuild(float lw,float rw,float h){
            float oldScroll=scroll!=null?scroll.verticalNormalizedPosition:1;ClearCells();float edge=14*scale,gap=8*scale,title=44*scale;
            Text(Cell("Equipment Heading",left,edge,4*scale,lw-2*edge,32*scale),"장착 카드  "+System.Linq.Enumerable.Count(owner.LifeRunState.MemoryCards.EquippedCardIds,x=>!string.IsNullOrEmpty(x))+" / 8",20);
            Text(Cell("Storage Heading",right,edge,4*scale,rw-2*edge,32*scale),"카드 보관함",20);
            var collection=owner.LifeRunState.MemoryCards;float sw=Mathf.Min((lw-2*edge-3*gap)/4,(h-title-edge-gap)/3)*.9f,sh=sw*1.5f;float slotX=(lw-(4*sw+3*gap))*.5f,slotY=title+(h-title-edge-(2*sh+gap))*.5f;
            for(int i=0;i<8;i++){string id=collection.EquippedCardIds[i];var r=Cell("Equipped Slot "+i,left,slotX+i%4*(sw+gap),slotY+i/4*(sh+gap),sw,sh);bool filled=!string.IsNullOrEmpty(id);var card=filled?collection.Find(id):null;Button(r,filled?BorderColor(card.Imprint.Execution,card.Imprint.Insight,card.Imprint.Connection):new Color(.88f,.89f,.89f,.8f),()=>{if(filled)owner.ToggleMemoryCard(id);});if(filled)DecorateCard(r,card,false);else Text(r,"빈 슬롯",14);}
            var viewport=Cell("Storage Viewport",right,edge,title,rw-2*edge,h-title-edge);Box(viewport,new Color(1,1,1,.015f));viewport.gameObject.AddComponent<RectMask2D>();scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=45*scale;scroll.viewport=viewport;
            storage=Rect("Storage Content",viewport);storage.anchorMin=storage.anchorMax=new Vector2(0,1);scroll.content=storage;
            int count=collection.Entries.Count,rows=(count+4)/5;float cw=Mathf.Min((viewport.sizeDelta.x-4*gap)/5,(viewport.sizeDelta.y-2*gap)/4.5f),ch=cw*1.5f;float cardX=(viewport.sizeDelta.x-(5*cw+4*gap))*.5f;Area(storage,0,0,viewport.sizeDelta.x,Mathf.Max(viewport.sizeDelta.y,rows*(ch+gap)-gap));StorageCellCount=count;
            for(int i=0;i<count;i++){var r=Rect("Stored Card "+i,storage);Area(r,cardX+i%5*(cw+gap),i/5*(ch+gap),cw,ch);
                var card=collection.Entries[i];string id=card.CardId;Button(r,BorderColor(card.Imprint.Execution,card.Imprint.Insight,card.Imprint.Connection),()=>owner.ToggleMemoryCard(id),true);storageCards.Add(r);
                DecorateCard(r,card,collection.IsEquipped(id));
                if(owner.IsMemoryCardNewInView(id)){var dot=Rect("New Card Dot",r);Area(dot,cw-14*scale,5*scale,9*scale,9*scale);var image=dot.gameObject.AddComponent<Image>();image.sprite=dotSprite;image.color=new Color(.91f,.23f,.25f);image.raycastTarget=false;}
            }
            Canvas.ForceUpdateCanvases();scroll.verticalNormalizedPosition=oldScroll;
            if(owner.IsMemoryGuidePending){scroll.vertical=false;scroll.verticalNormalizedPosition=1;}
        }
        private void PresentGuide(){
            bool show=!owner.IsScreenTransitioning&&owner.IsMemoryGuidePending&&!owner.IsMemoryGuidePopupOpen&&!owner.IsSaveBlocked;
            if(!show){if(guideRoot!=null)guideRoot.SetActive(false);return;}
            if(guideRoot==null){guideRoot=new GameObject("Memory Guide Spotlight",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));var canvas=guideRoot.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;}
            guideRoot.SetActive(true);Canvas.ForceUpdateCanvases();
            var holes=new List<Rect>();
            if(owner.IsMemoryGuideAwaitingSave)holes.Add(owner.MemoryGuideSaveScreenRect);
            else foreach(var target in storageCards){
                var corners=new Vector3[4];target.GetWorldCorners(corners);
                holes.Add(new Rect(corners[0].x,Screen.height-corners[1].y,corners[2].x-corners[0].x,corners[1].y-corners[0].y));
            }
            var shadows=new List<Rect>{new Rect(0,0,Screen.width,Screen.height)};
            foreach(var hole in holes){var parts=new List<Rect>();foreach(var shade in shadows){
                float x=Mathf.Max(shade.xMin,hole.xMin),y=Mathf.Max(shade.yMin,hole.yMin),right=Mathf.Min(shade.xMax,hole.xMax),bottom=Mathf.Min(shade.yMax,hole.yMax);
                if(x>=right||y>=bottom){parts.Add(shade);continue;}
                if(y>shade.yMin)parts.Add(new Rect(shade.x,shade.y,shade.width,y-shade.y));
                if(bottom<shade.yMax)parts.Add(new Rect(shade.x,bottom,shade.width,shade.yMax-bottom));
                if(x>shade.xMin)parts.Add(new Rect(shade.x,y,x-shade.x,y>=bottom?0:bottom-y));
                if(right<shade.xMax)parts.Add(new Rect(right,y,shade.xMax-right,bottom-y));
            }shadows=parts;}
            int index=0;foreach(var shade in shadows)GuideImage(index++,shade,new Color(0,0,0,.7f),true);
            float pulse=.5f+.5f*Mathf.Sin((float)Time.realtimeSinceStartupAsDouble*3.2f),line=2+2*pulse;
            Color glow=new Color(1,.88f,.14f,.65f+.35f*pulse);
            foreach(var hole in holes){
                GuideImage(index++,new Rect(hole.x-line,hole.y-line,hole.width+2*line,line),glow,false);
                GuideImage(index++,new Rect(hole.x-line,hole.yMax,hole.width+2*line,line),glow,false);
                GuideImage(index++,new Rect(hole.x-line,hole.y,line,hole.height),glow,false);
                GuideImage(index++,new Rect(hole.xMax,hole.y,line,hole.height),glow,false);
            }
            for(int i=index;i<guideImages.Count;i++)guideImages[i].gameObject.SetActive(false);
        }
        private void GuideImage(int index,Rect area,Color color,bool blocks){
            while(guideImages.Count<=index){var r=Rect("Memory Guide Mask "+guideImages.Count,guideRoot.transform);var image=r.gameObject.AddComponent<Image>();guideImages.Add(image);}
            var item=guideImages[index];item.gameObject.SetActive(true);item.color=color;item.raycastTarget=blocks;Area(item.rectTransform,area.x,area.y,area.width,area.height);
        }
        private GameObject saveNotice;private double saveNoticeEnd,saveNoticeReady;
        public void ShowSavedNotice(){
            if(root==null)return;
            if(saveNotice!=null){saveNotice.SetActive(false);Destroy(saveNotice);}
            var overlay=Rect("Memory Save Toast",root.transform);overlay.anchorMin=Vector2.zero;overlay.anchorMax=Vector2.one;overlay.offsetMin=overlay.offsetMax=Vector2.zero;
            saveNotice=overlay.gameObject;var blocker=overlay.gameObject.AddComponent<Image>();blocker.color=Color.clear;
            var dismiss=overlay.gameObject.AddComponent<Button>();dismiss.transition=Selectable.Transition.None;dismiss.targetGraphic=blocker;dismiss.onClick.AddListener(()=>{if(Time.realtimeSinceStartupAsDouble>=saveNoticeReady)HideSavedNotice();});
            var panel=Rect("Save Toast Panel",overlay);panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,.5f);panel.anchoredPosition=Vector2.zero;panel.sizeDelta=new Vector2(Mathf.Min(Screen.width-32,520*scale),54*scale);
            var image=Box(panel,new Color(.99f,.98f,.94f,.98f));image.raycastTarget=false;
            var label=Text(panel,"카드 편성을 저장했습니다.",20);label.horizontalOverflow=HorizontalWrapMode.Overflow;
            saveNoticeReady=Time.realtimeSinceStartupAsDouble+.2;saveNoticeEnd=Time.realtimeSinceStartupAsDouble+5;
        }
        private void HideSavedNotice(){if(saveNotice!=null){saveNotice.SetActive(false);Destroy(saveNotice);saveNotice=null;}}
        private void LateUpdate(){if(saveNotice!=null&&Time.realtimeSinceStartupAsDouble>=saveNoticeEnd)HideSavedNotice();if(root!=null)root.SetActive(owner!=null&&owner.isActiveAndEnabled&&owner.CurrentScreen==PlanScreen.MemoryCards&&!owner.IsSaveBlocked&&!(owner.CoreHost?.IsCoreActive??false));if(guideRoot!=null&&(!root.activeSelf||!owner.IsMemoryGuidePending))guideRoot.SetActive(false);}
        private void OnDisable(){HideSavedNotice();if(root!=null)root.SetActive(false);if(guideRoot!=null)guideRoot.SetActive(false);}
        private void OnDestroy(){if(root!=null)Destroy(root);if(guideRoot!=null)Destroy(guideRoot);if(panelSprite!=null)Destroy(panelSprite);if(dotSprite!=null)Destroy(dotSprite);if(panelTexture!=null)Destroy(panelTexture);if(dotTexture!=null)Destroy(dotTexture);if(cardSprite!=null)Destroy(cardSprite);if(cardTexture!=null)Destroy(cardTexture);}
    }
}
