#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class CleanupEditorChecks
    {
        [Serializable] class InspectorSpec { public List<InspectorTarget> editors; }
        [Serializable] class InspectorTarget { public string type; public string[] properties; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            InstantNavigationRegressionAudit.Execute();
            var spec = JsonUtility.FromJson<InspectorSpec>(File.ReadAllText("Tools/ProjectCleanup_20261010/InspectorAudit/expected-view-properties.json"));
            var seen = new HashSet<string>();
            int properties = 0;
            foreach (GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen)))
            {
                var scene = EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
                foreach (var component in scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<MonoBehaviour>(true)).Where(x => x != null))
                {
                    string type = component.GetType().Name;
                    InspectorTarget expected = spec.editors.FirstOrDefault(x => x.type == type);
                    if (expected == null || !seen.Add(type)) continue;
                    using (var data = new SerializedObject(component))
                        foreach (string field in expected.properties)
                        {
                            if (data.FindProperty(field) == null) throw new InvalidOperationException(type + " missing Inspector field " + field);
                            properties++;
                        }
                    var inspector = Editor.CreateEditor(component);
                    if (inspector == null || inspector.GetType().Namespace != "UDT3.EditorTools")
                        throw new InvalidOperationException("Custom Inspector missing: " + type);
                    UnityEngine.Object.DestroyImmediate(inspector);
                }
            }
            if (seen.Count != spec.editors.Count) throw new InvalidOperationException("Inspector targets not checked: " + string.Join(",", spec.editors.Where(x => !seen.Contains(x.type)).Select(x => x.type)));
            Debug.Log("[UDT3] CLEANUP INSPECTOR CHECK PASS | Targets:" + seen.Count + " | SerializedProperties:" + properties + " | C01C02Schedule | NoSceneMutation");
        }
    }
}
#endif
