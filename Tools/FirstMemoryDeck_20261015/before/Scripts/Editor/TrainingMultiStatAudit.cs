#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Independent owner-approved 4/2/2 contracts and transaction/Save17 regressions. Writes only isolated temporary fixtures.</summary>
    public static class TrainingMultiStatAudit
    {
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string Stamina = "STAT_STAMINA", Agility = "STAT_AGILITY", Prediction = "STAT_INTUITION";
        private const StatXpOverflowPolicy Policy = StatXpOverflowPolicy.RequireDecision;
        private static ActivityPlanCatalog catalog;
        private static LifeResourceDefinition resourceData;
        private static LifeCalendar calendar;
        private static int assertions, rejected;
        private static readonly string[][] Approved = {
            new[] { Training, Stamina, Agility, Prediction },
            new[] { "ACT_TRAIN_SELF_KNOWLEDGE_BASIC", "STAT_KNOWLEDGE", "STAT_OBSERVATION", "STAT_CREATIVITY" },
            new[] { "ACT_TRAIN_SELF_AGILITY_BASIC", Agility, "STAT_CREATIVITY", Stamina },
            new[] { "ACT_TRAIN_SELF_CRAFT_BASIC", "STAT_CRAFT", "STAT_OBSERVATION", "STAT_CREATIVITY" },
            new[] { "ACT_TRAIN_SELF_OBSERVATION_BASIC", "STAT_OBSERVATION", "STAT_EMPATHY", "STAT_CREATIVITY" },
            new[] { "ACT_TRAIN_SELF_EMPATHY_BASIC", "STAT_EMPATHY", "STAT_OBSERVATION", "STAT_KNOWLEDGE" },
            new[] { "ACT_TRAIN_SELF_CREATIVITY_BASIC", "STAT_CREATIVITY", Prediction, "STAT_KNOWLEDGE" }
        };

        [MenuItem("UDT3/Debug/Life/Run Training 4-2-2 Audit")]
        public static void Execute()
        {
            RequireIsolatedBatch();
            assertions = rejected = 0;
            catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            string[] resourceGuids = AssetDatabase.FindAssets("t:LifeResourceDefinition");
            Require(catalog != null && dates != null && resourceGuids.Length == 1, "Production planning assets missing.");
            resourceData = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>(AssetDatabase.GUIDToAssetPath(resourceGuids[0]));
            catalog.Validate(); resourceData.Validate(catalog); calendar = dates.CreateCalendar();
            string beforeAssets = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(resourceData) + JsonUtility.ToJson(dates);
            string beforeSave = SaveFingerprint(RunStateFileStore.GetDebugSavePath());
            string ownerPath = Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_phase7_full18_owner.json");
            string beforeOwner = SaveFingerprint(ownerPath);
            string root = Path.GetFullPath(Path.Combine(Application.temporaryCachePath, "UDT3_Training422Audit", Guid.NewGuid().ToString("N")));
            Require(root.StartsWith(Path.GetFullPath(Application.temporaryCachePath).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "Fixture path escaped the temporary cache.");
            Directory.CreateDirectory(root);
            try
            {
                Require(RunState.CurrentSaveVersion == 18, "Multi-stat frozen effects require SaveVersion17.");
                AuditSevenCombinations();
                AuditPreviewAndRepeatedSlots();
                AuditAtomicFailures();
                AuditMixedPlan();
                AuditFrozenContent();
                AuditEveryDiskCursor(root);
                AuditSave17CardSchemaMigration(root);
                AuditSave16Migration(root);
                AuditSave16AbsenceMigration(root);
                AuditMalformedSnapshots();
                Require(beforeAssets == JsonUtility.ToJson(catalog) + JsonUtility.ToJson(resourceData) + JsonUtility.ToJson(dates),
                    "Audit mutated production content assets.");
                Require(beforeSave == SaveFingerprint(RunStateFileStore.GetDebugSavePath()) && beforeOwner == SaveFingerprint(ownerPath),
                    "Audit wrote a production-style save slot.");
                Debug.Log("[UDT3] TRAINING 4-2-2 AUDIT PASS | ApprovedCombinations:7/7 | TotalXp:8" +
                    " | FourSlots:16/8/8 | Resources:ONCE | PreflightAndApply:ATOMIC | Preview:READ_ONLY" +
                    " | MixedLearningVisitRest:PASS | FrozenContent:PASS | DiskCurrentCursors:0/1/2/3/4 | Legacy17MultiStatCursors:0/1/2/3/4" +
                    " | Legacy16Scalar8:PRESERVED | Legacy16AbsenceCopies:5/5 | AbsenceSecondaryForgery:REJECTED" +
                    " | Legacy16DowngradeForgery:REJECTED | CorruptArrays:REJECTED" +
                    " | SaveVersion:18 | Rejected:" + rejected + " | Assertions:" + assertions + " | OwnerSaves:UNCHANGED");
            }
            catch (Exception error) { Debug.LogError("[UDT3] TRAINING 4-2-2 AUDIT FAIL | " + error.Message); throw; }
            finally
            {
                foreach (string file in Directory.GetFiles(root)) File.Delete(file);
                Directory.Delete(root, false);
            }
        }

        private static void AuditSevenCombinations()
        {
            int count = 0;
            foreach (PlanActivityCard card in catalog.Cards) if (card.ModeId.Value == "TRAIN_SELF") count++;
            Require(count == 7, "Training catalog changed count without Owner approval.");
            foreach (string[] row in Approved)
            {
                ActivityGrowthInput input = Growth(row[0]);
                Require(input.ActivityId == row[0] && input.TotalXp == 8 && input.XpGrants.Count == 3,
                    "Expected exactly three grants totaling eight XP: " + row[0]);
                for (int i = 0; i < 3; i++)
                    Require(input.XpGrants[i].StatId == row[i + 1] && input.XpGrants[i].Xp == (i == 0 ? 4 : 2),
                        "Owner-approved grant order/amount mismatch: " + row[0] + " / " + i);
                var life = NewLife(); Fill(life, row[0], Rest, Rest, Rest);
                string playerBefore = JsonUtility.ToJson(life.Player);
                Require(life.TryConfirmPlan(out _), "Training confirmation failed: " + row[0]);
                Require(playerBefore == JsonUtility.ToJson(life.Player), "Confirmation awarded experience or consumed resources.");
                PlanXpReceipt receipt = Apply(life, 0);
                Require(receipt.StatChanges.Count == 3 && receipt.TotalAwardedXp == 8 && receipt.ResourceChange.EnergyDelta == -18 &&
                    receipt.ResourceChange.FatigueDelta == 4 && receipt.ResourceChange.GoldDelta == 0,
                    "Multi-stat training did not consume resources exactly once.");
                for (int i = 0; i < 3; i++)
                {
                    Progress(life.Player, row[i + 1], 10, i == 0 ? 4 : 2);
                    Require(receipt.StatChanges[i].StatId == row[i + 1] && receipt.StatChanges[i].AwardedXp == (i == 0 ? 4 : 2),
                        "Receipt lost an approved grant.");
                }
                foreach (StatStateEntry stat in life.Player.Stats)
                    if (Array.IndexOf(row, stat.StatId.Value) < 0)
                        Require(stat.Value == 10 && stat.Xp == 0, "Training changed an unrelated stat: " + row[0]);
                string once = JsonUtility.ToJson(life.Player);
                Require(!life.TryApplySlot(life.Plan, 0, out _, out _) && JsonUtility.ToJson(life.Player) == once &&
                    life.Settlement.Receipts.Count == 1, "Duplicate command awarded XP/resources twice."); rejected++;
            }
        }

        private static void AuditPreviewAndRepeatedSlots()
        {
            var source = new List<ActivityStatXpGrant> {
                new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant(Agility, 2), new ActivityStatXpGrant(Prediction, 2) };
            var frozen = new ActivityGrowthInput(Training, source);
            source.Clear();
            Require(frozen.XpGrants.Count == 3 && frozen.TotalXp == 8, "Growth input aliases a caller-owned grant collection.");
            IList<ActivityStatXpGrant> view = frozen.XpGrants as IList<ActivityStatXpGrant>;
            Require(view != null && view.IsReadOnly, "Growth grants are not a read-only collection.");
            Throws<NotSupportedException>(() => view.Clear(), "Mutating growth grants");
            var life = NewLife(); Fill(life, Training, Training, Training, Training);
            string before = JsonUtility.ToJson(life.Player);
            var reads = new Dictionary<string, int>(StringComparer.Ordinal);
            PlanGrowthPreview preview = PlanGrowthPreviewCalculator.Evaluate(new[] { Training, Training, Training, Training }, Growth, id => {
                reads.TryGetValue(id, out int n); reads[id] = n + 1;
                Require(life.Player.TryGetStatProgress(id, out int v, out int xp), "Preview queried an unknown stat.");
                return new StatGrowthProgress(v, xp);
            });
            Require(preview.TotalXp == 32 && preview.Stats.Count == 3 && preview.Steps.Count == 4 &&
                before == JsonUtility.ToJson(life.Player) && reads.Count == 3, "Preview changed player or omitted secondary growth.");
            foreach (int n in reads.Values) Require(n == 1, "Preview reread a stat instead of accumulating its XP.");
            foreach (ActivityGrowthStep step in preview.Steps)
                Require(step.Input.XpGrants.Count == 3 && step.StatSteps.Count == 3, "Preview slot did not retain all grants.");
            Require(life.TryConfirmPlan(out _), "Repeated training confirmation failed.");
            for (int i = 0; i < 4; i++) Apply(life, i);
            Progress(life.Player, Stamina, 12, 0); Progress(life.Player, Agility, 11, 0); Progress(life.Player, Prediction, 11, 0);
            Require(life.Player.EnergyBudgetCurrent == 28 && life.Player.Fatigue == 16 && life.Player.Gold == 1000,
                "Four training slots consumed resources per stat rather than per activity.");
            foreach (StatGrowthPreview stat in preview.Stats)
            {
                Require(life.Player.TryGetStatProgress(stat.StatId, out int value, out int xp) && value == stat.Growth.Value &&
                    xp == stat.Growth.XpIntoCurrentValue, "Preview and actual multi-stat settlement diverged.");
                Require(stat.AwardedXp == (stat.StatId == Stamina ? 16 : 8), "Preview added the wrong aggregate XP.");
            }
        }

        private static void AuditAtomicFailures()
        {
            var capped = NewLife(); capped.Player.SetStatValueForDebug(Agility, 100); Fill(capped, Training, Rest, Rest, Rest);
            RejectConfirm(capped, "Capped secondary preflight", PlanXpSettlementFailure.CapPolicyPending);
            var invalid = NewLife(); SetXp(invalid.Player, Agility, -1); Fill(invalid, Training, Rest, Rest, Rest);
            RejectConfirm(invalid, "Invalid secondary progress", null);
            foreach (ActivityGrowthInput bad in new[] {
                Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant(Stamina, 2)),
                Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant("STAT_UNKNOWN_AUDIT_ONLY", 2)),
                Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant(Agility, -2)),
                Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant(" " + Agility, 2)) })
            {
                var malformed = NewLife(_ => bad); Fill(malformed, Training, Rest, Rest, Rest);
                RejectConfirm(malformed, "Invalid multi-stat content", null);
            }
            var changed = NewLife(); Fill(changed, Training, Training, Training, Training);
            Require(changed.TryConfirmPlan(out _), "External-state fixture confirmation failed.");
            Apply(changed, 0); SetXp(changed.Player, Prediction, -1);
            string badPlayer = JsonUtility.ToJson(changed.Player), before = JsonUtility.ToJson(changed.CaptureState());
            Require(!changed.TryApplySlot(changed.Plan, 1, out PlanXpReceipt rejectedReceipt, out _) && rejectedReceipt == null &&
                badPlayer == JsonUtility.ToJson(changed.Player) && before == JsonUtility.ToJson(changed.CaptureState()) &&
                changed.Settlement.Receipts.Count == 1, "Apply failure partially changed XP, resources, receipt, or cursor."); rejected++;

            // Exercise the committing transaction itself. The public session's earlier preflight
            // would otherwise mask a bug that committed the primary before checking a secondary.
            MethodInfo commit = typeof(PlayerState).GetMethod("TryApplyGrowthInput", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(commit != null, "All-grant PlayerState transaction is missing.");
            var resourceFixture = NewLife(); Fill(resourceFixture, Training, Rest, Rest, Rest);
            Require(resourceFixture.TryConfirmPlan(out _), "Atomic transaction resource fixture failed.");
            ActivityResourceChange resourceEffect = resourceFixture.Settlement.ResourceChanges[0];
            for (int variant = 0; variant < 4; variant++)
            {
                PlayerState player = Clone(resourceFixture.Player);
                ActivityGrowthInput input = Growth(Training);
                if (variant == 0) player.SetStatValueForDebug(Agility, 100);
                if (variant == 1) SetXp(player, Agility, -1);
                if (variant == 2) input = Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant("STAT_UNKNOWN_AUDIT_ONLY", 2));
                if (variant == 3) input = Multi(new ActivityStatXpGrant(Stamina, 4), new ActivityStatXpGrant(Agility, 2), new ActivityStatXpGrant(Prediction, -1));
                string initial = JsonUtility.ToJson(player);
                object[] arguments = { input, Policy, resourceEffect, null, StatXpFailure.None };
                Require(!(bool)commit.Invoke(player, arguments) && arguments[3] == null && JsonUtility.ToJson(player) == initial,
                    "Rejected all-grant transaction partially committed XP or resources: " + variant); rejected++;
            }
        }

        private static void AuditMixedPlan()
        {
            string learn = null, visit = null;
            foreach (PlanActivityCard card in catalog.Cards)
            { if (learn == null && card.ModeId.Value == "LEARN") learn = card.ActivityId.Value;
              if (visit == null && card.ModeId.Value == "VISIT") visit = card.ActivityId.Value; }
            Require(learn != null && visit != null, "Learning/visit content required for regression.");
            Require(Growth(learn).XpGrants.Count == 1 && Growth(learn).TotalXp == 20 && Growth(visit).TotalXp == 0 &&
                Growth(Rest).TotalXp == 0, "Unrelated single-stat learning or no-XP activities changed.");
            var life = NewLife(); Fill(life, Training, learn, visit, Rest);
            Require(life.TryConfirmPlan(out _), "Mixed training/learning/visit/rest plan did not confirm.");
            int[] grants = { 3, 1, 0, 0 }; int[] totals = { 8, 20, 0, 0 };
            for (int i = 0; i < 4; i++)
            {
                PlanXpReceipt receipt = Apply(life, i);
                Require(receipt.StatChanges.Count == grants[i] && receipt.TotalAwardedXp == totals[i], "Mixed activity receipt mismatch.");
            }
            Require(life.Player.EnergyBudgetCurrent == 48 && life.Player.Fatigue == 0 && life.Player.Gold == 940,
                "Mixed activity resources diverged from unchanged production costs.");
        }

        private static void AuditFrozenContent()
        {
            var life = NewLife(); Fill(life, Training, Training, Training, Training); Require(life.TryConfirmPlan(out _), "Frozen fixture failed.");
            Apply(life, 0); LifeProgressState snapshot = life.CaptureState();
            string before = JsonUtility.ToJson(snapshot), playerBefore = JsonUtility.ToJson(life.Player);
            HalfMonthXpProgression restored = Restore(Clone(life.Player), Clone(snapshot), id => id == Training
                ? new ActivityGrowthInput(id, new[] { new ActivityStatXpGrant(Stamina, 80), new ActivityStatXpGrant(Agility, 60),
                    new ActivityStatXpGrant(Prediction, 40) }) : Growth(id));
            Require(JsonUtility.ToJson(restored.Player) == playerBefore && restored.Settlement.Entries[1].TotalXp == 8 &&
                restored.Settlement.Entries[1].XpGrants.Count == 3, "Restore consulted changed content or replayed frozen effects.");
            for (int i = 1; i < 4; i++) Apply(restored, i);
            Progress(restored.Player, Stamina, 12, 0); Progress(restored.Player, Agility, 11, 0); Progress(restored.Player, Prediction, 11, 0);
            Require(before == JsonUtility.ToJson(snapshot) && playerBefore == JsonUtility.ToJson(life.Player), "Restore aliased its source snapshot/player.");
        }

        private static void AuditSave17CardSchemaMigration(string root)
        {
            for (int cursor = 0; cursor <= 4; cursor++)
            {
                var life = NewLife(); Fill(life, Training, Training, Training, Training);
                Require(life.TryConfirmPlan(out _), "Save17 multi-stat fixture failed.");
                for (int i = 0; i < cursor; i++) Apply(life, i);
                RunState run = Envelope(life); string expected = JsonUtility.ToJson(run);
                SetField(run, "saveVersion", 17);
                string old = RoutineDialogueAudit.WithoutProperty(JsonUtility.ToJson(run), "memoryCards");
                string path = Path.Combine(root, "legacy17-multi-stat-" + cursor + ".json");
                File.WriteAllText(path, old);
                Require(RunStateFileStore.TryLoad(path, out RunState loaded, out _) && loaded.SaveVersion == RunState.CurrentSaveVersion &&
                    JsonUtility.ToJson(loaded) == expected && loaded.MemoryCards.Entries.Count == 0,
                    "Save17 upgrade rewrote frozen 4/2/2 grants, replayed applied XP, or inferred cards at cursor " + cursor);
                Require(File.ReadAllText(path) == old, "Migration wrote the old slot during load.");
                string once = JsonUtility.ToJson(loaded);
                Require(loaded.TryUpgradeLegacyVersion() && JsonUtility.ToJson(loaded) == once, "Save17 migration was not idempotent.");
                var restored = Restore(Clone(loaded.PlayerState), Clone(loaded.LifeProgress));
                Require(restored.Settlement.NextSlotIndex == cursor && JsonUtility.ToJson(restored.Player) == JsonUtility.ToJson(life.Player),
                    "Save17 restore replayed an applied multi-stat activity.");
            }
        }

        private static void AuditEveryDiskCursor(string root)
        {
            for (int cursor = 0; cursor <= 4; cursor++)
            {
                var life = NewLife(); Fill(life, Training, Training, Training, Training); Require(life.TryConfirmPlan(out _), "Disk fixture failed.");
                for (int i = 0; i < cursor; i++) Apply(life, i);
                RunState run = Envelope(life); string expected = JsonUtility.ToJson(run);
                string path = Path.Combine(root, "save17-cursor-" + cursor + ".json");
                RunState loaded = null;
                Require(RunStateFileStore.TrySave(run, path, out long written) && written > 0 &&
                    RunStateFileStore.TryLoad(path, out loaded, out long read) && written == read &&
                    JsonUtility.ToJson(loaded) == expected, "Save17 disk round trip changed cursor/grants/receipts.");
                string loadedBefore = JsonUtility.ToJson(loaded.PlayerState);
                HalfMonthXpProgression restored = Restore(loaded.PlayerState, loaded.LifeProgress);
                Require(restored.Settlement.NextSlotIndex == cursor && restored.Settlement.Receipts.Count == cursor &&
                    JsonUtility.ToJson(restored.Player) == loadedBefore, "Save17 restore replayed an effect or lost cursor.");
                if (cursor > 0)
                {
                    Require(!restored.TryApplySlot(restored.Plan, 0, out _, out _) && JsonUtility.ToJson(restored.Player) == loadedBefore,
                        "Save17 restart accepted a duplicate command."); rejected++;
                }
                for (int i = cursor; i < 4; i++) Apply(restored, i);
                Progress(restored.Player, Stamina, 12, 0); Progress(restored.Player, Agility, 11, 0); Progress(restored.Player, Prediction, 11, 0);
                Require(restored.Player.EnergyBudgetCurrent == 28 && restored.Player.Fatigue == 16 &&
                    restored.TryStartNextPlan(restored.Plan, out _) && restored.HalfMonthOffset == 1 &&
                    restored.Player.EnergyBudgetCurrent == 100, "Restored four slots did not finish/advance exactly once.");
            }
        }

        private static void AuditSave16Migration(string root)
        {
            for (int cursor = 0; cursor <= 4; cursor++)
            {
                var old = NewLife(id => id == Training ? new ActivityGrowthInput(id, Stamina, 8) : Growth(id));
                Fill(old, Training, Training, Training, Training); Require(old.TryConfirmPlan(out _), "Legacy fixture failed.");
                for (int i = 0; i < cursor; i++) Apply(old, i);
                RunState run = Envelope(old); string playerBefore = JsonUtility.ToJson(old.Player);
                SetField(run, "saveVersion", 16); SetField(run.LifeProgress.Settlement, "xpGrantSchemaVersion", 0);
                foreach (LifeXpInputState entry in run.LifeProgress.Settlement.Entries) SetField(entry, "additionalXpInputs", null);
                foreach (LifeXpReceiptState receipt in run.LifeProgress.Settlement.Receipts) SetField(receipt, "additionalStatReceipts", null);
                string path = Path.Combine(root, "save16-cursor-" + cursor + ".json"); File.WriteAllText(path, JsonUtility.ToJson(run));
                Require(RunStateFileStore.TryLoad(path, out RunState migrated, out _) && migrated.SaveVersion == RunState.CurrentSaveVersion &&
                    migrated.LifeProgress.Settlement.XpGrantSchemaVersion == 1 && JsonUtility.ToJson(migrated.PlayerState) == playerBefore,
                    "Save16 did not migrate without changing player progress.");
                HalfMonthXpProgression restored = Restore(migrated.PlayerState, migrated.LifeProgress);
                Require(restored.Settlement.NextSlotIndex == cursor, "Save16 migration changed cursor.");
                foreach (ActivityGrowthInput entry in restored.Settlement.Entries)
                    Require(entry.XpGrants.Count == 1 && entry.PrimaryXp == 8 && entry.TotalXp == 8,
                        "Legacy frozen scalar 8 was rewritten into new 4/2/2 content.");
                for (int i = cursor; i < 4; i++) Apply(restored, i);
                Progress(restored.Player, Stamina, 13, 7); Progress(restored.Player, Agility, 10, 0); Progress(restored.Player, Prediction, 10, 0);
                Require(restored.TryStartNextPlan(restored.Plan, out _), "Migrated completed plan cannot advance.");
                Fill(restored, Training, Rest, Rest, Rest); Require(restored.TryConfirmPlan(out _), "New plan after migration failed.");
                PlanXpReceipt current = Apply(restored, 0);
                Require(current.StatChanges.Count == 3 && current.TotalAwardedXp == 8, "New plan retained obsolete scalar growth after migration.");
            }
            var fresh = NewLife(); Fill(fresh, Training, Rest, Rest, Rest); Require(fresh.TryConfirmPlan(out _), "Forgery fixture failed."); Apply(fresh, 0);
            foreach (int schema in new[] { 0, 1 })
            {
                RunState forgery = Clone(Envelope(fresh)); SetField(forgery, "saveVersion", 16);
                SetField(forgery.LifeProgress.Settlement, "xpGrantSchemaVersion", schema);
                string before = JsonUtility.ToJson(forgery.PlayerState);
                Require(!forgery.TryUpgradeLegacyVersion() && JsonUtility.ToJson(forgery.PlayerState) == before && forgery.SaveVersion == 16,
                    "Save16 accepted a disguised multi-stat payload."); rejected++;
            }
        }

        private static void AuditMalformedSnapshots()
        {
            var life = NewLife(); Fill(life, Training, Training, Training, Training); Require(life.TryConfirmPlan(out _), "Malformed fixture failed."); Apply(life, 0);
            foreach (string patch in new[] {
                "{\"additionalXpInputs\":null}",
                "{\"additionalXpInputs\":[]}",
                "{\"additionalXpInputs\":[{\"statId\":\"STAT_STAMINA\",\"xp\":2},{\"statId\":\"STAT_INTUITION\",\"xp\":2}]}",
                "{\"additionalXpInputs\":[{\"statId\":\"STAT_AGILITY\",\"xp\":-1},{\"statId\":\"STAT_INTUITION\",\"xp\":2}]}",
                "{\"additionalXpInputs\":[{\"statId\":\"STAT_UNKNOWN_AUDIT_ONLY\",\"xp\":2},{\"statId\":\"STAT_INTUITION\",\"xp\":2}]}" })
            {
                LifeProgressState corrupt = Clone(life.CaptureState()); JsonUtility.FromJsonOverwrite(patch, corrupt.Settlement.Entries[0]);
                RejectRestore(Clone(life.Player), corrupt, "Malformed multi-stat input array");
            }
            foreach (string patch in new[] {
                "{\"additionalStatReceipts\":null}", "{\"additionalStatReceipts\":[]}",
                "{\"additionalStatReceipts\":[{\"statId\":\"STAT_AGILITY\",\"awardedXp\":2,\"beforeValue\":10,\"beforeXp\":0,\"afterValue\":10,\"afterXp\":99,\"discardedXp\":0}]}" })
            {
                LifeProgressState corrupt = Clone(life.CaptureState()); JsonUtility.FromJsonOverwrite(patch, corrupt.Settlement.Receipts[0]);
                RejectRestore(Clone(life.Player), corrupt, "Malformed secondary receipt array");
            }
            var wrongSchema = Clone(life.CaptureState()); SetField(wrongSchema.Settlement, "xpGrantSchemaVersion", 0);
            RejectRestore(Clone(life.Player), wrongSchema, "Undeclared multi-stat schema");
        }

        private static void AuditSave16AbsenceMigration(string root)
        {
            string visit = null;
            foreach (var card in catalog.Cards) if (card.ModeId.Value == "VISIT") { visit = card.ActivityId.Value; break; }
            Require(visit != null, "Absence migration requires an approved visit card.");
            for (int scenario = 1; scenario <= 5; scenario++)
            {
                bool past = scenario == 5; int cursor = past ? 4 : scenario;
                var life = NewLife(); Fill(life, visit, Rest, Rest, Rest);
                Require(life.TryConfirmPlan(out _), "Absence fixture confirmation failed.");
                PlanXpReceipt paid = Apply(life, 0);
                Require(paid.TotalAwardedXp == 0 && paid.ResourceChange.EnergyDelta == -10 &&
                    paid.ResourceChange.FatigueDelta == 2 && paid.ResourceChange.GoldDelta == 0,
                    "Absence must use the approved normal visit cost exactly once.");
                RunState source = Envelope(life); string sourcePlayer = JsonUtility.ToJson(source.PlayerState);
                Require(VisitOutcomeRecorder.TryRecordAbsence(source, catalog, visit, 0, "", true, out string absenceReason) &&
                    source.VisitAbsences.Count == 1 && JsonUtility.ToJson(source.PlayerState) == sourcePlayer,
                    "Actual absence recorder altered resources or failed: " + absenceReason);
                for (int i = 1; i < cursor; i++) Apply(life, i);
                if (past) Require(life.TryStartNextPlan(life.Plan, out _), "Past absence fixture did not advance.");
                source.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                SetField(source, "saveVersion", 16);
                string legacyJson = JsonUtility.ToJson(source);
                // A real Save16 file lacked these fields in BOTH serialized receipt copies.
                foreach (string field in new[] { "xpGrantSchemaVersion", "additionalXpInputs", "additionalStatReceipts" })
                    while (legacyJson.IndexOf("\"" + field + "\":", StringComparison.Ordinal) >= 0)
                        legacyJson = RoutineDialogueAudit.WithoutProperty(legacyJson, field);
                string sourcePath = Path.Combine(root, "save16-absence-" + scenario + ".json");
                File.WriteAllText(sourcePath, legacyJson); string originalHash = SaveFingerprint(sourcePath);
                string playerBefore = JsonUtility.ToJson(source.PlayerState), memoryBefore = JsonUtility.ToJson(source.MemoryState);
                Require(RunStateFileStore.TryLoad(sourcePath, out RunState migrated, out _) && migrated.SaveVersion == RunState.CurrentSaveVersion &&
                    migrated.VisitAbsences.Count == 1 && migrated.VisitAbsences[0].Receipt.AdditionalStatReceipts != null &&
                    migrated.VisitAbsences[0].Receipt.AdditionalStatReceipts.Count == 0 &&
                    playerBefore == JsonUtility.ToJson(migrated.PlayerState) && memoryBefore == JsonUtility.ToJson(migrated.MemoryState) &&
                    SaveFingerprint(sourcePath) == originalHash, "Save16 absence migration lost a receipt, awarded XP, changed resources, or rewrote source file.");
                string once = JsonUtility.ToJson(migrated);
                Require(migrated.TryUpgradeLegacyVersion() && JsonUtility.ToJson(migrated) == once,
                    "Save16 absence migrated once but failed current Save17 validation.");
                if (!past)
                    Require(JsonUtility.ToJson(migrated.VisitAbsences[0].Receipt) == JsonUtility.ToJson(migrated.LifeProgress.Settlement.Receipts[0]),
                        "Migrated absence and ledger receipt copies differ.");
                if (cursor == 1)
                    Require(VisitOutcomeRecorder.TryRecordAbsence(migrated, catalog, visit, 0, "", true, out _) &&
                        migrated.VisitAbsences.Count == 1 && JsonUtility.ToJson(migrated.PlayerState) == playerBefore,
                        "Migrated absence cannot retry idempotently without extra cost.");
                string upgradedPath = Path.Combine(root, "save17-absence-" + scenario + ".json");
                RunState loaded = null;
                Require(RunStateFileStore.TrySave(migrated, upgradedPath, out _) && RunStateFileStore.TryLoad(upgradedPath, out loaded, out _) &&
                    JsonUtility.ToJson(loaded) == once && loaded.TryUpgradeLegacyVersion(),
                    "Migrated absence failed its second serialized Save17 round trip.");
                HalfMonthXpProgression resumed = Restore(loaded.PlayerState, loaded.LifeProgress);
                Require(resumed.HalfMonthOffset == (past ? 1 : 0) && (past ? resumed.Settlement == null : resumed.Settlement.NextSlotIndex == cursor),
                    "Absence migration moved the activity/date cursor.");
                if (!past) for (int i = cursor; i < 4; i++) Apply(resumed, i);
                foreach (StatStateEntry stat in resumed.Player.Stats)
                    Require(stat.Value == 10 && stat.Xp == 0, "Visit absence/rest invented experience.");
                if (past)
                {
                    RunState forged = Clone(loaded);
                    JsonUtility.FromJsonOverwrite("{\"additionalStatReceipts\":[{\"statId\":\"STAT_AGILITY\",\"awardedXp\":2}]}", forged.VisitAbsences[0].Receipt);
                    Require(!forged.TryUpgradeLegacyVersion(), "Historical absence smuggled secondary XP."); rejected++;
                    SetField(forged, "saveVersion", 16);
                    Require(!forged.TryUpgradeLegacyVersion() && forged.SaveVersion == 16,
                        "Legacy absence secondary XP was erased during migration."); rejected++;
                }
            }
        }

        private static ActivityGrowthInput Growth(string id) => catalog.FindCard(id)?.CreateGrowthInput();
        private static ActivityGrowthInput Multi(params ActivityStatXpGrant[] grants) => new ActivityGrowthInput(Training, grants);
        private static HalfMonthXpProgression NewLife(Func<string, ActivityGrowthInput> resolve = null) =>
            new HalfMonthXpProgression(calendar, PlayerState.CreateLifeInitialState(1000), catalog.IsKnownActivity,
                resolve ?? Growth, Policy, resourceData.CreatePolicy(), id => resourceData.Resolve(catalog, id));
        private static void Fill(HalfMonthXpProgression life, params string[] ids)
        { Require(ids.Length == 4, "Fixture must contain four slots."); for (int i = 0; i < 4; i++) Require(life.Plan.TrySetSlot(i, ids[i], out _), "Fixture selection failed."); }
        private static PlanXpReceipt Apply(HalfMonthXpProgression life, int slot)
        { Require(life.TryApplySlot(life.Plan, slot, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) && receipt != null,
            "Activity application failed: " + slot + " / " + failure); return receipt; }
        private static RunState Envelope(HalfMonthXpProgression life)
        { var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", life.Player); run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false); return run; }
        private static HalfMonthXpProgression Restore(PlayerState player, LifeProgressState saved, Func<string, ActivityGrowthInput> resolve = null)
        { Require(HalfMonthXpProgression.TryRestore(calendar, player, catalog.IsKnownActivity, resolve ?? Growth, Policy, saved,
            resourceData.CreatePolicy(), id => resourceData.Resolve(catalog, id), out HalfMonthXpProgression result, out string reason), "Restore failed: " + reason); return result; }
        private static void RejectRestore(PlayerState player, LifeProgressState saved, string label)
        { string before = JsonUtility.ToJson(player), snapshot = JsonUtility.ToJson(saved);
          Require(!HalfMonthXpProgression.TryRestore(calendar, player, catalog.IsKnownActivity, Growth, Policy, saved,
            resourceData.CreatePolicy(), id => resourceData.Resolve(catalog, id), out HalfMonthXpProgression result, out string reason) &&
            result == null && !string.IsNullOrWhiteSpace(reason) && before == JsonUtility.ToJson(player) && snapshot == JsonUtility.ToJson(saved),
            "Corrupt restore was accepted or mutated inputs: " + label); rejected++; }
        private static void RejectConfirm(HalfMonthXpProgression life, string label, PlanXpSettlementFailure? expected)
        { string player = JsonUtility.ToJson(life.Player), state = JsonUtility.ToJson(life.CaptureState());
          Require(!life.TryConfirmPlan(out PlanXpSettlementFailure failure) && (!expected.HasValue || expected.Value == failure) &&
            life.Settlement == null && !life.Plan.IsConfirmed && player == JsonUtility.ToJson(life.Player) &&
            state == JsonUtility.ToJson(life.CaptureState()), "Failed preflight was not atomic: " + label + " / " + failure); rejected++; }
        private static void Progress(PlayerState player, string id, int value, int xp)
        { Require(player.TryGetStatProgress(id, out int actual, out int residual) && actual == value && residual == xp,
            "Unexpected stat progress: " + id + ", expected " + value + "/" + xp + ", actual " + actual + "/" + residual); }
        private static void SetXp(PlayerState player, string id, int xp)
        { foreach (StatStateEntry stat in player.Stats) if (stat.StatId.Value == id) { SetField(stat, "xp", xp); return; }
          throw new InvalidOperationException("Fixture stat is missing: " + id); }
        private static void SetField(object owner, string field, object value)
        { FieldInfo info = owner.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance);
          Require(info != null, "Expected serialized field missing: " + owner.GetType().Name + "." + field); info.SetValue(owner, value); }
        private static T Clone<T>(T value) => JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        private static void Throws<T>(Action action, string label) where T : Exception
        { try { action(); } catch (T) { assertions++; return; } throw new InvalidOperationException(label + " did not fail."); }
        private static string SaveFingerprint(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
        private static void RequireIsolatedBatch()
        { string persistent = Path.GetFullPath(Application.persistentDataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
          Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
            Application.productName == "C02ResponsibilityConfirm" && Path.GetFileName(persistent) == "C02ResponsibilityConfirm" &&
            Path.GetFileName(Path.GetDirectoryName(persistent)) == "UDT3_AutomatedAudit", "Audit requires the isolated batch project; Owner saves are not allowed."); }
        private static void Require(bool condition, string message)
        { assertions++; if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
