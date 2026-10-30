using System;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// A manual visit from a finished XP plan into existing event content.
    /// Optional caller-owned state and checkpoints preserve the complete life run.
    /// It neither schedules an event nor advances the life calendar or chooses a save destination.
    /// The host must suspend life controls during the visit. Context checks also reject a changed return target.
    /// </summary>
    public sealed class LifeCoreVisit
    {
        private readonly HalfMonthXpProgression life;
        private readonly CoreEventDefinition definition;
        private readonly CoreEventRunner runner;
        private readonly RunState sharedState;
        private readonly Func<RunState, string, bool> checkpointWriter;
        private HalfMonthPlan enteredPlan;
        private int enteredOffset;
        private RunState visitState;

        public bool IsActive { get; private set; }
        public bool HasReturned { get; private set; }
        public RunState RunState => visitState;
        public bool CanReturn
        {
            get
            {
                if (!IsActive || HasReturned || visitState == null || runner == null ||
                    !ReferenceEquals(life.Plan, enteredPlan) || life.HalfMonthOffset != enteredOffset ||
                    !ReferenceEquals(life.Player, visitState.PlayerState) ||
                    !ReferenceEquals(runner.RunState, visitState) || runner.CoreEvent != definition ||
                    !runner.IsMemoryOnly || visitState.CurrentEventId.Value != definition.EventId.Value)
                    return false;
                CoreNode node = definition.FindNode(visitState.CurrentNodeId.Value);
                return node != null && node.NodeType.Value == CoreNodeTypeIds.Complete &&
                    visitState.EventStates != null && visitState.EventStates.IsCompleted(definition.EventId.Value) &&
                    visitState.MemoryState != null &&
                    visitState.MemoryState.FindEventMemoryRecord(definition.EventId.Value) != null;
            }
        }

        public LifeCoreVisit(HalfMonthXpProgression life, CoreEventDefinition definition, CoreEventRunner runner,
            RunState sharedState = null, Func<RunState, string, bool> checkpointWriter = null)
        {
            this.life = life ?? throw new ArgumentNullException(nameof(life));
            this.definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
            this.runner = runner != null ? runner : throw new ArgumentNullException(nameof(runner));
            if ((sharedState == null) != (checkpointWriter == null))
                throw new ArgumentException("A caller-owned state and checkpoint writer must be supplied together.");
            this.sharedState = sharedState;
            this.checkpointWriter = checkpointWriter;
        }

        public bool TryEnter(HalfMonthPlan expectedPlan, out string reason)
        {
            reason = "";
            if (!CanStart(expectedPlan, out reason)) return false;
            if (string.IsNullOrWhiteSpace(definition.EventId.Value) ||
                string.IsNullOrWhiteSpace(definition.OpeningNodeId.Value) ||
                definition.FindNode(definition.OpeningNodeId.Value) == null)
            { reason = "The event opening is unavailable."; return false; }

            if (sharedState != null &&
                (!ReferenceEquals(sharedState.PlayerState, life.Player) || sharedState.LifeCoreVisitActive ||
                    sharedState.HalfMonthIndex != life.HalfMonthOffset))
            { reason = "A fresh visit requires the same life player and date, with no active saved visit."; return false; }

            // Never replace the caller's memory/evidence, or rewind a saved event to its opening.
            // Owned fresh entry must already be a clean opening; the runner validates this before applying it.
            RunState initial = sharedState ?? UDT3.State.RunState.CreateDebugInitialState(
                definition.EventId.Value, definition.OpeningNodeId.Value, life.Player);
            bool initialized = sharedState == null
                ? runner.TryInitializeMemorySession(definition, initial, out reason)
                : runner.TryInitializeOwnedSession(definition, initial, false, checkpointWriter, out reason);
            if (!initialized) return false;
            BindActive(initial);
            return true;
        }

        /// <summary>Bind the saved event position without applying opening or current-node operations.</summary>
        public bool TryRestoreActive(HalfMonthPlan expectedPlan, out string reason)
        {
            if (!CanStart(expectedPlan, out reason)) return false;
            if (sharedState == null || !sharedState.LifeCoreVisitActive ||
                !ReferenceEquals(sharedState.PlayerState, life.Player) ||
                sharedState.HalfMonthIndex != life.HalfMonthOffset)
            { reason = "An active saved visit with the same life player and date is required."; return false; }

            LifeProgressState saved = sharedState.LifeProgress;
            if (saved == null || saved.HalfMonthOffset != life.HalfMonthOffset || !saved.IsConfirmed ||
                saved.ActivityIds == null || saved.ActivityIds.Count != life.Plan.SlotCount ||
                saved.Settlement == null || saved.Settlement.NextSlotIndex != life.Plan.SlotCount)
            { reason = "The saved visit requires its completed life plan."; return false; }
            for (int i = 0; i < life.Plan.SlotCount; i++)
                if (!string.Equals(saved.ActivityIds[i], life.Plan.GetSlot(i), StringComparison.Ordinal))
                { reason = "The saved visit does not match the current life plan."; return false; }

            if (!runner.TryInitializeOwnedSession(definition, sharedState, true, checkpointWriter, out reason))
                return false;
            BindActive(sharedState);
            return true;
        }

        private bool CanStart(HalfMonthPlan expectedPlan, out string reason)
        {
            reason = "";
            if (sharedState?.RoutineDialogue?.HasActive == true && !sharedState.RoutineDialogue.Active.CompletionCommitted)
            { reason = "The active general dialogue must be completed before entering a Core event."; return false; }
            if (IsActive || HasReturned || visitState != null)
            { reason = "This test visit has already started."; return false; }
            if (!ReferenceEquals(life.Plan, expectedPlan) || life.Settlement == null ||
                !life.Settlement.IsComplete || life.IsComplete)
            { reason = "A completed current XP plan within the calendar is required."; return false; }
            return true;
        }

        private void BindActive(RunState state)
        {
            enteredPlan = life.Plan;
            enteredOffset = life.HalfMonthOffset;
            visitState = state;
            IsActive = true;
        }

        public bool TryReturn(out string reason)
        {
            reason = "";
            if (!CanReturn)
            { reason = "The event must be completed with its memory and the original life context intact."; return false; }
            IsActive = false;
            HasReturned = true;
            return true;
        }
    }
}
