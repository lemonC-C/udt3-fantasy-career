using System.Collections.Generic;
using UDT3.State;

namespace UDT3.Runtime
{
    // Frozen confirmation XP reproduces promised wages. Policy1 additionally binds actual XP to movement causes.
    internal static class ExplorationXpOutcomeSaveEnvelope
    {
        internal static bool ValidateState(RunState run)
        {
            if (run == null) return false;
            var life = run.LifeProgress;
            if (life == null) return true;
            if (life.HasUndeclaredSettlementData) return false;
            var settlement = life.Settlement;
            if (settlement == null) return true;
            var outcomes = settlement.ExplorationOutcomes;
            if (run.SaveVersion < 21) return outcomes == null || outcomes.Count == 0;
            if (outcomes == null || settlement.Entries == null) return false;
            var slots = new HashSet<int>();
            var progress = run.ExplorationProgress;
            ExplorationXpOutcomeState latestSourceOutcome = null;
            foreach (var outcome in outcomes)
            {
                if (outcome == null || outcome.SlotIndex < 0 || outcome.SlotIndex >= settlement.Entries.Count ||
                    outcome.SlotIndex > settlement.NextSlotIndex || !slots.Add(outcome.SlotIndex)) return false;
                var actual = settlement.Entries[outcome.SlotIndex];
                if (actual == null) return false;
                try
                {
                    if (!outcome.Matches(actual.ToInput())) return false;
                    if (outcome.XpPolicyVersion != ExplorationXpPolicy.LegacyTime)
                    {
                        if (run.SaveVersion < ExplorationXpPolicy.IntroductionSaveVersion ||
                            outcome.XpPolicyVersion != ExplorationXpPolicy.ManualWholeStep ||
                            outcome.SourceRunId != run.RunId || outcome.SourceHalfMonth != life.HalfMonthOffset ||
                            progress == null || !progress.HasPayload || progress.HalfMonthOffset < outcome.SourceHalfMonth ||
                            (progress.HalfMonthOffset == outcome.SourceHalfMonth && progress.SlotIndex < outcome.SlotIndex)) return false;
                        // Earlier policy1 outcomes rederive from their own frozen causes. Only the latest outing can match Progress.
                        if (progress.HalfMonthOffset == outcome.SourceHalfMonth && progress.SlotIndex == outcome.SlotIndex &&
                            !outcome.MatchesSource(progress)) return false;
                    }
                    if (progress != null && life.HalfMonthOffset == progress.HalfMonthOffset && outcome.SlotIndex == progress.SlotIndex)
                        latestSourceOutcome = outcome;
                }
                catch (System.ArgumentException) { return false; }
                catch (System.InvalidOperationException) { return false; }
                catch (System.OverflowException) { return false; }
            }
            if (progress != null && progress.XpPolicyVersion == ExplorationXpPolicy.ManualWholeStep &&
                life.HalfMonthOffset == progress.HalfMonthOffset)
            {
                if (!ExplorationProgressState.Validate(run)) return false;
                if (latestSourceOutcome != null && !latestSourceOutcome.MatchesSource(progress)) return false;
                // A finished outing may legitimately wait for resolution. A paid one cannot lose its provenance.
                if (settlement.NextSlotIndex > progress.SlotIndex && latestSourceOutcome == null) return false;
            }
            return true;
        }

        internal static bool Validate(string json, RunState run)
        {
            if (!ValidateState(run)) return false;
            if (run.SaveVersion < 21)
            {
                if (MemoryCardSaveEnvelope.Member(json, "lifeProgress", out var oldLife) &&
                    MemoryCardSaveEnvelope.Member(oldLife, "settlement", out var oldSettlement) &&
                    MemoryCardSaveEnvelope.Member(oldSettlement, "explorationOutcomes", out var oldOutcomes))
                    return MemoryCardSaveEnvelope.Array(oldOutcomes, out var oldItems) && oldItems.Count == 0;
                return true;
            }
            var settlement = run.LifeProgress?.Settlement;
            if (settlement == null) return true;
            if (!MemoryCardSaveEnvelope.Member(json, "lifeProgress", out var life) ||
                !MemoryCardSaveEnvelope.Member(life, "settlement", out var saved) ||
                !MemoryCardSaveEnvelope.Member(saved, "explorationOutcomes", out var array) ||
                !MemoryCardSaveEnvelope.Array(array, out var outcomes) || outcomes.Count != settlement.ExplorationOutcomes.Count) return false;
            for (int i = 0; i < outcomes.Count; i++)
            {
                var item = outcomes[i];
                var state = settlement.ExplorationOutcomes[i];
                if (!Fields(item, "slotIndex", "awardedXp", "confirmedInput") || !ValidateRawCause(item, state, run.SaveVersion) ||
                    !MemoryCardSaveEnvelope.Member(item, "confirmedInput", out var input) ||
                    !Fields(input, "activityId", "statId", "primaryXp", "additionalXpInputs") ||
                    !MemoryCardSaveEnvelope.Member(input, "additionalXpInputs", out var grants) ||
                    !MemoryCardSaveEnvelope.Array(grants, out var extra) ||
                    extra.Count != state.ConfirmedInput.XpGrants.Count - 1) return false;
                foreach (var grant in extra) if (!Fields(grant, "statId", "xp")) return false;
            }
            return true;
        }

        private static bool ValidateRawCause(string json, ExplorationXpOutcomeState state, int saveVersion)
        {
            if (saveVersion >= ExplorationXpPolicy.IntroductionSaveVersion)
                return ExplorationXpPolicy.Integer(json, "xpPolicyVersion", state.XpPolicyVersion) &&
                    ExplorationXpPolicy.String(json, "xpPolicyId", state.XpPolicyId) &&
                    ExplorationXpPolicy.String(json, "xpPolicyHash", state.XpPolicyHash) &&
                    ExplorationXpPolicy.String(json, "sourceRunId", state.SourceRunId) &&
                    ExplorationXpPolicy.Integer(json, "sourceHalfMonth", state.SourceHalfMonth) &&
                    ExplorationXpPolicy.Integer(json, "sourceMovedTiles", state.SourceMovedTiles) &&
                    ExplorationXpPolicy.Integer(json, "sourceTotalHours", state.SourceTotalHours) &&
                    ExplorationXpPolicy.Number(json, "sourceExecution", state.SourceExecution);
            // Genuine pre26 outcomes omit these fields. Harmless zero/empty emission is also accepted;
            // meaningful new payload cannot be hidden under an older envelope version.
            return ExplorationXpPolicy.AbsentOrZeroInteger(json, "xpPolicyVersion") &&
                ExplorationXpPolicy.AbsentOrEmptyString(json, "xpPolicyId") && ExplorationXpPolicy.AbsentOrEmptyString(json, "xpPolicyHash") &&
                ExplorationXpPolicy.AbsentOrEmptyString(json, "sourceRunId") && ExplorationXpPolicy.AbsentOrZeroInteger(json, "sourceHalfMonth") &&
                ExplorationXpPolicy.AbsentOrZeroInteger(json, "sourceMovedTiles") && ExplorationXpPolicy.AbsentOrZeroInteger(json, "sourceTotalHours") &&
                ExplorationXpPolicy.AbsentOrZeroNumber(json, "sourceExecution");
        }

        private static bool Fields(string json, params string[] fields)
        {
            foreach (var field in fields) if (!MemoryCardSaveEnvelope.Member(json, field, out _)) return false;
            return true;
        }
    }
}
