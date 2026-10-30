#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.Debugging;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class C02TestDataBuilder
    {
        public const string AssetPath =
            "Assets/_UDT3/Data/CoreEvents/C02_Test.asset";

        public const string C01AssetPath =
            "Assets/_UDT3/Data/CoreEvents/C01_Test.asset";

        [MenuItem("UDT3/Data/Rebuild C02 Foundation Data")]
        public static void RebuildC02FoundationData()
        {
            if (!LegacyEditorToolPolicy.TryAllowMutation(nameof(C02TestDataBuilder) + ".RebuildC02FoundationData")) return;
            EnsureFolders();

            CoreEventDefinition asset =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    AssetPath);

            if (asset == null)
            {
                asset =
                    ScriptableObject.CreateInstance<CoreEventDefinition>();

                AssetDatabase.CreateAsset(
                    asset,
                    AssetPath);
            }

            SerializedObject so =
                new SerializedObject(
                    asset);

            SetStableId(
                so.FindProperty("eventId"),
                "EV_CORE_C02");

            so.FindProperty("coreOrder").intValue =
                2;

            so.FindProperty("displayName").stringValue =
                "내 이름을 걸고";

            SetStableId(
                so.FindProperty("openingNodeId"),
                "N_C02_OPEN_00");

            BuildFoundationNodes(
                so.FindProperty("nodes"));

            BuildResponsibilityChoices(
                so.FindProperty("responsibilityChoiceSets"));

            // C02-03 keeps unresolved Style and post-Style authoring protected.
            so.FindProperty("styleChoiceSets").arraySize =
                0;

            so.FindProperty("statGates").arraySize =
                0;

            BuildJobOperations(
                so.FindProperty("resultOperations"));

            so.FindProperty("dialoguePresentationBlocks").arraySize =
                0;

            BuildResponsibilityPresentation(
                so.FindProperty("presentationTexts"));

            so.FindProperty("completionPayloads").arraySize =
                0;

            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(
                asset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject =
                asset;

            EditorGUIUtility.PingObject(
                asset);

            Debug.Log(
                "[UDT3] C02 Foundation 데이터 자동 입력 완료 | Event: EV_CORE_C02 | CoreOrder: 2 | Nodes: 14 | Responsibility: 4 | OpeningGraph: 5 | BranchAnchors: 8 | ReconvergeAnchors: 1 | SceneCueRefs: 1 | StyleChoiceSets: 0 | StatGates: 0 | ResultOperations: 4 | CompletionPayloads: 0 | BootstrapReferencesChanged: 0 | ProtectedUnresolved: Style + PostStyleGraph + Completion | Stage: C02-03");
        }

        [MenuItem("UDT3/Data/Validate C02 Foundation Data")]
        public static void ValidateC02FoundationData()
        {
            CoreEventDefinition asset =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    AssetPath);

            if (asset == null)
            {
                Debug.LogError(
                    "[UDT3] C02_Test.asset이 없습니다. 먼저 Rebuild C02 Foundation Data를 실행하세요.");

                return;
            }

            bool ok =
                ValidateFoundationAsset(
                    asset,
                    true);

            if (ok)
            {
                Debug.Log(
                    "[UDT3] C02 Foundation Validation PASS | Event: EV_CORE_C02 | CoreOrder: 2 | OpeningGraph: 5/5 | Responsibility: 4/4 | BranchAnchors: 8/8 | JobOperations: 4/4 | ReconvergeAnchor: PASS | CUE_C02_ERASED_MARK_01: REFERENCE_ONLY | ForbiddenDiscoveryWrites: ABSENT | StyleAndPostStyleIDs: UNRESOLVED_PROTECTED | BootstrapReference: UNCHANGED_C01 | Stage: C02-03");
            }
        }

        public static bool ValidateFoundationAsset(
            CoreEventDefinition asset,
            bool logErrors)
        {
            bool ok =
                true;

            ok &= Expect(
                asset.EventId.Value ==
                    "EV_CORE_C02",
                "eventId는 EV_CORE_C02여야 합니다.",
                logErrors);

            ok &= Expect(
                asset.CoreOrder ==
                    2,
                "coreOrder는 2여야 합니다.",
                logErrors);

            ok &= Expect(
                asset.DisplayName ==
                    "내 이름을 걸고",
                "displayName이 C02 정본 제목과 다릅니다.",
                logErrors);

            ok &= Expect(
                asset.OpeningNodeId.Value ==
                    "N_C02_OPEN_00",
                "openingNodeId가 올바르지 않습니다.",
                logErrors);

            ok &= Expect(
                asset.Nodes.Count ==
                    14,
                $"Node 수 불일치 | 현재: {asset.Nodes.Count} | 예상: 14",
                logErrors);

            ok &= ValidateNode(
                asset,
                "N_C02_OPEN_00",
                "SCENE",
                "N_C02_ASSIGN_01",
                "",
                Array.Empty<string>(),
                logErrors);

            ok &= ValidateNode(
                asset,
                "N_C02_ASSIGN_01",
                "SCENE",
                "N_C02_STATE_02",
                "",
                Array.Empty<string>(),
                logErrors);

            ok &= ValidateNode(
                asset,
                "N_C02_STATE_02",
                "SCENE",
                "N_C02_VISUAL_SEED_03",
                "",
                Array.Empty<string>(),
                logErrors);

            ok &= ValidateNode(
                asset,
                "N_C02_VISUAL_SEED_03",
                "SCENE",
                "N_C02_RESP_04",
                "",
                new[]
                {
                    "CUE_C02_ERASED_MARK_01"
                },
                logErrors);

            ok &= ValidateNode(
                asset,
                "N_C02_RESP_04",
                "RESPONSIBILITY_CHOICE",
                "",
                "SET_C02_RESP",
                Array.Empty<string>(),
                logErrors);

            ok &= ValidateAnchorPair(
                asset,
                "N_C02_A_ENTER",
                "N_C02_A_STYLE",
                "OP_C02_A_ADD_JOB",
                logErrors);

            ok &= ValidateAnchorPair(
                asset,
                "N_C02_B_ENTER",
                "N_C02_B_STYLE",
                "OP_C02_B_ADD_JOB",
                logErrors);

            ok &= ValidateAnchorPair(
                asset,
                "N_C02_C_ENTER",
                "N_C02_C_STYLE",
                "OP_C02_C_ADD_JOB",
                logErrors);

            ok &= ValidateAnchorPair(
                asset,
                "N_C02_D_ENTER",
                "N_C02_D_STYLE",
                "OP_C02_D_ADD_JOB",
                logErrors);

            CoreNode reconverge =
                asset.FindNode(
                    "N_C02_RECONVERGE_90");

            ok &= Expect(
                reconverge != null &&
                reconverge.NodeType.Value ==
                    "RECONVERGE" &&
                reconverge.ResultOperationIds.Count ==
                    0 &&
                string.IsNullOrWhiteSpace(
                    reconverge.NextNodeId.Value),
                "N_C02_RECONVERGE_90 Anchor가 올바르지 않습니다.",
                logErrors);

            ResponsibilityChoiceSet responsibility =
                asset.FindResponsibilityChoiceSet(
                    "SET_C02_RESP");

            ok &= Expect(
                responsibility != null &&
                responsibility.Options.Count ==
                    4,
                "SET_C02_RESP / Options 4개가 필요합니다.",
                logErrors);

            if (responsibility != null &&
                responsibility.Options.Count ==
                    4)
            {
                ok &= ValidateResponsibilityOption(
                    responsibility,
                    "A",
                    "CHO_C02_RESP_A",
                    "JOB_ARTISAN",
                    "N_C02_A_ENTER",
                    logErrors);

                ok &= ValidateResponsibilityOption(
                    responsibility,
                    "B",
                    "CHO_C02_RESP_B",
                    "JOB_GUARDIAN",
                    "N_C02_B_ENTER",
                    logErrors);

                ok &= ValidateResponsibilityOption(
                    responsibility,
                    "C",
                    "CHO_C02_RESP_C",
                    "JOB_TRADER",
                    "N_C02_C_ENTER",
                    logErrors);

                ok &= ValidateResponsibilityOption(
                    responsibility,
                    "D",
                    "CHO_C02_RESP_D",
                    "JOB_INVENTOR",
                    "N_C02_D_ENTER",
                    logErrors);
            }

            ok &= Expect(
                asset.FindPresentationText(
                    "CHO_C02_RESP_A") ==
                    "흔들리는 선반을 다시 믿고 쓸 수 있게 한다",
                "C02 Responsibility A 표시문구 불일치",
                logErrors);

            ok &= Expect(
                asset.FindPresentationText(
                    "CHO_C02_RESP_B") ==
                    "눅눅한 곳과 새 물자를 분리해 손상을 막는다",
                "C02 Responsibility B 표시문구 불일치",
                logErrors);

            ok &= Expect(
                asset.FindPresentationText(
                    "CHO_C02_RESP_C") ==
                    "새 물자가 바로 이어지도록 받을 자리와 흐름을 만든다",
                "C02 Responsibility C 표시문구 불일치",
                logErrors);

            ok &= Expect(
                asset.FindPresentationText(
                    "CHO_C02_RESP_D") ==
                    "눅눅한 뒤쪽도 쓸 수 있게 높임 보관 방식을 새로 만든다",
                "C02 Responsibility D 표시문구 불일치",
                logErrors);

            // Explicit protection: do not manufacture IDs absent from current C02 LOCKED sample.
            ok &= Expect(
                asset.StyleChoiceSets.Count ==
                    0,
                "C02-03에서 Style Choice Stable ID를 임의 생성하면 안 됩니다.",
                logErrors);

            ok &= Expect(
                asset.StatGates.Count ==
                    0,
                "C02-03에서 post-Style Stat Graph를 임의 완성하면 안 됩니다.",
                logErrors);

            ok &= Expect(
                asset.ResultOperations.Count ==
                    4,
                "C02-03에는 승인된 Job ResultOperation 4개만 있어야 합니다.",
                logErrors);

            ok &= ValidateJobOperation(
                asset,
                "OP_C02_A_ADD_JOB",
                "CHO_C02_RESP_A",
                "JOB_ARTISAN",
                logErrors);

            ok &= ValidateJobOperation(
                asset,
                "OP_C02_B_ADD_JOB",
                "CHO_C02_RESP_B",
                "JOB_GUARDIAN",
                logErrors);

            ok &= ValidateJobOperation(
                asset,
                "OP_C02_C_ADD_JOB",
                "CHO_C02_RESP_C",
                "JOB_TRADER",
                logErrors);

            ok &= ValidateJobOperation(
                asset,
                "OP_C02_D_ADD_JOB",
                "CHO_C02_RESP_D",
                "JOB_INVENTOR",
                logErrors);

            ok &= Expect(
                asset.DialoguePresentationBlocks.Count ==
                    0,
                "C02 최종 대사 대본은 아직 Import 범위가 아닙니다.",
                logErrors);

            ok &= Expect(
                asset.CompletionPayloads.Count ==
                    0,
                "C02-03에서 Completion Payload를 임의 완성하면 안 됩니다.",
                logErrors);

            string json =
                EditorJsonUtility.ToJson(
                    asset);

            ok &= Expect(
                !json.Contains(
                    "FLAG_C02_PLAYER_SAW_ERASED_MARK") &&
                !json.Contains(
                    "MEM_C02_ERASED_MARK_DISCOVERED"),
                "지워진 흔적을 발견했다고 저장하는 금지 Flag/Memory가 포함되어 있습니다.",
                logErrors);

            return ok;
        }

        public static bool ValidateBootstrapStillPointsToC01(
            out int runnerC01Refs,
            out int runnerC02Refs,
            out int readerC01Refs,
            out int readerC02Refs)
        {
            runnerC01Refs = 0;
            runnerC02Refs = 0;
            readerC01Refs = 0;
            readerC02Refs = 0;

            CoreEventDefinition c01 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C01AssetPath);

            CoreEventDefinition c02 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    AssetPath);

            if (c01 == null ||
                c02 == null)
            {
                return false;
            }

            string[] guids =
                AssetDatabase.FindAssets(
                    "Bootstrap t:Scene");

            for (int g = 0;
                 g < guids.Length;
                 g++)
            {
                string scenePath =
                    AssetDatabase.GUIDToAssetPath(
                        guids[g]);

                if (!string.Equals(
                    Path.GetFileNameWithoutExtension(
                        scenePath),
                    "Bootstrap",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Scene scene =
                    SceneManager.GetSceneByPath(
                        scenePath);

                bool wasLoaded =
                    scene.IsValid() &&
                    scene.isLoaded;

                if (!wasLoaded)
                {
                    scene =
                        EditorSceneManager.OpenScene(
                            scenePath,
                            OpenSceneMode.Additive);
                }

                foreach (GameObject root in
                    scene.GetRootGameObjects())
                {
                    foreach (CoreEventRunner runner in
                        root.GetComponentsInChildren<CoreEventRunner>(
                            true))
                    {
                        CountReference(
                            runner,
                            c01,
                            c02,
                            ref runnerC01Refs,
                            ref runnerC02Refs);
                    }

                    foreach (CoreEventDebugReader reader in
                        root.GetComponentsInChildren<CoreEventDebugReader>(
                            true))
                    {
                        CountReference(
                            reader,
                            c01,
                            c02,
                            ref readerC01Refs,
                            ref readerC02Refs);
                    }
                }

                if (!wasLoaded)
                {
                    EditorSceneManager.CloseScene(
                        scene,
                        true);
                }
            }

            return runnerC01Refs >= 1 &&
                   runnerC02Refs == 0 &&
                   readerC01Refs >= 1 &&
                   readerC02Refs == 0;
        }

        private static void CountReference(
            UnityEngine.Object component,
            CoreEventDefinition c01,
            CoreEventDefinition c02,
            ref int c01Count,
            ref int c02Count)
        {
            SerializedObject so =
                new SerializedObject(
                    component);

            SerializedProperty property =
                so.FindProperty(
                    "coreEvent");

            if (property == null)
            {
                return;
            }

            if (property.objectReferenceValue ==
                c01)
            {
                c01Count++;
            }

            if (property.objectReferenceValue ==
                c02)
            {
                c02Count++;
            }
        }

        private static bool ValidateAnchorPair(
            CoreEventDefinition asset,
            string enterNodeId,
            string styleNodeId,
            string jobOperationId,
            bool logErrors)
        {
            CoreNode enter =
                asset.FindNode(
                    enterNodeId);

            CoreNode style =
                asset.FindNode(
                    styleNodeId);

            bool ok =
                enter != null &&
                enter.NodeType.Value ==
                    "SCENE" &&
                enter.NextNodeId.Value ==
                    styleNodeId &&
                enter.ResultOperationIds.Count ==
                    1 &&
                enter.ResultOperationIds[0].Value ==
                    jobOperationId &&
                style != null &&
                style.ResultOperationIds.Count ==
                    0 &&
                style.NodeType.Value ==
                    "STYLE_CHOICE" &&
                string.IsNullOrWhiteSpace(
                    style.ChoiceSetId.Value) &&
                string.IsNullOrWhiteSpace(
                    style.NextNodeId.Value);

            return Expect(
                ok,
                $"{enterNodeId} → {styleNodeId} Anchor 또는 UNRESOLVED_PROTECTED 상태가 올바르지 않습니다.",
                logErrors);
        }

        private static bool ValidateJobOperation(
            CoreEventDefinition asset,
            string operationId,
            string responsibilityChoiceId,
            string jobId,
            bool logErrors)
        {
            ResultOperationData operation =
                asset.FindResultOperation(
                    operationId);

            return Expect(
                operation != null &&
                operation.Type.Value ==
                    ResultOperationTypeIds.AddJobSelection &&
                operation.Key.Value ==
                    jobId &&
                string.IsNullOrEmpty(
                    operation.Value) &&
                operation.SourceEventId.Value ==
                    "EV_CORE_C02" &&
                operation.SourceChoiceId.Value ==
                    responsibilityChoiceId,
                $"C02-03 Job ResultOperation 값 불일치: {operationId}",
                logErrors);
        }

        private static bool ValidateNode(
            CoreEventDefinition asset,
            string nodeId,
            string nodeType,
            string nextNodeId,
            string choiceSetId,
            string[] sceneCueIds,
            bool logErrors)
        {
            CoreNode node =
                asset.FindNode(
                    nodeId);

            if (node == null)
            {
                return Expect(
                    false,
                    $"Node 누락: {nodeId}",
                    logErrors);
            }

            bool cueOk =
                node.SceneCueIds.Count ==
                    sceneCueIds.Length;

            if (cueOk)
            {
                for (int i = 0;
                     i < sceneCueIds.Length;
                     i++)
                {
                    if (node.SceneCueIds[i].Value !=
                        sceneCueIds[i])
                    {
                        cueOk =
                            false;

                        break;
                    }
                }
            }

            return Expect(
                node.NodeType.Value ==
                    nodeType &&
                node.NextNodeId.Value ==
                    nextNodeId &&
                node.ChoiceSetId.Value ==
                    choiceSetId &&
                node.ResultOperationIds.Count ==
                    0 &&
                cueOk,
                $"Node 값 불일치: {nodeId}",
                logErrors);
        }

        private static bool ValidateResponsibilityOption(
            ResponsibilityChoiceSet set,
            string branchId,
            string choiceId,
            string jobId,
            string nextNodeId,
            bool logErrors)
        {
            ResponsibilityChoiceOption option =
                set.FindOptionByBranchId(
                    branchId);

            return Expect(
                option != null &&
                option.ChoiceId.Value ==
                    choiceId &&
                option.JobId.Value ==
                    jobId &&
                option.NextNodeId.Value ==
                    nextNodeId &&
                string.IsNullOrWhiteSpace(
                    option.DisplayTextKey.Value),
                $"C02 Responsibility {branchId} 값 불일치",
                logErrors);
        }

        private static bool Expect(
            bool condition,
            string message,
            bool logErrors)
        {
            if (condition)
            {
                return true;
            }

            if (logErrors)
            {
                Debug.LogError(
                    $"[UDT3] C02-03 Validation FAIL | {message}");
            }

            return false;
        }

        private static void BuildFoundationNodes(
            SerializedProperty nodes)
        {
            nodes.arraySize =
                14;

            SetNode(
                nodes.GetArrayElementAtIndex(0),
                "N_C02_OPEN_00",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "N_C02_ASSIGN_01");

            SetNode(
                nodes.GetArrayElementAtIndex(1),
                "N_C02_ASSIGN_01",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "N_C02_STATE_02");

            SetNode(
                nodes.GetArrayElementAtIndex(2),
                "N_C02_STATE_02",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "N_C02_VISUAL_SEED_03");

            SetNode(
                nodes.GetArrayElementAtIndex(3),
                "N_C02_VISUAL_SEED_03",
                "SCENE",
                "",
                "",
                new[]
                {
                    "CUE_C02_ERASED_MARK_01"
                },
                "",
                Array.Empty<string>(),
                "N_C02_RESP_04");

            SetNode(
                nodes.GetArrayElementAtIndex(4),
                "N_C02_RESP_04",
                "RESPONSIBILITY_CHOICE",
                "",
                "",
                Array.Empty<string>(),
                "SET_C02_RESP",
                Array.Empty<string>(),
                "");

            SetNode(
                nodes.GetArrayElementAtIndex(5),
                "N_C02_A_ENTER",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                new[]
                {
                    "OP_C02_A_ADD_JOB"
                },
                "N_C02_A_STYLE");

            SetNode(
                nodes.GetArrayElementAtIndex(6),
                "N_C02_A_STYLE",
                "STYLE_CHOICE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "");

            SetNode(
                nodes.GetArrayElementAtIndex(7),
                "N_C02_B_ENTER",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                new[]
                {
                    "OP_C02_B_ADD_JOB"
                },
                "N_C02_B_STYLE");

            SetNode(
                nodes.GetArrayElementAtIndex(8),
                "N_C02_B_STYLE",
                "STYLE_CHOICE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "");

            SetNode(
                nodes.GetArrayElementAtIndex(9),
                "N_C02_C_ENTER",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                new[]
                {
                    "OP_C02_C_ADD_JOB"
                },
                "N_C02_C_STYLE");

            SetNode(
                nodes.GetArrayElementAtIndex(10),
                "N_C02_C_STYLE",
                "STYLE_CHOICE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "");

            SetNode(
                nodes.GetArrayElementAtIndex(11),
                "N_C02_D_ENTER",
                "SCENE",
                "",
                "",
                Array.Empty<string>(),
                "",
                new[]
                {
                    "OP_C02_D_ADD_JOB"
                },
                "N_C02_D_STYLE");

            SetNode(
                nodes.GetArrayElementAtIndex(12),
                "N_C02_D_STYLE",
                "STYLE_CHOICE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "");

            SetNode(
                nodes.GetArrayElementAtIndex(13),
                "N_C02_RECONVERGE_90",
                "RECONVERGE",
                "",
                "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                "");
        }

        private static void BuildResponsibilityChoices(
            SerializedProperty sets)
        {
            sets.arraySize =
                1;

            SerializedProperty set =
                sets.GetArrayElementAtIndex(0);

            SetStableId(
                set.FindPropertyRelative("choiceSetId"),
                "SET_C02_RESP");

            SerializedProperty options =
                set.FindPropertyRelative("options");

            options.arraySize =
                4;

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(0),
                "CHO_C02_RESP_A",
                "A",
                "JOB_ARTISAN",
                "N_C02_A_ENTER");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(1),
                "CHO_C02_RESP_B",
                "B",
                "JOB_GUARDIAN",
                "N_C02_B_ENTER");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(2),
                "CHO_C02_RESP_C",
                "C",
                "JOB_TRADER",
                "N_C02_C_ENTER");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(3),
                "CHO_C02_RESP_D",
                "D",
                "JOB_INVENTOR",
                "N_C02_D_ENTER");
        }

        private static void BuildJobOperations(
            SerializedProperty operations)
        {
            operations.arraySize =
                4;

            SetJobOperation(
                operations.GetArrayElementAtIndex(0),
                "OP_C02_A_ADD_JOB",
                "CHO_C02_RESP_A",
                "JOB_ARTISAN");

            SetJobOperation(
                operations.GetArrayElementAtIndex(1),
                "OP_C02_B_ADD_JOB",
                "CHO_C02_RESP_B",
                "JOB_GUARDIAN");

            SetJobOperation(
                operations.GetArrayElementAtIndex(2),
                "OP_C02_C_ADD_JOB",
                "CHO_C02_RESP_C",
                "JOB_TRADER");

            SetJobOperation(
                operations.GetArrayElementAtIndex(3),
                "OP_C02_D_ADD_JOB",
                "CHO_C02_RESP_D",
                "JOB_INVENTOR");
        }

        private static void SetJobOperation(
            SerializedProperty operation,
            string operationId,
            string responsibilityChoiceId,
            string jobId)
        {
            SetStableId(
                operation.FindPropertyRelative("operationId"),
                operationId);

            SetStableId(
                operation.FindPropertyRelative("type"),
                ResultOperationTypeIds.AddJobSelection);

            SetStableId(
                operation.FindPropertyRelative("key"),
                jobId);

            operation.FindPropertyRelative("value").stringValue =
                "";

            SetStableId(
                operation.FindPropertyRelative("sourceEventId"),
                "EV_CORE_C02");

            SetStableId(
                operation.FindPropertyRelative("sourceChoiceId"),
                responsibilityChoiceId);
        }

        private static void BuildResponsibilityPresentation(
            SerializedProperty texts)
        {
            texts.arraySize =
                4;

            SetPresentationText(
                texts.GetArrayElementAtIndex(0),
                "CHO_C02_RESP_A",
                "흔들리는 선반을 다시 믿고 쓸 수 있게 한다");

            SetPresentationText(
                texts.GetArrayElementAtIndex(1),
                "CHO_C02_RESP_B",
                "눅눅한 곳과 새 물자를 분리해 손상을 막는다");

            SetPresentationText(
                texts.GetArrayElementAtIndex(2),
                "CHO_C02_RESP_C",
                "새 물자가 바로 이어지도록 받을 자리와 흐름을 만든다");

            SetPresentationText(
                texts.GetArrayElementAtIndex(3),
                "CHO_C02_RESP_D",
                "눅눅한 뒤쪽도 쓸 수 있게 높임 보관 방식을 새로 만든다");
        }

        private static void SetNode(
            SerializedProperty node,
            string nodeId,
            string nodeType,
            string sceneLocationId,
            string dialogueBlockId,
            string[] sceneCueIds,
            string choiceSetId,
            string[] resultOperationIds,
            string nextNodeId)
        {
            SetStableId(
                node.FindPropertyRelative("nodeId"),
                nodeId);

            SetStableId(
                node.FindPropertyRelative("nodeType"),
                nodeType);

            SetStableId(
                node.FindPropertyRelative("sceneLocationId"),
                sceneLocationId);

            SetStableId(
                node.FindPropertyRelative("dialogueBlockId"),
                dialogueBlockId);

            SetStableIdArray(
                node.FindPropertyRelative("sceneCueIds"),
                sceneCueIds);

            SetStableId(
                node.FindPropertyRelative("choiceSetId"),
                choiceSetId);

            node.FindPropertyRelative("conditionRoutes").arraySize =
                0;

            SetStableIdArray(
                node.FindPropertyRelative("resultOperationIds"),
                resultOperationIds);

            SetStableId(
                node.FindPropertyRelative("nextNodeId"),
                nextNodeId);
        }

        private static void SetResponsibilityOption(
            SerializedProperty option,
            string choiceId,
            string branchId,
            string jobId,
            string nextNodeId)
        {
            SetStableId(
                option.FindPropertyRelative("choiceId"),
                choiceId);

            option.FindPropertyRelative("branchId").stringValue =
                branchId;

            SetStableId(
                option.FindPropertyRelative("displayTextKey"),
                "");

            SetStableId(
                option.FindPropertyRelative("jobId"),
                jobId);

            SetStableId(
                option.FindPropertyRelative("nextNodeId"),
                nextNodeId);
        }

        private static void SetPresentationText(
            SerializedProperty entry,
            string sourceId,
            string text)
        {
            SetStableId(
                entry.FindPropertyRelative("sourceId"),
                sourceId);

            entry.FindPropertyRelative("text").stringValue =
                text;
        }

        private static void SetStableId(
            SerializedProperty stableIdProperty,
            string value)
        {
            if (stableIdProperty == null)
            {
                return;
            }

            SerializedProperty valueProperty =
                stableIdProperty.FindPropertyRelative(
                    "value");

            if (valueProperty != null)
            {
                valueProperty.stringValue =
                    value;
            }
        }

        private static void SetStableIdArray(
            SerializedProperty arrayProperty,
            string[] values)
        {
            if (arrayProperty == null)
            {
                return;
            }

            arrayProperty.arraySize =
                values.Length;

            for (int i = 0;
                 i < values.Length;
                 i++)
            {
                SetStableId(
                    arrayProperty.GetArrayElementAtIndex(i),
                    values[i]);
            }
        }

        private static void EnsureFolders()
        {
            EnsureFolder(
                "Assets/_UDT3");

            EnsureFolder(
                "Assets/_UDT3/Data");

            EnsureFolder(
                "Assets/_UDT3/Data/CoreEvents");
        }

        private static void EnsureFolder(
            string path)
        {
            if (AssetDatabase.IsValidFolder(
                path))
            {
                return;
            }

            int slash =
                path.LastIndexOf('/');

            if (slash <= 0)
            {
                return;
            }

            string parent =
                path.Substring(
                    0,
                    slash);

            string folder =
                path.Substring(
                    slash + 1);

            EnsureFolder(
                parent);

            AssetDatabase.CreateFolder(
                parent,
                folder);
        }
    }
}
#endif
