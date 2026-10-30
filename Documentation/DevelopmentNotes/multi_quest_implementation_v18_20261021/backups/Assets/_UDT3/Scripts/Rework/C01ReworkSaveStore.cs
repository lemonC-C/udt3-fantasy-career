using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace UDT3.Rework
{
    public static class C01ReworkSaveStore
    {
        public static string RootDirectory => Path.Combine(Application.persistentDataPath, "Technical", "CoreRework");
        public static string DefaultPath => Path.Combine(RootDirectory, "C01_G1_review.json");
        [Serializable]
        private sealed class Envelope
        {
            public int schemaVersion;
            public string familyId, contentVersion, contentHash, runtimeContentHash, stateJson, stateSha256;
        }

        public static bool Save(C01ReworkSession session, string path, out string reason)
        {
            reason = "";
            if (session == null || !session.Validate(out reason)) { if (string.IsNullOrEmpty(reason)) reason = "Review session missing."; return false; }
            if (!ValidPath(path, out string fullPath)) { reason = "Only the isolated Technical/CoreRework save directory is permitted."; return false; }
            string temporary = fullPath + ".pending-" + Guid.NewGuid().ToString("N");
            string backup = fullPath + ".backup-" + Guid.NewGuid().ToString("N");
            string stage = "serialize";
            bool committed = false;
            try
            {
                string stateJson = JsonUtility.ToJson(session.State);
                var envelope = new Envelope { schemaVersion = 1, familyId = C01ReworkSession.FamilyId,
                    contentVersion = session.Content.version, contentHash = session.Content.sourceSha256,
                    runtimeContentHash = C01ReworkSession.Fingerprint(session.Content), stateJson = stateJson,
                    stateSha256 = C01ReworkSession.Sha256(stateJson) };
                stage = "create-directory";
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                stage = "write-temporary";
                File.WriteAllText(temporary, JsonUtility.ToJson(envelope, true), new UTF8Encoding(false));
                if (File.Exists(fullPath))
                {
                    // Match the existing production store's explicit-backup atomic
                    // replacement, with a unique sibling so no previous backup is
                    // deleted or shared by concurrent save attempts.
                    stage = "replace-with-backup";
                    File.Replace(temporary, fullPath, backup);
                }
                else
                {
                    stage = "move-new-save";
                    File.Move(temporary, fullPath);
                }
                committed = true;
                // Backup housekeeping must not turn a successful committed save
                // into a false failure that callers might retry as an uncommitted
                // transaction. A cleanup failure leaves the recovery copy intact.
                TryDeleteOwnedTemporary(backup);
                return true;
            }
            catch (Exception error)
            {
                reason = "Review save failed at " + stage + ": " + error.GetType().Name +
                    " (0x" + error.HResult.ToString("X8") + "): " + error.Message;
                if (!committed && File.Exists(backup))
                {
                    // File.Replace normally either preserves the old destination
                    // or succeeds atomically. If the backend left only its backup,
                    // restore that previous file without overwriting another file.
                    try
                    {
                        if (!File.Exists(fullPath)) File.Move(backup, fullPath);
                        else reason += " | Previous-file backup retained.";
                    }
                    catch (Exception recoveryError)
                    { reason += " | Recovery backup retained: " + recoveryError.GetType().Name + ": " + recoveryError.Message; }
                }
                TryDeleteOwnedTemporary(temporary);
                return false;
            }
        }

        public static bool TryLoad(C01ReworkContent content, string path, out C01ReworkSession session, out string reason)
        {
            session = null;
            reason = "";
            if (content == null || !ValidPath(path, out string fullPath)) { reason = "Invalid review content or isolated path."; return false; }
            try
            {
                if (!File.Exists(fullPath)) { reason = "Review save does not exist."; return false; }
                if (new FileInfo(fullPath).Length > 2 * 1024 * 1024) { reason = "Review save is too large."; return false; }
                var envelope = JsonUtility.FromJson<Envelope>(File.ReadAllText(fullPath, Encoding.UTF8));
                if (envelope == null || envelope.schemaVersion != 1 || envelope.familyId != C01ReworkSession.FamilyId ||
                    envelope.contentVersion != content.version || envelope.contentHash != content.sourceSha256 ||
                    envelope.runtimeContentHash != C01ReworkSession.Fingerprint(content) || string.IsNullOrWhiteSpace(envelope.stateJson) ||
                    envelope.stateSha256 != C01ReworkSession.Sha256(envelope.stateJson))
                { reason = "Review save version, content fingerprint or checksum mismatch; source preserved."; return false; }
                return C01ReworkSession.TryRestore(content, JsonUtility.FromJson<C01ReworkState>(envelope.stateJson), out session, out reason);
            }
            catch (Exception error)
            {
                reason = "Review load rejected: " + error.GetType().Name + "; source preserved.";
                return false;
            }
        }

        public static bool Save(C01ReworkSession session, out string reason) => Save(session, DefaultPath, out reason);
        public static bool TryLoad(C01ReworkContent content, out C01ReworkSession session, out string reason) => TryLoad(content, DefaultPath, out session, out reason);

        private static void TryDeleteOwnedTemporary(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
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
    }
}
