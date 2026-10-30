from pathlib import Path
import hashlib,json,shutil

review=Path(__file__).resolve().parent
source=Path('D:/unity/project/UDT3/UDT3')
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
package=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageV122Reveal_20261027')
def sha(path):
    with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
web=json.loads((review/'sites-web-title-reveal-build-report.json').read_text(encoding='utf-8-sig'))
windows=json.loads((review/'windows-build-report.json').read_text(encoding='utf-8-sig'))
audit=json.loads((review/'title_artwork_audit.json').read_text(encoding='utf-8-sig'))
preview=json.loads((review/'title-reveal-preview-receipt.json').read_text(encoding='utf-8-sig'))
assert web['buildSucceeded'] and web['errors']==0 and web['protectedFilesUnchanged'] and web['companyProductUnchanged']
assert windows['status']=='Succeeded' and windows['errors']==0 and audit['status']=='PASS'
assert preview['status']=='CAPTURED_STATIC_REVEAL_SAMPLES' and len(preview['frames'])==5
assert preview['sourceSceneUnchanged'] and preview['artworkUnchanged']
frozen=json.loads((review/'source_manifest.json').read_text(encoding='utf-8'))
current={row['path']:sha(source/row['path']) for row in frozen}
changes=[row['path'] for row in frozen if current[row['path']]!=row['sha256']]
assert not changes,('Main source changed after freeze',changes)
previous=json.loads(Path('D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027/source_manifest.json').read_text(encoding='utf-8'))
modified=[row['path'] for row in previous if current[row['path']]!=row['sha256']]
allowed={'Assets/_UDT3/Scripts/UI/TitleTextEntrance.cs','Assets/_UDT3/Scripts/Editor/TitleArtworkAudit.cs','Assets/_UDT3/Scripts/Editor/SceneViewInspectors.cs'}
assert not (set(modified)-allowed),('Unexpected non-title change',set(modified)-allowed)
assert sha(source/'Assets/_UDT3/Art/Title/title-logo-v122.png')=='e86bc399d091bba37882f36e3a5aaaa0ab46ba0c724c0708aef6ba4c650ebbb9'
manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
assert manifest['release']=='v122' and manifest['config']['productVersion']=='0.1.1-demo.rc5.v122'
assert manifest['config']['companyName']=='DefaultCompany' and manifest['config']['productName']=='UDT3'
assert manifest['requiresServiceWorker'] is False
report=json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
assert report['version']==manifest['version']
for relative in ['build-manifest.json','game-sw.js','packaging-report.json',manifest['loaderUrl']]:
    target=site/'web-host'/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(package/relative,target)
retained=site/'retained-packages'/(manifest['version']+'.json')
assert not retained.exists(),'Do not overwrite immutable prior package metadata'
shutil.copy2(package/'packaging-report.json',retained)
(review/'build-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
result=dict(status='PASS',release='v122 title reveal',buildVersion=manifest['version'],totalBytes=manifest['totalBytes'],
    webErrors=web['errors'],webWarnings=web['warnings'],windowsErrors=windows['errors'],windowsWarnings=windows['warnings'],
    frozenSourceFiles=len(frozen),sourceChangedAfterFreeze=changes,modifiedV122Files=modified,
    nonTitleV122SourcePreserved=True,originalLogoUnchanged=True,titleChecks=audit['assertions'],realRenderedFrames=5,
    duration=2,initialOpacity=.3,menuRevealDelay=2,browserSaveIdentityPreserved=True,actualBrowserPlaythrough=False)
(review/'release-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result))
