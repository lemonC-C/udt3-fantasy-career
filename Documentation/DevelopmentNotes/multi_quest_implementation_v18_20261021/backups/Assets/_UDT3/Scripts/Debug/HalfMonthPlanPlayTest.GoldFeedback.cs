using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private const float GoldFeedbackSeconds = .55f;
        private double goldShortageStarted = -1;
        private string rejectedActivityId;
        public bool IsGoldShortageFeedbackActive => goldShortageStarted >= 0 &&
            Time.realtimeSinceStartupAsDouble - goldShortageStarted < GoldFeedbackSeconds;
        public float GoldShortagePulse => !IsGoldShortageFeedbackActive ? 0 :
            Mathf.Sin(Mathf.PI * Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - goldShortageStarted) / GoldFeedbackSeconds));
        public float PresentedGoldAlertScale { get; private set; } = 1;
        public Color PresentedGoldAlertColor { get; private set; }

        private double energyShortageStarted = -1;
        public bool IsEnergyShortageFeedbackActive => energyShortageStarted >= 0 &&
            Time.realtimeSinceStartupAsDouble-energyShortageStarted < GoldFeedbackSeconds;
        public float EnergyShortagePulse => !IsEnergyShortageFeedbackActive ? 0 :
            Mathf.Sin(Mathf.PI*Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble-energyShortageStarted)/GoldFeedbackSeconds));
        public float PresentedEnergyAlertScale { get; private set; } = 1;
        public Color PresentedEnergyAlertColor { get; private set; }

        public bool IsActivityEnergyAffordable(PlanActivityCard activity,out int availableEnergy)
        {
            availableEnergy=player==null ? 0 : player.EnergyBudgetCurrent;
            if(activity==null || plan==null || player==null)return false;
            if(!UsesLifeResources)return true;
            long reserved=0;
            for(int i=0;i<plan.SlotCount;i++)
                if(i!=selectedSlot && !string.IsNullOrEmpty(plan.GetSlot(i)))reserved+=ResolveResources(plan.GetSlot(i)).EnergyCost;
            long remaining=Math.Max(0L,(long)player.EnergyBudgetCurrent-reserved);
            availableEnergy=(int)remaining;
            return ResolveResources(activity.ActivityId.Value).EnergyCost<=remaining;
        }

        private bool RejectActivityEnergy(PlanActivityCard activity,int availableEnergy)
        {
            rejectedActivityId=activity.ActivityId.Value;
            goldShortageStarted=-1;energyShortageStarted=Time.realtimeSinceStartupAsDouble;
            feedback=$"남은 기력이 {availableEnergy}이라 이 활동을 넣을 수 없어요.";
            return false;
        }

        // Reserve existing expenses, excluding the slot being replaced. Future wages are not carried money.
        public bool IsActivityGoldAffordable(PlanActivityCard activity, out int availableGold)
        {
            availableGold = player == null ? 0 : player.Gold;
            if (activity == null || plan == null || player == null) return false;
            if (!UsesLifeResources) return true;
            long reserved = 0;
            for (int i = 0; i < plan.SlotCount; i++)
            {
                if (i == selectedSlot || string.IsNullOrEmpty(plan.GetSlot(i))) continue;
                reserved = checked(reserved + ActivityGoldExpense(catalog.FindCard(plan.GetSlot(i))));
            }
            long remaining = Math.Max(0L, (long)player.Gold - reserved);
            availableGold = (int)remaining;
            return ActivityGoldExpense(activity) <= remaining;
        }

        private long ActivityGoldExpense(PlanActivityCard activity) => activity == null || !UsesLifeResources ? 0 :
            Math.Max(0L, -(long)ResolveResources(activity.ActivityId.Value).GoldDeltaBase);

        private bool RejectActivityGold(PlanActivityCard activity, int availableGold)
        {
            energyShortageStarted = -1;
            rejectedActivityId = activity.ActivityId.Value;
            goldShortageStarted = Time.realtimeSinceStartupAsDouble;
            feedback = availableGold == player.Gold ? "소지 금액이 부족해요." :
                $"다른 활동의 비용을 제외하면 {availableGold}G가 남아 있어요.";
            return false;
        }

        private float GetActivityRejectionOffset(string activityId)
        {
            if ((!IsGoldShortageFeedbackActive && !IsEnergyShortageFeedbackActive) || rejectedActivityId != activityId) return 0;
            double started=IsEnergyShortageFeedbackActive ? energyShortageStarted : goldShortageStarted;
            float t = Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - started) / .36f);
            return t >= 1 ? 0 : Mathf.Sin(t * Mathf.PI * 8) * 6 * (1 - t);
        }

        private bool CanAffordCopiedSchedule()
        {
            if (!UsesLifeResources) return true;
            long reserved = 0, energyReserved = 0;
            foreach (string id in progression.PreviousPlanActivityIds)
            {
                var activity = catalog.FindCard(id);
                reserved = checked(reserved + ActivityGoldExpense(activity));
                if (reserved > player.Gold) return RejectActivityGold(activity, Math.Max(0, player.Gold));
                int cost=ResolveResources(id).EnergyCost;
                if(energyReserved+cost>player.EnergyBudgetCurrent)return RejectActivityEnergy(activity,(int)Math.Max(0L,player.EnergyBudgetCurrent-energyReserved));
                energyReserved+=cost;
            }
            return true;
        }

        // The existing settlement rule calculates a pre-XP wage preview without touching the player.
        private int ResolveActivityCardGoldDelta(PlanActivityCard activity)
        {
            var input = ResolveResources(activity.ActivityId.Value);
            if (!input.IsWage || !UsesLifeResources) return input.GoldDeltaBase;
            if (!player.TryGetStatProgress(input.EfficiencyStatId, out int value, out int xp))
                throw new InvalidOperationException("Missing activity wage stat: " + input.EfficiencyStatId);
            var stats = new Dictionary<string, StatGrowthProgress> {
                { input.EfficiencyStatId, new StatGrowthProgress(value, xp) }
            };
            if (!ActivityResourceRules.TryCalculate(input, configuredResources, CurrentDate.Year,
                configuredResources.BaseEnergyBudget,
                new ResourceProgress(0, configuredResources.BaseEnergyBudget, player.Fatigue), stats,
                out var change, out var failure))
                throw new InvalidOperationException("Cannot preview activity wage: " + failure);
            return change.GoldDelta;
        }
    }
}
