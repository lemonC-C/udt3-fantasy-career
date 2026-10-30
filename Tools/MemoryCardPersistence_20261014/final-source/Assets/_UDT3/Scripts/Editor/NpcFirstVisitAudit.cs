#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>First-visit execution and disk-resume audit; all evidence uses an isolated explicit path.</summary>
    public static class NpcFirstVisitAudit
    {
        private static ActivityPlanCatalog cards;
        private static LifeCalendarDefinition dates;
        private static LifeResourceDefinition costs;
        private static int diskChecks;

        [Serializable] private sealed class RouteEvidence
        {
            public string scene, npc, activity, choice;
            public int displayedLines, diskResumes;
        }
        [Serializable] private sealed class AuditEvidence
        {
            public string result = "PASS";
            public int npcCount, sceneCount, approvedIdCount, branchCount, diskResumes, saveVersion;
            public bool defaultSaveUnchanged;
            public List<RouteEvidence> routes = new List<RouteEvidence>();
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string evidenceRoot = EvidenceRoot();
            string cursorRoot = Path.Combine(evidenceRoot, "npc-first-visit-cursors");
            Check(!Directory.Exists(cursorRoot) && !File.Exists(Path.Combine(evidenceRoot, "npc-first-visit-results.json")),
                "Use a fresh evidence directory; earlier audit evidence must be preserved.");
            Directory.CreateDirectory(cursorRoot);
            string originalSave = RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            try
            {
                Check(RunState.CurrentSaveVersion == 18, "First visits must use the current SaveVersion18 schema.");
                cards = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                costs = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                Check(cards != null && dates != null && costs != null, "Life fixture assets are missing.");
                var definitions = LoadDefinitions();
                var ids = new HashSet<string>(StringComparer.Ordinal);
                var npcs = new HashSet<string>(StringComparer.Ordinal);
                var activities = new HashSet<string>(StringComparer.Ordinal);
                var evidence = new AuditEvidence { saveVersion = RunState.CurrentSaveVersion };
                diskChecks = 0;
                foreach (var definition in definitions)
                {
                    Check(npcs.Add(definition.NpcId) && activities.Add(definition.ActivityId), "First-visit NPC/activity is duplicated.");
                    Check(definition.RequiredStage == 0 && definition.RequiresKnownFirstGeneralConversation,
                        "First-visit eligibility must require known history and Stage 0.");
                    Check(definition.CompletionGlobalTagId == RoutineDialogueAudit.Tag,
                        "First visits may grant only the approved general-conversation completion tag.");
                    Check(definition.Nodes.Count == 6, "First visits must retain the six-node approved structure.");
                    AddId(ids, definition.SceneId);
                    foreach (var node in definition.Nodes)
                    {
                        AddId(ids, node.NodeId);
                        foreach (var choice in node.Choices) AddId(ids, choice.ChoiceId);
                    }
                    var opening = definition.FindNode(definition.OpeningNodeId);
                    var decision = definition.FindNode(opening.NextNodeId);
                    Check(decision != null && decision.Kind == "Choice" && decision.Choices.Count == 3,
                        "First visit must present three authored choices after the opening.");
                    for (int branch = 0; branch < decision.Choices.Count; branch++)
                        evidence.routes.Add(AuditRoute(definition, decision.Choices[branch], cursorRoot));
                    AuditEligibility(definition);
                    AuditInvalidResume(definition, decision);
                }
                Check(definitions.Count == 13 && npcs.Count == 13 && activities.Count == 13, "Expected thirteen unique NPC first visits.");
                Check(ids.Count == 130 && evidence.routes.Count == 39, "Expected 130 approved IDs and 39 complete paths.");
                // Preserve the independent literal Gaius oracle, conditional C01 greeting and Save8 migration tests.
                RoutineDialogueAudit.Execute();
                Check(RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()) == originalSave,
                    "The default save changed during first-visit verification.");
                evidence.npcCount = npcs.Count;
                evidence.sceneCount = definitions.Count;
                evidence.approvedIdCount = ids.Count;
                evidence.branchCount = evidence.routes.Count;
                evidence.diskResumes = diskChecks;
                evidence.defaultSaveUnchanged = true;
                File.WriteAllText(Path.Combine(evidenceRoot, "npc-first-visit-results.json"), JsonUtility.ToJson(evidence, true), new UTF8Encoding(false));
                Debug.Log("[UDT3] NPC FIRST VISIT AUDIT PASS | NPCs:13 | Branches:39/39 | ApprovedIDs:130 | DiskResumes:" + diskChecks +
                    " | EachCursor:PASS | Completion:EXACTLY_ONCE | RepeatVisit:REJECTED | InvalidOwnerContent:REJECTED" +
                    " | CoreResourcesRelationsJobStyle:UNCHANGED | GaiusRegression:PASS | SaveVersion:18 | DefaultSave:UNCHANGED");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] NPC FIRST VISIT AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        private static string EvidenceRoot()
        {
            string argument = DialogueRehearsalAudit.Argument("-npcFirstVisitEvidence");
            Check(!string.IsNullOrWhiteSpace(argument) && Path.IsPathRooted(argument), "An absolute -npcFirstVisitEvidence path is required.");
            string root = Path.GetFullPath(argument).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string project = Directory.GetParent(Application.dataPath).FullName;
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string localLow = Path.Combine(Directory.GetParent(local).FullName, "LocalLow");
            Check(!Within(root, project) && !Within(root, localLow) && !Within(root, Application.persistentDataPath),
                "Audit evidence must be outside the project and all LocalLow/personal save folders.");
            Directory.CreateDirectory(root);
            return root;
        }

        private static bool Within(string path, string parent)
        {
            parent = Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return path.Equals(parent, StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith(parent + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }

        private static List<RoutineDialogueDefinition> LoadDefinitions()
        {
            var result = new List<RoutineDialogueDefinition>();
            foreach (string guid in AssetDatabase.FindAssets("t:TextAsset", new[] { "Assets/_UDT3/Resources/RoutineDialogues" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
                result.Add(RoutineDialogueDefinition.FromJson(AssetDatabase.LoadAssetAtPath<TextAsset>(path).text));
            }
            result.Sort((left, right) => string.CompareOrdinal(left.SceneId, right.SceneId));
            return result;
        }

        private static RunState NewFixture(RoutineDialogueDefinition definition, bool applyFirst = true)
        {
            PlanActivityCard visit = cards.FindCard(definition.ActivityId);
            Check(visit != null && visit.OwnerNpcId.Value == definition.NpcId, "Dialogue activity/NPC does not match the life catalog.");
            PlayerState player = PlayerState.CreateLifeInitialState(60);
            player.SetPlayerName("테스트");
            var progression = new HalfMonthXpProgression(dates.CreateCalendar(), player, cards.IsKnownActivity,
                ResolveGrowth, StatXpOverflowPolicy.RequireDecision, costs.CreatePolicy(), id => costs.Resolve(cards, id));
            string[] plan = { definition.ActivityId, definition.ActivityId, "ACT_REST_HOME", "ACT_REST_HOME" };
            for (int slot = 0; slot < plan.Length; slot++)
                Check(progression.Plan.TrySetSlot(slot, plan[slot], out _), "Fixture plan selection failed.");
            Check(progression.TryConfirmPlan(out _), "Fixture confirmation failed.");
            if (applyFirst) Check(progression.TryApplySlot(progression.Plan, 0, out _, out _), "Fixture visit receipt failed.");
            RunState state = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            state.SetLifeProgress(progression.CaptureState(), 0, false);
            return state;
        }

        private static ActivityGrowthInput ResolveGrowth(string id)
        {
            PlanActivityCard card = cards.FindCard(id);
            return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp);
        }

        private static RouteEvidence AuditRoute(RoutineDialogueDefinition definition, RoutineDialogueChoice choice, string root)
        {
            RunState state = NewFixture(definition);
            string unrelated = Unrelated(state);
            string memoryBefore = JsonUtility.ToJson(state.MemoryState);
            var expectedMemory = JsonUtility.FromJson<MemoryState>(memoryBefore);
            expectedMemory.SetGlobalTag(new StableId(definition.CompletionGlobalTagId), true, out _);
            Check(RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId,
                true, true, true, out var session, out string reason), definition.SceneId + ": " + reason);
            Check(!session.Progress.UsesConditionalOpening, "Fresh fixture unexpectedly selected an alternate greeting.");
            Reject(state, () => session.TryComplete(session.Progress.NodeId, session.Progress.LineIndex, true, out _, out _), "Early completion");
            var route = new RouteEvidence { scene = definition.SceneId, npc = definition.NpcId, activity = definition.ActivityId, choice = choice.ChoiceId };
            string directory = Path.Combine(root, choice.ChoiceId);
            Directory.CreateDirectory(directory);
            ReadBlock(definition, definition.FindNode(definition.OpeningNodeId), directory, route, ref state, ref session);
            Check(session.CurrentNode.Kind == "Choice", "Opening did not reach the authored decision.");
            RoundTrip(definition, directory, route, ref state, ref session);
            string decisionId = session.Progress.NodeId;
            Reject(state, () => session.TryAdvance(decisionId, 0, out _), "Decision bypass");
            Reject(state, () => session.TryChoose(decisionId, "AUDIT_ONLY_UNKNOWN_CHOICE", out _), "Unknown decision");
            Check(session.TryChoose(decisionId, choice.ChoiceId, out reason), reason);
            Reject(state, () => session.TryChoose(decisionId, choice.ChoiceId, out _), "Repeated decision");
            Check(session.Progress.ChoiceId == choice.ChoiceId, "The selected choice was not retained.");
            var reply = definition.FindNode(choice.NextNodeId);
            Check(reply != null && reply.Kind == "Lines", "Choice must lead to its authored response.");
            ReadBlock(definition, reply, directory, route, ref state, ref session);
            var closing = definition.FindNode(reply.NextNodeId);
            Check(closing != null && closing.Kind == "End", "Response must reach the common closing.");
            ReadBlock(definition, closing, directory, route, ref state, ref session);
            Check(session.CanComplete && state.RoutineDialogue.Completed.Count == 0 &&
                JsonUtility.ToJson(state.MemoryState) == memoryBefore, "Showing the last line committed a dialogue effect early.");
            string endId = session.Progress.NodeId;
            int endLine = session.Progress.LineIndex;
            Reject(state, () => session.TryAdvance(endId, endLine, out _), "Terminal bypass");
            Reject(state, () => session.TryComplete(endId, endLine, false, out _, out _), "Invalid completion context");
            Check(session.TryComplete(endId, endLine, true, out bool newlyCompleted, out reason) && newlyCompleted, reason);
            Check(state.RoutineDialogue.Completed.Count == 1 && state.RoutineDialogue.FindCompleted(definition.SceneId).ChoiceId == choice.ChoiceId &&
                JsonUtility.ToJson(state.MemoryState) == JsonUtility.ToJson(expectedMemory), "Completion stored the wrong choice or extra/missing memory effects.");
            string completed = JsonUtility.ToJson(state);
            Check(session.TryComplete(endId, endLine, true, out bool duplicate, out reason) && !duplicate && JsonUtility.ToJson(state) == completed,
                "Duplicate completion changed the state.");
            Reject(state, () => session.TryAdvance(endId, endLine, out _), "Completed advance");
            Reject(state, () => session.TryChoose(endId, choice.ChoiceId, out _), "Completed choice");
            RoundTrip(definition, directory, route, ref state, ref session);
            Check(session.IsComplete && session.Progress.ChoiceId == choice.ChoiceId && Unrelated(state) == unrelated,
                "Dialogue or disk resume changed Core, resources, relations, Job or Style.");
            Check(ActivityAccessEvaluator.IsAvailable(cards.FindCard("ACT_TRAIN_SELF_EMPATHY_BASIC"), state.PlayerState, state.MemoryState),
                "Actual conversation completion did not satisfy the approved empathy gate.");
            Check(state.RoutineDialogue.ClearCompletedActive(), "Could not clear the completed activity presentation.");
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out _, out _),
                "Same-receipt first-visit replay");
            Check(HalfMonthXpProgression.TryRestore(dates.CreateCalendar(), state.PlayerState, cards.IsKnownActivity, ResolveGrowth,
                StatXpOverflowPolicy.RequireDecision, state.LifeProgress, costs.CreatePolicy(), id => costs.Resolve(cards, id), out var next, out reason), reason);
            Check(next.TryApplySlot(next.Plan, 1, out _, out _), "Could not apply the second actual visit.");
            state.SetLifeProgress(next.CaptureState(), 0, false);
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 1, definition.ActivityId, true, true, true, out _, out _),
                "Second actual visit replayed the first conversation");
            return route;
        }

        private static void ReadBlock(RoutineDialogueDefinition definition, RoutineDialogueNode expected, string directory, RouteEvidence route,
            ref RunState state, ref RoutineDialogueSession session)
        {
            Check(session.CurrentNode.NodeId == expected.NodeId, "An unselected branch was entered.");
            for (int index = 0; index < expected.Lines.Count; index++)
            {
                RoundTrip(definition, directory, route, ref state, ref session);
                var actual = session.CurrentLine;
                var line = expected.Lines[index];
                Check(session.Progress.NodeId == expected.NodeId && session.Progress.LineIndex == index &&
                    actual.Text == line.Text && actual.SpeakerId == line.SpeakerId && actual.SpeakerKind == line.SpeakerKind &&
                    actual.SpeakerLabel == line.SpeakerLabel, "A line, speaker, order or cursor changed after disk resume.");
                route.displayedLines++;
                if (expected.Kind == "End" && index == expected.Lines.Count - 1) return;
                RoutineDialogueAudit.Advance(session);
            }
        }

        private static void RoundTrip(RoutineDialogueDefinition definition, string directory, RouteEvidence route,
            ref RunState state, ref RoutineDialogueSession session)
        {
            string before = JsonUtility.ToJson(state);
            string node = session.Progress.NodeId, choice = session.Progress.ChoiceId;
            int line = session.Progress.LineIndex;
            bool complete = session.IsComplete;
            string path = Path.Combine(directory, route.diskResumes.ToString("D3") + ".json");
            Check(!File.Exists(path), "Existing cursor evidence would be overwritten.");
            Check(RunStateFileStore.TrySave(state, path, out long bytes) && bytes > 0, "Cursor disk save failed.");
            Check(RunStateFileStore.TryLoad(path, out state, out _) && state.SaveVersion == RunState.CurrentSaveVersion && JsonUtility.ToJson(state) == before,
                "Disk round trip changed the saved state.");
            Check(RoutineDialogueSession.TryRestore(definition, state, 0, 0, definition.ActivityId, true, out session, out string reason), reason);
            Check(session.Progress.NodeId == node && session.Progress.LineIndex == line && session.Progress.ChoiceId == choice &&
                session.IsComplete == complete && JsonUtility.ToJson(state) == before, "Resume changed the cursor, branch or completion.");
            route.diskResumes++;
            diskChecks++;
        }

        private static void AuditEligibility(RoutineDialogueDefinition definition)
        {
            RunState state = NewFixture(definition);
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, false, true, true, out _, out _), "Absent NPC");
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, false, true, out _, out _), "Urgently departing NPC");
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, false, out _, out _), "Non-general context");
            state = NewFixture(definition, false);
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out _, out _), "Missing activity receipt");
            state = NewFixture(definition);
            for (int stage = 1; stage <= 3; stage++)
            {
                Check(state.RelationStates.GetOrCreate(definition.NpcId).SetStageForDebug(stage), "Stage fixture setup failed.");
                Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out _, out _), "Higher Stage reduced to first visit");
            }
            state = NewFixture(definition);
            JsonUtility.FromJsonOverwrite("{\"historyKnown\":false}", state.RoutineDialogue);
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out _, out _), "Unknown legacy history");
        }

        private static void AuditInvalidResume(RoutineDialogueDefinition definition, RoutineDialogueNode decision)
        {
            RunState state = NewFixture(definition);
            Check(RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out var session, out string reason), reason);
            Reject(state, () => RoutineDialogueSession.TryBegin(definition, state, 0, 0, definition.ActivityId, true, true, true, out _, out _), "Concurrent first visit");
            while (session.CurrentNode.Kind != "Choice") RoutineDialogueAudit.Advance(session);
            Check(session.TryChoose(session.Progress.NodeId, decision.Choices[0].ChoiceId, out reason), reason);
            Reject(state, () => RoutineDialogueSession.TryRestore(definition, state, 0, 1, definition.ActivityId, true, out _, out _), "Different slot owner");
            Reject(state, () => RoutineDialogueSession.TryRestore(definition, state, 1, 0, definition.ActivityId, true, out _, out _), "Different calendar owner");
            Reject(state, () => RoutineDialogueSession.TryRestore(definition, state, 0, 0, "ACT_REST_HOME", true, out _, out _), "Different activity owner");
            string[] patches = {
                "{\"contentVersion\":" + (definition.ContentVersion + 1) + "}", "{\"lineIndex\":999}",
                "{\"nodeId\":\"" + decision.Choices[1].NextNodeId + "\"}",
                "{\"choiceId\":\"AUDIT_ONLY_UNKNOWN_CHOICE\"}", "{\"npcId\":\"AUDIT_ONLY_WRONG_NPC\"}",
                "{\"sceneId\":\"AUDIT_ONLY_WRONG_SCENE\"}", "{\"slotIndex\":1}",
                "{\"usesConditionalOpening\":true}", "{\"completionCommitted\":true}"
            };
            foreach (string patch in patches)
            {
                RunState corrupt = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
                JsonUtility.FromJsonOverwrite(patch, corrupt.RoutineDialogue.Active);
                Reject(corrupt, () => RoutineDialogueSession.TryRestore(definition, corrupt, 0, 0, definition.ActivityId, true, out _, out _),
                    "Invalid persisted owner/content/cursor " + patch);
            }
        }

        private static string Unrelated(RunState state) => state.SaveVersion + "|" + state.RunId + "|" + state.RunSeed + "|" +
            state.HalfMonthIndex + "|" + state.LifeCoreVisitActive + "|" + state.CurrentEventId.Value + "|" + state.CurrentNodeId.Value + "|" +
            JsonUtility.ToJson(state.PlayerState) + JsonUtility.ToJson(state.ActiveCoreEventState) + JsonUtility.ToJson(state.EventStates) +
            JsonUtility.ToJson(state.RelationStates) + JsonUtility.ToJson(state.JobEvidenceState) + JsonUtility.ToJson(state.StyleState) +
            JsonUtility.ToJson(state.LifeProgress);

        private static void AddId(HashSet<string> ids, string id) => Check(ids.Add(id), "ID is duplicated across first visits: " + id);
        private static void Reject(RunState state, Func<bool> command, string label)
        {
            string before = JsonUtility.ToJson(state);
            Check(!command() && JsonUtility.ToJson(state) == before, label + " was accepted or mutated state.");
        }
        private static void Check(bool value, string message) => RoutineDialogueAudit.Check(value, message);
    }
}
#endif
