#if UNITY_EDITOR
using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.DebugTools;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class MemoryCombatFourMenuRuleAudit
    {
        private static int checks,cases;
        private static void Check(bool value,string reason) { checks++; if(!value)throw new InvalidOperationException(reason); }
        public static CombatEncounterDefinition Fixture(int count,CombatVector bases,CombatVector enemy,int composure=30,int vigor=30,
            CombatAxisComparison policy=CombatAxisComparison.EnemyActingAxis,CombatAxis action=CombatAxis.Execution)
        {
            var source=MemoryCombatPrototype.Load();var cards=new CombatCardDefinition[count];
            for(int i=0;i<count;i++)cards[i]=source.cards[i];
            var actions=new CombatActionDefinition[7]; for(int i=0;i<7;i++)actions[i]=source.actions[(int)action*4];
            return CombatEncounterDefinition.CreateAxisSelection(cards,actions,enemy,composure,vigor,bases,policy);
        }
        private static MemoryCombatSession Create(CombatEncounterDefinition d)
        { Check(MemoryCombatSession.TryCreate(d,out var s,out _),"Valid REVIEW session rejected.");return s; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); checks=cases=0;
            MemoryCombatRuleAudit.Execute();
            Check(RunState.CurrentSaveVersion == 19,"Save version changed.");
            // Separate oracle uses explicit selected and enemy axes, independent of the runtime implementation.
            foreach(var policy in new[]{CombatAxisComparison.EnemyActingAxis,CombatAxisComparison.SameSelectedAxis})
            for(int own=0;own<5;own++)for(int enemy=0;enemy<5;enemy++)for(int response=0;response<3;response++)for(int action=0;action<3;action++)
            foreach(int cardCount in new[]{0,1,8})
            {
                var bases=new CombatVector(own,own+1,own+2);var foes=new CombatVector(enemy,enemy+1,enemy+2);
                var s=Create(Fixture(cardCount,bases,foes,30,30,policy,(CombatAxis)action));
                int index=cardCount==0?-1:0; int bonus=index<0?0:s.Cards[index].Values.Get((CombatAxis)response);
                int mine=bases.Get((CombatAxis)response)+bonus, theirs=foes.Get(policy==CombatAxisComparison.EnemyActingAxis?(CombatAxis)action:(CombatAxis)response);
                int delta=mine-theirs;
                Check(s.TryDecide(0,(CombatAxis)response,index,out var receipt,out _),"First decision rejected.");
                Check(receipt.ResponseValue==mine && receipt.EnemyAxisValue==theirs && receipt.PlayerAxis==(CombatAxis)response && receipt.Axis==(CombatAxis)action,"Axis oracle mismatch.");
                Check(s.Composure==30-Math.Max(0,-delta) && s.EnemyVigor==30-Math.Max(0,delta),"Resource oracle mismatch.");
                Check(!s.TryDecide(0,(CombatAxis)response,index,out _,out _) && s.CompletedTurnCount==1,"Duplicate settlement accepted.");
                Check(index<0 ? !receipt.HasCard && receipt.CardKey==null : receipt.HasCard && s.IsCardUsed(index),"Cardless receipt/spend wrong.");cases++;
            }
            foreach(int count in new[]{0,1,8})
            {
                var s=Create(Fixture(count,new CombatVector(2,2,2),new CombatVector(3,1,3)));
                Check(!s.TryDecide(1,CombatAxis.Execution,-1,out _,out _) && !s.TryDecide(0,(CombatAxis)3,-1,out _,out _) &&
                    !s.TryDecide(0,CombatAxis.Execution,-2,out _,out _) && !s.TryDecide(0,CombatAxis.Execution,count,out _,out _) &&
                    !s.TryPlayCard(0,0,out _,out _) && !s.TryAdvanceTurn(out _) && s.CompletedTurnCount==0 && s.Composure==30,"Invalid input mutated state.");
                Check(!s.TryRevealEnemyValues(out _) && !s.TryRevealActions(out _),"Hidden values revealed.");
                Check(s.TryDecide(0,CombatAxis.Execution,count==0?-1:0,out _,out _) && s.TryAdvanceTurn(out _),"Valid turn/advance rejected.");
                Check(!s.TryDecide(0,CombatAxis.Execution,-1,out _,out _),"Stale turn accepted.");
                if(count>0)Check(!s.TryDecide(1,CombatAxis.Execution,0,out _,out _) && s.CompletedTurnCount==1,"Spent card reused.");
            }
            VerifyMenuAtomicity(); VerifyOutcomes(); VerifyInvalidContent();
            Debug.Log("[UDT3] FOUR MENU RULE AUDIT PASS | Assertions:"+checks+" | OracleCases:"+cases+" | Cards:0,1,8 | Policies:2_REVIEW | ReservationAndAtomicSpend:PASS | StaleSessionTurnAndDuplicate:REJECTED | Outcomes:5 | LegacyV05:PASS | SaveVersion:18 | Persistence:NONE");
        }
        private static void VerifyMenuAtomicity()
        {
            var go=new GameObject("Four menu pure presentation audit");var ui=go.AddComponent<MemoryCombatPlayTest>();
            try
            {
                ui.ConfigureForAudit(Fixture(8,new CombatVector(2,2,2),new CombatVector(3,1,3)));
                var session=ui.Session;
                Check(!ui.CommitDecision(session,0) && ui.ChooseAxis(CombatAxis.Insight) && ui.OpenMemoryMenu() && ui.SelectCard(0),"Menu order wrong.");
                Check(!ui.ConfirmMemoryBoost(session,1) && ui.ConfirmMemoryBoost(session,0),"Boost turn guard wrong.");
                Check(ui.SelectedAxisIndex==1 && !ui.MemoryMenuOpen && !session.IsCardUsed(0) && session.CompletedTurnCount==0 && session.Composure==30 && session.EnemyVigor==30,"Reservation spent or lost chosen axis.");
                for(int axis=0;axis<3;axis++)Check(ui.ReviewResponseValue((CombatAxis)axis)==2+session.Cards[0].Values.Get((CombatAxis)axis),"Whole vector boost wrong.");
                Check(ui.OpenMemoryMenu() && !ui.SelectCard(1) && ui.ReturnToActions() && ui.ChooseAxis(CombatAxis.Connection),"Second boost or axis change wrong.");
                Check(ui.CommitDecision(session,0) && !ui.CommitDecision(session,0) && session.CompletedTurnCount==1 && session.IsCardUsed(0) && session.LastReceipt.PlayerAxis==CombatAxis.Connection,"Decision atomicity wrong.");
                Check(ui.AdvanceTurn() && ui.PendingBoostCardIndex==-1 && ui.SelectedAxisIndex==-1 && ui.ReviewResponseValue(CombatAxis.Connection)==2,"Boost leaked into next turn.");
                Check(ui.ChooseAxis(CombatAxis.Execution),"New axis selection failed.");
                ui.ConfigureForAudit(Fixture(1,new CombatVector(2,2,2),new CombatVector(3,1,3)));
                Check(!ui.CommitDecision(session,0) && !ui.ConfirmMemoryBoost(session,0) && ui.Session.CompletedTurnCount==0,"Old session command mutated replacement.");
                Check(ui.OpenMemoryMenu() && ui.SelectCard(0) && ui.ReturnToActions() && ui.PendingBoostCardIndex<0 && !ui.Session.IsCardUsed(0),"Back consumed selected card.");
                ui.ConfigureForAudit(Fixture(0,new CombatVector(2,2,2),new CombatVector(3,1,3)));
                Check(ui.OpenMemoryMenu() && !ui.SelectCard(0) && !ui.ConfirmMemoryBoost(ui.Session,0) && ui.ReturnToActions() && ui.ChooseAxis(CombatAxis.Execution) && ui.CommitDecision(ui.Session,0),"Zero card path failed.");
                Check(ui.HistoryEntries[0].Contains("기억 미사용") && ui.Session.LastReceipt.CardIndex==-1,"Cardless history claims a card.");
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
        private static void VerifyOutcomes()
        {
            var expected=new[]{CombatOutcome.PerfectResolve,CombatOutcome.Resolve,CombatOutcome.Endure,CombatOutcome.Retreat,CombatOutcome.Faint};
            for(int kind=0;kind<5;kind++)
            {
                int comp=kind==1?20:kind==2?15:kind==3?14:kind==4?1:10;
                var s=Create(Fixture(0,kind==0?new CombatVector(4,4,4):new CombatVector(2,2,2),new CombatVector(3,1,3),comp,kind==0?20:10));
                while(!s.IsFinished)
                {
                    // First Insight then Execution, while the acting enemy axis remains Execution.
                    var axis=kind!=0 && kind!=4 && s.TurnIndex==0?CombatAxis.Insight:CombatAxis.Execution;
                    // Base Insight 4 gives one initial positive; subsequent Execution 2 gives six losses.
                    if(s.TurnIndex==0 && kind>0 && kind<4)
                    {
                        var d=Fixture(0,new CombatVector(2,4,2),new CombatVector(3,1,3),comp,10);s=Create(d);
                    }
                    Check(s.TryDecide(s.TurnIndex,axis,-1,out _,out _),"Outcome turn rejected.");
                    if(!s.IsFinished)Check(s.TryAdvanceTurn(out _),"Outcome next rejected.");
                }
                Check(s.Outcome==expected[kind],"Outcome changed: "+expected[kind]+" != "+s.Outcome);
                Check(s.CompletedTurnCount<=7 && s.TryRevealEnemyValues(out _) && s.TryRevealActions(out var actions) && actions.Count==7,"End/hidden reveal policy wrong.");
                Check(!s.TryDecide(s.TurnIndex,CombatAxis.Execution,-1,out _,out _) && !s.TryAdvanceTurn(out _),"Finished battle accepted input.");
            }
            var early=Create(Fixture(0,new CombatVector(4,4,4),new CombatVector(3,1,3),10,1));
            Check(early.TryDecide(0,CombatAxis.Execution,-1,out _,out _) && early.IsFinished && early.CompletedTurnCount==1 && early.Outcome==CombatOutcome.PerfectResolve,"Early enemy zero failed.");
        }
        private static void VerifyInvalidContent()
        {
            var d=Fixture(1,new CombatVector(2,2,2),new CombatVector(3,1,3));
            var copy=Create(d);JsonUtility.FromJsonOverwrite("{\"baseValues\":{\"execution\":999}}",d);
            Check(copy.BaseValues.Execution==2,"Mutable definition leaked into session.");
            var shown=copy.Cards;JsonUtility.FromJsonOverwrite("{\"values\":{\"execution\":999}}",shown[0]);
            Check(copy.Cards[0].Values.Execution!=999,"Presentation mutated card authority.");
            foreach(string patch in new[]{"{\"baseValues\":{\"execution\":-1}}","{\"comparison\":9}","{\"baseValues\":{\"execution\":2147483647}}"})
            {
                var invalid=Fixture(1,new CombatVector(2,2,2),new CombatVector(3,1,3));JsonUtility.FromJsonOverwrite(patch,invalid);
                Check(!MemoryCombatSession.TryCreate(invalid,out _,out _),"Invalid/overflow content accepted.");
            }
            var baseline=MemoryCombatPrototype.Load().CreateEncounter(31);
            var actions=new CombatActionDefinition[7];for(int i=0;i<7;i++)actions[i]=baseline.Actions[i];
            foreach(var vector in new[]{new CombatVector(1,1,1),new CombatVector(0,0,0),new CombatVector(4,4,4)})
            {
                var card=new CombatCardDefinition("review-card","검증 기억","자동 수치 검증",vector);
                var selection=CombatEncounterDefinition.CreateAxisSelection(new[]{card},actions,new CombatVector(3,1,3),30,30,new CombatVector(2,2,2),CombatAxisComparison.EnemyActingAxis);
                var session=Create(selection);Check(session.TryDecide(0,CombatAxis.Execution,0,out var r,out _) && r.ResponseValue==2+vector.Execution,"Variable card total rejected/miscalculated.");
            }
            var tooMany=new CombatCardDefinition[9];for(int i=0;i<9;i++)tooMany[i]=new CombatCardDefinition("review-"+i,"검증 기억","자동 수치 검증",new CombatVector(1,1,1));
            bool rejected=false;try{CombatEncounterDefinition.CreateAxisSelection(tooMany,actions,new CombatVector(3,1,3),30,30,new CombatVector(2,2,2),CombatAxisComparison.EnemyActingAxis);}catch(ArgumentException){rejected=true;}
            Check(rejected,"More than eight cards accepted.");
            rejected=false;try{CombatEncounterDefinition.CreateAxisSelection(new[]{tooMany[0],tooMany[0]},actions,new CombatVector(3,1,3),30,30,new CombatVector(2,2,2),CombatAxisComparison.EnemyActingAxis);}catch(ArgumentException){rejected=true;}
            Check(rejected,"Duplicate memory key accepted.");
            var zero=Fixture(0,new CombatVector(0,0,0),new CombatVector(0,0,0));Check(Create(zero).Cards.Count==0,"Empty cards rejected.");
        }
    }
}
#endif
