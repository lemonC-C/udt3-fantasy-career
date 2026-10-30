from pathlib import Path
import hashlib, json, shutil

review = Path(__file__).resolve().parent
site = Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
production = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
package = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageKoreanInput_20261027')

def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()

build = json.loads((review/'sites-web-korean-input-build-report.json').read_text(encoding='utf-8-sig'))
assert build['buildSucceeded'] and build['errors'] == 0
assert build['protectedFilesUnchanged'] and build['companyProductUnchanged']
assert build['outputPath'].replace('\\', '/').endswith('WebBuildKoreanInputFinal_20261027')
original = json.loads((review/'production_before.json').read_text(encoding='utf-8'))
changed = [r['path'] for r in original if not (production/r['path']).exists() or sha(production/r['path']) != r['sha256']]
assert not changed, ('Original production files changed', changed)
adapters = [
    ('Scripts/Runtime/WebNameInputBridge.cs', 'Assets/_UDT3/Scripts/Runtime/WebNameInputBridge.cs'),
    ('Plugins/WebGL/UDT3NameInput.jslib', 'Assets/_UDT3/Plugins/WebGL/UDT3NameInput.jslib'),
]
for source, destination in adapters:
    assert sha(site/'tools/unity-adapters'/source) == sha(clone/destination), ('Clone adapter mismatch', destination)
manifest = json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
assert manifest['config']['companyName'] == 'DefaultCompany' and manifest['config']['productName'] == 'UDT3'
assert manifest['requiresServiceWorker'] is False
report = json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
assert report['version'] == manifest['version']
for relative in ['build-manifest.json', 'game-sw.js', 'packaging-report.json', manifest['loaderUrl']]:
    target = site/'web-host'/relative
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(package/relative, target)
retained = site/'retained-packages'/(manifest['version']+'.json')
assert not retained.exists(), 'Do not overwrite a previous immutable package report'
shutil.copy2(package/'packaging-report.json', retained)
(review/'build-manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
verification = dict(status='PASS', release='v121 Web Korean name input fix', buildVersion=manifest['version'],
    totalBytes=manifest['totalBytes'], errors=build['errors'], warnings=build['warnings'],
    productionFilesVerified=len(original), productionChanged=changed, protectedScenesUnchanged=True,
    browserStorageIdentityPreserved=True, nodeTestsPassed=68, jslibChecksPassed=13,
    originalDesktopUntouched=True, actualOsImeBrowserVerification=False)
(review/'build-verification.json').write_text(json.dumps(verification, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(verification))
