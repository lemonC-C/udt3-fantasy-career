from pathlib import Path
import json,hashlib,shutil
root=Path('D:/unity/project/UDT3/UDT3');out=Path(__file__).resolve().parent
previous=json.loads(Path('D:/unity/project/UDT3/Review/result_footer_visibility_v122_20261027/source_manifest.json').read_text(encoding='utf-8'))
known={r['path']:r['sha256'] for r in previous}
def sha(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()
current={p.relative_to(root).as_posix():sha(p) for name in ('Assets','Packages','ProjectSettings') for p in (root/name).rglob('*') if p.is_file()}
result=dict(modified=[k for k in known if k in current and known[k]!=current[k]],added=[k for k in current if k not in known],missing=[k for k in known if k not in current])
(out/'owner-source-changes.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
