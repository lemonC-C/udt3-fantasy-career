#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class GameFlowPlayAudit
    {
        const string Key="UDT3.GameFlowAudit.";
        static GameFlowPlayAudit() { if(SessionState.GetBool(Key+"Active",false)) Attach(); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); GameFlowSceneBuilder.Generate();
            SessionState.SetBool(Key+"Active",true); SessionState.SetInt(Key+"Stage",0); SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup); SessionState.SetString(Key+"Error","");
            Attach(); EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(GameFlowSceneBuilder.Path); EditorApplication.EnterPlaymode();
        }
        static void Attach() { EditorApplication.update-=Tick; EditorApplication.update+=Tick; Application.logMessageReceived-=Log; Application.logMessageReceived+=Log; }
        static void Log(string text,string trace,LogType type) { if(type==LogType.Error||type==LogType.Exception) SessionState.SetString(Key+"Error",text); }
        static void Check(bool value,string reason) { if(!value) throw new InvalidOperationException(reason); }
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"Active",false)) return;
            try
            {
                string error=SessionState.GetString(Key+"Error",""); if(error!="") throw new InvalidOperationException(error);
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>150) throw new TimeoutException("Game flow timeout");
                int stage=SessionState.GetInt(Key+"Stage",0);
                if(stage==0)
                {
                    if(!EditorApplication.isPlaying) return;
                    var flow=UnityEngine.Object.FindAnyObjectByType<GameFlowPrototype>(); if(flow==null||flow.CurrentScreen!=GameFlowScreen.Title) return;
                    Check(flow.ActiveLife==null,"Life ran before character creation");
                    flow.NewGame(); flow.monthInput.value=1; flow.RefreshDays(); Check(flow.dayInput.options.Count==28,"February calendar mismatch");
                    flow.nameInput.text=" "; flow.ConfirmCharacter(); Check(flow.CurrentScreen==GameFlowScreen.CharacterCreation,"Blank name accepted");
                    flow.nameInput.text="  흐름검수  "; flow.monthInput.value=6; flow.RefreshDays(); flow.dayInput.value=15; flow.ConfirmCharacter(); Check(flow.CurrentScreen==GameFlowScreen.Prologue,"Character/prologue route");
                    flow.BackToCharacter(); Check(flow.nameInput.text.Trim()=="흐름검수","Back lost name"); flow.ConfirmCharacter(); flow.BeginLife();
                    Check(flow.CurrentScreen==GameFlowScreen.Life && flow.ActiveLife!=null && !flow.ActiveLife.IsSaveBlocked,"Life boot blocked");
                    var life=flow.ActiveLife;
                    Check(life.Player.PlayerName=="흐름검수"&&life.Player.Birthday=="07-16","Identity not transferred");
                    Check(life.LifeRunState.CalendarPlacements.BirthdaySnapshot=="07-16","Birthday omitted from seeded calendar");
                    Check(life.LifeSavePath.EndsWith("game_flow_prototype_slot0.json"),"Old save slot used");
                    flow.ReturnToTitle(); Check(flow.CurrentScreen==GameFlowScreen.Title&&File.Exists(flow.lifeTemplate.LifeSavePath),"Return/save route");
                    SessionState.SetInt(Key+"Stage",1); EditorApplication.ExitPlaymode(); return;
                }
                if(stage==1)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode) return; SessionState.SetInt(Key+"Stage",2); EditorApplication.EnterPlaymode(); return;
                }
                if(stage==2)
                {
                    if(!EditorApplication.isPlaying) return;
                    var flow=UnityEngine.Object.FindAnyObjectByType<GameFlowPrototype>(); if(flow==null||flow.CurrentScreen!=GameFlowScreen.Title) return;
                    Check(flow.continueButton.interactable,"Continue disabled despite save"); flow.ContinueLife();
                    Check(flow.ActiveLife!=null&&!flow.ActiveLife.IsSaveBlocked&&flow.ActiveLife.Player.PlayerName=="흐름검수"&&flow.ActiveLife.Player.Birthday=="07-16","Play restart lost identity");
                    SessionState.SetInt(Key+"Stage",3); EditorApplication.ExitPlaymode(); return;
                }
                if(stage==3&&!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    File.WriteAllText("Tools/TestWorkbench_20261007/game-flow-validation.json","{\"status\":\"PASS\",\"actualPlayStarts\":2,\"screens\":5,\"identitySaved\":true,\"birthdayPlacement\":true,\"continueAfterRestart\":true,\"blankNameRejected\":true,\"februaryDays\":28}");
                    Debug.Log("[UDT3] GAME FLOW PLAY AUDIT PASS | Screens5 | Play2 | Identity | BirthdaySeed | RestartContinue"); SessionState.SetBool(Key+"Active",false); EditorApplication.Exit(0);
                }
            }
            catch(Exception e) { SessionState.SetBool(Key+"Active",false); Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
#endif
