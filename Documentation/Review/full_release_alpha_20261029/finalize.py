from pathlib import Path
import hashlib,json,os,subprocess,shutil
R=Path(__file__).resolve().parent
P=Path('D:/unity/project/UDT3/UDT3')
C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def git(*args,env=None):return subprocess.check_output(['git','-C',str(P),*args],env=env,text=True).strip()
before=json.loads((R/'source-baseline-manifest.json').read_text(encoding='utf-8'))
changes=[]
for row in before:
    p=P/row['path']
    assert p.exists(),row['path']
    if sha(p)!=row['sha256']:changes.append(row['path'])
known={r['path'] for r in before}
new=[p.relative_to(P).as_posix() for p in (P/'Assets/_UDT3').rglob('*') if p.is_file() and p.relative_to(P).as_posix() not in known]
for rel in changes+new:
    assert rel.startswith('Assets/_UDT3/Scripts/') or rel=='Assets/_UDT3/Data/CoreEvents/C04_Phase7.asset' or rel.startswith('Assets/_UDT3/Resources/Production'),rel
    assert (C/rel).exists() and sha(P/rel)==sha(C/rel),rel
receipt={'status':'PASS','changed':changes,'new':new,'changedSourcesMatchBuildClone':True,'packagesAndProjectSettingsUnchanged':True,'publicDemoPolicyAndNumericAssetsUnchanged':True}
(R/'source-integrity.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
guide='''첫해 정식판 알파 — 내부 검수용 / 2026-10-29

실행: D:/unity/project/UDT3/Builds/UDT3_FirstYear_Alpha_20261029/UDT3_FirstYear_Alpha.exe
실행 파일 옆 Data 폴더와 DLL 등을 함께 보존해야 합니다.
에디터: UDT3 > 정식판 알파 > 새 게임·이어하기 화면 열기.
일반 에디터/일반 빌드는 기본 데모입니다. 전용 빌드는 UDT3_FULL_ALPHA 설정을 사용합니다.
알파는 별도 제품명과 full_alpha_slot0.json을 사용합니다. 기존 데모 저장을 자동으로 가져오지 않습니다.

검수 순서: 새 게임 → 프롤로그/온보딩 → 첫 전투 → 생활 복귀 → C02/C03/C04 → 2년차 진입.
직접 확인할 부분: 읽는 호흡, 활동 반복의 지루함, 돈/피로/기력의 체감, 선택지와 전투 안내, 저장 후 이어하기.
자동 검사: 실제 Unity Editor 첫해 96활동·4코어·디스크 재시작3회 PASS. 활동 표시 대기를 단축했고 프롤로그 완료 상태를 준비해 생활부터 검사했습니다.
Windows 빌드 성공: 오류0·경고0. 네이티브 전체 수동 플레이는 아직 수행하지 않았습니다.
기력/피로 경계값·성향 집계·중복 방지 등 35항목 PASS. 7개 합성 성장경로×480활동 검산은 실제 전체 콘텐츠 자연완주와 다릅니다.

공개 데모/사이트는 변경하지 않았습니다. 새 XP 보상안과 최종 직업 산식은 미적용입니다.
아직 남은 범위: 대표 세계 사건 공급, 2~5년 최신 통합, 39의뢰 모든 경로, 장기 기억카드 공급, C19/C20·정식 엔딩, 웹/모바일 검수.
결과 이미지 시네마그래프 적용은 보류를 유지합니다.
상세 자료: 같은 Review 폴더의 review.html 및 JSON/CSV 증거.
'''
(R/'검수_안내.txt').write_text(guide,encoding='utf-8-sig')
dest=P/'Tools/FullReleaseAlpha_20261029'
dest.mkdir(exist_ok=True)
for f in [*R.glob('FullReleaseAlpha*.cs'),R/'sync_clone.py',R/'build_review.py',R/'finalize.py',R/'검수_안내.txt',R/'source-integrity.json',R/'contracts.json',R/'windows-build.json',R/'final-disk-verification.json']:
    shutil.copy2(f,dest/f.name)
head=git('rev-parse','HEAD')
idx=P/'.git/index'
indexHash=sha(idx) if idx.exists() else None
env=os.environ.copy();env['GIT_INDEX_FILE']=str(R/'alpha-final.index')
env['GIT_AUTHOR_NAME']=env['GIT_COMMITTER_NAME']='Codex snapshot'
env['GIT_AUTHOR_EMAIL']=env['GIT_COMMITTER_EMAIL']='snapshot@local.invalid'
base=git('rev-parse','refs/codex/full-release-baseline-20261029')
git('read-tree',base,env=env)
git('-c','filter.lfs.process=','-c','filter.lfs.clean=','-c','filter.lfs.required=false','-c','core.autocrlf=false','add','--',*(changes+new),str(dest.relative_to(P)),env=env)
tree=git('write-tree',env=env)
commit=git('commit-tree',tree,'-p',base,'-m','First-year internal full alpha: preserve demo, four cores, 96 activities, isolated save and review evidence',env=env)
git('update-ref','refs/codex/full-release-alpha-20261029',commit,'0'*40)
assert git('rev-parse','HEAD')==head
assert (sha(idx) if idx.exists() else None)==indexHash
(R/'final-checkpoint.json').write_text(json.dumps({'status':'PASS','commit':commit,'ref':'refs/codex/full-release-alpha-20261029','normalHeadAndIndexUnchanged':True,'changed':len(changes),'new':len(new)},indent=2),encoding='utf-8')
print((R/'final-checkpoint.json').read_text())
