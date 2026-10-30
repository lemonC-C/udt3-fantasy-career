using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    [Serializable]
    public sealed class CombatPrototypeOutcomeText
    {
        public CombatOutcome outcome;
        public string title, description;
    }

    /// <summary>Owner-approved v05 examples, solely for the independent play test.</summary>
    [Serializable]
    public sealed class MemoryCombatPrototype
    {
        public bool testOnly;
        public int contentVersion, turnLimit, cardBudget, publicThreat;
        public string sourceSha256;
        public int initialComposure, initialVigor;
        public string enemyTitle, sceneLabel, introTitle, introStory, startLabel, cardPrompt;
        public string positiveResult, negativeResult, equalResult;
        public CombatCardDefinition[] cards;
        public CombatActionDefinition[] actions;
        public CombatVector[] enemyDistributions;
        public CombatPrototypeOutcomeText[] outcomeTexts;

        public static MemoryCombatPrototype Load()
        {
            var asset = Resources.Load<TextAsset>("CombatTests/PrototypeV05");
            if (asset == null) throw new InvalidOperationException("Combat prototype source is missing.");
            var result = JsonUtility.FromJson<MemoryCombatPrototype>(asset.text);
            if (result == null) throw new InvalidOperationException("Combat prototype source is null.");
            result.Validate(); return result;
        }

        public void Validate()
        {
            if (!testOnly || contentVersion != 1 || turnLimit != CombatEncounterDefinition.TurnLimit ||
                cardBudget != CombatEncounterDefinition.BaseCardTotal || publicThreat <= 0 ||
                string.IsNullOrWhiteSpace(sourceSha256) || sourceSha256.Length != 64 ||
                cards == null || cards.Length != 8 || actions == null || actions.Length != 12 ||
                enemyDistributions == null || enemyDistributions.Length != 13 || outcomeTexts == null ||
                outcomeTexts.Length != 5 || string.IsNullOrWhiteSpace(enemyTitle) ||
                string.IsNullOrWhiteSpace(cardPrompt) || string.IsNullOrWhiteSpace(sceneLabel) ||
                string.IsNullOrWhiteSpace(introTitle) || string.IsNullOrWhiteSpace(introStory) || string.IsNullOrWhiteSpace(startLabel) ||
                string.IsNullOrWhiteSpace(positiveResult) || string.IsNullOrWhiteSpace(negativeResult) || string.IsNullOrWhiteSpace(equalResult))
                throw new ArgumentException("Incomplete approved combat fixture.");
            var counts = new int[3];
            foreach (var action in actions)
            {
                if (action == null || (int)action.Axis < 0 || (int)action.Axis > 2 ||
                    string.IsNullOrWhiteSpace(action.Title) || string.IsNullOrWhiteSpace(action.Description))
                    throw new ArgumentException("Invalid fixture action.");
                counts[(int)action.Axis]++;
            }
            foreach (int count in counts) if (count != 4) throw new ArgumentException("Expected four descriptions per axis.");
            var outcomes = new HashSet<CombatOutcome>();
            foreach (var text in outcomeTexts)
                if (text == null || text.outcome <= CombatOutcome.Pending || text.outcome > CombatOutcome.Faint ||
                    !outcomes.Add(text.outcome) || string.IsNullOrWhiteSpace(text.title) || string.IsNullOrWhiteSpace(text.description))
                    throw new ArgumentException("Invalid approved outcome text.");
            foreach (var enemy in enemyDistributions)
            {
                if (enemy.Total != publicThreat) throw new ArgumentException("Prototype threat must match its declared total.");
                new CombatEncounterDefinition(cards, new[] { actions[0],actions[1],actions[2],actions[3],actions[4],actions[5],actions[6] },
                    enemy, initialComposure, initialVigor).Validate();
            }
        }

        public CombatPrototypeOutcomeText OutcomeText(CombatOutcome outcome) => Array.Find(outcomeTexts, t => t.outcome == outcome);

        public CombatEncounterDefinition CreateEncounter(int seed)
        {
            Validate();
            var random = new System.Random(seed);
            var enemy = enemyDistributions[random.Next(enemyDistributions.Length)];
            int[] sequence = null;
            // Preserve v05's sample generation constraints; these are not general combat rules.
            for (int attempt = 0; attempt < 500; attempt++)
            {
                var trial = new int[7]; var seen = new bool[3];
                for (int turn = 0; turn < trial.Length; turn++)
                {
                    var candidates = new List<int>();
                    for (int axis = 0; axis < 3; axis++)
                        if (turn < 2 || trial[turn-1] != axis || trial[turn-2] != axis) candidates.Add(axis);
                    trial[turn] = candidates[random.Next(candidates.Count)]; seen[trial[turn]] = true;
                }
                if (seen[0] && seen[1] && seen[2]) { sequence = trial; break; }
            }
            if (sequence == null) sequence = new[] { 0,2,1,0,2,1,0 };
            var turns = new CombatActionDefinition[7];
            for (int turn = 0; turn < turns.Length; turn++)
            {
                var candidates = Array.FindAll(actions, a => (int)a.Axis == sequence[turn]);
                turns[turn] = candidates[random.Next(candidates.Length)];
            }
            var definition = new CombatEncounterDefinition(cards, turns, enemy, initialComposure, initialVigor);
            definition.Validate(); return definition;
        }
    }
}
