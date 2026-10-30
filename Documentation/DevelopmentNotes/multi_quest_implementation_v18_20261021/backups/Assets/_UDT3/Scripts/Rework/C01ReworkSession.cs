using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UDT3.Rework
{
    [Serializable]
    public sealed class C01ReworkState
    {
        public string familyId, sessionId, version, contentHash, runtimeContentHash;
        public string playerName, abilitySource, roleId = "", methodSide = "", phase = "Opening";
        public string plannedDepth = "NONE", actualDepth = "NONE", jobId = "", styleAxis = "", styleSide = "";
        public int craft, stamina, craftSnapshot, staminaSnapshot, beatIndex, revision;
        public int jobEvidenceCount, styleEvidenceCount;
        public bool initialNameKnown, npcNameKnown, statSnapshotTaken;
        public bool allowBasic = true, allowDeep = true;
        public bool eventCompleted, callbackQualified, callbackConsumed, callbackWorldConfirmed;
        public List<string> performedBeatIds = new List<string>();
        public List<string> actualActions = new List<string>();
        public List<string> evidenceReceiptIds = new List<string>();
        public List<string> completionReceiptIds = new List<string>();
        public List<string> callbackReceiptIds = new List<string>();
    }

    /// <summary>
    /// Isolated approved G1 C01 review session. Never reads or changes RunState,
    /// production saves, player resources, old C01 evidence or other core events.
    /// A displayed/selected beat is not a performed beat: the scene must explicitly
    /// acknowledge its performed animation through PerformCurrentBeat.
    /// </summary>
    public sealed class C01ReworkSession
    {
        public const string FamilyId = "C01_REWORK_G1_REVIEW";
        private static readonly string[] Phases = { "Opening", "RoleChoice", "Setup", "MethodChoice", "Method", "Outcome", "Handoff", "Name", "Closing", "LifeReady", "Callback", "Complete" };
        public C01ReworkContent Content { get; private set; }
        public C01ReworkState State { get; private set; }
        public string Phase => State.phase;
        public string LastError { get; private set; } = "";
        public C01ReworkRole CurrentRole => Content.roles?.FirstOrDefault(r => r.id == State.roleId);
        public C01ReworkMethod CurrentMethod => CurrentRole?.methods?.FirstOrDefault(m => m.side == State.methodSide);
        public C01ReworkOutcome SelectedOutcome => CurrentRole?.outcomes?.FirstOrDefault(o => o.depth == State.plannedDepth);
        public IReadOnlyList<string> PerformedBeatIds => State.performedBeatIds.AsReadOnly();
        public string CursorKey => State.sessionId + ":" + State.version + ":" + State.phase + ":" + State.roleId + ":" + State.methodSide + ":" + State.beatIndex + ":" + State.revision;
        public C01ReworkBeat CurrentBeat
        {
            get
            {
                C01ReworkBeat[] beats = Beats(State.phase);
                return beats != null && State.beatIndex >= 0 && State.beatIndex < beats.Length ? beats[State.beatIndex] : null;
            }
        }
        public bool CanAdvance => CurrentBeat != null && State.performedBeatIds.Contains(CurrentBeat.id);

        private C01ReworkSession() { }

        public static C01ReworkSession New(C01ReworkContent content, string playerName, int craft, int stamina,
            bool nameKnown, string abilitySource = "fixture", bool allowBasic = true, bool allowDeep = true)
        {
            if (content == null || string.IsNullOrWhiteSpace(playerName) || craft < 10 || craft > 100 || stamina < 10 || stamina > 100 ||
                (abilitySource != "fixture" && abilitySource != "normal"))
                throw new ArgumentException("A valid content, player name, ability source and stats 10..100 are required.");
            var session = new C01ReworkSession { Content = content, State = new C01ReworkState {
                familyId = FamilyId, sessionId = Guid.NewGuid().ToString("N"), version = content.version,
                contentHash = content.sourceSha256, runtimeContentHash = Fingerprint(content), playerName = playerName.Trim(),
                craft = craft, stamina = stamina, initialNameKnown = nameKnown, npcNameKnown = nameKnown,
                abilitySource = abilitySource, allowBasic = allowBasic, allowDeep = allowDeep
            }};
            if (!session.Validate(out string reason)) throw new ArgumentException(reason);
            return session;
        }

        public static bool TryRestore(C01ReworkContent content, C01ReworkState state, out C01ReworkSession session, out string reason)
        {
            session = null;
            var candidate = new C01ReworkSession { Content = content, State = state };
            if (!candidate.Validate(out reason)) return false;
            session = candidate;
            return true;
        }

        public bool ChooseRole(string expectedCursor, string roleId)
        {
            if (!Ready(expectedCursor) || Phase != "RoleChoice") return Reject("Role choice is not available at this cursor.");
            var role = Content.roles.FirstOrDefault(r => r.id == roleId);
            if (role == null) return Reject("Unknown role.");
            State.roleId = role.id;
            Move("Setup");
            return true;
        }

        public bool ChooseMethod(string expectedCursor, string side)
        {
            if (!Ready(expectedCursor) || Phase != "MethodChoice") return Reject("Method choice is not available at this cursor.");
            var method = CurrentRole?.methods?.FirstOrDefault(m => m.side == side);
            if (method == null) return Reject("Unknown method.");
            State.methodSide = method.side;
            State.statSnapshotTaken = true;
            State.craftSnapshot = State.craft;
            State.staminaSnapshot = State.stamina;
            State.plannedDepth = PickOutcome(CurrentRole, State.craftSnapshot, State.staminaSnapshot, State.allowBasic, State.allowDeep).depth;
            Move("Method");
            return true;
        }

        public bool PerformCurrentBeat(string expectedCursor)
        {
            if (!Ready(expectedCursor)) return false;
            C01ReworkBeat beat = CurrentBeat;
            if (beat == null || State.performedBeatIds.Contains(beat.id)) return Reject("No unperformed current beat.");
            // All prerequisites are checked by Ready before any paired evidence/action mutation.
            State.performedBeatIds.Add(beat.id);
            if (Phase == "Method" && beat.id == CurrentMethod.firstPerformanceBeatId)
            {
                State.jobEvidenceCount = State.styleEvidenceCount = 1;
                State.jobId = CurrentRole.jobId;
                State.styleAxis = "JP";
                State.styleSide = CurrentMethod.side;
                State.evidenceReceiptIds.Add(EvidenceReceipt());
            }
            if (Phase == "Outcome" && State.beatIndex == 0)
            {
                State.actualDepth = SelectedOutcome.depth;
                State.actualActions = new List<string>(SelectedOutcome.actualActions);
            }
            LastError = "";
            return true;
        }

        public bool Advance(string expectedCursor)
        {
            if (!Ready(expectedCursor) || !CanAdvance) return Reject("Current beat has not been performed.");
            C01ReworkBeat[] beats = Beats(Phase);
            // Presentation calls Advance only after the line has finished. A short
            // scene cue alone must not grant knowledge before the introduction ends.
            if (Phase == "Name" && !State.initialNameKnown && CurrentBeat.id == "NAME_A02") State.npcNameKnown = true;
            if (State.beatIndex + 1 < beats.Length)
            {
                State.beatIndex++;
                State.revision++;
                LastError = "";
                return true;
            }
            switch (Phase)
            {
                case "Opening": Move("RoleChoice"); break;
                case "Setup": Move("MethodChoice"); break;
                case "Method": Move("Outcome"); break;
                case "Outcome": Move("Handoff"); break;
                case "Handoff": Move("Name"); break;
                case "Name": Move("Closing"); break;
                case "Closing":
                    State.eventCompleted = State.callbackQualified = true;
                    State.completionReceiptIds.Add(CompletionReceipt());
                    Move("LifeReady");
                    break;
                case "Callback":
                    State.callbackConsumed = true;
                    State.callbackReceiptIds.Add(CallbackReceipt());
                    Move("Complete");
                    break;
                default: return Reject("This phase cannot advance.");
            }
            return true;
        }

        public bool BeginLifeVisit(string expectedCursor, bool worldConfirmed)
        {
            if (!Ready(expectedCursor) || Phase != "LifeReady" || !State.callbackQualified || State.callbackConsumed)
                return Reject("No eligible unconsumed C01 life return.");
            State.callbackWorldConfirmed = worldConfirmed;
            Move("Callback");
            return true;
        }

        public bool Validate(out string reason)
        {
            reason = "";
            if (Content == null || State == null || string.IsNullOrWhiteSpace(Content.version) || string.IsNullOrWhiteSpace(Content.sourceSha256) ||
                State.familyId != FamilyId || State.version != Content.version || State.contentHash != Content.sourceSha256 ||
                State.runtimeContentHash != Fingerprint(Content) || !Guid.TryParseExact(State.sessionId, "N", out _) ||
                string.IsNullOrWhiteSpace(State.playerName) || State.craft < 10 || State.craft > 100 || State.stamina < 10 || State.stamina > 100 ||
                (State.abilitySource != "fixture" && State.abilitySource != "normal") || !Phases.Contains(State.phase) || State.beatIndex < 0 ||
                State.revision < 0 || State.revision == int.MaxValue || State.performedBeatIds == null || State.actualActions == null ||
                State.evidenceReceiptIds == null || State.completionReceiptIds == null || State.callbackReceiptIds == null)
                return Invalid(out reason, "Review identity/content/state envelope is invalid.");
            if (!ContentShapeValid()) return Invalid(out reason, "Approved review content shape is invalid.");
            int phase = Array.IndexOf(Phases, Phase);
            bool hasRole = phase >= 2;
            bool hasMethod = phase >= 4;
            if (hasRole != (CurrentRole != null) || (!hasRole && State.roleId != "") ||
                hasMethod != (CurrentMethod != null) || (!hasMethod && State.methodSide != "") || State.statSnapshotTaken != hasMethod)
                return Invalid(out reason, "Intent does not match the current phase.");
            if (hasMethod)
            {
                if (State.craftSnapshot < 10 || State.craftSnapshot > 100 || State.staminaSnapshot < 10 || State.staminaSnapshot > 100 ||
                    SelectedOutcome == null || State.plannedDepth != PickOutcome(CurrentRole, State.craftSnapshot, State.staminaSnapshot, State.allowBasic, State.allowDeep).depth)
                    return Invalid(out reason, "Frozen ability snapshot or eligible outcome is invalid.");
            }
            else if (State.craftSnapshot != 0 || State.staminaSnapshot != 0 || State.plannedDepth != "NONE")
                return Invalid(out reason, "Ability snapshot exists before a method was chosen.");
            var expectedPerformed = new List<string>();
            for (int index = 0; index < phase; index++)
            {
                var previous = Beats(Phases[index]);
                if (previous != null) expectedPerformed.AddRange(previous.Select(b => b.id));
            }
            C01ReworkBeat[] current = Beats(Phase);
            if (current == null || current.Length == 0)
            {
                if (State.beatIndex != 0) return Invalid(out reason, "A non-beat phase has a beat cursor.");
            }
            else
            {
                if (State.beatIndex >= current.Length) return Invalid(out reason, "Beat cursor is out of range.");
                expectedPerformed.AddRange(current.Take(State.beatIndex).Select(b => b.id));
                if (State.performedBeatIds.Contains(current[State.beatIndex].id)) expectedPerformed.Add(current[State.beatIndex].id);
            }
            if (!State.performedBeatIds.SequenceEqual(expectedPerformed) || expectedPerformed.Distinct(StringComparer.Ordinal).Count() != expectedPerformed.Count)
                return Invalid(out reason, "Performed beats contain a skip, future action, duplicate or foreign route.");
            bool firstPerformed = hasMethod && expectedPerformed.Contains(CurrentMethod.firstPerformanceBeatId);
            int expectedEvidence = firstPerformed ? 1 : 0;
            if (State.jobEvidenceCount != expectedEvidence || State.styleEvidenceCount != expectedEvidence ||
                State.jobId != (firstPerformed ? CurrentRole.jobId : "") || State.styleAxis != (firstPerformed ? "JP" : "") ||
                State.styleSide != (firstPerformed ? CurrentMethod.side : "") ||
                !State.evidenceReceiptIds.SequenceEqual(firstPerformed ? new[] { EvidenceReceipt() } : new string[0]))
                return Invalid(out reason, "Intent/actual-performance evidence is inconsistent or duplicated.");
            bool outcomePerformed = hasMethod && expectedPerformed.Contains(SelectedOutcome.beats[0].id);
            if (State.actualDepth != (outcomePerformed ? SelectedOutcome.depth : "NONE") ||
                !State.actualActions.SequenceEqual(outcomePerformed ? SelectedOutcome.actualActions : new string[0]))
                return Invalid(out reason, "Actual actions/depth do not match a completed outcome action beat.");
            int introductionIndex = Array.FindIndex(Content.askName, b => b.id == "NAME_A02");
            bool introduced = State.initialNameKnown || phase > 7 || (Phase == "Name" && State.beatIndex > introductionIndex);
            if (State.npcNameKnown != introduced) return Invalid(out reason, "Name knowledge has no actual introduction.");
            bool completed = phase >= 9;
            bool consumed = phase == 11;
            if (State.eventCompleted != completed || State.callbackQualified != completed || State.callbackConsumed != consumed ||
                (!completed && State.callbackWorldConfirmed) ||
                !State.completionReceiptIds.SequenceEqual(completed ? new[] { CompletionReceipt() } : new string[0]) ||
                !State.callbackReceiptIds.SequenceEqual(consumed ? new[] { CallbackReceipt() } : new string[0]))
                return Invalid(out reason, "Completion/callback receipts are inconsistent.");
            return true;
        }

        public static string Fingerprint(C01ReworkContent content) => Sha256(JsonUtility.ToJson(content));
        public static string Sha256(string text)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text ?? ""))).Replace("-", "").ToLowerInvariant();
        }

        private bool Ready(string cursor)
        {
            if (cursor != CursorKey) return Reject("Stale cursor.");
            return Validate(out string reason) || Reject(reason);
        }
        private bool Reject(string reason) { LastError = reason; return false; }
        private static bool Invalid(out string reason, string message) { reason = message; return false; }
        private void Move(string phase) { State.phase = phase; State.beatIndex = 0; State.revision++; LastError = ""; }
        private string EvidenceReceipt() => State.version + ":" + State.roleId + ":" + State.methodSide + ":PERFORMANCE";
        private string CompletionReceipt() => State.version + ":EVENT_COMPLETE";
        private string CallbackReceipt() => State.version + ":C01_LIFE_RETURN_CONSUMED";

        private C01ReworkBeat[] Beats(string phase)
        {
            switch (phase)
            {
                case "Opening": return Content.opening;
                case "Setup": return CurrentRole?.setup;
                case "Method": return CurrentMethod?.beats;
                case "Outcome": return SelectedOutcome?.beats;
                case "Handoff": return Content.handoff;
                case "Name": return State.initialNameKnown ? Content.knownName : Content.askName;
                case "Closing": return Content.closing;
                case "Callback":
                    var callback = Content.callbacks?.FirstOrDefault(c => c.roleId == State.roleId && c.depth == State.actualDepth);
                    if (callback == null) return null;
                    var prefix = State.npcNameKnown ? Content.namePrefix : new C01ReworkBeat[0];
                    return prefix.Concat(State.callbackWorldConfirmed ? callback.confirmed : callback.fallback).ToArray();
                default: return null;
            }
        }

        private static C01ReworkOutcome PickOutcome(C01ReworkRole role, int craft, int stamina, bool allowBasic, bool allowDeep)
        {
            return role.outcomes.Where(o => craft >= o.craftMin && stamina >= o.staminaMin &&
                (o.depth == "BASE" || allowBasic) && (o.depth != "DEEP" || allowDeep))
                .OrderByDescending(o => o.depth == "DEEP" ? 2 : o.depth == "BASIC" ? 1 : 0).First();
        }

        private bool ContentShapeValid()
        {
            if (Content.opening == null || Content.opening.Length != 8 || Content.roles == null || Content.roles.Length != 4 ||
                Content.handoff == null || Content.handoff.Length == 0 || Content.knownName == null || Content.knownName.Length == 0 ||
                Content.askName == null || Content.askName.Length == 0 || !Content.askName.Any(b => b.id == "NAME_A02") ||
                Content.closing == null || Content.closing.Length == 0 || Content.namePrefix == null || Content.callbacks == null || Content.callbacks.Length != 7)
                return false;
            foreach (var role in Content.roles)
            {
                if (role == null || string.IsNullOrWhiteSpace(role.id) || string.IsNullOrWhiteSpace(role.jobId) || role.setup == null || role.setup.Length == 0 ||
                    role.methods == null || role.methods.Length != 2 || role.outcomes == null || role.outcomes.Length == 0 ||
                    !role.outcomes.Any(o => o.depth == "BASE" && o.craftMin <= 10 && o.staminaMin <= 10) ||
                    !role.methods.Select(m => m.side).OrderBy(x => x).SequenceEqual(new[] { "J", "P" })) return false;
                foreach (var method in role.methods)
                    if (method.beats == null || !method.beats.Any(b => b.id == method.firstPerformanceBeatId)) return false;
                foreach (var outcome in role.outcomes)
                    if (outcome.beats == null || outcome.beats.Length == 0 || outcome.actualActions == null || outcome.actualActions.Length == 0 ||
                        !new[] { "BASE", "BASIC", "DEEP" }.Contains(outcome.depth) ||
                        !Content.callbacks.Any(c => c.roleId == role.id && c.depth == outcome.depth && c.confirmed != null && c.confirmed.Length > 0 && c.fallback != null && c.fallback.Length > 0)) return false;
            }
            return true;
        }
    }
}
