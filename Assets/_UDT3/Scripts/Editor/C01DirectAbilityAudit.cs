#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Rework;
using UDT3.Rework.DirectAbility;

namespace UDT3.EditorTools
{
    public static class C01DirectAbilityAudit
    {
        [Serializable] public sealed class Report
        {
            public string status = "RUNNING", scope = "Isolated Unity direct-use session, actual-action, save and projection audit; no GUI or normal-growth claim.";
            public string sourceSha256, runtimeContentHash, failure = "", output;
            public int assertions, directRoutes, sourceOutcomes, callbackVariants, callbacks, roundTrips, partialCases, thresholdCases, negativeCases, diskCases;
            public List<RouteReceipt> routes = new List<RouteReceipt>();
        }
        [Serializable] public sealed class RouteReceipt
        {
            public string id, role, side, ceiling, decision, actualDepth, actualRoute;
            public bool initiallyKnown;
            public int choices, abilityOffers, storyBeats, actualActions;
        }
        [Serializable] sealed class Envelope
        {
            public int schemaVersion;
            public string familyId, runtimeContractVersion, contentVersion, sourceSha256, runtimeContentHash, stateJson, stateSha256;
        }
        static readonly string[] AActions = { "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT", "ALIGN_EXISTING_GATE_PIN_GUIDE", "TEST_ONE_GATE_OPEN_CLOSE" };
        const string BAction = "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE";
        static Report report;
        static C01ReworkContent content;
        static readonly HashSet<string> Outcomes = new HashSet<string>();
        static readonly HashSet<string> CallbackVariants = new HashSet<string>();

        public static void Execute()
        {
            RequireIsolated();
            report = new Report();
            string folder = Argument("-c01DirectEvidence");
            if (string.IsNullOrEmpty(folder)) folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Tools", "C01DirectAbility_20261018", "session-audit");
            folder = Path.GetFullPath(folder);
            Check(Path.GetPathRoot(folder).Equals("D:\\", StringComparison.OrdinalIgnoreCase), "Audit evidence must stay on local D:.");
            Directory.CreateDirectory(folder);
            report.output = Path.Combine(folder, "session-audit.json");
            Outcomes.Clear(); CallbackVariants.Clear();
            try
            {
                content = C01DirectPresentation.LoadContent();
                Check(content.sourceSha256 == C01DirectSession.ApprovedSourceSha256, "Approved source identity changed.");
                report.sourceSha256 = content.sourceSha256;
                report.runtimeContentHash = C01DirectSession.Fingerprint(content);
                foreach (var golden in content.goldenRoutes)
                {
                    int craft = golden.roleId == "A" ? golden.depth == "DEEP" ? 28 : golden.depth == "BASIC" ? 16 : 10 : 10;
                    int stamina = golden.roleId == "B" && golden.depth == "BASIC" ? 16 : 10;
                    foreach (bool use in golden.depth == "BASE" ? new[] { false } : new[] { true, false })
                    {
                        var session = New(craft, stamina, golden.nameKnown);
                        var seen = new List<C01ReworkBeat>();
                        StepToLife(session, golden.roleId, golden.side, use, seen);
                        string depth = golden.depth != "BASE" && use ? golden.depth : "BASE";
                        var expected = content.goldenRoutes.Single(r => r.roleId == golden.roleId && r.side == golden.side && r.depth == depth && r.nameKnown == golden.nameKnown);
                        AssertGolden(session, expected, seen);
                        Check(session.State.capacityDepth == (golden.depth == "BASE" ? "NONE" : golden.depth), "Capacity changed when SKIP selected a lower actual outcome.");
                        Check(session.State.abilityDecision == (golden.depth == "BASE" ? "NOT_OFFERED" : use ? "USE" : "SKIP"), "One-time decision metadata is wrong.");
                        Check(session.State.abilityOfferCount == (golden.depth == "BASE" ? 0 : 1), "Unexpected ability offer count.");
                        Check(session.State.choiceCount == (golden.depth == "BASE" ? 2 : 3), "Unexpected direct-use choice count.");
                        Check(session.State.npcNameKnown && session.State.eventCompleted && session.State.callbackQualified && !session.State.callbackConsumed, "Name/completion/callback eligibility mismatch.");
                        report.routes.Add(new RouteReceipt { id = golden.id + (golden.depth == "BASE" ? "_NOT_OFFERED" : use ? "_USE" : "_SKIP"),
                            role = golden.roleId, side = golden.side, ceiling = session.State.capacityDepth, decision = session.State.abilityDecision,
                            actualDepth = session.State.actualSourceDepth, actualRoute = session.State.actualSourceRoute,
                            initiallyKnown = golden.nameKnown, choices = session.State.choiceCount, abilityOffers = session.State.abilityOfferCount,
                            storyBeats = seen.Count, actualActions = session.State.actualActions.Count });
                        Outcomes.Add(session.State.actualSourceRoute);
                        CheckCallbacks(session);
                        report.directRoutes++;
                    }
                }
                report.sourceOutcomes = Outcomes.Count; report.callbackVariants = CallbackVariants.Count;
                Check(report.directRoutes == 40 && Outcomes.Count == 28 && CallbackVariants.Count == 14, "Direct40/source28/callback14 coverage is incomplete.");
                Thresholds();
                PartialExecution();
                NegativeStates();
                DiskStore();
                Check(C01DirectPresentation.Load() != null, "Direct presentation projection did not validate/load.");
                report.status = "PASS";
                Debug.Log("[UDT3 DIRECT] C01DirectAbilityAudit PASS | Direct40 | Source28 | Callback14 | Assertions:" + report.assertions + " | " + report.output);
            }
            catch (Exception error)
            {
                report.status = "FAIL"; report.failure = error.ToString();
                Debug.LogError("[UDT3 DIRECT] C01DirectAbilityAudit FAIL | " + error.Message);
                throw;
            }
            finally { File.WriteAllText(report.output, JsonUtility.ToJson(report, true)); }
        }

        public static void RequireIsolated()
        {
            if (!Application.isBatchMode || Application.companyName != "UDT3_AutomatedAudit" || Application.productName != "WF03C01")
                throw new InvalidOperationException("Direct audit requires the isolated UDT3_AutomatedAudit/WF03C01 batch project.");
        }
        static C01DirectSession New(int craft, int stamina, bool known, bool basic = true, bool deep = true)
            => C01DirectSession.New(content, "검수자", craft, stamina, known, "fixture", basic, deep);

        static void StepToLife(C01DirectSession session, string role, string side, bool use, List<C01ReworkBeat> seen = null)
        {
            int guard = 0;
            while (session.Phase != "LifeReady")
            {
                Check(++guard < 120, "Direct session did not reach LifeReady.");
                string cursor = session.CursorKey;
                if (session.Phase == "RoleChoice")
                {
                    NoMutation(session, () => session.ChooseRole(cursor, "UNKNOWN"), "Unknown role");
                    Check(session.ChooseRole(cursor, role), "Role choice failed: " + session.LastError);
                    Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Role intent created evidence.");
                    NoMutation(session, () => session.ChooseRole(cursor, role), "Stale duplicate role");
                }
                else if (session.Phase == "MethodChoice")
                {
                    Check(session.ChooseMethod(cursor, side), "Method choice failed.");
                    Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Method intent created evidence.");
                    NoMutation(session, () => session.ChooseMethod(cursor, side), "Stale duplicate method");
                }
                else if (session.Phase == "AbilityChoice")
                {
                    Check(session.State.baseCompleted && session.State.actualMastery == "NONE" && session.State.actualSourceDepth == "NONE", "Offer did not follow base work and precede mastery.");
                    Check(session.State.jobEvidenceCount == 1 && session.State.styleEvidenceCount == 1, "Offer lacks single actual performance evidence.");
                    var actions = session.State.actualActions.ToArray();
                    Check(session.ChooseAbility(cursor, use), "Ability decision failed.");
                    Check(session.State.actualMastery == "NONE" && session.State.actualActions.SequenceEqual(actions), "USE/SKIP input invented completed mastery.");
                    NoMutation(session, () => session.ChooseAbility(cursor, use), "Duplicate ability decision");
                }
                else if (session.Phase == "AbilityExecution")
                {
                    string action = session.CurrentAbilityAction;
                    NoMutation(session, () => session.CompleteAbilityAction(cursor, "INVENTED_ACTION"), "Wrong action completion");
                    if (session.State.executionActionIndex == 0 && session.State.plannedExecutionDepth == "DEEP")
                        NoMutation(session, () => session.CompleteAbilityAction(cursor, AActions[2]), "Out-of-order Deep action");
                    Check(session.CompleteAbilityAction(cursor, action), "Ability action did not complete: " + session.LastError);
                    Check(session.State.actualActions.Contains(action), "Completed action receipt missing.");
                    NoMutation(session, () => session.CompleteAbilityAction(cursor, action), "Stale duplicate actual action");
                }
                else Story(session, seen);
                Valid(session); RoundTrip(session);
            }
        }
        static void Story(C01DirectSession session, List<C01ReworkBeat> seen = null)
        {
            var beat = session.CurrentBeat;
            Check(beat != null, "No story beat in phase " + session.Phase);
            bool knownBefore = session.State.npcNameKnown;
            bool completedBefore = session.State.eventCompleted;
            bool consumedBefore = session.State.callbackConsumed;
            seen?.Add(beat);
            string cursor = session.CursorKey;
            NoMutation(session, () => session.Advance(cursor), "Advance before actual beat performance");
            bool first = session.Phase == "Method" && beat.id == session.CurrentMethod.firstPerformanceBeatId;
            if (first) Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Premature method evidence.");
            Check(session.PerformCurrentBeat(cursor), "Story beat performance failed: " + session.LastError);
            Check(session.State.npcNameKnown == knownBefore && session.State.eventCompleted == completedBefore &&
                  session.State.callbackConsumed == consumedBefore, "Render/performance committed name, event or callback before the reading confirmation.");
            if (first) Check(session.State.jobEvidenceCount == 1 && session.State.styleEvidenceCount == 1, "First performance did not create one observation each.");
            NoMutation(session, () => session.Advance(cursor), "Cursor consumed before performance receipt");
            NoMutation(session, () => session.PerformCurrentBeat(session.CursorKey), "Duplicate story performance");
            Valid(session); RoundTrip(session);
            Check(session.Advance(session.CursorKey), "Performed beat did not advance: " + session.LastError);
            Check(session.State.npcNameKnown == (knownBefore || beat.id == "NAME_A02"), "Name memory did not follow the confirmed introduction exactly.");
            Check(session.State.eventCompleted == (completedBefore || session.Phase == "LifeReady"), "Event completion preceded the final closing confirmation.");
            Check(session.State.callbackConsumed == (consumedBefore || session.Phase == "Complete"), "Callback consumption preceded its final confirmation.");
            NoMutation(session, () => session.Advance(cursor), "Stale story advance");
        }
        static void AssertGolden(C01DirectSession session, C01ReworkGoldenRoute golden, List<C01ReworkBeat> seen)
        {
            Check(seen.Count == golden.beats.Length, "Actual source beat count mismatch.");
            for (int i = 0; i < seen.Count; i++)
                Check(JsonUtility.ToJson(seen[i]) == JsonUtility.ToJson(golden.beats[i]), "Original source beat mismatch at " + golden.id + ":" + i);
            Check(session.State.actualSourceDepth == golden.depth && session.State.actualSourceRoute == golden.id, "Actual result differs from completed execution.");
            Check(session.State.actualActions.SequenceEqual(session.SelectedOutcome.actualActions), "Actual actions differ from the nominal source outcome.");
            Check(session.State.actualMastery == (golden.depth == "BASE" ? "NONE" : golden.depth), "Actual mastery/source depth mapping is wrong.");
            Check(session.State.jobEvidenceCount == 1 && session.State.styleEvidenceCount == 1 &&
                  session.State.jobId == session.CurrentRole.jobId && session.State.styleAxis == "JP" && session.State.styleSide == golden.side,
                  "Responsibility/method evidence changed with mastery decision.");
        }
        static void CheckCallbacks(C01DirectSession completed)
        {
            string stateJson = JsonUtility.ToJson(completed.State);
            foreach (bool confirmed in new[] { false, true })
            {
                Check(C01DirectSession.TryRestore(content, JsonUtility.FromJson<C01DirectState>(stateJson), out var visit, out string reason), "Callback fork restore failed: " + reason);
                var callback = content.FindCallback(visit.SelectedOutcome.callbackId);
                var expected = content.namePrefix.Concat(confirmed ? callback.confirmed : callback.fallback).ToArray();
                string cursor = visit.CursorKey;
                Check(visit.BeginLifeVisit(cursor, confirmed), "Eligible actual-depth callback did not begin.");
                NoMutation(visit, () => visit.BeginLifeVisit(cursor, !confirmed), "Duplicate life visit");
                int index = 0;
                while (visit.Phase == "Callback")
                {
                    Check(index < expected.Length && JsonUtility.ToJson(visit.CurrentBeat) == JsonUtility.ToJson(expected[index]), "Callback invented unperformed mastery or wrong follow-up.");
                    Check(!visit.State.callbackConsumed, "Callback consumed before all displayed text.");
                    Story(visit); Valid(visit); RoundTrip(visit); index++;
                }
                Check(index == expected.Length && visit.Phase == "Complete" && visit.State.callbackConsumed &&
                      visit.State.callbackReceiptIds.Count == 1 && visit.State.completionReceiptIds.Count == 1, "Callback consumption duplicated or missing.");
                Check(visit.State.jobEvidenceCount == 1 && visit.State.styleEvidenceCount == 1, "Callback duplicated job/style evidence.");
                NoMutation(visit, () => visit.BeginLifeVisit(visit.CursorKey, !confirmed), "Consumed callback replay");
                NoMutation(visit, () => visit.Advance(visit.CursorKey), "Advance after final callback");
                CallbackVariants.Add(callback.id + (confirmed ? ":CONFIRMED" : ":FALLBACK"));
                report.callbacks++;
            }
        }
        static void Thresholds()
        {
            foreach (int craft in new[] { 10, 15, 16, 27, 28, 100 })
                foreach (string side in new[] { "J", "P" })
                {
                    var s = New(craft, 100, false); StepToLife(s, "A", side, true);
                    Check(s.State.actualSourceDepth == (craft >= 28 ? "DEEP" : craft >= 16 ? "BASIC" : "BASE"), "Craft boundary error.");
                    report.thresholdCases++;
                }
            foreach (int stamina in new[] { 10, 15, 16, 28, 100 })
                foreach (string side in new[] { "J", "P" })
                {
                    var s = New(100, stamina, false); StepToLife(s, "B", side, true);
                    Check(s.State.actualSourceDepth == (stamina >= 16 ? "BASIC" : "BASE") && s.State.actualMastery != "DEEP", "Stamina ceiling became Deep.");
                    report.thresholdCases++;
                }
            foreach (string role in new[] { "C", "D" })
                foreach (string side in new[] { "J", "P" })
                {
                    var s = New(100, 100, false); StepToLife(s, role, side, true);
                    Check(s.State.abilityOfferCount == 0 && s.State.choiceCount == 2 && s.State.abilityDecision == "NOT_OFFERED", "Unrelated high stats created an ability menu.");
                    report.thresholdCases++;
                }
            foreach (var flags in new[] { new[] { false, false }, new[] { false, true }, new[] { true, false }, new[] { true, true } })
            {
                var s = New(28, 16, false, flags[0], flags[1]); StepToLife(s, "A", "P", true);
                Check(s.State.actualSourceDepth == (!flags[0] ? "BASE" : !flags[1] ? "BASIC" : "DEEP"), "Safe eligible ceiling mismatch.");
                report.thresholdCases++;
            }
            var frozen = New(16, 10, false); MoveTo(frozen, "Method", "A", "J");
            frozen.State.craft = 100;
            StepToLife(frozen, "A", "J", true);
            Check(frozen.State.craftSnapshot == 16 && frozen.State.capacityDepth == "BASIC" && frozen.State.actualMastery == "BASIC", "Live stat overrode the frozen ceiling.");
            report.thresholdCases++;
        }
        static void PartialExecution()
        {
            foreach (string side in new[] { "J", "P" })
                foreach (int completed in new[] { 0, 1, 2 })
                {
                    var s = New(28, 16, false);
                    MoveTo(s, "AbilityChoice", "A", side);
                    Check(s.ChooseAbility(s.CursorKey, true), "Partial execution USE failed.");
                    for (int i = 0; i < completed; i++)
                    {
                        Check(s.CurrentAbilityAction == AActions[i], "Wrong partial action order.");
                        Check(s.CompleteAbilityAction(s.CursorKey, AActions[i]), "Partial action failed.");
                        Valid(s); RoundTrip(s);
                    }
                    string cursor = s.CursorKey;
                    Check(s.StopAbilityExecution(cursor, "audit interruption after " + completed), "Execution did not stop.");
                    NoMutation(s, () => s.StopAbilityExecution(cursor, "duplicate"), "Duplicate execution stop");
                    Check(s.State.executionStopped && s.State.plannedExecutionDepth == "DEEP" &&
                          s.State.actualSourceDepth == (completed == 0 ? "BASE" : "BASIC") &&
                          s.State.actualMastery == (completed == 0 ? "NONE" : "BASIC"), "Partial failure fabricated full Deep success.");
                    foreach (string action in AActions.Skip(completed))
                        Check(!s.State.actualActions.Contains(action), "Uncompleted upper action was recorded.");
                    Valid(s); RoundTrip(s); StepToLife(s, "A", side, true);
                    CheckCallbacks(s); report.partialCases++;
                }
            var b = New(10, 16, false); MoveTo(b, "AbilityChoice", "B", "J");
            Check(b.ChooseAbility(b.CursorKey, true) && b.CurrentAbilityAction == BAction, "Guardian execution did not start.");
            Check(b.StopAbilityExecution(b.CursorKey, "stone movement could not complete"), "Guardian stop failed.");
            StepToLife(b, "B", "J", true);
            Check(b.State.actualMastery == "NONE" && !b.State.actualActions.Contains(BAction), "Uncompleted stone became actual mastery.");
            report.partialCases++;
        }
        static void MoveTo(C01DirectSession s, string phase, string role, string side)
        {
            int guard = 0;
            while (s.Phase != phase)
            {
                Check(++guard < 80, "Could not reach " + phase);
                if (s.Phase == "RoleChoice") Check(s.ChooseRole(s.CursorKey, role), "Role staging failed.");
                else if (s.Phase == "MethodChoice") Check(s.ChooseMethod(s.CursorKey, side), "Method staging failed.");
                else Story(s);
                Valid(s); RoundTrip(s);
            }
        }
        static void NegativeStates()
        {
            var pending = New(28, 16, false); MoveTo(pending, "Method", "A", "J");
            NoMutation(pending, () => pending.ChooseAbility(pending.CursorKey, true), "Ability before actual base work");
            Action<C01DirectState>[] mutations = {
                s => s.familyId = "EV_CORE_C01", s => s.runtimeContractVersion = "OLD_AUTO", s => s.sourceSha256 = "wrong",
                s => s.runtimeContentHash = "wrong", s => s.phase = "garbage", s => s.beatIndex = 500,
                s => s.jobEvidenceCount = 1, s => s.styleEvidenceCount = 1, s => s.styleAxis = "SN",
                s => s.actualMastery = "DEEP", s => s.actualSourceDepth = "DEEP", s => s.actualActions.Add(AActions[2]),
                s => s.npcNameKnown = true, s => s.eventCompleted = true, s => s.callbackConsumed = true,
                s => s.performedBeatIds.Add("END03"), s => s.capacityDepth = "NONE", s => s.statSnapshotTaken = false,
                s => s.executionActionIndex = 2, s => s.abilityDecision = "USE", s => s.abilityOfferCount = 1,
                s => s.decisionReceiptIds.Add("invented"), s => s.actionReceiptIds.Add("invented")
            };
            foreach (var mutate in mutations)
            {
                var state = JsonUtility.FromJson<C01DirectState>(JsonUtility.ToJson(pending.State));
                mutate(state);
                string preserved = JsonUtility.ToJson(state);
                Check(!C01DirectSession.TryRestore(content, state, out _, out _), "Impossible direct state restored.");
                Check(JsonUtility.ToJson(state) == preserved, "Rejected state was rewritten.");
                report.negativeCases++;
            }
            var old = C01ReworkSession.New(content, "구형", 28, 16, false);
            Check(!C01DirectSession.TryRestore(content, JsonUtility.FromJson<C01DirectState>(JsonUtility.ToJson(old.State)), out _, out _), "G2 automatic save became direct evidence.");
            report.negativeCases++;
        }
        static void DiskStore()
        {
            string path = Path.Combine(C01DirectSaveStore.RootDirectory, "audit-" + Guid.NewGuid().ToString("N") + ".json");
            string root = Path.GetFullPath(C01DirectSaveStore.RootDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            Check(Path.GetFullPath(path).StartsWith(root, StringComparison.OrdinalIgnoreCase), "Audit disk path escaped the isolated namespace.");
            try
            {
                var s = New(28, 16, false); MoveTo(s, "AbilityChoice", "A", "J");
                Check(C01DirectSaveStore.Save(s, path, out string reason), "Initial isolated disk save failed: " + reason);
                LoadSame(s, path);
                Check(s.ChooseAbility(s.CursorKey, true), "Disk USE staging failed.");
                Check(C01DirectSaveStore.Save(s, path, out reason), "Atomic replacement save failed: " + reason);
                LoadSame(s, path);
                Check(s.CompleteAbilityAction(s.CursorKey, AActions[0]), "Disk partial action failed.");
                Check(C01DirectSaveStore.Save(s, path, out reason), "Partial action disk save failed: " + reason);
                LoadSame(s, path);
                Check(s.StopAbilityExecution(s.CursorKey, "disk partial completion"), "Disk partial stop failed.");
                Check(C01DirectSaveStore.Save(s, path, out reason), "Stopped execution disk save failed: " + reason);
                LoadSame(s, path);
                string valid = File.ReadAllText(path);
                Action<Envelope>[] bad = {
                    e => e.schemaVersion = 1, e => e.familyId = "EV_CORE_C01", e => e.runtimeContractVersion = "OLD_AUTO",
                    e => e.sourceSha256 = "wrong", e => e.runtimeContentHash = "wrong", e => e.stateSha256 = "wrong",
                    e => e.stateJson = "{}"
                };
                foreach (var mutate in bad)
                {
                    var envelope = JsonUtility.FromJson<Envelope>(valid); mutate(envelope);
                    string text = JsonUtility.ToJson(envelope, true); File.WriteAllText(path, text);
                    Check(!C01DirectSaveStore.TryLoad(content, path, out _, out _), "Corrupt/foreign disk save was accepted.");
                    Check(File.ReadAllText(path) == text, "Rejected disk save was overwritten.");
                    report.diskCases++;
                }
                File.WriteAllText(path, valid);
                var changed = C01ReworkContent.Parse(JsonUtility.ToJson(content)); changed.version += "_changed";
                Check(!C01DirectSaveStore.TryLoad(changed, path, out _, out _), "Changed content restored an old direct save.");
                string outside = Path.Combine(Path.GetDirectoryName(Application.dataPath), "outside-direct-audit.json");
                Check(!C01DirectSaveStore.Save(s, outside, out _), "Outside-namespace save was permitted.");
                Check(!C01DirectSaveStore.TryLoad(content, outside, out _, out _), "Outside-namespace load was permitted.");
                report.diskCases += 3;
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }
        static void LoadSame(C01DirectSession s, string path)
        {
            Check(C01DirectSaveStore.TryLoad(content, path, out var restored, out string reason), "Disk load failed: " + reason);
            Check(JsonUtility.ToJson(restored.State) == JsonUtility.ToJson(s.State) && restored.CursorKey == s.CursorKey &&
                  restored.CurrentAbilityAction == s.CurrentAbilityAction, "Disk restore changed action stage or state.");
            report.diskCases++;
        }
        static void RoundTrip(C01DirectSession s)
        {
            string before = JsonUtility.ToJson(s.State);
            Check(C01DirectSession.TryRestore(content, JsonUtility.FromJson<C01DirectState>(before), out var restored, out string reason), "Direct restore failed: " + reason);
            Check(JsonUtility.ToJson(restored.State) == before && restored.CursorKey == s.CursorKey &&
                  restored.CanAdvance == s.CanAdvance && restored.CurrentAbilityAction == s.CurrentAbilityAction, "Round-trip changed staged meaning or receipts.");
            report.roundTrips++;
        }
        static void NoMutation(C01DirectSession s, Func<bool> action, string label)
        {
            string before = JsonUtility.ToJson(s.State);
            Check(!action(), label + " unexpectedly succeeded.");
            Check(JsonUtility.ToJson(s.State) == before, label + " changed actual state.");
        }
        static void Valid(C01DirectSession s) { Check(s.Validate(out string reason), "Invalid direct state: " + reason); }
        static void Check(bool value, string message)
        {
            if (report != null) report.assertions++;
            if (!value) throw new InvalidOperationException(message);
        }
        static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == key) return args[i + 1];
            return "";
        }
    }
}
#endif
