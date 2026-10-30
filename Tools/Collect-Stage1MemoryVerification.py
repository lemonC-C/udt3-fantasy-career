"""Collect isolated Unity evidence and verify unchanged canon/source parity."""
from pathlib import Path
import hashlib
import json
import re
from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Tools/GaiusStage1Memory_20261004'
ISO = Path('D:/CodexData/temp/UDT3-STAGE1-20261004/Project')
specs = [('audit-03','stage1-memory-play')] + [('final-'+phase,phase) for phase in [
    'regression','work-foundation','stage1-memory-foundation','stage1-entry-foundation',
    'npc-auto-foundation','stage1-entry-play','npc-auto-play']]
specs.append(('final-transition-check','stage1-entry-play'))
checks = []
for folder, phase in specs:
    path = OUT / folder / (phase + '.log')
    text = path.read_text(encoding='utf-8-sig', errors='replace')
    assert (path.parent / (phase + '-exit-code.txt')).read_text(encoding='utf-8-sig').strip() == '0'
    assert not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL', text), phase
    summaries = [line for line in text.splitlines() if 'AUDIT PASS' in line or 'REGRESSION PASS' in line]
    assert summaries, phase
    checks.append(dict(phase=phase, evidence=folder, summaries=summaries,
                       sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
assert 'TextReveal:NormalHoldEarlyClickReleasePASS' in str(checks)
assert 'STAGE1 MEMORY AUDIT PASS' in str(checks)
screens = list((OUT/'audit-03/screenshots').glob('*.png')) + list(OUT.glob('final-*/screenshots/*.png'))
assert len(screens)==105,len(screens)
for path in screens:
    with Image.open(path) as im:
        im.load()
        assert im.width >= 790 and im.height >= 470
        assert max(ImageStat.Stat(im.convert('RGB')).stddev) > 10
source_checks = json.loads((OUT/'source-validation.json').read_text(encoding='utf-8'))
assert source_checks['scenes']==3 and source_checks['branches']==9 and source_checks['newStableIds']==0
for item in source_checks['scenesVerified']:
    matches=[p for p in (ROOT/'Assets/_UDT3/Resources/Stage1MemoryTests').glob('*.json')
             if json.loads(p.read_text(encoding='utf-8'))['sceneId']==item['sceneId']]
    assert len(matches)==1 and hashlib.sha256(matches[0].read_bytes()).hexdigest()==item['outputSha256']
prior=json.loads((ROOT/'Tools/VisitPointer_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in prior['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((ROOT/name).read_bytes()).hexdigest()==digest,name
hashes = {}
for path in list((ROOT / 'Assets/_UDT3/Scripts').rglob('*.cs')) + list((ROOT / 'Assets/_UDT3/Resources').rglob('*.json')):
    relative = path.relative_to(ROOT)
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    assert hashlib.sha256((ISO / relative).read_bytes()).hexdigest() == digest, relative
    hashes[relative.as_posix()] = digest
report = dict(status='PASS', saveVersion=13, unityExecutions=len(checks), checks=checks,
              screenshots=len(screens), csharpErrors=0, csharpWarnings=0,
              memorySource=source_checks, priorResourcesJsonUnchanged=True, testedSourceSha256=hashes,
              boundary='Explicit Stage1 memory test only; natural relationship progression not added. Old opening provenance remains unknown. C01-C18 responsibility/MBTI revision not applied. Physical mobile device not tested.',
              earlierAttempt='audit-02 memory Play failed when the isolated GameView resize deadline expired; logs retained. Background audit execution and bounded viewport recovery added, audit-03 passed.')
(OUT / 'verification-summary.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(f'PASS: {len(checks)} Unity runs / {len(screens)} screenshots / 3 memory variants / Save13')
