#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    /// <summary>Explicit disposable fixtures, real service/host APIs and isolated disk; never a user save.</summary>
    public static class MultiTrustQuestAudit
    {
        const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020";
        const string G1=TrustQuestDefinitions.GaiusFirstQuestId,G2=TrustQuestDefinitions.GaiusSecondQuestId;
        const string H1=TrustQuestDefinitions.HuramFirstQuestId,I1=TrustQuestDefinitions.IdroFirstQuestId,I2=TrustQuestDefinitions.IdroSecondQuestId;
        const string G="NPC_COACHMAN",H="NPC_BLACKSMITH",I="NPC_CHIEF";
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        const BindingFlags Static=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        static string project,evidence,fixtures;static ActivityPlanCatalog catalog;static LifeResourceDefinition costs;
        static int assertions,previousAssertions;static readonly List<CaseResult> cases=new List<CaseResult>();
        [Serializable] sealed class CaseResult { public string name,failure;public bool passed;public int assertions; }
        [Serializable] sealed class Report {
            public string status,unityVersion,scope,legacyHash,currentHash;public int saveVersion,ownAssertions,previousAssertions,passed,failed;
            public bool userSaveAccess,productionEditorUsed,renderedPlaythrough;public CaseResult[] cases;
        }
        [Serializable] sealed class PriorReport { public string status,scope;public int saveVersion,assertions,passed,failed;public CaseResult[] cases; }
        public static void Execute()
        {
            project=Directory.GetParent(Application.dataPath).FullName;
            if(!Application.isBatchMode||Application.isPlaying||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!="MultiTrustQuest20261021"||
                Path.GetFullPath(project).Replace('\\','/').TrimEnd('/')!=Clone)throw new InvalidOperationException("Dedicated owned v18 clone is required.");
            evidence=Path.Combine(project,"MultiTrustQuestEvidence");fixtures=Path.Combine(project,"Tools/MultiTrustQuest_20261021/fixtures");Directory.CreateDirectory(evidence);
            catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            costs=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            cases.Clear();assertions=0;previousAssertions=0;
            Case("registered5_immutable_rules_and_unchanged_profile42",Definitions);
            Case("huram_first_quest_is_independent_and_unlocks_only_actual_basic",OtherNpc);
            Case("gaius_stage2_requires_stage1_and_affinity60",GaiusSecond);
            Case("three_npc_arrivals_read_tracking_ack_are_independent",IndependentNotices);
            Case("shared_resin6_huram2_then_idro4_consumed_once",()=>SharedStock(false));
            Case("shared_resin6_idro4_then_huram2_consumed_once",()=>SharedStock(true));
            Case("stale_revision_short_stock_duplicate_confirm_no_partial_state",StaleAndInsufficient);
            Case("receiver_authority_rejections_leave_whole_run_unchanged",ReceiverAuthority);
            Case("strict_schema2_ledger_definition_and_missing_field_rejection",CorruptCurrent);
            Case("genuine_save22_complete_migration_no_inferred_stage2",()=>Migrate22("genuine-v17-save22-gaius-completed.json",0));
            Case("genuine_save22_legacy_frozen20_migration_and_actual_host_execution",()=>Migrate22("genuine-v17-save22-legacy-frozen-gaius20.json",20));
            Case("genuine_save22_current_frozen40_migration_and_actual_host_execution",()=>Migrate22("genuine-v17-save22-current-frozen-gaius40.json",40));
            Case("genuine_save22_active_w1_combat_migrates_without_reroll",MigrateActive22);
            Case("genuine_old22_raw_corruption_and_new_schema_smuggling_rejected",CorruptOld22);
            Case("ordinary_file_checkpoint_failure_and_retry_no_duplicate_consumption",CheckpointRetry);
            Case("w1_existing_rng_natural_seed3_and_save_resume",()=>NaturalRegion("W1",3,18));
            Case("s1_natural_seed3_tough_grass_and_save_resume",()=>NaturalRegion("S1",3,18));
            Case("s2_natural_seed4_no_collection_before_entry80",()=>NaturalRegion("S2",4,8));
            Case("e2_natural_seed3_resin6_no_collection_before_entry70",()=>NaturalRegion("E2",3,6));
            Case("actual_e2_owner_step_credits_shared_material_once_and_settles",OwnerExploration);
            Case("existing_profile34_and_quest18_and_adapter4_regressions",PreviousRegressions);
            int failed=0;foreach(var result in cases)if(!result.passed)failed++;
            var report=new Report{status=failed==0?"PASS":"FAIL",unityVersion=Application.unityVersion,saveVersion=RunState.CurrentSaveVersion,
                ownAssertions=assertions,previousAssertions=previousAssertions,passed=cases.Count-failed,failed=failed,cases=cases.ToArray(),
                legacyHash=ProgressionProfiles.Legacy.DefinitionHash,currentHash=ProgressionProfiles.Current.DefinitionHash,
                userSaveAccess=false,productionEditorUsed=false,renderedPlaythrough=false,
                scope="Explicit affinity/inventory/confirmed-plan fixtures; actual registered5 quest rules, service and host APIs, genuine Save20/21/22, owned disk. Previous34 and adapter4 are nested regressions, never extra natural gameplay scenarios. No OnGUI/pointer/natural upbringing claim."};
            File.WriteAllText(Path.Combine(evidence,"multi-trust-quest-audit.json"),JsonUtility.ToJson(report,true));
            Debug.Log("[UDT3] MULTI TRUST QUEST AUDIT "+report.status+" | Groups:"+cases.Count+" | Own assertions:"+assertions+" | Prior assertions:"+previousAssertions+" | Failed:"+failed);
            EditorApplication.Exit(failed==0?0:1);
        }
        static void Case(string name,Action body)
        {
            int before=assertions;var result=new CaseResult{name=name};
            try{body();result.passed=true;Debug.Log("[UDT3] MULTI QUEST CASE PASS | "+name);}
            catch(Exception e){while(e is TargetInvocationException&&e.InnerException!=null)e=e.InnerException;result.failure=e.ToString();Debug.LogError("[UDT3] MULTI QUEST CASE FAIL | "+name+" | "+e);}
            result.assertions=assertions-before;cases.Add(result);
        }
        static void Check(bool okay,string reason){assertions++;if(!okay)throw new InvalidOperationException(reason);}
        static void Field(object target,string name,object value)=>(target.GetType().GetField(name,Instance)??throw new MissingFieldException(name)).SetValue(target,value);
        static RunState Fresh(bool current=true)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
            if(current)Check(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh Current failed.");
            Field(run,"runId","OWNED_V18_"+Guid.NewGuid().ToString("N"));
            Check(run.SaveVersion==23&&run.TrustQuests.SchemaVersion==2&&run.ValidateProgressionProfile(),"New23/schema2/profile failed.");return run;
        }
        static void Affinity(RunState run,string npc,int value)
        {var relation=run.RelationStates.GetOrCreate(npc);int delta=value-relation.Familiarity;Check(delta>=0&&(delta==0||relation.TryAddFamiliarity(delta,relation.LastMeaningfulInteractionIndex+1)),"Explicit initial affinity fixture failed.");}
        static void Sync(RunState run,string source="owned:affinity-boundary")
        {Check(TrustQuestService.SynchronizeArrivals(run,source,out var issued,out var reason),"Generic arrival: "+reason);Check(issued!=null,"Arrival result list missing.");}
        static TrustQuestDefinition Def(string id)=>TrustQuestDefinitions.Find(id)??throw new InvalidOperationException("Missing approved quest: "+id);
        static TrustQuestHandoverContext Context(RunState run,string id,string session="owned:receiver")
        {var d=Def(id);return new TrustQuestHandoverContext(run.RunId,d.NpcId,d.HandoverSceneId,session,true,true);}
        static void Acquire(RunState run,string resource,int amount,string region,string source=null)
        {Check(TrustQuestService.TryAcquireMaterial(run,resource,amount,source??("owned:pickup:"+Guid.NewGuid().ToString("N")),region,out _,out var reason),"Pickup: "+reason);}
        static TrustQuestCompletionReceipt Complete(RunState run,string id)
        {Check(TrustQuestService.TryComplete(run,id,Context(run,id),run.TrustQuests.InventoryRevision,out var receipt,out var reason),"Complete "+id+": "+reason);Check(receipt!=null,"Completion receipt missing.");return receipt;}
        static string Json(RunState run){Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Valid run failed serializer.");return json;}
        static RunState Copy(RunState run){Check(RunStateJsonSerializer.TryDeserialize(Json(run),out var again)&&again.TryUpgradeLegacyVersion(),"Copy failed.");return again;}
        static void Reject(string json,string reason)=>Check(!RunStateJsonSerializer.TryDeserialize(json,out _),reason);
        static void PrepareFirst(RunState run,string id,int affinity=30)
        {var d=Def(id);Affinity(run,d.NpcId,affinity);Sync(run);Check(run.TrustQuests.IsAvailable(id),"First quest not available.");Acquire(run,d.ResourceId,d.Quantity,d.RegionId);Complete(run,id);}
        static RunState SharedReady(int resin)
        {
            var run=Fresh();PrepareFirst(run,I1,60);Affinity(run,H,30);Sync(run);
            Check(run.TrustQuests.IsAvailable(I2)&&run.TrustQuests.IsAvailable(H1),"Two shared-resource quests not available.");
            Acquire(run,TrustQuestDefinitions.ResinLumpsId,resin,"E2");return run;
        }
        static void Definitions()
        {
            Check(RunState.CurrentSaveVersion==23&&TrustQuestDefinitions.All.Count==5,"Expected Save23 and only approved5 definitions.");
            var expected=new[]{new[]{G1,G,"1","30","","RESOURCE_SOFT_DRY_GRASS","3","W1"},new[]{G2,G,"2","60",G1,"RESOURCE_THICK_FIBER_STALKS","4","S2"},
                new[]{H1,H,"1","30","","RESOURCE_RESIN_LUMPS","2","E2"},new[]{I1,I,"1","30","","RESOURCE_TOUGH_GRASS_STALKS","3","S1"},new[]{I2,I,"2","60",I1,"RESOURCE_RESIN_LUMPS","4","E2"}};
            var ids=new HashSet<string>();foreach(var row in expected){var d=Def(row[0]);Check(ids.Add(d.QuestId)&&d.NpcId==row[1]&&d.Stage==int.Parse(row[2])&&d.MinimumAffinity==int.Parse(row[3])&&(d.PreviousQuestId??"")==row[4]&&d.ResourceId==row[5]&&d.Quantity==int.Parse(row[6])&&d.RegionId==row[7]&&d.CompletionAffinityGain==2&&d.DefinitionHash.Length==64,"Approved registry rule differs: "+row[0]);}
            Check(TrustQuestDefinitions.Find("QUEST_OWNED_UNKNOWN")==null,"Unknown quest was registered.");
            Check(ProgressionProfiles.Legacy.DefinitionHash=="3d4015ccf0e0f1162179b2eb441f4c7edd5d2284154bbe3974928bd2a6a857b9"&&
                ProgressionProfiles.Current.DefinitionHash=="a13ae74c7df413dd0cbb4ed6b9414140bdde78ca73ff701c1c6aecb8bbf0bf27","v17 immutable profile hashes changed.");
            int count=0;foreach(var card in catalog.Cards){count++;Check(ProgressionActivityRules.ResolveGrowth(card,ProgressionProfiles.Legacy)!=null&&ProgressionActivityRules.ResolveGrowth(card,ProgressionProfiles.Current)!=null,"Existing activity lost a profile reward.");}Check(count==42,"v18 must not invent upper lesson activities.");
        }
        static void OtherNpc()
        {
            var run=Fresh();Affinity(run,H,29);Sync(run);Check(!run.TrustQuests.IsAvailable(H1),"Huram29 issued.");Affinity(run,H,30);Sync(run);
            Check(run.TrustQuests.IsAvailable(H1)&&run.TrustQuests.GaiusArrival==null&&run.TrustQuests.GetTrustStars(G)==0,"Huram arrival altered Gaius.");
            PlanActivityCard lesson=null;foreach(var card in catalog.Cards)if(card.ModeId.Value=="LEARN"&&card.OwnerNpcId.Value==H)lesson=card;
            Check(lesson!=null&&!ActivityAccessEvaluator.IsAvailable(lesson,run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,0,run.TrustQuests),"Uncompleted Huram unexpectedly had a class.");
            Acquire(run,Def(H1).ResourceId,2,"E2");var result=Complete(run,H1);
            Check(result.ActualAffinityDelta==2&&run.RelationStates.GetFamiliarityOrDefault(H)==32&&run.TrustQuests.GetTrustStars(H)==1&&run.TrustQuests.GetTrustStars(G)==0,"Independent Huram reward differs.");
            Check(ActivityAccessEvaluator.IsAvailable(lesson,run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,0,run.TrustQuests),"Actual Huram basic not opened by star1.");
            Check(run.PlayerState.Gold==0&&run.MemoryCards.Entries.Count==0,"Item handover invented Gold/card rewards.");Copy(run);
        }
        static void GaiusSecond()
        {
            var below=Fresh();PrepareFirst(below,G1,57);Sync(below);Check(below.RelationStates.GetFamiliarityOrDefault(G)==59&&below.TrustQuests.FindArrival(G2)==null,"Stage2 issued before affinity60.");
            Affinity(below,G,60);Sync(below);Check(below.TrustQuests.IsAvailable(G2),"Exact affinity60 did not issue stage2.");
            var run=Fresh();Affinity(run,G,60);Sync(run);Check(run.TrustQuests.IsAvailable(G1)&&run.TrustQuests.FindArrival(G2)==null,"Stage2 skipped predecessor.");
            Acquire(run,Def(G1).ResourceId,3,"W1");Complete(run,G1);Sync(run);Check(run.TrustQuests.GetTrustStars(G)==1&&run.TrustQuests.IsAvailable(G2),"Stage2 did not issue after real predecessor.");
            Acquire(run,Def(G2).ResourceId,4,"S2");var result=Complete(run,G2);Check(result.ActualAffinityDelta==2&&run.TrustQuests.GetTrustStars(G)==2&&run.RelationStates.GetFamiliarityOrDefault(G)==64,"Gaius second reward differs.");
            Check(run.TrustQuests.GaiusCompletion.QuestId==G1,"Gaius compatibility completion no longer means stage1.");
            int cards=0;foreach(var card in catalog.Cards)if(card.ModeId.Value=="LEARN"&&card.OwnerNpcId.Value==G)cards++;Check(cards==1,"An unapproved upper class was invented.");Copy(run);
        }
        static void IndependentNotices()
        {
            var run=Fresh();Affinity(run,G,30);Affinity(run,H,30);Affinity(run,I,30);Sync(run,"owned:same-boundary");
            Check(run.TrustQuests.Arrivals.Count==3,"Same boundary lost an arrival.");string before=Json(run);Sync(run,"owned:repeat-boundary");Check(Json(run)==before,"Arrival synchronization duplicated receipts.");
            Check(TrustQuestService.TryMarkRead(run,H1,out _)&&TrustQuestService.TrySetTracked(run,H1,true,out _),"Independent read/track failed.");
            Check(run.TrustQuests.FindArrival(H1).Read&&!run.TrustQuests.FindArrival(G1).Read&&!run.TrustQuests.FindArrival(I1).Read,"Reading one quest marked another.");
            Check(TrustQuestService.TrySetTracked(run,G1,true,out _)&&TrustQuestService.TrySetTracked(run,I1,true,out _),"Three active tracks unavailable.");
            Check(run.TrustQuests.IsTracked(G1)&&run.TrustQuests.IsTracked(H1)&&run.TrustQuests.IsTracked(I1),"Tracking replaced another quest.");
            string first=run.TrustQuests.NextPendingArrival.QuestId;Check(TrustQuestService.TryAcknowledgeArrival(run,first,out _),"Single arrival ACK failed.");
            int acknowledged=0;foreach(var arrival in run.TrustQuests.Arrivals)if(arrival.ArrivalAcknowledged)acknowledged++;Check(acknowledged==1&&run.TrustQuests.NextPendingArrival!=null,"One ACK swallowed all announcements.");
            before=Json(run);Check(!TrustQuestService.TrySetTracked(run,"QUEST_OWNED_UNKNOWN",true,out _)&&Json(run)==before,"Unknown quest tracking changed state.");
            Copy(run); // The five approved definitions have only three NPCs, so four simultaneously active legal quests do not exist.
        }
        static void SharedStock(bool reverse)
        {
            var run=SharedReady(6);int startRevision=run.TrustQuests.InventoryRevision;
            string first=reverse?I2:H1,second=reverse?H1:I2;int firstQuantity=Def(first).Quantity;
            var one=Complete(run,first);Check(one.InventoryBefore==6&&one.InventoryAfter==6-firstQuantity,"First consume differs.");run=Copy(run);
            var two=Complete(run,second);Check(two.InventoryBefore==6-firstQuantity&&two.InventoryAfter==0,"Shared stock was reused instead of sequentially consumed.");
            Check(run.TrustQuests.GetQuantity(TrustQuestDefinitions.ResinLumpsId)==0&&one.QuantityConsumed+two.QuantityConsumed==6&&run.TrustQuests.InventoryRevision==startRevision+2,"Shared consumption sum/revision differs.");
            Check(run.TrustQuests.GetTrustStars(H)==1&&run.TrustQuests.GetTrustStars(I)==2,"Shared completion awarded the wrong NPC stars.");
            string before=Json(run);Complete(run,first);Complete(run,second);Check(Json(run)==before,"Duplicate complete consumed/gained again.");
            Check(TrustQuestService.TryAcknowledgeCompletion(run,first,out _)&&!run.TrustQuests.FindCompletion(second).FeedbackAcknowledged,"One completion ACK swallowed another.");Copy(run);
        }
        static void StaleAndInsufficient()
        {
            var run=SharedReady(4);int stale=run.TrustQuests.InventoryRevision;Complete(run,H1);string before=Json(run);
            Check(!TrustQuestService.TryComplete(run,I2,Context(run,I2),stale,out _,out _)&&Json(run)==before,"Stale/insufficient confirmation mutated the run.");
            Acquire(run,TrustQuestDefinitions.ResinLumpsId,2,"E2");before=Json(run);
            Check(!TrustQuestService.TryComplete(run,I2,Context(run,I2),stale,out _,out _)&&Json(run)==before,"Stale revision accepted after another pickup.");
            Complete(run,I2);Check(run.TrustQuests.GetQuantity(TrustQuestDefinitions.ResinLumpsId)==0,"Refreshed valid handover failed.");
            before=Json(run);Check(TrustQuestService.TryComplete(run,I2,Context(run,I2,"owned:double-click"),stale,out _,out _)&&Json(run)==before,"Business identity did not make completed handover idempotent.");
        }
        static void ReceiverAuthority()
        {
            var run=Fresh();Affinity(run,H,30);Sync(run);Acquire(run,Def(H1).ResourceId,2,"E2");var d=Def(H1);string before=Json(run);
            var invalid=new[]{new TrustQuestHandoverContext("OTHER_RUN",H,d.HandoverSceneId,"owned",true,true),new TrustQuestHandoverContext(run.RunId,G,d.HandoverSceneId,"owned",true,true),
                new TrustQuestHandoverContext(run.RunId,H,"REMOTE_MENU","owned",true,true),new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"",true,true),
                new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",false,true),new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,false),
                new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,true,fieldActive:true),new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,true,coreActive:true),
                new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,true,combatActive:true),new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,true,recoveryPending:true),
                new TrustQuestHandoverContext(run.RunId,H,d.HandoverSceneId,"owned",true,true,savePending:true)};
            foreach(var context in invalid)Check(!TrustQuestService.TryComplete(run,H1,context,run.TrustQuests.InventoryRevision,out _,out _)&&Json(run)==before,"Foreign or unsafe receiver mutated the run.");
        }
        static void CorruptCurrent()
        {
            var run=SharedReady(6);Complete(run,H1);Complete(run,I2);string valid=Json(run);
            var bad=Copy(run);Field(bad.TrustQuests.FindArrival(H1),"definitionHash",new string('0',64));Reject(JsonUtility.ToJson(bad),"Wrong definition accepted.");
            bad=Copy(run);var shared=bad.TrustQuests.FindCompletion(I2);Field(shared,"inventoryBefore",6);Field(shared,"inventoryAfter",2);
            foreach(var balance in bad.TrustQuests.Materials)if(balance.ResourceId==TrustQuestDefinitions.ResinLumpsId)Field(balance,"quantity",2);
            Reject(JsonUtility.ToJson(bad),"One stock6 was reused by two independent quest balances.");
            bad=Copy(run);Field(bad.TrustQuests.FindCompletion(I2),"inventoryRevision",bad.TrustQuests.FindCompletion(H1).InventoryRevision);Reject(JsonUtility.ToJson(bad),"Duplicate quantity revision accepted.");
            bad=Copy(run);Field(bad.TrustQuests.FindCompletion(I2),"quantityConsumed",3);Reject(JsonUtility.ToJson(bad),"Changed registered requirement accepted.");
            bad=Copy(run);Field(bad.TrustQuests.FindCompletion(I2),"questId","QUEST_OWNED_UNKNOWN");Reject(JsonUtility.ToJson(bad),"Unknown quest receipt accepted.");
            string fresh=Json(Fresh());string missing=Regex.Replace(fresh,"\\\"plannedExplorations\\\"\\s*:\\s*\\[\\]\\s*,?","");
            missing=Regex.Replace(missing,",\\s*}","}");Reject(missing,"Missing schema2 planned target field accepted.");
            Reject(Regex.Replace(valid,"\\\"saveVersion\\\"\\s*:\\s*23","\"saveVersion\":22"),"Save23 schema2 smuggled into22.");
        }
        static void Migrate22(string name,int frozenTotal)
        {
            byte[] original=File.ReadAllBytes(Path.Combine(fixtures,name));string text=Encoding.UTF8.GetString(original);
            Check(Regex.IsMatch(text,"\\\"saveVersion\\\"\\s*:\\s*22")&&!text.Contains("\"definitionHash\""),"Fixture is not genuine pre-v18 Save22.");
            var projection=JsonUtility.FromJson<RunState>(text);string playerBefore=JsonUtility.ToJson(projection.PlayerState),lifeBefore=JsonUtility.ToJson(projection.LifeProgress);
            string target=Path.Combine(evidence,"migrating-"+name);File.WriteAllBytes(target,original);
            Check(RunStateFileStore.TryLoad(target,out var loaded,out _)&&loaded.SaveVersion==23&&loaded.TrustQuests.SchemaVersion==2,"Genuine22 failed explicit migration.");
            Check(Convert.ToBase64String(File.ReadAllBytes(target))==Convert.ToBase64String(original),"Read-only22 load rewrote bytes.");
            Check(JsonUtility.ToJson(loaded.PlayerState)==playerBefore&&JsonUtility.ToJson(loaded.LifeProgress)==lifeBefore&&
                loaded.ProgressionProfileId==projection.ProgressionProfileId&&loaded.ProgressionDefinitionHash==projection.ProgressionDefinitionHash,"Migration reinterpreted player/frozen profile.");
            Check(loaded.TrustQuests.GetTrustStars(G)==projection.TrustQuests.GetTrustStars(G)&&loaded.TrustQuests.FindArrival(G2)==null&&loaded.TrustQuests.GetTrustStars(H)==0,"Migration inferred new quest/star.");
            Check(RunStateFileStore.TrySave(loaded,target,out _),"Migrated23 checkpoint failed.");bool exact=false;string backups=Path.Combine(evidence,"LegacySnapshots");
            if(Directory.Exists(backups))foreach(string file in Directory.GetFiles(backups))if(Convert.ToBase64String(File.ReadAllBytes(file))==Convert.ToBase64String(original))exact=true;
            Check(exact,"Original22 byte backup missing.");
            if(frozenTotal>0)ExecuteFrozen(loaded,frozenTotal);
            Check(Convert.ToBase64String(File.ReadAllBytes(Path.Combine(fixtures,name)))==Convert.ToBase64String(original),"Immutable genuine22 fixture changed.");
        }
        static void ExecuteFrozen(RunState loaded,int total)
        {
            Func<string,ActivityGrowthInput> resolve=id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),loaded.PlayerState.GrowthProfile);
            Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),loaded.PlayerState,catalog.IsKnownActivity,resolve,StatXpOverflowPolicy.Discard,loaded.LifeProgress,
                costs.CreatePolicy(),id=>costs.Resolve(catalog,id),out var life,out var reason),"Frozen restore: "+reason);
            var go=new GameObject("@owned/v18-frozen-lesson");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();
            try{
                Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",costs);Field(ui,"configuredResources",costs.CreatePolicy());Field(ui,"progression",life);Field(ui,"lifeRunState",loaded);Field(ui,"persistLifeProgress",false);
                string id="ACT_LEARN_COACHMAN_CART_ROUTE";Check(ui.IsActivityAvailable(id),"Confirmed historical course was blocked.");int gold=loaded.PlayerState.Gold;
                Check(ui.ApplySlotXp(0)&&life.Settlement.NextSlotIndex==1&&life.Settlement.Receipts[0].TotalAwardedXp==total&&gold-loaded.PlayerState.Gold==60,"Frozen20/40 XP or60G changed.");
                loaded.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);Copy(loaded);
            }finally{UnityEngine.Object.DestroyImmediate(go);}
        }
        static void CorruptOld22()
        {
            string text=File.ReadAllText(Path.Combine(fixtures,"genuine-v17-save22-gaius-completed.json"));
            string broken=Regex.Replace(text,"\\\"quantityConsumed\\\"\\s*:\\s*3","\"quantityConsumed\":0");Check(broken!=text,"Legacy corrupt fixture mutation did not apply.");Reject(broken,"Corrupt old22 consumed quantity was repaired during migration.");
            broken=Regex.Replace(text,"(\\\"trustQuests\\\"\\s*:\\s*\\{\\s*\\\"schemaVersion\\\"\\s*:\\s*)1","${1}2");Check(broken!=text,"Legacy schema mutation did not apply.");Reject(broken,"Old22 smuggled schema2.");
            broken=Regex.Replace(text,"\\\"definitionVersion\\\"\\s*:\\s*1","\"definitionVersion\":1,\"definitionHash\":\""+Def(G1).DefinitionHash+"\"");Reject(broken,"Old22 injected new definition metadata was accepted.");
        }
        static void MigrateActive22()
        {
            const string name="genuine-v17-save22-active-w1-combat.json";Migrate22(name,0);
            string original=File.ReadAllText(Path.Combine(fixtures,name));var before=JsonUtility.FromJson<RunState>(original).ExplorationProgress;
            Check(RunStateFileStore.TryLoad(Path.Combine(evidence,"migrating-"+name),out var run,out _),"Migrated W1 replay failed.");var after=run.ExplorationProgress;
            Check(after.RegionId=="W1"&&after.ResourceId==TrustQuestDefinitions.SoftDryGrassId&&after.ElapsedHours==before.ElapsedHours&&after.MovedTiles==before.MovedTiles&&after.CollectedQuantity==before.CollectedQuantity&&after.CurrentMargin==before.CurrentMargin&&after.InCombat,"Active W1 checkpoint was reinterpreted.");
            foreach(string field in new[]{"rngState","definitionJson","combatDecisions","combatAwaitingAdvance"}) {
                var member=typeof(ExplorationProgressState).GetField(field,Instance);object a=member.GetValue(before),b=member.GetValue(after);
                Check(ValueText(a)==ValueText(b),"Active W1 migration rerolled "+field);
            }
            Check(ExplorationSlotSession.RestoreCombat(run,out var battle,out _)&&battle!=null,"Migrated existing battle did not restore.");Copy(run);
        }
        static string ValueText(object value)
        {
            if(value==null)return "null";if(value is string||value.GetType().IsPrimitive)return value.ToString();
            if(value is IList list){var text=new StringBuilder();foreach(object item in list)text.Append(JsonUtility.ToJson(item)).Append('\n');return text.ToString();}
            return JsonUtility.ToJson(value);
        }
        static void CheckpointRetry()
        {
            var run=SharedReady(6);Complete(run,H1);string snapshot=Json(run);string target=Path.Combine(evidence,"owned-failing-save.json");File.WriteAllText(target,"{owned invalid prior file");
            Check(!RunStateFileStore.TrySave(run,target,out _)&&Json(run)==snapshot,"Failed disk checkpoint mutated the applied snapshot.");Complete(run,H1);Check(Json(run)==snapshot,"Retry of completed command repeated consume.");
            string clean=Path.Combine(evidence,"owned-clean-retry-"+Guid.NewGuid().ToString("N")+".json");Check(RunStateFileStore.TrySave(run,clean,out _),"Owned retry checkpoint failed.");
            Check(RunStateFileStore.TryLoad(clean,out var resumed,out _),"Owned retry load failed.");
            string before=Json(resumed);Complete(resumed,H1);Check(before==Json(resumed),"Disk replay repeated completed handover.");Complete(resumed,I2);Check(resumed.TrustQuests.GetQuantity(TrustQuestDefinitions.ResinLumpsId)==0,"Following real handover after retry failed.");
        }
        static void NaturalRegion(string region,int seed,int expectedQuantity)
        {
            var run=Fresh();Field(run,"runSeed",seed);
            var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,costs.CreatePolicy(),id=>costs.Resolve(catalog,id));
            for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,slot==0?ExplorationSlotSession.ActivityId:"ACT_REST_HOME",out _),"Region fixture plan failed.");
            run.SetLifeProgress(life.CaptureState(),0,false);Check(TrustQuestService.TrySetExplorationTarget(run,0,region,out _),"Unconfirmed region target could not be set.");
            string before=Json(run);Check(!TrustQuestService.TrySetExplorationTarget(run,0,"OWNED_UNKNOWN_REGION",out _)&&Json(run)==before,"Unregistered target changed plan.");
            Check(life.TryConfirmPlan(out _),"Region plan confirmation failed.");run.SetLifeProgress(life.CaptureState(),0,false);
            Check(!TrustQuestService.TrySetExplorationTarget(run,0,"W1",out _),"Confirmed target could change.");
            Check(ExplorationSlotSession.Begin(run,0,96,out var reason),"Region begin: "+reason);Check(run.ExplorationProgress.RegionId==region,"Begin used wrong target.");
            var right=Copy(run);int n=0;
            while(run.ExplorationProgress.IsActive&&n++<1000){
                Check(!run.ExplorationProgress.EncounterPending,"Expected deterministic no-encounter fixture changed.");
                Check(ExplorationSlotSession.Advance(run,out _)&&ExplorationSlotSession.Advance(right,out _),"Natural region advance failed.");
                Check(JsonUtility.ToJson(run.ExplorationProgress)==JsonUtility.ToJson(right.ExplorationProgress),"Saved region state changed RNG/time/collection.");
                if(run.ExplorationProgress.MovedTiles<=run.ExplorationProgress.TargetEntryDistance)Check(run.ExplorationProgress.CollectedQuantity==0,"Collected target resource before entering the target region.");
                if(n==80||n==160)right=Copy(right);
            }
            var state=run.ExplorationProgress;
            Check(n<1000&&state.IsFinished&&state.ElapsedHours==96&&state.MovedTiles==325&&state.CampCount==3&&state.CollectedQuantity==expectedQuantity&&state.EncounterCount==0,"Natural regional fixture differs from independent candidate.");
            Check(ExplorationSlotSession.TryGetRegion(region,out var definition)&&state.ResourceId==definition.ResourceId&&state.ResourceName==definition.ResourceName&&state.Unit==definition.Unit,"Region resource binding changed.");
            Check(run.TrustQuests.GetQuantity(state.ResourceId)==0&&run.TrustQuests.Pickups.Count==0,"Engine granted shared stock outside the owner transaction.");
            Copy(run);
        }
        static void OwnerExploration()
        {
            var run=Fresh();Field(run,"runSeed",3);
            var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,costs.CreatePolicy(),id=>costs.Resolve(catalog,id));
            for(int n=0;n<4;n++)Check(life.Plan.TrySetSlot(n,n==0?ExplorationSlotSession.ActivityId:"ACT_REST_HOME",out _),"Owner region slot fixture failed.");
            run.SetLifeProgress(life.CaptureState(),0,false);Check(TrustQuestService.TrySetExplorationTarget(run,0,"E2",out _)&&life.TryConfirmPlan(out _),"Owner E2 confirmation failed.");
            run.SetLifeProgress(life.CaptureState(),0,false);Check(ExplorationSlotSession.Begin(run,0,96,out _),"Owner E2 begin failed.");
            var go=new GameObject("@owned/v18-region-owner");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();
            try{
                Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",costs);Field(ui,"configuredResources",costs.CreatePolicy());Field(ui,"progression",life);Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",false);Field(ui,"currentScreen",PlanScreen.Exploration);
                int guard=1000;while(run.ExplorationProgress.IsActive&&--guard>0)Check(ui.AdvanceExplorationActivity(),"Actual owner step failed.");
                int quantity=run.TrustQuests.GetQuantity(TrustQuestDefinitions.ResinLumpsId);Check(guard>0&&quantity==6&&run.ExplorationProgress.CollectedQuantity==6&&run.TrustQuests.Pickups.Count==3,"Owner did not credit regional resin exactly once.");
                Check(ui.FinishExplorationActivity()&&run.ExplorationProgress.IsSettled&&life.Settlement.Receipts[0].TotalAwardedXp==24,"Actual owner did not settle regional exploration24XP.");
                string before=Json(run);Check(!ui.FinishExplorationActivity()&&Json(run)==before,"Duplicate finish repeated owner loot/XP.");Copy(run);
            }finally{UnityEngine.Object.DestroyImmediate(go);}
        }
        static void PreviousRegressions()
        {
            Type type=typeof(ProgressionProfileAudit);string prior=Path.Combine(evidence,"PreviousProfile34");Directory.CreateDirectory(prior);
            type.GetField("project",Static).SetValue(null,project);type.GetField("evidence",Static).SetValue(null,prior);type.GetField("catalog",Static).SetValue(null,catalog);type.GetField("resources",Static).SetValue(null,costs);type.GetField("assertions",Static).SetValue(null,0);
            var list=(IList)type.GetField("cases",Static).GetValue(null);list.Clear();MethodInfo add=type.GetMethod("Case",Static);
            string[] names={"CurveBoundaries","LegacyProgress","FreshBinding","FreshEvidenceGuards","CatalogRewards","MixedCap","StrictProfiles","Genuine21","DiskFailurePreservation","PartialWage","GuideGrant"};
            foreach(string name in names){string captured=name;add.Invoke(null,new object[]{"v17_"+captured,(Action)(()=>type.GetMethod(captured,Static).Invoke(null,null))});}
            foreach(var tuple in new[]{Tuple.Create(ProgressionProfiles.Legacy,StatXpOverflowPolicy.RequireDecision),Tuple.Create(ProgressionProfiles.Legacy,StatXpOverflowPolicy.Discard),Tuple.Create(ProgressionProfiles.Current,StatXpOverflowPolicy.Discard)}){
                var captured=tuple;add.Invoke(null,new object[]{"v17_policy_"+captured.Item1.Id+"_"+captured.Item2,(Action)(()=>type.GetMethod("PolicyResume",Static).Invoke(null,new object[]{captured.Item1,captured.Item2}))});}
            type.GetMethod("RunPreviousRegressions",Static).Invoke(null,null);
            var copied=new List<CaseResult>();int failed=0;foreach(object result in list){var t=result.GetType();var item=new CaseResult{name=(string)t.GetField("name").GetValue(result),failure=(string)t.GetField("failure").GetValue(result),passed=(bool)t.GetField("passed").GetValue(result),assertions=(int)t.GetField("assertions").GetValue(result)};copied.Add(item);if(!item.passed)failed++;}
            previousAssertions=(int)type.GetField("assertions",Static).GetValue(null);
            File.WriteAllText(Path.Combine(evidence,"previous-profile34-audit.json"),JsonUtility.ToJson(new PriorReport{status=failed==0?"PASS":"FAIL",saveVersion=RunState.CurrentSaveVersion,
                assertions=previousAssertions,passed=copied.Count-failed,failed=failed,cases=copied.ToArray(),scope="Same14 profile methods +18 prior quest methods +foundation and adapter groups. Only explicit clone audit schema-number expectations adapted; genuine old files unchanged."},true));
            Check(copied.Count==34&&failed==0,"Previous34 regression groups failed; inspect previous-profile34-audit.json.");
        }
    }
}
#endif
