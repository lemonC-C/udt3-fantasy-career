using System.Collections.Generic;
using UnityEngine;

namespace UDT3.EditorTools
{
    // Editor-only draft; not included in player builds or RunState saves.
    public sealed class DialogueManuscriptDocument : ScriptableObject
    {
        public Object source;
        public List<string> paths = new List<string>();
        public List<string> originals = new List<string>();
        public List<string> edits = new List<string>();
        public string baseline;
    }
}
