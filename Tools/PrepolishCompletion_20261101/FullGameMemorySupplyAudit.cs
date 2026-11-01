#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class FullGameMemorySupplyAudit
    {
        const string Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        const string Root="D:/Temp/UDT3TrustQuestAudit_20261020/Assets";
        [Serializable]sealed class Row {public string name,cardId,detail;public int count;public bool roundTrip,passed;}
        [Serializable]sealed class Report
        {
            public string status="RUNNING",failure;
            public int checks,rejected;
            public bool ownerSaveAccess,productionWritten,physicalUiExecuted;
            public string scope="Owned synthetic initial levels/gold/affinity with actual paid life inputs, source receipts, history, claim APIs and memory APIs. Availability/scene UI/natural frequencies are not claimed.";
            public List<Row> cases=new List<Row>();
        }
        [Serializable]sealed class OverrideEvidence{public string completionEvidenceId;}
        static Report report;static ActivityPlanCatalog catalog;static LifeResourceDefinition resources;
        static void Need(bool v,string why){report.checks++;if(!v)throw new InvalidOperationException(why);}
        public static void Execute()
        {
            report=new Report();int exit=1;
            try
            {
                Need(Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Application.dataPath.Replace('\\','/')==Root,"Owned audit clone required");
                Directory.CreateDirectory(Review);
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                Need(catalog!=null&&resources!=null,"Actual activity/resource assets missing");
                Need(FullGameMemorySupply.CardIds.Count==22,"NPC13 and ability9 definitions required");
                NpcCases();AbilityCases();PriorityAndUnknownHistory();ExportUiFixtures();report.status="PASS";exit=0;
            }
            catch(Exception e){report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);}
            finally{File.WriteAllText(Review+"/memory-supply-api-audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}
        }
        static RunState Fresh(int level=20)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(10000));
            Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Bind current growth profile");
            foreach(var stat in run.PlayerState.Stats)JsonUtility.FromJsonOverwrite("{\"value\":"+level+",\"xp\":0}",stat);
            var life=Life(run);run.SetLifeProgress(life.CaptureState(),0,false);return run;
        }
        static HalfMonthXpProgression Life(RunState run)=>new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
            id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),StatXpOverflowPolicy.Discard,
            resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
        static void MeetTo100(RunState run,string npc,string source)
        {
            Need(TrustQuestService.TryRecordUnscheduledAffinity(run,npc,99,"AUDIT_FIRST:"+npc,out var first,out var why),"Actual99 affinity: "+why);
            Need(first.AffinityAfter==99&&run.TrustQuests.FindMemoryClaim(npc)==null,"Premature NPC claim");
            Need(TrustQuestService.TryRecordUnscheduledAffinity(run,npc,1,source,out var final,out why),"Actual100 affinity: "+why);
            Need(final.AffinityAfter==100&&run.TrustQuests.FindMemoryClaim(npc)!=null,"Actual100 did not vest claim");
        }
        static string Save(RunState run)
        {
            Need(FullGameMemorySupply.ValidateState(run,out var why),"Memory source state: "+why);
            Need(RunStateJsonSerializer.TrySerialize(run,out var json),"Memory whole-run serialize");
            Need(FullGameMemorySupply.ValidateRaw(json,run,out why),"Memory raw fields: "+why);return json;
        }
        static RunState Restart(RunState run,out HalfMonthXpProgression life)
        {
            string player=JsonUtility.ToJson(run.PlayerState),cards=JsonUtility.ToJson(run.MemoryCards);
            string json=Save(run);Need(RunStateJsonSerializer.TryDeserialize(json,out var copy)&&copy.TryUpgradeLegacyVersion(),"Memory whole-run decode/upgrade");
            Need(FullGameMemorySupply.ValidateRaw(json,copy,out var why),"Memory post-restart raw evidence: "+why);
            Need(player==JsonUtility.ToJson(copy.PlayerState)&&cards==JsonUtility.ToJson(copy.MemoryCards),"Memory restart changed player/first imprint/equipment");
            Need(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),copy.PlayerState,catalog.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),copy.ProgressionProfile),StatXpOverflowPolicy.Discard,
                copy.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out life,out why),"Memory life restore: "+why);
            return copy;
        }
        static void NpcCases()
        {
            var run=Fresh();MeetTo100(run,"NPC_HERBALIST","AUDIT_SHARED_BIRTHDAY");MeetTo100(run,"NPC_BLACKSMITH","AUDIT_SHARED_BIRTHDAY");
            var first=FullGameMemorySupply.GetNextNpcBeat(run);Need(first!=null,"First shared-source NPC beat missing");
            Need(FullGameMemorySupply.TryCompleteNpcBeat(run,first.ClaimId,out var a,out var why),"First shared NPC capture: "+why);
            run=Restart(run,out _);var second=FullGameMemorySupply.GetNextNpcBeat(run);
            Need(second!=null&&second.ClaimId!=first.ClaimId,"Second shared-source claim was lost/blocked");
            Need(FullGameMemorySupply.TryCompleteNpcBeat(run,second.ClaimId,out var b,out why),"Second shared NPC capture: "+why);
            Need(a.SceneOccurrenceId!=b.SceneOccurrenceId&&run.MemoryCards.Entries.Count==2,"Two actual NPC memory beats collided");
            Need(run.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"NPC acquisition auto-equipped a card");
            string before=JsonUtility.ToJson(run.MemoryCards);
            Need(FullGameMemorySupply.TryCompleteNpcBeat(run,first.ClaimId,out _,out why)&&before==JsonUtility.ToJson(run.MemoryCards),"NPC retry duplicated/rewrote first imprint");
            Need(FullGameMemorySupply.GetNextNpcBeat(run)==null,"Already acquired NPC stayed pending in presentation");
            run=Restart(run,out _);report.cases.Add(new Row{name="same-birthday-two-vested-claims",count=2,passed=true,roundTrip=true,detail="Separate NPC_MEMORY_BEAT per actual vested claim. No extra Trust requirement, draw or auto-equip."});

            var all=Fresh();
            foreach(string npc in new[]{"NPC_CHIEF","NPC_HERBALIST","NPC_GUARD","NPC_SCRIBE","NPC_STOREKEEPER","NPC_MERCHANT","NPC_INNKEEPER","NPC_BLACKSMITH","NPC_TAILOR","NPC_INSTRUCTOR","NPC_HUNTER","NPC_MUSICIAN","NPC_COACHMAN"})
                MeetTo100(all,npc,"AUDIT_ACTUAL_100:"+npc);
            for(int i=0;i<13;i++)
            {
                var beat=FullGameMemorySupply.GetNextNpcBeat(all);Need(beat!=null,"NPC13 claim supply ended early");
                Need(!string.IsNullOrWhiteSpace(beat.Title)&&!string.IsNullOrWhiteSpace(beat.Body),"Empty required NPC memory scene");
                Need(FullGameMemorySupply.TryCompleteNpcBeat(all,beat.ClaimId,out var memory,out why)&&memory.Imprint.Total==5,"NPC authored5 capture: "+why);
                Need(MemoryCardLibrary.Artwork(memory.CardId)!=null,"NPC activity illustration/card image missing");
                all=Restart(all,out _);
            }
            Need(all.MemoryCards.Entries.Count==13&&FullGameMemorySupply.GetNextNpcBeat(all)==null,"NPC13 supply is not exactly once");
            Need(all.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"NPC13 acquisition auto-equipped");
            for(int i=0;i<8;i++)Need(all.MemoryCards.TryToggle(all.MemoryCards.Entries[i].CardId),"Manual equipment0→8 failed");
            Need(!all.MemoryCards.TryToggle(all.MemoryCards.Entries[8].CardId),"Ninth equipped card accepted");
            Need(all.MemoryCards.TryToggle(all.MemoryCards.Entries[0].CardId)&&all.MemoryCards.TryToggle(all.MemoryCards.Entries[8].CardId),"Manual swap failed");
            Restart(all,out _);
            string json=Save(all);Reject(ReplaceField(json,"saveVersion","25"),"New memory supply hidden under Save25");
            report.cases.Add(new Row{name="npc13-claimed-restarted-and-manual-equipment",count=13,passed=true,roundTrip=true});
            var returnDay=MemoryCardLibrary.Find("CARD_PROLOGUE_RETURN_DAY");
            Need(returnDay!=null&&returnDay.Routes.Count==1&&returnDay.Routes[0].Imprint.Execution==2&&returnDay.Routes[0].Imprint.Insight==2&&
                returnDay.Routes[0].Imprint.Connection==2&&returnDay.Routes[0].Policy==MemoryImprintPolicy.CommemorativeEqualSix,"ReturnDay222 changed");
        }
        static void SetRepeatedPlan(RunState run,HalfMonthXpProgression life,string activity)
        {
            for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,i==3&&resources.Resolve(catalog,activity).EnergyCost*4>run.PlayerState.EnergyBudgetCurrent?"ACT_REST_HOME":activity,out _),"Set actual repeated source");
            Need(life.TryConfirmPlan(out _),"Confirm actual repeated source");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        }
        static void Pay(RunState run,HalfMonthXpProgression life,int slot)
        {Need(life.TryApplySlot(life.Plan,slot,out _,out _),"Pay source activity");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
        static void AbilityCases()
        {
            var sources=new[]{"ACT_TRAIN_SELF_STAMINA_BASIC","ACT_TRAIN_SELF_KNOWLEDGE_BASIC","ACT_TRAIN_SELF_AGILITY_BASIC",
                "ACT_TRAIN_SELF_CRAFT_BASIC","ACT_TRAIN_SELF_OBSERVATION_BASIC","ACT_TRAIN_SELF_EMPATHY_BASIC",
                "ACT_REST_FRIEND_URIYA","ACT_TRAIN_SELF_CREATIVITY_BASIC","ACT_WORK_MERCHANT_STALL_ASSIST"};
            for(int n=0;n<sources.Length;n++)
            {
                var run=Fresh();var life=Life(run);SetRepeatedPlan(run,life,sources[n]);
                Need(!FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,0,out _,out _,out _),"Stat20 without actual paid activity granted memory");
                for(int slot=0;slot<3;slot++)
                {
                    Pay(run,life,slot);bool captured=FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,slot,out var beat,out var card,out var why);
                    if(slot<2)Need(!captured&&run.MemoryCards.Entries.Count==0,"Ability card ignored actual occurrence minimum");
                    else
                    {
                        Need(captured&&beat!=null&&card!=null&&card.Imprint.Total==5,"Actual third meaningful completion did not capture: "+why);
                        Need(MemoryCardLibrary.Artwork(card.CardId)!=null,"Ability reused activity image missing");
                        Need(!FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,slot,out _,out _,out _)&&run.MemoryCards.Entries.Count==1,"Ability same-slot retry duplicated card");
                        Need(run.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"Ability card auto-equipped");
                        run=Restart(run,out life);
                        report.cases.Add(new Row{name="actual-ability-source-"+sources[n],cardId=card.CardId,count=1,passed=true,roundTrip=true});
                    }
                }
                Pay(run,life,3);Need(life.TryStartNextPlan(life.Plan,out _),"Ability history next-half transition");
                run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);run=Restart(run,out life);
                Need(run.MemoryCards.Entries.Count==1,"Ability first imprint lost after history rollover");
                string original=JsonUtility.ToJson(run.MemoryCards.Entries[0]);string evidence=run.MemoryCards.Entries[0].CompletionEvidenceId;
                string prefix="MEMORY_SUPPLY_V1|",decoded=Encoding.UTF8.GetString(Convert.FromBase64String(evidence.Substring(prefix.Length)));
                foreach(string corrupt in new[]{ReplaceField(decoded,"observedCount","2"),ReplaceField(decoded,"ruleHash","\"wrong\""),
                    RemoveField(decoded,"knownFromOffset"),decoded.Substring(0,decoded.Length-1)+",\"observedCount\":3}"})
                {
                    string changed=prefix+Convert.ToBase64String(Encoding.UTF8.GetBytes(corrupt));
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new OverrideEvidence{completionEvidenceId=changed}),run.MemoryCards.Entries[0]);
                    Need(!FullGameMemorySupply.ValidateState(run,out _),"Malformed frozen ability evidence accepted");
                    Need(!RunStateJsonSerializer.TrySerialize(run,out _),"Serializer omitted supply evidence validation");
                    Reject(JsonUtility.ToJson(run),"Malformed ability source raw checkpoint");
                    JsonUtility.FromJsonOverwrite(original,run.MemoryCards.Entries[0]);
                }
                Restart(run,out _);
            }
        }
        static void PriorityAndUnknownHistory()
        {
            var run=Fresh();var life=Life(run);SetRepeatedPlan(run,life,"ACT_TRAIN_SELF_STAMINA_BASIC");
            for(int slot=0;slot<3;slot++)Pay(run,life,slot);
            MeetTo100(run,"NPC_HUNTER","AUDIT_SIGNATURE_PRIORITY");
            Need(!FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,2,out _,out _,out _)&&run.MemoryCards.Entries.Count==0,"Ability captured before pending NPC signature");
            var npc=FullGameMemorySupply.GetNextNpcBeat(run);Need(npc!=null&&FullGameMemorySupply.TryCompleteNpcBeat(run,npc.ClaimId,out _,out _),"Signature capture");
            // Root native UI ends this boundary after the NPC beat. A later, new paid activity is another opportunity.
            Pay(run,life,3);Need(FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(run,catalog,3,out _,out _,out _),"Skipped ability did not remain eligible at next actual performance");
            Restart(run,out _);report.cases.Add(new Row{name="signature-before-qualified-and-next-performance",count=2,passed=true,roundTrip=true});
            var low=Fresh(10);var lowLife=Life(low);SetRepeatedPlan(low,lowLife,"ACT_TRAIN_SELF_STAMINA_BASIC");
            for(int slot=0;slot<3;slot++)Pay(low,lowLife,slot);
            Need(!FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(low,catalog,2,out _,out _,out _)&&low.MemoryCards.Entries.Count==0,"Only repetition without qualified actual entry stat granted card");
            report.cases.Add(new Row{name="repetition-without-qualified-use-is-not-enough",count=0,passed=true});
        }
        static void ExportUiFixtures()
        {
            string folder=Review+"/memory-ui-fixtures";Directory.CreateDirectory(folder);
            var npc=Fresh();var npcLife=Life(npc);SetRepeatedPlan(npc,npcLife,"ACT_TRAIN_SELF_STAMINA_BASIC");
            for(int i=0;i<3;i++)Pay(npc,npcLife,i);
            MeetTo100(npc,"NPC_HERBALIST","AUDIT_UI_SHARED_SOURCE");MeetTo100(npc,"NPC_BLACKSMITH","AUDIT_UI_SHARED_SOURCE");
            foreach(var gain in npc.TrustQuests.AffinityGains.Where(x=>x.ActualDelta>0&&!x.FeedbackAcknowledged).ToArray())
                Need(TrustQuestService.TryAcknowledgeAffinity(npc,gain.ReceiptId,out _),"UI fixture actual affinity feedback ACK");
            Need(npc.MemoryCards.Entries.Count==0&&FullGameMemorySupply.GetNextNpcBeat(npc)!=null,"NPC UI before-scene fixture");
            File.WriteAllText(folder+"/npc-before.json",Save(npc));
            var ability=Fresh();var abilityLife=Life(ability);SetRepeatedPlan(ability,abilityLife,"ACT_TRAIN_SELF_STAMINA_BASIC");
            for(int i=0;i<4;i++)Pay(ability,abilityLife,i);
            File.WriteAllText(folder+"/ability-before.json",Save(ability));
            Need(FullGameMemorySupply.TryCaptureAbilityForCompletedSlot(ability,catalog,3,out var beat,out var memory,out var reason),"UI fixture actual ability capture: "+reason);
            Need(memory!=null&&ability.MemoryCards.Entries.Count==1,"Ability after-capture UI fixture");
            File.WriteAllText(folder+"/ability-after.json",Save(ability));
            File.WriteAllText(folder+"/scope.txt","Synthetic initial20/Gold10000 and actual99+1 affinity fixture; actual production paid inputs/receipts, current-profile serialization and vested NPC claims. NPC two claims share a real service source ID; no natural frequency, unlock, onboarding or Owner-play claim. Ability before/after differ only by actual supply capture; Native UI uses before for real QueueResultProgress acquisition and after as expected-card evidence.");
        }
        static void Reject(string json,string why)
        {Need(!RunStateJsonSerializer.TryDeserialize(json,out var copy)||!copy.TryUpgradeLegacyVersion(),"Malformed memory checkpoint accepted: "+why);report.rejected++;}
        static string ReplaceField(string json,string key,string value){Bounds(json,key,out _,out int start,out int end);return json.Substring(0,start)+value+json.Substring(end);}
        static string RemoveField(string json,string key){Bounds(json,key,out int start,out _,out int end);while(end<json.Length&&char.IsWhiteSpace(json[end]))end++;if(end<json.Length&&json[end]==',')end++;else{int p=start-1;while(p>=0&&char.IsWhiteSpace(json[p]))p--;if(p>=0&&json[p]==',')start=p;}return json.Substring(0,start)+json.Substring(end);}
        static void Bounds(string json,string key,out int start,out int valueStart,out int end)
        {
            string token="\""+key+"\"";start=json.IndexOf(token,StringComparison.Ordinal);if(start<0)throw new InvalidOperationException("Missing fixture field "+key);
            valueStart=json.IndexOf(':',start)+1;while(char.IsWhiteSpace(json[valueStart]))valueStart++;end=valueStart;bool quoted=false,escape=false;int level=0;
            for(;end<json.Length;end++){char c=json[end];if(quoted){if(escape)escape=false;else if(c=='\\')escape=true;else if(c=='\"')quoted=false;continue;}if(c=='\"'){quoted=true;continue;}if(c=='{'||c=='['){level++;continue;}if(c=='}'||c==']'){if(level==0)break;level--;if(level==0){end++;break;}continue;}if(c==','&&level==0)break;}
        }
    }
}
#endif
