from pathlib import Path
import hashlib, json, shutil

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
REVIEW=Path('D:/unity/project/UDT3/Review/festival_input_fix_20261116')
BUILD=Path('D:/Temp/UDT3PrepolishPrivateBuild_20261116_FestivalFix')
DEST=Path('D:/unity/project/UDT3/Builds/UDT3_FullAlpha_FestivalFix_20261116')
REL=Path('Assets/_UDT3/Scripts/UI/SceneFlowCurtain.cs')

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def write(p,data):p.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

build=read(BUILD/'prepolish-windows-build.json')
assert build['result']=='Succeeded' and build['errors']==0 and build['settingsRestoredExact']
assert build['sourceScenesUnchanged'] and build['projectSettingsUnchanged']
assert build['status'].startswith('BUILD_PASS') and not build['failure']
proof=read(REVIEW/'native-ui-20261116-133417/completion-proof.json')
assert proof['status']=='PASS' and proof['contests']==4 and proof['pointerClicks']==26
assert proof['curtainChecks']==9 and proof['nextHalfMonth']==4 and proof['ownerSaveAccess'] is False
before=read(REVIEW/'native-ui-20261116-132556/ui-audit.json')
assert before['status']=='FAIL' and '검정막 · 입력 보호' in before['error']
after=read(REVIEW/'native-ui-20261116-132858/ui-audit.json')
assert after['status']=='PASS'
assert sha(ROOT/REL)==sha(CLONE/REL)
assert not DEST.exists(), 'Preserve earlier packages; destination must be fresh'
names=['UDT3_FullAlpha.exe','UDT3_FullAlpha_Data','UnityPlayer.dll','UnityCrashHandler64.exe','MonoBleedingEdge','D3D12','dstorage.dll','dstoragecore.dll']
assert all((BUILD/name).exists() for name in names)
DEST.mkdir(parents=True)
for name in names:
    src,dst=BUILD/name,DEST/name
    if src.is_dir():shutil.copytree(src,dst)
    else:shutil.copy2(src,dst)
files=[]
for p in sorted(DEST.rglob('*')):
    if not p.is_file():continue
    rel=p.relative_to(DEST)
    assert sha(p)==sha(BUILD/rel)
    files.append({'path':rel.as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)})
report={
    'status':'PASS','date':'2026-11-16','issue':'Spring festival selection blocked by invisible scene curtain',
    'rootCause':'Fade called Set(0) while IsAnimating was still true, leaving the full-screen transparent image raycastTarget enabled after the animation returned.',
    'change':'Finish animation ownership before the final opacity/input refresh; preserve explicit route Block(true) separately until Block(false) or Cancel.',
    'runtimeSource':REL.as_posix(),'sourceSha256':sha(ROOT/REL),'beforeSha256':sha(ROOT/'Tools/FestivalInputFix_20261116/before/SceneFlowCurtain.cs'),
    'beforeNativeRaycastFailure':'native-ui-20261116-132556/ui-audit.json',
    'afterNativeMenuClick':'native-ui-20261116-132858/ui-audit.json',
    'completionProof':proof,'completionEvidence':'native-ui-20261116-133417/completion-proof.json',
    'testScopeNote':'Earlier probe ui-audit.json reports were generated from a general UI template and retain unused finale metadata. Only their explicitly run festival branch is relevant. The clean completion-proof.json is authoritative for this task. The initial completion probe attempted a pointer click before the reactivated graphic reached a later rendered frame; it was corrected by waiting for stable native phase/frame readiness, without a runtime change.',
    'saveSchemaChanged':False,'saveMigrationRequired':False,'ownerSaveAccess':False,'publicDemoChanged':False,
    'buildResult':build['result'],'buildErrors':build['errors'],'buildWarnings':build['warnings'],
    'buildEvidence':str(BUILD/'prepolish-windows-build.json'),'buildPlayerExecutionClaimed':False,
    'validationScope':'Unity Editor native EventSystem.RaycastAll + first-hit IPointerClickHandler and actual OnGUI/world/combat progression; axes selected through the public native combat API. No physical OS mouse, no Owner save read/write, no fresh standalone runtime smoke claim.',
    'packagePath':str(DEST),'executable':str(DEST/'UDT3_FullAlpha.exe'),
    'packageFiles':len(files),'packageBytes':sum(x['bytes'] for x in files),'packageFingerprints':files
}
write(REVIEW/'fix-verification.json',report)
shutil.copy2(BUILD/'prepolish-windows-build.json',REVIEW/'windows-build-receipt.json')
write(DEST/'FESTIVAL_INPUT_FIX_RECEIPT.json',{k:v for k,v in report.items() if k!='packageFingerprints'})
print(json.dumps({k:report[k] for k in ['status','buildErrors','buildWarnings','packageFiles','packageBytes','executable']},ensure_ascii=False))
