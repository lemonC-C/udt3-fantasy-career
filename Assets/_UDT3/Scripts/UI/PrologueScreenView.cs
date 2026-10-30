using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class PrologueScreenView : MonoBehaviour
    {
        public enum MusicAction { Keep, Play, Stop }
        public enum BackgroundTransition { ThroughBlack, Crossfade }
        public enum SoundAction { Legacy, Keep, Play, Stop }
        [Serializable] public sealed class MusicCue {
            public MusicAction action;
            public AudioClip clip;
            [Range(0,1)] public float volume = .6f;
            [Min(0)] public float fadeSeconds = 2;
            public bool loop = true;
        }
        [Serializable] public sealed class SoundCue {
            public SoundAction action;
            public AudioClip clip;
            [Range(0,1)] public float volume = .7f;
            [Min(0)] public float delay;
            [Min(0)] public float fadeInSeconds, fadeOutSeconds;
            [Min(0)] public float crossfadeSeconds;
        }
        [Serializable] public sealed class Page
        {
            public int section, background;
            public BackgroundTransition backgroundTransition;
            public bool overrideTransition, forceBackgroundTransition;
            public PrologueManuscript.TransitionTiming transition = new PrologueManuscript.TransitionTiming();
            public string text, speaker, npcId;
            public string[] continuations = Array.Empty<string>();
            public SoundCue[] sounds = Array.Empty<SoundCue>();
            public MusicCue[] music = Array.Empty<MusicCue>();
            public int ReadingCount => 1 + (continuations?.Length ?? 0);
            public string ReadingText(int index) => index == 0 ? text : continuations[index - 1];
            public string TextThroughReading(int index) {
                var result = new System.Text.StringBuilder(text);
                for (int i = 1; i <= index; i++) result.Append('\n').Append(ReadingText(i));
                return result.ToString();
            }
            public bool dialogue;
            public Sprite portraitOverride;
        }
        [Serializable] public sealed class Manuscript { public Page[] pages; }
        public Text profile;
        public PrologueManuscript content;
        public Font cinematicFont;
        public NpcMediaCatalog portraits;
        [Tooltip("광장 / 귀환길 / 환영 / 돌벽 / 지워진 자리 / 떠나는 길. 연결된 원고의 배경을 사용합니다.")]
        public Sprite[] backgrounds = new Sprite[6];
        [Range(.05f,.18f)] public float letterboxHeight = .10f;
        private FlowSceneController flow;
        private FlowSession session;
        private Manuscript manuscript;
        private GameObject stage;
        private Image backdrop, previousBackdrop, dim, portrait, dialoguePanel, backgroundBlack, nextIcon, narrationNextIcon;
        private Text speakerRole;
        private bool detailedTransitions, transitioning;
        private PrologueManuscript.TransitionTiming transitionDefaults, activeTiming;
        private Coroutine pageTransition;
        public bool IsPageTransitioning => transitioning;
        private Texture2D dialoguePanelTexture;
        private Sprite dialoguePanelSprite,nextGlyphSprite,narrationGlyphSprite;
        private Text narration, dialogue, speaker, next;
        private int cursor;
        private int readingIndex;
        private int readingPrefixLength;
        private string fullPageText;
        private float visible, held, readyAt;
        private int previousBackground = -1;
        private bool armed, exiting;
        private NarrativeSoundPlayer soundPlayer;
        private Coroutine pendingSound;
        public bool IsMemoryNoticeVisible => FindAnyObjectByType<MemoryAcquisitionNotice>()!=null;
        public void DismissMemoryNotice()=>FindAnyObjectByType<MemoryAcquisitionNotice>()?.Dismiss();
        private Coroutine pendingMusic;
        private bool ownsMusic;
        private Action sequenceCompleted;
        private bool sequenceMode;
        // An owning saved event can retain its log identity when its current
        // line's presentation is rebuilt after pausing or retrying a save.
        [NonSerialized] public string SequenceReaderIdentity;
        [NonSerialized] public UnityEngine.Object SequenceReaderOwner;
        private UnityEngine.Object ReaderOwner => SequenceReaderOwner!=null ? SequenceReaderOwner : this;
        private UDT3.Runtime.MemoryCaptureRequest completionMemory;
        private bool hostPresentation;
        private bool hostPageTransitions, hostSequencePageShown;
        public bool UsesHostPageTransitions => hostPageTransitions;
        public float PresentedHostDimAlpha => hostPageTransitions && dim!=null ? dim.color.a : 0;
        public float PresentedHostBlackAlpha => hostPageTransitions && backgroundBlack!=null ? backgroundBlack.color.a : 0;
        public void InitializeSequence(DialogueSequenceManuscript manuscriptAsset, Sprite fallbackBackground, NpcMediaCatalog fallbackPortraits, Action completed, Func<string,string> resolve = null, bool presentInHost=false, DialogueSceneTiming hostTiming=null) {
            hostPresentation=presentInHost;
            hostPageTransitions=presentInHost && hostTiming!=null;
            hostSequencePageShown=false;
            sequenceMode=true;sequenceCompleted=completed;session=FlowSession.Get();
            InitializeContent(manuscriptAsset);
            if(hostPageTransitions){
                // The in-game host already revealed the first scene. Only subsequent page
                // background changes use these common times; the author's asset stays intact.
                detailedTransitions=true;
                transitionDefaults=new PrologueManuscript.TransitionTiming {
                    blackHold=DialogueSceneTiming.Seconds(hostTiming.blackHold),
                    backgroundFadeIn=DialogueSceneTiming.Seconds(hostTiming.backgroundFadeIn),
                    backgroundFadeOut=DialogueSceneTiming.Seconds(hostTiming.backgroundFadeOut),
                    backgroundHold=DialogueSceneTiming.Seconds(hostTiming.backgroundHold),
                    dimFadeIn=DialogueSceneTiming.Seconds(hostTiming.dimFadeIn),
                    dimFadeOut=DialogueSceneTiming.Seconds(hostTiming.dimFadeOut)
                };
            }
            if(resolve!=null)foreach(var page in manuscript.pages){page.text=resolve(page.text);page.speaker=resolve(page.speaker);for(int i=0;i<page.continuations.Length;i++)page.continuations[i]=resolve(page.continuations[i]);}
            if(portraits==null)portraits=fallbackPortraits;
            for(int i=0;i<backgrounds.Length;i++)if(backgrounds[i]==null)backgrounds[i]=fallbackBackground;
            previousBackground=manuscript.pages[0].background;
            Build();ShowPage();
        }
        public int PageIndex => cursor;
        public string PresentedText => PageCount > 0 ? manuscript.pages[cursor].TextThroughReading(readingIndex) : "";
        public string PresentedSpeaker => PageCount > 0 ? (manuscript.pages[cursor].speaker=="PLAYER"?session.playerName:manuscript.pages[cursor].speaker) : "";
        public bool PresentedPlayer => PresentedDialogue && DialogueReaderUI.IsPlayerSpeaker(manuscript.pages[cursor].npcId,manuscript.pages[cursor].speaker,session?.playerName);
        public bool PresentedDialogue => PageCount > 0 && manuscript.pages[cursor].dialogue;
        public Sprite PresentedBackground => backdrop?.sprite;
        public Sprite PresentedPortrait => PresentedPlayer ? null : portrait?.sprite;
        public string RevealedText => transitioning || string.IsNullOrEmpty(fullPageText) ? "" : fullPageText.Substring(0,Mathf.Min(fullPageText.Length,readingPrefixLength+Mathf.Min(CurrentText.Length,Mathf.FloorToInt(visible))));
        public int PageCount => manuscript?.pages?.Length ?? 0;
        public int ReadingIndex => readingIndex;
        public int ReadingCount => PageCount > 0 ? manuscript.pages[cursor].ReadingCount : 0;
        private string CurrentText => manuscript.pages[cursor].ReadingText(readingIndex);
        public bool TextComplete => !transitioning && PageCount > 0 && visible >= CurrentText.Length;
        public void Bind(FlowSceneController owner) { owner.prologueSummary = profile; }
        public void Initialize(FlowSceneController owner)
        {
            flow = owner; session = FlowSession.Get();
            var authored = content != null ? content : Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent");
            InitializeContent(authored);
            Build(); ShowPage();
        }
        private void InitializeContent(PrologueManuscript authored) {
            if (authored == null) throw new InvalidOperationException("프롤로그 원고가 연결되지 않았습니다.");
            string error = authored.ValidationError();
            if (error != null) throw new InvalidOperationException(error);
            // Snapshot text so an editor change cannot alter an in-flight page or its cursor.
            manuscript = new Manuscript { pages = Array.ConvertAll(authored.pages, page => new Page {
                section=page.section, background=page.background, text=page.text, speaker=page.speaker,
                backgroundTransition=page.backgroundTransition,
                overrideTransition=page.overrideTransition, forceBackgroundTransition=page.forceBackgroundTransition, transition=page.transition?.Copy(),
                npcId=page.dialogue && DialogueReaderUI.IsPlayerSpeaker(page.npcId,page.speaker,session?.playerName) ? "PLAYER" : page.npcId, dialogue=page.dialogue, portraitOverride=page.portraitOverride,
                continuations=page.continuations == null ? Array.Empty<string>() : (string[])page.continuations.Clone(),
                sounds=page.sounds == null ? Array.Empty<SoundCue>() : Array.ConvertAll(page.sounds, cue => cue == null ? null : new SoundCue { action=cue.action, clip=cue.clip, volume=cue.volume, delay=cue.delay, fadeInSeconds=cue.fadeInSeconds, fadeOutSeconds=cue.fadeOutSeconds, crossfadeSeconds=cue.crossfadeSeconds }),
                music=page.music == null ? Array.Empty<MusicCue>() : Array.ConvertAll(page.music, cue => cue == null ? null : new MusicCue { action=cue.action, clip=cue.clip, volume=cue.volume, fadeSeconds=cue.fadeSeconds, loop=cue.loop }) }) };
            completionMemory=authored.completionMemory==null || !authored.completionMemory.Complete?null:JsonUtility.FromJson<UDT3.Runtime.MemoryCaptureRequest>(JsonUtility.ToJson(authored.completionMemory));
            backgrounds = (Sprite[])authored.backgrounds.Clone();
            cinematicFont = authored.font;
            portraits = authored.portraits;
            letterboxHeight = authored.letterboxHeight;
            // Host NPC/Core presentation retains its existing scene transitions.
            detailedTransitions = authored.detailedTransitions && !sequenceMode;
            transitionDefaults = authored.transitions?.Copy();
            if (PageCount == 0) throw new InvalidOperationException("Prologue manuscript empty.");
        }
        private RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero; return rect;
        }
        private Image Box(string name, Transform parent, Vector2 min, Vector2 max, Color color)
        {
            var image = Rect(name, parent, min, max).gameObject.AddComponent<Image>();
            image.color = color; image.raycastTarget = false; return image;
        }
        private Text Label(string name, Transform parent, Vector2 min, Vector2 max, int size, Color color)
        {
            var text = Rect(name, parent, min, max).gameObject.AddComponent<Text>();
            text.font = cinematicFont != null ? cinematicFont : profile != null ? profile.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.color = color; text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate;
            text.supportRichText = true; text.raycastTarget = false; return text;
        }
        private void Build()
        {
            soundPlayer = gameObject.AddComponent<NarrativeSoundPlayer>();
            if(!sequenceMode)foreach (var button in flow.GetComponentsInChildren<Button>(true)) button.interactable = false;
            stage = new GameObject("Prologue Cinematic", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            // A dialogue host may be inside the life Canvas. Nested canvases inherit its
            // tiny host rectangle instead of the screen, clipping text and shrinking art.
            if(!sequenceMode)stage.transform.SetParent(transform, false);
            var canvas = stage.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
            if(sequenceMode)Box("Block underlying buttons",stage.transform,Vector2.zero,Vector2.one,Color.clear).raycastTarget=true;
            var scaler = stage.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080); scaler.matchWidthOrHeight = .5f;
            Box("Blank Background", stage.transform, Vector2.zero, Vector2.one, new Color(.22f,.24f,.23f,1));
            previousBackdrop = Box("Previous Background · Crossfade", stage.transform, Vector2.zero, Vector2.one, Color.white);
            previousBackdrop.enabled=false;
            backdrop = Box("Background Slot", stage.transform, Vector2.zero, Vector2.one, Color.white);
            dim = Box("Dim 70", stage.transform, Vector2.zero, Vector2.one, new Color(0,0,0,.70f));
            portrait = Box("Speaking Character", stage.transform, new Vector2(.307f,-.253f), new Vector2(.693f,.933f), Color.white);
            portrait.preserveAspect = true;
            narration = Label("Narration", stage.transform, new Vector2(.26f,.38f), new Vector2(.74f,.62f), DialogueVisuals.PrologueNarrationReferencePoints, Color.white);
            dialoguePanel = Box("Dialogue Panel", stage.transform, new Vector2(.26f,Mathf.Max(.12f,letterboxHeight+.02f)), new Vector2(.74f,.29f), new Color(.98f,.98f,.95f,.94f));
            // Use the same rounded panel shape as the life/dialogue UI. Nine-slicing
            // preserves its corner radius without stretching it across the wide box.
            dialoguePanelTexture = GameGuiTheme.CreateTexture(Color.white, true, 20);
            dialoguePanelSprite = Sprite.Create(dialoguePanelTexture,
                new UnityEngine.Rect(0,0,64,64), new Vector2(.5f,.5f), 100, 0,
                SpriteMeshType.FullRect, new Vector4(20,20,20,20));
            dialoguePanel.sprite = dialoguePanelSprite;
            dialoguePanel.type = Image.Type.Sliced;
            speaker = Label("Speaker", dialoguePanel.transform, new Vector2(.035f,.70f), new Vector2(.45f,.94f), 30, new Color(.20f,.26f,.23f));
            speaker.fontStyle=FontStyle.Normal;speaker.alignment=TextAnchor.LowerLeft;
            speakerRole=Label("Speaker Job",dialoguePanel.transform,new Vector2(.25f,.70f),new Vector2(.95f,.94f),20,new Color(.42f,.49f,.32f));
            speakerRole.alignment=TextAnchor.LowerLeft;
            dialogue = Label("Dialogue", dialoguePanel.transform, new Vector2(.035f,.14f), new Vector2(.91f,.70f), 25, new Color(.16f,.21f,.18f));
            next = Label("Next", stage.transform, new Vector2(.80f,.105f), new Vector2(.88f,.14f), 20, Color.white);
            next.alignment = TextAnchor.MiddleRight;
            nextIcon=Box("대화 다음 · 원형 화살표",dialoguePanel.transform,new Vector2(.92f,.08f),new Vector2(.975f,.30f),Color.white);
            narrationNextIcon=Box("나레이션 다음 · 원형 화살표",narration.transform,new Vector2(.91f,.02f),new Vector2(.98f,.20f),Color.white);
            nextIcon.rectTransform.anchorMin=nextIcon.rectTransform.anchorMax=new Vector2(1,0);nextIcon.rectTransform.pivot=new Vector2(1,0);nextIcon.rectTransform.anchoredPosition=new Vector2(-24,18);nextIcon.rectTransform.sizeDelta=new Vector2(36.5f,36.5f);narrationNextIcon.rectTransform.anchorMin=narrationNextIcon.rectTransform.anchorMax=new Vector2(1,0);narrationNextIcon.rectTransform.pivot=new Vector2(1,0);narrationNextIcon.rectTransform.sizeDelta=new Vector2(33.57f,33.57f);
            nextGlyphSprite=Sprite.Create(DialogueVisuals.NextTexture,new UnityEngine.Rect(0,0,96,96),new Vector2(.5f,.5f));nextIcon.sprite=nextGlyphSprite;nextIcon.preserveAspect=true;narrationGlyphSprite=Sprite.Create(DialogueVisuals.WhiteNextTexture,new UnityEngine.Rect(0,0,96,96),new Vector2(.5f,.5f));narrationNextIcon.sprite=narrationGlyphSprite;narrationNextIcon.preserveAspect=true;
            Box("Letterbox Top", stage.transform, new Vector2(0,1-letterboxHeight), Vector2.one, Color.black);
            Box("Letterbox Bottom", stage.transform, Vector2.zero, new Vector2(1,letterboxHeight), Color.black);
            backgroundBlack = Box("Manuscript Transition Black",stage.transform,Vector2.zero,Vector2.one, detailedTransitions && !hostPageTransitions ? Color.black : Color.clear);
            GameAspectRatio.ConstrainCanvas(canvas);
            if(hostPresentation)stage.SetActive(false);
        }
        private void ShowPage()
        {
            if(detailedTransitions){
                transitioning=true;armed=false;held=0;
                if(pageTransition!=null)StopCoroutine(pageTransition);
                if(hostPageTransitions){
                    // A delayed cue for the outgoing page must not fire in its black exit.
                    if(pendingSound!=null){StopCoroutine(pendingSound);pendingSound=null;}
                    if(pendingMusic!=null){StopCoroutine(pendingMusic);pendingMusic=null;}
                }
                pageTransition=StartCoroutine(TransitionPage());return;
            }
            ApplyPage();
        }
        private void ApplyPage()
        {
            var page = manuscript.pages[cursor]; readingIndex = 0; visible = held = 0; armed = false;
            readingPrefixLength = 0; fullPageText = page.TextThroughReading(page.ReadingCount - 1);
            readyAt = Time.unscaledTime + (previousBackground != page.background ? .42f : 0);
            previousBackground = page.background;
            backdrop.color=Color.white;
            backdrop.sprite = backgrounds != null && page.background >= 0 && page.background < backgrounds.Length ? backgrounds[page.background] : null;
            backdrop.enabled = backdrop.sprite != null;
            if(hostPageTransitions)hostSequencePageShown=true;
            portrait.sprite = !page.dialogue || PresentedPlayer ? null : page.portraitOverride != null ? page.portraitOverride :
                portraits != null && !string.IsNullOrEmpty(page.npcId) ? portraits.Find(page.npcId)?.portraitSprite : null;
            portrait.enabled = portrait.sprite != null;
            narration.gameObject.SetActive(!page.dialogue); dialoguePanel.gameObject.SetActive(page.dialogue);
            speaker.text = page.speaker == "PLAYER" ? session.playerName : page.speaker;
            var plainSpeaker=speaker.text;var profession=DialogueVisuals.Role(plainSpeaker,page.npcId);speaker.text=DialogueVisuals.HeaderText(plainSpeaker,profession,20);speakerRole.text="";speaker.rectTransform.anchorMax=new Vector2(.95f,.94f);
            var roleRect=speakerRole.rectTransform;roleRect.anchorMin=new Vector2(.035f,.70f);roleRect.anchorMax=new Vector2(.95f,.94f);roleRect.offsetMin=new Vector2(speaker.preferredWidth+16,0);roleRect.offsetMax=Vector2.zero;
            SetContentVisible(Time.unscaledTime >= readyAt);
            PaintText();
            ScheduleSound(true);
            ScheduleMusic();
        }
        private IEnumerator FadeImage(Image image, float target, float seconds) {
            float start=image.color.a;
            for(float elapsed=0;elapsed<seconds;){
                yield return null;elapsed+=Time.unscaledDeltaTime;
                Color c=image.color;c.a=Mathf.Lerp(start,target,Mathf.Clamp01(elapsed/seconds));image.color=c;
            }
            Color final=image.color;final.a=target;image.color=final;
        }
        private IEnumerator TransitionPage() {
            var page=manuscript.pages[cursor];
            activeTiming=(hostPageTransitions ? transitionDefaults : page.overrideTransition?page.transition:transitionDefaults).Copy();
            bool first=previousBackground<0;
            Sprite nextBackground=backgrounds!=null && page.background>=0 && page.background<backgrounds.Length ? backgrounds[page.background] : null;
            bool change=hostPageTransitions ? hostSequencePageShown &&
                (backdrop.sprite!=nextBackground || page.forceBackgroundTransition) :
                first || previousBackground!=page.background || page.forceBackgroundTransition;
            // Let the scene entrance finish while our own curtain still covers frame one.
            while(flow!=null && flow.IsUiTransitioning)yield return null;
            if(change){
                narration.gameObject.SetActive(false);dialoguePanel.gameObject.SetActive(false);portrait.enabled=false;next.text="";
                bool crossfade=!hostPageTransitions && !first && page.backgroundTransition==BackgroundTransition.Crossfade;
                if(!first){
                    yield return FadeImage(dim,0,activeTiming.dimFadeOut);
                    if(!crossfade)yield return FadeImage(backgroundBlack,1,activeTiming.backgroundFadeOut);
                }
                if(crossfade){
                    // Keep the old image opaque below the new one: fading only the top
                    // avoids a dark dip that two independently fading images would cause.
                    previousBackdrop.sprite=backdrop.sprite;previousBackdrop.enabled=backdrop.enabled;
                    previousBackdrop.color=Color.white;
                    ApplyPage();SetContentVisible(false);dim.color=Color.clear;
                    backdrop.color=new Color(1,1,1,0);
                    if(backdrop.enabled)yield return FadeImage(backdrop,1,activeTiming.backgroundCrossfade);
                    else yield return FadeImage(previousBackdrop,0,activeTiming.backgroundCrossfade);
                    previousBackdrop.enabled=false;previousBackdrop.sprite=null;
                }else{
                    if(activeTiming.blackHold>0)yield return new WaitForSecondsRealtime(activeTiming.blackHold);
                    ApplyPage();SetContentVisible(false);dim.color=Color.clear;
                    yield return FadeImage(backgroundBlack,0,activeTiming.backgroundFadeIn);
                }
                if(activeTiming.backgroundHold>0)yield return new WaitForSecondsRealtime(activeTiming.backgroundHold);
                yield return FadeImage(dim,.70f,activeTiming.dimFadeIn);
            }else ApplyPage();
            transitioning=false;readyAt=Time.unscaledTime;SetContentVisible(true);PaintText();pageTransition=null;
        }
        private void ScheduleMusic() {
            if (pendingMusic != null) { StopCoroutine(pendingMusic); pendingMusic = null; }
            var cues=manuscript.pages[cursor].music;
            if (cues == null || readingIndex >= cues.Length || cues[readingIndex] == null || cues[readingIndex].action == MusicAction.Keep) return;
            pendingMusic=StartCoroutine(ApplyMusic(cues[readingIndex]));
        }
        private IEnumerator ApplyMusic(MusicCue cue) {
            while(transitioning)yield return null;
            yield return new WaitForSecondsRealtime(Mathf.Max(0,readyAt-Time.unscaledTime));
            pendingMusic=null;
            if (exiting) yield break;
            ownsMusic=true;
            session.PlayNarrativeMusic(cue.action == MusicAction.Stop ? null : cue.clip, cue.volume, cue.fadeSeconds, cue.loop);
        }
        private void ScheduleSound(bool newPage) {
            if (pendingSound != null) { StopCoroutine(pendingSound); pendingSound = null; }
            var cues = manuscript.pages[cursor].sounds;
            var cue=cues!=null && readingIndex<cues.Length?cues[readingIndex]:null;
            if(cue?.action==SoundAction.Keep)return;
            if(cue==null || (cue.action==SoundAction.Legacy && cue.clip==null)) { if(newPage)soundPlayer.Stop(true);return; }
            pendingSound = StartCoroutine(PlaySound(cue));
        }
        private IEnumerator PlaySound(SoundCue cue) {
            while(transitioning)yield return null;
            // Begin relative to text appearance, including the initial background-only hold.
            yield return new WaitForSecondsRealtime(Mathf.Max(0,readyAt-Time.unscaledTime) + Mathf.Max(0,cue.delay));
            pendingSound = null;
            if (exiting) yield break;
            if(cue.action==SoundAction.Stop)soundPlayer.StopWithFade(cue.fadeOutSeconds);
            else soundPlayer.Play(cue, session.effectsVolume);
        }
        private void StopSound() {
            if (pendingSound != null) { StopCoroutine(pendingSound); pendingSound = null; }
            if (soundPlayer != null) soundPlayer.Stop(true);
        }
        private void OnDisable() {
            if(pageTransition!=null){StopCoroutine(pageTransition);pageTransition=null;}
            transitioning=false;
            if(sequenceMode && stage!=null)stage.SetActive(false);
            StopSound();
            if(soundPlayer != null) soundPlayer.Stop(false);
            if (pendingMusic != null) { StopCoroutine(pendingMusic); pendingMusic=null; }
            if (!sequenceMode && ownsMusic && session != null) { session.ReleaseNarrativeMusic(); ownsMusic=false; }
        }
        private void SetContentVisible(bool ready)
        {
            var page = manuscript.pages[cursor];
            dim.color = new Color(0,0,0,ready ? .70f : 0);
            narration.gameObject.SetActive(ready && !page.dialogue);
            dialoguePanel.gameObject.SetActive(ready && page.dialogue);
            portrait.enabled = ready && portrait.sprite != null;
        }
        private void PaintText()
        {
            var page = manuscript.pages[cursor]; string text = fullPageText;
            int count = readingPrefixLength + Mathf.Min(CurrentText.Length, Mathf.FloorToInt(visible));
            // Transparent suffix preserves final line wrapping while revealing left to right.
            string value = text.Substring(0,count) + "<color=#00000000>" + text.Substring(count) + "</color>";
            (page.dialogue ? dialogue : narration).text = value; next.text = "";if(nextIcon!=null)nextIcon.gameObject.SetActive(TextComplete&&page.dialogue);if(narrationNextIcon!=null)narrationNextIcon.gameObject.SetActive(TextComplete&&!page.dialogue);
        }
        private void Update()
        {
            if (soundPlayer != null && session != null) soundPlayer.MasterVolume = session.effectsVolume;
            if(stage==null)return;
            BindReader();
            if(exiting)return;
            if(!Application.isFocused)return;
            if(DialogueReaderUI.BlocksPointer){armed=false;held=0;return;}
            if(!sequenceMode && flow!=null && flow.IsUiTransitioning){armed=false;held=0;return;}
            if(transitioning)return;
            if (Time.unscaledTime < readyAt) return;
            SetContentVisible(true);
            var touch = Touchscreen.current?.primaryTouch;
            bool useTouch = touch != null && (touch.press.isPressed || touch.press.wasReleasedThisFrame);
            var mouse = Mouse.current;
            bool down = useTouch ? touch.press.wasPressedThisFrame : mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool up = useTouch ? touch.press.wasReleasedThisFrame : mouse != null && mouse.leftButton.wasReleasedThisFrame;
            bool pressed = useTouch ? touch.press.isPressed : mouse != null && mouse.leftButton.isPressed;
            Vector2 point = useTouch ? touch.position.ReadValue() : mouse != null ? mouse.position.ReadValue() : new Vector2(-1,-1);
            bool inside = point.x >= 0 && point.y >= 0 && point.x < Screen.width && point.y < Screen.height;
            if(down){bool wasComplete=TextComplete;if(inside&&!wasComplete)RevealNow();armed=inside&&wasComplete;}
            held = pressed ? held + Time.unscaledDeltaTime : 0;
            visible += Time.unscaledDeltaTime * 30; PaintText();
            if (useTouch && touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled) armed = false;
            if (up) { bool advance = armed && inside; armed = false; if (advance) Advance(); }
        }
        public void RevealNow(){if(!transitioning&&PageCount>0){visible=CurrentText.Length;PaintText();}}
        private void BindReader(){
            if(!sequenceMode)return; // The standalone prologue deliberately has no auto/log/skip toolbar.
            if(exiting){DialogueReaderUI.Hold(ReaderOwner);return;}
            Vector2 size;Rect panel;
            if(transitioning){size=new Vector2(1920,1080);DialogueReaderUI.Bind(ReaderOwner,"transition:"+GetEntityId(),"","",false,false,RevealNow,Advance,DialogueVisuals.Panel(size,false),size);return;}
            if(hostPresentation){LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out _,out size);panel=DialogueVisuals.Panel(size,!PresentedDialogue,PresentedText);}
            else {size=new Vector2(1920,1080);panel=new Rect(size.x*.26f,size.y*(PresentedDialogue?.71f:.38f),size.x*.48f,size.y*.24f);}
            var page=PageCount>0?manuscript.pages[cursor]:null;
            bool player=PresentedPlayer;
            string npcId=PresentedDialogue&&!player?page?.npcId??"":"";
            var media=DialogueReaderUI.FindPortraitMedia(npcId,portraits);
            DialogueReaderUI.Bind(ReaderOwner,(string.IsNullOrEmpty(SequenceReaderIdentity)?"sequence:"+GetEntityId():SequenceReaderIdentity)+":"+cursor+":"+readingIndex,PresentedDialogue?PresentedSpeaker:"",CurrentText,TextComplete,!transitioning&&Time.unscaledTime>=readyAt&&(flow==null||!flow.IsUiTransitioning),RevealNow,Advance,panel,size,player,npcId,PresentedPortrait,media?.relationshipFaceCrop);
        }
        private void OnApplicationFocus(bool focused) { if (!focused) { armed = false; held = 0; } }
        private void OnDestroy()
        {
            if(sequenceMode && stage!=null)Destroy(stage);
            if (dialoguePanelSprite != null) Destroy(dialoguePanelSprite);
            if(nextGlyphSprite!=null)Destroy(nextGlyphSprite);if(narrationGlyphSprite!=null)Destroy(narrationGlyphSprite);
            if (dialoguePanelTexture != null) Destroy(dialoguePanelTexture);
        }
        public void Advance()
        {
            if (!TextComplete || exiting) return;
            DialogueAdvanceAudio.Play();
            if (readingIndex + 1 < ReadingCount) {
                readingPrefixLength += CurrentText.Length + 1;
                readingIndex++; visible = held = 0; armed = false;
                // Keep background, portrait, dim and panel intact between reading segments.
                PaintText(); ScheduleSound(false); ScheduleMusic(); return;
            }
            if (cursor + 1 < PageCount) { cursor++; ShowPage(); }
            else BeginLife();
        }
        public void BeginLife()
        {
            if (session == null || exiting || cursor != PageCount - 1 || readingIndex != ReadingCount - 1 || !TextComplete) return;
            if(sequenceMode){exiting=true;StartCoroutine(FinishSequence());return;}
            if (!session.profileConfirmed) { next.text = "이름·생일 설정 필요"; return; }
            exiting = true; StartCoroutine(Finish());
        }
        private IEnumerator FinishSequence() {
            StopSound();
            if(pendingMusic!=null){StopCoroutine(pendingMusic);pendingMusic=null;}
            float seconds=soundPlayer!=null?soundPlayer.RemainingFadeSeconds:0;
            if(seconds>0)yield return new WaitForSecondsRealtime(seconds);
            sequenceCompleted?.Invoke();
        }
        private IEnumerator Finish()
        {
            StopSound();
            if (pendingMusic != null) { StopCoroutine(pendingMusic); pendingMusic=null; }
            narration.gameObject.SetActive(false); dialoguePanel.gameObject.SetActive(false); portrait.enabled = false; next.text = "";
            if(detailedTransitions)yield return FadeImage(dim,0,activeTiming.dimFadeOut);
            else dim.color = Color.clear;
            if(flow.TransitionPlan==null){
                yield return new WaitForSecondsRealtime(.4f);
                Box("Ending Black",stage.transform,Vector2.zero,Vector2.one,Color.black);
                yield return new WaitForSecondsRealtime(.2f);
            }
            session.completedPrologueMemory=completionMemory;
            session.startFresh = true; flow.Navigate(GameFlowScreen.Life);
        }
    }
}
