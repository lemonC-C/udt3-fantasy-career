using System;
using System.Collections.Generic;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Immutable numeric tuning. No activity/NPC identities or inferred stat bindings.</summary>
    public sealed class LifeResourcePolicy
    {
        public int BaseEnergyBudget { get; }
        public int FatigueMinimum { get; }
        public int FatigueMaximum { get; }
        public int FatiguePenaltyStep { get; }
        public int EnergyPenaltyPerStep { get; }
        public int MaximumEnergyPenalty { get; }
        public bool UsesExplicitFatigueThresholds { get; }
        public IReadOnlyList<int> FatigueThresholds { get; }
        public bool UsesExplicitFatigueEnergyPenalties { get; }
        public IReadOnlyList<int> FatigueEnergyPenalties { get; }
        public IReadOnlyList<int> WageYearPercents { get; }
        public IReadOnlyList<int> EfficiencyThresholds { get; }
        public int EfficiencyBonusPerTierPercent { get; }

        public LifeResourcePolicy(int baseEnergyBudget, int fatigueMinimum, int fatigueMaximum,
            int fatiguePenaltyStep, int energyPenaltyPerStep, int maximumEnergyPenalty,
            int[] wageYearPercents, int[] efficiencyThresholds, int efficiencyBonusPerTierPercent,
            int[] fatigueThresholds = null, int[] fatigueEnergyPenalties = null)
        {
            if (baseEnergyBudget < 0 || fatigueMinimum < 0 || fatigueMaximum < fatigueMinimum ||
                fatiguePenaltyStep <= 0 || energyPenaltyPerStep < 0 || maximumEnergyPenalty < 0 ||
                maximumEnergyPenalty > baseEnergyBudget || efficiencyBonusPerTierPercent < 0 ||
                wageYearPercents == null || wageYearPercents.Length == 0 || efficiencyThresholds == null)
                throw new ArgumentException("Invalid life resource policy.");
            foreach (int value in wageYearPercents) if (value <= 0)
                throw new ArgumentException("Year wage percentages must be positive.");
            for (int i = 0; i < efficiencyThresholds.Length; i++)
                if (efficiencyThresholds[i] < 0 || (i > 0 && efficiencyThresholds[i] <= efficiencyThresholds[i - 1]))
                    throw new ArgumentException("Efficiency thresholds must be strictly increasing.");
            if ((long)efficiencyThresholds.Length * efficiencyBonusPerTierPercent + 100 > int.MaxValue)
                throw new ArgumentException("Efficiency percentage exceeds the numeric range.");
            if (fatigueThresholds != null)
            {
                if (fatigueThresholds.Length == 0) throw new ArgumentException("Explicit fatigue thresholds cannot be empty.");
                for (int i = 0; i < fatigueThresholds.Length; i++)
                    if (fatigueThresholds[i] <= fatigueMinimum || fatigueThresholds[i] > fatigueMaximum ||
                        (i > 0 && fatigueThresholds[i] <= fatigueThresholds[i - 1]))
                        throw new ArgumentException("Fatigue thresholds must increase inside the fatigue range.");
            }
            if(fatigueEnergyPenalties!=null)
            {
                if(fatigueThresholds==null || fatigueEnergyPenalties.Length!=fatigueThresholds.Length)
                    throw new ArgumentException("Explicit energy penalties require one value per fatigue threshold.");
                for(int i=0;i<fatigueEnergyPenalties.Length;i++)
                    if(fatigueEnergyPenalties[i]<=0 || fatigueEnergyPenalties[i]>maximumEnergyPenalty ||
                        (i>0 && fatigueEnergyPenalties[i]<=fatigueEnergyPenalties[i-1]))
                        throw new ArgumentException("Fatigue energy penalties must increase inside the energy penalty limit.");
            }
            BaseEnergyBudget = baseEnergyBudget; FatigueMinimum = fatigueMinimum; FatigueMaximum = fatigueMaximum;
            FatiguePenaltyStep = fatiguePenaltyStep; EnergyPenaltyPerStep = energyPenaltyPerStep;
            MaximumEnergyPenalty = maximumEnergyPenalty; EfficiencyBonusPerTierPercent = efficiencyBonusPerTierPercent;
            UsesExplicitFatigueThresholds = fatigueThresholds != null;
            UsesExplicitFatigueEnergyPenalties = fatigueEnergyPenalties != null;
            FatigueEnergyPenalties=Array.AsReadOnly(fatigueEnergyPenalties==null ? Array.Empty<int>() : (int[])fatigueEnergyPenalties.Clone());
            FatigueThresholds = Array.AsReadOnly(fatigueThresholds == null ? Array.Empty<int>() : (int[])fatigueThresholds.Clone());
            WageYearPercents = Array.AsReadOnly((int[])wageYearPercents.Clone());
            EfficiencyThresholds = Array.AsReadOnly((int[])efficiencyThresholds.Clone());
        }

        public int GetFatigueLevel(int fatigue)
        {
            if(fatigue<FatigueMinimum || fatigue>FatigueMaximum)throw new ArgumentOutOfRangeException(nameof(fatigue));
            if(!UsesExplicitFatigueThresholds)return (int)(((long)fatigue-FatigueMinimum)/FatiguePenaltyStep);
            int level=0;while(level<FatigueThresholds.Count && fatigue>=FatigueThresholds[level])level++;
            return level;
        }
        public int GetEnergyBudget(int fatigue)
        {
            int level=GetFatigueLevel(fatigue);
            long penalty=UsesExplicitFatigueEnergyPenalties ? (level==0 ? 0 : FatigueEnergyPenalties[level-1]) : (long)level*EnergyPenaltyPerStep;
            return BaseEnergyBudget-(int)Math.Min(MaximumEnergyPenalty,penalty);
        }

        internal int GetEfficiencyPercent(int statValue)
        {
            int tier = 0;
            while (tier < EfficiencyThresholds.Count && statValue >= EfficiencyThresholds[tier]) tier++;
            return checked(100 + tier * EfficiencyBonusPerTierPercent);
        }
    }

    public sealed class ActivityResourceInput
    {
        public string ActivityId { get; }
        public int GoldDeltaBase { get; }
        public int EnergyCost { get; }
        public int FatigueDelta { get; }
        public bool IsWage { get; }
        public string EfficiencyStatId { get; }
        public int WageBonusPercent { get; }
        public ActivityResourceInput(string activityId, int goldDeltaBase, int energyCost, int fatigueDelta,
            bool isWage = false, string efficiencyStatId = null, int wageBonusPercent = 0)
        {
            if (!PlanXpSettlement.ValidId(activityId) || energyCost < 0 ||
                (isWage && (goldDeltaBase <= 0 || !PlanXpSettlement.ValidId(efficiencyStatId))) ||
                (!isWage && !string.IsNullOrEmpty(efficiencyStatId)) ||
                (wageBonusPercent != 0 && wageBonusPercent != 25) || (!isWage && wageBonusPercent != 0))
                throw new ArgumentException("Invalid explicit activity resource input.");
            ActivityId = activityId; GoldDeltaBase = goldDeltaBase; EnergyCost = energyCost;
            FatigueDelta = fatigueDelta; IsWage = isWage; EfficiencyStatId = efficiencyStatId;
            WageBonusPercent = wageBonusPercent;
        }
    }

    public sealed class ActivityResourceChange
    {
        public int BeforeGold { get; }
        public int BeforeEnergy { get; }
        public int BeforeFatigue { get; }
        public int AfterGold { get; }
        public int AfterEnergy { get; }
        public int AfterFatigue { get; }
        public int GoldDelta => AfterGold - BeforeGold;
        public int BonusGoldDelta { get; }
        public int BaseGoldDelta => GoldDelta - BonusGoldDelta;
        public int EnergyDelta => AfterEnergy - BeforeEnergy;
        public int FatigueDelta => AfterFatigue - BeforeFatigue;
        internal ActivityResourceChange(ResourceProgress before, ResourceProgress after, int bonusGoldDelta = 0)
        {
            if (bonusGoldDelta < 0 || (bonusGoldDelta > 0 && (long)after.Gold - before.Gold < bonusGoldDelta))
                throw new ArgumentException("Invalid additional wage amount.");
            BeforeGold = before.Gold; BeforeEnergy = before.Energy; BeforeFatigue = before.Fatigue;
            AfterGold = after.Gold; AfterEnergy = after.Energy; AfterFatigue = after.Fatigue;
            BonusGoldDelta = bonusGoldDelta;
        }
        internal ResourceProgress Before => new ResourceProgress(BeforeGold, BeforeEnergy, BeforeFatigue);
        internal ResourceProgress After => new ResourceProgress(AfterGold, AfterEnergy, AfterFatigue);
    }

    internal readonly struct ResourceProgress
    {
        internal int Gold { get; }
        internal int Energy { get; }
        internal int Fatigue { get; }
        internal ResourceProgress(int gold, int energy, int fatigue) { Gold = gold; Energy = energy; Fatigue = fatigue; }
        internal static ResourceProgress Read(PlayerState player) =>
            new ResourceProgress(player.Gold, player.EnergyBudgetCurrent, player.Fatigue);
        internal bool Matches(PlayerState player) => Gold == player.Gold && Energy == player.EnergyBudgetCurrent && Fatigue == player.Fatigue;
        internal bool Same(ResourceProgress other) => Gold == other.Gold && Energy == other.Energy && Fatigue == other.Fatigue;
    }

    internal static class ActivityResourceRules
    {
        internal static bool Valid(ResourceProgress state, LifeResourcePolicy policy, int budget) =>
            policy != null && budget >= 0 && budget <= policy.BaseEnergyBudget && state.Gold >= 0 &&
            state.Energy >= 0 && state.Energy <= budget && state.Fatigue >= policy.FatigueMinimum && state.Fatigue <= policy.FatigueMaximum;

        internal static bool TryCalculate(ActivityResourceInput input, LifeResourcePolicy policy, int year,
            int budget, ResourceProgress before, Dictionary<string, StatGrowthProgress> stats,
            out ActivityResourceChange change, out PlanXpSettlementFailure failure)
        {
            change = null; failure = PlanXpSettlementFailure.InvalidResources;
            if (input == null || !Valid(before, policy, budget) || year < 1 || year > policy.WageYearPercents.Count) return false;
            try
            {
                long goldDelta = input.GoldDeltaBase;
                long bonusGoldDelta = 0;
                if (input.IsWage)
                {
                    if (!stats.TryGetValue(input.EfficiencyStatId, out StatGrowthProgress stat))
                    { failure = PlanXpSettlementFailure.InvalidPlayerState; return false; }
                    // Freeze the pre-XP stat projection. Round once using positive integer half-up.
                    long numerator = checked((long)input.GoldDeltaBase * policy.WageYearPercents[year - 1] * policy.GetEfficiencyPercent(stat.Value));
                    goldDelta = checked(numerator + 5000) / 10000;
                    // The bonus uses the actual rounded year/efficiency wage, not
                    // a modified base wage. Positive integer division floors the extra.
                    bonusGoldDelta = checked(goldDelta * input.WageBonusPercent) / 100;
                    goldDelta = checked(goldDelta + bonusGoldDelta);
                }
                long afterGold = before.Gold + goldDelta;
                if (afterGold < 0) { failure = PlanXpSettlementFailure.InsufficientGold; return false; }
                if (afterGold > int.MaxValue) { failure = PlanXpSettlementFailure.ArithmeticOverflow; return false; }
                if (input.EnergyCost > before.Energy) { failure = PlanXpSettlementFailure.InsufficientEnergy; return false; }
                long fatigue = (long)before.Fatigue + input.FatigueDelta;
                int afterFatigue = (int)Math.Max(policy.FatigueMinimum, Math.Min(policy.FatigueMaximum, fatigue));
                change = new ActivityResourceChange(before, new ResourceProgress((int)afterGold, before.Energy - input.EnergyCost, afterFatigue), (int)bonusGoldDelta);
                failure = PlanXpSettlementFailure.None;
                return true;
            }
            catch (OverflowException) { failure = PlanXpSettlementFailure.ArithmeticOverflow; return false; }
        }
    }
}
