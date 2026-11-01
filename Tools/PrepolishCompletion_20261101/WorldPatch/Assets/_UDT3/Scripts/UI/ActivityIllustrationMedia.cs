using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>Loads activity illustrations on demand without defining a player appearance.</summary>
    public sealed class ActivityIllustrationMedia : IDisposable
    {
        public const string ResourcesFolder = "ActivityIllustrations/Anonymous/";
        private readonly Dictionary<string, Texture2D> loaded = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
        private bool disposed;

        public static string ResourcePathFor(string activityId)
        {
            if (string.IsNullOrWhiteSpace(activityId)) return null;
            string key = JointWorkPresentation.IsJointActivity(activityId) ? "ART_COOPERATION_GENERIC" :
                activityId.StartsWith("ACT_EXPLORE_", StringComparison.Ordinal) ? "ART_EXPLORE_GENERIC" :
                activityId.StartsWith("ACT_VISIT_", StringComparison.Ordinal) ? "ART_VISIT_CONVERSATION" :
                FriendRestPresentation.IsDirectActivity(activityId)
                    ? FriendRestPresentation.Resolve(activityId, 0, 0, 0).IllustrationKey : activityId;
            return ResourcesFolder + key;
        }

        public static string ResourcePathFor(string activityId, int runSeed, int halfMonthOffset, int slotIndex)
        {
            return ResourcePathFor(FriendRestPresentation.IsFriendActivity(activityId)
                ? FriendRestPresentation.Resolve(activityId, runSeed, halfMonthOffset, slotIndex).IllustrationKey : activityId);
        }

        public Texture2D ForActivity(string activityId)
        {
            return ForResourcePath(ResourcePathFor(activityId));
        }

        public Texture2D ForActivity(string activityId, int runSeed, int halfMonthOffset, int slotIndex)
        {
            return ForResourcePath(ResourcePathFor(activityId, runSeed, halfMonthOffset, slotIndex));
        }

        private Texture2D ForResourcePath(string path)
        {
            if (disposed) throw new ObjectDisposedException(nameof(ActivityIllustrationMedia));
            if (path == null) return null;
            if (!loaded.TryGetValue(path, out var texture))
            {
                texture = Resources.Load<Texture2D>(path);
                loaded.Add(path, texture);
            }
            return texture;
        }

        public void Dispose()
        {
            // Imported Resources assets are shared. Release references without destroying them.
            loaded.Clear();
            disposed = true;
        }
    }
}
