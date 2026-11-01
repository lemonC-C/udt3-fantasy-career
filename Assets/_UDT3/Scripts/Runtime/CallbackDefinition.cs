using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UDT3.Runtime
{
    [Serializable] public sealed class CallbackSourceRow{public string text,source;public int page,line;}
    [Serializable] public sealed class CallbackLine
    {public string speakerId,speakerLabel,text,source;public bool narration;public int sourceRow,page,line;}
    [Serializable] public sealed class CallbackCoreProof
    {public string eventId,openingNodeId,definitionSha256;public int contentVersion;public string[] witnessLines;public bool requiresFreshOrCleanRestartReceipt;}
    [Serializable] public sealed class CallbackVisitActivity{public string npcId,activityId;}
    [Serializable] public sealed class CallbackRewardContract{public int xp,gold,familiarity,trust,jobEvidence,styleEvidence;}
    [Serializable] public sealed class CallbackDefinition
    {
        public string id,npcId,activityId,title,sourceNotice,policyStatus,conservativeReason,selectionPolicy;
        public bool automaticCurrentCoreWitness;
        public CallbackSourceRow[] sourceRows,conditionRows;
        public CallbackCoreProof coreProof;
        public string[] referencedCoreIds,requiredSourceTags,forbiddenTags,requiredSceneIds,requiredContextFacts;
        public CallbackLine[] lines,deferredVariantLines;
    }
    [Serializable] public sealed class CallbackCatalog
    {
        public int schemaVersion,contentVersion;public string policyId,sourceInventorySha256,sourceDocumentSha256,declaration;
        public CallbackVisitActivity[] visitActivities;public CallbackDefinition[] callbacks;public CallbackRewardContract rewards;
        [NonSerialized] private string definitionHash;
        public string DefinitionHash=>definitionHash;
        private static CallbackCatalog cached;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void ResetCache()=>cached=null;
        public static CallbackCatalog Load()
        {
            if(cached!=null)return cached;var asset=Resources.Load<TextAsset>("Callbacks/ApprovedSourceV1");
            if(asset==null)throw new InvalidOperationException("Callback source resource is missing.");
            return cached=FromJson(asset.text);
        }
        public static CallbackCatalog FromJson(string json)
        {
            if(string.IsNullOrWhiteSpace(json))throw new ArgumentException("Callback source is empty.");
            var d=JsonUtility.FromJson<CallbackCatalog>(json);d.definitionHash=Digest(json);d.Validate();return d;
        }
        public CallbackDefinition Find(string id)
        {if(callbacks!=null)foreach(var d in callbacks)if(d.id==id)return d;return null;}
        public string NpcForVisit(string activity)
        {if(visitActivities!=null)foreach(var v in visitActivities)if(v.activityId==activity)return v.npcId;return "";}
        public void Validate()
        {
            if(schemaVersion!=1||contentVersion!=1||policyId!="CALLBACK_SOURCE_CONSERVATIVE_V1_20261102"||
                callbacks==null||callbacks.Length!=96||visitActivities==null||visitActivities.Length!=13||rewards==null||
                rewards.xp!=0||rewards.gold!=0||rewards.familiarity!=0||rewards.trust!=0||rewards.jobEvidence!=0||rewards.styleEvidence!=0||
                !Valid(definitionHash)||!Valid(sourceInventorySha256)||!Valid(sourceDocumentSha256))throw new ArgumentException("Invalid callback catalog.");
            var ids=new HashSet<string>(StringComparer.Ordinal);int automatic=0;
            foreach(var d in callbacks)
            {
                if(d==null||!Valid(d.id)||!ids.Add(d.id)||!Valid(d.npcId)||NpcForVisit(d.activityId)!=d.npcId||!Valid(d.title)||
                    d.sourceRows==null||d.sourceRows.Length==0||d.conditionRows==null||d.lines==null||d.lines.Length==0||
                    d.deferredVariantLines==null||d.requiredSourceTags==null||d.forbiddenTags==null||d.requiredSceneIds==null||
                    d.requiredContextFacts==null||d.referencedCoreIds==null)throw new ArgumentException("Invalid callback source entry.");
                foreach(var line in d.lines)
                    if(line==null||!Valid(line.text)||!Valid(line.speakerLabel)||line.sourceRow<0||line.sourceRow>=d.sourceRows.Length||
                        !Valid(line.source)||line.page<0||line.line<0||!MatchesSourceRow(d,line))
                        throw new ArgumentException("Invalid callback source line: "+d.id+" / row "+(line?.sourceRow??-1));
                if(d.automaticCurrentCoreWitness)
                {
                    automatic++;var p=d.coreProof;
                    if(p==null||!Valid(p.eventId)||p.contentVersion<1||!Valid(p.openingNodeId)||!Valid(p.definitionSha256)||
                        p.witnessLines==null||p.witnessLines.Length==0||!p.requiresFreshOrCleanRestartReceipt||
                        d.requiredContextFacts.Length!=0)throw new ArgumentException("Invalid Core witness proof.");
                }
                else if(d.requiredContextFacts.Length==0)throw new ArgumentException("Unmodeled scene needs positive context facts.");
            }
            if(automatic!=8)throw new ArgumentException("Callback witness contract changed without versioning.");
        }
        private static bool MatchesSourceRow(CallbackDefinition definition,CallbackLine line)
        {
            // The original PDF extractor uses zero-based line numbers; text sources
            // use page 0 because they have no pages. Preserve that exact provenance.
            var row=definition.sourceRows[line.sourceRow];
            if(row==null||row.source!=line.source||row.page!=line.page||row.line!=line.line||row.text==null)return false;
            int pipe=row.text.IndexOf('|');
            string expected=pipe>=0?row.text.Substring(pipe+1).Trim():
                line.sourceRow+1<definition.sourceRows.Length?definition.sourceRows[line.sourceRow+1]?.text?.Trim():null;
            return expected==line.text;
        }
        internal static bool Valid(string s)=>!string.IsNullOrWhiteSpace(s)&&s==s.Trim();
        public static string Digest(string text)
        {using(var sha=SHA256.Create()){var b=sha.ComputeHash(Encoding.UTF8.GetBytes(text??""));return BitConverter.ToString(b).Replace("-","").ToLowerInvariant();}}
    }
}
