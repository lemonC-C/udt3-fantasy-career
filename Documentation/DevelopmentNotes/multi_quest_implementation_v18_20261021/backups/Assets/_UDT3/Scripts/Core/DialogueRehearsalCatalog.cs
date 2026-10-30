using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable] public sealed class DialogueRehearsalCatalog
    {
        public int schemaVersion, contentVersion;
        public bool rehearsalOnly;
        public DialogueSource[] sources;
        public DialogueRehearsalScene[] scenes;
        public static DialogueRehearsalCatalog Parse(string json)
        {
            var value = JsonUtility.FromJson<DialogueRehearsalCatalog>(json);
            if (value == null || value.schemaVersion != 1 || value.contentVersion <= 0 || !value.rehearsalOnly ||
                value.scenes == null || value.scenes.Length == 0) throw new ArgumentException("Invalid rehearsal catalog.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var scene in value.scenes)
            {
                if (scene == null || string.IsNullOrWhiteSpace(scene.sceneId) || !ids.Add(scene.sceneId) ||
                    scene.productionReady || string.IsNullOrWhiteSpace(scene.title) || scene.takes == null || scene.takes.Length == 0)
                    throw new ArgumentException("Invalid rehearsal scene.");
                foreach (var take in scene.takes) take.Validate();
            }
            return value;
        }
    }
    [Serializable] public sealed class DialogueSource { public string file, sha256; }
    [Serializable] public sealed class DialogueRehearsalScene
    {
        public string sceneId, title, group, conditions;
        public bool productionReady;
        public DialogueTake[] takes;
    }
    [Serializable] public sealed class DialogueTake
    {
        public string label, openingNodeId, notice;
        public DialogueGraphNode[] nodes;
        public DialogueGraphNode Find(string id)
        {
            if (nodes != null) foreach (var node in nodes) if (node != null && node.id == id) return node;
            return null;
        }
        public void Validate()
        {
            if (nodes == null || nodes.Length == 0 || Find(openingNodeId) == null) throw new ArgumentException("Missing graph opening.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (node == null || string.IsNullOrWhiteSpace(node.id) || !ids.Add(node.id) || node.lines == null || node.choices == null ||
                    (node.lines.Length > 0) == (node.choices.Length > 0)) throw new ArgumentException("Invalid graph node.");
                if (node.choices.Length > 0 && (node.choices.Length < 2 || !string.IsNullOrEmpty(node.nextNodeId)))
                    throw new ArgumentException("Invalid decision exits.");
                if (!string.IsNullOrEmpty(node.nextNodeId) && Find(node.nextNodeId) == null) throw new ArgumentException("Missing next node.");
                foreach (var line in node.lines)
                    if (line == null || string.IsNullOrWhiteSpace(line.text) || string.IsNullOrWhiteSpace(line.speaker) ||
                        string.IsNullOrWhiteSpace(line.sourceFile) || line.sourceLine <= 0)
                        throw new ArgumentException("Dialogue requires source provenance.");
                foreach (var choice in node.choices)
                    if (choice == null || string.IsNullOrWhiteSpace(choice.id) || !ids.Add(choice.id) || string.IsNullOrWhiteSpace(choice.text) ||
                        Find(choice.nextNodeId) == null || (!choice.reviewControl && (string.IsNullOrWhiteSpace(choice.sourceFile) || choice.sourceLine <= 0)))
                        throw new ArgumentException("Invalid decision or source provenance.");
            }
            var reached = new HashSet<string>(StringComparer.Ordinal);
            Visit(openingNodeId, new HashSet<string>(), new HashSet<string>(), reached);
            if (reached.Count != nodes.Length) throw new ArgumentException("Unreachable graph nodes.");
        }
        private void Visit(string id, HashSet<string> path, HashSet<string> selected, HashSet<string> reached)
        {
            if (!path.Add(id)) throw new ArgumentException("Dialogue graph cycle.");
            reached.Add(id);
            var node = Find(id);
            if (node.lines.Length > 0)
            {
                bool visible = false;
                foreach (var line in node.lines) if (string.IsNullOrEmpty(line.whenChoiceId) || selected.Contains(line.whenChoiceId)) visible = true;
                if (!visible) throw new ArgumentException("Branch resolves to an empty line block.");
            }
            foreach (var choice in node.choices)
            {
                var nextSelected = new HashSet<string>(selected) { choice.id };
                Visit(choice.nextNodeId, new HashSet<string>(path), nextSelected, reached);
            }
            if (!string.IsNullOrEmpty(node.nextNodeId)) Visit(node.nextNodeId, path, selected, reached);
        }
    }
    [Serializable] public sealed class DialogueGraphNode
    {
        public string id, nextNodeId, notice;
        public DialogueGraphLine[] lines;
        public DialogueGraphChoice[] choices;
    }
    [Serializable] public sealed class DialogueGraphLine
    {
        public string speaker, text, sourceFile, partId, whenChoiceId;
        public int sourceLine;
    }
    [Serializable] public sealed class DialogueGraphChoice
    {
        public string id, text, nextNodeId, sourceFile, preview;
        public int sourceLine;
        public bool reviewControl;
    }
}
