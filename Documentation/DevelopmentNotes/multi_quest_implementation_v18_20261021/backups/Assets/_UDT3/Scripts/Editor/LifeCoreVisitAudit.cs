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
    /// <summary>Real existing Core routes in memory. No event scheduling or persisted life return is implied.</summary>
    public static class LifeCoreVisitAudit
    {
        private const string C01 = "EV_CORE_C01";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string C01Path = "Assets/_UDT3/Data/CoreEvents/C01_Test.asset";
        private const string CatalogPath = "Assets/_UDT3/Data/System/ActivityPlanCatalog.asset";
        private static readonly List<GameObject> Owned = new List<GameObject>();
        private static string firstError;

        [MenuItem("UDT3/Debug/Life/Run Life Core Visit Audit")]
        public static void Execute()
        {
            if (Application.isPlaying) throw new InvalidOperationException("Run the memory foundation audit in Edit Mode.");
            string diskBefore = SaveSnapshot();
            CoreEventDefinition definition = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(C01Path);
            ActivityPlanCatalog catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(CatalogPath);
            Require(definition != null && catalog != null, "Existing C01 or activity catalog is missing.");
            string coreBefore = JsonUtility.ToJson(definition), catalogBefore = JsonUtility.ToJson(catalog);
            firstError = null;
            Application.logMessageReceived += CaptureLog;
            try
            {
                catalog.Validate();
                AuditConstructionAndFailedBoot(definition, catalog);
                AuditEntryGuards(definition, catalog);
                AuditSevenRoutes(definition, catalog);
                AuditReturnContext(definition, catalog);
                AuditEndOfCalendar(definition, catalog);
                Require(RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00").SaveVersion == RunState.CurrentSaveVersion && SaveSnapshot() == diskBefore,
                    "SaveVersion or disk main/tmp/bak bytes, existence, or modification time changed.");
                Require(JsonUtility.ToJson(definition) == coreBefore && JsonUtility.ToJson(catalog) == catalogBefore,
                    "The existing content assets changed.");
                Require(firstError == null, "Unexpected Unity Error: " + firstError);
                Debug.Log("[UDT3] LIFE CORE VISIT AUDIT PASS | C01MemoryRoutes:7/7 | RealCompletion:PASS" +
                    " | LifeGrowth:13/7_TO_16/10 | NaturalStaminaGate:PASS | PlayerIdentity:SHARED" +
                    " | PrematureOrStaleEntry:REJECTED | DuplicateEntryAndReturn:REJECTED | ReturnContext:GUARDED" +
                    " | CompletionPair:REQUIRED | BootAndReset:MEMORY_ONLY | SaveVersion:" + RunState.CurrentSaveVersion + " | DiskWrites:NONE" +
                    " | ExistingDiskFixture:" + (File.Exists(RunStateFileStore.GetDebugSavePath()) ? "PRESENT" : "ABSENT") +
                    " | ContentAssets:UNCHANGED | Errors:0");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] LIFE CORE VISIT AUDIT FAIL | " + exception.Message);
                throw;
            }
            finally
            {
                Application.logMessageReceived -= CaptureLog;
                foreach (GameObject owner in Owned) if (owner != null) UnityEngine.Object.DestroyImmediate(owner);
                Owned.Clear();
            }
        }

        public static void ExecuteWithRegression()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != "UDT3_AutomatedAudit" || Application.productName != "C02ResponsibilityConfirm" ||
                Path.GetFileName(persistent) != "C02ResponsibilityConfirm" ||
                Path.GetFileName(Path.GetDirectoryName(persistent)) != "UDT3_AutomatedAudit")
                throw new InvalidOperationException("Life/Core regression requires a disposable isolated batch project.");

            // Only this isolated wrapper writes a fixture. Execute itself never creates, deletes, or loads a save.
            string path = RunStateFileStore.GetDebugSavePath();
            var originals = new[] { new SavedFile(path), new SavedFile(path + ".tmp"), new SavedFile(path + ".bak") };
            try
            {
                RunState diskFixture = RunState.CreateDebugInitialState(C01, "N_C01_OPEN_00");
                JsonUtility.FromJsonOverwrite("{\"runSeed\":91827}", diskFixture);
                JsonUtility.FromJsonOverwrite("{\"gold\":91827}", diskFixture.PlayerState);
                Require(RunStateFileStore.TrySave(diskFixture, path, out long bytes) && bytes > 0,
                    "Could not prepare the isolated existing-save fixture.");
                Execute();
            }
            finally { foreach (SavedFile original in originals) original.Restore(); }
            HalfMonthXpProgressionAudit.ExecuteWithRegression();
            Debug.Log("[UDT3] LIFE CORE FOUNDATION AUDIT PASS");
        }

        private static void AuditConstructionAndFailedBoot(CoreEventDefinition definition, ActivityPlanCatalog catalog)
        {
            HalfMonthXpProgression life = CreateLife(catalog);
            CoreEventRunner runner = CreateRunner();
            ExpectThrows<ArgumentNullException>(() => new LifeCoreVisit(null, definition, runner));
            ExpectThrows<ArgumentNullException>(() => new LifeCoreVisit(life, null, runner));
            ExpectThrows<ArgumentNullException>(() => new LifeCoreVisit(life, definition, null));
            ExpectThrows<ArgumentNullException>(() => RunState.CreateDebugInitialState(C01, "N_C01_OPEN_00", null));
            Require(!runner.TryInitializeMemorySession(definition, null, out string reason) &&
                !string.IsNullOrWhiteSpace(reason) && runner.IsMemoryOnly && !runner.TryAutoBoot() && runner.RunState == null,
                "Rejected memory initialization fell back to a disk or fresh runtime session.");
        }

        private static void AuditEntryGuards(CoreEventDefinition definition, ActivityPlanCatalog catalog)
        {
            HalfMonthXpProgression life = CreateLife(catalog);
            CoreEventRunner runner = CreateRunner();
            var visit = new LifeCoreVisit(life, definition, runner);
            RejectReturn(life, visit, runner);
            RejectEnter(life, visit, runner, life.Plan);
            Require(life.Plan.TrySetSlot(0, Training, out _), "Partial selection failed.");
            RejectEnter(life, visit, runner, life.Plan);
            Fill(life, Training);
            for (int slot = 0; slot < 3; slot++)
            {
                RejectEnter(life, visit, runner, life.Plan);
                Apply(life, slot);
            }
            RejectEnter(life, visit, runner, life.Plan);
            Apply(life, 3);
            RejectEnter(life, visit, runner, null);
            HalfMonthPlan previous = life.Plan;
            Require(life.TryStartNextPlan(previous, out _), "Could not prepare a stale plan fixture.");
            Settle(life, Rest);
            RejectEnter(life, visit, runner, previous);
            Require(visit.TryEnter(life.Plan, out string reason), "Valid completed plan entry failed: " + reason);
            Progress(life.Player, 13, 7);
            Require(visit.IsActive && !visit.HasReturned && !visit.CanReturn, "Fresh visit has invalid lifecycle flags.");
        }

        private static void AuditSevenRoutes(CoreEventDefinition definition, ActivityPlanCatalog catalog)
        {
            string[] branches = { "A", "A", "A", "B", "B", "C", "D" };
            int[] depths = { 0, 1, 2, 0, 1, 0, 0 };
            bool[] left = { true, false, true, true, false, false, false };
            string[] results = { "RES_C01_A_STYLE_ONLY", "RES_C01_A_BASIC", "RES_C01_A_DEEP",
                "RES_C01_B_STYLE_ONLY", "RES_C01_B_BASIC", "RES_C01_C_BASE", "RES_C01_D_BASE" };
            string[] jobs = { "JOB_ARTISAN", "JOB_ARTISAN", "JOB_ARTISAN", "JOB_GUARDIAN",
                "JOB_GUARDIAN", "JOB_TRADER", "JOB_MESSENGER" };
            string[] styles = { "STYLE_J", "STYLE_P", "STYLE_J", "STYLE_S", "STYLE_N", "STYLE_P", "STYLE_F" };
            for (int route = 0; route < branches.Length; route++)
            {
                HalfMonthXpProgression life = CreateLife(catalog);
                Settle(life, Training);
                if (route == 4)
                {
                    Require(life.TryStartNextPlan(life.Plan, out _), "Natural stamina gate plan could not advance.");
                    Settle(life, Training); // Two actual training plans unlock B's threshold 16, without a stat override.
                }
                int value = route == 4 ? 16 : 13, xp = route == 4 ? 10 : 7;
                Progress(life.Player, value, xp);
                string playerBefore = JsonUtility.ToJson(life.Player), resourcesBefore = WithoutStats(life.Player);
                CoreEventRunner runner = CreateRunner();
                var visit = new LifeCoreVisit(life, definition, runner);
                Require(visit.TryEnter(life.Plan, out string reason), "C01 entry failed: " + reason);
                Require(ReferenceEquals(life.Player, visit.RunState.PlayerState) && ReferenceEquals(visit.RunState, runner.RunState) &&
                    runner.IsMemoryOnly && runner.CoreEvent == definition && visit.RunState.CurrentNodeId.Value == definition.OpeningNodeId.Value &&
                    visit.RunState.EventStates.CompletedEventIds.Count == 0 && visit.RunState.MemoryState.EventMemoryRecords.Count == 0 &&
                    visit.RunState.JobEvidenceState.PrimarySelections.Count == 0 && visit.RunState.StyleState.Observations.Count == 0,
                    "Entry replaced life growth or manufactured Core completion/evidence.");
                AuditMemoryBootGuards(life, visit, runner, definition);
                RejectEnter(life, visit, runner, life.Plan);
                RejectReturn(life, visit, runner);
                CompleteRoute(runner, branches[route], depths[route], left[route]);
                ValidateCompletion(runner, branches[route], depths[route], results[route], jobs[route], styles[route]);
                Progress(life.Player, value, xp);
                Require(WithoutStats(life.Player) == resourcesBefore &&
                    ((route == 1 || route == 2) || JsonUtility.ToJson(life.Player) == playerBefore),
                    "C01 changed life growth, Gold, Fatigue, Energy, or other Player fields.");
                string completed = JsonUtility.ToJson(visit.RunState);
                runner.DebugReapplyCurrentNodeOperations();
                Require(JsonUtility.ToJson(visit.RunState) == completed && visit.CanReturn,
                    "Reapplied completed node duplicated evidence or memory.");
                var beforeReturn = new Snapshot(life, visit, runner);
                Require(visit.TryReturn(out reason) && visit.HasReturned && !visit.IsActive && !visit.CanReturn,
                    "Actual completed event could not return: " + reason);
                beforeReturn.CheckData(life, visit, runner);
                RejectReturn(life, visit, runner);
                RejectEnter(life, visit, runner, life.Plan);
                if (route == 0)
                {
                    string coreBefore = WithoutPlayerStats(visit.RunState);
                    HalfMonthPlan old = life.Plan;
                    Require(life.TryStartNextPlan(old, out _) && life.HalfMonthOffset == 1,
                        "Life did not resume at the next explicit half-month.");
                    Settle(life, Training);
                    Progress(life.Player, 16, 10);
                    Require(ReferenceEquals(life.Player, visit.RunState.PlayerState) && WithoutPlayerStats(visit.RunState) == coreBefore,
                        "Resumed life XP replaced shared Player or modified the completed Core record/resources.");
                    RejectEnter(life, visit, runner, old);
                }
                Debug.Log("[UDT3] LIFE CORE MEMORY ROUTE PASS | " + results[route]);
            }
        }

        private static void AuditMemoryBootGuards(HalfMonthXpProgression life, LifeCoreVisit visit,
            CoreEventRunner runner, CoreEventDefinition definition)
        {
            var before = new Snapshot(life, visit, runner);
            for (int i = 0; i < 2; i++) Require(runner.TryAutoBoot() && runner.LastBootMode == CoreEventRunner.BootModeMemoryOnly,
                "Auto boot attempted a disk session after memory initialization.");
            Require(!runner.TryInitializeMemorySession(definition,
                RunState.CreateDebugInitialState(C01, definition.OpeningNodeId.Value), out _), "Memory runner initialized twice.");
            Require(!runner.TryRestoreRunState(RunState.CreateDebugInitialState(C01, definition.OpeningNodeId.Value)),
                "Restore replaced the memory visit's shared state.");
            Require(!runner.TryBeginCoreEvent(C01, out _) && !runner.TryBeginCoreEvent("EV_CORE_C02", out _) &&
                !runner.TryActivateEventDefinition("EV_CORE_C02", out _), "Memory visit accepted a restart or event handoff.");
            runner.DebugResetRuntimeSessionForResumeTest();
            before.Check(life, visit, runner);
        }

        private static void AuditReturnContext(CoreEventDefinition definition, ActivityPlanCatalog catalog)
        {
            HalfMonthXpProgression life = CreateLife(catalog);
            Settle(life, Training);
            CoreEventRunner runner = CreateRunner();
            var visit = new LifeCoreVisit(life, definition, runner);
            Require(visit.TryEnter(life.Plan, out _), "Return-context entry failed.");
            visit.RunState.SetCurrentNodeId("N_C01_COMPLETE");
            RejectReturn(life, visit, runner); // A node pointer alone is never a completed event.
            visit.RunState.SetCurrentNodeId(definition.OpeningNodeId.Value);
            CompleteRoute(runner, "A", 0, true);
            Require(visit.CanReturn, "Real completion fixture cannot return.");

            // Corrupt only this already-played fixture; no successful completion is fabricated.
            RunState actual = visit.RunState;
            FieldInfo runnerState = typeof(CoreEventRunner).GetField("runState", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo playerState = typeof(RunState).GetField("playerState", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(runnerState != null && playerState != null, "Fixture identity fields were not found.");
            runnerState.SetValue(runner, JsonUtility.FromJson<RunState>(JsonUtility.ToJson(actual)));
            RejectReturn(life, visit, runner);
            runnerState.SetValue(runner, actual);
            playerState.SetValue(actual, PlayerState.CreateDebugInitialState());
            RejectReturn(life, visit, runner);
            playerState.SetValue(actual, life.Player);

            actual.SetCurrentNodeId(definition.OpeningNodeId.Value);
            RejectReturn(life, visit, runner);
            actual.SetCurrentNodeId("N_C01_COMPLETE"); // Restore the node already reached by actual route execution.
            string events = JsonUtility.ToJson(actual.EventStates);
            JsonUtility.FromJsonOverwrite("{\"completedEventIds\":[]}", actual.EventStates);
            RejectReturn(life, visit, runner);
            JsonUtility.FromJsonOverwrite(events, actual.EventStates);
            Require(visit.CanReturn, "Restoring the played fixture did not restore its return eligibility.");
            Require(life.TryStartNextPlan(life.Plan, out _), "Could not simulate a host changing its return plan.");
            RejectReturn(life, visit, runner);

            HalfMonthXpProgression missingMemoryLife = CreateLife(catalog);
            Settle(missingMemoryLife, Rest);
            CoreEventRunner missingMemoryRunner = CreateRunner();
            var missingMemoryVisit = new LifeCoreVisit(missingMemoryLife, definition, missingMemoryRunner);
            Require(missingMemoryVisit.TryEnter(missingMemoryLife.Plan, out _), "Memory-pair fixture entry failed.");
            CompleteRoute(missingMemoryRunner, "A", 0, true);
            Require(missingMemoryVisit.RunState.MemoryState.TryRemoveEventMemoryRecord(C01), "Could not remove fixture memory.");
            RejectReturn(missingMemoryLife, missingMemoryVisit, missingMemoryRunner);
        }

        private static void AuditEndOfCalendar(CoreEventDefinition definition, ActivityPlanCatalog catalog)
        {
            HalfMonthXpProgression life = CreateLife(catalog, new LifeCalendar(1, 1, 2));
            for (int offset = 0; offset < life.Calendar.TotalHalfMonths; offset++)
            {
                Settle(life, Rest);
                if (offset < life.Calendar.TotalHalfMonths - 1) Require(life.TryStartNextPlan(life.Plan, out _), "Calendar fixture advance failed.");
            }
            Require(life.IsComplete, "Final calendar fixture is incomplete.");
            CoreEventRunner runner = CreateRunner();
            RejectEnter(life, new LifeCoreVisit(life, definition, runner), runner, life.Plan);
        }

        private static void CompleteRoute(CoreEventRunner runner, string branch, int depth, bool left)
        {
            AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice);
            Require(runner.SelectResponsibilityBranch(branch), "C01 responsibility failed.");
            AdvanceUntil(runner, CoreNodeTypeIds.StyleChoice);
            Require(runner.SelectStyleOption(left), "C01 style failed.");
            for (int step = 0; step < 24 && CurrentNode(runner).NodeType.Value != CoreNodeTypeIds.Complete; step++)
            {
                CoreNode node = CurrentNode(runner);
                if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                {
                    bool take = node.NodeType.Value == CoreNodeTypeIds.StatGateBasic ? depth >= 1 : depth >= 2;
                    if (take)
                    {
                        Require(node.ConditionRoutes.Count > 0, "Gate route missing.");
                        StatGateData gate = runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value);
                        Require(gate != null, "Gate definition missing.");
                        // Craft training is outside this slice. Only these two regression fixtures override craft.
                        if (branch == "A") Require(runner.RunState.PlayerState.SetStatValueForDebug(gate.StatId.Value, gate.RequiredValue), "Craft fixture failed.");
                        Require(runner.TakeCurrentStatGateOption(), "C01 stat gate failed.");
                    }
                    else Require(runner.ContinueCurrentStatGate(), "C01 locked/continued gate failed.");
                }
                else Require(runner.AdvanceToNextNode(), "C01 route advance failed.");
            }
            Require(CurrentNode(runner).NodeType.Value == CoreNodeTypeIds.Complete, "C01 did not reach its real completion node.");
        }

        private static void ValidateCompletion(CoreEventRunner runner, string branch, int depth, string result, string job, string style)
        {
            RunState state = runner.RunState;
            EventMemoryRecord record = state.MemoryState.FindEventMemoryRecord(C01);
            string depthId = depth == 2 ? "DEEP" : depth == 1 ? "BASIC" : "NONE";
            string npcMemory = "MEM_NPC_COACHMAN_C01_" + job.Substring("JOB_".Length);
            Require(state.EventStates.IsCompleted(C01) && !state.EventStates.IsCompleted("EV_CORE_C02") &&
                state.EventStates.CompletedEventIds.Count == 1 && state.JobEvidenceState.PrimarySelections.Count == 1 &&
                state.StyleState.Observations.Count == 1 && state.MemoryState.EventMemoryRecords.Count == 1 &&
                state.MemoryState.GlobalTags.Count == 2 && state.MemoryState.ContainsGlobalTag("MEM_C01_WATERWAY_RESPONSIBILITY") &&
                state.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL") &&
                state.MemoryState.ContainsNpcMemoryTag("NPC_COACHMAN", npcMemory) &&
                state.RelationStates.ContainsNpcMemoryTag("NPC_COACHMAN", npcMemory) &&
                state.ActiveCoreEventState.ChosenResponsibilityId.Value == "CHO_C01_RESP_" + branch &&
                state.ActiveCoreEventState.PrimaryJobId.Value == job && state.ActiveCoreEventState.StyleSide.Value == style &&
                state.ActiveCoreEventState.StatDepthReached.Value == depthId && record != null && record.ResultStateId.Value == result &&
                record.StatDepthReached.Value == depthId && record.ChosenResponsibilityId.Value == "CHO_C01_RESP_" + branch &&
                record.PrimaryJobId.Value == job && record.StyleSide.Value == style, "Actual completion/evidence mismatch: " + result);
        }

        private static HalfMonthXpProgression CreateLife(ActivityPlanCatalog catalog, LifeCalendar calendar = null)
        {
            PlayerState player = PlayerState.CreateDebugInitialState();
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", player);
            return new HalfMonthXpProgression(calendar ?? new LifeCalendar(3, 5, 4), player, catalog.IsKnownActivity,
                id => { PlanActivityCard card = catalog.FindCard(id); return card == null ? null :
                    new ActivityGrowthInput(card.ActivityId.Value, card.PrimaryStatId.Value, card.PrimaryXp); }, StatXpOverflowPolicy.RequireDecision);
        }
        private static CoreEventRunner CreateRunner()
        {
            var owner = new GameObject("Life Core memory audit runner") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false); Owned.Add(owner);
            return owner.AddComponent<CoreEventRunner>();
        }
        private static void Fill(HalfMonthXpProgression life, string id)
        {
            for (int slot = 0; slot < life.Plan.SlotCount; slot++) Require(life.Plan.TrySetSlot(slot, id, out _), "Plan selection failed.");
            Require(life.Plan.TryConfirm(out _, out _), "Plan confirmation failed.");
        }
        private static void Apply(HalfMonthXpProgression life, int slot) => Require(
            life.TryApplySlot(life.Plan, slot, out PlanXpReceipt receipt, out _) && receipt != null, "Actual XP application failed.");
        private static void Settle(HalfMonthXpProgression life, string id)
        { Fill(life, id); for (int slot = 0; slot < life.Plan.SlotCount; slot++) Apply(life, slot); }
        private static CoreNode CurrentNode(CoreEventRunner runner)
        { CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value); Require(node != null, "Current node missing."); return node; }
        private static void AdvanceUntil(CoreEventRunner runner, string nodeType)
        {
            for (int step = 0; step < 12 && CurrentNode(runner).NodeType.Value != nodeType; step++)
                Require(runner.AdvanceToNextNode(), "Advance to choice failed.");
            Require(CurrentNode(runner).NodeType.Value == nodeType, "Expected choice was not reached.");
        }
        private static void Progress(PlayerState player, int value, int xp) => Require(
            player.TryGetStatProgress("STAT_STAMINA", out int actualValue, out int actualXp) && actualValue == value && actualXp == xp,
            "Shared stamina growth changed: expected " + value + "/" + xp);
        private static string WithoutPlayerStats(RunState state)
        { RunState copy = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state)); JsonUtility.FromJsonOverwrite("{\"stats\":[]}", copy.PlayerState); return JsonUtility.ToJson(copy); }
        private static string WithoutStats(PlayerState player)
        { PlayerState copy = JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(player)); JsonUtility.FromJsonOverwrite("{\"stats\":[]}", copy); return JsonUtility.ToJson(copy); }
        private static void RejectEnter(HalfMonthXpProgression life, LifeCoreVisit visit, CoreEventRunner runner, HalfMonthPlan expected)
        { var before = new Snapshot(life, visit, runner); Require(!visit.TryEnter(expected, out string reason) && !string.IsNullOrWhiteSpace(reason), "Invalid/duplicate entry succeeded."); before.Check(life, visit, runner); }
        private static void RejectReturn(HalfMonthXpProgression life, LifeCoreVisit visit, CoreEventRunner runner)
        { var before = new Snapshot(life, visit, runner); Require(!visit.CanReturn && !visit.TryReturn(out string reason) && !string.IsNullOrWhiteSpace(reason), "Incomplete/stale/duplicate return succeeded."); before.Check(life, visit, runner); }

        private sealed class Snapshot
        {
            private readonly HalfMonthPlan plan; private readonly PlanXpSettlement settlement;
            private readonly RunState state, runnerState; private readonly PlayerState player;
            private readonly int offset; private readonly bool active, returned, canReturn;
            private readonly string playerJson, stateJson, runnerJson, slots;
            private readonly PlanXpReceipt[] receipts;
            public Snapshot(HalfMonthXpProgression life, LifeCoreVisit visit, CoreEventRunner runner)
            {
                plan = life.Plan; settlement = life.Settlement; state = visit.RunState; runnerState = runner.RunState; player = life.Player;
                offset = life.HalfMonthOffset; active = visit.IsActive; returned = visit.HasReturned; canReturn = visit.CanReturn;
                playerJson = JsonUtility.ToJson(player); stateJson = Json(state); runnerJson = Json(runnerState); slots = Slots(plan);
                receipts = settlement == null ? Array.Empty<PlanXpReceipt>() : new PlanXpReceipt[settlement.Receipts.Count];
                for (int i = 0; i < receipts.Length; i++) receipts[i] = settlement.Receipts[i];
            }
            public void CheckData(HalfMonthXpProgression life, LifeCoreVisit visit, CoreEventRunner runner)
            {
                Require(ReferenceEquals(plan, life.Plan) && ReferenceEquals(settlement, life.Settlement) && ReferenceEquals(player, life.Player) &&
                    ReferenceEquals(state, visit.RunState) && ReferenceEquals(runnerState, runner.RunState) && offset == life.HalfMonthOffset &&
                    playerJson == JsonUtility.ToJson(life.Player) && stateJson == Json(visit.RunState) && runnerJson == Json(runner.RunState) &&
                    slots == Slots(life.Plan) && receipts.Length == (life.Settlement == null ? 0 : life.Settlement.Receipts.Count),
                    "Visit operation changed life/Core data, identity, date, or receipt count.");
                for (int i = 0; i < receipts.Length; i++) Require(ReferenceEquals(receipts[i], life.Settlement.Receipts[i]), "Visit replaced an XP receipt.");
            }
            public void Check(HalfMonthXpProgression life, LifeCoreVisit visit, CoreEventRunner runner)
            { CheckData(life, visit, runner); Require(active == visit.IsActive && returned == visit.HasReturned && canReturn == visit.CanReturn, "Rejected operation changed visit flags."); }
            private static string Json(RunState value) => value == null ? "NULL" : JsonUtility.ToJson(value);
            private static string Slots(HalfMonthPlan value)
            { string result = value.IsConfirmed.ToString(); for (int i = 0; i < value.SlotCount; i++) result += "|" + value.GetSlot(i); return result; }
        }
        private sealed class SavedFile
        {
            private readonly string path; private readonly byte[] bytes; private readonly DateTime modified;
            public SavedFile(string path)
            { this.path = path; if (File.Exists(path)) { bytes = File.ReadAllBytes(path); modified = File.GetLastWriteTimeUtc(path); } }
            public void Restore()
            { if (bytes == null) { if (File.Exists(path)) File.Delete(path); } else { File.WriteAllBytes(path, bytes); File.SetLastWriteTimeUtc(path, modified); } }
        }
        private static string SaveSnapshot()
        { string path = RunStateFileStore.GetDebugSavePath(); return FileHash(path) + "|" + FileHash(path + ".tmp") + "|" + FileHash(path + ".bak"); }
        private static string FileHash(string path)
        {
            if (!File.Exists(path)) return "ABSENT";
            using (SHA256 hash = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)));
        }
        private static void CaptureLog(string condition, string stackTrace, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) firstError = firstError ?? condition; }
        private static void ExpectThrows<T>(Action action) where T : Exception
        { try { action(); } catch (T) { return; } throw new InvalidOperationException("Expected " + typeof(T).Name); }
        private static void Require(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
