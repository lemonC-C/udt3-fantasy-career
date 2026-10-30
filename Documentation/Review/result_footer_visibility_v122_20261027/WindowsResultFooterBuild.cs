#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.EditorTools;

public static class WindowsResultFooterBuild
{
    const string Evidence="D:/unity/project/UDT3/Review/result_footer_visibility_v122_20261027/";
    [Serializable] sealed class Receipt {public string status,output,failure;public int errors,warnings;public double seconds;public bool activityDayAuditPassed;}
    public static void Release()
    {
        if(File.Exists(Evidence+"windows-build-report.json"))
        {Debug.LogError("Fresh result footer build evidence required");EditorApplication.Exit(1);return;}
        var receipt=new Receipt();
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned audit clone batch required");
            if(Application.companyName!="UDT3_AutomatedAudit" || Application.productName!="C02ResponsibilityConfirm")
                throw new Exception("Isolated audit identity required");
            // Run the existing pure date/frame/XP audit; no dialogue render or player data access.
            ActivityDayPresentationAudit.Execute();
            receipt.activityDayAuditPassed=true;
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.3-demo.rc5.v122";PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            receipt.output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v122_ResultFooter/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(receipt.output)))throw new Exception("Fresh result footer output required");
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
