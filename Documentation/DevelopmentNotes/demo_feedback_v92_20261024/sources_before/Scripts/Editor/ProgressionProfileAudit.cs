#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    /// <summary>Owned batch-only fixtures. Never opens the user's save or production Editor.</summary>
    public static class ProgressionProfileAudit
    {
        private const string Original = "D:/unity/project/UDT3/UDT3";
        private const string Train = "ACT_TRAIN_SELF_STAMINA_BASIC", Rest = "ACT_REST_HOME";
        private const string Dido = "ACT_LEARN_INSTRUCTOR_STAMINA_BASIC", Gaius = "ACT_LEARN_COACHMAN_CART_ROUTE";
        private static string evidence, project;
        private static int assertions;
        private static ActivityPlanCatalog catalog;
        private static LifeResourceDefinition resources;
        private static readonly List<CaseResult> cases = new List<CaseResult>();
        [Serializable] private sealed class CaseResult { public string name, failure; public bool passed; public int assertions; }
        [Serializable] private sealed class Report
        {
            public string status, unityVersion, legacyId, legacyHash, currentId, currentHash;
            public int saveVersion, assertions, passed, failed;
            public bool userSaveAccess, productionEditorUsed, renderedPlaythrough;
            public string fixtureScope;
            public CaseResult[] cases;
        }
        public static void Execute()
        {
            project = Directory.GetParent(Application.dataPath).FullName;
            if (!Application.isBatchMode || Application.isPlaying || Application.companyName != "UDT3_AutomatedAudit" ||
                Application.productName != "ProgressionProfile20261021" ||
                string.Equals(Path.GetFullPath(project).TrimEnd('\\','/'),Path.GetFullPath(Original).TrimEnd('\\','/'),StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("A dedicated owned progression audit project is required.");
            evidence = Path.Combine(project,"ProgressionProfileEvidence"); Directory.CreateDirectory(evidence);
            assertions=0; cases.Clear();
            catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Case("profile_definitions_and_every_curve_boundary",CurveBoundaries);
            Case("legacy30_progress17_remains_legacy_after_save",LegacyProgress);
            Case("fresh_current_binding_and_existing_progress_rejection",FreshBinding);
            Case("fresh_profile_binding_rejects_independent_evidence_and_access_history",FreshEvidenceGuards);
            Case("actual42_catalog_rewards27_profile_mapping_no_double_gaius",CatalogRewards);
            Case("current_capped_primary_mixed_activity_discards_only_primary",MixedCap);
            Case("legacy_frozen_requiredecision_resume_then_future_discard",()=>PolicyResume(ProgressionProfiles.Legacy,StatXpOverflowPolicy.RequireDecision));
            Case("legacy_new_discard_resume",()=>PolicyResume(ProgressionProfiles.Legacy,StatXpOverflowPolicy.Discard));
            Case("current_discard_resume",()=>PolicyResume(ProgressionProfiles.Current,StatXpOverflowPolicy.Discard));
            Case("strict22_profile_fields_and_version_smuggling",StrictProfiles);
            Case("genuine21_disk_load_preserves_bytes_then_backups_exactly",Genuine21);
            Case("invalid_existing_save_and_backup_failure_preserve_original",DiskFailurePreservation);
            Case("current_partial16_retains_frozen_following_wage_and_tuition",PartialWage);
            Case("dido_zero_star_and60G_grant_ack_selection_execution_separation",GuideGrant);
            RunPreviousRegressions();
            int failed=0;foreach(var c in cases)if(!c.passed)failed++;
            var report=new Report {status=failed==0?"PASS":"FAIL",unityVersion=Application.unityVersion,
                saveVersion=RunState.CurrentSaveVersion,assertions=assertions,passed=cases.Count-failed,failed=failed,
                legacyId=ProgressionProfiles.Legacy.Id,legacyHash=ProgressionProfiles.Legacy.DefinitionHash,
                currentId=ProgressionProfiles.Current.Id,currentHash=ProgressionProfiles.Current.DefinitionHash,
                cases=cases.ToArray(),userSaveAccess=false,productionEditorUsed=false,renderedPlaythrough=false,
                fixtureScope="Explicit new C# runs, actual catalog/resources, immutable owned Save20/21 fixtures and disposable disk. Guide state tags and partial64/96h are explicit boundary fixtures. Real service/host APIs, no natural upbringing, no OnGUI/pointer/continuous-motion claim."};
            File.WriteAllText(Path.Combine(evidence,"progression-profile-audit.json"),JsonUtility.ToJson(report,true));
            Debug.Log("[UDT3] PROGRESSION PROFILE AUDIT "+report.status+" | Cases:"+cases.Count+" | Assertions:"+assertions+" | Failed:"+failed);
            EditorApplication.Exit(failed==0?0:1);
        }
        private static void Case(string name,Action action)
        {
            int before=assertions;var result=new CaseResult{name=name};
            try{action();result.passed=true;Debug.Log("[UDT3] PROFILE CASE PASS | "+name);}
            catch(Exception e){while(e is TargetInvocationException && e.InnerException!=null)e=e.InnerException;result.failure=e.ToString();Debug.LogError("[UDT3] PROFILE CASE FAIL | "+name+" | "+e);}
            result.assertions=assertions-before;cases.Add(result);
        }
        private static void Check(bool value,string reason){assertions++;if(!value)throw new InvalidOperationException(reason);}
        private static FieldInfo Member(object obj,string name)=>obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)??throw new MissingFieldException(obj.GetType().FullName,name);
        private static void Field(object obj,string name,object value)=>Member(obj,name).SetValue(obj,value);
        private static object Call(object obj,string name,params object[] args)=>obj.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).Invoke(obj,args);
        private static RunState Fresh(ProgressionProfile profile=null)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
            if(profile==ProgressionProfiles.Current)Check(run.TryInitializeProgressionProfile(profile),"Fresh current initialization failed.");
            Check(run.ValidateProgressionProfile() && ReferenceEquals(run.PlayerState.GrowthProfile,profile??ProgressionProfiles.Legacy),"Run/player profile binding differs.");return run;
        }
        private static string Json(RunState run){Check(RunStateJsonSerializer.TrySerialize(run,out var json),"Valid fixture failed serialization.");return json;}
        private static RunState Copy(RunState run)
        {Check(RunStateJsonSerializer.TryDeserialize(Json(run),out var copy)&&copy.TryUpgradeLegacyVersion(),"Roundtrip failed.");return copy;}
        private static ActivityGrowthInput Growth(string id,PlayerState player)=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),player.GrowthProfile);
        private static HalfMonthXpProgression NewLife(RunState run,StatXpOverflowPolicy policy,params string[] ids)
        {
            var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>Growth(id,run.PlayerState),policy,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
            for(int n=0;n<4;n++)Check(life.Plan.TrySetSlot(n,n<ids.Length?ids[n]:Rest,out _),"Plan slot fixture failed.");return life;
        }
        private static HalfMonthXpProgression RestoreLife(RunState run,StatXpOverflowPolicy futurePolicy)
        {
            Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,
                id=>Growth(id,run.PlayerState),futurePolicy,run.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),
                out var life,out var reason),"Profile life restore: "+reason);return life;
        }
        private static void Capture(RunState run,HalfMonthXpProgression life)=>run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        private static void CurveBoundaries()
        {
            Check(RunState.CurrentSaveVersion==22,"Expected profile-aware Save22.");
            foreach(var profile in new[]{ProgressionProfiles.Legacy,ProgressionProfiles.Current})
            {
                int total=0,b=profile==ProgressionProfiles.Legacy?8:6,step=profile==ProgressionProfiles.Legacy?2:5;
                for(int v=10;v<=100;v++)
                {
                    Check(StatGrowthCalculator.CumulativeXpForValue(v,profile)==total,"Threshold differs at "+v);
                    var exact=StatGrowthCalculator.Evaluate(total,profile);Check(exact.Value==v&&exact.XpIntoCurrentValue==0,"Exact boundary differs.");
                    if(v<100){int cost=b+(v-10)/step;Check(StatGrowthCalculator.NextXp(v,profile)==cost,"Next cost differs.");
                        var near=StatGrowthCalculator.Evaluate(total+cost-1,profile);Check(near.Value==v&&near.XpIntoCurrentValue==cost-1,"Pre-boundary differs.");total+=cost;}
                }
                Check(total==(profile==ProgressionProfiles.Legacy?2700:1305),"Independent curve total differs.");
                var cap=StatGrowthCalculator.Evaluate(total+13,profile);Check(cap.Value==100&&cap.XpBeyondCap==13,"Cap excess differs.");
                Check(ProgressionProfiles.TryGet(profile.Id,profile.DefinitionHash,out var known)&&ReferenceEquals(known,profile),"Registry did not resolve exact profile.");
                Check(!ProgressionProfiles.TryGet(profile.Id,profile.DefinitionHash+"x",out _),"Bad hash accepted.");
            }
            Check(StatGrowthCalculator.CumulativeXpForValue(100)==2700,"Legacy arithmetic API changed default.");
        }
        private static void LegacyProgress()
        {
            var run=Fresh();Check(run.PlayerState.TryApplyStatXp("STAT_STAMINA",267,StatXpOverflowPolicy.RequireDecision,out _,out _),"Legacy fixture XP failed.");
            Check(run.PlayerState.TryGetStatProgress("STAT_STAMINA",out int value,out int xp)&&value==30&&xp==17,"Expected historical30/17.");
            string before=JsonUtility.ToJson(run.PlayerState);var reloaded=Copy(run);
            Check(before==JsonUtility.ToJson(reloaded.PlayerState)&&reloaded.ProgressionProfileId==ProgressionProfiles.Legacy.Id,"Legacy progress was reinterpreted.");
        }
        private static void FreshBinding()
        {
            var run=Fresh(ProgressionProfiles.Current);Check(run.PlayerState.TryApplyStatXp("STAT_STAMINA",6,StatXpOverflowPolicy.Discard,out var change,out _)&&change.AfterValue==11,"Current player did not use6XP next step.");
            string before=Json(run);Check(!run.TryInitializeProgressionProfile(ProgressionProfiles.Legacy)&&before==Json(run),"An existing run switched profile.");
            var legacy=Fresh();legacy.PlayerState.TryApplyStatXp("STAT_STAMINA",1,StatXpOverflowPolicy.Discard,out _,out _);
            before=Json(legacy);Check(!legacy.TryInitializeProgressionProfile(ProgressionProfiles.Current)&&before==Json(legacy),"Progressed legacy run was silently converted.");
        }
        private static void FreshEvidenceGuards()
        {
            var mutations = new Dictionary<string,Action<RunState>> {
                {"primary_job", r=>Check(r.JobEvidenceState.TryAddPrimarySelection(new StableId("OWNED_OP"),new StableId("OWNED_EVENT"),new StableId("OWNED_CHOICE"),new StableId("JOB_GUARDIAN"),out _),"Job evidence fixture failed.")},
                {"style_observation", r=>Check(r.StyleState.TryAddObservation(new StableId("OWNED_STYLE_OP"),new StableId("OWNED_EVENT"),new StableId("OWNED_CHOICE"),new StableId("AXIS_EI"),new StableId("STYLE_E"),out _),"Style fixture failed.")},
                {"style_count_only", r=>r.StyleState.Counts[0].AddOne()},
                {"historical_job_only", r=>Field(r.JobEvidenceState,"historicalSelections",new List<JobSelectionEvidenceRecord>{new JobSelectionEvidenceRecord(new StableId("OWNED_OP"),new StableId("OWNED_EVENT"),new StableId("OWNED_CHOICE"),new StableId("JOB_GUARDIAN"))})},
                {"historical_style_only", r=>Field(r.StyleState,"historicalObservations",new List<StyleObservationRecord>{new StyleObservationRecord(new StableId("OWNED_OP"),new StableId("OWNED_EVENT"),new StableId("OWNED_CHOICE"),new StableId("AXIS_EI"),new StableId("STYLE_E"),1)})},
                {"access_only", r=>Field(r.PlayerState,"accessIds",new List<StableId>{new StableId("OWNED_ACCESS")})},
                {"technique_only", r=>Field(r.PlayerState,"techniqueIds",new List<StableId>{new StableId("OWNED_TECHNIQUE")})},
                {"knowledge_only", r=>Field(r.PlayerState,"knowledgeIds",new List<StableId>{new StableId("OWNED_KNOWLEDGE")})},
                {"style_null", r=>Field(r.StyleState,"counts",null)},
                {"style_missing", r=>Field(r.StyleState,"counts",new List<StyleCountEntry>())},
                {"style_duplicate", r=>{var list=new List<StyleCountEntry>(r.StyleState.Counts);list[1]=new StyleCountEntry(list[0].StyleSide,0);Field(r.StyleState,"counts",list);}},
                {"style_unknown", r=>{var list=new List<StyleCountEntry>(r.StyleState.Counts);list[0]=new StyleCountEntry(new StableId("OWNED_UNKNOWN_SIDE"),0);Field(r.StyleState,"counts",list);}},
                {"style_null_entry", r=>{var list=new List<StyleCountEntry>(r.StyleState.Counts);list[0]=null;Field(r.StyleState,"counts",list);}}
            };
            foreach(var entry in mutations) {
                var run=Fresh();entry.Value(run);string before=JsonUtility.ToJson(run);
                Check(!run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Nonfresh initialization accepted: "+entry.Key);
                Check(run.ProgressionProfileId==ProgressionProfiles.Legacy.Id&&before==JsonUtility.ToJson(run),"Rejected initialization mutated state: "+entry.Key);
            }
        }
        private static void CatalogRewards()
        {
            Check(catalog!=null&&resources!=null,"Actual assets missing.");int mapped=0,totalCards=0;
            foreach(var card in catalog.Cards)
            {
                totalCards++;string before=JsonUtility.ToJson(card);
                var old=ProgressionActivityRules.ResolveGrowth(card,ProgressionProfiles.Legacy);
                var current=ProgressionActivityRules.ResolveGrowth(card,ProgressionProfiles.Current);
                Check(old.TotalXp==card.TotalXp,"Legacy catalog reward changed: "+card.ActivityId.Value);
                int expected=card.ModeId.Value=="TRAIN_SELF"?16:card.ModeId.Value=="WORK"?14:card.ModeId.Value=="LEARN"?40:card.TotalXp;
                Check(current.TotalXp==expected,"Candidate reward differs: "+card.ActivityId.Value);
                if(card.ModeId.Value=="TRAIN_SELF"||card.ModeId.Value=="WORK"||card.ModeId.Value=="LEARN")mapped++;
                Check(before==JsonUtility.ToJson(card),"Resolver mutated shared asset.");
            }
            Check(totalCards==42&&mapped==27,"Actual catalog42/mapping27 changed unexpectedly.");
            Check(ProgressionActivityRules.ResolveGrowth(catalog.FindCard(Gaius),ProgressionProfiles.Current).TotalXp==40,"Gaius40 was doubled.");
            Check(ProgressionActivityRules.ResolveGrowth(catalog.FindCard(Dido),ProgressionProfiles.Current).TotalXp==40&&catalog.FindCard(Dido).TotalXp==20,"Dido profile split differs.");
        }
        private static void MixedCap()
        {
            var run=Fresh(ProgressionProfiles.Current);run.PlayerState.SetStatValueForDebug("STAT_STAMINA",100);
            var life=NewLife(run,StatXpOverflowPolicy.Discard,Train);
            Check(life.TryConfirmPlan(out _),"A capped primary blocked current mixed plan.");
            Check(life.TryApplySlot(life.Plan,0,out var receipt,out _),"Mixed plan did not execute.");
            Check(receipt.TotalAwardedXp==16,"Receipt lost the total mixed reward.");
            Check(run.PlayerState.TryGetStatProgress("STAT_STAMINA",out int v,out int x)&&v==100&&x==0,"Primary cap state changed.");
            Check(run.PlayerState.TryGetStatProgress("STAT_AGILITY",out v,out x)&&v==10&&x==4,"Secondary XP was discarded or redirected.");
            Check(receipt.Change.DiscardedXp==8,"Primary discarded XP missing.");
            Capture(run,life);var copy=Copy(run);var replay=RestoreLife(copy,StatXpOverflowPolicy.Discard);
            Check(replay.Settlement.NextSlotIndex==1,"Mixed cap execution cursor changed on restore.");
        }
        private static void PolicyResume(ProgressionProfile profile,StatXpOverflowPolicy frozenPolicy)
        {
            var run=Fresh(profile);var life=NewLife(run,frozenPolicy,Train);
            Check(life.TryConfirmPlan(out _),"Policy fixture confirmation failed.");Capture(run,life);
            var restored=Copy(run);var pending=RestoreLife(restored,StatXpOverflowPolicy.Discard);
            Check(pending.CaptureState().Settlement.OverflowPolicy==(int)frozenPolicy,"Frozen policy changed on restore.");
            Check(pending.TryApplySlot(pending.Plan,0,out var receipt,out _)&&receipt.TotalAwardedXp==(profile==ProgressionProfiles.Current?16:8),"Frozen profile reward changed.");
            Capture(restored,pending);var second=Copy(restored);var again=RestoreLife(second,StatXpOverflowPolicy.Discard);
            Check(again.Settlement.NextSlotIndex==1&&again.CaptureState().Settlement.OverflowPolicy==(int)frozenPolicy,"Partial policy resume failed.");
            var editing=Copy(run);var draft=RestoreLife(editing,StatXpOverflowPolicy.Discard);
            Check(draft.TryBeginEdit(out _)&&draft.TryConfirmPlan(out _)&&draft.CaptureState().Settlement.OverflowPolicy==(int)StatXpOverflowPolicy.Discard,"New confirmation did not use future Discard.");
        }
        private static string Remove(string json,string name)=> (string)typeof(TrustQuestAudit).GetMethod("RemoveField",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{json,name});
        private static string ReplaceString(string json,string name,string value)
        {return Regex.Replace(json,"\\\""+Regex.Escape(name)+"\\\"\\s*:\\s*\\\"[^\\\"]*\\\"","\""+name+"\":\""+value+"\"",RegexOptions.None,TimeSpan.FromSeconds(1));}
        private static void RejectJson(string json,string why)
        {Check(!RunStateJsonSerializer.TryDeserialize(json,out var rejected)&&rejected==null,why);}
        private static void StrictProfiles()
        {
            string valid=Json(Fresh(ProgressionProfiles.Current));
            RejectJson(Remove(valid,"progressionProfileId"),"Missing profile id accepted.");
            RejectJson(Remove(valid,"progressionDefinitionHash"),"Missing profile hash accepted.");
            RejectJson(ReplaceString(valid,"progressionProfileId","unknown_profile"),"Unknown profile accepted.");
            RejectJson(ReplaceString(valid,"progressionDefinitionHash",new string('0',64)),"Wrong profile hash accepted.");
            RejectJson("{\"progressionProfileId\":\""+ProgressionProfiles.Current.Id+"\","+valid.Substring(1),"Duplicate root profile accepted.");
            RejectJson(Regex.Replace(valid,"\\\"saveVersion\\\"\\s*:\\s*22","\"saveVersion\":21"),"Save22 metadata smuggled into21.");
            RejectJson(Regex.Replace(valid,"\\\"saveVersion\\\"\\s*:\\s*22","\"saveVersion\":20"),"Save22 metadata smuggled into20.");
            RejectJson("{not valid JSON", "Malformed JSON did not fail closed.");
            var old=Fresh();old.PlayerState.TryApplyStatXp("STAT_STAMINA",267,StatXpOverflowPolicy.RequireDecision,out _,out _);
            string changed=ReplaceString(Json(old),"progressionProfileId",ProgressionProfiles.Current.Id);
            changed=ReplaceString(changed,"progressionDefinitionHash",ProgressionProfiles.Current.DefinitionHash);
            RejectJson(changed,"Legacy30/17 state was accepted under the current profile.");
            var capped=Fresh(ProgressionProfiles.Current);capped.PlayerState.SetStatValueForDebug("STAT_STAMINA",100);
            foreach(var stat in capped.PlayerState.Stats)if(stat.StatId.Value=="STAT_STAMINA")Field(stat,"xp",1);
            RejectJson(JsonUtility.ToJson(capped),"Current100/xp1 malformed cap state was accepted.");
        }
        private static void Genuine21()
        {
            string source=Path.Combine(project,"Tools/ProgressionProfile_20261021/fixtures/genuine-save21-v14.json");
            byte[] before=File.ReadAllBytes(source);string path=Path.Combine(evidence,"owned-genuine21.json");File.WriteAllBytes(path,before);
            Check(RunStateFileStore.TryLoad(path,out var loaded,out _),"Genuine21 did not load.");
            Check(loaded.SaveVersion==22&&loaded.ProgressionProfileId==ProgressionProfiles.Legacy.Id,"Genuine21 did not bind legacy.");
            Check(Convert.ToBase64String(File.ReadAllBytes(path))==Convert.ToBase64String(before),"Read-only21 load rewrote input.");
            Check(RunStateFileStore.TrySave(loaded,path,out _),"Upgraded21 did not save22.");
            bool exact=false;string backups=Path.Combine(evidence,"LegacySnapshots");
            if(Directory.Exists(backups))foreach(string file in Directory.GetFiles(backups))if(Convert.ToBase64String(File.ReadAllBytes(file))==Convert.ToBase64String(before))exact=true;
            Check(exact,"Exact original21 backup missing.");
            Check(Convert.ToBase64String(File.ReadAllBytes(source))==Convert.ToBase64String(before),"Immutable21 fixture was changed.");
            Check(RunStateFileStore.TryLoad(path,out var again,out _)&&again.ProgressionProfileId==ProgressionProfiles.Legacy.Id,"Saved22 legacy failed reload.");
        }
        private static void DiskFailurePreservation()
        {
            string path=Path.Combine(evidence,"owned-invalid-target.json"),invalid="{invalid original fixture";
            File.WriteAllText(path,invalid);Check(!RunStateFileStore.TrySave(Fresh(),path,out _)&&File.ReadAllText(path)==invalid,"Invalid existing file was overwritten.");
            string different=Path.Combine(evidence,"owned-different-run.json");var first=Fresh();
            Check(RunStateFileStore.TrySave(first,different,out _),"Initial owned save failed.");string before=File.ReadAllText(different);
            var other=Fresh();Field(other,"runId","owned-other-"+Guid.NewGuid().ToString("N"));
            Check(!RunStateFileStore.TrySave(other,different,out _)&&File.ReadAllText(different)==before,"Ordinary checkpoint overwrote a different run.");
            var current=Fresh(ProgressionProfiles.Current);Field(current,"runId",first.RunId);
            Check(!RunStateFileStore.TrySave(current,different,out _)&&File.ReadAllText(different)==before,"Ordinary checkpoint switched profile for the same run.");
            string folder=Path.Combine(evidence,"owned-backup-failure");Directory.CreateDirectory(folder);
            string original=Path.Combine(project,"Tools/ProgressionProfile_20261021/fixtures/genuine-save21-v14.json");
            string target=Path.Combine(folder,"legacy21.json");File.Copy(original,target,true);
            string blocker=Path.Combine(folder,"LegacySnapshots");File.WriteAllText(blocker,"Owned fixture intentionally blocks backup directory creation.");
            before=File.ReadAllText(target);Check(RunStateFileStore.TryLoad(target,out var upgraded,out _),"Backup-failure load fixture failed.");
            Check(!RunStateFileStore.TrySave(upgraded,target,out _)&&File.ReadAllText(target)==before,"Failed archival backup overwrote original21.");
        }
        private static void PartialWage()
        {
            var run=Fresh(ProgressionProfiles.Current);Field(run.PlayerState,"gold",120);
            string work=null;foreach(var card in catalog.Cards)if(card.ModeId.Value=="WORK"&&card.OwnerNpcId.Value=="NPC_SCRIBE")work=card.ActivityId.Value;
            Check(work!=null,"Actual scribe work missing.");var life=NewLife(run,StatXpOverflowPolicy.Discard,ExplorationSlotSession.ActivityId,work,Dido,Rest);
            Check(life.TryConfirmPlan(out _),"Partial/following wage plan failed confirmation.");int wage=life.Settlement.ResourceChanges[1].GoldDelta;
            Capture(run,life);Check(ExplorationSlotSession.Begin(run,0,96,out _),"Current W1 begin failed.");
            Field(run.ExplorationProgress,"elapsedHours",64d);Field(run.ExplorationProgress,"phase",ExplorationPhase.Finished);
            Check(life.Settlement.TryResolveExplorationSlot(0,16,out _)&&life.TryApplySlot(life.Plan,0,out _,out _),"Current partial16 settlement failed.");
            Capture(run,life);Check(ExplorationSlotSession.MarkSettled(run,out _),"Current partial settlement commit failed.");
            var reloaded=Copy(run);var restored=RestoreLife(reloaded,StatXpOverflowPolicy.Discard);
            Check(restored.Settlement.Entries[0].TotalXp==16&&restored.Settlement.ResourceChanges[1].GoldDelta==wage,"Partial XP rewrote confirmed following wage.");
            int gold=reloaded.PlayerState.Gold;Check(restored.TryApplySlot(restored.Plan,1,out var paid,out _)&&paid.TotalAwardedXp==14&&reloaded.PlayerState.Gold-gold==wage,"Frozen following wage or14XP changed.");
            gold=reloaded.PlayerState.Gold;Check(restored.TryApplySlot(restored.Plan,2,out var lesson,out _)&&lesson.TotalAwardedXp==40&&gold-reloaded.PlayerState.Gold==60,"Following Dido40/60G changed.");Capture(reloaded,restored);Copy(reloaded);
        }
        private static void Tag(RunState run,string tag)=>run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
        private static void GuideGrant()
        {
            foreach(var profile in new[]{ProgressionProfiles.Legacy,ProgressionProfiles.Current})
            {
                var run=Fresh(profile);Check(run.PlayerState.Gold==0,"Fresh fixture was not Gold0.");
                Check(ActivityAccessEvaluator.IsAvailable(catalog.FindCard(Dido),run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,0,run.TrustQuests),"Zero-star Dido was locked.");
                Check(!ActivityAccessEvaluator.IsAvailable(catalog.FindCard(Gaius),run.PlayerState,run.MemoryState,run.RelationStates,run.RoutineDialogue,0,run.TrustQuests),"Uncompleted Gaius bypassed star gate.");
                var life=NewLife(run,StatXpOverflowPolicy.Discard);Check(life.TryConfirmPlan(out _),"Initial rest fixture failed.");
                for(int n=0;n<4;n++)Check(life.TryApplySlot(life.Plan,n,out _,out _),"Initial rest fixture did not settle.");
                Check(life.TryStartNextPlan(life.Plan,out _),"Offset1 fixture failed.");Capture(run,life);
                foreach(string tag in new[]{HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag,
                    HalfMonthPlanPlayTest.ChiefScheduleGuideStartedTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,
                    HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.EconomyGuideEligibleTag,
                    HalfMonthPlanPlayTest.WorkGuideCompletedTag,HalfMonthPlanPlayTest.LearnGuideAcknowledgedTag})Tag(run,tag);
                // Explicit guide-boundary fixture, not a claimed natural visit/work playthrough.
                var go=new GameObject("Owned progression guide fixture");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();
                try
                {
                    Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",resources);Field(ui,"configuredResources",resources.CreatePolicy());
                    Field(ui,"progression",life);Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",false);Field(ui,"requireChiefOnboarding",true);
                    Field(ui,"currentScreen",PlanScreen.ActivityKinds);Field(ui,"selectedSlot",1);Field(ui,"selectedModeId","LEARN");
                    Check(ui.IsLearnGuidePending&&run.PlayerState.Gold==0,"Learn guide fixture was not eligible before entry.");
                    Check(ui.OpenActivityPopup("LEARN")&&run.PlayerState.Gold==60,"Actual detail entry did not grant60G.");
                    Check(run.MemoryState.ContainsGlobalTag("TAG_UI_LEARNING_TRIAL_60G_GRANTED")&&!run.MemoryState.ContainsGlobalTag(HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag),"Grant and ACK were not separate.");
                    Check(ui.AcknowledgeChiefFirstGuide()&&run.PlayerState.Gold==60,"Grant ACK changed Gold.");
                    Check(ui.ChooseActivity(Dido)&&run.MemoryState.ContainsGlobalTag(HalfMonthPlanPlayTest.LearnGuideCompletedTag)&&life.Settlement==null,"Lesson selection did not remain an unexecuted draft.");
                    Check(run.PlayerState.TryGetStatProgress("STAT_STAMINA",out int v,out int xp)&&v==10&&xp==0,"Choosing lesson prematurely granted XP.");
                    for(int n=0;n<4;n++)if(n!=1)Check(life.Plan.TrySetSlot(n,Rest,out _),"Guide fixture remaining slot failed.");
                    Check(life.TryConfirmPlan(out _)&&life.TryApplySlot(life.Plan,0,out _,out _),"Guide fixture confirmation or first slot failed.");
                    Check(life.TryApplySlot(life.Plan,1,out var lesson,out _),"Actual selected lesson did not execute.");
                    Check(lesson.TotalAwardedXp==(profile==ProgressionProfiles.Current?40:20)&&run.PlayerState.Gold==0,"Profile Dido XP or60G tuition differs.");
                    Check(OneTimeGoldGrant.TryApply(run,"TAG_UI_LEARNING_TRIAL_60G_GRANTED",60)&&run.PlayerState.Gold==0,"Spent grant was credited again.");
                    Capture(run,life);var saved=Copy(run);Check(saved.PlayerState.Gold==0&&saved.MemoryState.ContainsGlobalTag(HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag),"Grant/ACK/execution did not survive replay.");
                }
                finally{UnityEngine.Object.DestroyImmediate(go);}
            }
        }
        private static void RunPreviousRegressions()
        {
            string regression=Path.Combine(evidence,"Regression18");Directory.CreateDirectory(regression);
            string old20=Path.Combine(project,"Tools/ProgressionProfile_20261021/fixtures/genuine-save20-v12.json");
            File.Copy(old20,Path.Combine(regression,"genuine-save20-fixture.json"),true);
            typeof(TrustQuestAudit).GetField("directory",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,regression);
            typeof(TrustQuestAudit).GetField("assertions",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,0);
            string[] names={"ArrivalThreshold","Prestock","Handover","HandoverRejections","AffinityBoundary","CommonAffinity","SaveRoundTrip","LegacyMigration","LessonGate","ExplorationBasics","ExplorationReplay","ExplorationCombat","PartialXpAndLesson","ZeroEntryAndDurations","HostIntegration","TerminalInterruption","FrozenLegacyLesson","OrdinaryRevisits"};
            foreach(string name in names){string captured=name;Case("existing18_"+name,()=>{typeof(TrustQuestAudit).GetMethod(captured,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);});}
            int count=(int)typeof(TrustQuestAudit).GetField("assertions",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);assertions+=count;
            Case("existing_plan_foundation_and_combat_formula_regression",()=>{
                HalfMonthPlanAudit.Execute();foreach(string name in new[]{"FormulaMatrix","Outcomes","InputOrdering","DefensiveCopies","OracleBattles"})typeof(MemoryCombatRuleAudit).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            });
            var adapter=typeof(TrustQuestAudit).Assembly.GetType("UDT3.EditorTools.ExplorationCombatPresentationAudit");
            Case("existing_adapter4_boundary_regressions",()=>{Check(adapter!=null,"Owned prior adapter audit missing in clone.");adapter.GetMethod("Execute",BindingFlags.Static|BindingFlags.Public).Invoke(null,null);});
        }
    }
}
#endif
