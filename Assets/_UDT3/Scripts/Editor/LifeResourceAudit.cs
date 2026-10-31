#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Resource transactions and Save4 migration in disposable fixtures. No new content IDs.</summary>
    public static class LifeResourceAudit
    {
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string C01 = "EV_CORE_C01";
        private const string Opening = "N_C01_OPEN_00";
        private const StatXpOverflowPolicy XpPolicy = StatXpOverflowPolicy.RequireDecision;
        private static readonly string[] Mixed = { Training, Training, Agility, Rest };
        private static LifeCalendar calendar;
        private static CoreEventDefinition core;
        private static string firstError;
        private static int rejected;

        private static LifeResourcePolicy Tuning() => new LifeResourcePolicy(100, 0, 100, 30, 10, 30,
            new[] { 100, 108, 116, 124, 132 }, new[] { 20, 40, 60, 80 }, 5);

        [MenuItem("UDT3/Debug/Life/Run Life Resource Audit")]
        public static void Execute()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Resource audit requires the isolated batch project.");
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            core = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Test.asset");
            Require(catalog != null && calendarData != null && core != null, "Existing resource audit assets are missing.");
            catalog.Validate(); calendar = calendarData.CreateCalendar();
            foreach (string id in new[] { Training, Agility, Rest }) Require(catalog.IsKnownActivity(id), "Approved fixture identity is missing: " + id);
            string assetsBefore = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(core);
            string defaultBefore = Fingerprint(RunStateFileStore.GetDebugSavePath());
            string lifePath = Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");
            string lifeBefore = Fingerprint(lifePath);
            string directory = Path.GetFullPath(Path.Combine(Application.temporaryCachePath, "UDT3_LifeResourceAudit", Guid.NewGuid().ToString("N")));
            Require(directory.StartsWith(Path.GetFullPath(Application.temporaryCachePath).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "Resource fixture path escaped temporary cache.");
            Directory.CreateDirectory(directory);
            firstError = null; rejected = 0;
            Application.logMessageReceived += CaptureLog;
            try
            {
                LifeResourceDefinition production = AuditProductionData(catalog);
                AuditCraftHandoff(catalog, production, directory);
                AuditTrainingAccess(catalog, production, directory);
                AuditVisitFoundation(catalog, production, directory);
                AuditV09CostHandoff(catalog, production, directory);
                AuditBudgetAndWholePlanValidation();
                AuditGoldOrderingAndWages();
                AuditFrozenConfirmationAndEdit(directory);
                AuditEachReceiptRoundTrip(directory);
                AuditMalformedResources();
                AuditLegacyMigration(directory);
                Require(firstError == null, "Unexpected resource audit error: " + firstError);
                Require(defaultBefore == Fingerprint(RunStateFileStore.GetDebugSavePath()) && lifeBefore == Fingerprint(lifePath),
                    "Resource audit modified a production-style save slot.");
                Require(assetsBefore == JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(core),
                    "Resource audit modified approved content.");
                Debug.Log("[UDT3] LIFE RESOURCE AUDIT PASS | WholePlanAtomic:PASS | GoldOrdering:PASS | WageRounding:PASS" +
                    " | ConfirmedFrozen:PASS | ApprovedCosts:A_refined:8/8 | OldCostsFrozen:0/1/4 | DraftAndNextPlan:NEW_COSTS" +
                    " | EditBeforeApply:PASS | ResourceSlotResume:4/4 | LegacyV4Cases:6/6" +
                    " | NextPlanEnergy:ONCE | InvalidStatesRejected:" + rejected + " | SaveVersion:" + RunState.CurrentSaveVersion +
                    " | SourceAssetsAndSaves:UNCHANGED | Errors:0");
            }
            catch (Exception exception) { Debug.LogError("[UDT3] LIFE RESOURCE AUDIT FAIL | " + exception.Message); throw; }
            finally
            {
                Application.logMessageReceived -= CaptureLog;
                foreach (string file in Directory.GetFiles(directory)) File.Delete(file);
                Directory.Delete(directory, false);
            }
        }

        public static void ExecuteWithRegression()
        {
            LifePersistenceAudit.ExecuteWithRegression();
            Execute();
            Debug.Log("[UDT3] LIFE RESOURCE FOUNDATION AUDIT PASS");
        }

        private static LifeResourceDefinition AuditProductionData(ActivityPlanCatalog catalog)
        {
            string[] guids = AssetDatabase.FindAssets("t:LifeResourceDefinition");
            Require(guids.Length == 1, "Expected exactly one production resource configuration.");
            var data = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>(AssetDatabase.GUIDToAssetPath(guids[0]));
            string before = JsonUtility.ToJson(data);
            data.Validate(catalog);
            ActivityResourceInput training = data.Resolve(catalog, Training), agility = data.Resolve(catalog, Agility), rest = data.Resolve(catalog, Rest);
            Require(training.GoldDeltaBase == 0 && training.EnergyCost == 22 && training.FatigueDelta == 5 && !training.IsWage &&
                agility.GoldDeltaBase == 0 && agility.EnergyCost == 22 && agility.FatigueDelta == 5 &&
                rest.GoldDeltaBase == 0 && rest.EnergyCost == 0 && rest.FatigueDelta == -40, "Approved three-card resource bindings differ from A_refined.");
            var expectedCosts = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                { "TRAIN_SELF", 22 }, { "WORK", 28 }, { "LEARN", 30 }, { "VISIT", 12 },
                { "REST_HOME", 0 }, { "REST_FRIEND", 12 }, { "EXPLORE", 38 }, { "REQUEST_WORK", 30 }
            };
            var expectedFatigue = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                { "TRAIN_SELF", 5 }, { "WORK", 0 }, { "LEARN", 8 }, { "VISIT", 2 },
                { "REST_HOME", -40 }, { "REST_FRIEND", -15 }, { "EXPLORE", 12 }, { "REQUEST_WORK", 8 }
            };
            SerializedProperty modes = new SerializedObject(data).FindProperty("modes");
            Require(modes != null && modes.arraySize == expectedCosts.Count, "Production mode cost table is incomplete.");
            for (int i = 0; i < modes.arraySize; i++)
            {
                SerializedProperty mode = modes.GetArrayElementAtIndex(i);
                string id = mode.FindPropertyRelative("modeId").FindPropertyRelative("value").stringValue;
                Require(expectedCosts.TryGetValue(id, out int expected) && mode.FindPropertyRelative("energyCost").intValue == expected,
                    "Production energy cost differs from A_refined: " + id);
                Require(mode.FindPropertyRelative("fatigueDelta").intValue == expectedFatigue[id],
                    "Production mode fatigue differs from A_refined: " + id);
                expectedCosts.Remove(id);
            }
            Require(expectedCosts.Count == 0, "Production mode cost table repeats or omits a mode.");
            var expectedWorkFatigue = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                { "NPC_HERBALIST", 8 }, { "NPC_BLACKSMITH", 10 }, { "NPC_TAILOR", 7 }, { "NPC_STOREKEEPER", 9 },
                { "NPC_MERCHANT", 8 }, { "NPC_INNKEEPER", 8 }, { "NPC_MUSICIAN", 6 }, { "NPC_SCRIBE", 6 }
            };
            SerializedProperty wages = new SerializedObject(data).FindProperty("wages");
            Require(wages != null && wages.arraySize == expectedWorkFatigue.Count, "Production owner fatigue table is incomplete.");
            for (int i = 0; i < wages.arraySize; i++)
            {
                SerializedProperty wage = wages.GetArrayElementAtIndex(i);
                string id = wage.FindPropertyRelative("npcId").FindPropertyRelative("value").stringValue;
                Require(expectedWorkFatigue.TryGetValue(id, out int expected) && wage.FindPropertyRelative("fatigueDelta").intValue == expected,
                    "Production owner fatigue does not include the approved +2: " + id);
                expectedWorkFatigue.Remove(id);
            }
            Require(expectedWorkFatigue.Count == 0, "Production owner fatigue table repeats or omits an NPC.");
            LifeResourcePolicy policy = data.CreatePolicy();
            Require(policy.GetEnergyBudget(0) == 100 && policy.GetEnergyBudget(29) == 100 && policy.GetEnergyBudget(30) == 80 &&
                policy.GetEnergyBudget(59) == 80 && policy.GetEnergyBudget(60) == 50 && policy.GetEnergyBudget(79) == 50 &&
                policy.GetEnergyBudget(80) == 20 && policy.GetEnergyBudget(100) == 20, "Fatigue-derived energy boundaries are incorrect.");
            Require(JsonUtility.ToJson(data) == before, "Reading resource configuration mutated the asset.");
            return data;
        }

        private static void AuditVisitFoundation(ActivityPlanCatalog catalog, LifeResourceDefinition data, string directory)
        {
            ActivityGrowthInput Growth(string id)
            {
                var card = catalog.FindCard(id);
                return new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
            }
            int tested = 0;
            foreach (var card in catalog.Cards)
            {
                if (card.EffectiveVisitsPerHalfMonth == 0) continue;
                tested++;
                Require(card.ModeId.Value == "VISIT" && card.EffectiveVisitsPerHalfMonth == 2 &&
                    card.PrimaryXp == 0 && !string.IsNullOrEmpty(card.OwnerNpcId.Value), "Visit binding invalid.");
                var life = new HalfMonthXpProgression(calendar, PlayerState.CreateLifeInitialState(60),
                    catalog.IsKnownActivity, Growth, XpPolicy, data.CreatePolicy(), id => data.Resolve(catalog, id));
                string id = card.ActivityId.Value;
                Select(life, id, id, id, id);
                Require(life.CompletedVisitsTo(catalog, card.OwnerNpcId.Value, 3) == 0, "A draft counts as a visit.");
                Confirm(life);
                for (int slot = 0; slot < 4; slot++)
                {
                    Apply(life, slot);
                    int count = life.CompletedVisitsTo(catalog, card.OwnerNpcId.Value, slot);
                    Require(count == slot + 1 && life.CompletedVisitsTo(catalog, "@audit-only/other-npc", slot) == 0,
                        "NPC visit count includes another NPC or a future slot.");
                    Require(life.TryGetActivityOccurrence(slot, out int total, out bool complete), "Missing visit occurrence.");
                    string line = ActivityResultResolver.Resolve(card, 0, total, complete, 0, 0, count);
                    Require(line == card.ResultDefinition.Bands[slot == 0 ? 0 : slot == 1 ? 1 : 2].Texts[0], "Visit result band incorrect.");
                    Resources(life.Player, 60, (slot + 1) * 2, 100 - (slot + 1) * 12);
                    string before = Snapshot(life);
                    Require(!life.TryApplySlot(life.Plan, slot, out _, out _) && Snapshot(life) == before, "Visit duplicated.");
                    RunState saved = RoundTrip(life, Path.Combine(directory, "visit-" + tested + "-" + slot + ".json"));
                    Require(!saved.MemoryState.ContainsGlobalTag("TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED"), "Visit foundation invented dialogue completion.");
                    string playerBefore = JsonUtility.ToJson(saved.PlayerState);
                    Require(HalfMonthXpProgression.TryRestore(calendar, saved.PlayerState, catalog.IsKnownActivity, Growth, XpPolicy,
                        saved.LifeProgress, data.CreatePolicy(), x => data.Resolve(catalog, x), out var resumed, out string reason), reason);
                    Require(JsonUtility.ToJson(resumed.Player) == playerBefore && resumed.CompletedVisitsTo(catalog, card.OwnerNpcId.Value, slot) == count,
                        "Visit resume replayed costs or lost the count.");
                    life = resumed;
                }
                Require(life.TryStartNextPlan(life.Plan, out _), "Visit plan cannot advance.");
                Require(life.CompletedVisitsTo(catalog, card.OwnerNpcId.Value, 3) == 0, "Visit period count did not reset.");
                Select(life, id, Rest, Rest, Rest); Confirm(life); Apply(life, 0);
                Require(life.TryGetActivityOccurrence(0, out int fifth, out _) && fifth == 5 &&
                    life.CompletedVisitsTo(catalog, card.OwnerNpcId.Value, 0) == 1, "Visit lifetime/period history mixed.");
            }
            Require(tested == 13, "Expected 13 visits.");
            Debug.Log("[UDT3] VISIT FOUNDATION AUDIT PASS | Cards:13 | DiskResume:52/52 | Duplicate:REJECTED | PeriodReset:13/13 | DialogueGrant:NONE | SaveVersion:" + RunState.CurrentSaveVersion);
        }

        private static void AuditTrainingAccess(ActivityPlanCatalog catalog, LifeResourceDefinition data, string directory)
        {
            ActivityGrowthInput GrowthFor(string id)
            {
                PlanActivityCard card = catalog.FindCard(id);
                return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
            }
            HalfMonthXpProgression Create(PlayerState player, MemoryState memory)
            {
                var result = new HalfMonthXpProgression(calendar, player, catalog.IsKnownActivity, GrowthFor,
                    XpPolicy, data.CreatePolicy(), id => data.Resolve(catalog, id));
                result.SetActivityAvailability(id => ActivityAccessEvaluator.IsAvailable(catalog.FindCard(id), result.Player, memory));
                return result;
            }
            int training = 0, locked = 0;
            foreach (PlanActivityCard card in catalog.Cards)
            {
                if (card.ModeId.Value != "TRAIN_SELF") continue;
                training++;
                var player = PlayerState.CreateLifeInitialState(60);
                var memory = MemoryState.CreateEmpty();
                bool gated = card.RequirementKind != ActivityRequirementKind.None;
                Require(ActivityAccessEvaluator.IsAvailable(card, player, memory) == !gated, "Initial training access differs.");
                if (gated)
                {
                    locked++;
                    var denied = Create(player, memory); Select(denied, card.ActivityId.Value, Rest, Rest, Rest);
                    RejectConfirm(denied, PlanXpSettlementFailure.ActivityLocked, "Missing training evidence");
                    Require(denied.Plan.TryConfirm(out _, out _), "Technical bypass fixture could not confirm its draft.");
                    string before = Snapshot(denied);
                    Require(!denied.TryApplySlot(denied.Plan, 0, out _, out var failure) &&
                        failure == PlanXpSettlementFailure.ActivityLocked && Snapshot(denied) == before,
                        "A directly confirmed locked activity bypassed the runtime gate.");
                    memory.SetGlobalTag(new StableId("@audit-only/core-complete"), true, out _);
                    Require(!ActivityAccessEvaluator.IsAvailable(card, player, memory), "Unrelated/Core evidence unlocked training.");
                    // Detached test evidence only. Production does not grant a book or conversation on opening a menu.
                    if (card.RequirementKind == ActivityRequirementKind.InventoryItem)
                        JsonUtility.FromJsonOverwrite("{\"inventoryIds\":[{\"value\":\"" + card.RequiredEvidenceId.Value + "\"}]}", player);
                    else memory.SetGlobalTag(card.RequiredEvidenceId, true, out _);
                    Require(ActivityAccessEvaluator.IsAvailable(card, player, memory), "Exact approved evidence did not unlock training.");
                }
                var life = Create(player, memory); Select(life, card.ActivityId.Value, card.ActivityId.Value, Rest, Rest); Confirm(life); Apply(life, 0);
                RunState run = RunState.CreateDebugInitialState(C01, Opening, life.Player);
                foreach (StableId tag in memory.GlobalTags) run.MemoryState.SetGlobalTag(tag, true, out _);
                run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                string path = Path.Combine(directory, "training-" + training + ".json");
                RunState loaded = null;
                Require(RunStateFileStore.TrySave(run, path, out _) && RunStateFileStore.TryLoad(path, out loaded, out _),
                    "Training evidence checkpoint failed.");
                string savedPlayer = JsonUtility.ToJson(loaded.PlayerState);
                Require(HalfMonthXpProgression.TryRestore(calendar, loaded.PlayerState, catalog.IsKnownActivity, GrowthFor,
                    XpPolicy, loaded.LifeProgress, data.CreatePolicy(), id => data.Resolve(catalog, id),
                    out HalfMonthXpProgression resumed, out string reason), "Training evidence resume failed: " + reason);
                resumed.SetActivityAvailability(id => ActivityAccessEvaluator.IsAvailable(catalog.FindCard(id), resumed.Player, loaded.MemoryState));
                Require(JsonUtility.ToJson(loaded.PlayerState) == savedPlayer && ActivityAccessEvaluator.IsAvailable(card, resumed.Player, loaded.MemoryState),
                    "Resume replayed training or lost its saved evidence.");
                Apply(resumed, 1);
                Require(resumed.Player.TryGetStatProgress(card.PrimaryStatId.Value, out int value, out int xp) && value == 12 && xp == 0,
                    "Training two-slot growth differs: " + card.ActivityId.Value);
                Resources(resumed.Player, 60, 10, 56);
                string settled = Snapshot(resumed);
                Require(!resumed.TryApplySlot(resumed.Plan, 1, out _, out _) && Snapshot(resumed) == settled, "Training duplicated XP/resources.");
            }
            Require(training == 7 && locked == 3, "Expected seven training cards, three evidence gates.");
            Debug.Log("[UDT3] ALL TRAINING ACCESS AUDIT PASS | Training:7 | InitiallyLocked:3 | GateBypass:REJECTED" +
                " | SavedEvidenceAndResume:7/7 | Duplicate:REJECTED | MenuGrant:NONE | SaveVersion:" + RunState.CurrentSaveVersion);
        }

        private static void AuditCraftHandoff(ActivityPlanCatalog catalog, LifeResourceDefinition data, string directory)
        {
            const string craft = "ACT_TRAIN_SELF_CRAFT_BASIC";
            ActivityGrowthInput GrowthFor(string id)
            {
                PlanActivityCard card = catalog.FindCard(id);
                return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
            }
            ActivityResourceInput cost = data.Resolve(catalog, craft);
            Require(cost != null && cost.EnergyCost == 22 && cost.FatigueDelta == 5 &&
                cost.GoldDeltaBase == 0 && !cost.IsWage, "Craft must use the existing self-training resource rules.");
            foreach (int issued in new[] { 0, 1, 2, 3, 4 })
            {
                var life = new HalfMonthXpProgression(calendar, PlayerState.CreateLifeInitialState(60),
                    catalog.IsKnownActivity, GrowthFor, XpPolicy, data.CreatePolicy(), id => data.Resolve(catalog, id));
                Select(life, craft, craft, craft, craft); Confirm(life);
                for (int slot = 0; slot < issued; slot++) Apply(life, slot);
                RunState saved = RoundTrip(life, Path.Combine(directory, "craft-slot-" + issued + ".json"));
                string before = JsonUtility.ToJson(saved.PlayerState);
                Require(HalfMonthXpProgression.TryRestore(calendar, saved.PlayerState, catalog.IsKnownActivity,
                    GrowthFor, XpPolicy, saved.LifeProgress, data.CreatePolicy(), id => data.Resolve(catalog, id),
                    out HalfMonthXpProgression resumed, out string reason), "Craft resume failed: " + reason);
                Require(JsonUtility.ToJson(saved.PlayerState) == before && Snapshot(resumed) == Snapshot(life),
                    "Craft restore changed settled XP, resources, receipts or history.");
                for (int slot = issued; slot < 4; slot++) Apply(resumed, slot);
                Require(resumed.Player.TryGetStatProgress("STAT_CRAFT", out int value, out int xp) && value == 13 && xp == 7,
                    "Four craft activities must produce craft13 with7 remaining XP.");
                Require(resumed.Player.TryGetStatProgress("STAT_STAMINA", out value, out xp) && value == 10 && xp == 0 &&
                    resumed.Player.TryGetStatProgress("STAT_AGILITY", out value, out xp) && value == 10 && xp == 0,
                    "Craft XP leaked into another stat.");
                Resources(resumed.Player, 60, 20, 12);
                string settled = Snapshot(resumed);
                Require(!resumed.TryApplySlot(resumed.Plan, 0, out _, out _) && Snapshot(resumed) == settled,
                    "Craft duplicate application changed settled values.");
                Require(resumed.TryGetActivityOccurrence(3, out int count, out bool known) && count == 4 && known,
                    "Craft occurrence history was not preserved.");
                Require(resumed.TryStartNextPlan(resumed.Plan, out _) && resumed.PreviousPlanActivityIds.Count == 4,
                    "Craft completed calendar history was not retained.");
                foreach (string id in resumed.PreviousPlanActivityIds) Require(id == craft, "Craft history lost its stable ID.");
                Resources(resumed.Player, 60, 20, 100);
            }
            Debug.Log("[UDT3] CRAFT ACTIVITY HANDOFF AUDIT PASS | DiskResume:0/1/2/3/4 | Craft:13+7XP" +
                " | OtherStats:UNCHANGED | Gold:60 | Fatigue:20 | Energy:12 | Duplicate:REJECTED | CalendarHistory:4");
        }

        private static void AuditV09CostHandoff(ActivityPlanCatalog catalog, LifeResourceDefinition data, string directory)
        {
            string beforeData = JsonUtility.ToJson(data);
            ActivityGrowthInput ProductionGrowth(string id)
            {
                PlanActivityCard card = catalog.FindCard(id);
                return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
            }
            ActivityResourceInput OldCost(string id)
            {
                ActivityResourceInput current = data.Resolve(catalog, id);
                // Historical fixture inputs stay 20/4 and -50, independently of current authoring.
                return new ActivityResourceInput(id, current.GoldDeltaBase, id == Rest ? 0 : 20,
                    id == Rest ? -50 : 4, current.IsWage, current.EfficiencyStatId);
            }
            HalfMonthXpProgression OldPlan() => new HalfMonthXpProgression(calendar, PlayerState.CreateLifeInitialState(60),
                catalog.IsKnownActivity, ProductionGrowth, XpPolicy, data.CreatePolicy(), OldCost);
            HalfMonthXpProgression RestoreWithCurrentCosts(RunState saved)
            {
                string playerBefore = JsonUtility.ToJson(saved.PlayerState);
                Require(HalfMonthXpProgression.TryRestore(calendar, saved.PlayerState, catalog.IsKnownActivity,
                    ProductionGrowth, XpPolicy, saved.LifeProgress, data.CreatePolicy(), id => data.Resolve(catalog, id),
                    out HalfMonthXpProgression resumed, out string reason), "v09 cost handoff restore failed: " + reason);
                Require(JsonUtility.ToJson(saved.PlayerState) == playerBefore, "Cost handoff changed resources during restore.");
                return resumed;
            }

            // Confirmed zero-receipt, partially issued, and completed plans keep the prior cost inputs.
            foreach (int issued in new[] { 0, 1, 4 })
            {
                HalfMonthXpProgression old = OldPlan(); Select(old, Mixed); Confirm(old);
                for (int slot = 0; slot < issued; slot++) Apply(old, slot);
                RunState saved = RoundTrip(old, Path.Combine(directory, "v09-frozen-" + issued + ".json"));
                string frozenBefore = JsonUtility.ToJson(saved.LifeProgress);
                HalfMonthXpProgression resumed = RestoreWithCurrentCosts(saved);
                Require(JsonUtility.ToJson(resumed.CaptureState()) == frozenBefore, "v09 handoff reinterpreted a frozen plan.");
                for (int slot = issued; slot < 4; slot++)
                {
                    ActivityResourceChange change = Apply(resumed, slot).ResourceChange;
                    Require(change.EnergyDelta == (slot == 3 ? 0 : -20) && change.FatigueDelta == (slot == 3 ? -12 : 4),
                        "Existing plan used new costs retroactively.");
                }
                Resources(resumed.Player, 60, 0, 40);
                string finished = Snapshot(resumed);
                Require(!resumed.TryApplySlot(resumed.Plan, 0, out _, out _) && Snapshot(resumed) == finished,
                    "Cost handoff allowed an existing activity to be charged twice.");
                Require(resumed.TryStartNextPlan(resumed.Plan, out _), "Could not begin the next plan with A_refined costs.");
                Resources(resumed.Player, 60, 0, 100);
                Select(resumed, Mixed); Confirm(resumed);
                ActivityResourceChange nextChange = Apply(resumed, 0).ResourceChange;
                Require(nextChange.EnergyDelta == -22 && nextChange.FatigueDelta == 5, "New plan did not use A_refined costs.");
                Resources(resumed.Player, 60, 5, 78);
            }

            // An unconfirmed draft has never frozen costs; its next confirmation uses current authoring data.
            HalfMonthXpProgression draft = OldPlan(); Select(draft, Mixed);
            RunState draftSave = RoundTrip(draft, Path.Combine(directory, "v09-unconfirmed-draft.json"));
            HalfMonthXpProgression currentDraft = RestoreWithCurrentCosts(draftSave);
            Require(!currentDraft.Plan.IsConfirmed && currentDraft.Settlement == null, "Draft restore froze or applied a plan.");
            Confirm(currentDraft); Apply(currentDraft, 0); Resources(currentDraft.Player, 60, 5, 78);

            HalfMonthXpProgression editable = OldPlan(); Select(editable, Mixed); Confirm(editable);
            editable = RestoreWithCurrentCosts(RoundTrip(editable, Path.Combine(directory, "v09-reopened-confirmation.json")));
            Require(editable.TryBeginEdit(out _), "Unissued old confirmation could not return to editing.");
            Confirm(editable); Apply(editable, 0); Resources(editable.Player, 60, 5, 78);
            Require(JsonUtility.ToJson(data) == beforeData, "Cost handoff audit changed production authoring data.");
        }

        private static void AuditBudgetAndWholePlanValidation()
        {
            Func<string, ActivityResourceInput> costly = id => new ActivityResourceInput(id, 0, 30, 4);
            var overBudget = NewLife(costly); Select(overBudget, Training, Training, Training, Training);
            RejectConfirm(overBudget, PlanXpSettlementFailure.InsufficientEnergy, "four high-cost slots");
            // A failed validation must not claim the plan or prevent a repaired selection from running.
            bool expensive = true;
            var repair = NewLife(id => new ActivityResourceInput(id, 0, expensive ? 30 : 20, 4));
            Select(repair, Training, Training, Training, Training);
            RejectConfirm(repair, PlanXpSettlementFailure.InsufficientEnergy, "failed claim retry");
            expensive = false; Confirm(repair); Apply(repair, 0); Resources(repair.Player, 60, 4, 80);

            var overflow = NewLife(id => new ActivityResourceInput(id, id == Training ? 1 : 0, 0, 0), int.MaxValue);
            Select(overflow, Training, Rest, Rest, Rest);
            RejectConfirm(overflow, PlanXpSettlementFailure.ArithmeticOverflow, "Gold integer overflow");
            var cap = NewLife(); SetStat(cap.Player, "STAT_STAMINA", 99, 51); Select(cap, Training, Rest, Rest, Rest);
            RejectConfirm(cap, PlanXpSettlementFailure.CapPolicyPending, "XP cap policy pending before resource debit");

            var tired = NewLife(null, 60, 99); Select(tired, Training, Rest, Rest, Rest); Confirm(tired);
            Apply(tired, 0); Resources(tired.Player, 60, 100, 50);
            Apply(tired, 1); Resources(tired.Player, 60, 50, 50);
            Apply(tired, 2); Resources(tired.Player, 60, 0, 50);
            Apply(tired, 3); Resources(tired.Player, 60, 0, 50);
            HalfMonthPlan old = tired.Plan;
            Require(tired.TryStartNextPlan(old, out _), "Rested next plan failed."); Resources(tired.Player, 60, 0, 100);
            string nextState = Snapshot(tired);
            Require(!tired.TryStartNextPlan(old, out _) && Snapshot(tired) == nextState, "Stale next-plan command replenished energy twice.");
            var fatigued = NewLife(null, 60, 25); Select(fatigued, Training, Training, Training, Training); Confirm(fatigued);
            for (int i = 0; i < 4; i++) Apply(fatigued, i);
            Resources(fatigued.Player, 60, 41, 20);
            Require(fatigued.TryStartNextPlan(fatigued.Plan, out _), "Fatigued next plan failed."); Resources(fatigued.Player, 60, 41, 90);
        }

        private static void AuditGoldOrderingAndWages()
        {
            // Technical numeric fixtures reuse approved identity strings; they are never imported as gameplay content.
            Func<string, ActivityResourceInput> money = id => new ActivityResourceInput(id, id == Training ? 14 : id == Agility ? -60 : 0, 0, 0);
            var ordered = NewLife(money, 50); Select(ordered, Training, Agility, Rest, Rest); Confirm(ordered);
            Apply(ordered, 0); Resources(ordered.Player, 64, 0, 100);
            Apply(ordered, 1); Resources(ordered.Player, 4, 0, 100);
            var reversed = NewLife(money, 50); Select(reversed, Agility, Training, Rest, Rest);
            RejectConfirm(reversed, PlanXpSettlementFailure.InsufficientGold, "future wages cannot fund an earlier payment");
            Func<string, ActivityResourceInput> wage = id => id == Rest ? ResourcesFor(id) :
                new ActivityResourceInput(id, 14, 0, 0, true, "STAT_STAMINA");
            var yearTwo = NewLife(wage); SetStat(yearTwo.Player, "STAT_STAMINA", 40, 0);
            LifeProgressState date = yearTwo.CaptureState();
            JsonUtility.FromJsonOverwrite("{\"halfMonthOffset\":24,\"activityHistory\":{\"historySchemaVersion\":1,\"historyKnownFromOffset\":24,\"counts\":[]}}", date);
            yearTwo = Restore(Clone(yearTwo.Player), date, wage); Select(yearTwo, Agility, Rest, Rest, Rest); Confirm(yearTwo);
            PlanXpReceipt result = Apply(yearTwo, 0);
            Require(result.HasResources && result.ResourceChange.GoldDelta == 17 && result.AwardedXp == 8,
                "Year2 14G/Tier2 wage must round once to17G without modifying XP.");
            var threshold = NewLife(id => id == Rest ? ResourcesFor(id) : new ActivityResourceInput(id, 100, 0, 0, true, "STAT_STAMINA"));
            SetStat(threshold.Player, "STAT_STAMINA", 19, 11); Select(threshold, Training, Training, Rest, Rest); Confirm(threshold);
            Require(Apply(threshold, 0).ResourceChange.GoldDelta == 100 && Apply(threshold, 1).ResourceChange.GoldDelta == 105,
                "Wage efficiency did not use each slot's pre-XP stat, including prior-slot growth.");
            var maximumTier = NewLife(id => id == Rest ? ResourcesFor(id) : new ActivityResourceInput(id, 100, 0, 0, true, "STAT_STAMINA"));
            SetStat(maximumTier.Player, "STAT_STAMINA", 100, 0); Select(maximumTier, Agility, Rest, Rest, Rest); Confirm(maximumTier);
            Require(Apply(maximumTier, 0).ResourceChange.GoldDelta == 120, "Wage efficiency exceeded or missed the four-tier maximum.");
        }

        private static void AuditFrozenConfirmationAndEdit(string directory)
        {
            var life = NewLife(); Select(life, Mixed);
            string beforePreview = Snapshot(life);
            Require(life.TryPreviewResourcePlan(out IReadOnlyList<ActivityResourceChange> preview, out _) && preview.Count == 4 &&
                preview[3].AfterGold == 60 && preview[3].AfterEnergy == 40 && preview[3].AfterFatigue == 0 &&
                Snapshot(life) == beforePreview, "Resource preview mutated or claimed the editable plan.");
            Confirm(life);
            Require(life.Settlement != null && life.Settlement.NextSlotIndex == 0, "Resource confirmation did not freeze an unissued settlement.");
            RunState loaded = RoundTrip(life, Path.Combine(directory, "confirmed0.json"));
            Func<string, ActivityResourceInput> changed = id => new ActivityResourceInput(id, -999, 999, 99);
            Func<string, ActivityGrowthInput> changedXp = id => new ActivityGrowthInput(id, id == Rest ? null : "STAT_STAMINA", id == Rest ? 0 : 800);
            HalfMonthXpProgression frozen = Restore(loaded.PlayerState, loaded.LifeProgress, changed, changedXp);
            Apply(frozen, 0); Resources(frozen.Player, 60, 4, 80); Progress(frozen.Player, "STAT_STAMINA", 11, 0);
            RunState partialDisk = RoundTrip(frozen, Path.Combine(directory, "changed-catalog-partial.json"));
            frozen = Restore(partialDisk.PlayerState, partialDisk.LifeProgress, changed, changedXp);
            Apply(frozen, 1); Resources(frozen.Player, 60, 8, 60); Progress(frozen.Player, "STAT_STAMINA", 12, 0);
            Require(!frozen.TryBeginEdit(out _), "An already-issued resource plan reopened for free replay.");
            HalfMonthPlan prior = life.Plan; PlanXpSettlement priorSession = life.Settlement;
            string playerBefore = JsonUtility.ToJson(life.Player);
            Require(life.TryBeginEdit(out _) && !life.Plan.IsConfirmed && life.Settlement == null && !ReferenceEquals(prior, life.Plan) &&
                life.ResourceMode == LifeResourceMode.Resources && JsonUtility.ToJson(life.Player) == playerBefore,
                "Unissued edit did not make a fresh unclaimed plan without consuming resources.");
            for (int i = 0; i < 4; i++) Require(life.Plan.GetSlot(i) == Mixed[i], "Unissued edit lost an existing selection.");
            Require(life.Plan.TrySetSlot(0, Rest, out _), "Edit could not replace a selected activity."); Confirm(life);
            string beforeStale = Snapshot(life);
            Require(!life.TryApplySlot(prior, 0, out _, out _) && Snapshot(life) == beforeStale, "Old plan applied after unissued edit.");
            Require(!priorSession.TryApplySlot(0, out _, out _) && Snapshot(life) == beforeStale,
                "Retained old settlement reference applied after the plan was edited.");
            Apply(life, 0); Resources(life.Player, 60, 0, 100);
            Apply(life, 1); Resources(life.Player, 60, 4, 80);
        }

        private static void AuditEachReceiptRoundTrip(string directory)
        {
            var life = NewLife(); Select(life, Mixed); Confirm(life);
            for (int slot = 0; slot < 4; slot++)
            {
                PlanXpReceipt receipt = Apply(life, slot);
                Require(receipt.HasResources && receipt.ResourceChange != null, "Activity receipt omitted its resource commit.");
                int fatigue = slot == 3 ? 0 : (slot + 1) * 4, energy = slot == 3 ? 40 : 100 - (slot + 1) * 20;
                Resources(life.Player, 60, fatigue, energy);
                LifeProgressState detached = life.CaptureState(); string beforeDetached = JsonUtility.ToJson(detached);
                RunState disk = RoundTrip(life, Path.Combine(directory, "slot" + slot + ".json"));
                string playerJson = JsonUtility.ToJson(disk.PlayerState);
                life = Restore(disk.PlayerState, disk.LifeProgress);
                Require(ReferenceEquals(life.Player, disk.PlayerState) && JsonUtility.ToJson(life.Player) == playerJson &&
                    life.Settlement.NextSlotIndex == slot + 1, "Restore applied a resource effect or replaced the loaded player.");
                string beforeDuplicate = Snapshot(life);
                Require(!life.TryApplySlot(life.Plan, slot, out _, out _) && Snapshot(life) == beforeDuplicate, "Restored activity charged or paid twice.");
                Require(JsonUtility.ToJson(detached) == beforeDetached, "Snapshot references the live resource receipt collection.");
            }
            // A completed activity ledger is historical. A subsequent Core reward may
            // legitimately change the live balance; restore must not replay the ledger over it.
            var rewardedPlayer = Clone(life.Player); JsonUtility.FromJsonOverwrite("{\"gold\":61}", rewardedPlayer);
            LifeProgressState completedSnapshot = life.CaptureState();
            string historyBefore = JsonUtility.ToJson(completedSnapshot);
            HalfMonthXpProgression afterCoreReward = Restore(rewardedPlayer, completedSnapshot);
            Resources(afterCoreReward.Player, 61, 0, 40);
            Require(JsonUtility.ToJson(afterCoreReward.CaptureState()) == historyBefore &&
                ReferenceEquals(afterCoreReward.Player, rewardedPlayer), "Completed ledger restore changed historical receipts or replaced the post-Core balance.");
            var changedMidPlan = NewLife(); Select(changedMidPlan, Mixed); Confirm(changedMidPlan); Apply(changedMidPlan, 0);
            JsonUtility.FromJsonOverwrite("{\"gold\":61}", changedMidPlan.Player);
            string before = Snapshot(changedMidPlan);
            Require(!changedMidPlan.TryApplySlot(changedMidPlan.Plan, 1, out _, out _) && Snapshot(changedMidPlan) == before,
                "External resource mutation allowed XP-only partial commit.");
        }

        private static void AuditMalformedResources()
        {
            var life = NewLife(); Select(life, Mixed); Confirm(life); Apply(life, 0); Apply(life, 1);
            LifeProgressState valid = life.CaptureState();
            RejectRestore(Clone(life.Player), Patch(valid, "{\"resourceMode\":0}"), "missing Save5 resource mode");
            RejectRestore(Clone(life.Player), Patch(valid, "{\"resourceMode\":999}"), "unknown resource mode");
            RejectRestore(Clone(life.Player), Patch(valid, "{\"resourceMode\":1}"), "hidden Resources payload in legacy mode");
            RejectRestore(Clone(life.Player), Patch(valid, "{\"hasSettlement\":false}"), "hidden resource settlement");
            LifeProgressState bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"energyBudgetLimit\":101}", bad.Resources);
            RejectRestore(Clone(life.Player), bad, "energy limit exceeds frozen policy");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"resourceInputs\":[]}", bad.Settlement);
            RejectRestore(Clone(life.Player), bad, "missing frozen resource inputs");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"energyCost\":-1}", bad.Settlement.ResourceInputs[0]);
            RejectRestore(Clone(life.Player), bad, "negative energy cost");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"activityId\":\"" + Rest + "\"}", bad.Settlement.ResourceInputs[0]);
            RejectRestore(Clone(life.Player), bad, "resource input identity differs from XP input");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"goldDeltaBase\":5}", bad.Settlement.ResourceInputs[0]);
            RejectRestore(Clone(life.Player), bad, "frozen effect differs from committed Gold");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"gold\":61}", bad.Settlement.ResourceStart);
            RejectRestore(Clone(life.Player), bad, "resource starting balance breaks the receipt chain");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"hasResources\":false}", bad.Settlement.Receipts[0]);
            RejectRestore(Clone(life.Player), bad, "receipt hides its nonempty resource payload");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"afterEnergy\":79}", bad.Settlement.Receipts[0].Resources);
            RejectRestore(Clone(life.Player), bad, "incorrect resource arithmetic");
            bad = Clone(valid); JsonUtility.FromJsonOverwrite("{\"beforeFatigue\":5}", bad.Settlement.Receipts[1].Resources);
            RejectRestore(Clone(life.Player), bad, "resource history is not continuous");
            foreach (string patch in new[] { "{\"gold\":-1}", "{\"energyBudgetCurrent\":101}", "{\"energyBudgetCurrent\":-1}", "{\"fatigue\":101}", "{\"fatigue\":-1}" })
            { PlayerState player = Clone(life.Player); JsonUtility.FromJsonOverwrite(patch, player); RejectRestore(player, Clone(valid), "invalid Player resource bounds: " + patch); }
        }

        private static void AuditLegacyMigration(string directory)
        {
            for (int issued = -1; issued <= 4; issued++)
            {
                PlayerState originalPlayer = Player(0, 35, 0);
                var legacy = new HalfMonthXpProgression(calendar, originalPlayer, Known, Growth, XpPolicy);
                if (issued == -1) Require(legacy.Plan.TrySetSlot(0, Training, out _), "Legacy draft selection failed.");
                else
                {
                    Select(legacy, Mixed); Require(legacy.Plan.TryConfirm(out _, out _), "Legacy confirmation failed.");
                    for (int i = 0; i < issued; i++) Apply(legacy, i, false);
                }
                RunState run = RunState.CreateDebugInitialState(C01, Opening, originalPlayer);
                run.SetLifeProgress(legacy.CaptureState(), 0, issued == 4);
                var envelope = new LegacyRun4(run);
                string original = JsonUtility.ToJson(envelope);
                Require(!original.Contains("resourceMode") && !original.Contains("resourceInputs") && !original.Contains("hasResources"), "Legacy4 fixture accidentally contains Save5 fields.");
                string path = Path.Combine(directory, "legacy4-" + issued + ".json"); File.WriteAllText(path, original);
                string diskBefore = Fingerprint(path);
                Require(RunStateFileStore.TryLoad(path, out RunState migrated, out _) && migrated.SaveVersion == RunState.CurrentSaveVersion &&
                    migrated.LifeProgress.ResourceMode == LifeResourceMode.LegacyXpOnly, "Save4 current plan was not explicitly migrated as XP-only.");
                Require(Fingerprint(path) == diskBefore && JsonUtility.ToJson(new LegacyRun4(migrated)) == original,
                    "Save4 load changed a pre-existing field, charged resources, or rewrote its source.");
                Require(CoreEventResumeValidator.TryValidate(core, migrated, out _, out string coreReason), "Save4 Core validation failed: " + coreReason);
                HalfMonthXpProgression resumed = Restore(migrated.PlayerState, migrated.LifeProgress);
                Resources(resumed.Player, 0, 35, 0);
                string upgradedPath = Path.Combine(directory, "upgraded5-" + issued + ".json");
                RunState again = null;
                Require(RunStateFileStore.TrySave(migrated, upgradedPath, out _) && RunStateFileStore.TryLoad(upgradedPath, out again, out _),
                    "Migrated current legacy plan could not persist in the current schema.");
                resumed = Restore(again.PlayerState, again.LifeProgress);
                Require(resumed.ResourceMode == LifeResourceMode.LegacyXpOnly, "A second load activated resources mid-plan.");
                Resources(resumed.Player, 0, 35, 0);
                if (issued == -1) { Select(resumed, Mixed); Confirm(resumed); }
                if (issued == 0)
                {
                    Require(resumed.TryBeginEdit(out _) && resumed.ResourceMode == LifeResourceMode.LegacyXpOnly,
                        "Editing a migrated unissued plan activated resources.");
                    Confirm(resumed); Resources(resumed.Player, 0, 35, 0);
                }
                for (int i = Math.Max(issued, 0); i < 4; i++) Apply(resumed, i, false);
                Resources(resumed.Player, 0, 35, 0);
                HalfMonthPlan previous = resumed.Plan;
                Require(resumed.TryStartNextPlan(previous, out _) && resumed.HalfMonthOffset == 1 &&
                    resumed.ResourceMode == LifeResourceMode.Resources, "The next actual plan did not activate resources.");
                Resources(resumed.Player, 0, 35, 90);
                string beforeStale = Snapshot(resumed);
                Require(!resumed.TryStartNextPlan(previous, out _) && Snapshot(resumed) == beforeStale, "Legacy transition granted energy twice.");
                Select(resumed, Rest, Rest, Rest, Rest); Confirm(resumed); Apply(resumed, 0); Resources(resumed.Player, 0, 0, 90);
            }
            var resources = NewLife(); Select(resources, Mixed); Confirm(resources);
            RunState spoofed = RunState.CreateDebugInitialState(C01, Opening, resources.Player);
            spoofed.SetLifeProgress(resources.CaptureState(), 0, false);
            JsonUtility.FromJsonOverwrite("{\"saveVersion\":4}", spoofed);
            string spoofBefore = JsonUtility.ToJson(spoofed);
            Require(!spoofed.TryUpgradeLegacyVersion() && JsonUtility.ToJson(spoofed) == spoofBefore,
                "A version4 envelope with new resource effects was silently converted to a free legacy plan.");
            rejected++;
        }

        private static HalfMonthXpProgression NewLife(Func<string, ActivityResourceInput> resources = null, int gold = 60, int fatigue = 0)
        { return new HalfMonthXpProgression(calendar, Player(gold, fatigue, Tuning().GetEnergyBudget(fatigue)), Known, Growth, XpPolicy, Tuning(), resources ?? ResourcesFor); }
        private static PlayerState Player(int gold, int fatigue, int energy)
        {
            PlayerState player = PlayerState.CreateDebugInitialState();
            JsonUtility.FromJsonOverwrite("{\"gold\":" + gold + ",\"fatigue\":" + fatigue + ",\"energyBudgetCurrent\":" + energy + "}", player);
            return player;
        }
        private static bool Known(string id) => id == Training || id == Agility || id == Rest;
        private static ActivityGrowthInput Growth(string id) => !Known(id) ? null : new ActivityGrowthInput(id, id == Training ? "STAT_STAMINA" : id == Agility ? "STAT_AGILITY" : null, id == Rest ? 0 : 8);
        private static ActivityResourceInput ResourcesFor(string id) => !Known(id) ? null : new ActivityResourceInput(id, 0, id == Rest ? 0 : 20, id == Rest ? -50 : 4);
        private static void Select(HalfMonthXpProgression life, params string[] ids)
        { for (int i = 0; i < ids.Length; i++) Require(life.Plan.TrySetSlot(i, ids[i], out _), "Could not select fixture slot " + i); }
        private static void Confirm(HalfMonthXpProgression life)
        { Require(life.TryConfirmPlan(out PlanXpSettlementFailure failure), "Resource confirmation failed: " + failure); }
        private static PlanXpReceipt Apply(HalfMonthXpProgression life, int slot, bool expectResources = true)
        {
            Require(life.TryApplySlot(life.Plan, slot, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure), "Activity failed at " + slot + ": " + failure);
            Require(receipt != null && receipt.HasResources == expectResources, "Resource receipt presence differs from plan mode."); return receipt;
        }
        private static void RejectConfirm(HalfMonthXpProgression life, PlanXpSettlementFailure expected, string label)
        {
            string before = Snapshot(life);
            Require(!life.TryConfirmPlan(out PlanXpSettlementFailure failure) && failure == expected && Snapshot(life) == before,
                "Failed confirmation was not atomic or returned wrong failure: " + label + " / " + failure);
            rejected++;
        }
        private static RunState RoundTrip(HalfMonthXpProgression life, string path)
        {
            RunState run = RunState.CreateDebugInitialState(C01, Opening, life.Player); run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            string before = JsonUtility.ToJson(run);
            RunState loaded = null;
            Require(RunStateFileStore.TrySave(run, path, out long bytes) && bytes > 0 && RunStateFileStore.TryLoad(path, out loaded, out _), "Resource disk roundtrip failed.");
            Require(JsonUtility.ToJson(loaded) == before && !ReferenceEquals(loaded.PlayerState, life.Player), "Resource disk load changed fields or reused Player identity.");
            return loaded;
        }
        private static HalfMonthXpProgression Restore(PlayerState player, LifeProgressState saved, Func<string, ActivityResourceInput> resources = null, Func<string, ActivityGrowthInput> growth = null)
        {
            string before = JsonUtility.ToJson(player);
            Require(HalfMonthXpProgression.TryRestore(calendar, player, Known, growth ?? Growth, XpPolicy, saved,
                Tuning(), resources ?? ResourcesFor, out HalfMonthXpProgression restored, out string reason), "Valid resource restore failed: " + reason);
            Require(JsonUtility.ToJson(player) == before, "Restore applied or initialized resources."); return restored;
        }
        private static void RejectRestore(PlayerState player, LifeProgressState saved, string label)
        {
            string beforePlayer = JsonUtility.ToJson(player), beforeSave = JsonUtility.ToJson(saved);
            Require(!HalfMonthXpProgression.TryRestore(calendar, player, Known, Growth, XpPolicy, saved, Tuning(), ResourcesFor,
                out HalfMonthXpProgression restored, out string reason) && restored == null && !string.IsNullOrWhiteSpace(reason), "Corrupt resources accepted: " + label);
            Require(beforePlayer == JsonUtility.ToJson(player) && beforeSave == JsonUtility.ToJson(saved), "Rejected restore mutated input: " + label); rejected++;
        }
        private static void Resources(PlayerState player, int gold, int fatigue, int energy)
        { Require(player.Gold == gold && player.Fatigue == fatigue && player.EnergyBudgetCurrent == energy,
            "Expected Gold/Fatigue/Energy " + gold + "/" + fatigue + "/" + energy + ", got " + player.Gold + "/" + player.Fatigue + "/" + player.EnergyBudgetCurrent); }
        private static void Progress(PlayerState player, string id, int value, int xp)
        { Require(player.TryGetStatProgress(id, out int actual, out int remainder) && actual == value && remainder == xp, "XP differs after resource processing: " + id); }
        private static void SetStat(PlayerState player, string id, int value, int xp)
        { foreach (StatStateEntry entry in player.Stats) if (entry.StatId.Value == id) { JsonUtility.FromJsonOverwrite("{\"value\":" + value + ",\"xp\":" + xp + "}", entry); return; } throw new InvalidOperationException("Stat fixture missing."); }
        private static LifeProgressState Patch(LifeProgressState source, string patch) { LifeProgressState copy = Clone(source); JsonUtility.FromJsonOverwrite(patch, copy); return copy; }
        private static T Clone<T>(T value) => JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        private static string Snapshot(HalfMonthXpProgression life) => JsonUtility.ToJson(life.Player) + "|" + JsonUtility.ToJson(life.CaptureState());
        private static string Fingerprint(string path) => Hash(path) + "|" + Hash(path + ".tmp") + "|" + Hash(path + ".bak");
        private static string Hash(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (SHA256 sha = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
        private static void CaptureLog(string message, string stack, LogType type)
        { if (type == LogType.Error || type == LogType.Assert || type == LogType.Exception) firstError = firstError ?? message; }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

        // Exact Save4 layout. New resource fields must be absent, not zero-valued Save5 fields.
        [Serializable] private sealed class LegacyRun4
        {
            public int saveVersion = 4; public string runId; public int runSeed, halfMonthIndex;
            public bool hasLifeProgress; public LegacyLife4 lifeProgress; public bool lifeCoreVisitActive;
            public StableId currentEventId, currentNodeId; public ActiveCoreEventState activeCoreEventState; public EventStateStore eventStates;
            public PlayerState playerState; public MemoryState memoryState; public RelationStateStore relationStates;
            public JobEvidenceState jobEvidenceState; public StyleState styleState;
            public LegacyRun4(RunState run)
            {
                runId = run.RunId; runSeed = run.RunSeed; halfMonthIndex = run.HalfMonthIndex; hasLifeProgress = run.LifeProgress != null;
                lifeProgress = run.LifeProgress == null ? null : new LegacyLife4(run.LifeProgress); lifeCoreVisitActive = run.LifeCoreVisitActive;
                currentEventId = run.CurrentEventId; currentNodeId = run.CurrentNodeId; activeCoreEventState = run.ActiveCoreEventState;
                eventStates = run.EventStates; playerState = run.PlayerState; memoryState = run.MemoryState; relationStates = run.RelationStates;
                jobEvidenceState = run.JobEvidenceState; styleState = run.StyleState;
            }
        }
        [Serializable] private sealed class LegacyLife4
        {
            public int halfMonthOffset; public string[] activityIds; public bool confirmed, hasSettlement; public LegacyXp4 settlement;
            public LegacyLife4(LifeProgressState life)
            {
                halfMonthOffset = life.HalfMonthOffset; activityIds = new string[life.ActivityIds.Count];
                for (int i = 0; i < activityIds.Length; i++) activityIds[i] = life.ActivityIds[i];
                confirmed = life.IsConfirmed; hasSettlement = life.HasSettlement;
                settlement = life.Settlement == null ? null : new LegacyXp4(life.Settlement);
            }
        }
        [Serializable] private sealed class LegacyXp4
        {
            public int overflowPolicy, nextSlotIndex; public LifeXpInputState[] entries; public LegacyReceipt4[] receipts; public LifeXpStatState[] expectedStats;
            public LegacyXp4(LifeXpSettlementState saved)
            {
                overflowPolicy = saved.OverflowPolicy; nextSlotIndex = saved.NextSlotIndex;
                entries = new LifeXpInputState[saved.Entries.Count]; for (int i = 0; i < entries.Length; i++) entries[i] = saved.Entries[i];
                receipts = new LegacyReceipt4[saved.Receipts.Count]; for (int i = 0; i < receipts.Length; i++) receipts[i] = new LegacyReceipt4(saved.Receipts[i]);
                expectedStats = new LifeXpStatState[saved.ExpectedStats.Count]; for (int i = 0; i < expectedStats.Length; i++) expectedStats[i] = saved.ExpectedStats[i];
            }
        }
        [Serializable] private sealed class LegacyReceipt4
        {
            public int slotIndex; public string activityId, statId; public int awardedXp, beforeValue, beforeXp, afterValue, afterXp; public long discardedXp;
            public LegacyReceipt4(LifeXpReceiptState value)
            {
                slotIndex = value.SlotIndex; activityId = value.ActivityId; statId = value.StatId; awardedXp = value.AwardedXp;
                beforeValue = value.BeforeValue; beforeXp = value.BeforeXp; afterValue = value.AfterValue; afterXp = value.AfterXp; discardedXp = value.DiscardedXp;
            }
        }
    }
}
#endif
