#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UDT3.Core;

namespace UDT3.EditorTools
{
    // Editor authoring only. A fresh, checked object is never saved as an Asset,
    // registered in the live Catalog, or used to reinterpret historical saves.
    public static class C02Phase7CandidateBuilder
    {
        public const string Root = "Tools/CoreC02Phase7_20261006/";
        public const string ManifestPath = Root + "candidate-manifest.json";
        public const string CandidatePath = Root + "c02-phase7-candidate.json";
        public const string LedgerPath = Root + "canon-source-ledger.json";
        public const string AdoptionPath = Root + "adoption1.json";
        public const string SourcePlanPath = Root + "active-presentation-plan.json";
        public const string SourceExcerptPath = Root + "source-excerpts.json";
        public const string BaseAssetPath = "Assets/_UDT3/Data/CoreEvents/C02_Test.asset";
        private const string BaseHash = "aa3c543ec76e3852a2da208bb36f4a3d8cbff9e4624e41b99ef5cefa1439c440";
        private const string PlanHash = "b34950d8bff46fe6bae75b298ff10bbc741ffe58163969f2a27c2110a69dd4be";
        private const string ExcerptHash = "39fdf7b42401a83269eb2e726be61103006b970082ce8193a6745e3c1a59e364";
        private const string LedgerHash = "6f4dbf4f7e25eacfdb6a2bf718f62166cde07db6f3607d745ef4ab0e5653e67a";
        private const string AdoptionHash = "6267963f6270edd43ff510600c6366c0bc4b2531592e64b33449f59162eaefca";
        private const string NewAction = "N_C02_C_CLASSIFY";

        [Serializable] public sealed class Manifest
        {
            public string scope, candidatePath, candidateSha256, baseAssetPath, baseAssetSha256;
            public string ledgerPath, ledgerSha256, adoption1Path, adoption1Sha256;
            public string sourcePlanPath, sourcePlanSha256, sourceExcerptPath, sourceExcerptSha256;
            public RegistryInputHash[] sources;
            public bool liveImportAccepted;
            public string[] blockingGaps;
            public Counts candidateCounts;
            public int expectedRoutes, expectedResults;
        }
        [Serializable] public sealed class Counts
        {
            public int nodes, responsibilityChoiceSets, styleChoiceSets, statGates, resultOperations;
            public int completionPayloads, dialoguePresentationBlocks, dialoguePresentationVariants;
            public int dialoguePresentationLines, presentationTexts;
        }
        // JsonUtility assigns these read-only evidence DTO fields.
#pragma warning disable 0649
        [Serializable] private sealed class Adoption
        { public string status; public int exactIdCount; public AdoptedEntry[] entries; public ApprovalRecord approvalRecord; }
        [Serializable] private sealed class ApprovalRecord { public string ownerReplyExact; }
        [Serializable] private sealed class AdoptedEntry
        { public string id, kind, status; public AdoptedPayload payload; public bool liveImportAccepted; }
        [Serializable] private sealed class AdoptedPayload
        { public string eventId, branchId, nodeType, nextNodeId, dialogueBlockId; public string[] incomingChoiceIds, resultOperationIds, sceneCueIds; }
        [Serializable] private sealed class Ledger { public Entry[] entries; }
        [Serializable] private sealed class Entry { public string id, kind, status; }
        [Serializable] private sealed class SourcePlan { public PlanGroup[] presentationGroups; public UiText[] uiTexts; }
        [Serializable] private sealed class PlanGroup
        { public string targetExistingNodeId, pendingOwnerNodeCandidate; public PlanCondition condition; public PlanLine[] lines; }
        [Serializable] private sealed class PlanCondition
        { public string chosenChoiceId, responsibilityBranch; }
        [Serializable] private sealed class PlanLine { public string speakerId, speakerLabel, text, displayRole; }
        [Serializable] private sealed class UiText { public string existingChoiceId, existingGateId, destinationNodeId, text; }
#pragma warning restore 0649

        public static CoreEventDefinition BuildInMemory()
        {
            Manifest manifest = ReadManifest();
            VerifyManifest(manifest);
            CoreEventDefinition candidate = ScriptableObject.CreateInstance<CoreEventDefinition>();
            candidate.name = "C02_Phase7_Candidate";
            candidate.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(CandidatePath), candidate);
                VerifyCandidate(candidate, manifest);
                return candidate;
            }
            catch { UnityEngine.Object.DestroyImmediate(candidate); throw; }
        }

        public static Manifest ReadManifest()
        {
            Require(File.Exists(ManifestPath), "Candidate manifest is missing.");
            Manifest value = JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
            Require(value != null, "Invalid candidate manifest.");
            return value;
        }

        // Mutation fixtures may submit metadata in memory without overwriting any
        // original evidence, packet, protected Asset, or saved game.
        public static void VerifyManifest(Manifest value)
        {
            Require(value != null && value.scope == "LATEST_C02_CANDIDATE", "Unexpected candidate scope.");
            Require(value.candidatePath == CandidatePath && value.baseAssetPath == BaseAssetPath,
                "Candidate or protected baseline path changed.");
            Require(!value.liveImportAccepted, "Candidate preparation cannot accept the live Catalog.");
            Require(value.expectedRoutes == 12 && value.expectedResults == 6, "Standard C02 route scope changed.");
            Require(value.baseAssetSha256 == BaseHash, "Protected baseline fingerprint differs.");
            Require(value.ledgerPath == LedgerPath && value.ledgerSha256 == LedgerHash &&
                value.adoption1Path == AdoptionPath && value.adoption1Sha256 == AdoptionHash,
                "Current typed approval or exact1 adoption fingerprint changed.");
            Require(value.sourcePlanPath == SourcePlanPath && value.sourcePlanSha256 == PlanHash &&
                value.sourceExcerptPath == SourceExcerptPath && value.sourceExcerptSha256 == ExcerptHash,
                "Independently reviewed manuscript snapshot differs.");
            VerifyFile(CandidatePath, value.candidateSha256);
            VerifyFile(BaseAssetPath, BaseHash);
            Require(value.sources != null && value.sources.Length > 0, "Required source evidence is missing.");
            var seen = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (RegistryInputHash source in value.sources)
            {
                Require(source != null && !seen.ContainsKey(source.path ?? ""), "Null or duplicate source evidence.");
                VerifyFile(source.path, source.sha256);
                seen.Add(source.path, source.sha256);
            }
            RequireSource(seen, LedgerPath, LedgerHash);
            RequireSource(seen, AdoptionPath, AdoptionHash);
            RequireSource(seen, SourcePlanPath, PlanHash);
            RequireSource(seen, SourceExcerptPath, ExcerptHash);
            RequireSource(seen, "Tools/CoreCanonStaging_20261006/exact-wiring-review.json",
                "7aab702a2d793ef8eb529a0200fe0646e0f3e5e8302a22ecfe6b625d9ae708ed");
            RequireSource(seen, Root + "build-candidate.py", null);
            RequireSource(seen, "Assets/_UDT3/Scripts/Editor/C02Phase7CandidateBuilder.cs", null);
            RequireSource(seen, "C:/Users/미디어사역자/Downloads/UDT3_Full_Production_Canon_Phase7_v1_0_OWNER_LOCKED_20261005.pdf",
                "19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627");
            RequireSource(seen, "C:/Users/미디어사역자/Downloads/UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt",
                "5f6d1544c0407cb230638507b1ce790f5d23f75e427dfec9a55102232a77b7d8");
            Counts counts = value.candidateCounts;
            Require(counts != null && counts.nodes == 41 && counts.responsibilityChoiceSets == 1 &&
                counts.styleChoiceSets == 4 && counts.statGates == 2 && counts.resultOperations == 13 &&
                counts.completionPayloads == 6 && counts.dialoguePresentationBlocks == 33 &&
                counts.dialoguePresentationVariants == 39 && counts.dialoguePresentationLines == 208 &&
                counts.presentationTexts == 16, "Candidate counts are not the checked C02 scope.");
            Adoption adoption = JsonUtility.FromJson<Adoption>(File.ReadAllText(AdoptionPath));
            Require(adoption != null && adoption.status == "OwnerApprovedCurrent" && adoption.exactIdCount == 1 &&
                adoption.entries != null && adoption.entries.Length == 1, "Expected one exact Owner-adopted Node.");
            AdoptedEntry entry = adoption.entries[0];
            Require(entry != null && entry.id == NewAction && entry.kind == "Node" &&
                entry.status == "OwnerApprovedCurrent" && !entry.liveImportAccepted,
                "Unapproved additional Node or live import claim.");
            Require(adoption.approvalRecord != null &&
                adoption.approvalRecord.ownerReplyExact == "좋아 걔속해서 진행하자", "Owner reply evidence differs.");
            AdoptedPayload payload = entry.payload;
            Require(payload != null && payload.eventId == "EV_CORE_C02" && payload.branchId == "C" &&
                payload.nodeType == "SCENE" && payload.nextNodeId == "N_C02_C_RESULT" &&
                string.IsNullOrEmpty(payload.dialogueBlockId) && payload.incomingChoiceIds != null &&
                payload.incomingChoiceIds.Length == 2 && payload.incomingChoiceIds[0] == "CHO_C02_C_STYLE_E" &&
                payload.incomingChoiceIds[1] == "CHO_C02_C_STYLE_I" && payload.resultOperationIds != null &&
                payload.resultOperationIds.Length == 0 && payload.sceneCueIds != null && payload.sceneCueIds.Length == 0,
                "Adopted shared performing Node meaning changed.");
        }

        private static void VerifyCandidate(CoreEventDefinition value, Manifest manifest)
        {
            Require(value.EventId.Value == "EV_CORE_C02" && value.CoreOrder == 2 &&
                value.DisplayName == "내 이름을 걸고" && value.ContentSchemaVersion == 2 && value.ContentVersion == 2 &&
                value.LocationId.Value == "LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03" &&
                value.OpeningNodeId.Value == "N_C02_OPEN_00", "Candidate identity/content metadata differs.");
            Require(value.Nodes.Count == 41 && value.ResponsibilityChoiceSets.Count == 1 &&
                value.StyleChoiceSets.Count == 4 && value.StatGates.Count == 2 && value.ResultOperations.Count == 13 &&
                value.CompletionPayloads.Count == 6 && value.DialoguePresentationBlocks.Count == 33 &&
                value.PresentationTexts.Count == 16, "Loaded packet graph scope differs.");
            var ledger = JsonUtility.FromJson<Ledger>(File.ReadAllText(LedgerPath));
            Require(ledger != null && ledger.entries != null, "Missing typed approval ledger.");
            var typed = new HashSet<string>(StringComparer.Ordinal);
            foreach (Entry e in ledger.entries)
                if (e != null && e.status == "ApprovedExisting") typed.Add(e.kind + ":" + e.id);
            var nodes = new HashSet<string>(StringComparer.Ordinal);
            foreach (CoreNode node in value.Nodes)
            {
                Require(node != null && nodes.Add(node.NodeId.Value), "Duplicate/null graph Node.");
                Require(typed.Contains("Node:" + node.NodeId.Value), "Unapproved exact Node.");
                Require(string.IsNullOrEmpty(node.SceneLocationId.Value) && string.IsNullOrEmpty(node.DialogueBlockId.Value),
                    "Candidate must use approved event Location and SourceNode dialogue fallback.");
                bool gateNode = node.NodeType.Value == "STAT_GATE_BASIC" || node.NodeType.Value == "STAT_GATE_DEEP";
                if (gateNode)
                {
                    string expectedGate = node.NodeType.Value == "STAT_GATE_BASIC" ? "GATE_C02_A_CRAFT_BASIC" : "GATE_C02_A_CRAFT_DEEP";
                    string expectedNode = node.NodeType.Value == "STAT_GATE_BASIC" ? "N_C02_A_CRAFT16_GATE" : "N_C02_A_CRAFT28_GATE";
                    Require(node.NodeId.Value == expectedNode && string.IsNullOrEmpty(node.ChoiceSetId.Value) &&
                        node.ConditionRoutes.Count == 1 && node.ConditionRoutes[0].Value == expectedGate,
                        "Stat Gate must reference its exact approved conditionRoutes1 and no ChoiceSet.");
                }
                else Require(node.ConditionRoutes.Count == 0, "Non-Stat Node cannot own a Stat condition route.");
            }
            foreach (string old in new[] { "N_C02_RECONVERGE_90", "N_C02_B_EXECUTE_E", "N_C02_B_EXECUTE_I", "N_C02_C_EXECUTE_J", "N_C02_C_EXECUTE_P" })
                Require(!nodes.Contains(old), "Historical Method Node must not be reinterpreted.");
            CoreNode action = value.FindNode(NewAction);
            Require(action != null && action.NodeType.Value == "SCENE" && action.NextNodeId.Value == "N_C02_C_RESULT" &&
                action.ResultOperationIds.Count == 0 && action.SceneCueIds.Count == 0,
                "Owner-adopted C performing boundary differs.");
            string[] jobs = { "JOB_ARTISAN", "JOB_LEADER", "JOB_TRADER", "JOB_MESSENGER" };
            string[] axes = { "AXIS_JP", "AXIS_TF", "AXIS_EI", "AXIS_JP" };
            string[] pair = { "JP", "TF", "EI", "JP" };
            ResponsibilityChoiceSet resp = value.ResponsibilityChoiceSets[0];
            Require(resp.ChoiceSetId.Value == "SET_C02_RESP" && resp.Options.Count == 4, "Four approved responsibilities required.");
            for (int i = 0; i < 4; i++)
            {
                string branch = ((char)('A' + i)).ToString();
                ResponsibilityChoiceOption option = resp.Options[i];
                Require(option.BranchId == branch && option.ChoiceId.Value == "CHO_C02_RESP_" + branch &&
                    option.JobId.Value == jobs[i] && option.NextNodeId.Value == "N_C02_" + branch + "_ENTER",
                    "Responsibility/Job source identity differs.");
                StyleChoiceSet set = value.FindStyleChoiceSet("SET_C02_" + branch + "_STYLE_" + pair[i]);
                Require(set != null && set.BranchId == branch && set.Axis.Value == axes[i] && set.Fitness == 3,
                    "Current approved Style Set/Axis/fitness differs.");
                VerifyStyleOption(set.OptionLeft, branch, pair[i][0].ToString());
                VerifyStyleOption(set.OptionRight, branch, pair[i][1].ToString());
                if (branch == "C") Require(set.OptionLeft.NextNodeId.Value == NewAction &&
                    set.OptionRight.NextNodeId.Value == NewAction, "Both E/I choices must enter their own performing checkpoint.");
            }
            foreach (ResultOperationData op in value.ResultOperations)
            {
                Require(typed.Contains("ResultOperation:" + op.OperationId.Value), "Unapproved exact Operation.");
                Require(op.SourceEventId.Value == "EV_CORE_C02" &&
                    (op.Type.Value == "ADD_JOB_SELECTION" || op.Type.Value == "ADD_STYLE_OBSERVATION" || op.Type.Value == "SET_MEMORY_TAG"),
                    "Unsupported Operation or wrong event identity.");
                Require(op.OperationId.Value != "OP_C02_WRITE_EVENT_MEMORY", "Native WRITE must stay provenance-only.");
            }
            CoreNode complete = value.FindNode("N_C02_COMPLETE_99");
            Require(complete != null && complete.NodeType.Value == "COMPLETE" && complete.ResultOperationIds.Count == 1 &&
                complete.ResultOperationIds[0].Value == "OP_C02_SET_NAMED_ZONE_COMPLETED", "Complete Memory setter differs.");
            ResultOperationData memory = value.FindResultOperation("OP_C02_SET_NAMED_ZONE_COMPLETED");
            Require(memory != null && memory.Type.Value == "SET_MEMORY_TAG" && memory.Key.Value == "MEM_C02_NAMED_ZONE_COMPLETED" &&
                memory.Value == "true" && string.IsNullOrEmpty(memory.SourceChoiceId.Value), "Common approved Memory setter payload differs.");
            foreach (CoreCompletionPayloadData payload in value.CompletionPayloads)
            {
                Require(typed.Contains("ResultState:" + payload.ResultStateId.Value) && payload.NotableMemoryTagIds.Count == 1 &&
                    payload.NotableMemoryTagIds[0].Value == "MEM_C02_NAMED_ZONE_COMPLETED" && payload.StoryRevealIds.Count == 0 &&
                    string.IsNullOrEmpty(payload.NpcMemoryOperationId.Value) && string.IsNullOrEmpty(payload.NpcMemoryNpcId.Value) && string.IsNullOrEmpty(payload.NpcMemoryTagId.Value),
                    "Result payload contains unapproved Memory/Reveal/NPC grant.");
                bool stat = payload.ResultStateId.Value == "RES_C02_A_BASIC" || payload.ResultStateId.Value == "RES_C02_A_DEEP";
                Require(payload.StatVariantId.Value == (stat ? payload.ResultStateId.Value : ""), "Existing RES StatVariant contract differs.");
            }
            foreach (StatGateData gate in value.StatGates)
                Require(gate.StatId.Value == "STAT_CRAFT" && gate.DisplayWhenLocked &&
                    ((gate.GateId.Value == "GATE_C02_A_CRAFT_BASIC" && gate.Stage.Value == "BASIC" && gate.RequiredValue == 16 &&
                        gate.EnabledNextNodeId.Value == "N_C02_A_CRAFT16_ACTION" && gate.LockedNextNodeId.Value == "N_C02_A_RESULT_BASE") ||
                     (gate.GateId.Value == "GATE_C02_A_CRAFT_DEEP" && gate.Stage.Value == "DEEP" && gate.RequiredValue == 28 &&
                        gate.EnabledNextNodeId.Value == "N_C02_A_CRAFT28_ACTION" && gate.LockedNextNodeId.Value == "N_C02_A_RESULT_BASIC")),
                    "Only current same-stat Craft16→28 gates are allowed.");
            VerifySourcePresentation(value);
        }

        private static void VerifyStyleOption(StyleChoiceOption value, string branch, string side)
        {
            Require(value != null && value.ChoiceId.Value == "CHO_C02_" + branch + "_STYLE_" + side &&
                value.StyleSide.Value == "STYLE_" + side && string.IsNullOrEmpty(value.DisplayTextKey.Value) && string.IsNullOrEmpty(value.ActionDescriptionKey.Value),
                "Approved exact Style Choice/Side differs.");
        }

        private static void VerifySourcePresentation(CoreEventDefinition candidate)
        {
            SourcePlan plan = JsonUtility.FromJson<SourcePlan>(File.ReadAllText(SourcePlanPath));
            Require(plan != null && plan.presentationGroups != null && plan.presentationGroups.Length == 41 &&
                plan.uiTexts != null && plan.uiTexts.Length == 16, "Invalid reviewed source plan.");
            var variantCursor = new Dictionary<string, int>(StringComparer.Ordinal);
            int lineCount = 0, variantCount = 0;
            foreach (PlanGroup group in plan.presentationGroups)
            {
                string nodeId = string.IsNullOrEmpty(group.targetExistingNodeId) ? group.pendingOwnerNodeCandidate : group.targetExistingNodeId;
                Require(candidate.FindNode(nodeId) != null && group.lines != null, "Source group target differs.");
                if (group.lines.Length == 0) continue;
                DialoguePresentationBlock block = candidate.FindDialoguePresentationBlockForNode(candidate.FindNode(nodeId));
                Require(block != null && block.SourceNodeId.Value == nodeId && string.IsNullOrEmpty(block.DialogueBlockId.Value),
                    "Every source group must use its exact SourceNode fallback.");
                int index = variantCursor.ContainsKey(nodeId) ? variantCursor[nodeId] : 0;
                Require(index < block.Variants.Count, "Missing source variant.");
                DialoguePresentationVariant variant = block.Variants[index];
                variantCursor[nodeId] = index + 1;
                string choice = group.condition == null ? "" : group.condition.chosenChoiceId;
                bool responsibility = group.condition != null && !string.IsNullOrEmpty(group.condition.responsibilityBranch);
                if (responsibility) choice = "CHO_C02_RESP_" + group.condition.responsibilityBranch;
                choice = choice ?? "";
                Require(string.IsNullOrEmpty(variant.VariantId.Value) && variant.ConditionType == (responsibility ? "ACTIVE_RESPONSIBILITY_EQUALS" :
                    choice.Length > 0 ? "ACTIVE_STYLE_CHOICE_EQUALS" : "ALWAYS") && variant.ConditionKey.Value == choice &&
                    variant.Fallback == (choice.Length == 0) && string.IsNullOrEmpty(variant.SecondaryConditionKey.Value) &&
                    string.IsNullOrEmpty(variant.SecondaryConditionType) && variant.Lines.Count == group.lines.Length,
                    "Source-backed condition/line count differs.");
                for (int i = 0; i < group.lines.Length; i++)
                {
                    PlanLine expected = group.lines[i];
                    DialoguePresentationLine actual = variant.Lines[i];
                    Require(actual.Text == expected.text && actual.SpeakerId.Value == expected.speakerId && actual.SpeakerLabel == expected.speakerLabel,
                        "Approved full manuscript text/speaker changed.");
                    lineCount++;
                }
                variantCount++;
            }
            Require(lineCount == 208 && variantCount == 39 && variantCursor.Count == 33,
                "Full source manuscript coverage differs.");
            foreach (DialoguePresentationBlock block in candidate.DialoguePresentationBlocks)
                Require(variantCursor.ContainsKey(block.SourceNodeId.Value) && variantCursor[block.SourceNodeId.Value] == block.Variants.Count,
                    "Unexpected or additional dialogue variant.");
            foreach (UiText expected in plan.uiTexts)
            {
                string id = expected.existingChoiceId;
                if (string.IsNullOrEmpty(id)) id = expected.destinationNodeId.EndsWith("_ACTION", StringComparison.Ordinal) ? expected.existingGateId : expected.destinationNodeId;
                Require(candidate.FindPresentationText(id) == expected.text, "Approved responsibility/Method/Stat text changed.");
            }
            Require(candidate.FindDialoguePresentationBlockForNode(candidate.FindNode("N_C02_VISUAL_SEED_03")) == null &&
                candidate.FindDialoguePresentationBlockForNode(candidate.FindNode("N_C02_COMPLETE_99")) == null,
                "Visual Seed must stay silent; closing must precede completion callback.");
        }

        private static void RequireSource(Dictionary<string, string> seen, string path, string expected)
        { Require(seen.TryGetValue(path, out string actual) && (expected == null || expected == actual), "Required source evidence absent/changed: " + path); }
        private static void VerifyFile(string path, string expected)
        {
            Require(!string.IsNullOrWhiteSpace(path) && File.Exists(path), "Source file missing: " + path);
            Require(expected != null && System.Text.RegularExpressions.Regex.IsMatch(expected, "^[a-f0-9]{64}$"), "Source SHA-256 missing: " + path);
            Require(StableIdRegistryProjectScan.Hash(path) == expected, "Source bytes changed: " + path);
        }
        private static void Require(bool value, string reason)
        { if (!value) throw new InvalidOperationException(reason); }
    }
}
#endif
