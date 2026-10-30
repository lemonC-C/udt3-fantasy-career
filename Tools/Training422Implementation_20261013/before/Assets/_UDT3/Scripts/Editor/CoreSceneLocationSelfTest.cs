#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // Transient fixtures only. No authoring Asset, Registry or disk save is written.
    public static class CoreSceneLocationSelfTest
    {
        private const string First = "LOC_OUTER_WATERWAY_CROSSING";
        private const string Second = "LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03";
        private const string N0 = "N_C01_OPEN_00", N1 = "N_C01_INFO_01", N2 = "N_C01_A_STYLE_RESULT";
        private static int assertions;

        [Serializable] private sealed class NodeFixture
        {
            public StableId nodeId, nodeType = new StableId(CoreNodeTypeIds.Scene);
            public StableId sceneLocationId, nextNodeId;
            public StableId dialogueBlockId = default, choiceSetId = default;
            public StableId[] sceneCueIds = Array.Empty<StableId>();
            public StableId[] conditionRoutes = Array.Empty<StableId>();
            public StableId[] resultOperationIds = Array.Empty<StableId>();
        }
        [Serializable] private sealed class DefinitionFixture
        {
            public StableId eventId = new StableId("EV_CORE_C01");
            public int contentSchemaVersion = 2, contentVersion = 1;
            public StableId locationId, openingNodeId = new StableId(N0);
            public NodeFixture[] nodes;
        }

        public static int Run()
        {
            assertions = 0;
            PriorityAndNoInheritance();
            MissingAndMalformedDeclarations();
            TypedApprovalAndVersions();
            SerializationAndRunnerReads();
            return assertions;
        }

        private static CoreEventDefinition Fixture(string eventLocation, params string[] nodeLocations)
        {
            string[] nodeIds = { N0, N1, N2 };
            var value = new DefinitionFixture { locationId = new StableId(eventLocation),
                nodes = nodeLocations.Select((location, index) => new NodeFixture {
                    nodeId = new StableId(nodeIds[index]), sceneLocationId = new StableId(location),
                    nextNodeId = new StableId(index + 1 < nodeLocations.Length ? nodeIds[index + 1] : "")
                }).ToArray() };
            var definition = ScriptableObject.CreateInstance<CoreEventDefinition>();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(value), definition);
            return definition;
        }

        private static RegistryEntry Entry(string id, string kind = "Location", string status = "ApprovedExisting") =>
            new RegistryEntry { id = id, kind = kind, status = status, source = "SELF_TEST_FIXTURE_ONLY" };
        private static RegistrySourceLedger Ledger(params RegistryEntry[] entries) =>
            new RegistrySourceLedger { status = "SELF_TEST_FIXTURE_ONLY", entries = entries };
        private static RegistrySourceLedger Approved() => Ledger(Entry(First), Entry(Second));
        private static void Check(bool okay, string message)
        {
            assertions++;
            if (!okay) throw new InvalidOperationException("Scene location self-test " + assertions + ": " + message);
        }
        private static void Resolve(CoreEventDefinition definition, string node, string location, string source)
        {
            string before = definition == null ? "" : JsonUtility.ToJson(definition);
            Check(CoreSceneLocationResolver.TryResolve(definition, node, out StableId actual,
                out string actualSource, out string reason), "Expected a declared location: " + reason);
            Check(actual.Value == location && actualSource == source && string.IsNullOrEmpty(reason),
                "Location priority/source mismatch.");
            Check(before == JsonUtility.ToJson(definition), "Resolution mutated authoring data.");
        }
        private static void Reject(CoreEventDefinition definition, string node)
        {
            Check(!CoreSceneLocationResolver.TryResolve(definition, node, out StableId location,
                out string source, out string reason), "Invalid/missing context resolved a location.");
            Check(string.IsNullOrEmpty(location.Value) && source == "None" && !string.IsNullOrWhiteSpace(reason),
                "Failure did not clear outputs or retain a diagnosis.");
        }
        private static void Finding(CoreEventDefinition definition, RegistrySourceLedger ledger, string code, string severity)
        {
            var findings = CoreSceneLocationValidation.Validate(definition, ledger, "fixture/content");
            Check(findings.Any(f => f.code == code && f.severity == severity), "Missing " + severity + " / " + code);
            Check(findings.Where(f => f.code == code).All(f => f.path == "fixture/content"), "Diagnostic lost Asset provenance.");
        }

        private static void PriorityAndNoInheritance()
        {
            var definition = Fixture(First, Second, "", First);
            try
            {
                Resolve(definition, N0, Second, "Node");
                Resolve(definition, N1, First, "Event");
                Resolve(definition, N2, First, "Node");
                Resolve(definition, N1, First, "Event");
                Check(CoreSceneLocationValidation.Validate(definition, Approved()).Count == 0,
                    "Approved Schema2 priority/fallback declared data failed.");
                JsonUtility.FromJsonOverwrite("{\"locationId\":{\"value\":\"\"}}", definition);
                Resolve(definition, N0, Second, "Node");
                Reject(definition, N1); // No previous-node location inheritance.
                Finding(definition, Approved(), "SCENE_LOCATION_MISSING", "GAP");
            }
            finally { UnityEngine.Object.DestroyImmediate(definition); }
        }

        private static void MissingAndMalformedDeclarations()
        {
            Reject(null, N0);
            var definition = Fixture(First, "");
            try
            {
                Reject(definition, null);
                Reject(definition, "");
                Reject(definition, " N_C01_OPEN_00 ");
                Reject(definition, "N_C01_NOT_IN_THIS_FIXTURE");
                Resolve(definition, N0, First, "Event");
                foreach (string bad in new[] { "JOB_ARTISAN", " LOC_OUTER_WATERWAY_CROSSING", First + " ", "LOC_A|LOC_B" })
                {
                    JsonUtility.FromJsonOverwrite("{\"nodes\":[{\"nodeId\":{\"value\":\"" + N0 +
                        "\"},\"sceneLocationId\":{\"value\":\"" + bad + "\"}}]}", definition);
                    Reject(definition, N0); // A valid Event must not hide an explicit bad Node.
                    Finding(definition, Approved(), "SCENE_LOCATION_NAMESPACE", "ERROR");
                }
                typeof(CoreEventDefinition).GetField("nodes", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(definition, new List<CoreNode> { null });
                Reject(definition, N0);
                Finding(definition, Approved(), "SCENE_NODE_NULL", "ERROR");
                JsonUtility.FromJsonOverwrite("{\"nodes\":[{\"nodeId\":{\"value\":\"" + N0 + "\"}}," +
                    "{\"nodeId\":{\"value\":\"" + N0 + "\"}}]}", definition);
                Reject(definition, N0);
                Finding(definition, Approved(), "SCENE_NODE_ID_DUPLICATE", "ERROR");
                JsonUtility.FromJsonOverwrite("{\"nodes\":[{\"nodeId\":{\"value\":\" \"}}]}", definition);
                Finding(definition, Approved(), "SCENE_NODE_ID_INVALID", "ERROR");
            }
            finally { UnityEngine.Object.DestroyImmediate(definition); }
        }

        private static void TypedApprovalAndVersions()
        {
            Check(CoreEventContentSchema.LegacyVersion == 1 && CoreEventContentSchema.CurrentVersion == 2,
                "Content versions disagree with locked handoff.");
            Check(CoreEventContentSchema.IsSupported(1) && CoreEventContentSchema.IsSupported(2) &&
                !CoreEventContentSchema.IsSupported(0) && !CoreEventContentSchema.IsSupported(3), "Schema compatibility was guessed.");
            var definition = Fixture(First, Second);
            try
            {
                Finding(null, Approved(), "SCENE_DEFINITION_MISSING", "ERROR");
                Finding(definition, null, "SCENE_LEDGER_INVALID", "ERROR");
                Finding(definition, Ledger(Entry(First), Entry(First)), "SCENE_LEDGER_INVALID", "ERROR");
                Finding(definition, Ledger(Entry(First)), "SCENE_LOCATION_UNREGISTERED", "ERROR");
                Resolve(definition, N0, Second, "Node"); // Runtime read does not claim Registry approval.
                Finding(definition, Ledger(Entry(First), Entry(Second, "Item")), "SCENE_LOCATION_KIND", "ERROR");
                foreach (string status in new[] { "Candidate", "CurrentTargetReview", "ObservedUnverified" })
                    Finding(definition, Ledger(Entry(First), Entry(Second, "Location", status)), "SCENE_LOCATION_APPROVAL_PENDING", "GAP");
                foreach (string status in new[] { "Historical", "Tombstone" })
                    Finding(definition, Ledger(Entry(First), Entry(Second, "Location", status)), "SCENE_LOCATION_DEPRECATED", "ERROR");
                foreach (int version in new[] { 0, 3, -1 })
                {
                    JsonUtility.FromJsonOverwrite("{\"contentSchemaVersion\":" + version + "}", definition);
                    Reject(definition, N0);
                    Finding(definition, Approved(), "SCENE_SCHEMA_UNSUPPORTED", "ERROR");
                }
                JsonUtility.FromJsonOverwrite("{\"contentSchemaVersion\":1}", definition);
                Finding(definition, Approved(), "SCENE_LOCATION_REQUIRES_SCHEMA2", "ERROR");
                Reject(definition, N0);
                // FromJsonOverwrite preserves absent nested fields; explicitly clear the old override.
                JsonUtility.FromJsonOverwrite("{\"nodes\":[{\"nodeId\":{\"value\":\"" + N0 +
                    "\"},\"sceneLocationId\":{\"value\":\"\"}}]}", definition);
                Resolve(definition, N0, First, "Event");
                Check(CoreSceneLocationValidation.Validate(definition, Approved()).Count == 0,
                    "Legacy Event location fallback is incompatible.");
                JsonUtility.FromJsonOverwrite("{\"contentVersion\":0}", definition);
                Reject(definition, N0);
                Finding(definition, Approved(), "SCENE_CONTENT_VERSION_INVALID", "ERROR");
            }
            finally { UnityEngine.Object.DestroyImmediate(definition); }
        }

        private static void SerializationAndRunnerReads()
        {
            var legacy = ScriptableObject.CreateInstance<CoreEventDefinition>();
            var definition = Fixture(First, Second, "", Second);
            GameObject firstObject = null, resumeObject = null;
            try
            {
                JsonUtility.FromJsonOverwrite("{\"eventId\":{\"value\":\"EV_CORE_C01\"},\"nodes\":[{\"nodeId\":{\"value\":\"" + N0 + "\"}}]}", legacy);
                Check(legacy.ContentSchemaVersion == 1 && legacy.ContentVersion == 1 && string.IsNullOrEmpty(legacy.LocationId.Value),
                    "Old content without metadata did not retain legacy defaults.");
                Reject(legacy, N0);
                Finding(legacy, Approved(), "SCENE_LOCATION_MISSING", "GAP");
                firstObject = new GameObject("Schema location transient runner");
                firstObject.SetActive(false);
                CoreEventRunner runner = firstObject.AddComponent<CoreEventRunner>();
                Check(!runner.TryGetCurrentSceneLocation(out _, out string noSource, out string noReason) &&
                    noSource == "None" && !string.IsNullOrWhiteSpace(noReason), "Uninitialized runner used a default scene.");
                RunState state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
                Check(runner.TryInitializeMemorySession(definition, state, out string reason), "Memory initialization failed: " + reason);
                RunnerRead(runner, Second, "Node");
                Check(runner.AdvanceToNextNode(), "Read context interrupted ordinary scene advance.");
                RunnerRead(runner, First, "Event");
                string saved = JsonUtility.ToJson(state);
                Check(RunStateJsonSerializer.TryDeserialize(saved, out RunState restored), "In-memory save round-trip failed.");
                resumeObject = new GameObject("Schema location transient resume");
                resumeObject.SetActive(false);
                CoreEventRunner resumed = resumeObject.AddComponent<CoreEventRunner>();
                Check(resumed.TryInitializeOwnedSession(definition, restored, true, (s, r) => true, out reason),
                    "Existing node resume failed: " + reason);
                RunnerRead(resumed, First, "Event");
                Check(JsonUtility.ToJson(restored) == saved, "Location read/resume changed serialized state or replayed operations.");
                Check(resumed.AdvanceToNextNode(), "Location context interrupted resumed scene advance.");
                RunnerRead(resumed, Second, "Node");
                Check(RunState.CurrentSaveVersion == 16 && !saved.Contains("contentSchemaVersion") && !saved.Contains(First) && !saved.Contains(Second),
                    "Content location/version leaked into RunState save authority.");
            }
            finally
            {
                if (resumeObject != null) UnityEngine.Object.DestroyImmediate(resumeObject);
                if (firstObject != null) UnityEngine.Object.DestroyImmediate(firstObject);
                UnityEngine.Object.DestroyImmediate(legacy);
                UnityEngine.Object.DestroyImmediate(definition);
            }
        }

        private static void RunnerRead(CoreEventRunner runner, string expected, string expectedSource)
        {
            string before = JsonUtility.ToJson(runner.RunState);
            for (int i = 0; i < 3; i++)
            {
                Check(runner.TryGetCurrentSceneLocation(out StableId location, out string source, out string reason) &&
                    location.Value == expected && source == expectedSource && string.IsNullOrEmpty(reason),
                    "Current Runtime node did not consume shared scene location context.");
                Check(before == JsonUtility.ToJson(runner.RunState), "Repeated location getter changed RunState.");
            }
        }
    }
}
#endif
