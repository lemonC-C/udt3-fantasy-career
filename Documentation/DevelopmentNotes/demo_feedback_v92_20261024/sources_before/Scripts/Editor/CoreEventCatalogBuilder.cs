#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class CoreEventCatalogBuilder
    {
        public const string CatalogPath =
            "Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset";

        public const string C01Path =
            "Assets/_UDT3/Data/CoreEvents/C01_Test.asset";

        public const string C02Path =
            "Assets/_UDT3/Data/CoreEvents/C02_Test.asset";

        [MenuItem("UDT3/Data/Rebuild Core Event Catalog + Wire Bootstrap")]
        public static void RebuildCatalogAndWireBootstrap()
        {
            var currentCatalog = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(CatalogPath);
            if (currentCatalog?.FindDefaultEvent()?.ContentSchemaVersion == CoreEventContentSchema.CurrentVersion)
            {
                // The old menu cannot roll an accepted current Catalog back to
                // the preserved authoring fixtures.
                CoreProductionImport.PromoteLatestCatalogAndSceneReferences();
                return;
            }
            CoreEventDefinition c01 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C01Path);

            CoreEventDefinition c02 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C02Path);

            if (c01 == null ||
                c02 == null)
            {
                Debug.LogError(
                    "[UDT3] Catalog Builder FAIL | C01_Test.asset과 C02_Test.asset이 모두 필요합니다.");

                return;
            }

            CoreEventCatalog catalog =
                AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(
                    CatalogPath);

            if (catalog == null)
            {
                catalog =
                    ScriptableObject.CreateInstance<CoreEventCatalog>();

                AssetDatabase.CreateAsset(
                    catalog,
                    CatalogPath);
            }

            SerializedObject catalogSo =
                new SerializedObject(
                    catalog);

            SetStableId(
                catalogSo.FindProperty("defaultEventId"),
                "EV_CORE_C01");

            SerializedProperty events =
                catalogSo.FindProperty("coreEvents");

            events.arraySize =
                2;

            events.GetArrayElementAtIndex(0).objectReferenceValue =
                c01;

            events.GetArrayElementAtIndex(1).objectReferenceValue =
                c02;

            // Revalidating an already wired legacy fixture must not rewrite its
            // byte-pinned Asset solely to serialize a newly added optional field.
            if (catalogSo.ApplyModifiedProperties()) EditorUtility.SetDirty(catalog);

            int wiredRunners =
                WireBootstrap(
                    catalog,
                    c01);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"[UDT3] Core Event Catalog Rebuild PASS | CatalogEvents: 2 | Default: EV_CORE_C01 | C01: READY | C02: READY | BootstrapRunnerCatalogRefs: {wiredRunners} | BootstrapCoreEventFallback: C01 | SaveVersion: {UDT3.State.RunState.CurrentSaveVersion} | Stage: C02-02");
        }

        [MenuItem("UDT3/Data/Validate Core Event Catalog + Bootstrap")]
        public static void ValidateCatalogAndBootstrap()
        {
            CoreEventCatalog catalog =
                AssetDatabase.LoadAssetAtPath<CoreEventCatalog>(
                    CatalogPath);

            CoreEventDefinition c01 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C01Path);

            CoreEventDefinition c02 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C02Path);

            if (catalog == null ||
                c01 == null ||
                c02 == null)
            {
                Debug.LogError(
                    "[UDT3] Catalog Validation FAIL | Catalog / C01 / C02 asset 누락");

                return;
            }

            bool catalogOk =
                catalog.DefaultEventId.Value ==
                    "EV_CORE_C01" &&
                catalog.CoreEvents.Count ==
                    2 &&
                catalog.FindEvent(
                    "EV_CORE_C01") ==
                    c01 &&
                catalog.FindEvent(
                    "EV_CORE_C02") ==
                    c02;

            int runnerCatalogRefs =
                0;

            int runnerFallbackC01Refs =
                0;

            int runnerDirectC02Refs =
                0;

            ValidateBootstrapReferences(
                catalog,
                c01,
                c02,
                ref runnerCatalogRefs,
                ref runnerFallbackC01Refs,
                ref runnerDirectC02Refs);

            bool bootstrapOk =
                runnerCatalogRefs >=
                    1 &&
                runnerFallbackC01Refs >=
                    1 &&
                runnerDirectC02Refs ==
                    0;

            if (!catalogOk ||
                !bootstrapOk)
            {
                Debug.LogError(
                    $"[UDT3] Catalog Validation FAIL | CatalogOk: {catalogOk} | RunnerCatalogRefs: {runnerCatalogRefs} | FallbackC01Refs: {runnerFallbackC01Refs} | DirectC02Refs: {runnerDirectC02Refs}");

                return;
            }

            Debug.Log(
                $"[UDT3] Core Event Catalog Validation PASS | Events: 2 | Default: EV_CORE_C01 | ResolveC01: PASS | ResolveC02: PASS | RunnerCatalogRefs: {runnerCatalogRefs} | FallbackC01Refs: {runnerFallbackC01Refs} | DirectC02Refs: {runnerDirectC02Refs} | SaveVersion: {UDT3.State.RunState.CurrentSaveVersion} | Stage: C02-02");
        }

        private static int WireBootstrap(
            CoreEventCatalog catalog,
            CoreEventDefinition c01)
        {
            int wired =
                0;

            string[] guids =
                AssetDatabase.FindAssets(
                    "Bootstrap t:Scene");

            for (int i = 0;
                 i < guids.Length;
                 i++)
            {
                string scenePath =
                    AssetDatabase.GUIDToAssetPath(
                        guids[i]);

                if (!string.Equals(
                    Path.GetFileNameWithoutExtension(
                        scenePath),
                    "Bootstrap",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Scene scene =
                    SceneManager.GetSceneByPath(
                        scenePath);

                bool wasLoaded =
                    scene.IsValid() &&
                    scene.isLoaded;

                if (!wasLoaded)
                {
                    scene =
                        EditorSceneManager.OpenScene(
                            scenePath,
                            OpenSceneMode.Additive);
                }

                bool sceneChanged =
                    false;

                foreach (GameObject root in
                    scene.GetRootGameObjects())
                {
                    CoreEventRunner[] runners =
                        root.GetComponentsInChildren<CoreEventRunner>(
                            true);

                    for (int r = 0;
                         r < runners.Length;
                         r++)
                    {
                        SerializedObject so =
                            new SerializedObject(
                                runners[r]);

                        SerializedProperty catalogProp =
                            so.FindProperty(
                                "eventCatalog");

                        SerializedProperty coreEventProp =
                            so.FindProperty(
                                "coreEvent");

                        if (catalogProp == null ||
                            coreEventProp == null)
                        {
                            continue;
                        }

                        bool changed =
                            false;

                        if (catalogProp.objectReferenceValue !=
                            catalog)
                        {
                            catalogProp.objectReferenceValue =
                                catalog;

                            changed =
                                true;
                        }

                        if (coreEventProp.objectReferenceValue ==
                            null)
                        {
                            coreEventProp.objectReferenceValue =
                                c01;

                            changed =
                                true;
                        }

                        if (changed)
                        {
                            so.ApplyModifiedProperties();
                            EditorUtility.SetDirty(
                                runners[r]);

                            sceneChanged =
                                true;
                        }

                        wired++;
                    }
                }

                if (sceneChanged)
                {
                    EditorSceneManager.MarkSceneDirty(
                        scene);

                    EditorSceneManager.SaveScene(
                        scene);
                }

                if (!wasLoaded)
                {
                    EditorSceneManager.CloseScene(
                        scene,
                        true);
                }
            }

            return wired;
        }

        private static void ValidateBootstrapReferences(
            CoreEventCatalog catalog,
            CoreEventDefinition c01,
            CoreEventDefinition c02,
            ref int catalogRefs,
            ref int c01Refs,
            ref int c02Refs)
        {
            string[] guids =
                AssetDatabase.FindAssets(
                    "Bootstrap t:Scene");

            for (int i = 0;
                 i < guids.Length;
                 i++)
            {
                string scenePath =
                    AssetDatabase.GUIDToAssetPath(
                        guids[i]);

                if (!string.Equals(
                    Path.GetFileNameWithoutExtension(
                        scenePath),
                    "Bootstrap",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Scene scene =
                    SceneManager.GetSceneByPath(
                        scenePath);

                bool wasLoaded =
                    scene.IsValid() &&
                    scene.isLoaded;

                if (!wasLoaded)
                {
                    scene =
                        EditorSceneManager.OpenScene(
                            scenePath,
                            OpenSceneMode.Additive);
                }

                foreach (GameObject root in
                    scene.GetRootGameObjects())
                {
                    CoreEventRunner[] runners =
                        root.GetComponentsInChildren<CoreEventRunner>(
                            true);

                    for (int r = 0;
                         r < runners.Length;
                         r++)
                    {
                        SerializedObject so =
                            new SerializedObject(
                                runners[r]);

                        SerializedProperty catalogProp =
                            so.FindProperty(
                                "eventCatalog");

                        SerializedProperty coreEventProp =
                            so.FindProperty(
                                "coreEvent");

                        if (catalogProp != null &&
                            catalogProp.objectReferenceValue ==
                                catalog)
                        {
                            catalogRefs++;
                        }

                        if (coreEventProp != null &&
                            coreEventProp.objectReferenceValue ==
                                c01)
                        {
                            c01Refs++;
                        }

                        if (coreEventProp != null &&
                            coreEventProp.objectReferenceValue ==
                                c02)
                        {
                            c02Refs++;
                        }
                    }
                }

                if (!wasLoaded)
                {
                    EditorSceneManager.CloseScene(
                        scene,
                        true);
                }
            }
        }

        private static void SetStableId(
            SerializedProperty stableIdProperty,
            string value)
        {
            if (stableIdProperty == null)
            {
                return;
            }

            SerializedProperty valueProperty =
                stableIdProperty.FindPropertyRelative(
                    "value");

            if (valueProperty != null)
            {
                valueProperty.stringValue =
                    value;
            }
        }
    }
}
#endif
