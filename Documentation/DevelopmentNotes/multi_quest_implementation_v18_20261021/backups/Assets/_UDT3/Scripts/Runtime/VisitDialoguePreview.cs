using System;
using System.Collections.Generic;

namespace UDT3.Runtime
{
    /// <summary>
    /// Presentation-only cursor. Finishing a preview is never evidence of a completed
    /// routine conversation. This object deliberately has no RunState or effect callback.
    /// Restart from the first line when the owning activity receipt is restored.
    /// </summary>
    public sealed class VisitDialoguePreview
    {
        private readonly string[] lines;
        public int LineIndex { get; private set; }
        public int LineCount => lines.Length;
        public string CurrentText => lines.Length == 0 ? "" : lines[LineIndex];
        public bool HasNext => LineIndex + 1 < lines.Length;
        public bool IsClosed { get; private set; }

        public VisitDialoguePreview(IReadOnlyList<string> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            lines = new string[source.Count];
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(source[i]))
                    throw new ArgumentException("Preview lines must contain text.", nameof(source));
                lines[i] = source[i];
            }
        }

        public bool TryAdvance()
        {
            if (IsClosed || !HasNext) return false;
            LineIndex++;
            return true;
        }

        public bool TryClose()
        {
            if (IsClosed || HasNext) return false;
            IsClosed = true;
            return true;
        }
    }
}
