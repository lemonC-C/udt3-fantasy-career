using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Delegated2026-11-01 policy. Core placements are read, never rebuilt or shifted.</summary>
    public static class WorldEventCalendar
    {
        public const int PolicyVersion=1;
        public static WorldCalendarDefinition Definition(LifeCalendar calendar,int notBefore)
        {
            if(calendar==null||calendar.StartMonth!=3||calendar.YearCount!=5||calendar.ActivitiesPerHalfMonth!=4||notBefore<0||notBefore>120)
                throw new ArgumentException("World calendar requires the current five-year slice.");
            var rules=new List<WorldCalendarRule>();
            // Seven return scenes:2+2+2+1 acrossY2..Y5. Birthdays keep their own service.
            for(int year=2;year<=5;year++)
            {
                string predecessor="EV_CORE_C"+((year-1)*4+1).ToString("00");
                Add(rules,"EV_WORLD_RETURN_Y"+year+"_A",WorldCalendarKind.Return,year*2,
                    calendar.GetOffset(year,year==5?9:6,1),calendar.GetOffset(year,year==5?1:8,2),notBefore,
                    new[]{year==5?"EV_CORE_C18":predecessor},"RETURN_A");
                if(year<5)Add(rules,"EV_WORLD_RETURN_Y"+year+"_B",WorldCalendarKind.Return,year*2+1,
                    calendar.GetOffset(year,9,1),calendar.GetOffset(year,1,2),notBefore,
                    new[]{"EV_WORLD_RETURN_Y"+year+"_A"},"RETURN_B");
            }
            // Eight calendar encounters:3+3+2. Intro combat and outing encounters are separate.
            for(int year=3;year<=5;year++)
            {
                int count=year==5?2:3,start=(year-1)*24;
                for(int n=0;n<count;n++)
                {
                    int low=start+(year==5?n*11:n*8),high=start+(year==5?(n==0?10:21):n*8+7);
                    Add(rules,"EV_WORLD_COMBAT_Y"+year+"_"+(char)('A'+n),WorldCalendarKind.Combat,year*3+n,
                        low,high,notBefore,new[]{"EV_CORE_C"+((year-1)*4).ToString("00")},"COMBAT_"+n);
                }
            }
            // Seasonal rules deliberately absent: Owner HOLD. Last February is reserved.
            return new WorldCalendarDefinition(calendar,2,rules,true,"");
        }
        static void Add(List<WorldCalendarRule> rules,string id,WorldCalendarKind kind,int order,
            int first,int last,int notBefore,IEnumerable<string> after,string repeat)
        {
            var windows=new List<WorldCalendarWindow>();
            for(int offset=Math.Max(first,notBefore);offset<=Math.Min(last,117);offset++)windows.Add(new WorldCalendarWindow(offset));
            if(windows.Count==0)return;
            rules.Add(new WorldCalendarRule(id,kind,order,windows,repeat,notBefore==0,after));
        }
        public static IReadOnlyList<WorldCalendarPlacement> Playable(WorldCalendarSnapshot snapshot,CalendarPlacementState cores,int notBefore)
        {
            var result=new List<WorldCalendarPlacement>();
            foreach(var p in snapshot.placements)if(p.offset>=notBefore&&p.offset<118)result.Add(new WorldCalendarPlacement{
                ruleId=p.ruleId,occurrenceId=p.occurrenceId,repeatGroup=p.repeatGroup,kind=p.kind,offset=p.offset,
                selectedWeight=p.selectedWeight,birthdayWindowOverlap=p.birthdayWindowOverlap,finalAftermath=p.finalAftermath});
            foreach(var r in snapshot.reservations)if(r.kind==WorldCalendarKind.Festival&&r.offset>=notBefore&&r.offset<118&&
                !cores.Placements.Any(p=>p.HalfMonthOffset==r.offset))
            {
                int year=r.offset/24+1;string id="EV_WORLD_FESTIVAL_Y"+year;
                result.Add(new WorldCalendarPlacement{ruleId=id,occurrenceId="WorldCalendar1|"+snapshot.runId+"|"+id,
                    repeatGroup="FESTIVAL",kind=WorldCalendarKind.Festival,offset=r.offset,selectedWeight=100});
            }
            return result.OrderBy(p=>p.offset).ThenBy(p=>p.ruleId,StringComparer.Ordinal).ToList().AsReadOnly();
        }
    }
}
