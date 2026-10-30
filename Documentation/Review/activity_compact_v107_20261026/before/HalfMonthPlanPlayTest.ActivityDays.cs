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
        private GUIStyle activityDayTrack, activityDayFill, activityDaySelected;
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
            activityDaySelected = new GUIStyle(card) { border = new RectOffset() };
            activityDaySelected.normal.background = MakePresentationTexture(GameUiPalette.Blue, true, 8);
        }

        private GUIStyle ActivityDayText(int size, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false,
            bool blue = false, bool white = false)
        {
            var style = new GUIStyle(body) { fontSize = size, alignment = anchor, wordWrap = true,
                padding = new RectOffset(), fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
            GameGuiTheme.SetTextColors(style, white ? Color.white : blue ? GameUiPalette.Blue : GameUiPalette.Navy);
            return style;
        }

        private static string ActivityDayVerb(string mode) => mode == "WORK" ? "일하기" : mode == "LEARN" ? "배우기" : "수련";

        private string ActivityDayLocation(PlanActivityCard activity)
        {
            if (activity.ModeId.Value == "TRAIN_SELF") return "훈련장";
            switch (activity.OwnerNpcId.Value)
            {
                case "NPC_HERBALIST": return "약방";
                case "NPC_BLACKSMITH": return "대장간";
                case "NPC_TAILOR": return "가죽 공방";
                case "NPC_STOREKEEPER": return "공동창고";
                case "NPC_MERCHANT": return "시장";
                case "NPC_INNKEEPER": return "여관";
                case "NPC_MUSICIAN": return "광장 무대";
                case "NPC_SCRIBE": return "도서관";
                case "NPC_GUARD": return "경비초소";
                case "NPC_INSTRUCTOR": return "훈련장";
                case "NPC_HUNTER": return "오두막";
                case "NPC_COACHMAN": return "마구간";
                default: return "";
            }
        }

        private void DrawActivityDayScreen(PlanActivityCard activity, PlanXpReceipt receipt)
        {
            EnsureActivityDayStyles();
            PageBody("활동 진행");
            var range = CurrentActivityDayRange;
            var frame = ActivityDayPresentation.FrameAt(CurrentResultAnimationElapsed, ActivityDaySecondsPerDay, range.DayCount);
            float width = Mathf.Min(1000, viewWidth - 64), left = (viewWidth - width) * .5f;
            float footerTop = GameFooterLayout.LogicalRect(viewWidth, viewHeight, 0, 1).y;
            float panelHeight = Mathf.Clamp(viewHeight * .40f, 230, 280);
            float panelY = footerTop - 14 - panelHeight;
            float leftWidth = (width - 12) * .57f;
            var story = new Rect(left, panelY, leftWidth, panelHeight);
            var growth = new Rect(story.xMax + 12, panelY, width - leftWidth - 12, panelHeight);
            DrawActivityDaySchedule(new Rect(left, 90, width, 40));
            DrawActivityPerformer(new Rect(story.center.x - 72, 143, 144, Mathf.Max(90, panelY - 149)), activity, frame);

            var dayPanel = new Rect(growth.x, 157, growth.width, Mathf.Min(83, panelY - 164));
            Box(dayPanel, glassCard, "ActivityDayDatePanel");
            string dayLabel = ActivityDayVerb(activity.ModeId.Value) + " " + frame.DayNumber + "일째";
            Label(new Rect(dayPanel.x + 12, dayPanel.y + 8, dayPanel.width - 24, 33), dayLabel,
                ActivityDayText(26, TextAnchor.MiddleCenter, true), "ActivityDayCounter");
            string date = CurrentDate.Month + "월 " + range.CalendarDay(frame.DayNumber) + "일";
            Label(new Rect(dayPanel.x + 12, dayPanel.y + 43, dayPanel.width - 24, 24),
                date + " · " + range.DayCount + "일 중 " + frame.DayNumber + "일",
                ActivityDayText(14, TextAnchor.MiddleCenter), "ActivityDayCalendarDate");

            Box(story, glassCard, "ActivityDayStoryPanel");
            Box(growth, glassCard, "ActivityDayGrowthPanel");
            var inner = Inset(story, 18);
            Label(new Rect(inner.x, inner.y, inner.width, 33), activity.DisplayName,
                ActivityDayText(21, TextAnchor.MiddleLeft, true), "ActivityDayTitle");
            string provider = activity.ModeId.Value == "LEARN" ? DemoCardSubtitle(activity) : "";
            string location = ActivityDayLocation(activity);
            Label(new Rect(inner.x, inner.y + 37, inner.width, 24),
                location + (string.IsNullOrEmpty(provider) ? "" : " · " + provider) + " · " +
                CurrentDate.Month + "월 " + range.StartDay + "~" + range.EndDay + "일",
                ActivityDayText(14, TextAnchor.MiddleLeft, false, true), "ActivityDayLocation");
            DrawActivityDayTicks(new Rect(inner.x, inner.y + 77, inner.width, 6), range, frame);
            string narrative = frame.IsComplete ? ResultTextAt(resultActivitySlot, activity) : activity.Description;
            Label(new Rect(inner.x, inner.y + 99, inner.width, Mathf.Max(44, inner.height - 137)), narrative,
                ActivityDayText(15), "ActivityDayNarrative");
            string status = frame.IsComplete ? range.DayCount + "일간의 활동을 마쳤습니다."
                : "하루하루 경험을 쌓고 있습니다.";
            Label(new Rect(inner.x, inner.yMax - 25, inner.width, 25), status,
                ActivityDayText(13), "ActivityDayStatus");
            DrawActivityDayGrowth(Inset(growth, 18), receipt, range, frame);

            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(story)); resultPanelRects.Add(ScreenRect(growth));
                PresentedActivityDayNumber = frame.DayNumber; PresentedActivityDayCount = range.DayCount;
                PresentedActivityDate = date; PresentedActivityResultText = narrative;
                SettlementDrawCount++;
            }
            if (!frame.IsComplete)
            {
                if (BottomButton(default, "빠르게 보기", quietButton, "ActivityDayActions"))
                    Queue(() => CompleteActivityDayPresentation());
            }
            else DrawResultActions(default, true);
        }

        private void DrawActivityDaySchedule(Rect area)
        {
            float width = (area.width - 9 * (plan.SlotCount - 1)) / plan.SlotCount;
            for (int i = 0; i < plan.SlotCount; i++)
            {
                var rect = new Rect(area.x + i * (width + 9), area.y, width, area.height);
                bool active = i == resultActivitySlot;
                Box(rect, active ? activityDaySelected : glassCard, "ActivityDayScheduleCard");
                Label(new Rect(rect.x + 8, rect.y + 3, rect.width - 16, rect.height - 6),
                    (i + 1) + ". " + PlanActivityName(i),
                    ActivityDayText(13, TextAnchor.MiddleCenter, active, false, active), "ActivityDayScheduleText");
            }
        }

        private void DrawActivityDayTicks(Rect area, ActivityDayRange range, ActivityDayFrame frame)
        {
            float width = (area.width - 5 * (range.DayCount - 1)) / range.DayCount;
            for (int i = 0; i < range.DayCount; i++)
            {
                var r = new Rect(area.x + i * (width + 5), area.y, width, area.height);
                Box(r, activityDayTrack, "ActivityDayTrack");
                float p = (float)Math.Max(0, Math.Min(1, frame.ElapsedDays - i));
                if (p > 0) Box(new Rect(r.x, r.y, r.width * p, r.height), activityDaySelected, "ActivityDayProgress");
            }
        }

        private void DrawActivityDayGrowth(Rect area, PlanXpReceipt receipt, ActivityDayRange range, ActivityDayFrame frame)
        {
            int totalShown = 0;
            foreach (var change in receipt.StatChanges)
                totalShown += ActivityDayPresentation.CumulativeXp(change.AwardedXp, frame.ElapsedDays, range.DayCount);
            if (Event.current.type == EventType.Repaint)
            { PresentedActivityCumulativeXp = totalShown; presentedActivityXp.Clear(); }
            Label(new Rect(area.x, area.y, area.width * .59f, 29), "누적 획득 경험치", ActivityDayText(15, TextAnchor.MiddleLeft, true), "ActivityDayXpHeading");
            Label(new Rect(area.x + area.width * .59f, area.y, area.width * .41f, 29), totalShown + " / " + receipt.TotalAwardedXp + " XP",
                ActivityDayText(18, TextAnchor.MiddleRight, true, true), "ActivityDayTotalXp");
            float rowHeight = Mathf.Min(66, (area.height - 40) / Mathf.Max(1, receipt.StatChanges.Count));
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
                float y = area.y + 40 + i * rowHeight;
                string value = !endpointMatches || change.BeforeValue == shown.Value ? shown.Value.ToString() : change.BeforeValue + " → " + shown.Value;
                Label(new Rect(area.x, y, area.width * .73f, 24), StatLabel(change.StatId) + "  " + value,
                    ActivityDayText(16, TextAnchor.MiddleLeft, true), "ActivityDayStatValue");
                Label(new Rect(area.x + area.width * .73f, y, area.width * .27f, 24), "+" + awarded + " XP",
                    ActivityDayText(14, TextAnchor.MiddleRight, false, true), "ActivityDayStatXp");
                var bar = new Rect(area.x, y + 29, area.width, 7);
                Box(bar, activityDayTrack, "ActivityDayXpTrack");
                float fraction = shown.IsAtCap ? 1 : (float)shown.XpIntoCurrentValue / shown.XpToNextValue;
                if (fraction > 0) Box(new Rect(bar.x, bar.y, bar.width * fraction, bar.height), activityDayFill, "ActivityDayXpFill");
                string progress = shown.IsAtCap ? "MAX" : shown.XpIntoCurrentValue + " / " + shown.XpToNextValue;
                Label(new Rect(area.x, y + 39, area.width, 18), progress, ActivityDayText(11, TextAnchor.MiddleRight), "ActivityDayStatProgress");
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
            DrawActivityAbilityIcon(new Rect(area.xMax + 4, area.center.y - 22, 44, 44), activity);
        }

        private void ReleaseActivityDayVisuals()
        {
            if (activityPerformerFrames != null)
                foreach (var sprite in activityPerformerFrames) if (sprite != null) Destroy(sprite);
            activityPerformerFrames = null;
            activityDayTrack = activityDayFill = activityDaySelected = null;
        }
    }
}
