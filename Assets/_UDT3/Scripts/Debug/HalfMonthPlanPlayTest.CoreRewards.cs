using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private const double CoreXpResultDuration = 1.25;
        private static readonly string[][] CoreXpResultStats =
        {
            new[] { "STAT_STAMINA", "STAT_AGILITY", "STAT_CRAFT" },
            new[] { "STAT_KNOWLEDGE", "STAT_OBSERVATION", "STAT_INTUITION" },
            new[] { "STAT_EMPATHY", "STAT_LEADERSHIP", "STAT_CREATIVITY" }
        };
        private static readonly string[] CoreXpResultHeadings = { "실행", "통찰", "연결" };
        private RunState coreXpPresentationRun;
        private CoreXpRewardReceipt coreXpPresentationReceipt, coreXpAcknowledgementAwaitingSave;
        private double coreXpResultElapsed, coreXpResultLastTick = -1;
        private readonly Dictionary<string, float> presentedCoreXpStats = new Dictionary<string, float>(StringComparer.Ordinal);

        // The runner has already committed the reward. This view never grants XP.
        public bool HasPendingCoreXpReward => lifeRunState?.CoreXpRewards?.PendingPresentation != null ||
            ReferenceEquals(coreXpPresentationRun, lifeRunState) && coreXpAcknowledgementAwaitingSave != null;
        public bool IsCoreXpRewardPresentationReady => HasPendingCoreXpReward && lifeRunState != null &&
            !lifeRunState.LifeCoreVisitActive && CoreHost?.IsCoreActive != true;
        public string CoreXpRewardEventId => CurrentCoreXpReward?.EventId ?? "";
        public int PresentedCoreXpRewardTotalXp { get; private set; }
        public long PresentedCoreXpRewardDiscardedXp { get; private set; }
        public int CoreXpRewardDrawCount { get; private set; }
        public Rect PresentedCoreXpRewardPanelRect { get; private set; }
        public Rect PresentedCoreXpRewardContinueRect { get; private set; }
        public bool IsCoreXpRewardAnimationPlaying => IsCoreXpRewardPresentationReady && coreXpResultElapsed < CoreXpResultDuration;
        public bool TryGetPresentedCoreXpProgress(string statId, out float valueWithProgress) =>
            presentedCoreXpStats.TryGetValue(statId, out valueWithProgress);

        private CoreXpRewardReceipt CurrentCoreXpReward =>
            ReferenceEquals(coreXpPresentationRun, lifeRunState) && coreXpAcknowledgementAwaitingSave != null
                ? coreXpAcknowledgementAwaitingSave : lifeRunState?.CoreXpRewards?.PendingPresentation;
        private bool CanContinueCoreXpReward => IsCoreXpRewardPresentationReady &&
            coreXpResultElapsed >= CoreXpResultDuration + .18 && !IsSaveBlocked && !IsScreenTransitioning &&
            !DialogueReaderUI.ModalOpen && FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;

        private void TickCoreXpRewardPresentation()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (!ReferenceEquals(coreXpPresentationRun, lifeRunState))
            {
                coreXpPresentationRun = lifeRunState;
                coreXpPresentationReceipt = coreXpAcknowledgementAwaitingSave = null;
                coreXpResultElapsed = 0;
                coreXpResultLastTick = -1;
                presentedCoreXpStats.Clear();
            }
            // The existing save-retry screen owns a failed checkpoint. Its success
            // releases the acknowledged receipt without replaying either handoff.
            if (coreXpAcknowledgementAwaitingSave != null && !IsSaveBlocked)
                coreXpAcknowledgementAwaitingSave = null;
            CoreXpRewardReceipt receipt = CurrentCoreXpReward;
            if (!ReferenceEquals(coreXpPresentationReceipt, receipt))
            {
                coreXpPresentationReceipt = receipt;
                coreXpResultElapsed = 0;
                coreXpResultLastTick = now;
                PresentedCoreXpRewardContinueRect = Rect.zero;
            }
            bool visible = IsCoreXpRewardPresentationReady && !IsSaveBlocked && !IsScreenTransitioning &&
                !DialogueReaderUI.ModalOpen && FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;
            if (visible && coreXpResultLastTick >= 0)
                coreXpResultElapsed += Math.Max(0, now - coreXpResultLastTick);
            coreXpResultLastTick = now;
        }

        public bool CompleteCoreXpRewardPresentation()
        {
            TickCoreXpRewardPresentation();
            if (!IsCoreXpRewardPresentationReady || IsSaveBlocked || IsScreenTransitioning) return false;
            coreXpResultElapsed = CoreXpResultDuration + .18;
            return true;
        }

        public bool ContinueCoreXpReward()
        {
            TickCoreXpRewardPresentation();
            if (!CanContinueCoreXpReward) return false;
            CoreXpRewardReceipt receipt = CurrentCoreXpReward;
            if (receipt == null || coreXpAcknowledgementAwaitingSave != null) return false;
            if (!CoreXpRewardService.TryAcknowledge(lifeRunState, receipt.EventId, out string reason))
            {
                feedback = string.IsNullOrEmpty(reason) ? "성장 결과를 확인하지 못했습니다." : reason;
                return false;
            }
            coreXpAcknowledgementAwaitingSave = receipt;
            if (!SaveLifeProgress("CORE_XP_RESULT_ACKNOWLEDGED")) return false;
            coreXpAcknowledgementAwaitingSave = null;
            coreXpPresentationReceipt = null;
            PresentedCoreXpRewardContinueRect = Rect.zero;
            // C01's combat and later Cores' calendar return retain their existing owners.
            return true;
        }

        private bool TryDrawCoreXpRewardPresentation()
        {
            TickCoreXpRewardPresentation();
            if (!IsCoreXpRewardPresentationReady) return false;
            CoreXpRewardReceipt receipt = CurrentCoreXpReward;
            if (receipt == null) return false;
            EnsureActivityDayStyles();
            Matrix4x4 matrix = GUI.matrix;
            Color color = GUI.color;
            bool enabledBefore = GUI.enabled;
            try
            {
                GUI.matrix = BaseViewMatrix();
                GUI.color = Color.white;
                if (sceneUi != null) sceneUi.ContentOpacity = 1;
                SceneUiDrawing.DrawTexture(new Rect(0, 0, viewWidth, viewHeight), overlayTexture,
                    ScaleMode.StretchToFill, "CoreXpResultDim");
                float width = Mathf.Min(760, viewWidth - 80);
                const float height = 350;
                var area = new Rect((viewWidth - width) * .5f, (viewHeight - height - 58) * .5f, width, height);
                Box(area, glassCard, "CoreXpResultPanel");
                Label(new Rect(area.x + 20, area.y + 16, area.width - 40, 25), "성장 결과",
                    ActivityDayText(20, TextAnchor.MiddleCenter, true), "CoreXpResultTitle");
                float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)(coreXpResultElapsed / CoreXpResultDuration)));
                int shownTotal = 0;
                long discardedTotal = 0;
                foreach (CoreXpRewardStatState change in receipt.StatChanges)
                {
                    shownTotal += Mathf.FloorToInt(change.AwardedXp * progress);
                    discardedTotal += change.DiscardedXp;
                }
                Label(new Rect(area.x + 20, area.y + 48, area.width - 40, 25),
                    "+" + shownTotal + " / " + receipt.TotalXp + " XP",
                    ActivityDayText(18, TextAnchor.MiddleCenter, true, true), "CoreXpResultTotal");
                float columnWidth = (area.width - 64) / 3;
                if (Event.current.type == EventType.Repaint) presentedCoreXpStats.Clear();
                for (int column = 0; column < 3; column++)
                {
                    float x = area.x + 24 + column * (columnWidth + 8);
                    Label(new Rect(x, area.y + 90, columnWidth, 24), CoreXpResultHeadings[column],
                        ActivityDayText(15, TextAnchor.MiddleCenter, true), "CoreXpResultGroup");
                    if (column > 0) Box(new Rect(x - 4, area.y + 94, 1, 224), activityDayTrack, "CoreXpResultDivider");
                    for (int row = 0; row < 3; row++)
                    {
                        string statId = CoreXpResultStats[column][row];
                        CoreXpRewardStatState change = null;
                        foreach (CoreXpRewardStatState item in receipt.StatChanges)
                            if (item.StatId == statId) { change = item; break; }
                        if (change == null) continue;
                        DrawCoreXpRewardStat(new Rect(x + 8, area.y + 124 + row * 67, columnWidth - 16, 60), change, progress);
                    }
                }
                if (discardedTotal > 0)
                    Label(new Rect(area.x + 20, area.yMax - 22, area.width - 40, 16),
                        "능력치 상한에 도달해 " + discardedTotal + " XP는 적용되지 않았습니다.",
                        ActivityDayText(10, TextAnchor.MiddleCenter), "CoreXpResultDiscarded");
                var next = new Rect(area.center.x - 105, area.yMax + 18, 210, 40);
                if (CanContinueCoreXpReward)
                {
                    GUI.enabled = enabledBefore;
                    if (BottomButton(next, "계속하기", button, "CoreXpResultContinue"))
                        Queue(() => ContinueCoreXpReward());
                }
                if (Event.current.type == EventType.Repaint)
                {
                    CoreXpRewardDrawCount++;
                    PresentedCoreXpRewardTotalXp = receipt.TotalXp;
                    PresentedCoreXpRewardDiscardedXp = discardedTotal;
                    PresentedCoreXpRewardPanelRect = ScreenRect(area);
                    PresentedCoreXpRewardContinueRect = CanContinueCoreXpReward ? ScreenRect(next) : Rect.zero;
                }
                return true;
            }
            finally { GUI.matrix = matrix; GUI.color = color; GUI.enabled = enabledBefore; }
        }

        private void DrawCoreXpRewardStat(Rect area, CoreXpRewardStatState change, float progress)
        {
            int awarded = Mathf.FloorToInt(change.AwardedXp * progress);
            var shown = StatGrowthCalculator.EvaluateFromProgress(change.BeforeValue, change.BeforeXp, awarded, player.GrowthProfile);
            string value = change.BeforeValue == shown.Value ? shown.Value.ToString() : change.BeforeValue + " → " + shown.Value;
            Label(new Rect(area.x, area.y, area.width, 21), StatLabel(change.StatId) + "  " + value,
                ActivityDayText(14, TextAnchor.MiddleLeft, true), "CoreXpResultStat");
            Label(new Rect(area.x, area.y + 22, area.width * .5f, 17), "+" + awarded + " XP",
                ActivityDayText(12, TextAnchor.MiddleLeft, false, true), "CoreXpResultAward");
            string text = shown.IsAtCap ? "MAX" : shown.XpIntoCurrentValue + " / " + shown.XpToNextValue;
            Label(new Rect(area.center.x, area.y + 22, area.width * .5f, 17), text,
                ActivityDayText(10, TextAnchor.MiddleRight), "CoreXpResultProgress");
            float fraction = shown.IsAtCap ? 1 : (float)shown.XpIntoCurrentValue / shown.XpToNextValue;
            var track = new Rect(area.x, area.y + 44, area.width, 7);
            Box(track, activityDayTrack, "CoreXpResultTrack");
            if (fraction > 0) Box(new Rect(track.x, track.y, track.width * fraction, track.height), activityDayFill, "CoreXpResultFill");
            if (Event.current.type == EventType.Repaint)
                presentedCoreXpStats[change.StatId] = shown.Value + (shown.IsAtCap ? 0 : fraction);
        }
    }
}
