using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Completion and its final narration are different boundaries. Only a returned,
        // durably completed Core from this exact half-month may release the settled plan.
        private void TickReturnedCorePlan()
        {
            if (DemoExperiencePolicy.Enabled || !PersistenceEnabled || lifeRunState == null ||
                lifeRunState.LifeCoreVisitActive || HasPendingCoreXpReward || currentScreen != PlanScreen.Results ||
                settlement?.IsComplete != true || !IsResultReviewComplete ||
                !CanContinueActivityDay(!IsGrowthAnimationPlaying) ||
                FindAnyObjectByType<LifeMenuView>()?.IsOpen == true) return;
            string eventId = lifeRunState.CurrentEventId.Value;
            if (string.IsNullOrEmpty(eventId) || !eventId.StartsWith("EV_CORE_C", System.StringComparison.Ordinal) ||
                eventId == "EV_CORE_C01" || !lifeRunState.EventStates.IsCompleted(eventId)) return;
            var record = lifeRunState.MemoryState.FindEventMemoryRecord(eventId);
            if (record == null || record.CompletedAtHalfMonthIndex != HalfMonthOffset ||
                CoreHost?.CanAdvanceCalendar != true) return;
            // Uses the existing ledger/checkpoint path: no XP, rewards or calendar grants here.
            StartNextPlan(plan);
        }
    }
}
