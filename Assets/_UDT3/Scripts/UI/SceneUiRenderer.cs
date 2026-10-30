using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace UDT3.UI
{
    [Serializable] public sealed class SceneUiDescription
    {
        public string key,kind,group,parentKey,text,fontPath,spritePath;
        public Vector2 position,size,paddingMin,paddingMax;
        public int fontSize,alignment;
        public Color color,textColor;
        public bool enabled,sliced,preserveAspect;
    }
    [Serializable] public sealed class SceneUiArchive { public List<SceneUiDescription> controls=new List<SceneUiDescription>(); }
    /// <summary>Canvas renderer for the approved presentation. Layout/state remain owned by existing life/Core code.</summary>
    public sealed class SceneUiRenderer : MonoBehaviour
    {
        public string channel="Life";
        public Canvas canvas;
        public Sprite roundedSprite;
        public Font fallbackFont;
        [HideInInspector] public bool externalPresentation;
        private InGameSceneHost presentationHost;
        public void SetPresentationHost(InGameSceneHost host) => presentationHost = host;
        public UnityEngine.SceneManagement.Scene PresentationSceneFor(string group) => presentationHost!=null
            ? presentationHost.ParentFor(channel,group).gameObject.scene : gameObject.scene;
        // Applied after the authored image/text colors, so a local GUI.color reset cannot reveal
        // a hidden layer. These are presentation values; no save or content data is changed.
        [NonSerialized] public float BackgroundOpacity=1, HudOpacity=1, ContentOpacity=1, GuideOpacity=1, PopupOpacity=1;
        public static SceneUiRenderer Current { get; private set; }
        public static bool CaptureHierarchy;
        public static readonly Dictionary<string,SceneUiDescription> Captured=new Dictionary<string,SceneUiDescription>();
        private readonly Dictionary<string,SceneUiControl> controls=new Dictionary<string,SceneUiControl>();
        private readonly Dictionary<string,Transform> groups=new Dictionary<string,Transform>();
        private readonly Dictionary<string,int> counts=new Dictionary<string,int>();
        private readonly HashSet<string> used=new HashSet<string>();
        private readonly Dictionary<Texture2D,Sprite> sprites=new Dictionary<Texture2D,Sprite>();
        private readonly Dictionary<Texture2D,string> spritePaths=new Dictionary<Texture2D,string>();
        private readonly List<KeyValuePair<Rect,SceneUiControl>> buttonAreas=new List<KeyValuePair<Rect,SceneUiControl>>();
        private MonoBehaviour owner;
        private SceneUiControl visualParent;
        private string currentGroup,clicked;
        private bool repaint;
        private sealed class PresentationGroup
        {
            public CanvasGroup group;
            public float authoredAlpha;
            public bool authoredInteractable, authoredBlocksRaycasts;
        }
        private readonly Dictionary<SceneUiControl,PresentationGroup> presentationGroups=new Dictionary<SceneUiControl,PresentationGroup>();
        private readonly Dictionary<SceneUiControl,UnityEngine.Events.UnityAction> clickListeners=new Dictionary<SceneUiControl,UnityEngine.Events.UnityAction>();
        private CanvasGroup crossfadeSnapshot;
        private double crossfadeStarted;
        private float crossfadeSeconds;
        public bool IsCrossfading => crossfadeSnapshot!=null;
        private void Awake() {
            if(Application.isPlaying)foreach(Transform group in transform)group.gameObject.SetActive(false);
            RebindExistingControls();
        }
        private void OnEnable()
        {
            if(!Application.isPlaying)return;
            RebindExistingControls();
            if(externalPresentation)return;
            var host=presentationHost;
            if(host==null)host=GetComponentInParent<LifeSceneView>()?.sceneHost;
            if(host!=null)host.RebindLoadedPresentation(this);
        }
        private void RestorePresentationGroups()
        {
            foreach(var state in presentationGroups.Values)if(state.group!=null){
                state.group.alpha=state.authoredAlpha;
                state.group.interactable=state.authoredInteractable;
                state.group.blocksRaycasts=state.authoredBlocksRaycasts;
            }
            presentationGroups.Clear();
        }
        private void UnbindClickListeners()
        {
            foreach(var pair in clickListeners)if(pair.Key!=null && pair.Key.button!=null)
                pair.Key.button.onClick.RemoveListener(pair.Value);
            clickListeners.Clear();
        }
        private void BindClickListener(SceneUiControl node)
        {
            if(externalPresentation || node.button==null)return;
            if(clickListeners.TryGetValue(node,out var previous))node.button.onClick.RemoveListener(previous);
            UnityEngine.Events.UnityAction callback=()=>QueueClick(node);
            clickListeners[node]=callback;node.button.onClick.AddListener(callback);
        }
        private void RegisterGroup(Transform group)
        {
            // A fading visual snapshot is a clone, never another source of editable controls.
            if(group.name=="Menu Crossfade · outgoing snapshot")return;
            string key=GroupKey(group);
            if(groups.TryGetValue(key,out var existing) && existing!=group)
                throw new InvalidOperationException("화면 묶음 중복: "+key);
            groups[key]=group;
            foreach(var node in group.GetComponentsInChildren<SceneUiControl>(true)){
                if(controls.TryGetValue(node.key,out var previous) && previous!=node)
                    throw new InvalidOperationException("화면 항목 중복: "+node.key);
                controls[node.key]=node;BindClickListener(node);
            }
        }
        private void RebindExistingControls()
        {
            RestorePresentationGroups();UnbindClickListeners();
            controls.Clear();groups.Clear();clicked=null;visualParent=null;
            foreach(Transform group in transform)RegisterGroup(group);
        }
        public void RegisterPresentation(SceneUiRenderer source)
        {
            if(source==null || source==this || !source.externalPresentation || source.channel!=channel)
                throw new InvalidOperationException("표시 씬의 UI 채널 또는 소유권이 올바르지 않습니다.");
            foreach(Transform group in source.transform)
            {
                RegisterGroup(group);
                group.gameObject.SetActive(false);
            }
            source.enabled=false;
        }
        public static SceneUiRenderer Find(string channel)
        { foreach(var renderer in FindObjectsByType<SceneUiRenderer>(FindObjectsInactive.Include)) if(renderer.channel==channel && !renderer.externalPresentation) return renderer; return null; }
        public IDisposable Begin(MonoBehaviour source,string group)
        {
            owner=source; Current=this; currentGroup=group; counts.Clear(); used.Clear(); buttonAreas.Clear(); repaint=Event.current.type==EventType.Repaint;
            return new Scope(this);
        }
        private sealed class Scope : IDisposable
        {
            private readonly SceneUiRenderer renderer;
            public Scope(SceneUiRenderer value) { renderer=value; }
            public void Dispose() { renderer.End(); Current=null; }
        }
        private void End()
        {
            if(repaint)
            {
                foreach(var pair in groups) pair.Value.gameObject.SetActive(pair.Key==currentGroup);
                foreach(var pair in controls) if(pair.Value.group==currentGroup)
                {
                    pair.Value.gameObject.SetActive(used.Contains(pair.Key));
                    if(used.Contains(pair.Key))ApplyPresentationOpacity(pair.Value);
                }
                if(crossfadeSnapshot!=null)crossfadeSnapshot.transform.SetAsLastSibling();
            }
            if(Event.current.type==EventType.Layout) clicked=null;
        }
        private void LateUpdate()
        {
            if(externalPresentation)return;
            var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            bool menu=channel=="Core" && active.path.StartsWith(FlowSceneController.Folder) && active.path!=FlowSceneController.ScenePath(GameFlowScreen.Life);
            if(channel=="Core" && owner is CorePresentationView core && core!=null && !core.MayPresentInActiveScene)menu=true;
            if(menu || owner==null || !owner.isActiveAndEnabled)
            {
                foreach(var group in groups.Values)group.gameObject.SetActive(false);
                ClearCrossfade();
            }
            else if(crossfadeSnapshot!=null)
            {
                float amount=Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble-crossfadeStarted)/crossfadeSeconds);
                crossfadeSnapshot.alpha=1-Mathf.SmoothStep(0,1,amount);
                if(amount>=1)ClearCrossfade();
            }
        }
        private void ApplyPresentationOpacity(SceneUiControl node)
        {
            bool root=node.transform.parent==Group(currentGroup);
            if(!presentationGroups.TryGetValue(node,out var state))
            {
                if(!root)return;
                var group=node.GetComponent<CanvasGroup>();
                if(group==null)group=node.gameObject.AddComponent<CanvasGroup>();
                state=new PresentationGroup { group=group, authoredAlpha=group.alpha,
                    authoredInteractable=group.interactable, authoredBlocksRaycasts=group.blocksRaycasts };
                presentationGroups.Add(node,state);
            }
            // A label/image can move under a button or panel. Its parent's multiplier then owns
            // the whole visual; retaining the old root multiplier would fade that child twice.
            float opacity=root ? PresentationOpacity(node.key) : 1;
            state.group.alpha=state.authoredAlpha*opacity;
            state.group.interactable=state.authoredInteractable && opacity>=.999f;
            state.group.blocksRaycasts=state.authoredBlocksRaycasts && opacity>.001f;
        }
        private float PresentationOpacity(string key)
        {
            int start=key.IndexOf('/')+1, end=key.IndexOf('/',start);
            string caller=end>start ? key.Substring(start,end-start) : key;
            if(caller=="BlackOverlay")return 1;
            if(caller=="DrawLifeBackground" || caller=="DrawLifeFallback")return Mathf.Clamp01(BackgroundOpacity);
            if(caller=="PageBody" || caller=="PlayerNameHeader" || caller.StartsWith("DrawResource",StringComparison.Ordinal))
                return Mathf.Clamp01(HudOpacity);
            if(caller=="ChiefGuideToast" || caller=="ChiefGuideToastText" || caller=="MemoryGuideToast" || caller=="MemoryGuideToastText")return Mathf.Clamp01(PopupOpacity);
            if(caller.StartsWith("ChiefGuide",StringComparison.Ordinal) || caller=="DrawChiefMapSilhouettes" ||
                caller.StartsWith("ChiefMap",StringComparison.Ordinal))return Mathf.Clamp01(GuideOpacity);
            return Mathf.Clamp01(ContentOpacity);
        }
        /// <summary>Retain the outgoing native UI as a visual-only layer while the new group appears.</summary>
        public void BeginCrossfade(float seconds)
        {
            ClearCrossfade();
            if(seconds<=0 || !groups.TryGetValue(currentGroup ?? "",out var outgoing) || !outgoing.gameObject.activeInHierarchy)return;
            var root=new GameObject("Menu Crossfade · outgoing snapshot",typeof(RectTransform),typeof(CanvasGroup));
            root.transform.SetParent(transform,false);Stretch(root.GetComponent<RectTransform>());
            crossfadeSnapshot=root.GetComponent<CanvasGroup>();
            // Display scenes have their own canvases. The outgoing snapshot must stay above
            // every incoming display canvas while retaining the original menu fade timings.
            if(presentationHost!=null){var overlay=root.AddComponent<Canvas>();overlay.overrideSorting=true;overlay.sortingOrder=30000;}
            crossfadeSnapshot.interactable=crossfadeSnapshot.blocksRaycasts=false;
            var snapshot=Instantiate(outgoing.gameObject,root.transform,false);
            foreach(var graphic in snapshot.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
            foreach(var button in snapshot.GetComponentsInChildren<Button>(true))
            { button.onClick.RemoveAllListeners();button.interactable=false;button.enabled=false; }
            foreach(var behaviour in snapshot.GetComponentsInChildren<MonoBehaviour>(true))
                if(!(behaviour is Graphic) && !(behaviour is Mask) && !(behaviour is RectMask2D) && !(behaviour is AspectRatioFitter))behaviour.enabled=false;
            crossfadeStarted=Time.realtimeSinceStartupAsDouble;crossfadeSeconds=seconds;
            root.transform.SetAsLastSibling();
        }
        private void ClearCrossfade()
        {
            if(crossfadeSnapshot==null)return;
            var snapshot=crossfadeSnapshot.gameObject;crossfadeSnapshot=null;
            snapshot.SetActive(false);Destroy(snapshot);
        }
        private void OnDisable(){ClearCrossfade();RestorePresentationGroups();UnbindClickListeners();}
        private string Key(string kind,string caller)
        {
            string prefix=currentGroup+"/"+caller+"/"+kind; counts.TryGetValue(prefix,out int index); counts[prefix]=index+1;
            return prefix+"/"+index;
        }
        private Transform Group(string name)
        {
            if(groups.TryGetValue(name,out var group)) return group;
            var root=new GameObject(GroupDisplayName(name),typeof(RectTransform)); root.transform.SetParent(transform,false);
            if(presentationHost!=null)root.transform.SetParent(presentationHost.ParentFor(channel,name),false);
            Stretch(root.GetComponent<RectTransform>()); groups[name]=root.transform; return root.transform;
        }
        public static string GroupKey(Transform group)
        {
            var control=group.GetComponentInChildren<SceneUiControl>(true);
            return control!=null && !string.IsNullOrEmpty(control.group) ? control.group : group.name;
        }
        public static string GroupDisplayName(string key)
        {
            switch(key)
            {
                case "Life · Home":return "01 홈";
                case "Life · OnboardingHome":return "00 첫 방문 안내";
                case "Life · Calendar":return "02 스케줄 달력";
                case "Life · ActivityKinds":return "03 활동 종류 선택";
                case "Life · Results":return "05 계획 실행 결과";
                case "Life · Stats":return "06 능력치";
                case "Life · Items":return "07 아이템";
                case "Life · Relations":return "08 관계도";
                case "Life · MemoryCards":return "09 기억카드";
                case "Life · Quests":return "10 의뢰";
                case "Life · Exploration":return "11 서쪽 초장 탐방";
                case "Combat Exploration":return "서쪽 초장 · 전투";
                case "Visit Trust Handover":return "NPC 의뢰 · 인계";
                case "Chief Choices":return "첫 촌장 방문 · 선택";
                case "Chief Dialogue":return "첫 촌장 방문 · 대화";
                case "Visit Dialogue":return "NPC 방문 · 대화";
                case "Visit Shop":return "NPC 방문 · 책 구매";
                case "Activity Cards · TRAIN_SELF":return "04 활동 · 개인수련";
                case "Activity Cards · WORK":return "04 활동 · 일하기";
                case "Activity Cards · LEARN":return "04 활동 · 배우기";
                case "Activity Cards · VISIT":return "04 활동 · 방문 장소";
                case "Activity Cards · REST_HOME":return "04 활동 · 혼자쉬기";
                case "Activity Cards · REST_FRIEND":return "04 활동 · 친구와쉬기";
                case "Activity Cards · EXPLORE":return "04 활동 · 탐방";
                case "Activity Cards · QUEST":return "04 활동 · 의뢰와 공동작업";
                default:return key;
            }
        }
        private SceneUiControl Node(string key,string kind)
        {
            if(controls.TryGetValue(key,out var node)) { used.Add(key); node.transform.SetAsLastSibling(); return node; }
            var root=new GameObject(key.Substring(currentGroup.Length+1),typeof(RectTransform),typeof(SceneUiControl)); root.transform.SetParent(Group(currentGroup),false);
            node=root.GetComponent<SceneUiControl>(); node.key=key; node.group=currentGroup; node.kind=kind;
            if(kind!="Label")
            {
                var child=new GameObject("Sprite · 이미지",typeof(RectTransform),typeof(Image)); child.transform.SetParent(root.transform,false); Stretch(child.GetComponent<RectTransform>()); node.image=child.GetComponent<Image>(); node.image.raycastTarget=kind=="Button";
            }
            if(kind=="Label" || kind=="Button")
            {
                var child=new GameObject("Text · 글씨",typeof(RectTransform),typeof(Text)); child.transform.SetParent(root.transform,false); Stretch(child.GetComponent<RectTransform>()); node.label=child.GetComponent<Text>(); node.label.raycastTarget=false;
            }
            if(kind=="Button")
            {
                node.button=root.AddComponent<Button>(); node.button.targetGraphic=node.image;
                var colors=node.button.colors; colors.disabledColor=Color.white; colors.normalColor=Color.white; colors.highlightedColor=Color.white; colors.selectedColor=Color.white; node.button.colors=colors;
                root.AddComponent<FlowButtonPressFeedback>();BindClickListener(node);
            }
            controls[key]=node; used.Add(key); return node;
        }
        private void QueueClick(SceneUiControl node) { var menu=FindAnyObjectByType<LifeMenuView>();if(menu!=null && menu.IsOpen)return; if(node.button.IsInteractable() && node.group==currentGroup && node.gameObject.activeInHierarchy) clicked=node.key; }
        public void BindAuthoredControls()
        {
            RebindExistingControls();
        }
        private Rect Project(Rect rect)
        {
            Vector3 a=GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMin,rect.yMin)),b=GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMax,rect.yMax));
            float scale=canvas.scaleFactor; return new Rect(a.x/scale,a.y/scale,(b.x-a.x)/scale,(b.y-a.y)/scale);
        }
        private void Place(SceneUiControl node,Rect rect,SceneUiControl parent=null)
        {
            Rect projected=Project(rect); var r=node.GetComponent<RectTransform>();
            Transform container=parent!=null ? parent.transform : Group(currentGroup);
            
            Vector2 p=new Vector2(projected.x,-projected.y);
            if(parent!=null) p-=parent.generatedPosition;
            if(!node.initialized)
            {
                node.authoredPositionOffset=r.anchoredPosition-node.generatedPosition;
                node.authoredSizeOffset=r.sizeDelta-node.generatedSize;
                // Newly created controls have no authored geometry yet.
                if(node.generatedSize==Vector2.zero) node.authoredPositionOffset=node.authoredSizeOffset=Vector2.zero;
                if(node.label!=null && node.generatedFontSize>0 && node.label.fontSize!=node.generatedFontSize && node.fontSizeOverride==0) node.fontSizeOverride=node.label.fontSize;
                if(node.image!=null && node.generatedSprite!=null && node.image.sprite!=node.generatedSprite && node.spriteOverride==null)node.spriteOverride=node.image.sprite;
                node.initialized=true;
            }
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);
            if(r.parent!=container) r.SetParent(container,false);
            node.generatedPosition=p; node.generatedSize=projected.size;
            r.anchoredPosition=p+node.positionOffset+node.authoredPositionOffset;
            r.sizeDelta=projected.size+node.sizeOffset+node.authoredSizeOffset;
            node.gameObject.SetActive(true);
        }
        /// <summary>Keep a compound visual's text and images above its own noninteractive background.</summary>
        public IDisposable PanelScope(Rect rect,GUIStyle style,[CallerMemberName]string caller="")
        {
            var previous=visualParent;
            if(repaint)
            {
                var node=Node(Key("Panel",caller),"Panel");Place(node,rect,previous);
                PaintImage(node,style.normal.background,GUI.color,true,false);Capture(node,previous);
                visualParent=node;
            }
            return new VisualParentScope(this,previous);
        }
        private sealed class VisualParentScope : IDisposable
        {
            private readonly SceneUiRenderer renderer;private readonly SceneUiControl previous;
            public VisualParentScope(SceneUiRenderer value,SceneUiControl prior){renderer=value;previous=prior;}
            public void Dispose(){renderer.visualParent=previous;}
        }
        private SceneUiControl Parent(Rect rect,bool fullContainment=false)
        { if(visualParent!=null)return visualParent;for(int i=buttonAreas.Count-1;i>=0;i--) { Rect area=buttonAreas[i].Key;if(area.Contains(rect.center) && (!fullContainment || rect.xMin>=area.xMin && rect.yMin>=area.yMin && rect.xMax<=area.xMax && rect.yMax<=area.yMax))return buttonAreas[i].Value; }return null; }
        public bool Button(Rect rect,string text,GUIStyle style,[CallerMemberName]string caller="")
        {
            string key=Key("Button",caller);
            bool activated=Event.current.type==EventType.Layout && GUI.enabled && clicked==key;
            if(repaint)
            {
                var node=Node(key,"Button"); Place(node,rect); node.button.interactable=GUI.enabled;
                bool invisible=string.IsNullOrEmpty(text)&&style.normal.background==null&&style.hover.background==null&&style.active.background==null;
                bool hovering=GUI.enabled&&rect.Contains(Event.current.mousePosition);
                PaintImage(node,hovering&&style.hover.background!=null?style.hover.background:style.normal.background,invisible?Color.clear:GUI.color,true,false);if(invisible)node.image.color=Color.clear;
                var captionStyle=style;if(hovering){captionStyle=new GUIStyle(style);captionStyle.normal.textColor=style.hover.textColor;}PaintText(node,text,captionStyle);
                buttonAreas.Add(new KeyValuePair<Rect,SceneUiControl>(rect,node)); Capture(node,null);
            }
            return DialogueAdvanceAudio.Click(activated);
        }
        public void Label(Rect rect,string text,GUIStyle style,[CallerMemberName]string caller="")
        {
            if(!repaint) return; var node=Node(Key("Label",caller),"Label"); var parent=Parent(rect); Place(node,rect,parent); PaintText(node,text,style); Capture(node,parent);
        }
        public void Box(Rect rect,GUIStyle style,[CallerMemberName]string caller="")
        { if(!repaint)return; var node=Node(Key("Panel",caller),"Panel"); Place(node,rect); PaintImage(node,style.normal.background,GUI.color,true,false); Capture(node,null); }
        public void Texture(Rect rect,Texture texture,ScaleMode mode=ScaleMode.StretchToFill,[CallerMemberName]string caller="")
        {
            if(!repaint)return;
            // Live output cannot become a Sprite. Its separate key also lets a caller switch
            // between a live texture and the existing sprite path without leaving either visible.
            bool live=texture is RenderTexture;
            var node=Node(Key(live ? "LiveTexture" : "Image",caller),"Image");
            var parent=Parent(rect,true);Place(node,rect,parent);
            if(live && node.spriteOverride==null)
            {
                node.image.gameObject.SetActive(false);
                var output=node.transform.Find("Live Texture · 렌더 출력");
                if(output==null)
                {
                    var child=new GameObject("Live Texture · 렌더 출력",typeof(RectTransform),typeof(RawImage));
                    child.transform.SetParent(node.transform,false);output=child.transform;
                }
                output.gameObject.SetActive(true);
                var raw=output.GetComponent<RawImage>();raw.texture=texture;raw.raycastTarget=false;
                raw.color=node.overrideImageColor ? node.imageColor*GUI.color : GUI.color;
                Stretch(raw.rectTransform);
                bool preserve=mode!=ScaleMode.StretchToFill;
                var fitter=raw.GetComponent<AspectRatioFitter>();
                if(preserve && fitter==null)fitter=raw.gameObject.AddComponent<AspectRatioFitter>();
                if(fitter!=null)
                {
                    fitter.enabled=preserve;
                    if(preserve){fitter.aspectMode=mode==ScaleMode.ScaleAndCrop ? AspectRatioFitter.AspectMode.EnvelopeParent : AspectRatioFitter.AspectMode.FitInParent;fitter.aspectRatio=texture.width/(float)Mathf.Max(1,texture.height);}
                }
                var mask=node.GetComponent<RectMask2D>();
                if(mode==ScaleMode.ScaleAndCrop && mask==null)mask=node.gameObject.AddComponent<RectMask2D>();
                if(mask!=null)mask.enabled=mode==ScaleMode.ScaleAndCrop;
                Capture(node,parent);return;
            }
            var liveOutput=node.transform.Find("Live Texture · 렌더 출력");
            if(liveOutput!=null)liveOutput.gameObject.SetActive(false);
            node.image.gameObject.SetActive(true);
            PaintImage(node,texture as Texture2D,GUI.color,false,mode==ScaleMode.ScaleToFit);
            Crop(node,mode==ScaleMode.ScaleAndCrop);Capture(node,parent);
        }
        public void RainbowFrame(Rect rect,float radius,float thickness,[CallerMemberName]string caller="")
        {
            if(!repaint)return;
            var node=Node(Key("RainbowFrame",caller),"Image");
            var parent=Parent(rect,true);Place(node,rect,parent);
            node.image.gameObject.SetActive(false);
            var frame=node.GetComponent<RoundedRainbowFrame>();
            if(frame==null)frame=node.gameObject.AddComponent<RoundedRainbowFrame>();
            float scale=GUI.matrix.MultiplyVector(Vector3.right).magnitude/canvas.scaleFactor;
            frame.Configure(radius,thickness,scale,GUI.color,parent?.button!=null ? parent.image : null);
            Capture(node,parent);
        }
        public void DrawSprite(Rect rect,Sprite sprite,ScaleMode mode=ScaleMode.ScaleToFit,[CallerMemberName]string caller="")
        {
            if(!repaint || sprite==null)return;
            var node=Node(Key("Image",caller),"Image"); Place(node,rect); node.generatedSprite=sprite;
            node.image.sprite=node.spriteOverride!=null ? node.spriteOverride : sprite; node.image.type=Image.Type.Simple;node.image.preserveAspect=mode==ScaleMode.ScaleToFit;node.image.color=node.overrideImageColor ? node.imageColor*GUI.color : GUI.color;
            Crop(node,mode==ScaleMode.ScaleAndCrop);Capture(node,null);
        }
        private void Crop(SceneUiControl node,bool crop)
        {
            var fitter=node.image.GetComponent<AspectRatioFitter>();
            if(crop && fitter==null)fitter=node.image.gameObject.AddComponent<AspectRatioFitter>();
            if(fitter!=null) { fitter.enabled=crop; if(crop) { fitter.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent; fitter.aspectRatio=node.image.sprite.rect.width/node.image.sprite.rect.height; } else Stretch(node.image.rectTransform); }
            var mask=node.GetComponent<RectMask2D>();if(crop && mask==null)mask=node.gameObject.AddComponent<RectMask2D>();if(mask!=null)mask.enabled=crop;
        }
        private void PaintText(SceneUiControl node,string caption,GUIStyle style)
        {
            if(node.label==null)return;
            if(!string.IsNullOrEmpty(caption))node.gameObject.name=node.kind+" · "+caption.Replace("\n"," ").Substring(0,Mathf.Min(36,caption.Replace("\n"," ").Length));
            node.label.text=string.IsNullOrEmpty(node.textOverride) ? caption : node.textOverride;
            node.label.font=node.fontOverride!=null ? node.fontOverride : style.font!=null ? style.font : fallbackFont;
            float scale=GUI.matrix.MultiplyVector(Vector3.right).magnitude/canvas.scaleFactor;
            if(style.name=="UDT3.DialogueHeader")node.label.text=System.Text.RegularExpressions.Regex.Replace(node.label.text,@"<size=(\d+)>",match=>"<size="+Mathf.Max(1,Mathf.RoundToInt(int.Parse(match.Groups[1].Value)*scale))+">");
            node.generatedFontSize=Mathf.Max(1,Mathf.RoundToInt((style.name=="UDT3.PrologueNarration" ? DialogueVisuals.PrologueNarrationLogicalPoints : style.fontSize>0 ? style.fontSize : 14)*scale));
            node.label.fontSize=style.name=="UDT3.DialogueBody"||style.name=="UDT3.DialogueHeader"||style.name=="UDT3.PrologueNarration" ? node.generatedFontSize : node.fontSizeOverride>0 ? node.fontSizeOverride : node.generatedFontSize;
            node.label.fontStyle=style.fontStyle; node.label.alignment=style.alignment; node.label.supportRichText=style.name=="UDT3.DialogueHeader";
            node.label.horizontalOverflow=style.wordWrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; node.label.verticalOverflow=VerticalWrapMode.Overflow;
            node.label.color=UiAccentPalette.Replace(node.overrideTextColor ? node.textColor*GUI.color : GUI.color*GUI.contentColor*style.normal.textColor);
            var r=node.label.rectTransform; r.offsetMin=new Vector2(style.padding.left*scale,style.padding.bottom*scale); r.offsetMax=new Vector2(-style.padding.right*scale,-style.padding.top*scale);
        }
        private void PaintImage(SceneUiControl node,Texture2D texture,Color tint,bool sliced,bool preserve)
        {
            Sprite sprite=texture!=null ? SpriteFor(texture,sliced) : roundedSprite;
            node.generatedSprite=sprite;
            node.image.sprite=node.spriteOverride!=null ? node.spriteOverride : sprite;
            node.image.type=sliced ? Image.Type.Sliced : Image.Type.Simple;
            node.image.preserveAspect=preserve; node.image.color=node.overrideImageColor ? UiAccentPalette.Replace(node.imageColor*tint) : UiAccentPalette.Replace(tint);
        }
        private Sprite SpriteFor(Texture2D texture,bool sliced)
        {
            if(sprites.TryGetValue(texture,out var sprite))return sprite;
            sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,sliced ? new Vector4(Mathf.Min(20,texture.width/3),Mathf.Min(20,texture.height/3),Mathf.Min(20,texture.width/3),Mathf.Min(20,texture.height/3)) : Vector4.zero);
            sprites[texture]=sprite;
#if UNITY_EDITOR
            if(CaptureHierarchy)
            {
                string folder="Assets/_UDT3/UI/SceneObjects/Generated"; Directory.CreateDirectory(folder);
                Texture2D readable=null; RenderTexture temporary=RenderTexture.GetTemporary(texture.width,texture.height,0,RenderTextureFormat.ARGB32); RenderTexture previous=RenderTexture.active;
                try { Graphics.Blit(texture,temporary); RenderTexture.active=temporary; readable=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false); readable.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0); readable.Apply(); byte[] png=readable.EncodeToPNG(); using(var sha=System.Security.Cryptography.SHA256.Create()) { string id=BitConverter.ToString(sha.ComputeHash(png)).Replace("-","").Substring(0,20); string path=folder+"/"+id+".png"; if(!File.Exists(path))File.WriteAllBytes(path,png); spritePaths[texture]=path; } }
                finally { RenderTexture.active=previous; RenderTexture.ReleaseTemporary(temporary); if(readable!=null)Destroy(readable); }
            }
#endif
            return sprite;
        }
        private void Capture(SceneUiControl node,SceneUiControl parent)
        {
#if UNITY_EDITOR
            if(!CaptureHierarchy)return;
            string spritePath="";
            if(node.image!=null && node.image.sprite!=null) { spritePaths.TryGetValue(node.image.sprite.texture,out spritePath); if(string.IsNullOrEmpty(spritePath))spritePath=AssetDatabase.GetAssetPath(node.image.sprite); }
            Captured[channel+"/"+node.key]=new SceneUiDescription { key=node.key,group=node.group,kind=node.kind,parentKey=parent?.key ?? "",position=node.generatedPosition,size=node.generatedSize,text=node.label?.text ?? "",fontSize=node.generatedFontSize,fontPath=node.label!=null ? AssetDatabase.GetAssetPath(node.label.font) : "",alignment=node.label!=null ? (int)node.label.alignment : 0,paddingMin=node.label!=null ? node.label.rectTransform.offsetMin : Vector2.zero,paddingMax=node.label!=null ? node.label.rectTransform.offsetMax : Vector2.zero,color=node.image!=null ? node.image.color : Color.white,textColor=node.label!=null ? node.label.color : Color.white,enabled=node.button==null || node.button.interactable,spritePath=spritePath ?? "",sliced=node.image!=null && node.image.type==Image.Type.Sliced,preserveAspect=node.image!=null && node.image.preserveAspect };
#endif
        }
        public SceneUiControl Author(SceneUiDescription d)
        {
            currentGroup=d.group; var node=Node(d.key,d.kind); var r=node.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1); r.anchoredPosition=d.position; r.sizeDelta=d.size;
            node.generatedPosition=d.position; node.generatedSize=d.size; node.generatedFontSize=d.fontSize;
#if UNITY_EDITOR
            if(node.image!=null) { node.image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(d.spritePath); node.image.color=d.color; node.image.type=d.sliced ? Image.Type.Sliced : Image.Type.Simple; node.image.preserveAspect=d.preserveAspect; node.generatedSprite=node.image.sprite; }
            if(node.label!=null) { node.label.text=d.text; node.label.font=AssetDatabase.LoadAssetAtPath<Font>(d.fontPath) ?? fallbackFont; node.label.fontSize=Mathf.Max(1,d.fontSize); node.label.color=d.textColor; node.label.alignment=(TextAnchor)d.alignment; node.label.supportRichText=false;node.label.rectTransform.offsetMin=d.paddingMin;node.label.rectTransform.offsetMax=d.paddingMax; }
#endif
            if(!string.IsNullOrEmpty(d.text))node.gameObject.name=d.kind+" · "+d.text.Replace("\n"," ").Substring(0,Mathf.Min(36,d.text.Replace("\n"," ").Length));
            if(node.button!=null) node.button.interactable=d.enabled;
            if(!string.IsNullOrEmpty(d.parentKey) && controls.TryGetValue(d.parentKey,out var parent)) { r.SetParent(parent.transform,false); r.anchoredPosition=d.position; r.sizeDelta=d.size; if(parent.button!=null && parent.label!=null && string.IsNullOrEmpty(parent.label.text) && !string.IsNullOrEmpty(d.text))parent.gameObject.name="Button · "+d.text.Replace("\n"," ").Substring(0,Mathf.Min(30,d.text.Replace("\n"," ").Length)); }
            return node;
        }
        public static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
        private void OnDestroy() { ClearCrossfade();foreach(var sprite in sprites.Values) if(sprite!=null)Destroy(sprite); if(Current==this)Current=null; }
    }
}

