from pathlib import Path
import hashlib, json
R=Path(__file__).resolve().parent
W=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
def sha(p):
    with p.open('rb') as f: return hashlib.file_digest(f,'sha256').hexdigest()
old=json.loads((R.parent/'web_progressive_start_20261029/progressive-retry-frozen-inputs.json').read_text(encoding='utf-8-sig'))
old_paths={x['path'] for x in old['files']}
for item in old['files']:
    assert sha(W/item['path'])==item['sha256'],('Unreviewed original serialized mutation',item['path'])
serialized={p.relative_to(W).as_posix() for p in (W/'Assets').rglob('*') if p.is_file() and p.suffix.lower() in ['.meta','.asset','.mat','.unity']}
new=sorted(serialized-old_paths)
allowed={'Assets/_UDT3/Scripts/Editor/ProgressiveWebBuildRetry.cs.meta',
         'Assets/_UDT3/Scripts/Editor/MusicRoomWebBuild.cs.meta',
         'Assets/_UDT3/Resources/MusicRoomCatalog.asset','Assets/_UDT3/Resources/MusicRoomCatalog.asset.meta'}
for name in ['MusicRoomCatalog.cs','MusicRoomPlayback.cs','MusicRoomView.cs','MusicRoomIcon.cs','MusicRoomRecordGraphic.cs','TitleScreenView.MusicRoom.cs']:
    allowed.add('Assets/_UDT3/Scripts/UI/'+name+'.meta')
assert set(new)==allowed,('Unexpected serialized additions',set(new)^allowed)
rows=[]
for p in sorted((W/'Assets').rglob('*')):
    if not p.is_file(): continue
    rel=p.relative_to(W).as_posix()
    if p.suffix not in ['.cs','.jslib'] and p.name!='link.xml' and rel not in new: continue
    before=R/'baseline/web-ui'/rel
    reason='Existing source frozen for the music-room release'
    if p.name=='FlowSession.cs': before=R/'baseline/FlowSession.web.cs';reason='Audible listening record and exclusive room audio ownership'
    elif p.name=='WebProgressiveMedia.cs': before=R/'WebProgressiveMedia.before.cs';reason='Resolve existing media audio by stable track key'
    elif before.exists(): reason='Title music-room entry and disposal hooks'
    elif 'MusicRoom' in p.name: reason='New music-room source or metadata'
    digest=sha(p)
    rows.append(dict(path=rel,sha256=digest,beforeSha256=sha(before) if before.exists() else (None if 'New music-room' in reason else digest),reason=reason))
catalog='Assets/_UDT3/Resources/MusicRoomCatalog.asset'
out=R/'music-room-build-inputs.json'
assert not out.exists(),'Do not replace a reviewed build input'
out.write_text(json.dumps(dict(clone=W.as_posix(),catalogPath=catalog,catalogSha256=sha(W/catalog),files=rows,reviewedSerializedAdditions=new),ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(originalSerializedUnchanged=len(old_paths),newSerialized=len(new),frozenSourceAndAdditions=len(rows))))
