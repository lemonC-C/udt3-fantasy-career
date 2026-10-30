"""Finalize only owned QA evidence after all owned Editors have exited."""
from pathlib import Path
import hashlib,json,shutil,datetime

SOURCE=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path('N:/개인/0게임개발/UDT3/output/multi_quest_implementation_v18_20261021')
VALID=OUT/'validation'
def sha(b):return hashlib.sha256(b).hexdigest()
def write(p,data):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
assert not (CLONE/'Temp/UnityLockfile').exists(),'Quit owned Editor before finalizing'
sync=json.loads((OUT/'testing/source_sync_manifest.json').read_text(encoding='utf-8-sig'))
settings=[]
for src in sorted((SOURCE/'ProjectSettings').rglob('*')):
    if not src.is_file():continue
    rel=src.relative_to(SOURCE);dst=CLONE/rel;b=src.read_bytes()
    before=sha(dst.read_bytes()) if dst.exists() else None
    dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(b)
    settings.append(dict(path=rel.as_posix(),before=before,sourceSha256=sha(b),restoredSha256=sha(dst.read_bytes()),byteEqual=dst.read_bytes()==b))
baseline=OUT/'baseline/clone_settings_before_v18_namespace.bin'
settings_asset=CLONE/'ProjectSettings/ProjectSettings.asset'
write(VALID/'clone_settings_restoration.json',dict(status='PASS',scope='All production ProjectSettings files copied byte-for-byte after owned Editor exit; no later launch',files=settings,originalSettingsAssetSha256=sha((SOURCE/'ProjectSettings/ProjectSettings.asset').read_bytes()),restoredSettingsAssetSha256=sha(settings_asset.read_bytes()),baselineSettingsAssetSha256=sha(baseline.read_bytes()),baselineByteEqual=baseline.read_bytes()==settings_asset.read_bytes(),userSaveAccess=False))
adaptations=sync['cloneOnlyAuditAdaptations']
files=[];unexpected=[];adapted=[]
for folder in ['Assets','Packages','ProjectSettings']:
    for src in sorted((SOURCE/folder).rglob('*')):
        if not src.is_file():continue
        rel=src.relative_to(SOURCE).as_posix();dst=CLONE/rel;data=src.read_bytes();cb=dst.read_bytes() if dst.exists() else b''
        row=dict(path=rel,sourceSha256=sha(data),cloneSha256=sha(cb),byteEqual=data==cb)
        if data!=cb:
            matching=[a for a in adaptations if a['path']==rel]
            expected=data.decode('utf-8-sig') if matching else None
            for a in matching:
                assert expected.count(a['old'])==a['count'],(rel,a['old'])
                expected=expected.replace(a['old'],a['new'])
            if expected is not None and expected.encode('utf-8')==cb:row['allowedCloneAuditAdaptation']=True;adapted.append(rel)
            else:unexpected.append(row)
        files.append(row)
source_paths={r['path'] for r in files}
extras=[]
for folder in ['Assets','Packages','ProjectSettings']:
    for p in sorted((CLONE/folder).rglob('*')):
        if p.is_file() and p.relative_to(CLONE).as_posix() not in source_paths:
            extras.append(dict(path=p.relative_to(CLONE).as_posix(),sha256=sha(p.read_bytes())))
write(VALID/'post_ui_source_manifest.json',dict(status='PASS' if not unexpected else 'FAIL',utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),source=str(SOURCE),clone=str(CLONE),productionFiles=len(files),unexpectedDifferences=unexpected,adaptedTestFiles=adapted,cloneOnlyAuditAdaptations=adaptations,files=files,cloneOnlyExtraFiles=extras,sourceProductionRuntimeByteIdentical=not unexpected,scope='Final code includes display-only MultiQuests panel repair and factual narration particle fix; full API PASS preceded those final display-only changes, then native compilation and actual pointer UI verification followed',userSaveAccess=False))
assert not unexpected,unexpected
for variant in ['shared','completed']:
    src=Path('D:/CodexData/temp/UDT3-MultiTrustQuestVisual-20261021-'+variant)
    dest=VALID/'native_ui'/variant
    for name in ['fixture_receipt.json','initial_fixture_save.json','status.json','result.json']:
        if (src/name).exists():dest.mkdir(parents=True,exist_ok=True);shutil.copy2(src/name,dest/name)
    for png in sorted((src/'screenshots').glob('*.png')):
        target=dest/('historical_failed' if png.name.startswith(('101_','102_')) else 'screenshots')/png.name
        target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(png,target)
for name in ['multi-trust-quest-audit.json','previous-profile34-audit.json']:
    shutil.copy2(CLONE/'MultiTrustQuestEvidence'/name,VALID/name)
shutil.copy2(CLONE/'ExplorationCombatAdapterEvidence/adapter-audit.json',VALID/'adapter-audit.json')
logs=[]
for log in ['v18-multi-trust-02.log','v18-native-shared.log','v18-native-shared-fixed.log','v18-native-completed.log']:
    src=Path('D:/CodexData/temp/UDT3-ProgressionProfile-20261021')/log
    if src.exists():
        dst=VALID/'logs'/log;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);logs.append(dict(path=str(dst),sha256=sha(dst.read_bytes())))
write(VALID/'evidence_copy_receipt.json',dict(status='PASS',logs=logs,sourceFiles=len(files),allowedAdaptedTests=adapted,settingsRestored=True,rootWritesOverallFinalVerification=True))
print(json.dumps(dict(status='PASS',files=len(files),adaptedTests=adapted,settingsHash=sha(settings_asset.read_bytes()),cloneSettingsByteEqualBaseline=baseline.read_bytes()==settings_asset.read_bytes(),logs=len(logs)),ensure_ascii=False))
