# C05 수호자 Bonus 연결 계약 v0.1 — CONTENT LOCK / AXIS·ID REVIEW

2026-10-07 · W5.5 · 큰 단계 5/13 약 38%. 문서 작업 완료율이나 출시 준비율이 아니다.

## 1. 승인 범위

Owner 승인: “좋아 승인할게 다음단계로”. 직전 원고의 책임·Trigger·두 실행·동등 결과·합류 및 국소 연출 설명을 CONTENT LOCK으로 기록한다. 원문은 한 글자도 변경하지 않는다. 기존 REVIEW 자료는 보존한다. J/P 가설·신규 ID·수치·Production 활성화는 이 승인에 포함하지 않는다.

## 2. Style 연결 제안 — 아직 미승인

첫 방식 → J / STYLE_J: 구역·동선을 먼저 나누고 구분을 유지한다. 둘째 방식 → P / STYLE_P: 기본 분리는 이미 확보하고 실제 이동 접점에 맞춰 운영한다. AXIS_JP·STYLE_J·STYLE_P 자체는 기존 ID이며, C05 수호자에 대한 연결만 새 제안이다.

두 방식 모두 기본 안전·정확한 출고·책임 완료가 같다. 계획 유무·성실함·도덕성·성공률 비교로 해석하지 않는다. UI에는 J/P나 MBTI 정답을 표시하지 않는다. 축을 채택하지 않으면 아래 J/P 포함 후보도 다시 검토한다.

## 3. 신규 후보 27개 — 등록하지 않음

| 종류 | 후보 | 용도 |
|---|---|---|
| ResponsibilityChoice | `CHO_C05_RESP_GUARDIAN_BONUS` | 승인된 수호자 책임 선택 |
| Node | `N_C05_GUARDIAN_BONUS_ENTER` | 실제 책임 확정·JobEvidence |
| Node | `N_C05_GUARDIAN_BONUS_ANCHOR` | 안전 분리 상태·Method 진입 |
| Node | `N_C05_GUARDIAN_BONUS_STYLE` | 두 방식 선택 |
| Node | `N_C05_GUARDIAN_BONUS_EXECUTE_J` | 구역 기준 방식 실행 |
| Node | `N_C05_GUARDIAN_BONUS_EXECUTE_P` | 이동 접점 방식 실행 |
| Node | `N_C05_GUARDIAN_BONUS_RESULT` | 동등 기본 보호 결과 |
| Node | `N_C05_GUARDIAN_BONUS_REJOIN` | 기존 공통 결과로 합류 |
| StyleChoiceSet | `SET_C05_GUARDIAN_BONUS_STYLE_JP` | 두 방식 묶음; J/P 채택 조건부 |
| StyleChoice | `CHO_C05_GUARDIAN_BONUS_STYLE_J` | 방식 J; 축 승인 조건부 |
| StyleChoice | `CHO_C05_GUARDIAN_BONUS_STYLE_P` | 방식 P; 축 승인 조건부 |
| ResultState | `RES_C05_GUARDIAN_BONUS_BASE` | 양 방식 공통 BASE; 기존 완료 기록 계약 연결 필요 |
| Operation | `OP_C05_GUARDIAN_BONUS_ADD_JOB` | ADD_JOB_SELECTION / JOB_GUARDIAN / 책임 Choice |
| Operation | `OP_C05_GUARDIAN_BONUS_STYLE_J` | ADD_STYLE_OBSERVATION / STYLE_J / 해당 Method Choice |
| Operation | `OP_C05_GUARDIAN_BONUS_STYLE_P` | ADD_STYLE_OBSERVATION / STYLE_P / 해당 Method Choice |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_OPEN` | 승인 원문 OPEN; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_RESP` | 승인 원문 RESP; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_CONFIRM` | 승인 원문 CONFIRM; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_METHOD_CONTEXT` | 승인 원문 METHOD_CONTEXT; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_BUTTON_J` | 승인 원문 BUTTON_J; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_BUTTON_P` | 승인 원문 BUTTON_P; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_ACTION_J` | 승인 원문 ACTION_J; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_ACTION_P` | 승인 원문 ACTION_P; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_EXECUTE_J` | 승인 원문 EXECUTE_J; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_EXECUTE_P` | 승인 원문 EXECUTE_P; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_RESULT` | 승인 원문 RESULT; 텍스트 데이터/표시 연결은 후속 구현 |
| DisplayTextKey | `TXT_C05_GUARDIAN_BONUS_REJOIN` | 승인 원문 REJOIN; 텍스트 데이터/표시 연결은 후속 구현 |

GUARDIAN_BONUS는 Branch 문자열 별칭 후보이며 Stable ID 27개에 포함하지 않는다. 기존 A~D를 재사용하거나 E 위치를 영구 권위값으로 삼지 않는다. 표시 순서와 무관하게 Choice Stable ID를 저장해야 한다.

## 4. 최소 Operation 연결

| Operation 후보 | Type | Key | Source Choice | 적용 지점 |
|---|---|---|---|---|
| `OP_C05_GUARDIAN_BONUS_ADD_JOB` | `ADD_JOB_SELECTION` | `JOB_GUARDIAN` | `CHO_C05_RESP_GUARDIAN_BONUS` | `N_C05_GUARDIAN_BONUS_ENTER` |
| `OP_C05_GUARDIAN_BONUS_STYLE_J` | `ADD_STYLE_OBSERVATION` | `AXIS_JP` | `CHO_C05_GUARDIAN_BONUS_STYLE_J` | `N_C05_GUARDIAN_BONUS_EXECUTE_J` |
| `OP_C05_GUARDIAN_BONUS_STYLE_P` | `ADD_STYLE_OBSERVATION` | `AXIS_JP` | `CHO_C05_GUARDIAN_BONUS_STYLE_P` | `N_C05_GUARDIAN_BONUS_EXECUTE_P` |

책임 확정에서 JobEvidence 1회, 실제로 고른 방식에서 StyleObservation 1회만 기록한다. 목록 표시·미선택·다른 방식·재개·Callback은 지급하지 않는다. 기존 operationId 중복 및 동일 Event의 Primary 중복 Guard를 유지한다. Style의 실제 직렬화 payload는 기존 Resolver 계약과 일치시키며 승인 전 실행하지 않는다.

Reward NONE / 추가 Gold·Trust·카드·Stat Gate 0. 별도 수호자 Memory/History Operation을 지금 만들지 않는다. 전체 C05 공통 완료 기록에 실제 책임/방식/결과를 연결하는 Gate를 남긴다. SET_EVENT_RESULT·WRITE_HISTORY_LOG라는 타입명 존재만으로 Resolver가 지원한다고 가정하지 않는다.

## 5. Graph 계약

기존 C05 책임 선택 Set(미연결) → ENTER(JobEvidence) → ANCHOR → STYLE → EXECUTE_J 또는 EXECUTE_P(해당 StyleObservation) → RESULT(같은 BASE) → REJOIN → 기존 C05 공통 결과/Reveal/완료(미연결).

기존 공통 합류 노드와 Responsibility Set의 실제 Stable binding은 확인되지 않았다. 임의로 새 공통 ID를 등록하지 않는다. RESULT 상태 연결 및 TXT 키를 읽는 generic renderer는 실제 데이터 계약 구현·검증이 필요하며 이 문서는 동작하는 Unity pack이 아니다. OPEN은 기존 도입과의 통합용 원문이며 모든 플레이어에게 별도 장면을 강제하는 계약이 아니다.

## 6. 읽은 근거와 Canon Gap

CURRENT Registry 11-3-2와 실제 Registry 검증 결과에서 EV_CORE_C05, JOB_GUARDIAN, AXIS_JP, STYLE_J/P 및 기존 Operation type을 대조한다. Registry에 있는 FLAG_STORY_C05_ERASURE_CONFIRMED와 Wiring의 REVEAL_C05_CURRENT_ERASURE_CONFIRMED는 서로 동일하다고 가정하지 않는다. 공통 Reveal/Flag 중복 기록은 금지하며 실제 binding 확정이 필요하다.

Assets와 Tools의 C05 Node/Choice/Operation/Set 검색에서 기존 연결 ID를 찾지 못했다. 검색 부재는 전체 Notion에 모든 C05 ID가 없다는 증명이 아니다. CURRENT Registry 확인 범위에서 수호자 Bonus 후보의 선등록 근거가 없으므로 전부 승인 대기로 둔다.

현재 Assets의 C05 Runtime asset이 없으므로 새 분기 하나만 붙여 바로 플레이할 수 없다. 다음 구현 단위는 승인 후 C05 전체 기존 네 책임과 공통 흐름의 mapping/import 계약을 먼저 확보하고, generic 5번째 선택 표시·확정/재개를 한 기능씩 적용하는 것이다. F 전역 자동 활성화는 별도 Gate다.

## 7. 승인된 원문 전문

### opening

배송지가 확인되지 않은 짐은 따로 놓여 있다.

운송자가 확인된 짐을 옮길 때, 따로 둔 짐 곁을 지나게 된다.

### responsibility

확인되지 않은 짐이 정상 출고에 섞이지 않도록, 따로 둔 구역의 분리 상태를 지켜야 한다.

### confirm

당신은 확인 전 짐이 놓인 쪽으로 자리를 옮긴다. 목적지를 확인하는 일과 출고할 묶음을 정하는 일은 각 담당자가 계속한다.

### methodContext

확인 전 짐은 따로 둔 채, 정상 출고가 움직이는 동안 분리 상태를 유지해야 한다.

### trigger

확인 전 묶음이 이미 분리되어 있고, 목적지가 확인된 첫 출고 묶음의 이동 동선이 보인다. 기본 안전을 유지한 상태에서 분리를 어떻게 이어갈지 정하는 순간.

### 방식 1

### reviewLabel

검토안 1 · 구역 기준

### button

확인 전 짐을 둘 자리와 출고 동선을 먼저 나누고, 그 구분을 유지한다.

### immediateAction

이미 분리한 짐의 자리와 첫 출고가 지나갈 길을 먼저 살펴, 서로 섞이지 않을 범위를 정한다.

### narration

당신은 따로 둔 짐의 자리와 첫 출고가 지나갈 길을 번갈아 살핀다.

확인 전 묶음을 분리된 자리 안에 정리하고, 짐이 드나드는 동안 그 구분이 흐트러지지 않게 지킨다.

운송자는 확인된 묶음을 옮긴다. 확인 전 짐은 따로 둔 자리에 남는다.

### response

운송자가 확인된 출고 묶음을 옮기고, 확인 전 묶음은 기존 분리 구역에 남는 모습을 보여준다.

### visualResidue

미확인 짐의 위치와 첫 출고 동선의 구분이 안정된 한 화면으로 남는다.

### 방식 2

### reviewLabel

검토안 2 · 이동 접점

### button

확인 전 짐은 따로 둔 채, 출고 묶음이 움직이는 접점마다 분리 상태를 맞춘다.

### immediateAction

확인 전 짐의 분리는 유지하면서, 첫 출고 묶음이 실제로 움직이는 접점으로 위치를 옮긴다.

### narration

당신은 따로 둔 짐을 그대로 남겨 두고, 첫 출고 묶음이 움직이는 자리에 선다.

짐이 드나드는 접점마다 자리를 맞추며, 확인 전 묶음이 출고 묶음과 섞이지 않도록 분리 상태를 이어간다.

운송자는 확인된 묶음을 옮긴다. 확인 전 짐은 따로 둔 자리에 남는다.

### response

운송자가 확인된 출고 묶음을 옮기고, 확인 전 묶음은 기존 분리 구역에 남는 모습을 보여준다.

### visualResidue

접점에 맞춰 달라지는 플레이어 위치와 유지되는 미확인 짐의 분리가 보인다.

### result

목적지가 확인된 묶음은 출고되고, 확인 전 짐은 별도 구역에 남았다.

확인 작업이 끝나지 않은 짐이 정상 출고에 섞이지 않도록 분리 상태가 유지됐다.

### rejoin

당신은 분리된 짐을 남겨 두고, 따로 보관한 문제 라벨을 함께 확인하는 자리로 돌아간다.

## 8. 다음 검수

ID collision·참조 완결성·원문 무변경·Production 보존 검수는 문서 범위다. Unity 단계에서 A~D 회귀, Bonus 표시/미표시, 미선택 0회, 실제 선택 1회, 두 방식 동등 결과, 책임/방식 직후 재개, 완료 후 재개, 구저장·snapshot 고정을 따로 검증한다.

CURRENT 근거: https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910 , https://app.notion.com/p/3e45072731a78110a2d1c1742c36e1b9 , https://app.notion.com/p/3f15072731a7813d90b0ebcb7993fc37 .