using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.Runtime
{
    public enum MemoryCaptureResult { Captured, AlreadyOwned, SceneAlreadyCaptured, InvalidRequest, UnknownRoute }

    [Serializable]
    public sealed class CapturedMemory
    {
        [SerializeField] private string cardId, routeId, sceneOccurrenceId, completionEvidenceId;
        [SerializeField] private CombatVector imprint;
        public string CardId => cardId;
        public string RouteId => routeId;
        public string SceneOccurrenceId => sceneOccurrenceId;
        public string CompletionEvidenceId => completionEvidenceId;
        public CombatVector Imprint => imprint;
        [SerializeField] private MemoryImprintPolicy imprintPolicy;
        public MemoryImprintPolicy ImprintPolicy => imprintPolicy;
        internal bool IsValid => RunMemoryCollection.Valid(cardId) && RunMemoryCollection.Valid(routeId) &&
            RunMemoryCollection.Valid(sceneOccurrenceId) && RunMemoryCollection.Valid(completionEvidenceId) &&
            MemoryImprintRules.IsValid(imprint,imprintPolicy);
        internal CapturedMemory(string card, string route, string occurrence, string evidence, CombatVector values,MemoryImprintPolicy policy)
        { cardId=card; routeId=route; sceneOccurrenceId=occurrence; completionEvidenceId=evidence; imprint=values;imprintPolicy=policy; }
    }

    // Run-scoped acquisition ledger. Only an eligible, completed scene caller may submit a capture.
    // Saved IDs/Imprint are authoritative; current content/stats never rewrite old memories.
    [Serializable]
    public sealed class RunMemoryCollection
    {
        [SerializeField] private List<CapturedMemory> entries = new List<CapturedMemory>();
        public IReadOnlyList<CapturedMemory> Entries => entries?.AsReadOnly();
        [SerializeField] private string[] equippedCardIds=new string[8];
        [SerializeField] private List<string> seenCardIds=new List<string>();
        public IReadOnlyList<string> EquippedCardIds => Array.AsReadOnly(equippedCardIds);
        public IReadOnlyList<string> SeenCardIds => seenCardIds.AsReadOnly();
        public bool HasUnread => entries.Exists(x=>!seenCardIds.Contains(x.CardId));
        public bool IsUnread(string id)=>Find(id)!=null && !seenCardIds.Contains(id);
        public CapturedMemory Find(string id)=>entries?.Find(x=>x.CardId==id);
        public bool IsEquipped(string id)=>Array.IndexOf(equippedCardIds,id)>=0;
        public void MarkAllSeen(){foreach(var item in entries)if(!seenCardIds.Contains(item.CardId))seenCardIds.Add(item.CardId);}
        public bool TryToggle(string id){
            if(!ValidateEnvelope() || Find(id)==null)return false;
            int existing=Array.IndexOf(equippedCardIds,id);
            if(existing>=0){equippedCardIds[existing]=null;return true;}
            int slot=Array.FindIndex(equippedCardIds,string.IsNullOrEmpty);
            if(slot<0)return false;equippedCardIds[slot]=id;return true;
        }
        internal bool ValidateLegacyEnvelope()=>ValidateEnvelope() && Array.TrueForAll(equippedCardIds,string.IsNullOrEmpty) && seenCardIds.Count==0 && entries.TrueForAll(x=>x.ImprintPolicy==MemoryImprintPolicy.StandardFive);

        public bool ValidateEnvelope()
        {
            if (entries == null || equippedCardIds==null || equippedCardIds.Length!=8 || seenCardIds==null) return false;
            var cards = new HashSet<string>(StringComparer.Ordinal);
            var scenes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in entries)
                if (entry == null || !entry.IsValid || !cards.Add(entry.CardId) || !scenes.Add(entry.SceneOccurrenceId)) return false;
            var equipped=new HashSet<string>(StringComparer.Ordinal);
            foreach(string id in equippedCardIds)if(!string.IsNullOrEmpty(id) && (!cards.Contains(id)||!equipped.Add(id)))return false;
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(string id in seenCardIds)if(!Valid(id)||!cards.Contains(id)||!seen.Add(id))return false;
            return true;
        }
        public MemoryCaptureResult TryCapture(MemoryCardContent content, string routeId, string sceneOccurrenceId,
            string completionEvidenceId, out CapturedMemory memory)
        {
            memory = null;
            if (content == null || !Valid(routeId) || !Valid(sceneOccurrenceId) || !Valid(completionEvidenceId) ||
                !ValidateEnvelope()) return MemoryCaptureResult.InvalidRequest;
            MemoryCaptureRoute route = null;
            foreach (var candidate in content.Routes) if (candidate.Id == routeId) { route=candidate; break; }
            if (route == null) return MemoryCaptureResult.UnknownRoute;
            foreach (var entry in entries)
                if (entry.CardId == content.Id) { memory=entry; return MemoryCaptureResult.AlreadyOwned; }
            foreach (var entry in entries)
                if (entry.SceneOccurrenceId == sceneOccurrenceId) return MemoryCaptureResult.SceneAlreadyCaptured;
            memory = new CapturedMemory(content.Id, route.Id, sceneOccurrenceId, completionEvidenceId, route.Imprint,route.Policy);
            entries.Add(memory);
            return MemoryCaptureResult.Captured;
        }
        internal static bool Valid(string id) => !string.IsNullOrWhiteSpace(id) && id == id.Trim();
    }
}
