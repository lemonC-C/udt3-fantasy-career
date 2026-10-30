from pathlib import Path
import hashlib, json, shutil
from datetime import datetime, timezone

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE=Path('D:/GitHub/udt3-fantasy-career')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_integration_20261030')
APPROVED=Path('D:/unity/project/UDT3/Review/birthday_user_revision_v5_20261030')
def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
    batch=json.loads((REVIEW/'batch-audit.json').read_text(encoding='utf-8-sig'))
    play=json.loads((REVIEW/'play-audit.json').read_text(encoding='utf-8-sig'))
    build=json.loads((REVIEW/'windows-build.json').read_text(encoding='utf-8-sig'))
    disk=json.loads((REVIEW/'disk-migration.json').read_text(encoding='utf-8-sig'))
    assert batch['status']=='PASS' and play['status']=='PASS'
    assert build['status']=='Succeeded' and build['errors']==0 and Path(build['output']).is_file()
    assert disk['status']=='PASS' and disk['oldBytesPreserved'] and disk['newVersionLoaded'] and not disk['ownerSaveAccess']
    for name in ['manuscript_runtime_audit.json','domain_audit.json']:
        source=CLONE/'Tools/BirthdayIntegration_20261030'/name
        assert json.loads(source.read_text(encoding='utf-8-sig'))['status']=='PASS'
        shutil.copy2(source,HERE/name);shutil.copy2(source,REVIEW/name)
    lock=json.loads((APPROVED/'approval_lock.json').read_text(encoding='utf-8-sig'))
    manuscript=[]
    for name,expected in lock['sourceFiles'].items():
        actual=sha(APPROVED/name);assert actual==expected
        manuscript.append({'file':name,'sha256':actual})
    changed=[]
    for directory in ['Assets/_UDT3/Scripts','Assets/_UDT3/Resources/Birthday']:
        for source in (ROOT/directory).rglob('*'):
            if not source.is_file():continue
            relative=source.relative_to(ROOT);base=BASE/relative;clone=CLONE/relative
            if base.exists() and sha(base)==sha(source):continue
            assert clone.is_file() and sha(clone)==sha(source),str(relative)
            changed.append({'path':relative.as_posix(),'before':sha(base) if base.exists() else None,'after':sha(source)})
    images=[]
    for field in ['dialogueScreenshot','rewardScreenshot','homeScreenshot','bonusMenuScreenshot']:
        path=Path(play[field]);assert path.is_file() and path.stat().st_size>0
        images.append({'path':path.name,'sha256':sha(path),'bytes':path.stat().st_size})
    report={
        'status':'IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING',
        'createdAt':datetime.now(timezone.utc).isoformat(),
        'saveVersion':24,'sourceChanges':changed,
        'packagingSupplement':[{'path':'Assets/_UDT3/Resources/Birthday.meta','before':None,'after':sha(ROOT/'Assets/_UDT3/Resources/Birthday.meta')}],
        'approvedManuscriptUnchanged':manuscript,
        'manuscriptFingerprint':lock['dialogueAndEditorFingerprintUnchanged'],
        'batch':batch,'play':play,'build':build,'diskMigration':disk,'screenshots':images,
        'publicDemoPublished':False,'ownerPlayConfirmed':False,
        'limits':[
            'Birthday execution is the end of the birthday half-month, after due Core and mandatory combat/recovery, not a new per-day scheduler.',
            'The five-year domain audit uses synthetic activities; it does not certify five years of Core story or balance.',
            'WORK includes natural rendered UI coverage. LEARN root decorators/consumption/frozen resume use an explicitly synthetic eligibility fixture.',
            'No real-pointer, mobile, arbitrary combat-branch, host save-failure injection or end-to-end final-year UI claim.'
        ]}
    (HERE/'integration_receipt.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    shutil.copy2(HERE/'integration_receipt.json',REVIEW/'integration_receipt.json')
    guide=f'''생일 이벤트 연결 검수본 — 2026-10-30

실행 파일
{build['output']}

구현한 동작
- 생일이 있는 반달의 일정을 마치면 축하. 그 반달의 코어/첫 전투/회복이 있으면 먼저 마친 뒤 진행한다. 별도 활동칸은 쓰지 않는다.
- 친구 우리야/드보라/디모데 고정 + 실제 만난 일반 NPC 친밀 상위 2명. NPC는 자기 생일 참석 횟수의 대사를 말한다.
- 피로 0, 참석자 친밀 +10(100 상한, 기존 초과값은 보존). 이미 소비한 기력을 즉시 충전하지 않는다.
- 바로 다음 반달에 참석 NPC별 일하기 1회/활성 배우기 1회씩 +25%. 금액은 실제 기본 임금, XP는 각 능력치 기본 XP에서 소수점을 버려 더한다.
- 축하 보상 직전 활성인 활동만 대상이다. 다음 반달에 새로 해금된 수업을 자동 추가하지 않는다.
- 대상 카드의 무지개 테두리와 알림 점, 실제 결과의 기본/생일 추가분 구분. 미리보기/편집에서는 보너스를 소모하지 않는다.
- 다음 반달이 끝나면 미사용 보너스 만료. 마지막 반달에는 다음 계획 보너스를 만들지 않고 축하/회복/친밀만 적용한다.

직접 볼 곳
1. 짧게 보려면 새 게임 생일을 3월 1일로 설정하고 첫 반달의 네 활동을 마친다.
2. 축하 대화, 인물/이름, 대화 자동/로그/다음 표시와 장면 호흡을 확인한다.
3. 다음 반달에 표시된 일하기를 두 번 넣어 첫 번째에만 생일 추가 소지금이 붙는지 확인한다.
4. 활성 배우기 대상이 있는 경우에도 첫 한 번만 추가 XP가 붙는지 확인한다.

기존 알파 이어하기
기존 알파와 같은 제품/저장 슬롯을 사용한다. Save23 이하의 저장은 Save24로 이행하며, 현재/과거 반달의 생일을 소급 지급하지 않고 다음 반달부터 대상으로 삼는다. 과거 NPC 생일 참석을 추정해서 추가하지 않는다.
구형 알파 실행 파일은 새 저장 형식을 읽지 못한다. 기존 저장 형식의 첫 새 저장 때 원래 바이트를 LegacySnapshots에 보존하는 기존 기능을 사용한다.

검증한 범위
원고 204검사, 생일/메모리 저장/달력/보너스 1,940검사, 보상 파이프라인 51검사 PASS.
실제 첫 24활동/C01/첫 전투 뒤 생일/다음 반달/대화 중과 보너스 지급 뒤 2회 재시작/WORK 카드와 결과 표시 PASS.
자연 플레이에서 아직 배우기가 해금되지 않아 배우기 실제 root 보상/소모/저장 경로는 별도의 합성 선행 조건 상태로 검사했다(65검사). 자연 수업 해금/수업 UI 검수 완료를 뜻하지 않는다.
Windows 빌드 오류 {build['errors']}, 경고 {build['warnings']}.
공개 데모/사이트는 갱신하지 않았다. 직접 플레이 검수는 아직이다.
'''
    (REVIEW/'검수_안내.txt').write_text(guide,encoding='utf-8')
    (HERE/'검수_안내.txt').write_text(guide,encoding='utf-8')
    print(json.dumps({'status':report['status'],'changedSources':len(changed),'screenshots':len(images),'build':build['output']},ensure_ascii=False))
if __name__=='__main__':main()
