#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UDT3.UI;
using UDT3.Core;
using UDT3.State;
using UDT3.Runtime;
namespace UDT3.EditorTools
{
    // This harness is copied only into a disposable project, never production Assets.
    public static class C05FullPackAudit
    {
        static int checks, resumes, checkpoints;
        static string firstError, root;
        [Serializable] public class Row { public string eventId, branch, side, result; public int targetDepth; public List<string> visited=new List<string>(); }
        [Serializable] public class Report { public string status="PASS"; public int checks,resumes,checkpoints,saveVersion=16; public bool productionImported=false, bonusPolicyActivated=false; public List<Row> routes=new List<Row>(); }
        static void Require(bool value,string reason) { checks++; if(!value || firstError!=null) throw new Exception(reason+" | "+firstError); }
        static void Capture(string message,string trace,LogType type) { if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert) firstError=firstError??message; }
        public static void Execute()
        {
            Require(Application.isBatchMode && Application.companyName=="UDT3_C05_Audit" && Application.productName=="C05FullPack", "Isolated identity required");
            root=Path.GetFullPath("Tools/C05CanonAssembly_20261007/evidence");Directory.CreateDirectory(root);
            Application.logMessageReceived+=Capture;
            var report=new Report();
            try
            {
                var ordinary=Load("Tools/C05CanonAssembly_20261007/c05-default-candidate.json");
                var bonus=Load("Tools/C05CanonAssembly_20261007/c05-bonus-audit-candidate.json");
                Require(ordinary.ResponsibilityChoiceSets[0].Options.Count==4 && bonus.ResponsibilityChoiceSets[0].Options.Count==5,"Final4 preservation");
                foreach(var definition in new[]{ordinary,bonus})foreach(var gate in definition.StatGates)
                    Require(definition.PresentationTexts.Any(x=>x.SourceId.Value==gate.LockedNextNodeId.Value && !string.IsNullOrWhiteSpace(x.Text)),"Approved decline button text");
                foreach(var definition in new[]{ordinary,bonus})
                {
                    foreach(var option in definition.ResponsibilityChoiceSets[0].Options)
                    {
                        if(definition==bonus && option.BranchId!="GUARDIAN_BONUS")continue;
                        int max=option.BranchId=="TRADER"?2:option.BranchId=="PROPHET"?1:0;
                        for(int side=0;side<2;side++)for(int depth=0;depth<=max;depth++)
                            report.routes.Add(Run(definition,option.BranchId,side,depth,100));
                    }
                }
                Require(report.routes.Count==16,"Sixteen canonical C05 routes");
                foreach(var definition in new[]{ordinary,bonus})
                {
                    var state=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value);
                    var uiRunner=Bind(definition,state,false);
                    var view=uiRunner.gameObject.AddComponent<CorePresentationView>();
                    view.BindRunner(uiRunner,AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset"));
                    Require(view.CurrentLineCount==6 && view.CurrentText!="","Existing UI source lines and typography");
                    var control=uiRunner.gameObject.AddComponent<CoreCandidateRehearsalStatus>();control.View=view;
                    Require(control!=null,"Editor preview component attachment");
                    UnityEngine.Object.DestroyImmediate(uiRunner.gameObject);
                }
                // Boundary values and voluntary skip at high stat are separate from route totals.
                foreach(int value in new[]{29,30,41,42})for(int side=0;side<2;side++)
                {
                    Run(ordinary,"TRADER",side,value>=42?2:value>=30?1:0,value);
                    Run(ordinary,"PROPHET",side,value>=30?1:0,value);
                }
                // C01/C02 current source data traversed through the same unmodified runner.
                foreach(string path in new[]{"Tools/CoreC01Phase7_20261006/c01-phase7-candidate.json","Tools/CoreC02Phase7_20261006/c02-phase7-candidate.json"})
                {
                    var definition=Load(path);
                    foreach(var option in definition.ResponsibilityChoiceSets[0].Options)
                        for(int side=0;side<2;side++)for(int depth=0;depth<3;depth++)Run(definition,option.BranchId,side,depth,100);
                    UnityEngine.Object.DestroyImmediate(definition);
                }
                UnityEngine.Object.DestroyImmediate(ordinary);UnityEngine.Object.DestroyImmediate(bonus);
                report.checks=checks;report.resumes=resumes;report.checkpoints=checkpoints;
                File.WriteAllText(Path.Combine(root,"runtime-report.json"),JsonUtility.ToJson(report,true));
                Debug.Log("[UDT3] C05 FULL PACK RUNTIME AUDIT PASS | Routes: 16 | Checks: "+checks+" | Resumes: "+resumes);
            }
            finally {Application.logMessageReceived-=Capture;}
        }
        static CoreEventDefinition Load(string path)
        {
            var definition=ScriptableObject.CreateInstance<CoreEventDefinition>();
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path),definition);
            Require(definition.EventId.Value!="" && definition.Nodes.Count>0,"Definition identity");return definition;
        }
        static string Json(RunState state) {Require(RunStateJsonSerializer.TrySerialize(state,out string json),"Serialize");return json;}
        static bool Write(RunState state,string reason)
        {File.WriteAllText(Path.Combine(root,"owned-checkpoint.json"),Json(state));checkpoints++;return true;}
        static CoreEventRunner Bind(CoreEventDefinition definition,RunState state,bool resume)
        {
            var go=new GameObject("Owned C05 audit");go.SetActive(false);
            var runner=go.AddComponent<CoreEventRunner>();
            Require(runner.TryInitializeOwnedSession(definition,state,resume,Write,out string reason),"Bind: "+reason);return runner;
        }
        static Row Run(CoreEventDefinition definition,string branch,int side,int targetDepth,int value)
        {
            var state=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value);
            foreach(var gate in definition.StatGates)Require(state.PlayerState.SetStatValueForDebug(gate.StatId.Value,value),"Existing stat binding");
            var runner=Bind(definition,state,false);bool basic=false;int selected=0;string style="";
            var row=new Row{eventId=definition.EventId.Value,branch=branch,side=side.ToString(),targetDepth=targetDepth};
            try
            {
                for(int step=0;step<100;step++)
                {
                    var node=definition.FindNode(state.CurrentNodeId.Value);Require(node!=null,"Node reference");row.visited.Add(node.NodeId.Value);
                    string before=Json(state);File.WriteAllText(Path.Combine(root,"node-snapshot.json"),before);
                    Require(RunStateJsonSerializer.TryDeserialize(File.ReadAllText(Path.Combine(root,"node-snapshot.json")),out var restored),"Deserialize");
                    UnityEngine.Object.DestroyImmediate(runner.gameObject);runner=Bind(definition,restored,true);state=runner.RunState;resumes++;
                    Require(Json(state)==before,"Resume changed state or reapplied operations");
                    runner.DebugReapplyCurrentNodeOperations();Require(Json(state)==before,"Operation receipt not idempotent");
                    if(node.NodeType.Value=="COMPLETE")
                    {
                        var record=state.MemoryState.FindEventMemoryRecord(definition.EventId.Value);
                        Require(record!=null && state.EventStates.IsCompleted(definition.EventId.Value),"Completion record");
                        Require(state.JobEvidenceState.PrimarySelections.Count(x=>x.EventId.Value==definition.EventId.Value)==1,"Exactly one job");
                        Require(state.StyleState.Observations.Count(x=>x.EventId.Value==definition.EventId.Value)==1,"Exactly one style");
                        if(definition.EventId.Value=="EV_CORE_C05")
                        {
                            Require(record.StoryRevealIds.Count==1 && record.StoryRevealIds[0].Value=="REVEAL_C05_CURRENT_ERASURE_CONFIRMED","Common reveal once");
                            Require(record.PrimaryJobId.Value=="JOB_"+(branch=="GUARDIAN_BONUS"?"GUARDIAN":branch),"Selected job saved");
                            string depth=selected==2?"DEEP":selected==1?"BASIC":"BASE";
                            string expected="RES_C05_"+(branch=="GUARDIAN_BONUS"?"GUARDIAN_BONUS":branch)+"_"+depth;
                            Require(record.ResultStateId.Value==expected,"Result depth mismatch");
                        }
                        row.result=record.ResultStateId.Value;return row;
                    }
                    if(node.NodeType.Value=="RESPONSIBILITY_CHOICE")Require(runner.SelectResponsibilityBranch(branch),"Responsibility confirm");
                    else if(node.NodeType.Value=="STYLE_CHOICE")
                    {var set=definition.FindStyleChoiceSet(node.ChoiceSetId.Value);style=(side==0?set.OptionLeft:set.OptionRight).ChoiceId.Value;Require(runner.SelectStyleOption(side==0),"Style confirm");}
                    else if(node.NodeType.Value.StartsWith("STAT_GATE_"))
                    {
                        var gate=definition.FindStatGate(node.ConditionRoutes[0].Value);int depth=gate.Stage.Value=="DEEP"?2:1;
                        bool take=targetDepth>=depth && value>=gate.RequiredValue;
                        if(take){Require(depth==1||basic,"Deep without actual Basic");Require(runner.TakeCurrentStatGateOption(),"Take gate");selected=depth;}
                        else Require(runner.ContinueCurrentStatGate(),"Skip gate");
                    }
                    else {if(node.NodeType.Value=="STAT_ACTION_BASIC")basic=true;Require(runner.AdvanceToNextNode(),"Advance");}
                    state=runner.RunState;
                    Require(state.JobEvidenceState.PrimarySelections.Count(x=>x.EventId.Value==definition.EventId.Value)<=1,"Duplicate job before complete");
                    Require(state.StyleState.Observations.Count(x=>x.EventId.Value==definition.EventId.Value)<=1,"Duplicate style before complete");
                }
                throw new Exception("Traversal did not complete");
            }
            finally {if(runner!=null)UnityEngine.Object.DestroyImmediate(runner.gameObject);}
        }
    }
}
#endif
