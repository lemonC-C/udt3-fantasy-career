using System;
using System.Collections.Generic;
using UDT3.Core;

namespace UDT3.Runtime
{
    public enum CombatOutcome { Pending, PerfectResolve, Resolve, Endure, Retreat, Faint }

    /// <summary>Immutable calculation receipt. Axis details are diagnostics, not a mid-combat UI hint.</summary>
    public sealed class CombatTurnReceipt
    {
        public int TurnIndex { get; }
        public int CardIndex { get; }
        public string CardKey { get; }
        public CombatAxis Axis { get; }
        public CombatAxis PlayerAxis { get; }
        public int BaseAxisValue { get; }
        public int BoostAxisValue { get; }
        public bool HasCard => CardIndex >= 0;
        public int ResponseValue => CardAxisValue;
        public int CardAxisValue { get; }
        public int EnemyAxisValue { get; }
        public bool IsMatchingAxis => PlayerAxis == Axis;
        public int EffectiveResponseValue => IsMatchingAxis ? CardAxisValue : 0;
        public int Difference => EffectiveResponseValue - EnemyAxisValue;
        public int ComposureBefore { get; }
        public int ComposureAfter { get; }
        public int EnemyVigorBefore { get; }
        public int EnemyVigorAfter { get; }
        public int ComposureLost => ComposureBefore - ComposureAfter;
        public int EnemyVigorLost => EnemyVigorBefore - EnemyVigorAfter;
        internal CombatTurnReceipt(int turnIndex, int cardIndex, string cardKey, CombatAxis axis,
            int cardAxisValue, int enemyAxisValue, int composureBefore, int composureAfter,
            int enemyVigorBefore, int enemyVigorAfter, CombatAxis playerAxis, int baseAxisValue, int boostAxisValue)
        {
            TurnIndex = turnIndex; CardIndex = cardIndex; CardKey = cardKey; Axis = axis;
            CardAxisValue = cardAxisValue; EnemyAxisValue = enemyAxisValue;
            PlayerAxis = playerAxis; BaseAxisValue = baseAxisValue; BoostAxisValue = boostAxisValue;
            ComposureBefore = composureBefore; ComposureAfter = composureAfter;
            EnemyVigorBefore = enemyVigorBefore; EnemyVigorAfter = enemyVigorAfter;
        }
    }

    /// <summary>
    /// Pure in-memory rules for ordinary memory combat. Does not grant cards, settle life rewards,
    /// access RunState, or persist a battle. A receipt must be acknowledged before the next play.
    /// </summary>
    public sealed class MemoryCombatSession
    {
        private readonly CombatEncounterDefinition definition;
        private readonly bool[] used;
        private readonly List<CombatTurnReceipt> receipts = new List<CombatTurnReceipt>();
        private readonly IReadOnlyList<CombatTurnReceipt> receiptView;
        // Serializable content objects can be changed with JsonUtility even without public setters.
        // Give presentation its own copies so such changes cannot rewrite a running encounter.
        public IReadOnlyList<CombatCardDefinition> Cards
        {
            get
            {
                var cards = new CombatCardDefinition[definition.Cards.Count];
                for (int i = 0; i < cards.Length; i++) cards[i] = definition.Cards[i].Copy();
                return Array.AsReadOnly(cards);
            }
        }
        public IReadOnlyList<CombatTurnReceipt> Receipts => receiptView;
        public int TurnIndex { get; private set; }
        public int CompletedTurnCount => receipts.Count;
        public CombatActionDefinition CurrentAction => definition.Actions[TurnIndex].Copy();
        public int EnemyThreatTotal => definition.EnemyThreatTotal;
        public bool UsesAxisSelection => definition.UsesAxisSelection;
        public CombatVector BaseValues => definition.BaseValues;
        public int InitialComposure => definition.InitialComposure;
        public int InitialVigor => definition.InitialVigor;
        public int Composure { get; private set; }
        public int EnemyVigor { get; private set; }
        public bool HasLostComposure { get; private set; }
        public bool AwaitingAdvance { get; private set; }
        public CombatOutcome Outcome { get; private set; }
        public bool IsFinished => Outcome != CombatOutcome.Pending;
        public CombatTurnReceipt LastReceipt => receipts.Count == 0 ? null : receipts[receipts.Count - 1];

        private MemoryCombatSession(CombatEncounterDefinition resolved)
        {
            definition = resolved; Composure = definition.InitialComposure; EnemyVigor = definition.InitialVigor;
            used = new bool[definition.Cards.Count];
            receiptView = receipts.AsReadOnly();
        }
        public static bool TryCreate(CombatEncounterDefinition definition, out MemoryCombatSession session, out string reason)
        {
            session = null; reason = "COMBAT_DEFINITION_REQUIRED";
            if (definition == null) return false;
            try { session = new MemoryCombatSession(definition.Copy()); }
            catch (ArgumentException) { reason = "COMBAT_DEFINITION_INVALID"; return false; }
            reason = null; return true;
        }
        public bool IsCardUsed(int index) => index >= 0 && index < used.Length && used[index];
        public bool CanPlayCard(int index) => !IsFinished && !AwaitingAdvance && index >= 0 && index < used.Length && !used[index];

        public bool TryPlayCard(int expectedTurnIndex, int cardIndex, out CombatTurnReceipt receipt, out string reason)
        {
            receipt = null;
            if (UsesAxisSelection) { reason = "COMBAT_AXIS_SELECTION_REQUIRED"; return false; }
            if (IsFinished) { reason = "COMBAT_FINISHED"; return false; }
            if (expectedTurnIndex != TurnIndex) { reason = "COMBAT_STALE_TURN"; return false; }
            if (AwaitingAdvance) { reason = "COMBAT_RECEIPT_PENDING"; return false; }
            if (cardIndex < 0 || cardIndex >= used.Length) { reason = "COMBAT_CARD_UNKNOWN"; return false; }
            if (used[cardIndex]) { reason = "COMBAT_CARD_USED"; return false; }

            var card = definition.Cards[cardIndex];
            var axis = definition.Actions[TurnIndex].Axis;
            int mine = card.Values.Get(axis), theirs = definition.EnemyValues.Get(axis);
            return Commit(cardIndex, card.Key, axis, axis, 0, mine, theirs, out receipt, out reason);
        }
        public bool TryDecide(int expectedTurnIndex, CombatAxis playerAxis, int boostCardIndex,
            out CombatTurnReceipt receipt, out string reason)
        {
            receipt = null;
            if (!UsesAxisSelection) { reason = "COMBAT_LEGACY_CARD_REQUIRED"; return false; }
            if (IsFinished) { reason = "COMBAT_FINISHED"; return false; }
            if (expectedTurnIndex != TurnIndex) { reason = "COMBAT_STALE_TURN"; return false; }
            if (AwaitingAdvance) { reason = "COMBAT_RECEIPT_PENDING"; return false; }
            if (playerAxis < CombatAxis.Execution || playerAxis > CombatAxis.Connection)
            { reason = "COMBAT_AXIS_UNKNOWN"; return false; }
            if (boostCardIndex < -1 || boostCardIndex >= used.Length)
            { reason = "COMBAT_CARD_UNKNOWN"; return false; }
            if (boostCardIndex >= 0 && used[boostCardIndex]) { reason = "COMBAT_CARD_USED"; return false; }
            // The acting enemy axis is authoritative, including older saved comparison settings.
            var enemyAxis = definition.Actions[TurnIndex].Axis;
            var card = boostCardIndex < 0 ? null : definition.Cards[boostCardIndex];
            int boost = card == null ? 0 : card.Values.Get(playerAxis);
            return Commit(boostCardIndex, card?.Key, definition.Actions[TurnIndex].Axis, playerAxis,
                definition.BaseValues.Get(playerAxis), boost, definition.EnemyValues.Get(enemyAxis), out receipt, out reason);
        }
        private bool Commit(int cardIndex, string cardKey, CombatAxis enemyActionAxis, CombatAxis playerAxis,
            int baseValue, int boostValue, int theirs, out CombatTurnReceipt receipt, out string reason)
        {
            int mine = checked(baseValue + boostValue);
            // A different axis is no response: take the full acting-axis value.
            int difference = (playerAxis == enemyActionAxis ? mine : 0) - theirs;
            int beforeComposure = Composure, beforeVigor = EnemyVigor;
            int afterComposure = difference < 0 ? Math.Max(0, beforeComposure + difference) : beforeComposure;
            int afterVigor = difference > 0 ? Math.Max(0, beforeVigor - difference) : beforeVigor;
            receipt = new CombatTurnReceipt(TurnIndex, cardIndex, cardKey, enemyActionAxis, mine, theirs,
                beforeComposure, afterComposure, beforeVigor, afterVigor, playerAxis, baseValue, boostValue);
            // Every rejection happens before this sole resource/card/receipt mutation.
            if (cardIndex >= 0) used[cardIndex] = true;
            receipts.Add(receipt); Composure = afterComposure; EnemyVigor = afterVigor;
            HasLostComposure |= afterComposure < beforeComposure;
            AwaitingAdvance = true;
            if (Composure == 0 || EnemyVigor == 0 || receipts.Count == CombatEncounterDefinition.TurnLimit)
                Outcome = ResolveOutcome();
            reason = null; return true;
        }
        public bool TryRetreat(int expectedTurn, out string reason)
        {
            reason = "COMBAT_RETREAT_UNAVAILABLE";
            if (IsFinished || AwaitingAdvance || TurnIndex != expectedTurn) return false;
            Outcome = CombatOutcome.Retreat;
            reason = null; return true;
        }
        public bool TryAdvanceTurn(out string reason)
        {
            if (IsFinished) { reason = "COMBAT_FINISHED"; return false; }
            if (!AwaitingAdvance) { reason = "COMBAT_CARD_REQUIRED"; return false; }
            TurnIndex++; AwaitingAdvance = false; reason = null; return true;
        }
        public bool TryRevealEnemyValues(out CombatVector values)
        {
            values = IsFinished ? definition.EnemyValues : default;
            return IsFinished;
        }
        public bool TryRevealActions(out IReadOnlyList<CombatActionDefinition> actions)
        {
            actions = Array.Empty<CombatActionDefinition>();
            if (!IsFinished) return false;
            var copies = new CombatActionDefinition[CombatEncounterDefinition.TurnLimit];
            for (int i = 0; i < copies.Length; i++) copies[i] = definition.Actions[i].Copy();
            actions = Array.AsReadOnly(copies);
            return true;
        }
        private CombatOutcome ResolveOutcome()
        {
            if (Composure == 0) return CombatOutcome.Faint;
            if (!HasLostComposure) return CombatOutcome.PerfectResolve;
            if (EnemyVigor == 0 || Composure > EnemyVigor) return CombatOutcome.Resolve;
            return Composure == EnemyVigor ? CombatOutcome.Endure : CombatOutcome.Retreat;
        }
    }
}
