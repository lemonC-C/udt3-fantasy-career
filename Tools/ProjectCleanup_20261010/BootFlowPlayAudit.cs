#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class BootFlowPlayAudit
    {
        const string Key = "UDT3.CleanupBootFlow";
        static int phase;
        static double started;
        static double lifeEntered;
        static bool sawBoot, sawPartialTitle;
        static Sprite titleBackground;
        static AudioClip titleMusic;
        static Color titleDim;
        static bool failed;
        static BootFlowPlayAudit() { if (SessionState.GetBool(Key, false)) Attach(); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            EditorSettings.enterPlayModeOptionsEnabled = false;
            EditorSceneManager.playModeStartScene = null;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot));
            typeof(SceneUiSceneBuilder).GetMethod("FixedGameView", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            SessionState.SetBool(Key, true);
            Attach();
            EditorApplication.EnterPlaymode();
        }
        static void Attach() { EditorApplication.update += Tick; Application.logMessageReceived += Log; }
        static void Log(string message, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error) failed = true;
        }
        static void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static void Click(Button button)
        {
            Check(button != null && button.IsInteractable(), "Button unavailable");
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            Check(Mathf.Abs(button.transform.localScale.x - .965f) < .001f, "Press feedback lost");
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerUpHandler);
            button.onClick.Invoke();
        }
        static void Tick()
        {
            if (!SessionState.GetBool(Key, false)) return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if (phase == 99 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    SessionState.SetBool(Key, false);
                    Check(!failed, "Unity runtime error during Boot flow");
                    Debug.Log("[UDT3] CLEANUP BOOT FLOW PASS | BootLogo | TypedTitle | NoBlackFadeCanvas | ContinueBack | CreationSharedBackgroundDimMusic | PlaceholderFocus | BirthdayAndName | PrologueStart | LifeHome | PressFeedback | NoRuntimeErrors");
                    EditorApplication.Exit(0); return;
                }
                if (!EditorApplication.isPlaying) return;
                if (started == 0) started = EditorApplication.timeSinceStartup;
                Check(EditorApplication.timeSinceStartup - started < 80, "Boot flow timeout");
                var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if (flow == null || !flow.IsReady) return;
                Check(!UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include).Any(x => x.name.Contains("Black Fade") || x.name.Contains("BlackFade")), "Retired black fade canvas recreated");
                if (phase == 0)
                {
                    if (flow.screen == GameFlowScreen.Boot)
                    {
                        var boot = flow.GetComponentInChildren<BootLogoView>(true);
                        Check(boot != null && boot.sprite != null && boot.image.enabled, "Boot logo sprite missing");
                        if (boot.logo.alpha == 1) sawBoot = true;
                        return;
                    }
                    Check(flow.screen == GameFlowScreen.Title && sawBoot, "Boot did not reach title");
                    var typed = flow.GetComponentInChildren<TitleTextEntrance>(true);
                    if (!typed.IsFinished) { if (typed.expeditionTitle.text.Length > 0) sawPartialTitle = true; return; }
                    var view = flow.GetComponentInChildren<TitleScreenView>(true);
                    if (view.IsMenuTransitioning) return;
                    Check(sawPartialTitle && flow.titlePanel.transform.Find("Title Logo · 순차 등장") == null, "Old title logo remains or typing lost");
                    var presentation = flow.GetComponentInChildren<FlowScenePresentation>(true);
                    titleBackground = presentation.backgroundImage.sprite;
                    titleMusic = FlowSession.Get().CurrentClip;
                    titleDim = typed.backgroundDim.color;
                    Click(view.continueButton); phase = 1;
                }
                else if (phase == 1)
                {
                    var view = flow.GetComponentInChildren<TitleScreenView>(true);
                    Check(view.continuePanel.activeSelf && view.titlePanel.GetComponent<CanvasGroup>().alpha == 0, "Continue did not hide title");
                    Click(view.slotPanel.back); phase = 2;
                }
                else if (phase == 2)
                {
                    var view = flow.GetComponentInChildren<TitleScreenView>(true);
                    Check(!view.continuePanel.activeSelf && view.titlePanel.GetComponent<CanvasGroup>().alpha == 1, "Continue back failed");
                    Click(view.titlePanel.GetComponentsInChildren<Button>(false).First(x => x.GetComponentInChildren<Text>().text == "새 게임")); phase = 3;
                }
                else if (phase == 3)
                {
                    if (flow.screen != GameFlowScreen.CharacterCreation) return;
                    var presentation = flow.GetComponentInChildren<FlowScenePresentation>(true);
                    var creation = flow.GetComponentInChildren<CharacterCreationView>(true);
                    Check(presentation.backgroundImage.sprite == titleBackground && FlowSession.Get().CurrentClip == titleMusic, "Creation changed background or music");
                    var shade = flow.GetComponentsInChildren<Image>(true).First(x => x.name.Contains("Readability"));
                    Check(shade.color == titleDim, "Creation changed dim");
                    Check(creation.nameInput.placeholder != null, "Name placeholder missing");
                    ExecuteEvents.Execute(creation.nameInput.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.selectHandler);
                    Check(!creation.nameInput.placeholder.enabled, "Placeholder not hidden on focus");
                    creation.nameInput.text = "정리 검수";
                    creation.monthData.value = 2; creation.RefreshDays(); creation.dayData.value = 4;
                    Click(flow.GetComponentsInChildren<Button>(false).First(x => x.GetComponentInChildren<Text>().text == "결정")); phase = 4;
                }
                else if (phase == 4)
                {
                    if (flow.screen != GameFlowScreen.Prologue) return;
                    var buttons = flow.GetComponentsInChildren<Button>(false);
                    Check(buttons.Length == 1 && buttons[0].GetComponentInChildren<Text>().text == "생활 시작", "Prologue buttons changed");
                    Click(buttons[0]); phase = 5;
                }
                else if (phase == 5)
                {
                    if (flow.screen != GameFlowScreen.Life || flow.ActiveLife == null) return;
                    if (lifeEntered == 0) { lifeEntered = EditorApplication.timeSinceStartup; return; }
                    if (EditorApplication.timeSinceStartup - lifeEntered < .5) return;
                    Check(!flow.ActiveLife.IsSaveBlocked && flow.ActiveLife.Player.PlayerName == "정리 검수", "Life identity or persistence failed");
                    Check(flow.ActiveLife.IsChiefOnboardingPending, "Fresh life must begin onboarding");
                    var buttons = SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Where(x => x.button != null).ToArray();
                    if (buttons.Length == 0) return;
                    Check(buttons.Length == 1 && buttons[0].key.StartsWith("Life · OnboardingHome/"), "Onboarding home buttons changed: " + string.Join(",", buttons.Select(x => x.key + ":" + x.label.text)));
                    Directory.CreateDirectory("Tools/ProjectCleanup_20261010");
                    ScreenCapture.CaptureScreenshot("Tools/ProjectCleanup_20261010/boot-to-life.png");
                    phase = 99; EditorApplication.ExitPlaymode();
                }
            }
            catch (Exception error) { SessionState.SetBool(Key, false); Debug.LogException(error); EditorApplication.Exit(1); }
        }
    }
}
#endif
