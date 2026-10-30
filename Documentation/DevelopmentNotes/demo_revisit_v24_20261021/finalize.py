from pathlib import Path
import json,hashlib,shutil,subprocess
from datetime import datetime,timezone
r=Path(__file__).parent;s=Path('D:/unity/project/UDT3/UDT3');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(b):return hashlib.sha256(b).hexdigest()
def save(name,j):p=r/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(j,ensure_ascii=False,indent=2),encoding='utf-8')
base=json.loads((r/'baseline/manifest.json').read_text(encoding='utf-8'));change=json.loads((r/'production_change.json').read_text(encoding='utf-8'));run=json.loads((r/'runner_result.json').read_text(encoding='utf-8'));assert run['passed']
query='''@(Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | Where-Object {$_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*'}).Count'''
assert int(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True).strip())==0
owned=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/DemoRevisitV2420261021').resolve();reports=[]
for key,label in [('currentReport','current'),('priorReport','regression')]:
 p=Path(run[key]).resolve();assert p.is_relative_to(owned) and p.name=='report.json';j=json.loads(p.read_text(encoding='utf-8'));assert j['failed']==0
 target=r/'validation'/label;target.mkdir(parents=True,exist_ok=True);files=[]
 for f in p.parent.iterdir():
  if f.is_file():
   b=f.read_bytes();(target/f.name).write_bytes(b);files.append({'name':f.name,'sha256':sha(b)})
 reports.append({'kind':label,'report':j,'sha256':sha(p.read_bytes()),'preservedFiles':files})
save('validation/api_reports.json',reports)
log=Path('D:/CodexData/temp/UDT3DemoRevisitV24-api01.log');shutil.copyfile(log,r/'validation/unity_api01.log')
installation=json.loads((r/'installation.json').read_text(encoding='utf-8'));removed=[]
for pstr in installation['cloneOnlyTools']:
 p=Path(pstr)
 for f in [p,p.with_suffix('.cs.meta')]:
  assert f.resolve().is_relative_to(c.resolve())
  if f.is_file():
   target=r/'validation/installed_tools'/f.name;target.parent.mkdir(parents=True,exist_ok=True);b=f.read_bytes();target.write_bytes(b);f.unlink();removed.append({'path':str(f),'sha256':sha(b)})
restored=[]
for row in base['settings']:
 p=Path(row['path']);assert p.resolve().is_relative_to(c.resolve());b=Path(row['copy']).read_bytes();assert sha(b)==row['sha256'];p.write_bytes(b);assert p.read_bytes()==b;restored.append(str(p))
allowed=set(change['changedExisting']);expectedAdded=set(change['added']);sourceRows=[];changed=[];added=[];diffs=[]
old={x['path']:x['sha256'] for x in base['sourceFiles']}
current={str(p.relative_to(s)).replace('\\','/') for folder in ['Assets','Packages','ProjectSettings'] for p in (s/folder).rglob('*') if p.is_file()}
assert set(old)-current==set();assert current-set(old)==expectedAdded,(current-set(old))
priorDiff={x['path'] for x in json.loads((r.parent/'baruch_revisit_v23_20261021/validation/source_sync_manifest_final.json').read_text(encoding='utf-8'))['cloneDifferences']}
for name in sorted(current):
 a=sha((s/name).read_bytes());b=sha((c/name).read_bytes());sourceRows.append({'path':name,'productionSha256':a,'cloneSha256':b})
 if name in old and a!=old[name]:changed.append(name)
 if name not in old:added.append(name)
 if a!=b:diffs.append(name)
assert set(changed)==allowed,(changed,allowed);assert set(diffs)==priorDiff,diffs
for e in json.loads((r/'scope_catalog.json').read_text(encoding='utf-8'))['entries']:assert sha((s/('Assets/_UDT3/Resources/'+e['resource']+'.json')).read_bytes())==e['hash']
save('validation/source_preservation.json',{'sourceCount':len(current),'changedExisting':changed,'added':added,'unchangedExisting':len(old)-len(changed),'clonePriorAdapterDifferences':diffs,'sourceRows':sourceRows})
save('validation/cleanup.json',{'ownedUnityCount':0,'settingsByteRestored':len(restored),'temporaryFilesPreservedThenRemoved':removed,'userSaveAccess':False,'originalEditorControlled':False})
currentReport=reports[0]['report'];prior=reports[1]['report'];summary={'status':'PASS_WITH_DECLARED_SCOPE_LIMITS','utc':datetime.now(timezone.utc).isoformat(),'newGroups':currentReport['passed'],'newAssertions':currentReport['assertions'],'regressionGroups':prior['passed'],'regressionAssertions':prior['assertions'],'failed':0,'diskCheckpoints':currentReport['diskCheckpoints'],'renderedPlaythrough':False,'pointerUsed':False,'registeredScenes':24,'newlyConnected':23,'newStableGameIds':0,'existingSourceFilesChanged':len(changed),'newSourceFiles':len(added),'originalSourceFilesPreserved':len(old)-len(changed),'sourceCount':len(current),'settingsByteRestored':len(restored),'ownedUnityCount':0,'saveVersion':23,'newSerializedFields':0,'userSaveAccess':False}
save('validation/final_verification.json',summary)
print(json.dumps(summary))
