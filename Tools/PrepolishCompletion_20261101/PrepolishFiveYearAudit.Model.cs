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
    public static partial class PrepolishFiveYearAudit
    {
        public static void Execute()
        {
            checks=0;Directory.CreateDirectory(Review);var report=new Report{createdUtc=DateTime.UtcNow.ToString("o"),seedFile="FRESH_CURRENT_CONTROLLED_SEEDS_17_271828"};int exit=1;
            try
            {
                string assets=Path.GetFullPath(Application.dataPath).Replace('\\','/');
                Need(Application.isBatchMode&&!Application.isPlaying&&assets=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit","Exact owned audit clone required");
                calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                coreSchedule=AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>("Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset");
                Need(catalog!=null&&resources!=null&&coreSchedule!=null&&calendar.TotalActivitySlots==480,"Actual full-five-year authoring");
                catalog.Validate();resources.Validate(catalog);coreSchedule.Validate(calendar);policy=resources.CreatePolicy();
                books=VisitPurchaseDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>("VisitPurchases/Books").text);
                dialogues=UnityEngine.Resources.LoadAll<TextAsset>("RoutineDialogues").Select(t=>RoutineDialogueDefinition.FromJson(t.text)).ToList();
                foreach(var e in RoutineDialogueProductionCatalog.Entries){var d=RoutineDialogueDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>(e.Resource).text);if(!dialogues.Any(x=>x.SceneId==d.SceneId))dialogues.Add(d);}
                Need(CoreXpRewardDefinition.TryLoad(out var rewardDefinition,out var why),"Current18 Core XP definition: "+why);
                report.growthProfile=ProgressionProfiles.Current.Id;report.definitionHash=ProgressionProfiles.Current.DefinitionHash;
                report.xpToMaximum=ProgressionProfiles.Current.XpToMaximum;report.baseCost=ProgressionProfiles.Current.BaseCost;report.stepSize=ProgressionProfiles.Current.StepSize;
                report.wageYearPercents=policy.WageYearPercents.ToList();report.efficiencyThresholds=policy.EfficiencyThresholds.ToList();report.efficiencyBonusPerTierPercent=policy.EfficiencyBonusPerTierPercent;
                var initial=Fresh(17,0);
                foreach(var c in catalog.Cards)report.activities.Add(new Activity{id=c.ActivityId.Value,name=c.DisplayName,mode=c.ModeId.Value,owner=c.OwnerNpcId.Value,requirement=c.RequirementKind.ToString(),evidence=c.RequiredEvidenceId.Value,lockReason=c.LockReason,requiredStage=c.RequiredRelationStage,requiredStars=c.RequiredTrustStars,familiarityGain=c.FamiliarityGain,availableAtSeed=Gate(initial,0,c),selectableNewPlan=c.ActivityId.Value!=FriendRestPresentation.ActivityId,resource=Input(resources.Resolve(catalog,c.ActivityId.Value)),grants=Grants(ProgressionActivityRules.ResolveGrowth(c,initial.ProgressionProfile))});
                string[] names={"Balanced","Work and lessons","Relationships","Manual exploration"};
                foreach(int seed in new[]{17,271828})for(int strategy=0;strategy<4;strategy++)
                {
                    var scenario=new Scenario{id="seed"+seed+"-strategy"+strategy,name=names[strategy],preset=strategy.ToString(),seed=seed,coreRewardsEnabled=true,birthdayOffset=5,
                        scope="Fresh10, zero Gold; controlled seed before calendar seal. Actual domain services,480 activities,18 completed Core runners, five birthdays. First eight guided native activities are separately regressed by root; this model replaces those guides with legal API selections. Native art, timing, pointers and human preference probabilities are excluded. The completed-prologue domain premise is represented by the actual authored ReturnDay capture request; only FLAG_PROLOGUE_COMPLETE may be satisfied through that receipt in the schedule callback, without fabricating a saved story/guide tag."};
                    report.scenarios.Add(scenario);Simulate(scenario,strategy);
                    File.WriteAllText(Review+"/five-year-models.json",JsonUtility.ToJson(report,true));
                }
                var finalBirthday=new Scenario{id="FINAL_BIRTHDAY",name="Final half birthday",preset="0",seed=17,coreRewardsEnabled=true,birthdayMonth=2,birthdayDay=28,birthdayOffset=23,finalBirthdayScenario=true,
                    scope="Original balanced actual-domain policy, fresh current10/Gold0, DOB02-28. Runs all480 activities,18 Cores and five birthdays; fifth celebration at half119 must complete, recover fatigue and settle vested NPC memory scenes before C19. Completed-prologue domain receipt premise only; this proves full-calendar service order, not native Birthday exit animation/input."};
                report.scenarios.Add(finalBirthday);Simulate(finalBirthday,0);
                Need(report.scenarios.Count==9&&report.scenarios.All(s=>s.modeledSlots==480&&s.coreCompletedCount==18&&s.birthdayCount==5),"Original eight plus final-birthday five-year policy");
                Need(finalBirthday.lastBirthdayHalf==119&&finalBirthday.finalBirthdayBeforeEnding&&finalBirthday.beforeC19NoPendingVested,"Final birthday and vested memories must precede C19");
                CheckLegacyProfilePreservation();report.status="PASS";exit=0;
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);}
            finally{report.assertions=checks;File.WriteAllText(Review+"/five-year-models.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}
        }
        static RunState Fresh(int seed,int strategy,int birthdayMonth=5,int birthdayDay=31)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh current profile");
            Need(run.PlayerState.TrySetBirthday(calendar,birthdayMonth,birthdayDay),"Fresh real birthday");Need(run.PlayerState.SetPlayerName("통합검수"),"Fresh name");
            Need(run.LifeProgress==null&&run.CalendarPlacements==null&&run.MemoryState.EventMemoryRecords.Count==0,"Seed test seam before lifecycle");
            string birthdaySuffix=birthdayMonth==5&&birthdayDay==31?"":"_BIRTHDAY_"+birthdayMonth.ToString("00")+"_"+birthdayDay.ToString("00");
            JsonUtility.FromJsonOverwrite("{\"runSeed\":"+seed+",\"runId\":\"FIVE_YEAR_"+seed+"_"+strategy+birthdaySuffix+"\"}",run);
            run.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(coreSchedule,calendar,run));
            SeededCoreCalendarResolver.Validate(coreSchedule,calendar,run);
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(run,out var why),"Current full alpha domain authorization: "+why);
            Need(WorldEventService.TryEnsureCalendar(run,calendar,out why),"Fresh World calendar: "+why);
            var request=UnityEngine.Resources.Load<UDT3.UI.PrologueManuscript>("Prologue/ReturnDayContent").completionMemory;
            Need(request!=null&&request.Complete,"Actual completed-prologue request fixture");
            Need(run.MemoryCards.TryCapture(MemoryCardLibrary.Find(request.cardId),request.routeId,request.sceneOccurrenceId,request.completionEvidenceId,out var memory)==MemoryCaptureResult.Captured,"Real ReturnDay request capture");
            Need(memory.Imprint.Execution==2&&memory.Imprint.Insight==2&&memory.Imprint.Connection==2&&memory.ImprintPolicy==MemoryImprintPolicy.CommemorativeEqualSix,"ReturnDay222 immutable");
            Need(run.PlayerState.Gold==0&&run.PlayerState.Stats.All(x=>x.Value==10&&x.Xp==0),"No synthetic resources or stat boost");
            Need(run.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"No automatic starter equipment");return run;
        }
        static void Simulate(Scenario s,int strategy)
        {
            var run=Fresh(s.seed,strategy,s.birthdayMonth,s.birthdayDay);var progress=new HalfMonthXpProgression(calendar,run.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,policy,id=>resources.Resolve(catalog,id));
            Bind(run,progress);s.initial=Snap(run,progress.ResourceBudgetLimit);
            for(int half=0;half<calendar.TotalHalfMonths;half++)
            {
                Need(progress.HalfMonthOffset==half,"Half-month sequence");run.SetLifeProgress(progress.CaptureState(),half,false);Bind(run,progress);
                var plan=ChoosePlan(run,progress,s,strategy);
                run.SetLifeProgress(progress.CaptureState(),half,false);
                for(int slot=0;slot<4;slot++)if(catalog.FindCard(plan[slot]).ModeId.Value=="EXPLORE")
                    Need(TrustQuestService.TrySetExplorationTarget(run,slot,new[]{"W1","E1","S1","N1"}[(half+slot)%4],out var targetWhy),"Real region selection: "+targetWhy);
                int reserve=plan.Sum(id=>Math.Max(0,-resources.Resolve(catalog,id).GoldDeltaBase));
                Need(reserve<=run.PlayerState.Gold,"No reserving later wages for current tuition");
                Need(progress.TryConfirmPlan(out var fail),"Confirm "+s.id+" half"+half+": "+fail);
                var pr=new PlanRow{half=half,budget=progress.ResourceBudgetLimit,startGold=run.PlayerState.Gold,reservedGold=reserve,energy=plan.Sum(id=>resources.Resolve(catalog,id).EnergyCost),activities=plan.ToList(),projectedWageStats=WageProjection(run,progress)};s.plans.Add(pr);
                run.SetLifeProgress(progress.CaptureState(),half,false);
                if(half%12==0)RoundTrip(ref run,ref progress,s);
                for(int slot=0;slot<4;slot++)
                {
                    string id=plan[slot];var c=catalog.FindCard(id);Need(Gate(run,half,c),"Actual selected activity still unlocked: "+id);
                    var token=BirthdayService.FindAvailableBonus(run,c,half);bool first=token!=null&&!plan.Take(slot).Any(token.ContainsActivity);
                    var baseXp=ProgressionActivityRules.ResolveGrowth(c,run.ProgressionProfile);var ri=resources.Resolve(catalog,id);
                    if(first&&c.ModeId.Value=="WORK")ri=new ActivityResourceInput(id,ri.GoldDeltaBase,ri.EnergyCost,ri.FatigueDelta,ri.IsWage,ri.EfficiencyStatId,25);
                    var row=new Row{kind="activity",activityId=id,half=half,year=progress.CurrentDate.Year,slot=slot,before=Snap(run,progress.ResourceBudgetLimit),resource=Input(ri),birthdayXpBonus=first&&c.ModeId.Value=="LEARN",wageProjectionValue=pr.projectedWageStats[slot]};
                    if(c.ModeId.Value=="EXPLORE")RunExploration(ref run,ref progress,s,row,slot);
                    row.grants=Grants(progress.Settlement.Entries[slot]);
                    Need(progress.TryApplySlot(progress.Plan,slot,out var receipt,out fail),"Pay actual "+id+": "+fail);
                    run.SetLifeProgress(progress.CaptureState(),half,false);
                    if(c.ModeId.Value=="EXPLORE")Need(ExplorationSlotSession.MarkSettled(run,out var settledWhy),"Mark actual outing paid: "+settledWhy);
                    if(first)
                    {
                        Need(BirthdayService.TryQuoteBonus(run,c,slot,receipt.ResourceChange.BaseGoldDelta,baseXp,out var quote,out var why),"Actual birthday quote: "+why);
                        Need(quote!=null&&BirthdayService.TryConsumeBonus(run,quote,out why),"Actual birthday token consume: "+why);
                        s.extraWages+=quote.ExtraGold;s.extraXp+=quote.TotalExtraXp;if(c.ModeId.Value=="WORK")s.bonusWorkConsumed++;else s.bonusLearnConsumed++;
                        Need(quote.ExtraGold==(c.ModeId.Value=="WORK"?quote.BaseGold/4:0),"Birthday rounded actual wage25%");
                    }
                    if(c.FamiliarityGain>0){int gain=c.ModeId.Value=="WORK"?2:c.ModeId.Value=="LEARN"?4:c.FamiliarityGain;
                        Need(TrustQuestService.TryRecordScheduledAffinity(run,c.OwnerNpcId.Value,gain,half*4+slot,c.ModeId.Value+":"+half+":"+slot+":"+id,out _,out var why),"Actual activity affinity: "+why);}
                    row.after=Snap(run,progress.ResourceBudgetLimit);s.rows.Add(row);s.awardedXp+=receipt.TotalAwardedXp;s.modeledSlots++;
                    Need(row.after.gold>=0&&row.after.energy>=0&&row.after.fatigue>=0&&row.after.fatigue<=100,"Actual resource bounds");
                    string once=JsonUtility.ToJson(run.PlayerState);Need(!progress.TryApplySlot(progress.Plan,slot,out _,out _)&&once==JsonUtility.ToJson(run.PlayerState),"Duplicate activity pays nothing");
                    switch(c.ModeId.Value){case "WORK":s.workCount++;break;case "TRAIN_SELF":s.trainingCount++;break;case "LEARN":s.lessonCount++;break;case "VISIT":s.visitCount++;Visit(run,progress,s,c,slot);break;case "REST_FRIEND":s.friendCount++;break;case "REST_HOME":s.restCount++;break;case "EXPLORE":s.exploreCount++;RecoverExploration(run,progress,s,slot);break;}
                    if(id==Market&&strategy!=3)Purchase(run,progress,s,id,slot);
                    run.SetLifeProgress(progress.CaptureState(),half,false);MemoryBoundary(run,s,slot,true);
                    if(slot==1&&half%12==6)RoundTrip(ref run,ref progress,s);
                }
                pr.unusedEnergy=run.PlayerState.EnergyBudgetCurrent;CompleteDueCore(run,progress,s,strategy);
                if(progress.CurrentDate.Month==s.birthdayMonth&&progress.CurrentDate.Half==(s.birthdayDay<=15?1:2)){Celebrate(run,progress,s);MemoryBoundary(run,s,-1,false);}
                CompleteWorld(ref run,ref progress,s);MemoryBoundary(run,s,-1,false);RoundTrip(ref run,ref progress,s);
                if(half==calendar.TotalHalfMonths-1)break;
                var before=Snap(run,progress.ResourceBudgetLimit);Need(progress.TryStartNextPlan(progress.Plan,out var calendarFail),"Next actual plan: "+calendarFail);
                run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);
                if(run.CombatProgress?.Phase==CombatFlowPhase.AdvanceCalendar)Need(run.CombatProgress.MarkCalendarAdvanced(progress.HalfMonthOffset,false),"Mandatory combat calendar recovery");
                Need(progress.ResourceBudgetLimit==policy.GetEnergyBudget(before.fatigue),"New budget derived from actual fatigue");
                s.rows.Add(new Row{kind="plan_start",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
            }
            Need(progress.IsComplete&&s.modeledSlots==480&&s.coreCompletedCount==18&&s.birthdayCount==5,"Actual five-year counts");
            Need(run.CoreXpRewards.Receipts.Count==18&&run.CoreXpRewards.PendingPresentation==null,"All18 single Core rewards acknowledged");
            var expectedWorld=WorldEventCalendar.Playable(run.WorldProgress.Calendar,run.CalendarPlacements,0);
            Need(s.worldCount==expectedWorld.Count&&run.WorldProgress.Occurrences.All(x=>x.Completed&&x.Acknowledged),"All actually placed World events completed and acknowledged");
            Need(expectedWorld.Count(x=>x.kind==WorldCalendarKind.Festival)==5&&expectedWorld.Count(x=>x.kind==WorldCalendarKind.Return)==7&&expectedWorld.Count(x=>x.kind==WorldCalendarKind.Combat)==8,"Current World policy five festivals,seven returns,eight team events");
            Need(run.Birthdays.BonusTokens.All(t=>t.Percent==25&&t.ValidHalfMonthOffset==run.Birthdays.Occurrences.Single(o=>o.OccurrenceId==t.OccurrenceId).HalfMonthOffset+1),"Birthday25% valid only following half-month");
            Need(run.Birthdays.BonusTokens.Sum(t=>t.ExtraGold)==s.extraWages&&run.Birthdays.BonusTokens.SelectMany(t=>t.XpBonuses).Sum(x=>x.ExtraXp)==s.extraXp,"Birthday consumed extra amounts reconcile");
            var returnDay=run.MemoryCards.Entries.Single(x=>x.ImprintPolicy==MemoryImprintPolicy.CommemorativeEqualSix);
            Need(returnDay.Imprint.Execution==2&&returnDay.Imprint.Insight==2&&returnDay.Imprint.Connection==2,"Five-year ReturnDay222 never repriced");
            Need(run.MemoryCards.Entries.Where(x=>x.ImprintPolicy==MemoryImprintPolicy.StandardFive).All(x=>x.Imprint.Execution+x.Imprint.Insight+x.Imprint.Connection==5),"All general memories have authored sum5");
            if(strategy!=2)Need(run.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"Zero-card policies retained manual empty deck");
            DrainFinalVestedMemories(run,progress,s);
            if(s.finalBirthdayScenario)
            {
                var fifth=run.Birthdays.FindAt(119);
                Need(s.birthdayMonth==2&&s.birthdayDay==28&&fifth?.RewardsCommitted==true&&fifth.CelebrationNumber==5&&s.lastBirthdayHalf==119,"Fifth actual birthday at final half119");
                Need(run.Birthdays.BonusTokens.All(t=>t.OccurrenceId!=fifth.OccurrenceId),"Final birthday cannot create an unusable half120 bonus");
                int lastActivity=s.rows.FindLastIndex(r=>r.kind=="activity"&&r.half==119&&r.slot==3),lastBirthday=s.rows.FindLastIndex(r=>r.kind=="birthday"&&r.half==119);
                s.finalBirthdayBeforeEnding=lastActivity>=0&&lastBirthday>lastActivity&&!run.EndingProgress.HasPayload&&s.beforeC19NoPendingVested;
                Need(s.finalBirthdayBeforeEnding,"Final paid activity, fifth birthday and vested memory drain precede C19");
                Need(RunStateJsonSerializer.TrySerialize(run,out var beforeC19,true),"Actual final birthday before-C19 checkpoint");
                Directory.CreateDirectory(Review+"/ui-fixtures");File.WriteAllText(Review+"/ui-fixtures/final-birthday-before-c19.json",beforeC19);
            }
            CompleteEnding(ref run,ref progress,s);s.final=Snap(run,progress.ResourceBudgetLimit);s.memoryCount=run.MemoryCards.Entries.Count;s.unlockedEnd=catalog.Cards.Count(c=>Gate(run,119,c));
            Need(FullGameMemorySupply.ValidateState(run,out var finalMemoryWhy),"Final memory causes: "+finalMemoryWhy);
            Need(RunStateJsonSerializer.TrySerialize(run,out var json,true),"Final actual checkpoint");File.WriteAllText(Review+"/five-year-final-"+s.id+".json",json);
        }
        static List<int> WageProjection(RunState run,HalfMonthXpProgression progress)
        {
            var values=run.PlayerState.Stats.ToDictionary(x=>x.StatId.Value,x=>Tuple.Create(x.Value,x.Xp));var result=new List<int>();
            for(int slot=0;slot<4;slot++)
            {
                var r=resources.Resolve(catalog,progress.Plan.GetSlot(slot));result.Add(r.IsWage?values[r.EfficiencyStatId].Item1:0);
                foreach(var g in progress.Settlement.Entries[slot].XpGrants)
                {var before=values[g.StatId];Need(StatXpRules.TryCalculate(g.StatId,before.Item1,before.Item2,g.Xp,StatXpOverflowPolicy.Discard,out var change,out _,run.ProgressionProfile),"Frozen promised-wage projection");values[g.StatId]=Tuple.Create(change.AfterValue,change.AfterXp);}
            }
            return result;
        }
        static string[] ChoosePlan(RunState run,HalfMonthXpProgression progress,Scenario s,int strategy)
        {
            int half=progress.HalfMonthOffset,reserved=0,energy=0;var selected=new List<string>();
            string[] modes=strategy==0?new[]{"WORK","TRAIN_SELF","REST_FRIEND","REST_HOME"}:strategy==1?new[]{"WORK","WORK","LEARN","TRAIN_SELF"}:strategy==2?new[]{"VISIT","WORK","VISIT","REST_FRIEND"}:new[]{"EXPLORE","WORK","TRAIN_SELF","REST_FRIEND"};
            IEnumerable<PlanActivityCard> Visits()=>catalog.Cards.Where(c=>c.ModeId.Value=="VISIT").OrderBy(c=>BirthdayService.HasMet(run,c.OwnerNpcId.Value)?1:0).ThenBy(c=>run.RelationStates.GetFamiliarityOrDefault(c.OwnerNpcId.Value)).ThenBy(c=>c.ActivityId.Value,StringComparer.Ordinal);
            IEnumerable<PlanActivityCard> WorkChoices()=>catalog.Cards.Where(c=>c.ModeId.Value=="WORK").OrderBy(c=>BirthdayService.FindAvailableBonus(run,c,half)!=null?0:1).ThenBy(c=>strategy==2?run.RelationStates.GetFamiliarityOrDefault(c.OwnerNpcId.Value):0).ThenByDescending(c=>resources.Resolve(catalog,c.ActivityId.Value).GoldDeltaBase).ThenBy(c=>c.ActivityId.Value,StringComparer.Ordinal);
            for(int slot=0;slot<4;slot++)
            {
                string mode=modes[slot];IEnumerable<PlanActivityCard> choices;
                if(half==0&&slot==0)choices=Visits();
                else if(mode=="WORK")choices=WorkChoices();
                else if(mode=="VISIT")choices=Visits();
                else if(mode=="REST_FRIEND")choices=new[]{catalog.FindCard(new[]{FriendRestPresentation.UriyaActivityId,FriendRestPresentation.DeborahActivityId,FriendRestPresentation.TimothyActivityId}[half%3])};
                else if(mode=="LEARN"||mode=="TRAIN_SELF")choices=catalog.Cards.Where(c=>c.ModeId.Value==mode).OrderBy(c=>BirthdayService.FindAvailableBonus(run,c,half)!=null?0:1).ThenBy(c=>{run.PlayerState.TryGetStatValue(c.PrimaryStatId.Value,out int v);return v;}).ThenBy(c=>c.ActivityId.Value,StringComparer.Ordinal);
                else choices=catalog.Cards.Where(c=>c.ModeId.Value==mode);
                PlanActivityCard chosen=null;
                foreach(var c in choices.Concat(WorkChoices()).Concat(Visits()).Concat(new[]{catalog.FindCard(Rest)}))
                {
                    if(!Gate(run,half,c))continue;
                    if(c.EffectiveVisitsPerHalfMonth>0&&selected.Count(id=>catalog.FindCard(id).ModeId.Value=="VISIT"&&catalog.FindCard(id).OwnerNpcId.Value==c.OwnerNpcId.Value)>=c.EffectiveVisitsPerHalfMonth)continue;
                    var r=resources.Resolve(catalog,c.ActivityId.Value);if(energy+r.EnergyCost>progress.ResourceBudgetLimit)continue;
                    if(reserved+Math.Max(0,-r.GoldDeltaBase)>run.PlayerState.Gold)continue;
                    chosen=c;energy+=r.EnergyCost;reserved+=Math.Max(0,-r.GoldDeltaBase);break;
                }
                Need(chosen!=null,"Legal current-resource fallback");selected.Add(chosen.ActivityId.Value);Need(progress.Plan.TrySetSlot(slot,chosen.ActivityId.Value,out _),"Actual selected draft");
                if(chosen.ModeId.Value!=mode)s.requestedReplacements++;
            }
            if(selected.Any(id=>id==Rest)&&!modes.Contains("REST_HOME"))s.budgetLimitedPlans++;return selected.ToArray();
        }
        static bool ModelSchedulePrerequisite(RunState run,string id)
        {
            if(run.MemoryState.ContainsGlobalTag(id))return true;
            if(id!="FLAG_PROLOGUE_COMPLETE")return false;
            // Native ConfigureFlowOnboarding -> ResetPlan writes this same prerequisite after Prologue.
            // This domain-only model already declares a completed-prologue request fixture, not native guide coverage.
            // Supply the known schedule premise through its API callback; never invent a saved story/unknown-NPC tag.
            var request=UnityEngine.Resources.Load<UDT3.UI.PrologueManuscript>("Prologue/ReturnDayContent")?.completionMemory;
            var own=request==null?null:run.MemoryCards.Find(request.cardId);
            return request?.Complete==true&&own!=null&&own.RouteId==request.routeId&&own.SceneOccurrenceId==request.sceneOccurrenceId&&
                own.CompletionEvidenceId==request.completionEvidenceId&&own.ImprintPolicy==MemoryImprintPolicy.CommemorativeEqualSix&&
                own.Imprint.Execution==2&&own.Imprint.Insight==2&&own.Imprint.Connection==2;
        }
        static void CompleteDueCore(RunState run,HalfMonthXpProgression progress,Scenario s,int strategy)
        {
            var due=LifeCoreScheduleResolver.Evaluate(coreSchedule,calendar,progress.HalfMonthOffset,progress.Settlement.IsComplete,run.EventStates.IsCompleted,id=>ModelSchedulePrerequisite(run,id),run);
            if(due.Status==LifeCoreScheduleStatus.None)return;
            Need(due.Status==LifeCoreScheduleStatus.Due&&due.Entry!=null,"Actual seeded due Core: "+due.Status+" "+due.Reason);
            var definition=C01ContentVersionResolver.ForNewEntry(due.Entry.CoreEvent);Need(CoreXpRewardDefinition.TryLoad(out var rewards,out var reason),"Current Core catalog: "+reason);
            var ev=rewards.FindEvent(definition.EventId.Value,definition.ContentVersion);Need(ev!=null,"Scheduled reward mapping");
            int role=(strategy+s.seed+s.coreCompletedCount)%ev.Branches.Count;string responsibility=ev.Branches[role].ResponsibilityChoiceId;
            var option=definition.ResponsibilityChoiceSets.SelectMany(x=>x.Options).Single(x=>x.ChoiceId.Value==responsibility);
            var row=new CoreRow{eventId=definition.EventId.Value,contentVersion=definition.ContentVersion,branch=option.BranchId,half=progress.HalfMonthOffset,scheduledHalf=run.CalendarPlacements.Find(definition.EventId.Value).HalfMonthOffset,definitionHash=CoreXpRewardDefinition.PinnedDefinitionHash,rewardEnabled=true,before=Snap(run,progress.ResourceBudgetLimit)};
            Need(row.half==row.scheduledHalf,"No Core backdating");var holder=new GameObject("Five-year actual "+row.eventId);holder.SetActive(false);
            try
            {
                run.BeginCoreEvent(definition.EventId.Value,definition.OpeningNodeId.Value);var runner=holder.AddComponent<CoreEventRunner>();
                var visit=new LifeCoreVisit(progress,definition,runner,run,(state,why)=>CoreCheckpoint(state,progress,s));
                Need(visit.TryEnter(progress.Plan,out reason),"Actual Core entry: "+reason);run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,true);
                bool complete=false;
                for(int guard=0;guard<500;guard++)
                {
                    var node=definition.FindNode(run.CurrentNodeId.Value);Need(node!=null,"Actual Core cursor");if(node.NodeType.Value==CoreNodeTypeIds.Complete){complete=true;break;}
                    if(runner.UsesDeferredPerformance&&!runner.IsCurrentPerformanceConfirmed)Need(runner.ConfirmCurrentNodePerformance(node.NodeId.Value),"Actual authored performance");
                    bool moved;
                    if(node.NodeType.Value==CoreNodeTypeIds.ResponsibilityChoice)moved=runner.SelectResponsibilityBranch(option.BranchId);
                    else if(node.NodeType.Value==CoreNodeTypeIds.StyleChoice)moved=runner.SelectStyleOption((s.seed+strategy+s.coreCompletedCount)%2==0);
                    else if(CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {
                        var gate=definition.FindStatGate(node.ConditionRoutes[0].Value);Need(gate!=null,"Actual ability gate definition");
                        run.PlayerState.TryGetStatValue(gate.StatId.Value,out int value);bool take=value>=gate.RequiredValue&&(!runner.UsesDeferredPerformance||C01SequentialContent.CanTakeGate(run,node,gate));
                        moved=take?runner.TakeCurrentStatGateOption():runner.ContinueCurrentStatGate();
                    }
                    else moved=runner.AdvanceToNextNode();Need(moved,"Actual Core transition: "+node.NodeId.Value);
                }
                Need(complete&&run.EventStates.IsCompleted(row.eventId),"Actual completed Core");var memory=run.MemoryState.FindEventMemoryRecord(row.eventId);
                var route=rewards.FindRoute(row.eventId,definition.ContentVersion,memory.ResultStateId.Value,memory.ChosenStyleChoiceId.Value);Need(route!=null&&route.Matches(memory),"Actual ending method reward route");
                var receipt=run.CoreXpRewards.Find(row.eventId);Need(receipt!=null&&receipt.TotalXp==route.TotalXp&&receipt.Depth==route.Depth,"Actual route-specific Core XP");
                row.method=route.StyleChoiceId;row.depth=route.Depth;row.resultStateId=memory.ResultStateId.Value;row.awardedXp=receipt.TotalXp;row.discardedXp=receipt.StatChanges.Sum(x=>x.DiscardedXp);
                row.grants=receipt.StatChanges.Where(x=>x.AwardedXp>0).Select(x=>new Grant{statId=x.StatId,xp=x.AwardedXp}).ToList();
                Need(CoreXpRewardService.TryAcknowledge(run,row.eventId,out reason),"Core reward ACK: "+reason);
                string once=JsonUtility.ToJson(run.PlayerState);int count=run.CoreXpRewards.Receipts.Count;
                Need(CoreCompletionPayloadResolver.TryResolve(definition,run,out var result,out var variant,out var tags,out var reveals,out var npcOp,out var npcId,out var npcTag,out reason),"Actual completion payload: "+reason);
                Need(!runner.TryCommitCurrentEventCompletion(result,variant,tags,reveals,npcOp,npcId,npcTag,out var duplicate)&&duplicate!=null,"Duplicate Core completion reject");
                row.duplicateUnchanged=once==JsonUtility.ToJson(run.PlayerState)&&count==run.CoreXpRewards.Receipts.Count;Need(row.duplicateUnchanged,"Duplicate Core changed growth");
                row.samePlayer=ReferenceEquals(run.PlayerState,progress.Player);Need(row.samePlayer&&visit.TryReturn(out reason),"Return actual life: "+reason);
                run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);row.restoredCompletedLife=RestoreLife(run,out _,out reason);Need(row.restoredCompletedLife,"Post-Core external reward baseline: "+reason);
                row.after=Snap(run,progress.ResourceBudgetLimit);s.cores.Add(row);s.coreCompletedCount++;s.coreAwardedXp+=row.awardedXp;
                s.rows.Add(new Row{kind="core",activityId=row.eventId,note=row.depth+"|"+row.method,half=row.half,year=progress.CurrentDate.Year,slot=-1,before=row.before,after=row.after,grants=row.grants});
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
            if(row.eventId=="EV_CORE_C01")CompleteMandatoryFirstCombat(run,progress,s);MemoryBoundary(run,s,-1,false);
        }
    }
}
#endif
