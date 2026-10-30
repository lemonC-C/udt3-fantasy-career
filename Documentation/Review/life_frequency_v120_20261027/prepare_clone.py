from pathlib import Path
import difflib,hashlib,json,shutil,uuid

root=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out=Path(__file__).resolve().parent
files=[
 'Assets/_UDT3/Scripts/Runtime/DemoLifeTendency.cs',
 'Assets/_UDT3/Scripts/Runtime/RunStateJsonSerializer.cs',
 'Assets/_UDT3/Scripts/State/RunState.cs',
 'Assets/_UDT3/Scripts/State/DemoChoiceHistory.cs',
 'Assets/_UDT3/Scripts/State/DemoChoiceHistory.cs.meta',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ChiefOnboarding.cs',
 'Assets/_UDT3/Scripts/Editor/DemoFeedbackV92Audit.cs',
 'Assets/_UDT3/Resources/Demo/LifeChoiceObservationsV2.json',
 'Assets/_UDT3/Resources/Demo/LifeChoiceObservationsV2.json.meta']
baseline=json.loads((root/'Tools/ContentLockV119_20261027/source_manifest.json').read_text())
rows=baseline.get('files',baseline.get('entries'))
changed=[]
for row in rows:
    src=root/row['path']
    if hashlib.sha256(src.read_bytes()).hexdigest()!=row['sha256']:
        assert row['path'] in files,('Unexpected source change',row['path'])
        changed.append(row['path'])
    elif row['path'] not in files:
        target=clone/row['path']
        assert target.exists() and target.read_bytes()==src.read_bytes(),('Unchanged clone drift',row['path'])
diff=[]
for relative in files:
    source=root/relative; before=root/'Tools/LifeFrequencyV120_20261027/before'/relative
    target=clone/relative; target.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(source,target)
    if source.suffix not in ('.meta',):
        old=before.read_text(encoding='utf-8-sig').splitlines(keepends=True) if before.exists() else []
        diff.extend(difflib.unified_diff(old,source.read_text(encoding='utf-8-sig').splitlines(keepends=True),fromfile='before/'+relative,tofile='after/'+relative))
for name in ('LifeFrequencyV120Audit.cs','WindowsV120Build.cs'):
    target=clone/'Assets/_UDT3/Scripts/Editor'/name
    shutil.copy2(out/name,target)
    if not Path(str(target)+'.meta').exists():
        Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'changes.diff').write_text(''.join(diff),encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest()) for p in files],indent=2),encoding='utf-8')
print('Synced10 scoped files. All other frozen source matches baseline and owned clone.')
