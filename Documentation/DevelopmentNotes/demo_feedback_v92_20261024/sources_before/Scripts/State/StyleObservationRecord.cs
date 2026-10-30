using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class StyleObservationRecord
    {
        [SerializeField] private StableId operationId;
        [SerializeField] private StableId eventId;
        [SerializeField] private StableId styleChoiceId;
        [SerializeField] private StableId axis;
        [SerializeField] private StableId side;
        [SerializeField] private int weight;

        public StableId OperationId => operationId;
        public StableId EventId => eventId;
        public StableId StyleChoiceId => styleChoiceId;
        public StableId Axis => axis;
        public StableId Side => side;
        public int Weight => weight;

        public StyleObservationRecord(
            StableId operationId,
            StableId eventId,
            StableId styleChoiceId,
            StableId axis,
            StableId side,
            int weight)
        {
            this.operationId = operationId;
            this.eventId = eventId;
            this.styleChoiceId = styleChoiceId;
            this.axis = axis;
            this.side = side;
            this.weight = weight;
        }
    }
}
