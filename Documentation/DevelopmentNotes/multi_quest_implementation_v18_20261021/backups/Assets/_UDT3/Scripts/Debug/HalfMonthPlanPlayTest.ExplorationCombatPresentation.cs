using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private MemoryCombatPlayTest explorationCombatView;
        private object explorationCombatOwnerState;
        public MemoryCombatPlayTest ExplorationCombatView => explorationCombatView;
        private bool CanPresentExplorationCombat => isActiveAndEnabled && !IsCoreInputLocked() &&
            currentScreen == PlanScreen.Exploration && lifeRunState?.ExplorationProgress?.InCombat == true;
        private bool OwnsExplorationCombatPresentation => CanPresentExplorationCombat &&
            explorationCombatView != null && explorationCombatView.isActiveAndEnabled;

        private void TickExplorationCombatPresentation()
        {
            var state = lifeRunState?.ExplorationProgress;
            if (currentScreen != PlanScreen.Exploration || state?.InCombat != true)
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
                    if (!ExplorationSlotSession.RestoreCombat(lifeRunState, out var restored, out string reason))
                        throw new InvalidOperationException(reason);
                    root = new GameObject("Exploration Combat · 공통 전투 화면");
                    root.SetActive(false); root.transform.SetParent(transform, false);
                    explorationCombatView = root.AddComponent<MemoryCombatPlayTest>();
                    explorationCombatOwnerState = state;
                    explorationCombatView.ConfigureForExploration(CombatEncounterDefinition.FromJson(state.definitionJson),
                        restored, player.PlayerName, typography, sceneUi, () => CanPresentExplorationCombat,
                        RestoreExplorationCombatPresentation, CommitExplorationPresentationDecision,
                        AdvanceExplorationPresentationTurn, CompleteExplorationCombatPresentation);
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
            if (!explorationCombatView.SynchronizeExplorationPresentation())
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
    }
}
