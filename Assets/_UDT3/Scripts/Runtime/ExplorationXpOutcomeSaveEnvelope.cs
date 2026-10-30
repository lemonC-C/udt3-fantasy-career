using System.Collections.Generic;
using UDT3.State;

namespace UDT3.Runtime
{
    // Frozen confirmation XP is used only to reproduce the promised resource projection.
    // Check the actual JSON: Unity's inline-class defaults must not invent a missing original projection.
    internal static class ExplorationXpOutcomeSaveEnvelope
    {
        internal static bool ValidateState(RunState run)
        {
            if (run == null) return false;
            var life = run.LifeProgress;
            if (life == null) return true;
            if (life.HasUndeclaredSettlementData) return false;
            var settlement = life.Settlement;
            if (settlement == null) return true;
            var outcomes = settlement.ExplorationOutcomes;
            if (run.SaveVersion < 21) return outcomes == null || outcomes.Count == 0;
            if (outcomes == null || settlement.Entries == null) return false;
            var slots = new HashSet<int>();
            foreach (var outcome in outcomes)
            {
                if (outcome == null || outcome.SlotIndex < 0 || outcome.SlotIndex >= settlement.Entries.Count ||
                    outcome.SlotIndex > settlement.NextSlotIndex || !slots.Add(outcome.SlotIndex)) return false;
                var actual = settlement.Entries[outcome.SlotIndex];
                if (actual == null) return false;
                try { if (!outcome.Matches(actual.ToInput())) return false; }
                catch (System.ArgumentException) { return false; }
                catch (System.InvalidOperationException) { return false; }
                catch (System.OverflowException) { return false; }
            }
            return true;
        }

        internal static bool Validate(string json, RunState run)
        {
            if (!ValidateState(run)) return false;
            if (run.SaveVersion < 21)
            {
                // Also reject a new ledger hidden in an undeclared old life/settlement wrapper.
                if (MemoryCardSaveEnvelope.Member(json, "lifeProgress", out var oldLife) &&
                    MemoryCardSaveEnvelope.Member(oldLife, "settlement", out var oldSettlement) &&
                    MemoryCardSaveEnvelope.Member(oldSettlement, "explorationOutcomes", out var oldOutcomes))
                    return MemoryCardSaveEnvelope.Array(oldOutcomes, out var oldItems) && oldItems.Count == 0;
                return true;
            }
            var settlement = run.LifeProgress?.Settlement;
            if (settlement == null) return true;
            if (!MemoryCardSaveEnvelope.Member(json, "lifeProgress", out var life) ||
                !MemoryCardSaveEnvelope.Member(life, "settlement", out var saved) ||
                !MemoryCardSaveEnvelope.Member(saved, "explorationOutcomes", out var array) ||
                !MemoryCardSaveEnvelope.Array(array, out var outcomes) || outcomes.Count != settlement.ExplorationOutcomes.Count) return false;
            for (int i = 0; i < outcomes.Count; i++)
            {
                var item = outcomes[i];
                if (!Fields(item, "slotIndex", "awardedXp", "confirmedInput") ||
                    !MemoryCardSaveEnvelope.Member(item, "confirmedInput", out var input) ||
                    !Fields(input, "activityId", "statId", "primaryXp", "additionalXpInputs") ||
                    !MemoryCardSaveEnvelope.Member(input, "additionalXpInputs", out var grants) ||
                    !MemoryCardSaveEnvelope.Array(grants, out var extra) ||
                    extra.Count != settlement.ExplorationOutcomes[i].ConfirmedInput.XpGrants.Count - 1) return false;
                foreach (var grant in extra) if (!Fields(grant, "statId", "xp")) return false;
            }
            return true;
        }

        private static bool Fields(string json, params string[] fields)
        {
            foreach (var field in fields) if (!MemoryCardSaveEnvelope.Member(json, field, out _)) return false;
            return true;
        }
    }
}
