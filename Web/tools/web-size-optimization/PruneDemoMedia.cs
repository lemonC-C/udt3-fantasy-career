#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Build-clone-only reference pruning. Source assets and runtime rules are never edited.</summary>
    public static class DemoMediaPruner
    {
        const string CloneProject = "D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string ReceiptPath = "D:/unity/project/UDT3/Review/web_size_optimization_20261028/media-prune-report.json";
        const string ExcludedRoot = "Assets/_WebDemoExcluded";

        [Serializable] public sealed class Change { public string owner, property, removedAsset, removedGuid; }
        [Serializable] public sealed class Move { public string from, to; }
        [Serializable] public sealed class Receipt
        {
            public string status, project, failure;
            public bool dryRun, keepSummer = true, removeWinterLife, manuscriptsUnchanged, stableCatalogReferencesUnchanged,
                allNpcPortraitsPreserved, activitySpringBackgroundsPreserved, pastureBattlePreserved, buildScenesUnchanged;
            public int enabledScenes, manuscriptCount, protectedMediaReferenceCount, dependencyCountBefore, dependencyCountAfter;
            public string[] removedDependencies, remainingExplorationDependencies;
            public List<Change> changes = new List<Change>();
            public List<Move> moves = new List<Move>();
        }

        public static Receipt Apply() { return Apply(false, true); }

        public static Receipt Apply(bool dryRun, bool removeWinterLife)
        {
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            Require(string.Equals(project, CloneProject, StringComparison.OrdinalIgnoreCase), "Pruning is permitted only in the disposable Web clone.");
            Require(Application.isBatchMode && !Application.isPlaying, "Use the isolated batch Editor before building.");
            string policy = File.ReadAllText(Path.Combine(project, "Assets/_UDT3/Resources/Demo/ExperiencePolicy.json"));
            Require(policy.Contains("\"demo\":true") && policy.Contains("\"explorationAvailable\":false"), "This prune requires the current demo with exploration disabled.");
            var receipt = new Receipt { status = "STARTED", project = project, dryRun = dryRun, removeWinterLife = removeWinterLife };
            try
            {
                string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
                Require(scenes.Length == 14, "Preserve all fourteen scenes required by the existing screen host.");
                receipt.enabledScenes = scenes.Length;
                var beforeDependencies = Dependencies(scenes);
                receipt.dependencyCountBefore = beforeDependencies.Count;
                var protectedManuscripts = CaptureManuscripts(out int manuscriptCount, out int referenceCount);
                receipt.manuscriptCount = manuscriptCount; receipt.protectedMediaReferenceCount = referenceCount;
                Require(manuscriptCount > 0 && referenceCount > 0, "No manuscript media references were captured.");
                var stableBefore = CaptureStableCatalogReferences();
                var npcBefore = CaptureNpcPortraits();
                var activityBefore = CaptureActivitySpring();
                var palette = AssetDatabase.LoadAssetAtPath<ExplorationMusicPalette>("Assets/_UDT3/Resources/ExplorationMusic.asset");
                Require(palette != null && palette.pastureBattle != null, "The demo pasture battle track must exist.");
                string battleBefore = Identity(palette.pastureBattle);

                foreach (string guid in AssetDatabase.FindAssets("t:NpcMediaCatalog", new[] { "Assets/_UDT3" }))
                {
                    var catalog = AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                    var so = new SerializedObject(catalog);
                    for (int i = 0; i < catalog.entries.Count; i++)
                        ClearSeasons(so, "entries.Array.data[" + i + "].seasons", receipt, dryRun, removeWinterLife);
                    Commit(so, dryRun);
                }
                foreach (string guid in AssetDatabase.FindAssets("t:ActivityMediaCatalog", new[] { "Assets/_UDT3" }))
                {
                    var catalog = AssetDatabase.LoadAssetAtPath<ActivityMediaCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                    var so = new SerializedObject(catalog);
                    for (int i = 0; i < catalog.entries.Length; i++)
                        ClearSeasons(so, "entries.Array.data[" + i + "].seasons", receipt, dryRun, removeWinterLife);
                    Commit(so, dryRun);
                }
                foreach (string guid in AssetDatabase.FindAssets("t:FlowMusicPalette", new[] { "Assets/_UDT3" }))
                {
                    var so = new SerializedObject(AssetDatabase.LoadAssetAtPath<FlowMusicPalette>(AssetDatabase.GUIDToAssetPath(guid)));
                    // Keep summer for any June recovery/ending reached from the final demo encounter.
                    Clear(so, "autumn", receipt, dryRun);
                    if (removeWinterLife) Clear(so, "winter", receipt, dryRun);
                    Commit(so, dryRun);
                }
                // Keep the palette Resource itself and the one track DemoCombatFlow explicitly reads.
                var music = new SerializedObject(palette);
                foreach (string name in new[] { "exploration", "forestBattle", "lakeBattle", "wildernessBattle", "seaBattle", "wallBattle", "castleBattle", "eveningStarBattle", "golgothaBattle", "deathBattle", "lightSkyBattle" })
                    Clear(music, name, receipt, dryRun);
                Commit(music, dryRun);

                foreach (string path in scenes)
                {
                    Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    var directBefore = CaptureSceneCritical(scene);
                    int oldCount = receipt.changes.Count;
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        foreach (var view in root.GetComponentsInChildren<FlowScenePresentation>(true))
                        {
                            var so = new SerializedObject(view);
                            ClearSeasons(so, "seasons", receipt, dryRun, removeWinterLife); Commit(so, dryRun);
                        }
                        foreach (var actor in root.GetComponentsInChildren<FlowNpcActor>(true))
                        {
                            var so = new SerializedObject(actor);
                            ClearSeasons(so, "seasons", receipt, dryRun, removeWinterLife); Commit(so, dryRun);
                        }
                    }
                    Require(Equal(directBefore, CaptureSceneCritical(scene)), "Scene prologue/combat direct references changed: " + path);
                    if (!dryRun && oldCount != receipt.changes.Count) EditorSceneManager.SaveScene(scene);
                }
                if (!dryRun)
                {
                    AssetDatabase.SaveAssets();
                    MoveResource("Assets/_UDT3/Resources/Exploration", ExcludedRoot + "/Exploration", receipt);
                    MoveResource("Assets/_UDT3/Resources/ManuscriptReview", ExcludedRoot + "/ManuscriptReview", receipt);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                }
                receipt.manuscriptsUnchanged = Equal(protectedManuscripts, CaptureManuscripts(out _, out _));
                receipt.stableCatalogReferencesUnchanged = Equal(stableBefore, CaptureStableCatalogReferences());
                receipt.allNpcPortraitsPreserved = Equal(npcBefore, CaptureNpcPortraits());
                receipt.activitySpringBackgroundsPreserved = Equal(activityBefore, CaptureActivitySpring());
                receipt.pastureBattlePreserved = battleBefore == Identity(palette.pastureBattle);
                receipt.buildScenesUnchanged = scenes.SequenceEqual(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path));
                Require(receipt.manuscriptsUnchanged && receipt.stableCatalogReferencesUnchanged && receipt.allNpcPortraitsPreserved && receipt.activitySpringBackgroundsPreserved && receipt.pastureBattlePreserved && receipt.buildScenesUnchanged, "A protected demo reference changed.");
                var afterDependencies = Dependencies(scenes);
                receipt.dependencyCountAfter = afterDependencies.Count;
                receipt.removedDependencies = beforeDependencies.Except(afterDependencies).OrderBy(x => x).ToArray();
                receipt.remainingExplorationDependencies = afterDependencies.Where(x => x.IndexOf("Exploration", StringComparison.OrdinalIgnoreCase) >= 0 && !x.EndsWith(".cs")).OrderBy(x => x).ToArray();
                receipt.status = dryRun ? "DRY_RUN_PASS" : "PRUNE_PASS";
                return receipt;
            }
            catch (Exception error) { receipt.status = "FAILED"; receipt.failure = error.ToString(); throw; }
            finally
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath));
                File.WriteAllText(ReceiptPath, JsonUtility.ToJson(receipt, true));
            }
        }

        static void ClearSeasons(SerializedObject so, string path, Receipt receipt, bool dry, bool winter)
        {
            // Callers are only the four known owners of typed SeasonalBackgrounds.
            Require(so.FindProperty(path) != null, "Missing typed SeasonalBackgrounds: " + path);
            // Spring and summer remain covered by the protected-reference snapshots.
            Clear(so, path + ".autumn", receipt, dry);
            if (winter) Clear(so, path + ".winter", receipt, dry);
        }
        static void Clear(SerializedObject so, string path, Receipt receipt, bool dry)
        {
            var property = so.FindProperty(path);
            Require(property != null && property.propertyType == SerializedPropertyType.ObjectReference, "Missing media field: " + path);
            var value = property.objectReferenceValue; if (value == null) return;
            receipt.changes.Add(new Change { owner = Owner(so.targetObject), property = path, removedAsset = AssetDatabase.GetAssetPath(value), removedGuid = Identity(value) });
            if (!dry) property.objectReferenceValue = null;
        }
        static void Commit(SerializedObject so, bool dry)
        {
            if (!dry && so.ApplyModifiedPropertiesWithoutUndo()) EditorUtility.SetDirty(so.targetObject);
        }
        static void MoveResource(string from, string to, Receipt receipt)
        {
            if (!AssetDatabase.IsValidFolder(from))
            {
                Require(AssetDatabase.IsValidFolder(to), "Expected Resource folder is absent: " + from); return;
            }
            if (!AssetDatabase.IsValidFolder(ExcludedRoot)) AssetDatabase.CreateFolder("Assets", "_WebDemoExcluded");
            Require(!AssetDatabase.IsValidFolder(to), "Do not overwrite excluded assets: " + to);
            string error = AssetDatabase.MoveAsset(from, to); Require(string.IsNullOrEmpty(error), error);
            receipt.moves.Add(new Move { from = from, to = to });
        }
        static HashSet<string> Dependencies(string[] scenes)
        {
            var resources = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/", StringComparison.Ordinal) && p.Contains("/Resources/") && !AssetDatabase.IsValidFolder(p) && !p.EndsWith(".cs") && !p.EndsWith(".meta"));
            return new HashSet<string>(AssetDatabase.GetDependencies(scenes.Concat(resources).ToArray(), true), StringComparer.Ordinal);
        }
        static string Identity(UnityEngine.Object value)
        {
            if (value == null) return "null";
            return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value, out string guid, out long localId) ? guid + ":" + localId : value.GetType().FullName + ":" + value.name;
        }
        static string Owner(UnityEngine.Object value)
        {
            if (value is Component component) return component.gameObject.scene.path + "#" + Hierarchy(component.transform) + ":" + component.GetType().Name;
            return AssetDatabase.GetAssetPath(value);
        }
        static string Hierarchy(Transform value) { return value.parent == null ? value.name : Hierarchy(value.parent) + "/" + value.name; }
        static void CaptureRefs(UnityEngine.Object value, string owner, Dictionary<string, string> result, bool skipSeasonal)
        {
            var so = new SerializedObject(value); var p = so.GetIterator();
            while (p.Next(true))
            {
                if (p.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (skipSeasonal && (p.propertyPath.EndsWith(".seasons.autumn") || p.propertyPath.EndsWith(".seasons.winter") || p.propertyPath == "seasons.autumn" || p.propertyPath == "seasons.winter" || p.propertyPath == "autumn" || p.propertyPath == "winter")) continue;
                result[owner + "#" + p.propertyPath] = Identity(p.objectReferenceValue);
            }
        }
        static Dictionary<string, string> CaptureManuscripts(out int count, out int refs)
        {
            var result = new Dictionary<string, string>(); count = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:PrologueManuscript", new[] { "Assets/_UDT3" })
                .Concat(AssetDatabase.FindAssets("t:DialogueSequenceManuscript", new[] { "Assets/_UDT3" })).Distinct())
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); var manuscript = AssetDatabase.LoadAssetAtPath<PrologueManuscript>(path);
                if (manuscript == null) continue; count++;
                // Inherited dialogue sequences contain page portraitOverride/music/sounds too.
                CaptureRefs(manuscript, path, result, false);
                result[path + "#completeSerializedContent"] = EditorJsonUtility.ToJson(manuscript, false);
            }
            refs = result.Count - count; return result;
        }
        static Dictionary<string, string> CaptureStableCatalogReferences()
        {
            var result = new Dictionary<string, string>();
            foreach (string type in new[] { "NpcMediaCatalog", "ActivityMediaCatalog", "FlowMusicPalette" })
                foreach (string guid in AssetDatabase.FindAssets("t:" + type, new[] { "Assets/_UDT3" }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid); CaptureRefs(AssetDatabase.LoadMainAssetAtPath(path), path, result, true);
                }
            return result;
        }
        static Dictionary<string, string> CaptureNpcPortraits()
        {
            var result = new Dictionary<string, string>();
            foreach (string guid in AssetDatabase.FindAssets("t:NpcMediaCatalog", new[] { "Assets/_UDT3" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); var catalog = AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(path);
                foreach (var entry in catalog.entries)
                {
                    result[path + "#" + entry.npcId + ".portrait"] = Identity(entry.portraitSprite);
                    result[path + "#" + entry.npcId + ".spring"] = Identity(entry.seasons?.spring);
                    for (int i = 0; i < (entry.expressions?.Length ?? 0); i++) result[path + "#" + entry.npcId + ".expression" + i] = Identity(entry.expressions[i]?.sprite);
                }
            }
            return result;
        }
        static Dictionary<string, string> CaptureActivitySpring()
        {
            var result = new Dictionary<string, string>();
            foreach (string guid in AssetDatabase.FindAssets("t:ActivityMediaCatalog", new[] { "Assets/_UDT3" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); var catalog = AssetDatabase.LoadAssetAtPath<ActivityMediaCatalog>(path);
                foreach (var entry in catalog.entries) result[path + "#" + entry.modeId] = Identity(entry.seasons?.spring);
            }
            return result;
        }
        static Dictionary<string, string> CaptureSceneCritical(Scene scene)
        {
            var result = new Dictionary<string, string>();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component is PrologueScreenView || component is DemoCombatFlow) CaptureRefs(component, Owner(component), result, false);
                    // Known scene owners may lose autumn/winter only; include their summer fields.
                    if (component is FlowScenePresentation || component is FlowNpcActor) CaptureRefs(component, Owner(component), result, true);
                }
            return result;
        }
        static bool Equal(Dictionary<string, string> a, Dictionary<string, string> b) { return a.Count == b.Count && a.All(pair => b.TryGetValue(pair.Key, out string other) && pair.Value == other); }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
