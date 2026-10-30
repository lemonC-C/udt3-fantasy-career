using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Soundtrack metadata and device-wide listening history, separate from life save slots.</summary>
    [CreateAssetMenu(menuName = "UDT3/Audio/Music Room Catalogue")]
    public sealed class MusicRoomCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Track
        {
            public string id, title, category, clipName;
            public AudioClip clip;
            public string MediaKey => id + ":AudioClip:8300000";
            public bool IsUnlocked => HasHeard(id);
            public AudioClip Clip
            {
                get
                {
                    if (clip != null) return clip;
#if UNITY_WEBGL && !UNITY_EDITOR
                    return WebProgressiveMedia.TryAudioClip(MediaKey);
#else
                    return null;
#endif
                }
            }
        }

        public Track[] tracks = Array.Empty<Track>();
        public static event Action HeardChanged;
        private static MusicRoomCatalog loaded;
        private const string HeardPrefix = "UDT3.MusicRoom.Heard.v1.";
        private static readonly HashSet<string> heardThisProcess = new HashSet<string>(StringComparer.Ordinal);

        public static MusicRoomCatalog Load()
        {
            if (loaded == null) loaded = Resources.Load<MusicRoomCatalog>("MusicRoomCatalog");
            return loaded;
        }
        public Track Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var track in tracks) if (track != null && track.id == id) return track;
            return null;
        }
        public static bool HasHeard(string id) => !string.IsNullOrEmpty(id) &&
            (heardThisProcess.Contains(id) || PlayerPrefs.GetInt(HeardPrefix + id, 0) == 1);

        // This lookup contains strings only. Recording gameplay must not load the full native catalogue's audio.
        // The generated identities are asset GUIDs, independent of menu order and save slots.
        private static readonly Dictionary<string, string> GameplayClipIds = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "소망의 길 title", "c54aa4ffbe5304a43b81f9de0dc9dfc1" },
            { "소망의 길 엔딩 혹은 마지막 ep", "6ec653f68acf1a04c948249af873d404" },
            { "npc소망의 길-봄", "0c97351e08cf3ab4bbf521359438bbd3" },
            { "npc소망의 길-여름", "e85694eb20b52d143a579c8dfe0f982f" },
            { "npc소망의 길-가을", "3b80f99de7fc35e4bbcb2c86f5f2fc3b" },
            { "npc소망의 길-겨울", "d5c4c8d42631af540867e2ba4fddd4ef" },
            { "npc교관", "8db3568f1701f164eb292a42b0f6cad6" },
            { "npc대장장이", "389bf2d95b9c5f04da6e11e3c97bf92c" },
            { "npc마부", "fbe0645f82df2ea409fac4d30e5a0634" },
            { "npc마을 경비", "82ea975e22fc37146b77cf755a1efb60" },
            { "npc사냥꾼", "b3995afeb4c581f45ad299dd53b2308e" },
            { "npc서기관", "2f0d4754e4f68be43a19462933e7eed1" },
            { "npc시장 상인", "abfaba90ea1b0b14db9567ab9a6516f6" },
            { "npc악사", "aa1e714270ebec64ea69fe2c7c1c19dd" },
            { "npc약초사", "7c16c27a0729672409324c6d198863ea" },
            { "npc여관주인", "d35c5763f6d81ff4daa98e92bc345767" },
            { "npc재봉사", "c5c9b2d8be541a549b48d68a17bd53a3" },
            { "npc창고지기", "2e0f3e18534912b4ba370b04bd751c92" },
            { "npc촌장", "7a734222888e78847b3280e4552b953b" },
            { "초원에서의 전투", "ad155b5e7973414fb94ae468a462844b" },
            { "소망의 길 start", "5be0a644875b43759ac23ca6f07f3f3f" },
            { "탐험-미지의 세계 탐방", "cbecd32729164c0baaac47881300c1f6" },
            { "갈라진 바다 배틀", "f6382044afd24392927ca79a0a819277" },
            { "골고다 배틀", "7614d6408b604d438480a8668e17c9e2" },
            { "광야 배틀", "29226108ae0548d6969276a4541083b4" },
            { "빛의 하늘길 배틀", "47d55f8f561f4507b037e552274a296a" },
            { "성 광장 배틀", "8baac112fc6a4443808a53c8eca0165e" },
            { "성벽 배틀", "33f685a7d6144c09adec99ba7ec564fb" },
            { "숲길 배틀", "007a07e9418146d1b30deece3f7f0b4f" },
            { "저녁 별길 배틀", "e4986be8b7404957a6bbf3dc28f938ec" },
            { "죽음길 배틀", "b16c8110f6e7408b996b2e56f3af8932" },
            { "초장 배틀", "df94c8ad249343fc965ad3b16fe574a7" },
            { "호수 배틀", "de996d955ae540799138ef3b9b1dc158" },
        };

        public static void RecordAudible(AudioSource source)
        {
            if (source == null || source.clip == null || !source.isPlaying || source.mute ||
                source.volume <= .001f || AudioListener.pause || AudioListener.volume <= .001f) return;
            if (!GameplayClipIds.TryGetValue(source.clip.name, out var id) || HasHeard(id)) return;
            heardThisProcess.Add(id);
            PlayerPrefs.SetInt(HeardPrefix + id, 1);
            PlayerPrefs.Save();
            HeardChanged?.Invoke();
        }
    }
}
