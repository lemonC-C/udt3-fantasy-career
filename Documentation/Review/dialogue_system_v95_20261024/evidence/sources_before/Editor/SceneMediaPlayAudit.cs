#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class SceneMediaPlayAudit
    {
        const string Key="UDT3.SceneMediaAudit";static int phase,index;static double next,started;static FlowSceneController flow;
        static SceneMediaPlayAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute(){RoutineDialogueAudit.RequireIsolated();SceneMediaSetup.Validate();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
        static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Capture(string name){var texture=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Tools/SceneUiObjects_20261008/media-"+name+".png",texture.EncodeToPNG());UnityEngine.Object.Destroy(texture);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] SCENE MEDIA PLAY PASS | TitleBGAndMusic | CreationSharesTitleMusic | PrologueSeparateMusic | HomeSeasonalMusicAndBG | 13NPCBackgroundsAndMusic | ReturnHome | RealChiefOnboarding");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;if(started==0)started=EditorApplication.timeSinceStartup;Check(EditorApplication.timeSinceStartup-started<120,"Media audit timeout");if(EditorApplication.timeSinceStartup<next)return;
                flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady || FlowScreenFade.Get().IsBusy)return;var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);var session=FlowSession.Get();
                // Scene loading still completes asynchronously even with visual transitions disabled.
                var expectedScreen=phase==0 ? GameFlowScreen.Title : phase==1 ? GameFlowScreen.CharacterCreation : phase==2 ? GameFlowScreen.Prologue : GameFlowScreen.Life;
                if(flow.screen!=expectedScreen)return;
                if(phase==0){if(flow.GetComponentInChildren<TitleScreenView>(true).IsMenuTransitioning)return;Check(presentation.backgroundImage.sprite.name=="입구 봄","Title background wrong");Check(session.CurrentClip==flow.musicPalette.titleAndCharacter,"Title track wrong");Capture("title");flow.Navigate(GameFlowScreen.CharacterCreation);phase=1;}
                else if(phase==1){Check(session.CurrentClip==flow.musicPalette.titleAndCharacter,"Creation changed title track");Check(presentation.backgroundImage.sprite.name=="입구 봄","Creation background wrong");Capture("creation");flow.Navigate(GameFlowScreen.Prologue);phase=2;}
                else if(phase==2){Check(session.CurrentClip==flow.musicPalette.prologue,"Prologue track wrong");Capture("prologue");session.playerName="배경음악 검수";session.month=3;session.day=5;session.startFresh=true;flow.Navigate(GameFlowScreen.Life);phase=3;next=EditorApplication.timeSinceStartup+4;}
                else if(phase==3){var life=flow.ActiveLife;Check(life!=null && !life.IsSaveBlocked,"Life restore failed");Check(session.CurrentClip==flow.musicPalette.ForMonth(life.CurrentDate.Month),"Seasonal life track wrong");Capture("home");index=0;phase=4;}
                else if(phase==4){var npcView=flow.GetComponentInChildren<LifeNpcPresentation>(true);if(index==npcView.media.entries.Count){npcView.previewNpcId="";phase=6;next=EditorApplication.timeSinceStartup+1.2;return;}npcView.previewNpcId=npcView.media.entries[index].npcId;phase=5;next=EditorApplication.timeSinceStartup+1.2;}
                else if(phase==5){var npcView=flow.GetComponentInChildren<LifeNpcPresentation>(true);var entry=npcView.media.entries[index];Check(session.CurrentClip==entry.bgm,"NPC track wrong "+entry.npcId);Check(presentation.backgroundImage.sprite==entry.seasons.ForMonth(flow.ActiveLife.CurrentDate.Month),"NPC scene sprite wrong "+entry.npcId);if(entry.npcId=="NPC_CHIEF" || entry.npcId=="NPC_BLACKSMITH")Capture(entry.npcId);index++;phase=4;}
                else if(phase==6){Check(session.CurrentClip==flow.musicPalette.ForMonth(flow.ActiveLife.CurrentDate.Month),"Home music did not restore");if(flow.ActiveLife.IsChiefOnboardingPending){Check(flow.ActiveLife.OpenChiefOnboardingVisitPicker(),"Chief picker failed");Check(flow.ActiveLife.StartChiefOnboarding(),"Chief start failed");phase=7;next=EditorApplication.timeSinceStartup+1.2;}else {phase=99;EditorApplication.ExitPlaymode();}}
                else if(phase==7){Check(flow.ActiveLife.CurrentPresentationNpcId=="NPC_CHIEF" && session.CurrentClip==flow.npcMedia.Find("NPC_CHIEF").bgm,"Real chief onboarding media wrong");Capture("chief-onboarding");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception error){SessionState.SetBool(Key,false);Debug.LogException(error);EditorApplication.Exit(1);}
        }
    }
}
#endif



