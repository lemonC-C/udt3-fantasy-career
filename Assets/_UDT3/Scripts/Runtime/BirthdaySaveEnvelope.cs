using System;
using System.Collections.Generic;
using System.Globalization;
using UDT3.State;
using UnityEngine;

namespace UDT3.Runtime
{
    // Presence/type checks complement Unity defaults. Missing fields must not
    // fabricate an empty birthday ledger or silently erase a frozen wage bonus.
    internal static class BirthdaySaveEnvelope
    {
        [Serializable] private sealed class StringToken { public string value; }

        internal static bool ValidateState(RunState run)
        {
            if (run == null) return false;
            if (run.SaveVersion < 24)
            {
                // Unity can materialize an omitted inline class as a schema-zero
                // sentinel. Only the raw guard below can prove the field was absent.
                if (run.Birthdays != null && run.Birthdays.HasPayload) return false;
            }
            else if (run.SaveVersion != RunState.CurrentSaveVersion || run.Birthdays == null ||
                !run.Birthdays.Validate(run, out _)) return false;
            var inputs = run.LifeProgress?.Settlement?.ResourceInputs;
            if (run.SaveVersion >= 24 && run.LifeProgress?.Settlement != null &&
                run.LifeProgress.ResourceMode == LifeResourceMode.Resources &&
                (inputs == null || run.LifeProgress.ActivityIds == null ||
                 inputs.Count != run.LifeProgress.ActivityIds.Count)) return false;
            if (inputs != null) foreach (var input in inputs)
                if (input == null || (input.WageBonusPercent != 0 && input.WageBonusPercent != 25) ||
                    (!input.IsWage && input.WageBonusPercent != 0) ||
                    (run.SaveVersion < 24 && input.WageBonusPercent != 0)) return false;
            return run.SaveVersion < 24 || ValidateFrozenWorkReservations(run, inputs);
        }

        private static bool ValidateFrozenWorkReservations(RunState run, IReadOnlyList<LifeResourceInputState> inputs)
        {
            if (inputs == null || inputs.Count == 0) return true;
            var life = run.LifeProgress; var settlement = life?.Settlement;
            if (settlement == null || life.ActivityIds == null || inputs.Count != life.ActivityIds.Count ||
                life.HalfMonthOffset != run.HalfMonthIndex) return false;
            for (int slot = 0; slot < inputs.Count; slot++)
            {
                var input = inputs[slot];
                if (input == null || input.ActivityId != life.ActivityIds[slot]) return false;
                BirthdayBonusTokenState reservation = null;
                foreach (var token in run.Birthdays.BonusTokens)
                {
                    if (token.ModeId != "WORK" || token.ValidHalfMonthOffset != life.HalfMonthOffset ||
                        !token.ContainsActivity(input.ActivityId)) continue;
                    bool first = true;
                    for (int previous = 0; previous < slot; previous++)
                        if (token.ContainsActivity(life.ActivityIds[previous])) { first = false; break; }
                    if (!first) continue;
                    if (reservation != null) return false;
                    reservation = token;
                }
                bool shouldHaveBonus = reservation != null;
                if (input.WageBonusPercent != (shouldHaveBonus ? 25 : 0) || (shouldHaveBonus && !input.IsWage)) return false;
                if (!shouldHaveBonus) continue;
                bool paid = slot < settlement.NextSlotIndex;
                if (paid ? !reservation.Consumed || reservation.ConsumedSlotIndex != slot ||
                    reservation.ConsumedActivityId != input.ActivityId : reservation.Consumed) return false;
            }
            return true;
        }

        internal static bool Validate(string json, RunState run)
        {
            if (!ValidateState(run) || !Object(json, out var root)) return false;
            bool hasBirthday = root.TryGetValue("birthdayProgress", out string payload);
            // A legacy file has no birthday field at all, including no explicit null.
            if (run.SaveVersion < 24)
                return !hasBirthday && ValidateFrozenResources(root, run, false);
            var state = run.Birthdays;
            if (!hasBirthday || !Object(payload, out _) ||
                !Integer(payload, "schemaVersion", state.SchemaVersion) ||
                !Integer(payload, "eligibleFromHalfMonthOffset", state.EligibleFromHalfMonthOffset) ||
                !Text(payload, "dialogueFingerprint", state.DialogueFingerprint) ||
                !Items(payload, "occurrences", state.Occurrences.Count, out var occurrences) ||
                !Items(payload, "bonusTokens", state.BonusTokens.Count, out var tokens)) return false;
            for (int i = 0; i < occurrences.Count; i++)
            {
                var jsonOccurrence = occurrences[i]; var occurrence = state.Occurrences[i];
                if (!Object(jsonOccurrence, out _) ||
                    !Text(jsonOccurrence, "occurrenceId", occurrence.OccurrenceId) ||
                    !Integer(jsonOccurrence, "halfMonthOffset", occurrence.HalfMonthOffset) ||
                    !Integer(jsonOccurrence, "calendarYear", occurrence.CalendarYear) ||
                    !Integer(jsonOccurrence, "birthdayMonth", occurrence.BirthdayMonth) ||
                    !Integer(jsonOccurrence, "birthdayDay", occurrence.BirthdayDay) ||
                    !Integer(jsonOccurrence, "celebrationNumber", occurrence.CelebrationNumber) ||
                    !Integer(jsonOccurrence, "lineIndex", occurrence.LineIndex) ||
                    !Integer(jsonOccurrence, "lineCount", occurrence.LineCount) ||
                    !Integer(jsonOccurrence, "fatigueBefore", occurrence.FatigueBefore) ||
                    !Boolean(jsonOccurrence, "rewardsCommitted", occurrence.RewardsCommitted) ||
                    !Items(jsonOccurrence, "attendees", occurrence.Attendees.Count, out var attendees)) return false;
                for (int j = 0; j < attendees.Count; j++)
                {
                    var item = attendees[j]; var attendee = occurrence.Attendees[j];
                    if (!Object(item, out _) || !Text(item, "participantId", attendee.ParticipantId) ||
                        !Boolean(item, "isFriend", attendee.IsFriend) ||
                        !Integer(item, "attendanceNumber", attendee.AttendanceNumber) ||
                        !Integer(item, "affinityBefore", attendee.AffinityBefore) ||
                        !Integer(item, "affinityDelta", attendee.AffinityDelta)) return false;
                }
            }
            for (int i = 0; i < tokens.Count; i++)
            {
                var item = tokens[i]; var token = state.BonusTokens[i];
                if (!Object(item, out _) || !Text(item, "tokenId", token.TokenId) ||
                    !Text(item, "occurrenceId", token.OccurrenceId) ||
                    !Text(item, "npcId", token.NpcId) || !Text(item, "modeId", token.ModeId) ||
                    !Integer(item, "validHalfMonthOffset", token.ValidHalfMonthOffset) ||
                    !Integer(item, "percent", token.Percent) ||
                    !StringArray(item, "eligibleActivityIds", token.EligibleActivityIds) ||
                    !Boolean(item, "consumed", token.Consumed) ||
                    !Integer(item, "consumedSlotIndex", token.ConsumedSlotIndex) ||
                    !Text(item, "consumedActivityId", token.ConsumedActivityId) ||
                    !Integer(item, "baseGold", token.BaseGold) ||
                    !Integer(item, "extraGold", token.ExtraGold) ||
                    !Items(item, "xpBonuses", token.XpBonuses.Count, out var bonuses)) return false;
                for (int j = 0; j < bonuses.Count; j++)
                {
                    var bonus = token.XpBonuses[j];
                    if (!Object(bonuses[j], out _) || !Text(bonuses[j], "statId", bonus.StatId) ||
                        !Integer(bonuses[j], "baseXp", bonus.BaseXp) ||
                        !Integer(bonuses[j], "extraXp", bonus.ExtraXp)) return false;
                }
            }
            return ValidateFrozenResources(root, run, true);
        }

        private static bool ValidateFrozenResources(Dictionary<string, string> root, RunState run, bool current)
        {
            var expected = run.LifeProgress?.Settlement?.ResourceInputs;
            if (expected == null) return true; // XP-only/unstarted plans have no frozen resource inputs.
            if (!root.TryGetValue("lifeProgress", out var life) ||
                !MemoryCardSaveEnvelope.Member(life, "settlement", out var settlement) ||
                !Items(settlement, "resourceInputs", expected.Count, out var inputs)) return false;
            for (int i = 0; i < inputs.Count; i++)
            {
                var input = expected[i];
                if (!Object(inputs[i], out var fields)) return false;
                bool present = fields.TryGetValue("wageBonusPercent", out string percent);
                if (current)
                {
                    if (!present || !IntegerToken(percent, input.WageBonusPercent) ||
                        !Text(inputs[i], "activityId", input.ActivityId) ||
                        !NullableText(inputs[i], "efficiencyStatId", input.EfficiencyStatId) ||
                        !Integer(inputs[i], "goldDeltaBase", input.GoldDeltaBase) ||
                        !Integer(inputs[i], "energyCost", input.EnergyCost) ||
                        !Integer(inputs[i], "fatigueDelta", input.FatigueDelta) ||
                        !Boolean(inputs[i], "isWage", input.IsWage)) return false;
                }
                else if (present && !IntegerToken(percent, 0)) return false;
            }
            return true;
        }

        private static bool Integer(string json, string field, int expected) =>
            MemoryCardSaveEnvelope.Member(json, field, out var value) && IntegerToken(value, expected);
        private static bool IntegerToken(string token, int expected) =>
            int.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int parsed) &&
            token == parsed.ToString(CultureInfo.InvariantCulture) && parsed == expected;
        private static bool Boolean(string json, string field, bool expected) =>
            MemoryCardSaveEnvelope.Member(json, field, out var value) && value == (expected ? "true" : "false");
        private static bool Text(string json, string field, string expected) => expected != null &&
            MemoryCardSaveEnvelope.Member(json, field, out var value) && StringValue(value, out var actual) && actual == expected;
        private static bool NullableText(string json, string field, string expected) =>
            MemoryCardSaveEnvelope.Member(json, field, out var value) &&
            (expected == null ? value == "null" || StringValue(value, out var empty) && empty == "" :
                StringValue(value, out var actual) && actual == expected);
        private static bool StringValue(string token, out string value)
        {
            value = null;
            if (string.IsNullOrEmpty(token) || token.Length < 2 || token[0] != '"' || token[token.Length - 1] != '"') return false;
            try { value = JsonUtility.FromJson<StringToken>("{\"value\":" + token + "}")?.value; return value != null; }
            catch (ArgumentException) { return false; }
        }
        private static bool StringArray(string json, string field, IReadOnlyList<string> expected)
        {
            if (expected == null || !Items(json, field, expected.Count, out var items)) return false;
            for (int i = 0; i < items.Count; i++)
                if (!StringValue(items[i], out var value) || value != expected[i]) return false;
            return true;
        }
        private static bool Items(string json, string field, int count, out List<string> items)
        {
            items = null;
            return MemoryCardSaveEnvelope.Member(json, field, out var value) &&
                MemoryCardSaveEnvelope.Array(value, out items) && items.Count == count;
        }

        // Literal, unique member names at this object boundary. Member/Array are
        // reused for typed fields; this scan also catches duplicate optional legacy
        // fields, which must not be confused with an absent field.
        private static bool Object(string json, out Dictionary<string, string> members)
        {
            members = new Dictionary<string, string>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(json)) return false;
            int cursor = 0; White(json, ref cursor);
            if (cursor >= json.Length || json[cursor++] != '{') return false;
            White(json, ref cursor);
            if (cursor < json.Length && json[cursor] == '}')
            { cursor++; White(json, ref cursor); return cursor == json.Length; }
            while (cursor < json.Length)
            {
                int start = cursor;
                if (!ReadString(json, ref cursor)) return false;
                string key = json.Substring(start + 1, cursor - start - 2);
                if (key.IndexOf('\\') >= 0 || members.ContainsKey(key)) return false;
                White(json, ref cursor);
                if (cursor >= json.Length || json[cursor++] != ':') return false;
                White(json, ref cursor); start = cursor;
                if (!SkipValue(json, ref cursor)) return false;
                members.Add(key, json.Substring(start, cursor - start).Trim());
                White(json, ref cursor);
                if (cursor >= json.Length) return false;
                char end = json[cursor++];
                if (end == '}') { White(json, ref cursor); return cursor == json.Length; }
                if (end != ',') return false;
                White(json, ref cursor);
            }
            return false;
        }
        private static bool SkipValue(string json, ref int cursor)
        {
            if (cursor >= json.Length) return false;
            if (json[cursor] == '"') return ReadString(json, ref cursor);
            if (json[cursor] == '{' || json[cursor] == '[')
            {
                var close = new Stack<char>(); close.Push(json[cursor++] == '{' ? '}' : ']');
                while (cursor < json.Length)
                {
                    char value = json[cursor];
                    if (value == '"') { if (!ReadString(json, ref cursor)) return false; continue; }
                    cursor++;
                    if (value == '{' || value == '[') close.Push(value == '{' ? '}' : ']');
                    else if (value == '}' || value == ']')
                    { if (close.Count == 0 || close.Pop() != value) return false; if (close.Count == 0) return true; }
                }
                return false;
            }
            int start = cursor;
            while (cursor < json.Length && json[cursor] != ',' && json[cursor] != '}' && json[cursor] != ']') cursor++;
            return json.Substring(start, cursor - start).Trim().Length > 0;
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
                    for (int i = 0; i < 4; i++)
                    { char hex = json[cursor++]; if (!(hex >= '0' && hex <= '9') && !(hex >= 'a' && hex <= 'f') && !(hex >= 'A' && hex <= 'F')) return false; }
                }
                else if ("\"\\/bfnrt".IndexOf(escaped) < 0) return false;
            }
            return false;
        }
        private static void White(string json, ref int cursor)
        { while (cursor < json.Length && (json[cursor] == ' ' || json[cursor] == '\t' || json[cursor] == '\n' || json[cursor] == '\r')) cursor++; }
    }
}
