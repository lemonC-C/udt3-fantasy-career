using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>The C01 manuscript v2 contract inside the existing Core runtime/save envelope.</summary>
    public static class C01SequentialContent
    {
        public const string EventId = "EV_CORE_C01";
        public const int ContentVersion = 3;
        public const string ResourcePath = "CoreEvents/C01_SequentialV3";
        public const string NodePrefix = "N_C01_V3_";
        public const string EnteredTag = "MEM_C01_V3_ENTERED";
        public const string KnownAtEntryTag = "MEM_C01_V3_NAME_WAS_KNOWN";
        public const string NameTag = "MEM_NPC_COACHMAN_C01_V3_NAME_EXCHANGED";
        public const string DonePrefix = "MEM_C01_V3_DONE_";
        public const string ActionPrefix = "MEM_C01_V3_ACTION_";
        public const string DecisionPrefix = "MEM_C01_V3_DECISION_";

        public static bool IsSequential(CoreEventDefinition definition) => definition != null &&
            definition.EventId.Value == EventId && definition.ContentVersion == ContentVersion &&
            definition.ContentSchemaVersion == CoreEventContentSchema.CurrentVersion &&
            definition.OpeningNodeId.Value == NodePrefix + "OPEN_WATER";

        public static CoreEventDefinition Load()
        {
            var definition = Resources.Load<CoreEventDefinition>(ResourcePath);
            return IsSequential(definition) ? definition : null;
        }

        public static string DoneTag(CoreNode node) => DonePrefix + node.NodeId.Value.Substring(NodePrefix.Length);
        public static bool IsConfirmed(RunState state, CoreNode node) => node != null &&
            (node.NodeType.Value == CoreNodeTypeIds.Complete || state.MemoryState.ContainsGlobalTag(DoneTag(node)));
        private static void Tag(RunState state, string id) => state.MemoryState.SetGlobalTag(new StableId(id), true, out _);

        public static void CaptureEntry(RunState state)
        {
            if (state.MemoryState.ContainsGlobalTag(EnteredTag)) return;
            bool known = state.RelationStates.GetStageOrDefault("NPC_COACHMAN") >= 1 ||
                state.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL") ||
                state.MemoryState.ContainsNpcMemoryTag("NPC_COACHMAN", NameTag) &&
                state.RelationStates.ContainsNpcMemoryTag("NPC_COACHMAN", NameTag);
            if (known) Tag(state, KnownAtEntryTag);
            Tag(state, EnteredTag);
        }

        public static string PerformanceAction(CoreNode node)
        {
            if (node == null) return "";
            string id = node.NodeId.Value;
            foreach (string role in new[] { "A", "B" })
                foreach (string side in new[] { "J", "P" })
                    if (id == NodePrefix + role + "_" + side + "_ACTION") return "METHOD_" + role + "_" + side;
            if (id == NodePrefix + "C_J_ACTION") return "METHOD_C_J";
            if (id == NodePrefix + "C_P_EXCHANGE") return "METHOD_C_P";
            if (id == NodePrefix + "D_J_RELAY") return "METHOD_D_J";
            if (id == NodePrefix + "D_P_FIRST_MESSAGE") return "METHOD_D_P";
            if (id == NodePrefix + "A_FIRST_RESULT_AND_DISCOVERY") return "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT";
            if (id == NodePrefix + "A_RESULT_DEEP") return "ALIGN_AND_TEST_EXISTING_SLUICE";
            if (id == NodePrefix + "B_RESULT_BASIC") return "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE";
            return "";
        }

        public static string[] ActualActions(CoreNode node)
        {
            string action = PerformanceAction(node);
            if (action == "ALIGN_AND_TEST_EXISTING_SLUICE")
                return new[] { "ALIGN_EXISTING_GATE_PIN_GUIDE", "TEST_ONE_GATE_OPEN_CLOSE" };
            return string.IsNullOrEmpty(action) ? Array.Empty<string>() : new[] { action };
        }

        public static bool CanTakeGate(RunState state, CoreNode node, StatGateData gate)
        {
            if (!IsConfirmed(state, node)) return false;
            if (gate.Stage.Value == "DEEP") return state.ActiveCoreEventState.StatDepthReached.Value == "BASIC" &&
                state.MemoryState.ContainsGlobalTag(ActionPrefix + "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT");
            return state.JobEvidenceState.PrimarySelections.Any(j => j.EventId.Value == EventId) &&
                state.StyleState.Observations.Any(s => s.EventId.Value == EventId);
        }

        public static void RecordGateDecision(RunState state, StatGateData gate, bool take) =>
            Tag(state, DecisionPrefix + GateKey(gate) + (take ? "_USE" : "_SKIP"));
        private static string GateKey(StatGateData gate) =>
            (gate.StatId.Value == "STAT_CRAFT" ? "A_" : "B_") + gate.Stage.Value;

        public static string ResolveNext(RunState state, CoreNode node)
        {
            if (node.NodeId.Value == NodePrefix + "WORLD_HANDOFF") return NodePrefix +
                (state.MemoryState.ContainsGlobalTag(KnownAtEntryTag) ? "NAME_KNOWN" : "NAME_ASK");
            return node.NextNodeId.Value;
        }

        // The host invokes this only after the authored group's final visible frame.
        // Existing operations supply their original per-event duplicate protection.
        public static bool Confirm(CoreEventDefinition definition, RunState state, CoreNode node, UnityEngine.Object context)
        {
            if (!IsSequential(definition) || state == null || node == null ||
                node.NodeId.Value != state.CurrentNodeId.Value || IsConfirmed(state, node)) return false;
            if (!TryValidate(definition, state, out _)) return false;
            foreach (var id in node.ResultOperationIds)
            {
                var operation = definition.FindResultOperation(id.Value);
                if (operation == null) return false;
                if (!ResultOperationResolver.ApplySingleOperation(operation, state, context) &&
                    operation.Type.Value != ResultOperationTypeIds.SetMemoryTag &&
                    operation.Type.Value != ResultOperationTypeIds.SetNpcMemoryTag) return false;
            }
            string action = PerformanceAction(node);
            foreach (string actual in ActualActions(node)) Tag(state, ActionPrefix + actual);
            if (action == "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT")
                state.ActiveCoreEventState.RecordStatDepth(new StableId("BASIC"), new StableId("STAT_CRAFT"));
            if (action == "ALIGN_AND_TEST_EXISTING_SLUICE")
                state.ActiveCoreEventState.RecordStatDepth(new StableId("DEEP"), new StableId("STAT_CRAFT"));
            if (action == "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE")
                state.ActiveCoreEventState.RecordStatDepth(new StableId("BASIC"), new StableId("STAT_STAMINA"));
            Tag(state, DoneTag(node));
            return true;
        }

        /// <summary>Reject future receipts, selection-only evidence and incompatible saved paths without mutation.</summary>
        public static bool TryValidate(CoreEventDefinition definition, RunState state, out string reason)
        {
            reason = "";
            if (!IsSequential(definition) || state == null || state.MemoryState == null || state.RelationStates == null ||
                state.PlayerState == null || state.EventStates == null || !state.ValidateCoreHistoryEnvelope() ||
                state.FindCoreMigrationReceipt(EventId, ContentVersion) == null ||
                !state.MemoryState.ContainsGlobalTag(EnteredTag))
            { reason = "C01 v3 provenance or entry snapshot is missing."; return false; }
            if (state.CurrentEventId.Value != EventId) return ValidateCompletedHistory(definition, state, out reason);
            if (!CoreEventResumeValidator.TryValidate(definition, state, out var current, out reason)) return false;
            var active = state.ActiveCoreEventState;
            var path = new HashSet<string>(StringComparer.Ordinal);
            var actions = new HashSet<string>(StringComparer.Ordinal);
            var decisions = new HashSet<string>(StringComparer.Ordinal);
            CoreNode cursor = definition.FindNode(definition.OpeningNodeId.Value);
            bool reached = false;
            for (int i = 0; i <= definition.Nodes.Count; i++)
            {
                if (cursor == null || !path.Add(cursor.NodeId.Value)) break;
                bool here = cursor.NodeId.Value == current.NodeId.Value;
                bool confirmed = IsConfirmed(state, cursor);
                if (!here && !confirmed) break;
                if (confirmed) foreach (string action in ActualActions(cursor)) actions.Add(action);
                if (here) { reached = true; break; }
                string next;
                if (cursor.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    var set = definition.FindResponsibilityChoiceSet(cursor.ChoiceSetId.Value);
                    var choice = set?.Options.FirstOrDefault(o => o.ChoiceId.Value == active.ChosenResponsibilityId.Value);
                    next = choice?.NextNodeId.Value;
                }
                else if (cursor.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                {
                    var set = definition.FindStyleChoiceSet(cursor.ChoiceSetId.Value);
                    var choice = set?.OptionLeft?.ChoiceId.Value == active.ChosenStyleChoiceId.Value ? set.OptionLeft :
                        set?.OptionRight?.ChoiceId.Value == active.ChosenStyleChoiceId.Value ? set.OptionRight : null;
                    next = choice?.NextNodeId.Value;
                }
                else if (CoreNodeTypeIds.RequiresStatResolution(cursor.NodeType.Value))
                {
                    var gate = definition.FindStatGate(cursor.ConditionRoutes[0].Value);
                    string prefix = DecisionPrefix + GateKey(gate);
                    bool take = state.MemoryState.ContainsGlobalTag(prefix + "_USE");
                    bool skip = state.MemoryState.ContainsGlobalTag(prefix + "_SKIP");
                    if (take == skip) break;
                    decisions.Add(prefix + (take ? "_USE" : "_SKIP"));
                    if (take && (!state.PlayerState.TryGetStatValue(gate.StatId.Value, out int value) || value < gate.RequiredValue)) break;
                    next = take ? gate.EnabledNextNodeId.Value : gate.LockedNextNodeId.Value;
                }
                else next = ResolveNext(state, cursor);
                cursor = definition.FindNode(next);
            }
            if (!reached) { reason = "C01 v3 saved cursor is ahead of confirmed execution or its selected path."; return false; }
            bool responsibilitySelected = path.Any(id => id != current.NodeId.Value &&
                definition.FindNode(id).NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice);
            bool methodSelected = path.Any(id => id != current.NodeId.Value &&
                definition.FindNode(id).NodeType.Value == CoreNodeTypeIds.StyleChoice);
            if (!responsibilitySelected && !string.IsNullOrEmpty(active.ChosenResponsibilityId.Value) ||
                !methodSelected && (!string.IsNullOrEmpty(active.ChosenStyleChoiceId.Value) ||
                    !string.IsNullOrEmpty(active.StyleAxis.Value) || !string.IsNullOrEmpty(active.StyleSide.Value)))
            { reason = "C01 v3 has a choice intent before its decision point."; return false; }
            var seenTags = new HashSet<string>(StringComparer.Ordinal);
            foreach (var tag in state.MemoryState.GlobalTags)
            {
                string id = tag.Value;
                if (!seenTags.Add(id)) { reason = "Saved global memory contains duplicate tags."; return false; }
                if (id.StartsWith(DonePrefix, StringComparison.Ordinal) && !path.Contains(NodePrefix + id.Substring(DonePrefix.Length)) ||
                    id.StartsWith(ActionPrefix, StringComparison.Ordinal) && !actions.Contains(id.Substring(ActionPrefix.Length)) ||
                    id.StartsWith(DecisionPrefix, StringComparison.Ordinal) && !decisions.Contains(id))
                { reason = "C01 v3 contains a receipt outside the executed path."; return false; }
            }
            if (actions.Any(action => !state.MemoryState.ContainsGlobalTag(ActionPrefix + action)))
            { reason = "C01 v3 completed presentation is missing its actual action receipt."; return false; }
            string method = actions.FirstOrDefault(a => a.StartsWith("METHOD_", StringComparison.Ordinal));
            var jobs = state.JobEvidenceState.PrimarySelections.Where(j => j.EventId.Value == EventId).ToList();
            var styles = state.StyleState.Observations.Where(s => s.EventId.Value == EventId).ToList();
            if (method == null)
            {
                if (jobs.Count != 0 || styles.Count != 0 || !string.IsNullOrEmpty(active.PrimaryJobId.Value))
                { reason = "C01 v3 has evidence before the first actual method performance."; return false; }
            }
            else if (jobs.Count != 1 || styles.Count != 1 || jobs[0].ResponsibilityChoiceId.Value != active.ChosenResponsibilityId.Value ||
                jobs[0].JobId.Value != active.PrimaryJobId.Value || styles[0].StyleChoiceId.Value != active.ChosenStyleChoiceId.Value ||
                styles[0].Axis.Value != "AXIS_JP" || styles[0].Side.Value != "STYLE_" + method.Substring(method.Length - 1) ||
                active.StyleAxis.Value != styles[0].Axis.Value || active.StyleSide.Value != styles[0].Side.Value)
            { reason = "C01 v3 actual method and job/JP evidence do not agree."; return false; }
            if (method != null)
            {
                var jobOperation = definition.FindResultOperation(jobs[0].OperationId.Value);
                var styleOperation = definition.FindResultOperation(styles[0].OperationId.Value);
                if (jobOperation == null || jobOperation.Type.Value != ResultOperationTypeIds.AddJobSelection ||
                    jobOperation.SourceChoiceId.Value != jobs[0].ResponsibilityChoiceId.Value || jobOperation.Key.Value != jobs[0].JobId.Value ||
                    styleOperation == null || styleOperation.Type.Value != ResultOperationTypeIds.AddStyleObservation ||
                    styleOperation.SourceChoiceId.Value != styles[0].StyleChoiceId.Value || styleOperation.Key.Value != styles[0].Axis.Value ||
                    styleOperation.Value != styles[0].Side.Value)
                { reason = "C01 v3 evidence operation provenance differs from the approved definition."; return false; }
            }
            string depth = actions.Contains("TEST_ONE_GATE_OPEN_CLOSE") ? "DEEP" :
                actions.Contains("REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT") || actions.Contains("MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE") ? "BASIC" : "NONE";
            string stat = depth == "NONE" ? "" : actions.Contains("MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE") ? "STAT_STAMINA" : "STAT_CRAFT";
            if (active.StatDepthReached.Value != depth || active.StatIdUsed.Value != stat)
            { reason = "C01 v3 actual completed depth differs from its action receipts."; return false; }
            string resultNode = path.FirstOrDefault(id => definition.FindNode(id).NodeType.Value == CoreNodeTypeIds.Result) ?? "";
            if (active.ResultNodeId.Value != resultNode)
            { reason = "C01 v3 saved result staging differs from the selected result path."; return false; }
            string expectedOutcome = string.IsNullOrEmpty(resultNode) ||
                !state.MemoryState.ContainsGlobalTag(DonePrefix + resultNode.Substring(NodePrefix.Length)) ? "" :
                "MEM_C01_V3_OUTCOME_" + resultNode.Substring(NodePrefix.Length).Replace("_RESULT_", "_");
            var outcomes = state.MemoryState.GlobalTags.Where(tag => tag.Value.StartsWith("MEM_C01_V3_OUTCOME_", StringComparison.Ordinal)).ToList();
            if (outcomes.Count != (expectedOutcome == "" ? 0 : 1) ||
                expectedOutcome != "" && outcomes[0].Value != expectedOutcome)
            { reason = "C01 v3 outcome memory is ahead of, or differs from, the completed result presentation."; return false; }
            bool named = path.Any(id => (id == NodePrefix + "NAME_INTRODUCTION" || id == NodePrefix + "NAME_KNOWN") &&
                state.MemoryState.ContainsGlobalTag(DonePrefix + id.Substring(NodePrefix.Length)));
            if (named != (state.MemoryState.ContainsNpcMemoryTag("NPC_COACHMAN", NameTag) &&
                state.RelationStates.ContainsNpcMemoryTag("NPC_COACHMAN", NameTag)))
            { reason = "C01 v3 name recognition differs from the completed name exchange."; return false; }
            return true;
        }

        private static bool ValidateCompletedHistory(CoreEventDefinition definition, RunState state, out string reason)
        {
            // The original C01 cursor is no longer active. Its versioned outcome, method
            // and name receipts remain history and never reinterpret legacy observations.
            var memory = state.MemoryState.FindEventMemoryRecord(EventId);
            reason = "";
            if (memory == null || !state.EventStates.IsCompleted(EventId) ||
                !memory.ResultStateId.Value.StartsWith("RES_C01_V3_", StringComparison.Ordinal))
            { reason = "C01 v3 historical completion is missing its versioned result."; return false; }
            return true;
        }
    }
}
