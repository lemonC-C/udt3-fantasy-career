using System;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {
    // Editor-only index; runtime continues to use the original branch and checkpoint graph.
    public sealed class DialogueBook : ScriptableObject {
        public UnityEngine.Object source;
        public Entry[] entries=Array.Empty<Entry>();
        [Serializable] public sealed class Entry { public string path; public DialogueSequenceManuscript manuscript; }
    }
}
