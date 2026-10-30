#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace UDT3.EditorTools
{
    public static class WebSizeBuildThird
    {
        const string Clone="D:/CodexData/temp/UDT3-Sites-Web-20261019/Project";
        const string Review="D:/unity/project/UDT3/Review/web_size_optimization_20261028";
        const string Output="D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildV122CompactC_20261029";
        [Serializable] public sealed class Receipt
        {
            public string status="STARTED",failure,project,output=Output,startedUtc,finishedUtc;
            public string gameVersion="0.1.4-demo.rc5.v122",textureSubtarget="DXT",compression="Gzip";
            public bool gameplayChanged=false,sourceImagesChanged=false,streamingImplemented=false,built,saveIdentityPreserved;
            public int sceneCount,errors,warnings; public long compressedOutputBytes; public double buildSeconds;
            public string[] scenes,messages; public List<string> restoredBackgrounds=new List<string>();
        }
        static string HashFile(string path){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(path))).Replace("-","").ToLowerInvariant();}
        public static void Execute()
        {
            string root=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode || root!=Clone || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
                throw new InvalidOperationException("Only the owned Web clone in batch WebGL mode is allowed.");
            var receipt=new Receipt{project=root,startedUtc=DateTime.UtcNow.ToString("o")}; int exit=1;
            try
            {
                if(Directory.Exists(Output))throw new InvalidOperationException("Use a fresh output.");
                var baseline=JsonUtility.FromJson<WebSizeBuildSecond.Receipt>(File.ReadAllText(Path.Combine(Review,"build-second-report.json")));
                if(!baseline.built || baseline.errors!=0)throw new InvalidOperationException("Complete second candidate first.");
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                if(scenes.Length!=14 || !scenes.SequenceEqual(baseline.scenes))throw new InvalidOperationException("Scene contract changed.");
                receipt.scenes=scenes;receipt.sceneCount=scenes.Length;
                if(PlayerSettings.companyName!="DefaultCompany" || PlayerSettings.productName!="UDT3" || PlayerSettings.bundleVersion!=receipt.gameVersion)
                    throw new InvalidOperationException("Preserve existing game and save identity.");
                var imports=JsonUtility.FromJson<WebBackgroundImportOptimizer.Report>(File.ReadAllText(Path.Combine(Review,"background-import-report.json")));
                var restore=imports.textures.Where(e=>e.path.Contains("/Prologue/") || e.path.Contains("/CoreEvent/") || e.path.Contains("/Battle/") || e.path.EndsWith("/입구 봄.png",StringComparison.Ordinal)).ToArray();
                if(restore.Length!=9)throw new InvalidOperationException("Restore exactly nine important story/title/combat backgrounds.");
                foreach(var entry in restore)
                {
                    string absolute=Path.Combine(root,entry.path);
                    if(HashFile(absolute)!=entry.sourceSha256Before)throw new InvalidOperationException("Background source changed.");
                    var importer=(TextureImporter)AssetImporter.GetAtPath(entry.path);
                    importer.SetPlatformTextureSettings(JsonUtility.FromJson<TextureImporterPlatformSettings>(entry.platformSettingsBefore));
                    importer.SaveAndReimport();
                    var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(entry.path);
                    if(texture.width!=entry.widthBefore || texture.height!=entry.heightBefore ||
                       JsonUtility.ToJson(importer.GetDefaultPlatformTextureSettings())!=entry.defaultSettingsBefore ||
                       HashFile(absolute)!=entry.sourceSha256Before || AssetDatabase.AssetPathToGUID(entry.path)!=entry.guidBefore)
                        throw new InvalidOperationException("Original background quality/source/default/GUID restoration failed: "+entry.path);
                    receipt.restoredBackgrounds.Add(entry.path);
                }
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
                if(!receipt.built || receipt.errors!=0 || !receipt.saveIdentityPreserved)throw new InvalidOperationException("Build/save identity validation failed.");
                receipt.status="CANDIDATE_BUILT_BROWSER_QA_PENDING";exit=0;
            }
            catch(Exception error){receipt.status="FAILED";receipt.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                receipt.finishedUtc=DateTime.UtcNow.ToString("o");
                File.WriteAllText(Path.Combine(Review,"build-third-report.json"),JsonUtility.ToJson(receipt,true));
                Debug.Log("[Web size C] "+receipt.status+" bytes="+receipt.compressedOutputBytes);
                EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
