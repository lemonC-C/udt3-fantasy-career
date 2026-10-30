using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Presentation only. Rest resources and visit affinity are already settled by their owners.
        private bool TryDrawRecoveryResults()
        {
            if (currentScreen != PlanScreen.Results || settlement == null || resultActivitySlot < 0 ||
                resultActivitySlot >= settlement.Receipts.Count) return false;
            var receipt = settlement.Receipts[resultActivitySlot];
            var activity = catalog?.FindCard(receipt.ActivityId);
            if (activity == null) return false;
            bool rest = activity.ModeId.Value == "REST_HOME";
            bool visitNotice = IsVisitResultPresentation;
            bool exploration = activity.ModeId.Value == "EXPLORE";
            if (!rest && !visitNotice && !exploration) return false;

            EnsureActivityDayStyles();
            float width = Mathf.Min(760, viewWidth - 80);
            float leftWidth = (width - 10) * (49f / 75f);
            float mediaHeight = (leftWidth - 24) * 9f / 16f;
            const float gap = 8, descriptionHeight = 48;
            float height = 12 + 25 + gap + mediaHeight + gap + descriptionHeight + 12;
            var story = new Rect((viewWidth - width) * .5f, (viewHeight - height) * .5f, leftWidth, height);
            var result = new Rect(story.xMax + 10, story.y, width - leftWidth - 10, height);
            Box(story, glassCard, "RecoveryStoryPanel");
            Box(result, glassCard, "RecoveryResultPanel");
            var inner = Inset(story, 12);
            Label(new Rect(inner.x, inner.y, inner.width, 25), exploration ? PlanActivityName(resultActivitySlot) : rest ? activity.DisplayName : "방문 일정 마무리",
                ActivityDayText(16, TextAnchor.MiddleCenter, true), "RecoveryTitle");
            var media = new Rect(inner.x, inner.y + 25 + gap, inner.width, mediaHeight);
            DrawActivitySilhouette(media, activity, false);

            string narrative = visitNotice ? "방문 일정을 마쳤습니다.\n변화를 확인하고 다음 일정으로 이어가세요." :
                IsGrowthAnimationPlaying ? activity.ExecutionDescription : ResultTextAt(resultActivitySlot, activity);
            if (string.IsNullOrEmpty(narrative)) narrative = activity.ExecutionDescription;
            var prose = new Rect(inner.x, media.yMax + gap, inner.width, descriptionHeight);
            var proseStyle = ActivityDayText(12);
            while (proseStyle.fontSize > 11 && proseStyle.CalcHeight(new GUIContent(narrative), prose.width) > prose.height)
                proseStyle.fontSize--;
            Label(prose, narrative, proseStyle, "RecoveryNarrative");

            if (rest)
            {
                DrawRestResourceResult(Inset(result, 14), receipt);
                DrawActivityDayActions(!IsGrowthAnimationPlaying);
            }
            else if(exploration)
            {
                var reward = Inset(result,14);
                var range = CurrentActivityDayRange;
                var frame = ActivityDayPresentation.FrameAt(CurrentResultAnimationProgress*range.DayCount,1,range.DayCount);
                DrawActivityDayGrowth(new Rect(reward.x,reward.y,reward.width,reward.height-62),receipt,range,frame);
                DrawActivityDayRewards(new Rect(reward.x,reward.yMax-52,reward.width,52),activity,receipt);
                DrawActivityDayActions(!IsGrowthAnimationPlaying);
            }
            else
            {
                DrawVisitNoticeResult(Inset(result, 14), activity, receipt);
                DrawActivityDayActions(!IsGrowthAnimationPlaying);
            }

            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(story));
                resultPanelRects.Add(ScreenRect(result));
                PresentedActivityResultText = narrative;
                SettlementDrawCount++;
            }
            return true;
        }

        private void DrawRestResourceResult(Rect area, PlanXpReceipt receipt)
        {
            Label(new Rect(area.x, area.y, area.width, 24), "휴식 결과",
                ActivityDayText(15, TextAnchor.MiddleLeft, true), "RestResultHeading");
            var change = receipt.HasResources ? receipt.ResourceChange : null;
            // Later Core/resource changes must remain visible instead of replaying an older receipt.
            bool sameEndpoint = change != null && player.Gold == change.AfterGold &&
                player.EnergyBudgetCurrent == change.AfterEnergy && player.Fatigue == change.AfterFatigue;
            int shownFatigue = sameEndpoint ? AnimatedResourceValue(change.BeforeFatigue, change.AfterFatigue) : player.Fatigue;
            string fatigue = sameEndpoint ? "피로 " + change.BeforeFatigue + " → " + shownFatigue : "현재 피로 " + shownFatigue;
            Label(new Rect(area.x, area.y + 34, area.width, 28), fatigue,
                ActivityDayText(20, TextAnchor.MiddleLeft, true, true), "RestFatigueValue");

            string status = configuredResources == null ? "" :
                fatigueLabels[Mathf.Clamp(configuredResources.GetFatigueLevel(shownFatigue), 0, fatigueLabels.Length - 1)];
            if (sameEndpoint)
            {
                int reduction = Mathf.Max(0, change.BeforeFatigue - shownFatigue);
                status += (status.Length == 0 ? "" : " · ") + "피로 " + reduction + " 감소";
            }
            Label(new Rect(area.x, area.y + 68, area.width, 20), status,
                ActivityDayText(12), "RestFatigueStatus");
            var track = new Rect(area.x, area.y + 96, area.width, 8);
            Box(track, activityDayTrack, "RestFatigueTrack");
            float maximum = configuredResources == null ? 100 : configuredResources.FatigueMaximum;
            float fraction = maximum <= 0 ? 0 : Mathf.Clamp01(shownFatigue / maximum);
            if (fraction > 0)
                Box(new Rect(track.x, track.y, track.width * fraction, track.height), activityDayFill, "RestFatigueFill");
            if (!sameEndpoint)
                Label(new Rect(area.x, area.y + 115, area.width, 36), "현재 상태를 표시합니다.",
                    ActivityDayText(11), "RestCurrentStateNotice");

            Box(new Rect(area.x, area.y + 158, area.width, 1), activityDayTrack, "RestEnergyDivider");
            Label(new Rect(area.x, area.y + 174, area.width, 20), "현재 남은 기력",
                ActivityDayText(13, TextAnchor.MiddleLeft, true), "RestEnergyHeading");
            Label(new Rect(area.x, area.y + 201, area.width, 28), player.EnergyBudgetCurrent.ToString(),
                ActivityDayText(20, TextAnchor.MiddleLeft, true, true), "RestRemainingEnergy");
            Label(new Rect(area.x, area.y + 246, area.width, 76),
                "휴식은 현재 남은 기력을 늘리지 않습니다.\n피로는 다음 활동계획의 기력에 영향을 줍니다.",
                ActivityDayText(11), "RestEnergyExplanation");
        }

        private void DrawVisitNoticeResult(Rect area, PlanActivityCard activity, PlanXpReceipt receipt)
        {
            Label(new Rect(area.x, area.y, area.width, 24), "방문 결과",
                ActivityDayText(15, TextAnchor.MiddleLeft, true), "VisitResultHeading");
            Label(new Rect(area.x, area.y + 40, area.width, 20), "방문 대상",
                ActivityDayText(12), "VisitResultNpcHeading");
            Label(new Rect(area.x, area.y + 67, area.width, 28), TrustNpcName(activity.OwnerNpcId.Value),
                ActivityDayText(20, TextAnchor.MiddleLeft, true, true), "VisitResultNpc");
            if (CurrentActivityAffinityGain != null)
                DrawActivityAffinityGauge(new Rect(area.x, area.y + 122, area.width, 80));
            else
                Label(new Rect(area.x, area.y + 139, area.width, 40), "이번 방문에는 친밀도 변화가 없습니다.",
                    ActivityDayText(12), "VisitNoAffinityChange");
            Label(new Rect(area.x, area.y + 246, area.width, 64), "확인을 마치면 아래 버튼으로\n다음 일정에 이어갈 수 있습니다.",
                ActivityDayText(12), "VisitResultContinuation");
        }
    }
}
