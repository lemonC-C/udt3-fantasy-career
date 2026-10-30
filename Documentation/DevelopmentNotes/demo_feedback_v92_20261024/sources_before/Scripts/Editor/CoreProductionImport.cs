#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Explicit W4 promotion. Original hash-pinned Assets, packets and source plans stay intact.</summary>
    public static class CoreProductionImport
    {
        public const string C01Path = "Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset";
        public const string C02Path = "Assets/_UDT3/Data/CoreEvents/C02_Phase7.asset";
        public const string ScenePath = "Assets/_UDT3/Scenes/CorePhase7PlayTest.unity";
        public const string PlayCatalogPath = "Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Phase7PlayTest.asset";
        public const string LifeScenePath = "Assets/_UDT3/Scenes/HalfMonthPhase7PlayTest.unity";
        public const string CurrentLifeSchedulePath = "Assets/_UDT3/Data/System/LifeCoreSchedule_Phase7.asset";
        private const string TypographyPath = "Assets/_UDT3/UI/GameTypography.asset";
        private const string LifeSchedulePath = "Assets/_UDT3/Data/System/LifeCoreSchedule_Test.asset";
        private const string C01RolePlanPath = "Tools/CoreC01Phase7_20261006/narrative-mapping.json";
        private const string C02RolePlanPath = C02Phase7CandidateBuilder.SourcePlanPath;

#pragma warning disable 0649
        [Serializable] private sealed class C01RolePlan { public C01LineBinding[] activeLineBindings; }
        [Serializable] private sealed class C01LineBinding { public string jsonPointer, text, speakerId, speakerLabel, displayRole; }
        [Serializable] private sealed class C02RolePlan { public C02Group[] presentationGroups; }
        [Serializable] private sealed class C02Group { public string targetExistingNodeId, pendingOwnerNodeCandidate; public C02Line[] lines; }
        [Serializable] private sealed class C02Line { public string text, speakerId, speakerLabel, displayRole; }
#pragma warning restore 0649

        // For guarded isolated validation. Live Catalog and existing scenes are untouched.
        public static void BuildLatestAssetsAndPlayScene()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Import requires Edit Mode.");
            var c01 = C01Phase7CandidateBuilder.BuildInMemory();
            var c02 = C02Phase7CandidateBuilder.BuildInMemory();
            try
            {
                Require(StableIdRegistryProjectScan.Hash(C01RolePlanPath) ==
                    "6f1ef83f4b014f377d6666125076a77091395d431d87178184a70d068f38cfd4", "C01 role plan source changed.");
                InjectC01Roles(c01);
                InjectC02Roles(c02);
                var asset01 = SaveLatest(c01, C01Path, "C01_Phase7");
                var asset02 = SaveLatest(c02, C02Path, "C02_Phase7");
                var playCatalog = ConfigureCatalog(PlayCatalogPath, asset01, asset02);
                BuildPlayScene(playCatalog);
                BuildCurrentLifeScene(playCatalog, asset01);
                AssetDatabase.SaveAssets();
                Debug.Log("[UDT3] Current Core Asset Preparation PASS | C01Lines:179 | C02Lines:208 | Roles:SOURCE_EXACT | LiveCatalog:UNCHANGED");
            }
            finally { UnityEngine.Object.DestroyImmediate(c01); UnityEngine.Object.DestroyImmediate(c02); }
        }

        // Root calls this only after guarded migration, reference and regression evidence passes.
        // No InitializeOnLoad or owner scene auto-start can invoke promotion.
        public static void PromoteLatestCatalogAndSceneReferences()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Promotion requires Edit Mode.");
            var c01 = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(C01Path);
            var c02 = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(C02Path);
            Require(c01 != null && c02 != null && c01.ContentVersion == 2 && c02.ContentVersion == 2,
                "Checked latest definitions are missing.");
            var catalog = ConfigureCatalog(CoreEventCatalogBuilder.CatalogPath, c01, c02);
            ChangeScene("Assets/Scenes/Bootstrap.unity", root =>
            {
                foreach (var runner in root.GetComponentsInChildren<CoreEventRunner>(true))
                {
                    var so = new SerializedObject(runner);
                    so.FindProperty("eventCatalog").objectReferenceValue = catalog;
                    so.FindProperty("coreEvent").objectReferenceValue = c01;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            });
            ChangeScene(LifeScenePath, root =>
            {
                foreach (var host in root.GetComponentsInChildren<LifeCorePlayTest>(true))
                {
                    var so = new SerializedObject(host);
                    so.FindProperty("coreDefinition").objectReferenceValue = c01;
                    so.FindProperty("eventCatalog").objectReferenceValue = catalog;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            });
            var schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(CurrentLifeSchedulePath);
            Require(schedule != null && schedule.Entries.Count == 1 &&
                schedule.Entries[0].CoreEvent.EventId.Value == c01.EventId.Value, "Existing C01 reservation changed.");
            var scheduleSo = new SerializedObject(schedule);
            scheduleSo.FindProperty("entries").GetArrayElementAtIndex(0).FindPropertyRelative("coreEvent").objectReferenceValue = c01;
            scheduleSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(schedule);
            AssetDatabase.SaveAssets();
            Debug.Log("[UDT3] Current Core Catalog Promotion PASS | Default:EV_CORE_C01 | C01:PHASE7 | C02:PHASE7 | HistoricalAssets:PRESERVED | C02AutoDate:NOT_CREATED");
        }

        private static CoreEventDefinition SaveLatest(CoreEventDefinition candidate, string path, string name)
        {
            var destination = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(path);
            if (destination == null)
            {
                destination = ScriptableObject.CreateInstance<CoreEventDefinition>();
                AssetDatabase.CreateAsset(destination, path);
            }
            PreservePresentationMetadata(candidate, destination);
            EditorUtility.CopySerialized(candidate, destination);
            destination.name = name;
            destination.hideFlags = HideFlags.None;
            EditorUtility.SetDirty(destination);
            return destination;
        }

        private static void PreservePresentationMetadata(CoreEventDefinition candidate, CoreEventDefinition previous)
        {
            var edit = new SerializedObject(candidate);
            var nodes = edit.FindProperty("nodes");
            for (int i = 0; i < nodes.arraySize; i++)
            {
                var row = nodes.GetArrayElementAtIndex(i);
                var old = previous.FindNode(row.FindPropertyRelative("nodeId").FindPropertyRelative("value").stringValue);
                if (old != null) row.FindPropertyRelative("presentationMode").stringValue = old.PresentationMode;
            }
            var blocks = edit.FindProperty("dialoguePresentationBlocks");
            for (int i = 0; i < blocks.arraySize; i++)
            {
                var row = blocks.GetArrayElementAtIndex(i);
                string source = row.FindPropertyRelative("sourceNodeId").FindPropertyRelative("value").stringValue;
                foreach (var old in previous.DialoguePresentationBlocks)
                    if (old.SourceNodeId.Value == source)
                    { row.FindPropertyRelative("allowNarrationGrouping").boolValue = old.AllowNarrationGrouping; break; }
            }
            edit.ApplyModifiedPropertiesWithoutUndo();
        }

        private static CoreEventCatalog ConfigureCatalog(string path, CoreEventDefinition c01, CoreEventDefinition c02)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(path);
            if (catalog == null) { catalog = ScriptableObject.CreateInstance<CoreEventCatalog>(); AssetDatabase.CreateAsset(catalog, path); }
            // Rebuilding early chapters must preserve later approved production entries.
            var later = new List<CoreEventDefinition>();
            var ids = new HashSet<string>(StringComparer.Ordinal) { c01.EventId.Value, c02.EventId.Value };
            if (path == CoreEventCatalogBuilder.CatalogPath)
                foreach (var entry in catalog.CoreEvents)
                    if (entry != null && ids.Add(entry.EventId.Value)) later.Add(entry);
            var so = new SerializedObject(catalog);
            so.FindProperty("defaultEventId").FindPropertyRelative("value").stringValue = c01.EventId.Value;
            var events = so.FindProperty("coreEvents"); events.arraySize = 2 + later.Count;
            events.GetArrayElementAtIndex(0).objectReferenceValue = c01;
            events.GetArrayElementAtIndex(1).objectReferenceValue = c02;
            for (int i = 0; i < later.Count; i++) events.GetArrayElementAtIndex(i + 2).objectReferenceValue = later[i];
            var retired = so.FindProperty("retiredJobIds");
            Require(retired != null, "The approved generic retired-job policy field is missing.");
            retired.arraySize = 1;
            retired.GetArrayElementAtIndex(0).FindPropertyRelative("value").stringValue = "JOB_INVENTOR";
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static void InjectC01Roles(CoreEventDefinition definition)
        {
            var plan = JsonUtility.FromJson<C01RolePlan>(File.ReadAllText(C01RolePlanPath));
            Require(plan?.activeLineBindings != null && plan.activeLineBindings.Length == 179, "C01 role plan has the wrong scope.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var binding in plan.activeLineBindings)
            {
                Require(binding != null && seen.Add(binding.jsonPointer), "C01 source line pointer duplicated.");
                string[] path = binding.jsonPointer.Split('/');
                Require(path.Length == 7 && path[1] == "dialoguePresentationBlocks" && path[3] == "variants" && path[5] == "lines", "Invalid source line pointer.");
                var line = definition.DialoguePresentationBlocks[int.Parse(path[2])].Variants[int.Parse(path[4])].Lines[int.Parse(path[6])];
                Require(line.Text == binding.text && line.SpeakerId.Value == binding.speakerId && line.SpeakerLabel == binding.speakerLabel,
                    "C01 source speaker/text differs at " + binding.jsonPointer);
                bool spoken = binding.displayRole == "SPOKEN_DIALOGUE" || binding.displayRole == "PRESERVED_EXISTING_LINE" &&
                    (!string.IsNullOrEmpty(binding.speakerId) || binding.speakerLabel == "주민");
                SetRole(line, spoken ? binding.speakerId == "PLAYER" ? "PLAYER_DIALOGUE" : "NPC_DIALOGUE" : "NARRATION");
            }
        }

        private static void InjectC02Roles(CoreEventDefinition definition)
        {
            var plan = JsonUtility.FromJson<C02RolePlan>(File.ReadAllText(C02RolePlanPath));
            Require(plan?.presentationGroups != null && plan.presentationGroups.Length == 41, "C02 source groups changed.");
            int mapped = 0;
            foreach (var block in definition.DialoguePresentationBlocks)
                foreach (var variant in block.Variants)
                {
                    C02Group selected = null;
                    foreach (var group in plan.presentationGroups)
                    {
                        string sourceNode = string.IsNullOrEmpty(group.targetExistingNodeId) ? group.pendingOwnerNodeCandidate : group.targetExistingNodeId;
                        if (sourceNode != block.SourceNodeId.Value || group.lines == null || group.lines.Length != variant.Lines.Count) continue;
                        bool exact = true;
                        for (int i = 0; i < group.lines.Length; i++)
                            exact &= group.lines[i].text == variant.Lines[i].Text && group.lines[i].speakerId == variant.Lines[i].SpeakerId.Value &&
                                group.lines[i].speakerLabel == variant.Lines[i].SpeakerLabel;
                        if (exact) { Require(selected == null, "Ambiguous C02 role source sequence."); selected = group; }
                    }
                    Require(selected != null, "Missing exact C02 role source for " + block.SourceNodeId.Value);
                    for (int i = 0; i < selected.lines.Length; i++)
                    {
                        string role = selected.lines[i].displayRole;
                        Require(role == "NARRATION" || role == "WORLD_TEXT" || role == "NPC_DIALOGUE" || role == "PLAYER_DIALOGUE", "Unknown approved display role.");
                        SetRole(variant.Lines[i], role); mapped++;
                    }
                }
            Require(mapped == 208, "C02 exact role scope changed.");
        }
        private static void SetRole(DialoguePresentationLine line, string role) =>
            JsonUtility.FromJsonOverwrite("{\"displayRole\":\"" + role + "\"}", line);

        private static void BuildPlayScene(CoreEventCatalog catalog)
        {
            var previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var camera = new GameObject("Core Rehearsal Camera").AddComponent<Camera>();
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.87f, .91f, .84f);
                var play = new GameObject("Core Phase7 Play Test").AddComponent<CoreProductionPlayTest>();
                var so = new SerializedObject(play);
                so.FindProperty("catalog").objectReferenceValue = catalog;
                so.FindProperty("typography").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameTypography>(TypographyPath);
                so.FindProperty("saveFileName").stringValue = "core_phase7_owner.json";
                so.ApplyModifiedPropertiesWithoutUndo();
                Require(EditorSceneManager.SaveScene(scene, ScenePath), "Could not save the independent Core rehearsal scene.");
            }
            finally { EditorSceneManager.CloseScene(scene, true); if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous); }
        }

        private static void BuildCurrentLifeScene(CoreEventCatalog catalog, CoreEventDefinition c01)
        {
            var original = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(LifeSchedulePath);
            Require(original != null && original.Entries.Count == 1 &&
                original.Entries[0].CoreEvent.EventId.Value == c01.EventId.Value, "Existing C01 reservation changed.");
            var schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(CurrentLifeSchedulePath);
            if (schedule == null)
            {
                schedule = ScriptableObject.CreateInstance<LifeCoreScheduleDefinition>();
                AssetDatabase.CreateAsset(schedule, CurrentLifeSchedulePath);
            }
            EditorUtility.CopySerialized(original, schedule);
            schedule.name = "LifeCoreSchedule_Phase7";
            var scheduleSo = new SerializedObject(schedule);
            scheduleSo.FindProperty("entries").GetArrayElementAtIndex(0).FindPropertyRelative("coreEvent").objectReferenceValue = c01;
            scheduleSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(schedule);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LifeScenePath) == null)
                Require(AssetDatabase.CopyAsset(HalfMonthPlanPlayTestMenu.ScenePath, LifeScenePath), "Could not copy the original life test scene.");
            ChangeScene(LifeScenePath, root =>
            {
                foreach (var host in root.GetComponentsInChildren<LifeCorePlayTest>(true))
                {
                    var so = new SerializedObject(host);
                    so.FindProperty("coreDefinition").objectReferenceValue = c01;
                    so.FindProperty("eventCatalog").objectReferenceValue = catalog;
                    so.FindProperty("scheduleDefinition").objectReferenceValue = schedule;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                foreach (var plan in root.GetComponentsInChildren<HalfMonthPlanPlayTest>(true))
                {
                    var so = new SerializedObject(plan);
                    so.FindProperty("lifeSaveFileName").stringValue = "life_phase7_owner.json";
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            });
        }

        private static void ChangeScene(string path, Action<GameObject> edit)
        {
            var scene = SceneManager.GetSceneByPath(path);
            bool loaded = scene.IsValid() && scene.isLoaded;
            if (loaded) Require(!scene.isDirty, "The existing scene has unsaved edits; promotion must not overwrite them: " + path);
            else scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                foreach (var root in scene.GetRootGameObjects()) edit(root);
                EditorSceneManager.MarkSceneDirty(scene);
                Require(EditorSceneManager.SaveScene(scene), "Could not save promotion references: " + path);
            }
            finally { if (!loaded) EditorSceneManager.CloseScene(scene, true); }
        }

        [MenuItem("UDT3/Play Tests/최신 C01 C02 통합 테스트")]
        public static void StartCurrentCorePlayTest()
        {
            StartRehearsalScene(ScenePath);
        }
        [MenuItem("UDT3/Play Tests/최신 생활·C01 통합 테스트")]
        public static void StartCurrentLifePlayTest()
        {
            StartRehearsalScene(LifeScenePath);
        }
        public const string SeedLifeScenePath = "Assets/_UDT3/Scenes/HalfMonthPhase7SeedPlayTest.unity";
        public const string SeedLifeSchedulePath = "Assets/_UDT3/Data/System/LifeCoreSchedule_Phase7Seed.asset";
        [MenuItem("UDT3/Play Tests/최신 생활·C01 C02 통합 테스트")]
        public static void StartSeedLifePlayTest() => StartRehearsalScene(SeedLifeScenePath);
        [MenuItem("UDT3/Play Tests/최신 생활·C01~C18 통합 테스트")]
        public static void StartFull18LifePlayTest() => StartRehearsalScene("Assets/_UDT3/Scenes/HalfMonthFull18PlayTest.unity");
        private static void StartRehearsalScene(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            Require(scene != null, "최신 검수 씬이 아직 준비되지 않았습니다.");
            SessionState.SetString("UDT3.CurrentCore.PreviousScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool("UDT3.CurrentCore.Pending", true);
            EditorSceneManager.playModeStartScene = scene;
            EditorApplication.playModeStateChanged -= RestoreStartScene;
            EditorApplication.playModeStateChanged += RestoreStartScene;
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        private static void RestoreMenuBinding()
        {
            EditorApplication.playModeStateChanged -= RestoreStartScene;
            EditorApplication.playModeStateChanged += RestoreStartScene;
            EditorApplication.update -= RestoreCancelledPlayStart;
            EditorApplication.update += RestoreCancelledPlayStart;
        }
        private static void RestoreCancelledPlayStart()
        {
            if (SessionState.GetBool("UDT3.CurrentCore.Pending", false) && !EditorApplication.isPlayingOrWillChangePlaymode &&
                !EditorApplication.isCompiling && !EditorApplication.isUpdating)
                RestoreStartScene(PlayModeStateChange.EnteredEditMode);
        }
        private static void RestoreStartScene(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool("UDT3.CurrentCore.Pending", false)) return;
            string prior = SessionState.GetString("UDT3.CurrentCore.PreviousScene", "");
            EditorSceneManager.playModeStartScene = prior == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(prior);
            SessionState.EraseBool("UDT3.CurrentCore.Pending");
            SessionState.EraseString("UDT3.CurrentCore.PreviousScene");
        }
        [MenuItem("UDT3/Play Tests/최신 C01 C02 검수 기록 초기화")]
        public static void ResetCurrentCoreRehearsal()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "플레이 종료 후 검수 기록을 초기화합니다.");
            string directory = Path.GetFullPath(Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName));
            string path = Path.GetFullPath(Path.Combine(directory, "core_phase7_owner.json"));
            Require(Path.GetDirectoryName(path) == directory && Path.GetFileName(path) == "core_phase7_owner.json", "Unexpected rehearsal slot.");
            // Exact, dedicated technical slot only. Owner life/default Core saves are never targeted.
            foreach (string suffix in new[] { "", ".bak", ".tmp" }) if (File.Exists(path + suffix)) File.Delete(path + suffix);
            Debug.Log("[UDT3] Current Core Rehearsal Slot Reset | DedicatedSlot:core_phase7_owner.json | LifeAndDefaultSlots:UNTOUCHED");
        }

        private static void Require(bool valid, string reason)
        { if (!valid) throw new InvalidOperationException("Current Core import: " + reason); }
    }
}
#endif
