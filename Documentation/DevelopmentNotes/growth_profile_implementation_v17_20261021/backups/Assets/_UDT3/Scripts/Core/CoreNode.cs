using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class CoreNode
    {
        [Header("Identity")]
        [SerializeField] private StableId nodeId;
        [SerializeField] private StableId nodeType;

        [Header("Scene")]
        [SerializeField] private StableId sceneLocationId;
        [SerializeField] private StableId dialogueBlockId;

        [SerializeField] private List<StableId> sceneCueIds =
            new List<StableId>();

        [Header("Choice")]
        [SerializeField] private StableId choiceSetId;

        [Header("Conditions")]
        [SerializeField] private List<StableId> conditionRoutes =
            new List<StableId>();

        [Header("Results")]
        [SerializeField] private List<StableId> resultOperationIds =
            new List<StableId>();

        [Header("Flow")]
        [SerializeField] private StableId nextNodeId;

        [Tooltip("Presentation wrapper; does not change choice meaning or saved rules.")]
        [SerializeField] private string presentationMode = "ACTION_CARD";
        public string PresentationMode => presentationMode;

        public StableId NodeId => nodeId;
        public StableId NodeType => nodeType;
        public StableId SceneLocationId => sceneLocationId;
        public StableId DialogueBlockId => dialogueBlockId;
        public IReadOnlyList<StableId> SceneCueIds => sceneCueIds;
        public StableId ChoiceSetId => choiceSetId;
        public IReadOnlyList<StableId> ConditionRoutes => conditionRoutes;
        public IReadOnlyList<StableId> ResultOperationIds => resultOperationIds;
        public StableId NextNodeId => nextNodeId;
    }
}
