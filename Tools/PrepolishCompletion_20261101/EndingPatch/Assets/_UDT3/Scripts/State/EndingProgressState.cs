using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    public enum EndingSequencePhase { NotStarted, C19, C19Complete, C20, Result, Completed }
    public enum EndingResultMode { SinglePath, CloseTwoPaths, InsufficientEvidence }

    [Serializable] public sealed class EndingJobScore
    {
        [SerializeField] private string jobId;
        [SerializeField] private int selected, opportunity, lastSelectedCore;
        public string JobId=>jobId; public int Selected=>selected; public int Opportunity=>opportunity;
        public int LastSelectedCore=>lastSelectedCore;
        public bool Eligible=>selected>=2;
        public double Affinity=>(selected+1d)/(opportunity+4d);
        public EndingJobScore(string id,int count,int opportunities,int last)
        {if(string.IsNullOrWhiteSpace(id)||count<0||opportunities<0||count>opportunities||opportunities>18||last<0||last>18)
                throw new ArgumentException("Invalid immutable ending score.");jobId=id;selected=count;opportunity=opportunities;lastSelectedCore=last;}
    }
    [Serializable] public sealed class EndingEvidence
    {
        [SerializeField] private string eventId,jobId,responsibilityId,resultId,styleSide,statDepth,statId;
        [SerializeField] private int completedHalf;
        public string EventId=>eventId;public string JobId=>jobId;public string ResultId=>resultId;
        public string ResponsibilityId=>responsibilityId;public string StyleSide=>styleSide;
        public string StatDepth=>statDepth;public string StatId=>statId;public int CompletedHalf=>completedHalf;
        internal EndingEvidence(EventMemoryRecord r)
        {eventId=r.EventId.Value;jobId=r.PrimaryJobId.Value;responsibilityId=r.ChosenResponsibilityId.Value;
            resultId=r.ResultStateId.Value;styleSide=r.StyleSide.Value;statDepth=r.StatDepthReached.Value;
            statId=r.StatIdUsed.Value;completedHalf=r.CompletedAtHalfMonthIndex;}
    }
    [Serializable] public sealed class EndingRelation
    {
        [SerializeField] private string npcId;
        [SerializeField] private int familiarity,stage;
        public string NpcId=>npcId;public int Familiarity=>familiarity;public int Stage=>stage;
        internal EndingRelation(string id,int value,int level){npcId=id;familiarity=value;stage=level;}
    }
    [Serializable] public sealed class EndingSnapshot
    {
        [SerializeField] private int schemaVersion=1,sourceHalfMonth,validPrimaryEvidenceCount;
        [SerializeField] private string runId,definitionHash,sourceDigest,snapshotDigest,policyId;
        [SerializeField] private EndingResultMode resultMode;
        [SerializeField] private string primaryJobId,secondaryJobId,tendencyType,tendencyVersion;
        [SerializeField] private int[] tendencyCounts;
        [SerializeField] private List<EndingJobScore> jobScores;
        [SerializeField] private List<EndingEvidence> evidence;
        [SerializeField] private List<EndingRelation> relations;
        public int SchemaVersion=>schemaVersion;public int SourceHalfMonth=>sourceHalfMonth;
        public int ValidPrimaryEvidenceCount=>validPrimaryEvidenceCount;public string RunId=>runId;
        public string DefinitionHash=>definitionHash;public string SourceDigest=>sourceDigest;
        public string SnapshotDigest=>snapshotDigest;public string PolicyId=>policyId;
        public EndingResultMode ResultMode=>resultMode;public string PrimaryJobId=>primaryJobId;
        public string SecondaryJobId=>secondaryJobId;public string TendencyType=>tendencyType;
        public string TendencyVersion=>tendencyVersion;
        public IReadOnlyList<int> TendencyCounts=>tendencyCounts==null?null:Array.AsReadOnly(tendencyCounts);
        public IReadOnlyList<EndingJobScore> JobScores=>jobScores?.AsReadOnly();
        public IReadOnlyList<EndingEvidence> Evidence=>evidence?.AsReadOnly();
        public IReadOnlyList<EndingRelation> Relations=>relations?.AsReadOnly();
        internal EndingSnapshot(string owner,int half,string definition,string source,string policy,
            EndingResultMode mode,string first,string second,int valid,string tendency,string version,
            int[] counts,List<EndingJobScore> scores,List<EndingEvidence> records,List<EndingRelation> people)
        {runId=owner;sourceHalfMonth=half;definitionHash=definition;sourceDigest=source;policyId=policy;
            resultMode=mode;primaryJobId=first;secondaryJobId=second;validPrimaryEvidenceCount=valid;
            tendencyType=tendency;tendencyVersion=version;tendencyCounts=(int[])counts.Clone();
            jobScores=scores;evidence=records;relations=people;}
        internal void Seal(string digest){if(!string.IsNullOrEmpty(snapshotDigest))throw new InvalidOperationException("Ending result is already sealed.");snapshotDigest=digest;}
    }
    [Serializable] public sealed class FinalePayoffRecord
    {
        [SerializeField] private string jobId,sceneId,snapshotDigest;
        [SerializeField] private int phase;
        public string JobId=>jobId;public string SceneId=>sceneId;public string SnapshotDigest=>snapshotDigest;
        public int Phase=>phase;
        internal FinalePayoffRecord(string job,string scene,int part,string digest)
        {jobId=job;sceneId=scene;phase=part;snapshotDigest=digest;}
    }
    [Serializable] public sealed class EndingProgressState
    {
        [SerializeField] internal int schemaVersion=1;
        [SerializeField] internal string runId,nodeId,reflectionChoiceId,definitionHash;
        [SerializeField] internal EndingSequencePhase phase;
        [SerializeField] internal int c19Half=-1,c20Half=-1,completedHalf=-1;
        [SerializeField] internal List<string> visitedNodes=new List<string>();
        [SerializeField] internal List<string> storyFlags=new List<string>();
        // Unity JsonUtility materializes null inline serializable classes as zero-value
        // objects. A 0/1 collection represents absence without a phantom snapshot.
        [SerializeField] internal List<EndingSnapshot> endingSnapshots=new List<EndingSnapshot>();
        internal EndingSnapshot endingSnapshot
        {
            get=>endingSnapshots!=null&&endingSnapshots.Count==1?endingSnapshots[0]:null;
            set
            {
                if(value==null)throw new ArgumentNullException(nameof(value));
                if(endingSnapshots==null||endingSnapshots.Count!=0)
                    throw new InvalidOperationException("Ending snapshot cannot be replaced.");
                endingSnapshots.Add(value);
            }
        }
        [SerializeField] internal List<FinalePayoffRecord> shownPayoffs=new List<FinalePayoffRecord>();
        public int SchemaVersion=>schemaVersion;public string RunId=>runId;public string NodeId=>nodeId;
        public string ReflectionChoiceId=>reflectionChoiceId;public string DefinitionHash=>definitionHash;
        public EndingSequencePhase Phase=>phase;public int C19Half=>c19Half;public int C20Half=>c20Half;
        public int CompletedHalf=>completedHalf;public EndingSnapshot Snapshot=>endingSnapshot;
        public bool C19Completed=>phase>=EndingSequencePhase.C19Complete;
        public bool C20Completed=>phase>=EndingSequencePhase.Result;
        public bool ResultsAcknowledged=>phase==EndingSequencePhase.Completed;
        public bool IsNarrativeActive=>phase==EndingSequencePhase.C19||phase==EndingSequencePhase.C20;
        public IReadOnlyList<string> VisitedNodes=>visitedNodes?.AsReadOnly();
        public IReadOnlyList<string> StoryFlags=>storyFlags?.AsReadOnly();
        public IReadOnlyList<FinalePayoffRecord> ShownPayoffs=>shownPayoffs?.AsReadOnly();
        public bool HasPayload=>phase!=EndingSequencePhase.NotStarted||!string.IsNullOrEmpty(runId)||
            !string.IsNullOrEmpty(nodeId)||!string.IsNullOrEmpty(reflectionChoiceId)||!string.IsNullOrEmpty(definitionHash)||
            c19Half!=-1||c20Half!=-1||completedHalf!=-1||(endingSnapshots?.Count??0)>0||
            (visitedNodes?.Count??0)>0||(storyFlags?.Count??0)>0||(shownPayoffs?.Count??0)>0;
        public static EndingProgressState CreateEmpty()=>new EndingProgressState();
    }
}
