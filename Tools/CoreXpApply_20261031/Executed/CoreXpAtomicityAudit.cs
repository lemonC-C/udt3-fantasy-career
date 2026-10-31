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
    // Installed/called by the root audit only. No standalone entry, disk save or Owner fixture.
    public static class CoreXpAtomicityAudit
    {
        private const string Review="D:/unity/project/UDT3/Review/core_xp_apply_20261031";
        private const string Training="ACT_TRAIN_SELF_STAMINA_BASIC";
        private static ActivityPlanCatalog catalog;
        private static LifeResourceDefinition resources;
        private static LifeCalendar calendar;
        private static CoreEventDefinition definition;
        private static CoreXpRewardRoute route;
        private static Report report;

        [Serializable] private sealed class Report
        {
            public string status="RUNNING",failure;
            public string scope="Three disposable memory-only fixtures, Current profile, synthetic initial stat40, real catalog four-slot settlement and actual owned C02 A/J/BASIC runner APIs through the final pre-COMPLETE narration. The public cursor/node-operation APIs explicitly stage COMPLETE entry before its commit, because the completion memory tag is a COMPLETE-node operation. After rollback the predecessor cursor is explicitly restored and the actual runner Advance executes the complete transaction. This proves same Player/StatEntry ownership, stale-quote rejection and refusal to undo a committed reward; it is not a natural continuous playthrough, UI test or filesystem save-failure test.";
            public int checks, completedLifeSlots, appliedXp, rolledBackReceipts, finalReceipts;
            public bool sourcePreparedWithoutMutation, appliedBeforeCompletionMarker, preparedApplyExactlyOnce;
            public bool rollbackSamePlayer, rollbackSameNineStatEntries, rollbackRestoredExactPlayer;
            public bool rollbackRemovedOnlyReceipt, rollbackRetainedFrozenEntry, rollbackRetainedTemporaryMemory;
            public bool rollbackDuplicateUnchanged, resumedActualCompleteOneAward, completedDuplicateUnchanged;
            public bool resourcesUnchanged, finalLedgerValid, finalSerialized;
            public bool staleGrantUsedActualApi, staleQuoteRejected, staleRejectPreservedExactPlayer;
            public bool staleRejectPreservedNineStatEntries, staleRejectAddedNoReceipt, unappliedRollbackPreservedInterveningXp;
            public string staleRejectReason;
            public bool completedQuoteRollbackRejected, completedQuoteRollbackExactUnchanged, completedQuoteSameReferences;
            public string completedQuoteRollbackReason;
            public bool ownerSaveAccess, productionChanged, fileStoreUsed;
        }

        public static int Run()
        {
            string actual=Path.GetFullPath(Application.dataPath).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode||Application.isPlaying||Application.companyName!="UDT3_AutomatedAudit"||
                !string.Equals(actual,"D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Core XP atomicity audit requires the exact isolated batch clone.");
            Directory.CreateDirectory(Review);report=new Report();
            try
            {
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var dates=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                definition=AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C02_Phase7.asset");
                Need(catalog!=null&&resources!=null&&dates!=null&&definition!=null,"Real audit definitions missing.");
                catalog.Validate();resources.Validate(catalog);calendar=dates.CreateCalendar();
                Need(CoreXpRewardDefinition.TryLoad(out var rewards,out string reason),"Reward contract: "+reason);
                var branch=definition.ResponsibilityChoiceSets.SelectMany(s=>s.Options).Single(o=>o.BranchId=="A");
                route=rewards.FindEvent(definition.EventId.Value,definition.ContentVersion).Routes.Single(r=>
                    r.ResponsibilityChoiceId==branch.ChoiceId.Value&&r.StyleSide=="STYLE_J"&&r.Depth=="BASIC");
                Need(route.TotalXp==24,"C02 A/J/BASIC must be the approved24XP route.");
                ApplyRollbackThenComplete();
                StaleQuoteIsRejected();
                CompletedPreparedCannotRollback();
                report.status="PASS";
            }
            catch(Exception error){report.status="FAIL";report.failure=error.ToString();throw;}
            finally
            {
                File.WriteAllText(Review+"/atomicity-audit.json",JsonUtility.ToJson(report,true));
                File.WriteAllLines(Review+"/atomicity-summary.txt",new[]{"CORE_XP_ATOMICITY "+report.status,
                    report.scope,"Checks="+report.checks+" | AppliedXP="+report.appliedXp+" | FinalReceipts="+report.finalReceipts,
                    "SamePlayerRollback="+report.rollbackSamePlayer+" | SameNineEntries="+report.rollbackSameNineStatEntries+
                    " | ExactRestore="+report.rollbackRestoredExactPlayer+" | StaleRejected="+report.staleQuoteRejected+
                    " | CommittedRollbackRejected="+report.completedQuoteRollbackRejected+
                    " | CommittedCheckpointUnchanged="+report.completedQuoteRollbackExactUnchanged,
                    report.failure??""});
                Debug.Log("[UDT3] CORE_XP_ATOMICITY "+report.status+" | Checks:"+report.checks+
                    " | SamePlayerRollback:"+report.rollbackSamePlayer+" | StaleQuoteRejected:"+report.staleQuoteRejected);
            }
            return report.checks;
        }

        private static void ApplyRollbackThenComplete()
        {
            var run=Fresh(out var life);var player=run.PlayerState;
            var holder=new GameObject("Core XP atomic rollback fixture");holder.SetActive(false);
            try
            {
                var runner=ToResult(holder,run,life);
                string predecessor=StageCompleteBeforeCommit(run,runner);
                var statEntries=player.Stats.ToArray();string before=JsonUtility.ToJson(player);
                int gold=player.Gold,energy=player.EnergyBudgetCurrent,fatigue=player.Fatigue;
                Need(CoreXpRewardService.TryPrepareCompletion(run,definition,out var prepared,out string reason),"Prepare actual route: "+reason);
                report.sourcePreparedWithoutMutation=JsonUtility.ToJson(player)==before&&run.CoreXpRewards.Receipts.Count==0;
                Need(report.sourcePreparedWithoutMutation,"Preflight changed player or issued a receipt.");
                var memory=CommitTemporaryMemory(run,runner);
                Need(CoreXpRewardService.TryApplyPrepared(run,prepared,memory,out var receipt,out reason),"Prepared apply: "+reason);
                report.appliedXp=receipt.TotalXp;
                report.appliedBeforeCompletionMarker=!run.EventStates.IsCompleted(route.EventId)&&run.CoreXpRewards.Receipts.Count==1;
                Need(report.appliedBeforeCompletionMarker&&receipt.TotalXp==24,"Prepared payout did not stage before final completion marker.");
                Need(!string.Equals(JsonUtility.ToJson(player),before,StringComparison.Ordinal),"Prepared payout changed no actual XP.");
                Need(ReferenceEquals(player,run.PlayerState)&&ReferenceEquals(player,life.Player)&&SameEntries(player,statEntries),"Prepared apply replaced runtime ownership.");
                foreach(var stat in receipt.StatChanges)
                    Need(player.TryGetStatProgress(stat.StatId,out int value,out int xp)&&value==stat.AfterValue&&xp==stat.AfterXp,
                        "Prepared receipt differs from actual player endpoint.");
                string applied=JsonUtility.ToJson(player);
                Need(CoreXpRewardService.TryApplyPrepared(run,prepared,memory,out var same,out reason)&&ReferenceEquals(receipt,same),"Same prepared quote was not idempotent: "+reason);
                report.preparedApplyExactlyOnce=JsonUtility.ToJson(player)==applied&&run.CoreXpRewards.Receipts.Count==1;
                Need(report.preparedApplyExactlyOnce,"Duplicate prepared apply paid twice.");

                Need(CoreXpRewardService.TryRollbackPrepared(run,prepared,out reason),"Prepared rollback: "+reason);
                report.rollbackSamePlayer=ReferenceEquals(player,run.PlayerState)&&ReferenceEquals(player,life.Player);
                report.rollbackSameNineStatEntries=SameEntries(player,statEntries);
                report.rollbackRestoredExactPlayer=JsonUtility.ToJson(player)==before;
                report.rollbackRemovedOnlyReceipt=run.CoreXpRewards.Receipts.Count==0;
                report.rolledBackReceipts=run.CoreXpRewards.Receipts.Count;
                report.rollbackRetainedFrozenEntry=run.CoreXpRewards.Entries.Count==1&&run.CoreXpRewards.FindEntry(route.EventId)!=null;
                report.rollbackRetainedTemporaryMemory=ReferenceEquals(run.MemoryState.FindEventMemoryRecord(route.EventId),memory)&&
                    !run.EventStates.IsCompleted(route.EventId);
                Need(report.rollbackSamePlayer&&report.rollbackSameNineStatEntries&&report.rollbackRestoredExactPlayer&&
                    report.rollbackRemovedOnlyReceipt&&report.rollbackRetainedFrozenEntry&&report.rollbackRetainedTemporaryMemory,
                    "Prepared rollback did not exactly restore its own player/ledger effects.");
                Need(CoreXpRewardService.TryRollbackPrepared(run,prepared,out reason),"Unapplied rollback retry rejected: "+reason);
                report.rollbackDuplicateUnchanged=JsonUtility.ToJson(player)==before&&run.CoreXpRewards.Receipts.Count==0;
                Need(report.rollbackDuplicateUnchanged,"Duplicate rollback changed state.");
                Need(run.MemoryState.TryRemoveEventMemoryRecord(route.EventId),"Remove staged EventMemory after rollback.");
                run.SetCurrentNodeId(predecessor);
                Need(CoreXpRewardService.Validate(run,out reason),"Rolled-back pending state invalid: "+reason);

                for(int guard=0;guard<40;guard++)
                {
                    var node=definition.FindNode(run.CurrentNodeId.Value);Need(node!=null,"Actual post-rollback node missing.");
                    if(node.NodeType.Value==CoreNodeTypeIds.Complete)break;
                    Need(runner.AdvanceToNextNode(),"Resume real completion after rollback.");
                }
                var final=run.CoreXpRewards.Find(route.EventId);
                report.finalReceipts=run.CoreXpRewards.Receipts.Count;
                report.resumedActualCompleteOneAward=run.EventStates.IsCompleted(route.EventId)&&
                    run.MemoryState.FindEventMemoryRecord(route.EventId)!=null&&final!=null&&final.TotalXp==24&&report.finalReceipts==1;
                Need(report.resumedActualCompleteOneAward,"Real COMPLETE did not issue exactly one fresh reward after rollback.");
                Need(ReferenceEquals(player,run.PlayerState)&&ReferenceEquals(player,life.Player)&&SameEntries(player,statEntries),"Real completion replaced player/stat references.");
                report.resourcesUnchanged=player.Gold==gold&&player.EnergyBudgetCurrent==energy&&player.Fatigue==fatigue;
                Need(report.resourcesUnchanged,"Core XP changed money, energy or fatigue.");
                report.finalLedgerValid=CoreXpRewardService.Validate(run,out reason);Need(report.finalLedgerValid,"Final ledger invalid: "+reason);
                Need(CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,player,out var baseline,out reason)&&baseline!=null,
                    "Real completion baseline invalid: "+reason);
                report.finalSerialized=RunStateJsonSerializer.TrySerialize(run,out var finalJson);Need(report.finalSerialized,"Final transaction failed serialization.");
                Need(CoreCompletionPayloadResolver.TryResolve(definition,run,out var result,out var variant,out var tags,out var reveals,
                    out var operation,out var npc,out var npcTag,out reason),"Duplicate payload: "+reason);
                runner.TryCommitCurrentEventCompletion(result,variant,tags,reveals,operation,npc,npcTag,out _);
                Need(RunStateJsonSerializer.TrySerialize(run,out var duplicateJson),"Duplicate transaction serialization.");
                report.completedDuplicateUnchanged=duplicateJson==finalJson&&run.CoreXpRewards.Receipts.Count==1&&SameEntries(player,statEntries);
                Need(report.completedDuplicateUnchanged,"Duplicate actual completion repaid or changed transaction.");
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
        }

        private static void StaleQuoteIsRejected()
        {
            var run=Fresh(out var life);var player=run.PlayerState;
            var holder=new GameObject("Core XP stale prepared quote fixture");holder.SetActive(false);
            try
            {
                var runner=ToResult(holder,run,life);StageCompleteBeforeCommit(run,runner);var entries=player.Stats.ToArray();
                Need(CoreXpRewardService.TryPrepareCompletion(run,definition,out var prepared,out string reason),"Stale preflight: "+reason);
                var memory=CommitTemporaryMemory(run,runner);
                string id=route.BaseAmounts[0].StatId;
                report.staleGrantUsedActualApi=player.TryApplyStatXp(id,1,StatXpOverflowPolicy.Discard,out _,out _);
                Need(report.staleGrantUsedActualApi,"Diagnostic intervening +1XP API failed.");
                string afterIntervening=JsonUtility.ToJson(player);
                report.staleQuoteRejected=!CoreXpRewardService.TryApplyPrepared(run,prepared,memory,out var rejected,out reason);
                report.staleRejectReason=reason;
                report.staleRejectPreservedExactPlayer=JsonUtility.ToJson(player)==afterIntervening&&ReferenceEquals(player,run.PlayerState)&&ReferenceEquals(player,life.Player);
                report.staleRejectPreservedNineStatEntries=SameEntries(player,entries);
                report.staleRejectAddedNoReceipt=rejected==null&&run.CoreXpRewards.Receipts.Count==0&&!run.EventStates.IsCompleted(route.EventId);
                Need(report.staleQuoteRejected&&report.staleRejectPreservedExactPlayer&&report.staleRejectPreservedNineStatEntries&&report.staleRejectAddedNoReceipt,
                    "Stale quote rejection mutated player, ownership or reward ledger.");
                Need(CoreXpRewardService.TryRollbackPrepared(run,prepared,out reason),"Never-applied quote rollback: "+reason);
                report.unappliedRollbackPreservedInterveningXp=JsonUtility.ToJson(player)==afterIntervening&&run.CoreXpRewards.Receipts.Count==0;
                Need(report.unappliedRollbackPreservedInterveningXp,"Never-applied rollback erased unrelated intervening XP.");
                Need(run.MemoryState.TryRemoveEventMemoryRecord(route.EventId),"Stale fixture memory cleanup.");
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
        }

        private static void CompletedPreparedCannotRollback()
        {
            var run=Fresh(out var life);var player=run.PlayerState;
            var holder=new GameObject("Core XP committed quote rollback refusal fixture");holder.SetActive(false);
            try
            {
                var runner=ToResult(holder,run,life);StageCompleteBeforeCommit(run,runner);
                var entries=player.Stats.ToArray();
                Need(CoreXpRewardService.TryPrepareCompletion(run,definition,out var prepared,out string reason),"Committed-refusal preflight: "+reason);
                var memory=CommitTemporaryMemory(run,runner);
                Need(CoreXpRewardService.TryApplyPrepared(run,prepared,memory,out var receipt,out reason),"Committed-refusal prepared apply: "+reason);
                Need(run.EventStates.TryMarkCompleted(definition.EventId,out _),"Commit final marker using the production domain API.");
                Need(CoreXpRewardService.Validate(run,out reason),"Staged completed transaction must be valid: "+reason);
                Need(CoreCompletionPayloadResolver.TryResolve(definition,run,out var result,out var variant,out var tags,out var reveals,
                    out var operation,out var npc,out var npcTag,out reason),"Committed-refusal actual payload: "+reason);
                runner.TryCommitCurrentEventCompletion(result,variant,tags,reveals,operation,npc,npcTag,out _);
                Need(RunStateJsonSerializer.TrySerialize(run,out var before),"Committed-refusal checkpoint serialization.");
                report.completedQuoteRollbackRejected=!CoreXpRewardService.TryRollbackPrepared(run,prepared,out reason);
                report.completedQuoteRollbackReason=reason;
                Need(RunStateJsonSerializer.TrySerialize(run,out var after),"Completed rollback rejection invalidated serialization.");
                report.completedQuoteRollbackExactUnchanged=before==after&&ReferenceEquals(run.CoreXpRewards.Find(route.EventId),receipt)&&
                    run.CoreXpRewards.Receipts.Count==1&&run.EventStates.IsCompleted(route.EventId)&&
                    ReferenceEquals(run.MemoryState.FindEventMemoryRecord(route.EventId),memory);
                report.completedQuoteSameReferences=ReferenceEquals(run.PlayerState,player)&&ReferenceEquals(life.Player,player)&&SameEntries(player,entries);
                Need(report.completedQuoteRollbackRejected&&report.completedQuoteRollbackExactUnchanged&&report.completedQuoteSameReferences,
                    "A committed prepared quote was rolled back or changed a completed checkpoint.");
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
        }

        private static string StageCompleteBeforeCommit(RunState run,CoreEventRunner runner)
        {
            for(int guard=0;guard<60;guard++)
            {
                var node=definition.FindNode(run.CurrentNodeId.Value);
                Need(node!=null&&node.NodeType.Value!=CoreNodeTypeIds.Complete,"Pre-COMPLETE fixture passed the intended boundary.");
                var next=definition.FindNode(node.NextNodeId.Value);
                if(next!=null&&next.NodeType.Value==CoreNodeTypeIds.Complete)
                {
                    // Exact public pieces used by EnterNode, intentionally stopping before its auto-committer.
                    string predecessor=node.NodeId.Value;
                    run.SetCurrentNodeId(next.NodeId.Value);
                    ResultOperationResolver.ApplyNodeOperations(next,definition,run,runner);
                    Need(!run.EventStates.IsCompleted(route.EventId)&&run.CoreXpRewards.Receipts.Count==0,"Staging unexpectedly completed or paid the Core.");
                    Need(CoreCompletionPayloadResolver.TryResolve(definition,run,out _,out _,out var requiredTags,out _,
                        out _,out _,out _,out string reason),"Staged COMPLETE payload: "+reason);
                    foreach(var tag in requiredTags)Need(run.MemoryState.ContainsGlobalTag(tag.Value),"Actual COMPLETE node operation did not establish required memory.");
                    return predecessor;
                }
                Need(runner.AdvanceToNextNode(),"Advance actual final narration before transaction staging.");
            }
            throw new InvalidOperationException("No actual pre-COMPLETE predecessor was reached.");
        }

        private static RunState Fresh(out HalfMonthXpProgression life)
        {
            var player=PlayerState.CreateLifeInitialState(137);
            var run=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value,player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Initialize current fixture profile.");
            foreach(var stat in player.Stats)player.SetStatValueForDebug(stat.StatId.Value,40);
            life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),player.GrowthProfile),StatXpOverflowPolicy.Discard,
                resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,Training,out _),"Draft actual training slot.");
            Need(life.TryConfirmPlan(out var confirm),"Confirm actual life plan: "+confirm);
            for(int i=0;i<4;i++)Need(life.TryApplySlot(life.Plan,i,out _,out var apply),"Apply actual life slot: "+apply);
            Need(life.Settlement.IsComplete&&life.Settlement.NextSlotIndex==4,"Actual life four-slot completion missing.");
            report.completedLifeSlots=life.Settlement.NextSlotIndex;
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(run,out string reason),"Explicit owned fixture opt-in: "+reason);
            return run;
        }

        private static CoreEventRunner ToResult(GameObject holder,RunState run,HalfMonthXpProgression life)
        {
            var runner=holder.AddComponent<CoreEventRunner>();
            Need(runner.TryInitializeOwnedSession(definition,run,false,(state,reason)=>true,out string failure),"Owned runner entry: "+failure);
            run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,true);
            var option=definition.ResponsibilityChoiceSets.SelectMany(s=>s.Options).Single(o=>o.ChoiceId.Value==route.ResponsibilityChoiceId);
            for(int guard=0;guard<160;guard++)
            {
                var node=definition.FindNode(run.CurrentNodeId.Value);Need(node!=null,"Actual C02 node missing.");
                string type=node.NodeType.Value;
                if(type==CoreNodeTypeIds.Result)
                {
                    Need(route.ResultNodeId==node.NodeId.Value&&route.Matches(run.ActiveCoreEventState),"Actual C02 route differs from requested A/J/BASIC.");
                    Need(!run.EventStates.IsCompleted(route.EventId)&&run.CoreXpRewards.Receipts.Count==0,"Fixture advanced beyond RESULT.");
                    return runner;
                }
                bool moved;
                if(type==CoreNodeTypeIds.ResponsibilityChoice)moved=runner.SelectResponsibilityBranch(option.BranchId);
                else if(type==CoreNodeTypeIds.StyleChoice)
                {
                    var style=definition.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    Need(style!=null&&(style.OptionLeft.ChoiceId.Value==route.StyleChoiceId||style.OptionRight.ChoiceId.Value==route.StyleChoiceId),"Actual method set missing.");
                    moved=runner.SelectStyleOption(style.OptionLeft.ChoiceId.Value==route.StyleChoiceId);
                }
                else if(CoreNodeTypeIds.RequiresStatResolution(type))
                {
                    var gate=definition.FindStatGate(node.ConditionRoutes[0].Value);
                    moved=gate.Stage.Value=="BASIC"?runner.TakeCurrentStatGateOption():runner.ContinueCurrentStatGate();
                }
                else moved=runner.AdvanceToNextNode();
                Need(moved,"Actual C02 runner movement failed at "+node.NodeId.Value);
            }
            throw new InvalidOperationException("Actual C02 path did not reach RESULT.");
        }

        private static EventMemoryRecord CommitTemporaryMemory(RunState run,CoreEventRunner runner)
        {
            Need(CoreCompletionPayloadResolver.TryResolve(definition,run,out var result,out var variant,out var tags,out var reveals,
                out _,out _,out _,out string reason),"Actual result payload: "+reason);
            Need(EventMemoryCommitter.TryCommit(definition,run,result,variant,tags,reveals,runner,out var memory),"Stage actual EventMemory without EventCompleted.");
            Need(memory!=null&&!run.EventStates.IsCompleted(route.EventId),"Temporary memory unexpectedly marked completion.");
            return memory;
        }
        private static bool SameEntries(PlayerState player,StatStateEntry[] expected)
        {if(player.Stats.Count!=expected.Length)return false;for(int i=0;i<expected.Length;i++)if(!ReferenceEquals(player.Stats[i],expected[i]))return false;return true;}
        private static void Need(bool value,string reason)
        {report.checks++;if(!value)throw new InvalidOperationException(reason);}
    }
}
#endif
