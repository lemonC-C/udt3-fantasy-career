using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    // Technical save provenance. Values are not gameplay Stable IDs or authored content.
    public enum CoreContentMigrationStrategy
    {
        CurrentFreshOpening = 0,
        PreserveCompletedHistory = 1,
        RestartCleanOpening = 2,
        PreserveResponsibilityAtStyle = 3,
        PreserveStyleAtCurrentAction = 4,
        PreserveCurrentPosition = 5
    }

    [Serializable]
    public sealed class CoreContentMigrationReceipt
    {
        [SerializeField] private StableId eventId;
        [SerializeField] private int targetContentVersion;
        [SerializeField] private StableId previousNodeId;
        [SerializeField] private bool hasPreviousActiveSnapshot;
        [SerializeField] private ActiveCoreEventState previousActiveCoreState;
        [SerializeField] private CoreContentMigrationStrategy strategy;

        public StableId EventId => eventId;
        public int TargetContentVersion => targetContentVersion;
        public StableId PreviousNodeId => previousNodeId;
        public ActiveCoreEventState PreviousActiveCoreState => hasPreviousActiveSnapshot ? previousActiveCoreState : null;
        public CoreContentMigrationStrategy Strategy => strategy;
        internal bool IsValid => !string.IsNullOrWhiteSpace(eventId.Value) && targetContentVersion > 0 &&
            Enum.IsDefined(typeof(CoreContentMigrationStrategy), strategy) &&
            (!hasPreviousActiveSnapshot || (previousActiveCoreState != null && previousActiveCoreState.EventId.Value == eventId.Value));

        internal CoreContentMigrationReceipt(string eventId, int targetVersion, string previousNode,
            ActiveCoreEventState previousActive, CoreContentMigrationStrategy strategy)
        {
            this.eventId = new StableId(eventId);
            targetContentVersion = targetVersion;
            previousNodeId = new StableId(previousNode ?? "");
            hasPreviousActiveSnapshot = previousActive != null;
            previousActiveCoreState = previousActive == null ? null :
                JsonUtility.FromJson<ActiveCoreEventState>(JsonUtility.ToJson(previousActive));
            this.strategy = strategy;
        }
    }
}
