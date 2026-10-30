using System;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>
    /// Resolves the declared place for an actual Node without changing Runtime state.
    /// Resolution does not approve an ID: registry membership and canonical content
    /// bindings are checked separately by the Editor authoring validator.
    /// </summary>
    public static class CoreSceneLocationResolver
    {
        public static bool TryResolve(CoreEventDefinition definition, string nodeId,
            out StableId locationId, out string source, out string reason)
        {
            locationId = default;
            source = "None";
            reason = "";
            if (definition == null)
            {
                reason = "Core event definition is missing.";
                return false;
            }
            if (!CoreEventContentSchema.IsSupported(definition.ContentSchemaVersion))
            {
                reason = "Unsupported Core content schema: " + definition.ContentSchemaVersion + ".";
                return false;
            }
            if (definition.ContentVersion < 1)
            {
                reason = "Core content version must be positive.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(nodeId) || definition.Nodes == null)
            {
                reason = "An actual Core Node is required for location resolution.";
                return false;
            }

            CoreNode selected = null;
            foreach (CoreNode candidate in definition.Nodes)
            {
                if (candidate == null || candidate.NodeId.Value != nodeId) continue;
                if (selected != null)
                {
                    reason = "Core Node identity is ambiguous: " + nodeId + ".";
                    return false;
                }
                selected = candidate;
            }
            if (selected == null)
            {
                reason = "Core Node is missing: " + nodeId + ".";
                return false;
            }

            string explicitLocation = selected.SceneLocationId.Value;
            if (!string.IsNullOrWhiteSpace(explicitLocation))
            {
                if (definition.ContentSchemaVersion != CoreEventContentSchema.CurrentVersion)
                {
                    reason = "A Node location override requires Core content schema 2.";
                    return false;
                }
                if (!IsLocationIdShape(explicitLocation))
                {
                    reason = "Explicit Node location is not a Location ID; Event fallback is not applied.";
                    return false;
                }
                locationId = selected.SceneLocationId;
                source = "Node";
                return true;
            }

            string eventLocation = definition.LocationId.Value;
            if (!string.IsNullOrWhiteSpace(eventLocation))
            {
                if (!IsLocationIdShape(eventLocation))
                {
                    reason = "Event location is not a Location ID.";
                    return false;
                }
                locationId = definition.LocationId;
                source = "Event";
                return true;
            }

            reason = "Canon Handoff Gap: Node and Event locations are both empty.";
            return false;
        }

        public static bool IsLocationIdShape(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= 4 ||
                !value.StartsWith("LOC_", StringComparison.Ordinal)) return false;
            foreach (char character in value)
                if (character != '_' && (character < 'A' || character > 'Z') &&
                    (character < '0' || character > '9')) return false;
            return true;
        }
    }
}
