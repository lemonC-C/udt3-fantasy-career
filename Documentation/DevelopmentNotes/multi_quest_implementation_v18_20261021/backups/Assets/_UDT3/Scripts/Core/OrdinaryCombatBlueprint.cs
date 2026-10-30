using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    /// <summary>Authored tuning only. Player resources and equipment are resolved at entry.</summary>
    [Serializable]
    public sealed class OrdinaryCombatBlueprint
    {
        [SerializeField] private int contentVersion = 1;
        [SerializeField] private string id;
        [SerializeField] private CombatVector enemyValues;
        [SerializeField] private CombatActionDefinition[] actions;
        [SerializeField] private CombatAxisComparison comparison;
        [SerializeField] private int minimumVigorBonus, maximumVigorBonus;
        [SerializeField] private bool restrictCards;
        [SerializeField] private string[] allowedCardIds;
        public string Id => id;
        public int MinimumVigorBonus => minimumVigorBonus;
        public int MaximumVigorBonus => maximumVigorBonus;
        public bool AllowsCard(string cardId) => !restrictCards || Array.IndexOf(allowedCardIds, cardId) >= 0;
        public static OrdinaryCombatBlueprint FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Blueprint is empty.");
            var result = JsonUtility.FromJson<OrdinaryCombatBlueprint>(json);
            if (result == null) throw new ArgumentException("Blueprint is null.");
            result.Validate(); return result;
        }
        public void Validate()
        {
            if (contentVersion != 1 || string.IsNullOrWhiteSpace(id) || id != id.Trim() ||
                minimumVigorBonus < 0 || maximumVigorBonus < minimumVigorBonus)
                throw new ArgumentException("Invalid combat blueprint envelope.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            if (restrictCards && allowedCardIds == null) throw new ArgumentException("Card policy required.");
            foreach (string cardId in allowedCardIds ?? Array.Empty<string>())
                if (string.IsNullOrWhiteSpace(cardId) || cardId != cardId.Trim() || !ids.Add(cardId))
                    throw new ArgumentException("Invalid allowed card ID.");
            // Reuse the ordinary combat contract, including exactly seven authored actions.
            CombatEncounterDefinition.CreateAxisSelection(Array.Empty<CombatCardDefinition>(), actions,
                enemyValues, 1, 1, new CombatVector(1, 1, 1), comparison);
        }
        public CombatEncounterDefinition Resolve(CombatCardDefinition[] cards, CombatVector bases, int composure, int bonus)
        {
            Validate();
            if (bonus < minimumVigorBonus || bonus > maximumVigorBonus)
                throw new ArgumentException("Vigor bonus outside authored range.");
            return CombatEncounterDefinition.CreateAxisSelection(cards, actions, enemyValues,
                composure, checked(composure + bonus), bases, comparison);
        }
    }
}
