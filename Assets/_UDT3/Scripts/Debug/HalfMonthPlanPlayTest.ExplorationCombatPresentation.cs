using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private MemoryCombatPlayTest explorationCombatView;
        private object explorationCombatOwnerState;
        public MemoryCombatPlayTest ExplorationCombatView => explorationCombatView;
        private bool CanPresentExplorationCombat => isActiveAndEnabled && !IsCoreInputLocked() &&
            currentScreen == PlanScreen.Exploration && (lifeRunState?.ExplorationProgress?.InCombat == true || lifeRunState?.ExplorationProgress?.EncounterPending == true);
        private bool OwnsExplorationCombatPresentation => CanPresentExplorationCombat &&
            explorationCombatView != null && explorationCombatView.isActiveAndEnabled;

        private void TickExplorationCombatPresentation()
        {
            var state = lifeRunState?.ExplorationProgress;
            if (currentScreen != PlanScreen.Exploration || (state?.InCombat != true && state?.EncounterPending != true))
            {
                ReleaseExplorationCombatPresentation(); return;
            }
            if (explorationCombatView != null && !ReferenceEquals(explorationCombatOwnerState, state))
                ReleaseExplorationCombatPresentation();
            if (!CanPresentExplorationCombat)
            {
                if (explorationCombatView != null) explorationCombatView.enabled = false;
                return;
            }
            if (explorationCombatView == null)
            {
                GameObject root = null;
                try
                {
                    var displayRun=lifeRunState;
                    if(state.EncounterPending)
                    {
                        if(!RunStateJsonSerializer.TrySerialize(lifeRunState,out var snapshot) || !RunStateJsonSerializer.TryDeserialize(snapshot,out displayRun))
                            throw new InvalidOperationException("조우 화면의 읽기 전용 사본을 만들지 못했습니다.");
                        if(!ExplorationSlotSession.BeginCombat(displayRun,out _,out string previewReason))throw new InvalidOperationException(previewReason);
                        if(displayRun.ExplorationProgress.IsFinished){ChooseExplorationEncounter(true);return;}
                    }
                    if (!ExplorationSlotSession.RestoreCombat(displayRun, out var restored, out string reason))
                        throw new InvalidOperationException(reason);
                    root = new GameObject("Exploration Combat · 공통 전투 화면");
                    root.SetActive(false); root.transform.SetParent(transform, false);
                    explorationCombatView = root.AddComponent<MemoryCombatPlayTest>();
                    explorationCombatOwnerState = state;
                    explorationCombatView.ConfigureForExploration(CombatEncounterDefinition.FromJson(displayRun.ExplorationProgress.definitionJson),
                        restored, player.PlayerName, typography, sceneUi, () => CanPresentExplorationCombat,
                        RestoreExplorationCombatPresentation, CommitExplorationPresentationDecision,
                        AdvanceExplorationPresentationTurn, CompleteExplorationCombatPresentation);
                    explorationCombatView.ConfigureExplorationControls(()=>lifeRunState?.ExplorationProgress?.EncounterPending==true,
                        ChooseExplorationEncounter,EscapeExplorationPresentationTurn);
                    root.SetActive(true);
                }
                catch (Exception error)
                {
                    if (root != null) Destroy(root);
                    explorationCombatView = null; explorationCombatOwnerState = null;
                    BlockLifeRestore("탐방 전투 화면을 복원하지 못했습니다. " + error.Message);
                }
                return;
            }
            explorationCombatView.enabled = true;
            if (!state.EncounterPending && !explorationCombatView.SynchronizeExplorationPresentation())
                BlockLifeRestore("저장된 탐방 전투와 화면을 일치시키지 못했습니다.");
        }

        private MemoryCombatSession RestoreExplorationCombatPresentation()
        {
            if (lifeRunState?.ExplorationProgress?.InCombat != true) return null;
            if (ExplorationSlotSession.RestoreCombat(lifeRunState, out var restored, out string reason)) return restored;
            BlockLifeRestore(reason); return null;
        }

        private bool ExplorationPresentationCommandReady => CanPresentExplorationCombat &&
            ReferenceEquals(explorationCombatOwnerState, lifeRunState.ExplorationProgress) &&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;

        private bool CommitExplorationPresentationDecision(int expectedTurn, CombatAxis axis, int cardIndex)
        {
            if (!ExplorationPresentationCommandReady ||
                !ExplorationSlotSession.RestoreCombat(lifeRunState, out var restored, out _) ||
                restored.TurnIndex != expectedTurn || restored.AwaitingAdvance) return false;
            if (!ExplorationSlotSession.DecideCombat(lifeRunState, expectedTurn, axis, cardIndex,
                out _, out string reason)) { feedback = reason; return false; }
            return SaveLifeProgress("EXPLORATION_COMBAT_DECISION");
        }

        private bool EscapeExplorationPresentationTurn(int expectedTurn)
        {
            if(!ExplorationPresentationCommandReady || IsSaveBlocked || !lifeRunState.ExplorationProgress.InCombat)return false;
            if(!ExplorationSlotSession.TryEscapeCombat(lifeRunState,expectedTurn,out _,out string reason)){feedback=reason;return false;}
            return SaveLifeProgress("EXPLORATION_COMBAT_ESCAPE_ATTEMPT");
        }
        private bool AdvanceExplorationPresentationTurn(int expectedTurn)
        {
            if (!ExplorationPresentationCommandReady ||
                !ExplorationSlotSession.RestoreCombat(lifeRunState, out var restored, out _) ||
                restored.TurnIndex != expectedTurn || !restored.AwaitingAdvance || restored.IsFinished) return false;
            if (!ExplorationSlotSession.AdvanceCombatTurn(lifeRunState, out string reason))
            { BlockLifeRestore(reason); return false; }
            return SaveLifeProgress("EXPLORATION_COMBAT_TURN");
        }

        private void CompleteExplorationCombatPresentation()
        {
            if (!ExplorationPresentationCommandReady || explorationCombatView == null ||
                !explorationCombatView.ShowingOutcome) return;
            if (!ExplorationSlotSession.CompleteCombat(lifeRunState, out string reason))
            { BlockLifeRestore(reason); return; }
            explorationCombatView.enabled = false;
            if(lifeRunState.ExplorationProgress.LastOutcome==CombatOutcome.Faint)
            {
                // Settlement persists the rescue notice; no extra field-result click is needed.
                FinishExplorationActivity();
                return;
            }
            SaveLifeProgress("EXPLORATION_COMBAT_COMPLETED");
        }

        private void ReleaseExplorationCombatPresentation()
        {
            if (explorationCombatView != null)
            {
                var root = explorationCombatView.gameObject; explorationCombatView.enabled = false;
                root.SetActive(false); Destroy(root);
            }
            explorationCombatView = null; explorationCombatOwnerState = null;
        }

        private DemoCombatContent explorationRecoveryContent;
        private ExplorationProgressState explorationRecoveryOwnerState;
        private double explorationRecoveryStarted=-1,explorationRecoveryNoticePresented=-1;
        public bool IsExplorationRecoveryPending => lifeRunState?.ExplorationProgress?.IsRecoveryPending==true;
        private bool IsExplorationRecoveryDialogue => IsExplorationRecoveryPending &&
            lifeRunState.ExplorationProgress.Phase==ExplorationPhase.RecoveryDialogue;
        private DialogueSceneFrame ExplorationRecoveryFrame => DialogueScenePresentation.Entry(
            Time.realtimeSinceStartupAsDouble-explorationRecoveryStarted,TransitionSettings.dialogue);
        private bool IsExplorationRecoveryInteractionReady => IsExplorationRecoveryPending &&
            currentScreen==PlanScreen.Exploration && explorationRecoveryStarted>=0 && ExplorationRecoveryFrame.CanInteract &&
            !IsCoreInputLocked() && !IsLocalPresentationBusy &&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true && FindAnyObjectByType<FlowScreenFade>()?.IsBusy!=true;
        private bool CanPresentExplorationRecoveryAffinity => isActiveAndEnabled && IsExplorationRecoveryInteractionReady &&
            lifeRunState.ExplorationProgress.Phase==ExplorationPhase.RecoveryAffinity;
        private string ExplorationRecoveryText => explorationRecoveryContent==null ? "" :
            IsExplorationRecoveryDialogue ? string.Join("\n",explorationRecoveryContent.recoveryLines) : explorationRecoveryContent.faintNotice;

        private bool EnsureExplorationRecoveryContent()
        {
            if(explorationRecoveryContent!=null)return true;
            try
            {
                var source=Resources.Load<TextAsset>("Combat/DemoFlow");
                var loaded=source==null ? null : JsonUtility.FromJson<DemoCombatContent>(source.text);
                if(loaded==null || loaded.recoveryNpcId!=ExplorationSlotSession.RecoveryNpcId ||
                    string.IsNullOrWhiteSpace(loaded.faintNotice) || loaded.recoveryLines==null || loaded.recoveryLines.Length==0)
                    throw new InvalidOperationException("확정된 구조 안내와 마르다 회복 대사가 필요합니다.");
                foreach(string line in loaded.recoveryLines)
                    if(string.IsNullOrWhiteSpace(line))throw new InvalidOperationException("회복 대사에 빈 문장이 있습니다.");
                explorationRecoveryContent=loaded;return true;
            }
            catch(Exception error){BlockLifeRestore("탐방 회복 원고를 읽지 못했습니다. "+error.Message);return false;}
        }
        private void SyncExplorationRecoveryPresentation()
        {
            if(!IsExplorationRecoveryPending){explorationRecoveryOwnerState=null;return;}
            if(ReferenceEquals(explorationRecoveryOwnerState,lifeRunState.ExplorationProgress))return;
            explorationRecoveryOwnerState=lifeRunState.ExplorationProgress;
            explorationRecoveryStarted=Time.realtimeSinceStartupAsDouble;
            explorationRecoveryNoticePresented=-1;dialoguePointerSnapshot=null;
        }
        private void TickExplorationRecovery()
        {
            if(!IsExplorationRecoveryPending)return;
            if(IsSaveBlocked || !EnsureExplorationRecoveryContent())return;
            currentScreen=PlanScreen.Exploration;
            SyncExplorationRecoveryPresentation();
            if(!IsExplorationRecoveryInteractionReady)
            {
                // Hidden time does not consume the notice's five visible seconds.
                explorationRecoveryNoticePresented=-1;return;
            }
            var phase=lifeRunState.ExplorationProgress.Phase;
            if(phase==ExplorationPhase.RecoveryAffinity && ExplorationSlotSession.CanFinishRecovery(lifeRunState))
                FinishExplorationRecovery();
            else if(phase==ExplorationPhase.RecoveryNotice && explorationRecoveryNoticePresented>=0 &&
                Time.realtimeSinceStartupAsDouble-explorationRecoveryNoticePresented>=5)
                AdvanceExplorationRecovery();
        }
        public bool AdvanceExplorationRecovery()
        {
            if(!IsExplorationRecoveryInteractionReady || !EnsureExplorationRecoveryContent())return false;
            var phase=lifeRunState.ExplorationProgress.Phase;
            bool changed;
            string reason;
            if(phase==ExplorationPhase.RecoveryNotice)
            {
                if(explorationRecoveryNoticePresented<0)return false;
                changed=ExplorationSlotSession.AdvanceRecoveryNotice(lifeRunState,out reason);
            }
            else if(phase==ExplorationPhase.RecoveryDialogue)
            {
                if(!IsVisitTextComplete)return false;
                changed=ExplorationSlotSession.CompleteRecoveryDialogue(lifeRunState,out reason);
            }
            else return false;
            if(!changed){feedback=reason;return false;}
            dialoguePointerSnapshot=null;
            return SaveLifeProgress("EXPLORATION_RECOVERY_ADVANCED");
        }
        public bool FinishExplorationRecovery()
        {
            if(IsCoreInputLocked() || !IsExplorationRecoveryPending || !ExplorationSlotSession.CanFinishRecovery(lifeRunState) ||
                progression==null || lifeRunState.ExplorationProgress.HalfMonthOffset!=HalfMonthOffset)return false;
            if(!ExplorationSlotSession.FinishRecovery(lifeRunState,out string reason))
            {BlockLifeRestore(reason);return false;}
            if(CoreHost?.Visit!=null && !CoreHost.ResetCoreVisit())
            {BlockLifeRestore("회복 후 사건 경계를 정리하지 못했습니다.");return false;}
            // Only this exploration slot ended. Keep the confirmed plan and its next-slot cursor.
            ShowScreen(PlanScreen.Results);ObserveResults();
            feedback=settlement!=null && settlement.IsComplete ?
                "여관에서 회복했습니다. 이번 반달의 활동 결과를 확인해 주세요." :
                "여관에서 회복했습니다. 이번 반달의 남은 활동을 이어갑니다.";
            return SaveLifeProgress("EXPLORATION_RECOVERY_COMPLETED");
        }
        private void DrawExplorationRecovery()
        {
            if(!EnsureExplorationRecoveryContent())return;
            SyncExplorationRecoveryPresentation();
            var frame=ExplorationRecoveryFrame;
            Matrix4x4 old=GUI.matrix;Color color=GUI.color;bool enabledBefore=GUI.enabled;
            try
            {
                GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
                if(lifeRunState.ExplorationProgress.Phase!=ExplorationPhase.RecoveryAffinity)BlackOverlay(frame.DimAlpha);
                GUI.matrix=BaseViewMatrix();GUI.color=new Color(1,1,1,frame.ContentAlpha);
                if(lifeRunState.ExplorationProgress.Phase==ExplorationPhase.RecoveryAffinity)
                {
                    if(sceneUi!=null)sceneUi.ContentOpacity=1;
                    DrawTrustNotices();
                }
                else if(IsExplorationRecoveryDialogue)
                {
                    var actor=FlowNpcActor.Find(ExplorationSlotSession.RecoveryNpcId);
                    var npc=GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(ExplorationSlotSession.RecoveryNpcId);
                    var portrait=actor?.portrait!=null ? actor.portrait : npc?.portraitSprite;
                    if(portrait!=null)SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),portrait,ScaleMode.ScaleToFit);
                    Rect panel=VisitTextPanel(false);Box(panel,UDT3.UI.DialogueVisuals.Surface);
                    DialogueVisuals.Header(panel,npc?.characterName??"마르다",section);
                    string shown=RevealVisitText(ExplorationRecoveryText);
                    Label(new Rect(panel.x+20,panel.y+44,panel.width-78,panel.height-58),shown,
                        new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)){font=typography.StoryFont,fontSize=13,wordWrap=true,alignment=TextAnchor.MiddleLeft});
                    DrawVisitNextHint(new Rect(panel.xMax-130,panel.yMax-52,110,36));
                    if(Event.current.type==EventType.Repaint)PresentedActivityResultText=shown;
                }
                else
                {
                    float width=Mathf.Min(620,viewWidth-48);
                    Rect panel=new Rect((viewWidth-width)*.5f,(viewHeight-60)*.5f,width,60);
                    using(SceneUiRenderer.Current?.PanelScope(panel,card,"ExplorationRecoveryNotice"))
                    {
                        if(SceneUiRenderer.Current==null)Box(panel,card);
                        Label(Inset(panel,12),ExplorationRecoveryText,new GUIStyle(centeredBody){fontSize=20,wordWrap=false});
                    }
                    if(Event.current.type==EventType.Repaint && frame.CanInteract && explorationRecoveryNoticePresented<0)
                        explorationRecoveryNoticePresented=Time.realtimeSinceStartupAsDouble;
                }
                GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;BlackOverlay(frame.BlackAlpha);
            }
            finally{GUI.matrix=old;GUI.color=color;GUI.enabled=enabledBefore;}
        }
    }
}
