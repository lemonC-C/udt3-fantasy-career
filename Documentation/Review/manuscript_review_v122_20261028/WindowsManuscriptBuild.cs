#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.UI;
using UDT3.Core;

public static class WindowsManuscriptBuild
{
    const string Evidence="D:/unity/project/UDT3/Review/manuscript_review_v122_20261028/";
    [Serializable] sealed class Audit { public string status; public int manuscripts; public int checks; public string martha,phoebe; public bool userSaveAccess; }
    [Serializable] sealed class Receipt { public string status,output,failure; public int errors,warnings; public double seconds; public bool manuscriptAuditPassed; }
    public static void Release()
    {
        if(File.Exists(Evidence+"windows-build-report.json"))throw new Exception("Fresh evidence required");
        var receipt=new Receipt();
        try {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone required");
            if(Application.companyName!="UDT3_AutomatedAudit" || Application.productName!="C02ResponsibilityConfirm")throw new Exception("Isolated identity required");
            var audit=new Audit();var keys=new HashSet<string>();
            var all=Resources.LoadAll<DialogueSequenceManuscript>("DialogueSequences");
            foreach(var entry in all) {
                if(string.IsNullOrEmpty(entry.targetKey)||!keys.Add(entry.targetKey))throw new Exception("Duplicate/empty sequence identity: "+entry.name);
                if(entry.ValidationError()!=null)throw new Exception(entry.name+": "+entry.ValidationError());
                audit.checks+=2;
            }
            audit.manuscripts=all.Length;
            DialogueSequenceManuscript.Reload();
            var martha=RoutineDialogueDefinition.FromJson(Resources.Load<TextAsset>("RoutineDialogues/MarthaFirstVisit").text);
            string marthaSource=martha.FindNode("N_INNKEEPER_FIRST_VISIT_CLOSE").Lines[0].Text;
            var marthaSequence=DialogueSequenceManuscript.Find("routine:DLG_INNKEEPER_FIRST_VISIT:N_INNKEEPER_FIRST_VISIT_CLOSE:lines:0",marthaSource);
            var phoebe=RoutineDialogueDefinition.FromJson(Resources.Load<TextAsset>("RoutineDialogues/PhoebeFirstVisit").text);
            string phoebeSource=phoebe.FindNode("N_HERBALIST_FIRST_VISIT_OPEN").Lines[0].Text;
            var phoebeSequence=DialogueSequenceManuscript.Find("routine:DLG_HERBALIST_FIRST_VISIT:N_HERBALIST_FIRST_VISIT_OPEN:lines:0",phoebeSource);
            if(marthaSequence==null||marthaSequence.omitted||marthaSequence.pages.Length!=1||marthaSequence.pages[0].text!="마르다는 비어 있는 자리를 보여준 뒤 그릇 정리를 계속한다.")throw new Exception("Martha owner edit not resolved");
            if(phoebeSequence==null||phoebeSequence.omitted||phoebeSequence.pages.Length!=1||phoebeSequence.pages[0].text!="문 가까이에 갓 채집해온 풀 몇 다발이 놓여 있다. 뵈뵈가 뿌리에 묻은 마른 흙을 가볍게 털어낸다.")throw new Exception("Phoebe owner edit not resolved");
            audit.martha=marthaSequence.pages[0].text;audit.phoebe=phoebeSequence.pages[0].text;audit.checks+=2;audit.status="PASS";
            File.WriteAllText(Evidence+"manuscript-integration-audit.json",JsonUtility.ToJson(audit,true));receipt.manuscriptAuditPassed=true;
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";PlayerSettings.bundleVersion="0.1.4-demo.rc5.v122";
            PlayerSettings.runInBackground=false;EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            receipt.output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v122_Manuscripts/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(receipt.output)))throw new Exception("Fresh output required");
            var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=receipt.output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            receipt.status=build.summary.result.ToString();receipt.errors=build.summary.totalErrors;receipt.warnings=build.summary.totalWarnings;receipt.seconds=build.summary.totalTime.TotalSeconds;
            File.WriteAllText(Evidence+"windows-build-report.json",JsonUtility.ToJson(receipt,true));EditorApplication.Exit(build.summary.result==BuildResult.Succeeded?0:1);
        } catch(Exception error) {receipt.status="FAIL";receipt.failure=error.ToString();File.WriteAllText(Evidence+"windows-build-report.json",JsonUtility.ToJson(receipt,true));Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
#endif
