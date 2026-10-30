from pathlib import Path
import hashlib
import json
import shutil
import uuid

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path(__file__).resolve().parent
assert (CLONE/'ProjectSettings/ProjectVersion.txt').exists()
new_files=[
    'Assets/_UDT3/Scripts/Runtime/ActivityDayPresentation.cs',
    'Assets/_UDT3/Scripts/Editor/ActivityDayPresentationAudit.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs',
    'Assets/_UDT3/Scripts/UI/ActivityPerformerMedia.cs',
    'Assets/_UDT3/Resources/ActivityPerformerMedia.asset']
for rel in new_files:
    p=ROOT/rel
    assert p.exists()
    meta=Path(str(p)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')

manifest=[]
for p in (ROOT/'Assets/_UDT3').rglob('*'):
    if not p.is_file() or p.suffix not in ('.cs','.meta','.asset','.json','.unity'):continue
    rel=p.relative_to(ROOT)
    dest=CLONE/rel
    sha=hashlib.sha256(p.read_bytes()).hexdigest()
    copied=not dest.exists() or hashlib.sha256(dest.read_bytes()).hexdigest()!=sha
    if copied:
        dest.parent.mkdir(parents=True,exist_ok=True)
        shutil.copy2(p,dest)
    manifest.append(dict(path=str(rel).replace('\\','/'),sha256=sha,copied=copied))
(OUT/'source_sync.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')

# Disable only the three known autonomous smoke harnesses in the owned clone.
# Their production sources and metas remain unchanged and are restored after building.
for rel in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs',
            'Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs',
            'Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (CLONE/rel).write_text('#if UNITY_EDITOR\n'+(ROOT/rel).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')

for name,subdir in [('WindowsV106Build.cs','Editor'),('WindowsV106Probe.cs','Debug')]:
    source=OUT/name
    assert source.exists(),f'Builder/probe is not ready: {source}'
    dest=CLONE/'Assets/_UDT3/Scripts'/subdir/name
    shutil.copy2(source,dest)
    Path(str(dest)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
print(json.dumps(dict(files=len(manifest),copied=sum(x['copied'] for x in manifest),sourceProjectUnopened=True),ensure_ascii=False))
