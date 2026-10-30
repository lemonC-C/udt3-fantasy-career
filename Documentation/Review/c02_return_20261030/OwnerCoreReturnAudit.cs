#if UNITY_EDITOR
using System;using System.IO;using System.Linq;using System.Reflection;
using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
using UDT3.UI;using UDT3.Runtime;using UDT3.DebugTools;
namespace UDT3.EditorTools {
 [InitializeOnLoad] public static class OwnerCoreReturnAudit {
 const string R="D:/unity/project/UDT3/Review/c02_return_20261030";static double started;static int half=7,clicks;static bool shot;
 static OwnerCoreReturnAudit(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"UDT3.EditorTools.OwnerCoreReturnAudit.Execute")>=0){started=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}}
 public static void Execute(){if(Application.companyName!="UDT3_AutomatedAudit")throw new Exception("Isolated clone required");SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);File.Copy(FlowSceneController.SavePath,R+"/prior-owned-save.json",true);File.Copy(R+"/owner-readonly-fixture.json",FlowSceneController.SavePath,true);EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));var v=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));v.position=new Rect(20,20,1280,780);v.Show();v.Focus();EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;started=EditorApplication.timeSinceStartup;EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
 static object Get(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(o);
 static void Tick(){try{EditorApplication.QueuePlayerLoopUpdate();if(!EditorApplication.isPlaying)return;var f=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();var l=f?.ActiveLife;if(l==null||l.LifeRunState==null)return;if(half<0)half=l.HalfMonthOffset;
 string status="half="+l.HalfMonthOffset+" screen="+l.CurrentScreen+" enabled="+l.enabled+" save="+l.IsSaveBlocked+" transition="+l.IsScreenTransitioning+" local="+l.IsLocalPresentationBusy+" modal="+l.IsDemoModalOpen+" review="+l.IsResultReviewComplete+" canCalendar="+l.CoreHost?.CanAdvanceCalendar+" schedule="+l.CoreHost?.PendingSchedule.Status+" coreActive="+l.CoreHost?.IsCoreActive+" locked="+Get(l,"suspendedForCore")+" trust="+Get(l,"afterTrustNotices")+" opacity="+l.PresentedScreenOpacity+" feedback="+l.Feedback;
 File.WriteAllText(R+"/owner-return-state.txt",status);
 if(l.HalfMonthOffset>half){if(l.IsScreenTransitioning)return;if(l.CurrentScreen==PlanScreen.Calendar){if(clicks!=1)throw new Exception("Unexpected clicks");Finish(true,status);return;}if(clicks==0)foreach(var b in UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsSortMode.None))if(b.button!=null&&b.button.IsInteractable()&&b.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t=>t.text=="스케줄")){b.button.onClick.Invoke();clicks++;break;}return;}
 if(!shot&&EditorApplication.timeSinceStartup-started>12){shot=true;ScreenCapture.CaptureScreenshot(R+"/owner-return-before.png");}
 if(EditorApplication.timeSinceStartup-started>35)Finish(false,status);
 }catch(Exception e){Finish(false,e.ToString());}}
 static void Finish(bool ok,string state){EditorApplication.update-=Tick;File.WriteAllText(R+"/owner-return-result.json",JsonUtility.ToJson(new Result{status=ok?"PASS":"FAIL",detail=state,nativeClicks=clicks},true));EditorApplication.Exit(ok?0:1);}
 [Serializable]class Result{public string status,detail;public int nativeClicks;}
 }
}
#endif
