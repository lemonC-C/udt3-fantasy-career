#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsV120Build
{
    const string Evidence="D:/unity/project/UDT3/Review/life_frequency_v120_20261027/";
    [Serializable] sealed class Receipt { public string status,output; public int errors,warnings; }
    public static void Release()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/') !=
                "D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone batch required.");
            if(!File.Exists(Evidence+"frequency_audit.json") || !File.ReadAllText(Evidence+"frequency_audit.json").Contains("\"status\": \"PASS\""))
                throw new Exception("Passing frequency integration audit required.");
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v120/UDT3Demo_RC5.exe";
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
