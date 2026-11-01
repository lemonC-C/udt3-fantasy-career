using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UDT3.Core;
using UDT3.State;
using UnityEngine;

namespace UDT3.Runtime
{
    public sealed class WorldChoiceView
    {
        public string Id {get;} public string Label {get;} public bool Selected {get;}
        public WorldChoiceView(string id,string label,bool selected=false){Id=id;Label=label;Selected=selected;}
    }
    public sealed class WorldEventView
    {
        public string OccurrenceId,Title,BackgroundKey,SpeakerId,Text,Summary,RewardText;
        public WorldCalendarKind Kind; public WorldEventPhase Phase;
        public int Year,LineIndex,LineCount; public bool CanAdvance,CanComplete,CanAcknowledge;
        public IReadOnlyList<WorldChoiceView> Choices=Array.Empty<WorldChoiceView>();
    }
    /// <summary>Delegated development policy,2026-11-01. No new diagnostic/XP/gold/fatigue writes.
    /// The caller checkpoints the entire RunState after each successful command.</summary>
    public static partial class WorldEventService
    {
        public static bool TryEnsureCalendar(RunState run,LifeCalendar calendar,out string reason)
        {
            reason="WORLD_STATE_REQUIRED";var state=run?.WorldProgress;
            if(state==null||run.CalendarPlacements==null)return false;
            if(!BirthdayService.TryParseBirthday(run.PlayerState.Birthday,out int month,out int day))return false;
            if(state.hasCalendar)return Validate(run,calendar,out reason);
            if(state.occurrences==null||state.occurrences.Count!=0||state.activeIndex!=-1)return false;
            try
            {
                var snapshot=WorldCalendarPlanner.Create(WorldEventCalendar.Definition(calendar,state.notBeforeHalfMonth),
                    run.CalendarPlacements,run.RunId,run.RunSeed,month,day);
                // A legacy frozen schedule may already own a festival/finale anchor. Keep it;
                // future optional world placements skip that date and never rewrite Core history.
                if(!snapshot.RequiredWindowsPlaced&&state.notBeforeHalfMonth==0){reason="WORLD_REQUIRED_WINDOWS_UNPLACED";return false;}
                state.calendarSnapshot=snapshot;state.hasCalendar=true;reason=null;return true;
            }
            catch(ArgumentException){reason="WORLD_CALENDAR_INVALID";return false;}
        }
        public static WorldCalendarPlacement GetPending(RunState run,LifeCalendar calendar)
        {
            if(!TryEnsureCalendar(run,calendar,out _))return null;
            var state=run.WorldProgress;
            return WorldEventCalendar.Playable(state.calendarSnapshot,run.CalendarPlacements,state.notBeforeHalfMonth)
                .FirstOrDefault(x=>x.offset==run.HalfMonthIndex&&state.Find(x.occurrenceId)==null);
        }
        public static bool TryBeginDueAfterPlan(RunState run,LifeCalendar calendar,out bool began,out string reason)
        {
            began=false;if(!TryEnsureCalendar(run,calendar,out reason))return false;
            var state=run.WorldProgress;
            if(state.IsActive){began=true;return true;}
            var plan=run.LifeProgress;
            if(plan==null||plan.HalfMonthOffset!=run.HalfMonthIndex||!plan.IsConfirmed||
                !plan.HasSettlement||plan.Settlement.NextSlotIndex!=calendar.ActivitiesPerHalfMonth||run.LifeCoreVisitActive)
            {reason="WORLD_AFTER_COMPLETED_PLAN_ONLY";return false;}
            var due=GetPending(run,calendar);if(due==null){reason=null;return true;}
            var rule=WorldEventCalendar.Definition(calendar,state.notBeforeHalfMonth).Rules.FirstOrDefault(x=>x.Id==due.ruleId);
            if(rule!=null)foreach(string prior in rule.AfterEventIds)
            {
                bool complete=prior.StartsWith("EV_CORE_",StringComparison.Ordinal)?
                    run.EventStates.IsCompleted(prior):state.occurrences.Any(x=>x.ruleId==prior&&x.completed);
                if(!complete){reason="WORLD_PREREQUISITE_NOT_COMPLETED:"+prior;return false;}
            }
            if(!WorldEventScripts.TryCompose(run,due,out var occurrence,out reason))return false;
            state.occurrences.Add(occurrence);state.activeIndex=state.occurrences.Count-1;
            if(due.kind==WorldCalendarKind.Festival&&!InitializeFestival(run,occurrence,out reason))
            {state.occurrences.RemoveAt(state.activeIndex);state.activeIndex=-1;return false;}
            if(due.kind==WorldCalendarKind.Combat&&!InitializeBattleSelection(run,occurrence,out reason))
            {state.occurrences.RemoveAt(state.activeIndex);state.activeIndex=-1;return false;}
            began=true;reason=null;return true;
        }
        public static WorldEventView GetView(RunState run)
        {
            var o=run?.WorldProgress?.Active;if(o==null||o.acknowledged)return null;
            var lines=o.Lines;var line=lines!=null&&o.lineIndex>=0&&o.lineIndex<lines.Count?lines[o.lineIndex]:null;
            var view=new WorldEventView {OccurrenceId=o.occurrenceId,Title=o.title,Kind=o.kind,Phase=o.phase,
                Year=o.year,LineIndex=o.lineIndex,LineCount=lines?.Count??0,SpeakerId=line?.speakerId??"",
                Text=line?.text??"",BackgroundKey=o.kind==WorldCalendarKind.Festival?"새봄 대축제":"마을 광장",
                CanAdvance=o.phase==WorldEventPhase.Dialogue,CanComplete=o.phase==WorldEventPhase.ReadyResult,
                CanAcknowledge=o.phase==WorldEventPhase.Result,
                Summary=o.kind==WorldCalendarKind.Return?"길에서 가져온 작은 변화를 마을 사람들과 나누었다.":
                    o.kind==WorldCalendarKind.Festival?FestivalSummary(o):BattleSummary(o),
                RewardText=o.completed?(o.cardAwarded?"새 기억카드를 얻었습니다.":"새로운 경험을 여정에 기록했습니다."):
                    "완료한 경험이 여정에 기록됩니다."};
            if(o.phase==WorldEventPhase.CompetitionSelection)view.Choices=FestivalChoices(o);
            else if(o.phase==WorldEventPhase.TeamSelection)view.Choices=TeamChoices(run,o);
            return view;
        }
        public static bool Advance(RunState run,string occurrenceId,int expectedCursor,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||o.phase!=WorldEventPhase.Dialogue||o.lineIndex!=expectedCursor)
            {reason="WORLD_STALE_DIALOGUE_COMMAND";return false;}
            if(o.lineIndex+1<o.Lines.Count)o.lineIndex++;
            else o.phase=o.kind==WorldCalendarKind.Return?WorldEventPhase.ReadyResult:
                o.kind==WorldCalendarKind.Festival?WorldEventPhase.CompetitionSelection:WorldEventPhase.TeamSelection;
            reason=null;return true;
        }
        public static bool SkipDialogue(RunState run,string occurrenceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||o.phase!=WorldEventPhase.Dialogue)return false;
            o.lineIndex=o.Lines.Count-1;return Advance(run,occurrenceId,o.lineIndex,out reason);
        }
        public static bool Choose(RunState run,string occurrenceId,string choiceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason))return false;
            if(o.phase==WorldEventPhase.CompetitionSelection)return ChooseFestival(run,o,choiceId,out reason);
            if(o.phase==WorldEventPhase.TeamSelection)return ChooseTeam(run,o,choiceId,out reason);
            reason="WORLD_CHOICE_NOT_AVAILABLE";return false;
        }
        public static bool TryComplete(RunState run,LifeCalendar calendar,string occurrenceId,out string reason)
        {
            if(!Validate(run,calendar,out reason)||!Active(run,occurrenceId,out var o,out reason))return false;
            if(o.completed){reason=null;return true;}
            if(o.phase!=WorldEventPhase.ReadyResult){reason="WORLD_RESULT_NOT_READY";return false;}
            string id=o.kind==WorldCalendarKind.Festival?"MEM_WORLD_FESTIVAL_FIRST":
                o.kind==WorldCalendarKind.Return?"MEM_WORLD_RETURN_FIRST":"MEM_WORLD_TEAM_FIRST";
            var content=MemoryCardLibrary.Find(id);if(content==null){reason="WORLD_MEMORY_MISSING";return false;}
            var capture=run.MemoryCards.TryCapture(content,"WORLD_COMPLETE","WorldScene1|"+o.occurrenceId,
                "WorldComplete1|"+o.occurrenceId,out _);
            if(capture!=MemoryCaptureResult.Captured&&capture!=MemoryCaptureResult.AlreadyOwned)
            {reason="WORLD_MEMORY_CAPTURE_REJECTED:"+capture;return false;}
            o.cardId=id;o.cardRouteId="WORLD_COMPLETE";o.cardAwarded=capture==MemoryCaptureResult.Captured;
            o.completed=true;o.phase=WorldEventPhase.Result;reason=null;return true;
        }
        public static bool TryAcknowledge(RunState run,string occurrenceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||!o.completed||o.phase!=WorldEventPhase.Result)return false;
            o.acknowledged=true;o.phase=WorldEventPhase.Acknowledged;run.WorldProgress.activeIndex=-1;reason=null;return true;
        }
        internal static bool Active(RunState run,string id,out WorldEventOccurrenceState o,out string reason)
        {
            o=run?.WorldProgress?.Active;reason="WORLD_ACTIVE_OCCURRENCE_REQUIRED";
            if(o==null||o.occurrenceId!=id||o.acknowledged||o.sourceHalfMonth!=run.HalfMonthIndex)return false;
            reason=null;return true;
        }
        public static bool Validate(RunState run,LifeCalendar calendar,out string reason)
        {
            try{return ValidateCore(run,calendar,out reason);}
            catch(Exception error) when(error is ArgumentException||error is InvalidOperationException||error is NullReferenceException||
                error is IndexOutOfRangeException||error is OverflowException)
            {reason="WORLD_ENVELOPE_MALFORMED";return false;}
        }
        static bool ValidateCore(RunState run,LifeCalendar calendar,out string reason)
        {
            reason="WORLD_ENVELOPE_INVALID";var s=run?.WorldProgress;
            if(s==null||s.schemaVersion!=1||s.notBeforeHalfMonth<0||s.notBeforeHalfMonth>120||
                s.occurrences==null||s.calendarSnapshot==null||s.activeIndex< -1||s.activeIndex>=s.occurrences.Count)return false;
            if(!s.hasCalendar)
            {
                var empty=s.calendarSnapshot;
                if(s.occurrences.Count!=0||s.activeIndex!=-1||empty.seed!=0||empty.birthdayMonth!=0||empty.birthdayDay!=0||
                    run.MemoryCards==null||run.MemoryCards.Entries==null||run.MemoryCards.Entries.Any(c=>c.CardId.StartsWith("MEM_WORLD_",StringComparison.Ordinal))||
                    !string.IsNullOrEmpty(empty.runId)||!string.IsNullOrEmpty(empty.definitionFingerprint)||!string.IsNullOrEmpty(empty.frozenCoreFingerprint)||
                    empty.placements==null||empty.placements.Count!=0||empty.reservations==null||empty.reservations.Count!=0||
                    empty.unplaced==null||empty.unplaced.Count!=0||empty.conflicts==null||empty.conflicts.Count!=0)return false;
                reason=null;return true;
            }
            if(run.CalendarPlacements==null||!BirthdayService.TryParseBirthday(run.PlayerState.Birthday,out int month,out int day))return false;
            if(!WorldCalendarPlanner.TryValidate(s.calendarSnapshot,WorldEventCalendar.Definition(calendar,s.notBeforeHalfMonth),
                run.CalendarPlacements,run.RunId,run.RunSeed,month,day,out reason))return false;
            var possible=WorldEventCalendar.Playable(s.calendarSnapshot,run.CalendarPlacements,s.notBeforeHalfMonth);
            var seen=new HashSet<string>(StringComparer.Ordinal);int active=0,previous=-1;
            for(int i=0;i<s.occurrences.Count;i++)
            {
                var o=s.occurrences[i];var p=o==null?null:possible.FirstOrDefault(x=>x.occurrenceId==o.occurrenceId);
                if(o==null||p==null||!seen.Add(o.occurrenceId)||o.ruleId!=p.ruleId||o.sourceHalfMonth!=p.offset||
                    o.kind!=p.kind||o.sourceHalfMonth>run.HalfMonthIndex||o.year!=p.offset/24+1||
                    o.sourceHalfMonth<=previous||
                    !WorldEventScripts.Validate(run,o,out reason))return false;
                previous=o.sourceHalfMonth;
                var rule=WorldEventCalendar.Definition(calendar,s.notBeforeHalfMonth).Rules.FirstOrDefault(x=>x.Id==o.ruleId);
                if(rule!=null)foreach(string prior in rule.AfterEventIds)
                    if(prior.StartsWith("EV_CORE_",StringComparison.Ordinal)?!run.EventStates.IsCompleted(prior):
                        !s.occurrences.Any(x=>x.ruleId==prior&&x.completed&&x.sourceHalfMonth<o.sourceHalfMonth))return false;
                if(!o.acknowledged){active++;if(s.activeIndex!=i||o.sourceHalfMonth!=run.HalfMonthIndex)return false;}
                if(o.acknowledged!= (o.phase==WorldEventPhase.Acknowledged)||
                    o.completed!=(o.phase==WorldEventPhase.Result||o.phase==WorldEventPhase.Acknowledged))return false;
                if(o.kind==WorldCalendarKind.Festival&&!ValidateFestival(run,o,out reason))return false;
                if(o.kind==WorldCalendarKind.Combat&&!ValidateBattle(run,o,out reason))return false;
                if(o.completed)
                {
                    string expectedId=o.kind==WorldCalendarKind.Festival?"MEM_WORLD_FESTIVAL_FIRST":o.kind==WorldCalendarKind.Return?"MEM_WORLD_RETURN_FIRST":"MEM_WORLD_TEAM_FIRST";
                    var c=run.MemoryCards.Find(o.cardId);
                    if(c==null||o.cardId!=expectedId||o.cardRouteId!="WORLD_COMPLETE"||c.RouteId!=o.cardRouteId)return false;
                    bool thisCapture=c.SceneOccurrenceId=="WorldScene1|"+o.occurrenceId;
                    if(o.cardAwarded!=thisCapture||thisCapture&&c.CompletionEvidenceId!="WorldComplete1|"+o.occurrenceId)return false;
                }
                if(!o.completed&&(!string.IsNullOrEmpty(o.cardId)||!string.IsNullOrEmpty(o.cardRouteId)||o.cardAwarded))return false;
            }
            if(active>1||(active==0&&s.activeIndex!=-1))return false;
            foreach(var card in run.MemoryCards.Entries.Where(c=>c.CardId.StartsWith("MEM_WORLD_",StringComparison.Ordinal)))
            {
                if(!s.occurrences.Any(o=>o.completed&&o.cardAwarded&&o.cardId==card.CardId&&
                    card.SceneOccurrenceId=="WorldScene1|"+o.occurrenceId&&card.CompletionEvidenceId=="WorldComplete1|"+o.occurrenceId))return false;
                var route=MemoryCardLibrary.Find(card.CardId)?.Routes.FirstOrDefault(r=>r.Id==card.RouteId);
                if(route==null||route.Policy!=card.ImprintPolicy||route.Imprint.Execution!=card.Imprint.Execution||
                    route.Imprint.Insight!=card.Imprint.Insight||route.Imprint.Connection!=card.Imprint.Connection)return false;
            }
            foreach(var p in possible.Where(p=>p.offset<run.HalfMonthIndex))
                if(!s.occurrences.Any(o=>o.occurrenceId==p.occurrenceId&&o.completed&&o.acknowledged))return false;
            reason=null;return true;
        }
        internal static int Draw(string key,int maximum)
        {
            using(var sha=SHA256.Create())
            {var b=sha.ComputeHash(Encoding.UTF8.GetBytes(key));uint n=(uint)b[0]<<24|(uint)b[1]<<16|(uint)b[2]<<8|b[3];return(int)(n%(uint)maximum);}
        }
        internal static string Digest(string text)
        {using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","").ToLowerInvariant();}
    }
}
