from pathlib import Path
import argparse, hashlib, json, shutil

p = argparse.ArgumentParser()
p.add_argument('--package', required=True)
p.add_argument('--part', choices=['media', 'base'], required=True)
a = p.parse_args()
package = Path(a.package).resolve()
review = Path(__file__).resolve().parent
assert package.parent == Path('D:/CodexData/temp/UDT3-Sites-Web-20261019').resolve()
report = json.loads((package / 'packaging-report.json').read_text(encoding='utf-8'))
dest = review / ('upload-' + a.part)
assert not dest.exists(), 'Use a new empty upload directory'
records = []
for row in report['files']:
    if (row['group'] == 'base') != (a.part == 'base'):
        continue
    if row['source'].endswith('.loader.js'):
        continue
    digest = hashlib.sha256()
    size = 0
    for part in row.get('chunks', [row]):
        rel = Path(part['url'])
        assert not rel.is_absolute() and '..' not in rel.parts and rel.parts[0] == 'unity'
        source = package / rel
        assert source.stat().st_size == part['bytes']
        assert source.stat().st_size <= 20 * 1024 * 1024
        with source.open('rb') as stream:
            for block in iter(lambda: stream.read(1024 * 1024), b''):
                digest.update(block)
                size += len(block)
        target = dest / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
        assert hashlib.sha256(target.read_bytes()).digest() == hashlib.sha256(source.read_bytes()).digest()
    assert size == row['bytes'] and digest.hexdigest() == row['sha256']
    records.append(row)
receipt = {'status': 'PASS', 'part': a.part, 'assetDirectory': str(dest), 'version': report['version'], 'records': records}
(review / ('upload-' + a.part + '-inputs.json')).write_text(json.dumps(receipt, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status': 'PASS', 'part': a.part, 'assetDirectory': str(dest), 'bytes': sum(r['bytes'] for r in records)}))
