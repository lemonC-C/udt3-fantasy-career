using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    // Establishes the run's arithmetic before any saved reward/receipt is interpreted.
    // Raw presence is essential: Unity defaults alone cannot distinguish a genuine old file.
    internal static class ProgressionSaveEnvelope
    {
        [Serializable] private sealed class StringToken { public string value; }

        internal static bool ValidateState(RunState run) => run != null &&
            run.SaveVersion == RunState.CurrentSaveVersion && run.ValidateProgressionProfile() && ValidBoundStats(run);

        internal static bool ValidateAndBind(string json, RunState run)
        {
            if (run == null || !TryRoot(json, out var members) ||
                !members.TryGetValue("saveVersion", out string versionToken) ||
                !int.TryParse(versionToken, NumberStyles.None, CultureInfo.InvariantCulture, out int version) ||
                version != run.SaveVersion || version < 3 || version > RunState.CurrentSaveVersion) return false;
            bool hasId = members.TryGetValue("progressionProfileId", out string idToken);
            bool hasHash = members.TryGetValue("progressionDefinitionHash", out string hashToken);
            if (version < 22)
            {
                // Empty/null/duplicate new fields are still a new payload, never evidence of an old file.
                return !hasId && !hasHash && run.TryBindLegacyProgressionProfile() && ValidBoundStats(run);
            }
            if (!hasId || !hasHash || !StringValue(idToken, out string id) ||
                !StringValue(hashToken, out string hash) || string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(hash) ||
                id != run.ProgressionProfileId || hash != run.ProgressionDefinitionHash ||
                !ProgressionProfiles.TryGet(id, hash, out _)) return false;
            return run.TryBindSavedProgressionProfile() && run.ValidateProgressionProfile() && ValidBoundStats(run);
        }

        private static bool ValidBoundStats(RunState run)
        {
            var player = run.PlayerState;
            if (player?.Stats == null || run.ProgressionProfile == null) return false;
            var canonical = PlayerState.CreateDebugInitialState().Stats;
            if (player.Stats.Count != canonical.Count) return false;
            foreach (var stat in canonical)
                if (!player.TryGetStatProgress(stat.StatId.Value, out int value, out int xp) ||
                    !PlanXpSettlement.ValidProgress(value, xp, run.ProgressionProfile) ||
                    (run.ProgressionProfile.UsesCurrentCurriculum && value == 100 && xp != 0)) return false;
            return true;
        }

        private static bool StringValue(string token, out string value)
        {
            value = null;
            if (token == null || token.Length < 2 || token[0] != '"' || token[token.Length - 1] != '"') return false;
            try { value = JsonUtility.FromJson<StringToken>("{\"value\":" + token + "}")?.value; return value != null; }
            catch (ArgumentException) { return false; }
        }

        // Strict root scan rejects duplicate or encoded field names, including malformed missing-field lookalikes.
        // All values are scanned structurally; dialogue string contents can never masquerade as root fields.
        private static bool TryRoot(string json, out Dictionary<string, string> members)
        {
            members = new Dictionary<string, string>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(json)) return false;
            int cursor = 0; White(json, ref cursor);
            if (cursor >= json.Length || json[cursor++] != '{') return false;
            White(json, ref cursor);
            if (cursor < json.Length && json[cursor] == '}') return false;
            while (cursor < json.Length)
            {
                int start = cursor;
                if (!ReadString(json, ref cursor)) return false;
                string name = json.Substring(start + 1, cursor - start - 2);
                if (name.IndexOf('\\') >= 0 || members.ContainsKey(name)) return false;
                White(json, ref cursor);
                if (cursor >= json.Length || json[cursor++] != ':') return false;
                White(json, ref cursor); start = cursor;
                if (!SkipValue(json, ref cursor, 0)) return false;
                members.Add(name, json.Substring(start, cursor - start));
                White(json, ref cursor);
                if (cursor >= json.Length) return false;
                char delimiter = json[cursor++];
                if (delimiter == '}') { White(json, ref cursor); return cursor == json.Length; }
                if (delimiter != ',') return false;
                White(json, ref cursor);
            }
            return false;
        }

        private static bool SkipValue(string json, ref int cursor, int depth)
        {
            if (depth > 64 || cursor >= json.Length) return false;
            char first = json[cursor];
            if (first == '"') return ReadString(json, ref cursor);
            if (first == '{' || first == '[')
            {
                bool obj = first == '{'; char end = obj ? '}' : ']'; cursor++; White(json, ref cursor);
                if (cursor < json.Length && json[cursor] == end) { cursor++; return true; }
                while (cursor < json.Length)
                {
                    if (obj)
                    {
                        if (!ReadString(json, ref cursor)) return false;
                        White(json, ref cursor);
                        if (cursor >= json.Length || json[cursor++] != ':') return false;
                        White(json, ref cursor);
                    }
                    if (!SkipValue(json, ref cursor, depth + 1)) return false;
                    White(json, ref cursor);
                    if (cursor >= json.Length) return false;
                    char delimiter = json[cursor++];
                    if (delimiter == end) return true;
                    if (delimiter != ',') return false;
                    White(json, ref cursor);
                }
                return false;
            }
            foreach (string literal in new[] { "true", "false", "null" })
                if (cursor + literal.Length <= json.Length &&
                    string.CompareOrdinal(json, cursor, literal, 0, literal.Length) == 0)
                { cursor += literal.Length; return true; }
            if (first == '-') cursor++;
            if (cursor >= json.Length || !Digit(json[cursor])) return false;
            if (json[cursor] == '0') cursor++;
            else while (cursor < json.Length && Digit(json[cursor])) cursor++;
            if (cursor < json.Length && json[cursor] == '.')
            {
                cursor++; int fraction = cursor;
                while (cursor < json.Length && Digit(json[cursor])) cursor++;
                if (cursor == fraction) return false;
            }
            if (cursor < json.Length && (json[cursor] == 'e' || json[cursor] == 'E'))
            {
                cursor++;
                if (cursor < json.Length && (json[cursor] == '+' || json[cursor] == '-')) cursor++;
                int exponent = cursor;
                while (cursor < json.Length && Digit(json[cursor])) cursor++;
                if (cursor == exponent) return false;
            }
            return true;
        }

        private static bool ReadString(string json, ref int cursor)
        {
            if (cursor >= json.Length || json[cursor++] != '"') return false;
            while (cursor < json.Length)
            {
                char value = json[cursor++];
                if (value == '"') return true;
                if (value < 0x20) return false;
                if (value != '\\') continue;
                if (cursor >= json.Length) return false;
                char escaped = json[cursor++];
                if (escaped == 'u')
                {
                    if (cursor + 4 > json.Length) return false;
                    for (int n = 0; n < 4; n++)
                    {
                        char hex = json[cursor++];
                        if (!Digit(hex) && !(hex >= 'a' && hex <= 'f') && !(hex >= 'A' && hex <= 'F')) return false;
                    }
                }
                else if ("\"\\/bfnrt".IndexOf(escaped) < 0) return false;
            }
            return false;
        }
        private static bool Digit(char value) => value >= '0' && value <= '9';
        private static void White(string json, ref int cursor)
        { while (cursor < json.Length && (json[cursor] == ' ' || json[cursor] == '\t' || json[cursor] == '\n' || json[cursor] == '\r')) cursor++; }
    }
}
