#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace UDT3.EditorTools
{
    // Tooling DTOs only. These strings are never registered, imported or written to Save.
    [Serializable] public sealed class CoreCanonStagingManifest
    {
        public int schemaVersion;
        public string mode, registryPath, registrySha256;
        public CoreStagingSource[] sources;
        public CoreStagingEvent[] events;
        public CoreStagingBlocker[] blockers;
    }
    [Serializable] public sealed class CoreStagingSource
    { public string key, path, sha256, approvalStatus; }
    [Serializable] public sealed class CoreStagingProof
    { public string sourceKey, locator, approvalStatus; }
    [Serializable] public sealed class CoreStagingBlocker
    { public string code, eventId, propertyPath, message; }
    [Serializable] public sealed class CoreStagingReference
    {
        public string id, kind, propertyPath;
        public CoreStagingProof meaningProof;
    }
    [Serializable] public sealed class CoreStagingEvent
    {
        public string eventId, currentAssetPath, currentAssetSha256, openingNodeId;
        public string[] expectedResponsibilityChoiceIds;
        public CoreStagingProof meaningProof;
        public CoreStagingNode[] nodes;
        public CoreStagingChoiceSet[] choiceSets;
        public CoreStagingGate[] gates;
        public CoreStagingOperation[] operations;
        public CoreStagingCompletion[] completions;
        public CoreStagingReference[] references;
    }
    [Serializable] public sealed class CoreStagingNode
    {
        public string nodeId, nodeType, nextNodeId, choiceSetId, sceneLocationId;
        public string[] conditionRoutes, resultOperationIds;
        public CoreStagingProof meaningProof;
    }
    [Serializable] public sealed class CoreStagingChoiceSet
    {
        public string choiceSetId, kind, branchId, axisId;
        public CoreStagingProof meaningProof;
        public CoreStagingOption[] options;
    }
    [Serializable] public sealed class CoreStagingOption
    {
        public string choiceId, branchId, jobId, sideId, nextNodeId;
        public CoreStagingProof meaningProof;
    }
    [Serializable] public sealed class CoreStagingGate
    {
        public string gateId, stage, statId, enabledNextNodeId, lockedNextNodeId;
        public int requiredValue;
        public CoreStagingProof meaningProof;
    }
    [Serializable] public sealed class CoreStagingOperation
    {
        public string operationId, type, key, value, keyKind, sourceEventId, sourceChoiceId;
        public CoreStagingProof meaningProof;
    }
    [Serializable] public sealed class CoreStagingCompletion
    {
        public string sourceResultNodeId, resultStateId, statVariantId;
        public CoreStagingProof meaningProof;
        public CoreStagingReference[] references;
    }
    [Serializable] public sealed class CoreCanonStagingReport
    {
        public string status, mode;
        public bool stagingAccepted, liveImportAccepted;
        public int inspectedEvents, checkedIds, checkedSourceHashes, errors, gaps;
        public string limitation;
        public RegistryFinding[] findings;
    }

    /// <summary>
    /// Pure read-only gate. The caller independently hashes source bytes and must parse
    /// the ledger from the verified registryPath. Matching hashes do not create approval.
    /// No File I/O, AssetDatabase, builder, Runtime state, Save or Notion access occurs here.
    /// </summary>
    public sealed class CoreCanonStagingValidation
    {
        private readonly StableIdRegistryValidation registry;
        private readonly IDictionary<string, string> verifiedHashes;
        private readonly IDictionary<string, string> approvedMeaningBindings;
        private readonly List<RegistryFinding> findings = new List<RegistryFinding>();
        private readonly Dictionary<string, CoreStagingSource> sources =
            new Dictionary<string, CoreStagingSource>(StringComparer.Ordinal);
        private readonly HashSet<string> declaredIds = new HashSet<string>(StringComparer.Ordinal);
        private int checkedIds, checkedHashes, events, pathChecks;
        private string eventId = "", path = "";

        private CoreCanonStagingValidation(RegistrySourceLedger ledger, IDictionary<string, string> hashes,
            IDictionary<string, string> meaningBindings)
        {
            registry = new StableIdRegistryValidation(ledger);
            verifiedHashes = hashes ?? new Dictionary<string, string>(StringComparer.Ordinal);
            approvedMeaningBindings = meaningBindings ?? new Dictionary<string, string>(StringComparer.Ordinal);
            findings.AddRange(registry.Findings);
        }

        public static CoreCanonStagingReport Validate(CoreCanonStagingManifest manifest,
            RegistrySourceLedger ledger, IDictionary<string, string> verifiedHashes,
            IDictionary<string, string> independentlyApprovedMeaningBindings = null)
        {
            var checker = new CoreCanonStagingValidation(ledger, verifiedHashes, independentlyApprovedMeaningBindings);
            checker.Check(manifest);
            int errors = 0, gaps = 0;
            foreach (var finding in checker.findings)
                if (finding.severity == "ERROR") errors++; else if (finding.severity == "GAP") gaps++;
            bool accepted = errors == 0 && gaps == 0;
            return new CoreCanonStagingReport
            {
                status = accepted ? "DECLARED_PROOF_STRUCTURAL_PASS" : "BLOCKED",
                mode = "READ_ONLY", stagingAccepted = accepted, liveImportAccepted = false,
                inspectedEvents = checker.events, checkedIds = checker.checkedIds,
                checkedSourceHashes = checker.checkedHashes, errors = errors, gaps = gaps,
                limitation = "Declared-proof structural check for the standard C01-C18 preparation scope only. Raw source locator and approved meaning are not automatically proven; independent exact-mapping audit remains mandatory. C19/C20 special scenes, text import, Save compatibility and Runtime exactly-once receipts are not accepted. No assets imported.",
                findings = checker.findings.ToArray()
            };
        }

        private void Check(CoreCanonStagingManifest manifest)
        {
            if (manifest == null) { Add("ERROR", "STAGING_MANIFEST_MISSING", "", "", "A manifest is required."); return; }
            if (manifest.schemaVersion != 1 || manifest.mode != "READ_ONLY")
                Add("ERROR", "STAGING_CONTRACT_UNSUPPORTED", "", "", "Expected tooling schemaVersion 1 and READ_ONLY mode.");
            CheckHash(manifest.registryPath, manifest.registrySha256, "registryPath");
            var sourcePaths = new HashSet<string>(StringComparer.Ordinal);
            if (manifest.sources == null || manifest.sources.Length == 0)
                Add("ERROR", "STAGING_SOURCES_EMPTY", "", "sources", "Source approval and verified bytes are required.");
            foreach (var source in manifest.sources ?? Array.Empty<CoreStagingSource>())
            {
                if (source == null || string.IsNullOrWhiteSpace(source.key) || sources.ContainsKey(source.key))
                { Add("ERROR", "STAGING_SOURCE_KEY_INVALID", "", "sources", "Source keys must be nonempty and unique."); continue; }
                sources.Add(source.key, source);
                if (!sourcePaths.Add(source.path ?? ""))
                    Add("ERROR", "STAGING_SOURCE_PATH_DUPLICATE", "", "sources", "One source file must not carry conflicting approval declarations.");
                CheckHash(source.path, source.sha256, "sources[" + source.key + "]");
            }
            foreach (var blocker in manifest.blockers ?? Array.Empty<CoreStagingBlocker>())
            {
                eventId = blocker == null ? "" : blocker.eventId ?? "";
                Add("GAP", "DECLARED_BLOCKER", blocker == null ? "" : blocker.code,
                    blocker == null ? "blockers" : blocker.propertyPath,
                    blocker == null ? "Null blocker record." : blocker.message ?? "Unresolved authoring blocker.");
            }
            eventId = "";
            if (manifest.events == null || manifest.events.Length == 0)
                Add("ERROR", "STAGING_EVENTS_EMPTY", "", "events", "An empty staging scope cannot pass.");
            foreach (var value in manifest.events ?? Array.Empty<CoreStagingEvent>()) CheckEvent(value);
        }

        private void CheckHash(string sourcePath, string expected, string property)
        {
            checkedHashes++;
            if (string.IsNullOrWhiteSpace(sourcePath) || !HashSyntax(expected) ||
                !verifiedHashes.TryGetValue(sourcePath ?? "", out var actual) || !HashSyntax(actual) ||
                !string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
                Add("ERROR", "STAGING_SOURCE_SHA_MISMATCH", "", property,
                    "Expected source path and SHA-256 must match independently verified bytes.");
        }
        private static bool HashSyntax(string value) =>
            value != null && Regex.IsMatch(value, "^[a-fA-F0-9]{64}$");

        public static string MeaningBindingKey(string sourceEventId, string propertyPath) =>
            (sourceEventId ?? "") + "::" + (propertyPath ?? "");

        // The caller must obtain approved bindings from an independent exact-mapping
        // review. Hashing the current candidate is not an approval operation.
        public static string ComputeBinding(object record)
        {
            var canonical = new StringBuilder(); Canonical(record, canonical);
            using (var algorithm = SHA256.Create())
            {
                byte[] bytes = algorithm.ComputeHash(Encoding.UTF8.GetBytes(canonical.ToString()));
                var result = new StringBuilder(64);
                foreach (byte value in bytes) result.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                return result.ToString();
            }
        }
        private static void Canonical(object value, StringBuilder output)
        {
            if (value == null) { output.Append("null;"); return; }
            if (value is string text) { output.Append("s").Append(text.Length).Append(':').Append(text).Append(';'); return; }
            var type = value.GetType();
            if (type.IsPrimitive || type.IsEnum || value is decimal)
            { output.Append(type.FullName).Append(':').Append(Convert.ToString(value, CultureInfo.InvariantCulture)).Append(';'); return; }
            if (value is Array array)
            {
                output.Append("array[").Append(array.Length).Append(':');
                foreach (var item in array) Canonical(item, output);
                output.Append("];"); return;
            }
            output.Append(type.FullName).Append('{');
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
            Array.Sort(fields, (a, b) => StringComparer.Ordinal.Compare(a.Name, b.Name));
            foreach (var field in fields)
            { output.Append(field.Name.Length).Append(':').Append(field.Name).Append('='); Canonical(field.GetValue(value), output); }
            output.Append("};");
        }

        private void Proof(CoreStagingProof proof, string property, object record)
        {
            if (proof == null || string.IsNullOrWhiteSpace(proof.sourceKey) ||
                string.IsNullOrWhiteSpace(proof.locator) || proof.approvalStatus != "APPROVED")
            { Add("GAP", "STAGING_MEANING_APPROVAL_MISSING", "", property, "Exact linkage/meaning requires independent approved source proof."); return; }
            if (!sources.TryGetValue(proof.sourceKey, out var source))
                Add("ERROR", "STAGING_PROOF_SOURCE_MISSING", proof.sourceKey, property, "Proof source must resolve in the manifest.");
            else if (source.approvalStatus != "CURRENT_LOCKED" && source.approvalStatus != "OWNER_APPROVED")
                Add("GAP", "STAGING_SOURCE_NOT_APPROVED", proof.sourceKey, property,
                    "REVIEW/HISTORICAL or unclassified source does not approve current meaning.");
            if (!approvedMeaningBindings.TryGetValue(MeaningBindingKey(eventId, property), out var binding) || !HashSyntax(binding))
                Add("GAP", "STAGING_MEANING_BINDING_UNVERIFIED", "", property,
                    "No independently approved exact-record binding was supplied. Approval labels and source locators cannot approve themselves.");
            else if (!string.Equals(binding, ComputeBinding(record), StringComparison.OrdinalIgnoreCase))
                Add("ERROR", "STAGING_MEANING_BINDING_MISMATCH", "", property,
                    "Candidate fields/payload/source proof differ from the independently approved exact-record binding.");
        }

        private void Id(string id, string kind, string property, bool optional = false)
        {
            if (optional && string.IsNullOrEmpty(id)) return;
            checkedIds++;
            if (string.IsNullOrWhiteSpace(id))
            { Add("ERROR", "STAGING_EXACT_ID_MISSING", "", property, "A required exact ID is absent; it is not synthesized."); return; }
            var entry = registry.Find(id);
            if (entry == null)
                Add("GAP", "STAGING_ID_APPROVAL_UNVERIFIED", id, property, "No source-backed approval of this exact ID was supplied.");
            else if (!StableIdRegistryValidation.SameKind(entry.kind, kind) ||
                !StableIdRegistryValidation.NamespaceMatches(id, kind))
                Add("ERROR", "STAGING_ID_KIND_MISMATCH", id, property, "The exact ID does not match its typed domain.");
            else if (entry.status != "ApprovedExisting")
                Add(entry.status == "CurrentTargetReview" || entry.status == "ObservedUnverified" ? "GAP" : "ERROR",
                    "STAGING_ID_NOT_APPROVED", id, property, "Registry status is " + entry.status + "; no alias or promotion is applied.");
        }
        private void Define(string id, string kind, string property)
        {
            Id(id, kind, property);
            if (!string.IsNullOrWhiteSpace(id) && !declaredIds.Add(id))
                Add("ERROR", "STAGING_DECLARATION_DUPLICATE", id, property, "Exact declarations must be unique within the staging scope.");
        }
        private void Token(string value, string domain, string property)
        {
            if (!registry.ContainsEnum(domain, value))
                Add("ERROR", "STAGING_ENUM_INVALID", value, property, "Value is absent from typed domain " + domain + ".");
        }

        private void CheckEvent(CoreStagingEvent value)
        {
            if (value == null) { Add("ERROR", "STAGING_EVENT_NULL", "", "events", "Null event record."); return; }
            events++; eventId = value.eventId ?? ""; path = value.currentAssetPath ?? ""; pathChecks = 0;
            Define(value.eventId, "CoreEvent", "eventId");
            CheckHash(value.currentAssetPath, value.currentAssetSha256, "currentAssetPath");
            Proof(value.meaningProof, "meaningProof", value);
            Id(value.openingNodeId, "Node", "openingNodeId");
            var nodes = Index(value.nodes, x => x.nodeId, "nodes");
            var sets = Index(value.choiceSets, x => x.choiceSetId, "choiceSets");
            var gates = Index(value.gates, x => x.gateId, "gates");
            var operations = Index(value.operations, x => x.operationId, "operations");
            var completions = Index(value.completions, x => x.sourceResultNodeId, "completions");
            if (nodes.Count == 0)
                Add("ERROR", "STAGING_GRAPH_EMPTY", "", "nodes", "An absent exact target graph cannot pass as prepared content.");
            if (!nodes.ContainsKey(value.openingNodeId ?? ""))
                Add("ERROR", "STAGING_OPENING_MISSING", value.openingNodeId, "openingNodeId", "Opening node must resolve in this exact graph.");

            foreach (var node in nodes.Values)
            {
                string p = "nodes[" + node.nodeId + "]";
                Define(node.nodeId, "Node", p); Proof(node.meaningProof, p, node); Token(node.nodeType, "CoreNodeType", p + ".nodeType");
                Id(node.sceneLocationId, "Location", p + ".sceneLocationId", true);
                NodeTarget(nodes, node.nextNodeId, p + ".nextNodeId", true);
                foreach (var id in node.resultOperationIds ?? Array.Empty<string>())
                {
                    Id(id, "Operation", p + ".resultOperationIds");
                    if (!operations.ContainsKey(id ?? "")) Add("ERROR", "STAGING_OPERATION_MISSING", id, p, "Attached Operation must resolve.");
                }
                bool choice = node.nodeType == "RESPONSIBILITY_CHOICE" || node.nodeType == "STYLE_CHOICE";
                bool gate = node.nodeType == "STAT_GATE_BASIC" || node.nodeType == "STAT_GATE_DEEP";
                if (choice)
                {
                    Id(node.choiceSetId, "ChoiceSet", p + ".choiceSetId");
                    if (!sets.TryGetValue(node.choiceSetId ?? "", out var set))
                        Add("ERROR", "STAGING_CHOICE_SET_MISSING", node.choiceSetId, p, "Required choice set must resolve.");
                    else if (set.kind != (node.nodeType == "STYLE_CHOICE" ? "STYLE" : "RESPONSIBILITY"))
                        Add("ERROR", "STAGING_CHOICE_KIND_MISMATCH", set.choiceSetId, p, "Node and choice-set kinds differ.");
                    if (!string.IsNullOrEmpty(node.nextNodeId)) Add("ERROR", "STAGING_CHOICE_LINEAR_EXIT", node.nodeId, p, "Choice exits are option targets, not a parallel linear exit.");
                }
                else if (!string.IsNullOrEmpty(node.choiceSetId))
                    Add("ERROR", "STAGING_NONCHOICE_SET", node.choiceSetId, p, "A non-choice node cannot consume a choice set.");
                if (gate)
                {
                    if (node.conditionRoutes == null || node.conditionRoutes.Length != 1)
                        Add("ERROR", "STAGING_GATE_ROUTE_INVALID", node.nodeId, p, "The current Runtime resolves one Gate through ConditionRoutes[0].");
                    else
                    {
                        Id(node.conditionRoutes[0], "Gate", p + ".conditionRoutes[0]");
                        if (!gates.TryGetValue(node.conditionRoutes[0] ?? "", out var g))
                            Add("ERROR", "STAGING_GATE_MISSING", node.conditionRoutes[0], p, "Gate must resolve.");
                        else if (g.stage != (node.nodeType == "STAT_GATE_BASIC" ? "BASIC" : "DEEP"))
                            Add("ERROR", "STAGING_GATE_STAGE_MISMATCH", g.gateId, p, "Node and Gate stages differ.");
                    }
                    if (!string.IsNullOrEmpty(node.nextNodeId)) Add("ERROR", "STAGING_GATE_LINEAR_EXIT", node.nodeId, p, "Gate exits are enabled/locked outcomes.");
                }
                else if (node.conditionRoutes != null && node.conditionRoutes.Length != 0)
                    Add("ERROR", "STAGING_UNUSED_GATE_ROUTE", node.nodeId, p, "Non-Gate node declares unused Gate routes.");
                if (node.nodeType == "NARRATIVE_CHOICE" || node.nodeType == "FINALE_PAYOFF")
                    Add("GAP", "STAGING_PROFILE_UNSUPPORTED", node.nodeId, p, "This minimal checker covers standard Responsibility/Style Core graphs; special scene adapters remain separate.");
                if (node.nodeType == "COMPLETE" && !string.IsNullOrEmpty(node.nextNodeId))
                    Add("ERROR", "STAGING_COMPLETE_EXIT", node.nodeId, p, "Complete must be terminal.");
                if (!choice && !gate && node.nodeType != "COMPLETE" && string.IsNullOrWhiteSpace(node.nextNodeId))
                    Add("ERROR", "STAGING_NONTERMINAL_EXIT_MISSING", node.nodeId, p, "Only Complete can terminate a supported graph.");
                if (node.nodeType == "RESULT" && !completions.ContainsKey(node.nodeId))
                    Add("ERROR", "STAGING_RESULT_COMPLETION_MISSING", node.nodeId, p, "Every Result requires an exact Completion mapping.");
            }

            var options = new Dictionary<string, CoreStagingOption>(StringComparer.Ordinal);
            var responsibilities = new HashSet<string>(StringComparer.Ordinal);
            var responsibilityBranches = new HashSet<string>(StringComparer.Ordinal);
            foreach (var set in sets.Values)
            {
                string p = "choiceSets[" + set.choiceSetId + "]";
                Define(set.choiceSetId, "ChoiceSet", p); Proof(set.meaningProof, p, set);
                bool style = set.kind == "STYLE", responsibility = set.kind == "RESPONSIBILITY";
                if (!style && !responsibility) Add("ERROR", "STAGING_SET_KIND_INVALID", set.choiceSetId, p, "Unsupported choice-set kind.");
                if (set.options == null || set.options.Length < 2 || (style && set.options.Length != 2))
                    Add("ERROR", "STAGING_OPTIONS_INVALID", set.choiceSetId, p, "Responsibility needs two or more options; Style needs exactly two.");
                if (style) Id(set.axisId, "StyleAxis", p + ".axisId");
                var sideIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (var option in set.options ?? Array.Empty<CoreStagingOption>())
                {
                    if (option == null) { Add("ERROR", "STAGING_OPTION_NULL", "", p, "Null option."); continue; }
                    string o = p + ".options[" + option.choiceId + "]";
                    Define(option.choiceId, "Choice", o); Proof(option.meaningProof, o, option); NodeTarget(nodes, option.nextNodeId, o + ".nextNodeId", false);
                    if (!string.IsNullOrWhiteSpace(option.choiceId) && !options.ContainsKey(option.choiceId)) options.Add(option.choiceId, option);
                    if (style)
                    {
                        Id(option.sideId, "StyleSide", o + ".sideId"); sideIds.Add(option.sideId ?? "");
                        Id(set.branchId, "Branch", p + ".branchId");
                        if (string.IsNullOrWhiteSpace(set.branchId)) Add("ERROR", "STAGING_BRANCH_MISSING", set.choiceSetId, p, "Style must preserve its exact source Branch.");
                    }
                    else if (responsibility)
                    {
                        responsibilities.Add(option.choiceId ?? "");
                        responsibilityBranches.Add(option.branchId ?? "");
                        Id(option.jobId, "Job", o + ".jobId");
                        Id(option.branchId, "Branch", o + ".branchId");
                        if (string.IsNullOrWhiteSpace(option.branchId)) Add("ERROR", "STAGING_BRANCH_MISSING", option.choiceId, o, "Responsibility must preserve its exact source Branch.");
                    }
                    CheckChoiceOperation(value, set, option, operations, o);
                }
                if (style && set.options != null && set.options.Length == 2 && set.options[0] != null && set.options[1] != null)
                {
                    int before = registry.Findings.Count;
                    registry.CheckAxisSides(set.axisId, set.options[0].sideId, set.options[1].sideId, path, set.choiceSetId);
                    for (int i = before; i < registry.Findings.Count; i++) findings.Add(registry.Findings[i]);
                    if (sideIds.Count != 2) Add("ERROR", "STAGING_STYLE_SIDE_DUPLICATE", set.choiceSetId, p, "Style sides must differ.");
                }
            }
            var expectedResponsibilities = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in value.expectedResponsibilityChoiceIds ?? Array.Empty<string>())
            {
                Id(id, "Choice", "expectedResponsibilityChoiceIds");
                if (!expectedResponsibilities.Add(id ?? ""))
                    Add("ERROR", "STAGING_RESPONSIBILITY_SCOPE_INVALID", id, "expectedResponsibilityChoiceIds", "Expected exact Responsibility scope must contain four unique IDs.");
            }
            if (value.expectedResponsibilityChoiceIds == null || value.expectedResponsibilityChoiceIds.Length != 4 || expectedResponsibilities.Count != 4)
                Add("ERROR", "STAGING_RESPONSIBILITY_SCOPE_INVALID", "", "expectedResponsibilityChoiceIds", "Standard Core preparation requires four source-backed exact Responsibility IDs.");
            if (!expectedResponsibilities.SetEquals(responsibilities))
                Add("ERROR", "STAGING_RESPONSIBILITY_SCOPE_MISMATCH", "", "choiceSets", "Actual Responsibility choices must exactly cover the independent expected scope.");
            if (responsibilityBranches.Count != 4 || responsibilityBranches.Contains(""))
                Add("ERROR", "STAGING_BRANCH_SCOPE_INVALID", "", "choiceSets", "Standard Responsibility scope must cover four distinct approved Branch slots.");

            foreach (var gate in gates.Values)
            {
                string p = "gates[" + gate.gateId + "]";
                Define(gate.gateId, "Gate", p); Proof(gate.meaningProof, p, gate); Id(gate.statId, "Stat", p + ".statId");
                Token(gate.stage, "StatDepthStage", p + ".stage");
                if (gate.stage != "BASIC" && gate.stage != "DEEP" || gate.requiredValue < 0)
                    Add("ERROR", "STAGING_GATE_REQUIREMENT_INVALID", gate.gateId, p, "Gate requires a supported stage and nonnegative approved threshold.");
                NodeTarget(nodes, gate.enabledNextNodeId, p + ".enabledNextNodeId", false);
                NodeTarget(nodes, gate.lockedNextNodeId, p + ".lockedNextNodeId", false);
            }
            foreach (var operation in operations.Values)
            {
                string p = "operations[" + operation.operationId + "]";
                Define(operation.operationId, "Operation", p); Proof(operation.meaningProof, p, operation);
                Token(operation.type, "ResultOperationType", p + ".type"); Id(operation.sourceEventId, "CoreEvent", p + ".sourceEventId");
                if (operation.sourceEventId != value.eventId) Add("ERROR", "STAGING_EVIDENCE_EVENT_MISMATCH", operation.operationId, p, "Source Event must match this graph.");
                bool job = operation.type == "ADD_JOB_SELECTION", style = operation.type == "ADD_STYLE_OBSERVATION";
                string keyKind = job ? "Job" : style ? "StyleAxis" : operation.keyKind;
                if (string.IsNullOrWhiteSpace(keyKind)) Add("GAP", "STAGING_OPERATION_KEY_KIND_MISSING", operation.operationId, p, "Non-diagnostic Operation needs an explicit typed key contract.");
                else Id(operation.key, keyKind, p + ".key");
                if (style) Id(operation.value, "StyleSide", p + ".value");
                Id(operation.sourceChoiceId, "Choice", p + ".sourceChoiceId", !job && !style);
                if ((job || style) && !options.ContainsKey(operation.sourceChoiceId ?? ""))
                    Add("ERROR", "STAGING_EVIDENCE_CHOICE_MISSING", operation.sourceChoiceId, p, "Source Choice must resolve in this graph.");
            }
            foreach (var completion in completions.Values)
            {
                string p = "completions[" + completion.sourceResultNodeId + "]";
                Proof(completion.meaningProof, p, completion); NodeTarget(nodes, completion.sourceResultNodeId, p, false);
                if (nodes.TryGetValue(completion.sourceResultNodeId ?? "", out var result) && result.nodeType != "RESULT")
                    Add("ERROR", "STAGING_COMPLETION_NONRESULT", completion.sourceResultNodeId, p, "Completion source must be a Result node.");
                Id(completion.resultStateId, "ResultState", p + ".resultStateId");
                // Current Core completion uses an empty value for BASE/NONE and may
                // reuse an approved ResultState string for BASIC/DEEP. This is a typed
                // field contract, not a rename/alias of a permanent ID or legacy meaning.
                if (!string.IsNullOrEmpty(completion.statVariantId))
                {
                    var variantEntry = registry.Find(completion.statVariantId);
                    string variantKind = variantEntry == null ? "StatVariant" : variantEntry.kind;
                    if (!StableIdRegistryValidation.SameKind(variantKind, "StatVariant") &&
                        !StableIdRegistryValidation.SameKind(variantKind, "ResultState"))
                        Add("ERROR", "STAGING_VARIANT_KIND_INVALID", completion.statVariantId, p + ".statVariantId", "Nonempty Stat variant must be an approved StatVariant or existing ResultState field value.");
                    else Id(completion.statVariantId, variantKind, p + ".statVariantId");
                }
                References(completion.references, p + ".references");
            }
            References(value.references, "references");
            var reached = new HashSet<string>(StringComparer.Ordinal);
            var usedSets = new HashSet<string>(StringComparer.Ordinal);
            var usedGates = new HashSet<string>(StringComparer.Ordinal);
            var usedOperations = new HashSet<string>(StringComparer.Ordinal);
            Walk(value.openingNodeId, nodes, sets, gates, operations, new HashSet<string>(StringComparer.Ordinal),
                reached, usedSets, usedGates, usedOperations, "", "", 0, 0, 0, 0,
                new HashSet<string>(StringComparer.Ordinal), "", "");
            foreach (string id in nodes.Keys) if (!reached.Contains(id)) Add("ERROR", "STAGING_NODE_UNREACHABLE", id, "nodes", "Node is unreachable from opening and supported exits.");
            foreach (string id in sets.Keys) if (!usedSets.Contains(id)) Add("ERROR", "STAGING_SET_UNREACHABLE", id, "choiceSets", "Choice set has no reachable consumer.");
            foreach (string id in gates.Keys) if (!usedGates.Contains(id)) Add("ERROR", "STAGING_GATE_UNREACHABLE", id, "gates", "Gate has no reachable consumer.");
            foreach (string id in operations.Keys) if (!usedOperations.Contains(id)) Add("ERROR", "STAGING_OPERATION_UNREACHABLE", id, "operations", "Operation has no reachable node or Style consumer.");
        }

        private Dictionary<string, T> Index<T>(T[] values, Func<T, string> key, string property) where T : class
        {
            var result = new Dictionary<string, T>(StringComparer.Ordinal);
            foreach (var value in values ?? Array.Empty<T>())
            {
                if (value == null || string.IsNullOrWhiteSpace(key(value)) || result.ContainsKey(key(value)))
                    Add("ERROR", "STAGING_RECORD_INVALID", value == null ? "" : key(value), property, "Null, empty or duplicate record identity.");
                else result.Add(key(value), value);
            }
            return result;
        }
        private void NodeTarget(Dictionary<string, CoreStagingNode> nodes, string id, string property, bool optional)
        {
            if (optional && string.IsNullOrEmpty(id)) return;
            Id(id, "Node", property);
            if (!nodes.ContainsKey(id ?? "")) Add("ERROR", "STAGING_NODE_TARGET_MISSING", id, property, "Exact Node target does not resolve in this event.");
        }
        private void References(CoreStagingReference[] references, string property)
        {
            foreach (var reference in references ?? Array.Empty<CoreStagingReference>())
                if (reference == null) Add("ERROR", "STAGING_REFERENCE_NULL", "", property, "Null reference.");
                else
                {
                    if (string.IsNullOrWhiteSpace(reference.kind)) Add("ERROR", "STAGING_REFERENCE_KIND_MISSING", reference.id, property, "Reference kind is required.");
                    Id(reference.id, reference.kind, property + "." + reference.propertyPath);
                    Proof(reference.meaningProof, property + "." + reference.propertyPath, reference);
                }
        }
        private void CheckChoiceOperation(CoreStagingEvent value, CoreStagingChoiceSet set, CoreStagingOption option,
            Dictionary<string, CoreStagingOperation> operations, string property)
        {
            if (set.kind != "STYLE" && set.kind != "RESPONSIBILITY") return;
            string expectedType = set.kind == "STYLE" ? "ADD_STYLE_OBSERVATION" : "ADD_JOB_SELECTION";
            int count = 0;
            foreach (var operation in operations.Values)
                if (operation.type == expectedType && operation.sourceChoiceId == option.choiceId)
                {
                    count++;
                    if (operation.sourceEventId != value.eventId || operation.key != (set.kind == "STYLE" ? set.axisId : option.jobId) ||
                        (set.kind == "STYLE" && operation.value != option.sideId))
                        Add("ERROR", "STAGING_EVIDENCE_PAYLOAD_MISMATCH", operation.operationId, property,
                            "Operation Event/Choice/key/value must equal the approved option linkage.");
                }
            if (count != 1) Add("ERROR", "STAGING_EVIDENCE_CARDINALITY", option.choiceId, property,
                "Each Responsibility/Style option requires exactly one source-choice Operation of its kind.");
        }

        private void Walk(string id, Dictionary<string, CoreStagingNode> nodes,
            Dictionary<string, CoreStagingChoiceSet> sets, Dictionary<string, CoreStagingGate> gates,
            Dictionary<string, CoreStagingOperation> operations, HashSet<string> branchPath,
            HashSet<string> reached, HashSet<string> usedSets, HashSet<string> usedGates, HashSet<string> usedOperations,
            string responsibility, string branchId, int responsibilityCount, int jobCount, int styleCount, int resultCount,
            HashSet<string> basicPerformedStats, string pendingActionStat, string pendingActionStage)
        {
            if (!nodes.TryGetValue(id ?? "", out var node)) return;
            if (++pathChecks > 10000)
            { if (pathChecks == 10001) Add("ERROR", "STAGING_PATH_LIMIT", id, "nodes", "Static path check limit exceeded; acceptance is not inferred."); return; }
            if (!branchPath.Add(id)) { Add("ERROR", "STAGING_GRAPH_CYCLE", id, "nodes", "Cycles require a separately supported Runtime contract."); return; }
            reached.Add(id);
            if (!string.IsNullOrEmpty(pendingActionStage) && (node.nodeType == "RESULT" || node.nodeType == "COMPLETE" ||
                node.nodeType == "RESPONSIBILITY_CHOICE" || node.nodeType == "STYLE_CHOICE" ||
                node.nodeType == "STAT_GATE_BASIC" || node.nodeType == "STAT_GATE_DEEP"))
                Add("ERROR", "STAGING_STAT_ACTION_BYPASSED", id, "nodes", "An enabled Gate must consume its matching Stat Action before another Gate/Choice/Result/Complete.");
            if (node.nodeType == "STAT_ACTION_BASIC" || node.nodeType == "STAT_ACTION_DEEP")
            {
                string stage = node.nodeType == "STAT_ACTION_BASIC" ? "BASIC" : "DEEP";
                if (pendingActionStage != stage || string.IsNullOrWhiteSpace(pendingActionStat))
                    Add("ERROR", "STAGING_STAT_ACTION_GATE_MISSING", id, "nodes", "Stat Action must follow the enabled outcome of its matching stage Gate.");
                else if (stage == "BASIC") basicPerformedStats.Add(pendingActionStat);
                else if (!basicPerformedStats.Contains(pendingActionStat))
                    Add("ERROR", "STAGING_DEEP_BASIC_REQUIRED", id, "nodes", "Deep Action requires an actual Basic Action for the same Stat on this path.");
                pendingActionStat = ""; pendingActionStage = "";
            }
            foreach (var operationId in node.resultOperationIds ?? Array.Empty<string>())
                if (operations.TryGetValue(operationId ?? "", out var operation))
                {
                    usedOperations.Add(operationId);
                    if (operation.type == "ADD_JOB_SELECTION")
                    {
                        jobCount++;
                        if (operation.sourceChoiceId != responsibility || responsibilityCount != 1)
                            Add("ERROR", "STAGING_JOB_TIMING_MISMATCH", operationId, "nodes[" + id + "]", "Job Evidence must follow its selected Responsibility on that path.");
                    }
                    if (operation.type == "ADD_STYLE_OBSERVATION")
                        Add("ERROR", "STAGING_STYLE_DOUBLE_CONSUMER", operationId, "nodes[" + id + "]", "Style Operations are consumed by source Choice; attaching them to nodes risks duplicate application.");
                }
            if (node.nodeType == "RESULT") resultCount++;
            if (node.nodeType == "COMPLETE")
            {
                if (responsibilityCount != 1 || jobCount != 1 || styleCount != 1 || resultCount != 1)
                    Add("ERROR", "STAGING_PATH_EVIDENCE_COUNTS", id, "nodes", "Every standard terminal path requires one Responsibility, Job effect, primary Style and Result.");
                return;
            }
            if (node.nodeType == "RESPONSIBILITY_CHOICE" || node.nodeType == "STYLE_CHOICE")
            {
                if (!sets.TryGetValue(node.choiceSetId ?? "", out var set)) return;
                usedSets.Add(set.choiceSetId);
                bool style = node.nodeType == "STYLE_CHOICE";
                if (style && (set.branchId != branchId || jobCount != 1 || responsibilityCount != 1))
                    Add("ERROR", "STAGING_STYLE_BRANCH_TIMING", set.choiceSetId, "nodes[" + id + "]", "Style must follow the selected Branch and exactly one Job effect.");
                foreach (var option in set.options ?? Array.Empty<CoreStagingOption>())
                {
                    if (option == null) continue;
                    if (style) foreach (var operation in operations.Values)
                        if (operation.sourceChoiceId == option.choiceId && operation.type == "ADD_STYLE_OBSERVATION") usedOperations.Add(operation.operationId);
                    Walk(option.nextNodeId, nodes, sets, gates, operations, new HashSet<string>(branchPath, StringComparer.Ordinal),
                        reached, usedSets, usedGates, usedOperations, style ? responsibility : option.choiceId,
                        style ? branchId : option.branchId, responsibilityCount + (style ? 0 : 1), jobCount,
                        styleCount + (style ? 1 : 0), resultCount,
                        new HashSet<string>(basicPerformedStats, StringComparer.Ordinal), pendingActionStat, pendingActionStage);
                }
                return;
            }
            if (node.nodeType == "STAT_GATE_BASIC" || node.nodeType == "STAT_GATE_DEEP")
            {
                if (node.conditionRoutes == null || node.conditionRoutes.Length != 1 || !gates.TryGetValue(node.conditionRoutes[0] ?? "", out var gate)) return;
                usedGates.Add(gate.gateId);
                if (gate.stage == "DEEP" && !basicPerformedStats.Contains(gate.statId ?? ""))
                    Add("ERROR", "STAGING_DEEP_BASIC_REQUIRED", gate.gateId, "nodes[" + id + "]", "Deep Gate requires the same Stat's Basic Action to have been performed on this path.");
                foreach (bool enabled in new[] { true, false })
                {
                    string target = enabled ? gate.enabledNextNodeId : gate.lockedNextNodeId;
                    Walk(target, nodes, sets, gates, operations, new HashSet<string>(branchPath, StringComparer.Ordinal),
                        reached, usedSets, usedGates, usedOperations, responsibility, branchId, responsibilityCount, jobCount, styleCount, resultCount,
                        new HashSet<string>(basicPerformedStats, StringComparer.Ordinal), enabled ? gate.statId : "", enabled ? gate.stage : "");
                }
                return;
            }
            Walk(node.nextNodeId, nodes, sets, gates, operations, branchPath, reached, usedSets, usedGates, usedOperations,
                responsibility, branchId, responsibilityCount, jobCount, styleCount, resultCount,
                basicPerformedStats, pendingActionStat, pendingActionStage);
        }
        private void Add(string severity, string code, string id, string property, string message)
        {
            findings.Add(new RegistryFinding { severity = severity, code = code, id = id ?? "", kind = "",
                path = path, propertyPath = property ?? "", eventId = eventId, source = "", message = message ?? "" });
        }
    }
}
#endif
