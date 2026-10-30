using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public static class CoreEventResumeValidator
    {
        public static bool TryValidate(
            CoreEventDefinition eventDefinition,
            RunState loadedState,
            out CoreNode resumeNode,
            out string reason)
        {
            resumeNode = null;
            reason = "";

            if (eventDefinition == null)
            {
                reason =
                    "CoreEventDefinition null";

                return false;
            }

            if (loadedState == null)
            {
                reason =
                    "RunState null";

                return false;
            }

            if (loadedState.SaveVersion !=
                RunState.CurrentSaveVersion)
            {
                reason =
                    $"SaveVersion mismatch | File: {loadedState.SaveVersion} | Runtime: {RunState.CurrentSaveVersion}";

                return false;
            }

            string definitionEventId =
                eventDefinition.EventId.Value;

            string loadedEventId =
                loadedState.CurrentEventId.Value;

            if (string.IsNullOrWhiteSpace(
                    definitionEventId) ||
                definitionEventId !=
                    loadedEventId)
            {
                reason =
                    $"Event mismatch | Definition: {definitionEventId} | Save: {loadedEventId}";

                return false;
            }

            if (loadedState.ActiveCoreEventState == null ||
                loadedState.ActiveCoreEventState.EventId.Value !=
                    loadedEventId)
            {
                reason =
                    "ActiveCoreEventState mismatch";

                return false;
            }

            if (loadedState.PlayerState == null ||
                string.IsNullOrWhiteSpace(
                    loadedState.PlayerState.PlayerName) ||
                loadedState.MemoryState == null ||
                loadedState.RelationStates == null ||
                loadedState.EventStates == null ||
                loadedState.JobEvidenceState == null ||
                loadedState.StyleState == null)
            {
                reason =
                    "Required RunState child state / PlayerName / RelationStates missing";

                return false;
            }

            string nodeId =
                loadedState.CurrentNodeId.Value;

            if (string.IsNullOrWhiteSpace(
                nodeId))
            {
                reason =
                    "CurrentNodeId empty";

                return false;
            }

            resumeNode =
                eventDefinition.FindNode(
                    nodeId);

            if (resumeNode == null)
            {
                reason =
                    $"Node not found in current Event data | Node: {nodeId}";

                return false;
            }

            bool hasEventMemory =
                loadedState.MemoryState.FindEventMemoryRecord(
                    loadedEventId) != null;

            bool completed =
                loadedState.EventStates.IsCompleted(
                    loadedEventId);

            if (hasEventMemory !=
                completed)
            {
                reason =
                    $"Completion pair mismatch | EventMemory: {hasEventMemory} | EventCompleted: {completed}";

                return false;
            }

            bool atCompleteNode =
                resumeNode.NodeType.Value ==
                CoreNodeTypeIds.Complete;

            if (atCompleteNode !=
                completed)
            {
                reason =
                    $"Complete Node / EventCompleted mismatch | NodeType: {resumeNode.NodeType} | EventCompleted: {completed}";

                return false;
            }

            return true;
        }
    }
}
