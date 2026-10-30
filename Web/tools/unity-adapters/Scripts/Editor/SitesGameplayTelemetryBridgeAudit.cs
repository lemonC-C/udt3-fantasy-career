#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UDT3.State;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class SitesGameplayTelemetryBridgeAudit
    {
        [Serializable] private sealed class Receipt { public string status; public int assertions; public bool userSaveAccess, playerPrefsAccess; }
        private static int checks;
        private static void Need(bool value, string message) { checks++; if (!value) throw new Exception(message); }
        public static void Execute()
        {
            checks = 0;
            Need(SitesGameplayTelemetryBridge.BuildPayload(null, "CHECKPOINT") == null, "Null run rejected.");
            var debug = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
            Need(SitesGameplayTelemetryBridge.BuildPayload(debug, "CHECKPOINT") == null, "Non-random debug run rejected.");
            var run = RunState.CreateSeededLifeInitialState("EV_CORE_C01", "N_C01_OPEN_00", PlayerState.CreateDebugInitialState());
            run.PlayerState.SetPlayerName("PRIVATE_TYPED_NAME_SENTINEL");
            typeof(PlayerState).GetField("birthday", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(run.PlayerState, "PRIVATE_BIRTHDAY_SENTINEL");
            Need(DemoLifeTendency.Record(run, "DEMO_CHIEF_FIRST_1"), "Choice fixture captured.");
            Need(DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_1"), "Second fixture captured.");
            var snapshot = DemoLifeTendency.BuildSnapshot(run);
            string json = SitesGameplayTelemetryBridge.BuildPayload(run, "ROUTINE_DIALOGUE_CHOICE");
            var payload = JsonUtility.FromJson<SitesGameplayTelemetryBridge.Payload>(json);
            Need(payload.schemaVersion == 1 && payload.build == "v122", "Payload version.");
            Need(payload.counts.Length == 8 && payload.counts.SequenceEqual(snapshot.counts) && payload.type == snapshot.type, "Counts/type projection.");
            Need(payload.gameRunKey == run.RunId && Guid.TryParseExact(payload.gameRunKey, "N", out _), "Random local game key only.");
            Need(!json.Contains("PRIVATE_TYPED_NAME_SENTINEL") && !json.Contains("PRIVATE_BIRTHDAY_SENTINEL"), "Private values excluded.");
            foreach (string forbidden in new[] { "playerName", "birthday", "runSeed", "source", "MemoryState", "PlayerState" })
                Need(!json.Contains("\"" + forbidden + "\""), "Forbidden field: " + forbidden);
            Need(payload.observations.Count == 2 && payload.observations.All(o => o.counted), "Observed source preserved.");
            Need(payload.observations.All(o => !o.availabilityKnown && o.availableChoiceIds.Length == 0), "Unknown exposure stays unknown.");
            Need(!payload.completed, "Ordinary checkpoint not completion.");
            Need(JsonUtility.FromJson<SitesGameplayTelemetryBridge.Payload>(SitesGameplayTelemetryBridge.BuildPayload(run, "DEMO_ENDING_COMPLETED")).completed, "Explicit ending completion.");
            var sanitized = JsonUtility.FromJson<SitesGameplayTelemetryBridge.Payload>(SitesGameplayTelemetryBridge.BuildPayload(run, "사용자 입력 PRIVATE_TYPED_NAME_SENTINEL"));
            Need(sanitized.reason == "CHECKPOINT", "Nontechnical reason sanitized.");
            for (int i = 1; i <= 130; i++)
                DemoLifeTendency.Record(run, "DEMO_CHIEF_FIRST_1", new DemoLifeTendency.ObservationContext { halfMonthOffset = i, slotIndex = 0 });
            payload = JsonUtility.FromJson<SitesGameplayTelemetryBridge.Payload>(SitesGameplayTelemetryBridge.BuildPayload(run, "CHECKPOINT"));
            Need(payload.observations.Count == 128 && payload.observations.Any(o => !o.counted), "Bounded raw repeats retain counted flag.");
            Need(payload.counts.SequenceEqual(DemoLifeTendency.BuildSnapshot(run).counts), "Aggregate counts independent of transport cap.");
            string evidence = Environment.GetEnvironmentVariable("UDT3_SITES_EVIDENCE_DIR");
            if (string.IsNullOrEmpty(evidence)) evidence = "D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027";
            Directory.CreateDirectory(evidence);
            string output = Path.Combine(evidence, "telemetry_bridge_csharp_audit.json");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonUtility.ToJson(new Receipt { status = "PASS", assertions = checks, userSaveAccess = false, playerPrefsAccess = false }, true));
            Debug.Log("[UDT3] SITES TELEMETRY CSHARP AUDIT PASS | Assertions:" + checks);
        }
    }
}
#endif
