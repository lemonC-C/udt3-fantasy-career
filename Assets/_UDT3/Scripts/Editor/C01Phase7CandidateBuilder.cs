#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UDT3.Core;

namespace UDT3.EditorTools
{
    // Authoring tool only. A checked in-memory candidate does not replace the live
    // Catalog, change any historical observation or grant approval to another ID.
    public static class C01Phase7CandidateBuilder
    {
        public const string Root = "Tools/CoreC01Phase7_20261006/";
        public const string ManifestPath = Root + "candidate-manifest.json";
        public const string CandidatePath = Root + "c01-phase7-candidate.json";

        [Serializable] public sealed class Manifest
        {
            public string scope, candidatePath, candidateSha256, baseAssetPath, baseAssetSha256;
            public RegistryInputHash[] sources;
            public bool liveImportAccepted;
            public string[] blockingGaps;
        }

        public static CoreEventDefinition BuildInMemory()
        {
            var manifest = ReadManifest();
            VerifyManifest(manifest);

            var candidate = ScriptableObject.CreateInstance<CoreEventDefinition>();
            candidate.name = "C01_Phase7_Candidate";
            candidate.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                // Populate a fresh object from complete fields, never a partial nested
                // overwrite of the current Asset or a previously populated fixture.
                JsonUtility.FromJsonOverwrite(File.ReadAllText(CandidatePath), candidate);
                Require(candidate.EventId.Value == "EV_CORE_C01" && candidate.CoreOrder == 1,
                    "Candidate must preserve the C01 event identity.");
                Require(candidate.ContentSchemaVersion == CoreEventContentSchema.CurrentVersion &&
                    candidate.ContentVersion == 2, "Expected Schema2 candidate revision2.");
                Require(candidate.OpeningNodeId.Value == "N_C01_OPEN_00" && candidate.Nodes.Count == 31 &&
                    candidate.ResponsibilityChoiceSets.Count == 1 && candidate.StyleChoiceSets.Count == 4 &&
                    candidate.StatGates.Count == 3 && candidate.ResultOperations.Count == 14 &&
                    candidate.CompletionPayloads.Count == 7, "Candidate graph scope drifted.");
                return candidate;
            }
            catch { UnityEngine.Object.DestroyImmediate(candidate); throw; }
        }

        // Audit rejection fixtures pass mutated metadata here; source files are never
        // overwritten merely to test missing/changed evidence.
        public static void VerifyManifest(Manifest manifest)
        {
            Require(manifest != null, "Candidate manifest is required.");
            Require(manifest.scope == "LATEST_C01_CANDIDATE", "Unexpected candidate authoring scope.");
            Require(manifest.candidatePath == CandidatePath, "Unexpected candidate path.");
            Require(manifest.baseAssetPath == "Assets/_UDT3/Data/CoreEvents/C01_Test.asset",
                "Unexpected protected baseline.");
            Require(!manifest.liveImportAccepted, "Candidate preparation cannot promote the live Catalog.");
            VerifyFile(manifest.candidatePath, manifest.candidateSha256);
            VerifyFile(manifest.baseAssetPath, manifest.baseAssetSha256);
            Require(manifest.sources != null && manifest.sources.Length > 0, "Source evidence is required.");
            foreach (var source in manifest.sources)
            {
                Require(source != null, "Null source evidence.");
                VerifyFile(source.path, source.sha256);
            }
        }

        public static Manifest ReadManifest()
        {
            Require(File.Exists(ManifestPath), "Candidate manifest is missing.");
            var result = JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
            Require(result != null, "Candidate manifest is invalid.");
            return result;
        }

        private static void VerifyFile(string path, string expected)
        {
            Require(!string.IsNullOrWhiteSpace(path) && File.Exists(path), "Source file is missing: " + path);
            Require(expected != null && System.Text.RegularExpressions.Regex.IsMatch(expected, "^[a-f0-9]{64}$"),
                "Source SHA-256 is missing: " + path);
            Require(StableIdRegistryProjectScan.Hash(path) == expected, "Source bytes changed: " + path);
        }
        private static void Require(bool passed, string reason)
        { if (!passed) throw new InvalidOperationException(reason); }
    }
}
#endif
