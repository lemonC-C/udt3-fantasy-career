using System;

namespace UDT3.Runtime
{
    /// <summary>
    /// Calendar arithmetic only. Offsets are local, zero-based positions, not
    /// a migration or interpretation of RunState's existing debug time value.
    /// This class does not execute activities, schedule events, or write saves.
    /// </summary>
    public sealed class LifeCalendar
    {
        // Fixed common-year month lengths. This game calendar has no leap-year branch.
        private static readonly int[] MonthLengths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        public int StartMonth { get; }
        public int YearCount { get; }
        public int ActivitiesPerHalfMonth { get; }
        public int StartCalendarYear { get; }
        public DayOfWeek FirstYearJanuaryFirstDayOfWeek { get; }
        public int DaysPerYear => 365;
        public int HalfMonthsPerYear => 24;
        public int TotalHalfMonths { get; }
        public int TotalActivitySlots { get; }

        public LifeCalendar(int startMonth, int yearCount, int activitiesPerHalfMonth)
            : this(startMonth, yearCount, activitiesPerHalfMonth, 1225, DayOfWeek.Sunday)
        {
        }

        public LifeCalendar(int startMonth, int yearCount, int activitiesPerHalfMonth,
            int startCalendarYear, DayOfWeek firstYearJanuaryFirstDayOfWeek)
        {
            if (startMonth < 1 || startMonth > 12)
                throw new ArgumentOutOfRangeException(nameof(startMonth));
            if (yearCount < 1)
                throw new ArgumentOutOfRangeException(nameof(yearCount));
            if (activitiesPerHalfMonth < 1)
                throw new ArgumentOutOfRangeException(nameof(activitiesPerHalfMonth));
            if (startCalendarYear < 1)
                throw new ArgumentOutOfRangeException(nameof(startCalendarYear));
            if (!Enum.IsDefined(typeof(DayOfWeek), firstYearJanuaryFirstDayOfWeek))
                throw new ArgumentOutOfRangeException(nameof(firstYearJanuaryFirstDayOfWeek));

            StartMonth = startMonth;
            YearCount = yearCount;
            ActivitiesPerHalfMonth = activitiesPerHalfMonth;
            StartCalendarYear = startCalendarYear;
            FirstYearJanuaryFirstDayOfWeek = firstYearJanuaryFirstDayOfWeek;
            TotalHalfMonths = checked(yearCount * HalfMonthsPerYear);
            TotalActivitySlots = checked(TotalHalfMonths * activitiesPerHalfMonth);
            // January-starting years end in December; other start months cross into one more calendar year.
            _ = checked(startCalendarYear + (yearCount - (startMonth == 1 ? 1 : 0)));
        }

        public LifeCalendarDate GetDate(int halfMonthOffset)
        {
            ValidateOffset(halfMonthOffset);
            int monthOffset = halfMonthOffset / 2;
            return new LifeCalendarDate(
                halfMonthOffset / HalfMonthsPerYear + 1,
                StartCalendarYear + (StartMonth - 1 + monthOffset) / 12,
                (StartMonth - 1 + monthOffset % 12) % 12 + 1,
                halfMonthOffset % 2 + 1,
                halfMonthOffset,
                halfMonthOffset * ActivitiesPerHalfMonth + 1,
                (halfMonthOffset + 1) * ActivitiesPerHalfMonth);
        }

        public int DaysInMonth(int month)
        {
            if (month < 1 || month > MonthLengths.Length)
                throw new ArgumentOutOfRangeException(nameof(month));
            return MonthLengths[month - 1];
        }

        /// <summary>A recurring month/day must exist in every year; February 29 is never valid.</summary>
        public bool IsValidBirthday(int month, int day) => month >= 1 && month <= MonthLengths.Length &&
            day >= 1 && day <= MonthLengths[month - 1];

        /// <summary>
        /// Uses the configured January 1 anchor and fixed 365-day years, never the OS/Gregorian calendar.
        /// Calendar years outside the life slice are allowed for recurring-date calculations.
        /// </summary>
        public DayOfWeek GetDayOfWeek(int calendarYear, int month, int day)
        {
            if (calendarYear < 1) throw new ArgumentOutOfRangeException(nameof(calendarYear));
            int length = DaysInMonth(month);
            if (day < 1 || day > length) throw new ArgumentOutOfRangeException(nameof(day));
            long elapsedDays = ((long)calendarYear - StartCalendarYear) * DaysPerYear + day - 1;
            for (int index = 0; index < month - 1; index++) elapsedDays += MonthLengths[index];
            long weekday = ((int)FirstYearJanuaryFirstDayOfWeek + elapsedDays) % 7;
            if (weekday < 0) weekday += 7;
            return (DayOfWeek)weekday;
        }

        public int GetOffset(int year, int month, int half)
        {
            if (year < 1 || year > YearCount)
                throw new ArgumentOutOfRangeException(nameof(year));
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month));
            if (half < 1 || half > 2)
                throw new ArgumentOutOfRangeException(nameof(half));

            return (year - 1) * HalfMonthsPerYear +
                (month - StartMonth + 12) % 12 * 2 + half - 1;
        }

        public bool TryGetNextOffset(int current, out int next)
        {
            ValidateOffset(current);
            next = current;
            if (current == TotalHalfMonths - 1)
                return false;
            next = current + 1;
            return true;
        }

        private void ValidateOffset(int offset)
        {
            if (offset < 0 || offset >= TotalHalfMonths)
                throw new ArgumentOutOfRangeException(nameof(offset));
        }
    }

    public readonly struct LifeCalendarDate
    {
        /// <summary>One-based life year used by existing Core rules, independent of January boundaries.</summary>
        public int Year { get; }
        public int CalendarYear { get; }
        public int Month { get; }
        public int Half { get; }
        public int HalfMonthOffset { get; }
        public int FirstActivitySlotNumber { get; }
        public int LastActivitySlotNumber { get; }

        internal LifeCalendarDate(int year, int calendarYear, int month, int half, int offset,
            int firstActivitySlotNumber, int lastActivitySlotNumber)
        {
            Year = year;
            CalendarYear = calendarYear;
            Month = month;
            Half = half;
            HalfMonthOffset = offset;
            FirstActivitySlotNumber = firstActivitySlotNumber;
            LastActivitySlotNumber = lastActivitySlotNumber;
        }
    }
}
