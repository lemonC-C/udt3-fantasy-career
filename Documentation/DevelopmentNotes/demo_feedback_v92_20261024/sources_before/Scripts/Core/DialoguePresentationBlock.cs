using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class DialoguePresentationBlock
    {
        [Tooltip("Canonical Dialogue Block ID when the Runtime graph already owns one.")]
        [SerializeField] private StableId dialogueBlockId;

        [Tooltip("Existing canonical CoreNode ID used as the presentation source when no Dialogue Block ID is locked.")]
        [SerializeField] private StableId sourceNodeId;

        [SerializeField] private List<DialoguePresentationVariant> variants =
            new List<DialoguePresentationVariant>();

        [Tooltip("Presentation only: group short consecutive narration lines; source text and Runtime checkpoints remain unchanged.")]
        [SerializeField] private bool allowNarrationGrouping;
        public bool AllowNarrationGrouping => allowNarrationGrouping;

        public StableId DialogueBlockId => dialogueBlockId;
        public StableId SourceNodeId => sourceNodeId;
        public IReadOnlyList<DialoguePresentationVariant> Variants => variants;
    }
}
