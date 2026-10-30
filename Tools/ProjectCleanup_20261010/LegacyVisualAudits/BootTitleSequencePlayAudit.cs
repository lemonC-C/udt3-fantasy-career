#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class BootTitleSequencePlayAudit
    {
        const string Key="UDT3.BootTitleSequence";static bool gameViewReady,bootReveal,bootLogo,bootOut,titleMusic;static double began,backgroundAt=-1,finishedAt=-1;static int phase;static TitleLogoEntrance logo;static CanvasGroup menu;
        static BootTitleSequencePlayAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot));SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] BOOT TITLE SEQUENCE PASS | WhiteBeforeLogo | WholeScreenBlackOut | BackgroundAndMusic | TwoSecondWait | HalfSecondMain | OneSecondQuestion | DelayedMenuFade");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;
                if(!gameViewReady){typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);gameViewReady=true;began=EditorApplication.timeSinceStartup;}
                Check(EditorApplication.timeSinceStartup-began<45,"Boot/title sequence timeout");
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady)return;
                var fade=FlowScreenFade.Get();
                if(flow.screen==GameFlowScreen.Boot)
                {
                    var boot=flow.GetComponentInChildren<BootLogoView>(true);Check(boot!=null,"Boot logo missing");
                    if(!bootLogo && fade.Opacity>.01f){Check(boot.logo.alpha==0,"Boot logo must stay hidden during white background reveal");bootReveal=true;}
                    if(boot.logo.alpha>0){Check(bootReveal,"White background reveal was skipped");bootLogo=true;if(boot.logo.alpha<.99f)Check(!fade.IsBusy,"Logo must fade in after white background completes");}
                    if(bootLogo && fade.Opacity>.1f){Check(boot.logo.alpha==1,"Boot logo and white background must fade out together");bootOut=true;}
                    return;
                }
                Check(flow.screen==GameFlowScreen.Title && bootReveal && bootLogo && bootOut,"Boot did not complete the required reveal/logo/blackout order");
                if(logo==null){logo=flow.GetComponentInChildren<TitleLogoEntrance>(true);menu=flow.titlePanel.transform.Find("Title Menu · 버튼").GetComponent<CanvasGroup>();Check(logo!=null && menu!=null,"Title sequence references missing");}
                if(backgroundAt<0 && !fade.IsBusy)backgroundAt=Time.realtimeSinceStartupAsDouble;
                if(fade.Opacity>.05f && fade.Opacity<.9f){Check(logo.expeditionLogo.GetComponent<CanvasGroup>().alpha==0 && menu.alpha==0,"Title logos/menu must wait for background");if(!FlowSession.Get().IsSceneMusicDelayed)titleMusic=true;}
                if(logo.Elapsed<0){Check(menu.alpha==0 && !menu.interactable,"Menu must remain hidden before logos");return;}
                Check(backgroundAt>=0 && Time.realtimeSinceStartupAsDouble-backgroundAt>=1.9,"First logo must wait two seconds after background reveal");
                if(phase==0){Check(logo.expeditionLogo.GetComponent<CanvasGroup>().alpha==1 && logo.gameNameLogo.GetComponent<CanvasGroup>().alpha==0,"Expedition must appear first");phase=1;}
                if(phase==1 && logo.Elapsed>=.6f){Check(logo.gameNameLogo.GetComponent<CanvasGroup>().alpha==1 && logo.questionMark.GetComponent<CanvasGroup>().alpha==0,"Main title must follow after half a second");phase=2;}
                if(phase==2 && logo.Elapsed>=1.65f){Check(logo.questionMark.GetComponent<CanvasGroup>().alpha==1,"Question must follow main after one second");phase=3;}
                if(!logo.IsFinished){Check(menu.alpha==0 && !menu.interactable,"Menu appeared before all logo effects finished");return;}
                if(finishedAt<0){Check(titleMusic,"Title music must resume during background fade");finishedAt=Time.realtimeSinceStartupAsDouble;}
                double after=Time.realtimeSinceStartupAsDouble-finishedAt;
                if(after<.9)Check(menu.alpha==0 && !menu.interactable,"Menu must wait a second after final effect");
                if(menu.alpha>0 && menu.alpha<1)Check(!menu.interactable,"Menu input must wait until its fade completes");
                if(menu.alpha==1 && menu.interactable){Check(after>=1.9,"Menu fade must finish after one-second delay and one-second reveal");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/boot-title-sequence-final.png");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception error){SessionState.SetBool(Key,false);Debug.LogException(error);EditorApplication.Exit(1);}
        }
    }
}
#endif