using System.Globalization;
using UDT3.State;

namespace UDT3.Runtime
{
    internal static class TerminalInterruptionSaveEnvelope
    {
        internal static bool ValidateState(RunState run)
        {
            if (run == null) return false;
            var life = run.LifeProgress;
            if (life == null) return true;
            return life.IsTerminalInterruptionEnvelopeValid() &&
                (run.SaveVersion >= 21 || !life.HasTerminalInterruptionPayload);
        }

        internal static bool Validate(string json, RunState run)
        {
            if (!ValidateState(run)) return false;
            if (!MemoryCardSaveEnvelope.Member(json, "lifeProgress", out var life) || life == "null")
                return run.LifeProgress == null;
            bool schemaPresent = MemoryCardSaveEnvelope.Member(life, "terminalInterruptionSchemaVersion", out var schemaJson);
            bool settledPresent = MemoryCardSaveEnvelope.Member(life, "terminalSettledSlots", out var settledJson);
            bool skippedPresent = MemoryCardSaveEnvelope.Member(life, "terminalSkippedSlots", out var skippedJson);
            // Earlier Save21 snapshots had no terminal payload. Keep their zero/default meaning.
            if (!schemaPresent && !settledPresent && !skippedPresent)
                return run.LifeProgress == null || !run.LifeProgress.HasTerminalInterruptionPayload;
            // Partial or mistyped payloads cannot deserialize into a fabricated default boundary.
            if (!schemaPresent || !settledPresent || !skippedPresent ||
                !Integer(schemaJson, out int schema) || !Integer(settledJson, out int settled) || !Integer(skippedJson, out int skipped)) return false;
            if (run.SaveVersion < 21 || run.LifeProgress == null)
                return schema == 0 && settled == 0 && skipped == 0;
            return schema == (run.LifeProgress.IsTerminalInterrupted ? 1 : 0) &&
                settled == run.LifeProgress.TerminalSettledSlots && skipped == run.LifeProgress.TerminalSkippedSlots;
        }

        private static bool Integer(string token, out int value) =>
            int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }
}
