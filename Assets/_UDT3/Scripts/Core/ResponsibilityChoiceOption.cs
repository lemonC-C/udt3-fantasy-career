using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class ResponsibilityChoiceOption
    {
        [Header("Identity")]
        [SerializeField] private StableId choiceId;
        [SerializeField] private string branchId;

        [Header("Presentation")]
        [SerializeField] private StableId displayTextKey;

        [Header("Diagnostic Reference")]
        [SerializeField] private StableId jobId;

        [Header("Flow")]
        [SerializeField] private StableId nextNodeId;

        public StableId ChoiceId => choiceId;
        public string BranchId => branchId;
        public StableId DisplayTextKey => displayTextKey;
        public StableId JobId => jobId;
        public StableId NextNodeId => nextNodeId;
    }
}
