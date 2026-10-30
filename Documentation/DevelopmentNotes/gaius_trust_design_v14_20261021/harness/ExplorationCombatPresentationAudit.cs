#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    /// <summary>Explicit API fixtures for the real presentation/service boundary. No rendered play claim.</summary>
    public static class ExplorationCombatPresentationAudit
    {
        private static int assertions;
        private static string directory;
        private static readonly List<string> cases = new List<string>();
        private const string CardId = "CARD_PROLOGUE_RETURN_DAY";
        [Serializable] private sealed class Report
        {
            public string status, fixtureScope;
            public int assertions, saveVersion;
            public string[] cases;
            public bool userSaveAccess, originalEditorUsed, renderedPlaythrough;
        }

        public static void Execute()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            if (!Application.isBatchMode || Application.isPlaying || Application.companyName != "UDT3_AutomatedAudit" ||
                string.Equals(Path.GetFullPath(project).TrimEnd('\\','/'),
                    Path.GetFullPath("D:/unity/project/UDT3/UDT3").TrimEnd('\\','/'), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("An owned isolated batch Editor project is required.");
            directory = Path.Combine(project, "ExplorationCombatAdapterEvidence");
            Directory.CreateDirectory(directory); assertions = 0; cases.Clear();
            try
            {
                Case("boost_reservation_toggle_actual_decision_and_replay", ReservationAndDecision);
                Case("seven_turn_outcome_completes_exploration_once_without_demo", SevenTurns);
                Case("failed_checkpoint_blocks_input_and_replays_once_after_retry", FailedCheckpoint);
                Case("external_owner_pause_blocks_commands_without_losing_reservation", OwnerPause);
                WriteReport("PASS");
                Debug.Log("[UDT3] EXPLORATION PRESENTATION ADAPTER PASS | Cases:" + cases.Count +
                    " | Assertions:" + assertions + " | RenderedPlaythrough:NOT_RUN | UserSaveAccess:NONE");
            }
            catch (Exception error)
            {
                WriteReport("FAIL"); Debug.LogError("[UDT3] EXPLORATION PRESENTATION ADAPTER FAIL | " + error); throw;
            }
        }

        private static void WriteReport(string status) => File.WriteAllText(Path.Combine(directory,"adapter-audit.json"),
            JsonUtility.ToJson(new Report { status=status, assertions=assertions, saveVersion=RunState.CurrentSaveVersion,
                cases=cases.ToArray(), userSaveAccess=false, originalEditorUsed=false, renderedPlaythrough=false,
                fixtureScope="Explicit new RunState, 120G, ordinary initial stats, equipped approved Return Day card, confirmed W1 slot; early encounter selected by actual seeded movement. Real service ledger and isolated disk checkpoints, GameObject battle presentation commands. No OnGUI rendering, pointer input, natural upbringing, or user save." }, true));
        private static void Case(string name, Action test) { test(); cases.Add(name); Debug.Log("[UDT3] ADAPTER CASE PASS | " + name); }
        private static void Check(bool okay, string reason) { assertions++; if(!okay)throw new InvalidOperationException(reason); }
        private static void Field(object target,string name,object value) =>
            target.GetType().GetField(name, BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        private static string Json(RunState run)
        { Check(RunStateJsonSerializer.TrySerialize(run,out string json),"Actual fixture envelope failed validation."); return json; }

        private static RunState NewExploration(int seed)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
            Field(run,"runSeed",seed); Field(run.PlayerState,"gold",120);
            var content=MemoryCardLibrary.Find(CardId);
            Check(content!=null && run.MemoryCards.TryCapture(content,"ROUTE_PROLOGUE_RETURN_DAY_COMPLETE",
                "adapter-fixture:prologue:"+seed,"adapter-fixture:completion:"+seed,out _) == MemoryCaptureResult.Captured,
                "Approved memory acquisition fixture failed.");
            Check(run.MemoryCards.TryToggle(CardId),"Approved card equip fixture failed.");
            var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(catalog!=null && resources!=null,"Actual life catalog missing.");
            var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>catalog.FindCard(id).CreateGrowthInput(),StatXpOverflowPolicy.RequireDecision,
                resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
            for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,slot==0?ExplorationSlotSession.ActivityId:"ACT_REST_HOME",out _),"Fixture plan slot failed.");
            Check(life.TryConfirmPlan(out _),"Fixture plan confirmation failed.");
            run.SetLifeProgress(life.CaptureState(),0,false);
            Check(ExplorationSlotSession.Begin(run,0,96,out _),"Actual W1 Begin failed.");
            return run;
        }

        private static RunState NewEncounter()
        {
            for(int seed=1;seed<=1000;seed++)
            {
                var run=NewExploration(seed);
                for(int tile=0;tile<20 && !run.ExplorationProgress.EncounterPending;tile++)
                    Check(ExplorationSlotSession.Advance(run,out _),"Actual seeded movement failed.");
                if(!run.ExplorationProgress.EncounterPending)continue;
                Check(ExplorationSlotSession.BeginCombat(run,out var session,out _),"Actual encounter BeginCombat failed.");
                Check(session!=null && session.InitialComposure>=8 && session.Cards.Count==1 && run.CombatProgress==null,
                    "Early ordinary-stat battle fixture was not isolated from demo combat.");
                Json(run); return run;
            }
            throw new InvalidOperationException("No early real encounter in 1000 fixture seeds.");
        }

        private sealed class Bridge : IDisposable
        {
            public readonly RunState Run;
            public readonly MemoryCombatPlayTest View;
            private readonly GameObject root;
            private readonly string disk;
            public bool Ready=true, FailCheckpoint;
            public int Decisions, Advances, Completions, Checkpoints;
            public Bridge(string name)
            {
                Run=NewEncounter(); disk=Path.Combine(directory,name+".json");
                root=new GameObject("Owned fixture · exploration adapter · "+name); root.SetActive(false);
                View=root.AddComponent<MemoryCombatPlayTest>();
                Check(ExplorationSlotSession.RestoreCombat(Run,out var session,out _),"Initial service replay failed.");
                var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                string definition=(string)typeof(ExplorationProgressState).GetField("definitionJson",BindingFlags.Instance|BindingFlags.NonPublic)
                    .GetValue(Run.ExplorationProgress);
                View.ConfigureForExploration(CombatEncounterDefinition.FromJson(definition),session,
                    "Adapter fixture",fonts,null,()=>Ready && Run.ExplorationProgress.InCombat,
                    Restore,Decide,Advance,Complete);
                root.SetActive(true); View.StepCombatMotion(5);
                Check(!View.IsCombatAnimating && !View.AutoEndDemoAfterSeven && !View.IsCombatGuideActive,
                    "Exploration entered a demo guide, demo exit or unfinished entrance.");
            }
            public MemoryCombatSession Restore()
            { Check(ExplorationSlotSession.RestoreCombat(Run,out var session,out _),"Service replay failed."); return session; }
            public bool Persist()
            {
                Checkpoints++;
                if(FailCheckpoint){Ready=false;return false;}
                Check(RunStateFileStore.TrySave(Run,disk,out _) && RunStateFileStore.TryLoad(disk,out var saved,out _) &&
                    Json(saved)==Json(Run),"Isolated actual disk replay differs."); return true;
            }
            private bool Decide(int turn,CombatAxis axis,int card)
            {
                if(!Ready || !Run.ExplorationProgress.InCombat)return false;
                if(!ExplorationSlotSession.DecideCombat(Run,turn,axis,card,out _,out _))return false;
                Decisions++; return Persist();
            }
            private bool Advance(int turn)
            {
                if(!Ready || !Run.ExplorationProgress.InCombat || Restore().TurnIndex!=turn)return false;
                if(!ExplorationSlotSession.AdvanceCombatTurn(Run,out _))return false;
                Advances++; return Persist();
            }
            private void Complete()
            {
                if(!Ready || !Run.ExplorationProgress.InCombat || !View.ShowingOutcome)return;
                Check(ExplorationSlotSession.CompleteCombat(Run,out _),"Actual exploration CompleteCombat failed.");
                Completions++; Persist();
            }
            public void CompleteFromOutcomeCallback()
            { ((Action)typeof(MemoryCombatPlayTest).GetField("runCompleted",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(View))(); }
            public void Dispose(){UnityEngine.Object.DestroyImmediate(root);}
        }

        private static void Reserve(Bridge bridge)
        {
            var view=bridge.View; string before=Json(bridge.Run);
            Check(view.OpenMemoryMenu() && view.SelectCard(0) && view.SelectedCardIndex==0,"Actual memory menu selection failed.");
            Check(view.SelectCard(0) && view.SelectedCardIndex==-1,"Card second click did not deselect.");
            Check(view.SelectCard(0) && view.ConfirmMemoryBoost(view.Session,view.Session.TurnIndex),"Actual boost reservation failed.");
            Check(view.PendingBoostCardIndex==0 && !view.Session.IsCardUsed(0) && before==Json(bridge.Run),
                "Boost reservation consumed a card or mutated the exploration ledger.");
            view.StepCombatMotion(3);
            Check(!view.IsCombatAnimating && view.PendingBoostCardIndex==0,"Boost animation lost reservation.");
            Check(view.SynchronizeExplorationPresentation() && view.PendingBoostCardIndex==0,"Normal replay sync cleared an uncommitted boost.");
        }

        private static void ReservationAndDecision()
        {
            using(var bridge=new Bridge("boost-and-decision"))
            {
                Reserve(bridge); var view=bridge.View; var stale=view.Session;
                Check(view.ChooseAxis(view.Session.CurrentAction.Axis) && view.CommitDecision(view.Session,0),"Actual presentation decision failed.");
                var authoritative=bridge.Restore();
                Check(bridge.Decisions==1 && authoritative.Receipts.Count==1 && authoritative.IsCardUsed(0) &&
                    view.Session.Receipts.Count==1 && view.Session.IsCardUsed(0),"Decision/card ledger was not captured exactly once.");
                Check(!view.CommitDecision(stale,0) && bridge.Decisions==1,"Stale presentation session repeated a decision.");
                view.StepCombatMotion(4);
                Check(bridge.Advances==1 && view.Session.TurnIndex==1 && !view.Session.AwaitingAdvance &&
                    bridge.Restore().TurnIndex==1,"Automatic next turn did not persist through the service.");
                Check(view.OpenMemoryMenu() && !view.SelectCard(0),"Consumed card could be selected again.");
                Check(bridge.Run.MemoryCards.IsEquipped(CardId) && bridge.Run.MemoryCards.Find(CardId)!=null,
                    "Battle usage removed the permanent memory card.");
            }
        }

        private static void SevenTurns()
        {
            using(var bridge=new Bridge("seven-turns"))
            {
                Reserve(bridge); var view=bridge.View; double raw=bridge.Run.ExplorationProgress.CurrentMargin;
                for(int turn=0;turn<7;turn++)
                {
                    Check(view.Session.TurnIndex==turn && view.ChooseAxis(view.Session.CurrentAction.Axis) &&
                        view.CommitDecision(view.Session,turn),"Actual matching-axis presentation decision failed on turn "+turn);
                    view.StepCombatMotion(4);
                    Check(bridge.Restore().Receipts.Count==turn+1,"Service replay lost a committed turn.");
                }
                Check(view.ShowingOutcome && view.Session.IsFinished && view.Session.CompletedTurnCount==7 &&
                    bridge.Decisions==7 && bridge.Advances==6 && bridge.Run.ExplorationProgress.InCombat &&
                    bridge.Run.CombatProgress==null && !view.AutoEndDemoAfterSeven,"Seven-turn result leaked into demo termination or completed twice.");
                int loss=view.Session.InitialComposure-view.Session.Composure;
                int loot=bridge.Run.ExplorationProgress.CollectedGrassTotal;
                bridge.CompleteFromOutcomeCallback(); bridge.CompleteFromOutcomeCallback();
                Check(bridge.Completions==1 && !bridge.Run.ExplorationProgress.InCombat &&
                    bridge.Run.ExplorationProgress.CollectedGrassTotal==loot &&
                    Math.Abs(bridge.Run.ExplorationProgress.CurrentMargin-Math.Max(0,raw-loss))<1e-9 &&
                    bridge.Run.CombatProgress==null,"Outcome callback repeated completion, destroyed loot or reset field composure.");
                Check(bridge.Run.ExplorationProgress.IsFinished && bridge.Run.ExplorationProgress.LastOutcome==CombatOutcome.Retreat,
                    "Ordinary seven-turn retreat did not follow the existing exploration boundary.");
            }
        }

        private static void FailedCheckpoint()
        {
            using(var bridge=new Bridge("failed-write-retry"))
            {
                Reserve(bridge); var view=bridge.View; bridge.FailCheckpoint=true;
                Check(view.ChooseAxis(view.Session.CurrentAction.Axis) && !view.CommitDecision(view.Session,0),"Failed checkpoint reported success.");
                Check(!bridge.Ready && view.IsCombatInputBlocked && bridge.Decisions==1 && bridge.Restore().Receipts.Count==1 &&
                    view.Session.Receipts.Count==0,"Failed disk write did not expose the in-memory/display split.");
                Check(!view.ChooseAxis(CombatAxis.Execution) && !view.CommitDecision(view.Session,0) && bridge.Decisions==1,
                    "Input during checkpoint failure duplicated the committed turn.");
                bridge.FailCheckpoint=false; Check(bridge.Persist(),"Owned checkpoint retry failed."); bridge.Ready=true;
                Check(view.SynchronizeExplorationPresentation() && view.Session.Receipts.Count==1 && view.Session.IsCardUsed(0) &&
                    view.PendingBoostCardIndex==-1,"Successful retry did not replay the consumed card and decision.");
                view.StepCombatMotion(4);
                Check(bridge.Decisions==1 && bridge.Advances==1 && bridge.Restore().TurnIndex==1,
                    "Retry repeated a card/decision or skipped next-turn persistence.");
            }
        }

        private static void OwnerPause()
        {
            using(var bridge=new Bridge("owner-pause"))
            {
                Reserve(bridge); var view=bridge.View; string before=Json(bridge.Run);
                bridge.Ready=false;
                Check(view.IsCombatInputBlocked && !view.ChooseAxis(CombatAxis.Execution) &&
                    !view.CommitDecision(view.Session,0) && before==Json(bridge.Run),"Inactive owner allowed a combat command.");
                bridge.Ready=true;
                Check(view.SynchronizeExplorationPresentation() && view.PendingBoostCardIndex==0 &&
                    !view.Session.IsCardUsed(0) && bridge.Decisions==0,"Resuming the same owner consumed or lost the reserved memory.");
            }
        }
    }
}
#endif
