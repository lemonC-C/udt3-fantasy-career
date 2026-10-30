using System;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    // Transient scheduling outcomes, never serialized content identities.
    public enum LifeCoreScheduleStatus { None, WaitingForActivities, Due, MissingPrerequisite, Overdue, InvalidData }

    public sealed class LifeCoreScheduleResult
    {
        public LifeCoreScheduleStatus Status { get; }
        public LifeCoreScheduleEntry Entry { get; }
        public string Reason { get; }
        internal LifeCoreScheduleResult(LifeCoreScheduleStatus status, LifeCoreScheduleEntry entry, string reason)
        { Status = status; Entry = entry; Reason = reason; }
    }

    /// <summary>
    /// Read-only fixed reservation evaluation. Completed events are skipped; missed mandatory events
    /// block advance rather than being backdated or silently postponed. Callbacks must have no side effects.
    /// </summary>
    public static class LifeCoreScheduleResolver
    {
        public static LifeCoreScheduleResult Evaluate(LifeCoreScheduleDefinition definition, LifeCalendar calendar,
            int halfMonthOffset, bool planSettled, Func<string, bool> isEventCompleted,
            Func<string, bool> isPrerequisiteSatisfied, RunState state = null)
        {
            try
            {
                if (definition == null || calendar == null || isEventCompleted == null || isPrerequisiteSatisfied == null)
                    return Invalid("사건 일정 또는 선행조건 확인 정보가 없습니다.");
                calendar.GetDate(halfMonthOffset);
                definition.Validate(calendar);
                if (definition.UsesSeedPlacement || state?.CalendarPlacements != null)
                    SeededCoreCalendarResolver.Validate(definition, calendar, state);
                LifeCoreScheduleEntry due = null;
                LifeCoreScheduleEntry overdue = null;
                int oldestOffset = int.MaxValue;
                foreach (LifeCoreScheduleEntry entry in definition.Entries)
                {
                    if (isEventCompleted(entry.CoreEvent.EventId.Value)) continue;
                    int offset = state?.CalendarPlacements != null ? state.CalendarPlacements.Find(entry.CoreEvent.EventId.Value).HalfMonthOffset
                        : calendar.GetOffset(entry.Year, entry.Month, entry.Half);
                    if (offset < halfMonthOffset && offset < oldestOffset)
                    { overdue = entry; oldestOffset = offset; }
                    else if (offset == halfMonthOffset) due = entry;
                }
                if (overdue != null)
                    return new LifeCoreScheduleResult(LifeCoreScheduleStatus.Overdue, overdue,
                        "완료하지 않은 필수 사건의 예정 시점이 지났습니다. 저장을 유지하고 일정 연결을 확인해 주세요.");
                if (due == null) return new LifeCoreScheduleResult(LifeCoreScheduleStatus.None, null, "");
                if (!planSettled)
                    return new LifeCoreScheduleResult(LifeCoreScheduleStatus.WaitingForActivities, due,
                        "이번 반달의 모든 활동을 마친 뒤 예정된 사건을 이어갑니다.");
                foreach (StableId flag in due.RequiredFlagIds)
                    if (!isPrerequisiteSatisfied(flag.Value))
                        return new LifeCoreScheduleResult(LifeCoreScheduleStatus.MissingPrerequisite, due,
                            "예정된 사건의 선행조건을 확인하지 못했습니다. 날짜를 넘기지 않고 연결을 확인해 주세요.");
                if (due.RequiredEventIds != null)
                    foreach (StableId id in due.RequiredEventIds)
                        if (!isEventCompleted(id.Value))
                            return new LifeCoreScheduleResult(LifeCoreScheduleStatus.MissingPrerequisite, due,
                                "예정된 사건의 앞선 사건이 완료되지 않았습니다. 날짜를 유지합니다.");
                return new LifeCoreScheduleResult(LifeCoreScheduleStatus.Due, due, "예정된 사건을 이어갑니다.");
            }
            catch (ArgumentException exception) { return Invalid(exception.Message); }
            catch (InvalidOperationException exception) { return Invalid(exception.Message); }
            catch (OverflowException exception) { return Invalid(exception.Message); }
        }

        internal static LifeCoreScheduleResult Invalid(string reason) =>
            new LifeCoreScheduleResult(LifeCoreScheduleStatus.InvalidData, null, reason);
    }
}
