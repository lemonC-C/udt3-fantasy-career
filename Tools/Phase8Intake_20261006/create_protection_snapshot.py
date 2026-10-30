"""Copy/hash only: never modifies production files or owner saves."""
from pathlib import Path
from datetime import datetime
import hashlib, json, zipfile

repo = Path('D:/unity/project/UDT3/UDT3').resolve()
owner = Path('C:/Users/미디어사역자/AppData/LocalLow/DefaultCompany/UDT3/UDT3_DebugSave').resolve()
out = repo.parent / 'Phase8Backups' / datetime.now().strftime('%Y%m%d_%H%M%S_before_runtime')
out.mkdir(parents=True, exist_ok=False)
items = []
for folder in ['Assets', 'ProjectSettings', 'Packages']:
    for src in sorted((repo / folder).rglob('*')):
        if src.is_file():
            items.append((src, 'project/' + src.relative_to(repo).as_posix()))
for src in sorted(owner.rglob('*')):
    if src.is_file():
        items.append((src, 'owner-save/' + src.relative_to(owner).as_posix()))
for src in sorted((repo / 'Tools/Phase8Intake_20261006').rglob('*')):
    if src.is_file():
        items.append((src, 'evidence/' + src.relative_to(repo / 'Tools/Phase8Intake_20261006').as_posix()))
for name in ['.gitignore', '.gitattributes']:
    if (repo / name).is_file():
        items.append((repo / name, 'project/' + name))
records = []
zip_path = out / 'source-and-save.zip'
with zipfile.ZipFile(zip_path, 'x', compression=zipfile.ZIP_STORED, allowZip64=True) as z:
    for src, arc in items:
        data = src.read_bytes()
        sha = hashlib.sha256(data).hexdigest()
        z.writestr(arc, data)
        if hashlib.sha256(src.read_bytes()).hexdigest() != sha:
            raise RuntimeError('Source changed during snapshot: ' + str(src))
        records.append({'source': str(src), 'archive': arc, 'size': len(data), 'sha256': sha})
with zipfile.ZipFile(zip_path) as z:
    for row in records:
        if hashlib.sha256(z.read(row['archive'])).hexdigest() != row['sha256']:
            raise RuntimeError('Archive verification failed: ' + row['archive'])
manifest = {'status': 'PASS_SOURCE_AND_ARCHIVE_HASH_MATCH', 'project': str(repo), 'ownerSave': str(owner), 'archive': str(zip_path), 'count': len(records), 'bytes': sum(x['size'] for x in records), 'files': records, 'excluded': ['Library', 'Temp', 'Logs', '.git', 'Tools outside Phase8Intake_20261006']}
(out / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
summary = {k: v for k,v in manifest.items() if k != 'files'}
summary['manifest'] = str(out / 'manifest.json')
(repo / 'Tools/Phase8Intake_20261006/PROTECTION-SNAPSHOT.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(summary, ensure_ascii=False))
