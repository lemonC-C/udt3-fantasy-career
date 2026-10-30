using UDT3.Core;
using UDT3.State;
namespace UDT3.Runtime
{
    /// <summary>Caller owns eligibility and disk commit. Amount and receipt come from content.</summary>
    public static class OneTimeGoldGrant
    {
        public static bool TryApply(RunState state, string receiptId, int amount)
        {
            if(state?.PlayerState == null || state.MemoryState == null ||
                !PlanXpSettlement.ValidId(receiptId) || amount <= 0) return false;
            if(state.MemoryState.ContainsGlobalTag(receiptId)) return true;
            if(!state.PlayerState.TryCreditGold(amount,state.PlayerState.Gold)) return false;
            state.MemoryState.SetGlobalTag(new StableId(receiptId),true,out _);
            return true;
        }
    }
}
