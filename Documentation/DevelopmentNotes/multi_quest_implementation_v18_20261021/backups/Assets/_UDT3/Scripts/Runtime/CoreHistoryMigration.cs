using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// Reconciles saved meaning against authored current definitions. It never changes historical IDs,
    /// executes node operations, invents completion, or touches life/resources/relations/memory.
    /// The complete plan is checked before any mutation. Save15 receipts make the result repeatable.
    /// </summary>
    public static class CoreHistoryMigration
    {
        private sealed class EventPlan
        {
            public CoreEventDefinition Definition;
            public CoreContentMigrationReceipt Receipt;
            public string NodeId;
            public ActiveCoreEventState Active;
        }

        public static bool TryReconcile(RunState state, IEnumerable<CoreEventDefinition> currentDefinitions,
            IEnumerable<string> retiredJobIds, out string reason)
        {
            reason = "";
            if (state == null || currentDefinitions == null)
            { reason = "Saved state and current definitions are required."; return false; }
            var definitions = new Dictionary<string, CoreEventDefinition>(StringComparer.Ordinal);
            foreach (var definition in currentDefinitions)
            {
                if (definition == null) { reason = "The definition list contains a null entry."; return false; }
                if (!CoreEventContentSchema.IsSupported(definition.ContentSchemaVersion))
                { reason = "A definition uses an unsupported content schema version."; return false; }
                if (definition.ContentSchemaVersion != CoreEventContentSchema.CurrentVersion) continue;
                string eventId = definition.EventId.Value;
                if (string.IsNullOrWhiteSpace(eventId) || definition.ContentVersion <= 0 || definitions.ContainsKey(eventId))
                { reason = "Current definitions have an empty/duplicate event or invalid content version."; return false; }
                if (definition.Nodes == null || definition.ResponsibilityChoiceSets == null ||
                    definition.StyleChoiceSets == null || definition.ResultOperations == null)
                { reason = "A current definition is missing a graph/choice/operation collection."; return false; }
                definitions.Add(eventId, definition);
            }
            // Legacy-only catalogs retain their old runtime behavior and do not interpret current canon.
            if (definitions.Count == 0) return true;
            if (state.SaveVersion != RunState.CurrentSaveVersion || !state.ValidateCoreHistoryEnvelope() ||
                state.PlayerState == null || string.IsNullOrWhiteSpace(state.PlayerState.PlayerName) ||
                state.RelationStates == null || state.EventStates == null || state.MemoryState == null || state.ActiveCoreEventState == null ||
                state.ActiveCoreEventState.EventId.Value != state.CurrentEventId.Value)
            { reason = "Save15 Core history envelope or active event identity is invalid."; return false; }

            var retired = new HashSet<string>(retiredJobIds ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
            retired.Remove("");
            retired.Remove(null);
            var archiveJobs = new List<JobSelectionEvidenceRecord>();
            var archiveStyles = new List<StyleObservationRecord>();
            var plans = new List<EventPlan>();

            foreach (var job in state.JobEvidenceState.PrimarySelections)
                if (retired.Contains(job.JobId.Value) ||
                    (definitions.TryGetValue(job.EventId.Value, out var definition) && !JobMatches(definition, job)))
                    archiveJobs.Add(job);

            foreach (var style in state.StyleState.Observations)
            {
                if (!definitions.TryGetValue(style.EventId.Value, out var definition)) continue;
                var job = state.JobEvidenceState.PrimarySelections.FirstOrDefault(item =>
                    item.EventId.Value == style.EventId.Value && !archiveJobs.Contains(item));
                if (job == null || !StyleMatches(definition, style, job.ResponsibilityChoiceId.Value)) archiveStyles.Add(style);
            }

            foreach (var definition in definitions.Values)
            {
                string eventId = definition.EventId.Value;
                bool current = eventId == state.CurrentEventId.Value;
                bool completed = state.EventStates.IsCompleted(eventId);
                bool hasMemory = state.MemoryState.FindEventMemoryRecord(eventId) != null;
                if (completed != hasMemory)
                { reason = "Completion and historical event memory do not agree for " + eventId + "."; return false; }
                bool hasCurrentJob = state.JobEvidenceState.PrimarySelections.Any(item => item.EventId.Value == eventId);
                bool hasCurrentStyle = state.StyleState.Observations.Any(item => item.EventId.Value == eventId);
                bool hasHistorical = state.JobEvidenceState.HistoricalSelections.Any(item => item.EventId.Value == eventId) ||
                    state.StyleState.HistoricalObservations.Any(item => item.EventId.Value == eventId);
                if (!current && !completed && !hasCurrentJob && !hasCurrentStyle && !hasHistorical) continue;

                CoreContentMigrationReceipt existingReceipt = state.FindCoreMigrationReceipt(eventId, definition.ContentVersion);
                if (existingReceipt != null)
                {
                    if (archiveJobs.Any(item => item.EventId.Value == eventId) || archiveStyles.Any(item => item.EventId.Value == eventId))
                    { reason = "A versioned current-content receipt contains incompatible current evidence for " + eventId + "."; return false; }
                    if (!TryValidateCurrentStyleCounts(state.StyleState, out reason)) return false;
                    if ((current || C01SequentialContent.IsSequential(definition)) &&
                        !TryValidateStampedPosition(state, definition, existingReceipt, completed, out reason)) return false;
                    continue;
                }

                if (C01SequentialContent.IsSequential(definition))
                { reason = "C01 v3 cannot reinterpret an unstamped legacy position or history."; return false; }

                var plan = new EventPlan { Definition = definition };
                CoreContentMigrationStrategy strategy = CoreContentMigrationStrategy.PreserveCompletedHistory;
                ActiveCoreEventState previous = current ? state.ActiveCoreEventState : null;
                string previousNode = current ? state.CurrentNodeId.Value : "";
                if (current)
                {
                    if (completed)
                    {
                        var completeNodes = definition.Nodes.Where(item => item != null && item.NodeType.Value == CoreNodeTypeIds.Complete).ToList();
                        if (completeNodes.Count != 1)
                        { reason = "A completed historical event requires exactly one current completion node."; return false; }
                        plan.NodeId = completeNodes[0].NodeId.Value;
                        // Historical completed staging is preserved even when its old Job/Style is archived.
                        plan.Active = previous;
                    }
                    else if (!TryPlanActive(state, definition, archiveJobs, archiveStyles, out plan.NodeId,
                        out plan.Active, out strategy, out reason)) return false;
                }
                plan.Receipt = new CoreContentMigrationReceipt(eventId, definition.ContentVersion, previousNode, previous, strategy);
                plans.Add(plan);
            }

            // A global retired job can be archived outside the current content scope. Its raw IDs are retained.
            // Unknown non-retired event evidence and all unknown event styles remain untouched.
            foreach (var job in archiveJobs) state.JobEvidenceState.ArchiveSelection(job);
            foreach (var style in archiveStyles) state.StyleState.ArchiveObservation(style);
            if (archiveStyles.Count != 0 || plans.Count != 0) state.StyleState.RebuildCounts();
            foreach (var plan in plans)
            {
                if (plan.Active != null) state.ReplaceCorePosition(plan.NodeId, plan.Active);
                state.AddCoreMigrationReceipt(plan.Receipt);
            }
            return true;
        }

        // Stamped saves must already have exact current totals. Do not silently repair
        // corrupted current counts; the unstamped legacy path still rebuilds after its plan.
        private static bool TryValidateCurrentStyleCounts(StyleState state, out string reason)
        {
            reason = "";
            var expected = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var entry in StyleState.CreateEmpty().Counts) expected.Add(entry.StyleSide.Value, 0);
            foreach (var observation in state.Observations)
            {
                if (!expected.ContainsKey(observation.Side.Value))
                { reason = "Stamped current style observations contain an unsupported side."; return false; }
                expected[observation.Side.Value]++;
            }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in state.Counts)
                if (entry == null || !expected.TryGetValue(entry.StyleSide.Value, out int count) ||
                    !seen.Add(entry.StyleSide.Value) || entry.Count != count)
                { reason = "Stamped current style counts differ from current observation totals."; return false; }
            if (seen.Count != expected.Count)
            { reason = "Stamped current style counts do not contain every canonical side exactly once."; return false; }
            return true;
        }

        // A content stamp prevents a second rewind; it does not certify later saved staging.
        // Validate without replaying operations or changing the caller's state.
        private static bool TryValidateStampedPosition(RunState state, CoreEventDefinition definition,
            CoreContentMigrationReceipt receipt, bool completed, out string reason)
        {
            if (C01SequentialContent.IsSequential(definition))
                return C01SequentialContent.TryValidate(definition, state, out reason);
            if (!CoreEventResumeValidator.TryValidate(definition, state, out _, out reason)) return false;
            // Completed historical staging retains its original Job/Style even when their
            // current evidence was archived. Its completion position was checked above.
            if (completed && receipt.Strategy == CoreContentMigrationStrategy.PreserveCompletedHistory) return true;
            var active = state.ActiveCoreEventState;
            var job = state.JobEvidenceState.PrimarySelections.FirstOrDefault(item => item.EventId.Value == definition.EventId.Value);
            var style = state.StyleState.Observations.FirstOrDefault(item => item.EventId.Value == definition.EventId.Value);
            if (job == null)
            {
                if (completed || style != null || !RunState.IsCleanCoreProgress(active))
                { reason = "Stamped active staging has confirmed progress without its current job receipt."; return false; }
                return true;
            }
            if (active.ChosenResponsibilityId.Value != job.ResponsibilityChoiceId.Value || active.PrimaryJobId.Value != job.JobId.Value)
            { reason = "Stamped active responsibility/job staging differs from its current job receipt."; return false; }
            if (style == null)
            {
                if (completed || !string.IsNullOrEmpty(active.ChosenStyleChoiceId.Value) ||
                    !string.IsNullOrEmpty(active.StyleAxis.Value) || !string.IsNullOrEmpty(active.StyleSide.Value) ||
                    active.StatDepthReached.Value != "NONE" || !string.IsNullOrEmpty(active.StatIdUsed.Value) ||
                    !string.IsNullOrEmpty(active.ResultNodeId.Value))
                { reason = "Stamped active style/stat/result staging has no current style receipt."; return false; }
                return true;
            }
            if (active.ChosenStyleChoiceId.Value != style.StyleChoiceId.Value || active.StyleAxis.Value != style.Axis.Value ||
                active.StyleSide.Value != style.Side.Value)
            { reason = "Stamped active style staging differs from its current observation receipt."; return false; }
            return true;
        }

        private static bool JobMatches(CoreEventDefinition definition, JobSelectionEvidenceRecord job)
        {
            var responsibility = FindResponsibility(definition, job.ResponsibilityChoiceId.Value);
            var operation = definition.FindResultOperation(job.OperationId.Value);
            return responsibility != null && responsibility.JobId.Value == job.JobId.Value && operation != null &&
                operation.Type.Value == ResultOperationTypeIds.AddJobSelection && operation.SourceEventId.Value == job.EventId.Value &&
                operation.SourceChoiceId.Value == job.ResponsibilityChoiceId.Value && operation.Key.Value == job.JobId.Value;
        }

        private static bool StyleMatches(CoreEventDefinition definition, StyleObservationRecord style, string responsibilityId)
        {
            var responsibility = FindResponsibility(definition, responsibilityId);
            var set = definition.StyleChoiceSets.FirstOrDefault(item => item != null && responsibility != null &&
                item.BranchId == responsibility.BranchId && item.Axis.Value == style.Axis.Value &&
                ((item.OptionLeft != null && item.OptionLeft.ChoiceId.Value == style.StyleChoiceId.Value && item.OptionLeft.StyleSide.Value == style.Side.Value) ||
                 (item.OptionRight != null && item.OptionRight.ChoiceId.Value == style.StyleChoiceId.Value && item.OptionRight.StyleSide.Value == style.Side.Value)));
            var operation = definition.FindResultOperation(style.OperationId.Value);
            return set != null && operation != null && style.Weight == 1 &&
                operation.Type.Value == ResultOperationTypeIds.AddStyleObservation && operation.SourceEventId.Value == style.EventId.Value &&
                operation.SourceChoiceId.Value == style.StyleChoiceId.Value && operation.Key.Value == style.Axis.Value && operation.Value == style.Side.Value;
        }

        private static ResponsibilityChoiceOption FindResponsibility(CoreEventDefinition definition, string choiceId)
        {
            foreach (var set in definition.ResponsibilityChoiceSets)
                if (set != null && set.Options != null)
                    foreach (var option in set.Options)
                        if (option != null && option.ChoiceId.Value == choiceId) return option;
            return null;
        }

        private static bool TryPlanActive(RunState state, CoreEventDefinition definition,
            List<JobSelectionEvidenceRecord> archiveJobs, List<StyleObservationRecord> archiveStyles,
            out string nodeId, out ActiveCoreEventState active, out CoreContentMigrationStrategy strategy, out string reason)
        {
            reason = "";
            nodeId = definition.OpeningNodeId.Value;
            active = ActiveCoreEventState.Create(definition.EventId.Value);
            strategy = CoreContentMigrationStrategy.RestartCleanOpening;
            var opening = definition.FindNode(nodeId);
            if (opening == null || opening.NodeType.Value != CoreNodeTypeIds.Scene)
            { reason = "Current definition has no valid scene opening."; return false; }
            var old = state.ActiveCoreEventState;
            var oldJob = state.JobEvidenceState.PrimarySelections.FirstOrDefault(item => item.EventId.Value == definition.EventId.Value);
            var oldStyle = state.StyleState.Observations.FirstOrDefault(item => item.EventId.Value == definition.EventId.Value);
            if (oldJob == null)
            {
                if (!RunState.IsCleanCoreProgress(old) || oldStyle != null)
                { reason = "Active staging has confirmed progress without its job receipt."; return false; }
                return true;
            }
            if (old.ChosenResponsibilityId.Value != oldJob.ResponsibilityChoiceId.Value || old.PrimaryJobId.Value != oldJob.JobId.Value)
            { reason = "Active responsibility/job staging does not match its raw job receipt."; return false; }
            if (oldStyle != null &&
                (old.ChosenStyleChoiceId.Value != oldStyle.StyleChoiceId.Value || old.StyleAxis.Value != oldStyle.Axis.Value ||
                 old.StyleSide.Value != oldStyle.Side.Value))
            { reason = "Active style staging does not match its raw style receipt."; return false; }
            if (oldStyle == null && (!string.IsNullOrEmpty(old.ChosenStyleChoiceId.Value) ||
                !string.IsNullOrEmpty(old.StyleAxis.Value) || !string.IsNullOrEmpty(old.StyleSide.Value)))
            { reason = "Active style staging is missing its raw observation receipt."; return false; }
            if (archiveJobs.Contains(oldJob)) return true;

            var responsibility = FindResponsibility(definition, oldJob.ResponsibilityChoiceId.Value);
            active.RecordResponsibility(oldJob.ResponsibilityChoiceId);
            active.RecordPrimaryJob(oldJob.JobId);
            var styles = definition.StyleChoiceSets.Where(item => item != null && item.BranchId == responsibility.BranchId).ToList();
            if (styles.Count != 1)
            { reason = "A preserved responsibility requires exactly one current Style set."; return false; }
            var styleSet = styles[0];
            if (oldStyle != null && !archiveStyles.Contains(oldStyle))
            {
                var option = styleSet.OptionLeft != null && styleSet.OptionLeft.ChoiceId.Value == oldStyle.StyleChoiceId.Value
                    ? styleSet.OptionLeft : styleSet.OptionRight;
                nodeId = option.NextNodeId.Value;
                var action = definition.FindNode(nodeId);
                if (action == null || action.NodeType.Value == CoreNodeTypeIds.Complete)
                { reason = "A preserved current Style has no valid current action destination."; return false; }
                active.RecordStyle(oldStyle.StyleChoiceId, oldStyle.Axis, oldStyle.Side);
                strategy = CoreContentMigrationStrategy.PreserveStyleAtCurrentAction;
                return true;
            }
            var anchors = definition.Nodes.Where(item => item != null && item.NodeType.Value == CoreNodeTypeIds.StyleChoice &&
                item.ChoiceSetId.Value == styleSet.ChoiceSetId.Value).ToList();
            if (anchors.Count != 1)
            { reason = "A preserved responsibility requires exactly one current Style anchor."; return false; }
            nodeId = anchors[0].NodeId.Value;
            strategy = CoreContentMigrationStrategy.PreserveResponsibilityAtStyle;
            return true;
        }
    }
}
