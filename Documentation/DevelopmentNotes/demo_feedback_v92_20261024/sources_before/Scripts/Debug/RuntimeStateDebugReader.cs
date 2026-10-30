using System.Collections;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.Debugging
{
    public class RuntimeStateDebugReader : MonoBehaviour
    {
        [SerializeField] private CoreEventRunner coreEventRunner;

        private IEnumerator Start()
        {
            yield return null;

            if (coreEventRunner == null)
            {
                coreEventRunner =
                    Object.FindAnyObjectByType<CoreEventRunner>();
            }

            if (coreEventRunner == null ||
                coreEventRunner.RunState == null)
            {
                Debug.LogError(
                    "[UDT3] Shared RunState를 찾지 못했습니다.",
                    this);

                yield break;
            }

            RunState runState =
                coreEventRunner.RunState;

            Debug.Log(
                $"[UDT3] Shared RunState Ready | SaveVersion: {runState.SaveVersion} | RunId: {runState.RunId} | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId}",
                this);

            Debug.Log(
                $"[UDT3] PlayerState Ready | Stats: {runState.PlayerState.Stats.Count}",
                this);

            Debug.Log(
                $"[UDT3] MemoryState Ready | GlobalTags: {runState.MemoryState.GlobalTags.Count} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count}",
                this);

            int gaiusStage =
                runState.RelationStates.GetStageOrDefault(
                    "NPC_COACHMAN");

            int gaiusMemoryCount =
                runState.RelationStates.GetNpcMemoryTagCount(
                    "NPC_COACHMAN");

            Debug.Log(
                $"[UDT3] RelationState Ready | NPCRelations: {runState.RelationStates.NpcRelations.Count} | GaiusStage: {gaiusStage} | GaiusMemoryTags: {gaiusMemoryCount}",
                this);

            Debug.Log(
                $"[UDT3] EventState Ready | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                this);

            Debug.Log(
                $"[UDT3] JobEvidenceState Ready | PrimarySelections: {runState.JobEvidenceState.PrimarySelections.Count}",
                this);

            Debug.Log(
                $"[UDT3] StyleState Ready | Observations: {runState.StyleState.Observations.Count}",
                this);
        }
    }
}
