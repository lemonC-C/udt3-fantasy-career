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
    /// Build-clone-only WebGL texture compression. Keeps the currently imported
    /// dimensions, source files, GUIDs, alpha behavior, sprite metadata and audio.
    /// Call after pruning unused media and before BuildPipeline.BuildPlayer.
    /// This is not a network-streaming implementation.
    /// </summary>
    public static class WebMediaImportOptimizer
    {
        const string CloneRoot = "D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string DefaultReport = "D:/unity/project/UDT3/Review/web_size_optimization_20261028/import-optimization-report.json";

        [Serializable]
        public sealed class Entry
        {
            public string path, category, sourceSha256Before, sourceSha256After, guidBefore, guidAfter;
            public int widthBefore, heightBefore, widthAfter, heightAfter, effectiveMaxSizeBefore, maxSizeAfter;
            public string importedFormatBefore, importedFormatAfter, platformFormatBefore, platformFormatAfter;
            public string defaultFormatBefore, defaultFormatAfter, defaultCompressionBefore, defaultCompressionAfter;
            public bool hadWebOverride, hasWebOverride, sourceHasAlpha, requiresAlpha, alphaIsTransparency;
            public bool mipmapsBefore, mipmapsAfter, readableBefore, readableAfter, crunchBefore, crunchAfter;
            public int qualityBefore, qualityAfter;
            public bool sourceUnchanged, guidUnchanged, dimensionsUnchanged, defaultSettingsUnchanged, compressedAfter;
        }

        [Serializable]
        public sealed class Skipped
        {
            public string path, reason;
            public int width, height;
        }

        [Serializable]
        public sealed class AudioEntry
        {
            public string path, compressionFormat, loadType, sampleRateSetting;
            public float quality;
            public bool preloadAudioData, loadInBackground;
        }

        [Serializable]
        public sealed class Report
        {
            public string status = "NOT_STARTED", projectPath, startedUtc, finishedUtc;
            public string texturePolicy = "WebGL-only DXT1/DXT5 Crunch quality100; preserve effective max size and imported dimensions";
            public string audioPolicy = "UNCHANGED: Unity Web uses AAC; no source/loadType/sample-rate changes";
            public bool mapsOptedIn, sourceFilesUnchanged, defaultPlatformsUnchanged, allDimensionsUnchanged;
            public int reachableTextureCount, changedTextureCount;
            public List<Entry> textures = new List<Entry>();
            public List<Skipped> skipped = new List<Skipped>();
            public List<AudioEntry> audioUnchanged = new List<AudioEntry>();
        }

        public static Report Apply()
        {
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            if (!string.Equals(project, CloneRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("WebMediaImportOptimizer may run only in the disposable Web clone: " + project);
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                throw new InvalidOperationException("Start this clone with -buildTarget WebGL before optimizing media.");

            var report = new Report
            {
                projectPath = project,
                startedUtc = DateTime.UtcNow.ToString("o"),
                mapsOptedIn = Environment.GetEnvironmentVariable("UDT3_WEB_TEXTURE_INCLUDE_MAPS") == "1"
            };
            string reportPath = Environment.GetEnvironmentVariable("UDT3_WEB_TEXTURE_REPORT");
            if (string.IsNullOrWhiteSpace(reportPath)) reportPath = DefaultReport;
            reportPath = Path.GetFullPath(reportPath);
            string reviewRoot = Path.GetFullPath("D:/unity/project/UDT3/Review/web_size_optimization_20261028");
            if (!reportPath.StartsWith(reviewRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Media report must stay in this optimization review directory.");

            try
            {
                HashSet<string> reachable = ReachableAssets();
                string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_UDT3" })
                    .Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(reachable.Contains)
                    .OrderBy(p => p, StringComparer.Ordinal).ToArray();

                foreach (string path in paths)
                {
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue; // Font/SDF or other generated texture subassets.
                    report.reachableTextureCount++;
                    Texture2D before = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    string reason = ProtectionReason(path, importer, before, report.mapsOptedIn);
                    if (reason != null)
                    {
                        report.skipped.Add(new Skipped { path = path, reason = reason,
                            width = before != null ? before.width : 0, height = before != null ? before.height : 0 });
                        continue;
                    }

                    TextureImporterPlatformSettings defaults = importer.GetDefaultPlatformTextureSettings();
                    TextureImporterPlatformSettings old = importer.GetPlatformTextureSettings("WebGL");
                    bool sourceAlpha = importer.DoesSourceTextureHaveAlpha();
                    bool alpha = importer.alphaSource != TextureImporterAlphaSource.None &&
                        (sourceAlpha || importer.alphaSource == TextureImporterAlphaSource.FromGrayScale);
                    int effectiveMax = old.overridden ? old.maxTextureSize : defaults.maxTextureSize;
                    string defaultJsonBefore = JsonUtility.ToJson(defaults);
                    var entry = new Entry
                    {
                        path = path, category = Category(path),
                        sourceSha256Before = Sha256(path), guidBefore = AssetDatabase.AssetPathToGUID(path),
                        widthBefore = before.width, heightBefore = before.height,
                        effectiveMaxSizeBefore = effectiveMax, importedFormatBefore = before.format.ToString(),
                        platformFormatBefore = old.format.ToString(), defaultFormatBefore = defaults.format.ToString(),
                        defaultCompressionBefore = defaults.textureCompression.ToString(), hadWebOverride = old.overridden,
                        sourceHasAlpha = sourceAlpha, requiresAlpha = alpha, alphaIsTransparency = importer.alphaIsTransparency,
                        mipmapsBefore = importer.mipmapEnabled, readableBefore = importer.isReadable,
                        crunchBefore = old.crunchedCompression, qualityBefore = old.compressionQuality
                    };

                    old.name = "WebGL";
                    old.overridden = true;
                    old.maxTextureSize = effectiveMax; // Never replace inactive WebGL max2048 over active default1024.
                    old.textureCompression = TextureImporterCompression.CompressedHQ;
                    old.format = alpha ? TextureImporterFormat.DXT5Crunched : TextureImporterFormat.DXT1Crunched;
                    old.crunchedCompression = true;
                    old.compressionQuality = 100;
                    importer.SetPlatformTextureSettings(old);
                    importer.SaveAndReimport();

                    importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Texture2D after = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    var actual = importer.GetPlatformTextureSettings("WebGL");
                    var defaultsAfter = importer.GetDefaultPlatformTextureSettings();
                    entry.sourceSha256After = Sha256(path);
                    entry.guidAfter = AssetDatabase.AssetPathToGUID(path);
                    entry.widthAfter = after.width; entry.heightAfter = after.height;
                    entry.importedFormatAfter = after.format.ToString(); entry.platformFormatAfter = actual.format.ToString();
                    entry.defaultFormatAfter = defaultsAfter.format.ToString();
                    entry.defaultCompressionAfter = defaultsAfter.textureCompression.ToString();
                    entry.maxSizeAfter = actual.maxTextureSize; entry.hasWebOverride = actual.overridden;
                    entry.mipmapsAfter = importer.mipmapEnabled; entry.readableAfter = importer.isReadable;
                    entry.crunchAfter = actual.crunchedCompression; entry.qualityAfter = actual.compressionQuality;
                    entry.sourceUnchanged = entry.sourceSha256Before == entry.sourceSha256After;
                    entry.guidUnchanged = entry.guidBefore == entry.guidAfter;
                    entry.dimensionsUnchanged = entry.widthBefore == entry.widthAfter && entry.heightBefore == entry.heightAfter;
                    entry.defaultSettingsUnchanged = defaultJsonBefore == JsonUtility.ToJson(defaultsAfter);
                    entry.compressedAfter = after.format == TextureFormat.DXT1 || after.format == TextureFormat.DXT5 ||
                        after.format == TextureFormat.DXT1Crunched || after.format == TextureFormat.DXT5Crunched;
                    report.textures.Add(entry);
                    report.changedTextureCount++;
                    Require(entry.sourceUnchanged && entry.guidUnchanged && entry.dimensionsUnchanged &&
                        entry.defaultSettingsUnchanged && entry.compressedAfter && entry.maxSizeAfter == entry.effectiveMaxSizeBefore &&
                        entry.mipmapsBefore == entry.mipmapsAfter && entry.readableBefore == entry.readableAfter,
                        "Texture compression changed a protected characteristic or failed: " + path);
                    if (report.changedTextureCount % 10 == 0)
                        Debug.Log("[Web size] Compressed " + report.changedTextureCount + " textures; last " + path);
                }

                foreach (string path in reachable.OrderBy(p => p, StringComparer.Ordinal))
                {
                    var audio = AssetImporter.GetAtPath(path) as AudioImporter;
                    if (audio == null) continue;
                    var settings = audio.ContainsSampleSettingsOverride("WebGL") ? audio.GetOverrideSampleSettings("WebGL") : audio.defaultSampleSettings;
                    report.audioUnchanged.Add(new AudioEntry { path = path, compressionFormat = settings.compressionFormat.ToString(),
                        loadType = settings.loadType.ToString(), sampleRateSetting = settings.sampleRateSetting.ToString(),
                        quality = settings.quality, preloadAudioData = settings.preloadAudioData, loadInBackground = audio.loadInBackground });
                }
                report.sourceFilesUnchanged = report.textures.All(e => e.sourceUnchanged && e.guidUnchanged);
                report.defaultPlatformsUnchanged = report.textures.All(e => e.defaultSettingsUnchanged);
                report.allDimensionsUnchanged = report.textures.All(e => e.dimensionsUnchanged);
                report.status = "PASS_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA";
                return report;
            }
            catch
            {
                report.status = "FAILED";
                throw;
            }
            finally
            {
                report.finishedUtc = DateTime.UtcNow.ToString("o");
                Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
                File.WriteAllText(reportPath, JsonUtility.ToJson(report, true));
                Debug.Log("[Web size] Media import report: " + reportPath);
            }
        }

        static HashSet<string> ReachableAssets()
        {
            var roots = new HashSet<string>(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path), StringComparer.Ordinal);
            foreach (string path in AssetDatabase.GetAllAssetPaths())
                if (path.StartsWith("Assets/_UDT3/", StringComparison.Ordinal) && path.Contains("/Resources/") &&
                    !AssetDatabase.IsValidFolder(path)) roots.Add(path);
            return new HashSet<string>(AssetDatabase.GetDependencies(roots.ToArray(), true), StringComparer.Ordinal);
        }

        static string ProtectionReason(string path, TextureImporter importer, Texture2D texture, bool includeMaps)
        {
            if (texture == null) return "No imported Texture2D";
            string lower = path.ToLowerInvariant();
            if (lower.Contains("/title/") || lower.Contains("/fonts/") || lower.Contains("/ui/") ||
                lower.Contains("/memorycard") || lower.Contains("/memory-card") || lower.Contains("/icons/") ||
                lower.Contains("typography") || lower.Contains("sdf")) return "Preserve logo, UI, font, card lettering or icon texture";
            if (!includeMaps && lower.Contains("/visitmap/")) return "Preserve map labels and location overlays for first candidate";
            if (!lower.StartsWith("assets/_udt3/art/", StringComparison.Ordinal) &&
                !lower.StartsWith("assets/_udt3/resources/activityillustrations/", StringComparison.Ordinal) &&
                !lower.StartsWith("assets/_udt3/resources/exploration/", StringComparison.Ordinal) &&
                !(includeMaps && lower.StartsWith("assets/_udt3/resources/visitmap/", StringComparison.Ordinal)))
                return "Outside opted-in illustration/background media roots";
            if (importer.textureType != TextureImporterType.Default && importer.textureType != TextureImporterType.Sprite)
                return "Non-color/default sprite texture";
            if (importer.spriteImportMode == SpriteImportMode.Multiple) return "Preserve sliced sprite texture";
            if (Math.Max(texture.width, texture.height) < 256) return "Preserve small UI/utility texture";
            if (texture.width % 4 != 0 || texture.height % 4 != 0)
                return "DXT requires multiples of four; preserve resolution instead of resizing or uncompressed fallback";
            return null;
        }

        static string Category(string path)
        {
            if (path.Contains("/ActivityIllustrations/")) return "Activity illustration";
            if (path.Contains("/NPC/") || path.Contains("/Friends/")) return "NPC/friend portrait";
            if (path.Contains("/VisitMap/")) return "Map";
            if (path.Contains("/Exploration/")) return "Exploration";
            return "Background/other opted-in illustration";
        }

        static string Sha256(string assetPath)
        {
            string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
            using (var stream = File.OpenRead(fullPath))
            using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
