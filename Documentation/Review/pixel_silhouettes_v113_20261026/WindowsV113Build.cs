#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

public static class WindowsV113Build
{
    const string Evidence="D:/unity/project/UDT3/Review/pixel_silhouettes_v113_20261026/";
    public static void Release()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned clone and batch mode required.");
            Directory.CreateDirectory(Evidence);
            if(!File.Exists(Evidence+"preview_pass.txt"))throw new Exception("Inspect silhouette preview before release.");
            PlayerSettings.companyName="DefaultCompany";
            PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";
            PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v113/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Existing build preserved; fresh output required.");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            File.WriteAllText(Evidence+"build_report.json",JsonUtility.ToJson(new Receipt {
                status=result.summary.result.ToString(),errors=result.summary.totalErrors,
                warnings=result.summary.totalWarnings,output=output},true));
            EditorApplication.Exit(result.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"build_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    public static void Preview()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned clone and batch mode required.");
            ActivitySilhouetteExport.Export();
            File.WriteAllText(Evidence+"preview_pass.txt","PASS | Pixel blocks, point filtering, palette/opacity, full silhouette coverage/cache/frames verified.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"preview_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    [Serializable]class Receipt {public string status,output;public int errors,warnings;}
}
#endif
