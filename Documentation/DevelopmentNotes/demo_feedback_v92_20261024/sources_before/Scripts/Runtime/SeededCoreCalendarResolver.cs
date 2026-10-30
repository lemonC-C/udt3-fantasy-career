using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    // Current slice: fixed reservations first, then explicitly authored weighted Core candidates.
    // No content-specific IDs, dialogue, completion effects, or Unity/global random state.
    public static class SeededCoreCalendarResolver
    {
        public static CalendarPlacementState Create(LifeCoreScheduleDefinition definition, LifeCalendar calendar, RunState state)
        {
            if (state == null || state.CalendarPlacements != null || state.HalfMonthIndex != 0 || state.LifeProgress != null)
                throw new InvalidOperationException("Only a fresh run may capture calendar placements.");
            definition.Validate(calendar);
            ParseBirthday(calendar, state.PlayerState.Birthday, out int birthdayMonth, out int birthdayHalf);
            var placements = new List<CalendarPlacement>();
            var reserved = new HashSet<int>();
            foreach (var entry in definition.Entries)
                if (!entry.IsSeeded)
                {
                    int offset = calendar.GetOffset(entry.Year, entry.Month, entry.Half);
                    reserved.Add(offset);
                    placements.Add(new CalendarPlacement(entry.CoreEvent.EventId.Value, entry.WindowId, offset));
                }
            foreach (var entry in definition.Entries)
            {
                if (!entry.IsSeeded) continue;
                var candidates = new List<LifeCoreCandidateDate>(entry.CandidateDates);
                candidates.Sort((a, b) => calendar.GetOffset(a.Year, a.Month, a.Half).CompareTo(calendar.GetOffset(b.Year, b.Month, b.Half)));
                int total = 0;
                foreach (var date in candidates)
                    if (!reserved.Contains(calendar.GetOffset(date.Year, date.Month, date.Half)))
                        total = checked(total + CandidateWeight(entry, date, definition, placements, calendar, birthdayMonth, birthdayHalf));
                if (total == 0) throw new InvalidOperationException("No eligible Core candidate remains.");
                uint draw = StableDraw(state.RunSeed, entry.WindowId);
                int choice = (int)(draw % (uint)total);
                foreach (var date in candidates)
                {
                    int offset = calendar.GetOffset(date.Year, date.Month, date.Half);
                    if (reserved.Contains(offset)) continue;
                    int weight = CandidateWeight(entry, date, definition, placements, calendar, birthdayMonth, birthdayHalf);
                    if (choice >= weight) { choice -= weight; continue; }
                    placements.Add(new CalendarPlacement(entry.CoreEvent.EventId.Value, entry.WindowId, offset));
                    reserved.Add(offset); break;
                }
            }
            var result = new CalendarPlacementState(state.RunSeed, Fingerprint(definition, calendar), state.PlayerState.Birthday, placements);
            Validate(definition, calendar, state, result);
            return result;
        }

        public static void Validate(LifeCoreScheduleDefinition definition, LifeCalendar calendar, RunState state, CalendarPlacementState placements = null)
        {
            definition.Validate(calendar);
            placements = placements ?? state?.CalendarPlacements;
            if (state == null || placements == null || !placements.IsValid(state.RunSeed, state.PlayerState?.Birthday) ||
                placements.RulesFingerprint != Fingerprint(definition, calendar) || placements.Placements.Count != definition.Entries.Count)
                throw new InvalidOperationException("Saved calendar placement is missing or incompatible. It must not be rerolled.");
            ParseBirthday(calendar, state.PlayerState.Birthday, out _, out _);
            foreach (var entry in definition.Entries)
            {
                var saved = placements.Find(entry.CoreEvent.EventId.Value);
                if (saved == null || saved.WindowId != entry.WindowId)
                    throw new InvalidOperationException("Saved event/window identity does not match its schedule.");
                calendar.GetDate(saved.HalfMonthOffset);
                bool allowed = !entry.IsSeeded && saved.HalfMonthOffset == calendar.GetOffset(entry.Year, entry.Month, entry.Half);
                if (entry.IsSeeded)
                    foreach (var candidate in entry.CandidateDates)
                        if (saved.HalfMonthOffset == calendar.GetOffset(candidate.Year, candidate.Month, candidate.Half)) allowed = true;
                if (!allowed) throw new InvalidOperationException("Saved placement is outside its allowed window.");
                if (entry.RequiredEventIds != null)
                    foreach (var prerequisite in entry.RequiredEventIds)
                    {
                        var earlier = placements.Find(prerequisite.Value);
                        if (earlier != null && earlier.HalfMonthOffset >= saved.HalfMonthOffset)
                            throw new InvalidOperationException("A scheduled prerequisite is not earlier than its event.");
                    }
            }
        }

        public static int Weight(LifeCoreCandidateDate date, int birthdayMonth, int birthdayHalf) =>
            Math.Max(0, date.Weight - (date.Month == birthdayMonth && date.Half == birthdayHalf ? 60 : 0));

        public static int CandidateWeight(LifeCoreScheduleEntry entry, LifeCoreCandidateDate date,
            LifeCoreScheduleDefinition definition, IReadOnlyList<CalendarPlacement> placed,
            LifeCalendar calendar, int birthdayMonth, int birthdayHalf)
        {
            int weight = Weight(date, birthdayMonth, birthdayHalf);
            if (string.IsNullOrEmpty(entry.RepeatGroupId)) return weight;
            foreach (var previous in definition.Entries)
            {
                if (previous.Year != date.Year - 1 || previous.RepeatGroupId != entry.RepeatGroupId) continue;
                foreach (var placement in placed)
                    if (placement.EventId == previous.CoreEvent.EventId.Value &&
                        calendar.GetDate(placement.HalfMonthOffset).Month == date.Month)
                        return Math.Max(0, weight - 30);
            }
            return weight;
        }

        private static void ParseBirthday(LifeCalendar calendar, string value, out int month, out int half)
        {
            month = half = 0;
            if (string.IsNullOrEmpty(value)) return; // Existing test profile has no selected birthday.
            string[] parts = value.Split('-');
            if (parts.Length != 2 || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out month) ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int day) || !calendar.IsValidBirthday(month, day))
                throw new InvalidOperationException("Saved birthday must be a valid recurring MM-DD date.");
            half = day <= 15 ? 1 : 2;
        }
        private static uint StableDraw(int seed, string window)
        {
            using (var hash = SHA256.Create())
            {
                byte[] bytes = hash.ComputeHash(Encoding.UTF8.GetBytes("CorePlacement1|" + seed.ToString(CultureInfo.InvariantCulture) + "|" + window));
                return (uint)bytes[0] | (uint)bytes[1] << 8 | (uint)bytes[2] << 16 | (uint)bytes[3] << 24;
            }
        }
        private static string Fingerprint(LifeCoreScheduleDefinition definition, LifeCalendar calendar)
        {
            var text = new StringBuilder("CorePlacement1|birthday=-60|");
            text.Append(calendar.StartMonth).Append('|').Append(calendar.YearCount).Append('|').Append(calendar.ActivitiesPerHalfMonth)
                .Append('|').Append(calendar.StartCalendarYear).Append('|').Append((int)calendar.FirstYearJanuaryFirstDayOfWeek);
            foreach (var entry in definition.Entries)
            {
                text.Append('|').Append(entry.CoreEvent.EventId.Value).Append('|').Append(entry.WindowId);
                if (!string.IsNullOrEmpty(entry.RepeatGroupId)) text.Append("|repeat30:").Append(entry.RepeatGroupId);
                if (!entry.IsSeeded) text.Append('|').Append(calendar.GetOffset(entry.Year, entry.Month, entry.Half));
                else foreach (var date in entry.CandidateDates)
                    text.Append('|').Append(calendar.GetOffset(date.Year, date.Month, date.Half)).Append(':').Append(date.Weight);
                foreach (var flag in entry.RequiredFlagIds) text.Append("|flag:").Append(flag.Value);
                if (entry.RequiredEventIds != null) foreach (var id in entry.RequiredEventIds) text.Append("|event:").Append(id.Value);
            }
            using (var hash = SHA256.Create()) return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
        }
    }
}
