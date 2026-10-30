using System;
using System.IO;
using System.Text;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// Minimal disk Save/Load implementation for U2.
    ///
    /// The debug file name and folder are technical placeholders,
    /// not player-facing slot canon.
    /// </summary>
    public static class RunStateFileStore
    {
        public const string DebugFolderName =
            "UDT3_DebugSave";

        public const string DebugFileName =
            "u2_debug_slot0.json";

        public static string GetDebugSavePath()
        {
            return Path.Combine(
                Application.persistentDataPath,
                DebugFolderName,
                DebugFileName);
        }

        public static bool DebugSaveExists()
        {
            return File.Exists(
                GetDebugSavePath());
        }

        public static bool TrySave(
            RunState runState,
            string filePath,
            out long bytesWritten)
            => TrySaveCore(runState, filePath, false, out bytesWritten);

        /// <summary>
        /// A manual slot or continue selection explicitly replaces its target.
        /// Preserve that target's exact bytes first; ordinary checkpoints retain
        /// their existing same-run and same-progression protection.
        /// </summary>
        public static bool TrySaveSelectedSnapshot(
            RunState runState,
            string filePath,
            out long bytesWritten)
            => TrySaveCore(runState, filePath, true, out bytesWritten);

        private static bool TrySaveCore(
            RunState runState,
            string filePath,
            bool selectedReplacement,
            out long bytesWritten)
        {
            bytesWritten = 0;

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] Disk Save 실패 | RunState가 null입니다.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                filePath))
            {
                Debug.LogError(
                    "[UDT3] Disk Save 실패 | filePath가 비어 있습니다.");

                return false;
            }

            if (!RunStateJsonSerializer.TrySerialize(
                runState,
                out string json,
                true))
            {
                return false;
            }
            if (!ValidateCandidate(runState, json))
            {
                Debug.LogWarning("[UDT3] Disk Save refused: serialized candidate did not restore and validate.");
                return false;
            }

            string directory =
                Path.GetDirectoryName(
                    filePath);

            if (string.IsNullOrWhiteSpace(
                directory))
            {
                Debug.LogError(
                    $"[UDT3] Disk Save 실패 | 저장 폴더를 계산할 수 없습니다. | Path: {filePath}");

                return false;
            }

            string tempPath =
                filePath + ".tmp";

            try
            {
                Directory.CreateDirectory(
                    directory);

                UTF8Encoding utf8NoBom =
                    new UTF8Encoding(false);

                byte[] candidate = utf8NoBom.GetBytes(json);
                using (var output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                { output.Write(candidate, 0, candidate.Length); output.Flush(true); }
                string reread = File.ReadAllText(tempPath, Encoding.UTF8);
                if (!string.Equals(reread, json, StringComparison.Ordinal) || !ValidateCandidate(runState, reread))
                    throw new IOException("The written save candidate differs from its verified snapshot.");

                // A previous-format backup must succeed before replacing the only owner slot.
                if (selectedReplacement) PreserveSelectedSaveTarget(filePath, directory);
                else PreservePreviousSaveFormat(runState, filePath, directory);

                if (File.Exists(filePath))
                {
                    string backupPath =
                        filePath + ".bak";

                    if (File.Exists(backupPath))
                    {
                        File.Delete(
                            backupPath);
                    }

                    File.Replace(
                        tempPath,
                        filePath,
                        backupPath);

                    if (File.Exists(backupPath))
                    {
                        File.Delete(
                            backupPath);
                    }
                }
                else
                {
                    File.Move(
                        tempPath,
                        filePath);
                }

                FileInfo info =
                    new FileInfo(
                        filePath);

                bytesWritten =
                    info.Length;

                Debug.Log(
                    $"[UDT3] Disk Save Written | Path: {filePath} | Bytes: {bytesWritten} | SaveVersion: {runState.SaveVersion}");

                return bytesWritten > 0;
            }
            catch (Exception ex)
            {
                TryDeleteTempFile(
                    tempPath);

                Debug.LogError(
                    $"[UDT3] Disk Save 실패 | Path: {filePath} | {ex.GetType().Name}: {ex.Message}");

                return false;
            }
        }

        public static bool TryLoad(
            string filePath,
            out RunState runState,
            out long bytesRead)
        {
            runState = null;
            bytesRead = 0;

            if (string.IsNullOrWhiteSpace(
                filePath))
            {
                Debug.LogError(
                    "[UDT3] Disk Load 실패 | filePath가 비어 있습니다.");

                return false;
            }

            if (!File.Exists(filePath))
            {
                Debug.LogError(
                    $"[UDT3] Disk Load 실패 | 파일이 없습니다. | Path: {filePath}");

                return false;
            }

            try
            {
                FileInfo info =
                    new FileInfo(
                        filePath);

                bytesRead =
                    info.Length;

                string json =
                    File.ReadAllText(
                        filePath,
                        Encoding.UTF8);

                if (!RunStateJsonSerializer.TryDeserialize(
                    json,
                    out RunState loaded))
                {
                    return false;
                }

                if (!loaded.TryUpgradeLegacyVersion())
                {
                    Debug.LogError(
                        $"[UDT3] Disk Load SaveVersion 불일치 | File: {loaded.SaveVersion} | Runtime: {RunState.CurrentSaveVersion} | Migration: UNSUPPORTED");

                    return false;
                }

                runState =
                    loaded;

                Debug.Log(
                    $"[UDT3] Disk Save Loaded | Path: {filePath} | Bytes: {bytesRead} | SaveVersion: {runState.SaveVersion} | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId}");

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[UDT3] Disk Load 실패 | Path: {filePath} | {ex.GetType().Name}: {ex.Message}");

                return false;
            }
        }

        public static bool TryDeleteDebugSave()
        {
            string path =
                GetDebugSavePath();

            try
            {
                bool existed =
                    File.Exists(path);

                if (existed)
                {
                    File.Delete(path);
                }

                string tempPath =
                    path + ".tmp";

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                string backupPath =
                    path + ".bak";

                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[UDT3] Debug Save 삭제 실패 | Path: {path} | {ex.GetType().Name}: {ex.Message}");

                return false;
            }
        }

        private static void TryDeleteTempFile(
            string tempPath)
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch
            {
                // Best-effort cleanup only.
            }
        }

        private static bool ValidateCandidate(RunState expected, string json)
        {
            return RunStateJsonSerializer.TryDeserialize(json, out RunState restored) &&
                restored.SaveVersion == expected.SaveVersion && restored.RunId == expected.RunId &&
                restored.ProgressionProfileId == expected.ProgressionProfileId &&
                restored.ProgressionDefinitionHash == expected.ProgressionDefinitionHash &&
                restored.TryUpgradeLegacyVersion() && restored.ValidateProgressionProfile();
        }

        private static void PreserveSelectedSaveTarget(string path, string directory)
        {
            if (!File.Exists(path)) return;
            byte[] original = File.ReadAllBytes(path);
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                string digest = BitConverter.ToString(sha.ComputeHash(original)).Replace("-", "").ToLowerInvariant();
                string folder = Path.Combine(directory, "SelectedSaveSnapshots");
                Directory.CreateDirectory(folder);
                string snapshot = Path.Combine(folder, Path.GetFileName(path) + "." + digest + ".json");
                if (!File.Exists(snapshot))
                {
                    using (var output = new FileStream(snapshot, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                    { output.Write(original, 0, original.Length); output.Flush(true); }
                    File.SetLastWriteTimeUtc(snapshot, File.GetLastWriteTimeUtc(path));
                }
                string copied = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(snapshot))).Replace("-", "").ToLowerInvariant();
                if (copied != digest)
                    throw new IOException("The selected slot's preserved snapshot failed verification; the existing save was kept.");
            }
        }

        // The first write after a format upgrade retains the exact old file,
        // including fields that a newer serializer may not understand yet.
        // A content-addressed snapshot is immutable and never replaces an Owner slot.
        private static void PreservePreviousSaveFormat(RunState state, string path, string directory)
        {
            if (!File.Exists(path)) return;
            byte[] original = File.ReadAllBytes(path);
            string originalJson;
            // Match TryLoad's BOM-aware decoding while retaining the exact original bytes in the snapshot.
            using (var input = new MemoryStream(original, false))
            using (var reader = new StreamReader(input, Encoding.UTF8, true)) originalJson = reader.ReadToEnd();
            // Ordinary checkpoints must never turn a failed/unknown load into a fresh save overwrite.
            if (!RunStateJsonSerializer.TryDeserialize(originalJson, out RunState previous))
                throw new IOException("The existing owner save is invalid or uses unsupported rules; it was preserved.");
            int originalVersion = previous.SaveVersion;
            if (!previous.TryUpgradeLegacyVersion() || originalVersion > state.SaveVersion)
                throw new IOException("The existing owner save cannot be validated for replacement; it was preserved.");
            if (previous.RunId != state.RunId || previous.ProgressionProfileId != state.ProgressionProfileId ||
                previous.ProgressionDefinitionHash != state.ProgressionDefinitionHash)
                throw new IOException("An ordinary checkpoint cannot replace another run or change its progression rules.");
            if (originalVersion == state.SaveVersion) return;
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                string digest = BitConverter.ToString(sha.ComputeHash(original)).Replace("-", "").ToLowerInvariant();
                string folder = Path.Combine(directory, "LegacySnapshots");
                Directory.CreateDirectory(folder);
                string snapshot = Path.Combine(folder, Path.GetFileName(path) + ".v" + originalVersion + "." + digest + ".json");
                if (File.Exists(snapshot))
                {
                    string existing = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(snapshot))).Replace("-", "").ToLowerInvariant();
                    if (existing != digest) throw new IOException("An immutable previous-format snapshot differs from its digest.");
                    return;
                }
                using (var output = new FileStream(snapshot, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                { output.Write(original, 0, original.Length); output.Flush(true); }
                string copied = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(snapshot))).Replace("-", "").ToLowerInvariant();
                if (copied != digest) throw new IOException("The immutable previous-format snapshot failed verification.");
                File.SetLastWriteTimeUtc(snapshot, File.GetLastWriteTimeUtc(path));
            }
        }
    }
}
