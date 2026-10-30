using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class RelationStateStore
    {
        [SerializeField] private List<NPCRelationState> npcRelations =
            new List<NPCRelationState>();

        public IReadOnlyList<NPCRelationState> NpcRelations =>
            npcRelations;

        public static RelationStateStore CreateEmpty()
        {
            return new RelationStateStore();
        }

        public NPCRelationState Find(
            string npcId)
        {
            if (string.IsNullOrWhiteSpace(
                    npcId))
            {
                return null;
            }

            for (int i = 0;
                 i < npcRelations.Count;
                 i++)
            {
                NPCRelationState state =
                    npcRelations[i];

                if (state != null &&
                    state.NpcId.Value ==
                    npcId)
                {
                    return state;
                }
            }

            return null;
        }

        public NPCRelationState GetOrCreate(
            string npcId)
        {
            NPCRelationState existing =
                Find(
                    npcId);

            if (existing != null)
            {
                return existing;
            }

            if (string.IsNullOrWhiteSpace(
                    npcId))
            {
                return null;
            }

            NPCRelationState created =
                NPCRelationState.Create(
                    npcId);

            npcRelations.Add(
                created);

            return created;
        }

        public int GetStageOrDefault(
            string npcId)
        {
            NPCRelationState state =
                Find(
                    npcId);

            return state == null
                ? 0
                : state.Stage;
        }

        public int GetFamiliarityOrDefault(
            string npcId)
        {
            NPCRelationState state =
                Find(
                    npcId);

            return state == null
                ? 0
                : state.Familiarity;
        }

        public bool ContainsNpcMemoryTag(
            string npcId,
            string tagId)
        {
            NPCRelationState state =
                Find(
                    npcId);

            return state != null &&
                   state.ContainsMemoryTag(
                       tagId);
        }

        public int GetNpcMemoryTagCount(
            string npcId)
        {
            NPCRelationState state =
                Find(
                    npcId);

            return state == null
                ? 0
                : state.MemoryTags.Count;
        }

        public bool SetNpcMemoryTag(
            StableId npcId,
            StableId tagId,
            bool enabled,
            out string resultCode)
        {
            string owner =
                npcId.Value;

            NPCRelationState state =
                enabled
                    ? GetOrCreate(
                        owner)
                    : Find(
                        owner);

            if (state == null)
            {
                resultCode =
                    MemoryState.SetResultAlreadyAbsent;

                return false;
            }

            return state.SetMemoryTag(
                tagId,
                enabled,
                out resultCode);
        }

        public bool SetStageForDebug(
            string npcId,
            int stage)
        {
            NPCRelationState state =
                GetOrCreate(
                    npcId);

            return state != null &&
                   state.SetStageForDebug(
                       stage);
        }
    }
}
