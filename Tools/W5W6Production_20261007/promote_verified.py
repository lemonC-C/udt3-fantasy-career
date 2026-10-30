"""Promote only the internally verified assets; preserve old slots and two-event schedules."""
import hashlib
import json
import shutil
from pathlib import Path

MAIN = Path('D:/unity/project/UDT3/UDT3')
AUDIT = Path('D:/CodexData/temp/UDT3-C05-20261007')
ROOT = MAIN / 'Tools/W5W6Production_20261007'

for filename in ['calendar-pass.json', 'grouping-pass.json', 'quick-play-report.json', 'promotion-pass.json']:
    path = AUDIT / 'Tools/W5W6Production_20261007/evidence' / filename
    data = json.loads(path.read_text(encoding='utf-8'))
    assert data['status'] == 'PASS', (filename, data)
    shutil.copy2(path, ROOT / 'evidence' / filename)
full = json.loads((ROOT / 'evidence/final-full18-play-report.json').read_text(encoding='utf-8'))
assert full['status'] == 'PASS' and full['activities'] == 480 and full['completedCores'] == 18
regression = (ROOT / 'regression.log').read_text(encoding='utf-8', errors='replace')
assert 'W5W6 SAVE/ACTIVITY REGRESSION PASS' in regression

paths = [f'Assets/_UDT3/Data/CoreEvents/C{n:02}_Phase7.asset' for n in range(1, 19)]
paths += ['Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Full18.asset',
          'Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset',
          'Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset',
          'Assets/_UDT3/Scenes/HalfMonthFull18PlayTest.unity']

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

preserved = ['Assets/Scenes/Bootstrap.unity',
             'Assets/_UDT3/Data/System/LifeCoreSchedule_Phase7Seed.asset',
             'Assets/_UDT3/Scenes/HalfMonthPhase7SeedPlayTest.unity']
before = {p: sha(MAIN / p) for p in preserved}
for relative in paths:
    source, target = AUDIT / relative, MAIN / relative
    assert source.exists() and Path(str(source) + '.meta').exists(), relative
    source_meta, target_meta = Path(str(source) + '.meta'), Path(str(target) + '.meta')
    if target_meta.exists():
        assert source_meta.read_text() == target_meta.read_text(), f'Existing GUID changed: {relative}'

promoted = []
for relative in paths:
    source, target = AUDIT / relative, MAIN / relative
    target.parent.mkdir(parents=True, exist_ok=True)
    if target.exists():
        backup = ROOT / 'before' / relative
        backup.parent.mkdir(parents=True, exist_ok=True)
        if not backup.exists(): shutil.copy2(target, backup)
    shutil.copy2(source, target)
    meta = Path(str(target) + '.meta')
    if not meta.exists(): shutil.copy2(Path(str(source) + '.meta'), meta)
    assert sha(source) == sha(target)
    promoted.append({'path': relative, 'sha256': sha(target)})
assert before == {p: sha(MAIN / p) for p in preserved}
report = {'status': 'PROMOTED_VERIFIED', 'saveVersion': 16, 'assets': promoted,
          'protectedOldScenesAndSchedules': before, 'ownerSavesTouched': False,
          'ownerPlay': 'PENDING', 'fPolicy': 'NOT_AUTO_ACTIVATED'}
(ROOT / 'promotion-manifest.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(f'PASS: {len(promoted)} verified assets promoted; old calendar/scene bytes and all Owner saves preserved.')
