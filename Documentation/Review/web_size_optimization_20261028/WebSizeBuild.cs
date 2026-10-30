#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UDT3.EditorTools
{
    public static class WebSizeBuild
    {
        const string Clone = "D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string Review = "D:/unity/project/UDT3/Review/web_size_optimization_20261028";
        const string Output = "D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildV122Compact_20261028";
        [Serializable] public sealed class Receipt
        {
            public string status="STARTED",failure,project,output=Output,unityVersion,startedUtc,finishedUtc;
            public string gameVersion="0.1.4-demo.rc5.v122",company="DefaultCompany",product="UDT3";
            public string textureSubtarget="DXT",compression="Gzip",pruneStatus,importStatus;
            public bool gameplayChanged=false,sourceImagesChanged=false,streamingImplemented=false;
            public bool built,saveIdentityPreserved;public int sceneCount,errors,warnings,compressedTextureCount,prunedReferences;
            public long compressedOutputBytes;public double buildSeconds;public string[] scenes,messages;
        }
        public static void Execute()
        {
            string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode || root!=Clone || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
                throw new InvalidOperationException("Only the owned disposable Web clone in batch WebGL mode is allowed.");
            var receipt=new Receipt{project=root,unityVersion=Application.unityVersion,startedUtc=DateTime.UtcNow.ToString("o")};
            int exit=1;
            try
            {
                if(Directory.Exists(Output))throw new InvalidOperationException("Use a fresh output; never overwrite a previous build.");
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                if(scenes.Length!=14)throw new InvalidOperationException("Keep the existing fourteen-scene registration contract.");
                receipt.scenes=scenes;receipt.sceneCount=scenes.Length;
                PlayerSettings.companyName=receipt.company;PlayerSettings.productName=receipt.product;
                PlayerSettings.bundleVersion=receipt.gameVersion;
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback=true;
                PlayerSettings.WebGL.template="APPLICATION:Default";
                PlayerSettings.WebGL.showDiagnostics=false;
                PlayerSettings.WebGL.debugSymbolMode=WebGLDebugSymbolMode.Off;
                PlayerSettings.WebGL.dataCaching=true;
                PlayerSettings.stripEngineCode=true;
                PlayerSettings.defaultWebScreenWidth=1920;PlayerSettings.defaultWebScreenHeight=1080;
                var pruned=DemoMediaPruner.Apply();receipt.pruneStatus=pruned.status;receipt.prunedReferences=pruned.changes.Count;
                var optimized=WebMediaImportOptimizer.Apply();receipt.importStatus=optimized.status;receipt.compressedTextureCount=optimized.changedTextureCount;
                if(!pruned.manuscriptsUnchanged || !pruned.pastureBattlePreserved || !optimized.allDimensionsUnchanged || !optimized.sourceFilesUnchanged)
                    throw new InvalidOperationException("Protected demo media or source images changed.");
                SitesGameplayTelemetryBridgeAudit.Execute();
                Directory.CreateDirectory(Output);
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=Output,target=BuildTarget.WebGL,
                    subtarget=(int)WebGLTextureSubtarget.DXT,options=BuildOptions.None});
                if(report==null)throw new InvalidOperationException("No build report returned.");
                receipt.built=report.summary.result==BuildResult.Succeeded;
                receipt.errors=(int)report.summary.totalErrors;receipt.warnings=(int)report.summary.totalWarnings;
                receipt.buildSeconds=report.summary.totalTime.TotalSeconds;
                receipt.messages=report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Warning || m.type==LogType.Error || m.type==LogType.Exception).Select(m=>m.type+": "+m.content).ToArray();
                receipt.compressedOutputBytes=Directory.GetFiles(Path.Combine(Output,"Build")).Sum(p=>new FileInfo(p).Length);
                receipt.saveIdentityPreserved=PlayerSettings.companyName=="DefaultCompany" && PlayerSettings.productName=="UDT3";
                if(!receipt.built || receipt.errors!=0 || !receipt.saveIdentityPreserved || !File.Exists(Path.Combine(Output,"index.html")))
                    throw new InvalidOperationException("Build or save identity validation failed.");
                receipt.status="CANDIDATE_BUILT_BROWSER_QA_PENDING";exit=0;
            }
            catch(Exception error){receipt.status="FAILED";receipt.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                receipt.finishedUtc=DateTime.UtcNow.ToString("o");Directory.CreateDirectory(Review);
                File.WriteAllText(Path.Combine(Review,"build-report.json"),JsonUtility.ToJson(receipt,true));
                Debug.Log("[Web size] "+receipt.status+" bytes="+receipt.compressedOutputBytes+" textures="+receipt.compressedTextureCount);
                EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
