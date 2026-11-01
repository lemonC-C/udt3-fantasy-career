using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Primary responsibility history normalized by its authored exposure.
    /// Stats, money, relationship and secondary job tags have zero ranking weight.
    /// </summary>
    public static class EndingResultResolver
    {
        public static bool IsClose(EndingJobScore first,EndingJobScore second)
        {
            if(first==null||second==null||!first.Eligible||!second.Eligible)return false;
            return IsCloseFraction(first.Selected+1,first.Opportunity+4,second.Selected+1,second.Opportunity+4);
        }
        public static bool IsCloseFraction(int numeratorA,int denominatorA,int numeratorB,int denominatorB)
        {
            if(numeratorA<0||numeratorB<0||denominatorA<=0||denominatorB<=0||numeratorA>denominatorA||numeratorB>denominatorB||
                denominatorA>1000000||denominatorB>1000000)throw new ArgumentOutOfRangeException("score");
            long a=(long)numeratorA*denominatorB,b=(long)numeratorB*denominatorA;
            return Math.Abs(a-b)*200L<=3L*denominatorA*denominatorB;
        }
        private static int Compare(EndingJobScore a,EndingJobScore b)
        {
            long left=(long)(a.Selected+1)*(b.Opportunity+4),right=(long)(b.Selected+1)*(a.Opportunity+4);
            if(left!=right)return left>right?-1:1;
            int recency=b.LastSelectedCore.CompareTo(a.LastSelectedCore);
            return recency!=0?recency:string.CompareOrdinal(a.JobId,b.JobId);
        }
        public static EndingResultMode ResolveScores(IReadOnlyList<EndingJobScore> scores,out string first,out string second)
        {
            first=second="";
            var eligible=new List<EndingJobScore>();
            foreach(var score in scores??Array.Empty<EndingJobScore>())if(score!=null&&score.Eligible)eligible.Add(score);
            eligible.Sort(Compare);
            if(eligible.Count==0)return EndingResultMode.InsufficientEvidence;
            first=eligible[0].JobId;
            if(eligible.Count>1&&IsClose(eligible[0],eligible[1])){second=eligible[1].JobId;return EndingResultMode.CloseTwoPaths;}
            return EndingResultMode.SinglePath;
        }
        public static bool TryBuild(RunState run,out EndingSnapshot snapshot,out string reason)
        {
            snapshot=null;reason="";
            try
            {
                var d=EndingNarrativeDefinition.Load();
                if(!TryReadCoreSource(run,d,out var scores,out var records,out var source,out int valid,out reason))return false;
                var mode=ResolveScores(scores,out string first,out string second);
                var tendency=DemoLifeTendency.BuildSnapshot(run);
                var people=new List<EndingRelation>();
                foreach(var r in run.RelationStates.NpcRelations.OrderBy(r=>r.NpcId.Value,StringComparer.Ordinal))
                    people.Add(new EndingRelation(r.NpcId.Value,r.Familiarity,r.Stage));
                snapshot=new EndingSnapshot(run.RunId,run.HalfMonthIndex,d.DefinitionHash,source,d.policyId,mode,first,second,valid,
                    tendency.type,tendency.interpretationVersion+"|"+tendency.activityInterpretationVersion,tendency.counts,scores,records,people);
                snapshot.Seal(ComputeSnapshotDigest(snapshot));
                return ValidateSnapshot(run,snapshot,out reason);
            }
            catch(Exception e) when(e is ArgumentException||e is InvalidOperationException||e is OverflowException)
            {reason=e.Message;snapshot=null;return false;}
        }
        private static bool TryReadCoreSource(RunState run,EndingNarrativeDefinition d,out List<EndingJobScore> scores,
            out List<EndingEvidence> records,out string digest,out int valid,out string reason)
        {
            scores=null;records=null;digest="";valid=0;reason="";
            if(run==null||string.IsNullOrEmpty(run.RunId)||run.MemoryState?.EventMemoryRecords==null||
                run.EventStates==null||run.JobEvidenceState?.PrimarySelections==null||run.StyleState?.Observations==null||
                run.RelationStates?.NpcRelations==null)return Fail("Ending history context is missing.",out reason);
            var count=d.jobs.ToDictionary(j=>j.jobId,j=>0,StringComparer.Ordinal);
            var opportunity=d.jobs.ToDictionary(j=>j.jobId,j=>0,StringComparer.Ordinal);
            var last=d.jobs.ToDictionary(j=>j.jobId,j=>0,StringComparer.Ordinal);
            var source=new StringBuilder("EndingHistory1|").Append(run.RunId).Append('|').Append(d.DefinitionHash);
            var chosen=new HashSet<string>(StringComparer.Ordinal);records=new List<EndingEvidence>();
            foreach(var o in d.opportunities)
            {
                if(!run.EventStates.IsCompleted(o.eventId))return Fail("All eighteen story Cores must be complete before the final result.",out reason);
                var memory=run.MemoryState.FindEventMemoryRecord(o.eventId);
                if(memory==null||memory.CoreOrder<1||memory.CoreOrder>18)return Fail("Completed story evidence is missing.",out reason);
                records.Add(new EndingEvidence(memory));source.Append('|').Append(JsonUtility.ToJson(memory));
                foreach(string id in o.jobIds)opportunity[id]++;
            }
            foreach(var r in run.JobEvidenceState.PrimarySelections)
            {
                var o=r==null?null:Array.Find(d.opportunities,p=>p.eventId==r.EventId.Value);
                if(o==null)continue; // Retired historical records never acquire a new current score.
                if(!chosen.Add(r.EventId.Value)||!count.ContainsKey(r.JobId.Value)||Array.IndexOf(o.jobIds,r.JobId.Value)<0)
                    return Fail("Ending current primary evidence is incompatible with its exposure.",out reason);
                var memory=run.MemoryState.FindEventMemoryRecord(r.EventId.Value);
                if(memory==null||memory.PrimaryJobId.Value!=r.JobId.Value||memory.ChosenResponsibilityId.Value!=r.ResponsibilityChoiceId.Value)
                    return Fail("Ending primary evidence and completed memory differ.",out reason);
                count[r.JobId.Value]++;last[r.JobId.Value]=Math.Max(last[r.JobId.Value],memory.CoreOrder);valid++;
                source.Append('|').Append(JsonUtility.ToJson(r));
            }
            foreach(var s in run.StyleState.Observations)
                if(s!=null&&Array.Exists(d.opportunities,o=>o.eventId==s.EventId.Value))source.Append('|').Append(JsonUtility.ToJson(s));
            scores=d.jobs.Select(j=>new EndingJobScore(j.jobId,count[j.jobId],opportunity[j.jobId],last[j.jobId])).ToList();
            digest=EndingNarrativeDefinition.Digest(source.ToString());return true;
        }
        public static string ComputeSnapshotDigest(EndingSnapshot snapshot)
        {
            if(snapshot==null)return "";
            string json=JsonUtility.ToJson(snapshot);
            if(!MemoryCardSaveEnvelope.Member(json,"snapshotDigest",out string token))return "";
            string needle="\"snapshotDigest\":"+token;int at=json.IndexOf(needle,StringComparison.Ordinal);
            if(at<0)return "";
            string unsigned=json.Substring(0,at)+"\"snapshotDigest\":\"\""+json.Substring(at+needle.Length);
            return EndingNarrativeDefinition.Digest(unsigned);
        }
        public static bool ValidateSnapshot(RunState run,EndingSnapshot s,out string reason)
        {
            reason="";if(s==null)return Fail("Ending snapshot is absent.",out reason);
            var d=EndingNarrativeDefinition.Load();
            if(s.SchemaVersion!=1||s.RunId!=run?.RunId||s.DefinitionHash!=d.DefinitionHash||s.PolicyId!=d.policyId||
                s.SourceHalfMonth<0||s.SourceHalfMonth>run.HalfMonthIndex||!ValidHash(s.SnapshotDigest)||
                s.SnapshotDigest!=ComputeSnapshotDigest(s)||s.Evidence==null||s.Relations==null||s.JobScores==null||s.JobScores.Count!=10||
                s.TendencyCounts==null||s.TendencyCounts.Count!=8||string.IsNullOrEmpty(s.TendencyVersion))
                return Fail("Ending immutable snapshot envelope differs.",out reason);
            if(!TryReadCoreSource(run,d,out var expected,out var memories,out var source,out int valid,out reason))return false;
            if(source!=s.SourceDigest||valid!=s.ValidPrimaryEvidenceCount||memories.Count!=s.Evidence.Count)
                return Fail("Ending result source history differs.",out reason);
            for(int i=0;i<expected.Count;i++)
                if(JsonUtility.ToJson(expected[i])!=JsonUtility.ToJson(s.JobScores[i]))return Fail("Ending exposure score changed.",out reason);
            for(int i=0;i<memories.Count;i++)
                if(JsonUtility.ToJson(memories[i])!=JsonUtility.ToJson(s.Evidence[i]))return Fail("Ending frozen event evidence differs.",out reason);
            var mode=ResolveScores(expected,out string first,out string second);
            if(mode!=s.ResultMode||first!=s.PrimaryJobId||second!=s.SecondaryJobId)
                return Fail("Ending mode or chosen paths differ from the frozen score.",out reason);
            if(mode==EndingResultMode.InsufficientEvidence&&valid>=18)return Fail("A full eighteen-primary run must have an eligible repeated job.",out reason);
            const string sides="EISNTFJP";var type=new StringBuilder();
            for(int i=0;i<8;i+=2)
            {
                if(s.TendencyCounts[i]<0||s.TendencyCounts[i+1]<0)return Fail("Ending tendency count is negative.",out reason);
                type.Append(s.TendencyCounts[i]==s.TendencyCounts[i+1]?'?':s.TendencyCounts[i]>s.TendencyCounts[i+1]?sides[i]:sides[i+1]);
            }
            if(type.ToString()!=s.TendencyType)return Fail("Unobserved ending tendency must stay unknown.",out reason);
            var people=new HashSet<string>(StringComparer.Ordinal);
            foreach(var r in s.Relations)if(r==null||!EndingNarrativeDefinition.Valid(r.NpcId)||!people.Add(r.NpcId)||r.Familiarity<0||r.Stage<0)
                return Fail("Invalid frozen relationship history.",out reason);
            return true;
        }
        internal static bool ValidHash(string s)=>s!=null&&s.Length==64&&s.All(c=>c>='0'&&c<='9'||c>='a'&&c<='f');
        private static bool Fail(string message,out string reason){reason=message;return false;}
    }
}
