using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
namespace UDT3.UI
{
    public sealed class FlowSceneController : MonoBehaviour
    {
        public const string Folder="Assets/_UDT3/Scenes/GameFlow/";
        public const string SaveFile="game_flow_prototype_slot0.json";
        public static string ScenePath(GameFlowScreen screen) => Folder + new[]{"00_Boot","01_Title","02_CharacterCreation","03_Prologue","04_InGame"}[(int)screen]+".unity";
        public static string SavePath => Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName,SaveFile);
        [HideInInspector] public GameFlowScreen screen;
        [Header("이 씬의 배경과 음악")]
        [HideInInspector] public Texture2D background;
        [HideInInspector] public FlowMusicPalette musicPalette;
        [Tooltip("비워 두면 공통 BGM 설정을 사용합니다.")]
        [HideInInspector] public AudioClip bgm;
        [Range(0,1)] [HideInInspector] public float bgmVolume=.6f;
        [Min(0)] [HideInInspector] public float logoSeconds=2;
        [HideInInspector] public NpcMediaCatalog npcMedia;
        [Tooltip("비우면 실제 방문/사건에 맞춰 전환. NPC ID를 넣으면 해당 NPC 배경/BGM을 미리 듣습니다.")]
        [HideInInspector] public string previewNpcId="";
        [HideInInspector] public RawImage backgroundView;
        [Header("해당 화면의 UI 참조")]
        [HideInInspector] public InputField nameInput;
        [HideInInspector] public Dropdown monthInput,dayInput;
        [HideInInspector] public FlowBirthdayWheel monthWheel,dayWheel;
        [HideInInspector] public Text feedback,prologueSummary;
        [HideInInspector] public Button continueButton;
        [Header("타이틀 / 이어하기 확인 화면")]
        [HideInInspector] public GameObject titlePanel, continuePanel;
        [HideInInspector] public Text continueSummary;
        [HideInInspector] public Button resumeButton;
        [HideInInspector] public CanvasGroup bootLogo;
        [Header("Boot 로고 크기 · Inspector에서 즉시 미리보기")]
        [HideInInspector] public Sprite bootLogoSprite;
        [HideInInspector] public Image bootLogoImage;
        [HideInInspector] public Vector2 bootLogoSize=new Vector2(1350,225);
        [Range(.1f,4)] [HideInInspector] public float bootLogoScale=1;
        [Range(1,250)] [HideInInspector] public int bootLogoFontSize=14;
        public void ApplyBootLogoSize()
        {
            var settings=GetComponentInChildren<BootLogoView>(true); if(settings!=null) { settings.Apply(); return; }
            if(screen!=GameFlowScreen.Boot||bootLogo==null) return;
            var rect=bootLogo.GetComponent<RectTransform>();
            if(rect!=null) { rect.sizeDelta=new Vector2(Mathf.Max(1,bootLogoSize.x),Mathf.Max(1,bootLogoSize.y)); rect.localScale=Vector3.one*Mathf.Max(.1f,bootLogoScale); }
            var text=bootLogo.GetComponent<Text>(); if(text!=null) text.fontSize=Mathf.Clamp(bootLogoFontSize,1,250);
            if(bootLogoImage!=null)
            {
                bootLogoImage.sprite=bootLogoSprite; bootLogoImage.color=Color.white;
                bootLogoImage.preserveAspect=true; bootLogoImage.raycastTarget=false;
                bootLogoImage.enabled=bootLogoSprite!=null;
                if(text!=null) text.enabled=bootLogoSprite==null;
            }
        }
        private void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall+=()=> { if(this!=null && gameObject.scene.IsValid() && gameObject.scene.isLoaded)ApplyBootLogoSize(); };
#endif
        }
        public void ApplySceneTextSize()
        {
            if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return;
            if (screen == GameFlowScreen.Title)
            {
                if (continuePanel != null)
                    foreach (var text in continuePanel.GetComponentsInChildren<Text>(true))
                    { ApplyTextRole(text); }
                return;
            }
            foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var text in root.GetComponentsInChildren<Text>(true))
                { ApplyTextRole(text); }
        }
        private void ApplyTextRole(Text text)
        {
            // Sprite logos and the title panel have independent presentation settings.
            if (screen == GameFlowScreen.Boot) return;
            string label = text.gameObject.name.ToLowerInvariant();
            text.fontSize = label.Contains("heading") || label == "title" ? 36 :
                label.Contains("prologue content") || label.Contains("question") ? 28 : label.Contains("validation") || text == feedback ? 24 : 28;
            text.resizeTextForBestFit = false;
        }
        [Header("검은 화면 전환")]
        [Tooltip("씬 이동 시 화면이 사라지는 시간. 기본 2초입니다.")]
        [Min(0)] [HideInInspector] public float screenFadeOut=0, screenFadeIn=0;
        [Header("다음 씬 음악 · 1초 대기 후 페이드 인")]
        [Min(0)] [HideInInspector] public float bgmStartDelay=1, bgmFadeIn=1;
        [HideInInspector] public LifeCalendarDefinition calendarDefinition;
        [HideInInspector] public HalfMonthPlanPlayTest lifeTemplate;
        [SerializeField,HideInInspector] private HalfMonthPlanPlayTest activeLife;
        public HalfMonthPlanPlayTest ActiveLife => activeLife;
        [SerializeField,HideInInspector] private float bootStarted;
        [SerializeField,HideInInspector] private bool started;
        private bool changing;
        public bool SeamlessEntry { get; private set; }
        public SceneFlowDirector TransitionPlan => GetComponentInChildren<SceneFlowDirector>(true);
        public bool IsUiTransitioning => changing || (TransitionPlan?.IsBusy ?? false);
        private FlowSession session;
        public bool IsReady => started&&session!=null;
        private void SyncSceneComponents()
        {
            if(TransitionPlan!=null){bgmStartDelay=TransitionPlan.musicDelay;bgmFadeIn=TransitionPlan.musicFadeIn;}
            GetComponentInChildren<FlowScenePresentation>(true)?.Apply(this);
            GetComponentInChildren<LifeNpcPresentation>(true)?.Apply(this);
            GetComponentInChildren<TitleScreenView>(true)?.Bind(this);
            GetComponentInChildren<CharacterCreationView>(true)?.Bind(this);
            GetComponentInChildren<PrologueScreenView>(true)?.Bind(this);
            GetComponentInChildren<LifeSceneView>(true)?.Bind(this);
        }
        private void Awake()
        {
            if(TransitionPlan!=null){TransitionPlan.Prepare();return;}
            if(screen==GameFlowScreen.Boot) { FlowScreenFade.Get().HoldBlack();if(bootLogo!=null)bootLogo.alpha=0; }
        }
        private System.Collections.IEnumerator Start()
        {
            // The Web clone hydrates its next presentation before any view consumes media.
            yield return WebProgressiveMedia.PrepareScreen(screen);
            SyncSceneComponents();
            if (screen == GameFlowScreen.Life)
            {
                var view = ScreenView<LifeSceneView>();
                if (view.sceneHost != null)
                {
                    yield return view.sceneHost.Prepare(view);
                    if (!view.sceneHost.IsReady)
                    {
                        Debug.LogError("[UDT3] 인게임 화면을 준비하지 못했습니다: " + view.sceneHost.Failure, this);
                        yield break;
                    }
                }
            }
            session=FlowSession.Get(); SeamlessEntry=session.seamlessSceneEntryPending;session.seamlessSceneEntryPending=false; bootStarted=screen==GameFlowScreen.Boot ? -1 : Time.unscaledTime;
            if(!SeamlessEntry)session.PrepareSceneMusic(TransitionPlan!=null ? bgmStartDelay : screen==GameFlowScreen.Title ? 0 : bgmStartDelay, TransitionPlan!=null ? bgmFadeIn : screen==GameFlowScreen.Title ? screenFadeIn : bgmFadeIn);
            ApplyBootLogoSize();
            if(screen==GameFlowScreen.Title) ScreenView<TitleScreenView>().Initialize(this);
            if(screen==GameFlowScreen.CharacterCreation) ScreenView<CharacterCreationView>().Initialize(this);
            if(screen==GameFlowScreen.Prologue) ScreenView<PrologueScreenView>().Initialize(this);
            if(screen==GameFlowScreen.Life) { var view=ScreenView<LifeSceneView>(); view.Initialize(this); activeLife=view.ActiveLife; }
            ApplyPresentation();
            var fade=FlowScreenFade.Get(); fade.fadeOutSeconds=screenFadeOut; fade.fadeInSeconds=screenFadeIn;
            if(screen==GameFlowScreen.Boot && TransitionPlan==null) { var logoView=GetComponentInChildren<BootLogoView>(true); if(logoView!=null)logoView.Begin(this); else if(bootLogo!=null) bootLogo.alpha=0; }
            if(TransitionPlan!=null)TransitionPlan.Begin(this);
            else if(!SeamlessEntry)fade.Reveal();
            else {var ui=GetComponentInChildren<FlowUiTransition>(true);if(ui!=null)StartCoroutine(ui.FadeTo(1));}
            started=true;
        }
        private void Update()
        {
            if(changing||session==null) return;
            if(screen==GameFlowScreen.Boot && TransitionPlan==null && GetComponentInChildren<BootLogoView>(true)==null)
            {
                if(FlowScreenFade.Get().IsBusy)return;
                if(bootStarted<0)bootStarted=Time.unscaledTime;
                float elapsed=Time.unscaledTime-bootStarted;
                float appear=Mathf.Max(.01f,screenFadeIn);
                if(bootLogo!=null)bootLogo.alpha=Mathf.Clamp01(elapsed/appear);
                if(elapsed>=appear+logoSeconds)ShowTitle();
            }
            ApplyPresentation();
        }
        private T ScreenView<T>() where T:Component
        {
            var view=GetComponentInChildren<T>(true); if(view!=null)return view;
            view=gameObject.AddComponent<T>();
            if(view is CharacterCreationView c) { c.nameInput=nameInput;c.month=monthWheel;c.day=dayWheel;c.feedback=feedback;c.monthData=monthInput;c.dayData=dayInput; }
            if(view is TitleScreenView t) { t.titlePanel=titlePanel;t.continuePanel=continuePanel;t.continueButton=continueButton;t.resumeButton=resumeButton;t.feedback=feedback;t.continueSummary=continueSummary; }
            if(view is PrologueScreenView p) { p.profile=prologueSummary; }
            if(view is LifeSceneView l) { l.stateTemplate=lifeTemplate; }
            return view;
        }
        public void RefreshDays() => ScreenView<CharacterCreationView>().RefreshDays();
        public void ShowTitle() => Navigate(GameFlowScreen.Title);
        public void NewGame() => ScreenView<TitleScreenView>().NewGame();
        public void ConfirmCharacter() => ScreenView<CharacterCreationView>().ConfirmCharacter();
        public void BackToCharacter() => Navigate(GameFlowScreen.CharacterCreation);
        public void BeginLife() => ScreenView<PrologueScreenView>().BeginLife();
        public void ContinueLife() => ScreenView<TitleScreenView>().ContinueLife();
        public void ShowContinueScreen() => ScreenView<TitleScreenView>().ShowContinueScreen();
        public void BackFromContinue() => ScreenView<TitleScreenView>().BackFromContinue();
        public void ReturnToTitle() => ScreenView<LifeSceneView>().ReturnToTitle();
        public void Navigate(GameFlowScreen next)
        {
            if(changing||FlowScreenFade.Get().IsBusy || IsUiTransitioning) return;
            changing=true;
            if(TransitionPlan!=null) {
                bool accepted=TransitionPlan.TryExit(next,keep=>{
                    if(keep)CaptureEntrancePresentation();
                    LoadFlowScene(next);
                });
                if(!accepted)changing=false;
                return;
            }
            if((screen==GameFlowScreen.Title && next==GameFlowScreen.CharacterCreation) || (screen==GameFlowScreen.CharacterCreation && next==GameFlowScreen.Title))
            {
                StartCoroutine(ChangeEntranceUi(next));return;
            }
            session.BeginSceneTransition(1);
            FlowScreenFade.Get().Transition(()=>LoadFlowScene(next));
        }
        private System.Collections.IEnumerator ChangeEntranceUi(GameFlowScreen next)
        {
            CaptureEntrancePresentation();
            var ui=GetComponentInChildren<FlowUiTransition>(true);
            if(ui!=null)yield return ui.FadeTo(0);
            LoadFlowScene(next);
        }
        private void CaptureEntrancePresentation()
        {
            var presentation=GetComponentInChildren<FlowScenePresentation>(true);
            session.entranceBackground=presentation!=null && presentation.backgroundImage!=null ? presentation.backgroundImage.sprite : presentation?.background;
            session.entranceMusic=session.CurrentClip;session.entranceMusicVolume=session.CurrentMusicVolume;
            Image shade=null;foreach(var candidate in GetComponentsInChildren<Image>(true))if(candidate.name.Contains("Readability")){shade=candidate;break;}
            session.entranceShade=shade!=null ? shade.color : new Color(.025f,.035f,.06f,.72f);
            session.seamlessSceneEntryPending=true;
        }
        private static void LoadFlowScene(GameFlowScreen next)
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(ScenePath(next),new LoadSceneParameters(LoadSceneMode.Single));
#else
            string path=ScenePath(next);
            int index=SceneUtility.GetBuildIndexByScenePath(path);
            if(index<0)throw new InvalidOperationException("빌드에 포함된 화면을 찾을 수 없습니다: "+path);
            SceneManager.LoadScene(index,LoadSceneMode.Single);
#endif
        }
        public void ApplyPresentation()
        {
            if(session==null)return;
            ScreenView<FlowScenePresentation>().Present(this,session);
        }
    }
}

