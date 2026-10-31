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
    // Controlled, evidence-gated domain routes. This is not a natural UI playthrough
    // of every Core/quest/encounter branch. The first eight slots come from a real UI run.
    public static class EnergyBalanceAppliedRouteAudit
    {
        const string Review="D:/unity/project/UDT3/Review/energy_balance_apply_20261031";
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
            public string kind,activityId,note;public int half,year,slot,amount,wageProjectionValue;
            public bool birthdayXpBonus;public List<Grant> grants=new List<Grant>();public Resource resource;public Snapshot before,after;
        }
        [Serializable] public sealed class PlanRow {public int half,budget,startGold,reservedGold,energy,unusedEnergy;public List<string> activities=new List<string>();}
        [Serializable] public sealed class Activity {
            public string id,name,mode,owner,requirement,evidence,lockReason;public int requiredStage,requiredStars,familiarityGain;
            public bool availableAtSeed,selectableNewPlan;public Resource resource;public List<Grant> grants=new List<Grant>();
        }
        [Serializable] public sealed class Scenario {
            public string id,name,preset,scope;public int explorationXp,birthdayOffset,fullYearSlots=96,tutorialSlots=8,modeledSlots;
            public int awardedXp,extraWages,extraXp,spendingOnBooks,requestedReplacements,budgetLimitedPlans,cashLimitedPlans,unlockedEnd,lessonCount,workCount,trainingCount,friendCount,visitCount,restCount,exploreCount;
            public Snapshot initial,final;public List<Row> rows=new List<Row>();public List<PlanRow> plans=new List<PlanRow>();
        }
        [Serializable] public sealed class Report {
            public string status="RUNNING",failure,createdUtc,growthProfile,definitionHash,seedFile;
            public int assertions,tutorialXp=70,xpToMaximum;public bool ownerSaveAccess,productionNumbersChanged;
            public string scope="Actual UI tutorial8 slots -> controlled domain routes22 halves/88 slots, real access/visit/purchase/birthday APIs. NPC presence assumed available. No completed material quests/stars, no seasonal/festival/return rewards, no pending card assumed delivered. Actual Core numeric deltas inspected separately; Core graphs are not executed inside these life routes. Exploration gate assumes scheduled C01/mandatory combat completed at half6; recovery NPC +1 is separately verified and not added to these route affinities/birthday rankings. Exploration 0/12/24 are elapsed-time outcomes, not sampled encounter averages. All policies are declared comparisons, not observed player distributions.";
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
            (card.ModeId.Value!="EXPLORE"||half>=6)&&ActivityAccessEvaluator.IsAvailable(card,run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,half,run.TrustQuests);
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
        public static void Execute()
        {
            var report=new Report{createdUtc=DateTime.UtcNow.ToString("o"),seedFile="D:/unity/project/UDT3/Review/first_year_balance_20261031/actual-tutorial-seed.json",productionNumbersChanged=true};
            int exit=1;
            try{
                Need(Application.isBatchMode&&Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit","Isolated clone required");
                calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
                EnergyBalanceAppliedDataAudit.Run();
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                policy=resources.CreatePolicy();catalog.Validate();resources.Validate(catalog);
                books=VisitPurchaseDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>("VisitPurchases/Books").text);
                dialogues=UnityEngine.Resources.LoadAll<TextAsset>("RoutineDialogues").Select(t=>RoutineDialogueDefinition.FromJson(t.text)).ToList();
                foreach(var entry in RoutineDialogueProductionCatalog.Entries){var d=RoutineDialogueDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>(entry.Resource).text);if(!dialogues.Any(x=>x.SceneId==d.SceneId))dialogues.Add(d);}
                string seed=File.ReadAllText(report.seedFile);Need(RunStateJsonSerializer.TryDeserialize(seed,out var initial),"Actual tutorial seed invalid");
                Need(initial.HalfMonthIndex==2&&initial.ValidateProgressionProfile(),"Expected actual eight-slot current-profile seed");
                report.growthProfile=initial.ProgressionProfile.Id;report.definitionHash=initial.ProgressionProfile.DefinitionHash;report.xpToMaximum=initial.ProgressionProfile.XpToMaximum;
                foreach(var c in catalog.Cards)report.activities.Add(new Activity{id=c.ActivityId.Value,name=c.DisplayName,mode=c.ModeId.Value,owner=c.OwnerNpcId.Value,
                    requirement=c.RequirementKind.ToString(),evidence=c.RequiredEvidenceId.Value,lockReason=c.LockReason,requiredStage=c.RequiredRelationStage,requiredStars=c.RequiredTrustStars,familiarityGain=c.FamiliarityGain,
                    availableAtSeed=Gate(initial,2,c),selectableNewPlan=c.ActivityId.Value!=FriendRestPresentation.ActivityId,
                    resource=Input(resources.Resolve(catalog,c.ActivityId.Value)),grants=Grants(ProgressionActivityRules.ResolveGrowth(c,initial.ProgressionProfile))});
                string[] names={"균형·혼자휴식", "균형·친구회복", "수련 집중", "일 집중", "배움 투자", "관계 중심", "탐방 포함", "휴식 위주", "수입·성장 병행", "균형·친구회복(책 없음)", "친구휴식 반복", "균형·혼자회복(동일3활동)"};
                for(int preset=0;preset<names.Length;preset++)
                    foreach(bool birthday in new[]{false,true}){
                        var outcomes=preset==6?new[]{0,12,24}:new[]{0};
                        foreach(int outcome in outcomes)report.scenarios.Add(Simulate(seed,preset,names[preset],outcome,birthday));
                    }
                EnergyBalanceAppliedExplorationAudit.Run();
                report.status="PASS";exit=0;
            }catch(Exception e){report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);}
            finally{report.assertions=checks;File.WriteAllText(Review+"/models.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}
        }
        static Scenario Simulate(string seed,int preset,string name,int explorationXp,bool birthday)
        {
            Need(RunStateJsonSerializer.TryDeserialize(seed,out var run),"Detached scenario seed");
            Need(HalfMonthXpProgression.TryRestore(calendar,run.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,
                run.LifeProgress,policy,id=>resources.Resolve(catalog,id),out var progress,out var restoreReason),"Restore scenario: "+restoreReason);
            Bind(run,progress);
            var s=new Scenario{id="p"+preset+"-xp"+explorationXp+"-b"+(birthday?1:0),name=name,preset=preset.ToString(),explorationXp=explorationXp,birthdayOffset=birthday?5:-1,
                initial=Snap(run,progress.ResourceBudgetLimit),scope="Actual tutorial seed common. Remaining88 slots are controlled policies with real domain gates/services. Birthday May31 enabled/disabled paired comparison; disabled is a counterfactual. No material handover/star entitlement is invented."};
            for(int half=2;half<24;half++){
                Need(progress.HalfMonthOffset==half,"Date advanced unexpectedly");run.SetLifeProgress(progress.CaptureState(),half,false);
                Bind(run,progress);var plan=ChoosePlan(run,progress,s,preset);
                int reserve=plan.Sum(id=>Math.Max(0,-resources.Resolve(catalog,id).GoldDeltaBase));
                Need(reserve<=run.PlayerState.Gold,"Actual UI cannot reserve future wages");
                Need(progress.TryConfirmPlan(out var fail),"Confirm controlled plan "+s.id+" "+half+" "+fail);
                s.plans.Add(new PlanRow{half=half,budget=progress.ResourceBudgetLimit,startGold=run.PlayerState.Gold,reservedGold=reserve,
                    energy=plan.Sum(id=>resources.Resolve(catalog,id).EnergyCost),activities=plan.ToList()});
                for(int slot=0;slot<4;slot++){
                    string id=plan[slot];var c=catalog.FindCard(id);var token=BirthdayService.FindAvailableBonus(run,c,half);
                    bool first=token!=null&&!plan.Take(slot).Any(token.ContainsActivity);
                    var baseXp=ProgressionActivityRules.ResolveGrowth(c,run.ProgressionProfile);var resource=resources.Resolve(catalog,id);
                    var input=first&&c.ModeId.Value=="WORK"?new ActivityResourceInput(id,resource.GoldDeltaBase,resource.EnergyCost,resource.FatigueDelta,resource.IsWage,resource.EfficiencyStatId,25):resource;
                    var row=new Row{kind="activity",half=half,year=progress.CurrentDate.Year,slot=slot,activityId=id,before=Snap(run,progress.ResourceBudgetLimit),resource=Input(input),birthdayXpBonus=first&&c.ModeId.Value=="LEARN"};
                    if(input.IsWage)run.PlayerState.TryGetStatValue(input.EfficiencyStatId,out row.wageProjectionValue);
                    if(c.ModeId.Value=="EXPLORE")Need(progress.Settlement.TryResolveExplorationSlot(slot,explorationXp,out var exploreFail),"Exploration elapsed-time outcome "+exploreFail);
                    row.grants=Grants(progress.Settlement.Entries[slot]);
                    Need(Gate(run,half,c),"Applied activity is locked");
                    Need(progress.TryApplySlot(progress.Plan,slot,out var receipt,out fail),"Apply "+id+" "+fail);
                    run.SetLifeProgress(progress.CaptureState(),half,false);
                    if(first){
                        Need(BirthdayService.TryQuoteBonus(run,c,slot,receipt.ResourceChange.BaseGoldDelta,baseXp,out var quote,out var reason),"Birthday quote "+reason);
                        Need(quote!=null&&BirthdayService.TryConsumeBonus(run,quote,out reason),"Birthday consume "+reason);
                        s.extraWages+=quote.ExtraGold;s.extraXp+=quote.TotalExtraXp;
                    }
                    if(c.FamiliarityGain>0){int gain=c.ModeId.Value=="WORK"?2:c.ModeId.Value=="LEARN"?4:c.FamiliarityGain;
                        Need(TrustQuestService.TryRecordScheduledAffinity(run,c.OwnerNpcId.Value,gain,half*4+slot,c.ModeId.Value+":"+half+":"+slot+":"+id,out _,out var reason),"Scheduled affinity "+reason);}
                    row.after=Snap(run,progress.ResourceBudgetLimit);s.rows.Add(row);s.awardedXp+=receipt.TotalAwardedXp;s.modeledSlots++;
                    string player=JsonUtility.ToJson(run.PlayerState);Need(!progress.TryApplySlot(progress.Plan,slot,out _,out _)&&player==JsonUtility.ToJson(run.PlayerState),"Duplicate slot changed player");
                    switch(c.ModeId.Value){case "WORK":s.workCount++;break;case "TRAIN_SELF":s.trainingCount++;break;case "LEARN":s.lessonCount++;break;case "VISIT":s.visitCount++;Visit(run,progress,s,c,slot);break;case "REST_FRIEND":s.friendCount++;break;case "REST_HOME":s.restCount++;break;case "EXPLORE":s.exploreCount++;break;}
                    if(id==Market&&preset!=7)Purchase(run,progress,s,id,slot);
                    run.SetLifeProgress(progress.CaptureState(),half,false);
                }
                s.plans[s.plans.Count-1].unusedEnergy=run.PlayerState.EnergyBudgetCurrent;
                if(birthday&&half==5)Celebrate(run,progress,s);
                // Last first-year boundary is advanced to year2 so its fatigue-derived budget is explicit.
                var before=Snap(run,progress.ResourceBudgetLimit);
                Need(progress.TryStartNextPlan(progress.Plan,out var calendarFail),"Next half "+calendarFail);
                run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);
                s.rows.Add(new Row{kind="plan_start",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
            }
            s.final=Snap(run,progress.ResourceBudgetLimit);s.unlockedEnd=catalog.Cards.Count(c=>Gate(run,24,c));
            Need(s.modeledSlots==88,"Full first-year model slot count");return s;
        }
        static string[] ChoosePlan(RunState run,HalfMonthXpProgression progress,Scenario s,int preset)
        {
            int half=progress.HalfMonthOffset;string friend=new[]{FriendRestPresentation.UriyaActivityId,FriendRestPresentation.DeborahActivityId,FriendRestPresentation.TimothyActivityId}[half%3];
            var selected=new List<string>();int reserved=0,energy=0;
            string[] modes=preset==0?new[]{"WORK","TRAIN_SELF","REST_FRIEND","REST_HOME"}:
                (preset==1||preset==9)?new[]{"WORK","TRAIN_SELF","TRAIN_SELF","REST_FRIEND"}:
                preset==2?new[]{"TRAIN_SELF","TRAIN_SELF","TRAIN_SELF","REST_FRIEND"}:
                preset==3?new[]{"WORK","WORK","WORK","REST_FRIEND"}:
                preset==4?new[]{"WORK","WORK","LEARN","REST_FRIEND"}:
                preset==5?new[]{"VISIT","VISIT","TRAIN_SELF","REST_FRIEND"}:
                preset==6?new[]{"EXPLORE","WORK","TRAIN_SELF","REST_FRIEND"}:
                preset==7?new[]{"WORK","REST_FRIEND","REST_HOME","REST_HOME"}:
                preset==10?new[]{"WORK","REST_FRIEND","REST_FRIEND","REST_FRIEND"}:
                preset==11?new[]{"WORK","TRAIN_SELF","TRAIN_SELF","REST_HOME"}:new[]{"WORK","WORK","TRAIN_SELF","REST_FRIEND"};
            bool buyBooks=(preset==1||preset==2||preset==5)&&run.PlayerState.Gold>=37&&books.Items.Any(x=>!run.PlayerState.InventoryIds.Any(i=>i.Value==x.ItemId));
            for(int slot=0;slot<4;slot++){
                string mode=modes[slot];IEnumerable<PlanActivityCard> choices;
                if(buyBooks&&slot==2)choices=new[]{catalog.FindCard(Market)};
                else if(mode=="WORK")choices=new[]{catalog.FindCard(Work)};
                else if(mode=="LEARN")choices=new[]{catalog.FindCard(Learn)};
                else if(mode=="REST_FRIEND")choices=new[]{catalog.FindCard(friend)};
                else if(mode=="TRAIN_SELF"){
                    choices=catalog.Cards.Where(x=>x.ModeId.Value==mode).OrderBy(x=>{
                        run.PlayerState.TryGetStatValue(x.PrimaryStatId.Value,out int value);
                        return preset==2?(x.PrimaryStatId.Value=="STAT_CRAFT"?0:1000+value):value;
                    }).ThenBy(x=>x.ActivityId.Value);
                }else if(mode=="VISIT"){
                    choices=catalog.Cards.Where(x=>x.ModeId.Value==mode).OrderBy(x=>selected.Any(id=>catalog.FindCard(id).ModeId.Value=="VISIT"&&catalog.FindCard(id).OwnerNpcId.Value==x.OwnerNpcId.Value)?1:0)
                        .ThenBy(x=>run.RelationStates.GetFamiliarityOrDefault(x.OwnerNpcId.Value)).ThenBy(x=>x.ActivityId.Value);
                }else choices=catalog.Cards.Where(x=>x.ModeId.Value==mode);
                // Finance unaffordable paid preferences with current unlocked work. No extra/fifth slot.
                var alternatives=choices.Concat(new[]{catalog.FindCard(Work),catalog.FindCard(Rest)});
                string chosen=null;
                foreach(var c in alternatives){
                    if(!Gate(run,half,c))continue;
                    if(c.EffectiveVisitsPerHalfMonth>0&&selected.Count(id=>catalog.FindCard(id).OwnerNpcId.Value==c.OwnerNpcId.Value&&catalog.FindCard(id).ModeId.Value=="VISIT")>=c.EffectiveVisitsPerHalfMonth)continue;
                    var r=resources.Resolve(catalog,c.ActivityId.Value);
                    if(energy+r.EnergyCost>progress.ResourceBudgetLimit)continue;
                    if(reserved+Math.Max(0,-r.GoldDeltaBase)>run.PlayerState.Gold)continue;
                    chosen=c.ActivityId.Value;energy+=r.EnergyCost;reserved+=Math.Max(0,-r.GoldDeltaBase);break;
                }
                Need(chosen!=null,"No safe replacement");selected.Add(chosen);
                if(catalog.FindCard(chosen).ModeId.Value!=mode){s.requestedReplacements++;}
                Need(progress.Plan.TrySetSlot(slot,chosen,out _),"Draft selected activity");
            }
            if(modes.Any(m=>m=="LEARN"||m=="REST_FRIEND")&&reserved==0)s.cashLimitedPlans++;
            if(selected.Count(id=>id==Rest)>modes.Count(m=>m=="REST_HOME"))s.budgetLimitedPlans++;
            return selected.ToArray();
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
            Need(BirthdayService.TryBegin(run,calendar,out var occurrence,out var reason),"Actual birthday begin "+reason);
            var eligible=catalog.Cards.Where(c=>Gate(run,progress.HalfMonthOffset,c)).ToArray();
            Need(BirthdayService.TrySkipToLast(run,occurrence.OccurrenceId,out reason),"Birthday dialogue cursor "+reason);
            Need(BirthdayService.TryComplete(run,calendar,occurrence.OccurrenceId,eligible,out reason),"Birthday complete "+reason);
            var after=Snap(run,progress.ResourceBudgetLimit);
            Need(BirthdayService.TryComplete(run,calendar,occurrence.OccurrenceId,eligible,out reason)&&JsonUtility.ToJson(after)==JsonUtility.ToJson(Snap(run,progress.ResourceBudgetLimit)),"Duplicate birthday changed numerical rewards");
            s.rows.Add(new Row{kind="birthday",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=after});
        }
    }
}
#endif
