using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private GUIStyle activityAffinityFill;

        private AffinityGainReceipt PendingEventAffinityGain
        {
            get
            {
                if (lifeRunState?.TrustQuests?.AffinityGains == null) return null;
                foreach (var gain in lifeRunState.TrustQuests.AffinityGains)
                    if (gain != null && gain.InteractionIndex < 0 && gain.ActualDelta > 0 && !gain.FeedbackAcknowledged)
                        return gain;
                return null;
            }
        }

        public AffinityGainReceipt CurrentActivityAffinityGain
        {
            get
            {
                if (currentScreen != PlanScreen.Results || settlement == null || resultActivitySlot < 0 ||
                    resultActivitySlot >= settlement.Receipts.Count || plan == null) return null;
                var receipt = settlement.Receipts[resultActivitySlot];
                var activity = catalog?.FindCard(receipt.ActivityId);
                if (activity == null || string.IsNullOrEmpty(activity.OwnerNpcId.Value)) return null;
                return lifeRunState?.TrustQuests?.FindScheduledAffinityGain(activity.OwnerNpcId.Value,
                    HalfMonthOffset * plan.SlotCount + receipt.SlotIndex);
            }
        }

        public ActivityResultGaugeFrame? CurrentActivityAffinityGauge
        {
            get
            {
                var gain = CurrentActivityAffinityGain;
                if (gain == null) return null;
                int live = lifeRunState.RelationStates.Find(gain.NpcId)?.Familiarity ?? gain.AffinityAfter;
                return ActivityResultGaugePresentation.At(gain.AffinityBefore, gain.AffinityAfter, live, 100, CurrentResultAnimationProgress);
            }
        }

        public ActivityResultGaugeFrame? CurrentActivityFatigueGauge
        {
            get
            {
                if (currentScreen != PlanScreen.Results || settlement == null || resultActivitySlot < 0 ||
                    resultActivitySlot >= settlement.Receipts.Count || !settlement.Receipts[resultActivitySlot].HasResources) return null;
                var change = settlement.Receipts[resultActivitySlot].ResourceChange;
                return ActivityResultGaugePresentation.At(change.BeforeFatigue, change.AfterFatigue, player.Fatigue,
                    configuredResources == null ? 100 : configuredResources.FatigueMaximum, CurrentResultAnimationProgress);
            }
        }

        private bool AcknowledgeActivityResultAffinity()
        {
            var gain = CurrentActivityAffinityGain;
            if (gain == null || gain.FeedbackAcknowledged) return true;
            if (IsSaveBlocked || IsGrowthAnimationPlaying) return false;
            return TrustQuestService.TryAcknowledgeAffinity(lifeRunState, gain.ReceiptId, out _) &&
                SaveLifeProgress("ACTIVITY_RESULT_AFFINITY_REVIEWED");
        }

        private void DrawActivityAffinityGauge(Rect area)
        {
            var frame = CurrentActivityAffinityGauge;
            var gain = CurrentActivityAffinityGain;
            if (!frame.HasValue || gain == null) return;
            EnsureActivityDayStyles();
            if (activityAffinityFill == null)
            {
                activityAffinityFill = new GUIStyle { border = new RectOffset() };
                activityAffinityFill.normal.background = MakePresentationTexture(new Color32(242, 106, 141, 255), true, 4);
            }
            DrawActivityResultGauge(area, TrustNpcName(gain.NpcId) + " · 친밀도", frame.Value, activityAffinityFill,
                frame.Value.IsCurrentEndpoint ? "이번 활동 +" + Mathf.Max(0, frame.Value.ShownDelta) : "현재 친밀도를 표시합니다.", "ActivityAffinity");
        }

        private void DrawActivityFatigueGauge(Rect area)
        {
            var frame = CurrentActivityFatigueGauge;
            if (!frame.HasValue) return;
            EnsureActivityDayStyles();
            string status = configuredResources == null ? "" : fatigueLabels[Mathf.Clamp(configuredResources.GetFatigueLevel(frame.Value.CurrentValue), 0, fatigueLabels.Length - 1)];
            if (frame.Value.IsCurrentEndpoint) status += " · " + Mathf.Max(0, -frame.Value.ShownDelta) + " 감소";
            else status = "현재 피로를 표시합니다.";
            DrawActivityResultGauge(area, "피로", frame.Value, activityDayFill, status, "ActivityFatigue");
        }

        private void DrawActivityResultGauge(Rect area, string heading, ActivityResultGaugeFrame frame, GUIStyle fill, string detail, string caller)
        {
            Box(new Rect(area.x, area.y - 4, area.width, 1), activityDayTrack, caller + "Divider");
            Label(new Rect(area.x, area.y, area.width, 18), heading, ActivityDayText(12, TextAnchor.MiddleLeft, true), caller + "Heading");
            string value = frame.IsCurrentEndpoint ? frame.BeforeValue + " → " + frame.CurrentValue : frame.CurrentValue.ToString();
            Label(new Rect(area.x, area.y + 20, area.width, 22), value,
                ActivityDayText(16, TextAnchor.MiddleLeft, true, true), caller + "Value");
            var track = new Rect(area.x, area.y + 48, area.width, 8);
            Box(track, activityDayTrack, caller + "Track");
            if (frame.Fraction > 0) Box(new Rect(track.x, track.y, track.width * frame.Fraction, track.height), fill, caller + "Fill");
            Label(new Rect(area.x, area.y + 62, area.width, 18), detail, ActivityDayText(11), caller + "Detail");
        }
    }
}
