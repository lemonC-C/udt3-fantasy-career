using UDT3.State;
namespace UDT3.Runtime
{
    internal static class ExplorationSaveEnvelope
    {
        internal static bool Validate(string json, RunState run)
        {
            if (!MemoryCardSaveEnvelope.Member(json, "explorationProgress", out var payload) || payload == "null" ||
                !ExplorationProgressState.Validate(run) || !ExplorationXpPolicy.ValidateRawProgress(payload, run)) return false;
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
            bool hasMap = MemoryCardSaveEnvelope.Member(payload, "manualMap", out var map);
            if (run.SaveVersion <= 22) return !hasMap;
            if (!run.ExplorationProgress.UsesManualMap)
            {
                if (!hasMap || map == "null") return true;
                // A null inline class is emitted by Unity as this complete, exact
                // sentinel. Keep meaningful injected data visible to state validation.
                return run.ExplorationProgress.manualMap?.IsEmpty == true &&
                    Fields(map, "layoutVersion", "fieldId", "tileX", "tileY", "encounterThreat", "surveyedCells", "pickups") &&
                    MemoryCardSaveEnvelope.Member(map, "surveyedCells", out var emptyCells) &&
                    MemoryCardSaveEnvelope.Array(emptyCells, out var emptySurvey) && emptySurvey.Count == 0 &&
                    MemoryCardSaveEnvelope.Member(map, "pickups", out var emptyPickups) &&
                    MemoryCardSaveEnvelope.Array(emptyPickups, out var emptyDiscoveries) && emptyDiscoveries.Count == 0;
            }
            if (!hasMap || map == "null" || !Fields(map, "layoutVersion", "fieldId", "tileX", "tileY",
                "encounterThreat", "surveyedCells", "pickups") ||
                !MemoryCardSaveEnvelope.Member(map, "surveyedCells", out var cells) ||
                !MemoryCardSaveEnvelope.Array(cells, out var surveyed) ||
                surveyed.Count != run.ExplorationProgress.MapState.SurveyedCells.Count ||
                !MemoryCardSaveEnvelope.Member(map, "pickups", out var pickups) ||
                !MemoryCardSaveEnvelope.Array(pickups, out var discoveries) ||
                discoveries.Count != run.ExplorationProgress.MapState.Pickups.Count) return false;
            foreach (var discovery in discoveries)
                if (!Fields(discovery, "occurrenceId", "resourceId", "sourceRegionId", "cellKey", "quantity", "stepNumber")) return false;
            return true;
        }

        private static bool Fields(string json, params string[] fields)
        {
            foreach (string field in fields)
                if (!MemoryCardSaveEnvelope.Member(json, field, out _)) return false;
            return true;
        }
    }
}
