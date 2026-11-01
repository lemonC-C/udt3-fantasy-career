using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.Core
{
    [Serializable]
    public sealed class LifeModeResourceRule
    {
        [SerializeField] private StableId modeId;
        [SerializeField] private int goldDelta;
        [SerializeField] private int energyCost;
        [SerializeField] private int fatigueDelta;
        [SerializeField] private bool wageFromOwner;
        [SerializeField] private bool requiresExplicitGold;
        public string ModeId => modeId.Value;
        public int GoldDelta => goldDelta;
        public int EnergyCost => energyCost;
        public int FatigueDelta => fatigueDelta;
        public bool WageFromOwner => wageFromOwner;
        public bool RequiresExplicitGold => requiresExplicitGold;
    }

    [Serializable]
    public sealed class LifeOwnerWageRule
    {
        [SerializeField] private StableId npcId;
        [SerializeField] private int baseWage;
        [SerializeField] private int fatigueDelta;
        public string NpcId => npcId.Value;
        public int BaseWage => baseWage;
        public int FatigueDelta => fatigueDelta;
    }

    [Serializable]
    public sealed class LifeCardResourceBinding
    {
        [SerializeField] private StableId activityId;
        [SerializeField] private StableId ownerNpcId;
        [SerializeField] private StableId efficiencyStatId;
        [SerializeField] private bool overrideGold;
        [SerializeField] private int goldDelta;
        public string ActivityId => activityId.Value;
        public string OwnerNpcId => ownerNpcId.Value;
        public string EfficiencyStatId => efficiencyStatId.Value;
        public bool OverrideGold => overrideGold;
        public int GoldDelta => goldDelta;
    }

    /// <summary>
    /// Authoring data, with prototype tuning identified in the asset and handoff.
    /// Resolves only explicitly registered cards. This never creates card, NPC, or stat identities.
    /// </summary>
    [CreateAssetMenu(fileName = "LifeResources", menuName = "UDT3/Life Resources")]
    public sealed class LifeResourceDefinition : ScriptableObject
    {
        [SerializeField, TextArea] private string tuningNote;
        [SerializeField] private int baseEnergyBudget;
        [SerializeField] private int fatigueMinimum;
        [SerializeField] private int fatigueMaximum;
        [SerializeField] private int fatiguePenaltyStep;
        [SerializeField] private int energyPenaltyPerStep;
        [SerializeField] private int maximumEnergyPenalty;
        [SerializeField] private int[] fatigueThresholds;
        [SerializeField] private int[] fatigueEnergyPenalties;
        [SerializeField] private int restSuggestionThreshold;
        [SerializeField] private int[] wageYearPercents;
        [SerializeField] private int[] efficiencyThresholds;
        [SerializeField] private int efficiencyBonusPerTierPercent;
        [SerializeField] private List<LifeModeResourceRule> modes;
        [SerializeField] private List<LifeOwnerWageRule> wages;
        [SerializeField] private List<LifeCardResourceBinding> cards;

        public int RestSuggestionThreshold => restSuggestionThreshold;
        public LifeResourcePolicy CreatePolicy() => new LifeResourcePolicy(baseEnergyBudget, fatigueMinimum,
            fatigueMaximum, fatiguePenaltyStep, energyPenaltyPerStep, maximumEnergyPenalty,
            wageYearPercents, efficiencyThresholds, efficiencyBonusPerTierPercent, fatigueThresholds, fatigueEnergyPenalties);

        public ActivityResourceInput Resolve(ActivityPlanCatalog catalog, string activityId)
        {
            PlanActivityCard card = catalog == null ? null : catalog.FindCard(activityId);
            Require(card != null, "Activity cannot be resolved: " + activityId);
            // Three delegated joint activities are additive; retain every old resource binding.
            if (JointWorkPresentation.IsJointActivity(activityId))
            {
                JointWorkPresentation.GrowthInput(card).Validate();
                return JointWorkPresentation.ResourceInput(activityId);
            }
            LifeCardResourceBinding binding = Unique(cards, x => x.ActivityId, activityId, "Activity resource binding");
            LifeModeResourceRule mode = Unique(modes, x => x.ModeId, card.ModeId.Value, "Mode resource rule");
            Require(mode.EnergyCost >= 0, "Negative energy cost.");
            if (mode.WageFromOwner)
            {
                Require(!binding.OverrideGold, "A wage cannot also override Gold.");
                Require(!string.IsNullOrWhiteSpace(binding.EfficiencyStatId), "A wage requires its explicit efficiency stat.");
                LifeOwnerWageRule wage = Unique(wages, x => x.NpcId, binding.OwnerNpcId, "Owner wage");
                Require(wage.BaseWage > 0, "A wage must be positive.");
                return new ActivityResourceInput(activityId, wage.BaseWage, mode.EnergyCost, wage.FatigueDelta,
                    true, binding.EfficiencyStatId);
            }
            Require(!mode.RequiresExplicitGold || binding.OverrideGold, "This activity requires an explicit Gold result.");
            Require(string.IsNullOrEmpty(binding.EfficiencyStatId), "A non-wage activity cannot silently use wage efficiency.");
            return new ActivityResourceInput(activityId, binding.OverrideGold ? binding.GoldDelta : mode.GoldDelta,
                mode.EnergyCost, mode.FatigueDelta);
        }

        public void Validate(ActivityPlanCatalog catalog)
        {
            Require(catalog != null, "Activity catalog is missing.");
            catalog.Validate();
            CreatePolicy();
            Require(restSuggestionThreshold >= fatigueMinimum && restSuggestionThreshold <= fatigueMaximum,
                "Rest suggestion threshold is outside fatigue bounds.");
            ValidateIds(modes, x => x.ModeId, "Mode rule");
            ValidateIds(wages, x => x.NpcId, "Owner wage");
            ValidateIds(cards, x => x.ActivityId, "Activity binding");
            Require(modes.Count == catalog.Modes.Count, "Every catalog mode requires exactly one resource rule.");
            foreach (LifeModeResourceRule mode in modes)
            {
                Require(catalog.FindMode(mode.ModeId) != null, "Unknown resource mode: " + mode.ModeId);
                Require(mode.EnergyCost >= 0, "Negative energy cost: " + mode.ModeId);
                Require(!mode.WageFromOwner || (mode.GoldDelta == 0 && !mode.RequiresExplicitGold),
                    "An owner wage cannot also define another Gold result: " + mode.ModeId);
            }
            foreach (LifeOwnerWageRule wage in wages) Require(wage.BaseWage > 0, "A wage must be positive: " + wage.NpcId);
            foreach (LifeCardResourceBinding binding in cards)
                Require(catalog.IsKnownActivity(binding.ActivityId), "Unregistered resource activity: " + binding.ActivityId);
            foreach (PlanActivityCard card in catalog.Cards) Resolve(catalog, card.ActivityId.Value);
        }

        private static T Unique<T>(IReadOnlyList<T> values, Func<T, string> id, string key, string label) where T : class
        {
            Require(values != null && !string.IsNullOrWhiteSpace(key), label + " is missing.");
            T found = null;
            foreach (T value in values)
            {
                Require(value != null, label + " has a null row.");
                if (!string.Equals(id(value), key, StringComparison.Ordinal)) continue;
                Require(found == null, label + " is duplicated: " + key);
                found = value;
            }
            Require(found != null, label + " is not registered: " + key);
            return found;
        }

        private static void ValidateIds<T>(IReadOnlyList<T> values, Func<T, string> id, string label) where T : class
        {
            Require(values != null, label + " collection is missing.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (T value in values)
            {
                Require(value != null && !string.IsNullOrWhiteSpace(id(value)), label + " ID is missing.");
                string key = id(value);
                foreach (char character in key) Require(!char.IsWhiteSpace(character), label + " ID has whitespace.");
                Require(seen.Add(key), label + " ID is duplicated: " + key);
            }
        }

        private static void Require(bool condition, string message)
        { if (!condition) throw new InvalidOperationException("Life resource data: " + message); }
    }
}
