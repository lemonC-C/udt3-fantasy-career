from pathlib import Path
import json,shutil
R=Path(__file__).resolve().parent
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
P=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageMusicRoom_20261029')
before=R/'before-public-host'
assert not before.exists(),'Preserve original host evidence'
old=json.loads((S/'web-host/packaging-report.json').read_text(encoding='utf-8-sig'))
assert old['version']=='d7c0e0e33fe116e30b968bbb'
new=json.loads((P/'build-manifest.json').read_text(encoding='utf-8'))
assert new['version']=='37e138f87ccdd1b811f75be4'
upload=json.loads((R/'r2-upload-report.json').read_text(encoding='utf-8'))
assert upload['status']=='PASS' and len(upload['records'])==4
names=['index.html','host.css','host.js','name-input.js','telemetry-client.js','game-sw.js','build-manifest.json','packaging-report.json']
before.mkdir()
for name in names:shutil.copy2(S/'web-host'/name,before/name)
retained=S/'retained-packages/sites27-before-music-room.json'
assert not retained.exists()
shutil.copy2(S/'web-host/packaging-report.json',retained)
for name in names:shutil.copy2(P/name,S/'web-host'/name)
for p in (P/'unity').rglob('*.loader.js'):
    dst=S/'web-host'/p.relative_to(P);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst)
print(json.dumps(dict(prepared=True,version=new['version'],startupBytes=new['startupBytes'],previousAssetsRetained=True)))
