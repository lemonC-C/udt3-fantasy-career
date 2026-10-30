using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.Runtime
{
    /// <summary>Effect-free graph traversal. No RunState, disk, clock, NPC or reward rules.</summary>
    public sealed class DialogueGraphPlayback
    {
        private readonly DialogueTake take;
        private readonly List<string> decisions = new List<string>();
        private readonly List<DialogueGraphLine> visibleLines = new List<DialogueGraphLine>();
        public string NodeId { get; private set; }
        public int LineIndex { get; private set; }
        public bool Complete { get; private set; }
        public DialogueGraphNode Node => take.Find(NodeId);
        public IReadOnlyList<string> Decisions => decisions.AsReadOnly();
        public DialogueGraphLine Line => Node.choices.Length > 0 ? null : visibleLines[LineIndex];
        public int VisibleLineCount => visibleLines.Count;
        public DialogueGraphPlayback(DialogueTake definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            // Pin the exact graph/text for this playback, even if a caller edits its catalog.
            take = JsonUtility.FromJson<DialogueTake>(JsonUtility.ToJson(definition));
            take.Validate(); Move(take.openingNodeId);
        }
        public bool Advance(string expectedNode, int expectedLine)
        {
            if (Complete || NodeId != expectedNode || LineIndex != expectedLine || Node.choices.Length > 0) return false;
            if (LineIndex + 1 < visibleLines.Count) { LineIndex++; return true; }
            if (string.IsNullOrEmpty(Node.nextNodeId)) Complete = true;
            else Move(Node.nextNodeId);
            return true;
        }
        public bool Choose(string expectedNode, string choiceId)
        {
            if (Complete || NodeId != expectedNode || decisions.Contains(choiceId)) return false;
            foreach (var choice in Node.choices)
                if (choice.id == choiceId) { decisions.Add(choice.id); Move(choice.nextNodeId); return true; }
            return false;
        }
        private void Move(string node)
        {
            NodeId = node; LineIndex = 0; visibleLines.Clear();
            foreach (var line in Node.lines)
                if (string.IsNullOrEmpty(line.whenChoiceId) || decisions.Contains(line.whenChoiceId)) visibleLines.Add(line);
        }
    }
}
