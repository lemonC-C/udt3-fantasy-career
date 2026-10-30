using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class MemoryTagGroup
    {
        [SerializeField] private StableId ownerId;

        [SerializeField] private List<StableId> memoryTags =
            new List<StableId>();

        public StableId OwnerId => ownerId;
        public IReadOnlyList<StableId> MemoryTags => memoryTags;

        public static MemoryTagGroup Create(
            string ownerId)
        {
            return new MemoryTagGroup
            {
                ownerId =
                    new StableId(
                        ownerId)
            };
        }

        public bool ContainsTag(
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

        public bool SetTag(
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
                FindTagIndex(
                    value);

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

        private int FindTagIndex(
            string tagId)
        {
            for (int i = 0;
                 i < memoryTags.Count;
                 i++)
            {
                if (memoryTags[i].Value ==
                    tagId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
