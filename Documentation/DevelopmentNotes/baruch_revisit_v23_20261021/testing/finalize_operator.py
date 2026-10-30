from pathlib import Path
from datetime import datetime,timezone
import json,hashlib,subprocess,shutil,re

root=Path('N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021');v=root/'validation'
source=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
base=json.loads((root/'baseline/preservation_manifest.json').read_text(encoding='utf-8'))
sync=json.loads((v/'source_sync_compile_01.json').read_text(encoding='utf-8'));approved={r['path'] for r in sync['rows']}
adapters={'Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs','Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs'}
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def dump(name,data):
    p=v/name;assert not p.exists();p.parent.mkdir(parents=True,exist_ok=True)
    p.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
query='''$u=@(Get-CimInstance Win32_Process -Filter "Name='Unity.exe'");$o=@($u|Where-Object {$_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*'});@{ownedCount=$o.Count;ownedPids=@($o|ForEach-Object {$_.ProcessId});originalPidsPresent=@($u|Where-Object {$_.ProcessId -in @(61628,42332)}|ForEach-Object {$_.ProcessId})}|ConvertTo-Json -Compress'''
process=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True));assert process['ownedCount']==0
process.update({'utc':datetime.now(timezone.utc).isoformat(),'originalEditorControlled':False,'originalCommandLinesPrinted':False,'userSaveAccess':False,'guiExecutions':0})
dump('process_preservation_final.json',process)

tools=[];editor=clone/'Assets/_UDT3/Scripts/Editor'
for stem in ['BaruchRevisitV23Audit','BaruchRevisitV23Runner','BaruchRevisitV23Compile']:
    for suffix in ['.cs','.cs.meta']:
        p=editor/(stem+suffix);assert p.is_file() and p.resolve().parent==editor.resolve()
        target=v/'installed_tools'/p.name;assert not target.exists();target.parent.mkdir(parents=True,exist_ok=True);raw=p.read_bytes();target.write_bytes(raw);h=sha(p)
        assert sha(target)==h;p.unlink();tools.append({'source':str(p),'preserved':str(target),'sha256':h,'removedFromOwnedClone':not p.exists()})
dump('temporary_tool_cleanup.json',{'count':len(tools),'onlyV23OwnedHelperFiles':True,'files':tools})

settings=[]
for row in base['settings']:
    relative=row['path'];backup=root/'baseline/clone'/relative;target=clone/relative;assert sha(backup)==row['sha256']
    before=sha(target);target.write_bytes(backup.read_bytes());settings.append({'path':relative,'beforeRestoreSha256':before,'baselineSha256':row['sha256'],'restoredSha256':sha(target),'byteEqual':target.read_bytes()==backup.read_bytes()})
extra=sorted({p.relative_to(clone).as_posix() for p in (clone/'ProjectSettings').rglob('*') if p.is_file()}-{r['path'] for r in base['settings']})
assert len(settings)==29 and all(r['byteEqual'] for r in settings) and not extra
dump('settings_restoration.json',{'count':29,'byteEqual':True,'extraSettings':extra,'files':settings,'originalProjectSettingsChanged':False})

rows=[];changes=[];differences=[]
for old in base['sourceFiles']:
    relative=old['path'];a=sha(source/relative);b=sha(clone/relative) if (clone/relative).is_file() else None
    rows.append({'path':relative,'baselineSha256':old['sha256'],'productionSha256':a,'cloneSha256':b,'unchangedFromBaseline':a==old['sha256'],'cloneEqual':a==b})
    if a!=old['sha256']:changes.append(relative)
    if a!=b:differences.append({'path':relative,'productionSha256':a,'cloneSha256':b,'knownPriorAdapter':relative in adapters})
actual={p.relative_to(source).as_posix() for folder in ['Assets','Packages','ProjectSettings'] for p in (source/folder).rglob('*') if p.is_file()};original={r['path'] for r in base['sourceFiles']}
assert set(changes)==approved and actual==original and {r['path'] for r in differences}==adapters
dump('source_sync_manifest_final.json',{'sourceCount':len(rows),'approvedChangeCount':len(changes),'preservedCount':len(rows)-len(changes),'changedPaths':changes,'addedPaths':sorted(actual-original),'removedPaths':sorted(original-actual),'cloneDifferences':differences,'allApprovedProductionFilesEqualClone':all(r['cloneEqual'] for r in rows if r['path'] in approved),'sourceRows':rows})

refs=json.loads((root/'baseline/qa_reference_catalog.json').read_text(encoding='utf-8'));preserved=[]
items=list(refs['reports'])
for row in refs['snapshots']:items.extend([row['status'],row['rawSave'],row['screenshot']])
for item in items:
    originalFile=Path(item['source']);copy=Path(item['copy']);a=sha(originalFile);b=sha(copy)
    assert a==b==item['sha256'];preserved.append({'source':str(originalFile),'copy':str(copy),'sha256':a,'unchanged':True})
dump('historical_qa_preservation.json',{'files':preserved,'count':len(preserved),'old043ObservedAffinity':12,'old049ObservedAffinity':18,'old043ExpectedAffinity':16,'old049ExpectedAffinity':22,'expectationsLowered':False,'retroactiveGrant':False})

logRows=[]
for name in ['unity_compile_01.log','unity_compile_02.log','unity_api_01.log']:
    text=(v/name).read_text(encoding='utf-8-sig',errors='replace');errors=re.findall(r'error (CS\d+): (.*)',text)
    unexpected=[x for x in text.splitlines() if re.search(r'NullReferenceException|Unhandled|AssertionException|V23 CASE FAIL|Scripts have compiler errors',x)]
    expected=[x for x in text.splitlines() if '[V23 expected owned save failure]' in x]
    logRows.append({'path':str(v/name),'sha256':sha(v/name),'compilerErrorOccurrences':len(errors),'distinctCompilerErrors':sorted(set(x+': '+y for x,y in errors)),'unexpectedRelevantLines':unexpected,'expectedQaSaveFailures':len(expected)})
assert logRows[-1]['compilerErrorOccurrences']==0 and not logRows[-1]['unexpectedRelevantLines'] and logRows[-1]['expectedQaSaveFailures']==1
dump('unity_log_classification.json',{'logs':logRows,'historicalCompileErrorDistinct':1,'historicalCompileError':'CS0619 obsolete GetInstanceID; fixed before final test','finalApiUnexpectedRelevantCount':0,'finalApiExpectedQaSaveFailures':1,'wholeHistoryClaimedErrorFree':False})
report=json.loads((v/'baruch_revisit_api_01.json').read_text(encoding='utf-8'));assert report['status']=='PASS' and report['passed']==12 and report['assertions']==1307 and report['failed']==0
shutil.copyfile(v/'baruch_revisit_api_01.json',v/'baruch_revisit_api_final.json')
final={'status':'PASS_WITH_DECLARED_SCOPE_LIMITS','utc':datetime.now(timezone.utc).isoformat(),'scope':'Baruch Stage0 A1 production connection; batch API/host validation only','testGroups':12,'assertions':1307,'failedGroups':0,'finalApiReport':str(v/'baruch_revisit_api_final.json'),'finalApiReportSha256':sha(v/'baruch_revisit_api_final.json'),'finalAuditSha256':sha(root/'testing/BaruchRevisitV23Audit.cs.txt'),'genuine042DerivedHalf3Affinity':16,'genuine043HistoricalAffinityUnchanged':12,'genuine049HistoricalAffinityUnchanged':18,'derivedHalf5To22Retested':False,'natural24SlotNewPlaythrough':False,'renderedPlaythrough':False,'pointerInputUsed':False,'ownedUnityProcesses':0,'cloneSettingsByteRestored':29,'temporaryV23ToolFilesPreservedThenRemoved':len(tools),'productionSourceFiles':len(rows),'approvedProductionChanges':len(changes),'otherProductionFilesPreserved':len(rows)-len(changes),'sourceOrContentNewFiles':0,'existingCloneAdapterDifferences':2,'originalEditorControlled':False,'userSaveAccess':False,'historicalCompilerIssuePreserved':'CS0619 GetInstanceID','expectedQaSaveFailureTestCount':1}
dump('final_verification.json',final)
print(json.dumps(final,ensure_ascii=False,indent=2))
