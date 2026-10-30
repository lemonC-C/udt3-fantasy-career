from pathlib import Path
import hashlib, json

out = Path(__file__).resolve().parent
root = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
report = json.loads((out / 'build_report.json').read_text(encoding='utf-8-sig'))
assert report['status'] == 'Succeeded' and report['errors'] == 0, report
assert (out / 'friend_rest_audit.txt').read_text(encoding='utf-8-sig').startswith('PASS')
failure = out / 'friend_rest_failure.txt'
if failure.exists():
    failure.rename(out / 'audit_fixture_failure_before_completed_guides.txt')
for row in json.loads((out / 'source_hash.json').read_text(encoding='utf-8')):
    content = (root / row['file']).read_bytes()
    assert hashlib.sha256(content).hexdigest() == row['sha256'], row['file']
    assert (clone / row['file']).read_bytes() == content, row['file']

docs = root / 'Tools/ActivityIllustrationResults_20261026'
registry = json.loads((docs / 'asset_registry.json').read_text(encoding='utf-8'))
bindings = dict(ART_REST_FRIEND_WALK=('FRIEND_URIYA', '우리야와 산책'),
                ART_REST_FRIEND_TEA=('FRIEND_TIMOTHY', '디모데와 차와 대화'),
                ART_REST_FRIEND_PICNIC=('FRIEND_DEBORAH', '드보라와 소풍'))
for row in registry['entries']:
    key = row['assetKey']
    if key in bindings:
        friend, label = bindings[key]
        row.update(status='connected_seeded_friend_rest_result', resultTarget=label,
                   activityId='ACT_REST_FRIEND', friendId=friend)
    elif key == 'ART_VISIT_CONVERSATION':
        row.update(status='connected_visit_result', resultTarget='방문 친밀도 안내 결과 화면', activityId='ACT_VISIT_*')
    elif key == 'ACT_VISIT_GENERIC':
        row.update(status='retained_alternate_not_currently_selected', resultTarget='기존 방문 그림 보관')
registry.update(date='2026-10-27', latestImplementation='friend_rest_v117_20261027',
                friendSelection='원본 RunSeed + 반달 인덱스 + 슬롯 인덱스의 FNV1a 배정; 직접 친구 선택 UI 없음')
(docs / 'asset_registry.json').write_text(json.dumps(registry, ensure_ascii=False, indent=2), encoding='utf-8')
note = '''활동 일러스트 결과 화면 연결 기록 — 2026-10-27 (v117)

사용자 결정
제작한 활동 그림은 각 콘텐츠의 결과 화면에 연결한다.
플레이어의 특정 외형을 정하지 않는 얼굴·머리카락·의상 없는 익명 인물 스타일을 유지한다.

이번 연결 완료
- 방문: 모든 ACT_VISIT_* 결과 그림을 신규 ART_VISIT_CONVERSATION으로 연결했다.
  방문의 기존 대화·상점·친밀도 안내 진행은 유지한다. 결과 패널은 친밀도 안내로 멈춘 경우에 보인다.
- 친구와 쉬기: 단일 ACT_REST_FRIEND 활동을 추가하여 자유 활동계획에서 활성화했다.
  원본 설계대로 RunSeed·반달·슬롯으로 만날 친구를 배정한다. 친구를 직접 선택하는 메뉴는 추가하지 않았다.
  우리야 = 산책(ART_REST_FRIEND_WALK)
  디모데 = 차와 대화(ART_REST_FRIEND_TEA)
  드보라 = 소풍(ART_REST_FRIEND_PICNIC)
  결과의 그림·제목·수행/완료 설명·계절 배경이 배정된 친구에 맞게 함께 바뀐다.
  수행 일차·리더십 XP·피로 감소·비용 및 다음/계속하기를 기존 활동 결과 레이아웃에 표시한다.
- 비용은 기존 설정인 기력 8 / 5G / 피로 -20을 사용한다. 리더십 XP 5를 지급한다.
- 친구 전용 친밀도나 기억 태그 보상은 추가하지 않았다.
- 온보딩과 활동계획 가이드의 순서 잠금, 탐방의 데모 비활성화는 유지한다.

전체 그림 37장
개인수련7, 일하기8, 배우기12, 혼자 쉬기1, 방문2, 친구와 쉬기4, 탐방1, 의뢰1, 공동작업1.
기존 방문 인사 그림은 보관한다. 친구 보드게임 그림은 현재 배정에 사용하지 않는다.
에셋별 실제 연결 상태는 같은 폴더 asset_registry.json을 기준으로 확인한다.

후속 작업
1. 탐방 결과에 ART_EXPLORE_GENERIC 연결. 데모 비활성화 해제와는 별개 작업이다.
2. 의뢰 인계·완료 요약에 ART_QUEST_GENERIC 연결. 인계는 활동 슬롯을 사용하지 않는다.
3. 공동작업 결과에 ART_COOPERATION_GENERIC 연결. 의뢰 인계와 공동작업을 구별한다.
4. 친구 보드게임 및 기존 방문 인사 그림의 사용처를 추후 정한다.

구현 위치
Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs — 원본과 일치하는 결정적 친구 배정/장면 정보
Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs — 새 친구 활동의 명시적 XP 확장; 기존42개/프로필 해시 유지
Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs — 신규 방문 그림 및 친구별 그림 연결
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs — 친구와 쉬기 수행/결과 표시
Assets/_UDT3/Resources/ActivityPresentationMedia.asset — 친구별 기존 장소의 계절 배경
그림 원본/프롬프트: D:/unity/project/UDT3/Review/extra_activity_art_v116_20261026/all_asset_manifest.json
검증/빌드 기록: D:/unity/project/UDT3/Review/friend_rest_v117_20261027/
'''
(docs / 'README.txt').write_text(note, encoding='utf-8')
(out.parent / 'ACTIVITY_ILLUSTRATION_HANDOFF.txt').write_text(note + '\n프로젝트 기록: ' + str(docs / 'README.txt') + '\n', encoding='utf-8')
(out / 'review_notes.txt').write_text(note + '\n' + (out / 'friend_rest_audit.txt').read_text(encoding='utf-8-sig'), encoding='utf-8')
for name in ('FriendRestV117Audit.cs', 'WindowsV117Build.cs'):
    for suffix in ('', '.meta'):
        helper = clone / ('Assets/_UDT3/Scripts/Editor/' + name + suffix)
        if helper.exists():
            helper.unlink()
(out / 'completion_verification.txt').write_text(
    'PASS | Scoped10 production files match verified clone.\n'
    'PASS |37 original images unchanged; profile/curriculum payload preserved.\n'
    'PASS | Integration/save-restore and text/layout audits pass; release build succeeded.\n'
    'PASS | Result-screen registry updated; temporary clone audit/build helpers removed.\n'
    'LIMIT | No physical mouse/native rendered playthrough performed. User game and saves were not changed.\n', encoding='utf-8')
print('Verified source parity, updated durable result-screen registry, removed temporary clone helpers.')
