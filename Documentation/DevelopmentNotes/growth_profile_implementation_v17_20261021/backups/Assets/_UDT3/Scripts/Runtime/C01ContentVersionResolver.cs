using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>New entries opt in; an existing save keeps the definition that owns its IDs.</summary>
    public static class C01ContentVersionResolver
    {
        public static CoreEventDefinition ForNewEntry(CoreEventDefinition scheduledDefinition)
        {
            if (scheduledDefinition?.EventId.Value != C01SequentialContent.EventId) return scheduledDefinition;
            return C01SequentialContent.Load();
        }

        public static CoreEventDefinition ForSavedState(CoreEventDefinition legacyDefinition, RunState state)
        {
            if (legacyDefinition?.EventId.Value != C01SequentialContent.EventId || state == null) return legacyDefinition;
            bool v3 = state.FindCoreMigrationReceipt(C01SequentialContent.EventId, C01SequentialContent.ContentVersion) != null ||
                state.CurrentEventId.Value == C01SequentialContent.EventId &&
                (state.CurrentNodeId.Value ?? "").StartsWith(C01SequentialContent.NodePrefix, StringComparison.Ordinal);
            return v3 ? C01SequentialContent.IsSequential(legacyDefinition) ? legacyDefinition : C01SequentialContent.Load() : legacyDefinition;
        }

        public static IReadOnlyList<CoreEventDefinition> ForSavedCatalog(IReadOnlyList<CoreEventDefinition> definitions, RunState state)
        {
            var selected = new List<CoreEventDefinition>();
            foreach (var definition in definitions) selected.Add(ForSavedState(definition, state));
            return selected;
        }
    }
}
