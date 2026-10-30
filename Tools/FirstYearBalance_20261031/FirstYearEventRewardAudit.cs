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
    // In-memory branch fixtures only. This does not model natural gate access.
    public static class FirstYearEventRewardAudit
    {
        const string Review = "D:/unity/project/UDT3/Review/first_year_balance_20261031";
        [Serializable] public sealed class EventRow
        {
            public string eventId, path, branch, style, requestedDepth, actualDepth, resultNode;
            public int firstBasicSkipCount;
            public int nodeCount, goldBefore, goldAfter, fatigueBefore, fatigueAfter, affinityBefore, affinityAfter;
            public int residualXpBefore, residualXpAfter, statValueBefore, statValueAfter;
            public bool playerUnchanged, completionRecorded, duplicatePlayerUnchanged;
            public string scope = "Actual CoreEventRunner API; synthetic sufficient stats to inspect branch effects, not a natural progression route.";
        }
        [Serializable] public sealed class BonusCase { public int baseAmount, extraAmount, finalAmount; }
        [Serializable] public sealed class CombatCase
        {
            public string blueprint, outcome, recoveryNpc, scope = "Actual current C01 blueprint, stat projection, MemoryCombatSession and RunCombatState domain APIs; synthetic low-stat/nonzero-fatigue fixture, not a native UI or natural progression playthrough.";
            public int turns, goldBefore, goldAfter, fatigueBefore, fatigueAfter, affinityBefore, affinityAfter, affinityReceipts;
            public bool playerUnchanged, replayValid, duplicateRecoveryBlocked;
        }
        [Serializable] public sealed class InputReport
        {
            public string status = "RUNNING", failure;
            public int checks;
            public bool ownerSaveAccess, productionChanged;
            public string corePolicy = "Current runtime completion writes job/style/memory/event receipts, with no numeric XP/Gold/fatigue reward operation. Proposed XP v2 is not applied.";
            public string combatPolicy = "C01 mandatory combat completion has no XP/Gold/fatigue effect; faint recovery credits its actual recovery NPC +1 familiarity once.";
            public string birthdayPolicy = "Attendees +10 capped100; fatigue cleared; next half only, each attendee regular NPC WORK and already-eligible LEARN independently once; floor each numeric quarter.";
            public List<EventRow> rows = new List<EventRow>();
            public List<BonusCase> birthdayCases = new List<BonusCase>();
            public CombatCase mandatoryCombat;
        }
        static InputReport report;
        static void Need(bool value, string reason)
        { report.checks++; if (!value) throw new InvalidOperationException(reason); }

        public static int Run()
        {
            if (!Application.isBatchMode || Application.companyName != "UDT3_AutomatedAudit")
                throw new InvalidOperationException("Isolated audit project required.");
            Directory.CreateDirectory(Review); report = new InputReport();
            try
            {
                foreach (int order in new[] { 1, 2, 3, 4 })
                {
                    string path = "Assets/_UDT3/Data/CoreEvents/C" + order.ToString("00") + "_Phase7.asset";
                    var definition = C01ContentVersionResolver.ForNewEntry(AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(path));
                    path = AssetDatabase.GetAssetPath(definition);
                    Need(definition != null, "Missing current Core asset " + path);
                    var set = definition.ResponsibilityChoiceSets.First();
                    foreach (var option in set.Options)
                        foreach (bool left in new[] { true, false })
                            foreach (string depth in new[] { "NONE", "BASIC", "DEEP" })
                                for (int skip = 0; skip < (depth == "NONE" ? 1 : Math.Max(1, definition.StatGates.Count(g => g.Stage.Value == "BASIC"))); skip++)
                                    Inspect(definition, path, option.BranchId, left, depth, skip);
                }
                InspectMandatoryCombat();
                foreach (int amount in new[] { 0, 1, 2, 3, 4, 6, 8, 10, 11, 12, 13, 14, 15, 16, 40, 60, 100 })
                {
                    int extra = BirthdayService.ExtraAmount(amount);
                    Need(extra == amount / 4, "Quarter rounding differs.");
                    report.birthdayCases.Add(new BonusCase { baseAmount = amount, extraAmount = extra, finalAmount = amount + extra });
                }
                Need(BirthdayService.ExtraAmount(6) + BirthdayService.ExtraAmount(3) == 1,
                    "LEARN bonus must floor each grant, not total9/4=2.");
                report.status = "PASS";
            }
            catch (Exception error) { report.status = "FAIL"; report.failure = error.ToString(); throw; }
            finally { File.WriteAllText(Review + "/event_reward_inputs.json", JsonUtility.ToJson(report, true)); }
            return report.checks;
        }

        static int Affinity(RunState run)
        {
            int sum = 0;
            foreach (var id in BirthdayDialogueCatalog.RegularNpcIds.Concat(BirthdayDialogueCatalog.FixedFriendIds))
                sum += run.RelationStates.GetFamiliarityOrDefault(id);
            return sum;
        }
        static void InspectMandatoryCombat()
        {
            var flow = JsonUtility.FromJson<DemoCombatContent>(Resources.Load<TextAsset>("Combat/DemoFlow").text);
            var blueprint = OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(flow.blueprintResource).text);
            var rules = CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>(flow.statRulesResource).text);
            Need(flow.triggerEventId == "EV_CORE_C01" && flow.resultRewardPolicyConfirmed, "Current C01 combat contract missing.");
            var player = PlayerState.CreateLifeInitialState(37);
            var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Combat fixture profile bind.");
            foreach (var stat in player.Stats) player.SetStatValueForDebug(stat.StatId.Value, rules.MinimumStatValue);
            // Only this owned, in-memory input fixture gets nonzero fatigue. No tuning or saves are changed.
            JsonUtility.FromJsonOverwrite("{\"fatigue\":41}", player);
            var row = new CombatCase { blueprint = blueprint.Id, recoveryNpc = flow.recoveryNpcId,
                goldBefore = player.Gold, fatigueBefore = player.Fatigue,
                affinityBefore = run.RelationStates.GetFamiliarityOrDefault(flow.recoveryNpcId) };
            string before = JsonUtility.ToJson(player);
            Need(CombatRunSnapshotBuilder.TryCapture(run, rules, blueprint, blueprint.MinimumVigorBonus,
                MemoryCardLibrary.Find, out var snapshot, out string reason), "Current combat projection: " + reason);
            var combat = RunCombatState.Create(snapshot, run.HalfMonthIndex);
            Need(run.TryBeginCombat(combat), "Current combat state cannot begin.");
            Need(MemoryCombatSession.TryCreate(snapshot.Definition, out var session, out reason), "Current combat session: " + reason);
            while (!session.IsFinished)
            {
                var wrongAxis = (CombatAxis)(((int)session.CurrentAction.Axis + 1) % 3);
                Need(session.TryDecide(session.TurnIndex, wrongAxis, -1, out _, out reason), "Actual combat turn: " + reason);
                combat.Capture(session, session.IsFinished);
                if (!session.IsFinished)
                {
                    Need(session.TryAdvanceTurn(out reason), "Actual combat advance: " + reason);
                    combat.Capture(session, false);
                }
            }
            row.turns = session.CompletedTurnCount; row.outcome = session.Outcome.ToString();
            Need(session.Outcome == CombatOutcome.Faint, "Low-stat fixture did not reach actual faint outcome.");
            Need(combat.BeginAftermath() && combat.Phase == CombatFlowPhase.FaintNotice, "Actual faint aftermath.");
            Need(combat.DismissNotice() && combat.Phase == CombatFlowPhase.RecoveryDialogue, "Actual faint notice transition.");
            for (int page = 0; page < flow.recoveryLines.Length; page++)
                Need(combat.AdvanceRecoveryPage(flow.recoveryLines.Length), "Actual recovery dialogue page.");
            Need(combat.CompleteRecovery(run, flow.recoveryLines.Length, flow.recoveryNpcId), "Actual recovery affinity commit.");
            row.affinityAfter = run.RelationStates.GetFamiliarityOrDefault(flow.recoveryNpcId);
            row.affinityReceipts = run.TrustQuests.AffinityGains.Count;
            row.duplicateRecoveryBlocked = !combat.CompleteRecovery(run, flow.recoveryLines.Length, flow.recoveryNpcId);
            Need(row.duplicateRecoveryBlocked && row.affinityAfter == row.affinityBefore + 1 && row.affinityReceipts == 1 &&
                run.RelationStates.GetFamiliarityOrDefault(flow.recoveryNpcId) == row.affinityAfter &&
                run.TrustQuests.AffinityGains.Count == row.affinityReceipts, "Recovery familiarity must commit exactly once.");
            row.goldAfter = player.Gold; row.fatigueAfter = player.Fatigue;
            row.playerUnchanged = JsonUtility.ToJson(player) == before;
            row.replayValid = combat.TryReplay(out var replay) && replay.Outcome == CombatOutcome.Faint;
            Need(row.playerUnchanged && row.replayValid, "Mandatory combat/recovery changed XP, Gold or fatigue, or replay failed.");
            report.mandatoryCombat = row;
        }
        static void Inspect(CoreEventDefinition definition, string path, string branch, bool left, string depth, int firstBasicSkipCount)
        {
            var player = PlayerState.CreateLifeInitialState(137);
            int sufficient = Math.Max(40, definition.StatGates.Max(g => g.RequiredValue));
            Need(sufficient < 100, "Gate fixture must remain below XP cap.");
            var run = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value, player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current), "Cannot bind actual current growth profile.");
            foreach (var stat in player.Stats) player.SetStatValueForDebug(stat.StatId.Value, sufficient);
            var row = new EventRow { eventId = definition.EventId.Value, path = path, branch = branch,
                style = left ? "left" : "right", requestedDepth = depth, firstBasicSkipCount = firstBasicSkipCount,
                goldBefore = player.Gold, fatigueBefore = player.Fatigue,
                affinityBefore = Affinity(run), residualXpBefore = player.Stats.Sum(s => s.Xp), statValueBefore = player.Stats.Sum(s => s.Value) };
            string before = JsonUtility.ToJson(player);
            var holder = new GameObject("Owned in-memory first-year Core reward audit"); holder.SetActive(false);
            try
            {
                var runner = holder.AddComponent<CoreEventRunner>();
                Need(runner.TryInitializeMemorySession(definition, run, out string reason), "Core init: " + reason);
                bool tookBasic = false, tookDeep = false; int basicGatesSeen = 0;
                for (int count = 0; count < 240; count++)
                {
                    var node = definition.FindNode(run.CurrentNodeId.Value);
                    Need(node != null, "Unknown current Core node."); row.nodeCount++;
                    if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                    {
                        row.resultNode = node.NodeId.Value;
                        row.actualDepth = run.ActiveCoreEventState.StatDepthReached.Value;
                        row.completionRecorded = run.EventStates.IsCompleted(definition.EventId.Value) &&
                            run.MemoryState.FindEventMemoryRecord(definition.EventId.Value) != null;
                        Need(row.completionRecorded, "Completion pair missing.");
                        string once = JsonUtility.ToJson(player);
                        runner.DebugReapplyCurrentNodeOperations();
                        row.duplicatePlayerUnchanged = JsonUtility.ToJson(player) == once;
                        Need(row.duplicatePlayerUnchanged, "Duplicate Core completion changed player.");
                        break;
                    }
                    if (runner.UsesDeferredPerformance && !runner.IsCurrentPerformanceConfirmed)
                        Need(runner.ConfirmCurrentNodePerformance(node.NodeId.Value), "Cannot confirm actual C01 presentation " + node.NodeId.Value);
                    bool moved;
                    if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) moved = runner.SelectResponsibilityBranch(branch);
                    else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) moved = runner.SelectStyleOption(left);
                    else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {
                        var gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                        Need(gate != null, "Missing stat gate.");
                        bool take = gate.Stage.Value == "BASIC" ? depth != "NONE" && !tookBasic && basicGatesSeen++ >= firstBasicSkipCount : depth == "DEEP" && tookBasic && !tookDeep;
                        if (take)
                        {
                            moved = runner.TakeCurrentStatGateOption();
                            if (moved) { if (gate.Stage.Value == "BASIC") tookBasic = true; else tookDeep = true; }
                            else moved = runner.ContinueCurrentStatGate();
                        }
                        else moved = runner.ContinueCurrentStatGate();
                    }
                    else moved = runner.AdvanceToNextNode();
                    Need(moved, "Core did not advance " + definition.EventId.Value + ":" + node.NodeId.Value);
                }
                Need(row.completionRecorded, "Core path loop limit.");
            }
            finally { UnityEngine.Object.DestroyImmediate(holder); }
            row.goldAfter = player.Gold; row.fatigueAfter = player.Fatigue; row.affinityAfter = Affinity(run);
            row.residualXpAfter = player.Stats.Sum(s => s.Xp); row.statValueAfter = player.Stats.Sum(s => s.Value);
            row.playerUnchanged = before == JsonUtility.ToJson(player);
            Need(row.playerUnchanged && row.affinityAfter == row.affinityBefore,
                "New numerical Core reward detected; recompute rather than assume zero.");
            report.rows.Add(row);
        }
    }
}
#endif
