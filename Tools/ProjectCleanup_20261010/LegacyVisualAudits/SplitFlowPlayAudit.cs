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
    [InitializeOnLoad]
    public static class SplitFlowPlayAudit
    {
        const string Key="UDT3.SplitFlowAudit.";
        static SplitFlowPlayAudit() { if(SessionState.GetBool(Key+"Active",false)) Attach(); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); SplitFlowSceneBuilder.Generate(); FlowTitleBootLayout.Apply();
            SessionState.SetBool(Key+"Active",true); SessionState.SetInt(Key+"Stage",0); SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup); SessionState.SetString(Key+"Error","");
            SessionState.SetBool(Key+"PartialFade",false); SessionState.SetBool(Key+"FullBlack",false);
            Attach(); EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowSceneController.ScenePath(GameFlowScreen.Boot)); EditorApplication.EnterPlaymode();
        }
        static void Attach() { EditorApplication.update-=Tick; EditorApplication.update+=Tick; Application.logMessageReceived-=Log; Application.logMessageReceived+=Log; }
        static void Log(string text,string trace,LogType type) { if(type==LogType.Error||type==LogType.Exception) SessionState.SetString(Key+"Error",text); }
        static void Check(bool value,string reason) { if(!value) throw new InvalidOperationException(reason); }
        static AudioClip Tone(string name)
        {
            var clip=AudioClip.Create(name,44100,1,44100,false); var data=new float[44100]; for(int i=0;i<data.Length;i++) data[i]=Mathf.Sin(i*.03f)*.02f; clip.SetData(data,0); return clip;
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"Active",false)) return;
            try
            {
                string error=SessionState.GetString(Key+"Error",""); if(error!="") throw new InvalidOperationException(error);
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>160) throw new TimeoutException("Split flow timeout");
                int stage=SessionState.GetInt(Key+"Stage",0);
                if(stage==8)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode) return; SessionState.SetInt(Key+"Stage",9); EditorApplication.EnterPlaymode(); return;
                }
                if(stage==11)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode) return;
                    Check(SessionState.GetBool(Key+"PartialFade",false)&&SessionState.GetBool(Key+"FullBlack",false),"Fade did not pass through partial and full black");
                    File.WriteAllText("Tools/TestWorkbench_20261007/title-boot-fade-validation.json","{\"status\":\"PASS\",\"actualPlayStarts\":2,\"continueConfirmation\":true,\"partialAndFullBlackFade\":true,\"titleCharacterSameSource\":true,\"savedActivityReceiptResumed\":true}");
                    Debug.Log("[UDT3] SPLIT FLOW PLAY AUDIT PASS | Scenes5 | Play2 | SharedBGM | NPCVisit | ReceiptResume"); SessionState.SetBool(Key+"Active",false); EditorApplication.Exit(0); return;
                }
                if(!EditorApplication.isPlaying) return;
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>(); if(flow==null||!flow.IsReady) return;
                var fade=FlowScreenFade.Get();
                if(fade.Opacity>0&&fade.Opacity<1) SessionState.SetBool(Key+"PartialFade",true);
                if(fade.Opacity>=.999f) SessionState.SetBool(Key+"FullBlack",true);
                if(fade.IsBusy) return;
                var session=FlowSession.Get();
                if(stage==0&&flow.screen==GameFlowScreen.Title)
                {
                    flow.musicPalette.titleAndCharacter=Tone("TitleFixture"); flow.musicPalette.prologue=Tone("PrologueFixture"); flow.musicPalette.inGame=Tone("LifeFixture"); flow.ApplyPresentation();
                    var source=session.GetComponents<AudioSource>().First(x=>x.clip==flow.musicPalette.titleAndCharacter);
                    SessionState.SetString(Key+"Source",source.GetEntityId().ToString());
                    SessionState.SetInt(Key+"Stage",1); flow.NewGame(); return;
                }
                if(stage==1&&flow.screen==GameFlowScreen.CharacterCreation)
                {
                    Check(session.CurrentClip==flow.musicPalette.titleAndCharacter,"Shared track restarted/replaced");
                    Check(session.GetComponents<AudioSource>().Any(x=>x.GetEntityId().ToString()==SessionState.GetString(Key+"Source","")&&x.clip==session.CurrentClip),"Audio source lost at scene boundary");
                    flow.monthInput.value=1; flow.RefreshDays(); Check(flow.dayInput.options.Count==28,"February days");
                    flow.nameInput.text=""; flow.ConfirmCharacter(); Check(!session.profileConfirmed,"Blank profile accepted");
                    flow.nameInput.text="씬검수"; flow.monthInput.value=6; flow.RefreshDays(); flow.dayInput.value=15;
                    SessionState.SetInt(Key+"Stage",2); flow.ConfirmCharacter(); return;
                }
                if(stage==2&&flow.screen==GameFlowScreen.Prologue)
                {
                    Check(session.CurrentClip==flow.musicPalette.prologue,"Prologue BGM not selected"); Check(session.playerName=="씬검수","Draft lost at prologue"); SessionState.SetInt(Key+"Stage",3); flow.BackToCharacter(); return;
                }
                if(stage==3&&flow.screen==GameFlowScreen.CharacterCreation)
                {
                    Check(flow.nameInput.text=="씬검수"&&flow.monthInput.value==6&&flow.dayInput.value==15,"Back lost draft"); SessionState.SetInt(Key+"Stage",4); flow.ConfirmCharacter(); return;
                }
                if(stage==4&&flow.screen==GameFlowScreen.Prologue) { SessionState.SetInt(Key+"Stage",5); flow.BeginLife(); return; }
                if(stage==5&&flow.screen==GameFlowScreen.Life&&flow.ActiveLife!=null)
                {
                    var life=flow.ActiveLife; Check(!life.IsSaveBlocked&&life.Player.PlayerName=="씬검수"&&life.Player.Birthday=="07-16","Life profile boot"); Check(life.LifeRunState.CalendarPlacements.BirthdaySnapshot=="07-16","Birthday calendar placement");
                    Check(session.CurrentClip==flow.musicPalette.inGame,"InGame BGM");
                    var visit=life.Catalog.Cards.First(x=>x.ModeId.Value=="VISIT"); var rest=life.Catalog.Cards.First(x=>x.ModeId.Value=="REST_HOME");
                    var npc=flow.npcMedia.Find(visit.OwnerNpcId.Value); npc.bgm=Tone("NpcFixture"); npc.background=new Texture2D(2,2); npc.background.SetPixels(new[]{Color.green,Color.green,Color.green,Color.green}); npc.background.Apply();
                    Check(life.OpenSchedule(),"Open schedule");
                    for(int i=0;i<life.Plan.SlotCount;i++) { var card=i==0 ? visit : rest; Check(life.SelectSlot(i)&&life.SelectMode(card.ModeId.Value)&&life.ChooseActivity(card.ActivityId.Value),"Activity selection"); }
                    Check(life.ConfirmPlan()&&life.ApplySlotXp(0),"Visit actual settlement"); Check(life.CurrentPresentationNpcId==npc.npcId,"Visit media owner"); flow.ApplyPresentation(); Check(session.CurrentClip==npc.bgm,"NPC visit BGM missing");
                    flow.previewNpcId="MISSING_NPC"; flow.ApplyPresentation(); Check(session.CurrentClip==flow.musicPalette.inGame,"NPC fallback not restored"); flow.previewNpcId="";
                    Check(life.SaveLifeProgress("SPLIT_AUDIT_VISIT"),"Save visit receipt"); SessionState.SetInt(Key+"Stage",6); flow.ReturnToTitle(); return;
                }
                if(stage==6&&flow.screen==GameFlowScreen.Title) { Check(flow.continueButton.interactable,"No continue after save"); SessionState.SetInt(Key+"Stage",12); flow.continueButton.onClick.Invoke(); return; }
                if(stage==12&&flow.screen==GameFlowScreen.Title) { Check(flow.continuePanel.activeSelf&&!flow.titlePanel.activeSelf&&flow.resumeButton.interactable&&flow.continueSummary.text.Contains("씬검수"),"Continue screen not distinct or wrong save summary"); SessionState.SetInt(Key+"Stage",7); flow.resumeButton.onClick.Invoke(); return; }
                if(stage==7&&flow.screen==GameFlowScreen.Life&&flow.ActiveLife!=null)
                {
                    Check(flow.ActiveLife.Settlement.NextSlotIndex==1,"Receipt lost on same-Play continue"); SessionState.SetInt(Key+"Stage",8); EditorApplication.ExitPlaymode(); return;
                }
                if(stage==9&&flow.screen==GameFlowScreen.Title) { Check(flow.continueButton.interactable,"Restart continue disabled"); SessionState.SetInt(Key+"Stage",13); flow.ShowContinueScreen(); return; }
                if(stage==13&&flow.screen==GameFlowScreen.Title) { Check(flow.continuePanel.activeSelf&&flow.resumeButton.interactable,"Restart continue panel"); SessionState.SetInt(Key+"Stage",10); flow.ContinueLife(); return; }
                if(stage==10&&flow.screen==GameFlowScreen.Life&&flow.ActiveLife!=null)
                {
                    Check(!flow.ActiveLife.IsSaveBlocked&&flow.ActiveLife.Player.PlayerName=="씬검수"&&flow.ActiveLife.Player.Birthday=="07-16"&&flow.ActiveLife.Settlement.NextSlotIndex==1,"Restart resume failed");
                    Check(UnityEngine.Object.FindObjectsByType<FlowSession>(FindObjectsInactive.Exclude).Length==1,"Duplicate audio session"); SessionState.SetInt(Key+"Stage",11); EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception e) { SessionState.SetBool(Key+"Active",false); Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
#endif
