from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent
W=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
old=json.loads((R.parent/'web_progressive_start_20261029/progressive-retry-frozen-inputs.json').read_text(encoding='utf-8-sig'))
oldpaths={x['path'] for x in old['files']}
for x in old['files']:assert sha(W/x['path'])==x['sha256'],x['path']
prev=json.loads((R.parent/'music_room_20261029/music-room-build-inputs.json').read_text(encoding='utf-8'))
additions=sorted({p.relative_to(W).as_posix() for p in (W/'Assets').rglob('*') if p.is_file() and p.suffix.lower() in ['.meta','.asset','.mat','.unity']}-oldpaths)
expected=sorted(prev['reviewedSerializedAdditions']+['Assets/_UDT3/Scripts/Editor/MusicRoomPolishWebBuild.cs.meta'])
assert additions==expected,(set(additions)^set(expected))
prior={x['path']:x['sha256'] for x in prev['files']}
rows=[]
for p in sorted((W/'Assets').rglob('*')):
    if not p.is_file():continue
    rel=p.relative_to(W).as_posix()
    if p.suffix not in ['.cs','.jslib'] and p.name!='link.xml' and rel not in additions:continue
    rows.append(dict(path=rel,sha256=sha(p),beforeSha256=prior.get(rel),reason='Music-room fade/Stop/slider polish; all active sources frozen'))
catalog='Assets/_UDT3/Resources/MusicRoomCatalog.asset'
assert sha(W/catalog)=='7e092b8f0fdb771adfd644b0069f9b8a1a729ad4b423698b521502eee6722c5f'
out=R/'music-room-polish-build-inputs.json';assert not out.exists()
out.write_text(json.dumps(dict(clone=W.as_posix(),catalogPath=catalog,catalogSha256=sha(W/catalog),files=rows,reviewedSerializedAdditions=additions),ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(originalSerialized=len(oldpaths),additions=len(additions),sources=len(rows))))
