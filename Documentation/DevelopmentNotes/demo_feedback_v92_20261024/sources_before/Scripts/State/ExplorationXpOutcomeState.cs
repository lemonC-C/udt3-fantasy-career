using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    /// <summary>Actual exploration XP, with the original confirmed wage projection retained separately.</summary>
    [Serializable]
    public sealed class ExplorationXpOutcomeState
    {
        public const string ActivityId = "ACT_EXPLORE_WEST_PASTURE";
        [SerializeField] private int slotIndex, awardedXp;
        [SerializeField] private LifeXpInputState confirmedInput;
        public int SlotIndex => slotIndex;
        public int AwardedXp => awardedXp;
        public ActivityGrowthInput ConfirmedInput => confirmedInput?.ToInput();
        internal ExplorationXpOutcomeState(int slot, int actual, ActivityGrowthInput original)
        { slotIndex = slot; awardedXp = actual; confirmedInput = new LifeXpInputState(original); }

        internal bool Matches(ActivityGrowthInput actual)
        {
            try
            {
                var original = ConfirmedInput;
                if (original == null || original.ActivityId != ActivityId || original.TotalXp != 24 ||
                    awardedXp < 0 || awardedXp > 24 || actual == null || actual.ActivityId != ActivityId) return false;
                original.Validate();
                var scaled = Scale(original, awardedXp);
                if (scaled.XpGrants.Count != actual.XpGrants.Count) return false;
                for (int i = 0; i < scaled.XpGrants.Count; i++)
                    if (scaled.XpGrants[i].StatId != actual.XpGrants[i].StatId || scaled.XpGrants[i].Xp != actual.XpGrants[i].Xp) return false;
                return true;
            }
            catch (Exception e) when (e is ArgumentException || e is InvalidOperationException || e is OverflowException) { return false; }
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
