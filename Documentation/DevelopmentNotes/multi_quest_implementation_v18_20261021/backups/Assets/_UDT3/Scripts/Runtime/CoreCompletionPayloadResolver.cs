using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class CoreCompletionPayloadResolver
    {
        public const string ReasonMissingRuntime =
            "MISSING_RUNTIME_STATE";

        public const string ReasonMissingResultNode =
            "MISSING_RESULT_NODE";

        public const string ReasonNoLockedPayload =
            "NO_LOCKED_COMPLETION_PAYLOAD";

        public static bool TryResolve(
            CoreEventDefinition eventDefinition,
            RunState runState,
            out StableId resultStateId,
            out StableId statVariantId,
            out List<StableId> notableMemoryTags,
            out List<StableId> storyRevealIds,
            out StableId npcMemoryOperationId,
            out StableId npcMemoryNpcId,
            out StableId npcMemoryTagId,
            out string failureReason)
        {
            resultStateId =
                new StableId("");

            statVariantId =
                new StableId("");

            notableMemoryTags =
                new List<StableId>();

            storyRevealIds =
                new List<StableId>();

            npcMemoryOperationId =
                new StableId("");

            npcMemoryNpcId =
                new StableId("");

            npcMemoryTagId =
                new StableId("");

            failureReason = "";

            if (eventDefinition == null ||
                runState == null ||
                runState.ActiveCoreEventState == null)
            {
                failureReason =
                    ReasonMissingRuntime;

                return false;
            }

            string resultNodeId =
                runState.ActiveCoreEventState.ResultNodeId.Value;

            if (string.IsNullOrWhiteSpace(
                resultNodeId))
            {
                failureReason =
                    ReasonMissingResultNode;

                return false;
            }

            CoreCompletionPayloadData payload =
                eventDefinition.FindCompletionPayload(
                    resultNodeId);

            if (payload == null)
            {
                failureReason =
                    ReasonNoLockedPayload;

                return false;
            }

            resultStateId =
                new StableId(
                    payload.ResultStateId.Value);

            statVariantId =
                new StableId(
                    payload.StatVariantId.Value);

            CopyIds(
                payload.NotableMemoryTagIds,
                notableMemoryTags);

            CopyIds(
                payload.StoryRevealIds,
                storyRevealIds);

            npcMemoryOperationId =
                new StableId(
                    payload.NpcMemoryOperationId.Value);

            npcMemoryNpcId =
                new StableId(
                    payload.NpcMemoryNpcId.Value);

            npcMemoryTagId =
                new StableId(
                    payload.NpcMemoryTagId.Value);

            return true;
        }

        private static void CopyIds(
            IReadOnlyList<StableId> source,
            List<StableId> destination)
        {
            if (source == null ||
                destination == null)
            {
                return;
            }

            for (int i = 0;
                 i < source.Count;
                 i++)
            {
                destination.Add(
                    new StableId(
                        source[i].Value));
            }
        }
    }
}
