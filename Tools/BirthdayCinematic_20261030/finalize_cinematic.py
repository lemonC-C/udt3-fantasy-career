from pathlib import Path
from datetime import datetime,timezone
import json,hashlib,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_cinematic_20261030')
BASE_COMMIT='4d1c5707b0051e4be3fc857ca94aafa93368b426'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    reports={}
    for name in ['batch-audit.json','play-audit.json','windows-build.json']:
        data=json.loads((REVIEW/name).read_text(encoding='utf-8-sig'))
        assert data['status'] in ('PASS','Succeeded'),name
        reports[name]=data
    play=reports['play-audit.json'];build=reports['windows-build.json']
    assert play['friendPortraitMask']==7 and play['diskResumes']==3 and play['frameDiagnostic']
    assert all(play[x] for x in ['entryFadeObserved','revealObserved','holdObserved','dimObserved','exitHoldObserved','resultRestartVerified'])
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
             'timingScope':'C01-overlap native flow plus pure timing; ordinary inherited fade is source-reviewed, not a second full native playthrough.',
             'resultAcknowledgment':'Existing MemoryState UI tag; no new save schema.',
             'ownerSaveAccess':False,'ownerPlayApproved':False,'publicDemoPublished':False,
             'limits':['Native button callbacks were driven programmatically with explicit batch focus, not a full physical mouse/touch review.',
                       'The frame resize/press matrix is an isolated actual-component fixture; visible production card/image corners and wage Text styles are checked in actual game execution.',
                       'WORK uses natural eligibility; LEARN bonus checks retain their separately labelled synthetic eligibility fixture.']}
    for target in [HERE/'integration_receipt.json',REVIEW/'integration_receipt.json']:
        target.write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    guide='''생일 진입·결과·홈 복귀 연출 검수본

실행
'''+build['output']+'''

확인할 부분
- 무지개 테두리는 전체 가로·세로 각각2 논리 단위 확장했다. 각 가장자리로1씩 늘어나며 두께6과 둥근 모서리·누름 동작은 유지한다.
- 생일 진입은 현재 화면 검정 페이드아웃1초 → 생일 배경 페이드인1초 → 밝은 배경1초 대기 → 기존 dim0.5초 → 대화 시작이다.
- 직전 활동 결과가 이미1초 페이드아웃을 했다면 그 페이드만 이어받아 중복하지 않는다. 오래된 검정 상태만 남아 있는 전투 후 복귀는 새 페이드아웃을 실행한다.
- 생일 대화 뒤 기존 간단 팝업 대신 활동 결과 형식의 이미지/설명·피로/참석자 친밀도 게이지·다음 반달 보너스를 표시한다.
- 결과 게이지 재생이 끝난 후 계속하기가 나온다. 누르면 페이드아웃1초 → 검정1초 대기 → 다음 홈이다.
- 결과 확인 전 저장을 다시 열면 결과를 복원하며 보상을 반복 지급하지 않는다. 확인한 친밀도는 별도 팝업으로 중복 안내하지 않는다.
- 기존 돈 +원래G → 증가G(증가액만 굵게), 친구3명 캐릭터와 로그 사진, NPC별 다음 반달 보너스 규칙은 유지한다.

빠른 확인: 새 게임 생일을3월1일로 정해 첫 반달을 마친다.
자동 실제 실행 검수는 C01/필수 전투와 겹친5월31일 생일에서 입장 전체순서·대화·활동형 결과·결과 재시작·퇴장 검정1초·홈·다음 반달 보너스까지 확인했다. 별도 저장 재시작3회, 시간 계산5841검사, 카드/보너스354검사 통과.
Save24 유지. 결과 확인 여부는 기존 MemoryState의 UI 태그로 저장한다. 승인 원고8파일 변경 없음. 사용자 저장 접근 없이 별도 검사 저장만 사용했다.
Windows 빌드 오류0·경고0. 직접 플레이/모든 기기/최종년차 UI 전수 검수는 별도다.
'''
    for target in [HERE/'검수_안내.txt',REVIEW/'검수_안내.txt']:
        target.write_text(guide,encoding='utf-8',newline='\n')
    for name in ['BirthdayCinematicBatchAudit.cs','BirthdayCinematicPlayAudit.cs','BirthdayCinematicBuild.cs','BirthdayPlanPreviewAudit.cs','BirthdayCinematicTimingAudit.cs']:
        dest=HERE/'Executed'/name;dest.parent.mkdir(exist_ok=True)
        shutil.copy2(CLONE/'Assets/_UDT3/Scripts/Editor'/name,dest)
    print(json.dumps({'status':receipt['status'],'sourceFiles':len(changes),'friendPortraitMask':play['friendPortraitMask'],'build':build['output']},ensure_ascii=False))
if __name__=='__main__':main()
