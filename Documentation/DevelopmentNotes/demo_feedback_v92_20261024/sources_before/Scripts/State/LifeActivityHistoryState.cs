using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    /// <summary>
    /// Counts of completed activities before the current half-month, using exact existing activity IDs.
    /// A nonzero starting offset explicitly means earlier history is unknown, not zero.
    /// Current-half-month receipts are counted separately and never duplicated in this ledger.
    /// </summary>
    [Serializable]
    public sealed class LifeActivityHistoryState
    {
        [SerializeField] private int historySchemaVersion;
        [SerializeField] private int historyKnownFromOffset;
        [SerializeField] private LifeActivityCountState[] counts;
        [SerializeField] private int skippedSlots;
        public int SkippedSlots => skippedSlots;

        public int HistoryKnownFromOffset => historyKnownFromOffset;
        public IReadOnlyList<LifeActivityCountState> Counts => counts == null ? null : Array.AsReadOnly(counts);
        internal bool HasPayload => skippedSlots != 0 || historySchemaVersion != 0 || historyKnownFromOffset != 0 ||
            (counts != null && counts.Length != 0);

        internal LifeActivityHistoryState(int knownFromOffset, IDictionary<string, int> beforeCurrentPlan, int skipped = 0)
        {
            skippedSlots = skipped;
            historySchemaVersion = 1;
            historyKnownFromOffset = knownFromOffset;
            var ids = new List<string>(beforeCurrentPlan.Keys);
            ids.Sort(StringComparer.Ordinal);
            counts = new LifeActivityCountState[ids.Count];
            for (int i = 0; i < ids.Count; i++)
                counts[i] = new LifeActivityCountState(ids[i], beforeCurrentPlan[ids[i]]);
        }

        internal static LifeActivityHistoryState BeginAt(int offset) =>
            new LifeActivityHistoryState(offset, new Dictionary<string, int>(StringComparer.Ordinal));

        internal bool TryCopyCounts(int currentOffset, int slotCount, Func<string, bool> isKnownActivity,
            out Dictionary<string, int> validated)
        {
            validated = null;
            if (historySchemaVersion != 1 || counts == null || currentOffset < 0 || slotCount <= 0 ||
                historyKnownFromOffset < 0 || historyKnownFromOffset > currentOffset) return false;
            long expected = (long)(currentOffset - historyKnownFromOffset) * slotCount;
            if (skippedSlots < 0 || skippedSlots > expected) return false;
            long sum = skippedSlots;
            var copy = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (LifeActivityCountState entry in counts)
            {
                if (entry == null || !ValidId(entry.ActivityId) || entry.Count <= 0 ||
                    copy.ContainsKey(entry.ActivityId) || (isKnownActivity != null && !isKnownActivity(entry.ActivityId))) return false;
                sum += entry.Count;
                if (sum > expected) return false;
                copy.Add(entry.ActivityId, entry.Count);
            }
            if (sum != expected) return false;
            validated = copy;
            return true;
        }

        private static bool ValidId(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            for (int i = 0; i < value.Length; i++) if (char.IsWhiteSpace(value[i])) return false;
            return true;
        }
    }

    [Serializable]
    public sealed class LifeActivityCountState
    {
        [SerializeField] private string activityId;
        [SerializeField] private int count;
        public string ActivityId => activityId;
        public int Count => count;
        internal LifeActivityCountState(string id, int value) { activityId = id; count = value; }
    }
}
