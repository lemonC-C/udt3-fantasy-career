from pathlib import Path
from datetime import datetime,timezone
import json,hashlib,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_dialogue_polish_20261030')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    reports={}
    for name in ['batch-audit.json','play-audit.json','dialogue-reader-regression.json','dialogue-log-layout-audit.json','windows-build.json']:
        data=json.loads((REVIEW/name).read_text(encoding='utf-8-sig'))
        assert data['status'] in ('PASS','Succeeded'),name
        reports[name]=data
    play=reports['play-audit.json'];build=reports['windows-build.json']
    assert play['nativeSkipConfirmations']>0 and play['chiefSkipConfirmations']>0 and play['visitSkipConfirmations']>0
    assert play['diskResumes']==2 and play['birthdayBackgroundVisible'] and play['bonusRainbowRendered']
    assert play['repeatMenuScreenshot'] and play['frameDiagnostic']
    assert build['errors']==0 and Path(build['output']).is_file()
    candidates=list((ROOT/'Assets/_UDT3/Scripts').rglob('*'))
    for p in ['Assets/_UDT3/Resources/EventPresentationMedia.asset','Assets/_UDT3/Resources/EventPresentationMedia.asset.meta',
              'Assets/_UDT3/Art/BG/생일.png','Assets/_UDT3/Art/BG/생일.png.meta','Assets/_UDT3/Art/BG/새봄 대축제.png','Assets/_UDT3/Art/BG/새봄 대축제.png.meta']:
        candidates.append(ROOT/p)
    changes=[]
    for source in candidates:
        if not source.is_file():continue
        relative=source.relative_to(ROOT);before=BASE/relative;tested=CLONE/relative
        if before.exists() and sha(before)==sha(source):continue
        assert tested.is_file(),str(relative)
        if source.name in ['DialogueLogV122Audit.cs','DialogueReaderRegressionAudit.cs']:
            expected=source.read_text(encoding='utf-8-sig')
            for old in ['dialogue_log_portraits_v122_20261027','dialogue_reader_regression_20261030']:
                expected=expected.replace('D:/unity/project/UDT3/Review/'+old,REVIEW.as_posix())
            assert tested.read_text(encoding='utf-8-sig')==expected,str(relative)
        else:assert sha(tested)==sha(source),str(relative)
        changes.append({'path':relative.as_posix(),'before':sha(before) if before.exists() else None,'after':sha(source)})
    imported=json.loads((ROOT/'Tools/EventBackgroundImport_20261030/asset_import_manifest.json').read_text(encoding='utf-8'))
    for item in imported:assert sha(Path(item['source'])).upper()==item['sha256']==sha(ROOT/item['destination']).upper()
    lock=json.loads(Path('D:/unity/project/UDT3/Review/birthday_user_revision_v5_20261030/approval_lock.json').read_text(encoding='utf-8-sig'))
    for name,expected in lock['sourceFiles'].items():
        assert sha(Path('D:/unity/project/UDT3/Review/birthday_user_revision_v5_20261030')/name)==expected
    screenshots=[]
    for key in ['dialogueScreenshot','rewardScreenshot','homeScreenshot','bonusMenuScreenshot','repeatMenuScreenshot']:
        path=Path(play[key]);assert path.is_file()
        screenshots.append({'path':path.name,'sha256':sha(path)})
    receipt={'status':'IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING','createdUtc':datetime.now(timezone.utc).isoformat(),
             'baseCommit':'133f6ee7ebefef330bf7a6c902e9630067eaaa36','saveVersion':24,'saveSchemaChanged':False,
             'sourceChanges':changes,'reports':reports,'screenshots':screenshots,'importedArt':imported,
             'approvedBirthdayManuscriptUnchanged':True,'springFestivalExecutionAdded':False,'ownerSaveAccess':False,
             'ownerPlayApproved':False,'publicDemoPublished':False,
             'limitations':['Native buttons and actual gameplay callbacks were driven programmatically with explicit batch focus; physical mouse/touch input was not tested.',
                            'Natural WORK cards/results verified; LEARN preview/reward/save coverage uses a separately labelled disposable eligibility fixture.',
                            'Spring festival background is registered and resolves to its Sprite; a festival event executor was not created.',
                            'Initial failures were audit-fixture profile and already-open-picker test errors; visual review additionally found and fixed native rainbow rendering before final build.']}
    path=HERE/'integration_receipt.json';path.write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    shutil.copy2(path,REVIEW/path.name)
    guide='''대화·생일 UI 보완 검수본 — 2026-10-30

실행 파일
'''+build['output']+'''

확인할 곳
1. 온보딩/방문/생일 대화 로그: 플레이어는 이름·사진 없이 오른쪽 파란 말풍선. NPC는 이름·원형 사진, 나레이션은 중앙 정렬.
2. 온보딩·방문의 스킵 버튼 → 확인: 대화를 넘기고 다음 선택지에서 멈춘다. 선택을 자동으로 결정하지 않는다.
3. 생일 다음 반달: 첫 대상 선택에는 증가한 임금 또는 XP와 +25% 안내, 부드럽게 흐르는 둥근 무지개 테두리.
4. 같은 NPC의 같은 종류 활동을 다른 뒤쪽 칸에서 고르면 보너스 안내/테두리/생일 알림이 없다. 첫 선택 취소·교체 시 복구된다. 일하기/배우기는 각각 별개다.
5. 계획 목록에는 적용 자리의 보너스가 표시된다. 앞선 칸에 대상 활동을 새로 넣으면 실제 시간 순서의 첫 칸으로 보너스 표시가 이동한다.
6. 생일 축하와 회복 안내에는 새 생일 배경. 끝나면 원래 생활 배경으로 돌아온다.

빠른 생일 확인: 새 게임 생일을 3월1일로 정해 첫 반달을 마친다. 기존 저장은 이번 반달의 생일을 소급하지 않는다.
새봄 대축제 배경은 등록·불러오기까지 완료했다. 계절 사건 실행기는 아직 없어 축제 장면 자동 발동은 이번에 추가하지 않았다.
저장 형식은 Save24 유지. 기존 생일 알파 저장과 이어서 사용할 수 있다.
내부 자동 검사·실제 실행 화면·저장 재시작 검사와 Windows 빌드는 완료했다. 직접 플레이 검수는 별도다.
'''
    for target in [HERE/'검수_안내.txt',REVIEW/'검수_안내.txt']:
        target.write_text(guide,encoding='utf-8',newline='\n')
    for name in ['BirthdayPolishPlayAudit.cs','BirthdayPolishBatchAudit.cs','BirthdayPolishBuild.cs','DialogueReaderRegressionAudit.cs','DialogueLogV122Audit.cs']:
        target=HERE/'Executed'/name;target.parent.mkdir(exist_ok=True)
        shutil.copy2(CLONE/'Assets/_UDT3/Scripts/Editor'/name,target)
    print(json.dumps({'status':receipt['status'],'sourceFiles':len(changes),'build':build['output']},ensure_ascii=False))
if __name__=='__main__':main()
