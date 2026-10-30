from pathlib import Path
import hashlib,json,shutil,subprocess
R=Path(__file__).resolve().parent
S=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
B=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildMusicRoomPolish_20261029')
P=B.parent/'PackageMusicRoomPolish_20261029'
U=B.parent/'UploadMusicRoomPolish_20261029'
def main():
    proof=json.loads((R/'music-room-polish-web-build-proof.json').read_text(encoding='utf-8-sig'))
    assert proof['status']=='BUILD_PASS_BROWSER_QA_PENDING' and proof['preflightPassed'] and proof['postflightPassed'] and proof['bundlesUnchanged']
    assert not P.exists() and not U.exists(),'Fresh package/upload directories required'
    subprocess.run(['python',str(S/'tools/package-progressive-unity.py'),str(B),'--output',str(P)],check=True)
    for name in ['index.html','host.css','host.js','name-input.js','telemetry-client.js']:
        shutil.copy2(S/'web-host'/name,P/name)
    for path in (S/'web-host/unity').rglob('*.loader.js'):
        dst=P/path.relative_to(S/'web-host');dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(path,dst)
    old=json.loads((S/'web-host/packaging-report.json').read_text(encoding='utf-8-sig'))
    new=json.loads((P/'packaging-report.json').read_text(encoding='utf-8'))
    assert old['version']=='37e138f87ccdd1b811f75be4'
    old_records={r['url']:r for r in old['files']}
    upload=[];reused=[]
    for record in new['files']:
        if record['source'].endswith('.loader.js'):continue
        prior=old_records.get(record['url'])
        if prior and prior['sha256']==record['sha256'] and prior.get('chunks')==record.get('chunks'):
            reused.append(record['url']);continue
        for item in record.get('chunks') or [{'url':record['url'],'bytes':record['bytes']}]:
            src=P/item['url'];dst=U/item['url'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
            assert src.stat().st_size==item['bytes'];upload.append(dict(key=item['url'],bytes=item['bytes']))
    assert len(reused)==2,'Both existing media groups must be reused'
    evidence=dict(version=new['version'],previousVersion=old['version'],package=P.as_posix(),uploadDirectory=U.as_posix(),reused=reused,upload=upload,uploadBytes=sum(x['bytes'] for x in upload),baseBytes=new['baseBytes'],startupBytes=new['startupBytes'],totalBytes=new['totalBytes'])
    (R/'package-release.json').write_text(json.dumps(evidence,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(evidence))
if __name__=='__main__':main()
