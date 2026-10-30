using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    /// <summary>
    /// Minimal implementation of RunState.eventStates for Core completion.
    ///
    /// CURRENT LOCKED canon requires EVENT_COMPLETED / NOT EVENT_COMPLETED
    /// prerequisite checks, but does not yet lock the full inner eventStates
    /// schema. This store implements only the confirmed completion meaning.
    /// </summary>
    [Serializable]
    public class EventStateStore
    {
        public const string MarkResultAdded = "ADDED";
        public const string MarkResultAlreadyCompleted = "ALREADY_COMPLETED";

        [SerializeField] private List<StableId> completedEventIds =
            new List<StableId>();

        public IReadOnlyList<StableId> CompletedEventIds =>
            completedEventIds;

        public static EventStateStore CreateEmpty()
        {
            return new EventStateStore();
        }

        public bool IsCompleted(
            string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                return false;
            }

            for (int i = 0;
                 i < completedEventIds.Count;
                 i++)
            {
                if (completedEventIds[i].Value ==
                    eventId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool TryMarkCompleted(
            StableId eventId,
            out string resultCode)
        {
            string value =
                eventId.Value;

            if (string.IsNullOrWhiteSpace(value))
            {
                resultCode =
                    MarkResultAlreadyCompleted;

                return false;
            }

            if (IsCompleted(value))
            {
                resultCode =
                    MarkResultAlreadyCompleted;

                return false;
            }

            completedEventIds.Add(
                new StableId(value));

            resultCode =
                MarkResultAdded;

            return true;
        }
    }
}
