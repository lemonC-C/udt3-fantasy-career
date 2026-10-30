#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;
namespace UDT3.EditorTools {
 [InitializeOnLoad] public static class AlphaFeedbackFaintAudit {
 const string R="D:/unity/project/UDT3/Review/alpha_feedback_20261030";
 static int stage,clicks;static double since;static string error;static bool battleDone,choiceChecked;static HalfMonthPlanPlayTest life;
 static int dx=1,dy=0,steps;
 [Serializable] class Receipt {public string status,failure;public int nativeClicks,steps;public bool explorationBattleContinued,choiceHasNoDecisionLabel,whiteControls,newResultLayout;}
 static Receipt report=new Receipt();
 static AlphaFeedbackFaintAudit(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"UDT3.EditorTools.AlphaFeedbackFaintAudit.Execute")>=0){since=EditorApplication.timeSinceStartup;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}}
 public static void Execute(){
  if(!Application.isBatchMode||!Application.dataPath.Replace('\\','/').StartsWith("D:/Temp/UDT3TrustQuestAudit_20261020/"))throw new Exception("Owned clone only");
  Need(Application.companyName=="UDT3_AutomatedAudit","Isolated identity");SessionState.SetBool("UDT3.FeedbackUI.Active",true);SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
  File.Copy(FlowSceneController.SavePath,R+"/ui-prior-save.json",true);File.Copy(R+"/ui-year2-fixture.json",FlowSceneController.SavePath,true);EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));var view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));view.position=new Rect(20,20,1280,780);view.Show();view.Focus();
  EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
  since=EditorApplication.timeSinceStartup;EditorApplication.update-=Tick;EditorApplication.update+=Tick;
  Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Exception||k==LogType.Error)error=m;};EditorApplication.EnterPlaymode();
 }
 static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
 static void Next(int n){stage=n;since=EditorApplication.timeSinceStartup;}
 static bool Click(string caption){var c=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsSortMode.None).FirstOrDefault(x=>x.button!=null&&x.label!=null&&x.label.text==caption&&x.button.IsInteractable());if(c==null)return false;c.button.onClick.Invoke();clicks++;return true;}
 static void Set(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(o,v);
 static void Tick(){try{
  EditorApplication.QueuePlayerLoopUpdate();File.WriteAllText(R+"/faint-stage.txt",stage+" playing="+EditorApplication.isPlaying+" age="+(EditorApplication.timeSinceStartup-since)+" title="+UnityEngine.Object.FindAnyObjectByType<TitleScreenView>()?.IsMenuTransitioning);if(!EditorApplication.isPlaying){if(!EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.EnterPlaymode();return;}
  if(error!=null)throw new Exception(error);
  if(EditorApplication.timeSinceStartup-since>65)throw new Exception("UI stalled stage="+stage+" screen="+life?.CurrentScreen+" phase="+life?.LifeRunState?.ExplorationProgress?.Phase+" save="+life?.IsSaveBlocked+" feedback="+life?.Feedback);
  if(stage==0){var title=UnityEngine.Object.FindAnyObjectByType<TitleScreenView>();if(title==null)return;if(title.IsMenuTransitioning){if(EditorApplication.timeSinceStartup-since<5)return;Set(title,"waitingForEntrance",false);Set(title,"switchingMenu",false);Set(title,"flow",null);UnityEngine.Object.FindAnyObjectByType<TitleTextEntrance>()?.ShowImmediately();}
   var music=title.titlePanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Music").GetComponentInChildren<Text>();Need(music.text=="뮤직룸"&&music.color==Color.black,"Music caption differs");title.ShowQuitConfirmation();Next(1);return;}
  if(stage==1){var title=UnityEngine.Object.FindAnyObjectByType<TitleScreenView>();Need(title.IsQuitConfirmationOpen,"Quit not shown");foreach(var b in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Where(x=>x.name.StartsWith("종료 · "))){Need(b.targetGraphic.color.r>.89f&&b.targetGraphic.color.g>.89f,"Quit button not white");Need(b.GetComponentInChildren<Text>().color.r<.6f,"Quit caption not neutral");}ScreenCapture.CaptureScreenshot(R+"/faint-title.png");title.CancelQuit();FlowSession.Get().startFresh=false;UnityEngine.SceneManagement.SceneManager.LoadScene(FlowSceneController.ScenePath(GameFlowScreen.Life));Next(2);return;}
  var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();life=flow?.GetComponentInChildren<LifeSceneView>()?.ActiveLife;if(life==null||life.Plan==null||life.IsScreenTransitioning)return;
  Need(!life.IsSaveBlocked,"Save blocked");
  if(stage==2){Need(life.IsExplorationUnlocked,"Postbattle exploration unavailable");Need(life.OpenSchedule(),"Open schedule");
   for(int i=0;i<4;i++){Need(life.OpenSlotPicker(i),"Slot");Need(life.ChooseActivityKind(i==0?"EXPLORE":"REST_HOME"),"Kind");if(i==0)Need(life.PickActivityAndReturn(ExplorationSlotSession.ActivityId),"Pick explore");}
   Need(life.ExecuteSelectedPlan(),"Execute explore");Next(3);return;}
  if(stage==3){if(life.CurrentScreen!=PlanScreen.Exploration)return;
   if(life.LifeRunState.ExplorationProgress.EncounterPending||life.LifeRunState.ExplorationProgress.InCombat){Next(4);return;}
   if(life.IsManualPickupPopupOpen){life.DismissManualPickupPopup();return;}
   if(!life.CanMoveManualExploration)return;
   foreach(var k in UnityEngine.Object.FindObjectsByType<UDT3.ExplorationPreview.ExplorationDirectionKey>(FindObjectsSortMode.None)){var face=k.transform.Find("키캡").GetComponent<Image>();Need(face.color==Color.white,"Direction not white");}
   report.whiteControls=true;
   if(steps==0)ScreenCapture.CaptureScreenshot(R+"/faint-hud.png");
   if(life.MoveManualExploration(dx,dy)){steps++;dx=-dx;dy=-dy;}
   else {int old=dx;dx=-dy;dy=old;}
   if(life.IsManualExplorationReturnConfirmationOpen)life.ChooseManualExplorationReturn(false);
   return;}
  if(stage==4){var b=life.ExplorationCombatView;if(b==null)return;b.StepCombatMotion(20);
   if(b.ExplorationEncounterChoiceOpen){if(!choiceChecked&&b.DrawCount>0){Need(!b.LastPageLabels.Contains("결정"),"Stray decision label");report.choiceHasNoDecisionLabel=true;choiceChecked=true;ScreenCapture.CaptureScreenshot(R+"/faint-choice.png");}if(choiceChecked){Set(life.LifeRunState.ExplorationProgress,"marginTenths",10);Need(life.SaveLifeProgress("AUDIT_ONE_HP_FAINT_FIXTURE"),"One HP fixture save");Click("싸운다");}return;}
   if(b.ShowingOutcome){if(Click("계속하기")){battleDone=true;Next(5);}return;}
   if(b.IsCombatInputBlocked)return;
   if(b.ResultPending){b.AdvanceTurn();return;}
   if(b.ChooseAxis((UDT3.Core.CombatAxis)(((int)b.Session.CurrentAction.Axis+1)%3)))b.ConfirmReviewPrimary();return;}
  if(stage==5){if(life.LifeRunState.ExplorationProgress.InCombat)return;Need(battleDone,"No outcome click");Need(life.LifeRunState.ExplorationProgress.LastOutcome==UDT3.Runtime.CombatOutcome.Faint,"One HP battle did not faint");report.explorationBattleContinued=true;
   if(life.CurrentScreen==PlanScreen.Results){Next(6);return;}if(life.IsExplorationRecoveryPending){life.AdvanceExplorationRecovery();life.FinishExplorationRecovery();return;}
   // Complete the outing through its existing session API, without granting XP in the test.
   if(life.IsManualPickupPopupOpen){life.DismissManualPickupPopup();return;}
   if(!life.CanMoveManualExploration)return;
   foreach(var d in new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down})if(ManualExplorationSession.IsVillageReturnStep(life.LifeRunState,d.x,d.y)){life.MoveManualExploration(d.x,d.y);Need(life.ChooseManualExplorationReturn(true),"Return confirm");Next(6);return;}
   if(life.MoveManualExploration(dx,dy)){dx=-dx;dy=-dy;}return;}
  if(stage==6){if(life.CurrentScreen!=PlanScreen.Results||life.LastResultPanelRects.Count<2)return;
   Set(life,"growthAnimationStart",Time.realtimeSinceStartupAsDouble-100);Need(life.LastActivityMediaRect.width>0,"Missing new media");Need(Math.Abs(life.LastActivityMediaRect.width/life.LastActivityMediaRect.height-16f/9f)<.02,"Media not16:9");
   report.newResultLayout=true;ScreenCapture.CaptureScreenshot(R+"/faint-result.png");Next(7);return;}
  if(stage==7){if(!Click("다음"))return;Next(8);return;}
  if(stage==8){if(life.Settlement?.NextSlotIndex<2)return;Finish(true,"");}
 }catch(Exception e){Finish(false,e.ToString());}}
 static void Finish(bool ok,string why){SessionState.SetBool("UDT3.FeedbackUI.Active",false);EditorApplication.update-=Tick;report.status=ok?"PASS":"FAIL";report.failure=why;report.nativeClicks=clicks;report.steps=steps;File.WriteAllText(R+"/faint-regression.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(ok?0:1);}
 }
}
#endif
