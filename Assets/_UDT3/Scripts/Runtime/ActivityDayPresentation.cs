using System;

namespace UDT3.Runtime
{
    /// <summary>Immutable inclusive dates for one of the existing four half-month slots.</summary>
    public readonly struct ActivityDayRange
    {
        public int StartDay { get; }
        public int EndDay { get; }
        public int DayCount => EndDay - StartDay + 1;

        internal ActivityDayRange(int startDay, int endDay)
        {
            StartDay = startDay;
            EndDay = endDay;
        }

        public int CalendarDay(int dayNumber)
        {
            if (dayNumber < 1 || dayNumber > DayCount)
                throw new ArgumentOutOfRangeException(nameof(dayNumber));
            return StartDay + dayNumber - 1;
        }
    }

    /// <summary>Read-only visual time. It is not a saved gameplay clock or a payout cursor.</summary>
    public readonly struct ActivityDayFrame
    {
        public int DayNumber { get; }
        public int CompletedDays { get; }
        public double ElapsedDays { get; }
        public double DayProgress { get; }
        public double Progress { get; }
        public bool IsComplete { get; }

        internal ActivityDayFrame(int dayNumber, int completedDays, double elapsedDays,
            double dayProgress, double progress, bool isComplete)
        {
            DayNumber = dayNumber;
            CompletedDays = completedDays;
            ElapsedDays = elapsedDays;
            DayProgress = dayProgress;
            Progress = progress;
            IsComplete = isComplete;
        }
    }

    /// <summary>
    /// Pure presentation arithmetic over an already-settled activity receipt.
    /// Never grants XP, mutates a player, advances the life calendar, or writes a save.
    /// </summary>
    public static class ActivityDayPresentation
    {
        /// <summary>
        /// Uses the same authored date partition as the schedule calendar:
        /// days 1..15 are 4/4/4/3; days 16..end are four-day groups, except
        /// February's 13-day second half which is 4/3/3/3.
        /// </summary>
        public static ActivityDayRange GetRange(int daysInMonth, int half, int slotIndex)
        {
            if (daysInMonth < 28 || daysInMonth > 31)
                throw new ArgumentOutOfRangeException(nameof(daysInMonth));
            if (half < 1 || half > 2)
                throw new ArgumentOutOfRangeException(nameof(half));
            if (slotIndex < 0 || slotIndex > 3)
                throw new ArgumentOutOfRangeException(nameof(slotIndex));

            if (half == 1)
            {
                int start = 1 + slotIndex * 4;
                return new ActivityDayRange(start, Math.Min(15, start + 3));
            }
            if (daysInMonth == 28)
            {
                int start = slotIndex == 0 ? 16 : 20 + (slotIndex - 1) * 3;
                return new ActivityDayRange(start, start + (slotIndex == 0 ? 3 : 2));
            }
            int secondStart = 16 + slotIndex * 4;
            return new ActivityDayRange(secondStart, Math.Min(daysInMonth, secondStart + 3));
        }

        public static ActivityDayFrame FrameAt(double elapsedSeconds, double secondsPerDay, int dayCount)
        {
            ValidateDayCount(dayCount);
            if (!Finite(elapsedSeconds)) throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
            if (!Finite(secondsPerDay) || secondsPerDay <= 0 ||
                secondsPerDay > double.MaxValue / dayCount)
                throw new ArgumentOutOfRangeException(nameof(secondsPerDay));

            double elapsedDays = Math.Max(0, Math.Min(dayCount, elapsedSeconds / secondsPerDay));
            if (elapsedDays >= dayCount)
                return new ActivityDayFrame(dayCount, dayCount, dayCount, 1, 1, true);

            int complete = (int)Math.Floor(elapsedDays);
            return new ActivityDayFrame(complete + 1, complete, elapsedDays,
                elapsedDays - complete, elapsedDays / dayCount, false);
        }

        /// <summary>Exact integer endpoint at each completed day, including the final remainder.</summary>
        public static int CumulativeXp(int totalXp, int completedDays, int dayCount)
        {
            ValidateXp(totalXp, dayCount);
            if (completedDays < 0 || completedDays > dayCount)
                throw new ArgumentOutOfRangeException(nameof(completedDays));
            return (int)((long)totalXp * completedDays / dayCount);
        }

        /// <summary>
        /// Smooth integer XP within the shown day. Apply per-stat, then sum the displayed
        /// grants; a separately rounded total can disagree with those visible rows.
        /// Visual time before/after the interval is clamped; the last frame is exact.
        /// </summary>
        public static int CumulativeXp(int totalXp, double elapsedDays, int dayCount)
        {
            ValidateXp(totalXp, dayCount);
            if (!Finite(elapsedDays)) throw new ArgumentOutOfRangeException(nameof(elapsedDays));
            if (elapsedDays <= 0) return 0;
            if (elapsedDays >= dayCount) return totalXp;
            return Math.Min(totalXp, (int)Math.Floor(totalXp * (elapsedDays / dayCount)));
        }

        private static void ValidateXp(int totalXp, int dayCount)
        {
            if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));
            ValidateDayCount(dayCount);
        }

        private static void ValidateDayCount(int dayCount)
        {
            if (dayCount <= 0) throw new ArgumentOutOfRangeException(nameof(dayCount));
        }

        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }
}
