#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class C01CoachmanRelationMemoryIntegrationDebugTools
    {
        private const string CoachmanId =
            "NPC_COACHMAN";

        private const string BlockId =
            "DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK";

        private static readonly string[] MemoryTags =
        {
            "MEM_NPC_COACHMAN_C01_ARTISAN",
            "MEM_NPC_COACHMAN_C01_GUARDIAN",
            "MEM_NPC_COACHMAN_C01_TRADER",
            "MEM_NPC_COACHMAN_C01_MESSENGER"
        };

        private static readonly string[] UnknownVariantIds =
        {
            "DLG_COACHMAN_C01_RM_ARTISAN_UNKNOWN",
            "DLG_COACHMAN_C01_RM_GUARDIAN_UNKNOWN",
            "DLG_COACHMAN_C01_RM_TRADER_UNKNOWN",
            "DLG_COACHMAN_C01_RM_MESSENGER_UNKNOWN"
        };

        private static readonly string[] KnownVariantIds =
        {
            "DLG_COACHMAN_C01_RM_ARTISAN_KNOWN",
            "DLG_COACHMAN_C01_RM_GUARDIAN_KNOWN",
            "DLG_COACHMAN_C01_RM_TRADER_KNOWN",
            "DLG_COACHMAN_C01_RM_MESSENGER_KNOWN"
        };

        private static readonly string[] BaseTexts =
        {
            "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자.",
            "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자.",
            "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자.",
            "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자."
        };

        [MenuItem("UDT3/Debug/Relation/U5-04 Auto Audit Gaius Relation + Memory Integration")]
        public static void AutoAudit()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            DialoguePresentationBlock block =
                runner.CoreEvent.FindDialoguePresentationBlock(
                    BlockId);

            if (block == null ||
                block.Variants.Count != 10)
            {
                Debug.LogError(
                    "[UDT3] U5-04 Integrated Dialogue Block Data를 찾지 못했습니다.");

                return;
            }

            // 1) Stage0 + no memory
            ResetFresh(
                runner);

            if (!ResolveExpected(
                    runner,
                    "DLG_COACHMAN_C01_RM_UNKNOWN_NONE",
                    "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."))
            {
                return;
            }

            // 2) Stage1 + no memory
            ResetFresh(
                runner);

            if (!runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    1) ||
                !ResolveExpected(
                    runner,
                    "DLG_COACHMAN_C01_RM_KNOWN_NONE",
                    "왔네, [PLAYER_NAME]. 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."))
            {
                Debug.LogError(
                    "[UDT3] U5-04 Stage1 No-Memory Variant 검증 실패");

                return;
            }

            // 3) Each C01 branch memory at Stage0 and Stage1.
            for (int i = 0;
                 i < MemoryTags.Length;
                 i++)
            {
                ResetFresh(
                    runner);

                if (!WriteMemory(
                        runner,
                        MemoryTags[i]) ||
                    !ResolveExpected(
                        runner,
                        UnknownVariantIds[i],
                        BaseTexts[i]))
                {
                    Debug.LogError(
                        $"[UDT3] U5-04 Stage0 + Memory 검증 실패 | Tag: {MemoryTags[i]}");

                    return;
                }

                if (!runner.RunState.RelationStates.SetStageForDebug(
                        CoachmanId,
                        1) ||
                    !ResolveExpected(
                        runner,
                        KnownVariantIds[i],
                        $"왔네, [PLAYER_NAME]. {BaseTexts[i]}"))
                {
                    Debug.LogError(
                        $"[UDT3] U5-04 Stage1 + Memory AND 검증 실패 | Tag: {MemoryTags[i]}");

                    return;
                }

                NPCRelationState relation =
                    runner.RunState.RelationStates.Find(
                        CoachmanId);

                if (relation == null ||
                    relation.Familiarity != 0 ||
                    relation.MemoryTags.Count != 1)
                {
                    Debug.LogError(
                        $"[UDT3] U5-04 Relation/Memory Guard 실패 | Tag: {MemoryTags[i]}");

                    return;
                }
            }

            // 4) Stage2/3 inherit the authored Stage1+ variant.
            if (!runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    2) ||
                !ResolveExpected(
                    runner,
                    KnownVariantIds[3],
                    $"왔네, [PLAYER_NAME]. {BaseTexts[3]}") ||
                !runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    3) ||
                !ResolveExpected(
                    runner,
                    KnownVariantIds[3],
                    $"왔네, [PLAYER_NAME]. {BaseTexts[3]}"))
            {
                Debug.LogError(
                    "[UDT3] U5-04 Stage2/3 Inheritance 검증 실패");

                return;
            }

            // Return to Stage1 for save roundtrip + GameView preview.
            if (!runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    1))
            {
                Debug.LogError(
                    "[UDT3] U5-04 Stage1 복귀 실패");

                return;
            }

            bool serialized =
                RunStateJsonSerializer.TrySerialize(
                    runner.RunState,
                    out string json,
                    false);

            RunState restored =
                null;

            bool roundTripOk =
                serialized &&
                RunStateJsonSerializer.TryDeserialize(
                    json,
                    out restored) &&
                restored != null &&
                restored.RelationStates.GetStageOrDefault(
                    CoachmanId) ==
                    1 &&
                restored.MemoryState.ContainsNpcMemoryTag(
                    CoachmanId,
                    MemoryTags[3]) &&
                restored.RelationStates.ContainsNpcMemoryTag(
                    CoachmanId,
                    MemoryTags[3]) &&
                ResolveExpected(
                    runner.CoreEvent,
                    restored,
                    KnownVariantIds[3],
                    $"왔네, [PLAYER_NAME]. {BaseTexts[3]}");

            if (!roundTripOk)
            {
                Debug.LogError(
                    "[UDT3] U5-04 Combined State JSON RoundTrip 실패");

                return;
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            bool previewReady =
                ui != null &&
                ui.SetDebugDialoguePreview(
                    BlockId,
                    "가이오 — 관계 + C01 기억 통합 Callback");

            string expectedRendered =
                $"왔네, 테스트. {BaseTexts[3]}";

            bool previewOk =
                previewReady &&
                ui.TryGetDebugDialoguePreviewState(
                    out string blockId,
                    out string variantId,
                    out _,
                    out int lineCount,
                    out string speaker,
                    out string text) &&
                blockId ==
                    BlockId &&
                variantId ==
                    KnownVariantIds[3] &&
                lineCount ==
                    1 &&
                speaker ==
                    "가이오" &&
                text ==
                    expectedRendered;

            if (!previewOk)
            {
                Debug.LogError(
                    "[UDT3] U5-04 GameView Integrated Preview 검증 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U5-04 Gaius Relation + Memory Integration | SameBlock: PASS | Stage0+NoMemory: PASS | Stage1+NoMemory: PASS | Stage0+BranchMemory: A/B/C/D PASS | Stage1+BranchMemory AND: A/B/C/D PASS | Stage2/3 InheritStage1+: PASS | FamiliarityUnchanged: 0 | MemoryMirror: PASS | JSONRoundTrip: PASS | GameView Stage1+Messenger: PASS | SaveVersion: {RunState.CurrentSaveVersion} | Gaius U5 Slice: COMPLETE | Phase U5 EXIT: BLOCKED_C02_JOANNA_PENDING");
        }

        [MenuItem("UDT3/Debug/Relation/U5-04 Show Stage0 + Messenger")]
        public static void ShowStage0Messenger()
        {
            ShowVisual(
                0,
                MemoryTags[3],
                "Stage0 + Messenger");
        }

        [MenuItem("UDT3/Debug/Relation/U5-04 Show Stage1 + Messenger")]
        public static void ShowStage1Messenger()
        {
            ShowVisual(
                1,
                MemoryTags[3],
                "Stage1 + Messenger");
        }

        [MenuItem("UDT3/Debug/Relation/U5-04 Show Stage1 + No Memory")]
        public static void ShowStage1NoMemory()
        {
            ShowVisual(
                1,
                "",
                "Stage1 + No Memory");
        }

        [MenuItem("UDT3/Debug/Relation/U5-04 Show Stage0 + No Memory")]
        public static void ShowStage0NoMemory()
        {
            ShowVisual(
                0,
                "",
                "Stage0 + No Memory");
        }

        private static void ShowVisual(
            int stage,
            string memoryTag,
            string label)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            ResetFresh(
                runner);

            if (stage > 0 &&
                !runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    stage))
            {
                Debug.LogError(
                    $"[UDT3] U5-04 Visual Stage 준비 실패 | Stage: {stage}");

                return;
            }

            if (!string.IsNullOrWhiteSpace(
                    memoryTag) &&
                !WriteMemory(
                    runner,
                    memoryTag))
            {
                Debug.LogError(
                    $"[UDT3] U5-04 Visual Memory 준비 실패 | Tag: {memoryTag}");

                return;
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            if (ui == null ||
                !ui.SetDebugDialoguePreview(
                    BlockId,
                    $"가이오 — 통합 Callback ({label})"))
            {
                Debug.LogError(
                    "[UDT3] U5-04 Visual Preview 준비 실패");

                return;
            }

            if (!DialoguePresentationResolver.TryResolveBlock(
                    runner.CoreEvent,
                    runner.RunState,
                    BlockId,
                    out _,
                    out DialoguePresentationVariant variant))
            {
                Debug.LogError(
                    "[UDT3] U5-04 Visual Variant Resolve 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] U5-04 VISUAL READY | Label: {label} | Stage: {stage} | Memory: {(string.IsNullOrWhiteSpace(memoryTag) ? "NONE" : memoryTag)} | Variant: {variant.VariantId}");
        }

        private static void ResetFresh(
            CoreEventRunner runner)
        {
            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();
        }

        private static bool WriteMemory(
            CoreEventRunner runner,
            string memoryTag)
        {
            return NpcMemoryStateWriter.TryEnsureTag(
                runner.RunState,
                new StableId(
                    "OP_DEBUG_U5_04_RELATION_MEMORY"),
                new StableId(
                    CoachmanId),
                new StableId(
                    memoryTag),
                null,
                out _,
                out _);
        }

        private static bool ResolveExpected(
            CoreEventRunner runner,
            string expectedVariantId,
            string expectedText)
        {
            return ResolveExpected(
                runner.CoreEvent,
                runner.RunState,
                expectedVariantId,
                expectedText);
        }

        private static bool ResolveExpected(
            CoreEventDefinition coreEvent,
            RunState runState,
            string expectedVariantId,
            string expectedText)
        {
            bool resolved =
                DialoguePresentationResolver.TryResolveBlock(
                    coreEvent,
                    runState,
                    BlockId,
                    out _,
                    out DialoguePresentationVariant variant);

            bool ok =
                resolved &&
                variant != null &&
                variant.VariantId.Value ==
                    expectedVariantId &&
                variant.Lines.Count ==
                    1 &&
                variant.Lines[0].SpeakerLabel ==
                    "가이오" &&
                variant.Lines[0].Text ==
                    expectedText;

            if (!ok)
            {
                Debug.LogError(
                    $"[UDT3] U5-04 Resolve Expected 실패 | ExpectedVariant: {expectedVariantId} | ExpectedText: {expectedText}");

                return false;
            }

            return true;
        }

        private static CoreEventRunner FindRunner()
        {
            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null ||
                runner.CoreEvent == null ||
                runner.RunState.MemoryState == null ||
                runner.RunState.RelationStates == null)
            {
                Debug.LogError(
                    "[UDT3] U5-04 Runner / RunState / Memory / RelationState를 찾지 못했습니다.");

                return null;
            }

            return runner;
        }
    }
}
#endif
