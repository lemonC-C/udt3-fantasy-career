# C05 정본 연결 · Owner ID 채택 확인 — 2026-10-07

## 현재 단계

W5/W5.5. 전체 W0–W4 완료, 5/13단계=38.46%. C05 4/7항목 완료=57.14%, 5번 원고·장소·완료 연결 진행 중. 단계 수의 비율이며 출시까지의 실제 작업량 비율은 아니다.

## 이번에 확정한 범위

직전 검토표의 신규 ID78개를 Owner 후속 진행 승인으로 채택한다. 기존 수호자27개를 합치면105개다. 이는 ID 채택이며 Production Import, F 수치 정책 활성화, Unity PASS 또는 새 대사 승인이 아니다. 기존 REVIEW 원본은 수정하지 않고 adoption78.json에 승인 시점과 범위를 분리 기록한다.

## 정본 원고와 능력 연결

- PDF 206페이지의 파일 SHA256과 사용한12페이지 원문 SHA256을 보존했다. 물리36·40페이지를 이미지로 확인하여 공통 주인공 발화와 Reveal·마무리를 대조했다.
- 책임4개·방법8개는 CURRENT Notion Final4/Style 원문을 우선한다. PDF의 쉼표와 Notion의 가운데점 차이는 원문 재작성 사유로 삼지 않는다.
- 전령은 NO STAT. 옛 지식30 조건을 되살리지 않는다. 지도자도 NO STAT.
- 상인은 첫 출고 성공 뒤 직감30으로 별도 예비 묶음, 해당 Basic을 실제 수행한 뒤 직감42로 우선 운송편을 지정한다. 기존 STAT_INTUITION을 사용한다.
- 예언자는 기본 범위 판단 뒤 관찰30으로 한 묶음을 추가 격리한다. 기존 STAT_OBSERVATION을 사용하며 Deep은 없다.
- PDF 물리151페이지의 Basic 대안 원문: ‘지금 상태로 작업을 마무리한다.’
- Deep 대안은 현재 Deep Notion의 ‘예비 묶음만 준비한 상태로 마무리한다.’를 우선한다. PDF의 ‘지금 만든 상태로 마무리한다.’는 비교 이력으로 보존한다.
- 수호자 재합류 대상 N_C05_COMMON_RESULT는 이번78개에 포함되어 채택되었다. 장소 미결정 상태에서는 Runtime 준비 완료로 판정하지 않는다.
- Reward NONE. 별도 보상·Trust·카드·새 Memory Tag를 추가하지 않는다.

## Canon Handoff Gap · 장소 ID

장소 의미는 ‘공동창고 출고 구역’으로 확인했다. 현재 Registry·Location Bible·Production Matrix 및 프로젝트 검색 범위에서 이에 해당하는 LOCKED 장소 ID를 찾지 못했다. 기존 LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03은 C02의 다른 구역이므로 대용하지 않는다.

Owner 검토 후보: LOC_COMMON_WAREHOUSE_DISPATCH — 공동창고 출고 구역. CANDIDATE_NOT_OWNER_ADOPTED. 이번78개 승인 범위 밖이며 Production이나 Registry에 등록하지 않는다. Owner 채택 후 실제 그래프와 장면 위치 연결을 완성한다.

## 검증 결과와 한계

ID78+27 중복0, 승인 상태·PDF 추출 원문 해시·Production1013개 해시·SaveVersion16 유지 검사를 통과했다. 이것은 자료·승인 범위 검증이다. 전체 C05 그래프/16경로/Unity 실행/Save Resume는 아직 수행하지 않았다.

## 다음 작업

장소 ID 채택 → 원문 presentation/full graph 연결 → 책임별 JobEvidence1회 및 Style 기록 → 16경로·Resume → 생활 진입/복귀와 C01/C02 회귀검사 → Owner 플레이. F 출현 문턱·Window·Whitelist는 별도 REVIEW로 유지한다.

## 채택된 ID78개 전문

- SET_C05_RESP — ResponsibilityChoiceSet — 기존 네 책임·승인 수호자 Option 통합; 표시 정책 별도
- N_C05_OPEN — Node — 공통 OPEN
- N_C05_RESP — Node — 공통 RESP
- N_C05_COMMON_RESULT — Node — 공통 COMMON_RESULT
- N_C05_REVEAL — Node — 공통 REVEAL
- N_C05_COMPLETE — Node — 공통 COMPLETE
- CHO_C05_RESP_MESSENGER — ResponsibilityChoice — MESSENGER 책임; UI A~D 순서에 의존하지 않음
- SET_C05_MESSENGER_STYLE_TF — StyleChoiceSet — MESSENGER TF
- OP_C05_MESSENGER_ADD_JOB — Operation — ADD_JOB_SELECTION / JOB_MESSENGER
- N_C05_MESSENGER_ENTER — Node — MESSENGER ENTER
- N_C05_MESSENGER_ANCHOR — Node — MESSENGER ANCHOR
- N_C05_MESSENGER_STYLE — Node — MESSENGER STYLE
- CHO_C05_MESSENGER_STYLE_T — StyleChoice — MESSENGER 방식 T
- OP_C05_MESSENGER_STYLE_T — Operation — ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T
- N_C05_MESSENGER_EXECUTE_T — Node — MESSENGER 실행 T
- CHO_C05_MESSENGER_STYLE_F — StyleChoice — MESSENGER 방식 F
- OP_C05_MESSENGER_STYLE_F — Operation — ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F
- N_C05_MESSENGER_EXECUTE_F — Node — MESSENGER 실행 F
- N_C05_MESSENGER_RESULT_BASE — Node — MESSENGER 실제 BASE 결과
- RES_C05_MESSENGER_BASE — ResultState — MESSENGER BASE; 두 방식 동등 결과
- CHO_C05_RESP_TRADER — ResponsibilityChoice — TRADER 책임; UI A~D 순서에 의존하지 않음
- SET_C05_TRADER_STYLE_EI — StyleChoiceSet — TRADER EI
- OP_C05_TRADER_ADD_JOB — Operation — ADD_JOB_SELECTION / JOB_TRADER
- N_C05_TRADER_ENTER — Node — TRADER ENTER
- N_C05_TRADER_ANCHOR — Node — TRADER ANCHOR
- N_C05_TRADER_STYLE — Node — TRADER STYLE
- CHO_C05_TRADER_STYLE_E — StyleChoice — TRADER 방식 E
- OP_C05_TRADER_STYLE_E — Operation — ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E
- N_C05_TRADER_EXECUTE_E — Node — TRADER 실행 E
- CHO_C05_TRADER_STYLE_I — StyleChoice — TRADER 방식 I
- OP_C05_TRADER_STYLE_I — Operation — ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I
- N_C05_TRADER_EXECUTE_I — Node — TRADER 실행 I
- N_C05_TRADER_RESULT_BASE — Node — TRADER 실제 BASE 결과
- RES_C05_TRADER_BASE — ResultState — TRADER BASE; 두 방식 동등 결과
- N_C05_TRADER_RESULT_BASIC — Node — TRADER 실제 BASIC 결과
- RES_C05_TRADER_BASIC — ResultState — TRADER BASIC; 두 방식 동등 결과
- N_C05_TRADER_RESULT_DEEP — Node — TRADER 실제 DEEP 결과
- RES_C05_TRADER_DEEP — ResultState — TRADER DEEP; 두 방식 동등 결과
- N_C05_TRADER_BASIC_GATE — Node — TRADER BASIC GATE
- N_C05_TRADER_BASIC_ACTION — Node — TRADER BASIC ACTION
- GATE_C05_TRADER_BASIC — StatGate — TRADER BASIC 추가 행동
- N_C05_TRADER_DEEP_GATE — Node — TRADER DEEP GATE
- N_C05_TRADER_DEEP_ACTION — Node — TRADER DEEP ACTION
- GATE_C05_TRADER_DEEP — StatGate — TRADER DEEP 추가 행동
- CHO_C05_RESP_PROPHET — ResponsibilityChoice — PROPHET 책임; UI A~D 순서에 의존하지 않음
- SET_C05_PROPHET_STYLE_SN — StyleChoiceSet — PROPHET SN
- OP_C05_PROPHET_ADD_JOB — Operation — ADD_JOB_SELECTION / JOB_PROPHET
- N_C05_PROPHET_ENTER — Node — PROPHET ENTER
- N_C05_PROPHET_ANCHOR — Node — PROPHET ANCHOR
- N_C05_PROPHET_STYLE — Node — PROPHET STYLE
- CHO_C05_PROPHET_STYLE_S — StyleChoice — PROPHET 방식 S
- OP_C05_PROPHET_STYLE_S — Operation — ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S
- N_C05_PROPHET_EXECUTE_S — Node — PROPHET 실행 S
- CHO_C05_PROPHET_STYLE_N — StyleChoice — PROPHET 방식 N
- OP_C05_PROPHET_STYLE_N — Operation — ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N
- N_C05_PROPHET_EXECUTE_N — Node — PROPHET 실행 N
- N_C05_PROPHET_RESULT_BASE — Node — PROPHET 실제 BASE 결과
- RES_C05_PROPHET_BASE — ResultState — PROPHET BASE; 두 방식 동등 결과
- N_C05_PROPHET_RESULT_BASIC — Node — PROPHET 실제 BASIC 결과
- RES_C05_PROPHET_BASIC — ResultState — PROPHET BASIC; 두 방식 동등 결과
- N_C05_PROPHET_BASIC_GATE — Node — PROPHET BASIC GATE
- N_C05_PROPHET_BASIC_ACTION — Node — PROPHET BASIC ACTION
- GATE_C05_PROPHET_BASIC — StatGate — PROPHET BASIC 추가 행동
- CHO_C05_RESP_LEADER — ResponsibilityChoice — LEADER 책임; UI A~D 순서에 의존하지 않음
- SET_C05_LEADER_STYLE_TF — StyleChoiceSet — LEADER TF
- OP_C05_LEADER_ADD_JOB — Operation — ADD_JOB_SELECTION / JOB_LEADER
- N_C05_LEADER_ENTER — Node — LEADER ENTER
- N_C05_LEADER_ANCHOR — Node — LEADER ANCHOR
- N_C05_LEADER_STYLE — Node — LEADER STYLE
- CHO_C05_LEADER_STYLE_T — StyleChoice — LEADER 방식 T
- OP_C05_LEADER_STYLE_T — Operation — ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T
- N_C05_LEADER_EXECUTE_T — Node — LEADER 실행 T
- CHO_C05_LEADER_STYLE_F — StyleChoice — LEADER 방식 F
- OP_C05_LEADER_STYLE_F — Operation — ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F
- N_C05_LEADER_EXECUTE_F — Node — LEADER 실행 F
- N_C05_LEADER_RESULT_BASE — Node — LEADER 실제 BASE 결과
- RES_C05_LEADER_BASE — ResultState — LEADER BASE; 두 방식 동등 결과
- RES_C05_COMPLETE — ResultState — 공통 완료

## 현재 Notion 원고 전문 · 출처별 보존

### basic

출처: https://app.notion.com/p/3f05072731a781f2bcf2c1e313f7c4e5?pvs=204

# C05 《없어진 목적지》
## 1. 전령 — REMOVE OLD / NO STAT
**Old Source:** 지식30 — 지명 약호와 출고 기록을 대조해 애매한 묶음 목적지를 확정.
### 판정
현행 Method Trigger는 이미 **“배송지가 충분히 확인되고 실제 운송자·수령처가 정해져, 정보를 넘기기 직전”**이다.
따라서 옛 지식30은 현재 Trigger보다 앞에서 해야 하는 확인 작업이며, Basic Stat으로 뒤에 붙이면 인과 순서가 뒤집힌다.
- **Basic Success:** 운송자가 확인된 배송지와 미확인 범위를 섞지 않고 이해함.
- **Old Gate Verdict:** **REMOVE**.
- **Current Verdict:** **NO STAT**.
- **Reason:** 지식 Stat으로 정보량·정확도를 더 주면 전령 Basic Success 자체에 우열이 생긴다.
- **Deep Potential:** 없음.
## 2. 상인 — REWRITE / 직감30
**Old Source:** 직감30 — 남은 재고와 오늘 필요량을 보고 첫 묶음을 다시 짬.
**Old Deep:** 직감42 — 두 운송편 여유 공간·출발 순서를 맞춰 밀린 운송 감소.
### 문제
현행 Basic Success 자체가 이미 **목적지·수량·약속·재고를 맞춘 실제 첫 출고 묶음 완성**이다.
옛 직감30을 그대로 쓰면 Basic을 다시 수행한다.
### 현행 Basic Stat
- **Basic Success:** 약속·수량·재고가 맞는 첫 출고 묶음이 확정됨.
- **Basic Stat Trigger:** 첫 묶음이 확정된 뒤, **남은 재고와 당일 다음 출발 시각**이 함께 보이고 다음 지연 가능성을 판단할 수 있음.
- **\[직감30\] 추가 행동:** 남은 재고·다음 출발 시각·필수 기능을 보고, **지연이 생겼을 때 바로 바꿔 넣을 수 있는 예비 대체 묶음 하나를 미리 분리해 둔다.**
- **Visible Output:** 첫 출고는 그대로 나가고, 별도 표시된 작은 예비 묶음이 남는다.
- **A/B Equal Access:** PASS. E/I 어느 Method든 첫 출고 Basic Success 뒤 동일하게 진입.
- **Reveal Guard:** 지워짐 원인·범인·새 목적지 정보 없음.
- **Deep Potential:** **직감42 후보 유지** — 두 운송편의 실제 여유 공간·출발 순서를 함께 보고 예비 묶음의 투입 시점을 정교하게 조정하는 방향. Phase 4에서 별도 심사.
- **Verdict:** **REWRITE / KEEP STAT TYPE**.
## 3. 예언자 — KEEP / 관찰30
**Old Source:** 지워진 흔적의 방향을 비교해 비슷한 방식으로 지워진 묶음 하나를 더 찾아 표시.
- **Basic Success:** 다음으로 더 확인하거나 격리할 짐 범위가 이미 좁아짐.
- **Basic Stat Trigger:** 좁힌 후보 중 아직 출고선에 남은 한 묶음을 실제 라벨 표면까지 가까이 확인할 수 있음.
- **\[관찰30\] 추가 행동:** 종이 섬유의 긁힌 방향·라벨의 지워진 높이를 다시 비교해, **같은 방식으로 훼손됐을 가능성이 높은 묶음 하나를 추가 격리 표시**한다.
- **Visible Output:** 후보 범위 전체가 아니라 추가 한 묶음에 실제 격리표가 붙음.
- **A/B Equal Access:** PASS. S/N 모두 같은 Basic 비교 결과 뒤 진입.
- **Reveal Guard:** 범인·의도·하타·키로 확정 없음.
- **Deep Potential:** No Deep 권고.
- **Verdict:** **KEEP**.
## 4. 지도자 — NO STAT
현행 T/F 두 Method가 이미 확인·분류·운송의 실제 인계 구조를 완결한다.
추가 통솔 Gate를 붙이면 “더 높은 통솔만 제대로 운영한다”는 인상을 만들기 쉽다.
- **Verdict:** **NO STAT**.
---


### methods

출처: https://app.notion.com/p/3f05072731a78110815dce64adc8bbc0?pvs=204

# C05 《없어진 목적지》
## 1. 전령 — T/F
**Trigger:** 배송지가 충분히 확인되고 실제 운송자·수령처가 정해져 인계 직전.
### A — 확인 정도를 같은 형식으로 붙여 넘긴다
- **Immediate Action:** 플레이어가 각 짐 표시에 확인됨 / 확인 전 / 모름을 같은 위치·형식으로 적는다.
- **Execution:** 배송지 이름 표시 → 확인 근거 한 줄 → 아직 모르는 부분 별도 표시 → 운송자에게 묶음째 인계.
- **Response:** 운송자가 한 짐을 들어 올리며 “이건 목적지는 확인됐고, 받는 사람만 현장에서 다시 보는 거지?”라고 되짚는다.
- **Basic Success:** 운송자는 확인된 배송지와 미확인 범위를 섞지 않고 이해한다.
- **Residue:** 모든 짐에 같은 구조의 작은 인계표가 붙는다.
### B — 운송자가 결정할 순서로 같은 사실을 묶어 전한다
- **Immediate Action:** 플레이어가 첫 수레의 적재 순서를 보고 그 수레에 필요한 목적지·주의점부터 꺼낸다.
- **Execution:** 첫 적재 묶음 정보 → 경로상 주의점 → 남은 미확인 범위 → 다음 수레 정보 순으로 전달.
- **Response:** 운송자가 “그럼 이 둘은 먼저 싣고, 이건 확인될 때까지 남기는 거네.”라고 판단을 되짚는다.
- **Basic Success:** A와 동일한 사실 총량과 정확도로 인계 완료.
- **Guard:** B가 ‘더 친절한 설명’으로 우위가 되지 않는다.
## 2. 상인 — E/I
**Trigger:** 목적지·수량·약속·현재 재고가 한자리에 놓임.
### A — 보내는 사람·받는 사람·운송자와 조건을 바로 맞춘다
- **Immediate Action:** 플레이어가 첫 출고 묶음을 가운데 놓고 세 사람에게 필요한 수량·받는 시점·실을 수 있는 양을 바로 확인한다.
- **Execution:** 수량 조정 → 적재 가능량 확인 → 수령 시점 확인 → 현장에서 묶음 확정.
- **Response:** 운송자가 “이 정도면 한 번에 갈 수 있어.”라고 운송 조건만 확인한다.
- **Basic Success:** 약속·수량·재고가 맞는 실제 출고 묶음이 완성된다.
- **Residue:** 확정된 묶음 옆에 세 조건이 한 번에 체크된다.
### B — 한 출고안을 먼저 완성한 뒤 빈칸만 확인한다
- **Immediate Action:** 플레이어가 약속·수량·재고를 표에 맞춰 첫 출고안을 끝까지 작성한다.
- **Execution:** 가능한 수량 계산 → 묶음 구성 → 남은 미확인 수령 시점만 당사자에게 질문 → 출고안 확정.
- **Response:** 받는 사람이 “그 시간만 맞으면 이 수량으로 괜찮아요.”라고 빈칸만 채운다.
- **Basic Success:** A와 동일.
- **Guard:** I가 사람 확인을 생략하는 방식으로 보이지 않는다.
## 3. 예언자 — S/N
**Trigger:** 여러 지워진 라벨이 위치·형태와 함께 나란히 놓임.
### A — 지워진 위치·모양·짐 종류를 하나씩 직접 비교한다
- **Immediate Action:** 플레이어가 라벨들을 한 줄로 놓고 지워진 자리의 높이·폭·남은 자국을 각각 표시한다.
- **Execution:** 첫 라벨 확인 → 두 번째와 직접 비교 → 짐 종류 기록 → 서로 다른 항목을 따로 남김.
- **Response:** 주변 기록 담당자가 “같아 보이는 것도 있고, 전혀 다른 것도 있네.”라고 현재 상태만 확인한다.
- **Basic Success:** 다음으로 더 확인하거나 격리할 짐 범위가 좁아진다.
- **Residue:** 라벨별 차이가 보이는 비교표가 남는다.
### B — 반복되는 지워짐의 연결과 순서를 본다
- **Immediate Action:** 플레이어가 라벨의 지워진 부분과 짐 이동 순서를 함께 놓는다.
- **Execution:** 반복되는 위치 묶기 → 같은 이동 구간 표시 → 예외 라벨 분리 → 다음 확인 범위 정리.
- **Response:** 기록 담당자가 “이 구간을 지난 짐부터 다시 보면 되겠네.”라고 확인 범위만 되짚는다.
- **Basic Success:** A와 동일.
- **Guard:** 범인·의도·‘지우는 자’를 추론하거나 공개하지 않는다.
## 4. 지도자 — T/F
**Trigger:** 확인·분류·운송이 동시에 열려 같은 짐을 두고 인계가 충돌.
### A — 공정이 막히는 자리부터 역할을 붙인다
- **Immediate Action:** 플레이어가 멈춰 선 짐이 어느 단계에서 막혔는지 먼저 짚는다.
- **Execution:** 확인 담당 보강 → 분류 대기 줄 정리 → 운송 인계 위치 지정.
- **Response:** 한 작업자가 “확인 끝난 것만 이쪽으로 넘기면 되는 거죠?”라고 흐름을 확인한다.
- **Basic Success:** 세 단계가 서로 덮어쓰지 않고 차례로 이어진다.
- **Residue:** 짐이 단계별 대기 위치로 분리된다.
### B — 이미 가진 정보와 다음 인계를 이어갈 사람을 보고 나눈다
- **Immediate Action:** 플레이어가 누가 어떤 짐의 확인 과정을 이미 알고 있는지 먼저 확인한다.
- **Execution:** 확인 이력을 아는 사람은 분류까지 이어 맡김 → 운송 담당에게 직접 인계 → 빈 역할만 다른 사람으로 채움.
- **Response:** 담당자가 “내가 이 묶음은 끝까지 넘길게.”라고 연결을 확인한다.
- **Basic Success:** A와 동일.
- **Guard:** 사람 사정을 봐주는 ‘착한 선택’이 아니라 정보·책임 연속성 기준.
---


### deep

출처: https://app.notion.com/p/3f05072731a7818dbe96c8cd05a22ce1?pvs=204

# C05 《없어진 목적지》 — 상인 / 직감30 → 직감42
## Candidate
**직감42 — 예비 대체 묶음의 투입 기준까지 준비**
## Basic Stat Result
직감30으로 첫 출고를 건드리지 않은 채, 남은 재고·다음 출발 시각·필수 기능을 보고 **지연 시 바로 바꿔 넣을 예비 대체 묶음 하나**를 분리해 두었다.
예비 묶음 자체로 이미 유효한 추가 대비다.
## Deep Causal Trigger
예비 묶음을 실제로 따로 놓은 뒤에야, 오늘 이미 확정되어 있는 **현재 출고편과 다음 출고편의 남은 적재 여유·출발 순서**를 예비 묶음과 직접 대조할 수 있다.
새 지연을 발생시키지 않는다.
## Deep Choice
**\[직감42\] 두 운송편의 여유와 출발 순서를 맞춰, 예비 묶음이 들어갈 우선 편을 미리 정한다.**
**예비 묶음만 준비한 상태로 마무리한다.**
## Execution
1. 플레이어가 예비 묶음의 크기·필수 기능을 다시 확인한다.
2. 이미 예정된 첫 출고와 다음 출고의 남은 적재 여유를 비교한다.
3. 현재 출고를 바꾸지 않고, 예비 묶음이 필요해질 경우 어느 편에 먼저 실을지 한 곳만 지정한다.
4. 묶음 표식에 ‘예비 / 우선 투입편’을 붙여 운송자에게 확인한다.
## Visible Output
- Basic30만: 사용할 수 있는 예비 대체 묶음이 준비돼 있다.
- Deep42: 예비 묶음에 실제 투입 우선편까지 표시되어, 필요 시 다시 계산하지 않고 바로 넘길 수 있다.
## Guard
- 지연·사고를 새로 발생시키지 않음.
- 목적지·범인·지워짐 정보 추가 없음.
- 현재 출고 묶음을 더 좋은 것으로 교체하지 않음.
- Deep 미수행도 예비 묶음은 완전한 결과.
## Verdict
**KEEP — PASS.**
Basic30이 실제 예비 묶음을 생성하기 때문에 Deep42의 운송편 배치 판단이 그 뒤에만 가능하다.
---


## 배포 PDF 공통 장면 전문 · 물리36/40페이지 원본 추출

### 물리36페이지

우당탕 원정대 : 내 판타지 직업은? · C01-C18 Full Narrative Screenplay v1.0
26
C05 《없어진 목적지》
 연차/계절
Y2 봄
장소
공동창고 출고 구역
Scene
Anchor
요안나
Support
가이오
원고 상태
통합 Full Draft + 최신 Method v1.0
Method
v1.0 OWNER APPROVED / LOCKED
Story Function
봄철 출고가 몰리는 날, 플레이어는 공동창고에서 배송 물자 정리를 돕는다. 평범한 물류 작업 속에서 현재형 ‘지워짐’이 생활
피해로 처음 선명하게 나타난다.
현재 사건 상태
여러 짐의 라벨에서 목적지 부분만 지워져 있다. 물품명과 수량은 남았지만 잘못 보내면 실제 생활 문제가 되고, 그렇다고 전체
출고를 멈출 수도 없다.
공통으로 아는 사실
• 목적지 표기가 지워진 짐이 여러 개다.
• 물품 종류·수량·장부·운송 기억을 비교할 수 있다.
• 확인된 배송은 계속 움직여야 한다.
아직 알면 안 되는 사실
• 누가 지웠는지.
• 왜 목적지만 지웠는지.
• 키로·하타·지우는 자와의 관계.
제작 연출 설명
장면은 공동창고 출고 구역의 생활 소리와 손의 움직임으로 시작한다. 카메라는 먼저 공간의 문제를 보여주고, Anchor인
요안나이 이미 자기 역할을 수행하는 모습을 짧게 확인한다. 플레이어가 책임을 고르기 전에는 직업명을 화면에 노출하지
않는다.
선택 직전에는 네 책임에 필요한 대상이 한 프레임 안에서 모두 이해되게 배치한다. 버튼을 누르면 카메라는 선택 대상 쪽으로
좁아지고, 미선택 대상은 배경 활동으로 남는다.
COMMON OPENING · 스토리/대사/나레이션
 연출 봄 출고 줄이 길게 이어지고 요안나는 마지막 라벨을 확인한다. 가이오는 수레 쪽에서 적재 순서를 맞춘다.
 나 “이 짐은 목적지가 비어 있어요.”
가이오 “물건 이름은 남았는데, 가는 데만 없네.”
연출 주변 몇 묶음을 확인하자 비슷하게 목적지 부분만 지워진 라벨이 더 나온다.
 요안나 “확인되는 짐은 계속 내보내자. 이건 기억이랑 장부를 맞춰서 다시 이어야 해.”
연출 배송 정보 인계, 실제 출고 묶음, 라벨 비교, 확인·분류·운송의 역할 연결이 동시에 열린다.
1차 Responsibility Choice
 A. 사람들의 기억과 기록으로 확인한 배송지를 짐을 나를 사람에게 정확히 전하고, 잘못 들은 곳이 없는지 확인해야
한다. (전령)
B. 목적지가 확인된 물자의 약속, 수량, 필요를 보고, 실제로 보낼 출고 묶음을 맞춰야 한다. (상인)
C. 지워진 라벨의 위치와 양상을 비교해, 다음으로 더 확인하거나 격리할 짐을 좁혀야 한다. (예언자)
D. 배송지 확인, 물자 분류, 운송 확인의 역할과 결과를 넘길 순서를 맞춰야 한다. (지도자)


### 물리40페이지

우당탕 원정대 : 내 판타지 직업은? · C01-C18 Full Narrative Screenplay v1.0
30
B 선택 버튼 같은 세 일을 끝내되, 누가 이미 어떤 정보를 알고 있는지와 다음 인계를 이어갈 수 있는지를 보고 역할을
나눈다.
선택 직후 카메라는 플레이어의 손과 작업 대상에 가까이 붙는다. 아래 행동은 선택 문장을 실제 게임 플레이 장면으로 번역한 실행
전문이다.
 첫 행동. 누가 어떤 짐의 확인 과정을 이미 알고 있는지 먼저 확인한다.
Beat 1. 확인 이력을 아는 사람은 분류까지 이어 맡김
Beat 2. 운송 담당에게 직접 인계
Beat 3. 빈 역할만 다른 사람으로 채움.
 현장 반응. 담당자가 "내가 이 묶음은 끝까지 넘길게."라고 연결을 확인한다.
Basic Success. A와 동일.
Guard. 사람 사정을 봐주는 착한 선택이 아니라 정보, 책임 연속성 기준.
Branch Reconvergence
A와 B는 위 Basic Success에서 같은 사건 결과로 합류한다. 선택한 Method만 StyleEvidence 1회와 해당 Residue Shot을
남기며, 다른 Job의 책임·필수 Reveal·관계 보상·기억 보상을 추가로 가져오지 않는다.
COMMON REVEAL · 모든 Branch 공통
 연출 작업 뒤 요안나가 지워진 표면을 가까이 본다. 물에 번지거나 자연스럽게 닳은 방향과 다르다.
 요안나 “이건 그냥 닳은 게 아니야.”
가이오 “목적지만 골라서 지운 거네.”
연출 현재 사람 손의 훼손 가능성만 선명해질 뿐, 범인·동기·정체는 공개하지 않는다.
COMMON CLOSING · 사건 마무리
 요안나 “누가 했는지는 아직 모르겠어. 흔적은 따로 남겨두자.”
연출 확인된 물자는 다시 출고되고, 지워진 라벨은 별도로 보관된다.
Continuity / Canon Guard
• 예언자 N Method도 지워짐의 의도나 범인을 추리해 확정하지 않는다. C05는 현재 물류 혼선을 해결하는 사건이다.
• 이 사건의 Method A/B는 v1.0 LOCKED다. Basic Stat/Deep Stat은 별도 3·4단계에서 재연결하며 이 PDF가 옛 Gate를 자동
승계하지 않는다.


