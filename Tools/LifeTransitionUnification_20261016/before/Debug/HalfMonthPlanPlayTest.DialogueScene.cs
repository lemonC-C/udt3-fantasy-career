using UnityEngine;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private double chiefEntryStart;
        private bool chiefExitPending;
        private bool visitExitBlackPresented;
        private bool IsChiefDialogueScene => PresentChiefOnboarding && chiefNodeId != null;
        private DialogueSceneFrame DialogueSceneFrame => visitExitAction != null
            ? DialogueScenePresentation.Exit(Time.realtimeSinceStartupAsDouble - visitExitStart)
            : DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble -
                (IsChiefDialogueScene ? chiefEntryStart : visitEntryStart));
        private bool IsChiefSceneReady => IsChiefDialogueScene && DialogueSceneFrame.CanInteract && !IsSaveBlocked;
        public bool IsDialogueSceneTransitioning => (IsChiefDialogueScene || IsVisitPresentation) && !DialogueSceneFrame.CanInteract;
        public float PresentedDialogueDimAlpha { get; private set; }
        public float PresentedDialogueBlackAlpha { get; private set; }
        public float PresentedDialogueContentAlpha { get; private set; }

        private void ObserveDialogueScene(DialogueSceneFrame frame)
        {
            if (Event.current.type != EventType.Repaint) return;
            PresentedDialogueDimAlpha = frame.DimAlpha;
            PresentedDialogueBlackAlpha = frame.BlackAlpha;
            PresentedDialogueContentAlpha = frame.ContentAlpha;
            if (visitExitAction != null && frame.BlackAlpha >= .999f &&
                Time.realtimeSinceStartupAsDouble - visitExitStart >= DialogueScenePresentation.ExitDuration)
                visitExitBlackPresented = true;
        }

        private void DrawFullChiefOnboarding()
        {
            var frame = DialogueSceneFrame;
            ObserveDialogueScene(frame);
            GUI.matrix = Matrix4x4.identity;
            BlackOverlay(frame.DimAlpha);
            GUI.matrix = BaseViewMatrix();
            GUI.color = new Color(1, 1, 1, frame.ContentAlpha);
            bool before = GUI.enabled;
            GUI.enabled = before && frame.CanInteract;
            if (frame.ContentAlpha > 0) DrawChiefOnboarding();
            GUI.enabled = before;
            GUI.matrix = Matrix4x4.identity;
            GUI.color = Color.white;
            BlackOverlay(frame.BlackAlpha);
        }
    }
}
