using System;
using System.Collections.Generic;
using System.Globalization;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public sealed class BirthdayActivityBonusQuote
    {
        public string TokenId { get; }
        public int HalfMonthOffset { get; }
        public int SlotIndex { get; }
        public string ActivityId => BaseXp.ActivityId;
        public int BaseGold { get; }
        public int ExtraGold { get; }
        public ActivityGrowthInput BaseXp { get; }
        public IReadOnlyList<ActivityStatXpGrant> ExtraXp { get; }
        public int TotalExtraXp {get{int sum=0;foreach(var x in ExtraXp)sum=checked(sum+x.Xp);return sum;}}
        internal BirthdayActivityBonusQuote(BirthdayBonusTokenState token,int offset,int slot,int gold,ActivityGrowthInput xp)
        {
            TokenId=token.TokenId;HalfMonthOffset=offset;SlotIndex=slot;BaseGold=gold;BaseXp=xp;
            ExtraGold=token.ModeId=="WORK"?BirthdayService.ExtraAmount(gold):0;
            var extra=new List<ActivityStatXpGrant>();foreach(var grant in xp.XpGrants)
                extra.Add(new ActivityStatXpGrant(grant.StatId,token.ModeId=="LEARN"?BirthdayService.ExtraAmount(grant.Xp):0));
            ExtraXp=extra.AsReadOnly();
        }
    }

    /// <summary>One main-thread birthday command; the caller persists the whole RunState atomically.</summary>
    public static class BirthdayService
    {
        public const int AffinityGain=10, BonusPercent=25;
        public const string ApprovedDialogueFingerprint="d1a168934030a704dceac0b7fb535d2600beefcd47eb9612ad14883aff2382d2";
        static readonly LifeCalendar RecurringDates=new LifeCalendar(1,1,1);
        public static int ExtraAmount(int baseAmount)
        {if(baseAmount<0)throw new ArgumentOutOfRangeException(nameof(baseAmount));return checked((int)((long)baseAmount*BonusPercent/100));}
        public static bool TryParseBirthday(string value,out int month,out int day)
        {
            month=day=0;if(value==null||value.Length!=5||value[2]!='-')return false;
            return int.TryParse(value.Substring(0,2),NumberStyles.None,CultureInfo.InvariantCulture,out month)&&
                int.TryParse(value.Substring(3,2),NumberStyles.None,CultureInfo.InvariantCulture,out day)&&RecurringDates.IsValidBirthday(month,day);
        }
        public static bool HasMet(RunState run,string npcId)
        {
            if(run==null||!BirthdayDialogueCatalog.IsRegularNpcId(npcId))return false;
            if(run.RoutineDialogue?.HasCompletedForNpc(npcId)==true ||
                (run.RelationStates?.Find(npcId)?.LastMeaningfulInteractionIndex??-1)>=0)return true;
            // Onboarding, actual recovery and receiver handovers are unscheduled meetings.
            // A bare affinity value, or this birthday's own reward, is never meeting evidence.
            if(run.TrustQuests?.AffinityGains!=null)foreach(var receipt in run.TrustQuests.AffinityGains)
                if(receipt!=null&&receipt.NpcId==npcId&&receipt.RequestedAmount>0&&
                    !string.IsNullOrWhiteSpace(receipt.SourceOccurrenceId)&&
                    !receipt.SourceOccurrenceId.StartsWith("Birthday1|",StringComparison.Ordinal))return true;
            return false;
        }
        static string OccurrenceId(RunState run,int calendarYear,int month,int day) =>
            "Birthday1|"+run.RunId+"|"+calendarYear.ToString(CultureInfo.InvariantCulture)+"-"+month.ToString("00",CultureInfo.InvariantCulture)+"-"+day.ToString("00",CultureInfo.InvariantCulture);
        static bool Fail(string code,out string reason){reason=code;return false;}
        static bool ValidRun(RunState run,out string reason) => Validate(run,run?.Birthdays,out reason);
        static bool CombatAllowsBirthday(RunState run) => run.CombatProgress==null ||
            run.CombatProgress.Phase==CombatFlowPhase.Completed ||
            run.CombatProgress.Phase==CombatFlowPhase.AdvanceCalendar && run.CombatProgress.SourceHalfMonth==run.HalfMonthIndex;

        public static bool TryGetDialogue(BirthdayOccurrenceState occurrence,out BirthdayDialogueSequence sequence,out string reason)
        {
            sequence=null;if(occurrence?.Attendees==null)return Fail("BIRTHDAY_ATTENDEES_MISSING",out reason);
            var ids=new List<string>();var counts=new List<int>();foreach(var attendee in occurrence.Attendees)
                if(attendee!=null&&!attendee.IsFriend){ids.Add(attendee.ParticipantId);counts.Add(attendee.AttendanceNumber);}
            if(!BirthdayDialogueCatalog.TryLoad(out var catalog,out reason))return false;
            return catalog.TryCompose(occurrence.CelebrationNumber,ids,counts,out sequence,out reason);
        }
        public static bool TryBegin(RunState run,LifeCalendar calendar,out BirthdayOccurrenceState occurrence,out string reason)
        {
            occurrence=null;if(!ValidRun(run,out reason))return false;
            if(!ValidateCalendarBinding(run,calendar,out reason))return false;
            if(run.Birthdays.IsActive){occurrence=run.Birthdays.Active;return true;}
            // No due event is an ordinary result, not an error. Never synthesize missed birthdays.
            if(run.HalfMonthIndex<run.Birthdays.EligibleFromHalfMonthOffset || run.HalfMonthIndex>=calendar.TotalHalfMonths ||
                run.Birthdays.FindAt(run.HalfMonthIndex)!=null || !TryParseBirthday(run.PlayerState.Birthday,out int month,out int day))
            {reason="";return false;}
            var date=calendar.GetDate(run.HalfMonthIndex);
            if(date.Month!=month || date.Half!=(day<=15?1:2)){reason="";return false;}
            var life=run.LifeProgress;
            if(run.LifeCoreVisitActive || life==null || !life.IsConfirmed || life.Settlement==null ||
                life.Settlement.NextSlotIndex!=(life.ActivityIds?.Count??-1) ||
                run.RoutineDialogue?.HasActive==true && run.RoutineDialogue.Active?.CompletionCommitted!=true ||
                run.ExplorationProgress?.IsRecoveryPending==true ||
                run.ExplorationProgress?.HasPayload==true && !run.ExplorationProgress.IsSettled ||
                !CombatAllowsBirthday(run))
                return Fail("BIRTHDAY_UNSAFE_ACTIVITY_BOUNDARY",out reason);
            var attendees=new List<BirthdayAttendanceState>();
            foreach(var friend in BirthdayDialogueCatalog.FixedFriendIds)
                attendees.Add(new BirthdayAttendanceState(friend,true,0,run.RelationStates.GetFamiliarityOrDefault(friend)));
            var candidates=new List<string>();foreach(var npc in BirthdayDialogueCatalog.RegularNpcIds)if(HasMet(run,npc))candidates.Add(npc);
            candidates.Sort((a,b)=>{int score=run.RelationStates.GetFamiliarityOrDefault(b).CompareTo(run.RelationStates.GetFamiliarityOrDefault(a));return score!=0?score:StringComparer.Ordinal.Compare(a,b);});
            for(int i=0;i<Math.Min(2,candidates.Count);i++)
            {var npc=candidates[i];attendees.Add(new BirthdayAttendanceState(npc,false,run.Birthdays.AttendanceCount(npc)+1,run.RelationStates.GetFamiliarityOrDefault(npc)));}
            occurrence=new BirthdayOccurrenceState(OccurrenceId(run,date.CalendarYear,month,day),run.HalfMonthIndex,date.CalendarYear,month,day,
                run.Birthdays.Occurrences.Count+1,run.PlayerState.Fatigue,attendees);
            if(!TryGetDialogue(occurrence,out var sequence,out reason)){occurrence=null;return false;}
            occurrence.BindLines(sequence.TotalLineCount);run.Birthdays.Add(occurrence);reason="";return true;
        }
        public static bool TryAdvance(RunState run,string occurrenceId,int expectedLineIndex,out string reason)
        {
            if(!ValidRun(run,out reason))return false;var active=run.Birthdays.Active;
            if(active==null||active.OccurrenceId!=occurrenceId||active.LineIndex!=expectedLineIndex)return Fail("BIRTHDAY_CURSOR_CHANGED",out reason);
            if(active.LineIndex>=active.LineCount-1)return Fail("BIRTHDAY_DIALOGUE_END",out reason);
            active.Advance();reason="";return true;
        }
        public static bool TrySkipToLast(RunState run,string occurrenceId,out string reason)
        {
            if(!ValidRun(run,out reason))return false;var active=run.Birthdays.Active;
            if(active==null||active.OccurrenceId!=occurrenceId)return Fail("BIRTHDAY_CURSOR_CHANGED",out reason);
            active.Skip();reason="";return true;
        }
        public static bool TryComplete(RunState run,LifeCalendar calendar,string occurrenceId,out string reason) =>
            TryComplete(run,calendar,occurrenceId,Array.Empty<PlanActivityCard>(),out reason);
        public static bool TryComplete(RunState run,LifeCalendar calendar,string occurrenceId,
            IReadOnlyList<PlanActivityCard> eligibleBonusActivities,out string reason)
        {
            if(!ValidRun(run,out reason)||!ValidateCalendarBinding(run,calendar,out reason))return false;
            if(eligibleBonusActivities==null)return Fail("BIRTHDAY_BONUS_ELIGIBILITY_MISSING",out reason);
            var occurrence=run.Birthdays.FindAt(run.HalfMonthIndex);
            if(occurrence==null||occurrence.OccurrenceId!=occurrenceId)return Fail("BIRTHDAY_OCCURRENCE_MISMATCH",out reason);
            if(occurrence.RewardsCommitted){reason="";return true;}
            if(occurrence.LineIndex!=occurrence.LineCount-1 || run.PlayerState.Fatigue!=occurrence.FatigueBefore ||
                !run.ValidateTrustQuestEnvelope())return Fail("BIRTHDAY_REWARD_BOUNDARY_CHANGED",out reason);
            foreach(var attendee in occurrence.Attendees)
                if(run.RelationStates.GetFamiliarityOrDefault(attendee.ParticipantId)!=attendee.AffinityBefore)
                    return Fail("BIRTHDAY_AFFINITY_CHANGED",out reason);
            var tokens=new List<BirthdayBonusTokenState>();
            if(run.HalfMonthIndex+1<calendar.TotalHalfMonths)foreach(var attendee in occurrence.Attendees)
            {
                if(attendee.IsFriend)continue;
                foreach(var mode in new[]{"WORK","LEARN"})
                {
                    var ids=new List<string>();foreach(var card in eligibleBonusActivities)
                        if(card!=null&&card.OwnerNpcId.Value==attendee.ParticipantId&&card.ModeId.Value==mode&&!ids.Contains(card.ActivityId.Value))ids.Add(card.ActivityId.Value);
                    if(ids.Count==0)continue;ids.Sort(StringComparer.Ordinal);
                    tokens.Add(new BirthdayBonusTokenState(occurrenceId,attendee.ParticipantId,mode,run.HalfMonthIndex+1,ids));
                }
            }
            // All participant and resource checks precede mutation. The owner saves this one snapshot.
            foreach(var attendee in occurrence.Attendees)
            {
                if(attendee.IsFriend)run.RelationStates.GetOrCreate(attendee.ParticipantId).TryAddCappedUnscheduledFamiliarity(AffinityGain,out _,out _);
                else if(!TrustQuestService.TryRecordUnscheduledAffinity(run,attendee.ParticipantId,AffinityGain,occurrenceId,out _,out reason))return false;
            }
            if(!run.PlayerState.TryClearFatigueForBirthday(occurrence.FatigueBefore))return Fail("BIRTHDAY_FATIGUE_CHANGED",out reason);
            foreach(var token in tokens)run.Birthdays.AddToken(token);occurrence.Complete();reason="";return true;
        }
        public static BirthdayBonusTokenState FindAvailableBonus(RunState run,PlanActivityCard card,int offset)
        {
            if(run?.Birthdays?.BonusTokens==null||card==null||run.Birthdays.IsActive)return null;
            foreach(var token in run.Birthdays.BonusTokens)if(token!=null&&!token.Consumed&&token.ValidHalfMonthOffset==offset&&
                token.NpcId==card.OwnerNpcId.Value&&token.ModeId==card.ModeId.Value&&token.ContainsActivity(card.ActivityId.Value))return token;
            return null;
        }
        public static bool TryQuoteBonus(RunState run,PlanActivityCard card,int slot,int baseGold,ActivityGrowthInput baseXp,
            out BirthdayActivityBonusQuote quote,out string reason)
        {
            quote=null;if(!ValidRun(run,out reason))return false;
            if(card==null||baseXp==null||baseXp.ActivityId!=card.ActivityId.Value||slot<0||slot>3)return Fail("BIRTHDAY_BONUS_INPUT",out reason);
            var token=FindAvailableBonus(run,card,run.HalfMonthIndex);if(token==null){reason="";return true;}
            try{baseXp.Validate();if(token.ModeId=="WORK"&&baseGold<0)return Fail("BIRTHDAY_WAGE_INPUT",out reason);
                quote=new BirthdayActivityBonusQuote(token,run.HalfMonthIndex,slot,baseGold,baseXp);}
            catch(ArgumentException){return Fail("BIRTHDAY_BONUS_INPUT",out reason);}
            catch(InvalidOperationException){return Fail("BIRTHDAY_BONUS_INPUT",out reason);}
            catch(OverflowException){return Fail("BIRTHDAY_BONUS_OVERFLOW",out reason);}
            reason="";return true;
        }
        public static bool TryConsumeBonus(RunState run,BirthdayActivityBonusQuote quote,out string reason)
        {
            if(!ValidRun(run,out reason))return false;
            if(quote==null||quote.HalfMonthOffset!=run.HalfMonthIndex)return Fail("BIRTHDAY_BONUS_QUOTE_MISSING",out reason);
            BirthdayBonusTokenState token=null;foreach(var item in run.Birthdays.BonusTokens)if(item.TokenId==quote.TokenId){token=item;break;}
            if(token==null||token.ValidHalfMonthOffset!=run.HalfMonthIndex||!token.ContainsActivity(quote.ActivityId))return Fail("BIRTHDAY_BONUS_TOKEN_MISMATCH",out reason);
            if(token.Consumed)
            {
                if(token.ConsumedSlotIndex!=quote.SlotIndex||token.ConsumedActivityId!=quote.ActivityId)
                    return Fail("BIRTHDAY_BONUS_ALREADY_USED",out reason);
                reason="";return true;
            }
            if(!ReceiptMatches(run,quote.SlotIndex,quote.ActivityId,quote.BaseGold,quote.ExtraGold,quote.BaseXp,token.ModeId))
                return Fail("BIRTHDAY_BONUS_SETTLEMENT_MISSING",out reason);
            token.Consume(quote);reason="";return true;
        }
        static bool ReceiptMatches(RunState run,int slot,string activity,int baseGold,int extraGold,ActivityGrowthInput baseXp,string mode)
        {
            var receipts=run.LifeProgress?.Settlement?.Receipts;
            if(receipts==null||slot<0||slot>=receipts.Count)return false;var receipt=receipts[slot];
            if(receipt==null||receipt.SlotIndex!=slot||receipt.ActivityId!=activity||!receipt.HasResources||
                (long)receipt.Resources.AfterGold-receipt.Resources.BeforeGold!=(long)baseGold+extraGold)return false;
            var actual=new Dictionary<string,int>(StringComparer.Ordinal);
            if(!string.IsNullOrEmpty(receipt.StatId))actual.Add(receipt.StatId,receipt.AwardedXp);
            if(receipt.AdditionalStatReceipts==null)return false;foreach(var grant in receipt.AdditionalStatReceipts)
                if(grant==null||actual.ContainsKey(grant.StatId))return false;else actual.Add(grant.StatId,grant.AwardedXp);
            if(actual.Count!=baseXp.XpGrants.Count)return false;foreach(var grant in baseXp.XpGrants)
                if(!actual.TryGetValue(grant.StatId,out int awarded)||awarded!=(long)grant.Xp+(mode=="LEARN"?ExtraAmount(grant.Xp):0))return false;
            return true;
        }
        public static bool ValidateCalendarBinding(RunState run,LifeCalendar calendar,out string reason)
        {
            if(run?.Birthdays==null||calendar==null||run.Birthdays.Occurrences==null||run.Birthdays.BonusTokens==null||
                run.Birthdays.EligibleFromHalfMonthOffset<0||run.Birthdays.EligibleFromHalfMonthOffset>calendar.TotalHalfMonths)
                return Fail("BIRTHDAY_CALENDAR_MISSING",out reason);
            foreach(var occurrence in run.Birthdays.Occurrences)
            {
                if(occurrence==null||occurrence.HalfMonthOffset<0||occurrence.HalfMonthOffset>=calendar.TotalHalfMonths)
                    return Fail("BIRTHDAY_CALENDAR_OFFSET",out reason);
                var date=calendar.GetDate(occurrence.HalfMonthOffset);
                if(date.CalendarYear!=occurrence.CalendarYear||date.Month!=occurrence.BirthdayMonth||
                    date.Half!=(occurrence.BirthdayDay<=15?1:2))return Fail("BIRTHDAY_CALENDAR_DATE",out reason);
            }
            foreach(var token in run.Birthdays.BonusTokens)
                if(token==null||token.ValidHalfMonthOffset<0||token.ValidHalfMonthOffset>=calendar.TotalHalfMonths)
                    return Fail("BIRTHDAY_FINAL_BONUS",out reason);
            reason="";return true;
        }
        public static bool Validate(RunState run,BirthdayProgressState state,out string reason)
        {
            if(run==null||(run.SaveVersion<24||run.SaveVersion>RunState.CurrentSaveVersion)||state==null||run.PlayerState==null||run.RelationStates==null||string.IsNullOrWhiteSpace(run.RunId)||
                state.SchemaVersion!=1||state.DialogueFingerprint!=ApprovedDialogueFingerprint||state.EligibleFromHalfMonthOffset<0||
                state.EligibleFromHalfMonthOffset>run.HalfMonthIndex+1||state.Occurrences==null||state.BonusTokens==null)
                return Fail("BIRTHDAY_ENVELOPE",out reason);
            int previous=-1,number=0;bool hasActive=false;var counts=new Dictionary<string,int>(StringComparer.Ordinal);
            var completed=new Dictionary<string,BirthdayOccurrenceState>(StringComparer.Ordinal);
            foreach(var occurrence in state.Occurrences)
            {
                if(occurrence==null||occurrence.HalfMonthOffset<state.EligibleFromHalfMonthOffset||occurrence.HalfMonthOffset<=previous||
                    occurrence.HalfMonthOffset>run.HalfMonthIndex||hasActive||occurrence.CelebrationNumber!=++number||number>5||
                    !TryParseBirthday(run.PlayerState.Birthday,out int month,out int day)||occurrence.BirthdayMonth!=month||occurrence.BirthdayDay!=day||
                    occurrence.OccurrenceId!=OccurrenceId(run,occurrence.CalendarYear,month,day)||occurrence.CalendarYear<1||
                    occurrence.FatigueBefore<0||occurrence.FatigueBefore>100||occurrence.Attendees==null||occurrence.Attendees.Count<3||occurrence.Attendees.Count>5)
                    return Fail("BIRTHDAY_OCCURRENCE",out reason);
                previous=occurrence.HalfMonthOffset;var seen=new HashSet<string>(StringComparer.Ordinal);int friendIndex=0;
                foreach(var attendee in occurrence.Attendees)
                {
                    if(attendee==null||!seen.Add(attendee.ParticipantId)||attendee.AffinityBefore<0||
                        attendee.AffinityDelta!=Math.Min(AffinityGain,Math.Max(0,100-attendee.AffinityBefore)))return Fail("BIRTHDAY_ATTENDEE",out reason);
                    if(attendee.IsFriend)
                    {
                        if(friendIndex>=3||attendee.ParticipantId!=BirthdayDialogueCatalog.FixedFriendIds[friendIndex++]||attendee.AttendanceNumber!=0)
                            return Fail("BIRTHDAY_FIXED_FRIEND",out reason);
                    }
                    else
                    {
                        if(friendIndex!=3||!BirthdayDialogueCatalog.IsRegularNpcId(attendee.ParticipantId)||
                            !HasMet(run,attendee.ParticipantId))return Fail("BIRTHDAY_NPC",out reason);
                        counts.TryGetValue(attendee.ParticipantId,out int prior);
                        if(attendee.AttendanceNumber!=prior+1)return Fail("BIRTHDAY_ATTENDANCE_NUMBER",out reason);
                        if(occurrence.RewardsCommitted)counts[attendee.ParticipantId]=prior+1;
                    }
                    if(!occurrence.RewardsCommitted && run.RelationStates.GetFamiliarityOrDefault(attendee.ParticipantId)!=attendee.AffinityBefore)
                        return Fail("BIRTHDAY_FROZEN_AFFINITY",out reason);
                    if(!occurrence.RewardsCommitted&&!attendee.IsFriend&&
                        run.TrustQuests?.FindAffinityGain(attendee.ParticipantId,occurrence.OccurrenceId)!=null)
                        return Fail("BIRTHDAY_PARTIAL_REWARD",out reason);
                    if(occurrence.RewardsCommitted && run.RelationStates.GetFamiliarityOrDefault(attendee.ParticipantId)<(long)attendee.AffinityBefore+attendee.AffinityDelta)
                        return Fail("BIRTHDAY_REWARD_AFFINITY",out reason);
                    if(occurrence.RewardsCommitted&&!attendee.IsFriend)
                    {
                        var receipt=run.TrustQuests?.FindAffinityGain(attendee.ParticipantId,occurrence.OccurrenceId);
                        if(receipt==null||receipt.RequestedAmount!=AffinityGain||receipt.AffinityBefore!=attendee.AffinityBefore||receipt.ActualDelta!=attendee.AffinityDelta)
                            return Fail("BIRTHDAY_REWARD_RECEIPT",out reason);
                    }
                }
                if(friendIndex!=3||!TryGetDialogue(occurrence,out var sequence,out reason)||occurrence.LineCount!=sequence.TotalLineCount||
                    occurrence.LineIndex<0||occurrence.LineIndex>=occurrence.LineCount ||
                    occurrence.RewardsCommitted&&occurrence.LineIndex!=occurrence.LineCount-1)return Fail("BIRTHDAY_DIALOGUE_CURSOR",out reason);
                if(occurrence.RewardsCommitted)completed.Add(occurrence.OccurrenceId,occurrence);
                else
                {
                    hasActive=true;
                    if(occurrence.HalfMonthOffset!=run.HalfMonthIndex)return Fail("BIRTHDAY_ACTIVE_OFFSET",out reason);
                    if(run.LifeCoreVisitActive || !CombatAllowsBirthday(run) ||
                        run.ExplorationProgress?.IsRecoveryPending==true ||
                        run.ExplorationProgress?.HasPayload==true&&!run.ExplorationProgress.IsSettled)
                        return Fail("BIRTHDAY_ACTIVE_UNSAFE_BOUNDARY",out reason);
                }
            }
            var tokenIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var token in state.BonusTokens)
            {
                if(token==null||!tokenIds.Add(token.TokenId)||!completed.TryGetValue(token.OccurrenceId,out var owner)||
                    token.ValidHalfMonthOffset!=owner.HalfMonthOffset+1||token.Percent!=BonusPercent||
                    token.ModeId!="WORK"&&token.ModeId!="LEARN"||token.TokenId!=owner.OccurrenceId+"|BONUS|"+token.NpcId+"|"+token.ModeId||
                    token.EligibleActivityIds==null||token.EligibleActivityIds.Count==0||token.XpBonuses==null)return Fail("BIRTHDAY_BONUS_ENVELOPE",out reason);
                bool attended=false;foreach(var a in owner.Attendees)if(!a.IsFriend&&a.ParticipantId==token.NpcId)attended=true;
                if(!attended)return Fail("BIRTHDAY_BONUS_OWNER",out reason);
                var activities=new HashSet<string>(StringComparer.Ordinal);foreach(var id in token.EligibleActivityIds)
                    if(!PlanXpSettlement.ValidId(id)||!activities.Add(id))return Fail("BIRTHDAY_BONUS_ACTIVITY",out reason);
                if(!token.Consumed)
                {if(token.ConsumedSlotIndex!=-1||!string.IsNullOrEmpty(token.ConsumedActivityId)||token.BaseGold!=0||token.ExtraGold!=0||token.XpBonuses.Count!=0)return Fail("BIRTHDAY_BONUS_UNDECLARED",out reason);continue;}
                if(token.ValidHalfMonthOffset>run.HalfMonthIndex||token.ConsumedSlotIndex<0||token.ConsumedSlotIndex>3||!activities.Contains(token.ConsumedActivityId)||
                    token.ExtraGold!=(token.ModeId=="WORK"&&token.BaseGold>=0?ExtraAmount(token.BaseGold):0)||token.ModeId=="WORK"&&token.BaseGold<0)
                    return Fail("BIRTHDAY_BONUS_CONSUMPTION",out reason);
                var grants=new List<ActivityStatXpGrant>();var statIds=new HashSet<string>(StringComparer.Ordinal);
                foreach(var grant in token.XpBonuses)
                {
                    if(grant==null||!PlanXpSettlement.ValidId(grant.StatId)||!statIds.Add(grant.StatId)||grant.BaseXp<0||
                        grant.ExtraXp!=(token.ModeId=="LEARN"?ExtraAmount(grant.BaseXp):0))return Fail("BIRTHDAY_BONUS_XP",out reason);
                    grants.Add(new ActivityStatXpGrant(grant.StatId,grant.BaseXp));
                }
                if(token.ValidHalfMonthOffset==run.HalfMonthIndex && !ReceiptMatches(run,token.ConsumedSlotIndex,token.ConsumedActivityId,
                    token.BaseGold,token.ExtraGold,new ActivityGrowthInput(token.ConsumedActivityId,grants),token.ModeId))return Fail("BIRTHDAY_BONUS_RECEIPT",out reason);
            }
            reason="";return true;
        }
    }
}
