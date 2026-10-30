"""Package the selected Web build while retaining every published immutable route."""
import argparse, json, shutil, subprocess, sys
from pathlib import Path

ROOT=Path(__file__).resolve().parent
SITE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
HOST=SITE/'web-host'
parser=argparse.ArgumentParser()
parser.add_argument('build',type=Path)
parser.add_argument('package',type=Path)
parser.add_argument('--activate',action='store_true')
args=parser.parse_args()
package=args.package.resolve()
if not args.activate:
    assert not package.exists(), 'Use a fresh package directory'
    if not (ROOT/'baseline-packaging-report.json').exists():
        shutil.copy2(SITE/'packaging-report.json',ROOT/'baseline-packaging-report.json')
    subprocess.run([sys.executable,str(SITE/'tools/package-unity.py'),str(args.build.resolve()),'--output',str(package),'--server-streaming'],cwd=SITE,check=True)
    for name in ('index.html','host.css','host.js','telemetry-client.js','name-input.js'):
        shutil.copy2(HOST/name,package/name)
    for file in (HOST/'unity').rglob('*.loader.js'):
        dest=package/file.relative_to(HOST);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(file,dest)
    manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
    assert manifest['config']['companyName']=='DefaultCompany' and manifest['config']['productName']=='UDT3'
    assert manifest['config']['productVersion']=='0.1.4-demo.rc5.v122' and manifest['requiresServiceWorker'] is False
    retained=SITE/'retained-packages'/f"{manifest['version']}.json"
    assert not retained.exists(), 'Do not replace an immutable retained report'
    shutil.copy2(package/'packaging-report.json',retained)
    currentLoader=package/manifest['loaderUrl'];dest=HOST/manifest['loaderUrl']
    dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(currentLoader,dest)
    # The upload staging deployment continues to serve the previous playable manifest.
    result={'stage':'PACKAGED_NOT_ACTIVATED','build':str(args.build.resolve()),'package':str(package),'manifest':manifest}
    (ROOT/'selected-package.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
else:
    manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
    for name in ('build-manifest.json','game-sw.js','packaging-report.json'):
        shutil.copy2(package/name,HOST/name)
    shutil.copy2(package/'packaging-report.json',SITE/'packaging-report.json')
    result={'stage':'ACTIVATED_FOR_FINAL_BUILD','version':manifest['version'],'totalBytes':manifest['totalBytes']}
print(json.dumps(result,ensure_ascii=True))
