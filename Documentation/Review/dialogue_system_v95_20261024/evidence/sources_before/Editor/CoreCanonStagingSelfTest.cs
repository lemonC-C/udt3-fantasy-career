#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace UDT3.EditorTools
{
    // These in-memory names and approval claims are technical fixtures, never game canon.
    // No production asset, Runtime state, registry file or Save is created by this suite.
    public static class CoreCanonStagingSelfTest
    {
        private sealed class Fixture
        {
            public CoreCanonStagingManifest manifest;
            public RegistrySourceLedger ledger;
            public Dictionary<string, string> hashes;
            public Dictionary<string, string> oracle;
        }
        private static int assertions;
        private const string Event = "EV_CORE_TEST", Source = "SYNTHETIC_NOT_CANON";
        private static readonly string Hash = new string('a', 64);

        public static int Run()
        {
            assertions = 0;
            var valid = Create();
            var report = Check(valid);
            Expect(report.status == "DECLARED_PROOF_STRUCTURAL_PASS", "Complete technical graph must pass the declared-proof structural check.");
            Expect(report.stagingAccepted && report.errors == 0 && report.gaps == 0, "Positive fixture has no findings.");
            Expect(!report.liveImportAccepted, "Even positive fixture must never authorize live import.");
            Expect(report.inspectedEvents == 1 && report.checkedSourceHashes == 3 && report.checkedIds > 0, "Positive coverage must be nonempty.");
            var approvedEmptyVariant = Create(); approvedEmptyVariant.manifest.events[0].completions[0].statVariantId = "";
            approvedEmptyVariant.oracle = Oracle(approvedEmptyVariant.manifest);
            Expect(Check(approvedEmptyVariant).stagingAccepted, "An explicitly approved BASE/NONE empty Stat variant is valid.");
            var approvedResultVariant = Create(); approvedResultVariant.manifest.events[0].completions[0].statVariantId = "RES_TEST";
            approvedResultVariant.oracle = Oracle(approvedResultVariant.manifest);
            Expect(Check(approvedResultVariant).stagingAccepted, "The current Completion field may use the same approved ResultState string for a Stat variant.");
            var approvedGates = GateFixture();
            Expect(Check(approvedGates).stagingAccepted, "Basic performed before same-Stat Deep supports enabled and locked paths.");

            Reject(f => f.manifest.schemaVersion = 2, "STAGING_CONTRACT_UNSUPPORTED");
            Reject(f => f.manifest.mode = "IMPORT", "STAGING_CONTRACT_UNSUPPORTED");
            Reject(f => f.manifest.registrySha256 = new string('b', 64), "STAGING_SOURCE_SHA_MISMATCH");
            Reject(f => f.manifest.sources[0].sha256 = new string('b', 64), "STAGING_SOURCE_SHA_MISMATCH");
            Reject(f => f.hashes.Remove("synthetic/source.txt"), "STAGING_SOURCE_SHA_MISMATCH");
            Reject(f => f.manifest.events[0].currentAssetSha256 = "not-a-sha", "STAGING_SOURCE_SHA_MISMATCH");
            Reject(f => f.manifest.sources[0].approvalStatus = "REVIEW", "STAGING_SOURCE_NOT_APPROVED");
            Reject(f => f.manifest.events[0].meaningProof = null, "STAGING_MEANING_APPROVAL_MISSING");
            Reject(f => f.manifest.events[0].meaningProof = Proof("REVIEW"), "STAGING_MEANING_APPROVAL_MISSING");
            Reject(f => f.manifest.events[0].meaningProof.sourceKey = "MISSING", "STAGING_PROOF_SOURCE_MISSING");
            Reject(f => f.manifest.events[0].meaningProof.locator = "", "STAGING_MEANING_APPROVAL_MISSING");
            Reject(f => f.manifest.events[0].meaningProof.locator = "A changed claim without independent approval.", "STAGING_MEANING_BINDING_MISMATCH");
            Reject(f => f.oracle.Clear(), "STAGING_MEANING_BINDING_UNVERIFIED");
            Reject(f => f.manifest.events[0].openingNodeId = "", "STAGING_EXACT_ID_MISSING");
            Reject(f => f.manifest.events[0].references = new[] { Ref("JOB_UNKNOWN", "Job") }, "STAGING_ID_APPROVAL_UNVERIFIED");
            Reject(f => f.manifest.events[0].references = new[] { Ref("JOB_TEST_A", "Stat") }, "STAGING_ID_KIND_MISMATCH");
            Reject(f => FindEntry(f, "JOB_TEST_A").status = "CurrentTargetReview", "STAGING_ID_NOT_APPROVED");
            Reject(f => FindEntry(f, "JOB_TEST_A").status = "Tombstone", "STAGING_ID_NOT_APPROVED");
            Reject(f => FindEntry(f, "JOB_TEST_A").status = "Candidate", "STAGING_ID_NOT_APPROVED");
            Reject(f => FindEntry(f, "JOB_TEST_A").status = "Historical", "STAGING_ID_NOT_APPROVED");
            Reject(f => FindEntry(f, "JOB_TEST_A").status = "ObservedUnverified", "STAGING_ID_NOT_APPROVED");
            Reject(f => f.manifest.events[0].nodes = Array.Empty<CoreStagingNode>(), "STAGING_GRAPH_EMPTY");
            Reject(f => f.manifest.events = Array.Empty<CoreStagingEvent>(), "STAGING_EVENTS_EMPTY");
            Reject(f => f.manifest.sources = Array.Empty<CoreStagingSource>(), "STAGING_SOURCES_EMPTY");
            Reject(f => f.manifest.blockers = new[] { new CoreStagingBlocker { code = "EXACT_GRAPH_NOT_LOCKED", eventId = Event, message = "Synthetic unresolved graph." } }, "DECLARED_BLOCKER");
            Reject(f => f.manifest.events[0].nodes[1].nextNodeId = "N_TEST_MISSING", "STAGING_NODE_TARGET_MISSING");
            Reject(f => f.manifest.events[0].nodes[1].nextNodeId = "N_TEST_ENTER_A", "STAGING_GRAPH_CYCLE");
            Reject(f => f.manifest.events[0].nodes[6].nextNodeId = "N_TEST_RESULT", "STAGING_COMPLETE_EXIT");
            Reject(f => f.manifest.events[0].nodes[1].choiceSetId = "SET_TEST_RESP", "STAGING_NONCHOICE_SET");
            Reject(f => f.manifest.events[0].nodes[0].nextNodeId = "N_TEST_RESULT", "STAGING_CHOICE_LINEAR_EXIT");
            Reject(f => f.manifest.events[0].nodes[2].choiceSetId = "", "STAGING_CHOICE_SET_MISSING");
            Reject(f => f.manifest.events[0].choiceSets[1].options[1].sideId = "STYLE_J", "STAGING_STYLE_SIDE_DUPLICATE");
            Reject(f => f.manifest.events[0].choiceSets[1].axisId = "AXIS_EI", "AXIS_SIDE_PAIR");
            Reject(f => f.manifest.events[0].choiceSets[1].branchId = "B", "STAGING_STYLE_BRANCH_TIMING");
            Reject(f => f.manifest.events[0].choiceSets[1].branchId = "UNAPPROVED_BRANCH", "STAGING_ID_APPROVAL_UNVERIFIED");
            Reject(f => f.manifest.events[0].choiceSets[0].options[0].branchId = "UNAPPROVED_BRANCH", "STAGING_ID_APPROVAL_UNVERIFIED");
            Reject(f => f.manifest.events[0].choiceSets[0].options[3].branchId = "C", "STAGING_BRANCH_SCOPE_INVALID");
            Reject(f => f.manifest.events[0].expectedResponsibilityChoiceIds = new[] { "CHO_TEST_RESP_A", "CHO_TEST_RESP_B" }, "STAGING_RESPONSIBILITY_SCOPE_INVALID");
            Reject(f => f.manifest.events[0].expectedResponsibilityChoiceIds[3] = "CHO_TEST_STYLE_A_J", "STAGING_RESPONSIBILITY_SCOPE_MISMATCH");
            Reject(f => f.manifest.events[0].choiceSets[0].options = new[] { f.manifest.events[0].choiceSets[0].options[0], f.manifest.events[0].choiceSets[0].options[1] }, "STAGING_RESPONSIBILITY_SCOPE_MISMATCH");
            Reject(f =>
            {
                var target = f.manifest.events[0]; target.choiceSets[1].axisId = "AXIS_EI";
                target.choiceSets[1].options[0].sideId = "STYLE_E"; target.choiceSets[1].options[1].sideId = "STYLE_I";
                target.operations[2].key = target.operations[3].key = "AXIS_EI";
                target.operations[2].value = "STYLE_E"; target.operations[3].value = "STYLE_I";
            }, "STAGING_MEANING_BINDING_MISMATCH");
            Reject(f => f.manifest.events[0].operations[0].sourceEventId = "EV_CORE_WRONG", "STAGING_EVIDENCE_EVENT_MISMATCH");
            Reject(f => f.manifest.events[0].operations[0].sourceChoiceId = "CHO_TEST_WRONG", "STAGING_EVIDENCE_CHOICE_MISSING");
            Reject(f => f.manifest.events[0].operations[0].key = "JOB_TEST_B", "STAGING_EVIDENCE_PAYLOAD_MISMATCH");
            Reject(f => f.manifest.events[0].operations[2].value = "STYLE_P", "STAGING_EVIDENCE_PAYLOAD_MISMATCH");
            Reject(f => f.manifest.events[0].operations[0].meaningProof = Proof("REVIEW"), "STAGING_MEANING_APPROVAL_MISSING");
            Reject(f => f.manifest.events[0].operations[0].type = "NOT_A_TYPE", "STAGING_ENUM_INVALID");
            Reject(f => f.manifest.events[0].nodes[1].resultOperationIds = Array.Empty<string>(), "STAGING_PATH_EVIDENCE_COUNTS");
            Reject(f => f.manifest.events[0].nodes[1].resultOperationIds = new[] { "OP_TEST_JOB_A", "OP_TEST_JOB_A" }, "STAGING_PATH_EVIDENCE_COUNTS");
            Reject(f => f.manifest.events[0].nodes[1].resultOperationIds = new[] { "OP_TEST_JOB_B" }, "STAGING_JOB_TIMING_MISMATCH");
            Reject(f => f.manifest.events[0].nodes[5].resultOperationIds = new[] { "OP_TEST_STYLE_A_J" }, "STAGING_STYLE_DOUBLE_CONSUMER");
            Reject(f => f.manifest.events[0].nodes[1].nextNodeId = "N_TEST_RESULT", "STAGING_PATH_EVIDENCE_COUNTS");
            Reject(f => f.manifest.events[0].completions = Array.Empty<CoreStagingCompletion>(), "STAGING_RESULT_COMPLETION_MISSING");
            Reject(f => f.manifest.events[0].completions[0].sourceResultNodeId = "N_TEST_COMPLETE", "STAGING_COMPLETION_NONRESULT");
            Reject(f => f.manifest.events[0].completions[0].statVariantId = "JOB_TEST_A", "STAGING_VARIANT_KIND_INVALID");
            Reject(f => f.manifest.events[0].nodes[5].nodeType = "SCENE", "STAGING_PATH_EVIDENCE_COUNTS");
            Reject(f => f.manifest.events[0].choiceSets[0].options[1].nextNodeId = "N_TEST_ENTER_A", "STAGING_NODE_UNREACHABLE");
            Reject(f => f.manifest.events[0].nodes[1].nodeId = "N_TEST_RESP", "STAGING_RECORD_INVALID");
            RejectGate(f => f.manifest.events[0].choiceSets[1].options[0].nextNodeId = "N_TEST_DEEP_GATE", "STAGING_DEEP_BASIC_REQUIRED");
            RejectGate(f => f.manifest.events[0].gates[0].enabledNextNodeId = "N_TEST_DEEP_GATE", "STAGING_STAT_ACTION_BYPASSED");
            RejectGate(f => f.manifest.events[0].gates[0].enabledNextNodeId = "N_TEST_RESULT", "STAGING_STAT_ACTION_BYPASSED");
            RejectGate(f => f.manifest.events[0].gates[1].enabledNextNodeId = "N_TEST_RESULT", "STAGING_STAT_ACTION_BYPASSED");
            RejectGate(f => f.manifest.events[0].gates[1].statId = "STAT_TEST_OTHER", "STAGING_DEEP_BASIC_REQUIRED");
            RejectGate(f => f.manifest.events[0].gates[1].stage = "BASIC", "STAGING_GATE_STAGE_MISMATCH");

            var nullReport = CoreCanonStagingValidation.Validate(null, valid.ledger, valid.hashes, valid.oracle);
            Expect(!nullReport.stagingAccepted && !nullReport.liveImportAccepted && Has(nullReport, "STAGING_MANIFEST_MISSING"), "Null input must block.");
            return assertions;
        }

        private static void Reject(Action<Fixture> change, string expectedCode)
        {
            RejectFixture(Create(), change, expectedCode);
        }
        private static void RejectGate(Action<Fixture> change, string expectedCode) =>
            RejectFixture(GateFixture(), change, expectedCode);
        private static void RejectFixture(Fixture fixture, Action<Fixture> change, string expectedCode)
        {
            change(fixture); var report = Check(fixture);
            Expect(report.status == "BLOCKED" && !report.stagingAccepted, "Mutation must block: " + expectedCode);
            Expect(!report.liveImportAccepted, "Mutation never authorizes import: " + expectedCode);
            Expect(Has(report, expectedCode), "Expected diagnostic: " + expectedCode);
        }
        private static bool Has(CoreCanonStagingReport report, string code)
        {
            foreach (var finding in report.findings) if (finding.code == code) return true;
            return false;
        }
        private static void Expect(bool value, string message)
        { assertions++; if (!value) throw new InvalidOperationException("Core staging self-test: " + message); }
        private static CoreCanonStagingReport Check(Fixture fixture) =>
            CoreCanonStagingValidation.Validate(fixture.manifest, fixture.ledger, fixture.hashes, fixture.oracle);
        private static RegistryEntry FindEntry(Fixture fixture, string id)
        {
            foreach (var entry in fixture.ledger.entries) if (entry.id == id) return entry;
            throw new InvalidOperationException("Missing technical fixture ID.");
        }
        private static CoreStagingProof Proof(string status = "APPROVED") =>
            new CoreStagingProof { sourceKey = Source, locator = "Synthetic contract assertion; not a canon approval.", approvalStatus = status };
        private static CoreStagingReference Ref(string id, string kind) =>
            new CoreStagingReference { id = id, kind = kind, propertyPath = "technicalFixture", meaningProof = Proof() };
        private static CoreStagingNode Node(string id, string type, string next = "", string set = "", params string[] operations) =>
            new CoreStagingNode { nodeId = id, nodeType = type, nextNodeId = next, choiceSetId = set,
                conditionRoutes = Array.Empty<string>(), resultOperationIds = operations, meaningProof = Proof() };
        private static CoreStagingOption Option(string id, string next, string branch = "", string job = "", string side = "") =>
            new CoreStagingOption { choiceId = id, nextNodeId = next, branchId = branch, jobId = job, sideId = side, meaningProof = Proof() };
        private static CoreStagingOperation Operation(string id, string type, string key, string value, string choice) =>
            new CoreStagingOperation { operationId = id, type = type, key = key, value = value,
                sourceEventId = Event, sourceChoiceId = choice, meaningProof = Proof() };

        private static Fixture Create()
        {
            var graph = new CoreStagingEvent
            {
                eventId = Event, currentAssetPath = "synthetic/current.asset", currentAssetSha256 = Hash,
                openingNodeId = "N_TEST_RESP", meaningProof = Proof(),
                expectedResponsibilityChoiceIds = new[] { "CHO_TEST_RESP_A", "CHO_TEST_RESP_B", "CHO_TEST_RESP_C", "CHO_TEST_RESP_D" },
                nodes = new[]
                {
                    Node("N_TEST_RESP", "RESPONSIBILITY_CHOICE", "", "SET_TEST_RESP"),
                    Node("N_TEST_ENTER_A", "SCENE", "N_TEST_STYLE_A", "", "OP_TEST_JOB_A"),
                    Node("N_TEST_STYLE_A", "STYLE_CHOICE", "", "SET_TEST_STYLE_A"),
                    Node("N_TEST_ENTER_B", "SCENE", "N_TEST_STYLE_B", "", "OP_TEST_JOB_B"),
                    Node("N_TEST_STYLE_B", "STYLE_CHOICE", "", "SET_TEST_STYLE_B"),
                    Node("N_TEST_RESULT", "RESULT", "N_TEST_COMPLETE"),
                    Node("N_TEST_COMPLETE", "COMPLETE"),
                    Node("N_TEST_ENTER_C", "SCENE", "N_TEST_STYLE_C", "", "OP_TEST_JOB_C"),
                    Node("N_TEST_STYLE_C", "STYLE_CHOICE", "", "SET_TEST_STYLE_C"),
                    Node("N_TEST_ENTER_D", "SCENE", "N_TEST_STYLE_D", "", "OP_TEST_JOB_D"),
                    Node("N_TEST_STYLE_D", "STYLE_CHOICE", "", "SET_TEST_STYLE_D")
                },
                choiceSets = new[]
                {
                    new CoreStagingChoiceSet { choiceSetId = "SET_TEST_RESP", kind = "RESPONSIBILITY", meaningProof = Proof(), options = new[]
                    { Option("CHO_TEST_RESP_A", "N_TEST_ENTER_A", "A", "JOB_TEST_A"), Option("CHO_TEST_RESP_B", "N_TEST_ENTER_B", "B", "JOB_TEST_B"),
                      Option("CHO_TEST_RESP_C", "N_TEST_ENTER_C", "C", "JOB_TEST_C"), Option("CHO_TEST_RESP_D", "N_TEST_ENTER_D", "D", "JOB_TEST_D") } },
                    new CoreStagingChoiceSet { choiceSetId = "SET_TEST_STYLE_A", kind = "STYLE", branchId = "A", axisId = "AXIS_JP", meaningProof = Proof(), options = new[]
                    { Option("CHO_TEST_STYLE_A_J", "N_TEST_RESULT", side: "STYLE_J"), Option("CHO_TEST_STYLE_A_P", "N_TEST_RESULT", side: "STYLE_P") } },
                    new CoreStagingChoiceSet { choiceSetId = "SET_TEST_STYLE_B", kind = "STYLE", branchId = "B", axisId = "AXIS_EI", meaningProof = Proof(), options = new[]
                    { Option("CHO_TEST_STYLE_B_E", "N_TEST_RESULT", side: "STYLE_E"), Option("CHO_TEST_STYLE_B_I", "N_TEST_RESULT", side: "STYLE_I") } },
                    new CoreStagingChoiceSet { choiceSetId = "SET_TEST_STYLE_C", kind = "STYLE", branchId = "C", axisId = "AXIS_JP", meaningProof = Proof(), options = new[]
                    { Option("CHO_TEST_STYLE_C_J", "N_TEST_RESULT", side: "STYLE_J"), Option("CHO_TEST_STYLE_C_P", "N_TEST_RESULT", side: "STYLE_P") } },
                    new CoreStagingChoiceSet { choiceSetId = "SET_TEST_STYLE_D", kind = "STYLE", branchId = "D", axisId = "AXIS_EI", meaningProof = Proof(), options = new[]
                    { Option("CHO_TEST_STYLE_D_E", "N_TEST_RESULT", side: "STYLE_E"), Option("CHO_TEST_STYLE_D_I", "N_TEST_RESULT", side: "STYLE_I") } }
                },
                gates = Array.Empty<CoreStagingGate>(),
                operations = new[]
                {
                    Operation("OP_TEST_JOB_A", "ADD_JOB_SELECTION", "JOB_TEST_A", "", "CHO_TEST_RESP_A"),
                    Operation("OP_TEST_JOB_B", "ADD_JOB_SELECTION", "JOB_TEST_B", "", "CHO_TEST_RESP_B"),
                    Operation("OP_TEST_STYLE_A_J", "ADD_STYLE_OBSERVATION", "AXIS_JP", "STYLE_J", "CHO_TEST_STYLE_A_J"),
                    Operation("OP_TEST_STYLE_A_P", "ADD_STYLE_OBSERVATION", "AXIS_JP", "STYLE_P", "CHO_TEST_STYLE_A_P"),
                    Operation("OP_TEST_STYLE_B_E", "ADD_STYLE_OBSERVATION", "AXIS_EI", "STYLE_E", "CHO_TEST_STYLE_B_E"),
                    Operation("OP_TEST_STYLE_B_I", "ADD_STYLE_OBSERVATION", "AXIS_EI", "STYLE_I", "CHO_TEST_STYLE_B_I"),
                    Operation("OP_TEST_JOB_C", "ADD_JOB_SELECTION", "JOB_TEST_C", "", "CHO_TEST_RESP_C"),
                    Operation("OP_TEST_JOB_D", "ADD_JOB_SELECTION", "JOB_TEST_D", "", "CHO_TEST_RESP_D"),
                    Operation("OP_TEST_STYLE_C_J", "ADD_STYLE_OBSERVATION", "AXIS_JP", "STYLE_J", "CHO_TEST_STYLE_C_J"),
                    Operation("OP_TEST_STYLE_C_P", "ADD_STYLE_OBSERVATION", "AXIS_JP", "STYLE_P", "CHO_TEST_STYLE_C_P"),
                    Operation("OP_TEST_STYLE_D_E", "ADD_STYLE_OBSERVATION", "AXIS_EI", "STYLE_E", "CHO_TEST_STYLE_D_E"),
                    Operation("OP_TEST_STYLE_D_I", "ADD_STYLE_OBSERVATION", "AXIS_EI", "STYLE_I", "CHO_TEST_STYLE_D_I")
                },
                completions = new[] { new CoreStagingCompletion { sourceResultNodeId = "N_TEST_RESULT", resultStateId = "RES_TEST",
                    statVariantId = "VARIANT_TEST", meaningProof = Proof(), references = Array.Empty<CoreStagingReference>() } },
                references = Array.Empty<CoreStagingReference>()
            };
            var ids = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                {Event, "CoreEvent"}, {"JOB_TEST_A", "Job"}, {"JOB_TEST_B", "Job"}, {"JOB_TEST_C", "Job"}, {"JOB_TEST_D", "Job"},
                {"A", "Branch"}, {"B", "Branch"}, {"C", "Branch"}, {"D", "Branch"},
                {"AXIS_JP", "StyleAxis"}, {"AXIS_EI", "StyleAxis"}, {"STYLE_J", "StyleSide"}, {"STYLE_P", "StyleSide"},
                {"STYLE_E", "StyleSide"}, {"STYLE_I", "StyleSide"}, {"RES_TEST", "ResultState"}, {"VARIANT_TEST", "StatVariant"}
            };
            foreach (var node in graph.nodes) ids.Add(node.nodeId, "Node");
            foreach (var set in graph.choiceSets)
            { ids.Add(set.choiceSetId, "ChoiceSet"); foreach (var option in set.options) ids.Add(option.choiceId, "Choice"); }
            foreach (var operation in graph.operations) ids.Add(operation.operationId, "Operation");
            var entries = new List<RegistryEntry>();
            foreach (var item in ids) entries.Add(new RegistryEntry { id = item.Key, kind = item.Value,
                status = "ApprovedExisting", source = "Synthetic fixture only; never a game approval." });
            var fixture = new Fixture
            {
                manifest = new CoreCanonStagingManifest
                {
                    schemaVersion = 1, mode = "READ_ONLY", registryPath = "synthetic/registry.json", registrySha256 = Hash,
                    sources = new[] { new CoreStagingSource { key = Source, path = "synthetic/source.txt", sha256 = Hash, approvalStatus = "OWNER_APPROVED" } },
                    events = new[] { graph }, blockers = Array.Empty<CoreStagingBlocker>()
                },
                ledger = new RegistrySourceLedger
                {
                    status = "SYNTHETIC_SELF_TEST_ONLY", entries = entries.ToArray(), requirements = Array.Empty<RegistryRequirement>(),
                    enumDomains = new[]
                    {
                        new RegistryRequirement { kind = "CoreNodeType", ids = new[] { "SCENE", "RESPONSIBILITY_CHOICE", "STYLE_CHOICE", "RESULT", "COMPLETE", "STAT_GATE_BASIC", "STAT_GATE_DEEP", "STAT_ACTION_BASIC", "STAT_ACTION_DEEP" } },
                        new RegistryRequirement { kind = "ResultOperationType", ids = new[] { "ADD_JOB_SELECTION", "ADD_STYLE_OBSERVATION" } },
                        new RegistryRequirement { kind = "StatDepthStage", ids = new[] { "NONE", "BASIC", "DEEP" } }
                    }
                },
                hashes = new Dictionary<string, string>(StringComparer.Ordinal)
                { { "synthetic/registry.json", Hash }, { "synthetic/source.txt", Hash }, { "synthetic/current.asset", Hash } }
            };
            // The technical oracle is captured before any negative mutation. It is an
            // isolated executable spec fixture, not a procedure for approving candidates.
            fixture.oracle = Oracle(fixture.manifest);
            return fixture;
        }

        private static Fixture GateFixture()
        {
            var fixture = Create(); var value = fixture.manifest.events[0];
            var nodes = new List<CoreStagingNode>(value.nodes);
            var basic = Node("N_TEST_BASIC_GATE", "STAT_GATE_BASIC"); basic.conditionRoutes = new[] { "GATE_TEST_BASIC" };
            var deep = Node("N_TEST_DEEP_GATE", "STAT_GATE_DEEP"); deep.conditionRoutes = new[] { "GATE_TEST_DEEP" };
            nodes.Add(basic); nodes.Add(Node("N_TEST_BASIC_ACTION", "STAT_ACTION_BASIC", "N_TEST_DEEP_GATE"));
            nodes.Add(deep); nodes.Add(Node("N_TEST_DEEP_ACTION", "STAT_ACTION_DEEP", "N_TEST_RESULT"));
            value.nodes = nodes.ToArray();
            value.choiceSets[1].options[0].nextNodeId = value.choiceSets[1].options[1].nextNodeId = "N_TEST_BASIC_GATE";
            value.gates = new[]
            {
                new CoreStagingGate { gateId = "GATE_TEST_BASIC", stage = "BASIC", statId = "STAT_TEST", requiredValue = 16,
                    enabledNextNodeId = "N_TEST_BASIC_ACTION", lockedNextNodeId = "N_TEST_RESULT", meaningProof = Proof() },
                new CoreStagingGate { gateId = "GATE_TEST_DEEP", stage = "DEEP", statId = "STAT_TEST", requiredValue = 28,
                    enabledNextNodeId = "N_TEST_DEEP_ACTION", lockedNextNodeId = "N_TEST_RESULT", meaningProof = Proof() }
            };
            var entries = new List<RegistryEntry>(fixture.ledger.entries);
            foreach (var node in new[] { "N_TEST_BASIC_GATE", "N_TEST_BASIC_ACTION", "N_TEST_DEEP_GATE", "N_TEST_DEEP_ACTION" })
                entries.Add(new RegistryEntry { id = node, kind = "Node", status = "ApprovedExisting", source = "Technical fixture only." });
            foreach (var gate in value.gates)
                entries.Add(new RegistryEntry { id = gate.gateId, kind = "Gate", status = "ApprovedExisting", source = "Technical fixture only." });
            foreach (var stat in new[] { "STAT_TEST", "STAT_TEST_OTHER" })
                entries.Add(new RegistryEntry { id = stat, kind = "Stat", status = "ApprovedExisting", source = "Technical fixture only." });
            fixture.ledger.entries = entries.ToArray();
            // This separately specified technical profile oracle is frozen before
            // mutation, including both enabled/locked paths and same-Stat Basic→Deep.
            fixture.oracle = Oracle(fixture.manifest);
            return fixture;
        }

        private static Dictionary<string, string> Oracle(CoreCanonStagingManifest manifest)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var value in manifest.events)
            {
                AddBinding(result, value.eventId, "meaningProof", value);
                foreach (var node in value.nodes) AddBinding(result, value.eventId, "nodes[" + node.nodeId + "]", node);
                foreach (var set in value.choiceSets)
                {
                    string p = "choiceSets[" + set.choiceSetId + "]";
                    AddBinding(result, value.eventId, p, set);
                    foreach (var option in set.options) AddBinding(result, value.eventId, p + ".options[" + option.choiceId + "]", option);
                }
                foreach (var gate in value.gates) AddBinding(result, value.eventId, "gates[" + gate.gateId + "]", gate);
                foreach (var operation in value.operations) AddBinding(result, value.eventId, "operations[" + operation.operationId + "]", operation);
                foreach (var completion in value.completions) AddBinding(result, value.eventId, "completions[" + completion.sourceResultNodeId + "]", completion);
            }
            return result;
        }
        private static void AddBinding(Dictionary<string, string> values, string eventId, string property, object record) =>
            values.Add(CoreCanonStagingValidation.MeaningBindingKey(eventId, property), CoreCanonStagingValidation.ComputeBinding(record));
    }
}
#endif
