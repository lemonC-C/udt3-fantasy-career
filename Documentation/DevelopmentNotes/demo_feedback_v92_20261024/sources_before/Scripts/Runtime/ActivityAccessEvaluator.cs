using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Read-only evidence gate. Never invents purchases, conversations or completion records.</summary>
    public static class ActivityAccessEvaluator
    {
        public static bool IsAvailable(PlanActivityCard card, PlayerState player, MemoryState memory,
            RelationStateStore relations = null, RoutineDialogueState dialogue = null, int halfMonthOffset = -1,
            TrustQuestState trustQuests = null)
        {
            if (card == null) return false;
            if (card.RequirementKind == ActivityRequirementKind.None) return true;
            if (card.RequirementKind == ActivityRequirementKind.TrustQuestStars)
                return trustQuests != null && card.RequiredTrustStars >= 1 && card.RequiredTrustStars <= 3 &&
                    trustQuests.GetTrustStars(card.OwnerNpcId.Value) >= card.RequiredTrustStars;
            if (card.RequirementKind == ActivityRequirementKind.PriorSuccessfulVisit)
            {
                if (dialogue == null || halfMonthOffset < 1) return false;
                // A committed NPC conversation proves a meeting; reservations, absence and onboarding do not.
                foreach (var completed in dialogue.Completed)
                    if (completed.NpcId == card.OwnerNpcId.Value && completed.ActivityId == card.RequiredEvidenceId.Value &&
                        completed.HalfMonthOffset >= 0 && completed.HalfMonthOffset < halfMonthOffset) return true;
                return false;
            }
            if (card.RequirementKind == ActivityRequirementKind.RelationStage)
            {
                // A newly registered first quest adds its real star-based lesson entitlement.
                // Existing Stage/evidence access is retained; unrelated lessons remain unchanged.
                if (card.ModeId.Value == "LEARN" && trustQuests != null &&
                    trustQuests.IsBasicLessonUnlocked(card.OwnerNpcId.Value)) return true;
                var relation = relations?.Find(card.OwnerNpcId.Value);
                return relation != null && relation.Stage >= card.RequiredRelationStage &&
                    relation.Stage <= 3 && (card.RequiredRelationStage < 2 || HasValidTrustEvidence(relation));
            }
            string required = card.RequiredEvidenceId.Value;
            if (string.IsNullOrWhiteSpace(required)) return false;
            if (card.RequirementKind == ActivityRequirementKind.GlobalTag)
                return memory != null && memory.ContainsGlobalTag(required);
            if (card.RequirementKind == ActivityRequirementKind.InventoryItem && player != null && player.InventoryIds != null)
                foreach (StableId item in player.InventoryIds)
                    if (item.Value == required) return true;
            return false;
        }

        private static bool HasValidTrustEvidence(NPCRelationState relation)
        {
            var evidence = relation.TrustEvidenceIds;
            if (evidence == null || evidence.Count == 0) return false;
            foreach (StableId id in evidence)
                if (!PlanXpSettlement.ValidId(id.Value)) return false;
            return true;
        }
    }
}
