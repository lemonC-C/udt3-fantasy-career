using System;
using System.Collections.Generic;

namespace UDT3.Runtime
{
    public readonly struct StatGrowthProgress
    {
        public int Value { get; }
        public int ProgressXp { get; }
        public StatGrowthProgress(int value, int progressXp) { Value = value; ProgressXp = progressXp; }
    }

    /// <summary>Content supplied by a caller; no activity IDs or save representation are defined here.</summary>
    public sealed class ActivityGrowthInput
    {
        public string ActivityId { get; }
        public string StatId { get; }
        public int PrimaryXp { get; }

        public ActivityGrowthInput(string activityId, string statId, int primaryXp)
        {
            ActivityId = activityId;
            StatId = statId;
            PrimaryXp = primaryXp;
        }
    }

    public sealed class ActivityGrowthStep
    {
        public int SlotIndex { get; }
        public string ActivityId { get; }
        public string StatId { get; }
        public int AwardedXp { get; }
        public StatGrowthResult Before { get; }
        public StatGrowthResult After { get; }

        internal ActivityGrowthStep(int slotIndex, ActivityGrowthInput input,
            StatGrowthResult before, StatGrowthResult after)
        {
            SlotIndex = slotIndex;
            ActivityId = input.ActivityId;
            StatId = input.StatId;
            AwardedXp = input.PrimaryXp;
            Before = before;
            After = after;
        }
    }

    public sealed class StatGrowthPreview
    {
        public string StatId { get; }
        public StatGrowthResult Before { get; }
        public StatGrowthResult Growth { get; }
        public long AwardedXp => Growth.TotalXp - Before.TotalXp;
        internal StatGrowthPreview(string statId, StatGrowthResult before, StatGrowthResult growth)
        {
            StatId = statId;
            Before = before;
            Growth = growth;
        }
    }

    /// <summary>Read-only projection. It does not execute or commit a plan.</summary>
    public sealed class PlanGrowthPreview
    {
        public IReadOnlyList<ActivityGrowthStep> Steps { get; }
        public IReadOnlyList<StatGrowthPreview> Stats { get; }
        public long TotalXp { get; }

        internal PlanGrowthPreview(List<ActivityGrowthStep> steps, List<StatGrowthPreview> stats, long totalXp)
        {
            Steps = Array.AsReadOnly(steps.ToArray());
            Stats = Array.AsReadOnly(stats.ToArray());
            TotalXp = totalXp;
        }
    }

    public static class PlanGrowthPreviewCalculator
    {
        public static PlanGrowthPreview Evaluate(IReadOnlyList<string> activityIds,
            Func<string, ActivityGrowthInput> resolve)
        {
            return Evaluate(activityIds, resolve, _ => new StatGrowthProgress(StatGrowthCalculator.StartingValue, 0));
        }

        public static PlanGrowthPreview Evaluate(IReadOnlyList<string> activityIds,
            Func<string, ActivityGrowthInput> resolve, Func<string, StatGrowthProgress> getProgress)
        {
            if (activityIds == null) throw new ArgumentNullException(nameof(activityIds));
            if (resolve == null) throw new ArgumentNullException(nameof(resolve));
            if (getProgress == null) throw new ArgumentNullException(nameof(getProgress));
            if (activityIds.Count == 0) throw new ArgumentException("A plan must contain activities.", nameof(activityIds));
            var totals = new Dictionary<string, long>(StringComparer.Ordinal);
            var initial = new Dictionary<string, StatGrowthResult>(StringComparer.Ordinal);
            var order = new List<string>();
            var steps = new List<ActivityGrowthStep>();
            long totalXp = 0;
            for (int i = 0; i < activityIds.Count; i++)
            {
                string id = activityIds[i];
                if (!ValidId(id)) throw new ArgumentException("A plan contains an invalid activity ID.", nameof(activityIds));
                ActivityGrowthInput input = resolve(id);
                if (input == null || !string.Equals(input.ActivityId, id, StringComparison.Ordinal))
                    throw new InvalidOperationException("Activity growth content could not be resolved exactly.");
                if (input.PrimaryXp < 0 ||
                    (!string.IsNullOrEmpty(input.StatId) && !ValidId(input.StatId)) ||
                    (string.IsNullOrEmpty(input.StatId) && input.PrimaryXp != 0))
                    throw new InvalidOperationException("Activity growth content has an invalid XP/stat binding.");

                // Empty StatId + zero XP is a valid no-growth activity, not a completed recovery action.
                if (string.IsNullOrEmpty(input.StatId))
                {
                    steps.Add(new ActivityGrowthStep(i, input,
                        StatGrowthCalculator.Evaluate(0), StatGrowthCalculator.Evaluate(0)));
                    continue;
                }
                if (!totals.TryGetValue(input.StatId, out long beforeXp))
                {
                    StatGrowthProgress current = getProgress(input.StatId);
                    StatGrowthResult baseline = StatGrowthCalculator.EvaluateFromProgress(current.Value, current.ProgressXp, 0);
                    beforeXp = baseline.TotalXp;
                    initial.Add(input.StatId, baseline);
                    order.Add(input.StatId);
                }
                long afterXp = checked(beforeXp + input.PrimaryXp);
                totalXp = checked(totalXp + input.PrimaryXp);
                totals[input.StatId] = afterXp;
                steps.Add(new ActivityGrowthStep(i, input,
                    StatGrowthCalculator.Evaluate(beforeXp), StatGrowthCalculator.Evaluate(afterXp)));
            }
            var stats = new List<StatGrowthPreview>();
            foreach (string statId in order)
                stats.Add(new StatGrowthPreview(statId, initial[statId], StatGrowthCalculator.Evaluate(totals[statId])));
            return new PlanGrowthPreview(steps, stats, totalXp);
        }

        private static bool ValidId(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;
            for (int i = 0; i < id.Length; i++) if (char.IsWhiteSpace(id[i])) return false;
            return true;
        }
    }
}
