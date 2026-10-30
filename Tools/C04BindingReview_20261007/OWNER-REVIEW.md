# C04 첫눈의 손님 — Owner 연결 검토

신규70개는 전부 승인 전 후보. 코드·실행 데이터·SaveVersion16·Live Catalog 변경 없음.

## 이미 LOCK된 값

| 책임 | 방법 | 능력 추가 | 결과/경로 |
|---|---|---|---|
| 치유자 | E/I | 공감16 | 2결과/4경로 |
| 수호자 | J/P | 없음 | 1결과/2경로 |
| 상인 | J/P | 없음 | 1결과/2경로 |
| 전령 | S/N | 없음 | 1결과/2경로 |

Deep 없음. 책임을 확정할 때 Job1회, 방법확정시 Style1회, 능력추가로 추가기록 없음. 실제 책임만 결과로 남는다. Reward NONE, 자동Trust/Gold/카드 없음. 공통 경고는 능력과무관하게 모든책임에동일. 마르다 Callback은 기존승인문안·직접본범위만 후속연결한다.

## 이번 승인 요청 범위

1. 아래 실행 연결 ID68개 + 장소2개 =70개 채택. REVEAL_C04_OUTSIDER_WARNING는 v6 REVIEW 제안명을 재사용한 미승인 후보다.
2. 아래 합본31/35페이지에서 회수한 COMMON OPENING·COMMON REVEAL·COMMON CLOSING 전문을 원문 그대로 C04 구현용 정본으로 채택. Full Draft 세부대사라는명시적제한을 이번채택전에는LOCK으로승격하지않는다. 책임·방법을 재설계하지않는다.

장소는 이벤트 기본여관입구, 치유자/상인 작업과공통밤장면은여관객실로분리하는연결후보다. 수호자는입구를유지한다. 전령의외부수신자별정확한장소는원고에없으므로임의마을장소ID/동선/인물을만들지않고승인실행설명으로전달을표현한다. 실제장소변경은기존Node.sceneLocationId로데이터에기록하고공통코드에C04하드코드를넣지않는다.

## 신규 ID 후보70개 — 미등록

| 종류 | 후보 | 목적 |
|---|---|---|
| ResponsibilityChoiceSet | `SET_C04_RESP` | 승인된 4책임 연결 |
| Node | `N_C04_OPEN` | 공통 OPEN |
| Node | `N_C04_RESP` | 공통 RESP |
| Node | `N_C04_COMMON_RESULT` | 공통 COMMON_RESULT |
| Node | `N_C04_REVEAL` | 공통 REVEAL |
| Node | `N_C04_COMPLETE` | 공통 COMPLETE |
| ResponsibilityChoice | `CHO_C04_RESP_HEALER` | 치유자 책임 |
| StyleChoiceSet | `SET_C04_HEALER_STYLE_EI` | 치유자 방법 EI |
| Operation | `OP_C04_HEALER_ADD_JOB` | ADD_JOB_SELECTION / JOB_HEALER 정확히1회 |
| Node | `N_C04_HEALER_ENTER` | 치유자 ENTER |
| Node | `N_C04_HEALER_ANCHOR` | 치유자 ANCHOR |
| Node | `N_C04_HEALER_STYLE` | 치유자 STYLE |
| StyleChoice | `CHO_C04_HEALER_STYLE_E` | 치유자 STYLE_E |
| Operation | `OP_C04_HEALER_STYLE_E` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회 |
| Node | `N_C04_HEALER_EXECUTE_E` | 치유자 방법 실행 E |
| StyleChoice | `CHO_C04_HEALER_STYLE_I` | 치유자 STYLE_I |
| Operation | `OP_C04_HEALER_STYLE_I` | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회 |
| Node | `N_C04_HEALER_EXECUTE_I` | 치유자 방법 실행 I |
| Node | `N_C04_HEALER_RESULT_BASE` | 치유자 실제 BASE 결과 |
| ResultState | `RES_C04_HEALER_BASE` | 치유자 BASE 결과 식별 |
| Node | `N_C04_HEALER_RESULT_BASIC` | 치유자 실제 BASIC 결과 |
| ResultState | `RES_C04_HEALER_BASIC` | 치유자 BASIC 결과 식별 |
| StatGate | `GATE_C04_HEALER_BASIC` | EMPATHY16 / 선택 또는 보류 |
| Node | `N_C04_HEALER_BASIC_GATE` | 치유자 Basic 조건 선택 |
| Node | `N_C04_HEALER_BASIC_ACTION` | 치유자 Basic 실행 |
| ResponsibilityChoice | `CHO_C04_RESP_GUARDIAN` | 수호자 책임 |
| StyleChoiceSet | `SET_C04_GUARDIAN_STYLE_JP` | 수호자 방법 JP |
| Operation | `OP_C04_GUARDIAN_ADD_JOB` | ADD_JOB_SELECTION / JOB_GUARDIAN 정확히1회 |
| Node | `N_C04_GUARDIAN_ENTER` | 수호자 ENTER |
| Node | `N_C04_GUARDIAN_ANCHOR` | 수호자 ANCHOR |
| Node | `N_C04_GUARDIAN_STYLE` | 수호자 STYLE |
| StyleChoice | `CHO_C04_GUARDIAN_STYLE_J` | 수호자 STYLE_J |
| Operation | `OP_C04_GUARDIAN_STYLE_J` | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J 정확히1회 |
| Node | `N_C04_GUARDIAN_EXECUTE_J` | 수호자 방법 실행 J |
| StyleChoice | `CHO_C04_GUARDIAN_STYLE_P` | 수호자 STYLE_P |
| Operation | `OP_C04_GUARDIAN_STYLE_P` | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P 정확히1회 |
| Node | `N_C04_GUARDIAN_EXECUTE_P` | 수호자 방법 실행 P |
| Node | `N_C04_GUARDIAN_RESULT_BASE` | 수호자 실제 BASE 결과 |
| ResultState | `RES_C04_GUARDIAN_BASE` | 수호자 BASE 결과 식별 |
| ResponsibilityChoice | `CHO_C04_RESP_TRADER` | 상인 책임 |
| StyleChoiceSet | `SET_C04_TRADER_STYLE_JP` | 상인 방법 JP |
| Operation | `OP_C04_TRADER_ADD_JOB` | ADD_JOB_SELECTION / JOB_TRADER 정확히1회 |
| Node | `N_C04_TRADER_ENTER` | 상인 ENTER |
| Node | `N_C04_TRADER_ANCHOR` | 상인 ANCHOR |
| Node | `N_C04_TRADER_STYLE` | 상인 STYLE |
| StyleChoice | `CHO_C04_TRADER_STYLE_J` | 상인 STYLE_J |
| Operation | `OP_C04_TRADER_STYLE_J` | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J 정확히1회 |
| Node | `N_C04_TRADER_EXECUTE_J` | 상인 방법 실행 J |
| StyleChoice | `CHO_C04_TRADER_STYLE_P` | 상인 STYLE_P |
| Operation | `OP_C04_TRADER_STYLE_P` | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P 정확히1회 |
| Node | `N_C04_TRADER_EXECUTE_P` | 상인 방법 실행 P |
| Node | `N_C04_TRADER_RESULT_BASE` | 상인 실제 BASE 결과 |
| ResultState | `RES_C04_TRADER_BASE` | 상인 BASE 결과 식별 |
| ResponsibilityChoice | `CHO_C04_RESP_MESSENGER` | 전령 책임 |
| StyleChoiceSet | `SET_C04_MESSENGER_STYLE_SN` | 전령 방법 SN |
| Operation | `OP_C04_MESSENGER_ADD_JOB` | ADD_JOB_SELECTION / JOB_MESSENGER 정확히1회 |
| Node | `N_C04_MESSENGER_ENTER` | 전령 ENTER |
| Node | `N_C04_MESSENGER_ANCHOR` | 전령 ANCHOR |
| Node | `N_C04_MESSENGER_STYLE` | 전령 STYLE |
| StyleChoice | `CHO_C04_MESSENGER_STYLE_S` | 전령 STYLE_S |
| Operation | `OP_C04_MESSENGER_STYLE_S` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회 |
| Node | `N_C04_MESSENGER_EXECUTE_S` | 전령 방법 실행 S |
| StyleChoice | `CHO_C04_MESSENGER_STYLE_N` | 전령 STYLE_N |
| Operation | `OP_C04_MESSENGER_STYLE_N` | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회 |
| Node | `N_C04_MESSENGER_EXECUTE_N` | 전령 방법 실행 N |
| Node | `N_C04_MESSENGER_RESULT_BASE` | 전령 실제 BASE 결과 |
| ResultState | `RES_C04_MESSENGER_BASE` | 전령 BASE 결과 식별 |
| StoryReveal | `REVEAL_C04_OUTSIDER_WARNING` | 외지 노인 공통 경고; v6 REVIEW 후보 재사용 제안, 미채택 |
| Location | `LOC_INN_ENTRANCE` | 여관 입구 |
| Location | `LOC_INN_GUEST_ROOM` | 여관 객실 |

## 승인된 책임·방법 문구 전문

### 치유자
춥고 지친 손님에게 먹을 것과 쉴 자리를 마련하고, 다시 움직일 수 있는 상태인지 살펴야 한다.
### 수호자
여관 입구의 얼음과 물기를 정리하고, 젖은 짐과 손님의 이동 자리를 나눠 더 다치지 않게 해야 한다.
### 상인
한정된 이불·땔감·음식을 밤사이 끊기지 않도록 필요한 양으로 나눠 준비해야 한다.
### 전령
길이 막힌 사실과 손님이 머문다는 소식을, 마을에서 기다리는 사람에게 정확히 전해야 한다.
### 치유자 E/I
A. 손님에게 바로 상태를 물으며, 반응에 맞춰 다음 돌봄을 정한다.
B. 표정·호흡·움직임을 먼저 살핀 뒤, 필요한 것만 물어 다음 돌봄을 정한다.
### 수호자 J/P
A. 입구·짐·이동 구역을 먼저 나눠, 정한 범위 안에서 지킨다.
B. 지금 필요한 경계만 먼저 만들고, 사람과 눈의 움직임에 맞춰 범위를 바꾼다.
### 상인 J/P
A. 밤까지 필요한 양을 먼저 나누고, 정한 시점마다 재고를 확인한다.
B. 지금 가장 필요한 몫부터 내주고, 남은 양을 볼 때마다 다음 배분을 정한다.
### 전령 S/N
A. 길 상태·머무는 곳·다음 확인 시간을 항목별로 그대로 정리해 전한다.
B. 누가 누구를 기다리는지 연결을 따라, 서로 필요한 소식을 묶어 전한다.

## 공통 장면 원문 — 이번 채택 요청 대상

### 합본 물리페이지 31
연출 첫눈이 점점 굵어진다. 플레이어가 마지막 장작 묶음을 안으로 옮기는 동안 젖은 짐을 든 여행자들이 여관 입구로
들어온다.
 여관 주인 “이거 한 묶음만 더 안쪽으로 옮겨줘.”
연출 문을 열 때마다 녹은 눈과 물기가 바닥에 번진다. 드보라는 유난히 지친 손님 한 사람을 먼저 앉힌다.
 드보라 “여기 앉으세요. 손부터 좀 녹이고요.”
여관 주인 “길이 이 정도면 오늘은 다들 여기서 자야겠네.”
연출 입구의 미끄럼·젖은 짐, 추위와 피로, 제한된 이불·땔감·음식, 마을에서 기다리는 사람에게 전할 소식이 한꺼번에
드러난다.
### 합본 물리페이지 35
연출 늦은 밤, 외지 노인 손님이 창밖 광장 쪽을 보다가 말한다.
 외지 노인 “아까 광장에 이름 하나 비어 있는 자리 있더군.”
외지 노인 “너희가 들은 이야기만 있는 건 아닐 거다.”
연출 노인은 더 자세한 설명을 하지 않는다. 어느 Branch도 이 암시를 독점하지 않는다.
COMMON CLOSING · 사건 마무리
 여관 주인 “오늘은 여기까지. 아침에 길부터 다시 보자.”
연출 창밖에 첫눈이 쌓이고 여관 안의 생활 소리가 잦아든다.

## 참고 전문 보존

### C04 Method 원문 전문
 《첫눈의 손님》
## 5. 치유자 — E/I
**Trigger:** 물·온기·마른 자리의 공통 돌봄 뒤 첫 상태 재확인 시점.
### A — 손님에게 바로 상태를 물으며 다음 돌봄을 정한다
- **Immediate Action:** 플레이어가 손님 곁에 앉아 춥거나 어지러운지, 움직일 수 있는지 짧게 묻는다.
- **Execution:** 답변에 따라 물·담요·휴식 위치 조정 → 잠시 뒤 다시 한 가지 상태 확인.
- **Response:** 손님이 “조금 나아졌지만 아직 쉬고 싶다”처럼 현재 상태를 말한다.
- **Basic Success:** 무리해 다시 길을 나서지 않고 회복 상태에 맞는 휴식 계획이 정해진다.
- **Residue:** 손님 곁에 필요한 물·담요만 남고 불필요한 물건은 정리된다.
### B — 표정·호흡·움직임을 먼저 보고 필요한 것만 묻는다
- **Immediate Action:** 플레이어가 말을 걸기 전 손님의 손 움직임·호흡·일어설 때 균형을 짧게 살핀다.
- **Execution:** 눈에 보이는 변화 확인 → 필요한 한두 질문만 함 → 그 결과로 휴식·물·이동 여부 조정.
- **Response:** 손님은 길게 설명하지 않아도 필요한 질문에만 답하고 다시 쉰다.
- **Basic Success:** A와 동일.
- **Guard:** 관찰만으로 상태를 진단하거나 의학적 확정 금지.
## 6. 수호자 — J/P
**Trigger:** 입구를 한번 정리한 뒤에도 사람·짐·눈이 계속 움직임.
### A — 입구·짐·이동 구역을 먼저 나눈다
- **Immediate Action:** 플레이어가 문 안쪽부터 ‘젖은 짐 자리 / 사람 통로 / 미끄러운 곳’ 세 구역을 먼저 만든다.
- **Execution:** 짐 이동 → 통로 확보 → 얼음·물기 표시 → 정한 범위 유지.
- **Response:** 여관 주인이나 손님이 짐을 놓을 자리를 바로 이해하고 통로를 비운다.
- **Basic Success:** 추가로 미끄러지거나 짐에 걸리는 사고 없이 입구가 유지된다.
- **Residue:** 세 구역 경계가 한눈에 보인다.
### B — 필요한 경계부터 만들고 움직임에 맞춰 바꾼다
- **Immediate Action:** 가장 미끄러운 문턱과 현재 들어오는 사람 사이에 먼저 짧은 경계를 만든다.
- **Execution:** 첫 짐 도착에 맞춰 짐 자리 추가 → 녹은 눈이 번지면 통로 경계 이동 → 필요 없어진 표시 제거.
- **Response:** 사람과 짐이 들어오는 흐름이 바뀔 때마다 경계도 같이 옮겨진다.
- **Basic Success:** A와 동일.
- **Guard:** P가 임시방편으로 보이지 않게 최종적으로 안전한 통로가 남는다.
## 7. 상인 — J/P
**Trigger:** 손님 수·재고·밤 시간·다음 조달 시점이 모두 확인됨.
### A — 밤까지 필요한 양을 먼저 나누고 정한 시점마다 확인한다
- **Immediate Action:** 플레이어가 이불·땔감·음식을 밤 시간대별 최소량으로 나눈다.
- **Execution:** 저녁 몫 배분 → 한밤 확인 몫 따로 둠 → 아침 전 마지막 몫 표시.
- **Response:** 여관 주인은 “이건 밤 확인 때 열면 되겠네.”라고 배분 시점만 확인.
- **Basic Success:** 밤사이 필수 물자가 끊기지 않고 다음 조달까지 이어진다.
- **Residue:** 시간대별 묶음이 남는다.
### B — 지금 가장 필요한 몫부터 내주고 남은 양을 볼 때마다 다음 배분을 정한다
- **Immediate Action:** 가장 젖고 추운 손님에게 필요한 이불·따뜻한 음식부터 먼저 낸다.
- **Execution:** 첫 사용 뒤 남은 재고 확인 → 다음 필요가 생길 때 재배분 → 한밤 잔량을 보고 마지막 몫 조정.
- **Response:** 여관 주인은 현재 남은 수량을 함께 세어 다음 배분 가능량을 확인.
- **Basic Success:** A와 동일.
- **Guard:** B만 더 인간적이고 A는 냉정하다는 인상 금지. A도 같은 필수량을 모두 보장.
## 8. 전령 — S/N
**Trigger:** 길 상태·여관 체류 결정·수신 대상이 정리됨.
### A — 길 상태·머무는 곳·다음 확인 시간을 항목별로 정리한다
- **Immediate Action:** 플레이어가 ‘길 / 숙박 / 다음 확인’ 세 항목으로 짧은 전달문을 만든다.
- **Execution:** 수신자마다 같은 세 항목 전달 → 확인 질문 받음 → 누락 없이 반복.
- **Response:** 수신자는 “오늘은 여관에 있고 길은 내일 다시 확인하는 거지?”라고 되짚는다.
- **Basic Success:** 기다리는 사람들이 현재 위치와 다음 확인 시점을 정확히 안다.
- **Residue:** 세 항목이 같은 형식으로 여러 수신자에게 남는다.
### B — 누가 누구를 기다리는지 연결을 따라 필요한 소식을 묶는다
- **Immediate Action:** 플레이어가 손님별로 기다리는 사람·마부·다음 목적지를 연결해 본다.
- **Execution:** 같은 사람을 기다리는 두 수신자 메시지 묶음 → 체류 사실과 길 상태를 연결해서 전달 → 다음 확인 시점까지 덧붙임.
- **Response:** 수신자는 자신과 관계된 소식의 연결을 이해하고 불필요하게 여관으로 이동하지 않는다.
- **Basic Success:** A와 동일한 사실 총량·정확도.
- **Guard:** N이 추론으로 새로운 가족관계·약속을 만들어내지 않는다. 이미 확인된 연결만 사용.
# Y1B QA
- C03 CONTENT LOCK의 ‘원문 미복원 / 길 한 글자 공통 공개 / 필수 정보 공통’ 유지.
- C03 연금술사 Method는 번짐 Preflight 이후에만 등장.
- C04는 Method Layer만 REVIEW이며 전체 대사 승인으로 확대하지 않음.
- 8/8 Responsibility에서 A/B Immediate Action 차이 존재.
- 16/16 Basic Success 동등.
- Reveal·Reward·Trust·Memory 비대칭 0.
- Stat 접근 비대칭 0.
- Job Shift 0 / Moral Split 0.

### C04 Wiring 원문 전문

# C04 Result / Reward / Memory / Callback Wiring v0.1 REVIEW
<callout icon="❄️" color="yellow_bg">
	C04의 Method Layer는 LOCKED이지만 세부 전체 대본은 통합 Full Draft 기반인 부분이 남아 있다.
	따라서 Phase 5에서는 **현재 잠긴 Responsibility/Method/Basic + 공통 Reveal 의미**를 Wiring하고, 미승인 세부 대사를 새로 잠그지 않는다.
</callout>
# 1. Common Result
모든 Branch 공통:
- 폭설 때문에 당장 길을 나설 수 없는 손님들은 여관에서 밤을 보낸다.
- 아무도 무리하게 막힌 길로 다시 나서지 않는다.
- 마르다는 여관 운영을 계속 이어받는다.
- 아침에 길 상태를 다시 확인할 여지가 남는다.
Branch별로 바뀐 세부 World State는 다르지만 **‘오늘 밤 안전하게 머문다’는 공통 상태**로 합류한다.
# 2. Responsibility Result
## 치유자
- BASE: 손님이 현재 회복 상태에 맞는 휴식/추가 휴식을 스스로 결정.
- BASIC 공감16: 불안 때문에 자꾸 일어나던 손님이 설명·호흡/말 속도에 맞춘 도움 뒤 스스로 쉬는 상태.
- DEEP 없음.
- Residue: 필요한 물·담요·휴식 자리.
## 수호자
- BASE: 여관 입구의 사람 통로 / 젖은 짐 / 미끄러운 구역이 구분되어 추가 사고 없이 유지.
- Stat/Deep 없음.
- Residue: 실제 통행에 맞춘 안전 구역.
## 상인
- BASE: 이불·땔감·음식이 밤사이 끊기지 않도록 배분되고 다음 조달/아침 인계까지 이어짐.
- Stat/Deep 없음.
- Residue: 시간대/현재 필요에 맞춘 필수 자원 배분 상태.
## 전령
- BASE: 길이 막힘 / 손님이 여관에 머묾 / 다음 확인 시점이 기다리는 사람에게 정확히 전달.
- Stat/Deep 없음.
- Residue: 수신자가 손님이 사라졌다고 오해하거나 여관으로 불필요하게 이동하지 않음.
# 3. Result State
- HEALER_BASE / HEALER_BASIC
- GUARDIAN_BASE
- TRADER_BASE
- MESSENGER_BASE
- COMPLETE
선택하지 않은 세 Responsibility까지 완료로 쓰지 않는다.
# 4. Common Story Reveal
통합 Full Draft의 공통 장면 의미를 유지:
밤이 깊은 뒤 외지 노인이 광장의 빈 이름 자리를 언급하고,
**“너희가 들은 이야기만 있는 건 아닐 거다”**는 취지의 말을 남긴다.
Wiring:
- Branch 공통 Reconvergence 이후.
- Stat과 무관.
- Y1 끝까지 지워진 이름이 문제 인물이라는 기본 전제를 뒤집지는 않음.
- 그 이상 옛 원정 이야기 전모·실제 정체 공개 금지.
Stable Reveal ID는 Runtime Registry 대조 후 확정.
# 5. Event Memory
공통 History 후보:
- MEM_C04_FIRST_SNOW_GUESTS
- MEM_C04_OUTSIDER_WARNING
Branch History 후보:
- MEM_C04_RESP_HEALER
- MEM_C04_RESP_GUARDIAN
- MEM_C04_RESP_TRADER
- MEM_C04_RESP_MESSENGER
Stable ID는 CANDIDATE.
실제 Responsibility 하나만 저장.
# 6. Reward Policy
**RewardPolicy = NONE.**
근거:
- 긴급 숙박·생활 대응 사건에 별도 품삯/아이템을 새로 붙일 승인 근거가 없음.
- 외지 노인의 Common Reveal이 사건의 서사적 후속 기능을 이미 수행.
- 높은 공감16에 관계/보상 우위 금지.
# 7. Core Memory Card Opportunity
**CORE_MEMORY_C04 = CANDIDATE / autoCapture=false.**
가능한 Memory Beat는 별도 Gate에서 검토:
- 첫눈에 발이 묶인 사람들과 밤을 넘긴 경험.
- 실제 맡은 생활 책임.
- 외지 노인의 한마디.
다만 필수 Story Reveal을 카드 보유 조건으로 바꾸지 않는다.
# 8. Callback
## Martha C04 Memory Callback
현재 승인 NPC 원문에는:
- **C04 실제 완료**
- **마르다 현장 참여**
- **폭설 손님 공통사실**
을 조건으로 한 ‘첫눈 뒤의 문가’ 기억 연결이 존재한다.
Phase 5 판정:
**MARTHA_C04_CALLBACK = EXISTING APPROVED SOURCE / DETAIL INTEGRATION REQUIRED.**
연결 범위:
- 첫눈에 손님들이 묶였던 공통 상황.
- 마르다가 직접 본 현재 생활 상태.
- 실제 선택 Branch 세부는 마르다가 직접 보았거나 인계받은 범위에서만.
금지:
- 마르다가 전령의 외부 전달 내용을 직접 들었다고 자동 가정.
- 치유자 공감16을 ‘더 따뜻했다’고 관계 보상.
- 외지 노인의 말을 사적 관계 Callback에서 과도하게 반복.
## Public Callback
필요 시 마을 사람은 ‘첫눈에 손님들이 여관에 묶였던 날’ 정도의 공적 사실을 회수할 수 있다.
Branch/Stat 세부는 모르면 말하지 않는다.
# 9. Relationship / Trust
- Auto Familiarity: 0 신규 정의.
- Auto Trust: 0.
- Trust Evidence: 0 신규 정의.
- C04 완료는 Memory/Callback의 원인일 수 있지만 Stage 상승 자체를 의미하지 않는다.
# 10. Runtime Operation Sketch
- SET_EVENT_RESULT — 실제 Branch/Basic depth.
- SET_MEMORY_TAG — 공통 C04 History 후보.
- SET_MEMORY_TAG / NPC_MEMORY — 실제 Branch/마르다 지식 범위 후보.
- SET_STORY_REVEAL — 외지 노인 공통 경고.
- WRITE_HISTORY_LOG — Responsibility / Style / StatDepth.
- ADD_REWARD — 없음.
- ADD_TRUST_EVIDENCE — 없음.
# 11. Audit
- Common Reveal branch 독점: 0.
- 공감16 관계 보상 우위: 0.
- 미선택 Branch 완료 기록: 0.
- Auto Card: 0.
- Auto Trust: 0.
- 새 C04 Callback 대사 발명: 0 — 기존 승인 원문 연결.
- C04 세부 미승인 원고를 Phase 5에서 CONTENT LOCK으로 승격: 0.
**C04 Wiring v0.1 — INTERNAL PASS / OWNER REVIEW.**


## 다음 구현·검증

채택 후35미만노드후보pack조립→원문/화자/장소대조→정적10경로와오류주입→Unity선택1회/공통Reveal1회/공감15·16경계/자발적보류/저장재개→C01C02C03회귀→Owner별도플레이. 그후C03C04C05본편Calendar진입·복귀를시간순연결한다.

W5/W5.5→W6준비 · 전체5/13=38.46% · C056/7=85.71% 유지. C03는Owner가이어하기정상확인. C04의10경로는아직목표이며Unity PASS가아니다.