# C02 후보 연결·Operation·선택 문구 전문

ContentSchema2·ContentVersion2·Save14. 41Node·Job4+Style8+Memory1 Operation·6payload. 신규 영구 ID는 Owner 채택 N_C02_C_CLASSIFY1개만이다.

## 책임·방법

| Branch | Job | Axis |
| --- | --- | --- |
| A | JOB_ARTISAN | AXIS_JP |
| B | JOB_LEADER | AXIS_TF |
| C | JOB_TRADER | AXIS_EI |
| D | JOB_MESSENGER | AXIS_JP |

## 승인 선택 문구16개

| 기존 표시 참조 | 승인 원문 |
| --- | --- |
| CHO_C02_RESP_A | 흔들리는 선반을 고정시켜 다시 물건을 놓아 쓸 수 있게 해야 한다. |
| CHO_C02_RESP_B | 상자를 나를 사람과 받을 사람, 정리할 사람의 몫을 나눠 작업이 막히지 않게 해야 한다. |
| CHO_C02_RESP_C | 새 물자가 들어오자마자 이어지도록 받을 자리와 곧 쓸 묶음을 정해야 한다. |
| CHO_C02_RESP_D | 바뀐 물건 위치를 적어, 오후에 일을 이어받는 사람이 바로 찾을 수 있게 전해야 한다. |
| CHO_C02_A_STYLE_J | 손볼 순서를 먼저 정하고, 고정점을 차례로 조인다. |
| CHO_C02_A_STYLE_P | 가장 크게 흔들리는 곳부터 잡고, 반응을 보며 다음 고정점을 정한다. |
| CHO_C02_B_STYLE_T | 나르기, 받기, 정리 중 막히는 역할부터 찾아 사람을 붙인다. |
| CHO_C02_B_STYLE_F | 같은 일을 끝내되, 각 사람이 지금 감당하기 쉬운 몫과 부담을 보고 나눈다. |
| CHO_C02_C_STYLE_E | 곧 쓸 물건을 사용하는 사람들과 상자를 하나씩 열어보며, 바로 쓸 묶음과 보관 묶음을 그 자리에서 나눈다. |
| CHO_C02_C_STYLE_I | 입고표와 사용 계획으로 먼저 묶음을 가른 뒤, 애매한 상자만 사용하는 사람에게 가져가 확인한다. |
| CHO_C02_D_STYLE_J | 인계할 위치와 주의점을 먼저 순서대로 정리해 한 번에 넘긴다. |
| CHO_C02_D_STYLE_P | 다음 작업자가 먼저 묻는 곳부터 알려주고, 질문에 따라 필요한 정보를 이어준다. |
| GATE_C02_A_CRAFT_BASIC | 가운데 선반판을 손상 없이 풀어 기존 한 칸 위 받침홈에 안정적으로 맞춘다. |
| N_C02_A_RESULT_BASE | 지금 상태로 작업을 마무리한다. |
| GATE_C02_A_CRAFT_DEEP | 선반 칸 높이를 쉽게 바꿔 쓸 수 있도록 기존 홈과 판 맞물림을 손질한다. |
| N_C02_A_RESULT_BASIC | 지금 만든 상태로 마무리한다. |

## 실행 Operation13개

| ID | Type | Key | Source Choice |
| --- | --- | --- | --- |
| OP_C02_A_ADD_JOB | ADD_JOB_SELECTION | JOB_ARTISAN | CHO_C02_RESP_A |
| OP_C02_B_ADD_JOB_LEADER | ADD_JOB_SELECTION | JOB_LEADER | CHO_C02_RESP_B |
| OP_C02_C_ADD_JOB | ADD_JOB_SELECTION | JOB_TRADER | CHO_C02_RESP_C |
| OP_C02_D_ADD_JOB_MESSENGER | ADD_JOB_SELECTION | JOB_MESSENGER | CHO_C02_RESP_D |
| OP_C02_A_STYLE_J | ADD_STYLE_OBSERVATION | AXIS_JP | CHO_C02_A_STYLE_J |
| OP_C02_A_STYLE_P | ADD_STYLE_OBSERVATION | AXIS_JP | CHO_C02_A_STYLE_P |
| OP_C02_B_STYLE_T | ADD_STYLE_OBSERVATION | AXIS_TF | CHO_C02_B_STYLE_T |
| OP_C02_B_STYLE_F | ADD_STYLE_OBSERVATION | AXIS_TF | CHO_C02_B_STYLE_F |
| OP_C02_C_STYLE_E | ADD_STYLE_OBSERVATION | AXIS_EI | CHO_C02_C_STYLE_E |
| OP_C02_C_STYLE_I | ADD_STYLE_OBSERVATION | AXIS_EI | CHO_C02_C_STYLE_I |
| OP_C02_D_STYLE_J | ADD_STYLE_OBSERVATION | AXIS_JP | CHO_C02_D_STYLE_J |
| OP_C02_D_STYLE_P | ADD_STYLE_OBSERVATION | AXIS_JP | CHO_C02_D_STYLE_P |
| OP_C02_SET_NAMED_ZONE_COMPLETED | SET_MEMORY_TAG | MEM_C02_NAMED_ZONE_COMPLETED |  |

OP_C02_WRITE_EVENT_MEMORY는 별도 실행 Operation이 아니라 완료 transaction의 승인 provenance다. common setter는 COMPLETE99에서만 실행한다.

## Node41 연결표

| Node | Type | 다음 | ChoiceSet / Gate | Node Operation |
| --- | --- | --- | --- | --- |
| N_C02_OPEN_00 | SCENE | N_C02_ASSIGN_01 |  |  |
| N_C02_ASSIGN_01 | SCENE | N_C02_STATE_02 |  |  |
| N_C02_STATE_02 | SCENE | N_C02_VISUAL_SEED_03 |  |  |
| N_C02_VISUAL_SEED_03 | SCENE | N_C02_RESP_04 |  |  |
| N_C02_RESP_04 | RESPONSIBILITY_CHOICE |  | SET_C02_RESP |  |
| N_C02_A_ENTER | SCENE | N_C02_A_STYLE |  | OP_C02_A_ADD_JOB |
| N_C02_B_ENTER | SCENE | N_C02_B_TEAM_SETUP |  | OP_C02_B_ADD_JOB_LEADER |
| N_C02_C_ENTER | SCENE | N_C02_C_PREP_AM |  | OP_C02_C_ADD_JOB |
| N_C02_D_ENTER | SCENE | N_C02_D_TEMP_NOTE_AM |  | OP_C02_D_ADD_JOB_MESSENGER |
| N_C02_A_STYLE | STYLE_CHOICE |  | SET_C02_A_STYLE_JP |  |
| N_C02_B_STYLE | STYLE_CHOICE |  | SET_C02_B_STYLE_TF |  |
| N_C02_C_STYLE | STYLE_CHOICE |  | SET_C02_C_STYLE_EI |  |
| N_C02_D_STYLE | STYLE_CHOICE |  | SET_C02_D_STYLE_JP |  |
| N_C02_A_PREP_J | SCENE | N_C02_A_REPAIR_BASE |  |  |
| N_C02_A_PREP_P | SCENE | N_C02_A_REPAIR_BASE |  |  |
| N_C02_A_REPAIR_BASE | SCENE | N_C02_A_CRAFT16_GATE |  |  |
| N_C02_A_CRAFT16_GATE | STAT_GATE_BASIC |  | GATE_C02_A_CRAFT_BASIC |  |
| N_C02_A_CRAFT16_ACTION | STAT_ACTION_BASIC | N_C02_A_CRAFT28_GATE |  |  |
| N_C02_A_CRAFT28_GATE | STAT_GATE_DEEP |  | GATE_C02_A_CRAFT_DEEP |  |
| N_C02_A_CRAFT28_ACTION | STAT_ACTION_DEEP | N_C02_A_RESULT_DEEP |  |  |
| N_C02_A_RESULT_BASE | RESULT | N_C02_PM_ARRIVAL_80 |  |  |
| N_C02_A_RESULT_BASIC | RESULT | N_C02_PM_ARRIVAL_80 |  |  |
| N_C02_A_RESULT_DEEP | RESULT | N_C02_PM_ARRIVAL_80 |  |  |
| N_C02_B_TEAM_SETUP | SCENE | N_C02_B_STYLE |  |  |
| N_C02_B_COORDINATE | SCENE | N_C02_B_RESULT |  |  |
| N_C02_B_RESULT | RESULT | N_C02_PM_ARRIVAL_80 |  |  |
| N_C02_C_PREP_AM | SCENE | N_C02_C_PM_ARRIVAL |  |  |
| N_C02_C_PM_ARRIVAL | SCENE | N_C02_C_STYLE |  |  |
| N_C02_C_CLASSIFY | SCENE | N_C02_C_RESULT |  |  |
| N_C02_C_RESULT | RESULT | N_C02_CLOSE_90 |  |  |
| N_C02_D_TEMP_NOTE_AM | SCENE | N_C02_D_PM_ARRIVAL |  |  |
| N_C02_D_PM_ARRIVAL | SCENE | N_C02_D_FINAL_PLACEMENT |  |  |
| N_C02_D_FINAL_PLACEMENT | SCENE | N_C02_D_STYLE |  |  |
| N_C02_D_RECORD_J | SCENE | N_C02_D_COMPARE |  |  |
| N_C02_D_RECORD_P | SCENE | N_C02_D_COMPARE |  |  |
| N_C02_D_COMPARE | SCENE | N_C02_D_HANDOFF |  |  |
| N_C02_D_HANDOFF | SCENE | N_C02_D_RESULT |  |  |
| N_C02_D_RESULT | RESULT | N_C02_CLOSE_90 |  |  |
| N_C02_PM_ARRIVAL_80 | SCENE | N_C02_CLOSE_90 |  |  |
| N_C02_CLOSE_90 | RECONVERGE | N_C02_COMPLETE_99 |  |  |
| N_C02_COMPLETE_99 | COMPLETE |  |  | OP_C02_SET_NAMED_ZONE_COMPLETED |

## 승인 능력 Gate2개

| Gate | Stage | Stat | 요구 | 실제 행동 | 건너뛰기/잠금 다음 |
| --- | --- | --- | --- | --- | --- |
| GATE_C02_A_CRAFT_BASIC | BASIC | STAT_CRAFT | 16 | N_C02_A_CRAFT16_ACTION | N_C02_A_RESULT_BASE |
| GATE_C02_A_CRAFT_DEEP | DEEP | STAT_CRAFT | 28 | N_C02_A_CRAFT28_ACTION | N_C02_A_RESULT_BASIC |

원고208문장과 조건/출처 및 충돌60구간 전문은 이전 준비 보고의 원고 전체 페이지에 보존한다. 후보33 SourceNode block·39variant는 그 원문을 참조하며 화자와 선택 조건을 그대로 유지한다.
