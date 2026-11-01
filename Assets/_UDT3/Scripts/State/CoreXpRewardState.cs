using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.State
{
    [Serializable] public sealed class CoreXpRewardStatState
    {
        [SerializeField] private string statId;
        [SerializeField] private int beforeValue, beforeXp, afterValue, afterXp, awardedXp;
        [SerializeField] private long discardedXp;
        public string StatId => statId;
        public int BeforeValue => beforeValue;
        public int BeforeXp => beforeXp;
        public int AfterValue => afterValue;
        public int AfterXp => afterXp;
        public int AwardedXp => awardedXp;
        public long DiscardedXp => discardedXp;
        internal CoreXpRewardStatState(StatXpChange change)
        { statId=change.StatId; beforeValue=change.BeforeValue; beforeXp=change.BeforeXp;
            afterValue=change.AfterValue; afterXp=change.AfterXp; awardedXp=change.AwardedXp; discardedXp=change.DiscardedXp; }
        internal StatXpChange Change() => new StatXpChange(statId,beforeValue,beforeXp,afterValue,afterXp,awardedXp,discardedXp);
    }

    [Serializable] public sealed class CoreXpRewardAmountState
    {
        [SerializeField] private string statId;
        [SerializeField] private int xp;
        public string StatId => statId;
        public int Xp => xp;
        internal CoreXpRewardAmountState(string id,int amount) {statId=id;xp=amount;}
    }

    [Serializable] public sealed class CoreXpFrozenRouteState
    {
        [SerializeField] private string responsibilityChoiceId, jobId, styleChoiceId, styleAxis, styleSide;
        [SerializeField] private string resultNodeId, resultStateId, statVariantId, depth, statIdUsed;
        [SerializeField] private int bonusXp;
        [SerializeField] private List<CoreXpRewardAmountState> baseAmounts=new List<CoreXpRewardAmountState>();
        public string ResponsibilityChoiceId => responsibilityChoiceId;
        public string JobId => jobId;
        public string StyleChoiceId => styleChoiceId;
        public string StyleAxis => styleAxis;
        public string StyleSide => styleSide;
        public string ResultNodeId => resultNodeId;
        public string ResultStateId => resultStateId;
        public string StatVariantId => statVariantId;
        public string Depth => depth;
        public string StatIdUsed => statIdUsed;
        public int BonusXp => bonusXp;
        // Derived from already-frozen schema1 values, so V1 saves require no new field.
        public int BaseXp { get { int total=0; if(baseAmounts!=null)foreach(var amount in baseAmounts)if(amount!=null)total+=amount.Xp;return total; } }
        public IReadOnlyList<CoreXpRewardAmountState> BaseAmounts => baseAmounts?.AsReadOnly();
        internal CoreXpFrozenRouteState(CoreXpRewardRoute route)
        {
            responsibilityChoiceId=route.ResponsibilityChoiceId;jobId=route.JobId;styleChoiceId=route.StyleChoiceId;
            styleAxis=route.StyleAxis;styleSide=route.StyleSide;resultNodeId=route.ResultNodeId;resultStateId=route.ResultStateId;
            statVariantId=route.StatVariantId;depth=route.Depth;statIdUsed=route.StatIdUsed;bonusXp=route.BonusXp;
            foreach(var amount in route.BaseAmounts)baseAmounts.Add(new CoreXpRewardAmountState(amount.StatId,amount.Xp));
        }
        internal bool Matches(CoreXpRewardRoute route)
        {
            if(route==null||responsibilityChoiceId!=route.ResponsibilityChoiceId||jobId!=route.JobId||styleChoiceId!=route.StyleChoiceId||
                styleAxis!=route.StyleAxis||styleSide!=route.StyleSide||resultNodeId!=route.ResultNodeId||resultStateId!=route.ResultStateId||
                statVariantId!=route.StatVariantId||depth!=route.Depth||statIdUsed!=route.StatIdUsed||bonusXp!=route.BonusXp||
                baseAmounts==null||baseAmounts.Count!=route.BaseAmounts.Count)return false;
            for(int i=0;i<baseAmounts.Count;i++)if(baseAmounts[i]==null||baseAmounts[i].StatId!=route.BaseAmounts[i].StatId||
                baseAmounts[i].Xp!=route.BaseAmounts[i].Xp)return false;
            return true;
        }
        internal bool Matches(EventMemoryRecord record) => record!=null&&
            responsibilityChoiceId==record.ChosenResponsibilityId.Value&&jobId==record.PrimaryJobId.Value&&
            styleChoiceId==record.ChosenStyleChoiceId.Value&&styleAxis==record.StyleAxis.Value&&styleSide==record.StyleSide.Value&&
            resultStateId==record.ResultStateId.Value&&statVariantId==(record.StatVariantId.Value??"")&&
            depth==record.StatDepthReached.Value&&statIdUsed==(record.StatIdUsed.Value??"");
    }

    [Serializable] public sealed class CoreXpRewardEntryState
    {
        [SerializeField] private string eventId, definitionHash, profileId, profileHash;
        [SerializeField] private int contentVersion, sourceHalfMonth, definitionVersion;
        [SerializeField] private List<CoreXpFrozenRouteState> routes=new List<CoreXpFrozenRouteState>();
        [SerializeField] private List<CoreXpRewardStatState> entryStats=new List<CoreXpRewardStatState>();
        public string EventId => eventId;
        public string DefinitionHash => definitionHash;
        public string ProfileId => profileId;
        public string ProfileHash => profileHash;
        public int ContentVersion => contentVersion;
        public int SourceHalfMonth => sourceHalfMonth;
        public int DefinitionVersion => definitionVersion;
        public IReadOnlyList<CoreXpFrozenRouteState> Routes => routes?.AsReadOnly();
        public IReadOnlyList<CoreXpRewardStatState> EntryStats => entryStats?.AsReadOnly();
        internal CoreXpRewardEntryState(RunState run,CoreXpRewardDefinition definition,CoreXpRewardEvent ev,
            IEnumerable<CoreXpRewardStatState> stats)
        {
            eventId=ev.EventId;contentVersion=ev.ContentVersion;sourceHalfMonth=run.HalfMonthIndex;
            definitionVersion=definition.Version;definitionHash=definition.DefinitionHash;
            profileId=run.ProgressionProfileId;profileHash=run.ProgressionDefinitionHash;
            foreach(var route in ev.Routes)routes.Add(new CoreXpFrozenRouteState(route));
            entryStats.AddRange(stats);
        }
    }

    [Serializable] public sealed class CoreXpRewardReceipt
    {
        [SerializeField] private string eventId, definitionHash, profileId, profileHash;
        [SerializeField] private string responsibilityChoiceId, jobId, styleChoiceId, styleAxis, styleSide;
        [SerializeField] private string resultNodeId, resultStateId, statVariantId, depth, statIdUsed;
        [SerializeField] private int sourceHalfMonth, contentVersion, definitionVersion, baseXp, bonusXp, totalXp;
        [SerializeField] private bool feedbackAcknowledged;
        [SerializeField] private List<CoreXpRewardStatState> statChanges=new List<CoreXpRewardStatState>();
        public string EventId=>eventId;
        public string DefinitionHash=>definitionHash;
        public string ProfileId=>profileId;
        public string ProfileHash=>profileHash;
        public string ResponsibilityChoiceId=>responsibilityChoiceId;
        public string JobId=>jobId;
        public string StyleChoiceId=>styleChoiceId;
        public string StyleAxis=>styleAxis;
        public string StyleSide=>styleSide;
        public string ResultNodeId=>resultNodeId;
        public string ResultStateId=>resultStateId;
        public string StatVariantId=>statVariantId;
        public string Depth=>depth;
        public string StatIdUsed=>statIdUsed;
        public int SourceHalfMonth=>sourceHalfMonth;
        public int ContentVersion=>contentVersion;
        public int DefinitionVersion=>definitionVersion;
        public int BaseXp=>baseXp;
        public int BonusXp=>bonusXp;
        public int TotalXp=>totalXp;
        public bool FeedbackAcknowledged=>feedbackAcknowledged;
        public IReadOnlyList<CoreXpRewardStatState> StatChanges=>statChanges?.AsReadOnly();
        internal CoreXpRewardReceipt(CoreXpRewardEntryState entry,CoreXpFrozenRouteState route,
            IEnumerable<CoreXpRewardStatState> stats)
        {
            eventId=entry.EventId;definitionHash=entry.DefinitionHash;profileId=entry.ProfileId;profileHash=entry.ProfileHash;
            sourceHalfMonth=entry.SourceHalfMonth;contentVersion=entry.ContentVersion;definitionVersion=entry.DefinitionVersion;
            responsibilityChoiceId=route.ResponsibilityChoiceId;jobId=route.JobId;styleChoiceId=route.StyleChoiceId;
            styleAxis=route.StyleAxis;styleSide=route.StyleSide;resultNodeId=route.ResultNodeId;resultStateId=route.ResultStateId;
            statVariantId=route.StatVariantId;depth=route.Depth;statIdUsed=route.StatIdUsed;
            baseXp=route.BaseXp;bonusXp=route.BonusXp;totalXp=baseXp+bonusXp;statChanges.AddRange(stats);
        }
        internal void Acknowledge()=>feedbackAcknowledged=true;
    }

    [Serializable] public sealed class CoreXpRewardState
    {
        [SerializeField] private int schemaVersion;
        [SerializeField] private bool ownedFullAlphaEnabled;
        [SerializeField] private List<string> legacyExcludedEventIds=new List<string>();
        [SerializeField] private List<CoreXpRewardEntryState> entries=new List<CoreXpRewardEntryState>();
        [SerializeField] private List<CoreXpRewardReceipt> receipts=new List<CoreXpRewardReceipt>();
        public int SchemaVersion=>schemaVersion;
        public bool OwnedFullAlphaEnabled=>ownedFullAlphaEnabled;
        public IReadOnlyList<string> LegacyExcludedEventIds=>legacyExcludedEventIds?.AsReadOnly();
        public IReadOnlyList<CoreXpRewardEntryState> Entries=>entries?.AsReadOnly();
        public IReadOnlyList<CoreXpRewardReceipt> Receipts=>receipts?.AsReadOnly();
        public CoreXpRewardReceipt PendingPresentation=>receipts?.Find(r=>r!=null&&!r.FeedbackAcknowledged);
        public CoreXpRewardReceipt Find(string eventId)=>receipts?.Find(r=>r!=null&&r.EventId==eventId);
        public CoreXpRewardEntryState FindEntry(string eventId)=>entries?.Find(e=>e!=null&&e.EventId==eventId);
        public bool IsLegacyExcluded(string eventId)=>legacyExcludedEventIds!=null&&legacyExcludedEventIds.Contains(eventId);
        internal bool HasPayload=>schemaVersion!=0||ownedFullAlphaEnabled||(legacyExcludedEventIds?.Count??0)>0||
            (entries?.Count??0)>0||(receipts?.Count??0)>0;
        internal bool IsFreshDisabled=>schemaVersion==1&&!ownedFullAlphaEnabled&&legacyExcludedEventIds!=null&&
            legacyExcludedEventIds.Count==0&&entries!=null&&entries.Count==0&&receipts!=null&&receipts.Count==0;
        internal static CoreXpRewardState Create()=>new CoreXpRewardState{schemaVersion=1};
        internal void Enable()=>ownedFullAlphaEnabled=true;
        internal void Exclude(string eventId){if(!legacyExcludedEventIds.Contains(eventId))legacyExcludedEventIds.Add(eventId);}
        internal void AddEntry(CoreXpRewardEntryState entry)=>entries.Add(entry);
        internal void AddReceipt(CoreXpRewardReceipt receipt)=>receipts.Add(receipt);
        internal bool RemoveLastReceipt(CoreXpRewardReceipt receipt)
        {if(receipts.Count==0||!ReferenceEquals(receipts[receipts.Count-1],receipt))return false;receipts.RemoveAt(receipts.Count-1);return true;}
    }
}
