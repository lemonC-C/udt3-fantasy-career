using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [CreateAssetMenu(
        fileName = "CoreEventDefinition",
        menuName = "UDT3/Core Event Definition")]
    public class CoreEventDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private StableId eventId;
        [SerializeField] private int coreOrder;
        [SerializeField] private string displayName;

        [Header("Content Metadata")]
        [SerializeField] private int contentSchemaVersion =
            CoreEventContentSchema.LegacyVersion;
        [SerializeField] private int contentVersion = 1;
        [SerializeField] private StableId locationId;

        [Header("Graph")]
        [SerializeField] private StableId openingNodeId;
        [SerializeField] private List<CoreNode> nodes =
            new List<CoreNode>();

        [Header("Responsibility Choices")]
        [SerializeField] private List<ResponsibilityChoiceSet> responsibilityChoiceSets =
            new List<ResponsibilityChoiceSet>();

        [Header("Style Choices")]
        [SerializeField] private List<StyleChoiceSet> styleChoiceSets =
            new List<StyleChoiceSet>();

        [Header("Stat Gates")]
        [SerializeField] private List<StatGateData> statGates =
            new List<StatGateData>();

        [Header("Result Operations")]
        [SerializeField] private List<ResultOperationData> resultOperations =
            new List<ResultOperationData>();

        [Header("Dialogue Presentation — U3")]
        [SerializeField] private List<DialoguePresentationBlock> dialoguePresentationBlocks =
            new List<DialoguePresentationBlock>();

        [Header("Choice / Gate Presentation Text — U3")]
        [SerializeField] private List<PresentationTextEntry> presentationTexts =
            new List<PresentationTextEntry>();

        [Header("Completion Payload Bridge — U3")]
        [SerializeField] private List<CoreCompletionPayloadData> completionPayloads =
            new List<CoreCompletionPayloadData>();

        public StableId EventId => eventId;
        public int CoreOrder => coreOrder;
        public string DisplayName => displayName;
        public int ContentSchemaVersion => contentSchemaVersion;
        public int ContentVersion => contentVersion;
        public StableId LocationId => locationId;
        public StableId OpeningNodeId => openingNodeId;
        public IReadOnlyList<CoreNode> Nodes => nodes;
        public IReadOnlyList<ResponsibilityChoiceSet> ResponsibilityChoiceSets =>
            responsibilityChoiceSets;
        public IReadOnlyList<StyleChoiceSet> StyleChoiceSets =>
            styleChoiceSets;
        public IReadOnlyList<StatGateData> StatGates =>
            statGates;
        public IReadOnlyList<ResultOperationData> ResultOperations =>
            resultOperations;
        public IReadOnlyList<DialoguePresentationBlock> DialoguePresentationBlocks =>
            dialoguePresentationBlocks;
        public IReadOnlyList<PresentationTextEntry> PresentationTexts =>
            presentationTexts;
        public IReadOnlyList<CoreCompletionPayloadData> CompletionPayloads =>
            completionPayloads;

        public CoreNode FindNode(
            string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId) ||
                nodes == null)
            {
                return null;
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                CoreNode node = nodes[i];

                if (node != null &&
                    node.NodeId.Value == nodeId)
                {
                    return node;
                }
            }

            return null;
        }

        public ResponsibilityChoiceSet FindResponsibilityChoiceSet(
            string choiceSetId)
        {
            if (string.IsNullOrWhiteSpace(choiceSetId) ||
                responsibilityChoiceSets == null)
            {
                return null;
            }

            for (int i = 0;
                 i < responsibilityChoiceSets.Count;
                 i++)
            {
                ResponsibilityChoiceSet choiceSet =
                    responsibilityChoiceSets[i];

                if (choiceSet != null &&
                    choiceSet.ChoiceSetId.Value ==
                    choiceSetId)
                {
                    return choiceSet;
                }
            }

            return null;
        }

        public StyleChoiceSet FindStyleChoiceSet(
            string choiceSetId)
        {
            if (string.IsNullOrWhiteSpace(choiceSetId) ||
                styleChoiceSets == null)
            {
                return null;
            }

            for (int i = 0;
                 i < styleChoiceSets.Count;
                 i++)
            {
                StyleChoiceSet choiceSet =
                    styleChoiceSets[i];

                if (choiceSet != null &&
                    choiceSet.ChoiceSetId.Value ==
                    choiceSetId)
                {
                    return choiceSet;
                }
            }

            return null;
        }

        public StatGateData FindStatGate(
            string gateId)
        {
            if (string.IsNullOrWhiteSpace(gateId) ||
                statGates == null)
            {
                return null;
            }

            for (int i = 0;
                 i < statGates.Count;
                 i++)
            {
                StatGateData gate =
                    statGates[i];

                if (gate != null &&
                    gate.GateId.Value ==
                    gateId)
                {
                    return gate;
                }
            }

            return null;
        }

        public CoreCompletionPayloadData FindCompletionPayload(
            string sourceResultNodeId)
        {
            if (string.IsNullOrWhiteSpace(
                    sourceResultNodeId) ||
                completionPayloads == null)
            {
                return null;
            }

            for (int i = 0;
                 i < completionPayloads.Count;
                 i++)
            {
                CoreCompletionPayloadData payload =
                    completionPayloads[i];

                if (payload != null &&
                    payload.SourceResultNodeId.Value ==
                    sourceResultNodeId)
                {
                    return payload;
                }
            }

            return null;
        }

        public string FindPresentationText(
            string sourceId)
        {
            if (string.IsNullOrWhiteSpace(sourceId) ||
                presentationTexts == null)
            {
                return "";
            }

            for (int i = 0;
                 i < presentationTexts.Count;
                 i++)
            {
                PresentationTextEntry entry =
                    presentationTexts[i];

                if (entry != null &&
                    entry.SourceId.Value ==
                    sourceId)
                {
                    return entry.Text ?? "";
                }
            }

            return "";
        }

        public DialoguePresentationBlock FindDialoguePresentationBlockForNode(
            CoreNode node)
        {
            if (node == null ||
                dialoguePresentationBlocks == null)
            {
                return null;
            }

            string dialogueBlockId =
                node.DialogueBlockId.Value;

            if (!string.IsNullOrWhiteSpace(
                dialogueBlockId))
            {
                DialoguePresentationBlock byDialogueId =
                    FindDialoguePresentationBlock(
                        dialogueBlockId);

                if (byDialogueId != null)
                {
                    return byDialogueId;
                }
            }

            string nodeId =
                node.NodeId.Value;

            if (string.IsNullOrWhiteSpace(
                nodeId))
            {
                return null;
            }

            for (int i = 0;
                 i < dialoguePresentationBlocks.Count;
                 i++)
            {
                DialoguePresentationBlock block =
                    dialoguePresentationBlocks[i];

                if (block != null &&
                    block.SourceNodeId.Value ==
                    nodeId)
                {
                    return block;
                }
            }

            return null;
        }

        public DialoguePresentationBlock FindDialoguePresentationBlock(
            string dialogueBlockId)
        {
            if (string.IsNullOrWhiteSpace(dialogueBlockId) ||
                dialoguePresentationBlocks == null)
            {
                return null;
            }

            for (int i = 0;
                 i < dialoguePresentationBlocks.Count;
                 i++)
            {
                DialoguePresentationBlock block =
                    dialoguePresentationBlocks[i];

                if (block != null &&
                    block.DialogueBlockId.Value ==
                    dialogueBlockId)
                {
                    return block;
                }
            }

            return null;
        }

        public ResultOperationData FindResultOperation(
            string operationId)
        {
            if (string.IsNullOrWhiteSpace(operationId) ||
                resultOperations == null)
            {
                return null;
            }

            for (int i = 0;
                 i < resultOperations.Count;
                 i++)
            {
                ResultOperationData operation =
                    resultOperations[i];

                if (operation != null &&
                    operation.OperationId.Value ==
                    operationId)
                {
                    return operation;
                }
            }

            return null;
        }

        public ResultOperationData FindResultOperationBySourceChoice(
            string sourceChoiceId,
            string operationType)
        {
            if (string.IsNullOrWhiteSpace(sourceChoiceId) ||
                resultOperations == null)
            {
                return null;
            }

            for (int i = 0;
                 i < resultOperations.Count;
                 i++)
            {
                ResultOperationData operation =
                    resultOperations[i];

                if (operation == null)
                {
                    continue;
                }

                if (operation.SourceChoiceId.Value ==
                    sourceChoiceId &&
                    operation.Type.Value ==
                    operationType)
                {
                    return operation;
                }
            }

            return null;
        }
    }
}
