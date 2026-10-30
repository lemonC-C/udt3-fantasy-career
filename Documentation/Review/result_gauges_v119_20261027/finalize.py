from pathlib import Path
import hashlib, json

out=Path(__file__).resolve().parent
root=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
report=json.loads((out/'build_report.json').read_text(encoding='utf-8-sig'))
assert report['status']=='Succeeded' and report['errors']==0,report
assert (out/'friend_result_audit.txt').read_text(encoding='utf-8-sig').startswith('PASS')
for row in json.loads((out/'source_hash.json').read_text(encoding='utf-8')):
    content=(root/row['file']).read_bytes()
    assert hashlib.sha256(content).hexdigest()==row['sha256'],row['file']
    assert (clone/row['file']).read_bytes()==content,row['file']
docs=root/'Tools/ActivityIllustrationResults_20261026'
registry=json.loads((docs/'asset_registry.json').read_text(encoding='utf-8'))
registry.update(date='2026-10-27',latestImplementation='result_gauges_v119_20261027',
    resultPresentation=dict(friendRest='XP와 함께 실제 피로 감소를 숫자·게이지로 표시',
        activityAffinity='방문·일하기·배우기 등 계획 활동 친밀도는 결과의 별도 게이지로 표시',
        eventAffinity='이벤트 대화의 비정기 친밀도 팝업 유지',
        visitTransition='배경 유지, 결과 콘텐츠만 페이드인, 다음/계속하기로 직접 진행'))
(docs/'asset_registry.json').write_text(json.dumps(registry,ensure_ascii=False,indent=2),encoding='utf-8')
note='''활동 결과 게이지·방문 전환 기록 — 2026-10-27 (v119)

사용자 결정과 반영
- 친구와 쉬기: XP 결과와 함께 피로가 실제 감소하는 숫자·게이지를 표시한다. 피로0의 하한과 실제 감소량을 따른다.
- 방문·일하기·배우기 등 계획 활동의 친밀도: 기존 알림 팝업을 대신하여 결과창의 별도 친밀도 게이지에 기존값→현재값을 표시한다.
- 이벤트 대화 등 비정기 친밀도: 기존 분홍 한줄 팝업을 유지한다. 활동 보상과 이벤트 보상을 구별한다.
- 친밀도 분류는 실제 receipt.InteractionIndex>=0(계획 활동) / <0(이벤트)를 기준으로 한다.
- 표시 확인은 receipt의 피드백 확인 상태만 저장하며 친밀도·XP·자원을 다시 지급하지 않는다.
- 방문 대화·책 구입 종료 후 그 장소의 배경을 유지하며 결과창 콘텐츠만 페이드인한다.
- 방문 결과는 자동으로 다음 활동에 넘어가지 않고 하단 다음/계속하기로 진행한다.
- 완료한 방문의 결과 준비 태그(TAG_UI_VISIT_RESULT_READY_<반달>_<슬롯>)를 저장하여 다시 불러와도 대화나 구매창을 반복하지 않는다.
- 책 구입 선택 버튼은 기본 흰 배경·어두운 글씨, 호버/누름 시 파랑#1098F7·흰 글씨로 표시한다.

이전 확정 설정 유지
친구는 우리야/드보라/디모데 세 카드 중 직접 선택한다.
우리야=리더십8+체력4 / 마을 광장 / 산책.
드보라=리더십8+공감4 / 오두막 / 소풍.
디모데=리더십8+예측4 / 여관 / 차와 대화.
공통 기력8, 비용5G, 피로-20. 구형ACT_REST_FRIEND 저장의 XP5와 기존42개 활동의 교육과정/프로필 해시는 유지한다.
방문 그림은ART_VISIT_CONVERSATION. 모든 그림37장 원본은 변경하지 않았다.
에셋별 직접 연결 상태는 같은 폴더 asset_registry.json에 기록한다.

남은 그림 연결
탐방 결과 ART_EXPLORE_GENERIC, 의뢰 인계·완료 요약 ART_QUEST_GENERIC, 공동작업 결과 ART_COOPERATION_GENERIC.
탐방 데모 비활성화 및 의뢰 인계의 활동 슬롯 미사용 규칙은 유지한다.
친구 보드게임 및 보관 중인 기존 방문 인사 그림은 추후 사용처를 정한다.

구현과 검증
Runtime/ActivityResultGaugePresentation.cs: 실제 영수증에 대한 읽기 전용 숫자 보간. 이후 다른 결과로 수치가 달라졌으면 최신값을 유지한다.
Debug/HalfMonthPlanPlayTest.ResultGauges.cs: 활동 친밀도 영수증/피로 게이지/이벤트 팝업 분리/표시 확인.
Debug/HalfMonthPlanPlayTest.ActivityDays.cs 및 RecoveryResults.cs: 결과 레이아웃과 별도 게이지.
Debug/HalfMonthPlanPlayTest.Transitions.cs 및 관련 방문 partial: 같은 배경 위의 결과 콘텐츠 전환.
Debug/HalfMonthPlanPlayTest.VisitPurchase.cs: 책 구입 버튼 상태별 색상.
검증/빌드: D:/unity/project/UDT3/Review/result_gauges_v119_20261027/
그림 원본/프롬프트: D:/unity/project/UDT3/Review/extra_activity_art_v116_20261026/all_asset_manifest.json
'''
(docs/'README.txt').write_text(note,encoding='utf-8')
(out.parent/'ACTIVITY_ILLUSTRATION_HANDOFF.txt').write_text(note+'\n프로젝트 기록: '+str(docs/'README.txt')+'\n',encoding='utf-8')
(out/'review_notes.txt').write_text(note+'\n'+(out/'friend_result_audit.txt').read_text(encoding='utf-8-sig'),encoding='utf-8')
failure=out/'friend_result_failure.txt'
if failure.exists():failure.rename(out/'audit_failure_before_final_pass.txt')
for name in ('ResultGaugesV119Audit.cs','WindowsV119Build.cs'):
    for suffix in ('','.meta'):
        helper=clone/('Assets/_UDT3/Scripts/Editor/'+name+suffix)
        if helper.exists():helper.unlink()
(out/'completion_verification.txt').write_text(
    'PASS |12 scoped production files match verified clone.\n'
    'PASS | Fatigue/affinity gauges, event-only toasts and no regrant after feedback acknowledgement.\n'
    'PASS | Visit background identity/no black exit, result cursor JSON restore and text/layout measurements.\n'
    'PASS | Original activity/reward/resource definitions and37 art originals unchanged.\n'
    'PASS | Build succeeded; result registry updated; temporary clone helpers removed.\n'
    'LIMIT | In-memory API/asset fixtures and text measurements. Book hover colors inspected in source; no native rendered playthrough.\n',encoding='utf-8')
print('Verified source parity and build. Updated result presentation records and removed temporary clone helpers.')
