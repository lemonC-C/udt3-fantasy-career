using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    [Serializable]
    public sealed class BirthdayAttendanceState
    {
        [SerializeField] private string participantId;
        [SerializeField] private bool isFriend;
        [SerializeField] private int attendanceNumber, affinityBefore, affinityDelta;
        public string ParticipantId => participantId;
        public bool IsFriend => isFriend;
        // Friends have no independent attendance counter.
        public int AttendanceNumber => attendanceNumber;
        public int AffinityBefore => affinityBefore;
        public int AffinityDelta => affinityDelta;
        internal BirthdayAttendanceState(string id, bool friend, int attendance, int before)
        { participantId=id; isFriend=friend; attendanceNumber=attendance; affinityBefore=before;
          affinityDelta=Math.Min(BirthdayService.AffinityGain,Math.Max(0,100-before)); }
    }

    [Serializable]
    public sealed class BirthdayOccurrenceState
    {
        [SerializeField] private string occurrenceId;
        [SerializeField] private int halfMonthOffset, calendarYear, birthdayMonth, birthdayDay, celebrationNumber;
        [SerializeField] private int lineIndex, lineCount, fatigueBefore;
        [SerializeField] private bool rewardsCommitted;
        [SerializeField] private List<BirthdayAttendanceState> attendees=new List<BirthdayAttendanceState>();
        public string OccurrenceId => occurrenceId;
        public int HalfMonthOffset => halfMonthOffset;
        public int CalendarYear => calendarYear;
        public int BirthdayMonth => birthdayMonth;
        public int BirthdayDay => birthdayDay;
        public int CelebrationNumber => celebrationNumber;
        public int LineIndex => lineIndex;
        public int LineCount => lineCount;
        public int FatigueBefore => fatigueBefore;
        public bool RewardsCommitted => rewardsCommitted;
        public IReadOnlyList<BirthdayAttendanceState> Attendees => attendees?.AsReadOnly();
        internal BirthdayOccurrenceState(string id,int offset,int year,int month,int day,int number,
            int fatigue,List<BirthdayAttendanceState> participants)
        { occurrenceId=id;halfMonthOffset=offset;calendarYear=year;birthdayMonth=month;birthdayDay=day;
          celebrationNumber=number;fatigueBefore=fatigue;attendees=participants; }
        internal void BindLines(int count) => lineCount=count;
        internal void Advance() => lineIndex++;
        internal void Skip() => lineIndex=lineCount-1;
        internal void Complete() => rewardsCommitted=true;
    }

    [Serializable]
    public sealed class BirthdayXpBonusState
    {
        [SerializeField] private string statId;
        [SerializeField] private int baseXp, extraXp;
        public string StatId => statId;
        public int BaseXp => baseXp;
        public int ExtraXp => extraXp;
        internal BirthdayXpBonusState(string stat,int xp,int extra)
        {statId=stat;baseXp=xp;extraXp=extra;}
    }

    [Serializable]
    public sealed class BirthdayBonusTokenState
    {
        [SerializeField] private string tokenId, occurrenceId, npcId, modeId;
        [SerializeField] private int validHalfMonthOffset, percent;
        [SerializeField] private List<string> eligibleActivityIds=new List<string>();
        [SerializeField] private bool consumed;
        [SerializeField] private int consumedSlotIndex=-1, baseGold, extraGold;
        [SerializeField] private string consumedActivityId="";
        [SerializeField] private List<BirthdayXpBonusState> xpBonuses=new List<BirthdayXpBonusState>();
        public string TokenId => tokenId;
        public string OccurrenceId => occurrenceId;
        public string NpcId => npcId;
        public string ModeId => modeId;
        public int ValidHalfMonthOffset => validHalfMonthOffset;
        public int Percent => percent;
        public IReadOnlyList<string> EligibleActivityIds => eligibleActivityIds?.AsReadOnly();
        public bool Consumed => consumed;
        public int ConsumedSlotIndex => consumedSlotIndex;
        public string ConsumedActivityId => consumedActivityId;
        public int BaseGold => baseGold;
        public int ExtraGold => extraGold;
        public IReadOnlyList<BirthdayXpBonusState> XpBonuses => xpBonuses?.AsReadOnly();
        internal BirthdayBonusTokenState(string occurrence,string npc,string mode,int offset,List<string> activities)
        {occurrenceId=occurrence;npcId=npc;modeId=mode;validHalfMonthOffset=offset;percent=BirthdayService.BonusPercent;
         tokenId=occurrence+"|BONUS|"+npc+"|"+mode;eligibleActivityIds=activities;}
        public bool ContainsActivity(string id) => eligibleActivityIds!=null && eligibleActivityIds.Contains(id);
        internal void Consume(BirthdayActivityBonusQuote quote)
        {consumed=true;consumedSlotIndex=quote.SlotIndex;consumedActivityId=quote.ActivityId;
         baseGold=quote.BaseGold;extraGold=quote.ExtraGold;xpBonuses=new List<BirthdayXpBonusState>();
         foreach(var grant in quote.BaseXp.XpGrants)xpBonuses.Add(new BirthdayXpBonusState(grant.StatId,grant.Xp,
             modeId=="LEARN"?BirthdayService.ExtraAmount(grant.Xp):0));}
    }

    /// <summary>Save24 birthday ledger. It never reads or writes a file.</summary>
    [Serializable]
    public sealed class BirthdayProgressState
    {
        [SerializeField] private int schemaVersion, eligibleFromHalfMonthOffset;
        [SerializeField] private string dialogueFingerprint;
        [SerializeField] private List<BirthdayOccurrenceState> occurrences=new List<BirthdayOccurrenceState>();
        [SerializeField] private List<BirthdayBonusTokenState> bonusTokens=new List<BirthdayBonusTokenState>();
        public int SchemaVersion => schemaVersion;
        public int EligibleFromHalfMonthOffset => eligibleFromHalfMonthOffset;
        public string DialogueFingerprint => dialogueFingerprint;
        public IReadOnlyList<BirthdayOccurrenceState> Occurrences => occurrences?.AsReadOnly();
        public IReadOnlyList<BirthdayBonusTokenState> BonusTokens => bonusTokens?.AsReadOnly();
        public BirthdayOccurrenceState Active => occurrences?.Find(x=>x!=null&&!x.RewardsCommitted);
        public bool IsActive => Active!=null;
        internal bool HasPayload => schemaVersion!=0 || eligibleFromHalfMonthOffset!=0 ||
            !string.IsNullOrEmpty(dialogueFingerprint) || occurrences?.Count>0 || bonusTokens?.Count>0;
        public static BirthdayProgressState Create(int eligibleFromHalfMonthOffset)
        {
            if(eligibleFromHalfMonthOffset<0)throw new ArgumentOutOfRangeException(nameof(eligibleFromHalfMonthOffset));
            return new BirthdayProgressState{schemaVersion=1,eligibleFromHalfMonthOffset=eligibleFromHalfMonthOffset,
                dialogueFingerprint=BirthdayService.ApprovedDialogueFingerprint};
        }
        public bool HasCompletedAt(int offset) => occurrences!=null && occurrences.Exists(x=>x!=null&&x.HalfMonthOffset==offset&&x.RewardsCommitted);
        public BirthdayOccurrenceState FindAt(int offset) => occurrences?.Find(x=>x!=null&&x.HalfMonthOffset==offset);
        public int AttendanceCount(string npcId)
        {
            int count=0;if(occurrences!=null)foreach(var occurrence in occurrences)
                if(occurrence!=null&&occurrence.RewardsCommitted&&occurrence.Attendees!=null)
                    foreach(var attendee in occurrence.Attendees)if(attendee!=null&&!attendee.IsFriend&&attendee.ParticipantId==npcId)count++;
            return count;
        }
        public bool Validate(RunState run,out string reason) => BirthdayService.Validate(run,this,out reason);
        public bool TryValidate(RunState run,out string reason) => Validate(run,out reason);
        internal void Add(BirthdayOccurrenceState occurrence) => occurrences.Add(occurrence);
        internal void AddToken(BirthdayBonusTokenState token) => bonusTokens.Add(token);
    }
}
