using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class ResponsibilityChoiceSet
    {
        [Header("Identity")]
        [SerializeField] private StableId choiceSetId;

        [Header("Options")]
        [SerializeField] private List<ResponsibilityChoiceOption> options =
            new List<ResponsibilityChoiceOption>();

        public StableId ChoiceSetId => choiceSetId;
        public IReadOnlyList<ResponsibilityChoiceOption> Options => options;

        public ResponsibilityChoiceOption FindOptionByBranchId(string branchId)
        {
            if (string.IsNullOrWhiteSpace(branchId) || options == null)
            {
                return null;
            }

            for (int i = 0; i < options.Count; i++)
            {
                ResponsibilityChoiceOption option = options[i];

                if (option != null && option.BranchId == branchId)
                {
                    return option;
                }
            }

            return null;
        }
    }
}
