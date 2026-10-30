"""Install the frozen progressive Web overlay into its one disposable clone.

This deliberately refuses main-project writes, transformed clones, unknown source
changes and a running Unity Editor. It never resets a project or deletes files.
"""
from pathlib import Path
import argparse
import hashlib
import json
import shutil
import sys

PACKAGE=Path(__file__).resolve().parent
CLONE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
MAIN=Path('D:/unity/project/UDT3/UDT3')
SCOPES=('Assets','Packages','ProjectSettings')
OVERRIDES=('Assets/_UDT3/Scripts/UI/FlowSceneController.cs',
           'Assets/_UDT3/Scripts/UI/FlowSession.cs',
           'Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs',
           'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.VisitMap.cs')
TRANSFORMED=('Assets/_UDT3/Resources/WebProgressiveMediaManifest.asset',
             'Assets/_UDT3/Resources/WebProgressiveMediaManifest.asset.meta',
             'Assets/_WebProgressiveMedia','Assets/_WebProgressiveMedia.meta')

class InstallError(RuntimeError):
    pass

def require(condition,message):
    if not condition:raise InstallError(message)

def digest(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()

def safe_relative(value):
    path=Path(value)
    require(not path.is_absolute() and '..' not in path.parts,'Manifest contains an unsafe relative path.')
    return path

def load_contract():
    contract=json.loads((PACKAGE/'install-manifest.json').read_text(encoding='utf-8'))
    require(contract.get('schemaVersion')==1,'Unknown install manifest version.')
    require(Path(contract['ownedClone']).resolve()==CLONE.resolve(),'Owned clone identity changed; review rather than repoint this installer.')
    require(Path(contract['mainSource']).resolve()==MAIN.resolve(),'Main source identity changed; review the recorded baseline.')
    require(tuple(contract['scopes'])==SCOPES,'Baseline scope changed.')
    require(set(contract['existingOverrides'])==set(OVERRIDES),'The reviewed four-file override set changed.')
    require(digest(PACKAGE/'baseline-c-files.json')==contract['baselineManifestSha256'],'Baseline C manifest was edited.')
    require(digest(PACKAGE/'main-source-baseline.json')==contract['mainSourceManifestSha256'],'Main source manifest was edited.')
    seen=set()
    for row in contract['payload']:
        source=(PACKAGE/safe_relative(row['source'])).resolve()
        target=safe_relative(row['target'])
        require(source.is_relative_to(PACKAGE.resolve()),'A payload source escapes this package.')
        require(target.as_posix().startswith('Assets/_UDT3/'),'A payload target escapes the approved asset subtree.')
        require(target.as_posix().casefold() not in seen,'Duplicate payload target.')
        seen.add(target.as_posix().casefold())
        require(source.is_file() and digest(source)==row['sha256'] and source.stat().st_size==row['bytes'],
                'Frozen payload changed: '+row['source'])
    return contract

def current_files(root):
    found=set()
    for scope in SCOPES:
        folder=root/scope
        require(folder.is_dir(),'Missing baseline directory: '+str(folder))
        found.update(path.relative_to(root).as_posix() for path in folder.rglob('*') if path.is_file())
    return found

def check_snapshot(root,rows,alternatives=None,allowed_new=None):
    alternatives=alternatives or {}
    expected={row['path']:row for row in rows}
    for relative,row in expected.items():
        path=root/safe_relative(relative)
        require(path.is_file(),'Baseline file is missing: '+str(path))
        actual=digest(path)
        require(actual==row['sha256'] or actual==alternatives.get(relative),
                'Baseline content changed; review before installing: '+relative)
    for relative in sorted(current_files(root)-expected.keys()):
        path=root/safe_relative(relative)
        require(relative in (allowed_new or {}) and digest(path)==allowed_new[relative],
                'Unreviewed new source file: '+relative)

def preflight(clone=None):
    target=(clone or CLONE).resolve()
    require(target==CLONE.resolve() and target!=MAIN.resolve(),'Only the exact owned ProjectProgressive clone is allowed.')
    require(target.is_dir(),'Owned clone is missing. Start from a fresh baseline C copy.')
    for relative in TRANSFORMED:
        require(not (target/relative).exists(),'Clone already contains progressive extraction; restore a fresh baseline C copy first: '+relative)
    require(not (target/'Temp/UnityLockfile').exists(),'Close the owned clone Editor before installing runtime sources.')
    contract=load_contract()
    main_rows=json.loads((PACKAGE/'main-source-baseline.json').read_text(encoding='utf-8'))
    baseline_rows=json.loads((PACKAGE/'baseline-c-files.json').read_text(encoding='utf-8'))
    check_snapshot(MAIN.resolve(),main_rows)
    payload={row['target']:row['sha256'] for row in contract['payload']}
    overrides={path:entry['frozenSha256'] for path,entry in contract['existingOverrides'].items()}
    baseline_map={row['path']:row for row in baseline_rows}
    for relative,frozen_hash in payload.items():
        if relative in baseline_map and frozen_hash!=baseline_map[relative]['sha256']:
            require(relative in contract['existingOverrides'],'Unreviewed overwrite in payload: '+relative)
    for relative,entry in contract['existingOverrides'].items():
        require(baseline_map[relative]['sha256']==entry['baselineSha256'],'Override baseline pin changed: '+relative)
        require(payload[relative]==entry['frozenSha256'],'Override frozen pin changed: '+relative)
    check_snapshot(target,baseline_rows,overrides,payload)
    for row in contract['payload']:
        path=(target/safe_relative(row['target'])).resolve()
        require(path.is_relative_to(target),'A resolved output escapes the owned clone.')
        require(not path.exists() or (path.is_file() and path.stat().st_nlink==1),
                'Refuse non-regular or hard-linked output: '+row['target'])
    return target,contract,main_rows

def install(check_only=False,clone=None):
    target,contract,main_rows=preflight(clone)
    if not check_only:
        # Every validation above completes before the first write.
        for row in contract['payload']:
            source=PACKAGE/row['source'];destination=target/row['target']
            destination.parent.mkdir(parents=True,exist_ok=True)
            if not destination.exists() or digest(destination)!=row['sha256']:shutil.copy2(source,destination)
            require(digest(destination)==row['sha256'],'Installed bytes differ: '+row['target'])
        check_snapshot(MAIN.resolve(),main_rows)
    return {'status':'PASS','checkOnly':check_only,'payloadFiles':len(contract['payload']),
            'baselineFiles':contract['baselineFiles'],'mainSourceFilesChecked':len(main_rows),
            'mainSourceUnchanged':True,'ownedClone':str(target),'sourceStatus':contract['status']}

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check',action='store_true',help='Validate a clean clone without writing any file.')
    args=parser.parse_args()
    try:print(json.dumps(install(args.check),ensure_ascii=True))
    except (InstallError,OSError,KeyError,ValueError) as error:
        print(json.dumps({'status':'REFUSED','reason':str(error)},ensure_ascii=True),file=sys.stderr)
        return 1
    return 0

if __name__=='__main__':raise SystemExit(main())
