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
    /// v70 subset: thirty-nine registered contracts from the adopted 39-quest table; not full manuscripts.
    /// Source: Notion 3ff5072731a78194ba68d6456a9546de sections 2 and 12; v6 quests_catalog.json.
    /// All thirty-nine registered trust quests have approved dialogue resources.
    /// </summary>
    public static class TrustQuestDefinitions
    {
        public const string BenaiahSecondQuestId="QUEST_BENAIAH_TRUST_02";
        public const string BaruchSecondQuestId="QUEST_BARUCH_TRUST_02";
        public const string MarthaSecondQuestId="QUEST_MARTHA_TRUST_02";
        public const string PatrolShadePlatesId="RESOURCE_PATROL_SHADE_PLATES";
        public const string BlankBindingPaperId="RESOURCE_BLANK_BINDING_PAPER";
        public const string SealedGuestParcelId="RESOURCE_SEALED_GUEST_PARCEL";
        public const string LydiaSecondQuestId="QUEST_LYDIA_TRUST_02";
        public const string TabithaSecondQuestId="QUEST_TABITHA_TRUST_02";
        public const string RhodaSecondQuestId="QUEST_RHODA_TRUST_02";
        public const string CoarseSaltCrystalsId="RESOURCE_COARSE_SALT_CRYSTALS";
        public const string EmptySeashellsId="RESOURCE_INTACT_EMPTY_SEASHELLS";
        public const string HuramSecondQuestId="QUEST_HURAM_TRUST_02";
        public const string GrindingStoneOreId="RESOURCE_GRINDING_STONE_ORE";
        public const string TitusSecondQuestId="QUEST_TITUS_TRUST_02";
        public const string RoundedStonesId="RESOURCE_ROUNDED_STONES";
        public const string EthanSecondQuestId="QUEST_ETHAN_TRUST_02";
        public const string FlintSamplesId="RESOURCE_FLINT_SAMPLES";
        public const string PhoebeSecondQuestId="QUEST_PHOEBE_TRUST_02";
        public const string JoannaSecondQuestId="QUEST_JOANNA_TRUST_02";
        public const string DryWangolStemsId="RESOURCE_DRY_WANGOL_STEMS";
        public const string StraightReedStemsId="RESOURCE_STRAIGHT_REED_STEMS";
        public const string BenaiahFirstQuestId="QUEST_BENAIAH_TRUST_01";
        public const string TitusFirstQuestId="QUEST_TITUS_TRUST_01";
        public const string CattailFluffId="RESOURCE_CATTAIL_FLUFF";
        public const string StraightBranchesId="RESOURCE_STRAIGHT_BRANCHES";
        public const string LydiaFirstQuestId="QUEST_LYDIA_TRUST_01";
        public const string DryVineStemsId="RESOURCE_DRY_VINE_STEMS";
        public const string MarthaFirstQuestId="QUEST_MARTHA_TRUST_01";
        public const string WildBerriesBasketId="RESOURCE_WILD_BERRIES_BASKET";
        public const string TabithaFirstQuestId="QUEST_TABITHA_TRUST_01";
        public const string VineBarkFiberId="RESOURCE_VINE_BARK_FIBER";
        public const string EthanFirstQuestId="QUEST_ETHAN_TRUST_01";
        public const string ArrowPracticeBranchesId="RESOURCE_ARROW_PRACTICE_BRANCHES";
        public const string RhodaFirstQuestId="QUEST_RHODA_TRUST_01";
        public const string HardFruitShellsId="RESOURCE_HARD_FRUIT_SHELLS";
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

        public const string BaruchThirdQuestId="QUEST_BARUCH_TRUST_03", HuramThirdQuestId="QUEST_HURAM_TRUST_03";
        public const string TransparentMicaId="RESOURCE_TRANSPARENT_MICA", IronSandId="RESOURCE_IRON_SAND";

        public const string IdroThirdQuestId="QUEST_IDRO_TRUST_03", NoticeboardConnectorsId="RESOURCE_NOTICEBOARD_CONNECTORS";
        public const string PhoebeThirdQuestId="QUEST_PHOEBE_TRUST_03", HerbDryingNetsId="RESOURCE_HERB_DRYING_NETS";
        public const string JoannaThirdQuestId="QUEST_JOANNA_TRUST_03", MoistureProofClothId="RESOURCE_MOISTURE_PROOF_CLOTH";
        public const string LydiaThirdQuestId="QUEST_LYDIA_TRUST_03", HouseholdDishSamplesId="RESOURCE_HOUSEHOLD_DISH_SAMPLES";
        public const string MarthaThirdQuestId="QUEST_MARTHA_TRUST_03", LiddedSmallDishesId="RESOURCE_LIDDED_SMALL_DISHES";
        public const string TabithaThirdQuestId="QUEST_TABITHA_TRUST_03", ReservedRepairClothId="RESOURCE_RESERVED_REPAIR_CLOTH";
        public const string TitusThirdQuestId="QUEST_TITUS_TRUST_03", CushioningLeatherId="RESOURCE_CUSHIONING_LEATHER";
        public const string EthanThirdQuestId="QUEST_ETHAN_TRUST_03", SpareBowstringsId="RESOURCE_SPARE_BOWSTRINGS";

        public const string GaiusThirdQuestId="QUEST_GAIUS_TRUST_03", SpareBindingStrapsId="RESOURCE_SPARE_BINDING_STRAPS";
        public const string BenaiahThirdQuestId="QUEST_BENAIAH_TRUST_03", FittedLampBracketId="RESOURCE_FITTED_LAMP_BRACKET";
        public const string RhodaThirdQuestId="QUEST_RHODA_TRUST_03", ReturnedMetalBellsId="RESOURCE_RETURNED_METAL_BELLS";

        private static readonly IReadOnlyList<TrustQuestDefinition> Definitions = Array.AsReadOnly(new[]
        {
            new TrustQuestDefinition(GaiusThirdQuestId,"NPC_COACHMAN","가이오","돌아와야 할 예비 꾸러미",
                SpareBindingStrapsId,"맞춤 예비 결속띠","꾸러미",1,"S2","서쪽 광야",3,90,GaiusSecondQuestId,
                "DLG_COACHMAN_TRUST_03_HANDOVER","TrustQuests/GaiusThird","맞춤 예비 결속띠 1꾸러미",null,null),
            new TrustQuestDefinition(BenaiahThirdQuestId,"NPC_GUARD","브나야","같은 등에 맞는 받침",
                FittedLampBracketId,"길등 맞춤 받침쇠","개",1,"W3","남쪽 성벽",3,90,BenaiahSecondQuestId,
                "DLG_GUARD_TRUST_03_HANDOVER","TrustQuests/BenaiahThird","길등 맞춤 받침쇠 1개",null,null),
            new TrustQuestDefinition(RhodaThirdQuestId,"NPC_MUSICIAN","로다","다음 곡을 남겨두고",
                ReturnedMetalBellsId,"로다에게 반환할 작은 금속 종","개",3,"N1","저녁 별길",3,90,RhodaSecondQuestId,
                "DLG_MUSICIAN_TRUST_03_HANDOVER","TrustQuests/RhodaThird","로다에게 반환할 작은 금속 종 3개",null,null),
            new TrustQuestDefinition(IdroThirdQuestId,"NPC_CHIEF","이드로","다음 사람이 다시 쓰도록",
                NoticeboardConnectorsId,"게시판용 연결쇠","개",4,"W4","남쪽 성 광장",3,90,IdroSecondQuestId,
                "DLG_CHIEF_TRUST_03_HANDOVER","TrustQuests/IdroThird","게시판용 연결쇠 4개",null,null),
            new TrustQuestDefinition(PhoebeThirdQuestId,"NPC_HERBALIST","뵈뵈","오늘은 나눠 맡겨도 되겠네",
                HerbDryingNetsId,"교체용 약초 건조망","장",2,"W4","남쪽 성 광장",3,90,PhoebeSecondQuestId,
                "DLG_HERBALIST_TRUST_03_HANDOVER","TrustQuests/PhoebeThird","교체용 약초 건조망 2장",null,null),
            new TrustQuestDefinition(JoannaThirdQuestId,"NPC_STOREKEEPER","요안나","비축을 지킬 덮개",
                MoistureProofClothId,"습기 차단용 천","장",2,"W4","남쪽 성 광장",3,90,JoannaSecondQuestId,
                "DLG_STOREKEEPER_TRUST_03_HANDOVER","TrustQuests/JoannaThird","습기 차단용 천 2장",null,null),
            new TrustQuestDefinition(LydiaThirdQuestId,"NPC_MERCHANT","루디아","세 개면 열 수 있어",
                HouseholdDishSamplesId,"생활용 그릇 견본","개",3,"W4","남쪽 성 광장",3,90,LydiaSecondQuestId,
                "DLG_MERCHANT_TRUST_03_HANDOVER","TrustQuests/LydiaThird","생활용 그릇 견본 3개",null,null),
            new TrustQuestDefinition(MarthaThirdQuestId,"NPC_INNKEEPER","마르다","식탁 밖에도 한 자리",
                LiddedSmallDishesId,"뚜껑이 있는 작은 식기","세트",3,"W4","남쪽 성 광장",3,90,MarthaSecondQuestId,
                "DLG_INNKEEPER_TRUST_03_HANDOVER","TrustQuests/MarthaThird","뚜껑이 있는 작은 식기 3세트",null,null),
            new TrustQuestDefinition(TabithaThirdQuestId,"NPC_TAILOR","다비다","이미 약속한 만큼",
                ReservedRepairClothId,"예약 수선용 천","장",2,"W4","남쪽 성 광장",3,90,TabithaSecondQuestId,
                "DLG_TAILOR_TRUST_03_HANDOVER","TrustQuests/TabithaThird","예약 수선용 천 2장",null,null),
            new TrustQuestDefinition(TitusThirdQuestId,"NPC_INSTRUCTOR","디도","다시 시작할 수 있는 장비",
                CushioningLeatherId,"완충용 가죽","장",3,"W4","남쪽 성 광장",3,90,TitusSecondQuestId,
                "DLG_INSTRUCTOR_TRUST_03_HANDOVER","TrustQuests/TitusThird","완충용 가죽 3장",null,null),
            new TrustQuestDefinition(EthanThirdQuestId,"NPC_HUNTER","에단","혼자 챙기지 않아도",
                SpareBowstringsId,"미리 주문한 여분 활줄","개",2,"W4","남쪽 성 광장",3,90,EthanSecondQuestId,
                "DLG_HUNTER_TRUST_03_HANDOVER","TrustQuests/EthanThird","미리 주문한 여분 활줄 2개",null,null),
            new TrustQuestDefinition(BaruchThirdQuestId,"NPC_SCRIBE","바룩","아직 모르는 빛",
                TransparentMicaId,"얇고 투명한 운모 조각","개",3,"N1","저녁 별길",3,90,BaruchSecondQuestId,
                "DLG_SCRIBE_TRUST_03_HANDOVER","TrustQuests/BaruchThird","얇고 투명한 운모 조각 3개",null,null),
            new TrustQuestDefinition(HuramThirdQuestId,"NPC_BLACKSMITH","후람","모래 속의 쇳감",
                IronSandId,"철모래","주머니",2,"S3","서쪽 갈라진 바다",3,90,HuramSecondQuestId,
                "DLG_BLACKSMITH_TRUST_03_HANDOVER","TrustQuests/HuramThird","철모래 2주머니",null,null),
            new TrustQuestDefinition(BenaiahSecondQuestId,"NPC_GUARD","브나야","빛이 새는 순찰등",
                PatrolShadePlatesId,"순찰등 차광판","개",2,"W3","남쪽 성벽",2,60,BenaiahFirstQuestId,
                "DLG_GUARD_TRUST_02_HANDOVER","TrustQuests/BenaiahSecond","순찰등 차광판 2개",null,null),
            new TrustQuestDefinition(BaruchSecondQuestId,"NPC_SCRIBE","바룩","원문과 사본 사이",
                BlankBindingPaperId,"표기가 없는 제본용 종이","장",12,"W4","남쪽 성 광장",2,60,BaruchFirstQuestId,
                "DLG_SCRIBE_TRUST_02_HANDOVER","TrustQuests/BaruchSecond","표기가 없는 제본용 종이 12장",null,null),
            new TrustQuestDefinition(MarthaSecondQuestId,"NPC_INNKEEPER","마르다","손님보다 먼저 돌아올 짐",
                SealedGuestParcelId,"마르다가 회수를 부탁받은 손님 짐","봉인 꾸러미",1,"W3","남쪽 성벽",2,60,MarthaFirstQuestId,
                "DLG_INNKEEPER_TRUST_02_HANDOVER","TrustQuests/MarthaSecond","손님 짐 1봉인 꾸러미",null,null),
            new TrustQuestDefinition(LydiaSecondQuestId,"NPC_MERCHANT","루디아","팔기 전에 먼저 보고",
                CoarseSaltCrystalsId,"거래 견본용 굵은 소금 결정","덩이",5,"S3","서쪽 갈라진 바다",2,60,LydiaFirstQuestId,
                "DLG_MERCHANT_TRUST_02_HANDOVER","TrustQuests/LydiaSecond","거래 견본용 굵은 소금 결정 5덩이",null,null),
            new TrustQuestDefinition(TabithaSecondQuestId,"NPC_TAILOR","다비다","고를 수 있게 놓아둘 것",
                EmptySeashellsId,"온전한 빈 조개껍데기","개",4,"S3","서쪽 갈라진 바다",2,60,TabithaFirstQuestId,
                "DLG_TAILOR_TRUST_02_HANDOVER","TrustQuests/TabithaSecond","온전한 빈 조개껍데기 4개",null,null),
            new TrustQuestDefinition(RhodaSecondQuestId,"NPC_MUSICIAN","로다","작게 울려도 들리는 것",
                EmptySeashellsId,"온전한 빈 조개껍데기","개",6,"S3","서쪽 갈라진 바다",2,60,RhodaFirstQuestId,
                "DLG_MUSICIAN_TRUST_02_HANDOVER","TrustQuests/RhodaSecond","온전한 빈 조개껍데기 6개",null,null),
            new TrustQuestDefinition(HuramSecondQuestId,"NPC_BLACKSMITH","후람","날을 세울 돌",
                GrindingStoneOreId,"연마석 원석","개",3,"S2","서쪽 광야",2,60,HuramFirstQuestId,
                "DLG_BLACKSMITH_TRUST_02_HANDOVER","TrustQuests/HuramSecond","연마석 원석 3개",null,null),
            new TrustQuestDefinition(TitusSecondQuestId,"NPC_INSTRUCTOR","디도","짐주머니를 채울 돌",
                RoundedStonesId,"둥근 돌","개",3,"S2","서쪽 광야",2,60,TitusFirstQuestId,
                "DLG_INSTRUCTOR_TRUST_02_HANDOVER","TrustQuests/TitusSecond","둥근 돌 3개",null,null),
            new TrustQuestDefinition(EthanSecondQuestId,"NPC_HUNTER","에단","돌아올 불씨",
                FlintSamplesId,"부싯돌 견본","개",3,"S2","서쪽 광야",2,60,EthanFirstQuestId,
                "DLG_HUNTER_TRUST_02_HANDOVER","TrustQuests/EthanSecond","부싯돌 견본 3개",null,null),
            new TrustQuestDefinition(PhoebeSecondQuestId,"NPC_HERBALIST","뵈뵈","잎 사이에 바람이 들게",
                DryWangolStemsId,"마른 왕골 줄기","대",8,"E3","동쪽 호수",2,60,PhoebeFirstQuestId,
                "DLG_HERBALIST_TRUST_02_HANDOVER","TrustQuests/PhoebeSecond","마른 왕골 줄기 8대",null,null),
            new TrustQuestDefinition(JoannaSecondQuestId,"NPC_STOREKEEPER","요안나","바닥에서 띄워둘 것",
                StraightReedStemsId,"곧은 갈대","대",4,"E3","동쪽 호수",2,60,JoannaFirstQuestId,
                "DLG_STOREKEEPER_TRUST_02_HANDOVER","TrustQuests/JoannaSecond","곧은 갈대 4대",null,null),
            new TrustQuestDefinition(BenaiahFirstQuestId,"NPC_GUARD","브나야","순찰등의 심지",
                CattailFluffId,"부들 꽃솜","묶음",3,"E3","동쪽 호수",1,30,null,
                "DLG_GUARD_TRUST_01_HANDOVER","TrustQuests/BenaiahFirst","부들 꽃솜 3묶음",null,"경계·순찰 동선 배우기"),
            new TrustQuestDefinition(TitusFirstQuestId,"NPC_INSTRUCTOR","디도","연습선을 세울 가지",
                StraightBranchesId,"곧은 나뭇가지","개",4,"W2","서쪽 숲길",1,30,null,
                "DLG_INSTRUCTOR_TRUST_01_HANDOVER","TrustQuests/TitusFirst","곧은 나뭇가지 4개",null,"기초 체력훈련 배우기"),
            new TrustQuestDefinition(LydiaFirstQuestId,"NPC_MERCHANT","루디아","묶음부터 작게",
                DryVineStemsId,"물건 포장용 마른 덩굴줄기","가닥",5,"E2","동쪽 숲길",1,30,null,
                "DLG_MERCHANT_TRUST_01_HANDOVER","TrustQuests/LydiaFirst","물건 포장용 마른 덩굴줄기 5가닥",null,"가격·교역 판단 배우기"),
            new TrustQuestDefinition(MarthaFirstQuestId,"NPC_INNKEEPER","마르다","작은 접시 한 몫",
                WildBerriesBasketId,"산딸기","작은 바구니 분량",1,"E2","동쪽 숲길",1,30,null,
                "DLG_INNKEEPER_TRUST_01_HANDOVER","TrustQuests/MarthaFirst","산딸기 1작은 바구니 분량",null,"손님 응대·운영 배우기"),
            new TrustQuestDefinition(TabithaFirstQuestId,"NPC_TAILOR","다비다","먼저 시험할 한 묶음",
                VineBarkFiberId,"질긴 덩굴 껍질 섬유","묶음",3,"E2","동쪽 숲길",1,30,null,
                "DLG_TAILOR_TRUST_01_HANDOVER","TrustQuests/TabithaFirst","질긴 덩굴 껍질 섬유 3묶음",null,"여행용 가방 제작 배우기"),
            new TrustQuestDefinition(EthanFirstQuestId,"NPC_HUNTER","에단","곧은 것 여섯",
                ArrowPracticeBranchesId,"화살대 연습용 곧은 마른 가지","개",6,"E2","동쪽 숲길",1,30,null,
                "DLG_HUNTER_TRUST_01_HANDOVER","TrustQuests/EthanFirst","화살대 연습용 곧은 마른 가지 6개",null,"흔적 읽기 배우기"),
            new TrustQuestDefinition(RhodaFirstQuestId,"NPC_MUSICIAN","로다","흔들어볼 작은 소리",
                HardFruitShellsId,"마른 단단한 열매껍질","개",8,"E2","동쪽 숲길",1,30,null,
                "DLG_MUSICIAN_TRUST_01_HANDOVER","TrustQuests/RhodaFirst","마른 단단한 열매껍질 8개",null,"연주·이야기 구성 배우기"),
            new TrustQuestDefinition(PhoebeFirstQuestId,"NPC_HERBALIST","뵈뵈","그림과 같은 잎",
                WildMintLeafId,"들박하 잎","장",6,"E1","동쪽 초장",1,30,null,
                "DLG_HERBALIST_TRUST_01_HANDOVER","TrustQuests/PhoebeFirst","들박하 잎 6장",null,"약재 판별 배우기"),
            new TrustQuestDefinition(BaruchFirstQuestId,"NPC_SCRIBE","바룩","다시 쓸 깃촉",
                LargeFeatherId,"온전한 큰 깃털","개",3,"E1","동쪽 초장",1,30,null,
                "DLG_SCRIBE_TRUST_01_HANDOVER","TrustQuests/BaruchFirst","온전한 큰 깃털 3개",null,"기록 대조 배우기"),
            new TrustQuestDefinition(JoannaFirstQuestId,"NPC_STOREKEEPER","요안나","상자가 덜 흔들리게",
                PackingStrawId,"짚풀","묶음",3,"E1","동쪽 초장",1,30,null,
                "DLG_STOREKEEPER_TRUST_01_HANDOVER","TrustQuests/JoannaFirst","짚풀 3묶음",null,"물류·장부 흐름 배우기"),
            new TrustQuestDefinition(GaiusFirstQuestId, "NPC_COACHMAN", "가이오", "말이 쉴 자리",
                SoftDryGrassId, "부드러운 마른풀", "묶음", 3, "W1", "서쪽 초장", 1, 30, null,
                "DLG_COACHMAN_TRUST_01_HANDOVER", "TrustQuests/GaiusFirstTrust", "부드러운 마른풀 3묶음",
                "잘 말랐네. 오늘은 이걸로 자리를 갈아주면 되겠다.", "수레·길 판단 배우기"),
            new TrustQuestDefinition(GaiusSecondQuestId, "NPC_COACHMAN", "가이오", "묶는 줄도 닳으니까",
                ThickFiberStalksId, "두꺼운 섬유줄기", "묶음", 4, "S2", "서쪽 광야", 2, 60, GaiusFirstQuestId,
                "DLG_COACHMAN_TRUST_02_HANDOVER", "TrustQuests/GaiusSecond", "두꺼운 섬유줄기 4묶음", null, null),
            new TrustQuestDefinition(HuramFirstQuestId, "NPC_BLACKSMITH", "후람", "손잡이를 다시 잡으려면",
                ResinLumpsId, "송진 덩이", "개", 2, "E2", "동쪽 숲길", 1, 30, null,
                "DLG_BLACKSMITH_TRUST_01_HANDOVER", "TrustQuests/HuramFirst", "송진 덩이 2개", null, "철제 고리 제작 배우기"),
            new TrustQuestDefinition(IdroFirstQuestId, "NPC_CHIEF", "이드로", "표지가 바람에 풀리지 않게",
                ToughGrassStalksId, "질긴 풀줄기", "묶음", 3, "S1", "남쪽 초장", 1, 30, null,
                "DLG_CHIEF_TRUST_01_HANDOVER", "TrustQuests/IdroFirst", "질긴 풀줄기 3묶음", null, null),
            new TrustQuestDefinition(IdroSecondQuestId, "NPC_CHIEF", "이드로", "비 맞는 게시판",
                ResinLumpsId, "송진 덩이", "개", 4, "E2", "동쪽 숲길", 2, 60, IdroFirstQuestId,
                "DLG_CHIEF_TRUST_02_HANDOVER", "TrustQuests/IdroSecond", "송진 덩이 4개", null, null)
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
