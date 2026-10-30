#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace UDT3.EditorTools
{
    // Editor-only authoring evidence. No entry is registered in a player save.
    [Serializable] public sealed class RegistrySourceLedger
    {
        public string status;
        public RegistryEntry[] entries;
        public RegistryRequirement[] requirements;
        public RegistryRequirement[] enumDomains;
        public RegistryAssetScope[] historicalCoreAssets;
    }
    [Serializable] public sealed class RegistryAssetScope { public string path, guid, source; }
    [Serializable] public sealed class RegistryEntry
    {
        public string id, kind, status, source, notes;
        public bool currentTargetReview;
    }
    [Serializable] public sealed class RegistryRequirement
    {
        public string kind;
        public string[] ids;
    }
    [Serializable] public sealed class RegistryFinding
    {
        public string severity, code, id, kind, path, propertyPath, eventId, source, message;
    }
    [Serializable] public sealed class RegistryReference
    {
        public string id, kind, scope, path, propertyPath, eventId;
        // Local declaration is structural evidence, never an approval.
        public bool localDefinition;
    }
    public sealed class StableIdRegistryValidation
    {
        private readonly Dictionary<string, RegistryEntry> entries =
            new Dictionary<string, RegistryEntry>(StringComparer.Ordinal);
        private readonly Dictionary<string, HashSet<string>> enums =
            new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        public readonly List<RegistryFinding> Findings = new List<RegistryFinding>();
        public IEnumerable<RegistryEntry> Entries => entries.Values;

        public StableIdRegistryValidation(RegistrySourceLedger ledger)
        {
            if (ledger == null || ledger.entries == null)
            {
                Add("ERROR", "REGISTRY_INPUT_MISSING", "", "", "", "", "", "", "Source ledger is required.");
                return;
            }
            foreach (var entry in ledger.entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    Add("ERROR", "REGISTRY_EMPTY_ID", "", "", "", "", "", "", "Empty registry definition.");
                    continue;
                }
                if (entries.ContainsKey(entry.id))
                {
                    Add("ERROR", "REGISTRY_DUPLICATE_ID", entry.id, entry.kind, "", "", "", entry.source,
                        "A permanent string ID has more than one definition.");
                    continue;
                }
                entries.Add(entry.id, entry);
                if (!NamespaceMatches(entry.id, entry.kind))
                    Add("ERROR", "REGISTRY_NAMESPACE", entry.id, entry.kind, "", "", "", entry.source,
                        "Definition kind does not match its namespace.");
                if (!IsStatus(entry.status))
                    Add("ERROR", "REGISTRY_STATUS_UNKNOWN", entry.id, entry.kind, "", "", "", entry.source,
                        "Unsupported evidence status; approval is not inferred.");
                if (string.IsNullOrWhiteSpace(entry.source))
                    Add("ERROR", "REGISTRY_SOURCE_MISSING", entry.id, entry.kind, "", "", "", "",
                        "Every declaration must retain its source.");
            }
            foreach (var domain in ledger.enumDomains ?? Array.Empty<RegistryRequirement>())
            {
                if (domain == null || string.IsNullOrWhiteSpace(domain.kind) || enums.ContainsKey(domain.kind))
                {
                    Add("ERROR", "ENUM_DOMAIN_DUPLICATE", "", domain == null ? "" : domain.kind, "", "", "", "",
                        "Enum domains are keyed by type, separately from permanent IDs.");
                    continue;
                }
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var id in domain.ids ?? Array.Empty<string>())
                    if (string.IsNullOrWhiteSpace(id) || !ids.Add(id))
                        Add("ERROR", "ENUM_VALUE_DUPLICATE", id, domain.kind, "", "", "", "",
                            "Empty or duplicate value within one enum domain.");
                enums.Add(domain.kind, ids);
            }
            foreach (var requirement in ledger.requirements ?? Array.Empty<RegistryRequirement>())
            {
                if (requirement == null) continue;
                var requested = new HashSet<string>(StringComparer.Ordinal);
                foreach (var id in requirement.ids ?? Array.Empty<string>())
                {
                    if (!requested.Add(id))
                        Add("ERROR", "REQUIRED_DOMAIN_DUPLICATE", id, requirement.kind, "", "", "", "", "Repeated required ID.");
                    if (!entries.TryGetValue(id ?? "", out var entry) || !SameKind(entry.kind, requirement.kind))
                        Add("ERROR", "REQUIRED_DOMAIN_MISSING", id, requirement.kind, "", "", "", "",
                            "Exact required domain entry is missing or has the wrong kind.");
                    else if (entry.status != "ApprovedExisting" && entry.status != "CurrentTargetReview")
                        Add("ERROR", "REQUIRED_DOMAIN_INACTIVE", id, requirement.kind, "", "", "", entry.source,
                            "Required target is historical, deprecated, unverified or approval-pending.");
                }
                foreach (var entry in entries.Values)
                    if (SameKind(entry.kind, requirement.kind) &&
                        (entry.status == "ApprovedExisting" || entry.status == "CurrentTargetReview") &&
                        !requested.Contains(entry.id))
                        Add("ERROR", "REQUIRED_DOMAIN_EXTRA", entry.id, entry.kind, "", "", "", entry.source,
                            "Unexpected active/target entry in a closed domain.");
            }
        }

        public RegistryEntry Find(string id) => entries.TryGetValue(id ?? "", out var entry) ? entry : null;
        public bool ContainsEnum(string kind, string id) =>
            enums.TryGetValue(kind ?? "", out var domain) && domain.Contains(id ?? "");
        public int Count(string severity)
        {
            int count = 0;
            foreach (var finding in Findings) if (finding.severity == severity) count++;
            return count;
        }
        public void Check(RegistryReference reference)
        {
            if (reference == null || string.IsNullOrWhiteSpace(reference.id)) return;
            var entry = Find(reference.id);
            if (entry != null && !SameKind(entry.kind, reference.kind))
            {
                ReferenceFinding("ERROR", "REFERENCE_KIND_MISMATCH", reference, entry.source,
                    "Typed reference does not match the registered kind.");
                return;
            }
            if (!NamespaceMatches(reference.id, reference.kind))
                ReferenceFinding("ERROR", "REFERENCE_NAMESPACE", reference, entry == null ? "" : entry.source,
                    "Reference kind does not match the ID namespace.");
            if (reference.scope == "Historical")
            {
                if (entry != null && entry.status == "Tombstone")
                    ReferenceFinding("INFO", "HISTORICAL_TOMBSTONE_PRESERVED", reference, entry.source,
                        "Historical evidence retained; it is not accepted by a current graph.");
                return;
            }
            if (entry == null)
            {
                ReferenceFinding(reference.localDefinition ? "GAP" : "ERROR",
                    reference.localDefinition ? "LOCAL_APPROVAL_UNVERIFIED" : "UNREGISTERED_REFERENCE",
                    reference, "", reference.localDefinition
                        ? "Local structural definition found; canonical approval was not inferred."
                        : "No source-backed registry entry or local definition.");
                return;
            }
            switch (entry.status)
            {
                case "Tombstone":
                    ReferenceFinding("ERROR", "CURRENT_TOMBSTONE_REFERENCE", reference, entry.source,
                        "Deprecated IDs cannot be used by current authoring. No alias is applied.");
                    break;
                case "Candidate":
                    ReferenceFinding("ERROR", "CURRENT_CANDIDATE_REFERENCE", reference, entry.source,
                        "Approval-pending candidate used by current content.");
                    break;
                case "Historical":
                    ReferenceFinding("ERROR", "CURRENT_HISTORICAL_REFERENCE", reference, entry.source,
                        "Historical declaration used by current content.");
                    break;
                case "CurrentTargetReview":
                    ReferenceFinding("GAP", "CURRENT_REVIEW_TARGET_REFERENCE", reference, entry.source,
                        "Exact target exists in REVIEW; it is not reported as a final Registry LOCK.");
                    break;
                case "ObservedUnverified":
                    ReferenceFinding("GAP", "CURRENT_APPROVAL_UNVERIFIED", reference, entry.source,
                        "Observed text is preserved but not promoted to an approved ID.");
                    break;
            }
        }
        public void CheckAxisSides(string axis, string left, string right, string path, string source)
        {
            var expected = new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                { "AXIS_EI", new[] { "STYLE_E", "STYLE_I" } },
                { "AXIS_SN", new[] { "STYLE_S", "STYLE_N" } },
                { "AXIS_TF", new[] { "STYLE_T", "STYLE_F" } },
                { "AXIS_JP", new[] { "STYLE_J", "STYLE_P" } }
            };
            if (!expected.TryGetValue(axis ?? "", out var pair) ||
                !((left == pair[0] && right == pair[1]) || (left == pair[1] && right == pair[0])))
                Add("ERROR", "AXIS_SIDE_PAIR", axis, "StyleAxis", path, "", "", source,
                    "Axis requires its two distinct registered sides.");
        }
        public void CheckEvidencePayload(string operationId, string eventId, string sourceEventId,
            string expectedChoiceId, string sourceChoiceId, string expectedKey, string actualKey,
            string expectedValue, string actualValue, string path)
        {
            if (eventId != sourceEventId || expectedChoiceId != sourceChoiceId ||
                expectedKey != actualKey || (expectedValue != null && expectedValue != actualValue))
                Add("ERROR", "EVIDENCE_PAYLOAD_MISMATCH", operationId, "Operation", path, "resultOperations",
                    eventId, "", "Operation source Event/Choice and payload must match the selected Job or Axis/Side.");
        }
        public static string ClassifyCoreAsset(string path, string guid, bool inCurrentCatalog,
            RegistryAssetScope[] historical)
        {
            if (inCurrentCatalog) return "Current";
            foreach (var item in historical ?? Array.Empty<RegistryAssetScope>())
                if (item != null && item.path == path && item.guid == guid &&
                    !string.IsNullOrWhiteSpace(item.source)) return "Historical";
            return "Unclassified";
        }
        public void Add(string severity, string code, string id, string kind, string path,
            string propertyPath, string eventId, string source, string message)
        {
            Findings.Add(new RegistryFinding { severity = severity, code = code, id = id ?? "",
                kind = kind ?? "", path = path ?? "", propertyPath = propertyPath ?? "", eventId = eventId ?? "",
                source = source ?? "", message = message ?? "" });
        }
        private void ReferenceFinding(string severity, string code, RegistryReference reference, string source, string message)
        {
            Add(severity, code, reference.id, reference.kind, reference.path, reference.propertyPath,
                reference.eventId, source, message);
        }
        private static bool IsStatus(string status) => status == "ApprovedExisting" || status == "CurrentTargetReview" ||
            status == "Historical" || status == "Tombstone" || status == "Candidate" || status == "ObservedUnverified";
        private static string Family(string kind) => kind == "Actor" ? "Npc" :
            kind == "StatGate" ? "Gate" :
            kind == "DialogueNode" ? "Node" : kind == "DialogueChoice" ? "Choice" :
            kind == "DialogueScene" ? "Dialogue" : kind == "ResultOperation" ? "Operation" :
            kind == "InventoryItem" ? "Item" : kind;
        public static bool SameKind(string a, string b) => Family(a) == Family(b);
        public static bool NamespaceMatches(string id, string kind)
        {
            if (string.IsNullOrWhiteSpace(id) || !Regex.IsMatch(id, "^[A-Z][A-Z0-9_]*$")) return false;
            string prefix = Prefix(kind);
            if (Family(kind) == "Choice" && id.StartsWith("CH_", StringComparison.Ordinal)) return true;
            return prefix == null || id.StartsWith(prefix, StringComparison.Ordinal);
        }
        public static string Prefix(string kind)
        {
            switch (Family(kind))
            {
                case "Job": return "JOB_";
                case "Stat": return "STAT_";
                case "StyleAxis": return "AXIS_";
                case "StyleSide": return "STYLE_";
                case "CoreEvent": return "EV_CORE_";
                case "Npc": return "NPC_";
                case "Friend": return "FRIEND_";
                case "Location": return "LOC_";
                case "Node": return "N_";
                case "Choice": return "CHO_"; // CH_ life dialogue IDs use the explicit alternate below.
                case "ChoiceSet": return "SET_";
                case "Operation": return "OP_";
                case "Memory": return "MEM_";
                case "StoryReveal": return "REVEAL_";
                case "GlobalTag": return "TAG_";
                case "ActivityCard": return "ACT_";
                case "ActivityMode": return null; // Approved technical mode tokens have their own domain.
                case "Gate": return "GATE_";
                case "ResultState": return "RES_";
                case "Dialogue": return "DLG_";
                case "Item": return null; // BOOK_ and later approved inventory namespaces coexist.
                default: return null;
            }
        }
        public static string InferKind(string id)
        {
            if (id == null) return "";
            foreach (var pair in new[] {
                new[] {"EV_CORE_", "CoreEvent"}, new[] {"JOB_", "Job"}, new[] {"STAT_", "Stat"},
                new[] {"AXIS_", "StyleAxis"}, new[] {"STYLE_", "StyleSide"}, new[] {"NPC_", "Npc"},
                new[] {"FRIEND_", "Friend"}, new[] {"LOC_", "Location"}, new[] {"N_", "Node"},
                new[] {"CHO_", "Choice"}, new[] {"CH_", "Choice"}, new[] {"SET_", "ChoiceSet"},
                new[] {"OP_", "Operation"}, new[] {"MEM_", "Memory"}, new[] {"REVEAL_", "StoryReveal"},
                new[] {"GATE_", "Gate"},
                new[] {"TAG_", "GlobalTag"}, new[] {"ACT_", "ActivityCard"}, new[] {"MODE_", "ActivityMode"},
                new[] {"RES_", "ResultState"}, new[] {"DLG_", "Dialogue"}, new[] {"BOOK_", "Item"}})
                if (id.StartsWith(pair[0], StringComparison.Ordinal)) return pair[1];
            return "";
        }
    }
}
#endif

