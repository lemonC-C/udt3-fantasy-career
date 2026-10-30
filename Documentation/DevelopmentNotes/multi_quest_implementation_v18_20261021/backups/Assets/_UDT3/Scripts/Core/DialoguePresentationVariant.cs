using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class DialoguePresentationVariant
    {
        [SerializeField] private StableId variantId;
        [SerializeField] private int priority;

        [Header("Condition")]
        [SerializeField] private string conditionType;
        [SerializeField] private StableId conditionKey;
        [SerializeField] private string conditionValue;

        [Header("Secondary Condition (Optional AND)")]
        [SerializeField] private string secondaryConditionType;
        [SerializeField] private StableId secondaryConditionKey;
        [SerializeField] private string secondaryConditionValue;

        [SerializeField] private bool fallback;

        [Header("Lines")]
        [SerializeField] private List<DialoguePresentationLine> lines =
            new List<DialoguePresentationLine>();

        public StableId VariantId => variantId;
        public int Priority => priority;
        public string ConditionType => conditionType;
        public StableId ConditionKey => conditionKey;
        public string ConditionValue => conditionValue;
        public string SecondaryConditionType => secondaryConditionType;
        public StableId SecondaryConditionKey => secondaryConditionKey;
        public string SecondaryConditionValue => secondaryConditionValue;
        public bool Fallback => fallback;
        public IReadOnlyList<DialoguePresentationLine> Lines => lines;
    }
}
