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
    [InitializeOnLoad] public static class CombatGuideAudit
    {
        const string Key="UDT3.CombatGuide.";
        const string Folder="D:/unity/project/UDT3/UDT3/Tools/CombatGuide_20261017/";
        static int stage;static double readyAt,started;static string error;static int[] originalValues,expectedValues;static bool flashCaptured;
        static CombatGuideAudit(){if(SessionState.GetBool(Key+"Active",false))Attach();}
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}
        static void Log(string text,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception)error=text;}
        public static void Execute(){
            SessionState.EraseString(Key+"Error");
            if(Application.companyName!="UDT3_PrologueAudit")throw new Exception("Isolated project required");
            Directory.CreateDirectory(Folder+"visual");
            SessionState.SetString(Key+"Start",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            for(int i=0;i<3;i++){string p=FlowSceneController.SavePath+new[]{"",".bak",".tmp"}[i];SessionState.SetBool(Key+"Had"+i,File.Exists(p));if(File.Exists(p)){File.Copy(p,Folder+"visual/before-"+i,true);File.Delete(p);}}
            File.Copy("D:/unity/project/UDT3/UDT3/Tools/InGameSceneSplit_20261016/full-route/before-combat.json",FlowSceneController.SavePath,true);
            SessionState.SetBool(Key+"Active",true);SessionState.SetBool(Key+"Done",false);Attach();
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));EditorSceneManager.playModeStartScene=null;EditorApplication.EnterPlaymode();
        }
        static void Tick(){
            if(!SessionState.GetBool(Key+"Active",false))return;
            if(SessionState.GetBool(Key+"Done",false)){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
            try{
                if(error!=null)throw new Exception(error);
                if(!EditorApplication.isPlaying)return;
                if(started==0)started=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-started>70)throw new Exception("Visual capture timeout");
                Application.runInBackground=true;EditorApplication.QueuePlayerLoopUpdate();
                var game=EditorWindow.GetWindow(typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"));game.Focus();game.Repaint();
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();var combat=UnityEngine.Object.FindAnyObjectByType<DemoCombatFlow>();
                if(combat?.EntryNarrationPending==true){combat.ContinuePresentation();return;}
                if(flow==null||!flow.IsReady||combat?.Battle==null||combat.Battle.DrawCount<5)return;
                var battle=combat.Battle;
                if(stage==0){
                    Require(battle.CombatEntryElapsed>=0 || battle.IsCombatGuideActive,"Guide not configured");
                    if(battle.CombatEntryElapsed>=0){Require(!battle.IsCombatGuideActive,"Guide appeared during entrance");return;}
                    Require(battle.IsCombatGuideActive&&battle.CombatGuideStep==0,"Guide missing after entrance");
                    stage=1;readyAt=EditorApplication.timeSinceStartup+.4;return;
                }
                if(EditorApplication.timeSinceStartup<readyAt)return;
                if(stage>=1&&stage<=4){
                    int page=stage-1;
                    Require(battle.IsCombatGuideActive&&battle.CombatGuideStep==page,"Wrong guide step");
                    Require(!combat.IsBattleMenuReady&&!battle.ChooseAxis(UDT3.Core.CombatAxis.Execution)&&!battle.OpenMemoryMenu()&&!battle.CommitDecision(battle.Session,0)&&!battle.OpenHistory(),"Guide did not block battle/menu");
                    Require(battle.Session.CompletedTurnCount==0,"Guide settled a turn");
                    Require(battle.CombatGuideHighlightRects.Count==(page==0?2:page==1?4:page==2?4:2),"Spotlight targets wrong");
                    var controls=UnityEngine.Object.FindObjectsByType<SceneUiControl>().Where(x=>x.gameObject.activeInHierarchy&&x.group.StartsWith("Combat")).ToArray();
                    Require(controls.Any(x=>x.key.Contains("CombatGuideDim"))&&controls.Any(x=>x.key.Contains("CombatGuideNeon")),"Guide dim/neon not rendered");
                    Require(controls.Count(x=>x.button!=null&&x.button.interactable)==1,"Unexpected active control behind guide");
                    var popup=controls.Single(x=>x.key.Contains("CombatGuidePopup"));
                    Require(popup.GetComponentsInChildren<UnityEngine.UI.Text>().Length==3,"Popup text is not above its panel");
                    Require(popup.GetComponentsInChildren<UnityEngine.UI.Text>().All(x=>!string.IsNullOrEmpty(x.text)&&x.color.a>.9f),"Popup labels invisible");
                    ScreenCapture.CaptureScreenshot(Folder+"visual/guide-"+page+".png");
                    stage=10+page;readyAt=EditorApplication.timeSinceStartup+.25;return;
                }
                if(stage>=10&&stage<=13){
                    int page=stage-10;
                    var native=UnityEngine.Object.FindObjectsByType<SceneUiControl>().Single(x=>x.gameObject.activeInHierarchy&&x.key.Contains("CombatGuideContinue")&&x.button!=null);
                    native.button.onClick.Invoke();stage=20+page;readyAt=EditorApplication.timeSinceStartup+.3;return;
                }
                if(stage>=20&&stage<=23){
                    int next=stage-19;
                    Require(battle.CombatGuideStep==next&&combatState(flow).CombatGuideStep==next,"Guide checkpoint not advanced");
                    var disk=System.IO.File.ReadAllText(FlowSceneController.SavePath);
                    Require(disk.Contains("\"combatGuideStep\": "+next)||disk.Contains("\"combatGuideStep\":"+next),"Guide step not saved");
                    if(next<4){stage=next+1;readyAt=EditorApplication.timeSinceStartup+.3;return;}
                    Require(!battle.IsCombatGuideActive&&combat.IsBattleMenuReady&&battle.ChooseAxis(UDT3.Core.CombatAxis.Execution),"Input not restored at guide completion");
                    ScreenCapture.CaptureScreenshot(Folder+"visual/guide-complete.png");stage=30;readyAt=EditorApplication.timeSinceStartup+.4;return;
                }
                if(stage==30){
                    var saved=JsonUtility.FromJson<UDT3.State.RunCombatState>(JsonUtility.ToJson(combatState(flow)));
                    JsonUtility.FromJsonOverwrite("{\"combatGuideStep\":2}",saved);
                    Require(saved.TryReplay(out var restored),"Guide saved state cannot replay");
                    Require(!saved.TryAdvanceCombatGuide(2,()=>false)&&saved.CombatGuideStep==2,"Failed save changed guide step");
                    Require(!saved.TryAdvanceCombatGuide(1)&&saved.CombatGuideStep==2,"Stale guide advance accepted");
                    var probeRoot=new GameObject("Guide restore probe");
                    try{
                        var probe=probeRoot.AddComponent<UDT3.DebugTools.MemoryCombatPlayTest>();
                        probe.ConfigureForAudit(saved.Definition);probe.ConfigureCombatGuide(saved.CombatGuideStep,null);probe.BeginCombatEntrance();
                        Require(!probe.IsCombatGuideActive,"Restore guide appeared before entrance finished");probe.StepCombatMotion(5);
                        Require(probe.IsCombatGuideActive&&probe.CombatGuideStep==2&&!probe.ChooseAxis(UDT3.Core.CombatAxis.Execution),"Guide did not resume saved page");
                        probe.ConfigureCombatGuide(4,null);Require(!probe.IsCombatGuideActive,"Completed guide restarted");
                    }finally{UnityEngine.Object.DestroyImmediate(probeRoot);}
                }
                SessionState.SetBool(Key+"Done",true);EditorApplication.ExitPlaymode();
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
            string failure=SessionState.GetString(Key+"Error","");File.WriteAllText(Folder+"visual/RESULT.txt",failure==""?"PASS | Entrance before guide; four spotlights/dim/popups; all battle/menu input blocked; native screen click advances; each step saved; saved-page restoration and completed-guide skip; failed-save rollback and stale-step rejection; final input restored; isolated save restored":failure);
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;EditorApplication.Exit(failure==""?0:1);
        }
    }
}
#endif
