using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class StyleChoiceOption
    {
        [Header("Identity")]
        [SerializeField] private StableId choiceId;

        [Header("Presentation")]
        [SerializeField] private StableId displayTextKey;
        [SerializeField] private StableId actionDescriptionKey;

        [Header("Style")]
        [SerializeField] private StableId styleSide;

        [Header("Flow")]
        [SerializeField] private StableId nextNodeId;

        public StableId ChoiceId => choiceId;
        public StableId DisplayTextKey => displayTextKey;
        public StableId ActionDescriptionKey => actionDescriptionKey;
        public StableId StyleSide => styleSide;
        public StableId NextNodeId => nextNodeId;
    }
}
