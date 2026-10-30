from pathlib import Path
import hashlib, json, os, subprocess, time, zipfile

ROOT = Path('D:/unity/project/UDT3/UDT3')
REVIEW = Path(__file__).resolve().parent
REF = 'refs/codex/full-release-baseline-20261029'

def git(*args, env=None):
    with (REVIEW/'snapshot-git.log').open('a', encoding='utf-8') as errors:
        return subprocess.check_output(['git', '-C', str(ROOT), *args], env=env, text=True, stderr=errors).strip()

def main():
    assert not (REVIEW/'baseline.json').exists(), 'Do not replace an existing baseline.'
    start=time.time()
    status=git('status','--porcelain=v1')
    index=REVIEW/'baseline.index'
    assert not index.exists()
    env=os.environ.copy()
    env['GIT_INDEX_FILE']=str(index)
    env['GIT_AUTHOR_NAME']=env['GIT_COMMITTER_NAME']='Codex snapshot'
    env['GIT_AUTHOR_EMAIL']=env['GIT_COMMITTER_EMAIL']='snapshot@local.invalid'
    git('read-tree','HEAD',env=env)
    # Private local reference: avoid invoking an LFS filter process for thousands of
    # historical evidence files. Capture the game source directly, archive Tools separately.
    git('-c','filter.lfs.process=','-c','filter.lfs.clean=','-c','filter.lfs.required=false',
        '-c','core.autocrlf=false','add','-A','--','Assets','Packages','ProjectSettings',env=env)
    tree=git('write-tree',env=env)
    commit=git('commit-tree',tree,'-p',git('rev-parse','HEAD'),'-m',
               'Preserve existing UDT3 work before full-release alpha integration; includes pre-existing owner work',env=env)
    git('update-ref',REF,commit,'0'*40)
    assert git('status','--porcelain=v1')==status, 'Working tree/index status changed.'
    with zipfile.ZipFile(REVIEW/'tools-baseline.zip','w',compression=zipfile.ZIP_DEFLATED,compresslevel=1) as archive:
        for p in (ROOT/'Tools').rglob('*'):
            if p.is_file(): archive.write(p,p.relative_to(ROOT).as_posix())
    rows=[]
    for rel in ['Assets/_UDT3','Packages','ProjectSettings']:
        for p in sorted((ROOT/rel).rglob('*')):
            if p.is_file():
                rows.append({'path':p.relative_to(ROOT).as_posix(),'bytes':p.stat().st_size,
                             'sha256':hashlib.file_digest(p.open('rb'),'sha256').hexdigest()})
    (REVIEW/'source-baseline-manifest.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
    receipt={'ref':REF,'commit':commit,'tree':tree,'workingTreeAndNormalIndexUnchanged':True,
             'preExistingOwnerChangesIncluded':True,'fileCount':len(rows),'seconds':time.time()-start,
             'publicSiteUntouched':True,'toolsArchive':'tools-baseline.zip','scope':'All Assets, Packages, ProjectSettings captured using a separate Git index; Tools archived separately. No checkout/reset or normal branch/index change.'}
    (REVIEW/'baseline.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8')
    print(json.dumps(receipt))

if __name__=='__main__': main()
