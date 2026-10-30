using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {
    public static class DialogueBookAuthoring {
        [MenuItem("UDT3/대화 원고/C01 개편 원고 전체 편집")]
        static void OpenSequentialC01() {
            var source=UDT3.Runtime.C01SequentialContent.Load();
            if(source==null)throw new InvalidOperationException("C01 개편 원고를 찾을 수 없습니다.");
            Open(source);
        }
        public static bool CanMove(DialogueBook book,int index,int direction){
            int other=index+direction;
            if(Math.Abs(direction)!=1||index<0||index>=book.entries.Length||other<0||other>=book.entries.Length)return false;
            var a=book.entries[index];var b=book.entries[other];
            string Group(string path)=>System.Text.RegularExpressions.Regex.Replace(path,@"(lines(?:\.Array\.data)?\[)\d+(\](?:/text|\.text)?)$","$1*$2");
            return a.manuscript!=null&&b.manuscript!=null&&Group(a.path)==Group(b.path)&&a.path!=b.path;
        }
        public static void Move(DialogueBook book,int index,int direction){
            if(!CanMove(book,index,direction))throw new InvalidOperationException("선택지·분기 경계를 넘어 대사를 이동할 수 없습니다.");
            var a=book.entries[index].manuscript;var b=book.entries[index+direction].manuscript;
            Undo.RecordObjects(new UnityEngine.Object[]{a,b},"대사 순서 변경");
            // Move the complete presentation together; original cursor anchors and branch rules stay put.
            (a.pages,b.pages)=(b.pages,a.pages);(a.backgrounds,b.backgrounds)=(b.backgrounds,a.backgrounds);
            (a.font,b.font)=(b.font,a.font);(a.portraits,b.portraits)=(b.portraits,a.portraits);
            (a.letterboxHeight,b.letterboxHeight)=(b.letterboxHeight,a.letterboxHeight);(a.omitted,b.omitted)=(b.omitted,a.omitted);
            EditorUtility.SetDirty(a);EditorUtility.SetDirty(b);AssetDatabase.SaveAssetIfDirty(a);AssetDatabase.SaveAssetIfDirty(b);
        }
        public static IEnumerable<KeyValuePair<string,string>> Lines(UnityEngine.Object source) {
            if(source is TextAsset) {
                foreach(var t in DialogueManuscriptIO.Parse(File.ReadAllText(AssetDatabase.GetAssetPath(source))))
                    if(t.path.EndsWith("/text")||System.Text.RegularExpressions.Regex.IsMatch(t.path,@"/lines\[\d+\]$"))
                        yield return new KeyValuePair<string,string>(t.path,t.value);
            } else {
                var so=new SerializedObject(source);var p=so.GetIterator();
                while(p.Next(true))if(p.propertyType==SerializedPropertyType.String&&p.propertyPath.EndsWith(".text"))
                    yield return new KeyValuePair<string,string>(p.propertyPath,p.stringValue);
            }
        }
        public static DialogueBook Open(UnityEngine.Object source) {
            string dir="Assets/_UDT3/Editor/DialogueAuthoring/Books";Directory.CreateDirectory(dir);AssetDatabase.Refresh();
            string path=dir+"/"+source.name+"_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+".asset";
            var book=AssetDatabase.LoadAssetAtPath<DialogueBook>(path);
            if(book==null){book=ScriptableObject.CreateInstance<DialogueBook>();book.source=source;AssetDatabase.CreateAsset(book,path);}
            var entries=new List<DialogueBook.Entry>();
            foreach(var line in Lines(source)) {
                if(DialogueSequenceAuthoring.Target(source,line.Key,out _,out _,out _)==null)continue;
                DialogueSequenceAuthoring.Open(source,line.Key,line.Value);
                entries.Add(new DialogueBook.Entry{path=line.Key,manuscript=(DialogueSequenceManuscript)Selection.activeObject});
            }
            book.entries=entries.ToArray();EditorUtility.SetDirty(book);AssetDatabase.SaveAssetIfDirty(book);
            Selection.activeObject=book;EditorGUIUtility.PingObject(book);return book;
        }
        public static void OpenContaining(DialogueSequenceManuscript sequence) {
            foreach(string guid in AssetDatabase.FindAssets("t:DialogueBook")) {
                var book=AssetDatabase.LoadAssetAtPath<DialogueBook>(AssetDatabase.GUIDToAssetPath(guid));
                if(book.entries.Any(e=>e.manuscript==sequence)){Open(book.source);return;}
            }
            var sources=AssetDatabase.FindAssets("t:TextAsset",new[]{"Assets/_UDT3/Resources"})
                .Concat(AssetDatabase.FindAssets("t:CoreEventDefinition",new[]{"Assets/_UDT3"}));
            foreach(string guid in sources) {
                var source=AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                if(source is TextAsset&&!AssetDatabase.GetAssetPath(source).EndsWith(".json"))continue;
                foreach(var line in Lines(source))if(DialogueSequenceAuthoring.Target(source,line.Key,out _,out _,out _)==sequence.targetKey){Open(source);return;}
            }
            EditorUtility.DisplayDialog("연결 원고 확인","이 연출의 원본 대화 파일을 찾지 못했습니다. 공통 원고 편집기에서 원본을 선택해 주세요.","확인");
        }
    }
    [CustomEditor(typeof(DialogueBook))]
    public sealed class DialogueBookEditor : Editor {
        int selected;string search="";Editor child;
        int viewMode, routeIndex;
        bool showConditions, showFlow;
        UDT3.Core.CoreEventDefinition cachedCore;
        string cachedRevision;
        List<CoreDialogueBookRoutes.Route> routes;
        readonly Dictionary<string,string> conditionOverrides=new Dictionary<string,string>();
        List<CoreDialogueBookRoutes.Row> routeRows;
        void OnDisable(){if(child!=null)DestroyImmediate(child);}
        int[] CoreIndexes(DialogueBook book, UDT3.Core.CoreEventDefinition core) {
            int mode=EditorGUILayout.Popup("대사 보기",viewMode,new[]{"분기별 진행 순서","원본 저장 순서 · 전체"});
            if(mode!=viewMode){viewMode=mode;selected=0;}
            routeRows=null;
            if(viewMode==1)return Enumerable.Range(0,book.entries.Length).ToArray();
            string revision=EditorUtility.GetDirtyCount(core)+":"+AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(core));
            if(routes==null||cachedCore!=core||cachedRevision!=revision){
                // Assign only after a complete build; invalid graphs must not leave partial paths visible.
                var rebuilt=CoreDialogueBookRoutes.Build(core);
                routes=rebuilt;cachedCore=core;cachedRevision=revision;
                routeIndex=0;selected=0;conditionOverrides.Clear();
            }
            if(routes.Count==0)throw new InvalidOperationException("완료까지 이어지는 경로가 없습니다.");
            string Short(string text)=>text.Length>32?text.Substring(0,31)+"…":text;
            int next=EditorGUILayout.Popup("진행 경로",Mathf.Clamp(routeIndex,0,routes.Count-1),
                routes.Select((r,i)=>$"{i+1:00} · "+string.Join(" → ",r.Edges.Where(e=>!string.IsNullOrEmpty(e.Label)).Select(e=>Short(e.Label)))).ToArray());
            if(next!=routeIndex){routeIndex=next;selected=0;conditionOverrides.Clear();}
            var route=routes[routeIndex];
            EditorGUILayout.HelpBox(route.Label,MessageType.None);
            EditorGUILayout.HelpBox("선택한 경로의 실제 노드 연결 순서입니다. 능력 추가 행동은 조건을 충족했을 때의 경로도 포함합니다. 관계 조건은 미교류 기본 상태로 보며, 아래에서 조건별 본문을 따로 확인할 수 있습니다. 게임 저장·해금·분기 연결은 바꾸지 않습니다.",MessageType.Info);
            showFlow=EditorGUILayout.Foldout(showFlow,"선택 지점과 합류 · 진행 흐름",true);
            if(showFlow)for(int n=0;n<route.Nodes.Length;n++){
                var node=route.Nodes[n];
                bool common=routes.All(r=>r.Nodes.Any(x=>x.NodeId.Value==node.NodeId.Value));
                EditorGUILayout.LabelField($"{n+1:00} · "+(common?"[공통 구간] ":"")+node.NodeId.Value,EditorStyles.wordWrappedMiniLabel);
                if(n<route.Edges.Length&&!string.IsNullOrEmpty(route.Edges[n].Label))
                    EditorGUILayout.LabelField("→ "+route.Edges[n].Label,EditorStyles.wordWrappedLabel);
            }
            var beats=CoreDialogueBookRoutes.Beats(core,route,conditionOverrides);
            showConditions=EditorGUILayout.Foldout(showConditions,"조건별 대사 확인",true);
            if(showConditions){
                EditorGUILayout.HelpBox("자동은 관계 교류가 없는 기본 상태입니다. 조건을 직접 고르면 그 조건의 원고만 열며 실제 조건 충족을 뜻하지 않습니다. 다른 책임/방법 경로의 대사는 섞지 않습니다.",MessageType.None);
                foreach(var beat in beats.Where(b=>b.Alternatives.Length>1||b.Variant==null)){
                    string[] labels=new[]{"자동 · 미교류 기본 상태"}.Concat(beat.Alternatives.Select(CoreDialogueBookRoutes.Condition)).ToArray();
                    int chosen=conditionOverrides.TryGetValue(beat.Node.NodeId.Value,out string key)
                        ?Array.FindIndex(beat.Alternatives,v=>UDT3.UI.DialogueSequenceIdentity.ForCore(core,beat.Block,v,0)==key)+1:0;
                    int choice=EditorGUILayout.Popup(beat.Node.NodeId.Value,chosen,labels);
                    if(choice!=chosen){
                        if(choice==0)conditionOverrides.Remove(beat.Node.NodeId.Value);
                        else conditionOverrides[beat.Node.NodeId.Value]=UDT3.UI.DialogueSequenceIdentity.ForCore(core,beat.Block,beat.Alternatives[choice-1],0);
                        selected=0;
                    }
                }
                beats=CoreDialogueBookRoutes.Beats(core,route,conditionOverrides);
            }
            foreach(var beat in beats.Where(b=>b.Variant==null))EditorGUILayout.HelpBox(beat.Node.NodeId.Value+": "+beat.Context,MessageType.Warning);
            routeRows=CoreDialogueBookRoutes.Rows(core,beats);
            var byPath=book.entries.Select((e,i)=>new{e.path,index=i}).ToDictionary(x=>x.path,x=>x.index);
            int missing=routeRows.Count(r=>!byPath.ContainsKey(r.Path));
            if(missing>0)EditorGUILayout.HelpBox($"이 경로의 {missing}개 대사가 편집 목록에 없습니다. ‘전체 목록 새로고침 · 기존 수정 보존’을 눌러 연결하세요.",MessageType.Warning);
            return routeRows.Where(r=>byPath.ContainsKey(r.Path)).Select(r=>byPath[r.Path]).ToArray();
        }
        public override void OnInspectorGUI() {
            var book=(DialogueBook)target;
            EditorGUILayout.LabelField(book.source!=null?book.source.name:"대화 전체 원고",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("대화 전체의 대사·나레이션을 한 곳에서 편집합니다. 선택지별 갈래도 포함하며, 목록 순서가 모든 갈래의 연속 재생을 뜻하지는 않습니다. 각 원본 대사 안에 페이지와 누적 문장을 추가할 수 있습니다.",MessageType.Info);
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                if(GUILayout.Button("전체 목록 새로고침 · 기존 수정 보존")){routes=null;DialogueBookAuthoring.Open(book.source);return;}
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                if(GUILayout.Button("대화 전체 저장")){
                    string error=null;
                    for(int i=0;i<book.entries.Length;i++){
                        var item=book.entries[i];string detail=item.manuscript==null?"연결된 원고가 없습니다.":item.manuscript.ValidationError();
                        if(detail!=null){error=$"전체 대사 {i+1:000}번 ({item.path})\n{detail}";break;}
                    }
                    if(error!=null)EditorUtility.DisplayDialog("원고 확인",error,"확인");
                    else foreach(var entryToSave in book.entries)if(entryToSave.manuscript!=null)AssetDatabase.SaveAssetIfDirty(entryToSave.manuscript);
                }
            search=EditorGUILayout.TextField("본문·분기 검색",search);
            int[] viewIndexes=Enumerable.Range(0,book.entries.Length).ToArray();
            if(book.source is UDT3.Core.CoreEventDefinition core){
                try{viewIndexes=CoreIndexes(book,core);}
                catch(Exception error){EditorGUILayout.HelpBox("분기 보기 오류: "+error.Message+"\n원본 저장 순서 보기로 전환하여 확인하세요.",MessageType.Error);return;}
            }
            var indexes=viewIndexes.Where(i=>book.entries[i].manuscript!=null&&
                (string.IsNullOrEmpty(search)||book.entries[i].path.IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0||
                 book.entries[i].manuscript.pages.Any(p=>(p.text??"").IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0)||
                 (routeRows!=null&&routeRows.Any(r=>r.Path==book.entries[i].path&&(r.NodeId+" "+r.Context).IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0)))).ToArray();
            EditorGUILayout.LabelField($"전체 원고 {book.entries.Length}개 · 현재 보기 {viewIndexes.Length}개 · 검색 {indexes.Length}개");
            if(indexes.Length==0)return;
            selected=Mathf.Clamp(selected,0,indexes.Length-1);
            string[] labels=indexes.Select((i,position)=>{var e=book.entries[i];var p=e.manuscript.pages.FirstOrDefault();string text=p?.text??"빈 원고";return (e.manuscript.omitted?"[삭제됨] ":"")+$"{position+1:000} · {p?.speaker} · "+text.Replace('\n',' ');}).ToArray();
            selected=EditorGUILayout.Popup("편집할 대사",selected,labels);
            using(new EditorGUILayout.HorizontalScope()) {
                using(new EditorGUI.DisabledScope(selected==0))if(GUILayout.Button("이전 대사"))selected--;
                using(new EditorGUI.DisabledScope(selected==indexes.Length-1))if(GUILayout.Button("다음 대사"))selected++;
            }
            var entry=book.entries[indexes[selected]];
            var currentRow=routeRows?.FirstOrDefault(r=>r.Path==entry.path);
            if(currentRow!=null){
                EditorGUILayout.LabelField("현재 구간",currentRow.NodeId,EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.LabelField(currentRow.ManualCondition?"조건 확인용 본문":"표시 조건",currentRow.Context,EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.HelpBox("같은 원고를 사용하는 다른 경로에도 편집 내용이 반영됩니다. 이 목록의 정렬은 게임 분기나 대사 내용을 변경하지 않습니다.",MessageType.None);
            }
            EditorGUILayout.LabelField("원본 위치 · 분기",entry.path,EditorStyles.wordWrappedMiniLabel);
            string current=DialogueBookAuthoring.Lines(book.source).FirstOrDefault(p=>p.Key==entry.path).Value;
            if(current!=entry.manuscript.sourceText){
                EditorGUILayout.HelpBox("원본 대사가 변경되었습니다. 아래 연출 원고를 검토한 뒤 연결 기준을 갱신하세요.",MessageType.Warning);
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode||current==null))
                    if(GUILayout.Button("검토 완료 · 연결 기준 갱신")){Undo.RecordObject(entry.manuscript,"연결 기준 갱신");entry.manuscript.sourceText=current;EditorUtility.SetDirty(entry.manuscript);AssetDatabase.SaveAssetIfDirty(entry.manuscript);}
            }
            if(child==null||child.target!=entry.manuscript){if(child!=null)DestroyImmediate(child);child=CreateEditor(entry.manuscript);}
            var pageEditor=child as PrologueManuscriptEditor;
            if(pageEditor!=null){
                int sourceIndex=indexes[selected];
                System.Action<int> move=direction=>{DialogueBookAuthoring.Move(book,sourceIndex,direction);selected=Mathf.Max(0,Array.IndexOf(indexes,sourceIndex+direction));GUIUtility.ExitGUI();};
                pageEditor.previousDialogue=string.IsNullOrEmpty(search)&&selected>0&&indexes[selected-1]==sourceIndex-1&&DialogueBookAuthoring.CanMove(book,sourceIndex,-1)?()=>move(-1):(Action)null;
                pageEditor.nextDialogue=string.IsNullOrEmpty(search)&&selected+1<indexes.Length&&indexes[selected+1]==sourceIndex+1&&DialogueBookAuthoring.CanMove(book,sourceIndex,1)?()=>move(1):(Action)null;
                pageEditor.insideWholeBook=true;
            }
            child.OnInspectorGUI();
        }
    }
}
