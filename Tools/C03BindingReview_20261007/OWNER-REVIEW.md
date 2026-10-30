# C03 빠진 노래 — Runtime 연결 Owner 검토

W5/W5.5 → W6 준비 · 전체5/13=38.46% · C05 6/7=85.71% 유지. 신규 ID 73개는 전부 미승인 후보이며 실행 데이터에 등록하지 않았다.

## 승인 내용과 구현 범위

| 책임 | 방법 | Basic | 결과/경로 목표 |
|---|---|---|---|
| 음유시인 | S/N | 창의16 | 2결과/4경로 |
| 전령 | S/N | 지식16 | 2결과/4경로 |
| 지도자 | E/I | 없음 | 1결과/2경로 |
| 연금술사 | E/I | 없음 | 1결과/2경로 |

합계6결과·12경로는 목표이며 아직 Unity PASS가 아니다. Deep 없음. Job은 선택한 책임만1회, Style은 확정 방법만1회. 능력 추가는 Job/Style을 늘리지 않는다.

OPEN(공통 준비) → RESP → ENTER(Job1회) → ANCHOR(실제 Trigger) → STYLE → EXECUTE(Style1회) → 능력 Gate 또는 BASE → 실제 RESULT → COMMON_RESULT → REVEAL → COMPLETE.

## 정본 보호

선택 전에 멜로디/빠진 절/서로 다른 기억/오늘 합주/새 연습 악보 번짐이 모두 드러나야 한다. 연금술사 방법은 번짐 재현과 안전한 시험 재료·도구 준비 뒤에만 표시한다. 옛 악보에는 시험 잉크를 적용하지 않는다. 옛 절을 복원하거나 원문 정답을 얻는 연출 금지. 길 한 글자만 모든 책임 공통으로 공개한다.

Reward NONE. 자동 Gold/Trust/XP/카드 없음. RHODA-CB4는 실제 C03완료·로다 참여·옛 절 미복원에 연결하며 기존 승인 문안만 사용한다. Callback 회수로 보상을 재지급하지 않는다.

## Canon Handoff Gap

CURRENT Registry에서 이벤트 EV_CORE_C03은 확인했으나 아래 연결 ID는 확인되지 않았다. REVEAL_C03_PATH_GLYPH는 Registry v6 REVIEW에 제안된 이름이며 LOCK된 것으로 취급하지 않는다. 채택을 기다린다.

장소 Stable ID와 공통 도입/공개/마무리 전문은 full script와 기존 장소 Registry를 추가 대조해야 한다. 이번 후보표는 미확인 장소를 임의 생성하지 않는다. Wiring Memory 6개는 CANDIDATE이며 실제 저장 필요/승인 전 등록하지 않는다. 원문 보존 자료는 아래 첨부 JSON을 따른다.

## 신규 ID 후보 — 승인 전

| 종류 | 후보 | 목적 |
|---|---|---|
| ResponsibilityChoiceSet | `SET_C03_RESP` | 승인된 4책임 연결 |
| Node | `N_C03_OPEN` | 공통 OPEN |
| Node | `N_C03_RESP` | 공통 RESP |
| Node | `N_C03_COMMON_RESULT` | 공통 COMMON_RESULT |
| Node | `N_C03_REVEAL` | 공통 REVEAL |
| Node | `N_C03_COMPLETE` | 공통 COMPLETE |
| ResponsibilityChoice | `CHO_C03_RESP_BARD` | 음유시인 책임 |
| StyleChoiceSet | `SET_C03_BARD_STYLE_SN` | 음유시인 방법 SN |
| Operation | `OP_C03_BARD_ADD_JOB` | ADD_JOB_SELECTION / JOB_BARD 정확히1회 |
| Node | `N_C03_BARD_ENTER` | 음유시인 ENTER |
| Node | `N_C03_BARD_ANCHOR` | 음유시인 ANCHOR |
| Node | `N_C03_BARD_STYLE` | 음유시인 STYLE |
| StyleChoice | `CHO_C03_BARD_STYLE_S` | 음유시인 STYLE_S |
| Operation | `OP_C03_BARD_STYLE_S` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회 |
| Node | `N_C03_BARD_EXECUTE_S` | 음유시인 방법 실행 S |
| StyleChoice | `CHO_C03_BARD_STYLE_N` | 음유시인 STYLE_N |
| Operation | `OP_C03_BARD_STYLE_N` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회 |
| Node | `N_C03_BARD_EXECUTE_N` | 음유시인 방법 실행 N |
| Node | `N_C03_BARD_RESULT_BASE` | 음유시인 실제 BASE 결과 |
| ResultState | `RES_C03_BARD_BASE` | 음유시인 BASE 결과 식별 |
| Node | `N_C03_BARD_RESULT_BASIC` | 음유시인 실제 BASIC 결과 |
| ResultState | `RES_C03_BARD_BASIC` | 음유시인 BASIC 결과 식별 |
| StatGate | `GATE_C03_BARD_BASIC` | CREATIVITY16 / 선택 또는 보류 |
| Node | `N_C03_BARD_BASIC_GATE` | 음유시인 Basic 조건 선택 |
| Node | `N_C03_BARD_BASIC_ACTION` | 음유시인 Basic 실행 |
| ResponsibilityChoice | `CHO_C03_RESP_MESSENGER` | 전령 책임 |
| StyleChoiceSet | `SET_C03_MESSENGER_STYLE_SN` | 전령 방법 SN |
| Operation | `OP_C03_MESSENGER_ADD_JOB` | ADD_JOB_SELECTION / JOB_MESSENGER 정확히1회 |
| Node | `N_C03_MESSENGER_ENTER` | 전령 ENTER |
| Node | `N_C03_MESSENGER_ANCHOR` | 전령 ANCHOR |
| Node | `N_C03_MESSENGER_STYLE` | 전령 STYLE |
| StyleChoice | `CHO_C03_MESSENGER_STYLE_S` | 전령 STYLE_S |
| Operation | `OP_C03_MESSENGER_STYLE_S` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회 |
| Node | `N_C03_MESSENGER_EXECUTE_S` | 전령 방법 실행 S |
| StyleChoice | `CHO_C03_MESSENGER_STYLE_N` | 전령 STYLE_N |
| Operation | `OP_C03_MESSENGER_STYLE_N` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회 |
| Node | `N_C03_MESSENGER_EXECUTE_N` | 전령 방법 실행 N |
| Node | `N_C03_MESSENGER_RESULT_BASE` | 전령 실제 BASE 결과 |
| ResultState | `RES_C03_MESSENGER_BASE` | 전령 BASE 결과 식별 |
| Node | `N_C03_MESSENGER_RESULT_BASIC` | 전령 실제 BASIC 결과 |
| ResultState | `RES_C03_MESSENGER_BASIC` | 전령 BASIC 결과 식별 |
| StatGate | `GATE_C03_MESSENGER_BASIC` | KNOWLEDGE16 / 선택 또는 보류 |
| Node | `N_C03_MESSENGER_BASIC_GATE` | 전령 Basic 조건 선택 |
| Node | `N_C03_MESSENGER_BASIC_ACTION` | 전령 Basic 실행 |
| ResponsibilityChoice | `CHO_C03_RESP_LEADER` | 지도자 책임 |
| StyleChoiceSet | `SET_C03_LEADER_STYLE_EI` | 지도자 방법 EI |
| Operation | `OP_C03_LEADER_ADD_JOB` | ADD_JOB_SELECTION / JOB_LEADER 정확히1회 |
| Node | `N_C03_LEADER_ENTER` | 지도자 ENTER |
| Node | `N_C03_LEADER_ANCHOR` | 지도자 ANCHOR |
| Node | `N_C03_LEADER_STYLE` | 지도자 STYLE |
| StyleChoice | `CHO_C03_LEADER_STYLE_E` | 지도자 STYLE_E |
| Operation | `OP_C03_LEADER_STYLE_E` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회 |
| Node | `N_C03_LEADER_EXECUTE_E` | 지도자 방법 실행 E |
| StyleChoice | `CHO_C03_LEADER_STYLE_I` | 지도자 STYLE_I |
| Operation | `OP_C03_LEADER_STYLE_I` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회 |
| Node | `N_C03_LEADER_EXECUTE_I` | 지도자 방법 실행 I |
| Node | `N_C03_LEADER_RESULT_BASE` | 지도자 실제 BASE 결과 |
| ResultState | `RES_C03_LEADER_BASE` | 지도자 BASE 결과 식별 |
| ResponsibilityChoice | `CHO_C03_RESP_ALCHEMIST` | 연금술사 책임 |
| StyleChoiceSet | `SET_C03_ALCHEMIST_STYLE_EI` | 연금술사 방법 EI |
| Operation | `OP_C03_ALCHEMIST_ADD_JOB` | ADD_JOB_SELECTION / JOB_ALCHEMIST 정확히1회 |
| Node | `N_C03_ALCHEMIST_ENTER` | 연금술사 ENTER |
| Node | `N_C03_ALCHEMIST_ANCHOR` | 연금술사 ANCHOR |
| Node | `N_C03_ALCHEMIST_STYLE` | 연금술사 STYLE |
| StyleChoice | `CHO_C03_ALCHEMIST_STYLE_E` | 연금술사 STYLE_E |
| Operation | `OP_C03_ALCHEMIST_STYLE_E` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회 |
| Node | `N_C03_ALCHEMIST_EXECUTE_E` | 연금술사 방법 실행 E |
| StyleChoice | `CHO_C03_ALCHEMIST_STYLE_I` | 연금술사 STYLE_I |
| Operation | `OP_C03_ALCHEMIST_STYLE_I` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회 |
| Node | `N_C03_ALCHEMIST_EXECUTE_I` | 연금술사 방법 실행 I |
| Node | `N_C03_ALCHEMIST_RESULT_BASE` | 연금술사 실제 BASE 결과 |
| ResultState | `RES_C03_ALCHEMIST_BASE` | 연금술사 BASE 결과 식별 |
| StoryReveal | `REVEAL_C03_PATH_GLYPH` | 길 한 글자 공통 공개; v6 REVIEW 후보 재사용 제안, 미채택 |

## 완료 기준과 다음 작업

채택 후 공통 원고·장소 확인 → 후보 pack → 정적 연결/원문 대조 → Unity12경로·Job/Style1회·Reveal1회·Save/Resume → 별도 Owner 플레이 → C04연결 후 순서대로 본편 Calendar 적용. 새 문자열은 채택 전 import하지 않는다. 기존 SaveVersion16과 live Catalog는 유지한다.

## 현재 확인한 출처 전문

responsibility-y1.json / style-y1.json / methods-y1b.json / wiring-c03.json / registry-current.json / registry-v6-review.json. CURRENT 승인 제목·상위 잠금이 적용되며 보존된 과거 REVIEW 푸터만으로 현행 원고를 미승인이라고 오판하지 않는다.