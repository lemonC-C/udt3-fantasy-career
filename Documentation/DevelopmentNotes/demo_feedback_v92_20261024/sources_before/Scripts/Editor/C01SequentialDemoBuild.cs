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
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>
    /// CLI-only Windows64 build of the unchanged main scene list in the agreed
    /// disposable audit clone. This does not generate/open a review scene,
    /// change PlayerSettings, launch a player, or certify player execution.
    /// </summary>
    public static class C01SequentialDemoBuild
    {
        const string EntryMethod = "UDT3.EditorTools.C01SequentialDemoBuild.Execute";
        const string AuditClone = "D:/CodexData/temp/UDT3-WF03-C01-20261017/Project";
        const string OwnerProjectTree = "D:/unity/project/UDT3";
        const string GraphAsset = "Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset";
        const string ReceiptName = "c01-sequential-demo-build-report.json";
        const string TypographyAsset = "Assets/_UDT3/UI/GameTypography.asset";
        static bool helperBuildActive;
        static int typographyAnchorsAdded;

        static readonly string[] MainScenes =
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

        [Serializable] sealed class FileReceipt
        {
            public string path, beforeSha256, afterSha256;
            public bool unchanged;
        }

        [Serializable] sealed class Receipt
        {
            public string version = "C01_SEQUENTIAL_DEMO_BUILD_V1";
            public string status = "STARTED", failure = "", startedUtc, finishedUtc;
            public string scope = "Windows64 build only; player execution and Windows smoke PASS are not asserted.";
            public string projectPath, unityVersion, company, product, output, outputExeSha256;
            public string target = "StandaloneWindows64", buildOptions = "None", buildResult = "NotStarted";
            public string firstScene, sourceGraphAsset, eventId, openingNodeId;
            public string sourceGraphAssetSha256, sourceGraphJsonSha256, sourceGraphJson;
            public int sceneCount, contentSchemaVersion, contentVersion, sourceNodeCount, errors, warnings;
            public long totalBytes;
            public double buildSeconds;
            public bool buildSucceeded, outputExeExists, sourceFilesUnchanged;
            public bool playerExecutionVerified = false, windowsExecutionPass = false;
            public bool sceneListModifiedByHelper = false, projectSettingsModifiedByHelper = false;
            public bool originalSceneFilesModifiedByHelper = false;
            public string buildOnlyAssetScope = "One inactive typography-reference component is added to the in-memory Boot build copy only. No source scene is saved. With no player CLI opt-in it performs no work.";
            public int bootBuildTypographyAnchors;
            public string typographyAsset;
            public string[] scenes, sourceNodeIds, addedProjectSettingsFiles;
            public List<FileReceipt> sourceFiles = new List<FileReceipt>();
        }

        /// <summary>
        /// Use -executeMethod UDT3.EditorTools.C01SequentialDemoBuild.Execute
        /// -c01SequentialBuildOutput D:/fresh-player-folder/UDT3.exe (or N:/...).
        /// Keep -logFile outside that fresh player folder. No MenuItem is exposed.
        /// </summary>
        public static void Execute()
        {
            string project = RequireIsolatedCli();
            string output = ValidateOutput(RequiredArgument("-c01SequentialBuildOutput"), project);
            string directory = Path.GetDirectoryName(output);
            Directory.CreateDirectory(directory);
            string receiptPath = Path.Combine(directory, ReceiptName);
            var receipt = new Receipt
            {
                startedUtc = DateTime.UtcNow.ToString("o"), projectPath = project,
                unityVersion = Application.unityVersion, company = Application.companyName,
                product = Application.productName, output = output
            };
            string[] projectSettingsBefore = null;
            try
            {
                // Read the live build list and preserve its exact enabled order.
                var configured = EditorBuildSettings.scenes;
                Require(configured.Length == MainScenes.Length && configured.All(scene => scene.enabled),
                    "The main build list must contain its original 14 enabled scenes.");
                receipt.scenes = configured.Select(scene => scene.path).ToArray();
                Require(receipt.scenes.SequenceEqual(MainScenes), "Main scene order differs from the Boot-first build contract.");
                receipt.sceneCount = receipt.scenes.Length;
                receipt.firstScene = receipt.scenes[0];
                foreach (string scene in receipt.scenes)
                    Require(File.Exists(ProjectFile(project, scene)), "Build scene is missing: " + scene);

                CaptureGraph(receipt, project);
                projectSettingsBefore = ProjectSettingsFiles(project);
                var protectedFiles = new HashSet<string>(projectSettingsBefore, StringComparer.OrdinalIgnoreCase);
                foreach (string scene in receipt.scenes)
                {
                    protectedFiles.Add(scene);
                    protectedFiles.Add(scene + ".meta");
                }
                foreach (string file in new[]
                {
                    GraphAsset, GraphAsset + ".meta",
                    "Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.seed.json",
                    "Assets/_UDT3/Resources/Combat/DemoFlow.json",
                    "Assets/_UDT3/Resources/Combat/DemoFirstEncounter.json",
                    "Assets/_UDT3/Resources/Combat/OwnerStatConversionV1.json",
                    "Assets/_UDT3/Scripts/Runtime/C01SequentialContent.cs",
                    "Assets/_UDT3/Scripts/UI/CorePresentationView.cs",
                    "Assets/_UDT3/Scripts/UI/CorePresentationView.Sequential.cs",
                    "Assets/_UDT3/Scripts/Editor/C01SequentialDemoBuild.cs",
                    "Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs",
                    TypographyAsset, TypographyAsset + ".meta"
                })
                    protectedFiles.Add(file);
                foreach (string file in protectedFiles.OrderBy(value => value, StringComparer.Ordinal))
                    receipt.sourceFiles.Add(new FileReceipt { path = file, beforeSha256 = FileHash(ProjectFile(project, file)) });
                WriteReceipt(receiptPath, receipt);

                // No EnsureScene, OpenScene, SaveAssets, PlayerSettings assignment,
                // or EditorBuildSettings assignment is performed by this helper.
                BuildReport build;
                helperBuildActive = true;
                typographyAnchorsAdded = 0;
                try
                {
                    build = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                    {
                        scenes = receipt.scenes,
                        locationPathName = output,
                        target = BuildTarget.StandaloneWindows64,
                        options = BuildOptions.None
                    });
                }
                finally { helperBuildActive = false; }
                receipt.bootBuildTypographyAnchors = typographyAnchorsAdded;
                receipt.typographyAsset = TypographyAsset;
                receipt.buildResult = build.summary.result.ToString();
                receipt.buildSucceeded = build.summary.result == BuildResult.Succeeded;
                receipt.totalBytes = checked((long)build.summary.totalSize);
                receipt.errors = build.summary.totalErrors;
                receipt.warnings = build.summary.totalWarnings;
                receipt.buildSeconds = build.summary.totalTime.TotalSeconds;
                receipt.outputExeExists = File.Exists(output) && new FileInfo(output).Length > 0;
                if (receipt.outputExeExists) receipt.outputExeSha256 = FileHash(output);

                VerifySources(receipt, project, projectSettingsBefore);
                Require(receipt.buildSucceeded, "Windows64 build failed: " + receipt.buildResult);
                Require(receipt.outputExeExists, "Build reported success without a non-empty executable.");
                Require(receipt.bootBuildTypographyAnchors == 1, "The guarded Boot build copy did not receive exactly one inactive typography anchor.");
                Require(receipt.sourceFilesUnchanged, "The build changed protected source/settings files; inspect the receipt.");
                receipt.status = "BUILD_SUCCEEDED_PLAYER_EXECUTION_NOT_VERIFIED";
                Debug.Log("[UDT3 Sequential C01] BUILD SUCCEEDED; player execution NOT VERIFIED | " + output);
            }
            catch (Exception error)
            {
                receipt.status = "BUILD_OR_SOURCE_VERIFICATION_FAILED";
                receipt.failure = error.ToString();
                Debug.LogError("[UDT3 Sequential C01] " + receipt.failure);
                throw;
            }
            finally
            {
                if (projectSettingsBefore != null)
                {
                    try { VerifySources(receipt, project, projectSettingsBefore); }
                    catch (Exception error)
                    {
                        receipt.sourceFilesUnchanged = false;
                        receipt.failure += "\nSource verification: " + error;
                        receipt.status = "BUILD_OR_SOURCE_VERIFICATION_FAILED";
                    }
                }
                receipt.finishedUtc = DateTime.UtcNow.ToString("o");
                WriteReceipt(receiptPath, receipt);
            }
        }

        // Invoked only while this explicit helper owns BuildPipeline.BuildPlayer.
        // IProcessSceneWithReport receives Unity's disposable build scene copy;
        // adding an inactive component here never saves the source scene asset.
        internal static void ProcessBuildScene(Scene scene)
        {
            if (!helperBuildActive) return;
            RequireIsolatedBuildCallback();
            if (scene.path != MainScenes[0]) return;
            Require(typographyAnchorsAdded == 0, "Boot build-copy typography anchor was requested twice.");
            var fonts = AssetDatabase.LoadAssetAtPath<GameTypography>(TypographyAsset);
            Require(fonts != null, "The project typography asset is missing.");
            fonts.Validate();
            var anchor = new GameObject("C01 sequential audit typography reference (inactive build copy)");
            anchor.SetActive(false);
            SceneManager.MoveGameObjectToScene(anchor, scene);
            anchor.AddComponent<C01SequentialPlayerSmoke>().auditTypography = fonts;
            typographyAnchorsAdded++;
        }

        static void RequireIsolatedBuildCallback()
        {
            Require(Application.isBatchMode && Application.platform == RuntimePlatform.WindowsEditor && BuildPipeline.isBuildingPlayer &&
                Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "WF03C01" &&
                Normalize(Path.Combine(Application.dataPath, "..")).Equals(Normalize(AuditClone), StringComparison.OrdinalIgnoreCase) &&
                RequiredArgument("-executeMethod") == EntryMethod,
                "Build-only typography injection is restricted to this explicit isolated audit build.");
        }

        static string RequireIsolatedCli()
        {
            string project = Normalize(Path.Combine(Application.dataPath, ".."));
            Require(Application.isBatchMode && Application.platform == RuntimePlatform.WindowsEditor &&
                !Application.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode,
                "This build entry requires a non-playing Windows batch Editor.");
            Require(Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "WF03C01",
                "Build identity must be UDT3_AutomatedAudit/WF03C01.");
            Require(project.Equals(Normalize(AuditClone), StringComparison.OrdinalIgnoreCase),
                "Only the agreed disposable WF03C01 clone may build this demo.");
            Require(RequiredArgument("-executeMethod") == EntryMethod, "Invoke this entry explicitly through -executeMethod.");
            Require(!EditorApplication.isCompiling, "Wait for Editor compilation before invoking the build entry.");
            for (int index = 0; index < SceneManager.sceneCount; index++)
                Require(!SceneManager.GetSceneAt(index).isDirty, "Dirty scenes must not be built or saved by this helper.");
            RequireNoReparsePoints(project);
            return project;
        }

        static string ValidateOutput(string value, string project)
        {
            Require(!string.IsNullOrWhiteSpace(value) && value.IndexOfAny(new[] { '\r', '\n', '\0' }) < 0,
                "An explicit safe output path is required.");
            string slash = value.Replace('\\', '/');
            Require(slash.Length > 3 && (slash[0] == 'D' || slash[0] == 'd' || slash[0] == 'N' || slash[0] == 'n') &&
                slash[1] == ':' && slash[2] == '/' && slash.IndexOf(':', 2) < 0,
                "Output must be a fully qualified D:/ or N:/ path, without UNC/device/stream syntax.");
            Require(!slash.Split('/').Any(part => part == "." || part == ".."), "Output may not contain traversal components.");
            string output = Path.GetFullPath(value);
            Require(Path.GetExtension(output).Equals(".exe", StringComparison.OrdinalIgnoreCase), "Output must name a .exe file.");
            string directory = Normalize(Path.GetDirectoryName(output));
            Require(directory.Length > 3 && !directory.Equals(Normalize(Path.GetPathRoot(output)), StringComparison.OrdinalIgnoreCase),
                "A dedicated player folder is required, not a drive root.");
            foreach (string sourceRoot in new[] { project, Normalize(OwnerProjectTree) })
                Require(!Within(directory, sourceRoot) && !Within(sourceRoot, directory),
                    "Output must be outside and must not contain a source project tree.");
            RequireNoReparsePoints(directory);
            Require(!File.Exists(output), "Preserve earlier builds: the output executable already exists.");
            Require(!Directory.Exists(directory) || Directory.GetFileSystemEntries(directory).Length == 0,
                "Use a new or empty player folder; keep Editor logs outside it.");
            return output;
        }

        static void CaptureGraph(Receipt receipt, string project)
        {
            CoreEventDefinition definition = C01SequentialContent.Load();
            Require(C01SequentialContent.IsSequential(definition), "Generate/import the sequential C01 v3 resource before building.");
            receipt.sourceGraphAsset = AssetDatabase.GetAssetPath(definition);
            Require(receipt.sourceGraphAsset == GraphAsset, "The runtime C01 resource resolves to an unexpected source graph.");
            receipt.eventId = definition.EventId.Value;
            receipt.openingNodeId = definition.OpeningNodeId.Value;
            receipt.contentSchemaVersion = definition.ContentSchemaVersion;
            receipt.contentVersion = definition.ContentVersion;
            receipt.sourceNodeCount = definition.Nodes.Count;
            receipt.sourceNodeIds = definition.Nodes.Select(node => node.NodeId.Value).ToArray();
            receipt.sourceGraphAssetSha256 = FileHash(ProjectFile(project, GraphAsset));
            receipt.sourceGraphJson = JsonUtility.ToJson(definition, false);
            receipt.sourceGraphJsonSha256 = Hash(Encoding.UTF8.GetBytes(receipt.sourceGraphJson));
        }

        static string[] ProjectSettingsFiles(string project) =>
            Directory.GetFiles(Path.Combine(project, "ProjectSettings"), "*", SearchOption.TopDirectoryOnly)
                .Select(file => "ProjectSettings/" + Path.GetFileName(file))
                .OrderBy(file => file, StringComparer.Ordinal).ToArray();

        static void VerifySources(Receipt receipt, string project, string[] settingsBefore)
        {
            receipt.addedProjectSettingsFiles = ProjectSettingsFiles(project).Except(settingsBefore, StringComparer.OrdinalIgnoreCase).ToArray();
            bool unchanged = receipt.addedProjectSettingsFiles.Length == 0 && receipt.sourceFiles.Count > 0;
            foreach (FileReceipt file in receipt.sourceFiles)
            {
                string absolute = ProjectFile(project, file.path);
                file.afterSha256 = File.Exists(absolute) ? FileHash(absolute) : "MISSING";
                file.unchanged = file.beforeSha256 == file.afterSha256;
                unchanged &= file.unchanged;
            }
            receipt.sourceFilesUnchanged = unchanged;
        }

        static string RequiredArgument(string name)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            string value = null;
            int matches = 0;
            for (int index = 0; index < arguments.Length; index++)
            {
                if (arguments[index] != name) continue;
                matches++;
                Require(index + 1 < arguments.Length && !arguments[index + 1].StartsWith("-", StringComparison.Ordinal),
                    "Missing command argument: " + name);
                value = arguments[index + 1];
            }
            Require(matches == 1 && !string.IsNullOrWhiteSpace(value), "Exactly one " + name + " argument is required.");
            return value;
        }

        static string ProjectFile(string project, string relative)
        {
            string value = Path.GetFullPath(Path.Combine(project, relative));
            Require(Within(value, project), "Source path escaped the clone: " + relative);
            return value;
        }
        static string Normalize(string value) => Path.GetFullPath(value).Replace('\\', '/').TrimEnd('/');
        static bool Within(string value, string directory)
        {
            value = Normalize(value); directory = Normalize(directory);
            return value.Equals(directory, StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith(directory + "/", StringComparison.OrdinalIgnoreCase);
        }
        static void RequireNoReparsePoints(string value)
        {
            for (var directory = new DirectoryInfo(Path.GetFullPath(value)); directory != null; directory = directory.Parent)
                if (directory.Exists)
                    Require((directory.Attributes & FileAttributes.ReparsePoint) == 0, "Reparse-point paths are not allowed: " + directory.FullName);
        }
        static string FileHash(string path) => Hash(File.ReadAllBytes(path));
        static string Hash(byte[] bytes)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }
        static void WriteReceipt(string path, Receipt receipt) => File.WriteAllText(path, JsonUtility.ToJson(receipt, true), new UTF8Encoding(false));
        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }

    public sealed class C01SequentialDemoBuildSceneProcessor : IProcessSceneWithReport
    {
        public int callbackOrder => 10000;
        public void OnProcessScene(Scene scene, BuildReport report) => C01SequentialDemoBuild.ProcessBuildScene(scene);
    }
}
#endif
