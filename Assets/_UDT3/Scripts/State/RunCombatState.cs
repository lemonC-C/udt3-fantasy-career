using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.State
{
    public enum CombatFlowPhase { Battle, RetreatNotice, FaintNotice, RecoveryDialogue, AdvanceCalendar, EndingNarration, EndingThanks, Completed }
    [Serializable] public sealed class SavedCombatDecision
    {
        public int axis, cardIndex;
        public SavedCombatDecision(int a,int c) { axis=a;cardIndex=c; }
    }
    /// <summary>Resolved encounter plus replayable decisions. No random draws or live content on resume.</summary>
    [Serializable] public sealed class RunCombatState
    {
        [SerializeField] private int schemaVersion;
        [SerializeField] private string blueprintId, playerName, definitionJson;
        [SerializeField] private int sourceHalfMonth, recoveryPage;
        [SerializeField] private int combatGuideStep;
        public int CombatGuideStep => combatGuideStep;
        public bool TryAdvanceCombatGuide(int expected,Func<bool> persist=null) {
            if(phase!=CombatFlowPhase.Battle || expected!=combatGuideStep || combatGuideStep>=4)return false;
            combatGuideStep++;
            if(persist!=null && !persist()){combatGuideStep--;return false;}
            return true;
        }
        [SerializeField] private bool awaitingAdvance, outcomeShown, familiarityGranted;
        [SerializeField] private bool directDemoEnding;
        public bool DirectDemoEnding => directDemoEnding;
        public bool BeginDirectDemoEnding(){
            if(phase!=CombatFlowPhase.Battle || !TryReplay(out var s) || !s.IsFinished || s.CompletedTurnCount!=7)return false;
            directDemoEnding=true;phase=CombatFlowPhase.EndingNarration;return true;
        }
        [SerializeField] private CombatFlowPhase phase;
        [SerializeField] private List<SavedCombatDecision> decisions = new List<SavedCombatDecision>();
        public string BlueprintId => blueprintId;
        public string PlayerName => playerName;
        public int SourceHalfMonth => sourceHalfMonth;
        public int RecoveryPage => recoveryPage;
        public bool OutcomeShown => outcomeShown;
        public bool FamiliarityGranted => familiarityGranted;
        public CombatFlowPhase Phase => phase;
        public bool HasPayload => schemaVersion != 0 || !string.IsNullOrEmpty(definitionJson) || (decisions?.Count??0)>0;
        public static RunCombatState Create(CombatRunSnapshot input,int halfMonth)
        {
            if(input==null || halfMonth<0)throw new ArgumentException("Combat input required.");
            return new RunCombatState { schemaVersion=1,blueprintId=input.BlueprintId,playerName=input.PlayerName,
                definitionJson=JsonUtility.ToJson(input.Definition),sourceHalfMonth=halfMonth,phase=CombatFlowPhase.Battle };
        }
        public CombatEncounterDefinition Definition => CombatEncounterDefinition.FromJson(definitionJson);
        public bool TryReplay(out MemoryCombatSession session)
        {
            session=null;
            if(schemaVersion!=1 || string.IsNullOrWhiteSpace(blueprintId) || string.IsNullOrWhiteSpace(playerName) ||
                sourceHalfMonth<0 || recoveryPage<0 || combatGuideStep<0 || combatGuideStep>4 || decisions==null || decisions.Count>7 || !Enum.IsDefined(typeof(CombatFlowPhase),phase))return false;
            try {
                if(!MemoryCombatSession.TryCreate(Definition,out var created,out _) || !created.UsesAxisSelection)return false;
                for(int i=0;i<decisions.Count;i++) {
                    var d=decisions[i];if(d==null)return false;
                    if(i>0 && !created.TryAdvanceTurn(out _))return false;
                    if(!created.TryDecide(i,(CombatAxis)d.axis,d.cardIndex,out _,out _))return false;
                }
                if(created.AwaitingAdvance && !awaitingAdvance && !created.TryAdvanceTurn(out _))return false;
                if(created.AwaitingAdvance!=awaitingAdvance || (outcomeShown&&!created.IsFinished) ||
                    (phase!=CombatFlowPhase.Battle && !created.IsFinished))return false;
                if(phase==CombatFlowPhase.RetreatNotice && created.Outcome!=CombatOutcome.Retreat)return false;
                if((phase==CombatFlowPhase.FaintNotice || phase==CombatFlowPhase.RecoveryDialogue || familiarityGranted) && created.Outcome!=CombatOutcome.Faint)return false;
                if(directDemoEnding && (phase<CombatFlowPhase.EndingNarration || created.CompletedTurnCount!=7))return false;
                session=created;return true;
            } catch(ArgumentException){return false;} catch(OverflowException){return false;}
        }
        public bool ValidateAt(int currentHalfMonth)
        {
            if(!TryReplay(out _))return false;
            bool advanced=phase>=CombatFlowPhase.EndingNarration && !directDemoEnding;
            // A completed ordinary introduction is an immutable receipt, not a lock
            // on every later half-month. Active and demo-ending checkpoints remain exact.
            if(phase==CombatFlowPhase.Completed && !directDemoEnding)return currentHalfMonth>=sourceHalfMonth+1;
            return currentHalfMonth==sourceHalfMonth+(advanced?1:0);
        }
        public void Capture(MemoryCombatSession session,bool shown)
        {
            if(phase!=CombatFlowPhase.Battle || session==null)throw new InvalidOperationException("Combat capture outside battle.");
            var copy=new List<SavedCombatDecision>();
            foreach(var r in session.Receipts)copy.Add(new SavedCombatDecision((int)r.PlayerAxis,r.CardIndex));
            decisions=copy;awaitingAdvance=session.AwaitingAdvance;outcomeShown=shown;
            if(!TryReplay(out _))throw new InvalidOperationException("Combat checkpoint cannot replay.");
        }
        public bool BeginAftermath()
        {
            if(phase!=CombatFlowPhase.Battle || !TryReplay(out var s) || !s.IsFinished)return false;
            phase=s.Outcome==CombatOutcome.Faint?CombatFlowPhase.FaintNotice:s.Outcome==CombatOutcome.Retreat?CombatFlowPhase.RetreatNotice:CombatFlowPhase.AdvanceCalendar;
            return true;
        }
        public bool DismissNotice()
        {
            if(phase==CombatFlowPhase.RetreatNotice)phase=CombatFlowPhase.AdvanceCalendar;
            else if(phase==CombatFlowPhase.FaintNotice)phase=CombatFlowPhase.RecoveryDialogue;
            else return false;return true;
        }
        public bool AdvanceRecoveryPage(int count)
        {
            if(phase!=CombatFlowPhase.RecoveryDialogue || recoveryPage>=count)return false;
            recoveryPage++;return true;
        }
        public bool CompleteRecovery(NPCRelationState relation,int pageCount)
        {
            if(phase!=CombatFlowPhase.RecoveryDialogue || recoveryPage!=pageCount || pageCount<=0 || relation==null)return false;
            if(!familiarityGranted) { if(!relation.TryRecordUnscheduledInteraction())return false; familiarityGranted=true; }
            phase=CombatFlowPhase.AdvanceCalendar;return true;
        }
        public bool CompleteRecovery(RunState run, int pageCount, string recoveryNpcId)
        {
            if (run == null || !ReferenceEquals(run.CombatProgress, this) || phase != CombatFlowPhase.RecoveryDialogue ||
                recoveryPage != pageCount || pageCount <= 0 || string.IsNullOrWhiteSpace(recoveryNpcId)) return false;
            if (!familiarityGranted)
            {
                string source = "COMBAT_RECOVERY:" + blueprintId + ":" + sourceHalfMonth;
                if (!TrustQuestService.TryRecordUnscheduledAffinity(run, recoveryNpcId, 1, source, out _, out _)) return false;
                familiarityGranted = true;
            }
            phase = CombatFlowPhase.AdvanceCalendar; return true;
        }
        public bool MarkCalendarAdvanced(int offset, bool showDemoEnding=true)
        {
            if(phase!=CombatFlowPhase.AdvanceCalendar || offset!=sourceHalfMonth+1)return false;
            phase=showDemoEnding?CombatFlowPhase.EndingNarration:CombatFlowPhase.Completed;return true;
        }
        public bool AdvanceEnding()
        {
            if(phase==CombatFlowPhase.EndingNarration)phase=CombatFlowPhase.EndingThanks;
            else if(phase==CombatFlowPhase.EndingThanks)phase=CombatFlowPhase.Completed;
            else return false;return true;
        }
    }
}
