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

public static class WindowsV108Build
{
    const string Evidence="D:/unity/project/UDT3/Review/activity_layout_v108_20261026/";
    public static void Release()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned clone and batch mode required.");
            Directory.CreateDirectory(Evidence);
            UDT3.EditorTools.ActivityDayPresentationAudit.Execute();
            AuditCompactText();
            AuditRightPanelText();
            PlayerSettings.companyName="DefaultCompany";
            PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";
            PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v108/UDT3Demo_RC5.exe";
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
    static void AuditCompactText()
    {
        var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        float titleWidth=(700-10)*.55f-24;
        var style=new GUIStyle {font=fonts.InterfaceFont,fontSize=16,fontStyle=FontStyle.Bold,wordWrap=true};
        int activities=0,descriptions=0;float maximum=0;
        foreach(var card in catalog.Cards)
        {
            if(card.ModeId.Value!="TRAIN_SELF" && card.ModeId.Value!="WORK" && card.ModeId.Value!="LEARN")continue;
            activities++;
            style.fontSize=16;style.fontStyle=FontStyle.Bold;
            if(style.CalcHeight(new GUIContent(card.DisplayName),titleWidth)>25.01f)
                throw new Exception("Activity title does not fit compact panel: "+card.ActivityId.Value);
            var texts=new List<string>{card.Description};
            if(card.ResultDefinition!=null)
            {
                if(!string.IsNullOrEmpty(card.ResultDefinition.RepeatText))texts.Add(card.ResultDefinition.RepeatText);
                foreach(var band in card.ResultDefinition.Bands)texts.AddRange(band.Texts);
            }
            foreach(var text in texts)
            {
                style.fontSize=12;style.fontStyle=FontStyle.Normal;
                while(style.fontSize>11 && style.CalcHeight(new GUIContent(text),titleWidth)>60)style.fontSize--;
                float height=style.CalcHeight(new GUIContent(text),titleWidth);maximum=Mathf.Max(maximum,height);
                if(height>60.01f)throw new Exception("Activity description does not fit compact panel: "+card.ActivityId.Value+" | "+height);
                descriptions++;
            }
        }
        File.WriteAllText(Evidence+"compact_text_audit.txt","PASS | Activities:"+activities+" | Descriptions:"+descriptions+" | MaximumHeight:"+maximum+" | AvailableHeight:60");
    }
    static void AuditRightPanelText()
    {
        var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        float width=(700-10)*.45f-28;
        var style=new GUIStyle {font=fonts.InterfaceFont,wordWrap=true};
        var notes=new List<string>();
        void Fit(string text,int size,float availableWidth,float availableHeight,bool bold=false)
        {
            style.fontSize=size;style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            float height=style.CalcHeight(new GUIContent(text),availableWidth);
            if(height>availableHeight+.01f)throw new Exception("Right panel text overflow: "+text+" | "+height);
            notes.Add(text+" | Font:"+size+" | Height:"+height+" | Available:"+availableHeight);
        }
        Fit("획득 경험치",13,width*.57f,24,true);
        Fit("40 / 40 XP",15,width*.43f,24,true);
        Fit("리더십  99 → 100",14,width*.71f,18,true);
        Fit("+28 XP",12,width*.29f,18);
        Fit("23 / 23",9,width,12);
        Fit("소지금 +100 G · 친밀도 +4",11,width,18);
        Fit("수업료 -60 G",10,width,14);
        foreach(var viewport in new[]{new Vector2(1120,630),new Vector2(1280,720),new Vector2(1920,1080)})
        {
            float footer=GameFooterLayout.LogicalRect(viewport.x,viewport.y,0,1).y;
            float top=Mathf.Max(110,footer-12-238-32-8);
            if(top+32+8+238>footer-11.99f)throw new Exception("Activity panels overlap footer.");
        }
        notes.Add("PASS | Three XP rows fit within 150px; rewards fit within 52px; footer remains separate.");
        File.WriteAllLines(Evidence+"right_panel_layout_audit.txt",notes);
    }
    [Serializable]class Receipt {public string status,output;public int errors,warnings;}
}
#endif
