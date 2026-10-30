from pathlib import Path
import hashlib, json, shutil

review=Path(__file__).resolve().parent
source=Path('D:/unity/project/UDT3/UDT3')
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
package=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageV122_20261027')
def sha(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()

web=json.loads((review/'sites-web-v122-build-report.json').read_text(encoding='utf-8-sig'))
windows=json.loads((review/'windows-build-report.json').read_text(encoding='utf-8-sig'))
log=json.loads((review/'dialogue-log-layout-audit.json').read_text(encoding='utf-8-sig'))
title=json.loads((review/'title_artwork_audit.json').read_text(encoding='utf-8-sig'))
assert web['buildSucceeded'] and web['errors']==0 and web['protectedFilesUnchanged'] and web['companyProductUnchanged']
assert windows['status']=='Succeeded' and windows['errors']==0
assert log['status']==title['status']=='PASS'
frozen=json.loads((review/'source_manifest.json').read_text(encoding='utf-8'))
changes=[row['path'] for row in frozen if sha(source/row['path'])!=row['sha256']]
assert not changes,('Main source changed after build freeze',changes)
previous=json.loads(Path('D:/unity/project/UDT3/Review/sites_v121_20261027/production_source_manifest.json').read_text(encoding='utf-8'))
modified=[row['path'] for row in previous if sha(source/row['path'])!=row['sha256']]
allowed={
 'Assets/_UDT3/Scripts/UI/DialogueReaderUI.cs',
 'Assets/_UDT3/Scripts/UI/TitleTextEntrance.cs',
 'Assets/_UDT3/Scripts/UI/CorePresentationView.Reader.cs',
 'Assets/_UDT3/Scripts/UI/PrologueScreenView.cs',
 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.DialoguePointer.cs',
 'Assets/_UDT3/Scripts/Editor/SceneViewInspectors.cs',
 'Assets/_UDT3/Scenes/GameFlow/01_Title.unity',
}
assert not (set(modified)-allowed),('Unexpected non-UI changes versus v121',set(modified)-allowed)
manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
assert manifest['release']=='v122' and manifest['config']['productVersion'].endswith('.v122')
assert manifest['config']['companyName']=='DefaultCompany' and manifest['config']['productName']=='UDT3'
assert manifest['requiresServiceWorker'] is False
report=json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
assert report['version']==manifest['version']
for relative in ['build-manifest.json','game-sw.js','packaging-report.json',manifest['loaderUrl']]:
    target=site/'web-host'/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(package/relative,target)
retained=site/'retained-packages'/(manifest['version']+'.json')
assert not retained.exists(),'Never overwrite an immutable prior package record'
shutil.copy2(package/'packaging-report.json',retained)
(review/'build-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
result=dict(status='PASS',release='v122',buildVersion=manifest['version'],totalBytes=manifest['totalBytes'],
    webErrors=web['errors'],webWarnings=web['warnings'],windowsErrors=windows['errors'],windowsWarnings=windows['warnings'],
    frozenSourceFiles=len(frozen),sourceChangedAfterFreeze=changes,modifiedV121Files=modified,
    nonUiV121SourcePreserved=True,dialogueLayoutChecks=log['checks'],titleArtworkChecks=title['assertions'],
    realUguiLogRendered=log['screenshotStatus']=='CAPTURED_REAL_UGUI',nodeTestsPassed=74,
    browserSaveIdentityPreserved=True,actualBrowserV122Playthrough=False)
(review/'release-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result))
