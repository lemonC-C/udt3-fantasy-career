using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const string EconomyGuideEligibleTag = "TAG_UI_ECONOMY_GUIDE_V4_ELIGIBLE";
        public const string WorkGuideAcknowledgedTag = "TAG_UI_WORK_GUIDE_ACKNOWLEDGED";
        public const string WorkGuideCompletedTag = "TAG_UI_WORK_GUIDE_COMPLETED";
        public const string LearnGuideAcknowledgedTag = "TAG_UI_LEARN_GUIDE_ACKNOWLEDGED";
        public const string LearnGuideCompletedTag = "TAG_UI_LEARN_GUIDE_COMPLETED";
        public const string LessonGrantAcknowledgedTag = "TAG_UI_LEARNING_TRIAL_NOTICE_ACKNOWLEDGED";
        public const string EconomyFreeAcknowledgedTag = "TAG_UI_ECONOMY_FREE_SLOTS_ACKNOWLEDGED";
        private const string EconomyPlanTagPrefix = "TAG_UI_ECONOMY_GUIDE_PLAN_";
        [Serializable] private sealed class EconomyGuideContent
        {
            public int startHalfMonth, lessonGold;
            public string workModeId, learnModeId, workGuideText, learnGuideText,
                freeActivityGuide, lessonGoldReceiptId, lessonGoldText;
        }
        [NonSerialized] private EconomyGuideContent economyGuideContent;
        private EconomyGuideContent EconomyGuide
        {
            get
            {
                if(economyGuideContent != null) return economyGuideContent;
                var asset=Resources.Load<TextAsset>("FlowOnboarding/SecondHalfGuide");
                if(asset == null) throw new InvalidOperationException("생활 경제 가이드 자료가 없습니다.");
                var data=JsonUtility.FromJson<EconomyGuideContent>(asset.text);
                if(data == null || data.startHalfMonth < 1 || data.lessonGold <= 0 ||
                    catalog.FindMode(data.workModeId)==null || catalog.FindMode(data.learnModeId)==null ||
                    string.IsNullOrWhiteSpace(data.workGuideText) || string.IsNullOrWhiteSpace(data.learnGuideText) ||
                    string.IsNullOrWhiteSpace(data.freeActivityGuide) || string.IsNullOrWhiteSpace(data.lessonGoldText) ||
                    !PlanXpSettlement.ValidId(data.lessonGoldReceiptId))
                    throw new InvalidOperationException("생활 경제 가이드 내용을 확인해 주세요.");
                return economyGuideContent=data;
            }
        }
        private bool HasAvailableGuideWork
        {
            get
            {
                if(catalog != null) foreach(var activity in catalog.Cards)
                    if(activity.ModeId.Value == EconomyGuide.workModeId && IsActivityAvailable(activity.ActivityId.Value)) return true;
                return false;
            }
        }
        private bool IsEconomyGuideEligible => !IsChiefOnboardingPending &&
            ChiefGuideHasTag(EconomyGuideEligibleTag) && ChiefGuideHasTag(ChiefFreeGuideAcknowledgedTag) &&
            HalfMonthOffset >= EconomyGuide.startHalfMonth;
        // No invented visit evidence: an absence defers this guide until a real meeting opens work.
        public bool IsWorkGuidePending => IsEconomyGuideEligible &&
            !ChiefGuideHasTag(WorkGuideCompletedTag) && HasAvailableGuideWork;
        public bool IsLearnGuidePending => IsEconomyGuideEligible &&
            ChiefGuideHasTag(WorkGuideCompletedTag) && !ChiefGuideHasTag(LearnGuideCompletedTag);
        public bool IsEconomyFreePopupOpen => IsEconomyGuideEligible &&
            ChiefGuideHasTag(LearnGuideCompletedTag) && !ChiefGuideHasTag(EconomyFreeAcknowledgedTag);
        public bool IsLessonGrantPopupOpen => IsLearnGuidePending &&
            ChiefGuideHasTag(EconomyGuide.lessonGoldReceiptId) && !ChiefGuideHasTag(LessonGrantAcknowledgedTag);
        private bool ChiefGuideStartsFromHome => IsChiefFirstGuidePending || IsWorkGuidePending;
        private string ActiveChiefGuideAcknowledgement => IsWorkGuidePending ? WorkGuideAcknowledgedTag :
            IsLearnGuidePending ? LearnGuideAcknowledgedTag :
            IsChiefFirstGuidePending ? ChiefFirstGuideAcknowledgedTag : ChiefSecondGuideAcknowledgedTag;
        private string ActiveChiefGuideCompletion => IsWorkGuidePending ? WorkGuideCompletedTag :
            IsLearnGuidePending ? LearnGuideCompletedTag :
            IsChiefFirstGuidePending ? ChiefFirstGuideCompleteTag : ChiefSecondGuideCompleteTag;

        private bool IsWorkProviderVisit(string activityId)
        {
            var visit=catalog?.FindCard(activityId);
            if(visit == null || visit.ModeId.Value != "VISIT") return false;
            foreach(var work in catalog.Cards)
                if(work.ModeId.Value == "WORK" && work.RequiredEvidenceId.Value == activityId &&
                    work.OwnerNpcId.Value == visit.OwnerNpcId.Value) return true;
            return false;
        }
        private bool IsAllowedFirstGuideVisit(string activityId) =>
            !IsChiefGuidedSelectionPending || ChiefActiveGuideModeId != "VISIT" || IsWorkProviderVisit(activityId);

        private bool GrantLessonTrialOnEntry(string modeId)
        {
            if(!IsLearnGuidePending || modeId != EconomyGuide.learnModeId) return true;
            if(IsCoreInputLocked() || !CanEdit() || settlement != null || !activityPopupOpen) return false;
            if(ChiefGuideHasTag(EconomyGuide.lessonGoldReceiptId)) return true;
            if(!ReferenceEquals(player,lifeRunState.PlayerState) ||
                !OneTimeGoldGrant.TryApply(lifeRunState,EconomyGuide.lessonGoldReceiptId,EconomyGuide.lessonGold)) return false;
            chiefGuidePopupStarted=-1;
            return SaveLifeProgress("LEARNING_TRIAL_GOLD_GRANTED");
        }
    }
}
