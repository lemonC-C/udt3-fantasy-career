using System;
using System.Collections.Generic;
using UnityEngine;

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
            string key = activityId.StartsWith("ACT_VISIT_", StringComparison.Ordinal) ? "ACT_VISIT_GENERIC" : activityId;
            return ResourcesFolder + key;
        }

        public Texture2D ForActivity(string activityId)
        {
            if (disposed) throw new ObjectDisposedException(nameof(ActivityIllustrationMedia));
            string path = ResourcePathFor(activityId);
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
