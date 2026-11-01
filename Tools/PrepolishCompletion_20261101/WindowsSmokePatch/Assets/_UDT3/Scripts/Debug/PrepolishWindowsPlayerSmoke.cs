using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
namespace UDT3.DebugTools
{
    // Build-copy injection only. Without this explicit CLI opt-in the inactive anchor does nothing.
    public sealed class PrepolishWindowsPlayerSmoke:MonoBehaviour
    {
        const string Flag="-udt3-prepolish-smoke",Company="UDT3_AutomatedAudit",Product="C02ResponsibilityConfirm";
        const string FolderPrefix="D:/Temp/UDT3PrepolishSmoke_";
        const string KoreanName="한글검수별";
        public GameTypography auditTypography;
        [Serializable] sealed class ScreenshotProof
        {
            public string label,path,sha256,source;public int width,height,minimumChannel,maximumChannel,nativeControlGraphics,rootCanvases;
            public long bytes,nonblackPixels,controlDifferencePixels;public bool nonblackPass,nativeControlsVisible,propertiesRestored;
        }
        [Serializable] sealed class ExtraMenuProof
        {
            public string menu,dataStatus,slotBefore,slotAfter;public int ownedCount,totalCount,lockedCount;
            public string[] ownedCardIds,lockedCardIds;public bool opened,closed,modalBlocksTitle,readOnly,emptyStateVerified;
            public float musicBefore,musicAfter,effectsBefore,effectsAfter;
        }
        [Serializable] sealed class PrologueReadiness
        {public string scenePath,text,scope="Native reader readiness API only. The public RevealNow API substitutes one reveal click; no OS focus/input or Prologue visual PASS is claimed.";public int pageIndex,pageCount,revealIssuedFrame,revealObservedFrame;public bool actualScene,entranceFinished,readerReady,applicationFocusedAtReveal,revealApiInvoked,textComplete,textMatchesPresented;}
        sealed class CanvasCaptureState
        {
            public Canvas canvas;public RenderMode mode;public Camera camera;public float planeDistance;
            public RectTransform rect;public Vector2 anchorMin,anchorMax,pivot,sizeDelta;public Vector3 position,scale;public Quaternion rotation;
            public CanvasCaptureState(Canvas value)
            {canvas=value;mode=value.renderMode;camera=value.worldCamera;planeDistance=value.planeDistance;rect=(RectTransform)value.transform;
             anchorMin=rect.anchorMin;anchorMax=rect.anchorMax;pivot=rect.pivot;sizeDelta=rect.sizeDelta;position=rect.anchoredPosition3D;scale=rect.localScale;rotation=rect.localRotation;}
            public void Restore()
            {canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=planeDistance;rect.anchorMin=anchorMin;rect.anchorMax=anchorMax;rect.pivot=pivot;rect.sizeDelta=sizeDelta;rect.anchoredPosition3D=position;rect.localScale=scale;rect.localRotation=rotation;}
            public bool Restored()=>canvas!=null&&canvas.renderMode==mode&&canvas.worldCamera==camera&&Mathf.Approximately(canvas.planeDistance,planeDistance)&&rect.anchorMin==anchorMin&&rect.anchorMax==anchorMax&&rect.pivot==pivot&&rect.sizeDelta==sizeDelta&&rect.anchoredPosition3D==position&&rect.localScale==scale&&rect.localRotation==rotation;
        }
        [Serializable] sealed class NavigationProof
        {
            public string button,sourceScene,targetScene,arrivedScene;public int issuedFrame,arrivedFrame;
            public bool sourceReady,sourceEntranceFinished,targetReady,targetEntranceFinished,observedSceneChange;public double elapsedSeconds;
        }
        [Serializable] sealed class Receipt
        {
            public string version="PREPOLISH_WINDOWS_PLAYER_SMOKE_V5",status="RUNNING",failure="",startedUtc,finishedUtc,company,product,unityVersion,profile,policyResource,saveName,evidenceFolder,persistentDataPath;
            public string scope="Actual private Windows player Boot -> native Title -> Options/Gallery/MusicRoom open/close -> CharacterCreation -> Korean Unicode InputField/profile commit -> Prologue. Native UGUI onClick/public view APIs replace OS mouse/keyboard. This verifies Unicode preservation/glyph availability, not real Korean IME composition or all gameplay. Each navigation waits for actual FlowSceneController transition and entrance completion, then requires a changed target scene before continuing.";
            public string visualScope="Five actual native uGUI screens (Title menu, Options, Gallery, MusicRoom, Korean-name input) are rendered offscreen by the current URP SingleCameraRequest. Temporary camera/canvas/graphic properties are restored exactly. Nonblack pixel and native-control visibility difference checks are mandatory. Hidden-window backbuffer captures are diagnostic only and never independently confer visual PASS. Prologue is verified through native readiness and public reveal APIs only; no Prologue visual acceptance is claimed.";
            public string storageScope="A separate freshly created current-profile RunState is saved/loaded only under the explicit smoke evidence directory; ordinary game slots are observed unchanged and never restored. No Owner save access.";
            public string[] scenePaths;public int assertions,renderCallbacks,errors;public bool bootObserved,titleMenuRendered,optionsOpened,optionsClosed,galleryOpened,galleryClosed,galleryReadOnly,musicOpened,musicClosed,koreanNamePreserved,prologueRendered,profileFullAlpha,isolatedSaveLoaded,nativeSlotUnchanged,apiPass,visualPass,prologueReaderReady,prologueVisualVerified=false,offscreenPropertiesRestored=true,ownerSaveAccess=false,nativeDeviceInput=false;
            public string nativeSlotBefore,nativeSlotAfter,isolatedSavePath,isolatedRunId,isolatedSaveSha256,currentMode;public bool applicationFocused;
            public List<NavigationProof> navigation=new List<NavigationProof>();
            public ExtraMenuProof optionsProof,galleryProof;public PrologueReadiness prologueReadiness;public List<ScreenshotProof> backbufferScreenshots=new List<ScreenshotProof>();
            public List<ScreenshotProof> screenshots=new List<ScreenshotProof>();public List<string> runtimeErrors=new List<string>();
        }
        Receipt report;string folder,mode="title",pendingShot,pendingLabel,nextMode,nativeSlot;
        double deadline,phaseStarted;int phaseFrame,drawBase,renderCount,shotFrame;
        NavigationProof pendingNavigation;GameFlowScreen navigationTarget;string navigationNext;double navigationStarted;
        bool finishing;TitleScreenView title;CharacterCreationView creation;LifeCalendar calendar;
        static void Need(bool value,string text){if(!value)throw new InvalidOperationException(text);}
        void Check(bool value,string text){report.assertions++;Need(value,text);}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OptIn()
        {
            if(Application.isEditor)return;string[] a=Environment.GetCommandLineArgs();if(!a.Contains(Flag))return;
            try
            {
                Need(a.Count(x=>x==Flag)==1&&Application.platform==RuntimePlatform.WindowsPlayer&&Application.companyName==Company&&Application.productName==Product,"Explicit dedicated Windows audit identity required");
                Need(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null,"Real graphics required; do not use -nographics");
                int i=Array.IndexOf(a,Flag);Need(i+1<a.Length&&!a[i+1].StartsWith("-",StringComparison.Ordinal),"Explicit new evidence directory required");
                string destination=ValidateFolder(a[i+1]);Need(SceneManager.GetActiveScene().buildIndex==0&&SceneManager.GetActiveScene().path==FlowSceneController.ScenePath(GameFlowScreen.Boot),"Original Boot-first player required");
                var anchors=FindObjectsByType<PrepolishWindowsPlayerSmoke>(FindObjectsInactive.Include).Where(x=>x.auditTypography!=null).ToArray();
                Need(anchors.Length==1&&!anchors[0].gameObject.activeInHierarchy,"Exactly one inactive guarded build-copy anchor required");anchors[0].auditTypography.Validate();
                Directory.CreateDirectory(destination);var go=new GameObject("Private opt-in Windows smoke");DontDestroyOnLoad(go);
                var driver=go.AddComponent<PrepolishWindowsPlayerSmoke>();driver.auditTypography=anchors[0].auditTypography;driver.folder=destination;
                driver.report=new Receipt{startedUtc=DateTime.UtcNow.ToString("o"),company=Application.companyName,product=Application.productName,unityVersion=Application.unityVersion,evidenceFolder=destination,persistentDataPath=Application.persistentDataPath,bootObserved=true};
                driver.nativeSlot=FlowSceneController.SavePath;driver.report.nativeSlotBefore=ExistingHash(driver.nativeSlot);driver.deadline=Time.realtimeSinceStartupAsDouble+180;driver.SetMode("title");
                Canvas.willRenderCanvases+=driver.Rendered;Application.logMessageReceived+=driver.Log;Application.runInBackground=true;Screen.SetResolution(1280,720,FullScreenMode.Windowed);driver.Write();
            }
            catch(Exception e){Debug.LogError("[Prepolish Windows smoke] OPT-IN REJECTED "+e);Application.Quit(1);}
        }
        void Rendered(){renderCount++;}
        void Log(string text,string stack,LogType type){if(report!=null&&!finishing&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))report.runtimeErrors.Add(text+"\n"+stack);}
        void OnDestroy(){Canvas.willRenderCanvases-=Rendered;Application.logMessageReceived-=Log;}
        bool ReadyFrames=>Time.frameCount>phaseFrame+3&&renderCount>=drawBase+2;
        void SetMode(string next){mode=next;phaseStarted=Time.realtimeSinceStartupAsDouble;phaseFrame=Time.frameCount;drawBase=renderCount;if(report!=null)Write();}
        void Update()
        {
            if(report==null||finishing)return;
            try
            {
                Check(Time.realtimeSinceStartupAsDouble<deadline,"Smoke timed out at "+mode);
                Check(report.runtimeErrors.Count==0,"Runtime Error/Exception: "+string.Join("\n",report.runtimeErrors));
                if(mode=="shot"){CompleteShot();return;}
                if(mode=="await_navigation"){ObserveNavigation();return;}
                if(mode=="title")
                {
                    title=FindAnyObjectByType<TitleScreenView>();var flow=FindAnyObjectByType<FlowSceneController>();
                    if(title==null||!NavigationReady(flow,GameFlowScreen.Title)||title.IsMenuTransitioning||!ReadyFrames)return;
                    Check(title.titlePanel.activeInHierarchy&&title.titlePanel.GetComponentsInChildren<Button>().Length>=5&&title.titlePanel.GetComponentsInChildren<Button>().Count(b=>b.IsInteractable())>=3,"Native Title menu buttons must be active");
                    Check(title.titlePanel.GetComponentInParent<Canvas>()!=null,"Title native Canvas missing");
                    Check(GameReleaseProfile.IsFullAlpha&&GameReleaseProfile.Id=="full-alpha-v1"&&GameReleaseProfile.SaveFileName=="full_alpha_slot0.json"&&!DemoExperiencePolicy.Enabled,"Compiled FullAlpha profile/slot policy required");
                    report.profile=GameReleaseProfile.Id;report.policyResource=GameReleaseProfile.PolicyResource;report.saveName=GameReleaseProfile.SaveFileName;report.profileFullAlpha=true;report.titleMenuRendered=true;
                    report.scenePaths=Enumerable.Range(0,SceneManager.sceneCountInBuildSettings).Select(SceneUtility.GetScenePathByBuildIndex).ToArray();Check(report.scenePaths.Length==14&&report.scenePaths[0]==FlowSceneController.ScenePath(GameFlowScreen.Boot),"Runtime original14 Boot-first scenes");
                    Shot("title","open_options");
                }
                else if(mode=="open_options")
                {
                    if(!NavigationReady(FindAnyObjectByType<FlowSceneController>(),GameFlowScreen.Title)||title.IsMenuTransitioning||!ReadyFrames)return;
                    report.optionsProof=new ExtraMenuProof{menu="OPTIONS",slotBefore=ExistingHash(nativeSlot),musicBefore=FlowSession.Get().masterVolume,effectsBefore=FlowSession.Get().effectsVolume};
                    var button=TitleButton("Options");Check(button.IsInteractable(),"Native Options button must be active in FullAlpha");button.onClick.Invoke();SetMode("options");
                }
                else if(mode=="options")
                {
                    var extra=ExtraMenu();if(extra==null||!ExtraValue<bool>(extra,"IsOpen")||ExtraValue<bool>(extra,"IsTransitioning")||!ReadyFrames)return;
                    Check(!ExtraValue<bool>(extra,"IsGallery")&&ExtraValue<bool>(title,"IsExtraMenuOpen")&&title.IsMenuTransitioning,"Actual Options modal must block title menu input");
                    var music=ExtraValue<Slider>(extra,"MusicSlider");var effects=ExtraValue<Slider>(extra,"EffectsSlider");
                    Check(music!=null&&effects!=null&&music.isActiveAndEnabled&&effects.isActiveAndEnabled,"Native Options sliders must be visible");
                    Check(music.value>=0&&music.value<=1&&effects.value>=0&&effects.value<=1,"Native Options slider values must be normalized");
                    Check(Mathf.Abs(music.value-report.optionsProof.musicBefore)<.001f&&Mathf.Abs(effects.value-report.optionsProof.effectsBefore)<.001f,"Options values must reflect the actual current audit session without edits");
                    report.optionsOpened=report.optionsProof.opened=true;report.optionsProof.modalBlocksTitle=true;Shot("options","close_options");
                }
                else if(mode=="close_options")
                {CloseExtraMenu("OPTIONS");SetMode("closed_options");}
                else if(mode=="closed_options")
                {
                    if(ExtraValue<bool>(title,"IsExtraMenuOpen")||title.IsMenuTransitioning||!NavigationReady(FindAnyObjectByType<FlowSceneController>(),GameFlowScreen.Title)||!ReadyFrames)return;
                    CompleteExtraProof(report.optionsProof);report.optionsClosed=true;SetMode("open_gallery");
                }
                else if(mode=="open_gallery")
                {
                    if(!NavigationReady(FindAnyObjectByType<FlowSceneController>(),GameFlowScreen.Title)||title.IsMenuTransitioning||!ReadyFrames)return;
                    report.galleryProof=new ExtraMenuProof{menu="GALLERY",slotBefore=ExistingHash(nativeSlot),musicBefore=FlowSession.Get().masterVolume,effectsBefore=FlowSession.Get().effectsVolume};
                    var button=TitleButton("Gallery");Check(button.IsInteractable(),"Native Gallery button must be active in FullAlpha");button.onClick.Invoke();SetMode("gallery");
                }
                else if(mode=="gallery")
                {
                    var extra=ExtraMenu();if(extra==null||!ExtraValue<bool>(extra,"IsOpen")||ExtraValue<bool>(extra,"IsTransitioning")||!ReadyFrames)return;
                    Check(ExtraValue<bool>(extra,"IsGallery")&&ExtraValue<bool>(title,"IsExtraMenuOpen")&&title.IsMenuTransitioning,"Actual Gallery modal must block title menu input");
                    var proof=report.galleryProof;proof.dataStatus=ExtraValue<string>(extra,"DataStatus");proof.ownedCount=ExtraValue<int>(extra,"OwnedCount");proof.totalCount=ExtraValue<int>(extra,"TotalCount");proof.lockedCount=ExtraValue<int>(extra,"LockedCount");
                    proof.ownedCardIds=ExtraValue<IEnumerable<string>>(extra,"OwnedCardIds").ToArray();proof.lockedCardIds=ExtraValue<IEnumerable<string>>(extra,"LockedCardIds").ToArray();
                    Check(proof.dataStatus=="EMPTY"||proof.dataStatus=="READY","Current audit profile Gallery snapshot was unreadable: "+proof.dataStatus);
                    Check(proof.totalCount>0&&proof.ownedCount>=0&&proof.lockedCount>=0&&proof.ownedCount+proof.lockedCount==proof.totalCount,"Gallery total/owned/locked counts disagree");
                    Check(proof.ownedCardIds.Length==proof.ownedCount&&proof.lockedCardIds.Length==proof.lockedCount&&proof.ownedCardIds.Concat(proof.lockedCardIds).Distinct(StringComparer.Ordinal).Count()==proof.totalCount,"Gallery public card IDs must uniquely match its counts");
                    var texts=extra.GetComponentsInChildren<Text>(true);Check(texts.Any(x=>x.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(x.text)),"Gallery contains no native text");
                    if(proof.ownedCount==0)
                    {
                        Check(proof.lockedCount==proof.totalCount&&string.IsNullOrEmpty(ExtraValue<string>(extra,"SelectedCardId")),"Empty audit Gallery must keep every card locked and no owned selection");
                        Check(texts.Any(x=>x.gameObject.activeInHierarchy&&x.gameObject.name=="선택한 기억 이름"&&x.text=="간직할 기억을 기다리고 있어요"),"Empty Gallery native detail placeholder missing");
                        Check(texts.Count(x=>x.gameObject.activeInHierarchy&&x.gameObject.name=="카드 이름"&&x.text=="잠긴 기억카드")==proof.lockedCount,"Empty Gallery must actually display each locked card row");
                        if(proof.dataStatus=="EMPTY")Check(texts.Any(x=>x.gameObject.activeInHierarchy&&x.gameObject.name=="저장 안내"&&x.text=="아직 저장된 여정이 없습니다. 게임에서 기억카드를 획득해 보세요."),"Missing current audit save must show its native empty notice");
                        proof.emptyStateVerified=true;
                    }
                    if(proof.dataStatus=="EMPTY")Check(proof.ownedCount==0,"Missing-save Gallery cannot invent owned cards");
                    report.galleryOpened=proof.opened=true;proof.modalBlocksTitle=true;Shot("gallery","close_gallery");
                }
                else if(mode=="close_gallery")
                {CloseExtraMenu("GALLERY");SetMode("closed_gallery");}
                else if(mode=="closed_gallery")
                {
                    if(ExtraValue<bool>(title,"IsExtraMenuOpen")||title.IsMenuTransitioning||!NavigationReady(FindAnyObjectByType<FlowSceneController>(),GameFlowScreen.Title)||!ReadyFrames)return;
                    CompleteExtraProof(report.galleryProof);report.galleryClosed=true;report.galleryReadOnly=report.galleryProof.readOnly;SetMode("open_music");
                }
                else if(mode=="open_music")
                {
                    if(!NavigationReady(FindAnyObjectByType<FlowSceneController>(),GameFlowScreen.Title)||title.IsMenuTransitioning)return;
                    var b=title.titlePanel.GetComponentsInChildren<Button>().Single(x=>x.name=="Music");Check(b.IsInteractable()&&b.GetComponentInChildren<Text>().text=="뮤직룸","Music room native menu label/button");b.onClick.Invoke();SetMode("music");
                }
                else if(mode=="music")
                {
                    if(!title.IsMusicRoomOpen||!ReadyFrames||Time.realtimeSinceStartupAsDouble-phaseStarted<1.4)return;
                    Check(title.MusicRoom.GetComponentsInChildren<Text>().Any(t=>t.text=="음악 목록"),"MusicRoom native library UI missing");Check(title.MusicRoom.Playback!=null,"MusicRoom player missing");report.musicOpened=true;Shot("music-room","close_music");
                }
                else if(mode=="close_music")
                {
                    var b=title.MusicRoom.GetComponentsInChildren<Button>().Single(x=>x.GetComponentInChildren<Text>()?.text=="뒤로가기");Check(b.IsInteractable(),"MusicRoom Back must be interactable");b.onClick.Invoke();SetMode("closed_music");
                }
                else if(mode=="closed_music")
                {
                    var flow=FindAnyObjectByType<FlowSceneController>();
                    if(title.IsMusicRoomOpen||title.IsMenuTransitioning||!NavigationReady(flow,GameFlowScreen.Title)||!ReadyFrames)return;report.musicClosed=true;
                    var b=title.titlePanel.GetComponentsInChildren<Button>().Single(x=>x.name=="New Game");Check(b.IsInteractable(),"NewGame native button");
                    BeginNavigation(flow,b,GameFlowScreen.CharacterCreation,"creation");
                }
                else if(mode=="creation")
                {
                    creation=FindAnyObjectByType<CharacterCreationView>();var flow=FindAnyObjectByType<FlowSceneController>();
                    if(creation==null||!NavigationReady(flow,GameFlowScreen.CharacterCreation)||!ReadyFrames)return;
                    calendar=flow.calendarDefinition.CreateCalendar();Check(creation.nameInput!=null&&creation.nameInput.isActiveAndEnabled,"Native name InputField missing");
                    creation.nameInput.ActivateInputField();creation.nameInput.text=KoreanName;creation.nameInput.onEndEdit.Invoke(KoreanName);
                    creation.monthData.value=4;creation.dayData.value=30;creation.month?.SetValue(5,false);creation.day?.SetValue(31,false);
                    Check(creation.nameInput.text==KoreanName&&creation.nameInput.textComponent.text==KoreanName,"Korean native InputField text was lost");
                    Font font=creation.nameInput.textComponent.font;Check(font!=null,"Name font missing");font.RequestCharactersInTexture(KoreanName,creation.nameInput.textComponent.fontSize);Check(KoreanName.All(c=>font.HasCharacter(c)),"Korean glyphs missing from actual input font");
                    report.koreanNamePreserved=true;Shot("korean-name","confirm");
                }
                else if(mode=="confirm")
                {
                    var flow=FindAnyObjectByType<FlowSceneController>();if(!NavigationReady(flow,GameFlowScreen.CharacterCreation)||!ReadyFrames)return;
                    var b=FindObjectsByType<Button>().Single(x=>x.name=="Confirm"&&x.gameObject.scene==SceneManager.GetActiveScene());Check(b.IsInteractable(),"Character confirmation native button");
                    BeginNavigation(flow,b,GameFlowScreen.Prologue,"prologue");
                }
                else if(mode=="prologue")
                {
                    var flow=FindAnyObjectByType<FlowSceneController>();var p=FindAnyObjectByType<PrologueScreenView>();
                    // Hidden audit windows legitimately have no OS focus. Production stops automatic typing
                    // when unfocused; use the same public one-click reveal action instead of changing that policy.
                    if(p==null||!NavigationReady(flow,GameFlowScreen.Prologue)||p.IsPageTransitioning||p.PageCount==0||Time.frameCount<=phaseFrame+3||string.IsNullOrEmpty(p.PresentedText))return;
                    Check(FlowSession.Get().profileConfirmed&&FlowSession.Get().playerName==KoreanName&&FlowSession.Get().month==5&&FlowSession.Get().day==31,"Profile confirmation lost Korean name/birthday");
                    Check(p.PageIndex==0&&p.ReadingIndex==0,"Smoke should enter the original first Prologue reading");
                    report.prologueReadiness=new PrologueReadiness{scenePath=SceneManager.GetActiveScene().path,text=p.PresentedText,pageIndex=p.PageIndex,pageCount=p.PageCount,actualScene=true,entranceFinished=true,applicationFocusedAtReveal=Application.isFocused,revealIssuedFrame=Time.frameCount};
                    p.RevealNow();report.prologueReadiness.revealApiInvoked=true;SetMode("prologue_reveal");
                }
                else if(mode=="prologue_reveal")
                {
                    var flow=FindAnyObjectByType<FlowSceneController>();var p=FindAnyObjectByType<PrologueScreenView>();
                    if(p==null||!NavigationReady(flow,GameFlowScreen.Prologue)||p.IsPageTransitioning||Time.frameCount<=report.prologueReadiness.revealIssuedFrame)return;
                    Check(p.PageIndex==0&&p.ReadingIndex==0,"Public reveal must not advance the actual Prologue cursor");
                    Check(p.TextComplete&&!string.IsNullOrEmpty(p.RevealedText)&&p.RevealedText==p.PresentedText,"Public native reveal did not complete the presented Prologue reading");
                    report.prologueReadiness.revealObservedFrame=Time.frameCount;report.prologueReadiness.textComplete=p.TextComplete;report.prologueReadiness.textMatchesPresented=p.RevealedText==p.PresentedText;report.prologueReadiness.readerReady=true;report.prologueReadiness.text=p.RevealedText;
                    report.prologueReaderReady=true;report.prologueRendered=false;SetMode("save_load");
                }
                else if(mode=="save_load"){CheckIsolatedStorage();Finish(true,null);}
            }
            catch(Exception e){Finish(false,e);}
        }
        Button TitleButton(string name)=>title.titlePanel.GetComponentsInChildren<Button>().Single(x=>x.name==name);
        // Read only the explicit public API supplied by the new menu's owning implementation.
        // Reflection keeps this independent tool compilable against the older audit DLL during integration;
        // actual runtime member identity/type and native Button.onClick execution remain mandatory.
        T ExtraValue<T>(Component component,string name)
        {
            Check(component!=null,"Missing public native menu owner for "+name);const BindingFlags flags=BindingFlags.Public|BindingFlags.Instance;
            var property=component.GetType().GetProperty(name,flags);var field=component.GetType().GetField(name,flags);
            Check((property!=null)^(field!=null),"One exact public menu API member is required: "+component.GetType().Name+"."+name);
            object value=property!=null?property.GetValue(component):field.GetValue(component);Check(value is T,"Public menu API type mismatch: "+name+" expected "+typeof(T).FullName);return (T)value;
        }
        Component ExtraMenu()
        {
            var extra=ExtraValue<Component>(title,"ExtraMenu");Check(extra.GetType().Name=="TitleExtrasView","Actual TitleExtrasView component is required");return extra;
        }
        void CloseExtraMenu(string expected)
        {
            var extra=ExtraMenu();Check(ExtraValue<bool>(extra,"IsOpen")&&!ExtraValue<bool>(extra,"IsTransitioning"),"Native "+expected+" must settle before close");
            var button=extra.GetComponentsInChildren<Button>().Single(x=>x.name=="닫기");Check(button.IsInteractable(),"Native "+expected+" Close button must be interactable");button.onClick.Invoke();
        }
        void CompleteExtraProof(ExtraMenuProof proof)
        {
            proof.slotAfter=ExistingHash(nativeSlot);proof.musicAfter=FlowSession.Get().masterVolume;proof.effectsAfter=FlowSession.Get().effectsVolume;
            proof.readOnly=proof.slotBefore==proof.slotAfter&&Mathf.Abs(proof.musicBefore-proof.musicAfter)<.001f&&Mathf.Abs(proof.effectsBefore-proof.effectsAfter)<.001f;
            Check(proof.readOnly,proof.menu+" open/close must not alter the audit save file or audio settings");proof.closed=true;
        }
        bool NavigationReady(FlowSceneController flow,GameFlowScreen expected)
        {
            return flow!=null&&flow.IsReady&&flow.screen==expected&&SceneManager.GetActiveScene().path==FlowSceneController.ScenePath(expected)&&
                !flow.IsUiTransitioning&&(flow.TransitionPlan==null||flow.TransitionPlan.EntranceFinished)&&
                !SceneFlowCurtain.Get().IsAnimating&&SceneFlowCurtain.Get().Alpha<=.005f;
        }
        void BeginNavigation(FlowSceneController flow,Button button,GameFlowScreen target,string next)
        {
            Check(NavigationReady(flow,flow.screen),"Source scene transition/entrance must finish before "+button.name);
            pendingNavigation=new NavigationProof{button=button.name,sourceScene=SceneManager.GetActiveScene().path,targetScene=FlowSceneController.ScenePath(target),
                issuedFrame=Time.frameCount,sourceReady=!flow.IsUiTransitioning,sourceEntranceFinished=flow.TransitionPlan==null||flow.TransitionPlan.EntranceFinished};
            report.navigation.Add(pendingNavigation);navigationTarget=target;navigationNext=next;navigationStarted=Time.realtimeSinceStartupAsDouble;
            SetMode("await_navigation");button.onClick.Invoke();
        }
        void ObserveNavigation()
        {
            Check(pendingNavigation!=null,"Navigation command evidence missing");
            Check(Time.realtimeSinceStartupAsDouble-navigationStarted<45,"Native "+pendingNavigation.button+" did not reach "+pendingNavigation.targetScene+" from "+pendingNavigation.sourceScene);
            var flow=FindAnyObjectByType<FlowSceneController>();if(!NavigationReady(flow,navigationTarget)||!ReadyFrames)return;
            string arrived=SceneManager.GetActiveScene().path;
            Check(arrived==pendingNavigation.targetScene&&arrived!=pendingNavigation.sourceScene,"Actual target scene change must be observed");
            pendingNavigation.arrivedScene=arrived;pendingNavigation.arrivedFrame=Time.frameCount;pendingNavigation.elapsedSeconds=Time.realtimeSinceStartupAsDouble-navigationStarted;
            pendingNavigation.observedSceneChange=true;pendingNavigation.targetReady=!flow.IsUiTransitioning;pendingNavigation.targetEntranceFinished=flow.TransitionPlan==null||flow.TransitionPlan.EntranceFinished;
            pendingNavigation=null;SetMode(navigationNext);
        }
        void Shot(string label,string next)
        {
            pendingShot=Path.Combine(folder,label+"-hidden-backbuffer.png");pendingLabel=label;nextMode=next;shotFrame=Time.frameCount;
            Check(!File.Exists(pendingShot),"Preserve previous screenshot");ScreenCapture.CaptureScreenshot(pendingShot);SetMode("shot");
        }
        void CompleteShot()
        {
            if(Time.frameCount<=shotFrame+2||!File.Exists(pendingShot))return;
            byte[] png;try{png=File.ReadAllBytes(pendingShot);}catch(IOException){return;}
            // CaptureScreenshot writes asynchronously and can briefly hold an exclusive file handle.
            // Do not hash a partial PNG or classify that expected writer lock as a product failure.
            if(png.Length<=1024)return;
            int end=png.Length-8;if(png[end]!=73||png[end+1]!=69||png[end+2]!=78||png[end+3]!=68)return;
            Check(png[0]==137&&png[1]==80&&png[2]==78&&png[3]==71&&png[4]==13&&png[5]==10&&png[6]==26&&png[7]==10,"Complete screenshot PNG signature invalid");
            int w=BigEndian(png,16),h=BigEndian(png,20);Check(w>=640&&h>=360,"Rendered player resolution too small");
            var backbuffer=PixelProof(pendingLabel,pendingShot,png,"HIDDEN_WINDOW_BACKBUFFER_DIAGNOSTIC");report.backbufferScreenshots.Add(backbuffer);
            CaptureNativeCanvas(pendingLabel);SetMode(nextMode);
        }
        ScreenshotProof PixelProof(string label,string path,byte[] png,string source)
        {
            var image=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                Check(ImageConversion.LoadImage(image,png,false),"PNG decoding failed: "+label);Color32[] pixels=image.GetPixels32();
                int minimum=255,maximum=0;long bright=0;
                foreach(var c in pixels){int high=Math.Max(c.r,Math.Max(c.g,c.b));int low=Math.Min(c.r,Math.Min(c.g,c.b));minimum=Math.Min(minimum,low);maximum=Math.Max(maximum,high);if(high>24)bright++;}
                return new ScreenshotProof{label=label,path=path,source=source,bytes=png.Length,width=image.width,height=image.height,sha256=Hash(png),minimumChannel=minimum,maximumChannel=maximum,nonblackPixels=bright,
                    nonblackPass=image.width>=640&&image.height>=360&&bright>=pixels.LongLength/100&&maximum-minimum>=16};
            }
            finally{Destroy(image);}
        }
        Graphic[] NativeControlGraphics(string label)
        {
            if(label=="title")return title.titlePanel.GetComponentsInChildren<Button>().Where(x=>x.IsActive()).SelectMany(x=>x.GetComponentsInChildren<Graphic>()).Where(x=>x.isActiveAndEnabled&&x.color.a>.01f).Distinct().ToArray();
            if(label=="music-room")return title.MusicRoom.GetComponentsInChildren<Button>().Where(x=>x.IsActive()).SelectMany(x=>x.GetComponentsInChildren<Graphic>()).Where(x=>x.isActiveAndEnabled&&x.color.a>.01f).Distinct().ToArray();
            if(label=="options"||label=="gallery")return ExtraMenu().GetComponentsInChildren<Button>().Where(x=>x.IsActive()).SelectMany(x=>x.GetComponentsInChildren<Graphic>()).Where(x=>x.isActiveAndEnabled&&x.color.a>.01f).Distinct().ToArray();
            if(label=="korean-name")return creation.nameInput.GetComponentsInChildren<Graphic>().Where(x=>x.isActiveAndEnabled&&x.color.a>.01f).Distinct().ToArray();
            throw new InvalidOperationException("Unsupported native Canvas visual scope: "+label);
        }
        Color32[] ReadOffscreen(Camera camera,RenderTexture target,Texture2D readback)
        {
            Canvas.ForceUpdateCanvases();var request=new UniversalRenderPipeline.SingleCameraRequest{destination=target};
            Check(RenderPipeline.SupportsRenderRequest(camera,request),"Current URP does not support SingleCameraRequest");
            RenderPipeline.SubmitRenderRequest(camera,request);RenderTexture.active=target;readback.ReadPixels(new Rect(0,0,target.width,target.height),0,0,false);readback.Apply(false,false);return readback.GetPixels32();
        }
        void CaptureNativeCanvas(string label)
        {
            const int width=1280,height=720;string path=Path.Combine(folder,label+"-native-offscreen.png"),controlPath=Path.Combine(folder,label+"-controls-hidden-offscreen.png");
            Check(!File.Exists(path)&&!File.Exists(controlPath),"Offscreen evidence must be new");
            var controls=NativeControlGraphics(label);Check(controls.Length>0,"No actual native control graphics found: "+label);
            var roots=FindObjectsByType<Canvas>().Where(x=>x.isActiveAndEnabled&&x.isRootCanvas&&x.renderMode!=RenderMode.WorldSpace&&x.targetDisplay==0).Select(x=>new CanvasCaptureState(x)).ToArray();
            Check(roots.Length>0,"No active native root Canvas: "+label);
            Color[] colors=controls.Select(x=>x.color).ToArray();var previousActive=RenderTexture.active;GameObject cameraObject=null;RenderTexture target=null;Texture2D readback=null;ScreenshotProof proof=null;bool restored=false;
            try
            {
                Check(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset,"This offscreen capture requires the actual current URP asset");
                cameraObject=new GameObject("Private smoke offscreen native Canvas camera"){hideFlags=HideFlags.HideAndDontSave};var camera=cameraObject.AddComponent<Camera>();
                camera.enabled=false;camera.transform.position=new Vector3(0,0,-1000);camera.transform.rotation=Quaternion.identity;camera.orthographic=true;camera.orthographicSize=5;camera.nearClipPlane=.01f;camera.farClipPlane=100;
                camera.aspect=(float)width/height;camera.rect=new Rect(0,0,1,1);camera.cullingMask=~0;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.allowHDR=false;camera.allowMSAA=false;camera.useOcclusionCulling=false;
                var data=cameraObject.AddComponent<UniversalAdditionalCameraData>();data.renderType=CameraRenderType.Base;data.renderPostProcessing=false;data.renderShadows=false;data.allowXRRendering=false;
                target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){name="Private smoke native Canvas target",antiAliasing=1};Check(target.Create(),"Offscreen target creation failed");camera.targetTexture=target;
                readback=new Texture2D(width,height,TextureFormat.RGBA32,false,false);
                foreach(var state in roots){state.canvas.renderMode=RenderMode.ScreenSpaceCamera;state.canvas.worldCamera=camera;state.canvas.planeDistance=1;}
                var visible=ReadOffscreen(camera,target,readback);byte[] png=ImageConversion.EncodeToPNG(readback);File.WriteAllBytes(path,png);proof=PixelProof(label,path,png,"NATIVE_UGUI_URP_SINGLE_CAMERA_REQUEST");
                // A nonblack background alone is insufficient: the actual control graphics must contribute pixels.
                for(int i=0;i<controls.Length;i++){Color color=colors[i];color.a=0;controls[i].color=color;}
                var hidden=ReadOffscreen(camera,target,readback);File.WriteAllBytes(controlPath,ImageConversion.EncodeToPNG(readback));long different=0;
                for(int i=0;i<visible.Length;i++)if(Math.Abs(visible[i].r-hidden[i].r)>8||Math.Abs(visible[i].g-hidden[i].g)>8||Math.Abs(visible[i].b-hidden[i].b)>8)different++;
                proof.controlDifferencePixels=different;proof.nativeControlGraphics=controls.Length;proof.rootCanvases=roots.Length;proof.nativeControlsVisible=different>=128;
            }
            finally
            {
                for(int i=0;i<controls.Length;i++)if(controls[i]!=null)controls[i].color=colors[i];
                foreach(var state in roots)if(state.canvas!=null)state.Restore();Canvas.ForceUpdateCanvases();
                restored=roots.All(x=>x.Restored())&&controls.Select((graphic,i)=>graphic!=null&&graphic.color==colors[i]).All(x=>x);
                report.offscreenPropertiesRestored&=restored;RenderTexture.active=previousActive;
                if(cameraObject!=null){var camera=cameraObject.GetComponent<Camera>();if(camera!=null)camera.targetTexture=null;Destroy(cameraObject);}if(target!=null){target.Release();Destroy(target);}if(readback!=null)Destroy(readback);
                if(proof!=null){proof.propertiesRestored=restored;report.screenshots.Add(proof);}
            }
            Check(restored,"Temporary native canvas/control properties were not restored exactly");Check(proof!=null&&proof.nonblackPass,"Offscreen native UI capture is black/flat: "+label);
            Check(proof.nativeControlsVisible,"Offscreen contains background but actual native control graphics are missing: "+label);
        }
        void CheckIsolatedStorage()
        {
            string directory=Path.Combine(folder,"isolated-save");Directory.CreateDirectory(directory);string path=Path.Combine(directory,"smoke-slot.json");Check(!File.Exists(path),"Isolated save must be new");
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));Check(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh current profile fixture");
            Check(run.PlayerState.SetPlayerName(KoreanName)&&run.PlayerState.TrySetBirthday(calendar,5,31),"Actual profile values on isolated save fixture");
            Check(CoreXpRewardService.TryEnableOwnedFullAlpha(run,out var reason),"FullAlpha fixture policy: "+reason);
            string before=JsonUtility.ToJson(run.PlayerState);Check(RunStateFileStore.TrySave(run,path,out var written)&&written>0,"Actual isolated disk save failed");
            Check(RunStateFileStore.TryLoad(path,out var loaded,out var read)&&read>0&&loaded.TryUpgradeLegacyVersion(),"Actual isolated disk load failed");
            Check(JsonUtility.ToJson(loaded.PlayerState)==before&&loaded.ProgressionProfileId==ProgressionProfiles.Current.Id&&loaded.PlayerState.PlayerName==KoreanName&&loaded.PlayerState.Birthday=="05-31","Disk restart changed name/birthday/growth");
            report.isolatedSavePath=path;report.isolatedRunId=loaded.RunId;report.isolatedSaveSha256=ExistingHash(path);report.isolatedSaveLoaded=true;
        }
        void Finish(bool pass,Exception error)
        {
            if(finishing)return;finishing=true;
            report.nativeSlotAfter=ExistingHash(nativeSlot);report.nativeSlotUnchanged=report.nativeSlotBefore==report.nativeSlotAfter;
            report.errors=report.runtimeErrors.Count;report.renderCallbacks=renderCount;report.finishedUtc=DateTime.UtcNow.ToString("o");
            bool navigationPass=report.navigation.Count==2&&report.navigation.All(x=>x.sourceReady&&x.sourceEntranceFinished&&x.observedSceneChange&&x.targetReady&&x.targetEntranceFinished&&x.arrivedFrame>x.issuedFrame);
            report.apiPass=pass&&navigationPass&&report.nativeSlotUnchanged&&report.errors==0&&report.prologueReaderReady&&report.isolatedSaveLoaded&&report.optionsOpened&&report.optionsClosed&&report.galleryOpened&&report.galleryClosed&&report.galleryReadOnly;
            string[] expectedScreens={"title","options","gallery","music-room","korean-name"};
            report.visualPass=report.screenshots.Count==5&&report.screenshots.Select(x=>x.label).OrderBy(x=>x,StringComparer.Ordinal).SequenceEqual(expectedScreens.OrderBy(x=>x,StringComparer.Ordinal))&&report.screenshots.All(x=>x.nonblackPass&&x.nativeControlsVisible&&x.propertiesRestored)&&report.offscreenPropertiesRestored;
            report.status=report.apiPass&&report.visualPass?"PASS":"FAIL";report.failure=error?.ToString()??(report.nativeSlotUnchanged?"":"Ordinary audit slot changed");Write();Application.Quit(report.status=="PASS"?0:1);
        }
        void Write(){report.currentMode=mode;report.applicationFocused=Application.isFocused;File.WriteAllText(Path.Combine(folder,"prepolish-windows-player-smoke.json"),JsonUtility.ToJson(report,true));}
        static int BigEndian(byte[] b,int i)=>(b[i]<<24)|(b[i+1]<<16)|(b[i+2]<<8)|b[i+3];
        static string ExistingHash(string p)=>File.Exists(p)?Hash(File.ReadAllBytes(p)):"ABSENT";
        static string Hash(byte[] bytes){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
        static string ValidateFolder(string value)
        {
            Need(value.Replace('\\','/').StartsWith(FolderPrefix,StringComparison.Ordinal)&&!value.Contains("..")&&value.IndexOfAny(new[]{'\r','\n','\0'})<0,"Fresh private smoke evidence folder required");
            string p=Path.GetFullPath(value);for(var d=new DirectoryInfo(p);d!=null;d=d.Parent)if(d.Exists)Need((d.Attributes&FileAttributes.ReparsePoint)==0,"No reparse point evidence path");
            Need(!File.Exists(p)&&(!Directory.Exists(p)||Directory.GetFileSystemEntries(p).Length==0),"Fresh empty smoke folder required");return p;
        }
    }
}
