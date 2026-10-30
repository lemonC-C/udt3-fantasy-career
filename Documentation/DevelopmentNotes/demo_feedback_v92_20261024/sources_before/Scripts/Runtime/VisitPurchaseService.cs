using System;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Actual paid visit + content-defined seller rules. No dialogue, relationship or story effect.</summary>
    public static class VisitPurchaseService
    {
        public static bool TryGetSeller(VisitPurchaseDefinition definition, RunState state, LifeCalendar calendar,
            ActivityPlanCatalog catalog, PlanXpSettlement settlement, string activityId, int slot,
            out VisitPurchaseSeller seller, out string reason)
        {
            seller = null; reason = "PURCHASE_VISIT_REQUIRED";
            if (definition == null || state == null || settlement == null || !settlement.HasResources ||
                !settlement.IsPlayer(state.PlayerState) || slot != settlement.NextSlotIndex - 1 ||
                state.LifeProgress?.Settlement?.NextSlotIndex != settlement.NextSlotIndex || state.LifeCoreVisitActive)
                return false;
            if (state.VisitPrelude != null && !state.VisitPrelude.Completed)
            { reason = "PRELUDE_PENDING"; return false; }
            if (!RoutineVisitFacts.TryCapture(state, calendar, catalog, activityId, slot, out var facts, out reason)) return false;
            if (!facts.CanMeetUnderCurrentPolicy) { reason = "NPC_UNAVAILABLE"; return false; }
            seller = definition.FindSeller(facts.NpcId);
            if (seller == null || seller.ActivityId != activityId)
            { seller = null; reason = "NOT_A_SELLER"; return false; }
            if (facts.Stage < seller.MinimumStage) { seller = null; reason = "SELLER_STAGE_REQUIRED"; return false; }
            reason = null; return true;
        }

        public static bool CanPurchase(VisitPurchaseDefinition definition, RunState state, LifeCalendar calendar,
            ActivityPlanCatalog catalog, PlanXpSettlement settlement, string activityId, int slot, string itemId,
            out string reason)
        {
            if (!TryGetSeller(definition, state, calendar, catalog, settlement, activityId, slot, out var seller, out reason)) return false;
            if (definition.FindItem(itemId) == null) { reason = "UNKNOWN_PURCHASE_ITEM"; return false; }
            return settlement.CanPurchaseUniqueItem(itemId, seller.NpcId, seller.Price, out reason);
        }

        public static bool TryPurchase(VisitPurchaseDefinition definition, RunState state, LifeCalendar calendar,
            ActivityPlanCatalog catalog, PlanXpSettlement settlement, string activityId, int slot, string itemId,
            out string reason)
        {
            if (!TryGetSeller(definition, state, calendar, catalog, settlement, activityId, slot, out var seller, out reason)) return false;
            if (definition.FindItem(itemId) == null) { reason = "UNKNOWN_PURCHASE_ITEM"; return false; }
            return settlement.TryPurchaseUniqueItem(itemId, seller.NpcId, seller.Price, out reason);
        }
    }
}
