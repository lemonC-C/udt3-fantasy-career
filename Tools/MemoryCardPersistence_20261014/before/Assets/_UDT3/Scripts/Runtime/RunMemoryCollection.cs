using System;
using System.Collections.Generic;
using UDT3.Core;

namespace UDT3.Runtime
{
    public enum MemoryCaptureResult { Captured, AlreadyOwned, SceneAlreadyCaptured, InvalidRequest, UnknownRoute }
    public sealed class CapturedMemory
    {
        public string CardId { get; }
        public string RouteId { get; }
        public string SceneOccurrenceId { get; }
        public string CompletionEvidenceId { get; }
        public CombatVector Imprint { get; }
        internal CapturedMemory(string card,string route,string occurrence,string evidence,CombatVector imprint)
        {CardId=card;RouteId=route;SceneOccurrenceId=occurrence;CompletionEvidenceId=evidence;Imprint=imprint;}
    }
    // One instance per run. In-memory foundation only: not registered in RunState or Save.
    // The caller must resolve eligibility and candidate priority from actual completed scene evidence.
    public sealed class RunMemoryCollection
    {
        private readonly List<CapturedMemory> entries=new List<CapturedMemory>();
        private readonly Dictionary<string,CapturedMemory> cards=new Dictionary<string,CapturedMemory>(StringComparer.Ordinal);
        private readonly HashSet<string> scenes=new HashSet<string>(StringComparer.Ordinal);
        public IReadOnlyList<CapturedMemory> Entries { get; }
        public RunMemoryCollection(){Entries=entries.AsReadOnly();}
        public MemoryCaptureResult TryCapture(MemoryCardContent content,string routeId,string sceneOccurrenceId,
            string completionEvidenceId,out CapturedMemory memory)
        {
            memory=null;
            if(content==null || !Valid(routeId) || !Valid(sceneOccurrenceId) || !Valid(completionEvidenceId))return MemoryCaptureResult.InvalidRequest;
            MemoryCaptureRoute route=null;
            foreach(var candidate in content.Routes)if(candidate.Id==routeId){route=candidate;break;}
            if(route==null)return MemoryCaptureResult.UnknownRoute;
            if(cards.TryGetValue(content.Id,out memory))return MemoryCaptureResult.AlreadyOwned;
            if(scenes.Contains(sceneOccurrenceId))return MemoryCaptureResult.SceneAlreadyCaptured;
            memory=new CapturedMemory(content.Id,route.Id,sceneOccurrenceId,completionEvidenceId,route.Imprint);
            cards.Add(content.Id,memory);scenes.Add(sceneOccurrenceId);entries.Add(memory);
            return MemoryCaptureResult.Captured;
        }
        private static bool Valid(string id)=>!string.IsNullOrWhiteSpace(id)&&id==id.Trim();
    }
}
