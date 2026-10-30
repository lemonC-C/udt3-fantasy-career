#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UDT3.Runtime;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>Stateless approved-copy/selection checks. Never reads a player or save file.</summary>
    public static class BirthdayDialogueCatalogAudit
    {
        [Serializable] private sealed class Receipt
        {
            public string status, sourceFingerprint, contentFingerprint;
            public int assertions, commonScenes, npcAttendanceRoutes;
            public bool readPlayerOrSaveState;
        }
        private static int assertions;

        public static void Execute()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isPlaying)
                throw new InvalidOperationException("Birthday copy audit requires EditMode.");
            assertions = 0;
            Check(BirthdayDialogueCatalog.TryLoad(out var catalog, out string reason), reason);
            Check(catalog.ContentVersion == 5 && catalog.SourceFingerprint == BirthdayDialogueCatalog.ApprovedSourceFingerprint &&
                catalog.ContentFingerprint == BirthdayDialogueCatalog.ApprovedContentFingerprint, "Approved packet identity mismatch.");
            var source = Resources.Load<TextAsset>(BirthdayDialogueCatalog.ResourcePath).text;
            Check(BirthdayDialogueCatalog.TryFromJson(source, out _, out _), "Valid packet JSON did not reload.");
            int routes = 0;
            foreach (int ordinal in new[] { 1, 2, 3, 4, 5 })
            {
                var noGuests = Compose(catalog, ordinal, Array.Empty<string>(), Array.Empty<int>());
                Check(noGuests.TotalLineCount > 10 && noGuests.Lines.All(x => !BirthdayDialogueCatalog.IsRegularNpcId(x.SpeakerId)),
                    "An unselected NPC was inserted.");
                foreach (string friend in BirthdayDialogueCatalog.FixedFriendIds)
                    Check(noGuests.Lines.Any(x => x.SpeakerId == friend), "A fixed friend's approved common dialogue is missing.");
                Check(noGuests.Lines.All(x => !string.IsNullOrWhiteSpace(x.Text)) &&
                    noGuests.Lines.Any(x => x.IsPlayer) && noGuests.Lines.Any(x => x.IsNarration), "Common dialogue metadata mismatch.");
                var pair = Compose(catalog, ordinal, new[] { "NPC_HUNTER", "NPC_HERBALIST" }, new[] { 1, 5 });
                Check(pair.TotalLineCount == noGuests.TotalLineCount + 2, "A frozen guest did not add exactly its approved line.");
                var selected = pair.Lines.Where(x => BirthdayDialogueCatalog.IsRegularNpcId(x.SpeakerId)).ToArray();
                Check(selected.Length == 2 && selected[0].Id == "npc:NPC_HUNTER:1" && selected[1].Id == "npc:NPC_HERBALIST:5",
                    "NPC insertion order or independent attendance was changed by the common scene.");
                Check(selected[0].Text == "축하해." && selected[0].SpeakerLabel == "에단", "First-attendance Ethan copy differs.");
                Check(noGuests.BirthdayOrdinal == ordinal && pair.BirthdayOrdinal == ordinal && pair.Title == noGuests.Title,
                    "Common scene ordinal changed while selecting guests.");
            }
            foreach (string npc in BirthdayDialogueCatalog.RegularNpcIds)
                for (int attendance = 1; attendance <= 5; attendance++)
                {
                    var scene = Compose(catalog, 5, new[] { npc }, new[] { attendance });
                    var selected = scene.Lines.Where(x => BirthdayDialogueCatalog.IsRegularNpcId(x.SpeakerId)).ToArray();
                    Check(selected.Length == 1 && selected[0].SpeakerId == npc && selected[0].Id == "npc:" + npc + ":" + attendance,
                        "An individual attendance selected another guest, the birthday ordinal, or an unselected NPC.");
                    routes++;
                }
            var firstPhoebe = Compose(catalog, 5, new[] { "NPC_HERBALIST" }, new[] { 1 });
            Check(firstPhoebe.Lines.Single(x => x.SpeakerId == "NPC_HERBALIST").Text == "생일 축하해. 이 순간으로 치유되길 바래.",
                "Owner's first-attendance Phoebe wording differs.");
            Reject(catalog, 0, Array.Empty<string>(), Array.Empty<int>());
            Reject(catalog, 6, Array.Empty<string>(), Array.Empty<int>());
            Reject(catalog, 1, new[] { "FRIEND_URIYA" }, new[] { 1 });
            Reject(catalog, 1, new[] { "NPC_UNKNOWN" }, new[] { 1 });
            Reject(catalog, 1, new[] { "NPC_HUNTER", "NPC_HUNTER" }, new[] { 1, 2 });
            Reject(catalog, 1, new[] { "NPC_HUNTER" }, new[] { 0 });
            Reject(catalog, 1, new[] { "NPC_HUNTER" }, new[] { 6 });
            Reject(catalog, 1, new[] { "NPC_HUNTER" }, Array.Empty<int>());
            Reject(catalog, 1, new[] { "NPC_HUNTER", "NPC_HERBALIST", "NPC_CHIEF" }, new[] { 1, 1, 1 });
            Reject(catalog, 1, null, new[] { 1 });
            Check(catalog.TryCompose(1, null, null, out _, out _), "No regular NPC must remain a valid scene.");
            string altered = source.Replace("\"축하해.\"", "\"무단 변경\"");
            Check(altered != source && !BirthdayDialogueCatalog.TryFromJson(altered, out _, out _), "Changed approved copy was accepted.");
            Check(!BirthdayDialogueCatalog.TryFromJson(source.Replace(BirthdayDialogueCatalog.ApprovedSourceFingerprint, new string('0', 64)),
                out _, out _), "Wrong source fingerprint was accepted.");
            Check(!BirthdayDialogueCatalog.TryFromJson("{}", out _, out _), "An empty packet was accepted.");
            var receipt = new Receipt { status = "PASS", assertions = assertions, commonScenes = 5, npcAttendanceRoutes = routes,
                sourceFingerprint = catalog.SourceFingerprint, contentFingerprint = catalog.ContentFingerprint, readPlayerOrSaveState = false };
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../Tools/BirthdayIntegration_20261030/manuscript_runtime_audit.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonUtility.ToJson(receipt, true));
            Debug.Log("[UDT3] BIRTHDAY DIALOGUE CATALOG AUDIT PASS | Assertions:" + assertions + " | CommonScenes:5 | NpcAttendanceRoutes:" + routes +
                " | FifthBirthdayFirstEthan:PASS | WrongGuestsAndTamper:REJECTED | PlayerOrSaveRead:False");
        }

        private static BirthdayDialogueSequence Compose(BirthdayDialogueCatalog catalog, int ordinal, IReadOnlyList<string> ids, IReadOnlyList<int> counts)
        {
            Check(catalog.TryCompose(ordinal, ids, counts, out var result, out string reason), reason);
            return result;
        }
        private static void Reject(BirthdayDialogueCatalog catalog, int ordinal, IReadOnlyList<string> ids, IReadOnlyList<int> counts) =>
            Check(!catalog.TryCompose(ordinal, ids, counts, out var sequence, out string reason) && sequence == null && !string.IsNullOrEmpty(reason),
                "An invalid guest/attendance/ordinal selection was accepted.");
        private static void Check(bool condition, string reason)
        { assertions++; if (!condition) throw new InvalidOperationException(reason); }
    }
}
#endif
