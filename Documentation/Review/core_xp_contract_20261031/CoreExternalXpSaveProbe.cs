#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // Isolated, in-memory boundary probe. This does NOT implement or choose Core XP rewards.
    public static class CoreExternalXpSaveProbe
    {
        private const string CloneRoot = "D:/Temp/UDT3TrustQuestAudit_20261020";
        private const string Output = "D:/unity/project/UDT3/Review/core_xp_contract_20261031";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private static ActivityPlanCatalog catalog;
        private static LifeResourceDefinition resources;
        private static LifeCalendar calendar;

        [Serializable] private sealed class Case
        {
            public string id, grantStatId, grantSelection, profileId, profileHash, grantFailure;
            public int saveVersion, completedSlots, grantXp, beforeValue, beforeXp, afterValue, afterXp;
            public bool setupPassed, profileBoundBefore, profileBoundAfter, grantAccepted, grantMatchesBoundArithmetic;
            public bool grantStatWasTouchedByPlan, untouchedControlFound, coreResourceExceptionAllowed;
            public bool baselineSerialize, baselineDeserialize, baselineUpgrade, baselineLifeRestore;
            public string baselineRestoreReason;
            public bool directLifeRestoreAfterGrant, rawSerializeAfterGrant, rawDeserializeAfterGrant;
            public bool rawUpgradeAfterGrant, lifeRestoreAfterRawRoundTrip, allowResourceExceptionLifeRestore;
            public string directRestoreReason, afterRoundTripReason, allowResourceExceptionReason, exception;
        }
        [Serializable] private sealed class Report
        {
            public string status, fixtureScope, clonePath, unityVersion, expectedRejection, conclusion;
            public bool productionModified, ownerSaveRead, actualCoreRewardImplemented, diskSaveRead;
            public int saveVersion;
            public Case[] cases;
        }

        public static void Execute()
        {
            string actual = Path.GetFullPath(Application.dataPath).Replace('\\', '/').TrimEnd('/');
            string required = CloneRoot + "/Assets";
            if (!Application.isBatchMode || Application.isPlaying ||
                !string.Equals(actual, required, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Core XP probe requires the exact isolated clone in batch mode.");

            Directory.CreateDirectory(Output);
            var rows = new List<Case>();
            var report = new Report {
                status = "FAIL", clonePath = actual, unityVersion = Application.unityVersion,
                saveVersion = RunState.CurrentSaveVersion,
                expectedRejection = "Saved touched stat differs from the player or is invalid.",
                fixtureScope = "Memory-only fixtures; actual catalog, resource definitions, current profile and four applied training slots. +1 XP is a diagnostic amount, not a reward proposal. No authored dialogue, real save, filesystem save API or natural playthrough.",
                productionModified = false, ownerSaveRead = false, actualCoreRewardImplemented = false, diskSaveRead = false
            };
            try
            {
                catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                Need(catalog != null && resources != null && dates != null, "Actual fixture assets missing.");
                catalog.Validate(); resources.Validate(catalog); calendar = dates.CreateCalendar();
                rows.Add(Probe("baseline_no_external_xp", false, false));
                rows.Add(Probe("external_xp_on_plan_touched_stat", true, false));
                rows.Add(Probe("external_xp_on_untouched_stat_control", true, true));
                bool ok = RunState.CurrentSaveVersion == 24 && rows.Count == 3;
                foreach (var c in rows)
                    ok &= c.setupPassed && c.profileBoundBefore && c.profileBoundAfter &&
                        c.baselineSerialize && c.baselineDeserialize && c.baselineUpgrade && c.baselineLifeRestore &&
                        c.coreResourceExceptionAllowed && string.IsNullOrEmpty(c.exception);
                var baseline = rows[0]; var touched = rows[1]; var control = rows[2];
                ok &= baseline.directLifeRestoreAfterGrant && baseline.rawSerializeAfterGrant &&
                    baseline.rawDeserializeAfterGrant && baseline.rawUpgradeAfterGrant && baseline.lifeRestoreAfterRawRoundTrip;
                ok &= touched.grantAccepted && touched.grantMatchesBoundArithmetic && touched.grantStatWasTouchedByPlan &&
                    !touched.directLifeRestoreAfterGrant && touched.directRestoreReason == report.expectedRejection &&
                    touched.rawSerializeAfterGrant && touched.rawDeserializeAfterGrant && touched.rawUpgradeAfterGrant &&
                    !touched.lifeRestoreAfterRawRoundTrip && touched.afterRoundTripReason == report.expectedRejection &&
                    !touched.allowResourceExceptionLifeRestore && touched.allowResourceExceptionReason == report.expectedRejection;
                ok &= control.grantAccepted && control.grantMatchesBoundArithmetic && control.untouchedControlFound &&
                    !control.grantStatWasTouchedByPlan && control.directLifeRestoreAfterGrant &&
                    control.rawSerializeAfterGrant && control.rawDeserializeAfterGrant && control.rawUpgradeAfterGrant &&
                    control.lifeRestoreAfterRawRoundTrip;
                report.status = ok ? "PASS" : "FAIL";
                report.conclusion = "Raw Save24 serialization is not the complete life checkpoint boundary. Touched-stat external XP must be reconciled with the frozen life ledger before save/restore; resource handoff permission does not waive XP checks.";
            }
            catch (Exception e) { report.conclusion = e.ToString(); }
            report.cases = rows.ToArray();
            File.WriteAllText(Path.Combine(Output, "core-external-xp-save-probe.json"), JsonUtility.ToJson(report, true));
            var lines = new List<string> { "CORE_EXTERNAL_XP_SAVE_PROBE " + report.status, report.fixtureScope, report.conclusion };
            foreach (var c in rows)
            {
                lines.Add(c.id + " | setup=" + c.setupPassed + " | profile=" + c.profileId + " | slots=" + c.completedSlots +
                    " | grant=" + c.grantStatId + ":" + c.grantXp + " | touched=" + c.grantStatWasTouchedByPlan +
                    " | rawSerialize=" + c.rawSerializeAfterGrant + " | rawDeserialize=" + c.rawDeserializeAfterGrant +
                    " | lifeRestore=" + c.lifeRestoreAfterRawRoundTrip + " | reason=" + c.afterRoundTripReason +
                    " | resourceExceptionRestore=" + c.allowResourceExceptionLifeRestore + " | error=" + c.exception);
            }
            File.WriteAllLines(Path.Combine(Output, "core-external-xp-save-probe.txt"), lines);
            Debug.Log("[UDT3] CORE_EXTERNAL_XP_SAVE_PROBE " + report.status + " | Cases:" + rows.Count +
                " | ProductionModified:false | OwnerSaveRead:false | Output:" + Output);
            EditorApplication.Exit(report.status == "PASS" ? 0 : 1);
        }

        private static Case Probe(string id, bool addXp, bool untouched)
        {
            var result = new Case { id = id, grantXp = addXp ? 1 : 0,
                grantSelection = untouched ? "First canonical stat absent from actual plan ExpectedStats (diagnostic control)." :
                    "Actual training growth input primary StatId; no MBTI/job inference." };
            try
            {
                var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
                Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Current profile initialization failed.");
                result.saveVersion = run.SaveVersion;
                result.profileId = run.ProgressionProfileId; result.profileHash = run.ProgressionDefinitionHash;
                result.profileBoundBefore = run.ValidateProgressionProfile() &&
                    ReferenceEquals(run.PlayerState.GrowthProfile, ProgressionProfiles.Current);
                var life = new HalfMonthXpProgression(calendar, run.PlayerState, catalog.IsKnownActivity,
                    a => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(a), run.PlayerState.GrowthProfile),
                    StatXpOverflowPolicy.Discard, resources.CreatePolicy(), a => resources.Resolve(catalog, a));
                for (int i = 0; i < 4; i++) Need(life.Plan.TrySetSlot(i, Training, out _), "Actual training slot missing.");
                Need(life.TryConfirmPlan(out var confirm), "Actual four-slot confirmation failed: " + confirm);
                for (int i = 0; i < 4; i++) Need(life.TryApplySlot(life.Plan, i, out _, out var apply), "Actual slot apply failed: " + apply);
                Need(life.Settlement.IsComplete, "Four slots were not complete.");
                result.completedSlots = life.Settlement.NextSlotIndex;
                // A completed life plan handing control to Core is a real lifecycle boundary.
                run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
                result.coreResourceExceptionAllowed = LifeResourceCheckpoint.AllowsCoreResourceChanges(run, run.LifeProgress);
                result.baselineSerialize = RunStateJsonSerializer.TrySerialize(run, out var baselineJson);
                result.baselineDeserialize = result.baselineSerialize && RunStateJsonSerializer.TryDeserialize(baselineJson, out _);
                RunState baselineCopy = null;
                if (result.baselineSerialize && RunStateJsonSerializer.TryDeserialize(baselineJson, out baselineCopy))
                    result.baselineUpgrade = baselineCopy.TryUpgradeLegacyVersion();
                result.baselineLifeRestore = baselineCopy != null && result.baselineUpgrade && Restore(baselineCopy, false, out result.baselineRestoreReason);
                Need(result.baselineLifeRestore, "Baseline actual life restore failed: " + result.baselineRestoreReason);

                string stat = ProgressionActivityRules.ResolveGrowth(catalog.FindCard(Training), run.PlayerState.GrowthProfile).StatId;
                var touched = new HashSet<string>(StringComparer.Ordinal);
                foreach (var entry in run.LifeProgress.Settlement.ExpectedStats) touched.Add(entry.StatId);
                if (untouched)
                {
                    stat = null;
                    foreach (var entry in run.PlayerState.Stats)
                        if (!touched.Contains(entry.StatId.Value)) { stat = entry.StatId.Value; break; }
                    result.untouchedControlFound = stat != null;
                    Need(result.untouchedControlFound, "No untouched actual stat is available for the control.");
                }
                result.grantStatId = stat; result.grantStatWasTouchedByPlan = touched.Contains(stat);
                Need(run.PlayerState.TryGetStatProgress(stat, out result.beforeValue, out result.beforeXp), "Grant stat missing.");
                if (addXp)
                {
                    Need(StatXpRules.TryCalculate(stat, result.beforeValue, result.beforeXp, 1, StatXpOverflowPolicy.Discard,
                        out var expected, out var pureFailure, run.PlayerState.GrowthProfile), "Bound arithmetic failed: " + pureFailure);
                    result.grantAccepted = run.PlayerState.TryApplyStatXp(stat, 1, StatXpOverflowPolicy.Discard, out var change, out var failure);
                    result.grantFailure = failure.ToString();
                    result.grantMatchesBoundArithmetic = result.grantAccepted && change.AfterValue == expected.AfterValue &&
                        change.AfterXp == expected.AfterXp && change.AwardedXp == 1;
                }
                Need(run.PlayerState.TryGetStatProgress(stat, out result.afterValue, out result.afterXp), "After-grant stat missing.");
                result.profileBoundAfter = run.ValidateProgressionProfile() &&
                    ReferenceEquals(run.PlayerState.GrowthProfile, ProgressionProfiles.Current);
                // Same operation as SaveLifeProgress: capture then validate the frozen ledger against the current player.
                run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
                result.directLifeRestoreAfterGrant = Restore(run, false, out result.directRestoreReason);
                result.allowResourceExceptionLifeRestore = Restore(run, true, out result.allowResourceExceptionReason);
                result.rawSerializeAfterGrant = RunStateJsonSerializer.TrySerialize(run, out var json);
                RunState copy = null;
                result.rawDeserializeAfterGrant = result.rawSerializeAfterGrant && RunStateJsonSerializer.TryDeserialize(json, out copy);
                result.rawUpgradeAfterGrant = result.rawDeserializeAfterGrant && copy.TryUpgradeLegacyVersion();
                result.lifeRestoreAfterRawRoundTrip = result.rawUpgradeAfterGrant && Restore(copy, false, out result.afterRoundTripReason);
                result.setupPassed = true;
            }
            catch (Exception e) { result.exception = e.ToString(); }
            return result;
        }

        private static bool Restore(RunState run, bool allowResourceChanges, out string reason) =>
            HalfMonthXpProgression.TryRestore(calendar, run.PlayerState, catalog.IsKnownActivity,
                a => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(a), run.PlayerState.GrowthProfile),
                StatXpOverflowPolicy.Discard, run.LifeProgress, resources.CreatePolicy(), a => resources.Resolve(catalog, a),
                out _, out reason, allowResourceChanges);

        private static void Need(bool value, string message)
        { if (!value) throw new InvalidOperationException(message); }
    }
}
#endif
