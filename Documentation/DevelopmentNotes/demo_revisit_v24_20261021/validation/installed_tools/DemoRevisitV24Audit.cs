#if UNITY_EDITOR
using System;using System.IO;using System.Reflection;using System.Collections.Generic;using System.Security.Cryptography;
using UnityEngine;using UnityEditor;using UDT3.Core;using UDT3.State;using UDT3.Runtime;using UDT3.DebugTools;
namespace UDT3.EditorTools {
public static class DemoRevisitV24Audit {
 const string Product="DemoRevisitV2420261021", Input="N:/개인/0게임개발/UDT3/output/demo_revisit_v24_20261021";
 static readonly BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static ActivityPlanCatalog catalog;static LifeResourceDefinition resources;static List<RoutineDialogueDefinition> defs;static string evidence;static int count,disks;
 static List<Result> cases=new List<Result>();public static string LastReportPath{get;private set;}
 [Serializable]class Result{public string name,error;public bool passed;public int assertions;}
 [Serializable]class Report{public string status,scope,evidencePath;public int assertions,diskCheckpoints,failed,passed;public bool rendered,pointer,userSaveAccess;public Result[] cases;}
 [Serializable]class Oracle{public Item[] entries;}[Serializable]class Item{public string resource,hash,sceneId;}
 class Host:IDisposable{public GameObject go;public HalfMonthPlanPlayTest ui;public void Dispose(){UnityEngine.Object.DestroyImmediate(go);}}
 static void Check(bool v,string m){count++;if(!v)throw new Exception(m);}
 static object Get(object o,string n)=>o.GetType().GetField(n,F).GetValue(o);
 static void Set(object o,string n,object v)=>o.GetType().GetField(n,F).SetValue(o,v);
 static object Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n,F).Invoke(o,a);
 static string Hash(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
 static string Json(RunState r){Check(r.TryUpgradeLegacyVersion(),"Invalid run envelope");Check(RunStateJsonSerializer.TrySerialize(r,out var j),"Serialize failed");return j;}
 static RunState Copy(RunState r){var j=Json(r);Check(RunStateJsonSerializer.TryDeserialize(j,out var x)&&x.TryUpgradeLegacyVersion(),"Copy failed");Check(Json(x)==j,"Copy changed state");return x;}
 static bool Valid(string j)=>RunStateJsonSerializer.TryDeserialize(j,out var x)&&x.TryUpgradeLegacyVersion();
 static void Case(string n,Action f){int before=count;var c=new Result{name=n};try{f();c.passed=true;}catch(Exception e){while(e is TargetInvocationException&&e.InnerException!=null)e=e.InnerException;c.error=e.ToString();Debug.LogError("[V24 CASE FAIL] "+n+" "+e);}c.assertions=count-before;cases.Add(c);}
 public static bool Run(){
  if(!Application.isBatchMode||Application.isPlaying||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!=Product||Application.dataPath.Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned QA clone only");
  evidence=Path.Combine(Application.persistentDataPath,"V24",Guid.NewGuid().ToString("N").Substring(0,8));Check(!Directory.Exists(evidence),"Refuse existing QA output");Directory.CreateDirectory(evidence);
  catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");Check(catalog!=null&&resources!=null,"Actual assets missing");
  defs=new List<RoutineDialogueDefinition>();foreach(var t in Resources.LoadAll<TextAsset>("RoutineDialogues"))defs.Add(RoutineDialogueDefinition.FromJson(t.text));foreach(var e in RoutineDialogueProductionCatalog.Entries)defs.Add(RoutineDialogueDefinition.FromJson(Resources.Load<TextAsset>(e.Resource).text));
  Case("catalog_original_text_and_default_test_loaders",Source);
  foreach(var e in RoutineDialogueProductionCatalog.Entries)if(e.VisitOrdinal==1){var entry=e;Case("npc_three_branches_two_visit_layers_"+e.NpcId,()=>Npc(entry));}
  Case("gaius_existing_ordinary_host_unchanged",Gaius);
  Case("legacy_source1_and_new_source2_scope_and_invalid_provenance",Provenance);
  int failed=0;foreach(var c in cases)if(!c.passed)failed++;
  var report=new Report{status=failed==0?"PASS":"FAIL",scope="Actual compiled domain and inactive host API. 12 NPCs x three original choice branches, actual first completion, first/second visit, disk cursors, third greeting, next-half repeat. Not natural gameplay or rendered/pointer verification. Source1 v23 Baruch frozen; source2 other explicit entries only.",assertions=count,diskCheckpoints=disks,failed=failed,passed=cases.Count-failed,cases=cases.ToArray(),evidencePath=evidence,rendered=false,pointer=false,userSaveAccess=false};
  LastReportPath=Path.Combine(evidence,"report.json");File.WriteAllText(LastReportPath,JsonUtility.ToJson(report,true));Debug.Log("[V24 AUDIT] "+report.status+" "+LastReportPath+" Assertions:"+count);return failed==0;
 }
 static HalfMonthXpProgression NewLife(RunState r)=>new HalfMonthXpProgression(new LifeCalendar(3,5,4),r.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),r.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
 static HalfMonthXpProgression Restore(RunState r){Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),r.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),r.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,r.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out var life,out var reason,LifeResourceCheckpoint.AllowsCoreResourceChanges(r,r.LifeProgress)),"Life restore "+reason);return life;}
 static void Plan(RunState r,HalfMonthXpProgression life,string visit,bool repeat){var ids=new[]{visit,repeat?visit:"ACT_REST_HOME",repeat?visit:"ACT_REST_HOME","ACT_REST_HOME"};for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,ids[i],out _),"Plan slot");Check(life.TryConfirmPlan(out _),"Confirm");r.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
 static void Apply(RunState r,HalfMonthXpProgression life,int slot){Check(life.TryApplySlot(life.Plan,slot,out _,out var reason),"Apply "+reason);r.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
 static RoutineDialogueDefinition First(string npc)=>defs.Find(d=>d.NpcId==npc&&!d.Repeatable);
 static RunState Fresh(string npc,bool targetApplied=true,bool firstComplete=true){
  var r=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Check(r.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Current profile");r.PlayerState.SetPlayerName("재방문검수");var f=First(npc);Check(f!=null,"First definition");var life=NewLife(r);Plan(r,life,f.ActivityId,false);Apply(r,life,0);
  if(!firstComplete)return r;
  Check(RoutineDialogueSession.TryBegin(f,r,0,0,f.ActivityId,true,true,true,out var session,out var reason),"First begin "+reason);Finish(session,0);Ack(r);r.RoutineDialogue.ClearCompletedActive();
  for(int i=1;i<4;i++)Apply(r,life,i);Check(life.TryStartNextPlan(life.Plan,out _),"Next half");r.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);Plan(r,life,f.ActivityId,true);if(targetApplied)Apply(r,life,0);return r;
 }
 static RoutineVisitFacts Facts(RunState r,string activity,int slot){Check(RoutineVisitFacts.TryCapture(r,new LifeCalendar(3,5,4),catalog,activity,slot,out var facts,out var reason),"Facts "+reason);return facts;}
 static bool Select(RunState r,string activity,int slot,out RoutineDialogueDefinition d,out RoutineDialogueSituation s)=>RoutineDialogueAutoSelector.TrySelectProductionRevisit(defs,r,r.HalfMonthIndex,slot,Facts(r,activity,slot),true,out d,out s,out _);
 static RoutineDialogueSession Begin(RunState r,string activity,int slot,out RoutineDialogueDefinition d){Check(Select(r,activity,slot,out d,out var s),"Production selection");Check(RoutineDialogueSession.TryBeginWithSituation(d,r,r.HalfMonthIndex,slot,activity,true,true,true,s,out var session,out var reason),"Begin "+reason);return session;}
 static void Advance(RoutineDialogueSession s)=>Check(s.TryAdvance(s.Progress.NodeId,s.Progress.LineIndex,out _),"Advance cursor");
 static void Finish(RoutineDialogueSession s,int branch){int n=1000;while(!s.CanComplete&&--n>0){if(s.CurrentNode.Kind=="Choice")Check(s.TryChoose(s.Progress.NodeId,s.Choices[branch].ChoiceId,out _),"Choose");else Advance(s);}Check(n>0,"Cycle");Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out var changed,out _)&&changed,"Complete");}
 static void Ack(RunState r){int n=100;while(r.TrustQuests.NextPendingAffinityGain!=null&&--n>0)Check(TrustQuestService.TryAcknowledgeAffinity(r,r.TrustQuests.NextPendingAffinityGain.ReceiptId,out _),"ACK");Check(n>0,"ACK cycle");}
 static RoutineDialogueSession Disk(ref RunState r,RoutineDialogueDefinition d,int slot){string before=Json(r),p=Path.Combine(evidence,"s"+(++disks).ToString("D4")+".json");Check(!File.Exists(p)&&RunStateFileStore.TrySave(r,p,out _),"Disk save");Check(RunStateFileStore.TryLoad(p,out var loaded,out _),"Disk load");Check(Json(loaded)==before,"Disk changed state");r=loaded;Check(RoutineDialogueSession.TryRestore(d,r,r.HalfMonthIndex,slot,d.ActivityId,true,out var session,out var reason),"Restore cursor "+reason);return session;}
 static Host Bind(RunState r){var go=new GameObject("@owned/v24");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();go.AddComponent<LifeCorePlayTest>();Set(ui,"catalog",catalog);Set(ui,"resourceDefinition",resources);Set(ui,"configuredResources",resources.CreatePolicy());Set(ui,"progression",Restore(r));Set(ui,"lifeRunState",r);Set(ui,"persistLifeProgress",true);Set(ui,"requireChiefOnboarding",false);Set(ui,"currentScreen",PlanScreen.Results);Set(ui,"lifeSaveFileName","v24_"+Guid.NewGuid().ToString("N").Substring(0,8)+".json");return new Host{go=go,ui=ui};}
 static void Source(){
  Check(defs.Count==41&&RoutineDialogueProductionCatalog.Entries.Count==24,"Expected17+24 definitions");var oracle=JsonUtility.FromJson<Oracle>(File.ReadAllText(Path.Combine(Input,"scope_catalog.json")));Check(oracle.entries.Length==24,"Oracle count");foreach(var e in oracle.entries){string p=Path.Combine(Application.dataPath,"_UDT3/Resources/"+e.resource+".json");Check(Hash(File.ReadAllBytes(p))==e.hash,"Manuscript modified "+e.sceneId);}
  Check(!RoutineDialogueProductionCatalog.ContainsScene("DLG_HUNTER_STAGE0_ROUTINE_A",1),"Rain-only scene promoted");
  using(var h=Bind(Fresh("NPC_SCRIBE",false))){Call(h.ui,"LoadRoutineDefinitions");var loaded=(List<RoutineDialogueDefinition>)Get(h.ui,"routineDefinitions");Check(loaded.Count==41,"Host catalog count");}
  using(var h=Bind(Fresh("NPC_SCRIBE",false))){Set(h.ui,"enableRoutineSituationTest",true);Set(h.ui,"enableNpc13SituationTest",true);Call(h.ui,"LoadRoutineDefinitions");var ids=new HashSet<string>();foreach(var d in (List<RoutineDialogueDefinition>)Get(h.ui,"routineDefinitions"))Check(ids.Add(d.SceneId),"Resource duplicate");Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue==null&&h.ui.IsAwaitingRoutineSituation,"Explicit test selector preempted");}
 }
 static void ReadComplete(ref RunState r,RoutineDialogueSession s,RoutineDialogueDefinition d,int slot,int branch){
  int before=r.RelationStates.GetFamiliarityOrDefault(d.NpcId),guard=1000;string chosen="";s=Disk(ref r,d,slot);
  while(!s.CanComplete&&--guard>0){if(s.CurrentNode.Kind=="Choice"){Check(s.Choices.Count==3&&!s.TryAdvance(s.Progress.NodeId,s.Progress.LineIndex,out _),"Choice auto-advance");chosen=s.Choices[branch].ChoiceId;Check(s.TryChoose(s.Progress.NodeId,chosen,out _),"Branch");}else Advance(s);s=Disk(ref r,d,slot);}
  Check(guard>0&&r.RelationStates.GetFamiliarityOrDefault(d.NpcId)==before,"Early reward");Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out var changed,out _)&&changed,"Actual completion");Check(r.RelationStates.GetFamiliarityOrDefault(d.NpcId)==before+4,"Scheduled affinity4");string once=Json(r);Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out changed,out _)&&!changed&&Json(r)==once,"Duplicate reward");s=Disk(ref r,d,slot);Check(s.IsComplete&&(d.ChoiceFree?string.IsNullOrEmpty(s.Progress.ChoiceId):s.Progress.ChoiceId==chosen),"Completed branch lost");Check(r.TrustQuests.NextPendingAffinityGain!=null,"Missing affinity toast receipt");Ack(r);s=Disk(ref r,d,slot);Check(r.TrustQuests.NextPendingAffinityGain==null&&s.IsComplete,"ACK lost");
 }
 static void Npc(RoutineDialogueProductionCatalog.Entry e){
  var early=Fresh(e.NpcId,true,false);Check(!Select(early,e.ActivityId,0,out _,out _),"Revisit before actual first completion");
  for(int branch=0;branch<3;branch++){
   var r=Fresh(e.NpcId);var facts=Facts(r,e.ActivityId,0);Check(facts.NpcPresent==null&&facts.NpcNotUrgent==null&&facts.WeatherMatchesScene==null,"Fabricated world facts");
   var wrong=Copy(r);wrong.RelationStates.GetOrCreate(e.NpcId).SetStageForDebug(1);Check(!RoutineDialogueAutoSelector.TrySelectProductionRevisit(defs,wrong,wrong.HalfMonthIndex,0,facts,true,out _,out _,out _),"Stage1 accepted");
   var absent=Copy(r);Check(VisitOutcomeRecorder.TryRecordAbsence(absent,catalog,e.ActivityId,0,"",true,out _),"Absence fixture");Check(!RoutineDialogueAutoSelector.TrySelectProductionRevisit(defs,absent,absent.HalfMonthIndex,0,facts,true,out _,out _,out _),"Absence ignored");
   var s=Begin(r,e.ActivityId,0,out var d);Check(d.SceneId==e.SceneId&&!d.ChoiceFree,"Wrong first vignette");ReadComplete(ref r,s,d,0,branch);
   r.RoutineDialogue.ClearCompletedActive();var life=Restore(r);Apply(r,life,1);s=Begin(r,e.ActivityId,1,out d);Check(d.SceneId=="DLG_"+e.NpcId.Substring(4)+"_MICRO_01"&&d.ChoiceFree&&s.Choices.Count==0,"Wrong second visit layer");ReadComplete(ref r,s,d,1,0);
   r.RoutineDialogue.ClearCompletedActive();life=Restore(r);Apply(r,life,2);Check(!Select(r,e.ActivityId,2,out _,out _),"Third visit starts a first/second scene");Apply(r,life,3);Check(life.TryStartNextPlan(life.Plan,out _),"Repeat plan");r.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);Plan(r,life,e.ActivityId,true);Apply(r,life,0);s=Begin(r,e.ActivityId,0,out d);Check(d.SceneId==e.SceneId,"Next half did not repeat legitimate first scene");Finish(s,branch);
  }
  // Same-half first meeting then the second-visit micro: no invented prior conversation.
  var same=Fresh(e.NpcId,true,false);var slife=Restore(same);var first=First(e.NpcId);Check(RoutineDialogueSession.TryBegin(first,same,0,0,e.ActivityId,true,true,true,out var fs,out _),"Same-half first");Finish(fs,0);Ack(same);same.RoutineDialogue.ClearCompletedActive();
  // The initial fixture reserved rest in slot1. Use a separately confirmed all-visit plan for this case.
  var direct=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Check(direct.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Direct profile");direct.PlayerState.SetPlayerName("재방문검수");var dl=NewLife(direct);Plan(direct,dl,e.ActivityId,true);Apply(direct,dl,0);Check(RoutineDialogueSession.TryBegin(first,direct,0,0,e.ActivityId,true,true,true,out fs,out _),"Direct first");Finish(fs,0);Ack(direct);direct.RoutineDialogue.ClearCompletedActive();Apply(direct,dl,1);var micro=Begin(direct,e.ActivityId,1,out var md);Check(md.ChoiceFree,"First then micro missing");Finish(micro,0);
  using(var h=Bind(Fresh(e.NpcId,false))){Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue?.Definition.SceneId==e.SceneId,"Host first production selection");Finish(h.ui.RoutineDialogue,0);Ack(h.ui.LifeRunState);Check(h.ui.SaveLifeProgress("V24_FIRST_ACK")&&h.ui.ApplySlotXp(1)&&h.ui.RoutineDialogue?.Definition.ChoiceFree==true,"Host second visit selection");Finish(h.ui.RoutineDialogue,0);Ack(h.ui.LifeRunState);Check(h.ui.SaveLifeProgress("V24_SECOND_ACK")&&h.ui.ApplySlotXp(2)&&h.ui.RoutineDialogue==null&&h.ui.VisitGreeting!=null,"Host third greeting");}
 }
 static void Gaius(){using(var h=Bind(Fresh("NPC_COACHMAN",false))){Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue!=null&&h.ui.RoutineDialogue.Definition.OrdinaryRevisit&&h.ui.RoutineDialogue.Definition.ChoiceFree,"Existing Gaius ordinary lost");}}
 static void Provenance(){
  foreach(var entry in RoutineDialogueProductionCatalog.Entries)if(entry.VisitOrdinal==1){var r=Fresh(entry.NpcId);Begin(r,entry.ActivityId,0,out var d);string payload=JsonUtility.ToJson(r.RoutineDialogue.Active.Situation);int expected=d.SceneId==RoutineDialogueProductionCatalog.LegacyScene?1:2;Check(payload.Contains("\"selectionSource\":"+expected)&&payload.Contains("\"explicitlySelectedForTest\":false"),"Wrong provenance");string j=Json(r);Check(!Valid(j.Replace(payload,payload.Replace("\"selectionSource\":"+expected,"\"selectionSource\":3"))),"Unknown source3 accepted");Check(!Valid(j.Replace(payload,payload.Replace("\"explicitlySelectedForTest\":false","\"explicitlySelectedForTest\":true"))),"Test flag confused with production");Check(!Valid(j.Replace(payload,payload.Replace("\"selectionSource\":"+expected,"\"selectionSource\":"+(expected==1?2:1)))),"v23 narrow source1 widened");}
 }
}
}
#endif
