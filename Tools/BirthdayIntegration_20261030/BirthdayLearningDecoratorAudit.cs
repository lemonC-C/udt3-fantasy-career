#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>Explicit synthetic eligibility; exercises the actual root decorators and consumption method.</summary>
    public static class BirthdayLearningDecoratorAudit
    {
        public const string Scope = "Synthetic in-memory eligibility with the actual registered WORK/LEARN card/resource/current_v17 new-run profile definitions and root private DecorateBirthdayXp/CommitBirthdayActivityBonus methods. A zero-gain scheduled interaction establishes fixture meeting evidence; the registered locked lesson is explicitly supplied as eligible. Starting gold is 100; two actual unbonused wages fund the two lessons without a gold/stat/Stage booster. This is not a naturally unlocked lesson, player UI, scene or NPC-story QA. No Owner save or disk save API is used.";
        private static int assertions;
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        public static int Run(ActivityPlanCatalog catalog, LifeResourceDefinition resources)
        {
            assertions=0;
            Require(catalog!=null&&resources!=null,"Registered activity/resource assets are required");
            catalog.Validate(); resources.Validate(catalog);
            PlanActivityCard learn=null,work=null,rest=null;
            foreach(var card in catalog.Cards)
            {
                if(card.ModeId.Value=="REST_HOME"&&rest==null)rest=card;
                if(card.ModeId.Value=="LEARN"&&card.OwnerNpcId.Value=="NPC_BLACKSMITH")learn=card;
                if(card.ModeId.Value=="WORK"&&card.OwnerNpcId.Value=="NPC_BLACKSMITH"&&work==null)work=card;
            }
            Require(learn!=null&&work!=null&&rest!=null,"Actual blacksmith work/lesson/rest card not found");
            var calendar=new LifeCalendar(3,5,4);
            var player=PlayerState.CreateLifeInitialState(100);
            Require(player.SetPlayerName("배우기 보너스 메모리 검수")&&player.TrySetBirthday(calendar,3,1),"Synthetic identity failed");
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);
            Require(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh current-profile binding failed before any fixture history");
            var policy=resources.CreatePolicy();
            Func<string,ActivityGrowthInput> growth=id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),player.GrowthProfile);
            Func<string,ActivityResourceInput> resource=id=>resources.Resolve(catalog,id);
            var life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,growth,StatXpOverflowPolicy.Discard,policy,resource);
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            // No affinity, Stage, trust-star, unlock or stat booster. This explicit zero-gain
            // scheduled receipt is only synthetic prior-meeting evidence for this fixture.
            Require(TrustQuestService.TryRecordScheduledAffinity(run,learn.OwnerNpcId.Value,0,0,
                "BIRTHDAY_LEARN_DECORATOR_SYNTHETIC_MEETING",out _,out string reason),"Meeting fixture failed: "+reason);
            Require(run.RelationStates.GetFamiliarityOrDefault(learn.OwnerNpcId.Value)==0,"Meeting fixture changed affinity");
            Select(life,rest.ActivityId.Value,rest.ActivityId.Value,rest.ActivityId.Value,rest.ActivityId.Value);
            Require(life.TryConfirmPlan(out var failure),"Rest plan could not confirm: "+failure);
            for(int slot=0;slot<4;slot++)Require(life.TryApplySlot(life.Plan,slot,out _,out failure),"Rest plan failed: "+failure);
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            Require(BirthdayService.TryBegin(run,calendar,out var birthday,out reason),"Birthday begin failed: "+reason);
            Require(BirthdayService.TrySkipToLast(run,birthday.OccurrenceId,out reason),"Birthday skip failed: "+reason);
            Require(BirthdayService.TryComplete(run,calendar,birthday.OccurrenceId,new[]{learn},out reason),"Birthday completion failed: "+reason);
            Require(run.Birthdays.BonusTokens.Count==1&&run.Birthdays.BonusTokens[0].ModeId=="LEARN",
                "Explicit lesson eligibility did not issue exactly one learning token");
            Require(run.RelationStates.GetFamiliarityOrDefault(learn.OwnerNpcId.Value)==10,
                "Only the actual birthday +10 should change the synthetic guest's affinity");
            Require(life.TryStartNextPlan(life.Plan,out var calendarFailure),"Next half failed: "+calendarFailure);
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);

            var holder=new GameObject("Birthday learning decorator memory audit");
            holder.SetActive(false);
            try
            {
                // Never activate this object. Awake/OnEnable and the default save route never run.
                var host=holder.AddComponent<HalfMonthPlanPlayTest>();
                Set(host,"catalog",catalog); Set(host,"resourceDefinition",resources);
                Set(host,"configuredResources",policy); Set(host,"persistLifeProgress",false);
                Set(host,"lifeRunState",run); Set(host,"progression",life);
                Require(!holder.activeInHierarchy&&!host.PersistenceEnabled,"Inactive memory-only host is required");
                Invoke(host,"BindBirthdayRewardDecorators");
                Select(life,work.ActivityId.Value,work.ActivityId.Value,learn.ActivityId.Value,learn.ActivityId.Value);
                var baseGrowth=growth(learn.ActivityId.Value);
                Require(life.TryConfirmPlan(out failure),"Actual-decorator lesson plan failed: "+failure);
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                AssertGrants(life.Settlement.Entries[2].XpGrants,baseGrowth.XpGrants,true);
                AssertGrants(life.Settlement.Entries[3].XpGrants,baseGrowth.XpGrants,false);
                Require(!run.Birthdays.BonusTokens[0].Consumed,"Projection consumed the token before any paid lesson");

                for(int slot=0;slot<2;slot++)
                {
                    Require(life.TryApplySlot(life.Plan,slot,out var wage,out failure),"Actual funding work failed: "+failure);
                    run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                    Require(wage.ResourceChange.GoldDelta>0&&wage.ResourceChange.BonusGoldDelta==0,"Funding work gained an unissued wage bonus");
                    Require((bool)Invoke(host,"CommitBirthdayActivityBonus",work,wage),"Root ordinary work path failed");
                    Require(!run.Birthdays.BonusTokens[0].Consumed,"Funding work consumed a learning token");
                }

                Require(life.TryApplySlot(life.Plan,2,out var first,out failure),"First lesson failed: "+failure);
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Require((bool)Invoke(host,"CommitBirthdayActivityBonus",learn,first),"Root learning consumption failed: "+host.Feedback);
                Require(!host.IsSaveBlocked,"Root consumption blocked the synthetic host");
                Require(run.Birthdays.BonusTokens[0].Consumed&&run.Birthdays.BonusTokens[0].ConsumedSlotIndex==2,
                    "First actual lesson did not consume its one learning token");
                int expectedExtra=0;foreach(var grant in baseGrowth.XpGrants)expectedExtra+=BirthdayService.ExtraAmount(grant.Xp);
                Require((int)Invoke(host,"BirthdayExtraXpAt",2)==expectedExtra,"Result metadata omitted the learning bonus");

                // Round-trip after paying the first token. Frozen restore must not re-award XP,
                // re-run the root decorators or use a new counter to decorate the second lesson.
                Require(RunStateJsonSerializer.TrySerialize(run,out string json),"Paid learning snapshot did not serialize");
                Require(RunStateJsonSerializer.TryDeserialize(json,out var restoredRun)&&restoredRun.TryUpgradeLegacyVersion(),"Paid learning snapshot did not restore");
                string beforeRestore=JsonUtility.ToJson(restoredRun.PlayerState);
                Require(HalfMonthXpProgression.TryRestore(calendar,restoredRun.PlayerState,catalog.IsKnownActivity,
                    id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),restoredRun.PlayerState.GrowthProfile),
                    StatXpOverflowPolicy.Discard,restoredRun.LifeProgress,policy,resource,out var restored,out reason),"Frozen learning session failed: "+reason);
                Require(beforeRestore==JsonUtility.ToJson(restoredRun.PlayerState),"Frozen restore changed the player");
                Require(restoredRun.Birthdays.BonusTokens[0].Consumed,"Resume lost consumed-token state");
                run=restoredRun; life=restored;
                Set(host,"lifeRunState",run); Set(host,"progression",life);
                Invoke(host,"BindBirthdayRewardDecorators");
                Require(life.TryApplySlot(life.Plan,3,out var second,out failure),"Second learning failed: "+failure);
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Require((bool)Invoke(host,"CommitBirthdayActivityBonus",learn,second),"Root repeat-lesson path failed");
                AssertReceipt(second,baseGrowth.XpGrants);
                Require((int)Invoke(host,"BirthdayExtraXpAt",3)==0,"Second lesson received another learning bonus");
                string once=JsonUtility.ToJson(run.PlayerState);
                Require(!life.TryApplySlot(life.Plan,3,out _,out _)&&once==JsonUtility.ToJson(run.PlayerState),"Duplicate lesson command paid twice");
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Require(run.Birthdays.Validate(run,out reason),"Completed learning ledger invalid: "+reason);
                Require(RunStateJsonSerializer.TrySerialize(run,out _),"Final learning snapshot did not serialize");
                Require(run.Birthdays.BonusTokens.Count==1&&run.Birthdays.BonusTokens[0].Consumed,
                    "The learning plan issued or consumed extra tokens");
                return assertions;
            }
            finally { UnityEngine.Object.DestroyImmediate(holder); }
        }
        private static void Select(HalfMonthXpProgression life,params string[] ids)
        {for(int i=0;i<ids.Length;i++)Require(life.Plan.TrySetSlot(i,ids[i],out _),"Registered fixture card selection failed");}
        private static void AssertGrants(IReadOnlyList<ActivityStatXpGrant> actual,IReadOnlyList<ActivityStatXpGrant> baseline,bool extra)
        {
            Require(actual.Count==baseline.Count,"Actual root decorator changed grant identities");
            for(int i=0;i<actual.Count;i++)Require(actual[i].StatId==baseline[i].StatId&&
                actual[i].Xp==baseline[i].Xp+(extra?BirthdayService.ExtraAmount(baseline[i].Xp):0),"Actual root decorator awarded the wrong stat XP");
        }
        private static void AssertReceipt(PlanXpReceipt receipt,IReadOnlyList<ActivityStatXpGrant> baseline)
        {Require(receipt.StatChanges.Count==baseline.Count,"Second lesson changed its stat identities");for(int i=0;i<baseline.Count;i++)
            Require(receipt.StatChanges[i].StatId==baseline[i].StatId&&receipt.StatChanges[i].AwardedXp==baseline[i].Xp,"Second lesson did not retain base XP");}
        private static void Set(object target,string field,object value)
        {var member=typeof(HalfMonthPlanPlayTest).GetField(field,Private);if(member==null)throw new MissingFieldException(field);member.SetValue(target,value);}
        private static object Invoke(object target,string name,params object[] args)
        {var method=typeof(HalfMonthPlanPlayTest).GetMethod(name,Private);if(method==null)throw new MissingMethodException(name);return method.Invoke(target,args);}
        private static void Require(bool condition,string message)
        {assertions++;if(!condition)throw new InvalidOperationException("BirthdayLearningDecoratorAudit: "+message);}
    }
}
#endif
