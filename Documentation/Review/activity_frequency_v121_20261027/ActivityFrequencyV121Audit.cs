#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

/// <summary>Owned in-memory settlement, imported catalog and official save API fixtures only.</summary>
public static class ActivityFrequencyV121Audit
{
    const string Evidence="D:/unity/project/UDT3/Review/activity_frequency_v121_20261027/";
    const string Rest="ACT_REST_HOME", Sides="EISNTFJP";
    static ActivityPlanCatalog catalog;
    static LifeResourceDefinition resources;
    static int checks;
    static readonly List<CaseReceipt> cases=new List<CaseReceipt>();
    [Serializable] sealed class CaseReceipt { public string name,failure;public bool passed;public int assertions; }
    [Serializable] sealed class Receipt {
        public string status,scope;public int assertions,passed,failed,activityRules;
        public bool userSaveAccess,playerPrefsAccess,renderedPlaythrough;public CaseReceipt[] cases;
    }
    public static void Execute()
    {
        if(!Application.isBatchMode || Application.isPlaying ||
            Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
            throw new Exception("Owned clone edit-mode batch required.");
        Directory.CreateDirectory(Evidence);checks=0;cases.Clear();
        catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
        string dataBefore=JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources);
        Case("catalog46_exact_existing_cards_weak_metadata_and_friend_equivalence",Catalog);
        Case("draft_confirm_cancel_and_null_receipt_do_not_count",Drafts);
        Case("same_activity_repeats_four_slots_and_next_half_month_after_restore",RepeatAndResume);
        Case("copied_receipt_foreign_player_stale_half_month_and_replay_rejected",ReceiptProof);
        Case("forced_occurrence_exclusion_survives_official_roundtrip",Forced);
        Case("guided_slots_and_deferred_economy_plan_classification",Guides);
        Case("real_ui_apply_slot_hook_records_only_once",UiHook);
        Case("all_non_exploration_activity_receipts_count_one_without_rewards_mutation",EveryActivity);
        Case("dialogue_core_activity_combination_and_question_rule_separation",Combination);
        Case("activity_raw_metadata_projection_copy_and_official_json_roundtrip",Metadata);
        Case("old_completed_receipts_not_retroactively_interpreted",NoBackfill);
        Case("activity_catalog_and_resource_configuration_unchanged",()=>{
            Check(dataBefore==JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources),"Activity/XP/resource assets mutated.");
        });
        int failed=cases.Count(c=>!c.passed);
        var receipt=new Receipt {status=failed==0?"PASS":"FAIL",assertions=checks,passed=cases.Count-failed,failed=failed,
            activityRules=DemoActivityTendency.Catalog.entries.Length,userSaveAccess=false,playerPrefsAccess=false,renderedPlaythrough=false,
            scope="In-memory real HalfMonthXpProgression receipts, inactive UI component hook, imported activity resources and official JSON API. Availability/guide classification fixtures are not an owner playthrough. No player or user-save/PlayerPrefs access.",cases=cases.ToArray()};
        File.WriteAllText(Evidence+"activity_frequency_audit.json",JsonUtility.ToJson(receipt,true));
        Debug.Log("[UDT3] ACTIVITY FREQUENCY V121 "+receipt.status+" | Cases:"+cases.Count+" | Assertions:"+checks);
        EditorApplication.Exit(failed==0?0:1);
    }
    static void Case(string name,Action body)
    {
        int start=checks;var result=new CaseReceipt{name=name};
        try{body();result.passed=true;Debug.Log("[UDT3] ACTIVITY FREQUENCY CASE PASS | "+name);}
        catch(Exception error){result.failure=error.ToString();Debug.LogError("[UDT3] ACTIVITY FREQUENCY CASE FAIL | "+name+" | "+error);}
        result.assertions=checks-start;cases.Add(result);
    }
    static void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
    static RunState Fresh()
    {
        var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
        Check(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Current growth profile initialization failed.");
        Field(run.PlayerState,"gold",1000);Field(run.PlayerState,"fatigue",0);
        return run;
    }
    static HalfMonthXpProgression Life(RunState run)
        =>new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),
            StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
    static void Fill(HalfMonthXpProgression life,string activity=Rest)
    {
        for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,slot==0?activity:Rest,out _),"Draft activity rejected: "+activity);
    }
    static void Capture(RunState run,HalfMonthXpProgression life)=>run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
    static PlanXpReceipt Apply(RunState run,HalfMonthXpProgression life,int slot,bool record=true,bool forced=false)
    {
        Check(life.TryApplySlot(life.Plan,slot,out var receipt,out var failure),"Real settlement failed: "+failure);
        if(record)Check(DemoActivityTendency.RecordCompleted(run,life,receipt,forced)==!forced,"Activity observation outcome disagrees with freedom.");
        Capture(run,life);return receipt;
    }
    static int[] Counts(RunState run)=>DemoLifeTendency.BuildSnapshot(run).counts;
    static int Raw(RunState run)=>run.DemoChoiceHistory?.Entries?.Count??0;
    static string Json(RunState run)
    {Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Official serialization rejected valid fixture.");return json;}
    static RunState Copy(RunState run)
    {Check(RunStateJsonSerializer.TryDeserialize(Json(run),out var restored)&&restored.TryUpgradeLegacyVersion(),"Official JSON roundtrip failed.");return restored;}
    static HalfMonthXpProgression RestoreLife(RunState run)
    {
        Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,
            run.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out var restored,out var reason),"Real life restore failed: "+reason);
        return restored;
    }
    static void Catalog()
    {
        var rules=DemoActivityTendency.Catalog.entries;
        Check(rules.Length==46&&rules.Select(r=>r.activityId).Distinct().Count()==46,"Expected46 unique existing cards.");
        Check(rules.Select(r=>r.activityId).OrderBy(x=>x).SequenceEqual(catalog.Cards.Select(c=>c.ActivityId.Value).OrderBy(x=>x)),"Rules invent or omit activity IDs.");
        foreach(var r in rules){Check(r.side.Length==1&&Sides.Contains(r.side)&&r.axis.Length==2&&r.axis.Contains(r.side),"Invalid main-axis tag.");
            Check(r.strength=="weak"&&!string.IsNullOrWhiteSpace(r.reason)&&!string.IsNullOrWhiteSpace(r.source)&&!string.IsNullOrWhiteSpace(r.text),"Weak reason/source metadata missing.");}
        Check(rules.Single(r=>r.activityId==Rest).side=="I","Solo rest should carry the approved I game tag.");
        Check(rules.Where(r=>r.modeId=="REST_FRIEND").All(r=>r.side=="E"),"Friend-specific XP or identity was used to invent distinct types.");
        Check(rules.Where(r=>r.modeId=="VISIT").All(r=>r.side=="E"),"Visit activity tag mismatch.");
    }
    static void Drafts()
    {
        var run=Fresh();var life=Life(run);Fill(life);Capture(run,life);
        Check(Counts(run).Sum()==0&&Raw(run)==0,"Draft registration counted.");
        Check(life.Plan.TryClearSlot(1,out _)&&life.Plan.TrySetSlot(1,Rest,out _),"Draft cancel/reinsert failed.");
        Check(!DemoActivityTendency.RecordCompleted(run,life,null),"Null/uncompleted receipt counted.");
        Check(life.TryConfirmPlan(out _),"Plan confirmation failed.");Capture(run,life);
        Check(Counts(run).Sum()==0&&Raw(run)==0,"Confirmation without performance counted.");
        Check(life.TryBeginEdit(out _),"Confirmed unapplied plan could not be canceled.");Capture(run,life);
        Check(Counts(run).Sum()==0&&Raw(run)==0,"Canceling an unapplied plan created evidence.");
    }
    static void RepeatAndResume()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");
        for(int slot=0;slot<4;slot++)
        {
            var receipt=Apply(run,life,slot);Check(Counts(run)[1]==slot+1&&Counts(run).Sum()==slot+1,"Same activity did not repeat across slots.");
            Check(!DemoActivityTendency.RecordCompleted(run,life,receipt)&&Raw(run)==slot+1,"Same receipt replay counted.");
            var restored=Copy(run);Check(Counts(restored).SequenceEqual(Counts(run)),"JSON replay changed counts.");
        }
        var saved=Copy(run);var restoredLife=RestoreLife(saved);
        Check(restoredLife.TryStartNextPlan(restoredLife.Plan,out _),"Next half month failed.");Capture(saved,restoredLife);
        Fill(restoredLife);Check(restoredLife.TryConfirmPlan(out _),"Next confirmation failed.");Apply(saved,restoredLife,0);
        Check(Counts(saved)[1]==5&&Counts(saved).Sum()==5&&Raw(saved)==5,"Same slot in a new half month was deduplicated incorrectly.");
        Check(saved.DemoChoiceHistory.Entries.Select(e=>e.occurrenceId).Distinct().Count()==5,"Occurrence IDs collide.");Copy(saved);
    }
    static void ReceiptProof()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");var receipt=Apply(run,life,0,false);
        var clone=(PlanXpReceipt)typeof(object).GetMethod("MemberwiseClone",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(receipt,null);
        Check(!ReferenceEquals(clone,receipt)&&!DemoActivityTendency.RecordCompleted(run,life,clone),"Copied unowned receipt counted.");
        var other=Fresh();Check(!DemoActivityTendency.RecordCompleted(other,life,receipt),"Another run's player could claim a receipt.");
        Check(!life.TryApplySlot(life.Plan,0,out _,out _),"Settlement replay unexpectedly succeeded.");
        Field(run,"halfMonthIndex",1);Check(!DemoActivityTendency.RecordCompleted(run,life,receipt),"Stale half-month receipt counted.");
        Field(run,"halfMonthIndex",0);Check(DemoActivityTendency.RecordCompleted(run,life,receipt),"Owned committed receipt rejected.");
        Check(!DemoActivityTendency.RecordCompleted(run,life,receipt)&&Raw(run)==1,"Owned receipt counted twice.");
    }
    static void Forced()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");var receipt=Apply(run,life,0,false);
        Check(!DemoActivityTendency.RecordCompleted(run,life,receipt,true),"Forced activity counted.");
        Check(Raw(run)==0&&Counts(run).Sum()==0&&run.DemoChoiceHistory.IsExcluded("ACTIVITY:0:0"),"Forced exclusion receipt missing.");
        var restored=Copy(run);var restoredLife=RestoreLife(restored);
        Check(!DemoActivityTendency.RecordCompleted(restored,restoredLife,restoredLife.Settlement.Receipts[0]),"Forced occurrence revived after reload.");
        Apply(restored,restoredLife,1);Check(Counts(restored)[1]==1&&Raw(restored)==1,"New voluntary repetition remained blocked.");
    }
    static void Guides()
    {
        foreach(int offset in new[]{0,1,3})
        {
            var run=Fresh();var life=Life(run);
            for(int prior=0;prior<offset;prior++){
                Fill(life);Check(life.TryConfirmPlan(out _),"Prior plan confirm failed.");for(int i=0;i<4;i++)Apply(run,life,i,false);
                Check(life.TryStartNextPlan(life.Plan,out _),"Guide fixture next plan failed.");Capture(run,life);
            }
            run.MemoryState.SetGlobalTag(new StableId(HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag),true,out _);
            if(offset==0)foreach(string tag in new[]{HalfMonthPlanPlayTest.ChiefScheduleGuideStartedTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag})run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
            else foreach(string tag in new[]{"TAG_UI_ECONOMY_GUIDE_PLAN_"+offset,HalfMonthPlanPlayTest.WorkGuideCompletedTag,HalfMonthPlanPlayTest.LearnGuideCompletedTag})run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
            var go=Ui(run,life,out var ui);
            try {
                Check(ui.IsChiefGuidedSlotLocked(0)&&ui.IsChiefGuidedSlotLocked(1)&&!ui.IsChiefGuidedSlotLocked(2),"Guide slot boundary/deferred economy plan classification changed.");
                Fill(life);Check(life.TryConfirmPlan(out _),"Guided classification fixture confirm failed.");
                for(int slot=0;slot<4;slot++)Apply(run,life,slot,true,ui.IsChiefGuidedSlotLocked(slot));
                Check(Raw(run)==2&&Counts(run)[1]==2,"Forced mode slots were counted or free later slots were excluded.");
            }finally{UnityEngine.Object.DestroyImmediate(go);}
        }
    }
    static GameObject Ui(RunState run,HalfMonthXpProgression life,out HalfMonthPlanPlayTest ui)
    {
        var go=new GameObject("Owned V121 activity hook");go.SetActive(false);ui=go.AddComponent<HalfMonthPlanPlayTest>();
        Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",resources);Field(ui,"configuredResources",resources.CreatePolicy());
        Field(ui,"progression",life);Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",false);Field(ui,"requireChiefOnboarding",true);
        Field(ui,"currentScreen",PlanScreen.Results);Field(ui,"lifePresentationStarted",true);Field(ui,"localBlackAlpha",0f);return go;
    }
    static void UiHook()
    {
        var run=Fresh();run.MemoryState.SetGlobalTag(new StableId(HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag),true,out _);
        var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"UI hook fixture confirmation failed.");var go=Ui(run,life,out var ui);
        try{Check(ui.ApplySlotXp(0),"Actual UI settlement command failed.");Check(Raw(run)==1&&Counts(run)[1]==1,"UI completion hook did not record activity.");
            Check(!ui.ApplySlotXp(0)&&Raw(run)==1,"UI command replay duplicated activity evidence.");}
        finally{UnityEngine.Object.DestroyImmediate(go);}
    }
    static void EveryActivity()
    {
        int covered=0;
        foreach(var rule in DemoActivityTendency.Catalog.entries.Where(r=>r.modeId!="EXPLORE"))
        {
            var run=Fresh();var life=Life(run);Fill(life,rule.activityId);Check(life.TryConfirmPlan(out _),"Confirm failed: "+rule.activityId);
            var receipt=Apply(run,life,0,false);string player=JsonUtility.ToJson(run.PlayerState),style=JsonUtility.ToJson(run.StyleState),jobs=JsonUtility.ToJson(run.JobEvidenceState);
            Check(DemoActivityTendency.RecordCompleted(run,life,receipt),"Real activity rejected: "+rule.activityId);
            Check(Counts(run).Sum()==1&&Counts(run)[Sides.IndexOf(rule.side[0])]==1,"Activity rule did not count exactly one: "+rule.activityId);
            Check(player==JsonUtility.ToJson(run.PlayerState)&&style==JsonUtility.ToJson(run.StyleState)&&jobs==JsonUtility.ToJson(run.JobEvidenceState),"Recording regranted rewards or changed core/job state.");
            Capture(run,life);Copy(run);covered++;
        }
        Check(covered==45,"Non-exploration card coverage missing.");
    }
    static void Combination()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");Apply(run,life,0);
        Check(DemoLifeTendency.Record(run,"DEMO_CHIEF_SECOND_1"),"Dialogue record failed.");
        Check(Counts(run)[0]==1&&Counts(run)[1]==1&&DemoLifeTendency.TypePreview(run)=="????","Dialogue and activity did not combine equally.");
        run.StyleState.TryAddObservation(new StableId("AUDIT_STYLE_OP"),new StableId("AUDIT_EVENT"),new StableId("AUDIT_CHOICE"),new StableId("AXIS_JP"),new StableId("STYLE_J"),out _);
        Check(Counts(run)[6]==1&&DemoLifeTendency.TypePreview(run)=="???J","Core observation not combined as one.");
        Apply(run,life,1);Check(Counts(run)[1]==2&&DemoLifeTendency.TypePreview(run)=="I??J","Activity repetition was suppressed by question deduplication.");
        Check(!DemoLifeTendency.Record(run,"DEMO_CHIEF_SECOND_2")&&Counts(run)[0]==1&&Counts(run)[1]==2,"Existing dialogue first-answer rule changed.");
    }
    static void Metadata()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");Apply(run,life,0);
        var row=run.DemoChoiceHistory.Entries.Single();
        Check(row.activityId==Rest&&row.choiceId==Rest&&row.questionId=="ACTIVITY_COMPLETION"&&row.occurrenceId=="ACTIVITY:0:0","Activity identity metadata missing.");
        Check(row.origin=="captured"&&row.ruleVersion==DemoActivityTendency.InterpretationVersion&&row.strength=="weak"&&row.confidence=="game_activity_weak","Activity source/rule metadata missing.");
        string before=JsonUtility.ToJson(run);var snapshot=DemoLifeTendency.BuildSnapshot(run);
        Check(before==JsonUtility.ToJson(run),"Projection changed the save.");snapshot.observations.Single().observation.side="E";
        Check(row.side=="I"&&Counts(run)[1]==1,"Snapshot leaked a mutable reference to stored data.");
        var copy=Copy(run);Check(copy.DemoChoiceHistory.Entries.Single().source==row.source&&Counts(copy)[1]==1,"Metadata did not survive official JSON.");
        string entry=JsonUtility.ToJson(row),json=Json(run);
        foreach(string damaged in new[]{entry.Replace("\"side\":\"I\"","\"side\":\"E\""),entry.Replace("\"ruleVersion\":\""+row.ruleVersion+"\"","\"ruleVersion\":\"UNKNOWN_RULE\""),entry.Replace("\"occurrenceId\":\"ACTIVITY:0:0\"","\"occurrenceId\":\"ACTIVITY:0:1\"")})
        {Check(damaged!=entry,"Corruption fixture substitution failed.");Check(!RunStateJsonSerializer.TryDeserialize(json.Replace(entry,damaged),out _),"Corrupted activity observation loaded.");}
    }
    static void NoBackfill()
    {
        var run=Fresh();var life=Life(run);Fill(life);Check(life.TryConfirmPlan(out _),"Confirmation failed.");Apply(run,life,0,false);Apply(run,life,1,false);
        Check(Counts(run).Sum()==0&&Raw(run)==0,"Old committed activities silently reinterpreted without provenance.");
        var restored=Copy(run);Check(Counts(restored).Sum()==0,"Load retroactively added unobserved historical activity choices.");
    }
    static void Field(object target,string name,object value)
    {var field=target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);if(field==null)throw new MissingFieldException(name);field.SetValue(target,value);}
}
#endif
