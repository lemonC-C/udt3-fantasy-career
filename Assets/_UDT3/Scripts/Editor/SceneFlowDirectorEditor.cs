using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
using UDT3.DebugTools;
namespace UDT3.EditorTools {
    [CustomPropertyDrawer(typeof(SceneFlowDirector.Step))]
    public sealed class SceneFlowStepDrawer : PropertyDrawer {
        static string[] Fields(SerializedProperty p) {
            var effect=(SceneFlowDirector.Effect)p.FindPropertyRelative("effect").enumValueIndex;
            string[] specific=effect==SceneFlowDirector.Effect.TitleText?new[]{"textEffect","continueWhileTextPlays","seconds"}:effect==SceneFlowDirector.Effect.Wait?new string[0]:
                effect==SceneFlowDirector.Effect.BlackCurtain?new[]{"alpha","curve"}:
                effect==SceneFlowDirector.Effect.SetActive?new[]{"objects","active"}:
                effect==SceneFlowDirector.Effect.MoveGroup?new[]{"groups","position","curve"}:
                effect==SceneFlowDirector.Effect.ScaleGroup?new[]{"groups","scale","curve"}:new[]{"groups","alpha","curve"};
            return (effect==SceneFlowDirector.Effect.SetActive||effect==SceneFlowDirector.Effect.TitleText?new[]{"label","effect"}:new[]{"label","effect","seconds"}).Concat(specific).ToArray();
        }
        static string Label(string f)=> f=="label"?"이 단계 이름":f=="effect"?"효과":f=="seconds"?"시간 · 초":f=="groups"?"함께 바뀔 화면 묶음":f=="objects"?"켜고 끌 오브젝트":f=="alpha"?"목표 불투명도 · 0 숨김 / 1 표시":f=="active"?"활성화":f=="position"?"도착 위치 · anchoredPosition":f=="scale"?"도착 크기 · 배율":f=="continueWhileTextPlays"?"타이틀 재생 중 다음 단계 진행":f=="textEffect"?"재생할 타이틀 글자 효과":"효과 곡선";
        public override float GetPropertyHeight(SerializedProperty p,GUIContent label){
            if(!p.isExpanded)return EditorGUIUtility.singleLineHeight;
            float height=EditorGUIUtility.singleLineHeight+4;
            foreach(var f in Fields(p))height+=EditorGUI.GetPropertyHeight(p.FindPropertyRelative(f),true)+3;
            return height;
        }
        public override void OnGUI(Rect rect,SerializedProperty p,GUIContent label){
            string title=p.FindPropertyRelative("label").stringValue;
            var row=new Rect(rect.x,rect.y,rect.width,EditorGUIUtility.singleLineHeight);
            p.isExpanded=EditorGUI.Foldout(row,p.isExpanded,string.IsNullOrEmpty(title)?label.text:title,true);
            if(!p.isExpanded)return;
            EditorGUI.indentLevel++;
            foreach(var f in Fields(p)){
                var prop=p.FindPropertyRelative(f);row.y+=row.height+3;row.height=EditorGUI.GetPropertyHeight(prop,true);
                if(f=="effect")prop.enumValueIndex=EditorGUI.Popup(row,"효과",prop.enumValueIndex,new[]{"대기","화면 전체 · 검정막","묶음 · 페이드","오브젝트 · 켜기/끄기","묶음 · 이동","묶음 · 크기","타이틀 두근거림 효과"});
                else EditorGUI.PropertyField(row,prop,new GUIContent(Label(f)),true);
            }
            EditorGUI.indentLevel--;
        }
    }
    [CustomPropertyDrawer(typeof(SceneFlowDirector.Route))]
    public sealed class SceneFlowRouteDrawer : PropertyDrawer {
        static readonly string[] names={"label","destination","keepBackgroundAndMusic","musicFadeOut","steps"};
        static readonly string[] labels={"이 이동의 이름","다음 씬","배경·음악 이어서 유지","현재 음악 페이드 아웃 · 초","사라질 대상과 연출 순서"};
        public override float GetPropertyHeight(SerializedProperty p,GUIContent label)=>!p.isExpanded?EditorGUIUtility.singleLineHeight:
            EditorGUIUtility.singleLineHeight+4+names.Sum(n=>EditorGUI.GetPropertyHeight(p.FindPropertyRelative(n),true)+3);
        public override void OnGUI(Rect rect,SerializedProperty p,GUIContent label){
            var row=new Rect(rect.x,rect.y,rect.width,EditorGUIUtility.singleLineHeight);
            p.isExpanded=EditorGUI.Foldout(row,p.isExpanded,p.FindPropertyRelative("label").stringValue,true);if(!p.isExpanded)return;
            EditorGUI.indentLevel++;for(int i=0;i<names.Length;i++){row.y+=row.height+3;var prop=p.FindPropertyRelative(names[i]);row.height=EditorGUI.GetPropertyHeight(prop,true);
                if(names[i]=="destination")prop.enumValueIndex=EditorGUI.Popup(row,labels[i],prop.enumValueIndex,new[]{"00 부트","01 타이틀","02 이름과 생일","03 프롤로그","04 인게임"});
                else EditorGUI.PropertyField(row,prop,new GUIContent(labels[i]),true);
            }EditorGUI.indentLevel--;
        }
    }
    [CustomEditor(typeof(SceneFlowDirector))]
    public sealed class SceneFlowDirectorEditor : Editor {
        void Field(string name,string label){var p=serializedObject.FindProperty(name);if(name=="entranceDestination")p.enumValueIndex=EditorGUILayout.Popup(label,p.enumValueIndex,new[]{"00 부트","01 타이틀","02 이름과 생일","03 프롤로그","04 인게임"});else EditorGUILayout.PropertyField(p,new GUIContent(label),true);}
        public override void OnInspectorGUI(){
            serializedObject.Update();var plan=(SceneFlowDirector)target;
            EditorGUILayout.LabelField("화면 전환 편집 · "+plan.screenName,EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("단계는 위에서 아래로 한 번씩 실행됩니다. 배열 항목을 드래그해 순서를 바꿉니다. 화면 묶음 칸에 Hierarchy 오브젝트를 넣으세요. 0초는 즉시 변경입니다. 다른 씬으로 이동할 때 오브젝트 자체를 옮기지 않고 배경·음악 유지 옵션으로 같은 모습을 이어갑니다.",MessageType.Info);
            Field("screenName","현재 화면 이름");Field("description","이 화면과 이동 안내");
            Field("startBlack","시작을 검정으로 가리기");Field("initiallyHidden","처음에 숨길 화면 묶음");
            EditorGUILayout.Space();Field("entrance","① 이 씬에 들어올 때 · 연출 순서");
            Field("useSeamlessEntrance","배경 유지로 돌아올 때는 별도 순서 사용");
            if(serializedObject.FindProperty("useSeamlessEntrance").boolValue)Field("seamlessEntrance","배경 유지 진입 · 연출 순서");
            Field("advanceAfterEntrance","연출 후 자동으로 다음 씬 이동");
            if(serializedObject.FindProperty("advanceAfterEntrance").boolValue)Field("entranceDestination","자동 이동 목적지");
            EditorGUILayout.Space();Field("routes","② 다음 씬으로 갈 때 · 목적지별 전환");
            Field("localRoutes","③ 같은 씬 안에서 · 직접 호출할 전환");
            EditorGUILayout.Space();Field("musicDelay","이 씬 음악 시작 대기 · 초");Field("musicFadeIn","이 씬 음악 페이드 인 · 초");
            serializedObject.ApplyModifiedProperties();
            var flow=plan.GetComponentInParent<FlowSceneController>();
            if(flow!=null && flow.screen==GameFlowScreen.Life && GUILayout.Button("인게임 내부 전환 시간 열기"))
                LifeTransitionSettingsWindow.Open();
            string error=plan.ValidationError();if(error!=null)EditorGUILayout.HelpBox(error,MessageType.Error);
            using(new EditorGUI.DisabledScope(!Application.isPlaying||plan.IsBusy))if(GUILayout.Button("시작 연출 다시 보기 · Play 중 / 다음 씬 이동 안 함"))plan.ReplayEntrance();
            EditorGUILayout.LabelField(plan.IsBusy?$"실행 중 · {plan.CurrentStep+1}단계":"대기 중");
            EditorGUILayout.HelpBox("배치 수정은 화면 묶음의 RectTransform에서 합니다. 이동/크기 단계가 있다면 그 도착값도 맞추세요. Play 중 수정은 종료 시 되돌아가므로 최종값은 Play 종료 후 입력하고 씬을 저장하세요.",MessageType.None);
        }
        [MenuItem("UDT3/화면 전환/현재 씬의 전환 설정 선택")]
        static void SelectCurrent(){
            var scene=EditorSceneManager.GetActiveScene();
            foreach(var root in scene.GetRootGameObjects()){var plan=root.GetComponentInChildren<SceneFlowDirector>(true);if(plan==null)continue;Selection.activeGameObject=plan.gameObject;EditorGUIUtility.PingObject(plan);return;}
            EditorUtility.DisplayDialog("화면 전환","게임 흐름 씬 00_Boot~04_InGame을 열어주세요.","확인");
        }
        [MenuItem("UDT3/화면 전환/씬 이동 지도")]
        static void Map()=>EditorWindow.GetWindow<SceneFlowMap>("씬 이동 지도").Show();
    }
    public sealed class SceneFlowMap : EditorWindow {
        Vector2 scroll;
        void OnGUI(){
            EditorGUILayout.HelpBox("부트 → 타이틀 → 이름·생일 → 프롤로그 → 인게임. 이어하기는 타이틀 → 인게임입니다. 실제 전환 단계는 각 씬의 ‘화면 전환 편집’에서 설정합니다.",MessageType.Info);
            scroll=EditorGUILayout.BeginScrollView(scroll);
            foreach(GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen))){
                var path=FlowSceneController.ScenePath(screen);EditorGUILayout.LabelField(new[]{"00 부트","01 타이틀","02 이름과 생일","03 프롤로그","04 인게임"}[(int)screen],EditorStyles.boldLabel);
                EditorGUILayout.ObjectField("씬 파일",AssetDatabase.LoadAssetAtPath<SceneAsset>(path),typeof(SceneAsset),false);
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))if(GUILayout.Button("이 씬 열기 · 전환 설정 선택")){
                    if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()){
                        var scene=EditorSceneManager.OpenScene(path);
                        foreach(var root in scene.GetRootGameObjects()){var plan=root.GetComponentInChildren<SceneFlowDirector>(true);if(plan!=null){Selection.activeGameObject=plan.gameObject;break;}}
                    }
                }
                EditorGUILayout.Space();
            }
            if(GUILayout.Button("인게임 · 화면별 씬 목록 열기"))InGameSceneMap.Open();
            EditorGUILayout.EndScrollView();
        }
    }

    public sealed class InGameSceneMap : EditorWindow
    {
        Vector2 scroll;
        void OnEnable(){minSize=new Vector2(560,640);}
        [MenuItem("UDT3/인게임 씬/화면별 씬 목록")]
        public static void Open() => GetWindow<InGameSceneMap>("인게임 씬 목록").Show();
        void OnGUI()
        {
            EditorGUILayout.HelpBox("04_InGame은 저장·날짜·진행을 한 번만 소유합니다. 아래 씬은 표시와 배치를 편집하는 실제 Unity 씬입니다. Play하면 필요한 화면 씬들을 함께 불러옵니다. 프롤로그는 별도입니다.", MessageType.Info);
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                if(GUILayout.Button("04_InGame · 공통 진행과 전환 시간 열기")) OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life), false);
            scroll=EditorGUILayout.BeginScrollView(scroll);
            foreach(InGameScreenKind kind in Enum.GetValues(typeof(InGameScreenKind)))
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(InGameScreenScene.DisplayName(kind),EditorStyles.boldLabel);
                string path=InGameScreenScene.ScenePath(kind);
                EditorGUILayout.ObjectField(AssetDatabase.LoadAssetAtPath<SceneAsset>(path),typeof(SceneAsset),false);
                if(kind==InGameScreenKind.SeasonEvents || kind==InGameScreenKind.ReturnEvents)
                    EditorGUILayout.LabelField("표시용 기반만 준비 · 신규 이벤트 내용과 발동은 추가하지 않음",EditorStyles.wordWrappedMiniLabel);
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                {
                    EditorGUILayout.BeginHorizontal();
                    if(GUILayout.Button("이 씬만 열기"))OpenScene(path,false);
                    if(GUILayout.Button("현재 씬에 함께 열기"))OpenScene(path,true);
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndScrollView();
        }
        static void OpenScene(string path,bool additive)
        {
            if(!additive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,additive?OpenSceneMode.Additive:OpenSceneMode.Single);
            else if(!additive)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
            foreach(var root in scene.GetRootGameObjects())
            {
                var screen=root.GetComponentInChildren<InGameScreenScene>(true);
                if(screen!=null){Selection.activeGameObject=screen.gameObject;EditorGUIUtility.PingObject(screen);return;}
                var host=root.GetComponentInChildren<LifeSceneView>(true);
                if(host!=null){Selection.activeGameObject=host.gameObject;return;}
            }
        }
    }

    [CustomEditor(typeof(InGameScreenScene))]
    public sealed class InGameScreenSceneInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            var screen=(InGameScreenScene)target;
            EditorGUILayout.LabelField(InGameScreenScene.DisplayName(screen.kind),EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("이 씬은 화면 표시만 담당합니다. 아래 UI를 선택하고 화면을 미리 본 뒤 배치를 편집하세요. 저장·날짜·대화 진행은 04_InGame이 담당합니다.",MessageType.Info);
            foreach(var renderer in screen.GetComponentsInChildren<SceneUiRenderer>(true))
                if(GUILayout.Button(renderer.channel+" UI · 화면 미리 보기와 배치"))Selection.activeGameObject=renderer.gameObject;
            if(GUILayout.Button("인게임 씬 목록 열기"))InGameSceneMap.Open();
        }
    }

    [CustomEditor(typeof(InGameSceneHost))]
    public sealed class InGameSceneHostInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            var host=(InGameSceneHost)target;
            EditorGUILayout.HelpBox("날짜·계획·저장·가이드·Core·전투 진행은 이 공통 씬에서 한 번만 관리합니다. 화면의 위치와 모양은 별도 표시 씬에서 수정합니다.",MessageType.Info);
            if(Application.isPlaying)EditorGUILayout.LabelField(host.IsReady?"표시 씬 연결 완료 · "+host.RegisteredSceneCount+"개":"표시 씬 준비 중");
            if(!string.IsNullOrEmpty(host.Failure))EditorGUILayout.HelpBox(host.Failure,MessageType.Error);
            if(GUILayout.Button("화면별 씬 목록 열기"))InGameSceneMap.Open();
            if(GUILayout.Button("인게임 내부 전환 시간 열기"))LifeTransitionSettingsWindow.Open();
        }
    }
}


namespace UDT3.EditorTools
{
    public sealed class LifeTransitionSettingsWindow : EditorWindow
    {
        private HalfMonthPlanPlayTest target;
        private Vector2 scroll;
        private HalfMonthPlanPlayTest lastTarget;
        private void OnEnable(){minSize=new Vector2(520,560);}
        [MenuItem("UDT3/화면 전환/인게임 내부 전환 시간")]
        public static void Open() => GetWindow<LifeTransitionSettingsWindow>("인게임 전환 시간");
        private void OnGUI()
        {
            if (target == null)
            {
                var view = FindAnyObjectByType<LifeSceneView>(FindObjectsInactive.Include);
                if (view != null) target = Application.isPlaying && view.ActiveLife != null ? view.ActiveLife : view.stateTemplate;
            }
            EditorGUILayout.HelpBox("04_InGame 씬에서 홈·메뉴·지도·활동·NPC 대화의 시간을 조절합니다. 프롤로그 원고와 Boot/Title의 전환 설정은 각각 기존 편집기를 사용합니다. 변경 후 씬을 저장하세요.", MessageType.Info);
            target = (HalfMonthPlanPlayTest)EditorGUILayout.ObjectField("생활 화면 설정", target, typeof(HalfMonthPlanPlayTest), true);
            if (target == null) { EditorGUILayout.HelpBox("04_InGame 씬을 열어주세요.", MessageType.Info); return; }
            if (Application.isPlaying) EditorGUILayout.HelpBox("현재 Play에서만 적용됩니다. 영구 수정은 Play 종료 후 하세요.", MessageType.Warning);
            var serialized = new SerializedObject(target); serialized.Update();
            float previousLabelWidth=EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth=Mathf.Min(300,position.width*.55f);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            var settings=serialized.FindProperty("transitionSettings");
            if(lastTarget!=target){settings.FindPropertyRelative("dialogue").isExpanded=true;lastTarget=target;}
            EditorGUILayout.LabelField("홈 화면 등장 · 초",EditorStyles.boldLabel);
            TimeField(settings,"homeBackgroundFadeIn","홈 배경 페이드 인");
            TimeField(settings,"homeBackgroundHold","홈 배경만 대기");
            TimeField(settings,"homeHudFadeIn","상단 정보와 메뉴 페이드 인");
            TimeField(settings,"guidePopupFadeIn","안내 팝업 페이드 인");
            EditorGUILayout.Space();EditorGUILayout.LabelField("메뉴와 계획 실행 · 초",EditorStyles.boldLabel);
            TimeField(settings,"menuFade","메뉴 페이드 한 단계");
            TimeField(settings,"planFadeOut","계획 실행 검정 퇴장");
            DialogueFields(settings.FindPropertyRelative("dialogue"),"일반 활동·방문·Core 배경 전환");
            DialogueFields(settings.FindPropertyRelative("chiefDialogue"),"첫 촌장 대화 · 별도 시간");
            EditorGUILayout.EndScrollView();
            EditorGUIUtility.labelWidth=previousLabelWidth;
            serialized.ApplyModifiedProperties();
        }
        private static void TimeField(SerializedProperty parent,string name,string label)
        { EditorGUILayout.PropertyField(parent.FindPropertyRelative(name),new GUIContent(label+" · 초")); }
        private static void DialogueFields(SerializedProperty timing,string label)
        {
            EditorGUILayout.Space();timing.isExpanded=EditorGUILayout.Foldout(timing.isExpanded,label,true);
            if(!timing.isExpanded)return;
            using(new EditorGUI.IndentLevelScope()){
                TimeField(timing,"dimFadeOut","퇴장 전 dim 페이드 아웃");
                TimeField(timing,"exitBackgroundHold","dim 제거 후 대기");
                TimeField(timing,"backgroundFadeOut","배경에서 검정 페이드 아웃");
                TimeField(timing,"blackHold","검정 빈 화면 대기");
                TimeField(timing,"backgroundFadeIn","검정에서 배경 페이드 인");
                TimeField(timing,"backgroundHold","배경만 대기");
                TimeField(timing,"dimFadeIn","문구 전 dim 페이드 인");
            }
        }
    }
}
