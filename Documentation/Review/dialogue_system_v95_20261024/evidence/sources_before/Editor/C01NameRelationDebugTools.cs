#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class C01NameRelationDebugTools
    {
        private const string CoachmanId =
            "NPC_COACHMAN";

        private const string NameNodeId =
            "N_C01_NAME_00";

        [MenuItem("UDT3/Debug/Relation/U5-01 Auto Test Gaius Name Variant")]
        public static void AutoTestGaiusNameVariant()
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

            RunState state =
                runner.RunState;

            CoreNode nameNode =
                runner.CoreEvent.FindNode(
                    NameNodeId);

            if (nameNode == null)
            {
                Debug.LogError(
                    "[UDT3] U5-01 Name Node를 찾지 못했습니다.");

                return;
            }

            bool stage0Resolved =
                DialoguePresentationResolver.TryResolve(
                    runner.CoreEvent,
                    state,
                    nameNode,
                    out _,
                    out DialoguePresentationVariant stage0Variant);

            bool stage0Ok =
                stage0Resolved &&
                stage0Variant != null &&
                stage0Variant.VariantId.Value ==
                    "DLG_C01_NAME_ASK_VARIANT";

            if (!state.RelationStates.SetStageForDebug(
                    CoachmanId,
                    1))
            {
                Debug.LogError(
                    "[UDT3] U5-01 Gaius Stage1 설정 실패");

                return;
            }

            bool stage1Resolved =
                DialoguePresentationResolver.TryResolve(
                    runner.CoreEvent,
                    state,
                    nameNode,
                    out _,
                    out DialoguePresentationVariant stage1Variant);

            bool stage1Ok =
                stage1Resolved &&
                stage1Variant != null &&
                stage1Variant.VariantId.Value ==
                    "DLG_C01_NAME_KNOWN_VARIANT";

            bool serialized =
                RunStateJsonSerializer.TrySerialize(
                    state,
                    out string json,
                    false);

            RunState restored =
                null;

            bool deserialized =
                serialized &&
                RunStateJsonSerializer.TryDeserialize(
                    json,
                    out restored);

            bool roundTripOk =
                deserialized &&
                restored != null &&
                restored.SaveVersion ==
                    RunState.CurrentSaveVersion &&
                restored.RelationStates != null &&
                restored.RelationStates.GetStageOrDefault(
                    CoachmanId) ==
                    1;

            DialoguePresentationVariant restoredVariant =
                null;

            bool restoredResolved =
                roundTripOk &&
                DialoguePresentationResolver.TryResolve(
                    runner.CoreEvent,
                    restored,
                    nameNode,
                    out _,
                    out restoredVariant);

            bool restoredVariantOk =
                restoredResolved &&
                restoredVariant != null &&
                restoredVariant.VariantId.Value ==
                    "DLG_C01_NAME_KNOWN_VARIANT";

            // Leave the live runtime at Stage1 + Name Beat so the user can
            // immediately see the KNOWN variant in the Game View.
            state.SetCurrentNodeId(
                NameNodeId);

            CoreEventMinimalUiController ui =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            bool uiOk =
                ui != null &&
                ui.TryGetCurrentDialogueState(
                    out string blockId,
                    out string variantId,
                    out _,
                    out int lineCount,
                    out string speaker,
                    out string text) &&
                blockId ==
                    "DLG_C01_NAME_BEAT" &&
                variantId ==
                    "DLG_C01_NAME_KNOWN_VARIANT" &&
                lineCount ==
                    3 &&
                speaker ==
                    "주민" &&
                text ==
                    "아까 같이 움직이던 친구, 이름이 뭐였지?";

            if (!stage0Ok ||
                !stage1Ok ||
                !roundTripOk ||
                !restoredVariantOk ||
                !uiOk)
            {
                Debug.LogError(
                    $"[UDT3] U5-01 Gaius Name Variant 검증 실패 | Stage0ASK: {stage0Ok} | Stage1KNOWN: {stage1Ok} | JSON: {roundTripOk} | RestoredVariant: {restoredVariantOk} | UI: {uiOk}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U5-01 Gaius Name Variant | Stage0: ASK | Stage1+: KNOWN | NAME_KNOWN=Stage1+ | JSON RoundTrip: PASS | GameView Known Variant: PASS | SaveVersion: {RunState.CurrentSaveVersion}");
        }

        [MenuItem("UDT3/Debug/Relation/U5-01 Show Name Beat Stage 0 ASK")]
        public static void ShowNameBeatStage0()
        {
            PrepareVisualNameBeat(
                0,
                "ASK");
        }

        [MenuItem("UDT3/Debug/Relation/U5-01 Show Name Beat Stage 1 KNOWN")]
        public static void ShowNameBeatStage1()
        {
            PrepareVisualNameBeat(
                1,
                "KNOWN");
        }

        [MenuItem("UDT3/Debug/Relation/U5-01 Set Gaius Stage 2")]
        public static void SetGaiusStage2()
        {
            SetStageOnly(
                2);
        }

        [MenuItem("UDT3/Debug/Relation/U5-01 Set Gaius Stage 3")]
        public static void SetGaiusStage3()
        {
            SetStageOnly(
                3);
        }

        private static void PrepareVisualNameBeat(
            int stage,
            string expectedLabel)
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

            RunState state =
                runner.RunState;

            if (!state.RelationStates.SetStageForDebug(
                    CoachmanId,
                    stage))
            {
                Debug.LogError(
                    $"[UDT3] U5-01 Visual Stage 설정 실패 | Stage: {stage}");

                return;
            }

            state.SetCurrentNodeId(
                NameNodeId);

            CoreNode node =
                runner.CoreEvent.FindNode(
                    NameNodeId);

            DialoguePresentationVariant variant =
                null;

            bool resolved =
                node != null &&
                DialoguePresentationResolver.TryResolve(
                    runner.CoreEvent,
                    state,
                    node,
                    out _,
                    out variant);

            string variantId =
                resolved &&
                variant != null
                    ? variant.VariantId.Value
                    : "<none>";

            Debug.Log(
                $"[UDT3] U5-01 VISUAL READY | GaiusStage: {stage} | Expected: {expectedLabel} | Variant: {variantId} | Node: {NameNodeId} | Game View에서 Name Beat 문구만 확인하세요.");
        }

        private static void SetStageOnly(
            int stage)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Play 상태에서 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                FindRunner();

            if (runner == null)
            {
                return;
            }

            bool set =
                runner.RunState.RelationStates.SetStageForDebug(
                    CoachmanId,
                    stage);

            if (!set)
            {
                Debug.LogError(
                    $"[UDT3] Gaius Stage 설정 실패 | Stage: {stage}");

                return;
            }

            Debug.Log(
                $"[UDT3] Relation Debug Stage Set | NPC: {CoachmanId} | Stage: {stage}");
        }

        private static CoreEventRunner FindRunner()
        {
            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null ||
                runner.CoreEvent == null ||
                runner.RunState.RelationStates == null)
            {
                Debug.LogError(
                    "[UDT3] U5-01 Runner / RunState / RelationStates를 찾지 못했습니다.");

                return null;
            }

            return runner;
        }
    }
}
#endif
