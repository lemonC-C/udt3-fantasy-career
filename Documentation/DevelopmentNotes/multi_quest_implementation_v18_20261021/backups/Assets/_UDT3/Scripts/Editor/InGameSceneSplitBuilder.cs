#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>One-time, isolated migration of authored presentation objects. Gameplay remains in 04_InGame.</summary>
    public static class InGameSceneSplitBuilder
    {
        public const string EvidenceFolder = "Tools/InGameSceneSplit_20261016";
        private const string HostScenePath = "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity";

        [Serializable] private sealed class GroupRecord
        {
            public string channel, group, scene, beforeHash, afterHash;
            public int controlCount;
        }
        [Serializable] private sealed class MigrationReport
        {
            public string hostScene = HostScenePath;
            public string ownership = "04_InGame owns RunState, saves, runners, input, music and shared transitions.";
            public string[] presentationScenes;
            public GroupRecord[] groups;
            public int beforeControlCount, afterControlCount;
            public bool controlValuesPreserved, noCrossSceneReferences;
        }
        private sealed class MoveRecord
        {
            public SceneUiRenderer original;
            public Transform group;
            public SceneUiControl[] controls;
            public InGameScreenKind kind;
            public GroupRecord record;
        }

        /// <summary>Run in the isolated copy, then review and promote the generated scene files.</summary>
        public static void Build()
        {
            string auditAssets = Path.GetFullPath("D:/CodexData/temp/UDT3-Prologue-20261014/Assets").TrimEnd('/', '\\');
            string currentAssets = Path.GetFullPath(Application.dataPath).TrimEnd('/', '\\');
            if (!string.Equals(currentAssets, auditAssets, StringComparison.OrdinalIgnoreCase) ||
                PlayerSettings.companyName != "UDT3_PrologueAudit" || PlayerSettings.productName != "PrologueSegmentsAudit")
                throw new InvalidOperationException("승인된 격리 검증 프로젝트에서만 씬을 분리합니다. 본편 씬은 직접 재생성하지 않습니다.");
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("씬 분리는 편집 모드에서만 실행합니다.");
            Directory.CreateDirectory(EvidenceFolder);
            Backup(HostScenePath, "04_InGame.before.unity");
            Backup("ProjectSettings/EditorBuildSettings.asset", "EditorBuildSettings.before.asset");

            Scene hostScene = SceneManager.GetSceneByPath(HostScenePath);
            if (!hostScene.isLoaded) hostScene = EditorSceneManager.OpenScene(HostScenePath, OpenSceneMode.Single);
            var lifeView = hostScene.GetRootGameObjects()
                .SelectMany(x => x.GetComponentsInChildren<LifeSceneView>(true)).Single();
            if (lifeView.sceneHost != null || lifeView.GetComponent<InGameSceneHost>() != null)
                throw new InvalidOperationException("이미 분리된 씬입니다. 기존 씬을 덮어쓰지 않습니다.");
            var masters = hostScene.GetRootGameObjects()
                .SelectMany(x => x.GetComponentsInChildren<SceneUiRenderer>(true))
                .Where(x => !x.externalPresentation).ToArray();
            SceneUiRenderer Master(string channel) => masters.Single(x => x.channel == channel);
            var lifeMaster = Master("Life");
            var coreMaster = Master("Core");
            var kinds = (InGameScreenKind[])Enum.GetValues(typeof(InGameScreenKind));
            foreach (var kind in kinds)
            {
                string path = InGameScreenScene.ScenePath(kind);
                if (File.Exists(path)) throw new InvalidOperationException("기존 표시 씬을 덮어쓰지 않습니다: " + path);
            }

            var moves = new List<MoveRecord>();
            foreach (var master in masters)
            {
                foreach (Transform group in master.transform)
                {
                    string key = SceneUiRenderer.GroupKey(group);
                    var controls = group.GetComponentsInChildren<SceneUiControl>(true);
                    moves.Add(new MoveRecord {
                        original = master, group = group, controls = controls,
                        kind = InGameScreenScene.Resolve(master.channel, key),
                        record = new GroupRecord { channel = master.channel, group = key,
                            controlCount = controls.Length, beforeHash = Fingerprint(group, controls) }
                    });
                }
            }
            var allControls = moves.SelectMany(x => x.controls).ToArray();
            if (allControls.Length == 0) throw new InvalidOperationException("이전할 실제 UI 원본이 없습니다.");
            if (allControls.Distinct().Count() != allControls.Length)
                throw new InvalidOperationException("UI 원본이 두 화면 그룹에 중복 포함되어 있습니다.");
            RequireNoCrossSceneReferences(new[] { hostScene });

            var scenes = new Dictionary<InGameScreenKind, Scene>();
            var sceneRoots = new Dictionary<InGameScreenKind, InGameScreenScene>();
            var targets = new Dictionary<string, SceneUiRenderer>();
            foreach (var kind in kinds)
            {
                string path = InGameScreenScene.ScenePath(kind);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                scenes.Add(kind, scene);
                var root = new GameObject(DisplayName(kind));
                SceneManager.MoveGameObjectToScene(root, scene);
                var screen = root.AddComponent<InGameScreenScene>();
                screen.kind = kind;
                sceneRoots.Add(kind, screen);
                string channel = kind == InGameScreenKind.CoreEvents || kind == InGameScreenKind.SeasonEvents ||
                    kind == InGameScreenKind.ReturnEvents ? "Core" : "Life";
                targets.Add(TargetKey(kind, channel), CreateRenderer(root.transform,
                    channel == "Core" ? coreMaster : lifeMaster, channel));
                // Unity requires every additive scene to have a saved path before another
                // untitled additive scene can be created. Save the shell now, then save again
                // after the original presentation objects have been moved into it.
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new IOException("표시 씬 틀 저장 실패: " + path);
            }

            foreach (var move in moves)
            {
                string key = TargetKey(move.kind, move.original.channel);
                if (!targets.TryGetValue(key, out var target))
                {
                    target = CreateRenderer(sceneRoots[move.kind].transform, move.original, move.original.channel);
                    targets.Add(key, target);
                }
                // Move the original objects, retaining their native Graphic/Button links and all local overrides.
                // A scene root is required by MoveGameObjectToScene. Local RectTransform values are restored by
                // parenting with worldPositionStays=false into an equivalent, full-screen Canvas.
                move.group.SetParent(null, false);
                SceneManager.MoveGameObjectToScene(move.group.gameObject, scenes[move.kind]);
                move.group.SetParent(target.transform, false);
                move.record.scene = InGameScreenScene.ScenePath(move.kind);
                move.record.afterHash = Fingerprint(move.group, move.controls);
                if (move.record.beforeHash != move.record.afterHash)
                    throw new InvalidOperationException("UI 직렬화 값이나 배치가 바뀌었습니다: " + move.record.group);
            }

            lifeView.sceneHost = lifeView.gameObject.AddComponent<InGameSceneHost>();
            EditorUtility.SetDirty(lifeView);
            var allScenes = new[] { hostScene }.Concat(scenes.Values).ToArray();
            RequireNoCrossSceneReferences(allScenes);
            int afterCount = allScenes.SelectMany(s => s.GetRootGameObjects())
                .SelectMany(x => x.GetComponentsInChildren<SceneUiControl>(true)).Count();
            if (afterCount != allControls.Length)
                throw new InvalidOperationException("UI 수가 보존되지 않았습니다: " + allControls.Length + " → " + afterCount);
            foreach (var master in masters)
                if (master.transform.childCount != 0)
                    throw new InvalidOperationException("04_InGame UI 브리지에 이전하지 않은 화면이 남아 있습니다.");

            foreach (var pair in scenes)
            {
                EditorSceneManager.MarkSceneDirty(pair.Value);
                if (!EditorSceneManager.SaveScene(pair.Value, InGameScreenScene.ScenePath(pair.Key)))
                    throw new IOException("표시 씬 저장 실패: " + pair.Key);
            }
            EditorSceneManager.MarkSceneDirty(hostScene);
            if (!EditorSceneManager.SaveScene(hostScene, HostScenePath)) throw new IOException("인게임 호스트 씬 저장 실패");
            var buildScenes = EditorBuildSettings.scenes.ToList();
            foreach (var kind in kinds)
            {
                string path = InGameScreenScene.ScenePath(kind);
                if (!buildScenes.Any(x => x.path == path)) buildScenes.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.Refresh();
            SceneManager.SetActiveScene(hostScene);

            var report = new MigrationReport {
                presentationScenes = kinds.Select(InGameScreenScene.ScenePath).ToArray(),
                groups = moves.Select(x => x.record).ToArray(), beforeControlCount = allControls.Length,
                afterControlCount = afterCount, controlValuesPreserved = true, noCrossSceneReferences = true
            };
            File.WriteAllText(Path.Combine(EvidenceFolder, "MIGRATION.json"), JsonUtility.ToJson(report, true), new UTF8Encoding(false));
            Debug.Log("[UDT3] INGAME SCENE SPLIT MIGRATION PASS | Scenes:" + kinds.Length +
                " | Groups:" + moves.Count + " | Controls:" + afterCount +
                " | GeometryAndOverrides:PRESERVED | CrossSceneReferences:NONE | StateOwner:04_InGame");
        }

        private static SceneUiRenderer CreateRenderer(Transform parent, SceneUiRenderer original, string channel)
        {
            if (original.canvas == null) throw new InvalidOperationException("원본 Canvas 연결이 없습니다: " + channel);
            var root = new GameObject(channel + " UI · 이 씬에서 편집", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(SceneUiRenderer));
            SceneManager.MoveGameObjectToScene(root, parent.gameObject.scene);
            root.transform.SetParent(parent, false);
            var canvas = root.GetComponent<Canvas>();
            EditorUtility.CopySerialized(original.canvas, canvas);
            canvas.worldCamera = null;
            var scaler = original.canvas.GetComponent<CanvasScaler>();
            if (scaler != null) EditorUtility.CopySerialized(scaler, root.GetComponent<CanvasScaler>());
            var raycaster = original.canvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null) EditorUtility.CopySerialized(raycaster, root.GetComponent<GraphicRaycaster>());
            var fromRect = original.transform as RectTransform;
            var toRect = root.GetComponent<RectTransform>();
            if (fromRect != null)
            {
                toRect.anchorMin = fromRect.anchorMin; toRect.anchorMax = fromRect.anchorMax;
                toRect.pivot = fromRect.pivot; toRect.sizeDelta = fromRect.sizeDelta;
                toRect.anchoredPosition3D = fromRect.anchoredPosition3D;
                toRect.localRotation = fromRect.localRotation; toRect.localScale = fromRect.localScale;
            }
            var renderer = root.GetComponent<SceneUiRenderer>();
            renderer.channel = channel; renderer.canvas = canvas; renderer.externalPresentation = true;
            renderer.roundedSprite = original.roundedSprite; renderer.fallbackFont = original.fallbackFont;
            return renderer;
        }

        private static string TargetKey(InGameScreenKind kind, string channel) => kind + "/" + channel;
        private static void Backup(string path, string name)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("백업 원본 없음", path);
            string backup = Path.Combine(EvidenceFolder, name);
            if (!File.Exists(backup)) File.Copy(path, backup);
        }
        private static string Fingerprint(Transform root, SceneUiControl[] controls)
        {
            var content = new StringBuilder();
            foreach (var node in controls.OrderBy(x => x.key, StringComparer.Ordinal))
            {
                content.Append(node.key).Append('\n').Append(EditorJsonUtility.ToJson(node)).Append('\n');
                var rect = node.transform as RectTransform;
                if (rect != null) content.Append(RectValues(rect)).Append('\n');
            }
            if (root is RectTransform rootRect) content.Append("GROUP ").Append(RectValues(rootRect));
            using (var hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(content.ToString()))).Replace("-", "");
        }
        private static string RectValues(RectTransform rect) => JsonUtility.ToJson(new RectRecord(rect));
        [Serializable] private sealed class RectRecord
        {
            public Vector2 min, max, pivot, size;
            public Vector3 position, scale;
            public Quaternion rotation;
            public RectRecord(RectTransform r) { min = r.anchorMin; max = r.anchorMax; pivot = r.pivot;
                size = r.sizeDelta; position = r.anchoredPosition3D; scale = r.localScale; rotation = r.localRotation; }
        }
        private static void RequireNoCrossSceneReferences(IEnumerable<Scene> scenes)
        {
            foreach (var scene in scenes)
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var component in root.GetComponentsInChildren<Component>(true))
                    {
                        if (component == null) throw new InvalidOperationException("Missing Script: " + root.name);
                        var serialized = new SerializedObject(component);
                        var property = serialized.GetIterator();
                        while (property.Next(true))
                        {
                            if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                            var value = property.objectReferenceValue;
                            GameObject target = value is GameObject go ? go : value is Component other ? other.gameObject : null;
                            if (target == null || !target.scene.IsValid() || target.scene == scene) continue;
                            throw new InvalidOperationException("씬 간 직렬화 참조를 확인하세요: " + scene.path + " / " +
                                component.name + "." + property.propertyPath + " → " + target.scene.path + " / " + target.name);
                        }
                    }
        }
        private static string DisplayName(InGameScreenKind kind)
        {
            switch (kind)
            {
                case InGameScreenKind.Home: return "10 홈 · 달력과 생활 메뉴";
                case InGameScreenKind.Visit: return "11 방문 · 월드맵과 NPC 대화";
                case InGameScreenKind.Results: return "12 활동 결과";
                case InGameScreenKind.CoreEvents: return "13 코어이벤트 · 공통 사건 표시";
                case InGameScreenKind.Combat: return "14 전투 · 카드와 전투 종료";
                case InGameScreenKind.Exploration: return "15 탐방";
                case InGameScreenKind.Quests: return "16 의뢰·공동작업";
                case InGameScreenKind.SeasonEvents: return "17 계절이벤트 · 콘텐츠 연결 대기";
                case InGameScreenKind.ReturnEvents: return "18 귀환이벤트 · 콘텐츠 연결 대기";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
    }
}
#endif
