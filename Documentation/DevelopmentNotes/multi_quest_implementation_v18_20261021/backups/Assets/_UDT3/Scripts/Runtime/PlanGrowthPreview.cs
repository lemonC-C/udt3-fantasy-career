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

    public sealed class ActivityStatXpGrant
    {
        public string StatId { get; }
        public int Xp { get; }
        public ActivityStatXpGrant(string statId, int xp) { StatId = statId; Xp = xp; }
    }

    /// <summary>Content supplied by a caller; no activity IDs or save representation are defined here.</summary>
    public sealed class ActivityGrowthInput
    {
        public string ActivityId { get; }
        public string StatId { get; }
        public int PrimaryXp { get; }
        public IReadOnlyList<ActivityStatXpGrant> XpGrants { get; }
        public int TotalXp
        {
            get { int total = 0; foreach (var grant in XpGrants) total = checked(total + grant.Xp); return total; }
        }

        public ActivityGrowthInput(string activityId, string statId, int primaryXp)
        {
            ActivityId = activityId;
            StatId = statId;
            PrimaryXp = primaryXp;
            XpGrants = Array.AsReadOnly(string.IsNullOrEmpty(statId)
                ? Array.Empty<ActivityStatXpGrant>() : new[] { new ActivityStatXpGrant(statId, primaryXp) });
        }

        public ActivityGrowthInput(string activityId, IEnumerable<ActivityStatXpGrant> grants)
        {
            if (grants == null) throw new ArgumentNullException(nameof(grants));
            var copy = new List<ActivityStatXpGrant>();
            foreach (var grant in grants)
            {
                if (grant == null) throw new ArgumentException("Null activity XP grant.");
                copy.Add(new ActivityStatXpGrant(grant.StatId, grant.Xp));
            }
            ActivityId = activityId;
            StatId = copy.Count == 0 ? null : copy[0].StatId;
            PrimaryXp = copy.Count == 0 ? 0 : copy[0].Xp;
            XpGrants = Array.AsReadOnly(copy.ToArray());
        }

        public void Validate()
        {
            if (!PlanXpSettlement.ValidId(ActivityId) || PrimaryXp < 0 ||
                (string.IsNullOrEmpty(StatId) && PrimaryXp != 0))
                throw new InvalidOperationException("Invalid activity XP binding.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var grant in XpGrants)
                if (!PlanXpSettlement.ValidId(grant.StatId) || grant.Xp < 0 || !ids.Add(grant.StatId))
                    throw new InvalidOperationException("Invalid or duplicated activity XP grant.");
            _ = TotalXp;
        }
    }

    public sealed class ActivityStatGrowthStep
    {
        public string StatId { get; }
        public int AwardedXp { get; }
        public StatGrowthResult Before { get; }
        public StatGrowthResult After { get; }
        internal ActivityStatGrowthStep(ActivityStatXpGrant grant, StatGrowthResult before, StatGrowthResult after)
        { StatId = grant.StatId; AwardedXp = grant.Xp; Before = before; After = after; }
    }

    public sealed class ActivityGrowthStep
    {
        public int SlotIndex { get; }
        public string ActivityId { get; }
        public string StatId { get; }
        public int AwardedXp { get; }
        public StatGrowthResult Before { get; }
        public StatGrowthResult After { get; }
        public ActivityGrowthInput Input { get; }
        public IReadOnlyList<ActivityStatGrowthStep> StatSteps { get; }
        public int TotalAwardedXp => Input.TotalXp;

        internal ActivityGrowthStep(int slotIndex, ActivityGrowthInput input,
            List<ActivityStatGrowthStep> changes, ProgressionProfile profile = null)
        {
            SlotIndex = slotIndex;
            ActivityId = input.ActivityId;
            StatId = input.StatId;
            AwardedXp = input.PrimaryXp;
            Input = input;
            StatSteps = Array.AsReadOnly(changes.ToArray());
            Before = changes.Count == 0 ? StatGrowthCalculator.Evaluate(0, profile) : changes[0].Before;
            After = changes.Count == 0 ? StatGrowthCalculator.Evaluate(0, profile) : changes[0].After;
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
            Func<string, ActivityGrowthInput> resolve, Func<string, StatGrowthProgress> getProgress,
            ProgressionProfile profile = null)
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
                input.Validate();
                var changes = new List<ActivityStatGrowthStep>();
                foreach (var grant in input.XpGrants)
                {
                    if (!totals.TryGetValue(grant.StatId, out long beforeXp))
                    {
                        StatGrowthProgress current = getProgress(grant.StatId);
                        StatGrowthResult baseline = StatGrowthCalculator.EvaluateFromProgress(current.Value, current.ProgressXp, 0, profile);
                        beforeXp = baseline.TotalXp;
                        initial.Add(grant.StatId, baseline);
                        order.Add(grant.StatId);
                    }
                    long afterXp = checked(beforeXp + grant.Xp);
                    totalXp = checked(totalXp + grant.Xp);
                    totals[grant.StatId] = afterXp;
                    changes.Add(new ActivityStatGrowthStep(grant,
                        StatGrowthCalculator.Evaluate(beforeXp, profile), StatGrowthCalculator.Evaluate(afterXp, profile)));
                }
                steps.Add(new ActivityGrowthStep(i, input, changes, profile));
            }
            var stats = new List<StatGrowthPreview>();
            foreach (string statId in order)
                stats.Add(new StatGrowthPreview(statId, initial[statId], StatGrowthCalculator.Evaluate(totals[statId], profile)));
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
