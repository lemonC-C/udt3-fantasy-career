from pathlib import Path
import hashlib, json

workspace = Path('N:/개인/0게임개발/UDT3')
root = workspace / 'output/baruch_revisit_v23_20261021'
prefix = (root / 'handoff_prefix.txt').read_bytes()
assert prefix.startswith('# 최신 인계 — v23'.encode('utf-8'))
names = ['HANDOFF_20261021.md', 'PROJECT_CONTEXT.md', 'NEW_CHAT_START_20261021.txt']
prepared = []
for name in names:
    path = workspace / name
    before = path.read_bytes()
    assert before == (root / 'baseline/handoff' / name).read_bytes(), 'Concurrent handoff edit: ' + name
    prepared.append((path, before))
rows = []
for path, before in prepared:
    path.write_bytes(prefix + before)
    after = path.read_bytes()
    assert after[len(prefix):] == before
    rows.append({'path': str(path), 'oldSha256': hashlib.sha256(before).hexdigest(),
                 'newSha256': hashlib.sha256(after).hexdigest(), 'oldBodyBytePreserved': True,
                 'prefixBytes': len(prefix), 'oldBytes': len(before), 'newBytes': len(after)})
receipt = root / 'validation/handoff_preservation_final.json'
assert not receipt.exists()
receipt.write_text(json.dumps({'status': 'PASS', 'files': rows}, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status': 'PASS', 'files': len(rows), 'oldBodiesBytePreserved': True}))
