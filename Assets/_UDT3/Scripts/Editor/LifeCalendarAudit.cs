#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Read-only calendar contract audit. Also callable with -executeMethod
    /// UDT3.EditorTools.LifeCalendarAudit.Execute. Does not read or write saves.
    /// </summary>
    public static class LifeCalendarAudit
    {
        private const string DefinitionPath =
            "Assets/_UDT3/Data/System/LifeCalendar.asset";

        [MenuItem("UDT3/Debug/Life/Run Calendar Foundation Audit")]
        public static void Execute()
        {
            try
            {
                LifeCalendarDefinition definition =
                    AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>(DefinitionPath);
                Require(definition != null, "Calendar definition asset is missing");

                LifeCalendar calendar = definition.CreateCalendar();
                Require(calendar.StartMonth == 3 && calendar.YearCount == 5 &&
                    calendar.ActivitiesPerHalfMonth == 4, "Production configuration must be 3 / 5 / 4");
                Require(calendar.HalfMonthsPerYear == 24 && calendar.TotalHalfMonths == 120 &&
                    calendar.TotalActivitySlots == 480, "Production calendar totals");
                Require(calendar.StartCalendarYear == 1225 &&
                    calendar.FirstYearJanuaryFirstDayOfWeek == DayOfWeek.Sunday,
                    "Owner calendar anchor must be 1225-01-01 Sunday");

                AuditEveryDateAndSlot(calendar);
                AuditMarchYearBoundaries(calendar);
                AuditCalendarYearsAndWeekdays(calendar);
                AuditEndBoundary(calendar);
                AuditInvalidInputs(calendar);
                AuditAlternateConfigurations();

                Debug.Log("[UDT3] LIFE CALENDAR AUDIT PASS | HalfMonths:120 | ActivitySlots:480" +
                    " | RoundTrip:120/120 | MarchYearBoundaries:PASS | LastOffset:119" +
                    " | EndDoesNotAdvance:PASS | InvalidInput:REJECTED" +
                    " | AlternateConfigurations:2/2 | CalendarSpan:1225-03_to_1230-02" +
                    " | DaysPerYear:365 | AnnualWeekdayShift:+1 | LeapDay:REJECTED" +
                    " | Anchor:1225-01-01_Sunday | SavedOffsets:UNCHANGED");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] LIFE CALENDAR AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        private static void AuditEveryDateAndSlot(LifeCalendar calendar)
        {
            bool[] seenSlots = new bool[calendar.TotalActivitySlots + 1];
            int[] monthOccurrences = new int[calendar.YearCount * 12];
            int previousLastSlot = 0;

            for (int offset = 0; offset < calendar.TotalHalfMonths; offset++)
            {
                var date = calendar.GetDate(offset);
                Require(date.HalfMonthOffset == offset, "Date offset mismatch at " + offset);
                Require(date.Year >= 1 && date.Year <= calendar.YearCount &&
                    date.Month >= 1 && date.Month <= 12 &&
                    (date.Half == 1 || date.Half == 2), "Date range at " + offset);
                Require(calendar.GetOffset(date.Year, date.Month, date.Half) == offset,
                    "Date/offset round trip at " + offset);
                Require(date.FirstActivitySlotNumber == previousLastSlot + 1 &&
                    date.LastActivitySlotNumber - date.FirstActivitySlotNumber + 1 ==
                        calendar.ActivitiesPerHalfMonth, "Contiguous activity slots at " + offset);
                Require(date.FirstActivitySlotNumber >= 1 &&
                    date.LastActivitySlotNumber <= calendar.TotalActivitySlots,
                    "Activity slot range at " + offset);

                for (int slot = date.FirstActivitySlotNumber; slot <= date.LastActivitySlotNumber; slot++)
                {
                    Require(!seenSlots[slot], "Duplicate activity slot " + slot);
                    seenSlots[slot] = true;
                }

                monthOccurrences[(date.Year - 1) * 12 + date.Month - 1]++;
                previousLastSlot = date.LastActivitySlotNumber;

                if (offset < calendar.TotalHalfMonths - 1)
                {
                    Require(calendar.TryGetNextOffset(offset, out int next) && next == offset + 1,
                        "Next half-month at " + offset);
                }
            }

            for (int slot = 1; slot <= calendar.TotalActivitySlots; slot++)
                Require(seenSlots[slot], "Missing activity slot " + slot);
            for (int month = 0; month < monthOccurrences.Length; month++)
                Require(monthOccurrences[month] == 2, "Each month must have two halves: " + month);
            Require(previousLastSlot == calendar.TotalActivitySlots, "Final activity slot mismatch");
        }

        private static void AuditMarchYearBoundaries(LifeCalendar calendar)
        {
            // Independent landmarks distinguish game-year boundaries from January 1.
            ExpectDate(calendar, 0, 1, 3, 1, 1, 4);
            ExpectDate(calendar, 1, 1, 3, 2, 5, 8);
            ExpectDate(calendar, 18, 1, 12, 1, 73, 76);
            ExpectDate(calendar, 19, 1, 12, 2, 77, 80);
            ExpectDate(calendar, 20, 1, 1, 1, 81, 84);
            ExpectDate(calendar, 21, 1, 1, 2, 85, 88);
            ExpectDate(calendar, 22, 1, 2, 1, 89, 92);
            ExpectDate(calendar, 23, 1, 2, 2, 93, 96);
            ExpectDate(calendar, 24, 2, 3, 1, 97, 100);
            ExpectDate(calendar, 47, 2, 2, 2, 189, 192);
            ExpectDate(calendar, 48, 3, 3, 1, 193, 196);
            ExpectDate(calendar, 71, 3, 2, 2, 285, 288);
            ExpectDate(calendar, 72, 4, 3, 1, 289, 292);
            ExpectDate(calendar, 95, 4, 2, 2, 381, 384);
            ExpectDate(calendar, 96, 5, 3, 1, 385, 388);
            ExpectDate(calendar, 119, 5, 2, 2, 477, 480);
        }

        private static void AuditEndBoundary(LifeCalendar calendar)
        {
            int lastOffset = calendar.TotalHalfMonths - 1;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                Require(!calendar.TryGetNextOffset(lastOffset, out int next) && next == lastOffset,
                    "End must return false and retain the last offset");
            }
        }

        private static void AuditCalendarYearsAndWeekdays(LifeCalendar calendar)
        {
            Require(calendar.DaysPerYear == 365, "Every calendar year has 365 days");
            Require(calendar.GetDate(0).CalendarYear == 1225 && calendar.GetDate(19).CalendarYear == 1225 &&
                calendar.GetDate(20).CalendarYear == 1226 && calendar.GetDate(20).Year == 1 &&
                calendar.GetDate(24).CalendarYear == 1226 && calendar.GetDate(24).Year == 2 &&
                calendar.GetDate(119).CalendarYear == 1230 && calendar.GetDate(119).Year == 5,
                "Calendar January rollover must not change the March-based Core year");

            int[] expectedLengths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            DayOfWeek[] firstDays1225 =
            {
                DayOfWeek.Sunday, DayOfWeek.Wednesday, DayOfWeek.Wednesday, DayOfWeek.Saturday,
                DayOfWeek.Monday, DayOfWeek.Thursday, DayOfWeek.Saturday, DayOfWeek.Tuesday,
                DayOfWeek.Friday, DayOfWeek.Sunday, DayOfWeek.Wednesday, DayOfWeek.Friday
            };
            DayOfWeek nextExpected = DayOfWeek.Sunday;
            for (int year = 1225; year <= 1230; year++)
            {
                int yearDays = 0;
                for (int month = 1; month <= 12; month++)
                {
                    Require(calendar.DaysInMonth(month) == expectedLengths[month - 1], "Common-year month length");
                    if (year == 1225)
                        Require(calendar.GetDayOfWeek(year, month, 1) == firstDays1225[month - 1],
                            "Independent first-day landmark for month " + month);
                    for (int day = 1; day <= expectedLengths[month - 1]; day++)
                    {
                        DayOfWeek actual = calendar.GetDayOfWeek(year, month, day);
                        Require(actual == nextExpected, "Continuous day/month/year weekday sequence");
                        Require(calendar.IsValidBirthday(month, day), "Valid recurring birthday rejected");
                        Require(calendar.GetDayOfWeek(year + 1, month, day) == (DayOfWeek)(((int)actual + 1) % 7),
                            "Same month/day must advance by exactly one weekday each year");
                        nextExpected = (DayOfWeek)(((int)actual + 1) % 7);
                        yearDays++;
                    }
                    Require(!calendar.IsValidBirthday(month, 0) &&
                        !calendar.IsValidBirthday(month, expectedLengths[month - 1] + 1), "Invalid birthday boundary accepted");
                }
                Require(yearDays == 365, "A calendar year gained or lost a day");
                ExpectArgumentError(() => calendar.GetDayOfWeek(year, 2, 29), "Leap day in year " + year);
            }
            Require(calendar.GetDayOfWeek(1225, 3, 1) == DayOfWeek.Wednesday &&
                calendar.GetDayOfWeek(1230, 2, 28) == DayOfWeek.Sunday, "Life slice first and last calendar dates");
            Require(calendar.GetDayOfWeek(1224, 1, 1) == DayOfWeek.Saturday,
                "Dates before the anchor require nonnegative modulo");
            Require(!calendar.IsValidBirthday(2, 29) && !calendar.IsValidBirthday(0, 1) &&
                !calendar.IsValidBirthday(13, 1), "Nonexistent recurring dates must be rejected");

            var alternate = new LifeCalendar(12, 1, 1, 2002, DayOfWeek.Friday);
            Require(alternate.GetDate(0).CalendarYear == 2002 && alternate.GetDate(2).CalendarYear == 2003 &&
                alternate.GetDayOfWeek(2002, 1, 1) == DayOfWeek.Friday &&
                alternate.GetDayOfWeek(2003, 1, 1) == DayOfWeek.Saturday,
                "Year and weekday anchor must come from configuration");
            var finalSupportedYear = new LifeCalendar(1, 1, 1, int.MaxValue, DayOfWeek.Sunday);
            Require(finalSupportedYear.GetDate(23).CalendarYear == int.MaxValue &&
                finalSupportedYear.GetDayOfWeek(int.MaxValue, 12, 31) == DayOfWeek.Sunday,
                "Calendar arithmetic must not use the platform DateTime year limit");
        }

        private static void AuditInvalidInputs(LifeCalendar calendar)
        {
            ExpectArgumentError(() => new LifeCalendar(0, 5, 4), "Start month 0");
            ExpectArgumentError(() => new LifeCalendar(13, 5, 4), "Start month 13");
            ExpectArgumentError(() => new LifeCalendar(3, 0, 4), "Zero years");
            ExpectArgumentError(() => new LifeCalendar(3, -1, 4), "Negative years");
            ExpectArgumentError(() => new LifeCalendar(3, 5, 0), "Zero activity slots");
            ExpectArgumentError(() => new LifeCalendar(3, 5, -1), "Negative activity slots");
            ExpectOverflowRejected(() => new LifeCalendar(3, int.MaxValue, 1), "Half-month total overflow");
            ExpectOverflowRejected(() => new LifeCalendar(3, 1, int.MaxValue), "Activity total overflow");
            ExpectArgumentError(() => new LifeCalendar(3, 5, 4, 0, DayOfWeek.Sunday), "Calendar year zero");
            ExpectArgumentError(() => new LifeCalendar(3, 5, 4, 1225, (DayOfWeek)(-1)), "Negative weekday");
            ExpectArgumentError(() => new LifeCalendar(3, 5, 4, 1225, (DayOfWeek)7), "Weekday outside seven-day week");
            ExpectOverflowRejected(() => new LifeCalendar(3, 1, 1, int.MaxValue, DayOfWeek.Sunday), "Calendar year overflow");
            ExpectArgumentError(() => calendar.DaysInMonth(0), "Month length below valid range");
            ExpectArgumentError(() => calendar.DaysInMonth(13), "Month length above valid range");
            ExpectArgumentError(() => calendar.GetDayOfWeek(0, 1, 1), "Weekday calendar year zero");
            ExpectArgumentError(() => calendar.GetDayOfWeek(1225, 0, 1), "Weekday invalid month");
            ExpectArgumentError(() => calendar.GetDayOfWeek(1225, 1, 0), "Weekday invalid day zero");
            ExpectArgumentError(() => calendar.GetDayOfWeek(1225, 4, 31), "Weekday invalid April day");

            ExpectArgumentError(() => calendar.GetDate(-1), "Negative offset");
            ExpectArgumentError(() => calendar.GetDate(120), "Offset beyond the final half-month");
            ExpectArgumentError(() => calendar.GetDate(int.MaxValue), "Extreme positive offset");
            ExpectArgumentError(() => calendar.GetDate(int.MinValue), "Extreme negative offset");
            ExpectArgumentError(() => calendar.GetOffset(0, 3, 1), "Year 0");
            ExpectArgumentError(() => calendar.GetOffset(6, 3, 1), "Year 6");
            ExpectArgumentError(() => calendar.GetOffset(1, 0, 1), "Month 0");
            ExpectArgumentError(() => calendar.GetOffset(1, 13, 1), "Month 13");
            ExpectArgumentError(() => calendar.GetOffset(1, 3, 0), "Half 0");
            ExpectArgumentError(() => calendar.GetOffset(1, 3, 3), "Half 3");
            ExpectArgumentError(() => calendar.TryGetNextOffset(-1, out _), "Advance negative offset");
            ExpectArgumentError(() => calendar.TryGetNextOffset(120, out _), "Advance past-end offset");
        }

        private static void AuditAlternateConfigurations()
        {
            LifeCalendar january = new LifeCalendar(1, 2, 3);
            Require(january.StartMonth == 1 && january.YearCount == 2 &&
                january.ActivitiesPerHalfMonth == 3 && january.HalfMonthsPerYear == 24 &&
                january.TotalHalfMonths == 48 && january.TotalActivitySlots == 144,
                "January configuration totals");
            ExpectDate(january, 0, 1, 1, 1, 1, 3);
            ExpectDate(january, 23, 1, 12, 2, 70, 72);
            ExpectDate(january, 24, 2, 1, 1, 73, 75);
            ExpectDate(january, 47, 2, 12, 2, 142, 144);
            AuditEveryDateAndSlot(january);
            AuditEndBoundary(january);

            LifeCalendar december = new LifeCalendar(12, 1, 1);
            Require(december.StartMonth == 12 && december.YearCount == 1 &&
                december.ActivitiesPerHalfMonth == 1 && december.HalfMonthsPerYear == 24 &&
                december.TotalHalfMonths == 24 && december.TotalActivitySlots == 24,
                "December configuration totals");
            ExpectDate(december, 0, 1, 12, 1, 1, 1);
            ExpectDate(december, 2, 1, 1, 1, 3, 3);
            ExpectDate(december, 23, 1, 11, 2, 24, 24);
            AuditEveryDateAndSlot(december);
            AuditEndBoundary(december);
        }

        private static void ExpectDate(LifeCalendar calendar, int offset, int year, int month,
            int half, int firstSlot, int lastSlot)
        {
            var date = calendar.GetDate(offset);
            Require(date.Year == year && date.Month == month && date.Half == half &&
                date.HalfMonthOffset == offset && date.FirstActivitySlotNumber == firstSlot &&
                date.LastActivitySlotNumber == lastSlot, "Calendar landmark at offset " + offset);
            Require(calendar.GetOffset(year, month, half) == offset,
                "Reverse calendar landmark at offset " + offset);
        }

        private static void ExpectArgumentError(Action action, string label)
        {
            try
            {
                action();
            }
            catch (ArgumentException)
            {
                return;
            }
            throw new InvalidOperationException(label + " was not rejected with an argument error");
        }

        private static void ExpectOverflowRejected(Action action, string label)
        {
            try
            {
                action();
            }
            catch (ArgumentException)
            {
                return;
            }
            catch (OverflowException)
            {
                return;
            }
            throw new InvalidOperationException(label + " was not rejected");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
#endif
