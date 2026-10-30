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
                "Assets/_UDT3/Data/CoreEvents/C02_Test.asset" };
            var bytes = new byte[preserved.Length][];
            for (int i = 0; i < preserved.Length; i++) bytes[i] = File.ReadAllBytes(preserved[i]);
            try
            {
                // Close the legacy control scope before current assets exist.
                // W2/W3 source/hash gates remain authoritative and unchanged.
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
            Debug.Log("[UDT3] CORE PRODUCTION INTEGRATION AUDIT PASS | Save15 | LegacyInputs:RESTORED | CurrentCatalog:READY | OwnerSave:UNTOUCHED");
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
            string old = JsonUtility.ToJson(state).Replace("\"saveVersion\":15", "\"saveVersion\":14");
            old = old.Substring(0, old.Length - 1) + ",\"unknownFutureHistory\":\"RAW_VALUE_TO_PRESERVE\"}";
            File.WriteAllText(path, old, new System.Text.UTF8Encoding(false));
            byte[] original = File.ReadAllBytes(path);
            if (!UDT3.Runtime.RunStateFileStore.TrySave(state, path, out _) ||
                !UDT3.Runtime.RunStateFileStore.TrySave(state, path, out _))
                throw new InvalidOperationException("Save15 snapshot writes failed.");
            string[] snapshots = Directory.GetFiles(Path.Combine(directory, "LegacySnapshots"), "*.json");
            if (snapshots.Length != 1 || !System.Linq.Enumerable.SequenceEqual(original, File.ReadAllBytes(snapshots[0])))
                throw new InvalidOperationException("Old raw JSON was lost or its snapshot duplicated.");
            Debug.Log("[UDT3] PREVIOUS FORMAT RAW SNAPSHOT AUDIT PASS | Previous:14 | Current:15 | UnknownFields:PRESERVED | ImmutableSnapshots:1 | RepeatedWrites:2");
        }
    }
}
#endif
