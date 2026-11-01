using System;
using UnityEngine;
using UDT3.State;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private enum BirthdayVisualPhase { None, Entering, Dialogue, Results, Exiting }
        private BirthdayVisualPhase birthdayVisualPhase;
        private double birthdayVisualElapsed,birthdayVisualLastTick=-1;
        private bool birthdayEntryBlackPresented,birthdayExitBlackPresented,birthdayCalendarHandoff;
        private Sprite birthdayOutgoingBackground;
        private Texture2D birthdayOutgoingTexture;
        private BirthdayOccurrenceState PendingBirthdayResult => !birthdayCalendarHandoff && settlement?.IsComplete==true &&
            lifeRunState?.Birthdays?.FindAt(HalfMonthOffset)?.RewardsCommitted==true &&
            !BirthdayResultAcknowledged(lifeRunState.Birthdays.FindAt(HalfMonthOffset)) ? lifeRunState.Birthdays.FindAt(HalfMonthOffset) : null;
        private bool BirthdayResultAcknowledged(BirthdayOccurrenceState occurrence)=>occurrence!=null &&
            lifeRunState?.MemoryState?.ContainsGlobalTag("TAG_UI_BIRTHDAY_RESULTS_ACK_V1_"+occurrence.HalfMonthOffset)==true;
        public bool IsBirthdayTransitioning => birthdayVisualPhase==BirthdayVisualPhase.Entering || birthdayVisualPhase==BirthdayVisualPhase.Exiting;
        public string BirthdayVisualStage => birthdayVisualPhase.ToString();
        public double BirthdayTransitionElapsed => birthdayVisualElapsed;
        public bool BirthdayBackgroundActive => birthdayVisualPhase!=BirthdayVisualPhase.None &&
            (birthdayVisualPhase!=BirthdayVisualPhase.Entering || BirthdayScenePresentation.UsesBirthdayBackground(birthdayVisualElapsed));
        public float PresentedBirthdayBlackAlpha => birthdayVisualPhase==BirthdayVisualPhase.Entering ? BirthdayScenePresentation.Entry(birthdayVisualElapsed).BlackAlpha :
            birthdayVisualPhase==BirthdayVisualPhase.Exiting ? BirthdayScenePresentation.Exit(birthdayVisualElapsed).BlackAlpha : 0;
        public float PresentedBirthdayDimAlpha => birthdayVisualPhase==BirthdayVisualPhase.Entering ? BirthdayScenePresentation.Entry(birthdayVisualElapsed).DimAlpha :
            birthdayVisualPhase==BirthdayVisualPhase.Dialogue ? DialogueScenePresentation.BackgroundDimAlpha : birthdayVisualPhase==BirthdayVisualPhase.Results ?
            DialogueScenePresentation.BackgroundDimAlpha*(1-TransitionEase(birthdayVisualElapsed,.25f)) : 0;
        public float BirthdayUpperUiAlpha => IsBirthdayTransitioning ? 0 : 1;
        public Sprite ResolveBirthdayPresentationBackground(Sprite fallback)=>BirthdayBackgroundActive ? EventBackgroundCatalog.BirthdayOr(fallback) :
            birthdayOutgoingBackground!=null ? birthdayOutgoingBackground : fallback;
        private void BeginBirthdayEntrance()
        {
            if(birthdayVisualPhase!=BirthdayVisualPhase.None)return;
            birthdayOutgoingBackground=sceneBackgroundSprite;birthdayOutgoingTexture=backgroundImage;
            // A settled-result Continue may already have performed the normal outgoing fade.
            birthdayVisualElapsed=localPresentationBusy && localBlackAlpha>=.999f ? BirthdayScenePresentation.EntryFadeOutDuration : 0;
            birthdayVisualPhase=BirthdayVisualPhase.Entering;birthdayVisualLastTick=Time.realtimeSinceStartupAsDouble;
            birthdayEntryBlackPresented=birthdayExitBlackPresented=false;
            homePresentationStart=activityPresentationStart=visitResultFadeStart=-1;
            DialogueReaderUI.PauseAtChoice();
        }
        private void PauseBirthdayPresentationClock(){birthdayVisualLastTick=-1;birthdayResultLastTick=-1;}
        private void TickBirthdayVisualTransition()
        {
            double now=Time.realtimeSinceStartupAsDouble,delta=birthdayVisualLastTick<0 ? 0 : Math.Max(0,now-birthdayVisualLastTick);
            birthdayVisualLastTick=now;
            if(IsSaveBlocked || localPresentationBusy || FindAnyObjectByType<LifeMenuView>()?.IsOpen==true || DialogueReaderUI.ModalOpen)return;
            if(birthdayVisualPhase==BirthdayVisualPhase.Entering)
            {
                double next=birthdayVisualElapsed+delta;
                if(!birthdayEntryBlackPresented && next>=BirthdayScenePresentation.EntryFadeOutDuration)next=BirthdayScenePresentation.EntryFadeOutDuration;
                birthdayVisualElapsed=next;
                if(birthdayVisualElapsed>=BirthdayScenePresentation.EntryDuration)
                {
                    birthdayVisualElapsed=0;
                    if(lifeRunState.Birthdays.IsActive){birthdayVisualPhase=BirthdayVisualPhase.Dialogue;BuildBirthdayReader();}
                    else if(PendingBirthdayResult!=null){birthdayVisualPhase=BirthdayVisualPhase.Results;BeginBirthdayResultPresentation(PendingBirthdayResult);}
                }
            }
            else if(birthdayVisualPhase==BirthdayVisualPhase.Results)birthdayVisualElapsed+=delta;
            else if(birthdayVisualPhase==BirthdayVisualPhase.Exiting)
            {
                double next=birthdayVisualElapsed+delta;
                if(!birthdayExitBlackPresented && next>=BirthdayScenePresentation.ExitFadeOutDuration)next=BirthdayScenePresentation.ExitFadeOutDuration;
                birthdayVisualElapsed=next;
                if(birthdayVisualElapsed>=BirthdayScenePresentation.ExitDuration)FinishBirthdayExit();
            }
        }
        private void BeginBirthdayResults(BirthdayOccurrenceState occurrence)
        {
            birthdayVisualPhase=BirthdayVisualPhase.Results;birthdayVisualElapsed=0;birthdayVisualLastTick=Time.realtimeSinceStartupAsDouble;
            BeginBirthdayResultPresentation(occurrence);
        }
        private void FinishBirthdayExit()
        {
            int previousHalf=HalfMonthOffset;
            localBlackAlpha=1;birthdayCalendarHandoff=true;
            // The acknowledged celebration relinquishes its visual/input lock before
            // the final memory/world/finale boundary can choose its next owner.
            ClearBirthdayResultPresentation();birthdayRewardNotice=null;
            birthdayVisualPhase=BirthdayVisualPhase.None;birthdayVisualElapsed=0;birthdayVisualLastTick=-1;
            birthdayOutgoingBackground=null;birthdayOutgoingTexture=null;
            bool moved=lifeRunState?.CombatProgress?.Phase==CombatFlowPhase.AdvanceCalendar && lifeRunState.CombatProgress.SourceHalfMonth==HalfMonthOffset ?
                AdvanceAfterCombat(false) : IsCalendarComplete ? (GameReleaseProfile.IsFullAlpha?CompleteFullCalendar():CancelSchedule()) : StartNextPlan(plan);
            bool calendarChanged=HalfMonthOffset!=previousHalf;birthdayCalendarHandoff=false;
            if(moved || calendarChanged)
            {
                if(!IsOwnedLifeStory&&currentScreen==PlanScreen.Home)BeginHomePresentation();else localBlackAlpha=0;
            }
            else
            {
                localBlackAlpha=0;
                feedback="다음 화면으로 이동하지 못했습니다. 저장 상태를 확인한 뒤 다시 시도해 주세요.";
            }
        }
        private void DrawBirthdayBlack()
        {
            GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;BlackOverlay(PresentedBirthdayBlackAlpha);
            if(Event.current.type!=EventType.Repaint)return;
            if(birthdayVisualPhase==BirthdayVisualPhase.Entering && birthdayVisualElapsed>=BirthdayScenePresentation.EntryFadeOutDuration && PresentedBirthdayBlackAlpha>=.999f)birthdayEntryBlackPresented=true;
            if(birthdayVisualPhase==BirthdayVisualPhase.Exiting && birthdayVisualElapsed>=BirthdayScenePresentation.ExitFadeOutDuration && PresentedBirthdayBlackAlpha>=.999f)birthdayExitBlackPresented=true;
        }
    }
}
