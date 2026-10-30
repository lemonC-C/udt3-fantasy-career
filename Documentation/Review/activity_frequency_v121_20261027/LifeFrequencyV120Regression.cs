#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

/// <summary>Owned edit-mode fixtures only. No player, PlayerPrefs or user-save I/O.</summary>
public static class LifeFrequencyV120Regression
{
    const string Evidence = "D:/unity/project/UDT3/Review/activity_frequency_v121_20261027/";
    const string Sides = "EISNTFJP";
    const string WeakN = "CH_SCRIBE_FIRST_VISIT_RECORDS";
    const string WeakT = "CH_HUNTER_FIRST_VISIT_WORK";
    static int assertions;
    static readonly List<CaseReceipt> cases = new List<CaseReceipt>();
    [Serializable] sealed class CaseReceipt { public string name, failure; public bool passed; public int assertions; }
    [Serializable] sealed class Receipt
    {
        public string status, unityVersion, scope;
        public int assertions, passed, failed, productionOptions, semanticQuestions;
        public bool userSaveAccess, playerPrefsAccess, renderedPlaythrough;
        public int[] catalogSides;
        public CaseReceipt[] cases;
    }
    [Serializable] sealed class ReviewInventory { public ReviewChoice[] testOnlyChoices; }
    [Serializable] sealed class ReviewChoice { public string choiceId; }

    public static void Execute()
    {
        if (!Application.isBatchMode || Application.isPlaying ||
            Path.GetFullPath(Application.dataPath).Replace('\\', '/') !=
            "D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
            throw new InvalidOperationException("Owned clone edit-mode batch required.");
        Directory.CreateDirectory(Evidence);
        assertions = 0; cases.Clear();
        var activity = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
        string dataBefore = JsonUtility.ToJson(activity) + JsonUtility.ToJson(resources);
        string policyBefore = JsonUtility.ToJson(DemoExperiencePolicy.Current);
        Case("production_80_questions27_metadata_and_candidate_distribution", Catalog);
        Case("every_production_choice_strong_contextual_weak_counts_exactly_one", AllChoicesOne);
        Case("same_question_opposite_and_occurrence_repeat_raw_history", Repeat);
        Case("same_npc_three_independent_questions_no_old_cap", SameNpc);
        Case("known_alternatives_capture_copy_and_official_json_roundtrip", MetadataRoundtrip);
        Case("forced_one_option_unavailable_and_test_only_excluded", Exclusions);
        Case("forced_occurrence_exclusion_survives_save_active_and_completed_fallback", ForcedFallback);
        Case("legacy_tags_reconstructed_once_without_inventing_exposure_or_mutating_save", Legacy);
        Case("optional_save23_history_missing_null_and_empty_legacy_placeholders", OptionalLegacyLedger);
        Case("captured_ledger_corruption_rejected_by_official_serializer", InvalidLedger);
        Case("core_observation_one_not_two_tie_unknown_and_job_preview", Core);
        Case("projection_and_recording_leave_rewards_and_other_states_unchanged", NoOtherMutation);
        Case("demo_policy_remains_independent_of_full_version", FullMode);
        Case("asset_and_policy_configuration_unchanged", () => {
            Check(dataBefore == JsonUtility.ToJson(activity) + JsonUtility.ToJson(resources), "Activity/XP/resource assets changed.");
            Check(policyBefore == JsonUtility.ToJson(DemoExperiencePolicy.Current), "Demo policy not restored.");
        });
        int failed = cases.Count(c => !c.passed);
        var receipt = new Receipt {
            status = failed == 0 ? "PASS" : "FAIL", unityVersion = Application.unityVersion,
            assertions = assertions, passed = cases.Count - failed, failed = failed,
            productionOptions = DemoLifeTendency.ObservationCatalog.entries.Length,
            semanticQuestions = DemoLifeTendency.ObservationCatalog.entries.Select(r => r.questionId).Distinct().Count(),
            catalogSides = Sides.Select(s => DemoLifeTendency.ObservationCatalog.entries.Count(r => r.side == s.ToString())).ToArray(),
            userSaveAccess = false, playerPrefsAccess = false, renderedPlaythrough = false,
            scope = "In-memory RunState/API, imported resources, official JSON serializer and read-only v119 review inventory. No player execution, UI pointer coverage or user save/PlayerPrefs access.",
            cases = cases.ToArray()
        };
        File.WriteAllText(Evidence + "life_frequency_v120_regression.json", JsonUtility.ToJson(receipt, true));
        Debug.Log("[UDT3] LIFE FREQUENCY V120 " + receipt.status + " | Cases:" + cases.Count + " | Assertions:" + assertions);
        EditorApplication.Exit(failed == 0 ? 0 : 1);
    }

    static void Case(string name, Action action)
    {
        int before = assertions; var result = new CaseReceipt { name = name };
        try { action(); result.passed = true; Debug.Log("[UDT3] FREQUENCY CASE PASS | " + name); }
        catch (Exception error) { result.failure = error.ToString(); Debug.LogError("[UDT3] FREQUENCY CASE FAIL | " + name + " | " + error); }
        result.assertions = assertions - before; cases.Add(result);
    }
    static void Check(bool value, string reason) { assertions++; if (!value) throw new InvalidOperationException(reason); }
    static RunState Fresh() => RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
    static DemoLifeTendency.ObservationRule Rule(string choice) =>
        Array.Find(DemoLifeTendency.ObservationCatalog.entries, r => r.choiceId == choice);
    static int RawCount(RunState run) => run.DemoChoiceHistory?.Entries?.Count ?? 0;
    static string Json(RunState run)
    {
        Check(RunStateJsonSerializer.TrySerialize(run, out string json), "Official serializer rejected a valid fixture.");
        return json;
    }
    static RunState Copy(RunState run)
    {
        string json = Json(run);
        Check(RunStateJsonSerializer.TryDeserialize(json, out RunState copy) && copy.TryUpgradeLegacyVersion(), "Official roundtrip rejected a fixture.");
        return copy;
    }
    static DemoLifeTendency.ObservationContext Context(string choice, int slot = 0)
    {
        var rule = Rule(choice);
        return new DemoLifeTendency.ObservationContext {
            halfMonthOffset = 0, slotIndex = slot, contentVersion = 1,
            sceneId = rule.sceneId, nodeId = rule.nodeId, activityId = "ACT_VISIT_AUDIT",
            availabilityKnown = true,
            availableChoiceIds = DemoLifeTendency.ObservationCatalog.entries.Where(r => r.questionId == rule.questionId).Select(r => r.choiceId).ToArray()
        };
    }
    static int[] Counts(RunState run) => DemoLifeTendency.BuildSnapshot(run).counts;
    static void EqualCounts(RunState run, params int[] expected)
    {
        var snapshot = DemoLifeTendency.BuildSnapshot(run);
        Check(snapshot.counts.Length == 8 && snapshot.counts.SequenceEqual(expected),
            "Unexpected counts: " + string.Join(",", snapshot.counts));
        Check(DemoLifeTendency.TypePreview(run) == snapshot.type, "Ending type and exported snapshot disagree.");
    }

    static void Catalog()
    {
        var catalog = DemoLifeTendency.ObservationCatalog;
        Check(catalog.schemaVersion == 2 && catalog.entries.Length == 80, "Expected V2 production80.");
        Check(catalog.entries.Select(r => r.choiceId).Distinct().Count() == 80, "Duplicate choice IDs.");
        Check(catalog.entries.Select(r => r.questionId).Distinct().Count() == 27, "Semantic question deduplication changed.");
        Check(catalog.entries.Count(r => r.strength == "strong") == 8, "Expected8 strong metadata candidates.");
        Check(catalog.entries.Count(r => r.strength == "contextual") == 43, "Expected43 contextual metadata candidates.");
        Check(catalog.entries.Count(r => r.strength == "weak") == 29, "Expected29 weak metadata candidates.");
        int[] expected = { 4, 5, 22, 11, 8, 6, 16, 8 };
        for (int n = 0; n < Sides.Length; n++)
            Check(catalog.entries.Count(r => r.side == Sides[n].ToString()) == expected[n], "Candidate distribution changed for " + Sides[n]);
        foreach (var rule in catalog.entries)
        {
            Check(rule.eligible && rule.freelyExpressed, "Non-free candidate was included: " + rule.choiceId);
            Check(!string.IsNullOrWhiteSpace(rule.text) && !string.IsNullOrWhiteSpace(rule.reason) &&
                !string.IsNullOrWhiteSpace(rule.source) && !string.IsNullOrWhiteSpace(rule.confidence), "Missing interpretation metadata: " + rule.choiceId);
            Check(new[] { "EI", "SN", "TF", "JP" }.Contains(rule.axis) && rule.side.Length == 1 && rule.axis.Contains(rule.side), "Invalid axis/side.");
        }
        Check(DemoLifeTendency.Catalog.entries.Length == 218, "Historical catalog was destructively replaced.");
    }
    static void AllChoicesOne()
    {
        foreach (var rule in DemoLifeTendency.ObservationCatalog.entries)
        {
            var run = Fresh();
            Check(DemoLifeTendency.Record(run, rule.choiceId), "Production candidate rejected: " + rule.choiceId);
            var expected = new int[8]; expected[Sides.IndexOf(rule.side[0])] = 1;
            EqualCounts(run, expected);
            Check(RawCount(run) == 1, "One selected choice did not create exactly one raw occurrence.");
            var entry = run.DemoChoiceHistory.Entries[0];
            Check(entry.strength == rule.strength && entry.confidence == rule.confidence && entry.source == rule.source,
                "Strength/source metadata was lost.");
            Check(!entry.availabilityKnown && entry.availableChoiceIds.Length == 0, "Default API invented presented alternatives.");
        }
        var fresh = Fresh();
        Check(DemoLifeTendency.TypePreview(fresh) == "????" && Counts(fresh).Sum() == 0, "Fresh run invented a type.");
        Check(DemoLifeTendency.TypePreview(null) == "????", "Null run invented a type.");
    }
    static void Repeat()
    {
        var run = Fresh(); var first = Context("DEMO_CHIEF_SECOND_1");
        Check(DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_1", first), "Initial free E rejected.");
        Check(!DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_1", first), "Identical command replay counted.");
        Check(RawCount(run) == 1, "Identical occurrence replay appended raw history.");
        Check(!DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_2", Context("DEMO_CHIEF_SECOND_2", 1)), "Opposite answer to the same question counted.");
        Check(RawCount(run) == 2, "Later distinct occurrence was not retained as raw history.");
        EqualCounts(run, 1, 0, 0, 0, 0, 0, 0, 0);
        Check(DemoLifeTendency.BuildSnapshot(run).observations.Count(o => o.counted) == 1, "Repeated question produced multiple counted answers.");
        var resumed = Copy(run);
        EqualCounts(resumed, 1, 0, 0, 0, 0, 0, 0, 0);
        Check(!DemoLifeTendency.Record(resumed, "DEMO_CHIEF_SECOND_2", Context("DEMO_CHIEF_SECOND_2", 1)) && RawCount(resumed) == 2,
            "Reloaded occurrence could be farmed.");
    }
    static void SameNpc()
    {
        var run = Fresh();
        foreach (string choice in new[] { "CH_CHIEF_FIRST_VISIT_VILLAGE_WORK", "CH_CHIEF_STAGE0_ROUTINE_A_OPTION_01", "DEMO_CHIEF_FIRST_1" })
            Check(DemoLifeTendency.Record(run, choice), "Independent Chief question rejected.");
        var counts = Counts(run);
        Check(counts[2] + counts[3] == 3 && counts.Sum() == 3, "Old NPC-axis cap still discards independent observations.");
    }
    static void MetadataRoundtrip()
    {
        var run = Fresh(); var context = Context(WeakN);
        string[] alternatives = (string[])context.availableChoiceIds.Clone();
        Check(DemoLifeTendency.Record(run, WeakN, context), "Weak0.25 candidate did not count.");
        var raw = run.DemoChoiceHistory.Entries[0];
        Check(raw.side == "N" && raw.strength == "weak" && raw.origin == "captured", "Weak source interpretation missing.");
        Check(raw.availabilityKnown && raw.availableChoiceIds.SequenceEqual(alternatives) && raw.contentVersion == 1 &&
            raw.slotIndex == 0 && raw.sceneId == context.sceneId && raw.nodeId == context.nodeId && raw.activityId == context.activityId,
            "Actual occurrence/alternatives metadata missing.");
        string originalEntry = JsonUtility.ToJson(raw);
        context.availableChoiceIds[0] = "MUTATED_CALLER_ARRAY";
        Check(JsonUtility.ToJson(raw) == originalEntry, "Caller alternative array aliases the stored ledger.");
        var snapshot = DemoLifeTendency.BuildSnapshot(run);
        snapshot.observations[0].observation.side = "T";
        snapshot.observations[0].observation.availableChoiceIds[0] = "MUTATED_SNAPSHOT_ARRAY";
        Check(JsonUtility.ToJson(raw) == originalEntry, "Read projection aliases stored observation.");
        var restored = Copy(run);
        Check(RawCount(restored) == 1 && JsonUtility.ToJson(restored.DemoChoiceHistory.Entries[0]) == originalEntry,
            "Official JSON roundtrip lost choice/source/strength/exposure metadata.");
        EqualCounts(restored, 0, 0, 0, 1, 0, 0, 0, 0);
        Check(!DemoLifeTendency.Record(restored, WeakN, Context(WeakN)) && RawCount(restored) == 1, "Resume duplicated observation.");
    }
    static void Exclusions()
    {
        var run = Fresh();
        var forced = Context(WeakT); forced.forced = true;
        Check(!DemoLifeTendency.Record(run, WeakT, forced) && RawCount(run) == 0, "Forced guide was recorded.");
        var single = Context(WeakT); single.availableChoiceIds = new[] { WeakT };
        Check(!DemoLifeTendency.Record(run, WeakT, single) && RawCount(run) == 0, "Single available option was recorded as preference.");
        var unavailable = Context(WeakT); unavailable.availableChoiceIds = new[] { WeakN, "DEMO_CHIEF_SECOND_1" };
        Check(!DemoLifeTendency.Record(run, WeakT, unavailable) && RawCount(run) == 0, "Unavailable answer recorded.");
        Check(!DemoLifeTendency.Record(run, "CHO_C01_V3_RESP_A") && !DemoLifeTendency.Record(run, "UNKNOWN_CHOICE") &&
            !DemoLifeTendency.Record(run, "") && !DemoLifeTendency.Record(null, WeakT), "Non-life command accepted.");
        var inventory = JsonUtility.FromJson<ReviewInventory>(File.ReadAllText(
            "D:/unity/project/UDT3/Review/mbti_content_audit_v119_20261027/dialogue_inventory.json"));
        Check(inventory.testOnlyChoices.Length == 138, "Missing test-only fixture inventory.");
        foreach (var choice in inventory.testOnlyChoices)
            Check(!DemoLifeTendency.Record(run, choice.choiceId), "Test-only option entered production interpretation: " + choice.choiceId);
        Check(RawCount(run) == 0 && Counts(run).Sum() == 0, "Excluded inputs left counted/raw evidence.");
    }
    static void Legacy()
    {
        var run = Fresh();
        run.MemoryState.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_FIRST_1"), true, out _);
        run.MemoryState.SetGlobalTag(new StableId("TAG_DEMO_LIFE_V1_DEMO_CHIEF_FIRST_1"), true, out _);
        run.MemoryState.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_SECOND_1"), true, out _);
        run.MemoryState.SetGlobalTag(new StableId("TAG_DEMO_LIFE_V1_DEMO_CHIEF_SECOND_1"), true, out _);
        string before = JsonUtility.ToJson(run);
        var snapshot = DemoLifeTendency.BuildSnapshot(run);
        Check(snapshot.type == "EN??" && snapshot.counts[0] == 1 && snapshot.counts[3] == 1 && snapshot.counts.Sum() == 2,
            "Confirmed V1 neutral choice was not reinterpreted once through V2.");
        Check(snapshot.observations.Count == 2 && snapshot.observations.All(o =>
            o.observation.origin == "legacy_reconstructed" && !o.observation.availabilityKnown && o.observation.availableChoiceIds.Length == 0),
            "Legacy reconstruction invented exposure or duplicated sources.");
        Check(before == JsonUtility.ToJson(run) && RawCount(run) == 0, "Projection mutated legacy save/history.");
        Check(!DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_2", Context("DEMO_CHIEF_SECOND_2", 1)), "Legacy answer could be overwritten by opposite current answer.");
        EqualCounts(run, 1, 0, 0, 1, 0, 0, 0, 0);
    }
    static void ForcedFallback()
    {
        var run = Fresh(); var context = Context(WeakT); context.forced = true;
        string occurrence = context.halfMonthOffset + ":" + context.slotIndex + ":" + context.sceneId + ":" + Rule(WeakT).questionId;
        Check(!DemoLifeTendency.Record(run, WeakT, context) && RawCount(run) == 0,
            "Forced occurrence created observation history.");
        Check(run.DemoChoiceHistory != null && run.DemoChoiceHistory.IsExcluded(occurrence),
            "Forced occurrence did not retain a separate exclusion receipt.");
        var restored = Copy(run);
        Check(restored.DemoChoiceHistory.IsExcluded(occurrence) && RawCount(restored) == 0,
            "Forced exclusion receipt did not survive official JSON roundtrip.");
        var rule = Rule(WeakT);
        string cursorJson = "{\"sceneId\":\"" + context.sceneId + "\",\"contentVersion\":1,\"halfMonthOffset\":0,\"slotIndex\":0," +
            "\"activityId\":\"ACT_VISIT_AUDIT\",\"npcId\":\"" + rule.npcId + "\",\"nodeId\":\"AUDIT_REPLY\",\"lineIndex\":0," +
            "\"choiceId\":\"" + WeakT + "\",\"usesConditionalOpening\":false,\"completionCommitted\":false}";
        // Deliberately isolate the projection fallback: these are fabricated cursor-only
        // fixtures, not a claim of valid settled activity progress or a disk-load scenario.
        var active = JsonUtility.FromJson<RoutineDialogueProgress>(cursorJson);
        Set(restored.RoutineDialogue, "active", active);
        Set(restored.RoutineDialogue, "hasActive", true);
        string before = JsonUtility.ToJson(restored);
        Check(Counts(restored).Sum() == 0 && RawCount(restored) == 0,
            "Active routine fallback re-counted the forced occurrence.");
        Check(before == JsonUtility.ToJson(restored), "Active fallback mutated the exclusion receipt.");
        Set(restored.RoutineDialogue, "active", null);
        Set(restored.RoutineDialogue, "hasActive", false);
        var completed = JsonUtility.FromJson<RoutineDialogueCompletion>(cursorJson);
        Set(restored.RoutineDialogue, "completed", new List<RoutineDialogueCompletion> { completed });
        Check(Counts(restored).Sum() == 0 && RawCount(restored) == 0,
            "Completed routine fallback re-counted the forced occurrence.");
        Check(!DemoLifeTendency.Record(restored, WeakT, Context(WeakT)) && RawCount(restored) == 0,
            "A later non-forced command for the excluded occurrence overrode exclusion.");
        Check(DemoLifeTendency.Record(restored, WeakT, Context(WeakT, 1)),
            "A separate later free occurrence was blocked by an earlier forced occurrence.");
        EqualCounts(restored, 0, 0, 0, 0, 1, 0, 0, 0);
    }
    static void OptionalLegacyLedger()
    {
        var run = Fresh();
        run.MemoryState.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_SECOND_1"), true, out _);
        string noField = WithoutProperty(Json(run), "demoChoiceHistory");
        foreach (string json in new[] { noField,
            AppendProperty(noField, "\"demoChoiceHistory\":null"),
            AppendProperty(noField, "\"demoChoiceHistory\":{\"schemaVersion\":0,\"observations\":[]}") })
        {
            Check(RunStateJsonSerializer.TryDeserialize(json, out var restored) && restored.TryUpgradeLegacyVersion(),
                "Optional old Save23 ledger placeholder was rejected.");
            string before = JsonUtility.ToJson(restored);
            Check(DemoLifeTendency.TypePreview(restored) == "E???" && RawCount(restored) == 0,
                "Legacy missing ledger lost confirmed source evidence.");
            Check(before == JsonUtility.ToJson(restored), "Reading old ledger silently initialized/mutated it.");
            Check(DemoLifeTendency.Record(restored, WeakT), "First new observation could not initialize an old empty placeholder.");
            Check(RawCount(restored) == 1 && DemoLifeTendency.TypePreview(restored) == "E?T?", "New history after legacy load failed.");
            Copy(restored);
        }
    }
    static void InvalidLedger()
    {
        var run = Fresh();
        Check(DemoLifeTendency.Record(run, WeakT, Context(WeakT)), "Corruption fixture setup failed.");
        string valid = Json(run), entry = JsonUtility.ToJson(run.DemoChoiceHistory.Entries[0]);
        foreach (string damaged in new[] {
            entry.Replace("\"schemaVersion\":2", "\"schemaVersion\":99"),
            entry.Replace("\"forced\":false", "\"forced\":true"),
            entry.Replace("\"axis\":\"TF\"", "\"axis\":\"EI\""),
            entry.Replace("\"choiceId\":\"" + WeakT + "\"", "\"choiceId\":\"\""),
            entry.Replace("\"side\":\"T\"", "\"side\":\"F\""),
            entry.Replace("\"strength\":\"weak\"", "\"strength\":\"strong\""),
            entry.Replace("\"source\":\"" + Rule(WeakT).source + "\"", "\"source\":\"TAMPERED_SOURCE\""),
            entry.Replace("\"occurrenceId\":\"" + run.DemoChoiceHistory.Entries[0].occurrenceId + "\"", "\"occurrenceId\":\"TAMPERED_OCCURRENCE\"") })
        {
            Check(damaged != entry, "Corruption fixture replacement failed.");
            Check(!RunStateJsonSerializer.TryDeserialize(valid.Replace(entry, damaged), out _), "Malformed captured ledger accepted by official loader.");
        }
        run.DemoChoiceHistory.Entries[0].forced = true;
        Check(!RunStateJsonSerializer.TrySerialize(run, out _), "Official serializer accepted malformed current history.");
    }
    static void Core()
    {
        var run = Fresh();
        Check(DemoLifeTendency.Record(run, "CH_CHIEF_FIRST_VISIT_LOOKING_AROUND"), "Life P setup failed.");
        Check(run.StyleState.TryAddObservation(new StableId("OBS_V120_J"), new StableId("EV_CORE_C01"),
            new StableId("CHO_V120_J"), new StableId("AXIS_JP"), new StableId("STYLE_J"), out _), "Core J setup failed.");
        EqualCounts(run, 0, 0, 0, 0, 0, 0, 1, 1);
        Check(DemoLifeTendency.TypePreview(run) == "????", "One core J still has extra weight over one life P.");
        Check(!run.StyleState.TryAddObservation(new StableId("OBS_V120_J_REPLAY"), new StableId("EV_CORE_C01"),
            new StableId("CHO_V120_J_REPLAY"), new StableId("AXIS_JP"), new StableId("STYLE_J"), out _), "Core event replay added a second style.");
        Check(run.JobEvidenceState.TryAddPrimarySelection(new StableId("JOB_V120"), new StableId("EV_CORE_C01"),
            new StableId("CHO_V120_JOB"), new StableId("JOB_ARTISAN"), out _), "Job role fixture failed.");
        Check(DemoLifeTendency.EndingPreview(run).Contains("????") && DemoLifeTendency.EndingPreview(run).Contains("제작자"), "Ending role/type connection changed.");
        Check(DemoLifeTendency.Record(run, "CH_STOREKEEPER_FIRST_VISIT_LOOK_AROUND"), "Independent second life P rejected.");
        EqualCounts(run, 0, 0, 0, 0, 0, 0, 1, 2);
        Check(DemoLifeTendency.TypePreview(run) == "???P", "Count majority did not resolve P.");
    }
    static void NoOtherMutation()
    {
        var run = Fresh();
        string before = OtherStates(run);
        Check(DemoLifeTendency.Record(run, WeakT) && DemoLifeTendency.Record(run, "DEMO_CHIEF_SECOND_1"), "Free observations setup failed.");
        string captured = JsonUtility.ToJson(run);
        for (int n = 0; n < 5; n++) { DemoLifeTendency.BuildSnapshot(run); DemoLifeTendency.TypePreview(run); DemoLifeTendency.EndingPreview(run); }
        Check(before == OtherStates(run), "Observation changed rewards, relation, memory tags, core or job state.");
        Check(captured == JsonUtility.ToJson(run), "Repeated preview changed persistent history.");
        var resumed = Copy(run);
        Check(before == OtherStates(resumed), "Observation serialization changed unrelated state.");
    }
    static string OtherStates(RunState run) =>
        JsonUtility.ToJson(run.PlayerState) + JsonUtility.ToJson(run.StyleState) + JsonUtility.ToJson(run.JobEvidenceState) +
        JsonUtility.ToJson(run.RelationStates) + JsonUtility.ToJson(run.MemoryState) + JsonUtility.ToJson(run.ActiveCoreEventState) +
        JsonUtility.ToJson(run.LifeProgress) + JsonUtility.ToJson(run.MemoryCards) + JsonUtility.ToJson(run.TrustQuests) +
        JsonUtility.ToJson(run.ExplorationProgress);
    static void FullMode()
    {
        var policy = DemoExperiencePolicy.Current; bool old = policy.demo;
        try {
            policy.demo = false; var run = Fresh();
            Check(DemoExperiencePolicy.ExplorationAvailable, "Full-version exploration gate changed.");
            Check(!DemoLifeTendency.Record(run, WeakT) && RawCount(run) == 0, "Demo observation recording enabled in full version.");
        } finally { policy.demo = old; }
    }
    static string AppendProperty(string json, string property) => json.Substring(0, json.Length - 1) + "," + property + "}";
    static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).SetValue(target, value);
    static string WithoutProperty(string json, string name)
    {
        string token = "\"" + name + "\":";
        int start = json.IndexOf(token, StringComparison.Ordinal);
        Check(start >= 0, "Legacy fixture field not found: " + name);
        int end = start + token.Length, depth = 0; bool quoted = false, escaped = false;
        for (; end < json.Length; end++) {
            char ch = json[end];
            if (quoted) { if (escaped) escaped = false; else if (ch == '\\') escaped = true; else if (ch == '"') quoted = false; }
            else if (ch == '"') quoted = true;
            else if (ch == '{' || ch == '[') depth++;
            else if (ch == '}' || ch == ']') { if (depth == 0) break; depth--; }
            else if (ch == ',' && depth == 0) break;
        }
        int removeAt = start;
        if (start > 0 && json[start - 1] == ',') removeAt--;
        else if (end < json.Length && json[end] == ',') end++;
        return json.Remove(removeAt, end - removeAt);
    }
}
#endif
