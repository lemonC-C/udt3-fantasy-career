using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    // Calculation vocabulary only. These values are not a saved Stable ID registry.
    public enum CombatAxis { Execution = 0, Insight = 1, Connection = 2 }

    [Serializable]
    public struct CombatVector
    {
        [SerializeField] private int execution, insight, connection;
        public int Execution => execution;
        public int Insight => insight;
        public int Connection => connection;
        public long Total => (long)execution + insight + connection;
        public CombatVector(int execution, int insight, int connection)
        { this.execution = execution; this.insight = insight; this.connection = connection; }
        public int Get(CombatAxis axis)
        {
            switch (axis)
            {
                case CombatAxis.Execution: return execution;
                case CombatAxis.Insight: return insight;
                case CombatAxis.Connection: return connection;
                default: throw new ArgumentOutOfRangeException(nameof(axis));
            }
        }
        public bool IsNonNegative => execution >= 0 && insight >= 0 && connection >= 0;
    }

    [Serializable]
    public sealed class CombatCardDefinition
    {
        [SerializeField] private string key, title, description;
        [SerializeField] private CombatVector values;
        public string Key => key;
        public string Title => title;
        public string Description => description;
        public CombatVector Values => values;
        public CombatCardDefinition(string key, string title, string description, CombatVector values)
        { this.key = key; this.title = title; this.description = description; this.values = values; }
        internal CombatCardDefinition Copy() => new CombatCardDefinition(key, title, description, values);
    }

    [Serializable]
    public sealed class CombatActionDefinition
    {
        [SerializeField] private CombatAxis axis;
        [SerializeField] private string title, description;
        public CombatAxis Axis => axis;
        public string Title => title;
        public string Description => description;
        public CombatActionDefinition(CombatAxis axis, string title, string description)
        { this.axis = axis; this.title = title; this.description = description; }
        internal CombatActionDefinition Copy() => new CombatActionDefinition(axis, title, description);
    }

    /// <summary>
    /// A fully resolved ordinary encounter, independent of Core, NPCs, inventory and saves.
    /// The caller chooses authored cards, enemy tuning and an action sequence before starting.
    /// T01's random-pool constraints belong to its fixture generator, not combat calculation.
    /// </summary>
    [Serializable]
    public sealed class CombatEncounterDefinition
    {
        public const int RequiredCardCount = 8;
        public const int TurnLimit = 7;
        public const int BaseCardTotal = 5;
        [SerializeField] private int contentVersion = 1;
        [SerializeField] private CombatCardDefinition[] cards;
        [SerializeField] private CombatActionDefinition[] actions;
        [SerializeField] private CombatVector enemyValues;
        [SerializeField] private int initialComposure, initialVigor;
        public IReadOnlyList<CombatCardDefinition> Cards => Array.AsReadOnly(cards ?? Array.Empty<CombatCardDefinition>());
        public IReadOnlyList<CombatActionDefinition> Actions => Array.AsReadOnly(actions ?? Array.Empty<CombatActionDefinition>());
        public CombatVector EnemyValues => enemyValues;
        public int InitialComposure => initialComposure;
        public int InitialVigor => initialVigor;
        public int EnemyThreatTotal => checked((int)enemyValues.Total);

        public CombatEncounterDefinition(CombatCardDefinition[] cards, CombatActionDefinition[] actions,
            CombatVector enemyValues, int initialComposure, int initialVigor)
        {
            this.cards = CopyCards(cards); this.actions = CopyActions(actions);
            this.enemyValues = enemyValues; this.initialComposure = initialComposure; this.initialVigor = initialVigor;
        }
        public static CombatEncounterDefinition FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Combat content is empty.");
            var result = JsonUtility.FromJson<CombatEncounterDefinition>(json);
            if (result == null) throw new ArgumentException("Combat content is null.");
            result.Validate();
            return result;
        }
        public void Validate()
        {
            if (contentVersion != 1 || cards == null || cards.Length != RequiredCardCount ||
                actions == null || actions.Length != TurnLimit)
                throw new ArgumentException("Ordinary combat requires content version 1, eight cards and seven actions.");
            if (!enemyValues.IsNonNegative || enemyValues.Total > int.MaxValue || initialComposure <= 0 || initialVigor <= 0)
                throw new ArgumentException("Combat resources must be positive; enemy axes must be nonnegative and fit an integer total.");
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var card in cards)
            {
                if (card == null || string.IsNullOrWhiteSpace(card.Key) || !keys.Add(card.Key) ||
                    string.IsNullOrWhiteSpace(card.Title) || string.IsNullOrWhiteSpace(card.Description) ||
                    !card.Values.IsNonNegative || card.Values.Total != BaseCardTotal)
                    throw new ArgumentException("Combat cards require unique local keys, text and nonnegative axes totaling five.");
                foreach (char c in card.Key)
                    if (char.IsWhiteSpace(c)) throw new ArgumentException("Combat card keys cannot contain whitespace.");
            }
            foreach (var action in actions)
                if (action == null || action.Axis < CombatAxis.Execution || action.Axis > CombatAxis.Connection ||
                    string.IsNullOrWhiteSpace(action.Title) || string.IsNullOrWhiteSpace(action.Description))
                    throw new ArgumentException("Combat actions require a valid axis and authored presentation text.");
        }
        public CombatEncounterDefinition Copy()
        {
            Validate();
            return new CombatEncounterDefinition(cards, actions, enemyValues, initialComposure, initialVigor);
        }
        private static CombatCardDefinition[] CopyCards(CombatCardDefinition[] source)
        {
            if (source == null) return null;
            var copy = new CombatCardDefinition[source.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = source[i]?.Copy();
            return copy;
        }
        private static CombatActionDefinition[] CopyActions(CombatActionDefinition[] source)
        {
            if (source == null) return null;
            var copy = new CombatActionDefinition[source.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = source[i]?.Copy();
            return copy;
        }
    }
}
