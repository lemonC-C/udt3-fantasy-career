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
        private const double BirthdayResultAnimationDuration = 1.25;
        private BirthdayOccurrenceState birthdayResultOccurrence;
        private readonly List<BirthdayBonusTokenState> birthdayResultBonuses = new List<BirthdayBonusTokenState>();
        private double birthdayResultAnimationElapsed, birthdayResultLastTick = -1;

        public bool HasBirthdayActivityResults => birthdayResultOccurrence?.RewardsCommitted == true;
        public bool IsBirthdayResultAnimationPlaying => HasBirthdayActivityResults &&
            birthdayResultAnimationElapsed < BirthdayResultAnimationDuration;
        private float BirthdayResultAnimationProgress => Mathf.SmoothStep(0, 1,
            Mathf.Clamp01((float)(birthdayResultAnimationElapsed / BirthdayResultAnimationDuration)));
        private bool CanContinueBirthdayResults => HasBirthdayActivityResults &&
            birthdayResultAnimationElapsed >= BirthdayResultAnimationDuration + .18 &&
            !IsSaveBlocked && !IsScreenTransitioning && !DialogueReaderUI.ModalOpen &&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;

        // This view reads the completed occurrence. The birthday service owns all rewards.
        private void BeginBirthdayResultPresentation(BirthdayOccurrenceState occurrence)
        {
            ClearBirthdayResultPresentation();
            if (occurrence?.RewardsCommitted != true) return;
            birthdayResultOccurrence = occurrence;
            birthdayResultLastTick = Time.realtimeSinceStartupAsDouble;
            if (lifeRunState?.Birthdays?.BonusTokens == null) return;
            foreach (var token in lifeRunState.Birthdays.BonusTokens)
                if (token != null && token.OccurrenceId == occurrence.OccurrenceId &&
                    token.ValidHalfMonthOffset == occurrence.HalfMonthOffset + 1 && !token.Consumed &&
                    token.EligibleActivityIds?.Count > 0)
                    birthdayResultBonuses.Add(token);
        }

        private void ClearBirthdayResultPresentation()
        {
            birthdayResultOccurrence = null;
            birthdayResultBonuses.Clear();
            birthdayResultAnimationElapsed = 0;
            birthdayResultLastTick = -1;
        }

        private void TickBirthdayResultPresentation()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (HasBirthdayActivityResults && birthdayResultLastTick >= 0 &&
                !IsSaveBlocked && !IsScreenTransitioning && !DialogueReaderUI.ModalOpen &&
                FindAnyObjectByType<LifeMenuView>()?.IsOpen != true)
                birthdayResultAnimationElapsed += Math.Max(0, now - birthdayResultLastTick);
            birthdayResultLastTick = now;
        }

        private void DrawBirthdayActivityResults()
        {
            if (!HasBirthdayActivityResults) return;
            EnsureActivityDayStyles();
            if (activityAffinityFill == null)
            {
                activityAffinityFill = new GUIStyle { border = new RectOffset() };
                activityAffinityFill.normal.background = MakePresentationTexture(new Color32(242, 106, 141, 255), true, 4);
            }

            float width = Mathf.Min(760, viewWidth - 80), left = (viewWidth - width) * .5f;
            const float dateHeight = 32, gap = 8, descriptionHeight = 48;
            float leftWidth = (width - 10) * (49f / 75f);
            float mediaHeight = (leftWidth - 24) * 9f / 16f;
            float panelHeight = 12 + 25 + gap + mediaHeight + gap + descriptionHeight + 12;
            float top = (viewHeight - dateHeight - gap - panelHeight) * .5f;
            var datePanel = new Rect(left, top, width, dateHeight);
            var story = new Rect(left, datePanel.yMax + gap, leftWidth, panelHeight);
            var result = new Rect(story.xMax + 10, story.y, width - leftWidth - 10, panelHeight);
            Box(datePanel, glassCard, "BirthdayResultDatePanel");
            Label(Inset(datePanel, 3), birthdayResultOccurrence.BirthdayMonth + "월 " +
                birthdayResultOccurrence.BirthdayDay + "일 · 생일 축하 완료",
                ActivityDayText(19, TextAnchor.MiddleCenter, true), "BirthdayResultDate");
            Box(story, glassCard, "BirthdayResultStoryPanel");
            Box(result, glassCard, "BirthdayResultRewardPanel");

            var inner = Inset(story, 12);
            Label(new Rect(inner.x, inner.y, inner.width, 25), "생일 축하",
                ActivityDayText(16, TextAnchor.MiddleCenter, true), "BirthdayResultTitle");
            var media = new Rect(inner.x, inner.y + 25 + gap, inner.width, mediaHeight);
            Box(media, activityDayTrack, "BirthdayResultMediaFrame");
            var artwork = EventBackgroundCatalog.BirthdayResultOr(sceneBackgroundSprite);
            if (artwork != null)
                SceneUiDrawing.DrawSprite(media, artwork, ScaleMode.ScaleToFit, "BirthdayResultIllustration");
            const string description = "생일 축하를 마쳤습니다.\n피로 회복과 참석 NPC의 친밀도 변화를 확인하세요.";
            Label(new Rect(inner.x, media.yMax + gap, inner.width, descriptionHeight), description,
                ActivityDayText(12), "BirthdayResultDescription");
            DrawBirthdayResultRewards(Inset(result, 14));

            if (CanContinueBirthdayResults && BottomButton(default, "계속하기", primaryButton))
                Queue(() => DismissBirthdayRewards());

            if (Event.current.type == EventType.Repaint)
            {
                resultPanelRects.Add(ScreenRect(story));
                resultPanelRects.Add(ScreenRect(result));
                LastActivityMediaRect = ScreenRect(media);
                PresentedActivityResultText = description;
                PresentedActivityDescription = description;
                PresentedResultAnimationProgress = BirthdayResultAnimationProgress;
                SettlementDrawCount++;
            }
        }

        private void DrawBirthdayResultRewards(Rect area)
        {
            Label(new Rect(area.x, area.y, area.width, 24), "생일 축하 결과",
                ActivityDayText(15, TextAnchor.MiddleLeft, true), "BirthdayResultHeading");

            int before = birthdayResultOccurrence.FatigueBefore;
            int live = lifeRunState?.PlayerState?.Fatigue ?? 0;
            int maximum = Mathf.Max(Mathf.Max(before, live), configuredResources == null ? 100 : configuredResources.FatigueMaximum);
            var fatigue = ActivityResultGaugePresentation.At(before, 0, live, Mathf.Max(1, maximum), BirthdayResultAnimationProgress);
            var fatigueArea = new Rect(area.x, area.y + 32, area.width, 54);
            DrawBirthdayCompactResultGauge(fatigueArea, "피로", fatigue, activityDayFill, "BirthdayResultFatigue");
            string fatigueDetail = fatigue.IsCurrentEndpoint
                ? Mathf.Max(0, -fatigue.ShownDelta) + " 감소"
                : "현재 피로를 표시합니다.";
            Label(new Rect(fatigueArea.x, fatigueArea.y + 35, fatigueArea.width, 16), fatigueDetail,
                ActivityDayText(10), "BirthdayResultFatigueDetail");

            float bonusHeight = birthdayResultBonuses.Count == 0 ? 0 : 23 + birthdayResultBonuses.Count * 17;
            float bonusY = area.yMax - bonusHeight;
            float affinityY = area.y + 119;
            var attendees = birthdayResultOccurrence.Attendees;
            int npcCount = 0;
            if (attendees != null)
                foreach (var attendee in attendees)
                    if (attendee != null && !attendee.IsFriend) npcCount++;
            if (npcCount > 0)
                Label(new Rect(area.x, area.y + 95, area.width, 18), "참석 NPC 친밀도",
                    ActivityDayText(12, TextAnchor.MiddleLeft, true), "BirthdayResultAffinityHeading");
            float rowHeight = Mathf.Min(35, (bonusY - (bonusHeight > 0 ? 10 : 0) - affinityY) / Mathf.Max(1, npcCount));
            int rowIndex = 0;
            if (attendees != null)
                foreach (var attendee in attendees)
                {
                    // Fixed friends still receive their rewards; this panel lists only NPC guests.
                    if (attendee == null || attendee.IsFriend) continue;
                    int after = attendee.AffinityBefore + attendee.AffinityDelta;
                    int current = lifeRunState?.RelationStates?.Find(attendee.ParticipantId)?.Familiarity ?? after;
                    var affinity = ActivityResultGaugePresentation.At(attendee.AffinityBefore, after, current, 100, BirthdayResultAnimationProgress);
                    DrawBirthdayCompactResultGauge(new Rect(area.x, affinityY + rowIndex * rowHeight, area.width, rowHeight),
                        BirthdayResultParticipantName(attendee.ParticipantId), affinity, activityAffinityFill,
                        "BirthdayResultAffinity" + rowIndex, true);
                    rowIndex++;
                }

            if (birthdayResultBonuses.Count == 0) return;
            Box(new Rect(area.x, bonusY - 4, area.width, 1), activityDayTrack, "BirthdayResultBonusDivider");
            Label(new Rect(area.x, bonusY, area.width, 18), "다음 반달 보너스",
                ActivityDayText(12, TextAnchor.MiddleLeft, true), "BirthdayResultBonusHeading");
            for (int i = 0; i < birthdayResultBonuses.Count; i++)
            {
                var token = birthdayResultBonuses[i];
                string mode = token.ModeId == "WORK" ? "일하기 임금" : "배우기 XP";
                string text = BirthdayResultParticipantName(token.NpcId) + " · " + mode + " +" + token.Percent + "% · 1회";
                Label(new Rect(area.x, bonusY + 23 + i * 17, area.width, 17), text,
                    ActivityDayText(10, TextAnchor.MiddleLeft, false, true), "BirthdayResultBonus" + i);
            }
        }

        private void DrawBirthdayCompactResultGauge(Rect area, string heading, ActivityResultGaugeFrame frame,
            GUIStyle fill, string caller, bool showGain = false)
        {
            string value = frame.IsCurrentEndpoint ? frame.BeforeValue + " → " + frame.CurrentValue : frame.CurrentValue.ToString();
            if (showGain && frame.IsCurrentEndpoint) value += " (+" + Mathf.Max(0, frame.ShownDelta) + ")";
            Label(new Rect(area.x, area.y, area.width * .42f, 18), heading,
                ActivityDayText(12, TextAnchor.MiddleLeft, true), caller + "Name");
            Label(new Rect(area.x + area.width * .42f, area.y, area.width * .58f, 18), value,
                ActivityDayText(12, TextAnchor.MiddleRight, true, true), caller + "Value");
            var track = new Rect(area.x, area.y + 21, area.width, 4);
            Box(track, activityDayTrack, caller + "Track");
            if (frame.Fraction > 0)
                Box(new Rect(track.x, track.y, track.width * frame.Fraction, track.height), fill, caller + "Fill");
        }

        private string BirthdayResultParticipantName(string participantId)
        {
            string friendActivity;
            switch (participantId)
            {
                case "FRIEND_URIYA": friendActivity = FriendRestPresentation.UriyaActivityId; break;
                case "FRIEND_DEBORAH": friendActivity = FriendRestPresentation.DeborahActivityId; break;
                case "FRIEND_TIMOTHY": friendActivity = FriendRestPresentation.TimothyActivityId; break;
                default: return TrustNpcName(participantId);
            }
            return FriendRestPresentation.Resolve(friendActivity, 0, 0, 0).FriendName;
        }
    }
}
