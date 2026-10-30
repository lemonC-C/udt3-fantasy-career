using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class JobSelectionEvidenceRecord
    {
        [SerializeField] private StableId operationId;
        [SerializeField] private StableId eventId;
        [SerializeField] private StableId responsibilityChoiceId;
        [SerializeField] private StableId jobId;

        public StableId OperationId => operationId;
        public StableId EventId => eventId;
        public StableId ResponsibilityChoiceId => responsibilityChoiceId;
        public StableId JobId => jobId;

        public JobSelectionEvidenceRecord(
            StableId operationId,
            StableId eventId,
            StableId responsibilityChoiceId,
            StableId jobId)
        {
            this.operationId = operationId;
            this.eventId = eventId;
            this.responsibilityChoiceId = responsibilityChoiceId;
            this.jobId = jobId;
        }
    }
}
