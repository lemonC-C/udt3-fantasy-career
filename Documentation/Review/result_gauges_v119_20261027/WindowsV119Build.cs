#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

public static class WindowsV119Build
{
    const string Evidence = "D:/unity/project/UDT3/Review/result_gauges_v119_20261027/";
    [Serializable] sealed class Receipt { public string status,output; public int errors,warnings; }
    static void Guard()
    {
        if (!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/') !=
            "D:/Temp/UDT3TrustQuestAudit_20261020/Assets") throw new Exception("Owned clone and batch mode required.");
    }
    public static void AuditPresentation()
    {
        Guard();
        UDT3.EditorTools.ActivityDayPresentationAudit.Execute();
        var fonts = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
        var style = new GUIStyle { font=fonts.InterfaceFont, wordWrap=true };
        var notes = new List<string>();
        void Fit(string text,int size,float width,float height,bool bold=false)
        {
            style.fontSize=size; style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            float actual=style.CalcHeight(new GUIContent(text),width);
            if(actual>height+.01f)throw new Exception("Friend result text overflow: "+text+" | "+actual);
            notes.Add(text+" | Height:"+actual+" / "+height);
        }
        var seen=new HashSet<string>();
        for(int seed=0;seed<200;seed++)
        {
            var scene=FriendRestPresentation.Resolve(seed,0,0);
            if(!seen.Add(scene.FriendId))continue;
            Fit(scene.ActivityTitle,16,466,25,true);
            Fit(scene.ExecutionText,12,466,48);
            Fit(scene.CompletedText,12,466,48);
            for(int month=1;month<=12;month++)
                if(Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia").ForMode(scene.BackgroundModeId,month)==null)
                    throw new Exception("Missing seasonal friend background:"+scene.BackgroundModeId+" / "+month);
        }
        if(seen.Count!=3)throw new Exception("Friend scene coverage missing.");
        Fit("피로 20 감소",12,232,18); Fit("비용 -5 G",11,232,18);
        Fit("리더십  99 → 100",14,232,20,true);
        Fit("체력  99 → 100",14,232,20,true);
        Fit("공감  99 → 100",14,232,20,true);
        Fit("예측  99 → 100",14,232,20,true);
        Fit("후람 · 친밀도",12,232,18,true);
        Fit("99 → 100",16,232,22,true);
        Fit("이번 활동 +4",11,232,18);
        Fit("피곤 · 20 감소",11,232,18);
        Fit("이번 방문에는 친밀도 변화가 없습니다.",12,232,40);
        Fit("확인을 마치면 아래 버튼으로\n다음 일정에 이어갈 수 있습니다.",12,232,64);
        Fit("방문 일정을 마쳤습니다.\n변화를 확인하고 다음 일정으로 이어가세요.",12,466,48);
        Fit("리더십  99 → 100",14,232,18,true);
        Fit("+28 XP",12,116,16);
        for(int xpRows=1;xpRows<=3;xpRows++)
        {
            float body=12+25+8+466*9f/16f+8+48+12;
            float inner=body-28, xpHeight=inner-52-10-80-10;
            float row=Mathf.Min(58,(xpHeight-58)/xpRows);
            bool compact=row<52;
            float lastBarEnd=58+(xpRows-1)*row+(compact?36:43)+(compact?5:7);
            if(lastBarEnd>xpHeight+.01f)throw new Exception("XP rows overlap the result gauge.");
            if(62+18>80 || xpHeight+10+80+10+52>inner+.01f)throw new Exception("Result gauge/reward overflow.");
            notes.Add("XP rows:"+xpRows+" | Row:"+row+" | Gauge:80 | Rewards:52 | Fit:PASS");
        }
        var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        foreach(string id in new[]{FriendRestPresentation.UriyaActivityId,FriendRestPresentation.DeborahActivityId,FriendRestPresentation.TimothyActivityId})
        {
            var card=cards.FindCard(id);
            Fit(card.DisplayName,16,117,48);
            Fit("리더십 +8 XP",14,97,20);
            Fit(card.SecondaryXpRewards[0].StatLabel+" +4 XP",14,97,20);
        }
        foreach(float viewHeight in new[]{630f,720f,1080f})
        {
            float panelHeight=12+25+8+466*9f/16f+8+48+12;
            float total=32+8+panelHeight, top=(viewHeight-total)*.5f;
            if(top<80 || top+total>GameFooterLayout.LogicalRect(1120,viewHeight,0,1).y-8)
                throw new Exception("Friend result overlaps header/footer.");
        }
        File.WriteAllLines(Evidence+"presentation_audit.txt",notes);
    }
    public static void Release()
    {
        try
        {
            Guard();
            if(!File.ReadAllText(Evidence+"friend_result_audit.txt").StartsWith("PASS") ||
                !File.Exists(Evidence+"presentation_audit.txt"))throw new Exception("Passing integration and text/layout audits required.");
            PlayerSettings.companyName="DefaultCompany"; PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5"; PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false; EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v119/UDT3Demo_RC5.exe";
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


