#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class TypedTitlePlayAudit
    {
        const string Key="UDT3.TypedTitleAudit";static bool prepared,black,revealed,logoSeen,blackOut,smallTyped,mainTyped,partial;static double started,finished=-1;static int phase;static TitleTextEntrance title;static CanvasGroup menu;static Vector2 textPosition;
        static TypedTitlePlayAudit(){if(SessionState.GetBool(Key,false)){EditorApplication.update+=Tick;FlowScreenFade.InitialBlackFrameRendered+=CaptureBlackRendered;}}
        public static void Execute(){RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;TypedTitleSceneUpdater.ApplyIsolated();EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot));typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
        static void CaptureBlackRendered()
        {
            var texture=ScreenCapture.CaptureScreenshotAsTexture();
            var color=texture.GetPixel(texture.width/2,texture.height/2);
            Debug.Log("[UDT3] INITIAL BLACK FRAME PIXEL | Opacity:"+FlowScreenFade.Get().Opacity+" | RGB:"+color);
            System.IO.File.WriteAllBytes("Tools/SceneUiObjects_20261008/boot-initial-black.png",texture.EncodeToPNG());UnityEngine.Object.Destroy(texture);
            FlowScreenFade.InitialBlackFrameRendered-=CaptureBlackRendered;
        }
        static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] TYPED TITLE AND BLACK BOOT PASS | InitialBlackFrame | WhiteRevealThenLogo | WholeBlackout | LeftToRightPrefixes | WhiteGlow | DelayedMenu | ContinueKeepsTitle");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;
                if(!prepared){started=EditorApplication.timeSinceStartup;prepared=true;}
                Check(EditorApplication.timeSinceStartup-started<45,"Typed title audit timeout");var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady)return;var fade=FlowScreenFade.Get();
                if(flow.screen==GameFlowScreen.Boot)
                {
                    var boot=flow.GetComponentInChildren<BootLogoView>(true);
                    if(!revealed && fade.Opacity>=.99f){black=true;Check(boot.logo.alpha==0,"Logo visible during initial black");}
                    if(!logoSeen && fade.Opacity>.01f && fade.Opacity<.99f){Check(black && boot.logo.alpha==0,"Black must fade to white before logo");revealed=true;}
                    if(boot.logo.alpha>0){Check(revealed,"Logo appeared before white reveal");logoSeen=true;if(boot.logo.alpha<.99f)Check(!fade.IsBusy,"Logo reveal overlapped white reveal");}
                    if(logoSeen && fade.Opacity>.1f){Check(boot.logo.alpha==1,"Logo must remain while whole screen fades black");blackOut=true;}return;
                }
                Check(flow.screen==GameFlowScreen.Title && black && revealed && logoSeen && blackOut,"Boot sequence incomplete");
                if(title==null){title=flow.GetComponentInChildren<TitleTextEntrance>(true);Check(title!=null,"Typed title missing");menu=flow.titlePanel.transform.Find("Title Menu · 버튼").GetComponent<CanvasGroup>();textPosition=title.gameTitle.rectTransform.anchoredPosition;Check(title.gameTitle.alignment==TextAnchor.MiddleLeft && title.expeditionTitle.alignment==TextAnchor.MiddleLeft,"Text must grow to the right from a fixed origin");Check(title.gameTitle.GetComponent<SoftWhiteTextGlow>()!=null && title.gameTitle.color==Color.white,"White text/glow missing");}
                Check(title.gameText.StartsWith(title.gameTitle.text) && title.expeditionText.StartsWith(title.expeditionTitle.text),"Title must reveal ordered prefixes");Check(title.gameTitle.rectTransform.anchoredPosition==textPosition,"Typing moved the text origin");
                if(title.expeditionTitle.text.Length>0 && title.expeditionTitle.text.Length<title.expeditionText.Length){smallTyped=true;Check(title.gameTitle.text.Length==0,"Main title typed before small line completed");}
                if(title.gameTitle.text.Length>0 && title.gameTitle.text.Length<title.gameText.Length){mainTyped=true;if(!partial){ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/typed-title-progress.png");partial=true;}}
                if(!title.IsFinished){Check(menu.alpha==0 && !menu.interactable,"Menu appeared before typing finished");return;}
                if(finished<0){Check(smallTyped && mainTyped,"Both lines must type gradually");finished=Time.realtimeSinceStartupAsDouble;}
                if(Time.realtimeSinceStartupAsDouble-finished<.9)Check(menu.alpha==0,"Menu delay was skipped");
                if(phase==0 && menu.alpha==1 && menu.interactable){ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/typed-title-final.png");flow.ShowContinueScreen();phase=1;}
                else if(phase==1 && !flow.GetComponentInChildren<TitleScreenView>(true).IsMenuTransitioning){Check(title.IsFinished && title.gameTitle.text==title.gameText && flow.continuePanel.activeSelf,"Continue must preserve typed title");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception error){SessionState.SetBool(Key,false);Debug.LogException(error);EditorApplication.Exit(1);}
        }
    }
}
#endif