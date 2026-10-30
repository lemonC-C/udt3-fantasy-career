using System;
using UnityEngine;
using UDT3.State;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Calendar advancement waits only for this encounter's recovery receipt. Earlier
        // pending affinity receipts retain the common toast's FIFO order; quest notices are not consumed.
        private AffinityGainReceipt PendingCombatRecoveryAffinity
        {
            get
            {
                var combat=lifeRunState?.CombatProgress;
                if(combat==null || combat.Phase!=CombatFlowPhase.AdvanceCalendar ||
                    !combat.FamiliarityGranted || combat.SourceHalfMonth!=HalfMonthOffset)return null;
                string source="COMBAT_RECOVERY:"+combat.BlueprintId+":"+combat.SourceHalfMonth;
                foreach(var gain in lifeRunState.TrustQuests.AffinityGains)
                    if(gain!=null && gain.SourceOccurrenceId==source && gain.ActualDelta>0 && !gain.FeedbackAcknowledged)return gain;
                return null;
            }
        }
        public bool HasPendingCombatRecoveryAffinity => PendingCombatRecoveryAffinity!=null;
        private bool CanPresentCombatRecoveryAffinity => HasPendingCombatRecoveryAffinity &&
            !enabled && gameObject.activeInHierarchy && !IsCoreInputLocked() &&
            !IsExplorationUnsettled && !HasPendingRoutineDialogue &&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true &&
            FindAnyObjectByType<FlowScreenFade>()?.IsBusy!=true;

        public void TickCombatRecoveryAffinityToast()
        {
            if(!CanPresentCombatRecoveryAffinity){ResetAffinityToast();return;}
            TickAffinityToast();
        }
        // Called inside DemoCombatFlow's active SceneUiRenderer scope. Do not open
        // another scope with this disabled component as its native UI owner.
        public void DrawCombatRecoveryAffinityToast()
        {
            if(!CanPresentCombatRecoveryAffinity || Event.current==null)return;
            if(Event.current.type==EventType.Layout)
            {
                Action command=pendingUiAction;
                pendingUiAction=null;
                command?.Invoke();
            }
            if(!CanPresentCombatRecoveryAffinity || IsSaveBlocked)return;
            var gain=PendingEventAffinityGain;
            if(gain==null)return;
            EnsureStyles();
            Rect viewport=LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,
                out viewScale,out Vector2 viewSize);
            viewWidth=viewSize.x;viewHeight=viewSize.y;viewOrigin=viewport.position;
            BeginChiefGuideFrame();buttonVisuals.Clear();
            Matrix4x4 oldMatrix=GUI.matrix;
            Color oldColor=GUI.color;
            bool oldEnabled=GUI.enabled;
            try
            {
                GUI.matrix=BaseViewMatrix();GUI.color=Color.white;GUI.enabled=true;
                DrawAffinityToast(gain);
            }
            finally {GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.enabled=oldEnabled;}
        }

        // The encounter owner persists its phase in the same checkpoint as this transition.
        public bool AdvanceAfterCombat(bool showDemoEnding=true)
        {
            var combat=lifeRunState?.CombatProgress;
            if(IsSaveBlocked || combat==null || combat.Phase!=CombatFlowPhase.AdvanceCalendar || HasPendingCombatRecoveryAffinity || HasPendingRoutineDialogue ||
                (CoreHost!=null && CoreHost.IsCoreActive) || progression==null ||
                combat.SourceHalfMonth!=HalfMonthOffset)return false;
            if(!progression.TryInterruptAndStartNextPlan(plan,out _))return false;
            if(CoreHost!=null && !CoreHost.ResetCoreVisit())
            { BlockLifeRestore("전투 후 사건 상태를 해제하지 못했습니다.");return false; }
            if(!combat.MarkCalendarAdvanced(HalfMonthOffset,showDemoEnding))return false;
            ResetEditingUi();ShowScreen(PlanScreen.Home);
            return SaveLifeProgress("COMBAT_HALF_MONTH_ADVANCED");
        }
    }
}

