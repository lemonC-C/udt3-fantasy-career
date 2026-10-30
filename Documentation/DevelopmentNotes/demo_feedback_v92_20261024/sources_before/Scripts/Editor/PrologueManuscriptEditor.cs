#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [CustomEditor(typeof(PrologueManuscript),true)]
    public sealed class PrologueManuscriptEditor : Editor
    {
        public System.Action previousDialogue,nextDialogue;
        public bool insideWholeBook;
        private int selected;
        private int selectedReading;
        private bool settings;
        private Texture2D rounded;
        private static readonly string[] BackgroundNames = { "광장", "귀환길", "환영", "돌벽", "지워진 자리", "떠나는 길" };
        [MenuItem("UDT3/프롤로그/원고 편집")]
        public static void Open()
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<PrologueManuscript>(
                "Assets/_UDT3/Resources/Prologue/ReturnDayContent.asset");
            EditorGUIUtility.PingObject(Selection.activeObject);
        }
        private void OnDisable() { if (rounded != null) DestroyImmediate(rounded); }
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var book=(PrologueManuscript)target;
            if(book is DialogueSequenceManuscript removed && removed.omitted){
                EditorGUILayout.HelpBox("삭제된 대사입니다. 게임에서는 표시하지 않고 다음 진행으로 넘어갑니다. 원래 내용은 복원을 위해 보관합니다.",MessageType.Info);
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                    if(GUILayout.Button("삭제한 페이지 복원")){Undo.RecordObject(removed,"페이지 복원");removed.omitted=false;EditorUtility.SetDirty(removed);AssetDatabase.SaveAssetIfDirty(removed);}
                return;
            }
            if(book is DialogueSequenceManuscript sequence && Selection.activeObject==book)
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                    if(GUILayout.Button("이 대사가 속한 대화 전체 열기")){DialogueBookAuthoring.OpenContaining(sequence);GUIUtility.ExitGUI();}
            EditorGUILayout.HelpBox(book is DialogueSequenceManuscript ? "기존 대사에 연결된 연출 원고입니다. 마지막 페이지를 읽으면 원래 대화로 돌아갑니다. 분기·선택지·보상은 원본에서 유지됩니다. 재실행 시 해당 원본 대사의 첫 페이지부터 다시 읽습니다." : "이 파일이 실제 게임의 프롤로그 원고입니다. 수정 후 ‘원고 저장’을 누르세요. Ctrl+Z로 되돌릴 수 있습니다. JSON은 수정하지 않아도 됩니다.",MessageType.Info);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                settings=EditorGUILayout.Foldout(settings,"공통 배경·폰트·캐릭터·검정 여백",true);
                if(settings)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("font"),new GUIContent("글씨체"));
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("portraits"),new GUIContent("기본 캐릭터 이미지 모음"));
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("letterboxHeight"),new GUIContent("위아래 검정 여백 비율"));
                    var backgrounds=serializedObject.FindProperty("backgrounds");
                    for(int i=0;i<backgrounds.arraySize;i++)
                        EditorGUILayout.PropertyField(backgrounds.GetArrayElementAtIndex(i),new GUIContent(book is DialogueSequenceManuscript ? $"배경 {i+1} · 비우면 기존 장소" : $"배경 {i+1} · {BackgroundName(i)}"));
                    if(GUILayout.Button("배경 슬롯 추가")){backgrounds.arraySize++;backgrounds.GetArrayElementAtIndex(backgrounds.arraySize-1).objectReferenceValue=null;}
                }
                if(!(book is DialogueSequenceManuscript)){
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("detailedTransitions"),new GUIContent("배경·dim 상세 전환 사용"));
                    if(serializedObject.FindProperty("detailedTransitions").boolValue){
                        EditorGUILayout.LabelField("공통 화면 전환 · 초",EditorStyles.boldLabel);
                        DrawTiming(serializedObject.FindProperty("transitions"));
                        EditorGUILayout.HelpBox("페이지마다 검정 경유 또는 배경 교차 전환을 선택합니다. 교차 전환은 검정 대기·배경 인/아웃 대신 교차 시간만 사용합니다. dim 아웃 → 배경 전환 → 배경만 보기 → dim 인 → 문구 시작은 공통입니다. 첫 페이지는 이전 배경이 없어 검정에서 시작합니다. 같은 배경·누적 문장은 유지하고, 마지막 전체 퇴장은 씬 전환 편집기를 따릅니다.",MessageType.Info);
                    }
                }
                var pages=serializedObject.FindProperty("pages");
                selected=Mathf.Clamp(selected,0,Mathf.Max(0,pages.arraySize-1));
                if(pages.arraySize>0)
                {
                    string[] labels=Enumerable.Range(0,pages.arraySize).Select(i=>
                    {
                        var item=pages.GetArrayElementAtIndex(i);
                        string text=item.FindPropertyRelative("text").stringValue.Replace('\n',' ');
                        return $"{i+1:00} · 구간 {item.FindPropertyRelative("section").intValue} · "+(text.Length>32?text.Substring(0,32)+"…":text);
                    }).ToArray();
                    selected=EditorGUILayout.Popup("편집할 페이지",selected,labels);
                    EditorGUILayout.BeginHorizontal();
                    using(new EditorGUI.DisabledScope(selected==0))if(GUILayout.Button("이전 페이지"))selected--;
                    using(new EditorGUI.DisabledScope(selected==pages.arraySize-1))if(GUILayout.Button("다음 페이지"))selected++;
                    EditorGUILayout.EndHorizontal();
                    var page=pages.GetArrayElementAtIndex(selected);
                    EditorGUILayout.PropertyField(page.FindPropertyRelative("section"),new GUIContent("이야기 구간"));
                    var bg=page.FindPropertyRelative("background");
                    var names=Enumerable.Range(0,book.backgrounds?.Length??0).Select(i=>book is DialogueSequenceManuscript ? $"배경 {i+1}" : $"{i+1} · {BackgroundName(i)}").ToArray();
                    if(names.Length>0) bg.intValue=EditorGUILayout.Popup("사용할 배경",bg.intValue,names);
                    if(!(book is DialogueSequenceManuscript) && serializedObject.FindProperty("detailedTransitions").boolValue){
                        var mode=page.FindPropertyRelative("backgroundTransition");
                        mode.enumValueIndex=EditorGUILayout.Popup("이 페이지로 배경 전환",mode.enumValueIndex,new[]{"검정 화면을 거쳐 전환","이전 배경과 교차 전환"});
                        EditorGUILayout.PropertyField(page.FindPropertyRelative("forceBackgroundTransition"),new GUIContent("같은 배경도 선택한 방식으로 다시 전환"));
                        var custom=page.FindPropertyRelative("overrideTransition");
                        EditorGUILayout.PropertyField(custom,new GUIContent("이 페이지 진입 시간 개별 설정"));
                        if(custom.boolValue)DrawTiming(page.FindPropertyRelative("transition"));
                    }
                    var role=page.FindPropertyRelative("dialogue");
                    role.boolValue=EditorGUILayout.Popup("표시 위치",role.boolValue?1:0,new[]{"중앙 · 나레이션/연출","하단 · 대화"})==1;
                    if(role.boolValue)
                    {
                        EditorGUILayout.PropertyField(page.FindPropertyRelative("speaker"),new GUIContent("화자 이름","PLAYER를 입력하면 플레이어 이름으로 표시됩니다. 공란이면 이름을 표시하지 않습니다."));
                        EditorGUILayout.PropertyField(page.FindPropertyRelative("npcId"),new GUIContent("기본 캐릭터 ID","기존 미디어 모음에서 초상을 찾습니다. 모르면 아래에 이미지를 직접 넣어도 됩니다."));
                        EditorGUILayout.PropertyField(page.FindPropertyRelative("portraitOverride"),new GUIContent("이 페이지의 캐릭터 이미지","비워두면 기본 캐릭터 ID의 이미지를 사용합니다."));
                        var expressions=book.portraits?.Find(page.FindPropertyRelative("npcId").stringValue)?.expressions;
                        if(expressions!=null && expressions.Length>0){
                            string[] expressionLabels=new[]{"표정 선택…"}.Concat(expressions.Select(x=>x.label)).ToArray();
                            int expression=EditorGUILayout.Popup("캐릭터 표정",0,expressionLabels);
                            if(expression>0)page.FindPropertyRelative("portraitOverride").objectReferenceValue=expressions[expression-1].sprite;
                        }
                    }
                    var continuations=page.FindPropertyRelative("continuations");
                    int readingCount=1+continuations.arraySize;
                    selectedReading=Mathf.Clamp(selectedReading,0,readingCount-1);
                    EditorGUILayout.HelpBox("‘다음’을 누르면 앞 문장은 남고 아래에 새 문장이 추가됩니다. 각 항목에는 새로 덧붙일 내용만 입력하세요. Enter는 클릭 대기 없이 줄만 바꿉니다.",MessageType.Info);
                    selectedReading=EditorGUILayout.Popup("편집할 추가 문장",selectedReading,Enumerable.Range(1,readingCount).Select(i=>i==1?"처음 표시할 내용":$"다음 {i-1}회 · 덧붙일 내용").ToArray());
                    EditorGUILayout.LabelField("내용 · Enter로 줄바꿈");
                    var textProp=ReadingProperty(page,selectedReading);
                    textProp.stringValue=EditorGUILayout.TextArea(textProp.stringValue,new GUIStyle(EditorStyles.textArea){wordWrap=true},GUILayout.MinHeight(110));
                    EnsureSounds(page);
                    var sound=page.FindPropertyRelative("sounds").GetArrayElementAtIndex(selectedReading);
                    var soundAction=sound.FindPropertyRelative("action");
                    soundAction.enumValueIndex=EditorGUILayout.Popup("이 문장의 효과음 동작",soundAction.enumValueIndex,new[]{"기존 방식 · 파일이 있으면 재생","유지","시작 · 교체","정지"});
                    if(soundAction.enumValueIndex==0 || soundAction.enumValueIndex==2){
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("clip"),new GUIContent("이 문장의 효과음"));
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("volume"),new GUIContent("효과음 음량"));
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("delay"),new GUIContent("문장 시작 후 지연(초)"));
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("fadeInSeconds"),new GUIContent("효과음 페이드 인(초)"));
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("fadeOutSeconds"),new GUIContent("효과음 페이드 아웃(초)"));
                    EditorGUILayout.PropertyField(sound.FindPropertyRelative("crossfadeSeconds"),new GUIContent("이 효과음으로 교차 페이드(초)","이 소리가 실제 시작할 때 이전 소리의 아웃과 새 소리의 인에 같은 시간을 적용합니다. 0이면 각 소리의 기존 인/아웃 시간을 사용합니다."));
                    }
                    if(soundAction.enumValueIndex==3){
                        EditorGUILayout.PropertyField(sound.FindPropertyRelative("delay"),new GUIContent("문장 시작 후 정지 지연(초)"));
                        EditorGUILayout.PropertyField(sound.FindPropertyRelative("fadeOutSeconds"),new GUIContent("정지 페이드 아웃(초)","0이면 모든 재생 소리를 즉시 정지합니다. 이전 소리의 아웃 시간보다 이 값이 우선합니다."));
                    }
                    EditorGUILayout.HelpBox("유지: 같은 연출 원고의 페이지·추가 문장을 넘어도 재시작 없이 계속 재생합니다. 파일이 끝나면 종료되며 반복 재생은 아닙니다. 시작·교체: 전환 완료와 지연 후 재생하며 교차 페이드를 적용합니다. 정지: 지정 아웃 시간으로 종료합니다. 기존 방식은 과거 원고 동작을 보존합니다. 아직 시작하지 않은 예약은 다음 문장으로 넘어가면 취소됩니다. 원고 종료·화면 비활성화 때는 정리합니다.",MessageType.None);
                    var music=page.FindPropertyRelative("music").GetArrayElementAtIndex(selectedReading);
                    var action=music.FindPropertyRelative("action");
                    action.enumValueIndex=EditorGUILayout.Popup("이 문장의 BGM",action.enumValueIndex,new[]{"유지","시작 · 교체","정지"});
                    if(action.enumValueIndex==1) {
                        EditorGUILayout.PropertyField(music.FindPropertyRelative("clip"),new GUIContent("음악 파일"));
                        EditorGUILayout.PropertyField(music.FindPropertyRelative("volume"),new GUIContent("BGM 음량"));
                        EditorGUILayout.PropertyField(music.FindPropertyRelative("loop"),new GUIContent("반복 재생"));
                    }
                    if(action.enumValueIndex!=0) EditorGUILayout.PropertyField(music.FindPropertyRelative("fadeSeconds"),new GUIContent("페이드 시간(초)"));
                    EditorGUILayout.HelpBox("‘유지’는 페이지를 넘어도 음악을 이어갑니다. 중간부터 시작하려면 첫 문장은 ‘정지’, 원하는 문장은 ‘시작 · 교체’로 설정하세요. 프롤로그 종료 후에는 생활 화면의 음악 규칙을 따릅니다.",MessageType.None);
                    EditorGUILayout.BeginHorizontal();
                    if(GUILayout.Button("다음에 덧붙일 내용 추가")){continuations.arraySize++;continuations.GetArrayElementAtIndex(continuations.arraySize-1).stringValue="";selectedReading=continuations.arraySize;}
                    using(new EditorGUI.DisabledScope(selectedReading==0)) if(GUILayout.Button("구간 ↑")){SwapReading(page,selectedReading,selectedReading-1);selectedReading--;}
                    using(new EditorGUI.DisabledScope(selectedReading>=continuations.arraySize)) if(GUILayout.Button("구간 ↓")){SwapReading(page,selectedReading,selectedReading+1);selectedReading++;}
                    using(new EditorGUI.DisabledScope(continuations.arraySize==0)) if(GUILayout.Button("구간 삭제")&&EditorUtility.DisplayDialog("읽기 구간 삭제","선택한 읽기 구간을 삭제할까요? Ctrl+Z로 복구할 수 있습니다.","삭제","취소")) {
                        page.FindPropertyRelative("sounds").DeleteArrayElementAtIndex(selectedReading);
                        page.FindPropertyRelative("music").DeleteArrayElementAtIndex(selectedReading);
                        if(selectedReading==0){page.FindPropertyRelative("text").stringValue=continuations.GetArrayElementAtIndex(0).stringValue;continuations.DeleteArrayElementAtIndex(0);}
                        else continuations.DeleteArrayElementAtIndex(selectedReading-1);
                        selectedReading=Mathf.Min(selectedReading,continuations.arraySize);
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.LabelField("페이지 구성",EditorStyles.boldLabel);
                    if(insideWholeBook){
                        EditorGUILayout.BeginHorizontal();
                        using(new EditorGUI.DisabledScope(previousDialogue==null))if(GUILayout.Button("대사 전체 ↑")){serializedObject.ApplyModifiedProperties();previousDialogue();}
                        using(new EditorGUI.DisabledScope(nextDialogue==null))if(GUILayout.Button("대사 전체 ↓")){serializedObject.ApplyModifiedProperties();nextDialogue();}
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.HelpBox("대사 전체 ↑↓는 같은 분기 안에서 이미지·음향·추가 페이지까지 함께 이동합니다. 선택지/분기 경계와 검색 중에는 이동을 막습니다. 아래 순서 버튼은 현재 대사 안의 추가 페이지 순서입니다.",MessageType.None);
                    }
                    EditorGUILayout.BeginHorizontal();
                    using(new EditorGUI.DisabledScope(selected==0))if(GUILayout.Button("순서 ↑")){pages.MoveArrayElement(selected,selected-1);selected--;}
                    using(new EditorGUI.DisabledScope(selected==pages.arraySize-1))if(GUILayout.Button("순서 ↓")){pages.MoveArrayElement(selected,selected+1);selected++;}
                    if(GUILayout.Button("복제")){pages.InsertArrayElementAtIndex(selected);selected++;}
                    using(new EditorGUI.DisabledScope(pages.arraySize<=1 && !(book is DialogueSequenceManuscript)))
                        if(GUILayout.Button("삭제")&&EditorUtility.DisplayDialog("페이지 삭제",$"{selected+1}페이지를 삭제할까요? Ctrl+Z로 복구할 수 있습니다.","삭제","취소"))
                        {
                            if(pages.arraySize==1 && book is DialogueSequenceManuscript){
                                serializedObject.FindProperty("omitted").boolValue=true;
                                serializedObject.ApplyModifiedProperties();AssetDatabase.SaveAssetIfDirty(book);GUIUtility.ExitGUI();
                            }
                            pages.DeleteArrayElementAtIndex(selected);selected=Mathf.Min(selected,pages.arraySize-1);
                        }
                    EditorGUILayout.EndHorizontal();
                }
                if(GUILayout.Button("빈 페이지 추가"))
                {
                    selected=pages.arraySize;pages.arraySize++;
                    var p=pages.GetArrayElementAtIndex(selected);
                    p.FindPropertyRelative("section").intValue=1;p.FindPropertyRelative("background").intValue=0;
                    p.FindPropertyRelative("text").stringValue="";p.FindPropertyRelative("speaker").stringValue="";
                    p.FindPropertyRelative("npcId").stringValue="";p.FindPropertyRelative("dialogue").boolValue=false;
                    p.FindPropertyRelative("portraitOverride").objectReferenceValue=null;
                    p.FindPropertyRelative("continuations").ClearArray();selectedReading=0;
                    p.FindPropertyRelative("sounds").ClearArray();
                    p.FindPropertyRelative("music").ClearArray();
                    p.FindPropertyRelative("overrideTransition").boolValue=false;p.FindPropertyRelative("forceBackgroundTransition").boolValue=false;
                    p.FindPropertyRelative("backgroundTransition").enumValueIndex=0;
                }
                serializedObject.ApplyModifiedProperties();
                if(GUILayout.Button("원고 저장")) {
                    string validation=book.ValidationError();
                    if(validation==null) AssetDatabase.SaveAssetIfDirty(book);
                    else EditorUtility.DisplayDialog("원고 확인",validation,"확인");
                }
            }
            if(EditorApplication.isPlayingOrWillChangePlaymode)EditorGUILayout.HelpBox("Play를 종료한 뒤 원고를 수정하세요.",MessageType.Info);
            string error=book.ValidationError();
            if(error!=null)EditorGUILayout.HelpBox(error,MessageType.Error);
            if(book.pages!=null&&book.pages.Length>0)
            {
                selected=Mathf.Clamp(selected,0,book.pages.Length-1);
                EditorGUILayout.Space();EditorGUILayout.LabelField("정지 배치 미리보기 · 실제 글 크기는 Game 화면에서 확인",EditorStyles.boldLabel);
                Preview(GUILayoutUtility.GetAspectRect(16f/9f),book,book.pages[selected]);
            }
        }
        private static string BackgroundName(int i)=>i<BackgroundNames.Length?BackgroundNames[i]:"추가 배경";
        private static void DrawTiming(SerializedProperty timing){
            string[] fields={"blackHold","backgroundFadeIn","backgroundFadeOut","backgroundCrossfade","backgroundHold","dimFadeIn","dimFadeOut"};
            string[] labels={"검정 빈화면 대기","검정 → 배경 페이드 인","이전 배경 → 검정 페이드 아웃","배경 ↔ 배경 교차 전환","배경만 보여주는 대기","문구 전 dim 페이드 인","배경 퇴장 전 dim 페이드 아웃"};
            for(int i=0;i<fields.Length;i++)EditorGUILayout.PropertyField(timing.FindPropertyRelative(fields[i]),new GUIContent(labels[i]+"(초)"));
        }
        private static SerializedProperty ReadingProperty(SerializedProperty page,int index)=>index==0?page.FindPropertyRelative("text"):page.FindPropertyRelative("continuations").GetArrayElementAtIndex(index-1);
        private static void SwapReading(SerializedProperty page,int a,int b) {
            EnsureSounds(page);
            var first=ReadingProperty(page,a);var second=ReadingProperty(page,b);
            string value=first.stringValue;first.stringValue=second.stringValue;second.stringValue=value;
            page.FindPropertyRelative("sounds").MoveArrayElement(a,b);
            page.FindPropertyRelative("music").MoveArrayElement(a,b);
        }
        private static void EnsureSounds(SerializedProperty page) {
            var sounds=page.FindPropertyRelative("sounds");int count=1+page.FindPropertyRelative("continuations").arraySize;
            while(sounds.arraySize<count){int i=sounds.arraySize;sounds.arraySize++;var cue=sounds.GetArrayElementAtIndex(i);
                cue.FindPropertyRelative("action").enumValueIndex=0;
                cue.FindPropertyRelative("clip").objectReferenceValue=null;cue.FindPropertyRelative("volume").floatValue=.7f;cue.FindPropertyRelative("delay").floatValue=0;cue.FindPropertyRelative("fadeInSeconds").floatValue=0;cue.FindPropertyRelative("fadeOutSeconds").floatValue=0;cue.FindPropertyRelative("crossfadeSeconds").floatValue=0;}
            if(sounds.arraySize>count)sounds.arraySize=count;
            var music=page.FindPropertyRelative("music");
            while(music.arraySize<count){int i=music.arraySize;music.arraySize++;var cue=music.GetArrayElementAtIndex(i);
                cue.FindPropertyRelative("action").enumValueIndex=0;cue.FindPropertyRelative("clip").objectReferenceValue=null;
                cue.FindPropertyRelative("volume").floatValue=.6f;cue.FindPropertyRelative("fadeSeconds").floatValue=2;cue.FindPropertyRelative("loop").boolValue=true;}
            if(music.arraySize>count)music.arraySize=count;
        }
        private static void DrawSprite(Rect rect,Sprite sprite,bool fit)
        {
            if(sprite==null)return;
            if(fit){float aspect=sprite.rect.width/sprite.rect.height;float width=Mathf.Min(rect.width,rect.height*aspect);float height=width/aspect;rect=new Rect(rect.center.x-width/2,rect.center.y-height/2,width,height);}
            Rect uv=sprite.textureRect;uv=new Rect(uv.x/sprite.texture.width,uv.y/sprite.texture.height,uv.width/sprite.texture.width,uv.height/sprite.texture.height);
            GUI.DrawTextureWithTexCoords(rect,sprite.texture,uv,true);
        }
        private void Preview(Rect area,PrologueManuscript book,PrologueScreenView.Page page)
        {
            if(page==null)return;
            string reading=page.TextThroughReading(Mathf.Clamp(selectedReading,0,page.ReadingCount-1));
            GUI.BeginGroup(area);
            Rect R(float x,float y,float w,float h)=>new Rect(x*area.width,y*area.height,w*area.width,h*area.height);
            EditorGUI.DrawRect(R(0,0,1,1),new Color(.22f,.24f,.23f));
            if(book.backgrounds!=null&&page.background>=0&&page.background<book.backgrounds.Length)DrawSprite(R(0,0,1,1),book.backgrounds[page.background],false);
            EditorGUI.DrawRect(R(0,0,1,1),new Color(0,0,0,.7f));
            var style=new GUIStyle(EditorStyles.label){font=book.font,fontSize=Mathf.Max(8,Mathf.RoundToInt(30*area.width/1920)),wordWrap=true,alignment=TextAnchor.MiddleLeft,richText=false};
            if(page.dialogue)
            {
                var portrait=page.portraitOverride!=null?page.portraitOverride:book.portraits?.Find(page.npcId)?.portraitSprite;
                DrawSprite(R(.307f,.067f,.386f,1.186f),portrait,true);
                if(rounded==null)rounded=GameGuiTheme.CreateTexture(Color.white,true,20);
                var panel=new GUIStyle{border=new RectOffset(20,20,20,20)};panel.normal.background=rounded;
                Color old=GUI.color;GUI.color=new Color(.98f,.98f,.95f,.94f);GUI.Box(R(.12f,.66f,.76f,.2f),GUIContent.none,panel);GUI.color=old;
                style.normal.textColor=new Color(.16f,.21f,.18f);
                GUI.Label(R(.147f,.672f,.70f,.048f),page.speaker=="PLAYER"?"플레이어 이름":page.speaker,style);
                GUI.Label(R(.147f,.72f,.70f,.112f),reading,style);
            }
            else{style.normal.textColor=Color.white;GUI.Label(R(.20f,.32f,.60f,.36f),reading,style);}
            EditorGUI.DrawRect(R(0,0,1,book.letterboxHeight),Color.black);
            EditorGUI.DrawRect(R(0,1-book.letterboxHeight,1,book.letterboxHeight),Color.black);
            GUI.EndGroup();
        }
    }
    [CustomEditor(typeof(PrologueScreenView))]
    public sealed class PrologueScreenViewEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("content"),new GUIContent("프롤로그 원고"));
            serializedObject.ApplyModifiedProperties();
            var view=(PrologueScreenView)target;
            EditorGUILayout.HelpBox("글·화자·배경·폰트·검정 여백은 연결된 원고 파일에서 편집합니다. 재생 중에는 원고를 변경하지 않습니다.",MessageType.Info);
            using(new EditorGUI.DisabledScope(view.content==null))if(GUILayout.Button("원고 편집 및 미리보기"))Selection.activeObject=view.content;
        }
    }
}
#endif
