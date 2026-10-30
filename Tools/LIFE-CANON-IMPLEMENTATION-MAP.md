# 생활 제작 — CURRENT 승인·구현 대조표

2026-09-20. Owner 요청: Notion에서 이미 승인한 내용을 놓치거나 다시 미정으로 돌리지 않고, 생활 저장·자원 정산·활동 확장·사건 연결까지 적용 후 Unity Play로 검토한다.

## 2026-09-20 최신 추가 결정 — PLAN-UI-06 / SaveVersion7

- Owner가 v0.9의 디자인을 제외한 활동 내용·설명·반복 결과를 승인 자료로 재확인했다. 승인 원문 재사용은 기존 새 대사/분기 보류와 구분한다. 현재3개 Card ID에 설명3개·결과17문장을 데이터로 연결했으며 새 영구 ID를 만들지 않았다. 근거와 정확 원문은 [ACTIVITY-PLANNING-V09-CONTENT-EXTRACT.md](ACTIVITY-PLANNING-V09-CONTENT-EXTRACT.md).
- 현재 **SaveVersion7**. 이전 반달의 카드별 횟수와 기록 시작offset을 저장하고 현재 반달은 완료 영수증 prefix로 계산한다. v3~6은 기존 필드를 보존하며 기록 없는 이전 횟수는 미상이다. 누락/손상 이력을0회로 복구하지 않는다. 자세한 계약은 [PLAN-UI-06-HANDOFF.md](PLAN-UI-06-HANDOFF.md).
- 수련 원문의 능력24는 결과 문구 단계 기준으로 사용하며 경제 효율/Core Gate와 구분한다. 집휴식 원문의 도달 불가능 분기는 성공 영수증의 **실행 전 피로**로 평가 시점을 교정했다. 같은 콘텐츠 버전·Seed·해당 슬롯 사실이면 재개 결과가 같다.
- 기력 비용은 TRAIN_SELF/WORK/LEARN/VISIT/REST_HOME/REST_FRIEND/EXPLORE/REQUEST_WORK 순서로 **18/23/24/10/0/8/32/24**. 현행60G·수련XP8·배움XP20·집휴식XP0·피로/품삯 규칙을 유지한다. 확정 계획의 동결 비용은 소급 수정하지 않는다. 실행 카드 수는3개 그대로다.
- 생활 헤더를 기력·피로·소지 금액의 간결한3패널로 정리했다. 새 UI/문구/이력/비용의 **통합 Unity attempt-01 PASS**:6프로세스 Exit0·20Play진입·104PNG·C#오류/경고/감사실패0.480슬롯·15구버전 cursor 경우·3설명/17결과·실제 누적9→10/재개·Owner v5/v6 복사본 이관을 통과했다. 제작 저장 원본6경로 불변. 증거는 [PLAN-UI-06-RESULTS.md](PLAN-UI-06-RESULTS.md). Notion03-6·13-4 갱신과 재조회를 완료했고,13-8의 최신 반영 상태는 최종 전달 기록을 따른다.

## 2026-09-20 이전 PLAN-UI-05 결정과 검증

- Owner 날짜 결정:1225년3월~1230년2월,1225년1월1일 일요일,365일/윤년없음,같은월일 매년요일+1. `LifeCalendar.CalendarYear`와 기존Core/경제의 `Year`를 구분한다. 기존120반달·480활동 유지.
- 케듀B/R/Line·알림장R을 `UI/GameTypography.asset`으로 공유한다. 생활 화면은 날짜와 Gold/기력/피로 헤더를 고정하고 반투명 버튼·한 화면 배치를 적용했다. 기준은 Notion02-1·13-4의2026-09-20 Owner Addendum.
- v09·6대화629메시지 재대조 결과는 [ACTIVITY-PLANNING-V09-REVIEW.md](ACTIVITY-PLANNING-V09-REVIEW.md). 현행XP/Gold/성장식을 보존하고 v09피로30/60/80→다음기력90/80/70을 테스트설정으로 적용했다. 이전30/60/90을 최신LOCK으로 주장하지 않는다.
- 당시 정책 저장 필드 변경으로 **SaveVersion6**이었다. v5 진행 중 계획은 구정책/영수증/잔액을 보존하고 다음 계획만 새 정책을 쓴다. Owner실제v5복사본 및 v3/v4/v6회귀 PASS. 날짜·폰트가 버전증가 이유는 아니다. 현재7로의 활동 이력 추가는 위 최신 항목을 따른다.
- 격리Unity6프로세스·18Play진입·99PNG, 컴파일오류/경고0. 새UI/피로/폰트/달력과 기존생활/C01/C02검증 PASS. 상세근거는 [PLAN-UI-05-RESULTS.md](PLAN-UI-05-RESULTS.md).
- Notion02-1·03-6·13-4·13-8은 이번Owner명시요청으로 갱신했다. 체력의 육체피로완화는 방향승인/구체구현후속, 생일입력·저장·이벤트도 후속이다. 신규CardID·대사·분기는 이번변경에 추가하지 않았다.

## 적용 기준

- 문서 제목만 보지 않고 상단 CURRENT Override, 본문 결정, 후속 Owner Lock/Addendum과 날짜를 함께 확인한다.
- 최신 11-3-1은 상위 11-3의 RunState/Calendar/Relation/Activity 구조를 유지한다. 상위 제목에 CANDIDATE가 남았다고 구조 전체를 폐기하지 않는다.
- 정본 규칙, 제작 과정에서 조정하도록 허용된 프로토타입 수치, 아직 등록되지 않은 영구 콘텐츠 ID를 구분한다.
- 13-7의 제작용 수치 조정 권한과 U8 독립 생활 테스트 범위는 이미 승인됐다. 기력·피로의 모든 숫자나 비저장 프롤로그 이후 테스트 맥락을 다시 승인받지 않는다.
- 새 카드/Book/Trigger/Memory ID 및 보호된 C02 후반 문구는 정확한 승인 근거 없이 등록하지 않는다. 활동의 설계 승인과 카드 문자열 등록은 별도로 추적한다.
- 새 대사·새 분기 창작은 보류한다. 다만 최신 Owner가 재확인한 v0.9의 기존 활동 설명·상태별 결과 원문은 재승인을 요구하지 않고 적용한다. 초기 읽기 전용 감사와 이후 승인 범위의 Notion 갱신은 각 체크포인트에서 구분한다.

## 승인 내용과 실제 적용 위치

| 승인 내용 | CURRENT 근거 | 코드·데이터 또는 후속 작업 | 검증 / 남은 경계 |
| --- | --- | --- | --- |
| 3월 시작, 5년, 120반달, 반달4활동, 총480활동 | [13-4 §3](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb), [02-1](https://app.notion.com/p/3d75072731a781a995bef5284bd31abd) | `Runtime/LifeCalendar.cs`, `Data/System/LifeCalendar.asset` | 120날짜·연차 경계·마지막 날짜·대체 설정 회귀 PASS |
| 8 Activity Mode / 같은 활동 반복 허용 / Routine에서 JobEvidence 지급 금지 | [03-6](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f), [11-3 §4–5](https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543) | `Core/ActivityPlanCatalog.cs`, `Runtime/HalfMonthPlan.cs` | 8메뉴·반복·4칸 확정 PASS. 카드 등록 수는 별도 관리 |
| 9능력치 10~100, 개인수련XP8, 일XP10, 기본 배우기XP20, 집휴식XP0 | [03-7 상단 P0](https://app.notion.com/p/3d65072731a7815db452e26b753858d7), [03 CURRENT](https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462) | `StatGrowthCalculator.cs`, `StatXpChange.cs`, `PlanXpSettlement.cs` | 현재3카드8/8/0, 잔여XP 저장, 한 활동씩 반영 PASS. cap100 초과 정책은 기존 Owner 결정 대기 유지 |
| 기력은 반달 강도 예산, 피로는 지속 누적·휴식 감소 | [03-6](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f), [13-4 §8](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb) | `Core/LifeResourceDefinition.cs`, `Runtime/ActivityResourceRules.cs`, `State/LifeResourceState.cs` | LIFE-02 PASS. 4칸 사전검증·한 활동씩 원자 정산·기력 예산·피로 이월·회복·저장 재개 검증. 수치는 명시한 프로토타입 설정 |
| v0.9의 활동별 기력18/23/24/10/0/8/32/24와 기존3카드 설명·결과 | 최신 Owner의 v0.9 재확인, [원문 대조](ACTIVITY-PLANNING-V09-CONTENT-EXTRACT.md) | `Data/System/LifeResources_Prototype.asset`, `Data/System/ActivityPlanCatalog.asset`, `Core/ActivityResultDefinition.cs`, `Runtime/ActivityResultResolver.cs` | 3설명·17결과/비용 연결 PASS. 확정 비용 보존·원문 정확성·슬롯별 재현 검증. 나머지 활동 전체가 구현됐다는 뜻은 아님 |
| 반복 활동 결과는 실제 실행 이력과 당시 상태에 근거 | v0.9 `trainingCount`/`practiceBand` 및 최신 Owner 원문 반영 요청 | `State/LifeActivityHistoryState.cs`, `Runtime/HalfMonthXpProgression.cs` | Save7 ledger+현재 receipts. 완전 이력과 과거 미상 구별, 이전 활동 추측 금지.480슬롯/15구버전 cursor 경우/중복/실패/실제 누적9→10/재개 PASS |
| 시작60G, 기본 배움60G, 친구휴식5G, 책18/32G, 연차 품삯1/1.08/1.16/1.24/1.32, 효율Tier당5%·최대20% | [03-7](https://app.notion.com/p/3d65072731a7815db452e26b753858d7), [13-4 §7](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb) | `Data/System/LifeResources_Prototype.asset`, `Runtime/ActivityResourceRules.cs` | LIFE-02 공통 정산 PASS. 품삯·배움·친구휴식은 기술 테스트 입력으로 검증, 실행 카드/책 구매는 후속. 개별 품삯·반올림·효율 경계는 테스트 설정이며 Historical16/24/32/40을 재사용하지 않음 |
| 개인수련7분야 / 통솔·직감 개인수련 제외 / 책과 상호작용 해금 | [03-6 후속 v0.4/v0.5](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f) | LIFE-03 카드·조건 연결 | 분야 승인. 정확 Card/Book ID 및 필요한 상태 표현을 분리하여 대조 |
| 일·탐방은 해당 NPC 방문1회 후 / 배움은 디도 기본, 나머지 Stage2 / 같은 반달·같은 NPC 방문3회부터 특별효과0 | [03-6](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f), [03-8](https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d), [17-3](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a) | LIFE-03 조건 구조 | 시간·기력 소비는 유지. 승인된 해금 규칙을 무시하고 모든 메뉴를 개방하지 않음. 관계 수치·콘텐츠 등록은 별도 확인 |
| 첫 이드로 방문·대화 뒤 일반 활동 해금 | [13-4 §5-2](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb), [03-6 온보딩 LOCK](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f) | 정식 온보딩 후속. 현재 U8 테스트는 완료 이후 상황 | 온보딩은 이미 설계됨. 이번 독립 테스트가 정식 완료 Flag를 만들지는 않음 |
| C01 Y1 5월 후반·24활동 후 / 실제 완료 1회 / 같은 생활 상태로 복귀 | [13-4 §3-3](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb), [C01 Runtime](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b), [13-7 U8](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19) | `Core/LifeCoreScheduleDefinition.cs`, `Runtime/LifeCoreScheduleResolver.cs`, `Debug/LifeCorePlayTest.cs` | LIFE-04 PASS. 실제24활동·마지막 결과 확인·자동 C01 진입·실제 재실행·중복 없음·같은 날짜 복귀·6월전반 이동 검증. 날짜/ID는 데이터 참조 |
| C02는 C01 완료 뒤 Y1 여름 Window에 Seed 배치 | [C02 Runtime](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9), [13-4 §3-3](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb) | 전체 Seed 배치 후속 | 정확한 반달이 고정되지 않은 것은 설계 누락이 아님. 미완성 C02를 자동 진입시켜 막히게 하지 않음 |
| Stable String ID 권위, 확정 Core 체크포인트 재개, Node Operation 재적용 금지 | [11-3-1](https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec), [Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910) | `State/RunState.cs`, `Runtime/RunStateFileStore.cs`, `State/LifeProgressState.cs`, `Runtime/CoreEventRunner.cs` | 현재 SaveVersion7 통합 PASS. v3 보존·v4 현재 비용 미소급·v5 동결 피로 정책·v6 이전 활동 미상 이관 유지. Owner v5/v6 복사본과 기존 슬롯/파일 교체 실패·재시도·Core 복귀 script reload 회귀 검증 |
| C02 책임4개와 Job Operation4개 승인 / Style의 정확 ID·후반 문구는 보호 | [13-8](https://app.notion.com/p/3df5072731a78135bfa5db367d0d2f6a), [C02 Runtime](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9) | 기존 C02 데이터 유지 | 책임4/4·Job exactly once·Style Anchor NO_AUTOSAVE·발견 Memory/Flag 미생성 PASS |

파일 경로는 별도 표기 없으면 `Assets/_UDT3/Scripts/` 아래다. 각 단계의 최종 검증 결과 문서를 함께 확인한다.

최신 검증 근거는 [PLAN-UI-06 결과](PLAN-UI-06-RESULTS.md)다. 이전 기록은 [PLAN-UI-05 결과](PLAN-UI-05-RESULTS.md), [LIFE-01 결과](LIFE-01-RESULTS.md), [LIFE-02 결과](LIFE-02-RESULTS.md), [LIFE-04 결과](LIFE-04-RESULTS.md)를 보존한다.
LIFE-03은 [재주·창의2개 Card ID 연결표](LIFE-03-ACTIVITY-OWNER-REVIEW.md)의 승인 답변 대기다. 현재 실행3카드이며 네 단계 전체 완료는 아니다.

## 문서 불일치와 추후 보호 항목

- 13-8 읽기 목록의 `17-4 NPC 대화 시스템 v1.0 LOCKED` 제목은 현재 링크 트리에서 찾지 못했다. 실제17-4는 NPC 성격 대비표다. 확인 가능한13-7 U5,17-3, C01 U5 Addendum으로 추적하고 이 불일치 때문에 독립 생활 테스트를 중단하지 않는다.
- 초기1년/72활동/10~50 성장·과거 효율경계·옛 C01/C02 시놉시스는 CURRENT로 사용하지 않는다. 현행 C01에 명시된 재주16/28·체력16 게이트는 별도의 최신 승인값이므로 그대로 유지한다.
- NPC 대화 변형·관계 Memory, 생일/축제·Expanded/Return/Combat, Core20 전체 배치와 엔딩은 확정된 제품 설계로 보존한다. 이번 최소 생활4단계의 완료와 출시 전체 시스템 완료를 혼동하지 않는다.
- CURRENT에서 정확한 등록 근거를 찾지 못한 개별 신규 Card/Book/Trigger/Memory ID, C02의 정확한 Style Set/Choice ID·문구·미확정 Completion 연결만 Owner 검토 대상으로 남긴다. 이미 승인된 Style 축과 Anchor는 유지한다. 수치 테스트 권한을 전체 콘텐츠 ID 승인으로 확대하지 않는다.

세부 근거와 후보 연결표: `LIFE-02-ECONOMY-OWNER-REVIEW.md`, `LIFE-03-ACTIVITY-OWNER-REVIEW.md`, `LIFE-04-EVENT-OWNER-REVIEW.md`.
