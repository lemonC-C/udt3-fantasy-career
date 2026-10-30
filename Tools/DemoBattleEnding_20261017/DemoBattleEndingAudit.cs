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
    [InitializeOnLoad] public static class DemoBattleEndingAudit
    {
        const string Key="UDT3.DemoBattleEnding.";
        const string Folder="D:/unity/project/UDT3/UDT3/Tools/DemoBattleEnding_20261017/";
        static int stage;static double readyAt,started;static string error;static int[] originalValues,expectedValues;static bool flashCaptured;
        static DemoBattleEndingAudit(){if(SessionState.GetBool(Key+"Active",false))Attach();}
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}
        static void Log(string text,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception)error=text;}
        public static void Execute(){
            SessionState.EraseString(Key+"Error");SessionState.SetBool(Key+"AwaitQuit",false);
            if(Application.companyName!="UDT3_PrologueAudit")throw new Exception("Isolated project required");
            Directory.CreateDirectory(Folder+"visual");
            SessionState.SetString(Key+"Start",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            for(int i=0;i<3;i++){string p=FlowSceneController.SavePath+new[]{"",".bak",".tmp"}[i];SessionState.SetBool(Key+"Had"+i,File.Exists(p));if(File.Exists(p)){File.Copy(p,Folder+"visual/before-"+i,true);File.Delete(p);}}
            File.Copy("D:/unity/project/UDT3/UDT3/Tools/DemoBattleEnding_20261017/fixture-seven-turns.json",FlowSceneController.SavePath,true);
            SessionState.SetBool(Key+"Active",true);SessionState.SetBool(Key+"Done",false);Attach();
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));EditorSceneManager.playModeStartScene=null;EditorApplication.EnterPlaymode();
        }
        static void Tick(){
            if(!SessionState.GetBool(Key+"Active",false))return;
            if(SessionState.GetBool(Key+"Done",false)){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
            try{
                if(error!=null)throw new Exception(error);
                if(!EditorApplication.isPlaying){
                    if(SessionState.GetBool(Key+"AwaitQuit",false)){
                        var ended=JsonUtility.FromJson<UDT3.State.RunState>(File.ReadAllText(FlowSceneController.SavePath));
                        Require(ended.CombatProgress.Phase==UDT3.State.CombatFlowPhase.Completed&&ended.CombatProgress.DirectDemoEnding,"Auto quit before completed saved");
                        Require(ended.HalfMonthIndex==ended.CombatProgress.SourceHalfMonth,"Seven-turn ending advanced calendar");
                        SessionState.SetBool(Key+"Done",true);Finish();
                    }return;
                }
                if(started==0)started=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-started>110)throw new Exception("Visual capture timeout");
                Application.runInBackground=true;EditorApplication.QueuePlayerLoopUpdate();
                var game=EditorWindow.GetWindow(typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"));game.Focus();game.Repaint();
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();var combat=UnityEngine.Object.FindAnyObjectByType<DemoCombatFlow>();
                if(combat?.EntryNarrationPending==true){combat.ContinuePresentation();return;}
                if(flow==null||!flow.IsReady||combat?.Battle==null||combat.Battle.DrawCount<5)return;
                var battle=combat.Battle;
                var audio=Resources.Load<DemoCombatAudio>("Combat/DemoCombatAudio");
                Require(audio!=null&&audio.battle!=null&&audio.ending!=null,"Audio references missing");
                if(stage==0){
                    if(!combat.IsBattleMenuReady)return;
                    Require(FlowSession.Get().CurrentClip==audio.battle,"Battle music not routed");
                    stage=1;return;
                }
                if(stage==1){
                    if(battle.Session.IsFinished){stage=2;return;}
                    if(battle.IsCombatAnimating)return;
                    Require(battle.ChooseAxis(battle.Session.CurrentAction.Axis)&&battle.CommitDecision(battle.Session,battle.Session.TurnIndex),"Seven-turn action rejected");
                    return;
                }
                if(stage==2){
                    Require(battle.Session.CompletedTurnCount==7,"Encounter ended before seven turns");
                    Require(!battle.ShowingOutcome,"Demo exposed result window");
                    if(battle.DemoExitAlpha<=0)return;
                    Require(!combat.IsBattleMenuReady&&!battle.ChooseAxis(UDT3.Core.CombatAxis.Execution),"Exit input enabled");
                    SessionState.SetFloat(Key+"FadeStart",(float)EditorApplication.timeSinceStartup);stage=3;return;
                }
                if(stage==3){
                    Require(!battle.ShowingOutcome,"Result window appeared during exit");
                    if(battle.DemoExitAlpha>.4f&&battle.DemoExitAlpha<.65f)ScreenCapture.CaptureScreenshot(Folder+"visual/battle-fade.png");
                    if(combatState(flow).Phase!=UDT3.State.CombatFlowPhase.EndingNarration)return;
                    float duration=(float)EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"FadeStart",0);
                    Require(duration>=1.7f&&duration<2.5f,"Exit fade duration not two seconds: "+duration);
                    Require(combatState(flow).DirectDemoEnding,"Direct demo ending not persisted");
                    stage=4;readyAt=EditorApplication.timeSinceStartup+1.2;return;
                }
                if(stage==4){
                    float reveal=(float)typeof(DemoCombatFlow).GetField("revealTime",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(combat);
                    if(reveal*24<"아직 준비가 부족해...".Length)return;
                    var lines=UnityEngine.Object.FindObjectsByType<SceneUiControl>().Where(x=>x.gameObject.activeInHierarchy&&x.group.StartsWith("Demo Ending")&&x.label!=null).ToArray();
                    if(!lines.Any(x=>x.label.text=="아직 준비가 부족해..."))return;
                    Require(FlowSession.Get().CurrentClip==audio.ending,"Ending music not routed at black");
                    var black=UnityEngine.Object.FindObjectsByType<SceneUiControl>().Single(x=>x.gameObject.activeInHierarchy&&x.key.Contains("DemoEndingBlackBackground"));
                    Require(black.image.color.r<.01f&&black.image.color.g<.01f&&black.image.color.b<.01f&&black.image.color.a>.99f,"Ending background is not black");
                    ScreenCapture.CaptureScreenshot(Folder+"visual/ending-narration.png");stage=5;readyAt=EditorApplication.timeSinceStartup+.3;return;
                }
                if(stage==5){
                    bool moved=combat.ContinuePresentation();
                    if(!moved){
                        var info="Phase:"+combatState(flow).Phase+" Enabled:"+combat.enabled+" Blocked:"+UnityEngine.Object.FindAnyObjectByType<UDT3.DebugTools.HalfMonthPlanPlayTest>().IsSaveBlocked;
                        foreach(var field in new[]{"startedPhase","lastPhase","lastPage","phaseStarted","noticeReady","revealTime","entryNarrationPending","failure"})info+="\n"+field+":"+typeof(DemoCombatFlow).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(combat);
                        File.WriteAllText(Folder+"DEBUG.txt",info);
                    }
                    Require(moved,"Narration next rejected");
                    stage=6;readyAt=EditorApplication.timeSinceStartup+.4;return;
                }
                if(stage==6){
                    Require(combatState(flow).Phase==UDT3.State.CombatFlowPhase.EndingThanks,"Thanks phase missing");
                    Require(!combat.ContinuePresentation(),"Thanks can be skipped");
                    var popup=UnityEngine.Object.FindObjectsByType<SceneUiControl>().Single(x=>x.gameObject.activeInHierarchy&&x.key.Contains("DemoEndingPopup"));
                    Require(popup.GetComponentsInChildren<UnityEngine.UI.Text>().Any(x=>x.text.Contains("《우당탕원정대: 내 판타지 직업은?》")&&x.text.Contains("정식버전을 위해 응원해주세요.")),"Thanks text missing/behind box");
                    ScreenCapture.CaptureScreenshot(Folder+"visual/ending-thanks.png");
                    stage=7;readyAt=EditorApplication.timeSinceStartup+4.75;return;
                }
                if(stage==7){
                    double phaseTime=(double)typeof(DemoCombatFlow).GetField("phaseStarted",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(combat);
                    if(Time.realtimeSinceStartupAsDouble-phaseTime<5.1)return;
                    if(!(bool)typeof(DemoCombatFlow).GetField("endingMusicFadeStarted",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(combat))return;
                    Require(combatState(flow).Phase==UDT3.State.CombatFlowPhase.EndingThanks,"Thanks did not hold five seconds");
                    Require(FlowSession.Get().IsSceneMusicFadingOut,"Music not fading with final thanks");
                    ScreenCapture.CaptureScreenshot(Folder+"visual/thanks-fade.png");
                    SessionState.SetBool(Key+"AwaitQuit",true);stage=8;return;
                }
            }catch(Exception e){error=e.ToString();SessionState.SetString(Key+"Error",error);SessionState.SetBool(Key+"Done",true);EditorApplication.ExitPlaymode();}
        }
        static UDT3.State.RunCombatState combatState(FlowSceneController flow){
            var life=UnityEngine.Object.FindAnyObjectByType<UDT3.DebugTools.HalfMonthPlanPlayTest>();return life.LifeRunState.CombatProgress;
        }
        static void Require(bool condition,string reason){if(!condition)throw new Exception(reason);}
        static int Displayed(UDT3.DebugTools.MemoryCombatPlayTest b,int axis)=>(int)b.GetType().GetMethod("DisplayedBoostValue",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(b,new object[]{(UDT3.Core.CombatAxis)axis});
        static bool HasNeon()=>UnityEngine.Object.FindObjectsByType<SceneUiControl>().Any(x=>x.gameObject.activeInHierarchy&&x.key.Contains("DrawCardNeon")&&x.image!=null&&x.image.color.a>.9f);
        static bool HasCenterCard()=>UnityEngine.Object.FindObjectsByType<SceneUiControl>().Any(x=>x.gameObject.activeInHierarchy&&x.key.Contains("BoostCenterCard"));
        static void Finish(){
            for(int i=0;i<3;i++){string p=FlowSceneController.SavePath+new[]{"",".bak",".tmp"}[i];if(File.Exists(p))File.Delete(p);if(SessionState.GetBool(Key+"Had"+i,false))File.Copy(Folder+"visual/before-"+i,p,true);}
            string old=SessionState.GetString(Key+"Start","");EditorSceneManager.playModeStartScene=old==""?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(old);
            string failure=SessionState.GetString(Key+"Error","");File.WriteAllText(Folder+"visual/RESULT.txt",failure==""?"PASS | Seven real decisions; no result window; two-second black fade; ending track at black; narration next; exact thanks text; non-skippable five-second hold; final image/music fade and auto quit; no calendar advance; completed save; isolated save restored":failure);
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;EditorApplication.Exit(failure==""?0:1);
        }
    }
}
#endif
