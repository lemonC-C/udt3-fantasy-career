"""Read baseline sources and freeze provenance for the Sites progressive build tools."""
from pathlib import Path
import hashlib,json,shutil
ROOT=Path(__file__).resolve().parent
PACKAGE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019/tools/web-progressive')
BASELINE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
PROGRESSIVE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
SCOPES=('Assets','Packages','ProjectSettings')
OVERRIDES=('Assets/_UDT3/Scripts/UI/FlowSceneController.cs','Assets/_UDT3/Scripts/UI/FlowSession.cs','Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.VisitMap.cs')
def sha(p):
    with p.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()
def rows(root):
    result=[]
    for scope in SCOPES:
        for path in sorted((root/scope).rglob('*')):
            if path.is_file():result.append({'path':path.relative_to(root).as_posix(),'sha256':sha(path),'bytes':path.stat().st_size})
    return sorted(result,key=lambda x:x['path'])
payload=[]
for path in sorted((PACKAGE/'source').rglob('*')):
    if path.is_file():payload.append({'source':path.relative_to(PACKAGE).as_posix(),'target':path.relative_to(PACKAGE/'source').as_posix(),'sha256':sha(path),'bytes':path.stat().st_size})
for path in sorted((PACKAGE/'editor').iterdir()):
    if path.is_file():payload.append({'source':path.relative_to(PACKAGE).as_posix(),'target':'Assets/_UDT3/Scripts/Editor/'+path.name,'sha256':sha(path),'bytes':path.stat().st_size})
baseline=rows(BASELINE)
main_source=Path('D:/unity/project/UDT3/Review/web_size_optimization_20261028/source-manifest.json')
shutil.copy2(main_source,PACKAGE/'main-source-baseline.json')
(PACKAGE/'baseline-c-files.json').write_text(json.dumps(baseline,ensure_ascii=False,indent=2),encoding='utf-8')
by_path={row['path']:row for row in baseline}
frozen_by_target={row['target']:row for row in payload}
meta={
  'schemaVersion':1,'status':'FROZEN_IMPLEMENTATION_FIRST_BUILD_AND_BROWSER_QA_PENDING',
  'siteProjectId':'appgprj_6ad61df39e388191bf77382df5839c03','gameVersion':'0.1.4-demo.rc5.v122',
  'baseline':'C / Sites22 / 174276509 bytes','baselineAssetVersion':'5ff5e8070c47066cff8360f8',
  'baselineSiteSource':'4702372187069303931a6d2bf74ac51a716e34cc',
  'ownedClone':str(PROGRESSIVE),'mainSource':'D:/unity/project/UDT3/UDT3',
  'scopes':SCOPES,'payload':payload,
  'existingOverrides':{path:{'baselineSha256':by_path[path]['sha256'],'frozenSha256':frozen_by_target[path]['sha256']} for path in OVERRIDES},
  'baselineManifestSha256':sha(PACKAGE/'baseline-c-files.json'),'mainSourceManifestSha256':sha(PACKAGE/'main-source-baseline.json'),
  'editorHelperSha256':sha(PACKAGE/'editor/ProgressiveWebBuild.cs'),
  'editorMatchesOwnedCloneAtCapture':sha(PACKAGE/'editor/ProgressiveWebBuild.cs')==sha(PROGRESSIVE/'Assets/_UDT3/Scripts/Editor/ProgressiveWebBuild.cs'),
  'frozenRuntimeFiles':len([x for x in payload if x['source'].startswith('source/')]),
  'baselineFiles':len(baseline),
  'notModifiedByThisCapture':['Main Unity source','Baseline C clone','Active progressive clone']
}
(PACKAGE/'install-manifest.json').write_text(json.dumps(meta,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'payloadFiles':len(payload),'baselineFiles':len(baseline),'editorMatchesOwnedCloneAtCapture':meta['editorMatchesOwnedCloneAtCapture']}))
