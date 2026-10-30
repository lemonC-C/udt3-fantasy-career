from pathlib import Path
import hashlib, json, shutil, datetime

SOURCE = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/Temp/UDT3WebFeasibility_20261027_01/Project')
EVIDENCE = Path(__file__).resolve().parent

def manifest(root):
    records = {}
    for folder in ('Assets', 'Packages', 'ProjectSettings'):
        for file in sorted((root / folder).rglob('*')):
            if file.is_file():
                records[file.relative_to(root).as_posix()] = {
                    'bytes': file.stat().st_size,
                    'sha256': hashlib.file_digest(file.open('rb'), 'sha256').hexdigest()
                }
    return records

if CLONE.exists():
    raise RuntimeError(f'Refusing to overwrite existing audit project: {CLONE}')
EVIDENCE.mkdir(parents=True, exist_ok=True)
before = manifest(SOURCE)
(EVIDENCE / 'source_manifest_before.json').write_text(json.dumps(before, ensure_ascii=False, indent=2), encoding='utf-8')
CLONE.mkdir(parents=True)
for folder in ('Assets', 'Packages', 'ProjectSettings'):
    shutil.copytree(SOURCE / folder, CLONE / folder)
copied = manifest(CLONE)
receipt = {
    'source': str(SOURCE), 'clone': str(CLONE),
    'sourceFiles': len(before), 'copiedFiles': len(copied),
    'copiedBytes': sum(v['bytes'] for v in copied.values()),
    'copyIdentical': before == copied,
    'capturedUtc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
    'sourceModifiedByAudit': False,
    'scope': 'Current on-disk source snapshot, not an older release candidate.'
}
(EVIDENCE / 'preparation.json').write_text(json.dumps(receipt, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(receipt, ensure_ascii=False))
assert receipt['copyIdentical']
