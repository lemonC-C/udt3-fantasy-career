using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class StatGateData
    {
        [Header("Identity")]
        [SerializeField] private StableId gateId;
        [SerializeField] private StableId stage;

        [Header("Requirement")]
        [SerializeField] private StableId statId;
        [SerializeField] private int requiredValue;
        [SerializeField] private bool displayWhenLocked;
        [SerializeField] private StableId publicRequirementTextKey;

        [Header("Flow")]
        [SerializeField] private StableId enabledNextNodeId;
        [SerializeField] private StableId lockedNextNodeId;

        public StableId GateId => gateId;
        public StableId Stage => stage;
        public StableId StatId => statId;
        public int RequiredValue => requiredValue;
        public bool DisplayWhenLocked => displayWhenLocked;
        public StableId PublicRequirementTextKey => publicRequirementTextKey;
        public StableId EnabledNextNodeId => enabledNextNodeId;
        public StableId LockedNextNodeId => lockedNextNodeId;
    }
}
