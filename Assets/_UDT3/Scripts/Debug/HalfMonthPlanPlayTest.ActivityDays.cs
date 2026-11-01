using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const double ActivityDaySecondsPerDay = 1.1;
        private double activityDayLastTick = -1;
        private GUIStyle activityDayTrack, activityDayFill;
        private ActivitySilhouetteVisuals activitySilhouettes;
        private ActivityIllustrationMedia activityIllustrations;
        private readonly Dictionary<string, int> presentedActivityXp = new Dictionary<string, int>();
        public int PresentedActivityDayNumber { get; private set; }
        public int PresentedActivityDayCount { get; private set; }
        public int PresentedActivityCumulativeXp { get; private set; }
        public string PresentedActivityDate { get; private set; } = "";
        public bool IsActivityDayPresentation => TryGetActivityDayReceipt(out _, out _) &&
            !IsVisitPresentation && !PresentChiefOnboarding;
        public bool TryGetPresentedActivityXp(string statId, out int xp) => presentedActivityXp.TryGetValue(statId, out xp);

        private bool TryGetActivityDayReceipt(out PlanActivityCard activity, out PlanXpReceipt receipt, bool requireResultsScreen = true)
        {
            activity = null; receipt = null;
            if ((requireResultsScreen && currentScreen != PlanScreen.Results) || settlement == null || resultActivitySlot < 0 ||
                resultActivitySlot >= settlement.Receipts.Count || calendar == null) return false;
            receipt = settlement.Receipts[resultActivitySlot];
            activity = catalog?.FindCard(receipt.ActivityId);
            string mode = activity?.ModeId.Value;
            return mode == "TRAIN_SELF" || mode == "WORK" || mode == "LEARN" || mode == "REST_FRIEND" ||
                JointWorkPresentation.IsJointActivity(activity?.ActivityId.Value);
        }

        public FriendRestScene CurrentFriendRestScene => currentScreen == PlanScreen.Results && settlement != null &&
            resultActivitySlot >= 0 && resultActivitySlot < settlement.Receipts.Count &&
            FriendRestPresentation.IsFriendActivity(settlement.Receipts[resultActivitySlot].ActivityId)
                ? FriendRestPresentation.Resolve(settlement.Receipts[resultActivitySlot].ActivityId,
                    lifeRunState == null ? 0 : lifeRunState.RunSeed, HalfMonthOffset, resultActivitySlot)
                : null;

        private string PresentationModeForActivity(PlanActivityCard activity, int slotIndex) =>
            JointWorkPresentation.IsJointActivity(activity?.ActivityId.Value)
                ? JointWorkPresentation.BackgroundModeFor(activity.ActivityId.Value)
                : activity?.ModeId.Value == "REST_FRIEND"
                ? FriendRestPresentation.Resolve(activity.ActivityId.Value,
                    lifeRunState == null ? 0 : lifeRunState.RunSeed, HalfMonthOffset, slotIndex).BackgroundModeId
                : activity?.ModeId.Value ?? "";

        private ActivityDayRange CurrentActivityDayRange => ActivityDayPresentation.GetRange(
            calendar.DaysInMonth(CurrentDate.Month), CurrentDate.Half, resultActivitySlot);
        // Restore binds the receipt while ResetEditingUi still shows Home. Its full
        // duration is needed there too, before the Results page becomes visible.
        private double CurrentResultAnimationDuration => TryGetActivityDayReceipt(out _, out _, false)
            ? CurrentActivityDayRange.DayCount * ActivityDaySecondsPerDay : GrowthAnimationDuration;
        private double CurrentResultAnimationElapsed => Math.Max(0, Time.realtimeSinceStartupAsDouble - growthAnimationStart);
        private float CurrentResultAnimationProgress => TryGetActivityDayReceipt(out _, out _)
            ? (float)ActivityDayPresentation.FrameAt(CurrentResultAnimationElapsed, ActivityDaySecondsPerDay,
                CurrentActivityDayRange.DayCount).Progress
            : Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)(CurrentResultAnimationElapsed / GrowthAnimationDuration)));

        private void TickActivityDayClock()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (activityDayLastTick >= 0 && TryGetActivityDayReceipt(out _, out _) &&
                CurrentResultAnimationElapsed < CurrentResultAnimationDuration)
            {
                var menu = FindAnyObjectByType<LifeMenuView>();
                if ((menu != null && menu.IsOpen) || IsSaveBlocked || IsDemoModalOpen || ShouldPresentTrustNotice ||
                    IsChiefGuideInputLocked || IsScreenTransitioning)
                    growthAnimationStart += Math.Max(0, now - activityDayLastTick);
            }
            activityDayLastTick = now;
        }

        public bool CompleteActivityDayPresentation()
        {
            if (!IsActivityDayPresentation || !IsGrowthAnimationPlaying || IsScreenTransitioning ||
                IsDemoModalOpen || ShouldPresentTrustNotice || IsChiefGuideInputLocked || IsSaveBlocked) return false;
            // Presentation only: this receipt has already been applied exactly once.
            growthAnimationStart = Time.realtimeSinceStartupAsDouble - CurrentResultAnimationDuration;
            return true;
        }

        private void EnsureActivityDayStyles()
        {
            if (activityDayTrack != null) return;
            activityDayTrack = new GUIStyle { border = new RectOffset() };
            activityDayTrack.normal.background = MakePresentationTexture(new Color(.10f, .17f, .32f, .12f), true, 4);
            activityDayFill = new GUIStyle { border = new RectOffset() };
            activityDayFill.normal.background = MakePresentationTexture(GameUiPalette.Navy, true, 4);
        }

        private GUIStyle ActivityDayText(int size, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false,
            bool blue = false, bool white = false)
        {
            var style = new GUIStyle(body) { fontSize = size, alignment = anchor, wordWrap = true,
                padding = new RectOffset(), fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
            GameGuiTheme.SetTextColors(style, white ? Color.white : blue ? GameUiPalette.Blue : GameUiPalette.Navy);
            return style;
        }

        private void DrawActivityDayScreen(PlanActivityCard activity, PlanXpReceipt receipt)
        {
            EnsureActivityDayStyles();
            var range = CurrentActivityDayRange;
            var frame = ActivityDayPresentation.FrameAt(CurrentResultAnimationElapsed, ActivityDaySecondsPerDay, range.DayCount);
            // Center the presentation itself; the common footer keeps its own position.
            float width = Mathf.Min(760, viewWidth - 80), left = (viewWidth - width) * .5f;
            const float dayHeight = 32, gap = 8, descriptionHeight = 48;
            float leftWidth = (width - 10) * (49f / 75f);
            float mediaHeight = (leftWidth - 24) * 9f / 16f;
            float panelHeight = 12 + 25 + gap + mediaHeight + gap + descriptionHeight + 12;
            float top = (viewHeight - dayHeight - gap - panelHeight) * .5f;
            var dayPanel = new Rect(left, top, width, dayHeight);
            var story = new Rect(left, dayPanel.yMax + gap, leftWidth, panelHeight);
            var growth = new Rect(story.xMax + 10, story.y, width - leftWidth - 10, panelHeight);
            Box(dayPanel, glassCard, "ActivityDayDatePanel");
            string dayLabel = "활동 " + frame.DayNumber + "일차";
            Label(new Rect(dayPanel.x + 10, dayPanel.y + 3, dayPanel.width - 20, dayHeight - 6), dayLabel,
                ActivityDayText(19, TextAnchor.MiddleCenter, true), "ActivityDayCounter");
            string date = CurrentDate.Month + "월 " + range.CalendarDay(frame.DayNumber) + "일";
            Box(story, glassCard, "ActivityDayStoryPanel");
            Box(growth, glassCard, "ActivityDayGrowthPanel");
            var inner = Inset(story, 12);
            var friendScene = CurrentFriendRestScene;
            Label(new Rect(inner.x, inner.y, inner.width, 25), friendScene?.ActivityTitle ?? activity.DisplayName,
                ActivityDayText(16, TextAnchor.MiddleCenter, true), "ActivityDayTitle");
            var media = new Rect(inner.x, inner.y + 25 + gap, inner.width, mediaHeight);
            DrawActivityPerformer(media, activity, frame);
            string narrative = frame.IsComplete ? ResultTextAt(resultActivitySlot, activity) : ExecutionTextAt(resultActivitySlot, activity, frame.DayNumber);
            if (friendScene != null) narrative = frame.IsComplete ? friendScene.CompletedText : friendScene.ExecutionText;
            if (string.IsNullOrEmpty(narrative)) narrative = ExecutionTextAt(resultActivitySlot, activity, frame.DayNumber);
            var narrativeRect = new Rect(inner.x, media.yMax + gap, inner.width, descriptionHeight);
            var narrativeStyle = ActivityDayText(12);
            while (narrativeStyle.fontSize > 11 && narrativeStyle.CalcHeight(new GUIContent(narrative), narrativeRect.width) > narrativeRect.height)
                narrativeStyle.fontSize--;
            Label(narrativeRect, narrative, narrativeStyle, "ActivityDayNarrative");
            var rewardInner = Inset(growth, 14);
            float rewardHeight = (receipt.ResourceChange?.BonusGoldDelta > 0 || BirthdayExtraXpAt(receipt.SlotIndex)>0) ? 72 : 52;
            const float rewardGap = 10, gaugeHeight = 80;
            bool fatigueGauge = activity.ModeId.Value == "REST_FRIEND" && receipt.HasResources;
            bool affinityGauge = CurrentActivityAffinityGain != null;
            int gaugeCount = (fatigueGauge ? 1 : 0) + (affinityGauge ? 1 : 0);
            var xpArea = new Rect(rewardInner.x, rewardInner.y, rewardInner.width,
                rewardInner.height - rewardHeight - rewardGap - gaugeCount * (gaugeHeight + rewardGap));
            DrawActivityDayGrowth(xpArea, receipt, range, frame);
            float gaugeY = xpArea.yMax + rewardGap;
            if (fatigueGauge)
            {
                DrawActivityFatigueGauge(new Rect(rewardInner.x, gaugeY, rewardInner.width, gaugeHeight));
                gaugeY += gaugeHeight + rewardGap;
            }
            if (affinityGauge)
            {
                DrawActivityAffinityGauge(new Rect(rewardInner.x, gaugeY, rewardInner.width, gaugeHeight));
                gaugeY += gaugeHeight + rewardGap;
            }
            DrawActivityDayRewards(new Rect(rewardInner.x, gaugeY, rewardInner.width, rewardHeight), activity, receipt);
            DrawActivityDayActions(frame.IsComplete);

            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(story)); resultPanelRects.Add(ScreenRect(growth));
                PresentedActivityDayNumber = frame.DayNumber; PresentedActivityDayCount = range.DayCount;
                PresentedActivityDate = date; PresentedActivityResultText = narrative;
                SettlementDrawCount++;
            }
        }

        private string ExecutionTextAt(int slot, PlanActivityCard activity, int dayNumber)
        {
            int occurrence = 1;
            if (progression != null && progression.TryGetActivityOccurrence(slot, out int knownCount, out _) && knownCount > 0)
                occurrence = knownCount;
            return ActivityExecutionTextResolver.Resolve(activity, lifeRunState == null ? 0 : lifeRunState.RunSeed,
                occurrence, dayNumber);
        }

        private bool CanContinueActivityDay(bool complete)
        {
            if (IsSaveBlocked || IsScreenTransitioning || IsDemoModalOpen || ShouldPresentTrustNotice || IsChiefGuideInputLocked)
                return false;
            if (!complete) return false;
            if (CurrentResultAnimationElapsed < CurrentResultAnimationDuration + .18) return false;
            if (CanAdvanceActivity) return true;
            var host = CoreHost;
            return IsResultReviewComplete && (IsCalendarComplete || host == null || !host.IsScheduleEnabled ||
                host.CanAdvanceCalendar || host.PendingSchedule.Status == LifeCoreScheduleStatus.Due);
        }

        private void DrawActivityDayActions(bool complete)
        {
            if (!CanContinueActivityDay(complete)) return;
            bool before = GUI.enabled;
            HalfMonthPlan expected = plan;
            bool moreActivities = !settlement.IsComplete && !IsCalendarComplete;
            int next = settlement.NextSlotIndex;
            if (BottomButton(default, moreActivities ? "다음" : "계속하기", primaryButton))
            {
                if (moreActivities) QueueActivityResult(() => AdvanceActivity(expected, next));
                else QueueResultProgress(() => { if (IsCalendarComplete&&GameReleaseProfile.IsFullAlpha)CompleteFullCalendar();else if (IsCalendarComplete) CancelSchedule(); else ContinueAfterResults(expected); });
            }
            GUI.enabled = before;
        }

        private void DrawActivityDayRewards(Rect area, PlanActivityCard activity, PlanXpReceipt receipt)
        {
            Box(new Rect(area.x, area.y - 4, area.width, 1), activityDayTrack, "ActivityDayRewardsDivider");
            Label(new Rect(area.x, area.y, area.width, 20), "보상",
                ActivityDayText(13, TextAnchor.MiddleLeft, true), "ActivityDayRewardsHeading");
            var rewards = new List<string>();
            int gold = receipt.HasResources ? receipt.ResourceChange.GoldDelta : 0;
            int extraGold=receipt.HasResources?receipt.ResourceChange.BonusGoldDelta:0;
            int extraXp=BirthdayExtraXpAt(receipt.SlotIndex);
            if (gold > 0) rewards.Add("소지금 +" + (gold-extraGold) + " G");
            if (extraGold>0) rewards.Add("생일 추가 +"+extraGold+" G");
            if (extraXp>0) rewards.Add("생일 추가 +"+extraXp+" XP");
            if (rewards.Count == 0 && gold == 0) rewards.Add("추가 보상 없음");
            float y = area.y + 24;
            foreach (string reward in rewards)
            {
                Label(new Rect(area.x, y, area.width, 18), reward,
                    ActivityDayText(12, TextAnchor.MiddleLeft, false, true), "ActivityDayRewardValues");
                y += 20;
            }
            // A tuition payment is a cost, not a negative reward.
            if (gold < 0)
                Label(new Rect(area.x, y, area.width, 18),
                    (activity.ModeId.Value == "LEARN" ? "수업료 " : "비용 ") + gold + " G",
                    ActivityDayText(11), "ActivityDayCost");
        }

        private void DrawActivityDayGrowth(Rect area, PlanXpReceipt receipt, ActivityDayRange range, ActivityDayFrame frame)
        {
            int totalShown = 0;
            foreach (var change in receipt.StatChanges)
                totalShown += ActivityDayPresentation.CumulativeXp(change.AwardedXp, frame.ElapsedDays, range.DayCount);
            if (Event.current.type == EventType.Repaint)
            { PresentedActivityCumulativeXp = totalShown; presentedActivityXp.Clear(); }
            Label(new Rect(area.x, area.y, area.width, 20), "획득 경험치", ActivityDayText(13, TextAnchor.MiddleLeft, true), "ActivityDayXpHeading");
            Label(new Rect(area.x, area.y + 23, area.width, 26), totalShown + " / " + receipt.TotalAwardedXp + " XP",
                ActivityDayText(19, TextAnchor.MiddleLeft, true, true), "ActivityDayTotalXp");
            float rowHeight = Mathf.Min(58, (area.height - 58) / Mathf.Max(1, receipt.StatChanges.Count));
            bool compactRows = rowHeight < 52;
            for (int i = 0; i < receipt.StatChanges.Count; i++)
            {
                var change = receipt.StatChanges[i];
                int awarded = ActivityDayPresentation.CumulativeXp(change.AwardedXp, frame.ElapsedDays, range.DayCount);
                var shown = StatGrowthCalculator.EvaluateFromProgress(change.BeforeValue, change.BeforeXp, awarded, player.GrowthProfile);
                // A later Core reward may legitimately change this receipt's endpoint.
                // Keep that newer player state visible when revisiting the completed activity.
                bool hasActual = player.TryGetStatProgress(change.StatId, out int actualValue, out int actualXp);
                bool endpointMatches = hasActual && actualValue == change.AfterValue && actualXp == change.AfterXp;
                if (hasActual && !endpointMatches)
                    shown = StatGrowthCalculator.EvaluateFromProgress(actualValue, actualXp, 0, player.GrowthProfile);
                float y = area.y + 58 + i * rowHeight;
                string value = !endpointMatches || change.BeforeValue == shown.Value ? shown.Value.ToString() : change.BeforeValue + " → " + shown.Value;
                Label(new Rect(area.x, y, area.width, compactRows ? 18 : 20), StatLabel(change.StatId) + "  " + value,
                    ActivityDayText(14, TextAnchor.MiddleLeft, true), "ActivityDayStatValue");
                float detailY = y + (compactRows ? 18 : 22);
                float detailHeight = compactRows ? 16 : 18;
                Label(new Rect(area.x, detailY, area.width * .5f, detailHeight), "+" + awarded + " XP",
                    ActivityDayText(12, TextAnchor.MiddleLeft, false, true), "ActivityDayStatXp");
                var bar = new Rect(area.x, y + (compactRows ? 36 : 43), area.width, compactRows ? 5 : 7);
                Box(bar, activityDayTrack, "ActivityDayXpTrack");
                float fraction = shown.IsAtCap ? 1 : (float)shown.XpIntoCurrentValue / shown.XpToNextValue;
                if (fraction > 0) Box(new Rect(bar.x, bar.y, bar.width * fraction, bar.height), activityDayFill, "ActivityDayXpFill");
                string progress = shown.IsAtCap ? "MAX" : shown.XpIntoCurrentValue + " / " + shown.XpToNextValue;
                Label(new Rect(area.center.x, detailY, area.width * .5f, detailHeight), progress, ActivityDayText(10, TextAnchor.MiddleRight), "ActivityDayStatProgress");
                if (Event.current.type == EventType.Repaint)
                {
                    presentedActivityXp[change.StatId] = awarded;
                    presentedStats[change.StatId] = shown.Value + (shown.IsAtCap ? 0 : fraction);
                }
            }
        }

        private void DrawActivityPerformer(Rect area, PlanActivityCard activity, ActivityDayFrame frame)
        {
            bool alternate = !frame.IsComplete && (int)(frame.ElapsedDays * 3) % 2 == 1;
            DrawActivitySilhouette(area, activity, alternate);
        }

        private void DrawActivitySilhouette(Rect area, PlanActivityCard activity, bool alternate)
        {
            EnsureActivityDayStyles();
            Box(area, activityDayTrack, "ActivityDayMediaFrame");
            if (activityIllustrations == null) activityIllustrations = new ActivityIllustrationMedia();
            var texture = activityIllustrations.ForActivity(activity.ActivityId.Value,
                lifeRunState == null ? 0 : lifeRunState.RunSeed, HalfMonthOffset, resultActivitySlot);
            if (texture != null)
                SceneUiDrawing.DrawTexture(area, texture, ScaleMode.ScaleToFit, "ActivityActionIllustration");
            else
            {
                if (activitySilhouettes == null) activitySilhouettes = new ActivitySilhouetteVisuals();
                texture = activitySilhouettes.ForActivity(activity.ActivityId.Value, alternate);
                if (texture != null) SceneUiDrawing.DrawTexture(area, texture, ScaleMode.ScaleToFit, "ActivityActionSilhouette");
            }
            if (Event.current.type == EventType.Repaint) LastActivityMediaRect = ScreenRect(area);
        }

        private void ReleaseActivityDayVisuals()
        {
            activitySilhouettes?.Dispose();
            activitySilhouettes = null;
            activityIllustrations?.Dispose();
            activityIllustrations = null;
            activityDayTrack = activityDayFill = null;
            activityAffinityFill = null;
        }
    }
}
