using System;
using System.Collections.Generic;

namespace UDT3.Core
{
    /// <summary>Explicit approved Stage0 visit vignettes; no weather, quest or attendance facts are inferred.</summary>
    public static class RoutineDialogueProductionCatalog
    {
        public const string LegacyScene = "DLG_SCRIBE_STAGE0_ROUTINE_A";
        public sealed class Entry
        {
            public string SceneId { get; }
            public string Resource { get; }
            public string NpcId { get; }
            public string ActivityId { get; }
            public string FirstSceneId { get; }
            public int VisitOrdinal { get; }
            internal Entry(string scene, string resource, string npc, string activity, string first, int ordinal)
            { SceneId=scene; Resource=resource; NpcId=npc; ActivityId=activity; FirstSceneId=first; VisitOrdinal=ordinal; }
        }
        private static readonly Entry[] entries = {
            new Entry("DLG_CHIEF_STAGE0_ROUTINE_A", "Npc13SituationTests/CHIEF_STAGE0_ROUTINE_A", "NPC_CHIEF", "ACT_VISIT_CHIEF", "DLG_CHIEF_FIRST_VISIT", 1),
            new Entry("DLG_CHIEF_MICRO_01", "Npc13SituationTests/CHIEF_MICRO_01", "NPC_CHIEF", "ACT_VISIT_CHIEF", "DLG_CHIEF_FIRST_VISIT", 2),
            new Entry("DLG_HERBALIST_STAGE0_ROUTINE_A", "Npc13SituationTests/HERBALIST_STAGE0_ROUTINE_A", "NPC_HERBALIST", "ACT_VISIT_HERBALIST", "DLG_HERBALIST_FIRST_VISIT", 1),
            new Entry("DLG_HERBALIST_MICRO_01", "Npc13SituationTests/HERBALIST_MICRO_01", "NPC_HERBALIST", "ACT_VISIT_HERBALIST", "DLG_HERBALIST_FIRST_VISIT", 2),
            new Entry("DLG_GUARD_STAGE0_ROUTINE_A", "Npc13SituationTests/GUARD_STAGE0_ROUTINE_A", "NPC_GUARD", "ACT_VISIT_GUARD", "DLG_GUARD_FIRST_VISIT", 1),
            new Entry("DLG_GUARD_MICRO_01", "Npc13SituationTests/GUARD_MICRO_01", "NPC_GUARD", "ACT_VISIT_GUARD", "DLG_GUARD_FIRST_VISIT", 2),
            new Entry("DLG_SCRIBE_STAGE0_ROUTINE_A", "Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A", "NPC_SCRIBE", "ACT_VISIT_SCRIBE", "DLG_SCRIBE_FIRST_VISIT", 1),
            new Entry("DLG_SCRIBE_MICRO_01", "Npc13SituationTests/SCRIBE_MICRO_01", "NPC_SCRIBE", "ACT_VISIT_SCRIBE", "DLG_SCRIBE_FIRST_VISIT", 2),
            new Entry("DLG_STOREKEEPER_STAGE0_ROUTINE_A", "Npc13SituationTests/STOREKEEPER_STAGE0_ROUTINE_A", "NPC_STOREKEEPER", "ACT_VISIT_STOREKEEPER", "DLG_STOREKEEPER_FIRST_VISIT", 1),
            new Entry("DLG_STOREKEEPER_MICRO_01", "Npc13SituationTests/STOREKEEPER_MICRO_01", "NPC_STOREKEEPER", "ACT_VISIT_STOREKEEPER", "DLG_STOREKEEPER_FIRST_VISIT", 2),
            new Entry("DLG_MERCHANT_STAGE0_ROUTINE_A", "Npc13SituationTests/MERCHANT_STAGE0_ROUTINE_A", "NPC_MERCHANT", "ACT_VISIT_MERCHANT", "DLG_MERCHANT_FIRST_VISIT", 1),
            new Entry("DLG_MERCHANT_MICRO_01", "Npc13SituationTests/MERCHANT_MICRO_01", "NPC_MERCHANT", "ACT_VISIT_MERCHANT", "DLG_MERCHANT_FIRST_VISIT", 2),
            new Entry("DLG_INNKEEPER_STAGE0_ROUTINE_A", "Npc13SituationTests/INNKEEPER_STAGE0_ROUTINE_A", "NPC_INNKEEPER", "ACT_VISIT_INNKEEPER", "DLG_INNKEEPER_FIRST_VISIT", 1),
            new Entry("DLG_INNKEEPER_MICRO_01", "Npc13SituationTests/INNKEEPER_MICRO_01", "NPC_INNKEEPER", "ACT_VISIT_INNKEEPER", "DLG_INNKEEPER_FIRST_VISIT", 2),
            new Entry("DLG_BLACKSMITH_STAGE0_ROUTINE_A", "Npc13SituationTests/BLACKSMITH_STAGE0_ROUTINE_A", "NPC_BLACKSMITH", "ACT_VISIT_BLACKSMITH", "DLG_BLACKSMITH_FIRST_VISIT", 1),
            new Entry("DLG_BLACKSMITH_MICRO_01", "Npc13SituationTests/BLACKSMITH_MICRO_01", "NPC_BLACKSMITH", "ACT_VISIT_BLACKSMITH", "DLG_BLACKSMITH_FIRST_VISIT", 2),
            new Entry("DLG_TAILOR_STAGE0_ROUTINE_A", "Npc13SituationTests/TAILOR_STAGE0_ROUTINE_A", "NPC_TAILOR", "ACT_VISIT_TAILOR", "DLG_TAILOR_FIRST_VISIT", 1),
            new Entry("DLG_TAILOR_MICRO_01", "Npc13SituationTests/TAILOR_MICRO_01", "NPC_TAILOR", "ACT_VISIT_TAILOR", "DLG_TAILOR_FIRST_VISIT", 2),
            new Entry("DLG_INSTRUCTOR_STAGE0_ROUTINE_A", "Npc13SituationTests/INSTRUCTOR_STAGE0_ROUTINE_A", "NPC_INSTRUCTOR", "ACT_VISIT_INSTRUCTOR", "DLG_INSTRUCTOR_FIRST_VISIT", 1),
            new Entry("DLG_INSTRUCTOR_MICRO_01", "Npc13SituationTests/INSTRUCTOR_MICRO_01", "NPC_INSTRUCTOR", "ACT_VISIT_INSTRUCTOR", "DLG_INSTRUCTOR_FIRST_VISIT", 2),
            new Entry("DLG_HUNTER_STAGE0_ROUTINE_B", "Npc13SituationTests/HUNTER_STAGE0_ROUTINE_B", "NPC_HUNTER", "ACT_VISIT_HUNTER", "DLG_HUNTER_FIRST_VISIT", 1),
            new Entry("DLG_HUNTER_MICRO_01", "Npc13SituationTests/HUNTER_MICRO_01", "NPC_HUNTER", "ACT_VISIT_HUNTER", "DLG_HUNTER_FIRST_VISIT", 2),
            new Entry("DLG_MUSICIAN_STAGE0_ROUTINE_A", "Npc13SituationTests/MUSICIAN_STAGE0_ROUTINE_A", "NPC_MUSICIAN", "ACT_VISIT_MUSICIAN", "DLG_MUSICIAN_FIRST_VISIT", 1),
            new Entry("DLG_MUSICIAN_MICRO_01", "Npc13SituationTests/MUSICIAN_MICRO_01", "NPC_MUSICIAN", "ACT_VISIT_MUSICIAN", "DLG_MUSICIAN_FIRST_VISIT", 2),
        };
        public static IReadOnlyList<Entry> Entries { get; } = Array.AsReadOnly(entries);
        public static bool ContainsScene(string scene, int version)
        {
            if (version != 1) return false;
            foreach (var entry in entries) if (entry.SceneId == scene) return true;
            return false;
        }
        public static bool IsApproved(RoutineDialogueDefinition definition)
        {
            if (definition == null || definition.SchemaVersion != 1 || definition.ContentVersion != 1 ||
                definition.RequiredStage != 0 || definition.SupportsStage(1) || !definition.Repeatable ||
                definition.OrdinaryRevisit || !definition.RequiresExplicitSituation ||
                definition.RequiresKnownFirstGeneralConversation || definition.RequiresActualPlayerName ||
                !string.IsNullOrEmpty(definition.CompletionGlobalTagId) ||
                !string.IsNullOrEmpty(definition.RequiredPriorChoiceId) || !string.IsNullOrEmpty(definition.RequiredPriorOpeningMode)) return false;
            foreach (var entry in entries)
            {
                if (entry.SceneId != definition.SceneId) continue;
                if (entry.NpcId != definition.NpcId || entry.ActivityId != definition.ActivityId ||
                    entry.FirstSceneId != definition.RequiredCompletedSceneId || entry.VisitOrdinal != definition.RequiredVisitOrdinal ||
                    definition.ChoiceFree != (entry.VisitOrdinal == 2) || definition.AvoidImmediateRepeat != (entry.VisitOrdinal == 2)) return false;
                definition.Validate();
                return true;
            }
            return false;
        }
    }
}
