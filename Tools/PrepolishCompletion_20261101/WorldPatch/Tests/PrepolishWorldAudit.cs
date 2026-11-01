#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    /// <summary>Real planner/service/native-combat APIs; synthetic zero-XP life slots isolate world side effects.
    /// Does not prove production UI or natural balance. Writes only its report, never any save slot.</summary>
    public static class PrepolishWorldAudit
    {
        const string Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101/world-events";
        const string Activity="ACT_TRAIN_SELF_STAMINA_BASIC";
        static int checks,events,returns,festivals,combats,resumes,battles,slots,boosts,escaped,escapeFailed;
        static readonly HashSet<string> exported=new HashSet<string>();
        [Serializable] sealed class Report {public string status,error,scope;public int checks,events,returns,festivals,combats,resumes,battles,settledSlots,boosts,escaped,escapeFailed;public bool ownerSaveAccess,productionChanged;}
        static void Need(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
        public static void Execute(){try{Run();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
        public static int Run()
        {
            RoutineDialogueAudit.RequireIsolated();checks=events=returns=festivals=combats=resumes=battles=slots=boosts=escaped=escapeFailed=0;exported.Clear();
            Directory.CreateDirectory(Review);var report=new Report{status="RUNNING",scope="Fresh five-year frozen Core18 calendars, actual480 synthetic zero-XP activity settlements, world20 presentations, native7-turn battles, JSON cursor replay and zero numeric world writes. Not natural progression, UI play or Owner review."};
            try
            {
                var calendar=new LifeCalendar(3,5,4);
                var schedule=AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>("Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset");
                Need(schedule!=null,"Full18 schedule missing");
                for(int seed=0;seed<32;seed++)CalendarMatrix(calendar,schedule,seed);
                RejectHybridCards(calendar,schedule);
                FiveYears(calendar,schedule);
                report.status="PASS";
            }
            catch(Exception e){report.status="FAIL";report.error=e.ToString();throw;}
            finally
            {
                report.checks=checks;report.events=events;report.returns=returns;report.festivals=festivals;report.combats=combats;report.resumes=resumes;report.battles=battles;report.settledSlots=slots;
                report.boosts=boosts;report.escaped=escaped;report.escapeFailed=escapeFailed;
                File.WriteAllText(Review+"/domain-audit.json",JsonUtility.ToJson(report,true));
                Debug.Log("PREPOLISH_WORLD_AUDIT "+report.status+" Checks="+checks+" Events="+events+" Slots="+slots);
            }
            return checks;
        }
        static RunState Fresh(LifeCalendar calendar,LifeCoreScheduleDefinition schedule,int seed)
        {
            var player=PlayerState.CreateLifeInitialState(0);Need(player.TrySetBirthday(calendar,3,1),"Birthday");
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);
            JsonUtility.FromJsonOverwrite("{\"runSeed\":"+seed+"}",run);
            run.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(schedule,calendar,run));
            Need(run.WorldProgress!=null&&run.WorldProgress.NotBeforeHalfMonth==0,"Fresh world state");return run;
        }
        static void CalendarMatrix(LifeCalendar calendar,LifeCoreScheduleDefinition schedule,int seed)
        {
            var run=Fresh(calendar,schedule,seed);string cores=JsonUtility.ToJson(run.CalendarPlacements);
            Need(WorldEventService.Validate(run,calendar,out var reason),"Empty world validate: "+reason);
            // Priority regression: an empty-world actual RunState serializer roundtrip.
            Need(RunStateJsonSerializer.TrySerialize(run,out var initial),"Fresh actual serializer");
            Need(RunStateJsonSerializer.TryDeserialize(initial,out var initialLoaded),"Fresh actual deserializer");
            Need(WorldEventService.Validate(initialLoaded,calendar,out reason),"Fresh world roundtrip: "+reason);
            Need(WorldEventService.TryEnsureCalendar(run,calendar,out reason),"Plan world: "+reason);
            var planned=WorldEventCalendar.Playable(run.WorldProgress.Calendar,run.CalendarPlacements,0);
            Need(planned.Count==20&&planned.Count(x=>x.kind==WorldCalendarKind.Festival)==5&&planned.Count(x=>x.kind==WorldCalendarKind.Return)==7&&planned.Count(x=>x.kind==WorldCalendarKind.Combat)==8,"World20 count");
            Need(planned.All(p=>p.offset<118)&&planned.Select(p=>p.offset).Distinct().Count()==20,"Collision/final reservation");
            Need(planned.All(p=>!run.CalendarPlacements.Placements.Any(c=>c.HalfMonthOffset==p.offset)),"Core collision");
            Need(JsonUtility.ToJson(run.CalendarPlacements)==cores,"Core snapshot changed");
            Need(WorldSaveEnvelope.Validate(JsonUtility.ToJson(run),run,calendar,out reason),"Raw world envelope: "+reason);
            var clone=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
            Need(WorldEventService.Validate(clone,calendar,out reason),"Calendar roundtrip: "+reason);
            Need(JsonUtility.ToJson(clone.WorldProgress.Calendar)==JsonUtility.ToJson(run.WorldProgress.Calendar),"Calendar reroll");
            // Migration bound is next-half; no historical world completion/capture is manufactured.
            for(int bound=1;bound<=120;bound+=7)
            {
                var snap=WorldCalendarPlanner.Create(WorldEventCalendar.Definition(calendar,bound),run.CalendarPlacements,run.RunId,run.RunSeed,3,1);
                var future=WorldEventCalendar.Playable(snap,run.CalendarPlacements,bound);
                Need(future.All(p=>p.offset>=bound&&p.offset<118),"Migration retroactive placement");
            }
        }
        static void RejectHybridCards(LifeCalendar calendar,LifeCoreScheduleDefinition schedule)
        {
            var run=Fresh(calendar,schedule,92525);
            Need(run.MemoryCards.TryCapture(MemoryCardLibrary.Find("MEM_WORLD_RETURN_FIRST"),"WORLD_COMPLETE","WorldScene1|forged","WorldComplete1|forged",out _)==MemoryCaptureResult.Captured,"Hybrid fixture capture");
            Need(!WorldEventService.Validate(run,calendar,out _),"World card without current world ledger accepted");
            JsonUtility.FromJsonOverwrite("{\"saveVersion\":25}",run);
            Need(!WorldSaveEnvelope.Validate("{}",run,calendar,out _),"Save25 foreign world card without field accepted");
        }
        static HalfMonthXpProgression Life(LifeCalendar calendar,RunState run)=>new HalfMonthXpProgression(calendar,run.PlayerState,
            id=>id==Activity,id=>new ActivityGrowthInput(id,(string)null,0),StatXpOverflowPolicy.Discard,
            new LifeResourcePolicy(100,0,100,30,0,80,new[]{100,100,100,100,100},Array.Empty<int>(),0,new[]{30,60,80},new[]{20,50,80}),
            id=>new ActivityResourceInput(id,0,5,0));
        static void FiveYears(LifeCalendar calendar,LifeCoreScheduleDefinition schedule)
        {
            var run=Fresh(calendar,schedule,47021);var life=Life(calendar,run);
            // Synthetic actor stats are frozen inputs, not natural growth or Owner data.
            foreach(var stat in run.PlayerState.Stats)run.PlayerState.SetStatValueForDebug(stat.StatId.Value,50);
            Need(WorldEventService.TryEnsureCalendar(run,calendar,out var reason),"Calendar ensure "+reason);
            for(int offset=0;offset<120;offset++)
            {
                for(int slot=0;slot<4;slot++)Need(life.Plan.TrySetSlot(slot,Activity,out _),"Slot assignment");
                Need(life.TryConfirmPlan(out _),"Confirm");for(int slot=0;slot<4;slot++){Need(life.TryApplySlot(life.Plan,slot,out _,out _),"Pay slot");slots++;}
                run.SetLifeProgress(life.CaptureState(),offset,false);
                foreach(var core in run.CalendarPlacements.Placements.Where(c=>c.HalfMonthOffset==offset))run.EventStates.TryMarkCompleted(new StableId(core.EventId),out _);
                int gold=run.PlayerState.Gold,fatigue=run.PlayerState.Fatigue,energy=run.PlayerState.EnergyBudgetCurrent;
                Need(WorldEventService.TryBeginDueAfterPlan(run,calendar,out bool began,out reason),"Begin: "+reason);
                if(began)
                {
                    events++;var active=run.WorldProgress.Active;if(active.Kind==WorldCalendarKind.Return)returns++;else if(active.Kind==WorldCalendarKind.Festival)festivals++;else combats++;
                    Present(run,calendar);
                    Need(run.PlayerState.Gold==gold&&run.PlayerState.Fatigue==fatigue&&run.PlayerState.EnergyBudgetCurrent==energy,"World numeric mutation");
                }
                if(offset<119){Need(life.TryStartNextPlan(life.Plan,out _),"Next life plan");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
            }
            Need(events==20&&returns==7&&festivals==5&&combats==8&&slots==480,"Five-year totals");
            Need(run.MemoryCards.Entries.Count(e=>e.CardId.StartsWith("MEM_WORLD_",StringComparison.Ordinal))==3,"First-family capture count");
            Need(run.MemoryCards.Entries.Where(e=>e.CardId.StartsWith("MEM_WORLD_",StringComparison.Ordinal)).All(e=>e.Imprint.Total==5),"World imprint five");
            var forged=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
            JsonUtility.FromJsonOverwrite("{\"completionEvidenceId\":\"forged\"}",forged.MemoryCards.Find("MEM_WORLD_RETURN_FIRST"));
            Need(!WorldEventService.Validate(forged,calendar,out _),"Altered card cause accepted");
        }
        static void Checkpoint(RunState run,LifeCalendar calendar)
        {
            Need(WorldEventService.Validate(run,calendar,out var reason),"World domain: "+reason);
            string json=JsonUtility.ToJson(run);var copy=JsonUtility.FromJson<RunState>(json);
            Need(WorldEventService.Validate(copy,calendar,out reason),"Replay: "+reason);
            Need(WorldSaveEnvelope.Validate(json,copy,calendar,out reason),"Raw replay: "+reason);
            Need(JsonUtility.ToJson(copy.WorldProgress)==JsonUtility.ToJson(run.WorldProgress),"World state changed on restore");resumes++;
        }
        static void Present(RunState run,LifeCalendar calendar)
        {
            var o=run.WorldProgress.Active;string id=o.OccurrenceId;Checkpoint(run,calendar);int steps=0;
            while(!o.Completed&&steps++<400)
            {
                var view=WorldEventService.GetView(run);Need(view!=null,"View");
                ExportFixture(run,view);
                if(view.Phase==WorldEventPhase.Dialogue)
                {Need(WorldEventService.Advance(run,id,view.LineIndex,out _),"Advance");Need(!WorldEventService.Advance(run,id,view.LineIndex,out _),"Stale dialogue accepted");}
                else if(view.Phase==WorldEventPhase.CompetitionSelection)
                {Need(view.Choices.Count>0&&WorldEventService.Choose(run,id,view.Choices[0].Id,out _),"Festival choose");}
                else if(view.Phase==WorldEventPhase.CompetitionPlayback)
                {
                    var c=WorldEventService.GetCompetitionView(run);if(c.Tick<32)Need(WorldEventService.TickCompetition(run,id,c.Tick,out _),"Tick");
                    else{Need(WorldEventService.ResolveCompetition(run,id,out _),"Resolve");var final=WorldEventService.GetCompetitionView(run);Need(final.Rows.Select(r=>r.Rank).Distinct().Count()==final.Rows.Count,"Rank uniqueness");}
                }
                else if(view.Phase==WorldEventPhase.TeamSelection)
                {
                    Need(WorldEventService.Choose(run,id,"TEAM_PICK:FRIEND_URIYA",out _),"Team select");
                    var selection=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
                    Need(WorldEventService.Choose(selection,id,"TEAM_PICK:FRIEND_DEBORAH",out _),"Second companion");
                    Need(!WorldEventService.Choose(selection,id,"TEAM_PICK:FRIEND_TIMOTHY",out _),"Third companion accepted");
                    Need(WorldEventService.Choose(run,id,"TEAM_START",out _),"Team start");
                    var escape=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(run));
                    Need(WorldEventService.TryEscapeBattleTurn(escape,id,0,out bool gotAway,out _),"Turn escape");
                    if(gotAway)
                    {
                        escaped++;
                        if(exported.Add("team-escaped")){string folder=Review+"/ui-fixtures";Directory.CreateDirectory(folder);File.WriteAllText(folder+"/team-escaped.json",JsonUtility.ToJson(escape,true));}
                    }
                    else escapeFailed++;Checkpoint(escape,calendar);
                    Need(!WorldEventService.TryEscapeBattleTurn(escape,id,0,out _,out _),"Duplicate escape accepted");
                }
                else if(view.Phase==WorldEventPhase.Battle)
                {
                    Need(WorldEventService.GetBattle(run,out var battle,out _),"Battle replay");
                    if(battle.IsFinished){Need(WorldEventService.CompleteBattle(run,id,out _),"Complete battle");battles++;}
                    else if(battle.AwaitingAdvance)Need(WorldEventService.AdvanceBattleTurn(run,id,out _),"Battle next");
                    else
                    {
                        int turn=battle.TurnIndex,card=-1;
                        for(int n=0;n<battle.Cards.Count;n++)
                            if(battle.IsCardUsed(n))Need(!WorldEventService.DecideBattle(run,id,turn,battle.CurrentAction.Axis,n,out _),"Card reused in battle");
                            else if(card<0)card=n;
                        Need(WorldEventService.DecideBattle(run,id,turn,battle.CurrentAction.Axis,card,out _),"Battle decision");if(card>=0)boosts++;
                        Need(!WorldEventService.DecideBattle(run,id,turn,battle.CurrentAction.Axis,-1,out _),"Duplicate fight accepted");
                    }
                }
                else if(view.Phase==WorldEventPhase.ReadyResult)
                {
                    Need(WorldEventService.TryComplete(run,calendar,id,out var reason),"World complete "+reason);
                    string paid=JsonUtility.ToJson(run);Need(WorldEventService.TryComplete(run,calendar,id,out _),"Idempotent complete");Need(JsonUtility.ToJson(run)==paid,"Duplicate world reward");
                }
                else throw new InvalidOperationException("Unknown world phase "+view.Phase);
                Checkpoint(run,calendar);
            }
            Need(o.Completed&&steps<400,"World event did not finish");ExportFixture(run,WorldEventService.GetView(run));Need(WorldEventService.TryAcknowledge(run,id,out _),"ACK");
            Need(!WorldEventService.TryAcknowledge(run,id,out _),"Double ACK accepted");Checkpoint(run,calendar);
            foreach(var card in run.MemoryCards.Entries)if(!run.MemoryCards.IsEquipped(card.CardId))Need(run.MemoryCards.TryToggle(card.CardId),"Equip actual earned world card");
        }
        static void ExportFixture(RunState run,WorldEventView view)
        {
            string key=null;
            if(view.Phase==WorldEventPhase.Dialogue)key=view.Kind==WorldCalendarKind.Return?"return-dialogue":view.Kind==WorldCalendarKind.Festival?"festival-dialogue":"team-dialogue";
            else if(view.Phase==WorldEventPhase.CompetitionSelection)key="festival-selection";
            else if(view.Phase==WorldEventPhase.CompetitionPlayback&&WorldEventService.GetCompetitionView(run).Tick>=8)key="festival-playback";
            else if(view.Phase==WorldEventPhase.TeamSelection)key="team-selection";
            else if(view.Phase==WorldEventPhase.Battle)key=view.Kind==WorldCalendarKind.Festival?"martial-battle":"team-battle";
            else if(view.Phase==WorldEventPhase.ReadyResult)key=view.Kind==WorldCalendarKind.Festival?"festival-ready-result":view.Kind==WorldCalendarKind.Return?"return-ready-result":"team-ready-result";
            else if(view.Phase==WorldEventPhase.Result)key=view.Kind==WorldCalendarKind.Festival?"festival-result":view.Kind==WorldCalendarKind.Return?"return-result":"team-result";
            if(key==null||!exported.Add(key))return;
            string folder=Review+"/ui-fixtures";Directory.CreateDirectory(folder);File.WriteAllText(folder+"/"+key+".json",JsonUtility.ToJson(run,true));
        }
    }
}
#endif
