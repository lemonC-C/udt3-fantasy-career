using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [SerializeField, Min(1)] private float dialogueCharactersPerSecond = 28;
        private string revealIdentity, revealText;
        private int[] revealElements = new int[0];
        private float revealCount;
        private double revealTime;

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
            if(text!=null)text=CleanLifeQuote(text);
            string identity = VisitLineIdentity();
            if (text == revealText && identity == revealIdentity) return;
            revealIdentity = identity; revealText = text;
            revealElements = text == null ? new int[0] : StringInfo.ParseCombiningCharacters(text);
            revealCount = 0; revealTime = Time.realtimeSinceStartupAsDouble;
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
            if (IsSaveBlocked || IsCoreInputLocked() || !IsDialogueInteractionReady || visitPurchaseOpen || UDT3.UI.DialogueReaderUI.ModalOpen)return;
            StepVisitTextReveal(delta,false);
        }
        private void StepVisitTextReveal(float delta, bool held)
        {
            revealCount=Mathf.Min(revealElements.Length,revealCount+Mathf.Max(0,delta)*Mathf.Max(1,dialogueCharactersPerSecond));
        }
        private void CompleteLifeReader(){SyncVisitTextReveal();revealCount=revealElements.Length;}

        private string RevealVisitText(string text)
        {
            text=CleanLifeQuote(text);
            SyncVisitTextReveal();
            int count = Mathf.FloorToInt(revealCount);
            if (text != revealText || count >= revealElements.Length) return text;
            return text.Substring(0, revealElements[count]);
        }
    }
}
