#if UNITY_EDITOR
using System;
using System.Collections.Generic;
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
    // Install in the isolated clone only. No production asset or Owner save is read or written.
    public static partial class PrepolishCoreXpAudit
    {
        const string Review = "D:/unity/project/UDT3/Review/prepolish_completion_20261101/core-growth";
        const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        static ActivityPlanCatalog catalog;
        static LifeResourceDefinition resources;
        static LifeCalendar calendar;
        static Report report;

        [Serializable] public sealed class StatRow
        {
            public string statId;
            public int beforeValue, beforeXp, afterValue, afterXp, awardedXp;
            public long discardedXp;
        }
        [Serializable] public sealed class PathRow
        {
            public string eventId, branch, method, depth, resultStateId, definitionHash;
            public int contentVersion, expectedXp, awardedXp, baseXp, bonusXp, checkpoints, performedNodes;
            public bool completionPair, oneReceipt, samePlayerReference, duplicateUnchanged;
            public bool serialized, restoredLifeBaseline, resumedOwnedRunner, pendingRestored, ackRestored;
            public bool resourcesUnchanged;
            public List<StatRow> stats = new List<StatRow>();
        }
        [Serializable] public sealed class CombatRow
        {
            public string outcome;
            public int turns;
            public bool playerUnchanged, replayValid, recoveryExactlyOnce;
        }
        [Serializable] public sealed partial class Report
        {
            public string status = "RUNNING", failure, definitionHash;
            public string scope = "Actual owned CoreEventRunner APIs and real four-slot life settlement. Current progression profile is bound before synthetic initial stat70 is assigned. This checks all242 legal ending/method combinations, not natural progression, UI clicks, or ability gate tuning.";
            public int checks, paths, aggregateFixtureXp;
            public bool ownerSaveAccess, productionChanged;
            public bool pinnedDefinitionRejectsMutation, allMethodPairsShareBaseVector;
            public List<PathRow> rows = new List<PathRow>();
            public CombatRow mandatoryCombat;
        }
        static void Need(bool valid, string reason)
        { report.checks++; if (!valid) throw new InvalidOperationException(reason); }

        public static void Execute()
        {
            try { Run(); EditorApplication.Exit(0); }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }

        public static int Run()
        {
            string assets = Path.GetFullPath(Application.dataPath).Replace('\\', '/');
            if (!Application.isBatchMode || Application.isPlaying || Application.companyName != "UDT3_AutomatedAudit" ||
                !assets.StartsWith("D:/Temp/", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Core XP path audit requires the owned isolated batch clone.");
            Directory.CreateDirectory(Review);
            report = new Report();
            try
            {
                catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                Need(catalog != null && resources != null && dates != null, "Life fixture assets missing.");
                catalog.Validate(); resources.Validate(catalog); calendar = dates.CreateCalendar();
                Need(CoreXpRewardDefinition.TryLoad(out var rewards, out string reason), "Definition: " + reason);
                report.definitionHash = rewards.DefinitionHash;
                string original = Resources.Load<TextAsset>(CoreXpRewardDefinition.ResourcePath).text;
                report.pinnedDefinitionRejectsMutation = !CoreXpRewardDefinition.TryParsePinned(original + " ", out _, out _);
                Need(report.pinnedDefinitionRejectsMutation, "Unapproved resource mutation was accepted.");
                Need(rewards.FindEvent("EV_CORE_C01", 2) == null && rewards.FindEvent("EV_CORE_C05", 1) != null && rewards.FindEvent("EV_CORE_C19", 1) == null && rewards.FindEvent("EV_CORE_C20", 1) == null,
                    "Legacy C01 or non-diagnostic finale reward scope differs.");
                var keys = new HashSet<string>(StringComparer.Ordinal);
                foreach (var ev in rewards.Events)
                {
                    string path = "Assets/_UDT3/Data/CoreEvents/" + ev.EventId.Substring("EV_CORE_".Length) + "_Phase7.asset";
                    var definition = C01ContentVersionResolver.ForNewEntry(AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(path));
                    Need(definition != null && definition.ContentVersion == ev.ContentVersion &&
                        rewards.TryValidateEvent(definition, out reason), "Current Core content: " + reason);
                    foreach (var route in ev.Routes)
                    {
                        Need(keys.Add(ev.EventId + "|" + route.StyleChoiceId + "|" + route.ResultStateId), "Duplicate audit route.");
                        Inspect(definition, route);
                    }
                    foreach (var branch in ev.Branches)
                    {
                        string expected = AmountKey(branch.BaseAmounts);
                        foreach (var route in ev.Routes.Where(r => r.ResponsibilityChoiceId == branch.ResponsibilityChoiceId))
                            Need(AmountKey(route.BaseAmounts) == expected, "Methods do not share the approved base vector.");
                    }
                }
                report.allMethodPairsShareBaseVector = true;
                report.paths = report.rows.Count;
                report.aggregateFixtureXp = report.rows.Sum(r => r.awardedXp);
                Need(report.paths == 242 && report.aggregateFixtureXp == 8040, "All242 mutually exclusive fixture totals differ.");
                Need(report.rows.Count(r => r.depth == "NONE") == 144 && report.rows.Count(r => r.depth == "BASIC") == 74 &&
                    report.rows.Count(r => r.depth == "DEEP") == 24, "Ending-depth coverage differs.");
                InspectCompatibility();
                InspectMandatoryCombat();
                Need(File.Exists(Review + "/pending-reward-fixture.json"), "Pending C02 BASIC presentation fixture missing.");
                report.status = "PASS";
            }
            catch (Exception error) { report.status = "FAIL"; report.failure = error.ToString(); throw; }
            finally
            {
                File.WriteAllText(Review + "/grant-paths.json", JsonUtility.ToJson(report, true));
                var lines = new List<string> { "CORE_XP_GRANT_PATHS " + report.status, report.scope,
                    "Paths=" + report.rows.Count + " Checks=" + report.checks + " FixtureXP=" + report.aggregateFixtureXp,
                    "8040 is the sum of242 mutually exclusive synthetic fixtures, not one run's reward.",
                    report.failure ?? "" };
                foreach (var row in report.rows) lines.Add(row.eventId + " | " + row.method + " | " + row.depth +
                    " | XP=" + row.awardedXp + " | receipt1=" + row.oneReceipt + " | restore=" + row.restoredLifeBaseline +
                    " | duplicate=" + row.duplicateUnchanged + " | pending=" + row.pendingRestored + " | ack=" + row.ackRestored);
                File.WriteAllLines(Review + "/grant-paths-summary.txt", lines);
            }
            return report.checks;
        }

        static string AmountKey(IReadOnlyList<CoreXpRewardAmount> amounts) =>
            string.Join("|", amounts.OrderBy(a => a.StatId).Select(a => a.StatId + ":" + a.Xp));

        static HalfMonthXpProgression CreateLife(RunState run) => new HalfMonthXpProgression(calendar, run.PlayerState,
            catalog.IsKnownActivity, id => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id), run.PlayerState.GrowthProfile),
            StatXpOverflowPolicy.Discard, resources.CreatePolicy(), id => resources.Resolve(catalog, id));

        static bool RestoreLife(RunState run, out HalfMonthXpProgression restored, out string reason)
        {
            restored = null;
            if (!CoreXpPlanBaseline.TryCreate(run, run.LifeProgress, run.PlayerState, out var baseline, out reason)) return false;
            return HalfMonthXpProgression.TryRestore(calendar, run.PlayerState, catalog.IsKnownActivity,
                id => ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id), run.PlayerState.GrowthProfile),
                StatXpOverflowPolicy.Discard, run.LifeProgress, resources.CreatePolicy(), id => resources.Resolve(catalog, id),
                out restored, out reason, LifeResourceCheckpoint.AllowsCoreResourceChanges(run, run.LifeProgress), baseline);
        }

        static bool Checkpoint(RunState run, HalfMonthXpProgression life, Action saved)
        {
            Need(ReferenceEquals(run.PlayerState, life.Player), "Core replaced the life Player reference.");
            run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
            Need(RestoreLife(run, out _, out string reason), "Owned life checkpoint baseline: " + reason);
            Need(RunStateJsonSerializer.TrySerialize(run, out _), "Owned Core checkpoint serialization.");
            saved(); return true;
        }

        static void Inspect(CoreEventDefinition definition, CoreXpRewardRoute route)
        {
            var player = PlayerState.CreateLifeInitialState(137);
            var run = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value, player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Register current profile before fixture stats.");
            foreach (var stat in player.Stats) player.SetStatValueForDebug(stat.StatId.Value, 70);
            var life = CreateLife(run);
            for (int i = 0; i < 4; i++) Need(life.Plan.TrySetSlot(i, Training, out _), "Assign real training slot.");
            Need(life.TryConfirmPlan(out var confirm), "Confirm actual plan: " + confirm);
            for (int i = 0; i < 4; i++) Need(life.TryApplySlot(life.Plan, i, out _, out var apply), "Settle actual slot: " + apply);
            Need(life.Settlement.IsComplete && life.Settlement.NextSlotIndex == 4, "Actual four-slot completion required.");
            // Enable before setting an active Core flag: a current active visit would correctly be legacy-excluded.
            run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(run, out string reason), "Owned opt-in: " + reason);
            Need(!run.CoreXpRewards.IsLegacyExcluded(route.EventId), "Fresh fixture was legacy-excluded.");
            var option = definition.ResponsibilityChoiceSets.SelectMany(s => s.Options)
                .Single(o => o.ChoiceId.Value == route.ResponsibilityChoiceId);
            var row = new PathRow { eventId = route.EventId, branch = option.BranchId, method = route.StyleChoiceId,
                depth = route.Depth, resultStateId = route.ResultStateId, contentVersion = route.ContentVersion,
                expectedXp = route.TotalXp, definitionHash = CoreXpRewardDefinition.PinnedDefinitionHash };
            var before = player.Stats.ToDictionary(s => s.StatId.Value, s => new[] { s.Value, s.Xp });
            int goldBefore = player.Gold, fatigueBefore = player.Fatigue;
            var holder = new GameObject("Owned synthetic Core XP path"); holder.SetActive(false);
            try
            {
                var runner = holder.AddComponent<CoreEventRunner>();
                Need(runner.TryInitializeOwnedSession(definition, run, false,
                    (state, why) => Checkpoint(state, life, () => row.checkpoints++), out reason), "Owned fresh init: " + reason);
                run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
                Need(run.CoreXpRewards.FindEntry(route.EventId) != null && run.CoreXpRewards.Receipts.Count == 0,
                    "Entry must freeze exactly before any grant.");
                bool completed = false;
                for (int i = 0; i < 240; i++)
                {
                    var node = definition.FindNode(run.CurrentNodeId.Value);
                    Need(node != null, "Missing actual current node.");
                    if (node.NodeType.Value == CoreNodeTypeIds.Complete) { completed = true; break; }
                    if (runner.UsesDeferredPerformance && !runner.IsCurrentPerformanceConfirmed)
                    { Need(runner.ConfirmCurrentNodePerformance(node.NodeId.Value), "Confirm authored C01 performance."); row.performedNodes++; }
                    bool moved;
                    if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) moved = runner.SelectResponsibilityBranch(option.BranchId);
                    else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                    {
                        var style = definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                        Need(style != null && (style.OptionLeft.ChoiceId.Value == route.StyleChoiceId ||
                            style.OptionRight.ChoiceId.Value == route.StyleChoiceId), "Requested method does not belong to actual branch.");
                        moved = runner.SelectStyleOption(style.OptionLeft.ChoiceId.Value == route.StyleChoiceId);
                    }
                    else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {
                        var gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                        bool take = gate.Stage.Value == "BASIC" ? route.Depth != "NONE" : route.Depth == "DEEP";
                        moved = take ? runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate();
                    }
                    else moved = runner.AdvanceToNextNode();
                    Need(moved, "Core movement rejected at " + node.NodeId.Value);
                }
                Need(completed, "Core path exceeded its step limit.");
                var memory = run.MemoryState.FindEventMemoryRecord(route.EventId);
                var receipt = run.CoreXpRewards.Find(route.EventId);
                row.completionPair = run.EventStates.IsCompleted(route.EventId) && memory != null && route.Matches(memory);
                row.oneReceipt = receipt != null && run.CoreXpRewards.Receipts.Count == 1;
                row.samePlayerReference = ReferenceEquals(run.PlayerState, player) && ReferenceEquals(life.Player, player);
                Need(row.completionPair && row.oneReceipt && row.samePlayerReference, "Completion/XP atomic ownership failed.");
                Need(CoreXpRewardService.Validate(run, out reason), "Completed ledger: " + reason);
                row.awardedXp = receipt.TotalXp; row.baseXp = receipt.BaseXp; row.bonusXp = receipt.BonusXp;
                Need(row.awardedXp == route.TotalXp && receipt.BaseXp == route.BaseXp && receipt.BonusXp == route.BonusXp &&
                    receipt.Depth == route.Depth && receipt.StatIdUsed == route.StatIdUsed, "Exact ending reward differs.");
                Need(receipt.StatChanges.Sum(s => s.AwardedXp) == route.TotalXp, "Receipt vector sum differs.");
                foreach (var stat in player.Stats)
                {
                    int xp = route.Amounts.Where(a => a.StatId == stat.StatId.Value).Sum(a => a.Xp);
                    int[] prior = before[stat.StatId.Value];
                    Need(StatXpRules.TryCalculate(stat.StatId.Value, prior[0], prior[1], xp, StatXpOverflowPolicy.Discard,
                        out var expected, out _, player.GrowthProfile), "Independent bound XP calculation.");
                    Need(stat.Value == expected.AfterValue && stat.Xp == expected.AfterXp, "Actual stat differs from expected reward.");
                    var change = receipt.StatChanges.Single(c => c.StatId == stat.StatId.Value);
                    Need(change.AwardedXp == xp && change.BeforeValue == prior[0] && change.BeforeXp == prior[1], "Receipt before/vector differs.");
                    row.stats.Add(new StatRow { statId = change.StatId, beforeValue = change.BeforeValue, beforeXp = change.BeforeXp,
                        afterValue = change.AfterValue, afterXp = change.AfterXp, awardedXp = change.AwardedXp, discardedXp = change.DiscardedXp });
                }
                row.resourcesUnchanged = player.Gold == goldBefore && player.Fatigue == fatigueBefore;
                Need(row.resourcesUnchanged, "Core XP changed resources.");
                string once = JsonUtility.ToJson(player);
                Need(CoreCompletionPayloadResolver.TryResolve(definition, run, out var resultId, out var variantId,
                    out var tags, out var reveals, out var npcOp, out var npcId, out var npcTag, out reason), "Resolve duplicate completion payload.");
                Need(!runner.TryCommitCurrentEventCompletion(resultId, variantId, tags, reveals, npcOp, npcId, npcTag,
                    out var duplicateMemory) && duplicateMemory != null, "Duplicate completion did not return idempotent result.");
                runner.DebugReapplyCurrentNodeOperations();
                row.duplicateUnchanged = JsonUtility.ToJson(player) == once && run.CoreXpRewards.Receipts.Count == 1;
                Need(row.duplicateUnchanged, "Repeated completion granted XP again.");
                row.serialized = RunStateJsonSerializer.TrySerialize(run, out string json, true);
                Need(row.serialized, "Completed run serialization failed.");
                if (route.EventId == "EV_CORE_C02" && route.Depth == "BASIC" && route.StyleSide == "STYLE_J")
                {
                    Need(run.CoreXpRewards.PendingPresentation != null && !receipt.FeedbackAcknowledged, "Pending fixture was acknowledged early.");
                    File.WriteAllText(Review + "/pending-reward-fixture.json", json);
                }
                Need(RunStateJsonSerializer.TryDeserialize(json, out var restored) && restored.TryUpgradeLegacyVersion(), "Restore actual serialized completed run.");
                row.restoredLifeBaseline = RestoreLife(restored, out var restoredLife, out reason);
                Need(row.restoredLifeBaseline && ReferenceEquals(restored.PlayerState, restoredLife.Player), "Restored life baseline: " + reason);
                row.pendingRestored = restored.CoreXpRewards.PendingPresentation?.EventId == route.EventId &&
                    restored.CoreXpRewards.Receipts.Count == 1;
                Need(row.pendingRestored, "Pending reward presentation was lost on restore.");
                var resumedHolder = new GameObject("Restored owned Core XP path"); resumedHolder.SetActive(false);
                try
                {
                    var resumed = resumedHolder.AddComponent<CoreEventRunner>();
                    row.resumedOwnedRunner = resumed.TryInitializeOwnedSession(definition, restored, true,
                        (state, why) => Checkpoint(state, restoredLife, () => { }), out reason);
                    Need(row.resumedOwnedRunner, "Owned completion resume: " + reason);
                    Need(!resumed.TryCommitCurrentEventCompletion(resultId, variantId, tags, reveals, npcOp, npcId, npcTag,
                        out duplicateMemory) && duplicateMemory != null && restored.CoreXpRewards.Receipts.Count == 1,
                        "Resumed completion granted a duplicate reward.");
                    Need(JsonUtility.ToJson(restored.PlayerState) == once, "Restored repeated completion changed player.");
                    Need(CoreXpRewardService.TryAcknowledge(restored, route.EventId, out reason), "Presentation ACK: " + reason);
                    Need(CoreXpRewardService.TryAcknowledge(restored, route.EventId, out reason), "Repeated ACK should remain idempotent.");
                    RunState acknowledged = null;
                    Need(RunStateJsonSerializer.TrySerialize(restored, out string ackJson) &&
                        RunStateJsonSerializer.TryDeserialize(ackJson, out acknowledged) && acknowledged.TryUpgradeLegacyVersion(),
                        "Acknowledged receipt round trip.");
                    row.ackRestored = acknowledged.CoreXpRewards.PendingPresentation == null &&
                        acknowledged.CoreXpRewards.Find(route.EventId).FeedbackAcknowledged &&
                        JsonUtility.ToJson(acknowledged.PlayerState) == once;
                    Need(row.ackRestored && RestoreLife(acknowledged, out _, out reason), "ACK state/XP/life restore differs: " + reason);
                }
                finally { UnityEngine.Object.DestroyImmediate(resumedHolder); }
            }
            finally { UnityEngine.Object.DestroyImmediate(holder); }
            report.rows.Add(row);
        }

        static void InspectMandatoryCombat()
        {
            var flow = JsonUtility.FromJson<DemoCombatContent>(Resources.Load<TextAsset>("Combat/DemoFlow").text);
            var blueprint = OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(flow.blueprintResource).text);
            var rules = CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>(flow.statRulesResource).text);
            Need(flow.triggerEventId == "EV_CORE_C01" && flow.resultRewardPolicyConfirmed, "First combat policy missing.");
            var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", PlayerState.CreateLifeInitialState(37));
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Combat profile fixture.");
            foreach (var stat in run.PlayerState.Stats) run.PlayerState.SetStatValueForDebug(stat.StatId.Value, rules.MinimumStatValue);
            string before = JsonUtility.ToJson(run.PlayerState);
            Need(CombatRunSnapshotBuilder.TryCapture(run, rules, blueprint, blueprint.MinimumVigorBonus,
                MemoryCardLibrary.Find, out var snapshot, out string reason), "Combat snapshot: " + reason);
            var combat = RunCombatState.Create(snapshot, run.HalfMonthIndex);
            Need(run.TryBeginCombat(combat), "Begin current first combat.");
            Need(MemoryCombatSession.TryCreate(snapshot.Definition, out var session, out reason), "Combat session: " + reason);
            while (!session.IsFinished)
            {
                var wrong = (CombatAxis)(((int)session.CurrentAction.Axis + 1) % 3);
                Need(session.TryDecide(session.TurnIndex, wrong, -1, out _, out reason), "Combat turn: " + reason);
                combat.Capture(session, session.IsFinished);
                if (!session.IsFinished) { Need(session.TryAdvanceTurn(out reason), "Combat advance."); combat.Capture(session, false); }
            }
            Need(session.Outcome == CombatOutcome.Faint && combat.BeginAftermath() && combat.DismissNotice(), "Actual faint aftermath.");
            int affinity = run.RelationStates.GetFamiliarityOrDefault(flow.recoveryNpcId);
            for (int i = 0; i < flow.recoveryLines.Length; i++) Need(combat.AdvanceRecoveryPage(flow.recoveryLines.Length), "Recovery page.");
            Need(combat.CompleteRecovery(run, flow.recoveryLines.Length, flow.recoveryNpcId), "Actual recovery completion.");
            var row = new CombatRow { outcome = session.Outcome.ToString(), turns = session.CompletedTurnCount,
                playerUnchanged = before == JsonUtility.ToJson(run.PlayerState),
                replayValid = combat.TryReplay(out var replay) && replay.Outcome == CombatOutcome.Faint,
                recoveryExactlyOnce = !combat.CompleteRecovery(run, flow.recoveryLines.Length, flow.recoveryNpcId) &&
                    run.RelationStates.GetFamiliarityOrDefault(flow.recoveryNpcId) == affinity + 1 };
            Need(row.playerUnchanged && row.replayValid && row.recoveryExactlyOnce && run.CoreXpRewards.Receipts.Count == 0,
                "Mandatory first combat/recovery introduced XP or changed its existing policy.");
            report.mandatoryCombat = row;
        }
    }
}
#endif
