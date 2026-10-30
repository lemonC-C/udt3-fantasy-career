from pathlib import Path
from datetime import datetime, timezone
import hashlib, json, shutil

ROOT = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE = Path('D:/GitHub/udt3-fantasy-career')
HERE = Path(__file__).resolve().parent
REVIEW = Path('D:/unity/project/UDT3/Review/birthday_result_art_20261031')
BASE_COMMIT = '44b7d8db6475736c70d473f08d25cd2d702d865e'
ART = 'Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ART_BIRTHDAY_CELEBRATION_v1.png'

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8', newline='\n')

def main():
    reports = {}
    for name in ['batch-audit.json', 'play-audit.json', 'windows-build.json']:
        data = json.loads((REVIEW / name).read_text(encoding='utf-8-sig'))
        assert data['status'] in ('PASS', 'Succeeded'), name
        reports[name] = data
    play, build = reports['play-audit.json'], reports['windows-build.json']
    assert play['friendPortraitMask'] == 7 and play['diskResumes'] == 3
    for field in ['entryFadeObserved', 'revealObserved', 'holdObserved', 'dimObserved', 'exitHoldObserved',
                  'resultRestartVerified', 'npcOnlyRowsVerified', 'newResultArtVerified']:
        assert play[field], field
    assert build['errors'] == 0 and build['warnings'] == 0 and Path(build['output']).is_file()
    changes = []
    candidates = [p for p in (ROOT / 'Assets/_UDT3/Scripts').rglob('*') if p.is_file()]
    candidates += [ROOT / 'Assets/_UDT3/Resources/EventPresentationMedia.asset', ROOT / ART, ROOT / (ART + '.meta')]
    for source in candidates:
        relative = source.relative_to(ROOT)
        before, tested = BASE / relative, CLONE / relative
        if before.exists() and sha(before) == sha(source):
            continue
        assert tested.is_file() and sha(tested) == sha(source), str(relative)
        changes.append({'path': relative.as_posix(), 'before': sha(before) if before.exists() else None, 'after': sha(source)})
    generation = json.loads((REVIEW / 'generation_receipt.json').read_text(encoding='utf-8-sig'))
    art_sha = sha(ROOT / ART)
    assert art_sha == 'bf74b0b62875d43a9cac8f94f8225d6dcc94f900aa2b9a3e96113e063d839cef'
    assert sha(REVIEW / 'ART_BIRTHDAY_CELEBRATION_v1.png') == art_sha
    assert sha(Path('D:/CodexData/generated_images/01a0b446-4b27-7e91-b0ea-5b10e3bba56a/exec-accbea12-b5c5-44ee-a76a-fe395c6dc062.png')) == art_sha
    lock_dir = Path('D:/unity/project/UDT3/Review/birthday_user_revision_v5_20261030')
    lock = json.loads((lock_dir / 'approval_lock.json').read_text(encoding='utf-8-sig'))
    for name, expected in lock['sourceFiles'].items():
        assert sha(lock_dir / name) == expected, name
    screenshots = []
    for key in ['dialogueScreenshot', 'rewardScreenshot', 'homeScreenshot', 'bonusMenuScreenshot', 'repeatMenuScreenshot']:
        path = Path(play[key])
        assert path.is_file()
        screenshots.append({'path': path.name, 'sha256': sha(path)})
    receipt = {
        'status': 'IMPLEMENTED_VERIFIED_OWNER_REVIEW_PENDING', 'createdUtc': datetime.now(timezone.utc).isoformat(),
        'baseCommit': BASE_COMMIT, 'sourceChanges': changes, 'reports': reports, 'screenshots': screenshots,
        'resultAffinityScope': 'General NPC attendees only; fixed friends hidden from result rows, actual rewards unchanged.',
        'generation': generation, 'artSha256': art_sha, 'separateBackgroundAndResultSprites': True,
        'approvedManuscriptUnchanged': True, 'saveVersion': 24, 'saveSchemaChanged': False,
        'ownerSaveAccess': False, 'ownerPlayApproved': False, 'publicDemoPublished': False,
        'limits': ['Native UI button callbacks were driven programmatically with explicit batch focus; physical mouse/touch and all-device review remain.',
                   'Actual play covers C01-overlap birthday; general-NPC zero-row handling was source-reviewed.',
                   'LEARN bonus checks retain the previous separately labelled synthetic eligibility fixture.']
    }
    for target in [HERE / 'integration_receipt.json', REVIEW / 'integration_receipt.json']:
        write(target, receipt)
    guide = '''생일 결과 전용 이미지·NPC 친밀도 표시 검수본

실행
''' + build['output'] + '''

확인할 부분
- 결과 친밀도에는 참석한 일반 NPC만 표시한다. 고정 친구3명의 실제 친밀도 보상은 유지하고 결과 행만 제외한다.
- 일반 NPC 참석자가 없으면 참석 NPC 친밀도 제목과 행을 모두 숨긴다.
- 선물을 끌어안고 선물상자에 둘러싸인 익명 인물 이미지는 생일 활동 결과에만 사용한다.
- 얼굴·머리카락·의상 없는 기존 익명 인물 원칙을 유지한다. 내장 이미지 생성으로 만든 투명 PNG 원본을 수정 없이 사용했다.
- 기존 생일 배경과 대사, 친구3명 이미지, 페이드 순서, 피로 회복, 다음 반달 NPC 보너스는 유지한다.
- 결과 계속하기는 게이지 재생 뒤 표시하고, 저장 후 결과를 복원해도 보상을 중복 지급하지 않는다.

빠른 확인: 새 게임 생일을3월1일로 설정하고 첫 반달을 완료한다.
실제 자동 실행: C01·필수 전투·생일 대화·친구3명 이미지·결과 신규Sprite/NPC 행·저장 재시작3회·다음 반달 보너스 PASS.
Windows 빌드 오류0·경고0. Save24 유지, 승인 원고8파일 변경 없음. 사용자 저장 접근 없음.
직접 플레이 검수는 대기다. 공개 웹 데모는 이번에 배포하지 않았다.
'''
    for target in [HERE / '검수_안내.txt', REVIEW / '검수_안내.txt']:
        target.write_text(guide, encoding='utf-8', newline='\n')
    for name in ['BirthdayResultArtBatchAudit.cs', 'BirthdayResultArtPlayAudit.cs', 'BirthdayResultArtBuild.cs']:
        target = HERE / 'Executed' / name
        target.parent.mkdir(exist_ok=True)
        shutil.copy2(CLONE / 'Assets/_UDT3/Scripts/Editor' / name, target)
    print(json.dumps({'status': receipt['status'], 'sourceFiles': len(changes), 'build': build['output']}, ensure_ascii=False))

if __name__ == '__main__':
    main()
