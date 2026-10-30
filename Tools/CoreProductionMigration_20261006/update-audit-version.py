from pathlib import Path
import json

frozen = set()
for name in ('CoreC01Phase7_20261006', 'CoreC02Phase7_20261006'):
    frozen.update(x['path'] for x in json.loads(Path('Tools', name, 'candidate-manifest.json').read_text(encoding='utf-8'))['sources'])
changes = []
for p in Path('Assets/_UDT3/Scripts/Editor').glob('*.cs'):
    s = p.read_text(encoding='utf-8')
    t = s.replace('SaveVersion:14', 'SaveVersion:15')
    t = t.replace('report.current.saveVersion != 14', 'report.current.saveVersion != 15')
    t = t.replace('report.saveVersion != 14', 'report.saveVersion != 15')
    t = t.replace('W1 must preserve the existing SaveVersion 14.', 'Current baseline audit requires the W4 SaveVersion 15 archive schema.')
    t = t.replace('| SaveVersion | 14 유지 |', '| SaveVersion | 15 — W4 archive schema |')
    t = t.replace('| SaveVersion / 실제 Core Import | 14 / HOLD |', '| SaveVersion / 이 legacy audit의 Import 권한 | 15 / HOLD |')
    # This is a downgrade fixture, not an assertion about an immutable v14 input.
    if p.name == 'RoutineDialogueAudit.cs':
        t = t.replace('\\\\s*14', '\\\\s*15')
    if t != s:
        assert p.as_posix() not in frozen, 'Frozen source: ' + str(p)
        p.write_text(t, encoding='utf-8')
        changes.append(p.as_posix())
Path('Tools/CoreProductionMigration_20261006/AUDIT-VERSION-REPORT-UPDATES.json').write_text(
    json.dumps({'saveVersion': 15, 'files': changes, 'frozenInputsUnchanged': True}, ensure_ascii=False, indent=2), encoding='utf-8')
print('Current audit reports updated:', len(changes))
