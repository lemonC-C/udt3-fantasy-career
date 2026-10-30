using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class StyleChoiceSet
    {
        [Header("Identity")]
        [SerializeField] private StableId choiceSetId;
        [SerializeField] private string branchId;

        [Header("Style Axis")]
        [SerializeField] private StableId axis;
        [SerializeField] private int fitness;

        [Header("Two Options")]
        [SerializeField] private StyleChoiceOption optionLeft;
        [SerializeField] private StyleChoiceOption optionRight;

        public StableId ChoiceSetId => choiceSetId;
        public string BranchId => branchId;
        public StableId Axis => axis;
        public int Fitness => fitness;
        public StyleChoiceOption OptionLeft => optionLeft;
        public StyleChoiceOption OptionRight => optionRight;
    }
}
