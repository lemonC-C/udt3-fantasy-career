#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Applies only verified hierarchy cleanup to an isolated QA project.</summary>
    public static class MainSceneCleanupAudit
    {
        private const string MainAssets = "D:/unity/project/UDT3/UDT3/Assets";
        private const string ReportFolder = "Tools/ProjectCleanup_20261010";
        private static readonly string[] SceneNames =
            { "00_Boot", "01_Title", "02_CharacterCreation", "03_Prologue", "04_InGame" };
        private static readonly HashSet<string> ObsoleteOverlayKeys = new HashSet<string>
        {
            "Activity Cards · WORK/BlackOverlay/Image/0",
            "Life · Results/BlackOverlay/Image/0",
            "Visit Dialogue/BlackOverlay/Image/1",
            "Visit Dialogue/BlackOverlay/Image/2",
            "Visit Shop/BlackOverlay/Image/1"
        };

        [Serializable] private sealed class CleanupReport
        {
            public string status, utc, project, error;
            public int removedObjects, removedComponents, explicitlyRemovedComponents, renamedGroups, renamedMusicSettings;
            public List<SceneReport> scenes = new List<SceneReport>();
        }
        [Serializable] private sealed class SceneReport
        {
            public string path;
            public int objectsBefore, objectsAfter, componentsBefore, componentsAfter;
            public int removedObjects, removedComponents, explicitlyRemovedComponents, renamedGroups, renamedMusicSettings;
            public int missingScripts, brokenObjectReferences, controllers, cameras, eventSystems;
            public int sceneControlsBefore, sceneControlsAfter, unchangedSurvivingControls;
            public List<string> removed = new List<string>();
            public List<string> renamed = new List<string>();
        }

        private sealed class RectSnapshot
        {
            public RectTransform target;
            public string key, group, path;
            public Vector2 position, size, anchorMin, anchorMax, pivot, positionOffset, sizeOffset;
            public Vector3 scale;
            public Quaternion rotation;
            public SceneUiControl control;
        }

        public static void Execute()
        {
            Require(Application.isBatchMode, "씬 정리는 별도 batchmode 검수 프로젝트에서만 실행합니다.");
            Require(!string.Equals(Normalize(Application.dataPath), MainAssets, StringComparison.OrdinalIgnoreCase),
                "사용자의 본 Unity 프로젝트 씬을 직접 수정할 수 없습니다.");
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "PlayMode에서 씬 정리를 실행할 수 없습니다.");
            Directory.CreateDirectory(ReportFolder);
            var report = new CleanupReport { status = "RUNNING", utc = DateTime.UtcNow.ToString("O"), project = Normalize(Application.dataPath) };
            try
            {
                BackupScenes();
                foreach (string name in SceneNames)
                {
                    string path = FlowSceneController.Folder + name + ".unity";
                    Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    var record = new SceneReport { path = path };
                    report.scenes.Add(record);
                    record.objectsBefore = Objects(scene).Count;
                    record.componentsBefore = Components(scene).Count;
                    List<RectSnapshot> layout = SnapshotRects(scene);
                    record.sceneControlsBefore = layout.Count(x => x.control != null);
                    ValidateScene(scene, record);
                    if (name == "04_InGame") AssertResultPositions(scene);

                    if (name == "01_Title") RemoveOldTitle(scene, record);
                    if (name == "02_CharacterCreation") RemoveCreationCover(scene, record);
                    if (name == "04_InGame") RemoveOldOverlays(scene, record);
                    RemoveRedundantButtonInstallers(scene, record);
                    RenameScreenGroups(scene, record);
                    RenameMusicSetting(scene, record);

                    AssertPreservedRects(layout, record);
                    if (name == "04_InGame") AssertResultPositions(scene);
                    ValidateScene(scene, record);
                    record.objectsAfter = Objects(scene).Count;
                    record.componentsAfter = Components(scene).Count;
                    record.removedObjects = record.objectsBefore - record.objectsAfter;
                    record.removedComponents = record.componentsBefore - record.componentsAfter;
                    record.sceneControlsAfter = Components<SceneUiControl>(scene).Count;
                    Require(record.sceneControlsAfter == record.unchangedSurvivingControls,
                        path + " surviving control count changed.");
                    EditorSceneManager.MarkSceneDirty(scene);
                    Require(EditorSceneManager.SaveScene(scene), path + " could not be saved.");
                    report.removedObjects += record.removedObjects;
                    report.removedComponents += record.removedComponents;
                    report.explicitlyRemovedComponents += record.explicitlyRemovedComponents;
                    report.renamedGroups += record.renamedGroups;
                    report.renamedMusicSettings += record.renamedMusicSettings;
                    WriteReport(report);
                }
                report.status = "PASS";
                WriteReport(report);
                Debug.Log("[UDT3] MAIN_SCENE_CLEANUP PASS | Scenes:5 | RemovedObjects:" + report.removedObjects +
                    " | RemovedComponents:" + report.removedComponents + " | RenamedGroups:" + report.renamedGroups);
            }
            catch (Exception error)
            {
                report.status = "FAIL";
                report.error = error.ToString();
                WriteReport(report);
                Debug.LogException(error);
                throw;
            }
        }

        private static void BackupScenes()
        {
            string folder = ReportFolder + "/BeforeScenes";
            Directory.CreateDirectory(folder);
            foreach (string name in SceneNames)
            {
                string source = FlowSceneController.Folder + name + ".unity";
                string destination = folder + "/" + name + ".unity";
                Require(File.Exists(source), "Missing input scene: " + source);
                // Keep the first source snapshot when this audit is repeated.
                if (!File.Exists(destination)) File.Copy(source, destination);
            }
        }

        private static void RemoveOldTitle(Scene scene, SceneReport record)
        {
            string[] obsolete = { "Subtitle", "Game Title", "Title Logo · 순차 등장" };
            GameObject panel = Objects(scene).Single(x => x.name == "02_Title · 타이틀");
            foreach (string name in obsolete)
            {
                Transform target = panel.transform.Find(name);
                if (target == null) continue;
                Require(!target.gameObject.activeSelf, "Obsolete title unexpectedly active: " + name);
                record.removed.Add("GameObject subtree: " + Hierarchy(target));
                UnityEngine.Object.DestroyImmediate(target.gameObject);
            }
        }

        private static void RemoveCreationCover(Scene scene, SceneReport record)
        {
            GameObject panel = Objects(scene).Single(x => x.name == "03_CharacterCreation · 이름과 생일");
            Image image = panel.GetComponent<Image>();
            if (image != null)
            {
                Require(!image.enabled && image.sprite == null, "Creation Image is no longer the disabled plain cover.");
                record.removed.Add("Component: " + Hierarchy(panel.transform) + " / disabled Image");
                UnityEngine.Object.DestroyImmediate(image);
                record.explicitlyRemovedComponents++;
            }
            CanvasRenderer renderer = panel.GetComponent<CanvasRenderer>();
            if (renderer != null && panel.GetComponent<Graphic>() == null)
            {
                record.removed.Add("Component: " + Hierarchy(panel.transform) + " / unused CanvasRenderer");
                UnityEngine.Object.DestroyImmediate(renderer);
                record.explicitlyRemovedComponents++;
            }
        }

        private static void RemoveOldOverlays(Scene scene, SceneReport record)
        {
            foreach (SceneUiControl control in Components<SceneUiControl>(scene).ToArray())
            {
                if (!ObsoleteOverlayKeys.Contains(control.key)) continue;
                record.removed.Add("Obsolete transition UI: " + control.key);
                UnityEngine.Object.DestroyImmediate(control.gameObject);
            }
        }

        private static void RemoveRedundantButtonInstallers(Scene scene, SceneReport record)
        {
            foreach (Button button in Components<Button>(scene))
            {
                bool dismissSurface = button.gameObject.name == "Outside · 바깥 터치로 닫기";
                Require(dismissSurface || button.GetComponent<FlowButtonPressFeedback>() != null,
                    "Button is missing its authored press feedback: " + Hierarchy(button.transform));
            }
            foreach (FlowButtonFeedbackInstaller installer in Components<FlowButtonFeedbackInstaller>(scene).ToArray())
            {
                record.removed.Add("Component: " + Hierarchy(installer.transform) + " / redundant FlowButtonFeedbackInstaller");
                UnityEngine.Object.DestroyImmediate(installer);
                record.explicitlyRemovedComponents++;
            }
        }

        private static void RenameScreenGroups(Scene scene, SceneReport record)
        {
            foreach (SceneUiRenderer renderer in Components<SceneUiRenderer>(scene))
            {
                foreach (Transform group in renderer.transform)
                {
                    string key = SceneUiRenderer.GroupKey(group);
                    string display = SceneUiRenderer.GroupDisplayName(key);
                    if (group.name == display) continue;
                    record.renamed.Add(group.name + " → " + display + " (binding: " + key + ")");
                    group.name = display;
                    record.renamedGroups++;
                }
            }
        }

        private static void RenameMusicSetting(Scene scene, SceneReport record)
        {
            foreach (FlowTransitionSettings setting in Components<FlowTransitionSettings>(scene))
            {
                string name = setting.gameObject.name;
                if (name != "Transition · 화면 전환" && name != "Transition · 화면과 BGM 전환") continue;
                // Runtime references use GetComponentInChildren; no Transform.Find dependency exists.
                record.renamed.Add(name + " → Music · 음악 시작");
                setting.gameObject.name = "Music · 음악 시작";
                record.renamedMusicSettings++;
            }
        }

        private static List<RectSnapshot> SnapshotRects(Scene scene)
        {
            var result = new List<RectSnapshot>();
            foreach (RectTransform rect in Components<RectTransform>(scene))
            {
                SceneUiControl control = rect.GetComponent<SceneUiControl>();
                result.Add(new RectSnapshot
                {
                    target = rect, path = Hierarchy(rect), position = rect.anchoredPosition, size = rect.sizeDelta,
                    anchorMin = rect.anchorMin, anchorMax = rect.anchorMax, pivot = rect.pivot,
                    scale = rect.localScale, rotation = rect.localRotation, control = control,
                    key = control != null ? control.key : null, group = control != null ? control.group : null,
                    positionOffset = control != null ? control.positionOffset : Vector2.zero,
                    sizeOffset = control != null ? control.sizeOffset : Vector2.zero
                });
            }
            return result;
        }

        private static void AssertPreservedRects(List<RectSnapshot> snapshots, SceneReport record)
        {
            foreach (RectSnapshot before in snapshots)
            {
                RectTransform rect = before.target;
                if (rect == null) continue;
                Require(rect.anchoredPosition.Equals(before.position) && rect.sizeDelta.Equals(before.size) &&
                    rect.anchorMin.Equals(before.anchorMin) && rect.anchorMax.Equals(before.anchorMax) && rect.pivot.Equals(before.pivot) &&
                    rect.localScale.Equals(before.scale) && rect.localRotation.Equals(before.rotation),
                    "Authored RectTransform changed during cleanup: " + before.path);
                if (before.control == null) continue;
                Require(before.control.key == before.key && before.control.group == before.group &&
                    before.control.positionOffset.Equals(before.positionOffset) && before.control.sizeOffset.Equals(before.sizeOffset),
                    "Authored SceneUiControl binding/offset changed: " + before.key);
                record.unchangedSurvivingControls++;
            }
        }

        private static void AssertResultPositions(Scene scene)
        {
            AssertY(scene, "Life · Results/DrawActivityScene/Panel/1", -278.5714f);
            AssertY(scene, "Life · Results/ResultLabel/Label/0", -612f);
            AssertY(scene, "Life · Results/DrawActivityScene/Label/1", -734f);
        }

        private static void AssertY(Scene scene, string key, float expected)
        {
            SceneUiControl control = Components<SceneUiControl>(scene).Single(x => x.key == key);
            float actual = control.GetComponent<RectTransform>().anchoredPosition.y;
            Require(Mathf.Abs(actual - expected) <= .001f, "Approved result position changed: " + key + " Y=" + actual);
        }

        private static void ValidateScene(Scene scene, SceneReport record)
        {
            record.missingScripts = 0;
            record.brokenObjectReferences = 0;
            foreach (GameObject target in Objects(scene))
            {
                record.missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(target);
                ValidateReferences(target, record);
                foreach (Component component in target.GetComponents<Component>())
                    if (component != null) ValidateReferences(component, record);
            }
            record.controllers = Components<FlowSceneController>(scene).Count;
            record.cameras = Components<Camera>(scene).Count;
            record.eventSystems = Components<UnityEngine.EventSystems.EventSystem>(scene).Count;
            Require(record.missingScripts == 0 && record.brokenObjectReferences == 0,
                scene.path + " has missing scripts or broken serialized references.");
            Require(record.controllers == 1 && record.cameras == 1 && record.eventSystems == 1,
                scene.path + " must have one Flow controller, Camera, and EventSystem.");
        }

        private static void ValidateReferences(UnityEngine.Object target, SceneReport record)
        {
            using (var data = new SerializedObject(target))
            {
                SerializedProperty property = data.GetIterator();
                while (property.Next(true))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference ||
                        property.objectReferenceValue != null || property.objectReferenceEntityIdValue.Equals(EntityId.None)) continue;
                    record.brokenObjectReferences++;
                    Debug.LogError("[UDT3] Broken reference: " + target.name + " / " + property.propertyPath);
                }
            }
        }

        private static List<GameObject> Objects(Scene scene) => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).Select(x => x.gameObject).ToList();
        private static List<Component> Components(Scene scene) => Objects(scene)
            .SelectMany(x => x.GetComponents<Component>()).Where(x => x != null).ToList();
        private static List<T> Components<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToList();
        private static string Hierarchy(Transform target) => target.parent == null ? target.name : Hierarchy(target.parent) + "/" + target.name;
        private static string Normalize(string path) => path.Replace('\\', '/').TrimEnd('/');
        private static void Require(bool condition, string failure) { if (!condition) throw new InvalidOperationException(failure); }
        private static void WriteReport(CleanupReport report) => File.WriteAllText(ReportFolder + "/scene-cleanup-report.json", JsonUtility.ToJson(report, true));
    }
}
#endif
