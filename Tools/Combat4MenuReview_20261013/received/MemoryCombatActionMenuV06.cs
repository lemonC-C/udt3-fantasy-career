using System;
using System.Collections.Generic;

namespace UDT3.Runtime
{
    // Pure state controller for the T01 four-menu UI. This does NOT replace
    // MemoryCombatSession; integrate it with that session in the local project.
    public enum CombatResponseChoiceV06 { Execution, Insight, Connection }
    public enum CombatMenuPanelV06 { Actions, MemoryCards }

    public sealed class MemoryCombatCardViewV06
    {
        public string Id { get; private set; }
        public string Title { get; private set; }
        public int Execution { get; private set; }
        public int Insight { get; private set; }
        public int Connection { get; private set; }

        public MemoryCombatCardViewV06(string id, string title, int execution, int insight, int connection)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Card ID required", "id");
            if (execution < 0 || insight < 0 || connection < 0)
                throw new ArgumentOutOfRangeException("Card axis values must be non-negative.");
            Id = id;
            Title = title ?? string.Empty;
            Execution = execution;
            Insight = insight;
            Connection = connection;
        }

        public int GetValue(CombatResponseChoiceV06 axis)
        {
            switch (axis)
            {
                case CombatResponseChoiceV06.Execution: return Execution;
                case CombatResponseChoiceV06.Insight: return Insight;
                case CombatResponseChoiceV06.Connection: return Connection;
                default: throw new ArgumentOutOfRangeException("axis");
            }
        }
    }

    public sealed class CombatTurnDecisionV06
    {
        public int Turn { get; private set; }
        public CombatResponseChoiceV06 Axis { get; private set; }
        public int BaseValue { get; private set; }
        public int CardBoost { get; private set; }
        public int ResponseValue { get { return BaseValue + CardBoost; } }
        public string ConsumedCardId { get; private set; }

        internal CombatTurnDecisionV06(int turn, CombatResponseChoiceV06 axis,
            int baseValue, int cardBoost, string consumedCardId)
        {
            Turn = turn;
            Axis = axis;
            BaseValue = baseValue;
            CardBoost = cardBoost;
            ConsumedCardId = consumedCardId;
        }
    }

    /// <summary>
    /// 1) Choose one of Execution, Insight, Connection; or open MemoryCards.
    /// 2) In MemoryCards, choose a card and click '이 기억으로 강화'.
    /// 3) Return automatically to the four-menu panel with a temporary boost.
    /// 4) Choose an axis and click '결정' to commit exactly ONE combat turn.
    /// The pending card is spent atomically on the decision, not on preview.
    /// Enemy axis/hidden-threat rules stay in the existing combat session.
    /// </summary>
    public sealed class MemoryCombatActionMenuV06
    {
        private readonly List<MemoryCombatCardViewV06> cards;
        private readonly HashSet<string> consumedCardIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly int[] baseStats = new int[3];
        private string selectedCardId;
        private string pendingBoostId;
        private bool turnCommitted;
        private CombatResponseChoiceV06? selectedAxis;

        public int TurnNumber { get; private set; }
        public CombatMenuPanelV06 Panel { get; private set; }
        public CombatResponseChoiceV06? SelectedAxis { get { return selectedAxis; } }
        public string PendingBoostCardId { get { return pendingBoostId; } }
        public string SelectedCardId { get { return selectedCardId; } }
        public bool IsTurnCommitted { get { return turnCommitted; } }
        public IList<MemoryCombatCardViewV06> Cards { get { return cards.AsReadOnly(); } }
        public int EquippedCardCount { get { return cards.Count; } }

        public string PrimaryButtonLabel
        {
            get { return Panel == CombatMenuPanelV06.MemoryCards ? "이 기억으로 강화" : "결정"; }
        }

        public bool PrimaryButtonEnabled
        {
            get
            {
                if (turnCommitted) return false;
                if (Panel == CombatMenuPanelV06.MemoryCards)
                    return pendingBoostId == null && selectedCardId != null;
                return selectedAxis.HasValue;
            }
        }

        public MemoryCombatActionMenuV06(int execution, int insight, int connection,
            IEnumerable<MemoryCombatCardViewV06> equippedCards)
        {
            if (execution < 0 || insight < 0 || connection < 0)
                throw new ArgumentOutOfRangeException("Base combat values must be non-negative.");
            baseStats[0] = execution;
            baseStats[1] = insight;
            baseStats[2] = connection;
            cards = equippedCards == null
                ? new List<MemoryCombatCardViewV06>()
                : new List<MemoryCombatCardViewV06>(equippedCards);
            if (cards.Count > 8) throw new ArgumentException("Up to eight equipped cards are allowed.");
            var unique = new HashSet<string>(StringComparer.Ordinal);
            foreach (MemoryCombatCardViewV06 card in cards)
            {
                if (card == null || !unique.Add(card.Id))
                    throw new ArgumentException("Card list contains null/duplicate IDs.");
            }
            TurnNumber = 1;
            Panel = CombatMenuPanelV06.Actions;
        }

        public int GetBaseValue(CombatResponseChoiceV06 axis)
        {
            return baseStats[(int)axis];
        }

        public int GetPendingBonus(CombatResponseChoiceV06 axis)
        {
            MemoryCombatCardViewV06 card = FindCard(pendingBoostId);
            return card == null ? 0 : card.GetValue(axis);
        }

        public int GetDisplayedValue(CombatResponseChoiceV06 axis)
        {
            return GetBaseValue(axis) + GetPendingBonus(axis);
        }

        public bool IsCardConsumed(string id) { return consumedCardIds.Contains(id); }
        public bool HasPendingBoost { get { return pendingBoostId != null; } }

        public void ChooseAxis(CombatResponseChoiceV06 axis)
        {
            RequireUncommitted();
            if ((int)axis < 0 || (int)axis > 2) throw new ArgumentOutOfRangeException("axis");
            selectedAxis = axis;
            Panel = CombatMenuPanelV06.Actions;
        }

        public void OpenMemoryCards()
        {
            RequireUncommitted();
            selectedCardId = null;
            Panel = CombatMenuPanelV06.MemoryCards;
        }

        public void ReturnToActions()
        {
            RequireUncommitted();
            selectedCardId = null;
            Panel = CombatMenuPanelV06.Actions;
        }

        public void ChooseCard(string id)
        {
            RequireUncommitted();
            if (Panel != CombatMenuPanelV06.MemoryCards)
                throw new InvalidOperationException("Open the memory-card panel first.");
            if (pendingBoostId != null)
                throw new InvalidOperationException("Only one memory boost is allowed per turn.");
            if (FindCard(id) == null || IsCardConsumed(id))
                throw new InvalidOperationException("Card unavailable or already spent in this combat.");
            selectedCardId = id;
        }

        public void ConfirmMemoryBoost()
        {
            RequireUncommitted();
            if (Panel != CombatMenuPanelV06.MemoryCards || selectedCardId == null || pendingBoostId != null)
                throw new InvalidOperationException("Select one unspent card first.");
            pendingBoostId = selectedCardId; // pending only: no turn is spent here
            selectedCardId = null;
            Panel = CombatMenuPanelV06.Actions; // show updated values (+card) on three action cards
        }

        public CombatTurnDecisionV06 CommitDecision()
        {
            RequireUncommitted();
            if (Panel != CombatMenuPanelV06.Actions || !selectedAxis.HasValue)
                throw new InvalidOperationException("Select Execution/Insight/Connection before '결정'.");
            CombatResponseChoiceV06 axis = selectedAxis.Value;
            int cardBoost = GetPendingBonus(axis);
            string spent = pendingBoostId;
            if (spent != null && !consumedCardIds.Add(spent))
                throw new InvalidOperationException("Duplicate card consumption detected.");
            turnCommitted = true;
            return new CombatTurnDecisionV06(TurnNumber, axis, GetBaseValue(axis), cardBoost, spent);
        }

        public void BeginNextTurn()
        {
            if (!turnCommitted) throw new InvalidOperationException("Current turn is not committed.");
            if (TurnNumber >= 7) throw new InvalidOperationException("Seven-turn limit reached.");
            TurnNumber++;
            turnCommitted = false;
            selectedAxis = null;
            selectedCardId = null;
            pendingBoostId = null;
            Panel = CombatMenuPanelV06.Actions;
        }

        private MemoryCombatCardViewV06 FindCard(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < cards.Count; i++)
                if (string.Equals(cards[i].Id, id, StringComparison.Ordinal)) return cards[i];
            return null;
        }

        private void RequireUncommitted()
        {
            if (turnCommitted) throw new InvalidOperationException("Wait for current turn result/Next Turn.");
        }
    }
}
