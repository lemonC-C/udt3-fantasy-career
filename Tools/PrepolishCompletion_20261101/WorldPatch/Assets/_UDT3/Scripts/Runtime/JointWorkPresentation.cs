using System;
using UDT3.Core;
using UDT3.State;
namespace UDT3.Runtime
{
    /// <summary>Three additive activities, delegated2026-11-01. Immutable old42-row curriculum is preserved.</summary>
    public static class JointWorkPresentation
    {
        public const string ModeId="REQUEST_WORK",PrimaryStatId="STAT_LEADERSHIP";
        public const int PrimaryXp=12,SecondaryXp=8,EnergyCost=30,FatigueDelta=8,Gold=16,AffinityGain=2;
        public static readonly string[] ActivityIds={"ACT_JOINT_CHIEF_PREPARE_MARKET","ACT_JOINT_BLACKSMITH_REPAIR_CART","ACT_JOINT_SCRIBE_SORT_RECORDS"};
        static readonly string[] Npcs={"NPC_CHIEF","NPC_BLACKSMITH","NPC_SCRIBE"};
        static readonly string[] Secondary={"STAT_INTUITION","STAT_CRAFT","STAT_KNOWLEDGE"};
        static readonly string[] Titles={"장터 준비 함께하기","수레 수리 함께하기","기록 분류 함께하기"};
        static readonly string[] Work={"이드로와 장터 자리를 나누고 사람들이 지날 길을 맞춘다.","후람과 부품을 옮기고 수레를 받칠 순서를 맞춘다.","바룩과 기록 묶음을 나누고 서로 확인할 기준을 정한다."};
        static readonly string[] End={"서로 맡은 자리를 확인하며 장터 준비를 마쳤다.","부품을 맞추는 사람과 받치는 사람의 호흡이 맞아 수레를 정리했다.","같은 기준으로 분류한 기록이 차례대로 자리를 찾았다."};
        public static bool IsJointActivity(string id)=>Array.IndexOf(ActivityIds,id)>=0;
        public static string NpcIdFor(string id)=>Value(Npcs,id);
        public static string SecondaryStatIdFor(string id)=>Value(Secondary,id);
        public static string TitleFor(string id)=>Value(Titles,id);
        public static string ExecutionFor(string id)=>Value(Work,id);
        public static string CompletedFor(string id)=>Value(End,id);
        public static string BackgroundModeFor(string id)=>IsJointActivity(id)?ModeId:"";
        static string Value(string[] array,string id){int i=Array.IndexOf(ActivityIds,id);return i<0?"":array[i];}
        public static bool IsAvailable(RunState run,string id)=>IsJointActivity(id)&&run?.TrustQuests!=null&&run.TrustQuests.GetTrustStars(NpcIdFor(id))>=1;
        public static ActivityResourceInput ResourceInput(string id)
        {if(!IsJointActivity(id))throw new ArgumentException("Unknown joint work");return new ActivityResourceInput(id,Gold,EnergyCost,FatigueDelta);}
        public static ActivityGrowthInput GrowthInput(PlanActivityCard card)
        {
            string id=card?.ActivityId.Value;if(!IsJointActivity(id)||card.ModeId.Value!=ModeId||card.OwnerNpcId.Value!=NpcIdFor(id)||
                card.PrimaryStatId.Value!=PrimaryStatId||card.PrimaryXp!=PrimaryXp||card.SecondaryXpRewards.Count!=1||
                card.SecondaryXpRewards[0].StatId.Value!=SecondaryStatIdFor(id)||card.SecondaryXpRewards[0].Xp!=SecondaryXp||
                card.FamiliarityGain!=AffinityGain||card.RequirementKind!=ActivityRequirementKind.TrustQuestStars||card.RequiredTrustStars!=1)
                throw new InvalidOperationException("공동작업 정의가 등록된 정책과 일치하지 않습니다.");
            return new ActivityGrowthInput(id,new[]{new ActivityStatXpGrant(PrimaryStatId,PrimaryXp),new ActivityStatXpGrant(SecondaryStatIdFor(id),SecondaryXp)});
        }
    }
}
