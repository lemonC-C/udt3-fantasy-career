using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    /// <summary>Actual exploration XP with the frozen wage projection and versioned movement causes.</summary>
    [Serializable]
    public sealed class ExplorationXpOutcomeState
    {
        public const string ActivityId = "ACT_EXPLORE_WEST_PASTURE";
        [SerializeField] private int slotIndex, awardedXp;
        [SerializeField] private LifeXpInputState confirmedInput;
        // Policy0 outcomes genuinely predate movement provenance. Never invent it on migration.
        [SerializeField] private int xpPolicyVersion, sourceHalfMonth, sourceMovedTiles, sourceTotalHours;
        [SerializeField] private string xpPolicyId, xpPolicyHash, sourceRunId;
        [SerializeField] private double sourceExecution;
        public int SlotIndex => slotIndex;
        public int AwardedXp => awardedXp;
        public ActivityGrowthInput ConfirmedInput => confirmedInput?.ToInput();
        public int XpPolicyVersion => xpPolicyVersion;
        public string XpPolicyId => xpPolicyId ?? "";
        public string XpPolicyHash => xpPolicyHash ?? "";
        public string SourceRunId => sourceRunId ?? "";
        public int SourceHalfMonth => sourceHalfMonth;
        public int SourceMovedTiles => sourceMovedTiles;
        public int SourceTotalHours => sourceTotalHours;
        public double SourceExecution => sourceExecution;

        internal ExplorationXpOutcomeState(int slot, int actual, ActivityGrowthInput original)
        { slotIndex = slot; awardedXp = actual; confirmedInput = new LifeXpInputState(original); }

        internal ExplorationXpOutcomeState(ExplorationProgressState source, ActivityGrowthInput original)
            : this(source.SlotIndex, source.AwardedXp, original)
        {
            if (source.XpPolicyVersion != ExplorationXpPolicy.ManualWholeStep) return;
            xpPolicyVersion = source.XpPolicyVersion; xpPolicyId = source.XpPolicyId; xpPolicyHash = source.XpPolicyHash;
            sourceRunId = source.runId; sourceHalfMonth = source.HalfMonthOffset;
            sourceMovedTiles = source.MovedTiles; sourceTotalHours = source.TotalHours; sourceExecution = source.FrozenExecution;
        }

        internal bool HasValidRewardCause
        {
            get
            {
                if (xpPolicyVersion == ExplorationXpPolicy.LegacyTime)
                    return string.IsNullOrEmpty(xpPolicyId) && string.IsNullOrEmpty(xpPolicyHash) && string.IsNullOrEmpty(sourceRunId) &&
                        sourceHalfMonth == 0 && sourceMovedTiles == 0 && sourceTotalHours == 0 && sourceExecution == 0;
                return xpPolicyVersion == ExplorationXpPolicy.ManualWholeStep && xpPolicyId == ExplorationXpPolicy.ManualPolicyId &&
                    xpPolicyHash == ExplorationXpPolicy.ManualPolicyHash && !string.IsNullOrWhiteSpace(sourceRunId) && sourceHalfMonth >= 0 &&
                    ExplorationXpPolicy.TryCalculateManual(sourceExecution, sourceTotalHours, sourceMovedTiles, out int expected) && awardedXp == expected &&
                    IsStandardProjection(ConfirmedInput);
            }
        }

        internal bool MatchesSource(ExplorationProgressState source)
        {
            return source != null && HasValidRewardCause && xpPolicyVersion == ExplorationXpPolicy.ManualWholeStep &&
                source.XpPolicyVersion == xpPolicyVersion && source.XpPolicyId == xpPolicyId && source.XpPolicyHash == xpPolicyHash &&
                source.runId == sourceRunId && source.HalfMonthOffset == sourceHalfMonth && source.SlotIndex == slotIndex &&
                source.MovedTiles == sourceMovedTiles && source.TotalHours == sourceTotalHours && source.FrozenExecution == sourceExecution &&
                source.AwardedXp == awardedXp;
        }

        internal bool Matches(ActivityGrowthInput actual)
        {
            try
            {
                var original = ConfirmedInput;
                if (original == null || original.ActivityId != ActivityId || original.TotalXp != ExplorationXpPolicy.Cap ||
                    awardedXp < 0 || awardedXp > ExplorationXpPolicy.Cap || actual == null || actual.ActivityId != ActivityId || !HasValidRewardCause) return false;
                original.Validate();
                var scaled = Scale(original, awardedXp);
                if (scaled.XpGrants.Count != actual.XpGrants.Count) return false;
                for (int i = 0; i < scaled.XpGrants.Count; i++)
                    if (scaled.XpGrants[i].StatId != actual.XpGrants[i].StatId || scaled.XpGrants[i].Xp != actual.XpGrants[i].Xp) return false;
                return true;
            }
            catch (Exception e) when (e is ArgumentException || e is InvalidOperationException || e is OverflowException) { return false; }
        }

        private static bool IsStandardProjection(ActivityGrowthInput input)
        {
            return input != null && input.ActivityId == ActivityId && input.XpGrants.Count == 3 &&
                input.XpGrants[0].StatId == "STAT_STAMINA" && input.XpGrants[0].Xp == 4 &&
                input.XpGrants[1].StatId == "STAT_OBSERVATION" && input.XpGrants[1].Xp == 12 &&
                input.XpGrants[2].StatId == "STAT_INTUITION" && input.XpGrants[2].Xp == 8;
        }

        internal static ActivityGrowthInput Scale(ActivityGrowthInput original, int total)
        {
            if (original == null || total < 0 || total > original.TotalXp || original.TotalXp == 0)
                throw new ArgumentException("Invalid actual exploration XP.");
            int sum = 0, denominator = original.TotalXp;
            var counts = new int[original.XpGrants.Count];
            var order = new List<int>();
            for (int i = 0; i < counts.Length; i++)
            { counts[i] = checked(original.XpGrants[i].Xp * total) / denominator; sum += counts[i]; order.Add(i); }
            order.Sort((a,b) => {
                int compare = (original.XpGrants[b].Xp * total % denominator).CompareTo(original.XpGrants[a].Xp * total % denominator);
                return compare != 0 ? compare : a.CompareTo(b);
            });
            for (int i = 0; i < total - sum; i++) counts[order[i]]++;
            var grants = new List<ActivityStatXpGrant>();
            for (int i = 0; i < counts.Length; i++) grants.Add(new ActivityStatXpGrant(original.XpGrants[i].StatId, counts[i]));
            return new ActivityGrowthInput(original.ActivityId, grants);
        }
    }
}
