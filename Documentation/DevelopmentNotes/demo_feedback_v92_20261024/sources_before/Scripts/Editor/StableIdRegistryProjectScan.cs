#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [Serializable] public sealed class RegistrySemanticTargets
    {
        public string status;
        public RegistrySemanticExpectation[] expectations;
        public RegistrySaveGap[] saveGaps;
    }
    [Serializable] public sealed class RegistrySemanticExpectation
    {
        public string eventId, selectorKind, selectorId, jobId, axisId, source, notes;
        // Zero preserves older unversioned comparison packets. A positive version
        // prevents a historical S/N or T/F target from being applied to new J/P work.
        public int contentVersion;
    }
    [Serializable] public sealed class RegistrySaveGap { public string code, source, message; }
    [Serializable] public sealed class RegistrySemanticRow
    {
        public string eventId, choiceId, branchId, currentJobId, currentAxisId, targetJobId, targetAxisId, source, status;
    }
    [Serializable] public sealed class RegistryInputHash { public string path, sha256; }
    [Serializable] public sealed class RegistryObservedId
    {
        public string id, kind, registryStatus;
        public List<string> paths = new List<string>();
    }
    [Serializable] public sealed class RegistryScanReport
    {
        public string status = "PREPARED / DRY-RUN";
        public string scope = "Effective fresh Core definitions (including explicit version loaders) + serialized production StableId references; exact legacy assets remain historical/resume-only; no player-save load";
        public string registryLock = "NOT_DECLARED";
        public int saveVersion, declaredEntries, currentReferences, historicalReferences, currentCoreEvents, historicalCoreEvents, unclassifiedCoreEvents;
        public List<RegistryInputHash> inputHashes = new List<RegistryInputHash>();
        public List<RegistryReference> references = new List<RegistryReference>();
        public List<RegistryObservedId> observed = new List<RegistryObservedId>();
        public List<RegistryFinding> findings = new List<RegistryFinding>();
        public List<RegistrySemanticRow> semanticRows = new List<RegistrySemanticRow>();
        public List<RegistrySaveGap> saveGaps = new List<RegistrySaveGap>();
        public int errors, gaps;
    }
    public static class StableIdRegistryProjectScan
    {
        public const string LedgerPath = "Tools/RegistryValidation_20261006/canon-source-ledger.json";
        public const string TargetsPath = "Tools/RegistryValidation_20261006/semantic-targets.json";
        public const string CatalogPath = "Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset";

        public static RegistryScanReport Scan(RegistrySourceLedger ledger, RegistrySemanticTargets targets,
            string ledgerPath = LedgerPath, string targetsPath = TargetsPath)
        {
            var validation = new StableIdRegistryValidation(ledger);
            if (validation.Count("ERROR") != 0)
                throw new InvalidOperationException("Source ledger structural errors: " +
                    string.Join("; ", validation.Findings.Select(f => f.code + ":" + f.id)));
            if (targets == null || targets.expectations == null)
                throw new InvalidOperationException("Semantic comparison targets are required.");
            var report = new RegistryScanReport { saveVersion = UDT3.State.RunState.CurrentSaveVersion,
                declaredEntries = ledger.entries.Length };
            var paths = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/_UDT3" })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p, StringComparer.Ordinal).ToArray();
            var catalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(CatalogPath);
            if (catalog == null || catalog.CoreEvents == null)
                throw new InvalidOperationException("Current Catalog is unavailable; audit scope cannot be silently reduced.");
            var currentPaths = new HashSet<string>(StringComparer.Ordinal);
            var currentIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var definition in catalog.CoreEvents)
            {
                if (definition == null)
                {
                    validation.Add("ERROR", "CATALOG_NULL_EVENT", "", "CoreEvent", CatalogPath, "coreEvents", "", "", "Missing current event Asset.");
                    continue;
                }
                if (!currentIds.Add(definition.EventId.Value ?? ""))
                    validation.Add("ERROR", "CATALOG_DUPLICATE_EVENT", definition.EventId.Value, "CoreEvent",
                        CatalogPath, "coreEvents", definition.EventId.Value, "", "Repeated current event identity.");
                // The Catalog retains the old C01 asset so an existing save can
                // resume its original meaning. The life host explicitly selects
                // v3 for fresh entry; use that same resolver for current authoring.
                var freshDefinition = C01ContentVersionResolver.ForNewEntry(definition);
                if (freshDefinition == null)
                    validation.Add("ERROR", "EXPLICIT_CURRENT_CONTENT_MISSING", definition.EventId.Value, "CoreEvent",
                        CatalogPath, "coreEvents", definition.EventId.Value, "", "The fresh-entry version loader cannot resolve its current definition.");
                else currentPaths.Add(AssetDatabase.GetAssetPath(freshDefinition));
            }
            if (catalog.FindDefaultEvent() == null)
                validation.Add("ERROR", "CATALOG_DEFAULT_MISSING", catalog.DefaultEventId.Value, "CoreEvent",
                    CatalogPath, "defaultEventId", "", "", "Default must resolve within the current Catalog.");
            var observed = new Dictionary<string, RegistryObservedId>(StringComparer.Ordinal);
            foreach (var path in paths)
            {
                var asset = AssetDatabase.LoadMainAssetAtPath(path) as ScriptableObject;
                if (asset == null) continue;
                var definition = asset as CoreEventDefinition;
                string scope = definition == null ? "Current" : StableIdRegistryValidation.ClassifyCoreAsset(
                    path, AssetDatabase.AssetPathToGUID(path), currentPaths.Contains(path), ledger.historicalCoreAssets);
                string eventId = definition == null ? "" : definition.EventId.Value;
                if (definition != null)
                {
                    if (scope == "Current") report.currentCoreEvents++;
                    else if (scope == "Historical") report.historicalCoreEvents++;
                    else
                    {
                        report.unclassifiedCoreEvents++;
                        validation.Add("ERROR", "CORE_ASSET_SCOPE_UNCLASSIFIED", eventId, "CoreEvent",
                            path, "", eventId, "", "Catalog-excluded content is not automatically Historical.");
                    }
                }
                report.inputHashes.Add(new RegistryInputHash { path = path, sha256 = Hash(path) });
                var localIds = LocalDefinitions(asset, validation, path, eventId);
                using (var serialized = new SerializedObject(asset))
                {
                    var property = serialized.GetIterator();
                    while (property.Next(true))
                    {
                        if (property.type != "StableId") continue;
                        var value = property.FindPropertyRelative("value");
                        if (value == null || string.IsNullOrWhiteSpace(value.stringValue)) continue;
                        string id = value.stringValue;
                        string field = property.name;
                        string enumKind = field == "nodeType" ? "CoreNodeType" :
                            field == "stage" && definition != null ? "StatDepthStage" :
                            field == "type" && property.propertyPath.StartsWith("resultOperations.", StringComparison.Ordinal)
                                ? "ResultOperationType" : "";
                        if (enumKind.Length > 0)
                        {
                            if (!validation.ContainsEnum(enumKind, id))
                                validation.Add(scope == "Historical" ? "INFO" : "ERROR", "ENUM_REFERENCE_UNKNOWN", id,
                                    enumKind, path, property.propertyPath, eventId, "", "Value is absent from its typed enum domain.");
                            continue;
                        }
                        var entry = validation.Find(id);
                        string kind = TypedKind(field, entry == null ? StableIdRegistryValidation.InferKind(id) : entry.kind);
                        if (string.IsNullOrEmpty(kind)) kind = "ObservedStableId";
                        var reference = new RegistryReference { id = id, kind = kind, scope = scope, path = path,
                            propertyPath = property.propertyPath, eventId = eventId, localDefinition = localIds.Contains(id) };
                        report.references.Add(reference);
                        if (scope == "Current") report.currentReferences++; else report.historicalReferences++;
                        validation.Check(reference);
                        if (!observed.TryGetValue(id, out var item))
                        {
                            item = new RegistryObservedId { id = id, kind = kind, registryStatus = entry == null
                                ? "ObservedUnverified" : entry.status };
                            observed.Add(id, item);
                        }
                        if (!item.paths.Contains(path)) item.paths.Add(path);
                    }
                }
                if (definition != null && scope == "Current")
                {
                    CheckGraph(definition, path, validation);
                    CheckSemantics(definition, path, targets, validation, report);
                    CheckEvidenceOperations(definition, path, validation);
                    foreach (var payload in definition.CompletionPayloads)
                        if (payload != null && definition.FindNode(payload.SourceResultNodeId.Value) == null)
                            validation.Add("ERROR", "COMPLETION_SOURCE_NODE_MISSING", payload.SourceResultNodeId.Value,
                                "Node", path, "completionPayloads", eventId, "", "Completion source must resolve in this Event.");
                    foreach (var block in definition.DialoguePresentationBlocks)
                        if (block != null && !string.IsNullOrWhiteSpace(block.SourceNodeId.Value) &&
                            definition.FindNode(block.SourceNodeId.Value) == null)
                            validation.Add("ERROR", "PRESENTATION_SOURCE_NODE_MISSING", block.SourceNodeId.Value,
                                "Node", path, "dialoguePresentationBlocks", eventId, "", "Presentation fallback source cannot resolve.");
                    foreach (var operation in definition.ResultOperations)
                    {
                        if (operation == null) continue;
                        string kind = operation.Type.Value == ResultOperationTypeIds.AddStyleObservation ? "StyleSide" :
                            operation.Type.Value == ResultOperationTypeIds.SetNpcMemoryTag ? "Memory" : "";
                        if (kind.Length > 0 && !string.IsNullOrWhiteSpace(operation.Value))
                        {
                            var reference = new RegistryReference { id = operation.Value, kind = kind, scope = "Current",
                                path = path, eventId = eventId, propertyPath = "resultOperations[" + operation.OperationId.Value + "].value" };
                            validation.Check(reference);
                            report.references.Add(reference); report.currentReferences++;
                        }
                    }
                }
            }
            report.observed = observed.Values.OrderBy(o => o.id, StringComparer.Ordinal).ToList();
            report.findings = validation.Findings;
            report.errors = validation.Count("ERROR"); report.gaps = validation.Count("GAP");
            report.saveGaps.AddRange(targets.saveGaps ?? Array.Empty<RegistrySaveGap>());
            foreach (var path in new[] { ledgerPath, targetsPath })
                report.inputHashes.Add(new RegistryInputHash { path = path, sha256 = Hash(path) });
            return report;
        }
        private static string TypedKind(string field, string inferred)
        {
            switch (field)
            {
                case "eventId": case "sourceEventId": case "defaultEventId": return "CoreEvent";
                case "jobId": return "Job";
                case "primaryStatId": case "statId": return "Stat";
                case "axis": return "StyleAxis";
                case "styleSide": return "StyleSide";
                case "ownerNpcId": case "npcMemoryNpcId": return "Npc";
                case "modeId": return "ActivityMode";
                case "activityId": return "ActivityCard";
                case "gateId": return "Gate";
                case "nodeId": case "openingNodeId": case "nextNodeId": case "sourceNodeId":
                case "sourceResultNodeId": case "enabledNextNodeId": case "lockedNextNodeId": return "Node";
                case "choiceSetId": return "ChoiceSet";
                case "choiceId": case "sourceChoiceId": return "Choice";
                case "dialogueBlockId": return "Dialogue";
                case "operationId": case "npcMemoryOperationId": return "Operation";
                default: return inferred;
            }
        }
        private static HashSet<string> LocalDefinitions(ScriptableObject asset,
            StableIdRegistryValidation validation, string path, string eventId)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            using (var serialized = new SerializedObject(asset))
            {
                var property = serialized.GetIterator();
                while (property.Next(true))
                {
                    if (property.type != "StableId") continue;
                    var value = property.FindPropertyRelative("value");
                    if (value == null || string.IsNullOrWhiteSpace(value.stringValue)) continue;
                    string p = property.propertyPath, name = property.name;
                    bool declaration =
                        (name == "eventId" && asset is CoreEventDefinition) ||
                        (name == "nodeId" && p.StartsWith("nodes.", StringComparison.Ordinal)) ||
                        (name == "operationId" && p.StartsWith("resultOperations.", StringComparison.Ordinal)) ||
                        (name == "choiceSetId" && (p.StartsWith("responsibilityChoiceSets.", StringComparison.Ordinal) ||
                            p.StartsWith("styleChoiceSets.", StringComparison.Ordinal))) ||
                        (name == "choiceId" && (p.Contains(".options.") || p.Contains(".optionLeft.") || p.Contains(".optionRight."))) ||
                        (name == "gateId" && p.StartsWith("statGates.", StringComparison.Ordinal)) ||
                        (name == "dialogueBlockId" && p.StartsWith("dialoguePresentationBlocks.", StringComparison.Ordinal)) ||
                        name == "variantId" ||
                        (name == "modeId" && p.StartsWith("modes.", StringComparison.Ordinal)) ||
                        (name == "activityId" && p.StartsWith("cards.", StringComparison.Ordinal));
                    if (declaration && !ids.Add(value.stringValue))
                        validation.Add("ERROR", "LOCAL_DUPLICATE_DEFINITION", value.stringValue,
                            StableIdRegistryValidation.InferKind(value.stringValue), path, p, eventId, "",
                            "Duplicate structural declaration in one Asset.");
                }
            }
            return ids;
        }
        private static void CheckGraph(CoreEventDefinition definition, string path, StableIdRegistryValidation validation)
        {
            string eventId = definition.EventId.Value;
            var visited = new HashSet<string>(StringComparer.Ordinal);
            var queue = new Queue<string>();
            queue.Enqueue(definition.OpeningNodeId.Value ?? "");
            while (queue.Count > 0)
            {
                string id = queue.Dequeue();
                if (string.IsNullOrWhiteSpace(id) || !visited.Add(id)) continue;
                var node = definition.FindNode(id);
                if (node == null)
                {
                    validation.Add("ERROR", "GRAPH_NODE_MISSING", id, "Node", path, "nodes", eventId, "", "Reachable Node is missing.");
                    continue;
                }
                Enqueue(queue, node.NextNodeId.Value);
                if (C01SequentialContent.IsSequential(definition) &&
                    node.NodeId.Value == C01SequentialContent.NodePrefix + "WORLD_HANDOFF")
                    Enqueue(queue, C01SequentialContent.NodePrefix + "NAME_KNOWN");
                if (!string.IsNullOrWhiteSpace(node.DialogueBlockId.Value) &&
                    definition.FindDialoguePresentationBlockForNode(node) == null)
                    validation.Add("ERROR", "GRAPH_DIALOGUE_MISSING", node.DialogueBlockId.Value, "Dialogue",
                        path, "nodes[" + id + "].dialogueBlockId", eventId, "",
                        "Explicit dialogue ID and SourceNodeId fallback both fail to resolve.");
                foreach (var operationId in node.ResultOperationIds)
                    if (definition.FindResultOperation(operationId.Value) == null)
                        validation.Add("ERROR", "GRAPH_OPERATION_MISSING", operationId.Value, "Operation", path,
                            "nodes[" + id + "].resultOperationIds", eventId, "", "Node operation cannot resolve.");
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    var choices = definition.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                    if (choices == null) MissingSet(node, path, eventId, validation);
                    else foreach (var option in choices.Options) if (option != null) Enqueue(queue, option.NextNodeId.Value);
                }
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                {
                    var choices = definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    if (choices == null) MissingSet(node, path, eventId, validation);
                    else
                    {
                        validation.CheckAxisSides(choices.Axis.Value, choices.OptionLeft == null ? "" : choices.OptionLeft.StyleSide.Value,
                            choices.OptionRight == null ? "" : choices.OptionRight.StyleSide.Value, path, choices.ChoiceSetId.Value);
                        foreach (var option in new[] { choices.OptionLeft, choices.OptionRight })
                        {
                            if (option == null) continue;
                            Enqueue(queue, option.NextNodeId.Value);
                            if (definition.FindResultOperationBySourceChoice(option.ChoiceId.Value,
                                    ResultOperationTypeIds.AddStyleObservation) == null)
                                validation.Add("ERROR", "STYLE_OPERATION_MISSING", option.ChoiceId.Value, "Choice", path,
                                    "styleChoiceSets", eventId, "", "Style choice has no source-choice operation.");
                        }
                    }
                }
                else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                {
                    var gate = node.ConditionRoutes.Count == 0 ? null : definition.FindStatGate(node.ConditionRoutes[0].Value);
                    if (gate == null)
                        validation.Add("ERROR", "GRAPH_GATE_MISSING", id, "Gate", path, "conditionRoutes", eventId, "",
                            "Stat Gate resolves through ConditionRoutes[0].");
                    else { Enqueue(queue, gate.EnabledNextNodeId.Value); Enqueue(queue, gate.LockedNextNodeId.Value); }
                }
            }
            foreach (var node in definition.Nodes)
                if (node != null && !visited.Contains(node.NodeId.Value ?? ""))
                    validation.Add("ERROR", "GRAPH_UNREACHABLE_NODE", node.NodeId.Value, "Node", path, "nodes", eventId, "",
                        "Declaration is unreachable from opening, choices and gate outcomes.");
        }
        private static void MissingSet(CoreNode node, string path, string eventId, StableIdRegistryValidation validation) =>
            validation.Add("ERROR", "GRAPH_CHOICE_SET_MISSING", node.ChoiceSetId.Value, "ChoiceSet", path,
                "nodes[" + node.NodeId.Value + "].choiceSetId", eventId, "", "Required choice set is missing or blank.");
        private static void Enqueue(Queue<string> queue, string id) { if (!string.IsNullOrWhiteSpace(id)) queue.Enqueue(id); }

        private static void CheckEvidenceOperations(CoreEventDefinition definition, string path,
            StableIdRegistryValidation validation)
        {
            foreach (var set in definition.ResponsibilityChoiceSets)
                foreach (var option in set.Options)
                {
                    if (option == null) continue;
                    var operations = definition.ResultOperations.Where(o => o != null &&
                        o.Type.Value == ResultOperationTypeIds.AddJobSelection &&
                        o.SourceChoiceId.Value == option.ChoiceId.Value).ToArray();
                    if (operations.Length != 1)
                        validation.Add("ERROR", "JOB_OPERATION_CARDINALITY", option.ChoiceId.Value, "Choice", path,
                            "resultOperations", definition.EventId.Value, "", "Each responsibility requires one Job source operation.");
                    foreach (var operation in operations)
                        validation.CheckEvidencePayload(operation.OperationId.Value, definition.EventId.Value,
                            operation.SourceEventId.Value, option.ChoiceId.Value, operation.SourceChoiceId.Value,
                            option.JobId.Value, operation.Key.Value, null, operation.Value, path);
                }
            foreach (var set in definition.StyleChoiceSets)
                foreach (var option in new[] { set.OptionLeft, set.OptionRight })
                {
                    if (option == null) continue;
                    var operations = definition.ResultOperations.Where(o => o != null &&
                        o.Type.Value == ResultOperationTypeIds.AddStyleObservation &&
                        o.SourceChoiceId.Value == option.ChoiceId.Value).ToArray();
                    if (operations.Length != 1)
                        validation.Add("ERROR", "STYLE_OPERATION_CARDINALITY", option.ChoiceId.Value, "Choice", path,
                            "resultOperations", definition.EventId.Value, "", "Each Style choice requires one source operation.");
                    foreach (var operation in operations)
                        validation.CheckEvidencePayload(operation.OperationId.Value, definition.EventId.Value,
                            operation.SourceEventId.Value, option.ChoiceId.Value, operation.SourceChoiceId.Value,
                            set.Axis.Value, operation.Key.Value, option.StyleSide.Value, operation.Value, path);
                }
        }

        private static void CheckSemantics(CoreEventDefinition definition, string path, RegistrySemanticTargets targets,
            StableIdRegistryValidation validation, RegistryScanReport report)
        {
            foreach (var expected in targets.expectations)
            {
                if (expected == null || expected.eventId != definition.EventId.Value ||
                    expected.contentVersion > 0 && expected.contentVersion != definition.ContentVersion) continue;
                var options = definition.ResponsibilityChoiceSets.SelectMany(s => s.Options).Where(o => o != null);
                var matches = options.Where(o => expected.selectorKind == "Job" ? o.JobId.Value == expected.selectorId :
                    expected.selectorKind == "Choice" && o.ChoiceId.Value == expected.selectorId).ToArray();
                if (matches.Length != 1)
                {
                    validation.Add("ERROR", "SEMANTIC_SELECTOR_AMBIGUOUS", expected.selectorId, expected.selectorKind,
                        path, "responsibilityChoiceSets", expected.eventId, expected.source,
                        "Comparison selector must resolve once; no new Branch ID is inferred.");
                    continue;
                }
                var option = matches[0];
                var styles = definition.StyleChoiceSets.Where(s => s != null && s.BranchId == option.BranchId).ToArray();
                string axis = styles.Length == 1 ? styles[0].Axis.Value : "";
                string status = "MATCH";
                if (option.JobId.Value != expected.jobId)
                {
                    status = "JOB_MEANING_CONFLICT";
                    validation.Add("ERROR", status, option.ChoiceId.Value, "Choice", path, "responsibilityChoiceSets",
                        expected.eventId, expected.source, "Actual " + option.JobId.Value + "; target " + expected.jobId +
                        ". This comparison does not authorize automatic migration.");
                }
                if (axis != expected.axisId)
                {
                    status = status == "MATCH" ? "STYLE_MEANING_CONFLICT" : status + "+STYLE_MEANING_CONFLICT";
                    validation.Add("ERROR", styles.Length == 0 ? "STYLE_DEFINITION_MISSING" : "STYLE_MEANING_CONFLICT",
                        option.ChoiceId.Value, "Choice", path, "styleChoiceSets", expected.eventId, expected.source,
                        "Actual axis " + (axis == "" ? "(missing/ambiguous)" : axis) + "; target " + expected.axisId +
                        ". Stable IDs are not swapped by display order.");
                }
                report.semanticRows.Add(new RegistrySemanticRow { eventId = expected.eventId, choiceId = option.ChoiceId.Value,
                    branchId = option.BranchId, currentJobId = option.JobId.Value, currentAxisId = axis,
                    targetJobId = expected.jobId, targetAxisId = expected.axisId, source = expected.source, status = status });
            }
        }
        public static string Hash(string path)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
    }
}
#endif

