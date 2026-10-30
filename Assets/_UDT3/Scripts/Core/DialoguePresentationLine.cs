using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public class DialoguePresentationLine
    {
        [SerializeField] private StableId speakerId;
        [SerializeField] private string speakerLabel;
        // Optional content presentation metadata. It is not a saved identity or evidence.
        // Older authoring packets leave it empty and retain their original speaker behavior.
        [SerializeField] private string displayRole;
        [TextArea(2, 6)]
        [SerializeField] private string text;

        public StableId SpeakerId => speakerId;
        public string SpeakerLabel => speakerLabel;
        public string DisplayRole => displayRole;
        public string Text => text;
    }
}
