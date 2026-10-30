#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class TitleMenuFadePlayAudit
    {
        const string Key="UDT3.TitleMenuFadeAudit";static int phase;static double since;static FlowSceneController flow;static TitleScreenView view;static AudioClip clip;
        static TitleMenuFadePlayAudit() { if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick; }
        public static void Execute() { RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode(); }
        static void Check(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
        static void Tick()
        {
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetBool(Key,false);File.WriteAllText("Tools/SceneUiObjects_20261008/title-menu-fade-validation.json","{\"status\":\"PASS\",\"sameSceneAndBackground\":true,\"musicUnchanged\":true,\"menuOnlyFade\":true}");Debug.Log("[UDT3] TITLE MENU ONLY FADE PASS");EditorApplication.Exit(0);return; }
                if(!EditorApplication.isPlaying)return;
                if(phase==0) { flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady || FlowScreenFade.Get().IsBusy || FlowSession.Get().AudibleVolume<.4f)return;view=flow.GetComponentInChildren<TitleScreenView>(true);if(view.IsMenuTransitioning)return;clip=FlowSession.Get().CurrentClip;view.ShowContinueScreen();since=EditorApplication.timeSinceStartup;phase=1;return; }
                Check(flow!=null && flow.screen==GameFlowScreen.Title,"Title scene changed during menu fade");Check(!FlowScreenFade.Get().IsBusy && FlowScreenFade.Get().Opacity<.01f,"Black screen fade was used");Check(FlowSession.Get().CurrentClip==clip && FlowSession.Get().AudibleVolume>.4f,"Title music faded or restarted");
                if(EditorApplication.timeSinceStartup-since>12)throw new TimeoutException("Menu fade timeout");
                if(phase==1 && !view.IsMenuTransitioning) { Check(flow.titlePanel.activeSelf && flow.continuePanel.activeSelf,"Background/title must stay while continue opens");var panelImage=flow.continuePanel.GetComponent<UnityEngine.UI.Image>();Check(panelImage==null || !panelImage.enabled,"Continue panel covers background");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/title-continue-menu.png");phase=2;since=EditorApplication.timeSinceStartup; }
                else if(phase==2 && EditorApplication.timeSinceStartup-since>.5) { view.BackFromContinue();phase=3;since=EditorApplication.timeSinceStartup; }
                else if(phase==3 && !view.IsMenuTransitioning) { Check(!flow.continuePanel.activeSelf && flow.titlePanel.activeSelf,"Continue Back failed");phase=99;EditorApplication.ExitPlaymode(); }
            }
            catch(Exception e) { SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1); }
        }
    }
}
#endif
