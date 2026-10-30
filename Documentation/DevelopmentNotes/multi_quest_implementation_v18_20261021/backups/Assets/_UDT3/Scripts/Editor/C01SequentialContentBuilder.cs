#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>Explicit import into a new editable Core asset. Never replaces a legacy graph/catalog.</summary>
    public static class C01SequentialContentBuilder
    {
        public const string AssetPath = "Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset";
        public const string SeedResourcePath = "CoreEvents/C01_SequentialV3.seed";

        public static CoreEventDefinition BuildInMemory()
        {
            var seed = Resources.Load<TextAsset>(SeedResourcePath);
            if (seed == null) throw new InvalidOperationException("C01 v3 approved import seed is missing.");
            var definition = ScriptableObject.CreateInstance<CoreEventDefinition>();
            definition.name = "C01_SequentialV3";
            definition.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                JsonUtility.FromJsonOverwrite(seed.text, definition);
                if (!C01SequentialContent.IsSequential(definition) || definition.Nodes.Count != 34 ||
                    definition.StatGates.Count != 3 || definition.CompletionPayloads.Count != 7)
                    throw new InvalidOperationException("C01 v3 import identity or graph scope differs from the approved manuscript.");
                return definition;
            }
            catch { UnityEngine.Object.DestroyImmediate(definition); throw; }
        }

        [MenuItem("UDT3/Core/C01 Sequential v3/Select Production Manuscript")]
        public static void SelectManuscript()
        {
            var definition = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(AssetPath);
            if (definition == null) throw new InvalidOperationException("C01 v3 production asset is missing.");
            Selection.activeObject = definition;
            EditorGUIUtility.PingObject(definition);
        }

        [MenuItem("UDT3/Core/C01 Sequential v3/Import Missing Asset Only")]
        public static void ImportMissingAssetOnly()
        {
            if (AssetDatabase.LoadMainAssetAtPath(AssetPath) != null)
                throw new InvalidOperationException("The editable C01 v3 asset already exists; explicit manuscript edits must be preserved.");
            var definition = BuildInMemory();
            definition.hideFlags = HideFlags.None;
            AssetDatabase.CreateAsset(definition, AssetPath);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif
