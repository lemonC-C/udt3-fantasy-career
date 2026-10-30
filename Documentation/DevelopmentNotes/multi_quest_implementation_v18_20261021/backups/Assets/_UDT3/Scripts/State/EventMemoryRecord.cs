using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class EventMemoryRecord
    {
        [SerializeField] private StableId eventId;
        [SerializeField] private int coreOrder;

        [SerializeField] private StableId chosenResponsibilityId;
        [SerializeField] private StableId primaryJobId;

        [SerializeField] private StableId chosenStyleChoiceId;
        [SerializeField] private StableId styleAxis;
        [SerializeField] private StableId styleSide;

        [SerializeField] private StableId statDepthReached;
        [SerializeField] private StableId statIdUsed;
        [SerializeField] private StableId statVariantId;

        [SerializeField] private StableId resultStateId;

        [SerializeField] private List<StableId> notableMemoryTags =
            new List<StableId>();

        [SerializeField] private List<StableId> storyRevealIds =
            new List<StableId>();

        [SerializeField] private int completedAtHalfMonthIndex;

        public StableId EventId => eventId;
        public int CoreOrder => coreOrder;
        public StableId ChosenResponsibilityId => chosenResponsibilityId;
        public StableId PrimaryJobId => primaryJobId;
        public StableId ChosenStyleChoiceId => chosenStyleChoiceId;
        public StableId StyleAxis => styleAxis;
        public StableId StyleSide => styleSide;
        public StableId StatDepthReached => statDepthReached;
        public StableId StatIdUsed => statIdUsed;
        public StableId StatVariantId => statVariantId;
        public StableId ResultStateId => resultStateId;
        public IReadOnlyList<StableId> NotableMemoryTags => notableMemoryTags;
        public IReadOnlyList<StableId> StoryRevealIds => storyRevealIds;
        public int CompletedAtHalfMonthIndex => completedAtHalfMonthIndex;

        public EventMemoryRecord(
            StableId eventId,
            int coreOrder,
            StableId chosenResponsibilityId,
            StableId primaryJobId,
            StableId chosenStyleChoiceId,
            StableId styleAxis,
            StableId styleSide,
            StableId statDepthReached,
            StableId statIdUsed,
            StableId statVariantId,
            StableId resultStateId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            int completedAtHalfMonthIndex)
        {
            this.eventId =
                CopyId(eventId);

            this.coreOrder =
                coreOrder;

            this.chosenResponsibilityId =
                CopyId(chosenResponsibilityId);

            this.primaryJobId =
                CopyId(primaryJobId);

            this.chosenStyleChoiceId =
                CopyId(chosenStyleChoiceId);

            this.styleAxis =
                CopyId(styleAxis);

            this.styleSide =
                CopyId(styleSide);

            this.statDepthReached =
                CopyId(statDepthReached);

            this.statIdUsed =
                CopyId(statIdUsed);

            this.statVariantId =
                CopyId(statVariantId);

            this.resultStateId =
                CopyId(resultStateId);

            this.notableMemoryTags =
                CopyIds(notableMemoryTags);

            this.storyRevealIds =
                CopyIds(storyRevealIds);

            this.completedAtHalfMonthIndex =
                completedAtHalfMonthIndex;
        }

        private static StableId CopyId(
            StableId source)
        {
            return new StableId(
                source.Value ?? "");
        }

        private static List<StableId> CopyIds(
            IEnumerable<StableId> source)
        {
            List<StableId> result =
                new List<StableId>();

            if (source == null)
            {
                return result;
            }

            foreach (StableId id in source)
            {
                result.Add(
                    CopyId(id));
            }

            return result;
        }
    }
}
