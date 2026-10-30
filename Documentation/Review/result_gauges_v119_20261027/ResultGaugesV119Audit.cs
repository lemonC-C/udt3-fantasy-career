#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
using UDT3.DebugTools;

public static class ResultGaugesV119Audit
{
    const string Evidence="D:/unity/project/UDT3/Review/result_gauges_v119_20261027/";
    const string Rest="ACT_REST_HOME";
    static ActivityPlanCatalog catalog;
    static LifeResourceDefinition resources;
    static int checks;

    public static void Execute()
    {
        try
        {
            Check(Application.isBatchMode && !Application.isPlaying &&
                Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets",
                "Owned clone edit-mode batch required.");
            catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(catalog!=null && resources!=null,"Production activity data missing.");
            string dataBefore=JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources);
            catalog.Validate();resources.Validate(catalog);
            AuditFrames();
            foreach(var profile in new[]{ProgressionProfiles.Legacy,ProgressionProfiles.Current})
            {
                foreach(int fatigue in new[]{15,57})AuditFriendFatigue(profile,fatigue);
                foreach(string mode in new[]{"WORK","LEARN","VISIT"})AuditActivityAffinity(profile,mode);
            }
            AuditVisitResultBoundary();
            WindowsV119Build.AuditPresentation();
            Check(dataBefore==JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources),"Audit mutated production configuration.");
            File.WriteAllText(Evidence+"friend_result_audit.txt","PASS | Assertions:"+checks+
                " | Fatigue and affinity start/mid/end/clamp frames | Later-state drift does not rewind"+
                " | Friend rest resource and12XP receipts unchanged | Scheduled work/learn/visit affinity result route"+
                " | Event affinity remains separately pending | Feedback acknowledgement never regrants resources/affinity"+
                " | JSON acknowledgement and visit-result cursor restore | Fixed background and no visit black exit"+
                " | No user save/PlayerPrefs access | Scope:in-memory API/asset fixtures; no native rendered playthrough");
            Debug.Log("[UDT3] RESULT GAUGES V119 AUDIT PASS | Assertions:"+checks);
            EditorApplication.Exit(0);
        }
        catch(Exception error)
        {
            File.WriteAllText(Evidence+"friend_result_failure.txt",error.ToString());
            Debug.LogError(error);EditorApplication.Exit(1);
        }
    }

    static void AuditFrames()
    {
        foreach(var example in new[]{new[]{57,37},new[]{15,0},new[]{10,14},new[]{99,100},new[]{100,100}})
        {
            int before=example[0],after=example[1],previous=before;
            for(int step=0;step<=20;step++)
            {
                float progress=step/20f;
                var frame=ActivityResultGaugePresentation.At(before,after,after,100,progress);
                int expected=(int)Math.Round(before+(after-before)*(double)progress);
                Check(frame.BeforeValue==before && frame.AfterValue==after && frame.ActualDelta==after-before,
                    "Gauge receipt facts changed.");
                Check(frame.CurrentValue==expected && frame.ShownDelta==expected-before && frame.IsCurrentEndpoint,
                    "Gauge interpolation differs from displayed receipt.");
                Check(Math.Abs(frame.Fraction-expected/100f)<.00001f,"Gauge fill and number disagree.");
                Check(after>=before?frame.CurrentValue>=previous:frame.CurrentValue<=previous,"Gauge moved in wrong direction.");
                previous=frame.CurrentValue;
            }
            var drift=ActivityResultGaugePresentation.At(before,after,after==100?93:after+3,100,.5f);
            Check(!drift.IsCurrentEndpoint && drift.CurrentValue==(after==100?93:after+3) && drift.ShownDelta==0,
                "Gauge rewound a later live endpoint.");
        }
        ExpectBad(()=>ActivityResultGaugePresentation.At(-1,0,0,100,0));
        ExpectBad(()=>ActivityResultGaugePresentation.At(0,101,0,100,0));
        ExpectBad(()=>ActivityResultGaugePresentation.At(0,0,101,100,0));
        ExpectBad(()=>ActivityResultGaugePresentation.At(0,0,0,0,0));
        ExpectBad(()=>ActivityResultGaugePresentation.At(0,0,0,100,float.NaN));
    }

    static void AuditFriendFatigue(ProgressionProfile profile,int fatigue)
    {
        var run=Fresh(profile,fatigue);var life=Settled(run,FriendRestPresentation.UriyaActivityId);
        var receipt=life.Settlement.Receipts[0];
        Check(receipt.TotalAwardedXp==12 && receipt.StatChanges.Count==2 && receipt.HasResources,
            "Friend activity XP or resources changed.");
        int before=receipt.ResourceChange.BeforeFatigue,after=receipt.ResourceChange.AfterFatigue;
        Check(before==fatigue && after==Math.Max(0,fatigue-20),"Friend fatigue clamp changed.");
        var go=Fixture("Friend fatigue",run,life,out var ui);
        try
        {
            string playerBefore=JsonUtility.ToJson(run.PlayerState);
            Field(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble+10);
            var initial=ui.CurrentActivityFatigueGauge;
            Check(initial.HasValue && initial.Value.CurrentValue==before && initial.Value.ShownDelta==0,
                "Friend fatigue gauge does not begin at before value.");
            Field(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble-100);
            var complete=ui.CurrentActivityFatigueGauge;
            Check(complete.HasValue && complete.Value.CurrentValue==after && complete.Value.ActualDelta==after-before,
                "Friend fatigue gauge does not end at actual clamped fatigue.");
            Check(playerBefore==JsonUtility.ToJson(run.PlayerState),"Reading result fatigue awarded resources or XP.");
            Field(run.PlayerState,"fatigue",after+3);
            var later=ui.CurrentActivityFatigueGauge;
            Check(later.HasValue && !later.Value.IsCurrentEndpoint && later.Value.CurrentValue==after+3 && later.Value.ShownDelta==0,
                "Fatigue gauge rewound later player state.");
        }
        finally{UnityEngine.Object.DestroyImmediate(go);}
    }

    static void AuditActivityAffinity(ProgressionProfile profile,string mode)
    {
        PlanActivityCard card=null;
        foreach(var row in catalog.Cards)
            if(row.ModeId.Value==mode && !string.IsNullOrEmpty(row.OwnerNpcId.Value) &&
                (mode=="VISIT" || row.FamiliarityGain>0)){card=row;break;}
        Check(card!=null,"Affinity activity fixture missing:"+mode);
        var run=Fresh(profile,15);var life=Settled(run,card.ActivityId.Value);
        int amount=mode=="WORK"?2:4;
        string source=mode=="VISIT"?"VISIT_GREETING:0:0:V119_AUDIT":mode+":0:0:"+card.ActivityId.Value;
        Check(TrustQuestService.TryRecordScheduledAffinity(run,card.OwnerNpcId.Value,amount,0,source,out var activity,out var reason),
            "Scheduled affinity fixture failed:"+reason);
        var go=Fixture("Scheduled "+mode,run,life,out var ui);
        try
        {
            string playerBefore=JsonUtility.ToJson(run.PlayerState);
            int relationBefore=run.RelationStates.GetFamiliarityOrDefault(card.OwnerNpcId.Value);
            Check(ReferenceEquals(ui.CurrentActivityAffinityGain,activity),"Result did not select this slot's affinity receipt:"+mode);
            Check(Get<AffinityGainReceipt>(ui,"PendingEventAffinityGain")==null,"Scheduled gain leaked into event toast queue.");
            Field(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble+10);
            var initial=ui.CurrentActivityAffinityGauge;
            Check(initial.HasValue && initial.Value.CurrentValue==activity.AffinityBefore,"Affinity gauge does not begin at recorded before.");
            Field(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble-100);
            var complete=ui.CurrentActivityAffinityGauge;
            Check(complete.HasValue && complete.Value.CurrentValue==activity.AffinityAfter && complete.Value.ActualDelta==activity.ActualDelta,
                "Affinity result endpoint differs:"+mode);
            Check(playerBefore==JsonUtility.ToJson(run.PlayerState) &&
                relationBefore==run.RelationStates.GetFamiliarityOrDefault(card.OwnerNpcId.Value),"Reading affinity gauge mutated gameplay.");
            Check(TrustQuestService.TryRecordUnscheduledAffinity(run,card.OwnerNpcId.Value,3,"EVENT_V119_"+mode,out var story,out reason),
                "Event affinity fixture failed:"+reason);
            Check(ReferenceEquals(Get<AffinityGainReceipt>(ui,"PendingEventAffinityGain"),story),
                "Pending scheduled receipt blocked the separate event affinity queue.");
            var drift=ui.CurrentActivityAffinityGauge;
            Check(drift.HasValue && !drift.Value.IsCurrentEndpoint && drift.Value.CurrentValue==story.AffinityAfter && drift.Value.ShownDelta==0,
                "Activity gauge rewound later event affinity.");
            int afterStory=run.RelationStates.GetFamiliarityOrDefault(card.OwnerNpcId.Value);
            Check((bool)Call(ui,"AcknowledgeActivityResultAffinity"),"Activity feedback acknowledgement failed.");
            Check(activity.FeedbackAcknowledged && !story.FeedbackAcknowledged &&
                ReferenceEquals(Get<AffinityGainReceipt>(ui,"PendingEventAffinityGain"),story),"Activity result consumed an event toast.");
            Check((bool)Call(ui,"AcknowledgeActivityResultAffinity") &&
                afterStory==run.RelationStates.GetFamiliarityOrDefault(card.OwnerNpcId.Value) &&
                playerBefore==JsonUtility.ToJson(run.PlayerState),"Repeated result acknowledgement regranted effects.");
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            var saved=RoundTrip(run);
            Check(saved.TrustQuests.FindAffinityGain(card.OwnerNpcId.Value,source).FeedbackAcknowledged &&
                !saved.TrustQuests.FindAffinityGain(card.OwnerNpcId.Value,"EVENT_V119_"+mode).FeedbackAcknowledged &&
                saved.RelationStates.GetFamiliarityOrDefault(card.OwnerNpcId.Value)==afterStory,
                "JSON restore changed feedback ownership or affinity.");
        }
        finally{UnityEngine.Object.DestroyImmediate(go);}
    }

    static void AuditVisitResultBoundary()
    {
        var card=catalog.FindCard("ACT_VISIT_CHIEF");Check(card!=null,"Visit fixture missing.");
        var run=Fresh(ProgressionProfiles.Current,15);var life=Settled(run,card.ActivityId.Value);
        var go=Fixture("Visit result transition",run,life,out var ui);
        var texture=new Texture2D(1,1);
        try
        {
            ui.SetPresentationBackground(texture);
            string playerBefore=JsonUtility.ToJson(run.PlayerState);
            int nextBefore=life.Settlement.NextSlotIndex;
            Check((bool)Call(ui,"BeginVisitResultPresentation"),"Visit result boundary rejected completed activity fixture.");
            Check(ui.IsVisitResultPresentation && !ui.IsVisitPresentation,"Visit result still routes to dialogue.");
            Check(ReferenceEquals(Get<Texture2D>(ui,"backgroundImage"),texture) && ui.PresentedLocalBlackAlpha==0 &&
                Get<Action>(ui,"visitExitAction")==null,"Visit result changed background or queued black exit.");
            Check(ui.PresentedVisitResultAlpha>=0 && ui.PresentedVisitResultAlpha<=1 &&
                nextBefore==life.Settlement.NextSlotIndex && playerBefore==JsonUtility.ToJson(run.PlayerState),
                "Visit result auto-advanced or mutated effects.");
            string readyTag=(string)Call(ui,"VisitResultReadyTag",0);
            Check(run.MemoryState.ContainsGlobalTag(readyTag),"Visit result cursor was not checkpointed.");
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            var saved=RoundTrip(run);
            Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),saved.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),saved.PlayerState.GrowthProfile),
                StatXpOverflowPolicy.Discard,saved.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),
                out var restored,out var reason),"Visit result progression resume failed:"+reason);
            var restoredGo=Fixture("Restored visit result",saved,restored,out var restoredUi);
            try
            {
                Call(restoredUi,"ObserveResults",false);
                Check(restoredUi.IsVisitResultPresentation && !restoredUi.IsVisitPresentation &&
                    restored.Settlement.NextSlotIndex==nextBefore,"Restored completed visit replayed dialogue or advanced.");
            }
            finally{UnityEngine.Object.DestroyImmediate(restoredGo);}
        }
        finally{UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(texture);}
    }

    static RunState Fresh(ProgressionProfile profile,int fatigue)
    {
        var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
        if(profile==ProgressionProfiles.Current)Check(run.TryInitializeProgressionProfile(profile),"Current profile initialization failed.");
        Field(run.PlayerState,"gold",1000);Field(run.PlayerState,"fatigue",fatigue);FreeTags(run);return run;
    }
    static HalfMonthXpProgression Settled(RunState run,string activityId)
    {
        var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),
            StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
        for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,slot==0?activityId:Rest,out _),"Fixture draft failed.");
        Check(life.TryConfirmPlan(out _) && life.TryApplySlot(life.Plan,0,out _,out _),"Fixture confirmation/settlement failed:"+activityId);
        run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);return life;
    }
    static GameObject Fixture(string name,RunState run,HalfMonthXpProgression life,out HalfMonthPlanPlayTest ui)
    {
        var go=new GameObject("Owned V119 "+name);go.SetActive(false);ui=go.AddComponent<HalfMonthPlanPlayTest>();
        Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",resources);Field(ui,"configuredResources",resources.CreatePolicy());
        Field(ui,"progression",life);Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",false);
        Field(ui,"requireChiefOnboarding",true);Field(ui,"currentScreen",PlanScreen.Results);Field(ui,"resultActivitySlot",0);
        Field(ui,"lifePresentationStarted",true);Field(ui,"localBlackAlpha",0f);return go;
    }
    static RunState RoundTrip(RunState run)
    {
        Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Fixture serialization rejected.");
        Check(RunStateJsonSerializer.TryDeserialize(json,out var saved) && saved.TryUpgradeLegacyVersion(),"Fixture deserialize rejected.");
        return saved;
    }
    static void FreeTags(RunState run)
    {
        foreach(string tag in new[]{HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag,
            HalfMonthPlanPlayTest.ChiefVisitGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefScheduleGuideStartedTag,
            HalfMonthPlanPlayTest.ChiefFirstGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefSecondGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.EconomyGuideEligibleTag,
            HalfMonthPlanPlayTest.WorkGuideAcknowledgedTag,HalfMonthPlanPlayTest.WorkGuideCompletedTag,
            HalfMonthPlanPlayTest.LearnGuideAcknowledgedTag,HalfMonthPlanPlayTest.LearnGuideCompletedTag,
            HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag,HalfMonthPlanPlayTest.EconomyFreeAcknowledgedTag,
            HalfMonthPlanPlayTest.MemoryGuideStartedTag,HalfMonthPlanPlayTest.MemoryGuideAcknowledgedTag,
            HalfMonthPlanPlayTest.MemoryGuideOpenedTag,HalfMonthPlanPlayTest.MemoryGuideSelectedTag,HalfMonthPlanPlayTest.MemoryGuideCompleteTag})
            run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
    }
    static object Call(object target,string name,params object[] args)
    {
        var method=target.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(method==null)throw new MissingMethodException(target.GetType().FullName,name);
        return method.Invoke(target,args);
    }
    static T Get<T>(object target,string name)
    {
        var type=target.GetType();var property=type.GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(property!=null)return (T)property.GetValue(target);
        var field=type.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field==null)throw new MissingFieldException(type.FullName,name);return (T)field.GetValue(target);
    }
    static void Field(object target,string name,object value)
    {
        var field=target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field==null)throw new MissingFieldException(target.GetType().FullName,name);field.SetValue(target,value);
    }
    static void ExpectBad(Action action)
    {
        bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}
        Check(rejected,"Invalid gauge input was accepted.");
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
}
#endif
