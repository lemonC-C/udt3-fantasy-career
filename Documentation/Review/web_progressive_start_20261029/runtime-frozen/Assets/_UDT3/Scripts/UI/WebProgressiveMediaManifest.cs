using System;
using System.Collections.Generic;
using UnityEngine;
namespace UDT3.UI
{
    // This base-build asset contains identifiers and cleared local owners only.
    // Never put remote media references into this manifest.
    public sealed class WebProgressiveMediaManifest : ScriptableObject
    {
        public List<MediaGroup> groups = new List<MediaGroup>();
        public List<MediaEntry> media = new List<MediaEntry>();
        public List<AssetBinding> assetBindings = new List<AssetBinding>();
        public List<SceneBinding> sceneBindings = new List<SceneBinding>();
        [Serializable] public sealed class MediaGroup
        {
            public string id,url,hash,sha256;
            public uint crc;
            public long bytes,rawBytes;
        }
        [Serializable] public sealed class MediaEntry
        {
            public string key,group,assetName,type,subAssetName,resourcePath;
        }
        [Serializable] public sealed class AssetBinding
        {
            public UnityEngine.Object owner;
            public string propertyPath,key;
        }
        [Serializable] public sealed class SceneBinding
        {
            public string scenePath,rootName,componentType,propertyPath,key;
            public int rootOrdinal,componentIndex;
            public int[] childIndices = Array.Empty<int>();
            public string[] childNames = Array.Empty<string>();
        }
    }
}
