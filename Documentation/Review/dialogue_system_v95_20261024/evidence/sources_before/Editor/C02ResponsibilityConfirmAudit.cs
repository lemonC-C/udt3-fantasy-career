#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Batch-only scenario audit. Run in a disposable project copy whose
    /// company/product settings identify the isolated audit save directory.
    /// Never runs against an open production scene or the player's save slot.
    /// </summary>
    public static class C02ResponsibilityConfirmAudit
    {
        private const string Company = "UDT3_AutomatedAudit";
        private const string Product = "C02ResponsibilityConfirm";
        private const string DataRoot = "Assets/_UDT3/Data/CoreEvents/";
        private const string C01 = "EV_CORE_C01";
        private const string C02 = "EV_CORE_C02";
        private static readonly string[] Branches = { "A", "B", "C", "D" };
        private static readonly string[] Jobs =
            { "JOB_ARTISAN", "JOB_GUARDIAN", "JOB_TRADER", "JOB_INVENTOR" };
        private static readonly List<UnityEngine.Object> Owned = new List<UnityEngine.Object>();
        private static string firstError;
        private static int jobOperationLogs;

        // -executeMethod UDT3.EditorTools.C02ResponsibilityConfirmAudit.Execute
        public static void Execute()
        {
            // Check before attaching callbacks, creating objects, or touching files.
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != Company || Application.productName != Product ||
                !string.Equals(Path.GetFileName(persistent), Product, StringComparison.Ordinal) ||
                !string.Equals(Path.GetFileName(Path.GetDirectoryName(persistent)), Company,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "C02-03 audit requires a disposable batch project with companyName=" +
                    Company + " and productName=" + Product + ". No files changed.");
            }

            firstError = null;
            jobOperationLogs = 0;
            Application.logMessageReceived += CaptureLog;
            try
            {
                try
                {
                    AuditBuilderRoundTrip();
                    CoreEventDefinition c01 = CloneAsset<CoreEventDefinition>("C01_Test.asset");
                    CoreEventDefinition c02 = CloneAsset<CoreEventDefinition>("C02_Test.asset");
                    CoreEventCatalog catalog = CloneAsset<CoreEventCatalog>("CoreEventCatalog_Test.asset");
                    Require(catalog.DefaultEventId.Value == C01 && catalog.CoreEvents.Count == 2,
                        "Catalog default/membership changed");
                    BindCatalogClones(catalog, c01, c02);
                    ValidateC02Scope(c02);

                    string completedC01 = AuditC01Routes(c01, catalog);
                    for (int i = 0; i < Branches.Length; i++)
                    {
                        AuditC02Branch(c01, c02, catalog, completedC01, i);
                    }
                    Require(firstError == null, "Unexpected Unity Error/Exception");
                }
                finally
                {
                    for (int i = Owned.Count - 1; i >= 0; i--)
                    {
                        if (Owned[i] != null)
                            UnityEngine.Object.DestroyImmediate(Owned[i]);
                    }
                    Owned.Clear();
                    Require(RunStateFileStore.TryDeleteDebugSave(), "Isolated save cleanup failed");
                }

                Debug.Log("[UDT3] C02-03 RESPONSIBILITY AUDIT PASS | BuilderRoundTrip:PASS | C01Routes:7/7 | C02Branches:4/4" +
                    " | ResponsibilityCheckpoint:ENTER | JobEvidencePerC02:1 | TotalJobEvidence:2" +
                    " | DuplicateReplay:UNCHANGED | ResumeNodeOperations:NO_REPLAY" +
                    " | StyleAnchor:NO_AUTOSAVE | C01Preserved:PASS | C02Style:0" +
                    " | C02Completed:False | DiscoveryWrites:ABSENT | SaveVersion:" + RunState.CurrentSaveVersion + " | Errors:0");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] C02-03 RESPONSIBILITY AUDIT FAIL | " + exception.Message);
                throw;
            }
            finally
            {
                Application.logMessageReceived -= CaptureLog;
            }
        }

        private static void AuditBuilderRoundTrip()
        {
            CoreEventDefinition before = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(DataRoot + "C02_Test.asset");
            Require(before != null, "Authored C02 asset missing");
            string authored = EditorJsonUtility.ToJson(before);
            // Execute's isolation guard has passed. Rebuild only the disposable project's copy.
            C02TestDataBuilder.RebuildC02FoundationData();
            CoreEventDefinition rebuilt = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(DataRoot + "C02_Test.asset");
            Require(rebuilt != null && EditorJsonUtility.ToJson(rebuilt) == authored,
                "C02 authored asset differs from builder regeneration");
        }

        private static void ValidateC02Scope(CoreEventDefinition c02)
        {
            Require(c02.EventId.Value == C02 && c02.Nodes.Count == 14 &&
                c02.ResultOperations.Count == 4 && c02.StyleChoiceSets.Count == 0 &&
                c02.StatGates.Count == 0 && c02.CompletionPayloads.Count == 0 &&
                c02.DialoguePresentationBlocks.Count == 0, "C02-03 scope/anchors changed");
            for (int i = 0; i < Branches.Length; i++)
            {
                string branch = Branches[i];
                string operationId = "OP_C02_" + branch + "_ADD_JOB";
                CoreNode enter = c02.FindNode("N_C02_" + branch + "_ENTER");
                CoreNode style = c02.FindNode("N_C02_" + branch + "_STYLE");
                ResultOperationData operation = c02.FindResultOperation(operationId);
                Require(enter != null && enter.NodeType.Value == CoreNodeTypeIds.Scene &&
                    enter.ResultOperationIds.Count == 1 &&
                    enter.ResultOperationIds[0].Value == operationId &&
                    style != null && enter.NextNodeId.Value == style.NodeId.Value &&
                    style.NodeType.Value == CoreNodeTypeIds.StyleChoice &&
                    style.ResultOperationIds.Count == 0 &&
                    string.IsNullOrWhiteSpace(style.ChoiceSetId.Value) &&
                    string.IsNullOrWhiteSpace(style.NextNodeId.Value), "C02 " + branch + " anchors");
                Require(operation != null && operation.Type.Value == ResultOperationTypeIds.AddJobSelection &&
                    operation.Key.Value == Jobs[i] && operation.Value == "" &&
                    operation.SourceEventId.Value == C02 &&
                    operation.SourceChoiceId.Value == "CHO_C02_RESP_" + branch,
                    "C02 " + branch + " approved operation payload");
            }
            CoreNode seed = c02.FindNode("N_C02_VISUAL_SEED_03");
            Require(seed != null && seed.SceneCueIds.Count == 1 &&
                seed.SceneCueIds[0].Value == "CUE_C02_ERASED_MARK_01" &&
                seed.ResultOperationIds.Count == 0, "Visual seed must remain reference only");
            string data = EditorJsonUtility.ToJson(c02);
            Require(!data.Contains("FLAG_C02_PLAYER_SAW_ERASED_MARK") &&
                !data.Contains("MEM_C02_ERASED_MARK_DISCOVERED"), "Forbidden discovery content");
        }

        private static string AuditC01Routes(CoreEventDefinition c01, CoreEventCatalog catalog)
        {
            string[] branches = { "A", "A", "A", "B", "B", "C", "D" };
            int[] depths = { 0, 1, 2, 0, 1, 0, 0 };
            bool[] left = { true, false, true, true, false, false, false };
            string[] results = { "RES_C01_A_STYLE_ONLY", "RES_C01_A_BASIC", "RES_C01_A_DEEP",
                "RES_C01_B_STYLE_ONLY", "RES_C01_B_BASIC", "RES_C01_C_BASE", "RES_C01_D_BASE" };
            string[] jobs = { "JOB_ARTISAN", "JOB_ARTISAN", "JOB_ARTISAN", "JOB_GUARDIAN",
                "JOB_GUARDIAN", "JOB_TRADER", "JOB_MESSENGER" };
            string[] styles = { "STYLE_J", "STYLE_P", "STYLE_J", "STYLE_S", "STYLE_N", "STYLE_P", "STYLE_F" };
            string completedC01 = null;
            for (int i = 0; i < branches.Length; i++)
            {
                Require(RunStateFileStore.TryDeleteDebugSave(), "Clear isolated C01 fixture");
                CoreEventRunner runner = CreateRunner(c01, catalog);
                Require(runner.TryAutoBoot() && runner.LastBootMode == CoreEventRunner.BootModeNewRun,
                    "C01 fresh boot");
                AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice);
                Require(runner.SelectResponsibilityBranch(branches[i]), "C01 responsibility");
                AdvanceUntil(runner, CoreNodeTypeIds.StyleChoice);
                Require(runner.SelectStyleOption(left[i]), "C01 style");

                for (int step = 0; step < 24 && CurrentNode(runner).NodeType.Value != CoreNodeTypeIds.Complete; step++)
                {
                    CoreNode node = CurrentNode(runner);
                    if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {
                        bool take = node.NodeType.Value == CoreNodeTypeIds.StatGateBasic
                            ? depths[i] >= 1 : depths[i] >= 2;
                        if (take)
                        {
                            Require(node.ConditionRoutes.Count > 0, "C01 gate route missing");
                            StatGateData gate = c01.FindStatGate(node.ConditionRoutes[0].Value);
                            Require(gate != null && runner.RunState.PlayerState.SetStatValueForDebug(
                                gate.StatId.Value, gate.RequiredValue), "C01 gate stat setup");
                            Require(runner.TakeCurrentStatGateOption(), "C01 take gate");
                        }
                        else Require(runner.ContinueCurrentStatGate(), "C01 skip gate");
                    }
                    else Require(runner.AdvanceToNextNode(), "C01 route advance");
                }

                RunState state = runner.RunState;
                EventMemoryRecord memory = state.MemoryState.FindEventMemoryRecord(C01);
                string depth = depths[i] == 2 ? "DEEP" : depths[i] == 1 ? "BASIC" : "NONE";
                Require(state.CurrentNodeId.Value == "N_C01_COMPLETE" && state.EventStates.IsCompleted(C01) &&
                    !state.EventStates.IsCompleted(C02) && state.EventStates.CompletedEventIds.Count == 1 &&
                    state.JobEvidenceState.PrimarySelections.Count == 1 && state.StyleState.Observations.Count == 1 &&
                    state.ActiveCoreEventState.ChosenResponsibilityId.Value == "CHO_C01_RESP_" + branches[i] &&
                    state.ActiveCoreEventState.PrimaryJobId.Value == jobs[i] &&
                    state.ActiveCoreEventState.StyleSide.Value == styles[i] &&
                    state.ActiveCoreEventState.StatDepthReached.Value == depth && memory != null &&
                    memory.ResultStateId.Value == results[i] && memory.StatDepthReached.Value == depth &&
                    memory.ChosenResponsibilityId.Value == "CHO_C01_RESP_" + branches[i] &&
                    memory.PrimaryJobId.Value == jobs[i] && memory.StyleSide.Value == styles[i] &&
                    state.MemoryState.EventMemoryRecords.Count == 1 && state.MemoryState.GlobalTags.Count == 2 &&
                    state.MemoryState.ContainsGlobalTag("MEM_C01_WATERWAY_RESPONSIBILITY") &&
                    state.MemoryState.ContainsGlobalTag("MEM_C01_NAME_RECOGNIZED_LOCAL"),
                    "C01 completion regression: " + results[i]);
                string expected = Json(state);
                CoreEventRunner resumed = CreateRunner(c01, catalog);
                int operationsBefore = jobOperationLogs;
                Require(resumed.TryAutoBoot() && resumed.LastBootMode == CoreEventRunner.BootModeResume &&
                    Json(resumed.RunState) == expected && jobOperationLogs == operationsBefore,
                    "C01 completion disk resume: " + results[i]);
                if (i == 2) completedC01 = expected;
                Debug.Log("[UDT3] C02-03 C01 REGRESSION PASS | " + results[i]);
            }
            Require(!string.IsNullOrWhiteSpace(completedC01), "Completed C01 fixture missing");
            return completedC01;
        }

        private static void AuditC02Branch(CoreEventDefinition c01, CoreEventDefinition c02,
            CoreEventCatalog catalog, string completedC01, int index)
        {
            string branch = Branches[index];
            Require(RunStateJsonSerializer.TryDeserialize(completedC01, out RunState baseline), "Clone C01 fixture");
            CoreEventRunner runner = CreateRunner(c01, catalog);
            Require(runner.TryRestoreRunState(baseline), "Restore completed C01 fixture");
            string preserved = PreservedC01State(baseline);
            Require(runner.TryBeginCoreEvent(C02, out string handoffReason), "C02 handoff: " + handoffReason);
            AdvanceUntil(runner, CoreNodeTypeIds.ResponsibilityChoice);
            Require(CountEvidence(runner.RunState, C02) == 0, "Evidence before responsibility");
            Require(runner.SelectResponsibilityBranch(branch), "C02 responsibility: " + branch);
            string enterId = "N_C02_" + branch + "_ENTER";
            ValidateC02State(runner.RunState, branch, Jobs[index], enterId, preserved);

            string checkpoint = Json(runner.RunState);
            string disk = File.ReadAllText(RunStateFileStore.GetDebugSavePath());
            Require(RunStateFileStore.TryLoad(RunStateFileStore.GetDebugSavePath(),
                out RunState saved, out long bytes) && bytes > 0 && Json(saved) == checkpoint,
                "Responsibility disk checkpoint must contain ENTER plus evidence");
            int operationsBefore = jobOperationLogs;
            runner.DebugReapplyCurrentNodeOperations();
            Require(Json(runner.RunState) == checkpoint && jobOperationLogs == operationsBefore + 1,
                "Repeated entry operation must be observed and leave state unchanged");

            // A different approved operation for the same event is also refused.
            // Use a detached state directly, so an intentional rejection emits no runtime Error.
            Require(RunStateJsonSerializer.TryDeserialize(checkpoint, out RunState negative), "Clone negative fixture");
            ResultOperationData other = c02.FindResultOperation("OP_C02_" + Branches[(index + 1) % 4] + "_ADD_JOB");
            Require(!negative.JobEvidenceState.TryAddPrimarySelection(other.OperationId, other.SourceEventId,
                other.SourceChoiceId, other.Key, out string rejection) &&
                rejection == JobEvidenceState.AddResultEventAlreadyHasPrimaryJob && Json(negative) == checkpoint,
                "Second branch must not add a second primary job to C02");

            Require(runner.AdvanceToNextNode(), "Advance to C02 Style Anchor");
            ValidateC02State(runner.RunState, branch, Jobs[index], "N_C02_" + branch + "_STYLE", preserved);
            Require(File.ReadAllText(RunStateFileStore.GetDebugSavePath()) == disk,
                "Style Anchor must not overwrite responsibility checkpoint");

            CoreEventRunner resumed = CreateRunner(c01, catalog);
            operationsBefore = jobOperationLogs;
            Require(resumed.TryAutoBoot() && resumed.LastBootMode == CoreEventRunner.BootModeResume &&
                resumed.CoreEvent.EventId.Value == C02 && Json(resumed.RunState) == checkpoint &&
                jobOperationLogs == operationsBefore, "Catalog resume must restore ENTER without replay");
            ValidateC02State(resumed.RunState, branch, Jobs[index], enterId, preserved);
            Require(resumed.AdvanceToNextNode(), "Advance resumed branch to Style Anchor");
            ValidateC02State(resumed.RunState, branch, Jobs[index], "N_C02_" + branch + "_STYLE", preserved);
            Debug.Log("[UDT3] C02-03 BRANCH PASS | Branch:" + branch + " | Job:" + Jobs[index] +
                " | C02Evidence:1 | TotalEvidence:2 | Checkpoint:ENTER | Resume:NO_REPLAY | StyleAnchor:STOP");
        }

        private static void ValidateC02State(RunState state, string branch, string job, string node, string preserved)
        {
            ActiveCoreEventState active = state.ActiveCoreEventState;
            Require(state.SaveVersion == RunState.CurrentSaveVersion && state.CurrentEventId.Value == C02 && state.CurrentNodeId.Value == node &&
                active.EventId.Value == C02 && active.ChosenResponsibilityId.Value == "CHO_C02_RESP_" + branch &&
                active.PrimaryJobId.Value == job && string.IsNullOrEmpty(active.ChosenStyleChoiceId.Value) &&
                string.IsNullOrEmpty(active.StyleAxis.Value) && string.IsNullOrEmpty(active.StyleSide.Value) &&
                active.StatDepthReached.Value == "NONE" && string.IsNullOrEmpty(active.StatIdUsed.Value) &&
                string.IsNullOrEmpty(active.ResultNodeId.Value) && state.EventStates.IsCompleted(C01) &&
                !state.EventStates.IsCompleted(C02) && state.JobEvidenceState.PrimarySelections.Count == 2 &&
                CountEvidence(state, C01) == 1 && CountEvidence(state, C02) == 1 &&
                state.StyleState.Observations.Count == 1 && PreservedC01State(state) == preserved,
                "C02 state/preserved C01 mismatch at " + node);
            foreach (JobSelectionEvidenceRecord evidence in state.JobEvidenceState.PrimarySelections)
            {
                if (evidence.EventId.Value == C02)
                    Require(evidence.OperationId.Value == "OP_C02_" + branch + "_ADD_JOB" &&
                        evidence.ResponsibilityChoiceId.Value == "CHO_C02_RESP_" + branch && evidence.JobId.Value == job,
                        "C02 evidence provenance mismatch");
            }
            string json = Json(state);
            Require(!json.Contains("FLAG_C02_PLAYER_SAW_ERASED_MARK") &&
                !json.Contains("MEM_C02_ERASED_MARK_DISCOVERED"), "Visual seed wrote discovery state");
        }

        private static string PreservedC01State(RunState state)
        {
            string evidence = "";
            foreach (JobSelectionEvidenceRecord item in state.JobEvidenceState.PrimarySelections)
                if (item.EventId.Value == C01) evidence += JsonUtility.ToJson(item);
            return JsonUtility.ToJson(state.PlayerState) + JsonUtility.ToJson(state.MemoryState) +
                JsonUtility.ToJson(state.RelationStates) + JsonUtility.ToJson(state.EventStates) +
                JsonUtility.ToJson(state.StyleState) + evidence;
        }

        private static int CountEvidence(RunState state, string eventId)
        {
            int count = 0;
            foreach (JobSelectionEvidenceRecord item in state.JobEvidenceState.PrimarySelections)
                if (item.EventId.Value == eventId) count++;
            return count;
        }

        private static void AdvanceUntil(CoreEventRunner runner, string nodeType)
        {
            for (int i = 0; i < 12 && CurrentNode(runner).NodeType.Value != nodeType; i++)
                Require(runner.AdvanceToNextNode(), "Advance to " + nodeType);
            Require(CurrentNode(runner).NodeType.Value == nodeType, "Node traversal limit: " + nodeType);
        }

        private static CoreNode CurrentNode(CoreEventRunner runner)
        {
            CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
            Require(node != null, "Current node missing");
            return node;
        }

        private static CoreEventRunner CreateRunner(CoreEventDefinition definition, CoreEventCatalog catalog)
        {
            GameObject owner = new GameObject("C02-03 isolated audit runner");
            owner.SetActive(false);
            owner.hideFlags = HideFlags.HideAndDontSave;
            Owned.Add(owner);
            CoreEventRunner runner = owner.AddComponent<CoreEventRunner>();
            SerializedObject serialized = new SerializedObject(runner);
            serialized.FindProperty("coreEvent").objectReferenceValue = definition;
            serialized.FindProperty("eventCatalog").objectReferenceValue = catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return runner;
        }

        private static T CloneAsset<T>(string filename) where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(DataRoot + filename);
            Require(asset != null, "Required asset missing: " + filename);
            T clone = UnityEngine.Object.Instantiate(asset);
            clone.hideFlags = HideFlags.HideAndDontSave;
            Owned.Add(clone);
            return clone;
        }

        private static void BindCatalogClones(CoreEventCatalog catalog, CoreEventDefinition c01, CoreEventDefinition c02)
        {
            Require(catalog.FindEvent(C01) != null && catalog.FindEvent(C02) != null, "Catalog C01/C02 missing");
            SerializedObject serialized = new SerializedObject(catalog);
            SerializedProperty events = serialized.FindProperty("coreEvents");
            for (int i = 0; i < events.arraySize; i++)
            {
                SerializedProperty slot = events.GetArrayElementAtIndex(i);
                CoreEventDefinition source = slot.objectReferenceValue as CoreEventDefinition;
                slot.objectReferenceValue = source.EventId.Value == C01 ? c01 : c02;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string Json(RunState state)
        {
            Require(RunStateJsonSerializer.TrySerialize(state, out string json), "Serialize scenario snapshot");
            return json;
        }

        private static void CaptureLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                firstError = firstError ?? condition;
            if (condition.StartsWith("[UDT3] JobEvidence Added", StringComparison.Ordinal) ||
                condition.StartsWith("[UDT3] JobEvidence Duplicate Skipped", StringComparison.Ordinal))
                jobOperationLogs++;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition || firstError != null)
                throw new InvalidOperationException(message + (firstError == null ? "" : " | Error: " + firstError));
        }
    }
}
#endif
