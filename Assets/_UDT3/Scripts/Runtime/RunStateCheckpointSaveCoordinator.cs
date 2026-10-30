using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// U2 checkpoint persistence coordinator.
    ///
    /// A checkpoint is written only after a player decision has been
    /// fully reflected in RunState and the runner has moved to the
    /// confirmed resume node.
    /// </summary>
    public static class RunStateCheckpointSaveCoordinator
    {
        public const string ReasonResponsibilityConfirmed =
            "RESPONSIBILITY_CONFIRMED";

        public const string ReasonStyleConfirmed =
            "STYLE_CONFIRMED";

        public const string ReasonStatBasicConfirmed =
            "STAT_BASIC_CONFIRMED";

        public const string ReasonStatDeepConfirmed =
            "STAT_DEEP_CONFIRMED";

        public const string ReasonStatContinueConfirmed =
            "STAT_CONTINUE_CONFIRMED";

        public const string ReasonEventCompleted =
            "EVENT_COMPLETED";

        public const string ReasonEventHandoff =
            "EVENT_HANDOFF";

        public static bool TrySaveCheckpoint(
            RunState runState,
            string reason,
            Object logContext,
            out long bytesWritten)
        {
            bytesWritten = 0;

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] Checkpoint Save 실패 | RunState가 null입니다.",
                    logContext);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                reason))
            {
                Debug.LogError(
                    "[UDT3] Checkpoint Save 실패 | Reason이 비어 있습니다.",
                    logContext);

                return false;
            }

            string path =
                RunStateFileStore.GetDebugSavePath();

            bool saved =
                RunStateFileStore.TrySave(
                    runState,
                    path,
                    out bytesWritten);

            if (!saved)
            {
                Debug.LogError(
                    $"[UDT3] Checkpoint Save FAIL | Reason: {reason} | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId}",
                    logContext);

                return false;
            }

            Debug.Log(
                $"[UDT3] Checkpoint Save PASS | Reason: {reason} | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | Resp: {runState.ActiveCoreEventState.ChosenResponsibilityId} | Job: {runState.ActiveCoreEventState.PrimaryJobId} | Style: {runState.ActiveCoreEventState.ChosenStyleChoiceId} | Depth: {runState.ActiveCoreEventState.StatDepthReached} | ResultNode: {runState.ActiveCoreEventState.ResultNodeId} | Bytes: {bytesWritten}",
                logContext);

            return true;
        }
    }
}
