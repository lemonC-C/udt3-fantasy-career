using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public sealed class RoutineDialogueDefinition
    {
        [SerializeField] private int schemaVersion;
        [SerializeField] private int contentVersion;
        [SerializeField] private string sceneId;
        [SerializeField] private string npcId;
        [SerializeField] private string activityId;
        [SerializeField] private string openingNodeId;
        [SerializeField] private int requiredStage;
        [SerializeField] private bool allowHigherStages;
        [SerializeField] private bool requiresKnownFirstGeneralConversation;
        [SerializeField] private string completionGlobalTagId;
        [SerializeField] private RoutineDialogueNode[] nodes;
        [SerializeField] private bool repeatable;
        [SerializeField] private bool ordinaryRevisit;
        public bool OrdinaryRevisit => ordinaryRevisit;
        [SerializeField] private bool afterFirstTrust;
        public bool AfterFirstTrust => afterFirstTrust;
        [SerializeField] private bool choiceFree;
        [SerializeField] private bool avoidImmediateRepeat;
        public bool ChoiceFree => choiceFree;
        public bool AvoidImmediateRepeat => avoidImmediateRepeat;
        [SerializeField] private string requiredCompletedSceneId;
        [SerializeField] private string situationTitle;
        [SerializeField] private string situationText;
        [SerializeField] private int requiredVisitOrdinal;
        [SerializeField] private string requiredPriorChoiceId;
        [SerializeField] private string requiredPriorOpeningMode;
        public string RequiredPriorChoiceId => requiredPriorChoiceId;
        public string RequiredPriorOpeningMode => requiredPriorOpeningMode;
        [SerializeField] private bool requiresActualPlayerName;
        public bool RequiresActualPlayerName => requiresActualPlayerName;
        public bool RequiresExplicitSituation => !string.IsNullOrEmpty(situationText);
        public bool Repeatable => repeatable;
        public string RequiredCompletedSceneId => requiredCompletedSceneId;
        public string SituationTitle => situationTitle;
        public string SituationText => situationText;
        public int RequiredVisitOrdinal => requiredVisitOrdinal;
        public int SchemaVersion => schemaVersion;
        public int ContentVersion => contentVersion;
        public string SceneId => sceneId;
        public string NpcId => npcId;
        public string ActivityId => activityId;
        public string OpeningNodeId => openingNodeId;
        public int RequiredStage => requiredStage;
        // Most authored routines belong to exactly one stage. Only content that explicitly
        // says "stage N or above" opts into this range; saves retain their existing stage.
        public bool SupportsStage(int stage) => stage >= requiredStage && stage <= 3 &&
            (allowHigherStages || stage == requiredStage);
        public bool RequiresKnownFirstGeneralConversation => requiresKnownFirstGeneralConversation;
        public string CompletionGlobalTagId => completionGlobalTagId;
        public IReadOnlyList<RoutineDialogueNode> Nodes => Array.AsReadOnly(nodes);

        public static RoutineDialogueDefinition FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Routine dialogue JSON is empty.");
            var definition = JsonUtility.FromJson<RoutineDialogueDefinition>(json);
            if (definition == null) throw new ArgumentException("Routine dialogue JSON is invalid.");
            definition.Validate();
            return definition;
        }

        public RoutineDialogueNode FindNode(string id)
        {
            if (nodes != null) foreach (var node in nodes)
                if (node != null && node.NodeId == id) return node;
            return null;
        }

        public void Validate()
        {
            if (afterFirstTrust && !ordinaryRevisit)
                throw new ArgumentException("First trust callback must be an ordinary revisit.");
            if ((!string.IsNullOrEmpty(requiredPriorChoiceId) || !string.IsNullOrEmpty(requiredPriorOpeningMode)) &&
                (!RequiresExplicitSituation || string.IsNullOrWhiteSpace(requiredPriorChoiceId) ||
                 (requiredPriorOpeningMode!="BASE" && requiredPriorOpeningMode!="CONDITIONAL")))
                throw new ArgumentException("Prior choice requires explicit scene and known opening mode.");
            if (choiceFree && !repeatable) throw new ArgumentException("Choice-free dialogue requires explicit repeat context.");
            if (ordinaryRevisit && (!repeatable || !choiceFree || requiresKnownFirstGeneralConversation ||
                string.IsNullOrWhiteSpace(requiredCompletedSceneId) || requiredCompletedSceneId == sceneId ||
                RequiresExplicitSituation || requiredVisitOrdinal != 0 || !string.IsNullOrEmpty(completionGlobalTagId) ||
                !string.IsNullOrEmpty(requiredPriorChoiceId) || !string.IsNullOrEmpty(requiredPriorOpeningMode) || requiresActualPlayerName))
                throw new ArgumentException("Ordinary revisit requires a prior conversation and no situation, visit ordinal or new effects.");
            if (!ordinaryRevisit && (repeatable || RequiresExplicitSituation) && (requiresKnownFirstGeneralConversation || string.IsNullOrWhiteSpace(requiredCompletedSceneId) ||
                requiredCompletedSceneId == sceneId || string.IsNullOrWhiteSpace(situationTitle) || string.IsNullOrWhiteSpace(situationText) ||
                requiredVisitOrdinal < 1 || requiredVisitOrdinal > 2 || !string.IsNullOrEmpty(completionGlobalTagId)))
                throw new ArgumentException("Repeat dialogue requires a prior scene, explicit situation and bounded visit ordinal, without new effects.");
            if (!ordinaryRevisit && !repeatable && !RequiresExplicitSituation && (!string.IsNullOrEmpty(requiredCompletedSceneId) || requiredVisitOrdinal != 0))
                throw new ArgumentException("First dialogue cannot declare repeat-only conditions.");
            if (schemaVersion != 1 || contentVersion <= 0 || string.IsNullOrWhiteSpace(sceneId) ||
                string.IsNullOrWhiteSpace(npcId) || string.IsNullOrWhiteSpace(activityId) ||
                requiredStage < 0 || requiredStage > 3 || nodes == null || nodes.Length == 0)
                throw new ArgumentException("Routine dialogue header is invalid.");
            if (!string.IsNullOrEmpty(completionGlobalTagId) && string.IsNullOrWhiteSpace(completionGlobalTagId))
                throw new ArgumentException("Routine dialogue completion tag is invalid.");
            var ids = new HashSet<string>(StringComparer.Ordinal) { sceneId };
            int choiceNodes = 0, endNodes = 0;
            foreach (var node in nodes)
            {
                if (node == null || string.IsNullOrWhiteSpace(node.NodeId) || !ids.Add(node.NodeId))
                    throw new ArgumentException("Routine dialogue node ID is missing or duplicated.");
                if (node.Kind == "Choice")
                {
                    choiceNodes++;
                    if (node.Lines.Count != 0 || node.Choices.Count < 2 || !string.IsNullOrEmpty(node.NextNodeId))
                        throw new ArgumentException("Routine dialogue choice node is invalid.");
                    foreach (var choice in node.Choices)
                        if (choice == null || string.IsNullOrWhiteSpace(choice.ChoiceId) || !ids.Add(choice.ChoiceId) ||
                            string.IsNullOrWhiteSpace(choice.Text) || string.IsNullOrWhiteSpace(choice.NextNodeId))
                            throw new ArgumentException("Routine dialogue choice is invalid.");
                }
                else if (node.Kind == "Lines" || node.Kind == "End")
                {
                    ValidateLines(node.Lines);
                    if (node.Choices.Count != 0 || (node.Kind == "Lines" && string.IsNullOrWhiteSpace(node.NextNodeId)) ||
                        (node.Kind == "End" && !string.IsNullOrEmpty(node.NextNodeId)))
                        throw new ArgumentException("Routine dialogue line node has invalid exits.");
                    if (node.Kind == "End") endNodes++;
                }
                else throw new ArgumentException("Unsupported routine dialogue node kind.");
                if (node.ConditionalOpening != null && node.ConditionalOpening.HasPayload)
                {
                    if (node.NodeId != openingNodeId || node.Kind != "Lines" ||
                        string.IsNullOrWhiteSpace(node.ConditionalOpening.RequiredCompletedEventId))
                        throw new ArgumentException("Conditional opening must belong to the opening line node.");
                    ValidateLines(node.ConditionalOpening.Lines);
                }
            }
            // The first production slice has one authored decision and a shared terminal.
            // Reject unsupported graph shapes instead of silently losing additional choices in Save.
            if (choiceNodes != (choiceFree ? 0 : 1) || endNodes != 1 ||
                (choiceFree ? FindNode(openingNodeId) == null : FindNode(openingNodeId)?.Kind != "Lines"))
                throw new ArgumentException("Routine dialogue requires one decision and one terminal.");
            foreach (var node in nodes)
            {
                if (node.Kind == "Lines" && FindNode(node.NextNodeId) == null)
                    throw new ArgumentException("Routine dialogue next node is missing.");
                foreach (var choice in node.Choices)
                    if (FindNode(choice.NextNodeId) == null)
                        throw new ArgumentException("Routine dialogue choice target is missing.");
            }
            var reached = new HashSet<string>(StringComparer.Ordinal);
            Visit(FindNode(openingNodeId), new HashSet<string>(StringComparer.Ordinal), reached, false);
            if (reached.Count != nodes.Length) throw new ArgumentException("Routine dialogue contains unreachable nodes.");
        }

        private void Visit(RoutineDialogueNode node, HashSet<string> path, HashSet<string> reached, bool chose)
        {
            if (!path.Add(node.NodeId)) throw new ArgumentException("Routine dialogue loops are not supported.");
            reached.Add(node.NodeId);
            if (node.Kind == "End" && !chose && !choiceFree) throw new ArgumentException("Routine dialogue terminal bypasses the decision.");
            if (node.Kind == "Choice") foreach (var choice in node.Choices)
                Visit(FindNode(choice.NextNodeId), new HashSet<string>(path, StringComparer.Ordinal), reached, true);
            else if (node.Kind == "Lines") Visit(FindNode(node.NextNodeId), path, reached, chose);
        }

        private static void ValidateLines(IReadOnlyList<RoutineDialogueLine> lines)
        {
            if (lines.Count == 0) throw new ArgumentException("Routine dialogue line block is empty.");
            foreach (var line in lines)
                if (line == null || string.IsNullOrWhiteSpace(line.Text) ||
                    (line.SpeakerKind != "Narration" && line.SpeakerKind != "Dialogue") ||
                    (line.SpeakerKind == "Dialogue" && (string.IsNullOrWhiteSpace(line.SpeakerId) || string.IsNullOrWhiteSpace(line.SpeakerLabel))))
                    throw new ArgumentException("Routine dialogue line is invalid.");
        }
    }

    [Serializable]
    public sealed class RoutineDialogueNode
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string kind;
        [SerializeField] private RoutineDialogueLine[] lines;
        [SerializeField] private RoutineDialogueChoice[] choices;
        [SerializeField] private string nextNodeId;
        [SerializeField] private RoutineDialogueOpening conditionalOpening;
        public string NodeId => nodeId;
        public string Kind => kind;
        public IReadOnlyList<RoutineDialogueLine> Lines => Array.AsReadOnly(lines ?? Array.Empty<RoutineDialogueLine>());
        public IReadOnlyList<RoutineDialogueChoice> Choices => Array.AsReadOnly(choices ?? Array.Empty<RoutineDialogueChoice>());
        public string NextNodeId => nextNodeId;
        public RoutineDialogueOpening ConditionalOpening => conditionalOpening;
    }

    [Serializable]
    public sealed class RoutineDialogueLine
    {
        [SerializeField] private string speakerKind;
        [SerializeField] private string speakerId;
        [SerializeField] private string speakerLabel;
        [SerializeField] private string text;
        public string SpeakerKind => speakerKind;
        public string SpeakerId => speakerId;
        public string SpeakerLabel => speakerLabel;
        public string Text => text;
    }

    [Serializable]
    public sealed class RoutineDialogueChoice
    {
        [SerializeField] private string choiceId;
        [SerializeField] private string text;
        [SerializeField] private string nextNodeId;
        public string ChoiceId => choiceId;
        public string Text => text;
        public string NextNodeId => nextNodeId;
    }

    [Serializable]
    public sealed class RoutineDialogueOpening
    {
        [SerializeField] private string requiredCompletedEventId;
        [SerializeField] private string requiredPriorChoiceId;
        [SerializeField] private string requiredPriorOpeningMode;
        public string RequiredPriorChoiceId => requiredPriorChoiceId;
        public string RequiredPriorOpeningMode => requiredPriorOpeningMode;
        [SerializeField] private bool requiresActualPlayerName;
        [SerializeField] private RoutineDialogueLine[] lines;
        public string RequiredCompletedEventId => requiredCompletedEventId;
        public bool RequiresActualPlayerName => requiresActualPlayerName;
        public IReadOnlyList<RoutineDialogueLine> Lines => Array.AsReadOnly(lines ?? Array.Empty<RoutineDialogueLine>());
        public bool HasPayload => !string.IsNullOrEmpty(requiredCompletedEventId) || requiresActualPlayerName || Lines.Count > 0;
    }
}
