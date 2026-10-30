#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class C01CoachmanMemoryCallbackDebugTools
    {
        private const string CoachmanId =
            "NPC_COACHMAN";

        private const string CallbackBlockId =
            "DLG_COACHMAN_C01_HISTORY_CALLBACK";

        private static readonly string[] MemoryTags =
        {
            "MEM_NPC_COACHMAN_C01_ARTISAN",
            "MEM_NPC_COACHMAN_C01_GUARDIAN",
            "MEM_NPC_COACHMAN_C01_TRADER",
            "MEM_NPC_COACHMAN_C01_MESSENGER"
        };

        private static readonly string[] VariantIds =
        {
            "DLG_COACHMAN_C01_CALLBACK_ARTISAN",
            "DLG_COACHMAN_C01_CALLBACK_GUARDIAN",
            "DLG_COACHMAN_C01_CALLBACK_TRADER",
            "DLG_COACHMAN_C01_CALLBACK_MESSENGER"
        };

        private static readonly string[] FirstLines =
        {
            "지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자.",
            "지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자.",
            "지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자.",
            "지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자."
        };

        [MenuItem("UDT3/Debug/Relation/U5-03 Auto Test Gaius Memory Callback")]
        public static void AutoTestGaiusMemoryCallback()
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

            DialoguePresentationBlock callbackBlock =
                runner.CoreEvent.FindDialoguePresentationBlock(
                    CallbackBlockId);

            if (callbackBlock == null ||
                callbackBlock.Variants.Count != 5)
            {
                Debug.LogError(
                    "[UDT3] U5-03 Callback Block Data를 찾지 못했습니다.");

                return;
            }

            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();

            if (!ResolveExpected(
                    runner,
                    "DLG_COACHMAN_C01_CALLBACK_NONE",
                    "오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼."))
            {
                Debug.LogError(
                    "[UDT3] U5-03 No-Memory fallback 검증 실패");

                return;
            }

            for (int i = 0;
                 i < MemoryTags.Length;
                 i++)
            {
                RunStateFileStore.TryDeleteDebugSave();
                runner.DebugResetRuntimeSessionForResumeTest();

                bool wrote =
                    NpcMemoryStateWriter.TryEnsureTag(
                        runner.RunState,
                        new StableId(
                            "OP_DEBUG_U5_03_MEMORY_CALLBACK"),
                        new StableId(
                            CoachmanId),
                        new StableId(
                            MemoryTags[i]),
                        null,
                        out _,
                        out _);

                if (!wrote ||
                    !ResolveExpected(
                        runner,
                        VariantIds[i],
                        FirstLines[i]))
                {
                    Debug.LogError(
                        $"[UDT3] U5-03 Memory Callback 검증 실패 | Tag: {MemoryTags[i]} | ExpectedVariant: {VariantIds[i]}");

                    return;
                }

                if (runner.RunState.RelationStates.GetStageOrDefault(
                        CoachmanId) != 0 ||
                    runner.RunState.RelationStates.GetFamiliarityOrDefault(
                        CoachmanId) != 0)
                {
                    Debug.LogError(
                        $"[UDT3] U5-03 Callback 테스트가 Relation 수치를 변경했습니다. | Tag: {MemoryTags[i]}");

                    return;
                }
            }

            // Leave Messenger memory active and show it in the actual Game View.
            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            bool previewReady =
                ui != null &&
                ui.SetDebugDialoguePreview(
                    CallbackBlockId,
                    "가이오 — C01 기억 Callback");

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
                    CallbackBlockId &&
                variantId ==
                    "DLG_COACHMAN_C01_CALLBACK_MESSENGER" &&
                lineCount ==
                    1 &&
                speaker ==
                    "가이오" &&
                text ==
                    FirstLines[3];

            if (!previewOk)
            {
                Debug.LogError(
                    "[UDT3] U5-03 GameView Callback Preview 검증 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U5-03 Gaius Memory Callback | NoMemory: FALLBACK | Artisan: PASS | Guardian: PASS | Trader: PASS | Messenger: PASS | NPC_MEMORY_TAG Mirror Condition: PASS | FamiliarityUnchanged: 0 | StageUnchanged: 0 | GameView Messenger Preview: PASS | SaveVersion: {RunState.CurrentSaveVersion}");
        }

        [MenuItem("UDT3/Debug/Relation/U5-03 Show Callback No Memory")]
        public static void ShowNoMemory()
        {
            ShowVisual(
                "",
                "No Memory");
        }

        [MenuItem("UDT3/Debug/Relation/U5-03 Show Callback Artisan")]
        public static void ShowArtisan()
        {
            ShowVisual(
                MemoryTags[0],
                "Artisan");
        }

        [MenuItem("UDT3/Debug/Relation/U5-03 Show Callback Guardian")]
        public static void ShowGuardian()
        {
            ShowVisual(
                MemoryTags[1],
                "Guardian");
        }

        [MenuItem("UDT3/Debug/Relation/U5-03 Show Callback Trader")]
        public static void ShowTrader()
        {
            ShowVisual(
                MemoryTags[2],
                "Trader");
        }

        [MenuItem("UDT3/Debug/Relation/U5-03 Show Callback Messenger")]
        public static void ShowMessenger()
        {
            ShowVisual(
                MemoryTags[3],
                "Messenger");
        }

        private static void ShowVisual(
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

            RunStateFileStore.TryDeleteDebugSave();
            runner.DebugResetRuntimeSessionForResumeTest();

            if (!string.IsNullOrWhiteSpace(
                    memoryTag))
            {
                bool wrote =
                    NpcMemoryStateWriter.TryEnsureTag(
                        runner.RunState,
                        new StableId(
                            "OP_DEBUG_U5_03_MEMORY_CALLBACK"),
                        new StableId(
                            CoachmanId),
                        new StableId(
                            memoryTag),
                        null,
                        out _,
                        out _);

                if (!wrote)
                {
                    Debug.LogError(
                        $"[UDT3] U5-03 Visual Memory 준비 실패 | Tag: {memoryTag}");

                    return;
                }
            }

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            if (ui == null ||
                !ui.SetDebugDialoguePreview(
                    CallbackBlockId,
                    $"가이오 — C01 기억 Callback ({label})"))
            {
                Debug.LogError(
                    "[UDT3] U5-03 Visual Preview 준비 실패");

                return;
            }

            if (!DialoguePresentationResolver.TryResolveBlock(
                    runner.CoreEvent,
                    runner.RunState,
                    CallbackBlockId,
                    out _,
                    out DialoguePresentationVariant variant))
            {
                Debug.LogError(
                    "[UDT3] U5-03 Visual Variant Resolve 실패");

                return;
            }

            Debug.Log(
                $"[UDT3] U5-03 VISUAL READY | Label: {label} | Memory: {(string.IsNullOrWhiteSpace(memoryTag) ? "NONE" : memoryTag)} | Variant: {variant.VariantId} | GaiusStage: {runner.RunState.RelationStates.GetStageOrDefault(CoachmanId)} | Game View 문구를 확인하세요.");
        }

        private static bool ResolveExpected(
            CoreEventRunner runner,
            string expectedVariantId,
            string expectedText)
        {
            bool resolved =
                DialoguePresentationResolver.TryResolveBlock(
                    runner.CoreEvent,
                    runner.RunState,
                    CallbackBlockId,
                    out _,
                    out DialoguePresentationVariant variant);

            return resolved &&
                   variant != null &&
                   variant.VariantId.Value ==
                       expectedVariantId &&
                   variant.Lines.Count ==
                       1 &&
                   variant.Lines[0].SpeakerLabel ==
                       "가이오" &&
                   variant.Lines[0].Text ==
                       expectedText;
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
                    "[UDT3] U5-03 Runner / RunState / Memory / RelationState를 찾지 못했습니다.");

                return null;
            }

            return runner;
        }
    }
}
#endif
