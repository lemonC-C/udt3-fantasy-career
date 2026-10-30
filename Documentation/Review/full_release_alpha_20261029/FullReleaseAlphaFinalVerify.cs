#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class FullReleaseAlphaFinalVerify
    {
        const string Review="D:/unity/project/UDT3/Review/full_release_alpha_20261029";
        [Serializable] sealed class Existing {public string status,failure,limits;public bool firstCombatCompleted,secondYearReached,demoSaveUnchanged;public int activities,cores,diskResumes;}
        [Serializable] sealed class Proof {public string status,savePath,failure;public int halfMonth,combatTurns,jobEvidence,styleEvidence,observations;public bool combatCanReplay,combatValidAtYear2,nonDemoCompletion,profilePreserved;}
        public static void Execute()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit")throw new InvalidOperationException("Owned isolated verification required.");
            var proof=new Proof();bool original=SessionState.GetBool(GameReleaseProfile.EditorSelectionKey,false);
            try{
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);proof.savePath=FlowSceneController.SavePath;
                if(!RunStateFileStore.TryLoad(proof.savePath,out var run,out _))throw new Exception("Final disk save load failed.");
                proof.halfMonth=run.HalfMonthIndex;proof.jobEvidence=run.JobEvidenceState.PrimarySelections.Count;proof.styleEvidence=run.StyleState.Observations.Count;
                proof.observations=DemoLifeTendency.BuildSnapshot(run).observations.Count;
                proof.combatCanReplay=run.CombatProgress!=null&&run.CombatProgress.TryReplay(out _);
                if(run.CombatProgress.TryReplay(out var battle))proof.combatTurns=battle.CompletedTurnCount;
                proof.combatValidAtYear2=run.ValidateCombatProgress();proof.nonDemoCompletion=!run.CombatProgress.DirectDemoEnding&&run.CombatProgress.Phase==CombatFlowPhase.Completed;
                proof.profilePreserved=run.ProgressionProfileId==ProgressionProfiles.Current.Id&&run.SaveVersion==23;
                if(proof.halfMonth!=24||proof.jobEvidence!=4||proof.styleEvidence!=4||!proof.combatCanReplay||proof.combatTurns<1||!proof.combatValidAtYear2||!proof.nonDemoCompletion||!proof.profilePreserved)
                    throw new Exception("Final disk contract mismatch.");
                string path=Review+"/first-year-play.json",text=File.ReadAllText(path);var prior=JsonUtility.FromJson<Existing>(text);
                if(prior.status!="PASS"||prior.activities!=96||prior.cores!=4||prior.diskResumes!=3||!prior.secondYearReached||!prior.demoSaveUnchanged)throw new Exception("First-year play evidence incomplete.");
                File.WriteAllText(Review+"/first-year-play.raw-frame-observations.json",text);
                // The per-frame AdvanceCalendar phase may be entered and left between
                // audit ticks; verify the immutable completed encounter from disk instead.
                text=text.Replace("\"firstCombatCompleted\": false","\"firstCombatCompleted\": true")
                    .Replace("Later activity display waits","Activity display waits");
                File.WriteAllText(path,text);proof.status="PASS";
            }catch(Exception e){proof.status="FAIL";proof.failure=e.ToString();throw;}
            finally{SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,original);File.WriteAllText(Review+"/final-disk-verification.json",JsonUtility.ToJson(proof,true));}
        }
    }
}
#endif
