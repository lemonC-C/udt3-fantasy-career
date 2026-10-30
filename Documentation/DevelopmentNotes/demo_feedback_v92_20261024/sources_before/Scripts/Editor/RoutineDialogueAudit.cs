#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Approved first-visit source, eligibility and durable cursor audit in disposable saves.</summary>
    public static class RoutineDialogueAudit
    {
        internal const string SceneId = "DLG_COACHMAN_FIRST_VISIT";
        internal const string VisitId = "ACT_VISIT_COACHMAN";
        internal const string NpcId = "NPC_COACHMAN";
        internal const string CloseId = "N_COACHMAN_FIRST_VISIT_CLOSE";
        internal const string Tag = "TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED";
        internal static readonly string[] ChoiceIds = { "CH_COACHMAN_FIRST_VISIT_TALK", "CH_COACHMAN_FIRST_VISIT_WORK", "CH_COACHMAN_FIRST_VISIT_HORSE" };
        internal static readonly string[] ChoiceTexts = { "“오늘은 그냥 이야기하러 왔어요.”", "“수레가 서 있을 때는 무슨 일을 하세요?”", "“여기서 말 좀 구경해도 돼요?”" };
        private static readonly string[] Open = {
            "마구간 옆 수레장. 고임목을 받친 빈 수레 곁에서 가이오가 밧줄을 감고 있다.",
            "다가오는 당신을 보고 가이오가 고개를 든다.", "“어, 어디 가려고?”",
            "그는 감던 밧줄을 수레 안에 내려놓고 당신 쪽으로 몸을 돌린다." };
        private static readonly string[][] Replies = {
            new[] { ChoiceTexts[0], "가이오가 빈 수레와 당신을 번갈아 보고 웃는다.", "“그럼 오늘은 수레보다 내가 바쁘겠네.”", "“마침 이 줄만 감으면 손이 비어.”", "“앉아. 짐 얘기 말고 다른 얘기도 좀 하자.”" },
            new[] { ChoiceTexts[1], "“서 있어도 할 일은 많지.”", "“끈도 보고, 바퀴도 보고. 말은 물부터 챙겨야 하고.”", "“수레가 쉰다고 마부까지 꼭 같이 쉬는 건 아니더라.”" },
            new[] { ChoiceTexts[2], "“좋지. 이쪽 울타리 밖에서 보면 돼.”", "“지금은 먹는 중이라 가까이 붙진 말고.”", "가이오가 먹이통 앞의 말을 보고 입꼬리를 올린다.", "“내가 수레 끌고 나올 때보다 이때 표정이 훨씬 좋아.”" } };
        private static readonly string[] Closing = { "가이오가 남은 밧줄을 마저 감아 수레 안쪽에 걸어둔다.", "“한가하면 또 들러. 수레 안 탈 때도.”" };

        public static void Execute()
        {
            RequireIsolated();
            string temp = Path.Combine(Application.temporaryCachePath, "UDT3_RoutineDialogueAudit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            string original = Fingerprint(RunStateFileStore.GetDebugSavePath());
            try
            {
                RoutineDialogueDefinition definition = LoadDefinition();
                Check(RunState.CurrentSaveVersion == 20, "Dialogue uses the current SaveVersion18 schema.");
                AuditSource(definition);
                for (int branch = 0; branch < ChoiceIds.Length; branch++) AuditRoute(definition, branch, temp);
                AuditEligibility(definition);
                AuditInvalidResume(definition);
                AuditMigration(definition, temp);
                Check(Fingerprint(RunStateFileStore.GetDebugSavePath()) == original, "Routine audit touched the default save.");
                Debug.Log("[UDT3] ROUTINE DIALOGUE AUDIT PASS | Source:VERBATIM | Branches:3/3 | ConditionalGreeting:PASS | Eligibility:PASS" +
                    " | CursorDiskResume:PASS | Completion:EXACTLY_ONCE | StaleInput:REJECTED | LegacyV8:UNKNOWN_IN_MEMORY_ONLY | SaveVersion:18 | DefaultSave:UNCHANGED");
            }
            catch (Exception ex) { Debug.LogError("[UDT3] ROUTINE DIALOGUE AUDIT FAIL | " + ex.Message); throw; }
            finally
            {
                foreach (string file in Directory.GetFiles(temp)) File.Delete(file);
                Directory.Delete(temp, false);
            }
        }

        internal static RoutineDialogueDefinition LoadDefinition()
        {
            string[] assets = AssetDatabase.FindAssets("t:TextAsset", new[] { "Assets/_UDT3/Resources/RoutineDialogues" });
            RoutineDialogueDefinition found = null;
            foreach (string guid in assets)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
                TextAsset json = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                if (json == null) continue;
                var candidate = RoutineDialogueDefinition.FromJson(json.text);
                if (candidate.SceneId != SceneId) continue;
                Check(found == null, "More than one imported first-visit source found.");
                found = candidate;
            }
            Check(found != null, "Approved routine dialogue JSON is missing.");
            found.Validate(); return found;
        }

        internal static RunState NewFixture(bool applyFirst = true)
        {
            var cards = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var costs = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(cards != null && dates != null && costs != null, "Life fixture assets missing.");
            PlayerState player = PlayerState.CreateLifeInitialState(60);
            player.SetPlayerName("테스트");
            var life = new HalfMonthXpProgression(dates.CreateCalendar(), player, cards.IsKnownActivity,
                id => { PlanActivityCard card = cards.FindCard(id); return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp); },
                StatXpOverflowPolicy.RequireDecision, costs.CreatePolicy(), id => costs.Resolve(cards, id));
            // Repeat the completed NPC at both ends; other NPCs now have their own first visits.
            string[] activities = { VisitId, VisitId, "ACT_REST_HOME", VisitId };
            for (int i = 0; i < activities.Length; i++) Check(life.Plan.TrySetSlot(i, activities[i], out _), "Fixture selection failed.");
            Check(life.TryConfirmPlan(out _), "Fixture plan confirmation failed.");
            if (applyFirst) Check(life.TryApplySlot(life.Plan, 0, out _, out _), "Fixture visit receipt failed.");
            RunState state = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            state.SetLifeProgress(life.CaptureState(), 0, false);
            return state;
        }

        private static void AuditSource(RoutineDialogueDefinition definition)
        {
            Check(definition.Nodes.Count == 6, "Approved first visit must contain six nodes.");
            AssertLines(definition.FindNode("N_COACHMAN_FIRST_VISIT_OPEN").Lines, Open);
            for (int i = 0; i < 3; i++) AssertLines(definition.FindNode("N_COACHMAN_FIRST_VISIT_REPLY_0" + (i + 1)).Lines, Replies[i]);
            AssertLines(definition.FindNode(CloseId).Lines, Closing);
            var choices = definition.FindNode("N_COACHMAN_FIRST_VISIT_CHOICE").Choices;
            Check(choices.Count == 3, "First visit must expose all three approved choices.");
            for (int i = 0; i < 3; i++) Check(choices[i].ChoiceId == ChoiceIds[i] && choices[i].Text == ChoiceTexts[i] &&
                choices[i].NextNodeId == "N_COACHMAN_FIRST_VISIT_REPLY_0" + (i + 1), "Approved choice mapping changed.");
            Check(definition.FindNode("N_COACHMAN_FIRST_VISIT_OPEN").Lines[0].SpeakerKind == "Narration" &&
                definition.FindNode("N_COACHMAN_FIRST_VISIT_OPEN").Lines[2].SpeakerId == NpcId &&
                definition.FindNode("N_COACHMAN_FIRST_VISIT_REPLY_01").Lines[0].SpeakerId == "PLAYER",
                "Narration, NPC and player speakers must remain distinct.");
        }

        private static void AssertLines(IReadOnlyList<RoutineDialogueLine> actual, string[] expected)
        {
            // Text is intentionally compared to a separate literal oracle, not generated from the imported asset.
            Check(actual.Count == expected.Length, "Approved line count changed.");
            for (int i = 0; i < expected.Length; i++)
            {
                Check(actual[i].Text == expected[i], "Approved line differs at " + i);
            }
        }

        private static void AuditRoute(RoutineDialogueDefinition definition, int branch, string temp)
        {
            RunState state = NewFixture();
            // Approved completed visit adds exactly one familiarity at this slot; all other state remains unchanged.
            var expected=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            var expectedRelation=expected.RelationStates.GetOrCreate(NpcId);
            JsonUtility.FromJsonOverwrite("{\"familiarity\":"+(expectedRelation.Familiarity+1)+",\"lastMeaningfulInteractionIndex\":0}",expectedRelation);
            string unrelated = Unrelated(expected);
            Check(RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out var session, out string reason), reason);
            Check(!session.Progress.UsesConditionalOpening && session.CurrentLine.Text == Open[0], "Fresh visit opening changed.");
            Check(!session.TryComplete(session.Progress.NodeId, session.Progress.LineIndex, true, out _, out _), "Early completion accepted.");
            for (int i = 0; i < Open.Length; i++)
            {
                Check(session.CurrentLine.Text == Open[i], "Opening traversal differs from source.");
                Advance(session);
            }
            Check(session.Choices.Count == 3 && !session.TryAdvance(session.Progress.NodeId, session.Progress.LineIndex, out _), "Choice node auto-advanced.");
            string node = session.Progress.NodeId;
            Check(!session.TryChoose(node, "AUDIT_ONLY_UNKNOWN_CHOICE", out _), "Unknown choice accepted.");
            Check(session.TryChoose(node, ChoiceIds[branch], out reason), reason);
            string chosen = JsonUtility.ToJson(state);
            Check(!session.TryChoose(node, ChoiceIds[(branch + 1) % 3], out _) && JsonUtility.ToJson(state) == chosen, "Stale choice replaced selected branch.");
            string path = Path.Combine(temp, "choice-" + branch + ".json");
            Check(RunStateFileStore.TrySave(state, path, out _) && RunStateFileStore.TryLoad(path, out state, out _), "Choice disk round trip failed.");
            Check(RoutineDialogueSession.TryRestore(definition, state, 0, 0, VisitId, true, out session, out reason), reason);
            Check(session.Progress.ChoiceId == ChoiceIds[branch] && session.CurrentLine.Text == Replies[branch][0], "Saved choice did not resume the actual reply.");
            Check(!RoutineDialogueSession.TryRestore(definition, state, 0, 1, VisitId, true, out _, out _), "Dialogue restored onto a different activity slot.");
            for (int i = 0; i < Replies[branch].Length; i++)
            {
                Check(session.CurrentLine.Text == Replies[branch][i], "Unselected or wrong reply was rendered.");
                Advance(session);
            }
            Check(session.CurrentLine.Text == Closing[0], "Common closing not reached."); Advance(session);
            Check(session.CurrentLine.Text == Closing[1] && session.CanComplete, "Final authored line missing.");
            Check(state.RoutineDialogue.Completed.Count == 0 && !state.MemoryState.ContainsGlobalTag(Tag), "Last line marked dialogue complete before exit.");
            Check(RunStateFileStore.TrySave(state, path, out _) && RunStateFileStore.TryLoad(path, out state, out _) &&
                RoutineDialogueSession.TryRestore(definition, state, 0, 0, VisitId, true, out session, out reason), "Final line disk resume failed.");
            Check(session.CurrentLine.Text == Closing[1] && !state.MemoryState.ContainsGlobalTag(Tag), "Restart completed unfinished dialogue.");
            node = session.Progress.NodeId; int line = session.Progress.LineIndex;
            Check(!session.TryComplete(node, line, false, out _, out _), "Invalid general-conversation context accepted.");
            Check(session.TryComplete(node, line, true, out bool first, out reason) && first, reason);
            Check(state.RoutineDialogue.Completed.Count == 1 && state.RoutineDialogue.FindCompleted(SceneId).ChoiceId == ChoiceIds[branch] &&
                state.MemoryState.ContainsGlobalTag(Tag), "Actual completion/choice/tag missing.");
            string finished = JsonUtility.ToJson(state);
            session.TryComplete(node, line, true, out bool duplicate, out _);
            Check(!duplicate && JsonUtility.ToJson(state) == finished, "Completion applied twice.");
            Check(Unrelated(state) == unrelated, "Routine dialogue changed state beyond the approved +1 familiarity.");
            var cards = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            Check(ActivityAccessEvaluator.IsAvailable(cards.FindCard("ACT_TRAIN_SELF_EMPATHY_BASIC"), state.PlayerState, state.MemoryState), "Actual dialogue did not unlock the approved empathy training gate.");
            Check(RunStateFileStore.TrySave(state, path, out _) && RunStateFileStore.TryLoad(path, out state, out _), "Completed scene disk resume failed.");
            Check(state.RoutineDialogue.Completed.Count == 1 && state.MemoryState.ContainsGlobalTag(Tag), "Completion was lost after restart.");
            RunState laterCore = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            laterCore.EventStates.TryMarkCompleted(new StableId("EV_CORE_C01"), out _);
            Check(RoutineDialogueSession.TryRestore(definition, laterCore, 0, 0, VisitId, true, out var completedAgain, out reason) &&
                completedAgain.IsComplete && !completedAgain.Progress.UsesConditionalOpening && completedAgain.CurrentLine.Text == Closing[1],
                "Later C01 completion reinterpreted a previously completed first-visit greeting: " + reason);
            state.RoutineDialogue.ClearCompletedActive();
            Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out _, out _), "Completed first visit replayed as a new scene.");
        }

        private static void AuditEligibility(RoutineDialogueDefinition definition)
        {
            RunState state = NewFixture();
            Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, false, true, true, out _, out _), "Absent NPC accepted.");
            Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, false, true, out _, out _), "Urgently departing NPC accepted.");
            Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, false, out _, out _), "Unapproved context accepted.");
            Check(!RoutineDialogueSession.TryBegin(definition, NewFixture(false), 0, 0, VisitId, true, true, true, out _, out _), "Unexecuted activity accepted.");
            for (int stage = 1; stage <= 3; stage++)
            {
                state.RelationStates.GetOrCreate(NpcId).SetStageForDebug(stage);
                Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out _, out _), "Stage " + stage + " was reduced to first visit.");
            }
            state = NewFixture(); state.EventStates.TryMarkCompleted(new StableId("EV_CORE_C01"), out _);
            Check(RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out var session, out string reason), reason);
            Check(session.Progress.UsesConditionalOpening && session.CurrentLine.Text == "마구간 옆 수레장. 밧줄을 감던 가이오가 당신을 알아보고 손을 멈춘다.", "C01 greeting variant missing.");
            Advance(session);
            Check(session.CurrentLine.Text == "“어, [PLAYER_NAME]. 오늘은 물길 말고 여기서 보네.”" &&
                session.CurrentText == "“어, 테스트. 오늘은 물길 말고 여기서 보네.”", "C01 greeting lost the authored player-name reference.");
            Advance(session);
            Check(session.CurrentLine.Text == "“잠깐 앉아. 이 줄만 감으면 돼.”" && session.CurrentLines.Count == 3,
                "Conditional opening must preserve the complete three-line approved greeting.");
            state = NewFixture(); state.EventStates.TryMarkCompleted(new StableId("EV_CORE_C01"), out _);
            JsonUtility.FromJsonOverwrite("{\"playerName\":\"\"}", state.PlayerState);
            Check(!RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out _, out _), "C01 greeting invented a missing player name.");
        }

        private static void AuditMigration(RoutineDialogueDefinition definition, string temp)
        {
            RunState source = NewFixture();
            string json = Regex.Replace(LegacyPurchaseFixture.Strip(JsonUtility.ToJson(source)),
                "\\\"saveVersion\\\":\\s*" + RunState.CurrentSaveVersion, "\"saveVersion\":8");
            // A genuine old save has no routine-dialogue state, even if it contains prior activity receipts.
            json = WithoutProperty(json, "routineDialogue");
            string path = Path.Combine(temp, "legacy-v8.json"); File.WriteAllText(path, json);
            string before = Fingerprint(path);
            Check(RunStateFileStore.TryLoad(path, out RunState migrated, out _) && migrated.SaveVersion == RunState.CurrentSaveVersion, "V8 migration failed.");
            Check(Fingerprint(path) == before, "Loading migrated V8 overwrote its source file.");
            Check(!migrated.RoutineDialogue.HistoryKnown && !migrated.RoutineDialogue.HasActive && migrated.RoutineDialogue.Completed.Count == 0 &&
                !migrated.MemoryState.ContainsGlobalTag(Tag), "Legacy receipt was promoted into dialogue history.");
            Check(!RoutineDialogueSession.TryBegin(definition, migrated, 0, 0, VisitId, true, true, true, out _, out _), "Unknown legacy history inferred a first visit.");
            Check(Unrelated(migrated) == Unrelated(source), "Migration changed unrelated old state.");
        }

        private static void AuditInvalidResume(RoutineDialogueDefinition definition)
        {
            RunState state = NewFixture();
            Check(RoutineDialogueSession.TryBegin(definition, state, 0, 0, VisitId, true, true, true, out var session, out string reason), reason);
            while (session.CurrentNode.Kind != "Choice") Advance(session);
            Check(session.TryChoose(session.Progress.NodeId, ChoiceIds[0], out reason), reason);
            string valid = JsonUtility.ToJson(state);
            foreach (string patch in new[] { "{\"contentVersion\":99}", "{\"lineIndex\":999}",
                "{\"nodeId\":\"N_COACHMAN_FIRST_VISIT_REPLY_02\"}", "{\"choiceId\":\"AUDIT_ONLY_UNKNOWN_CHOICE\"}",
                "{\"usesConditionalOpening\":true}", "{\"completionCommitted\":true}" })
            {
                RunState corrupt = JsonUtility.FromJson<RunState>(valid);
                JsonUtility.FromJsonOverwrite(patch, corrupt.RoutineDialogue.Active);
                string before = JsonUtility.ToJson(corrupt);
                Check(!RoutineDialogueSession.TryRestore(definition, corrupt, 0, 0, VisitId, true, out _, out _) &&
                    JsonUtility.ToJson(corrupt) == before, "Mismatched content/cursor was accepted or silently repaired: " + patch);
            }
            RunState legacyWithNewFacts = JsonUtility.FromJson<RunState>(valid.Replace("\"saveVersion\":" + RunState.CurrentSaveVersion, "\"saveVersion\":8"));
            Check(!legacyWithNewFacts.TryUpgradeLegacyVersion(), "Old-version envelope smuggled in new dialogue facts.");
            RunState missingNewState = JsonUtility.FromJson<RunState>(WithoutProperty(valid, "routineDialogue"));
            Check(!missingNewState.TryUpgradeLegacyVersion(), "Save9 without its dialogue state was silently initialized.");
        }

        internal static void Advance(RoutineDialogueSession session)
        {
            string node = session.Progress.NodeId; int line = session.Progress.LineIndex;
            Check(session.TryAdvance(node, line, out string reason), reason);
            Check(!session.TryAdvance(node, line, out _), "Old advance input skipped an additional authored line.");
        }
        // Fixture-only JSON field removal handles Unity's empty nested serializable objects.
        internal static string WithoutProperty(string json, string name)
        {
            string token = "\"" + name + "\":";
            int start = json.IndexOf(token, StringComparison.Ordinal);
            Check(start >= 0, "Legacy fixture field not found: " + name);
            int end = start + token.Length, depth = 0;
            bool quoted = false, escaped = false;
            for (; end < json.Length; end++)
            {
                char ch = json[end];
                if (quoted)
                { if (escaped) escaped = false; else if (ch == '\\') escaped = true; else if (ch == '"') quoted = false; }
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
        private static string Unrelated(RunState state) => state.CurrentEventId.Value + state.CurrentNodeId.Value + JsonUtility.ToJson(state.PlayerState) +
            JsonUtility.ToJson(state.ActiveCoreEventState) + JsonUtility.ToJson(state.EventStates) + JsonUtility.ToJson(state.RelationStates) +
            JsonUtility.ToJson(state.JobEvidenceState) + JsonUtility.ToJson(state.StyleState) + JsonUtility.ToJson(state.LifeProgress);
        internal static void RequireIsolated()
        {
            string path = Path.GetFullPath(Application.persistentDataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Check(Application.isBatchMode && Application.companyName == "UDT3_AutomatedAudit" && Application.productName == "C02ResponsibilityConfirm" &&
                Path.GetFileName(path) == "C02ResponsibilityConfirm" && Path.GetFileName(Path.GetDirectoryName(path)) == "UDT3_AutomatedAudit",
                "Routine dialogue audits require the disposable isolated project.");
        }
        internal static string Fingerprint(string path)
        { string value = ""; foreach (string suffix in new[] { "", ".tmp", ".bak" }) { string file = path + suffix; using (SHA256 sha = SHA256.Create())
                value += File.Exists(file) ? Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(file))) + File.GetLastWriteTimeUtc(file).Ticks : "ABSENT"; } return value; }
        internal static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    }
}
#endif
