using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    /// <summary>
    /// U2 active-Core progress staging.
    ///
    /// LOCKED save semantics require responsibility/style confirmation and
    /// stat progress to survive before EventMemoryRecord is committed.
    ///
    /// This class stores those meanings without claiming to be the final
    /// RunState.eventStates schema. That final container name/shape is not
    /// currently LOCKED in the design documents.
    /// </summary>
    [Serializable]
    public class ActiveCoreEventState
    {
        [SerializeField] private StableId eventId;

        [Header("Confirmed Responsibility")]
        [SerializeField] private StableId chosenResponsibilityId;
        [SerializeField] private StableId primaryJobId;

        [Header("Confirmed Primary Style")]
        [SerializeField] private StableId chosenStyleChoiceId;
        [SerializeField] private StableId styleAxis;
        [SerializeField] private StableId styleSide;

        [Header("Confirmed Stat Depth")]
        [SerializeField] private StableId statDepthReached;
        [SerializeField] private StableId statIdUsed;

        [Header("Last Branch Result Node")]
        [SerializeField] private StableId resultNodeId;

        public StableId EventId => eventId;
        public StableId ChosenResponsibilityId => chosenResponsibilityId;
        public StableId PrimaryJobId => primaryJobId;
        public StableId ChosenStyleChoiceId => chosenStyleChoiceId;
        public StableId StyleAxis => styleAxis;
        public StableId StyleSide => styleSide;
        public StableId StatDepthReached => statDepthReached;
        public StableId StatIdUsed => statIdUsed;
        public StableId ResultNodeId => resultNodeId;

        public static ActiveCoreEventState Create(
            string eventId)
        {
            return new ActiveCoreEventState
            {
                eventId = new StableId(eventId),
                chosenResponsibilityId = new StableId(""),
                primaryJobId = new StableId(""),
                chosenStyleChoiceId = new StableId(""),
                styleAxis = new StableId(""),
                styleSide = new StableId(""),
                statDepthReached = new StableId("NONE"),
                statIdUsed = new StableId(""),
                resultNodeId = new StableId("")
            };
        }

        public void RecordResponsibility(
            StableId responsibilityChoiceId)
        {
            chosenResponsibilityId =
                new StableId(
                    responsibilityChoiceId.Value);
        }

        public void RecordPrimaryJob(
            StableId jobId)
        {
            primaryJobId =
                new StableId(
                    jobId.Value);
        }

        public void RecordStyle(
            StableId styleChoiceId,
            StableId axis,
            StableId side)
        {
            chosenStyleChoiceId =
                new StableId(
                    styleChoiceId.Value);

            styleAxis =
                new StableId(
                    axis.Value);

            styleSide =
                new StableId(
                    side.Value);
        }

        public void RecordStatDepth(
            StableId stage,
            StableId statId)
        {
            string stageValue =
                stage.Value;

            if (stageValue == "DEEP")
            {
                statDepthReached =
                    new StableId("DEEP");

                statIdUsed =
                    new StableId(statId.Value);

                return;
            }

            if (stageValue == "BASIC" &&
                statDepthReached.Value != "DEEP")
            {
                statDepthReached =
                    new StableId("BASIC");

                statIdUsed =
                    new StableId(statId.Value);
            }
        }

        public void RecordResultNode(
            StableId nodeId)
        {
            resultNodeId =
                new StableId(
                    nodeId.Value);
        }
    }
}
