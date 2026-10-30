#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class CoreReturnBuild
    {
        const string Review="D:/unity/project/UDT3/Review/c02_return_20261030";
        [Serializable] sealed class Receipt { public string status,output,failure; public int errors,warnings; public double seconds; }
        public static void Execute()
        {
            var proof=new Receipt();int exit=1;
            string company=PlayerSettings.companyName,product=PlayerSettings.productName,version=PlayerSettings.bundleVersion;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Owned audit project required.");
                if(!File.ReadAllText(Review+"/first-year-play.json").Contains("\"status\": \"PASS\""))throw new InvalidOperationException("First-year play must pass.");
                if(!File.ReadAllText(Review+"/owner-return-result.json").Contains("\"status\": \"PASS\""))throw new InvalidOperationException("UI regression must pass.");
                FullReleaseAlphaContracts.Execute();
                proof.output="D:/unity/project/UDT3/Builds/UDT3_FirstYear_Alpha3_20261030/UDT3_FirstYear_Alpha.exe";
                if(Directory.Exists(Path.GetDirectoryName(proof.output)))throw new InvalidOperationException("Fresh output required.");
                PlayerSettings.companyName="UDT3_Internal";PlayerSettings.productName="UDT3_FirstYear_Alpha";
                PlayerSettings.bundleVersion="0.2.0-internal.alpha3";
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                    target=BuildTarget.StandaloneWindows64,locationPathName=proof.output,
                    options=BuildOptions.None,extraScriptingDefines=new[]{"UDT3_FULL_ALPHA"}});
                proof.status=report.summary.result.ToString();proof.errors=report.summary.totalErrors;
                proof.warnings=report.summary.totalWarnings;proof.seconds=report.summary.totalTime.TotalSeconds;
                if(report.summary.result!=BuildResult.Succeeded || proof.errors!=0)throw new InvalidOperationException("Build failed.");
                exit=0;
            }
            catch(Exception e){proof.status="FAIL";proof.failure=e.ToString();Debug.LogException(e);}
            finally{
                PlayerSettings.companyName=company;PlayerSettings.productName=product;PlayerSettings.bundleVersion=version;
                File.WriteAllText(Review+"/windows-build.json",JsonUtility.ToJson(proof,true));EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
