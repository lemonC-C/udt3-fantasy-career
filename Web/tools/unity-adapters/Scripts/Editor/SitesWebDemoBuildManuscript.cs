#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>
    /// CLI-only Web build of the unchanged main demo in this disposable clone.
    /// Invoke with -batchmode -buildTarget WebGL -executeMethod
    /// UDT3.EditorTools.SitesWebDemoBuild.Execute -sitesWebOutput D:/fresh/WebBuild.
    /// UDT3_SITES_WEB_OUTPUT is the fallback when -sitesWebOutput is absent.
    /// This helper never saves scenes, creates fixture components, or launches a player.
    /// </summary>
    public static class SitesWebDemoBuild
    {
        const string CloneProject = "D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string OwnerProject = "D:/unity/project/UDT3";
        const string OwnerWorkspace = "N:/개인/0게임개발/UDT3";
        const string EntryMethod = "UDT3.EditorTools.SitesWebDemoBuild.Execute";
        const string OutputArgument = "-sitesWebOutput";
        const string OutputEnvironment = "UDT3_SITES_WEB_OUTPUT";
        const string ReceiptFile = "sites-web-manuscript-build-report.json";
        const string TypographyAsset = "Assets/_UDT3/UI/GameTypography.asset";
        const string BuildSettingsAsset = "ProjectSettings/EditorBuildSettings.asset";

        static readonly string[] ExpectedScenes =
        {
            "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity",
            "Assets/_UDT3/Scenes/GameFlow/01_Title.unity",
            "Assets/_UDT3/Scenes/GameFlow/02_CharacterCreation.unity",
            "Assets/_UDT3/Scenes/GameFlow/03_Prologue.unity",
            "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity",
            "Assets/_UDT3/Scenes/InGame/10_Home.unity",
            "Assets/_UDT3/Scenes/InGame/11_Visit.unity",
            "Assets/_UDT3/Scenes/InGame/12_Results.unity",
            "Assets/_UDT3/Scenes/InGame/13_CoreEvents.unity",
            "Assets/_UDT3/Scenes/InGame/14_Combat.unity",
            "Assets/_UDT3/Scenes/InGame/15_Exploration.unity",
            "Assets/_UDT3/Scenes/InGame/16_Quests.unity",
            "Assets/_UDT3/Scenes/InGame/17_SeasonEvents.unity",
            "Assets/_UDT3/Scenes/InGame/18_ReturnEvents.unity"
        };

        [Serializable]
        public sealed class ProtectedFile
        {
            public string path, beforeSha256, afterSha256;
            public bool unchanged;
        }

        [Serializable]
        public sealed class ReportMessage
        {
            public string type, content;
        }

        [Serializable]
        public sealed class Receipt
        {
            public string status = "NOT_STARTED", failure;
            public string startedUtc, finishedUtc, projectPath, outputPath, unityVersion;
            public string target = "WebGL", buildOptions = "None", buildResult = "NotStarted";
            public string companyBefore, companyAfter, productBefore, productAfter;
            public string compression = "Gzip", template = "APPLICATION:Default", debugSymbolMode = "Off";
            public bool decompressionFallback = true, developmentBuild, showDiagnostics;
            public int width = 1920, height = 1080, sceneCount, errors, warnings;
            public long totalBytes;
            public double buildSeconds, elapsedSeconds;
            public bool moduleSupported, buildSucceeded, indexHtmlExists;
            public bool companyProductUnchanged, protectedFilesUnchanged;
            public bool typographyInSceneDependencies, typographyFontsInSceneDependencies;
            public string typographyAsset = TypographyAsset;
            public string[] scenes, typographyScenes, typographyFontAssets, typographyResourcesAssets;
            public bool browserExecutionVerified;
            public string scope = "v122 owner-authored Martha closing narration and Phoebe opening newline corrections through existing dialogue sequence bindings; prior result footer, log portraits, title reveal and gameplay preserved; isolated Web audio, persistence, Korean name input and compatible telemetry adapters. Browser execution is not verified by this build receipt.";
            public List<ProtectedFile> protectedFiles = new List<ProtectedFile>();
            public List<ReportMessage> messages = new List<ReportMessage>();
        }

        public static void Execute()
        {
            string project = RequireIsolatedInvocation();
            string output = ValidateOutput(ResolveOutput(), project);
            string parent = Path.GetDirectoryName(output);
            Directory.CreateDirectory(parent);
            string receiptPath = Path.Combine("D:/unity/project/UDT3/Review/manuscript_review_v122_20261028", ReceiptFile);
            PlayerSettings.companyName = "DefaultCompany";
            PlayerSettings.productName = "UDT3";
            PlayerSettings.bundleVersion = "0.1.4-demo.rc5.v122";
            var started = DateTime.UtcNow;
            var receipt = new Receipt
            {
                startedUtc = started.ToString("o"), projectPath = project,
                outputPath = output, unityVersion = Application.unityVersion,
                companyBefore = PlayerSettings.companyName,
                productBefore = PlayerSettings.productName
            };
            try
            {
                receipt.scenes = ReadMainSceneList(project);
                receipt.sceneCount = receipt.scenes.Length;
                CaptureProtectedFiles(receipt, project);
                InspectTypography(receipt);
                SitesGameplayTelemetryBridgeAudit.Execute();

                receipt.moduleSupported = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL);
                Require(receipt.moduleSupported, "Web Build Support is not installed for this Unity Editor.");
                Require(EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL,
                    "Start this isolated Editor with -buildTarget WebGL before -executeMethod.");

                // These settings are changed only after the exact clone and output checks.
                // Company/product, assets, build-scene list, and game rules remain untouched.
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
                PlayerSettings.WebGL.template = "APPLICATION:Default";
                PlayerSettings.WebGL.showDiagnostics = false;
                PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
                PlayerSettings.defaultWebScreenWidth = 1920;
                PlayerSettings.defaultWebScreenHeight = 1080;

                Directory.CreateDirectory(output);
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = receipt.scenes,
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                });
                Require(report != null, "BuildPipeline returned no BuildReport.");
                receipt.buildResult = report.summary.result.ToString();
                receipt.buildSucceeded = report.summary.result == BuildResult.Succeeded;
                receipt.errors = checked((int)report.summary.totalErrors);
                receipt.warnings = checked((int)report.summary.totalWarnings);
                receipt.totalBytes = checked((long)report.summary.totalSize);
                receipt.buildSeconds = report.summary.totalTime.TotalSeconds;
                receipt.indexHtmlExists = File.Exists(Path.Combine(output, "index.html"));
                foreach (var step in report.steps)
                    foreach (var message in step.messages)
                        if (message.type == LogType.Error || message.type == LogType.Exception ||
                            message.type == LogType.Assert || message.type == LogType.Warning)
                            receipt.messages.Add(new ReportMessage { type = message.type.ToString(), content = message.content });

                VerifyProtectedFiles(receipt, project);
                Require(receipt.buildSucceeded, "Web build failed: " + receipt.buildResult);
                Require(receipt.indexHtmlExists, "Successful Web build did not produce index.html.");
                Require(receipt.companyProductUnchanged, "Build changed the company or product identity.");
                Require(receipt.protectedFilesUnchanged, "Build changed a protected main scene, build list, or typography asset.");
                receipt.status = "BUILD_SUCCEEDED_BROWSER_NOT_VERIFIED";
                Debug.Log("[UDT3 Sites Web] Build succeeded. Receipt: " + receiptPath);
            }
            catch (Exception error)
            {
                receipt.status = "BUILD_FAILED";
                receipt.failure = error.ToString();
                throw;
            }
            finally
            {
                receipt.companyAfter = PlayerSettings.companyName;
                receipt.productAfter = PlayerSettings.productName;
                receipt.companyProductUnchanged = receipt.companyBefore == receipt.companyAfter &&
                    receipt.productBefore == receipt.productAfter;
                if (receipt.protectedFiles.Count > 0) VerifyProtectedFiles(receipt, project);
                receipt.finishedUtc = DateTime.UtcNow.ToString("o");
                receipt.elapsedSeconds = (DateTime.UtcNow - started).TotalSeconds;
                File.WriteAllText(receiptPath, JsonUtility.ToJson(receipt, true), new UTF8Encoding(false));
            }
        }

        static string RequireIsolatedInvocation()
        {
            Require(Application.isBatchMode && Application.isEditor && Application.platform == RuntimePlatform.WindowsEditor,
                "This entry is restricted to a noninteractive Windows batch Editor.");
            Require(!Application.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling,
                "Wait for compilation and do not invoke this helper in Play mode.");
            string project = Normalize(Path.Combine(Application.dataPath, ".."));
            Require(project.Equals(Normalize(CloneProject), StringComparison.OrdinalIgnoreCase),
                "This helper may run only in the exact disposable UDT3-Sites-Web-20261019/Project clone.");
            RequireNoReparsePoints(project);
            Require(ReadArgument("-executeMethod") == EntryMethod,
                "Invoke this entry explicitly with -executeMethod " + EntryMethod + ".");
            return project;
        }

        static string[] ReadMainSceneList(string project)
        {
            var configured = EditorBuildSettings.scenes;
            Require(configured.Length == ExpectedScenes.Length && configured.All(scene => scene.enabled),
                "The unchanged main build list must contain exactly 14 enabled scenes.");
            var scenes = configured.Select(scene => scene.path).ToArray();
            Require(scenes.SequenceEqual(ExpectedScenes), "The original Boot-first GameFlow5/InGame9 scene order changed.");
            foreach (string scene in scenes)
                Require(File.Exists(Path.Combine(project, scene)), "Required main scene is missing: " + scene);
            return scenes;
        }

        static void InspectTypography(Receipt receipt)
        {
            var typography = AssetDatabase.LoadAssetAtPath<GameTypography>(TypographyAsset);
            Require(typography != null, "GameTypography asset is missing.");
            typography.Validate();
            var dependencies = new HashSet<string>(AssetDatabase.GetDependencies(receipt.scenes, true), StringComparer.Ordinal);
            receipt.typographyInSceneDependencies = dependencies.Contains(TypographyAsset);
            receipt.typographyScenes = receipt.scenes.Where(scene =>
                AssetDatabase.GetDependencies(scene, true).Contains(TypographyAsset)).ToArray();
            receipt.typographyFontAssets = new[]
                { typography.TitleFont, typography.OutlineTitleFont, typography.InterfaceFont, typography.StoryFont, typography.ChoiceFont }
                .Select(font => AssetDatabase.GetAssetPath(font)).Distinct(StringComparer.Ordinal).ToArray();
            receipt.typographyFontsInSceneDependencies = receipt.typographyFontAssets.Length > 0 &&
                receipt.typographyFontAssets.All(path => !string.IsNullOrEmpty(path) && dependencies.Contains(path));
            receipt.typographyResourcesAssets = AssetDatabase.FindAssets("t:GameTypography", new[] { "Assets/_UDT3/Resources" })
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid)).ToArray();
            Require(receipt.typographyInSceneDependencies && receipt.typographyFontsInSceneDependencies,
                "Main scenes must already reference GameTypography and every project font. No build fixture will be inserted.");
        }

        static void CaptureProtectedFiles(Receipt receipt, string project)
        {
            foreach (string path in receipt.scenes.SelectMany(scene => new[] { scene, scene + ".meta" })
                .Concat(new[] { BuildSettingsAsset, TypographyAsset, TypographyAsset + ".meta" }))
                receipt.protectedFiles.Add(new ProtectedFile { path = path, beforeSha256 = HashFile(Path.Combine(project, path)) });
        }

        static void VerifyProtectedFiles(Receipt receipt, string project)
        {
            receipt.companyAfter = PlayerSettings.companyName;
            receipt.productAfter = PlayerSettings.productName;
            receipt.companyProductUnchanged = receipt.companyBefore == receipt.companyAfter && receipt.productBefore == receipt.productAfter;
            receipt.protectedFilesUnchanged = receipt.protectedFiles.Count > 0;
            foreach (var file in receipt.protectedFiles)
            {
                string path = Path.Combine(project, file.path);
                file.afterSha256 = File.Exists(path) ? HashFile(path) : "MISSING";
                file.unchanged = file.beforeSha256 == file.afterSha256;
                receipt.protectedFilesUnchanged &= file.unchanged;
            }
        }

        static string ResolveOutput()
        {
            string argument = ReadArgument(OutputArgument);
            string value = argument ?? Environment.GetEnvironmentVariable(OutputEnvironment);
            Require(!string.IsNullOrWhiteSpace(value), "Provide " + OutputArgument + " or " + OutputEnvironment + ".");
            return value;
        }

        static string ReadArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            string value = null;
            for (int index = 0; index < args.Length; index++)
            {
                if (args[index] != name) continue;
                Require(value == null && index + 1 < args.Length && !args[index + 1].StartsWith("-", StringComparison.Ordinal),
                    "Supply exactly one nonempty value for " + name + ".");
                value = args[index + 1];
            }
            return value;
        }

        static string ValidateOutput(string value, string project)
        {
            Require(value.IndexOfAny(new[] { '\r', '\n', '\0' }) < 0, "Output contains control characters.");
            string slash = value.Replace('\\', '/');
            Require(slash.Length > 3 && char.IsLetter(slash[0]) && slash[1] == ':' && slash[2] == '/' && slash.IndexOf(':', 2) < 0,
                "Output must be a fully qualified drive path to a dedicated Web build directory.");
            Require(!slash.Split('/').Any(part => part == "." || part == ".."), "Output may not contain path traversal.");
            string output = Normalize(value);
            Require(output.Length > Normalize(Path.GetPathRoot(output)).Length, "A drive root is not a build directory.");
            foreach (string source in new[] { project, OwnerProject, OwnerWorkspace })
                Require(!Within(output, source) && !Within(source, output), "Output must be outside, and must not contain, a source project.");
            RequireNoReparsePoints(output);
            Require(!File.Exists(output), "Output names a file rather than a Web build directory.");
            Require(!Directory.Exists(output) || Directory.GetFileSystemEntries(output).Length == 0,
                "Use a new or empty Web build directory; existing builds are never deleted or overwritten.");
            return output;
        }

        static string Normalize(string path) => Path.GetFullPath(path).Replace('\\', '/').TrimEnd('/');
        static bool Within(string value, string directory) =>
            Normalize(value).Equals(Normalize(directory), StringComparison.OrdinalIgnoreCase) ||
            Normalize(value).StartsWith(Normalize(directory) + "/", StringComparison.OrdinalIgnoreCase);

        static void RequireNoReparsePoints(string path)
        {
            for (var directory = new DirectoryInfo(Path.GetFullPath(path)); directory != null; directory = directory.Parent)
                if (directory.Exists)
                    Require((directory.Attributes & FileAttributes.ReparsePoint) == 0, "Reparse-point paths are not allowed: " + directory.FullName);
        }

        static string HashFile(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        static void Require(bool condition, string message)
        {
            if (!condition) throw new BuildFailedException(message);
        }
    }
}
#endif
