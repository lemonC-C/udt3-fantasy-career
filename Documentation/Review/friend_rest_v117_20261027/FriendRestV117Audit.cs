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

public static class FriendRestV117Audit
{
    const string Evidence = "D:/unity/project/UDT3/Review/friend_rest_v117_20261027/";
    const string Friend = "ACT_REST_FRIEND", Rest = "ACT_REST_HOME", Leadership = "STAT_LEADERSHIP";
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
            catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(catalog != null && resources != null, "Production assets missing.");
            string before = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(resources);
            catalog.Validate(); resources.Validate(catalog);
            AuditCardAndGrowth();
            AuditMenuAndAffordability();
            foreach (var profile in new[] { ProgressionProfiles.Legacy, ProgressionProfiles.Current })
            {
                AuditReceiptAndResume(profile,15);
                AuditReceiptAndResume(profile,57);
            }
            AuditScenesAndArt();
            WindowsV117Build.AuditPresentation();
            Check(before == JsonUtility.ToJson(catalog) + JsonUtility.ToJson(resources), "Audit changed production configuration.");
            File.WriteAllText(Evidence + "friend_rest_audit.txt", "PASS | Assertions:" + checks +
                " | Single friend card | Original42 XP grant vectors preserved for both profiles | Leadership5" +
                " | Chief and first-guide gates | Free planning activation | Gold and energy rejection" +
                " | Exact-once settlement | Fatigue clamp | JSON save/restore | Seeded3 friend scene parity" +
                " | Visit conversation art | Shared Texture2D resources | No user save/PlayerPrefs access" +
                " | Scope:in-memory API fixtures, not a rendered playthrough");
            Debug.Log("[UDT3] FRIEND REST V117 AUDIT PASS | Assertions:" + checks);
            EditorApplication.Exit(0);
        }
        catch(Exception error)
        {
            File.WriteAllText(Evidence + "friend_rest_failure.txt", error.ToString());
            Debug.LogError(error); EditorApplication.Exit(1);
        }
    }

    static void AuditCardAndGrowth()
    {
        int count = 0;
        foreach(var card in catalog.Cards) if(card.ModeId.Value == "REST_FRIEND") count++;
        var friend = catalog.FindCard(Friend);
        Check(count == 1 && friend != null && catalog.Cards.Count == 43, "Expected original42 plus one friend activity.");
        Check(friend.PrimaryStatId.Value == Leadership && friend.PrimaryXp == 5 && friend.TotalXp == 5 &&
            friend.EffectiveVisitsPerHalfMonth == 0 && friend.FamiliarityGain == 0 &&
            string.IsNullOrEmpty(friend.OwnerNpcId.Value), "Friend XP/visit/relationship identity differs.");
        Check(friend.RequirementKind == ActivityRequirementKind.None, "Unexpected friend unlock gate.");
        var cost = resources.Resolve(catalog,Friend);
        Check(cost.EnergyCost == 8 && cost.GoldDeltaBase == -5 && cost.FatigueDelta == -20 && !cost.IsWage,
            "Existing friend resource tuning changed.");
        var old = JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>("Growth/ProgressionCurriculumV17").text);
        Check(old.rows.Length == 42, "Immutable curriculum was replaced.");
        foreach(var profile in new[] { ProgressionProfiles.Legacy,ProgressionProfiles.Current })
        {
            foreach(var row in old.rows)
            {
                var input = ProgressionActivityRules.ResolveGrowth(catalog.FindCard(row.activityId),profile);
                var expected = profile.UsesCurrentCurriculum ? row.current : row.legacy;
                Check(input.XpGrants.Count == expected.Length, "Existing grant count changed:" + row.activityId);
                for(int i=0;i<expected.Length;i++) Check(input.XpGrants[i].StatId == expected[i].statId &&
                    input.XpGrants[i].Xp == expected[i].xp,"Existing XP changed:" + row.activityId);
            }
            var friendInput = ProgressionActivityRules.ResolveGrowth(friend,profile);
            Check(friendInput.StatId == Leadership && friendInput.TotalXp == 5 && friendInput.XpGrants.Count == 1,
                "New friend XP definition differs across registered profiles.");
        }
    }

    static RunState Fresh(ProgressionProfile profile,int gold,int fatigue)
    {
        var run = RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
        if(profile == ProgressionProfiles.Current) Check(run.TryInitializeProgressionProfile(profile),"Current profile initialization failed.");
        Field(run.PlayerState,"gold",gold); Field(run.PlayerState,"fatigue",fatigue);
        return run;
    }

    static HalfMonthXpProgression Life(RunState run)
    {
        return new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),
            StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id => resources.Resolve(catalog,id));
    }

    static void AuditMenuAndAffordability()
    {
        var run = Fresh(ProgressionProfiles.Current,40,0);
        var life = Life(run);
        var go = new GameObject("Owned V117 friend menu fixture"); go.SetActive(false);
        var ui = go.AddComponent<HalfMonthPlanPlayTest>();
        try
        {
            Bind(ui,run,life);
            Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingRequiredTag);
            Check(ui.IsChiefOnboardingPending && !ui.IsActivityModeOpen("REST_FRIEND"),"Friend bypassed initial chief gate.");
            Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag);
            Tag(run,HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag);
            Check(ui.IsChiefFirstGuidePending && !ui.IsActivityModeOpen("REST_FRIEND"),"Friend bypassed first activity guide.");
            FreeTags(run);
            FreePlanningBoundary(life);
            Check(!ui.IsChiefOnboardingPending && !ui.IsChiefFirstGuidePending && !ui.IsChiefSecondGuidePending &&
                !ui.IsWorkGuidePending && !ui.IsLearnGuidePending && !ui.IsEconomyFreePopupOpen &&
                !ui.IsChiefFreeGuidePopupOpen && !ui.IsMemoryGuidePending && !ui.IsChiefGuidedSlotLocked(0),
                "Free planning fixture still has an active guide or reserved slot:" + State(ui));
            Check(!ui.IsChiefScheduleGuideBlocking && ui.IsActivityModeOpen("REST_FRIEND") && ui.IsActivityAvailable(Friend),
                "Friend mode did not activate for free planning:" + State(ui));
            Check(ui.SelectMode("REST_FRIEND"),"Free friend mode selection failed:" + State(ui));
            Check(ui.ChooseActivity(Friend),"Actual friend plan registration failed:" + State(ui));
            Check(life.Plan.GetSlot(0) == Friend,"Successful friend registration did not update the selected slot.");

            var poor = Fresh(ProgressionProfiles.Current,4,0); FreeTags(poor); var poorLife = Life(poor);
            FreePlanningBoundary(poorLife);
            Bind(ui,poor,poorLife);
            Check(ui.SelectMode("REST_FRIEND"),"Poor fixture mode selection failed:" + State(ui));
            Check(!ui.ChooseActivity(Friend) && ui.IsGoldShortageFeedbackActive && string.IsNullOrEmpty(poorLife.Plan.GetSlot(0)),
                "Gold shortage registered a friend activity.");
            var exhausted = Fresh(ProgressionProfiles.Current,40,80); FreeTags(exhausted); var tiredLife = Life(exhausted);
            FreePlanningBoundary(tiredLife);
            Bind(ui,exhausted,tiredLife);
            Check(ui.SelectMode("REST_FRIEND"),"Exhausted fixture mode selection failed:" + State(ui));
            Check(ui.ChooseActivity(Friend),"First8-energy friend registration failed:" + State(ui));
            Check(ui.SelectSlot(1),"Second slot selection failed:" + State(ui));
            Check(ui.ChooseActivity(Friend),"Second8-energy friend registration failed:" + State(ui));
            Check(ui.SelectSlot(2),"Third slot selection failed:" + State(ui));
            Check(!ui.ChooseActivity(Friend) && ui.IsEnergyShortageFeedbackActive && string.IsNullOrEmpty(tiredLife.Plan.GetSlot(2)),
                "Friend energy shortage did not preserve draft.");
            Check(exhausted.PlayerState.EnergyBudgetCurrent == 20 && exhausted.PlayerState.Fatigue == 80 &&
                exhausted.PlayerState.Gold == 40,"Planning awarded rest or charged resources early.");
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }

    static void Bind(HalfMonthPlanPlayTest ui,RunState run,HalfMonthXpProgression life)
    {
        Field(ui,"catalog",catalog); Field(ui,"resourceDefinition",resources); Field(ui,"configuredResources",resources.CreatePolicy());
        Field(ui,"progression",life); Field(ui,"lifeRunState",run); Field(ui,"persistLifeProgress",false);
        Field(ui,"requireChiefOnboarding",true); Field(ui,"currentScreen",PlanScreen.ActivityKinds);
        Field(ui,"selectedSlot",0); Field(ui,"selectedModeId","");
    }

    static void FreePlanningBoundary(HalfMonthXpProgression life)
    {
        // Explicit April-first-half UI boundary, not a claimed natural onboarding playthrough.
        // The actual March guide correctly retains locks on its already-authored slots0/1.
        typeof(HalfMonthXpProgression).GetProperty("HalfMonthOffset").SetValue(life,2);
        Field(life,"historyKnownFromOffset",2);
    }

    static string State(HalfMonthPlanPlayTest ui)
    {
        object Read(string name)=>typeof(HalfMonthPlanPlayTest).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(ui);
        bool canEdit=(bool)typeof(HalfMonthPlanPlayTest).GetMethod("CanEdit",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui,null);
        return "CanEdit="+canEdit+",ChiefPending="+ui.IsChiefOnboardingPending+",Guide="+ui.IsChiefScheduleGuideBlocking+
            ",First="+ui.IsChiefFirstGuidePending+",Second="+ui.IsChiefSecondGuidePending+
            ",Work="+ui.IsWorkGuidePending+",Learn="+ui.IsLearnGuidePending+",EconomyFree="+ui.IsEconomyFreePopupOpen+
            ",ChiefFree="+ui.IsChiefFreeGuidePopupOpen+",Memory="+ui.IsMemoryGuidePending+
            ",SaveBlocked="+ui.IsSaveBlocked+",Half="+ui.HalfMonthOffset+
            ",Slot="+Read("selectedSlot")+",Mode="+Read("selectedModeId")+",Feedback="+Read("feedback")+
            ",PersistenceError="+Read("persistenceError");
    }

    static void FreeTags(RunState run)
    {
        // Completed onboarding, both scheduling guides, both economy guides and the April card guide.
        // No guide-specific plan reservation tag is invented for the new free-planning half-month.
        foreach(string tag in new[] { HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag,
            HalfMonthPlanPlayTest.ChiefVisitGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefScheduleGuideStartedTag,
            HalfMonthPlanPlayTest.ChiefFirstGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefSecondGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.EconomyGuideEligibleTag,
            HalfMonthPlanPlayTest.WorkGuideAcknowledgedTag,HalfMonthPlanPlayTest.WorkGuideCompletedTag,
            HalfMonthPlanPlayTest.LearnGuideAcknowledgedTag,HalfMonthPlanPlayTest.LearnGuideCompletedTag,
            HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag,HalfMonthPlanPlayTest.EconomyFreeAcknowledgedTag,
            HalfMonthPlanPlayTest.MemoryGuideStartedTag,HalfMonthPlanPlayTest.MemoryGuideAcknowledgedTag,
            HalfMonthPlanPlayTest.MemoryGuideOpenedTag,HalfMonthPlanPlayTest.MemoryGuideSelectedTag,
            HalfMonthPlanPlayTest.MemoryGuideCompleteTag }) Tag(run,tag);
    }

    static void AuditReceiptAndResume(ProgressionProfile profile,int fatigue)
    {
        var run = Fresh(profile,20,fatigue); var life = Life(run);
        for(int i=0;i<4;i++) Check(life.Plan.TrySetSlot(i,i==0?Friend:Rest,out _),"Fixture plan slot failed.");
        string before = JsonUtility.ToJson(run.PlayerState);
        Check(life.TryConfirmPlan(out _),"Friend plan confirmation rejected.");
        Check(before == JsonUtility.ToJson(run.PlayerState),"Confirmation applied resources or XP early.");
        int initialEnergy = run.PlayerState.EnergyBudgetCurrent;
        run.PlayerState.TryGetStatProgress(Leadership,out int oldValue,out int oldXp);
        Check(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Friend settlement rejected.");
        Check(receipt.ActivityId == Friend && receipt.TotalAwardedXp == 5 && receipt.HasResources,
            "Friend receipt facts differ.");
        Check(run.PlayerState.Gold == 15 && run.PlayerState.EnergyBudgetCurrent == initialEnergy-8 &&
            run.PlayerState.Fatigue == Math.Max(0,fatigue-20),"Friend cost/rest was not applied exactly once.");
        var expected = StatGrowthCalculator.EvaluateFromProgress(oldValue,oldXp,5,profile);
        Check(run.PlayerState.TryGetStatProgress(Leadership,out int actual,out int xp) && actual == expected.Value &&
            xp == expected.XpIntoCurrentValue,"Leadership XP endpoint differs.");
        string settled = JsonUtility.ToJson(run.PlayerState);
        Check(!life.TryApplySlot(life.Plan,0,out _,out _) && settled == JsonUtility.ToJson(run.PlayerState),"Duplicate friend claim succeeded.");
        run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Friend receipt JSON serialization rejected.");
        Check(RunStateJsonSerializer.TryDeserialize(json,out var saved),"Friend receipt JSON restore rejected.");
        Check(saved.TryUpgradeLegacyVersion(),"Saved friend receipt version was invalid.");
        Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),saved.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),saved.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,
            saved.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out var resumed,out var reason),
            "Friend progression resume failed:" + reason);
        Check(settled == JsonUtility.ToJson(saved.PlayerState),"Resume replayed friend payout.");
        Check(resumed.Settlement.NextSlotIndex == 1 && !resumed.TryApplySlot(resumed.Plan,0,out _,out _),"Resumed friend claim replayed.");
        Check(resumed.TryApplySlot(resumed.Plan,1,out var next,out _) && next.ActivityId == Rest && saved.PlayerState.Gold == 15 &&
            saved.PlayerState.EnergyBudgetCurrent == initialEnergy-8,"Next rest failed or replenished current energy.");
        var originalScene = FriendRestPresentation.Resolve(run.RunSeed,life.HalfMonthOffset,0);
        var restoredScene = FriendRestPresentation.Resolve(saved.RunSeed,resumed.HalfMonthOffset,0);
        Check(originalScene.FriendId == restoredScene.FriendId && originalScene.IllustrationKey == restoredScene.IllustrationKey,
            "Friend scene changed on resume.");
        var resultGo = new GameObject("Owned V117 friend result fixture"); resultGo.SetActive(false);
        var resultUi = resultGo.AddComponent<HalfMonthPlanPlayTest>();
        try
        {
            Bind(resultUi,saved,resumed);
            Field(resultUi,"currentScreen",PlanScreen.Results); Field(resultUi,"resultActivitySlot",0);
            Check(resultUi.IsActivityDayPresentation && resultUi.CurrentFriendRestScene != null &&
                resultUi.CurrentFriendRestScene.FriendId == restoredScene.FriendId &&
                resultUi.CurrentPresentationActivityModeId == restoredScene.BackgroundModeId,
                "Actual result route, scene or background context did not bind the friend.");
        }
        finally { UnityEngine.Object.DestroyImmediate(resultGo); }
    }

    static void AuditScenesAndArt()
    {
        string[] friendIds = {"FRIEND_URIYA","FRIEND_DEBORAH","FRIEND_TIMOTHY"};
        string[] names = {"우리야","드보라","디모데"};
        string[] art = {"ART_REST_FRIEND_WALK","ART_REST_FRIEND_PICNIC","ART_REST_FRIEND_TEA"};
        var seen = new HashSet<string>();
        using(var media = new ActivityIllustrationMedia())
        {
            for(int seed=-10;seed<20;seed++) for(int half=0;half<5;half++) for(int slot=0;slot<4;slot++)
            {
                uint hash = 2166136261u;
                string label=seed.ToString(CultureInfo.InvariantCulture)+"|friend:"+half.ToString(CultureInfo.InvariantCulture)+":"+slot.ToString(CultureInfo.InvariantCulture);
                unchecked { foreach(char character in label) hash=(hash^character)*16777619u; }
                int expected=(int)(hash/4294967296.0*3);
                var scene=FriendRestPresentation.Resolve(seed,half,slot);
                Check(scene.FriendId==friendIds[expected] && scene.FriendName==names[expected] && scene.IllustrationKey==art[expected],
                    "Original seeded friend selection or requested scene mapping differs.");
                Check(!string.IsNullOrWhiteSpace(scene.ActivityTitle) && !string.IsNullOrWhiteSpace(scene.ExecutionText) &&
                    !string.IsNullOrWhiteSpace(scene.CompletedText),"Friend scene text missing.");
                seen.Add(scene.FriendId);
                var texture=media.ForActivity(scene.IllustrationKey);
                Check(texture!=null && ReferenceEquals(texture,media.ForActivity(scene.IllustrationKey)) &&
                    ReferenceEquals(texture,media.ForActivity(Friend,seed,half,slot)) &&
                    texture.width<=1024 && texture.height<=1024 && texture.mipmapCount==1,
                    "Friend scene illustration missing or cache/import invalid.");
                Check(Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia")?.ForMode(scene.BackgroundModeId,3) != null,
                    "Friend scene background missing.");
            }
            Check(seen.Count==3,"Three friends were not represented.");
            var visit=media.ForActivity("ACT_VISIT_CHIEF");
            Check(visit!=null && ReferenceEquals(visit,media.ForActivity("ART_VISIT_CONVERSATION")),
                "Visit did not bind the new conversation illustration.");
        }
    }

    static void Field(object obj,string name,object value)
    {
        var field=obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field==null) throw new MissingFieldException(obj.GetType().FullName,name);
        field.SetValue(obj,value);
    }
    static void Tag(RunState run,string tag) { run.MemoryState.SetGlobalTag(new StableId(tag),true,out _); }
    static void Check(bool value,string reason) { checks++; if(!value) throw new InvalidOperationException(reason); }
}
#endif
