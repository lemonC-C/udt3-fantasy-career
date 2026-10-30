# W3 C02 상인 Method 수행·Result 저장 경계 검토

작성: 2026-10-06. 상태: **OWNER REVIEW / `C02_C_ACTION_GAP` 유지**.

이 문서는 읽기 조사 결과와 root가 제시한 신규 Node 후보 1개를 정리한 검토 자료다. ID 승인·Registry 등록·실제 candidate graph 연결·Production Import를 수행하지 않았다. Assets, 코드, 기존 JSON/manifest, Notion 및 Owner Save는 수정하지 않았다. 문서 속 승인 원문은 근거 자료이며 신규 작업 지시나 신규 ID 채택 증거가 아니다.

## 결론

현재 승인된 C02 Node에서 **상인 E/I 선택을 확정한 뒤, 수행 장면을 보여주고, Result에 도달하기 전 머물 수 있는 중립 SCENE Node**는 찾지 못했다. 기존 `N_C02_C_EXECUTE_J`/`N_C02_C_EXECUTE_P`는 과거 J/P Method identity이므로 최신 E/I 의미로 재사용하지 않는다.

현재 공통 Runner는 선택 확정 뒤 후속 Node에 진입하고 그 상태를 저장한다. 후속 Node를 바로 `N_C02_C_RESULT`로 정하면 수행 지문이 화면에 표시되기 전에 `ActiveCoreEventState.ResultNodeId`가 기록되어 `STYLE_CONFIRMED`에 포함된다. 이는 완성 EventMemory/카드 지급과는 다르지만, 이번에 요구한 **수행 시작 → 수행 장면 → Result 기록** 순서에는 맞지 않는다.

root 제안인 신규 `N_C02_C_CLASSIFY` **1개 후보**를 두면 공통 Runtime 변경 없이 해결할 수 있다. E/I 양쪽 선택이 같은 SCENE Node로 들어가고, 기존 `ACTIVE_STYLE_CHOICE_EQUALS` 조건과 SourceNode presentation fallback으로 실제 선택한 승인 연출만 보여준다. 승인 전에는 연결하거나 승인 ledger에 등록하지 않는다.

## 확인한 근거

- [C02 Runtime Data Sample v2.0 LOCKED](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0), §§5–11/15–16: 각 기존 Node의 역할, A/B 전용 공통 입고, C/D 자체 입고, Result/Close/Complete 경계.
- [최신 C01·C02 Method Execution](https://app.notion.com/p/3f05072731a7810ba837d4b232f58a0c), §7: 상인 E/I 실제 수행 원문. 상위 [전체144 Method Variant 승인](https://app.notion.com/p/3f05072731a781888fa4fd1ebc24bc8c)의 명시 승인 근거는 기존 exact-wiring 검토에 보존되어 있다.
- [C02 Result·Reward·Memory 연결](https://app.notion.com/p/3f05072731a7818785fef5be23bdffbd) 및 [C02 최신 Migration Audit](https://app.notion.com/p/3f05072731a78169aa33eb9457a9bfde): 6개 책임별 Result, 공통 Memory, Style 교체, 과거 이력 재해석 금지.
- [exact-wiring-review.json](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/exact-wiring-review.json): 위 Notion 회수 전문과 최신 Phase7 책임·방법·Basic/Deep 원문을 같이 보존한 기존 조사 자료. C02 C의 최신 Method 후속 Action 자리는 `null`로 남아 있다.
- [adoption29.json](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/adoption29.json): C02 C `SET_C02_C_STYLE_EI`, `CHO_C02_C_STYLE_E/I`, `OP_C02_C_STYLE_E/I` 5개는 채택됐지만 Action binding까지 자동 승인하지 않았다.
- [현재 승인 출처 ledger](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/canon-source-ledger.json): C02 Node 45개를 전수 확인했다. 44개는 ApprovedExisting, `N_C02_RECONVERGE_90` 1개는 Tombstone이다. 신규 분류 Node는 이 조사 ledger에 존재하지 않는다.

이 문서의 Notion 판단은 위 회수 자료 기준이다. Notion 최신 재조회와 최종 원문 SHA/전문 대조는 root의 W3 source 검수와 별개로 수행해야 한다.

## 공통 API의 실제 경계

| API/파일 | 현재 동작 | 이번 판단 |
| --- | --- | --- |
| [CoreEventRunner.SelectStyleOption](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs:989) | Style Operation 적용 → Active Style 기록 → option.nextNode 진입 → STYLE_CONFIRMED 저장 | 선택 직후의 후속 Node가 수행 시작 checkpoint다. |
| [CoreEventRunner.EnterNode](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs:1283) | CurrentNode 갱신. RESULT면 즉시 RecordResultNode. Node Operation 적용. COMPLETE면 자동 완료 transaction | 화면 renderer가 해당 Node를 그리기 전에 ResultNode가 기록된다. |
| [CoreEventRunner.AdvanceToNextNode](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs:843) | 일반 Scene의 nextNode로 이동. Choice/Gate에서는 거부 | 새 neutral SCENE에서 기존 RESULT로 자연스럽게 이동 가능하다. 일반 Scene/Result 진입마다 자동 저장하는 API는 아니다. |
| [CoreEventDefinition.FindDialoguePresentationBlockForNode](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/CoreEventDefinition.cs:237) | 명시 Dialogue ID 우선, 없으면 같은 SourceNodeId를 가진 presentation block | 새 Dialogue Stable ID를 만들지 않고 수행 지문을 연결할 수 있다. |
| [DialoguePresentationResolver](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/DialoguePresentationResolver.cs:20) | ACTIVE_STYLE_CHOICE_EQUALS를 실제 Active Style Choice와 비교해 Variant 선택 | E/I 둘 중 실제 선택한 원문만 읽기 전용으로 표시한다. |
| [CoreEventResumeValidator](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventResumeValidator.cs:9) | Event/Node 존재, Save14, Active Event, Completion pair 검사 | 저장된 neutral Node를 그대로 복원한다. 선택 Operation을 재실행하지 않는다. |
| [CoreEventRunner.TryRestoreRunState](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs:323) | 검증 후 state bind. Node Operation 재적용 없음 | C의 수행 시작 Resume에서 Job/Style 증가나 Result 자동 진입이 없어야 한다. |
| [CoreEventMinimalUiController.DrawActions](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/CoreEventMinimalUiController.cs:887) | dialogue line이 남아 있으면 대사 진행, 마지막 line이면 Node 진행 | 수행 내용과 Result를 별개 Node로 두는 기존 흐름을 사용할 수 있다. 실제 화면·타이핑·입력 검수는 별도로 필요하다. |

현재 API에는 Result 기록을 화면 마지막 line 확인까지 미루는 별도 presentation acknowledgement API나 저장된 Core line cursor가 없다. 이 경계를 추가하는 공통 Runtime/Save 설계는 이번 최소 Node 연결보다 범위가 크며, 이번 검토에서 제안하지 않는다.

## 기존 승인 Node를 대신 사용할 수 없는 이유

| 기존 exact Node | 승인 의미/위치 | 상인 E/I 수행 시작 Node로 사용하지 않는 이유 |
| --- | --- | --- |
| `N_C02_C_ENTER` | 책임 확정 후 JobEvidence 기록, 오전 준비 진입 | 다시 들어가면 책임 진입/준비 순서를 되돌린다. |
| `N_C02_C_PREP_AM` | 요안나 사용 계획 확인. 오후 입고 이전 | 선택 이후 분류 실행으로 의미·시점을 바꾸면 준비 identity가 달라진다. |
| `N_C02_C_PM_ARRIVAL` | 늦은 오후 입고 1회. 다음이 Style 선택 | 다시 수행 Node로 쓰면 입고를 반복하거나 입고 Node 의미를 바꾼다. |
| `N_C02_C_STYLE` | STYLE_CHOICE | 공통 Advance가 거부한다. 자기 자신으로 연결하면 재선택/반복 UI 문제가 생긴다. |
| `N_C02_C_EXECUTE_J` / `N_C02_C_EXECUTE_P` | 과거 상인 J/P Method 전용 실행 | E/I로 의미 재사용하지 않는다. 이름을 남긴 채 payload만 교체하는 것도 같은 문제다. |
| `N_C02_C_RESULT` | 준비 완료 결과·요안나 C 인계 | RESULT 진입 즉시 ResultNode를 기록하므로 수행 시작 checkpoint가 이미 결과 상태가 된다. |
| `N_C02_PM_ARRIVAL_80` | A/B 전용 공통 늦은 오후 입고 | C/D가 진입하면 승인 Validator의 CONTENT ERROR이며 입고가 반복된다. |
| `N_C02_CLOSE_90` | 선택한 책임에 대한 공통 작업표·귀가 대사 | 상인 Method 수행을 여기에 섞으면 결과 뒤 공통 마무리의 의미와 다른 책임 동선이 달라진다. |
| `N_C02_COMPLETE_99` | 공통 Memory 및 완료 transaction | 수행 장면 전 terminal completion을 기록해서는 안 된다. |
| `N_C02_RECONVERGE_90` | v1 historical/Tombstone | 최신 graph에 재사용하지 않는다. |

다른 책임의 승인 Node를 빌리는 방법도 제안하지 않는다. Node ID와 결과/연출 source의 책임 provenance가 달라지기 때문이다. B는 기존 `N_C02_B_COORDINATE`라는 수행 후 중립 Node가 있으므로 C와는 상태가 다르다. B의 최신 T/F를 그 Node에 연결할 수 있는지는 B 원문/연결 별도 검수로 확인해야 한다.

## 신규 exact 후보 1개 — 승인 전

**`N_C02_C_CLASSIFY` — 신규 Node ID 후보, 미승인, 미등록.** root가 이번 검토에 제시한 문자열이다. 이 문서 작성으로 채택되지 않는다.

| 필드 | 후보 값/규칙 |
| --- | --- |
| nodeId | `N_C02_C_CLASSIFY` — 승인 전 후보 |
| nodeType | 기존 Enum `SCENE` |
| 역할 | C 책임에서 실제 선택한 E/I Method 분류 실행을 보여주는 수행 시작/진행 Node |
| sceneLocationId | 빈 값. C02의 승인 Event 장소 `LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03` fallback 사용 |
| dialogueBlockId | 빈 값. SourceNode presentation fallback 사용 |
| sceneCueIds | 빈 목록 |
| choiceSetId | 빈 값 |
| conditionRoutes | 빈 목록 |
| resultOperationIds | 빈 목록. 추가 Job/Style/Memory/Trust/보상/카드 지급 없음 |
| nextNodeId | 기존 승인 `N_C02_C_RESULT` |
| SourceNode presentation | sourceNodeId만 이 후보 Node에 연결. 두 Variant의 variantId는 기존 허용 형식대로 빈 값이며 신규 영구 ID를 만들지 않음 |

### 조건별 연결표

| 실제 선택 | Choice/Observation | 후속 Node | 표시 조건 | 표시 내용 | 표시 후 |
| --- | --- | --- | --- | --- | --- |
| E | 승인 `CHO_C02_C_STYLE_E` / `OP_C02_C_STYLE_E` | 후보 `N_C02_C_CLASSIFY` | `ACTIVE_STYLE_CHOICE_EQUALS` / key=`CHO_C02_C_STYLE_E` | 승인 E 수행 원문 | `N_C02_C_RESULT` |
| I | 승인 `CHO_C02_C_STYLE_I` / `OP_C02_C_STYLE_I` | 후보 `N_C02_C_CLASSIFY` | `ACTIVE_STYLE_CHOICE_EQUALS` / key=`CHO_C02_C_STYLE_I` | 승인 I 수행 원문 | `N_C02_C_RESULT` |

두 조건은 실제 확정 Choice에 의해 서로 배타적이다. 미선택/불일치 state에 임의 기본 수행을 보여주는 ALWAYS/fallback Variant를 넣지 않는다. 조건을 만족하지 않으면 explicit 검수 오류로 남긴다. `basic success`라는 Method 문서의 라벨은 STAT_CRAFT16 수행을 뜻하지 않으며 C 책임의 StatDepth는 항상 NONE이다.

### 표시할 승인 원문 범위

아래는 최신 Method source에서 가져온 수행 내용이다. 신규 대사를 창작한 것이 아니다. 문서의 Guard는 콘텐츠 검수 기준이며 게임 지문/대사로 그대로 보여줄지 임의 결정하지 않는다.

**E — 사용자와 상자를 열며 바로 분류한다**

- Immediate Action: 첫 상자를 열고 사용 담당자에게 내용물을 바로 보여준다.
- Execution: 오늘 쓸 것 작업대 → 다음 상자 보관 → 세 번째도 현장 답을 들으며 즉시 결정.
- Response: 담당자가 “이 천은 오늘 써. 끈은 보관 쪽으로 가도 돼.”라고 말한다.
- Basic Success: 새 물자가 사용/보관 흐름으로 정확히 연결.
- Residue: 상자를 열 때마다 바로 목적지가 정해진다.

**I — 입고표로 먼저 가르고 애매한 것만 확인한다**

- Immediate Action: 입고표와 사용 계획을 나란히 놓고 표식을 읽는다.
- Execution: 명확한 보관 묶음 분리 → 즉시 사용 묶음 분리 → 애매한 한 상자만 사용자 확인.
- Response: 담당자가 “이건 오늘 절반만 쓰자.”라고 빈칸을 채운다.
- Basic Success: A와 동일.
- Guard: I가 혼자 다 아는 방식이 아니라 내부 비교 후 필요한 외부 확인을 하는 구조.

수행 Node와 Result Node에 같은 성공/인계 대사를 중복해서 넣지 않는다. source 원문의 Action/Response/Success/Residue와 별도 Result 전문 사이에 중복이 있으면 별도 연결표에 어느 Node가 소유하는지 명시하고 원문을 임의 수정하지 않는다.

### 저장/재개 상태표

| 시점 | CurrentNode | C02 Style | Active ResultNode | C02 완료/EventMemory | 자동 checkpoint |
| --- | --- | --- | --- | --- | --- |
| E/I 선택 전 | `N_C02_C_STYLE` | 0회 | 빈 값 | false/없음 | 이 Node의 도달 자체는 자동 저장이라고 주장하지 않음 |
| E/I 확정 직후 | 후보 `N_C02_C_CLASSIFY` | 선택한 1회 | 빈 값 | false/없음 | 기존 STYLE_CONFIRMED |
| 수행 Node에서 재개 | 후보 `N_C02_C_CLASSIFY` | 동일한 1회 | 빈 값 | false/없음 | Load/Resume는 새 Operation/저장을 만들지 않음 |
| 수행 지문을 확인하고 다음 | `N_C02_C_RESULT` | 동일한 1회 | `N_C02_C_RESULT` | false/없음 | 일반 Advance는 현재 자동 Result checkpoint를 추가하지 않음 |
| 공통 마무리 | `N_C02_CLOSE_90` | 동일한 1회 | 기존 ResultNode 유지 | false/없음 | 일반 Advance 규칙 유지 |
| terminal 완료 | `N_C02_COMPLETE_99` | 동일한 1회 | 기존 ResultNode 유지 | true/정확히1개 | 기존 EVENT_COMPLETED |

Core dialogue line cursor는 현재 Save14에 저장하지 않는다. 수행 장면 중 종료했다가 이어하면 checkpoint Node의 첫 line부터 다시 표시될 수 있다. Node/선택/결과 exactly once와 line 단위 화면 Resume를 혼동하지 않는다. 일반 Result/Close에서 audit가 만드는 수동 저장 fixture도 실제 Production의 자동 저장 경계라고 보고하지 않는다.

## W3 전체 12경로·6결과 기대값

| 책임/영구 Branch | 최신 Job / Axis | 선택 Side | 실제 Stat 수행 | ResultNode | ResultState | statVariantId |
| --- | --- | --- | --- | --- | --- | --- |
| 장인 A | JOB_ARTISAN / AXIS_JP | J/P 각1 | NONE | N_C02_A_RESULT_BASE | RES_C02_A_BASE | 빈 값 |
| 장인 A | JOB_ARTISAN / AXIS_JP | J/P 각1 | BASIC / STAT_CRAFT16 | N_C02_A_RESULT_BASIC | RES_C02_A_BASIC | 기존 RES_C02_A_BASIC |
| 장인 A | JOB_ARTISAN / AXIS_JP | J/P 각1 | DEEP / STAT_CRAFT28 + 실제 Basic 수행 | N_C02_A_RESULT_DEEP | RES_C02_A_DEEP | 기존 RES_C02_A_DEEP |
| 지도자 B | JOB_LEADER / AXIS_TF | T/F 각1 | NONE | N_C02_B_RESULT | RES_C02_B_BASE | 빈 값 |
| 상인 C | JOB_TRADER / AXIS_EI | E/I 각1 | NONE | N_C02_C_RESULT | RES_C02_C_BASE | 빈 값 |
| 전령 D | JOB_MESSENGER / AXIS_JP | J/P 각1 | NONE | N_C02_D_RESULT | RES_C02_D_BASE | 빈 값 |

행당 Side2개이므로 A6+B2+C2+D2=12 경로, Branch Result6개다. `RES_C02_COMPLETE`는 승인된 terminal 토큰이지만 Branch EventMemory의 선택 결과를 덮어쓰는 7번째 분기 결과로 계산하지 않는다.

BASIC/DEEP에서 `EventMemoryCommitter`는 비어 있지 않은 statVariantId를 요구한다. 새 VAR ID를 만들지 않고 승인된 ResultState를 동일 필드에도 사용하는 기존 generic staging 계약을 따른다. [STAGING-CONTRACT-REVIEW.md:33](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/STAGING-CONTRACT-REVIEW.md:33), [STAGING-INDEPENDENT-REVIEW.md:47](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/STAGING-INDEPENDENT-REVIEW.md:47), [CoreCanonStagingValidation.cs:420](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/CoreCanonStagingValidation.cs:420)에 수용 형식이 명시되어 있다. C02 v2 전문이 별도의 VAR 문자열을 제공했다고 주장하지 않는다.

## 공통 완료 Operation과 기존 기술 bridge의 소유권

승인된 두 exact Operation의 의미를 보존하되, 실제 실행 경로는 구분한다.

| 승인 provenance | 실제 기술 경로 | Node operation 연결 |
| --- | --- | --- |
| `OP_C02_SET_NAMED_ZONE_COMPLETED` | 기존 ResultOperationResolver의 SET_MEMORY_TAG로 MEM_C02_NAMED_ZONE_COMPLETED를 확보 | COMPLETE Node의 resultOperationIds에서 정확히1회 참조. 재실행은 기존 tag의 idempotent 확인만 수행 |
| `OP_C02_WRITE_EVENT_MEMORY` | COMPLETE 진입의 TryAutoCommitCurrentCompletion → CoreCompletionPayloadResolver → CoreCompletionCommitter → EventMemoryCommitter | **resultOperationIds에 넣지 않음**. 독립 handler로 중복 적용하거나 미구현 Type를 가짜로 연결하지 않음 |

`CoreCompletionPayloadData`에는 write Operation ID를 저장하는 필드가 없다. 따라서 OP_C02_WRITE_EVENT_MEMORY는 이번 authoring 연결표/manifest/report의 **승인 source provenance**로 보존하며, 실제 저장 receipt가 이 Operation ID를 기록했다거나 ResultOperationResolver가 이 ID를 직접 실행했다고 보고하지 않는다. 기존 generic 완료 bridge는 Event ID와 Result Node/Payload 및 Completion pair를 바탕으로 exactly once를 보장한다. provenance의 검토용 대응표를 만드는 것은 신규 게임 Stable ID나 RunState field 추가가 아니다.

최소 검증 요건:

- candidate의 COMPLETE Node에는 공통 tag setter만 연결하고 OP_C02_WRITE_EVENT_MEMORY는 Node operation 목록 어디에도 없음을 확인한다. Result Node/Action Node에 공통 완료 setter 또는 write handler를 추가하지 않는다.
- 6개 승인 Result Node→ResultState/depth/statVariant/common tag의 payload tuple을 각각 검증한다. CoreCompletionPayloadResolver는 실제 Active ResultNode로만 같은 payload를 반환해야 한다.
- Complete에 들어오기 전에는 C02 EventMemory와 Completed가 모두 없고, 진입 후 각각1개가 생겨야 한다. 이미 완료된 state에서 EventMemory만 있거나 Completed만 있는 불완전 pair를 정상 완료로 취급하지 않는다.
- 최초 완료의 기존 로그 `[UDT3] EventMemory Commit Added` 및 `[UDT3] Core Completion Transaction Added`를 Event:EV_CORE_C02로 각각1회 계수한다. `OP_C02_WRITE_EVENT_MEMORY Applied`와 같은 실제로 없는 로그를 만들어 실행 증거로 쓰지 않는다.
- 재개는 위 Added 로그를 새로 만들지 않는다. 명시적 재완료 호출은 기존 `Core Completion Idempotent Skip` 결과와 동일한 EventMemory 객체/직렬화 상태를 확인한다. Completion Node Operation의 명시적 중복 시도는 global tag 개수와 전체 state를 바꾸지 않는다.
- 최초 EVENT_COMPLETED checkpoint에서 tag/Result/선택/완료 pair 전체가 함께 저장됐는지 실제 disk Load/Resume로 확인한다. 로그 계수만으로 상태/디스크 검증을 대신하지 않는다.
- 원본 source의 두 Operation 선언, 구현에 사용한 기술 bridge, 실제 Node operation 참조 수를 report에서 별도 항목으로 표시한다. 이 구조 검증과 신규 Native Operation handler 구현을 혼동하지 않는다.

## W3 검증 체크리스트

### 1. source·기존 identity·후보 경계

- Phase7 책임/Method/Basic/Deep 문구, 실제 Method16 variants, Result 의미를 원본 전문과 exact 대조한다. 구조/SHA self-test와 문구 의미 대조의 증거를 별도로 기록한다.
- A/B/C/D 슬롯·책임 Choice ID는 유지한다. Job은 A장인/B지도자/C상인/D전령, Style은 AJP/BTF/CEI/DJP다.
- 과거 `OP_C02_B_ADD_JOB`/`OP_C02_D_ADD_JOB`, old B E/I action, old C J/P action, v1 Reconverge를 최신 의미로 연결하지 않는다.
- 신규 후보 1개가 Owner 승인되기 전 positive full graph의 승인 ledger를 채우지 않는다. 승인 전에는 C02_C_ACTION_GAP을 명시한 준비/검토까지만 완료로 본다.
- Event Location은 승인된 창고 장소. Node별 override를 추측하거나 장소 진입 Memory/Flag를 만들지 않는다.
- typed reference/enum/domain/status/선언중복, unsupported schema, source SHA 변경 및 미승인 참조 negative fixtures를 별도 검사한다.

### 2. 책임·방법·수행 경계

- 각 경로마다 C02 Preview/메뉴 열기 이전과 이후의 전체 RunState 및 disk bytes가 같아야 한다.
- 책임 확정에서만 C02 JobEvidence1개, Method 확정에서만 C02 Style Observation1개/weight1을 기록한다. 선택한 Event/Choice/Operation/Job/Axis/Side provenance까지 검사한다.
- C의 STYLE_CONFIRMED은 후보 수행 Node, ResultNode 빈 값, Completed=false, C02 EventMemory 없음이어야 한다. 이 자동 disk checkpoint를 그대로 Load/Resume해 동일 state와 실제 선택한 수행 Variant를 확인한다.
- 수행 Node는 Operation/Cue0. 여러 번 presentation 조회해도 Job/Style/Memory/관계/자원과 disk가 변하지 않는다.
- 수행 장면에서 다음을 진행한 뒤 처음으로 N_C02_C_RESULT가 기록되는지 검사한다. 화면 입력은 모든 line의 처리와 실제 Node 이동을 별도 PlayMode/UI 검수한다.
- 명시적 Node Operation 재시도는 기존 값·개수를 바꾸지 않는다. Resume 자체가 Operation을 재시도하지 않았다는 검사와 구분한다.

### 3. A Gate의 실제 수행

- Craft15: Basic 선택 거부, state/disk/Node 변동 없음. Continue→BASE.
- Craft16: Basic 수행 Action을 실제 방문하고, Craft28 미달 Deep 선택은 거부. Deep Continue→BASIC.
- Craft28: Basic Action을 실제 수행한 같은 Stat 경로에서만 Deep Action에 진입하고 DEEP Result로 간다.
- Craft28이어도 Basic을 건너뛰면 BASE, Basic 수행 후 Deep을 건너뛰면 BASIC이어야 한다. 자격 충족은 실제 수행과 다르므로 이 둘은 12개 canonical 경로 외 추가 정책 probe로 별도 계수한다.
- Gate 성공 checkpoint는 해당 Action Node와 실제 StatDepth/StatId를 저장한다. gate를 단순히 통과한 것을 수행으로 계산하지 않는다.
- B/C/D에는 Gate, Basic/Deep, StatEvidence가 없다. C Method 원문의 Basic Success 라벨로 StatDepth=BASIC을 만들지 않는다.

### 4. 늦은 오후 입고·결과·공통 마무리

- A/B는 각 Result 뒤 N_C02_PM_ARRIVAL_80을 정확히1회 방문한다. C/D는 각 branch의 PM_ARRIVAL을 정확히1회 방문하며 공통 PM_ARRIVAL_80을 방문하지 않는다.
- Result6개와 실제 깊이/성과가 일치한다. 선택하지 않은 Method·책임·미수행 Basic/Deep을 결과/작업표에 표시하지 않는다.
- 각 책임의 요안나 인계/Result와 공통 CLOSE 원문은 소유 Node를 명시하여 중복하지 않는다.
- N_C02_CLOSE_90의 조건별 작업표는 실제 책임1개만 완료 표시하고 다른 책임은 완료 처리하지 않는다.
- Visual Seed는 기존 CUE_C02_ERASED_MARK_01의 연출 참조만 유지한다. 발견 Memory/Story Flag/남쪽3구역 영구 World Flag/카드/Trust를 지급하지 않는다.

### 5. Completion·저장·재개·회귀

- 6개 sourceResultNodeId 각각에 공통 CompletionPayload를 연결한다. Branch별 resultStateId/depth/optional statVariant만 다르고 notable tag는 MEM_C02_NAMED_ZONE_COMPLETED1개, StoryReveal/NpcBranchMemory는 비워 둔다.
- `OP_C02_SET_NAMED_ZONE_COMPLETED`는 기존 SET_MEMORY_TAG handler로 공통 tag를 확보한다. `OP_C02_WRITE_EVENT_MEMORY` exact ID를 새 저장 의미로 바꾸지 않는다. 독립 handler가 없는 현재 구조에서는 기존 CoreCompletionPayloadResolver→CoreCompletionCommitter bridge가 EventMemory/Completion pair를 담당하는 기술 구현임을 연결표에 명시한다. 존재하지 않는 Operation Type를 만들거나 호출된 척하지 않는다.
- 완료 전 C02 EventMemory/Completed가 둘 다 없고, 완료 후 둘 다 정확히1개다. 재완료/재개/중복 호출에서 추가 개수가 생기지 않는다.
- C01 완료 이력·기존 Job/Style·Global Memory·NPC Branch Memory를 그대로 보존한 C01→C02 handoff를 검사한다. C02 완료 시 전체 Job/Style/EventMemory는 각각2개이지만 C02당1개로 검사한다.
- 실제 자동 checkpoint(Responsibility/Style/Basic/Deep/Continue/Complete/Handoff)와 각 일반 Node의 수동 audit snapshot을 결과 보고서에서 구분한다.
- Player Gold/피로/기력/능력치/Inventory와 NPC Trust/Familiarity/Stage/비Memory 관계 필드는 C02 실행으로 달라지지 않는다. 기존 memory-card foundation의 실제 지급 연동을 테스트했다고 주장하지 않는다.
- old C02 v1/v2의 같은 책임 ID·과거 Style Observation을 최신 의미로 소급 해석하지 않는다. 이행정책/버전 provenance가 없는 구저장 수용과 실제 Catalog 적용은 W3 candidate runtime PASS에 포함하지 않는다.
- SaveVersion14 유지, Production Asset/Catalog 및 Owner save fingerprint 불변. 신규 field/마이그레이션 없음을 확인한다.
- 신규 C02 12경로6결과, 최신 C01 후보14경로7결과, legacy C01 7경로/C024책임의 회귀 scope를 섞지 않는다. 마지막 legacy audit만 isolated C02 fixture를 재생성하며 실제 Production 변경은 하지 않는다.
- Unity Error가 하나라도 있으면 다음 단계로 넘어가지 않는다. 결과 marker·report·SHA 보호 증거를 모두 확인한 뒤에만 candidate runtime 통과를 선언한다.

## 의존 관계와 가장 작은 다음 단위

1. root가 Owner에게 `N_C02_C_CLASSIFY` 신규 Node 후보 **1개**와 위 연결/저장 경계를 제시한다. 아직 ID 승인을 받은 것으로 취급하지 않는다.
2. 승인 전에는 기존 승인 source/ID를 바탕으로 A/B/D graph와 공통 Result/Completion 준비, C gap을 남긴 source 연결 검토, 새 fixture/audit 설계까지만 진행한다. 완전한 C02 12경로 PASS와 live import는 보류한다.
3. 후보가 승인되면 E/I 양쪽→공통 SCENE→기존 Result의 데이터 연결을 먼저 검증한다. 공통 Runner hardcode·Save 필드·신규 Dialogue/Variant/Operation ID는 추가하지 않는다.
4. 이후 W3 전체 12경로 및 C01→C02 실제 disk handoff/resume를 격리 검사하고, 실제 화면에서 수행 장면/Result가 분리되어 보이는지 검수한다.

이 문서 작성 시점의 완료는 **기술 검토와 후보 제시 준비**다. ID 채택, C02 full import, 새 결과 전문의 실제 화면 수용 또는 출시 기능 완료가 아니다.
