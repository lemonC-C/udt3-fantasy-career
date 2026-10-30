#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class FullReleaseAlphaContracts
    {
        const string Review="D:/unity/project/UDT3/Review/full_release_alpha_20261029";
        [Serializable] sealed class Receipt {public string status="RUNNING",failure;public int checks;public bool demoDefaultsPreserved,fullTendency,repeatAllowed,duplicateBlocked,forcedExcluded,saveEnvelopeStable;}
        static Receipt r;
        static void Need(bool ok,string reason){r.checks++;if(!ok)throw new InvalidOperationException(reason);}
        public static void Execute()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit")throw new InvalidOperationException("Owned isolated fixture required.");
            bool original=SessionState.GetBool(GameReleaseProfile.EditorSelectionKey,false);r=new Receipt();
            try{
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,false);
                Need(DemoExperiencePolicy.Enabled&&!DemoExperiencePolicy.ExplorationAvailable,"Default demo restrictions changed.");
                Need(FlowSceneController.SaveFile=="game_flow_prototype_slot0.json","Demo filename changed.");r.demoDefaultsPreserved=true;
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
                Need(!DemoExperiencePolicy.Enabled&&DemoExperiencePolicy.ExplorationAvailable,"Full alpha policy.");
                Need(FlowSceneController.SaveFile=="full_alpha_slot0.json","Full filename collision.");
                var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
                Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh current rules.");
                var rule=DemoLifeTendency.ObservationCatalog.entries.First(x=>x.eligible&&x.freelyExpressed);
                Need(DemoLifeTendency.Record(run,rule.choiceId),"Choice not captured in full mode.");
                Need(!DemoLifeTendency.Record(run,rule.choiceId),"Duplicate choice captured.");r.fullTendency=true;
                var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var resource=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                var progression=new HalfMonthXpProgression(calendar.CreateCalendar(),run.PlayerState,catalog.IsKnownActivity,
                    id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,
                    resource.CreatePolicy(),id=>resource.Resolve(catalog,id));
                string training="ACT_TRAIN_SELF_STAMINA_BASIC";
                for(int slot=0;slot<4;slot++)Need(progression.Plan.TrySetSlot(slot,training,out _),"Fixture slot.");
                Need(progression.TryConfirmPlan(out _),"Fixture confirm.");
                for(int slot=0;slot<3;slot++){
                    Need(progression.TryApplySlot(progression.Plan,slot,out var receipt,out _),"Actual committed receipt.");
                    bool recorded=DemoActivityTendency.RecordCompleted(run,progression,receipt,slot==2);
                    Need(recorded==(slot!=2),"Forced/completed activity distinction.");
                    Need(!DemoActivityTendency.RecordCompleted(run,progression,receipt,slot==2),"Duplicate activity observation.");
                }
                var snapshot=DemoLifeTendency.BuildSnapshot(run);
                Need(snapshot.observations.Count(o=>o.observation.ruleVersion==DemoActivityTendency.InterpretationVersion&&o.counted)==2,"Repeated activities did not count twice.");
                r.repeatAllowed=r.duplicateBlocked=r.forcedExcluded=true;
                run.SetLifeProgress(progression.CaptureState(),0,false);
                Need(RunStateJsonSerializer.TrySerialize(run,out var json),"Full observed state serialization.");
                Need(RunStateJsonSerializer.TryDeserialize(json,out var copy)&&copy.TryUpgradeLegacyVersion(),"Full observed state reload.");
                Need(JsonUtility.ToJson(DemoLifeTendency.BuildSnapshot(copy))==JsonUtility.ToJson(snapshot),"Observation meaning changed on reload.");r.saveEnvelopeStable=true;
                var policy=resource.CreatePolicy();int[] edges={0,29,30,59,60,79,80,100},budgets={100,100,80,80,50,50,20,20};
                for(int i=0;i<edges.Length;i++)Need(policy.GetEnergyBudget(edges[i])==budgets[i],"Fatigue boundary.");
                Need(RunState.CurrentSaveVersion==23,"Unexpected Save schema change.");
                Need(Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits")?.Find("FRIEND_DEBORAH")?.portraitSprite!=null,"Deborah portrait missing.");
                r.status="PASS";
            }catch(Exception e){r.status="FAIL";r.failure=e.ToString();throw;}
            finally{SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,original);File.WriteAllText(Review+"/contracts.json",JsonUtility.ToJson(r,true));}
        }
    }
}
#endif
