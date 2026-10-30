using System;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.Core
{
    [CreateAssetMenu(fileName = "LifeCalendar", menuName = "UDT3/Life Calendar")]
    public sealed class LifeCalendarDefinition : ScriptableObject
    {
        [SerializeField] private int startMonth;
        [SerializeField] private int yearCount;
        [SerializeField] private int activitiesPerHalfMonth;
        [SerializeField] private int startCalendarYear = 1225;
        [SerializeField] private DayOfWeek firstYearJanuaryFirstDayOfWeek = DayOfWeek.Sunday;

        public LifeCalendar CreateCalendar()
        {
            return new LifeCalendar(startMonth, yearCount, activitiesPerHalfMonth,
                startCalendarYear, firstYearJanuaryFirstDayOfWeek);
        }
    }
}
