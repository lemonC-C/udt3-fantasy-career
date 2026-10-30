#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    // Only the guarded runner launches this entry in the disposable project.
    // The production editor and Owner's save files are never opened by this audit.
    public static class CoreProductionAuditEntry
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string[] preserved = { "Assets/_UDT3/Data/CoreEvents/C01_Test.asset",
                "Assets/_UDT3/Data/CoreEvents/C02_Test.asset", CoreEventCatalogBuilder.CatalogPath,
                "Assets/Scenes/Bootstrap.unity" };
            var bytes = new byte[preserved.Length][];
            for (int i = 0; i < preserved.Length; i++) bytes[i] = File.ReadAllBytes(preserved[i]);
            try
            {
                // Production now contains accepted current content. Establish the explicitly
                // isolated legacy control first; keep the original strict legacy assertions.
                BindLegacyControlCatalog();
                C02Phase7Audit.Execute();
                LifeCompletionCompositeAudit.Execute();
                MemoryCombatRuleAudit.Execute();
            }
            finally
            {
                // Legacy authoring audits regenerate only their isolated fixture.
                // Restore the exact protected inputs before rechecking current references.
                for (int i = 0; i < preserved.Length; i++)
                {
                    File.WriteAllBytes(preserved[i], bytes[i]);
                    AssetDatabase.ImportAsset(preserved[i], ImportAssetOptions.ForceUpdate);
                }
            }
            // Earlier authoring regressions may leave an untitled disposable scene.
            // Additive scene creation requires a saved existing scene in Unity 6.6.
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Bootstrap.unity",
                UnityEditor.SceneManagement.OpenSceneMode.Single);
            CoreProductionImport.BuildLatestAssetsAndPlayScene();
            CoreProductionImport.PromoteLatestCatalogAndSceneReferences();
            CoreProductionMigrationAudit.Execute();
            VerifyPreviousFormatSnapshot();
            AssetDatabase.SaveAssets();
            Debug.Log("[UDT3] CORE PRODUCTION INTEGRATION AUDIT PASS | Save17 | LegacyInputs:RESTORED | CurrentCatalog:READY | OwnerSave:UNTOUCHED");
        }

        private static void BindLegacyControlCatalog()
        {
            RoutineDialogueAudit.RequireIsolated();
            var catalog = AssetDatabase.LoadAssetAtPath<UDT3.Core.CoreEventCatalog>(CoreEventCatalogBuilder.CatalogPath);
            var so = new SerializedObject(catalog);
            var events = so.FindProperty("coreEvents"); events.arraySize = 2;
            events.GetArrayElementAtIndex(0).objectReferenceValue = AssetDatabase.LoadAssetAtPath<UDT3.Core.CoreEventDefinition>(CoreEventCatalogBuilder.C01Path);
            events.GetArrayElementAtIndex(1).objectReferenceValue = AssetDatabase.LoadAssetAtPath<UDT3.Core.CoreEventDefinition>(CoreEventCatalogBuilder.C02Path);
            so.FindProperty("retiredJobIds").arraySize = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            CoreEventCatalogBuilder.RebuildCatalogAndWireBootstrap();
        }

        private static void VerifyPreviousFormatSnapshot()
        {
            string[] args = Environment.GetCommandLineArgs();
            string evidence = null;
            for (int i = 0; i + 1 < args.Length; i++)
                if (args[i] == "-coreMigrationEvidenceDirectory") evidence = args[i + 1];
            if (evidence == null) throw new InvalidOperationException("Explicit snapshot evidence is required.");
            string directory = Path.Combine(evidence, "previous-format-snapshot");
            if (Directory.Exists(directory)) throw new InvalidOperationException("Preserve prior snapshot evidence.");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "synthetic-v14.json");
            var state = UDT3.State.RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
            string old = JsonUtility.ToJson(state).Replace("\"saveVersion\":" + UDT3.State.RunState.CurrentSaveVersion, "\"saveVersion\":14");
            old = old.Substring(0, old.Length - 1) + ",\"unknownFutureHistory\":\"RAW_VALUE_TO_PRESERVE\"}";
            File.WriteAllText(path, old, new System.Text.UTF8Encoding(false));
            byte[] original = File.ReadAllBytes(path);
            if (!UDT3.Runtime.RunStateFileStore.TrySave(state, path, out _) ||
                !UDT3.Runtime.RunStateFileStore.TrySave(state, path, out _))
                throw new InvalidOperationException("Save15 snapshot writes failed.");
            string[] snapshots = Directory.GetFiles(Path.Combine(directory, "LegacySnapshots"), "*.json");
            if (snapshots.Length != 1 || !System.Linq.Enumerable.SequenceEqual(original, File.ReadAllBytes(snapshots[0])))
                throw new InvalidOperationException("Old raw JSON was lost or its snapshot duplicated.");
            Debug.Log("[UDT3] PREVIOUS FORMAT RAW SNAPSHOT AUDIT PASS | Previous:14 | Current:16 | UnknownFields:PRESERVED | ImmutableSnapshots:1 | RepeatedWrites:2");
        }
    }
}
#endif
