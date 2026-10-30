using System;
using System.Collections.Generic;
using UDT3.State;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>Selects eligible authored visits or externally confirmed tests. Never creates world facts or mutates saves.</summary>
    public static class RoutineDialogueAutoSelector
    {
        public const string ProductionRevisitResource = "Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A";

        // Deliberate one-scene promotion. This does not promote the rest of the test catalog.
        internal static bool IsApprovedProductionRevisit(RoutineDialogueDefinition definition)
        {
            if (definition == null || definition.SceneId != "DLG_SCRIBE_STAGE0_ROUTINE_A" ||
                definition.SchemaVersion != 1 || definition.ContentVersion != 1 ||
                definition.NpcId != "NPC_SCRIBE" || definition.ActivityId != "ACT_VISIT_SCRIBE" ||
                definition.RequiredCompletedSceneId != "DLG_SCRIBE_FIRST_VISIT" ||
                !definition.SupportsStage(0) || definition.SupportsStage(1) ||
                !definition.Repeatable || definition.OrdinaryRevisit || definition.ChoiceFree ||
                definition.AvoidImmediateRepeat || !definition.RequiresExplicitSituation ||
                definition.RequiredVisitOrdinal != 1 || definition.RequiresKnownFirstGeneralConversation ||
                definition.RequiresActualPlayerName || !string.IsNullOrEmpty(definition.CompletionGlobalTagId) ||
                !string.IsNullOrEmpty(definition.RequiredPriorChoiceId) || !string.IsNullOrEmpty(definition.RequiredPriorOpeningMode)) return false;
            definition.Validate();
            return true;
        }

        /// <summary>
        /// Selects the approved local vignette from an actual visit receipt and prior conversation.
        /// Unknown attendance/urgency is handled only by the existing visit eligibility policy;
        /// it is not converted into an observed world fact or a test confirmation.
        /// </summary>
        public static bool TrySelectProductionRevisit(IEnumerable<RoutineDialogueDefinition> definitions, RunState state,
            int offset, int slot, RoutineVisitFacts facts, bool eligibleGeneralContext,
            out RoutineDialogueDefinition selected, out RoutineDialogueSituation situation, out string reason)
        {
            selected = null; situation = null;
            if (state?.RoutineDialogue == null || definitions == null || facts == null)
            { reason = "PRODUCTION_REVISIT_INPUT_MISSING"; return false; }
            if (state.RoutineDialogue.HasActive && !state.RoutineDialogue.Active.CompletionCommitted)
            { reason = "RESTORE_ACTIVE_DIALOGUE_FIRST"; return false; }
            if (facts.HalfMonthOffset != offset || facts.SlotIndex != slot || state.HalfMonthIndex != offset ||
                facts.NpcId != "NPC_SCRIBE" || facts.ActivityId != "ACT_VISIT_SCRIBE" ||
                !facts.CanMeetUnderCurrentPolicy || !facts.HistoryKnown || !facts.HasFirstGeneralConversation ||
                !state.RoutineDialogue.HistoryKnown)
            { reason = "PRODUCTION_REVISIT_PREREQUISITES_MISSING"; return false; }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var candidate in definitions)
            {
                if (candidate == null || !ids.Add(candidate.SceneId))
                { selected = null; situation = null; reason = "AUTOMATIC_CATALOG_INVALID"; return false; }
                if (!IsApprovedProductionRevisit(candidate) || !facts.MatchesStoredPrerequisites(candidate, out _)) continue;
                var context = RoutineDialogueSituation.ForApprovedProductionRevisit(candidate.SceneId, candidate.ContentVersion, candidate.SituationText);
                if (!RoutineDialogueSession.CanBeginWithSituation(candidate, state, offset, slot, facts.ActivityId,
                    facts.CanMeetUnderCurrentPolicy, facts.CanMeetUnderCurrentPolicy, eligibleGeneralContext, context, out _)) continue;
                selected = candidate; situation = context;
            }
            reason = selected == null ? "NO_ELIGIBLE_PRODUCTION_REVISIT" : "";
            return selected != null;
        }

        /// <summary>Normal authored visits use actual prior conversation evidence, without confirming test situations.</summary>
        public static bool TrySelectOrdinaryRevisit(IEnumerable<RoutineDialogueDefinition> definitions, RunState state,
            int offset, int slot, string npcId, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, out RoutineDialogueDefinition selected, out string reason)
        {
            selected = null;
            if (state?.RoutineDialogue == null || definitions == null)
            { reason = "AUTOMATIC_INPUT_MISSING"; return false; }
            if (state.RoutineDialogue.HasActive && !state.RoutineDialogue.Active.CompletionCommitted)
            { reason = "RESTORE_ACTIVE_DIALOGUE_FIRST"; return false; }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            int bestLast = int.MaxValue;
            foreach (var candidate in definitions)
            {
                if (candidate == null || !ids.Add(candidate.SceneId))
                { selected = null; reason = "AUTOMATIC_CATALOG_INVALID"; return false; }
                if (!candidate.OrdinaryRevisit || candidate.NpcId != npcId || candidate.ActivityId != activityId) continue;
                if (!RoutineDialogueSession.CanBeginWithSituation(candidate, state, offset, slot, activityId,
                    npcPresent, npcNotUrgent, eligibleGeneralContext, null, out _)) continue;
                int last = -1;
                for (int i = 0; i < state.RoutineDialogue.Completed.Count; i++)
                    if (state.RoutineDialogue.Completed[i].SceneId == candidate.SceneId) last = i;
                if (selected == null || last < bestLast || (last == bestLast && string.CompareOrdinal(candidate.SceneId, selected.SceneId) < 0))
                { selected = candidate; bestLast = last; }
            }
            reason = selected == null ? "NO_ELIGIBLE_ORDINARY_REVISIT" : "";
            return selected != null;
        }

        public static bool TrySelect(IEnumerable<RoutineDialogueDefinition> definitions, RunState state,
            int offset, int slot, string npcId, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, IReadOnlyDictionary<string,RoutineDialogueSituation> confirmed,
            out RoutineDialogueDefinition selected, out RoutineDialogueSituation situation, out string reason)
        {
            selected=null; situation=null;
            if(state?.RoutineDialogue==null || definitions==null || confirmed==null)
            {reason="AUTOMATIC_INPUT_MISSING";return false;}
            if(state.RoutineDialogue.HasActive && !state.RoutineDialogue.Active.CompletionCommitted)
            {reason="RESTORE_ACTIVE_DIALOGUE_FIRST";return false;}
            var ids=new HashSet<string>(StringComparer.Ordinal);
            int bestLast=int.MaxValue;
            foreach(var candidate in definitions)
            {
                if(candidate==null || !ids.Add(candidate.SceneId))
                {selected=null;situation=null;reason="AUTOMATIC_CATALOG_INVALID";return false;}
                if(candidate.OrdinaryRevisit || !candidate.Repeatable || candidate.NpcId!=npcId || candidate.ActivityId!=activityId ||
                    !confirmed.TryGetValue(candidate.SceneId,out var context))continue;
                if(!RoutineDialogueSession.CanBeginWithSituation(candidate,state,offset,slot,activityId,
                    npcPresent,npcNotUrgent,eligibleGeneralContext,context,out _))continue;
                int last=-1;
                for(int i=0;i<state.RoutineDialogue.Completed.Count;i++)
                    if(state.RoutineDialogue.Completed[i].SceneId==candidate.SceneId)last=i;
                // Delegated deterministic policy: unseen, then least recently completed, then stable string ID.
                if(selected==null || last<bestLast || (last==bestLast && string.CompareOrdinal(candidate.SceneId,selected.SceneId)<0))
                {selected=candidate;situation=context;bestLast=last;}
            }
            reason=selected==null?"NO_CONFIRMED_ELIGIBLE_SITUATION":"";
            return selected!=null;
        }
    }
}
