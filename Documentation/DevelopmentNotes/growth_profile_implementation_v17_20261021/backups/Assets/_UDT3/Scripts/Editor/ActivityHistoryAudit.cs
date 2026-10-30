#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Memory-only history/Save7 checks; the optional explicitly supplied save copy is only read.</summary>
    public static class ActivityHistoryAudit
    {
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private static readonly LifeCalendar Calendar = new LifeCalendar(3, 5, 4);
        private static bool ownerFixtureAudited;

        [MenuItem("UDT3/Debug/Life/Run Activity History Audit")]
        public static void Execute()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Activity history audit requires the isolated batch project.");
            Require(RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00").SaveVersion == RunState.CurrentSaveVersion, "New activity-history fixtures must use the current Save schema.");
            AuditPrefixAndResume();
            AuditCalendarHistory();
            AuditFailedTransitions();
            AuditWholeCalendar();
            for (int version = 4; version <= 6; version++)
                for (int applied = 0; applied <= 4; applied++) AuditLegacy(version, applied);
            AuditVersion3();
            AuditMalformedHistory();
            AuditOptionalOwnerFixture();
            Debug.Log("[UDT3] ACTIVITY HISTORY AUDIT PASS | ReceiptPrefix:EXACT | LedgerCommit:ONCE" +
                " | SaveResume:UNCHANGED | LegacyV4V5V6CursorCases:15 | LegacyEarlierHistory:UNKNOWN" +
                " | FullCalendar:480 | InvalidHistory:REJECTED | SaveVersion:" + RunState.CurrentSaveVersion + " | DiskWrites:NONE");
        }

        private static void AuditPrefixAndResume()
        {
            HalfMonthXpProgression life = Create();
            Require(life.HistoryKnownFromOffset == 0 && life.CaptureState().ActivityHistory.Counts.Count == 0, "New history is not empty.");
            RejectOccurrence(life, -1); RejectOccurrence(life, 0);
            Fill(life, Training, Agility, Training, Rest);
            RejectOccurrence(life, 0);
            int[] expected = { 1, 1, 2, 1 };
            for (int slot = 0; slot < 4; slot++)
            {
                Apply(life, slot);
                for (int earlier = 0; earlier <= slot; earlier++) Occurrence(life, earlier, expected[earlier], true);
                if (slot < 3) RejectOccurrence(life, slot + 1);
                life = RoundTrip(life);
                for (int earlier = 0; earlier <= slot; earlier++) Occurrence(life, earlier, expected[earlier], true);
                string before = Snapshot(life);
                Require(!life.TryApplySlot(life.Plan, slot, out _, out _) && Snapshot(life) == before, "Duplicate slot changed history.");
            }
            LifeProgressState detached = life.CaptureState();
            JsonUtility.FromJsonOverwrite("{\"historyKnownFromOffset\":99}", detached.ActivityHistory);
            Require(life.HistoryKnownFromOffset == 0, "Snapshot mutation changed live history.");
            HalfMonthPlan first = life.Plan;
            Advance(life);
            Require(life.CaptureState().ActivityHistory.Counts.Count == 3, "The ledger omitted a completed card.");
            string next = Snapshot(life);
            Require(!life.TryStartNextPlan(first, out _) && Snapshot(life) == next, "Stale next duplicated the ledger.");
            Fill(life, Training, Training, Rest, Training);
            int[] cumulative = { 3, 4, 2, 5 };
            for (int slot = 0; slot < 4; slot++)
            {
                Apply(life, slot);
                life = RoundTrip(life);
                for (int earlier = 0; earlier <= slot; earlier++) Occurrence(life, earlier, cumulative[earlier], true);
            }
            Require(life.CaptureState().ActivityHistory.Counts[0].ActivityId == Rest,
                "Ledger serialization no longer uses exact ordinal ID order.");
        }

        private static void AuditCalendarHistory()
        {
            var life = Create();
            string[] order = { Training, Rest, Agility, Training };
            Fill(life, order);
            for (int slot = 0; slot < 4; slot++) Apply(life, slot);
            Advance(life);
            life = RoundTrip(life);
            Require(string.Join("|", life.PreviousPlanActivityIds) == string.Join("|", order), "Previous calendar order did not survive save/restore.");
            var snapshot = life.CaptureState();
            JsonUtility.FromJsonOverwrite("{\"previousPlanActivityIds\":[\"BAD_ID\"]}", snapshot);
            Require(string.Join("|", life.PreviousPlanActivityIds) == string.Join("|", order), "Calendar snapshot aliases live history.");
            Require(!HalfMonthXpProgression.TryRestore(Calendar, life.Player, Known, Growth, StatXpOverflowPolicy.RequireDecision,
                snapshot, out _, out _), "Invalid previous calendar IDs were accepted.");
            string current = JsonUtility.ToJson(Run(life));
            string legacy = WithoutProperty(WithoutRoutineDialogue(current), "previousPlanActivityIds").Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":7");
            RunState migrated = JsonUtility.FromJson<RunState>(legacy);
            Require(migrated.TryUpgradeLegacyVersion() && migrated.SaveVersion == RunState.CurrentSaveVersion && migrated.LifeProgress.PreviousPlanActivityIds.Count == 0,
                "Save7 should preserve unknown calendar order without inference.");
            Require(WithoutProperty(WithoutRoutineDialogue(JsonUtility.ToJson(migrated)), "previousPlanActivityIds").Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":7") == legacy,
                "Save7 migration modified existing fields.");
            Restore(migrated);
            foreach (int days in new[] { 28, 30, 31 })
            {
                int[] counts = new int[8];
                for (int day = 1; day <= days; day++) counts[(day <= 15 ? 0 : 4) + UDT3.DebugTools.HalfMonthPlanPlayTest.CalendarSlotForDay(day, days)]++;
                string expected = days == 28 ? "4,4,4,3,4,3,3,3" : days == 30 ? "4,4,4,3,4,4,4,3" : "4,4,4,3,4,4,4,4";
                Require(string.Join(",", counts) == expected, "Calendar day groups changed their approved lengths.");
            }
            Debug.Log("[UDT3] CALENDAR ACTIVITY HISTORY AUDIT PASS | Order:STABLE_IDS | Save" + RunState.CurrentSaveVersion + "Resume:EXACT | Save7Migration:PRESERVED_UNKNOWN_ORDER | InvalidIds:REJECTED | DayGroups:28/30/31");
        }

        private static void AuditFailedTransitions()
        {
            HalfMonthXpProgression life = Create();
            string before = Snapshot(life);
            Require(!life.TryStartNextPlan(life.Plan, out _) && Snapshot(life) == before, "Incomplete transition changed history.");
            Fill(life, Rest, Rest, Rest, Rest);
            for (int i = 0; i < 3; i++) Apply(life, i);
            before = Snapshot(life);
            Require(!life.TryStartNextPlan(life.Plan, out _) && Snapshot(life) == before, "Partial transition changed history.");

            bool available = true;
            var changing = new HalfMonthXpProgression(Calendar, PlayerState.CreateDebugInitialState(),
                id => available && Known(id), Growth, StatXpOverflowPolicy.RequireDecision);
            Fill(changing, Rest, Rest, Rest, Rest);
            for (int i = 0; i < 4; i++) Apply(changing, i);
            available = false;
            before = Snapshot(changing);
            Require(!changing.TryStartNextPlan(changing.Plan, out PlanCalendarFailure failure) &&
                failure == PlanCalendarFailure.InvalidActivityHistory && Snapshot(changing) == before,
                "Invalid membership committed a next ledger or date.");

            var policy = new LifeResourcePolicy(100, 0, 100, 30, 10, 30, new[] { 100, 108, 116, 124, 132 },
                new[] { 20, 40, 60, 80 }, 5, new[] { 30, 60, 80 });
            var resources = new HalfMonthXpProgression(Calendar, PlayerState.CreateLifeInitialState(60), Known, Growth,
                StatXpOverflowPolicy.RequireDecision, policy, id => new ActivityResourceInput(id, 0, 0, 0));
            Fill(resources, Rest, Rest, Rest, Rest);
            for (int i = 0; i < 4; i++) Apply(resources, i);
            JsonUtility.FromJsonOverwrite("{\"fatigue\":101}", resources.Player);
            before = Snapshot(resources);
            Require(!resources.TryStartNextPlan(resources.Plan, out failure) && failure == PlanCalendarFailure.InvalidResources &&
                Snapshot(resources) == before, "Resource rejection committed the prepared ledger.");
        }

        private static void AuditWholeCalendar()
        {
            HalfMonthXpProgression life = Create();
            for (int offset = 0; offset < Calendar.TotalHalfMonths; offset++)
            {
                Fill(life, Rest, Rest, Rest, Rest);
                for (int slot = 0; slot < 4; slot++)
                {
                    Apply(life, slot);
                    Occurrence(life, slot, offset * 4 + slot + 1, true);
                }
                if (offset < Calendar.TotalHalfMonths - 1) Advance(life);
            }
            life = RoundTrip(life);
            string before = Snapshot(life);
            for (int attempt = 0; attempt < 3; attempt++)
                Require(!life.TryStartNextPlan(life.Plan, out PlanCalendarFailure failure) && failure == PlanCalendarFailure.EndOfCalendar &&
                    Snapshot(life) == before, "Final date merged the same receipts again.");
            Occurrence(life, 3, Calendar.TotalActivitySlots, true);
        }

        private static void AuditLegacy(int version, int applied)
        {
            HalfMonthXpProgression original = Create();
            for (int offset = 0; offset < 2; offset++)
            {
                Fill(original, Rest, Rest, Rest, Rest);
                for (int slot = 0; slot < 4; slot++) Apply(original, slot);
                Advance(original);
            }
            Fill(original, Training, Training, Training, Training);
            for (int slot = 0; slot < applied; slot++) Apply(original, slot);
            string legacyJson = ToLegacy(JsonUtility.ToJson(Run(original)), version);
            RunState loaded = JsonUtility.FromJson<RunState>(legacyJson);
            string before = ToLegacy(JsonUtility.ToJson(loaded), version);
            Require(loaded.TryUpgradeLegacyVersion() && loaded.SaveVersion == RunState.CurrentSaveVersion &&
                ToLegacy(JsonUtility.ToJson(loaded), version) == before, "Legacy migration changed an existing field.");
            Require(LegacyPurchaseFixture.HasEmptyCurrentSchema(loaded.LifeProgress),
                "Legacy history migration must initialize an empty current purchase schema.");
            HalfMonthXpProgression resumed = Restore(loaded);
            Require(resumed.HistoryKnownFromOffset == 2 && resumed.CaptureState().ActivityHistory.Counts.Count == 0,
                "Legacy migration invented earlier activity counts.");
            for (int slot = 0; slot < applied; slot++) Occurrence(resumed, slot, slot + 1, false);
            for (int slot = applied; slot < 4; slot++) { Apply(resumed, slot); Occurrence(resumed, slot, slot + 1, false); }
            resumed = RoundTrip(resumed);
            Advance(resumed);
            Fill(resumed, Training, Rest, Rest, Rest);
            Apply(resumed, 0);
            Occurrence(resumed, 0, 5, false);
            Require(resumed.HistoryKnownFromOffset == 2, "Next plan made incomplete legacy history appear complete.");

            HalfMonthXpProgression start = Create();
            Fill(start, Rest, Rest, Rest, Rest); Apply(start, 0);
            RunState startingSave = JsonUtility.FromJson<RunState>(ToLegacy(JsonUtility.ToJson(Run(start)), version));
            Require(startingSave.TryUpgradeLegacyVersion(), "Legacy offset zero did not migrate.");
            Occurrence(Restore(startingSave), 0, 1, true); // No earlier half-month exists at offset zero.
        }

        private static void AuditVersion3()
        {
            RunState initial = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
            string legacy = ToLegacy(JsonUtility.ToJson(initial), 3);
            var loaded = JsonUtility.FromJson<RunState>(legacy);
            string player = JsonUtility.ToJson(loaded.PlayerState), story = Story(loaded);
            Require(loaded.TryUpgradeLegacyVersion() && loaded.SaveVersion == RunState.CurrentSaveVersion && loaded.LifeProgress == null &&
                JsonUtility.ToJson(loaded.PlayerState) == player && Story(loaded) == story,
                "Version3 migration created a life ledger or changed existing data.");
        }

        private static void AuditMalformedHistory()
        {
            HalfMonthXpProgression life = Create();
            Fill(life, Rest, Rest, Rest, Rest);
            for (int i = 0; i < 4; i++) Apply(life, i);
            Advance(life);
            string valid = JsonUtility.ToJson(Run(life));
            RejectRun(WithoutHistory(valid), true);
            RejectRun(valid.Replace("\"historySchemaVersion\":1", "\"historySchemaVersion\":0"), true);
            RejectRun(valid.Replace("\"historySchemaVersion\":1", "\"historySchemaVersion\":2"), true);
            RejectRun(valid.Replace("\"historyKnownFromOffset\":0", "\"historyKnownFromOffset\":-1"), true);
            RejectRun(valid.Replace("\"historyKnownFromOffset\":0", "\"historyKnownFromOffset\":2"), true);
            RejectRun(valid.Replace("\"count\":4", "\"count\":3"), true);
            RejectRun(valid.Replace("\"count\":4", "\"count\":5"), true);
            RejectRun(valid.Replace("\"count\":4", "\"count\":0"), true);
            RejectRun(valid.Replace("\"count\":4", "\"count\":-1"), true);
            RejectRun(WithoutProperty(valid, "counts"), true);
            RejectRun(valid.Replace("\"activityId\":\"" + Rest + "\"", "\"activityId\":\"\""), true);
            RejectRun(valid.Replace("\"activityId\":\"" + Rest + "\"", "\"activityId\":\" " + Rest + "\""), true);
            string count = "{\"activityId\":\"" + Rest + "\",\"count\":4}";
            RejectRun(valid.Replace(count, count.Replace(":4", ":2") + "," + count.Replace(":4", ":2")), true);
            RejectRun(valid.Replace("\"activityId\":\"" + Rest + "\"", "\"activityId\":\"act_rest_home\""), false);
            RejectRun(valid.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":6"), true);
            string genuineOld = ToLegacy(valid, 6);
            RejectRun(genuineOld.Replace("\"saveVersion\":6", "\"saveVersion\":" + RunState.CurrentSaveVersion), true);
        }

        private static void RejectRun(string json, bool envelopeRejects)
        {
            var state = JsonUtility.FromJson<RunState>(json);
            string before = JsonUtility.ToJson(state);
            bool accepted = state.TryUpgradeLegacyVersion();
            Require(accepted != envelopeRejects && JsonUtility.ToJson(state) == before,
                "History envelope rejection differed or mutated saved values.");
            // The progression has no RunState version input; the envelope owns rejection of a spoofed old version.
            if (state.SaveVersion == RunState.CurrentSaveVersion)
                Require(!HalfMonthXpProgression.TryRestore(Calendar, state.PlayerState, Known, Growth,
                    StatXpOverflowPolicy.RequireDecision, state.LifeProgress, out _, out _) && JsonUtility.ToJson(state) == before,
                    "Malformed history restored or changed the saved player.");
        }

        private static void AuditOptionalOwnerFixture()
        {
            string input = null;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++) if (args[i] == "-lifeActivityHistoryFixturePath")
            {
                Require(input == null && i + 1 < args.Length, "Activity history fixture argument is missing or duplicated.");
                input = args[++i];
            }
            if (input == null || ownerFixtureAudited) return;
            Require(Path.IsPathRooted(input) && string.Equals(Path.GetFileName(input), "owner-life-fixture.json", StringComparison.OrdinalIgnoreCase),
                "Activity history migration requires the explicit copied-fixture path.");
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendar = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Require(catalog != null && calendar != null && resources != null, "Owner fixture dependencies are missing.");
            resources.Validate(catalog);
            string assets = JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendar) + JsonUtility.ToJson(resources);
            using (var source = new FileStream(Path.GetFullPath(input), FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var bytes = new MemoryStream())
            using (SHA256 sha = SHA256.Create())
            {
                source.CopyTo(bytes);
                byte[] data = bytes.ToArray();
                string hash = Convert.ToBase64String(sha.ComputeHash(data));
                RunState owner = JsonUtility.FromJson<RunState>(Encoding.UTF8.GetString(data).TrimStart('\uFEFF'));
                Require(owner != null && owner.SaveVersion == 6 && owner.LifeProgress != null, "The copied fixture must be a Save6 life save.");
                string before = ToLegacy(JsonUtility.ToJson(owner), 6);
                string lifeBefore = LegacyPurchaseFixture.Strip(WithoutHistory(JsonUtility.ToJson(owner.LifeProgress)));
                string player = JsonUtility.ToJson(owner.PlayerState), story = Story(owner);
                int offset = owner.LifeProgress.HalfMonthOffset;
                int cursor = owner.LifeProgress.Settlement?.NextSlotIndex ?? 0;
                Require(owner.TryUpgradeLegacyVersion() && owner.SaveVersion == RunState.CurrentSaveVersion && ToLegacy(JsonUtility.ToJson(owner), 6) == before,
                    "Owner Save6 migration changed pre-existing fields.");
                Require(LegacyPurchaseFixture.HasEmptyCurrentSchema(owner.LifeProgress),
                    "Owner Save6 migration must add only the current empty purchase schema.");
                ActivityGrowthInput Resolve(string id)
                {
                    PlanActivityCard card = catalog.FindCard(id);
                    return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
                }
                Require(HalfMonthXpProgression.TryRestore(calendar.CreateCalendar(), owner.PlayerState, catalog.IsKnownActivity,
                    Resolve, StatXpOverflowPolicy.RequireDecision, owner.LifeProgress, resources.CreatePolicy(),
                    id => resources.Resolve(catalog, id), out HalfMonthXpProgression restored, out _),
                    "Owner migrated life plan failed restoration.");
                Require(restored.HistoryKnownFromOffset == offset && restored.CaptureState().ActivityHistory.Counts.Count == 0 &&
                    (restored.Settlement?.NextSlotIndex ?? 0) == cursor &&
                    LegacyPurchaseFixture.Strip(WithoutHistory(JsonUtility.ToJson(restored.CaptureState()))) == lifeBefore &&
                    JsonUtility.ToJson(owner.PlayerState) == player && Story(owner) == story &&
                    ToLegacy(JsonUtility.ToJson(owner), 6) == before, "Owner restoration changed existing progression or records.");
                for (int slot = 0; slot < cursor; slot++)
                {
                    string id = restored.Settlement.Receipts[slot].ActivityId;
                    int expected = 0;
                    for (int i = 0; i <= slot; i++) if (restored.Settlement.Receipts[i].ActivityId == id) expected++;
                    Occurrence(restored, slot, expected, offset == 0);
                }
                source.Position = 0;
                Require(Convert.ToBase64String(sha.ComputeHash(source)) == hash, "Owner fixture bytes changed.");
            }
            Require(JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendar) + JsonUtility.ToJson(resources) == assets,
                "Owner fixture audit modified source assets.");
            ownerFixtureAudited = true;
            Debug.Log("[UDT3] OWNER LIFE V6 HISTORY MIGRATION FIXTURE PASS | Schema:6_to_" + RunState.CurrentSaveVersion + " | ExistingFields:PRESERVED" +
                " | EarlierHistory:UNKNOWN_WHEN_NONZERO_OFFSET | Restore:PASS | FileHash:UNCHANGED | ActivityAndCalendarActions:0 | DiskWrites:NONE");
        }

        internal static string WithoutHistory(string json) => WithoutProperty(WithoutProperty(json, "activityHistory"), "previousPlanActivityIds");
        internal static string WithoutRoutineDialogue(string json) => LegacyPurchaseFixture.Strip(WithoutProperty(json, "routineDialogue"));
        private static string ToLegacy(string json, int version)
        {
            string result = WithoutHistory(WithoutRoutineDialogue(json)).Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":" + version);
            if (version == 3)
                foreach (string name in new[] { "hasLifeProgress", "lifeProgress", "lifeCoreVisitActive" }) result = WithoutProperty(result, name);
            if (version == 4)
                foreach (string name in new[] { "resourceMode", "resources", "resourceInputs", "resourceStart", "hasResources" })
                    result = WithoutProperty(result, name);
            return result;
        }

        // Remove a named JSON property without depending on nested object layout or whitespace-free text values.
        private static string WithoutProperty(string json, string name)
        {
            string token = "\"" + name + "\":";
            int search = 0;
            while (true)
            {
                int start = json.IndexOf(token, search, StringComparison.Ordinal);
                if (start < 0) return json;
                if (start > 0 && json[start - 1] != ',' && json[start - 1] != '{') { search = start + token.Length; continue; }
                int end = start + token.Length, depth = 0;
                bool quoted = false, escaped = false;
                for (; end < json.Length; end++)
                {
                    char ch = json[end];
                    if (quoted)
                    {
                        if (escaped) escaped = false;
                        else if (ch == '\\') escaped = true;
                        else if (ch == '"') quoted = false;
                    }
                    else if (ch == '"') quoted = true;
                    else if (ch == '{' || ch == '[') depth++;
                    else if (ch == '}' || ch == ']') { if (depth == 0) break; depth--; }
                    else if (ch == ',' && depth == 0) break;
                }
                int removeAt = start;
                if (start > 0 && json[start - 1] == ',') removeAt--;
                else if (end < json.Length && json[end] == ',') end++;
                json = json.Remove(removeAt, end - removeAt);
                search = removeAt;
            }
        }

        private static HalfMonthXpProgression Create() => new HalfMonthXpProgression(Calendar,
            PlayerState.CreateDebugInitialState(), Known, Growth, StatXpOverflowPolicy.RequireDecision);
        private static bool Known(string id) => id == Training || id == Agility || id == Rest;
        private static ActivityGrowthInput Growth(string id) => id == Rest ? new ActivityGrowthInput(id, "", 0) :
            id == Training ? new ActivityGrowthInput(id, "STAT_STAMINA", 8) :
            id == Agility ? new ActivityGrowthInput(id, "STAT_AGILITY", 8) : null;
        private static void Fill(HalfMonthXpProgression life, params string[] ids)
        {
            Require(ids.Length == life.Plan.SlotCount, "Fixture slot count mismatch.");
            for (int i = 0; i < ids.Length; i++) Require(life.Plan.TrySetSlot(i, ids[i], out _), "Fixture selection failed.");
            Require(life.TryConfirmPlan(out _), "Fixture confirmation failed.");
        }
        private static void Apply(HalfMonthXpProgression life, int slot) =>
            Require(life.TryApplySlot(life.Plan, slot, out _, out _), "Fixture activity failed.");
        private static void Advance(HalfMonthXpProgression life) =>
            Require(life.TryStartNextPlan(life.Plan, out _), "Fixture next half-month failed.");
        private static void Occurrence(HalfMonthXpProgression life, int slot, int count, bool complete) =>
            Require(life.TryGetActivityOccurrence(slot, out int actual, out bool full) && actual == count && full == complete,
                "Completed-slot occurrence or history coverage changed.");
        private static void RejectOccurrence(HalfMonthXpProgression life, int slot) =>
            Require(!life.TryGetActivityOccurrence(slot, out int count, out bool complete) && count == 0 && !complete,
                "An invalid or unexecuted slot acquired an occurrence.");
        private static RunState Run(HalfMonthXpProgression life)
        {
            RunState run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", life.Player);
            run.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
            return run;
        }
        private static HalfMonthXpProgression RoundTrip(HalfMonthXpProgression life)
        {
            string json = JsonUtility.ToJson(Run(life));
            RunState loaded = JsonUtility.FromJson<RunState>(json);
            Require(loaded.TryUpgradeLegacyVersion() && JsonUtility.ToJson(loaded) == json, "Save7 load changed its payload.");
            HalfMonthXpProgression restored = Restore(loaded);
            Require(JsonUtility.ToJson(restored.CaptureState()) == JsonUtility.ToJson(loaded.LifeProgress), "Round-trip changed the life snapshot.");
            return restored;
        }
        private static HalfMonthXpProgression Restore(RunState saved)
        {
            string before = JsonUtility.ToJson(saved);
            Require(HalfMonthXpProgression.TryRestore(Calendar, saved.PlayerState, Known, Growth,
                StatXpOverflowPolicy.RequireDecision, saved.LifeProgress, out HalfMonthXpProgression restored, out string reason),
                "History restore failed: " + reason);
            Require(JsonUtility.ToJson(saved) == before, "History restore wrote into the saved values.");
            return restored;
        }
        private static string Snapshot(HalfMonthXpProgression life) => JsonUtility.ToJson(life.Player) + JsonUtility.ToJson(life.CaptureState());
        private static string Story(RunState run) => JsonUtility.ToJson(run.EventStates) + JsonUtility.ToJson(run.ActiveCoreEventState) +
            JsonUtility.ToJson(run.MemoryState) + JsonUtility.ToJson(run.RelationStates) + JsonUtility.ToJson(run.JobEvidenceState) + JsonUtility.ToJson(run.StyleState);
        private static void Require(bool condition, string reason) { if (!condition) throw new InvalidOperationException(reason); }
    }
}
#endif
