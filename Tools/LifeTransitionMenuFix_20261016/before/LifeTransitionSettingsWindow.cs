using UnityEditor;
using UnityEngine;
using UDT3.UI;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    public sealed class LifeTransitionSettingsWindow : EditorWindow
    {
        private HalfMonthPlanPlayTest target;
        private Vector2 scroll;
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
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.PropertyField(serialized.FindProperty("transitionSettings"), new GUIContent("전환 시간 · 초"), true);
            EditorGUILayout.EndScrollView();
            serialized.ApplyModifiedProperties();
        }
    }
}
