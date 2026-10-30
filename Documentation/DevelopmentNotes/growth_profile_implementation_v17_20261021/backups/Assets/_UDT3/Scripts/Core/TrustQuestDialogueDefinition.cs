using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    /// <summary>
    /// Presentation-only lines for Gaius's first trust quest. Local node keys are not
    /// saved event identities. The host owns buttons, conditions, handover and rewards.
    /// </summary>
    [Serializable]
    public sealed class TrustQuestDialogueDefinition
    {
        public const string GaiusQuestId = "QUEST_GAIUS_TRUST_01";
        public const string GaiusNpcId = "NPC_COACHMAN";
        public const string GaiusHandoverSceneId = "DLG_COACHMAN_TRUST_01_HANDOVER";
        private static readonly string[] RequiredKeys =
        {
            "request_received", "request_reminder", "insufficient", "stock_ready",
            "before_handoff", "completed", "revisit", "lesson_intro", "leave_without_change"
        };

        [SerializeField] private int schemaVersion;
        [SerializeField] private int contentVersion;
        [SerializeField] private string questId;
        [SerializeField] private string npcId;
        [SerializeField] private string handoverSceneId;
        [SerializeField] private TrustQuestDialogueNode[] nodes;

        public int SchemaVersion => schemaVersion;
        public int ContentVersion => contentVersion;
        public string QuestId => questId;
        public string NpcId => npcId;
        public string HandoverSceneId => handoverSceneId;
        public IReadOnlyList<TrustQuestDialogueNode> Nodes => Array.AsReadOnly(nodes ?? Array.Empty<TrustQuestDialogueNode>());

        public static TrustQuestDialogueDefinition FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Trust quest dialogue JSON is empty.");
            var definition = JsonUtility.FromJson<TrustQuestDialogueDefinition>(json);
            if (definition == null) throw new ArgumentException("Trust quest dialogue JSON is invalid.");
            definition.Validate();
            return definition;
        }

        public TrustQuestDialogueNode FindNode(string key)
        {
            if (nodes != null)
                foreach (var node in nodes)
                    if (node != null && string.Equals(node.Key, key, StringComparison.Ordinal)) return node;
            return null;
        }

        /// <summary>Validates the standalone presentation resource without reading or changing a run.</summary>
        public void Validate()
        {
            if (schemaVersion != 1 || contentVersion != 1 || questId != GaiusQuestId || npcId != GaiusNpcId ||
                handoverSceneId != GaiusHandoverSceneId || nodes == null || nodes.Length != RequiredKeys.Length)
                throw new ArgumentException("Gaius trust quest dialogue header or exact node set is invalid.");
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (node == null || !keys.Add(node.Key ?? "") || Array.IndexOf(RequiredKeys, node.Key) < 0 || node.Lines.Count == 0)
                    throw new ArgumentException("Gaius trust quest dialogue node is missing, unsupported or duplicated.");
                foreach (var line in node.Lines)
                    if (line == null || string.IsNullOrWhiteSpace(line.Text) ||
                        (line.Speaker != "가이오" && line.Speaker != "나" && line.Speaker != "연출"))
                        throw new ArgumentException("Gaius trust quest dialogue line has an invalid speaker or empty text.");
            }
        }
    }

    [Serializable]
    public sealed class TrustQuestDialogueNode
    {
        [SerializeField] private string key;
        [SerializeField] private TrustQuestDialogueLine[] lines;
        public string Key => key;
        public IReadOnlyList<TrustQuestDialogueLine> Lines => Array.AsReadOnly(lines ?? Array.Empty<TrustQuestDialogueLine>());
    }

    [Serializable]
    public sealed class TrustQuestDialogueLine
    {
        [SerializeField] private string speaker;
        [SerializeField] private string text;
        public string Speaker => speaker;
        public string Text => text;
        public bool IsNarration => speaker == "연출";
    }
}
