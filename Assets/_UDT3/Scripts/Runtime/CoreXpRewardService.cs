using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    // A synchronous quote tied to one Player object. Never serialized or reused for another run.
    public sealed class CoreXpPreparedReward
    {
        internal RunState Run;
        internal PlayerState Player;
        internal CoreXpRewardEntryState Entry;
        internal CoreXpFrozenRouteState Route;
        internal CoreXpRewardReceipt Receipt;
        internal List<StatStateEntry> StatEntries;
        internal List<CoreXpRewardStatState> Changes;
        internal bool NoOp, Applied;
    }

    public static class CoreXpRewardService
    {
        internal static readonly string[] StatIds={"STAT_STAMINA","STAT_KNOWLEDGE","STAT_AGILITY","STAT_CRAFT",
            "STAT_OBSERVATION","STAT_EMPATHY","STAT_LEADERSHIP","STAT_CREATIVITY","STAT_INTUITION"};

        public static bool TryEnableOwnedFullAlpha(RunState run,out string reason)
        {
            reason="";
            if(run==null||run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||run.CoreXpRewards==null||!run.ValidateProgressionProfile()||
                !run.ProgressionProfile.UsesCurrentCurriculum)return Fail("Owned current-profile Core XP capable run required.",out reason);
            if(!Validate(run,out reason))return false;
            if(run.CoreXpRewards.OwnedFullAlphaEnabled)
            {run.AuthorizeOwnedFullAlphaCoreXp();return true;}
            if(run.CoreXpRewards.Entries.Count!=0||run.CoreXpRewards.Receipts.Count!=0)
                return Fail("Disabled Core XP state contains rewards.",out reason);
            PreserveExistingZero(run,run.CoreXpRewards);
            run.CoreXpRewards.Enable();
            if(!Validate(run,out reason))return false;
            run.AuthorizeOwnedFullAlphaCoreXp();return true;
        }

        internal static CoreXpRewardState UpgradeLegacy(RunState run)
        {var state=CoreXpRewardState.Create();PreserveExistingZero(run,state);return state;}

        // Called only by the genuine Save25 -> Save26 migration, before changing
        // the top-level version. V1 did not freeze C05-C18: an already-entered
        // unquoted event must finish at its prior zero reward, rather than
        // acquiring V2 retrospectively. Existing positive and pending V1 rows stay.
        internal static void PreserveUnsupportedLegacyActive(RunState run)
        {
            if(run==null||run.SaveVersion!=25||run.CoreXpRewards==null||!run.CoreXpRewards.OwnedFullAlphaEnabled)return;
            if(run.EventStates?.CompletedEventIds!=null)
                foreach(var id in run.EventStates.CompletedEventIds)
                    if(run.CoreXpRewards.FindEntry(id.Value)==null&&run.CoreXpRewards.Find(id.Value)==null)
                        run.CoreXpRewards.Exclude(id.Value);
            string current=run.CurrentEventId.Value;
            if(string.IsNullOrEmpty(current)||run.CoreXpRewards.FindEntry(current)!=null||run.CoreXpRewards.Find(current)!=null)return;
            bool entered=run.LifeCoreVisitActive||!RunState.IsCleanCoreProgress(run.ActiveCoreEventState);
            if(current==C01SequentialContent.EventId&&run.MemoryState?.ContainsGlobalTag(C01SequentialContent.EnteredTag)==true)entered=true;
            if(entered)run.CoreXpRewards.Exclude(current);
        }

        private static bool LoadForEntry(RunState run,CoreXpRewardEntryState entry,out CoreXpRewardDefinition rewards,out string reason)
        {
            if(entry!=null)return CoreXpRewardDefinition.TryLoad(entry.DefinitionVersion,entry.DefinitionHash,out rewards,out reason);
            return run.SaveVersion<26 ? CoreXpRewardDefinition.TryLoad(1,CoreXpRewardDefinition.LegacyDefinitionHash,out rewards,out reason) :
                CoreXpRewardDefinition.TryLoad(out rewards,out reason);
        }

        private static void PreserveExistingZero(RunState run,CoreXpRewardState state)
        {
            if(run.EventStates?.CompletedEventIds!=null)
                foreach(var id in run.EventStates.CompletedEventIds)state.Exclude(id.Value);
            string current=run.CurrentEventId.Value;
            bool entered=run.LifeCoreVisitActive||!RunState.IsCleanCoreProgress(run.ActiveCoreEventState);
            if(current==C01SequentialContent.EventId&&run.MemoryState?.ContainsGlobalTag(C01SequentialContent.EnteredTag)==true)
                entered=true;
            // A default clean C01 cursor is only a placeholder, not proof that Core began.
            if(entered&&!string.IsNullOrEmpty(current))state.Exclude(current);
        }

        public static bool TryFreezeForEntry(RunState run,CoreEventDefinition definition,out string reason)
        {
            reason="";
            if(run==null||definition==null)return Fail("Core XP entry context missing.",out reason);
            if(!Validate(run,out reason))return false;
            if(run.SaveVersion<25)return true;
            var state=run.CoreXpRewards;
            if(!state.OwnedFullAlphaEnabled||state.IsLegacyExcluded(definition.EventId.Value))return true;
            var existing=state.FindEntry(definition.EventId.Value);
            if(!LoadForEntry(run,existing,out var rewards,out reason))return false;
            var ev=rewards.FindEvent(definition.EventId.Value,definition.ContentVersion);
            if(ev==null)return !HasEvent(rewards,definition.EventId.Value)||
                Fail("Core XP event uses an unsupported content version.",out reason);
            if(!run.HasOwnedFullAlphaCoreXpAuthorization)
                return Fail("New Core XP entry requires an explicitly authorized owned FullAlpha runtime.",out reason);
            if(!rewards.TryValidateEvent(definition,out reason))return false;
            if(run.CurrentEventId.Value!=ev.EventId||run.EventStates.IsCompleted(ev.EventId)||
                run.ActiveCoreEventState?.EventId.Value!=ev.EventId)return Fail("Fresh uncompleted Core entry required.",out reason);
            if(existing!=null)return existing.ContentVersion==ev.ContentVersion&&existing.SourceHalfMonth==run.HalfMonthIndex&&
                existing.DefinitionHash==rewards.DefinitionHash||Fail("Core XP entry was already frozen differently.",out reason);
            if(!TryCaptureStats(run.PlayerState,out var stats,out _,out reason))return false;
            state.AddEntry(new CoreXpRewardEntryState(run,rewards,ev,stats));return Validate(run,out reason);
        }

        public static bool TryPrepareCompletion(RunState run,CoreEventDefinition definition,
            out CoreXpPreparedReward prepared,out string reason)
        {
            prepared=null;reason="";
            if(run==null||definition==null||!Validate(run,out reason))return false;
            prepared=new CoreXpPreparedReward{Run=run,Player=run.PlayerState,NoOp=true};
            if(run.SaveVersion<25)return true;
            var state=run.CoreXpRewards;
            if(!state.OwnedFullAlphaEnabled||state.IsLegacyExcluded(definition.EventId.Value))return true;
            var priorReceipt=state.Find(definition.EventId.Value);
            if(priorReceipt!=null){prepared.Receipt=priorReceipt;return true;}
            var entry=state.FindEntry(definition.EventId.Value);
            if(!LoadForEntry(run,entry,out var rewards,out reason))return false;
            var ev=rewards.FindEvent(definition.EventId.Value,definition.ContentVersion);
            if(ev==null)return !HasEvent(rewards,definition.EventId.Value)||
                Fail("Core XP event uses an unsupported content version.",out reason);
            if(!run.HasOwnedFullAlphaCoreXpAuthorization)
                return Fail("New Core XP completion requires an explicitly authorized owned FullAlpha runtime.",out reason);
            var existing=state.Find(ev.EventId);
            if(existing!=null){prepared.Receipt=existing;return true;}
            if(entry==null)return Fail("Enabled Core XP completion has no frozen entry.",out reason);
            if(run.EventStates.IsCompleted(ev.EventId))return Fail("Completed eligible Core is missing its XP receipt.",out reason);
            if(!rewards.TryResolve(definition,run.ActiveCoreEventState,out var route,out reason))return false;
            CoreXpFrozenRouteState frozen=null;
            foreach(var candidate in entry.Routes)if(candidate.Matches(route)){if(frozen!=null)return Fail("Duplicate frozen reward route.",out reason);frozen=candidate;}
            if(frozen==null)return Fail("Actual Core result is outside the frozen reward contract.",out reason);
            if(!TryCaptureStats(run.PlayerState,out var before,out var statEntries,out reason))return false;
            if(!SameBefore(entry.EntryStats,before))return Fail("Player growth changed during the frozen Core entry.",out reason);
            var changes=new List<CoreXpRewardStatState>();
            foreach(var stat in before)
            {
                int xp=0;foreach(var amount in frozen.BaseAmounts)if(amount.StatId==stat.StatId)xp=amount.Xp;
                if(frozen.StatIdUsed==stat.StatId)xp+=frozen.BonusXp;
                if(!StatXpRules.TryCalculate(stat.StatId,stat.BeforeValue,stat.BeforeXp,xp,StatXpOverflowPolicy.Discard,
                    out var change,out _,run.PlayerState.GrowthProfile))return Fail("Core XP arithmetic failed.",out reason);
                changes.Add(new CoreXpRewardStatState(change));
            }
            prepared.Entry=entry;prepared.Route=frozen;prepared.StatEntries=statEntries;prepared.Changes=changes;prepared.NoOp=false;
            return true;
        }

        public static bool TryApplyPrepared(RunState run,CoreXpPreparedReward prepared,EventMemoryRecord memory,
            out CoreXpRewardReceipt receipt,out string reason)
        {
            receipt=null;reason="";
            if(prepared==null||!ReferenceEquals(prepared.Run,run)||!ReferenceEquals(prepared.Player,run?.PlayerState))
                return Fail("Core XP quote belongs to another runtime owner.",out reason);
            if(prepared.NoOp){receipt=prepared.Receipt;return true;}
            if(prepared.Applied){receipt=prepared.Receipt;return ReferenceEquals(run.CoreXpRewards.Find(receipt.EventId),receipt)&&
                QuoteMatches(prepared,true)||Fail("Applied Core XP quote no longer matches its player endpoint.",out reason);}
            if(!ReferenceEquals(run.CoreXpRewards.FindEntry(prepared.Entry.EventId),prepared.Entry)||
                !run.HasOwnedFullAlphaCoreXpAuthorization||
                run.CoreXpRewards.Find(prepared.Entry.EventId)!=null||memory==null||memory.EventId.Value!=prepared.Entry.EventId||
                memory.CompletedAtHalfMonthIndex!=prepared.Entry.SourceHalfMonth||!prepared.Route.Matches(memory)||
                !ReferenceEquals(run.MemoryState.FindEventMemoryRecord(prepared.Entry.EventId),memory)||
                !QuoteMatches(prepared,false))return Fail("Core XP prepared transaction context changed.",out reason);
            // Every value, owner and calculation was checked. Only primitive assignments/list append follow.
            var issued=new CoreXpRewardReceipt(prepared.Entry,prepared.Route,prepared.Changes);
            for(int i=0;i<prepared.StatEntries.Count;i++)prepared.StatEntries[i].CommitValidatedXp(prepared.Changes[i].Change());
            run.CoreXpRewards.AddReceipt(issued);prepared.Receipt=issued;prepared.Applied=true;receipt=issued;return true;
        }

        public static bool TryRollbackPrepared(RunState run,CoreXpPreparedReward prepared,out string reason)
        {
            reason="";
            if(prepared==null||!ReferenceEquals(prepared.Run,run)||!ReferenceEquals(prepared.Player,run?.PlayerState))
                return Fail("Core XP rollback belongs to another owner.",out reason);
            if(prepared.NoOp||!prepared.Applied)return true;
            if(run.EventStates?.IsCompleted(prepared.Entry.EventId)==true)
                return Fail("A completed Core reward cannot be rolled back by a prepared transaction.",out reason);
            if(!QuoteMatches(prepared,true)||prepared.Receipt.FeedbackAcknowledged||
                !run.CoreXpRewards.RemoveLastReceipt(prepared.Receipt))return Fail("Intervening changes prevent Core XP rollback.",out reason);
            for(int i=0;i<prepared.StatEntries.Count;i++)
            {
                var s=prepared.Changes[i];
                prepared.StatEntries[i].CommitValidatedXp(new StatXpChange(s.StatId,s.AfterValue,s.AfterXp,s.BeforeValue,s.BeforeXp,0,0));
            }
            prepared.Applied=false;prepared.Receipt=null;return true;
        }

        private static bool QuoteMatches(CoreXpPreparedReward prepared,bool after)
        {
            if(!prepared.Run.ValidateProgressionProfile()||prepared.Entry.ProfileId!=prepared.Run.ProgressionProfileId||
                prepared.Entry.ProfileHash!=prepared.Run.ProgressionDefinitionHash||prepared.Run.HalfMonthIndex!=prepared.Entry.SourceHalfMonth||
                prepared.StatEntries==null||prepared.Changes==null||prepared.StatEntries.Count!=9||prepared.Changes.Count!=9||
                prepared.Player.Stats==null||prepared.Player.Stats.Count!=9)return false;
            for(int i=0;i<9;i++)
            {
                var s=prepared.Changes[i];var entry=prepared.StatEntries[i];
                if(entry==null||entry.StatId.Value!=s.StatId||entry.Value!=(after?s.AfterValue:s.BeforeValue)||
                    entry.Xp!=(after?s.AfterXp:s.BeforeXp))return false;
                bool found=false;foreach(var actual in prepared.Player.Stats)if(ReferenceEquals(actual,entry))found=true;
                if(!found)return false;
            }
            return true;
        }

        public static bool TryAcknowledge(RunState run,string eventId,out string reason)
        {
            if(!Validate(run,out reason))return false;
            var receipt=run.CoreXpRewards.Find(eventId);
            if(receipt==null)return Fail("Core XP result receipt missing.",out reason);
            receipt.Acknowledge();return true;
        }

        public static bool Validate(RunState run,out string reason)
        {
            reason="";var state=run?.CoreXpRewards;
            if(run==null)return Fail("Core XP run missing.",out reason);
            if(run.SaveVersion<25)return state==null||!state.HasPayload||Fail("Legacy save asserts a new Core XP payload.",out reason);
            if(run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||state==null||state.SchemaVersion!=1||state.Entries==null||state.Receipts==null||
                state.LegacyExcludedEventIds==null||!run.ValidateProgressionProfile())return Fail("Core XP ledger envelope invalid.",out reason);
            if(!state.OwnedFullAlphaEnabled&&(state.Entries.Count!=0||state.Receipts.Count!=0))
                return Fail("Disabled Core XP ledger contains frozen awards.",out reason);
            if(state.OwnedFullAlphaEnabled&&!run.ProgressionProfile.UsesCurrentCurriculum)
                return Fail("Core XP owned enable is restricted to the current curriculum profile.",out reason);
            var excluded=new HashSet<string>(StringComparer.Ordinal);
            foreach(var eventId in state.LegacyExcludedEventIds)
                if(string.IsNullOrWhiteSpace(eventId)||!excluded.Add(eventId)||
                    (!run.EventStates.IsCompleted(eventId)&&run.CurrentEventId.Value!=eventId))
                    return Fail("Legacy zero-reward exclusions are invalid.",out reason);
            var entries=new HashSet<string>(StringComparer.Ordinal);
            foreach(var entry in state.Entries)
            {
                if(entry==null)return Fail("Null frozen Core XP entry.",out reason);
                if(entry.DefinitionVersion>=2&&run.SaveVersion<26)
                    return Fail("A pre-full-game save claims the newer Core XP policy.",out reason);
                if(!CoreXpRewardDefinition.TryLoad(entry.DefinitionVersion,entry.DefinitionHash,out var definition,out reason))return false;
                if(entry==null||!entries.Add(entry.EventId)||excluded.Contains(entry.EventId)||entry.SourceHalfMonth<0||
                    entry.SourceHalfMonth>run.HalfMonthIndex||entry.DefinitionVersion!=definition.Version||
                    entry.DefinitionHash!=definition.DefinitionHash||entry.ProfileId!=run.ProgressionProfileId||
                    entry.ProfileHash!=run.ProgressionDefinitionHash||entry.Routes==null||entry.EntryStats==null)
                    return Fail("Frozen Core XP entry identity invalid.",out reason);
                var ev=definition.FindEvent(entry.EventId,entry.ContentVersion);
                if(ev==null||entry.Routes.Count!=ev.Routes.Count||!ValidStats(entry.EntryStats,run.ProgressionProfile,true))
                    return Fail("Frozen Core XP entry contract invalid.",out reason);
                for(int i=0;i<ev.Routes.Count;i++)if(entry.Routes[i]==null||!entry.Routes[i].Matches(ev.Routes[i]))
                    return Fail("Frozen Core XP route differs from its versioned definition.",out reason);
                if(state.Find(entry.EventId)==null&&(run.EventStates.IsCompleted(entry.EventId)||
                    run.CurrentEventId.Value!=entry.EventId||entry.SourceHalfMonth!=run.HalfMonthIndex))
                    return Fail("Eligible completed Core is missing its reward receipt.",out reason);
                if(state.Find(entry.EventId)==null&&!PlayerMatches(run.PlayerState,entry.EntryStats,false))
                    return Fail("Player growth changed inside a frozen pending Core.",out reason);
            }
            var receipts=new HashSet<string>(StringComparer.Ordinal);int previousHalf=-1;
            CoreXpRewardReceipt previousCurrent=null;
            foreach(var receipt in state.Receipts)
            {
                var entry=receipt==null?null:state.FindEntry(receipt.EventId);
                if(receipt==null||entry==null||!receipts.Add(receipt.EventId)||receipt.SourceHalfMonth<previousHalf||
                    receipt.SourceHalfMonth!=entry.SourceHalfMonth||receipt.ContentVersion!=entry.ContentVersion||
                    receipt.DefinitionVersion!=entry.DefinitionVersion||receipt.DefinitionHash!=entry.DefinitionHash||
                    receipt.ProfileId!=entry.ProfileId||receipt.ProfileHash!=entry.ProfileHash||
                    !ValidStats(receipt.StatChanges,run.ProgressionProfile,false)||
                    !SameBefore(entry.EntryStats,receipt.StatChanges)||!run.EventStates.IsCompleted(receipt.EventId))
                    return Fail("Core XP receipt identity or arithmetic invalid.",out reason);
                previousHalf=receipt.SourceHalfMonth;
                var memory=run.MemoryState.FindEventMemoryRecord(receipt.EventId);
                CoreXpFrozenRouteState route=null;
                foreach(var candidate in entry.Routes)
                    if(candidate.ResultStateId==receipt.ResultStateId&&candidate.StyleChoiceId==receipt.StyleChoiceId)route=candidate;
                if(route==null||receipt.BaseXp!=route.BaseXp||receipt.TotalXp!=route.BaseXp+route.BonusXp||
                    !ReceiptMatchesRoute(receipt,route)||!route.Matches(memory)||
                    memory.CompletedAtHalfMonthIndex!=receipt.SourceHalfMonth)return Fail("Core XP result lacks actual completion evidence.",out reason);
                int total=0;
                foreach(var stat in receipt.StatChanges)
                {
                    int expected=0;foreach(var a in route.BaseAmounts)if(a.StatId==stat.StatId)expected=a.Xp;
                    if(stat.StatId==route.StatIdUsed)expected+=route.BonusXp;
                    if(stat.AwardedXp!=expected)return Fail("Core XP stat amount differs from its frozen vector.",out reason);
                    total+=expected;
                }
                if(total!=receipt.TotalXp)return Fail("Core XP vector total invalid.",out reason);
                if(receipt.SourceHalfMonth==run.HalfMonthIndex)
                {
                    if(previousCurrent!=null&&!SameEndpoints(previousCurrent.StatChanges,receipt.StatChanges))
                        return Fail("Current-half Core XP receipts contain intervening untracked growth.",out reason);
                    previousCurrent=receipt;
                }
            }
            if(previousCurrent!=null&&!PlayerMatches(run.PlayerState,previousCurrent.StatChanges,true))
                return Fail("Current-half Core XP receipt does not end at the player.",out reason);
            return true;
        }

        private static bool ReceiptMatchesRoute(CoreXpRewardReceipt r,CoreXpFrozenRouteState f)=>
            r.ResponsibilityChoiceId==f.ResponsibilityChoiceId&&r.JobId==f.JobId&&r.StyleChoiceId==f.StyleChoiceId&&
            r.StyleAxis==f.StyleAxis&&r.StyleSide==f.StyleSide&&r.ResultNodeId==f.ResultNodeId&&
            r.ResultStateId==f.ResultStateId&&r.StatVariantId==f.StatVariantId&&r.Depth==f.Depth&&
            r.StatIdUsed==f.StatIdUsed&&r.BonusXp==f.BonusXp;

        internal static bool TryCaptureStats(PlayerState player,out List<CoreXpRewardStatState> stats,
            out List<StatStateEntry> entries,out string reason)
        {
            stats=new List<CoreXpRewardStatState>();entries=new List<StatStateEntry>();reason="";
            if(player?.Stats==null||player.Stats.Count!=9)return Fail("Player must contain nine unique canonical stats.",out reason);
            foreach(string id in StatIds)
            {
                StatStateEntry found=null;foreach(var entry in player.Stats)if(entry!=null&&entry.StatId.Value==id)
                {if(found!=null)return Fail("Duplicate player stat.",out reason);found=entry;}
                if(found==null||!StatXpRules.TryCalculate(id,found.Value,found.Xp,0,StatXpOverflowPolicy.Discard,
                    out var change,out _,player.GrowthProfile))return Fail("Invalid player stat progress.",out reason);
                stats.Add(new CoreXpRewardStatState(change));entries.Add(found);
            }
            return true;
        }

        internal static bool ValidStats(IReadOnlyList<CoreXpRewardStatState> stats,ProgressionProfile profile,bool zero)
        {
            if(stats==null||stats.Count!=9||profile==null)return false;
            for(int i=0;i<9;i++)
            {
                var s=stats[i];if(s==null||s.StatId!=StatIds[i]||(zero&&s.AwardedXp!=0)||
                    !StatXpRules.TryCalculate(s.StatId,s.BeforeValue,s.BeforeXp,s.AwardedXp,StatXpOverflowPolicy.Discard,
                        out var expected,out _,profile)||expected.AfterValue!=s.AfterValue||expected.AfterXp!=s.AfterXp||
                    expected.DiscardedXp!=s.DiscardedXp)return false;
            }
            return true;
        }
        internal static bool SameBefore(IReadOnlyList<CoreXpRewardStatState> first,IReadOnlyList<CoreXpRewardStatState> second)
        {
            if(first==null||second==null||first.Count!=9||second.Count!=9)return false;
            for(int i=0;i<9;i++)if(first[i].StatId!=second[i].StatId||first[i].BeforeValue!=second[i].BeforeValue||
                first[i].BeforeXp!=second[i].BeforeXp)return false;return true;
        }
        internal static bool SameEndpoints(IReadOnlyList<CoreXpRewardStatState> first,IReadOnlyList<CoreXpRewardStatState> second)
        {
            if(first==null||second==null||first.Count!=9||second.Count!=9)return false;
            for(int i=0;i<9;i++)if(first[i].StatId!=second[i].StatId||first[i].AfterValue!=second[i].BeforeValue||
                first[i].AfterXp!=second[i].BeforeXp)return false;return true;
        }
        internal static bool PlayerMatches(PlayerState player,IReadOnlyList<CoreXpRewardStatState> stats,bool after)
        {
            if(player==null||stats==null||stats.Count!=9)return false;
            foreach(var s in stats)if(s==null||!player.TryGetStatProgress(s.StatId,out int value,out int xp)||
                value!=(after?s.AfterValue:s.BeforeValue)||xp!=(after?s.AfterXp:s.BeforeXp))return false;return true;
        }
        internal static bool Fail(string value,out string reason){reason=value;return false;}
        private static bool HasEvent(CoreXpRewardDefinition definition,string eventId)
        {foreach(var ev in definition.Events)if(ev.EventId==eventId)return true;return false;}
    }
}
