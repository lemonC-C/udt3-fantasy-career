using System;
using System.Globalization;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>Presentation-only variation from explicit saved occurrence and displayed day facts.</summary>
    public static class ActivityExecutionTextResolver
    {
        public static string Resolve(PlanActivityCard card, int runSeed, int knownCount, int dayNumber)
        {
            if (knownCount < 1) throw new ArgumentOutOfRangeException(nameof(knownCount));
            if (dayNumber < 1) throw new ArgumentOutOfRangeException(nameof(dayNumber));
            if (card == null) return string.Empty;
            var variants = card.ExecutionVariants;
            if (variants.Count == 0) return card.ExecutionDescription;

            string label = runSeed.ToString(CultureInfo.InvariantCulture) + "|execution:" + card.ActivityId.Value;
            uint hash = 2166136261u;
            unchecked { foreach (char codeUnit in label) hash = (hash ^ codeUnit) * 16777619u; }
            // Cycling avoids duplicate descriptions within a four-day activity when four lines exist.
            // The next occurrence rotates the starting line without consuming randomness or writing a save.
            int index = (int)((hash % (uint)variants.Count + knownCount - 1L + dayNumber - 1L) % variants.Count);
            return variants[index];
        }
    }
}
