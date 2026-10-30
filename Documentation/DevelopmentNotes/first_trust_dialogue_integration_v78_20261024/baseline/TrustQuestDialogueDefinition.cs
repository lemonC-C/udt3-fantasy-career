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

        // New quest scripts have not been authored. Display factual quest UI in the
        // narration surface; never manufacture a new NPC/player conversation.
        public static TrustQuestDialogueDefinition CreateSystem(TrustQuestDefinition quest)
        {
            if (quest == null) throw new ArgumentNullException(nameof(quest));
            string material = quest.ResourceName + " " + quest.Quantity + quest.Unit;
            char ending = material[material.Length - 1];
            bool closedSyllable = ending >= '\uAC00' && ending <= '\uD7A3' && (ending - '\uAC00') % 28 != 0;
            string subjectParticle = closedSyllable ? "이" : "가";
            string objectParticle = closedSyllable ? "을" : "를";
            var definition = new TrustQuestDialogueDefinition {
                schemaVersion = 1, contentVersion = 1, questId = quest.QuestId,
                npcId = quest.NpcId, handoverSceneId = quest.HandoverSceneId,
                nodes = new[] {
                    TrustQuestDialogueNode.System("request_received", quest.NpcName + "의 의뢰 「" + quest.Title + "」\n" + quest.RegionName + "에서 " + material + " 확보"),
                    TrustQuestDialogueNode.System("request_reminder", quest.RegionName + " · " + material),
                    TrustQuestDialogueNode.System("insufficient", "인계할 물품이 부족합니다.\n" + material + subjectParticle + " 필요합니다."),
                    TrustQuestDialogueNode.System("stock_ready", "필요한 물품을 보유하고 있습니다.\n" + material),
                    TrustQuestDialogueNode.System("before_handoff", quest.NpcName + "에게 " + material + objectParticle + " 인계합니다.\n인계한 물품은 보관 수량에서 차감됩니다."),
                    TrustQuestDialogueNode.System("completed", "의뢰 「" + quest.Title + "」를 완료했습니다."),
                    TrustQuestDialogueNode.System("revisit", "완료한 의뢰입니다."),
                    TrustQuestDialogueNode.System("lesson_intro", string.IsNullOrEmpty(quest.LessonDescription) ? "얻은 신뢰는 관계도에서 확인할 수 있습니다." : quest.NpcName + "의 기본수업을 새 계획에 넣을 수 있습니다."),
                    TrustQuestDialogueNode.System("leave_without_change", "물품을 인계하지 않았습니다.")
                }
            };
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
            var quest = TrustQuestDefinitions.Find(questId);
            if (schemaVersion != 1 || contentVersion != 1 || quest == null || npcId != quest.NpcId ||
                handoverSceneId != quest.HandoverSceneId || nodes == null || nodes.Length != RequiredKeys.Length)
                throw new ArgumentException("Trust quest dialogue header or exact node set is invalid.");
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (node == null || !keys.Add(node.Key ?? "") || Array.IndexOf(RequiredKeys, node.Key) < 0 || node.Lines.Count == 0)
                    throw new ArgumentException("Gaius trust quest dialogue node is missing, unsupported or duplicated.");
                foreach (var line in node.Lines)
                    if (line == null || string.IsNullOrWhiteSpace(line.Text) ||
                        (line.Speaker != quest.NpcName && line.Speaker != "나" && line.Speaker != "연출"))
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
        internal static TrustQuestDialogueNode System(string key, string text) => new TrustQuestDialogueNode {
            key = key, lines = new[] { TrustQuestDialogueLine.System(text) }
        };
    }

    [Serializable]
    public sealed class TrustQuestDialogueLine
    {
        [SerializeField] private string speaker;
        [SerializeField] private string text;
        public string Speaker => speaker;
        public string Text => text;
        public bool IsNarration => speaker == "연출";
        internal static TrustQuestDialogueLine System(string text) => new TrustQuestDialogueLine { speaker = "연출", text = text };
    }
}
