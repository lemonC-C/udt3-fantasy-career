using UDT3.State;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // The encounter owner persists its phase in the same checkpoint as this transition.
        public bool AdvanceAfterCombat()
        {
            var combat=lifeRunState?.CombatProgress;
            if(combat==null || combat.Phase!=CombatFlowPhase.AdvanceCalendar || HasPendingRoutineDialogue ||
                (CoreHost!=null && CoreHost.IsCoreActive) || progression==null ||
                combat.SourceHalfMonth!=HalfMonthOffset)return false;
            if(!progression.TryInterruptAndStartNextPlan(plan,out _))return false;
            if(CoreHost!=null && !CoreHost.ResetCoreVisit())
            { BlockLifeRestore("전투 후 사건 상태를 해제하지 못했습니다.");return false; }
            if(!combat.MarkCalendarAdvanced(HalfMonthOffset))return false;
            ResetEditingUi();ShowScreen(PlanScreen.Home);
            return SaveLifeProgress("COMBAT_HALF_MONTH_ADVANCED");
        }
    }
}
