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

            if (runState.SaveVersion >= 18 && !runState.ValidateMemoryCardEnvelope())
            {
                Debug.LogError("[UDT3] RunState JSON Serialize 실패 | 기억 카드 저장 이력이 유효하지 않습니다.");
                return false;
            }
            if(runState.SaveVersion>=20 && !runState.ValidateCombatProgress())return false;
            if(runState.SaveVersion>=21 && (!runState.ValidateTrustQuestEnvelope() || !ExplorationProgressState.Validate(runState)))return false;
            if(!ExplorationXpOutcomeSaveEnvelope.ValidateState(runState))return false;
            if(!TerminalInterruptionSaveEnvelope.ValidateState(runState))return false;

            json =
                JsonUtility.ToJson(
                    runState,
                    prettyPrint);

            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Serialize 실패 | JSON이 비어 있습니다.");

                return false;
            }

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

            runState =
                JsonUtility.FromJson<RunState>(
                    json);

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] RunState JSON Deserialize 실패 | RunState 복원 결과가 null입니다.");

                return false;
            }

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
