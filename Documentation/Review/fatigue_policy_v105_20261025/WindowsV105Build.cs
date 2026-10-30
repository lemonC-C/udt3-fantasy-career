#if UNITY_EDITOR
using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;using UnityEngine;using UDT3.Core;using UDT3.Runtime;using UDT3.State;
public static class WindowsV105Build {
 const string Evidence="D:/unity/project/UDT3/Review/fatigue_policy_v105_20261025/";
 public static void Qa(){Build(false);}public static void Release(){Build(true);}
 static void AuditAndFixtures(){
  PlayerSettings.companyName="UDT3_AutomatedAudit";PlayerSettings.productName="C02ResponsibilityConfirm";
  UDT3.EditorTools.FatiguePolicyAudit.ExecuteCurrentPolicyRegression();
  var cat=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
  var data=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
  typeof(UDT3.EditorTools.LifeResourceAudit).GetMethod("AuditProductionData",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{cat});
  var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
  string source=File.ReadAllText("D:/Temp/UDT3FeedbackV102_20261025/checkpoints/quest_acknowledged.save.json");
  Directory.CreateDirectory(Evidence+"checkpoints");
  foreach(int fatigue in new[]{0,29,30,59,60,79,80,100}){
   if(!RunStateJsonSerializer.TryDeserialize(source,out var run))throw new Exception("base checkpoint");
   JsonUtility.FromJsonOverwrite("{\"fatigue\":"+fatigue+"}",run.PlayerState);
   ActivityGrowthInput Growth(string id){var a=cat.FindCard(id);return a==null?null:new ActivityGrowthInput(id,a.PrimaryStatId.Value,a.PrimaryXp);}
   var life=new HalfMonthXpProgression(calendar,run.PlayerState,cat.IsKnownActivity,Growth,StatXpOverflowPolicy.RequireDecision,data.CreatePolicy(),id=>data.Resolve(cat,id));
   run.MemoryState.SetGlobalTag(new StableId("TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"),true,out _);run.SetLifeProgress(life.CaptureState(),0,false);
   if(!RunStateJsonSerializer.TrySerialize(run,out string json,true)||!RunStateJsonSerializer.TryDeserialize(json,out _))throw new Exception("new policy fixture roundtrip");
   File.WriteAllText(Evidence+"checkpoints/tier"+fatigue+".save.json",json);
  }
  File.WriteAllText(Evidence+"logic_audit.txt","Current fatigue policy regression and production resource data checks PASS. Eight new-policy fixture roundtrips PASS.");
 }
 static void Build(bool release){try{
  if(!Application.isBatchMode||Path.GetFullPath(Application.dataPath).Replace((char)92,'/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone required");
  if(!release && !Environment.GetCommandLineArgs().Contains("-skipPolicyAudit"))AuditAndFixtures();PlayerSettings.companyName=release?"DefaultCompany":"UDT3_AutomatedAudit";PlayerSettings.productName=release?"UDT3_Demo_RC5":"UDT3_FeedbackV105QA";PlayerSettings.bundleVersion="0.1.0-demo.rc5";
  EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
  string output=release?"D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v105/UDT3Demo_RC5.exe":"D:/Temp/UDT3WindowsV105Build2/UDT3Demo.exe";
  if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Fresh build path required");
  var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
  var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
  File.WriteAllText(Evidence+(release?"release":"qa")+"_build_report.json",JsonUtility.ToJson(new Receipt{status=result.summary.result.ToString(),errors=result.summary.totalErrors,warnings=result.summary.totalWarnings,output=output},true));EditorApplication.Exit(result.summary.result==BuildResult.Succeeded?0:1);
 }catch(Exception ex){File.WriteAllText(Evidence+"build_failure.txt",ex.ToString());EditorApplication.Exit(1);}}
 [Serializable]class Receipt{public string status,output;public int errors,warnings;}
}
#endif
