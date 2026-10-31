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
    /// <summary>
    /// Real domain APIs over owned in-memory fixtures. No production asset or Owner save writes.
    /// Host combat/onboarding unlock and physical UI button input are explicitly outside this fixture.
    /// </summary>
    public static partial class ExplorationCurrentAudit
    {
        const string Review = "D:/unity/project/UDT3/Review/exploration_xp_contract_20261031";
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
            public int checks;
            public bool productionChanged, ownerSaveAccess, physicalUiInputExecuted, hostCombatUnlockModeled;
            public string scope = "Actual ManualExplorationSession/ExplorationSlotSession/ExplorationProgressState and HalfMonthXpProgression APIs over fresh, registered, owned in-memory fixtures. Native UI button/coroutine was source-reviewed, not clicked. No Owner saves accessed.";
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
                report.conclusion = "REPRODUCED: actual manual exploration can remain at the initial tile, camp with full composure, and obtain the full24XP with zero movement/encounters by spending72/96h in12/16 camps. Actual slot settlement pays the24XP once. This is a balance-policy finding, not an automatic tuning change.";
                RunPolicyCases();
                report.status = "PASS";
            }
            catch (Exception error) { report.status = "FAIL"; report.failure = error.ToString(); throw; }
            finally { File.WriteAllText(Review + "/actual-api-probe.json", JsonUtility.ToJson(report, true)); }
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
                Need(state.AwardedXp == (int)Math.Floor(24.0 * ((i + 1) * 6) / totalHours + 1e-9),
                    "Actual elapsed-hours XP differs from formula.");
                row.steps.Add(new CampStep { count = state.CampCount, xp = state.AwardedXp,
                    movedTiles = state.MovedTiles, encounters = state.EncounterCount,
                    elapsedHours = state.ElapsedHours, margin = state.CurrentMargin });
            }
            row.camps = state.CampCount; row.movedTiles = state.MovedTiles; row.encounters = state.EncounterCount;
            row.collectedQuantity = state.CollectedQuantity; row.finalXp = state.AwardedXp;
            Need(state.IsFinished && state.ElapsedHours == totalHours && row.finalXp == 24 &&
                row.camps == totalHours / 6, "Stationary camping did not reach full-time/full-XP finish.");
            string finished = JsonUtility.ToJson(state);
            Need(!ExplorationSlotSession.Camp(run, out _) && JsonUtility.ToJson(state) == finished,
                "Finished outing accepted another camp or changed its state.");
            Need(life.Settlement.TryResolveExplorationSlot(0, state.AwardedXp, out var resolveFailure),
                "Cannot resolve real stationary XP: " + resolveFailure);
            Need(life.TryApplySlot(life.Plan, 0, out var receipt, out var applyFailure),
                "Cannot pay actual stationary XP: " + applyFailure);
            row.settledXp = receipt.TotalAwardedXp;
            Need(receipt.TotalAwardedXp == 24 && receipt.StatChanges.Count == 3 &&
                receipt.StatChanges[0].AwardedXp == 4 && receipt.StatChanges[1].AwardedXp == 12 &&
                receipt.StatChanges[2].AwardedXp == 8, "Stationary actual XP vector differs from4/12/8.");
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
    }
}
#endif
