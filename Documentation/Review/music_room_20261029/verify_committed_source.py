from pathlib import Path
import json,hashlib,subprocess
R=Path(__file__).resolve().parent
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
M=Path('D:/unity/project/UDT3/UDT3')
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=S).decode().strip()
assert commit=='425f563687f7886697cb110e11dcf804f01a11d2'
manifest=json.loads((S/'tools/music-room/source-manifest.json').read_text(encoding='utf-8'))
for item in manifest['payload']:
    rel='tools/music-room/'+item['source']
    data=subprocess.check_output(['git','show',commit+':'+rel],cwd=S)
    assert hashlib.sha256(data).hexdigest()==item['sha256'],rel
for rel in ['Assets/_UDT3/Scripts/UI/FlowSession.cs','Assets/_UDT3/Resources/MusicRoomCatalog.asset','Assets/_UDT3/Scripts/Editor/MusicRoomPlayAudit.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPlayAudit.cs.meta']:
    data=subprocess.check_output(['git','show',commit+':tools/music-room/main/'+rel],cwd=S)
    assert data==(M/rel).read_bytes(),rel
assert not subprocess.check_output(['git','status','--porcelain'],cwd=S).strip()
public=json.loads((R/'published-verification.json').read_text(encoding='utf-8'))
assert public['status']=='PASS' and len(public['checks'])==15 and public['version']=='37e138f87ccdd1b811f75be4'
result=dict(status='PASS',commit=commit,webPayloadFiles=len(manifest['payload']),nativeOverrides=4,repoClean=True,publicChecks=len(public['checks']),hostedTestBypassUsed=public['hostedTestBypassUsed'])
(R/'committed-source-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
