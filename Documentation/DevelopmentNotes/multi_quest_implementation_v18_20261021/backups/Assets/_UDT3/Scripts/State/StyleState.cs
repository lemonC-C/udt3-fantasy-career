using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class StyleState
    {
        public const string AddResultAdded = "ADDED";
        public const string AddResultDuplicateOperation = "DUPLICATE_OPERATION";
        public const string AddResultEventAlreadyHasStyle = "EVENT_ALREADY_HAS_STYLE";

        [SerializeField] private List<StyleCountEntry> counts =
            new List<StyleCountEntry>();

        [SerializeField] private List<StyleObservationRecord> observations =
            new List<StyleObservationRecord>();

        // Save15 preserves obsolete observations; only observations contribute to current counts.
        [SerializeField] private List<StyleObservationRecord> historicalObservations =
            new List<StyleObservationRecord>();

        public IReadOnlyList<StyleCountEntry> Counts => counts;
        public IReadOnlyList<StyleObservationRecord> Observations => observations;
        public IReadOnlyList<StyleObservationRecord> HistoricalObservations => historicalObservations;
        internal bool HasHistoricalPayload => historicalObservations != null && historicalObservations.Count != 0;
        internal void InitializeLegacyHistory() => historicalObservations = new List<StyleObservationRecord>();

        internal bool ValidateHistoryEnvelope()
        {
            if (observations == null || historicalObservations == null || counts == null) return false;
            var operations = new HashSet<string>(StringComparer.Ordinal);
            var events = new HashSet<string>(StringComparer.Ordinal);
            foreach (var record in observations)
                if (!IsRecordValid(record) || !operations.Add(record.OperationId.Value) || !events.Add(record.EventId.Value))
                    return false;
            foreach (var record in historicalObservations)
                if (!IsRecordValid(record)) return false;
            return true;
        }

        private static bool IsRecordValid(StyleObservationRecord record) => record != null &&
            !string.IsNullOrWhiteSpace(record.OperationId.Value) && !string.IsNullOrWhiteSpace(record.EventId.Value) &&
            !string.IsNullOrWhiteSpace(record.StyleChoiceId.Value) && !string.IsNullOrWhiteSpace(record.Axis.Value) &&
            !string.IsNullOrWhiteSpace(record.Side.Value) && record.Weight == 1;

        internal void ArchiveObservation(StyleObservationRecord record)
        {
            if (!observations.Remove(record)) throw new InvalidOperationException("The planned style receipt is no longer current.");
            historicalObservations.Add(record);
        }

        internal void RebuildCounts()
        {
            var rebuilt = CreateEmpty().counts;
            foreach (var observation in observations)
            {
                var entry = rebuilt.Find(item => item.StyleSide.Value == observation.Side.Value);
                if (entry != null) entry.AddOne();
            }
            counts = rebuilt;
        }

        public static StyleState CreateEmpty()
        {
            StyleState state = new StyleState();

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_E"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_I"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_S"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_N"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_T"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_F"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_J"), 0));

            state.counts.Add(
                new StyleCountEntry(
                    new StableId("STYLE_P"), 0));

            return state;
        }

        public bool TryAddObservation(
            StableId operationId,
            StableId eventId,
            StableId styleChoiceId,
            StableId axis,
            StableId side,
            out string resultCode)
        {
            for (int i = 0; i < observations.Count; i++)
            {
                StyleObservationRecord existing =
                    observations[i];

                if (existing == null)
                {
                    continue;
                }

                if (existing.OperationId.Value ==
                    operationId.Value)
                {
                    resultCode =
                        AddResultDuplicateOperation;

                    return false;
                }
            }

            for (int i = 0; i < observations.Count; i++)
            {
                StyleObservationRecord existing =
                    observations[i];

                if (existing == null)
                {
                    continue;
                }

                if (existing.EventId.Value ==
                    eventId.Value)
                {
                    resultCode =
                        AddResultEventAlreadyHasStyle;

                    return false;
                }
            }

            observations.Add(
                new StyleObservationRecord(
                    operationId,
                    eventId,
                    styleChoiceId,
                    axis,
                    side,
                    1));

            StyleCountEntry countEntry =
                FindCountEntry(
                    side.Value);

            if (countEntry != null)
            {
                countEntry.AddOne();
            }

            resultCode =
                AddResultAdded;

            return true;
        }

        public int GetCount(
            string styleSide)
        {
            StyleCountEntry entry =
                FindCountEntry(styleSide);

            return entry == null
                ? 0
                : entry.Count;
        }

        private StyleCountEntry FindCountEntry(
            string styleSide)
        {
            for (int i = 0; i < counts.Count; i++)
            {
                StyleCountEntry entry =
                    counts[i];

                if (entry != null &&
                    entry.StyleSide.Value ==
                    styleSide)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
