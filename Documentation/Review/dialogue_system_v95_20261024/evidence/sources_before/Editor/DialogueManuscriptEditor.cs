using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UDT3.EditorTools
{
    public static class DialogueManuscriptIO
    {
        public sealed class Token { public int start, length; public string path, value, key; }
        static readonly HashSet<string> Fields = new HashSet<string>(StringComparer.Ordinal) {
            "text", "speakerLabel", "situationTitle", "description",
            "displayName", "repeatText", "lockReason", "unlockHint", "title",
            "enemyTitle", "sceneLabel", "introTitle", "introStory", "startLabel", "cardPrompt",
            "positiveResult", "negativeResult", "equalResult", "introduction", "successText"
        };
        public static bool Allowed(string key) => Fields.Contains(key) || key == "lines" || key == "options" || key == "texts";
        [Serializable] sealed class StringBox { public string value; }
        public static string Quote(string value) {
            string json = JsonUtility.ToJson(new StringBox { value = value });
            return json.Substring(json.IndexOf(':') + 1, json.Length - json.IndexOf(':') - 2);
        }
        public static List<Token> Parse(string json) => new Reader(json).Read();
        sealed class Reader
        {
            readonly string s; int p; readonly List<Token> tokens = new List<Token>();
            public Reader(string s) { this.s = s; }
            void Space() { while (p < s.Length && (char.IsWhiteSpace(s[p]) || s[p] == '\ufeff')) p++; }
            void Need(char c) { Space(); if (p >= s.Length || s[p++] != c) throw new FormatException("Invalid JSON at " + p); }
            string Str(out int start, out int length) {
                Space(); start = p; Need('"'); bool escaped = false;
                while (p < s.Length) { char c = s[p++]; if (!escaped && c == '"') {
                    length = p - start;
                    return JsonUtility.FromJson<StringBox>("{\"value\":" + s.Substring(start, length) + "}").value;
                } if (!escaped && c == '\\') escaped = true; else escaped = false; }
                throw new FormatException("Unterminated JSON string");
            }
            void Value(string path, string key) {
                Space(); if (p >= s.Length) throw new FormatException("Incomplete JSON");
                if (s[p] == '{') {
                    p++; Space(); if (p < s.Length && s[p] == '}') { p++; return; }
                    while (true) { string k = Str(out _, out _); Need(':'); Value(path + "/" + k, k); Space();
                        if (p < s.Length && s[p] == '}') { p++; break; } Need(','); }
                } else if (s[p] == '[') {
                    p++; Space(); if (p < s.Length && s[p] == ']') { p++; return; }
                    int i = 0; while (true) { Value(path + "[" + i++ + "]", key); Space();
                        if (p < s.Length && s[p] == ']') { p++; break; } Need(','); }
                } else if (s[p] == '"') {
                    string value = Str(out int start, out int length);
                    tokens.Add(new Token { start = start, length = length, path = path, value = value, key = key });
                } else { int start = p; while (p < s.Length && !char.IsWhiteSpace(s[p]) && ",]}".IndexOf(s[p]) < 0) p++;
                    string literal = s.Substring(start, p - start);
                    if (literal != "true" && literal != "false" && literal != "null" &&
                        !double.TryParse(literal, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _))
                        throw new FormatException("Invalid JSON value"); }
            }
            public List<Token> Read() { Value("", ""); Space(); if (p != s.Length) throw new FormatException("Trailing JSON"); return tokens; }
        }
        public static string Patch(string json, IReadOnlyList<string> paths, IReadOnlyList<string> values) {
            var changes = new Dictionary<string, string>();
            for (int i = 0; i < paths.Count; i++) changes.Add(paths[i], values[i]);
            var tokens = Parse(json); var output = new StringBuilder(json);
            foreach (var t in tokens.OrderByDescending(t => t.start)) if (changes.TryGetValue(t.path, out string value)) {
                if (!Allowed(t.key)) throw new InvalidOperationException("Protected field: " + t.path);
                if (value != t.value) output.Remove(t.start, t.length).Insert(t.start, Quote(value)); changes.Remove(t.path);
            }
            if (changes.Count != 0) throw new InvalidOperationException("Source structure changed. Reload the manuscript.");
            Parse(output.ToString()); return output.ToString();
        }
        public static string Backup(string path) {
            string dir = "Tools/DialogueAuthoringBackups/" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff");
            string destination = dir + "/" + path; Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(path, destination); return destination;
        }
    }

    [CustomEditor(typeof(DialogueManuscriptDocument))]
    public sealed class DialogueManuscriptEditor : Editor
    {
        int page; string search = "", status = "";
        DialogueManuscriptDocument Doc => (DialogueManuscriptDocument)target;
        [MenuItem("UDT3/대화 원고/Inspector에서 편집")]
        static void Open() {
            const string path = "Assets/_UDT3/Editor/DialogueAuthoring/DialogueManuscriptWorkspace.asset";
            var doc = AssetDatabase.LoadAssetAtPath<DialogueManuscriptDocument>(path);
            if (!doc) {
                Directory.CreateDirectory(Path.GetDirectoryName(path)); AssetDatabase.Refresh();
                doc = CreateInstance<DialogueManuscriptDocument>(); doc.name = "대화 원고 편집";
                if (Selection.activeObject is TextAsset || Selection.activeObject is ScriptableObject) doc.source = Selection.activeObject;
                AssetDatabase.CreateAsset(doc, path);
            }
            Selection.activeObject = doc;
        }
        void OnDisable() { if (target && AssetDatabase.Contains(target)) AssetDatabase.SaveAssetIfDirty(target); }
        void Load(Object source) {
            if (!source) { Doc.source = null; Doc.baseline = null; Doc.paths.Clear(); Doc.originals.Clear(); Doc.edits.Clear(); EditorUtility.SetDirty(Doc); return; }
            string path = AssetDatabase.GetAssetPath(source);
            if (!path.StartsWith("Assets/_UDT3/", StringComparison.Ordinal) || source is DialogueManuscriptDocument) throw new InvalidOperationException("UDT3 원고 파일을 선택하세요.");
            string baseline = File.ReadAllText(path);
            var paths = new List<string>(); var texts = new List<string>();
            if (source is TextAsset) {
                if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("JSON 원고만 지원합니다.");
                foreach (var t in DialogueManuscriptIO.Parse(baseline)) if (DialogueManuscriptIO.Allowed(t.key)) { paths.Add(t.path); texts.Add(t.value); }
            } else if (source is ScriptableObject) {
                var data = new SerializedObject(source); var prop = data.GetIterator();
                while (prop.Next(true)) if (prop.propertyType == SerializedPropertyType.String) {
                    string key = prop.name;
                    if (prop.propertyPath.Contains(".texts.Array.data[")) key = "texts";
                    if (DialogueManuscriptIO.Allowed(key)) { paths.Add(prop.propertyPath); texts.Add(prop.stringValue); }
                }
            } else throw new InvalidOperationException("JSON 또는 ScriptableObject 원고를 선택하세요.");
            Doc.source = source; Doc.baseline = baseline; Doc.paths = paths; Doc.originals = texts; Doc.edits = new List<string>(texts); page = 0;
            Undo.ClearUndo(Doc); EditorUtility.SetDirty(Doc); status = "불러옴 · " + Doc.paths.Count + "개 문구";
        }
        bool Dirty => !Doc.edits.SequenceEqual(Doc.originals);
        void Save() {
            string path = AssetDatabase.GetAssetPath(Doc.source);
            if (File.ReadAllText(path) != Doc.baseline) throw new InvalidOperationException("원본이 외부에서 변경됐습니다. 덮어쓰지 않았습니다. 수정 문구를 보관한 후 다시 불러오세요.");
            if (Doc.source is ScriptableObject) {
                var current = new SerializedObject(Doc.source);
                for (int i = 0; i < Doc.paths.Count; i++) {
                    var field = current.FindProperty(Doc.paths[i]);
                    if (field == null || field.stringValue != Doc.originals[i]) throw new InvalidOperationException("다른 Inspector에서 원고가 변경됐습니다. 덮어쓰지 않았습니다.");
                }
            }
            for (int i = 0; i < Doc.edits.Count; i++) if (Doc.edits[i] != Doc.originals[i] && string.IsNullOrWhiteSpace(Doc.edits[i]))
                throw new InvalidOperationException("빈 문구는 저장할 수 없습니다: " + Doc.paths[i]);
            for (int i = 0; i < Doc.edits.Count; i++) if (Doc.edits[i] != Doc.originals[i]) {
                if (Doc.edits[i].Contains("<") || Doc.edits[i].Contains(">")) throw new InvalidOperationException("서식 태그 대신 일반 텍스트를 입력하세요.");
                if (path.Contains("FlowOnboarding/") && Doc.paths[i].Contains("/lines[")) {
                    string before = Doc.originals[i].Split('|')[0];
                    if (!Doc.edits[i].StartsWith(before + "|", StringComparison.Ordinal)) throw new InvalidOperationException("온보딩 화자 구분은 유지하세요: " + before + "|");
                }
            }
            string backup = DialogueManuscriptIO.Backup(path);
            if (Doc.source is TextAsset) {
                string json = DialogueManuscriptIO.Patch(Doc.baseline, Doc.paths, Doc.edits);
                if (path.Contains("/RoutineDialogues/") || path.Contains("/RoutineSituationTests/") || path.Contains("/Npc13SituationTests/") ||
                    path.Contains("/Stage1EntryTests/") || path.Contains("/Stage1MemoryTests/") || path.Contains("/Stage1MicroTests/") || path.Contains("/Stage1RoutineTests/"))
                    UDT3.Core.RoutineDialogueDefinition.FromJson(json);
                else if (path.Contains("/VisitGreetings/")) UDT3.Core.VisitGreetingDefinition.FromJson(json);
                else if (path.Contains("/VisitPreludes/")) UDT3.Core.VisitPreludeDefinition.FromJson(json);
                string temp = path + ".authoring-tmp";
                File.WriteAllText(temp, json, new UTF8Encoding(false));
                File.Replace(temp, path, null); AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            } else {
                var data = new SerializedObject(Doc.source);
                for (int i = 0; i < Doc.paths.Count; i++) data.FindProperty(Doc.paths[i]).stringValue = Doc.edits[i];
                data.ApplyModifiedProperties(); AssetDatabase.SaveAssetIfDirty(Doc.source);
            }
            string savedCopy = DialogueManuscriptIO.Backup(path);
            Load(AssetDatabase.LoadAssetAtPath<Object>(path)); AssetDatabase.SaveAssetIfDirty(Doc);
            status = "저장 완료 · 이전 원고: " + backup + "\n수정본 보관: " + savedCopy;
        }
        public override void OnInspectorGUI() {
            EditorGUILayout.LabelField("대화 원고 편집", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("문구만 편집합니다. ID·분기·해금·보상·상황 판정 문구는 보호됩니다. 변경 후 원고 저장을 누르고 Play를 다시 시작하세요. 프롤로그는 기존 전용 편집기를 사용하세요.", MessageType.Info);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode)) {
                Object chosen = EditorGUILayout.ObjectField("원고 파일", Doc.source, typeof(Object), false);
                try {
                    if (chosen != Doc.source && (!Dirty || EditorUtility.DisplayDialog("원고 전환", "저장하지 않은 수정을 버릴까요?", "버리고 전환", "취소"))) Load(chosen);
                    if (Doc.source && string.IsNullOrEmpty(Doc.baseline)) Load(Doc.source);
                    if (GUILayout.Button("원고 파일 찾기")) {
                        var menu = new GenericMenu();
                        foreach (string path in AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/_UDT3/", StringComparison.Ordinal) && !p.Contains("/Editor/") && !p.Contains("/Prologue/") && !p.Contains("/ManuscriptReview/") && !p.Contains("/DialogueRehearsal/") && (p.EndsWith(".json") || p.EndsWith(".asset"))).OrderBy(p => p)) {
                            string captured = path;
                            menu.AddItem(new GUIContent(path.Substring("Assets/_UDT3/".Length)), false, () => {
                                if (Dirty && !EditorUtility.DisplayDialog("원고 전환", "저장하지 않은 수정을 버릴까요?", "버리고 전환", "취소")) return;
                                try { Load(AssetDatabase.LoadAssetAtPath<Object>(captured)); } catch (Exception ex) { status = ex.Message; } Repaint();
                            });
                        } menu.ShowAsContext();
                    }
                    search = EditorGUILayout.TextField("문구 / 경로 검색", search);
                    var indices = Enumerable.Range(0, Doc.paths.Count).Where(i => string.IsNullOrEmpty(search) || (Doc.paths[i] + Doc.edits[i]).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
                    if (indices.Length > 0) {
                        page = Mathf.Clamp(page, 0, indices.Length - 1);
                        page = EditorGUILayout.Popup("문구 선택", page, indices.Select(i => (i + 1) + " · " + Short(Doc.edits[i])).ToArray());
                        using (new EditorGUILayout.HorizontalScope()) {
                            if (GUILayout.Button("◀ 이전")) page = Math.Max(0, page - 1);
                            if (GUILayout.Button("다음 ▶")) page = Math.Min(indices.Length - 1, page + 1);
                        }
                        int index = indices[page]; EditorGUILayout.SelectableLabel(Doc.paths[index], EditorStyles.miniLabel, GUILayout.Height(32));
                        EditorGUI.BeginChangeCheck(); string text = EditorGUILayout.TextArea(Doc.edits[index], new GUIStyle(EditorStyles.textArea) { wordWrap = true }, GUILayout.MinHeight(140));
                        if (EditorGUI.EndChangeCheck()) { Undo.RecordObject(Doc, "대화 문구 수정"); Doc.edits[index] = text; EditorUtility.SetDirty(Doc); }
                        EditorGUILayout.LabelField("읽기 미리보기", EditorStyles.boldLabel);
                        EditorGUILayout.LabelField(Doc.edits[index], new GUIStyle(EditorStyles.helpBox) { wordWrap = true, fontSize = 14 }, GUILayout.MinHeight(70));
                        string sequenceKey=DialogueSequenceAuthoring.Target(Doc.source,Doc.paths[index],out _,out _,out _);
                        if(sequenceKey!=null){
                            using(new EditorGUI.DisabledScope(Dirty))if(GUILayout.Button("대화 전체 · 페이지·이미지·음악 편집"))DialogueBookAuthoring.Open(Doc.source);
                            EditorGUILayout.HelpBox("이 원고의 모든 대사와 분기별 본문을 한 에셋에서 편집합니다. 기존에 수정한 연출 원고도 그대로 연결합니다. 먼저 원고를 저장해 주세요.",MessageType.Info);
                            var linked=UDT3.UI.DialogueSequenceManuscript.Find(sequenceKey,null);
                            if(linked!=null&&linked.sourceText!=Doc.originals[index]){
                                EditorGUILayout.HelpBox("원본이 변경되어 재생을 차단합니다. 연결된 원고를 검토한 뒤 연결 기준을 갱신하세요.",MessageType.Warning);
                                using(new EditorGUI.DisabledScope(Dirty))if(GUILayout.Button("검토 완료 · 연결 기준 갱신")){Undo.RecordObject(linked,"연출 연결 기준 갱신");linked.sourceText=Doc.originals[index];EditorUtility.SetDirty(linked);AssetDatabase.SaveAssetIfDirty(linked);}
                            }
                        }
                    } else EditorGUILayout.HelpBox("편집 가능한 문구가 없거나 검색 결과가 없습니다.", MessageType.Info);
                    using (new EditorGUILayout.HorizontalScope()) {
                        using (new EditorGUI.DisabledScope(!Dirty)) if (GUILayout.Button("원고 저장")) Save();
                        if (GUILayout.Button("다시 불러오기") && (!Dirty || EditorUtility.DisplayDialog("다시 불러오기", "저장하지 않은 수정을 버릴까요?", "버리기", "취소"))) Load(Doc.source);
                    }
                    EditorGUILayout.LabelField(Dirty ? "저장하지 않은 수정 있음 · Ctrl+Z로 실행 취소" : "수정 없음");
                } catch (Exception ex) { status = ex.Message; }
            }
            if (!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status, MessageType.None);
        }
        static string Short(string text) { text = (text ?? "").Replace('\n', ' '); return text.Length > 65 ? text.Substring(0, 65) + "…" : text; }
    }
}
