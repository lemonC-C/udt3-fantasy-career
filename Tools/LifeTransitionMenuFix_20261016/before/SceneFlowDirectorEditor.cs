using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {
    [CustomPropertyDrawer(typeof(SceneFlowDirector.Step))]
    public sealed class SceneFlowStepDrawer : PropertyDrawer {
        static string[] Fields(SerializedProperty p) {
            var effect=(SceneFlowDirector.Effect)p.FindPropertyRelative("effect").enumValueIndex;
            string[] specific=effect==SceneFlowDirector.Effect.TitleText?new[]{"textEffect"}:effect==SceneFlowDirector.Effect.Wait?new string[0]:
                effect==SceneFlowDirector.Effect.BlackCurtain?new[]{"alpha","curve"}:
                effect==SceneFlowDirector.Effect.SetActive?new[]{"objects","active"}:
                effect==SceneFlowDirector.Effect.MoveGroup?new[]{"groups","position","curve"}:
                effect==SceneFlowDirector.Effect.ScaleGroup?new[]{"groups","scale","curve"}:new[]{"groups","alpha","curve"};
            return (effect==SceneFlowDirector.Effect.SetActive||effect==SceneFlowDirector.Effect.TitleText?new[]{"label","effect"}:new[]{"label","effect","seconds"}).Concat(specific).ToArray();
        }
        static string Label(string f)=> f=="label"?"이 단계 이름":f=="effect"?"효과":f=="seconds"?"시간 · 초":f=="groups"?"함께 바뀔 화면 묶음":f=="objects"?"켜고 끌 오브젝트":f=="alpha"?"목표 불투명도 · 0 숨김 / 1 표시":f=="active"?"활성화":f=="position"?"도착 위치 · anchoredPosition":f=="scale"?"도착 크기 · 배율":f=="textEffect"?"재생할 타이틀 글자 효과":"효과 곡선";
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
                if(f=="effect")prop.enumValueIndex=EditorGUI.Popup(row,"효과",prop.enumValueIndex,new[]{"대기","화면 전체 · 검정막","묶음 · 페이드","오브젝트 · 켜기/끄기","묶음 · 이동","묶음 · 크기","타이틀 글자 효과 · 완성까지 대기"});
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
            EditorGUILayout.EndScrollView();
        }
    }
}
