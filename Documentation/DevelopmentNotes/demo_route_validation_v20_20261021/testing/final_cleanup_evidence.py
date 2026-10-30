from pathlib import Path
import json,hashlib,datetime,shutil,re
out=Path(r'N:/개인/0게임개발/UDT3/output/demo_route_validation_v20_20261021');src=Path(r'D:/unity/project/UDT3/UDT3');clone=Path(r'D:/Temp/UDT3TrustQuestAudit_20261020');baseline=json.loads((out/'baseline/preservation_manifest.json').read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
settings=[]
for row in baseline['settings']:
 rel=row['path'];p=clone/rel;b=out/'baseline/clone'/rel
 if not b.exists() or sha(b)!=row['cloneHash']:raise RuntimeError('Settings baseline mismatch '+rel)
 before=sha(p);p.write_bytes(b.read_bytes());settings.append({'path':rel,'duringQaHash':before,'expectedBaselineHash':row['cloneHash'],'restoredHash':sha(p),'byteEqual':p.read_bytes()==b.read_bytes()})
(out/'validation/settings_restoration.json').write_text(json.dumps({'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'cloneOnly':True,'count':len(settings),'allByteRestored':all(r['byteEqual'] for r in settings),'rows':settings},ensure_ascii=False,indent=2),encoding='utf-8')
rows=[];changes=[];mismatch=[]
for old in baseline['sourceFiles']:
 rel=old['path'];p=src/rel;c=clone/rel
 current=sha(p) if p.exists() else None;cl=sha(c) if c.exists() else None
 row={'path':rel,'baselineSha':old['sha256'],'productionSha':current,'cloneSha':cl,'productionPreserved':current==old['sha256'],'cloneMatchesProduction':current==cl}
 rows.append(row)
 if not row['productionPreserved']:changes.append(row)
 if not row['cloneMatchesProduction']:mismatch.append(row)
expected={'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs','Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Combat.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs'}
allowedClone={'Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs','Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs'}
report={'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'baselineCount':len(rows),'productionChangedCount':len(changes),'productionPreservedCount':len(rows)-len(changes),'productionChanges':changes,'productionChangesExactlyApprovedFour':{r['path'] for r in changes}==expected,'cloneDifferences':mismatch,'cloneDifferencePathsExactlyPriorAuditAdapters':{r['path'] for r in mismatch}==allowedClone,'sourceRows':rows,'userSaveAccess':False,'productionEditorUsed':False}
(out/'validation/source_sync_manifest_final.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
shots=[]
for route in ['visit','train']:
 folder=Path('D:/CodexData/temp/UDT3-DemoRouteGui-20261021-'+route);dest=out/'validation/screenshots'/route;dest.mkdir(parents=True,exist_ok=True)
 for p in (folder/'screenshots').glob('*.png'):
  t=dest/p.name
  if t.exists() and t.read_bytes()!=p.read_bytes():raise RuntimeError('Evidence overwrite forbidden '+str(t))
  if not t.exists():shutil.copyfile(p,t)
  shots.append({'route':route,'path':str(t),'sha256':sha(t),'role':'first-alpha-frame-not-render-proof' if '900_actual_thanks_observed' in t.name else 'captured-native-frame'})
 for p in folder.glob('*thanks_observation_request.json'):
  t=out/'validation/observer_artifacts'/(route+'_'+p.name);t.parent.mkdir(exist_ok=True)
  if t.exists() and t.read_bytes()!=p.read_bytes():raise RuntimeError('Observer evidence differs')
  if not t.exists():shutil.copyfile(p,t)
(out/'validation/screenshot_manifest_final.json').write_text(json.dumps(shots,ensure_ascii=False,indent=2),encoding='utf-8')
logs=[]
for p in Path('D:/CodexData/temp').glob('unity-v20-*.log'):
 txt=p.read_text(encoding='utf-8-sig',errors='replace');patterns=['error CS','NullReferenceException','InvalidOperationException','^Exception:','SAVE BLOCKED','Save Blocked','Disk Save Failed'];counts={q:len(re.findall(q,txt,re.MULTILINE)) for q in patterns};logs.append({'path':str(p),'sha256':sha(p),'bytes':p.stat().st_size,'patterns':counts})
(out/'validation/unity_log_scan_final.json').write_text(json.dumps({'scope':'Bounded known v20 owned Editor logs. Compile/exception/save-failure patterns only; not all warning/audio/performance validation. Test IPC/viewport rejections are separately recorded.','logs':logs},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'settingsRestored':len(settings),'allSettingsEqual':all(r['byteEqual'] for r in settings),'sourceCount':len(rows),'changed':len(changes),'preserved':len(rows)-len(changes),'approvedChangesOnly':report['productionChangesExactlyApprovedFour'],'cloneExpectedAdaptersOnly':report['cloneDifferencePathsExactlyPriorAuditAdapters'],'screenshots':len(shots),'logPatternTotal':sum(sum(r['patterns'].values()) for r in logs)},ensure_ascii=False))
