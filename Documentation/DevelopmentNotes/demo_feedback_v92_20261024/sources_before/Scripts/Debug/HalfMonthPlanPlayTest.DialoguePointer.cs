using UnityEngine;
using UnityEngine.InputSystem;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private string dialoguePointerSnapshot;
        private bool dialoguePointerTouch;
        private int dialoguePointerTouchId;

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) { dialoguePointerSnapshot = null; revealHeldSeconds = 0; }
        }

        private string CurrentDialoguePointerSnapshot()
        {
            if(IsLocalPresentationBusy)return null;
            if (UnityEngine.Object.FindAnyObjectByType<UDT3.UI.FlowScreenFade>()?.IsBusy ?? false) return null;
            if(IsExplorationRecoveryPending)
                return IsExplorationRecoveryInteractionReady &&
                    lifeRunState.ExplorationProgress.Phase!=UDT3.State.ExplorationPhase.RecoveryAffinity &&
                    (IsExplorationRecoveryDialogue || explorationRecoveryNoticePresented>=0) ? VisitLineIdentity() : null;
            if (IsTrustHandoverOpen) return IsTrustDialogueLineActive && IsDialogueInteractionReady ? VisitLineIdentity() : null;
            if (IsChiefDialogueLineActive && IsDialogueInteractionReady) return VisitLineIdentity();
            if (!IsVisitPresentation || !IsVisitInteractionReady || IsCoreInputLocked() || IsAwaitingRoutineSituation || visitPurchaseOpen)
                return null;
            return VisitLineIdentity();
        }

        private string VisitLineIdentity()
        {
            if(IsExplorationRecoveryPending)return lifeRunState.ExplorationProgress.RecoveryOccurrenceId+":"+lifeRunState.ExplorationProgress.Phase;
            if (HasTrustDialogueContent) return "trust:"+handoverSessionId+":"+handoverNode+":"+handoverLine;
            if (IsChiefDialogueLineActive) return "chief:" + chiefNodeId + ":" + chiefLine;
            if (!IsVisitPresentation || IsAwaitingRoutineSituation) return null;
            string owner = HalfMonthOffset + ":" + resultActivitySlot + ":" + visitEntryStart;
            if (HasPendingVisitPrelude) return owner + ":prelude:" + visitPrelude.Progress.LineIndex;
            if (routineDialogue != null)
            {
                if (!routineDialogue.IsComplete && routineDialogue.CurrentNode.Kind == "Choice") return null;
                return owner + ":" + routineDialogue.Progress.NodeId + ":" + routineDialogue.Progress.LineIndex;
            }
            return owner + ":preview:" + VisitDialogueLineIndex;
        }

        // Arm only on a fresh press of a non-choice line. A choice's release cannot skip its reply.
        private void Update()
        {
            TickLifeTransitions();
            TickExplorationActivity();
            TickChiefGuidePopup();
            TickVisitTextReveal();
            if(TryShowAuthoredDialogue()){dialoguePointerSnapshot=null;return;}
            string snapshot = CurrentDialoguePointerSnapshot();
            if (snapshot == null || !Application.isFocused) { dialoguePointerSnapshot = null; return; }
            var touch = Touchscreen.current?.primaryTouch;
            bool touchEvent = touch != null && (touch.press.isPressed || touch.press.wasReleasedThisFrame);
            var mouse = Mouse.current;
            bool pressed = touchEvent ? touch.press.wasPressedThisFrame : mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool released = touchEvent ? touch.press.wasReleasedThisFrame : mouse != null && mouse.leftButton.wasReleasedThisFrame;
            Vector2 position = touchEvent ? touch.position.ReadValue() : mouse != null ? mouse.position.ReadValue() : new Vector2(-1, -1);
            ProcessDialoguePointer(pressed, released, touchEvent,
                touchEvent ? touch.touchId.ReadValue() : 0, position,
                touchEvent && touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled);
        }

        private void ProcessDialoguePointer(bool pressed, bool released, bool touchEvent, int touchId, Vector2 position, bool canceled)
        {
            string snapshot = CurrentDialoguePointerSnapshot();
            if (snapshot == null || canceled) { dialoguePointerSnapshot = null; return; }
            bool inside = position.x >= 0 && position.y >= 0 && position.x < Screen.width && position.y < Screen.height;
            if (pressed)
            {
                dialoguePointerSnapshot = inside && IsVisitTextComplete ? snapshot : null;
                dialoguePointerTouch = touchEvent;
                dialoguePointerTouchId = touchId;
            }
            if (!released) return;
            bool advance = inside && dialoguePointerSnapshot == snapshot && dialoguePointerTouch == touchEvent &&
                (!touchEvent || dialoguePointerTouchId == touchId);
            dialoguePointerSnapshot = null;
            if (advance)
            {
                UDT3.UI.DialogueAdvanceAudio.Play();
                if(IsExplorationRecoveryPending)AdvanceExplorationRecovery();
                else if (IsTrustDialogueLineActive) AdvanceTrustHandoverDialogue();
                else if (IsChiefDialogueLineActive) AdvanceChiefOnboarding();
                else FinishVisitPresentation();
            }
        }

        private bool IsDialogueInteractionReady =>
            !(UnityEngine.Object.FindAnyObjectByType<UDT3.UI.FlowScreenFade>()?.IsBusy ?? false) &&
            (IsExplorationRecoveryPending ? IsExplorationRecoveryInteractionReady : IsTrustHandoverOpen ? IsTrustDialogueInteractionReady :
             IsChiefDialogueLineActive ? IsChiefSceneReady && !IsCoreInputLocked() : IsVisitInteractionReady);

        private void DrawVisitNextHint(Rect rect)
        {
            if (!IsVisitTextComplete) return;
            Label(rect, "다음", new GUIStyle(body) { alignment = TextAnchor.MiddleCenter, fontSize = 14});
        }
    }
}
