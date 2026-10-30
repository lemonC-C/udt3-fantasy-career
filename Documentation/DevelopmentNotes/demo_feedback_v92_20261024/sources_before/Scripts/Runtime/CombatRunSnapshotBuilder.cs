using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Frozen entry input. Owns no mutable run, content or inventory references.</summary>
    public sealed class CombatRunSnapshot
    {
        private readonly CombatEncounterDefinition definition;
        public string BlueprintId { get; }
        public string PlayerName { get; }
        public int VigorBonus { get; }
        public CombatStatSnapshot Stats { get; }
        public IReadOnlyList<int> SourceSlots { get; }
        public CombatEncounterDefinition Definition => definition.Copy();
        internal CombatRunSnapshot(string id, string name, int bonus, CombatStatSnapshot stats,
            CombatEncounterDefinition resolved, List<int> slots)
        {
            BlueprintId = id; PlayerName = name; VigorBonus = bonus; Stats = stats;
            definition = resolved.Copy(); SourceSlots = Array.AsReadOnly(slots.ToArray());
        }
    }

    public static class CombatRunSnapshotBuilder
    {
        public static bool TryCapture(RunState run, CombatStatConversionDefinition statRules,
            OrdinaryCombatBlueprint blueprint, int vigorBonus, Func<string, MemoryCardContent> findContent,
            out CombatRunSnapshot snapshot, out string reason)
        {
            snapshot = null; reason = "COMBAT_RUN_SOURCE_REQUIRED";
            return run != null && TryCapture(run.PlayerState, run.MemoryCards, statRules, blueprint,
                vigorBonus, findContent, out snapshot, out reason);
        }

        /// <summary>Read-only projection. The owning encounter must choose/persist its bonus once.
        /// Saved imprints, not current route definitions, determine card strength.</summary>
        public static bool TryCapture(PlayerState player, RunMemoryCollection memories,
            CombatStatConversionDefinition statRules, OrdinaryCombatBlueprint blueprint, int vigorBonus,
            Func<string, MemoryCardContent> findContent, out CombatRunSnapshot snapshot, out string reason)
        {
            snapshot = null; reason = "COMBAT_RUN_SOURCE_REQUIRED";
            if (player == null || memories == null || blueprint == null || findContent == null) return false;
            if (!memories.ValidateEnvelope()) { reason = "COMBAT_MEMORY_ENVELOPE_INVALID"; return false; }
            try { blueprint.Validate(); }
            catch (ArgumentException) { reason = "COMBAT_BLUEPRINT_INVALID"; return false; }
            if (vigorBonus < blueprint.MinimumVigorBonus || vigorBonus > blueprint.MaximumVigorBonus)
            { reason = "COMBAT_VIGOR_BONUS_INVALID"; return false; }
            if (!CombatStatConverter.TryCapture(player, statRules, out var stats, out reason)) return false;
            var cards = new List<CombatCardDefinition>(); var slots = new List<int>();
            for (int slot = 0; slot < memories.EquippedCardIds.Count; slot++)
            {
                string id = memories.EquippedCardIds[slot];
                if (string.IsNullOrEmpty(id)) continue;
                if (!blueprint.AllowsCard(id)) { reason = "COMBAT_CARD_NOT_ALLOWED:" + id; return false; }
                var content = findContent(id);
                if (content == null || content.Id != id) { reason = "COMBAT_CARD_CONTENT_MISSING:" + id; return false; }
                var captured = memories.Find(id);
                cards.Add(new CombatCardDefinition(id, content.Title, content.Description, captured.Imprint));
                slots.Add(slot);
            }
            try
            {
                var resolved = blueprint.Resolve(cards.ToArray(), stats.BaseValues, stats.InitialComposure, vigorBonus);
                snapshot = new CombatRunSnapshot(blueprint.Id, player.PlayerName, vigorBonus, stats, resolved, slots);
            }
            catch (ArgumentException) { reason = "COMBAT_RESOLVED_INPUT_INVALID"; return false; }
            catch (OverflowException) { reason = "COMBAT_RESOURCE_OVERFLOW"; return false; }
            reason = null; return true;
        }
    }
}
