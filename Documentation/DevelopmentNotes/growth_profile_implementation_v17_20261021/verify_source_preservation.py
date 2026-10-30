"""Compare the owned initial text reference; never inspect user save paths."""
import hashlib
import json
from pathlib import Path

folder = Path(__file__).resolve().parent
project = Path('D:/unity/project/UDT3/UDT3')
before = json.loads((folder / 'source_before.json').read_text(encoding='utf-8-sig'))
previous = json.loads((folder / 'source_preservation_current.json').read_text(encoding='utf-8-sig'))
allowed = set(previous['allowed_existing'])
modified, deleted = [], []
for relative, info in before['files'].items():
    target = project / relative
    if not target.is_file():
        deleted.append(relative)
    elif hashlib.sha256(target.read_bytes()).hexdigest() != info['sha256']:
        modified.append(relative)
unexpected = sorted(set(modified) - allowed)
result = dict(previous, modified=modified,
              unmodified=len(before['files']) - len(modified) - len(deleted),
              deleted=deleted, unexpected_modified=unexpected,
              data_resources_scenes_settings_previous_files_unchanged=not any(
                  not relative.startswith('Assets/_UDT3/Scripts/') for relative in modified))
(folder / 'source_preservation_current.json').write_text(
    json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps({'reference_files': len(before['files']), 'modified': len(modified),
                  'unmodified': result['unmodified'], 'deleted': len(deleted),
                  'unexpected': unexpected}, ensure_ascii=False))
if deleted or unexpected:
    raise SystemExit(1)
