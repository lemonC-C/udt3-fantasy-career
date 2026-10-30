from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent
M=Path('D:/unity/project/UDT3/UDT3')
W=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
O=S/'tools/music-room-polish'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
O.mkdir(parents=True,exist_ok=True)
inputs=json.loads((R/'music-room-polish-build-inputs.json').read_text(encoding='utf-8'))
names=['FlowSession','MusicRoomPlayback','MusicRoomView','MusicRoomIcon','TitleScreenView.MusicRoom']
paths=['Assets/_UDT3/Scripts/UI/'+n+'.cs' for n in names]+['Assets/_UDT3/Scripts/Editor/MusicRoomPolishWebBuild.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishWebBuild.cs.meta']
payload=[]
for rel in paths:
    dst=O/'web'/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(W/rel,dst)
    pin=next(x for x in inputs['files'] if x['path']==rel)
    assert sha(dst)==pin['sha256']
    payload.append(dict(source=dst.relative_to(O).as_posix(),target=rel,sha256=sha(dst),beforeSha256=pin['beforeSha256']))
for rel in ['Assets/_UDT3/Scripts/UI/FlowSession.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs.meta']:
    dst=O/'main'/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(M/rel,dst)
e=O/'evidence';e.mkdir(exist_ok=True)
for name in ['prepare.py','freeze_web.py','stage_source.py','package_release.py','MusicRoomPolishWindowsBuild.cs','music-room-polish-build-inputs.json','sync.json']:
    shutil.copy2(R/name,e/name)
(O/'source-manifest.json').write_text(json.dumps(dict(schemaVersion=1,base='Sites28 / music-room overlay',payload=payload),ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(webPayload=len(payload),nativeOverrides=3)))
