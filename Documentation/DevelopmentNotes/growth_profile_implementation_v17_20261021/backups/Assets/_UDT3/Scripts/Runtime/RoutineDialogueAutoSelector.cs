using System;
using System.Collections.Generic;
using UDT3.State;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>Selects only eligible, externally confirmed situations. Never creates world facts or mutates saves.</summary>
    public static class RoutineDialogueAutoSelector
    {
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
