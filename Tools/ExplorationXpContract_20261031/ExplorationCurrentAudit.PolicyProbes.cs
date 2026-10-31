#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.ExplorationPreview;
namespace UDT3.EditorTools
{
    public static partial class ExplorationCurrentAudit
    {
        [Serializable] public sealed class PolicyCase
        {
            public string name, lastOutcome, scope="Owned deterministic one-field domain sequence. Synthetic initial stats; actual movement/encounter/combat/rest APIs. No physical UI or natural-player probability claim.";
            public int initialStat,totalHours,execSum,moved,uniqueMoves,camps,encounters,materials,currentXp,movementCapacity,exactMovementXp,normalizedMovementXp,activeXp,settledXp,discardedXp;
            public double tilesPerDay,elapsed,walkingHours,restHours,escapeHours,combatHours,movementPaddingHours,restPaddingHours;
            public bool valid,roundTrip,lifeRestored;
        }
        [Serializable] public sealed class QuoteCase
        {
            public int stateDerivedXp,quotedXp,paidXp;
            public bool actualApiQuoteAccepted,settled,serialized,deserialized,upgraded,lifeRestored;
            public string scope="Synthetic mismatched numeric quote through public domain APIs; not the production UI path, a cheat demonstration or Owner-save manipulation.";
        }
        static void RunPolicyCases()
        {
            foreach(int value in new[]{10,25,50,100})foreach(int hours in new[]{72,96})
            { RunWalk("patrol",value,hours);RunWalk("frontier",value,hours); }
            foreach(int hours in new[]{72,96})RunWalk("late-camp-padding",100,hours);
            foreach(int hours in new[]{72,96}){RunWalk("early-return",10,hours);RunWalk("faint-wrong-axis",10,hours);}
            foreach(int quote in new[]{0,12,24})RunQuote(quote);
        }
        static RunState BeginOwned(int value,int hours,out HalfMonthXpProgression life)
        {
            var run=Fresh();
            foreach(var stat in run.PlayerState.Stats)JsonUtility.FromJsonOverwrite("{\"value\":"+value+",\"xp\":0}",stat);
            life=Progression(run);
            for(int slot=0;slot<4;slot++)Need(life.Plan.TrySetSlot(slot,slot==0?ExplorationSlotSession.ActivityId:Rest,out _),"Owned policy plan");
            run.SetLifeProgress(life.CaptureState(),0,false);
            Need(TrustQuestService.TrySetExplorationTarget(run,0,"W1",out var reason),"Owned W1 target: "+reason);
            Need(life.TryConfirmPlan(out _),"Confirm owned policy plan");run.SetLifeProgress(life.CaptureState(),0,false);
            Need(ManualExplorationSession.Begin(run,0,hours,out reason),"Begin actual manual route: "+reason);
            return run;
        }
        static int Candidate(int moved,int capacity)=>Math.Min(24,(int)(24L*moved/capacity));
        static int HourXp(double hours,int total)=>Math.Min(24,Math.Max(0,(int)Math.Floor(24*hours/total+1e-9)));
        static void RunWalk(string mode,int value,int hours)
        {
            var run=BeginOwned(value,hours,out var life);var s=run.ExplorationProgress;
            var row=new PolicyCase{name=mode+"-"+value+"-"+hours,initialStat=value,totalHours=hours,execSum=3*value,tilesPerDay=s.TilesPerDay};
            report.routes.Add(row);
            var first=new Vector2Int(s.MapState.TileX,s.MapState.TileY);var second=FindNeighbor(s.MapState,first);
            bool ended=false;
            for(int guard=0;guard<8000;guard++)
            {
                Need(ExplorationProgressState.Validate(run),"Actual policy route invalid "+row.name);
                if(s.IsFinished){ended=true;break;}
                if(s.EncounterPending)
                {
                    if(mode=="faint-wrong-axis")
                    {
                        double beforeFight=s.ElapsedHours;
                        Need(ExplorationSlotSession.BeginCombat(run,out _,out var fightWhy),"Actual wrong-axis encounter: "+fightWhy);
                        row.combatHours+=s.ElapsedHours-beforeFight;continue;
                    }
                    double before=s.ElapsedHours;Need(ExplorationSlotSession.TryEscape(run,out _,out var why),"Real encounter escape: "+why);
                    double spent=s.ElapsedHours-before;row.escapeHours+=Math.Min(.25,spent);row.combatHours+=Math.Max(0,spent-.25);continue;
                }
                if(s.InCombat)
                {
                    Need(ExplorationSlotSession.RestoreCombat(run,out var battle,out var why),"Real battle replay: "+why);
                    if(battle.IsFinished)Need(ExplorationSlotSession.CompleteCombat(run,out why),"Real battle finish: "+why);
                    else if(battle.AwaitingAdvance)Need(ExplorationSlotSession.AdvanceCombatTurn(run,out why),"Real battle advance: "+why);
                    else
                    {
                        var chosen=mode=="faint-wrong-axis"?(CombatAxis)(((int)battle.CurrentAction.Axis+1)%3):battle.CurrentAction.Axis;
                        Need(ExplorationSlotSession.DecideCombat(run,battle.TurnIndex,chosen,-1,out _,out why),"Real combat choice: "+why);
                    }
                    continue;
                }
                Need(s.Phase==ExplorationPhase.Moving,"Unexpected real phase");
                if(mode=="early-return"&&s.MovedTiles>=40)
                {
                    bool returned=false;
                    foreach(var d in Directions)if(ManualExplorationSession.IsVillageReturnStep(run,d.x,d.y))
                    {Need(ManualExplorationSession.ReturnThroughVillageExit(run,d.x,d.y,out _),"Actual village boundary return");returned=true;break;}
                    if(returned)continue;
                }
                if(s.CurrentMargin<=0 || mode=="late-camp-padding"&&s.TotalHours-s.ElapsedHours<5.5)
                {
                    double before=s.ElapsedHours;int count=s.CampCount;
                    Need(ExplorationSlotSession.Camp(run,out var why),"Actual route camp: "+why);
                    double spent=s.ElapsedHours-before;
                    if(s.CampCount==count+1)row.restHours+=spent;else row.restPaddingHours+=spent;
                    continue;
                }
                Vector2Int current=new Vector2Int(s.MapState.TileX,s.MapState.TileY),direction;
                if(mode=="early-return"&&s.MovedTiles>=40)direction=VillageExitStep(s.MapState,current);
                else if(mode=="patrol"||mode=="early-return")direction=(current==first?second:first)-current;
                else direction=FrontierStep(s.MapState,current);
                double previous=s.ElapsedHours;int previousMoves=s.MovedTiles;
                Need(ManualExplorationSession.Move(run,direction.x,direction.y,out var moveWhy),"Actual route move: "+moveWhy);
                double delta=s.ElapsedHours-previous;
                if(s.MovedTiles>previousMoves)row.walkingHours+=delta;
                else if(s.IsFinished)row.movementPaddingHours+=delta;
                else Need(s.EncounterPending&&delta==0,"Rejected movement consumed unclassified time");
            }
            Need(ended,"Actual policy route failed to terminate");
            row.moved=s.MovedTiles;row.uniqueMoves=s.MapState.SurveyedCells.Count-1;row.camps=s.CampCount;row.encounters=s.EncounterCount;
            row.materials=s.CollectedQuantity;row.elapsed=s.ElapsedHours;row.currentXp=s.AwardedXp;row.lastOutcome=s.LastOutcome.ToString();
            if(mode=="early-return")Need(s.ElapsedHours<hours&&s.MovedTiles>=40&&s.MovedTiles<=48,"Actual partial return must retain partial clock");
            if(mode=="faint-wrong-axis")Need(s.LastOutcome==CombatOutcome.Faint,"Actual wrong-axis route must end in faint");
            row.movementCapacity=(int)((long)hours*(510+3*row.execSum)/240);
            row.normalizedMovementXp=Candidate(row.moved,row.movementCapacity);
            row.exactMovementXp=HourXp(row.walkingHours,hours);
            row.activeXp=HourXp(row.walkingHours+row.combatHours+row.escapeHours,hours);
            Need(Math.Abs(row.walkingHours-row.moved*24/row.tilesPerDay)<1e-6,"Walking time accounting differs");
            Need(Math.Abs(row.elapsed-row.walkingHours-row.combatHours-row.escapeHours-row.restHours-row.restPaddingHours-row.movementPaddingHours)<1e-6,"Actual elapsed buckets differ");
            Need(row.moved<=row.movementCapacity&&row.normalizedMovementXp>=row.exactMovementXp&&row.normalizedMovementXp-row.exactMovementXp<=1,"Candidate normalized boundary differs");
            Need(life.Settlement.TryResolveExplorationSlot(0,row.currentXp,out _),"Actual current route quote");
            Need(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Actual current route settlement");
            row.settledXp=receipt.TotalAwardedXp;row.discardedXp=(int)receipt.StatChanges.Sum(x=>x.DiscardedXp);
            run.SetLifeProgress(life.CaptureState(),0,false);Need(ExplorationSlotSession.MarkSettled(run,out _),"Actual current route settle mark");
            row.valid=ExplorationProgressState.Validate(run);Need(row.valid,"Paid current route invalid");
            RoundTripCurrent(run,out row.roundTrip,out row.lifeRestored);
        }
        static void RunQuote(int quote)
        {
            var run=BeginOwned(10,72,out var life);while(!run.ExplorationProgress.IsFinished)Need(ExplorationSlotSession.Camp(run,out _),"Quote control full camp");
            var row=new QuoteCase{stateDerivedXp=run.ExplorationProgress.AwardedXp,quotedXp=quote};report.settlementCrosschecks.Add(row);
            row.actualApiQuoteAccepted=life.Settlement.TryResolveExplorationSlot(0,quote,out _);
            Need(row.actualApiQuoteAccepted,"Current bounded quote API changed");
            Need(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Pay bounded current quote");row.paidXp=receipt.TotalAwardedXp;
            run.SetLifeProgress(life.CaptureState(),0,false);row.settled=ExplorationSlotSession.MarkSettled(run,out _);Need(row.settled,"Mark bounded quote");
            row.serialized=RunStateJsonSerializer.TrySerialize(run,out var json);
            RunState copy=null;row.deserialized=row.serialized&&RunStateJsonSerializer.TryDeserialize(json,out copy);
            row.upgraded=row.deserialized&&copy.TryUpgradeLegacyVersion();
            row.lifeRestored=row.upgraded&&RestoreCurrent(copy);
        }
        static void RoundTripCurrent(RunState run,out bool jsonValid,out bool restored)
        {
            jsonValid=RunStateJsonSerializer.TrySerialize(run,out var json)&&RunStateJsonSerializer.TryDeserialize(json,out var copy)&&copy.TryUpgradeLegacyVersion();
            Need(jsonValid,"Actual current state must serialize and upgrade");
            restored=false;
            if(!jsonValid)return;
            Need(RunStateJsonSerializer.TryDeserialize(json,out var again)&&again.TryUpgradeLegacyVersion(),"Second current decode");
            restored=RestoreCurrent(again);Need(restored,"Actual current outcome must restore");
        }
        static bool RestoreCurrent(RunState run)=>HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,run.LifeProgress,definition.CreatePolicy(),
            id=>definition.Resolve(catalog,id),out _,out _);
        static readonly Vector2Int[] Directions={Vector2Int.right,Vector2Int.up,Vector2Int.left,Vector2Int.down};
        static bool Walkable(ExplorationMapState map,Vector2Int p)=>p.x>=0&&p.y>=0&&p.x<ExplorationPreviewMap.Width&&p.y<ExplorationPreviewMap.Height&&
            ExplorationPreviewMap.IsWalkable(map.Field,p.x,p.y,map.LayoutVersion);
        static Vector2Int FindNeighbor(ExplorationMapState map,Vector2Int p)
        { foreach(var d in Directions)if(Walkable(map,p+d))return p+d;throw new InvalidOperationException("No real adjacent patrol tile"); }
        static Vector2Int VillageExitStep(ExplorationMapState map,Vector2Int start)
        {
            var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0)
            {
                var p=queue.Dequeue();foreach(var d in Directions)
                {
                    var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;
                    first[next]=p==start?d:first[p];
                    if(ExplorationPreviewMap.IsExitCell(map.Field,next.x,next.y,out var exit)&&ExplorationPreviewMap.TryExit(map.Field,exit,out var destination)&&destination==PreviewMapId.Village)return first[next];
                    queue.Enqueue(next);
                }
            }
            throw new InvalidOperationException("No real route to village exit");
        }
        static Vector2Int FrontierStep(ExplorationMapState map,Vector2Int start)
        {
            var known=new HashSet<string>(map.SurveyedCells);var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0)
            {
                var p=queue.Dequeue();foreach(var d in Directions)
                {
                    var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;
                    first[next]=p==start?d:first[p];
                    if(!known.Contains(ExplorationMapState.CellKey(map.FieldId,next.x,next.y)))return first[next];
                    queue.Enqueue(next);
                }
            }
            return FindNeighbor(map,start)-start;
        }
    }
}
#endif
