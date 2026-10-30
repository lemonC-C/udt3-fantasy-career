#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Rework.DirectAbility;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class C01DirectReviewEditor
    {
        public const string ScenePath="Assets/_UDT3/Scenes/C01DirectAbilityReview.unity";
        public static void EnsureScene()
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)return;
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("플레이 중 검토 씬을 만들 수 없습니다.");
            bool isolated=Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="WF03C01";
            var prior=SceneManager.GetActiveScene();
            var created=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,isolated?NewSceneMode.Single:NewSceneMode.Additive);
            try
            {
                var camera=new GameObject("검토 카메라").AddComponent<Camera>();SceneManager.MoveGameObjectToScene(camera.gameObject,created);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=0;camera.gameObject.AddComponent<AudioListener>();
                var root=new GameObject("C01 · 능력 직접 사용");SceneManager.MoveGameObjectToScene(root,created);
                var view=root.AddComponent<C01DirectReviewView>();
                view.typography=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                view.background=Sprite("Assets/_UDT3/Art/BG/CoreEvent/c01.png");
                view.gaius=Sprite("Assets/_UDT3/Art/NPC/DemoPastelLine_20261011/Gaio/Gaio_01_Normal.png");
                view.uriah=Sprite("Assets/_UDT3/Art/NPC/Friends16/Uriya/normal.png");
                view.deborah=Sprite("Assets/_UDT3/Art/NPC/Friends16/Deborah/normal.png");
                view.timothy=Sprite("Assets/_UDT3/Art/NPC/Friends16/Timothy/normal.png");
                var catalogs=AssetDatabase.FindAssets("t:NpcMediaCatalog");
                foreach(var id in catalogs)
                {
                    var catalog=AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(AssetDatabase.GUIDToAssetPath(id));
                    var entry=catalog?.Find("NPC_COACHMAN");if(entry?.backgroundSprite!=null){view.lifeBackground=entry.backgroundSprite;break;}
                }
                if(view.typography==null||view.background==null||view.gaius==null||view.uriah==null||view.deborah==null||view.timothy==null)
                    throw new InvalidOperationException("공통 서체·배경·데모 인물 이미지가 없습니다.");
                C01DirectPresentation.Load();
                if(!EditorSceneManager.SaveScene(created,ScenePath))throw new IOException("직접 사용 검토 씬을 저장하지 못했습니다.");
            }
            finally
            {
                if(!isolated){if(created.IsValid())EditorSceneManager.CloseScene(created,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
            }
        }
        static Sprite Sprite(string path)=>AssetDatabase.LoadAssetAtPath<Sprite>(path);
        [MenuItem("UDT3/코어이벤트 개편/C01 능력 직접 사용 검토본 열기")]
        public static void OpenReview()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)
            {Debug.Log("[UDT3 Direct C01] 편집 중인 씬을 저장한 뒤 다시 열어 주세요.");return;}
            EnsureScene();EditorSceneManager.playModeStartScene=null;EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
        }
        public static void BuildWindowsPlayer()
        {
            C01ReworkReviewEditor.RequireIsolated();EnsureScene();
            string output=Argument("-c01DirectBuildPath");
            if(!Path.IsPathRooted(output)||!output.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))throw new ArgumentException("절대 exe 출력 경로가 필요합니다.");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            string company=PlayerSettings.companyName,product=PlayerSettings.productName;
            try
            {
                PlayerSettings.companyName="UDT3_Review";PlayerSettings.productName="C01_DirectAbility";
                PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
                var receipt=new BuildReceipt{status=report.summary.result.ToString(),output=output,bytes=(long)report.summary.totalSize,errors=report.summary.totalErrors,warnings=report.summary.totalWarnings,scene=ScenePath};
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(output),"build-receipt.json"),JsonUtility.ToJson(receipt,true));
                if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("직접 사용 검토본 빌드 실패: "+report.summary.result);
            }
            finally{PlayerSettings.companyName=company;PlayerSettings.productName=product;AssetDatabase.SaveAssets();}
        }
        [Serializable] sealed class BuildReceipt{public string status,output,scene;public long bytes;public int errors,warnings;}
        static string Argument(string key){var args=Environment.GetCommandLineArgs();for(int i=0;i+1<args.Length;i++)if(args[i]==key)return args[i+1];return "";}
    }
}
#endif
