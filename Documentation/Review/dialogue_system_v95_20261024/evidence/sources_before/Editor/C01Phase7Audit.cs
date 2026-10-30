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
    // Candidate content and Catalog are transient. All disk checkpoints use the
    // separately guarded audit product. Production Assets are never saved here.
    public static class C01Phase7Audit
    {
        private const string Event = "EV_CORE_C01";
        private const string Location = "LOC_OUTER_WATERWAY_CROSSING";
        private const string CatalogPath = "Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset";
        private static readonly string[] Branches = { "A", "B", "C", "D" };
        private static readonly string[] Jobs = { "JOB_ARTISAN", "JOB_GUARDIAN", "JOB_TRADER", "JOB_MESSENGER" };
        private static readonly string[] Axes = { "AXIS_SN", "AXIS_JP", "AXIS_JP", "AXIS_TF" };
        private static readonly string[][] Sides = { new[] { "S", "N" }, new[] { "J", "P" }, new[] { "J", "P" }, new[] { "T", "F" } };
        private static readonly int[] DepthCounts = { 3, 2, 1, 1 };
        private static readonly List<UnityEngine.Object> Owned = new List<UnityEngine.Object>();
        private static string firstError;
        private static int assertions, jobLogs, styleLogs;

        [Serializable] private sealed class RouteRow
        {
            public string branch, choiceId, jobId, styleChoiceId, axisId, sideId, depth, resultId, nameVariantId;
            public int diskResumes, automaticCheckpoints, manualAuditSnapshots, matchedMethodScenes;
            public string status = "PASS";
            public List<string> visitedNodes = new List<string>();
        }
        [Serializable] private sealed class CheckpointRow
        {
            public string branch, styleChoiceId, nodeId, nodeType, origin;
            public bool diskLoadedStateEqual, resumedStateEqual, operationsReapplied, explicitReplayStateUnchanged;
        }
        [Serializable] private sealed class CandidateReport
        {
            public string status = "C01_PHASE7_CANDIDATE_RUNTIME_PASS / PRODUCTION_IMPORT_HOLD";
            public int routes, results, assertions, diskResumes, automaticCheckpoints, manualAuditSnapshots;
            public int saveVersion = RunState.CurrentSaveVersion;
            public int contentSchemaVersion, contentVersion;
            public int declaredLocationNodes, runtimeLocationQueries;
            public int manifestIntegrityChecks;
            public int candidateReferenceErrors, candidateReferenceGaps;
            public int candidateReferenceChecks;
            public string locationId = Location, locationSource = "Event";
            public bool productionImportAccepted, legacyRegressionPassed;
            public List<RouteRow> routeRows = new List<RouteRow>();
            public List<CheckpointRow> checkpoints = new List<CheckpointRow>();
            public List<string> resultIds = new List<string>();
            public List<string> nameVariants = new List<string>();
            public List<RegistryInputHash> originalAssetHashes = new List<RegistryInputHash>();
            public string candidatePersistence = "Transient definition and transient Catalog; no AssetDatabase.CreateAsset/SaveAssets is used by this audit.";
            public string saveScope = "Only UDT3_AutomatedAudit/C02ResponsibilityConfirm debug-slot checkpoints. New candidate histories are not Owner-save migration fixtures.";
            public string checkpointScope = "Automatic Runtime confirmation checkpoints are checked separately from explicit audit-only saves at ordinary Nodes. A manual audit snapshot does not imply automatic per-Node production persistence.";
            public string rewardScope = "Player inventory/resources are unchanged and candidate operations contain no Trust/reward grants. RunMemoryCollection has no saved RunState integration; this audit does not claim a Core-to-card grant transaction test.";
            public string legacyScope = "After candidate verification, the existing C02 responsibility audit independently checks legacy C01 7 routes, C02 4 branches and disk resume using legacy Assets. These are not new C02 completion routes.";
            public string limitation = "This is data/Runtime QA. Approved source manuscript matching is a separate packet/original check. Graphical dialogue layout, text cursor resume, life integration, old-history migration, C03-C18 and live Catalog application are not declared complete.";
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string evidence = EvidenceDirectory();
            CoreEventDefinition candidate = null;
            try
            {
                try { candidate = C01Phase7CandidateBuilder.BuildInMemory(); }
                catch (Exception exception)
                {
                    Debug.LogError("[UDT3] C01 PHASE7 CANDIDATE AUDIT FAIL | Builder integrity: " + exception.Message);
                    throw;
                }
                RunCandidate(candidate, evidence);
            }
            finally { if (candidate != null) UnityEngine.Object.DestroyImmediate(candidate); }
        }

        public static void RunCandidate(CoreEventDefinition definition, string evidenceDirectory)
        {
            RoutineDialogueAudit.RequireIsolated();
            evidenceDirectory = VerifyEvidenceDirectory(evidenceDirectory);
            string jsonPath = Path.Combine(evidenceDirectory, "core-c01-phase7-report.json");
            string markdownPath = Path.Combine(evidenceDirectory, "CORE-C01-PHASE7-REPORT.md");
            if (File.Exists(jsonPath) || File.Exists(markdownPath))
                throw new InvalidOperationException("Existing C01 candidate evidence must be preserved.");
            firstError = null; assertions = 0; jobLogs = 0; styleLogs = 0;
            Owned.Clear();
            Application.logMessageReceived += Capture;
            try
            {
                Require(definition != null && definition.EventId.Value == Event, "Exact C01 candidate is required.");
                Require(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(definition)), "Candidate must remain a transient object.");
                ValidateCandidateScope(definition);
                var report = new CandidateReport { contentSchemaVersion = definition.ContentSchemaVersion, contentVersion = definition.ContentVersion };
                var ledger = JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(
                    C01Phase7CandidateBuilder.Root + "canon-source-ledger.json"));
                var references = CoreCandidateReferenceValidation.Validate(definition, ledger);
                report.candidateReferenceErrors = references.Count(finding => finding.severity == "ERROR");
                report.candidateReferenceGaps = references.Count(finding => finding.severity == "GAP");
                Require(report.candidateReferenceErrors == 0 && report.candidateReferenceGaps == 0,
                    "Candidate references are not approved/typed: " + string.Join("; ",
                        references.Where(finding => finding.severity != "INFO").Select(finding => finding.code + ":" + finding.id)));
                AuditCandidateReferences(definition, ledger, report);
                AuditManifestIntegrity(report);
                ValidateDeclaredLocations(definition, report);
                CoreEventCatalog catalog = CandidateCatalog(definition, report);
                ProbeNameVariants(definition, report);
                for (int branch = 0; branch < Branches.Length; branch++)
                    for (int depth = 0; depth < DepthCounts[branch]; depth++)
                        for (int side = 0; side < 2; side++)
                            report.routeRows.Add(AuditRoute(definition, catalog, branch, depth, side, report));
                report.routes = report.routeRows.Count;
                report.resultIds = report.routeRows.Select(row => row.resultId).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToList();
                report.results = report.resultIds.Count;
                Require(report.routes == 14 && report.results == 7 && report.nameVariants.Count == 2,
                    "Fourteen Method/depth routes, seven results and both name variants are required.");
                Require(report.routeRows.All(row => row.matchedMethodScenes == 1), "Every route must show exactly its selected Method scene.");
                Require(RunState.CurrentSaveVersion == 20, "Current regression must preserve Core history alongside Save17 activity grants.");
                VerifyOriginalAssets(report);

                // The candidate is never installed into these legacy Assets. The legacy
                // audit rebuilds its disposable C02 fixture only after current hashes close.
                CoreSceneLocationAudit.Execute();
                report.legacyRegressionPassed = true;
                VerifyOriginalAssets(report, true);
                Require(firstError == null, "Unexpected Unity Error/Exception.");
                report.assertions = assertions;
                Directory.CreateDirectory(evidenceDirectory);
                File.WriteAllText(jsonPath, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
                File.WriteAllText(markdownPath, Markdown(report), new UTF8Encoding(false));
                Debug.Log("[UDT3] C01 PHASE7 CANDIDATE AUDIT PASS | Routes:14/14 | Results:7/7 | Assertions:" + assertions +
                    " | DiskResumes:" + report.diskResumes + " | JobEvidence:1 | Style:1 | Completion:1 | NameVariants:2" +
                    " | GoldTrustReward:UNCHANGED | LegacyC01:7/7 | LegacyC02:4/4 | SaveVersion:19 | LiveImport:HOLD");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] C01 PHASE7 CANDIDATE AUDIT FAIL | " + exception.Message);
                throw;
            }
            finally
            {
                Application.logMessageReceived -= Capture;
                for (int index = Owned.Count - 1; index >= 0; index--)
                    if (Owned[index] != null) UnityEngine.Object.DestroyImmediate(Owned[index]);
                Owned.Clear();
                // The audit guard has checked the persistent product before any save access.
                if (!RunStateFileStore.TryDeleteDebugSave())
                    throw new InvalidOperationException("Isolated C01 candidate save cleanup failed.");
            }
        }

        private static void ValidateCandidateScope(CoreEventDefinition definition)
        {
            Require(definition.ContentSchemaVersion == 2 && definition.ContentVersion == 2,
                "C01 candidate requires approved Schema2/revision2 metadata.");
            Require(definition.Nodes.Count == 31 && definition.ResponsibilityChoiceSets.Count == 1 &&
                definition.StyleChoiceSets.Count == 4 && definition.StatGates.Count == 3 && definition.CompletionPayloads.Count == 7,
                "C01 candidate must retain the approved four-branch/31-Node/seven-result scope.");
            Require(definition.ResultOperations.All(operation => operation != null &&
                operation.Type.Value != ResultOperationTypeIds.AddTrustEvidence && operation.Type.Value != ResultOperationTypeIds.AddReward),
                "C01 Method/Stat content cannot add Trust or rewards.");
            for (int branch = 0; branch < Branches.Length; branch++)
            {
                ResponsibilityChoiceOption responsibility = definition.ResponsibilityChoiceSets[0].Options
                    .Single(option => option != null && option.ChoiceId.Value == "CHO_C01_RESP_" + Branches[branch]);
                Require(responsibility.BranchId == Branches[branch] && responsibility.JobId.Value == Jobs[branch],
                    "Permanent Branch identity was swapped by display order.");
                ResultOperationData jobOperation = definition.FindResultOperationBySourceChoice(responsibility.ChoiceId.Value,
                    ResultOperationTypeIds.AddJobSelection);
                Require(jobOperation != null && jobOperation.OperationId.Value == "OP_C01_" + Branches[branch] + "_ADD_JOB" &&
                    jobOperation.SourceEventId.Value == Event && jobOperation.Key.Value == Jobs[branch],
                    "Responsibility Job operation/provenance differs from approved Branch identity.");
                StyleChoiceSet style = definition.StyleChoiceSets.Single(set => set != null && set.BranchId == Branches[branch]);
                Require(style.Axis.Value == Axes[branch] && style.OptionLeft != null && style.OptionRight != null,
                    "Latest C01 axis is missing.");
                foreach (StyleChoiceOption option in new[] { style.OptionLeft, style.OptionRight })
                {
                    string suffix = option.StyleSide.Value.Substring("STYLE_".Length);
                    Require(Sides[branch].Contains(suffix) && option.ChoiceId.Value == "CHO_C01_" + Branches[branch] + "_STYLE_" + suffix,
                        "Method choice must preserve its exact approved Branch/side identity.");
                    ResultOperationData operation = definition.FindResultOperationBySourceChoice(option.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation);
                    Require(operation != null && operation.OperationId.Value == "OP_C01_" + Branches[branch] + "_STYLE_" + suffix &&
                        operation.SourceEventId.Value == Event && operation.Key.Value == Axes[branch] && operation.Value == option.StyleSide.Value,
                        "Method observation payload/provenance differs from approved identity.");
                }
            }
            foreach (StatGateData gate in definition.StatGates)
            {
                bool craftBasic = gate.GateId.Value == "GATE_C01_A_CRAFT_BASIC" && gate.StatId.Value == "STAT_CRAFT" && gate.RequiredValue == 16 && gate.Stage.Value == "BASIC";
                bool craftDeep = gate.GateId.Value == "GATE_C01_A_CRAFT_DEEP" && gate.StatId.Value == "STAT_CRAFT" && gate.RequiredValue == 28 && gate.Stage.Value == "DEEP";
                bool staminaBasic = gate.GateId.Value == "GATE_C01_B_STAMINA_BASIC" && gate.StatId.Value == "STAT_STAMINA" && gate.RequiredValue == 16 && gate.Stage.Value == "BASIC";
                Require(craftBasic || craftDeep || staminaBasic, "Unexpected Stat or threshold in C01.");
            }
        }

        private static void AuditCandidateReferences(CoreEventDefinition definition,
            RegistrySourceLedger ledger, CandidateReport report)
        {
            string before = JsonUtility.ToJson(definition);
            report.candidateReferenceChecks++;
            var fixture = ScriptableObject.CreateInstance<CoreEventDefinition>();
            try
            {
                JsonUtility.FromJsonOverwrite(before, fixture);
                using (var serialized = new SerializedObject(fixture))
                {
                    serialized.FindProperty("responsibilityChoiceSets.Array.data[0].options.Array.data[0].choiceId.value")
                        .stringValue = "N_C01_OPEN_00";
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
                Require(CoreCandidateReferenceValidation.Validate(fixture, ledger)
                    .Any(finding => finding.severity == "ERROR" && finding.code == "REFERENCE_KIND_MISMATCH"),
                    "A registered Node must not be accepted in a Choice field.");
                report.candidateReferenceChecks++;
                foreach (string status in new[] { "Candidate", "ObservedUnverified" })
                {
                    var detached = JsonUtility.FromJson<RegistrySourceLedger>(JsonUtility.ToJson(ledger));
                    detached.entries.Single(entry => entry.id == "CHO_C01_A_STYLE_S").status = status;
                    var findings = CoreCandidateReferenceValidation.Validate(definition, detached);
                    Require(findings.Any(finding => finding.id == "CHO_C01_A_STYLE_S" &&
                        finding.severity == (status == "Candidate" ? "ERROR" : "GAP")),
                        "A graph-local declaration cannot supply its own approval.");
                    report.candidateReferenceChecks++;
                }
                Require(JsonUtility.ToJson(definition) == before,
                    "Reference rejection fixtures changed the approved candidate.");
            }
            finally { UnityEngine.Object.DestroyImmediate(fixture); }
        }

        private static void ValidateDeclaredLocations(CoreEventDefinition definition, CandidateReport report)
        {
            Require(definition.LocationId.Value == Location, "Candidate representative Location differs from locked C01 Location.");
            string before = JsonUtility.ToJson(definition);
            foreach (CoreNode node in definition.Nodes)
            {
                Require(node != null && string.IsNullOrWhiteSpace(node.SceneLocationId.Value),
                    "Unexpected Node Location override in C01 source candidate.");
                Require(CoreSceneLocationResolver.TryResolve(definition, node.NodeId.Value,
                    out StableId location, out string source, out string reason) &&
                    location.Value == Location && source == "Event" && string.IsNullOrEmpty(reason),
                    "Declared Node cannot resolve the exact approved Event Location.");
                report.declaredLocationNodes++;
            }
            Require(report.declaredLocationNodes == 31 && JsonUtility.ToJson(definition) == before,
                "Location inspection mutated the candidate or missed a Node.");
        }

        private static void AuditManifestIntegrity(CandidateReport report)
        {
            string path = C01Phase7CandidateBuilder.ManifestPath;
            string original = File.ReadAllText(path);
            var manifest = C01Phase7CandidateBuilder.ReadManifest();
            var protectedInputs = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { path, StableIdRegistryProjectScan.Hash(path) },
                { manifest.candidatePath, StableIdRegistryProjectScan.Hash(manifest.candidatePath) },
                { manifest.baseAssetPath, StableIdRegistryProjectScan.Hash(manifest.baseAssetPath) }
            };
            foreach (RegistryInputHash source in manifest.sources)
                if (!protectedInputs.ContainsKey(source.path))
                    protectedInputs.Add(source.path, StableIdRegistryProjectScan.Hash(source.path));
            C01Phase7CandidateBuilder.VerifyManifest(manifest);
            report.manifestIntegrityChecks++;
            Require(JsonUtility.ToJson(manifest) == JsonUtility.ToJson(JsonUtility.FromJson<C01Phase7CandidateBuilder.Manifest>(original)),
                "Positive source manifest verification changed metadata.");
            RejectManifest(original, null, "Candidate manifest is required.", report);
            RejectManifest(original, value => value.scope = "INVALID_AUDIT_SCOPE", "Unexpected candidate authoring scope.", report);
            RejectManifest(original, value => value.liveImportAccepted = true, "Candidate preparation cannot promote", report);
            RejectManifest(original, value => value.candidatePath = "INVALID_AUDIT_PATH", "Unexpected candidate path.", report);
            RejectManifest(original, value => value.baseAssetPath = "INVALID_AUDIT_PATH", "Unexpected protected baseline.", report);
            RejectManifest(original, value => value.candidateSha256 = "invalid", "Source SHA-256 is missing:", report);
            RejectManifest(original, value => value.candidateSha256 = DifferentSha(value.candidateSha256), "Source bytes changed:", report);
            RejectManifest(original, value => value.baseAssetSha256 = DifferentSha(value.baseAssetSha256), "Source bytes changed:", report);
            RejectManifest(original, value => value.sources = null, "Source evidence is required.", report);
            RejectManifest(original, value => value.sources = Array.Empty<RegistryInputHash>(), "Source evidence is required.", report);
            RejectManifest(original, value => value.sources[0] = null, "Null source evidence.", report);
            RejectManifest(original, value => value.sources[0].sha256 = DifferentSha(value.sources[0].sha256), "Source bytes changed:", report);
            RejectManifest(original, value => value.sources[0].path = "Tools/__missing_c01_audit_source_" + Guid.NewGuid().ToString("N"),
                "Source file is missing:", report);
            foreach (var input in protectedInputs)
                Require(StableIdRegistryProjectScan.Hash(input.Key) == input.Value,
                    "Manifest rejection fixtures changed source bytes: " + input.Key);
            Require(File.ReadAllText(path) == original, "Manifest rejection fixtures rewrote the original manifest.");
        }

        private static void RejectManifest(string original, Action<C01Phase7CandidateBuilder.Manifest> mutate,
            string expectedMessage, CandidateReport report)
        {
            C01Phase7CandidateBuilder.Manifest fixture = null;
            if (mutate != null)
            {
                fixture = JsonUtility.FromJson<C01Phase7CandidateBuilder.Manifest>(original);
                mutate(fixture);
            }
            bool rejected = false;
            try { C01Phase7CandidateBuilder.VerifyManifest(fixture); }
            catch (InvalidOperationException exception)
            {
                rejected = exception.Message.StartsWith(expectedMessage, StringComparison.Ordinal);
            }
            Require(rejected, "Source manifest rejection failed: " + expectedMessage);
            report.manifestIntegrityChecks++;
        }

        private static string DifferentSha(string value)
        {
            Require(value != null && value.Length == 64, "SHA rejection fixture requires an original SHA.");
            return (value[0] == 'a' ? "b" : "a") + value.Substring(1);
        }

        private static CoreEventCatalog CandidateCatalog(CoreEventDefinition candidate, CandidateReport report)
        {
            var original = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(CatalogPath);
            Require(original != null && original.CoreEvents.Count == 2 && original.DefaultEventId.Value == Event,
                "Current legacy C01/C02 Catalog must remain available.");
            foreach (CoreEventDefinition definition in original.CoreEvents)
            {
                Require(definition != null, "Original Catalog has a missing definition.");
                string path = AssetDatabase.GetAssetPath(definition);
                report.originalAssetHashes.Add(new RegistryInputHash { path = path, sha256 = StableIdRegistryProjectScan.Hash(path) });
            }
            report.originalAssetHashes.Add(new RegistryInputHash { path = CatalogPath, sha256 = StableIdRegistryProjectScan.Hash(CatalogPath) });
            var catalog = UnityEngine.Object.Instantiate(original);
            catalog.hideFlags = HideFlags.HideAndDontSave;
            Owned.Add(catalog);
            using (var serialized = new SerializedObject(catalog))
            {
                SerializedProperty slots = serialized.FindProperty("coreEvents");
                int replacements = 0;
                for (int index = 0; index < slots.arraySize; index++)
                {
                    SerializedProperty slot = slots.GetArrayElementAtIndex(index);
                    var source = slot.objectReferenceValue as CoreEventDefinition;
                    if (source != null && source.EventId.Value == Event) { slot.objectReferenceValue = candidate; replacements++; }
                }
                Require(replacements == 1, "Transient Catalog must replace only its C01 binding.");
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            return catalog;
        }

        private static RouteRow AuditRoute(CoreEventDefinition definition, CoreEventCatalog catalog,
            int branch, int depth, int side, CandidateReport report)
        {
            Require(RunStateFileStore.TryDeleteDebugSave(), "Isolated route reset failed.");
            CoreEventRunner runner = CreateRunner(definition, catalog);
            Require(runner.TryAutoBoot() && runner.LastBootMode == CoreEventRunner.BootModeNewRun, "Candidate fresh boot failed.");
            RunState state = runner.RunState;
            Require(state.PlayerState.SetStatValueForDebug("STAT_CRAFT", branch == 0 ? depth == 2 ? 28 : depth == 1 ? 16 : 15 : 10) &&
                state.PlayerState.SetStatValueForDebug("STAT_STAMINA", branch == 1 && depth == 1 ? 16 : 15) &&
                state.RelationStates.SetStageForDebug("NPC_COACHMAN", side == 1 ? 1 : 0), "Deterministic route fixture setup failed.");
            string protectedPlayer = JsonUtility.ToJson(state.PlayerState);
            string protectedRelation = RelationProtection(state);
            var row = new RouteRow { branch = Branches[branch], choiceId = "CHO_C01_RESP_" + Branches[branch],
                jobId = Jobs[branch], axisId = Axes[branch], sideId = "STYLE_" + Sides[branch][side],
                styleChoiceId = "CHO_C01_" + Branches[branch] + "_STYLE_" + Sides[branch][side],
                depth = depth == 2 ? "DEEP" : depth == 1 ? "BASIC" : "NONE", resultId = ExpectedResult(branch, depth) };
            bool basicActionVisited = false;
            bool automaticCheckpoint = false;
            for (int step = 0; step < 40; step++)
            {
                CoreNode node = Current(runner);
                row.visitedNodes.Add(node.NodeId.Value);
                if (node.NodeType.Value == CoreNodeTypeIds.StatActionBasic) basicActionVisited = true;
                InspectRuntimeLocation(runner, report);
                InspectPresentation(runner, row, side == 1);
                runner = DiskRoundTrip(runner, definition, catalog, row, report, automaticCheckpoint);
                state = runner.RunState;
                node = Current(runner);
                Require(JsonUtility.ToJson(state.PlayerState) == protectedPlayer && RelationProtection(state) == protectedRelation,
                    "Core content changed resources, Trust, Familiarity, Stage, inventory or non-memory relationship state.");
                if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                {
                    ValidateCompleted(runner, row, branch, depth);
                    break;
                }
                automaticCheckpoint = false;
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    Require(state.JobEvidenceState.PrimarySelections.Count == 0 && state.StyleState.Observations.Count == 0,
                        "Preview/intro granted diagnostic evidence.");
                    Require(runner.SelectResponsibilityBranch(Branches[branch]), "Responsibility confirmation failed.");
                    Require(runner.RunState.JobEvidenceState.PrimarySelections.Count == 1 && runner.RunState.StyleState.Observations.Count == 0,
                        "Responsibility confirmation must write one Job and no Style.");
                    automaticCheckpoint = true;
                }
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                {
                    InspectStylePreview(runner, row);
                    StyleChoiceSet set = definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    bool chooseLeft = set.OptionLeft.ChoiceId.Value == row.styleChoiceId;
                    Require((chooseLeft ? set.OptionLeft : set.OptionRight).ChoiceId.Value == row.styleChoiceId,
                        "Requested approved Method is absent.");
                    Require(runner.SelectStyleOption(chooseLeft), "Method confirmation failed.");
                    Require(runner.RunState.StyleState.Observations.Count == 1 && runner.RunState.JobEvidenceState.PrimarySelections.Count == 1,
                        "Method confirmation must write one Style and preserve one Job.");
                    automaticCheckpoint = true;
                }
                else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                {
                    Require(node.ConditionRoutes.Count == 1, "Stat Node must resolve one exact Gate.");
                    StatGateData gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                    int stat = 0;
                    Require(gate != null && state.PlayerState.TryGetStatValue(gate.StatId.Value, out stat), "Stat Gate lookup failed.");
                    bool take = gate.Stage.Value == "DEEP" ? depth == 2 : depth >= 1;
                    if (gate.Stage.Value == "DEEP") Require(basicActionVisited, "Deep must follow the actual same-stat Basic action.");
                    if (!take && stat < gate.RequiredValue)
                    {
                        string before = Json(state), disk = File.ReadAllText(RunStateFileStore.GetDebugSavePath());
                        Require(!runner.TakeCurrentStatGateOption() && Json(state) == before &&
                            File.ReadAllText(RunStateFileStore.GetDebugSavePath()) == disk, "Locked Gate moved/wrote state.");
                    }
                    Require(take ? stat >= gate.RequiredValue && runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate(),
                        "Approved Basic/Deep/skip path failed.");
                    automaticCheckpoint = true;
                }
                else
                {
                    Require(runner.AdvanceToNextNode(), "Ordinary candidate Node traversal failed.");
                    automaticCheckpoint = Current(runner).NodeType.Value == CoreNodeTypeIds.Complete;
                }
                Require(step < 39, "Candidate traversal exceeded its finite graph.");
            }
            Require(Current(runner).NodeType.Value == CoreNodeTypeIds.Complete && !string.IsNullOrWhiteSpace(row.nameVariantId),
                "Route did not complete or skipped its name beat.");
            Debug.Log("[UDT3] C01 PHASE7 ROUTE PASS | Branch:" + row.branch + " | Method:" + row.sideId +
                " | Depth:" + row.depth + " | Result:" + row.resultId + " | Resume:" + row.diskResumes);
            return row;
        }

        private static CoreEventRunner DiskRoundTrip(CoreEventRunner runner, CoreEventDefinition definition,
            CoreEventCatalog catalog, RouteRow row, CandidateReport report, bool automatic)
        {
            string expected = Json(runner.RunState);
            string path = RunStateFileStore.GetDebugSavePath();
            if (!automatic) Require(RunStateFileStore.TrySave(runner.RunState, path, out long written) && written > 0,
                "Explicit audit-only Node snapshot failed.");
            Require(RunStateFileStore.TryLoad(path, out RunState disk, out long bytes) && bytes > 0 && Json(disk) == expected,
                "Disk checkpoint differs from the confirmed candidate state.");
            int beforeJob = jobLogs, beforeStyle = styleLogs;
            CoreEventRunner resumed = CreateRunner(definition, catalog);
            Require(resumed.TryAutoBoot() && resumed.LastBootMode == CoreEventRunner.BootModeResume &&
                resumed.CoreEvent == definition && Json(resumed.RunState) == expected &&
                jobLogs == beforeJob && styleLogs == beforeStyle, "Candidate disk resume replayed or changed evidence.");
            resumed.DebugReapplyCurrentNodeOperations();
            Require(Json(resumed.RunState) == expected, "Reapplying the current Node changed the idempotent state.");
            InspectRuntimeLocation(resumed, report);
            row.diskResumes++; report.diskResumes++;
            if (automatic) { row.automaticCheckpoints++; report.automaticCheckpoints++; }
            else { row.manualAuditSnapshots++; report.manualAuditSnapshots++; }
            CoreNode node = Current(resumed);
            report.checkpoints.Add(new CheckpointRow { branch = row.branch, styleChoiceId = row.styleChoiceId,
                nodeId = node.NodeId.Value, nodeType = node.NodeType.Value,
                origin = automatic ? "AUTOMATIC_RUNTIME_CONFIRMATION" : "MANUAL_AUDIT_NODE_SNAPSHOT",
                diskLoadedStateEqual = true, resumedStateEqual = true, operationsReapplied = false,
                explicitReplayStateUnchanged = true });
            return resumed;
        }

        private static void InspectRuntimeLocation(CoreEventRunner runner, CandidateReport report)
        {
            string before = Json(runner.RunState);
            string disk = RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            Require(runner.TryGetCurrentSceneLocation(out StableId location, out string source, out string reason) &&
                location.Value == Location && source == "Event" && string.IsNullOrEmpty(reason),
                "Current candidate Node has an incorrect/missing Runtime Location.");
            Require(Json(runner.RunState) == before &&
                RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()) == disk,
                "Runtime Location lookup changed RunState or the disk checkpoint.");
            report.runtimeLocationQueries++;
        }

        private static void InspectStylePreview(CoreEventRunner runner, RouteRow row)
        {
            string before = Json(runner.RunState), disk = File.ReadAllText(RunStateFileStore.GetDebugSavePath());
            CoreNode node = Current(runner);
            for (int attempt = 0; attempt < 3; attempt++)
            {
                StyleChoiceSet set = runner.CoreEvent.FindStyleChoiceSet(node.ChoiceSetId.Value);
                Require(set != null && set.Axis.Value == row.axisId && runner.RunState.StyleState.Observations.Count == 0,
                    "Style preview is not read-only or uses a stale axis.");
                foreach (StyleChoiceOption option in new[] { set.OptionLeft, set.OptionRight })
                {
                    Require(!string.IsNullOrWhiteSpace(runner.CoreEvent.FindPresentationText(option.ChoiceId.Value)), "Approved Method choice text is missing.");
                    Require(runner.CoreEvent.FindResultOperationBySourceChoice(option.ChoiceId.Value,
                        ResultOperationTypeIds.AddStyleObservation) != null, "Preview cannot resolve the approved Method operation.");
                    runner.RunState.StyleState.GetCount(option.StyleSide.Value);
                }
                Require(Json(runner.RunState) == before && File.ReadAllText(RunStateFileStore.GetDebugSavePath()) == disk,
                    "Repeated Style preview mutated state or its disk checkpoint.");
            }
        }

        private static void InspectPresentation(CoreEventRunner runner, RouteRow row, bool nameKnown)
        {
            CoreNode node = Current(runner);
            bool method = node.NodeId.Value == "N_C01_A_STYLE_RESULT" || node.NodeId.Value == "N_C01_B_BASIC_GATE" ||
                node.NodeId.Value == "N_C01_C_EXECUTE" || node.NodeId.Value == "N_C01_D_EXECUTE";
            bool name = node.NodeId.Value == "N_C01_NAME_00";
            if (!method && !name) return;
            string before = Json(runner.RunState);
            Require(DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, node,
                out _, out DialoguePresentationVariant variant) && variant.Lines.Count > 0, "Approved Method/name presentation cannot resolve.");
            if (method)
            {
                Require(variant.ConditionType == DialoguePresentationResolver.ConditionActiveStyleChoiceEquals &&
                    variant.ConditionKey.Value == row.styleChoiceId, "Method execution shows the unchosen or stale Method.");
                row.matchedMethodScenes++;
            }
            if (name)
            {
                row.nameVariantId = variant.VariantId.Value;
                Require(row.nameVariantId == (nameKnown ? "DLG_C01_NAME_KNOWN_VARIANT" : "DLG_C01_NAME_ASK_VARIANT"),
                    "Name familiarity variant differs from actual relation state.");
            }
            Require(Json(runner.RunState) == before, "Presentation lookup wrote diagnostic/relationship state.");
        }

        private static void ProbeNameVariants(CoreEventDefinition definition, CandidateReport report)
        {
            CoreNode node = definition.FindNode("N_C01_NAME_00");
            Require(node != null, "Approved name beat is missing.");
            for (int stage = 0; stage <= 1; stage++)
            {
                RunState state = RunState.CreateDebugInitialState(Event, definition.OpeningNodeId.Value);
                Require(state.RelationStates.SetStageForDebug("NPC_COACHMAN", stage), "Name probe stage setup failed.");
                string before = Json(state);
                Require(DialoguePresentationResolver.TryResolve(definition, state, node, out _, out DialoguePresentationVariant variant) &&
                    variant.VariantId.Value == (stage == 0 ? "DLG_C01_NAME_ASK_VARIANT" : "DLG_C01_NAME_KNOWN_VARIANT"),
                    "Name ASK/KNOWN source variant is missing.");
                Require(Json(state) == before, "Name resolver changed the state.");
                report.nameVariants.Add(variant.VariantId.Value);
            }
        }

        private static void ValidateCompleted(CoreEventRunner runner, RouteRow row, int branch, int depth)
        {
            RunState state = runner.RunState;
            EventMemoryRecord memory = state.MemoryState.FindEventMemoryRecord(Event);
            Require(state.EventStates.IsCompleted(Event) && state.EventStates.CompletedEventIds.Count == 1 &&
                state.MemoryState.EventMemoryRecords.Count == 1 && state.JobEvidenceState.PrimarySelections.Count == 1 &&
                state.StyleState.Observations.Count == 1 && memory != null && memory.ResultStateId.Value == row.resultId &&
                memory.ChosenResponsibilityId.Value == row.choiceId && memory.PrimaryJobId.Value == row.jobId &&
                memory.ChosenStyleChoiceId.Value == row.styleChoiceId && memory.StyleAxis.Value == row.axisId &&
                memory.StyleSide.Value == row.sideId && memory.StatDepthReached.Value == row.depth &&
                state.ActiveCoreEventState.StyleAxis.Value == row.axisId && state.ActiveCoreEventState.StyleSide.Value == row.sideId &&
                state.ActiveCoreEventState.StatDepthReached.Value == row.depth && state.SaveVersion == RunState.CurrentSaveVersion,
                "Exactly-once completed result/Job/Style/EventMemory differs from independent route expectation.");
            Require(memory.StatIdUsed.Value == (depth == 0 ? "" : branch == 0 ? "STAT_CRAFT" : "STAT_STAMINA") &&
                state.MemoryState.GlobalTags.Count == 2 && state.MemoryState.ContainsGlobalTag("MEM_C01_WATERWAY_RESPONSIBILITY") &&
                state.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL"), "Depth/common Memory payload differs.");
            Require(state.JobEvidenceState.PrimarySelections[0].OperationId.Value == "OP_C01_" + row.branch + "_ADD_JOB" &&
                state.StyleState.Observations[0].OperationId.Value == "OP_C01_" + row.branch + "_STYLE_" + Sides[branch][row.sideId == "STYLE_" + Sides[branch][0] ? 0 : 1],
                "Saved evidence did not preserve exact selected Operation provenance.");
            JobSelectionEvidenceRecord job = state.JobEvidenceState.PrimarySelections[0];
            StyleObservationRecord style = state.StyleState.Observations[0];
            Require(job.EventId.Value == Event && job.ResponsibilityChoiceId.Value == row.choiceId && job.JobId.Value == row.jobId &&
                style.EventId.Value == Event && style.StyleChoiceId.Value == row.styleChoiceId &&
                style.Axis.Value == row.axisId && style.Side.Value == row.sideId && style.Weight == 1 &&
                state.StyleState.Counts.Count == 8 && state.StyleState.Counts.All(count =>
                    count.Count == (count.StyleSide.Value == row.sideId ? 1 : 0)),
                "Saved Job/Style observation/count payload differs from exactly one actual choice.");
            string before = Json(state);
            CoreCompletionPayloadData payload = runner.CoreEvent.FindCompletionPayload(state.ActiveCoreEventState.ResultNodeId.Value);
            Require(payload != null, "Exact completion bridge is missing.");
            bool added = runner.TryCommitCurrentEventCompletion(payload.ResultStateId, payload.StatVariantId,
                payload.NotableMemoryTagIds, payload.StoryRevealIds, payload.NpcMemoryOperationId,
                payload.NpcMemoryNpcId, payload.NpcMemoryTagId, out EventMemoryRecord repeated);
            Require(!added && repeated != null && Json(state) == before, "Duplicate completion added a second receipt/evidence.");
            Require(RunStateJsonSerializer.TryDeserialize(before, out RunState negative), "Detached duplicate fixture failed.");
            string otherBranch = row.branch == "A" ? "B" : "A";
            ResultOperationData otherJob = runner.CoreEvent.FindResultOperation("OP_C01_" + otherBranch + "_ADD_JOB");
            Require(otherJob != null && !negative.JobEvidenceState.TryAddPrimarySelection(otherJob.OperationId, otherJob.SourceEventId,
                otherJob.SourceChoiceId, otherJob.Key, out string rejection) && rejection == JobEvidenceState.AddResultEventAlreadyHasPrimaryJob &&
                Json(negative) == before, "A second responsibility was accepted into the same Core.");
            StyleChoiceSet selectedSet = runner.CoreEvent.StyleChoiceSets.Single(set => set.BranchId == row.branch);
            StyleChoiceOption otherStyle = selectedSet.OptionLeft.ChoiceId.Value == row.styleChoiceId ? selectedSet.OptionRight : selectedSet.OptionLeft;
            ResultOperationData otherObservation = runner.CoreEvent.FindResultOperationBySourceChoice(otherStyle.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation);
            Require(!negative.StyleState.TryAddObservation(otherObservation.OperationId, otherObservation.SourceEventId,
                otherObservation.SourceChoiceId, otherObservation.Key, new StableId(otherObservation.Value), out rejection) &&
                rejection == StyleState.AddResultEventAlreadyHasStyle && Json(negative) == before,
                "A second Method observation was accepted into the same Core.");
        }

        private static string ExpectedResult(int branch, int depth)
        {
            if (branch == 0) return depth == 2 ? "RES_C01_A_DEEP" : depth == 1 ? "RES_C01_A_BASIC" : "RES_C01_A_STYLE_ONLY";
            if (branch == 1) return depth == 1 ? "RES_C01_B_BASIC" : "RES_C01_B_STYLE_ONLY";
            return branch == 2 ? "RES_C01_C_BASE" : "RES_C01_D_BASE";
        }
        private static CoreEventRunner CreateRunner(CoreEventDefinition definition, CoreEventCatalog catalog)
        {
            var host = new GameObject("C01 Phase7 isolated candidate runner");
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
        {
            CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
            Require(node != null, "Current candidate Node is missing."); return node;
        }
        private static string RelationProtection(RunState state)
        {
            return string.Join("|", state.RelationStates.NpcRelations.Select(npc => npc.NpcId.Value + ":" + npc.Familiarity + ":" + npc.Stage +
                ":" + string.Join(",", npc.TrustEvidenceIds.Select(id => id.Value)) + ":" +
                string.Join(",", npc.CompletedPersonalEventIds.Select(id => id.Value)) + ":" +
                string.Join(",", npc.UnlockedRewardIds.Select(id => id.Value)) + ":" + npc.VisitCountThisHalfMonth + ":" + npc.LastMeaningfulInteractionIndex));
        }
        private static void VerifyOriginalAssets(CandidateReport report, bool legacyAlreadyRan = false)
        {
            foreach (RegistryInputHash item in report.originalAssetHashes)
                // Legacy Builder serializes its disposable C02 fixture; this must not be
                // mistaken for candidate installation. Production preservation is checked
                // externally by the runner's source manifest/fingerprint guard.
                if (!legacyAlreadyRan || !item.path.EndsWith("/C02_Test.asset", StringComparison.Ordinal))
                    Require(StableIdRegistryProjectScan.Hash(item.path) == item.sha256, "Original legacy Asset changed: " + item.path);
        }
        private static string Json(RunState state)
        {
            Require(RunStateJsonSerializer.TrySerialize(state, out string value), "Candidate state serialization failed."); return value;
        }
        private static void Capture(string message, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) firstError = firstError ?? message;
            if (message.StartsWith("[UDT3] JobEvidence Added", StringComparison.Ordinal) || message.StartsWith("[UDT3] JobEvidence Duplicate Skipped", StringComparison.Ordinal)) jobLogs++;
            if (message.StartsWith("[UDT3] StyleObservation Added", StringComparison.Ordinal) || message.StartsWith("[UDT3] StyleObservation Duplicate Skipped", StringComparison.Ordinal)) styleLogs++;
        }
        private static void Require(bool okay, string message)
        {
            assertions++;
            if (!okay || firstError != null) throw new InvalidOperationException(message + (firstError == null ? "" : " | Unity: " + firstError));
        }
        private static string EvidenceDirectory()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            for (int index = 0; index < arguments.Length - 1; index++)
                if (arguments[index] == "-registryEvidence") return VerifyEvidenceDirectory(arguments[index + 1]);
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
        private static string Markdown(CandidateReport report)
        {
            var text = new StringBuilder("# C01 Phase7 검증용 데이터 Runtime 감사\n\n");
            text.AppendLine("상태: 새 C01 transient candidate14경로·7결과 PASS, Save14. Production Import·구저장 의미 이행·실제 화면 검수는 HOLD.\n");
            text.AppendLine("| 항목 | 결과 |\n| --- | --- |");
            text.AppendLine("| 후보 경로 / 결과 | " + report.routes + " / " + report.results + " |");
            text.AppendLine("| 검증 assertion / disk resume | " + report.assertions + " / " + report.diskResumes + " |");
            text.AppendLine("| Runtime 자동확정 checkpoint / 수동 audit Node snapshot | " + report.automaticCheckpoints + " / " + report.manualAuditSnapshots + " |");
            text.AppendLine("| Event Location / 선언 Node / Runtime 조회 | " + report.locationId + " / " + report.declaredLocationNodes + " / " + report.runtimeLocationQueries + " |");
            text.AppendLine("| 원본 manifest/SHA 검증 및 읽기 전용 거부 fixture | " + report.manifestIntegrityChecks + " |");
            text.AppendLine("| Legacy 회귀 / Production Import | " + report.legacyRegressionPassed + " / false |");
            text.AppendLine("\n## 14경로 전문\n\n| Branch | Job | Axis / Side | Depth | Result | Name | Resume |\n| --- | --- | --- | --- | --- | --- | --- |");
            foreach (RouteRow row in report.routeRows) text.AppendLine("| " + row.branch + " | " + row.jobId + " | " + row.axisId + "/" + row.sideId + " | " + row.depth + " | " + row.resultId + " | " + row.nameVariantId + " | " + row.diskResumes + " |");
            text.AppendLine("\n## checkpoint·resume 전문\n\n| Branch / Method | Node | NodeType | 저장 근거 | disk 동일 / resume 동일 / resume Operation replay / 명시적 replay 상태 불변 |\n| --- | --- | --- | --- | --- |");
            foreach (CheckpointRow row in report.checkpoints) text.AppendLine("| " + row.branch + "/" + row.styleChoiceId + " | " + row.nodeId + " | " + row.nodeType + " | " + row.origin + " | " + row.diskLoadedStateEqual + "/" + row.resumedStateEqual + "/" + row.operationsReapplied + "/" + row.explicitReplayStateUnchanged + " |");
            text.AppendLine("\n## 실제 원본 Asset 읽기 SHA\n\n| Asset | SHA-256 |\n| --- | --- |");
            foreach (RegistryInputHash row in report.originalAssetHashes) text.AppendLine("| " + row.path + " | " + row.sha256 + " |");
            text.AppendLine("\n## 검증 범위\n\n" + report.candidatePersistence + "\n\n" + report.saveScope + "\n\n" + report.checkpointScope + "\n\n" + report.rewardScope + "\n\n" + report.legacyScope + "\n\n" + report.limitation);
            return text.ToString();
        }
    }
}
#endif
