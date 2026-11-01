#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class PrepolishCompileAudit
    {
        const string Out="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        [Serializable] sealed class Report{public string status="RUNNING",failure;public int checks;public bool genuine25Active,genuine25Completed,positiveCore25,ownerSaveAccess;}
        static Report report;static void Need(bool yes,string why){report.checks++;if(!yes)throw new InvalidOperationException(why);}
        public static void Execute()
        {
            report=new Report();int exit=1;
            try
            {
                Need(Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Application.dataPath.Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets","Owned clone only");
                Need(RunState.CurrentSaveVersion==26,"Current26");
                foreach(string name in new[]{"legacy25-active-exploration.json","legacy25-completed-exploration.json"})
                {
                    Need(RunStateJsonSerializer.TryDeserialize(File.ReadAllText(Out+"/"+name),out var run),"Real25 decode "+name);
                    int old=run.ExplorationProgress.AwardedXp;
                    Need(run.SaveVersion==25&&run.TryUpgradeLegacyVersion()&&run.SaveVersion==26,"Real25 migration "+name);
                    Need(run.ExplorationProgress.XpPolicyVersion==0&&run.ExplorationProgress.AwardedXp==old,"Legacy clock preserved");
                    Need(RunStateJsonSerializer.TrySerialize(run,out var saved)&&RunStateJsonSerializer.TryDeserialize(saved,out var copy)&&copy.TryUpgradeLegacyVersion(),"Upgraded state resaves "+name);
                    if(name.Contains("active"))report.genuine25Active=true;else report.genuine25Completed=true;
                }
                Need(RunStateJsonSerializer.TryDeserialize(File.ReadAllText("D:/unity/project/UDT3/Review/core_xp_apply_20261031/pending-reward-fixture.json"),out var core),"Existing positive Core25 decode");
                int paid=core.CoreXpRewards.PendingPresentation.TotalXp;Need(core.TryUpgradeLegacyVersion()&&core.SaveVersion==26,"Positive Core25 migrate");
                Need(core.CoreXpRewards.PendingPresentation.TotalXp==paid&&CoreXpRewardService.Validate(core,out _),"Positive Core amount and ledger preserved");
                Need(RunStateJsonSerializer.TrySerialize(core,out _),"Positive Core26 reserialize");report.positiveCore25=true;
                report.status="PASS";exit=0;
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);}
            finally{File.WriteAllText(Out+"/compile-legacy-audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}
        }
    }
}
#endif
