using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [SerializeField, Min(1)] private float dialogueCharactersPerSecond = 28;
        [SerializeField, Min(1)] private float dialogueHoldSpeedMultiplier = 4;
        private string revealIdentity, revealText;
        private int[] revealElements = new int[0];
        private float revealCount;
        private double revealTime;
        private float revealHeldSeconds;

        private string FullVisitText()
        {
            if(IsExplorationRecoveryPending)return IsExplorationRecoveryDialogue ? ExplorationRecoveryText : null;
            if (HasTrustDialogueContent) return CurrentTrustDialogueLine.Text;
            if (IsChiefDialogueLineActive)
            {
                ReadChiefPresentationLine(out _, out string chiefText, out _);
                return chiefText;
            }
            if (!IsVisitPresentation || !IsVisitDialogueVisible || IsAwaitingRoutineSituation) return null;
            if (HasPendingVisitPrelude) return visitPrelude.CurrentLine.Text;
            if (visitGreeting != null) return visitGreeting.Lines[VisitDialogueLineIndex].Text;
            if (routineDialogue != null)
                return routineDialogue.CurrentNode.Kind == "Choice" ? null :
                    DialogueTextTokenResolver.Resolve(routineDialogue.CurrentLine?.Text ?? "", lifeRunState);
            return IsRoutineDialogueUnavailable ? RoutineUnavailableNotice : visitPreview?.CurrentText ?? "";
        }

        private void SyncVisitTextReveal()
        {
            string text = FullVisitText();
            string identity = VisitLineIdentity();
            if (text == revealText && identity == revealIdentity) return;
            revealIdentity = identity; revealText = text;
            revealElements = text == null ? new int[0] : StringInfo.ParseCombiningCharacters(text);
            revealCount = 0; revealTime = Time.realtimeSinceStartupAsDouble; revealHeldSeconds = 0;
            dialoguePointerSnapshot = null;
        }

        public bool IsVisitTextComplete
        {
            get { SyncVisitTextReveal(); return revealCount >= revealElements.Length; }
        }

        private void TickVisitTextReveal()
        {
            SyncVisitTextReveal();
            double now = Time.realtimeSinceStartupAsDouble;
            float delta = Mathf.Clamp((float)(now - revealTime), 0, .1f); revealTime = now;
            if (IsSaveBlocked || IsCoreInputLocked() || !IsDialogueInteractionReady || visitPurchaseOpen)
            { revealHeldSeconds = 0; return; }
            var touch = Touchscreen.current?.primaryTouch;
            bool touched = touch != null && touch.press.isPressed;
            bool held = Application.isFocused && (touched || Mouse.current != null && Mouse.current.leftButton.isPressed);
            Vector2 position = touched ? touch.position.ReadValue() : Mouse.current != null ? Mouse.current.position.ReadValue() : new Vector2(-1, -1);
            held &= position.x >= 0 && position.y >= 0 && position.x < Screen.width && position.y < Screen.height;
            StepVisitTextReveal(delta, held);
        }

        private void StepVisitTextReveal(float delta, bool held)
        {
            revealHeldSeconds = held ? revealHeldSeconds + delta : 0;
            float multiplier = held && revealHeldSeconds >= .25f ? Mathf.Max(1, dialogueHoldSpeedMultiplier) : 1;
            revealCount = Mathf.Min(revealElements.Length, revealCount + delta * Mathf.Max(1, dialogueCharactersPerSecond) * multiplier);
        }

        private string RevealVisitText(string text)
        {
            SyncVisitTextReveal();
            int count = Mathf.FloorToInt(revealCount);
            if (text != revealText || count >= revealElements.Length) return text;
            return text.Substring(0, revealElements[count]);
        }
    }
}
