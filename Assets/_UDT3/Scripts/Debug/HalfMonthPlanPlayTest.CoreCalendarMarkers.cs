using UDT3.Runtime;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public bool IsCoreCalendarMarker(LifeCalendarDate shown,int day)
        {
            if(DemoExperiencePolicy.Enabled)return shown.Month==5&&day==31;
            if(!GameReleaseProfile.IsFullAlpha||calendar==null)return false;
            if(lifeRunState?.CalendarPlacements?.Placements!=null)
                foreach(var placement in lifeRunState.CalendarPlacements.Placements)
                {
                    var due=calendar.GetDate(placement.HalfMonthOffset);
                    if(due.CalendarYear==shown.CalendarYear&&due.Month==shown.Month&&day==(due.Half==1?15:calendar.DaysInMonth(due.Month)))return true;
                }
            var final=calendar.GetDate(calendar.TotalHalfMonths-1);
            return final.CalendarYear==shown.CalendarYear&&final.Month==shown.Month&&day==calendar.DaysInMonth(final.Month);
        }
    }
}
