using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    /// <summary>
    /// Minimal U5 implementation of the LOCKED NPC relationship state.
    ///
    /// U5-01 actively uses npcId / familiarity / stage.
    /// The remaining collections are stored now so the Save boundary follows
    /// the current relationship contract without inventing scoring rules.
    ///
    /// PromiseState's final payload shape is not locked yet, so U5-01 does
    /// not invent a promiseStates field.
    /// </summary>
    [Serializable]
    public class NPCRelationState
    {
        [SerializeField] private StableId npcId;

        [Header("Familiarity / Trust")]
        [SerializeField] private int familiarity;
        [SerializeField] private List<StableId> trustEvidenceIds =
            new List<StableId>();
        [SerializeField] private int stage;

        [Header("Memory / Unlock")]
        [SerializeField] private List<StableId> memoryTags =
            new List<StableId>();
        [SerializeField] private List<StableId> completedPersonalEventIds =
            new List<StableId>();
        [SerializeField] private List<StableId> unlockedRewardIds =
            new List<StableId>();

        [Header("Interaction Tracking")]
        [SerializeField] private int visitCountThisHalfMonth;
        [SerializeField] private int lastMeaningfulInteractionIndex = -1;

        public StableId NpcId => npcId;
        public bool CanAddFamiliarity(int amount) => amount >= 0 && familiarity >= 0 && familiarity <= int.MaxValue - amount;
        public bool TryAddFamiliarity(int amount, int interactionIndex)
        {
            if (!CanAddFamiliarity(amount) || interactionIndex < 0) return false;
            familiarity += amount;
            lastMeaningfulInteractionIndex = interactionIndex;
            // Familiarity alone never grants Trust, a relationship Stage or a Job.
            return true;
        }
        // The caller must atomically persist its unique completion receipt with this increment.
        // Unscheduled meetings do not consume the first calendar activity's interaction index.
        public bool TryRecordUnscheduledInteraction()
        {
            if(!CanAddFamiliarity(1))return false;
            familiarity++;return true;
        }
        public bool CanRecordInteraction(int index) => index >= 0 && (lastMeaningfulInteractionIndex >= index || CanAddFamiliarity(1));
        public bool TryRecordInteraction(int index)
        {
            if(!CanRecordInteraction(index))return false;
            if(lastMeaningfulInteractionIndex >= index)return true;
            familiarity++;lastMeaningfulInteractionIndex=index;return true;
        }
        public int Familiarity => familiarity;
        // A zero-slot handover is not the current calendar activity or another ordinary visit.
        // Preserve legacy over-cap familiarity; never reduce it or forge its interaction index.
        public bool TryAddCappedUnscheduledFamiliarity(int amount, out int before, out int actualDelta)
        {
            before = familiarity;
            actualDelta = 0;
            if (amount < 0 || familiarity < 0) return false;
            actualDelta = Math.Min(amount, Math.Max(0, 100 - familiarity));
            familiarity += actualDelta;
            return true;
        }
        public IReadOnlyList<StableId> TrustEvidenceIds => trustEvidenceIds;
        public int Stage => stage;
        public IReadOnlyList<StableId> MemoryTags => memoryTags;
        public IReadOnlyList<StableId> CompletedPersonalEventIds => completedPersonalEventIds;
        public IReadOnlyList<StableId> UnlockedRewardIds => unlockedRewardIds;
        public int VisitCountThisHalfMonth => visitCountThisHalfMonth;
        public int LastMeaningfulInteractionIndex => lastMeaningfulInteractionIndex;

        public static NPCRelationState Create(
            string npcId)
        {
            return new NPCRelationState
            {
                npcId =
                    new StableId(
                        npcId),
                familiarity = 0,
                stage = 0,
                visitCountThisHalfMonth = 0,
                lastMeaningfulInteractionIndex = -1
            };
        }

        public bool ContainsMemoryTag(
            string tagId)
        {
            if (string.IsNullOrWhiteSpace(
                    tagId))
            {
                return false;
            }

            for (int i = 0;
                 i < memoryTags.Count;
                 i++)
            {
                if (memoryTags[i].Value ==
                    tagId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SetMemoryTag(
            StableId tagId,
            bool enabled,
            out string resultCode)
        {
            string value =
                tagId.Value;

            if (string.IsNullOrWhiteSpace(
                    value))
            {
                resultCode =
                    MemoryState.SetResultAlreadyAbsent;

                return false;
            }

            int existingIndex =
                -1;

            for (int i = 0;
                 i < memoryTags.Count;
                 i++)
            {
                if (memoryTags[i].Value ==
                    value)
                {
                    existingIndex =
                        i;

                    break;
                }
            }

            if (enabled)
            {
                if (existingIndex >= 0)
                {
                    resultCode =
                        MemoryState.SetResultAlreadySet;

                    return false;
                }

                memoryTags.Add(
                    new StableId(
                        value));

                resultCode =
                    MemoryState.SetResultAdded;

                return true;
            }

            if (existingIndex < 0)
            {
                resultCode =
                    MemoryState.SetResultAlreadyAbsent;

                return false;
            }

            memoryTags.RemoveAt(
                existingIndex);

            resultCode =
                MemoryState.SetResultRemoved;

            return true;
        }

        public bool SetStageForDebug(
            int newStage)
        {
            if (newStage < 0 ||
                newStage > 3)
            {
                return false;
            }

            stage =
                newStage;

            return true;
        }
    }
}
