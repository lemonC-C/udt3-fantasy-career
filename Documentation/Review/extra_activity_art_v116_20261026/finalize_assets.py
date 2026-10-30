from pathlib import Path
import hashlib, json, shutil

root = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out = Path(__file__).resolve().parent
assert (out / 'art_audit.txt').read_text(encoding='utf-8-sig').startswith('PASS'), 'Unity import audit must pass first'
files = json.loads((out / 'source_files.json').read_text(encoding='utf-8'))
for relative in files:
    if relative.endswith('.meta'):
        shutil.copy2(clone / relative, root / relative)
    assert (clone / relative).read_bytes() == (root / relative).read_bytes(), relative
hashes = [dict(file=relative, sha256=hashlib.sha256((root / relative).read_bytes()).hexdigest()) for relative in files]
(out / 'source_hash.json').write_text(json.dumps(hashes, indent=2), encoding='utf-8')

prior_counts = []
for name in ('anonymous_activity_art_v114_20261026', 'extra_activity_art_v115_20261026'):
    records = json.loads((out.parent / name / 'source_hash.json').read_text(encoding='utf-8-sig'))
    for record in records:
        assert hashlib.sha256((root / record['file']).read_bytes()).hexdigest() == record['sha256'], record['file']
    prior_counts.append(len(records))

rows = json.loads((out / 'all_asset_manifest.json').read_text(encoding='utf-8'))['entries']
registry = []
for row in rows:
    key = row['activityId']
    if key.startswith('ART_'):
        status = 'prepared_pending_result_screen_binding'
    else:
        status = 'connected_existing_activity_renderer'
    if key.startswith('ART_REST_FRIEND_'):
        target = '친구와 쉬기 결과 화면'
    elif key.startswith('ART_VISIT_'):
        target = '방문 결과 화면의 추가 장면'
    elif key == 'ART_EXPLORE_GENERIC':
        target = '탐방 결과 화면'
    elif key == 'ART_QUEST_GENERIC':
        target = '의뢰 인계·완료 결과 화면'
    elif key == 'ART_COOPERATION_GENERIC':
        target = '공동작업 결과 화면'
    elif key == 'ACT_VISIT_GENERIC':
        target = '방문 친밀도 안내 시 결과 화면'
    elif key == 'ACT_REST_HOME':
        target = '혼자 쉬기 결과 화면'
    else:
        target = '개인수련·일하기·배우기 수행 및 결과 화면'
    registry.append(dict(assetKey=key, title=row['title'], assetPath=row['assetPath'],
                         reviewPath=row['stagePath'], resultTarget=target, status=status))

docs = root / 'Tools/ActivityIllustrationResults_20261026'
docs.mkdir(parents=True, exist_ok=True)
(docs / 'asset_registry.json').write_text(json.dumps(dict(
    userDecision='각 콘텐츠의 결과 화면에 해당 콘텐츠의 활동 일러스트를 연결한다.',
    date='2026-10-26', count=len(registry),
    style='얼굴·머리카락·의상 없는 익명 인물, 큰 둥근 머리와 짧은 팔다리, 16:9 투명 이미지',
    entries=registry), ensure_ascii=False, indent=2), encoding='utf-8')

note = '''활동 일러스트 결과 화면 연결 기록 — 2026-10-26

사용자 결정
제작한 활동 그림은 각 콘텐츠의 결과 화면에 연결할 에셋이다. 후속 결과 화면 정리 작업에서 반드시 반영한다.
플레이어가 특정 외형으로 고정되지 않도록 얼굴·머리카락·의상 없는 익명 인물 스타일을 유지한다.

현재 보유: 총 37장
개인수련 7장, 일하기 8장, 배우기 12장, 혼자 쉬기 1장, 방문 2장,
친구와 쉬기 4장, 탐방 1장, 의뢰 1장, 공동작업 1장.

연결 현황
- 기존 v114의 29장은 기존 활동 렌더러에 연결되어 있다. 방문 카드는 ACT_VISIT_GENERIC으로 공통 매핑한다.
- 방문의 기존 그림은 친밀도 알림으로 멈춘 결과 화면에서 보이며, 일반 방문은 대화·상점 흐름 후 자동 진행한다.
- v115의 추가 6장과 v116의 추가 2장은 프로젝트 Resources에 등록한 준비 에셋이다. 각 결과 화면에 자동으로 표시되도록 하는 연결 작업은 아직 남아 있다.
- 자세한 에셋별 연결 대상과 상태는 같은 폴더 asset_registry.json에 기록했다.

다음 연결 작업
1. 방문 추가 그림 ART_VISIT_CONVERSATION을 방문 결과 연출에 연결한다. 기존 ACT_VISIT_GENERIC 문앞 인사 그림도 유지한다.
2. 친구와 쉬기에는 차·산책·보드게임·소풍 4장 중 해당 상황에 맞는 그림을 연결한다.
3. 탐방 결과에는 ART_EXPLORE_GENERIC을 연결한다. 현재 탐방 활동 ID와 ART_ 에셋 키가 달라 자동 매핑되지 않는다.
4. 의뢰 인계·완료 결과에는 ART_QUEST_GENERIC을 연결한다. 인계는 활동 슬롯을 쓰지 않는 기존 규칙을 유지한다.
5. 공동작업 결과에는 ART_COOPERATION_GENERIC을 연결한다. 의뢰 물품 인계와 공동작업 연출을 구별한다.
6. 결과 화면의 16:9 이미지 영역에 맞추고, 실제 화면에서 글·보상·진행 버튼과의 배치를 검수한다.

이번 작업 범위
방문 대화 1장과 친구 소풍 1장만 추가 제작·등록했다. 콘텐츠 활성화, 활동·보상·기력·피로·진행 규칙은 변경하지 않았다.
데모 탐방 비활성화와 친구와 쉬기 등 기존 잠금 상태는 후속 결과 화면 연결과 별개로 유지한다.
그림은 정적인 한 장면이며 활동 일차·XP 진행 연출과 구분한다.

에셋 및 구현 위치
Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/
Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RecoveryResults.cs
Review: D:/unity/project/UDT3/Review/extra_activity_art_v116_20261026/all_gallery.html
정확한 제작 프롬프트·원본 경로: 위 Review 폴더의 asset_manifest.json / all_asset_manifest.json
'''
(docs / 'README.txt').write_text(note, encoding='utf-8')
(out.parent / 'ACTIVITY_ILLUSTRATION_HANDOFF.txt').write_text(note + '\n프로젝트 기록: ' + str(docs / 'README.txt') + '\n', encoding='utf-8')
for suffix in ('', '.meta'):
    helper = clone / ('Assets/_UDT3/Scripts/Editor/ExtraActivityArtV116Audit.cs' + suffix)
    if helper.exists():
        helper.unlink()

report = f'''PASS | Two new transparent 16:9 anonymous illustrations imported; total gallery:37.
PASS | {len(files)} new PNG/meta files match verified clone.
PASS | Previous scoped source/artwork hashes unchanged: {prior_counts}.
PASS | Persistent result-screen decision and 37-asset mapping saved under Tools/ActivityIllustrationResults_20261026.
PASS | Temporary clone audit removed. This is an art-only addition; result-screen binding remains a recorded follow-up.
'''
(out / 'completion_verification.txt').write_text(report, encoding='utf-8')
print(report)
