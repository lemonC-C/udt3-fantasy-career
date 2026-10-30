using System.Collections;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.Debugging
{
    public class CoreEventDebugReader : MonoBehaviour
    {
        [SerializeField] private CoreEventDefinition coreEvent;

        private IEnumerator Start()
        {
            // Wait one frame so CoreEventRunner can finish NEW_RUN / RESUME
            // and activate the definition matching the saved currentEventId.
            yield return null;

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner != null &&
                runner.CoreEvent != null)
            {
                coreEvent =
                    runner.CoreEvent;
            }

            if (coreEvent == null)
            {
                Debug.LogError(
                    "[UDT3] CoreEventDefinition이 연결되어 있지 않습니다.",
                    this);
                yield break;
            }

            Debug.Log(
                $"[UDT3] Core Event Loaded | ID: {coreEvent.EventId} | Name: {coreEvent.DisplayName}",
                this);

            ReadOpeningNode();
            ReadResponsibilityChoiceSets();
        }

        private void ReadOpeningNode()
        {
            string openingNodeId = coreEvent.OpeningNodeId.Value;

            if (string.IsNullOrWhiteSpace(openingNodeId))
            {
                Debug.LogError(
                    "[UDT3] Opening Node ID가 비어 있습니다.",
                    this);
                return;
            }

            CoreNode openingNode = coreEvent.FindNode(openingNodeId);

            if (openingNode == null)
            {
                Debug.LogError(
                    $"[UDT3] Opening Node를 찾지 못했습니다. | ID: {openingNodeId}",
                    this);
                return;
            }

            Debug.Log(
                $"[UDT3] Opening Node Loaded | ID: {openingNode.NodeId} | Type: {openingNode.NodeType} | Dialogue: {openingNode.DialogueBlockId} | Next: {openingNode.NextNodeId}",
                this);
        }

        private void ReadResponsibilityChoiceSets()
        {
            if (coreEvent.ResponsibilityChoiceSets == null ||
                coreEvent.ResponsibilityChoiceSets.Count == 0)
            {
                Debug.LogWarning(
                    "[UDT3] Responsibility Choice Set이 아직 없습니다.",
                    this);
                return;
            }

            for (int setIndex = 0;
                 setIndex < coreEvent.ResponsibilityChoiceSets.Count;
                 setIndex++)
            {
                ResponsibilityChoiceSet choiceSet =
                    coreEvent.ResponsibilityChoiceSets[setIndex];

                if (choiceSet == null)
                {
                    continue;
                }

                int optionCount =
                    choiceSet.Options == null ? 0 : choiceSet.Options.Count;

                Debug.Log(
                    $"[UDT3] Responsibility Choice Set Loaded | ID: {choiceSet.ChoiceSetId} | Options: {optionCount}",
                    this);

                for (int optionIndex = 0; optionIndex < optionCount; optionIndex++)
                {
                    ResponsibilityChoiceOption option =
                        choiceSet.Options[optionIndex];

                    if (option == null)
                    {
                        continue;
                    }

                    Debug.Log(
                        $"[UDT3] Responsibility Option | Branch: {option.BranchId} | Choice: {option.ChoiceId} | TextKey: {option.DisplayTextKey} | Job: {option.JobId} | Next: {option.NextNodeId}",
                        this);
                }
            }
        }
    }
}
