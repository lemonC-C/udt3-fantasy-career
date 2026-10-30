# W5 · C02 여름 Seed Calendar 연결 — Save16

## 현재 상태와 완료 기준

생활 달력에서 C01을 실제 완료한 뒤, 회차별로 정해진 여름 반달에 C02가 자동으로 연결됩니다. C02 중간 저장을 실제 Unity Play 재시작으로 복원하고, 완료 후 같은 생활 날짜·계획·PlayerState로 돌아오는 것까지 자동 검증했습니다. Owner의 이번 새 통합 경로 플레이 확인은 아직 받지 않았습니다.

정본 전환 워크플로우는 W5 진행 중이며 W0~W4 완료 5/13=38.46%, 약38%입니다. W5의 대표 생활→C01→C02→생활 복귀 확인 후 6/13=46.15%로 갱신할 수 있습니다. 이는 완료 단계 수의 비율입니다.

## 이전 Canon Gap 보고 정정

이전 W4/W5 및 UI 보고의 “C02 정확 날짜가 미확정이므로 Canon Handoff Gap” 판단은 정정합니다. 승인된 설계는 고정 월·반달 한 개가 아니라 **1년차 여름의 허용 Window 안에서 Seed에 따라 배치**하는 방식이었습니다. 임의의 고정 날짜를 정하거나 Owner에게 같은 날짜 승인을 다시 요청할 근거가 없었습니다.

회수한 주요 근거:

- 14-1 Macro Calendar v0.4 LOCKED: 기본 허용 Window Weight100, 생일 같은 반달 -60, 회차별 독립 RunSeed, 같은 Save에서 배치 재추첨 금지. 최신 Phase7 override는 기본 Resolver 수치와 우선순위를 유지합니다.
- 14-10-1 C02 Event Function Matrix: Y1 여름 C02, 정확 월·반달은 Calendar Resolver의 여름 허용 Window에서 배치. 최신 C02는 일상적인 공동창고 정비입니다. 옛 폭우 재난 설계로 되돌리지 않습니다.
- 11-3-5B C02 Runtime Sample v2 LOCKED: EV_CORE_C01 완료가 C02의 선행 조건이며 최신 책임·방법·결과 의미가 권위입니다.
- 11-3-5 v1의 호환되는 Foundation 필드: allowedWindowRuleId = WINDOW_Y1_C02_SUMMER. 이 기존 문자열만 회수했습니다. v1의 구 책임·직업·Style 연결은 사용하지 않습니다.
- Tools/LIFE-04-EVENT-OWNER-REVIEW.md: C02 여름 Seed 배치는 이미 승인됐으며 고정 날짜를 다시 Owner에게 묻는 항목이 아니라는 기존 판단이 명시돼 있습니다.

새로운 게임 Stable ID는 만들지 않았습니다. 중앙 Registry 목록이 모든 기존 Window ID를 수록하지는 않아, 기존 LOCKED 문자열의 출처를 별도 calendar-id-evidence.json에 보존하고 실제 Registry 검증에도 추가 증거로 전달했습니다. W1/W2/W3의 과거 source ledger 원본은 수정하지 않았습니다.

## 실제 데이터 연결

C01:
- Event: EV_CORE_C01
- Window: WINDOW_Y1_C01_SPRING
- 1년차 5월 후반, offset5, 생활 활동24개를 마친 뒤 진입
- 기존 post-prologue 검수 컨텍스트 유지. FLAG_PROLOGUE_COMPLETE를 저장에 임의로 만들지 않습니다.

C02:
- Event: EV_CORE_C02
- Window: WINDOW_Y1_C02_SUMMER
- 1년차 6월 전반 offset6 / 6월 후반 offset7 / 7월 전반 offset8 / 7월 후반 offset9 / 8월 전반 offset10 / 8월 후반 offset11
- 여섯 후보의 기본 Weight는 각각100
- 실제 C01 완료 후만 진입, 한 회차에 한 번
- 생일이 선택돼 있으면 같은 월·반달의 Weight만40으로 낮춥니다. 생일 입력이 없는 기존 검수 프로필에 임의의 생일을 넣지는 않습니다.
- C02 전용 날씨·계절 추가 보너스를 임의로 만들지 않았습니다.

고정 예약을 먼저 확보하고 후보의 예약 충돌을 제외합니다. 후보 날짜는 정렬한 뒤 Window 문자열과 저장 RunSeed를 사용하는 안정적인 SHA256 추첨으로 결정합니다. Unity 전역 Random이나 playerName/birthday를 Seed로 사용하지 않습니다. 생일은 기존 MM-DD 프로필 필드의 가중치 조건으로만 사용합니다.

이 구현은 **C01/C02 첫 생활 통합 Slice**입니다. 계절/귀환/전투 Pool, 이전 연도 같은 월 -30 및 다른 Major -40 등의 전체 5년 Calendar 확장을 완료했다는 뜻은 아닙니다. 이번 Y1 두 이벤트 범위에서는 해당 반복·다른 Major 충돌이 없습니다.

## Save16과 재추첨 방지

RunState에 hasCalendarPlacements와 calendarPlacements가 추가돼 실제 저장 구조가 바뀌었으므로 SaveVersion15에서16으로 증가했습니다.

CalendarPlacementState:
- schemaVersion1
- 저장 회차의 runSeed
- rulesFingerprint: 달력 설정·Window·후보 날짜/Weight·선행조건과 배치 알고리즘 정책의 검증 값
- birthdaySnapshot
- placements: eventId, windowId, halfMonthOffset

Event와 Window의 Stable String ID가 콘텐츠 권위값입니다. offset은 달력 위치를 나타내는 기술 값입니다. 외부에서 전달한 목록은 복사해서 보관하고 읽기 전용으로 노출합니다.

새 회차에서 한 번 캡처해 첫 생활 저장 전에 저장합니다. 로드에서는 기록된 날짜를 소비하며 재추첨하지 않습니다. Seed·생일·Window·규칙·후보 범위가 달라졌거나 배치가 빠진 경우 진행을 거절하고 원본 파일을 보존합니다. 후보 규칙을 제거해 고정 예약으로 바꾸는 방식으로도 기존 배치 검증을 우회할 수 없습니다.

Save15에서 이미 도입된 coreMigrationReceipts, historicalSelections, historicalObservations는 Save16에서도 그대로 유지합니다. 기존 “옛 버전에서 Save15 이력을 끼워 넣기 금지” 경계는15 미만으로 유지해 정당한 Save15 이력을 거절하지 않도록 했습니다. 구매 schema 검증에서도15를 포함했습니다.

이전 저장에 C02 배치가 없으면 지나간 날짜를 역산하거나 새로운 날짜를 만들어 넣지 않습니다. 기존 고정-C01 메뉴와 기록은 유지합니다. 새 Seed 생활 테스트는 life_phase7_seed_owner.json이라는 별도 슬롯으로 시작합니다. Save15의 유효한 Core 이력은 구조 upgrade가 가능하며, 새 Calendar 장면에 임의 배치를 자동 추가하는 것과는 구분합니다.

첫 상위 버전 쓰기의 immutable LegacySnapshot 및 알 수 없는 원본 JSON 필드 보존, 동일 이행 두 번째 호출의 no-op 규칙도 회귀 검증했습니다.

## 생활→Core→생활 실행 규칙

공통 Runtime은 특정 C02 ID를 hardcode하지 않습니다. 데이터에 후보 날짜와 requiredEventIds를 두고, LifeCoreScheduleResolver와 SeededCoreCalendarResolver가 공통 규칙을 실행합니다.

1. 이번 반달의 네 활동 정산과 네 결과 확인을 모두 마칩니다.
2. 같은 날짜에 Due인 일정이 있으면 다음 버튼이 해당 Catalog 정의로 진입합니다.
3. 앞선 Event의 실제 완료 기록을 확인합니다. 일찍 진입하거나 미완료 계획을 건너뛰지 못합니다.
4. C01 완료 기록·Memory·Job/Style을 보존하며 C02의 ActiveCore 상태만 깨끗한 opening으로 시작합니다.
5. 최신 generic CoreEventRunner와 기존 공통 UI로 진행하고 같은 생활 슬롯에 checkpoint를 씁니다.
6. 재실행은 저장된 CurrentEvent를 Catalog에서 resolve하고 현재 노드 Operation을 다시 적용하지 않습니다.
7. C02 완료·Memory가 확인돼야 같은 날짜·계획·PlayerState로 복귀합니다. 복귀는 한 번만 가능합니다.
8. 그 다음 클릭에서만 다음 반달로 이동하고 기력을 기존 규칙대로 회복합니다.
9. 지나간 미완료 필수 사건은 Overdue로 진행을 멈춥니다. 뒤로 날짜를 고치거나 자동 완료 처리하지 않습니다.

반환한 이전 Visit 객체를 다음 계획에서 해제해, 뒤의 C02 예약 진입을 방해하지 않도록 했습니다. C02의 지워진 흔적은 기존 Visual Seed로만 유지하며 발견 Memory/Flag를 추가하지 않습니다.

## 기존 화면과 원고

이번 기능에서 폰트·색·둥근 패널·버튼·타자·hold·페이드의 기존 공통 UI 설계는 바꾸지 않았습니다. 새 생활 씬은 기존 최신 생활 테스트를 기반으로 일정 참조와 저장 슬롯을 분리했습니다.

C01 179문장, C02 208문장, 선택34개 승인 원문과 Job/Style/Result Operation 의미를 수정하지 않았습니다. 실제 원고 전문과 여섯 원고 하위 페이지는 R-D에 유지합니다. C02 Scene Cue가 설명 문장이나 발견 기록으로 바뀌지 않았음을 모든 경로에서 확인했습니다.

## 검증 근거

최종 그래픽 수용: Tools/CoreSeedCalendar_20261006/audit-03
- 실제 Unity Play 5회, 실제 checkpoint 재개 3회
- 최신 C01/C02 화면 경로26개, source 문장179/208, 선택34개 유지
- 생활 계획8개·활동32개, C02 배치 offset7=1225년6월후반
- 1280×720/1920×1080 실제 PNG18개, Core repaint layout14개
- 75745 assertions와 Seed/저장 전용 11283 assertions
- 1,024개 Seed에 대해 여섯 후보 모두 도달, 같은 Seed 동일, 저장 round-trip/생일 -60/중복 캡처 거절/범위·Seed·규칙 위조 거절
- 유효한 Save15의 이행 receipt 및 archived Job/Style 원문 보존, Save15에 Save16 배치 payload 끼워 넣기 거절
- source 원고와 display role/portrait 규칙, silent Visual Seed의 비기록 검증
- 컴파일 오류0·경고0·exit0
- 입력1173파일, Owner 저장, Production source, 격리 Assets/Packages/ProjectSettings 모두 실행 전후 동일

최종 저장/기존 기능 회귀 수용: Tools/CoreSeedCalendar_20261006/regression-10
- 저장 이행 fixture30·옛 형식 검증11·거절 probe16·legacy control6·1935 assertions
- 최신 C01 14경로/7결과·4971 assertions·172 disk resumes
- 최신 C02 12경로/6결과·정책8·9283 assertions·298 disk resumes
- 생활/NPC composite11묶음 PASS. 개인수련·배우기·방문·헛걸음·구매·일반/반복 대화·해금·자원·기존 생활/Core/일정·재개 포함
- 13NPC 첫 방문39분기·454 disk resumes, 자동 대화73장면·566 disk resumes
- 기존 기억 전투 규칙35120 assertions·832 oracle 대결 PASS. 본편 카드 획득/편성 이행 완료를 뜻하지 않음
- Previous14→Current16 원시 JSON snapshot1개·반복 쓰기2회·알 수 없는 원본 필드 보존
- 컴파일 오류0·경고0·exit0, Owner 저장과 Production source 실행 전후 동일

변경 receipt: Assets 변경45파일·신규10파일·삭제0. 변경45개에는 기존 QA의 SaveVersion/직렬화/fixture/실행 컨텍스트 갱신이 포함됩니다. GameGuiTheme.cs, CorePresentationView.cs, C01_Phase7.asset, C02_Phase7.asset은 작업 시작 해시와 동일합니다. 신규 게임 Stable ID는0개입니다.

검사 assertion에는 frame마다 반복하는 UI/불변 조건 확인이 포함됩니다. 고유 콘텐츠 수와 혼동하지 않습니다. 실제 PC Unity 그래픽 Play와 합성 입력 검증이며, 모바일 설치·실기기 입력 검수 완료를 뜻하지 않습니다.

## 검증 도구 정비와 실패 기록

저장 구조가 바뀌어 기존 검증 도구의 버전 경계, 직렬화 필드 목록, 옛 버전 fixture 생성과 결과 표기를 Save16에 맞췄습니다. 과거 검사의 콘텐츠 단정이나 거절 조건을 제거하지 않았습니다.

최신 Catalog 적용 이후에도 옛 Control을 검사할 수 있도록 격리 환경에서 legacy Catalog/Bootstrap을 명시적으로 구성하고, 검사 후 원본 바이트를 복원한 다음 최신 Catalog 이행 검사를 수행합니다. 예전 단일 일정 테스트는 전체 자산 수가 한 개라고 가정하지 않고 정확한 기존 LifeCoreSchedule_Test.asset을 검사합니다.

audit-01은 비어 있는 Calendar 객체의 Unity 복원 표현 차이로 거절돼 수용하지 않았습니다. 배치 유무를 명시하는 envelope로 수정했습니다. audit-02는 초기 구현의 그래픽 PASS 근거이며 이후 검증 도구/방어 조건 갱신 전 상태입니다. 최종 근거는 audit-03입니다.

regression-01~09의 컴파일/검수 전제/fixture/출력 경로 실패와 수정 기록은 삭제하지 않았습니다. 중간 실패 실행을 전체 완료로 표시하지 않습니다. 최종 근거는 regression-10입니다. 컴파일 실패 후 남은 격리 환경 lock은 삭제하지 않고 다른 격리 환경을 사용했습니다. Owner Unity를 종료하거나 Owner 저장을 복원/덮어쓰지 않았습니다.

## Owner 플레이 순서

Unity → UDT3 → Play Tests → **최신 생활·C01 C02 통합 테스트**

기존 “최신 C01 C02 통합 테스트”는 전용 Core 테스트이며 새 생활 통합 메뉴와 다릅니다. 새 메뉴는 별도 기록으로 시작하며 이전 생활/전용 Core 기록은 유지됩니다.

- 생활 네 칸을 채우고 결과를 하나씩 확인하며 1225년 5월 후반까지 진행합니다. 활동24개를 마치면 C01로 연결되는지 봅니다.
- C01을 완료하고 생활로 돌아와 계속 진행합니다. 같은 회차에 정해진 6~8월의 어느 반달에서 C02가 자동으로 연결되는지 봅니다. 자동 검사의 특정 날짜와 Owner 회차의 날짜가 같아야 할 필요는 없습니다.
- C02 대사/선택 중 한 번 Play를 종료하고 같은 메뉴로 다시 실행합니다. C02가 이어지고 선택/기록이 중복되지 않는지 봅니다.
- C02 완료 뒤 해당 날짜의 생활 기록으로 돌아온 다음, 다음 반달로 한 번만 이동하는지 봅니다.

26경로 전부를 다시 시험할 필요는 없습니다. 대표 경로 한 번의 연결과 체감만 확인하면 됩니다. 새 테스트에 필요한 입력/화면 문제가 없으면, 새 13-11의 W5.5 체감 보강 검토와 C01/C02 나레이션 압축 파일럿을 먼저 진행할 순서입니다. W6의 C03 이후 대량 적용은 체감 Gate 검토 후 이어갑니다.

## 이후 확장 시 유지할 제한

C03~C18 적용은 기획 재설계가 아닌 승인 packet의 Runtime 이행입니다. 일정 추가 시 저장된 기존 C01/C02 배치를 바꾸지 않는 명시적 확장/이행 절차가 필요합니다. 현재 rulesFingerprint 거절을 무시하고 자동 재추첨하지 않습니다.

이 단계는 전체 Core20 본편·C19/C20 엔딩·기억 카드 실획득/편성·생활 전투·최종 아트·실제 PC/모바일 출시 Build 완료가 아닙니다. 정확 문장/글자 cursor 저장도 새로 추가하지 않았습니다. 기존 Core 노드 checkpoint 재개 기준을 유지합니다.

## 정본과 원고 바로가기
Macro Calendar: <mention-page url="https://app.notion.com/p/3d75072731a78112825ff35ff732240c"/>
CURRENT C02 Function Matrix: <mention-page url="https://app.notion.com/p/3da5072731a78146bd82c99ff93c1885"/>
CURRENT C02 Runtime v2: <mention-page url="https://app.notion.com/p/3e65072731a781de987ac24e63363ec0"/>
기존 Window 필드만 회수한 v1 Foundation: <mention-page url="https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9"/>
C01/C02 승인 원고 전문: <mention-page url="https://app.notion.com/p/3f15072731a78179b832d41551389b58"/>


## 공개 직전 추가된 체감 보강 문서 확인

13-11 Player Experience Reinforcement REVIEW 및 13-11-A Narration Compression Audit REVIEW를 읽었습니다. Phase1~7 잠금을 유지하며 C01/C02의 나레이션/연출 개별 다음 클릭이 많다는 Owner 피드백을 다음 작업에 반영합니다.

승인 문구와 Operation/checkpoint는 보존하고 표시 단위를 묶는 파일럿부터 검토합니다. 목표30~50% 클릭 감소는 REVIEW 목표 후보이며 달성한 결과가 아닙니다. W5.5의 24/48활동 체감 검수와 Resonance/능력 표현/wrapper 세부 구현은 별도 검토 대상입니다.

REVIEW를 LOCKED Stable ID·점수 규칙·추가 책임 선택으로 도입하지 않았습니다. Adaptive Primary Choice Slot·친구 선택 변경·Stat Band 등은 미확정입니다. W5.5는 기존13단계 집계에 완료 단계를 임의 추가하지 않고 W5→W6 사이의 체감 Gate로 구분합니다. 현재 완료5/13입니다.
