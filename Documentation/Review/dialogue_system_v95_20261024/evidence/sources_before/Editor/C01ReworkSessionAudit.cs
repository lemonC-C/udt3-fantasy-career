#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Rework;

namespace UDT3.EditorTools
{
    public static class C01ReworkSessionAudit
    {
        [Serializable] private sealed class Report
        {
            public string status, scope, contentVersion, sourceSha256;
            public int routes, callbacks, assertions, roundTrips, negativeCases, thresholdCases, diskCases;
            public List<string> passed = new List<string>();
        }
        private static Report report;
        private static C01ReworkContent content;

        public static void Execute()
        {
            if (Application.companyName != "UDT3_AutomatedAudit" || Application.productName != "WF03C01")
                throw new InvalidOperationException("C01 review audit requires the isolated UDT3_AutomatedAudit/WF03C01 project identity.");
            content = C01ReworkContent.Parse(File.ReadAllText(Path.Combine(Application.dataPath, "_UDT3/Resources/CoreRework/C01_G1.json")));
            report = new Report { status = "RUNNING", scope = "Isolated pure-session/save audit. No graphical play or fun verdict.",
                contentVersion = content.version, sourceSha256 = content.sourceSha256 };
            var callbacks = new HashSet<string>();
            for (int routeIndex = 0; routeIndex < content.goldenRoutes.Length; routeIndex++)
            {
                var golden = content.goldenRoutes[routeIndex];
                int craft = golden.roleId == "A" ? (golden.depth == "DEEP" ? 28 : golden.depth == "BASIC" ? 16 : 10) : 10;
                int stamina = golden.roleId == "B" && golden.depth == "BASIC" ? 16 : 10;
                var session = C01ReworkSession.New(content, "검수자", craft, stamina, golden.nameKnown);
                var seen = new List<C01ReworkBeat>();
                StepToLife(session, golden.roleId, golden.side, seen, true);
                Check(seen.Count == golden.beats.Length, golden.id + ": beat count mismatch");
                for (int i = 0; i < seen.Count; i++) Check(JsonUtility.ToJson(seen[i]) == JsonUtility.ToJson(golden.beats[i]), golden.id + ": approved beat mismatch " + i);
                Check(session.State.actualDepth == golden.depth && session.State.jobEvidenceCount == 1 && session.State.styleEvidenceCount == 1, golden.id + ": result/evidence mismatch");
                Check(session.State.styleAxis == "JP" && session.State.styleSide == golden.side && session.State.abilitySource == "fixture", golden.id + ": diagnostic/source mismatch");
                Check(session.State.npcNameKnown && session.State.eventCompleted && !session.State.callbackConsumed, golden.id + ": completion/name mismatch");
                bool worldConfirmed = routeIndex % 2 == 0;
                string oldCursor = session.CursorKey;
                Check(session.BeginLifeVisit(oldCursor, worldConfirmed), "Life visit should start");
                NoMutation(session, () => session.BeginLifeVisit(oldCursor, !worldConfirmed), "duplicate life visit");
                var expectedCallback = content.FindCallback(session.SelectedOutcome.callbackId);
                var expectedBeats = content.namePrefix.Concat(worldConfirmed ? expectedCallback.confirmed : expectedCallback.fallback).ToArray();
                var callbackSeen = new List<string>();
                while (session.Phase == "Callback")
                {
                    Check(!session.State.callbackConsumed, "Callback consumed before all text was read");
                    callbackSeen.Add(session.CurrentBeat.id);
                    PerformAndAdvance(session, true);
                }
                Check(callbackSeen.SequenceEqual(expectedBeats.Select(b => b.id)), "Callback actual-depth/world-confirmation mismatch");
                Check(session.Phase == "Complete" && session.State.callbackConsumed && session.State.callbackReceiptIds.Count == 1, "Callback not consumed exactly once");
                NoMutation(session, () => session.BeginLifeVisit(session.CursorKey, !worldConfirmed), "second callback variant");
                NoMutation(session, () => session.Advance(session.CursorKey), "advance after complete");
                callbacks.Add(expectedCallback.id);
                report.routes++;
            }
            report.callbacks = callbacks.Count;
            Check(report.routes == 28 && report.callbacks == 7, "Route/callback coverage differs from approved G1");
            report.passed.Add("28 approved routes, 14 outcomes, all 7 callbacks and confirmation/fallback variants");
            CheckThresholds();
            CheckNegativeStates();
            CheckDiskStore();
            report.status = "PASS";
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "CoreC01Rework_20261017"));
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "session-audit.json"), JsonUtility.ToJson(report, true));
            Debug.Log("[UDT3] C01ReworkSessionAudit PASS | Routes:" + report.routes + " | Assertions:" + report.assertions + " | RoundTrips:" + report.roundTrips + " | Scope:NoGUIOrFunVerdict");
        }

        private static void StepToLife(C01ReworkSession session, string role, string side, List<C01ReworkBeat> seen = null, bool roundTrip = false)
        {
            int guard = 0;
            while (session.Phase != "LifeReady")
            {
                Check(++guard < 100, "Session did not reach life return");
                string cursor = session.CursorKey;
                if (session.Phase == "RoleChoice")
                {
                    NoMutation(session, () => session.ChooseRole(cursor, "unknown"), "unknown role");
                    Check(session.ChooseRole(cursor, role), "Role choice failed");
                    Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Role intent created evidence");
                    NoMutation(session, () => session.ChooseRole(cursor, role), "duplicate role input");
                }
                else if (session.Phase == "MethodChoice")
                {
                    Check(session.ChooseMethod(cursor, side), "Method choice failed");
                    Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Method intent created evidence");
                    NoMutation(session, () => session.ChooseMethod(cursor, side), "duplicate method input");
                }
                else
                {
                    seen?.Add(session.CurrentBeat);
                    PerformAndAdvance(session, roundTrip);
                }
                Check(session.Validate(out string reason), "Invalid session after step: " + reason);
                if (roundTrip) RoundTrip(session);
            }
        }

        private static void PerformAndAdvance(C01ReworkSession session, bool roundTrip)
        {
            string cursor = session.CursorKey;
            NoMutation(session, () => session.Advance(cursor), "advance without performed scene cue");
            bool first = session.Phase == "Method" && session.CurrentBeat.id == session.CurrentMethod.firstPerformanceBeatId;
            if (first) Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Evidence exists before actual performance");
            Check(session.PerformCurrentBeat(cursor), "Current beat did not perform: " + session.LastError);
            if (first) Check(session.State.jobEvidenceCount == 1 && session.State.styleEvidenceCount == 1, "First actual performance did not commit paired evidence");
            Check(session.CanAdvance, "Performed beat cannot advance");
            NoMutation(session, () => session.PerformCurrentBeat(cursor), "duplicate performed scene cue");
            Check(session.Validate(out string reason), "Invalid performed state: " + reason);
            if (roundTrip) RoundTrip(session);
            Check(session.Advance(cursor), "Advance failed after performed beat: " + session.LastError);
            NoMutation(session, () => session.Advance(cursor), "stale advance");
        }

        private static void RoundTrip(C01ReworkSession source)
        {
            string before = JsonUtility.ToJson(source.State);
            Check(C01ReworkSession.TryRestore(content, JsonUtility.FromJson<C01ReworkState>(before), out var restored, out string reason), "Round-trip rejected: " + reason);
            Check(JsonUtility.ToJson(restored.State) == before && restored.CursorKey == source.CursorKey && restored.CanAdvance == source.CanAdvance, "Round-trip changed staged meaning or receipts");
            report.roundTrips++;
        }

        private static void CheckThresholds()
        {
            foreach (int craft in new[] { 10, 15, 16, 27, 28, 100 })
                foreach (string side in new[] { "J", "P" })
                {
                    var session = C01ReworkSession.New(content, "경계", craft, 10, false);
                    StepToLife(session, "A", side);
                    string expected = craft >= 28 ? "DEEP" : craft >= 16 ? "BASIC" : "BASE";
                    Check(session.State.actualDepth == expected, "Craft threshold mismatch: " + craft);
                    report.thresholdCases++;
                }
            foreach (int stamina in new[] { 10, 15, 16, 100 })
                foreach (string side in new[] { "J", "P" })
                {
                    var session = C01ReworkSession.New(content, "경계", 10, stamina, false);
                    StepToLife(session, "B", side);
                    Check(session.State.actualDepth == (stamina >= 16 ? "BASIC" : "BASE"), "Stamina threshold mismatch");
                    report.thresholdCases++;
                }
            foreach (var flags in new[] { new[] { false, false }, new[] { false, true }, new[] { true, false }, new[] { true, true } })
            {
                var session = C01ReworkSession.New(content, "안전", 28, 16, true, "fixture", flags[0], flags[1]);
                StepToLife(session, "A", "P");
                Check(session.State.actualDepth == (!flags[0] ? "BASE" : !flags[1] ? "BASIC" : "DEEP"), "Safety fallback upgraded depth");
                Check(session.State.actualActions.SequenceEqual(session.SelectedOutcome.actualActions), "Safety fallback kept unperformed higher actions");
                report.thresholdCases++;
            }
            var snapshot = C01ReworkSession.New(content, "고정", 16, 10, false);
            MoveUntilMethod(snapshot, "A", "J");
            snapshot.State.craft = 100;
            StepToLife(snapshot, "A", "J");
            Check(snapshot.State.actualDepth == "BASIC" && snapshot.State.craftSnapshot == 16, "Live stat changed frozen execution depth");
            report.thresholdCases++;
            report.passed.Add("25 threshold/safety/snapshot cases; Deep fixtures are not normal-growth proof");
        }

        private static void MoveUntilMethod(C01ReworkSession session, string role, string side)
        {
            while (session.Phase != "Method")
            {
                if (session.Phase == "RoleChoice") Check(session.ChooseRole(session.CursorKey, role), "Role staging failed");
                else if (session.Phase == "MethodChoice") Check(session.ChooseMethod(session.CursorKey, side), "Method staging failed");
                else PerformAndAdvance(session, false);
            }
        }

        private static void CheckNegativeStates()
        {
            var pending = C01ReworkSession.New(content, "의도", 28, 16, false);
            MoveUntilMethod(pending, "A", "J");
            Check(pending.State.jobEvidenceCount == 0 && pending.State.actualDepth == "NONE", "Pending state was upgraded");
            Action<C01ReworkState>[] mutations = {
                s => s.familyId = "EV_CORE_C01", s => s.version = "OLD_C01", s => s.contentHash = "wrong",
                s => s.runtimeContentHash = "wrong", s => s.phase = "garbage", s => s.beatIndex = 500,
                s => s.jobEvidenceCount = 1, s => s.styleEvidenceCount = 1, s => s.styleAxis = "SN",
                s => s.actualDepth = "DEEP", s => s.actualActions.Add("ALIGN_EXISTING_GATE_PIN_GUIDE"),
                s => s.npcNameKnown = true, s => s.eventCompleted = true, s => s.callbackConsumed = true,
                s => s.performedBeatIds.Add("END03"), s => s.statSnapshotTaken = false,
                s => s.plannedDepth = "BASE", s => s.evidenceReceiptIds.Add("invented")
            };
            foreach (var mutate in mutations)
            {
                var state = JsonUtility.FromJson<C01ReworkState>(JsonUtility.ToJson(pending.State));
                mutate(state);
                Check(!C01ReworkSession.TryRestore(content, state, out _, out _), "Forged/stale state was accepted");
                report.negativeCases++;
            }
            report.passed.Add("Intent-only resume accepted; future/duplicate/foreign/old-axis evidence rejected");
        }

        private static void CheckDiskStore()
        {
            string path = Path.Combine(C01ReworkSaveStore.RootDirectory, "session-audit-" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var pending = C01ReworkSession.New(content, "저장", 28, 16, false);
                MoveUntilMethod(pending, "A", "P");
                Check(C01ReworkSaveStore.Save(pending, path, out string reason), "Intent save failed: " + reason);
                Check(C01ReworkSaveStore.TryLoad(content, path, out var loaded, out reason), "Intent load failed: " + reason);
                Check(loaded.State.jobEvidenceCount == 0 && loaded.State.styleEvidenceCount == 0 && loaded.Phase == "Method", "Intent disk resume fabricated evidence");
                string original = File.ReadAllText(path);
                using (var locked = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                    Check(!C01ReworkSaveStore.Save(loaded, path, out _), "Locked destination save unexpectedly succeeded");
                Check(File.ReadAllText(path) == original, "Failed locked-file replacement changed the previous save");
                pending.State.jobEvidenceCount = 99;
                Check(!C01ReworkSaveStore.Save(pending, path, out _), "Invalid session save was accepted");
                Check(File.ReadAllText(path) == original, "Rejected save changed previous source");
                Check(!C01ReworkSaveStore.Save(loaded, Path.Combine(Application.persistentDataPath, "production-disallowed.json"), out _), "Production-directory save accepted");
                string corrupted = original.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 999");
                Check(corrupted != original, "Audit schema-corruption fixture failed");
                File.WriteAllText(path, corrupted);
                Check(!C01ReworkSaveStore.TryLoad(content, path, out _, out _), "Wrong-version save accepted");
                Check(File.ReadAllText(path) == corrupted, "Rejected load changed source bytes");
                Check(C01ReworkSaveStore.Save(loaded, path, out reason), "Valid replacement save failed: " + reason);
                StepToLife(loaded, "A", "P");
                Check(loaded.BeginLifeVisit(loaded.CursorKey, false), "Callback staging failed");
                PerformAndAdvance(loaded, true);
                Check(!loaded.State.callbackConsumed, "Prefix-only callback already consumed");
                Check(C01ReworkSaveStore.Save(loaded, path, out reason) && C01ReworkSaveStore.TryLoad(content, path, out loaded, out reason), "Mid-callback disk resume failed: " + reason);
                while (loaded.Phase == "Callback") PerformAndAdvance(loaded, true);
                Check(loaded.State.callbackConsumed && loaded.State.callbackReceiptIds.Count == 1, "Resumed callback consumed incorrectly");
                report.diskCases = 9;
                report.passed.Add("Isolated atomic save/explicit backup, locked-file failure preserves source, intent/mid-callback reload, load rejection preserves source, production path rejected");
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }

        private static void NoMutation(C01ReworkSession session, Func<bool> action, string label)
        {
            string before = JsonUtility.ToJson(session.State);
            Check(!action(), label + " unexpectedly succeeded");
            Check(JsonUtility.ToJson(session.State) == before, label + " changed session state");
        }
        private static void Check(bool ok, string reason)
        {
            report.assertions++;
            if (!ok) throw new InvalidOperationException(reason);
        }
    }
}
#endif
