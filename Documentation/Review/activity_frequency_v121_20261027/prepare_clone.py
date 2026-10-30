from pathlib import Path
import difflib,hashlib,json,shutil,uuid

root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=['Assets/_UDT3/Scripts/Runtime/DemoLifeTendency.cs','Assets/_UDT3/Scripts/Runtime/DemoActivityTendency.cs',
       'Assets/_UDT3/Scripts/Runtime/DemoActivityTendency.cs.meta','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs',
       'Assets/_UDT3/Resources/Demo/ActivityTendencyObservationsV1.json','Assets/_UDT3/Resources/Demo/ActivityTendencyObservationsV1.json.meta']
v120=json.loads((out.parent/'life_frequency_v120_20261027/source_hash.json').read_text(encoding='utf-8'))
baseline={r['file']:r['sha256'] for r in v120}
v119=json.loads((root/'Tools/ContentLockV119_20261027/source_manifest.json').read_text(encoding='utf-8'))
for row in v119['files']:
    baseline.setdefault(row['path'],row['sha256'])
for relative,expected in baseline.items():
    if relative not in files:
        assert sha(root/relative)==expected,('Unexpected current source change',relative)
        assert (root/relative).read_bytes()==(clone/relative).read_bytes(),('Unexpected clone drift',relative)
diff=[]
for relative in files:
    source=root/relative;target=clone/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
    if not relative.endswith('.meta'):
        before=root/'Tools/ActivityFrequencyV121_20261027/before'/relative
        old=before.read_text(encoding='utf-8-sig').splitlines(keepends=True) if before.exists() else []
        diff.extend(difflib.unified_diff(old,source.read_text(encoding='utf-8-sig').splitlines(keepends=True),fromfile='before/'+relative,tofile='after/'+relative))
for name in ['ActivityFrequencyV121Audit.cs','WindowsV121Build.cs','LifeFrequencyV120Regression.cs']:
    target=clone/'Assets/_UDT3/Scripts/Editor'/name;shutil.copy2(out/name,target)
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'changes.diff').write_text(''.join(diff),encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=p,sha256=sha(root/p))for p in files],indent=2),encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
(out/'v120_baseline_sources.json').write_text(json.dumps(baseline,indent=2),encoding='utf-8')
print('Synced6 scoped source files; all other source matches v120/locked v119 baseline.')
