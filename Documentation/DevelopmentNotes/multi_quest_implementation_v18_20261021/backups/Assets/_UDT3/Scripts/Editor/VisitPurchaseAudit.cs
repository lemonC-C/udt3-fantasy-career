#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class VisitPurchaseAudit
    {
        internal const string Knowledge = "BOOK_KNOWLEDGE_PRIMER", Observation = "BOOK_OBSERVATION_METHOD";
        internal static VisitPurchaseDefinition Definition => VisitPurchaseDefinition.FromJson(Resources.Load<TextAsset>("VisitPurchases/Books").text);
        internal static ActivityPlanCatalog Cards => AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        internal static LifeCalendar Calendar => AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
        private static int resumes;
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); resumes = 0;
            var d = Definition;
            Check(d.Items.Count == 2 && d.FindSeller("NPC_MERCHANT").Price == 32 &&
                d.FindSeller("NPC_SCRIBE").Price == 18 && d.FindSeller("NPC_SCRIBE").MinimumStage == 1, "Approved book policy differs.");
            string root = Path.Combine(Application.temporaryCachePath, "UDT3_PurchaseAudit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            foreach (string npc in new[] { "NPC_MERCHANT", "NPC_SCRIBE" })
            {
                string visit = d.FindSeller(npc).ActivityId;
                var state = NewFixture(100, new[] { visit, visit, "ACT_REST_HOME", visit });
                if (npc == "NPC_SCRIBE") state.RelationStates.GetOrCreate(npc).SetStageForDebug(1);
                var life = RoutineSituationAudit.RestoreLife(state);
                string unaffected = Unaffected(state);
                Check(!state.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag), "Fixture already has general conversation proof.");
                int cost = d.FindSeller(npc).Price;
                Check(Buy(state, life, Knowledge, out string reason), reason);
                Check(state.PlayerState.Gold == 100 - cost && state.PlayerState.OwnsItem(Knowledge), "First purchase mismatch.");
                Check(!VisitOutcomeRecorder.TryRecordAbsence(state, Cards, visit, 0, "", true, out _), "Completed purchase was changed into absence.");
                Check(ActivityAccessEvaluator.IsAvailable(Cards.FindCard("ACT_TRAIN_SELF_KNOWLEDGE_BASIC"), state.PlayerState, state.MemoryState), "Owned book did not unlock training.");
                Check(!ActivityAccessEvaluator.IsAvailable(Cards.FindCard("ACT_TRAIN_SELF_EMPATHY_BASIC"), state.PlayerState, state.MemoryState), "Shopping invented conversation evidence.");
                string after = JsonUtility.ToJson(state.PlayerState);
                Check(!Buy(state, life, Knowledge, out reason) && reason == "ITEM_ALREADY_OWNED" && after == JsonUtility.ToJson(state.PlayerState), "Duplicate purchase charged twice.");
                RoundTrip(ref state, ref life, Path.Combine(root, npc + ".json"));
                Check(Buy(state, life, Observation, out reason), reason);
                Check(state.PlayerState.Gold == 100 - 2 * cost && state.PlayerState.InventoryIds.Count == 2, "Second unique book mismatch.");
                RoundTrip(ref state, ref life, Path.Combine(root, npc + ".json"));
                for (int slot = 1; slot < 4; slot++)
                {
                    Check(life.TryApplySlot(life.Plan, slot, out _, out _), "Purchase broke future frozen activity.");
                    state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                    RoundTrip(ref state, ref life, Path.Combine(root, npc + ".json"));
                }
                Check(VisitPurchaseService.TryGetSeller(d, state, life.Calendar, Cards, life.Settlement,
                    visit, 3, out _, out string sellerReason), "Third visit incorrectly forbids trading: " + sellerReason);
                Check(unaffected == Unaffected(state), "Shopping changed core/relations/memory/dialogue.");
                Check(life.TryStartNextPlan(life.Plan, out _), "Purchase broke calendar advance.");
                state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                RoundTrip(ref state, ref life, Path.Combine(root, npc + ".json"));
                Check(state.PlayerState.Gold == 100 - 2 * cost && state.PlayerState.InventoryIds.Count == 2, "Next month lost payment or items.");
            }
            Eligibility(); CompletedDialogueBoundary(); RemainingPlan(); MixedBoundaries(root); LastBoundary(root); MigrationAndTamper(root);
            Debug.Log("[UDT3] VISIT PURCHASE AUDIT PASS | Sellers:2 | UniqueBooks:2 | DiskResumes:" + resumes +
                " | Duplicate:REJECTED | StageAndAbsence:PASS | RemainingPlan:PROTECTED | PriorReceipts:IMMUTABLE | Save13Migration:PASS | CoreMemoryTrust:UNCHANGED | SaveVersion:" + RunState.CurrentSaveVersion);
        }

        internal static RunState NewFixture(int gold = 100, string[] activities = null, bool applyFirst = true)
        {
            activities = activities ?? new[] { "ACT_VISIT_MERCHANT", "ACT_REST_HOME", "ACT_REST_HOME", "ACT_REST_HOME" };
            var costs = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            var player = PlayerState.CreateLifeInitialState(gold);
            var life = new HalfMonthXpProgression(Calendar, player, Cards.IsKnownActivity,
                id => { var c = Cards.FindCard(id); return new ActivityGrowthInput(id, c.PrimaryStatId.Value, c.PrimaryXp); },
                StatXpOverflowPolicy.RequireDecision, costs.CreatePolicy(), id => costs.Resolve(Cards, id));
            for (int i = 0; i < 4; i++) Check(life.Plan.TrySetSlot(i, activities[i], out _), "Purchase fixture slot failed.");
            Check(life.TryConfirmPlan(out _), "Purchase fixture confirm failed.");
            if (applyFirst) Check(life.TryApplySlot(life.Plan, 0, out _, out _), "Purchase fixture visit failed.");
            var state = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            state.SetLifeProgress(life.CaptureState(), 0, false);
            return state;
        }

        private static bool Buy(RunState state, HalfMonthXpProgression life, string item, out string reason)
        {
            int slot = life.Settlement.NextSlotIndex - 1;
            bool bought = VisitPurchaseService.TryPurchase(Definition, state, life.Calendar, Cards, life.Settlement,
                slot >= 0 ? life.Plan.GetSlot(slot) : "ACT_VISIT_MERCHANT", slot, item, out reason);
            if (bought) state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            return bought;
        }

        private static void Eligibility()
        {
            var state = NewFixture(100, new[] { "ACT_VISIT_SCRIBE", "ACT_REST_HOME", "ACT_REST_HOME", "ACT_REST_HOME" });
            var life = RoutineSituationAudit.RestoreLife(state);
            Check(!Buy(state, life, Knowledge, out string reason) && reason == "SELLER_STAGE_REQUIRED", "Stage0 scholar sold discounted book.");
            state = NewFixture(20); life = RoutineSituationAudit.RestoreLife(state); string before = JsonUtility.ToJson(state);
            Check(!Buy(state, life, Knowledge, out reason) && reason == "INSUFFICIENT_GOLD" && before == JsonUtility.ToJson(state), "Insufficient funds mutated save.");
            state = NewFixture(); life = RoutineSituationAudit.RestoreLife(state);
            Check(VisitOutcomeRecorder.TryRecordAbsence(state, Cards, "ACT_VISIT_MERCHANT", 0, "", true, out _), "Absence fixture failed.");
            Check(!Buy(state, life, Knowledge, out reason) && reason == "NPC_UNAVAILABLE", "Absent seller allowed shopping.");
            state = NewFixture(applyFirst: false); life = RoutineSituationAudit.RestoreLife(state);
            Check(!Buy(state, life, Knowledge, out _), "Unpaid/future visit allowed shopping.");
            state = NewFixture(); life = RoutineSituationAudit.RestoreLife(state);
            Check(!VisitPurchaseService.TryPurchase(Definition, state, life.Calendar, Cards, life.Settlement,
                "ACT_VISIT_SCRIBE", 0, Knowledge, out _), "Wrong visit activity allowed shopping.");
            Check(!Buy(state, life, "UNKNOWN_ITEM", out _), "Unknown book allowed.");
            Check(life.TryApplySlot(life.Plan, 1, out _, out _), "Nonvisit fixture failed.");
            state.SetLifeProgress(life.CaptureState(), 0, false);
            Check(!Buy(state, life, Knowledge, out _), "Nonvisit allowed shopping.");
        }

        private static void RemainingPlan()
        {
            string learn = Cards.Cards.First(c => c.ModeId.Value == "LEARN" && c.OwnerNpcId.Value == "NPC_INSTRUCTOR").ActivityId.Value;
            var slots = new[] { "ACT_VISIT_MERCHANT", learn, "ACT_REST_HOME", "ACT_REST_HOME" };
            var state = NewFixture(60, slots); var life = RoutineSituationAudit.RestoreLife(state);
            string before = JsonUtility.ToJson(state);
            Check(!Buy(state, life, Knowledge, out string reason) && reason == "REMAINING_PLAN_GOLD_REQUIRED" && before == JsonUtility.ToJson(state), "Shopping spent already committed lesson money.");
            state = NewFixture(92, slots); life = RoutineSituationAudit.RestoreLife(state);
            string receipt = JsonUtility.ToJson(state.LifeProgress.Settlement.Receipts[0]);
            Check(Buy(state, life, Knowledge, out reason), reason);
            Check(receipt == JsonUtility.ToJson(state.LifeProgress.Settlement.Receipts[0]), "Shopping rewrote previous paid visit.");
            life = RoutineSituationAudit.RestoreLife(state);
            Check(life.TryApplySlot(life.Plan, 1, out _, out _) && state.PlayerState.Gold == 0, "Affordable remaining lesson failed after purchase.");
        }

        private static void CompletedDialogueBoundary()
        {
            var state = NewFixture(); var life = RoutineSituationAudit.RestoreLife(state);
            var dialogue = Resources.LoadAll<TextAsset>("RoutineDialogues").Select(a => RoutineDialogueDefinition.FromJson(a.text))
                .Single(d => d.NpcId == "NPC_MERCHANT");
            Check(RoutineDialogueSession.TryBegin(dialogue, state, 0, 0, "ACT_VISIT_MERCHANT", true, true, true,
                out var session, out string reason), reason);
            RoutineSituationAudit.Finish(session, 0);
            Check(Buy(state, life, Knowledge, out reason), "Completed dialogue purchase rejected: " + reason);
        }

        private static void MixedBoundaries(string root)
        {
            var state = NewFixture(100, new[] { "ACT_VISIT_MERCHANT", "ACT_VISIT_SCRIBE", "ACT_VISIT_MERCHANT", "ACT_REST_HOME" });
            state.RelationStates.GetOrCreate("NPC_SCRIBE").SetStageForDebug(1);
            var life = RoutineSituationAudit.RestoreLife(state);
            Check(Buy(state, life, Knowledge, out _), "Mixed first buy failed.");
            Check(life.TryApplySlot(life.Plan, 1, out _, out _), "Mixed second visit failed.");
            state.SetLifeProgress(life.CaptureState(), 0, false);
            Check(!Buy(state, life, Knowledge, out _), "Different seller sold already-owned book.");
            Check(Buy(state, life, Observation, out _) && state.PlayerState.Gold == 50, "Mixed seller prices failed.");
            RoundTrip(ref state, ref life, Path.Combine(root, "mixed.json"));
            while (!life.Settlement.IsComplete) Check(life.TryApplySlot(life.Plan, life.Settlement.NextSlotIndex, out _, out _), "Mixed future slot failed.");
            state.SetLifeProgress(life.CaptureState(), 0, false);
            RoundTrip(ref state, ref life, Path.Combine(root, "mixed.json"));
        }

        private static void MigrationAndTamper(string root)
        {
            var state = NewFixture(); string genuine = JsonUtility.ToJson(state).Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":13");
            genuine = RoutineDialogueAudit.WithoutProperty(RoutineDialogueAudit.WithoutProperty(genuine, "purchaseSchemaVersion"), "purchases");
            var old = JsonUtility.FromJson<RunState>(genuine);
            Check(old.TryUpgradeLegacyVersion() && old.SaveVersion == RunState.CurrentSaveVersion && old.LifeProgress.Settlement.Purchases.Count == 0, "Genuine Save13 migration failed.");
            var life = RoutineSituationAudit.RestoreLife(old); RoundTrip(ref old, ref life, Path.Combine(root, "legacy.json"));
            Check(Buy(old, life, Knowledge, out _), "Migrated purchase failed.");
            string valid = JsonUtility.ToJson(old);
            var absent = NewFixture();
            Check(VisitOutcomeRecorder.TryRecordAbsence(absent, Cards, "ACT_VISIT_MERCHANT", 0, "", true, out _), "Absence tamper fixture failed.");
            var contradictory = JsonUtility.FromJson<RunState>(valid);
            JsonUtility.FromJsonOverwrite("{\"visitAbsences\":[" + JsonUtility.ToJson(absent.VisitAbsences[0]) + "]}", contradictory);
            Check(!contradictory.TryUpgradeLegacyVersion(), "Purchase and absence accepted for the same visit.");
            var spoof = JsonUtility.FromJson<RunState>(valid.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":13"));
            Check(!spoof.TryUpgradeLegacyVersion(), "Old save envelope accepted new purchase fields.");
            foreach (string corrupt in new[] {
                valid.Replace("\"price\":32", "\"price\":31"),
                valid.Replace("\"boundarySlotCount\":1", "\"boundarySlotCount\":3"),
                valid.Replace("\"purchaseSchemaVersion\":1", "\"purchaseSchemaVersion\":0") })
            {
                var bad = JsonUtility.FromJson<RunState>(corrupt);
                bool rejected = !bad.TryUpgradeLegacyVersion();
                if (!rejected) { try { RoutineSituationAudit.RestoreLife(bad); } catch (Exception) { rejected = true; } }
                Check(rejected, "Invalid purchase save restored.");
            }
        }

        private static void LastBoundary(string root)
        {
            var state = NewFixture(60, new[] { "ACT_REST_HOME", "ACT_REST_HOME", "ACT_REST_HOME", "ACT_VISIT_MERCHANT" });
            var life = RoutineSituationAudit.RestoreLife(state);
            while (!life.Settlement.IsComplete) Check(life.TryApplySlot(life.Plan, life.Settlement.NextSlotIndex, out _, out _), "Last visit fixture failed.");
            state.SetLifeProgress(life.CaptureState(), 0, false);
            Check(Buy(state, life, Knowledge, out _) && state.PlayerState.Gold == 28, "Final-slot purchase failed.");
            RoundTrip(ref state, ref life, Path.Combine(root, "last-boundary.json"));
            Check(!Buy(state, life, Observation, out string reason) && reason == "INSUFFICIENT_GOLD", "Final-slot overspending allowed.");
            Check(life.TryStartNextPlan(life.Plan, out _), "Final-slot purchase blocked next month.");
            state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            RoundTrip(ref state, ref life, Path.Combine(root, "last-boundary.json"));
        }

        private static void RoundTrip(ref RunState state, ref HalfMonthXpProgression life, string path)
        {
            string before = JsonUtility.ToJson(state);
            Check(RunStateFileStore.TrySave(state, path, out _) && RunStateFileStore.TryLoad(path, out state, out _), "Purchase disk round trip failed.");
            Check(before == JsonUtility.ToJson(state), "Purchase disk resume changed saved facts.");
            life = RoutineSituationAudit.RestoreLife(state); resumes++;
        }
        private static string Unaffected(RunState state) => JsonUtility.ToJson(state.MemoryState) + JsonUtility.ToJson(state.RelationStates) +
            JsonUtility.ToJson(state.RoutineDialogue) + JsonUtility.ToJson(state.JobEvidenceState) + JsonUtility.ToJson(state.StyleState) + JsonUtility.ToJson(state.EventStates);
        private static void Check(bool okay, string why) => RoutineDialogueAudit.Check(okay, why);
    }
}
#endif
