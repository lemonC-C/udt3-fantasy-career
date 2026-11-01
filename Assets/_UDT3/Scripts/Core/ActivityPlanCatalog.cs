using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.Core
{
    // Data rule kinds, not saved event or evidence identities.
    public enum ActivityRequirementKind { None, InventoryItem, GlobalTag, RelationStage, PriorSuccessfulVisit, TrustQuestStars }

    [Serializable]
    public sealed class PlanActivityMode
    {
        [SerializeField] private StableId modeId;
        [SerializeField] private string displayName;

        public StableId ModeId => modeId;
        public string DisplayName => displayName;
    }

    [Serializable]
    public sealed class PlanActivityXpReward
    {
        [SerializeField] private StableId statId;
        [SerializeField] private string statLabel;
        [SerializeField, Min(0)] private int xp;

        public StableId StatId => statId;
        public string StatLabel => statLabel;
        public int Xp => xp;
    }

    [Serializable]
    public sealed class PlanActivityCard
    {
        [SerializeField] private StableId activityId;
        [SerializeField] private StableId modeId;
        [SerializeField] private StableId primaryStatId;
        [SerializeField] private string displayName;
        [SerializeField] private string primaryStatLabel;
        [SerializeField] private int primaryXp;
        [SerializeField] private List<PlanActivityXpReward> secondaryXpRewards = new List<PlanActivityXpReward>();
        [SerializeField, Min(0)] private int familiarityGain;
        public int FamiliarityGain => familiarityGain;
        [SerializeField] private StableId ownerNpcId;
        [SerializeField] private int effectiveVisitsPerHalfMonth;
        public StableId OwnerNpcId => ownerNpcId;
        public int EffectiveVisitsPerHalfMonth => effectiveVisitsPerHalfMonth;
        [SerializeField, TextArea] private string description;
        [SerializeField, TextArea] private string executionDescription;
        [SerializeField, TextArea] private string[] executionVariants = Array.Empty<string>();
        [NonSerialized] private string[] executionVariantSource;
        [NonSerialized] private IReadOnlyList<string> executionVariantView;
        [SerializeField] private ActivityResultDefinition resultDefinition;
        [SerializeField] private ActivityRequirementKind requirementKind;
        [SerializeField] private StableId requiredEvidenceId;
        [SerializeField] private int requiredRelationStage;
        [SerializeField] private int requiredTrustStars;
        [SerializeField] private string lockReason;
        [SerializeField, TextArea] private string unlockHint;

        public StableId ActivityId => activityId;
        public StableId ModeId => modeId;
        public StableId PrimaryStatId => primaryStatId;
        public string DisplayName => displayName;
        public string PrimaryStatLabel => primaryStatLabel;
        public int PrimaryXp => primaryXp;
        public IReadOnlyList<PlanActivityXpReward> SecondaryXpRewards => secondaryXpRewards == null
            ? (IReadOnlyList<PlanActivityXpReward>)Array.Empty<PlanActivityXpReward>() : secondaryXpRewards.AsReadOnly();
        public int TotalXp
        {
            get
            {
                int total = primaryXp;
                foreach (var reward in SecondaryXpRewards) total = checked(total + reward.Xp);
                return total;
            }
        }
        public ActivityGrowthInput CreateGrowthInput()
        {
            // Older single-stat cards keep their exact input, including zero-XP stat metadata.
            if (SecondaryXpRewards.Count == 0)
                return new ActivityGrowthInput(activityId.Value, primaryStatId.Value, primaryXp);
            var grants = new List<ActivityStatXpGrant> { new ActivityStatXpGrant(primaryStatId.Value, primaryXp) };
            foreach (var reward in SecondaryXpRewards)
                grants.Add(new ActivityStatXpGrant(reward.StatId.Value, reward.Xp));
            return new ActivityGrowthInput(activityId.Value, grants);
        }
        public string Description => description ?? string.Empty;
        // Existing catalogs without a separate execution line keep their original prose.
        public string ExecutionDescription => string.IsNullOrWhiteSpace(executionDescription) ? Description : executionDescription;
        public IReadOnlyList<string> ExecutionVariants
        {
            get
            {
                if (executionVariants == null || executionVariants.Length == 0) return Array.Empty<string>();
                if (!ReferenceEquals(executionVariantSource, executionVariants))
                {
                    executionVariantSource = executionVariants;
                    executionVariantView = Array.AsReadOnly(executionVariants);
                }
                return executionVariantView;
            }
        }
        public ActivityResultDefinition ResultDefinition => resultDefinition;
        public ActivityRequirementKind RequirementKind => requirementKind;
        public StableId RequiredEvidenceId => requiredEvidenceId;
        public int RequiredRelationStage => requiredRelationStage;
        public int RequiredTrustStars => requiredTrustStars;
        public string LockReason => lockReason ?? string.Empty;
        public string UnlockHint => unlockHint ?? string.Empty;
    }

    /// <summary>
    /// Planning and read-only growth preview metadata. XP grants are preview
    /// arithmetic inputs, not a complete activity execution schema.
    /// Membership does not grant execution permission, define unlocks or costs,
    /// award XP, advance time, or change a save.
    /// Content identifiers and labels belong to the asset, not the runner.
    /// </summary>
    [CreateAssetMenu(fileName = "ActivityPlanCatalog", menuName = "UDT3/Activity Plan Catalog")]
    public sealed class ActivityPlanCatalog : ScriptableObject
    {
        [SerializeField] private List<PlanActivityMode> modes = new List<PlanActivityMode>();
        [SerializeField] private List<PlanActivityCard> cards = new List<PlanActivityCard>();

        // Wrappers prevent callers from casting these views back to mutable lists.
        public IReadOnlyList<PlanActivityMode> Modes => modes == null
            ? (IReadOnlyList<PlanActivityMode>)Array.Empty<PlanActivityMode>() : modes.AsReadOnly();
        public IReadOnlyList<PlanActivityCard> Cards => cards == null
            ? (IReadOnlyList<PlanActivityCard>)Array.Empty<PlanActivityCard>() : cards.AsReadOnly();

        public PlanActivityMode FindMode(string modeId)
        {
            if (string.IsNullOrWhiteSpace(modeId) || modes == null) return null;
            for (int i = 0; i < modes.Count; i++)
                if (modes[i] != null && string.Equals(modes[i].ModeId.Value, modeId, StringComparison.Ordinal))
                    return modes[i];
            return null;
        }

        public PlanActivityCard FindCard(string activityId)
        {
            if (string.IsNullOrWhiteSpace(activityId) || cards == null) return null;
            for (int i = 0; i < cards.Count; i++)
                if (cards[i] != null && string.Equals(cards[i].ActivityId.Value, activityId, StringComparison.Ordinal))
                    return cards[i];
            return null;
        }

        public bool IsKnownActivity(string activityId) => FindCard(activityId) != null;

        public void Validate()
        {
            Require(modes != null && cards != null, "Mode and card lists are required.");
            var allIds = new HashSet<string>(StringComparer.Ordinal);
            var modeIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < modes.Count; i++)
            {
                PlanActivityMode mode = modes[i];
                Require(mode != null, "Null mode at index " + i);
                RequireId(mode.ModeId.Value, "Mode ID at index " + i);
                RequireLabel(mode.DisplayName, "Mode label at index " + i);
                Require(allIds.Add(mode.ModeId.Value), "Duplicate ID: " + mode.ModeId.Value);
                modeIds.Add(mode.ModeId.Value);
            }

            // A mode may intentionally have no cards in this implementation slice.
            for (int i = 0; i < cards.Count; i++)
            {
                PlanActivityCard card = cards[i];
                Require(card != null, "Null card at index " + i);
                RequireId(card.ActivityId.Value, "Activity ID at index " + i);
                RequireId(card.ModeId.Value, "Card mode ID at index " + i);
                RequireLabel(card.DisplayName, "Card label at index " + i);
                var executionLines = new HashSet<string>(StringComparer.Ordinal);
                foreach (string line in card.ExecutionVariants)
                {
                    RequireLabel(line, "Execution description: " + card.ActivityId.Value);
                    Require(executionLines.Add(line), "Duplicate execution description: " + card.ActivityId.Value);
                }
                Require(allIds.Add(card.ActivityId.Value), "Duplicate ID: " + card.ActivityId.Value);
                Require(modeIds.Contains(card.ModeId.Value), "Unknown card mode: " + card.ModeId.Value);
                Require(card.PrimaryXp >= 0, "Negative primary XP: " + card.ActivityId.Value);
                Require(card.FamiliarityGain >= 0 && (card.FamiliarityGain == 0 ||
                    ((card.ModeId.Value == "WORK" || card.ModeId.Value == "LEARN" ||
                        card.ModeId.Value == JointWorkPresentation.ModeId && JointWorkPresentation.IsJointActivity(card.ActivityId.Value)) &&
                        !string.IsNullOrWhiteSpace(card.OwnerNpcId.Value))), "Invalid work familiarity binding");
                Require(card.EffectiveVisitsPerHalfMonth >= 0, "Negative visit limit");
                if (card.EffectiveVisitsPerHalfMonth > 0)
                    RequireId(card.OwnerNpcId.Value, "Visit owner NPC");
                Require(Enum.IsDefined(typeof(ActivityRequirementKind), card.RequirementKind), "Unknown activity requirement");
                if (card.RequirementKind != ActivityRequirementKind.None)
                {
                    if (card.RequirementKind == ActivityRequirementKind.TrustQuestStars)
                    {
                        RequireId(card.OwnerNpcId.Value, "Trust quest owner");
                        Require(card.RequiredTrustStars >= 1 && card.RequiredTrustStars <= 3,
                            "Trust quest stars must be 1..3");
                        Require(string.IsNullOrEmpty(card.RequiredEvidenceId.Value), "Unexpected trust quest evidence ID");
                    }
                    else if (card.RequirementKind == ActivityRequirementKind.RelationStage)
                    {
                        RequireId(card.OwnerNpcId.Value, "Relation owner");
                        Require(card.RequiredRelationStage >= 1 && card.RequiredRelationStage <= 3,
                            "Relation stage must be 1..3");
                        Require(string.IsNullOrEmpty(card.RequiredEvidenceId.Value), "Unexpected relation evidence ID");
                    }
                    else
                    {
                        RequireId(card.RequiredEvidenceId.Value, "Required evidence ID");
                        if (card.RequirementKind == ActivityRequirementKind.PriorSuccessfulVisit)
                        {
                            var visit = FindCard(card.RequiredEvidenceId.Value);
                            Require(visit != null && visit.EffectiveVisitsPerHalfMonth > 0 &&
                                visit.OwnerNpcId.Value == card.OwnerNpcId.Value, "Work visit owner mismatch");
                        }
                    }
                    RequireLabel(card.LockReason, "Lock reason");
                    RequireLabel(card.UnlockHint, "Unlock hint");
                }
                if (card.RequirementKind != ActivityRequirementKind.RelationStage)
                    Require(card.RequiredRelationStage == 0, "Undeclared relation gate");
                if (card.RequirementKind != ActivityRequirementKind.TrustQuestStars)
                    Require(card.RequiredTrustStars == 0, "Undeclared trust quest gate");

                bool hasStatId = !string.IsNullOrEmpty(card.PrimaryStatId.Value);
                bool hasStatLabel = !string.IsNullOrEmpty(card.PrimaryStatLabel);
                Require(hasStatId == hasStatLabel, "Partial primary stat pair: " + card.ActivityId.Value);
                Require(hasStatId || card.PrimaryXp == 0, "Primary XP requires a stat: " + card.ActivityId.Value);
                if (hasStatId)
                {
                    RequireId(card.PrimaryStatId.Value, "Primary stat ID: " + card.ActivityId.Value);
                    RequireLabel(card.PrimaryStatLabel, "Primary stat label: " + card.ActivityId.Value);
                }
                Require(hasStatId || card.SecondaryXpRewards.Count == 0,
                    "Secondary XP requires a primary stat: " + card.ActivityId.Value);
                var statIds = new HashSet<string>(StringComparer.Ordinal);
                if (hasStatId) statIds.Add(card.PrimaryStatId.Value);
                foreach (var reward in card.SecondaryXpRewards)
                {
                    Require(reward != null, "Null secondary XP reward: " + card.ActivityId.Value);
                    RequireId(reward.StatId.Value, "Secondary stat ID: " + card.ActivityId.Value);
                    RequireLabel(reward.StatLabel, "Secondary stat label: " + card.ActivityId.Value);
                    Require(reward.Xp > 0, "Secondary XP must be positive: " + card.ActivityId.Value);
                    Require(statIds.Add(reward.StatId.Value), "Duplicate XP stat: " + card.ActivityId.Value);
                }
                Require(card.TotalXp >= 0, "Invalid total XP: " + card.ActivityId.Value);
                if (card.ResultDefinition != null)
                {
                    card.ResultDefinition.Validate(hasStatId);
                    if (card.ResultDefinition.Rule != ActivityResultRule.None)
                        RequireLabel(card.Description, "Result description: " + card.ActivityId.Value);
                }
            }
        }

        private static void RequireId(string value, string label)
        {
            Require(!string.IsNullOrWhiteSpace(value), label + " is empty.");
            for (int i = 0; i < value.Length; i++)
                Require(!char.IsWhiteSpace(value[i]), label + " contains whitespace.");
            // Reject invalid spelling without trimming or changing the identifier.
        }

        private static void RequireLabel(string value, string label)
        {
            Require(!string.IsNullOrWhiteSpace(value), label + " is empty.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Activity plan catalog: " + message);
        }
    }
}
