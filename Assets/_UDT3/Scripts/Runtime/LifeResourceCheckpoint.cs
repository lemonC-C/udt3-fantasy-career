using System;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// Establishes when a finished life plan may have received later Core resource effects.
    /// Receipt count alone is not a handoff: the fourth visit can still be reviewing or shopping.
    /// Uses existing lifecycle and completion facts, without adding saved fields or inferring rewards.
    /// </summary>
    public static class LifeResourceCheckpoint
    {
        public static bool AllowsCoreResourceChanges(RunState state, LifeProgressState snapshot)
            => AllowsCoreResourceChanges(state, snapshot, state != null && state.LifeCoreVisitActive);

        public static bool AllowsCoreResourceChanges(RunState state, LifeProgressState snapshot, bool coreVisitActive)
        {
            if (state == null || snapshot == null || state.HalfMonthIndex != snapshot.HalfMonthOffset ||
                !snapshot.IsConfirmed || snapshot.ActivityIds == null || snapshot.ActivityIds.Count == 0 ||
                snapshot.Settlement == null || snapshot.Settlement.NextSlotIndex != snapshot.ActivityIds.Count ||
                snapshot.Settlement.Receipts == null || snapshot.Settlement.Receipts.Count != snapshot.ActivityIds.Count)
                return false;
            if ((state.RoutineDialogue?.HasActive == true && !state.RoutineDialogue.Active.CompletionCommitted) ||
                (state.VisitPrelude != null && !state.VisitPrelude.Completed)) return false;
            if (state.Birthdays?.HasCompletedAt(snapshot.HalfMonthOffset) == true &&
                state.Birthdays.Validate(state, out _)) return true;
            if (coreVisitActive) return true;

            string eventId = state.CurrentEventId.Value;
            if (string.IsNullOrWhiteSpace(eventId) || state.EventStates == null ||
                !state.EventStates.IsCompleted(eventId) || state.MemoryState == null) return false;
            EventMemoryRecord completed = state.MemoryState.FindEventMemoryRecord(eventId);
            return completed != null && string.Equals(completed.EventId.Value, eventId, StringComparison.Ordinal) &&
                completed.CompletedAtHalfMonthIndex == snapshot.HalfMonthOffset;
        }
    }
}
