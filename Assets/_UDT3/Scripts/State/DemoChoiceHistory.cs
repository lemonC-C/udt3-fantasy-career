using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    /// <summary>The choice and alternatives actually presented in one captured occurrence.</summary>
    [Serializable]
    public sealed class DemoChoiceObservation
    {
        public int schemaVersion = 2;
        public int halfMonthOffset;
        public int slotIndex;
        public int contentVersion;
        public string occurrenceId;
        public string questionId;
        public string choiceId;
        public string npcId;
        public string axis;
        public string side;
        public string source;
        public string sceneId;
        public string nodeId;
        public string activityId;
        public string strength;
        public string confidence;
        public string ruleVersion;
        public string origin;
        public bool forced;
        public bool availabilityKnown;
        public string[] availableChoiceIds;

        public DemoChoiceObservation Clone()
        {
            var copy = (DemoChoiceObservation)MemberwiseClone();
            copy.availableChoiceIds = availableChoiceIds == null ? null : (string[])availableChoiceIds.Clone();
            return copy;
        }
    }

    /// <summary>Optional additive save history. Legacy evidence is reconstructed outside this ledger.</summary>
    [Serializable]
    public sealed class DemoChoiceHistory
    {
        [SerializeField] private int schemaVersion;
        [SerializeField] private List<DemoChoiceObservation> observations = new List<DemoChoiceObservation>();
        [SerializeField] private List<string> excludedOccurrenceIds = new List<string>();

        public IReadOnlyList<DemoChoiceObservation> Entries => observations?.AsReadOnly();
        // JsonUtility can materialize an omitted inline object as an empty schema-0 placeholder.
        internal bool HasPayload => schemaVersion != 0 || (observations?.Count ?? 0) != 0 ||
            (excludedOccurrenceIds?.Count ?? 0) != 0;

        public static DemoChoiceHistory Create() => new DemoChoiceHistory { schemaVersion = 2 };

        public bool IsExcluded(string occurrenceId) => !string.IsNullOrWhiteSpace(occurrenceId) &&
            excludedOccurrenceIds != null && excludedOccurrenceIds.Contains(occurrenceId);

        internal bool Exclude(string occurrenceId)
        {
            if (schemaVersion != 2 || observations == null || excludedOccurrenceIds == null ||
                string.IsNullOrWhiteSpace(occurrenceId) || IsExcluded(occurrenceId)) return false;
            foreach (var existing in observations)
                if (existing == null || existing.occurrenceId == occurrenceId) return false;
            excludedOccurrenceIds.Add(occurrenceId);
            return true;
        }

        internal bool TryAdd(DemoChoiceObservation observation)
        {
            if (schemaVersion != 2 || observations == null || !IsObservationValid(observation) ||
                IsExcluded(observation.occurrenceId)) return false;
            foreach (var existing in observations)
                if (existing == null || existing.occurrenceId == observation.occurrenceId) return false;
            observations.Add(observation.Clone());
            return true;
        }

        public bool Validate()
        {
            if (!HasPayload) return true;
            if (schemaVersion != 2 || observations == null || excludedOccurrenceIds == null) return false;
            var occurrences = new HashSet<string>(StringComparer.Ordinal);
            foreach (var observation in observations)
                if (!IsObservationValid(observation) || !occurrences.Add(observation.occurrenceId)) return false;
            foreach (var occurrence in excludedOccurrenceIds)
                if (string.IsNullOrWhiteSpace(occurrence) || !occurrences.Add(occurrence)) return false;
            return true;
        }

        private static bool IsObservationValid(DemoChoiceObservation observation)
        {
            if (observation == null || observation.schemaVersion != 2 || observation.forced ||
                observation.origin != "captured" || string.IsNullOrWhiteSpace(observation.occurrenceId) ||
                string.IsNullOrWhiteSpace(observation.questionId) || string.IsNullOrWhiteSpace(observation.choiceId) ||
                string.IsNullOrEmpty(observation.side) || observation.side.Length != 1 ||
                (observation.axis != "EI" && observation.axis != "SN" &&
                 observation.axis != "TF" && observation.axis != "JP") ||
                observation.axis.IndexOf(observation.side[0]) < 0)
                return false;
            if (!observation.availabilityKnown) return true;
            if (observation.availableChoiceIds == null || observation.availableChoiceIds.Length < 2) return false;
            var alternatives = new HashSet<string>(StringComparer.Ordinal);
            foreach (var choice in observation.availableChoiceIds)
                if (string.IsNullOrWhiteSpace(choice) || !alternatives.Add(choice)) return false;
            return alternatives.Contains(observation.choiceId);
        }
    }
}
