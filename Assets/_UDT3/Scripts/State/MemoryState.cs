using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public partial class MemoryState
    {
        public const string SetResultAdded = "ADDED";
        public const string SetResultAlreadySet = "ALREADY_SET";
        public const string SetResultRemoved = "REMOVED";
        public const string SetResultAlreadyAbsent = "ALREADY_ABSENT";
        public const string EventMemoryResultAdded = "ADDED";
        public const string EventMemoryResultAlreadyExists = "EVENT_ALREADY_EXISTS";

        [SerializeField] private List<StableId> globalTags =
            new List<StableId>();

        [SerializeField] private List<EventMemoryRecord> eventMemoryRecords =
            new List<EventMemoryRecord>();

        [SerializeField] private List<MemoryTagGroup> npcMemoryTagsByNpc =
            new List<MemoryTagGroup>();

        [SerializeField] private List<MemoryTagGroup> friendMemoryTagsByFriend =
            new List<MemoryTagGroup>();

        [SerializeField] private List<StableId> callbackConsumedIds =
            new List<StableId>();

        public IReadOnlyList<StableId> GlobalTags => globalTags;
        public IReadOnlyList<EventMemoryRecord> EventMemoryRecords => eventMemoryRecords;
        public IReadOnlyList<MemoryTagGroup> NpcMemoryTagsByNpc => npcMemoryTagsByNpc;
        public IReadOnlyList<MemoryTagGroup> FriendMemoryTagsByFriend => friendMemoryTagsByFriend;
        public IReadOnlyList<StableId> CallbackConsumedIds => callbackConsumedIds;

        public static MemoryState CreateEmpty()
        {
            return new MemoryState();
        }

        public bool ContainsGlobalTag(
            string tagId)
        {
            if (string.IsNullOrWhiteSpace(tagId))
            {
                return false;
            }

            for (int i = 0;
                 i < globalTags.Count;
                 i++)
            {
                if (globalTags[i].Value ==
                    tagId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SetGlobalTag(
            StableId tagId,
            bool enabled,
            out string resultCode)
        {
            string value =
                tagId.Value;

            if (string.IsNullOrWhiteSpace(value))
            {
                resultCode =
                    SetResultAlreadyAbsent;

                return false;
            }

            int existingIndex =
                FindGlobalTagIndex(
                    value);

            if (enabled)
            {
                if (existingIndex >= 0)
                {
                    resultCode =
                        SetResultAlreadySet;

                    return false;
                }

                globalTags.Add(
                    new StableId(value));

                resultCode =
                    SetResultAdded;

                return true;
            }

            if (existingIndex < 0)
            {
                resultCode =
                    SetResultAlreadyAbsent;

                return false;
            }

            globalTags.RemoveAt(
                existingIndex);

            resultCode =
                SetResultRemoved;

            return true;
        }

        public MemoryTagGroup FindNpcMemoryTagGroup(
            string npcId)
        {
            if (string.IsNullOrWhiteSpace(
                    npcId))
            {
                return null;
            }

            for (int i = 0;
                 i < npcMemoryTagsByNpc.Count;
                 i++)
            {
                MemoryTagGroup group =
                    npcMemoryTagsByNpc[i];

                if (group != null &&
                    group.OwnerId.Value ==
                    npcId)
                {
                    return group;
                }
            }

            return null;
        }

        public bool ContainsNpcMemoryTag(
            string npcId,
            string tagId)
        {
            MemoryTagGroup group =
                FindNpcMemoryTagGroup(
                    npcId);

            return group != null &&
                   group.ContainsTag(
                       tagId);
        }

        public int GetNpcMemoryTagCount(
            string npcId)
        {
            MemoryTagGroup group =
                FindNpcMemoryTagGroup(
                    npcId);

            return group == null
                ? 0
                : group.MemoryTags.Count;
        }

        public bool SetNpcMemoryTag(
            StableId npcId,
            StableId tagId,
            bool enabled,
            out string resultCode)
        {
            string owner =
                npcId.Value;

            if (string.IsNullOrWhiteSpace(
                    owner))
            {
                resultCode =
                    SetResultAlreadyAbsent;

                return false;
            }

            MemoryTagGroup group =
                FindNpcMemoryTagGroup(
                    owner);

            if (group == null)
            {
                if (!enabled)
                {
                    resultCode =
                        SetResultAlreadyAbsent;

                    return false;
                }

                group =
                    MemoryTagGroup.Create(
                        owner);

                npcMemoryTagsByNpc.Add(
                    group);
            }

            bool changed =
                group.SetTag(
                    tagId,
                    enabled,
                    out resultCode);

            if (!enabled &&
                group.MemoryTags.Count == 0)
            {
                npcMemoryTagsByNpc.Remove(
                    group);
            }

            return changed;
        }

        public bool TryAddEventMemoryRecord(
            EventMemoryRecord record,
            out string resultCode)
        {
            if (record == null)
            {
                resultCode =
                    EventMemoryResultAlreadyExists;

                return false;
            }

            string eventId =
                record.EventId.Value;

            for (int i = 0;
                 i < eventMemoryRecords.Count;
                 i++)
            {
                EventMemoryRecord existing =
                    eventMemoryRecords[i];

                if (existing != null &&
                    existing.EventId.Value ==
                    eventId)
                {
                    resultCode =
                        EventMemoryResultAlreadyExists;

                    return false;
                }
            }

            eventMemoryRecords.Add(
                record);

            resultCode =
                EventMemoryResultAdded;

            return true;
        }

        public bool TryRemoveEventMemoryRecord(
            string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                return false;
            }

            for (int i = 0;
                 i < eventMemoryRecords.Count;
                 i++)
            {
                EventMemoryRecord record =
                    eventMemoryRecords[i];

                if (record != null &&
                    record.EventId.Value ==
                    eventId)
                {
                    eventMemoryRecords.RemoveAt(i);

                    return true;
                }
            }

            return false;
        }

        public EventMemoryRecord FindEventMemoryRecord(
            string eventId)
        {
            for (int i = 0;
                 i < eventMemoryRecords.Count;
                 i++)
            {
                EventMemoryRecord record =
                    eventMemoryRecords[i];

                if (record != null &&
                    record.EventId.Value ==
                    eventId)
                {
                    return record;
                }
            }

            return null;
        }

        private int FindGlobalTagIndex(
            string tagId)
        {
            for (int i = 0;
                 i < globalTags.Count;
                 i++)
            {
                if (globalTags[i].Value ==
                    tagId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
