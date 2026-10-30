from pathlib import Path
import hashlib,json,os,subprocess,shutil
R=Path(__file__).parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def git(*a,env=None):
 with (R/'checkpoint.log').open('a') as log:return subprocess.check_output(['git','-C',str(P),*a],env=env,text=True,stderr=log).strip()
build=json.loads((R/'windows-build.json').read_text(encoding='utf-8-sig'));assert build['status']=='Succeeded'
rel='Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Home.cs';assert sha(P/rel)==sha(C/rel)
T=P/'Tools/StatAlignment_20261030';T.mkdir(exist_ok=True)
for f in [*R.glob('*.cs'),R/'preview.json',R/'windows-build.json',R/'finalize.py']:shutil.copy2(f,T/f.name)
head=git('rev-parse','HEAD');idx=sha(P/'.git/index');env=os.environ.copy();env['GIT_INDEX_FILE']=str(R/'final.index');env['GIT_AUTHOR_NAME']=env['GIT_COMMITTER_NAME']='Codex snapshot';env['GIT_AUTHOR_EMAIL']=env['GIT_COMMITTER_EMAIL']='snapshot@local.invalid'
base=git('rev-parse','refs/codex/core-return-20261030');git('read-tree',base,env=env)
git('-c','filter.lfs.process=','-c','filter.lfs.clean=','-c','filter.lfs.required=false','-c','core.autocrlf=false','add','--',rel,T.relative_to(P).as_posix(),env=env)
commit=git('commit-tree',git('write-tree',env=env),'-p',base,'-m','Center stat name value gauge groups per axis; improve type hierarchy and keep gauge caches transient',env=env);git('update-ref','refs/codex/stat-alignment-20261030',commit,'0'*40)
assert git('rev-parse','HEAD')==head and sha(P/'.git/index')==idx
out={'status':'PASS','commit':commit,'normalHeadAndIndexUnchanged':True,'sourceMatchesBuildClone':True,'scope':'One presentation file; no gameplay numbers or saves edited','build':build};(R/'final-checkpoint.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(out,ensure_ascii=False))
