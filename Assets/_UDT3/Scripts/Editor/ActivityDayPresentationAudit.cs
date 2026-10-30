#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Presentation-only dates and XP evidence; no player or disk mutations.</summary>
    public static class ActivityDayPresentationAudit
    {
        [MenuItem("UDT3/Debug/Life/Run Activity Day Presentation Audit")]
        public static void Execute()
        {
            try
            {
                AuditCalendarPartition();
                AuditKnownDateRanges();
                AuditFrames();
                AuditXpConservation();
                AuditCurrentAndLegacyReceipts();
                AuditInvalidInputs();
                Debug.Log("[UDT3] ACTIVITY DAY PRESENTATION AUDIT PASS" +
                    " | CalendarDays:365 | CalendarRanges:96 | ExistingCalendarParity:PASS" +
                    " | DayFrames:PASS | PerStatXpMonotonic:PASS | ExactFinalRemainders:PASS" +
                    " | CurrentLegacyCapEndpoints:PASS | InvalidInputs:REJECTED" +
                    " | PlayerStateWrites:NONE | DiskWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] ACTIVITY DAY PRESENTATION AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        private static void AuditCalendarPartition()
        {
            int[] monthLengths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            int daysSeen = 0;
            foreach (int length in monthLengths)
            {
                var seen = new HashSet<int>();
                for (int half = 1; half <= 2; half++)
                for (int slot = 0; slot < 4; slot++)
                {
                    var range = ActivityDayPresentation.GetRange(length, half, slot);
                    Require(range.DayCount == 3 || range.DayCount == 4, "Unexpected activity length.");
                    for (int number = 1; number <= range.DayCount; number++)
                    {
                        int day = range.CalendarDay(number);
                        Require(day >= 1 && day <= length && (day <= 15 ? 1 : 2) == half,
                            "Range escaped its half month.");
                        Require(seen.Add(day), "Calendar day assigned twice.");
                        Require(HalfMonthPlanPlayTest.CalendarSlotForDay(day, length) == slot,
                            "Presentation date disagrees with the existing schedule UI.");
                    }
                }
                Require(seen.Count == length, "An activity date was omitted.");
                daysSeen += seen.Count;
            }
            Require(daysSeen == 365, "Common-year date coverage changed.");
        }

        private static void AuditKnownDateRanges()
        {
            ExpectRange(31, 1, 0, 1, 4);
            ExpectRange(31, 1, 3, 13, 15);
            ExpectRange(31, 2, 3, 28, 31);
            ExpectRange(30, 2, 3, 28, 30);
            ExpectRange(28, 2, 0, 16, 19);
            ExpectRange(28, 2, 1, 20, 22);
            ExpectRange(28, 2, 2, 23, 25);
            ExpectRange(28, 2, 3, 26, 28);
        }

        private static void AuditFrames()
        {
            foreach (int count in new[] { 3, 4 })
            {
                var start = ActivityDayPresentation.FrameAt(-1, 1.1, count);
                Require(start.DayNumber == 1 && start.CompletedDays == 0 && start.Progress == 0 &&
                    start.ElapsedDays == 0 && !start.IsComplete, "Initial frame mismatch.");
                var firstBoundary = ActivityDayPresentation.FrameAt(1.1, 1.1, count);
                Require(firstBoundary.DayNumber == 2 && firstBoundary.CompletedDays == 1 &&
                    firstBoundary.ElapsedDays == 1, "Day boundary mismatch.");
                var beforeEnd = ActivityDayPresentation.FrameAt(count * 1.1 - .0001, 1.1, count);
                Require(beforeEnd.DayNumber == count && !beforeEnd.IsComplete && beforeEnd.Progress < 1,
                    "Last day finished too early.");
                var end = ActivityDayPresentation.FrameAt(count * 1.1, 1.1, count);
                var later = ActivityDayPresentation.FrameAt(count * 1.1 + 1000, 1.1, count);
                Require(end.DayNumber == count && end.CompletedDays == count && end.Progress == 1 &&
                    end.ElapsedDays == count && end.DayProgress == 1 && end.IsComplete && later.Progress == 1,
                    "Final frame mismatch.");
            }
        }

        private static void AuditXpConservation()
        {
            foreach (int days in new[] { 3, 4 })
            foreach (int total in new[] { 0, 1, 2, 4, 6, 8, 10, 14, 16, 20, 28, 40, int.MaxValue })
            {
                int prior = 0, deltas = 0;
                for (int day = 0; day <= days; day++)
                {
                    int shown = ActivityDayPresentation.CumulativeXp(total, day, days);
                    Require(shown >= prior && shown <= total, "Integer XP is not monotonic.");
                    deltas = checked(deltas + (shown - prior));
                    prior = shown;
                }
                Require(prior == total && deltas == total, "Final daily XP loses a remainder.");
                prior = 0;
                for (int step = 0; step <= 1000; step++)
                {
                    int shown = ActivityDayPresentation.CumulativeXp(total, days * step / 1000.0, days);
                    Require(shown >= prior && shown <= total, "Smooth XP is not monotonic.");
                    prior = shown;
                }
                Require(prior == total, "Smooth XP final endpoint differs.");
                Require(ActivityDayPresentation.CumulativeXp(total, -1.0, days) == 0 &&
                    ActivityDayPresentation.CumulativeXp(total, days + 1.0, days) == total,
                    "Visual time clamping failed.");
            }
            // Production current vectors, their legacy equivalents, and zero-XP activities.
            foreach (int[] vector in new[] { new[] { 8, 4, 4 }, new[] { 10, 4 },
                new[] { 28, 6, 6 }, new[] { 4, 2, 2 }, new[] { 10 }, new[] { 20 }, Array.Empty<int>() })
            foreach (int days in new[] { 3, 4 })
            {
                int total = 0;
                foreach (int value in vector) total += value;
                int before = 0;
                for (int step = 0; step <= 100; step++)
                {
                    int displayedTotal = 0;
                    foreach (int value in vector)
                        displayedTotal += ActivityDayPresentation.CumulativeXp(value, days * step / 100.0, days);
                    Require(displayedTotal >= before && displayedTotal <= total,
                        "Visible per-stat sum is inconsistent.");
                    before = displayedTotal;
                }
                Require(before == total, "Multi-stat XP endpoint failed.");
            }
        }

        private static void AuditCurrentAndLegacyReceipts()
        {
            var player = PlayerState.CreateDebugInitialState();
            string beforePlayer = JsonUtility.ToJson(player);
            foreach (var profile in new[] { ProgressionProfiles.Legacy, ProgressionProfiles.Current })
            foreach (var source in new[] { new[] { 10, 0, 28 }, new[] { 28, 1, 40 },
                new[] { 99, 0, 40 }, new[] { 100, 0, 8 } })
            {
                Require(StatXpRules.TryCalculate("@audit/day-only", source[0], source[1], source[2],
                    StatXpOverflowPolicy.Discard, out var final, out _, profile), "Fixture projection rejected.");
                foreach (int days in new[] { 3, 4 })
                {
                    int previousValue = source[0];
                    for (int step = 0; step <= 100; step++)
                    {
                        int shownXp = ActivityDayPresentation.CumulativeXp(final.AwardedXp, days * step / 100.0, days);
                        var shown = StatGrowthCalculator.EvaluateFromProgress(final.BeforeValue, final.BeforeXp, shownXp, profile);
                        Require(shown.Value >= previousValue && shown.Value <= final.AfterValue,
                            "Shown stat value exceeds the recorded receipt.");
                        previousValue = shown.Value;
                        if (step == 100)
                            Require(shown.Value == final.AfterValue && shown.XpIntoCurrentValue == final.AfterXp &&
                                shown.XpBeyondCap == final.DiscardedXp, "Receipt/profile/cap endpoint mismatch.");
                    }
                }
            }
            Require(beforePlayer == JsonUtility.ToJson(player), "Presentation arithmetic mutated player state.");
        }

        private static void AuditInvalidInputs()
        {
            Reject(() => ActivityDayPresentation.GetRange(27, 1, 0));
            Reject(() => ActivityDayPresentation.GetRange(32, 1, 0));
            Reject(() => ActivityDayPresentation.GetRange(31, 0, 0));
            Reject(() => ActivityDayPresentation.GetRange(31, 3, 0));
            Reject(() => ActivityDayPresentation.GetRange(31, 1, -1));
            Reject(() => ActivityDayPresentation.GetRange(31, 1, 4));
            Reject(() => ActivityDayPresentation.GetRange(31, 1, 0).CalendarDay(0));
            Reject(() => ActivityDayPresentation.GetRange(31, 1, 0).CalendarDay(5));
            Reject(() => ActivityDayPresentation.FrameAt(0, 0, 4));
            Reject(() => ActivityDayPresentation.FrameAt(0, -1, 4));
            Reject(() => ActivityDayPresentation.FrameAt(double.NaN, 1, 4));
            Reject(() => ActivityDayPresentation.FrameAt(double.PositiveInfinity, 1, 4));
            Reject(() => ActivityDayPresentation.FrameAt(0, double.NaN, 4));
            Reject(() => ActivityDayPresentation.FrameAt(0, double.MaxValue, 4));
            Reject(() => ActivityDayPresentation.FrameAt(0, 1, 0));
            Reject(() => ActivityDayPresentation.CumulativeXp(-1, 0, 4));
            Reject(() => ActivityDayPresentation.CumulativeXp(8, -1, 4));
            Reject(() => ActivityDayPresentation.CumulativeXp(8, 5, 4));
            Reject(() => ActivityDayPresentation.CumulativeXp(8, 0, 0));
            Reject(() => ActivityDayPresentation.CumulativeXp(8, double.NaN, 4));
        }

        private static void ExpectRange(int monthDays, int half, int slot, int first, int last)
        {
            var range = ActivityDayPresentation.GetRange(monthDays, half, slot);
            Require(range.StartDay == first && range.EndDay == last && range.DayCount == last - first + 1,
                "Date range fixture failed.");
        }

        private static void Reject(Action action)
        {
            try { action(); }
            catch (ArgumentOutOfRangeException) { return; }
            throw new InvalidOperationException("Invalid input accepted.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
