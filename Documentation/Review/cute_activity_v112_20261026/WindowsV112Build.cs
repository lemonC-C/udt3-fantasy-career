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

public static class WindowsV112Build
{
    const string Evidence="D:/unity/project/UDT3/Review/cute_activity_v112_20261026/";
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
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v112/UDT3Demo_RC5.exe";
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
            AuditScope();
            ActivityExecutionVarietyAudit.Export();
            AuditCompactText();
            ActivitySilhouetteExport.Export();
            File.WriteAllText(Evidence+"preview_pass.txt","PASS | Menu scope preserved; varied daily prose and combined completion text fit; silhouette coverage/cache/frames verified.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"preview_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    static void AuditScope()
    {
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        catalog.Validate();
        var review=JsonUtility.FromJson<CopyReview>(File.ReadAllText("D:/unity/project/UDT3/Review/activity_refresh_v110_20261026/copy_review.json"));
        if(review.activities.Count!=27)throw new Exception("Expected 27 activity copy records.");
        var changed=new HashSet<string>();
        foreach(var row in review.activities)
        {
            var card=catalog.FindCard(row.activityId);
            if(card==null || card.Description!=row.current.description || card.ExecutionDescription!=row.proposed.description)
                throw new Exception("Menu/execution copy scope mismatch: "+row.activityId);
            changed.Add(row.activityId);
        }
        foreach(var card in catalog.Cards)
            if(!changed.Contains(card.ActivityId.Value) && card.ExecutionDescription!=card.Description)
                throw new Exception("Unexpected override for unchanged activity: "+card.ActivityId.Value);
        var clone=UnityEngine.Object.Instantiate(catalog);
        try
        {
            using(var serialized=new SerializedObject(clone))
            {
                var card=serialized.FindProperty("cards").GetArrayElementAtIndex(0);
                foreach(string value in new[]{"","   "})
                {
                    card.FindPropertyRelative("executionDescription").stringValue=value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    if(clone.Cards[0].ExecutionDescription!=clone.Cards[0].Description)
                        throw new Exception("Legacy/empty execution description fallback failed.");
                }
            }
        }
        finally{UnityEngine.Object.DestroyImmediate(clone);}
        File.WriteAllText(Evidence+"copy_scope_audit.txt","PASS | 27 original menu introductions restored; 27 revised execution lines isolated; unchanged activities and legacy-empty fallback preserved.");
    }
    [Serializable]class CopyReview {public List<CopyRow> activities;}
    [Serializable]class CopyRow {public string activityId;public CopyVariant current,proposed;}
    [Serializable]class CopyVariant {public string description;}
    static void AuditCompactText()
    {
        var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        float titleWidth=490-24;
        var style=new GUIStyle {font=fonts.InterfaceFont,fontSize=16,fontStyle=FontStyle.Bold,wordWrap=true};
        int activities=0,descriptions=0;float maximum=0;
        foreach(var card in catalog.Cards)
        {
            if(card.ModeId.Value!="TRAIN_SELF" && card.ModeId.Value!="WORK" && card.ModeId.Value!="LEARN")continue;
            activities++;
            style.fontSize=16;style.fontStyle=FontStyle.Bold;
            if(style.CalcHeight(new GUIContent(card.DisplayName),titleWidth)>25.01f)
                throw new Exception("Activity title does not fit compact panel: "+card.ActivityId.Value);
            var texts=new List<string>{card.ExecutionDescription};
            texts.AddRange(card.ExecutionVariants);
            if(card.ResultDefinition!=null)
            {
                if(!string.IsNullOrEmpty(card.ResultDefinition.RepeatText))texts.Add(card.ResultDefinition.RepeatText);
                foreach(var band in card.ResultDefinition.Bands)texts.AddRange(band.Texts);
            }
            if(card.ResultDefinition!=null && !string.IsNullOrEmpty(card.ResultDefinition.RepeatText))
                foreach(var band in card.ResultDefinition.Bands)foreach(var text in band.Texts)texts.Add(card.ResultDefinition.RepeatText+"\n"+text);
            foreach(var text in texts)
            {
                style.fontSize=12;style.fontStyle=FontStyle.Normal;
                while(style.fontSize>11 && style.CalcHeight(new GUIContent(text),titleWidth)>48)style.fontSize--;
                float height=style.CalcHeight(new GUIContent(text),titleWidth);maximum=Mathf.Max(maximum,height);
                if(height>48.01f)throw new Exception("Activity description does not fit compact panel: "+card.ActivityId.Value+" | "+height);
                descriptions++;
            }
        }
        File.WriteAllText(Evidence+"compact_text_audit.txt","PASS | Activities:"+activities+" | Descriptions:"+descriptions+" | MaximumHeight:"+maximum+" | AvailableHeight:48");
    }
    [Serializable]class Receipt {public string status,output;public int errors,warnings;}
}
#endif
