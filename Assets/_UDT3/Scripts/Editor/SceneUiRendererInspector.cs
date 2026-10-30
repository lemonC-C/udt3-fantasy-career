#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [CustomEditor(typeof(SceneUiRenderer))] public sealed class SceneUiRendererInspector : Editor
    {
        private bool advanced;
        private int previewIndex;
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            using(new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("channel"),new GUIContent("화면 채널"));
            }
            var renderer=(SceneUiRenderer)target;
            EditorGUILayout.HelpBox("화면을 선택해 미리 본 뒤 하위 Text·Image·Button을 편집하세요. SceneUiControl의 보정값과 RectTransform 편집값을 함께 유지합니다.",MessageType.Info);
            if(renderer.transform.childCount>0)
            {
                var names=new string[renderer.transform.childCount];
                for(int i=0;i<names.Length;i++)names[i]=renderer.transform.GetChild(i).name;
                previewIndex=EditorGUILayout.Popup("미리 볼 화면",Mathf.Clamp(previewIndex,0,names.Length-1),names);
                using(new EditorGUI.DisabledScope(Application.isPlaying))
                {
                    if(GUILayout.Button("선택한 화면 미리 보기"))
                    {
                        Transform chosen=renderer.transform.GetChild(previewIndex);
                        foreach(Transform panel in renderer.transform)
                        {Undo.RecordObject(panel.gameObject,"Preview UI panel");panel.gameObject.SetActive(panel==chosen);}
                        EditorSceneManager.MarkSceneDirty(renderer.gameObject.scene);
                    }
                }
                if(GUILayout.Button("선택한 화면 오브젝트 찾기"))Selection.activeGameObject=renderer.transform.GetChild(previewIndex).gameObject;
            }
            advanced=EditorGUILayout.Foldout(advanced,"고급 · Canvas와 공통 에셋 연결",true);
            if(advanced)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("canvas"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("roundedSprite"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("fallbackFont"));
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
