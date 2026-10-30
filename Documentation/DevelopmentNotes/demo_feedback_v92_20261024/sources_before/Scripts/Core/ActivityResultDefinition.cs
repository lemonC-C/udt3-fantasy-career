using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    // Technical selector kinds, not content Stable IDs or gameplay rewards.
    public enum ActivityResultRule { None = 0, Practice = 1, BeforeFatigue = 2, Visit = 3, SeededOccurrence = 4 }

    [Serializable]
    public sealed class ActivityResultBand
    {
        [SerializeField] private string key;
        [SerializeField, TextArea] private string[] texts;
        public string Key => key;
        public IReadOnlyList<string> Texts => texts == null
            ? (IReadOnlyList<string>)Array.Empty<string>() : Array.AsReadOnly(texts);
    }

    /// <summary>Authored result text and numeric selection conditions. Does not award or save anything.</summary>
    [Serializable]
    public sealed class ActivityResultDefinition
    {
        [SerializeField] private ActivityResultRule rule;
        [SerializeField] private string selectionKey;
        [SerializeField] private int[] occurrenceUpperBounds;
        [SerializeField] private int promotionStatThreshold;
        [SerializeField] private int[] fatigueThresholds;
        [SerializeField] private ActivityResultBand[] bands;
        [SerializeField, TextArea] private string repeatText;
        public string RepeatText => repeatText ?? string.Empty;

        public ActivityResultRule Rule => rule;
        // Preserves the prototype's deterministic label. This is never the save's activity identity.
        public string SelectionKey => selectionKey;
        public IReadOnlyList<int> OccurrenceUpperBounds => occurrenceUpperBounds == null
            ? (IReadOnlyList<int>)Array.Empty<int>() : Array.AsReadOnly(occurrenceUpperBounds);
        public int PromotionStatThreshold => promotionStatThreshold;
        public IReadOnlyList<int> FatigueThresholds => fatigueThresholds == null
            ? (IReadOnlyList<int>)Array.Empty<int>() : Array.AsReadOnly(fatigueThresholds);
        public IReadOnlyList<ActivityResultBand> Bands => bands == null
            ? (IReadOnlyList<ActivityResultBand>)Array.Empty<ActivityResultBand>() : Array.AsReadOnly(bands);

        public void Validate(bool hasPrimaryStat)
        {
            Require(Enum.IsDefined(typeof(ActivityResultRule), rule), "Unknown result rule.");
            Require(rule == ActivityResultRule.SeededOccurrence || string.IsNullOrEmpty(repeatText),
                "Unexpected repeated occurrence text.");
            if (rule == ActivityResultRule.None)
            {
                Require(string.IsNullOrEmpty(selectionKey) && OccurrenceUpperBounds.Count == 0 &&
                    promotionStatThreshold == 0 && FatigueThresholds.Count == 0 && Bands.Count == 0,
                    "Disabled result rule contains undeclared content.");
                return;
            }
            Require(Bands.Count > 0, "Result bands are missing.");
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (ActivityResultBand band in Bands)
            {
                Require(band != null && Token(band.Key) && keys.Add(band.Key), "Invalid or duplicate result band key.");
                Require(band.Texts.Count > 0, "Result band has no text.");
                foreach (string text in band.Texts) Require(!string.IsNullOrWhiteSpace(text), "Result text is blank.");
            }
            if (rule == ActivityResultRule.Practice)
            {
                Require(hasPrimaryStat && Token(selectionKey), "Practice results require a stat and a deterministic selection key.");
                Increasing(OccurrenceUpperBounds);
                Require(Bands.Count == OccurrenceUpperBounds.Count + 1 && promotionStatThreshold > 0 &&
                    FatigueThresholds.Count == 0, "Invalid practice result conditions.");
            }
            else if (rule == ActivityResultRule.SeededOccurrence)
            {
                Require(hasPrimaryStat && Token(selectionKey) && Bands.Count == 1 &&
                    OccurrenceUpperBounds.Count == 0 && FatigueThresholds.Count == 0 && promotionStatThreshold == 0,
                    "Invalid seeded occurrence conditions.");
            }
            else if (rule == ActivityResultRule.Visit)
            {
                Require(!hasPrimaryStat && Bands.Count == 3 && string.IsNullOrEmpty(selectionKey) &&
                    OccurrenceUpperBounds.Count == 0 && FatigueThresholds.Count == 0 && promotionStatThreshold == 0,
                    "Invalid visit result conditions.");
                foreach (ActivityResultBand band in Bands) Require(band.Texts.Count == 1, "Visit band needs one source line.");
            }
            else
            {
                Increasing(FatigueThresholds);
                Require(string.IsNullOrEmpty(selectionKey) && OccurrenceUpperBounds.Count == 0 && promotionStatThreshold == 0 &&
                    Bands.Count == FatigueThresholds.Count + 1, "Invalid pre-activity fatigue conditions.");
                foreach (ActivityResultBand band in Bands)
                    Require(band.Texts.Count == 1, "A fatigue band must contain one state-based result.");
            }
        }

        private static void Increasing(IReadOnlyList<int> values)
        {
            Require(values.Count > 0, "Result thresholds are missing.");
            for (int i = 0; i < values.Count; i++)
                Require(values[i] > 0 && (i == 0 || values[i] > values[i - 1]), "Result thresholds must increase above zero.");
        }
        private static bool Token(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            foreach (char c in value) if (char.IsWhiteSpace(c)) return false;
            return true;
        }
        private static void Require(bool condition, string reason)
        { if (!condition) throw new InvalidOperationException("Activity result definition: " + reason); }
    }
}
