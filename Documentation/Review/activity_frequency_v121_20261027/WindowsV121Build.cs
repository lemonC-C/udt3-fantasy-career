#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class WindowsV121Build
{
    const string Evidence="D:/unity/project/UDT3/Review/activity_frequency_v121_20261027/";
    [Serializable] sealed class Receipt { public string status,output; public int errors,warnings; }
    public static void Release()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/') !=
                "D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone batch required.");
            foreach(string name in new[]{"activity_frequency_audit.json","life_frequency_v120_regression.json"})
                if(!File.Exists(Evidence+name)||!File.ReadAllText(Evidence+name).Contains("\"status\": \"PASS\""))
                    throw new Exception("Passing activity and dialogue regression audits required.");
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v121/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Fresh output required.");
            var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
                locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None });
            File.WriteAllText(Evidence+"build_report.json",JsonUtility.ToJson(new Receipt {
                status=build.summary.result.ToString(),output=output,errors=build.summary.totalErrors,warnings=build.summary.totalWarnings },true));
            EditorApplication.Exit(build.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception error){File.WriteAllText(Evidence+"build_failure.txt",error.ToString());EditorApplication.Exit(1);}
    }
}
#endif
