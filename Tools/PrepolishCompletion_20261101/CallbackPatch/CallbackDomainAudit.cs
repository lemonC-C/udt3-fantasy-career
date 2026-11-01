#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Owned in-memory module fixtures; does not claim 96 naturally reachable scenes or a full playthrough.</summary>
    public static class CallbackDomainAudit
    {
        const string Output="D:/unity/project/UDT3/Review/prepolish_completion_20261101/callback-domain-audit.json";
        [Serializable] sealed class Report
        {
            public string status="RUNNING",failure,scope="Actual callback commands over real paid-visit/first-dialogue completion, with synthetic completed-Core witness histories.";
            public int assertions,currentCoreRoutes,c03Roles,resumes,rawRejections;
            public bool ownerSaveRead=false,physicalUiInputExecuted=false;
            public int sourceEntries=96,automaticWitnessEntries=8,contextGatedEntries=88;
        }
        static Report report;static ActivityPlanCatalog activities;
        static void Need(bool ok,string reason){report.assertions++;if(!ok)throw new InvalidOperationException(reason);}
        public static void Execute(){int exit=1;try{Run();exit=0;}finally{EditorApplication.Exit(exit);}}
        public static int Run()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||
                !Application.dataPath.Replace('\\','/').Equals("D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Owned batch audit clone required.");
            report=new Report();
            try
            {
                activities=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var d=CallbackCatalog.Load();d.Validate();
                foreach(var callback in d.callbacks.Where(c=>c.automaticCurrentCoreWitness))
                {
                    var run=Fixture(callback,false);Need(CallbackService.GetNextForVisit(run,activities,0,callback.activityId,out _)==null,"Paid receipt is not meeting proof");
                    FinishFirstVisit(run,callback.activityId);Need(CallbackService.GetNextForVisit(run,activities,0,callback.activityId,out _)==null,"Met NPC without completed source Core is ineligible");
                    AddCore(run,callback,"JOB_GUARDIAN");string before=Rewards(run);
                    Need(CallbackService.GetNextForVisit(run,activities,0,callback.activityId,out var why)?.id==callback.id,"Actual witness selector: "+callback.id+" / "+why);
                    Need(CallbackService.TryBeginForVisit(run,activities,0,callback.activityId,out why),"Begin: "+why);
                    if(report.currentCoreRoutes==0)
                    {
                        const string exported="D:/unity/project/UDT3/Review/prepolish_completion_20261101/callback-active-domain-fixture.json";
                        Directory.CreateDirectory(Path.GetDirectoryName(exported));
                        File.WriteAllText(exported,JsonUtility.ToJson(run,true));
                        File.WriteAllText(exported+".scope.txt","Owned module fixture: actual paid first visit and actual routine completion, synthetic completed-Core witness history. This is the first ACTIVE callback checkpoint before any callback advance. No Owner save, natural five-year run, rewind or additional reward is claimed. Use exactly this exported state for the separate native UI adapter case.");
                    }
                    Need(!CallbackService.TryBeginForVisit(run,activities,0,callback.activityId,out _),"Double begin rejected");
                    var damaged=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
                    JsonUtility.FromJsonOverwrite("{\"lineIndex\":1}",damaged.CallbackProgress.Active);
                    Need(!CallbackService.ValidateState(damaged,out _),"Cursor must match advanced source-line prefix");
                    run=Resume(run);
                    for(int i=0;i<callback.lines.Length;i++)
                    {
                        var v=CallbackService.GetView(run);Need(v!=null&&v.CallbackId==callback.id&&v.LineIndex==i&&v.Text==callback.lines[i].text,"Source line/cursor exact");
                        Need(!CallbackService.Advance(run,callback.id,i+1,out _),"Stale cursor rejected");
                        if(i<callback.lines.Length-1)Need(!CallbackService.Complete(run,callback.id,i,out _),"Early completion rejected");
                        Need(CallbackService.Advance(run,callback.id,i,out why),"Advance/complete: "+why);run=Resume(run);
                    }
                    Need(!CallbackService.IsActive(run)&&run.MemoryState.HasConsumedCallback(callback.id)&&run.CallbackProgress.Completed.Count==1,"Exactly one consume and completion receipt");
                    Need(!CallbackService.Complete(run,callback.id,callback.lines.Length-1,out _),"Duplicate completion rejected");
                    Need(CallbackService.GetNextForVisit(run,activities,0,callback.activityId,out _)==null,"One callback per paid owner");
                    Need(Rewards(run)==before,"Callback grants zero XP, Gold, familiarity, Trust, Job or Style");
                    RawRejects(run);report.currentCoreRoutes++;
                }
                var rhoda=d.Find("RHODA-CB4");
                foreach(var job in EndingNarrativeDefinition.Load().opportunities.First(o=>o.eventId=="EV_CORE_C03").jobIds)
                {
                    var run=Fixture(rhoda,true);AddCore(run,rhoda,job);
                    Need(CallbackService.GetNextForVisit(run,activities,0,rhoda.activityId,out _)?.id==rhoda.id,"C03 every responsibility qualifies: "+job);report.c03Roles++;
                    run.MemoryState.SetGlobalTag(new StableId("FLAG_C03_VERSE_RESTORED"),true,out _);
                    Need(CallbackService.GetNextForVisit(run,activities,0,rhoda.activityId,out _)==null,"Filled missing verse must not qualify");
                }
                var old=Fixture(rhoda,true);AddCore(old,rhoda,"JOB_BARD",1);
                Need(CallbackService.GetNextForVisit(old,activities,0,rhoda.activityId,out _)==null,"Legacy preserved history is not direct NPC participation proof");
                var absent=Fixture(rhoda,true);AddCore(absent,rhoda,"JOB_BARD");
                JsonUtility.FromJsonOverwrite("{\"visitAbsences\":[{\"halfMonthOffset\":0,\"npcId\":\""+rhoda.npcId+"\",\"receipt\":"+
                    JsonUtility.ToJson(absent.LifeProgress.Settlement.Receipts[0])+"}]}",absent);
                Need(CallbackService.GetNextForVisit(absent,activities,0,rhoda.activityId,out _)==null,"Explicit absence blocks callback despite a conflicting meeting claim");
                var wrongOwner=Fixture(rhoda,true);AddCore(wrongOwner,rhoda,"JOB_BARD");
                Need(CallbackService.GetNextForVisit(wrongOwner,activities,1,rhoda.activityId,out _)==null,"Unpaid or non-current owner rejected");
                var noFact=Fixture(d.Find("PHOEBE-CB2"),true);
                Need(CallbackService.GetNextForVisit(noFact,activities,0,d.Find("PHOEBE-CB2").activityId,out _)==null,"Missing current weather/work/Trust-source context remains false");
                var fresh=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
                fresh=Resume(fresh);Need(!fresh.CallbackProgress.HasPayload,"Fresh callback state remains empty after JSON roundtrip");
                report.status="PASS";
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();throw;}
            finally{Directory.CreateDirectory(Path.GetDirectoryName(Output));File.WriteAllText(Output,JsonUtility.ToJson(report,true));}
            return report.assertions;
        }
        static RunState Fixture(CallbackDefinition callback,bool finish)
        {
            var dates=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var costs=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            var player=PlayerState.CreateLifeInitialState(120);player.SetPlayerName("테스트");
            var life=new HalfMonthXpProgression(dates.CreateCalendar(),player,activities.IsKnownActivity,
                id=>activities.FindCard(id)?.CreateGrowthInput(),StatXpOverflowPolicy.RequireDecision,costs.CreatePolicy(),id=>costs.Resolve(activities,id));
            string[] ids={callback.activityId,"ACT_REST_HOME","ACT_REST_HOME","ACT_REST_HOME"};
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,ids[i],out _),"Fixture plan selection");
            Need(life.TryConfirmPlan(out _)&&life.TryApplySlot(life.Plan,0,out _,out _),"Actual paid visit receipt");
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);run.SetLifeProgress(life.CaptureState(),0,false);
            if(finish)FinishFirstVisit(run,callback.activityId);return run;
        }
        static void FinishFirstVisit(RunState run,string activity)
        {
            var definition=Resources.LoadAll<TextAsset>("RoutineDialogues").Select(a=>RoutineDialogueDefinition.FromJson(a.text)).First(d=>d.ActivityId==activity&&!d.Repeatable);
            Need(RoutineDialogueSession.TryBegin(definition,run,0,0,activity,true,true,true,out var session,out var reason),"Actual first conversation begin: "+reason);
            for(int i=0;i<200&&!session.IsComplete;i++)
            {
                if(session.CanComplete)Need(session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out _,out reason),"Actual conversation completion: "+reason);
                else if(session.CurrentNode.Kind=="Choice")Need(session.TryChoose(session.Progress.NodeId,session.Choices[0].ChoiceId,out reason),"Existing first-visit choice: "+reason);
                else Need(session.TryAdvance(session.Progress.NodeId,session.Progress.LineIndex,out reason),"Existing first-visit line: "+reason);
            }
            Need(session.IsComplete,"First visit terminates");
        }
        static void AddCore(RunState run,CallbackDefinition d,string job,int strategy=0)
        {
            var p=d.coreProof;string eventId=p.eventId;
            Need(run.EventStates.TryMarkCompleted(new StableId(eventId),out _),"Synthetic source Core completed");
            Need(run.MemoryState.TryAddEventMemoryRecord(new EventMemoryRecord(new StableId(eventId),int.Parse(eventId.Substring(eventId.Length-2)),
                new StableId("QA_CALLBACK_RESP"),new StableId(job),new StableId("QA_CALLBACK_STYLE"),new StableId("AXIS_EI"),new StableId("STYLE_I"),
                new StableId("NONE"),new StableId(""),new StableId(""),new StableId("QA_CALLBACK_RESULT"),Array.Empty<StableId>(),Array.Empty<StableId>(),0),out _),"Synthetic source memory");
            JsonUtility.FromJsonOverwrite("{\"coreMigrationReceipts\":[{\"eventId\":{\"value\":\""+eventId+"\"},\"targetContentVersion\":"+p.contentVersion+
                ",\"previousNodeId\":{\"value\":\""+p.openingNodeId+"\"},\"hasPreviousActiveSnapshot\":false,\"strategy\":"+strategy+"}]}",run);
        }
        static RunState Resume(RunState run)
        {
            string json=JsonUtility.ToJson(run);var copy=JsonUtility.FromJson<RunState>(json);
            Need(CallbackSaveEnvelope.ValidateRaw(json,copy,out var why),"Callback JSON resume: "+why);report.resumes++;return copy;
        }
        static string Rewards(RunState run)=>JsonUtility.ToJson(run.PlayerState)+JsonUtility.ToJson(run.JobEvidenceState)+JsonUtility.ToJson(run.StyleState)+JsonUtility.ToJson(run.RelationStates);
        static void RawRejects(RunState run)
        {
            string raw=JsonUtility.ToJson(run.CallbackProgress);
            foreach(string bad in new[]{"{}","{\"callbackProgress\":null}","{\"callbackProgress\":"+raw+",\"callbackProgress\":"+raw+"}",
                "{\"callbackProgress\":"+raw.Insert(1,"\"unknown\":true,")+"}","{\"callbackProgress\":"+raw.Replace("\"schemaVersion\":1,","")+"}"})
            {Need(!CallbackSaveEnvelope.ValidateRaw(bad,run,out _),"Missing, null, duplicate or unknown callback raw rejected");report.rawRejections++;}
        }
    }
}
#endif
