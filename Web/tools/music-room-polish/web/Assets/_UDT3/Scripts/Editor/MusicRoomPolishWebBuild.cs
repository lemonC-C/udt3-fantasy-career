#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.UI;
using Object = UnityEngine.Object;

namespace UDT3.EditorTools
{
    // A reviewed additive rebuild of the already-transformed demo. Never extracts media again.
    public static class MusicRoomPolishWebBuild
    {
        const string Clone="D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive";
        const string Review="D:/unity/project/UDT3/Review/music_room_polish_20261029";
        const string OldReview="D:/unity/project/UDT3/Review/web_progressive_start_20261029";
        const string Output="D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildMusicRoomPolish_20261029";
        const string Previous="D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildMusicRoom_20261029";
        const string Media="D:/CodexData/temp/UDT3-Sites-Web-20261019/ProgressiveMedia_20261029";
        const string ManifestPath="Assets/_UDT3/Resources/WebProgressiveMediaManifest.asset";
        const string CatalogPath="Assets/_UDT3/Resources/MusicRoomCatalog.asset";
        const string OriginalHelperSha="7c7d951c889c5ff47b35b67147e4d282150ae276fbb30a3b9439390fabada607";
        const string OriginalRetrySha="2570c99600a073fd79e133b13c76c1a15fa05eb8ae379db1a356ff8d2e43eeef";
        const string OldFrozenSha="796ff354dcb14263fcbd6d39f712a14fe6d3caeffc48c319d83e833b46303ace";
        const string TransformSha="47afc19c538481a76da9672b73807aad24f3fcf7fea8410588ee2bb0afeeacec";
        const string PreviousMusicHelperSha="12f5748083596a7e7930e7c22f5033a15db565af26c9f74f0139dfe52059e8a0";
        const string UnchangedCatalogSha="7e092b8f0fdb771adfd644b0069f9b8a1a729ad4b423698b521502eee6722c5f";
        const string LocalTitleGuid="c54aa4ffbe5304a43b81f9de0dc9dfc1";
        static readonly string[] ExpectedScenes={
            "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity","Assets/_UDT3/Scenes/GameFlow/01_Title.unity",
            "Assets/_UDT3/Scenes/GameFlow/02_CharacterCreation.unity","Assets/_UDT3/Scenes/GameFlow/03_Prologue.unity",
            "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity","Assets/_UDT3/Scenes/InGame/10_Home.unity",
            "Assets/_UDT3/Scenes/InGame/11_Visit.unity","Assets/_UDT3/Scenes/InGame/12_Results.unity",
            "Assets/_UDT3/Scenes/InGame/13_CoreEvents.unity","Assets/_UDT3/Scenes/InGame/14_Combat.unity",
            "Assets/_UDT3/Scenes/InGame/15_Exploration.unity","Assets/_UDT3/Scenes/InGame/16_Quests.unity",
            "Assets/_UDT3/Scenes/InGame/17_SeasonEvents.unity","Assets/_UDT3/Scenes/InGame/18_ReturnEvents.unity"
        };
        [Serializable] public sealed class ReviewedFile {public string path,sha256,beforeSha256,reason;}
        [Serializable] public sealed class ReviewedInputs
        {
            public string clone,catalogPath,catalogSha256;
            public List<ReviewedFile> files=new List<ReviewedFile>();
            public string[] reviewedSerializedAdditions=Array.Empty<string>();
        }
        [Serializable] public sealed class Proof
        {
            public string status="STARTED",failure,output=Output,startedUtc,finishedUtc;
            public string inputSha256,originalHelperSha,originalRetrySha,oldFrozenSha,transformSha,manifestSha,catalogSha,wireManifestSha;
            public int originalFrozenFiles,reviewedFiles,reviewedSerializedAdditions,mediaFiles,protectedOwners,catalogTracks;
            public bool preflightPassed,postflightPassed,extractionSkipped=true,bundlesUnchanged,saveIdentityPreserved;
        }
        public static void Execute()
        {
            Directory.CreateDirectory(Review);
            var proof=new Proof{startedUtc=DateTime.UtcNow.ToString("o")};
            ProgressiveWebBuild.Receipt receipt=null;int exit=1;
            try
            {
                string project=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
                Require(Application.isBatchMode && project==Clone && EditorUserBuildSettings.activeBuildTarget==BuildTarget.WebGL,"Restricted to the existing owned transformed WebGL clone.");
                Require(!Directory.Exists(Output),"Output must be fresh; preserve previous builds.");
                Require(Sha(Full("Assets/_UDT3/Scripts/Editor/MusicRoomWebBuild.cs"))==PreviousMusicHelperSha,"Previous music-room helper changed.");
                Require(Sha(Full(CatalogPath))==UnchangedCatalogSha,"Music catalogue changed outside the polish scope.");
                proof.originalHelperSha=Sha(Full("Assets/_UDT3/Scripts/Editor/ProgressiveWebBuild.cs"));
                proof.originalRetrySha=Sha(Full("Assets/_UDT3/Scripts/Editor/ProgressiveWebBuildRetry.cs"));
                Require(proof.originalHelperSha==OriginalHelperSha && proof.originalRetrySha==OriginalRetrySha,"Original extraction or retry helper changed.");
                string oldFrozenPath=Path.Combine(OldReview,"progressive-retry-frozen-inputs.json");
                string transformPath=Path.Combine(OldReview,"progressive-transform-report.json");
                proof.oldFrozenSha=Sha(oldFrozenPath);proof.transformSha=Sha(transformPath);
                Require(proof.oldFrozenSha==OldFrozenSha && proof.transformSha==TransformSha,"Original frozen provenance changed.");
                var frozen=JsonUtility.FromJson<ProgressiveWebBuildRetry.FrozenInputs>(File.ReadAllText(oldFrozenPath));
                Require(frozen!=null && frozen.clone==Clone && frozen.helperSha==OriginalHelperSha && frozen.transformSha==TransformSha,"Invalid original frozen inputs.");
                receipt=JsonUtility.FromJson<ProgressiveWebBuild.Receipt>(File.ReadAllText(transformPath));
                Require(receipt!=null && receipt.status=="TRANSFORM_PASS" && receipt.project==Clone && receipt.sourceMediaUnchanged && receipt.nonMediaSerializedValuesPreserved && receipt.selectedMediaAbsentFromBase,"Original transform did not pass.");
                string inputPath=Path.Combine(Review,"music-room-polish-build-inputs.json");proof.inputSha256=Sha(inputPath);
                var input=JsonUtility.FromJson<ReviewedInputs>(File.ReadAllText(inputPath));
                Require(input!=null && input.clone==Clone && input.catalogPath==CatalogPath,"Invalid music input scope.");
                var manifest=AssetDatabase.LoadAssetAtPath<WebProgressiveMediaManifest>(ManifestPath);
                Require(manifest!=null,"Progressive registry missing.");
                proof.manifestSha=Sha(Full(ManifestPath));proof.catalogSha=Sha(Full(CatalogPath));
                proof.wireManifestSha=Sha(Path.Combine(Previous,"progressive-media.json"));
                Check(input,frozen,receipt,manifest,proof);proof.preflightPassed=true;
                PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3";PlayerSettings.bundleVersion=receipt.gameVersion;
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;PlayerSettings.WebGL.decompressionFallback=true;
                PlayerSettings.WebGL.template="APPLICATION:Default";PlayerSettings.WebGL.dataCaching=true;PlayerSettings.WebGL.showDiagnostics=false;
                PlayerSettings.WebGL.debugSymbolMode=WebGLDebugSymbolMode.Off;PlayerSettings.stripEngineCode=true;
                PlayerSettings.defaultWebScreenWidth=1920;PlayerSettings.defaultWebScreenHeight=1080;
                receipt.output=Output;receipt.startedUtc=proof.startedUtc;receipt.status="MUSIC_ROOM_POLISH_BUILD";receipt.built=false;receipt.failure="";
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=ExpectedScenes,locationPathName=Output,target=BuildTarget.WebGL,subtarget=(int)WebGLTextureSubtarget.DXT,options=BuildOptions.None});
                Require(report!=null,"BuildPipeline returned no report.");
                receipt.built=report.summary.result==BuildResult.Succeeded;receipt.errors=(int)report.summary.totalErrors;receipt.warnings=(int)report.summary.totalWarnings;
                receipt.buildSeconds=report.summary.totalTime.TotalSeconds;
                receipt.messages=report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Warning || m.type==LogType.Error || m.type==LogType.Exception).Select(m=>m.type+": "+m.content).ToArray();
                Require(receipt.built && receipt.errors==0,"Music room WebGL build failed.");
                Check(input,frozen,receipt,manifest,proof);
                Require(Sha(inputPath)==proof.inputSha256 && Sha(Full(ManifestPath))==proof.manifestSha && Sha(Full(CatalogPath))==proof.catalogSha,"Reviewed registry or inputs changed during build.");
                proof.postflightPassed=true;
                foreach(var group in receipt.groups)
                {
                    string source=Path.Combine(Media,group.file),target=Path.Combine(Output,group.file);
                    Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(source,target,false);
                    Require(Sha(target)==group.sha256,"Copied media bundle changed: "+group.id);
                }
                File.Copy(Path.Combine(Previous,"progressive-media.json"),Path.Combine(Output,"progressive-media.json"),false);
                Require(Sha(Path.Combine(Output,"progressive-media.json"))==proof.wireManifestSha,"Wire manifest changed.");proof.bundlesUnchanged=true;
                receipt.baseBytes=Directory.GetFiles(Path.Combine(Output,"Build")).Sum(p=>new FileInfo(p).Length);
                receipt.remoteBytes=receipt.groups.Sum(g=>g.bytes);receipt.startupBytes=receipt.baseBytes+receipt.groups.Where(g=>g.id=="prologue").Sum(g=>g.bytes);
                receipt.saveIdentityPreserved=proof.saveIdentityPreserved=PlayerSettings.companyName=="DefaultCompany" && PlayerSettings.productName=="UDT3" && PlayerSettings.bundleVersion=="0.1.4-demo.rc5.v122";
                Require(proof.saveIdentityPreserved,"Game save identity or version changed.");
                receipt.status=proof.status="BUILD_PASS_BROWSER_QA_PENDING";exit=0;
            }
            catch(Exception error){proof.status="FAILED";proof.failure=error.ToString();if(receipt!=null){receipt.status="FAILED";receipt.failure=proof.failure;}Debug.LogException(error);}
            finally
            {
                proof.finishedUtc=DateTime.UtcNow.ToString("o");File.WriteAllText(Path.Combine(Review,"music-room-polish-web-build-proof.json"),JsonUtility.ToJson(proof,true));
                if(receipt!=null){receipt.finishedUtc=proof.finishedUtc;File.WriteAllText(Path.Combine(Review,"music-room-polish-web-build-report.json"),JsonUtility.ToJson(receipt,true));}
                Debug.Log("[MusicRoomPolishWebBuild] "+proof.status+" base="+(receipt?.baseBytes??0));EditorApplication.Exit(exit);
            }
        }
        static void Check(ReviewedInputs input,ProgressiveWebBuildRetry.FrozenInputs frozen,ProgressiveWebBuild.Receipt receipt,WebProgressiveMediaManifest manifest,Proof proof)
        {
            // Invoke the immutable earlier guard, preserving all 2,456 frozen serialized values,
            // 145 remote source media, owner fingerprints, scene order and base exclusions.
            var oldProof=new ProgressiveWebBuildRetry.RetryProof();
            typeof(ProgressiveWebBuildRetry).GetMethod("Check",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{frozen,receipt,manifest,oldProof});
            proof.originalFrozenFiles=oldProof.frozenFiles;proof.mediaFiles=oldProof.mediaFiles;proof.protectedOwners=oldProof.protectedOwners;
            var files=new Dictionary<string,ReviewedFile>(StringComparer.Ordinal);
            foreach(var file in input.files)
            {
                Require(file!=null && !string.IsNullOrEmpty(file.path) && file.path.StartsWith("Assets/",StringComparison.Ordinal) && !file.path.Contains("..") && !file.path.Contains('\\') && !files.ContainsKey(file.path),"Invalid or duplicate reviewed file.");
                Require(Sha(Full(file.path))==file.sha256,"Reviewed source changed: "+file.path);files.Add(file.path,file);
            }
            var requiredSources=Directory.GetFiles(Path.Combine(Clone,"Assets"),"*",SearchOption.AllDirectories).Where(p=>p.EndsWith(".cs",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".jslib",StringComparison.OrdinalIgnoreCase)||Path.GetFileName(p)=="link.xml").Select(Relative).ToArray();
            Require(requiredSources.All(files.ContainsKey),"An active source or Web bridge is absent from the reviewed snapshot.");
            var oldPaths=new HashSet<string>(frozen.files.Select(f=>f.path),StringComparer.Ordinal);
            var additions=Directory.GetFiles(Path.Combine(Clone,"Assets"),"*",SearchOption.AllDirectories).Where(IsSerialized).Select(Relative).Where(p=>!oldPaths.Contains(p)).OrderBy(p=>p,StringComparer.Ordinal).ToArray();
            var expected=input.reviewedSerializedAdditions.OrderBy(p=>p,StringComparer.Ordinal).ToArray();
            Require(expected.Distinct(StringComparer.Ordinal).Count()==expected.Length && additions.SequenceEqual(expected),"Unexpected serialized additions; review the exact delta.");
            Require(additions.All(files.ContainsKey) && files.ContainsKey(CatalogPath) && input.catalogSha256==Sha(Full(CatalogPath)),"Additive assets lack reviewed hashes.");
            // The only locally referenced song is the already-local title song. All other songs
            // resolve by identifier from existing media leases; absent demo songs remain locked.
            var catalog=AssetDatabase.LoadMainAssetAtPath(CatalogPath);Require(catalog!=null,"Music catalogue missing.");
            var serialized=new SerializedObject(catalog);var iterator=serialized.GetIterator();int tracks=0;
            while(iterator.Next(true))if(iterator.propertyType==SerializedPropertyType.ObjectReference && iterator.objectReferenceValue is AudioClip clip)
                Require(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(clip))==LocalTitleGuid,"A music room reference would restore remote or unused audio to the base.");
            var field=catalog.GetType().GetField("tracks");if(field!=null && field.GetValue(catalog) is System.Collections.ICollection list)tracks=list.Count;
            Require(tracks>0,"Empty music catalogue.");proof.catalogTracks=tracks;proof.reviewedFiles=files.Count;proof.reviewedSerializedAdditions=additions.Length;
            Require(EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).SequenceEqual(ExpectedScenes),"Scene order changed.");
        }
        static bool IsSerialized(string path){string extension=Path.GetExtension(path).ToLowerInvariant();return extension==".meta"||extension==".asset"||extension==".mat"||extension==".unity";}
        static string Relative(string path)=>path.Substring(Clone.Length+1).Replace('\\','/');
        static string Full(string path)=>Path.Combine(Clone,path);
        static string Sha(string path){using(var stream=File.OpenRead(path))using(var hash=SHA256.Create())return string.Concat(hash.ComputeHash(stream).Select(b=>b.ToString("x2")));}
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    }
}
#endif
