using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private string dialoguePointerSnapshot;
        private bool dialoguePointerTouch;
        private int dialoguePointerTouchId;

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) { dialoguePointerSnapshot = null; }
        }

        private string CurrentDialoguePointerSnapshot()
        {
            if(IsCallbackPresentation)return null;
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
            TickCoreXpRewardPresentation();
            if (IsCoreXpRewardPresentationReady) { dialoguePointerSnapshot = null; return; }
            TickBirthdayPresentation();
            if (IsBirthdayPresentation) { dialoguePointerSnapshot = null; return; }
            TickWorldPresentation();
            if(IsWorldPresentation){dialoguePointerSnapshot=null;return;}
            TickFinalePresentation();
            if (IsFinalePresentation) { dialoguePointerSnapshot = null; return; }
            TickMemoryPresentation();
            if(IsMemorySupplyPresentation){dialoguePointerSnapshot=null;return;}
            TickCallbackPresentation();
            if(IsCallbackPresentation){dialoguePointerSnapshot=null;return;}
            TickReturnedCorePlan();
            TickActivityDayClock();
            TickExplorationActivity();
            TickChiefGuidePopup();
            TickVisitTextReveal();
            if(CurrentLifeChoiceKey()!=null||visitPurchaseOpen||IsAwaitingRoutineSituation)
                UDT3.UI.DialogueReaderUI.PauseAtChoice();
            if(TryShowAuthoredDialogue()){dialoguePointerSnapshot=null;return;}
            BindLifeReader();
            string snapshot = CurrentDialoguePointerSnapshot();
            if(UDT3.UI.DialogueReaderUI.BlocksPointer){dialoguePointerSnapshot=null;return;}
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
                bool wasComplete=IsVisitTextComplete;
                if(inside&&!wasComplete)CompleteLifeReader();
                dialoguePointerSnapshot = inside && wasComplete ? snapshot : null;
                dialoguePointerTouch = touchEvent;
                dialoguePointerTouchId = touchId;
            }
            if (!released) return;
            bool advance = inside && dialoguePointerSnapshot == snapshot && dialoguePointerTouch == touchEvent &&
                (!touchEvent || dialoguePointerTouchId == touchId);
            dialoguePointerSnapshot = null;
            if (advance)
            {
                AdvanceLifeReader();
            }
        }

        private bool IsDialogueInteractionReady =>
            !(UnityEngine.Object.FindAnyObjectByType<UDT3.UI.FlowScreenFade>()?.IsBusy ?? false) &&
            (IsExplorationRecoveryPending ? IsExplorationRecoveryInteractionReady : IsTrustHandoverOpen ? IsTrustDialogueInteractionReady :
             IsChiefDialogueLineActive ? IsChiefSceneReady && !IsCoreInputLocked() : IsVisitInteractionReady);


        private void AdvanceLifeReader(){
            if(CurrentDialoguePointerSnapshot()==null||!IsVisitTextComplete||UDT3.UI.DialogueReaderUI.ModalOpen)return;
            UDT3.UI.DialogueAdvanceAudio.Play();
            if(IsExplorationRecoveryPending)AdvanceExplorationRecovery();
            else if(IsTrustDialogueLineActive)AdvanceTrustHandoverDialogue();
            else if(IsChiefDialogueLineActive)AdvanceChiefOnboarding();
            else FinishVisitPresentation();
        }
        private void BindLifeReader(){
            string key=CurrentDialoguePointerSnapshot(),text=FullVisitText();if(key==null||text==null)return;
            string who="",npcId="";bool narration=true,player=false;
            if(IsExplorationRecoveryDialogue){who="마르다";narration=false;npcId=ExplorationSlotSession.RecoveryNpcId;}
            else if(HasTrustDialogueContent){var line=CurrentTrustDialogueLine;narration=line.IsNarration;who=narration?"":line.Speaker;player=!narration&&UDT3.UI.DialogueReaderUI.IsPlayerSpeaker(line.Speaker==ActiveTrustQuest.NpcName?ActiveTrustQuest.NpcId:null,line.Speaker,lifeRunState?.PlayerState?.PlayerName);if(!narration&&!player)npcId=ActiveTrustQuest.NpcId;}
            else if(IsChiefDialogueLineActive){ReadChiefPresentationLine(out who,out _,out narration);player=!narration&&UDT3.UI.DialogueReaderUI.IsPlayerSpeaker(who=="이드로"?"NPC_CHIEF":null,who,lifeRunState?.PlayerState?.PlayerName);if(!narration&&!player)npcId="NPC_CHIEF";}
            else {
                UDT3.Core.RoutineDialogueLine line=null;
                if(HasPendingVisitPrelude)line=visitPrelude.CurrentLine;
                else if(visitGreeting!=null)line=visitGreeting.Lines[VisitDialogueLineIndex];
                else if(routineDialogue!=null)line=routineDialogue.CurrentLine;
                if(line!=null){narration=line.SpeakerKind!="Dialogue";who=narration?"":line.SpeakerLabel;player=!narration&&UDT3.UI.DialogueReaderUI.IsPlayerSpeaker(line.SpeakerId,who,lifeRunState?.PlayerState?.PlayerName);if(!narration&&!player)npcId=line.SpeakerId;}
            }
            var media=UDT3.UI.DialogueReaderUI.FindPortraitMedia(npcId,GetComponentInParent<UDT3.UI.FlowSceneController>()?.npcMedia);
            var portrait=string.IsNullOrEmpty(npcId)?null:UDT3.UI.FlowNpcActor.Find(npcId)?.portrait??media?.portraitSprite;
            UDT3.UI.DialogueReaderUI.Bind(this,key,who,CleanLifeQuote(text),IsVisitTextComplete,IsDialogueInteractionReady&&!IsSaveBlocked,
                CompleteLifeReader,AdvanceLifeReader,VisitTextPanel(narration),new Vector2(viewWidth,viewHeight),player,npcId,portrait,media?.relationshipFaceCrop);
        }

        private void DrawVisitNextHint(Rect rect)
        {
            if (!IsVisitTextComplete) return;
            UDT3.UI.SceneUiDrawing.DrawTexture(new Rect(rect.xMax-22.4f,rect.yMax-22.4f,22.4f,22.4f),UDT3.UI.DialogueVisuals.NextTexture,ScaleMode.ScaleToFit,"DialogueNextChevron");
        }
    }
}
