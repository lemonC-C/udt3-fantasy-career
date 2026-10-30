#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class C02FoundationImportDebugTools
    {
        [MenuItem("UDT3/Debug/C02/Auto Audit C02-01 Foundation Import")]
        public static void AutoAuditC02FoundationImport()
        {
            CoreEventDefinition c02 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C02TestDataBuilder.AssetPath);

            CoreEventDefinition c01 =
                AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                    C02TestDataBuilder.C01AssetPath);

            if (c02 == null ||
                c01 == null)
            {
                Debug.LogError(
                    "[UDT3] C02-01 Audit에 필요한 C01/C02 asset이 없습니다.");

                return;
            }

            if (!C02TestDataBuilder.ValidateFoundationAsset(
                    c02,
                    true))
            {
                return;
            }

            RunState openingState =
                RunState.CreateDebugInitialState(
                    "EV_CORE_C02",
                    "N_C02_OPEN_00");

            bool resumeContractOk =
                CoreEventResumeValidator.TryValidate(
                    c02,
                    openingState,
                    out CoreNode resumeNode,
                    out string resumeReason) &&
                resumeNode != null &&
                resumeNode.NodeId.Value ==
                    "N_C02_OPEN_00";

            if (!resumeContractOk)
            {
                Debug.LogError(
                    $"[UDT3] C02-01 Common Resume Contract FAIL | Reason: {resumeReason}");

                return;
            }

            RunState prerequisiteState =
                RunState.CreateDebugInitialState(
                    "EV_CORE_C02",
                    "N_C02_OPEN_00");

            bool c01Marked =
                prerequisiteState.EventStates.TryMarkCompleted(
                    new StableId(
                        "EV_CORE_C01"),
                    out string markResult);

            bool prerequisiteOk =
                c01Marked &&
                markResult ==
                    EventStateStore.MarkResultAdded &&
                CorePrerequisiteEvaluator.IsEventCompleted(
                    prerequisiteState,
                    "EV_CORE_C01") &&
                CorePrerequisiteEvaluator.IsEventNotCompleted(
                    prerequisiteState,
                    "EV_CORE_C02");

            if (!prerequisiteOk)
            {
                Debug.LogError(
                    "[UDT3] C02-01 C01 prerequisite evaluator FAIL");

                return;
            }

            ResponsibilityChoiceSet responsibility =
                c02.FindResponsibilityChoiceSet(
                    "SET_C02_RESP");

            bool presentationOk =
                responsibility != null &&
                responsibility.Options.Count ==
                    4 &&
                PresentationTextResolver.Resolve(
                    c02,
                    "CHO_C02_RESP_A") ==
                    "흔들리는 선반을 다시 믿고 쓸 수 있게 한다" &&
                PresentationTextResolver.Resolve(
                    c02,
                    "CHO_C02_RESP_D") ==
                    "눅눅한 뒤쪽도 쓸 수 있게 높임 보관 방식을 새로 만든다";

            if (!presentationOk)
            {
                Debug.LogError(
                    "[UDT3] C02-01 Responsibility Presentation resolver FAIL");

                return;
            }

            bool bootstrapOk =
                C02TestDataBuilder.ValidateBootstrapStillPointsToC01(
                    out int runnerC01Refs,
                    out int runnerC02Refs,
                    out int readerC01Refs,
                    out int readerC02Refs);

            if (!bootstrapOk)
            {
                Debug.LogError(
                    $"[UDT3] C02-01 Bootstrap Guard FAIL | Runner C01={runnerC01Refs}, C02={runnerC02Refs} | Reader C01={readerC01Refs}, C02={readerC02Refs}");

                return;
            }

            bool c01Untouched =
                c01.EventId.Value ==
                    "EV_CORE_C01" &&
                c01.CoreOrder ==
                    1 &&
                c01.OpeningNodeId.Value ==
                    "N_C01_OPEN_00";

            if (!c01Untouched)
            {
                Debug.LogError(
                    "[UDT3] C02-01 C01 Regression Guard FAIL");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | C02-01 Foundation Import | EV_CORE_C02: READY | OpeningGraph: 5/5 | Responsibility: 4/4 | BranchAnchors: 8/8 | ReconvergeAnchor: PASS | ErasedMarkCueRef: PASS | ForbiddenDiscoveryWrites: ABSENT | ResumeContractAtOpening: PASS | C01PrerequisiteEvaluator: PASS | PresentationResolver: PASS | BootstrapStillC01: PASS | RunnerRefs C01/C02={runnerC01Refs}/{runnerC02Refs} | ReaderRefs C01/C02={readerC01Refs}/{readerC02Refs} | ProtectedUnresolved: Style4 + PostStyleGraph + Completion | C01Regression: PASS");
        }
    }
}
#endif
