from pathlib import Path
from datetime import datetime, timezone
import hashlib, json, shutil, subprocess

workspace=Path('N:/개인/0게임개발/UDT3')
root=workspace/'output/baruch_revisit_v23_20261021'
source=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
v22=workspace/'output/exploration_recovery_v22_20261021/validation/source_sync_manifest_final.json'
v20=workspace/'output/demo_route_validation_v20_20261021'
def sha(data):return hashlib.sha256(data).hexdigest()
def dump(relative,data):
    p=root/relative;p.parent.mkdir(parents=True,exist_ok=True)
    assert not p.exists(),f'No overwrite: {p}'
    p.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
def copy_file(path,relative):
    raw=path.read_bytes();target=root/relative;target.parent.mkdir(parents=True,exist_ok=True)
    assert not target.exists(),f'No overwrite: {target}'
    target.write_bytes(raw)
    return {'source':str(path),'copy':str(target),'sha256':sha(raw),'bytes':len(raw),'copyByteEqual':target.read_bytes()==raw}

query='''$u=@(Get-CimInstance Win32_Process -Filter "Name='Unity.exe'");$o=@($u|Where-Object {$_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*'});@{ownedCount=$o.Count;originalPidsPresent=@($u|Where-Object {$_.ProcessId -in @(61628,42332)}|ForEach-Object {$_.ProcessId})}|ConvertTo-Json -Compress'''
process=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True))
assert process['ownedCount']==0
process.update({'utc':datetime.now(timezone.utc).isoformat(),'originalEditorControlled':False,'originalCommandLinesPrinted':False,'userSaveAccess':False})
dump('baseline/process_baseline.json',process)

prior=json.loads(v22.read_text(encoding='utf-8'))
rows=[];differences=[]
for old in prior['sourceRows']:
    relative=old['path'];raw=(source/relative).read_bytes();h=sha(raw)
    rows.append({'path':relative,'sha256':h,'bytes':len(raw),'v22FinalSha256':old['productionSha256'],'equalsV22Final':h==old['productionSha256']})
    if h!=old['productionSha256']:differences.append(relative)
assert len(rows)==3020

settings=[]
for p in sorted((clone/'ProjectSettings').rglob('*')):
    if not p.is_file():continue
    relative=p.relative_to(clone).as_posix();r=copy_file(p,'baseline/clone/'+relative)
    r.update({'path':relative,'productionSha256':sha((source/relative).read_bytes()),'cloneMatchesProduction':p.read_bytes()==(source/relative).read_bytes()})
    settings.append(r)
assert len(settings)==29 and all(s['cloneMatchesProduction'] for s in settings)
docs=[copy_file(workspace/name,'baseline/handoff/'+name) for name in ['HANDOFF_20261021.md','PROJECT_CONTEXT.md','NEW_CHAT_START_20261021.txt']]
agentChecks=[]
seen=set()
for folder in [workspace,source,clone]:
    for ancestor in [folder,*folder.parents]:
        path=ancestor/'AGENTS.md'
        if str(path) in seen:continue
        seen.add(str(path));entry={'path':str(path),'exists':path.is_file()}
        if path.is_file():entry.update(copy_file(path,'baseline/instructions/'+sha(str(path).encode())[:12]+'_AGENTS.md'))
        agentChecks.append(entry)
dump('baseline/preservation_manifest.json',{'utc':datetime.now(timezone.utc).isoformat(),'scope':'Before v23 clone launch or production sync','sourceCount':len(rows),'sourceFiles':rows,'changesSinceV22Final':differences,'settingsCount':len(settings),'settings':settings,'handoffDocuments':docs,'instructionChecks':agentChecks,'inlineUserInstruction':'앞으로를 염두에 두며 생각합니다. 돌려 말하지 않고 있는 그대로 말합니다. 섣부른 추측 금지합니다. Make sure to think step-by-step when answering.','cloneLaunched':False,'productionCopiedToClone':False,'qaProductPlanned':'BaruchRevisitV2320261021','productionEditorUsed':False,'userSaveAccess':False})

references=[]
for name in ['routes_expected.json','validation/baruch_revisit_root_cause_001.json','validation/baruch_revisit_root_cause_001.md','validation/route_comparison_A_stable_h0_h5_002.json','validation/route_settlement_ledgers_A_B_001.json']:
    references.append(copy_file(v20/name,'baseline/qa_references/reports/'+Path(name).name))
snapshots=[]
for stem in ['042_A_h3_plan_VWSR','043_A_h3_all4_complete','049_A_h5_all4_complete']:
    folder=v20/'validation/native_ui/visit';status=folder/(stem+'.json');raw=folder/(stem+'.save.json')
    j=json.loads(status.read_text(encoding='utf-8-sig'));s=j['status'];data=raw.read_bytes()
    assert s['company']=='UDT3_AutomatedAudit' and s['product']=='DemoRouteV20_visit_normal'
    assert s['disk']['sha256']==sha(data)==j['ownedSaveSnapshotSha256']
    assert s['disk']['runId']=='b1bdb7975cb641598890288892d84a89'
    a=copy_file(status,'baseline/qa_references/snapshots/'+status.name)
    b=copy_file(raw,'baseline/qa_references/snapshots/'+raw.name)
    screenshot=v20/'validation/screenshots/visit'/(stem+'.png')
    picture=copy_file(screenshot,'baseline/qa_references/screenshots/'+screenshot.name)
    snapshots.append({'stem':stem,'company':s['company'],'product':s['product'],'runId':s['disk']['runId'],'halfMonth':s['disk']['halfMonth'],'nextSlot':s['disk']['nextSlot'],'status':a,'rawSave':b,'screenshot':picture,'metadataShaMatchesRaw':True,'sourceSavePathOpened':False})
dump('baseline/qa_reference_catalog.json',{'scope':'Read-only copies under N; user/original persistent paths are never opened. Historical values and expected contract unchanged.','reports':references,'snapshots':snapshots,'knownDifferences':[{'halfMonth':3,'expectedBaruchAffinity':16,'observedBaruchAffinity':12,'delta':-4},{'halfMonth':5,'expectedBaruchAffinity':22,'observedBaruchAffinity':18,'delta':-4}],'noRetroactiveGrant':True,'naturalNewPlaythrough':False})
print(json.dumps({'sourceCount':len(rows),'changesSinceV22':differences,'settingsCount':len(settings),'documentCount':len(docs),'qaSnapshots':len(snapshots),'ownedProcesses':process['ownedCount'],'agentFilesFound':sum(1 for row in agentChecks if row['exists']),'cloneLaunchOrSync':False},ensure_ascii=False,indent=2))
