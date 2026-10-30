using System.Collections.Generic;
using System.Globalization;
using UDT3.State;

namespace UDT3.Runtime
{
    // Unity initializes missing child fields. Presence and cardinality must be checked on the actual JSON as well.
    internal static class TrustQuestSaveEnvelope
    {
        internal static bool ValidateState(RunState run) => run != null &&
            run.SaveVersion == RunState.CurrentSaveVersion && run.TrustQuests != null &&
            run.TrustQuests.SchemaVersion == 2 && run.ValidateTrustQuestEnvelope();

        internal static bool Validate(string json, RunState run)
        {
            if (run == null) return false;
            if (run.SaveVersion < 21)
            {
                if ((run.TrustQuests != null && run.TrustQuests.HasPayload) ||
                    (run.ExplorationProgress != null && (run.ExplorationProgress.HasPayload || !ExplorationProgressState.Validate(run)))) return false;
                // A truly old JSON has no field. If present, it may only be a complete, valid empty envelope.
                if (!MemoryCardSaveEnvelope.Member(json, "trustQuests", out _)) return true;
            }
            if (!run.ValidateTrustQuestEnvelope() || !MemoryCardSaveEnvelope.Member(json, "trustQuests", out var payload) ||
                HasEncodedMemberName(payload) ||
                !Fields(payload, "schemaVersion", "inventoryRevision", "materials", "pickups", "arrivals", "completions", "pendingMemoryCardClaims", "affinityGains")) return false;
            bool current = run.SaveVersion >= 23;
            if (!MemoryCardSaveEnvelope.Member(payload, "schemaVersion", out string schema) ||
                !int.TryParse(schema, NumberStyles.None, CultureInfo.InvariantCulture, out int schemaVersion) ||
                schemaVersion != (current ? 2 : 1) || run.TrustQuests.SchemaVersion != schemaVersion) return false;
            if (current ? !Fields(payload, "plannedExplorations") :
                MemoryCardSaveEnvelope.Member(payload, "plannedExplorations", out _)) return false;
            if (!Items(payload, "materials", run.TrustQuests.Materials.Count, out var materials) ||
                !Items(payload, "pickups", run.TrustQuests.Pickups.Count, out var pickups) ||
                !Items(payload, "arrivals", run.TrustQuests.Arrivals.Count, out var arrivals) ||
                !Items(payload, "completions", run.TrustQuests.Completions.Count, out var completions) ||
                !Items(payload, "pendingMemoryCardClaims", run.TrustQuests.PendingMemoryCardClaims.Count, out var claims) ||
                !Items(payload, "affinityGains", run.TrustQuests.AffinityGains.Count, out var gains)) return false;
            foreach (var item in materials) if (!Fields(item, "resourceId", "quantity")) return false;
            foreach (var item in pickups) if (!Fields(item, "occurrenceId", "resourceId", "sourceRegionId", "quantity", "inventoryRevision", "halfMonthOffset")) return false;
            foreach (var item in arrivals)
            {
                if (!Fields(item, "questId", "sourceOccurrenceId", "definitionVersion", "halfMonthOffset", "read", "tracked", "arrivalAcknowledged")) return false;
                if (current ? !Fields(item, "definitionHash") : MemoryCardSaveEnvelope.Member(item, "definitionHash", out _)) return false;
            }
            foreach (var item in completions)
            {
                if (!Fields(item, "completionId", "questId", "npcId", "sceneId", "sessionId", "resourceId",
                    "quantityConsumed", "inventoryBefore", "inventoryAfter", "inventoryRevision", "affinityBefore", "affinityAfter",
                    "actualAffinityDelta", "halfMonthOffset", "feedbackAcknowledged")) return false;
                if (current ? !Fields(item, "definitionVersion", "definitionHash") :
                    MemoryCardSaveEnvelope.Member(item, "definitionVersion", out _) || MemoryCardSaveEnvelope.Member(item, "definitionHash", out _)) return false;
            }
            if (current)
            {
                if (!Items(payload, "plannedExplorations", run.TrustQuests.PlannedExplorations.Count, out var targets)) return false;
                foreach (var item in targets) if (!Fields(item, "halfMonthOffset", "slotIndex", "regionId")) return false;
            }
            foreach (var item in claims) if (!Fields(item, "claimId", "npcId", "sourceOccurrenceId", "affinityBefore", "affinityAfter", "halfMonthOffset")) return false;
            foreach (var item in gains) if (!Fields(item, "receiptId", "npcId", "sourceOccurrenceId", "requestedAmount", "affinityBefore",
                "affinityAfter", "actualDelta", "interactionIndex", "halfMonthOffset", "alreadyRecordedInteraction", "feedbackAcknowledged")) return false;
            return true;
        }
        private static bool Fields(string json, params string[] fields)
        {
            foreach (var field in fields) if (!MemoryCardSaveEnvelope.Member(json, field, out _)) return false;
            return true;
        }
        private static bool HasEncodedMemberName(string json)
        {
            // Match the profile envelope's literal-key boundary. An encoded new key in an old
            // payload must not look absent to Member while Unity decodes and accepts it.
            for (int cursor = 0; cursor < json.Length; cursor++)
            {
                if (json[cursor] != '"') continue;
                bool encoded = false;
                for (cursor++; cursor < json.Length; cursor++)
                {
                    if (json[cursor] == '\\') { encoded = true; cursor++; continue; }
                    if (json[cursor] == '"') break;
                }
                int next = cursor + 1;
                while (next < json.Length && char.IsWhiteSpace(json[next])) next++;
                if (encoded && next < json.Length && json[next] == ':') return true;
            }
            return false;
        }
        private static bool Items(string json, string field, int expected, out List<string> items)
        {
            items = null;
            return MemoryCardSaveEnvelope.Member(json, field, out var array) && MemoryCardSaveEnvelope.Array(array, out items) && items.Count == expected;
        }
    }
}
