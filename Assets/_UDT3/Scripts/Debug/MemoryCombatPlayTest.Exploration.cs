using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class MemoryCombatPlayTest
    {
        private bool explorationPresentation;
        private Func<bool> explorationCanPresent;
        private Func<MemoryCombatSession> explorationRestore;
        private Func<int, CombatAxis, int, bool> explorationDecide;
        private Func<int, bool> explorationAdvance;

        public bool IsExplorationPresentation => explorationPresentation;
        private bool ExplorationPresentationVisible => !explorationPresentation ||
            (explorationCanPresent != null && explorationCanPresent());
        private bool ExplorationPresentationInputBlocked => explorationPresentation &&
            (!ExplorationPresentationVisible || FindAnyObjectByType<LifeMenuView>()?.IsOpen == true);

        private void ResetExplorationPresentationBinding()
        {
            explorationPresentation = false; explorationCanPresent = null; explorationRestore = null;
            explorationDecide = null; explorationAdvance = null;
        }

        /// <summary>Reuses the battle visuals; the exploration owner alone commits decisions and resources.</summary>
        public void ConfigureForExploration(CombatEncounterDefinition definition, MemoryCombatSession restored,
            string playerName, GameTypography fonts, SceneUiRenderer renderer, Func<bool> canPresent,
            Func<MemoryCombatSession> restore, Func<int, CombatAxis, int, bool> decide,
            Func<int, bool> advance, Action completed)
        {
            if (definition == null || restored == null || !restored.UsesAxisSelection || canPresent == null ||
                restore == null || decide == null || advance == null || completed == null)
                throw new ArgumentException("탐방 전투 표시 연결을 확인해 주세요.");
            runMode = true; typography = fonts; sceneUi = renderer; typography.Validate();
            prototype = MemoryCombatPrototype.Load();
            enemyImage = Resources.Load<Texture2D>("CombatTests/SproutV05");
            if (enemyImage == null) throw new InvalidOperationException("전투 상대 이미지가 없습니다.");
            ConfigureForAudit(definition);
            explorationPresentation = true; explorationCanPresent = canPresent;
            explorationRestore = restore; explorationDecide = decide; explorationAdvance = advance;
            runCheckpoint = null; runCompleted = completed;
            session = restored; presentationCards = session.Cards;
            SetPlayerDisplayName(playerName);
            displayedComposure = session.Composure; displayedVigor = session.EnemyVigor;
            foreach (var receipt in session.Receipts)
                history.Add((receipt.TurnIndex + 1) + "턴 · " +
                    (receipt.ComposureLost > 0 ? "여유 -" + receipt.ComposureLost :
                        receipt.EnemyVigorLost > 0 ? "기세 -" + receipt.EnemyVigorLost : "변화 없음"));
            // No first-demo guide or demo ending is owned by this presentation.
            autoEndDemoAfterSeven = false; ResetCombatGuide(); BeginCombatEntrance();
            showingOutcome=session.IsFinished&&!session.AwaitingAdvance;
            ApplyExplorationPresentationOpacity();
        }

        private void ApplyExplorationPresentationOpacity()
        {
            // The battle owns its fades; do not multiply them by an outgoing life-menu fade.
            if (sceneUi != null && explorationPresentation && ExplorationPresentationVisible)
                sceneUi.ContentOpacity = 1;
        }

        private bool RefreshExplorationSession()
        {
            var restored = explorationRestore?.Invoke();
            if (restored == null) return false;
            session = restored; presentationCards = session.Cards;
            return true;
        }

        private bool TryCommitExplorationDecision(int expectedTurn, CombatAxis axis, int cardIndex,
            out CombatTurnReceipt receipt)
        {
            receipt = null;
            if (ExplorationPresentationInputBlocked || !explorationDecide(expectedTurn, axis, cardIndex))
                return false;
            if (!RefreshExplorationSession()) return false;
            receipt = session.LastReceipt;
            return receipt != null && receipt.TurnIndex == expectedTurn;
        }

        private bool AdvanceExplorationTurn()
        {
            if (ExplorationPresentationInputBlocked) return false;
            if (session.IsFinished)
            {
                showingOutcome = true; ResetPointer(); return true;
            }
            if (!explorationAdvance(session.TurnIndex) || !RefreshExplorationSession()) return false;
            selected = selectedTurn = -1; ResetReviewSelection(); ResetPointer(); return true;
        }

        private void DrawExplorationOutcome()
        {
            ConfirmButtonRect = default;
            Rect footer = GameFooterLayout.LogicalRect(size.x, size.y, 0, 1);
            float width = Mathf.Min(676, size.x - 64), height = Mathf.Min(220, footer.y - 106);
            Rect panelRect = new Rect((size.x - width) * .5f, (size.y - height) * .5f, width, height);
            Panel(panelRect);
            var outcome = prototype.OutcomeText(session.Outcome);
            FitLabel(new Rect(panelRect.x + 24, panelRect.y + 24, width - 48, 40), outcome.title,
                new GUIStyle(title) { alignment = TextAnchor.MiddleCenter });
            FitLabel(new Rect(panelRect.x + 24, panelRect.y + 96, width - 48, 32),
                "내 여유  " + session.Composure + "     ·     상대 기세  " + session.EnemyVigor, center);
            FitLabel(new Rect(panelRect.x + 24, panelRect.y + 144, width - 48, 32),
                "진행  " + session.CompletedTurnCount + "턴 · 사용한 기억  " + UsedMemoryCount +
                "장 / " + presentationCards.Count + "장", new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });
            AdvanceButtonRect = ScreenRect(footer);
            if (Button(footer, "계속하기", button)) runCompleted?.Invoke();
        }

        /// <summary>A failed disk write may already have committed the in-memory ledger; restore after retry.</summary>
        public bool SynchronizeExplorationPresentation()
        {
            if (!explorationPresentation || !ExplorationPresentationVisible) return false;
            ApplyExplorationPresentationOpacity();
            var restored = explorationRestore?.Invoke();
            if (restored == null) return false;
            if (session != null && restored.Receipts.Count == session.Receipts.Count &&
                restored.TurnIndex == session.TurnIndex && restored.AwaitingAdvance == session.AwaitingAdvance&&
                restored.IsFinished==session.IsFinished&&restored.Outcome==session.Outcome)
            {
                if(session.IsFinished&&!session.AwaitingAdvance)showingOutcome=true;
                return true;
            }
            session = restored; presentationCards = session.Cards;
            selected = selectedTurn = -1; ResetReviewSelection(); ResetPointer();
            ResetCombatMotion(); displayedComposure = session.Composure; displayedVigor = session.EnemyVigor;
            if (session.AwaitingAdvance) StartTurnReaction();
            else if(session.IsFinished)showingOutcome=true;
            return true;
        }
    }
}
