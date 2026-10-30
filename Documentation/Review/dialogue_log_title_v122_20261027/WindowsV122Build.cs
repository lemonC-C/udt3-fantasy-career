#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.EditorTools;

public static class WindowsV122Build
{
    const string Evidence="D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027/";
    [Serializable] sealed class Receipt {public string status,output,failure;public int errors,warnings;public double seconds;}
    public static void Release()
    {
        var receipt=new Receipt();
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned audit clone batch required");
            if(Application.companyName!="UDT3_AutomatedAudit" || Application.productName!="C02ResponsibilityConfirm")
                throw new Exception("Isolated audit save identity required before checks");
            TitleArtworkAudit.Execute();
            DialogueLogV122Audit.Execute();
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5.v122";PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            receipt.output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v122/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(receipt.output)))throw new Exception("Fresh v122 output required");
            var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
                locationPathName=receipt.output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            receipt.status=build.summary.result.ToString();receipt.errors=build.summary.totalErrors;receipt.warnings=build.summary.totalWarnings;
            receipt.seconds=build.summary.totalTime.TotalSeconds;
            File.WriteAllText(Evidence+"windows-build-report.json",JsonUtility.ToJson(receipt,true));
            EditorApplication.Exit(build.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception error)
        {
            receipt.status="FAIL";receipt.failure=error.ToString();
            File.WriteAllText(Evidence+"windows-build-report.json",JsonUtility.ToJson(receipt,true));
            Debug.LogException(error);EditorApplication.Exit(1);
        }
    }
}
#endif
