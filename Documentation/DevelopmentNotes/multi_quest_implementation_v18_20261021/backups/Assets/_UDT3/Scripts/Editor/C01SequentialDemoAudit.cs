#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Owned, disposable RunState fixtures. Never starts the owner's Editor or save slot.</summary>
    public static class C01SequentialDemoAudit
    {
        public const string EventId = "EV_CORE_C01";
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        [Serializable] public sealed class Fixture
        {
            public string id, role, side, depth;
            public int craft, stamina;
            public bool known, basic, deep;
            public int ExpectedMenus => role == "A" ? basic ? 2 : 1 : role == "B" ? 1 : 0;
        }
        [Serializable] public sealed class RouteReceipt
        {
            public string id, result, depth, axis, side;
            public int menus, confirmations, jobEvidence, styleEvidence, serializedResumes;
            public bool knownAtEntry, nameTextSeen, askedNameSeen, nameIntroductionSeen, originalPlayerPreserved;
            public List<string> confirmedActions = new List<string>();
        }
        [Serializable] sealed class Report
        {
            public string status = "RUNNING", failure = "", startedUtc, finishedUtc, definitionPath;
            public string scope = "New C01 v3 through actual CoreEventRunner and RunState; explicit fixture stats, not normal-growth proof. No graphical or owner-save claim.";
            public int contentVersion, saveVersion, assertions, routes, thresholdCases, roundTrips, diskLoads, legacyCases, settlementCases, combatSnapshots;
            public List<RouteReceipt> routeResults = new List<RouteReceipt>();
            public List<string> passed = new List<string>();
        }
        static Report report;
        static string folder;

        public static void Execute()
        {
            RequireIsolated();
            folder = EvidenceDirectory();
            report = new Report { startedUtc = DateTime.UtcNow.ToString("o"), saveVersion = RunState.CurrentSaveVersion };
            try
            {
                var definition = LoadDefinition();
                report.definitionPath = AssetDatabase.GetAssetPath(definition);
                report.contentVersion = definition.ContentVersion;
                Check(definition.ContentVersion == 3, "Expected explicit sequential contentVersion3.");
                Check(definition.StyleChoiceSets.Count == 4 && definition.StyleChoiceSets.All(s => s.Axis.Value == "AXIS_JP"), "All four new method choices must observe JP.");
                Check(definition.StatGates.Count == 3 && definition.StatGates.All(g => g.DisplayWhenLocked), "All three ability gates must retain locked options.");
                Check(definition.StatGates.Count(g => g.StatId.Value == "STAT_CRAFT" && g.RequiredValue == 16) == 1 &&
                    definition.StatGates.Count(g => g.StatId.Value == "STAT_CRAFT" && g.RequiredValue == 28) == 1 &&
                    definition.StatGates.Count(g => g.StatId.Value == "STAT_STAMINA" && g.RequiredValue == 16) == 1, "Ability requirements differ from manuscript.");
                foreach (var fixture in Fixtures())
                {
                    var row = RunFixture(definition, fixture, true);
                    report.routeResults.Add(row); report.routes++;
                }
                Check(report.routes == 44 && report.routeResults.Select(r => r.id).Distinct().Count() == 44, "Unique44 coverage incomplete.");
                Thresholds(definition);
                NegativeStates(definition);
                LegacyPreservation(definition);
                SettlementAndCombat(definition);
                report.passed.Add("44 distinct sequential routes; threshold/locked guards; deferred actual performance; exact state resumes and no resource/card grants");
                report.status = "PASS";
                Debug.Log("[UDT3 SEQUENTIAL] Session PASS | Routes44 | " + folder);
            }
            catch (Exception error) { report.status = "FAIL"; report.failure = error.ToString(); throw; }
            finally { report.finishedUtc = DateTime.UtcNow.ToString("o"); File.WriteAllText(Path.Combine(folder, "session-audit.json"), JsonUtility.ToJson(report, true)); }
        }

        public static void RequireIsolated()
        {
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).TrimEnd(Path.DirectorySeparatorChar).Replace('\\', '/');
            if (!Application.isBatchMode || Application.companyName != "UDT3_AutomatedAudit" || Application.productName != "WF03C01" ||
                !project.Equals("D:/CodexData/temp/UDT3-WF03-C01-20261017/Project", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Sequential audit is restricted to the agreed disposable WF03C01 clone.");
        }
        public static string Argument(string name, string fallback = "")
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            return fallback;
        }
        public static string EvidenceDirectory()
        {
            string value = Argument("-c01SequentialEvidence");
            Require(!string.IsNullOrWhiteSpace(value), "Explicit -c01SequentialEvidence is required.");
            value = Path.GetFullPath(value);
            Require(value.StartsWith("D:\\", StringComparison.OrdinalIgnoreCase) && !value.StartsWith(Path.GetFullPath(Application.dataPath), StringComparison.OrdinalIgnoreCase), "Evidence must stay on D outside Assets.");
            Require(!Directory.Exists(value) || Directory.GetFileSystemEntries(value).Length == 0, "Evidence directory must be fresh; preserve earlier failures.");
            Directory.CreateDirectory(value); return value;
        }
        public static CoreEventDefinition LoadDefinition()
        {
            string specified = Argument("-c01SequentialDefinition");
            var matches = specified != "" ? new[] { AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(specified) } : new[] { C01SequentialContent.Load() };
            Require(matches.Length == 1 && matches[0] != null && matches[0].EventId.Value == EventId && matches[0].ContentVersion == 3,
                "Generate the C01 v3 definition first, or supply its exact -c01SequentialDefinition asset path.");
            return matches[0];
        }
        public static List<Fixture> Fixtures()
        {
            var list = new List<Fixture>();
            foreach (string role in new[] { "A", "B", "C", "D" })
                foreach (int level in role == "A" ? new[] { 10, 16, 28 } : role == "B" ? new[] { 10, 16 } : new[] { 10 })
                    foreach (string depth in role == "A" ? level < 16 ? new[] { "BASE" } : level < 28 ? new[] { "BASE", "BASIC" } : new[] { "BASE", "BASIC", "DEEP" } :
                        role == "B" && level >= 16 ? new[] { "BASE", "BASIC" } : new[] { "BASE" })
                        foreach (string side in new[] { "J", "P" }) foreach (bool known in new[] { true, false })
                            list.Add(new Fixture { id = role + level + "_" + side + "_" + depth + "_" + (known ? "KNOWN" : "ASK"), role = role, side = side, depth = depth,
                                craft = role == "A" ? level : 10, stamina = role == "B" ? level : 10, known = known, basic = depth != "BASE", deep = depth == "DEEP" });
            return list;
        }
        public static RunState NewState(CoreEventDefinition definition, Fixture fixture)
        {
            var state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
            Require(state.PlayerState.SetPlayerName("순차검수"), "Fixture name could not be set.");
            Require(state.PlayerState.SetStatValueForDebug("STAT_CRAFT", fixture.craft) && state.PlayerState.SetStatValueForDebug("STAT_STAMINA", fixture.stamina), "Fixture stats could not be set.");
            if (fixture.known)
            {
                state.RelationStates.GetOrCreate("NPC_COACHMAN").SetStageForDebug(1);
                // Seed only authored NAME variant conditions, never work/action completion tags.
                foreach (var block in definition.DialoguePresentationBlocks.Where(b => (b.DialogueBlockId.Value + b.SourceNodeId.Value).IndexOf("NAME", StringComparison.OrdinalIgnoreCase) >= 0))
                    foreach (var variant in block.Variants)
                        if (variant.ConditionType == DialoguePresentationResolver.ConditionNpcMemoryTag)
                        {
                            state.MemoryState.SetNpcMemoryTag(variant.ConditionKey, new StableId(variant.ConditionValue), true, out _);
                            state.RelationStates.GetOrCreate(variant.ConditionKey.Value).SetMemoryTag(new StableId(variant.ConditionValue), true, out _);
                        }
            }
            return state;
        }
        public static CoreEventRunner NewRunner(CoreEventDefinition definition, RunState state, bool resume, Func<RunState, string, bool> writer = null)
        {
            var owner = new GameObject("C01SequentialOwnedAudit") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false);
            var runner = owner.AddComponent<CoreEventRunner>();
            if (!runner.TryInitializeOwnedSession(definition, state, resume, writer ?? ((s, reason) => true), out string failure))
            { UnityEngine.Object.DestroyImmediate(owner); throw new InvalidOperationException("Owned runner initialize: " + failure); }
            return runner;
        }
        public static CoreNode Current(CoreEventRunner runner) => runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
        public static StatGateData CurrentGate(CoreEventRunner runner)
        { var node = Current(runner); return node?.ConditionRoutes?.Count == 1 ? runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value) : null; }
        public static string Json(RunState state)
        { Require(RunStateJsonSerializer.TrySerialize(state, out string json), "RunState serialization failed."); return json; }
        public static bool Deferred(CoreEventRunner runner) => BoolProperty(runner, "UsesDeferredPerformance");
        public static string PerformanceAction(CoreEventRunner runner) => (string)Property(runner, "CurrentPerformanceActionId");
        public static bool PerformanceConfirmed(CoreEventRunner runner) => BoolProperty(runner, "IsCurrentPerformanceConfirmed");
        public static bool Confirm(CoreEventRunner runner, string node)
        {
            var method = typeof(CoreEventRunner).GetMethod("ConfirmCurrentNodePerformance", Instance, null, new[] { typeof(string) }, null);
            Require(method != null, "Deferred performance API is missing.");
            return (bool)method.Invoke(runner, new object[] { node });
        }
        static object Property(object value, string name)
        { var property = value.GetType().GetProperty(name, Instance); Require(property != null, "Required API missing: " + name); return property.GetValue(value); }
        static bool BoolProperty(object value, string name) => (bool)Property(value, name);
        public static void Require(bool okay, string reason) { if (!okay) throw new InvalidOperationException(reason); }
        static void Check(bool okay, string reason) { report.assertions++; Require(okay, reason); }

        static RouteReceipt RunFixture(CoreEventDefinition definition, Fixture fixture, bool resumeEachStep)
        {
            var row = new RouteReceipt { id = fixture.id, knownAtEntry = fixture.known };
            var runner = NewRunner(definition, NewState(definition, fixture), false);
            string player = JsonUtility.ToJson(runner.RunState.PlayerState), cards = JsonUtility.ToJson(runner.RunState.MemoryCards);
            string relation = RelationshipResources(runner.RunState);
            try
            {
                Check(Deferred(runner), "v3 runner did not select deferred actual-performance behavior.");
                for (int step = 0; step < 180; step++)
                {
                    var node = Current(runner); Check(node != null, fixture.id + ": missing node.");
                    CollectNameText(runner, row);
                    if (node.NodeType.Value == CoreNodeTypeIds.Complete) break;
                    string action = PerformanceAction(runner);
                    if (!PerformanceConfirmed(runner))
                    {
                        string before = Json(runner.RunState);
                        Check(!runner.AdvanceToNextNode() && Json(runner.RunState) == before, "Unperformed action advanced or mutated state: " + action);
                        Check(!Confirm(runner, "STALE_OR_FOREIGN_NODE") && Json(runner.RunState) == before, "Foreign performance cursor accepted.");
                        Check(Confirm(runner, node.NodeId.Value), "Actual performance confirmation failed: " + action);
                        if (!string.IsNullOrEmpty(action)) row.confirmedActions.Add(action);
                        row.confirmations++;
                        string confirmed = Json(runner.RunState);
                        Confirm(runner, node.NodeId.Value);
                        Check(Json(runner.RunState) == confirmed, "Repeated performance confirmation duplicated state.");
                        if (resumeEachStep) Resume(ref runner, definition, row);
                    }
                    if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                    {
                        Check(runner.SelectResponsibilityBranch(fixture.role), "Responsibility selection failed.");
                        Check(CountJobs(runner.RunState) == 0 && CountStyles(runner.RunState) == 0, "Responsibility intent granted evidence before work.");
                    }
                    else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                    {
                        Check(runner.SelectStyleOption(fixture.side == "J"), "Method selection failed.");
                        Check(CountJobs(runner.RunState) == 0 && CountStyles(runner.RunState) == 0, "Method intent granted evidence before work.");
                    }
                    else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {
                        var gate = CurrentGate(runner); row.menus++;
                        Check(gate != null && gate.DisplayWhenLocked, "Required locked choice is hidden.");
                        Check(CountJobs(runner.RunState) == 1 && CountStyles(runner.RunState) == 1, "Base work did not produce exactly responsibility1/method1.");
                        Check(runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int actual), "Actual player stat is missing.");
                        if (actual < gate.RequiredValue)
                        {
                            string before = Json(runner.RunState);
                            Check(!runner.TakeCurrentStatGateOption() && Json(runner.RunState) == before, "Locked USE accepted or changed saved state.");
                        }
                        bool use = gate.Stage.Value == "DEEP" ? fixture.deep : fixture.basic;
                        string oldDepth = runner.RunState.ActiveCoreEventState.StatDepthReached.Value;
                        Check(use ? runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate(), "Ability selection failed.");
                        if (use) Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == oldDepth, "Ability intent already granted actual mastery.");
                    }
                    else Check(runner.AdvanceToNextNode(), "Ordinary node failed to advance: " + node.NodeId.Value);
                    if (resumeEachStep) Resume(ref runner, definition, row);
                    Check(step != 179, "Route exceeded its bounded traversal.");
                }
                AssertCompleted(runner, fixture, row);
                Check(JsonUtility.ToJson(runner.RunState.PlayerState) == player && JsonUtility.ToJson(runner.RunState.MemoryCards) == cards && RelationshipResources(runner.RunState) == relation,
                    "C01 changed XP/resources/cards/familiarity/Trust instead of only allowed name/memory state.");
                row.originalPlayerPreserved = true;
                string complete = Json(runner.RunState);
                runner.DebugReapplyCurrentNodeOperations();
                Check(Json(runner.RunState) == complete, "Reapplying completion duplicated effects.");
                var completedRecord = runner.RunState.MemoryState.FindEventMemoryRecord(EventId);
                runner.TryCommitCurrentEventCompletion(completedRecord.ResultStateId, completedRecord.StatVariantId, completedRecord.NotableMemoryTags, completedRecord.StoryRevealIds, out _);
                Check(Json(runner.RunState) == complete, "Repeated completion commit changed state.");
                string path = Path.Combine(folder, fixture.id + ".json");
                Check(RunStateFileStore.TrySave(runner.RunState, path, out _), "Explicit audit save failed.");
                Check(RunStateFileStore.TryLoad(path, out RunState loaded, out _) && Json(loaded) == complete, "Disk completion resume changed state.");
                report.diskLoads++;
                return row;
            }
            finally { if (runner != null) UnityEngine.Object.DestroyImmediate(runner.gameObject); }
        }
        static void Resume(ref CoreEventRunner runner, CoreEventDefinition definition, RouteReceipt row)
        {
            string json = Json(runner.RunState);
            Check(RunStateJsonSerializer.TryDeserialize(json, out RunState restored) && Json(restored) == json, "Exact saved-state roundtrip failed.");
            string action = PerformanceAction(runner); bool confirmed = PerformanceConfirmed(runner);
            var replacement = NewRunner(definition, restored, true);
            Check(Json(replacement.RunState) == json && PerformanceAction(replacement) == action && PerformanceConfirmed(replacement) == confirmed, "Restore replayed operations or lost performance receipt.");
            Check(C01SequentialContent.TryValidate(definition, replacement.RunState, out string reason), "Resumed v3 state failed provenance validation: " + reason);
            UnityEngine.Object.DestroyImmediate(runner.gameObject); runner = replacement; report.roundTrips++; row.serializedResumes++;
        }
        public static int CountJobs(RunState state) => state.JobEvidenceState.PrimarySelections.Count(r => r.EventId.Value == EventId);
        public static int CountStyles(RunState state) => state.StyleState.Observations.Count(r => r.EventId.Value == EventId);
        public static string RelationshipResources(RunState state)
        {
            var copy = JsonUtility.FromJson<RelationStateStore>(JsonUtility.ToJson(state.RelationStates));
            // Name/branch memory is permitted. Numeric relationship resources are not.
            return string.Join("|", new[] { "NPC_COACHMAN", "NPC_INNKEEPER", "NPC_MARTHA" }.Select(id =>
            { var r = copy.GetOrCreate(id); return id + ":" + r.Familiarity + ":" + string.Join(",", r.TrustEvidenceIds.Select(v => v.Value)); }));
        }
        public static void CollectNameText(CoreEventRunner runner, RouteReceipt row)
        {
            if (!DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, Current(runner), out _, out var variant)) return;
            foreach (var line in variant.Lines)
            {
                if (line.Text.Contains("이름이 뭐였지?")) row.askedNameSeen = true;
                if (line.Text == "[PLAYER_NAME]요.") row.nameIntroductionSeen = true;
                if (line.Text.Contains("[PLAYER_NAME]"))
                { string resolved = DialogueTextTokenResolver.Resolve(line.Text, runner.RunState); Require(resolved.Contains("순차검수") && !resolved.Contains("[PLAYER_NAME]"), "Player-name token is unresolved."); row.nameTextSeen = true; }
            }
        }
        public static void AssertCompleted(CoreEventRunner runner, Fixture fixture, RouteReceipt row)
        {
            var state = runner.RunState; var record = state.MemoryState.FindEventMemoryRecord(EventId);
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete && state.EventStates.IsCompleted(EventId) && record != null, "Real completion transaction missing.");
            row.result = record.ResultStateId.Value; row.depth = record.StatDepthReached.Value; row.axis = record.StyleAxis.Value; row.side = record.StyleSide.Value;
            row.jobEvidence = CountJobs(state); row.styleEvidence = CountStyles(state);
            Require(row.menus == fixture.ExpectedMenus, "Ability menu count differs: " + fixture.id + "/" + row.menus);
            Require(row.depth == (fixture.depth == "BASE" ? "NONE" : fixture.depth) && row.axis == "AXIS_JP" && row.side == "STYLE_" + fixture.side && row.jobEvidence == 1 && row.styleEvidence == 1,
                "Actual mastery or JP/evidence mismatch: " + fixture.id);
            Require(row.nameTextSeen, "Completed route never displayed the player's name.");
            Require(row.askedNameSeen == !fixture.known && row.nameIntroductionSeen == !fixture.known, "KNOWN/ASK source dialogue branch differs from entry state.");
            Require(row.result == "RES_C01_V3_" + fixture.role + "_" + fixture.depth, "Versioned outcome differs from actual completed depth.");
            string[] expectedActions = fixture.role == "A" && fixture.deep ? new[] { "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT", "ALIGN_EXISTING_GATE_PIN_GUIDE", "TEST_ONE_GATE_OPEN_CLOSE" } :
                fixture.role == "A" && fixture.basic ? new[] { "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT" } :
                fixture.role == "B" && fixture.basic ? new[] { "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE" } : Array.Empty<string>();
            string[] actualActions = state.MemoryState.GlobalTags.Select(t => t.Value).Where(t => t.StartsWith(C01SequentialContent.ActionPrefix, StringComparison.Ordinal))
                .Select(t => t.Substring(C01SequentialContent.ActionPrefix.Length)).Where(t => !t.StartsWith("METHOD_", StringComparison.Ordinal)).OrderBy(t => t).ToArray();
            Require(actualActions.SequenceEqual(expectedActions.OrderBy(t => t)), "Actual ability receipts differ from executed actions.");
        }

        static void NegativeStates(CoreEventDefinition definition)
        {
            var f = Fixtures()[0];
            var runner = NewRunner(definition, NewState(definition, f), false);
            try
            {
                string original = Json(runner.RunState);
                foreach (string invented in new[] { C01SequentialContent.ActionPrefix + "TEST_ONE_GATE_OPEN_CLOSE", C01SequentialContent.DonePrefix + "A_RESULT_DEEP", C01SequentialContent.DecisionPrefix + "A_DEEP_USE" })
                {
                    Check(RunStateJsonSerializer.TryDeserialize(original, out RunState corrupt), "Negative fixture decode failed.");
                    corrupt.MemoryState.SetGlobalTag(new StableId(invented), true, out _);
                    string before = JsonUtility.ToJson(corrupt);
                    Check(!C01SequentialContent.TryValidate(definition, corrupt, out _) && JsonUtility.ToJson(corrupt) == before, "Future receipt accepted or rejection changed input.");
                }
                Check(Json(runner.RunState) == original, "Detached negative probes changed the valid source.");
            }
            finally { UnityEngine.Object.DestroyImmediate(runner.gameObject); }
        }
        static void Thresholds(CoreEventDefinition definition)
        {
            foreach (int craft in new[] { 15, 16, 27, 28 })
                foreach (bool use in craft < 16 ? new[] { false } : new[] { false, true })
                {
                    string depth = !use ? "BASE" : craft < 28 ? "BASIC" : "DEEP";
                    RunFixture(definition, new Fixture { id = "TH_A" + craft + "_" + use, role = "A", side = "J", craft = craft, stamina = 10, depth = depth, basic = use, deep = use && craft >= 28 }, false); report.thresholdCases++;
                }
            foreach (int stamina in new[] { 15, 16, 28 })
            {
                bool use = stamina >= 16;
                RunFixture(definition, new Fixture { id = "TH_B" + stamina, role = "B", side = "P", craft = 28, stamina = stamina, depth = use ? "BASIC" : "BASE", basic = use }, false); report.thresholdCases++;
            }
            foreach (string role in new[] { "C", "D" })
            { RunFixture(definition, new Fixture { id = "TH_HIGH_" + role, role = role, side = "J", craft = 28, stamina = 28, depth = "BASE" }, false); report.thresholdCases++; }
        }

        static void LegacyPreservation(CoreEventDefinition latest)
        {
            var old = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset");
            Check(old != null && old.ContentVersion == 2, "Preserved v2 C01 definition is missing.");
            foreach (string role in new[] { "A", "D" })
            {
                var f = new Fixture { id = "LEGACY_" + role, role = role, side = "J", craft = 10, stamina = 10, depth = "BASE" };
                var runner = NewRunner(old, NewState(old, f), false);
                try
                {
                    for (int guard = 0; guard < 120 && Current(runner).NodeType.Value != CoreNodeTypeIds.Complete; guard++)
                    {
                        var n = Current(runner);
                        Check(!Deferred(runner), "Old v2 was silently interpreted as new deferred v3.");
                        if (n.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Check(runner.SelectResponsibilityBranch(role), "Legacy responsibility failed.");
                        else if (n.NodeType.Value == CoreNodeTypeIds.StyleChoice) Check(runner.SelectStyleOption(true), "Legacy style failed.");
                        else if (CoreNodeTypeIds.RequiresStatResolution(n.NodeType.Value)) Check(runner.ContinueCurrentStatGate(), "Legacy fallback failed.");
                        else Check(runner.AdvanceToNextNode(), "Legacy node advance failed.");
                    }
                    string saved = Json(runner.RunState);
                    Check(RunStateJsonSerializer.TryDeserialize(saved, out RunState restored), "Legacy saved state failed to decode.");
                    var resumed = NewRunner(old, restored, true);
                    try
                    {
                        var memory = resumed.RunState.MemoryState.FindEventMemoryRecord(EventId);
                        Check(Json(resumed.RunState) == saved && memory != null && memory.StyleAxis.Value == (role == "A" ? "AXIS_SN" : "AXIS_TF"), "Old SN/TF history was translated or replayed.");
                        Check(resumed.CoreEvent.ContentVersion == 2 && !Deferred(resumed), "Legacy restore bound the new graph.");
                        var versionHost = runner.gameObject.AddComponent<LifeCorePlayTest>();
                        typeof(LifeCorePlayTest).GetField("coreDefinition", Instance).SetValue(versionHost, old);
                        Check(versionHost.ResolveDefinitionForState(restored) == old && versionHost.ResolveDefinitionForNewEntry(EventId) == latest,
                            "Actual life host did not separate saved v2 from fresh v3.");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(resumed.gameObject); }
                    report.legacyCases++;
                }
                finally { UnityEngine.Object.DestroyImmediate(runner.gameObject); }
            }
            report.passed.Add("Actual preserved v2 A/D completion and resume retain SN/TF, separate from fresh v3 JP. The actual life-host resolver is exercised here on inactive owned components; graphical checks are separate.");
        }
        static void SettlementAndCombat(CoreEventDefinition definition)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            Check(catalog != null, "Activity catalog missing.");
            var player = PlayerState.CreateDebugInitialState(); player.SetPlayerName("순차검수");
            var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), player, catalog.IsKnownActivity,
                id => { var c = catalog.FindCard(id); return c == null ? null : new ActivityGrowthInput(c.ActivityId.Value, c.PrimaryStatId.Value, c.PrimaryXp); }, StatXpOverflowPolicy.RequireDecision);
            for (int slot = 0; slot < life.Plan.SlotCount; slot++) Check(life.Plan.TrySetSlot(slot, "ACT_TRAIN_SELF_STAMINA_BASIC", out _), "Training fixture plan failed.");
            Check(life.TryConfirmPlan(out _), "Actual plan settlement could not begin.");
            for (int slot = 0; slot < life.Plan.SlotCount; slot++) Check(life.TryApplySlot(life.Plan, slot, out _, out _), "Actual activity XP application failed.");
            string settled = JsonUtility.ToJson(player);
            Check(!life.TryApplySlot(life.Plan, 0, out _, out _) && JsonUtility.ToJson(player) == settled, "Duplicate settlement granted growth twice.");
            var host = new GameObject("C01SequentialSettlementAudit") { hideFlags = HideFlags.HideAndDontSave }; host.SetActive(false);
            var runner = host.AddComponent<CoreEventRunner>();
            var visit = new LifeCoreVisit(life, definition, runner);
            try
            {
                Check(visit.TryEnter(life.Plan, out string reason), "Settled life could not enter actual C01: " + reason);
                Check(ReferenceEquals(life.Player, runner.RunState.PlayerState), "C01 replaced the settled actual player.");
                var f = new Fixture { role = "D", side = "J", depth = "BASE" };
                for (int guard = 0; guard < 160 && Current(runner).NodeType.Value != CoreNodeTypeIds.Complete; guard++)
                {
                    var n = Current(runner);
                    if (!PerformanceConfirmed(runner)) Check(Confirm(runner, n.NodeId.Value), "Life actual performance failed.");
                    if (n.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Check(runner.SelectResponsibilityBranch(f.role), "Life role failed.");
                    else if (n.NodeType.Value == CoreNodeTypeIds.StyleChoice) Check(runner.SelectStyleOption(true), "Life method failed.");
                    else Check(runner.AdvanceToNextNode(), "Life scene advance failed.");
                }
                Check(visit.CanReturn && visit.TryReturn(out _), "Real completion could not return from C01.");
                Check(!visit.TryReturn(out _) && JsonUtility.ToJson(player) == settled, "Return duplicated settlement or changed actual growth.");
                Check(runner.RunState.MemoryState.FindEventMemoryRecord(EventId).CompletedAtHalfMonthIndex == life.HalfMonthOffset && !runner.RunState.LifeCoreVisitActive,
                    "Completed C01 is not eligible for this same-half-month demo trigger.");
                var flow = JsonUtility.FromJson<DemoCombatContent>(Resources.Load<TextAsset>("Combat/DemoFlow").text);
                var blueprint = OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(flow.blueprintResource).text);
                var rules = CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>(flow.statRulesResource).text);
                Check(flow.triggerEventId == EventId, "Demo trigger is not actual C01.");
                Check(CombatRunSnapshotBuilder.TryCapture(runner.RunState, rules, blueprint, blueprint.MinimumVigorBonus, MemoryCardLibrary.Find, out var snapshot, out reason), "Real settled-player combat projection failed: " + reason);
                var lifeView = host.AddComponent<HalfMonthPlanPlayTest>();
                typeof(HalfMonthPlanPlayTest).GetField("progression", Instance).SetValue(lifeView, life);
                typeof(HalfMonthPlanPlayTest).GetField("lifeRunState", Instance).SetValue(lifeView, runner.RunState);
                typeof(HalfMonthPlanPlayTest).GetField("persistLifeProgress", Instance).SetValue(lifeView, false);
                var demo = host.AddComponent<DemoCombatFlow>();
                demo.Initialize(null, lifeView);
                var update = typeof(DemoCombatFlow).GetMethod("Update", Instance);
                Check(update != null && runner.RunState.CombatProgress == null, "Actual demo trigger fixture was already in combat.");
                update.Invoke(demo, null);
                Check(JsonUtility.ToJson(player) == settled && runner.RunState.CombatProgress != null && demo.EntryNarrationPending,
                    "Actual DemoCombatFlow.Update did not enter its existing one-page narration from completed C01.");
                string combat = Json(runner.RunState);
                update.Invoke(demo, null);
                Check(Json(runner.RunState) == combat, "Actual demo Update duplicated combat entry or C01 effects.");
                Check(RunStateJsonSerializer.TryDeserialize(combat, out RunState reloaded) && Json(reloaded) == combat && reloaded.CombatProgress.TryReplay(out _), "Combat-entry state failed exact replay.");
                Check(!reloaded.TryBeginCombat(RunCombatState.Create(snapshot, life.HalfMonthOffset)), "Duplicate combat trigger accepted.");
                report.settlementCases++; report.combatSnapshots++;
                report.passed.Add("Real activity settlement -> shared actual-player C01 -> actual DemoCombatFlow.Update combat trigger and entry narration. Inactive owned components and memory-only life view: no graphical/persistent-host claim and no debug stat injection in this integration case.");
            }
            finally { UnityEngine.Object.DestroyImmediate(host); }
        }
    }
}
#endif
