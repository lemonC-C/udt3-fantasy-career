#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace UDT3.EditorTools
{
    public static class EnergyBalanceAppliedBuild
    {
        [Serializable] private sealed class Receipt { public string status,output,failure;public int errors,warnings;public double seconds; }
        public static void Execute()
        {
            const string review="D:/unity/project/UDT3/Review/energy_balance_apply_20261031";
            var report=new Receipt();int exit=1;
            string company=PlayerSettings.companyName, product=PlayerSettings.productName,version=PlayerSettings.bundleVersion;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Isolated build project required.");
                foreach(var name in new[]{"applied-data-audit.json","models.json","play-audit.json","applied-route-parity.json"})
                    if(!File.ReadAllText(review+"/"+name).Contains("\"status\": \"PASS\""))throw new InvalidOperationException(name+" must pass before building.");
                report.output="D:/unity/project/UDT3/Builds/UDT3_Energy_Balance_Alpha_20261031/UDT3_Energy_Balance_Alpha.exe";
                if(Directory.Exists(Path.GetDirectoryName(report.output)))throw new InvalidOperationException("Fresh build directory required.");
                PlayerSettings.companyName="UDT3_Internal";PlayerSettings.productName="UDT3_FirstYear_Alpha";
                PlayerSettings.bundleVersion="0.2.0-internal.energy1";
                var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray(),
                    target=BuildTarget.StandaloneWindows64,locationPathName=report.output,
                    options=BuildOptions.None,extraScriptingDefines=new[]{"UDT3_FULL_ALPHA"}
                });
                report.status=result.summary.result.ToString();report.errors=result.summary.totalErrors;
                report.warnings=result.summary.totalWarnings;report.seconds=result.summary.totalTime.TotalSeconds;
                if(result.summary.result!=BuildResult.Succeeded || report.errors!=0)throw new InvalidOperationException("Energy balance alpha build failed.");
                exit=0;
            }
            catch(Exception error){report.status="FAIL";report.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                PlayerSettings.companyName=company;PlayerSettings.productName=product;PlayerSettings.bundleVersion=version;
                File.WriteAllText(review+"/windows-build.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
