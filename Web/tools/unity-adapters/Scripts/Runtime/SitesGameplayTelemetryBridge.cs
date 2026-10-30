using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.State;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace UDT3.Runtime
{
    // Web adapter only. The production desktop sources and save format stay unchanged.
    public static class SitesGameplayTelemetryBridge
    {
        public const int MaximumObservations = 128;
        [Serializable] public sealed class ObservationPayload
        {
            public string occurrenceId, ruleVersion, choiceId, questionId, activityId, side, origin;
            public bool counted, availabilityKnown;
            public int halfMonthOffset, slotIndex;
            public string[] availableChoiceIds;
        }
        [Serializable] public sealed class Payload
        {
            public int schemaVersion = 1;
            public string build = "v122", gameRunKey, reason, type, job;
            public int halfMonthOffset;
            public int[] counts;
            public bool completed;
            public List<ObservationPayload> observations = new List<ObservationPayload>();
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int UDT3TelemetryAllowed();
        [DllImport("__Internal")] private static extern void UDT3TelemetrySnapshot(string json);
#endif
        public static void Emit(RunState run, string reason)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // No queue or network request before consent. A telemetry failure never blocks a save.
            try
            {
                if (UDT3TelemetryAllowed() != 1) return;
                string json = BuildPayload(run, reason);
                if (!string.IsNullOrEmpty(json)) UDT3TelemetrySnapshot(json);
            }
            catch (Exception) { /* Analytics is optional; gameplay and local saving continue. */ }
#endif
        }
        // Public for isolated edit-mode contract tests. It never reads a disk save or identity fields.
        public static string BuildPayload(RunState run, string reason)
        {
            if (run == null || !Guid.TryParseExact(run.RunId, "N", out _)) return null;
            var snapshot = DemoLifeTendency.BuildSnapshot(run);
            var payload = new Payload {
                gameRunKey = run.RunId, reason = SafeReason(reason), halfMonthOffset = run.HalfMonthIndex,
                type = snapshot.type, counts = (int[])snapshot.counts.Clone(),
                job = DemoLifeTendency.JobPreview(run), completed = reason == "DEMO_ENDING_COMPLETED"
            };
            foreach (var item in snapshot.observations)
            {
                if (payload.observations.Count >= MaximumObservations) break;
                var o = item?.observation;
                if (o == null) continue;
                payload.observations.Add(new ObservationPayload {
                    occurrenceId = o.occurrenceId, ruleVersion = o.ruleVersion, choiceId = o.choiceId,
                    questionId = o.questionId, activityId = o.activityId ?? "", side = o.side, origin = o.origin,
                    counted = item.counted, halfMonthOffset = o.halfMonthOffset, slotIndex = o.slotIndex,
                    availabilityKnown = o.availabilityKnown,
                    availableChoiceIds = o.availableChoiceIds == null ? Array.Empty<string>() : (string[])o.availableChoiceIds.Clone()
                });
            }
            return JsonUtility.ToJson(payload);
        }
        private static string SafeReason(string reason)
        {
            if (string.IsNullOrEmpty(reason) || reason.Length > 96) return "CHECKPOINT";
            foreach (char c in reason)
                if (!(c >= 'A' && c <= 'Z') && !(c >= 'a' && c <= 'z') && !(c >= '0' && c <= '9') &&
                    c != '_' && c != ':' && c != '-') return "CHECKPOINT";
            return reason;
        }
    }
}
