using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.UI
{
    /// <summary>Display aliases for the exact old sprout fixture; never changes a saved combat definition.</summary>
    public static class ExplorationCombatActionText
    {
        [Serializable] private sealed class ActionCatalog { public CombatActionDefinition[] actions; }
        private static bool loadAttempted;
        private static CombatActionDefinition[] legacy, current;

        public static CombatActionDefinition ForDisplay(CombatActionDefinition action)
        {
            if (action == null) return null;
            if (!loadAttempted)
            {
                loadAttempted = true;
                try
                {
                    var oldAsset = Resources.Load<TextAsset>("CombatTests/PrototypeV05");
                    var newAsset = Resources.Load<TextAsset>("Combat/ExplorationSproutActions");
                    if (oldAsset != null && newAsset != null)
                    {
                        legacy = JsonUtility.FromJson<ActionCatalog>(oldAsset.text)?.actions;
                        current = JsonUtility.FromJson<ActionCatalog>(newAsset.text)?.actions;
                    }
                }
                catch (ArgumentException) { legacy = current = null; }
                catch (UnityException) { legacy = current = null; }
            }
            return TryGetKnownLegacyDisplay(action, legacy, current, out var display) ? display : action;
        }

        // Pure mapping entry point for tests. An unknown or partial match must keep its authored wording.
        public static bool TryGetKnownLegacyDisplay(CombatActionDefinition action,
            IReadOnlyList<CombatActionDefinition> oldActions, IReadOnlyList<CombatActionDefinition> newActions,
            out CombatActionDefinition display)
        {
            display = action;
            if (action == null || oldActions == null || newActions == null ||
                oldActions.Count != 12 || newActions.Count != oldActions.Count) return false;
            // Index pairing is intentional: a malformed catalogue must not alias a different action or axis.
            for (int i = 0; i < oldActions.Count; i++)
            {
                var from = oldActions[i]; var to = newActions[i];
                if (from == null || to == null || from.Axis != to.Axis ||
                    (int)from.Axis != i / 4 || string.IsNullOrWhiteSpace(from.Title) ||
                    string.IsNullOrWhiteSpace(from.Description) || string.IsNullOrWhiteSpace(to.Title) ||
                    string.IsNullOrWhiteSpace(to.Description)) return false;
            }
            for (int i = 0; i < oldActions.Count; i++)
            {
                var from = oldActions[i];
                if (action.Axis != from.Axis || !string.Equals(action.Title, from.Title, StringComparison.Ordinal) ||
                    !string.Equals(action.Description, from.Description, StringComparison.Ordinal)) continue;
                var to = newActions[i];
                display = new CombatActionDefinition(action.Axis, to.Title, to.Description);
                return true;
            }
            return false;
        }
    }
}
