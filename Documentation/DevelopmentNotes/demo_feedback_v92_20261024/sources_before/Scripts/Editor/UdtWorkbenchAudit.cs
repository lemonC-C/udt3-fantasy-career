#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Run in a disposable audit project. Never regenerates existing game assets.</summary>
    public static class UdtWorkbenchAudit
    {
        private static int checks;
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            checks = 0;
            var index = JsonUtility.FromJson<WorkbenchInventory>(File.ReadAllText(UdtTestWorkbench.InventoryPath));
            Check(index != null && index.schemaVersion == 1 && index.entries.Length == 28, "Test inventory");
            var menus = TypeCache.GetMethodsWithAttribute<MenuItem>().SelectMany(method => method.GetCustomAttributes(typeof(MenuItem), false).Cast<MenuItem>())
                .Where(item => !item.validate).Select(item => item.menuItem).ToHashSet(StringComparer.Ordinal);
            foreach (var test in index.entries)
            {
                Check(menus.Contains(test.menu), "Missing launch menu: " + test.menu);
                Check(test.menu.IndexOf("초기화", StringComparison.Ordinal) < 0, "Destructive menu in launcher");
                Check(File.Exists(test.source), "Missing launch source");
                if (!string.IsNullOrEmpty(test.scene)) Check(AssetDatabase.LoadAssetAtPath<SceneAsset>(test.scene) != null, "Missing test scene: " + test.scene);
            }
            Check(UdtWorkbenchCorePlay.PrepareScene(), "Workbench scene preparation");
            var sceneDependencies = AssetDatabase.GetDependencies(UdtWorkbenchCorePlay.ScenePath);
            Check(!sceneDependencies.Any(p => p.EndsWith(".cs", StringComparison.Ordinal)), "Workbench empty scene unexpectedly has auto-boot scripts");
            foreach (string path in AssetDatabase.FindAssets("t:CoreEventDefinition", new[] { "Assets/_UDT3/Data/CoreEvents" }).Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p), "^C[0-9]{2}_Phase7\\.asset$")))
            {
                var core = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(path);
                string before = EditorJsonUtility.ToJson(core);
                Check(UdtTestWorkbench.ValidateTarget(core).StartsWith("PASS", StringComparison.Ordinal), "Core structure: " + path);
                string save = UdtWorkbenchCorePlay.SavePath(core.EventId.Value);
                Check(save.Contains(Path.Combine("Technical", "TestWorkbench", "cores")) && !save.Contains(RunStateFileStore.DebugFolderName), "Core slot isolation");
                var clone = UnityEngine.Object.Instantiate(core);
                var host = new GameObject("Workbench audit"); host.SetActive(false);
                try
                {
                    var runner = host.AddComponent<CoreEventRunner>();
                    var state = RunState.CreateDebugInitialState(clone.EventId.Value, clone.OpeningNodeId.Value);
                    int writes = 0;
                    Check(runner.TryInitializeOwnedSession(clone, state, false, (value, reason) => { writes++; return true; }, out string reason), "Owned session: " + reason);
                    Check(state.SaveVersion == RunState.CurrentSaveVersion, "Save version changed");
                    Check(EditorJsonUtility.ToJson(core) == before, "Source mutation");
                }
                finally { UnityEngine.Object.DestroyImmediate(host); UnityEngine.Object.DestroyImmediate(clone); }
            }
            foreach (string path in new[] { "Assets/_UDT3/Data/System/ActivityPlanCatalog.asset", "Assets/_UDT3/Data/System/LifeResources_Prototype.asset", "Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset" })
                Check(UdtTestWorkbench.ValidateTarget(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path)).StartsWith("PASS", StringComparison.Ordinal), "Data structure: " + path);
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            string original = EditorJsonUtility.ToJson(catalog);
            // Exercise a real SerializedObject edit and Undo, then prove the approved asset is intact.
            var serialized = new SerializedObject(catalog);
            Undo.RecordObject(catalog, "Workbench audit edit");
            var xp = serialized.FindProperty("cards").GetArrayElementAtIndex(0).FindPropertyRelative("primaryXp");
            int previousXp = xp.intValue;
            xp.intValue = previousXp + 1; serialized.ApplyModifiedProperties();
            Check(catalog.Cards[0].PrimaryXp == previousXp + 1, "Serialized edit");
            Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
            Check(EditorJsonUtility.ToJson(catalog) == original, "Undo restore");
            AssetDatabase.SaveAssetIfDirty(catalog);
            var bad = UnityEngine.Object.Instantiate(catalog);
            try
            {
                var invalid = new SerializedObject(bad);
                invalid.FindProperty("cards").GetArrayElementAtIndex(0).FindPropertyRelative("primaryXp").intValue = -1;
                invalid.ApplyModifiedPropertiesWithoutUndo();
                Check(UdtTestWorkbench.ValidateTarget(bad).StartsWith("FAIL", StringComparison.Ordinal), "Invalid data rejection");
            }
            finally { UnityEngine.Object.DestroyImmediate(bad); }
            bool rejected = false;
            try { UdtWorkbenchCorePlay.SavePath("../u2_debug_slot0"); } catch (ArgumentException) { rejected = true; }
            Check(rejected, "Slot traversal rejection");
            Directory.CreateDirectory(UdtTestWorkbench.Folder);
            File.WriteAllText(UdtTestWorkbench.Folder + "/validation.json", "{\"status\":\"PASS\",\"checks\":" + checks + ",\"scope\":\"menu resolution, scenes, Core18 boot, data validation, edit Undo, isolated save paths\"}");
            Debug.Log("[UDT3] TEST WORKBENCH AUDIT PASS | Checks:" + checks + " | Core18 | EditUndo | SlotIsolation | Save17");
        }
        private static void Check(bool value, string reason)
        {
            checks++; if (!value) throw new InvalidOperationException("Workbench audit: " + reason);
        }
    }
}
#endif
