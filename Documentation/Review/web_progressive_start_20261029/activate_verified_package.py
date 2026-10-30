from pathlib import Path
import argparse, hashlib, json, shutil

p=argparse.ArgumentParser()
p.add_argument('--qa', action='append', required=True)
a=p.parse_args()
review=Path(__file__).resolve().parent
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019').resolve()
package=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageProgressiveRetry_20261029').resolve()
report=json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
assert report['version']=='d7c0e0e33fe116e30b968bbb'
assert len(a.qa)==2
qa=[]
for value in a.qa:
    f=Path(value).resolve()
    assert f.is_relative_to(review)
    row=json.loads(f.read_text(encoding='utf-8'))
    assert 'FAIL' not in row['status'] and (row['status'].startswith('PASS') or row['status'].endswith('_PASS')), (f,row['status'])
    assert row['manifestVersion']==report['version'], (f,row.get('manifestVersion'))
    qa.append({'path':str(f),'sha256':hashlib.sha256(f.read_bytes()).hexdigest(),'status':row['status']})
uploads=json.loads((review/'combined-upload-verification.json').read_text(encoding='utf-8'))
assert uploads['status']=='PASS' and uploads['version']==report['version']
for name in ['index.html','host.css','host.js','telemetry-client.js','name-input.js']:
    assert (package/name).read_bytes()==(site/'web-host'/name).read_bytes(), name
for name in ['build-manifest.json','game-sw.js','packaging-report.json']:
    shutil.copyfile(package/name,site/'web-host'/name)
shutil.copyfile(package/'packaging-report.json',site/'packaging-report.json')
for f in package.glob('unity/Build/**/*.loader.js'):
    target=site/'web-host'/f.relative_to(package)
    target.parent.mkdir(parents=True,exist_ok=True)
    shutil.copyfile(f,target)
bad=site/'retained-packages/f5ffa5478e156d0035d692cc.json'
if bad.exists():
    archive=site/'tools/web-progressive/editor/retry-evidence/first-unreleased-package.json'
    shutil.copyfile(bad,archive)
    assert archive.read_bytes()==bad.read_bytes()
    bad.unlink()
shutil.copyfile(package/'packaging-report.json',site/'retained-packages'/('d7c0e0e33fe116e30b968bbb.json'))
result={'status':'PASS','version':report['version'],'package':str(package),'qa':qa,'uploads':uploads,
        'startupBytes':report['startupBytes'],'totalBytes':report['totalBytes']}
(review/'final-activation-receipt.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','version':report['version'],'qaReports':len(qa)}))
