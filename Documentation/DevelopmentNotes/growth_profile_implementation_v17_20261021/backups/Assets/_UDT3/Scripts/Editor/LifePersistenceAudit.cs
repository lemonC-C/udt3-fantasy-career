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
    /// <summary>Real disk round trips in disposable paths; never writes the production save slot.</summary>
    public static class LifePersistenceAudit
    {
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string C01 = "EV_CORE_C01";
        private const string Opening = "N_C01_OPEN_00";
        private const StatXpOverflowPolicy Policy = StatXpOverflowPolicy.RequireDecision;
        private static readonly string[] MixedPlan = { Training, Training, Agility, Rest };
        private static string firstError;

        [MenuItem("UDT3/Debug/Life/Run Life Persistence Audit")]
        public static void Execute()
        {
            RequireIsolatedBatch();
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var core = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Test.asset");
            Require(catalog != null && calendarData != null && core != null, "Required existing content assets are missing.");
            string contentBefore = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(core);
            string defaultSaveBefore = SaveFingerprint(RunStateFileStore.GetDebugSavePath());
            string root = Path.GetFullPath(Path.Combine(Application.temporaryCachePath, "UDT3_LifePersistenceAudit", Guid.NewGuid().ToString("N")));
            Require(root.StartsWith(Path.GetFullPath(Application.temporaryCachePath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase), "Fixture root escaped the temporary cache.");
            Directory.CreateDirectory(root);
            firstError = null;
            Application.logMessageReceived += CaptureLog;
            try
            {
                catalog.Validate();
                LifeCalendar calendar = calendarData.CreateCalendar();
                Require(calendar.TotalHalfMonths == 120 && calendar.ActivitiesPerHalfMonth == 4, "Current calendar contract changed.");
                AuditDraftAndConfirmed(catalog, calendar, core, root);
                AuditEverySlotRoundTrip(catalog, calendar, core, root);
                AuditFrozenInputsAndDetachedSnapshots(catalog, calendar);
                AuditMalformedSnapshots(catalog, calendar);
                AuditMigrationAndCoreResume(core, root);
                Require(contentBefore == JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) + JsonUtility.ToJson(core),
                    "Persistence audit modified a content asset.");
                Require(defaultSaveBefore == SaveFingerprint(RunStateFileStore.GetDebugSavePath()), "Persistence audit touched the default save slot.");
                Require(firstError == null, "Unexpected Unity error: " + firstError);
                Debug.Log("[UDT3] LIFE PERSISTENCE AUDIT PASS | Draft:PASS | Confirmed:PASS | SlotResume:4/4" +
                    " | NoDuplicateXP:PASS | FrozenInputs:PASS | DetachedSnapshot:PASS | CorruptState:REJECTED" +
                    " | LegacyV3Migration:IN_MEMORY_ONLY | UnknownVersion:REJECTED | C01CoreResume:PASS" +
                    " | SaveVersion:" + RunState.CurrentSaveVersion + " | DefaultSave:UNCHANGED | Errors:0");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] LIFE PERSISTENCE AUDIT FAIL | " + exception.Message);
                throw;
            }
            finally
            {
                Application.logMessageReceived -= CaptureLog;
                // This directory is generated and owned by this invocation. No recursive delete.
                foreach (string file in Directory.GetFiles(root)) File.Delete(file);
                Directory.Delete(root, false);
            }
        }

        public static void ExecuteWithRegression()
        {
            RequireIsolatedBatch();
            LifeCoreVisitAudit.ExecuteWithRegression();
            Execute();
            Debug.Log("[UDT3] LIFE PERSISTENCE FOUNDATION AUDIT PASS");
        }

        private static void AuditDraftAndConfirmed(ActivityPlanCatalog catalog, LifeCalendar calendar, CoreEventDefinition core, string root)
        {
            HalfMonthXpProgression draft = NewLife(catalog, calendar);
            Require(draft.Plan.TrySetSlot(0, Agility, out _) && draft.Plan.TrySetSlot(3, Rest, out _), "Draft fixture selection failed.");
            string playerBefore = JsonUtility.ToJson(draft.Player);
            RunState loaded = RoundTrip(draft, core, Path.Combine(root, "draft.json"));
            HalfMonthXpProgression restored = Restore(loaded, catalog, calendar);
            Require(!restored.Plan.IsConfirmed && restored.Settlement == null && restored.HalfMonthOffset == 0,
                "Draft restoration inferred confirmation, XP, or a different date.");
            for (int slot = 0; slot < 4; slot++) Require(restored.Plan.GetSlot(slot) == draft.Plan.GetSlot(slot), "Draft slot changed.");
            Require(JsonUtility.ToJson(restored.Player) == playerBefore && !ReferenceEquals(restored.Player, draft.Player), "Draft restoration changed/shared source player.");
            Require(restored.Plan.TrySetSlot(1, Training, out _) && restored.Plan.TrySetSlot(2, Rest, out _) &&
                restored.Plan.TryConfirm(out _, out _), "Restored draft is not editable/confirmable.");
            Require(restored.Settlement == null, "Confirmation applied XP.");
            RunState confirmed = RoundTrip(restored, core, Path.Combine(root, "confirmed.json"));
            HalfMonthXpProgression confirmedLife = Restore(confirmed, catalog, calendar);
            Require(confirmedLife.Plan.IsConfirmed && confirmedLife.Settlement == null &&
                JsonUtility.ToJson(confirmedLife.Player) == playerBefore, "Confirmed unstarted plan did not round trip.");
            Apply(confirmedLife, 0);
            Progress(confirmedLife.Player, "STAT_AGILITY", 10, 4);
            Progress(confirmedLife.Player, "STAT_STAMINA", 10, 2);
            Progress(confirmedLife.Player, "STAT_CREATIVITY", 10, 2);

            // Calendar offset belongs to the persisted snapshot, not a constructor/debug default.
            LifeProgressState finalDraft = NewLife(catalog, calendar).CaptureState();
            JsonUtility.FromJsonOverwrite("{\"halfMonthOffset\":119,\"activityHistory\":{\"historySchemaVersion\":1,\"historyKnownFromOffset\":119,\"counts\":[]}}", finalDraft);
            Require(HalfMonthXpProgression.TryRestore(calendar, PlayerState.CreateDebugInitialState(), catalog.IsKnownActivity,
                id => Resolve(catalog, id), Policy, finalDraft, out HalfMonthXpProgression finalLife, out string reason), "Final date draft rejected: " + reason);
            Require(finalLife.HalfMonthOffset == 119 && !finalLife.IsComplete, "Final date draft was moved or marked complete.");
        }

        private static void AuditEverySlotRoundTrip(ActivityPlanCatalog catalog, LifeCalendar calendar, CoreEventDefinition core, string root)
        {
            for (int applied = 1; applied <= 4; applied++)
            {
                HalfMonthXpProgression source = NewLife(catalog, calendar);
                Fill(source);
                for (int slot = 0; slot < applied; slot++) Apply(source, slot);
                string sourcePlayer = JsonUtility.ToJson(source.Player);
                string sourceSnapshot = JsonUtility.ToJson(source.CaptureState());
                RunState loaded = RoundTrip(source, core, Path.Combine(root, "slot-" + applied + ".json"));
                Require(loaded.HalfMonthIndex == source.HalfMonthOffset && !loaded.LifeCoreVisitActive,
                    "RunState life cursor/visit flag changed on disk.");
                HalfMonthXpProgression restored = Restore(loaded, catalog, calendar);
                Require(restored.Plan.IsConfirmed && restored.Settlement != null && restored.Settlement.NextSlotIndex == applied &&
                    restored.Settlement.Receipts.Count == applied && JsonUtility.ToJson(restored.Player) == sourcePlayer,
                    "Restore replayed XP or lost the activity cursor at " + applied);
                Require(!ReferenceEquals(restored.Plan, source.Plan) && !ReferenceEquals(restored.Settlement, source.Settlement),
                    "Round trip reused an in-memory plan/session.");
                Require(JsonUtility.ToJson(restored.CaptureState()) == sourceSnapshot, "Restored frozen plan/receipts changed.");
                for (int slot = 0; slot < applied; slot++) ReceiptEqual(source.Settlement.Receipts[slot], restored.Settlement.Receipts[slot]);
                string beforeRejectedCommand = JsonUtility.ToJson(restored.Player);
                Require(!restored.TryApplySlot(restored.Plan, 0, out _, out _) &&
                    JsonUtility.ToJson(restored.Player) == beforeRejectedCommand, "Duplicate receipt applied XP after restart.");
                Require(!restored.TryApplySlot(source.Plan, applied, out _, out _) &&
                    JsonUtility.ToJson(restored.Player) == beforeRejectedCommand, "Stale pre-save plan was accepted after restart.");
                for (int slot = applied; slot < 4; slot++) Apply(restored, slot);
                Progress(restored.Player, "STAT_STAMINA", 11, 2);
                Progress(restored.Player, "STAT_AGILITY", 11, 0);
                Progress(restored.Player, "STAT_INTUITION", 10, 4);
                Progress(restored.Player, "STAT_CREATIVITY", 10, 2);
                Require(JsonUtility.ToJson(source.Player) == sourcePlayer, "Restored execution mutated the original player instance.");
                Require(restored.TryStartNextPlan(restored.Plan, out _) && restored.HalfMonthOffset == 1 &&
                    !restored.Plan.IsConfirmed && restored.Settlement == null, "Completed restored plan cannot advance exactly once.");
                Require(!restored.TryStartNextPlan(restored.Plan, out _), "Empty next plan advanced without execution.");
            }
        }

        private static void AuditFrozenInputsAndDetachedSnapshots(ActivityPlanCatalog catalog, LifeCalendar calendar)
        {
            HalfMonthXpProgression source = NewLife(catalog, calendar);
            Fill(source);
            Apply(source, 0);
            LifeProgressState saved = source.CaptureState();
            string snapshotBefore = JsonUtility.ToJson(saved);
            PlayerState copiedPlayer = Clone(source.Player);
            Require(HalfMonthXpProgression.TryRestore(calendar, copiedPlayer, catalog.IsKnownActivity,
                id => { ActivityGrowthInput input = Resolve(catalog, id); return input == null ? null :
                    new ActivityGrowthInput(input.ActivityId, input.StatId, input.PrimaryXp == 0 ? 0 : 800); },
                Policy, Clone(saved), out HalfMonthXpProgression restored, out string reason), "Changed XP catalog rejected a valid frozen plan: " + reason);
            Apply(restored, 1);
            Progress(restored.Player, "STAT_STAMINA", 11, 0);
            Apply(restored, 2);
            Progress(restored.Player, "STAT_AGILITY", 11, 0);
            Apply(restored, 3);
            Require(restored.Settlement.Receipts[1].AwardedXp == 4 && restored.Settlement.Receipts[2].AwardedXp == 4 &&
                restored.Settlement.Receipts[1].TotalAwardedXp == 8 && restored.Settlement.Receipts[2].TotalAwardedXp == 8,
                "Catalog update reinterpreted already-confirmed frozen XP.");
            Apply(source, 1);
            Require(JsonUtility.ToJson(saved) == snapshotBefore, "Captured snapshot aliases live receipt/state collections.");
            JsonUtility.FromJsonOverwrite("{\"primaryXp\":800}", saved.Settlement.Entries[2]);
            Apply(source, 2);
            Progress(source.Player, "STAT_AGILITY", 11, 0);
            Require(source.Settlement.Receipts[2].AwardedXp == 4 && source.Settlement.Receipts[2].TotalAwardedXp == 8,
                "Mutating detached DTO altered the live settlement.");
        }

        private static void AuditMalformedSnapshots(ActivityPlanCatalog catalog, LifeCalendar calendar)
        {
            HalfMonthXpProgression source = NewLife(catalog, calendar);
            Fill(source);
            Apply(source, 0);
            Apply(source, 1);
            LifeProgressState valid = source.CaptureState();
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"halfMonthOffset\":-1}"), "negative offset");
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"halfMonthOffset\":120}"), "out-of-range offset");
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"activityIds\":[\"EV_CORE_C01\",\"" + Training + "\",\"" + Agility + "\",\"" + Rest + "\"]}"), "unknown activity namespace");
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"activityIds\":[]}"), "invalid slot count");
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"confirmed\":false}"), "receipts on unconfirmed plan");
            Reject(catalog, calendar, Clone(source.Player), Patch(valid, "{\"hasSettlement\":false}"), "hidden nonempty settlement payload");
            LifeProgressState bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"slotIndex\":2}", bad.Settlement.Receipts[1]);
            Reject(catalog, calendar, Clone(source.Player), bad, "receipt cursor gap");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"slotIndex\":0}", bad.Settlement.Receipts[1]);
            Reject(catalog, calendar, Clone(source.Player), bad, "duplicate receipt slot");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"awardedXp\":9}", bad.Settlement.Receipts[0]);
            Reject(catalog, calendar, Clone(source.Player), bad, "receipt/frozen XP mismatch");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"afterXp\":7}", bad.Settlement.Receipts[0]);
            Reject(catalog, calendar, Clone(source.Player), bad, "receipt arithmetic corruption");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"beforeXp\":0}", bad.Settlement.Receipts[1]);
            Reject(catalog, calendar, Clone(source.Player), bad, "receipt chain corruption");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"overflowPolicy\":999}", bad.Settlement);
            Reject(catalog, calendar, Clone(source.Player), bad, "unsupported saved overflow policy");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"nextSlotIndex\":3}", bad.Settlement);
            Reject(catalog, calendar, Clone(source.Player), bad, "cursor/receipt count mismatch");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"primaryXp\":-1}", bad.Settlement.Entries[3]);
            Reject(catalog, calendar, Clone(source.Player), bad, "negative frozen XP");
            bad = Clone(valid);
            JsonUtility.FromJsonOverwrite("{\"activityId\":\"" + Agility + "\"}", bad.Settlement.Entries[0]);
            Reject(catalog, calendar, Clone(source.Player), bad, "frozen activity mismatch");
            PlayerState changed = Clone(source.Player);
            Require(changed.SetStatValueForDebug("STAT_STAMINA", 13), "Invalid player fixture failed.");
            Reject(catalog, calendar, changed, Clone(valid), "player/receipt mismatch");
            string playerBefore = JsonUtility.ToJson(source.Player);
            Require(!HalfMonthXpProgression.TryRestore(calendar, source.Player, catalog.IsKnownActivity, id => Resolve(catalog, id),
                StatXpOverflowPolicy.Preserve, Clone(valid), out _, out string reason) && !string.IsNullOrWhiteSpace(reason),
                "Restore silently changed the saved overflow policy.");
            Require(JsonUtility.ToJson(source.Player) == playerBefore, "Rejected policy restoration mutated player.");
        }

        private static void AuditMigrationAndCoreResume(CoreEventDefinition core, string root)
        {
            RunState played = CompleteExistingC01(core);
            JsonUtility.FromJsonOverwrite("{\"runSeed\":91827,\"halfMonthIndex\":5}", played);
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", played.PlayerState);
            string path = Path.Combine(root, "legacy-v3.json");
            var legacy = new LegacyRunEnvelope(played, 3);
            string legacyJson = JsonUtility.ToJson(legacy);
            Require(!legacyJson.Contains("lifeProgress") && !legacyJson.Contains("lifeCoreVisitActive"), "Legacy fixture includes version4 fields.");
            File.WriteAllText(path, legacyJson);
            string before = SaveFingerprint(path);
            Require(RunStateFileStore.TryLoad(path, out RunState migrated, out long read) && read > 0 &&
                migrated.SaveVersion == RunState.CurrentSaveVersion && migrated.LifeProgress == null && !migrated.LifeCoreVisitActive,
                "Valid version3 file was not migrated in memory without invented life progress.");
            Require(before == SaveFingerprint(path), "Legacy load rewrote the source file or sidecars.");
            Require(JsonUtility.ToJson(new LegacyRunEnvelope(migrated, 3)) == legacyJson,
                "Legacy migration changed existing technical, player, Core, relation, memory, or evidence state.");
            string migratedBeforeValidation = JsonUtility.ToJson(migrated);
            Require(CoreEventResumeValidator.TryValidate(core, migrated, out CoreNode resumeNode, out string reason) &&
                resumeNode.NodeType.Value == CoreNodeTypeIds.Complete, "Migrated real C01 completion no longer validates: " + reason);
            Require(JsonUtility.ToJson(migrated) == migratedBeforeValidation, "Resume validation reapplied operations.");

            string newPath = Path.Combine(root, "migrated-v5.json");
            RunState loadedCurrent = null;
            Require(RunStateFileStore.TrySave(migrated, newPath, out long written) && written > 0 &&
                RunStateFileStore.TryLoad(newPath, out loadedCurrent, out _) && loadedCurrent.SaveVersion == RunState.CurrentSaveVersion,
                "Migrated current version could not save/load through the existing file store.");
            Require(JsonUtility.ToJson(loadedCurrent) == migratedBeforeValidation &&
                CoreEventResumeValidator.TryValidate(core, loadedCurrent, out _, out _), "Current save changed real C01 completion during disk round trip.");

            string unknownPath = Path.Combine(root, "unsupported-version.json");
            File.WriteAllText(unknownPath, JsonUtility.ToJson(new LegacyRunEnvelope(played, 99)));
            string unknownBefore = SaveFingerprint(unknownPath);
            var expectedError = new ExpectedVersionError(Debug.unityLogger.logHandler);
            Debug.unityLogger.logHandler = expectedError;
            bool unsupportedLoaded;
            RunState unsupportedState;
            try { unsupportedLoaded = RunStateFileStore.TryLoad(unknownPath, out unsupportedState, out _); }
            finally { Debug.unityLogger.logHandler = expectedError.Original; }
            Require(!unsupportedLoaded && unsupportedState == null && expectedError.Count == 1 &&
                unknownBefore == SaveFingerprint(unknownPath), "Unsupported save version was accepted, rewritten, or not explicitly rejected.");
            Debug.Log("[UDT3] LIFE PERSISTENCE EXPECTED REJECTION PASS | UnsupportedSaveVersion:99 | ErrorContract:1 | File:UNCHANGED");
        }

        private static RunState CompleteExistingC01(CoreEventDefinition core)
        {
            var owner = new GameObject("Life persistence existing C01 fixture") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false);
            try
            {
                CoreEventRunner runner = owner.AddComponent<CoreEventRunner>();
                Require(runner.TryInitializeMemorySession(core, RunState.CreateDebugInitialState(C01, Opening), out string reason),
                    "C01 fixture memory boot failed: " + reason);
                for (int step = 0; step < 32; step++)
                {
                    CoreNode node = core.FindNode(runner.RunState.CurrentNodeId.Value);
                    Require(node != null, "C01 fixture current node missing.");
                    if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                    {
                        Require(runner.RunState.EventStates.IsCompleted(C01) && runner.RunState.MemoryState.FindEventMemoryRecord(C01) != null,
                            "C01 fixture reached completion without its real memory/evidence.");
                        return Clone(runner.RunState);
                    }
                    if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Require(runner.SelectResponsibilityBranch("C"), "Existing C01 branch C failed.");
                    else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) Require(runner.SelectStyleOption(true), "Existing C01 style choice failed.");
                    else Require(runner.AdvanceToNextNode(), "Existing C01 route progression failed.");
                }
                throw new InvalidOperationException("Existing C01 fixture did not complete.");
            }
            finally { UnityEngine.Object.DestroyImmediate(owner); }
        }

        private static RunState RoundTrip(HalfMonthXpProgression life, CoreEventDefinition core, string path)
        {
            RunState source = RunState.CreateDebugInitialState(C01, Opening, life.Player);
            source.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            string before = JsonUtility.ToJson(source);
            RunState loaded = null;
            Require(RunStateFileStore.TrySave(source, path, out long written) && written > 0 &&
                RunStateFileStore.TryLoad(path, out loaded, out long read) && read == written,
                "Life fixture disk round trip failed.");
            Require(JsonUtility.ToJson(loaded) == before && !ReferenceEquals(loaded, source) &&
                !ReferenceEquals(loaded.PlayerState, life.Player), "Disk round trip changed state or reused object identity.");
            Require(CoreEventResumeValidator.TryValidate(core, loaded, out _, out string reason), "Life-extended RunState rejected existing Core resume: " + reason);
            return loaded;
        }

        private static HalfMonthXpProgression Restore(RunState run, ActivityPlanCatalog catalog, LifeCalendar calendar)
        {
            string before = JsonUtility.ToJson(run.PlayerState);
            Require(HalfMonthXpProgression.TryRestore(calendar, run.PlayerState, catalog.IsKnownActivity, id => Resolve(catalog, id),
                Policy, run.LifeProgress, out HalfMonthXpProgression restored, out string reason), "Valid life restore failed: " + reason);
            Require(ReferenceEquals(restored.Player, run.PlayerState) && JsonUtility.ToJson(run.PlayerState) == before,
                "Restore replaced or applied XP to the authoritative loaded player.");
            return restored;
        }

        private static void Reject(ActivityPlanCatalog catalog, LifeCalendar calendar, PlayerState player, LifeProgressState snapshot, string label)
        {
            string beforePlayer = JsonUtility.ToJson(player), beforeSnapshot = JsonUtility.ToJson(snapshot);
            Require(!HalfMonthXpProgression.TryRestore(calendar, player, catalog.IsKnownActivity, id => Resolve(catalog, id),
                Policy, snapshot, out HalfMonthXpProgression restored, out string reason) && restored == null && !string.IsNullOrWhiteSpace(reason),
                "Malformed snapshot accepted: " + label);
            Require(beforePlayer == JsonUtility.ToJson(player) && beforeSnapshot == JsonUtility.ToJson(snapshot),
                "Rejected restore mutated its input: " + label);
        }

        private static LifeProgressState Patch(LifeProgressState value, string json)
        { LifeProgressState copy = Clone(value); JsonUtility.FromJsonOverwrite(json, copy); return copy; }
        private static T Clone<T>(T value) => JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        private static HalfMonthXpProgression NewLife(ActivityPlanCatalog catalog, LifeCalendar calendar)
        {
            PlayerState player = PlayerState.CreateDebugInitialState();
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", player);
            return new HalfMonthXpProgression(calendar, player, catalog.IsKnownActivity, id => Resolve(catalog, id), Policy);
        }
        private static ActivityGrowthInput Resolve(ActivityPlanCatalog catalog, string id)
        { return catalog.FindCard(id)?.CreateGrowthInput(); }
        private static void Fill(HalfMonthXpProgression life)
        { for (int i = 0; i < 4; i++) Require(life.Plan.TrySetSlot(i, MixedPlan[i], out _), "Plan selection failed."); Require(life.Plan.TryConfirm(out _, out _), "Plan confirmation failed."); }
        private static void Apply(HalfMonthXpProgression life, int slot)
        { Require(life.TryApplySlot(life.Plan, slot, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) && receipt != null, "XP slot failed: " + slot + " / " + failure); }
        private static void Progress(PlayerState player, string stat, int value, int xp)
        { Require(player.TryGetStatProgress(stat, out int actual, out int remaining) && actual == value && remaining == xp, "Unexpected progress: " + stat + ", expected " + value + "/" + xp); }
        private static void ReceiptEqual(PlanXpReceipt expected, PlanXpReceipt actual)
        {
            Require(!ReferenceEquals(expected, actual) && expected.SlotIndex == actual.SlotIndex && expected.ActivityId == actual.ActivityId &&
                expected.StatId == actual.StatId && expected.AwardedXp == actual.AwardedXp && expected.Change.BeforeValue == actual.Change.BeforeValue &&
                expected.Change.BeforeXp == actual.Change.BeforeXp && expected.Change.AfterValue == actual.Change.AfterValue &&
                expected.Change.AfterXp == actual.Change.AfterXp && expected.Change.DiscardedXp == actual.Change.DiscardedXp, "Persisted receipt changed.");
            Require(expected.StatChanges.Count == actual.StatChanges.Count && expected.TotalAwardedXp == actual.TotalAwardedXp,
                "Persisted secondary receipt count/total changed.");
            for (int i = 0; i < expected.StatChanges.Count; i++)
            {
                StatXpChange a = expected.StatChanges[i], b = actual.StatChanges[i];
                Require(a.StatId == b.StatId && a.AwardedXp == b.AwardedXp && a.BeforeValue == b.BeforeValue &&
                    a.BeforeXp == b.BeforeXp && a.AfterValue == b.AfterValue && a.AfterXp == b.AfterXp && a.DiscardedXp == b.DiscardedXp,
                    "Persisted secondary receipt arithmetic changed.");
            }
        }
        private static string SaveFingerprint(string path) => FileFingerprint(path) + "|" + FileFingerprint(path + ".tmp") + "|" + FileFingerprint(path + ".bak");
        private static string FileFingerprint(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (SHA256 hash = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path))); }
        private static void RequireIsolatedBatch()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Persistence audit requires the isolated batch audit project.");
        }
        private static void CaptureLog(string condition, string stack, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) firstError = firstError ?? condition; }
        private static void Require(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); }

        // Explicit v3 shape prevents JsonUtility from silently adding new v4 fields to the migration input.
        [Serializable]
        private sealed class LegacyRunEnvelope
        {
            public int saveVersion; public string runId; public int runSeed; public int halfMonthIndex;
            public StableId currentEventId; public StableId currentNodeId; public ActiveCoreEventState activeCoreEventState;
            public EventStateStore eventStates; public PlayerState playerState; public MemoryState memoryState;
            public RelationStateStore relationStates; public JobEvidenceState jobEvidenceState; public StyleState styleState;
            public LegacyRunEnvelope(RunState state, int version)
            {
                saveVersion = version; runId = state.RunId; runSeed = state.RunSeed; halfMonthIndex = state.HalfMonthIndex;
                currentEventId = state.CurrentEventId; currentNodeId = state.CurrentNodeId; activeCoreEventState = state.ActiveCoreEventState;
                eventStates = state.EventStates; playerState = state.PlayerState; memoryState = state.MemoryState;
                relationStates = state.RelationStates; jobEvidenceState = state.JobEvidenceState; styleState = state.StyleState;
            }
        }

        // Only this expected refusal is intercepted. Any other Error/Exception still reaches Unity and fails the audit.
        private sealed class ExpectedVersionError : ILogHandler
        {
            public ILogHandler Original { get; }
            public int Count { get; private set; }
            public ExpectedVersionError(ILogHandler original) { Original = original; }
            public void LogFormat(LogType type, UnityEngine.Object context, string format, params object[] args)
            {
                string message = string.Format(format, args);
                if (type == LogType.Error && message.StartsWith("[UDT3] Disk Load SaveVersion 불일치 | File: 99 | Runtime: " + RunState.CurrentSaveVersion + " | Migration: UNSUPPORTED", StringComparison.Ordinal))
                { Count++; return; }
                Original.LogFormat(type, context, format, args);
            }
            public void LogException(Exception exception, UnityEngine.Object context) { Original.LogException(exception, context); }
        }
    }
}
#endif
