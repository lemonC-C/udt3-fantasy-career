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
using UDT3.ExplorationPreview;
namespace UDT3.EditorTools
{
    public static class ExplorationPolicyAudit
    {
        const string Review = "D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        const string Root = "D:/Temp/UDT3TrustQuestAudit_20261020/Assets";
        const string Rest = "ACT_REST_HOME";
        const string Train = "ACT_TRAIN_SELF_STAMINA_BASIC";
        [Serializable] public sealed class CampStep
        {
            public int count, xp, movedTiles, encounters;
            public double elapsedHours, margin;
        }
        [Serializable] public sealed class CampingCase
        {
            public int totalHours, camps, movedTiles, encounters, collectedQuantity, finalXp, settledXp;
            public int fatigueAfterSettlement, energyAfterSettlement;
            public bool manualMap, initialMarginFull, firstCampWhileFullAccepted, domainStateValid, settled;
            public List<CampStep> steps = new List<CampStep>();
        }
        [Serializable] public sealed class ResourceCase
        {
            public string name;
            public int initialFatigue, initialBudget, finalFatigue, finalEnergy, nextPlanEnergy;
            public string[] activities;
            public List<int> fatigueAfterEach = new List<int>();
            public List<int> energyAfterEach = new List<int>();
        }
        [Serializable] public sealed class Report
        {
            public string status = "RUNNING", failure;
            public int checks,rejectedPayloads;
            public List<ControlCase> controls=new List<ControlCase>();
            public List<ControlCase> legacyCases=new List<ControlCase>();
            public List<ControlCase> mutations=new List<ControlCase>();
            public List<BoundaryCase> boundaries=new List<BoundaryCase>();
            public bool productionChanged, ownerSaveAccess, physicalUiInputExecuted, hostCombatUnlockModeled;
            public string scope = "Applied A1 production helper/state/owner-bound settlement/JSON restore over owned fresh and genuine old-source Save25 fixtures. No physical UI, natural player mean or host combat-unlock claim. No Owner save accessed.";
            public string hostGateLimit = "Fresh domain fixture has no RunCombatState. ExplorationSlotSession.Begin permits that domain state; the full game host independently requires Full-alpha exploration policy plus completed mandatory combat. This test does not claim exploration is available before C01 combat in natural play.";
            public string uiSourcePath = "HalfMonthPlanPlayTest.ExplorationHud.OpenExplorationHudMenu(0) -> ConfirmExplorationRest(true) -> RestExplorationFade -> ExplorationSlotSession.Camp; source checks no margin-shortage condition.";
            public string conclusion = "Pending actual execution.";
            public List<PolicyCase> routes=new List<PolicyCase>();
            public List<QuoteCase> settlementCrosschecks=new List<QuoteCase>();
            public List<CampingCase> camping = new List<CampingCase>();
            public List<ResourceCase> resources = new List<ResourceCase>();
        }
        public static void Execute(){int exit=1;try{Run();exit=0;}finally{EditorApplication.Exit(exit);}}
        static Report report;
        static ActivityPlanCatalog catalog;
        static LifeResourceDefinition definition;
        static void Need(bool condition, string reason)
        {
            report.checks++;
            if (!condition) throw new InvalidOperationException(reason);
        }

        public static int Run()
        {
            if (!Application.isBatchMode || Application.companyName != "UDT3_AutomatedAudit" ||
                !string.Equals(Application.dataPath.Replace('\\', '/'), Root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Isolated owned audit clone required.");
            report = new Report(); Directory.CreateDirectory(Review);
            try
            {
                catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                definition = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                Need(catalog != null && definition != null, "Actual resource/catalog assets missing.");
                catalog.Validate(); definition.Validate(catalog);
                foreach (int total in new[] { 72, 96 }) RunCamping(total);
                RunResources("upper-clamp-and-rest-no-energy-refund", 100,
                    new[] { Rest, Rest, Rest, Rest }, new[] { 60, 20, 0, 0 });
                RunResources("rest-first-lower-clamp", 20,
                    new[] { Rest, Train, Train, Train }, new[] { 0, 5, 10, 15 });
                RunResources("rest-after-one-training-lower-clamp", 20,
                    new[] { Train, Rest, Train, Train }, new[] { 25, 0, 5, 10 });
                foreach (int fatigue in new[] { 0, 29, 30, 59, 60, 79, 80, 100 })
                    RunResources("fatigue-boundary-" + fatigue, fatigue,
                        new[] { Rest, Rest, Rest, Rest },
                        new[] { Math.Max(0, fatigue - 40), Math.Max(0, fatigue - 80), Math.Max(0, fatigue - 120), 0 });
                Need(report.resources.Find(x => x.name == "rest-first-lower-clamp").finalFatigue == 15 &&
                    report.resources.Find(x => x.name == "rest-after-one-training-lower-clamp").finalFatigue == 10,
                    "Identical activity multiset must retain real per-slot fatigue clamp order.");
                report.conclusion = "Applied manual-whole-step XP checked, legacy time policy retained; actual engine and serializer tests, no physical UI claim.";
                Need(RunState.CurrentSaveVersion==26,"Applied Save26 required");
                BoundaryArithmetic();RunPolicyCases();AtomicityAndQuotes();MultipleOutingsAndWages();LegacyCases();CorruptionCases();
                report.status = "PASS";
            }
            catch (Exception error) { report.status = "FAIL"; report.failure = error.ToString(); throw; }
            finally { File.WriteAllText(Review + "/exploration-policy-api-audit.json", JsonUtility.ToJson(report, true)); }
            return report.checks;
        }

        static RunState Fresh(int fatigue = 0)
        {
            var player = PlayerState.CreateLifeInitialState(0);
            // Explicit owned numeric-boundary fixture, never a natural player/Owner save.
            if (fatigue != 0) JsonUtility.FromJsonOverwrite("{\"fatigue\":" + fatigue + "}", player);
            var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Cannot bind current growth profile.");
            Need(run.PlayerState.Fatigue == fatigue, "Synthetic initial fatigue differs.");
            return run;
        }
        static HalfMonthXpProgression Progression(RunState run)
            => new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity,
                id => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id), run.PlayerState.GrowthProfile),
                StatXpOverflowPolicy.Discard, definition.CreatePolicy(), id => definition.Resolve(catalog, id));

        static void RunCamping(int totalHours)
        {
            var run = Fresh(); var life = Progression(run);
            Need(run.CombatProgress == null, "Domain fixture scope changed; it must not fabricate completed combat.");
            for (int i = 0; i < 4; i++)
                Need(life.Plan.TrySetSlot(i, i == 0 ? ExplorationSlotSession.ActivityId : Rest, out _), "Cannot set owned camp plan.");
            run.SetLifeProgress(life.CaptureState(), 0, false);
            Need(TrustQuestService.TrySetExplorationTarget(run, 0, "W1", out string targetReason), "W1 target: " + targetReason);
            Need(life.TryConfirmPlan(out var confirmFailure), "Confirm owned camp plan: " + confirmFailure);
            run.SetLifeProgress(life.CaptureState(), 0, false);
            Need(ManualExplorationSession.Begin(run, 0, totalHours, out string beginReason), "Begin actual manual outing: " + beginReason);
            var state = run.ExplorationProgress;
            var row = new CampingCase { totalHours = totalHours, manualMap = state.UsesManualMap,
                initialMarginFull = state.CurrentMargin == state.MaximumMargin };
            report.camping.Add(row);
            Need(row.manualMap && row.initialMarginFull && state.MovedTiles == 0 && state.ElapsedHours == 0,
                "Manual outing did not begin untouched at full composure.");
            for (int i = 0; i < totalHours / 6; i++)
            {
                Need(state.Phase == ExplorationPhase.Moving, "Camping fixture unexpectedly left Moving before final camp.");
                bool accepted = ExplorationSlotSession.Camp(run, out string campReason);
                Need(accepted, "Actual camp failed: " + campReason);
                if (i == 0) row.firstCampWhileFullAccepted = accepted;
                Need(ExplorationProgressState.Validate(run), "Actual manual map/save state invalid after camp.");
                Need(state.MovedTiles == 0 && state.EncounterCount == 0 && state.CollectedQuantity == 0,
                    "Stationary camping secretly moved/encountered/collected.");
                Need(state.XpPolicyVersion==1&&state.AwardedXp==0,"Applied stationary camping must not earn XP.");
                row.steps.Add(new CampStep { count = state.CampCount, xp = state.AwardedXp,
                    movedTiles = state.MovedTiles, encounters = state.EncounterCount,
                    elapsedHours = state.ElapsedHours, margin = state.CurrentMargin });
            }
            row.camps = state.CampCount; row.movedTiles = state.MovedTiles; row.encounters = state.EncounterCount;
            row.collectedQuantity = state.CollectedQuantity; row.finalXp = state.AwardedXp;
            Need(state.IsFinished && state.ElapsedHours == totalHours && row.finalXp == 0 &&
                row.camps == totalHours / 6, "Stationary camping did not reach full-time/zero-XP finish.");
            string finished = JsonUtility.ToJson(state);
            Need(!ExplorationSlotSession.Camp(run, out _) && JsonUtility.ToJson(state) == finished,
                "Finished outing accepted another camp or changed its state.");
            Need(life.Settlement.TryResolveExplorationSlot(run, out var resolveFailure),
                "Cannot resolve real stationary XP: " + resolveFailure);
            Need(life.TryApplySlot(life.Plan, 0, out var receipt, out var applyFailure),
                "Cannot pay actual stationary XP: " + applyFailure);
            row.settledXp = receipt.TotalAwardedXp;
            Need(receipt.TotalAwardedXp == 0 && receipt.StatChanges.Count == 3 &&
                receipt.StatChanges.All(x=>x.AwardedXp==0), "Stationary applied XP vector must contain zero grants.");
            row.fatigueAfterSettlement = run.PlayerState.Fatigue;
            row.energyAfterSettlement = run.PlayerState.EnergyBudgetCurrent;
            Need(row.fatigueAfterSettlement == 12 && row.energyAfterSettlement == 62,
                "Exploration slot resource cost changed while camping.");
            string paid = JsonUtility.ToJson(run.PlayerState);
            Need(!life.TryApplySlot(life.Plan, 0, out _, out _) && JsonUtility.ToJson(run.PlayerState) == paid,
                "Duplicate stationary XP payment changed player.");
            run.SetLifeProgress(life.CaptureState(), 0, false);
            row.settled = ExplorationSlotSession.MarkSettled(run, out string settledReason);
            Need(row.settled, "Cannot mark actual camp-only outing settled: " + settledReason);
            row.domainStateValid = ExplorationProgressState.Validate(run);
            Need(row.domainStateValid, "Settled camp-only outing does not validate.");
            var restarted=Restart(run,out _);Need(restarted.ExplorationProgress.XpPolicyVersion==1&&restarted.ExplorationProgress.AwardedXp==0,"Camping policy/XP changed after actual restart");
        }

        static void RunResources(string name, int initialFatigue, string[] activities, int[] expectedFatigue)
        {
            var run = Fresh(initialFatigue); var life = Progression(run);
            int expectedBudget = initialFatigue < 30 ? 100 : initialFatigue < 60 ? 80 : initialFatigue < 80 ? 50 : 20;
            var row = new ResourceCase { name = name, initialFatigue = initialFatigue,
                initialBudget = run.PlayerState.EnergyBudgetCurrent, activities = activities };
            report.resources.Add(row);
            Need(row.initialBudget == expectedBudget, "Actual fatigue-boundary budget differs.");
            for (int i = 0; i < 4; i++) Need(life.Plan.TrySetSlot(i, activities[i], out _), "Cannot set resource fixture.");
            Need(life.TryConfirmPlan(out var confirmFailure), "Cannot confirm resource fixture: " + confirmFailure);
            int energy = expectedBudget;
            for (int i = 0; i < 4; i++)
            {
                Need(life.TryApplySlot(life.Plan, i, out _, out var failure), "Cannot pay resource fixture: " + failure);
                energy -= definition.Resolve(catalog, activities[i]).EnergyCost;
                row.fatigueAfterEach.Add(run.PlayerState.Fatigue);
                row.energyAfterEach.Add(run.PlayerState.EnergyBudgetCurrent);
                Need(run.PlayerState.Fatigue == expectedFatigue[i], "Fatigue clamp order differs for " + name + " slot" + i);
                Need(run.PlayerState.EnergyBudgetCurrent == energy, "Rest refunded current-plan energy for " + name);
            }
            row.finalFatigue = run.PlayerState.Fatigue; row.finalEnergy = run.PlayerState.EnergyBudgetCurrent;
            Need(life.TryStartNextPlan(life.Plan, out var nextFailure), "Next resource fixture plan failed: " + nextFailure);
            row.nextPlanEnergy = run.PlayerState.EnergyBudgetCurrent;
            Need(row.nextPlanEnergy == 100, "Recovered fatigue did not refresh next-plan energy to100.");
        }

        [Serializable] public sealed class PolicyCase
        {
            public string name, lastOutcome, scope="Owned deterministic one-field domain sequence. Synthetic initial stats; actual movement/encounter/combat/rest APIs. No physical UI or natural-player probability claim.";
            public int initialStat,totalHours,execSum,moved,uniqueMoves,camps,encounters,materials,currentXp,movementCapacity,exactMovementXp,normalizedMovementXp,activeXp,settledXp,discardedXp;
            public double tilesPerDay,elapsed,walkingHours,restHours,escapeHours,combatHours,movementPaddingHours,restPaddingHours;
            public bool valid,roundTrip,lifeRestored,midwayResume;
        }
        [Serializable] public sealed class QuoteCase
        {
            public int stateDerivedXp,quotedXp,paidXp;
            public bool actualApiQuoteAccepted,settled,serialized,deserialized,upgraded,lifeRestored;
            public string scope="Synthetic mismatched numeric quote through public domain APIs; not the production UI path, a cheat demonstration or Owner-save manipulation.";
        }
        static void RunPolicyCases()
        {
            foreach(int value in new[]{10,25,50,100})foreach(int hours in new[]{72,96})
            { RunWalk("patrol",value,hours);RunWalk("frontier",value,hours); }
            foreach(int hours in new[]{72,96})RunWalk("late-camp-padding",100,hours);
            foreach(int hours in new[]{72,96}){RunWalk("early-return",10,hours);RunWalk("faint-wrong-axis",10,hours);}

        }
        static RunState BeginOwned(int value,int hours,out HalfMonthXpProgression life)
        {
            var run=Fresh();
            foreach(var stat in run.PlayerState.Stats)JsonUtility.FromJsonOverwrite("{\"value\":"+value+",\"xp\":0}",stat);
            life=Progression(run);
            for(int slot=0;slot<4;slot++)Need(life.Plan.TrySetSlot(slot,slot==0?ExplorationSlotSession.ActivityId:Rest,out _),"Owned policy plan");
            run.SetLifeProgress(life.CaptureState(),0,false);
            Need(TrustQuestService.TrySetExplorationTarget(run,0,"W1",out var reason),"Owned W1 target: "+reason);
            Need(life.TryConfirmPlan(out _),"Confirm owned policy plan");run.SetLifeProgress(life.CaptureState(),0,false);
            Need(ManualExplorationSession.Begin(run,0,hours,out reason),"Begin actual manual route: "+reason);
            return run;
        }
        static int Candidate(int moved,int capacity)=>Math.Min(24,(int)(24L*moved/capacity));
        static int HourXp(double hours,int total)=>Math.Min(24,Math.Max(0,(int)Math.Floor(24*hours/total+1e-9)));
        static void RunWalk(string mode,int value,int hours)
        {
            var run=BeginOwned(value,hours,out var life);var s=run.ExplorationProgress;
            var row=new PolicyCase{name=mode+"-"+value+"-"+hours,initialStat=value,totalHours=hours,execSum=3*value,tilesPerDay=s.TilesPerDay};
            report.routes.Add(row);
            var first=new Vector2Int(s.MapState.TileX,s.MapState.TileY);var second=FindNeighbor(s.MapState,first);
            bool ended=false;
            for(int guard=0;guard<8000;guard++)
            {
                Need(ExplorationProgressState.Validate(run),"Actual policy route invalid "+row.name);
                if(s.IsFinished){ended=true;break;}
                if(s.EncounterPending)
                {
                    if(mode=="faint-wrong-axis")
                    {
                        double beforeFight=s.ElapsedHours;
                        Need(ExplorationSlotSession.BeginCombat(run,out _,out var fightWhy),"Actual wrong-axis encounter: "+fightWhy);
                        row.combatHours+=s.ElapsedHours-beforeFight;continue;
                    }
                    double before=s.ElapsedHours;Need(ExplorationSlotSession.TryEscape(run,out _,out var why),"Real encounter escape: "+why);
                    double spent=s.ElapsedHours-before;row.escapeHours+=Math.Min(.25,spent);row.combatHours+=Math.Max(0,spent-.25);continue;
                }
                if(s.InCombat)
                {
                    Need(ExplorationSlotSession.RestoreCombat(run,out var battle,out var why),"Real battle replay: "+why);
                    if(battle.IsFinished)Need(ExplorationSlotSession.CompleteCombat(run,out why),"Real battle finish: "+why);
                    else if(battle.AwaitingAdvance)Need(ExplorationSlotSession.AdvanceCombatTurn(run,out why),"Real battle advance: "+why);
                    else
                    {
                        var chosen=mode=="faint-wrong-axis"?(CombatAxis)(((int)battle.CurrentAction.Axis+1)%3):battle.CurrentAction.Axis;
                        Need(ExplorationSlotSession.DecideCombat(run,battle.TurnIndex,chosen,-1,out _,out why),"Real combat choice: "+why);
                    }
                    continue;
                }
                Need(s.Phase==ExplorationPhase.Moving,"Unexpected real phase");
                if(!row.midwayResume&&s.MovedTiles>=20)
                {run=Restart(run,out life);s=run.ExplorationProgress;row.midwayResume=true;Need(s.XpPolicyVersion==1,"Midway restart lost applied policy");}
                if(mode=="early-return"&&s.MovedTiles>=40)
                {
                    bool returned=false;
                    foreach(var d in Directions)if(ManualExplorationSession.IsVillageReturnStep(run,d.x,d.y))
                    {Need(ManualExplorationSession.ReturnThroughVillageExit(run,d.x,d.y,out _),"Actual village boundary return");returned=true;break;}
                    if(returned)continue;
                }
                if(s.CurrentMargin<=0 || mode=="late-camp-padding"&&s.TotalHours-s.ElapsedHours<5.5)
                {
                    double before=s.ElapsedHours;int count=s.CampCount;
                    Need(ExplorationSlotSession.Camp(run,out var why),"Actual route camp: "+why);
                    double spent=s.ElapsedHours-before;
                    if(s.CampCount==count+1)row.restHours+=spent;else row.restPaddingHours+=spent;
                    continue;
                }
                Vector2Int current=new Vector2Int(s.MapState.TileX,s.MapState.TileY),direction;
                if(mode=="early-return"&&s.MovedTiles>=40)direction=VillageExitStep(s.MapState,current);
                else if(mode=="patrol"||mode=="early-return")direction=(current==first?second:first)-current;
                else direction=FrontierStep(s.MapState,current);
                double previous=s.ElapsedHours;int previousMoves=s.MovedTiles;
                Need(ManualExplorationSession.Move(run,direction.x,direction.y,out var moveWhy),"Actual route move: "+moveWhy);
                double delta=s.ElapsedHours-previous;
                if(s.MovedTiles>previousMoves)row.walkingHours+=delta;
                else if(s.IsFinished)row.movementPaddingHours+=delta;
                else Need(s.EncounterPending&&delta==0,"Rejected movement consumed unclassified time");
            }
            Need(ended,"Actual policy route failed to terminate");
            row.moved=s.MovedTiles;row.uniqueMoves=s.MapState.SurveyedCells.Count-1;row.camps=s.CampCount;row.encounters=s.EncounterCount;
            row.materials=s.CollectedQuantity;row.elapsed=s.ElapsedHours;row.currentXp=s.AwardedXp;row.lastOutcome=s.LastOutcome.ToString();
            if(mode=="early-return")Need(s.ElapsedHours<hours&&s.MovedTiles>=40&&s.MovedTiles<=48,"Actual partial return must retain partial clock");
            if(mode=="faint-wrong-axis")Need(s.LastOutcome==CombatOutcome.Faint,"Actual wrong-axis route must end in faint");
            row.movementCapacity=(int)((long)hours*(510+3*row.execSum)/240);
            row.normalizedMovementXp=Candidate(row.moved,row.movementCapacity);
            row.exactMovementXp=HourXp(row.walkingHours,hours);
            row.activeXp=HourXp(row.walkingHours+row.combatHours+row.escapeHours,hours);
            Need(Math.Abs(row.walkingHours-row.moved*24/row.tilesPerDay)<1e-6,"Walking time accounting differs");
            Need(Math.Abs(row.elapsed-row.walkingHours-row.combatHours-row.escapeHours-row.restHours-row.restPaddingHours-row.movementPaddingHours)<1e-6,"Actual elapsed buckets differ");
            Need(row.moved<=row.movementCapacity&&row.normalizedMovementXp>=row.exactMovementXp&&row.normalizedMovementXp-row.exactMovementXp<=1,"Candidate normalized boundary differs");
            Need(row.currentXp==row.normalizedMovementXp,"Applied production XP differs from independent whole-step formula");
            Need(life.Settlement.TryResolveExplorationSlot(run,out _),"Applied owner-bound route resolve");
            Need(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Actual current route settlement");
            row.settledXp=receipt.TotalAwardedXp;row.discardedXp=(int)receipt.StatChanges.Sum(x=>x.DiscardedXp);
            run.SetLifeProgress(life.CaptureState(),0,false);Need(ExplorationSlotSession.MarkSettled(run,out _),"Actual current route settle mark");
            row.valid=ExplorationProgressState.Validate(run);Need(row.valid,"Paid applied route invalid");
            var outcome=run.LifeProgress.Settlement.ExplorationOutcomes.Single(x=>x.SlotIndex==s.SlotIndex);
            Need(outcome.XpPolicyVersion==1&&outcome.SourceMovedTiles==s.MovedTiles&&outcome.SourceTotalHours==s.TotalHours&&outcome.SourceExecution==s.FrozenExecution,"Applied route provenance differs");
            string paid=PlayerKey(run);Need(!life.TryApplySlot(life.Plan,s.SlotIndex,out _,out _)&&PlayerKey(run)==paid,"Applied route duplicate payment changed player");
            RoundTripCurrent(run,out row.roundTrip,out row.lifeRestored);
        }
        static void RoundTripCurrent(RunState run,out bool jsonValid,out bool restored)
        {
            jsonValid=RunStateJsonSerializer.TrySerialize(run,out var json)&&RunStateJsonSerializer.TryDeserialize(json,out var copy)&&copy.TryUpgradeLegacyVersion();
            Need(jsonValid,"Actual current state must serialize and upgrade");
            restored=false;
            if(!jsonValid)return;
            Need(RunStateJsonSerializer.TryDeserialize(json,out var again)&&again.TryUpgradeLegacyVersion(),"Second current decode");
            restored=RestoreCurrent(again);Need(restored,"Actual current outcome must restore");
        }
        static bool RestoreCurrent(RunState run)=>HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,run.LifeProgress,definition.CreatePolicy(),
            id=>definition.Resolve(catalog,id),out _,out _);
        static readonly Vector2Int[] Directions={Vector2Int.right,Vector2Int.up,Vector2Int.left,Vector2Int.down};
        static bool Walkable(ExplorationMapState map,Vector2Int p)=>p.x>=0&&p.y>=0&&p.x<ExplorationPreviewMap.Width&&p.y<ExplorationPreviewMap.Height&&
            ExplorationPreviewMap.IsWalkable(map.Field,p.x,p.y,map.LayoutVersion);
        static Vector2Int FindNeighbor(ExplorationMapState map,Vector2Int p)
        { foreach(var d in Directions)if(Walkable(map,p+d))return p+d;throw new InvalidOperationException("No real adjacent patrol tile"); }
        static Vector2Int VillageExitStep(ExplorationMapState map,Vector2Int start)
        {
            var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0)
            {
                var p=queue.Dequeue();foreach(var d in Directions)
                {
                    var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;
                    first[next]=p==start?d:first[p];
                    if(ExplorationPreviewMap.IsExitCell(map.Field,next.x,next.y,out var exit)&&ExplorationPreviewMap.TryExit(map.Field,exit,out var destination)&&destination==PreviewMapId.Village)return first[next];
                    queue.Enqueue(next);
                }
            }
            throw new InvalidOperationException("No real route to village exit");
        }
        static Vector2Int FrontierStep(ExplorationMapState map,Vector2Int start)
        {
            var known=new HashSet<string>(map.SurveyedCells);var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0)
            {
                var p=queue.Dequeue();foreach(var d in Directions)
                {
                    var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;
                    first[next]=p==start?d:first[p];
                    if(!known.Contains(ExplorationMapState.CellKey(map.FieldId,next.x,next.y)))return first[next];
                    queue.Enqueue(next);
                }
            }
            return FindNeighbor(map,start)-start;
        }
        [Serializable] public sealed class ControlCase
        { public string name, detail; public int checks, beforeVersion, afterVersion, xpBefore, xpAfter; public bool passed, playerUnchanged, roundTrip, lifeRestored; }
        [Serializable] public sealed class BoundaryCase
        { public int executionSum, totalHours, capacity, maximumXp, movesChecked; }
        static void BoundaryArithmetic()
        {
            int before=report.checks;
            foreach(int sum in Enumerable.Range(30,271))foreach(int hours in new[]{72,96})
            {
                int expectedCapacity=(int)((long)hours*(510+3*sum)/240);
                Need(ExplorationXpPolicy.TryCalculateCapacity(sum/3.0,hours,out int capacity)&&capacity==expectedCapacity,"Production capacity arithmetic");
                int last=-1;
                for(int moved=0;moved<=capacity;moved++)
                {
                    Need(ExplorationXpPolicy.TryCalculateManual(sum/3.0,hours,moved,out int xp),"Production helper rejects legal contribution");
                    Need(xp==Math.Min(24,(int)(24L*moved/capacity))&&xp>=last&&xp>=0&&xp<=24,"Production XP monotonic/conservation");
                    last=xp;
                }
                Need(last==24,"Whole-step capacity must reach24");
                report.boundaries.Add(new BoundaryCase{executionSum=sum,totalHours=hours,capacity=capacity,maximumXp=last,movesChecked=capacity+1});
            }
            foreach(double invalid in new[]{double.NaN,double.NegativeInfinity,double.PositiveInfinity,9.9,100.1,10.1})
                Need(!ExplorationXpPolicy.TryCalculateCapacity(invalid,72,out _),"Invalid frozen execution accepted");
            Need(!ExplorationXpPolicy.TryCalculateCapacity(10,0,out _)&&!ExplorationXpPolicy.TryCalculateCapacity(10,int.MaxValue,out _),"Invalid total hours accepted");
            Need(!ExplorationXpPolicy.TryCalculateManual(10,72,-1,out _)&&!ExplorationXpPolicy.TryCalculateManual(10,72,181,out _)&&
                !ExplorationXpPolicy.TryCalculateManual(10,72,int.MaxValue,out _),"Invalid move count accepted");
            using(var hash=System.Security.Cryptography.SHA256.Create())
                Need(BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(ExplorationXpPolicy.Definition))).Replace("-","").ToLowerInvariant()==ExplorationXpPolicy.ManualPolicyHash,"Definition fingerprint differs");
            report.controls.Add(new ControlCase{name="production-policy-arithmetic",checks=report.checks-before,passed=true,detail="542 frozen execution-sum/duration boundaries and190961 successful-move values; actual compiled helper called."});
        }

        static string PlayerKey(RunState run)=>JsonUtility.ToJson(run.PlayerState);
        static string Save(RunState run)
        {Need(RunStateJsonSerializer.TrySerialize(run,out var json),"Serialize owned applied-policy fixture");return json;}
        static RunState Read(string json)
        {Need(RunStateJsonSerializer.TryDeserialize(json,out var run)&&run.TryUpgradeLegacyVersion(),"Decode/upgrade applied-policy fixture");return run;}
        static bool RestoreWithCoreBaseline(RunState run,out HalfMonthXpProgression life,out string reason)
        {
            life=null;
            if(!CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out var baseline,out reason))return false;
            return HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,
                run.LifeProgress,definition.CreatePolicy(),id=>definition.Resolve(catalog,id),out life,out reason,
                LifeResourceCheckpoint.AllowsCoreResourceChanges(run,run.LifeProgress),baseline);
        }
        static RunState Restart(RunState run,out HalfMonthXpProgression life)
        {
            string player=PlayerKey(run);var copy=Read(Save(run));
            Need(player==PlayerKey(copy),"Restart changed player resources/XP");
            Need(RestoreWithCoreBaseline(copy,out life,out var why),"Restart life: "+why);return copy;
        }
        static void FinishCamping(RunState run)
        {int guard=0;while(!run.ExplorationProgress.IsFinished){Need(++guard<=16,"Camp did not finish");Need(ExplorationSlotSession.Camp(run,out _),"Actual camp");}}
        static void Pay(RunState run,HalfMonthXpProgression life)
        {
            var s=run.ExplorationProgress;int xp=s.AwardedXp,slot=s.SlotIndex;
            Need(life.Settlement.TryResolveExplorationSlot(run,out var failure),"Strict owner-bound exploration resolve: "+failure);
            Need(life.Settlement.TryResolveExplorationSlot(run,out _),"Owner-bound resolve idempotency before payment");
            Need(life.TryApplySlot(life.Plan,slot,out var receipt,out failure),"Applied exploration payment: "+failure);
            Need(receipt.TotalAwardedXp==xp,"Receipt differs from source-derived XP");
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            var outcome=run.LifeProgress.Settlement.ExplorationOutcomes.Single(x=>x.SlotIndex==slot);
            Need(outcome.XpPolicyVersion==s.XpPolicyVersion&&outcome.AwardedXp==xp,"Cause policy/XP missing");
            if(s.XpPolicyVersion==1)Need(outcome.SourceRunId==run.RunId&&outcome.SourceHalfMonth==s.HalfMonthOffset&&
                outcome.SourceMovedTiles==s.MovedTiles&&outcome.SourceTotalHours==s.TotalHours&&outcome.SourceExecution==s.FrozenExecution,"Movement causes not frozen");
            Need(ExplorationSlotSession.MarkSettled(run,out _),"Mark paid exploration settled");
            string paid=PlayerKey(run);
            Need(!life.TryApplySlot(life.Plan,slot,out _,out _)&&PlayerKey(run)==paid,"Duplicate payment changed player");
            Need(!life.Settlement.TryResolveExplorationSlot(run,out _)&&PlayerKey(run)==paid,"Settled source resolved again");
        }
        static RunState CreatePlan(string[] activities,out HalfMonthXpProgression life)
        {
            var run=Fresh();life=Progression(run);
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,activities[i],out _),"Set multi-plan activity");
            run.SetLifeProgress(life.CaptureState(),0,false);
            for(int i=0;i<4;i++)if(activities[i]==ExplorationSlotSession.ActivityId)
                Need(TrustQuestService.TrySetExplorationTarget(run,i,"W1",out _),"Set multi-plan region");
            Need(life.TryConfirmPlan(out _),"Confirm multi-plan");run.SetLifeProgress(life.CaptureState(),0,false);return run;
        }
        static void ReturnAfterPatrol(RunState run,int moves)
        {
            var s=run.ExplorationProgress;var first=new Vector2Int(s.MapState.TileX,s.MapState.TileY);var second=FindNeighbor(s.MapState,first);
            for(int guard=0;guard<4000&&!s.IsFinished;guard++)
            {
                if(s.EncounterPending){Need(ExplorationSlotSession.TryEscape(run,out _,out _),"Multi-route escape");continue;}
                if(s.InCombat)
                {
                    Need(ExplorationSlotSession.RestoreCombat(run,out var battle,out _),"Multi-route replay");
                    if(battle.IsFinished)Need(ExplorationSlotSession.CompleteCombat(run,out _),"Multi-route combat end");
                    else if(battle.AwaitingAdvance)Need(ExplorationSlotSession.AdvanceCombatTurn(run,out _),"Multi-route advance");
                    else Need(ExplorationSlotSession.DecideCombat(run,battle.TurnIndex,battle.CurrentAction.Axis,-1,out _,out _),"Multi-route decision");
                    continue;
                }
                if(s.CurrentMargin<=0){Need(ExplorationSlotSession.Camp(run,out _),"Multi-route rest");continue;}
                if(s.MovedTiles>=moves)
                {
                    bool returned=false;foreach(var d in Directions)if(ManualExplorationSession.IsVillageReturnStep(run,d.x,d.y))
                    {Need(ManualExplorationSession.ReturnThroughVillageExit(run,d.x,d.y,out _),"Multi-route village return");returned=true;break;}
                    if(returned)continue;
                }
                var current=new Vector2Int(s.MapState.TileX,s.MapState.TileY);
                var direction=s.MovedTiles>=moves?VillageExitStep(s.MapState,current):(current==first?second:first)-current;
                Need(ManualExplorationSession.Move(run,direction.x,direction.y,out _),"Multi-route move");
            }
            Need(s.IsFinished,"Multi-route did not finish");
        }
        static void MultipleOutingsAndWages()
        {
            int before=report.checks;
            var run=CreatePlan(new[]{ExplorationSlotSession.ActivityId,ExplorationSlotSession.ActivityId,Rest,Rest},out var life);
            Need(ManualExplorationSession.Begin(run,0,72,out _),"First multi outing");ReturnAfterPatrol(run,40);Pay(run,life);
            int oldXp=run.LifeProgress.Settlement.ExplorationOutcomes[0].AwardedXp;
            Need(oldXp>0,"First multi outing must earn movement XP");
            run=Restart(run,out life);Need(ManualExplorationSession.Begin(run,1,96,out _),"Second multi outing");
            Need(run.ExplorationProgress.XpPolicyVersion==1,"Second outing policy");FinishCamping(run);Pay(run,life);
            Need(run.LifeProgress.Settlement.ExplorationOutcomes.Count==2&&
                run.LifeProgress.Settlement.ExplorationOutcomes[0].AwardedXp==oldXp&&
                run.LifeProgress.Settlement.ExplorationOutcomes[1].AwardedXp==0,"Previous cause lost after Progress replacement");
            string multiple=Save(run);File.WriteAllText(Review+"/policy1-two-outing-fixture.json",multiple);
            Reject(ChangeOutcome(multiple,0,o=>ReplaceField(o,"sourceMovedTiles","0")),"historical policy1 cause changes derived XP");
            run=Restart(run,out life);
            for(int slot=2;slot<4;slot++){Need(life.TryApplySlot(life.Plan,slot,out _,out _),"Remaining rest payment");run.SetLifeProgress(life.CaptureState(),0,false);}
            Need(life.TryStartNextPlan(life.Plan,out _),"Next half after two applied outings");
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);run=Restart(run,out life);
            Need(run.HalfMonthIndex==1&&life.Settlement==null,"Next-half progression mismatch");

            var wageRun=CreatePlan(new[]{ExplorationSlotSession.ActivityId,"ACT_WORK_HERBALIST_DRY_HERBS",Rest,Rest},out var wageLife);
            int promised=wageLife.Settlement.ResourceChanges[1].GoldDelta;
            Need(ManualExplorationSession.Begin(wageRun,0,72,out _),"Wage projection outing");FinishCamping(wageRun);Pay(wageRun,wageLife);
            wageRun=Restart(wageRun,out wageLife);
            Need(wageLife.Settlement.ResourceChanges[1].GoldDelta==promised,"Lower actual XP changed already promised wages");
            Need(wageLife.TryApplySlot(wageLife.Plan,1,out var wageReceipt,out _)&&wageReceipt.ResourceChange.GoldDelta==promised,"Pay frozen wage projection");
            wageRun.SetLifeProgress(wageLife.CaptureState(),0,false);Restart(wageRun,out _);
            report.controls.Add(new ControlCase{name="multiple-outings-next-half-and-wage-projection",checks=report.checks-before,passed=true,roundTrip=true,lifeRestored=true,detail="Two real outings replace Progress while older policy1 cause remains checked; next half works; original24XP wage projection retained."});
        }
        static void AtomicityAndQuotes()
        {
            int before=report.checks;var run=BeginOwned(10,72,out var life);string active=JsonUtility.ToJson(run);
            Need(!life.Settlement.TryResolveExplorationSlot(run,out _)&&JsonUtility.ToJson(run)==active,"Unfinished source mutated on rejection");
            var other=BeginOwned(10,72,out _);FinishCamping(other);
            Need(!life.Settlement.TryResolveExplorationSlot(other,out _)&&JsonUtility.ToJson(run)==active,"Cross-runtime owner accepted");
            FinishCamping(run);string beforeResolve=PlayerKey(run);
            Need(life.Settlement.TryResolveExplorationSlot(run,out _)&&PlayerKey(run)==beforeResolve,"Resolve paid XP before ApplySlot");
            run.SetLifeProgress(life.CaptureState(),0,false);string resolved=Save(run);
            Need(!life.Settlement.TryResolveExplorationSlot(0,24,out _)&&PlayerKey(run)==beforeResolve,"Numeric path overwrote policy1 result");
            run=Restart(run,out life);Pay(run,life);Need(run.ExplorationProgress.AwardedXp==0,"Stationary result changed after resolved restart");Restart(run,out _);
            foreach(int quote in new[]{0,12,24})
            {
                var numeric=BeginOwned(10,72,out var nl);FinishCamping(numeric);
                bool accepted=nl.Settlement.TryResolveExplorationSlot(0,quote,out _);
                numeric.SetLifeProgress(nl.CaptureState(),0,false);
                string raw=JsonUtility.ToJson(numeric);string snapshot=PlayerKey(numeric);
                if(accepted)
                {
                    Need(!RunStateJsonSerializer.TrySerialize(numeric,out _)&&PlayerKey(numeric)==snapshot,"Mixed policy1 progress/policy0 quote serialized");
                    Reject(raw,"mixed policy1 source with numeric policy0 quote"+quote);
                }
                else Need(PlayerKey(numeric)==snapshot&&RunStateJsonSerializer.TrySerialize(numeric,out _),"Rejected numeric call damaged unresolved valid source");
                report.settlementCrosschecks.Add(new QuoteCase{stateDerivedXp=0,quotedXp=quote,actualApiQuoteAccepted=accepted,serialized=false,
                    scope="Old numeric compatibility API; accepted policy0 quotes cannot pass save boundaries against policy1. Runtime rejection is also safe. Native flow uses owner-bound overload."});
            }
            // A low-level old generic payment cannot become a valid new-policy checkpoint without resolution.
            var generic=BeginOwned(10,72,out var gl);FinishCamping(generic);
            string genericBefore=PlayerKey(generic);bool genericPaid=gl.TryApplySlot(gl.Plan,0,out _,out _);generic.SetLifeProgress(gl.CaptureState(),0,false);
            if(genericPaid)
            {
                Need(!RunStateJsonSerializer.TrySerialize(generic,out _),"Unresolved policy1 generic payment serialized");
                Reject(JsonUtility.ToJson(generic),"missing movement-resolution receipt");
            }
            else Need(PlayerKey(generic)==genericBefore&&RunStateJsonSerializer.TrySerialize(generic,out _),"Rejected unresolved payment damaged valid source");
            report.controls.Add(new ControlCase{name="owner-resolve-idempotency-and-numeric-compatibility-boundary",checks=report.checks-before,passed=true,playerUnchanged=true,roundTrip=true,detail="Normal runtime must use owner-bound resolver before payment. Old numeric API only creates policy0 and cannot validate against policy1. Generic old API payment possible="+genericPaid+"; its missing cause is rejected at both save boundaries, not represented as an atomic normal UI transaction."});
        }
        static void LegacyCases()
        {
            foreach(string name in new[]{"active","completed"})
            {
                int before=report.checks;string path=Review+"/legacy25-"+name+"-exploration.json";
                Need(File.Exists(path),"Required genuine old-source owned fixture missing: "+path);
                string source=File.ReadAllText(path);Need(Value(source,"saveVersion")=="25","Genuine old-source fixture must be Save25");
                Need(!Value(source,"explorationProgress").Contains("xpPolicyVersion"),"Legacy fixture unexpectedly contains new policy field");
                Need(RunStateJsonSerializer.TryDeserialize(source,out var run)&&run.SaveVersion==25,"Raw genuine Save25 rejected");
                string player=PlayerKey(run);int xp=run.ExplorationProgress.AwardedXp;
                Need(run.ExplorationProgress.XpPolicyVersion==0&&run.TryUpgradeLegacyVersion()&&run.SaveVersion==26&&
                    run.ExplorationProgress.XpPolicyVersion==0&&run.ExplorationProgress.AwardedXp==xp&&PlayerKey(run)==player,"Save25→26 changed old time contract/player");
                Need(RestoreWithCoreBaseline(run,out var life,out var why),"Legacy exploration life restore: "+why);
                if(name=="active")
                {Need(xp==4&&run.ExplorationProgress.ElapsedHours==12,"Old active clock fixture changed");FinishCamping(run);Need(run.ExplorationProgress.AwardedXp==24,"Old active camping stopped using time policy");Pay(run,life);}
                else Need(xp==24&&run.ExplorationProgress.IsSettled,"Old completed reward changed");
                run=Restart(run,out _);
                report.legacyCases.Add(new ControlCase{name="genuine-save25-"+name,checks=report.checks-before,beforeVersion=25,afterVersion=26,xpBefore=xp,xpAfter=run.ExplorationProgress.AwardedXp,passed=true,playerUnchanged=true,roundTrip=true,lifeRestored=true,detail="Exported by owned old-source Save25 clone; not a synthetic label downgrade and not an Owner save."});
                string legacyProgress=Value(source,"explorationProgress");
                string injected=AppendField(AppendField(AppendField(legacyProgress,"xpPolicyVersion","1"),"xpPolicyId","\""+ExplorationXpPolicy.ManualPolicyId+"\""),"xpPolicyHash","\""+ExplorationXpPolicy.ManualPolicyHash+"\"");
                Reject(ReplaceField(source,"explorationProgress",injected),"new movement policy hidden in old Save25 envelope");
            }
            int coreBefore=report.checks;
            string coreSource=File.ReadAllText("D:/unity/project/UDT3/Review/core_xp_apply_20261031/pending-reward-fixture.json");
            Need(Value(coreSource,"saveVersion")=="25","Positive Core fixture must be genuine Save25");
            Need(RunStateJsonSerializer.TryDeserialize(coreSource,out var core),"Genuine positive Core Save25 fixture rejected");
            string corePlayer=PlayerKey(core),ledger=JsonUtility.ToJson(core.CoreXpRewards);int count=core.CoreXpRewards.Receipts.Count;
            Need(count>0&&core.CoreXpRewards.PendingPresentation?.TotalXp==24,"Positive pending C02 fixture unavailable");
            Need(core.TryUpgradeLegacyVersion()&&core.SaveVersion==26&&PlayerKey(core)==corePlayer&&JsonUtility.ToJson(core.CoreXpRewards)==ledger,"Core migration changed positive receipt/player");
            core=Restart(core,out _);Need(core.CoreXpRewards.Receipts.Count==count&&core.CoreXpRewards.PendingPresentation?.TotalXp==24,"Core pending presentation lost/repaid");
            Need(CoreXpRewardService.TryAcknowledge(core,"EV_CORE_C02",out _),"Migrated pending C02 ACK rejected");
            Need(PlayerKey(core)==corePlayer&&core.CoreXpRewards.Receipts.Count==count,"ACK repaid migrated Core");core.SetLifeProgress(core.LifeProgress,core.HalfMonthIndex,false);Restart(core,out _);
            report.legacyCases.Add(new ControlCase{name="genuine-save25-positive-pending-core",checks=report.checks-coreBefore,beforeVersion=25,afterVersion=26,xpBefore=24,xpAfter=24,passed=true,playerUnchanged=true,roundTrip=true,lifeRestored=true});
        }
        static void CorruptionCases()
        {
            var run=BeginOwned(10,72,out var life);ReturnAfterPatrol(run,40);Pay(run,life);string source=Save(run);
            File.WriteAllText(Review+"/policy1-positive-fixture.json",source);
            string progress=Value(source,"explorationProgress");
            foreach(string field in new[]{"xpPolicyVersion","xpPolicyId","xpPolicyHash"})
                Reject(ReplaceField(source,"explorationProgress",RemoveField(progress,field)),"missing Progress "+field);
            foreach(var change in new[]{new[]{"xpPolicyVersion","true"},new[]{"xpPolicyVersion","2147483648"},new[]{"xpPolicyHash","\"wrong\""},
                new[]{"xpPolicyId","null"},new[]{"execution","10.1"},new[]{"movedTiles","2147483648"},new[]{"elapsedHours","0"}})
                Reject(ReplaceField(source,"explorationProgress",ReplaceField(progress,change[0],change[1])),"invalid Progress "+change[0]+"="+change[1]);
            Reject(ReplaceField(source,"explorationProgress",AppendField(progress,"xpPolicyVersion","1")),"duplicate Progress policy field");
            foreach(string field in new[]{"xpPolicyVersion","xpPolicyId","xpPolicyHash","sourceRunId","sourceHalfMonth","sourceMovedTiles","sourceTotalHours","sourceExecution"})
                Reject(ChangeOutcome(source,0,o=>RemoveField(o,field)),"missing Outcome "+field);
            foreach(var change in new[]{new[]{"xpPolicyVersion","true"},new[]{"xpPolicyVersion","2147483648"},new[]{"xpPolicyHash","\"wrong\""},
                new[]{"sourceRunId","\"different-owner\""},new[]{"sourceHalfMonth","1"},new[]{"sourceMovedTiles","0"},
                new[]{"sourceTotalHours","96"},new[]{"sourceExecution","10.1"}})
                Reject(ChangeOutcome(source,0,o=>ReplaceField(o,change[0],change[1])),"invalid Outcome "+change[0]);
            Reject(ChangeOutcome(source,0,o=>AppendField(o,"sourceExecution",Value(o,"sourceExecution"))),"duplicate cause field");
            Reject(ChangeOutcome(source,0,o=>ReplaceField(o,"confirmedInput",ReplaceField(Value(o,"confirmedInput"),"primaryXp","5"))),"policy1 original projection altered");
            string before=PlayerKey(run);JsonUtility.FromJsonOverwrite("{\"xpPolicyHash\":\"wrong\"}",run.ExplorationProgress);
            Need(!RunStateJsonSerializer.TrySerialize(run,out _)&&PlayerKey(run)==before,"Corrupt source serialized or changed player");
        }
        static void Reject(string json,string reason)
        {
            bool accepted=RunStateJsonSerializer.TryDeserialize(json,out var run)&&run.TryUpgradeLegacyVersion();
            Need(!accepted,"Malformed applied-policy payload accepted: "+reason);
            report.rejectedPayloads++;report.mutations.Add(new ControlCase{name=reason,passed=true,detail="Raw deserialize/upgrade rejected; source fixture was not mutated."});
        }
        static string ChangeOutcome(string json,int index,Func<string,string> change)
        {var outcomes=ArrayItems(Value(json,"explorationOutcomes"));Need(index>=0&&index<outcomes.Count,"Outcome corruption index");outcomes[index]=change(outcomes[index]);return ReplaceField(json,"explorationOutcomes","["+string.Join(",",outcomes)+"]");}
        static string AppendField(string json,string key,string value)=>json.Substring(0,json.LastIndexOf('}'))+",\""+key+"\":"+value+"}";
        static List<string> ArrayItems(string json)
        {
            var result=new List<string>();int index=1;
            while(index<json.Length-1)
            {
                while(index<json.Length&&(char.IsWhiteSpace(json[index])||json[index]==','))index++;
                if(index>=json.Length||json[index]==']')break;
                int start=index,depth=0;bool quoted=false,escape=false;
                for(;index<json.Length;index++)
                {
                    char c=json[index];if(quoted){if(escape)escape=false;else if(c=='\\')escape=true;else if(c=='\"')quoted=false;continue;}
                    if(c=='\"'){quoted=true;continue;}if(c=='{'||c=='[')depth++;
                    else if(c=='}'||c==']'){depth--;if(depth==0){index++;break;}}
                }
                result.Add(json.Substring(start,index-start));
            }
            return result;
        }
        static string Value(string json,string key){Bounds(json,key,out _,out int valueStart,out int end);return json.Substring(valueStart,end-valueStart).Trim();}
        static string ReplaceField(string json,string key,string value){Bounds(json,key,out _,out int start,out int end);return json.Substring(0,start)+value+json.Substring(end);}
        static string RemoveField(string json,string key){Bounds(json,key,out int start,out _,out int end);while(end<json.Length&&char.IsWhiteSpace(json[end]))end++;if(end<json.Length&&json[end]==',')end++;else{int p=start-1;while(p>=0&&char.IsWhiteSpace(json[p]))p--;if(p>=0&&json[p]==',')start=p;}return json.Substring(0,start)+json.Substring(end);}
        static void Bounds(string json,string key,out int start,out int valueStart,out int end)
        {
            string token="\""+key+"\"";start=json.IndexOf(token,StringComparison.Ordinal);if(start<0)throw new InvalidOperationException("Missing fixture field "+key);
            valueStart=json.IndexOf(':',start)+1;while(char.IsWhiteSpace(json[valueStart]))valueStart++;end=valueStart;bool quoted=false,escape=false;int level=0;
            for(;end<json.Length;end++){char c=json[end];if(quoted){if(escape)escape=false;else if(c=='\\')escape=true;else if(c=='\"')quoted=false;continue;}if(c=='\"'){quoted=true;continue;}if(c=='{'||c=='['){level++;continue;}if(c=='}'||c==']'){if(level==0)break;level--;if(level==0){end++;break;}continue;}if(c==','&&level==0)break;}
        }

    }
}
#endif
