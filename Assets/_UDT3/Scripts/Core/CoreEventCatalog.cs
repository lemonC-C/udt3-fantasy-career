using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [CreateAssetMenu(
        fileName = "CoreEventCatalog",
        menuName = "UDT3/Core Event Catalog")]
    public class CoreEventCatalog : ScriptableObject
    {
        [SerializeField] private StableId defaultEventId;

        [SerializeField] private List<CoreEventDefinition> coreEvents =
            new List<CoreEventDefinition>();

        // Content policy supplied by the approved Registry. Historical raw
        // receipts remain in the save and are never renamed to another job.
        [SerializeField] private List<StableId> retiredJobIds = new List<StableId>();

        public StableId DefaultEventId => defaultEventId;
        public IReadOnlyList<CoreEventDefinition> CoreEvents => coreEvents;
        public IReadOnlyList<StableId> RetiredJobIds => retiredJobIds;

        public CoreEventDefinition FindEvent(
            string eventId)
        {
            if (string.IsNullOrWhiteSpace(
                    eventId) ||
                coreEvents == null)
            {
                return null;
            }

            for (int i = 0;
                 i < coreEvents.Count;
                 i++)
            {
                CoreEventDefinition coreEvent =
                    coreEvents[i];

                if (coreEvent != null &&
                    coreEvent.EventId.Value ==
                    eventId)
                {
                    return coreEvent;
                }
            }

            return null;
        }

        public CoreEventDefinition FindDefaultEvent()
        {
            return FindEvent(
                defaultEventId.Value);
        }
    }
}
