#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // Actual domain API policies from fresh initial values. Controlled inputs replace native UI clicks.
    // This harness does not claim natural onboarding, all possible choices or player probability coverage.
    public static partial class PrepolishFiveYearAudit
    {
        const string Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        static LifeCoreScheduleDefinition coreSchedule;
        const string Work="ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT", Rest="ACT_REST_HOME";
        const string Market="ACT_VISIT_MERCHANT", Learn="ACT_LEARN_INSTRUCTOR_STAMINA_BASIC";
        static ActivityPlanCatalog catalog;
        static LifeResourceDefinition resources;
        static LifeCalendar calendar;
        static LifeResourcePolicy policy;
        static VisitPurchaseDefinition books;
        static List<RoutineDialogueDefinition> dialogues;
        static int checks;
        [Serializable] public sealed class Stat {public string statId;public int value,xp;}
        [Serializable] public sealed class Relation {public string npcId;public int familiarity,stage;}
        [Serializable] public sealed class Snapshot {public int gold,energy,energyBudget,fatigue;public List<Stat> stats=new List<Stat>();public List<Relation> relations=new List<Relation>();public List<string> inventory=new List<string>();}
        [Serializable] public sealed class Grant {public string statId;public int xp;}
        [Serializable] public sealed class Resource {public int goldDeltaBase,energyCost,fatigueDelta,wageBonusPercent;public bool isWage;public string efficiencyStatId;}
        [Serializable] public sealed class Row {
            public string kind,activityId,note;public int half,year,slot,amount,wageProjectionValue;public int explorationMoves,explorationCapacity,explorationXp,explorationHours;public double explorationExecution;
            public bool birthdayXpBonus;public List<Grant> grants=new List<Grant>();public Resource resource;public Snapshot before,after;
        }
        [Serializable] public sealed class PlanRow {public int half,budget,startGold,reservedGold,energy,unusedEnergy;public List<int> projectedWageStats=new List<int>();public List<string> activities=new List<string>();}
        [Serializable] public sealed class Activity {
            public string id,name,mode,owner,requirement,evidence,lockReason;public int requiredStage,requiredStars,familiarityGain;
            public bool availableAtSeed,selectableNewPlan;public Resource resource;public List<Grant> grants=new List<Grant>();
        }
        [Serializable] public sealed class CoreRow {
            public string eventId,branch,method,resultStateId,depth,definitionHash;
            public int half,scheduledHalf,contentVersion,awardedXp;public long discardedXp;
            public bool rewardEnabled,samePlayer,restoredCompletedLife,duplicateUnchanged;
            public Snapshot before,after;public List<Grant> grants=new List<Grant>();
        }
        [Serializable] public sealed class Scenario {
            public string id,name,preset,scope;public int explorationXp,birthdayOffset,fullYearSlots=480,tutorialSlots=0,modeledSlots,seed,birthdayCount,worldCount,memoryCount;public string endingDigest,endingType,endingMode;public int bonusWorkConsumed,bonusLearnConsumed;
            public int birthdayMonth=5,birthdayDay=31,lastBirthdayHalf=-1,finalVestedClaimsBefore,finalVestedClaimsAfter,finalVestedCaptured;public bool finalBirthdayScenario,finalBirthdayBeforeEnding,beforeC19NoPendingVested;public List<int> birthdayHalves=new List<int>();
            public bool coreRewardsEnabled;public int coreAwardedXp,coreCompletedCount,roundTrips,coreCheckpoints;
            public List<CoreRow> cores=new List<CoreRow>();
            public int awardedXp,extraWages,extraXp,spendingOnBooks,requestedReplacements,budgetLimitedPlans,cashLimitedPlans,unlockedEnd,lessonCount,workCount,trainingCount,friendCount,visitCount,restCount,exploreCount;
            public Snapshot initial,final;public List<Row> rows=new List<Row>();public List<PlanRow> plans=new List<PlanRow>();
        }
        [Serializable] public sealed class Report {
            public string status="RUNNING",failure,createdUtc,growthProfile,definitionHash,seedFile;
            public int assertions,tutorialXp=0,xpToMaximum,baseCost,stepSize;public List<int> wageYearPercents=new List<int>(),efficiencyThresholds=new List<int>();public int efficiencyBonusPerTierPercent;public bool ownerSaveAccess,productionNumbersChanged;
            public string scope="Nine controlled fresh current-profile runs: original four actual-gated policies x two seeds plus FINAL_BIRTHDAY DOB02-28, 480 paid activities each; real Full18 calendars, Core runners and actual performance gates, birthdays, A1 manual exploration, memory supply, World and C19/C20. No direct Owner save, synthetic stat boost, fabricated XP or native UI/guide claim. Model results are deterministic route evidence, not all players or observed human probabilities. Completed-prologue ReturnDay capture uses its real authored request as a declared domain fixture; its exact receipt satisfies only the known FLAG_PROLOGUE_COMPLETE schedule callback premise. No saved prologue/guide flag is fabricated.";
            public List<Activity> activities=new List<Activity>();public List<Scenario> scenarios=new List<Scenario>();
        }
        static void Need(bool value,string text){checks++;if(!value)throw new InvalidOperationException(text);}
        static Snapshot Snap(RunState run,int budget)
        {
            var p=run.PlayerState;var s=new Snapshot{gold=p.Gold,energy=p.EnergyBudgetCurrent,energyBudget=budget,fatigue=p.Fatigue};
            foreach(var x in p.Stats)s.stats.Add(new Stat{statId=x.StatId.Value,value=x.Value,xp=x.Xp});
            foreach(var id in BirthdayDialogueCatalog.RegularNpcIds.Concat(BirthdayDialogueCatalog.FixedFriendIds))
                s.relations.Add(new Relation{npcId=id,familiarity=run.RelationStates.GetFamiliarityOrDefault(id),stage=run.RelationStates.GetStageOrDefault(id)});
            foreach(var x in p.InventoryIds)s.inventory.Add(x.Value);
            return s;
        }
        static Resource Input(ActivityResourceInput x)=>new Resource{goldDeltaBase=x.GoldDeltaBase,energyCost=x.EnergyCost,fatigueDelta=x.FatigueDelta,isWage=x.IsWage,efficiencyStatId=x.EfficiencyStatId,wageBonusPercent=x.WageBonusPercent};
        static List<Grant> Grants(ActivityGrowthInput x)=>x.XpGrants.Select(g=>new Grant{statId=g.StatId,xp=g.Xp}).ToList();
        static bool Gate(RunState run,int half,PlanActivityCard card)=>card!=null&&card.ActivityId.Value!=FriendRestPresentation.ActivityId&&
            (card.ModeId.Value!="EXPLORE"||(run.EventStates.IsCompleted("EV_CORE_C01")&&run.CombatProgress?.Phase==CombatFlowPhase.Completed))&&
            ActivityAccessEvaluator.IsAvailable(card,run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,half,run.TrustQuests);
        static void Bind(RunState run,HalfMonthXpProgression progress)
        {
            progress.SetActivityAvailability(id=>Gate(run,progress.HalfMonthOffset,catalog.FindCard(id)));
            BirthdayBonusTokenState Reserved(int slot,string id)
            {
                var t=BirthdayService.FindAvailableBonus(run,catalog.FindCard(id),progress.HalfMonthOffset);
                if(t==null)return null;
                for(int i=0;i<slot;i++)if(t.ContainsActivity(progress.Plan.GetSlot(i)))return null;
                return t;
            }
            progress.SetSlotRewardDecorators((slot,x)=>{
                if(Reserved(slot,x.ActivityId)?.ModeId!="LEARN")return x;
                return new ActivityGrowthInput(x.ActivityId,x.XpGrants.Select(g=>new ActivityStatXpGrant(g.StatId,g.Xp+BirthdayService.ExtraAmount(g.Xp))).ToList());
            },(slot,x)=>Reserved(slot,x.ActivityId)?.ModeId=="WORK"?new ActivityResourceInput(x.ActivityId,x.GoldDeltaBase,x.EnergyCost,x.FatigueDelta,x.IsWage,x.EfficiencyStatId,25):x);
        }
        static bool RestoreLife(RunState run,out HalfMonthXpProgression progress,out string reason)
        {
            progress=null;
            if(!CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out var baseline,out reason))return false;
            return HalfMonthXpProgression.TryRestore(calendar,run.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),
                StatXpOverflowPolicy.Discard,run.LifeProgress,policy,id=>resources.Resolve(catalog,id),
                out progress,out reason,LifeResourceCheckpoint.AllowsCoreResourceChanges(run,run.LifeProgress),baseline);
        }
        static void RoundTrip(ref RunState run,ref HalfMonthXpProgression progress,Scenario scenario)
        {
            Need(ReferenceEquals(run.PlayerState,progress.Player),"Roundtrip life/player ownership");
            run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,run.LifeCoreVisitActive);
            string player=JsonUtility.ToJson(run.PlayerState);
            int receiptCount=run.CoreXpRewards.Receipts.Count;
            Need(RunStateJsonSerializer.TrySerialize(run,out string json,true),"Serialize actual annual state");
            Need(RunStateJsonSerializer.TryDeserialize(json,out var loaded)&&loaded.TryUpgradeLegacyVersion(),"Restore actual annual state");
            if(scenario.coreRewardsEnabled)Need(CoreXpRewardService.TryEnableOwnedFullAlpha(loaded,out var enableReason),"Restore owned authorization: "+enableReason);
            Need(RestoreLife(loaded,out var restored,out var reason),"Restore external-Core-XP life baseline: "+reason);
            Need(ReferenceEquals(loaded.PlayerState,restored.Player)&&JsonUtility.ToJson(loaded.PlayerState)==player,
                "Annual restore replaced/replayed actual player growth");
            Need(loaded.CoreXpRewards.Receipts.Count==receiptCount,"Annual restore duplicated a Core reward");
            Need(FullGameMemorySupply.ValidateState(loaded,out var memoryWhy),"Restored memory provenance: "+memoryWhy);
            Need(WorldEventService.Validate(loaded,calendar,out var worldWhy),"Restored World state: "+worldWhy);
            run=loaded;progress=restored;Bind(run,progress);scenario.roundTrips++;
        }
        static bool CoreCheckpoint(RunState run,HalfMonthXpProgression progress,Scenario scenario)
        {
            Need(ReferenceEquals(run.PlayerState,progress.Player),"Actual Core must retain life Player");
            run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,true);
            Need(RestoreLife(run,out _,out var reason),"Core checkpoint external-XP baseline: "+reason);
            Need(RunStateJsonSerializer.TrySerialize(run,out _,true),"Core checkpoint serialization");
            scenario.coreCheckpoints++;return true;
        }

        static void CompleteMandatoryFirstCombat(RunState run,HalfMonthXpProgression progress,Scenario scenario)
        {
            var flow=JsonUtility.FromJson<UDT3.UI.DemoCombatContent>(UnityEngine.Resources.Load<TextAsset>("Combat/DemoFlow").text);
            var blueprint=OrdinaryCombatBlueprint.FromJson(UnityEngine.Resources.Load<TextAsset>(flow.BlueprintResourceForRelease(true)).text);
            var rules=CombatStatConversionDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>(flow.statRulesResource).text);
            Need(flow.triggerEventId=="EV_CORE_C01"&&flow.resultRewardPolicyConfirmed&&run.CombatProgress==null,"Actual first combat policy/context");
            var before=Snap(run,progress.ResourceBudgetLimit);string playerBefore=JsonUtility.ToJson(run.PlayerState);
            Need(CombatRunSnapshotBuilder.TryCapture(run,rules,blueprint,blueprint.MinimumVigorBonus,
                MemoryCardLibrary.Find,out var snapshot,out string reason),"Actual first combat snapshot: "+reason);
            var combat=RunCombatState.Create(snapshot,run.HalfMonthIndex);
            Need(run.TryBeginCombat(combat),"Begin actual first-year combat");
            Need(MemoryCombatSession.TryCreate(snapshot.Definition,out var session,out reason),"Actual combat session: "+reason);
            // A declared no-card/wrong-axis input policy, not sampled combat success.
            // Both reward-enabled and control arms execute it from their actual stats.
            while(!session.IsFinished){
                var axis=(CombatAxis)(((int)session.CurrentAction.Axis+1)%3);
                Need(session.TryDecide(session.TurnIndex,axis,-1,out _,out reason),"Actual combat decision: "+reason);
                combat.Capture(session,session.IsFinished);
                if(!session.IsFinished){Need(session.TryAdvanceTurn(out reason),"Actual combat turn advance: "+reason);combat.Capture(session,false);}
            }
            Need(combat.BeginAftermath(),"Actual combat aftermath");
            if(session.Outcome==CombatOutcome.Faint){
                Need(combat.DismissNotice(),"Actual faint notice");
                for(int i=0;i<flow.recoveryLines.Length;i++)Need(combat.AdvanceRecoveryPage(flow.recoveryLines.Length),"Actual recovery page");
                Need(combat.CompleteRecovery(run,flow.recoveryLines.Length,flow.recoveryNpcId),"Actual recovery completion");
            }else if(session.Outcome==CombatOutcome.Retreat)Need(combat.DismissNotice(),"Actual retreat notice");
            Need(combat.Phase==CombatFlowPhase.AdvanceCalendar&&JsonUtility.ToJson(run.PlayerState)==playerBefore,
                "Separate first combat must preserve XP/Gold/fatigue/energy");
            scenario.rows.Add(new Row{kind="first_combat",note="actual no-card/wrong-axis policy: "+session.Outcome,
                half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
        }



        static void Visit(RunState run,HalfMonthXpProgression progress,Scenario s,PlanActivityCard c,int slot)
        {
            if(run.RoutineDialogue.HasActive&&run.RoutineDialogue.Active.CompletionCommitted)run.RoutineDialogue.ClearCompletedActive();
            RoutineDialogueSession session=null;string reason="No authored visit";
            if(RoutineDialogueAutoSelector.TrySelectOrdinaryRevisit(dialogues,run,progress.HalfMonthOffset,slot,c.OwnerNpcId.Value,c.ActivityId.Value,true,true,true,out var ordinary,out _))
                RoutineDialogueSession.TryBegin(ordinary,run,progress.HalfMonthOffset,slot,c.ActivityId.Value,true,true,true,out session,out reason);
            if(session==null&&RoutineVisitFacts.TryCapture(run,calendar,catalog,c.ActivityId.Value,slot,out var productionFacts,out _)&&
                RoutineDialogueAutoSelector.TrySelectProductionRevisit(dialogues,run,progress.HalfMonthOffset,slot,productionFacts,true,out var production,out var situation,out _))
                RoutineDialogueSession.TryBeginWithSituation(production,run,progress.HalfMonthOffset,slot,c.ActivityId.Value,productionFacts.CanMeetUnderCurrentPolicy,productionFacts.CanMeetUnderCurrentPolicy,true,situation,out session,out reason);
            if(session==null)foreach(var definition in dialogues.Where(d=>!d.RequiresExplicitSituation&&d.ActivityId==c.ActivityId.Value&&d.NpcId==c.OwnerNpcId.Value))
                if(RoutineDialogueSession.TryBegin(definition,run,progress.HalfMonthOffset,slot,c.ActivityId.Value,true,true,true,out session,out reason))break;
            var before=Snap(run,progress.ResourceBudgetLimit);int guard=0;
            if(session==null){
                // Match the host: an immediately blocked authored repeat is not a new
                // conversation receipt. Generic greetings start at the third actual visit.
                Need(RoutineVisitFacts.TryCapture(run,calendar,catalog,c.ActivityId.Value,slot,out var facts,out reason),"Fallback visit facts "+reason);
                if(facts.CanMeetUnderCurrentPolicy&&facts.DialogueVisitOrdinal>=3){
                    var greeting=UnityEngine.Resources.LoadAll<TextAsset>("VisitGreetings").Select(t=>VisitGreetingDefinition.FromJson(t.text)).FirstOrDefault(g=>g.NpcId==c.OwnerNpcId.Value&&g.ActivityId==c.ActivityId.Value);
                    Need(greeting!=null,"Missing actual repeat greeting");
                    Need(TrustQuestService.TryRecordScheduledAffinity(run,c.OwnerNpcId.Value,4,progress.HalfMonthOffset*4+slot,"VISIT_GREETING:"+progress.HalfMonthOffset+":"+slot+":"+greeting.GreetingId,out _,out reason),"Repeat greeting affinity "+reason);
                    s.rows.Add(new Row{kind="visit",note="actual_generic_greeting",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=slot,activityId=c.ActivityId.Value,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
                }else s.rows.Add(new Row{kind="visit_unavailable",note="no_eligible_authored_conversation_or_third_visit_greeting",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=slot,activityId=c.ActivityId.Value,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
                return;
            }
            while(!session.CanComplete){Need(++guard<500,"Visit cursor loop");
                if(session.CurrentNode.Kind=="Choice")Need(session.TryChoose(session.CurrentNode.NodeId,session.Choices[0].ChoiceId,out reason),"Visit choice "+reason);
                else Need(session.TryAdvance(session.CurrentNode.NodeId,session.Progress.LineIndex,out reason),"Visit advance "+reason);
            }
            Need(session.TryComplete(session.CurrentNode.NodeId,session.Progress.LineIndex,true,out var newly,out reason)&&newly,"Visit completion "+reason);
            s.rows.Add(new Row{kind="visit",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=slot,activityId=c.ActivityId.Value,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
            run.RoutineDialogue.ClearCompletedActive();
        }
        static void Purchase(RunState run,HalfMonthXpProgression progress,Scenario s,string id,int slot)
        {
            foreach(var item in books.Items){
                if(run.PlayerState.InventoryIds.Any(i=>i.Value==item.ItemId))continue;
                if(!VisitPurchaseService.CanPurchase(books,run,calendar,catalog,progress.Settlement,id,slot,item.ItemId,out _))continue;
                var before=Snap(run,progress.ResourceBudgetLimit);
                Need(VisitPurchaseService.TryPurchase(books,run,calendar,catalog,progress.Settlement,id,slot,item.ItemId,out var reason),"Real book purchase "+reason);
                int cost=before.gold-run.PlayerState.Gold;s.spendingOnBooks+=cost;
                s.rows.Add(new Row{kind="purchase",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=slot,activityId=id,amount=cost,note=item.ItemId,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
                run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);break;
            }
        }
        static void Celebrate(RunState run,HalfMonthXpProgression progress,Scenario s)
        {
            run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);
            var before=Snap(run,progress.ResourceBudgetLimit);
            var expected=BirthdayDialogueCatalog.RegularNpcIds.Where(id=>BirthdayService.HasMet(run,id))
                .OrderByDescending(id=>run.RelationStates.GetFamiliarityOrDefault(id)).ThenBy(id=>id,StringComparer.Ordinal).Take(2).ToArray();
            Need(BirthdayService.TryBegin(run,calendar,out var occurrence,out var reason),"Actual birthday begin "+reason);
            Need(occurrence.Attendees.Where(x=>!x.IsFriend).Select(x=>x.ParticipantId).SequenceEqual(expected),"Birthday NPC top-two actual met/familiarity ranking");
            Need(occurrence.Attendees.Count(x=>x.IsFriend)==3,"Birthday fixed three friends");
            var eligible=catalog.Cards.Where(c=>Gate(run,progress.HalfMonthOffset,c)).ToArray();
            Need(BirthdayService.TrySkipToLast(run,occurrence.OccurrenceId,out reason),"Birthday dialogue cursor "+reason);
            Need(BirthdayService.TryComplete(run,calendar,occurrence.OccurrenceId,eligible,out reason),"Birthday complete "+reason);
            var after=Snap(run,progress.ResourceBudgetLimit);Need(after.fatigue==0,"Birthday recovery must clear actual fatigue");s.birthdayCount++;s.lastBirthdayHalf=progress.HalfMonthOffset;s.birthdayHalves.Add(progress.HalfMonthOffset);
            Need(BirthdayService.TryComplete(run,calendar,occurrence.OccurrenceId,eligible,out reason)&&JsonUtility.ToJson(after)==JsonUtility.ToJson(Snap(run,progress.ResourceBudgetLimit)),"Duplicate birthday changed numerical rewards");
            s.rows.Add(new Row{kind="birthday",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=after});
        }
    }
}
#endif
