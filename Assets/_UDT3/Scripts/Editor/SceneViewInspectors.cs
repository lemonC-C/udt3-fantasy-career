#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.UI;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    /// <summary>Presentation choices first; operational UI references stay editable in one foldout.</summary>
    public abstract class SceneViewInspector : Editor
    {
        private bool wiring;

        protected void Begin()
        {
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
        }

        protected void Field(string name, string label = null)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            if (property != null)
                EditorGUILayout.PropertyField(property, label == null ? null : new GUIContent(label), true);
        }

        protected void Connections(params string[] names)
        {
            EditorGUILayout.Space();
            wiring = EditorGUILayout.Foldout(wiring, "고급 · UI 오브젝트 연결", true);
            if (wiring)
                foreach (string name in names) Field(name);
        }

        protected void End() => serializedObject.ApplyModifiedProperties();
    }

    [CustomEditor(typeof(BootLogoView)), CanEditMultipleObjects]
    public sealed class BootLogoViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("sprite", "로고 스프라이트");
            Field("size", "로고 크기");
            Field("scale", "로고 배율");
            EditorGUILayout.HelpBox("로고의 등장·유지·퇴장 시간은 ‘00 화면 전환 편집’에서 설정합니다. 여기서는 이미지와 크기만 조절합니다.",MessageType.Info);
            Connections("image", "logo");
            End();
        }
    }

    [CustomEditor(typeof(TitleTextEntrance)), CanEditMultipleObjects]
    public sealed class TitleTextEntranceInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("titleArtwork", "타이틀 로고 이미지");
            Field("artworkSize", "로고 크기");
            Field("artworkOffset", "로고 위치 · 상단 중앙 기준");
            Field("expeditionText", "첫 번째 타이틀");
            Field("gameText", "게임 타이틀");
            if(!((TitleTextEntrance)target).controlledByTransitionPlan)Field("backgroundWait", "타이틀 효과 시작 대기");

            EditorGUILayout.HelpBox("로고 이미지가 연결되면 기존 텍스트 대신 표시합니다. 이미지가 비어 있으면 각 Text의 위치·글씨 크기를 사용합니다. 타이틀 크기는 고정하고 왼쪽에서 오른쪽으로 2초간 드러내며, 불투명도는 30%에서 100%로 바뀝니다. 작은 별빛이 이미지의 등장 경계를 따라갑니다. 배경·dim·대기·메뉴 등장은 ‘00 화면 전환 편집’이 담당하며 메뉴는 효과 시작 2초 뒤 페이드 인됩니다.", MessageType.Info);
            Connections("expeditionTitle", "gameTitle", "backgroundDim");
            End();
        }
    }

    [CustomEditor(typeof(FlowTransitionSettings)), CanEditMultipleObjects]
    public sealed class FlowTransitionSettingsInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("이 컴포넌트는 이전 기록용이며 현재 게임 흐름에서 사용하지 않습니다. ‘00 화면 전환 편집’을 사용하세요.", MessageType.Warning);
            End();
        }
    }

    [CustomEditor(typeof(FlowScenePresentation)), CanEditMultipleObjects]
    public sealed class FlowScenePresentationInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("background", "기본 배경 스프라이트");
            var presentation = (FlowScenePresentation)target;
            var flow = presentation.GetComponentInParent<FlowSceneController>();
            if (flow == null || flow.screen == GameFlowScreen.Life || targets.Length > 1)
                Field("seasons", "계절별 배경");
            Field("music", "이 화면의 음악");
            Field("volume", "음량");
            Field("sharedMusic", "공통 음악 설정");
            Connections("backgroundImage");
            End();
        }
    }

    [CustomEditor(typeof(LifeNpcPresentation)), CanEditMultipleObjects]
    public sealed class LifeNpcPresentationInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("media", "NPC 배경·초상화·음악");
            Field("previewNpcId", "NPC 미리 보기 ID · 비우면 실제 방문");
            End();
        }
    }

    [CustomEditor(typeof(TitleScreenView)), CanEditMultipleObjects]
    public sealed class TitleScreenViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("타이틀 메뉴와 이어하기를 연결합니다. 버튼 모양과 위치는 각 UI 오브젝트에서 편집합니다.", MessageType.Info);
            Connections("titlePanel", "continuePanel", "continueButton", "resumeButton", "feedback", "continueSummary", "slotPanel", "openContinueTransition", "closeContinueTransition");
            End();
        }
    }

    [CustomEditor(typeof(CharacterCreationView)), CanEditMultipleObjects]
    public sealed class CharacterCreationViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("이름 입력과 생일 스크롤을 연결합니다. 입력창과 월·일 UI의 모양은 각 오브젝트에서 편집합니다.", MessageType.Info);
            Connections("nameInput", "month", "day", "feedback", "monthData", "dayData");
            End();
        }
    }

    [CustomEditor(typeof(PrologueScreenView)), CanEditMultipleObjects]
    public sealed class PrologueScreenViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("생성한 캐릭터 정보를 표시하고 생활을 시작합니다.", MessageType.Info);
            Connections("profile");
            End();
        }
    }

    [CustomEditor(typeof(LifeSceneView)), CanEditMultipleObjects]
    public sealed class LifeSceneViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("stateTemplate", "생활 데이터 템플릿");
            Connections("lifeUi", "coreUi");
            End();
        }
    }

    [CustomEditor(typeof(LifeMenuView)), CanEditMultipleObjects]
    public sealed class LifeMenuViewInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            Field("popupOpacity", "흰색 팝업 배경 불투명도");
            Field("headerBoxSize", "상단 메뉴 박스 크기");
            Field("headerPadding", "상단 메뉴 여백");
            Connections("life", "menuButton", "outsideButton", "saveButton", "resumeButton", "settingsButton", "settingsBack", "overwriteButton", "cancelOverwrite", "quitButton", "overlay", "menuPanel", "settingsPanel", "savePanel", "confirmationPanel", "overlayGroup", "slotPanel", "musicSlider", "effectsSlider", "confirmationText", "status");
            End();
        }
    }

    [CustomEditor(typeof(FlowUiTransition)), CanEditMultipleObjects]
    public sealed class FlowUiTransitionInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("타이틀과 캐릭터 생성의 내용 표시 상태를 연결합니다. 전환 시간은 사용하지 않습니다.", MessageType.Info);
            Connections("content");
            End();
        }
    }

    [CustomEditor(typeof(FlowSaveSlotPanel)), CanEditMultipleObjects]
    public sealed class FlowSaveSlotPanelInspector : SceneViewInspector
    {
        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.HelpBox("저장과 이어하기 슬롯을 연결합니다. 슬롯 위치와 크기는 각 버튼 오브젝트에서 편집합니다.", MessageType.Info);
            Connections("slots", "captions", "heading", "feedback", "back");
            End();
        }
    }

    [CustomEditor(typeof(HalfMonthPlanPlayTest)), CanEditMultipleObjects]
    public sealed class LifeStateTemplateInspector : SceneViewInspector
    {
        private bool initialValues, features, persistence, visuals;

        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.LabelField("생활 데이터", EditorStyles.boldLabel);
            Field("catalog", "활동 목록");
            Field("calendarDefinition", "달력");
            Field("resourceDefinition", "기력·피로·경제 규칙");
            Field("typography", "공통 글꼴");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("대화 글씨 표시", EditorStyles.boldLabel);
            Field("dialogueCharactersPerSecond", "초당 글자 수");


            initialValues = EditorGUILayout.Foldout(initialValues, "새 테스트 시작값", true);
            if (initialValues)
            {
                EditorGUILayout.HelpBox("새로 시작할 때의 기본값입니다. 게임 동선에서 입력한 이름과 생일은 캐릭터 생성 정보로 적용됩니다. 불러온 저장의 값은 바꾸지 않습니다.", MessageType.Info);
                Field("startingGold", "시작 소지금");
                Field("initialPlayerName", "기본 이름");
                Field("initialBirthMonth", "기본 생일 · 월");
                Field("initialBirthDay", "기본 생일 · 일");
            }

            features = EditorGUILayout.Foldout(features, "생활 기능 사용 설정", true);
            if (features)
            {
                EditorGUILayout.HelpBox("각 항목은 실제 생활 콘텐츠를 사용하도록 연결합니다. 필요한 기능의 사용 여부를 여기서 조절합니다.", MessageType.Info);
                Field("useHomeHub", "홈 메뉴 사용");
                Field("requireChiefOnboarding", "첫 촌장 방문 필요");
                Field("enableVisitWorkTest", "방문 후 일하기 해금");
                Field("enableRoutineSituationTest", "반복 생활 상황");
                Field("enableStage1RoutineTest", "1단계 생활 대화");
                Field("enableStage1EntryTest", "1단계 진입 대화");
                Field("enableStage1MemoryTest", "1단계 기억");
                Field("enableNpc13SituationTest", "NPC 13명 상황");
                Field("enableRoutineAutomaticTest", "자동 생활 상황 선택");
                Field("enableVisitAbsenceTest", "NPC 부재 처리");
                Field("enableStage1MicroTest", "1단계 짧은 상황");
            }

            visuals = EditorGUILayout.Foldout(visuals, "활동 결과 이미지와 기존 배경 연결", true);
            if (visuals)
            {
                Field("activityVisuals", "활동별 결과 이미지");
                Field("backgroundImage", "기존 텍스처 배경");
            }

            persistence = EditorGUILayout.Foldout(persistence, "고급 · 저장 설정", true);
            if (persistence)
            {
                Field("persistLifeProgress", "생활 진행 저장");
                Field("lifeSaveFileName", "저장 파일 이름");
            }
            Connections("sceneUi");
            End();
        }
    }

    [CustomEditor(typeof(LifeCorePlayTest)), CanEditMultipleObjects]
    public sealed class LifeCoreConnectionInspector : SceneViewInspector
    {
        private bool testContext;

        public override void OnInspectorGUI()
        {
            Begin();
            EditorGUILayout.LabelField("생활과 코어 사건 연결", EditorStyles.boldLabel);
            Field("coreDefinition", "기본 사건");
            Field("eventCatalog", "사건 목록");
            Field("scheduleDefinition", "사건 일정");
            testContext = EditorGUILayout.Foldout(testContext, "고급 · 독립 테스트의 임시 선행 조건", true);
            if (testContext)
            {
                EditorGUILayout.HelpBox("실제 저장의 완료 조건을 먼저 확인합니다. 아래 임시 조건은 첫 촌장 방문을 사용하지 않는 독립 테스트에서만 보조로 적용하며, 저장에 완료 기록을 만들지 않습니다.", MessageType.Info);
                Field("testSatisfiedPrerequisites", "임시 선행 조건");
            }
            Connections("planUi");
            End();
        }
    }
}
#endif
