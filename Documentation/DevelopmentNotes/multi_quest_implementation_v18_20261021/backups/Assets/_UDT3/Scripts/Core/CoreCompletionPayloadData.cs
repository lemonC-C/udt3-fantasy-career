using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    /// <summary>
    /// U3 technical completion bridge.
    /// Maps an existing branch Result Node to already-confirmed completion IDs.
    /// Missing mappings must remain unresolved rather than inventing IDs.
    /// </summary>
    [Serializable]
    public class CoreCompletionPayloadData
    {
        [SerializeField] private StableId sourceResultNodeId;
        [SerializeField] private StableId resultStateId;
        [SerializeField] private StableId statVariantId;

        [SerializeField] private List<StableId> notableMemoryTagIds =
            new List<StableId>();

        [SerializeField] private List<StableId> storyRevealIds =
            new List<StableId>();

        [Header("NPC Branch Memory — U5")]
        [SerializeField] private StableId npcMemoryOperationId;
        [SerializeField] private StableId npcMemoryNpcId;
        [SerializeField] private StableId npcMemoryTagId;

        public StableId SourceResultNodeId => sourceResultNodeId;
        public StableId ResultStateId => resultStateId;
        public StableId StatVariantId => statVariantId;
        public IReadOnlyList<StableId> NotableMemoryTagIds => notableMemoryTagIds;
        public IReadOnlyList<StableId> StoryRevealIds => storyRevealIds;
        public StableId NpcMemoryOperationId => npcMemoryOperationId;
        public StableId NpcMemoryNpcId => npcMemoryNpcId;
        public StableId NpcMemoryTagId => npcMemoryTagId;
    }
}
