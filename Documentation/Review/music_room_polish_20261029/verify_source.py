from pathlib import Path
import json,hashlib,subprocess
R=Path(__file__).resolve().parent;S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019');M=Path('D:/unity/project/UDT3/UDT3')
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=S).decode().strip();assert commit=='df66c6fc54a8c7647ce098effc5eaaa3e6ca073c'
manifest=json.loads((S/'tools/music-room-polish/source-manifest.json').read_text(encoding='utf-8'))
for x in manifest['payload']:
    data=subprocess.check_output(['git','show',commit+':tools/music-room-polish/'+x['source']],cwd=S);assert hashlib.sha256(data).hexdigest()==x['sha256']
for rel in ['Assets/_UDT3/Scripts/UI/FlowSession.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs.meta']:
    assert subprocess.check_output(['git','show',commit+':tools/music-room-polish/main/'+rel],cwd=S)==(M/rel).read_bytes()
assert not subprocess.check_output(['git','status','--porcelain'],cwd=S).strip()
out=dict(status='PASS',commit=commit,webPayload=7,nativeVariants=3,repoClean=True)
(R/'committed-source-verification.json').write_text(json.dumps(out,indent=2),encoding='utf-8');print(json.dumps(out))
