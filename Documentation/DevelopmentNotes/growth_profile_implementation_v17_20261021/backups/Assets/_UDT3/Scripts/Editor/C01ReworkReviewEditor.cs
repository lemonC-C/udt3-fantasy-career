#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Rework;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class C01ReworkReviewEditor
    {
        public const string ScenePath="Assets/_UDT3/Scenes/C01ReworkG2Review.unity";
        const string Folder="Tools/CoreC01Rework_20261017";
        static C01ReworkReviewEditor(){EditorApplication.update+=Requests;}

        public static void EnsureScene()
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)return;
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("플레이 중에 검토 씬을 생성할 수 없습니다.");
            bool isolated=Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="WF03C01";
            var old=SceneManager.GetActiveScene();
            var created=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,isolated?NewSceneMode.Single:NewSceneMode.Additive);
            try
            {
                var camera=new GameObject("G2 Review Camera").AddComponent<Camera>();SceneManager.MoveGameObjectToScene(camera.gameObject,created);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.97f,.96f,.9f);camera.cullingMask=0;
                var root=new GameObject("C01 G2 Review");SceneManager.MoveGameObjectToScene(root,created);
                var ui=root.AddComponent<C01ReworkPlayTest>();
                ui.typography=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                // This schematic review does not render or play the production NPC media.
                ui.npcMedia=null;
                if(ui.typography==null)throw new InvalidOperationException("공용 게임 서체가 없습니다.");
                if(!EditorSceneManager.SaveScene(created,ScenePath))throw new IOException("C01 검토 씬을 저장하지 못했습니다.");
            }
            finally{if(!isolated){if(created.IsValid())EditorSceneManager.CloseScene(created,true);if(old.IsValid()&&old.isLoaded)SceneManager.SetActiveScene(old);}}
        }
        [MenuItem("UDT3/코어이벤트 개편/C01 플레이 검토본 열기")]
        public static void OpenReview()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            EnsureScene();
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)
            {Debug.Log("[UDT3 G2] 현재 편집 중인 씬을 먼저 저장한 뒤 C01 검토본 메뉴를 다시 선택해 주세요.");return;}
            EditorSceneManager.playModeStartScene=null;
            EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            Debug.Log("[UDT3 G2] C01 플레이 검토본을 열었습니다. Play를 누르면 시작 조건 선택 화면이 나옵니다.");
        }
        static void Requests()
        {
            if(Application.isBatchMode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
            string request=Folder+"/open-review.request";
            if(!File.Exists(request))return;
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)return;
            File.Delete(request);OpenReview();
        }
        public static void RequireIsolated()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!="WF03C01")
                throw new InvalidOperationException("WF03 감사와 빌드는 전용 격리 프로젝트에서만 실행합니다.");
        }
        public static void BuildWindowsPlayer()
        {
            RequireIsolated();EnsureScene();
            string output=Argument("-c01BuildPath");
            if(!Path.IsPathRooted(output)||!output.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))throw new ArgumentException("절대 .exe 출력 경로가 필요합니다.");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            string company=PlayerSettings.companyName,product=PlayerSettings.productName;
            try
            {
                PlayerSettings.companyName="UDT3_Review";PlayerSettings.productName="C01_G2";
                PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
                PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
                PlayerSettings.runInBackground=true;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
                var result=new BuildReceipt{status=report.summary.result.ToString(),output=output,bytes=(long)report.summary.totalSize,errors=report.summary.totalErrors,warnings=report.summary.totalWarnings,scene=ScenePath};
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(output),"build-receipt.json"),JsonUtility.ToJson(result,true));
                if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("C01 G2 플레이어 빌드 실패: "+report.summary.result);
                Debug.Log("[UDT3 G2] WINDOWS BUILD PASS | "+output+" | "+result.bytes+" bytes");
            }
            finally{PlayerSettings.companyName=company;PlayerSettings.productName=product;AssetDatabase.SaveAssets();}
        }
        [Serializable]class BuildReceipt{public string status,output,scene;public long bytes;public int errors,warnings;}
        static string Argument(string key){var args=Environment.GetCommandLineArgs();for(int i=0;i+1<args.Length;i++)if(args[i]==key)return args[i+1];return "";}
    }
}
#endif
