#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.UI;
using Object = UnityEngine.Object;

namespace UDT3.EditorTools
{
    // Rebuild the already-transformed clone without repeating extraction or modifying bundles.
    public static class ProgressiveWebBuildRetry
    {
        const string Clone = "D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive";
        const string Review = "D:/unity/project/UDT3/Review/web_progressive_start_20261029";
        const string Output = "D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildProgressiveRetry_20261029";
        const string Previous = "D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildProgressive_20261029";
        const string Media = "D:/CodexData/temp/UDT3-Sites-Web-20261019/ProgressiveMedia_20261029";
        const string ManifestPath = "Assets/_UDT3/Resources/WebProgressiveMediaManifest.asset";
        const string OriginalHelperSha = "7c7d951c889c5ff47b35b67147e4d282150ae276fbb30a3b9439390fabada607";
        static readonly string[] ExpectedScenes = {
            "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity", "Assets/_UDT3/Scenes/GameFlow/01_Title.unity",
            "Assets/_UDT3/Scenes/GameFlow/02_CharacterCreation.unity", "Assets/_UDT3/Scenes/GameFlow/03_Prologue.unity",
            "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity", "Assets/_UDT3/Scenes/InGame/10_Home.unity",
            "Assets/_UDT3/Scenes/InGame/11_Visit.unity", "Assets/_UDT3/Scenes/InGame/12_Results.unity",
            "Assets/_UDT3/Scenes/InGame/13_CoreEvents.unity", "Assets/_UDT3/Scenes/InGame/14_Combat.unity",
            "Assets/_UDT3/Scenes/InGame/15_Exploration.unity", "Assets/_UDT3/Scenes/InGame/16_Quests.unity",
            "Assets/_UDT3/Scenes/InGame/17_SeasonEvents.unity", "Assets/_UDT3/Scenes/InGame/18_ReturnEvents.unity"
        };
        [Serializable] public sealed class InputFile { public string path, sha256; }
        [Serializable] public sealed class FrozenInputs
        {
            public string clone, helperSha, transformSha;
            public List<InputFile> files = new List<InputFile>();
        }
        [Serializable] public sealed class RetryProof
        {
            public string status = "STARTED", failure, output = Output, startedUtc, finishedUtc;
            public string originalHelperSha, transformSha, manifestSha, wireManifestSha;
            public bool preflightPassed, postflightPassed, extractionSkipped, bundlesUnchanged;
            public int frozenFiles, mediaFiles, protectedOwners;
        }

        public static void Execute()
        {
            var proof = new RetryProof { startedUtc = DateTime.UtcNow.ToString("o"), extractionSkipped = true };
            ProgressiveWebBuild.Receipt receipt = null;
            int exit = 1;
            try
            {
                string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
                Require(Application.isBatchMode && project == Clone && EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL,
                    "Retry is restricted to the existing owned WebGL clone.");
                Require(!Directory.Exists(Output), "Retry output must be fresh; preserve all earlier builds.");
                proof.originalHelperSha = Sha(Path.Combine(Clone, "Assets/_UDT3/Scripts/Editor/ProgressiveWebBuild.cs"));
                Require(proof.originalHelperSha == OriginalHelperSha, "Original extraction helper changed.");
                var frozen = JsonUtility.FromJson<FrozenInputs>(File.ReadAllText(Path.Combine(Review, "progressive-retry-frozen-inputs.json")));
                Require(frozen != null && frozen.clone == Clone && frozen.helperSha == OriginalHelperSha, "Invalid frozen input provenance.");
                string transform = Path.Combine(Review, "progressive-transform-report.json");
                proof.transformSha = Sha(transform);
                Require(proof.transformSha == frozen.transformSha, "Successful transform receipt changed.");
                receipt = JsonUtility.FromJson<ProgressiveWebBuild.Receipt>(File.ReadAllText(transform));
                Require(receipt.status == "TRANSFORM_PASS" && receipt.project == Clone && receipt.sourceMediaUnchanged &&
                    receipt.nonMediaSerializedValuesPreserved && receipt.selectedMediaAbsentFromBase, "Original transform guards did not pass.");
                receipt.output = Output; receipt.startedUtc = proof.startedUtc; receipt.status = "BUILD_RETRY";
                receipt.built = false; receipt.failure = "";
                var manifest = AssetDatabase.LoadAssetAtPath<WebProgressiveMediaManifest>(ManifestPath);
                Require(manifest != null, "Transformed media registry is missing.");
                proof.manifestSha = Sha(Path.Combine(Clone, ManifestPath));
                proof.wireManifestSha = Sha(Path.Combine(Previous, "progressive-media.json"));
                Check(frozen, receipt, manifest, proof);
                proof.preflightPassed = true;
                PlayerSettings.companyName = "DefaultCompany"; PlayerSettings.productName = "UDT3";
                PlayerSettings.bundleVersion = receipt.gameVersion;
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.template = "APPLICATION:Default";
                PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.showDiagnostics = false;
                PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
                PlayerSettings.stripEngineCode = true; PlayerSettings.defaultWebScreenWidth = 1920; PlayerSettings.defaultWebScreenHeight = 1080;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes = ExpectedScenes, locationPathName = Output, target = BuildTarget.WebGL,
                    subtarget = (int)WebGLTextureSubtarget.DXT, options = BuildOptions.None
                });
                Require(report != null, "BuildPipeline returned no report.");
                receipt.built = report.summary.result == BuildResult.Succeeded;
                receipt.errors = (int)report.summary.totalErrors; receipt.warnings = (int)report.summary.totalWarnings;
                receipt.buildSeconds = report.summary.totalTime.TotalSeconds;
                receipt.messages = report.steps.SelectMany(s => s.messages).Where(m => m.type == LogType.Warning ||
                    m.type == LogType.Error || m.type == LogType.Exception).Select(m => m.type + ": " + m.content).ToArray();
                Require(receipt.built && receipt.errors == 0, "Retry player build failed.");
                Check(frozen, receipt, manifest, proof);
                Require(proof.manifestSha == Sha(Path.Combine(Clone, ManifestPath)), "Registry changed during retry.");
                proof.postflightPassed = true;
                foreach (var group in receipt.groups)
                {
                    string source = Path.Combine(Media, group.file), target = Path.Combine(Output, group.file);
                    Directory.CreateDirectory(Path.GetDirectoryName(target)); File.Copy(source, target, false);
                    Require(Sha(target) == group.sha256, "Copied wire bundle hash mismatch: " + group.id);
                }
                File.Copy(Path.Combine(Previous, "progressive-media.json"), Path.Combine(Output, "progressive-media.json"), false);
                Require(Sha(Path.Combine(Output, "progressive-media.json")) == proof.wireManifestSha, "Wire manifest must be byte-identical.");
                proof.bundlesUnchanged = true;
                receipt.baseBytes = Directory.GetFiles(Path.Combine(Output, "Build")).Sum(p => new FileInfo(p).Length);
                receipt.remoteBytes = receipt.groups.Sum(g => g.bytes);
                receipt.startupBytes = receipt.baseBytes + receipt.groups.Where(g => g.id == "prologue").Sum(g => g.bytes);
                receipt.saveIdentityPreserved = PlayerSettings.companyName == "DefaultCompany" && PlayerSettings.productName == "UDT3" &&
                    PlayerSettings.bundleVersion == "0.1.4-demo.rc5.v122";
                Require(receipt.saveIdentityPreserved, "Save identity or game version changed.");
                receipt.status = proof.status = "BUILD_PASS_BROWSER_QA_PENDING"; exit = 0;
            }
            catch (Exception error)
            {
                proof.status = "FAILED"; proof.failure = error.ToString();
                if (receipt != null) { receipt.status = "FAILED"; receipt.failure = proof.failure; }
                Debug.LogException(error);
            }
            finally
            {
                proof.finishedUtc = DateTime.UtcNow.ToString("o");
                File.WriteAllText(Path.Combine(Review, "progressive-retry-proof.json"), JsonUtility.ToJson(proof, true));
                if (receipt != null)
                {
                    receipt.finishedUtc = proof.finishedUtc;
                    File.WriteAllText(Path.Combine(Review, "progressive-retry-build-report.json"), JsonUtility.ToJson(receipt, true));
                }
                Debug.Log("[ProgressiveRetry] " + proof.status + " base=" + (receipt?.baseBytes ?? 0));
                EditorApplication.Exit(exit);
            }
        }

        static void Check(FrozenInputs frozen, ProgressiveWebBuild.Receipt receipt, WebProgressiveMediaManifest manifest, RetryProof proof)
        {
            Require(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).SequenceEqual(ExpectedScenes), "Scene order changed.");
            foreach (var file in frozen.files)
                Require(Sha(Path.Combine(Clone, file.path)) == file.sha256, "Frozen serialized input changed: " + file.path);
            proof.frozenFiles = frozen.files.Count;
            foreach (var candidate in receipt.candidates)
                Require(Sha(Path.Combine(Clone, candidate.path)) == candidate.sourceSha256 &&
                    AssetDatabase.AssetPathToGUID(candidate.path) == candidate.guid, "Media bytes or GUID changed: " + candidate.path);
            proof.mediaFiles = receipt.candidates.Count;
            Require(manifest.media.Count == receipt.mediaEntries && manifest.assetBindings.Count == receipt.assetBindings &&
                manifest.sceneBindings.Count == receipt.sceneBindings, "Binding counts changed.");
            foreach (var snapshot in receipt.protectedAssetValues)
            {
                var bindings = manifest.assetBindings.Where(b => b.owner != null && Identity(b.owner) == snapshot.owner).ToArray();
                Require(bindings.Length > 0, "Protected owner lost its bindings: " + snapshot.owner);
                Object owner = bindings[0].owner;
                var skip = new HashSet<string>(bindings.Select(b => (string)Original("SerializedProperty", owner, b.propertyPath)), StringComparer.Ordinal);
                Require((string)Original("Fingerprint", owner, skip) == snapshot.hash, "Nonmedia owner values changed: " + snapshot.owner);
            }
            proof.protectedOwners = receipt.protectedAssetValues.Count;
            var roots = (string[])Original("Roots", new object[] { ExpectedScenes });
            var dependencies = new HashSet<string>(AssetDatabase.GetDependencies(roots, true), StringComparer.Ordinal);
            Require(!receipt.candidates.Any(c => dependencies.Contains(c.path)), "Remote media leaked back into the base.");
            foreach (var group in receipt.groups)
            {
                var configured = manifest.groups.Single(g => g.id == group.id);
                Require(configured.url == group.url && configured.sha256 == group.sha256 && configured.hash == group.hash &&
                    configured.crc == group.crc && configured.bytes == group.bytes && configured.rawBytes == group.rawBytes,
                    "Media group configuration changed: " + group.id);
                string source = Path.Combine(Media, group.file);
                Require(Sha(source) == group.sha256 && new FileInfo(source).Length == group.bytes, "Wire bundle changed: " + group.id);
            }
        }
        static object Original(string name, params object[] args) => typeof(ProgressiveWebBuild)
            .GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, args);
        static string Identity(Object owner) => (string)Original("Identity", owner);
        static string Sha(string path)
        {
            using (var stream = File.OpenRead(path)) using (var hash = SHA256.Create())
                return string.Concat(hash.ComputeHash(stream).Select(b => b.ToString("x2")));
        }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
#endif
