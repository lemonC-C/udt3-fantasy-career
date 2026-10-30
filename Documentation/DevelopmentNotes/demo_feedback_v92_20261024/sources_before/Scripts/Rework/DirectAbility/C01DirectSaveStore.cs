using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace UDT3.Rework.DirectAbility
{
    public static class C01DirectSaveStore
    {
        public const int SchemaVersion = 2;
        public static string RootDirectory => Path.Combine(Application.persistentDataPath, "Technical", "CoreRework", "DirectAbility");
        public static string DefaultPath => Path.Combine(RootDirectory, "C01_direct_ability_v1_review.json");
        [Serializable]
        private sealed class Envelope
        {
            public int schemaVersion;
            public string familyId, runtimeContractVersion, contentVersion, sourceSha256, runtimeContentHash, stateJson, stateSha256;
        }

        public static bool Save(C01DirectSession session, out string reason) => Save(session, DefaultPath, out reason);
        public static bool TryLoad(C01ReworkContent content, out C01DirectSession session, out string reason) => TryLoad(content, DefaultPath, out session, out reason);

        public static bool Save(C01DirectSession session, string path, out string reason)
        {
            reason = "";
            if (session == null || !session.Validate(out reason)) { if (reason == "") reason = "Direct review session is missing."; return false; }
            if (!ValidPath(path, out string fullPath)) { reason = "Only the isolated DirectAbility JSON save directory is permitted."; return false; }
            string pending = fullPath + ".pending-" + Guid.NewGuid().ToString("N");
            string backup = fullPath + ".backup-" + Guid.NewGuid().ToString("N");
            bool committed = false;
            string stage = "serialize";
            try
            {
                string stateJson = JsonUtility.ToJson(session.State);
                var envelope = new Envelope { schemaVersion = SchemaVersion, familyId = C01DirectSession.FamilyId,
                    runtimeContractVersion = C01DirectSession.RuntimeContractVersion, contentVersion = session.Content.version,
                    sourceSha256 = session.Content.sourceSha256, runtimeContentHash = C01DirectSession.Fingerprint(session.Content),
                    stateJson = stateJson, stateSha256 = C01DirectSession.Sha256(stateJson) };
                stage = "create-directory"; Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                stage = "write-pending"; File.WriteAllText(pending, JsonUtility.ToJson(envelope, true), new UTF8Encoding(false));
                if (File.Exists(fullPath)) { stage = "atomic-replace"; File.Replace(pending, fullPath, backup); }
                else { stage = "move-new-save"; File.Move(pending, fullPath); }
                committed = true; DeleteOwnedTemporary(backup); return true;
            }
            catch (Exception error)
            {
                reason = "Direct review save failed at " + stage + ": " + error.GetType().Name + ": " + error.Message;
                if (!committed && File.Exists(backup))
                {
                    try { if (!File.Exists(fullPath)) File.Move(backup, fullPath); else reason += " | Previous save backup retained."; }
                    catch (Exception recoveryError) { reason += " | Recovery backup retained: " + recoveryError.GetType().Name; }
                }
                DeleteOwnedTemporary(pending); return false;
            }
        }

        public static bool TryLoad(C01ReworkContent content, string path, out C01DirectSession session, out string reason)
        {
            session = null; reason = "";
            if (content == null || !ValidPath(path, out string fullPath)) { reason = "Invalid content or isolated direct-review path."; return false; }
            try
            {
                if (!File.Exists(fullPath)) { reason = "Direct review save does not exist."; return false; }
                if (new FileInfo(fullPath).Length > 2 * 1024 * 1024) { reason = "Direct review save is too large; source preserved."; return false; }
                var envelope = JsonUtility.FromJson<Envelope>(File.ReadAllText(fullPath, Encoding.UTF8));
                if (envelope == null || envelope.schemaVersion != SchemaVersion || envelope.familyId != C01DirectSession.FamilyId ||
                    envelope.runtimeContractVersion != C01DirectSession.RuntimeContractVersion || envelope.contentVersion != content.version ||
                    envelope.sourceSha256 != C01DirectSession.ApprovedSourceSha256 || envelope.sourceSha256 != content.sourceSha256 ||
                    envelope.runtimeContentHash != C01DirectSession.Fingerprint(content) || string.IsNullOrWhiteSpace(envelope.stateJson) ||
                    envelope.stateSha256 != C01DirectSession.Sha256(envelope.stateJson))
                { reason = "Direct review family, runtime contract, source/content hash, schema or checksum mismatch; source preserved."; return false; }
                return C01DirectSession.TryRestore(content, JsonUtility.FromJson<C01DirectState>(envelope.stateJson), out session, out reason);
            }
            catch (Exception error) { reason = "Direct review load rejected: " + error.GetType().Name + "; source preserved."; return false; }
        }

        private static bool ValidPath(string path, out string fullPath)
        {
            fullPath = "";
            if (string.IsNullOrWhiteSpace(path)) return false;
            try
            {
                string root = Path.GetFullPath(RootDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                fullPath = Path.GetFullPath(path);
                return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) && string.Equals(Path.GetExtension(fullPath), ".json", StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }
        private static void DeleteOwnedTemporary(string path) { try { if (File.Exists(path)) File.Delete(path); } catch { } }
    }
}
