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
using UDT3.ExplorationPreview;
namespace UDT3.EditorTools
{
    public static partial class PrepolishFiveYearAudit
    {
        static readonly Vector2Int[] Directions={Vector2Int.right,Vector2Int.up,Vector2Int.left,Vector2Int.down};
        static bool Walkable(ExplorationMapState map,Vector2Int p)=>p.x>=0&&p.y>=0&&p.x<ExplorationPreviewMap.Width&&p.y<ExplorationPreviewMap.Height&&ExplorationPreviewMap.IsWalkable(map.Field,p.x,p.y,map.LayoutVersion);
        static Vector2Int FindNeighbor(ExplorationMapState map,Vector2Int p)
        {foreach(var d in Directions)if(Walkable(map,p+d))return p+d;throw new InvalidOperationException("No real adjacent map tile");}
        static Vector2Int FrontierStep(ExplorationMapState map,Vector2Int start)
        {
            var known=new HashSet<string>(map.SurveyedCells);var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Directions){var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;first[next]=p==start?d:first[p];if(!known.Contains(ExplorationMapState.CellKey(map.FieldId,next.x,next.y)))return first[next];queue.Enqueue(next);}}
            return FindNeighbor(map,start)-start;
        }
        static Vector2Int VillageStep(ExplorationMapState map,Vector2Int start)
        {
            var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{start};var first=new Dictionary<Vector2Int,Vector2Int>();queue.Enqueue(start);
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Directions){var next=p+d;if(!Walkable(map,next)||!seen.Add(next))continue;first[next]=p==start?d:first[p];if(ExplorationPreviewMap.IsExitCell(map.Field,next.x,next.y,out var exit)&&ExplorationPreviewMap.TryExit(map.Field,exit,out var dest)&&dest==PreviewMapId.Village)return first[next];queue.Enqueue(next);}}
            throw new InvalidOperationException("No path to village exit");
        }
        static void RunExploration(ref RunState run,ref HalfMonthXpProgression progress,Scenario scenario,Row row,int slot)
        {
            int hours=ActivityDayPresentation.GetRange(calendar.DaysInMonth(progress.CurrentDate.Month),progress.CurrentDate.Half,slot).DayCount*24;
            Need(hours==72||hours==96,"Native calendar exploration duration");
            Need(ManualExplorationSession.Begin(run,slot,hours,out var reason),"Actual manual exploration begin: "+reason);
            bool resumed=false,ended=false;int mode=progress.HalfMonthOffset%8;row.note=mode==0?"camp-only":mode==1?"40-step actual village return":mode==2?"frontier with wrong-axis combat":"frontier with matching-axis combat";
            for(int guard=0;guard<10000;guard++)
            {
                var state=run.ExplorationProgress;Need(ExplorationProgressState.Validate(run),"Live outing owner/source valid");
                if(state.IsFinished){ended=true;break;}
                if(state.EncounterPending){Need(ExplorationSlotSession.BeginCombat(run,out _,out reason),"Actual map encounter: "+reason);continue;}
                if(state.InCombat)
                {
                    Need(ExplorationSlotSession.RestoreCombat(run,out var combat,out reason),"Actual outing battle restore: "+reason);
                    if(combat.IsFinished)Need(ExplorationSlotSession.CompleteCombat(run,out reason),"Actual outing battle finish: "+reason);
                    else if(combat.AwaitingAdvance)Need(ExplorationSlotSession.AdvanceCombatTurn(run,out reason),"Actual outing turn advance: "+reason);
                    else Need(ExplorationSlotSession.DecideCombat(run,combat.TurnIndex,mode==2?(CombatAxis)(((int)combat.CurrentAction.Axis+1)%3):combat.CurrentAction.Axis,-1,out _,out reason),"Actual outing turn decision: "+reason);
                    continue;
                }
                if(!resumed&&state.MovedTiles>=20&&progress.HalfMonthOffset%12==6){RoundTrip(ref run,ref progress,scenario);resumed=true;continue;}
                if(mode==0||state.CurrentMargin<=0){Need(ExplorationSlotSession.Camp(run,out reason),"Actual outing rest: "+reason);continue;}
                if(mode==1&&state.MovedTiles>=40)
                {
                    bool returned=false;foreach(var d in Directions)if(ManualExplorationSession.IsVillageReturnStep(run,d.x,d.y)){Need(ManualExplorationSession.ReturnThroughVillageExit(run,d.x,d.y,out reason),"Actual boundary return: "+reason);returned=true;break;}
                    if(returned)continue;
                }
                var map=state.MapState;var current=new Vector2Int(map.TileX,map.TileY);var step=mode==1&&state.MovedTiles>=40?VillageStep(map,current):FrontierStep(map,current);
                Need(ManualExplorationSession.Move(run,step.x,step.y,out reason),"Actual map movement: "+reason);
            }
            Need(ended,"Manual outing termination bound");var done=run.ExplorationProgress;
            row.explorationMoves=done.MovedTiles;row.explorationHours=hours;row.explorationExecution=done.FrozenExecution;int sum=(int)Math.Round(3*done.FrozenExecution);
            row.explorationCapacity=(int)((long)hours*(510+3*sum)/240);row.explorationXp=Math.Min(24,(int)(24L*done.MovedTiles/row.explorationCapacity));
            Need(done.XpPolicyVersion==1&&done.AwardedXp==row.explorationXp,"Actual manual A1 arithmetic");
            Need(progress.Settlement.TryResolveExplorationSlot(run,out var fail),"Strict owner-bound A1 source resolver: "+fail);
            run.SetLifeProgress(progress.CaptureState(),progress.HalfMonthOffset,false);
        }
        static void RecoverExploration(RunState run,HalfMonthXpProgression progress,Scenario scenario,int slot)
        {
            if(run.ExplorationProgress.LastOutcome!=CombatOutcome.Faint)return;
            var before=Snap(run,progress.ResourceBudgetLimit);Need(ExplorationSlotSession.BeginRecovery(run,out var why),"Faint actual inn recovery: "+why);
            Need(ExplorationSlotSession.AdvanceRecoveryNotice(run,out why)&&ExplorationSlotSession.CompleteRecoveryDialogue(run,out why),"Faint actual recovery dialogue: "+why);
            AcknowledgeAffinity(run);Need(ExplorationSlotSession.FinishRecovery(run,out why),"Finish actual faint recovery: "+why);
            scenario.rows.Add(new Row{kind="exploration_recovery",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=slot,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
        }
        static void AcknowledgeAffinity(RunState run)
        {foreach(var receipt in run.TrustQuests.AffinityGains.Where(x=>x.ActualDelta>0&&!x.FeedbackAcknowledged).ToArray())Need(TrustQuestService.TryAcknowledgeAffinity(run,receipt.ReceiptId,out var why),"Actual affinity feedback ACK: "+why);}
        static void MemoryBoundary(RunState run,Scenario scenario,int slot,bool ability)
        {
            AcknowledgeAffinity(run);string before=JsonUtility.ToJson(run.PlayerState);var previous=run.MemoryCards.EquippedCardIds.ToArray();int count=run.MemoryCards.Entries.Count;
            Need(FullGameMemorySupply.GetNextNpcBeat(run,out var npc,out var why),"Memory entitlement view: "+why);
            if(npc!=null)
            {
                Need(FullGameMemorySupply.TryCompleteNpcBeat(run,npc.ClaimId,out var card,out why),"Actual individual NPC entitlement beat: "+why);
                Need(run.MemoryCards.Entries.Count==count+1&&card.SceneOccurrenceId=="NPC_MEMORY_BEAT:"+npc.ClaimId,"One NPC signature per actual short beat");
            }
            else if(ability)
            {
                bool added=FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,slot,out var beat,out var card,out why);
                Need(added||string.IsNullOrEmpty(why),"Ability meaningful actual receipt: "+why);
                Need(run.MemoryCards.Entries.Count==count+(added?1:0),"One card per result boundary");
            }
            Need(previous.SequenceEqual(run.MemoryCards.EquippedCardIds)&&before==JsonUtility.ToJson(run.PlayerState),"Capture must not autoequip or change growth/resources");
            Need(FullGameMemorySupply.ValidateState(run,out why),"Actual memory cause validation: "+why);
            // Declared manual menu-input policy, separate from acquisition. Other strategies retain zero equipped cards.
            if(scenario.preset=="2")foreach(var card in run.MemoryCards.Entries)
                if(run.MemoryCards.EquippedCardIds.Count(x=>!string.IsNullOrEmpty(x))<8&&!run.MemoryCards.IsEquipped(card.CardId))Need(run.MemoryCards.TryToggle(card.CardId),"Actual manual equipment action");
            Need(run.MemoryCards.EquippedCardIds.Count(x=>!string.IsNullOrEmpty(x))<=8,"Manual deck0..8 bound");
        }
        static void CompleteWorld(ref RunState run,ref HalfMonthXpProgression progress,Scenario s)
        {
            for(int occurrenceGuard=0;occurrenceGuard<6;occurrenceGuard++)
            {
                Need(WorldEventService.TryBeginDueAfterPlan(run,calendar,out bool began,out var why),"Actual scheduled World safe boundary: "+why);if(!began)return;
                var before=Snap(run,progress.ResourceBudgetLimit);int primary=run.JobEvidenceState.PrimarySelections.Count,style=run.StyleState.Observations.Count;
                string tendency=JsonUtility.ToJson(DemoLifeTendency.BuildSnapshot(run));bool resumed=false,done=false;
                for(int guard=0;guard<1500;guard++)
                {
                    var v=WorldEventService.GetView(run);Need(v!=null,"Actual World presentation view");
                    if(!resumed&&guard==2){RoundTrip(ref run,ref progress,s);resumed=true;continue;}
                    if(v.Phase==WorldEventPhase.Dialogue)Need(WorldEventService.Advance(run,v.OccurrenceId,v.LineIndex,out why),"Actual World dialogue: "+why);
                    else if(v.Phase==WorldEventPhase.CompetitionSelection)Need(v.Choices.Count>0&&WorldEventService.Choose(run,v.OccurrenceId,v.Choices[0].Id,out why),"Actual festival contest selection: "+why);
                    else if(v.Phase==WorldEventPhase.CompetitionPlayback)
                    {
                        var cv=WorldEventService.GetCompetitionView(run);Need(cv!=null,"Actual festival progress view");
                        Need(cv.Tick<cv.MaximumTick?WorldEventService.TickCompetition(run,v.OccurrenceId,cv.Tick,out why):WorldEventService.ResolveCompetition(run,v.OccurrenceId,out why),"Actual festival tick/resolve: "+why);
                    }
                    else if(v.Phase==WorldEventPhase.TeamSelection)
                    {
                        int picked=v.Choices.Count(x=>x.Selected);var choice=picked<2?v.Choices.FirstOrDefault(x=>x.Id.StartsWith("TEAM_PICK:",StringComparison.Ordinal)&&!x.Selected):v.Choices.FirstOrDefault(x=>x.Id=="TEAM_START");
                        Need(choice!=null&&WorldEventService.Choose(run,v.OccurrenceId,choice.Id,out why),"Actual team selection: "+why);
                    }
                    else if(v.Phase==WorldEventPhase.Battle)
                    {
                        Need(WorldEventService.GetBattle(run,out var combat,out why),"Actual World battle: "+why);
                        if(combat.IsFinished)Need(WorldEventService.CompleteBattle(run,v.OccurrenceId,out why),"Actual World battle finish: "+why);
                        else if(combat.AwaitingAdvance)Need(WorldEventService.AdvanceBattleTurn(run,v.OccurrenceId,out why),"Actual World turn advance: "+why);
                        else Need(WorldEventService.DecideBattle(run,v.OccurrenceId,combat.TurnIndex,combat.CurrentAction.Axis,-1,out why),"Actual World matching-axis/no-card policy: "+why);
                    }
                    else if(v.CanComplete)Need(WorldEventService.TryComplete(run,calendar,v.OccurrenceId,out why),"Actual World result commit: "+why);
                    else if(v.CanAcknowledge)
                    {
                        string once=JsonUtility.ToJson(run.PlayerState);int cards=run.MemoryCards.Entries.Count;
                        Need(WorldEventService.TryComplete(run,calendar,v.OccurrenceId,out why)&&once==JsonUtility.ToJson(run.PlayerState)&&cards==run.MemoryCards.Entries.Count,"Duplicate World complete is idempotent");
                        Need(WorldEventService.TryAcknowledge(run,v.OccurrenceId,out why),"Actual World result ACK: "+why);done=true;break;
                    }
                    else throw new InvalidOperationException("Unhandled actual World phase: "+v.Phase);
                }
                Need(done,"Actual World bounded completion");Need(primary==run.JobEvidenceState.PrimarySelections.Count&&style==run.StyleState.Observations.Count&&tendency==JsonUtility.ToJson(DemoLifeTendency.BuildSnapshot(run)),"World nondiagnostic no new choice tendency");
                var after=Snap(run,progress.ResourceBudgetLimit);Need(JsonUtility.ToJson(before)==JsonUtility.ToJson(after),"World no new XP/Gold/fatigue/affinity reward");
                s.rows.Add(new Row{kind="world",half=progress.HalfMonthOffset,year=progress.CurrentDate.Year,slot=-1,before=before,after=after});s.worldCount++;MemoryBoundary(run,s,-1,false);
            }
            throw new InvalidOperationException("Too many simultaneous World occurrences");
        }
        static int UnclaimedNpcMemories(RunState run)=>run.TrustQuests.PendingMemoryCardClaims.Count(c=>
            !run.MemoryCards.Entries.Any(m=>m.SceneOccurrenceId=="NPC_MEMORY_BEAT:"+c.ClaimId));
        static void DrainFinalVestedMemories(RunState run,HalfMonthXpProgression progress,Scenario s)
        {
            Need(progress.IsComplete&&s.modeledSlots==480&&!run.Birthdays.IsActive&&!run.EndingProgress.HasPayload,"Final memory drain only after paid calendar and birthday, before ending");
            s.finalVestedClaimsBefore=UnclaimedNpcMemories(run);string player=JsonUtility.ToJson(run.PlayerState);
            for(int guard=0;guard<13;guard++)
            {
                Need(FullGameMemorySupply.GetNextNpcBeat(run,out var beat,out var why),"Final vested view: "+why);if(beat==null)break;
                Need(!string.IsNullOrWhiteSpace(beat.Title)&&!string.IsNullOrWhiteSpace(beat.Body),"Final entitlement has a distinct authored scene");
                int count=run.MemoryCards.Entries.Count;var equipped=run.MemoryCards.EquippedCardIds.ToArray();var before=Snap(run,progress.ResourceBudgetLimit);
                Need(FullGameMemorySupply.TryCompleteNpcBeat(run,beat.ClaimId,out var memory,out why)&&run.MemoryCards.Entries.Count==count+1,"Final actual NPC memory receipt: "+why);
                Need(memory.SceneOccurrenceId=="NPC_MEMORY_BEAT:"+beat.ClaimId&&equipped.SequenceEqual(run.MemoryCards.EquippedCardIds)&&player==JsonUtility.ToJson(run.PlayerState),"Final memory rewrote source/numbers/equipment");
                s.finalVestedCaptured++;s.rows.Add(new Row{kind="final_vested_memory",activityId=memory.CardId,note=beat.ClaimId,amount=1,half=119,year=5,slot=-1,before=before,after=Snap(run,progress.ResourceBudgetLimit)});
            }
            s.finalVestedClaimsAfter=UnclaimedNpcMemories(run);s.beforeC19NoPendingVested=s.finalVestedClaimsAfter==0&&FullGameMemorySupply.GetNextNpcBeat(run)==null;
            Need(s.beforeC19NoPendingVested&&s.finalVestedClaimsBefore==s.finalVestedCaptured,"Every final vested claim received exactly once");
            Need(FullGameMemorySupply.ValidateState(run,out var reason),"Final memory sources: "+reason);
            var fence=Snap(run,progress.ResourceBudgetLimit);s.rows.Add(new Row{kind="before_c19",note="Birthday complete; actual vested claims drained; ending unstarted",amount=s.finalVestedClaimsAfter,half=119,year=5,slot=-1,before=fence,after=Snap(run,progress.ResourceBudgetLimit)});
        }
        static void CompleteEnding(ref RunState run,ref HalfMonthXpProgression progress,Scenario s)
        {
            Need(s.modeledSlots==480&&progress.HalfMonthOffset==119&&s.beforeC19NoPendingVested,"C19/C20 only after all480 slots and vested memory drain");
            string player=JsonUtility.ToJson(run.PlayerState),tendency=JsonUtility.ToJson(DemoLifeTendency.BuildSnapshot(run));int jobs=run.JobEvidenceState.PrimarySelections.Count,styles=run.StyleState.Observations.Count,receipts=run.CoreXpRewards.Receipts.Count;
            Need(EndingSequenceService.TryBeginC19(run,out var why),"Actual C19 begin: "+why);ExportNativeEndingCheckpoint(run,s,"c19-start.json");RoundTrip(ref run,ref progress,s);
            bool c19=false;
            for(int guard=0;guard<200;guard++)
            {
                var view=EndingSequenceService.GetView(run);Need(view!=null,"Actual C19 view");if(view.CanBeginC20){c19=true;break;}
                Need(view.IsChoice?EndingSequenceService.TryChooseReflection(run,view.NodeId,view.Choices[(s.seed+s.coreCompletedCount)%view.Choices.Length].id,out why):EndingSequenceService.TryAdvance(run,view.NodeId,out why),"Actual C19 non-scoring command: "+why);
                if(guard==2)RoundTrip(ref run,ref progress,s);
            }
            Need(c19&&run.EventStates.IsCompleted(EndingSequenceService.C19),"Actual C19 complete");
            Need(EndingSequenceService.TryBeginC20(run,out why),"Actual C20 begin/snapshot seal: "+why);ExportNativeEndingCheckpoint(run,s,"c20-start.json");string frozen=JsonUtility.ToJson(run.EndingProgress.Snapshot);
            Need(!EndingSequenceService.TryBeginC20(run,out _)&&frozen==JsonUtility.ToJson(run.EndingProgress.Snapshot),"Snapshot cannot be rebuilt");RoundTrip(ref run,ref progress,s);
            bool result=false;
            for(int guard=0;guard<300;guard++)
            {
                var view=EndingSequenceService.GetView(run);Need(view!=null,"Actual C20 view");if(view.IsResult){result=true;break;}
                Need(EndingSequenceService.TryAdvance(run,view.NodeId,out why),"Actual C20 authored payoff: "+why);if(guard==3)RoundTrip(ref run,ref progress,s);
                Need(frozen==JsonUtility.ToJson(run.EndingProgress.Snapshot),"C20 narration rewrote sealed result");
            }
            Need(result&&run.EventStates.IsCompleted(EndingSequenceService.C20),"Actual C20 result");RoundTrip(ref run,ref progress,s);
            Need(EndingSequenceService.TryAcknowledgeResult(run,out why)&&run.EndingProgress.ResultsAcknowledged,"Actual ending result ACK: "+why);
            Need(!EndingSequenceService.TryAcknowledgeResult(run,out _),"Duplicate result ACK rejected");RoundTrip(ref run,ref progress,s);
            Need(frozen==JsonUtility.ToJson(run.EndingProgress.Snapshot),"Final snapshot preserved across result ACK/restarts");
            Need(player==JsonUtility.ToJson(run.PlayerState)&&tendency==JsonUtility.ToJson(DemoLifeTendency.BuildSnapshot(run))&&jobs==run.JobEvidenceState.PrimarySelections.Count&&styles==run.StyleState.Observations.Count&&receipts==run.CoreXpRewards.Receipts.Count,"C19/C20 add zero diagnostic or XP/resource rewards");
            s.endingDigest=run.EndingProgress.Snapshot.SnapshotDigest;s.endingType=run.EndingProgress.Snapshot.TendencyType;s.endingMode=run.EndingProgress.Snapshot.ResultMode.ToString();
        }
        static void ExportNativeEndingCheckpoint(RunState run,Scenario scenario,string file)
        {
            if(scenario.id!="seed17-strategy0")return;
            Need(scenario.modeledSlots==480&&scenario.coreCompletedCount==18,"Native fixture must be an actual completed480-slot route");
            Need(RunStateJsonSerializer.TrySerialize(run,out var json,true),"Native ending fixture actual checkpoint");
            string folder=Review+"/ui-fixtures";Directory.CreateDirectory(folder);File.WriteAllText(folder+"/"+file,json);
        }
        static void CheckLegacyProfilePreservation()
        {
            var old=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
            Need(old.TryInitializeProgressionProfile(ProgressionProfiles.Legacy),"Fresh legacy policy seam");
            Need(RunStateJsonSerializer.TrySerialize(old,out var oldJson)&&RunStateJsonSerializer.TryDeserialize(oldJson,out var oldCopy)&&oldCopy.TryUpgradeLegacyVersion()&&oldCopy.ProgressionProfileId==ProgressionProfiles.Legacy.Id&&oldCopy.ProgressionDefinitionHash==ProgressionProfiles.Legacy.DefinitionHash&&oldCopy.PlayerState.Stats.All(x=>x.Value==10&&x.Xp==0),"Old legacy profile is not silently upgraded to current");
            foreach(string file in new[]{"legacy25-active-exploration.json","legacy25-completed-exploration.json"})
            {
                string path=Review+"/"+file;Need(File.Exists(path),"Genuine old-source export required: "+file);
                Need(RunStateJsonSerializer.TryDeserialize(File.ReadAllText(path),out var run),"Genuine25 export decode");
                string id=run.ProgressionProfileId,hash=run.ProgressionDefinitionHash,player=JsonUtility.ToJson(run.PlayerState);
                Need(run.TryUpgradeLegacyVersion()&&run.ProgressionProfileId==id&&run.ProgressionDefinitionHash==hash&&JsonUtility.ToJson(run.PlayerState)==player,"Genuine25 compatibility cannot reprice old growth");
                Need(RunStateJsonSerializer.TrySerialize(run,out var json)&&RunStateJsonSerializer.TryDeserialize(json,out var loaded)&&loaded.TryUpgradeLegacyVersion()&&id==loaded.ProgressionProfileId&&hash==loaded.ProgressionDefinitionHash&&player==JsonUtility.ToJson(loaded.PlayerState),"Legacy profile/checkpoint preserved after current restart");
            }
        }
    }
}
#endif
