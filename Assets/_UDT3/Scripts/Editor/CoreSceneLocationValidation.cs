#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Read-only current-authoring diagnostics. No content, registry or Save is changed.
    /// ID approval and a place's narrative binding are separate from lookup success.
    /// </summary>
    public static class CoreSceneLocationValidation
    {
        public static List<RegistryFinding> Validate(CoreEventDefinition definition,
            RegistrySourceLedger ledger, string assetPath = "")
        {
            var findings = new List<RegistryFinding>();
            string eventId = definition == null ? "" : definition.EventId.Value;
            if (definition == null)
            {
                Add(findings, "ERROR", "SCENE_DEFINITION_MISSING", "", assetPath,
                    "", eventId, "", "Core event definition is required.");
                return findings;
            }
            if (!CoreEventContentSchema.IsSupported(definition.ContentSchemaVersion))
                Add(findings, "ERROR", "SCENE_SCHEMA_UNSUPPORTED", "", assetPath,
                    "contentSchemaVersion", eventId, "", "Supported content schemas are 1 and 2.");
            if (definition.ContentVersion < 1)
                Add(findings, "ERROR", "SCENE_CONTENT_VERSION_INVALID", "", assetPath,
                    "contentVersion", eventId, "", "Content version must be positive.");

            var registry = new StableIdRegistryValidation(ledger);
            if (registry.Count("ERROR") != 0)
            {
                findings.AddRange(registry.Findings);
                Add(findings, "ERROR", "SCENE_LEDGER_INVALID", "", assetPath,
                    "", eventId, "", "Location approval cannot be checked against an invalid source ledger.");
                return findings;
            }
            CheckLocation(definition.LocationId.Value, registry, findings,
                assetPath, "locationId", eventId);
            if (definition.Nodes == null || definition.Nodes.Count == 0)
            {
                Add(findings, "ERROR", "SCENE_NODES_MISSING", "", assetPath,
                    "nodes", eventId, "", "Node declarations are required.");
                return findings;
            }
            var nodeIds = new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < definition.Nodes.Count; index++)
            {
                CoreNode node = definition.Nodes[index];
                string property = "nodes.Array.data[" + index + "]";
                if (node == null)
                {
                    Add(findings, "ERROR", "SCENE_NODE_NULL", "", assetPath,
                        property, eventId, "", "A null Node cannot declare a place.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(node.NodeId.Value))
                    Add(findings, "ERROR", "SCENE_NODE_ID_INVALID", "", assetPath,
                        property + ".nodeId", eventId, "", "Node identity is required.");
                else if (!nodeIds.Add(node.NodeId.Value))
                    Add(findings, "ERROR", "SCENE_NODE_ID_DUPLICATE", node.NodeId.Value, assetPath,
                        property + ".nodeId", eventId, "", "Node identity is ambiguous within this Event.");

                string nodeLocation = node.SceneLocationId.Value;
                CheckLocation(nodeLocation, registry, findings,
                    assetPath, property + ".sceneLocationId", eventId);
                if (!string.IsNullOrWhiteSpace(nodeLocation) &&
                    definition.ContentSchemaVersion == CoreEventContentSchema.LegacyVersion)
                    Add(findings, "ERROR", "SCENE_LOCATION_REQUIRES_SCHEMA2", nodeLocation,
                        assetPath, property + ".sceneLocationId", eventId, "",
                        "A nonempty Node location override requires content schema 2.");
                if (string.IsNullOrWhiteSpace(nodeLocation) &&
                    string.IsNullOrWhiteSpace(definition.LocationId.Value))
                    Add(findings, "GAP", "SCENE_LOCATION_MISSING", node.NodeId.Value, assetPath,
                        property + ".sceneLocationId", eventId, "",
                        "Canon Handoff Gap: Node and Event locations are both empty; no place is inferred.");
            }
            return findings;
        }

        private static void CheckLocation(string id, StableIdRegistryValidation registry,
            List<RegistryFinding> findings, string path, string property, string eventId)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            RegistryEntry entry = registry.Find(id);
            if (!CoreSceneLocationResolver.IsLocationIdShape(id))
            {
                Add(findings, "ERROR", "SCENE_LOCATION_NAMESPACE", id, path,
                    property, eventId, entry == null ? "" : entry.source,
                    "A Location reference must use the exact LOC_ Stable ID syntax.");
                return;
            }
            if (entry == null)
            {
                Add(findings, "ERROR", "SCENE_LOCATION_UNREGISTERED", id, path,
                    property, eventId, "", "The exact Location ID is absent from the source ledger.");
                return;
            }
            if (!StableIdRegistryValidation.SameKind(entry.kind, "Location"))
            {
                Add(findings, "ERROR", "SCENE_LOCATION_KIND", id, path,
                    property, eventId, entry.source, "The registered kind is not Location.");
                return;
            }
            if (entry.status == "ApprovedExisting") return;
            if (entry.status == "CurrentTargetReview" || entry.status == "ObservedUnverified" ||
                entry.status == "Candidate")
                Add(findings, "GAP", "SCENE_LOCATION_APPROVAL_PENDING", id, path,
                    property, eventId, entry.source,
                    "Location approval remains unverified or REVIEW; no promotion is applied.");
            else
                Add(findings, "ERROR", "SCENE_LOCATION_DEPRECATED", id, path,
                    property, eventId, entry.source,
                    "Current content cannot use Location status " + entry.status + ".");
        }

        private static void Add(List<RegistryFinding> findings, string severity,
            string code, string id, string path, string property, string eventId,
            string source, string message)
        {
            findings.Add(new RegistryFinding { severity = severity, code = code,
                id = id ?? "", kind = "Location", path = path ?? "",
                propertyPath = property ?? "", eventId = eventId ?? "",
                source = source ?? "", message = message });
        }
    }
}
#endif
