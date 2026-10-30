using System;

namespace UDT3.Runtime
{
    // Explicit caller choices, not a declaration that either cap policy is approved for production.
    public enum StatXpOverflowPolicy { RequireDecision, Discard, Preserve }
    public enum StatXpFailure
    {
        None, UnknownStat, InvalidAmount, InvalidState, CapPolicyPending, Overflow, InvalidPolicy
    }

    /// <summary>Transient immutable change description. It adds no serialized save fields.</summary>
    public readonly struct StatXpChange
    {
        public string StatId { get; }
        public int BeforeValue { get; }
        public int BeforeXp { get; }
        public int AfterValue { get; }
        public int AfterXp { get; }
        public int AwardedXp { get; }
        public long DiscardedXp { get; }

        internal StatXpChange(string statId, int beforeValue, int beforeXp,
            int afterValue, int afterXp, int awardedXp, long discardedXp)
        {
            StatId = statId;
            BeforeValue = beforeValue;
            BeforeXp = beforeXp;
            AfterValue = afterValue;
            AfterXp = afterXp;
            AwardedXp = awardedXp;
            DiscardedXp = discardedXp;
        }
    }

    /// <summary>
    /// Pure calculation shared by preflight and actual state application. The caller resolves
    /// stat membership; this class does not create stats, persist state, or choose a default policy.
    /// </summary>
    public static class StatXpRules
    {
        public static bool TryCalculate(string statId, int beforeValue, int beforeXp, int awardedXp,
            StatXpOverflowPolicy policy, out StatXpChange change, out StatXpFailure failure,
            ProgressionProfile profile = null)
        {
            change = default;
            if (string.IsNullOrWhiteSpace(statId)) return Fail(StatXpFailure.UnknownStat, out failure);
            for (int i = 0; i < statId.Length; i++)
                if (char.IsWhiteSpace(statId[i])) return Fail(StatXpFailure.UnknownStat, out failure);
            if (awardedXp < 0) return Fail(StatXpFailure.InvalidAmount, out failure);
            if (policy != StatXpOverflowPolicy.RequireDecision && policy != StatXpOverflowPolicy.Discard &&
                policy != StatXpOverflowPolicy.Preserve)
                return Fail(StatXpFailure.InvalidPolicy, out failure);

            StatGrowthResult growth;
            int afterXp;
            long discardedXp = 0;
            try
            {
                growth = StatGrowthCalculator.EvaluateFromProgress(beforeValue, beforeXp, awardedXp, profile);
                if (growth.XpBeyondCap > 0 && policy == StatXpOverflowPolicy.RequireDecision)
                    return Fail(StatXpFailure.CapPolicyPending, out failure);
                if (growth.IsAtCap)
                {
                    afterXp = policy == StatXpOverflowPolicy.Preserve ? checked((int)growth.XpBeyondCap) : 0;
                    if (policy == StatXpOverflowPolicy.Discard) discardedXp = growth.XpBeyondCap;
                }
                else afterXp = checked((int)growth.XpIntoCurrentValue);
            }
            catch (ArgumentOutOfRangeException) { return Fail(StatXpFailure.InvalidState, out failure); }
            catch (OverflowException) { return Fail(StatXpFailure.Overflow, out failure); }

            change = new StatXpChange(statId, beforeValue, beforeXp,
                growth.Value, afterXp, awardedXp, discardedXp);
            failure = StatXpFailure.None;
            return true;
        }

        private static bool Fail(StatXpFailure code, out StatXpFailure failure)
        {
            failure = code;
            return false;
        }
    }
}
