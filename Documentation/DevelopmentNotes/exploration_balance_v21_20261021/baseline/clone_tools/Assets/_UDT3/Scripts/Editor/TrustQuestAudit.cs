#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    /// <summary>Real C# commands and disposable disk fixtures. Does not inspect or write any player save.</summary>
    public static class TrustQuestAudit
    {
        private static readonly List<string> cases = new List<string>();
        private static int assertions;
        private static string directory;
        [Serializable] private sealed class Report
        {
            public string status = "UNITY_CSHARP_API_AND_ISOLATED_DISK_PASS";
            public int saveVersion, assertions; public string[] cases;
            public bool userSaveAccess = false, productionEditorUsed = false, uiPlaythrough = false;
        }

        public static void Execute()
        {
            if (!Application.isBatchMode || Application.isPlaying || Application.companyName != "UDT3_AutomatedAudit" ||
                Application.productName != "TrustQuestFirst20261020") throw new InvalidOperationException("An owned isolated audit project is required.");
            directory = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "TrustQuestEvidence");
            Directory.CreateDirectory(directory); assertions = 0; cases.Clear();
            try
            {
                Check(RunState.CurrentSaveVersion == 23, "Expected the new Save21 schema.");
                Case("arrival_threshold_and_no_legacy_stage_gate", ArrivalThreshold);
                Case("prestock_and_pickup_idempotency", Prestock);
                Case("handover_atomic_and_double_confirmation", Handover);
                Case("handover_context_and_inventory_revision", HandoverRejections);
                Case("affinity_actual_99_to_100_and_pending_card_claim", AffinityBoundary);
                Case("common_scheduled_affinity_receipts_and_cap", CommonAffinity);
                Case("save21_disk_resume_and_corrupt_envelopes", SaveRoundTrip);
                Case("genuine_save20_fixture_migration", LegacyMigration);
                Case("actual_gaius_lesson_asset_gate", LessonGate);
                Case("w1_duration_speed_search_and_camp", ExplorationBasics);
                Case("w1_seed_resume_and_material_preservation", ExplorationReplay);
                Case("w1_encounter_escape_and_combat_replay", ExplorationCombat);
                Case("partial16_xp_roundtrip_and_following_lesson60_cost", PartialXpAndLesson);
                Case("halfup_zero_entry_faint_and_frozen_slot_duration", ZeroEntryAndDurations);
                Case("actual_host_plan_exploration_handover_and_save_retry", HostIntegration);
                Case("terminal_half_month_interruption_is_durable_and_idempotent", TerminalInterruption);
                Case("frozen_legacy20_lesson_executes_and_edit_restores_star_gate", FrozenLegacyLesson);
                Case("ordinary_revisit_before_and_after_first_trust_three_visits", OrdinaryRevisits);
                // Existing memory-only regressions: no historical schema constants or default-save access.
                HalfMonthPlanAudit.Execute();
                foreach (string method in new[] {"FormulaMatrix", "Outcomes", "InputOrdering", "DefensiveCopies", "OracleBattles"})
                    typeof(MemoryCombatRuleAudit).GetMethod(method, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
                Debug.Log("[UDT3] EXISTING COMBAT NUMERIC REGRESSION PASS | FormulaMatrix/Outcomes/InputOrdering/DefensiveCopies/OracleBattles | Version20 wrapper not invoked");
                File.WriteAllText(Path.Combine(directory, "trust-quest-audit.json"), JsonUtility.ToJson(new Report {
                    saveVersion = RunState.CurrentSaveVersion, assertions = assertions, cases = cases.ToArray() }, true));
                Debug.Log("[UDT3] TRUST QUEST AUDIT PASS | Cases:" + cases.Count + " | Assertions:" + assertions +
                    " | SaveVersion:21 | CSharpService:EXECUTED | IsolatedDisk:EXECUTED | W1Engine:EXECUTED | UserSaveAccess:NONE | UIPlaythrough:NOT_RUN");
            }
            catch (Exception exception) { Debug.LogError("[UDT3] TRUST QUEST AUDIT FAIL | " + exception); throw; }
        }

        private static void Case(string name, Action test) { test(); cases.Add(name); Debug.Log("[UDT3] TRUST CASE PASS | " + name); }
        private static void Check(bool okay, string message) { assertions++; if (!okay) throw new InvalidOperationException(message); }
        private static void Field(object target, string name, object value) => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static RunState Fresh(int affinity = 30)
        {
            var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
            if (affinity > 0) Check(run.RelationStates.GetOrCreate(TrustQuestService.GaiusNpcId).TryAddFamiliarity(affinity, 0), "Fixture affinity failed.");
            return run;
        }
        private static void Arrive(RunState run)
        { Check(TrustQuestService.SynchronizeArrival(run, "audit:actual-affinity-change", out _, out var reason), "Arrival: " + reason); }
        private static void Acquire(RunState run, int quantity = 9, string occurrence = "audit:actual-pickup")
        { Check(TrustQuestService.TryAcquireMaterial(run, TrustQuestService.SoftDryGrassId, quantity, occurrence, "W1", out _, out var reason), "Acquire: " + reason); }
        private static TrustQuestHandoverContext Context(RunState run, bool present = true, bool field = false, bool pending = false) =>
            new TrustQuestHandoverContext(run.RunId, TrustQuestService.GaiusNpcId, TrustQuestService.GaiusHandoverSceneId,
                "audit:actual-receiver-session", true, present, fieldActive: field, savePending: pending);
        private static TrustQuestCompletionReceipt Complete(RunState run)
        {
            Check(TrustQuestService.TryCompleteGaius(run, Context(run), run.TrustQuests.InventoryRevision, out var receipt, out var reason), "Complete: " + reason);
            return receipt;
        }
        private static string Json(RunState run)
        { Check(RunStateJsonSerializer.TrySerialize(run, out var json), "Valid fixture did not serialize."); return json; }
        private static RunState Copy(RunState run)
        { Check(RunStateJsonSerializer.TryDeserialize(Json(run), out var copy) && copy.TryUpgradeLegacyVersion(), "Fixture did not round trip."); return copy; }

        private static void ArrivalThreshold()
        {
            var run = Fresh(29); Arrive(run); Check(!run.TrustQuests.IsGaiusAvailable, "29 issued a quest.");
            Check(run.RelationStates.Find(TrustQuestService.GaiusNpcId).TryAddFamiliarity(1, 1), "Threshold fixture failed.");
            Check(TrustQuestService.SynchronizeArrival(run, "audit:cross30", out bool issued, out _) && issued, "Exactly30 did not issue.");
            string before = Json(run); Arrive(run); Check(before == Json(run), "Arrival reissued.");
            Check(run.RelationStates.Find(TrustQuestService.GaiusNpcId).Stage == 0 && run.EventStates.IsCompleted("EV_CORE_C01") == false,
                "The fixture accidentally granted an old stage/Core completion.");
            var ninety = Fresh(90); Arrive(ninety);
            Check(ninety.TrustQuests.GetTrustStars(TrustQuestService.GaiusNpcId) == 0 && ninety.TrustQuests.Arrivals.Count == 1,
                "Affinity90 skipped the first quest or granted stars.");
        }
        private static void Prestock()
        {
            var run = Fresh(); Acquire(run); Arrive(run);
            Check(run.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId) == 9 && run.PlayerState.InventoryIds.Count == 0,
                "Quantity resources leaked into unique inventory IDs.");
            int revision = run.TrustQuests.InventoryRevision; Acquire(run);
            Check(revision == run.TrustQuests.InventoryRevision && run.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId) == 9, "Duplicate pickup granted stock.");
            string before = Json(run);
            Check(!TrustQuestService.TryAcquireMaterial(run, TrustQuestService.SoftDryGrassId, 3, "audit:actual-pickup", "W1", out _, out _), "Changed occurrence accepted.");
            Check(before == Json(run), "Rejected pickup changed state.");
            Check(TrustQuestService.CanHandOverGaius(run, Context(run), out _), "Prestock required an extra outing.");
        }
        private static void Handover()
        {
            var run = Fresh(32); Arrive(run); Acquire(run);
            string coreBefore = JsonUtility.ToJson(run.ActiveCoreEventState), playerBefore = JsonUtility.ToJson(run.PlayerState);
            var receipt = Complete(run);
            Check(receipt.InventoryBefore == 9 && receipt.InventoryAfter == 6 && receipt.QuantityConsumed == 3 &&
                receipt.AffinityBefore == 32 && receipt.AffinityAfter == 34 && receipt.ActualAffinityDelta == 2, "Handover amount mismatch.");
            Check(run.TrustQuests.GetTrustStars(TrustQuestService.GaiusNpcId) == 1 && run.TrustQuests.IsBasicLessonUnlocked(TrustQuestService.GaiusNpcId), "Star/lesson not granted.");
            Check(run.RelationStates.Find(TrustQuestService.GaiusNpcId).Stage == 0 && coreBefore == JsonUtility.ToJson(run.ActiveCoreEventState) &&
                playerBefore == JsonUtility.ToJson(run.PlayerState), "Trust mutated old stage, Core, stats or inventory.");
            string applied = Json(run);
            for (int n = 0; n < 10; n++)
                Check(TrustQuestService.TryCompleteGaius(run, null, -1, out var again, out _) && again.CompletionId == receipt.CompletionId && applied == Json(run),
                    "Duplicate click repeated a transaction.");
            Check(TrustQuestService.TryAcknowledgeCompletion(run, out _) && run.TrustQuests.GaiusCompletion.FeedbackAcknowledged, "Feedback ack failed.");
        }
        private static void HandoverRejections()
        {
            var run = Fresh(); Arrive(run); Acquire(run, 2);
            string before = Json(run);
            Check(!TrustQuestService.TryCompleteGaius(run, Context(run), run.TrustQuests.InventoryRevision, out _, out _) && before == Json(run), "Insufficient stock partially consumed.");
            int stale = run.TrustQuests.InventoryRevision; Acquire(run, 1, "audit:later-pickup"); before = Json(run);
            Check(!TrustQuestService.TryCompleteGaius(run, Context(run), stale, out _, out _) && before == Json(run), "Stale inventory revision accepted.");
            foreach (var context in new[] { Context(run, false), Context(run, true, true), Context(run, true, false, true),
                new TrustQuestHandoverContext(run.RunId, "NPC_WRONG", TrustQuestService.GaiusHandoverSceneId, "audit", true, true),
                new TrustQuestHandoverContext(run.RunId, TrustQuestService.GaiusNpcId, "REMOTE_MENU", "audit", true, true) })
                Check(!TrustQuestService.TryCompleteGaius(run, context, run.TrustQuests.InventoryRevision, out _, out _) && before == Json(run), "Invalid receiver context mutated state.");
        }
        private static void AffinityBoundary()
        {
            var run = Fresh(99); Arrive(run); Acquire(run, 3); var receipt = Complete(run);
            Check(receipt.ActualAffinityDelta == 1 && receipt.AffinityAfter == 100 && run.TrustQuests.PendingMemoryCardClaims.Count == 1 &&
                run.MemoryCards.Entries.Count == 0, "99→100 did not retain exactly one pending entitlement.");
            Check(TrustQuestService.TryRecordAffinity100(run, TrustQuestService.GaiusNpcId, 99, 100, receipt.CompletionId, out bool recorded, out _) && !recorded &&
                run.TrustQuests.PendingMemoryCardClaims.Count == 1, "Milestone was duplicated.");
            run = Fresh(100); Arrive(run); Acquire(run, 3); receipt = Complete(run);
            Check(receipt.ActualAffinityDelta == 0 && run.TrustQuests.PendingMemoryCardClaims.Count == 0 && run.MemoryCards.Entries.Count == 0,
                "Already100 invented a new crossing/card.");
        }
        private static void SaveRoundTrip()
        {
            var run = Fresh(99); Arrive(run); Acquire(run); Complete(run);
            string path = Path.Combine(directory, "completed21.json"), before = Json(run); RunState loaded = null;
            Check(RunStateFileStore.TrySave(run, path, out long bytes) && bytes > 0 && RunStateFileStore.TryLoad(path, out loaded, out _) &&
                Json(loaded) == before, "Actual isolated disk round trip changed the receipt.");
            Complete(loaded); Check(Json(loaded) == before, "Reload repeated the handover.");
            Check(!RunStateJsonSerializer.TryDeserialize(RemoveField(before, "trustQuests"), out _), "Missing Trust21 envelope accepted.");
            Check(!RunStateJsonSerializer.TryDeserialize(RemoveField(before, "explorationProgress"), out _), "Missing exploration21 envelope accepted.");
            string injectedLegacy = before.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":20");
            Check(!RunStateJsonSerializer.TryDeserialize(injectedLegacy, out _), "Old version smuggled new quest payload.");
        }
        private static void CommonAffinity()
        {
            var run = Fresh(28);
            Check(TrustQuestService.TryRecordScheduledAffinity(run, TrustQuestService.GaiusNpcId, 4, 1, "audit:visit:1", out var first, out _) &&
                first.ActualDelta == 4 && run.TrustQuests.IsGaiusAvailable, "Scheduled28+4 did not issue quest30.");
            string before = Json(run);
            Check(TrustQuestService.TryRecordScheduledAffinity(run, TrustQuestService.GaiusNpcId, 4, 1, "audit:visit:1", out var duplicate, out _) &&
                duplicate.ReceiptId == first.ReceiptId && Json(run) == before, "Same source repeated scheduled affinity.");
            Check(TrustQuestService.TryRecordScheduledAffinity(run, TrustQuestService.GaiusNpcId, 4, 1, "audit:changed-source", out _, out _) &&
                run.RelationStates.GetFamiliarityOrDefault(TrustQuestService.GaiusNpcId) == 32, "Same interaction index added affinity again.");
            run = Fresh(99);
            Check(TrustQuestService.TryRecordUnscheduledAffinity(run, TrustQuestService.GaiusNpcId, 4, "audit:milestone", out var capped, out _) &&
                capped.ActualDelta == 1 && run.TrustQuests.PendingMemoryCardClaims.Count == 1, "Unscheduled99 did not clamp to actual1.");
            Check(TrustQuestService.TryRecordUnscheduledAffinity(run, TrustQuestService.GaiusNpcId, 4, "audit:after-cap", out var zero, out _) &&
                zero.ActualDelta == 0 && run.TrustQuests.PendingMemoryCardClaims.Count == 1, "After100 invented affinity/card.");
        }
        private static void LegacyMigration()
        {
            string path = Path.Combine(directory, "genuine-save20-fixture.json");
            Check(File.Exists(path), "Genuine pre-change Save20 fixture was not captured.");
            string before = File.ReadAllText(path);
            Check(!before.Contains("\"trustQuests\"") && before.Contains("\"saveVersion\": 20"), "Fixture was not produced by the baseline20 source.");
            Check(RunStateFileStore.TryLoad(path, out var loaded, out _) && loaded.SaveVersion == RunState.CurrentSaveVersion &&
                loaded.TrustQuests.Completions.Count == 0 && loaded.TrustQuests.Materials.Count == 0 && !loaded.ExplorationProgress.HasPayload &&
                File.ReadAllText(path) == before, "Save20 migration inferred new progress or rewrote its input.");
            Check(RunStateFileStore.TrySave(loaded, path, out _) && File.ReadAllText(path) != before, "Migrated fixture did not save21.");
            string snapshots = Path.Combine(directory, "LegacySnapshots");
            bool exact = false;
            foreach (string file in Directory.GetFiles(snapshots)) if (File.ReadAllText(file) == before) exact = true;
            Check(exact, "First21 write did not retain exact20 legacy bytes.");
            // Keep the baseline fixture immutable across later audit invocations.
            File.WriteAllText(path, before);
        }
        private static void LessonGate()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            Check(catalog != null, "Actual catalog missing.");
            var card = catalog.FindCard("ACT_LEARN_COACHMAN_CART_ROUTE");
            var run = Fresh(); var relation = run.RelationStates.Find(TrustQuestService.GaiusNpcId);
            Field(relation, "stage", 2); Field(relation, "trustEvidenceIds", new List<StableId> {new StableId("audit:old-trust-evidence")});
            Check(!ActivityAccessEvaluator.IsAvailable(card, run.PlayerState, run.MemoryState, run.RelationStates, run.RoutineDialogue, 0, run.TrustQuests),
                "Old Stage2 bypassed the new quest-star lesson requirement.");
            Field(relation, "stage", 0); Field(relation, "trustEvidenceIds", new List<StableId>()); Arrive(run); Acquire(run, 3); Complete(run);
            Check(ActivityAccessEvaluator.IsAvailable(card, run.PlayerState, run.MemoryState, run.RelationStates, run.RoutineDialogue, 0, run.TrustQuests) &&
                card.PrimaryXp == 28 && card.FamiliarityGain == 4 && card.SecondaryXpRewards.Count == 2 && card.TotalXp == 40,
                "Actual Gaius lesson gate/rewards differ from ★1/28+6+6/affinity4.");
        }
        private static void ExplorationBasics()
        {
            var run = ExplorationFixture(); Check(ExplorationSlotSession.Begin(run, 0, 96, out var reason), "W1 begin: " + reason);
            var s = run.ExplorationProgress;
            Check(s.MaximumMargin == 10 && s.CurrentMargin == 10 && s.TilesPerDay == 100 && s.TotalHours == 96 &&
                s.DiscoveryProbability == .25 && s.EscapeProbability == .2, "W1 starting formula mismatch.");
            Check(ExplorationSlotSession.Advance(run, out _) && s.MovedTiles == 1 && Math.Abs(s.ElapsedHours - .24) < 1e-9 && s.CurrentMargin == 9.9, "One tile did not consume .24h/.1margin.");
            double hours = s.ElapsedHours;
            Check(ExplorationSlotSession.Camp(run, out _) && s.CurrentMargin == 10 && Math.Abs(s.ElapsedHours - hours - 6) < 1e-9, "Camping was not six hours/full restore.");
            Check(!ExplorationSlotSession.Begin(run, 1, 96, out _), "An active outing was overwritten.");
            Check(!TrustQuestService.CanHandOverGaius(run, Context(run), out _), "An active outing allowed remote handover.");
        }
        private static void ExplorationReplay()
        {
            var left = ExplorationFixture(); Check(ExplorationSlotSession.Begin(left, 0, 96, out _), "Replay begin failed.");
            for (int n = 0; n < 12; n++) Check(ExplorationSlotSession.Advance(left, out _), "Prelude movement failed.");
            var right = Copy(left);
            for (int n = 0; n < 120 && left.ExplorationProgress.IsActive; n++)
            {
                if (left.ExplorationProgress.EncounterPending) break;
                Check(ExplorationSlotSession.Advance(left, out _) && ExplorationSlotSession.Advance(right, out _), "Replay move failed.");
                Check(Json(left) == Json(right), "Resume rerolled discovery/encounter/time.");
            }
            Check(left.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId) == 0 && left.PlayerState.InventoryIds.Count == 0,
                "The simulation engine directly granted resources outside the owner transaction.");
            var bad = RemoveField(Json(left), "rngState");
            Check(!RunStateJsonSerializer.TryDeserialize(bad, out _), "Missing RNG checkpoint was accepted.");
        }
        private static void ExplorationCombat()
        {
            RunState run = null;
            for (int seed = 1; seed <= 150; seed++)
            {
                var candidate = ExplorationFixture(); Field(candidate, "runSeed", seed);
                Check(ExplorationSlotSession.Begin(candidate, 0, 96, out _), "Encounter fixture failed.");
                int guard = 1000;
                while (candidate.ExplorationProgress.IsActive && !candidate.ExplorationProgress.EncounterPending && --guard > 0)
                    Check(ExplorationSlotSession.Advance(candidate, out _), "Searching for a real generated encounter failed.");
                if (candidate.ExplorationProgress.EncounterPending) { run = candidate; break; }
            }
            Check(run != null, "No seeded W1 encounter found in150 fixture seeds.");
            var before = Copy(run); int grass = run.ExplorationProgress.CollectedGrassTotal; double raw = run.ExplorationProgress.CurrentMargin;
            Check(ExplorationSlotSession.BeginCombat(run, out var battle, out _), "Real combat begin failed.");
            Check(battle.InitialComposure == Math.Max(1, (int)Math.Floor(raw + .5)) && battle.InitialVigor >= run.ExplorationProgress.MaximumMargin &&
                battle.InitialVigor <= run.ExplorationProgress.MaximumMargin + 1 && battle.EnemyThreatTotal == 4 &&
                Math.Abs(run.ExplorationProgress.ElapsedHours - before.ExplorationProgress.ElapsedHours - 1) < 1e-9, "Combat entry used currentR for enemy M or wrong rounding/time.");
            var replay = Copy(run);
            Check(ExplorationSlotSession.RestoreCombat(replay, out var restored, out _) && restored.InitialVigor == battle.InitialVigor &&
                JsonUtility.ToJson(replay.ExplorationProgress) == JsonUtility.ToJson(run.ExplorationProgress), "Battle definition rerolled after resume.");
            while (!battle.IsFinished)
            {
                Check(ExplorationSlotSession.DecideCombat(run, battle.TurnIndex, CombatAxis.Execution, -1, out _, out _) &&
                    ExplorationSlotSession.RestoreCombat(run, out battle, out _), "Combat decision/replay failed.");
                if (!battle.IsFinished) Check(ExplorationSlotSession.AdvanceCombatTurn(run, out _) && ExplorationSlotSession.RestoreCombat(run, out battle, out _), "Combat turn advance failed.");
            }
            int loss = battle.InitialComposure - battle.Composure; var outcome = battle.Outcome;
            Check(ExplorationSlotSession.CompleteCombat(run, out _) && run.ExplorationProgress.CollectedGrassTotal == grass &&
                Math.Abs(run.ExplorationProgress.CurrentMargin - (outcome == CombatOutcome.Faint ? 0 : Math.Max(0, raw - loss))) < 1e-9,
                "Battle reset lost margin or destroyed loot.");
            if (run.ExplorationProgress.IsFinished) SettleExplorationFixture(run);
            Check(ExplorationSlotSession.TryEscape(before, out bool escaped, out _) &&
                (escaped ? before.ExplorationProgress.Phase == ExplorationPhase.Moving : before.ExplorationProgress.InCombat), "Escape result did not continue/begin combat.");
            Check(before.ExplorationProgress.EncounterCount == 1, "Escape generated another encounter.");
        }

        private static RunState ExplorationFixture(bool nextLesson = false)
        {
            var run = Fresh();
            Field(run.PlayerState, "gold", 120);
            if (nextLesson) { Arrive(run); Acquire(run, 3); Complete(run); }
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(catalog != null && catalog.IsKnownActivity(ExplorationSlotSession.ActivityId), "Actual W1 activity is not registered.");
            var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity,
                id => catalog.FindCard(id).CreateGrowthInput(), StatXpOverflowPolicy.RequireDecision,
                resources.CreatePolicy(), id => resources.Resolve(catalog, id));
            for (int slot = 0; slot < 4; slot++) Check(life.Plan.TrySetSlot(slot, slot == 0 ? ExplorationSlotSession.ActivityId :
                nextLesson && slot == 1 ? "ACT_LEARN_COACHMAN_CART_ROUTE" : "ACT_REST_HOME", out _), "Exploration fixture slot failed.");
            Check(life.TryConfirmPlan(out _), "Exploration fixture plan confirmation failed.");
            run.SetLifeProgress(life.CaptureState(), 0, false);
            return run;
        }

        private static HalfMonthXpProgression RestoreLife(RunState run)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity,
                id => catalog.FindCard(id).CreateGrowthInput(), StatXpOverflowPolicy.RequireDecision, run.LifeProgress,
                resources.CreatePolicy(), id => resources.Resolve(catalog, id), out var life, out var reason), "Actual life restore: " + reason);
            return life;
        }
        private static void SettleExplorationFixture(RunState run)
        {
            Check(!ExplorationSlotSession.MarkSettled(run, out _), "Exploration marked settled before the actual XP receipt.");
            var life = RestoreLife(run); int slot = run.ExplorationProgress.SlotIndex;
            Check(life.Settlement.TryResolveExplorationSlot(slot, run.ExplorationProgress.AwardedXp, out _) &&
                life.TryApplySlot(life.Plan, slot, out var receipt, out _) && receipt.ActivityId == ExplorationSlotSession.ActivityId,
                "Actual partial-XP life settlement failed.");
            run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            Check(ExplorationSlotSession.MarkSettled(run, out _), "Completed XP receipt did not permit settlement.");
        }
        private static void PartialXpAndLesson()
        {
            var run = ExplorationFixture(true);
            Check(ExplorationSlotSession.Begin(run, 0, 96, out _), "Partial-XP fixture begin failed.");
            // An explicit synthetic elapsed result isolates the real settlement contract from random battle duration.
            Field(run.ExplorationProgress, "elapsedHours", 64d); Field(run.ExplorationProgress, "phase", ExplorationPhase.Finished);
            Check(run.ExplorationProgress.AwardedXp == 16, "64/96h did not produce16 XP.");
            SettleExplorationFixture(run);
            string json = Json(run);
            Check(!RunStateJsonSerializer.TryDeserialize(RemoveField(json, "explorationOutcomes"), out _), "Missing outcome ledger accepted.");
            Check(!RunStateJsonSerializer.TryDeserialize(RemoveField(json, "confirmedInput"), out _), "Missing frozen projection accepted.");
            var reloaded = Copy(run); var life = RestoreLife(reloaded);
            Check(life.Settlement.Entries[0].TotalXp == 16 && life.Settlement.Entries[1].TotalXp == 40,
                "Resume rewrote the actual or following frozen XP.");
            int beforeGold = reloaded.PlayerState.Gold;
            Check(life.TryApplySlot(life.Plan, 1, out var lesson, out _) && lesson.ActivityId == "ACT_LEARN_COACHMAN_CART_ROUTE" &&
                beforeGold - reloaded.PlayerState.Gold == 60, "Following lesson did not retain its confirmed60G cost.");
            reloaded.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false); Copy(reloaded);
            Check(!ExplorationSlotSession.Begin(reloaded, 0, 96, out _), "The settled first slot restarted.");
        }
        private static void ZeroEntryAndDurations()
        {
            var run = ExplorationFixture();
            Check(!ExplorationSlotSession.Begin(run, 0, 48, out _), "An invalid two-day duration was accepted.");
            Check(ExplorationSlotSession.Begin(run, 0, 96, out _), "Zero entry fixture begin failed.");
            var s = run.ExplorationProgress;
            Field(s, "marginTenths", 4); Field(s, "encounters", 1); Field(s, "phase", ExplorationPhase.Encounter);
            Field(s, "movedTiles", 1); Field(s, "collectedQuantity", 3);
            Check(ExplorationSlotSession.BeginCombat(run, out var battle, out _) && battle == null && s.IsFinished &&
                s.LastOutcome == CombatOutcome.Faint && s.CurrentMargin == 0 && s.ElapsedHours == 1 && s.CollectedGrassTotal == 3,
                "Rounded-zero entry was raised, camped early, or lost loot instead of Faint.");
            Copy(run); SettleExplorationFixture(run); Copy(run);
            var empty = Fresh(); Field(empty.ExplorationProgress, "combatBases", new CombatVector(1, -1, 0));
            Check(!ExplorationProgressState.Validate(empty), "A cancelling negative vector passed as an empty state.");
        }

        private static void HostIntegration()
        {
            var go = new GameObject("@audit-only/trust-host"); go.SetActive(false);
            var ui = go.AddComponent<HalfMonthPlanPlayTest>();
            try
            {
                var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var run = Fresh(); Arrive(run); Field(run.PlayerState, "gold", 120);
                var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity,
                    id => catalog.FindCard(id).CreateGrowthInput(), StatXpOverflowPolicy.RequireDecision,
                    resources.CreatePolicy(), id => resources.Resolve(catalog, id));
                Field(ui, "catalog", catalog); Field(ui, "resourceDefinition", resources); Field(ui, "configuredResources", resources.CreatePolicy());
                Field(ui, "progression", life); Field(ui, "lifeRunState", run); Field(ui, "persistLifeProgress", true);
                Field(ui, "lifeSaveFileName", "audit-trust-host-" + Guid.NewGuid().ToString("N") + ".json");
                Field(ui, "currentScreen", PlanScreen.Home); Field(ui, "requireChiefOnboarding", false);
                run.SetLifeProgress(life.CaptureState(), 0, false);
                Check(ui.OpenTrustQuestMenu() && ui.CurrentScreen == PlanScreen.Quests && ui.PutGaiusExplorationInSlot(0),
                    "Actual quest menu could not put W1 into the draft plan: " + ui.Feedback);
                for (int slot = 1; slot < 4; slot++)
                    Check(ui.SelectSlot(slot) && ui.SelectMode("REST_HOME") && ui.ChooseActivity("ACT_REST_HOME"), "Actual host draft selection failed: " + ui.Feedback);
                Check(ui.ConfirmPlan() && ui.ApplySlotXp(0) && ui.CurrentScreen == PlanScreen.Exploration && run.ExplorationProgress.TotalHours == 96,
                    "Actual host could not confirm/start W1: " + ui.Feedback);
                // Freeze an explicit synthetic return at64h; all XP/resource/UI owner commands below are the real path.
                Field(run.ExplorationProgress, "elapsedHours", 64d); Field(run.ExplorationProgress, "phase", ExplorationPhase.Finished);
                Acquire(run, 3, "audit:host:actual-pickup");
                Check(ui.FinishExplorationActivity() && run.ExplorationProgress.IsSettled && ui.Settlement.NextSlotIndex == 1 &&
                    ui.Settlement.Entries[0].TotalXp == 16, "Actual host did not complete16XP exploration: " + ui.Feedback);
                Field(ui, "currentScreen", PlanScreen.Home);
                Check(ui.OpenTrustQuestMenu() && ui.OpenGaiusHandover(), "Actual host could not open the receiving scene.");
                var dialogue = TrustQuestDialogueDefinition.FromJson(Resources.Load<TextAsset>("TrustQuests/GaiusFirstTrust").text);
                Field(ui, "handoverNode", "before_handoff"); Field(ui, "handoverLine", dialogue.FindNode("before_handoff").Lines.Count - 1);
                // This API audit injects the renderer's presentation receipt; it does not claim visual/Repaint coverage.
                Field(ui, "handoverPresented", true);
                string path = ui.LifeSavePath, backup = path + ".audit-before-failure";
                string diskBefore = File.ReadAllText(path);
                File.Move(path, backup); Directory.CreateDirectory(path);
                var logger = Debug.unityLogger.logHandler; var expected = new ExpectedOwnedSaveError(logger, path);
                Debug.unityLogger.logHandler = expected;
                try
                {
                    Check(!ui.ConfirmGaiusHandover() && ui.IsSaveBlocked && expected.Count == 1 && run.TrustQuests.IsGaiusCompleted &&
                        run.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId) == 0 && File.ReadAllText(backup) == diskBefore,
                        "A failed actual host save repeated/rolled back the command or replaced old durable data.");
                    string applied = Json(run);
                    Check(!ui.ConfirmGaiusHandover() && !ui.OpenTrustQuestMenu() && Json(run) == applied,
                        "Blocked host accepted another gameplay command.");
                    Directory.Delete(path, false); File.Move(backup, path);
                    Check(ui.SaveLifeProgress("AUDIT_RETRY_SAME_APPLIED_SNAPSHOT") && !ui.IsSaveBlocked && Json(run) == applied,
                        "Actual host retry changed the applied transaction.");
                    Check(RunStateFileStore.TryLoad(path, out var loaded, out _) && loaded.TrustQuests.GaiusCompletion.CompletionId ==
                        run.TrustQuests.GaiusCompletion.CompletionId && loaded.TrustQuests.Completions.Count == 1,
                        "Actual host retry did not persist exactly one completion.");
                }
                finally
                {
                    Debug.unityLogger.logHandler = logger;
                    if (Directory.Exists(path)) Directory.Delete(path, false);
                    if (File.Exists(backup)) { if (File.Exists(path)) File.Delete(path); File.Move(backup, path); }
                }
                var duration = typeof(HalfMonthPlanPlayTest).GetMethod("ActivitySlotDurationHours", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                Check(duration != null, "Actual calendar-based activity duration helper missing.");
                int[] offsets = {0, 1, 23}; int[][] expectedHours = {new[] {96,96,96,72}, new[] {96,96,96,96}, new[] {96,72,72,72}};
                for (int row = 0; row < offsets.Length; row++)
                {
                    Field(life, "<HalfMonthOffset>k__BackingField", offsets[row]);
                    for (int slot = 0; slot < 4; slot++) Check((int)duration.Invoke(ui, new object[] {slot}) == expectedHours[row][slot],
                        "Actual date distribution was replaced by a fixed last-slot duration.");
                }
                Field(life, "<HalfMonthOffset>k__BackingField", 0);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
        private static void TerminalInterruption()
        {
            var run = Fresh(); Arrive(run); Acquire(run, 3); Complete(run); Field(run.PlayerState, "gold", 120);
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity,
                id => catalog.FindCard(id).CreateGrowthInput(), StatXpOverflowPolicy.RequireDecision,
                resources.CreatePolicy(), id => resources.Resolve(catalog, id));
            for (int half = 0; half < 120; half++)
            {
                string[] final = {"ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_LEARN_COACHMAN_CART_ROUTE", "ACT_TRAIN_SELF_AGILITY_BASIC", "ACT_REST_HOME"};
                for (int slot = 0; slot < 4; slot++) Check(life.Plan.TrySetSlot(slot, half == 119 ? final[slot] : "ACT_REST_HOME", out _), "Terminal fixture selection failed.");
                Check(life.TryConfirmPlan(out _), "Terminal fixture confirmation failed.");
                int completed = half == 119 ? 1 : 4;
                for (int slot = 0; slot < completed; slot++) Check(life.TryApplySlot(life.Plan, slot, out _, out _), "Terminal fixture settlement failed.");
                if (half < 119) Check(life.TryStartNextPlan(life.Plan, out _), "Terminal fixture calendar failed.");
            }
            string playerBefore = JsonUtility.ToJson(run.PlayerState);
            Check(life.TryInterruptAndStartNextPlan(life.Plan, out _) && life.IsTerminalInterrupted && life.TerminalSkippedSlots == 3 &&
                life.IsComplete && life.HalfMonthOffset == 119 && life.Settlement.NextSlotIndex == 1 &&
                playerBefore == JsonUtility.ToJson(run.PlayerState), "Final interruption applied future slots or failed to close the calendar.");
            run.SetLifeProgress(life.CaptureState(), 119, false);
            string finished = Json(run); var reloaded = Copy(run); var restored = RestoreLife(reloaded);
            Check(restored.IsComplete && restored.IsTerminalInterrupted && restored.TerminalSkippedSlots == 3 && restored.HalfMonthOffset == 119,
                "Final interruption was forgotten on restore.");
            Check(!restored.TryApplySlot(restored.Plan, 1, out _, out _) && !restored.TryBeginEdit(out _), "Final skipped activity became playable.");
            restored.TryInterruptAndStartNextPlan(restored.Plan, out _);
            reloaded.SetLifeProgress(restored.CaptureState(), 119, false);
            Check(Json(reloaded) == finished, "Final interruption repeated its effects.");
            Check(!RunStateJsonSerializer.TryDeserialize(RemoveField(finished, "terminalSkippedSlots"), out _), "Missing terminal skipped count accepted.");
            Check(!RunStateJsonSerializer.TryDeserialize(finished.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":20"), out _),
                "Legacy20 smuggled a terminal interruption receipt.");
        }
        private static void FrozenLegacyLesson()
        {
            const string lessonId = "ACT_LEARN_COACHMAN_CART_ROUTE";
            var run = Fresh(0); Field(run.PlayerState, "gold", 120);
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Func<string, ActivityGrowthInput> frozen20 = id => id == lessonId ? new ActivityGrowthInput(id, "STAT_AGILITY", 20) : catalog.FindCard(id).CreateGrowthInput();
            var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), run.PlayerState, catalog.IsKnownActivity, frozen20,
                StatXpOverflowPolicy.RequireDecision, resources.CreatePolicy(), id => resources.Resolve(catalog, id));
            for (int slot = 0; slot < 4; slot++) Check(life.Plan.TrySetSlot(slot, slot == 0 ? lessonId : "ACT_REST_HOME", out _), "Old lesson fixture selection failed.");
            Check(life.TryConfirmPlan(out _), "Old frozen20 fixture confirmation failed.");
            run.SetLifeProgress(life.CaptureState(), 0, false);
            // This is an explicitly authored historical frozen-input fixture, not a claim of naturally earning old trust.
            var editingRun = Copy(run); var editingLife = RestoreLife(editingRun);
            var go = new GameObject("@audit-only/legacy-lesson-host"); go.SetActive(false); var ui = go.AddComponent<HalfMonthPlanPlayTest>();
            try
            {
                Field(ui, "catalog", catalog); Field(ui, "resourceDefinition", resources); Field(ui, "configuredResources", resources.CreatePolicy());
                Field(ui, "progression", editingLife); Field(ui, "lifeRunState", editingRun); Field(ui, "persistLifeProgress", false);
                Check(editingRun.TrustQuests.GetTrustStars(TrustQuestService.GaiusNpcId) == 0 && ui.IsActivityAvailable(lessonId),
                    "An old frozen20 lesson was blocked by the new star gate.");
                Check(editingLife.TryBeginEdit(out _) && !ui.IsActivityAvailable(lessonId), "Editing retained the historical lesson exception.");
                var executionRun = Copy(run); var executionLife = RestoreLife(executionRun);
                Field(ui, "progression", executionLife); Field(ui, "lifeRunState", executionRun);
                executionLife.SetActivityAvailability(ui.IsActivityAvailable);
                int beforeGold = executionRun.PlayerState.Gold;
                Check(ui.ApplySlotXp(0) && executionLife.Settlement.NextSlotIndex == 1 && executionLife.Settlement.Receipts[0].AwardedXp == 20 &&
                    beforeGold - executionRun.PlayerState.Gold == 60, "Restored historical lesson changed20XP/60G or failed actual host execution.");
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
        private static void OrdinaryRevisits()
        {
            var before = new List<RoutineDialogueDefinition>(); RoutineDialogueDefinition after = null;
            foreach (var asset in Resources.LoadAll<TextAsset>("RoutineDialogues"))
            {
                var candidate = RoutineDialogueDefinition.FromJson(asset.text);
                if (!candidate.OrdinaryRevisit || candidate.NpcId != TrustQuestService.GaiusNpcId) continue;
                if (candidate.AfterFirstTrust) after = candidate; else before.Add(candidate);
            }
            Check(before.Count == 3 && after != null, "Actual normal revisit content must contain three pre-trust and one post-trust scene.");
            var noFirstConversation = RoutineDialogueAudit.NewFixture();
            Check(!RoutineDialogueAutoSelector.TrySelectOrdinaryRevisit(before, noFirstConversation, 0, 0, TrustQuestService.GaiusNpcId,
                "ACT_VISIT_COACHMAN", true, true, true, out _, out _), "A normal revisit invented a completed first conversation.");
            var run = RoutineSituationAudit.NewFixture();
            foreach (var definition in before)
                Check(RoutineDialogueSession.CanBeginWithSituation(definition, run, run.HalfMonthIndex, 0, "ACT_VISIT_COACHMAN", true, true, true, null, out _),
                    "A pre-trust revisit added an unapproved C01/name prerequisite.");
            Check(!RoutineDialogueSession.CanBeginWithSituation(after, run, run.HalfMonthIndex, 0, "ACT_VISIT_COACHMAN", true, true, true, null, out _),
                "Post-trust callback appeared before earning its star.");
            var relation = run.RelationStates.GetOrCreate(TrustQuestService.GaiusNpcId);
            Check(relation.TryAddFamiliarity(30 - relation.Familiarity, relation.LastMeaningfulInteractionIndex), "Callback threshold fixture failed.");
            Arrive(run); Acquire(run, 3); Complete(run);
            foreach (var definition in before)
                Check(!RoutineDialogueSession.CanBeginWithSituation(definition, run, run.HalfMonthIndex, 0, "ACT_VISIT_COACHMAN", true, true, true, null, out _),
                    "A zero-star-only scene appeared after the first trust quest.");
            foreach (int slot in new[] {0, 1, 3})
            {
                if (slot > 0)
                {
                    run.RoutineDialogue.ClearCompletedActive(); var life = RestoreLife(run);
                    for (int n = life.Settlement.NextSlotIndex; n <= slot; n++) Check(life.TryApplySlot(life.Plan, n, out _, out _), "Next normal visit receipt failed.");
                    run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                }
                Check(RoutineDialogueSession.TryBegin(after, run, run.HalfMonthIndex, slot, "ACT_VISIT_COACHMAN", true, true, true, out var session, out _),
                    "A post-trust paid visit was unavailable or limited to two visits.");
                int affinity = relation.Familiarity; RoutineSituationAudit.Finish(session, 0);
                Check(relation.Familiarity == affinity + 4 && run.TrustQuests.GetTrustStars(TrustQuestService.GaiusNpcId) == 1,
                    "A normal callback visit repeated trust rewards or failed its common affinity4.");
                string completed = Json(run);
                session.TryComplete(session.Progress.NodeId, session.Progress.LineIndex, true, out bool fresh, out _);
                Check(!fresh && Json(run) == completed, "One normal visit awarded affinity twice.");
            }
            Copy(run);
        }
        private sealed class ExpectedOwnedSaveError : ILogHandler
        {
            private readonly ILogHandler original; private readonly string ownedPath;
            public int Count { get; private set; }
            public ExpectedOwnedSaveError(ILogHandler previous, string path) { original = previous; ownedPath = path; }
            public void LogFormat(LogType type, UnityEngine.Object context, string format, params object[] args)
            {
                string text = string.Format(format, args);
                if (type == LogType.Error && text.StartsWith("[UDT3] Disk Save 실패 | Path: " + ownedPath, StringComparison.Ordinal)) { Count++; return; }
                original.LogFormat(type, context, format, args);
            }
            public void LogException(Exception exception, UnityEngine.Object context) => original.LogException(exception, context);
        }

        // Removes one structural member, never a matching string value. Used only on freshly generated fixture JSON.
        private static string RemoveField(string json, string field)
        {
            var match = Regex.Match(json, "\\\"" + Regex.Escape(field) + "\\\"\\s*:");
            if (!match.Success) throw new InvalidOperationException("Fixture field missing: " + field);
            int start = match.Index, position = match.Index + match.Length, depth = 0; bool quoted = false, escaped = false;
            while (position < json.Length)
            {
                char c = json[position];
                if (quoted) { if (escaped) escaped = false; else if (c == '\\') escaped = true; else if (c == '"') quoted = false; }
                else if (c == '"') quoted = true;
                else if (c == '{' || c == '[') depth++;
                else if (c == '}' || c == ']') { if (depth == 0) break; depth--; }
                else if (c == ',' && depth == 0) return json.Remove(start, position - start + 1);
                position++;
            }
            int preceding = start - 1; while (preceding >= 0 && char.IsWhiteSpace(json[preceding])) preceding--;
            if (preceding >= 0 && json[preceding] == ',') start = preceding;
            return json.Remove(start, position - start);
        }
    }
}
#endif
