#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Boundary and Save5-to-current policy audit. Optional explicit copied-save fixture is read only.</summary>
    public static class FatiguePolicyAudit
    {
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Stat = "STAT_STAMINA";
        private static readonly LifeCalendar Calendar = new LifeCalendar(3, 5, 4);
        private static LifeResourcePolicy Current;
        private static bool ownerFixtureAudited;

        [MenuItem("UDT3/Debug/Life/Run Fatigue Policy Audit")]
        public static void Execute()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Fatigue audit requires the isolated batch project.");
            var data = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Require(data != null && RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00").SaveVersion == RunState.CurrentSaveVersion, "Resource asset or current Save schema is missing.");
            string assetBefore = JsonUtility.ToJson(data);
            Current = data.CreatePolicy();
            AuditBoundaries();
            AuditNewPlanResume();
            AuditExhaustedRecovery();
            for (int applied = 0; applied <= 4; applied++) AuditPreviousExplicitPlan(applied);
            for (int applied = 0; applied <= 4; applied++) AuditLegacyPlan(applied);
            AuditMalformedPolicies();
            AuditOptionalOwnerFixture(data);
            Require(JsonUtility.ToJson(data) == assetBefore, "Fatigue audit mutated the resource asset.");
            Debug.Log("[UDT3] FATIGUE POLICY AUDIT PASS | Thresholds:30/60/80 | BoundaryCases:8" +
                " | CurrentSlotResume:4/4 | LegacyV5CursorCases:5/5 | PreviousV1CursorCases:5/5 | ExhaustedRecovery:PASS | FrozenOldPolicy:PRESERVED" +
                " | NextPlanNewPolicy:ONCE | MissingAndSpoofedSchema:REJECTED | SaveVersion:" + RunState.CurrentSaveVersion + " | DiskWrites:NONE");
        }

        /// <summary>Current Save23/v1-to-v2 policy coverage, independent of older synthetic Save5 fixtures.</summary>
        public static void ExecuteCurrentPolicyRegression()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Fatigue audit requires the isolated batch project.");
            var data = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Require(data != null, "Production resource asset is missing.");
            string assetBefore = JsonUtility.ToJson(data);
            Current = data.CreatePolicy();
            AuditBoundaries();
            AuditNewPlanResume();
            AuditExhaustedRecovery();
            for (int applied = 0; applied <= 4; applied++) AuditPreviousExplicitPlan(applied);
            AuditMalformedPolicies(false);
            Require(JsonUtility.ToJson(data) == assetBefore, "Fatigue audit mutated the resource asset.");
            Debug.Log("[UDT3] CURRENT FATIGUE POLICY REGRESSION PASS | Budgets:100/80/50/20 | BoundaryCases:8" +
                " | CurrentSlotResume:4/4 | PreviousV1CursorCases:5/5 | Exhausted80And100:RECOVERED" +
                " | MalformedV2:REJECTED | HistoricalSave5:NOT_RUN | DiskWrites:NONE");
        }

        private static LifeResourcePolicy Legacy() => new LifeResourcePolicy(100, 0, 100, 30, 10, 30,
            new[] { 100, 108, 116, 124, 132 }, new[] { 20, 40, 60, 80 }, 5);

        private static void AuditOptionalOwnerFixture(LifeResourceDefinition resourceData)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            string inputPath = null;
            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i] != "-lifeMigrationFixturePath") continue;
                Require(inputPath == null && i + 1 < arguments.Length, "Copied-save fixture argument is missing or duplicated.");
                inputPath = arguments[++i];
            }
            if (inputPath == null || ownerFixtureAudited) return;
            Require(Path.IsPathRooted(inputPath) &&
                string.Equals(Path.GetFileName(inputPath), "owner-life-v5-fixture.json", StringComparison.OrdinalIgnoreCase),
                "The optional migration audit requires an explicit absolute copied-fixture path.");
            string path = Path.GetFullPath(inputPath);
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            Require(catalog != null && calendarData != null, "Copied-save migration audit dependencies are missing.");
            resourceData.Validate(catalog);
            string assetsBefore = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(resourceData);

            // Load/deserialize the supplied copy once. Keep a read-only sharing lock throughout;
            // the final stream pass only hashes the same file to prove its bytes stayed unchanged.
            using (var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var bytes = new MemoryStream())
            using (SHA256 sha = SHA256.Create())
            {
                source.CopyTo(bytes);
                byte[] content = bytes.ToArray();
                string beforeHash = Convert.ToBase64String(sha.ComputeHash(content));
                string json = Encoding.UTF8.GetString(content).TrimStart('\uFEFF');
                RunState saved = JsonUtility.FromJson<RunState>(json);
                Require(saved != null && saved.SaveVersion == 5 && saved.LifeProgress != null,
                    "The copied fixture must contain a real version5 life save.");
                string normalizedBefore = LegacyComparable(JsonUtility.ToJson(saved));
                string playerBefore = JsonUtility.ToJson(saved.PlayerState);
                string storyBefore = StorySnapshot(saved);
                string planBefore = LegacyComparable(JsonUtility.ToJson(saved.LifeProgress));
                int offsetBefore = saved.HalfMonthIndex;
                int appliedBefore = saved.LifeProgress.Settlement?.NextSlotIndex ?? 0;
                Require(saved.TryUpgradeLegacyVersion() && saved.SaveVersion == RunState.CurrentSaveVersion,
                    "Copied owner fixture failed version5 migration.");
                Require(LegacyPurchaseFixture.HasEmptyCurrentSchema(saved.LifeProgress),
                    "Owner Save5 migration must add only the current empty purchase schema.");
                Require(LegacyComparable(JsonUtility.ToJson(saved)) == normalizedBefore &&
                    JsonUtility.ToJson(saved.PlayerState) == playerBefore && StorySnapshot(saved) == storyBefore,
                    "Copied owner migration changed pre-existing life or story fields.");

                ActivityGrowthInput ResolveGrowth(string id)
                {
                    PlanActivityCard card = catalog.FindCard(id);
                    return card == null ? null : new ActivityGrowthInput(card.ActivityId.Value, card.PrimaryStatId.Value, card.PrimaryXp);
                }
                Require(HalfMonthXpProgression.TryRestore(calendarData.CreateCalendar(), saved.PlayerState,
                    catalog.IsKnownActivity, ResolveGrowth, StatXpOverflowPolicy.RequireDecision, saved.LifeProgress,
                    Current, id => resourceData.Resolve(catalog, id), out HalfMonthXpProgression restored, out _),
                    "Copied owner fixture could not restore under the current catalog and new future policy.");
                Require(ReferenceEquals(restored.Player, saved.PlayerState) && restored.HalfMonthOffset == offsetBefore &&
                    (restored.Settlement?.NextSlotIndex ?? 0) == appliedBefore &&
                    LegacyComparable(JsonUtility.ToJson(restored.CaptureState())) == planBefore &&
                    JsonUtility.ToJson(saved.PlayerState) == playerBefore && StorySnapshot(saved) == storyBefore &&
                    LegacyComparable(JsonUtility.ToJson(saved)) == normalizedBefore,
                    "Copied owner restoration changed the current plan, receipts, progression, resources, or story records.");
                source.Position = 0;
                Require(Convert.ToBase64String(sha.ComputeHash(source)) == beforeHash, "Copied owner fixture bytes changed during the audit.");
            }
            Require(JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(resourceData) == assetsBefore,
                "Copied owner migration audit changed source assets.");
            ownerFixtureAudited = true;
            Debug.Log("[UDT3] OWNER LIFE V5 MIGRATION FIXTURE PASS | Schema:5_to_" + RunState.CurrentSaveVersion + " | ExistingFields:PRESERVED" +
                " | Restore:PASS | FileHash:UNCHANGED | ActivityAndCalendarActions:0 | DiskWrites:NONE");
        }

        private static string LegacyComparable(string json) => ToLegacyJson(json)
            .Replace(",\"fatiguePolicyVersion\":0", "")
            .Replace(",\"fatigueThresholds\":null", "");

        private static string StorySnapshot(RunState state) => JsonUtility.ToJson(state.EventStates) + "|" +
            JsonUtility.ToJson(state.ActiveCoreEventState) + "|" + JsonUtility.ToJson(state.MemoryState) + "|" +
            JsonUtility.ToJson(state.RelationStates) + "|" + JsonUtility.ToJson(state.JobEvidenceState) + "|" +
            JsonUtility.ToJson(state.StyleState);

        private static void AuditBoundaries()
        {
            int[] fatigue = { 0, 29, 30, 59, 60, 79, 80, 100 };
            int[] budgets = { 100, 100, 80, 80, 50, 50, 20, 20 };
            Require(Current.UsesExplicitFatigueThresholds && Current.FatigueThresholds.Count == 3 &&
                Current.FatigueThresholds[0] == 30 && Current.FatigueThresholds[1] == 60 && Current.FatigueThresholds[2] == 80,
                "Production fatigue thresholds differ from the accepted setting.");
            Require(Current.UsesExplicitFatigueEnergyPenalties && Current.FatigueEnergyPenalties.Count == 3 &&
                Current.FatigueEnergyPenalties[0] == 20 && Current.FatigueEnergyPenalties[1] == 50 && Current.FatigueEnergyPenalties[2] == 80,
                "Production fatigue energy penalties differ from the accepted setting.");
            int[] levels = { 0, 0, 1, 1, 2, 2, 3, 3 };
            for (int i = 0; i < fatigue.Length; i++)
            {
                Require(Current.GetEnergyBudget(fatigue[i]) == budgets[i], "Fatigue budget boundary: " + fatigue[i]);
                Require(Current.GetFatigueLevel(fatigue[i]) == levels[i], "Fatigue label boundary: " + fatigue[i]);
            }
            Require(!Legacy().UsesExplicitFatigueThresholds && Legacy().GetEnergyBudget(80) == 80 &&
                Legacy().GetEnergyBudget(89) == 80 && Legacy().GetEnergyBudget(90) == 70, "Existing constructor changed legacy policy.");
            int[] detached = { 30, 60, 80 };
            var policy = new LifeResourcePolicy(100, 0, 100, 30, 10, 30,
                new[] { 100 }, new[] { 20 }, 5, detached);
            detached[2] = 90;
            Require(policy.GetEnergyBudget(80) == 70, "Policy retained a mutable threshold array.");
            int[] detachedThresholds = { 30, 60, 80 }, detachedPenalties = { 20, 50, 80 };
            var stepped = new LifeResourcePolicy(100, 0, 100, 30, 10, 80,
                new[] { 100 }, new[] { 20 }, 5, detachedThresholds, detachedPenalties);
            detachedThresholds[2] = 90; detachedPenalties[2] = 100;
            Require(stepped.GetEnergyBudget(80) == 20 && stepped.GetFatigueLevel(80) == 3 && stepped.FatigueEnergyPenalties[2] == 80,
                "Explicit policy retained mutable caller arrays.");
            RejectEnergyPenalties(Array.Empty<int>());
            RejectEnergyPenalties(new[] { 20, 50 });
            RejectEnergyPenalties(new[] { 20, 50, 80, 90 });
            RejectEnergyPenalties(new[] { 20, 10, 80 });
            RejectEnergyPenalties(new[] { -1, 50, 80 });
            RejectEnergyPenalties(new[] { 20, 50, 81 });
            RejectEnergyPenalties(new[] { 20, 50, 101 });
            RejectPolicy(Array.Empty<int>());
            RejectPolicy(new[] { 30, 30, 80 });
            RejectPolicy(new[] { 30, 80, 60 });
            RejectPolicy(new[] { 0, 60, 80 });
            RejectPolicy(new[] { 30, 60, 101 });
        }

        private static void AuditNewPlanResume()
        {
            HalfMonthXpProgression life = Create(Current, 48);
            for (int slot = 0; slot < 4; slot++)
            {
                Apply(life, slot);
                RunState run = CreateRun(life);
                string json = JsonUtility.ToJson(run);
                var loaded = JsonUtility.FromJson<RunState>(json);
                Require(loaded.TryUpgradeLegacyVersion() && JsonUtility.ToJson(loaded) == json,
                    "Current policy load mutated saved values.");
                life = Restore(loaded);
                Require(life.Settlement.NextSlotIndex == slot + 1 && life.ResourceBudgetLimit == 80 &&
                    life.Player.EnergyBudgetCurrent == 80 - (slot + 1) * 20,
                    "Slot restore changed the cursor or replenished energy.");
                string before = Snapshot(life);
                Require(!life.TryApplySlot(life.Plan, slot, out _, out _) && Snapshot(life) == before,
                    "Restored slot was applied twice.");
            }
            Require(life.Player.Fatigue == 64 && life.Player.Gold == 60 &&
                life.Player.TryGetStatProgress(Stat, out int value, out int xp) && value == 13 && xp == 7,
                "New policy changed existing activity costs, Gold, or XP.");
            HalfMonthPlan finished = life.Plan;
            Require(life.TryStartNextPlan(finished, out _) && life.Player.EnergyBudgetCurrent == 50 && life.ResourceBudgetLimit == 50,
                "New policy did not use final fatigue at the next half-month.");
            string next = Snapshot(life);
            Require(!life.TryStartNextPlan(finished, out _) && Snapshot(life) == next, "Repeated next plan replenished energy.");
        }

        private static void AuditLegacyPlan(int applied)
        {
            HalfMonthXpProgression original = Create(Legacy(), 68);
            for (int slot = 0; slot < applied; slot++) Apply(original, slot);
            string legacyJson = ToLegacyJson(JsonUtility.ToJson(CreateRun(original)));
            Require(!legacyJson.Contains("fatiguePolicyVersion") && !legacyJson.Contains("usesExplicitFatigueThresholds") &&
                !legacyJson.Contains("fatigueThresholds"), "Legacy fixture contains Save6 policy fields.");
            var loaded = JsonUtility.FromJson<RunState>(legacyJson);
            string playerBefore = JsonUtility.ToJson(loaded.PlayerState);
            // Save14 legitimately adds an empty purchase schema. Every pre-existing settlement
            // field still has to match byte for byte, including frozen inputs, receipts and XP.
            string receiptsBefore = LegacyPurchaseFixture.Strip(JsonUtility.ToJson(loaded.LifeProgress.Settlement));
            Require(loaded.SaveVersion == 5 && loaded.TryUpgradeLegacyVersion() && loaded.SaveVersion == RunState.CurrentSaveVersion,
                "Genuine Save5 policy failed migration.");
            Require(ToLegacyJson(JsonUtility.ToJson(loaded)) == legacyJson &&
                JsonUtility.ToJson(loaded.PlayerState) == playerBefore &&
                LegacyPurchaseFixture.Strip(JsonUtility.ToJson(loaded.LifeProgress.Settlement)) == receiptsBefore,
                "Migration changed old policy numbers, resources, receipts, or XP.");
            Require(LegacyPurchaseFixture.HasEmptyCurrentSchema(loaded.LifeProgress),
                "Save5 migration invented purchases or omitted the current purchase schema.");
            // Persisted migrated plans must be valid current-schema saves, while retaining uniform thresholds.
            var persisted = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(loaded));
            Require(persisted.TryUpgradeLegacyVersion(), "Migrated legacy policy cannot reload in Save7.");
            HalfMonthXpProgression resumed = Restore(persisted);
            Require(resumed.ResourceBudgetLimit == 80 && resumed.Settlement.NextSlotIndex == applied,
                "Legacy resume replaced the current plan's budget or cursor.");
            for (int slot = applied; slot < 4; slot++) Apply(resumed, slot);
            Require(resumed.Player.Fatigue == 84 && resumed.Player.EnergyBudgetCurrent == 0 && resumed.Player.Gold == 60 &&
                resumed.Player.TryGetStatProgress(Stat, out int value, out int xp) && value == 13 && xp == 7,
                "Legacy resume reapplied or changed an activity effect.");
            Require(resumed.TryStartNextPlan(resumed.Plan, out _) && resumed.ResourceBudgetLimit == 20 &&
                resumed.Player.EnergyBudgetCurrent == 20 && resumed.Player.Fatigue == 84,
                "Migrated plan did not switch to new tuning only at its next half-month.");
        }

        private static void AuditMalformedPolicies(bool includeHistoricalLegacy = true)
        {
            string current = JsonUtility.ToJson(CreateRun(Create(Current, 48)));
            Require(current.Contains("\"fatiguePolicyVersion\":2") && current.Contains("\"fatigueEnergyPenalties\":[20,50,80]"),
                "New policy fixture is missing its version2 energy table.");
            RejectEnvelope(current.Replace("\"fatiguePolicyVersion\":2", "\"fatiguePolicyVersion\":0"));
            RejectEnvelope(current.Replace("\"fatiguePolicyVersion\":2", "\"fatiguePolicyVersion\":1"));
            RejectEnvelope(current.Replace("\"fatiguePolicyVersion\":2", "\"fatiguePolicyVersion\":3"));
            RejectEnvelope(current.Replace(",\"fatiguePolicyVersion\":2", ""));
            RejectEnvelope(current.Replace(",\"fatigueThresholds\":[30,60,80]", ""));
            RejectEnvelope(current.Replace("\"fatigueThresholds\":[30,60,80]", "\"fatigueThresholds\":[]"));
            RejectEnvelope(current.Replace("\"fatigueThresholds\":[30,60,80]", "\"fatigueThresholds\":[30,60,60]"));
            RejectEnvelope(current.Replace("\"usesExplicitFatigueThresholds\":true", "\"usesExplicitFatigueThresholds\":false"));
            RejectEnvelope(current.Replace(",\"fatigueEnergyPenalties\":[20,50,80]", ""));
            foreach (string malformed in new[] { "[]", "[20,50]", "[20,50,80,90]", "[20,10,80]", "[-1,50,80]", "[20,50,81]", "[20,50,101]" })
                RejectEnvelope(current.Replace("\"fatigueEnergyPenalties\":[20,50,80]", "\"fatigueEnergyPenalties\":" + malformed));
            RejectEnvelope(current.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":5"));
            if (includeHistoricalLegacy)
            {
                string legacy = ToLegacyJson(JsonUtility.ToJson(CreateRun(Create(Legacy(), 68))));
                RejectEnvelope(legacy.Replace("\"fatiguePenaltyStep\":30", "\"fatiguePenaltyStep\":0"));
                RejectEnvelope(legacy.Replace("\"saveVersion\":5", "\"saveVersion\":" + RunState.CurrentSaveVersion));
            }
        }

        private static void AuditPreviousExplicitPlan(int applied)
        {
            var old = new LifeResourcePolicy(100, 0, 100, 30, 10, 30,
                new[] { 100, 108, 116, 124, 132 }, new[] { 20, 40, 60, 80 }, 5, new[] { 30, 60, 80 });
            HalfMonthXpProgression original = Create(old, 68);
            for (int slot = 0; slot < applied; slot++) Apply(original, slot);
            string json = JsonUtility.ToJson(CreateRun(original));
            if (applied % 2 == 0) json = json.Replace(",\"fatigueEnergyPenalties\":[]", "").Replace(",\"fatigueEnergyPenalties\":null", "");
            Require(json.Contains("\"fatiguePolicyVersion\":1"), "Previous explicit fixture must use policy version1.");
            RunState saved = JsonUtility.FromJson<RunState>(json);
            Require(saved.TryUpgradeLegacyVersion(), "Version1 explicit policy failed current-save validation.");
            string before = JsonUtility.ToJson(saved.PlayerState) + JsonUtility.ToJson(saved.LifeProgress);
            HalfMonthXpProgression resumed = Restore(saved);
            Require(before == JsonUtility.ToJson(saved.PlayerState) + JsonUtility.ToJson(saved.LifeProgress) &&
                resumed.ResourceBudgetLimit == 80 && resumed.Settlement.NextSlotIndex == applied,
                "Version1 restoration changed frozen resource values or cursor.");
            for (int slot = applied; slot < 4; slot++) Apply(resumed, slot);
            Require(resumed.Player.Fatigue == 84 && resumed.Player.EnergyBudgetCurrent == 0,
                "Version1 frozen plan was recalculated under the new policy.");
            Require(resumed.TryStartNextPlan(resumed.Plan, out _) && resumed.ResourceBudgetLimit == 20 && resumed.Player.EnergyBudgetCurrent == 20,
                "Version1 plan failed to switch to the current policy at the next half-month.");
        }

        private static void AuditExhaustedRecovery()
        {
            const string rest = "ACT_REST_HOME";
            bool KnownRecovery(string id) => id == Training || id == rest;
            ActivityGrowthInput GrowthRecovery(string id) => !KnownRecovery(id) ? null :
                new ActivityGrowthInput(id, id == Training ? Stat : null, id == Training ? 8 : 0);
            ActivityResourceInput ResourceRecovery(string id) => !KnownRecovery(id) ? null :
                new ActivityResourceInput(id, 0, id == Training ? 18 : 0, id == Training ? 4 : -50);
            foreach (int initialFatigue in new[] { 80, 100 })
            {
                PlayerState player = PlayerState.CreateLifeInitialState(0);
                JsonUtility.FromJsonOverwrite("{\"fatigue\":" + initialFatigue + "}", player);
                var life = new HalfMonthXpProgression(Calendar, player, KnownRecovery, GrowthRecovery,
                    StatXpOverflowPolicy.RequireDecision, Current, ResourceRecovery);
                Require(life.ResourceBudgetLimit == 20 && player.EnergyBudgetCurrent == 20,
                    "Exhausted player did not start at20 energy.");
                for (int slot = 0; slot < 4; slot++) Require(life.Plan.TrySetSlot(slot, slot < 2 ? Training : rest, out _), "Recovery rejection fixture slot.");
                string before = Snapshot(life);
                Require(!life.TryConfirmPlan(out var failure) && failure == PlanXpSettlementFailure.InsufficientEnergy && Snapshot(life) == before,
                    "Exhausted over-budget plan was accepted or partially mutated.");
                Require(life.Plan.TrySetSlot(1, rest, out _) && life.TryConfirmPlan(out _), "Training plus three rest slots must remain affordable.");
                for (int slot = 0; slot < 4; slot++)
                {
                    Apply(life, slot);
                    Require(player.EnergyBudgetCurrent == 2, "Rest refunded current-plan energy.");
                    RunState run = CreateRun(life); var saved = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
                    HalfMonthXpProgression restored = null;
                    Require(saved.TryUpgradeLegacyVersion() && HalfMonthXpProgression.TryRestore(Calendar, saved.PlayerState,
                        KnownRecovery, GrowthRecovery, StatXpOverflowPolicy.RequireDecision, saved.LifeProgress, Current, ResourceRecovery,
                        out restored, out _), "Exhausted recovery checkpoint failed roundtrip.");
                    life = restored; player = life.Player;
                }
                Require(player.Fatigue == 0 && life.TryStartNextPlan(life.Plan, out _) &&
                    player.EnergyBudgetCurrent == 100 && life.ResourceBudgetLimit == 100,
                    "Exhausted zero-Gold player could not recover the next plan.");
            }
        }

        private static void RejectEnergyPenalties(int[] penalties)
        {
            try
            {
                new LifeResourcePolicy(100, 0, 100, 30, 10, 80, new[] { 100 }, new[] { 20 }, 5,
                    new[] { 30, 60, 80 }, penalties);
            }
            catch (ArgumentException) { return; }
            throw new InvalidOperationException("Malformed explicit fatigue energy penalties were accepted.");
        }

        private static void RejectEnvelope(string json)
        {
            RunState malformed = JsonUtility.FromJson<RunState>(json);
            string before = JsonUtility.ToJson(malformed);
            Require(!malformed.TryUpgradeLegacyVersion() && JsonUtility.ToJson(malformed) == before,
                "Missing, corrupt, or falsely versioned fatigue policy was accepted or mutated.");
        }
        private static void RejectPolicy(int[] thresholds)
        {
            try
            {
                new LifeResourcePolicy(100, 0, 100, 30, 10, 30, new[] { 100 }, new[] { 20 }, 5, thresholds);
            }
            catch (ArgumentException) { return; }
            throw new InvalidOperationException("Malformed explicit fatigue boundaries were accepted.");
        }
        private static HalfMonthXpProgression Create(LifeResourcePolicy policy, int fatigue)
        {
            PlayerState player = PlayerState.CreateLifeInitialState(60);
            JsonUtility.FromJsonOverwrite("{\"fatigue\":" + fatigue + "}", player);
            var life = new HalfMonthXpProgression(Calendar, player, Known, Growth,
                StatXpOverflowPolicy.RequireDecision, policy, ResourcesFor);
            for (int slot = 0; slot < 4; slot++) Require(life.Plan.TrySetSlot(slot, Training, out _), "Fixture slot failed.");
            Require(life.TryConfirmPlan(out _), "Fixture confirmation failed.");
            return life;
        }
        private static RunState CreateRun(HalfMonthXpProgression life)
        {
            RunState run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", life.Player);
            run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            return run;
        }
        private static HalfMonthXpProgression Restore(RunState saved)
        {
            string before = JsonUtility.ToJson(saved);
            Require(HalfMonthXpProgression.TryRestore(Calendar, saved.PlayerState, Known, Growth,
                StatXpOverflowPolicy.RequireDecision, saved.LifeProgress, Current, ResourcesFor,
                out HalfMonthXpProgression life, out string reason), "Fatigue resume failed: " + reason);
            Require(JsonUtility.ToJson(saved) == before, "Restoration wrote into the saved player or plan.");
            return life;
        }
        private static void Apply(HalfMonthXpProgression life, int slot) =>
            Require(life.TryApplySlot(life.Plan, slot, out _, out _), "Fixture activity failed: " + slot);
        private static bool Known(string id) => id == Training;
        private static ActivityGrowthInput Growth(string id) => Known(id) ? new ActivityGrowthInput(id, Stat, 8) : null;
        private static ActivityResourceInput ResourcesFor(string id) => Known(id) ? new ActivityResourceInput(id, 0, 20, 4) : null;
        private static string Snapshot(HalfMonthXpProgression life) => JsonUtility.ToJson(life.Player) + JsonUtility.ToJson(life.CaptureState());
        private static string ToLegacyJson(string current) => ActivityHistoryAudit.WithoutHistory(ActivityHistoryAudit.WithoutRoutineDialogue(current))
            .Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":5")
            .Replace(",\"fatiguePolicyVersion\":1", "")
            .Replace(",\"usesExplicitFatigueThresholds\":false", "")
            .Replace(",\"fatigueThresholds\":[]", "")
            .Replace(",\"fatigueEnergyPenalties\":[]", "")
            .Replace(",\"fatigueEnergyPenalties\":null", "");
        private static void Require(bool condition, string reason)
        { if (!condition) throw new InvalidOperationException(reason); }
    }
}
#endif
