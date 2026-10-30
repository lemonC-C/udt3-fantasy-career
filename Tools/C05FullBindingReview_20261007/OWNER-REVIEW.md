# C05 전체 연결표 — Canon Handoff Gap / ID REVIEW

2026-10-07 · W5.5 · 큰 단계5/13 약38%. 신규 ID78개는 모두 후보이며 아직 승인·등록·Unity Import하지 않는다. 이전 수호자27개만 채택돼 있다. 기존 네 책임/방법/능력/결과 원문은 변경하지 않는다.

## 1. 연결 대상

| 책임 | 방법 | 능력 추가 | 결과 수 | 경로 수 |
|---|---|---|---|---|
| 전령 | T/F | 없음 | 1 | 2 |
| 상인 | E/I | 직감30 BASIC, 42 DEEP | 3 | 6 |
| 예언자 | S/N | 관찰30 BASIC | 2 | 4 |
| 지도자 | T/F | 없음 | 1 | 2 |
| 승인 수호자 Bonus | J/P | 없음 | 1 | 2 |

기본14경로/7결과, Bonus 표시 검사16경로/8결과가 목표다. 경로 수는 실제 Unity PASS 수가 아니다. 책임을 A~D로 임의 배정하지 않고 Job 의미가 드러나는 후보 문자열을 제안한다. 상위 네 책임과 수호자 Bonus 표시 정책은 서로 구분한다.

## 2. 공통 흐름

OPEN → RESP → 실제 책임 ENTER(JobEvidence1회) → ANCHOR → STYLE → 실제 방식 EXECUTE(StyleObservation1회) → 해당 능력 추가 경로 또는 BASE → 실제 RESULT → COMMON_RESULT → REVEAL → COMPLETE. 수호자는 승인된 REJOIN을 거쳐 COMMON_RESULT에 연결한다.

REVEAL_C05_CURRENT_ERASURE_CONFIRMED는 기존 명시 문자열을 재사용한다. Branch의 Basic/Deep에서 Reveal을 지급하지 않는다. 새 WorldFlag·MemoryTag·Trust·Gold·카드를 자동 추가하지 않는다. 기존 Core 완료 payload/Memory 구조와 맞는 기록 연결을 적용 전에 별도 검증해야 한다.

## 3. 신규 ID 후보78개 — 미승인

| 종류 | 후보 | 역할 |
|---|---|---|
| ResponsibilityChoiceSet | `SET_C05_RESP` | 기존 네 책임·승인 수호자 Option 통합; 표시 정책 별도 |
| Node | `N_C05_OPEN` | 공통 OPEN |
| Node | `N_C05_RESP` | 공통 RESP |
| Node | `N_C05_COMMON_RESULT` | 공통 COMMON_RESULT |
| Node | `N_C05_REVEAL` | 공통 REVEAL |
| Node | `N_C05_COMPLETE` | 공통 COMPLETE |
| ResponsibilityChoice | `CHO_C05_RESP_MESSENGER` | MESSENGER 책임; UI A~D 순서에 의존하지 않음 |
| StyleChoiceSet | `SET_C05_MESSENGER_STYLE_TF` | MESSENGER TF |
| Operation | `OP_C05_MESSENGER_ADD_JOB` | ADD_JOB_SELECTION / JOB_MESSENGER |
| Node | `N_C05_MESSENGER_ENTER` | MESSENGER ENTER |
| Node | `N_C05_MESSENGER_ANCHOR` | MESSENGER ANCHOR |
| Node | `N_C05_MESSENGER_STYLE` | MESSENGER STYLE |
| StyleChoice | `CHO_C05_MESSENGER_STYLE_T` | MESSENGER 방식 T |
| Operation | `OP_C05_MESSENGER_STYLE_T` | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T |
| Node | `N_C05_MESSENGER_EXECUTE_T` | MESSENGER 실행 T |
| StyleChoice | `CHO_C05_MESSENGER_STYLE_F` | MESSENGER 방식 F |
| Operation | `OP_C05_MESSENGER_STYLE_F` | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F |
| Node | `N_C05_MESSENGER_EXECUTE_F` | MESSENGER 실행 F |
| Node | `N_C05_MESSENGER_RESULT_BASE` | MESSENGER 실제 BASE 결과 |
| ResultState | `RES_C05_MESSENGER_BASE` | MESSENGER BASE; 두 방식 동등 결과 |
| ResponsibilityChoice | `CHO_C05_RESP_TRADER` | TRADER 책임; UI A~D 순서에 의존하지 않음 |
| StyleChoiceSet | `SET_C05_TRADER_STYLE_EI` | TRADER EI |
| Operation | `OP_C05_TRADER_ADD_JOB` | ADD_JOB_SELECTION / JOB_TRADER |
| Node | `N_C05_TRADER_ENTER` | TRADER ENTER |
| Node | `N_C05_TRADER_ANCHOR` | TRADER ANCHOR |
| Node | `N_C05_TRADER_STYLE` | TRADER STYLE |
| StyleChoice | `CHO_C05_TRADER_STYLE_E` | TRADER 방식 E |
| Operation | `OP_C05_TRADER_STYLE_E` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E |
| Node | `N_C05_TRADER_EXECUTE_E` | TRADER 실행 E |
| StyleChoice | `CHO_C05_TRADER_STYLE_I` | TRADER 방식 I |
| Operation | `OP_C05_TRADER_STYLE_I` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I |
| Node | `N_C05_TRADER_EXECUTE_I` | TRADER 실행 I |
| Node | `N_C05_TRADER_RESULT_BASE` | TRADER 실제 BASE 결과 |
| ResultState | `RES_C05_TRADER_BASE` | TRADER BASE; 두 방식 동등 결과 |
| Node | `N_C05_TRADER_RESULT_BASIC` | TRADER 실제 BASIC 결과 |
| ResultState | `RES_C05_TRADER_BASIC` | TRADER BASIC; 두 방식 동등 결과 |
| Node | `N_C05_TRADER_RESULT_DEEP` | TRADER 실제 DEEP 결과 |
| ResultState | `RES_C05_TRADER_DEEP` | TRADER DEEP; 두 방식 동등 결과 |
| Node | `N_C05_TRADER_BASIC_GATE` | TRADER BASIC GATE |
| Node | `N_C05_TRADER_BASIC_ACTION` | TRADER BASIC ACTION |
| StatGate | `GATE_C05_TRADER_BASIC` | TRADER BASIC 추가 행동 |
| Node | `N_C05_TRADER_DEEP_GATE` | TRADER DEEP GATE |
| Node | `N_C05_TRADER_DEEP_ACTION` | TRADER DEEP ACTION |
| StatGate | `GATE_C05_TRADER_DEEP` | TRADER DEEP 추가 행동 |
| ResponsibilityChoice | `CHO_C05_RESP_PROPHET` | PROPHET 책임; UI A~D 순서에 의존하지 않음 |
| StyleChoiceSet | `SET_C05_PROPHET_STYLE_SN` | PROPHET SN |
| Operation | `OP_C05_PROPHET_ADD_JOB` | ADD_JOB_SELECTION / JOB_PROPHET |
| Node | `N_C05_PROPHET_ENTER` | PROPHET ENTER |
| Node | `N_C05_PROPHET_ANCHOR` | PROPHET ANCHOR |
| Node | `N_C05_PROPHET_STYLE` | PROPHET STYLE |
| StyleChoice | `CHO_C05_PROPHET_STYLE_S` | PROPHET 방식 S |
| Operation | `OP_C05_PROPHET_STYLE_S` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S |
| Node | `N_C05_PROPHET_EXECUTE_S` | PROPHET 실행 S |
| StyleChoice | `CHO_C05_PROPHET_STYLE_N` | PROPHET 방식 N |
| Operation | `OP_C05_PROPHET_STYLE_N` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N |
| Node | `N_C05_PROPHET_EXECUTE_N` | PROPHET 실행 N |
| Node | `N_C05_PROPHET_RESULT_BASE` | PROPHET 실제 BASE 결과 |
| ResultState | `RES_C05_PROPHET_BASE` | PROPHET BASE; 두 방식 동등 결과 |
| Node | `N_C05_PROPHET_RESULT_BASIC` | PROPHET 실제 BASIC 결과 |
| ResultState | `RES_C05_PROPHET_BASIC` | PROPHET BASIC; 두 방식 동등 결과 |
| Node | `N_C05_PROPHET_BASIC_GATE` | PROPHET BASIC GATE |
| Node | `N_C05_PROPHET_BASIC_ACTION` | PROPHET BASIC ACTION |
| StatGate | `GATE_C05_PROPHET_BASIC` | PROPHET BASIC 추가 행동 |
| ResponsibilityChoice | `CHO_C05_RESP_LEADER` | LEADER 책임; UI A~D 순서에 의존하지 않음 |
| StyleChoiceSet | `SET_C05_LEADER_STYLE_TF` | LEADER TF |
| Operation | `OP_C05_LEADER_ADD_JOB` | ADD_JOB_SELECTION / JOB_LEADER |
| Node | `N_C05_LEADER_ENTER` | LEADER ENTER |
| Node | `N_C05_LEADER_ANCHOR` | LEADER ANCHOR |
| Node | `N_C05_LEADER_STYLE` | LEADER STYLE |
| StyleChoice | `CHO_C05_LEADER_STYLE_T` | LEADER 방식 T |
| Operation | `OP_C05_LEADER_STYLE_T` | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T |
| Node | `N_C05_LEADER_EXECUTE_T` | LEADER 실행 T |
| StyleChoice | `CHO_C05_LEADER_STYLE_F` | LEADER 방식 F |
| Operation | `OP_C05_LEADER_STYLE_F` | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F |
| Node | `N_C05_LEADER_EXECUTE_F` | LEADER 실행 F |
| Node | `N_C05_LEADER_RESULT_BASE` | LEADER 실제 BASE 결과 |
| ResultState | `RES_C05_LEADER_BASE` | LEADER BASE; 두 방식 동등 결과 |
| ResultState | `RES_C05_COMPLETE` | 공통 완료 |

## 4. 바로 적용할 수 없는 이유

현재 Runtime Assets에는 C05 전체 정의가 없다. 위 후보를 승인 없이 등록하면 기존 Stable ID 규칙을 위반한다. exact 장소 연결과 전체 표시 전문은 원본을 추가 대조해야 한다. 이번 신규 후보 검토표는 임의 대사나 원문 순서 기반 A~D 이름 변경을 포함하지 않는다.

## 5. 다음 작업과 완료 기준

이 ID 목록을 채택하면 장소/표시 전문/완료 payload 근거를 먼저 회수하고 checked pack을 만든다. Compile·기본14경로·Bonus2경로·중단재개·미선택0회·선택1회·공통Reveal1회·완료복귀·C01/C02회귀를 통과한 뒤 실제 Catalog에 반영한다. 미통과 항목은 완료로 표시하지 않는다.

CURRENT Final4: https://app.notion.com/p/3ef5072731a781bb98abd83a8f836976
CURRENT Style: https://app.notion.com/p/3ef5072731a7814caf97f51dc8bf4457
CURRENT Wiring: https://app.notion.com/p/3f05072731a781919480d055c80a0b58
승인 수호자 전문: https://app.notion.com/p/3f15072731a781f4b6cffeca36a64b51