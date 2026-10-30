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
    public static class C01TestDataBuilder
    {
        private const string AssetPath =
            "Assets/_UDT3/Data/CoreEvents/C01_Test.asset";

        [MenuItem("UDT3/Data/Rebuild C01 Test Data")]
        public static void RebuildC01TestData()
        {
            if (!LegacyEditorToolPolicy.TryAllowMutation(nameof(C01TestDataBuilder) + ".RebuildC01TestData")) return;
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
                "EV_CORE_C01");

            so.FindProperty("coreOrder").intValue =
                1;

            so.FindProperty("displayName").stringValue =
                "물이 넘친 날";

            SetStableId(
                so.FindProperty("openingNodeId"),
                "N_C01_OPEN_00");

            BuildNodes(
                so.FindProperty("nodes"));

            BuildResponsibilityChoices(
                so.FindProperty("responsibilityChoiceSets"));

            BuildStyleChoices(
                so.FindProperty("styleChoiceSets"));

            BuildStatGates(
                so.FindProperty("statGates"));

            BuildResultOperations(
                so.FindProperty("resultOperations"));

            BuildDialoguePresentation(
                so.FindProperty("dialoguePresentationBlocks"));

            BuildPresentationTexts(
                so.FindProperty("presentationTexts"));

            BuildCompletionPayloads(
                so.FindProperty("completionPayloads"));

            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(
                asset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            int repaired =
                RepairBootstrapReferences(
                    asset);

            Selection.activeObject =
                asset;

            EditorGUIUtility.PingObject(
                asset);

            Debug.Log(
                $"[UDT3] C01_Test 데이터 자동 입력 완료 | Nodes: 31 | Responsibility Options: 4 | Style Choice Sets: 4 | Stat Gates: 3 | ResultOperations: 14 | CompletionPayloads: 7 | CompletionMemoryTags: 2 | CoachmanBranchMemoryPayloads: 7 | CoachmanHistoryCallbackVariants: 5 | CoachmanIntegratedVariants: 10 | Bootstrap References Repaired: {repaired} | Stage: U5-04");
        }

        [MenuItem("UDT3/Data/Validate C01 Test Data")]
        public static void ValidateC01TestData()
        {
            CoreEventDefinition asset =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    AssetPath);

            if (asset == null)
            {
                Debug.LogError(
                    "[UDT3] C01_Test.asset이 없습니다.");

                return;
            }

            bool ok = true;

            if (asset.CoreOrder != 1)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] coreOrder 불일치 | 현재: {asset.CoreOrder} | 예상: 1");
            }

            if (asset.Nodes.Count != 31)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Node 수 불일치 | 현재: {asset.Nodes.Count} | 예상: 31");
            }

            if (asset.StatGates.Count != 3)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Stat Gate 수 불일치 | 현재: {asset.StatGates.Count} | 예상: 3");
            }

            ok &= ValidateGate(
                asset,
                "N_C01_A_BASIC_GATE",
                "GATE_C01_A_CRAFT_BASIC",
                "BASIC",
                "STAT_CRAFT",
                16,
                "N_C01_A_BASIC_ACTION",
                "N_C01_A_RESULT_BASIC_SKIPPED");

            ok &= ValidateGate(
                asset,
                "N_C01_B_BASIC_GATE",
                "GATE_C01_B_STAMINA_BASIC",
                "BASIC",
                "STAT_STAMINA",
                16,
                "N_C01_B_BASIC_ACTION",
                "N_C01_B_RESULT_STYLE_ONLY");

            ok &= ValidateGate(
                asset,
                "N_C01_A_DEEP_GATE",
                "GATE_C01_A_CRAFT_DEEP",
                "DEEP",
                "STAT_CRAFT",
                28,
                "N_C01_A_DEEP_ACTION",
                "N_C01_A_RESULT_BASIC");

            CoreNode aBasicAction =
                asset.FindNode("N_C01_A_BASIC_ACTION");

            CoreNode aDeepAction =
                asset.FindNode("N_C01_A_DEEP_ACTION");

            if (aBasicAction == null ||
                aBasicAction.NextNodeId.Value != "N_C01_A_DEEP_GATE")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] A Basic Action → Deep Gate 연결이 올바르지 않습니다.");
            }

            if (aDeepAction == null ||
                aDeepAction.NextNodeId.Value != "N_C01_A_RESULT_DEEP")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] A Deep Action → Deep Result 연결이 올바르지 않습니다.");
            }

            string[] recoverySources =
            {
                "N_C01_A_RESULT_BASIC_SKIPPED",
                "N_C01_A_RESULT_BASIC",
                "N_C01_A_RESULT_DEEP",
                "N_C01_B_RESULT_STYLE_ONLY",
                "N_C01_B_RESULT_BASIC",
                "N_C01_C_RESULT",
                "N_C01_D_RESULT"
            };

            for (int i = 0; i < recoverySources.Length; i++)
            {
                CoreNode resultNode =
                    asset.FindNode(
                        recoverySources[i]);

                if (resultNode == null ||
                    resultNode.NextNodeId.Value !=
                    "N_C01_RECOVERY_00")
                {
                    ok = false;

                    Debug.LogError(
                        $"[UDT3] Result → Recovery 연결 불일치 | Node: {recoverySources[i]}");
                }
            }

            CoreNode recoveryNode =
                asset.FindNode(
                    "N_C01_RECOVERY_00");

            if (recoveryNode == null ||
                recoveryNode.NodeType.Value !=
                "RECONVERGE")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] N_C01_RECOVERY_00 RECONVERGE Node가 올바르지 않습니다.");
            }

            CoreNode nameNode =
                asset.FindNode(
                    "N_C01_NAME_00");

            CoreNode completeNode =
                asset.FindNode(
                    "N_C01_COMPLETE");

            if (recoveryNode == null ||
                recoveryNode.NextNodeId.Value !=
                "N_C01_NAME_00")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Recovery → Name 연결이 올바르지 않습니다.");
            }

            if (nameNode == null ||
                nameNode.NodeType.Value != "SCENE" ||
                nameNode.DialogueBlockId.Value !=
                    "DLG_C01_NAME_BEAT" ||
                nameNode.NextNodeId.Value !=
                    "N_C01_COMPLETE" ||
                nameNode.ResultOperationIds.Count != 1 ||
                nameNode.ResultOperationIds[0].Value !=
                    "OP_C01_SET_LOCAL_NAME_MEMORY")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Name Recognition Node 데이터가 올바르지 않습니다.");
            }

            ResultOperationData nameMemoryOperation =
                asset.FindResultOperation(
                    "OP_C01_SET_LOCAL_NAME_MEMORY");

            if (nameMemoryOperation == null ||
                nameMemoryOperation.Type.Value !=
                    "SET_MEMORY_TAG" ||
                nameMemoryOperation.Key.Value !=
                    "MEM_C01_NAME_RECOGNIZED_LOCAL" ||
                nameMemoryOperation.Value != "true" ||
                nameMemoryOperation.SourceEventId.Value !=
                    "EV_CORE_C01")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Name Recognition Memory Operation Payload가 올바르지 않습니다.");
            }

            if (completeNode == null ||
                completeNode.NodeType.Value !=
                    "COMPLETE" ||
                completeNode.ResultOperationIds.Count !=
                    1 ||
                completeNode.ResultOperationIds[0].Value !=
                    "OP_C01_SET_WATERWAY_RESPONSIBILITY")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] N_C01_COMPLETE Node의 Completion Memory Operation이 올바르지 않습니다.");
            }

            ResultOperationData waterwayMemoryOperation =
                asset.FindResultOperation(
                    "OP_C01_SET_WATERWAY_RESPONSIBILITY");

            if (waterwayMemoryOperation == null ||
                waterwayMemoryOperation.Type.Value !=
                    "SET_MEMORY_TAG" ||
                waterwayMemoryOperation.Key.Value !=
                    "MEM_C01_WATERWAY_RESPONSIBILITY" ||
                waterwayMemoryOperation.Value != "true" ||
                waterwayMemoryOperation.SourceEventId.Value !=
                    "EV_CORE_C01")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Waterway Responsibility Memory Operation Payload가 올바르지 않습니다.");
            }

            if (asset.ResultOperations.Count != 14)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] ResultOperation 수 불일치 | 현재: {asset.ResultOperations.Count} | 예상: 14");
            }

            if (asset.DialoguePresentationBlocks.Count != 24)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Dialogue Presentation Block 수 불일치 | 현재: {asset.DialoguePresentationBlocks.Count} | 예상: 24");
            }

            DialoguePresentationBlock openDialogue =
                asset.FindDialoguePresentationBlock(
                    "DLG_C01_OPEN_WALK");

            if (openDialogue == null ||
                openDialogue.Variants.Count != 1 ||
                openDialogue.Variants[0].Lines.Count != 4 ||
                openDialogue.Variants[0].Lines[0].SpeakerLabel != "디모데" ||
                openDialogue.Variants[0].Lines[0].Text !=
                    "비는 그쳤는데 물은 아직 많네.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] DLG_C01_OPEN_WALK Presentation Data가 올바르지 않습니다.");
            }

            DialoguePresentationBlock nameDialogue =
                asset.FindDialoguePresentationBlock(
                    "DLG_C01_NAME_BEAT");

            if (nameDialogue == null ||
                nameDialogue.Variants.Count != 2 ||
                nameDialogue.Variants[0].VariantId.Value !=
                    "DLG_C01_NAME_KNOWN_VARIANT" ||
                nameDialogue.Variants[1].VariantId.Value !=
                    "DLG_C01_NAME_ASK_VARIANT" ||
                !nameDialogue.Variants[1].Fallback)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] DLG_C01_NAME_BEAT Variant Data가 올바르지 않습니다.");
            }


            DialoguePresentationBlock coachmanCallback =
                asset.FindDialoguePresentationBlock(
                    "DLG_COACHMAN_C01_HISTORY_CALLBACK");

            if (coachmanCallback == null ||
                coachmanCallback.Variants.Count != 5 ||
                coachmanCallback.Variants[0].VariantId.Value !=
                    "DLG_COACHMAN_C01_CALLBACK_ARTISAN" ||
                coachmanCallback.Variants[0].ConditionType !=
                    "NPC_MEMORY_TAG" ||
                coachmanCallback.Variants[0].ConditionKey.Value !=
                    "NPC_COACHMAN" ||
                coachmanCallback.Variants[0].ConditionValue !=
                    "MEM_NPC_COACHMAN_C01_ARTISAN" ||
                coachmanCallback.Variants[2].Lines.Count != 1 ||
                coachmanCallback.Variants[2].Lines[0].Text !=
                    "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자." ||
                coachmanCallback.Variants[4].VariantId.Value !=
                    "DLG_COACHMAN_C01_CALLBACK_NONE" ||
                !coachmanCallback.Variants[4].Fallback)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Gaius C01 History Callback Dialogue Data가 올바르지 않습니다.");
            }

            DialoguePresentationBlock coachmanIntegrated =
                asset.FindDialoguePresentationBlock(
                    "DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK");

            if (coachmanIntegrated == null ||
                coachmanIntegrated.Variants.Count != 10 ||
                coachmanIntegrated.Variants[0].VariantId.Value !=
                    "DLG_COACHMAN_C01_RM_ARTISAN_KNOWN" ||
                coachmanIntegrated.Variants[0].ConditionType !=
                    "NPC_FAMILIARITY_AT_LEAST" ||
                coachmanIntegrated.Variants[0].ConditionKey.Value !=
                    "NPC_COACHMAN" ||
                coachmanIntegrated.Variants[0].ConditionValue !=
                    "NAME_KNOWN" ||
                coachmanIntegrated.Variants[0].SecondaryConditionType !=
                    "NPC_MEMORY_TAG" ||
                coachmanIntegrated.Variants[0].SecondaryConditionKey.Value !=
                    "NPC_COACHMAN" ||
                coachmanIntegrated.Variants[0].SecondaryConditionValue !=
                    "MEM_NPC_COACHMAN_C01_ARTISAN" ||
                coachmanIntegrated.Variants[8].VariantId.Value !=
                    "DLG_COACHMAN_C01_RM_KNOWN_NONE" ||
                coachmanIntegrated.Variants[8].ConditionType !=
                    "NPC_FAMILIARITY_AT_LEAST" ||
                coachmanIntegrated.Variants[9].VariantId.Value !=
                    "DLG_COACHMAN_C01_RM_UNKNOWN_NONE" ||
                !coachmanIntegrated.Variants[9].Fallback)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Gaius Relation + Memory Integrated Dialogue Data가 올바르지 않습니다.");
            }

            DialoguePresentationBlock cExecuteDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_C_EXECUTE"));

            DialoguePresentationBlock dExecuteDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_D_EXECUTE"));

            DialoguePresentationBlock recoveryDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_RECOVERY_00"));

            if (cExecuteDialogue == null ||
                cExecuteDialogue.SourceNodeId.Value !=
                    "N_C01_C_EXECUTE" ||
                cExecuteDialogue.Variants.Count != 2 ||
                cExecuteDialogue.Variants[0].ConditionKey.Value !=
                    "CHO_C01_C_STYLE_J" ||
                cExecuteDialogue.Variants[1].ConditionKey.Value !=
                    "CHO_C01_C_STYLE_P")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] C Branch Execute Dialogue Presentation이 올바르지 않습니다.");
            }

            if (dExecuteDialogue == null ||
                dExecuteDialogue.SourceNodeId.Value !=
                    "N_C01_D_EXECUTE" ||
                dExecuteDialogue.Variants.Count != 2 ||
                dExecuteDialogue.Variants[0].Lines.Count < 2 ||
                dExecuteDialogue.Variants[0].Lines[1].Text !=
                    "수레는 지금 지나갈 수 없고, 사람은 조심하면 건널 수 있어요. 다시 열리는 시간은 아직 정해지지 않았어요.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] D Branch Execute Dialogue Presentation이 올바르지 않습니다.");
            }

            if (recoveryDialogue == null ||
                recoveryDialogue.SourceNodeId.Value !=
                    "N_C01_RECOVERY_00" ||
                recoveryDialogue.Variants.Count != 4)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Common Recovery Branch Dialogue Presentation이 올바르지 않습니다.");
            }

            DialoguePresentationBlock aBasicActionDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_A_BASIC_ACTION"));

            DialoguePresentationBlock aDeepActionDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_A_DEEP_ACTION"));

            DialoguePresentationBlock aSkippedResultDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_A_RESULT_BASIC_SKIPPED"));

            DialoguePresentationBlock bBasicActionDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_B_BASIC_ACTION"));

            DialoguePresentationBlock bStyleOnlyDialogue =
                asset.FindDialoguePresentationBlockForNode(
                    asset.FindNode(
                        "N_C01_B_RESULT_STYLE_ONLY"));

            CoreNode bBasicActionNode =
                asset.FindNode(
                    "N_C01_B_BASIC_ACTION");

            if (aBasicActionDialogue == null ||
                aBasicActionDialogue.Variants.Count != 1 ||
                aBasicActionDialogue.Variants[0].Lines.Count != 3 ||
                aBasicActionDialogue.Variants[0].Lines[2].Text !=
                    "좋아. 수문 쪽은 안 상했네.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] A Basic Action Presentation이 LOCKED Script와 일치하지 않습니다.");
            }

            if (aDeepActionDialogue == null ||
                aDeepActionDialogue.Variants.Count != 1 ||
                aDeepActionDialogue.Variants[0].Lines.Count != 3 ||
                aDeepActionDialogue.Variants[0].Lines[2].Text !=
                    "응. 이 정도면 내일 다시 볼 때도 편하겠어.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] A Deep Action Presentation이 LOCKED Script와 일치하지 않습니다.");
            }

            if (aSkippedResultDialogue == null ||
                aSkippedResultDialogue.Variants.Count != 1 ||
                aSkippedResultDialogue.Variants[0].Lines.Count != 1)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] A Style-only Result Presentation이 올바르지 않습니다.");
            }

            if (bBasicActionDialogue == null ||
                bBasicActionDialogue.Variants.Count != 1 ||
                bBasicActionDialogue.Variants[0].Lines.Count != 3 ||
                bBasicActionDialogue.Variants[0].Lines[1].Text !=
                    "잠깐, 끝은 같이 맞출게." ||
                bBasicActionDialogue.Variants[0].Lines[2].Text !=
                    "됐다. 이제 여기선 빠져나오자.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] B Basic Action Presentation이 LOCKED Script와 일치하지 않습니다.");
            }

            if (bStyleOnlyDialogue == null ||
                bStyleOnlyDialogue.Variants.Count != 1 ||
                bStyleOnlyDialogue.Variants[0].Lines.Count != 1)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] B Style-only Result Presentation이 올바르지 않습니다.");
            }

            CoreNode bBasicResultNode =
                asset.FindNode(
                    "N_C01_B_RESULT_BASIC");

            if (bBasicActionNode == null ||
                bBasicActionNode.NextNodeId.Value !=
                    "N_C01_B_RESULT_BASIC" ||
                bBasicResultNode == null ||
                bBasicResultNode.NodeType.Value !=
                    "RESULT" ||
                bBasicResultNode.NextNodeId.Value !=
                    "N_C01_RECOVERY_00")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] U4-02 LOCKED B Basic Action → Result → Recovery 연결이 올바르지 않습니다.");
            }

            if (asset.CompletionPayloads.Count != 7)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Completion Payload 수 불일치 | 현재: {asset.CompletionPayloads.Count} | 예상: 7");
            }

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_A_RESULT_BASIC_SKIPPED",
                "RES_C01_A_STYLE_ONLY",
                "",
                "MEM_NPC_COACHMAN_C01_ARTISAN");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_A_RESULT_BASIC",
                "RES_C01_A_BASIC",
                "RES_C01_A_BASIC",
                "MEM_NPC_COACHMAN_C01_ARTISAN");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_A_RESULT_DEEP",
                "RES_C01_A_DEEP",
                "RES_C01_A_DEEP",
                "MEM_NPC_COACHMAN_C01_ARTISAN");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_B_RESULT_STYLE_ONLY",
                "RES_C01_B_STYLE_ONLY",
                "",
                "MEM_NPC_COACHMAN_C01_GUARDIAN");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_B_RESULT_BASIC",
                "RES_C01_B_BASIC",
                "RES_C01_B_BASIC",
                "MEM_NPC_COACHMAN_C01_GUARDIAN");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_C_RESULT",
                "RES_C01_C_BASE",
                "",
                "MEM_NPC_COACHMAN_C01_TRADER");

            ok &= ValidateCompletionPayload(
                asset,
                "N_C01_D_RESULT",
                "RES_C01_D_BASE",
                "",
                "MEM_NPC_COACHMAN_C01_MESSENGER");

            if (asset.PresentationTexts.Count != 15)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Presentation Text 수 불일치 | 현재: {asset.PresentationTexts.Count} | 예상: 15");
            }

            if (asset.FindPresentationText("CHO_C01_RESP_A") !=
                    "물길을 되살린다." ||
                asset.FindPresentationText("CHO_C01_A_STYLE_J") !=
                    "먼저 풀 순서를 정하고 하나씩 하자." ||
                asset.FindPresentationText("GATE_C01_A_CRAFT_BASIC") !=
                    "[재주 16] 걸린 힘을 풀어서 빼낼 수 있을 것 같다." ||
                asset.FindPresentationText("GATE_C01_B_STAMINA_BASIC") !=
                    "[체력 16] 큰 들돌을 옮겨 약해진 밑부분까지 받쳐둘 수 있겠다.")
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] C01 Presentation Text 핵심 문구가 LOCKED Script와 일치하지 않습니다.");
            }

            DialoguePresentationBlock nameTokenBlock =
                asset.FindDialoguePresentationBlock(
                    "DLG_C01_NAME_BEAT");

            bool rawNameTokenOk =
                nameTokenBlock != null &&
                nameTokenBlock.Variants.Count == 2 &&
                nameTokenBlock.Variants[1].Lines.Count == 5 &&
                nameTokenBlock.Variants[1].Lines[2].Text ==
                    "[PLAYER_NAME]" &&
                nameTokenBlock.Variants[1].Lines[3].Text ==
                    "[PLAYER_NAME]. 그래, 이제 기억하겠네." &&
                nameTokenBlock.Variants[1].Lines[4].Text ==
                    "[PLAYER_NAME]… 알겠어.";

            if (!rawNameTokenOk)
            {
                ok = false;

                Debug.LogError(
                    "[UDT3] Name Beat의 [PLAYER_NAME] Authoring Token이 보존되지 않았습니다.");
            }

            if (ok)
            {
                Debug.Log(
                    "[UDT3] C01_Test Validation PASS | CoreOrder: 1 | Nodes: 31 | Stat Gates: 3 | ResultOperations: 14 | CompletionPayloads: 7 | DialogueBlocks: 24 | GaiusBranchMemory: READY | GaiusHistoryCallback: READY | GaiusRelationMemoryIntegration: READY | IntegratedVariants: 10 | ConditionModel: PRIMARY_AND_OPTIONAL_SECONDARY | Stage: U5-04");
            }
        }

        private static bool ValidateGate(
            CoreEventDefinition asset,
            string nodeId,
            string gateId,
            string stage,
            string statId,
            int requiredValue,
            string enabledNext,
            string lockedNext)
        {
            CoreNode node =
                asset.FindNode(
                    nodeId);

            StatGateData gate =
                asset.FindStatGate(
                    gateId);

            bool ok = true;

            if (node == null ||
                gate == null)
            {
                Debug.LogError(
                    $"[UDT3] Gate Node 또는 Gate Data 누락 | Node: {nodeId} | Gate: {gateId}");

                return false;
            }

            if (node.ConditionRoutes.Count != 1 ||
                node.ConditionRoutes[0].Value != gateId)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Gate conditionRoutes 불일치 | Node: {nodeId}");
            }

            if (gate.Stage.Value != stage ||
                gate.StatId.Value != statId ||
                gate.RequiredValue != requiredValue ||
                !gate.DisplayWhenLocked ||
                gate.EnabledNextNodeId.Value != enabledNext ||
                gate.LockedNextNodeId.Value != lockedNext)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] StatGateData Payload 불일치 | Gate: {gateId}");
            }

            if (asset.FindNode(enabledNext) == null ||
                asset.FindNode(lockedNext) == null)
            {
                ok = false;

                Debug.LogError(
                    $"[UDT3] Gate 목적지 Node 누락 | Gate: {gateId}");
            }

            return ok;
        }

        private static void BuildNodes(
            SerializedProperty nodes)
        {
            nodes.arraySize = 31;

            SetNode(nodes.GetArrayElementAtIndex(0),
                "N_C01_OPEN_00", "SCENE",
                "DLG_C01_OPEN_WALK", "",
                Array.Empty<string>(),
                "N_C01_SIGNAL_01",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(1),
                "N_C01_SIGNAL_01", "SCENE",
                "DLG_C01_SIGNAL_CART_STOPS", "",
                Array.Empty<string>(),
                "N_C01_AUTONOMY_02",
                new[]
                {
                    "CUE_C01_HORSE_STOPS",
                    "CUE_C01_BLOCKAGE_SHIFT",
                    "CUE_C01_OVERFLOW_SPREAD"
                },
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(2),
                "N_C01_AUTONOMY_02", "SCENE",
                "DLG_C01_ACTOR_AUTONOMY", "",
                Array.Empty<string>(),
                "N_C01_RESP_03",
                new[]
                {
                    "CUE_C01_URIYA_SAFETY",
                    "CUE_C01_DEBORAH_FIRST_AID",
                    "CUE_C01_TIMOTHY_OBSERVE",
                    "CUE_C01_COACHMAN_CART"
                },
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(3),
                "N_C01_RESP_03",
                "RESPONSIBILITY_CHOICE",
                "", "SET_C01_RESP",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(4),
                "N_C01_A_APPROACH", "SCENE",
                "DLG_C01_A_APPROACH", "",
                Array.Empty<string>(),
                "N_C01_A_STYLE",
                Array.Empty<string>(),
                new[] { "OP_C01_A_ADD_JOB" });

            SetNode(nodes.GetArrayElementAtIndex(5),
                "N_C01_B_APPROACH", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_B_STYLE",
                Array.Empty<string>(),
                new[] { "OP_C01_B_ADD_JOB" });

            SetNode(nodes.GetArrayElementAtIndex(6),
                "N_C01_C_APPROACH", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_C_STYLE",
                Array.Empty<string>(),
                new[] { "OP_C01_C_ADD_JOB" });

            SetNode(nodes.GetArrayElementAtIndex(7),
                "N_C01_D_APPROACH", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_D_STYLE",
                Array.Empty<string>(),
                new[] { "OP_C01_D_ADD_JOB" });

            SetNode(nodes.GetArrayElementAtIndex(8),
                "N_C01_A_STYLE", "STYLE_CHOICE",
                "", "SET_C01_A_STYLE_JP",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(9),
                "N_C01_B_STYLE", "STYLE_CHOICE",
                "", "SET_C01_B_STYLE_SN",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(10),
                "N_C01_C_STYLE", "STYLE_CHOICE",
                "", "SET_C01_C_STYLE_JP",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(11),
                "N_C01_D_STYLE", "STYLE_CHOICE",
                "", "SET_C01_D_STYLE_TF",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(12),
                "N_C01_A_STYLE_RESULT", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_A_BASIC_GATE",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(13),
                "N_C01_A_BASIC_GATE", "STAT_GATE_BASIC",
                "", "",
                new[] { "GATE_C01_A_CRAFT_BASIC" },
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(14),
                "N_C01_B_BASIC_GATE", "STAT_GATE_BASIC",
                "", "",
                new[] { "GATE_C01_B_STAMINA_BASIC" },
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(15),
                "N_C01_C_EXECUTE", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_C_RESULT",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(16),
                "N_C01_C_RESULT", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(17),
                "N_C01_D_EXECUTE", "SCENE",
                "", "",
                Array.Empty<string>(),
                "N_C01_D_RESULT",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(18),
                "N_C01_D_RESULT", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(19),
                "N_C01_A_BASIC_ACTION", "STAT_ACTION_BASIC",
                "", "",
                Array.Empty<string>(),
                "N_C01_A_DEEP_GATE",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(20),
                "N_C01_A_RESULT_BASIC_SKIPPED", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(21),
                "N_C01_B_BASIC_ACTION", "STAT_ACTION_BASIC",
                "", "",
                Array.Empty<string>(),
                "N_C01_B_RESULT_BASIC",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(22),
                "N_C01_B_RESULT_STYLE_ONLY", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(23),
                "N_C01_A_DEEP_GATE", "STAT_GATE_DEEP",
                "", "",
                new[] { "GATE_C01_A_CRAFT_DEEP" },
                "",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(24),
                "N_C01_A_DEEP_ACTION", "STAT_ACTION_DEEP",
                "", "",
                Array.Empty<string>(),
                "N_C01_A_RESULT_DEEP",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(25),
                "N_C01_A_RESULT_BASIC", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(26),
                "N_C01_A_RESULT_DEEP", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(27),
                "N_C01_RECOVERY_00", "RECONVERGE",
                "", "",
                Array.Empty<string>(),
                "N_C01_NAME_00",
                Array.Empty<string>(),
                Array.Empty<string>());

            SetNode(nodes.GetArrayElementAtIndex(28),
                "N_C01_NAME_00", "SCENE",
                "DLG_C01_NAME_BEAT", "",
                Array.Empty<string>(),
                "N_C01_COMPLETE",
                Array.Empty<string>(),
                new[]
                {
                    "OP_C01_SET_LOCAL_NAME_MEMORY"
                });

            // LOCKED C01에는 Complete 시점에
            // OP_C01_SET_EVENT_COMPLETE / OP_C01_WRITE_EVENT_MEMORY가 있다.
            // 해당 저장 트랜잭션은 U2-12에서 구현한다.
            SetNode(nodes.GetArrayElementAtIndex(29),
                "N_C01_COMPLETE", "COMPLETE",
                "", "",
                Array.Empty<string>(),
                "",
                Array.Empty<string>(),
                new[]
                {
                    "OP_C01_SET_WATERWAY_RESPONSIBILITY"
                });

            // U4-02 OWNER APPROVED / LOCKED.
            SetNode(nodes.GetArrayElementAtIndex(30),
                "N_C01_B_RESULT_BASIC", "RESULT",
                "", "",
                Array.Empty<string>(),
                "N_C01_RECOVERY_00",
                Array.Empty<string>(),
                Array.Empty<string>());
        }

        private static bool ValidateCompletionPayload(
            CoreEventDefinition asset,
            string sourceResultNodeId,
            string resultStateId,
            string statVariantId,
            string npcMemoryTagId)
        {
            CoreCompletionPayloadData payload =
                asset.FindCompletionPayload(
                    sourceResultNodeId);

            bool ok =
                payload != null &&
                payload.ResultStateId.Value ==
                    resultStateId &&
                payload.StatVariantId.Value ==
                    statVariantId &&
                payload.NotableMemoryTagIds.Count == 2 &&
                payload.NotableMemoryTagIds[0].Value ==
                    "MEM_C01_WATERWAY_RESPONSIBILITY" &&
                payload.NotableMemoryTagIds[1].Value ==
                    "MEM_C01_NAME_RECOGNIZED_LOCAL" &&
                payload.StoryRevealIds.Count == 0 &&
                payload.NpcMemoryOperationId.Value ==
                    "OP_C01_SET_COACHMAN_BRANCH_MEMORY" &&
                payload.NpcMemoryNpcId.Value ==
                    "NPC_COACHMAN" &&
                payload.NpcMemoryTagId.Value ==
                    npcMemoryTagId;

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] Completion Payload 불일치 | Source: {sourceResultNodeId} | ExpectedResult: {resultStateId} | ExpectedStatVariant: {statVariantId} | ExpectedNpcMemory: {npcMemoryTagId}");
            }

            return ok;
        }

        private static void BuildCompletionPayloads(
            SerializedProperty payloads)
        {
            payloads.arraySize =
                7;

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(0),
                "N_C01_A_RESULT_BASIC_SKIPPED",
                "RES_C01_A_STYLE_ONLY",
                "",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(1),
                "N_C01_A_RESULT_BASIC",
                "RES_C01_A_BASIC",
                "RES_C01_A_BASIC",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(2),
                "N_C01_A_RESULT_DEEP",
                "RES_C01_A_DEEP",
                "RES_C01_A_DEEP",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(3),
                "N_C01_B_RESULT_STYLE_ONLY",
                "RES_C01_B_STYLE_ONLY",
                "",
                "MEM_NPC_COACHMAN_C01_GUARDIAN",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(4),
                "N_C01_B_RESULT_BASIC",
                "RES_C01_B_BASIC",
                "RES_C01_B_BASIC",
                "MEM_NPC_COACHMAN_C01_GUARDIAN",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(5),
                "N_C01_C_RESULT",
                "RES_C01_C_BASE",
                "",
                "MEM_NPC_COACHMAN_C01_TRADER",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());

            SetCompletionPayload(
                payloads.GetArrayElementAtIndex(6),
                "N_C01_D_RESULT",
                "RES_C01_D_BASE",
                "",
                "MEM_NPC_COACHMAN_C01_MESSENGER",
                new[]
                {
                    "MEM_C01_WATERWAY_RESPONSIBILITY",
                    "MEM_C01_NAME_RECOGNIZED_LOCAL"
                },
                Array.Empty<string>());
        }

        private static void SetCompletionPayload(
            SerializedProperty payload,
            string sourceResultNodeId,
            string resultStateId,
            string statVariantId,
            string npcMemoryTagId,
            string[] notableMemoryTags,
            string[] storyRevealIds)
        {
            SetStableId(
                payload.FindPropertyRelative("sourceResultNodeId"),
                sourceResultNodeId);

            SetStableId(
                payload.FindPropertyRelative("resultStateId"),
                resultStateId);

            SetStableId(
                payload.FindPropertyRelative("statVariantId"),
                statVariantId);

            SetStableIdArray(
                payload.FindPropertyRelative("notableMemoryTagIds"),
                notableMemoryTags);

            SetStableIdArray(
                payload.FindPropertyRelative("storyRevealIds"),
                storyRevealIds);

            SetStableId(
                payload.FindPropertyRelative("npcMemoryOperationId"),
                "OP_C01_SET_COACHMAN_BRANCH_MEMORY");

            SetStableId(
                payload.FindPropertyRelative("npcMemoryNpcId"),
                "NPC_COACHMAN");

            SetStableId(
                payload.FindPropertyRelative("npcMemoryTagId"),
                npcMemoryTagId);
        }

        private static void BuildPresentationTexts(
            SerializedProperty texts)
        {
            texts.arraySize =
                15;

            SetPresentationText(
                texts.GetArrayElementAtIndex(0),
                "CHO_C01_RESP_A",
                "물길을 되살린다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(1),
                "CHO_C01_RESP_B",
                "길을 더 무너지지 않게 지킨다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(2),
                "CHO_C01_RESP_C",
                "필요한 물자를 계속 이어준다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(3),
                "CHO_C01_RESP_D",
                "위험한 길의 소식을 이어준다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(4),
                "CHO_C01_A_STYLE_J",
                "먼저 풀 순서를 정하고 하나씩 하자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(5),
                "CHO_C01_A_STYLE_P",
                "조금 풀어보고 물 움직임에 맞추자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(6),
                "CHO_C01_B_STYLE_S",
                "지금 무너지는 곳부터 막자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(7),
                "CHO_C01_B_STYLE_N",
                "이어진 물자국을 따라 막자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(8),
                "CHO_C01_C_STYLE_J",
                "보낼 순서와 넘겨받을 자리를 먼저 정하자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(9),
                "CHO_C01_C_STYLE_P",
                "한 묶음씩 옮기며 흐름을 맞추자.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(10),
                "CHO_C01_D_STYLE_T",
                "길 상태부터 먼저 알려준다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(11),
                "CHO_C01_D_STYLE_F",
                "어디로 가는지부터 먼저 묻는다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(12),
                "GATE_C01_A_CRAFT_BASIC",
                "[재주 16] 걸린 힘을 풀어서 빼낼 수 있을 것 같다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(13),
                "GATE_C01_A_CRAFT_DEEP",
                "[재주 28] 수문이 다시 부드럽게 움직이도록 맞춰둘 수 있겠다.");

            SetPresentationText(
                texts.GetArrayElementAtIndex(14),
                "GATE_C01_B_STAMINA_BASIC",
                "[체력 16] 큰 들돌을 옮겨 약해진 밑부분까지 받쳐둘 수 있겠다.");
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

        private static void BuildDialoguePresentation(
            SerializedProperty blocks)
        {
            blocks.arraySize =
                24;

            // Existing canonical Dialogue Block IDs.
            SetSingleDialogueBlock(
                blocks.GetArrayElementAtIndex(0),
                "DLG_C01_OPEN_WALK",
                new[]
                {
                    new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "비는 그쳤는데 물은 아직 많네."),
                    new DialogueLineSeed("FRIEND_DEBORAH", "드보라", "그러니까 가장자리로 가지 마."),
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "그 말, 디모데한테 하는 거 맞지?"),
                    new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "나 아직 아무 데도 안 갔거든.")
                });

            SetSingleDialogueBlock(
                blocks.GetArrayElementAtIndex(1),
                "DLG_C01_SIGNAL_CART_STOPS",
                new[]
                {
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "워, 워. 잠깐."),
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "어, 잠깐! 뒤로!"),
                    new DialogueLineSeed("FRIEND_DEBORAH", "드보라", "괜찮아요? 잠깐 앉아보세요. 손목부터 볼게요."),
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "말 옆으로 오지 마. 수레는 내가 잡을게.")
                });

            SetSingleDialogueBlock(
                blocks.GetArrayElementAtIndex(2),
                "DLG_C01_ACTOR_AUTONOMY",
                new[]
                {
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "이쪽으로 오세요. 가장자리는 밟지 마세요."),
                    new DialogueLineSeed("FRIEND_DEBORAH", "드보라", "천천히 움직여보세요. 아프면 바로 말하고요."),
                    new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "위쪽 물은 계속 내려오고 있어. 여기서 넘친 물도 아직 흐르고 있고.")
                });

            SetSingleDialogueBlock(
                blocks.GetArrayElementAtIndex(3),
                "DLG_C01_A_APPROACH",
                new[]
                {
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "수문 쪽은 무리하지 마. 지금 보이는 것부터 해.")
                });

            SetNameDialogueBlock(
                blocks.GetArrayElementAtIndex(4));

            // No new Dialogue Stable IDs are invented below.
            // Existing canonical CoreNode IDs are used as Presentation sources.
            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(5),
                "N_C01_B_APPROACH",
                new[]
                {
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "사람은 내가 안쪽으로 보낼게. 가장자리는 계속 깎이고 있어.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(6),
                "N_C01_C_APPROACH",
                new[]
                {
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "오늘 꼭 내려가야 하는 건 저 씨앗하고 생활물자야. 나머진 여기 있어도 돼.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(7),
                "N_C01_D_APPROACH",
                new[]
                {
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "굽은 데 들어오기 전에 알려줘! 수레는 지금 못 지나가!")
                });

            SetConditionalNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(8),
                "N_C01_A_STYLE_RESULT",
                "ACTIVE_STYLE_CHOICE_EQUALS",
                new DialogueVariantSeed(
                    "CHO_C01_A_STYLE_J",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 가장 바깥에 걸린 잔가지, 가운데 엉킨 가지, 작은 돌 순으로 손댈 곳을 정한다. 하나를 끝낸 뒤 다음으로 넘어간다."),
                        new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "오, 내려간다."),
                        new DialogueLineSeed("NPC_COACHMAN", "가이오", "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까.")
                    }),
                new DialogueVariantSeed(
                    "CHO_C01_A_STYLE_P",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 작은 가지 하나를 먼저 빼본다. 물이 흐르는 방향이 달라지는 것을 보고 다음 걸림을 고른다. 몇 번 조정하며 표면 걸림을 줄인다."),
                        new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "오, 내려간다."),
                        new DialogueLineSeed("NPC_COACHMAN", "가이오", "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까.")
                    }));

            SetConditionalNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(9),
                "N_C01_B_BASIC_GATE",
                "ACTIVE_STYLE_CHOICE_EQUALS",
                new DialogueVariantSeed(
                    "CHO_C01_B_STYLE_S",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 실제로 흙이 꺼지고 씻기는 곳을 하나씩 확인한다. 주변 돌과 흙으로 가장 약한 곳부터 받친다."),
                        new DialogueLineSeed("FRIEND_URIYA", "우리야", "좋아. 적어도 더 무너지진 않겠다.")
                    }),
                new DialogueVariantSeed(
                    "CHO_C01_B_STYLE_N",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 물자국과 낮은 홈이 이어지는 짧은 선을 따라본다. 같은 주변 돌과 흙을 그 흐름에 맞춰 이어 놓는다."),
                        new DialogueLineSeed("FRIEND_URIYA", "우리야", "좋아. 적어도 더 무너지진 않겠다.")
                    }));

            SetConditionalNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(10),
                "N_C01_C_EXECUTE",
                "ACTIVE_STYLE_CHOICE_EQUALS",
                new DialogueVariantSeed(
                    "CHO_C01_C_STYLE_J",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 마른 인계 지점을 먼저 정하고 씨앗 자루와 생활물자 묶음의 순서를 잡는다. 가이오가 내려주는 짐을 한 묶음씩 받아 주민과 함께 건너편으로 넘긴다."),
                        new DialogueLineSeed("NPC_COACHMAN", "가이오", "다음 건 씨앗. 그 뒤에 작은 묶음.")
                    }),
                new DialogueVariantSeed(
                    "CHO_C01_C_STYLE_P",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 우선 한 묶음을 들고 건넌다. 젖은 진입부의 발 디딜 상태와 실제 무게를 확인한 뒤 다음 묶음을 조금 작게 나눈다. 건너편 손수레 공간을 보며 순서를 조정한다."),
                        new DialogueLineSeed("", "주민", "이 정도면 한 번 더 받을 수 있어.")
                    }));

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(11),
                "N_C01_C_RESULT",
                new[]
                {
                    new DialogueLineSeed("", "연출", "필요한 씨앗과 생활물자가 건너편 작은 손수레에 실린다. 손수레가 아래 농경지 쪽으로 다시 움직이기 시작한다."),
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "내려갈 건 갔네. 그럼 됐어.")
                });

            SetConditionalNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(12),
                "N_C01_D_EXECUTE",
                "ACTIVE_STYLE_CHOICE_EQUALS",
                new DialogueVariantSeed(
                    "CHO_C01_D_STYLE_T",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 두 주민에게 먼저 같은 통행 상태를 분명히 알린다."),
                        new DialogueLineSeed("PLAYER", "Player", "수레는 지금 지나갈 수 없고, 사람은 조심하면 건널 수 있어요. 다시 열리는 시간은 아직 정해지지 않았어요.")
                    }),
                new DialogueVariantSeed(
                    "CHO_C01_D_STYLE_F",
                    new[]
                    {
                        new DialogueLineSeed("", "연출", "Player가 먼저 다가오는 주민의 이동 맥락을 묻는다."),
                        new DialogueLineSeed("PLAYER", "Player", "어디로 가세요? 손수레도 같이 건너야 하나요?")
                    }));

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(13),
                "N_C01_D_RESULT",
                new[]
                {
                    new DialogueLineSeed("", "연출", "걸어가는 주민은 조심해 건널 수 있음을 알고, 손수레 주민은 젖은 구간에 들어가기 전에 멈춘다."),
                    new DialogueLineSeed("", "주민", "알겠어요. 여기서 기다릴게요.")
                });

            SetConditionalNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(14),
                "N_C01_RECOVERY_00",
                "ACTIVE_RESPONSIBILITY_EQUALS",
                new DialogueVariantSeed(
                    "CHO_C01_RESP_A",
                    RecoveryLines("물은 다시 빠지네. 저쪽은 내일 한 번 더 봐야겠어.")),
                new DialogueVariantSeed(
                    "CHO_C01_RESP_B",
                    RecoveryLines("가장자리는 버티겠네. 수레는 오늘 무리하지 말자.")),
                new DialogueVariantSeed(
                    "CHO_C01_RESP_C",
                    RecoveryLines("내려갈 짐은 먼저 갔네. 수레는 여기서 기다리고.")),
                new DialogueVariantSeed(
                    "CHO_C01_RESP_D",
                    RecoveryLines("아래쪽도 알았으니 괜히 들어오는 수레는 없겠네.")));

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(15),
                "N_C01_A_BASIC_ACTION",
                new[]
                {
                    new DialogueLineSeed("", "연출", "Player가 가지가 닿은 곳과 기존 수문 움직임을 손으로 확인하고, 현장 지렛대와 받침을 이용해 힘 방향을 바꿔 천천히 빼낸다. 끼익… 툭. 물이 한층 더 시원하게 내려간다."),
                    new DialogueLineSeed("", "연출", "굵은 가지가 빠지고 수문 쪽 상태가 드러난다."),
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "좋아. 수문 쪽은 안 상했네.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(16),
                "N_C01_A_RESULT_BASIC_SKIPPED",
                new[]
                {
                    new DialogueLineSeed("", "연출", "Player는 무리하지 않는다. 주변 잔가지만 정리하고 표시를 남긴다.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(17),
                "N_C01_A_DEEP_ACTION",
                new[]
                {
                    new DialogueLineSeed("", "연출", "Player가 기존 핀·가이드·받침 위치를 경미하게 맞춘다. 새 부품을 만들지는 않는다."),
                    new DialogueLineSeed("", "연출", "수문이 한 번 열리고 닫히며 부드럽게 움직인다."),
                    new DialogueLineSeed("NPC_COACHMAN", "가이오", "응. 이 정도면 내일 다시 볼 때도 편하겠어.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(18),
                "N_C01_A_RESULT_BASIC",
                new[]
                {
                    new DialogueLineSeed("", "연출", "현재 상태로도 오늘 사건은 성공이다. 수문은 다시 물을 흘려보내고 있다.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(19),
                "N_C01_A_RESULT_DEEP",
                new[]
                {
                    new DialogueLineSeed("", "연출", "굵은 가지가 제거됐고, 수문도 다시 부드럽게 움직인다.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(20),
                "N_C01_B_BASIC_ACTION",
                new[]
                {
                    new DialogueLineSeed("", "연출", "Player가 큰 들돌을 밀고 옮겨 약해진 밑부분 앞에 놓는다."),
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "잠깐, 끝은 같이 맞출게."),
                    new DialogueLineSeed("FRIEND_URIYA", "우리야", "됐다. 이제 여기선 빠져나오자.")
                });

            SetSingleNodeDialogueBlock(
                blocks.GetArrayElementAtIndex(21),
                "N_C01_B_RESULT_STYLE_ONLY",
                new[]
                {
                    new DialogueLineSeed("", "연출", "현재 보강만으로도 추가 유실은 멈춘 상태다. 큰 들돌은 옮기지 않고 현재 상태로 수습을 이어간다.")
                });

            SetCoachmanHistoryCallbackBlock(
                blocks.GetArrayElementAtIndex(22));

            SetCoachmanRelationMemoryIntegratedBlock(
                blocks.GetArrayElementAtIndex(23));
        }

        private static void SetCoachmanRelationMemoryIntegratedBlock(
            SerializedProperty block)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                "DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK");

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                "");

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                10;

            SetDialogueVariantWithSecondaryCondition(
                variants.GetArrayElementAtIndex(0),
                "DLG_COACHMAN_C01_RM_ARTISAN_KNOWN",
                200,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "왔네, [PLAYER_NAME]. 지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자.")
                });

            SetDialogueVariantWithSecondaryCondition(
                variants.GetArrayElementAtIndex(1),
                "DLG_COACHMAN_C01_RM_GUARDIAN_KNOWN",
                200,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_GUARDIAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "왔네, [PLAYER_NAME]. 지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자.")
                });

            SetDialogueVariantWithSecondaryCondition(
                variants.GetArrayElementAtIndex(2),
                "DLG_COACHMAN_C01_RM_TRADER_KNOWN",
                200,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_TRADER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "왔네, [PLAYER_NAME]. 지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자.")
                });

            SetDialogueVariantWithSecondaryCondition(
                variants.GetArrayElementAtIndex(3),
                "DLG_COACHMAN_C01_RM_MESSENGER_KNOWN",
                200,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_MESSENGER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "왔네, [PLAYER_NAME]. 지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(4),
                "DLG_COACHMAN_C01_RM_ARTISAN_UNKNOWN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(5),
                "DLG_COACHMAN_C01_RM_GUARDIAN_UNKNOWN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_GUARDIAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(6),
                "DLG_COACHMAN_C01_RM_TRADER_UNKNOWN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_TRADER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(7),
                "DLG_COACHMAN_C01_RM_MESSENGER_UNKNOWN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_MESSENGER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(8),
                "DLG_COACHMAN_C01_RM_KNOWN_NONE",
                50,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "왔네, [PLAYER_NAME]. 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(9),
                "DLG_COACHMAN_C01_RM_UNKNOWN_NONE",
                0,
                "",
                "",
                "",
                true,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼.")
                });
        }

        private static void SetCoachmanHistoryCallbackBlock(
            SerializedProperty block)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                "DLG_COACHMAN_C01_HISTORY_CALLBACK");

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                "");

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                5;

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(0),
                "DLG_COACHMAN_C01_CALLBACK_ARTISAN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_ARTISAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(1),
                "DLG_COACHMAN_C01_CALLBACK_GUARDIAN",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_GUARDIAN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(2),
                "DLG_COACHMAN_C01_CALLBACK_TRADER",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_TRADER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(3),
                "DLG_COACHMAN_C01_CALLBACK_MESSENGER",
                100,
                "NPC_MEMORY_TAG",
                "NPC_COACHMAN",
                "MEM_NPC_COACHMAN_C01_MESSENGER",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자.")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(4),
                "DLG_COACHMAN_C01_CALLBACK_NONE",
                0,
                "",
                "",
                "",
                true,
                new[]
                {
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼.")
                });
        }

        private static DialogueLineSeed[] RecoveryLines(
            string gaiusLine)
        {
            return new[]
            {
                new DialogueLineSeed("FRIEND_DEBORAH", "드보라", "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요."),
                new DialogueLineSeed("FRIEND_URIYA", "우리야", "여긴 오늘 수레로 지나가면 안 되겠다."),
                new DialogueLineSeed("FRIEND_TIMOTHY", "디모데", "아까보다 훨씬 내려갔어."),
                new DialogueLineSeed("NPC_COACHMAN", "가이오", gaiusLine)
            };
        }

        private static void SetSingleNodeDialogueBlock(
            SerializedProperty block,
            string sourceNodeId,
            DialogueLineSeed[] lines)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                "");

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                sourceNodeId);

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                1;

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(0),
                "",
                0,
                "ALWAYS",
                "",
                "",
                true,
                lines);
        }

        private static void SetConditionalNodeDialogueBlock(
            SerializedProperty block,
            string sourceNodeId,
            string conditionType,
            params DialogueVariantSeed[] variantsSeed)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                "");

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                sourceNodeId);

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                variantsSeed.Length;

            for (int i = 0;
                 i < variantsSeed.Length;
                 i++)
            {
                SetDialogueVariant(
                    variants.GetArrayElementAtIndex(i),
                    "",
                    100,
                    conditionType,
                    variantsSeed[i].ConditionKey,
                    "",
                    false,
                    variantsSeed[i].Lines);
            }
        }

        private readonly struct DialogueVariantSeed
        {
            public DialogueVariantSeed(
                string conditionKey,
                DialogueLineSeed[] lines)
            {
                ConditionKey =
                    conditionKey;

                Lines =
                    lines;
            }

            public string ConditionKey { get; }
            public DialogueLineSeed[] Lines { get; }
        }

        private static void SetSingleDialogueBlock(
            SerializedProperty block,
            string dialogueBlockId,
            DialogueLineSeed[] lines)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                dialogueBlockId);

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                "");

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                1;

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(0),
                "",
                0,
                "ALWAYS",
                "",
                "",
                true,
                lines);
        }

        private static void SetNameDialogueBlock(
            SerializedProperty block)
        {
            SetStableId(
                block.FindPropertyRelative("dialogueBlockId"),
                "DLG_C01_NAME_BEAT");

            SetStableId(
                block.FindPropertyRelative("sourceNodeId"),
                "");

            SerializedProperty variants =
                block.FindPropertyRelative("variants");

            variants.arraySize =
                2;

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(0),
                "DLG_C01_NAME_KNOWN_VARIANT",
                100,
                "NPC_FAMILIARITY_AT_LEAST",
                "NPC_COACHMAN",
                "NAME_KNOWN",
                false,
                new[]
                {
                    new DialogueLineSeed(
                        "",
                        "주민",
                        "아까 같이 움직이던 친구, 이름이 뭐였지?"),
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "[PLAYER_NAME]."),
                    new DialogueLineSeed(
                        "",
                        "주민",
                        "아, [PLAYER_NAME].")
                });

            SetDialogueVariant(
                variants.GetArrayElementAtIndex(1),
                "DLG_C01_NAME_ASK_VARIANT",
                0,
                "",
                "",
                "",
                true,
                new[]
                {
                    new DialogueLineSeed(
                        "",
                        "주민",
                        "아까 같이 움직이던 친구 말이야."),
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "그러고 보니 이름을 제대로 못 물었네. 자네 이름이 뭐였지?"),
                    new DialogueLineSeed(
                        "PLAYER",
                        "이름",
                        "[PLAYER_NAME]"),
                    new DialogueLineSeed(
                        "NPC_COACHMAN",
                        "가이오",
                        "[PLAYER_NAME]. 그래, 이제 기억하겠네."),
                    new DialogueLineSeed(
                        "",
                        "주민",
                        "[PLAYER_NAME]… 알겠어.")
                });
        }

        private static void SetDialogueVariantWithSecondaryCondition(
            SerializedProperty variant,
            string variantId,
            int priority,
            string conditionType,
            string conditionKey,
            string conditionValue,
            string secondaryConditionType,
            string secondaryConditionKey,
            string secondaryConditionValue,
            bool fallback,
            DialogueLineSeed[] lines)
        {
            SetDialogueVariant(
                variant,
                variantId,
                priority,
                conditionType,
                conditionKey,
                conditionValue,
                fallback,
                lines);

            variant.FindPropertyRelative("secondaryConditionType").stringValue =
                secondaryConditionType;

            SetStableId(
                variant.FindPropertyRelative("secondaryConditionKey"),
                secondaryConditionKey);

            variant.FindPropertyRelative("secondaryConditionValue").stringValue =
                secondaryConditionValue;
        }

        private static void SetDialogueVariant(
            SerializedProperty variant,
            string variantId,
            int priority,
            string conditionType,
            string conditionKey,
            string conditionValue,
            bool fallback,
            DialogueLineSeed[] lines)
        {
            SetStableId(
                variant.FindPropertyRelative("variantId"),
                variantId);

            variant.FindPropertyRelative("priority").intValue =
                priority;

            variant.FindPropertyRelative("conditionType").stringValue =
                conditionType;

            SetStableId(
                variant.FindPropertyRelative("conditionKey"),
                conditionKey);

            variant.FindPropertyRelative("conditionValue").stringValue =
                conditionValue;

            variant.FindPropertyRelative("secondaryConditionType").stringValue =
                "";

            SetStableId(
                variant.FindPropertyRelative("secondaryConditionKey"),
                "");

            variant.FindPropertyRelative("secondaryConditionValue").stringValue =
                "";

            variant.FindPropertyRelative("fallback").boolValue =
                fallback;

            SerializedProperty lineArray =
                variant.FindPropertyRelative("lines");

            lineArray.arraySize =
                lines.Length;

            for (int i = 0;
                 i < lines.Length;
                 i++)
            {
                SerializedProperty line =
                    lineArray.GetArrayElementAtIndex(i);

                SetStableId(
                    line.FindPropertyRelative("speakerId"),
                    lines[i].SpeakerId);

                line.FindPropertyRelative("speakerLabel").stringValue =
                    lines[i].SpeakerLabel;

                line.FindPropertyRelative("text").stringValue =
                    lines[i].Text;
            }
        }

        private readonly struct DialogueLineSeed
        {
            public DialogueLineSeed(
                string speakerId,
                string speakerLabel,
                string text)
            {
                SpeakerId =
                    speakerId;

                SpeakerLabel =
                    speakerLabel;

                Text =
                    text;
            }

            public string SpeakerId { get; }
            public string SpeakerLabel { get; }
            public string Text { get; }
        }

        private static void BuildStatGates(
            SerializedProperty gates)
        {
            gates.arraySize = 3;

            SetStatGate(
                gates.GetArrayElementAtIndex(0),
                "GATE_C01_A_CRAFT_BASIC",
                "BASIC",
                "STAT_CRAFT",
                16,
                true,
                "",
                "N_C01_A_BASIC_ACTION",
                "N_C01_A_RESULT_BASIC_SKIPPED");

            SetStatGate(
                gates.GetArrayElementAtIndex(1),
                "GATE_C01_B_STAMINA_BASIC",
                "BASIC",
                "STAT_STAMINA",
                16,
                true,
                "",
                "N_C01_B_BASIC_ACTION",
                "N_C01_B_RESULT_STYLE_ONLY");

            SetStatGate(
                gates.GetArrayElementAtIndex(2),
                "GATE_C01_A_CRAFT_DEEP",
                "DEEP",
                "STAT_CRAFT",
                28,
                true,
                "",
                "N_C01_A_DEEP_ACTION",
                "N_C01_A_RESULT_BASIC");
        }

        private static void SetStatGate(
            SerializedProperty gate,
            string gateId,
            string stage,
            string statId,
            int requiredValue,
            bool displayWhenLocked,
            string publicRequirementTextKey,
            string enabledNextNodeId,
            string lockedNextNodeId)
        {
            SetStableId(
                gate.FindPropertyRelative("gateId"),
                gateId);

            SetStableId(
                gate.FindPropertyRelative("stage"),
                stage);

            SetStableId(
                gate.FindPropertyRelative("statId"),
                statId);

            gate.FindPropertyRelative("requiredValue").intValue =
                requiredValue;

            gate.FindPropertyRelative("displayWhenLocked").boolValue =
                displayWhenLocked;

            SetStableId(
                gate.FindPropertyRelative("publicRequirementTextKey"),
                publicRequirementTextKey);

            SetStableId(
                gate.FindPropertyRelative("enabledNextNodeId"),
                enabledNextNodeId);

            SetStableId(
                gate.FindPropertyRelative("lockedNextNodeId"),
                lockedNextNodeId);
        }

        private static void BuildResponsibilityChoices(
            SerializedProperty choiceSets)
        {
            choiceSets.arraySize = 1;

            SerializedProperty set =
                choiceSets.GetArrayElementAtIndex(0);

            SetStableId(
                set.FindPropertyRelative("choiceSetId"),
                "SET_C01_RESP");

            SerializedProperty options =
                set.FindPropertyRelative("options");

            options.arraySize = 4;

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(0),
                "CHO_C01_RESP_A", "A",
                "TXT_C01_RESP_A",
                "JOB_ARTISAN",
                "N_C01_A_APPROACH");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(1),
                "CHO_C01_RESP_B", "B",
                "TXT_C01_RESP_B",
                "JOB_GUARDIAN",
                "N_C01_B_APPROACH");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(2),
                "CHO_C01_RESP_C", "C",
                "TXT_C01_RESP_C",
                "JOB_TRADER",
                "N_C01_C_APPROACH");

            SetResponsibilityOption(
                options.GetArrayElementAtIndex(3),
                "CHO_C01_RESP_D", "D",
                "TXT_C01_RESP_D",
                "JOB_MESSENGER",
                "N_C01_D_APPROACH");
        }

        private static void BuildStyleChoices(
            SerializedProperty styleSets)
        {
            styleSets.arraySize = 4;

            SetStyleChoiceSet(
                styleSets.GetArrayElementAtIndex(0),
                "SET_C01_A_STYLE_JP", "A",
                "AXIS_JP", 3,
                "CHO_C01_A_STYLE_J", "STYLE_J",
                "CHO_C01_A_STYLE_P", "STYLE_P",
                "N_C01_A_STYLE_RESULT");

            SetStyleChoiceSet(
                styleSets.GetArrayElementAtIndex(1),
                "SET_C01_B_STYLE_SN", "B",
                "AXIS_SN", 3,
                "CHO_C01_B_STYLE_S", "STYLE_S",
                "CHO_C01_B_STYLE_N", "STYLE_N",
                "N_C01_B_BASIC_GATE");

            SetStyleChoiceSet(
                styleSets.GetArrayElementAtIndex(2),
                "SET_C01_C_STYLE_JP", "C",
                "AXIS_JP", 3,
                "CHO_C01_C_STYLE_J", "STYLE_J",
                "CHO_C01_C_STYLE_P", "STYLE_P",
                "N_C01_C_EXECUTE");

            SetStyleChoiceSet(
                styleSets.GetArrayElementAtIndex(3),
                "SET_C01_D_STYLE_TF", "D",
                "AXIS_TF", 3,
                "CHO_C01_D_STYLE_T", "STYLE_T",
                "CHO_C01_D_STYLE_F", "STYLE_F",
                "N_C01_D_EXECUTE");
        }

        private static void SetStyleChoiceSet(
            SerializedProperty set,
            string setId,
            string branchId,
            string axis,
            int fitness,
            string leftChoiceId,
            string leftSide,
            string rightChoiceId,
            string rightSide,
            string nextNodeId)
        {
            SetStableId(
                set.FindPropertyRelative("choiceSetId"),
                setId);

            set.FindPropertyRelative("branchId").stringValue =
                branchId;

            SetStableId(
                set.FindPropertyRelative("axis"),
                axis);

            set.FindPropertyRelative("fitness").intValue =
                fitness;

            SetStyleOption(
                set.FindPropertyRelative("optionLeft"),
                leftChoiceId,
                leftSide,
                nextNodeId);

            SetStyleOption(
                set.FindPropertyRelative("optionRight"),
                rightChoiceId,
                rightSide,
                nextNodeId);
        }

        private static void SetStyleOption(
            SerializedProperty option,
            string choiceId,
            string side,
            string nextNodeId)
        {
            SetStableId(
                option.FindPropertyRelative("choiceId"),
                choiceId);

            SetStableId(
                option.FindPropertyRelative("displayTextKey"),
                "");

            SetStableId(
                option.FindPropertyRelative("actionDescriptionKey"),
                "");

            SetStableId(
                option.FindPropertyRelative("styleSide"),
                side);

            SetStableId(
                option.FindPropertyRelative("nextNodeId"),
                nextNodeId);
        }

        private static void BuildResultOperations(
            SerializedProperty operations)
        {
            operations.arraySize = 14;

            SetResultOperation(
                operations.GetArrayElementAtIndex(0),
                "OP_C01_A_ADD_JOB",
                "ADD_JOB_SELECTION",
                "JOB_ARTISAN", "",
                "EV_CORE_C01",
                "CHO_C01_RESP_A");

            SetResultOperation(
                operations.GetArrayElementAtIndex(1),
                "OP_C01_B_ADD_JOB",
                "ADD_JOB_SELECTION",
                "JOB_GUARDIAN", "",
                "EV_CORE_C01",
                "CHO_C01_RESP_B");

            SetResultOperation(
                operations.GetArrayElementAtIndex(2),
                "OP_C01_C_ADD_JOB",
                "ADD_JOB_SELECTION",
                "JOB_TRADER", "",
                "EV_CORE_C01",
                "CHO_C01_RESP_C");

            SetResultOperation(
                operations.GetArrayElementAtIndex(3),
                "OP_C01_D_ADD_JOB",
                "ADD_JOB_SELECTION",
                "JOB_MESSENGER", "",
                "EV_CORE_C01",
                "CHO_C01_RESP_D");

            SetStyleOperation(operations.GetArrayElementAtIndex(4),
                "OP_C01_A_STYLE_J",
                "CHO_C01_A_STYLE_J",
                "AXIS_JP", "STYLE_J");

            SetStyleOperation(operations.GetArrayElementAtIndex(5),
                "OP_C01_A_STYLE_P",
                "CHO_C01_A_STYLE_P",
                "AXIS_JP", "STYLE_P");

            SetStyleOperation(operations.GetArrayElementAtIndex(6),
                "OP_C01_B_STYLE_S",
                "CHO_C01_B_STYLE_S",
                "AXIS_SN", "STYLE_S");

            SetStyleOperation(operations.GetArrayElementAtIndex(7),
                "OP_C01_B_STYLE_N",
                "CHO_C01_B_STYLE_N",
                "AXIS_SN", "STYLE_N");

            SetStyleOperation(operations.GetArrayElementAtIndex(8),
                "OP_C01_C_STYLE_J",
                "CHO_C01_C_STYLE_J",
                "AXIS_JP", "STYLE_J");

            SetStyleOperation(operations.GetArrayElementAtIndex(9),
                "OP_C01_C_STYLE_P",
                "CHO_C01_C_STYLE_P",
                "AXIS_JP", "STYLE_P");

            SetStyleOperation(operations.GetArrayElementAtIndex(10),
                "OP_C01_D_STYLE_T",
                "CHO_C01_D_STYLE_T",
                "AXIS_TF", "STYLE_T");

            SetStyleOperation(operations.GetArrayElementAtIndex(11),
                "OP_C01_D_STYLE_F",
                "CHO_C01_D_STYLE_F",
                "AXIS_TF", "STYLE_F");

            SetResultOperation(
                operations.GetArrayElementAtIndex(12),
                "OP_C01_SET_LOCAL_NAME_MEMORY",
                "SET_MEMORY_TAG",
                "MEM_C01_NAME_RECOGNIZED_LOCAL",
                "true",
                "EV_CORE_C01",
                "");

            SetResultOperation(
                operations.GetArrayElementAtIndex(13),
                "OP_C01_SET_WATERWAY_RESPONSIBILITY",
                "SET_MEMORY_TAG",
                "MEM_C01_WATERWAY_RESPONSIBILITY",
                "true",
                "EV_CORE_C01",
                "");
        }

        private static void SetStyleOperation(
            SerializedProperty operation,
            string operationId,
            string choiceId,
            string axis,
            string side)
        {
            SetResultOperation(
                operation,
                operationId,
                "ADD_STYLE_OBSERVATION",
                axis,
                side,
                "EV_CORE_C01",
                choiceId);
        }

        private static void SetResultOperation(
            SerializedProperty operation,
            string operationId,
            string type,
            string key,
            string value,
            string sourceEventId,
            string sourceChoiceId)
        {
            SetStableId(
                operation.FindPropertyRelative("operationId"),
                operationId);

            SetStableId(
                operation.FindPropertyRelative("type"),
                type);

            SetStableId(
                operation.FindPropertyRelative("key"),
                key);

            operation.FindPropertyRelative("value").stringValue =
                value;

            SetStableId(
                operation.FindPropertyRelative("sourceEventId"),
                sourceEventId);

            SetStableId(
                operation.FindPropertyRelative("sourceChoiceId"),
                sourceChoiceId);
        }

        private static void SetNode(
            SerializedProperty node,
            string nodeId,
            string nodeType,
            string dialogueBlockId,
            string choiceSetId,
            string[] conditionRouteIds,
            string nextNodeId,
            string[] sceneCueIds,
            string[] resultOperationIds)
        {
            SetStableId(
                node.FindPropertyRelative("nodeId"),
                nodeId);

            SetStableId(
                node.FindPropertyRelative("nodeType"),
                nodeType);

            SetStableId(
                node.FindPropertyRelative("sceneLocationId"),
                "");

            SetStableId(
                node.FindPropertyRelative("dialogueBlockId"),
                dialogueBlockId);

            SetStableIdArray(
                node.FindPropertyRelative("sceneCueIds"),
                sceneCueIds);

            SetStableId(
                node.FindPropertyRelative("choiceSetId"),
                choiceSetId);

            SetStableIdArray(
                node.FindPropertyRelative("conditionRoutes"),
                conditionRouteIds);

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
            string displayTextKey,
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
                displayTextKey);

            SetStableId(
                option.FindPropertyRelative("jobId"),
                jobId);

            SetStableId(
                option.FindPropertyRelative("nextNodeId"),
                nextNodeId);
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
                stableIdProperty.FindPropertyRelative("value");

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

            for (int i = 0; i < values.Length; i++)
            {
                SetStableId(
                    arrayProperty.GetArrayElementAtIndex(i),
                    values[i]);
            }
        }

        private static int RepairBootstrapReferences(
            CoreEventDefinition canonicalAsset)
        {
            string[] guids =
                AssetDatabase.FindAssets(
                    "Bootstrap t:Scene");

            int repaired = 0;

            for (int g = 0; g < guids.Length; g++)
            {
                string scenePath =
                    AssetDatabase.GUIDToAssetPath(
                        guids[g]);

                if (!string.Equals(
                    Path.GetFileNameWithoutExtension(scenePath),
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

                int sceneRepaired = 0;

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (CoreEventRunner runner in
                        root.GetComponentsInChildren<CoreEventRunner>(true))
                    {
                        sceneRepaired +=
                            RepairReference(
                                runner,
                                canonicalAsset);
                    }

                    foreach (CoreEventDebugReader reader in
                        root.GetComponentsInChildren<CoreEventDebugReader>(true))
                    {
                        sceneRepaired +=
                            RepairReference(
                                reader,
                                canonicalAsset);
                    }
                }

                if (sceneRepaired > 0)
                {
                    EditorSceneManager.MarkSceneDirty(
                        scene);

                    EditorSceneManager.SaveScene(
                        scene);
                }

                repaired +=
                    sceneRepaired;

                if (!wasLoaded)
                {
                    EditorSceneManager.CloseScene(
                        scene,
                        true);
                }
            }

            return repaired;
        }

        private static int RepairReference(
            UnityEngine.Object component,
            CoreEventDefinition asset)
        {
            SerializedObject so =
                new SerializedObject(
                    component);

            SerializedProperty property =
                so.FindProperty("coreEvent");

            if (property == null ||
                property.objectReferenceValue == asset)
            {
                return 0;
            }

            property.objectReferenceValue =
                asset;

            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(
                component);

            return 1;
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_UDT3");
            EnsureFolder("Assets/_UDT3/Data");
            EnsureFolder("Assets/_UDT3/Data/CoreEvents");
        }

        private static void EnsureFolder(
            string path)
        {
            if (AssetDatabase.IsValidFolder(path))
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
                path.Substring(0, slash);

            string folder =
                path.Substring(slash + 1);

            EnsureFolder(
                parent);

            AssetDatabase.CreateFolder(
                parent,
                folder);
        }
    }
}
#endif
