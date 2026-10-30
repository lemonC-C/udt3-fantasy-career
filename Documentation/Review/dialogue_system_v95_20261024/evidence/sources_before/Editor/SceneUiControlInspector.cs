#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [CustomEditor(typeof(SceneUiControl)), CanEditMultipleObjects]
    public sealed class SceneUiControlInspector : Editor
    {
        private bool advanced;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            EditorGUILayout.LabelField("위치와 크기 보정", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("positionOffset"), new GUIContent("위치 보정"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("sizeOffset"), new GUIContent("크기 보정"));
            EditorGUILayout.HelpBox("RectTransform에서 직접 바꾼 위치와 크기도 유지됩니다. 위 보정값은 그 위치와 크기에 추가됩니다.", MessageType.Info);

            if (HasReference("label"))
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("글씨", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("fontSizeOverride"), new GUIContent("글씨 크기 · 0은 기본값"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("fontOverride"), new GUIContent("글꼴 재정의"));
                DrawColor("overrideTextColor", "textColor", "글씨 색상 재정의");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("textOverride"), new GUIContent("고정 문구 · 비우면 게임 내용"));
            }

            if (HasReference("image"))
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("이미지", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("spriteOverride"), new GUIContent("스프라이트 재정의"));
                DrawColor("overrideImageColor", "imageColor", "이미지 색상 재정의");
            }

            EditorGUILayout.Space();
            advanced = EditorGUILayout.Foldout(advanced, "내부 연결과 생성 기준 · 읽기 전용", true);
            if (advanced)
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    foreach (string name in new[] { "key", "kind", "group", "generatedPosition", "generatedSize", "generatedFontSize", "generatedSprite", "image", "label", "button" })
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(name));
                }
            }
            serializedObject.ApplyModifiedProperties();
        }

        private bool HasReference(string name)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            return property.hasMultipleDifferentValues || property.objectReferenceValue != null;
        }

        private void DrawColor(string toggle, string color, string label)
        {
            SerializedProperty enabled = serializedObject.FindProperty(toggle);
            EditorGUILayout.PropertyField(enabled, new GUIContent(label));
            if (enabled.boolValue || enabled.hasMultipleDifferentValues)
                EditorGUILayout.PropertyField(serializedObject.FindProperty(color), new GUIContent("색상"));
        }
    }
}
#endif
