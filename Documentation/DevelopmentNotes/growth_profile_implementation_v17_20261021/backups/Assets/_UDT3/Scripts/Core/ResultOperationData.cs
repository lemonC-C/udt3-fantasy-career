using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class ResultOperationData
    {
        [Header("Identity")]
        [SerializeField] private StableId operationId;
        [SerializeField] private StableId type;

        [Header("Payload")]
        [SerializeField] private StableId key;
        [SerializeField] private string value;

        [Header("Source")]
        [SerializeField] private StableId sourceEventId;
        [SerializeField] private StableId sourceChoiceId;

        public StableId OperationId => operationId;
        public StableId Type => type;
        public StableId Key => key;
        public string Value => value;
        public StableId SourceEventId => sourceEventId;
        public StableId SourceChoiceId => sourceChoiceId;
    }
}
