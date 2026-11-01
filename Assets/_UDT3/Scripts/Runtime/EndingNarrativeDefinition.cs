using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UDT3.Runtime
{
    [Serializable] public sealed class EndingNarrativeNode
    {
        public string id,eventId,title,speakerId,text,locationId,kind;
        public int phase;
        public string[] storyFlags;
    }
    [Serializable] public sealed class EndingReflectionChoice {public string id,text;}
    [Serializable] public sealed class EndingJobDefinition {public string jobId,displayName,text;}
    [Serializable] public sealed class EndingCoreOpportunity
    {public string eventId,definitionSha256;public int contentVersion;public string[] jobIds;}
    [Serializable] public sealed class EndingSourceFile {public string pageId,sha256;}
    [Serializable] public sealed class EndingNarrativeDefinition
    {
        public int schemaVersion,contentVersion,minimumDifferentCores,closeGapNumerator,closeGapDenominator;
        public string policyId,policyStatus,scoreRule,tiePresentationOrder;
        public EndingJobDefinition[] jobs;
        public EndingCoreOpportunity[] opportunities;
        public EndingReflectionChoice[] reflectionChoices;
        public EndingNarrativeNode[] c19,c20;
        public string[] requiredCast20,sourceGaps;
        public EndingSourceFile[] sourceFiles;
        [NonSerialized] private string definitionHash;
        public string DefinitionHash=>definitionHash;
        private static EndingNarrativeDefinition cached;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void ResetCache()=>cached=null;
        public static EndingNarrativeDefinition Load()
        {
            if(cached!=null)return cached;
            var resource=Resources.Load<TextAsset>("Ending/ApprovedNarrativeV1");
            if(resource==null)throw new InvalidOperationException("Approved ending resource is missing.");
            return cached=FromJson(resource.text);
        }
        public static EndingNarrativeDefinition FromJson(string text)
        {
            if(string.IsNullOrWhiteSpace(text))throw new ArgumentException("Ending definition is empty.");
            var d=JsonUtility.FromJson<EndingNarrativeDefinition>(text);d.definitionHash=Digest(text);d.Validate();return d;
        }
        public void Validate()
        {
            if(schemaVersion!=1||contentVersion!=1||policyId!="ENDING_PRIMARY_OPPORTUNITY_V1"||minimumDifferentCores!=2||
                closeGapNumerator!=3||closeGapDenominator!=200||jobs==null||jobs.Length!=10||opportunities==null||opportunities.Length!=18||
                reflectionChoices==null||reflectionChoices.Length!=3||c19==null||c20==null||c19.Length<8||c20.Length<20||
                string.IsNullOrEmpty(definitionHash)||requiredCast20==null||requiredCast20.Length!=6)
                throw new ArgumentException("Invalid ending definition contract.");
            var jobIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var j in jobs)if(j==null||!Valid(j.jobId)||j.jobId=="JOB_INVENTOR"||!Valid(j.displayName)||!Valid(j.text)||!jobIds.Add(j.jobId))
                throw new ArgumentException("Invalid current ending job.");
            var eventIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var opportunity in opportunities)
            {
                if(opportunity==null||!eventIds.Add(opportunity.eventId)||opportunity.contentVersion<=0||opportunity.jobIds==null||opportunity.jobIds.Length!=4||
                    !Valid(opportunity.definitionSha256))throw new ArgumentException("Invalid ending exposure source.");
                var local=new HashSet<string>(StringComparer.Ordinal);
                foreach(string id in opportunity.jobIds)if(!jobIds.Contains(id)||!local.Add(id))throw new ArgumentException("Invalid ending exposure job.");
            }
            for(int i=1;i<=18;i++)if(!eventIds.Contains("EV_CORE_C"+i.ToString("D2")))throw new ArgumentException("Missing Core opportunity.");
            var choiceIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var c in reflectionChoices)if(c==null||!Valid(c.id)||!Valid(c.text)||!choiceIds.Add(c.id))throw new ArgumentException("Invalid non-scoring choice.");
            var nodeIds=new HashSet<string>(StringComparer.Ordinal);int reflection=0,payA=0,payB=0;
            foreach(var list in new[]{c19,c20})foreach(var n in list)
            {
                if(n==null||!Valid(n.id)||!nodeIds.Add(n.id)||n.eventId!=(ReferenceEquals(list,c19)?"EV_CORE_C19":"EV_CORE_C20")||
                    !Valid(n.title)||n.storyFlags==null||n.phase<0||n.phase>2||
                    n.kind!="line"&&n.kind!="reflection"&&n.kind!="payoffA"&&n.kind!="payoffB")throw new ArgumentException("Invalid ending story node.");
                if(n.kind=="line"&&!Valid(n.text))throw new ArgumentException("Empty narrative line.");
                if(n.kind=="reflection")reflection++;if(n.kind=="payoffA")payA++;if(n.kind=="payoffB")payB++;
            }
            if(reflection!=1||payA!=1||payB!=1||Array.FindIndex(c20,n=>n.kind=="payoffA")>=Array.FindIndex(c20,n=>n.kind=="payoffB"))
                throw new ArgumentException("Finale phases must stay ordered.");
            foreach(string id in new[]{"PLAYER","NPC_ERASED_NAME","NPC_HATA","FRIEND_URIYA","FRIEND_DEBORAH","FRIEND_TIMOTHY"})
                if(Array.IndexOf(requiredCast20,id)<0)throw new ArgumentException("Missing canonical finale cast.");
        }
        public EndingJobDefinition FindJob(string id)=>Array.Find(jobs,j=>j.jobId==id);
        internal static bool Valid(string s)=>!string.IsNullOrWhiteSpace(s)&&s==s.Trim();
        public static string Digest(string value)
        {using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();}
    }
}
