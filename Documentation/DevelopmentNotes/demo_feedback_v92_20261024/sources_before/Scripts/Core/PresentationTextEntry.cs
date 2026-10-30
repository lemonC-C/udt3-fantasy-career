using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class PresentationTextEntry
    {
        [SerializeField] private StableId sourceId;

        [TextArea(1, 4)]
        [SerializeField] private string text;

        public StableId SourceId => sourceId;
        public string Text => text;
    }
}
