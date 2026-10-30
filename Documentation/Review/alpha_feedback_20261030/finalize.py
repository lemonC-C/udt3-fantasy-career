from pathlib import Path
import hashlib,json,os,shutil,subprocess
P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');R=Path(__file__).parent
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def git(*a,env=None):return subprocess.check_output(['git','-C',str(P),*a],env=env,text=True).strip()
for name in ['ui-regression.json','faint-regression.json','retreat-regression.json','first-year-play-final.json']:
 assert json.loads((R/name).read_text(encoding='utf-8'))['status']=='PASS',name
assert json.loads((R/'windows-build.json').read_text())['status']=='Succeeded'
guide='''알파2 검수 수정본 / 2026-10-30
실행: D:/unity/project/UDT3/Builds/UDT3_FirstYear_Alpha_20261030/UDT3_FirstYear_Alpha.exe
기존 내부 알파와 제품명·저장 파일 위치가 같으므로 이어하기를 사용할 수 있습니다.
기존 실행 파일은 덮어쓰지 않았습니다. 새 폴더 전체를 함께 보존하세요.
수정: 종료 확인 버튼·뮤직룸 글씨, 탐방 흰색 조작 버튼, 조우 중 미리 뜨던 결정 라벨, 탐방 결과창과 익명 탐방 이미지.
탐방은 첫 전투를 완료한 뒤 열립니다. 과거 확정된 탐방 일정은 저장 복원을 위해 유지합니다.
첫 전투 완료 후 코어 입력 잠금까지 해제하는 생활 복귀 API를 호출하도록 보완했습니다.
첫해96활동·4코어·2년차, 탐방 전투 결과→필드→결과→다음 활동, 여유1 시험 상태의 기절→여관 회복→다음 활동을 검사했습니다.
원래 진행 정지 상황을 동일하게 재현했다고 단정하지 않습니다. 현재 시험한 버튼 경로는 통과했습니다.
공개 사이트·기존 XP 수치·대사 원문은 변경하지 않았습니다.
노션: https://app.notion.com/p/4085072731a781258f0aca1d49373bce
'''
(R/'검수_안내.txt').write_text(guide,encoding='utf-8-sig')
T=P/'Tools/AlphaFeedback_20261030';T.mkdir(exist_ok=True)
for f in [*R.glob('*.cs'),*R.glob('*.json'),R/'finalize.py',R/'검수_안내.txt']:
 if f.name in ['ui-year2-fixture.json','ui-prior-save.json']:continue
 shutil.copy2(f,T/f.name)
head=git('rev-parse','HEAD');index=P/'.git/index';prior=sha(index)
env=os.environ.copy();env['GIT_INDEX_FILE']=str(R/'final.index')
env['GIT_AUTHOR_NAME']=env['GIT_COMMITTER_NAME']='Codex snapshot'
env['GIT_AUTHOR_EMAIL']=env['GIT_COMMITTER_EMAIL']='snapshot@local.invalid'
base=git('rev-parse','refs/codex/full-release-alpha-20261029');git('read-tree',base,env=env)
git('-c','filter.lfs.process=','-c','filter.lfs.clean=','-c','filter.lfs.required=false','-c','core.autocrlf=false','add','--','Assets/_UDT3/Scripts',T.relative_to(P).as_posix(),env=env)
tree=git('write-tree',env=env)
paths=git('diff-tree','--no-commit-id','--name-only','-r',base,tree).splitlines()
runtime=[s for s in paths if s.startswith('Assets/')]
for s in runtime:assert sha(P/s)==sha(C/s),s
commit=git('commit-tree',tree,'-p',base,'-m','Alpha2 owner feedback: consistent UI, first battle exploration gate and terminal return cleanup',env=env)
git('update-ref','refs/codex/full-release-alpha-20261030',commit,'0'*40)
assert git('rev-parse','HEAD')==head and sha(index)==prior
receipt={'status':'PASS','commit':commit,'normalHeadAndIndexUnchanged':True,'buildCloneMatchesChangedRuntime':True,'runtimeChanged':runtime,'publicSiteNotPublished':True}
(R/'final-checkpoint.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(receipt,ensure_ascii=False))
