from pathlib import Path
import json,hashlib,shutil
out=Path(__file__).resolve().parent
root=Path('D:/unity/project/UDT3/UDT3');site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
package=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/PackageV122Manuscripts_20261028')
def read(name):return json.loads((out/name).read_text(encoding='utf-8-sig'))
def sha(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()
web=read('sites-web-manuscript-build-report.json');windows=read('windows-build-report.json');audit=read('manuscript-integration-audit.json')
assert web['buildSucceeded'] and web['errors']==0 and web['companyProductUnchanged'] and web['protectedFilesUnchanged']
assert windows['status']=='Succeeded' and windows['errors']==0 and windows['manuscriptAuditPassed']
assert audit['status']=='PASS' and audit['manuscripts']==379 and audit['checks']==760
frozen=read('source_manifest.json');current={r['path']:sha(root/r['path']) for r in frozen}
assert all(current[r['path']]==r['sha256'] for r in frozen),'Source changed after freeze'
previous=json.loads(Path('D:/unity/project/UDT3/Review/result_footer_visibility_v122_20261027/source_manifest.json').read_text(encoding='utf-8'))
old={r['path']:r['sha256'] for r in previous};delta=read('owner-source-changes.json')
modified={k for k in old if old[k]!=current.get(k)};added=set(current)-set(old)
assert modified==set(delta['modified']) and added==set(delta['added']) and not delta['missing']
assert modified=={'Assets/_UDT3/Editor/DialogueAuthoring/DialogueManuscriptWorkspace.asset'}
assert all(k.startswith(('Assets/_UDT3/Resources/DialogueSequences/','Assets/_UDT3/Editor/DialogueAuthoring/Books/')) for k in added)
manifest=json.loads((package/'build-manifest.json').read_text(encoding='utf-8'))
assert manifest['release']=='v122' and manifest['config']['productVersion']=='0.1.4-demo.rc5.v122'
assert manifest['config']['companyName']=='DefaultCompany' and manifest['config']['productName']=='UDT3'
assert manifest['requiresServiceWorker'] is False
retained=site/'retained-packages'/(manifest['version']+'.json');assert not retained.exists()
for relative in ['build-manifest.json','game-sw.js','packaging-report.json',manifest['loaderUrl']]:
    target=site/'web-host'/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(package/relative,target)
shutil.copy2(package/'packaging-report.json',retained)
(out/'build-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
review=read('review-summary.json')
result=dict(status='PASS',buildVersion=manifest['version'],totalBytes=manifest['totalBytes'],
    webErrors=web['errors'],webWarnings=web['warnings'],windowsErrors=windows['errors'],windowsWarnings=windows['warnings'],
    frozenSourceFiles=len(frozen),ownerAddedFiles=len(added),ownerModifiedFiles=sorted(modified),
    originalRuntimeScriptsAndBaseContentPreserved=True,manuscriptChecks=audit['checks'],validatedSequences=audit['manuscripts'],
    ownerMarthaText=audit['martha'],ownerPhoebeText=audit['phoebe'],reviewedFields=review['fields'],uniqueReviewedTexts=review['uniqueTexts'],
    otherReviewSuggestionsApplied=False,browserSaveIdentityPreserved=True,actualBrowserPlaythrough=False)
(out/'release-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
