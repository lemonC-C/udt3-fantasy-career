from pathlib import Path
import hashlib,json,shutil

review=Path(__file__).resolve().parent
source=Path('D:/unity/project/UDT3/UDT3')
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
package=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageV122ResultFooter_20261027')
def sha(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()
web=json.loads((review/'sites-web-result-footer-build-report.json').read_text(encoding='utf-8-sig'))
windows=json.loads((review/'windows-build-report.json').read_text(encoding='utf-8-sig'))
assert web['buildSucceeded'] and web['errors']==0 and web['protectedFilesUnchanged'] and web['companyProductUnchanged']
assert windows['status']=='Succeeded' and windows['errors']==0 and windows['activityDayAuditPassed']
assert b'ACTIVITY DAY PRESENTATION AUDIT PASS' in (review/'windows-build.log').read_bytes()
frozen=json.loads((review/'source_manifest.json').read_text(encoding='utf-8'))
current={row['path']:sha(source/row['path']) for row in frozen}
changed=[row['path'] for row in frozen if current[row['path']]!=row['sha256']]
assert not changed,('Source changed after freeze',changed)
previous=json.loads(Path('D:/unity/project/UDT3/Review/dialogue_log_portraits_v122_20261027/source_manifest.json').read_text(encoding='utf-8'))
modified=[row['path'] for row in previous if current[row['path']]!=row['sha256']]
allowed={'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs'}
assert set(modified)==allowed,('Unexpected change scope',set(modified))
manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
assert manifest['release']=='v122' and manifest['config']['productVersion']=='0.1.3-demo.rc5.v122'
assert manifest['config']['companyName']=='DefaultCompany' and manifest['config']['productName']=='UDT3'
assert manifest['requiresServiceWorker'] is False
report=json.loads((package/'packaging-report.json').read_text(encoding='utf-8'))
assert report['version']==manifest['version']
for relative in ['build-manifest.json','game-sw.js','packaging-report.json',manifest['loaderUrl']]:
    target=site/'web-host'/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(package/relative,target)
retained=site/'retained-packages'/(manifest['version']+'.json')
assert not retained.exists(),'Do not overwrite retained metadata'
shutil.copy2(package/'packaging-report.json',retained)
(review/'build-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
result=dict(status='PASS',release='v122 result footer visibility',buildVersion=manifest['version'],totalBytes=manifest['totalBytes'],
    webErrors=web['errors'],webWarnings=web['warnings'],windowsErrors=windows['errors'],windowsWarnings=windows['warnings'],
    frozenSourceFiles=len(frozen),sourceChangedAfterFreeze=changed,modifiedV122Files=modified,
    existingActivityDayAudit='PASS (calendar, frame, XP conservation; not a button-rendering test)',
    footerVisibilityVerification='Source branch review and successful compilation; actual playthrough not performed',
    browserSaveIdentityPreserved=True,actualBrowserPlaythrough=False)
(review/'release-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result))
