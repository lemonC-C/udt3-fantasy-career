using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Caller supplies confirmed event facts. Persist with the activity checkpoint before showing results.</summary>
    public static class VisitOutcomeRecorder
    {
        public static bool TryRecordAbsence(RunState state, ActivityPlanCatalog catalog, string activityId,
            int slot, string sourceEventId, bool explicitTest, out string reason)
        {
            reason="VISIT_ABSENCE_INPUT_INVALID";
            var card=catalog?.FindCard(activityId);
            if(state?.LifeProgress?.Settlement==null || state.SaveVersion!=RunState.CurrentSaveVersion || !state.TryUpgradeLegacyVersion() ||
                state.RoutineDialogue==null || state.LifeCoreVisitActive ||
                card==null || card.EffectiveVisitsPerHalfMonth<=0 || string.IsNullOrWhiteSpace(card.OwnerNpcId.Value) ||
                slot!=state.LifeProgress.Settlement.NextSlotIndex-1 ||
                !RoutineDialogueState.ReceiptMatches(state.LifeProgress,state.HalfMonthIndex,slot,activityId) ||
                (explicitTest ? !string.IsNullOrEmpty(sourceEventId) : string.IsNullOrWhiteSpace(sourceEventId))) return false;
            var prior=state.FindVisitAbsence(state.HalfMonthIndex,slot,activityId);
            if(prior!=null)
            {
                // An existing result is immutable, including its provenance.
                bool same=prior.NpcId==card.OwnerNpcId.Value && prior.ExplicitTest==explicitTest && prior.SourceEventId==(sourceEventId??"");
                reason=same?"":"VISIT_ABSENCE_ALREADY_COMMITTED"; return same;
            }
            if(state.RoutineDialogue.HasCompletedOwner(state.HalfMonthIndex,slot,activityId) ||
                (state.RoutineDialogue.HasActive && state.RoutineDialogue.Active.MatchesOwner(state.HalfMonthIndex,slot,activityId)))
            {reason="VISIT_ALREADY_MET";return false;}
            if(state.LifeProgress.Settlement.Purchases!=null)
                foreach(var purchase in state.LifeProgress.Settlement.Purchases)
                    if(purchase!=null && purchase.BoundarySlotCount==slot+1)
                    {reason="VISIT_ALREADY_MET";return false;}
            var receipt=state.LifeProgress.Settlement.Receipts[slot];
            var outcome=new VisitOutcomeState(state.HalfMonthIndex,card.OwnerNpcId.Value,sourceEventId,explicitTest,receipt);
            if(!outcome.IsValid)return false;
            state.AddVisitAbsence(outcome); reason=""; return true;
        }
    }
}
