#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class CreationEntrancePlayAudit
    {
        const string Key="UDT3.CreationEntranceAudit";static int phase;static double started,next;static Sprite backdrop;static AudioSource music;static float time,volume;
        static CreationEntrancePlayAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute(){RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
        static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] SEAMLESS CREATION PASS | SameEntranceSprite | SameBackgroundShade | NoBlackFade | UninterruptedMusicTimeAndVolume | BackToTitleWithoutIntro | PrologueStillFades");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;if(started==0)started=EditorApplication.timeSinceStartup;Check(EditorApplication.timeSinceStartup-started<45,"Creation transition timeout");if(EditorApplication.timeSinceStartup<next)return;
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady)return;var fade=FlowScreenFade.Get();
                if(phase==0){var title=flow.GetComponentInChildren<TitleScreenView>(true);if(title.IsMenuTransitioning || fade.IsBusy)return;backdrop=flow.GetComponentInChildren<FlowScenePresentation>(true).background;music=FlowSession.Get().GetComponents<AudioSource>().First(x=>x.isPlaying && x.clip==flow.musicPalette.titleAndCharacter);time=music.time;volume=music.volume;title.NewGame();phase=1;}
                else if(phase==1){Check(fade.Opacity==0 && !fade.IsBusy,"Black fade during title/creation move");if(flow.screen!=GameFlowScreen.CharacterCreation)return;Check(flow.SeamlessEntry,"Seamless entry not consumed");Check(flow.GetComponentInChildren<FlowScenePresentation>(true).background==backdrop,"Entrance background changed");Check(music.isPlaying && music.time>=time && Mathf.Abs(music.volume-volume)<.001f,"Music paused/restarted/faded");var view=flow.GetComponentInChildren<CharacterCreationView>(true);Check(view.nameInput.transform.parent.Find("Entrance Readability · 타이틀과 같은 배경 명도")!=null,"Shared background shade missing");phase=2;next=EditorApplication.timeSinceStartup+.3;}
                else if(phase==2){var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Tools/SceneUiObjects_20261008/creation-entrance.png",tex.EncodeToPNG());UnityEngine.Object.Destroy(tex);flow.ShowTitle();phase=3;}
                else if(phase==3){Check(fade.Opacity==0 && !fade.IsBusy,"Black fade when returning to title");if(flow.screen!=GameFlowScreen.Title)return;var title=flow.GetComponentInChildren<TitleScreenView>(true);Check(!title.IsMenuTransitioning && flow.GetComponentInChildren<TitleTextEntrance>(true).IsFinished,"Title introduction repeated after back");title.NewGame();phase=4;}
                else if(phase==4){if(flow.screen!=GameFlowScreen.CharacterCreation)return;var view=flow.GetComponentInChildren<CharacterCreationView>(true);view.nameInput.text="생성 검수";view.ConfirmCharacter();Check(fade.IsBusy,"Prologue must still use normal scene transition");phase=5;}
                else if(phase==5){if(flow.screen!=GameFlowScreen.Prologue || fade.IsBusy)return;Check(!flow.SeamlessEntry && !FlowSession.Get().seamlessSceneEntryPending,"Seamless flag leaked to prologue");Check(FlowSession.Get().CurrentClip==flow.musicPalette.prologue,"Prologue music incorrect");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception e){SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}
#endif
