from pathlib import Path
from datetime import datetime,timezone
import json,hashlib,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_visual_refine_20261030')
BASE_COMMIT='a81e1a8ce789ab5368b50179ccdffb556d7d018a'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    reports={}
    for name in ['batch-audit.json','play-audit.json','windows-build.json']:
        data=json.loads((REVIEW/name).read_text(encoding='utf-8-sig'))
        assert data['status'] in ('PASS','Succeeded'),name
        reports[name]=data
    play=reports['play-audit.json'];build=reports['windows-build.json']
    assert play['friendPortraitMask']==7 and play['diskResumes']==2 and play['frameDiagnostic']
    assert build['errors']==0 and build['warnings']==0 and Path(build['output']).is_file()
    changes=[]
    for source in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if not source.is_file():continue
        relative=source.relative_to(ROOT);before=BASE/relative;tested=CLONE/relative
        if before.exists() and sha(before)==sha(source):continue
        assert tested.is_file() and sha(tested)==sha(source),str(relative)
        changes.append({'path':relative.as_posix(),'before':sha(before) if before.exists() else None,'after':sha(source)})
    lock_dir=Path('D:/unity/project/UDT3/Review/birthday_user_revision_v5_20261030')
    lock=json.loads((lock_dir/'approval_lock.json').read_text(encoding='utf-8-sig'))
    for name,expected in lock['sourceFiles'].items():assert sha(lock_dir/name)==expected
    screenshots=[]
    paths=[Path(play[key]) for key in ['dialogueScreenshot','rewardScreenshot','homeScreenshot','bonusMenuScreenshot','repeatMenuScreenshot']]
    for friend in ['FRIEND_URIYA','FRIEND_DEBORAH','FRIEND_TIMOTHY']:
        paths.append(REVIEW/('birthday-'+friend+'-'+play['runId']+'.png'))
    for path in paths:
        assert path.is_file();screenshots.append({'path':path.name,'sha256':sha(path)})
    receipt={'status':'IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING','createdUtc':datetime.now(timezone.utc).isoformat(),
             'baseCommit':BASE_COMMIT,'sourceChanges':changes,'reports':reports,'screenshots':screenshots,
             'approvedManuscriptUnchanged':True,'saveVersion':24,'saveSchemaChanged':False,
             'ownerSaveAccess':False,'ownerPlayApproved':False,'publicDemoPublished':False,
             'limits':['Native button callbacks were driven programmatically with explicit batch focus, not a full physical mouse/touch review.',
                       'The frame resize/press matrix is an isolated actual-component fixture; visible production card/image corners and wage Text styles are checked in actual game execution.',
                       'WORK uses natural eligibility; LEARN bonus checks retain their separately labelled synthetic eligibility fixture.']}
    for target in [HERE/'integration_receipt.json',REVIEW/'integration_receipt.json']:
        target.write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    guide='''생일 테두리·임금·친구 이미지 보완 검수본 — 2026-10-30

실행
'''+build['output']+'''

확인할 부분
- 무지개 테두리는 카드의 실제 끝선과 같은 크기·모서리를 따르며 기존 4보다 두꺼운 6 논리 px이다. 카드를 눌러도 함께 줄어든다.
- 보너스 일하기의 돈 표시는 돈 +원래G → 증가G이며 증가한 금액만 굵다. 생일 임금 설명 줄은 없다.
- 보너스를 다른 칸에 이미 예약했으면 기존처럼 일반 금액만 표시한다. 취소/교체/앞자리 삽입과 실제 +25% 계산은 유지한다.
- 생일에서 우리야·드보라·디모데가 말하면 기존 친구 캐릭터 이미지가 표시된다. 대화 로그 사진도 같은 인물이다.
- 플레이어와 나레이션에는 캐릭터 이미지를 표시하지 않는다.

빠른 생일 확인: 새 게임 생일을 3월1일로 정하고 첫 반달을 마친다.
실제 검사에서는 C01/필수 전투 뒤 생일, 세 친구 모두의 이미지와 로그 사진, 다음 반달 돈 표시·첫 보상만 지급, 재시작2회를 확인했다.
Windows 빌드 오류0·경고0. Save24 유지, 승인 원고 변경 없음. 직접 플레이 검수는 별도다.
'''
    for target in [HERE/'검수_안내.txt',REVIEW/'검수_안내.txt']:
        target.write_text(guide,encoding='utf-8',newline='\n')
    for name in ['BirthdayVisualRefineBatchAudit.cs','BirthdayVisualRefinePlayAudit.cs','BirthdayVisualRefineBuild.cs','BirthdayPlanPreviewAudit.cs']:
        dest=HERE/'Executed'/name;dest.parent.mkdir(exist_ok=True)
        shutil.copy2(CLONE/'Assets/_UDT3/Scripts/Editor'/name,dest)
    print(json.dumps({'status':receipt['status'],'sourceFiles':len(changes),'friendPortraitMask':play['friendPortraitMask'],'build':build['output']},ensure_ascii=False))
if __name__=='__main__':main()
