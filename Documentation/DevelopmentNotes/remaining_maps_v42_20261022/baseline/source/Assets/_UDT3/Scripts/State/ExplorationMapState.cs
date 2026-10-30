using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UDT3.ExplorationPreview;

namespace UDT3.State
{
    [Serializable]
    public sealed class ExplorationMapPickup
    {
        [SerializeField] internal string occurrenceId, resourceId, sourceRegionId, cellKey;
        [SerializeField] internal int quantity = 1, stepNumber;
        public string OccurrenceId => occurrenceId;
        public string ResourceId => resourceId;
        public string SourceRegionId => sourceRegionId;
        public string CellKey => cellKey;
        public int Quantity => quantity;
        public int StepNumber => stepNumber;
    }

    /// <summary>Schema 4 position and one-time field discoveries; the shared inventory owns grants.</summary>
    [Serializable]
    public sealed class ExplorationMapState
    {
        // Unity writes a null inline class as a default object. Version zero is the
        // exact empty sentinel; InitializeManual creates the current layout version.
        [SerializeField] internal int layoutVersion, fieldId, tileX, tileY, encounterThreat;
        [SerializeField] internal List<string> surveyedCells = new List<string>();
        [SerializeField] internal List<ExplorationMapPickup> pickups = new List<ExplorationMapPickup>();
        public int LayoutVersion => layoutVersion;
        public int FieldId => fieldId;
        public PreviewMapId Field => (PreviewMapId)fieldId;
        public int TileX => tileX;
        public int TileY => tileY;
        public int EncounterThreat => encounterThreat;
        public IReadOnlyList<string> SurveyedCells => surveyedCells?.AsReadOnly();
        public IReadOnlyList<ExplorationMapPickup> Pickups => pickups?.AsReadOnly();
        internal bool IsEmpty => layoutVersion == 0 && fieldId == 0 && tileX == 0 && tileY == 0 &&
            encounterThreat == 0 && surveyedCells != null && surveyedCells.Count == 0 &&
            pickups != null && pickups.Count == 0;

        public static string CellKey(int field, int x, int y) =>
            field.ToString(CultureInfo.InvariantCulture) + ":" +
            x.ToString(CultureInfo.InvariantCulture) + ":" + y.ToString(CultureInfo.InvariantCulture);

        internal bool Validate(RunState run, ExplorationProgressState owner)
        {
            if (run?.TrustQuests == null || owner == null || (layoutVersion != 1 && layoutVersion != 2) ||
                !Walkable(fieldId, tileX, tileY) || surveyedCells == null || surveyedCells.Count < 1 ||
                surveyedCells.Count > 10001 || surveyedCells.Count > owner.MovedTiles + 1 ||
                pickups == null || pickups.Count > owner.MovedTiles || encounterThreat < 0 || encounterThreat > 13 ||
                ((owner.EncounterPending || owner.InCombat) && encounterThreat < 3)) return false;

            var surveyed = new HashSet<string>(StringComparer.Ordinal);
            foreach (string cell in surveyedCells)
                if (!TryCell(cell, out _, out _, out _) || !surveyed.Add(cell)) return false;
            if (!surveyed.Contains(CellKey(fieldId, tileX, tileY))) return false;

            string occurrencePrefix = "map:" + run.RunId + ":" +
                owner.HalfMonthOffset.ToString(CultureInfo.InvariantCulture) + ":" +
                owner.SlotIndex.ToString(CultureInfo.InvariantCulture) + ":";
            var occurrences = new HashSet<string>(StringComparer.Ordinal);
            var pickupCells = new HashSet<string>(StringComparer.Ordinal);
            long total = 0;
            foreach (var pickup in pickups)
            {
                if (pickup == null || string.IsNullOrWhiteSpace(pickup.resourceId) ||
                    !TrustQuestState.IsRegisteredExplorationRegion(pickup.sourceRegionId) ||
                    pickup.quantity != 1 || pickup.stepNumber < 1 || pickup.stepNumber > owner.MovedTiles ||
                    !surveyed.Contains(pickup.cellKey ?? "") || !pickupCells.Add(pickup.cellKey) ||
                    pickup.occurrenceId != occurrencePrefix + pickup.cellKey || !occurrences.Add(pickup.occurrenceId)) return false;
                var receipt = run.TrustQuests.FindPickup(pickup.occurrenceId);
                if (receipt == null || receipt.ResourceId != pickup.resourceId ||
                    receipt.SourceRegionId != pickup.sourceRegionId || receipt.Quantity != pickup.quantity ||
                    receipt.HalfMonthOffset != owner.HalfMonthOffset) return false;
                total += pickup.quantity;
            }
            return total == owner.CollectedQuantity;
        }

        private bool Walkable(int field, int x, int y) =>
            Enum.IsDefined(typeof(PreviewMapId), field) && ExplorationPreviewMap.IsWalkable((PreviewMapId)field, x, y, layoutVersion);

        private bool TryCell(string value, out int field, out int x, out int y)
        {
            field = x = y = 0;
            if (string.IsNullOrEmpty(value)) return false;
            string[] parts = value.Split(':');
            return parts.Length == 3 &&
                int.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out field) &&
                int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out x) &&
                int.TryParse(parts[2], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out y) &&
                value == CellKey(field, x, y) && Walkable(field, x, y);
        }
    }
}
