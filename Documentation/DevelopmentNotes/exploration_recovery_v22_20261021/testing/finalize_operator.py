from pathlib import Path
from datetime import datetime, timezone
import hashlib, json, shutil, subprocess, re

root=Path('N:/개인/0게임개발/UDT3/output/exploration_recovery_v22_20261021')
validation=root/'validation'
source=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
base=json.loads((root/'baseline/preservation_manifest.json').read_text(encoding='utf-8'))
sync=json.loads((validation/'source_sync_compile_01.json').read_text(encoding='utf-8'))
approved={r['path'] for r in sync['rows']}
adapters={'Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs','Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs'}
def digest(data):return hashlib.sha256(data).hexdigest()
def sha(path):return digest(path.read_bytes())
def save(name,data):
    target=validation/name
    assert not target.exists(),f'No overwrite: {target}'
    target.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')

query='''$u=@(Get-CimInstance Win32_Process -Filter "Name='Unity.exe'"); $o=@($u|Where-Object {$_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*'}); @{ownedCount=$o.Count;ownedPids=@($o|ForEach-Object {$_.ProcessId});originalPidsPresent=@($u|Where-Object {$_.ProcessId -in @(61628,42332)}|ForEach-Object {$_.ProcessId})}|ConvertTo-Json -Compress'''
process=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True))
assert process['ownedCount']==0,'Owned Editor must exit before settings restore.'
process.update({'utc':datetime.now(timezone.utc).isoformat(),'originalEditorControlled':False,'originalCommandLinesPrinted':False,'userSaveAccess':False,'guiExecutions':0})
save('process_preservation_final.json',process)

settings=[]
for row in base['settings']:
    relative=row['path'];backup=root/'baseline/clone'/relative;target=clone/relative
    raw=backup.read_bytes();assert digest(raw)==row['backupSha']
    before=sha(target);target.write_bytes(raw)
    settings.append({'path':relative,'beforeRestoreSha256':before,'baselineSha256':row['backupSha'],'restoredSha256':sha(target),'byteEqual':target.read_bytes()==raw})
extraSettings=sorted({p.relative_to(clone).as_posix() for p in (clone/'ProjectSettings').rglob('*') if p.is_file()}-{r['path'] for r in base['settings']})
assert len(settings)==29 and all(r['byteEqual'] for r in settings)
save('settings_restoration.json',{'utc':datetime.now(timezone.utc).isoformat(),'count':len(settings),'byteEqual':True,'originalProjectSettingsChanged':False,'extraSettings':extraSettings,'files':settings})

rows=[];changes=[];cloneDifferences=[]
for row in base['sourceFiles']:
    relative=row['path'];a=source/relative;b=clone/relative
    current=sha(a);other=sha(b) if b.exists() else None
    entry={'path':relative,'baselineSha256':row['sha256'],'productionSha256':current,'cloneSha256':other,'unchangedFromBaseline':current==row['sha256'],'cloneEqual':current==other}
    rows.append(entry)
    if not entry['unchangedFromBaseline']:changes.append(relative)
    if not entry['cloneEqual']:cloneDifferences.append({'path':relative,'productionSha256':current,'cloneSha256':other,'knownPriorAdapter':relative in adapters})
actualPaths={p.relative_to(source).as_posix() for folder in ['Assets','Packages','ProjectSettings'] for p in (source/folder).rglob('*') if p.is_file()}
oldPaths={r['path'] for r in base['sourceFiles']}
added=sorted(actualPaths-oldPaths);removed=sorted(oldPaths-actualPaths)
assert set(changes)==approved,(changes,approved)
assert not added and not removed
assert {r['path'] for r in cloneDifferences}==adapters,cloneDifferences
save('source_sync_manifest_final.json',{'utc':datetime.now(timezone.utc).isoformat(),'sourceCount':len(rows),'approvedChangeCount':len(changes),'preservedCount':len(rows)-len(changes),'changedPaths':changes,'addedPaths':added,'removedPaths':removed,'cloneDifferences':cloneDifferences,'allApprovedProductionFilesEqualClone':all(r['cloneEqual'] for r in rows if r['path'] in approved),'sourceRows':rows})

finalReport=validation/'exploration_recovery_api_02.json'
shutil.copyfile(finalReport,validation/'exploration_recovery_api_final.json')
report=json.loads(finalReport.read_text(encoding='utf-8'))
assert report['status']=='PASS' and report['passed']==12 and report['failed']==0
logs=[]
for filename in ['unity_compile_01.log','unity_compile_02.log','unity_api_01.log','unity_api_02.log']:
    text=(validation/filename).read_text(encoding='utf-8-sig',errors='replace')
    errors=re.findall(r'error (CS\d+): (.*)',text)
    unexpected=[line for line in text.splitlines() if re.search(r'NullReferenceException|Unhandled|AssertionException|V22 CASE FAIL|Scripts have compiler errors',line)]
    expected=[line for line in text.splitlines() if '[V22 expected owned save failure]' in line]
    logs.append({'path':str(validation/filename),'sha256':sha(validation/filename),'compilerErrorOccurrences':len(errors),'distinctCompilerErrors':sorted(set(code+': '+message for code,message in errors)),'unexpectedRelevantLines':unexpected,'expectedQaSaveFailureOccurrences':len(expected)})
save('unity_log_classification.json',{'scope':'Preserve historical first compile CS0246 and two intentional QA save-failure executions; final test errors are not conflated with historical/tool/expected failures.','logs':logs,'finalApiUnexpectedRelevantCount':len(logs[-1]['unexpectedRelevantLines']),'finalApiCompilerErrors':logs[-1]['compilerErrorOccurrences'],'finalApiExpectedQaSaveFailures':logs[-1]['expectedQaSaveFailureOccurrences']})

summary={'status':'OPERATOR_FINALIZED','utc':datetime.now(timezone.utc).isoformat(),'finalAuditSha256':sha(root/'ExplorationRecoveryV22Audit.cs.txt'),'finalApiReport':str(validation/'exploration_recovery_api_final.json'),'finalApiReportSha256':sha(validation/'exploration_recovery_api_final.json'),'passedGroups':report['passed'],'v22Assertions':report['assertions'],'v21RepresentativeAssertionsSeparate':report['priorAssertions'],'failedGroups':report['failed'],'normalizations':report['normalizations'],'ownedProcessCount':process['ownedCount'],'settingsRestoredCount':len(settings),'productionFileCount':len(rows),'approvedSourceChanges':len(changes),'otherProductionFilesPreserved':len(rows)-len(changes),'cloneKnownPriorAdapterCount':len(cloneDifferences),'renderedPlaythrough':False,'pointerInputUsed':False,'productionEditorUsed':False,'userSaveAccess':False}
save('operator_finalization.json',summary)
print(json.dumps(summary,ensure_ascii=False,indent=2))
