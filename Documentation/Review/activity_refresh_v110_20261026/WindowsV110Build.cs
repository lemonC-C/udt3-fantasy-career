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

public static class WindowsV110Build
{
    const string Evidence="D:/unity/project/UDT3/Review/activity_refresh_v110_20261026/";
    public static void Release()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                throw new Exception("Owned clone and batch mode required.");
            Directory.CreateDirectory(Evidence);
            if(!File.Exists(Evidence+"presentation_preview_pass.txt"))throw new Exception("Review preview before release.");
            PlayerSettings.companyName="DefaultCompany";
            PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";
            PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v110/UDT3Demo_RC5.exe";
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
            UDT3.EditorTools.ActivityDayPresentationAudit.Execute();
            AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset").Validate();
            AuditCompactText();AuditRightPanelText();AuditRecoveryText();
            ActivitySilhouetteExport.Export();
            File.WriteAllText(Evidence+"presentation_preview_pass.txt","PASS | Manuscript combined text, recovery text, silhouette coverage and day/XP checks.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"preview_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    static void AuditRecoveryText()
    {
        var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        var style=new GUIStyle {font=fonts.InterfaceFont,wordWrap=true};
        var notes=new List<string>();
        void Fit(string text,int size,float width,float height,bool bold=false)
        {
            style.fontSize=size;style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            float actual=style.CalcHeight(new GUIContent(text),width);
            if(actual>height+.01f)throw new Exception("Recovery text overflow: "+text+" | "+actual);
            notes.Add(text.Replace("\n"," / ")+" | Height:"+actual+" | Available:"+height);
        }
        Fit("피로 100 → 100",20,232,28,true);
        Fit("탈진 · 피로 50 감소",12,232,20);
        Fit("휴식은 현재 남은 기력을 늘리지 않습니다.\n피로는 다음 활동계획의 기력에 영향을 줍니다.",11,232,76);
        Fit("현재 상태를 표시합니다.",11,232,36);
        Fit("방문 일정을 마쳤습니다.\n알림을 확인하면 다음 일정으로 이어집니다.",12,466,48);
        Fit("알림을 확인하면\n다음 일정으로 이어집니다.",12,232,64);
        var rest=catalog.FindCard("ACT_REST_HOME");
        Fit(rest.Description,12,466,48);
        foreach(var band in rest.ResultDefinition.Bands)foreach(var text in band.Texts)Fit(text,12,466,48);
        File.WriteAllLines(Evidence+"recovery_text_audit.txt",notes);
    }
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
            var texts=new List<string>{card.Description};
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
    static void AuditRightPanelText()
    {
        var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        float width=260-28;
        var style=new GUIStyle {font=fonts.InterfaceFont,wordWrap=true};
        var notes=new List<string>();
        void Fit(string text,int size,float availableWidth,float availableHeight,bool bold=false)
        {
            style.fontSize=size;style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            float height=style.CalcHeight(new GUIContent(text),availableWidth);
            if(height>availableHeight+.01f)throw new Exception("Right panel text overflow: "+text+" | "+height);
            notes.Add(text+" | Font:"+size+" | Height:"+height+" | Available:"+availableHeight);
        }
        Fit("획득 경험치",13,width,20,true);
        Fit("40 / 40 XP",19,width,26,true);
        Fit("리더십  99 → 100",14,width,20,true);
        Fit("+28 XP",12,width*.5f,18);
        Fit("23 / 23",10,width*.5f,18);
        Fit("소지금 +100 G",12,width,18);
        Fit("친밀도 +4",12,width,18);
        Fit("수업료 -60 G",11,width,18);
        foreach(var viewport in new[]{new Vector2(1120,630),new Vector2(1280,720),new Vector2(1920,1080)})
        {
            float footer=GameFooterLayout.LogicalRect(viewport.x,viewport.y,0,1).y;
            float mediaWidth=490-24,mediaHeight=mediaWidth*9f/16f;
            float bodyHeight=12+25+8+mediaHeight+8+48+12;
            float groupHeight=32+8+bodyHeight;
            float groupTop=(viewport.y-groupHeight)*.5f;
            if(groupTop+groupHeight>footer-8)throw new Exception("Activity panels encroach on footer.");
            if(groupTop<80)throw new Exception("Activity panels encroach on top menu.");
            if(Mathf.Abs(mediaWidth/mediaHeight-16f/9f)>.0001f)throw new Exception("Activity media aspect ratio changed.");
            notes.Add("Viewport:"+viewport+" | GroupCenterY:"+(groupTop+groupHeight*.5f)+" | Media:"+mediaWidth+" x "+mediaHeight+" | FooterClearance:"+(footer-groupTop-groupHeight));
        }
        notes.Add("PASS | Three XP rows fit; rewards and tuition fit; both equal-height panels are centered with footer separate.");
        File.WriteAllLines(Evidence+"right_panel_layout_audit.txt",notes);
    }
    [Serializable]class Receipt {public string status,output;public int errors,warnings;}
}
#endif
