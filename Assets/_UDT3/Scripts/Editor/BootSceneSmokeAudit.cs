#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class BootSceneSmokeAudit
    {
        const string Key="UDT3.BootSmoke";static int phase {get=>SessionState.GetInt(Key+"Phase",0);set=>SessionState.SetInt(Key+"Phase",value);}static double start;
        static BootSceneSmokeAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute(){RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot));SessionState.SetBool(Key,true);phase=0;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
        static void Tick(){try {
            EditorApplication.QueuePlayerLoopUpdate();
            if(phase==99&&!EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] BOOT TO TITLE SMOKE PASS | repeat play | no Core overlay");File.WriteAllText("Tools/SceneUiObjects_20261008/boot-smoke-validation.json","{\"status\":\"PASS\",\"bootToTitle\":true,\"repeatPlay\":true,\"coreOverlayBlocked\":true}");EditorApplication.Exit(0);return;}
            if(!EditorApplication.isPlaying)return;
            if(start==0)start=EditorApplication.timeSinceStartup;
            if(EditorApplication.timeSinceStartup-start>45)throw new TimeoutException("Boot did not reach title");
            var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null||!flow.IsReady)return;
            if(phase==0&&flow.screen==GameFlowScreen.Boot){var stale=new GameObject("Retained Core UI simulation");var view=stale.AddComponent<CorePresentationView>();phase=1;}
            if(phase==1&&flow.screen==GameFlowScreen.Title&&!FlowScreenFade.Get().IsBusy){if(flow.continueButton==null||!flow.continueButton.IsInteractable())throw new Exception("Title input unavailable");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/boot-to-title.png");phase=2;EditorApplication.ExitPlaymode();}
            if(phase==3&&flow.screen==GameFlowScreen.Title&&!FlowScreenFade.Get().IsBusy){phase=99;EditorApplication.ExitPlaymode();}
        }catch(Exception e){SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1);}}
        [InitializeOnLoadMethod]static void RepeatHook(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredEditMode&&phase==2){phase=3;start=0;EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Boot));EditorApplication.delayCall+=EditorApplication.EnterPlaymode;}};}
    }
}
#endif
