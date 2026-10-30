using UDT3.State;
namespace UDT3.Runtime
{
    internal static class CombatSaveEnvelope
    {
        internal static bool Validate(string json,RunState run)
        {
            if(!MemoryCardSaveEnvelope.Member(json,"hasCombatProgress",out var declared) ||
                declared!=(run.CombatProgress==null?"false":"true") || !run.ValidateCombatProgress())return false;
            if(run.CombatProgress!=null) {
                if(!MemoryCardSaveEnvelope.Member(json,"combatProgress",out var payload))return false;
                foreach(string field in new[]{"schemaVersion","blueprintId","playerName","definitionJson","sourceHalfMonth","recoveryPage","awaitingAdvance","outcomeShown","familiarityGranted","phase","decisions"})
                    if(!MemoryCardSaveEnvelope.Member(payload,field,out _))return false;
                if(!MemoryCardSaveEnvelope.Member(payload,"decisions",out var commands) ||
                    !MemoryCardSaveEnvelope.Array(commands,out var entries))return false;
                foreach(var entry in entries)
                    if(!MemoryCardSaveEnvelope.Member(entry,"axis",out _) || !MemoryCardSaveEnvelope.Member(entry,"cardIndex",out _))return false;
            }
            if(run.LifeProgress!=null && (!MemoryCardSaveEnvelope.Member(json,"lifeProgress",out var life) ||
                !MemoryCardSaveEnvelope.Member(life,"activityHistory",out var history) ||
                !MemoryCardSaveEnvelope.Member(history,"skippedSlots",out _)))return false;
            return true;
        }
    }
}
