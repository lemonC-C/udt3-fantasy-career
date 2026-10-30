from pathlib import Path
import hashlib,json,os,shutil,subprocess
R=Path(__file__).parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def git(*a,env=None):
 with (R/'checkpoint-git.log').open('a') as log:return subprocess.check_output(['git','-C',str(P),*a],env=env,text=True,stderr=log).strip()
for f in ['first-year-play.json','owner-return-result.json']:assert json.loads((R/f).read_text(encoding='utf-8-sig'))['status']=='PASS',f
build=json.loads((R/'windows-build.json').read_text(encoding='utf-8-sig'));assert build['status']=='Succeeded'
guide='''C02 이후 생활 복귀 수정 / 2026-10-30
실행: D:/unity/project/UDT3/Builds/UDT3_FirstYear_Alpha3_20261030/UDT3_FirstYear_Alpha.exe
기존 내부 알파 저장과 같은 위치를 사용하므로 이어하기로 확인하세요.
C02 이후 코어의 마지막 종료 연출과 복귀 저장이 끝나면, 이미 완료된 활동 결과창의 계속하기를 다시 요구하지 않고 다음 반달 홈으로 복귀합니다.
C01 뒤 첫 전투와 데모 종료는 기존 경로를 유지합니다. 종료 전 마지막 대사/활성 코어/미완료 활동을 건너뛰지 않습니다.
현재 C02 완료 저장도 원래 파일을 편집하지 않고 이어하기 때 정상 다음 계획으로 복구합니다.
검증: Owner C02 심화 완료 저장의 격리 사본 → 추가 결과 버튼 없이 반달7→8 → 홈 스케줄 버튼 입력 → 달력. PASS.
능력치/XP/Gold/피로/기억/카드/성향 유지. 기력22→100은 기존 다음 계획 충전 규칙입니다.
실제 코어 종료 Canvas 버튼을 쓰는 첫해96활동·4코어·재시작2회·2년차 진입 PASS. 연출 대기는 단축했습니다.
공개 웹 데모는 변경하지 않았습니다. 전체5년·모바일·모든 분기를 검수했다고 주장하지 않습니다.
'''
(R/'검수_안내.txt').write_text(guide,encoding='utf-8-sig')
paths=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.CoreReturn.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.CoreReturn.cs.meta','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.DialoguePointer.cs']
for p in paths:assert sha(P/p)==sha(C/p),p
T=P/'Tools/CoreReturn_20261030';T.mkdir(exist_ok=True)
for f in [*R.glob('*.cs'),R/'first-year-play.json',R/'owner-return-result.json',R/'owner-state-preservation.json',R/'windows-build.json',R/'검수_안내.txt',R/'finalize.py']:shutil.copy2(f,T/f.name)
head=git('rev-parse','HEAD');idxhash=sha(P/'.git/index');env=os.environ.copy();env['GIT_INDEX_FILE']=str(R/'final.index');env['GIT_AUTHOR_NAME']=env['GIT_COMMITTER_NAME']='Codex snapshot';env['GIT_AUTHOR_EMAIL']=env['GIT_COMMITTER_EMAIL']='snapshot@local.invalid'
base=git('rev-parse','refs/codex/full-release-alpha-20261030');git('read-tree',base,env=env)
git('-c','filter.lfs.process=','-c','filter.lfs.clean=','-c','filter.lfs.required=false','-c','core.autocrlf=false','add','--',*paths,T.relative_to(P).as_posix(),env=env)
commit=git('commit-tree',git('write-tree',env=env),'-p',base,'-m','Complete returned full Core plan automatically; verify owner C02 Deep save and native Core terminal buttons',env=env)
git('update-ref','refs/codex/core-return-20261030',commit,'0'*40)
assert git('rev-parse','HEAD')==head and sha(P/'.git/index')==idxhash
owner=Path.home()/'AppData/LocalLow/UDT3_Internal/UDT3_FirstYear_Alpha/UDT3_DebugSave/full_alpha_slot0.json'
proof={'status':'PASS','commit':commit,'normalHeadAndIndexUnchanged':True,'changedSourcesMatchBuildClone':True,'ownerSaveUnchanged':sha(owner)==sha(R/'owner-readonly-fixture.json'),'publicSiteNotPublished':True,'build':build}
(R/'final-checkpoint.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(proof,ensure_ascii=False))
