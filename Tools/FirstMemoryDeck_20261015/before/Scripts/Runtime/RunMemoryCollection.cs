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
        internal bool IsValid => RunMemoryCollection.Valid(cardId) && RunMemoryCollection.Valid(routeId) &&
            RunMemoryCollection.Valid(sceneOccurrenceId) && RunMemoryCollection.Valid(completionEvidenceId) &&
            imprint.IsNonNegative && imprint.Total == 5;
        internal CapturedMemory(string card, string route, string occurrence, string evidence, CombatVector values)
        { cardId=card; routeId=route; sceneOccurrenceId=occurrence; completionEvidenceId=evidence; imprint=values; }
    }

    // Run-scoped acquisition ledger. Only an eligible, completed scene caller may submit a capture.
    // Saved IDs/Imprint are authoritative; current content/stats never rewrite old memories.
    [Serializable]
    public sealed class RunMemoryCollection
    {
        [SerializeField] private List<CapturedMemory> entries = new List<CapturedMemory>();
        public IReadOnlyList<CapturedMemory> Entries => entries?.AsReadOnly();
        public bool ValidateEnvelope()
        {
            if (entries == null) return false;
            var cards = new HashSet<string>(StringComparer.Ordinal);
            var scenes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in entries)
                if (entry == null || !entry.IsValid || !cards.Add(entry.CardId) || !scenes.Add(entry.SceneOccurrenceId)) return false;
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
            memory = new CapturedMemory(content.Id, route.Id, sceneOccurrenceId, completionEvidenceId, route.Imprint);
            entries.Add(memory);
            return MemoryCaptureResult.Captured;
        }
        internal static bool Valid(string id) => !string.IsNullOrWhiteSpace(id) && id == id.Trim();
    }
}
