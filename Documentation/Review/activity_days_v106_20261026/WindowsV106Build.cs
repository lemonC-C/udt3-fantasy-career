#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;

public static class WindowsV106Build
{
    private const string Evidence = "D:/unity/project/UDT3/Review/activity_days_v106_20261026/";
    private const string OwnedCloneAssets = "D:/Temp/UDT3TrustQuestAudit_20261020/Assets";
    private const string InGame = "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity";
    private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

    public static void Qa() => Build(false);
    public static void Release() => Build(true);

    private static void Need(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void AuditAndFixtures()
    {
        PlayerSettings.companyName = "UDT3_AutomatedAudit";
        PlayerSettings.productName = "C02ResponsibilityConfirm";
        UDT3.EditorTools.ActivityDayPresentationAudit.Execute();
        UDT3.EditorTools.FatiguePolicyAudit.ExecuteCurrentPolicyRegression();
        var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
        var costs = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
        Need(catalog != null && dates != null && costs != null, "Fixture assets are missing.");
        EditorSceneManager.OpenScene(InGame);
        var host = UnityEngine.Object.FindAnyObjectByType<LifeCorePlayTest>(FindObjectsInactive.Include);
        Need(host != null, "The real in-game Core host is missing.");
        string[] training = Enumerable.Repeat("ACT_TRAIN_SELF_STAMINA_BASIC", 4).ToArray();
        string[] mixed = { "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT",
            "ACT_LEARN_INSTRUCTOR_STAMINA_BASIC", "ACT_TRAIN_SELF_STAMINA_BASIC" };
        CreateFixture("train", false, training, 1, catalog, dates, costs, host);
        CreateFixture("work", false, mixed, 2, catalog, dates, costs, host);
        CreateFixture("learn", false, mixed, 3, catalog, dates, costs, host);
        CreateFixture("train_final", false, training, 4, catalog, dates, costs, host);
        CreateFixture("legacy_train", true, training, 1, catalog, dates, costs, host);
        File.WriteAllText(Evidence + "logic_audit.txt",
            "ActivityDayPresentationAudit and current fatigue policy regression PASS. Five presentation fixtures serialized and reloaded. " +
            "Fixtures contain already-settled receipts, explicit Gold240, and acknowledged guides. " +
            "Work visit/unlock and lesson entitlement gates are not tested by these paid display fixtures. No user saves written.");
    }

    private static void CreateFixture(string name, bool legacy, string[] activities, int paid,
        ActivityPlanCatalog catalog, LifeCalendarDefinition dates, LifeResourceDefinition costs, LifeCorePlayTest host)
    {
        var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
        if (!legacy) Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Fresh current profile initialization failed.");
        var player = run.PlayerState;
        typeof(PlayerState).GetField("gold", Instance).SetValue(player, 240);
        typeof(PlayerState).GetField("fatigue", Instance).SetValue(player, 0);
        Need(player.SetPlayerName("활동 연출 검수"), "Fixture player name failed.");
        typeof(RunState).GetField("runSeed", Instance).SetValue(run, 106);
        var profile = player.GrowthProfile;
        var calendar = dates.CreateCalendar();
        var life = new HalfMonthXpProgression(calendar, player, catalog.IsKnownActivity,
            id => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id), profile), StatXpOverflowPolicy.Discard,
            costs.CreatePolicy(), id => costs.Resolve(catalog, id));
        for (int i = 0; i < activities.Length; i++)
            Need(life.Plan.TrySetSlot(i, activities[i], out _), "Fixture slot registration failed: " + name);
        Need(life.TryConfirmPlan(out _), "Fixture confirmation failed: " + name);
        for (int i = 0; i < paid; i++)
            Need(life.TryApplySlot(life.Plan, i, out _, out _), "Fixture receipt failed: " + name + ":" + i);
        host.PrepareCalendar(run, calendar, true);
        run.SetLifeProgress(life.CaptureState(), 0, false);
        string[] acknowledgedGuides = {
            "FLAG_PROLOGUE_COMPLETE", HalfMonthPlanPlayTest.ChiefOnboardingRequiredTag,
            HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag, HalfMonthPlanPlayTest.ChiefOnboardingFamiliarityTag,
            HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag, HalfMonthPlanPlayTest.ChiefVisitGuideAcknowledgedTag,
            HalfMonthPlanPlayTest.ChiefFirstGuideAcknowledgedTag, HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefSecondGuideAcknowledgedTag, HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,
            HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag, HalfMonthPlanPlayTest.MemoryGuideCompleteTag,
            HalfMonthPlanPlayTest.WorkGuideAcknowledgedTag, HalfMonthPlanPlayTest.WorkGuideCompletedTag,
            HalfMonthPlanPlayTest.LearnGuideAcknowledgedTag, HalfMonthPlanPlayTest.LearnGuideCompletedTag,
            HalfMonthPlanPlayTest.EconomyFreeAcknowledgedTag, HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag,
            "TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"
        };
        foreach (string tag in acknowledgedGuides) run.MemoryState.SetGlobalTag(new StableId(tag), true, out _);
        Need(host.TryPrepareSavedState(run, out string reason), "Actual host fixture validation failed: " + name + " | " + reason);
        host.PrepareCalendar(run, calendar, false);
        Need(RunStateJsonSerializer.TrySerialize(run, out string json, true), "Fixture serialization failed: " + name);
        Need(RunStateJsonSerializer.TryDeserialize(json, out var restored), "Fixture deserialize failed: " + name);
        Need(restored.ProgressionProfileId == profile.Id && restored.LifeProgress.Settlement.NextSlotIndex == paid,
            "Fixture profile/cursor roundtrip mismatch: " + name);
        string directory = Evidence + "checkpoints/";
        Directory.CreateDirectory(directory);
        File.WriteAllText(directory + name + ".save.json", json);
        var range = ActivityDayPresentation.GetRange(calendar.DaysInMonth(calendar.GetDate(0).Month), 1, paid - 1);
        var receipt = new FixtureReceipt {
            name = name, profileId = profile.Id, paidReceipts = paid, resultSlot = paid - 1,
            startDay = range.StartDay, endDay = range.EndDay, dayCount = range.DayCount,
            startingGold = 240, startingFatigue = 0, resultingPlayerJson = JsonUtility.ToJson(player),
            scope = "Already-paid isolated presentation fixture. Does not assert work visit/unlock availability. No actual user save.",
            completedGuideTags = acknowledgedGuides
        };
        File.WriteAllText(directory + name + ".receipt.json", JsonUtility.ToJson(receipt, true));
    }

    private static void Build(bool release)
    {
        try
        {
            Need(Application.isBatchMode && string.Equals(Path.GetFullPath(Application.dataPath).Replace('\\', '/'),
                OwnedCloneAssets, StringComparison.OrdinalIgnoreCase), "Owned clone and batch mode are required.");
            Directory.CreateDirectory(Evidence);
            if (!release && !Environment.GetCommandLineArgs().Contains("-skipPolicyAudit")) AuditAndFixtures();
            PlayerSettings.companyName = release ? "DefaultCompany" : "UDT3_AutomatedAudit";
            PlayerSettings.productName = release ? "UDT3_Demo_RC5" : "UDT3_FeedbackV106QA";
            PlayerSettings.bundleVersion = "0.1.0-demo.rc5"; PlayerSettings.runInBackground = !release;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.connectProfiler = false;
            string output = release
                ? "D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v106/UDT3Demo_RC5.exe"
                : "D:/Temp/UDT3WindowsV106Build3/UDT3Demo.exe";
            Need(!Directory.Exists(Path.GetDirectoryName(output)), "Fresh build output path required; existing build preserved.");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = scenes, locationPathName = output, target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            File.WriteAllText(Evidence + (release ? "release" : "qa") + "_build_report.json",
                JsonUtility.ToJson(new BuildReceipt {
                    status = report.summary.result.ToString(), errors = report.summary.totalErrors,
                    warnings = report.summary.totalWarnings, output = output
                }, true));
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
        catch (Exception exception)
        {
            File.WriteAllText(Evidence + "build_failure.txt", exception.ToString());
            EditorApplication.Exit(1);
        }
    }

    [Serializable] private sealed class BuildReceipt { public string status, output; public int errors, warnings; }
    [Serializable] private sealed class FixtureReceipt {
        public string name, profileId, scope, resultingPlayerJson;
        public int paidReceipts, resultSlot, startDay, endDay, dayCount, startingGold, startingFatigue;
        public string[] completedGuideTags;
    }
}
#endif
