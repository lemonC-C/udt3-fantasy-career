#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.ExplorationPreview;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class ExplorationTilemapReviewEditor
    {
        public const string ScenePath="Assets/_UDT3/Scenes/ExplorationTilemapReview.unity";
        public static void EnsureScene()
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)return;
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("플레이를 종료한 뒤 검토 씬을 만들어 주세요.");
            var prior=SceneManager.GetActiveScene();
            bool isolated=Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="ExplorationTilemapV3020261022";
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,isolated?NewSceneMode.Single:NewSceneMode.Additive);
            try
            {
                var root=new GameObject("탐방 타일맵 · 독립 이동 검토");SceneManager.MoveGameObjectToScene(root,scene);
                var preview=root.AddComponent<ExplorationTilemapPreview>();preview.typography=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new InvalidOperationException("검토 씬을 저장하지 못했습니다.");
            }
            finally{if(!isolated){EditorSceneManager.CloseScene(scene,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}}
        }
        [MenuItem("UDT3/탐방/타일맵 이동 검토본 열기")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)
            {Debug.Log("[UDT3] 편집 중인 씬을 저장한 뒤 검토본을 열어 주세요.");return;}
            EnsureScene();EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
        }
    }
}
#endif
