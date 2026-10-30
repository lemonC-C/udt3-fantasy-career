from pathlib import Path
import json,hashlib
OUT=Path('N:/개인/0게임개발/UDT3/output/multi_quest_implementation_v18_20261021')
V=OUT/'validation'
rows=[]
for p in sorted((V/'native_ui').glob('*/*1280.json')):
    data=json.loads(p.read_text(encoding='utf-8-sig'));s=data['status'];historical=p.stem.startswith(('101_','102_'))
    image=p.parent/('historical_failed' if historical else 'screenshots')/(p.stem+'.png')
    assert image.exists()
    rows.append(dict(file=str(image),receipt=str(p),sha256=hashlib.sha256(image.read_bytes()).hexdigest(),width=1280,height=720,scope='Historical pre-repair failure' if historical else 'Final rendered pointer UI check',finalPass=not historical,screen=s['hostScreen'],unityErrors=s['errors'],activityCardTextFits=s['activityCardTextFits'],visibleFonts=sorted({x.get('fontName','') for x in s.get('texts',[]) if x.get('visible') and x.get('alpha',0)>.9})))
record=dict(status='PASS_WITH_EXPLICIT_SCOPE',finalScreens=sum(r['finalPass'] for r in rows),historicalFailureScreens=sum(not r['finalPass'] for r in rows),screens=rows,viewedBy='Audit agent; root additionally inspected list/detail/slotpicker/calendar',scope='Actual GPU-rendered 1280x720 native Unity and EventSystem pointer input in explicit pre-Play Current fixtures; not a natural campaign run',limits=['No wider resolution claim','No new onboarding or complete natural upbringing run','E2 native screenshot shows region entry at zero moved tiles; actual 325-move owner progression was independently tested in API audit','Existing pasture background reused for all regional exploration; no region-specific new artwork','Not a proof that all textGeometryFits flags pass; only visual clipping/overlap and activityCardTextFits within captured scope','Content font is AtoZ; existing scene HUD Paperlogy override was preserved','No new four NPC dialogue manuscripts; factual system narration only','The two pre-repair failure PNGs are excluded from final screen count'])
(V/'native_ui_review.json').write_text(json.dumps(record,ensure_ascii=False,indent=2),encoding='utf-8')
report='''# v18 실제 Unity 검증 보고

검증 결과는 **정해진 범위에서 통과**입니다. 등록 의뢰 5건, 공유 재료 원장, 단계별 신뢰·수업 접근, Save23 이관을 실제 Unity 코드로 확인했습니다. 원고 4건의 완성이나 자연 육성 전체를 검증한 결과는 아닙니다.

## 기능·저장 검증

- 최종 감사: `multi-trust-quest-audit.json` — 외부 21그룹, 실패 0. **신규 20그룹 + 기존 34그룹 집계 1그룹**입니다.
- `ownAssertions=4914`는 신규 20그룹의 4913개 단언과 기존 감사 결과를 확인한 1개 단언입니다. 기존 34그룹의 `previousAssertions=3262`는 4914에 포함되지 않습니다.
- 기존 전투 어댑터 4시나리오·11833단언은 기존 34그룹 안의 한 묶음입니다. 별도의 신규 4개나 11833개를 다시 더하지 않습니다.
- 등록된 가이오 1·2단계, 후람 1단계, 이드로 1·2단계의 조건·물품·별·완료 친밀 +2를 확인했습니다. 실제 선행 완료 후 60 도달 조건을 확인했고, 존재하지 않는 상위 수업 활동을 열지 않습니다.
- 송진 6개를 후람 2개→이드로 4개, 이드로 4개→후람 2개 순서로 각각 소모하여 재고·소비 원장·revision·완료 수신자가 일치하는지 확인했습니다. 부족 재고, stale revision, 잘못된 수신자·맥락, 중복 인계, 저장 실패 후 재시도도 확인했습니다.
- 3 NPC 의뢰 동시 도착, 별도 읽음·추적·ACK를 확인했습니다. 등록 범위에서는 같은 NPC의 두 단계를 동시에 활성화할 수 없으므로, 합법적인 네 번째 활성 의뢰로 추적 용량 초과를 실행했다고 주장하지 않습니다.
- 프로필 ID/hash, 기존 42개 보상표를 유지합니다. 진짜 Save20/21/22 원형 6개를 별도로 보존하고 Save23/schema2 명시 이관을 확인했습니다. Save22의 과거 20XP 확정·Current 40XP 확정·가이오 완료·활성 W1 전투를 검사했습니다. 원형 파일 바이트와 백업이 보존되고, 과거 확정 보상·카드 강화·행동·RNG가 새 규칙으로 재추첨되지 않습니다.
- 이전 버전 번호만 낮춘 새 JSON은 정상 이관 fixture가 아닙니다. 구 원문에 새 schema/hash/계획·지역 필드를 주입한 자료는 거절되는지 별도로 확인했습니다.
- 실제 W1/S1/S2/E2 결정론 이동을 검사했습니다. 9능력 10·96시간·반달0·슬롯0이라는 명시 조건에서 W1 seed3 18묶음, S1 seed3 18묶음, S2 seed4 8묶음, E2 seed3 6개를 확인했고, S2 80·E2 70타일 진입 전 재료는 0입니다.
- E2는 실제 생활 host 소유 경로에서 325회 이동, 재료 원장 3회·송진 6개, 24XP 1회 정산까지 확인했습니다. 전체 첫해 생활표나 자연 성장 도달의 증거는 아닙니다.

최종 기능 감사는 owned PID61004, 종료 코드 0입니다. 상세 로그는 `logs/v18-multi-trust-02.log`, 실행 영수증은 `../testing/execution_02_exit.json`입니다.

## 실제 화면 검수

1280×720에서 **최종 통과 9장**, 수정 전 실패 증거 2장을 따로 보관했습니다. 실제 EventSystem의 raycast와 pointer down/up/click을 사용했습니다. Play 이후 친밀도·재고·완료 상태를 주입하지 않았으며, 두 fixture의 초기 조건은 `native_ui/*/fixture_receipt.json`에 기록했습니다.

| 최종 화면 | 확인 내용 |
|---|---|
| 103_shared_inventory6 | 등록 재료 이름·단위, 송진 덩이 6개 |
| 104_shared_quest_list_fixed | 3 NPC·5행 제목/상태/재료/새 항목 점 |
| 105_huram_detail_fixed | 후람 상세·송진 6/2·공유 재고 설명 |
| 106_huram_slotpicker | 4개 활동 슬롯과 공통 하단 버튼 |
| 107_e2_planned_calendar | 실제 포인터 편성 후 첫 활동 동쪽 숲길 탐방 |
| 108_e2_exploration | 동쪽 숲길·목표 지역 이동 중·공통 하단 버튼 |
| 201_completed_quest_list | 가이오 2단계·후람 1단계 완료 표시 |
| 202_gaius_star2_detail | 인계 완료·신뢰 ★2, 허위 상위 수업 안내 없음 |
| 203_huram_basic_lesson | 후람·가이오·디도 3개 기본수업, 28/6/6 XP·60G 한 줄 |

해당 캡처에서 글자 잘림·패널 이탈·하단 버튼 겹침이 보이지 않았습니다. 수업 카드의 `activityCardTextFits=true`입니다. 전체 텍스트 geometry 진단이 전부 통과했다는 뜻은 아니며, Canvas 배율이 다른 좌표의 preferredWidth와 화면 폭을 직접 비교하지 않았습니다. 본문 AtoZ와 기존 HUD의 Paperlogy 장면 보정을 그대로 보존했습니다.

첫 화면에서 실제로 발견한 문제는 의뢰 행 글자가 버튼 뒤에 가려지는 현상과 중첩 패널의 좌표 밀림입니다. root가 `.MultiQuests.cs`의 두 외부 패널만 수정했습니다. 수정 전 101/102는 `native_ui/shared/historical_failed/`에 남기고 통과 집계에서 제외했습니다. 마지막 system 나레이션의 한국어 조사 수정도 동기화한 뒤 실제 재컴파일·완료 화면·수업 화면을 확인했습니다. 이 마지막 두 변경은 표시만 변경하여 전체 기능 감사를 불필요하게 반복하지 않았습니다.

E2 화면은 기존 초원 이미지를 재사용합니다. 해당 PNG의 이동은 0타일이며 네이티브 자동 진행·연속 모션을 끝까지 확인했다는 증거가 아닙니다. 실제 지역 진행과 보상은 앞의 별도 host API 검증으로 확인했습니다. 새 4건은 승인된 대사 전문이 없어 사실형 시스템 설명과 인계 확인만 표시합니다.

## 보존 및 최종 상태

- 모든 owned Editor를 정상 종료했습니다: 최초 화면 PID40064, 수정 화면 PID32176, 완료 화면 PID76152 모두 종료 코드 0. 원본 사용자 PID61628/42332는 계속 살아 있으며 조작하지 않았습니다.
- `post_ui_source_manifest.json`: 생산 3020개 파일 최종 비교. 런타임·UI·정의 파일은 원본과 clone 바이트 동일, 예상 외 차이 0입니다. 기존 감사 두 파일에 한정한 clone 전용 8개 적응은 별도 기록했습니다.
- 기존 감사의 현재버전 숫자 기대만 Save23에 맞추고, 현재 schema2를 만드는 과거 reflection fixture의 내부 수량 필드만 `collectedQuantity`로 바꿨습니다. 진짜 Save20/21/22 원형은 변경하지 않았고, 생산 검증기를 느슨하게 만들지 않았습니다.
- `clone_settings_restoration.json`: 모든 ProjectSettings를 원본 바이트로 복원했습니다. ProjectSettings.asset SHA256은 `ae3ad1e1bf9f8abf11fb616485cc3aeb127e5b52bd99716421429e08121eedc9`이며 사전 기준과 동일합니다. 복원 후 Editor를 다시 실행하지 않았습니다.
- 사용자 저장은 읽거나 수정하지 않았습니다. 독립 QA 회사·제품 경로만 사용했고, QA 저장·초기 fixture·PNG·입력 영수증·로그를 보관했습니다.

최종 집계 파일 `final_verification.json`과 사용자 보고·노션·인계 갱신은 root 담당입니다.
'''
(V/'test_report.md').write_text(report,encoding='utf-8')
print(json.dumps(dict(finalScreens=record['finalScreens'],historicalFailureScreens=record['historicalFailureScreens'],report=str(V/'test_report.md')),ensure_ascii=False))
