import pathlib,json,hashlib
R=pathlib.Path(__file__).resolve().parent; P=pathlib.Path('D:/unity/project/UDT3/UDT3');C=pathlib.Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
manifest={str(p.relative_to(P)):digest(p) for folder in ('Assets','ProjectSettings','Packages') for p in (P/folder).rglob('*') if p.is_file()}
(R/'production_manifest.json').write_text(json.dumps(manifest),encoding='utf-8')
changed=['Runtime/ExplorationSlotSession.cs','State/ExplorationProgressState.cs','Debug/HalfMonthPlanPlayTest.ExplorationCombatPresentation.cs','Debug/HalfMonthPlanPlayTest.TrustQuests.cs']
for n in changed:
 rel='Assets/_UDT3/Scripts/'+n; dest=C/rel; backup=R/'baseline/clone'/n;backup.parent.mkdir(parents=True,exist_ok=True);backup.write_bytes(dest.read_bytes());dest.write_bytes((P/rel).read_bytes())
settings=C/'ProjectSettings/ProjectSettings.asset';raw=settings.read_bytes();assert b'  companyName: DefaultCompany' in raw and b'  productName: UDT3' in raw
settings.write_bytes(raw.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationContinueV2820261021',1))
old=(R.parent/'exploration_recovery_v22_20261021/ExplorationRecoveryV22Audit.cs.txt').read_text(encoding='utf-8')
def method(name):
 start=old.index('        static ',old.index('public static bool Run()'))
 import re
 match=re.search(r'        static [^\n]*?\b'+name+r'\(',old)
 assert match,name
 start=match.start(); brace=old.index('{',start);depth=1;j=brace+1
 # These helpers have balanced braces even in their string literals.
 while depth:
  if old[j]=='{':depth+=1
  elif old[j]=='}':depth-=1
  j+=1
 return old[start:j]
helpers='\n'.join(method(n) for n in ('Check','Field','Invoke','Hash','Json','Mask','Copy','Bind','Dialogue','Affinity','Ack','C01Regression','ReadOwnedPrior'))
head=old[:old.index('    public static class ExplorationRecoveryV22Audit')]
code=head+'''    public static class ExplorationContinueV28Audit {
 const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020",Product="ExplorationContinueV2820261021",Npc="NPC_INNKEEPER";
 const string Input="N:/개인/0게임개발/UDT3/output/exploration_recovery_v22_20261021";
 static BindingFlags Instance=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static ActivityPlanCatalog catalog; static LifeResourceDefinition costs;static string evidence; static int assertions,normalizations;
 [Serializable] sealed class DoubleProbe{public double value;}
 [Serializable] sealed class Report{public string status,error;public int assertions;public bool unityExecuted,userSaveAccess,renderedPlaythrough;}
 sealed class Host:IDisposable{public GameObject go;public HalfMonthPlanPlayTest ui;public RunState run=>ui.LifeRunState;public HalfMonthXpProgression life=>ui.Progression;public void Dispose(){if(go!=null)UnityEngine.Object.DestroyImmediate(go);}}
'''+helpers+'''
 static Host Fresh(int slot){
 var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Check(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Profile");
 Field(run,"runId","OWNED_V28_"+Guid.NewGuid().ToString("N"));Field(run,"runSeed",31);
 var life=new HalfMonthXpProgression(new LifeCalendar(3,5,4),run.PlayerState,catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.PlayerState.GrowthProfile),StatXpOverflowPolicy.Discard,costs.CreatePolicy(),id=>costs.Resolve(catalog,id));
 for(int n=0;n<4;n++)Check(life.Plan.TrySetSlot(n,n==slot?ExplorationSlotSession.ActivityId:"ACT_REST_HOME",out _),"Plan slot");
 run.SetLifeProgress(life.CaptureState(),0,false);Check(life.TryConfirmPlan(out _),"Confirm");run.SetLifeProgress(life.CaptureState(),0,false);
 var h=Bind(run);for(int n=0;n<=slot;n++)Check(h.ui.ApplySlotXp(n),"Owner begin slot "+n);return h;}
 static void Encounter(RunState r,bool nearZero){var s=r.ExplorationProgress;Field(s,"encounters",1);Field(s,"phase",ExplorationPhase.Encounter);if(nearZero)Field(s,"marginTenths",4);Check(ExplorationProgressState.Validate(r),"Declared encounter fixture");}
 static void Retreat(){using(var h=Fresh(0)){var r=h.run;Encounter(r,false);Check(ExplorationSlotSession.BeginCombat(r,out var b,out _),"Battle");
 while(!b.IsFinished){Check(ExplorationSlotSession.DecideCombat(r,b.TurnIndex,b.CurrentAction.Axis,-1,out _,out _),"Decide");Check(ExplorationSlotSession.RestoreCombat(r,out b,out _),"Restore");if(!b.IsFinished){Check(ExplorationSlotSession.AdvanceCombatTurn(r,out _),"Advance");Check(ExplorationSlotSession.RestoreCombat(r,out b,out _),"Replay");}}
 Check(b.Outcome==CombatOutcome.Retreat,"Fixture must retreat");double before=r.ExplorationProgress.CurrentMargin;int loss=b.InitialComposure-b.Composure;
 var copy=Copy(r);Check(ExplorationSlotSession.CompleteCombat(r,out _)&&ExplorationSlotSession.CompleteCombat(copy,out _),"Commit both");
 var s=r.ExplorationProgress;Check(s.Phase==ExplorationPhase.Moving&&!s.IsFinished&&s.LastOutcome==CombatOutcome.Retreat,"Retreat must continue");Check(Math.Abs(s.CurrentMargin-Math.Max(0,before-loss))<1e-9,"Margin retained");
 Check(h.ui.Settlement.NextSlotIndex==0&&r.HalfMonthIndex==0,"No early settlement/calendar");Check(!ExplorationSlotSession.CompleteCombat(r,out _),"No duplicate");Copy(r);Check(h.ui.AdvanceExplorationActivity(),"Continue moving/camp");Check(ExplorationProgressState.Validate(r),"Post-retreat valid");}}
 static void Recover(int slot,bool reload){using(var initial=Fresh(slot)){var r=initial.run;Encounter(r,true);Check(ExplorationSlotSession.BeginCombat(r,out _,out _),"Zero-entry faint");Check(r.ExplorationProgress.IsFinished&&r.ExplorationProgress.LastOutcome==CombatOutcome.Faint,"Faint exits");
 Check(initial.ui.FinishExplorationActivity(),"Owner settles once and notice");Check(initial.ui.Settlement.NextSlotIndex==slot+1,"Only current slot");
 Check(!initial.ui.FinishExplorationRecovery(),"Notice cannot skip");Dialogue(r);if(reload)r=Copy(r);var gain=Affinity(r);Check(!ExplorationSlotSession.CanFinishRecovery(r),"Wait affinity ACK");Ack(r,gain);if(reload)r=Copy(r);
 using(var resumed=Bind(r)){var ui=resumed.ui;var frozen=JsonUtility.ToJson(r.LifeProgress.Plan);int xp=ui.Settlement.Receipts[slot].TotalAwardedXp;
 Check(ui.FinishExplorationRecovery(),"Finish recovery: "+ui.Feedback);Check(r.HalfMonthIndex==0&&ui.HalfMonthOffset==0,"Same half");Check(ui.CurrentScreen==PlanScreen.Results,"Results");Check(ui.Settlement.NextSlotIndex==slot+1&&r.LifeProgress.ActivityHistory.SkippedSlots==0,"No skipped slots");Check(r.RelationStates.GetFamiliarityOrDefault(Npc)==1,"Marda +1");Check(ui.Settlement.Receipts[slot].TotalAwardedXp==xp,"No extra XP");Check(JsonUtility.ToJson(r.LifeProgress.Plan)==frozen,"Frozen plan preserved");
 Check(!ui.FinishExplorationRecovery(),"No repeated finish");Copy(r);if(slot<3){Check(ui.ApplySlotXp(slot+1),"Next planned activity");Check(ui.Settlement.NextSlotIndex==slot+2&&r.HalfMonthIndex==0,"Remaining activity performed");Copy(r);}else Check(ui.Settlement.IsComplete,"Final slot awaits normal result review");
 Check(RunStateFileStore.TryLoad(ui.LifeSavePath,out var disk,out _),"Real isolated disk checkpoint");Check(disk.HalfMonthIndex==0&&disk.LifeProgress.ActivityHistory.SkippedSlots==0,"Disk retains same half/no skip");}}
 }
 public static void Execute(){var report=new Report{unityExecuted=true,userSaveAccess=false,renderedPlaythrough=false};try{
 string project=Path.GetFullPath(Directory.GetParent(Application.dataPath).FullName).Replace('\\\\','/').TrimEnd('/');
 if(project!=Clone||Application.isPlaying||!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!=Product)throw new Exception("Owned clone only");
 catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");costs=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
 evidence=Path.Combine(Application.persistentDataPath,"V28",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(evidence);
 Retreat();for(int slot=0;slot<4;slot++){Recover(slot,false);Recover(slot,true);}C01Regression();report.status="PASS";
 }catch(Exception e){report.status="FAIL";report.error=e.ToString();Debug.LogException(e);}finally{report.assertions=assertions;File.WriteAllText("N:/개인/0게임개발/UDT3/output/exploration_continue_v28_20261021/runner_result.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(report.status=="PASS"?0:1);}}
 }}
 #endif
'''
# LifeProgress has no public Plan property; compare the serialized confirmed input payload instead.
code=code.replace('JsonUtility.ToJson(r.LifeProgress.Plan)','JsonUtility.ToJson(ui.Plan)')
# Bind must use a dedicated filename, never any original user namespace.
code=code.replace('"v22_"','"v28_"')
target=C/'Assets/_UDT3/Scripts/Editor/ExplorationContinueV28Audit.cs';assert not target.exists();target.write_text(code,encoding='utf-8');(R/'ExplorationContinueV28Audit.cs.txt').write_text(code,encoding='utf-8')
print('Installed isolated runner and synced four runtime files')
