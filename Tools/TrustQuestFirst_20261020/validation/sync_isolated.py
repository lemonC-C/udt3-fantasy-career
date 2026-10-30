"""Update only the owned isolated project with current scripts/content, keeping its separate PlayerSettings."""
from pathlib import Path
import hashlib, json, shutil
SOURCE=Path('D:/unity/project/UDT3/UDT3')
TARGET=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
assert TARGET.resolve()!=SOURCE.resolve() and SOURCE not in TARGET.parents and TARGET not in SOURCE.parents
assert 'companyName: UDT3_AutomatedAudit' in (TARGET/'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf-8-sig')
assert 'productName: TrustQuestFirst20261020' in (TARGET/'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf-8-sig')
if (TARGET/'Temp/UnityLockfile').exists():
    raise RuntimeError('Owned isolated Unity project is still open; wait for its normal exit.')
changed=[]; manifest={}
for folder in ['Assets/_UDT3/Scripts','Assets/_UDT3/Resources','Assets/_UDT3/Data']:
    for source in sorted((SOURCE/folder).rglob('*')):
        if not source.is_file() or source.suffix not in {'.cs','.json','.asset','.meta'}:
            continue
        relative=source.relative_to(SOURCE)
        content=source.read_bytes(); target=TARGET/relative
        manifest[relative.as_posix()]=hashlib.sha256(content).hexdigest()
        if not target.exists() or target.read_bytes()!=content:
            target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(content);changed.append(relative.as_posix())
evidence=SOURCE/'Tools/TrustQuestFirst_20261020/validation'
baseline=TARGET/'TrustQuestEvidence/genuine-save20-fixture.json'
if baseline.exists() and not (evidence/'genuine-save20-fixture.json').exists():
    shutil.copyfile(baseline,evidence/'genuine-save20-fixture.json')
(evidence/'isolated_source_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'copied_count':len(changed),'copied':changed,'source_files':len(manifest),'player_settings_preserved':True,'user_save_access':False},ensure_ascii=False,indent=2))
