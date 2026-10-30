using System;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Read-only facts from the current committed activity. A visit receipt is not proof of NPC presence.</summary>
    public sealed class RoutineVisitFacts
    {
        public string NpcId { get; private set; }
        public string ActivityId { get; private set; }
        public int HalfMonthOffset { get; private set; }
        public int SlotIndex { get; private set; }
        public int VisitAttemptOrdinal { get; private set; }
        public int DialogueVisitOrdinal { get; private set; }
        public int CompletedConversationsThisHalfMonth { get; private set; }
        public int Stage { get; private set; }
        public bool HistoryKnown { get; private set; }
        public bool HasFirstGeneralConversation { get; private set; }
        public LifeCalendarDate Date { get; private set; }
        // A saved absence proves non-presence. Missing evidence never establishes attendance.
        public bool? NpcPresent { get; private set; }
        // Owner-approved ordinary-visit policy. This is eligibility, not evidence of a past meeting.
        public bool CanMeetUnderCurrentPolicy => NpcPresent != false;
        public bool? NpcNotUrgent => null;
        public bool? WeatherMatchesScene => null;

        public static bool TryCapture(RunState state, LifeCalendar calendar, ActivityPlanCatalog catalog,
            string activityId, int slot, out RoutineVisitFacts facts, out string reason)
        {
            facts=null;
            if(state?.RoutineDialogue==null || state.RelationStates==null || state.MemoryState==null || calendar==null || catalog==null)
            {reason="VISIT_FACTS_INPUT_MISSING";return false;}
            var card=catalog.FindCard(activityId);
            if(card==null || card.EffectiveVisitsPerHalfMonth<=0 || string.IsNullOrWhiteSpace(card.OwnerNpcId.Value))
            {reason="VISIT_FACTS_NOT_A_VISIT";return false;}
            if(state.LifeCoreVisitActive || state.HalfMonthIndex<0 || state.HalfMonthIndex>=calendar.TotalHalfMonths ||
                state.LifeProgress?.Settlement==null || slot!=state.LifeProgress.Settlement.NextSlotIndex-1 ||
                !RoutineDialogueState.ReceiptMatches(state.LifeProgress,state.HalfMonthIndex,slot,activityId) ||
                !state.RoutineDialogue.ValidateEnvelope(state.LifeProgress,false,state.MemoryState))
            {reason="VISIT_FACTS_RECEIPT_INVALID";return false;}
            var captured=new RoutineVisitFacts{NpcId=card.OwnerNpcId.Value,ActivityId=activityId,
                HalfMonthOffset=state.HalfMonthIndex,SlotIndex=slot,Date=calendar.GetDate(state.HalfMonthIndex),
                HistoryKnown=state.RoutineDialogue.HistoryKnown,Stage=state.RelationStates.GetStageOrDefault(card.OwnerNpcId.Value)};
            captured.VisitAttemptOrdinal=CountAttempts(state,activityId,slot);
            var absence=state.FindVisitAbsence(state.HalfMonthIndex,slot,activityId);
            if(absence!=null && absence.NpcId!=card.OwnerNpcId.Value){reason="VISIT_FACTS_OWNER_MISMATCH";return false;}
            captured.DialogueVisitOrdinal=CountDialogueVisits(state,activityId,slot);
            captured.NpcPresent=state.FindVisitAbsence(state.HalfMonthIndex,slot,activityId)!=null ? false : (bool?)null;
            foreach(var completed in state.RoutineDialogue.Completed)
            {
                if(completed.NpcId!=captured.NpcId)continue;
                if(!completed.Repeatable)captured.HasFirstGeneralConversation=true;
                if(completed.HalfMonthOffset==captured.HalfMonthOffset && completed.SlotIndex<=slot)
                    captured.CompletedConversationsThisHalfMonth++;
            }
            facts=captured;reason="";return true;
        }

        internal static int CountAttempts(RunState state,string activityId,int slot)
        {
            int count=0;
            if(state?.LifeProgress?.Settlement?.Receipts==null)return 0;
            foreach(var receipt in state.LifeProgress.Settlement.Receipts)
                if(receipt.SlotIndex<=slot && receipt.ActivityId==activityId)count++;
            return count;
        }

        internal static int CountDialogueVisits(RunState state,string activityId,int slot)
        {
            int count=CountAttempts(state,activityId,slot);
            if(state?.VisitAbsences!=null)foreach(var absence in state.VisitAbsences)
                if(absence.HalfMonthOffset==state.HalfMonthIndex && absence.Receipt.SlotIndex<=slot && absence.Receipt.ActivityId==activityId)count--;
            return count;
        }

        /// <summary>Only verifies already stored prerequisites; success does not confirm a scene's physical world.</summary>
        public bool MatchesStoredPrerequisites(RoutineDialogueDefinition definition,out string reason)
        {
            if(NpcPresent==false){reason="NPC_UNAVAILABLE";return false;}
            if(definition==null || definition.NpcId!=NpcId || definition.ActivityId!=ActivityId)
            {reason="VISIT_FACTS_OWNER_MISMATCH";return false;}
            if(!definition.SupportsStage(Stage)){reason="STAGE_NOT_SUPPORTED";return false;}
            if(definition.RequiresExplicitSituation && (!HistoryKnown || !HasFirstGeneralConversation))
            {reason="PRIOR_DIALOGUE_REQUIRED";return false;}
            if(definition.RequiresExplicitSituation && definition.RequiredVisitOrdinal!=DialogueVisitOrdinal)
            {reason="VISIT_ORDINAL_NOT_SUPPORTED";return false;}
            reason="";return true;
        }
    }
}
