using System;
using System.Collections.Generic;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// A narrowly scoped view of the player immediately before this completed plan's Core XP.
    /// The frozen life inputs, receipts and ExpectedStats remain unchanged and still undergo
    /// their complete ordinary arithmetic validation. No historical global XP rewind occurs.
    /// </summary>
    public sealed class CoreXpPlanBaseline
    {
        private RunState run;
        private PlayerState player;
        private LifeProgressState snapshot;
        private List<CoreXpRewardStatState> observedPlayer;
        private IReadOnlyList<CoreXpRewardStatState> beforeCore;
        private CoreXpRewardReceipt[] receipts;
        private int halfMonth;

        // True/null means the normal validation needs no external-XP adjustment.
        public static bool TryCreate(RunState run,LifeProgressState exactSnapshot,PlayerState actualPlayer,
            out CoreXpPlanBaseline baseline,out string reason)
        {
            baseline=null;reason="";
            if(run==null||exactSnapshot==null||actualPlayer==null||!ReferenceEquals(actualPlayer,run.PlayerState))
                return CoreXpRewardService.Fail("Core XP baseline owner or exact life snapshot missing.",out reason);
            if(!CoreXpRewardService.Validate(run,out reason))return false;
            if(run.SaveVersion<25||run.CoreXpRewards==null)return true;
            var current=new List<CoreXpRewardReceipt>();
            foreach(var receipt in run.CoreXpRewards.Receipts)
                if(receipt.SourceHalfMonth==run.HalfMonthIndex)current.Add(receipt);
            if(current.Count==0)return true;
            // SaveLifeProgress validates the new detached draft before publishing its date
            // into RunState. Permit precisely that one-step handoff after the old Core
            // result was acknowledged; this never creates a cross-half XP baseline.
            if(exactSnapshot.HalfMonthOffset==run.HalfMonthIndex+1&&!exactSnapshot.IsConfirmed&&
                !exactSnapshot.HasSettlement&&exactSnapshot.Settlement==null&&!run.LifeCoreVisitActive&&
                run.CoreXpRewards.PendingPresentation==null&&CompletedFourSlots(run.LifeProgress,run.HalfMonthIndex)&&
                SamePreviousPlan(exactSnapshot,run.LifeProgress))return true;
            var saved=exactSnapshot.Settlement;
            if(exactSnapshot.HalfMonthOffset!=run.HalfMonthIndex||!exactSnapshot.IsConfirmed||
                exactSnapshot.ActivityIds==null||exactSnapshot.ActivityIds.Count!=4||saved==null||
                saved.Entries==null||saved.Entries.Count!=4||saved.Receipts==null||saved.Receipts.Count!=4||
                saved.NextSlotIndex!=4||saved.ExpectedStats==null)
                return CoreXpRewardService.Fail("Core XP baseline requires this exact fully settled four-slot plan.",out reason);
            for(int i=0;i<4;i++)if(saved.Entries[i]==null||saved.Receipts[i]==null||
                saved.Entries[i].ActivityId!=exactSnapshot.ActivityIds[i]||saved.Receipts[i].ActivityId!=exactSnapshot.ActivityIds[i]||
                saved.Receipts[i].SlotIndex!=i)return CoreXpRewardService.Fail("Core XP baseline life receipt identity differs.",out reason);
            var first=current[0].StatChanges;
            var touched=new HashSet<string>(StringComparer.Ordinal);
            foreach(var expected in saved.ExpectedStats)
            {
                if(expected==null||!touched.Add(expected.StatId))return CoreXpRewardService.Fail("Invalid life ExpectedStats.",out reason);
                CoreXpRewardStatState before=null;
                foreach(var stat in first)if(stat.StatId==expected.StatId)before=stat;
                if(before==null||before.BeforeValue!=expected.Value||before.BeforeXp!=expected.Xp)
                    return CoreXpRewardService.Fail("Core XP pre-grant baseline does not equal the frozen life ledger.",out reason);
            }
            if(!CoreXpRewardService.TryCaptureStats(actualPlayer,out var observed,out _,out reason))return false;
            baseline=new CoreXpPlanBaseline{run=run,player=actualPlayer,snapshot=exactSnapshot,
                halfMonth=run.HalfMonthIndex,observedPlayer=observed,beforeCore=first,receipts=current.ToArray()};
            return true;
        }

        private static bool CompletedFourSlots(LifeProgressState life,int half)=>life!=null&&
            life.HalfMonthOffset==half&&life.IsConfirmed&&life.ActivityIds!=null&&life.ActivityIds.Count==4&&
            life.Settlement?.NextSlotIndex==4&&life.Settlement.Receipts?.Count==4;
        private static bool SamePreviousPlan(LifeProgressState next,LifeProgressState previous)
        {
            if(next.ActivityIds==null||next.ActivityIds.Count!=4||next.PreviousPlanActivityIds==null||
                next.PreviousPlanActivityIds.Count!=4)return false;
            for(int i=0;i<4;i++)if(next.PreviousPlanActivityIds[i]!=previous.ActivityIds[i])return false;
            return true;
        }

        public bool IsApplicableTo(PlayerState actualPlayer,LifeProgressState exactSnapshot)=>
            ReferenceEquals(snapshot,exactSnapshot)&&IsApplicableTo(actualPlayer,exactSnapshot?.Settlement);

        public bool IsApplicableTo(PlayerState actualPlayer,LifeXpSettlementState exactSettlement)
        {
            if(!ReferenceEquals(player,actualPlayer)||!ReferenceEquals(snapshot?.Settlement,exactSettlement)||
                run==null||!ReferenceEquals(run.PlayerState,actualPlayer)||run.HalfMonthIndex!=halfMonth||
                run.CoreXpRewards==null||!CoreXpRewardService.PlayerMatches(player,observedPlayer,false))return false;
            int index=0;
            foreach(var receipt in run.CoreXpRewards.Receipts)if(receipt.SourceHalfMonth==halfMonth)
            {if(index>=receipts.Length||!ReferenceEquals(receipt,receipts[index++]))return false;}
            return index==receipts.Length&&CoreXpRewardService.Validate(run,out _);
        }

        public bool TryGetExpectedStat(string statId,out int value,out int xp)
        {
            value=xp=0;
            if(!IsApplicableTo(player,snapshot))return false;
            foreach(var stat in beforeCore)if(stat.StatId==statId){value=stat.BeforeValue;xp=stat.BeforeXp;return true;}
            return false;
        }
    }
}
