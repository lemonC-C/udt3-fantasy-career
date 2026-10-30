#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // Disposable batch project only. Candidate definitions and Catalog stay in memory;
    // the guarded debug slot contains newly created audit histories, never Owner saves.
    public static class C02Phase7Audit
    {
        private const string Previous = "EV_CORE_C01", Event = "EV_CORE_C02";
        private const string Location = "LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03";
        private const string CommonMemory = "MEM_C02_NAMED_ZONE_COMPLETED";
        private const string CatalogPath = "Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset";
        private static readonly string[] Branches = { "A", "B", "C", "D" };
        private static readonly string[] Jobs = { "JOB_ARTISAN", "JOB_LEADER", "JOB_TRADER", "JOB_MESSENGER" };
        private static readonly string[] JobOperations = { "OP_C02_A_ADD_JOB", "OP_C02_B_ADD_JOB_LEADER", "OP_C02_C_ADD_JOB", "OP_C02_D_ADD_JOB_MESSENGER" };
        private static readonly string[] Axes = { "AXIS_JP", "AXIS_TF", "AXIS_EI", "AXIS_JP" };
        private static readonly string[][] Sides = { new[] { "J", "P" }, new[] { "T", "F" }, new[] { "E", "I" }, new[] { "J", "P" } };
        private static readonly List<UnityEngine.Object> Owned = new List<UnityEngine.Object>();
        private static string firstError, lastCheckpointReason;
        private static int assertions, jobLogs, styleLogs, addedJobs, addedStyles, completedTransactions, commonMemoryWrites, checkpointLogs, resumeNoReplayLogs;

        [Serializable] private sealed class RouteRow
        {
            public string scenario, branch, choiceId, jobId, styleChoiceId, axisId, sideId, depth, resultId;
            public int craftValue, diskResumes, automaticCheckpoints, manualAuditSnapshots, methodScenes;
            public bool c01Preserved, neutralStyleCheckpoint, actualBasicBeforeDeep;
            public string status = "PASS";
            public List<string> visitedNodes = new List<string>();
        }
        [Serializable] private sealed class CheckpointRow
        {
            public string scenario, branch, styleChoiceId, nodeId, nodeType, origin, runtimeReason;
            public bool diskLoadedStateEqual, resumedStateEqual, operationsReapplied, explicitReplayStateUnchanged;
        }
        [Serializable] private sealed class ProbeRow
        {
            public string name, branch, styleChoiceId, expectedDepth, resultId;
            public int craftValue, diskResumes;
            public string status = "PASS";
        }
        [Serializable] private sealed class Report
        {
            public string status = "C02_PHASE7_CANDIDATE_RUNTIME_PASS / PRODUCTION_IMPORT_HOLD";
            public int routes, results, policyProbes, assertions, diskResumes, automaticCheckpoints, manualAuditSnapshots;
            public int idempotentCompletionCheckpoints, declaredNodes, locationQueries, presentationQueries, sourceFallbackBlocks;
            public int canonicalDiskResumes, policyDiskResumes;
            public int contentSchemaVersion, contentVersion, manifestIntegrityChecks, candidateReferenceErrors, candidateReferenceGaps;
            public int saveVersion = RunState.CurrentSaveVersion;
            public bool productionImportAccepted, c01CandidateRegressionPassed, legacyRegressionPassed;
            public List<RouteRow> routeRows = new List<RouteRow>();
            public List<ProbeRow> probes = new List<ProbeRow>();
            public List<CheckpointRow> checkpoints = new List<CheckpointRow>();
            public List<string> resultIds = new List<string>();
            public List<RegistryInputHash> originalAssetHashes = new List<RegistryInputHash>();
            public string persistenceScope = "Transient C01/C02 definitions and transient Catalog. No candidate Asset is created or saved. Only the separately guarded UDT3_AutomatedAudit/C02ResponsibilityConfirm debug slot is written.";
            public string checkpointScope = "AUTOMATIC_RUNTIME_CONFIRMATION rows verify actual EVENT_HANDOFF/RESPONSIBILITY_CONFIRMED/STYLE_CONFIRMED/STAT_*_CONFIRMED/EVENT_COMPLETED saves. MANUAL_AUDIT_NODE_SNAPSHOT rows are explicit test-only ordinary-Node saves and do not claim automatic production persistence. Aggregated checkpoint counts include both canonical routes and separately named policy probes; each row identifies its scenario.";
            public string completionBridge = "OP_C02_WRITE_EVENT_MEMORY is source provenance, not a native Node Operation handler or saved Operation receipt. Six completion payloads use the existing CoreCompletionCommitter/EventMemoryCommitter bridge. The common SET_MEMORY_TAG runs at COMPLETE only; the audit verifies one actual C02 EventMemoryRecord and one EventCompleted entry.";
            public string unchangedScope = "Player/resources/inventory, full NPC relation state, life/routine/visit ownership, previous C01 evidence and memory remain unchanged by C02. No Trust/reward/world flag/history operation is allowed. RunState has no saved Journal or memory-card collection, so a Core-to-card/Journal transaction is not claimed.";
            public string regressionScope = "Candidate C02 checks finish before the existing C01Phase7Audit runs its 14/7 candidate regression and legacy/location/registry/staging chain. The legacy builder may regenerate only its disposable C02 fixture; the external source-protection runner verifies the real project.";
            public string limitations = "New transient histories only. Owner-save migration, line cursor persistence, graphical timing/backgrounds, live Catalog import, life scheduling integration, C03-C18 and card acquisition are not declared complete. Manuscript exact-source verification remains the packet/original audit.";
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string evidence = EvidenceDirectory();
            CoreEventDefinition c01 = null, c02 = null;
            try
            {
                c01 = C01Phase7CandidateBuilder.BuildInMemory();
                c02 = C02Phase7CandidateBuilder.BuildInMemory();
                RunCandidate(c01, c02, evidence);
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] C02 PHASE7 CANDIDATE AUDIT FAIL | " + exception.Message);
                throw;
            }
            finally
            {
                if (c02 != null) UnityEngine.Object.DestroyImmediate(c02);
                if (c01 != null) UnityEngine.Object.DestroyImmediate(c01);
            }
        }

        public static void RunCandidate(CoreEventDefinition c01, CoreEventDefinition c02, string evidenceDirectory)
        {
            RoutineDialogueAudit.RequireIsolated();
            evidenceDirectory = VerifyEvidenceDirectory(evidenceDirectory);
            string jsonPath = Path.Combine(evidenceDirectory, "core-c02-phase7-report.json");
            string markdownPath = Path.Combine(evidenceDirectory, "CORE-C02-PHASE7-REPORT.md");
            if (File.Exists(jsonPath) || File.Exists(markdownPath) || File.Exists(Path.Combine(evidenceDirectory, "core-c01-phase7-report.json")))
                throw new InvalidOperationException("Existing candidate evidence must be preserved; use a fresh evidence directory.");
            firstError = null; lastCheckpointReason = null;
            assertions = jobLogs = styleLogs = addedJobs = addedStyles = completedTransactions = commonMemoryWrites = checkpointLogs = resumeNoReplayLogs = 0;
            Owned.Clear();
            Application.logMessageReceived += Capture;
            try
            {
                Require(c01 != null && c01.EventId.Value == Previous && c02 != null && c02.EventId.Value == Event,
                    "Exact C01 and C02 candidate identities are required.");
                Require(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(c01)) && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(c02)),
                    "Candidate definitions must remain transient objects.");
                var report = new Report { contentSchemaVersion = c02.ContentSchemaVersion, contentVersion = c02.ContentVersion };
                ValidateScope(c02, report);
                AuditManifest(report);
                var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(C02Phase7CandidateBuilder.Root + "canon-source-ledger.json"));
                var references = CoreCandidateReferenceValidation.Validate(c02, ledger);
                report.candidateReferenceErrors = references.Count(finding => finding.severity == "ERROR");
                report.candidateReferenceGaps = references.Count(finding => finding.severity == "GAP");
                Require(report.candidateReferenceErrors == 0 && report.candidateReferenceGaps == 0,
                    "Candidate references lack typed source approval: " + string.Join("; ", references.Where(f => f.severity != "INFO").Select(f => f.code + ":" + f.id)));
                AuditReferenceRejection(c02, ledger);
                CoreEventCatalog catalog = CandidateCatalog(c01, c02, report);
                string completedC01 = CompletePrevious(c01, catalog);
                for (int branch = 0; branch < 4; branch++)
                    for (int depth = 0; depth < (branch == 0 ? 3 : 1); depth++)
                        for (int side = 0; side < 2; side++)
                            report.routeRows.Add(AuditRoute(c01, c02, catalog, completedC01, branch, depth, side,
                                branch == 0 ? depth == 2 ? 28 : depth == 1 ? 16 : 15 : 28, report, "CANONICAL_ROUTE"));
                report.routes = report.routeRows.Count;
                report.resultIds = report.routeRows.Select(row => row.resultId).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToList();
                report.results = report.resultIds.Count;
                Require(report.routes == 12 && report.results == 6 && report.routeRows.All(row => row.methodScenes == 1 && row.c01Preserved && row.neutralStyleCheckpoint),
                    "Twelve actual Method/depth routes and six results must pass independently.");
                // Boundary and voluntary skip probes are additional policies, not extra canonical routes.
                for (int side = 0; side < 2; side++)
                {
                    AddProbe(c01, c02, catalog, completedC01, side, 16, 0, "ELIGIBLE_BASIC_SKIP_16", report);
                    AddProbe(c01, c02, catalog, completedC01, side, 28, 0, "ELIGIBLE_BASIC_SKIP_28_NO_DEEP", report);
                    AddProbe(c01, c02, catalog, completedC01, side, 27, 1, "DEEP_LOCKED_27", report);
                    AddProbe(c01, c02, catalog, completedC01, side, 28, 1, "ELIGIBLE_DEEP_SKIP_28", report);
                }
                report.policyProbes = report.probes.Count;
                report.canonicalDiskResumes = report.routeRows.Sum(row => row.diskResumes);
                report.policyDiskResumes = report.probes.Sum(row => row.diskResumes);
                Require(report.policyProbes == 8 && RunState.CurrentSaveVersion == 18, "Boundary probes or current Save17 contract drifted.");
                Require(report.diskResumes == report.canonicalDiskResumes + report.policyDiskResumes, "Canonical and policy resume totals were conflated.");
                VerifyAssets(report, false);
                string candidateBytes = JsonUtility.ToJson(c02);
                // The legacy chain rebuilds its isolated fixture: always run it last.
                C01Phase7Audit.RunCandidate(c01, evidenceDirectory);
                report.c01CandidateRegressionPassed = report.legacyRegressionPassed = true;
                Require(JsonUtility.ToJson(c02) == candidateBytes, "Regression changed the transient C02 definition.");
                VerifyAssets(report, true);
                Require(firstError == null, "Unity emitted an unexpected Error/Exception/Assert.");
                report.assertions = assertions;
                Directory.CreateDirectory(evidenceDirectory);
                File.WriteAllText(jsonPath, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
                File.WriteAllText(markdownPath, Markdown(report), new UTF8Encoding(false));
                Debug.Log("[UDT3] C02 PHASE7 CANDIDATE AUDIT PASS | Routes:12/12 | Results:6/6 | PolicyProbes:8/8 | Assertions:" + assertions +
                    " | DiskResumes:" + report.diskResumes + " | C01Handoff:PRESERVED | JobEvidence:1 | Style:1 | EventMemory:1 | Completion:1" +
                    " | CStyleCheckpoint:NEUTRAL | GoldTrustInventory:UNCHANGED | LatestC01:14/14 | LegacyC01:7/7 | LegacyC02:4/4 | SaveVersion:18 | Errors:0 | LiveImport:HOLD");
            }
            finally
            {
                Application.logMessageReceived -= Capture;
                for (int index = Owned.Count - 1; index >= 0; index--)
                    if (Owned[index] != null) UnityEngine.Object.DestroyImmediate(Owned[index]);
                Owned.Clear();
                if (!RunStateFileStore.TryDeleteDebugSave()) throw new InvalidOperationException("Isolated C02 audit save cleanup failed.");
            }
        }

        private static void ValidateScope(CoreEventDefinition definition, Report report)
        {
            Require(definition.CoreOrder == 2 && definition.ContentSchemaVersion == 2 && definition.ContentVersion == 2 && definition.Nodes.Count == 41 &&
                definition.ResponsibilityChoiceSets.Count == 1 && definition.StyleChoiceSets.Count == 4 && definition.StatGates.Count == 2 &&
                definition.ResultOperations.Count == 13 && definition.CompletionPayloads.Count == 6, "C02 41-Node/four-branch/six-result candidate scope drifted.");
            Require(definition.LocationId.Value == Location, "C02 representative Location differs from locked source.");
            string before = JsonUtility.ToJson(definition);
            foreach (CoreNode node in definition.Nodes)
            {
                Require(node != null && string.IsNullOrWhiteSpace(node.SceneLocationId.Value) &&
                    CoreSceneLocationResolver.TryResolve(definition, node.NodeId.Value, out StableId place, out string source, out string reason) &&
                    place.Value == Location && source == "Event" && string.IsNullOrEmpty(reason), "C02 Node Location fallback is invalid.");
                report.declaredNodes++;
                foreach (StableId operationId in node.ResultOperationIds)
                {
                    ResultOperationData operation = definition.FindResultOperation(operationId.Value);
                    Require(operation != null && operation.OperationId.Value != "OP_C02_WRITE_EVENT_MEMORY", "Native WRITE handler must not be invented.");
                    if (operation.Type.Value == ResultOperationTypeIds.SetMemoryTag)
                        Require(node.NodeType.Value == CoreNodeTypeIds.Complete && operation.OperationId.Value == "OP_C02_SET_NAMED_ZONE_COMPLETED" &&
                            operation.Key.Value == CommonMemory && operation.SourceEventId.Value == Event && string.IsNullOrEmpty(operation.SourceChoiceId.Value) &&
                            operation.Value == "true", "Common Memory setter/provenance must run only at COMPLETE.");
                    else Require(operation.Type.Value == ResultOperationTypeIds.AddJobSelection,
                        "Only approved entry Job operations and the COMPLETE common Memory operation may be Node operations.");
                }
            }
            Require(JsonUtility.ToJson(definition) == before, "Static scope/Location inspection changed the definition.");
            Require(definition.FindNode("N_C02_C_EXECUTE_J") == null && definition.FindNode("N_C02_C_EXECUTE_P") == null &&
                definition.FindNode("N_C02_B_EXECUTE_E") == null && definition.FindNode("N_C02_B_EXECUTE_I") == null,
                "Old Method Node meanings must not be reused for replacement axes.");
            CoreNode neutral = definition.FindNode("N_C02_C_CLASSIFY");
            Require(neutral != null && neutral.NodeType.Value == CoreNodeTypeIds.Scene && neutral.NextNodeId.Value == "N_C02_C_RESULT" &&
                neutral.ResultOperationIds.Count == 0 && neutral.SceneCueIds.Count == 0, "Approved C neutral execution boundary is missing.");
            CoreNode seed = definition.FindNode("N_C02_VISUAL_SEED_03");
            Require(seed != null && seed.SceneCueIds.Count == 1 && seed.SceneCueIds[0].Value == "CUE_C02_ERASED_MARK_01" &&
                seed.ResultOperationIds.Count == 0, "Erased mark must remain an operation-free Visual Seed.");
            foreach (ResultOperationData operation in definition.ResultOperations)
                Require(operation != null && (operation.Type.Value == ResultOperationTypeIds.AddJobSelection ||
                    operation.Type.Value == ResultOperationTypeIds.AddStyleObservation || operation.Type.Value == ResultOperationTypeIds.SetMemoryTag),
                    "C02 adds a relationship/reward/flag/history operation.");
            for (int branch = 0; branch < 4; branch++)
            {
                ResponsibilityChoiceOption option = definition.ResponsibilityChoiceSets[0].Options.Single(item => item.ChoiceId.Value == "CHO_C02_RESP_" + Branches[branch]);
                Require(option.BranchId == Branches[branch] && option.JobId.Value == Jobs[branch] && option.NextNodeId.Value == "N_C02_" + Branches[branch] + "_ENTER",
                    "Responsibility Branch identity changed.");
                ResultOperationData job = definition.FindResultOperationBySourceChoice(option.ChoiceId.Value, ResultOperationTypeIds.AddJobSelection);
                Require(job != null && job.OperationId.Value == JobOperations[branch] && job.SourceEventId.Value == Event && job.Key.Value == Jobs[branch] && string.IsNullOrEmpty(job.Value),
                    "Job Operation/source provenance is wrong.");
                StyleChoiceSet style = definition.StyleChoiceSets.Single(item => item.BranchId == Branches[branch]);
                Require(style.Axis.Value == Axes[branch] && style.Fitness == 3, "Latest C02 Method axis or source-confirmed fitness differs.");
                foreach (StyleChoiceOption method in new[] { style.OptionLeft, style.OptionRight })
                {
                    string side = method.StyleSide.Value.Substring("STYLE_".Length);
                    ResultOperationData observation = definition.FindResultOperationBySourceChoice(method.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation);
                    Require(Sides[branch].Contains(side) && method.ChoiceId.Value == "CHO_C02_" + Branches[branch] + "_STYLE_" + side &&
                        observation != null && observation.OperationId.Value == "OP_C02_" + Branches[branch] + "_STYLE_" + side &&
                        observation.SourceEventId.Value == Event && observation.Key.Value == Axes[branch] && observation.Value == method.StyleSide.Value,
                        "Latest Style Operation/source choice differs.");
                    if (branch == 2) Require(method.NextNodeId.Value == "N_C02_C_CLASSIFY", "E/I must share the approved neutral SCENE boundary.");
                }
            }
            foreach (StatGateData gate in definition.StatGates)
                Require(gate.StatId.Value == "STAT_CRAFT" && ((gate.GateId.Value == "GATE_C02_A_CRAFT_BASIC" && gate.Stage.Value == "BASIC" && gate.RequiredValue == 16) ||
                    (gate.GateId.Value == "GATE_C02_A_CRAFT_DEEP" && gate.Stage.Value == "DEEP" && gate.RequiredValue == 28)), "Unexpected C02 Stat/Gate.");
            foreach (CoreCompletionPayloadData payload in definition.CompletionPayloads)
                Require(payload.NotableMemoryTagIds.Count == 1 && payload.NotableMemoryTagIds[0].Value == CommonMemory && payload.StoryRevealIds.Count == 0 &&
                    string.IsNullOrWhiteSpace(payload.NpcMemoryOperationId.Value) && string.IsNullOrWhiteSpace(payload.NpcMemoryNpcId.Value) &&
                    string.IsNullOrWhiteSpace(payload.NpcMemoryTagId.Value), "C02 completion adds an unapproved Branch/Reveal/NPC memory.");
            foreach (DialoguePresentationBlock block in definition.DialoguePresentationBlocks)
            {
                Require(string.IsNullOrWhiteSpace(block.DialogueBlockId.Value) && definition.FindNode(block.SourceNodeId.Value) != null,
                    "C02 presentations must use existing SourceNode fallback, without new Dialogue IDs.");
                report.sourceFallbackBlocks++;
            }
            Require(!before.Contains("FLAG_C02_PLAYER_SAW_ERASED_MARK") && !before.Contains("MEM_C02_ERASED_MARK_DISCOVERED"),
                "Visual Seed has discovery state content.");
        }

        private static void AuditManifest(Report report)
        {
            var manifest = C02Phase7CandidateBuilder.ReadManifest();
            string before = JsonUtility.ToJson(manifest);
            C02Phase7CandidateBuilder.VerifyManifest(manifest);
            report.manifestIntegrityChecks++;
            Require(JsonUtility.ToJson(manifest) == before, "Positive manifest verification changed source metadata.");
            var changed = JsonUtility.FromJson<C02Phase7CandidateBuilder.Manifest>(before);
            changed.candidateSha256 = changed.candidateSha256[0] == '0' ? "1" + changed.candidateSha256.Substring(1) : "0" + changed.candidateSha256.Substring(1);
            bool rejected = false;
            try { C02Phase7CandidateBuilder.VerifyManifest(changed); }
            catch (InvalidOperationException) { rejected = true; }
            Require(rejected && JsonUtility.ToJson(manifest) == before, "Changed candidate SHA did not fail closed.");
            report.manifestIntegrityChecks++;
        }

        private static void AuditReferenceRejection(CoreEventDefinition definition, RegistrySourceLedger ledger)
        {
            string before = JsonUtility.ToJson(definition);
            var negative = JsonUtility.FromJson<RegistrySourceLedger>(JsonUtility.ToJson(ledger));
            negative.entries.Single(entry => entry.id == "N_C02_C_CLASSIFY").status = "Candidate";
            Require(CoreCandidateReferenceValidation.Validate(definition, negative).Any(finding => finding.id == "N_C02_C_CLASSIFY" && finding.severity == "ERROR"),
                "Unapproved graph-local candidate Node cannot approve itself.");
            Require(JsonUtility.ToJson(definition) == before, "Reference rejection changed the approved candidate.");
        }

        private static CoreEventCatalog CandidateCatalog(CoreEventDefinition c01, CoreEventDefinition c02, Report report)
        {
            foreach (string path in new[] { CatalogPath, "Assets/_UDT3/Data/CoreEvents/C01_Test.asset", "Assets/_UDT3/Data/CoreEvents/C02_Test.asset" })
                report.originalAssetHashes.Add(new RegistryInputHash { path = path, sha256 = StableIdRegistryProjectScan.Hash(path) });
            var original = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(CatalogPath);
            Require(original != null && original.DefaultEventId.Value == Previous && original.CoreEvents.Count == 2, "Existing two-event Catalog/default is missing.");
            var catalog = UnityEngine.Object.Instantiate(original);
            catalog.hideFlags = HideFlags.HideAndDontSave; Owned.Add(catalog);
            using (var serialized = new SerializedObject(catalog))
            {
                SerializedProperty slots = serialized.FindProperty("coreEvents");
                int c01Bindings = 0, c02Bindings = 0;
                for (int index = 0; index < slots.arraySize; index++)
                {
                    SerializedProperty slot = slots.GetArrayElementAtIndex(index);
                    var item = slot.objectReferenceValue as CoreEventDefinition;
                    Require(item != null, "Null Catalog entry.");
                    if (item.EventId.Value == Previous) { slot.objectReferenceValue = c01; c01Bindings++; }
                    else if (item.EventId.Value == Event) { slot.objectReferenceValue = c02; c02Bindings++; }
                    else Require(false, "Unexpected live Catalog event.");
                }
                Require(c01Bindings == 1 && c02Bindings == 1, "Transient Catalog must bind both exact candidates once.");
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            Require(catalog.FindDefaultEvent() == c01 && catalog.FindEvent(Event) == c02, "Transient Catalog resolution failed.");
            return catalog;
        }

        private static string CompletePrevious(CoreEventDefinition c01, CoreEventCatalog catalog)
        {
            Require(RunStateFileStore.TryDeleteDebugSave(), "Isolated C01 baseline reset failed.");
            CoreEventRunner runner = CreateRunner(c01, catalog);
            Require(runner.TryAutoBoot() && runner.LastBootMode == CoreEventRunner.BootModeNewRun, "Latest C01 baseline fresh boot failed.");
            Require(runner.RunState.PlayerState.SetStatValueForDebug("STAT_CRAFT", 28), "C01 fixture craft setup failed.");
            for (int step = 0; step < 50 && Current(runner).NodeType.Value != CoreNodeTypeIds.Complete; step++)
            {
                CoreNode node = Current(runner);
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Require(runner.SelectResponsibilityBranch("A"), "C01 baseline responsibility failed.");
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                {
                    var set = c01.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    Require(runner.SelectStyleOption(set.OptionLeft.ChoiceId.Value == "CHO_C01_A_STYLE_S"), "C01 baseline latest S Method failed.");
                }
                else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value)) Require(runner.TakeCurrentStatGateOption(), "C01 baseline actual Stat action failed.");
                else Require(runner.AdvanceToNextNode(), "C01 baseline traversal failed.");
            }
            RunState state = runner.RunState;
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete && state.EventStates.IsCompleted(Previous) && !state.EventStates.IsCompleted(Event) &&
                state.EventStates.CompletedEventIds.Count == 1 && state.MemoryState.EventMemoryRecords.Count == 1 &&
                state.JobEvidenceState.PrimarySelections.Count == 1 && state.StyleState.Observations.Count == 1 &&
                state.MemoryState.FindEventMemoryRecord(Previous).ResultStateId.Value == "RES_C01_A_DEEP", "Latest C01 completed handoff baseline is invalid.");
            return Json(state);
        }

        private static RouteRow AuditRoute(CoreEventDefinition c01, CoreEventDefinition definition, CoreEventCatalog catalog,
            string completedC01, int branch, int depth, int side, int craft, Report report, string scenario)
        {
            Require(RunStateJsonSerializer.TryDeserialize(completedC01, out RunState baseline) && baseline.PlayerState.SetStatValueForDebug("STAT_CRAFT", craft),
                "Completed C01 route fixture clone failed.");
            string preserved = PreserveC01(baseline), protectedOthers = ProtectOthers(baseline);
            Require(RunStateFileStore.TryDeleteDebugSave() && RunStateFileStore.TrySave(baseline, RunStateFileStore.GetDebugSavePath(), out long fixtureBytes) && fixtureBytes > 0,
                "Explicit audit-only completed C01 fixture save failed.");
            CoreEventRunner runner = CreateRunner(c01, catalog);
            Require(runner.TryAutoBoot() && runner.LastBootMode == CoreEventRunner.BootModeResume && runner.CoreEvent == c01 && Json(runner.RunState) == Json(baseline),
                "Latest C01 completion did not resolve through the two-candidate Catalog.");
            string priorDisk = DiskText();
            Require(!runner.TryBeginCoreEvent(Previous, out _) && Json(runner.RunState) == Json(baseline) && DiskText() == priorDisk,
                "Already-completed event restart rejection changed state.");
            int startJobs = addedJobs, startStyles = addedStyles, startCompletions = completedTransactions, startMemory = commonMemoryWrites;
            int previousCheckpoints = checkpointLogs;
            Require(runner.TryBeginCoreEvent(Event, out string reason), "Latest C02 handoff failed: " + reason);
            AssertCheckpoint(previousCheckpoints, RunStateCheckpointSaveCoordinator.ReasonEventHandoff);
            var row = new RouteRow { scenario = scenario, branch = Branches[branch], choiceId = "CHO_C02_RESP_" + Branches[branch], jobId = Jobs[branch], axisId = Axes[branch],
                sideId = "STYLE_" + Sides[branch][side], styleChoiceId = "CHO_C02_" + Branches[branch] + "_STYLE_" + Sides[branch][side], craftValue = craft,
                depth = depth == 2 ? "DEEP" : depth == 1 ? "BASIC" : "NONE", resultId = ExpectedResult(branch, depth) };
            ActiveCoreEventState clean = runner.RunState.ActiveCoreEventState;
            Require(runner.CoreEvent == definition && runner.RunState.CurrentNodeId.Value == "N_C02_OPEN_00" && clean.EventId.Value == Event &&
                string.IsNullOrEmpty(clean.ChosenResponsibilityId.Value) && string.IsNullOrEmpty(clean.PrimaryJobId.Value) && string.IsNullOrEmpty(clean.ChosenStyleChoiceId.Value) &&
                string.IsNullOrEmpty(clean.StyleAxis.Value) && string.IsNullOrEmpty(clean.StyleSide.Value) && clean.StatDepthReached.Value == "NONE" &&
                string.IsNullOrEmpty(clean.StatIdUsed.Value) && string.IsNullOrEmpty(clean.ResultNodeId.Value) && PreserveC01(runner.RunState) == preserved,
                "EVENT_HANDOFF must retain C01 and start clean C02 progress.");
            bool basicVisited = false, deepVisited = false;
            string automaticReason = RunStateCheckpointSaveCoordinator.ReasonEventHandoff;
            for (int step = 0; step < 60; step++)
            {
                CoreNode node = Current(runner);
                row.visitedNodes.Add(node.NodeId.Value);
                if (node.NodeType.Value == CoreNodeTypeIds.StatActionBasic) basicVisited = true;
                if (node.NodeType.Value == CoreNodeTypeIds.StatActionDeep) { Require(basicVisited, "Deep action preceded actual Basic."); deepVisited = true; }
                InspectPresentation(runner, row, report);
                runner = DiskRoundTrip(runner, c01, definition, catalog, row, report, automaticReason);
                node = Current(runner);
                RunState state = runner.RunState;
                Require(PreserveC01(state) == preserved && ProtectOthers(state) == protectedOthers,
                    "C02 changed C01, Player/resources/inventory, NPC relation or life/visit/routine ownership.");
                AssertC02Boundary(state, node, row);
                if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                {
                    ValidateCompleted(runner, row, report);
                    break;
                }
                int logsBefore = checkpointLogs;
                automaticReason = null;
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    Require(CountJobs(state, Event) == 0 && CountStyles(state, Event) == 0, "Intro/preview granted C02 evidence.");
                    Require(runner.SelectResponsibilityBranch(row.branch), "C02 responsibility confirmation failed.");
                    Require(CountJobs(runner.RunState, Event) == 1 && CountStyles(runner.RunState, Event) == 0, "Responsibility did not write one Job only.");
                    automaticReason = RunStateCheckpointSaveCoordinator.ReasonResponsibilityConfirmed;
                }
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                {
                    InspectPreview(runner, row);
                    StyleChoiceSet set = definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    bool left = set.OptionLeft.ChoiceId.Value == row.styleChoiceId;
                    Require((left ? set.OptionLeft : set.OptionRight).ChoiceId.Value == row.styleChoiceId && runner.SelectStyleOption(left), "C02 Method confirmation failed.");
                    Require(CountJobs(runner.RunState, Event) == 1 && CountStyles(runner.RunState, Event) == 1 &&
                        Current(runner).NodeType.Value == CoreNodeTypeIds.Scene && string.IsNullOrEmpty(runner.RunState.ActiveCoreEventState.ResultNodeId.Value),
                        "STYLE_CONFIRMED must be neutral execution progress, not an already recorded Result.");
                    if (branch == 2) Require(Current(runner).NodeId.Value == "N_C02_C_CLASSIFY", "C E/I checkpoint bypassed neutral execution.");
                    row.neutralStyleCheckpoint = true;
                    automaticReason = RunStateCheckpointSaveCoordinator.ReasonStyleConfirmed;
                }
                else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                {
                    Require(branch == 0 && node.ConditionRoutes.Count == 1, "BCD must not have Stat gates.");
                    StatGateData gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                    Require(gate != null && gate.StatId.Value == "STAT_CRAFT", "Unexpected C02 gate.");
                    bool take = gate.Stage.Value == "DEEP" ? depth == 2 : depth >= 1;
                    if (gate.Stage.Value == "DEEP") Require(basicVisited && state.ActiveCoreEventState.StatDepthReached.Value == "BASIC", "Deep gate lacks actual Basic prerequisite.");
                    if (!take && craft < gate.RequiredValue)
                    {
                        string unchanged = Json(state), disk = DiskText();
                        Require(!runner.TakeCurrentStatGateOption() && Json(state) == unchanged && DiskText() == disk && checkpointLogs == logsBefore,
                            "Locked Gate attempt moved, wrote or checkpointed state.");
                    }
                    Require(take ? craft >= gate.RequiredValue && runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate(), "C02 actual take/voluntary skip failed.");
                    automaticReason = take ? gate.Stage.Value == "DEEP" ? RunStateCheckpointSaveCoordinator.ReasonStatDeepConfirmed : RunStateCheckpointSaveCoordinator.ReasonStatBasicConfirmed
                        : RunStateCheckpointSaveCoordinator.ReasonStatContinueConfirmed;
                }
                else
                {
                    string disk = DiskText();
                    Require(runner.AdvanceToNextNode(), "C02 ordinary Node traversal failed.");
                    if (Current(runner).NodeType.Value == CoreNodeTypeIds.Complete) automaticReason = RunStateCheckpointSaveCoordinator.ReasonEventCompleted;
                    else Require(DiskText() == disk && checkpointLogs == logsBefore, "Ordinary scene/result traversal unexpectedly auto-saved.");
                }
                if (automaticReason != null) AssertCheckpoint(logsBefore, automaticReason);
                Require(step < 59, "C02 traversal exceeded finite graph.");
            }
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete && basicVisited == (depth >= 1) && deepVisited == (depth == 2) && row.methodScenes == 1 && row.neutralStyleCheckpoint,
                "Completed depth does not reflect actual visited actions.");
            Require(addedJobs - startJobs == 1 && addedStyles - startStyles == 1 && completedTransactions - startCompletions == 1 && commonMemoryWrites - startMemory == 1,
                "C02 actual Job/Style/common Memory/completion transaction was not exactly once.");
            row.c01Preserved = true; row.actualBasicBeforeDeep = !deepVisited || basicVisited;
            if (scenario == "CANONICAL_ROUTE") Debug.Log("[UDT3] C02 PHASE7 ROUTE PASS | Branch:" + row.branch + " | Method:" + row.sideId + " | Depth:" + row.depth + " | Result:" + row.resultId + " | Resume:" + row.diskResumes);
            return row;
        }

        private static void AddProbe(CoreEventDefinition c01, CoreEventDefinition c02, CoreEventCatalog catalog, string baseline,
            int side, int craft, int depth, string name, Report report)
        {
            RouteRow row = AuditRoute(c01, c02, catalog, baseline, 0, depth, side, craft, report, name);
            report.probes.Add(new ProbeRow { name = name, branch = row.branch, styleChoiceId = row.styleChoiceId, craftValue = craft,
                expectedDepth = row.depth, resultId = row.resultId, diskResumes = row.diskResumes });
        }

        private static CoreEventRunner DiskRoundTrip(CoreEventRunner runner, CoreEventDefinition c01, CoreEventDefinition definition,
            CoreEventCatalog catalog, RouteRow row, Report report, string automaticReason)
        {
            string expected = Json(runner.RunState), path = RunStateFileStore.GetDebugSavePath();
            if (automaticReason == null) Require(RunStateFileStore.TrySave(runner.RunState, path, out long written) && written > 0, "Manual audit-only Node snapshot failed.");
            Require(RunStateFileStore.TryLoad(path, out RunState disk, out long bytes) && bytes > 0 && Json(disk) == expected, "Disk checkpoint differs from confirmed C02 state.");
            int jobs = jobLogs, styles = styleLogs, commits = completedTransactions, memory = commonMemoryWrites, resumeProofs = resumeNoReplayLogs;
            string diskBefore = DiskText();
            CoreEventRunner resumed = CreateRunner(c01, catalog);
            Require(resumed.TryAutoBoot() && resumed.LastBootMode == CoreEventRunner.BootModeResume && resumed.CoreEvent == definition &&
                Json(resumed.RunState) == expected && jobLogs == jobs && styleLogs == styles && completedTransactions == commits && commonMemoryWrites == memory && DiskText() == diskBefore,
                "Catalog disk resume reapplied operations, evidence or completion.");
            Require(resumeNoReplayLogs == resumeProofs + 1, "Runtime did not report its actual NodeOperationsReapplied:false resume path.");
            resumed.DebugReapplyCurrentNodeOperations();
            Require(Json(resumed.RunState) == expected && completedTransactions == commits && commonMemoryWrites == memory && DiskText() == diskBefore,
                "Explicit Node-operation replay changed durable state.");
            string stateBefore = Json(resumed.RunState);
            Require(resumed.TryGetCurrentSceneLocation(out StableId location, out string source, out string reason) && location.Value == Location && source == "Event" && string.IsNullOrEmpty(reason) &&
                Json(resumed.RunState) == stateBefore && DiskText() == diskBefore, "C02 Runtime Location query is not a read-only Event fallback.");
            report.locationQueries++; report.diskResumes++; row.diskResumes++;
            if (automaticReason == null) { report.manualAuditSnapshots++; row.manualAuditSnapshots++; }
            else { report.automaticCheckpoints++; row.automaticCheckpoints++; }
            CoreNode node = Current(resumed);
            report.checkpoints.Add(new CheckpointRow { scenario = row.scenario, branch = row.branch, styleChoiceId = row.styleChoiceId, nodeId = node.NodeId.Value, nodeType = node.NodeType.Value,
                origin = automaticReason == null ? "MANUAL_AUDIT_NODE_SNAPSHOT" : "AUTOMATIC_RUNTIME_CONFIRMATION", runtimeReason = automaticReason ?? "AUDIT_ONLY",
                diskLoadedStateEqual = true, resumedStateEqual = true, operationsReapplied = false, explicitReplayStateUnchanged = true });
            return resumed;
        }

        private static void InspectPresentation(CoreEventRunner runner, RouteRow row, Report report)
        {
            CoreNode node = Current(runner);
            DialoguePresentationBlock declared = runner.CoreEvent.FindDialoguePresentationBlockForNode(node);
            if (declared == null) return;
            string before = Json(runner.RunState), disk = DiskText();
            Require(DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, node, out DialoguePresentationBlock block, out DialoguePresentationVariant variant) &&
                block == declared && block.SourceNodeId.Value == node.NodeId.Value && variant.Lines.Count > 0 && variant.Lines.All(line => line != null && !string.IsNullOrWhiteSpace(line.Text)),
                "SourceNode presentation is missing or empty for an active candidate Node.");
            if (variant.ConditionType == DialoguePresentationResolver.ConditionActiveStyleChoiceEquals)
                Require(variant.ConditionKey.Value == row.styleChoiceId, "Unselected Style Method content was rendered.");
            if (variant.ConditionType == DialoguePresentationResolver.ConditionActiveResponsibilityEquals)
                Require(variant.ConditionKey.Value == row.choiceId, "Unselected responsibility content was rendered.");
            bool method = node.NodeId.Value == "N_C02_A_PREP_J" || node.NodeId.Value == "N_C02_A_PREP_P" ||
                node.NodeId.Value == "N_C02_B_COORDINATE" || node.NodeId.Value == "N_C02_C_CLASSIFY" || node.NodeId.Value == "N_C02_D_HANDOFF";
            if (method)
            {
                Require(variant.ConditionType == DialoguePresentationResolver.ConditionActiveStyleChoiceEquals && variant.ConditionKey.Value == row.styleChoiceId,
                    "Actual Method execution is not bound to the selected approved Choice.");
                row.methodScenes++;
            }
            foreach (DialoguePresentationLine line in variant.Lines) DialogueTextTokenResolver.Resolve(line.Text, runner.RunState);
            Require(Json(runner.RunState) == before && DiskText() == disk, "Dialogue/line-token resolution mutated state or disk.");
            report.presentationQueries++;
        }

        private static void InspectPreview(CoreEventRunner runner, RouteRow row)
        {
            string before = Json(runner.RunState), disk = DiskText();
            for (int attempt = 0; attempt < 3; attempt++)
            {
                StyleChoiceSet set = runner.CoreEvent.FindStyleChoiceSet(Current(runner).ChoiceSetId.Value);
                Require(set != null && set.Axis.Value == row.axisId && CountStyles(runner.RunState, Event) == 0, "Style preview uses a stale axis or writes observations.");
                foreach (StyleChoiceOption option in new[] { set.OptionLeft, set.OptionRight })
                {
                    Require(!string.IsNullOrWhiteSpace(runner.CoreEvent.FindPresentationText(option.ChoiceId.Value)) &&
                        runner.CoreEvent.FindResultOperationBySourceChoice(option.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation) != null, "Preview text/operation is missing.");
                    runner.RunState.StyleState.GetCount(option.StyleSide.Value);
                }
                Require(Json(runner.RunState) == before && DiskText() == disk, "Repeated Method preview mutated durable state.");
            }
        }

        private static void AssertC02Boundary(RunState state, CoreNode node, RouteRow row)
        {
            bool completed = node.NodeType.Value == CoreNodeTypeIds.Complete;
            Require(state.CurrentEventId.Value == Event && state.ActiveCoreEventState.EventId.Value == Event && state.SaveVersion == RunState.CurrentSaveVersion &&
                state.EventStates.IsCompleted(Previous) && state.EventStates.IsCompleted(Event) == completed &&
                state.MemoryState.EventMemoryRecords.Count == (completed ? 2 : 1) && state.MemoryState.ContainsGlobalTag(CommonMemory) == completed,
                "Event memory/completion/common tag appeared before COMPLETE or disappeared after completion.");
            if (node.NodeType.Value == CoreNodeTypeIds.Result)
                Require(state.ActiveCoreEventState.ResultNodeId.Value == node.NodeId.Value, "RESULT entry did not record its exact Node.");
            string serialized = Json(state);
            Require(!serialized.Contains("FLAG_C02_PLAYER_SAW_ERASED_MARK") && !serialized.Contains("MEM_C02_ERASED_MARK_DISCOVERED"), "Visual Seed wrote discovery Memory/Flag.");
            if (row.branch != "A") Require(state.ActiveCoreEventState.StatDepthReached.Value == "NONE" && string.IsNullOrEmpty(state.ActiveCoreEventState.StatIdUsed.Value),
                "BCD gained Stat progress.");
        }

        private static void ValidateCompleted(CoreEventRunner runner, RouteRow row, Report report)
        {
            RunState state = runner.RunState;
            EventMemoryRecord memory = state.MemoryState.FindEventMemoryRecord(Event);
            Require(state.EventStates.CompletedEventIds.Count == 2 && state.MemoryState.EventMemoryRecords.Count == 2 && memory != null && memory.CoreOrder == 2 &&
                memory.ResultStateId.Value == row.resultId && memory.ChosenResponsibilityId.Value == row.choiceId && memory.PrimaryJobId.Value == row.jobId &&
                memory.ChosenStyleChoiceId.Value == row.styleChoiceId && memory.StyleAxis.Value == row.axisId && memory.StyleSide.Value == row.sideId &&
                memory.StatDepthReached.Value == row.depth && memory.StatIdUsed.Value == (row.depth == "NONE" ? "" : "STAT_CRAFT") &&
                memory.StatVariantId.Value == (row.depth == "NONE" ? "" : row.resultId) && memory.StoryRevealIds.Count == 0 &&
                memory.NotableMemoryTags.Count == 1 && memory.NotableMemoryTags[0].Value == CommonMemory && state.MemoryState.GlobalTags.Count == 3 &&
                state.JobEvidenceState.PrimarySelections.Count == 2 && state.StyleState.Observations.Count == 2 && CountJobs(state, Event) == 1 && CountStyles(state, Event) == 1,
                "C02 actual result/depth/evidence/common memory completion differs from independent route expectations.");
            JobSelectionEvidenceRecord job = state.JobEvidenceState.PrimarySelections.Single(item => item.EventId.Value == Event);
            StyleObservationRecord style = state.StyleState.Observations.Single(item => item.EventId.Value == Event);
            Require(job.OperationId.Value == JobOperations[Array.IndexOf(Branches, row.branch)] && job.ResponsibilityChoiceId.Value == row.choiceId && job.JobId.Value == row.jobId &&
                style.OperationId.Value == "OP_C02_" + row.branch + "_STYLE_" + row.sideId.Substring("STYLE_".Length) && style.StyleChoiceId.Value == row.styleChoiceId &&
                style.Axis.Value == row.axisId && style.Side.Value == row.sideId && style.Weight == 1 && state.StyleState.Counts.All(count =>
                    count.Count == state.StyleState.Observations.Count(item => item.Side.Value == count.StyleSide.Value)), "Saved Operation/Event/Choice provenance or weight1/count is wrong.");
            string before = Json(state), disk = DiskText();
            CoreCompletionPayloadData payload = runner.CoreEvent.FindCompletionPayload(state.ActiveCoreEventState.ResultNodeId.Value);
            Require(payload != null, "Selected C02 completion payload is missing.");
            int checkpointBefore = checkpointLogs;
            Require(!runner.TryCommitCurrentEventCompletion(payload.ResultStateId, payload.StatVariantId, payload.NotableMemoryTagIds, payload.StoryRevealIds,
                payload.NpcMemoryOperationId, payload.NpcMemoryNpcId, payload.NpcMemoryTagId, out EventMemoryRecord duplicate) && duplicate != null && Json(state) == before && DiskText() == disk,
                "Duplicate completion changed saved state or added another receipt.");
            AssertCheckpoint(checkpointBefore, RunStateCheckpointSaveCoordinator.ReasonEventCompleted);
            report.idempotentCompletionCheckpoints++;
            Require(RunStateJsonSerializer.TryDeserialize(before, out RunState negative), "Detached rejection state clone failed.");
            ResultOperationData otherJob = runner.CoreEvent.FindResultOperation(JobOperations[row.branch == "A" ? 1 : 0]);
            Require(otherJob != null, "Approved other responsibility rejection fixture is missing.");
            Require(!negative.JobEvidenceState.TryAddPrimarySelection(otherJob.OperationId, otherJob.SourceEventId, otherJob.SourceChoiceId, otherJob.Key, out string rejection) &&
                rejection == JobEvidenceState.AddResultEventAlreadyHasPrimaryJob && Json(negative) == before, "Second responsibility was accepted into the same C02.");
            StyleChoiceSet set = runner.CoreEvent.StyleChoiceSets.Single(item => item.BranchId == row.branch);
            StyleChoiceOption other = set.OptionLeft.ChoiceId.Value == row.styleChoiceId ? set.OptionRight : set.OptionLeft;
            ResultOperationData operation = runner.CoreEvent.FindResultOperationBySourceChoice(other.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation);
            Require(!negative.StyleState.TryAddObservation(operation.OperationId, operation.SourceEventId, operation.SourceChoiceId, operation.Key, new StableId(operation.Value), out rejection) &&
                rejection == StyleState.AddResultEventAlreadyHasStyle && Json(negative) == before, "Second Method was accepted into the same C02.");
            Require(!runner.TryBeginCoreEvent(Event, out _) && Json(state) == before && DiskText() == disk, "Completed C02 restart changed progress.");
        }

        private static string PreserveC01(RunState state)
        {
            return JsonUtility.ToJson(state.MemoryState.FindEventMemoryRecord(Previous)) + "|" +
                string.Join("|", state.JobEvidenceState.PrimarySelections.Where(item => item.EventId.Value == Previous).Select(item => JsonUtility.ToJson(item))) + "|" +
                string.Join("|", state.StyleState.Observations.Where(item => item.EventId.Value == Previous).Select(item => JsonUtility.ToJson(item))) + "|" +
                state.EventStates.IsCompleted(Previous) + "|" +
                string.Join("|", state.MemoryState.GlobalTags.Where(item => item.Value != CommonMemory).Select(item => item.Value)) + "|" +
                string.Join("|", state.MemoryState.NpcMemoryTagsByNpc.Select(item => JsonUtility.ToJson(item))) + "|" +
                string.Join("|", state.MemoryState.FriendMemoryTagsByFriend.Select(item => JsonUtility.ToJson(item))) + "|" +
                string.Join("|", state.MemoryState.CallbackConsumedIds.Select(item => item.Value));
        }
        private static string ProtectOthers(RunState state)
        {
            return JsonUtility.ToJson(state.PlayerState) + "|" + JsonUtility.ToJson(state.RelationStates) + "|" + JsonUtility.ToJson(state.LifeProgress) + "|" +
                JsonUtility.ToJson(state.RoutineDialogue) + "|" + JsonUtility.ToJson(state.VisitPrelude) + "|" +
                string.Join("|", state.VisitAbsences.Select(item => JsonUtility.ToJson(item))) + "|" +
                state.RunId + "|" + state.RunSeed + "|" + state.HalfMonthIndex + "|" + state.LifeCoreVisitActive;
        }
        private static int CountJobs(RunState state, string id) => state.JobEvidenceState.PrimarySelections.Count(item => item.EventId.Value == id);
        private static int CountStyles(RunState state, string id) => state.StyleState.Observations.Count(item => item.EventId.Value == id);
        private static string ExpectedResult(int branch, int depth) => "RES_C02_" + Branches[branch] + "_" + (branch == 0 ? depth == 2 ? "DEEP" : depth == 1 ? "BASIC" : "BASE" : "BASE");
        private static CoreEventRunner CreateRunner(CoreEventDefinition definition, CoreEventCatalog catalog)
        {
            var host = new GameObject("C02 Phase7 isolated candidate runner");
            host.SetActive(false); host.hideFlags = HideFlags.HideAndDontSave; Owned.Add(host);
            var runner = host.AddComponent<CoreEventRunner>();
            using (var serialized = new SerializedObject(runner))
            {
                serialized.FindProperty("coreEvent").objectReferenceValue = definition;
                serialized.FindProperty("eventCatalog").objectReferenceValue = catalog;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            return runner;
        }
        private static CoreNode Current(CoreEventRunner runner)
        { CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value); Require(node != null, "Current C02 audit Node is missing."); return node; }
        private static string Json(RunState state)
        { Require(RunStateJsonSerializer.TrySerialize(state, out string value), "Audit state serialization failed."); return value; }
        private static string DiskText() => File.ReadAllText(RunStateFileStore.GetDebugSavePath());
        private static void AssertCheckpoint(int before, string expected)
        { Require(checkpointLogs == before + 1 && lastCheckpointReason == expected, "Automatic Runtime checkpoint reason/count differs: " + expected); }
        private static void VerifyAssets(Report report, bool legacyAlreadyRan)
        {
            foreach (RegistryInputHash hash in report.originalAssetHashes)
                if (!legacyAlreadyRan || hash.path != "Assets/_UDT3/Data/CoreEvents/C02_Test.asset")
                    Require(StableIdRegistryProjectScan.Hash(hash.path) == hash.sha256, "Original isolated Asset changed before candidate regression: " + hash.path);
        }
        private static void Capture(string message, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) firstError = firstError ?? message;
            if (message.StartsWith("[UDT3] JobEvidence Added", StringComparison.Ordinal) || message.StartsWith("[UDT3] JobEvidence Duplicate Skipped", StringComparison.Ordinal)) jobLogs++;
            if (message.StartsWith("[UDT3] StyleObservation Added", StringComparison.Ordinal) || message.StartsWith("[UDT3] StyleObservation Duplicate Skipped", StringComparison.Ordinal)) styleLogs++;
            if (message.Contains("| Event: " + Event + " |"))
            {
                if (message.StartsWith("[UDT3] JobEvidence Added", StringComparison.Ordinal)) addedJobs++;
                if (message.StartsWith("[UDT3] StyleObservation Added", StringComparison.Ordinal)) addedStyles++;
                if (message.StartsWith("[UDT3] Core Completion Transaction Added", StringComparison.Ordinal)) completedTransactions++;
                if (message.StartsWith("[UDT3] Auto Boot Resume PASS", StringComparison.Ordinal) && message.Contains("NodeOperationsReapplied: False")) resumeNoReplayLogs++;
                if (message.StartsWith("[UDT3] Checkpoint Save PASS | Reason: ", StringComparison.Ordinal))
                { checkpointLogs++; lastCheckpointReason = message.Substring("[UDT3] Checkpoint Save PASS | Reason: ".Length).Split('|')[0].Trim(); }
            }
            if (message.StartsWith("[UDT3] MemoryTag Set | Operation: OP_C02_SET_NAMED_ZONE_COMPLETED |", StringComparison.Ordinal)) commonMemoryWrites++;
        }
        private static void Require(bool passed, string reason)
        { assertions++; if (!passed || firstError != null) throw new InvalidOperationException(reason + (firstError == null ? "" : " | Unity: " + firstError)); }
        private static string EvidenceDirectory()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int index = 0; index < args.Length - 1; index++) if (args[index] == "-registryEvidence") return VerifyEvidenceDirectory(args[index + 1]);
            throw new InvalidOperationException("Explicit fresh -registryEvidence is required.");
        }
        private static string VerifyEvidenceDirectory(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("Evidence directory is required.");
            string evidence = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (evidence.Equals(project, StringComparison.OrdinalIgnoreCase) || evidence.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Evidence must remain outside the isolated project.");
            return evidence;
        }
        private static string Markdown(Report report)
        {
            var text = new StringBuilder("# C02 Phase7 candidate Runtime 검증\n\n최신 C02 12경로·6결과, 정책 프로브8개, Save14. Production Import HOLD.\n\n");
            text.AppendLine("| 항목 | 실제 결과 |\n| --- | --- |");
            text.AppendLine("| 경로 / 결과 / 별도 정책 프로브 | " + report.routes + " / " + report.results + " / " + report.policyProbes + " |");
            text.AppendLine("| Assertion / disk resume | " + report.assertions + " / " + report.diskResumes + " |");
            text.AppendLine("| 정본 경로 resume / 별도 정책 probe resume | " + report.canonicalDiskResumes + " / " + report.policyDiskResumes + " |");
            text.AppendLine("| 실제 자동 checkpoint / 수동 Node snapshot / 중복 완료 재저장 probe | " + report.automaticCheckpoints + " / " + report.manualAuditSnapshots + " / " + report.idempotentCompletionCheckpoints + " |");
            text.AppendLine("| Source Node / Location 조회 / Presentation 조회 | " + report.declaredNodes + " / " + report.locationQueries + " / " + report.presentationQueries + " |");
            text.AppendLine("| Reference ERROR / GAP | " + report.candidateReferenceErrors + " / " + report.candidateReferenceGaps + " |");
            text.AppendLine("\n## 12경로\n\n| Branch | Job | Axis / Side | Depth | Result | 실제 재개 | C01 보존 |\n| --- | --- | --- | --- | --- | --- | --- |");
            foreach (RouteRow row in report.routeRows) text.AppendLine("| " + row.branch + " | " + row.jobId + " | " + row.axisId + "/" + row.sideId + " | " + row.depth + " | " + row.resultId + " | " + row.diskResumes + " | " + row.c01Preserved + " |");
            text.AppendLine("\n## 별도 경계·자발적 skip\n\n| 정책 | Method | 재주 | 기대 깊이 | 결과 |\n| --- | --- | --- | --- | --- |");
            foreach (ProbeRow row in report.probes) text.AppendLine("| " + row.name + " | " + row.styleChoiceId + " | " + row.craftValue + " | " + row.expectedDepth + " | " + row.resultId + " |");
            text.AppendLine("\n## 자동확정과 수동 Snapshot 전문\n\n| 정본 경로 / 정책 probe | Branch / Method | Node | 저장 근거 | 실제 Runtime reason | disk / resume 동일 | resume replay / 명시적 replay 상태 불변 |\n| --- | --- | --- | --- | --- | --- | --- |");
            foreach (CheckpointRow row in report.checkpoints) text.AppendLine("| " + row.scenario + " | " + row.branch + "/" + row.styleChoiceId + " | " + row.nodeId + " | " + row.origin + " | " + row.runtimeReason + " | " + row.diskLoadedStateEqual + "/" + row.resumedStateEqual + " | " + row.operationsReapplied + "/" + row.explicitReplayStateUnchanged + " |");
            text.AppendLine("\n## 원본 isolated Asset SHA\n\n| Asset | SHA-256 |\n| --- | --- |");
            foreach (RegistryInputHash hash in report.originalAssetHashes) text.AppendLine("| " + hash.path + " | " + hash.sha256 + " |");
            text.AppendLine("\n" + report.persistenceScope + "\n\n" + report.checkpointScope + "\n\n" + report.completionBridge + "\n\n" + report.unchangedScope + "\n\n" + report.regressionScope + "\n\n" + report.limitations);
            return text.ToString();
        }
    }
}
#endif
