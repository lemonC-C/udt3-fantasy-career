using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UDT3.Rework.DirectAbility
{
    [Serializable]
    public sealed class C01DirectState
    {
        public string familyId, sessionId, runtimeContractVersion, contentVersion, sourceSha256, runtimeContentHash;
        public string playerName, abilitySource, roleId = "", methodSide = "", phase = "Opening";
        public string capacityDepth = "NONE", eligibleExecutionDepth = "NONE", plannedExecutionDepth = "NONE";
        public string abilityDecision = "PENDING", actualMastery = "NONE", actualSourceDepth = "NONE", actualSourceRoute = "";
        public string jobId = "", styleAxis = "", styleSide = "", executionStopReason = "", callbackWorldCondition = "";
        public int craft, stamina, craftSnapshot, staminaSnapshot, beatIndex, revision, executionActionIndex;
        public int choiceCount, abilityOfferCount, abilityChoiceCount, jobEvidenceCount, styleEvidenceCount;
        public bool initialNameKnown, npcNameKnown, statSnapshotTaken, baseCompleted, executionStopped;
        public bool allowBasic = true, allowDeep = true, allowBasicSnapshot, allowDeepSnapshot;
        public bool eventCompleted, callbackQualified, callbackConsumed, callbackWorldConfirmed;
        public List<string> performedBeatIds = new List<string>();
        public List<string> actualActions = new List<string>();
        public List<string> actionReceiptIds = new List<string>();
        public List<string> evidenceReceiptIds = new List<string>();
        public List<string> decisionReceiptIds = new List<string>();
        public List<string> completionReceiptIds = new List<string>();
        public List<string> callbackReceiptIds = new List<string>();
    }

    /// <summary>
    /// Isolated direct-use review. Presentation acknowledges story beats separately
    /// from completed ability actions; choosing USE never records an action.
    /// </summary>
    public sealed class C01DirectSession
    {
        public const string FamilyId = "C01_REWORK_DIRECT_ABILITY_REVIEW";
        public const string RuntimeContractVersion = "C01_DIRECT_ABILITY_V1";
        public const string ApprovedSourceSha256 = "3027aabb5553a7b6219b74105df4d9ec68a0a763f88bbc3ba394b6dd99dfd09d";
        private static readonly string[] Phases = { "Opening", "RoleChoice", "Setup", "MethodChoice", "Method", "AbilityChoice", "AbilityExecution", "Outcome", "Handoff", "Name", "Closing", "LifeReady", "Callback", "Complete" };
        private static readonly string[] ADeepActions = { "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT", "ALIGN_EXISTING_GATE_PIN_GUIDE", "TEST_ONE_GATE_OPEN_CLOSE" };
        private static readonly string[] BBasicActions = { "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE" };
        public C01ReworkContent Content { get; private set; }
        public C01DirectState State { get; private set; }
        public string Phase => State.phase;
        public string LastError { get; private set; } = "";
        public C01ReworkRole CurrentRole => Content.FindRole(State.roleId);
        public C01ReworkMethod CurrentMethod => CurrentRole?.FindMethod(State.methodSide);
        public C01ReworkOutcome SelectedOutcome => CurrentRole?.FindOutcome(State.actualSourceDepth);
        public string CursorKey => State.sessionId + ":" + RuntimeContractVersion + ":" + State.phase + ":" + State.roleId + ":" + State.methodSide + ":" + State.beatIndex + ":" + State.executionActionIndex + ":" + State.revision;
        public C01ReworkBeat CurrentBeat
        {
            get
            {
                var beats = Beats(Phase);
                return beats != null && State.beatIndex >= 0 && State.beatIndex < beats.Length ? beats[State.beatIndex] : null;
            }
        }
        public bool CanAdvance => CurrentBeat != null && State.performedBeatIds.Contains(CurrentBeat.id);
        public string CurrentAbilityAction => Phase == "AbilityExecution" && State.executionActionIndex < ExecutionPlan().Length ? ExecutionPlan()[State.executionActionIndex] : "";
        public string RequiredCallbackWorldCondition => CurrentCallback?.worldCondition ?? "";
        public IReadOnlyList<string> PerformedBeatIds => State.performedBeatIds.AsReadOnly();
        private C01ReworkCallback CurrentCallback => Content.callbacks.FirstOrDefault(c => c.roleId == State.roleId && c.depth == State.actualSourceDepth);
        private C01DirectSession() { }

        public static C01DirectSession New(C01ReworkContent content, string playerName, int craft, int stamina,
            bool nameKnown, string abilitySource = "fixture", bool allowBasic = true, bool allowDeep = true)
        {
            if (!ValidContent(content, out string contentReason)) throw new ArgumentException(contentReason);
            var session = new C01DirectSession { Content = content, State = new C01DirectState {
                familyId = FamilyId, sessionId = Guid.NewGuid().ToString("N"), runtimeContractVersion = RuntimeContractVersion,
                contentVersion = content.version, sourceSha256 = content.sourceSha256, runtimeContentHash = Fingerprint(content),
                playerName = playerName?.Trim(), craft = craft, stamina = stamina, initialNameKnown = nameKnown, npcNameKnown = nameKnown,
                abilitySource = abilitySource, allowBasic = allowBasic, allowDeep = allowDeep
            }};
            if (!session.Validate(out string reason)) throw new ArgumentException(reason);
            return session;
        }

        public static bool TryRestore(C01ReworkContent content, C01DirectState state, out C01DirectSession session, out string reason)
        {
            session = null;
            if (!ValidContent(content, out reason)) return false;
            var candidate = new C01DirectSession { Content = content, State = state };
            if (!candidate.Validate(out reason)) return false;
            session = candidate;
            return true;
        }

        public bool ChooseRole(string expectedCursor, string roleId)
        {
            if (!Ready(expectedCursor) || Phase != "RoleChoice") return Reject("Responsibility is unavailable at this cursor.");
            var role = Content.FindRole(roleId);
            if (role == null) return Reject("Unknown responsibility.");
            State.roleId = role.id; State.choiceCount++;
            Move("Setup");
            return true;
        }

        public bool ChooseMethod(string expectedCursor, string side)
        {
            if (!Ready(expectedCursor) || Phase != "MethodChoice") return Reject("Method is unavailable at this cursor.");
            var method = CurrentRole.FindMethod(side);
            if (method == null) return Reject("Unknown method.");
            State.methodSide = method.side; State.choiceCount++;
            State.statSnapshotTaken = true; State.craftSnapshot = State.craft; State.staminaSnapshot = State.stamina;
            State.allowBasicSnapshot = State.allowBasic; State.allowDeepSnapshot = State.allowDeep;
            State.capacityDepth = Capacity(); State.eligibleExecutionDepth = Eligible();
            Move("Method");
            return true;
        }

        public bool PerformCurrentBeat(string expectedCursor)
        {
            if (!Ready(expectedCursor)) return false;
            var beat = CurrentBeat;
            if (beat == null || State.performedBeatIds.Contains(beat.id)) return Reject("No unperformed story beat.");
            State.performedBeatIds.Add(beat.id);
            if (Phase == "Method" && beat.id == CurrentMethod.firstPerformanceBeatId)
            {
                State.jobId = CurrentRole.jobId; State.styleAxis = "JP"; State.styleSide = CurrentMethod.side;
                State.jobEvidenceCount = State.styleEvidenceCount = 1;
                State.evidenceReceiptIds.Add(Receipt("PERFORMANCE:" + State.roleId + ":" + State.methodSide));
            }
            // BASE includes honest remaining-work actions, such as marking the branch.
            if (Phase == "Outcome" && State.beatIndex == 0 && State.actualSourceDepth == "BASE")
                foreach (string action in SelectedOutcome.actualActions) AddAction(action);
            Touch();
            return true;
        }

        public bool Advance(string expectedCursor)
        {
            if (!Ready(expectedCursor) || !CanAdvance) return Reject("The current story beat has not completed.");
            if (Phase == "Name" && !State.initialNameKnown && CurrentBeat.id == "NAME_A02") State.npcNameKnown = true;
            if (State.beatIndex + 1 < Beats(Phase).Length) { State.beatIndex++; Touch(); return true; }
            switch (Phase)
            {
                case "Opening": Move("RoleChoice"); break;
                case "Setup": Move("MethodChoice"); break;
                case "Method":
                    State.baseCompleted = true;
                    foreach (string action in BaseActions()) AddAction(action);
                    if (State.eligibleExecutionDepth != "NONE") { State.abilityOfferCount = 1; Move("AbilityChoice"); }
                    else { State.abilityDecision = "NOT_OFFERED"; ResolveOutcome(); }
                    break;
                case "Outcome": Move("Handoff"); break;
                case "Handoff": Move("Name"); break;
                case "Name": Move("Closing"); break;
                case "Closing":
                    State.eventCompleted = State.callbackQualified = true;
                    State.completionReceiptIds.Add(Receipt("EVENT_COMPLETE")); Move("LifeReady"); break;
                case "Callback":
                    State.callbackConsumed = true;
                    State.callbackReceiptIds.Add(Receipt("CALLBACK_CONSUMED")); Move("Complete"); break;
                default: return Reject("This phase cannot advance.");
            }
            return true;
        }

        public bool ChooseAbility(string expectedCursor, bool use)
        {
            if (!Ready(expectedCursor) || Phase != "AbilityChoice" || State.abilityDecision != "PENDING")
                return Reject("No undecided ability offer.");
            State.abilityDecision = use ? "USE" : "SKIP"; State.abilityChoiceCount = 1; State.choiceCount++;
            State.decisionReceiptIds.Add(Receipt("ABILITY_DECISION:" + State.abilityDecision));
            if (use) { State.plannedExecutionDepth = State.eligibleExecutionDepth; Move("AbilityExecution"); }
            else ResolveOutcome();
            return true;
        }

        /// <summary>Call only after the named animation/action has actually completed, never on rendering or USE input.</summary>
        public bool CompleteAbilityAction(string expectedCursor, string actionId)
        {
            if (!Ready(expectedCursor) || Phase != "AbilityExecution" || string.IsNullOrEmpty(actionId) || actionId != CurrentAbilityAction)
                return Reject("The action is stale, out of order, or not currently executing.");
            AddAction(actionId); State.executionActionIndex++;
            State.actualMastery = MasteryFromActions(State.actualActions);
            if (State.executionActionIndex == ExecutionPlan().Length) ResolveOutcome();
            else Touch();
            return true;
        }

        public bool StopAbilityExecution(string expectedCursor, string reason)
        {
            if (!Ready(expectedCursor) || Phase != "AbilityExecution" || string.IsNullOrWhiteSpace(reason))
                return Reject("Only an active execution can stop with a reason.");
            State.executionStopped = true; State.executionStopReason = reason.Trim();
            ResolveOutcome();
            return true;
        }

        public bool BeginLifeVisit(string expectedCursor, bool worldConfirmed)
        {
            if (!Ready(expectedCursor) || Phase != "LifeReady" || !State.callbackQualified || State.callbackConsumed)
                return Reject("No completed, unconsumed callback is eligible.");
            State.callbackWorldConfirmed = worldConfirmed; State.callbackWorldCondition = RequiredCallbackWorldCondition;
            Move("Callback");
            return true;
        }

        public bool Validate(out string reason)
        {
            reason = "";
            if (Content == null || State == null || State.familyId != FamilyId || State.runtimeContractVersion != RuntimeContractVersion ||
                State.contentVersion != Content.version || State.sourceSha256 != ApprovedSourceSha256 || Content.sourceSha256 != ApprovedSourceSha256 ||
                State.runtimeContentHash != Fingerprint(Content) || !Guid.TryParseExact(State.sessionId, "N", out _) ||
                string.IsNullOrWhiteSpace(State.playerName) || State.craft < 10 || State.craft > 100 || State.stamina < 10 || State.stamina > 100 ||
                (State.abilitySource != "fixture" && State.abilitySource != "normal") || !Phases.Contains(Phase) || State.beatIndex < 0 ||
                State.revision < 0 || State.revision >= int.MaxValue - 1 || State.performedBeatIds == null || State.actualActions == null ||
                State.actionReceiptIds == null || State.evidenceReceiptIds == null || State.decisionReceiptIds == null ||
                State.completionReceiptIds == null || State.callbackReceiptIds == null)
                return Invalid(out reason, "Direct review identity/content/state envelope is invalid.");
            int phase = Array.IndexOf(Phases, Phase);
            bool hasRole = phase >= 2, hasMethod = phase >= 4, methodDone = phase >= 5, outcomeResolved = phase >= 7;
            if (hasRole != (CurrentRole != null) || (!hasRole && State.roleId != "") || hasMethod != (CurrentMethod != null) ||
                (!hasMethod && State.methodSide != "") || State.statSnapshotTaken != hasMethod || State.baseCompleted != methodDone)
                return Invalid(out reason, "Responsibility/method/base completion does not match the phase.");
            if (hasMethod)
            {
                if (State.craftSnapshot < 10 || State.craftSnapshot > 100 || State.staminaSnapshot < 10 || State.staminaSnapshot > 100 ||
                    State.capacityDepth != Capacity() || State.eligibleExecutionDepth != Eligible())
                    return Invalid(out reason, "The frozen ability or safety snapshot is invalid.");
            }
            else if (State.craftSnapshot != 0 || State.staminaSnapshot != 0 || State.allowBasicSnapshot || State.allowDeepSnapshot ||
                State.capacityDepth != "NONE" || State.eligibleExecutionDepth != "NONE")
                return Invalid(out reason, "Ability snapshot exists before method selection.");

            bool offered = methodDone && State.eligibleExecutionDepth != "NONE";
            bool chose = State.abilityDecision == "USE" || State.abilityDecision == "SKIP";
            bool used = State.abilityDecision == "USE";
            if (State.abilityOfferCount != (offered ? 1 : 0) || State.abilityChoiceCount != (chose ? 1 : 0) ||
                State.choiceCount != (hasRole ? 1 : 0) + (hasMethod ? 1 : 0) + (chose ? 1 : 0) ||
                (!methodDone && State.abilityDecision != "PENDING") ||
                (Phase == "AbilityChoice" && (!offered || State.abilityDecision != "PENDING")) ||
                (Phase == "AbilityExecution" && !used) ||
                (outcomeResolved && !(offered ? chose : State.abilityDecision == "NOT_OFFERED")) ||
                State.plannedExecutionDepth != (used ? State.eligibleExecutionDepth : "NONE") ||
                !State.decisionReceiptIds.SequenceEqual(chose ? new[] { Receipt("ABILITY_DECISION:" + State.abilityDecision) } : Array.Empty<string>()))
                return Invalid(out reason, "The one-time ability decision or offer is inconsistent.");
            var plan = ExecutionPlan();
            if (State.executionActionIndex < 0 || State.executionActionIndex > plan.Length || (!used && State.executionActionIndex != 0) ||
                (used && plan.Length == 0) || (Phase == "AbilityExecution" && (State.executionActionIndex >= plan.Length || State.executionStopped)) ||
                (outcomeResolved && used && State.executionActionIndex != plan.Length && !State.executionStopped) ||
                (State.executionStopped && (!used || !outcomeResolved || State.executionActionIndex >= plan.Length || string.IsNullOrWhiteSpace(State.executionStopReason))) ||
                (!State.executionStopped && State.executionStopReason != ""))
                return Invalid(out reason, "Completed ability actions or partial execution are inconsistent.");

            var expectedActions = new List<string>();
            if (methodDone) expectedActions.AddRange(BaseActions());
            expectedActions.AddRange(plan.Take(State.executionActionIndex));
            string expectedMastery = MasteryFromActions(expectedActions);
            string expectedDepth = expectedMastery == "NONE" ? "BASE" : expectedMastery;
            var expectedRoute = outcomeResolved ? Content.goldenRoutes.FirstOrDefault(r => r.roleId == State.roleId && r.side == State.methodSide &&
                r.depth == expectedDepth && r.nameKnown == State.initialNameKnown) : null;
            if (State.actualMastery != expectedMastery || State.actualSourceDepth != (outcomeResolved ? expectedDepth : "NONE") ||
                State.actualSourceRoute != (expectedRoute?.id ?? "") || (outcomeResolved && (expectedRoute == null || SelectedOutcome == null)))
                return Invalid(out reason, "Actual mastery/outcome was not earned by completed actions.");

            var expectedBeats = new List<string>();
            for (int i = 0; i < phase; i++) { var prior = Beats(Phases[i]); if (prior != null) expectedBeats.AddRange(prior.Select(b => b.id)); }
            var current = Beats(Phase);
            if (current == null || current.Length == 0)
            { if (State.beatIndex != 0) return Invalid(out reason, "A non-story phase has a beat cursor."); }
            else
            {
                if (State.beatIndex >= current.Length) return Invalid(out reason, "Story cursor is out of range.");
                expectedBeats.AddRange(current.Take(State.beatIndex).Select(b => b.id));
                if (State.performedBeatIds.Contains(current[State.beatIndex].id)) expectedBeats.Add(current[State.beatIndex].id);
            }
            if (!State.performedBeatIds.SequenceEqual(expectedBeats) || expectedBeats.Distinct(StringComparer.Ordinal).Count() != expectedBeats.Count)
                return Invalid(out reason, "Story beats contain a skip, duplicate, future action, or foreign route.");
            if (outcomeResolved && expectedDepth == "BASE" && expectedBeats.Contains(SelectedOutcome.beats[0].id))
                foreach (string action in SelectedOutcome.actualActions) if (!expectedActions.Contains(action)) expectedActions.Add(action);
            if (!State.actualActions.SequenceEqual(expectedActions) || expectedActions.Distinct(StringComparer.Ordinal).Count() != expectedActions.Count ||
                !State.actionReceiptIds.SequenceEqual(expectedActions.Select(a => Receipt("ACTION:" + a))))
                return Invalid(out reason, "Actual actions and action receipts do not match completed execution.");
            bool first = hasMethod && expectedBeats.Contains(CurrentMethod.firstPerformanceBeatId);
            if (State.jobEvidenceCount != (first ? 1 : 0) || State.styleEvidenceCount != (first ? 1 : 0) ||
                State.jobId != (first ? CurrentRole.jobId : "") || State.styleAxis != (first ? "JP" : "") || State.styleSide != (first ? CurrentMethod.side : "") ||
                !State.evidenceReceiptIds.SequenceEqual(first ? new[] { Receipt("PERFORMANCE:" + State.roleId + ":" + State.methodSide) } : Array.Empty<string>()))
                return Invalid(out reason, "Responsibility/J/P evidence is missing, premature, or duplicated.");
            int introduction = Array.FindIndex(Content.askName, b => b.id == "NAME_A02");
            bool introduced = State.initialNameKnown || phase > 9 || (Phase == "Name" && State.beatIndex > introduction);
            bool complete = phase >= 11, consumed = Phase == "Complete", callbackStarted = phase >= 12;
            if (introduction < 0 || State.npcNameKnown != introduced || State.eventCompleted != complete || State.callbackQualified != complete ||
                State.callbackConsumed != consumed || (!callbackStarted && State.callbackWorldConfirmed) ||
                State.callbackWorldCondition != (callbackStarted ? RequiredCallbackWorldCondition : "") ||
                !State.completionReceiptIds.SequenceEqual(complete ? new[] { Receipt("EVENT_COMPLETE") } : Array.Empty<string>()) ||
                !State.callbackReceiptIds.SequenceEqual(consumed ? new[] { Receipt("CALLBACK_CONSUMED") } : Array.Empty<string>()))
                return Invalid(out reason, "Name, completion, or callback receipts are inconsistent.");
            return true;
        }

        public static string Fingerprint(C01ReworkContent content) => C01ReworkSession.Sha256(JsonUtility.ToJson(content));
        public static string Sha256(string text) => C01ReworkSession.Sha256(text);

        private static bool ValidContent(C01ReworkContent content, out string reason)
        {
            reason = "";
            if (content == null || content.sourceSha256 != ApprovedSourceSha256)
                return Invalid(out reason, "The approved G1 source identity is required.");
            try { C01ReworkContent.Parse(JsonUtility.ToJson(content)); }
            catch (Exception error) { return Invalid(out reason, "Direct review content is invalid: " + error.Message); }
            return true;
        }
        private string Capacity()
        {
            if (State.roleId == "A") return State.craftSnapshot >= 28 ? "DEEP" : State.craftSnapshot >= 16 ? "BASIC" : "NONE";
            if (State.roleId == "B") return State.staminaSnapshot >= 16 ? "BASIC" : "NONE";
            return "NONE";
        }
        private string Eligible() => !State.allowBasicSnapshot ? "NONE" : Capacity() == "DEEP" && !State.allowDeepSnapshot ? "BASIC" : Capacity();
        private string[] ExecutionPlan()
        {
            if (State.roleId == "A") return State.plannedExecutionDepth == "DEEP" ? ADeepActions : State.plannedExecutionDepth == "BASIC" ? ADeepActions.Take(1).ToArray() : Array.Empty<string>();
            return State.roleId == "B" && State.plannedExecutionDepth == "BASIC" ? BBasicActions : Array.Empty<string>();
        }
        private string[] BaseActions()
        {
            var outcomes = CurrentRole.outcomes;
            return outcomes[0].actualActions.Where(a => outcomes.All(o => o.actualActions.Contains(a))).ToArray();
        }
        private string MasteryFromActions(IEnumerable<string> actions)
        {
            if (State.roleId == "A") return ADeepActions.All(actions.Contains) ? "DEEP" : actions.Contains(ADeepActions[0]) ? "BASIC" : "NONE";
            return State.roleId == "B" && actions.Contains(BBasicActions[0]) ? "BASIC" : "NONE";
        }
        private void ResolveOutcome()
        {
            State.actualMastery = MasteryFromActions(State.actualActions);
            State.actualSourceDepth = State.actualMastery == "NONE" ? "BASE" : State.actualMastery;
            State.actualSourceRoute = Content.goldenRoutes.First(r => r.roleId == State.roleId && r.side == State.methodSide && r.depth == State.actualSourceDepth && r.nameKnown == State.initialNameKnown).id;
            Move("Outcome");
        }
        private void AddAction(string action)
        {
            if (State.actualActions.Contains(action)) return;
            State.actualActions.Add(action); State.actionReceiptIds.Add(Receipt("ACTION:" + action));
        }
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
                    var callback = CurrentCallback;
                    return callback == null ? null : (State.npcNameKnown ? Content.namePrefix : Array.Empty<C01ReworkBeat>()).Concat(State.callbackWorldConfirmed ? callback.confirmed : callback.fallback).ToArray();
                default: return null;
            }
        }
        private bool Ready(string cursor) => cursor == CursorKey ? Validate(out string reason) || Reject(reason) : Reject("Stale cursor.");
        private bool Reject(string reason) { LastError = reason; return false; }
        private static bool Invalid(out string reason, string message) { reason = message; return false; }
        private void Move(string phase) { State.phase = phase; State.beatIndex = 0; Touch(); }
        private void Touch() { State.revision++; LastError = ""; }
        private string Receipt(string kind) => FamilyId + ":" + RuntimeContractVersion + ":" + State.sessionId + ":" + kind;
    }
}
