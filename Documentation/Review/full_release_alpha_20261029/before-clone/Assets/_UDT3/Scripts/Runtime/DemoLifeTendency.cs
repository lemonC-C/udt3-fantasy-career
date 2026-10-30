using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Game choice observations, not a psychological test or a probability.</summary>
    public static class DemoLifeTendency
    {
        private const string LegacyPrefix = "TAG_DEMO_LIFE_V1_";
        private const string Sides = "EISNTFJP";
        public const string InterpretationVersion = "GAME_FREQUENCY_V2_20261027";

        // Historical reference only. V2 never uses these weights.
        [Serializable] public sealed class Rule
        { public string questionId, choiceId, npcId, side, text, reason, source; public int weight; }
        [Serializable] public sealed class Rules
        { public int schemaVersion, coreWeight, npcAxisCap; public Rule[] entries; }
        [Serializable] public sealed class ObservationRule
        {
            public string questionId, choiceId, npcId, axis, side, text, reason, source;
            public string sceneId, nodeId, category, strength, confidence;
            public bool eligible, freelyExpressed;
        }
        [Serializable] public sealed class ObservationRules
        {
            public int schemaVersion;
            public string observationPolicy, interpretationVersion;
            public ObservationRule[] entries;
        }
        [Serializable] public sealed class ObservationContext
        {
            public int halfMonthOffset, slotIndex = -1, contentVersion;
            public string sceneId, nodeId, activityId;
            public bool forced, availabilityKnown;
            public string[] availableChoiceIds;
        }
        [Serializable] public sealed class Observation
        { public DemoChoiceObservation observation; public bool counted; }
        [Serializable] public sealed class Snapshot
        {
            public int schemaVersion = 2;
            public string interpretationVersion = InterpretationVersion;
            public string activityInterpretationVersion = DemoActivityTendency.InterpretationVersion;
            public string type = "????";
            // E, I, S, N, T, F, J, P. Strength never changes a count.
            public int[] counts = new int[8];
            public List<Observation> observations = new List<Observation>();
        }

        private static Rules legacyRules;
        private static ObservationRules observationRules;
        public static Rules Catalog => legacyRules ?? (legacyRules = Load<Rules>("Demo/LifeChoiceEvidenceV1"));
        public static ObservationRules ObservationCatalog => observationRules ?? (observationRules = LoadObservationRules());
        private static T Load<T>(string resource) where T : class
        {
            var asset = Resources.Load<TextAsset>(resource);
            if (asset == null) throw new InvalidOperationException("성향 관찰 규칙이 없습니다: " + resource);
            return JsonUtility.FromJson<T>(asset.text);
        }
        private static ObservationRules LoadObservationRules()
        {
            var result = Load<ObservationRules>("Demo/LifeChoiceObservationsV2");
            if (result == null || result.schemaVersion != 2 || result.entries == null ||
                result.interpretationVersion != InterpretationVersion || result.observationPolicy != "unique_question_once")
                throw new InvalidOperationException("성향 관찰 규칙 버전을 확인해 주세요.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rule in result.entries)
                if (rule == null || string.IsNullOrWhiteSpace(rule.questionId) ||
                    string.IsNullOrWhiteSpace(rule.choiceId) || !ids.Add(rule.choiceId) ||
                    string.IsNullOrEmpty(rule.side) || rule.side.Length != 1 ||
                    Sides.IndexOf(rule.side[0]) < 0 || rule.axis != Axis(rule.side[0]))
                    throw new InvalidOperationException("성향 관찰 규칙이 올바르지 않습니다.");
            return result;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { legacyRules = null; observationRules = null; }
        private static ObservationRule Find(string choice) => Array.Find(ObservationCatalog.entries, rule => rule.choiceId == choice);
        private static string Axis(char side) => new[] { "EI", "SN", "TF", "JP" }[Sides.IndexOf(side) / 2];

        public static bool Record(RunState run, string choice) => Record(run, choice, null);
        /// <returns>True for the first answer to a question. Later occurrences remain raw history only.</returns>
        public static bool Record(RunState run, string choice, ObservationContext context)
        {
            if (!DemoExperiencePolicy.Enabled || run?.MemoryState == null) return false;
            var rule = Find(choice);
            if (rule == null || !rule.eligible || !rule.freelyExpressed) return false;
            context = context ?? new ObservationContext { halfMonthOffset = run.HalfMonthIndex };
            var observation = FromRule(rule, context, "captured");
            if (context.forced || (context.availabilityKnown && (context.availableChoiceIds == null ||
                context.availableChoiceIds.Length < 2 || Array.IndexOf(context.availableChoiceIds, choice) < 0)))
            {
                // Preserve exclusion through completion/reload so legacy reconstruction cannot undo it.
                run.GetOrCreateDemoChoiceHistory().Exclude(observation.occurrenceId);
                return false;
            }
            if (!MatchesRule(observation)) return false;
            bool countedBefore = false;
            foreach (var entry in BuildSnapshot(run).observations)
                if (entry.counted && entry.observation.questionId == rule.questionId &&
                    entry.observation.occurrenceId != observation.occurrenceId) countedBefore = true;
            bool added = run.GetOrCreateDemoChoiceHistory().TryAdd(observation);
            return added && !countedBefore;
        }
        private static DemoChoiceObservation FromRule(ObservationRule rule, ObservationContext context, string origin)
        {
            string scene = string.IsNullOrEmpty(context.sceneId) ? rule.sceneId : context.sceneId;
            return new DemoChoiceObservation {
                schemaVersion = 2, ruleVersion = InterpretationVersion, origin = origin,
                questionId = rule.questionId, choiceId = rule.choiceId, npcId = rule.npcId,
                axis = rule.axis, side = rule.side, strength = rule.strength, confidence = rule.confidence,
                source = rule.source, sceneId = scene,
                nodeId = string.IsNullOrEmpty(context.nodeId) ? rule.nodeId : context.nodeId,
                activityId = context.activityId ?? "", contentVersion = context.contentVersion,
                halfMonthOffset = context.halfMonthOffset, slotIndex = context.slotIndex,
                occurrenceId = context.halfMonthOffset + ":" + context.slotIndex + ":" + scene + ":" + rule.questionId,
                forced = context.forced, availabilityKnown = context.availabilityKnown,
                availableChoiceIds = context.availableChoiceIds == null ? Array.Empty<string>() : (string[])context.availableChoiceIds.Clone()
            };
        }

        private static bool MatchesRule(DemoChoiceObservation saved)
        {
            if (saved == null || saved.ruleVersion != InterpretationVersion) return false;
            var rule = Find(saved.choiceId);
            return rule != null && rule.eligible && rule.freelyExpressed && saved.questionId == rule.questionId &&
                saved.axis == rule.axis && saved.side == rule.side && saved.npcId == rule.npcId &&
                saved.source == rule.source && saved.strength == rule.strength && saved.confidence == rule.confidence &&
                saved.occurrenceId == saved.halfMonthOffset + ":" + saved.slotIndex + ":" + saved.sceneId + ":" + saved.questionId &&
                saved.halfMonthOffset >= 0 && saved.slotIndex >= -1 && saved.contentVersion >= 0;
        }
        public static bool ValidateHistory(RunState run)
        {
            var history = run?.DemoChoiceHistory;
            if (history == null) return true;
            if (!history.Validate()) return false;
            if (history.Entries != null)
                foreach (var saved in history.Entries)
                    if (saved.ruleVersion == DemoActivityTendency.InterpretationVersion
                        ? !DemoActivityTendency.MatchesRule(saved) : !MatchesRule(saved)) return false;
            return true;
        }

        /// <summary>Pure projection. Confirmed old choices use V2 with reconstructed provenance.
        /// Missing exposure data stays unknown; it is never invented from the catalog.</summary>
        public static Snapshot BuildSnapshot(RunState run)
        {
            var result = new Snapshot();
            if (run?.MemoryState == null) return result;
            var observations = new List<DemoChoiceObservation>();
            var occurrences = new HashSet<string>(StringComparer.Ordinal);
            var capturedChoices = new HashSet<string>(StringComparer.Ordinal);
            if (run.DemoChoiceHistory?.Entries != null)
                foreach (var saved in run.DemoChoiceHistory.Entries)
                {
                    if (saved == null || saved.forced || !MatchesRule(saved)) continue;
                    if (occurrences.Add(saved.occurrenceId)) observations.Add(saved.Clone());
                    capturedChoices.Add(saved.choiceId);
                }
            void Restore(string choice, int halfMonth, int slot, string scene = "", int content = 0, string activity = "")
            {
                var rule = Find(choice);
                if (rule == null || !rule.eligible || !rule.freelyExpressed) return;
                var restored = FromRule(rule, new ObservationContext { halfMonthOffset = halfMonth, slotIndex = slot,
                    sceneId = scene, contentVersion = content, activityId = activity }, "legacy_reconstructed");
                if (run.DemoChoiceHistory?.IsExcluded(restored.occurrenceId) == true)
                { capturedChoices.Add(choice); return; }
                if (occurrences.Add(restored.occurrenceId)) observations.Add(restored);
                capturedChoices.Add(choice);
            }
            if (run.RoutineDialogue?.Completed != null)
                foreach (var completed in run.RoutineDialogue.Completed)
                    if (completed != null && !string.IsNullOrEmpty(completed.ChoiceId))
                        Restore(completed.ChoiceId, completed.HalfMonthOffset, completed.SlotIndex,
                            completed.SceneId, completed.ContentVersion, completed.ActivityId);
            var active = run.RoutineDialogue?.Active;
            if (active != null && !string.IsNullOrEmpty(active.ChoiceId))
                Restore(active.ChoiceId, active.HalfMonthOffset, active.SlotIndex, active.SceneId, active.ContentVersion, active.ActivityId);
            for (int i = 1; i <= 3; i++)
                if (run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_FIRST_" + i) && !capturedChoices.Contains("DEMO_CHIEF_FIRST_" + i))
                    Restore("DEMO_CHIEF_FIRST_" + i, 0, -1);
            if (run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_SECOND_1"))
            { if (!capturedChoices.Contains("DEMO_CHIEF_SECOND_1")) Restore("DEMO_CHIEF_SECOND_1", 0, -1); }
            else if (run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION") && !capturedChoices.Contains("DEMO_CHIEF_SECOND_2"))
                Restore("DEMO_CHIEF_SECOND_2", 0, -1);
            foreach (var tag in run.MemoryState.GlobalTags)
                if (!string.IsNullOrEmpty(tag.Value) && tag.Value.StartsWith(LegacyPrefix, StringComparison.Ordinal))
                {
                    string choice = tag.Value.Substring(LegacyPrefix.Length);
                    if (!capturedChoices.Contains(choice)) Restore(choice, -1, -1);
                }
            observations.Sort((a, b) => { int n = a.halfMonthOffset.CompareTo(b.halfMonthOffset); return n != 0 ? n : a.slotIndex.CompareTo(b.slotIndex); });
            var questions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var observation in observations) Add(result, observation, questions.Add(observation.questionId));

            // Core: one current event observation, with no weight or archived history.
            var events = new HashSet<string>(StringComparer.Ordinal);
            if (run.StyleState?.Observations != null)
                foreach (var core in run.StyleState.Observations)
                {
                    string side = core?.Side.Value;
                    if (core == null || string.IsNullOrEmpty(core.EventId.Value) || side == null ||
                        !side.StartsWith("STYLE_", StringComparison.Ordinal) || side.Length != 7 ||
                        Sides.IndexOf(side[6]) < 0 || !events.Add(core.EventId.Value)) continue;
                    Add(result, new DemoChoiceObservation {
                        schemaVersion = 2, ruleVersion = InterpretationVersion, origin = "core_style",
                        occurrenceId = "CORE:" + core.EventId.Value, questionId = "CORE:" + core.EventId.Value,
                        choiceId = core.StyleChoiceId.Value, sceneId = core.EventId.Value,
                        axis = Axis(side[6]), side = side[6].ToString(), strength = "strong",
                        source = "StyleState.Observations", halfMonthOffset = -1, slotIndex = -1,
                        availabilityKnown = false, availableChoiceIds = Array.Empty<string>() }, true);
                }
            DemoActivityTendency.AppendTo(result, run);
            var type = new System.Text.StringBuilder();
            for (int i = 0; i < Sides.Length; i += 2)
                type.Append(result.counts[i] == result.counts[i + 1] ? '?' : result.counts[i] > result.counts[i + 1] ? Sides[i] : Sides[i + 1]);
            result.type = type.ToString();
            return result;
        }
        private static void Add(Snapshot snapshot, DemoChoiceObservation observation, bool counted)
        {
            int side = string.IsNullOrEmpty(observation.side) ? -1 : Sides.IndexOf(observation.side[0]);
            if (side < 0) return;
            if (counted) snapshot.counts[side]++;
            snapshot.observations.Add(new Observation { observation = observation, counted = counted });
        }
        public static string TypePreview(RunState run) => BuildSnapshot(run).type;
        public static string JobPreview(RunState run)
        {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            if (run?.JobEvidenceState?.PrimarySelections != null)
                foreach (var record in run.JobEvidenceState.PrimarySelections)
                { counts.TryGetValue(record.JobId.Value, out int n); counts[record.JobId.Value] = n + 1; }
            string best = ""; int max = 0; bool tie = false;
            foreach (var item in counts)
                if (item.Value > max) { max = item.Value; best = item.Key; tie = false; }
                else if (item.Value == max) tie = true;
            if (tie) return "";
            switch (best)
            {
                case "JOB_ARTISAN": return "제작자";
                case "JOB_GUARDIAN": return "수호자";
                case "JOB_TRADER": return "교역가";
                case "JOB_MESSENGER": return "전달자";
                default: return "";
            }
        }
        public static string EndingPreview(RunState run)
        {
            string job = JobPreview(run);
            if (string.IsNullOrEmpty(job)) return "아직은 성향과 직업의 가능성을 더 살펴봐야겠군요.";
            return "당신은 ‘" + TypePreview(run) + " 성향의 " + job + "’가 될 가능성이 보이는군요?";
        }
    }
}
