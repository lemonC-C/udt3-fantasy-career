using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    public enum WorldCalendarKind { Core, Festival, Birthday, Seasonal, Return, Combat, Ending }

    /// <summary>Planning input only. A window is not an exact story execution day.</summary>
    public sealed class WorldCalendarWindow
    {
        public int Offset { get; }
        public int StoryBonus { get; }
        public WorldCalendarWindow(int offset, int storyBonus = 0) { Offset = offset; StoryBonus = storyBonus; }
    }

    public sealed class WorldCalendarRule
    {
        public string Id { get; }
        public string RepeatGroup { get; }
        public WorldCalendarKind Kind { get; }
        public int Order { get; }
        public bool Required { get; }
        public bool AllowFinalAftermath { get; }
        public IReadOnlyList<WorldCalendarWindow> Windows { get; }
        public IReadOnlyList<string> AfterEventIds { get; }
        public WorldCalendarRule(string id, WorldCalendarKind kind, int order,
            IEnumerable<WorldCalendarWindow> windows, string repeatGroup = "", bool required = true,
            IEnumerable<string> afterEventIds = null, bool allowFinalAftermath = false)
        {
            Id = id; Kind = kind; Order = order; RepeatGroup = repeatGroup ?? "";
            Required = required; AllowFinalAftermath = allowFinalAftermath;
            Windows = (windows ?? throw new ArgumentNullException(nameof(windows))).ToList().AsReadOnly();
            AfterEventIds = (afterEventIds ?? Array.Empty<string>()).ToList().AsReadOnly();
        }
    }

    /// <summary>Caller must explicitly supply festival half; this does not approve a content date.</summary>
    public sealed class WorldCalendarDefinition
    {
        public LifeCalendar Calendar { get; }
        public int FestivalHalf { get; }
        public bool ReserveFinalFebruary { get; }
        public string FinalCoreEventId { get; }
        public IReadOnlyList<WorldCalendarRule> Rules { get; }
        public WorldCalendarDefinition(LifeCalendar calendar, int festivalHalf,
            IEnumerable<WorldCalendarRule> rules, bool reserveFinalFebruary = true, string finalCoreEventId = "")
        {
            Calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            FestivalHalf = festivalHalf; ReserveFinalFebruary = reserveFinalFebruary;
            FinalCoreEventId = finalCoreEventId ?? "";
            Rules = (rules ?? throw new ArgumentNullException(nameof(rules))).ToList().AsReadOnly();
        }
    }

    [Serializable] public sealed class WorldCalendarReservation
    {
        public WorldCalendarKind kind;
        public int offset, month, day;
        public WorldCalendarReservation(WorldCalendarKind kind, int offset, int month, int day = 0)
        { this.kind = kind; this.offset = offset; this.month = month; this.day = day; }
    }
    [Serializable] public sealed class WorldCalendarPlacement
    {
        public string ruleId, occurrenceId, repeatGroup;
        public WorldCalendarKind kind;
        public int offset, selectedWeight;
        public bool birthdayWindowOverlap, finalAftermath;
    }
    [Serializable] public sealed class WorldCalendarUnplaced
    {
        public string ruleId, reason;
        public bool required;
    }
    /// <summary>Standalone snapshot. Not a RunState/Save23 field and never an event/reward receipt.</summary>
    [Serializable] public sealed class WorldCalendarSnapshot
    {
        public int schemaVersion = 1, seed, birthdayMonth, birthdayDay;
        public string runId, definitionFingerprint, frozenCoreFingerprint;
        public List<WorldCalendarReservation> reservations = new List<WorldCalendarReservation>();
        public List<WorldCalendarPlacement> placements = new List<WorldCalendarPlacement>();
        public List<WorldCalendarUnplaced> unplaced = new List<WorldCalendarUnplaced>();
        public List<string> conflicts = new List<string>();
        public bool RequiredWindowsPlaced => conflicts.Count == 0 && !unplaced.Any(x => x.required);
    }

    /// <summary>
    /// Pure extension of an already frozen Core calendar. No PlayerState, content registry,
    /// global Random, file writes, event playback, exact-day deferral or rewards are owned here.
    /// Locked v0.4 weights:100 / birthday-60 / previous-year same-kind month-30 / occupied month-40.
    /// </summary>
    public static class WorldCalendarPlanner
    {
        public const int BaseWeight = 100, BirthdayPenalty = 60, RepeatMonthPenalty = 30, MonthDensityPenalty = 40;

        public static WorldCalendarSnapshot Create(WorldCalendarDefinition definition,
            CalendarPlacementState frozenCores, string runId, int seed, int birthdayMonth, int birthdayDay)
        {
            ValidateInput(definition, frozenCores, runId, seed, birthdayMonth, birthdayDay);
            var calendar = definition.Calendar;
            var snapshot = new WorldCalendarSnapshot { runId = runId, seed = seed, birthdayMonth = birthdayMonth,
                birthdayDay = birthdayDay, definitionFingerprint = Fingerprint(definition),
                frozenCoreFingerprint = CoreFingerprint(frozenCores) };
            var occupied = new HashSet<int>(frozenCores.Placements.Select(x => x.HalfMonthOffset));
            var dates = frozenCores.Placements.ToDictionary(x => x.EventId, x => x.HalfMonthOffset, StringComparer.Ordinal);
            var density = new HashSet<int>(occupied.Select(x => MonthKey(calendar, x)));
            var festival = new HashSet<int>();
            var birthdays = new HashSet<int>();
            var endings = new HashSet<int>();
            for (int year = 1; year <= calendar.YearCount; year++)
            {
                int anchor = calendar.GetOffset(year, 4, definition.FestivalHalf);
                festival.Add(anchor); density.Add(MonthKey(calendar, anchor));
                snapshot.reservations.Add(new WorldCalendarReservation(WorldCalendarKind.Festival, anchor, 4));
                if (occupied.Contains(anchor)) snapshot.conflicts.Add("FESTIVAL_CORE_WINDOW:" + anchor);
                int birth = calendar.GetOffset(year, birthdayMonth, birthdayDay <= 15 ? 1 : 2);
                birthdays.Add(birth);
                snapshot.reservations.Add(new WorldCalendarReservation(WorldCalendarKind.Birthday, birth, birthdayMonth, birthdayDay));
            }
            if (definition.ReserveFinalFebruary)
                for (int half = 1; half <= 2; half++)
                {
                    int offset = calendar.GetOffset(calendar.YearCount, 2, half); endings.Add(offset);
                    snapshot.reservations.Add(new WorldCalendarReservation(WorldCalendarKind.Ending, offset, 2));
                    if (occupied.Contains(offset)) snapshot.conflicts.Add("ENDING_CORE_WINDOW:" + offset);
                }

            foreach (var rule in Sorted(definition.Rules))
            {
                int after = -1;
                string missing = rule.AfterEventIds.FirstOrDefault(id => !dates.ContainsKey(id));
                if (missing != null) { Unplaced(snapshot, rule, "MISSING_PRIOR_PLACEMENT:" + missing); continue; }
                foreach (string prior in rule.AfterEventIds) after = Math.Max(after, dates[prior]);
                var eligible = rule.Windows.Where(w => w.Offset > after && !occupied.Contains(w.Offset) &&
                    !festival.Contains(w.Offset) && (!endings.Contains(w.Offset) || rule.AllowFinalAftermath)).OrderBy(w => w.Offset).ToList();
                if (rule.Kind == WorldCalendarKind.Return || rule.Kind == WorldCalendarKind.Combat)
                {
                    // Optional events first try other windows; never move the birthday itself.
                    var other = eligible.Where(x => !birthdays.Contains(x.Offset)).ToList();
                    if (other.Count > 0) eligible = other;
                }
                var weighted = eligible.Select(w => new KeyValuePair<WorldCalendarWindow, int>(w,
                    Weight(w.StoryBonus, birthdays.Contains(w.Offset), Repeats(calendar, snapshot, rule, w.Offset),
                        density.Contains(MonthKey(calendar, w.Offset))))).Where(x => x.Value > 0).ToList();
                long total = weighted.Sum(x => (long)x.Value);
                if (total == 0) { Unplaced(snapshot, rule, "NO_ELIGIBLE_WINDOW"); continue; }
                long draw = StableDraw(seed, rule.Id) % total;
                foreach (var item in weighted)
                {
                    if (draw >= item.Value) { draw -= item.Value; continue; }
                    int offset = item.Key.Offset;
                    snapshot.placements.Add(new WorldCalendarPlacement { ruleId = rule.Id, kind = rule.Kind,
                        occurrenceId = "WorldCalendar1|" + runId + "|" + rule.Id, repeatGroup = rule.RepeatGroup,
                        offset = offset, selectedWeight = item.Value, birthdayWindowOverlap = birthdays.Contains(offset),
                        finalAftermath = endings.Contains(offset) });
                    occupied.Add(offset); dates.Add(rule.Id, offset); density.Add(MonthKey(calendar, offset)); break;
                }
            }
            return snapshot;
        }

        /// <summary>Reject altered/incompatible snapshots; validation never replaces or saves them.</summary>
        public static bool TryValidate(WorldCalendarSnapshot snapshot, WorldCalendarDefinition definition,
            CalendarPlacementState frozenCores, string runId, int seed, int birthdayMonth, int birthdayDay, out string reason)
        {
            reason = "WORLD_CALENDAR_SNAPSHOT_INVALID";
            try
            {
                ValidateInput(definition, frozenCores, runId, seed, birthdayMonth, birthdayDay);
                if (snapshot == null || snapshot.schemaVersion != 1 || snapshot.seed != seed || snapshot.runId != runId ||
                    snapshot.birthdayMonth != birthdayMonth || snapshot.birthdayDay != birthdayDay ||
                    snapshot.definitionFingerprint != Fingerprint(definition) || snapshot.frozenCoreFingerprint != CoreFingerprint(frozenCores)) return false;
                var expected = Create(definition, frozenCores, runId, seed, birthdayMonth, birthdayDay);
                if (JsonUtility.ToJson(snapshot) != JsonUtility.ToJson(expected)) return false;
                reason = ""; return true;
            }
            catch (Exception e) when (e is ArgumentException || e is InvalidOperationException || e is OverflowException) { return false; }
        }

        public static int Weight(int storyBonus, bool birthday, bool repeatsPreviousMonth, bool occupiedMonth) =>
            Math.Max(0, BaseWeight + storyBonus - (birthday ? BirthdayPenalty : 0) -
                (repeatsPreviousMonth ? RepeatMonthPenalty : 0) - (occupiedMonth ? MonthDensityPenalty : 0));

        static bool Repeats(LifeCalendar calendar, WorldCalendarSnapshot plan, WorldCalendarRule rule, int offset)
        {
            if (string.IsNullOrEmpty(rule.RepeatGroup)) return false;
            var date = calendar.GetDate(offset);
            return plan.placements.Any(p => p.kind == rule.Kind && p.repeatGroup == rule.RepeatGroup &&
                calendar.GetDate(p.offset).Year == date.Year - 1 && calendar.GetDate(p.offset).Month == date.Month);
        }
        static void Unplaced(WorldCalendarSnapshot plan, WorldCalendarRule rule, string reason) =>
            plan.unplaced.Add(new WorldCalendarUnplaced { ruleId = rule.Id, reason = reason, required = rule.Required });
        static IEnumerable<WorldCalendarRule> Sorted(IEnumerable<WorldCalendarRule> rules) =>
            rules.OrderBy(r => r.Kind).ThenBy(r => r.Order).ThenBy(r => r.Id, StringComparer.Ordinal);
        static int MonthKey(LifeCalendar calendar, int offset) { var d = calendar.GetDate(offset); return d.Year * 12 + d.Month; }
        static uint StableDraw(int seed, string id)
        {
            var bytes = HashBytes("WorldCalendar1|" + seed.ToString(CultureInfo.InvariantCulture) + "|" + id);
            return (uint)bytes[0] | (uint)bytes[1] << 8 | (uint)bytes[2] << 16 | (uint)bytes[3] << 24;
        }
        static byte[] HashBytes(string value) { using (var sha = SHA256.Create()) return sha.ComputeHash(Encoding.UTF8.GetBytes(value)); }
        static string Hash(string value) => Convert.ToBase64String(HashBytes(value));
        static string CoreFingerprint(CalendarPlacementState state) => Hash(state.RulesFingerprint + "|" + state.BirthdaySnapshot + "|" +
            string.Join(";", state.Placements.OrderBy(x => x.EventId, StringComparer.Ordinal).Select(x => x.EventId + ":" + x.WindowId + ":" + x.HalfMonthOffset)));
        static string Fingerprint(WorldCalendarDefinition d)
        {
            var b = new StringBuilder("WorldCalendar1|100|-60|-30|-40|");
            b.Append(d.Calendar.StartMonth).Append('|').Append(d.Calendar.YearCount).Append('|').Append(d.FestivalHalf).Append('|').Append(d.ReserveFinalFebruary).Append('|').Append(d.FinalCoreEventId);
            foreach (var r in Sorted(d.Rules))
            {
                b.Append('|').Append(r.Id).Append(':').Append(r.Kind).Append(':').Append(r.Order).Append(':').Append(r.RepeatGroup)
                    .Append(':').Append(r.Required).Append(':').Append(r.AllowFinalAftermath);
                foreach (var w in r.Windows.OrderBy(x => x.Offset)) b.Append(';').Append(w.Offset).Append(':').Append(w.StoryBonus);
                foreach (string prior in r.AfterEventIds.OrderBy(x => x, StringComparer.Ordinal)) b.Append('>').Append(prior);
            }
            return Hash(b.ToString());
        }
        static void ValidateInput(WorldCalendarDefinition d, CalendarPlacementState core, string runId, int seed, int month, int day)
        {
            if (d == null || d.Calendar.StartMonth != 3 || d.Calendar.YearCount != 5 || d.FestivalHalf < 1 || d.FestivalHalf > 2 ||
                !ValidId(runId) || (!string.IsNullOrEmpty(d.FinalCoreEventId) && !ValidId(d.FinalCoreEventId)) ||
                !d.Calendar.IsValidBirthday(month, day)) throw new ArgumentException("World calendar input is incomplete.");
            string birthday = month.ToString("00", CultureInfo.InvariantCulture) + "-" + day.ToString("00", CultureInfo.InvariantCulture);
            if (core == null || !core.IsValid(seed, birthday)) throw new ArgumentException("A matching frozen Core calendar is required.");
            var finalCore = core.Find(d.FinalCoreEventId);
            if (finalCore != null)
            {
                var finalDate = d.Calendar.GetDate(finalCore.HalfMonthOffset);
                if (finalDate.Year != 5 || (finalDate.Month != 12 && finalDate.Month != 1))
                    throw new ArgumentException("Final aftermath prerequisite must be a final-winter Core.");
            }
            var ids = new HashSet<string>(core.Placements.Select(x => x.EventId), StringComparer.Ordinal);
            foreach (var p in core.Placements) d.Calendar.GetDate(p.HalfMonthOffset);
            foreach (var r in d.Rules)
            {
                if (r == null || !ValidId(r.Id) || !ids.Add(r.Id) || (!string.IsNullOrEmpty(r.RepeatGroup) && !ValidId(r.RepeatGroup)) ||
                    (r.Kind != WorldCalendarKind.Seasonal && r.Kind != WorldCalendarKind.Return && r.Kind != WorldCalendarKind.Combat) ||
                    r.Windows.Count == 0 || r.AfterEventIds.Any(x => !ValidId(x) || x == r.Id) ||
                    r.AfterEventIds.Distinct(StringComparer.Ordinal).Count() != r.AfterEventIds.Count ||
                    r.AllowFinalAftermath && (r.Kind != WorldCalendarKind.Seasonal || !ValidId(d.FinalCoreEventId) || !r.AfterEventIds.Contains(d.FinalCoreEventId)))
                    throw new ArgumentException("Invalid or duplicate world placement rule.");
                var offsets = new HashSet<int>();
                foreach (var w in r.Windows)
                {
                    if (w == null || !offsets.Add(w.Offset) || (w.StoryBonus != 0 && (w.StoryBonus < 40 || w.StoryBonus > 80)))
                        throw new ArgumentException("Duplicate window or unsupported story weight.");
                    int year = d.Calendar.GetDate(w.Offset).Year;
                    if (r.Kind == WorldCalendarKind.Return && year < 2 || r.Kind == WorldCalendarKind.Combat && year < 3)
                        throw new ArgumentException("World Return/Combat is earlier than its approved year.");
                }
            }
        }
        static bool ValidId(string value) => !string.IsNullOrEmpty(value) && value.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':');
    }
}
