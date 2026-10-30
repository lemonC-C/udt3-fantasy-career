#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

public static class FriendRestV118Audit
{
    const string Evidence = "D:/unity/project/UDT3/Review/friend_rest_v118_20261027/";
    const string LegacyFriend = "ACT_REST_FRIEND", Rest = "ACT_REST_HOME", Leadership = "STAT_LEADERSHIP";
    sealed class Choice
    {
        public readonly string Id,Name,FriendId,Secondary,Art,Background,Location;
        public Choice(string suffix,string name,string stat,string art,string background,string location)
        {
            Id="ACT_REST_FRIEND_"+suffix;Name=name;FriendId="FRIEND_"+suffix;Secondary=stat;
            Art="ART_REST_FRIEND_"+art;Background="REST_FRIEND_"+background;Location=location;
        }
    }
    static readonly Choice[] Choices = {
        new Choice("URIYA","우리야","STAT_STAMINA","WALK","WALK","광장분수"),
        new Choice("DEBORAH","드보라","STAT_EMPATHY","PICNIC","PICNIC","오두막"),
        new Choice("TIMOTHY","디모데","STAT_INTUITION","TEA","TEA","여관")
    };
    static ActivityPlanCatalog catalog;
    static LifeResourceDefinition resources;
    static int checks;
    [Serializable] sealed class Curriculum { public Entry[] rows; }
    [Serializable] sealed class Entry { public string activityId; public Grant[] legacy,current; }
    [Serializable] sealed class Grant { public string statId; public int xp; }

    public static void Execute()
    {
        try
        {
            Check(Application.isBatchMode && !Application.isPlaying &&
                Path.GetFullPath(Application.dataPath).Replace('\\','/') == "D:/Temp/UDT3TrustQuestAudit_20261020/Assets",
                "Owned clone and edit-mode batch required.");
            catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(catalog!=null && resources!=null,"Production assets missing.");
            string before=JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources);
            catalog.Validate(); resources.Validate(catalog);
            AuditCardsAndGrowth();
            AuditMenuAndAffordability();
            foreach(var profile in new[]{ProgressionProfiles.Legacy,ProgressionProfiles.Current})
            {
                foreach(var choice in Choices)
                {
                    AuditReceiptAndResume(profile,15,choice);
                    AuditReceiptAndResume(profile,57,choice);
                }
                AuditReceiptAndResume(profile,15,null);
                AuditReceiptAndResume(profile,57,null);
            }
            AuditScenesArtAndBackgrounds();
            WindowsV118Build.AuditPresentation();
            Check(before==JsonUtility.ToJson(catalog)+JsonUtility.ToJson(resources),"Audit changed production assets.");
            File.WriteAllText(Evidence+"friend_rest_audit.txt","PASS | Assertions:"+checks+
                " | Three selectable friend cards in requested order | Hidden legacy card retained for saves"+
                " | Leadership8 plus requested secondary4 for both profiles | Original42 XP vectors unchanged"+
                " | Actual menu registration and gold/energy rejection | Onboarding gates preserved"+
                " | Two-stat exact-once settlement and fatigue clamp | JSON restore without replay"+
                " | Legacy5XP receipt compatible | Explicit friend stable across seeds and resumes"+
                " | Exact requested seasonal place backgrounds | Scene art and visit art loaded"+
                " | No user save/PlayerPrefs access | Scope:in-memory API fixtures and layout measurements, not a rendered playthrough");
            Debug.Log("[UDT3] FRIEND REST V118 AUDIT PASS | Assertions:"+checks);
            EditorApplication.Exit(0);
        }
        catch(Exception error)
        {
            File.WriteAllText(Evidence+"friend_rest_failure.txt",error.ToString());
            Debug.LogError(error); EditorApplication.Exit(1);
        }
    }

    static void AuditCardsAndGrowth()
    {
        Check(catalog.Cards.Count==46,"Expected original42, legacy friend and three explicit friends.");
        int friends=0,direct=0;
        foreach(var card in catalog.Cards)
        {
            if(card.ModeId.Value=="REST_FRIEND")friends++;
            if(!FriendRestPresentation.IsDirectActivity(card.ActivityId.Value))continue;
            Check(direct<Choices.Length && card.ActivityId.Value==Choices[direct].Id,"Friend card order changed.");
            var choice=Choices[direct++];
            Check(card.DisplayName==choice.Name && card.PrimaryStatId.Value==Leadership && card.PrimaryXp==8 &&
                card.SecondaryXpRewards.Count==1 && card.SecondaryXpRewards[0].StatId.Value==choice.Secondary &&
                card.SecondaryXpRewards[0].Xp==4 && card.TotalXp==12,"Requested card XP or name differs:"+choice.Id);
            Check(card.EffectiveVisitsPerHalfMonth==0 && card.FamiliarityGain==0 && string.IsNullOrEmpty(card.OwnerNpcId.Value) &&
                card.RequirementKind==ActivityRequirementKind.None,"Friend acquired an unrequested visit/relationship gate:"+choice.Id);
            CheckCost(choice.Id);
        }
        Check(friends==4 && direct==3,"Visible choices or retained legacy friend count differs.");
        var legacy=catalog.FindCard(LegacyFriend);
        Check(legacy!=null && legacy.PrimaryStatId.Value==Leadership && legacy.PrimaryXp==5 &&
            legacy.SecondaryXpRewards.Count==0,"Legacy card XP was rewritten.");
        CheckCost(LegacyFriend);
        var old=JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>("Growth/ProgressionCurriculumV17").text);
        Check(old.rows.Length==42,"Immutable original curriculum changed.");
        foreach(var profile in new[]{ProgressionProfiles.Legacy,ProgressionProfiles.Current})
        {
            foreach(var row in old.rows)
            {
                var input=ProgressionActivityRules.ResolveGrowth(catalog.FindCard(row.activityId),profile);
                var expected=profile.UsesCurrentCurriculum?row.current:row.legacy;
                Check(input.XpGrants.Count==expected.Length,"Original grant count changed:"+row.activityId);
                for(int i=0;i<expected.Length;i++)Check(input.XpGrants[i].StatId==expected[i].statId &&
                    input.XpGrants[i].Xp==expected[i].xp,"Original grant changed:"+row.activityId);
            }
            foreach(var choice in Choices)
            {
                var input=ProgressionActivityRules.ResolveGrowth(catalog.FindCard(choice.Id),profile);
                Check(input.XpGrants.Count==2 && input.TotalXp==12 && input.StatId==Leadership &&
                    input.XpGrants[0].StatId==Leadership && input.XpGrants[0].Xp==8 &&
                    input.XpGrants[1].StatId==choice.Secondary && input.XpGrants[1].Xp==4,
                    "Explicit XP vector differs:"+choice.Id+" / "+profile.Id);
            }
            var legacyInput=ProgressionActivityRules.ResolveGrowth(legacy,profile);
            Check(legacyInput.XpGrants.Count==1 && legacyInput.TotalXp==5 && legacyInput.StatId==Leadership,
                "Legacy5XP definition changed across profiles.");
        }
    }

    static void CheckCost(string id)
    {
        var cost=resources.Resolve(catalog,id);
        Check(cost.EnergyCost==8 && cost.GoldDeltaBase==-5 && cost.FatigueDelta==-20 && !cost.IsWage,
            "Existing rest resource tuning changed:"+id);
    }

    static void AuditMenuAndAffordability()
    {
        var run=Fresh(ProgressionProfiles.Current,40,0); var life=Life(run);
        var go=new GameObject("Owned V118 friend choice menu fixture");go.SetActive(false);
        var ui=go.AddComponent<HalfMonthPlanPlayTest>();
        try
        {
            Bind(ui,run,life);
            Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingRequiredTag);
            Check(ui.IsChiefOnboardingPending && !ui.IsActivityModeOpen("REST_FRIEND"),"Friend bypassed chief onboarding.");
            Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag);Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag);
            Check(ui.IsChiefFirstGuidePending && !ui.IsActivityModeOpen("REST_FRIEND"),"Friend bypassed first activity guide.");
            FreeTags(run);FreePlanningBoundary(life);
            Check(!ui.IsChiefScheduleGuideBlocking && !ui.IsMemoryGuidePending && !ui.IsChiefGuidedSlotLocked(0) &&
                ui.IsActivityModeOpen("REST_FRIEND"),"Free planning fixture did not reach free activity boundary:"+State(ui));
            Check(ui.SelectMode("REST_FRIEND"),"Friend kind selection failed:"+State(ui));
            var listed=new List<string>();
            foreach(var card in catalog.Cards)if((bool)typeof(HalfMonthPlanPlayTest).GetMethod("IsListedActivity",
                BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui,new object[]{card}))listed.Add(card.ActivityId.Value);
            Check(listed.Count==3 && listed[0]==Choices[0].Id && listed[1]==Choices[1].Id && listed[2]==Choices[2].Id,
                "Actual friend choice list is not the requested three cards.");
            Check(ui.ActivityMenuEventCount("REST_FRIEND")==3,"Friend count includes hidden legacy activity.");
            Check(!ui.ChooseActivity(LegacyFriend) && string.IsNullOrEmpty(life.Plan.GetSlot(0)),"Hidden legacy card can be newly chosen.");
            foreach(var choice in Choices)
            {
                Check(ui.IsActivityAvailable(choice.Id) && ui.ChooseActivity(choice.Id) && life.Plan.GetSlot(0)==choice.Id,
                    "Actual explicit friend registration failed:"+choice.Id+" / "+State(ui));
            }
            var poor=Fresh(ProgressionProfiles.Current,4,0);FreeTags(poor);var poorLife=Life(poor);FreePlanningBoundary(poorLife);
            Bind(ui,poor,poorLife);
            Check(ui.SelectMode("REST_FRIEND"),"Poor fixture mode selection failed:"+State(ui));
            Check(!ui.ChooseActivity(Choices[0].Id) && ui.IsGoldShortageFeedbackActive && string.IsNullOrEmpty(poorLife.Plan.GetSlot(0)),
                "Gold shortage registered a friend.");
            var exhausted=Fresh(ProgressionProfiles.Current,40,80);FreeTags(exhausted);var tiredLife=Life(exhausted);FreePlanningBoundary(tiredLife);
            Bind(ui,exhausted,tiredLife);
            Check(ui.SelectMode("REST_FRIEND") && ui.ChooseActivity(Choices[0].Id),"First8-energy choice rejected:"+State(ui));
            Check(ui.SelectSlot(1) && ui.ChooseActivity(Choices[1].Id),"Second8-energy choice rejected:"+State(ui));
            Check(ui.SelectSlot(2) && !ui.ChooseActivity(Choices[2].Id) && ui.IsEnergyShortageFeedbackActive &&
                string.IsNullOrEmpty(tiredLife.Plan.GetSlot(2)),"Third choice exceeded energy without rejection.");
            Check(exhausted.PlayerState.EnergyBudgetCurrent==20 && exhausted.PlayerState.Fatigue==80 && exhausted.PlayerState.Gold==40,
                "Planning charged costs or awarded rest early.");
        }
        finally{UnityEngine.Object.DestroyImmediate(go);}
    }

    static void AuditReceiptAndResume(ProgressionProfile profile,int fatigue,Choice choice)
    {
        string id=choice==null?LegacyFriend:choice.Id;
        var run=Fresh(profile,20,fatigue);var life=Life(run);
        for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,i==0?id:Rest,out _),"Receipt fixture draft rejected.");
        string before=JsonUtility.ToJson(run.PlayerState);
        Check(life.TryConfirmPlan(out _),"Friend choice confirmation failed:"+id);
        Check(before==JsonUtility.ToJson(run.PlayerState),"Confirming plan awarded XP or rest.");
        int initialEnergy=run.PlayerState.EnergyBudgetCurrent;
        var input=ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),profile);
        var expected=new Dictionary<string,StatGrowthResult>();
        foreach(var grant in input.XpGrants)
        {
            Check(run.PlayerState.TryGetStatProgress(grant.StatId,out int beforeValue,out int beforeXp),"Fixture stat missing:"+grant.StatId);
            expected[grant.StatId]=StatGrowthCalculator.EvaluateFromProgress(beforeValue,beforeXp,grant.Xp,profile);
        }
        Check(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Explicit friend settlement failed:"+id);
        Check(receipt.ActivityId==id && receipt.TotalAwardedXp==(choice==null?5:12) && receipt.StatChanges.Count==(choice==null?1:2) &&
            receipt.HasResources,"Receipt XP vector differs:"+id);
        Check(run.PlayerState.Gold==15 && run.PlayerState.EnergyBudgetCurrent==initialEnergy-8 &&
            run.PlayerState.Fatigue==Math.Max(0,fatigue-20),"Rest resources not applied once:"+id);
        foreach(var pair in expected)
        {
            Check(run.PlayerState.TryGetStatProgress(pair.Key,out int actualValue,out int actualXp) && actualValue==pair.Value.Value &&
                actualXp==pair.Value.XpIntoCurrentValue,"Stat endpoint differs:"+id+" / "+pair.Key);
        }
        string settled=JsonUtility.ToJson(run.PlayerState);
        Check(!life.TryApplySlot(life.Plan,0,out _,out _) && settled==JsonUtility.ToJson(run.PlayerState),"Duplicate claim applied:"+id);
        run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Choice serialization failed:"+id);
        Check(RunStateJsonSerializer.TryDeserialize(json,out var saved) && saved.TryUpgradeLegacyVersion(),"Choice deserialization failed:"+id);
        Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),saved.PlayerState,catalog.IsKnownActivity,
            activity=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(activity),saved.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,
            saved.LifeProgress,resources.CreatePolicy(),activity=>resources.Resolve(catalog,activity),out var resumed,out var reason),
            "Choice progression restore failed:"+id+" / "+reason);
        Check(settled==JsonUtility.ToJson(saved.PlayerState) && resumed.Settlement.NextSlotIndex==1 &&
            !resumed.TryApplySlot(resumed.Plan,0,out _,out _),"Restore replayed payout:"+id);
        var originalScene=FriendRestPresentation.Resolve(id,run.RunSeed,life.HalfMonthOffset,0);
        var restoredScene=FriendRestPresentation.Resolve(id,saved.RunSeed,resumed.HalfMonthOffset,0);
        Check(originalScene.FriendId==restoredScene.FriendId && originalScene.IllustrationKey==restoredScene.IllustrationKey,
            "Friend identity changed after restore:"+id);
        var go=new GameObject("Owned V118 friend result fixture");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();
        try
        {
            Bind(ui,saved,resumed);Field(ui,"currentScreen",PlanScreen.Results);Field(ui,"resultActivitySlot",0);
            Check(ui.IsActivityDayPresentation && ui.CurrentFriendRestScene!=null && ui.CurrentFriendRestScene.FriendId==restoredScene.FriendId &&
                ui.CurrentPresentationActivityModeId==restoredScene.BackgroundModeId,"Actual result route differs:"+id);
        }
        finally{UnityEngine.Object.DestroyImmediate(go);}
        Check(resumed.TryApplySlot(resumed.Plan,1,out var next,out _) && next.ActivityId==Rest && saved.PlayerState.Gold==15 &&
            saved.PlayerState.EnergyBudgetCurrent==initialEnergy-8,"Following rest replayed cost or increased current energy.");
    }

    static void AuditScenesArtAndBackgrounds()
    {
        var mediaCatalog=Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia");
        Check(mediaCatalog!=null,"Background catalog missing.");
        string[] seasons={"봄","여름","가을","겨울"};
        using(var media=new ActivityIllustrationMedia())
        {
            foreach(var choice in Choices)
            {
                for(int month=1;month<=12;month++)
                {
                    string path="Assets/_UDT3/Art/BG/"+choice.Location+" "+seasons[SeasonalBackgrounds.SeasonIndex(month)]+".png";
                    var expected=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    Check(expected!=null && ReferenceEquals(mediaCatalog.ForMode(choice.Background,month),expected),
                        "Requested place/season background differs:"+choice.Id+" / "+path);
                }
                var texture=media.ForActivity(choice.Art);
                Check(texture!=null && ReferenceEquals(texture,media.ForActivity(choice.Id)),"Direct friend illustration missing:"+choice.Id);
                foreach(int seed in new[]{int.MinValue,-1,0,1,123456789,int.MaxValue})
                foreach(int half in new[]{0,2,119})for(int slot=0;slot<4;slot++)
                {
                    var scene=FriendRestPresentation.Resolve(choice.Id,seed,half,slot);
                    Check(scene.FriendId==choice.FriendId && scene.FriendName==choice.Name && scene.IllustrationKey==choice.Art &&
                        scene.BackgroundModeId==choice.Background,"Explicit friend changed with seed/date/slot:"+choice.Id);
                    Check(ReferenceEquals(texture,media.ForActivity(choice.Id,seed,half,slot)),"Context loader ignored selected friend:"+choice.Id);
                }
            }
            foreach(int seed in new[]{int.MinValue,-1,0,1,123456789,int.MaxValue})for(int slot=0;slot<4;slot++)
            {
                uint hash=2166136261u;string label=seed.ToString(CultureInfo.InvariantCulture)+"|friend:2:"+slot;
                unchecked{foreach(char character in label)hash=(hash^character)*16777619u;}
                int index=(int)(hash/4294967296.0*3);var legacy=FriendRestPresentation.Resolve(LegacyFriend,seed,2,slot);
                Check(legacy.FriendId==Choices[index].FriendId && legacy.FriendId==FriendRestPresentation.Resolve(seed,2,slot).FriendId,
                    "Old seeded friend changed for existing saves.");
            }
            var visit=media.ForActivity("ACT_VISIT_CHIEF");
            Check(visit!=null && ReferenceEquals(visit,media.ForActivity("ART_VISIT_CONVERSATION")),"Visit conversation image regressed.");
        }
    }

    static RunState Fresh(ProgressionProfile profile,int gold,int fatigue)
    {
        var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
        if(profile==ProgressionProfiles.Current)Check(run.TryInitializeProgressionProfile(profile),"Current profile initialization failed.");
        Field(run.PlayerState,"gold",gold);Field(run.PlayerState,"fatigue",fatigue);return run;
    }
    static HalfMonthXpProgression Life(RunState run)=>new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
        id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,
        resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
    static void Bind(HalfMonthPlanPlayTest ui,RunState run,HalfMonthXpProgression life)
    {
        Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",resources);Field(ui,"configuredResources",resources.CreatePolicy());
        Field(ui,"progression",life);Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",false);
        Field(ui,"requireChiefOnboarding",true);Field(ui,"currentScreen",PlanScreen.ActivityKinds);
        Field(ui,"selectedSlot",0);Field(ui,"selectedModeId","");
    }
    static void FreePlanningBoundary(HalfMonthXpProgression life)
    {
        // Explicit completed-guides April boundary; not a claimed natural onboarding playthrough.
        typeof(HalfMonthXpProgression).GetProperty("HalfMonthOffset").SetValue(life,2);Field(life,"historyKnownFromOffset",2);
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
            HalfMonthPlanPlayTest.MemoryGuideOpenedTag,HalfMonthPlanPlayTest.MemoryGuideSelectedTag,HalfMonthPlanPlayTest.MemoryGuideCompleteTag})Tag(run,tag);
    }
    static string State(HalfMonthPlanPlayTest ui)=>"Half="+ui.HalfMonthOffset+",Guide="+ui.IsChiefScheduleGuideBlocking+
        ",Memory="+ui.IsMemoryGuidePending+",SaveBlocked="+ui.IsSaveBlocked+",Feedback="+
        typeof(HalfMonthPlanPlayTest).GetField("feedback",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
    static void Field(object target,string name,object value)
    {
        var field=target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field==null)throw new MissingFieldException(target.GetType().FullName,name);field.SetValue(target,value);
    }
    static void Tag(RunState run,string tag)=>run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
}
#endif
