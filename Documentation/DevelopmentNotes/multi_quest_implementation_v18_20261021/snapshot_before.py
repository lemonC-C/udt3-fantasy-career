from pathlib import Path
import hashlib
import json
from datetime import datetime, timezone

folder = Path(__file__).resolve().parent
project = Path('D:/unity/project/UDT3/UDT3')
roots = ['Assets/_UDT3/Scripts', 'Assets/_UDT3/Data', 'Assets/_UDT3/Resources',
         'Assets/_UDT3/Scenes', 'ProjectSettings']
extensions = {'.cs', '.meta', '.json', '.asset', '.unity', '.txt', '.md', '.asmdef'}
manifest = {}
for relative in roots:
    for path in (project / relative).rglob('*'):
        if not path.is_file() or path.suffix.lower() not in extensions:
            continue
        key = path.relative_to(project).as_posix()
        data = path.read_bytes()
        backup = folder / 'backups' / key
        backup.parent.mkdir(parents=True, exist_ok=True)
        if backup.exists() and backup.read_bytes() != data:
            raise RuntimeError('Refusing to overwrite initial backup: ' + key)
        backup.write_bytes(data)
        manifest[key] = {'bytes': len(data), 'sha256': hashlib.sha256(data).hexdigest()}
planning = Path('N:/개인/0게임개발/UDT3')
for name in ['HANDOFF_20261021.md', 'PROJECT_CONTEXT.md', 'NEW_CHAT_START_20261021.txt']:
    (folder / 'backups' / name).write_bytes((planning / name).read_bytes())
result = {'capturedUtc': datetime.now(timezone.utc).isoformat(), 'project': str(project),
          'scope': 'Source/data/resource/scenes/settings text only. No user save paths or original Editor control.',
          'files': manifest}
(folder / 'source_before.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status': 'SNAPSHOT_CREATED', 'files': len(manifest)}, ensure_ascii=False))
