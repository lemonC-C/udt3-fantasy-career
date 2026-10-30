using UDT3.State;
namespace UDT3.Runtime
{
    internal static class ExplorationSaveEnvelope
    {
        internal static bool Validate(string json, RunState run)
        {
            if (!MemoryCardSaveEnvelope.Member(json, "explorationProgress", out var payload) || payload == "null" ||
                !ExplorationProgressState.Validate(run)) return false;
            foreach (string field in new[] { "regionId", "resourceId", "resourceName", "unit", "collectedQuantity" })
            {
                bool present = MemoryCardSaveEnvelope.Member(payload, field, out _);
                // A version label cannot turn a current regional checkpoint into a genuine old W1 checkpoint.
                if (run.SaveVersion <= 22 ? present : !present) return false;
            }
            foreach (string field in new[] { "schemaVersion", "halfMonthOffset", "slotIndex", "totalHours", "movedTiles",
                "maximumMargin", "marginTenths", "collectedGrassTotal", "campCount", "rngState", "encounters", "runId",
                "lastEventText", "definitionJson", "elapsedHours", "execution", "insight", "connection", "combatBases",
                "phase", "lastOutcome", "combatDecisions", "combatAwaitingAdvance" })
                if (!MemoryCardSaveEnvelope.Member(payload, field, out _)) return false;
            if (!MemoryCardSaveEnvelope.Member(payload, "combatDecisions", out var commands) ||
                !MemoryCardSaveEnvelope.Array(commands, out var entries)) return false;
            foreach (var entry in entries)
                if (!MemoryCardSaveEnvelope.Member(entry, "axis", out _) || !MemoryCardSaveEnvelope.Member(entry, "cardIndex", out _)) return false;
            if (!MemoryCardSaveEnvelope.Member(payload, "combatBases", out var bases)) return false;
            foreach (string axis in new[] { "execution", "insight", "connection" })
                if (!MemoryCardSaveEnvelope.Member(bases, axis, out _)) return false;
            return true;
        }
    }
}
