using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class DialoguePresentationResolver
    {
        public const string ConditionAlways =
            "ALWAYS";

        public const string ConditionNpcFamiliarityAtLeast =
            "NPC_FAMILIARITY_AT_LEAST";

        public const string ConditionNpcMemoryTag =
            "NPC_MEMORY_TAG";

        public const string ConditionActiveStyleChoiceEquals =
            "ACTIVE_STYLE_CHOICE_EQUALS";

        public const string ConditionActiveResponsibilityEquals =
            "ACTIVE_RESPONSIBILITY_EQUALS";

        public static bool TryResolve(
            CoreEventDefinition eventDefinition,
            RunState runState,
            CoreNode node,
            out DialoguePresentationBlock block,
            out DialoguePresentationVariant variant)
        {
            block = null;
            variant = null;

            if (eventDefinition == null ||
                node == null)
            {
                return false;
            }

            block =
                eventDefinition.FindDialoguePresentationBlockForNode(
                    node);

            return TryResolveFromBlock(
                block,
                runState,
                out variant);
        }

        public static bool TryResolveBlock(
            CoreEventDefinition eventDefinition,
            RunState runState,
            string dialogueBlockId,
            out DialoguePresentationBlock block,
            out DialoguePresentationVariant variant)
        {
            block = null;
            variant = null;

            if (eventDefinition == null ||
                string.IsNullOrWhiteSpace(
                    dialogueBlockId))
            {
                return false;
            }

            block =
                eventDefinition.FindDialoguePresentationBlock(
                    dialogueBlockId);

            return TryResolveFromBlock(
                block,
                runState,
                out variant);
        }

        private static bool TryResolveFromBlock(
            DialoguePresentationBlock block,
            RunState runState,
            out DialoguePresentationVariant variant)
        {
            variant = null;

            if (block == null ||
                block.Variants == null ||
                block.Variants.Count == 0)
            {
                return false;
            }

            DialoguePresentationVariant fallback =
                null;

            DialoguePresentationVariant bestMatch =
                null;

            for (int i = 0;
                 i < block.Variants.Count;
                 i++)
            {
                DialoguePresentationVariant candidate =
                    block.Variants[i];

                if (candidate == null)
                {
                    continue;
                }

                if (candidate.Fallback)
                {
                    if (fallback == null ||
                        candidate.Priority >
                        fallback.Priority)
                    {
                        fallback =
                            candidate;
                    }
                }

                if (!MatchesCondition(
                    candidate,
                    runState))
                {
                    continue;
                }

                if (bestMatch == null ||
                    candidate.Priority >
                        bestMatch.Priority)
                {
                    bestMatch =
                        candidate;
                }
            }

            variant =
                bestMatch ??
                fallback;

            return variant != null &&
                   variant.Lines != null &&
                   variant.Lines.Count > 0;
        }

        private static bool MatchesCondition(
            DialoguePresentationVariant variant,
            RunState runState)
        {
            bool primaryMatches =
                MatchesSingleCondition(
                    variant.ConditionType,
                    variant.ConditionKey,
                    variant.ConditionValue,
                    runState);

            if (!primaryMatches)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    variant.SecondaryConditionType))
            {
                return true;
            }

            return MatchesSingleCondition(
                variant.SecondaryConditionType,
                variant.SecondaryConditionKey,
                variant.SecondaryConditionValue,
                runState);
        }

        private static bool MatchesSingleCondition(
            string conditionType,
            StableId conditionKey,
            string conditionValue,
            RunState runState)
        {
            if (string.IsNullOrWhiteSpace(
                    conditionType) ||
                conditionType ==
                    ConditionAlways)
            {
                return true;
            }

            if (conditionType ==
                ConditionActiveStyleChoiceEquals)
            {
                return runState != null &&
                       runState.ActiveCoreEventState != null &&
                       runState.ActiveCoreEventState.ChosenStyleChoiceId.Value ==
                           conditionKey.Value;
            }

            if (conditionType ==
                ConditionActiveResponsibilityEquals)
            {
                return runState != null &&
                       runState.ActiveCoreEventState != null &&
                       runState.ActiveCoreEventState.ChosenResponsibilityId.Value ==
                           conditionKey.Value;
            }

            if (conditionType ==
                ConditionNpcMemoryTag)
            {
                if (runState == null ||
                    runState.MemoryState == null ||
                    runState.RelationStates == null)
                {
                    return false;
                }

                string npcId =
                    conditionKey.Value;

                string memoryTagId =
                    conditionValue;

                if (string.IsNullOrWhiteSpace(
                        npcId) ||
                    string.IsNullOrWhiteSpace(
                        memoryTagId))
                {
                    return false;
                }

                return runState.MemoryState.ContainsNpcMemoryTag(
                           npcId,
                           memoryTagId) &&
                       runState.RelationStates.ContainsNpcMemoryTag(
                           npcId,
                           memoryTagId);
            }

            if (conditionType ==
                ConditionNpcFamiliarityAtLeast)
            {
                if (runState == null ||
                    runState.RelationStates == null)
                {
                    return false;
                }

                string npcId =
                    conditionKey.Value;

                if (string.IsNullOrWhiteSpace(
                        npcId))
                {
                    return false;
                }

                if (conditionValue ==
                    "NAME_KNOWN")
                {
                    return runState.RelationStates.GetStageOrDefault(
                               npcId) >= 1;
                }

                if (int.TryParse(
                    conditionValue,
                    out int requiredFamiliarity))
                {
                    return runState.RelationStates.GetFamiliarityOrDefault(
                               npcId) >=
                           requiredFamiliarity;
                }

                return false;
            }

            return false;
        }
    }
}
