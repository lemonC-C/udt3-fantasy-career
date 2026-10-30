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
        const string Key="UDT3.CreationEntranceAudit";static int phase;static double started,next;static Sprite backdrop;static AudioSource music;static float time,volume;static double backgroundAt;static bool sawPlain,sawDim,sawOutgoing,sawIncoming;
        static CreationEntrancePlayAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute(){RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
        static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] ENTRANCE UI FADE PASS | OutgoingAndIncomingUiFade | ContinueHidesTitle | CenteredSlots | EditedTitleBackgroundSurvivesCreationAndBack | SameBackgroundShade | NoBlackFade | UninterruptedMusicTimeAndVolume | BackToTitleWithoutIntro | PrologueStillFades");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;if(started==0)started=EditorApplication.timeSinceStartup;Check(EditorApplication.timeSinceStartup-started<65,"Creation transition timeout");if(EditorApplication.timeSinceStartup<next)return;
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady)return;var fade=FlowScreenFade.Get();
                if(phase==0){
                    var entrance=flow.GetComponentInChildren<TitleTextEntrance>(true);var dim=entrance.backgroundDim;Check(dim!=null,"Title dim missing");
                    if(!fade.IsBusy && backgroundAt==0)backgroundAt=EditorApplication.timeSinceStartup;
                    if(backgroundAt>0){double elapsed=EditorApplication.timeSinceStartup-backgroundAt;if(elapsed<.8){Check(dim.color.a<.01f,"Background dimmed before one second");sawPlain=true;}if(elapsed>2.15){Check(dim.color.a>.71f,"Dim did not finish");sawDim=true;}if(dim.color.a<.70f)Check(string.IsNullOrEmpty(entrance.expeditionTitle.text),"Title appeared before dim finished");}
                    var title=flow.GetComponentInChildren<TitleScreenView>(true);if(title.IsMenuTransitioning || fade.IsBusy)return;Check(sawPlain && sawDim,"Initial plain/dim phases not observed");Debug.Log("TITLE DIM ORDER PASS");var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);presentation.background=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_UDT3/Art/BG/방 겨울.png");Check(presentation.background!=null,"Alternate title background fixture missing");flow.ApplyPresentation();backdrop=presentation.backgroundImage.sprite;music=FlowSession.Get().GetComponents<AudioSource>().First(x=>x.isPlaying && x.clip==flow.musicPalette.titleAndCharacter);time=music.time;volume=music.volume;title.NewGame();phase=1;}
                else if(phase==1){Check(fade.Opacity==0 && !fade.IsBusy,"Black fade during title/creation move");if(flow.screen==GameFlowScreen.Title){var content=flow.GetComponentInChildren<FlowUiTransition>(true).content;if(content.alpha<.9f)sawOutgoing=true;return;}if(flow.screen!=GameFlowScreen.CharacterCreation)return;Check(flow.GetComponentInChildren<FlowScenePresentation>(true).backgroundImage.sprite==backdrop,"Background switched during incoming fade");if(flow.GetComponentInChildren<FlowUiTransition>(true).content.alpha<.9f)sawIncoming=true;if(flow.IsUiTransitioning)return;Check(sawOutgoing && sawIncoming,"Both outgoing and incoming UI fades must be visible");Check(flow.SeamlessEntry,"Seamless entry not consumed");Check(flow.GetComponentInChildren<FlowScenePresentation>(true).backgroundImage.sprite==backdrop,"Entrance background changed");Check(music.isPlaying && music.time>=time && Mathf.Abs(music.volume-volume)<.001f,"Music paused/restarted/faded");var view=flow.GetComponentInChildren<CharacterCreationView>(true);Check(!view.nameInput.transform.parent.GetComponent<Image>().enabled,"Opaque creation root image must be disabled");Debug.Log("CREATION DIM LAYER "+string.Join(" | ",view.nameInput.GetComponentInParent<Canvas>().transform.Cast<Transform>().Select(x=>x.name)));Check(flow.GetComponentsInChildren<UnityEngine.UI.Image>(true).Any(x=>x.name.Contains("Readability") && x.gameObject.activeInHierarchy && x.color.a>.71f),"Shared background shade missing");foreach(var b in view.GetComponentsInChildren<Button>(true).Where(x=>x.GetComponentInChildren<Text>(true)!=null && new[]{"뒤로가기","결정"}.Contains(x.GetComponentInChildren<Text>(true).text))){var r=b.GetComponent<RectTransform>();Check(Mathf.Abs(r.rect.width-360)<.1f && Mathf.Abs(r.rect.height-64)<.1f,"Creation footer size");var corner=RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(r.rect.min));Check(Mathf.Abs(corner.y-100)<1,"Creation footer height "+corner);}
                    phase=2;next=EditorApplication.timeSinceStartup+.3;}
                else if(phase==2){var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Tools/SceneUiObjects_20261008/creation-entrance.png",tex.EncodeToPNG());UnityEngine.Object.Destroy(tex);flow.ShowTitle();phase=3;}
                else if(phase==3){Check(fade.Opacity==0 && !fade.IsBusy,"Black fade when returning to title");if(flow.screen!=GameFlowScreen.Title || flow.IsUiTransitioning)return;var title=flow.GetComponentInChildren<TitleScreenView>(true);Check(flow.GetComponentInChildren<FlowScenePresentation>(true).backgroundImage.sprite==backdrop,"Returning title background changed");Check(!title.IsMenuTransitioning && flow.GetComponentInChildren<TitleTextEntrance>(true).IsFinished,"Title introduction repeated after back");title.ShowContinueScreen();phase=31;}
                else if(phase==31){var title=flow.GetComponentInChildren<TitleScreenView>(true);if(title.IsMenuTransitioning)return;Check(title.titlePanel.GetComponent<CanvasGroup>().alpha==0,"Title text remains visible in Continue");Check(Mathf.Abs(title.slotPanel.GetComponent<RectTransform>().anchoredPosition.y)<.1f,"Slots are not centered");var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Tools/SceneUiObjects_20261008/continue-centered.png",tex.EncodeToPNG());UnityEngine.Object.Destroy(tex);title.BackFromContinue();phase=32;}
                else if(phase==32){var title=flow.GetComponentInChildren<TitleScreenView>(true);if(title.IsMenuTransitioning)return;Check(title.titlePanel.GetComponent<CanvasGroup>().alpha==1,"Title not restored after Continue back");title.NewGame();phase=4;}
                else if(phase==4){if(flow.screen!=GameFlowScreen.CharacterCreation || flow.IsUiTransitioning)return;var view=flow.GetComponentInChildren<CharacterCreationView>(true);view.nameInput.text="생성 검수";view.ConfirmCharacter();Check(fade.IsBusy,"Prologue must still use normal scene transition");phase=5;}
                else if(phase==5){if(flow.screen!=GameFlowScreen.Prologue || fade.IsBusy)return;Check(!flow.SeamlessEntry && !FlowSession.Get().seamlessSceneEntryPending,"Seamless flag leaked to prologue");Check(FlowSession.Get().CurrentClip==flow.musicPalette.prologue,"Prologue music incorrect");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception e){SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}
#endif
