using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.State
{
    [Serializable]
    public sealed class CalendarPlacement
    {
        [SerializeField] private string eventId, windowId;
        [SerializeField] private int halfMonthOffset;
        public string EventId => eventId;
        public string WindowId => windowId;
        public int HalfMonthOffset => halfMonthOffset;
        public CalendarPlacement(string eventId, string windowId, int offset)
        { this.eventId = eventId; this.windowId = windowId; halfMonthOffset = offset; }
    }

    // Captured once at a fresh run. Resume consumes the recorded dates, never rerolls them.
    [Serializable]
    public sealed class CalendarPlacementState
    {
        [SerializeField] private int schemaVersion, runSeed;
        [SerializeField] private string rulesFingerprint = "", birthdaySnapshot = "";
        [SerializeField] private List<CalendarPlacement> placements = new List<CalendarPlacement>();
        public CalendarPlacementState() { }
        public bool HasPayload => schemaVersion != 0 || runSeed != 0 || !string.IsNullOrEmpty(rulesFingerprint) ||
            !string.IsNullOrEmpty(birthdaySnapshot) || placements != null && placements.Count != 0;
        public int RunSeed => runSeed;
        public string RulesFingerprint => rulesFingerprint;
        public string BirthdaySnapshot => birthdaySnapshot;
        public IReadOnlyList<CalendarPlacement> Placements => placements?.AsReadOnly();
        public CalendarPlacement Find(string eventId) => placements?.Find(x => x != null && x.EventId == eventId);
        public CalendarPlacementState(int seed, string fingerprint, string birthday, List<CalendarPlacement> entries)
        { schemaVersion = 1; runSeed = seed; rulesFingerprint = fingerprint; birthdaySnapshot = birthday ?? "";
            placements = entries == null ? null : new List<CalendarPlacement>(entries); }
        public bool IsValid(int seed, string birthday)
        {
            if (schemaVersion != 1 || seed != runSeed || birthdaySnapshot != (birthday ?? "") ||
                string.IsNullOrEmpty(rulesFingerprint) || placements == null || placements.Count == 0) return false;
            var events = new HashSet<string>(StringComparer.Ordinal);
            var windows = new HashSet<string>(StringComparer.Ordinal);
            var dates = new HashSet<int>();
            foreach (var entry in placements)
                if (entry == null || !ValidId(entry.EventId) || !ValidId(entry.WindowId) ||
                    !events.Add(entry.EventId) || !windows.Add(entry.WindowId) ||
                    entry.HalfMonthOffset < 0 || !dates.Add(entry.HalfMonthOffset)) return false;
            return true;
        }
        private static bool ValidId(string value)
        { if (string.IsNullOrWhiteSpace(value)) return false; foreach (char c in value) if (char.IsWhiteSpace(c)) return false; return true; }
    }
}
