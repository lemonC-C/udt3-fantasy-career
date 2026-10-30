using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    // Technical save mode. Zero is invalid from Save5 onward; never infer migration from a zero balance.
    public enum LifeResourceMode { Unspecified = 0, LegacyXpOnly = 1, Resources = 2 }

    [Serializable]
    public sealed class LifeResourcePolicyState
    {
        [SerializeField] private int baseEnergyBudget, fatigueMinimum, fatigueMaximum, fatiguePenaltyStep;
        [SerializeField] private int energyPenaltyPerStep, maximumEnergyPenalty, efficiencyBonusPerTierPercent;
        [SerializeField] private int[] wageYearPercents, efficiencyThresholds;
        // Save6 marks the schema explicitly: a missing payload must not masquerade as old tuning.
        [SerializeField] private int fatiguePolicyVersion;
        [SerializeField] private bool usesExplicitFatigueThresholds;
        [SerializeField] private int[] fatigueThresholds;
        [SerializeField] private int[] fatigueEnergyPenalties;
        internal bool HasPayload => baseEnergyBudget != 0 || fatigueMinimum != 0 || fatigueMaximum != 0 ||
            fatiguePenaltyStep != 0 || energyPenaltyPerStep != 0 || maximumEnergyPenalty != 0 || efficiencyBonusPerTierPercent != 0 ||
            (wageYearPercents != null && wageYearPercents.Length != 0) || (efficiencyThresholds != null && efficiencyThresholds.Length != 0) ||
            fatiguePolicyVersion != 0 || usesExplicitFatigueThresholds || (fatigueThresholds != null && fatigueThresholds.Length != 0) ||
            (fatigueEnergyPenalties != null && fatigueEnergyPenalties.Length != 0);
        internal LifeResourcePolicyState(LifeResourcePolicy policy)
        {
            baseEnergyBudget = policy.BaseEnergyBudget; fatigueMinimum = policy.FatigueMinimum; fatigueMaximum = policy.FatigueMaximum;
            fatiguePenaltyStep = policy.FatiguePenaltyStep; energyPenaltyPerStep = policy.EnergyPenaltyPerStep;
            maximumEnergyPenalty = policy.MaximumEnergyPenalty; efficiencyBonusPerTierPercent = policy.EfficiencyBonusPerTierPercent;
            fatiguePolicyVersion = policy.UsesExplicitFatigueEnergyPenalties ? 2 : 1;
            fatigueEnergyPenalties=new int[policy.FatigueEnergyPenalties.Count];
            for(int i=0;i<fatigueEnergyPenalties.Length;i++)fatigueEnergyPenalties[i]=policy.FatigueEnergyPenalties[i];
            usesExplicitFatigueThresholds = policy.UsesExplicitFatigueThresholds;
            fatigueThresholds = new int[policy.FatigueThresholds.Count];
            for (int i = 0; i < fatigueThresholds.Length; i++) fatigueThresholds[i] = policy.FatigueThresholds[i];
            wageYearPercents = new int[policy.WageYearPercents.Count]; efficiencyThresholds = new int[policy.EfficiencyThresholds.Count];
            for (int i = 0; i < wageYearPercents.Length; i++) wageYearPercents[i] = policy.WageYearPercents[i];
            for (int i = 0; i < efficiencyThresholds.Length; i++) efficiencyThresholds[i] = policy.EfficiencyThresholds[i];
        }
        internal LifeResourcePolicy ToPolicy()
        {
            if ((fatiguePolicyVersion != 1 && fatiguePolicyVersion != 2) ||
                (fatiguePolicyVersion==1 && fatigueEnergyPenalties!=null && fatigueEnergyPenalties.Length!=0) ||
                (fatiguePolicyVersion==2 && (!usesExplicitFatigueThresholds || fatigueEnergyPenalties==null)) ||
                (usesExplicitFatigueThresholds && fatigueThresholds == null) ||
                (!usesExplicitFatigueThresholds && fatigueThresholds != null && fatigueThresholds.Length != 0))
                throw new InvalidOperationException("Saved fatigue policy schema or explicit threshold presence is invalid.");
            return CreatePolicy(usesExplicitFatigueThresholds ? fatigueThresholds : null);
        }
        private LifeResourcePolicy CreatePolicy(int[] thresholds) => new LifeResourcePolicy(baseEnergyBudget, fatigueMinimum, fatigueMaximum,
            fatiguePenaltyStep, energyPenaltyPerStep, maximumEnergyPenalty, wageYearPercents, efficiencyThresholds,
            efficiencyBonusPerTierPercent, thresholds, fatiguePolicyVersion==2 ? fatigueEnergyPenalties : null);

        internal bool TryUpgradeLegacyPolicy()
        {
            // Genuine Save5 had none of the new policy fields. Reject a new payload with an old envelope.
            if (fatiguePolicyVersion != 0 || usesExplicitFatigueThresholds ||
                (fatigueThresholds != null && fatigueThresholds.Length != 0) ||
                (fatigueEnergyPenalties != null && fatigueEnergyPenalties.Length != 0)) return false;
            try { CreatePolicy(null); }
            catch (ArgumentException) { return false; }
            catch (OverflowException) { return false; }
            fatiguePolicyVersion = 1;
            fatigueThresholds = Array.Empty<int>();
            return true;
        }

        internal bool IsCurrentPolicyValid()
        {
            try { ToPolicy(); return true; }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
            catch (OverflowException) { return false; }
        }
    }

    [Serializable]
    public sealed class LifeResourcePlanState
    {
        [SerializeField] private int energyBudgetLimit;
        [SerializeField] private LifeResourcePolicyState policy;
        public int EnergyBudgetLimit => energyBudgetLimit;
        internal bool HasPayload => energyBudgetLimit != 0 || (policy != null && policy.HasPayload);
        internal LifeResourcePlanState(int budget, LifeResourcePolicy rules)
        { energyBudgetLimit = budget; policy = new LifeResourcePolicyState(rules); }
        internal LifeResourcePolicy ToPolicy() => policy == null ? null : policy.ToPolicy();
        internal bool TryUpgradeLegacyPolicy() => policy != null && policy.TryUpgradeLegacyPolicy();
        internal bool IsCurrentPolicyValid() => policy != null && policy.IsCurrentPolicyValid();
    }

    [Serializable]
    public sealed class LifeResourceInputState
    {
        [SerializeField] private string activityId, efficiencyStatId;
        [SerializeField] private int goldDeltaBase, energyCost, fatigueDelta;
        [SerializeField] private int wageBonusPercent;
        [SerializeField] private bool isWage;
        public string ActivityId => activityId;
        public int GoldDeltaBase => goldDeltaBase;
        public int EnergyCost => energyCost;
        public int FatigueDelta => fatigueDelta;
        public bool IsWage => isWage;
        public string EfficiencyStatId => efficiencyStatId;
        public int WageBonusPercent => wageBonusPercent;
        internal LifeResourceInputState(ActivityResourceInput input)
        {
            activityId = input.ActivityId; efficiencyStatId = input.EfficiencyStatId; goldDeltaBase = input.GoldDeltaBase;
            energyCost = input.EnergyCost; fatigueDelta = input.FatigueDelta; isWage = input.IsWage;
            wageBonusPercent = input.WageBonusPercent;
        }
        internal ActivityResourceInput ToInput() => new ActivityResourceInput(activityId, goldDeltaBase, energyCost, fatigueDelta, isWage, efficiencyStatId, wageBonusPercent);
    }

    [Serializable]
    public sealed class LifeResourceValueState
    {
        [SerializeField] private int gold, energy, fatigue;
        public int Gold => gold;
        public int Energy => energy;
        public int Fatigue => fatigue;
        internal bool HasPayload => gold != 0 || energy != 0 || fatigue != 0;
        internal LifeResourceValueState(ResourceProgress value) { gold = value.Gold; energy = value.Energy; fatigue = value.Fatigue; }
        internal ResourceProgress ToProgress() => new ResourceProgress(gold, energy, fatigue);
    }

    [Serializable]
    public sealed class LifeResourceReceiptState
    {
        [SerializeField] private int beforeGold, beforeEnergy, beforeFatigue, afterGold, afterEnergy, afterFatigue;
        public int BeforeGold => beforeGold;
        public int BeforeEnergy => beforeEnergy;
        public int BeforeFatigue => beforeFatigue;
        public int AfterGold => afterGold;
        public int AfterEnergy => afterEnergy;
        public int AfterFatigue => afterFatigue;
        internal bool HasPayload => beforeGold != 0 || beforeEnergy != 0 || beforeFatigue != 0 || afterGold != 0 || afterEnergy != 0 || afterFatigue != 0;
        internal LifeResourceReceiptState(ActivityResourceChange change)
        {
            beforeGold = change.BeforeGold; beforeEnergy = change.BeforeEnergy; beforeFatigue = change.BeforeFatigue;
            afterGold = change.AfterGold; afterEnergy = change.AfterEnergy; afterFatigue = change.AfterFatigue;
        }
        internal bool Matches(ActivityResourceChange change) => change != null && beforeGold == change.BeforeGold && beforeEnergy == change.BeforeEnergy &&
            beforeFatigue == change.BeforeFatigue && afterGold == change.AfterGold && afterEnergy == change.AfterEnergy && afterFatigue == change.AfterFatigue;
    }
}
