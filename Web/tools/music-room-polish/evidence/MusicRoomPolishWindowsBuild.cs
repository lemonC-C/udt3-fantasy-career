#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MusicRoomPolishWindowsBuild
{
    const string Review="D:/unity/project/UDT3/Review/music_room_polish_20261029";
    [Serializable] sealed class Receipt { public string status,output,failure; public int errors,warnings; public double seconds; }
    public static void Execute()
    {
        var proof=new Receipt(); int exit=1;
        try {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new InvalidOperationException("Owned isolated build clone required");
            if(Application.companyName!="UDT3_AutomatedAudit" || Application.productName!="C02ResponsibilityConfirm")
                throw new InvalidOperationException("Isolated audit identity required");
            string audit=File.ReadAllText(Path.Combine(Review,"music-room-polish-play-audit.json"));
            if(!audit.Contains("\"status\": \"PASS\"")) throw new InvalidOperationException("Music room play audit must pass before release");
            proof.output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v122_MusicRoomPolish/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(proof.output)))throw new InvalidOperationException("Fresh build output required");
            PlayerSettings.companyName="DefaultCompany"; PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.2-demo.rc5.v122";
            PlayerSettings.runInBackground=false;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                locationPathName=proof.output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None });
            proof.status=report.summary.result.ToString(); proof.errors=report.summary.totalErrors;
            proof.warnings=report.summary.totalWarnings;proof.seconds=report.summary.totalTime.TotalSeconds;
            if(report.summary.result!=BuildResult.Succeeded || proof.errors!=0)throw new InvalidOperationException("Windows build failed");
            exit=0;
        } catch(Exception error) {proof.status="FAIL";proof.failure=error.ToString();Debug.LogException(error);}
        finally {
            // The disposable clone remains an isolated audit project after packaging.
            PlayerSettings.companyName="UDT3_AutomatedAudit";PlayerSettings.productName="C02ResponsibilityConfirm";
            File.WriteAllText(Path.Combine(Review,"windows-build-report.json"),JsonUtility.ToJson(proof,true));
            EditorApplication.Exit(exit);
        }
    }
}
#endif
