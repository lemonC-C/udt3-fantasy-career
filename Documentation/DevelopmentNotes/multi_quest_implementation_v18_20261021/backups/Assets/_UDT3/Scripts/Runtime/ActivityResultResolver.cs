using System;
using System.Globalization;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>Pure presentation selection from successful receipt facts and an explicit history boundary.</summary>
    public static class ActivityResultResolver
    {
        public static string Resolve(PlanActivityCard card, int runSeed, int knownCount,
            bool completeHistory, int afterStatValue, int? beforeFatigue, int visitsThisHalfMonth = 0)
        {
            if (knownCount < 0) throw new ArgumentOutOfRangeException(nameof(knownCount));
            if (card == null || card.ResultDefinition == null) return string.Empty;
            ActivityResultDefinition data = card.ResultDefinition;
            data.Validate(!string.IsNullOrEmpty(card.PrimaryStatId.Value));
            if (data.Rule == ActivityResultRule.None || knownCount == 0) return string.Empty;
            int band = 0;
            if (data.Rule == ActivityResultRule.SeededOccurrence)
            {
                // Preserve the approved source seed label without inventing prior lessons.
                string label = runSeed.ToString(CultureInfo.InvariantCulture) + "|" + data.SelectionKey + ":" +
                    knownCount.ToString(CultureInfo.InvariantCulture);
                uint hash = 2166136261u;
                unchecked { foreach (char codeUnit in label) hash = (hash ^ codeUnit) * 16777619u; }
                var pool = data.Bands[0].Texts;
                string text = pool[(int)(hash / 4294967296.0 * pool.Count)];
                return completeHistory && knownCount > 1 && data.RepeatText.Length > 0
                    ? data.RepeatText + "\n" + text : text;
            }
            if (data.Rule == ActivityResultRule.Visit)
            {
                if (visitsThisHalfMonth <= 0) return string.Empty;
                if (visitsThisHalfMonth > card.EffectiveVisitsPerHalfMonth) return data.Bands[2].Texts[0];
                if (!completeHistory && knownCount == 1) return string.Empty;
                return data.Bands[knownCount == 1 ? 0 : 1].Texts[0];
            }
            if (data.Rule == ActivityResultRule.Practice)
            {
                // No claim about a first attempt or earlier progress when legacy history is unknown.
                if ((!completeHistory && knownCount == 1) || afterStatValue <= 0) return string.Empty;
                while (band < data.OccurrenceUpperBounds.Count && knownCount > data.OccurrenceUpperBounds[band]) band++;
                if (afterStatValue >= data.PromotionStatThreshold && band < data.Bands.Count - 1) band++;
                ActivityResultBand chosen = data.Bands[band];
                if (chosen.Texts.Count == 1) return chosen.Texts[0];
                string label = runSeed.ToString(CultureInfo.InvariantCulture) + "|" + data.SelectionKey + ":" +
                    knownCount.ToString(CultureInfo.InvariantCulture) + ":" + chosen.Key;
                // JavaScript h32: FNV-1a over UTF-16 code units, uint32 after every multiply.
                uint hash = 2166136261u;
                unchecked { foreach (char codeUnit in label) hash = (hash ^ codeUnit) * 16777619u; }
                int index = (int)(hash / 4294967296.0 * chosen.Texts.Count);
                return chosen.Texts[index];
            }
            if (!beforeFatigue.HasValue) return string.Empty;
            if (beforeFatigue.Value < 0) throw new ArgumentOutOfRangeException(nameof(beforeFatigue));
            while (band < data.FatigueThresholds.Count && beforeFatigue.Value >= data.FatigueThresholds[band]) band++;
            return data.Bands[band].Texts[0];
        }
    }
}
