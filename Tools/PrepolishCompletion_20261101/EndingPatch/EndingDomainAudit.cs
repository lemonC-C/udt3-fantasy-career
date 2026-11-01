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
    /// <summary>Owned in-memory ending contract checks. Generated Core histories are
    /// synthetic module fixtures, never a claim of playing18Core/480activities.
    /// No Owner file, production scene or disk-save path is read or written.
    /// </summary>
    public static class EndingDomainAudit
    {
        const string Output="D:/unity/project/UDT3/Review/prepolish_completion_20261101/ending-domain-audit.json";
        [Serializable] sealed class Case {public string job,type,result,first,second;public int lines,resumes,payoffs;}
        [Serializable] sealed class Report
        {
            public string status="RUNNING",failure,scope="Owned in-memory synthetic completed-Core histories and exact narrative commands. Arithmetic and renderer fixtures are independent of natural attainability.";
            public int assertions,reflectionRoutes,actualNarrativeRoutes,syntheticScoreCases,presentationCases,rawCorruptions;
            public bool readOwnerSave=false,physicalUiInputExecuted=false,newEvidenceWritten=false;
            public List<Case> cases=new List<Case>();
        }
        static Report report;
        static void Need(bool condition,string why){report.assertions++;if(!condition)throw new InvalidOperationException(why);}
        public static void Execute(){int exit=1;try{Run();exit=0;}finally{EditorApplication.Exit(exit);}}
        public static int Run()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||
                !Application.dataPath.Replace('\\','/').Equals("D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Owned batch audit clone required.");
            report=new Report();
            try
            {
                var d=EndingNarrativeDefinition.Load();d.Validate();
                foreach(var choice in d.reflectionChoices)
                {
                    var run=Fixture(d.jobs[0].jobId);string before=Diagnostics(run);
                    Need(EndingSequenceService.TryBeginC19(run,out var why),"C19 entry: "+why);
                    Need(!EndingSequenceService.TryBeginC19(run,out _),"Duplicate C19 entry");
                    PlayC19(ref run,choice.id,null);
                    Need(run.EndingProgress.C19Completed&&run.EndingProgress.Snapshot==null,"C19 does not resolve an ending");
                    Need(run.MemoryState.ContainsGlobalTag("REVEAL_C19_ICHTHYS_SECOND")&&run.MemoryState.ContainsGlobalTag("REVEAL_C19_ERASED_NAME_MET"),"All reflections reach second Ichthys and erased name");
                    Need(Diagnostics(run)==before,"Reflection must not alter jobs/style/stats/resources");report.reflectionRoutes++;
                }
                foreach(var job in d.jobs)
                {
                    var run=Fixture(job.jobId);string before=Diagnostics(run);
                    Need(EndingSequenceService.TryBeginC19(run,out _),"Actual narrative entry");
                    var row=new Case{job=job.jobId};report.cases.Add(row);PlayC19(ref run,d.reflectionChoices[0].id,row);
                    Need(EndingSequenceService.TryBeginC20(run,out var why),"C20 snapshot: "+why);
                    string snapshot=JsonUtility.ToJson(run.EndingProgress.Snapshot);
                    Need(!EndingSequenceService.TryBeginC20(run,out _),"C20 cannot re-resolve its sealed result");
                    for(int guard=0;guard<500;guard++)
                    {
                        var v=EndingSequenceService.GetView(run);Need(v!=null,"Current finale view");
                        Need(JsonUtility.ToJson(v.Snapshot)==snapshot,"Snapshot immutable at every scene");
                        if(v.IsResult)break;
                        Need(!v.IsChoice&&v.CanAdvance,"No new finale diagnostic choice");
                        if(v.PhaseNumber>0||v.NodeId.StartsWith("N_C20_EPILOGUE_",StringComparison.Ordinal))
                            Need(v.CastIds.Contains("FRIEND_URIYA")&&v.CastIds.Contains("FRIEND_DEBORAH")&&v.CastIds.Contains("FRIEND_TIMOTHY"),"All three friends retained in battle/departure");
                        string id=v.NodeId;Need(EndingSequenceService.TryAdvance(run,id,out why),"Finale line: "+why);
                        Need(!EndingSequenceService.TryAdvance(run,id,out _),"Duplicate line cannot advance twice");row.lines++;
                        if(row.lines%17==0){run=Resume(run);row.resumes++;}
                    }
                    var s=run.EndingProgress.Snapshot;row.first=s.PrimaryJobId;row.second=s.SecondaryJobId;row.type=s.TendencyType;row.result=s.ResultMode.ToString();row.payoffs=run.EndingProgress.ShownPayoffs.Count;
                    Need(run.EndingProgress.C20Completed&&run.EventStates.IsCompleted(EndingSequenceService.C20),"Finale story completed");
                    Need(row.payoffs==(s.ResultMode==EndingResultMode.CloseTwoPaths?2:1),"Actual selected payoff count");
                    Need(EndingSequenceService.GetSummaryView(run)!=null&&!run.EndingProgress.ResultsAcknowledged,"Summary remains readable until final ACK");
                    Need(Diagnostics(run)==before,"Finale adds zero diagnostic or resource reward");
                    if(report.actualNarrativeRoutes==0)Corruptions(run);
                    Need(EndingSequenceService.TryAcknowledgeResult(run,out why),"Final result ACK: "+why);
                    Need(!EndingSequenceService.TryAcknowledgeResult(run,out _),"Result ACK exactly once");
                    run=Resume(run);Need(run.EndingProgress.ResultsAcknowledged&&EndingSequenceService.GetSummaryView(run).IsCompleted,"Completed result restores");
                    report.actualNarrativeRoutes++;
                }
                ScoreAndPresentationCases(d);
                Need(EndingResultResolver.IsCloseFraction(215,1000,200,1000),"Exact0.015 close");
                Need(EndingResultResolver.IsCloseFraction(214999,1000000,200000,1000000),"Below0.015 close");
                Need(!EndingResultResolver.IsCloseFraction(215001,1000000,200000,1000000),"Above0.015 single");
                var empty=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
                Need(empty.EndingProgress!=null&&!empty.EndingProgress.HasPayload&&EndingSequenceService.ValidateState(empty,out _),"FreshSave26 empty ending");
                string emptyJson=JsonUtility.ToJson(empty);
                var emptyRestored=JsonUtility.FromJson<RunState>(emptyJson);
                Need(!emptyRestored.EndingProgress.HasPayload&&emptyRestored.EndingProgress.Snapshot==null,
                    "Empty ending must roundtrip without a phantom snapshot");
                Need(EndingSaveEnvelope.ValidateRaw(emptyJson,emptyRestored,out var emptyReason),
                    "Empty ending raw roundtrip: "+emptyReason);
                JsonUtility.FromJsonOverwrite("{\"endingSnapshots\":[{}]}",emptyRestored.EndingProgress);
                Need(!EndingSequenceService.ValidateState(emptyRestored,out _),"Injected empty snapshot element rejected");
                emptyRestored=JsonUtility.FromJson<RunState>(emptyJson);
                JsonUtility.FromJsonOverwrite("{\"endingSnapshots\":[{},{}]}",emptyRestored.EndingProgress);
                Need(!EndingSequenceService.ValidateState(emptyRestored,out _),"Duplicate snapshot elements rejected");
                Need(!EndingSequenceService.TryBeginC19(empty,out _),"No prematureC19");
                JsonUtility.FromJsonOverwrite("{\"saveVersion\":25}",empty);
                Need(EndingSaveEnvelope.ValidateRaw("{}",empty,out _),"Legacy missing ending accepted");
                Need(EndingSaveEnvelope.ValidateRaw("{\"endingProgress\":null}",empty,out _),"Legacy null ending accepted");
                Need(!EndingSaveEnvelope.ValidateRaw("{\"endingProgress\":{\"phase\":1}}",empty,out _),"Legacy new meaningful ending rejected");
                report.status="PASS";
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();throw;}
            finally{Directory.CreateDirectory(Path.GetDirectoryName(Output));File.WriteAllText(Output,JsonUtility.ToJson(report,true));}
            return report.assertions;
        }
        static string Diagnostics(RunState run)=>JsonUtility.ToJson(run.PlayerState)+JsonUtility.ToJson(run.JobEvidenceState)+JsonUtility.ToJson(run.StyleState);
        static RunState Fixture(string target)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C18","N_C18_COMPLETE",PlayerState.CreateLifeInitialState(0));
            // Explicit owned fixture date only, not a gameplay calendar jump.
            JsonUtility.FromJsonOverwrite("{\"halfMonthIndex\":119}",run);
            var d=EndingNarrativeDefinition.Load();var counts=d.jobs.ToDictionary(j=>j.jobId,j=>0,StringComparer.Ordinal);
            int index=0;
            foreach(var o in d.opportunities)
            {
                string chosen=o.jobIds.Contains(target)?target:o.jobIds.OrderBy(j=>counts[j]).ThenBy(j=>j,StringComparer.Ordinal).First();counts[chosen]++;
                string responsibility="QA_"+o.eventId+"_"+chosen;var eventId=new StableId(o.eventId);string side=index%2==0?"STYLE_E":"STYLE_I";
                Need(run.JobEvidenceState.TryAddPrimarySelection(new StableId("QA_JOB_"+o.eventId),eventId,new StableId(responsibility),new StableId(chosen),out _),"Fixture current primary");
                Need(run.StyleState.TryAddObservation(new StableId("QA_STYLE_"+o.eventId),eventId,new StableId("QA_STYLE_CHOICE_"+o.eventId),new StableId("AXIS_EI"),new StableId(side),out _),"Fixture current style");
                Need(run.MemoryState.TryAddEventMemoryRecord(new EventMemoryRecord(eventId,index+1,new StableId(responsibility),new StableId(chosen),
                    new StableId("QA_STYLE_CHOICE_"+o.eventId),new StableId("AXIS_EI"),new StableId(side),new StableId("NONE"),new StableId(""),new StableId(""),
                    new StableId("QA_RESULT_"+o.eventId),Array.Empty<StableId>(),Array.Empty<StableId>(),index*6),out _),"Fixture event memory");
                Need(run.EventStates.TryMarkCompleted(eventId,out _),"Fixture completion");index++;
            }
            Need(EndingSequenceService.ValidateState(run,out var why),"Fixture empty ending: "+why);return run;
        }
        static void PlayC19(ref RunState run,string choice,Case row)
        {
            for(int guard=0;guard<150;guard++)
            {
                var v=EndingSequenceService.GetView(run);Need(v!=null,"C19 view");
                if(v.CanBeginC20)return;
                if(v.IsChoice)Need(EndingSequenceService.TryChooseReflection(run,v.NodeId,choice,out _),"Non-scoring reflection choice");
                else Need(EndingSequenceService.TryAdvance(run,v.NodeId,out var why),"C19 line: "+why);
                if(row!=null)row.lines++;
                if(guard%13==0){run=Resume(run);if(row!=null)row.resumes++;}
            }
            throw new InvalidOperationException("C19 failed to terminate.");
        }
        static RunState Resume(RunState run)
        {
            string json=JsonUtility.ToJson(run);var restored=JsonUtility.FromJson<RunState>(json);
            Need(EndingSaveEnvelope.ValidateRaw(json,restored,out var why),"Ending raw shape/resume: "+why);
            Need(EndingSequenceService.ValidateState(restored,out why),"Ending semantic resume: "+why);return restored;
        }
        static void ScoreAndPresentationCases(EndingNarrativeDefinition d)
        {
            foreach(var primary in d.jobs)foreach(var secondary in d.jobs)
            {
                bool single=primary==secondary;var scores=d.jobs.Select(j=>new EndingJobScore(j.jobId,j==primary?single?4:2:j==secondary?2:0,6,j==primary?18:j==secondary?17:0)).ToList();
                var mode=EndingResultResolver.ResolveScores(scores,out string first,out string second);
                Need(first==primary.jobId&&second==(single?"":secondary.jobId)&&mode==(single?EndingResultMode.SinglePath:EndingResultMode.CloseTwoPaths),"Controlled10+90 score combination");
                var sequence=EndingSequenceService.InspectPayoffOrder(first,second);
                Need(sequence.Count==(single?1:2)&&sequence[0].PhaseNumber==1&&sequence[0].PayoffJobId==first,"Primary contribution phase");
                if(!single)Need(sequence[1].PhaseNumber==2&&sequence[1].PayoffJobId==second&&sequence[0].PayoffJobId!=sequence[1].PayoffJobId,"Secondary contribution has another phase");
                Need(sequence.All(v=>!string.IsNullOrEmpty(v.Text)&&!v.Text.Contains("JOB_")),"No raw job IDs in player payoff text");
                report.syntheticScoreCases++;report.presentationCases++;
            }
        }
        static void Corruptions(RunState run)
        {
            string valid=JsonUtility.ToJson(run),ending=JsonUtility.ToJson(run.EndingProgress);
            void Bad(string raw){Need(!EndingSaveEnvelope.ValidateRaw(raw,run,out _),"Raw corruption must fail");report.rawCorruptions++;}
            Bad("{}");Bad("{\"endingProgress\":null}");Bad("{\"endingProgress\":"+ending+",\"endingProgress\":"+ending+"}");
            Bad("{\"endingProgress\":"+ending.Replace("\"schemaVersion\":1,","")+"}");
            Bad("{\"endingProgress\":"+ending.Insert(1,"\"unexpected\":1,")+"}");
            Bad("{\"endingProgress\":"+ending.Replace("\"schemaVersion\":1","\"schemaVersion\":1,\"schemaVersion\":1")+"}");
            var copy=JsonUtility.FromJson<RunState>(valid);
            JsonUtility.FromJsonOverwrite("{\"nodeId\":\"N_FAKE\"}",copy.EndingProgress);
            Need(!EndingSequenceService.ValidateState(copy,out _),"Cursor corruption rejected");report.rawCorruptions++;
            copy=JsonUtility.FromJson<RunState>(valid);
            JsonUtility.FromJsonOverwrite("{\"primaryJobId\":\"JOB_INVENTOR\"}",copy.EndingProgress.Snapshot);
            Need(!EndingSequenceService.ValidateState(copy,out _),"Snapshot mutation rejected");report.rawCorruptions++;
            copy=JsonUtility.FromJson<RunState>(valid);
            Need(copy.StyleState.TryAddObservation(new StableId("QA_BAD_END"),new StableId(EndingSequenceService.C19),new StableId("QA_BAD_CHOICE"),new StableId("AXIS_EI"),new StableId("STYLE_E"),out _),"Owned invalid diagnostics fixture");
            Need(!EndingSequenceService.ValidateState(copy,out _),"C19 diagnostic evidence rejected");report.rawCorruptions++;
        }
    }
}
#endif
