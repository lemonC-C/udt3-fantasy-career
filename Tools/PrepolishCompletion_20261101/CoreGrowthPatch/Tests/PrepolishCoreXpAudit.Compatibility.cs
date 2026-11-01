#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static partial class PrepolishCoreXpAudit
    {
        public sealed partial class Report
        {
            public bool oldV1ResourceRetained,oldV1EntryFinishesV1,oldV1ReceiptUnchanged,mixedVersionsRestore;
            public bool alreadyEnteredUnsupportedC05KeepsZero,unknownDefinitionRejected;
        }
        static CoreEventDefinition Content(string id)
        {
            var source=UnityEditor.AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(
                "Assets/_UDT3/Data/CoreEvents/"+id.Replace("EV_CORE_","")+"_Phase7.asset");
            return C01ContentVersionResolver.ForNewEntry(source);
        }
        static RunState ReadAndUpgrade(string json)
        {
            Need(RunStateJsonSerializer.TryDeserialize(json,out var run),"Actual serialized legacy source must decode");
            Need(run.TryUpgradeLegacyVersion(),"Actual legacy upgrade must succeed");return run;
        }
        static void Drive(CoreEventDefinition definition,RunState run,HalfMonthXpProgression life,CoreXpRewardRoute route,bool resume)
        {
            var holder=new GameObject("Owned Core version compatibility");holder.SetActive(false);
            try
            {
                var runner=holder.AddComponent<CoreEventRunner>();
                Need(runner.TryInitializeOwnedSession(definition,run,resume,(state,why)=>Checkpoint(state,life,()=>{}),out var reason),"Versioned owned runner init: "+reason);
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,true);
                var option=definition.ResponsibilityChoiceSets.SelectMany(s=>s.Options).Single(o=>o.ChoiceId.Value==route.ResponsibilityChoiceId);
                for(int i=0;i<240;i++)
                {
                    var node=definition.FindNode(run.CurrentNodeId.Value);Need(node!=null,"Versioned actual node");
                    if(node.NodeType.Value==CoreNodeTypeIds.Complete)break;
                    if(runner.UsesDeferredPerformance&&!runner.IsCurrentPerformanceConfirmed)Need(runner.ConfirmCurrentNodePerformance(node.NodeId.Value),"Versioned authored performance");
                    bool moved;
                    if(node.NodeType.Value==CoreNodeTypeIds.ResponsibilityChoice)moved=runner.SelectResponsibilityBranch(option.BranchId);
                    else if(node.NodeType.Value==CoreNodeTypeIds.StyleChoice)
                    {var set=definition.FindStyleChoiceSet(node.ChoiceSetId.Value);moved=runner.SelectStyleOption(set.OptionLeft.ChoiceId.Value==route.StyleChoiceId);}
                    else if(CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                    {var gate=definition.FindStatGate(node.ConditionRoutes[0].Value);bool take=gate.Stage.Value=="BASIC"?route.Depth!="NONE":route.Depth=="DEEP";moved=take?runner.TakeCurrentStatGateOption():runner.ContinueCurrentStatGate();}
                    else moved=runner.AdvanceToNextNode();
                    Need(moved,"Versioned actual movement failed: "+node.NodeId.Value);
                }
                Need(run.EventStates.IsCompleted(definition.EventId.Value),"Versioned actual Core must complete");
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
        }
        static void InspectCompatibility()
        {
            Need(CoreXpRewardDefinition.TryLoad(1,CoreXpRewardDefinition.LegacyDefinitionHash,out var v1,out var reason),"Load original V1: "+reason);
            Need(CoreXpRewardDefinition.TryLoad(2,CoreXpRewardDefinition.PinnedDefinitionHash,out var v2,out reason),"Load current V2: "+reason);
            Need(v1.Version==1&&v1.Events.Count==4&&v2.Version==2&&v2.Events.Count==18,"Both pinned policy versions must coexist");
            report.oldV1ResourceRetained=true;
            report.unknownDefinitionRejected=!CoreXpRewardDefinition.TryLoad(3,CoreXpRewardDefinition.PinnedDefinitionHash,out _,out _)&&
                !CoreXpRewardDefinition.TryLoad(1,CoreXpRewardDefinition.PinnedDefinitionHash,out _,out _)&&
                !CoreXpRewardDefinition.TryLoad(2,CoreXpRewardDefinition.LegacyDefinitionHash,out _,out _);
            Need(report.unknownDefinitionRejected,"Mismatched definition identity accepted");

            // Genuine owned Save25 artifacts created by the previous completed audit.
            // Their source ledger is not rewritten to V2 during migration.
            const string prior="D:/unity/project/UDT3/Review/core_xp_apply_20261031";
            string paidJson=File.ReadAllText(prior+"/pending-reward-fixture.json");
            Need(RunStateJsonSerializer.TryDeserialize(paidJson,out var paid)&&paid.SaveVersion==25,"Genuine owned Save25 paid fixture");
            string paidLedger=JsonUtility.ToJson(paid.CoreXpRewards),paidStats=JsonUtility.ToJson(paid.PlayerState);
            Need(paid.TryUpgradeLegacyVersion(),"Upgrade genuine paid V1");
            report.oldV1ReceiptUnchanged=JsonUtility.ToJson(paid.CoreXpRewards)==paidLedger&&JsonUtility.ToJson(paid.PlayerState)==paidStats&&
                paid.CoreXpRewards.PendingPresentation!=null&&paid.CoreXpRewards.PendingPresentation.DefinitionVersion==1;
            Need(report.oldV1ReceiptUnchanged,"Paid V1 receipt or player changed during upgrade");

            string pendingJson=File.ReadAllText(prior+"/frozen-entry-fixture.json");
            Need(RunStateJsonSerializer.TryDeserialize(pendingJson,out var old)&&old.SaveVersion==25,"Genuine owned pending V1 source");
            string entry=JsonUtility.ToJson(old.CoreXpRewards);Need(old.TryUpgradeLegacyVersion(),"Upgrade genuine pending V1");
            Need(JsonUtility.ToJson(old.CoreXpRewards)==entry,"Pending V1 entry rewritten by migration");
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(old,out reason),"Authorize restored V1 owner: "+reason);
            Need(RestoreLife(old,out var life,out reason),"Restore V1 entry life: "+reason);
            var oldDef=Content("EV_CORE_C02");var oldRoute=v1.FindEvent("EV_CORE_C02",oldDef.ContentVersion).Routes.First(r=>r.Depth=="DEEP");
            Drive(oldDef,old,life,oldRoute,true);
            var first=old.CoreXpRewards.Find("EV_CORE_C02");
            report.oldV1EntryFinishesV1=first!=null&&first.DefinitionVersion==1&&first.DefinitionHash==v1.DefinitionHash&&first.BaseXp==18&&first.TotalXp==30;
            Need(report.oldV1EntryFinishesV1,"Old pending entry did not pay its original V1 contract");
            Need(CoreXpRewardService.TryAcknowledge(old,"EV_CORE_C02",out reason),"Acknowledge V1 compatibility award");
            old.SetLifeProgress(old.LifeProgress,old.HalfMonthIndex,false);
            Need(RestoreLife(old,out life,out reason),"Restore paid V1 baseline: "+reason);
            Need(life.TryStartNextPlan(life.Plan,out var calendarFailure),"Move to next half after V1: "+calendarFailure);
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,"ACT_REST_HOME",out _),"Mixed version next draft");
            Need(life.TryConfirmPlan(out var confirmFailure),"Mixed version next plan: "+confirmFailure);
            for(int i=0;i<4;i++)Need(life.TryApplySlot(life.Plan,i,out _,out var slotFailure),"Mixed version actual next slot: "+slotFailure);
            old.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            var nextDef=Content("EV_CORE_C05");old.BeginCoreEvent(nextDef.EventId.Value,nextDef.OpeningNodeId.Value);
            var nextRoute=v2.FindEvent(nextDef.EventId.Value,nextDef.ContentVersion).Routes.First(r=>r.Depth=="NONE");
            Drive(nextDef,old,life,nextRoute,false);
            var second=old.CoreXpRewards.Find("EV_CORE_C05");
            Need(second!=null&&second.DefinitionVersion==2&&second.BaseXp==24&&first.DefinitionVersion==1,"New entry did not coexist with old policy receipt");
            Need(RunStateJsonSerializer.TrySerialize(old,out var mixedJson),"Mixed V1/V2 serialize");
            var mixed=ReadAndUpgrade(mixedJson);
            report.mixedVersionsRestore=mixed.CoreXpRewards.Find("EV_CORE_C02").DefinitionVersion==1&&mixed.CoreXpRewards.Find("EV_CORE_C05").DefinitionVersion==2&&
                RestoreLife(mixed,out _,out reason)&&CoreXpRewardService.Validate(mixed,out reason);
            Need(report.mixedVersionsRestore,"Mixed policy history did not restore: "+reason);

            // Model a previously unsupported C05 entry using a real memory-only
            // opening and a synthetic Save25 envelope. No reward entry is invented.
            var player=PlayerState.CreateLifeInitialState(1000);var zero=RunState.CreateDebugInitialState(nextDef.EventId.Value,nextDef.OpeningNodeId.Value,player);
            Need(zero.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Unsupported old entry profile");
            foreach(var stat in player.Stats)player.SetStatValueForDebug(stat.StatId.Value,70);
            var zeroLife=CreateLife(zero);
            for(int i=0;i<4;i++)Need(zeroLife.Plan.TrySetSlot(i,Training,out _),"Unsupported old entry draft");
            Need(zeroLife.TryConfirmPlan(out _),"Unsupported old entry confirm");
            for(int i=0;i<4;i++)Need(zeroLife.TryApplySlot(zeroLife.Plan,i,out _,out _),"Unsupported old entry life");
            zero.SetLifeProgress(zeroLife.CaptureState(),0,false);
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(zero,out reason),"Unsupported old entry owner");
            var holder=new GameObject("Owned prior unsupported entry");holder.SetActive(false);
            try{Need(holder.AddComponent<CoreEventRunner>().TryInitializeMemorySession(nextDef,zero,out reason),"Real prior memory-only opening: "+reason);}
            finally{UnityEngine.Object.DestroyImmediate(holder);}
            zero.SetLifeProgress(zeroLife.CaptureState(),0,true);
            JsonUtility.FromJsonOverwrite("{\"saveVersion\":25}",zero);
            Need(zero.CoreXpRewards.FindEntry(nextDef.EventId.Value)==null,"Unsupported prior entry fixture must have no award quote");
            // This is explicitly a synthetic Save25 compatibility fixture. Fields
            // introduced in26 must be absent, just as in the genuine old wire schema;
            // relabeling a current payload would correctly trigger injection guards.
            string oldWire=JsonUtility.ToJson(zero);
            foreach(string field in new[]{"worldProgress","endingProgress","callbackProgress"})
            {
                var member=typeof(RunStateJsonSerializer).Assembly.GetType("UDT3.Runtime.MemoryCardSaveEnvelope").GetMethod("Member",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);
                object[] args={oldWire,field,null};
                if((bool)member.Invoke(null,args))
                {
                    string token=(string)args[2];
                    oldWire=oldWire.Replace(",\""+field+"\":"+token,"").Replace("\""+field+"\":"+token+",","");
                }
            }
            var migrated=ReadAndUpgrade(oldWire);
            Need(CoreXpRewardService.TryEnableOwnedFullAlpha(migrated,out reason),"Migrated unsupported owner");
            Need(migrated.CoreXpRewards.IsLegacyExcluded(nextDef.EventId.Value),"Migration did not preserve unsupported old active Core as zero");
            Need(RestoreLife(migrated,out var migratedLife,out reason),"Unsupported old life restore: "+reason);
            Drive(nextDef,migrated,migratedLife,nextRoute,true);
            report.alreadyEnteredUnsupportedC05KeepsZero=migrated.CoreXpRewards.Receipts.Count==0&&migrated.CoreXpRewards.FindEntry(nextDef.EventId.Value)==null;
            Need(report.alreadyEnteredUnsupportedC05KeepsZero,"Old unsupported Core gained a retroactive V2 award");
        }
    }
}
#endif
