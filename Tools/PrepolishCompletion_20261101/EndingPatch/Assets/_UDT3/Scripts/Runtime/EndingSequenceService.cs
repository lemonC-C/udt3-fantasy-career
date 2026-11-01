using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public sealed class EndingPresentationView
    {
        public string EventId,NodeId,Title,SpeakerId,SpeakerName,Text,LocationId,PayoffJobId;
        public bool IsChoice,IsResult,CanAdvance,CanBeginC20,IsCompleted;
        public int PhaseNumber;
        public EndingReflectionChoice[] Choices=Array.Empty<EndingReflectionChoice>();
        public string[] CastIds=Array.Empty<string>();
        public EndingSnapshot Snapshot;
    }
    public static class EndingSequenceService
    {
        public const int IntroducedSaveVersion=26;
        public const string C19="EV_CORE_C19",C20="EV_CORE_C20",ResultNode="N_ENDING_RESULT",CompleteNode="N_ENDING_COMPLETE";
        public static bool IsActive(RunState run)=>run?.EndingProgress!=null&&run.EndingProgress.Phase!=EndingSequencePhase.NotStarted&&run.EndingProgress.Phase!=EndingSequencePhase.Completed;
        public static bool IsNarrativeActive(RunState run)=>run?.EndingProgress?.IsNarrativeActive==true;
        public static EndingPresentationView GetSummaryView(RunState run)=>run?.EndingProgress?.C20Completed==true?GetView(run):null;
        public static bool TryBeginC19(RunState run,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            var s=run.EndingProgress;
            if(run.SaveVersion<IntroducedSaveVersion||s==null||s.HasPayload||!run.EventStates.IsCompleted("EV_CORE_C18")||
                run.EventStates.IsCompleted(C19)||run.EventStates.IsCompleted(C20)||run.MemoryState.FindEventMemoryRecord(C19)!=null)
                return Fail("The unstarted ending requires a completed C18.",out reason);
            var d=EndingNarrativeDefinition.Load();
            s.runId=run.RunId;s.definitionHash=d.DefinitionHash;s.phase=EndingSequencePhase.C19;s.c19Half=run.HalfMonthIndex;s.nodeId=d.c19[0].id;
            return ValidateState(run,out reason);
        }
        public static bool TryChooseReflection(RunState run,string expectedNodeId,string choiceId,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            var s=run.EndingProgress;var d=EndingNarrativeDefinition.Load();
            var node=s?.phase==EndingSequencePhase.C19?Array.Find(d.c19,n=>n.id==s.nodeId):null;
            if(node==null||node.id!=expectedNodeId||node.kind!="reflection"||!string.IsNullOrEmpty(s.reflectionChoiceId)||!Array.Exists(d.reflectionChoices,c=>c.id==choiceId))
                return Fail("This non-scoring reflection is no longer current.",out reason);
            s.reflectionChoiceId=choiceId;CommitNode(run,node);s.nodeId=d.c19[Array.IndexOf(d.c19,node)+1].id;
            return ValidateState(run,out reason);
        }
        public static bool TryChooseReflection(RunState run,string choiceId,out string reason)=>TryChooseReflection(run,run?.EndingProgress?.NodeId,choiceId,out reason);
        public static bool TryBeginC20(RunState run,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            var s=run.EndingProgress;
            if(s?.phase!=EndingSequencePhase.C19Complete||!run.EventStates.IsCompleted(C19)||s.endingSnapshot!=null)
                return Fail("The finale requires the completed non-scoring C19.",out reason);
            if(!EndingResultResolver.TryBuild(run,out var frozen,out reason))return false;
            s.endingSnapshot=frozen;s.c20Half=run.HalfMonthIndex;s.phase=EndingSequencePhase.C20;
            s.nodeId=Nodes20(frozen,EndingNarrativeDefinition.Load())[0].id;
            return ValidateState(run,out reason);
        }
        public static bool TryAdvance(RunState run,string expectedNodeId,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            var s=run.EndingProgress;
            if(s==null||s.nodeId!=expectedNodeId||s.phase!=EndingSequencePhase.C19&&s.phase!=EndingSequencePhase.C20)
                return Fail("This ending line is no longer current.",out reason);
            var d=EndingNarrativeDefinition.Load();var nodes=s.phase==EndingSequencePhase.C19?new List<EndingNarrativeNode>(d.c19):Nodes20(s.endingSnapshot,d);
            int index=nodes.FindIndex(n=>n.id==s.nodeId);var current=index<0?null:nodes[index];
            if(current==null||current.kind=="reflection")return Fail("Choose the current reflection before continuing.",out reason);
            // Validate completion recipients before changing the cursor or history. Commands are synchronous.
            bool last=index==nodes.Count-1;
            if(last&&(run.EventStates.IsCompleted(current.eventId)||current.eventId==C19&&run.MemoryState.FindEventMemoryRecord(C19)!=null))
                return Fail("This ending occurrence was already completed elsewhere.",out reason);
            CommitNode(run,current);
            if(!last)s.nodeId=nodes[index+1].id;
            else if(s.phase==EndingSequencePhase.C19)
            {
                var memory=CreateC19Memory(run.HalfMonthIndex);
                if(!run.MemoryState.TryAddEventMemoryRecord(memory,out _)||!run.EventStates.TryMarkCompleted(new StableId(C19),out _))
                    throw new InvalidOperationException("Prevalidated C19 completion recipient changed.");
                s.phase=EndingSequencePhase.C19Complete;s.nodeId="";
            }
            else
            {
                if(!run.EventStates.TryMarkCompleted(new StableId(C20),out _))throw new InvalidOperationException("Prevalidated finale completion changed.");
                s.phase=EndingSequencePhase.Result;s.nodeId=ResultNode;
            }
            return ValidateState(run,out reason);
        }
        public static bool TryAcknowledgeResult(RunState run,out string reason)
        {
            if(!ValidateState(run,out reason))return false;
            var s=run.EndingProgress;
            if(s?.phase!=EndingSequencePhase.Result)return Fail("The ending result is not awaiting acknowledgement.",out reason);
            s.phase=EndingSequencePhase.Completed;s.completedHalf=run.HalfMonthIndex;s.nodeId=CompleteNode;
            return ValidateState(run,out reason);
        }
        private static void CommitNode(RunState run,EndingNarrativeNode node)
        {
            var s=run.EndingProgress;s.visitedNodes.Add(node.id);
            foreach(string flag in node.storyFlags)
            {if(!s.storyFlags.Contains(flag))s.storyFlags.Add(flag);run.MemoryState.SetGlobalTag(new StableId(flag),true,out _);}
            if(node.kind=="payoffA"||node.kind=="payoffB")
            {
                string job=node.kind=="payoffA"?s.Snapshot.PrimaryJobId:s.Snapshot.SecondaryJobId;
                s.shownPayoffs.Add(new FinalePayoffRecord(job,node.id,node.phase,s.Snapshot.SnapshotDigest));
            }
        }
        public static EndingPresentationView GetView(RunState run)
        {
            if(!ValidateState(run,out _)||run.EndingProgress==null||!run.EndingProgress.HasPayload)return null;
            var s=run.EndingProgress;var d=EndingNarrativeDefinition.Load();
            var v=new EndingPresentationView{NodeId=s.NodeId,Snapshot=s.Snapshot};
            if(s.Phase==EndingSequencePhase.C19Complete){v.EventId=C19;v.Title="내 이름이 사라진 날";v.CanBeginC20=true;return v;}
            if(s.Phase==EndingSequencePhase.Result||s.Phase==EndingSequencePhase.Completed)
            {v.EventId=C20;v.Title="내가 걸어온 길";v.IsResult=true;v.IsCompleted=s.Phase==EndingSequencePhase.Completed;return v;}
            var nodes=s.Phase==EndingSequencePhase.C19?new List<EndingNarrativeNode>(d.c19):Nodes20(s.Snapshot,d);
            var n=nodes.Find(x=>x.id==s.NodeId);if(n==null)return null;
            v.EventId=n.eventId;v.Title=n.title;v.SpeakerId=n.speakerId;v.SpeakerName=SpeakerName(n.speakerId,run);
            v.Text=n.text;v.LocationId=n.locationId;v.PhaseNumber=n.phase;v.IsChoice=n.kind=="reflection";v.CanAdvance=!v.IsChoice;
            v.Choices=v.IsChoice?d.reflectionChoices:Array.Empty<EndingReflectionChoice>();
            v.CastIds=CastFor(n,run);
            if(n.kind=="payoffA")v.PayoffJobId=s.Snapshot.PrimaryJobId;if(n.kind=="payoffB")v.PayoffJobId=s.Snapshot.SecondaryJobId;
            return v;
        }
        private static string[] CastFor(EndingNarrativeNode n,RunState run)
        {
            if(n.eventId==C19)return run.MemoryState.ContainsGlobalTag("REVEAL_C19_ERASED_NAME_MET")||n.text=="낡은 여행복을 입은 사람이 서 있었다."?
                new[]{"PLAYER","NPC_ERASED_NAME"}:new[]{"PLAYER"};
            if(n.id.StartsWith("N_C20_PATHLESS_",StringComparison.Ordinal)||n.id.StartsWith("N_C20_HOPE_",StringComparison.Ordinal))
                return new[]{"PLAYER","NPC_ERASED_NAME"};
            if(n.id.StartsWith("N_C20_RETURN_VILLAGE_",StringComparison.Ordinal))return new[]{"PLAYER","NPC_ERASED_NAME","NPC_HATA"};
            if(n.id.StartsWith("N_C20_EMPTY_NAME_",StringComparison.Ordinal))return new[]{"PLAYER","NPC_ERASED_NAME","NPC_SCRIBE","NPC_CHIEF","NPC_BLACKSMITH"};
            if(n.id.StartsWith("N_C20_EPILOGUE_",StringComparison.Ordinal)||n.id.StartsWith("N_C20_LAST_WORDS_",StringComparison.Ordinal))
                return new[]{"PLAYER","FRIEND_URIYA","FRIEND_DEBORAH","FRIEND_TIMOTHY","NPC_BLACKSMITH"};
            return new[]{"PLAYER","NPC_ERASED_NAME","NPC_HATA","FRIEND_URIYA","FRIEND_DEBORAH","FRIEND_TIMOTHY"};
        }
        public static string JobDisplayName(string id)=>EndingNarrativeDefinition.Load().FindJob(id)?.displayName??"";
        public static string ResultDisplayName(EndingSnapshot s)
        {if(s==null)return "";if(s.ResultMode==EndingResultMode.InsufficientEvidence)return "직업 판정에 필요한 기록이 충분하지 않습니다.";
            string first=JobDisplayName(s.PrimaryJobId);return s.ResultMode==EndingResultMode.CloseTwoPaths?first+" · "+JobDisplayName(s.SecondaryJobId):first;}
        private static string SpeakerName(string id,RunState run)
        {switch(id){case "PLAYER":return run.PlayerState.PlayerName;case "NPC_ERASED_NAME":return "지워진 이름";case "NPC_HATA":return "하타";
            case "NPC_SCRIBE":return "바룩";case "NPC_CHIEF":return "이드로";case "NPC_BLACKSMITH":return "후람";default:return "";}}
        public static IReadOnlyList<EndingEvidence> RepresentativeEvidence(EndingSnapshot s)
        {
            if(s?.Evidence==null)return Array.Empty<EndingEvidence>();
            // Do not fabricate a third example when an eligible path has only two real selections.
            return s.Evidence.Where(e=>e.JobId==s.PrimaryJobId||e.JobId==s.SecondaryJobId)
                .OrderByDescending(e=>e.CompletedHalf).ThenBy(e=>e.EventId,StringComparer.Ordinal).Take(5).ToList().AsReadOnly();
        }
        internal static List<EndingNarrativeNode> Nodes20(EndingSnapshot snapshot,EndingNarrativeDefinition d)
        {
            var nodes=new List<EndingNarrativeNode>();
            foreach(var source in d.c20)
            {
                if(source.kind!="payoffA"&&source.kind!="payoffB"){nodes.Add(source);continue;}
                string job=source.kind=="payoffA"?snapshot.PrimaryJobId:snapshot.SecondaryJobId;
                if(string.IsNullOrEmpty(job))continue;
                var content=d.FindJob(job);if(content==null)throw new InvalidOperationException("Unknown sealed payoff job.");
                nodes.Add(new EndingNarrativeNode{id="PAYOFF_C20_"+job.Substring(4)+(source.kind=="payoffA"?"_A":"_B"),eventId=C20,
                    title=source.title,speakerId="",text=content.text,locationId=source.locationId,kind=source.kind,phase=source.phase,storyFlags=Array.Empty<string>()});
            }
            return nodes;
        }
        /// <summary>Read-only phase/asset review for all10+90 renderer combinations, not a natural-play score claim.</summary>
        public static IReadOnlyList<EndingPresentationView> InspectPayoffOrder(string first,string second="")
        {
            var d=EndingNarrativeDefinition.Load();var result=new List<EndingPresentationView>();
            if(d.FindJob(first)==null||!string.IsNullOrEmpty(second)&&(d.FindJob(second)==null||first==second))throw new ArgumentException("Unknown/distinct payoff jobs required.");
            result.Add(new EndingPresentationView{PayoffJobId=first,PhaseNumber=1,Text=d.FindJob(first).text});
            if(!string.IsNullOrEmpty(second))result.Add(new EndingPresentationView{PayoffJobId=second,PhaseNumber=2,Text=d.FindJob(second).text});
            return result.AsReadOnly();
        }
        private static EventMemoryRecord CreateC19Memory(int half)=>new EventMemoryRecord(new StableId(C19),19,
            new StableId(""),new StableId(""),new StableId(""),new StableId(""),new StableId(""),new StableId("NONE"),new StableId(""),new StableId(""),
            new StableId("RES_C19_FOLLOW_ERASED_NAME"),new[]{new StableId("MEM_C19_ERASED_NAME_WORDS")},
            new[]{new StableId("REVEAL_C19_ICHTHYS_SECOND"),new StableId("REVEAL_C19_ERASED_NAME_MET")},half);
        public static bool ValidateState(RunState run,out string reason)
        {
            reason="";if(run==null)return Fail("Ending run is missing.",out reason);
            var s=run.EndingProgress;
            if(s==null)return run.SaveVersion<IntroducedSaveVersion||Fail("Save26 ending state is missing.",out reason);
            if(run.SaveVersion<IntroducedSaveVersion)return !s.HasPayload||Fail("Legacy save cannot claim new ending progress.",out reason);
            if(s.schemaVersion!=1||s.visitedNodes==null||s.storyFlags==null||s.shownPayoffs==null||
                s.endingSnapshots==null||s.endingSnapshots.Count>1||
                (s.endingSnapshots.Count==1&&s.endingSnapshots[0]==null))
                return Fail("Invalid ending state envelope.",out reason);
            if(!s.HasPayload)return JsonUtility.ToJson(s)==JsonUtility.ToJson(EndingProgressState.CreateEmpty())||Fail("Malformed empty ending state.",out reason);
            if(run.EventStates==null||run.MemoryState==null||run.JobEvidenceState?.PrimarySelections==null||run.StyleState?.Observations==null||
                s.runId!=run.RunId||s.c19Half<0||s.c19Half>run.HalfMonthIndex||!run.EventStates.IsCompleted("EV_CORE_C18")||
                s.phase<EndingSequencePhase.C19||s.phase>EndingSequencePhase.Completed)
                return Fail("Ending owner or story prerequisite differs.",out reason);
            if(run.JobEvidenceState.PrimarySelections.Any(x=>x.EventId.Value==C19||x.EventId.Value==C20)||
                run.StyleState.Observations.Any(x=>x.EventId.Value==C19||x.EventId.Value==C20))
                return Fail("C19 and C20 cannot write diagnostic evidence.",out reason);
            var d=EndingNarrativeDefinition.Load();if(s.definitionHash!=d.DefinitionHash)return Fail("Ending content changed after entry.",out reason);
            if(s.phase==EndingSequencePhase.C19&&s.c19Half!=run.HalfMonthIndex||s.phase==EndingSequencePhase.C20&&s.c20Half!=run.HalfMonthIndex)
                return Fail("Calendar cannot advance in the middle of an ending scene.",out reason);
            bool c19Done=s.phase!=EndingSequencePhase.C19;
            if(run.EventStates.IsCompleted(C19)!=c19Done)return Fail("C19 completion marker differs.",out reason);
            var record=run.MemoryState.FindEventMemoryRecord(C19);
            if(c19Done?(record==null||JsonUtility.ToJson(record)!=JsonUtility.ToJson(CreateC19Memory(s.c19Half))):record!=null)
                return Fail("C19 non-scoring memory differs.",out reason);
            var expected=new List<EndingNarrativeNode>();
            if(!c19Done)
            {
                int at=Array.FindIndex(d.c19,n=>n.id==s.nodeId);if(at<0)return Fail("Unknown C19 cursor.",out reason);
                expected.AddRange(d.c19.Take(at));
                if(s.endingSnapshot!=null||s.c20Half!=-1||s.completedHalf!=-1)return Fail("Premature finale data.",out reason);
            }
            else
            {
                expected.AddRange(d.c19);
                if(s.phase==EndingSequencePhase.C19Complete)
                {if(s.endingSnapshot!=null||s.c20Half!=-1||s.completedHalf!=-1||!string.IsNullOrEmpty(s.nodeId))return Fail("Premature C20 snapshot.",out reason);}
                else
                {
                    if(s.c20Half<s.c19Half||s.c20Half>run.HalfMonthIndex||s.endingSnapshot?.SourceHalfMonth!=s.c20Half||
                        !EndingResultResolver.ValidateSnapshot(run,s.endingSnapshot,out reason))return Fail("Invalid frozen finale: "+reason,out reason);
                    var nodes=Nodes20(s.endingSnapshot,d);
                    if(s.phase==EndingSequencePhase.C20)
                    {int at=nodes.FindIndex(n=>n.id==s.nodeId);if(at<0)return Fail("Unknown finale cursor.",out reason);expected.AddRange(nodes.Take(at));}
                    else expected.AddRange(nodes);
                }
            }
            bool reflected=expected.Any(n=>n.kind=="reflection");
            if(reflected?!Array.Exists(d.reflectionChoices,c=>c.id==s.reflectionChoiceId):!string.IsNullOrEmpty(s.reflectionChoiceId))
                return Fail("Reflection record and narrative prefix differ.",out reason);
            if(!expected.Select(n=>n.id).SequenceEqual(s.visitedNodes))return Fail("Ending narrative prefix differs.",out reason);
            var flags=expected.SelectMany(n=>n.storyFlags).Distinct(StringComparer.Ordinal).ToArray();
            if(!flags.SequenceEqual(s.storyFlags)||flags.Any(f=>!run.MemoryState.ContainsGlobalTag(f)))return Fail("Ending reveal receipt differs.",out reason);
            var payoffs=expected.Where(n=>n.kind=="payoffA"||n.kind=="payoffB").ToArray();
            if(payoffs.Length!=s.shownPayoffs.Count)return Fail("Finale payoff receipt count differs.",out reason);
            for(int i=0;i<payoffs.Length;i++)
            {
                var p=s.shownPayoffs[i];string job=payoffs[i].kind=="payoffA"?s.Snapshot.PrimaryJobId:s.Snapshot.SecondaryJobId;
                if(p==null||p.JobId!=job||p.SceneId!=payoffs[i].id||p.Phase!=payoffs[i].phase||p.SnapshotDigest!=s.Snapshot.SnapshotDigest)
                    return Fail("Finale payoff receipt differs.",out reason);
            }
            bool result=s.phase==EndingSequencePhase.Result||s.phase==EndingSequencePhase.Completed;
            if(run.EventStates.IsCompleted(C20)!=result||run.MemoryState.FindEventMemoryRecord(C20)!=null)
                return Fail("Finale must have exactly its own result receipt, with no scoring Core memory.",out reason);
            if(result&&s.nodeId!=(s.phase==EndingSequencePhase.Result?ResultNode:CompleteNode))return Fail("Ending result cursor differs.",out reason);
            if(s.phase==EndingSequencePhase.Completed?(s.completedHalf<s.c20Half||s.completedHalf>run.HalfMonthIndex):s.completedHalf!=-1)
                return Fail("Ending acknowledgement differs.",out reason);
            return true;
        }
        private static bool Fail(string text,out string reason){reason=text;return false;}
    }
}
