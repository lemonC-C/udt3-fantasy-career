"""Collect isolated Unity evidence and verify unchanged canon/source parity."""
from pathlib import Path
import hashlib
import json
import re
from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Tools/VisitPointer_20261004'
ISO = Path('D:/CodexData/temp/UDT3-STAGE1-20261004/Project')
specs = [('audit-01', 'stage1-entry-play'), ('audit-02', 'npc-auto-play'),
         ('audit-03', 'stage1-entry-play'), ('audit-04', 'regression'), ('audit-05', 'absence-play')]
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
assert 'PointerGate:MouseTouchHoldCancelChoicePASS' in str(checks[2])
screens = list(OUT.glob('audit-*/screenshots/*.png'))
for path in screens:
    with Image.open(path) as im:
        im.load()
        assert im.width >= 790 and im.height >= 470
        assert max(ImageStat.Stat(im.convert('RGB')).stddev) > 10
source = json.loads((ROOT / 'Tools/GaiusStage1Entry_20261004/ctx3-source-audit.json').read_text(encoding='utf-8-sig'))
source_checks = []
for entry in source['entries']:
    path = ROOT / 'Assets/_UDT3/Resources/VisitGreetings' / (entry['label'] + '.json')
    if entry['status'] != 'RESTORED_APPROVED_SOURCE':
        assert not path.exists()
        continue
    definition = json.loads(path.read_text(encoding='utf-8'))
    assert definition['greetingId'] == entry['label']
    assert [line['text'] for line in definition['lines'] if line['speakerKind'] == 'Dialogue'] == entry['quotes']
    for line in definition['lines']:
        assert any(row['text'] in (line['text'], entry['npc'] + ' | ' + line['text'],
                                  '연출 | ' + line['text'], '안내 | ' + line['text']) for row in entry['rows'])
        assert line['speakerKind'] == 'Narration' or line['speakerId'] == definition['npcId']
    source_checks.append(dict(id=definition['greetingId'], lines=len(definition['lines'])))
assert len(source_checks) == 12 and sum(item['lines'] for item in source_checks) == 41
prior = json.loads((ROOT / 'Tools/GaiusStage1Entry_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name, digest in prior['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((ROOT / name).read_bytes()).hexdigest() == digest, name
hashes = {}
for path in list((ROOT / 'Assets/_UDT3/Scripts').rglob('*.cs')) + list((ROOT / 'Assets/_UDT3/Resources').rglob('*.json')):
    relative = path.relative_to(ROOT)
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    assert hashlib.sha256((ISO / relative).read_bytes()).hexdigest() == digest, relative
    hashes[relative.as_posix()] = digest
report = dict(status='PASS', saveVersion=12, unityExecutions=len(checks), checks=checks,
              screenshots=len(screens), csharpErrors=0, csharpWarnings=0,
              sourceGreetings=source_checks, priorResourcesJsonUnchanged=True, testedSourceSha256=hashes,
              boundary='Pointer processing exercised in Unity Play by injected mouse/touch values; physical mobile device not tested. CTX3 presentation replays from first line after reload; no effects or serialized cursor.')
(OUT / 'verification-summary.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(f'PASS: {len(checks)} Unity runs / {len(screens)} screenshots / 12 greetings, 41 exact lines / Save12')
