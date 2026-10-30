using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.Core
{
    [Serializable]
    public sealed class LifeCoreCandidateDate
    {
        [SerializeField] private int year, month, half, weight = 100;
        public int Year => year;
        public int Month => month;
        public int Half => half;
        public int Weight => weight;
    }
    [Serializable]
    public sealed class LifeCoreScheduleEntry
    {
        [SerializeField] private CoreEventDefinition coreEvent;
        [SerializeField] private StableId windowId;
        [SerializeField] private string repeatGroupId = "";
        [SerializeField] private int year, month, half;
        [SerializeField] private List<StableId> requiredFlagIds = new List<StableId>();
        [SerializeField] private List<StableId> requiredEventIds = new List<StableId>();
        [SerializeField] private List<LifeCoreCandidateDate> candidateDates = new List<LifeCoreCandidateDate>();
        public CoreEventDefinition CoreEvent => coreEvent;
        public string WindowId => windowId.Value;
        public string RepeatGroupId => repeatGroupId ?? "";
        public int Year => year;
        public int Month => month;
        public int Half => half;
        public IReadOnlyList<StableId> RequiredFlagIds => requiredFlagIds?.AsReadOnly();
        public IReadOnlyList<StableId> RequiredEventIds => requiredEventIds?.AsReadOnly();
        public IReadOnlyList<LifeCoreCandidateDate> CandidateDates => candidateDates?.AsReadOnly();
        public bool IsSeeded => candidateDates != null && candidateDates.Count > 0;
    }

    /// <summary>
    /// Explicit fixed-date reservations for finishable content. Does not choose a random date,
    /// supply prerequisites, or turn a test context into saved story completion.
    /// Graph checks prevent scheduling an unfinished route; existing Core audits still own content correctness.
    /// </summary>
    [CreateAssetMenu(fileName = "LifeCoreSchedule", menuName = "UDT3/Life Core Schedule")]
    public sealed class LifeCoreScheduleDefinition : ScriptableObject
    {
        [SerializeField] private List<LifeCoreScheduleEntry> entries = new List<LifeCoreScheduleEntry>();
        public IReadOnlyList<LifeCoreScheduleEntry> Entries => entries?.AsReadOnly();
        public bool UsesSeedPlacement => entries != null && entries.Exists(x => x != null && x.IsSeeded);

        public void Validate(LifeCalendar calendar)
        {
            Require(calendar != null && entries != null, "Calendar or schedule entries are missing.");
            var events = new HashSet<string>(StringComparer.Ordinal);
            var windows = new HashSet<string>(StringComparer.Ordinal);
            var offsets = new HashSet<int>();
            foreach (LifeCoreScheduleEntry entry in entries)
            {
                Require(entry != null && entry.CoreEvent != null, "Scheduled Core definition is missing.");
                Require(ValidId(entry.CoreEvent.EventId.Value) && events.Add(entry.CoreEvent.EventId.Value),
                    "Scheduled event ID is empty or duplicated.");
                Require(ValidId(entry.WindowId) && windows.Add(entry.WindowId), "Window ID is empty or duplicated.");
                if (!entry.IsSeeded)
                    Require(offsets.Add(calendar.GetOffset(entry.Year, entry.Month, entry.Half)), "Two fixed Core reservations share a half-month.");
                else
                {
                    var candidates = new HashSet<int>();
                    foreach (var candidate in entry.CandidateDates)
                        Require(candidate != null && candidate.Weight > 0 && candidates.Add(calendar.GetOffset(candidate.Year, candidate.Month, candidate.Half)),
                            "Candidate date is invalid or duplicated.");
                }
                Require(entry.RequiredFlagIds != null, "Prerequisite list is missing.");
                var flags = new HashSet<string>(StringComparer.Ordinal);
                foreach (StableId flag in entry.RequiredFlagIds)
                    Require(ValidId(flag.Value) && flags.Add(flag.Value), "Prerequisite ID is empty or duplicated.");
                var prerequisites = new HashSet<string>(StringComparer.Ordinal);
                if (entry.RequiredEventIds != null)
                    foreach (StableId id in entry.RequiredEventIds)
                        Require(ValidId(id.Value) && id.Value != entry.CoreEvent.EventId.Value && prerequisites.Add(id.Value),
                            "Prerequisite event ID is invalid or duplicated.");
                ValidateFinishableGraph(entry.CoreEvent);
            }
        }

        private static void ValidateFinishableGraph(CoreEventDefinition definition)
        {
            Require(definition.Nodes != null && definition.Nodes.Count > 0, "Scheduled event has no graph.");
            var nodes = new Dictionary<string, CoreNode>(StringComparer.Ordinal);
            foreach (CoreNode node in definition.Nodes)
            {
                Require(node != null && ValidId(node.NodeId.Value) && !nodes.ContainsKey(node.NodeId.Value),
                    "Node ID is empty or duplicated.");
                nodes.Add(node.NodeId.Value, node);
            }
            var beforeResult = new HashSet<string>(StringComparer.Ordinal);
            var afterResult = new HashSet<string>(StringComparer.Ordinal);
            var visiting = new HashSet<string>(StringComparer.Ordinal);
            Visit(definition.OpeningNodeId.Value, false);

            void Visit(string nodeId, bool hasResult)
            {
                Require(ValidId(nodeId) && nodes.ContainsKey(nodeId), "Scheduled route has a missing node: " + nodeId);
                Require(!visiting.Contains(nodeId), "Scheduled route contains an unresolved cycle: " + nodeId);
                CoreNode node = nodes[nodeId];
                HashSet<string> done = hasResult ? afterResult : beforeResult;
                if (done.Contains(nodeId)) return;
                visiting.Add(nodeId);
                Require(node.ResultOperationIds != null, "Node operation references are missing.");
                foreach (StableId operation in node.ResultOperationIds)
                    Require(ValidId(operation.Value) && definition.FindResultOperation(operation.Value) != null,
                        "Scheduled route has a missing operation: " + operation.Value);

                switch (node.NodeType.Value)
                {
                    case CoreNodeTypeIds.Complete:
                        Require(hasResult, "A completed route has no result payload.");
                        break;
                    case CoreNodeTypeIds.ResponsibilityChoice:
                        ResponsibilityChoiceSet responsibilities = definition.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                        Require(responsibilities != null && responsibilities.Options != null && responsibilities.Options.Count > 0,
                            "Responsibility choices are unfinished.");
                        var choices = new HashSet<string>(StringComparer.Ordinal);
                        foreach (ResponsibilityChoiceOption option in responsibilities.Options)
                        {
                            Require(option != null && ValidId(option.ChoiceId.Value) && choices.Add(option.ChoiceId.Value),
                                "Responsibility choice is empty or duplicated.");
                            Visit(option.NextNodeId.Value, hasResult);
                        }
                        break;
                    case CoreNodeTypeIds.StyleChoice:
                        StyleChoiceSet styles = definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                        Require(styles != null && styles.OptionLeft != null && styles.OptionRight != null &&
                            ValidId(styles.OptionLeft.ChoiceId.Value) && ValidId(styles.OptionRight.ChoiceId.Value) &&
                            styles.OptionLeft.ChoiceId.Value != styles.OptionRight.ChoiceId.Value, "Style choices are unfinished.");
                        Visit(styles.OptionLeft.NextNodeId.Value, hasResult);
                        Visit(styles.OptionRight.NextNodeId.Value, hasResult);
                        break;
                    case CoreNodeTypeIds.StatGateBasic:
                    case CoreNodeTypeIds.StatGateDeep:
                        Require(node.ConditionRoutes != null && node.ConditionRoutes.Count == 1,
                            "Scheduled stat gate requires one explicit gate reference.");
                        StatGateData gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                        Require(gate != null, "Scheduled stat gate is unfinished.");
                        Visit(gate.EnabledNextNodeId.Value, hasResult);
                        Visit(gate.LockedNextNodeId.Value, hasResult);
                        break;
                    case CoreNodeTypeIds.Result:
                        CoreCompletionPayloadData payload = definition.FindCompletionPayload(nodeId);
                        Require(payload != null && ValidId(payload.ResultStateId.Value), "Scheduled result has no completion payload.");
                        Visit(node.NextNodeId.Value, true);
                        break;
                    case CoreNodeTypeIds.Scene:
                    case CoreNodeTypeIds.StatActionBasic:
                    case CoreNodeTypeIds.StatActionDeep:
                    case CoreNodeTypeIds.Reconverge:
                    case CoreNodeTypeIds.FinalePayoff:
                        Visit(node.NextNodeId.Value, hasResult);
                        break;
                    default:
                        throw new InvalidOperationException("Life Core schedule: unsupported or unfinished node type: " + node.NodeType.Value);
                }
                visiting.Remove(nodeId);
                done.Add(nodeId);
            }
        }

        private static bool ValidId(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            foreach (char character in value) if (char.IsWhiteSpace(character)) return false;
            return true;
        }
        private static void Require(bool valid, string reason)
        { if (!valid) throw new InvalidOperationException("Life Core schedule: " + reason); }
    }
}
