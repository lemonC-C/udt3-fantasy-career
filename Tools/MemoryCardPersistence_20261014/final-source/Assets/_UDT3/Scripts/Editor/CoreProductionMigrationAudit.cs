#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // Only detached synthetic histories and a disposable batch product are used.
    // Promotion is performed by the outer guarded runner, never by this audit.
    public static class CoreProductionMigrationAudit
    {
        private const string Data = "Assets/_UDT3/Data/CoreEvents/";
        private const string C01 = "EV_CORE_C01", C02 = "EV_CORE_C02";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC", Rest = "ACT_REST_HOME";
        private static readonly string[] RetiredJobs = { "JOB_INVENTOR" };
        private static readonly List<UnityEngine.Object> Owned = new List<UnityEngine.Object>();
        private static int assertions, automaticCheckpoints;
        private static string firstError;

        [Serializable] private sealed class FixtureRow
        {
            public string name, sourceClass, eventId, beforeNode, afterNode, strategy;
            public int inputVersion, outputVersion, currentJobs, archivedJobs, currentStyles, archivedStyles, migrationReceipts;
            public bool rawMemoryPreserved, unrelatedStatePreserved, idempotent, diskRoundTrip, resumedWithoutReplay, followedCurrentPath;
            public string inputPath, outputPath, status = "PASS";
        }
        [Serializable] private sealed class ProbeRow
        { public string name, reason, status = "PASS"; public bool stateUnchanged; }
#pragma warning disable 0649
        [Serializable] private sealed class RegressionReport
        {
            public string status;
            public int routes, results, saveVersion, candidateReferenceErrors, candidateReferenceGaps;
            public bool c01CandidateRegressionPassed, legacyRegressionPassed;
        }
#pragma warning restore 0649
        [Serializable] private sealed class Report
        {
            public string status = "CORE_PRODUCTION_MIGRATION_PASS";
            public int saveVersion = RunState.CurrentSaveVersion, assertions, migrationFixtures, legacyChainVersions;
            public int negativeProbes, legacyControls, automaticFollowupCheckpoints;
            public bool latestAssetsBound, latest26RoutesPassed, unexpectedErrorsAbsent;
            public List<FixtureRow> fixtures = new List<FixtureRow>();
            public List<ProbeRow> rejectionProbes = new List<ProbeRow>();
            public List<string> legacyControlNames = new List<string>();
            public List<RegistryInputHash> protectedLegacyInputs = new List<RegistryInputHash>();
            public string saveScope = "New detached synthetic Save3-Save17 fixtures only. No Owner save is loaded or written. All audit disk files stay in the explicit fresh external evidence directory, outside production Assets and Owner save directories.";
            public string historyScope = "Raw EventMemory, completed events and old active snapshots are preserved. Obsolete Job/Style source records move verbatim to distinct history arrays, outside current counts and duplicate guards. IDs are never translated between axes/jobs.";
            public string fixtureScope = "C01 legacy choices and C02 Foundation responsibility histories are generated using preserved local Schema1 definitions. C02 Foundation has no completion implementation: completed raw-history cases and intermediate B E/I / C J/P cases are explicitly synthetic, not actual Owner histories or previously implemented completion.";
            public string regressionScope = "The outer guarded runner executes latest 14 C01 and 12 C02 canonical routes plus legacy regressions before actual Asset promotion. This audit reads that external evidence and separately checks promoted references and migration; it never rebuilds legacy Assets. Automatic confirmations and manual audit snapshots retain their separate labels in current-regression evidence.";
            public string limitations = "No implemented C08, C20 or EndingSnapshot migration is claimed. Unknown-event sentinels test preservation only. UI graphical timing, dialogue cursor persistence, life scheduling and Owner-save field inspection are separate W5 checks.";
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(!Application.isPlaying, "Migration audit requires an idle disposable batch Editor.");
            string evidence = EvidenceDirectory();
            string reportPath = Path.Combine(evidence, "core-production-migration-report.json");
            Require(!Directory.Exists(evidence), "Migration evidence must use an entirely new directory.");
            Directory.CreateDirectory(evidence);
            assertions = automaticCheckpoints = 0; firstError = null; Owned.Clear();
            Application.logMessageReceived += Capture;
            try
            {
                Require(RunState.CurrentSaveVersion == 18, "Current save schema must include Save17 frozen multi-stat grants.");
                var report = new Report();
                CoreEventDefinition latestC01 = C01Phase7CandidateBuilder.BuildInMemory(); Owned.Add(latestC01);
                CoreEventDefinition latestC02 = C02Phase7CandidateBuilder.BuildInMemory(); Owned.Add(latestC02);
                CoreEventDefinition oldC01 = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(Data + "C01_Test.asset");
                CoreEventDefinition oldC02 = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(Data + "C02_Test.asset");
                Require(oldC01 != null && oldC02 != null && oldC01.ContentSchemaVersion == 1 && oldC02.ContentSchemaVersion == 1,
                    "Preserved legacy Schema1 controls are required.");
                foreach (string path in new[] { Data + "C01_Test.asset", Data + "C01_Test.asset.meta", Data + "C02_Test.asset", Data + "C02_Test.asset.meta" })
                    report.protectedLegacyInputs.Add(new RegistryInputHash { path = path, sha256 = StableIdRegistryProjectScan.Hash(path) });
                ValidatePromotion(report);
                CoreEventDefinition[] current = { latestC01, latestC02 };

                AuditFixture("EARLY_EMPTY_V14", "LOCAL_LEGACY_EMPTY", Fresh(oldC01), current,
                    CoreContentMigrationStrategy.RestartCleanOpening, 0, 0, 0, 0, evidence, report, false);
                foreach (string branch in new[] { "A", "B" })
                {
                    RunState active = LegacyRun(oldC01, branch, true, false);
                    AuditLegacyControl(active, oldC01, branch + "_ACTIVE", report);
                    AuditFixture("C01_" + branch + "_OLD_METHOD_ACTIVE", "LOCAL_SCHEMA1_RUNTIME_GENERATED", active, current,
                        CoreContentMigrationStrategy.PreserveResponsibilityAtStyle, 1, 0, 0, 1, evidence, report, true);
                    RunState completed = LegacyRun(oldC01, branch, true, true);
                    AuditLegacyControl(completed, oldC01, branch + "_COMPLETED", report);
                    AuditFixture("C01_" + branch + "_OLD_METHOD_COMPLETED", "LOCAL_SCHEMA1_RUNTIME_GENERATED", completed, current,
                        CoreContentMigrationStrategy.PreserveCompletedHistory, 1, 0, 0, 1, evidence, report, false);
                }
                AuditFixture("C01_C_COMPATIBLE_P_ACTIVE", "LOCAL_SCHEMA1_RUNTIME_GENERATED", LegacyRun(oldC01, "C", false, false), current,
                    CoreContentMigrationStrategy.PreserveStyleAtCurrentAction, 1, 0, 1, 0, evidence, report, true);

                foreach (string branch in new[] { "B", "D" })
                {
                    RunState local = LegacyC02(oldC01, oldC02, branch);
                    AuditLegacyControl(local, oldC02, "C02_" + branch + "_FOUNDATION_ACTIVE", report);
                    AuditFixture("C02_" + branch + "_LOCAL_JOB_ACTIVE", "LOCAL_SCHEMA1_FOUNDATION_RUNTIME_GENERATED", local, current,
                        CoreContentMigrationStrategy.RestartCleanOpening, 0, 1, 0, 0, evidence, report, true);
                    RunState completed = Copy(local);
                    SyntheticCompletion(completed, 2);
                    AuditFixture("C02_" + branch + "_LOCAL_JOB_RAW_COMPLETED", "SYNTHETIC_COMPLETION_WITH_LOCAL_FOUNDATION_TUPLE", completed, current,
                        CoreContentMigrationStrategy.PreserveCompletedHistory, 0, 1, 0, 0, evidence, report, false);
                }
                foreach (string branch in new[] { "B", "C" })
                {
                    RunState intermediate = IntermediateC02(oldC01, branch);
                    AuditFixture("C02_" + branch + "_INTERMEDIATE_METHOD_ACTIVE", "SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE", intermediate, current,
                        CoreContentMigrationStrategy.PreserveResponsibilityAtStyle, 1, 0, 0, 1, evidence, report, true);
                    RunState completed = Copy(intermediate); SyntheticCompletion(completed, 2);
                    AuditFixture("C02_" + branch + "_INTERMEDIATE_METHOD_COMPLETED", "SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE", completed, current,
                        CoreContentMigrationStrategy.PreserveCompletedHistory, 1, 0, 0, 1, evidence, report, false);
                }
                foreach (string branch in new[] { "A", "D" })
                {
                    RunState matching = CurrentRun(latestC02, branch, branch == "A", false);
                    AuditFixture("C02_" + branch + "_CURRENT_TUPLE_V14", "SYNTHETIC_V14_CURRENT_LOOKING_TUPLE_NO_RECEIPT", matching, current,
                        CoreContentMigrationStrategy.PreserveStyleAtCurrentAction, 1, 0, 1, 0, evidence, report, true);
                }
                RunState exact = CurrentRun(latestC02, "A", true, true);
                AuditExactCurrent(exact, current, latestC02, evidence, report);
                AuditUnknown(false, current, evidence, report);
                AuditUnknown(true, current, evidence, report);
                AuditLegacyChain(current, oldC01, evidence, report);
                AuditRejections(current, oldC01, latestC01, latestC02, report);
                foreach (RegistryInputHash hash in report.protectedLegacyInputs)
                    Require(StableIdRegistryProjectScan.Hash(hash.path) == hash.sha256, "Read-only migration checks modified a preserved input: " + hash.path);
                Require(firstError == null, "Unexpected Unity Error/Exception/Assert before current regression: " + firstError);
                VerifyExternalRegression(report);
                Require(firstError == null, "Unexpected Unity Error/Exception/Assert: " + firstError);
                report.assertions = assertions; report.migrationFixtures = report.fixtures.Count;
                report.negativeProbes = report.rejectionProbes.Count; report.legacyControls = report.legacyControlNames.Count;
                report.automaticFollowupCheckpoints = automaticCheckpoints; report.unexpectedErrorsAbsent = true;
                File.WriteAllText(reportPath, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(evidence, "CORE-PRODUCTION-MIGRATION-REPORT.md"), Markdown(report), new UTF8Encoding(false));
                Debug.Log("[UDT3] CORE PRODUCTION MIGRATION AUDIT PASS | Fixtures:" + report.migrationFixtures +
                    " | LegacyVersions:" + report.legacyChainVersions + " | NegativeProbes:" + report.negativeProbes +
                    " | LegacyControls:" + report.legacyControls + " | Assertions:" + assertions +
                    " | RawHistory:PRESERVED | Idempotence:PASS | DiskRoundTrip:PASS | LatestRoutes:26/26 | SaveVersion:18 | Errors:0");
            }
            catch (Exception exception)
            { Debug.LogError("[UDT3] CORE PRODUCTION MIGRATION AUDIT FAIL | " + exception.Message); throw; }
            finally
            {
                Application.logMessageReceived -= Capture;
                for (int i = Owned.Count - 1; i >= 0; i--) if (Owned[i] != null) UnityEngine.Object.DestroyImmediate(Owned[i]);
                Owned.Clear();
            }
        }

        private static void ValidatePromotion(Report report)
        {
            CoreEventDefinition a = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(Data + "C01_Phase7.asset");
            CoreEventDefinition b = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(Data + "C02_Phase7.asset");
            CoreEventCatalog catalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(Data + "CoreEventCatalog_Test.asset");
            Require(a != null && b != null && catalog != null && a.ContentSchemaVersion == 2 && b.ContentSchemaVersion == 2 &&
                a.ContentVersion == 2 && b.ContentVersion == 2 && a.Nodes.Count == 31 && b.Nodes.Count == 41,
                "Current assets were not promoted from the accepted candidate scope.");
            Require(catalog.CoreEvents.Count == 2 && catalog.DefaultEventId.Value == C01 && catalog.FindDefaultEvent() == a &&
                catalog.FindEvent(C01) == a && catalog.FindEvent(C02) == b &&
                catalog.RetiredJobIds != null && catalog.RetiredJobIds.Select(id => id.Value).SequenceEqual(RetiredJobs),
                "Promoted Catalog resolution or exact retired-job policy differs.");
            foreach (var pair in new[] { new { definition = a, ledger = C01Phase7CandidateBuilder.Root + "canon-source-ledger.json" },
                new { definition = b, ledger = C02Phase7CandidateBuilder.Root + "canon-source-ledger.json" } })
            {
                var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(pair.ledger));
                var findings = CoreCandidateReferenceValidation.Validate(pair.definition, ledger);
                Require(!findings.Any(item => item.severity == "ERROR" || item.severity == "GAP"),
                    "Promoted current references are not source-approved and typed.");
            }
            string scenePath = "Assets/_UDT3/Scenes/CorePhase7PlayTest.unity";
            var playCatalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(CoreProductionImport.PlayCatalogPath);
            Require(playCatalog != null && playCatalog.FindDefaultEvent() == a && playCatalog.FindEvent(C02) == b &&
                File.Exists(scenePath) && File.ReadAllText(scenePath).Contains(AssetDatabase.AssetPathToGUID(CoreProductionImport.PlayCatalogPath)),
                "Dedicated current play-test scene does not bind the current Catalog.");
            report.latestAssetsBound = true;
        }

        private static void AuditFixture(string name, string sourceClass, RunState source, CoreEventDefinition[] definitions,
            CoreContentMigrationStrategy expected, int jobs, int archivedJobs, int styles, int archivedStyles,
            string evidence, Report report, bool followCurrent)
        {
            string legacy = LegacyJson(source, 14);
            Require(!legacy.Contains("\"coreMigrationReceipts\"") && !legacy.Contains("\"historicalSelections\"") &&
                !legacy.Contains("\"historicalObservations\""), "A genuine v14-shaped fixture contains Save15 fields.");
            RunState state = JsonUtility.FromJson<RunState>(legacy);
            string eventId = state.CurrentEventId.Value, oldNode = state.CurrentNodeId.Value;
            string memory = JsonUtility.ToJson(state.MemoryState), completed = JsonUtility.ToJson(state.EventStates);
            string unrelated = Unrelated(state), oldActive = JsonUtility.ToJson(state.ActiveCoreEventState);
            var rawJobs = state.JobEvidenceState.PrimarySelections.Where(item => item.EventId.Value == eventId).Select(item => JsonUtility.ToJson(item)).ToList();
            var rawStyles = state.StyleState.Observations.Where(item => item.EventId.Value == eventId).Select(item => JsonUtility.ToJson(item)).ToList();
            Require(state.SaveVersion == 14 && state.TryUpgradeLegacyVersion() && state.SaveVersion == RunState.CurrentSaveVersion,
                name + ": structural Save14 upgrade failed.");
            Require(Unrelated(state) == unrelated && JsonUtility.ToJson(state.MemoryState) == memory && JsonUtility.ToJson(state.EventStates) == completed,
                name + ": structural upgrade changed unrelated/raw completed data.");
            Require(CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason), name + ": " + reason);
            CoreContentMigrationReceipt receipt = state.FindCoreMigrationReceipt(eventId, 2);
            Require(receipt != null && receipt.Strategy == expected && receipt.PreviousNodeId.Value == oldNode &&
                JsonUtility.ToJson(receipt.PreviousActiveCoreState) == oldActive, name + ": original active snapshot or disposition was not preserved.");
            Require(Unrelated(state) == unrelated && JsonUtility.ToJson(state.MemoryState) == memory && JsonUtility.ToJson(state.EventStates) == completed,
                name + ": semantic migration changed life/NPC/player/calendar/raw memory/completion.");
            Require(CountJobs(state, eventId) == jobs && CountArchivedJobs(state, eventId) == archivedJobs &&
                CountStyles(state, eventId) == styles && CountArchivedStyles(state, eventId) == archivedStyles,
                name + ": current vs archived evidence counts differ.");
            foreach (string raw in rawJobs) Require(AllJobs(state, eventId).Contains(raw), name + ": a job source receipt was rewritten or lost.");
            foreach (string raw in rawStyles) Require(AllStyles(state, eventId).Contains(raw), name + ": a style source receipt was rewritten or lost.");
            AssertStyleCounts(state);
            var row = new FixtureRow { name = name, sourceClass = sourceClass, eventId = eventId, beforeNode = oldNode,
                afterNode = state.CurrentNodeId.Value, strategy = receipt.Strategy.ToString(), inputVersion = 14, outputVersion = RunState.CurrentSaveVersion,
                currentJobs = jobs, archivedJobs = archivedJobs, currentStyles = styles, archivedStyles = archivedStyles,
                migrationReceipts = state.CoreMigrationReceipts.Count, rawMemoryPreserved = true, unrelatedStatePreserved = true };
            PersistFixture(row, legacy, state, definitions, evidence);
            CoreEventDefinition definition = definitions.Single(item => item.EventId.Value == eventId);
            AssertMigratedPosition(state, definition, expected);
            AssertResumeReadOnly(state, definition, row);
            if (followCurrent) { FollowCurrent(state, definition, evidence, name); row.followedCurrentPath = true; }
            report.fixtures.Add(row);
        }

        private static void AssertMigratedPosition(RunState state, CoreEventDefinition definition, CoreContentMigrationStrategy expected)
        {
            var active = state.ActiveCoreEventState;
            if (expected == CoreContentMigrationStrategy.PreserveCompletedHistory)
                Require(definition.FindNode(state.CurrentNodeId.Value).NodeType.Value == CoreNodeTypeIds.Complete &&
                    state.EventStates.IsCompleted(definition.EventId.Value), "Completed history was reopened.");
            else
            {
                Require(active.StatDepthReached.Value == "NONE" && active.StatIdUsed.Value == "" && active.ResultNodeId.Value == "",
                    "Old staging depth/result survived an active content rewind.");
                if (expected == CoreContentMigrationStrategy.RestartCleanOpening)
                    Require(state.CurrentNodeId.Value == definition.OpeningNodeId.Value && active.ChosenResponsibilityId.Value == "" &&
                        active.PrimaryJobId.Value == "" && active.ChosenStyleChoiceId.Value == "", "Changed-job event did not restart cleanly.");
                if (expected == CoreContentMigrationStrategy.PreserveResponsibilityAtStyle)
                    Require(definition.FindNode(state.CurrentNodeId.Value).NodeType.Value == CoreNodeTypeIds.StyleChoice &&
                        active.ChosenStyleChoiceId.Value == "" && active.StyleAxis.Value == "" && active.StyleSide.Value == "",
                        "Compatible responsibility did not rewind to a clean current Style anchor.");
                if (expected == CoreContentMigrationStrategy.PreserveStyleAtCurrentAction)
                {
                    StyleChoiceOption option = definition.StyleChoiceSets.SelectMany(set => new[] { set.OptionLeft, set.OptionRight })
                        .Single(item => item != null && item.ChoiceId.Value == active.ChosenStyleChoiceId.Value);
                    Require(state.CurrentNodeId.Value == option.NextNodeId.Value, "Compatible style skipped the current authored action.");
                }
            }
        }

        private static void PersistFixture(FixtureRow row, string input, RunState state, CoreEventDefinition[] definitions, string evidence)
        {
            string folder = Path.Combine(evidence, "fixtures"); Directory.CreateDirectory(folder);
            row.inputPath = Path.Combine(folder, row.name + ".before.json");
            row.outputPath = Path.Combine(folder, row.name + ".after.json");
            Require(!File.Exists(row.inputPath) && !File.Exists(row.outputPath), "Existing fixture evidence would be overwritten.");
            File.WriteAllText(row.inputPath, input, new UTF8Encoding(false));
            string bytes = Json(state);
            Require(CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason) && Json(state) == bytes,
                row.name + ": second reconcile is not a no-op: " + reason);
            Require(state.TryUpgradeLegacyVersion() && Json(state) == bytes, row.name + ": second structural upgrade changed current data.");
            row.idempotent = true;
            Require(RunStateFileStore.TrySave(state, row.outputPath, out long written) && written > 0, "Migration fixture disk write failed.");
            string disk = File.ReadAllText(row.outputPath);
            Require(RunStateFileStore.TryLoad(row.outputPath, out RunState loaded, out long read) && read == written && Json(loaded) == bytes &&
                File.ReadAllText(row.outputPath) == disk, row.name + ": load modified bytes or state.");
            Require(CoreHistoryMigration.TryReconcile(loaded, definitions, RetiredJobs, out reason) && Json(loaded) == bytes,
                row.name + ": disk-loaded semantic migration was not idempotent: " + reason);
            string second = Path.Combine(folder, row.name + ".roundtrip.json");
            Require(!File.Exists(second) && RunStateFileStore.TrySave(loaded, second, out _) && File.ReadAllText(second) == disk,
                row.name + ": save/load/save is not deterministic.");
            row.diskRoundTrip = true;
        }

        private static void AssertResumeReadOnly(RunState state, CoreEventDefinition definition, FixtureRow row)
        {
            string before = Json(state); int checkpoints = automaticCheckpoints;
            CoreEventRunner runner = Runner(definition);
            Require(runner.TryInitializeOwnedSession(definition, state, true, (saved, checkpointReason) => { automaticCheckpoints++; return true; }, out string reason),
                row.name + ": current read-only resume failed: " + reason);
            Require(Json(state) == before && automaticCheckpoints == checkpoints,
                row.name + ": binding re-executed node operations or wrote a checkpoint.");
            row.resumedWithoutReplay = true;
        }

        private static void FollowCurrent(RunState state, CoreEventDefinition definition, string evidence, string name)
        {
            RunState detached = Copy(state); string player = JsonUtility.ToJson(detached.PlayerState);
            var oldArchives = AllArchives(detached); string eventId = definition.EventId.Value;
            int previousJobs = CountJobs(detached, eventId), previousStyles = CountStyles(detached, eventId);
            CoreEventRunner runner = Runner(definition);
            string flowPath = Path.Combine(evidence, "fixtures", name + ".followup-automatic.json");
            Require(!File.Exists(flowPath), "Existing followup checkpoint must be preserved.");
            Require(runner.TryInitializeOwnedSession(definition, detached, true, (saved, checkpointReason) =>
            {
                Require(ReferenceEquals(saved, detached), "Checkpoint lost caller-owned migrated state.");
                automaticCheckpoints++;
                return RunStateFileStore.TrySave(saved, flowPath, out _);
            }, out string message), "Migrated followup could not resume: " + message);
            for (int step = 0; step < 100 && Current(runner).NodeType.Value != CoreNodeTypeIds.Complete; step++)
            {
                CoreNode node = Current(runner);
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Require(runner.SelectResponsibilityBranch("A"), "Current responsibility after restart failed.");
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) Require(runner.SelectStyleOption(true), "Archived style still blocks current Method selection.");
                else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value)) Require(runner.ContinueCurrentStatGate(), "Current optional-stat skip failed.");
                else Require(runner.AdvanceToNextNode(), "Current migrated route failed at " + node.NodeId.Value);
            }
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete && detached.EventStates.IsCompleted(eventId) &&
                detached.MemoryState.EventMemoryRecords.Count(item => item.EventId.Value == eventId) == 1 &&
                CountJobs(detached, eventId) == 1 && CountStyles(detached, eventId) == 1,
                "Migrated followup did not finish with exactly one current Job/Style/Memory/completion.");
            Require(JsonUtility.ToJson(detached.PlayerState) == player && AllArchives(detached) == oldArchives,
                "Current followup rewrote archived evidence or resources.");
            Require(previousJobs <= 1 && previousStyles <= 1, "Followup started with duplicate current evidence.");
            string completed = Json(detached);
            runner.DebugReapplyCurrentNodeOperations();
            Require(Json(detached) == completed, "Completed replay changed migrated history.");
            CoreCompletionPayloadData payload = definition.FindCompletionPayload(detached.ActiveCoreEventState.ResultNodeId.Value);
            Require(payload != null && !runner.TryCommitCurrentEventCompletion(payload.ResultStateId, payload.StatVariantId,
                payload.NotableMemoryTagIds, payload.StoryRevealIds, payload.NpcMemoryOperationId, payload.NpcMemoryNpcId, payload.NpcMemoryTagId, out _) && Json(detached) == completed,
                "Duplicate completion changed migrated history.");
        }

        private static void AuditExactCurrent(RunState source, CoreEventDefinition[] definitions, CoreEventDefinition definition, string evidence, Report report)
        {
            RunState state = Copy(source); string before = Json(state);
            Require(CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason) && Json(state) == before,
                "An exact fresh-current receipt was rewound: " + reason);
            var row = new FixtureRow { name = "EXACT_CURRENT_SAVE16_POSITION", sourceClass = "CURRENT_RUNTIME_GENERATED",
                eventId = state.CurrentEventId.Value, inputVersion = RunState.CurrentSaveVersion, outputVersion = RunState.CurrentSaveVersion,
                beforeNode = state.CurrentNodeId.Value, afterNode = state.CurrentNodeId.Value,
                strategy = state.FindCoreMigrationReceipt(state.CurrentEventId.Value, 2).Strategy.ToString(),
                currentJobs = 1, currentStyles = 1, migrationReceipts = state.CoreMigrationReceipts.Count,
                rawMemoryPreserved = true, unrelatedStatePreserved = true };
            PersistFixture(row, before, state, definitions, evidence);
            AssertResumeReadOnly(state, definition, row); report.fixtures.Add(row);
        }

        private static void AuditUnknown(bool retired, CoreEventDefinition[] definitions, string evidence, Report report)
        {
            // Technical opaque sentinel values are not registered as game content.
            const string unknown = "AUDIT_UNIMPLEMENTED_EVENT_SENTINEL";
            RunState state = RunState.CreateDebugInitialState(unknown, "AUDIT_UNIMPLEMENTED_NODE_SENTINEL");
            AddJob(state, "AUDIT_OP_JOB", unknown, "AUDIT_RESP", retired ? "JOB_INVENTOR" : "JOB_BARD");
            AddStyle(state, "AUDIT_OP_STYLE", unknown, "AUDIT_STYLE", "AXIS_TF", "STYLE_T");
            state.ActiveCoreEventState.RecordResponsibility(new StableId("AUDIT_RESP"));
            state.ActiveCoreEventState.RecordPrimaryJob(new StableId(retired ? "JOB_INVENTOR" : "JOB_BARD"));
            state.ActiveCoreEventState.RecordStyle(new StableId("AUDIT_STYLE"), new StableId("AXIS_TF"), new StableId("STYLE_T"));
            string input = LegacyJson(state, 14); state = JsonUtility.FromJson<RunState>(input);
            Require(state.TryUpgradeLegacyVersion(), "Unknown raw history did not structurally upgrade.");
            string before = Json(state), memory = JsonUtility.ToJson(state.MemoryState), active = JsonUtility.ToJson(state.ActiveCoreEventState);
            Require(CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason), "Unknown-history reconcile failed: " + reason);
            Require(state.CurrentNodeId.Value == "AUDIT_UNIMPLEMENTED_NODE_SENTINEL" && JsonUtility.ToJson(state.ActiveCoreEventState) == active &&
                JsonUtility.ToJson(state.MemoryState) == memory && state.CoreMigrationReceipts.Count == 0 && CountStyles(state, unknown) == 1 &&
                CountJobs(state, unknown) == (retired ? 0 : 1) && CountArchivedJobs(state, unknown) == (retired ? 1 : 0),
                "Unknown-event raw meaning was inferred or retired Inventor was counted.");
            if (!retired) Require(Json(state) == before, "An unknown non-retired event was changed.");
            else Require(state.JobEvidenceState.GetSelectedCount("JOB_INVENTOR") == 0 &&
                state.JobEvidenceState.HistoricalSelections.Single().JobId.Value == "JOB_INVENTOR" &&
                state.JobEvidenceState.GetSelectedCount("JOB_ALCHEMIST") == 0, "Retired Inventor was translated instead of archived.");
            var row = new FixtureRow { name = retired ? "GLOBAL_RETIRED_INVENTOR_RAW" : "UNKNOWN_EVENT_RAW_PRESERVED",
                sourceClass = "SYNTHETIC_OPAQUE_UNIMPLEMENTED_EVENT_SENTINEL", eventId = unknown, inputVersion = 14, outputVersion = RunState.CurrentSaveVersion,
                beforeNode = state.CurrentNodeId.Value, afterNode = state.CurrentNodeId.Value, strategy = "UNKNOWN_EVENT_NOT_INTERPRETED",
                currentJobs = retired ? 0 : 1, archivedJobs = retired ? 1 : 0, currentStyles = 1,
                rawMemoryPreserved = true, unrelatedStatePreserved = true };
            PersistFixture(row, input, state, definitions, evidence); report.fixtures.Add(row);
        }

        private static void AuditLegacyChain(CoreEventDefinition[] definitions, CoreEventDefinition oldC01, string evidence, Report report)
        {
            for (int version = 3; version <= 13; version++)
            {
                RunState source = version == 3 ? RunState.CreateDebugInitialState(C01, oldC01.OpeningNodeId.Value) : Fresh(oldC01);
                string json = LegacyJson(source, version);
                RunState state = JsonUtility.FromJson<RunState>(json);
                string player = JsonUtility.ToJson(state.PlayerState), memory = JsonUtility.ToJson(state.MemoryState);
                string relations = JsonUtility.ToJson(state.RelationStates), events = JsonUtility.ToJson(state.EventStates);
                int offset = state.HalfMonthIndex, seed = state.RunSeed;
                Require(state.TryUpgradeLegacyVersion() && state.SaveVersion == RunState.CurrentSaveVersion,
                    "Existing structural migration chain rejected genuine legacy version " + version);
                Require(JsonUtility.ToJson(state.PlayerState) == player && JsonUtility.ToJson(state.MemoryState) == memory &&
                    JsonUtility.ToJson(state.RelationStates) == relations && JsonUtility.ToJson(state.EventStates) == events &&
                    state.RunSeed == seed && state.HalfMonthIndex == offset, "Legacy chain changed existing player/Core/NPC/seed/date.");
                Require(CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason), "Legacy content reconcile failed: " + reason);
                var row = new FixtureRow { name = "STRUCTURAL_LEGACY_V" + version, sourceClass = "SYNTHETIC_GENUINE_OLD_FIELD_SET",
                    eventId = C01, inputVersion = version, outputVersion = RunState.CurrentSaveVersion, beforeNode = source.CurrentNodeId.Value,
                    afterNode = state.CurrentNodeId.Value, strategy = state.FindCoreMigrationReceipt(C01, 2).Strategy.ToString(),
                    migrationReceipts = state.CoreMigrationReceipts.Count, rawMemoryPreserved = true, unrelatedStatePreserved = true };
                PersistFixture(row, json, state, definitions, evidence); report.fixtures.Add(row); report.legacyChainVersions++;
            }
        }

        private static void AuditRejections(CoreEventDefinition[] definitions, CoreEventDefinition oldC01,
            CoreEventDefinition latestC01, CoreEventDefinition latestC02, Report report)
        {
            RunState valid = Fresh(oldC01);
            Require(CoreHistoryMigration.TryReconcile(valid, definitions, RetiredJobs, out _), "Negative fixture baseline failed.");
            Reject("NULL_DEFINITIONS", Copy(valid), null, report);
            Reject("NULL_DEFINITION_ENTRY", Copy(valid), new CoreEventDefinition[] { latestC01, null }, report);
            Reject("DUPLICATE_CURRENT_EVENT", Copy(valid), new[] { latestC01, latestC01 }, report);
            var unsupported = CloneDefinition(latestC01);
            SetField(unsupported, "contentSchemaVersion", 3);
            Reject("UNSUPPORTED_SCHEMA", Copy(valid), new[] { unsupported }, report);
            RunState inconsistent = LegacyRun(oldC01, "A", true, false);
            inconsistent.ActiveCoreEventState.RecordPrimaryJob(new StableId("JOB_GUARDIAN"));
            Require(inconsistent.TryUpgradeLegacyVersion(), "Mismatched staging fixture structural envelope failed.");
            Reject("ACTIVE_JOB_RECEIPT_MISMATCH", inconsistent, definitions, report);
            RunState missingStyle = LegacyRun(oldC01, "A", true, false);
            SetField(missingStyle, "styleState", StyleState.CreateEmpty());
            Reject("ACTIVE_STYLE_WITHOUT_RECEIPT", missingStyle, definitions, report);
            RunState pair = Fresh(oldC01); Require(pair.EventStates.TryMarkCompleted(new StableId(C01), out _), "Completion pair fixture failed.");
            Reject("COMPLETION_WITHOUT_RAW_MEMORY", pair, definitions, report);
            var noAnchor = CloneDefinition(latestC01);
            CoreNode anchor = noAnchor.FindNode("N_C01_A_STYLE"); Require(anchor != null, "Missing source anchor.");
            SetField(anchor, "nodeType", new StableId(CoreNodeTypeIds.Scene));
            RunState needingStyle = LegacyRun(oldC01, "A", true, false);
            Reject("NO_UNIQUE_CURRENT_STYLE_ANCHOR", needingStyle, new[] { noAnchor, latestC02 }, report);
            RunState raw14 = JsonUtility.FromJson<RunState>(LegacyJson(Fresh(oldC01), 14));
            Reject("STRUCTURAL_UPGRADE_REQUIRED_FIRST", raw14, definitions, report);
            RunState forged = Copy(valid);
            AddJob(forged, "OP_C01_A_ADD_JOB", C01, "CHO_C01_RESP_A", "JOB_ARTISAN");
            AddStyle(forged, "OP_C01_A_STYLE_J", C01, "CHO_C01_A_STYLE_J", "AXIS_JP", "STYLE_J");
            Reject("CURRENT_RECEIPT_WITH_INCOMPATIBLE_OBSERVATION", forged, definitions, report);
            RunState duplicate = LegacyRun(oldC01, "A", true, false);
            var duplicateJobs = new List<JobSelectionEvidenceRecord>(duplicate.JobEvidenceState.PrimarySelections);
            duplicateJobs.Add(duplicateJobs[0]); SetField(duplicate.JobEvidenceState, "primarySelections", duplicateJobs);
            Reject("DUPLICATE_CURRENT_RAW_RECEIPT", duplicate, definitions, report);
            RunState invalidPlayer = JsonUtility.FromJson<RunState>(LegacyJson(LegacyRun(oldC01, "A", true, false), 14));
            SetField(invalidPlayer.PlayerState, "playerName", "");
            Require(invalidPlayer.TryUpgradeLegacyVersion(), "Invalid-name old-meaning fixture failed structural preparation.");
            Reject("INVALID_PLAYER_BEFORE_OLD_MEANING_MIGRATION", invalidPlayer, definitions, report);
            RunState stampedStyle = CurrentRun(latestC01, "A", true, false);
            stampedStyle.ActiveCoreEventState.RecordStyle(new StableId("CHO_C01_A_STYLE_N"), new StableId("AXIS_SN"), new StableId("STYLE_N"));
            Reject("STAMPED_ACTIVE_STYLE_RECEIPT_MISMATCH", stampedStyle, definitions, report);
            RunState stampedResponsibility = CurrentRun(latestC01, "A", true, false);
            stampedResponsibility.ActiveCoreEventState.RecordResponsibility(new StableId("CHO_C01_RESP_B"));
            Reject("STAMPED_ACTIVE_RESPONSIBILITY_RECEIPT_MISMATCH", stampedResponsibility, definitions, report);
            RunState stampedCounts = CurrentRun(latestC01, "A", true, false);
            StyleCountEntry currentS = stampedCounts.StyleState.Counts.Single(item => item.StyleSide.Value == "STYLE_S");
            SetField(currentS, "count", currentS.Count + 1);
            Reject("STAMPED_STYLE_AGGREGATE_DIVERGENCE", stampedCounts, definitions, report);
            RunState smuggled = Copy(valid);
            SetField(smuggled, "saveVersion", 14);
            string bytes = Json(smuggled);
            Require(!smuggled.TryUpgradeLegacyVersion() && Json(smuggled) == bytes, "Older version accepted Save15 migration receipt payload.");
            report.rejectionProbes.Add(new ProbeRow { name = "OLD_VERSION_SAVE15_RECEIPT_SMUGGLING", stateUnchanged = true, reason = "Older envelope rejects nonempty new receipt/archive payload." });
        }

        private static void Reject(string name, RunState state, IEnumerable<CoreEventDefinition> definitions, Report report)
        {
            string before = Json(state);
            Require(!CoreHistoryMigration.TryReconcile(state, definitions, RetiredJobs, out string reason) && !string.IsNullOrEmpty(reason) &&
                Json(state) == before, name + ": rejection failed or partially changed archive/node/count/receipt state.");
            report.rejectionProbes.Add(new ProbeRow { name = name, stateUnchanged = true, reason = reason });
        }

        private static void AuditLegacyControl(RunState source, CoreEventDefinition definition, string name, Report report)
        {
            RunState state = Copy(source); string before = Json(state);
            Require(CoreHistoryMigration.TryReconcile(state, new[] { definition }, RetiredJobs, out _) && Json(state) == before,
                "Schema1-only control performed current-canon migration.");
            CoreEventRunner runner = Runner(definition);
            Require(runner.TryInitializeOwnedSession(definition, state, true, (saved, checkpointReason) => true, out string message) && Json(state) == before,
                "Legacy definition resume changed its matching history: " + message);
            report.legacyControlNames.Add(name);
        }

        private static RunState Fresh(CoreEventDefinition definition)
        {
            PlayerState player = PlayerState.CreateLifeInitialState(237);
            Require(player.SetPlayerName("검수 원정대"), "Fixture player name failed.");
            var life = new HalfMonthXpProgression(new LifeCalendar(3, 5, 4), player,
                id => id == Training || id == Rest,
                id => id == Training ? new ActivityGrowthInput(id, "STAT_STAMINA", 8) : new ActivityGrowthInput(id, "", 0),
                StatXpOverflowPolicy.RequireDecision);
            for (int plan = 0; plan < 2; plan++)
            {
                for (int slot = 0; slot < 4; slot++) Require(life.Plan.TrySetSlot(slot, slot == 0 ? Training : Rest, out _), "Life fixture draft failed.");
                Require(life.TryConfirmPlan(out _), "Life fixture confirm failed.");
                for (int slot = 0; slot < 4; slot++) Require(life.TryApplySlot(life.Plan, slot, out _, out _), "Life fixture activity failed.");
                Require(life.TryStartNextPlan(life.Plan, out _), "Life fixture calendar failed.");
            }
            RunState state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value, player);
            state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            SetField(state, "runId", "Synthetic_CoreMigration_QA"); SetField(state, "runSeed", 1729006);
            SetField(player, "birthday", "08-17");
            SetField(player, "inventoryIds", new List<StableId> { new StableId("BOOK_KNOWLEDGE_PRIMER") });
            state.RelationStates.GetOrCreate("NPC_COACHMAN").SetStageForDebug(1);
            state.MemoryState.SetNpcMemoryTag(new StableId("NPC_COACHMAN"), new StableId("AUDIT_UNRELATED_NPC_MEMORY_SENTINEL"), true, out _);
            Require(state.TryUpgradeLegacyVersion(), "New life fixture envelope is invalid.");
            return state;
        }

        private static RunState LegacyRun(CoreEventDefinition definition, string branch, bool left, bool complete)
        {
            RunState state = Fresh(definition); CoreEventRunner runner = Runner(definition);
            Require(runner.TryInitializeOwnedSession(definition, state, false, (saved, checkpointReason) => true, out string message), "Legacy new session failed: " + message);
            AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice);
            Require(runner.SelectResponsibilityBranch(branch), "Legacy responsibility failed.");
            AdvanceUntil(runner, CoreNodeTypeIds.StyleChoice);
            Require(runner.SelectStyleOption(left), "Legacy style failed.");
            if (complete) CompleteSkippingStats(runner);
            return state;
        }

        private static RunState LegacyC02(CoreEventDefinition oldC01, CoreEventDefinition oldC02, string branch)
        {
            RunState state = LegacyRun(oldC01, "A", true, true);
            state.BeginCoreEvent(C02, oldC02.OpeningNodeId.Value);
            CoreEventRunner runner = Runner(oldC02);
            Require(runner.TryInitializeOwnedSession(oldC02, state, false, (saved, checkpointReason) => true, out string message), "Local Foundation entry failed: " + message);
            AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice);
            Require(runner.SelectResponsibilityBranch(branch), "Local Foundation responsibility failed.");
            AdvanceUntil(runner, CoreNodeTypeIds.StyleChoice); return state;
        }

        private static RunState IntermediateC02(CoreEventDefinition oldC01, string branch)
        {
            RunState state = LegacyRun(oldC01, "A", true, true);
            state.BeginCoreEvent(C02, "N_C02_" + branch + "_STYLE");
            string job = branch == "B" ? "JOB_LEADER" : "JOB_TRADER";
            string op = branch == "B" ? "OP_C02_B_ADD_JOB_LEADER" : "OP_C02_C_ADD_JOB";
            string side = branch == "B" ? "E" : "J", axis = branch == "B" ? "AXIS_EI" : "AXIS_JP";
            AddJob(state, op, C02, "CHO_C02_RESP_" + branch, job);
            AddStyle(state, "OP_C02_" + branch + "_STYLE_" + side, C02, "CHO_C02_" + branch + "_STYLE_" + side, axis, "STYLE_" + side);
            state.ActiveCoreEventState.RecordResponsibility(new StableId("CHO_C02_RESP_" + branch));
            state.ActiveCoreEventState.RecordPrimaryJob(new StableId(job));
            state.ActiveCoreEventState.RecordStyle(new StableId("CHO_C02_" + branch + "_STYLE_" + side), new StableId(axis), new StableId("STYLE_" + side));
            state.ActiveCoreEventState.RecordStatDepth(new StableId("BASIC"), new StableId("STAT_KNOWLEDGE"));
            state.ActiveCoreEventState.RecordResultNode(new StableId("N_C02_" + branch + "_RESULT"));
            return state;
        }

        private static RunState CurrentRun(CoreEventDefinition definition, string branch, bool left, bool takeBasic)
        {
            RunState state = Fresh(definition);
            Require(state.PlayerState.SetStatValueForDebug("STAT_CRAFT", 28), "Current stat fixture failed.");
            CoreEventRunner runner = Runner(definition);
            Require(runner.TryInitializeOwnedSession(definition, state, false, (saved, checkpointReason) => true, out string message), "Current session failed: " + message);
            AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice); Require(runner.SelectResponsibilityBranch(branch), "Current responsibility failed.");
            AdvanceUntil(runner, CoreNodeTypeIds.StyleChoice); Require(runner.SelectStyleOption(left), "Current style failed.");
            if (takeBasic)
            {
                for (int step = 0; step < 30 && !CoreNodeTypeIds.RequiresStatResolution(Current(runner).NodeType.Value); step++)
                    Require(runner.AdvanceToNextNode(), "Current exact fixture gate navigation failed.");
                Require(runner.TakeCurrentStatGateOption(), "Current exact fixture Basic failed.");
            }
            return state;
        }

        private static void SyntheticCompletion(RunState state, int order)
        {
            var active = state.ActiveCoreEventState;
            var record = new EventMemoryRecord(state.CurrentEventId, order, active.ChosenResponsibilityId, active.PrimaryJobId,
                active.ChosenStyleChoiceId, active.StyleAxis, active.StyleSide, active.StatDepthReached, active.StatIdUsed,
                new StableId(""), new StableId("AUDIT_RAW_RESULT_SENTINEL"), Array.Empty<StableId>(), Array.Empty<StableId>(), state.HalfMonthIndex);
            Require(state.MemoryState.TryAddEventMemoryRecord(record, out _) && state.EventStates.TryMarkCompleted(state.CurrentEventId, out _),
                "Synthetic completed raw-history fixture failed.");
            state.MemoryState.SetGlobalTag(new StableId("MEM_C02_NAMED_ZONE_COMPLETED"), true, out _);
            state.SetCurrentNodeId("N_C02_COMPLETE_99");
        }

        private static string LegacyJson(RunState state, int version)
        {
            string json = Json(state);
            foreach (string field in new[] { "coreMigrationReceipts", "historicalSelections", "historicalObservations", "hasCalendarPlacements", "calendarPlacements" }) json = Without(json, field);
            json = json.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":" + version);
            if (version <= 13) json = LegacyPurchaseFixture.Strip(json);
            if (version < 12) json = Without(json, "visitPrelude");
            if (version < 11) json = Without(json, "visitAbsences");
            if (version <= 8) json = Without(json, "routineDialogue");
            if (version == 9)
            {
                RunState saved = JsonUtility.FromJson<RunState>(json);
                SetField(saved.RoutineDialogue, "schemaVersion", 1); json = Json(saved);
                foreach (string field in new[] { "coreMigrationReceipts", "historicalSelections", "historicalObservations", "hasCalendarPlacements", "calendarPlacements" }) json = Without(json, field);
                json = LegacyPurchaseFixture.Strip(json);
            }
            if (version <= 6) json = Without(json, "activityHistory");
            if (version <= 7) json = Without(json, "previousPlanActivityIds");
            if (version == 4)
                foreach (string field in new[] { "resourceMode", "resources", "resourceInputs", "resourceStart", "hasResources" }) json = Without(json, field);
            if (version == 3)
                foreach (string field in new[] { "hasLifeProgress", "lifeProgress", "lifeCoreVisitActive" }) json = Without(json, field);
            return json;
        }

        // Compact JsonUtility payloads only; names are exact known schema fields.
        private static string Without(string json, string name)
        {
            string token = "\"" + name + "\":"; int search = 0;
            while (true)
            {
                int start = json.IndexOf(token, search, StringComparison.Ordinal); if (start < 0) return json;
                if (start > 0 && json[start - 1] != ',' && json[start - 1] != '{') { search = start + token.Length; continue; }
                int end = start + token.Length, depth = 0; bool quoted = false, escaped = false;
                for (; end < json.Length; end++)
                {
                    char ch = json[end];
                    if (quoted) { if (escaped) escaped = false; else if (ch == '\\') escaped = true; else if (ch == '"') quoted = false; }
                    else if (ch == '"') quoted = true;
                    else if (ch == '{' || ch == '[') depth++;
                    else if (ch == '}' || ch == ']') { if (depth == 0) break; depth--; }
                    else if (ch == ',' && depth == 0) break;
                }
                int remove = start;
                if (start > 0 && json[start - 1] == ',') remove--; else if (end < json.Length && json[end] == ',') end++;
                json = json.Remove(remove, end - remove); search = remove;
            }
        }

        private static void AddJob(RunState state, string op, string eventId, string responsibility, string job) =>
            Require(state.JobEvidenceState.TryAddPrimarySelection(new StableId(op), new StableId(eventId), new StableId(responsibility), new StableId(job), out _), "Raw job fixture failed.");
        private static void AddStyle(RunState state, string op, string eventId, string choice, string axis, string side) =>
            Require(state.StyleState.TryAddObservation(new StableId(op), new StableId(eventId), new StableId(choice), new StableId(axis), new StableId(side), out _), "Raw style fixture failed.");
        private static void AssertStyleCounts(RunState state)
        {
            foreach (StyleCountEntry entry in state.StyleState.Counts)
                Require(entry.Count == state.StyleState.Observations.Count(item => item.Side.Value == entry.StyleSide.Value), "Style aggregate includes obsolete history or excludes surviving evidence.");
        }
        private static int CountJobs(RunState state, string id) => state.JobEvidenceState.PrimarySelections.Count(item => item.EventId.Value == id);
        private static int CountArchivedJobs(RunState state, string id) => state.JobEvidenceState.HistoricalSelections.Count(item => item.EventId.Value == id);
        private static int CountStyles(RunState state, string id) => state.StyleState.Observations.Count(item => item.EventId.Value == id);
        private static int CountArchivedStyles(RunState state, string id) => state.StyleState.HistoricalObservations.Count(item => item.EventId.Value == id);
        private static List<string> AllJobs(RunState state, string id) => state.JobEvidenceState.PrimarySelections.Concat(state.JobEvidenceState.HistoricalSelections).Where(item => item.EventId.Value == id).Select(item => JsonUtility.ToJson(item)).ToList();
        private static List<string> AllStyles(RunState state, string id) => state.StyleState.Observations.Concat(state.StyleState.HistoricalObservations).Where(item => item.EventId.Value == id).Select(item => JsonUtility.ToJson(item)).ToList();
        private static string AllArchives(RunState state) => string.Join("|", state.JobEvidenceState.HistoricalSelections.Select(item => JsonUtility.ToJson(item))) + "\n" + string.Join("|", state.StyleState.HistoricalObservations.Select(item => JsonUtility.ToJson(item)));
        private static string Unrelated(RunState state) => JsonUtility.ToJson(state.PlayerState) + "|" + JsonUtility.ToJson(state.RelationStates) + "|" +
            JsonUtility.ToJson(state.LifeProgress) + "|" + JsonUtility.ToJson(state.RoutineDialogue) + "|" + JsonUtility.ToJson(state.VisitPrelude) + "|" +
            string.Join("|", (state.VisitAbsences ?? Array.Empty<VisitOutcomeState>()).Select(item => JsonUtility.ToJson(item))) + "|" +
            state.RunId + "|" + state.RunSeed + "|" + state.HalfMonthIndex + "|" + state.LifeCoreVisitActive;
        private static CoreEventRunner Runner(CoreEventDefinition definition)
        {
            var host = new GameObject("Detached Core migration audit"); host.SetActive(false); host.hideFlags = HideFlags.HideAndDontSave; Owned.Add(host);
            var runner = host.AddComponent<CoreEventRunner>();
            using (var serialized = new SerializedObject(runner)) { serialized.FindProperty("coreEvent").objectReferenceValue = definition; serialized.ApplyModifiedPropertiesWithoutUndo(); }
            return runner;
        }
        private static CoreNode Current(CoreEventRunner runner) => runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
        private static void AdvanceUntil(CoreEventRunner runner, string type)
        {
            for (int step = 0; step < 60 && Current(runner).NodeType.Value != type; step++) Require(runner.AdvanceToNextNode(), "Control graph did not reach " + type);
            Require(Current(runner).NodeType.Value == type, "Control graph navigation exceeded its limit.");
        }
        private static void CompleteSkippingStats(CoreEventRunner runner)
        {
            for (int step = 0; step < 80 && Current(runner).NodeType.Value != CoreNodeTypeIds.Complete; step++)
                if (CoreNodeTypeIds.RequiresStatResolution(Current(runner).NodeType.Value)) Require(runner.ContinueCurrentStatGate(), "Control stat skip failed.");
                else Require(runner.AdvanceToNextNode(), "Control graph completion failed.");
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete, "Control graph did not complete.");
        }
        private static CoreEventDefinition CloneDefinition(CoreEventDefinition source)
        { CoreEventDefinition value = UnityEngine.Object.Instantiate(source); value.hideFlags = HideFlags.HideAndDontSave; Owned.Add(value); return value; }
        private static RunState Copy(RunState state) => JsonUtility.FromJson<RunState>(Json(state));
        private static string Json(RunState state) => JsonUtility.ToJson(state);
        private static void SetField(object target, string name, object value)
        { FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic); Require(field != null, "Fixture field not found: " + name); field.SetValue(target, value); }
        private static void Require(bool value, string reason) { assertions++; if (!value) throw new InvalidOperationException(reason); }
        private static void Capture(string text, string trace, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) firstError = firstError ?? text; }
        private static string EvidenceDirectory()
        {
            string path = Argument("-coreMigrationEvidenceDirectory");
            Require(!string.IsNullOrWhiteSpace(path), "A new migration evidence directory is required.");
            string regression = Path.GetFullPath(Argument("-registryEvidence"));
            string allowedParent = Path.GetDirectoryName(regression);
            string allowed = allowedParent.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(path);
            string isolatedProject = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string qaRoot = Path.GetFileName(Path.GetDirectoryName(allowedParent));
            Require((qaRoot == "CoreProductionMigration_20261006" || qaRoot == "CoreSeedCalendar_20261006") &&
                Path.GetFileName(regression) == "current-regression" && !full.StartsWith(isolatedProject, StringComparison.OrdinalIgnoreCase),
                "Evidence must be in the outer runner's dedicated QA root, outside its isolated project.");
            Require(full.StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && full.Length > allowed.Length,
                "Migration output must remain in the same dedicated QA run as external current-regression evidence.");
            return full;
        }
        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            throw new InvalidOperationException("Required audit argument is missing: " + name);
        }
        private static void VerifyExternalRegression(Report report)
        {
            string root = Path.GetFullPath(Argument("-registryEvidence"));
            string first = Path.Combine(root, "core-c01-phase7-report.json"), second = Path.Combine(root, "core-c02-phase7-report.json");
            Require(File.Exists(first) && File.Exists(second), "Outer runner current-regression evidence is absent.");
            var a = JsonUtility.FromJson<RegressionReport>(File.ReadAllText(first));
            var b = JsonUtility.FromJson<RegressionReport>(File.ReadAllText(second));
            Require(a != null && b != null && a.status.StartsWith("C01_PHASE7_CANDIDATE_RUNTIME_PASS", StringComparison.Ordinal) &&
                b.status.StartsWith("C02_PHASE7_CANDIDATE_RUNTIME_PASS", StringComparison.Ordinal) &&
                a.routes == 14 && a.results == 7 && b.routes == 12 && b.results == 6 && a.saveVersion == RunState.CurrentSaveVersion && b.saveVersion == RunState.CurrentSaveVersion &&
                a.candidateReferenceErrors == 0 && a.candidateReferenceGaps == 0 && b.candidateReferenceErrors == 0 && b.candidateReferenceGaps == 0 &&
                a.legacyRegressionPassed && b.c01CandidateRegressionPassed && b.legacyRegressionPassed,
                "External before-promotion 26-route or legacy regression did not pass with Save15.");
            report.latest26RoutesPassed = true;
        }
        private static string Markdown(Report report)
        {
            var text = new StringBuilder("# Core Production Migration Audit\n\n");
            text.AppendLine("Status: " + report.status + " / Save17 / " + report.assertions + " assertions.");
            text.AppendLine("\n" + report.saveScope + "\n\n" + report.fixtureScope + "\n\n" + report.historyScope);
            text.AppendLine("\n| Fixture | Input class | Version | Strategy | Current Job/Style | Archived Job/Style | Resume | Followup |\n|---|---|---|---|---|---|---|---|");
            foreach (FixtureRow row in report.fixtures) text.AppendLine("| " + row.name + " | " + row.sourceClass + " | " + row.inputVersion + "→" + row.outputVersion +
                " | " + row.strategy + " | " + row.currentJobs + "/" + row.currentStyles + " | " + row.archivedJobs + "/" + row.archivedStyles +
                " | " + row.resumedWithoutReplay + " | " + row.followedCurrentPath + " |");
            text.AppendLine("\nEvery listed fixture passed second-run idempotence and actual save/load/save determinism. Unknown sentinels have no implemented graph and therefore no graph-resume claim.");
            text.AppendLine("\n| Rejection | Reason | State unchanged |\n|---|---|---|");
            foreach (ProbeRow row in report.rejectionProbes) text.AppendLine("| " + row.name + " | " + row.reason.Replace("|", "/") + " | " + row.stateUnchanged + " |");
            text.AppendLine("\n" + report.regressionScope + "\n\nLimitations: " + report.limitations);
            return text.ToString();
        }
    }
}
#endif
