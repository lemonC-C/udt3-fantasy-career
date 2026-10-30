using System;
using System.Collections.Generic;

namespace UDT3.Runtime
{
    // In-memory API results only. These values are not serialized Stable IDs.
    public enum HalfMonthPlanFailure
    {
        None,
        InvalidSlot,
        InvalidActivityId,
        UnknownActivity,
        IncompletePlan,
        AlreadyConfirmed,
        NotConfirmed
    }

    /// <summary>
    /// Edits and snapshots a fixed number of activity references. Content IDs
    /// and catalog lookup are supplied by the caller, never defined here.
    /// Confirmation checks completeness and catalog membership only; it does
    /// not authorize execution, check resources/unlocks, advance time, or save.
    /// The catalog lookup must be synchronous and free of side effects.
    /// </summary>
    public sealed class HalfMonthPlan
    {
        private readonly string[] slots;
        private readonly Func<string, bool> isKnownActivity;
        private IReadOnlyList<string> confirmed;

        public int SlotCount => slots.Length;
        public bool IsConfirmed => confirmed != null;

        public HalfMonthPlan(int slotCount, Func<string, bool> isKnownActivity)
        {
            if (slotCount < 1)
                throw new ArgumentOutOfRangeException(nameof(slotCount));
            this.isKnownActivity = isKnownActivity ??
                throw new ArgumentNullException(nameof(isKnownActivity));
            slots = new string[slotCount];
        }

        public string GetSlot(int index)
        {
            if (!IsValidIndex(index))
                throw new ArgumentOutOfRangeException(nameof(index));
            return slots[index];
        }

        public bool TrySetSlot(int index, string activityId, out HalfMonthPlanFailure failure)
        {
            if (!CanEdit(index, out failure))
                return false;
            if (string.IsNullOrWhiteSpace(activityId))
                return Fail(HalfMonthPlanFailure.InvalidActivityId, out failure);
            // Do not trim, change case, or replace an unknown Stable String ID.
            if (!isKnownActivity(activityId))
                return Fail(HalfMonthPlanFailure.UnknownActivity, out failure);

            slots[index] = activityId;
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        public bool TryClearSlot(int index, out HalfMonthPlanFailure failure)
        {
            if (!CanEdit(index, out failure))
                return false;
            slots[index] = null;
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        public bool TryConfirm(out IReadOnlyList<string> snapshot,
            out HalfMonthPlanFailure failure)
        {
            snapshot = null;
            if (IsConfirmed)
                return Fail(HalfMonthPlanFailure.AlreadyConfirmed, out failure);
            if (!ValidateContents(out failure))
                return false;

            // Clone AND wrap: neither subsequent editing nor a caller casting
            // the returned collection can modify the confirmed snapshot.
            confirmed = Array.AsReadOnly((string[])slots.Clone());
            snapshot = confirmed;
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        public bool TryGetConfirmed(out IReadOnlyList<string> snapshot,
            out HalfMonthPlanFailure failure)
        {
            snapshot = null;
            if (!IsConfirmed)
                return Fail(HalfMonthPlanFailure.NotConfirmed, out failure);
            // A catalog may change between editing, confirmation, and retrieval.
            // Failure keeps the draft intact; BeginEdit allows correction.
            if (!ValidateContents(out failure))
                return false;
            snapshot = confirmed;
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        public void BeginEdit()
        {
            confirmed = null;
        }

        private bool ValidateContents(out HalfMonthPlanFailure failure)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                    return Fail(HalfMonthPlanFailure.IncompletePlan, out failure);
                if (!isKnownActivity(slots[i]))
                    return Fail(HalfMonthPlanFailure.UnknownActivity, out failure);
            }
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        private bool CanEdit(int index, out HalfMonthPlanFailure failure)
        {
            if (IsConfirmed)
                return Fail(HalfMonthPlanFailure.AlreadyConfirmed, out failure);
            if (!IsValidIndex(index))
                return Fail(HalfMonthPlanFailure.InvalidSlot, out failure);
            failure = HalfMonthPlanFailure.None;
            return true;
        }

        private bool IsValidIndex(int index) => index >= 0 && index < slots.Length;

        private static bool Fail(HalfMonthPlanFailure result, out HalfMonthPlanFailure failure)
        {
            failure = result;
            return false;
        }
    }
}
