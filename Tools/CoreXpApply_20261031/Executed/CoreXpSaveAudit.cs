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
    public static class CoreXpSaveAudit
    {
        const string Review="D:/unity/project/UDT3/Review/core_xp_apply_20261031";
        [Serializable] sealed class Report {public string status="RUNNING",failure;public int checks,rejectedPayloads,legacyCases;public bool migrationWithoutBackfill,oldActiveZero,newEntryAfterMigration,capDiscard,samePlayerRollback,saveFailureRetry,nextHalfHandoff,ownerSaveAccess;}
        static Report report;static ActivityPlanCatalog catalog;static LifeResourceDefinition resources;static LifeCalendar calendar;
        static void Need(bool v,string s){report.checks++;if(!v)throw new InvalidOperationException(s);}
        public static void Execute()
        {
            report=new Report();int exit=1;
            try
            {
                Need(Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets","Owned clone required");
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
                string original=File.ReadAllText(Review+"/pending-reward-fixture.json");var run=Read(original);
                Need(run.SaveVersion==25&&run.CoreXpRewards.PendingPresentation?.TotalXp==24,"Actual C02 BASIC reward fixture required");
                Need(CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out var baseline,out var reason),"Core baseline "+reason);
                Need(baseline!=null&&Restore(run,run.LifeProgress,baseline,out _,out reason),"Applied life restore "+reason);
                var clone=Read(original);
                Need(!baseline.IsApplicableTo(clone.PlayerState,clone.LifeProgress.Settlement),"Baseline crossed runtime owner");
                Need(!Restore(run,run.LifeProgress,null,out _,out reason),"Unreconciled external XP unexpectedly restored");
                foreach(string bad in new[]{
                    Remove(original,"coreXpRewards"),Replace(original,"coreXpRewards","null"),
                    original.Replace("\"totalXp\":24","\"totalXp\":25").Replace("\"totalXp\": 24","\"totalXp\": 25"),
                    original.Replace("\"feedbackAcknowledged\":false", "\"feedbackAcknowledged\":0").Replace("\"feedbackAcknowledged\": false", "\"feedbackAcknowledged\": 0"),
                    original.Replace("\"awardedXp\":12", "\"awardedXp\":2147483648").Replace("\"awardedXp\": 12", "\"awardedXp\": 2147483648"),
                    Replace(original,"saveVersion","24")})
                {Need(bad!=original,"Corruption fixture made no change");Reject(bad);}
                string ledger=Value(original,"coreXpRewards"),receipts=Value(ledger,"receipts");
                string only=receipts.Substring(1,receipts.Length-2);
                Reject(Replace(original,"coreXpRewards",Replace(ledger,"receipts","["+only+","+only+"]")));
                Reject(Replace(original,"coreXpRewards",Replace(ledger,"schemaVersion","2")));
                Reject(Replace(original,"coreXpRewards",Remove(ledger,"ownedFullAlphaEnabled")));
                Reject(Replace(original,"coreXpRewards",ledger.Substring(0,ledger.Length-1)+",\"schemaVersion\":1}"));

                // A new acknowledged plan may use the post-Core player, without rewriting the old life ledger.
                Need(CoreXpRewardService.TryAcknowledge(run,"EV_CORE_C02",out reason),"ACK "+reason);
                run.SetLifeProgress(run.LifeProgress,run.HalfMonthIndex,false);
                HalfMonthXpProgression life=null;Need(CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out baseline,out reason)&&Restore(run,run.LifeProgress,baseline,out life,out reason),"ACK life restore "+reason);
                Need(life.TryStartNextPlan(life.Plan,out _),"Next plan blocked after ACK");var next=life.CaptureState();
                Need(CoreXpPlanBaseline.TryCreate(run,next,run.PlayerState,out var nextBaseline,out reason)&&nextBaseline==null,"Narrow next-half handoff "+reason);
                Need(Restore(run,next,nextBaseline,out _,out reason),"New plan with paid Core stats "+reason);
                run.SetLifeProgress(next,next.HalfMonthOffset,false);RoundTrip(run);report.nextHalfHandoff=true;

                // Genuine pre-feature UI save, before any numeric Core reward existed.
                var legacy=Read(File.ReadAllText("D:/unity/project/UDT3/Review/energy_balance_apply_20261031/actual-tutorial-seed.json"));
                Need(legacy.SaveVersion==25&&legacy.CoreXpRewards.Receipts.Count==0,"Save24 upgraded without invented rewards");report.legacyCases++;
                Need(CoreXpRewardService.TryEnableOwnedFullAlpha(legacy,out reason),"Enable migrated current-profile owner "+reason);
                Need(!legacy.CoreXpRewards.LegacyExcludedEventIds.Contains("EV_CORE_C01"),"Clean default C01 was treated as already entered");
                report.migrationWithoutBackfill=true;report.newEntryAfterMigration=true;

                // Reconstruct an old no-XP completion with the exact pre-Core stat snapshot.
                var legacyCompleted=Read(original);var issued=legacyCompleted.CoreXpRewards.Receipts[0];
                foreach(var stat in issued.StatChanges) SetStat(legacyCompleted.PlayerState,stat.StatId,stat.BeforeValue,stat.BeforeXp);
                string completionOld=LegacyJson(legacyCompleted);var oldCompleted=Read(completionOld);report.legacyCases++;
                Need(oldCompleted.CoreXpRewards.Receipts.Count==0&&oldCompleted.CoreXpRewards.LegacyExcludedEventIds.Contains("EV_CORE_C02"),"Legacy completion was backfilled");
                Need(CoreXpRewardService.TryEnableOwnedFullAlpha(oldCompleted,out reason),"Enable old completion "+reason);
                Need(CoreXpRewardService.TryPrepareCompletion(oldCompleted,Definition("EV_CORE_C02"),out var noReward,out reason),"Legacy completion no-op "+reason);

                EntryAndCapCases();SaveRetry(original);Need(CoreXpAtomicityAudit.Run()>0,"Real apply/rollback audit");report.samePlayerRollback=true;BirthdaySave25RegressionAudit.Execute();report.status="PASS";exit=0;
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);}
            finally{File.WriteAllText(Review+"/save-audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}
        }
        static void EntryAndCapCases()
        {
            var def=Definition("EV_CORE_C02");var run=Fresh(def,100,out var life);
            var holder=new GameObject("Core XP save fixture");holder.SetActive(false);
            try
            {
                var runner=holder.AddComponent<CoreEventRunner>();
                Need(runner.TryInitializeOwnedSession(def,run,false,(s,r)=>true,out var reason),"Cap entry "+reason);
                run.SetLifeProgress(life.CaptureState(),0,true);
                string entryJson=Json(run);File.WriteAllText(Review+"/frozen-entry-fixture.json",entryJson);
                var restored=Read(entryJson);
                Need(!CoreXpRewardService.TryPrepareCompletion(restored,def,out _,out reason)&&reason.IndexOf("author",StringComparison.OrdinalIgnoreCase)>=0,"Raw restore authorized a new reward: "+reason);
                string oldEntry=LegacyJson(run);var old=Read(oldEntry);report.legacyCases++;
                Need(CoreXpRewardService.TryEnableOwnedFullAlpha(old,out reason)&&old.CoreXpRewards.LegacyExcludedEventIds.Contains(def.EventId.Value),"Old in-progress Core lost its zero policy");report.oldActiveZero=true;

                // Actual general runner gates with a synthetic cap100 player; no authored outcome is skipped.
                for(int guard=0;guard<80;guard++)
                {
                    var node=def.FindNode(run.CurrentNodeId.Value);Need(node!=null,"Cap current node");
                    if(node.NodeType.Value==CoreNodeTypeIds.Complete)break;
                    string type=node.NodeType.Value;
                    if(type==CoreNodeTypeIds.ResponsibilityChoice)Need(runner.SelectResponsibilityBranch("A"),"Cap responsibility");
                    else if(type==CoreNodeTypeIds.StyleChoice)Need(runner.SelectStyleOption(true),"Cap style");
                    else if(CoreNodeTypeIds.RequiresStatResolution(type))Need(runner.TakeCurrentStatGateOption(),"Cap stat action");
                    else Need(runner.AdvanceToNextNode(),"Cap advance");
                }
                Need(run.EventStates.IsCompleted(def.EventId.Value),"Cap Core incomplete");var reward=run.CoreXpRewards.Find(def.EventId.Value);
                Need(reward!=null&&reward.TotalXp==30&&reward.StatChanges.Sum(x=>x.DiscardedXp)==30,"Cap overflow not fully discarded");
                Need(reward.StatChanges.All(x=>x.BeforeValue==100&&x.AfterValue==100&&x.BeforeXp==0&&x.AfterXp==0),"Cap grants changed or redirected a stat");RoundTrip(run);report.capDiscard=true;
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);}
        }
        static void SaveRetry(string source)
        {
            var run=Read(source);var def=Definition("EV_CORE_C02");string before=Json(run);
            string directory=Path.Combine(Application.temporaryCachePath,"UDT3_CoreXpSaveAudit",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);string blocker=Path.Combine(directory,"blocked");File.WriteAllText(blocker,"owned audit fixture");
            string target=Path.Combine(blocker,"slot.json");int writes=0;bool saved=false;
            var holder=new GameObject("Core completion retry fixture");holder.SetActive(false);
            try
            {
                var runner=holder.AddComponent<CoreEventRunner>();
                Need(runner.TryInitializeOwnedSession(def,run,true,(s,r)=>{writes++;saved=RunStateFileStore.TrySave(s,target,out _);return saved;},out var reason),"Retry owned resume "+reason);
                Need(CoreCompletionPayloadResolver.TryResolve(def,run,out var result,out var variant,out var tags,out var reveals,out var operation,out var npc,out var tag,out reason),"Retry payload "+reason);
                runner.TryCommitCurrentEventCompletion(result,variant,tags,reveals,operation,npc,tag,out _);
                Need(writes==1&&!saved&&Json(run)==before,"Failed disk checkpoint changed or lost paid state");
                File.Delete(blocker);Directory.CreateDirectory(blocker);
                runner.TryCommitCurrentEventCompletion(result,variant,tags,reveals,operation,npc,tag,out _);
                Need(writes==2&&saved&&Json(run)==before&&run.CoreXpRewards.Receipts.Count==1,"Retry repaid or changed the Core");
                Need(RunStateFileStore.TryLoad(target,out var disk,out _)&&disk.CoreXpRewards.Receipts.Count==1,"Retry disk reward restore");report.saveFailureRetry=true;
            }
            finally{UnityEngine.Object.DestroyImmediate(holder);foreach(var file in Directory.GetFiles(directory,"*",SearchOption.AllDirectories))File.Delete(file);foreach(var d in Directory.GetDirectories(directory).OrderByDescending(x=>x.Length))Directory.Delete(d,false);Directory.Delete(directory,false);}
        }
        static RunState Fresh(CoreEventDefinition def,int statValue,out HalfMonthXpProgression life)
        {
            var player=PlayerState.CreateLifeInitialState(1000);var run=RunState.CreateDebugInitialState(def.EventId.Value,def.OpeningNodeId.Value,player);
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Current profile");foreach(var stat in player.Stats)SetStat(player,stat.StatId.Value,statValue,0);
            life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,"ACT_TRAIN_SELF_STAMINA_BASIC",out _),"Fresh life draft");Need(life.TryConfirmPlan(out _),"Fresh life confirm");for(int i=0;i<4;i++)Need(life.TryApplySlot(life.Plan,i,out _,out _),"Fresh life apply");
            run.SetLifeProgress(life.CaptureState(),0,false);Need(CoreXpRewardService.TryEnableOwnedFullAlpha(run,out _),"Fresh Core opt-in");return run;
        }
        static CoreEventDefinition Definition(string id)=>AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/"+id.Replace("EV_CORE_","")+"_Phase7.asset");
        static bool Restore(RunState run,LifeProgressState state,CoreXpPlanBaseline baseline,out HalfMonthXpProgression life,out string reason)=>HalfMonthXpProgression.TryRestore(calendar,run.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,state,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out life,out reason,true,baseline);
        static void SetStat(PlayerState player,string id,int value,int xp){var stat=player.Stats.First(x=>x.StatId.Value==id);JsonUtility.FromJsonOverwrite("{\"value\":"+value+",\"xp\":"+xp+"}",stat);}
        static string Json(RunState run){Need(RunStateJsonSerializer.TrySerialize(run,out var json),"Serialize valid fixture");return json;}
        static RunState Read(string json){Need(RunStateJsonSerializer.TryDeserialize(json,out var run)&&run.TryUpgradeLegacyVersion(),"Read/upgrade valid fixture");return run;}
        static void RoundTrip(RunState run){var copy=Read(Json(run));Need(CoreXpPlanBaseline.TryCreate(copy,copy.LifeProgress,copy.PlayerState,out var baseline,out var reason)&&Restore(copy,copy.LifeProgress,baseline,out _,out reason),"Round-trip life "+reason);}
        static void Reject(string json){Need(!RunStateJsonSerializer.TryDeserialize(json,out var run)||!run.TryUpgradeLegacyVersion(),"Malformed Core payload accepted");report.rejectedPayloads++;}
        static string LegacyJson(RunState run)=>Replace(Remove(JsonUtility.ToJson(run),"coreXpRewards"),"saveVersion","24");
        static string Value(string json,string key){Bounds(json,key,out _,out int valueStart,out int end);return json.Substring(valueStart,end-valueStart);}
        static string Replace(string json,string key,string value){Bounds(json,key,out _,out int start,out int end);return json.Substring(0,start)+value+json.Substring(end);}
        static string Remove(string json,string key){Bounds(json,key,out int start,out _,out int end);while(end<json.Length&&char.IsWhiteSpace(json[end]))end++;if(end<json.Length&&json[end]==',')end++;else{int p=start-1;while(p>=0&&char.IsWhiteSpace(json[p]))p--;if(p>=0&&json[p]==',')start=p;}return json.Substring(0,start)+json.Substring(end);}
        static void Bounds(string json,string key,out int start,out int valueStart,out int end)
        {
            string token="\""+key+"\"";start=json.IndexOf(token,StringComparison.Ordinal);if(start<0)throw new InvalidOperationException("Missing fixture field "+key);
            valueStart=json.IndexOf(':',start)+1;while(char.IsWhiteSpace(json[valueStart]))valueStart++;end=valueStart;bool quoted=false,escape=false;int level=0;
            for(;end<json.Length;end++){char c=json[end];if(quoted){if(escape)escape=false;else if(c=='\\')escape=true;else if(c=='\"')quoted=false;continue;}if(c=='\"'){quoted=true;continue;}if(c=='{'||c=='['){level++;continue;}if(c=='}'||c==']'){if(level==0)break;level--;if(level==0){end++;break;}continue;}if(c==','&&level==0)break;}
        }
    }
}
#endif
