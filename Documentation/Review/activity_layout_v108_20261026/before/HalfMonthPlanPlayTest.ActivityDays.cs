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
        private Sprite[] activityPerformerFrames;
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
            return mode == "TRAIN_SELF" || mode == "WORK" || mode == "LEARN";
        }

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

        private static string ActivityDayVerb(string mode) => mode == "WORK" ? "일하기" : mode == "LEARN" ? "배우기" : "개인 수련";

        private void DrawActivityDayScreen(PlanActivityCard activity, PlanXpReceipt receipt)
        {
            EnsureActivityDayStyles();
            var range = CurrentActivityDayRange;
            var frame = ActivityDayPresentation.FrameAt(CurrentResultAnimationElapsed, ActivityDaySecondsPerDay, range.DayCount);
            // Keep only the day, activity, action image, description and XP panel.
            // The global menu is owned by its existing separate canvas.
            float width = Mathf.Min(700, viewWidth - 80), left = (viewWidth - width) * .5f;
            const float panelHeight = 238, dayHeight = 32, gap = 8;
            float top = Mathf.Max(110, viewHeight - panelHeight - dayHeight - gap - 56);
            float leftWidth = (width - 10) * .55f;
            var dayPanel = new Rect(left, top, width, dayHeight);
            var story = new Rect(left, dayPanel.yMax + gap, leftWidth, panelHeight);
            var growth = new Rect(story.xMax + 10, story.y, width - leftWidth - 10, panelHeight);
            Box(dayPanel, glassCard, "ActivityDayDatePanel");
            string dayLabel = ActivityDayVerb(activity.ModeId.Value) + " " + frame.DayNumber + "일째";
            Label(new Rect(dayPanel.x + 10, dayPanel.y + 3, dayPanel.width - 20, dayHeight - 6), dayLabel,
                ActivityDayText(19, TextAnchor.MiddleCenter, true), "ActivityDayCounter");
            string date = CurrentDate.Month + "월 " + range.CalendarDay(frame.DayNumber) + "일";
            Box(story, glassCard, "ActivityDayStoryPanel");
            Box(growth, glassCard, "ActivityDayGrowthPanel");
            var inner = Inset(story, 12);
            Label(new Rect(inner.x, inner.y, inner.width, 25), activity.DisplayName,
                ActivityDayText(16, TextAnchor.MiddleCenter, true), "ActivityDayTitle");
            var actionImage = new Rect(inner.x, story.y + 41, inner.width, 118);
            bool enabled = GUI.enabled;
            GUI.enabled = enabled && CanUseActivityDayImage(frame.IsComplete);
            if (Button(actionImage, "", GUIStyle.none,
                frame.IsComplete ? "ActivityDayImageAdvance" : "ActivityDayImageComplete"))
                QueueActivityDayImageAction(frame.IsComplete);
            bool canUseImage = GUI.enabled;
            GUI.enabled = enabled;
            DrawActivityPerformer(actionImage, activity, frame);
            if (canUseImage)
                SceneUiDrawing.DrawTexture(new Rect(actionImage.xMax - 19, actionImage.yMax - 19, 17, 17),
                    DialogueVisuals.NextTexture, ScaleMode.ScaleToFit, "ActivityDayImageNext");
            string narrative = frame.IsComplete ? ResultTextAt(resultActivitySlot, activity) : activity.Description;
            var narrativeRect = new Rect(inner.x, story.y + 166, inner.width, 60);
            var narrativeStyle = ActivityDayText(12);
            while (narrativeStyle.fontSize > 11 && narrativeStyle.CalcHeight(new GUIContent(narrative), narrativeRect.width) > narrativeRect.height)
                narrativeStyle.fontSize--;
            Label(narrativeRect, narrative, narrativeStyle, "ActivityDayNarrative");
            DrawActivityDayGrowth(Inset(growth, 14), receipt, range, frame);

            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(story)); resultPanelRects.Add(ScreenRect(growth));
                PresentedActivityDayNumber = frame.DayNumber; PresentedActivityDayCount = range.DayCount;
                PresentedActivityDate = date; PresentedActivityResultText = narrative;
                SettlementDrawCount++;
            }
        }

        private bool CanUseActivityDayImage(bool complete)
        {
            if (IsSaveBlocked || IsScreenTransitioning || IsDemoModalOpen || ShouldPresentTrustNotice || IsChiefGuideInputLocked)
                return false;
            if (!complete) return IsGrowthAnimationPlaying;
            // A click used to finish the animation cannot also advance the itinerary.
            if (CurrentResultAnimationElapsed < CurrentResultAnimationDuration + .18) return false;
            if (CanAdvanceActivity) return true;
            var host = CoreHost;
            return IsResultReviewComplete && (IsCalendarComplete || host == null || !host.IsScheduleEnabled ||
                host.CanAdvanceCalendar || host.PendingSchedule.Status == LifeCoreScheduleStatus.Due);
        }

        private void QueueActivityDayImageAction(bool complete)
        {
            if (!CanUseActivityDayImage(complete)) return;
            if (!complete) { Queue(() => CompleteActivityDayPresentation()); return; }
            HalfMonthPlan expected = plan;
            if (CanAdvanceActivity)
            { int next = settlement.NextSlotIndex; QueueActivityResult(() => AdvanceActivity(expected, next)); }
            else QueueView(() => { if (IsCalendarComplete) CancelSchedule(); else ContinueAfterResults(expected); });
        }

        private void DrawActivityDayGrowth(Rect area, PlanXpReceipt receipt, ActivityDayRange range, ActivityDayFrame frame)
        {
            int totalShown = 0;
            foreach (var change in receipt.StatChanges)
                totalShown += ActivityDayPresentation.CumulativeXp(change.AwardedXp, frame.ElapsedDays, range.DayCount);
            if (Event.current.type == EventType.Repaint)
            { PresentedActivityCumulativeXp = totalShown; presentedActivityXp.Clear(); }
            Label(new Rect(area.x, area.y, area.width * .57f, 24), "획득 경험치", ActivityDayText(13, TextAnchor.MiddleLeft, true), "ActivityDayXpHeading");
            Label(new Rect(area.x + area.width * .57f, area.y, area.width * .43f, 24), totalShown + " / " + receipt.TotalAwardedXp + " XP",
                ActivityDayText(15, TextAnchor.MiddleRight, true, true), "ActivityDayTotalXp");
            float rowHeight = Mathf.Min(55, (area.height - 34) / Mathf.Max(1, receipt.StatChanges.Count));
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
                float y = area.y + 34 + i * rowHeight;
                string value = !endpointMatches || change.BeforeValue == shown.Value ? shown.Value.ToString() : change.BeforeValue + " → " + shown.Value;
                Label(new Rect(area.x, y, area.width * .71f, 21), StatLabel(change.StatId) + "  " + value,
                    ActivityDayText(14, TextAnchor.MiddleLeft, true), "ActivityDayStatValue");
                Label(new Rect(area.x + area.width * .71f, y, area.width * .29f, 21), "+" + awarded + " XP",
                    ActivityDayText(12, TextAnchor.MiddleRight, false, true), "ActivityDayStatXp");
                var bar = new Rect(area.x, y + 25, area.width, 6);
                Box(bar, activityDayTrack, "ActivityDayXpTrack");
                float fraction = shown.IsAtCap ? 1 : (float)shown.XpIntoCurrentValue / shown.XpToNextValue;
                if (fraction > 0) Box(new Rect(bar.x, bar.y, bar.width * fraction, bar.height), activityDayFill, "ActivityDayXpFill");
                string progress = shown.IsAtCap ? "MAX" : shown.XpIntoCurrentValue + " / " + shown.XpToNextValue;
                Label(new Rect(area.x, y + 34, area.width, 15), progress, ActivityDayText(10, TextAnchor.MiddleRight), "ActivityDayStatProgress");
                if (Event.current.type == EventType.Repaint)
                {
                    presentedActivityXp[change.StatId] = awarded;
                    presentedStats[change.StatId] = shown.Value + (shown.IsAtCap ? 0 : fraction);
                }
            }
        }

        private void DrawActivityPerformer(Rect area, PlanActivityCard activity, ActivityDayFrame frame)
        {
            if (activityPerformerFrames == null)
            {
                var media = Resources.Load<ActivityPerformerMedia>("ActivityPerformerMedia");
                if (media != null && media.sheet != null && media.columns >= 3 && media.rows >= 3)
                {
                    activityPerformerFrames = new Sprite[media.columns * media.rows];
                    for (int row = 0; row < media.rows; row++) for (int column = 0; column < media.columns; column++)
                    {
                        int x = column * media.sheet.width / media.columns, y = row * media.sheet.height / media.rows;
                        int endX = (column + 1) * media.sheet.width / media.columns;
                        int endY = (row + 1) * media.sheet.height / media.rows;
                        activityPerformerFrames[row * media.columns + column] = Sprite.Create(media.sheet,
                            new Rect(x, y, endX - x, endY - y), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
                    }
                }
                else activityPerformerFrames = Array.Empty<Sprite>();
            }
            if (activityPerformerFrames.Length == 0) return;
            var config = Resources.Load<ActivityPerformerMedia>("ActivityPerformerMedia");
            int columnIndex = activity.ModeId.Value == "TRAIN_SELF" ? 0 : 2;
            int rowIndex = frame.IsComplete ? 2 : (int)(frame.ElapsedDays * 5) % 3;
            Sprite sprite = activityPerformerFrames[rowIndex * config.columns + columnIndex];
            float bounce = frame.IsComplete ? 0 : Mathf.Sin((float)frame.ElapsedDays * 7) * 3;
            area.y += bounce;
            SceneUiDrawing.DrawSprite(area, sprite, ScaleMode.ScaleToFit, "ActivityDayPerformer");
            if (Event.current.type == EventType.Repaint) LastActivityMediaRect = ScreenRect(area);
        }

        private void ReleaseActivityDayVisuals()
        {
            if (activityPerformerFrames != null)
                foreach (var sprite in activityPerformerFrames) if (sprite != null) Destroy(sprite);
            activityPerformerFrames = null;
            activityDayTrack = activityDayFill = null;
        }
    }
}
