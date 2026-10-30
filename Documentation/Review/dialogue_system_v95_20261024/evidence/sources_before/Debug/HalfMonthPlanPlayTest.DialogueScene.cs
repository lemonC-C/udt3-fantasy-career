using UnityEngine;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [SerializeField, Tooltip("생활 화면의 배경·메뉴·대화 등장 시간입니다. 게임 진행이나 저장 구조에는 영향을 주지 않습니다.")]
        private LifeTransitionSettings transitionSettings = new LifeTransitionSettings();
        public LifeTransitionSettings TransitionSettings => transitionSettings ?? (transitionSettings = new LifeTransitionSettings());
        private DialogueSceneTiming CurrentDialogueTiming => IsChiefDialogueScene
            ? TransitionSettings.chiefDialogue ?? (TransitionSettings.chiefDialogue = DialogueSceneTiming.Chief())
            : TransitionSettings.dialogue ?? (TransitionSettings.dialogue = DialogueSceneTiming.Default());
        private float CurrentDialogueExitDuration => CurrentDialogueTiming.ExitDuration;
        private double chiefEntryStart;
        private bool chiefExitPending;
        private bool visitExitBlackPresented;
        private bool IsChiefDialogueScene => PresentChiefOnboarding && chiefNodeId != null;
        private DialogueSceneFrame DialogueSceneFrame => visitExitAction != null
            ? DialogueScenePresentation.Exit(Time.realtimeSinceStartupAsDouble - visitExitStart, CurrentDialogueTiming)
            : DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble -
                (IsChiefDialogueScene ? chiefEntryStart : visitEntryStart), CurrentDialogueTiming);
        private bool IsChiefSceneReady => IsChiefDialogueScene && DialogueSceneFrame.CanInteract && !IsSaveBlocked;
        public bool IsDialogueSceneTransitioning => IsTrustHandoverOpen ? !TrustHandoverFrame.CanInteract :
            (IsChiefDialogueScene || IsVisitPresentation) && !DialogueSceneFrame.CanInteract;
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
                Time.realtimeSinceStartupAsDouble - visitExitStart >= CurrentDialogueExitDuration)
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
