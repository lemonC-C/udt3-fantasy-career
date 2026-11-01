using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// U2 JSON serialization bridge for RunState round-trip verification.
    ///
    /// This does NOT lock JSON as the final shipping save-file format.
    /// It verifies that the current RunState meaning can survive
    /// serialization/deserialization before disk I/O is introduced.
    /// </summary>
    public static class RunStateJsonSerializer
    {
        public static bool TrySerialize(
            RunState runState,
            out string json,
            bool prettyPrint = false)
        {
            json = "";

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Serialize 실패 | RunState가 null입니다.");

                return false;
            }

            if (!ProgressionSaveEnvelope.ValidateState(runState))
            {
                Debug.LogWarning("[UDT3] Progression profile is missing, unregistered or differs from the player binding.");
                return false;
            }

            if (!DemoLifeTendency.ValidateHistory(runState)) return false;
            if (!BirthdaySaveEnvelope.ValidateState(runState)) return false;
            if (!CoreXpSaveEnvelope.ValidateState(runState)) return false;
            if (!EndingSaveEnvelope.ValidateState(runState, out _)) return false;
            if (!CallbackService.ValidateState(runState, out _)) return false;
            if (!WorldEventService.Validate(runState, new LifeCalendar(3,5,4), out _)) return false;
            if (!FullGameMemorySupply.ValidateState(runState, out _)) return false;

            if (runState.SaveVersion >= 18 && !runState.ValidateMemoryCardEnvelope())
            {
                Debug.LogError("[UDT3] RunState JSON Serialize 실패 | 기억 카드 저장 이력이 유효하지 않습니다.");
                return false;
            }
            if(runState.SaveVersion>=20 && !runState.ValidateCombatProgress())return false;
            if(runState.SaveVersion>=21 && (!TrustQuestSaveEnvelope.ValidateState(runState) || !ExplorationProgressState.Validate(runState)))return false;
            if(!ExplorationXpOutcomeSaveEnvelope.ValidateState(runState))return false;
            if(!TerminalInterruptionSaveEnvelope.ValidateState(runState))return false;

            try { json = JsonUtility.ToJson(runState, prettyPrint); }
            catch (System.ArgumentException)
            { Debug.LogWarning("[UDT3] RunState JSON could not be serialized."); return false; }

            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Serialize 실패 | JSON이 비어 있습니다.");

                return false;
            }

            if (!CallbackSaveEnvelope.ValidateRaw(json, runState, out string callbackWriteReason))
            { json=""; Debug.LogWarning("[UDT3] Callback checkpoint serialize envelope rejected: " + callbackWriteReason); return false; }
            runState.MarkProgressionProfilePersisted();
            return true;
        }

        public static bool TryDeserialize(
            string json,
            out RunState runState)
        {
            runState = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Deserialize 실패 | JSON이 비어 있습니다.");

                return false;
            }

            try { runState = JsonUtility.FromJson<RunState>(json); }
            catch (System.ArgumentException)
            { Debug.LogWarning("[UDT3] RunState JSON is malformed."); return false; }

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Deserialize 실패 | RunState 복원 결과가 null입니다.");

                return false;
            }

            if (!BirthdaySaveEnvelope.Validate(json, runState))
            { runState = null; Debug.LogWarning("[UDT3] Birthday checkpoint envelope rejected."); return false; }

            if (!DemoLifeTendency.ValidateHistory(runState))
            { runState = null; Debug.LogWarning("[UDT3] Choice observation history rejected."); return false; }

            // Profile arithmetic must be bound before any saved receipt or old residual XP is validated.
            if (!ProgressionSaveEnvelope.ValidateAndBind(json, runState))
            {
                runState = null;
                Debug.LogWarning("[UDT3] Progression profile envelope rejected.");
                return false;
            }

            if (!CoreXpSaveEnvelope.Validate(json, runState))
            { runState = null; Debug.LogWarning("[UDT3] Core XP reward checkpoint envelope rejected."); return false; }
            if (!EndingSaveEnvelope.ValidateRaw(json, runState, out string endingReason))
            { runState = null; Debug.LogWarning("[UDT3] Ending checkpoint envelope rejected: " + endingReason); return false; }
            if (!CallbackSaveEnvelope.ValidateRaw(json, runState, out string callbackReason))
            { runState = null; Debug.LogWarning("[UDT3] Callback checkpoint envelope rejected: " + callbackReason); return false; }
            if (!WorldSaveEnvelope.Validate(json, runState, new LifeCalendar(3,5,4), out string worldReason))
            { runState = null; Debug.LogWarning("[UDT3] World checkpoint envelope rejected: " + worldReason); return false; }
            if (!FullGameMemorySupply.ValidateRaw(json, runState, out string memorySupplyReason))
            { runState = null; Debug.LogWarning("[UDT3] Memory supply checkpoint rejected: " + memorySupplyReason); return false; }

            if (runState.SaveVersion >= 18 && !MemoryCardSaveEnvelope.Validate(json, runState.MemoryCards,runState.SaveVersion))
            {
                runState = null;
                Debug.LogWarning("[UDT3] RunState JSON Deserialize 거부 | 기억 카드 저장 필드가 누락되거나 손상되었습니다.");
                return false;
            }
            if(runState.SaveVersion>=20 && !CombatSaveEnvelope.Validate(json,runState))
            { runState=null;Debug.LogWarning("[UDT3] Combat checkpoint envelope rejected.");return false; }
            if(!TrustQuestSaveEnvelope.Validate(json,runState) || !TerminalInterruptionSaveEnvelope.Validate(json,runState) ||
                !ExplorationXpOutcomeSaveEnvelope.Validate(json,runState) ||
                (runState.SaveVersion>=21 && !ExplorationSaveEnvelope.Validate(json,runState)))
            { runState=null;Debug.LogWarning("[UDT3] Trust quest / exploration checkpoint envelope rejected.");return false; }

            return true;
        }
    }
}
