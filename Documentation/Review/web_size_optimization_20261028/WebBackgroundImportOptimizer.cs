#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Optional second candidate. Only the 35 source-hash-pinned backgrounds from
    /// the first candidate's skipped list may be downscaled in the WebGL import.
    /// This changes no source image, default import settings, portraits or UI.
    /// Run once after the first candidate; do not rerun pruning or its optimizer.
    /// </summary>
    public static class WebBackgroundImportOptimizer
    {
        const string CloneRoot = "D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string ReviewRoot = "D:/unity/project/UDT3/Review/web_size_optimization_20261028";
        const string ManifestPath = ReviewRoot + "/background-import-manifest.json";
        const string ReportPath = ReviewRoot + "/background-import-report.json";

        [Serializable] public sealed class ManifestEntry
        {
            public string path, sourceSha256, guid;
            public int widthBefore, heightBefore, widthAfter, heightAfter;
        }
        [Serializable] public sealed class Manifest
        {
            public int schemaVersion, expectedCount;
            public string projectPath;
            public List<ManifestEntry> assets = new List<ManifestEntry>();
        }
        [Serializable] public sealed class Entry
        {
            public string path, sourceSha256Before, sourceSha256After, guidBefore, guidAfter;
            public string importedFormatBefore, importedFormatAfter, platformSettingsBefore, platformSettingsAfter;
            public string defaultSettingsBefore, defaultSettingsAfter;
            public int widthBefore, heightBefore, widthAfter, heightAfter, effectiveMaxSizeBefore, maxSizeAfter;
            public bool sourceHasAlpha, requiresAlpha, alphaIsTransparencyBefore, alphaIsTransparencyAfter;
            public bool sourceUnchanged, guidUnchanged, defaultSettingsUnchanged, expectedDimensions, compressedAfter;
            public bool mipmapsBefore, mipmapsAfter, readableBefore, readableAfter;
        }
        [Serializable] public sealed class Report
        {
            public string status = "NOT_STARTED", projectPath, startedUtc, finishedUtc, error;
            public string policy = "Second candidate only: exact 35 manifest-pinned Art/BG 1672x941 imports to WebGL 1024x576 DXT Crunch quality100; originals/defaults/other assets unchanged";
            public string manifestSha256;
            public int eligibleTextureCount, changedTextureCount;
            public bool sourceFilesUnchanged, allGuidsUnchanged, defaultPlatformsUnchanged, allDimensionsExpected;
            public List<Entry> textures = new List<Entry>();
        }

        public static Report Apply()
        {
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            Require(string.Equals(project, CloneRoot, StringComparison.OrdinalIgnoreCase), "Only the disposable Web clone is permitted: " + project);
            Require(EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL, "Start the clone with -buildTarget WebGL.");
            var report = new Report { projectPath = project, startedUtc = DateTime.UtcNow.ToString("o") };
            try
            {
                var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
                report.manifestSha256 = HashFile(ManifestPath);
                Require(manifest != null && manifest.schemaVersion == 1 && manifest.expectedCount == 35 &&
                    manifest.assets != null && manifest.assets.Count == 35 &&
                    manifest.assets.Select(x => x.path).Distinct(StringComparer.Ordinal).Count() == 35 &&
                    string.Equals(manifest.projectPath, CloneRoot, StringComparison.OrdinalIgnoreCase), "Unexpected background manifest.");

                // Preflight every file before applying any settings.
                foreach (var spec in manifest.assets)
                {
                    Require(spec.path.StartsWith("Assets/_UDT3/Art/BG/", StringComparison.Ordinal) &&
                        !spec.path.Contains("..") && spec.widthBefore == 1672 && spec.heightBefore == 941 &&
                        spec.widthAfter == 1024 && spec.heightAfter == 576, "Ineligible manifest path/dimensions: " + spec.path);
                    var importer = AssetImporter.GetAtPath(spec.path) as TextureImporter;
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.path);
                    Require(importer != null && texture != null &&
                        (importer.textureType == TextureImporterType.Default || importer.textureType == TextureImporterType.Sprite) &&
                        importer.spriteImportMode != SpriteImportMode.Multiple &&
                        texture.width == spec.widthBefore && texture.height == spec.heightBefore &&
                        HashAsset(spec.path) == spec.sourceSha256 && AssetDatabase.AssetPathToGUID(spec.path) == spec.guid,
                        "Background differs from pinned first candidate: " + spec.path);
                }
                report.eligibleTextureCount = manifest.assets.Count;

                foreach (var spec in manifest.assets.OrderBy(x => x.path, StringComparer.Ordinal))
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(spec.path);
                    var before = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.path);
                    var defaults = importer.GetDefaultPlatformTextureSettings();
                    var web = importer.GetPlatformTextureSettings("WebGL");
                    bool sourceAlpha = importer.DoesSourceTextureHaveAlpha();
                    bool alpha = importer.alphaSource != TextureImporterAlphaSource.None &&
                        (sourceAlpha || importer.alphaSource == TextureImporterAlphaSource.FromGrayScale);
                    var entry = new Entry
                    {
                        path = spec.path, sourceSha256Before = HashAsset(spec.path), guidBefore = AssetDatabase.AssetPathToGUID(spec.path),
                        widthBefore = before.width, heightBefore = before.height, importedFormatBefore = before.format.ToString(),
                        effectiveMaxSizeBefore = web.overridden ? web.maxTextureSize : defaults.maxTextureSize,
                        platformSettingsBefore = JsonUtility.ToJson(web), defaultSettingsBefore = JsonUtility.ToJson(defaults),
                        sourceHasAlpha = sourceAlpha, requiresAlpha = alpha, alphaIsTransparencyBefore = importer.alphaIsTransparency,
                        readableBefore = importer.isReadable, mipmapsBefore = importer.mipmapEnabled
                    };
                    report.textures.Add(entry);
                    web.name = "WebGL";
                    web.overridden = true;
                    web.maxTextureSize = 1024;
                    web.textureCompression = TextureImporterCompression.CompressedHQ;
                    web.format = alpha ? TextureImporterFormat.DXT5Crunched : TextureImporterFormat.DXT1Crunched;
                    web.crunchedCompression = true;
                    web.compressionQuality = 100;
                    importer.SetPlatformTextureSettings(web);
                    importer.SaveAndReimport();

                    importer = (TextureImporter)AssetImporter.GetAtPath(spec.path);
                    var after = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.path);
                    var actual = importer.GetPlatformTextureSettings("WebGL");
                    entry.sourceSha256After = HashAsset(spec.path);
                    entry.guidAfter = AssetDatabase.AssetPathToGUID(spec.path);
                    entry.widthAfter = after.width; entry.heightAfter = after.height;
                    entry.importedFormatAfter = after.format.ToString();
                    entry.platformSettingsAfter = JsonUtility.ToJson(actual);
                    entry.defaultSettingsAfter = JsonUtility.ToJson(importer.GetDefaultPlatformTextureSettings());
                    entry.maxSizeAfter = actual.maxTextureSize;
                    entry.alphaIsTransparencyAfter = importer.alphaIsTransparency;
                    entry.readableAfter = importer.isReadable; entry.mipmapsAfter = importer.mipmapEnabled;
                    entry.sourceUnchanged = entry.sourceSha256Before == entry.sourceSha256After && entry.sourceSha256After == spec.sourceSha256;
                    entry.guidUnchanged = entry.guidBefore == entry.guidAfter && entry.guidAfter == spec.guid;
                    entry.defaultSettingsUnchanged = entry.defaultSettingsBefore == entry.defaultSettingsAfter;
                    entry.expectedDimensions = after.width == spec.widthAfter && after.height == spec.heightAfter;
                    entry.compressedAfter = alpha ? (after.format == TextureFormat.DXT5Crunched || after.format == TextureFormat.DXT5) :
                        (after.format == TextureFormat.DXT1Crunched || after.format == TextureFormat.DXT1);
                    Require(entry.sourceUnchanged && entry.guidUnchanged && entry.defaultSettingsUnchanged &&
                        entry.expectedDimensions && entry.compressedAfter && actual.overridden && actual.maxTextureSize == 1024 &&
                        actual.crunchedCompression && actual.compressionQuality == 100 &&
                        entry.alphaIsTransparencyBefore == entry.alphaIsTransparencyAfter &&
                        entry.readableBefore == entry.readableAfter && entry.mipmapsBefore == entry.mipmapsAfter,
                        "Unexpected background result; stop this candidate before building: " + spec.path);
                    report.changedTextureCount++;
                    if (report.changedTextureCount % 5 == 0)
                        Debug.Log("[Web size second] Optimized " + report.changedTextureCount + "/35 backgrounds; last " + spec.path);
                }
                report.sourceFilesUnchanged = report.textures.All(x => x.sourceUnchanged);
                report.allGuidsUnchanged = report.textures.All(x => x.guidUnchanged);
                report.defaultPlatformsUnchanged = report.textures.All(x => x.defaultSettingsUnchanged);
                report.allDimensionsExpected = report.textures.All(x => x.expectedDimensions);
                Require(report.changedTextureCount == 35, "The complete 35-background manifest must pass.");
                report.status = "PASS_SECOND_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA";
                return report;
            }
            catch (Exception ex)
            {
                report.status = "FAILED_STOP_BUILD";
                report.error = ex.ToString();
                throw;
            }
            finally
            {
                report.finishedUtc = DateTime.UtcNow.ToString("o");
                Directory.CreateDirectory(ReviewRoot);
                File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
                Debug.Log("[Web size second] Background import report: " + ReportPath);
            }
        }

        static string HashAsset(string path) { return HashFile(Path.GetFullPath(Path.Combine(Application.dataPath, "..", path))); }
        static string HashFile(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
