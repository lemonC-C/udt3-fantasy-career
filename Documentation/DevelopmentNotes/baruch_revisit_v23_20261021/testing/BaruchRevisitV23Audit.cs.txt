#if UNITY_EDITOR
using System;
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
    // Headless domain/host audit, not a rendered or pointer-driven playthrough.
    public static class BaruchRevisitV23Audit
    {
        const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020", Product="BaruchRevisitV2320261021";
        const string Input="N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021";
        const string Scene="DLG_SCRIBE_STAGE0_ROUTINE_A", Visit="ACT_VISIT_SCRIBE", Npc="NPC_SCRIBE", First="DLG_SCRIBE_FIRST_VISIT";
        const string SourceHash="cb02c7690a9aaaef6b8992b2a32faef16f3cc2580c3610681d6764343ac8b7ae";
        static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        static readonly string[] Choice={"CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_01","CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_02","CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_03"};
        static readonly string[] ChoiceText={"나중에 찾을 때 도움이 되겠네요.","날짜를 모르는 기록은 어떻게 해요?","저도 오늘 본 일을 한 줄 적어보고 싶어요."};
        static readonly string[][] Reply={new[]{ChoiceText[0],"응. 같은 말이 여러 번 나와도 시점은 다르니까.","그 차이를 남겨두는 거야."},new[]{ChoiceText[1],"모른다고 적어.","그럴듯한 날짜를 내가 붙이진 않아."},new[]{ChoiceText[2],"좋지. 무슨 말부터 적고 싶은지 생각해봐.","네 이야기는 네 문장으로 남겨도 돼."}};
        static readonly List<Result> results=new List<Result>();
        static readonly List<Boundary> boundaries=new List<Boundary>();
        static ActivityPlanCatalog catalog; static LifeResourceDefinition resources; static RoutineDialogueDefinition approved,first; static List<RoutineDialogueDefinition> definitions;
        static string evidence;static int assertions,dumps;
        public static string LastReportPath {get;private set;}
        [Serializable] sealed class Result {public string name,error;public bool passed;public int assertions;}
        [Serializable] sealed class Boundary {public string name,file,sha256,runId,scene,node,choice;public int half,slot,line,cursor,affinity,completions,pendingGains;public bool completed;}
        [Serializable] sealed class Report {public string status,company,product,project,unityVersion,evidencePath,scope,legacyContract,parserLimitation;public int assertions,passed,failed;public bool productionEditorUsed,userSaveAccess,renderedPlaythrough,pointerInputUsed;public Result[] cases;public Boundary[] boundaries;}
        [Serializable] sealed class FileOracle {public string path,sha256,sceneId;}
        [Serializable] sealed class Oracle {public string sha256;public FileOracle[] existing_production_definitions;}
        [Serializable] sealed class FixtureEntry {public string preservedPath,sha256;}
        [Serializable] sealed class PriorCatalog {public FixtureEntry[] fixtures;}
        sealed class Host:IDisposable {public GameObject go;public HalfMonthPlanPlayTest ui;public RunState run=>ui.LifeRunState;public HalfMonthXpProgression life=>ui.Progression;public void Dispose(){if(go!=null)UnityEngine.Object.DestroyImmediate(go);}}

        public static bool Run()
        {
            string project=Path.GetFullPath(Directory.GetParent(Application.dataPath).FullName).Replace('\\','/').TrimEnd('/');
            if(project!=Clone||Application.isPlaying||!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!=Product)throw new InvalidOperationException("Exact clone, owned QA identity and edit/batch mode required.");
            evidence=Path.Combine(Application.persistentDataPath,"V23",Guid.NewGuid().ToString("N").Substring(0,8));if(Directory.Exists(evidence))throw new IOException("Refusing old audit directory.");Directory.CreateDirectory(evidence);LastReportPath=Path.Combine(evidence,"report.json");results.Clear();boundaries.Clear();assertions=dumps=0;
            catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            if(catalog==null||resources==null)throw new InvalidOperationException("Actual life assets missing.");
            definitions=new List<RoutineDialogueDefinition>();foreach(var asset in Resources.LoadAll<TextAsset>("RoutineDialogues"))definitions.Add(RoutineDialogueDefinition.FromJson(asset.text));
            var source=Resources.Load<TextAsset>(RoutineDialogueAutoSelector.ProductionRevisitResource);if(source==null)throw new InvalidOperationException("Production revisit resource missing.");approved=RoutineDialogueDefinition.FromJson(source.text);approved.Validate();definitions.Add(approved);first=definitions.Find(x=>x.SceneId==First);
            Case("verbatim_source_all17_existing_resources_and_scope",Source);
            Case("host_flags_off_production_selection_and_flags_on_explicit_dedup",LoaderAndHost);
            Case("first_conversation_real_completion_not_visit_or_known_tag",FirstGate);
            Case("real_receipt_owner_stage_ordinal_absence_stale_facts_rejected",Eligibility);
            Case("three_original_branches_every_cursor_disk_resume_and_affinity4_once",AllBranches);
            Case("legacy_explicit_source0_and_missing_field_semantic_preservation",LegacySource);
            Case("source1_unknown_combinations_and_wrong_scene_rejected",Provenance);
            Case("repeat_next_half_first_visit_and_ordinal2_rejected",Repeat);
            Case("actual_host_pending_receipt_ack_defers_once_without_render_claim",HostAck);
            Case("actual_host_failed_checkpoint_old_bytes_preserved_retry_no_duplicate",SaveFailure);
            Case("genuine_A042_derived_new_visit_and_old043_049_no_retroactive_gain",GenuineRoute);
            Case("genuine_20_21_22_readonly_migration_and_existing_ordinary_contract",GenuineLegacy);
            int failed=0;foreach(var item in results)if(!item.passed)failed++;
            var report=new Report{status=failed==0?"PASS":"FAIL",company=Application.companyName,product=Application.productName,project=project,unityVersion=Application.unityVersion,evidencePath=evidence,assertions=assertions,passed=results.Count-failed,failed=failed,cases=results.ToArray(),boundaries=boundaries.ToArray(),productionEditorUsed=false,userSaveAccess=false,renderedPlaythrough=false,pointerInputUsed=false,
                scope="Single approved Baruch S0A only. Domain fixtures use actual Current catalog/receipts and first-conversation completion. Host fixtures are inactive headless components with persistence and no active Core schedule; no Repaint/typewriter/pointer receipt is fabricated. Genuine A042 is a new QA-derived continuation, not a new natural 24-slot route. Old mismatches remain preserved.",
                legacyContract="Old explicit true/source absent means source0; loader does not rewrite input. New serialization includes source0, so semantic equality is asserted rather than old/new byte identity. Production source1 is not downgradable to old readers.",parserLimitation="Numeric unknown selectionSource and invalid flag/source combinations are rejected through existing RunState validation. No claim that JsonUtility performs a raw-token type/duplicate-property firewall for routine dialogue; no production parser broadening in this task."};
            File.WriteAllText(LastReportPath,JsonUtility.ToJson(report,true),new UTF8Encoding(false));Debug.Log("[UDT3] V23 BARUCH REVISIT "+report.status+" | "+LastReportPath+" | Groups:"+results.Count+" | Assertions:"+assertions+" | Failed:"+failed);return failed==0;
        }
        static void Case(string name,Action body){int before=assertions;var result=new Result{name=name};try{body();result.passed=true;Debug.Log("[UDT3] V23 CASE PASS | "+name);}catch(Exception e){while(e is TargetInvocationException&&e.InnerException!=null)e=e.InnerException;result.error=e.ToString();Debug.LogError("[UDT3] V23 CASE FAIL | "+name+" | "+e);}result.assertions=assertions-before;results.Add(result);}
        static void Check(bool value,string message){assertions++;if(!value)throw new InvalidOperationException(message);}
        static void Field(object target,string name,object value){var f=target.GetType().GetField(name,Flags);if(f==null)throw new MissingFieldException(name);f.SetValue(target,value);}
        static object Get(object target,string name)=>(target.GetType().GetField(name,Flags)??throw new MissingFieldException(name)).GetValue(target);
        static object Invoke(object target,string name,params object[] args)=>(target.GetType().GetMethod(name,Flags)??throw new MissingMethodException(name)).Invoke(target,args);
        static string Hash(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
        static string Json(RunState run){Check(run.TryUpgradeLegacyVersion(),"Run envelope failed before checkpoint.");Check(RunStateJsonSerializer.TrySerialize(run,out string json),"Checkpoint serialization failed.");return json;}
        static RunState Read(string json){Check(RunStateJsonSerializer.TryDeserialize(json,out var copy)&&copy.TryUpgradeLegacyVersion(),"Checkpoint deserialize/validation failed.");return copy;}
        static RunState Copy(RunState run){string before=Json(run);var copy=Read(before);Check(Json(copy)==before,"Fresh dialogue checkpoint changed nonlegacy bytes.");return copy;}
        static string Scope(RunState run)=>JsonUtility.ToJson(run.PlayerState)+"|"+JsonUtility.ToJson(run.MemoryState)+"|"+JsonUtility.ToJson(run.EventStates)+"|"+JsonUtility.ToJson(run.JobEvidenceState)+"|"+JsonUtility.ToJson(run.StyleState)+"|"+JsonUtility.ToJson(run.MemoryCards)+"|"+JsonUtility.ToJson(run.ExplorationProgress)+"|"+JsonUtility.ToJson(run.LifeProgress);
        static void BoundaryAt(string name,RunState run){string json=Json(run),file="s"+(++dumps).ToString("D3")+".json";File.WriteAllText(Path.Combine(evidence,file),json,new UTF8Encoding(false));var p=run.RoutineDialogue.Active;int pending=0;foreach(var gain in run.TrustQuests.AffinityGains)if(!gain.FeedbackAcknowledged)pending++;boundaries.Add(new Boundary{name=name,file=file,sha256=Hash(Encoding.UTF8.GetBytes(json)),runId=run.RunId,scene=p?.SceneId,node=p?.NodeId,choice=p?.ChoiceId,half=run.HalfMonthIndex,slot=p?.SlotIndex??-1,line=p?.LineIndex??-1,cursor=run.LifeProgress?.Settlement?.NextSlotIndex??0,affinity=run.RelationStates.GetFamiliarityOrDefault(Npc),completions=run.RoutineDialogue.Completed.Count,pendingGains=pending,completed=p?.CompletionCommitted??false});}
        static HalfMonthXpProgression NewLife(RunState run)=>new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
        static HalfMonthXpProgression RestoreLife(RunState run){Check(HalfMonthXpProgression.TryRestore(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,run.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(catalog,id),out var life,out string reason,LifeResourceCheckpoint.AllowsCoreResourceChanges(run,run.LifeProgress)),"Actual life restore failed: "+reason);return life;}
        static void Plan(RunState run,HalfMonthXpProgression life,string second="ACT_REST_HOME"){string[] ids={Visit,second,"ACT_REST_HOME","ACT_REST_HOME"};for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,ids[i],out _),"Fixture plan selection failed.");Check(life.TryConfirmPlan(out _),"Fixture plan confirmation failed.");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
        static void Apply(RunState run,HalfMonthXpProgression life,int slot){Check(life.TryApplySlot(life.Plan,slot,out _,out _),"Actual activity receipt failed.");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);}
        static RunState Fresh(bool completeFirst=true,bool targetApplied=true,string second=Visit)
        {
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Check(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh Current binding failed.");run.PlayerState.SetPlayerName("바룩검수");var life=NewLife(run);Plan(run,life);Apply(run,life,0);
            if(!completeFirst)return run;
            Check(RoutineDialogueSession.TryBegin(first,run,0,0,Visit,true,true,true,out var session,out string reason),"First conversation fixture rejected: "+reason);Finish(session,0);AckAll(run);Check(run.RoutineDialogue.FindCompleted(First)!=null&&run.RelationStates.GetFamiliarityOrDefault(Npc)==4,"Actual first conversation completion missing.");run.RoutineDialogue.ClearCompletedActive();
            for(int i=1;i<4;i++)Apply(run,life,i);Check(life.TryStartNextPlan(life.Plan,out _),"Next-half fixture failed.");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);Plan(run,life,second);if(targetApplied)Apply(run,life,0);return run;
        }
        static RoutineVisitFacts Facts(RunState run,string activity=Visit,int slot=0){Check(RoutineVisitFacts.TryCapture(run,new LifeCalendar(3,5,4),catalog,activity,slot,out var facts,out string reason),"Actual facts failed: "+reason);return facts;}
        static bool Select(RunState run,RoutineVisitFacts facts,out RoutineDialogueDefinition d,out RoutineDialogueSituation s,bool general=true)=>RoutineDialogueAutoSelector.TrySelectProductionRevisit(definitions,run,run.HalfMonthIndex,facts.SlotIndex,facts,general,out d,out s,out _);
        static RoutineDialogueSession Begin(RunState run){Check(Select(run,Facts(run),out var d,out var s),"Approved production selection missing.");Check(RoutineDialogueSession.TryBeginWithSituation(d,run,run.HalfMonthIndex,0,Visit,true,true,true,s,out var session,out string reason),"Approved production begin failed: "+reason);return session;}
        static void Advance(RoutineDialogueSession s){Check(s.TryAdvance(s.Progress.NodeId,s.Progress.LineIndex,out string reason),"Authored cursor advance failed: "+reason);}
        static void ToChoice(RoutineDialogueSession s){int guard=100;while(s.CurrentNode.Kind!="Choice"&&--guard>0)Advance(s);Check(guard>0,"Choice unreachable.");}
        static void ToEnd(RoutineDialogueSession s){int guard=100;while(!s.CanComplete&&--guard>0)Advance(s);Check(guard>0,"Common ending unreachable.");}
        static void Finish(RoutineDialogueSession s,int branch){ToChoice(s);Check(s.TryChoose(s.Progress.NodeId,s.Choices[branch].ChoiceId,out _),"First fixture choice rejected.");ToEnd(s);Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out bool changed,out _)&&changed,"Actual conversation completion rejected.");}
        static void AckAll(RunState run){int guard=100;while(run.TrustQuests.NextPendingAffinityGain!=null&&--guard>0)Check(TrustQuestService.TryAcknowledgeAffinity(run,run.TrustQuests.NextPendingAffinityGain.ReceiptId,out _),"Receipt ACK failed.");Check(guard>0,"Affinity ACK loop did not terminate.");}
        static Host Bind(RunState run)
        {
            var go=new GameObject("@owned/v23-baruch");go.SetActive(false);var ui=go.AddComponent<HalfMonthPlanPlayTest>();go.AddComponent<LifeCorePlayTest>();Field(ui,"catalog",catalog);Field(ui,"resourceDefinition",resources);Field(ui,"configuredResources",resources.CreatePolicy());Field(ui,"progression",RestoreLife(run));Field(ui,"lifeRunState",run);Field(ui,"persistLifeProgress",true);Field(ui,"requireChiefOnboarding",false);Field(ui,"currentScreen",PlanScreen.Results);Field(ui,"lifeSaveFileName","v23_"+Guid.NewGuid().ToString("N").Substring(0,8)+".json");Check(!File.Exists(ui.LifeSavePath)&&!Directory.Exists(ui.LifeSavePath),"Refusing existing QA host target.");return new Host{go=go,ui=ui};
        }
        static void Source()
        {
            string path=Path.Combine(Application.dataPath,"_UDT3/Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.json");Check(Hash(File.ReadAllBytes(path))==SourceHash,"Approved A raw bytes changed.");var oracle=JsonUtility.FromJson<Oracle>(File.ReadAllText(Path.Combine(Input,"initial_source_oracle.json")));Check(oracle.sha256==SourceHash&&oracle.existing_production_definitions.Length==17,"Independent source oracle differs.");
            foreach(var old in oracle.existing_production_definitions){int at=old.path.Replace('\\','/').IndexOf("/Assets/",StringComparison.Ordinal);Check(at>=0,"Oracle path is not an asset path.");string relative=old.path.Replace('\\','/').Substring(at+8);Check(Hash(File.ReadAllBytes(Path.Combine(Application.dataPath,relative)))==old.sha256,"Existing production source changed: "+old.sceneId);}
            Check(RunState.CurrentSaveVersion==23&&definitions.Count==18&&approved.SceneId==Scene&&approved.NpcId==Npc&&approved.ActivityId==Visit&&approved.Nodes.Count==6&&approved.Repeatable&&!approved.OrdinaryRevisit&&!approved.ChoiceFree&&!approved.SupportsStage(1)&&approved.RequiredCompletedSceneId==First&&approved.RequiredVisitOrdinal==1&&string.IsNullOrEmpty(approved.CompletionGlobalTagId),"Single approved production scope changed.");
            int lines=0;foreach(var n in approved.Nodes)lines+=n.Lines.Count;Check(lines==13,"Approved line total changed.");var choice=approved.FindNode("N_SCRIBE_STAGE0_ROUTINE_A_CHOICE");for(int i=0;i<3;i++){Check(choice.Choices[i].ChoiceId==Choice[i]&&choice.Choices[i].Text==ChoiceText[i]&&choice.Choices[i].NextNodeId=="N_SCRIBE_STAGE0_ROUTINE_A_REPLY_0"+(i+1),"Choice mapping changed.");var reply=approved.FindNode(choice.Choices[i].NextNodeId);for(int j=0;j<3;j++)Check(reply.Lines[j].Text==Reply[i][j]&&(j!=0||reply.Lines[j].SpeakerId=="PLAYER"),"Approved response differs.");Check(reply.NextNodeId=="N_SCRIBE_STAGE0_ROUTINE_A_CLOSE","Branch does not merge at original close.");}
            foreach(var d in definitions)if(d.OrdinaryRevisit)Check(d.Repeatable&&d.ChoiceFree&&!d.RequiresExplicitSituation,"Ordinary choice-free contract widened.");
        }
        static void LoaderAndHost()
        {
            using(var h=Bind(Fresh(true,false))){Invoke(h.ui,"LoadRoutineDefinitions");var loaded=(List<RoutineDialogueDefinition>)Get(h.ui,"routineDefinitions");Check(loaded.Count==18&&loaded.FindAll(x=>x.SceneId==Scene).Count==1,"Flags-off loader is not exactly17+A.");Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue?.Definition.SceneId==Scene&&!h.ui.IsAwaitingRoutineSituation&&!h.ui.IsRoutineDialogueUnavailable&&!h.ui.AutomaticTestEnabled,"Actual flags-off host failed automatic A selection.");Check(JsonUtility.ToJson(h.ui.RoutineDialogue.Progress.Situation).Contains("\"selectionSource\":1")&&JsonUtility.ToJson(h.ui.RoutineDialogue.Progress.Situation).Contains("\"explicitlySelectedForTest\":false"),"Host labeled production as explicit test.");BoundaryAt("host_flags_off_auto_selected",h.run);Check(!h.ui.AdvanceRoutineDialogue()&&!h.ui.ChooseRoutineDialogueOption(Choice[0]),"Batch unpresented host input bypassed presentation guard.");}
            using(var h=Bind(Fresh(true,false))){Field(h.ui,"enableRoutineSituationTest",true);Field(h.ui,"enableNpc13SituationTest",true);Invoke(h.ui,"LoadRoutineDefinitions");var loaded=(List<RoutineDialogueDefinition>)Get(h.ui,"routineDefinitions");var ids=new HashSet<string>();foreach(var d in loaded)Check(ids.Add(d.SceneId),"Test catalog contains duplicate scene IDs.");Check(loaded.FindAll(x=>x.SceneId==Scene).Count==1,"Same A resource loaded twice with test flags.");Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue==null&&h.ui.IsAwaitingRoutineSituation,"Production selection preempted explicit test picker.");bool found=false;foreach(var d in h.ui.SituationCandidates)if(d.SceneId==Scene)found=true;Check(found&&h.ui.SituationCandidates.Count>=3,"Explicit approved A/B/C test candidates disappeared.");}
            using(var h=Bind(Fresh(true,false))){foreach(string flag in new[]{"enableRoutineSituationTest","enableStage1RoutineTest","enableStage1EntryTest","enableStage1MemoryTest","enableStage1MicroTest","enableNpc13SituationTest","enableRoutineAutomaticTest"})Field(h.ui,flag,true);Check(h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue?.Definition.SceneId==Scene&&h.ui.AutomaticTestEnabled&&!h.ui.IsAwaitingRoutineSituation,"Existing automatic test profile lost its A-cycle selection.");string provenance=JsonUtility.ToJson(h.ui.RoutineDialogue.Progress.Situation);Check(provenance.Contains("\"selectionSource\":0")&&provenance.Contains("\"explicitlySelectedForTest\":true"),"Production source preempted existing automatic test provenance.");}
        }
        static void FirstGate()
        {
            var run=Fresh(false);var facts=Facts(run);string before=Json(run);Check(!Select(run,facts,out _,out _)&&Json(run)==before,"A selected from visit receipt alone.");run.MemoryState.SetGlobalTag(new StableId("TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED"),true,out _);Check(!Select(run,Facts(run),out _,out _),"Known generic dialogue tag replaced actual first completion.");Check(RoutineDialogueSession.TryBegin(first,run,0,0,Visit,true,true,true,out var s,out _),"First conversation did not begin.");ToChoice(s);Check(s.TryChoose(s.Progress.NodeId,s.Choices[0].ChoiceId,out _),"First choice failed.");Check(!Select(run,Facts(run),out _,out _),"Unfinished first choice unlocked revisit.");Copy(run);BoundaryAt("first_choice_is_not_first_completion",run);
        }
        static void Eligibility()
        {
            var run=Fresh();var facts=Facts(run);string original=Json(run);Check(Select(run,facts,out var d,out var situation)&&Json(run)==original,"Eligible selection mutated saved facts.");Check(facts.NpcPresent==null&&facts.NpcNotUrgent==null&&facts.WeatherMatchesScene==null,"Policy manufactured world facts.");Check(!Select(run,facts,out _,out _,false),"Ineligible general context accepted.");
            Check(!RoutineDialogueSession.CanBeginWithSituation(d,run,run.HalfMonthIndex,1,Visit,true,true,true,situation,out _)&&!RoutineDialogueSession.CanBeginWithSituation(d,run,run.HalfMonthIndex,0,"ACT_VISIT_COACHMAN",true,true,true,situation,out _)&&!RoutineDialogueSession.CanBeginWithSituation(d,run,run.HalfMonthIndex,0,Visit,false,true,true,situation,out _)&&!RoutineDialogueSession.CanBeginWithSituation(d,run,run.HalfMonthIndex,0,Visit,true,false,true,situation,out _),"Wrong owner/absence/urgency accepted.");
            var stage=Copy(run);stage.RelationStates.GetOrCreate(Npc).SetStageForDebug(1);Check(!Select(stage,facts,out _,out _),"Stale Stage0 facts overrode actual Stage1.");
            var unknown=Copy(run);Field(unknown.RoutineDialogue,"historyKnown",false);Check(!Select(unknown,facts,out _,out _),"Stale facts overrode actual unknown dialogue history.");
            var absent=Copy(run);Check(VisitOutcomeRecorder.TryRecordAbsence(absent,catalog,Visit,0,"",true,out _),"Declared absence fixture rejected.");Check(!Select(absent,facts,out _,out _),"Stale known facts bypassed saved absence.");
            Check(!RoutineDialogueAutoSelector.TrySelectProductionRevisit(new[]{d,d},run,run.HalfMonthIndex,0,facts,true,out _,out _,out _),"Duplicate catalog ID accepted.");
            Begin(run);string active=Json(run);Check(!Select(run,facts,out _,out _)&&Json(run)==active,"Active dialogue was replaced by re-selection.");
        }
        static RoutineDialogueSession DiskResume(RunState run,out RunState reloaded,string suffix)
        {
            reloaded=null;string path=Path.Combine(evidence,"d"+(++dumps).ToString("D3")+".json");Check(!File.Exists(path)&&RunStateFileStore.TrySave(run,path,out _)&&RunStateFileStore.TryLoad(path,out reloaded,out _),"Actual disk resume failed: "+suffix);Check(Json(run)==Json(reloaded),"Dialogue disk checkpoint changed semantic/current bytes.");Check(RoutineDialogueSession.TryRestore(approved,reloaded,reloaded.HalfMonthIndex,0,Visit,true,out var restored,out string reason),"Saved owner did not restore: "+suffix+" "+reason);return restored;
        }
        static void AllBranches()
        {
            for(int branch=0;branch<3;branch++){
                var run=Fresh();string unrelated=Scope(run);int affinity=run.RelationStates.GetFamiliarityOrDefault(Npc),count=run.RoutineDialogue.Completed.Count,gains=run.TrustQuests.AffinityGains.Count;var s=Begin(run);s=DiskResume(run,out run,"opening");
                Check(!s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out _,out _),"Early completion accepted.");int guard=100;while(s.CurrentNode.Kind!="Choice"&&--guard>0){Advance(s);s=DiskResume(run,out run,"opening line");}Check(guard>0,"Choice loop overflow.");
                Check(s.Choices.Count==3&&!s.TryAdvance(s.Progress.NodeId,s.Progress.LineIndex,out _),"Choice auto-advanced.");string node=s.Progress.NodeId;Check(!s.TryChoose(node,"V23_UNKNOWN_CHOICE",out _)&&s.TryChoose(node,Choice[branch],out _),"Unknown/approved choice handling failed.");string chosen=Json(run);Check(!s.TryChoose(node,Choice[(branch+1)%3],out _)&&Json(run)==chosen,"Stale choice replaced branch.");s=DiskResume(run,out run,"selected reply");BoundaryAt("branch"+branch+"_selected",run);
                for(int line=0;line<3;line++){Check(s.CurrentLine.Text==Reply[branch][line],"Wrong response branch rendered by domain.");Advance(s);s=DiskResume(run,out run,"reply line");}
                Check(s.CanComplete&&s.CurrentLine.SpeakerKind=="Narration"&&s.CurrentLine.Text=="바룩이 마른 종이를 따로 놓는다.","Common final narration changed.");Check(run.RelationStates.GetFamiliarityOrDefault(Npc)==affinity&&run.RoutineDialogue.Completed.Count==count&&run.TrustQuests.AffinityGains.Count==gains,"Choice/reading granted early reward.");BoundaryAt("branch"+branch+"_at_end_before_reward",run);
                bool newly=false;Check(!s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,false,out _,out _)&&s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out newly,out _)&&newly,"End completion handling failed.");
                string source="VISIT:"+run.HalfMonthIndex+":0:"+Visit+":"+Scene;var gain=run.TrustQuests.FindAffinityGain(Npc,source);Check(gain!=null&&gain.RequestedAmount==4&&gain.ActualDelta==4&&gain.InteractionIndex==run.HalfMonthIndex*4&&run.RelationStates.GetFamiliarityOrDefault(Npc)==affinity+4&&run.RoutineDialogue.Completed.Count==count+1&&run.RoutineDialogue.FindOccurrence(s.Progress).ChoiceId==Choice[branch],"Actual +4 receipt/completed choice differs.");
                string once=Json(run);Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out newly,out _)&&!newly&&Json(run)==once,"Repeat completion duplicated reward.");Check(Scope(run)==unrelated,"S0A changed XP/gold/cards/job/style/world state.");s=DiskResume(run,out run,"completed pending ACK");Check(s.IsComplete&&run.TrustQuests.NextPendingAffinityGain?.SourceOccurrenceId==source,"Pending own affinity lost on resume.");AckAll(run);s=DiskResume(run,out run,"ACKed completion");BoundaryAt("branch"+branch+"_acked",run);Check(s.IsComplete&&run.TrustQuests.NextPendingAffinityGain==null&&run.TrustQuests.Arrivals.Count==0&&run.TrustQuests.GetTrustStars(Npc)==0,"ACK changed trust/quest or restored wrong state.");
            }
        }
        static void LegacySource()
        {
            foreach(bool complete in new[]{false,true}){
                var run=Fresh();var situation=new RoutineDialogueSituation(Scene,1,approved.SituationText);Check(RoutineDialogueSession.TryBeginWithSituation(approved,run,run.HalfMonthIndex,0,Visit,true,true,true,situation,out var s,out _),"Legacy explicit A did not begin.");ToChoice(s);Check(s.TryChoose(s.Progress.NodeId,Choice[1],out _),"Legacy selected branch failed.");if(complete){ToEnd(s);Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out _,out _),"Legacy completion failed.");}
                string original=Json(run),old=Regex.Replace(original,",\"selectionSource\":0","");Check(old!=original,"No old optional field was removed.");var loaded=Read(old);Check(Json(loaded)==original,"Missing source0 changed legacy semantic state.");Check(RoutineDialogueSession.TryRestore(approved,loaded,loaded.HalfMonthIndex,0,Visit,true,out var restored,out _)&&restored.Progress.ChoiceId==Choice[1]&&restored.IsComplete==complete,"Old explicit active/completed cursor reinterpreted.");Check(JsonUtility.ToJson(restored.Progress.Situation).Contains("\"explicitlySelectedForTest\":true")&&JsonUtility.ToJson(restored.Progress.Situation).Contains("\"selectionSource\":0"),"Legacy source was relabeled production.");BoundaryAt("old_source_absent_"+complete,loaded);
            }
        }
        static bool ValidRaw(string json){return RunStateJsonSerializer.TryDeserialize(json,out var run)&&run.TryUpgradeLegacyVersion();}
        static void Provenance()
        {
            var run=Fresh();Begin(run);string valid=Json(run);Check(valid.Contains("\"selectionSource\":1"),"Production source token missing.");Check(!ValidRaw(valid.Replace("\"selectionSource\":1","\"selectionSource\":2")),"Unknown numeric provenance accepted.");Check(!ValidRaw(valid.Replace("\"selectionSource\":1","\"selectionSource\":0")),"Production false flag downgraded into source0.");
            string payload=JsonUtility.ToJson(run.RoutineDialogue.Active.Situation);Check(payload.Contains("\"explicitlySelectedForTest\":false"),"Production flag expected false.");string corrupted=payload.Replace("\"explicitlySelectedForTest\":false","\"explicitlySelectedForTest\":true");Check(!ValidRaw(valid.Replace(payload,corrupted)),"Source1 true flag accepted.");
            string changed=payload.Replace(Scene,"DLG_SCRIBE_STAGE0_ROUTINE_B");Check(!ValidRaw(valid.Replace(payload,changed)),"Production source1 used by wrong scene.");
        }
        static void Repeat()
        {
            var run=Fresh();var s=Begin(run);Finish(s,2);AckAll(run);run.RoutineDialogue.ClearCompletedActive();var life=RestoreLife(run);Apply(run,life,1);Check(!Select(run,Facts(run,Visit,1),out _,out _),"Second possible visit accepted ordinal1 vignette.");for(int i=2;i<4;i++)Apply(run,life,i);Check(life.TryStartNextPlan(life.Plan,out _),"Next-half repeat calendar failed.");run.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);Plan(run,life);Apply(run,life,0);int before=run.RelationStates.GetFamiliarityOrDefault(Npc);s=Begin(run);Finish(s,0);Check(run.RelationStates.GetFamiliarityOrDefault(Npc)==before+4,"Next-half legitimate repeat missing reward.");Copy(run);BoundaryAt("next_half_repeat_once",run);
        }
        static void HostAck()
        {
            var run=Fresh();var s=Begin(run);Finish(s,0);using(var h=Bind(run)){
                Invoke(h.ui,"ObserveResults",false);Check(h.ui.RoutineDialogue?.IsComplete==true,"Completed pending owner failed host restore.");int invoked=0;Invoke(h.ui,"DeferAfterTrustNotices",(Action)(()=>invoked++));Invoke(h.ui,"ResumeAfterTrustNotices");Check(invoked==0&&run.TrustQuests.NextPendingAffinityGain!=null,"Host deferred action ran before own ACK.");AckAll(run);Check(h.ui.SaveLifeProgress("V23_HEADLESS_ACK"),"Durable ACK save failed.");Invoke(h.ui,"ResumeAfterTrustNotices");Invoke(h.ui,"ResumeAfterTrustNotices");Check(invoked==1,"ACK released deferred action zero/twice.");Check(RunStateFileStore.TryLoad(h.ui.LifeSavePath,out var loaded,out _)&&loaded.TrustQuests.NextPendingAffinityGain==null&&loaded.RelationStates.GetFamiliarityOrDefault(Npc)==8,"Host ACK checkpoint lost/doubled affinity.");BoundaryAt("headless_host_acked_deferred_once",loaded);
            }
        }
        sealed class OwnedFailure:ILogHandler {readonly ILogHandler original;readonly string path;public int count;public OwnedFailure(ILogHandler old,string owned){original=old;path=owned;}public void LogFormat(LogType type,UnityEngine.Object context,string format,params object[] args){string msg=string.Format(format,args);if(type==LogType.Error&&msg.Contains(path)){count++;original.LogFormat(LogType.Warning,context,"[V23 expected owned save failure] {0}",msg);}else original.LogFormat(type,context,format,args);}public void LogException(Exception e,UnityEngine.Object c)=>original.LogException(e,c);}
        static void SaveFailure()
        {
            var run=Fresh();var s=Begin(run);ToChoice(s);Check(s.TryChoose(s.Progress.NodeId,Choice[0],out _),"Failure fixture choice failed.");ToEnd(s);using(var h=Bind(run)){
                Check(h.ui.SaveLifeProgress("V23_BEFORE_COMPLETION_FAILURE"),"Owned prior checkpoint failed.");string path=h.ui.LifeSavePath,backup=Path.Combine(evidence,"old.json");byte[] durable=File.ReadAllBytes(path);Check(!File.Exists(backup),"Prior backup collision.");File.Move(path,backup);Directory.CreateDirectory(path);var old=Debug.unityLogger.logHandler;var logger=new OwnedFailure(old,path);Debug.unityLogger.logHandler=logger;
                try{Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out bool changed,out _)&&changed,"Actual completion before failing checkpoint failed.");Check(!h.ui.SaveLifeProgress("V23_EXPECTED_WRITE_FAILURE")&&h.ui.IsSaveBlocked&&logger.count>0&&Hash(File.ReadAllBytes(backup))==Hash(durable),"Failed save changed old bytes/did not lock.");string applied=Json(run);Check(!h.ui.ApplySlotXp(1)&&!h.ui.AdvanceRoutineDialogue()&&Json(run)==applied,"Failed save accepted next input.");Directory.Delete(path,false);File.Move(backup,path);Check(h.ui.SaveLifeProgress("V23_RETRY_APPLIED_COMPLETION")&&!h.ui.IsSaveBlocked,"Same-state retry failed.");Check(RunStateFileStore.TryLoad(path,out var loaded,out _)&&loaded.RelationStates.GetFamiliarityOrDefault(Npc)==8&&loaded.RoutineDialogue.Completed.Count==2,"Retry duplicated completion/reward.");BoundaryAt("real_host_failed_checkpoint_retry_once",loaded);}
                finally{Debug.unityLogger.logHandler=old;if(Directory.Exists(path))Directory.Delete(path,false);if(File.Exists(backup)&&!File.Exists(path))File.Move(backup,path);}
            }
        }
        static RunState ReadGenuine(string stem,string hash){string path=Path.Combine(Input,"baseline/qa_references/snapshots",stem+".save.json");byte[] raw=File.ReadAllBytes(path);Check(Hash(raw)==hash,"Genuine QA input changed.");var run=Read(Encoding.UTF8.GetString(raw).TrimStart('\uFEFF'));Check(run.RunId=="b1bdb7975cb641598890288892d84a89","Genuine QA run provenance differs.");Check(Hash(File.ReadAllBytes(path))==hash,"Read rewrote genuine QA source.");return run;}
        static void GenuineRoute()
        {
            var run=ReadGenuine("042_A_h3_plan_VWSR","2d380794ee83b10237494adbc444e5284735e9e2fb5d91cc43412224d30bc66b");Check(run.HalfMonthIndex==3&&run.RelationStates.GetFamiliarityOrDefault(Npc)==10,"Genuine042 initial expectation differs.");using(var h=Bind(run)){Check(!h.ui.Plan.IsConfirmed&&h.ui.Settlement==null,"Genuine042 must remain an unconfirmed draft until actual confirmation.");Check(h.ui.ConfirmPlan()&&h.ui.ApplySlotXp(0)&&h.ui.RoutineDialogue?.Definition.SceneId==Scene,"Genuine042 actual owner did not confirm/select production A.");var s=h.ui.RoutineDialogue;Check(run.VisitPrelude==null||run.VisitPrelude.Completed,"Derived revisit added an unreviewed prelude.");Finish(s,0);Check(run.RelationStates.GetFamiliarityOrDefault(Npc)==14,"Genuine-derived h3 visit did not10→14.");Check(h.ui.SaveLifeProgress("V23_GENUINE_DERIVED_A_COMPLETED"),"Derived new checkpoint failed.");BoundaryAt("genuine042_derived_new_completion",run);AckAll(run);Check(h.ui.SaveLifeProgress("V23_GENUINE_DERIVED_ACK"),"Derived actual ACK checkpoint failed.");Check(h.ui.ApplySlotXp(1),"Derived actual work owner did not apply slot1.");Check(run.RelationStates.GetFamiliarityOrDefault(Npc)==16,"Derived h3 work did not14→16.");AckAll(run);Check(h.ui.ApplySlotXp(2)&&h.ui.ApplySlotXp(3)&&h.ui.Settlement.IsComplete&&h.ui.Settlement.Receipts.Count==4,"Derived remaining actual owner settlements failed.");Check(h.ui.SaveLifeProgress("V23_GENUINE_DERIVED_H3_END"),"Derived h3 completion checkpoint failed.");BoundaryAt("genuine042_derived_h3_complete16",run);}
            var old43=ReadGenuine("043_A_h3_all4_complete","1643c5cd6d414eeaba201013c28c2c390285513a0312db2bd8241664fab5474f");var old49=ReadGenuine("049_A_h5_all4_complete","4374716587d845ecb36ffa53d634eb504f620a12e668fa05a4df686019ad0ad7");Check(old43.RelationStates.GetFamiliarityOrDefault(Npc)==12&&old49.RelationStates.GetFamiliarityOrDefault(Npc)==18&&old43.RoutineDialogue.FindCompleted(Scene)==null&&old49.RoutineDialogue.FindCompleted(Scene)==null,"Old missing conversation got retroactive reward/history.");BoundaryAt("historical043_still12",old43);BoundaryAt("historical049_still18",old49);
        }
        static void GenuineLegacy()
        {
            string root="N:/개인/0게임개발/UDT3/output/exploration_balance_v21_20261021/baseline";var sources=JsonUtility.FromJson<PriorCatalog>(File.ReadAllText(Path.Combine(root,"prior_audit_sources_and_fixtures.json")));Check(sources.fixtures.Length==6,"Genuine legacy fixture inventory differs.");foreach(var item in sources.fixtures){string path=Path.GetFullPath(item.preservedPath);Check(path.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"Refusing non-N legacy input.");byte[] bytes=File.ReadAllBytes(path);Check(Hash(bytes)==item.sha256,"Prior genuine fixture hash differs.");var run=Read(Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF'));Check(run.SaveVersion==23&&run.RoutineDialogue.FindCompleted(Scene)==null,"Legacy migration invented Baruch revisit.");Copy(run);Check(Hash(File.ReadAllBytes(path))==item.sha256,"Prior genuine fixture was rewritten.");}
            var ordinary=definitions.Find(x=>x.OrdinaryRevisit);Check(ordinary!=null&&ordinary.ChoiceFree&&ordinary.Repeatable&&!ordinary.RequiresExplicitSituation,"Existing ordinary contract missing.");
            // Existing ordinary active/completed flow remains choice-free and situation-free.
            const string gaiusVisit="ACT_VISIT_COACHMAN",gaiusNpc="NPC_COACHMAN";
            var fixture=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Check(fixture.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Ordinary fresh profile failed.");fixture.PlayerState.SetPlayerName("일반대화검수");var life=NewLife(fixture);
            for(int half=0;half<2;half++){
                for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,slot==0?gaiusVisit:"ACT_REST_HOME",out _),"Ordinary fixture plan failed.");Check(life.TryConfirmPlan(out _),"Ordinary fixture confirm failed.");Apply(fixture,life,0);
                if(half==0){var firstGaius=definitions.Find(x=>x.SceneId=="DLG_COACHMAN_FIRST_VISIT");Check(RoutineDialogueSession.TryBegin(firstGaius,fixture,0,0,gaiusVisit,true,true,true,out var firstSession,out _),"Gaius first conversation fixture failed.");Finish(firstSession,0);AckAll(fixture);fixture.RoutineDialogue.ClearCompletedActive();for(int slot=1;slot<4;slot++)Apply(fixture,life,slot);Check(life.TryStartNextPlan(life.Plan,out _),"Ordinary fixture next half failed.");fixture.SetLifeProgress(life.CaptureState(),1,false);}
            }
            Check(RoutineDialogueAutoSelector.TrySelectOrdinaryRevisit(definitions,fixture,1,0,gaiusNpc,gaiusVisit,true,true,true,out var selected,out _),"Existing ordinary automatic selection failed.");Check(RoutineDialogueSession.TryBegin(selected,fixture,1,0,gaiusVisit,true,true,true,out var session,out _),"Existing ordinary begin failed.");
            var active=Copy(fixture);Check(RoutineDialogueSession.TryRestore(selected,active,1,0,gaiusVisit,true,out session,out _)&&session.Progress.OrdinaryRevisit&&string.IsNullOrEmpty(session.Progress.Situation?.ConfirmedText)&&string.IsNullOrEmpty(session.Progress.ChoiceId),"Existing ordinary active resume gained a situation/choice.");ToEnd(session);Check(session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out bool completed,out _)&&completed,"Existing ordinary completion failed.");var finished=Copy(active);Check(RoutineDialogueSession.TryRestore(selected,finished,1,0,gaiusVisit,true,out session,out _)&&session.IsComplete&&string.IsNullOrEmpty(session.Progress.ChoiceId)&&finished.RelationStates.GetFamiliarityOrDefault(gaiusNpc)==8,"Existing ordinary completed resume changed semantics.");
        }
    }
}
#endif
