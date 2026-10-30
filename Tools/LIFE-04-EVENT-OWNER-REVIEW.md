# LIFE-04 — 일정에 따른 기존 사건 연결 검토안

2026-09-20 CURRENT Notion 재대조. **이 문서는 새 사건·대사·Stable ID·예외 규칙을 승인하거나 등록하지 않는다.**
정본 재점검은 Notion을 수정하지 않고 수행했다. 이후 통합 저장·생활 자원 검증을 통과한 뒤, 아래 §10의 C01 자동 연결 최소 구현을 진행했다. 이번 단위의 실제 검증 결과는 별도 감사 기록을 따른다.

**정정: 독립 생활 테스트의 C01 연결을 진행하기 위해 프롤로그 이후 테스트 맥락을 다시 승인받을 필요는 없다.**
13-7 Phase U8이 이미 최소 생활 활동 뒤 조건부 Core 테스트 진입을 명시하고, 현재 Owner도 독립 생활 테스트의 승인된 세 카드를 연결하도록 지시했다. 이 범위에서 비저장 테스트 조건을 주입하는 것은 기존 승인 범위의 구현 선택이다. 실제 프롤로그 완료 Flag를 저장하거나 정식 새 게임 온보딩을 완료했다고 설명하는 것은 별개다.

LIFE-01의 공유 RunState 저장·Core 진입/복귀·재개 경계와 LIFE-02 자원 저장은 구현됐으며 검증 결과는 해당 작업 결과 문서를 따른다. 현재 SaveVersion은 생활 자원 저장 구조가 추가된 **5**다. LIFE-04의 일정 판정은 새 저장 필드를 추가하지 않는다. Notion 13-7/13-8의 SaveVersion 3은 2026-09-18 C02-03 체크포인트 기록이므로 현재 코드에 3을 다시 적용하지 않는다.

## 0. 이번에 다시 확인한 승인 범위

[13-7 CURRENT Unity Production Workflow](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19) §2와 §12 Phase U8은 다음을 명시한다.

- 임시 새 게임, 테스트 이름, 최소 Player/Memory/Relation 상태를 사용하는 작은 완성본.
- 한 반달 테스트, Activity 4칸, 최소 2~3개 테스트 카드, 일부 상태 변화.
- 활동 뒤 조건에 따른 C01 또는 C02 테스트 진입과 `계획 → 생활 → 상태 변화 → Core → Memory/관계 → 생활` 순환.
- 이 단계에서 8 Mode 전체 구현은 필수가 아니다.

따라서 이번 최소 C01 일정 연결은 **프롤로그 이후 상황으로 설정한 독립 테스트**에서 수행할 수 있다. `FLAG_PROLOGUE_COMPLETE`를 Player/Memory/RunState에 자동 생성하지 않고, 테스트 씬이 제공하는 실행 전제와 정식 저장된 완료 사실을 구분한다. 공통 Runtime의 기본 조건을 항상 true로 바꾸거나 production Bootstrap의 선행조건을 없애지 않는다. 이 해석은 위 제작 범위와 현재 Owner 지시를 함께 적용한 것이며, 문서에 특정 fixture API가 이미 등록됐다는 주장은 아니다.

## 1. CURRENT에서 확정된 일정과 조건

| 항목 | 확인한 정본 | 구현에 의미하는 것 |
| --- | --- | --- |
| 생활 달력 | 1년차 3월 시작, 한 연차는 3월~다음 2월, 5년·120반달·480 Activity | 현재 `LifeCalendar`의 3/5/4 설정과 일치한다. |
| C01 | **Y1 5월 후반 / 약 24 Activity 후** | 3월 시작·반달4칸에서는 offset 5의 네 활동을 끝내면 누적24회다. 5월 후반에 들어오자마자 발생시키면20회만 처리한 상태이므로 구분해야 한다. |
| C01 선행조건 | `EV_CORE_C01`, `WINDOW_Y1_C01_SPRING`, `oncePerRun: true`, **`FLAG_PROLOGUE_COMPLETE == true`** | 날짜만으로 정식 진입 조건이 완성되지는 않는다. 프로로그 완료의 실제 기록·조회 경로도 필요하다. |
| C02 | `EV_CORE_C02`, `WINDOW_Y1_C02_SUMMER`, `oncePerRun: true`, **`EV_CORE_C01 completed`** | C01 완료 뒤 Y1 여름에 한 번 발생한다. 정확한 월·반달은 승인된 여름 Window 안에서 Seed Resolver가 정한다. 고정 날짜를 새로 Owner에게 묻는 항목이 아니다. |
| Core 배치 | 계절당1회, 고정 Reservation 뒤 **Core → Seasonal → Return → Combat** | `CoreOrder=2`는 C01 직후 같은 반달에 C02를 즉시 실행하라는 일정 규칙이 아니다. |
| C20 | Y5 12~1월 Window, 2월은 Final 후 정리·회고·엔딩 | 단순히120반달 끝까지 사건을 계속 밀어 넣는 방식은 정본과 맞지 않는다. 이번 최소 범위에는 C20을 연결하지 않는다. |

근거:

- [14-1 Macro Calendar v0.4 LOCKED](https://app.notion.com/p/3d75072731a78112825ff35ff732240c): 상단 `게임 시작·엔딩 월`, `반달 단위 Seed Calendar Resolver`, `v0.3 연차·첫 Core 보정`.
- [02-1 5년·480 Activity 구조](https://app.notion.com/p/3d75072731a781a995bef5284bd31abd): `2026-09-11 CURRENT OVERRIDE`, `기본 시간 구조`.
- [11-3-4 C01 Runtime Sample LOCKED](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b): §1 기본 정보의 Event/Window/oncePerRun/프로로그 선행조건.
- [11-3-5 C02 Runtime Sample LOCKED](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9): §1 기본 정보와 쉬운 설명. `C01이 끝난 뒤 Y1 여름에 한 번 발생한다.`
- [13-4 현행 정본 통합 설계 명세](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb): §3-3에서 Core 순서 고정, 정확한 월·반달은 허용 Window 내 Seed 배치, C01 5월 후반 우선 고정을 함께 명시한다.
- [14-10-1 C02 Event Function Matrix](https://app.notion.com/p/3da5072731a78146bd82c99ff93c1885): Timing에서 Y1 여름과 Calendar Resolver의 월·반달 선택을 명시한다.
- [11-3-1 Core20 Runtime Contract](https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec): §22는 C02에 C01 완료·Calendar Reservation·C02 미완료를 요구하고, 높은 Stat/특정 Job/Familiarity를 메인 Core 입장 자격으로 삼지 않는다. C02-02의 달력 없이 수동 Handoff 검증은 그 단계의 제한된 구현 계약이었다.

14-1 하단의 구형 C01 목교·C02 여름 폭우 시놉시스와 M1~M12 고정월 예시는 현행 사건 정체성/일정으로 사용하지 않는다. C01은 기존 《물이 넘친 날》, C02는 《내 이름을 걸고》를 유지한다.

## 2. 실제 코드와 콘텐츠 준비 상태

- `Assets/_UDT3/Scripts/Runtime/LifeCalendar.cs:19,35,48`: 날짜 계산만 수행한다. `GetOffset(1, 5, 2) = 5`, `GetDate(5)`의 활동 범위는21~24다. 기존 `RunState.halfMonthIndex`의 디버그 값과 자동 결합하지 않는다.
- `Assets/_UDT3/Data/System/LifeCalendar.asset:16`: startMonth3 / yearCount5 / activitiesPerHalfMonth4.
- `Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset:15`: 기본 `EV_CORE_C01`, C01·C02 두 Definition 참조. `CoreEventCatalog.FindEvent`는 ID 조회이며 스케줄러가 아니다.
- `Assets/_UDT3/Scripts/Core/CoreEventDefinition.cs:12`: eventId/coreOrder/graph 등을 보유하지만 `allowedWindowRuleId`, 날짜, oncePerRun, 선행조건을 데이터로 표현하는 필드는 현재 없다.
- `Assets/_UDT3/Data/CoreEvents/C01_Test.asset:1962`: 완료 Payload7개가 연결돼 있다. 기존 7 Route의 실제 Completion/Memory가 검증된 재사용 대상이다. 관련 완료 근거는 `Tools/LIFE-CORE-01-RESULTS.md` 및 `Tools/SYSTEM-FIRST-HANDOFF.md:64`.
- `Assets/_UDT3/Data/CoreEvents/C02_Test.asset:277`: `styleChoiceSets: []`, `statGates: []`. 324행 대사 Presentation과338행 Completion Payload도 비어 있다. 현재4개 Job 쓰기 Operation과 ENTER→STYLE anchor까지 연결돼 있다. **자동으로 들어가도 끝까지 완료하여 생활로 복귀할 수 있는 콘텐츠가 아니다.**
- `Assets/_UDT3/Scripts/Runtime/LifeCoreVisit.cs:45`: 메모리 테스트는 기존 독립 상태를 사용하고, 생활 저장 모드는 전달받은 동일 RunState/Player/Memory/Evidence를 유지한다. `TryRestoreActive`는 완료한 생활 계획·같은 날짜·Player를 검증하고 Core 노드 효과를 재적용하지 않는다. 일정 예약/프롤로그 판정은 아직 이 클래스의 책임이 아니다.
- `Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs:145,419`: 생활 저장은 같은 RunState를 사용한다. 실행은 첫 활동만 처리하고 다음 버튼으로2→3→4번을 진행하며, `IsResultReviewComplete`는 네 슬롯 처리와 마지막 연출 완료를 함께 확인한다. 점검 시점의 `다음 반달`과 `사건 연결 테스트`는 별도 버튼이다.
- `Tools/SYSTEM-FIRST-HANDOFF.md:5,117,133`: 새 C02 분기·대사 보류, 자동 일정 미구현, 미완성 C02를 가짜 완료/가짜 Evidence·Memory로 통과시키지 않는 경계를 명시한다.

## 3. 새 Stable ID 없이 offset 5를 데이터로 쓸 수 있는가

**가능하다.** `5`는 현재 달력의 zero-based 위치이며 새 영구 콘텐츠 ID가 아니다. 예를 들어 일정 데이터 한 행이 기존 C01 Definition 참조와 `halfMonthOffset: 5`를 보유하고, 공통 실행기가 그 행을 읽는 구조가 가능하다. 사건 권위값은 기존 `EV_CORE_C01`이며, 공통 Runtime에 C01 문자열이나5월 조건을 직접 박지 않는다.

다만 다음 경계를 지킨다.

1. 설정이3월 시작인지와 `GetDate(5) == Y1/5월/후반`을 검증한다. 다른 시작월의5를 같은 날짜라고 취급하지 않는다. 날짜3개 필드를 저장하고 offset을 계산하는 방식도 가능하다.
2. 배열의5번째 행이나 Editor asset GUID를 Save의 사건 권위값으로 삼지 않는다.
3. 정본의 `WINDOW_Y1_C01_SPRING`도 이미 존재하는 ID지만, 이번 한 고정 일정 연결에 가상의 새 Schedule/Window ID를 추가할 필요는 없다.
4. 이 숫자는 C02의 Seed 배치, 5년 전체 Resolver, 새 저장 구조까지 승인하는 값이 아니다.

## 4. 가장 작은 다음 구현안 — C01만 자동 연결

권장 흐름은 **Y1 5월 후반의 네 번째 활동 결과 확인 완료 → 사용자가 다음을 누름 → 해당 일정의 C01 진입 → 실제 사건 완료 → 같은 생활 계획 복귀 → 다음 반달**이다.

`다음` 클릭을 진입 경계로 쓰는 것은 **UX 구현 제안**이다. 문서에 특정 버튼 동작까지 LOCK돼 있다는 뜻은 아니다. 다만 현재 Owner 승인인 활동1→다음→2→다음→3→다음→4 결과 확인을 지키고, C01의24 Activity 후 조건과 양립한다. 네 번째 XP 적용 직후 연출 도중 화면을 자동으로 바꾸지 않는다.

- 현재 반달에 실행 가능한 필수 사건이 없으면 기존 다음 반달 진행을 유지한다.
- offset5에서 C01이 아직 미완료면 날짜를 먼저6월로 옮기지 않고 C01을 연다. 사건 완료 전 생활 조작·날짜 이동을 막는다.
- 진입 실패 시 날짜·계획·XP·완료 기록을 보존하고 실패 이유를 표시한다. 사건을 완료된 것으로 처리하거나 건너뛰지 않는다.
- 복귀는 기존처럼 COMPLETE 노드 + EventCompleted + EventMemory를 확인한다. C01 완료 뒤 같은 계획에서 다시 다음을 누르면 C01을 반복하지 않고6월 전반으로 이동한다.
- 반복 클릭·오래된 Plan 요청·재개 뒤 중복 처리를 막는다. once-per-run 판정은 실제 완료 기록을 사용하고, 화면을 열었다는 사실만으로 사건을 소비하지 않는다.
- C02를 자동 일정의 실행 가능 목록에 넣지 않는다. Catalog에 등록돼 있다는 이유만으로 준비 완료로 간주하지 않는다.
- 기존 수동 C01 버튼은 개발 테스트 경로다. 자동 일정의 완료 기록과 분리하지 않고 함께 다룬다면 이미 완료한 C01을 offset5에서 다시 실행하지 않는 경계를 검증해야 한다.

필요한 기존 ID/자산은 `EV_CORE_C01`, 기존 C01 Definition과 `N_C01_OPEN_00`, 기존 Completion/Memory/Job/Style 데이터다. 독립 테스트는 위 §0의 명시적 테스트 맥락을 제공한다. 정식 회차에서는 이미 LOCK된 `FLAG_PROLOGUE_COMPLETE`의 실제 확인 경로가 필요하다. 개별 대사·선택지·결과 ID를 새로 만들 필요는 없다.

## 5. 여전히 비어 있는 값과 연결

1. **정식 프롤로그 선행조건 저장 연결:** C01 Sample의 `FLAG_PROLOGUE_COMPLETE`는 LOCK이며, 상위11-3은 `onboardingState/worldFlags` 저장 대상을 제시한다. 현재 코드에는 이 Flag의 기록/조회 구현이 없다. 이는 이미 승인된 온보딩 흐름의 구현 공백이며, 이번 독립 테스트의 추가 승인 요청 사유로 삼지 않는다. 정식 회차에서는 실제 완료 없이 true를 쓰지 않는다.
2. **C02 실행 준비:** 여름 허용 Window와 그 안에서의 Seed 배치는 이미 확정됐다. 정확한 고정 월·전후반을 새로 확정받는 방식으로 재설계하지 않는다. 아직 실제 Calendar 배치 데이터/실행기가 없고, 최종 Style ID/문구·후반 Graph·대사·Completion 연결도 현재 자산에 없다. 특히 후반 콘텐츠는 최신9월18일 C02 Sample/Registry/13-7/13-8의 마지막 Addendum에서도 명시적으로 보호 중이다.
3. **전체 Seed Calendar의 콘텐츠별 데이터:** 기본100·계절 적합+40~80·생일-60·전년 동월-30·월 Major-40 및 가중 추첨 방향은14-1 상단 LOCK다. 각 사건의 허용 Window/개별 보정·고정 Reservation·충돌 처리 데이터가 필요하며, C01 한 개를 연결하는 작업과 별개다.
4. **전 과정 재개:** LIFE-01에서 생활 계획·정산·Core 진입/확정 체크포인트·생활 복귀는 같은 RunState로 연결됐다. 새 자동 일정도 이 경로를 사용하여 날짜5에서의 진입 실패/재시작/완료 후 복귀/다음 날짜6 이동을 검증해야 한다. 테스트 전제 주입만을 위해 저장 필드나 SaveVersion을 다시 변경하지 않는다.

## 6. Core 우선순위와 이연의 정확한 범위

[03-5 Expanded Resolver CURRENT Override 및 §2~4](https://app.notion.com/p/3d65072731a7813091aef9e79fd84b11)는 네 활동 종료 후 후보 일괄 수집, `Eligible ≠ Triggered`, `No Event`, 최대1 Expanded, 같은 Save/RunSeed 재현을 명시한다. Core/큰 Seasonal과 충돌하면 Expanded를 억제할 수 있다. **필수 Core를 Optional Pool에 넣거나 Expanded 결과를 먼저 보여주느라 필수 Core를 다음 반달로 미루는 근거가 아니다.**

14-1의 명시된 Deferred 규칙은 Core와 생일이 충돌할 때 Core를 우선하고 **Full Birthday Scene을 사건 뒤 안전한 날로 이연**하는 것, Optional Return/Combat을 다른 허용 구간으로 우선 옮기는 것이다. 미완성 C02를 자동으로 다음 날짜에 밀어 넣거나, C01을 임의로 늦추는 규칙은 이번 확인 문서에서 찾지 못했다.

따라서 전체 생활 개선을 함께 검토하더라도 이번 자동 사건 구현은 **정본 날짜의 C01 한 번 + 현재 결과 확인 흐름 유지 + 실제 완료 기록 + 통합 저장 경계**로 제한하는 것이 가장 작다. C02 콘텐츠 확정이나 전체 Expanded/Seasonal/Seed 스케줄러를 완료했다고 설명하지 않는다.

## 7. 재검색으로 확인한 프롤로그·첫 방문 정본과 주의점

| 구분 | 현재 승인 근거 | 적용 |
| --- | --- | --- |
| 프롤로그 이야기 | [14-4 v1.3/v1.4 Owner Lock](https://app.notion.com/p/3d95072731a78125bfb1d4def6d48d3a), [14-5 §1](https://app.notion.com/p/3da5072731a78199a7e7d8e200fb632c), [14-0 CURRENT 허브](https://app.notion.com/p/3da5072731a781719470feab8b07e0ac) | 《귀환의 날》: 돌아온 원정대·명예의 벽·빈 이름·5년 뒤 원정·이름을 남기고 싶은 욕망. Core20에 포함하지 않는다. |
| 정식 첫 계획 | [13-4 §5-2](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb), [03-6 최상단 v0.5 ONBOARDING LOCK](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f) | 처음에는 `방문 ! → 이드로와 대화`만 가능하고, 실제 대화 완료 후 일반 Mode를 연다. 흐름 자체를 다시 기획하거나 승인받을 필요는 없다. |
| 이드로의 역할 | [17-8-1 §1](https://app.notion.com/p/3d85072731a78109b427f43a9b726def), [17-7-1-1 Stage0](https://app.notion.com/p/3d85072731a781fea149f51eb4cc1d70) | 첫 방문은 필수이지만 모든 사건의 퀘스트 제공자가 아니다. 처음부터 특별한 플레이어로 대하거나 중요한 결정권을 맡기지 않는다. |
| 이후 NPC 해금 | 03-6 v0.5,13-4 §5-2 | 일하기/탐방은 해당 NPC1회 방문 후. 배우기는 디도 기본 개방, 나머지 Stage2이며 추가 방문1회를 요구하지 않는다. 첫 촌장 대화는 공감수련을 여는 일반 생활 상호작용1회에 포함하지 않는다. |
| 과거 프롤로그 대본 | [15](https://app.notion.com/p/3d65072731a781fe8f49f82b3da362bb), [15-1 데이터 계약](https://app.notion.com/p/3d65072731a781548e4fc9a07622dfbc) | 제목에 LOCKED가 있어도9월9일의 출발 장면·12개월·첫 세 활동은 최신5년/4칸/귀환 프롤로그와 충돌하므로 그대로 구현하지 않는다. `prologue_seen`, `intro_motive`, `intro_reason`은 해당 과거 문서의 표기이며 `FLAG_PROLOGUE_COMPLETE`와 동일 저장값이라고 임의 매핑하지 않는다. |

11-3 상위 문서는 제목에 CANDIDATE가 남아 있지만 최신11-3-1의 상단 Owner Lock이 상위 RunState/Calendar/Relation/Activity 구조를 유지한다고 명시한다. 따라서 `onboardingState/worldFlags`라는 설계 위치 자체를 없는 기획으로 취급하지 않는다. 다만 이번 검색에서 실제 완료 Flag의 쓰기 Operation·구체 직렬화 필드·과거 `prologue_seen`과의 변환 계약은 확인하지 못했다. 이 연결은 정식 온보딩 구현 시 대조할 항목이며, U8 테스트를 막는 항목은 아니다.

## 8. C02의 이미 승인된 범위와 아직 보호하는 범위

[14-11 §1 C02 Production Matrix](https://app.notion.com/p/3da5072731a781b3a188f49af2fd61c3)와11-3-5는 다음을 이미 승인했다. 이를 다시 미확정으로 되돌리지 않는다.

| 책임 | Job | Style 축 | 추가 능력 행동 |
| --- | --- | --- | --- |
| 선반 기능 복구 | JOB_ARTISAN | S/N | 재주16 → 같은 재주28 |
| 눅눅한 곳과 물자 분리 | JOB_GUARDIAN | J/P | 체력16, Deep 없음 |
| 새 물자의 받을 자리와 흐름 | JOB_TRADER | J/P | 별도 Stat 없음 |
| 높임 보관 방식 | JOB_INVENTOR | E/I | 창의16, Deep 없음 |

- 요안나 Anchor, 친구0명, 남쪽 일반보관3구역, 늦은 오후 입고 준비, Primary Job1회/Style1회, 지워진 흔적은 무언 Visual Seed라는 구조는 승인됐다.
- 9월18일 C02-03 Owner Lock 및 [Registry 마지막 Addendum](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)은 `OP_C02_A/B/C/D_ADD_JOB` 네 개와 기존 ENTER 연결을 승인했다. 코드도 그대로 반영했다.
- 반면 같은 날 최신 Sample/13-7/13-8은 Style Set4개·각 Choice ID·한국어 문구·일부 후반 Node·Completion source-result mapping·요안나 최종 대사를 계속 `UNRESOLVED_PROTECTED`로 명시한다. 축과 책임이 승인됐다는 사실을 이 정확한 콘텐츠 값의 승인으로 확대하지 않는다.
- 검색 결과에 같은 C02 문서가 나온 것만으로 문자열이 LOCK됐다고 판단하지 않았다. 실제 본문과 마지막 Addendum, Registry를 다시 읽고 원문의 정확 ID/보호 문구를 대조했다.

## 9. 문서 탐색 범위와 참조 정합성

전역 검색과 현행 게임 SSOT 하위 검색에서 `FLAG_PROLOGUE_COMPLETE`, `FLAG_PROLOGUE`, `prologue_seen`, `onboardingState`, `온보딩/onboarding`, `첫 이드로/첫 대화`, `프롤로그 이후`, `C02-04`, C02 Style Set/Choice 문자열, `NPC 대화 시스템`, `CURRENT Codex`를 조사했다. 현재 허브와 생산 문서, 프롤로그/온보딩, NPC 이드로 Deep/Deployment, Calendar, Runtime/Registry/C01/C02, Expanded의 관련24페이지를 직접 fetch하여 상단 Override와 하단 Addendum을 대조했다. 다른 게임·이전 UDT 백과사전 검색 결과는 이 프로젝트의 승인 근거로 사용하지 않았다.

13-8의 읽기 목록에는 `17-4. NPC 대화 시스템 v1.0 LOCKED`가 있지만 전역/하위 검색과 [17 부모 페이지](https://app.notion.com/p/3d65072731a781939725f5613aca0d99)의 실제 하위 링크에서 이 제목의 독립 페이지를 찾지 못했다. 연결된 실제17-4는 `13 NPC 성격 대비표·캐릭터 실루엣 v0.1`이다. 이를 다른 LOCK 문서로 가장하지 않는다. NPC 대화 관련 실행 근거는13-7 U5,17-3 관계 정본, C01 Runtime의 U5 Addendum 등 확인 가능한 문서로 추적하며, 이 링크 명칭 불일치로 이미 승인된 C01 생활 테스트를 멈추지 않는다.

**다음 실행 판단:** 통합 저장 검증을 통과하면 §0의 기존 승인된 테스트 맥락과 §1의 정본 날짜를 사용해 C01 자동 연결 최소 단위를 진행할 수 있다. 전체 프롤로그, 새 C02 대사·ID, 전체 Seed Calendar가 필요하다는 이유로 이 단계를 불필요한 재승인 대기로 돌리지 않는다.

## 10. LIFE-04 구현 연결과 검증 경계

LIFE-02의 통합 검증 통과 후 구현했다. **LIFE-04 전체 Unity 감사 PASS**이며 실제24활동·2회 Play 재실행·동일 날짜 복귀·다음 날짜 이동의 근거는 `LIFE-04-RESULTS.md`에 기록했다.

- `Core/LifeCoreScheduleDefinition`은 기존 사건 참조·Window ID·연차/월/반달·필수 Flag ID를 명시하는 데이터다. 자산 `Data/System/LifeCoreSchedule_Test.asset`은 C01 한 행만 가지며 `WINDOW_Y1_C01_SPRING`, 1년차5월후반, `FLAG_PROLOGUE_COMPLETE`를 참조한다. 새 콘텐츠 ID를 생성하지 않았다.
- 공통 `Runtime/LifeCoreScheduleResolver`는 날짜 전/활동 미완료/진입 가능/선행조건 부재/미완료 사건의 예정일 경과/잘못된 데이터만 판정한다. 코드에 C01 날짜나 ID를 하드코딩하지 않고 저장·활동 정산을 수행하지 않는다.
- 일정 정의 검사는 실제 opening에서 책임·Style·능력 분기의 모든 연결을 따라가며 누락된 노드/Operation, 순환, 미완성 선택, Result completion payload 누락, Result 없이 도착한 Complete를 거부한다. 기존 C01 회귀 감사가 대사·Evidence·Memory의 실제 결과를 계속 검증한다.
- 독립 생활 씬의 `testSatisfiedPrerequisites`가 프롤로그 이후 테스트 맥락을 제공한다. 이 리스트는 실제 RunState Flag·Memory·온보딩 완료 사실로 복사하거나 저장하지 않는다.
- 자동 모드에서 호스트는 해당 반달의 네 활동 정산과 마지막 결과 확인이 끝난 뒤에만 C01 진입을 허용한다. UI의 다음 동작은 사건이 예정돼 있으면 사건을 먼저 열고, 진입 전에 달력을 넘기지 않는다. 완료 후 같은 계획·날짜·성장·공유 기록으로 복귀하며 다음 동작에서6월전반으로 이동한다.
- 사건 중 저장 재개는 이미 진입한 저장 위치를 그대로 복원한다. 날짜 판정을 재실행해 opening으로 돌리거나 Operation을 다시 적용하지 않는다. 완료 기록이 있으면 이후 일정 판정에서 다시 선택하지 않는다.
- 예정 시점을 지나도록 C01이 미완료인 옛 저장은 자동으로 건너뛰거나 늦은 날짜에 실행하지 않는다. 원래 저장을 보존하고 일정 연결 확인 안내와 함께 진행을 막는다.
- 기존 메모리 감사와 명시적인 `-udtLifeManualCoreAudit` 저장 회귀 감사만 원래 수동 진입을 사용한다. 일반 생활 실행에는 날짜 밖 수동 진입 버튼이나 이 우회를 적용하지 않는다.
- C02, Seasonal/Expanded/Return/Combat, Seed 예약 추첨, 정식 프롤로그 저장은 이 단위에 추가하지 않았다. 일정 판정 결과는 일시적인 코드 상태이며 SaveVersion은5를 유지한다.
