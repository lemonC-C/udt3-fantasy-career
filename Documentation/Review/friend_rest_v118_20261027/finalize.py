from pathlib import Path
import hashlib, json

out=Path(__file__).resolve().parent
root=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
report=json.loads((out/'build_report.json').read_text(encoding='utf-8-sig'))
assert report['status']=='Succeeded' and report['errors']==0,report
assert (out/'friend_rest_audit.txt').read_text(encoding='utf-8-sig').startswith('PASS')
for row in json.loads((out/'source_hash.json').read_text(encoding='utf-8')):
    content=(root/row['file']).read_bytes()
    assert hashlib.sha256(content).hexdigest()==row['sha256'],row['file']
    assert (clone/row['file']).read_bytes()==content,row['file']

docs=root/'Tools/ActivityIllustrationResults_20261026'
registry=json.loads((docs/'asset_registry.json').read_text(encoding='utf-8'))
bindings={
    'ART_REST_FRIEND_WALK':('ACT_REST_FRIEND_URIYA','FRIEND_URIYA','우리야와 산책','STAT_STAMINA','체력','광장분수'),
    'ART_REST_FRIEND_PICNIC':('ACT_REST_FRIEND_DEBORAH','FRIEND_DEBORAH','드보라와 소풍','STAT_EMPATHY','공감','오두막'),
    'ART_REST_FRIEND_TEA':('ACT_REST_FRIEND_TIMOTHY','FRIEND_TIMOTHY','디모데와 차와 대화','STAT_INTUITION','예측','여관'),
}
for row in registry['entries']:
    if row['assetKey'] in bindings:
        activity,friend,title,secondary,label,background=bindings[row['assetKey']]
        row.update(status='connected_direct_friend_choice_result',resultTarget=title,activityId=activity,friendId=friend,
                   xp=[dict(statId='STAT_LEADERSHIP',label='리더십',xp=8),dict(statId=secondary,label=label,xp=4)],background=background)
registry.update(date='2026-10-27',latestImplementation='friend_rest_v118_20261027',
    friendSelection='활동계획에서 우리야·드보라·디모데 카드 중 직접 선택한다.',
    legacyFriendCompatibility='v117 ACT_REST_FRIEND는 선택 목록에서 제외하고 기존 저장의 시드 배정과 XP5 계약만 유지한다.')
(docs/'asset_registry.json').write_text(json.dumps(registry,ensure_ascii=False,indent=2),encoding='utf-8')
note='''활동 일러스트 결과 화면 연결 기록 — 2026-10-27 (v118)

사용자 결정
각 콘텐츠의 결과 화면에 제작한 활동 그림을 연결한다.
얼굴·머리카락·의상 없는 익명 인물 스타일을 유지한다.
친구와 쉬기는 활동계획에서 우리야·드보라·디모데의 세 카드 중 직접 선택한다.
친구와 쉬기 종류 카드의 숫자 표시는 없앤다. 새 콘텐츠의 빨간 알림 처리는 유지한다.

친구별 확정 연결
우리야: ACT_REST_FRIEND_URIYA / 리더십 XP8 + 체력 XP4 / 마을 광장(광장분수) 계절 배경 / 산책 그림.
드보라: ACT_REST_FRIEND_DEBORAH / 리더십 XP8 + 공감 XP4 / 오두막 계절 배경 / 소풍 그림.
디모데: ACT_REST_FRIEND_TIMOTHY / 리더십 XP8 + 예측 XP4 / 여관 계절 배경 / 차와 대화 그림.
결과의 제목·수행/완료 설명·그림·배경은 선택한 친구에 고정된다. 새 선택에는 시드 배정을 사용하지 않는다.
공통 비용은 기존 기력8 / 5G / 피로-20을 유지한다. 리더십 외 추가 능력치까지 결과 화면에 표시한다.

저장 호환
v117 ACT_REST_FRIEND는 새 선택 목록에서 숨기고 새 배치를 거부한다.
구형 친구 항목을 포함한 이전 일정의 복사도 막아 새 계획에서 구형 선택이 다시 생성되지 않게 한다.
기존에 저장된 구형 활동은 원래 시드 배정과 XP5로 재개할 수 있도록 카드/자원/XP 정의를 보존한다.
기존42개 활동 교육과정 payload·성장 프로필 해시는 변경하지 않는다.
온보딩·기억카드·활동계획 가이드 잠금과 탐방 데모 비활성화는 유지한다.

다른 연결 현황
방문 결과: 신규 ART_VISIT_CONVERSATION 사용. 기존 방문 대화·상점 진행은 그대로이며 결과 패널은 친밀도 안내 시 표시된다.
개인수련·일하기·배우기·혼자 쉬기 결과는 기존 활동 일러스트를 사용한다.
전체37장: 개인수련7, 일하기8, 배우기12, 혼자 쉬기1, 방문2, 친구와 쉬기4, 탐방1, 의뢰1, 공동작업1.
자세한 에셋별 연결 상태는 같은 폴더 asset_registry.json을 기준으로 확인한다.

남은 그림 연결
1. 탐방 결과 ART_EXPLORE_GENERIC. 데모 비활성화 해제와 별개 작업이다.
2. 의뢰 인계·완료 요약 ART_QUEST_GENERIC. 인계는 활동 슬롯을 쓰지 않는다.
3. 공동작업 결과 ART_COOPERATION_GENERIC. 의뢰 인계와 공동작업 연출을 구별한다.
4. 친구 보드게임 그림 및 보관 중인 기존 방문 인사 그림의 사용처를 추후 정한다.

구현 위치
Assets/_UDT3/Data/System/ActivityPlanCatalog.asset — 직접 선택하는 세 친구 카드 및 구형 저장용 카드
Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs — 직접 친구 선택과 구형 저장의 시드 배정
Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs — 친구별8+4 XP 및 구형XP5 정의
Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs — 방문/친구별 그림 연결
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs — 친구 결과 표시
Assets/_UDT3/Resources/ActivityPresentationMedia.asset — 마을 광장·오두막·여관 계절 배경
Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Notifications.cs — 친구 메뉴 숫자 표시 제외
그림 원본·프롬프트: D:/unity/project/UDT3/Review/extra_activity_art_v116_20261026/all_asset_manifest.json
검증·빌드 기록: D:/unity/project/UDT3/Review/friend_rest_v118_20261027/
'''
(docs/'README.txt').write_text(note,encoding='utf-8')
(out.parent/'ACTIVITY_ILLUSTRATION_HANDOFF.txt').write_text(note+'\n프로젝트 기록: '+str(docs/'README.txt')+'\n',encoding='utf-8')
(out/'review_notes.txt').write_text(note+'\n'+(out/'friend_rest_audit.txt').read_text(encoding='utf-8-sig'),encoding='utf-8')
failure=out/'friend_rest_failure.txt'
if failure.exists():failure.rename(out/'audit_fixture_failure_before_final_pass.txt')
for name in ('FriendRestV118Audit.cs','WindowsV118Build.cs'):
    for suffix in ('','.meta'):
        helper=clone/('Assets/_UDT3/Scripts/Editor/'+name+suffix)
        if helper.exists():helper.unlink()
(out/'completion_verification.txt').write_text(
    'PASS |9 scoped production files match verified clone.\n'
    'PASS | Three selectable friends; leadership8+secondary4 and four-season backgrounds verified.\n'
    'PASS | Original37 images,42-entry curriculum and oldfriendXP5 contracts retained.\n'
    'PASS | New/legacy JSON resume and no replay; menu badge source branch reviewed; text/layout checks pass.\n'
    'PASS | Release build succeeded; durable registry updated; temporary clone helpers removed.\n'
    'LIMIT | In-memory API/asset fixtures and text measurements; no native rendered playthrough.\n',encoding='utf-8')
print('Verified source parity and build. Updated direct-friend registry and removed temporary clone helpers.')
