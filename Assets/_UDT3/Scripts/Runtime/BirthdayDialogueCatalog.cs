using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UDT3.Runtime
{
    /// <summary>Presentation copy only. Id is a local manuscript key, not a Core StableId.</summary>
    public sealed class BirthdayDialogueLine
    {
        public string Id { get; }
        public string SpeakerId { get; }
        public string SpeakerLabel { get; }
        public string Text { get; }
        public bool IsNarration => string.IsNullOrEmpty(SpeakerId);
        public bool IsPlayer => SpeakerId == "PLAYER";

        internal BirthdayDialogueLine(string id, string speakerId, string speakerLabel, string text)
        { Id = id; SpeakerId = speakerId; SpeakerLabel = speakerLabel; Text = text; }
    }

    /// <summary>An immutable scene assembled from the fixed common scene and up to two frozen guests.</summary>
    public sealed class BirthdayDialogueSequence
    {
        public int BirthdayOrdinal { get; }
        public string Title { get; }
        public IReadOnlyList<BirthdayDialogueLine> Lines { get; }
        public int TotalLineCount => Lines.Count;

        internal BirthdayDialogueSequence(int ordinal, string title, List<BirthdayDialogueLine> lines)
        { BirthdayOrdinal = ordinal; Title = title; Lines = lines.AsReadOnly(); }
    }

    /// <summary>
    /// Exact owner-approved v5 birthday manuscript. This catalog never selects attendees,
    /// advances attendance counters, writes a save, grants a reward or registers a Core event.
    /// Birthday ordinal selects the fixed friends' scene; each guest's own attendance selects its line.
    /// </summary>
    [Serializable]
    public sealed class BirthdayDialogueCatalog
    {
        public const string ResourcePath = "Birthday/ApprovedV5";
        public const string ApprovedSourceFingerprint = "d1a168934030a704dceac0b7fb535d2600beefcd47eb9612ad14883aff2382d2";
        public const string ApprovedContentFingerprint = "a389865cd5490ecbac0de023f703b65cb6e54f6867a632341c342c1ade5e7ec3";

        private static readonly string[] regularNpcIds = {
            "NPC_CHIEF", "NPC_BLACKSMITH", "NPC_TAILOR", "NPC_HERBALIST", "NPC_INNKEEPER",
            "NPC_MERCHANT", "NPC_STOREKEEPER", "NPC_SCRIBE", "NPC_COACHMAN", "NPC_MUSICIAN",
            "NPC_INSTRUCTOR", "NPC_GUARD", "NPC_HUNTER"
        };
        private static readonly string[] friendIds = { "FRIEND_URIYA", "FRIEND_DEBORAH", "FRIEND_TIMOTHY" };
        public static IReadOnlyList<string> RegularNpcIds { get; } = Array.AsReadOnly(regularNpcIds);
        public static IReadOnlyList<string> FixedFriendIds { get; } = Array.AsReadOnly(friendIds);
        private static BirthdayDialogueCatalog cachedApprovedCatalog;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetApprovedCache() => cachedApprovedCatalog = null;

        [Serializable] private sealed class SourceHash { public string file; public string sha256; }
        [Serializable] private sealed class SceneLine
        {
            public string id, kind, speakerId, speakerLabel, text;
            public int slotIndex;
        }
        [Serializable] private sealed class Scene
        {
            public int ordinal;
            public string title;
            public SceneLine[] lines;
        }
        [Serializable] private sealed class NpcLine
        {
            public string id, npcId, speakerLabel, text;
            public int attendance;
        }

        [SerializeField] private int schemaVersion;
        [SerializeField] private int contentVersion;
        [SerializeField] private string sourceFingerprint;
        [SerializeField] private string contentFingerprint;
        [SerializeField] private string sourceDirectory;
        [SerializeField] private SourceHash[] sourceHashes;
        [SerializeField] private Scene[] scenes;
        [SerializeField] private NpcLine[] npcLines;
        [NonSerialized] private bool validated;

        public int ContentVersion => contentVersion;
        public string SourceFingerprint => sourceFingerprint;
        public string ContentFingerprint => contentFingerprint;

        public static bool IsRegularNpcId(string npcId) => Array.IndexOf(regularNpcIds, npcId) >= 0;

        public static bool TryLoad(out BirthdayDialogueCatalog catalog, out string reason)
        {
            if (cachedApprovedCatalog != null)
            { catalog = cachedApprovedCatalog; reason = ""; return true; }
            catalog = null;
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) { reason = "BIRTHDAY_CONTENT_MISSING"; return false; }
            if (!TryFromJson(asset.text, out catalog, out reason)) return false;
            cachedApprovedCatalog = catalog;
            return true;
        }

        public static bool TryFromJson(string json, out BirthdayDialogueCatalog catalog, out string reason)
        {
            catalog = null;
            reason = "BIRTHDAY_CONTENT_INVALID";
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                var candidate = JsonUtility.FromJson<BirthdayDialogueCatalog>(json);
                if (candidate == null) return false;
                candidate.Validate();
                candidate.validated = true;
                catalog = candidate;
                reason = "";
                return true;
            }
            catch (Exception error) when (error is ArgumentException || error is InvalidOperationException || error is FormatException)
            { return false; }
        }

        public bool TryCompose(int birthdayOrdinal, IReadOnlyList<string> npcIds, IReadOnlyList<int> attendanceCounts,
            out BirthdayDialogueSequence sequence, out string reason)
        {
            sequence = null;
            reason = "BIRTHDAY_DIALOGUE_GUESTS_INVALID";
            if (!validated) { reason = "BIRTHDAY_CONTENT_INVALID"; return false; }
            if (birthdayOrdinal < 1 || birthdayOrdinal > 5) { reason = "BIRTHDAY_DIALOGUE_ORDINAL_INVALID"; return false; }
            if ((npcIds == null) != (attendanceCounts == null)) return false;
            int count = npcIds?.Count ?? 0;
            if (count > 2 || (attendanceCounts?.Count ?? 0) != count) return false;
            var selected = new List<NpcLine>(count);
            var unique = new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < count; index++)
            {
                if (!IsRegularNpcId(npcIds[index]) || !unique.Add(npcIds[index]) ||
                    attendanceCounts[index] < 1 || attendanceCounts[index] > 5) return false;
                var guest = FindNpcLine(npcIds[index], attendanceCounts[index]);
                if (guest == null) return false;
                selected.Add(guest);
            }
            var scene = scenes[birthdayOrdinal - 1];
            var lines = new List<BirthdayDialogueLine>(scene.lines.Length);
            foreach (var line in scene.lines)
            {
                if (line.kind == "npcSlot")
                {
                    if (line.slotIndex < selected.Count)
                    {
                        var guest = selected[line.slotIndex];
                        lines.Add(new BirthdayDialogueLine(guest.id, guest.npcId, guest.speakerLabel, guest.text));
                    }
                }
                else lines.Add(new BirthdayDialogueLine(line.id, line.speakerId, line.speakerLabel, line.text));
            }
            sequence = new BirthdayDialogueSequence(birthdayOrdinal, scene.title, lines);
            reason = "";
            return true;
        }

        private NpcLine FindNpcLine(string npcId, int attendance)
        {
            foreach (var line in npcLines) if (line.npcId == npcId && line.attendance == attendance) return line;
            return null;
        }

        private void Validate()
        {
            if (schemaVersion != 1 || contentVersion != 5 || sourceFingerprint != ApprovedSourceFingerprint ||
                contentFingerprint != ApprovedContentFingerprint || sourceDirectory != "birthday_user_revision_v5_20261030" ||
                scenes == null || scenes.Length != 5 || npcLines == null || npcLines.Length != 65 ||
                sourceHashes == null || sourceHashes.Length != 8) throw new ArgumentException("Invalid birthday catalog header.");
            var sourceFiles = new HashSet<string>(StringComparer.Ordinal);
            foreach (var hash in sourceHashes)
                if (hash == null || string.IsNullOrWhiteSpace(hash.file) || !sourceFiles.Add(hash.file) ||
                    hash.sha256 == null || hash.sha256.Length != 64) throw new ArgumentException("Invalid birthday provenance.");
            int commonLineCount = 0;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < scenes.Length; index++)
            {
                var scene = scenes[index];
                if (scene == null || scene.ordinal != index + 1 || string.IsNullOrWhiteSpace(scene.title) ||
                    scene.lines == null || scene.lines.Length < 3) throw new ArgumentException("Invalid birthday scene.");
                int nextSlot = 0;
                for (int lineIndex = 0; lineIndex < scene.lines.Length; lineIndex++)
                {
                    var line = scene.lines[lineIndex];
                    if (line == null || line.id != "scene:" + scene.ordinal.ToString(CultureInfo.InvariantCulture) + ":" +
                        lineIndex.ToString(CultureInfo.InvariantCulture) || !ids.Add(line.id)) throw new ArgumentException("Invalid birthday line identity.");
                    if (line.kind == "npcSlot")
                    {
                        if (line.slotIndex != nextSlot++ || !string.IsNullOrEmpty(line.speakerId) ||
                            !string.IsNullOrEmpty(line.speakerLabel) || !string.IsNullOrEmpty(line.text)) throw new ArgumentException("Invalid birthday NPC insertion slot.");
                    }
                    else
                    {
                        if (line.kind != "line" || line.slotIndex != -1 || string.IsNullOrWhiteSpace(line.text) ||
                            string.IsNullOrWhiteSpace(line.speakerLabel) ||
                            !(line.speakerId == "" || line.speakerId == "PLAYER" || Array.IndexOf(friendIds, line.speakerId) >= 0))
                            throw new ArgumentException("Invalid birthday common line.");
                        commonLineCount++;
                    }
                }
                if (nextSlot != 2) throw new ArgumentException("Birthday scene requires both approved insertion positions.");
            }
            if (commonLineCount != 77) throw new ArgumentException("Birthday common copy is incomplete.");
            foreach (var line in npcLines)
                if (line == null || !IsRegularNpcId(line.npcId) || line.attendance < 1 || line.attendance > 5 ||
                    line.id != "npc:" + line.npcId + ":" + line.attendance.ToString(CultureInfo.InvariantCulture) ||
                    !ids.Add(line.id) || string.IsNullOrWhiteSpace(line.speakerLabel) || string.IsNullOrWhiteSpace(line.text))
                    throw new ArgumentException("Invalid birthday NPC copy.");
            foreach (string npcId in regularNpcIds)
                for (int attendance = 1; attendance <= 5; attendance++)
                    if (FindNpcLine(npcId, attendance) == null) throw new ArgumentException("Birthday NPC attendance copy is incomplete.");
            if (ComputeContentFingerprint() != ApprovedContentFingerprint) throw new ArgumentException("Birthday copy differs from the approved packet.");
        }

        private string ComputeContentFingerprint()
        {
            var fields = new List<string> { "BirthdayDialogueV1", sourceFingerprint };
            foreach (var scene in scenes)
            {
                fields.Add(scene.ordinal.ToString(CultureInfo.InvariantCulture)); fields.Add(scene.title);
                foreach (var line in scene.lines)
                {
                    fields.Add(line.id); fields.Add(line.kind); fields.Add(line.speakerId); fields.Add(line.speakerLabel);
                    fields.Add(line.text); fields.Add(line.slotIndex.ToString(CultureInfo.InvariantCulture));
                }
                fields.Add("endScene");
            }
            foreach (var line in npcLines)
            {
                fields.Add(line.id); fields.Add(line.npcId); fields.Add(line.speakerLabel);
                fields.Add(line.attendance.ToString(CultureInfo.InvariantCulture)); fields.Add(line.text);
            }
            var canonical = new StringBuilder();
            foreach (string field in fields)
            {
                canonical.Append(Encoding.UTF8.GetByteCount(field).ToString(CultureInfo.InvariantCulture));
                canonical.Append(':'); canonical.Append(field);
            }
            using (var sha = SHA256.Create())
            {
                byte[] digest = sha.ComputeHash(Encoding.UTF8.GetBytes(canonical.ToString()));
                var hex = new StringBuilder(64);
                foreach (byte value in digest) hex.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                return hex.ToString();
            }
        }
    }
}
