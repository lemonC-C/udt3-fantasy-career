#if UNITY_EDITOR
using System;using System.IO;using System.Reflection;using System.Linq;using UnityEngine;using UnityEditor;using UDT3.Core;using UDT3.State;using UDT3.Runtime;using UDT3.DebugTools;
public static class DemoFeedbackV92Audit {
 static int checks;static void Need(bool ok,string what){checks++;if(!ok)throw new Exception(what);}
 static RunState Fresh()=>RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
 public static void Run(){
  checks=0;Need(DemoExperiencePolicy.Enabled&&!DemoExperiencePolicy.ExplorationAvailable,"Demo exploration must be closed");
  Need(DemoLifeTendency.Catalog.entries.Length==218,"Choice inventory count");
  foreach(var e in DemoLifeTendency.Catalog.entries){Need(!string.IsNullOrWhiteSpace(e.questionId)&&!string.IsNullOrWhiteSpace(e.choiceId),"Stable question/choice");Need(e.weight==(string.IsNullOrEmpty(e.side)?0:1),"Weak life weight");}
  var run=Fresh();Need(DemoLifeTendency.TypePreview(run)=="????","No made-up axes");
  var player=JsonUtility.ToJson(run.PlayerState);var style=JsonUtility.ToJson(run.StyleState);var jobs=JsonUtility.ToJson(run.JobEvidenceState);
  Need(DemoLifeTendency.Record(run,"DEMO_CHIEF_FIRST_1"),"Record weak game candidate");Need(DemoLifeTendency.TypePreview(run)=="?N??","V120 includes the approved weak N candidate once");
  Need(DemoLifeTendency.Record(run,"DEMO_CHIEF_SECOND_1"),"Record social preference");Need(DemoLifeTendency.TypePreview(run)=="EN??","One E observation");Need(!DemoLifeTendency.Record(run,"DEMO_CHIEF_SECOND_2"),"Question cannot be farmed/opposite overwritten");
  Need(player==JsonUtility.ToJson(run.PlayerState)&&style==JsonUtility.ToJson(run.StyleState)&&jobs==JsonUtility.ToJson(run.JobEvidenceState),"Life recording changes no player/core/style/job state");
  var resumed=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));Need(DemoLifeTendency.TypePreview(resumed)=="EN??","Evidence survives serialization");Need(!DemoLifeTendency.Record(resumed,"DEMO_CHIEF_SECOND_1"),"Resume duplicate rejected");
  var tie=Fresh();DemoLifeTendency.Record(tie,"DEMO_CHIEF_SECOND_2");DemoLifeTendency.Record(tie,"CH_COACHMAN_FIRST_VISIT_TALK");Need(DemoLifeTendency.TypePreview(tie)=="????","Tied EI stays unknown");
  run.StyleState.TryAddObservation(new StableId("TEST_J"),new StableId("EV_TEST"),new StableId("CHO_TEST"),new StableId("AXIS_JP"),new StableId("STYLE_J"),out _);
  run.JobEvidenceState.TryAddPrimarySelection(new StableId("TEST_JOB"),new StableId("EV_TEST"),new StableId("CHO_JOB"),new StableId("JOB_ARTISAN"),out _);
  Need(DemoLifeTendency.TypePreview(run)=="EN?J","Current Core evidence combined as one observation");Need(DemoLifeTendency.EndingPreview(run).Contains("EN?J")&&DemoLifeTendency.EndingPreview(run).Contains("제작자"),"Ending preview uses evidence");
  Need(!DemoLifeTendency.Record(run,"CHO_C01_V3_RESP_A"),"Core choices never recorded as life");
  var policy=DemoExperiencePolicy.Current;policy.demo=false;Need(DemoExperiencePolicy.ExplorationAvailable,"Full version gate independent");Need(!DemoLifeTendency.Record(run,"CH_HERBALIST_FIRST_VISIT_TALK"),"New demo scoring disabled in full mode");policy.demo=true;
  var go=new GameObject("Owned layout test");go.SetActive(false);var combat=go.AddComponent<MemoryCombatPlayTest>();var flags=BindingFlags.Instance|BindingFlags.NonPublic;var type=typeof(MemoryCombatPlayTest);
  foreach(var size in new[]{new Vector2(1280,720),new Vector2(1920,1080),new Vector2(1124,632)}){
   type.GetField("size",flags).SetValue(combat,size);type.GetField("combatGuideStep",flags).SetValue(combat,0);var rects=(System.Collections.Generic.List<Rect>)type.GetMethod("GuideTargets",flags).Invoke(combat,null);var status=(Rect)type.GetProperty("BattlePlayerStatus",flags).GetValue(combat);Need(rects.Count==2&&rects[1]==status,"Player guide matches status, not confirm button");Need(Mathf.Abs(status.yMax-(size.y-52))<.01f,"Bottom status alignment");
   type.GetField("combatGuideStep",flags).SetValue(combat,3);rects=(System.Collections.Generic.List<Rect>)type.GetMethod("GuideTargets",flags).Invoke(combat,null);var card=(Rect)type.GetMethod("BattleAxisRect",flags).Invoke(combat,new object[]{3});Need(rects[0]==card,"Card guide uses actual card geometry");
  }UnityEngine.Object.DestroyImmediate(go);
  string fixture="N:/개인/0게임개발/UDT3/output/windows_exploration_v90_20261024/03_entry.save.json";var moving=JsonUtility.FromJson<RunState>(File.ReadAllText(fixture));string raw=JsonUtility.ToJson(moving.ExplorationProgress).Replace("\"marginTenths\":110","\"marginTenths\":0");JsonUtility.FromJsonOverwrite(raw,moving.ExplorationProgress);double hours=moving.ExplorationProgress.ElapsedHours;int camps=moving.ExplorationProgress.CampCount;Need(!ManualExplorationSession.Move(moving,1,0,out _),"Zero margin cannot auto-walk/camp");Need(hours==moving.ExplorationProgress.ElapsedHours&&camps==moving.ExplorationProgress.CampCount,"Zero movement spends no time/camp");Need(ExplorationSlotSession.Camp(moving,out _),"Explicit rest remains available at zero");Need(moving.ExplorationProgress.ElapsedHours==hours+6,"Explicit rest spends six hours");
  File.WriteAllText("N:/개인/0게임개발/UDT3/output/demo_feedback_v92_20261024/logic_audit.json",JsonUtility.ToJson(new Receipt{pass=true,checks=checks},true));
 }
 [Serializable]class Receipt{public bool pass;public int checks;}
}
#endif
