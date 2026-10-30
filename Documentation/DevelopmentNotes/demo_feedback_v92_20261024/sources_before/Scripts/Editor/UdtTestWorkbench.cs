#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [Serializable] public sealed class WorkbenchTest
    {
        public string title, menu, scene, category, scope, save, source;
    }
    [Serializable] public sealed class WorkbenchEvidence
    {
        public string path, family, extension;
        public long bytes;
    }
    [Serializable] public sealed class WorkbenchInventory
    {
        public int schemaVersion, sceneCount;
        public string reviewedDate;
        public WorkbenchTest[] entries;
        public WorkbenchEvidence[] evidence;
    }
    [Serializable] public sealed class WorkbenchNote
    {
        public string target, text, updated;
        public int status;
    }
    [Serializable] public sealed class WorkbenchNotes
    {
        public List<WorkbenchNote> entries = new List<WorkbenchNote>();
    }

    /// <summary>Authoring UI only. Play commands retain their original dedicated save contracts.</summary>
    public sealed class UdtTestWorkbench : EditorWindow
    {
        public const string Folder = "Tools/TestWorkbench_20261007";
        public const string InventoryPath = Folder + "/inventory.json";
        private readonly string[] tabs = { "테스트 실행", "데이터 편집", "검증 자료", "체감 메모" };
        private WorkbenchInventory inventory;
        private WorkbenchNotes notes;
        private Vector2 leftScroll, rightScroll;
        [SerializeField] private int tab, selectedTest, dataGroup, coreSection, selectedNode, testStat = 10;
        [SerializeField] private string search = "", evidencePath = "", selectedAssetPath = "";
        private UnityEditor.Editor assetEditor;
        private SerializedObject serializedAsset;
        private string[] assetPaths = Array.Empty<string>();
        private UnityEngine.Object target;
        private string validation = "", notice = "", evidenceText = "";
        private Texture2D evidenceTexture;
        private bool noteDirty;
        private int evidencePage;
        private GUIStyle wrappedText;
        internal int RepaintCount { get; private set; }
        internal void PrepareAuditView(int index)
        {
            tab = index; search = ""; leftScroll = rightScroll = Vector2.zero;
            if (index == 1) { dataGroup = 0; coreSection = 1; RefreshAssetList(); BindAsset("Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset"); }
            if (index == 2) LoadEvidence("Tools/W5W6Production_20261007/evidence/final-full18-play-report.json");
            Repaint();
        }

        [MenuItem("UDT3/테스트 작업실", priority = 0)]
        public static void Open()
        {
            var window = GetWindow<UdtTestWorkbench>("UDT3 테스트 작업실");
            window.minSize = new Vector2(820, 540);
            window.leftScroll = window.rightScroll = Vector2.zero;
            window.Show();
        }

        [InitializeOnLoadMethod]
        private static void OpenRequestedWorkbench()
        {
            string request = Folder + "/open-workbench.request";
            if (Application.isBatchMode || !File.Exists(request)) return;
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(request)) return;
                File.Delete(request);
                Open();
                Debug.Log("[UDT3] 테스트 작업실 열기 완료");
            };
        }

        private void OnEnable()
        {
            Reload();
            EditorApplication.playModeStateChanged += PlayChanged;
            Undo.undoRedoPerformed += Repaint;
        }
        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= PlayChanged;
            Undo.undoRedoPerformed -= Repaint;
            SaveNotes();
            ReleaseEditor();
            ReleasePreview();
        }
        private void PlayChanged(PlayModeStateChange _) => Repaint();
        private void Reload()
        {
            try
            {
                inventory = File.Exists(InventoryPath) ? JsonUtility.FromJson<WorkbenchInventory>(File.ReadAllText(InventoryPath)) : null;
                if (notes == null)
                    notes = File.Exists(Folder + "/review-notes.json")
                        ? JsonUtility.FromJson<WorkbenchNotes>(File.ReadAllText(Folder + "/review-notes.json")) : new WorkbenchNotes();
                if (notes == null) notes = new WorkbenchNotes();
                if (notes.entries == null) notes.entries = new List<WorkbenchNote>();
                RefreshAssetList();
            }
            catch (Exception e) { notice = e.Message; }
        }

        private void OnGUI()
        {
            if (Event.current.type == EventType.Repaint) RepaintCount++;
            if (wrappedText == null) wrappedText = new GUIStyle(EditorStyles.textArea) { wordWrap = true };
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("UDT3 · 테스트와 수정", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                GUILayout.Label(EditorApplication.isPlaying ? "PLAY · 데이터 읽기 전용" : "EDIT · Undo 지원");
                if (GUILayout.Button("새로 읽기", EditorStyles.toolbarButton)) Reload();
            }
            if (inventory == null)
            {
                EditorGUILayout.HelpBox("테스트 목록이 없습니다. Tools/TestWorkbench_20261007/build_inventory.py를 실행하세요.", MessageType.Error);
                return;
            }
            int nextTab = GUILayout.Toolbar(tab, tabs);
            if (nextTab != tab) { tab = nextTab; search = ""; leftScroll = rightScroll = Vector2.zero; }
            using (new EditorGUILayout.HorizontalScope())
            {
                string nextSearch = EditorGUILayout.TextField("검색", search);
                if (nextSearch != search) { search = nextSearch; evidencePage = 0; leftScroll = Vector2.zero; }
                if (GUILayout.Button("분석 전문", GUILayout.Width(85))) OpenFile(Folder + "/ANALYSIS.txt");
            }
            if (!string.IsNullOrEmpty(notice)) EditorGUILayout.HelpBox(notice, MessageType.Info);
            switch (tab)
            {
                case 0: DrawTests(); break;
                case 1: DrawAssets(); break;
                case 2: DrawEvidence(); break;
                case 3: DrawNotes(); break;
            }
        }
        private static bool Editable => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
        private bool Matches(string value) => string.IsNullOrEmpty(search) || (value ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

        private void DrawTests()
        {
            var entries = inventory.entries ?? Array.Empty<WorkbenchTest>();
            if (entries.Length == 0) return;
            selectedTest = Mathf.Clamp(selectedTest, 0, entries.Length - 1);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Min(330, position.width * .38f))))
                {
                    leftScroll = EditorGUILayout.BeginScrollView(leftScroll);
                    string lastCategory = null;
                    for (int i = 0; i < entries.Length; i++)
                    {
                        var item = entries[i];
                        if (!Matches(item.title + item.category + item.scope)) continue;
                        if (lastCategory != item.category) { GUILayout.Space(8); GUILayout.Label(item.category, EditorStyles.boldLabel); lastCategory = item.category; }
                        var style = new GUIStyle(EditorStyles.miniButton) { wordWrap = true, alignment = TextAnchor.MiddleLeft };
                        if (GUILayout.Toggle(selectedTest == i, item.title, style, GUILayout.MinHeight(35)) && selectedTest != i)
                        { selectedTest = i; rightScroll = Vector2.zero; }
                    }
                    EditorGUILayout.EndScrollView();
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
                    var entry = entries[selectedTest];
                    GUILayout.Label(entry.title, EditorStyles.boldLabel);
                    EditorGUILayout.HelpBox(entry.scope, MessageType.Info);
                    EditorGUILayout.LabelField("저장 범위", entry.save, EditorStyles.wordWrappedLabel);
                    EditorGUILayout.LabelField("실행 메뉴", entry.menu, EditorStyles.wordWrappedLabel);
                    EditorGUILayout.LabelField("씬", entry.scene == "" ? "실행 시 동적 생성" : entry.scene, EditorStyles.wordWrappedLabel);
                    using (new EditorGUI.DisabledScope(!Editable))
                    {
                        if (GUILayout.Button("이 테스트 Play 실행", GUILayout.Height(34)))
                            notice = EditorApplication.ExecuteMenuItem(entry.menu) ? "" : "실행 메뉴를 찾지 못했습니다: " + entry.menu;
                        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(entry.scene)))
                            if (GUILayout.Button("씬 열기 · Hierarchy/Inspector에서 편집")) OpenScene(entry.scene);
                    }
                    if (EditorApplication.isPlaying && GUILayout.Button("Play 종료 → 수정으로 돌아가기")) EditorApplication.ExitPlaymode();
                    if (GUILayout.Button("실행 코드 열기")) AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<MonoScript>(entry.source));
                    if (!string.IsNullOrEmpty(entry.scene) && AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.scene) != null)
                    {
                        GUILayout.Space(12);
                        GUILayout.Label("이 씬이 참조하는 편집 데이터", EditorStyles.boldLabel);
                        foreach (string path in AssetDatabase.GetDependencies(entry.scene, true).Where(p => p.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) && p.StartsWith("Assets/_UDT3/", StringComparison.Ordinal)))
                            if (GUILayout.Button(Path.GetFileNameWithoutExtension(path), EditorStyles.miniButton)) SelectData(path);
                    }
                    GUILayout.Space(12);
                    EditorGUILayout.HelpBox("순서: 데이터/씬 수정 → 저장 → Play → Stop → 체감 메모. 고정 Packet 메뉴와 실제 Asset 테스트를 구분합니다.", MessageType.None);
                    if (GUILayout.Button("이 테스트의 체감 메모 쓰기")) { EditorPrefs.SetString("UDT3.Workbench.NoteTarget", entry.menu); tab = 3; search = ""; }
                    EditorGUILayout.EndScrollView();
                }
            }
        }

        private void RefreshAssetList()
        {
            string folder = dataGroup == 0 ? "Assets/_UDT3/Data/CoreEvents" : dataGroup == 1 ? "Assets/_UDT3/Data/System" : "Assets/_UDT3";
            assetPaths = AssetDatabase.FindAssets("t:ScriptableObject", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => dataGroup != 0 || System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p), "^C[0-9]{2}_Phase7\\.asset$"))
                .Distinct().OrderBy(p => p, StringComparer.Ordinal).ToArray();
            if (!string.IsNullOrEmpty(selectedAssetPath)) BindAsset(selectedAssetPath);
        }
        private void SelectData(string path)
        {
            tab = 1; search = ""; dataGroup = path.Contains("/CoreEvents/C") ? 0 : 2;
            selectedAssetPath = path; RefreshAssetList(); BindAsset(path);
        }
        private void BindAsset(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            if (target == asset && assetEditor != null) return;
            ReleaseEditor(); target = asset; selectedAssetPath = path; selectedNode = 0; validation = "";
            if (target != null) { assetEditor = UnityEditor.Editor.CreateEditor(target); serializedAsset = new SerializedObject(target); }
        }
        private void ReleaseEditor()
        {
            if (assetEditor != null) DestroyImmediate(assetEditor);
            assetEditor = null; serializedAsset = null; target = null;
        }
        private void DrawAssets()
        {
            int group = GUILayout.Toolbar(dataGroup, new[] { "C01~C18", "생활·달력·자원", "모든 제작 자산" });
            if (group != dataGroup) { dataGroup = group; leftScroll = Vector2.zero; RefreshAssetList(); }
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Min(260, position.width * .3f))))
                {
                    leftScroll = EditorGUILayout.BeginScrollView(leftScroll);
                    foreach (var path in assetPaths)
                    {
                        if (!Matches(path)) continue;
                        if (GUILayout.Toggle(selectedAssetPath == path, Path.GetFileNameWithoutExtension(path), EditorStyles.miniButton, GUILayout.Height(26)) && selectedAssetPath != path)
                        { BindAsset(path); rightScroll = Vector2.zero; }
                    }
                    EditorGUILayout.EndScrollView();
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    if (target == null) { EditorGUILayout.HelpBox("왼쪽 자산을 선택하세요. 실제 프로젝트 데이터가 표시됩니다.", MessageType.None); return; }
                    GUILayout.Label(target.name + (EditorUtility.IsDirty(target) ? " *" : ""), EditorStyles.boldLabel);
                    EditorGUILayout.SelectableLabel(selectedAssetPath, GUILayout.Height(18));
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Inspector에서 보기")) { Selection.activeObject = target; EditorGUIUtility.PingObject(target); }
                        if (GUILayout.Button("메모")) { EditorPrefs.SetString("UDT3.Workbench.NoteTarget", selectedAssetPath); tab = 3; search = ""; }
                        using (new EditorGUI.DisabledScope(!Editable))
                        {
                            if (GUILayout.Button("선택 자산 저장")) { AssetDatabase.SaveAssetIfDirty(target); notice = "선택 자산 저장: " + target.name; }
                            if (GUILayout.Button("현재 구조 검사")) validation = ValidateTarget(target);
                        }
                    }
                    if (target is CoreEventDefinition core)
                    {
                        GUILayout.Label($"{core.EventId.Value} · 노드 {core.Nodes.Count} · 방법 {core.StyleChoiceSets.Count} · 능력조건 {core.StatGates.Count}");
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            testStat = EditorGUILayout.IntSlider("검수 시작 능력", testStat, 10, 100);
                            using (new EditorGUI.DisabledScope(!Editable))
                            {
                                if (GUILayout.Button("선택 Core 새 테스트", GUILayout.Width(150))) UdtWorkbenchCorePlay.Start(core, false, testStat);
                                if (GUILayout.Button("이어하기", GUILayout.Width(75))) UdtWorkbenchCorePlay.Start(core, true, testStat);
                            }
                        }
                        EditorGUILayout.HelpBox("이 버튼은 현재 편집 자산을 읽고 전용 Technical/TestWorkbench 슬롯으로 실행합니다. 시작 능력은 새 검수에만 적용됩니다. 이어하기는 저장된 능력/진행을 유지합니다.", MessageType.None);
                        coreSection = GUILayout.Toolbar(coreSection, new[] { "전체 Inspector", "진행 노드", "책임", "방법", "능력 조건", "결과 처리" });
                    }
                    if (!string.IsNullOrEmpty(validation)) EditorGUILayout.HelpBox(validation, validation.StartsWith("PASS") ? MessageType.Info : MessageType.Error);
                    rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
                    using (new EditorGUI.DisabledScope(!Editable))
                    {
                        if (target is CoreEventDefinition && coreSection > 0) DrawCoreSection();
                        else assetEditor.OnInspectorGUI();
                    }
                    EditorGUILayout.EndScrollView();
                }
            }
        }
        private void DrawCoreSection()
        {
            serializedAsset.Update();
            string[] fields = { "", "nodes", "responsibilityChoiceSets", "styleChoiceSets", "statGates", "resultOperations" };
            var property = serializedAsset.FindProperty(fields[coreSection]);
            if (property == null) return;
            if (coreSection == 1 && property.arraySize > 0)
            {
                string[] names = new string[property.arraySize];
                for (int i = 0; i < names.Length; i++)
                {
                    var node = property.GetArrayElementAtIndex(i);
                    names[i] = node.FindPropertyRelative("nodeId").FindPropertyRelative("value").stringValue + " · " + node.FindPropertyRelative("nodeType").FindPropertyRelative("value").stringValue;
                }
                selectedNode = Mathf.Clamp(selectedNode, 0, names.Length - 1);
                selectedNode = EditorGUILayout.Popup("진행 노드", selectedNode, names);
                var selected = property.GetArrayElementAtIndex(selectedNode);
                selected.isExpanded = true;
                EditorGUILayout.PropertyField(selected, new GUIContent("노드와 연결 편집"), true);
                string next = selected.FindPropertyRelative("nextNodeId").FindPropertyRelative("value").stringValue;
                if (!string.IsNullOrEmpty(next) && GUILayout.Button("다음 노드로 이동: " + next))
                    for (int i = 0; i < names.Length; i++)
                        if (property.GetArrayElementAtIndex(i).FindPropertyRelative("nodeId").FindPropertyRelative("value").stringValue == next) { selectedNode = i; break; }
            }
            else { property.isExpanded = true; EditorGUILayout.PropertyField(property, true); }
            serializedAsset.ApplyModifiedProperties();
        }
        public static string ValidateTarget(UnityEngine.Object asset)
        {
            try
            {
                if (asset is ActivityPlanCatalog activities) activities.Validate();
                else if (asset is LifeCoreScheduleDefinition schedule) schedule.Validate(CurrentCalendar());
                else if (asset is LifeResourceDefinition resources) resources.Validate(AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset"));
                else if (asset is CoreEventDefinition core)
                {
                    var temporary = CreateInstance<LifeCoreScheduleDefinition>();
                    try
                    {
                        var so = new SerializedObject(temporary);
                        var entries = so.FindProperty("entries"); entries.arraySize = 1;
                        var entry = entries.GetArrayElementAtIndex(0);
                        entry.FindPropertyRelative("coreEvent").objectReferenceValue = core;
                        entry.FindPropertyRelative("year").intValue = 1;
                        entry.FindPropertyRelative("month").intValue = 3;
                        entry.FindPropertyRelative("half").intValue = 1;
                        entry.FindPropertyRelative("windowId").FindPropertyRelative("value").stringValue = "WORKBENCH_STRUCTURE_ONLY";
                        so.ApplyModifiedPropertiesWithoutUndo(); temporary.Validate(CurrentCalendar());
                    }
                    finally { DestroyImmediate(temporary); }
                }
                else return "이 자산은 Inspector에서 편집합니다. 연결 전체의 검증은 해당 전용 테스트를 실행하세요.";
                return "PASS · 현재 데이터 구조 검사. 정본 해시·전체 Play·저장 회귀 검수와 별도입니다.";
            }
            catch (Exception e) { return "FAIL · " + e.Message; }
        }
        private static LifeCalendar CurrentCalendar()
        {
            var data = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            return data.CreateCalendar();
        }
        private void DrawEvidence()
        {
            var files = (inventory.evidence ?? Array.Empty<WorkbenchEvidence>()).Where(e => Matches(e.path)).ToArray();
            int pages = Mathf.Max(1, (files.Length + 59) / 60);
            evidencePage = Mathf.Clamp(evidencePage, 0, pages - 1);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Min(370, position.width * .42f))))
                {
                    GUILayout.Label("기존 기록 · " + inventory.evidence.Length + "개", EditorStyles.boldLabel);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("이전") && evidencePage > 0) { evidencePage--; leftScroll = Vector2.zero; }
                        GUILayout.Label($"{evidencePage + 1}/{pages} · 검색 {files.Length}");
                        if (GUILayout.Button("다음") && evidencePage + 1 < pages) { evidencePage++; leftScroll = Vector2.zero; }
                    }
                    leftScroll = EditorGUILayout.BeginScrollView(leftScroll);
                    foreach (var evidence in files.Skip(evidencePage * 60).Take(60))
                    {
                        if (GUILayout.Button(evidence.path.Substring("Tools/".Length), new GUIStyle(EditorStyles.miniButton) { wordWrap = true, alignment = TextAnchor.MiddleLeft }, GUILayout.MinHeight(26))) LoadEvidence(evidence.path);
                    }
                    EditorGUILayout.EndScrollView();
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    if (evidencePath == "") { EditorGUILayout.HelpBox("파일을 선택해 로그·보고·화면을 확인하세요. 기록에 PASS가 있어도 이번 실행 결과는 아닙니다. 검색 예: W5W6 / Combat / Stage1 / final-full18", MessageType.None); return; }
                    EditorGUILayout.SelectableLabel(evidencePath, EditorStyles.wordWrappedLabel, GUILayout.Height(40));
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("파일 열기")) OpenFile(evidencePath);
                        if (GUILayout.Button("폴더 보기")) EditorUtility.RevealInFinder(Path.GetFullPath(evidencePath));
                        if (GUILayout.Button("다시 읽기")) LoadEvidence(evidencePath);
                    }
                    rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
                    if (evidenceTexture != null)
                    {
                        float width = Mathf.Max(100, position.width * .52f);
                        GUILayout.Label(evidenceTexture, GUILayout.Width(width), GUILayout.Height(width * evidenceTexture.height / evidenceTexture.width));
                    }
                    else EditorGUILayout.SelectableLabel(evidenceText, wrappedText, GUILayout.MinHeight(350), GUILayout.Height(Mathf.Min(18000, Mathf.Max(350, wrappedText.CalcHeight(new GUIContent(evidenceText), Mathf.Max(250, position.width * .52f))))));
                    EditorGUILayout.EndScrollView();
                }
            }
        }
        private void LoadEvidence(string path)
        {
            evidencePath = path; ReleasePreview(); rightScroll = Vector2.zero;
            try
            {
                if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    evidenceTexture = new Texture2D(2, 2) { hideFlags = HideFlags.HideAndDontSave };
                    if (!evidenceTexture.LoadImage(File.ReadAllBytes(path))) throw new IOException("이미지를 읽지 못했습니다.");
                }
                else
                {
                    using (var reader = new StreamReader(path))
                    {
                        var buffer = new char[32000]; int count = reader.ReadBlock(buffer, 0, buffer.Length);
                        evidenceText = new string(buffer, 0, count) + (reader.Peek() >= 0 ? "\n… 미리보기32000자. 파일 열기로 전체를 확인하세요." : "");
                    }
                }
            }
            catch (Exception e) { evidenceText = e.Message; }
        }
        private void ReleasePreview() { if (evidenceTexture != null) DestroyImmediate(evidenceTexture); evidenceTexture = null; }
        private void DrawNotes()
        {
            string key = tab == 3 && target != null && selectedAssetPath != "" ? selectedAssetPath
                : inventory.entries[Mathf.Clamp(selectedTest, 0, inventory.entries.Length - 1)].menu;
            // The user may choose the test or current editing asset explicitly.
            var options = inventory.entries.Select(e => e.menu).Concat(assetPaths).Distinct().ToArray();
            int selected = Array.IndexOf(options, EditorPrefs.GetString("UDT3.Workbench.NoteTarget", key));
            if (selected < 0) selected = Mathf.Max(0, Array.IndexOf(options, key));
            int next = EditorGUILayout.Popup("메모 대상", selected, options);
            key = options[next]; EditorPrefs.SetString("UDT3.Workbench.NoteTarget", key);
            var note = notes.entries.Find(n => n.target == key);
            if (note == null) { note = new WorkbenchNote { target = key, text = "", updated = "", status = 0 }; notes.entries.Add(note); }
            EditorGUI.BeginChangeCheck();
            note.status = EditorGUILayout.Popup("직접 확인 상태", note.status, new[] { "미확인", "테스트 중", "수정 필요", "직접 확인 완료" });
            EditorGUILayout.HelpBox("어떤 선택/활동에서 무엇이 달랐는지, 다음 수정과 재검수 항목을 적으세요. 이 상태는 자동 검증 PASS와 별도입니다.", MessageType.None);
            note.text = EditorGUILayout.TextArea(note.text, wrappedText, GUILayout.ExpandHeight(true));
            if (EditorGUI.EndChangeCheck()) { note.updated = DateTimeOffset.Now.ToString("o"); noteDirty = true; }
            GUILayout.Label("마지막 메모 변경: " + note.updated);
            if (GUILayout.Button("메모 저장", GUILayout.Height(30))) SaveNotes();
        }
        private void SaveNotes()
        {
            if (!noteDirty || notes == null) return;
            try
            {
                Directory.CreateDirectory(Folder);
                string path = Folder + "/review-notes.json", temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(notes, true));
                if (File.Exists(path)) File.Replace(temp, path, path + ".bak"); else File.Move(temp, path);
                noteDirty = false;
            }
            catch (Exception e) { notice = "메모 저장 실패: " + e.Message; }
        }
        private static void OpenScene(string path)
        {
            if (!Editable || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }
        private static void OpenFile(string path)
        {
            if (File.Exists(path)) EditorUtility.OpenWithDefaultApp(Path.GetFullPath(path));
        }
    }
}
#endif
