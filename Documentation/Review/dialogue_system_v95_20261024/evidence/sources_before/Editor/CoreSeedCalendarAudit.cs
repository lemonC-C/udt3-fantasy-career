#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class CoreSeedCalendarAudit
    {
        public const string EvidencePath = "Tools/CoreSeedCalendar_20261006/calendar-id-evidence.json";
        [Serializable] private sealed class ExistingIdEvidence
        { public string sourceFile, sourceSha256; public RegistryEntry[] entries; }
        public static RegistrySourceLedger ExtendRegistryEvidence(RegistrySourceLedger ledger)
        {
            // Additive, separately pinned evidence; historical W1/W2/W3 source ledgers stay immutable.
            var evidence = JsonUtility.FromJson<ExistingIdEvidence>(File.ReadAllText(EvidencePath));
            string actual;
            using (var hash = SHA256.Create()) actual = BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(evidence.sourceFile)))
                .Replace("-", "").ToLowerInvariant();
            if (actual != evidence.sourceSha256 || evidence.entries == null || evidence.entries.Length != 1 ||
                evidence.entries[0].id != "WINDOW_Y1_C02_SUMMER" || evidence.entries[0].status != "ApprovedExisting" ||
                evidence.entries[0].kind != "WindowRule") throw new InvalidOperationException("Existing calendar ID source evidence differs.");
            var copy = JsonUtility.FromJson<RegistrySourceLedger>(JsonUtility.ToJson(ledger));
            var entries = copy.entries.ToList();
            foreach (var entry in evidence.entries)
            {
                var old = entries.Find(x => x.id == entry.id);
                if (old != null && (old.kind != entry.kind || old.status != entry.status))
                    throw new InvalidOperationException("Existing calendar ID evidence conflicts with the ledger.");
                if (old == null) entries.Add(entry);
            }
            copy.entries = entries.ToArray(); return copy;
        }
        public static int Verify()
        {
            var schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(CoreProductionImport.SeedLifeSchedulePath);
            var calendar = new LifeCalendar(3, 5, 4);
            var c01 = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(CoreProductionImport.C01Path);
            if (schedule == null || schedule.Entries.Count != 2 || !schedule.UsesSeedPlacement)
                throw new InvalidOperationException("Seed schedule is unavailable.");
            int assertions = 0;
            var evidenceLedger = ExtendRegistryEvidence(JsonUtility.FromJson<RegistrySourceLedger>(File.ReadAllText(CoreCanonPreparationAudit.LedgerPath)));
            var evidenceValidation = new StableIdRegistryValidation(evidenceLedger);
            Check(evidenceValidation.Count("ERROR") == 0 && evidenceValidation.Find(schedule.Entries[1].WindowId)?.status == "ApprovedExisting",
                "Summer Window identity lacks pinned existing approval evidence.");
            var offsets = new HashSet<int>();
            for (int seed = -512; seed < 512; seed++)
            {
                var state = Fresh(seed, null);
                var plan = SeededCoreCalendarResolver.Create(schedule, calendar, state);
                Check(plan.Find("EV_CORE_C01").HalfMonthOffset == 5, "Fixed C01 reservation moved.");
                int offset = plan.Find("EV_CORE_C02").HalfMonthOffset;
                Check(offset >= 6 && offset <= 11, "Summer candidate is outside June-August.");
                offsets.Add(offset);
                var twin = Fresh(seed, null);
                Check(JsonUtility.ToJson(plan) == JsonUtility.ToJson(SeededCoreCalendarResolver.Create(schedule, calendar, twin)), "Same seed rerolled.");
                state.CaptureCalendarPlacements(plan);
                Check(state.TryRegisterFreshCoreContent(c01, out _), "Fresh content registration failed.");
                string before = JsonUtility.ToJson(state);
                var restored = JsonUtility.FromJson<RunState>(before);
                Check(restored.TryUpgradeLegacyVersion(), "Current Save17 round-trip rejected.");
                SeededCoreCalendarResolver.Validate(schedule, calendar, restored);
                Check(JsonUtility.ToJson(restored.CalendarPlacements) == JsonUtility.ToJson(plan), "Saved placement changed.");
                Check(LifeCoreScheduleResolver.Evaluate(schedule, calendar, offset, true, id => id == "EV_CORE_C01", _ => true, restored).Status == LifeCoreScheduleStatus.Due,
                    "Completed C01 did not unlock due C02.");
                Check(LifeCoreScheduleResolver.Evaluate(schedule, calendar, offset, false, id => id == "EV_CORE_C01", _ => true, restored).Status == LifeCoreScheduleStatus.WaitingForActivities,
                    "Unfinished activities allowed C02 entry.");
                Check(LifeCoreScheduleResolver.Evaluate(schedule, calendar, offset + 1, true, id => id == "EV_CORE_C01", _ => true, restored).Status == LifeCoreScheduleStatus.Overdue,
                    "Missed required Core was silently postponed.");
                Check(JsonUtility.ToJson(state) == before, "Read-only scheduling changed state.");
                Reject(() => state.CaptureCalendarPlacements(plan), "Placement could be captured twice.");
            }
            Check(offsets.Count == 6, "Not all six summer candidates are reachable.");
            var birthday = Fresh(41, "07-16");
            var birthdayPlan = SeededCoreCalendarResolver.Create(schedule, calendar, birthday);
            birthday.CaptureCalendarPlacements(birthdayPlan);
            foreach (var date in schedule.Entries[1].CandidateDates)
                Check(SeededCoreCalendarResolver.Weight(date, 7, 2) == (date.Month == 7 && date.Half == 2 ? 40 : 100), "Birthday penalty is not minus60.");
            Reject(() => SeededCoreCalendarResolver.Create(schedule, calendar, Fresh(42, "02-29")), "Invalid recurring birthday accepted.");
            Set(birthday.PlayerState, "birthday", "07-15");
            Reject(() => SeededCoreCalendarResolver.Validate(schedule, calendar, birthday), "Changed birthday silently rerolled calendar.");
            var legacy = Fresh(0, null);
            Check(legacy.TryRegisterFreshCoreContent(c01, out _), "Legacy fixture registration failed.");
            Set(legacy, "saveVersion", 15);
            string receipt = JsonUtility.ToJson(legacy.CoreMigrationReceipts[0]);
            Check(legacy.TryUpgradeLegacyVersion() && legacy.SaveVersion == RunState.CurrentSaveVersion && legacy.CalendarPlacements == null &&
                JsonUtility.ToJson(legacy.CoreMigrationReceipts[0]) == receipt, "Save15 authoritative receipt was lost or calendar invented.");
            Reject(() => SeededCoreCalendarResolver.Validate(schedule, calendar, legacy), "Missing legacy placement was silently rebuilt.");
            var history = Fresh(77, null);
            Check(history.TryRegisterFreshCoreContent(c01, out _), "Save15 history fixture registration failed.");
            var responsibility = c01.ResponsibilityChoiceSets[0].Options[0];
            var styleSet = c01.StyleChoiceSets[0];
            var jobOperation = c01.FindResultOperationBySourceChoice(responsibility.ChoiceId.Value, ResultOperationTypeIds.AddJobSelection);
            var styleOperation = c01.FindResultOperationBySourceChoice(styleSet.OptionLeft.ChoiceId.Value, ResultOperationTypeIds.AddStyleObservation);
            Set(history.JobEvidenceState, "historicalSelections", new List<JobSelectionEvidenceRecord>
                { new JobSelectionEvidenceRecord(jobOperation.OperationId, c01.EventId, responsibility.ChoiceId, responsibility.JobId) });
            Set(history.StyleState, "historicalObservations", new List<StyleObservationRecord>
                { new StyleObservationRecord(styleOperation.OperationId, c01.EventId, styleSet.OptionLeft.ChoiceId, styleSet.Axis, styleSet.OptionLeft.StyleSide, 1) });
            Set(history, "saveVersion", 15);
            string histories = JsonUtility.ToJson(history.JobEvidenceState) + JsonUtility.ToJson(history.StyleState);
            Check(history.TryUpgradeLegacyVersion() && histories == JsonUtility.ToJson(history.JobEvidenceState) + JsonUtility.ToJson(history.StyleState) &&
                history.CalendarPlacements == null && history.CoreMigrationReceipts.Count == 1, "Save15 archived Job/Style or migration receipt was changed.");
            var smuggled = Fresh(31, null);
            smuggled.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(schedule, calendar, smuggled));
            Set(smuggled, "saveVersion", 15);
            Check(!smuggled.TryUpgradeLegacyVersion(), "Save15 smuggled Save16 placement payload.");
            var bad = Fresh(32, null);
            var forged = new CalendarPlacementState(32, birthdayPlan.RulesFingerprint, "", new List<CalendarPlacement>
            { new CalendarPlacement("EV_CORE_C01", "WINDOW_Y1_C01_SPRING", 5), new CalendarPlacement("EV_CORE_C02", "WINDOW_Y1_C02_SUMMER", 12) });
            bad.CaptureCalendarPlacements(forged);
            Reject(() => SeededCoreCalendarResolver.Validate(schedule, calendar, bad), "Out-of-window saved placement accepted.");
            Set(bad, "runSeed", 33);
            Check(!bad.TryUpgradeLegacyVersion(), "Changed run seed was accepted.");
            var changedRules = UnityEngine.Object.Instantiate(schedule);
            try
            {
                var so = new SerializedObject(changedRules);
                so.FindProperty("entries").GetArrayElementAtIndex(1).FindPropertyRelative("candidateDates").arraySize = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                var saved = Fresh(91, null);
                saved.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(schedule, calendar, saved));
                Check(LifeCoreScheduleResolver.Evaluate(changedRules, calendar, 6, true, _ => true, _ => true, saved).Status == LifeCoreScheduleStatus.InvalidData,
                    "Removing the seed rule silently bypassed saved placement validation.");
            }
            finally { UnityEngine.Object.DestroyImmediate(changedRules); }
            return assertions;

            void Check(bool valid, string reason) { assertions++; if (!valid) throw new InvalidOperationException("Seed Calendar audit: " + reason); }
            void Reject(Action action, string reason)
            { assertions++; try { action(); } catch (InvalidOperationException) { return; } throw new InvalidOperationException("Seed Calendar audit: " + reason); }
        }
        private static RunState Fresh(int seed, string birthday)
        {
            var state = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
            Set(state, "runSeed", seed); Set(state.PlayerState, "birthday", birthday); return state;
        }
        private static void Set(object instance, string name, object value) => instance.GetType()
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(instance, value);
    }
}
#endif
