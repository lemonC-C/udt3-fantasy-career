using System;

namespace UDT3.Runtime
{
    /// <summary>
    /// Pure growth arithmetic from value 10. Does not grant XP, mutate player state,
    /// or choose how XP beyond the cap is stored, discarded, or converted.
    /// </summary>
    public static class StatGrowthCalculator
    {
        public const int StartingValue = 10;
        public const int MaximumValue = 100;

        /// <summary>XP required for the next +1 value. There is no next value at the cap.</summary>
        public static int NextXp(int value) => NextXp(value, ProgressionProfiles.Legacy);

        public static int NextXp(int value, ProgressionProfile profile)
        {
            profile = profile ?? ProgressionProfiles.Legacy;
            if (value < StartingValue || value >= MaximumValue)
                throw new ArgumentOutOfRangeException(nameof(value), "A next-value cost requires a value from 10 to 99.");
            return profile.BaseCost + (value - StartingValue) / profile.StepSize;
        }

        /// <summary>Evaluate nonnegative total XP accumulated from the starting value.</summary>
        public static StatGrowthResult Evaluate(long totalXp) => Evaluate(totalXp, ProgressionProfiles.Legacy);

        public static StatGrowthResult Evaluate(long totalXp, ProgressionProfile profile)
        {
            profile = profile ?? ProgressionProfiles.Legacy;
            if (totalXp < 0)
                throw new ArgumentOutOfRangeException(nameof(totalXp), "Total XP must be nonnegative.");

            int value = StartingValue;
            long remaining = totalXp;
            // At most 90 iterations, even for long.MaxValue. Subtract only affordable costs.
            while (value < MaximumValue)
            {
                int cost = NextXp(value, profile);
                if (remaining < cost)
                    return new StatGrowthResult(totalXp, value, remaining, cost, 0);
                remaining -= cost;
                value++;
            }

            // No next-value progress exists at the cap. This zero is a mathematical display
            // result, NOT a convention for StatStateEntry.Xp or any persistent save field.
            return new StatGrowthResult(totalXp, MaximumValue, 0, 0, remaining);
        }

        /// <summary>
        /// Evaluate additional XP from an explicit mathematical value/progress pair.
        /// This does not define the meaning of any serialized XP field. Below the cap,
        /// progress must be normalized; at the cap it represents arithmetic excess only,
        /// without deciding whether that excess should be kept, discarded, or converted.
        /// </summary>
        public static StatGrowthResult EvaluateFromProgress(int value, int progressXp, long awardedXp)
            => EvaluateFromProgress(value, progressXp, awardedXp, ProgressionProfiles.Legacy);

        public static StatGrowthResult EvaluateFromProgress(int value, int progressXp, long awardedXp,
            ProgressionProfile profile)
        {
            profile = profile ?? ProgressionProfiles.Legacy;
            long threshold = CumulativeXpForValue(value, profile);
            if (progressXp < 0)
                throw new ArgumentOutOfRangeException(nameof(progressXp), "Progress XP must be nonnegative.");
            if (awardedXp < 0)
                throw new ArgumentOutOfRangeException(nameof(awardedXp), "Additional XP must be nonnegative.");
            if (value < MaximumValue && progressXp >= NextXp(value, profile))
                throw new ArgumentOutOfRangeException(nameof(progressXp), "Progress XP must be below the next-value cost.");

            long beforeTotal = threshold + progressXp;
            return Evaluate(checked(beforeTotal + awardedXp), profile);
        }

        /// <summary>Exact total XP needed to reach a value from 10 through 100.</summary>
        public static long CumulativeXpForValue(int value) => CumulativeXpForValue(value, ProgressionProfiles.Legacy);

        public static long CumulativeXpForValue(int value, ProgressionProfile profile)
        {
            profile = profile ?? ProgressionProfiles.Legacy;
            if (value < StartingValue || value > MaximumValue)
                throw new ArgumentOutOfRangeException(nameof(value), "A growth value must be from 10 to 100.");

            long total = 0;
            for (int current = StartingValue; current < value; current++) total += NextXp(current, profile);
            return total;
        }
    }

    /// <summary>Immutable arithmetic result; no persistence or XP-award policy is implied.</summary>
    public readonly struct StatGrowthResult
    {
        public long TotalXp { get; }
        public int Value { get; }
        public long XpIntoCurrentValue { get; }
        public int XpToNextValue { get; }

        /// <summary>Arithmetic remainder beyond value 100; not an instruction to store or discard it.</summary>
        public long XpBeyondCap { get; }
        public bool IsAtCap => Value == StatGrowthCalculator.MaximumValue;

        internal StatGrowthResult(long totalXp, int value, long xpIntoCurrentValue,
            int xpToNextValue, long xpBeyondCap)
        {
            TotalXp = totalXp;
            Value = value;
            XpIntoCurrentValue = xpIntoCurrentValue;
            XpToNextValue = xpToNextValue;
            XpBeyondCap = xpBeyondCap;
        }
    }
}
