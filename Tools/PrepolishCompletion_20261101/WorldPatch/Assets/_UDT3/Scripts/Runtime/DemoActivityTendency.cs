using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>One weak game-flavor tag per committed activity slot; repeated activities count again.</summary>
    public static class DemoActivityTendency
    {
        public const string InterpretationVersion = "GAME_ACTIVITY_FREQUENCY_V1_20261027";
        private const string Sides = "EISNTFJP";
        private const string CompletionQuestion = "ACTIVITY_COMPLETION";
        [Serializable] public sealed class ActivityRule
        {
            public string activityId, modeId, side, axis, text, description, reason, strength, source;
        }
        [Serializable] public sealed class ActivityRules
        {
            public int schemaVersion;
            public string interpretationVersion, observationPolicy;
            public ActivityRule[] entries;
        }
        private static ActivityRules rules;
        public static ActivityRules Catalog => rules ?? (rules = Load());
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { rules = null; }
        private static ActivityRules Load()
        {
            var asset = Resources.Load<TextAsset>("Demo/ActivityTendencyObservationsV1");
            var loaded = asset == null ? null : JsonUtility.FromJson<ActivityRules>(asset.text);
            if (loaded == null || loaded.schemaVersion != 1 || loaded.interpretationVersion != InterpretationVersion ||
                loaded.observationPolicy != "completed_activity_occurrence_repeat_allowed" || loaded.entries == null)
                throw new InvalidOperationException("활동 성향 관찰 규칙을 확인해 주세요.");
            // Additive full-game policy under the 2026-11-01 production delegation.
            // One E observation for the act of cooperating, not an NPC/ability personality diagnosis.
            // Old resource rows and all captured interpretations remain byte-for-byte unchanged.
            var combined=new List<ActivityRule>(loaded.entries);
            foreach(string id in JointWorkPresentation.ActivityIds)combined.Add(new ActivityRule {
                activityId=id,modeId=JointWorkPresentation.ModeId,side="E",axis="EI",
                text=JointWorkPresentation.TitleFor(id),description=JointWorkPresentation.ExecutionFor(id),
                reason="서로 맡을 일을 나누고 동료와 호흡을 맞추는 활동을 E 방향의 약한 게임 태그로 관찰한다.",
                strength="weak",source="DELEGATED_FULLGAME_JOINT_V1_20261101" });
            loaded.entries=combined.ToArray();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in loaded.entries)
                if (entry == null || string.IsNullOrEmpty(entry.activityId) || !ids.Add(entry.activityId) ||
                    string.IsNullOrEmpty(entry.side) || entry.side.Length != 1 || Sides.IndexOf(entry.side[0]) < 0 ||
                    entry.axis != new[] { "EI", "SN", "TF", "JP" }[Sides.IndexOf(entry.side[0]) / 2] ||
                    entry.strength != "weak" || string.IsNullOrWhiteSpace(entry.source))
                    throw new InvalidOperationException("활동 성향 태그가 올바르지 않습니다.");
            return loaded;
        }
        private static ActivityRule Find(string activityId) => Array.Find(Catalog.entries, entry => entry.activityId == activityId);
        private static string Occurrence(int halfMonth, int slot) => "ACTIVITY:" + halfMonth + ":" + slot;

        /// <summary>Requires the receipt actually committed by this player's current progression.
        /// A plan selection, canceled draft, copied receipt or result animation cannot create evidence.</summary>
        public static bool RecordCompleted(RunState run, HalfMonthXpProgression progression,
            PlanXpReceipt receipt, bool forced = false)
        {
            if (run?.MemoryState == null || progression == null || receipt == null ||
                !ReferenceEquals(progression.Player, run.PlayerState) || progression.HalfMonthOffset != run.HalfMonthIndex ||
                progression.Settlement?.Receipts == null || progression.Plan == null ||
                receipt.SlotIndex < 0 || receipt.SlotIndex >= progression.Settlement.Receipts.Count ||
                receipt.SlotIndex >= progression.Plan.SlotCount ||
                !ReferenceEquals(progression.Settlement.Receipts[receipt.SlotIndex], receipt) ||
                progression.Plan.GetSlot(receipt.SlotIndex) != receipt.ActivityId) return false;
            var rule = Find(receipt.ActivityId);
            if (rule == null) return false;
            string occurrence = Occurrence(progression.HalfMonthOffset, receipt.SlotIndex);
            if (forced)
            { run.GetOrCreateDemoChoiceHistory().Exclude(occurrence); return false; }
            var observation = new DemoChoiceObservation {
                schemaVersion = 2, ruleVersion = InterpretationVersion, origin = "captured",
                halfMonthOffset = progression.HalfMonthOffset, slotIndex = receipt.SlotIndex, contentVersion = 1,
                occurrenceId = occurrence, questionId = CompletionQuestion, choiceId = rule.activityId,
                activityId = rule.activityId, npcId = "", sceneId = CompletionQuestion, nodeId = "COMMITTED_RECEIPT",
                axis = rule.axis, side = rule.side, source = rule.source, strength = rule.strength,
                confidence = "game_activity_weak", forced = false,
                // Availability at planning time is not known from a completion receipt.
                availabilityKnown = false, availableChoiceIds = Array.Empty<string>()
            };
            return run.GetOrCreateDemoChoiceHistory().TryAdd(observation);
        }

        internal static bool MatchesRule(DemoChoiceObservation saved)
        {
            if (saved == null || saved.schemaVersion != 2 || saved.ruleVersion != InterpretationVersion ||
                saved.origin != "captured" || saved.forced || saved.halfMonthOffset < 0 || saved.slotIndex < 0 ||
                saved.occurrenceId != Occurrence(saved.halfMonthOffset, saved.slotIndex) ||
                saved.questionId != CompletionQuestion || saved.activityId != saved.choiceId ||
                saved.sceneId != CompletionQuestion || saved.nodeId != "COMMITTED_RECEIPT" ||
                saved.contentVersion != 1 || saved.npcId != "" || saved.availabilityKnown ||
                saved.availableChoiceIds == null || saved.availableChoiceIds.Length != 0) return false;
            var rule = Find(saved.activityId);
            return rule != null && saved.axis == rule.axis && saved.side == rule.side && saved.source == rule.source &&
                saved.strength == rule.strength && saved.confidence == "game_activity_weak";
        }
        internal static void AppendTo(DemoLifeTendency.Snapshot snapshot, RunState run)
        {
            if (run?.DemoChoiceHistory?.Entries == null) return;
            var occurrences = new HashSet<string>(StringComparer.Ordinal);
            foreach (var saved in run.DemoChoiceHistory.Entries)
            {
                if (saved?.ruleVersion != InterpretationVersion || !MatchesRule(saved) ||
                    run.DemoChoiceHistory.IsExcluded(saved.occurrenceId) || !occurrences.Add(saved.occurrenceId)) continue;
                snapshot.counts[Sides.IndexOf(saved.side[0])]++;
                snapshot.observations.Add(new DemoLifeTendency.Observation { observation = saved.Clone(), counted = true });
            }
        }
    }
}
