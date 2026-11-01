using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    public enum WorldEventPhase { Dialogue, CompetitionSelection, CompetitionPlayback, TeamSelection, Battle, ReadyResult, Result, Acknowledged }

    [Serializable] public sealed class WorldLineState
    {
        public string speakerId, text;
        public WorldLineState(string speaker,string value){speakerId=speaker??"";text=value;}
    }
    [Serializable] internal sealed class WorldLineDocument { public List<WorldLineState> lines=new List<WorldLineState>(); }

    [Serializable] public sealed class WorldEventOccurrenceState
    {
        [SerializeField] internal string ruleId,occurrenceId,title,scriptId,catalogHash,anchorId,friendId,coreEchoId;
        [SerializeField] internal string linesJson="",festivalJson="",battleJson="",cardId="",cardRouteId="";
        [SerializeField] internal WorldCalendarKind kind;
        [SerializeField] internal WorldEventPhase phase;
        [SerializeField] internal int sourceHalfMonth,year,lineIndex;
        [SerializeField] internal bool completed,acknowledged,cardAwarded;
        public string RuleId=>ruleId;
        public string OccurrenceId=>occurrenceId;
        public string Title=>title;
        public WorldCalendarKind Kind=>kind;
        public WorldEventPhase Phase=>phase;
        public int SourceHalfMonth=>sourceHalfMonth;
        public int Year=>year;
        public int LineIndex=>lineIndex;
        public bool Completed=>completed;
        public bool Acknowledged=>acknowledged;
        public bool CardAwarded=>cardAwarded;
        public string CardId=>cardId;
        public string AnchorId=>anchorId;
        public string ReferencedCoreId=>coreEchoId;
        public IReadOnlyList<WorldLineState> Lines
        {get{var doc=JsonUtility.FromJson<WorldLineDocument>(linesJson);return doc?.lines?.AsReadOnly();}}
    }

    /// <summary>Slot-free world-event ledger. Old runs start strictly after their migration half.</summary>
    [Serializable] public sealed class WorldProgressState
    {
        [SerializeField] internal int schemaVersion,notBeforeHalfMonth,activeIndex=-1;
        [SerializeField] internal bool hasCalendar;
        [SerializeField] internal WorldCalendarSnapshot calendarSnapshot=new WorldCalendarSnapshot();
        [SerializeField] internal List<WorldEventOccurrenceState> occurrences=new List<WorldEventOccurrenceState>();
        public int SchemaVersion=>schemaVersion;
        public int NotBeforeHalfMonth=>notBeforeHalfMonth;
        public bool HasCalendar=>hasCalendar;
        // Unity can materialize a schema0 phantom for a null field. Its zero cursor owns nothing.
        public bool HasPayload=>schemaVersion!=0||notBeforeHalfMonth!=0||hasCalendar||activeIndex>0||
            (occurrences?.Count??0)>0||!string.IsNullOrEmpty(calendarSnapshot?.runId);
        public WorldCalendarSnapshot Calendar=>hasCalendar?calendarSnapshot:null;
        public IReadOnlyList<WorldEventOccurrenceState> Occurrences=>occurrences?.AsReadOnly();
        public WorldEventOccurrenceState Active=>activeIndex>=0&&occurrences!=null&&activeIndex<occurrences.Count?occurrences[activeIndex]:null;
        public bool IsActive=>Active!=null&&!Active.acknowledged;
        public static WorldProgressState CreateEmpty(int notBeforeHalfMonth)
        {
            if(notBeforeHalfMonth<0||notBeforeHalfMonth>120)throw new ArgumentOutOfRangeException(nameof(notBeforeHalfMonth));
            return new WorldProgressState{schemaVersion=1,notBeforeHalfMonth=notBeforeHalfMonth};
        }
        public WorldEventOccurrenceState FindAt(int offset)=>occurrences?.Find(x=>x!=null&&x.sourceHalfMonth==offset);
        public WorldEventOccurrenceState Find(string occurrence)=>occurrences?.Find(x=>x!=null&&x.occurrenceId==occurrence);
    }
}
