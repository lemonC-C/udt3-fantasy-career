#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;
namespace UDT3.EditorTools {
 public static class CombatMatchingAxisAudit {
  static int checks;
  static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
  public static void Execute(){
   RoutineDialogueAudit.RequireIsolated();
   const string folder="D:/unity/project/UDT3/UDT3/Tools/CombatMatchingAxis_20261017/";
   try {
    MemoryCombatFourMenuRuleAudit.ExecuteAxisRules();
    typeof(MemoryCombatRuleAudit).GetMethod("FormulaMatrix",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,null);
    var d=MemoryCombatFourMenuRuleAudit.Fixture(1,new CombatVector(2,90,90),new CombatVector(3,1,7),30,30,CombatAxisComparison.SameSelectedAxis,CombatAxis.Insight);
    Check(MemoryCombatSession.TryCreate(d,out var s,out _),"Create regression");
    Check(s.TryDecide(0,CombatAxis.Execution,-1,out var hit,out _),"Decide regression");
    Check(hit.ResponseValue==2 && hit.EffectiveResponseValue==0 && hit.Difference==-1 && hit.ComposureLost==1 && hit.EnemyVigorLost==0,"Owner regression: Insight 1 versus Execution 2");
    var go=new GameObject("Matching-axis reaction audit");
    try {
     var ui=go.AddComponent<MemoryCombatPlayTest>();ui.ConfigureForAudit(d);ui.StepCombatMotion(5);
     Check(ui.ChooseAxis(CombatAxis.Execution)&&ui.CommitDecision(ui.Session,0),"UI wrong-axis decision");
     Check(ui.EnemyReaction==-1 && ui.Session.Composure==29 && ui.Session.EnemyVigor==30,"UI must select loss reaction");
     ui.StepCombatMotion(4);Check(ui.Session.TurnIndex==1,"Reaction did not advance");
    } finally {UnityEngine.Object.DestroyImmediate(go);}
    // Serialize/replay decisions in memory; never touch a player save.
    var state=JsonUtility.FromJson<RunCombatState>("{}");
    JsonUtility.FromJsonOverwrite("{\"schemaVersion\":1,\"blueprintId\":\"axis-audit\",\"playerName\":\"audit\",\"sourceHalfMonth\":0,\"awaitingAdvance\":true}",state);
    typeof(RunCombatState).GetField("definitionJson",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(state,JsonUtility.ToJson(d));
    state.Capture(s,false);
    var restored=JsonUtility.FromJson<RunCombatState>(JsonUtility.ToJson(state));
    Check(restored.TryReplay(out var replay)&&replay.Composure==29&&replay.EnemyVigor==30&&replay.LastReceipt.Difference==-1,"Wrong-axis replay");
    Check(RunState.CurrentSaveVersion==20,"SaveVersion drift");
    File.WriteAllText(folder+"RESULT.txt","PASS | Legacy formula matrix and four-menu exhaustive axis rules; all 3x3 axis pairs, 0/1/8 cards, both legacy policies; exact Owner regression; UI loss reaction/advance; memory-only save replay. Extra checks: "+checks);
    EditorApplication.Exit(0);
   } catch(Exception e){File.WriteAllText(folder+"RESULT.txt",e.ToString());Debug.LogException(e);EditorApplication.Exit(1);}
  }
 }
}
#endif
