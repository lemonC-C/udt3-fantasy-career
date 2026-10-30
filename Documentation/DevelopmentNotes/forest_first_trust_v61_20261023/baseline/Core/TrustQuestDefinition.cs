using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace UDT3.Core
{
    /// <summary>An immutable, registered item-handover contract. Display text is not invented NPC dialogue.</summary>
    public sealed class TrustQuestDefinition
    {
        public string QuestId { get; }
        public string NpcId { get; }
        public string NpcName { get; }
        public string Title { get; }
        public string ResourceId { get; }
        public string ResourceName { get; }
        public string Unit { get; }
        public int Quantity { get; }
        public string RegionId { get; }
        public string RegionName { get; }
        public int Stage { get; }
        public int MinimumAffinity { get; }
        public int AffinityThreshold => MinimumAffinity;
        public string PreviousQuestId { get; }
        public string HandoverSceneId { get; }
        public string DialogueResourcePath { get; }
        public string RequestText { get; }
        public string CompletionText { get; }
        public string LessonDescription { get; }
        public int DefinitionVersion => 1;
        public string DefinitionHash { get; }
        public int CompletionAffinityGain => 2;

        internal TrustQuestDefinition(string quest, string npc, string npcName, string title, string resource,
            string resourceName, string unit, int quantity, string region, string regionName, int stage,
            int affinity, string previous, string scene, string dialogue, string request,
            string completion, string lesson)
        {
            QuestId = quest; NpcId = npc; NpcName = npcName; Title = title;
            ResourceId = resource; ResourceName = resourceName; Unit = unit; Quantity = quantity;
            RegionId = region; RegionName = regionName; Stage = stage; MinimumAffinity = affinity;
            PreviousQuestId = previous; HandoverSceneId = scene; DialogueResourcePath = dialogue;
            RequestText = request; CompletionText = completion; LessonDescription = lesson;
            // Rule identity excludes prose, so an approved text edit cannot silently change a saved requirement.
            string canonical = "trust_quest_rules_v1\n" + QuestId + "\n" + NpcId + "\n" +
                Stage.ToString(CultureInfo.InvariantCulture) + "\n" + MinimumAffinity.ToString(CultureInfo.InvariantCulture) + "\n" +
                (PreviousQuestId ?? "") + "\n" + ResourceId + "\n" + Quantity.ToString(CultureInfo.InvariantCulture) + "\n" +
                Unit + "\n" + RegionId + "\n" + HandoverSceneId + "\n" +
                DefinitionVersion.ToString(CultureInfo.InvariantCulture) + "\n" + CompletionAffinityGain.ToString(CultureInfo.InvariantCulture);
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(canonical));
                var hex = new StringBuilder(bytes.Length * 2);
                foreach (byte value in bytes) hex.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                DefinitionHash = hex.ToString();
            }
        }
    }

    /// <summary>
    /// v60 subset: eight registered contracts from the adopted 39-quest table; not full manuscripts.
    /// Source: Notion 3ff5072731a78194ba68d6456a9546de sections 2 and 12; v6 quests_catalog.json.
    /// Only Gaius first has approved full dialogue; other null prose fields deliberately use factual system presentation.
    /// </summary>
    public static class TrustQuestDefinitions
    {
        public const string PhoebeFirstQuestId="QUEST_PHOEBE_TRUST_01";
        public const string BaruchFirstQuestId="QUEST_BARUCH_TRUST_01";
        public const string JoannaFirstQuestId="QUEST_JOANNA_TRUST_01";
        public const string WildMintLeafId="RESOURCE_WILD_MINT_LEAF";
        public const string LargeFeatherId="RESOURCE_INTACT_LARGE_FEATHER";
        public const string PackingStrawId="RESOURCE_PACKING_STRAW";
        public const string GaiusFirstQuestId = "QUEST_GAIUS_TRUST_01";
        public const string GaiusSecondQuestId = "QUEST_GAIUS_TRUST_02";
        public const string HuramFirstQuestId = "QUEST_HURAM_TRUST_01";
        public const string IdroFirstQuestId = "QUEST_IDRO_TRUST_01";
        public const string IdroSecondQuestId = "QUEST_IDRO_TRUST_02";
        public const string SoftDryGrassId = "RESOURCE_SOFT_DRY_GRASS";
        public const string ThickFiberStalksId = "RESOURCE_THICK_FIBER_STALKS";
        public const string ResinLumpsId = "RESOURCE_RESIN_LUMPS";
        public const string ToughGrassStalksId = "RESOURCE_TOUGH_GRASS_STALKS";

        private static readonly IReadOnlyList<TrustQuestDefinition> Definitions = Array.AsReadOnly(new[]
        {
            new TrustQuestDefinition(PhoebeFirstQuestId,"NPC_HERBALIST","뵈뵈","그림과 같은 잎",
                WildMintLeafId,"들박하 잎","장",6,"E1","동쪽 초장",1,30,null,
                "DLG_HERBALIST_TRUST_01_HANDOVER",null,"들박하 잎 6장",null,"약재 판별 배우기"),
            new TrustQuestDefinition(BaruchFirstQuestId,"NPC_SCRIBE","바룩","다시 쓸 깃촉",
                LargeFeatherId,"온전한 큰 깃털","개",3,"E1","동쪽 초장",1,30,null,
                "DLG_SCRIBE_TRUST_01_HANDOVER",null,"온전한 큰 깃털 3개",null,"기록 대조 배우기"),
            new TrustQuestDefinition(JoannaFirstQuestId,"NPC_STOREKEEPER","요안나","상자가 덜 흔들리게",
                PackingStrawId,"짚풀","묶음",3,"E1","동쪽 초장",1,30,null,
                "DLG_STOREKEEPER_TRUST_01_HANDOVER",null,"짚풀 3묶음",null,"물류·장부 흐름 배우기"),
            new TrustQuestDefinition(GaiusFirstQuestId, "NPC_COACHMAN", "가이오", "말이 쉴 자리",
                SoftDryGrassId, "부드러운 마른풀", "묶음", 3, "W1", "서쪽 초장", 1, 30, null,
                "DLG_COACHMAN_TRUST_01_HANDOVER", "TrustQuests/GaiusFirstTrust", "부드러운 마른풀 3묶음",
                "잘 말랐네. 오늘은 이걸로 자리를 갈아주면 되겠다.", "수레·길 판단 배우기"),
            new TrustQuestDefinition(GaiusSecondQuestId, "NPC_COACHMAN", "가이오", "묶는 줄도 닳으니까",
                ThickFiberStalksId, "두꺼운 섬유줄기", "묶음", 4, "S2", "서쪽 광야", 2, 60, GaiusFirstQuestId,
                "DLG_COACHMAN_TRUST_02_HANDOVER", null, "두꺼운 섬유줄기 4묶음", null, null),
            new TrustQuestDefinition(HuramFirstQuestId, "NPC_BLACKSMITH", "후람", "손잡이를 다시 잡으려면",
                ResinLumpsId, "송진 덩이", "개", 2, "E2", "동쪽 숲길", 1, 30, null,
                "DLG_BLACKSMITH_TRUST_01_HANDOVER", null, "송진 덩이 2개", null, "철제 고리 제작 배우기"),
            new TrustQuestDefinition(IdroFirstQuestId, "NPC_CHIEF", "이드로", "표지가 바람에 풀리지 않게",
                ToughGrassStalksId, "질긴 풀줄기", "묶음", 3, "S1", "남쪽 초장", 1, 30, null,
                "DLG_CHIEF_TRUST_01_HANDOVER", null, "질긴 풀줄기 3묶음", null, null),
            new TrustQuestDefinition(IdroSecondQuestId, "NPC_CHIEF", "이드로", "비 맞는 게시판",
                ResinLumpsId, "송진 덩이", "개", 4, "E2", "동쪽 숲길", 2, 60, IdroFirstQuestId,
                "DLG_CHIEF_TRUST_02_HANDOVER", null, "송진 덩이 4개", null, null)
        });

        public static IReadOnlyList<TrustQuestDefinition> All => Definitions;
        public static TrustQuestDefinition Find(string questId)
        {
            foreach (var definition in Definitions)
                if (string.Equals(definition.QuestId, questId, StringComparison.Ordinal)) return definition;
            return null;
        }
    }
}
