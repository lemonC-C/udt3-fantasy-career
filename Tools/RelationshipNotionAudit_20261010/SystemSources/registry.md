Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910 as of 2026-10-07T05:45:05.797Z:
<page url="https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910" icon="🪪">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec" title="11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception"/>
<ancestor-2-page url="https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543" title="11-3. Runtime Data Contract v2.0 CANDIDATE — Unity 데이터·Resolver·SaveState 구현 정본"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a78139983ce184efe937a6" title="11. 콘텐츠 제작 규칙 · 데이터 구조 · 밸런스 기초"/>
<ancestor-4-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"11-3-2. Enum Stable ID Registry v1.0 LOCKED — Core20 Implementation Data Pack Step 1"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🪪"}</iconMetadata>
<content>
## 최신 CURRENT · 2026-10-07 Owner 신규 ID 채택 권한 전체 위임
C06\~C18 Runtime과 Full18 달력의 ID 참조·채택 1,049항목을 아래 대장에 보관했다. 기존 정본 참조를 포함하며 모두 신규 ID라는 뜻이 아니다. 기존 Registry와 원문 전문은 이전 기록으로 보존한다. 대사·설계 수치 미정은 ID 권한으로 추측해 확정하지 않는다.
<mention-page url="https://app.notion.com/p/3f25072731a78136b5f5cffbe678f41f">CURRENT C06\~C18·Full18 달력 ID 참조·위임 채택 대장 — 2026-10-07</mention-page>
## CURRENT · 2026-10-07 C04 ID70개 채택 및 이후 신규 ID 권한 위임
Owner 지시 “승인이야. 그리고 신규ID 권한을 전체 위임할게. w5/w5.5, w6까지 전부 제작한 이후에 플레이테스트 해볼게.”에 따라 아래 C04 ID70개를 채택한다. 이후 신규 ID는 제작자가 기존 Registry·정본 의미와 충돌을 검수하여 채택·기록한다. ID 위임은 미확정 대사·수치의 창작 승인과 구분한다. SaveVersion16 유지.
- `SET_C04_RESP` — ResponsibilityChoiceSet / 승인된 4책임 연결
- `N_C04_OPEN` — Node / 공통 OPEN
- `N_C04_RESP` — Node / 공통 RESP
- `N_C04_COMMON_RESULT` — Node / 공통 COMMON_RESULT
- `N_C04_REVEAL` — Node / 공통 REVEAL
- `N_C04_COMPLETE` — Node / 공통 COMPLETE
- `CHO_C04_RESP_HEALER` — ResponsibilityChoice / 치유자 책임
- `SET_C04_HEALER_STYLE_EI` — StyleChoiceSet / 치유자 방법 EI
- `OP_C04_HEALER_ADD_JOB` — Operation / ADD_JOB_SELECTION / JOB_HEALER 정확히1회
- `N_C04_HEALER_ENTER` — Node / 치유자 ENTER
- `N_C04_HEALER_ANCHOR` — Node / 치유자 ANCHOR
- `N_C04_HEALER_STYLE` — Node / 치유자 STYLE
- `CHO_C04_HEALER_STYLE_E` — StyleChoice / 치유자 STYLE_E
- `OP_C04_HEALER_STYLE_E` — Operation / ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회
- `N_C04_HEALER_EXECUTE_E` — Node / 치유자 방법 실행 E
- `CHO_C04_HEALER_STYLE_I` — StyleChoice / 치유자 STYLE_I
- `OP_C04_HEALER_STYLE_I` — Operation / ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회
- `N_C04_HEALER_EXECUTE_I` — Node / 치유자 방법 실행 I
- `N_C04_HEALER_RESULT_BASE` — Node / 치유자 실제 BASE 결과
- `RES_C04_HEALER_BASE` — ResultState / 치유자 BASE 결과 식별
- `N_C04_HEALER_RESULT_BASIC` — Node / 치유자 실제 BASIC 결과
- `RES_C04_HEALER_BASIC` — ResultState / 치유자 BASIC 결과 식별
- `GATE_C04_HEALER_BASIC` — StatGate / EMPATHY16 / 선택 또는 보류
- `N_C04_HEALER_BASIC_GATE` — Node / 치유자 Basic 조건 선택
- `N_C04_HEALER_BASIC_ACTION` — Node / 치유자 Basic 실행
- `CHO_C04_RESP_GUARDIAN` — ResponsibilityChoice / 수호자 책임
- `SET_C04_GUARDIAN_STYLE_JP` — StyleChoiceSet / 수호자 방법 JP
- `OP_C04_GUARDIAN_ADD_JOB` — Operation / ADD_JOB_SELECTION / JOB_GUARDIAN 정확히1회
- `N_C04_GUARDIAN_ENTER` — Node / 수호자 ENTER
- `N_C04_GUARDIAN_ANCHOR` — Node / 수호자 ANCHOR
- `N_C04_GUARDIAN_STYLE` — Node / 수호자 STYLE
- `CHO_C04_GUARDIAN_STYLE_J` — StyleChoice / 수호자 STYLE_J
- `OP_C04_GUARDIAN_STYLE_J` — Operation / ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J 정확히1회
- `N_C04_GUARDIAN_EXECUTE_J` — Node / 수호자 방법 실행 J
- `CHO_C04_GUARDIAN_STYLE_P` — StyleChoice / 수호자 STYLE_P
- `OP_C04_GUARDIAN_STYLE_P` — Operation / ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P 정확히1회
- `N_C04_GUARDIAN_EXECUTE_P` — Node / 수호자 방법 실행 P
- `N_C04_GUARDIAN_RESULT_BASE` — Node / 수호자 실제 BASE 결과
- `RES_C04_GUARDIAN_BASE` — ResultState / 수호자 BASE 결과 식별
- `CHO_C04_RESP_TRADER` — ResponsibilityChoice / 상인 책임
- `SET_C04_TRADER_STYLE_JP` — StyleChoiceSet / 상인 방법 JP
- `OP_C04_TRADER_ADD_JOB` — Operation / ADD_JOB_SELECTION / JOB_TRADER 정확히1회
- `N_C04_TRADER_ENTER` — Node / 상인 ENTER
- `N_C04_TRADER_ANCHOR` — Node / 상인 ANCHOR
- `N_C04_TRADER_STYLE` — Node / 상인 STYLE
- `CHO_C04_TRADER_STYLE_J` — StyleChoice / 상인 STYLE_J
- `OP_C04_TRADER_STYLE_J` — Operation / ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J 정확히1회
- `N_C04_TRADER_EXECUTE_J` — Node / 상인 방법 실행 J
- `CHO_C04_TRADER_STYLE_P` — StyleChoice / 상인 STYLE_P
- `OP_C04_TRADER_STYLE_P` — Operation / ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P 정확히1회
- `N_C04_TRADER_EXECUTE_P` — Node / 상인 방법 실행 P
- `N_C04_TRADER_RESULT_BASE` — Node / 상인 실제 BASE 결과
- `RES_C04_TRADER_BASE` — ResultState / 상인 BASE 결과 식별
- `CHO_C04_RESP_MESSENGER` — ResponsibilityChoice / 전령 책임
- `SET_C04_MESSENGER_STYLE_SN` — StyleChoiceSet / 전령 방법 SN
- `OP_C04_MESSENGER_ADD_JOB` — Operation / ADD_JOB_SELECTION / JOB_MESSENGER 정확히1회
- `N_C04_MESSENGER_ENTER` — Node / 전령 ENTER
- `N_C04_MESSENGER_ANCHOR` — Node / 전령 ANCHOR
- `N_C04_MESSENGER_STYLE` — Node / 전령 STYLE
- `CHO_C04_MESSENGER_STYLE_S` — StyleChoice / 전령 STYLE_S
- `OP_C04_MESSENGER_STYLE_S` — Operation / ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회
- `N_C04_MESSENGER_EXECUTE_S` — Node / 전령 방법 실행 S
- `CHO_C04_MESSENGER_STYLE_N` — StyleChoice / 전령 STYLE_N
- `OP_C04_MESSENGER_STYLE_N` — Operation / ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회
- `N_C04_MESSENGER_EXECUTE_N` — Node / 전령 방법 실행 N
- `N_C04_MESSENGER_RESULT_BASE` — Node / 전령 실제 BASE 결과
- `RES_C04_MESSENGER_BASE` — ResultState / 전령 BASE 결과 식별
- `REVEAL_C04_OUTSIDER_WARNING` — StoryReveal / 외지 노인 공통 경고; v6 REVIEW 후보 재사용 제안, 미채택
- `LOC_INN_ENTRANCE` — Location / 여관 입구
- `LOC_INN_GUEST_ROOM` — Location / 여관 객실
C04 실행32노드·5결과·10경로 및 실제 Unity 이어하기 PASS. 본편 달력 통합은 W6에서 진행. 이전 등록 전문은 아래 보존.
## 2026-10-07 C03 場所 ID Owner 채택
`LOC_PLAZA_CHOIR_PRACTICE` = 광장 합창 연습 자리. Owner 답변 “좋아. 승인할게 진행하자.”에 따라 직전 단일 장소 후보 채택. 기존73개와 합계74개C03 연결 ID. 해당C03 pack 장소에만 적용. 저장구조 변경 없음, SaveVersion16. 전체 원고/장소 출처는 CURRENT C03 검수 보고에 보존.
## 2026-10-07 C03 연결 ID73개 Owner 채택
Owner 답변: “좋아 승인할게. 진행하자.” 직전 C03 후보 연결표73개 전체 채택. 문안은 기존 정본 유지. 실행데이터는 아직 미Import이며 장소 ID는 이번73개 범위에 포함되지 않았다. REVEAL_C03_PATH_GLYPH는 이 채택으로 C03 공통 길 한 글자 의미에 확정한다. Memory 후보6개는 포함하지 않는다. 아래 exact 문자열은 C03 책임/방법/결과 연결에만 사용하며 SaveVersion16 유지.
- `SET_C03_RESP` — ResponsibilityChoiceSet · 승인된 4책임 연결
- `N_C03_OPEN` — Node · 공통 OPEN
- `N_C03_RESP` — Node · 공통 RESP
- `N_C03_COMMON_RESULT` — Node · 공통 COMMON_RESULT
- `N_C03_REVEAL` — Node · 공통 REVEAL
- `N_C03_COMPLETE` — Node · 공통 COMPLETE
- `CHO_C03_RESP_BARD` — ResponsibilityChoice · 음유시인 책임
- `SET_C03_BARD_STYLE_SN` — StyleChoiceSet · 음유시인 방법 SN
- `OP_C03_BARD_ADD_JOB` — Operation · ADD_JOB_SELECTION / JOB_BARD 정확히1회
- `N_C03_BARD_ENTER` — Node · 음유시인 ENTER
- `N_C03_BARD_ANCHOR` — Node · 음유시인 ANCHOR
- `N_C03_BARD_STYLE` — Node · 음유시인 STYLE
- `CHO_C03_BARD_STYLE_S` — StyleChoice · 음유시인 STYLE_S
- `OP_C03_BARD_STYLE_S` — Operation · ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회
- `N_C03_BARD_EXECUTE_S` — Node · 음유시인 방법 실행 S
- `CHO_C03_BARD_STYLE_N` — StyleChoice · 음유시인 STYLE_N
- `OP_C03_BARD_STYLE_N` — Operation · ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회
- `N_C03_BARD_EXECUTE_N` — Node · 음유시인 방법 실행 N
- `N_C03_BARD_RESULT_BASE` — Node · 음유시인 실제 BASE 결과
- `RES_C03_BARD_BASE` — ResultState · 음유시인 BASE 결과 식별
- `N_C03_BARD_RESULT_BASIC` — Node · 음유시인 실제 BASIC 결과
- `RES_C03_BARD_BASIC` — ResultState · 음유시인 BASIC 결과 식별
- `GATE_C03_BARD_BASIC` — StatGate · CREATIVITY16 / 선택 또는 보류
- `N_C03_BARD_BASIC_GATE` — Node · 음유시인 Basic 조건 선택
- `N_C03_BARD_BASIC_ACTION` — Node · 음유시인 Basic 실행
- `CHO_C03_RESP_MESSENGER` — ResponsibilityChoice · 전령 책임
- `SET_C03_MESSENGER_STYLE_SN` — StyleChoiceSet · 전령 방법 SN
- `OP_C03_MESSENGER_ADD_JOB` — Operation · ADD_JOB_SELECTION / JOB_MESSENGER 정확히1회
- `N_C03_MESSENGER_ENTER` — Node · 전령 ENTER
- `N_C03_MESSENGER_ANCHOR` — Node · 전령 ANCHOR
- `N_C03_MESSENGER_STYLE` — Node · 전령 STYLE
- `CHO_C03_MESSENGER_STYLE_S` — StyleChoice · 전령 STYLE_S
- `OP_C03_MESSENGER_STYLE_S` — Operation · ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S 정확히1회
- `N_C03_MESSENGER_EXECUTE_S` — Node · 전령 방법 실행 S
- `CHO_C03_MESSENGER_STYLE_N` — StyleChoice · 전령 STYLE_N
- `OP_C03_MESSENGER_STYLE_N` — Operation · ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N 정확히1회
- `N_C03_MESSENGER_EXECUTE_N` — Node · 전령 방법 실행 N
- `N_C03_MESSENGER_RESULT_BASE` — Node · 전령 실제 BASE 결과
- `RES_C03_MESSENGER_BASE` — ResultState · 전령 BASE 결과 식별
- `N_C03_MESSENGER_RESULT_BASIC` — Node · 전령 실제 BASIC 결과
- `RES_C03_MESSENGER_BASIC` — ResultState · 전령 BASIC 결과 식별
- `GATE_C03_MESSENGER_BASIC` — StatGate · KNOWLEDGE16 / 선택 또는 보류
- `N_C03_MESSENGER_BASIC_GATE` — Node · 전령 Basic 조건 선택
- `N_C03_MESSENGER_BASIC_ACTION` — Node · 전령 Basic 실행
- `CHO_C03_RESP_LEADER` — ResponsibilityChoice · 지도자 책임
- `SET_C03_LEADER_STYLE_EI` — StyleChoiceSet · 지도자 방법 EI
- `OP_C03_LEADER_ADD_JOB` — Operation · ADD_JOB_SELECTION / JOB_LEADER 정확히1회
- `N_C03_LEADER_ENTER` — Node · 지도자 ENTER
- `N_C03_LEADER_ANCHOR` — Node · 지도자 ANCHOR
- `N_C03_LEADER_STYLE` — Node · 지도자 STYLE
- `CHO_C03_LEADER_STYLE_E` — StyleChoice · 지도자 STYLE_E
- `OP_C03_LEADER_STYLE_E` — Operation · ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회
- `N_C03_LEADER_EXECUTE_E` — Node · 지도자 방법 실행 E
- `CHO_C03_LEADER_STYLE_I` — StyleChoice · 지도자 STYLE_I
- `OP_C03_LEADER_STYLE_I` — Operation · ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회
- `N_C03_LEADER_EXECUTE_I` — Node · 지도자 방법 실행 I
- `N_C03_LEADER_RESULT_BASE` — Node · 지도자 실제 BASE 결과
- `RES_C03_LEADER_BASE` — ResultState · 지도자 BASE 결과 식별
- `CHO_C03_RESP_ALCHEMIST` — ResponsibilityChoice · 연금술사 책임
- `SET_C03_ALCHEMIST_STYLE_EI` — StyleChoiceSet · 연금술사 방법 EI
- `OP_C03_ALCHEMIST_ADD_JOB` — Operation · ADD_JOB_SELECTION / JOB_ALCHEMIST 정확히1회
- `N_C03_ALCHEMIST_ENTER` — Node · 연금술사 ENTER
- `N_C03_ALCHEMIST_ANCHOR` — Node · 연금술사 ANCHOR
- `N_C03_ALCHEMIST_STYLE` — Node · 연금술사 STYLE
- `CHO_C03_ALCHEMIST_STYLE_E` — StyleChoice · 연금술사 STYLE_E
- `OP_C03_ALCHEMIST_STYLE_E` — Operation · ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E 정확히1회
- `N_C03_ALCHEMIST_EXECUTE_E` — Node · 연금술사 방법 실행 E
- `CHO_C03_ALCHEMIST_STYLE_I` — StyleChoice · 연금술사 STYLE_I
- `OP_C03_ALCHEMIST_STYLE_I` — Operation · ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I 정확히1회
- `N_C03_ALCHEMIST_EXECUTE_I` — Node · 연금술사 방법 실행 I
- `N_C03_ALCHEMIST_RESULT_BASE` — Node · 연금술사 실제 BASE 결과
- `RES_C03_ALCHEMIST_BASE` — ResultState · 연금술사 BASE 결과 식별
- `REVEAL_C03_PATH_GLYPH` — StoryReveal · 길 한 글자 공통 공개; v6 REVIEW 후보 재사용 제안, 미채택
## 2026-10-07 CURRENT Scoped Addendum · C05 장소 ID OWNER ADOPTED
Owner 답변 ‘승인할게. 진행해줘.’로 직전 제시한 `LOC_COMMON_WAREHOUSE_DISPATCH` — 공동창고 출고 구역을 채택했다. 기존 C02 남측 일반3구역과 구분한다. 기본78+수호자27+장소1 채택 범위이며 Unity Import나 F 출현 수치 활성화를 의미하지 않는다. 이전의 ‘장소 ID 후보 미승인’ 기록은 아래 승인 전 이력이다.
## 이전 기록 · 당시 상태 전문 보존
## 2026-10-07 CURRENT Scoped Addendum · C05 기본 ID78 OWNER ADOPTED
직전 검토표 신규 ID78개를 Owner가 채택했다. 기존 수호자27개를 합친105개 중복0. 전체 Registry v6 적용 또는 Unity Import 완료를 뜻하지 않는다. 장소 후보 LOC_COMMON_WAREHOUSE_DISPATCH는 아직 미승인이므로 Registry 등록 대상에서 제외한다. 승인 ID78개 전문과 범위는 아래 기록을 따른다.
<mention-page url="https://app.notion.com/p/3f25072731a781e8a0fff96286ae2c3e"/>
## 이전 Addendum 및 정본 기록 · 계속 보존
<callout icon="🔒" color="green_bg">
	**2026-10-07 C05 Guardian Bonus Additive ID Addendum — OWNER ADOPTED**
	Owner “다음으로 넘어가보자”로 직전 검토표의 J/P 연결·신규 Stable ID27개·Branch 별칭을 채택했다. 전체 exact ID·역할·출처·원문·Runtime fragment는 <mention-page url="https://app.notion.com/p/3f15072731a781f4b6cffeca36a64b51"/>의 승인 대장을 따른다. 기존 ID 삭제·의미 재사용은 없다.
	ADD_JOB_SELECTION1개 + ADD_STYLE_OBSERVATION2개. 현재 Production registry/catalog의 liveImport는 아직 하지 않았다. 새 ID 채택 기록이 Registry v6 전체 LOCK이나 F 수치·whitelist 승인, C05 Unity 완주 PASS를 의미하지 않는다. 실제 SaveVersion은16이며 아래 과거3/8 표기는 해당 시점 이력이다.
</callout>
<callout icon="🔒" color="green_bg">
	**2026-09-25 C02 v2 FINAL AUTHORING SYNC — Stable ID Registry Version 5**
	Current C02 구현 권위는 <mention-page url="https://app.notion.com/p/3e65072731a781de987ac24e63363ec0"/>다. 새 저장 필드 없이 Stable ID를 추가하고 옛 B/D Operation을 Tombstone 처리하므로 Registry Version을 **5**로 올린다. Core Content Schema는 1, 현행 SaveVersion은 8을 유지한다.
	`JOB_TRADER`의 Runtime ID는 유지하고 현재 UI 표시명만 **상인**으로 사용한다. 이전 표시명 교역가는 역사 기록이다.
</callout>
## C02 v2 Additive Registry
**Current Job Operations**
- `OP_C02_A_ADD_JOB` → `JOB_ARTISAN` 유지
- `OP_C02_C_ADD_JOB` → `JOB_TRADER` 유지
- `OP_C02_B_ADD_JOB_LEADER` → `JOB_LEADER` 신규
- `OP_C02_D_ADD_JOB_MESSENGER` → `JOB_MESSENGER` 신규
**Deprecated Tombstone**
- `OP_C02_B_ADD_JOB` → C02 v1 `JOB_GUARDIAN`; 새 의미 재사용 금지
- `OP_C02_D_ADD_JOB` → C02 v1 `JOB_INVENTOR`; 새 의미 재사용 금지
**Style Choice Set / Option**
- `SET_C02_A_STYLE_JP`
- `CHO_C02_A_STYLE_J`
- `CHO_C02_A_STYLE_P`
- `SET_C02_B_STYLE_EI`
- `CHO_C02_B_STYLE_E`
- `CHO_C02_B_STYLE_I`
- `SET_C02_C_STYLE_JP`
- `CHO_C02_C_STYLE_J`
- `CHO_C02_C_STYLE_P`
- `SET_C02_D_STYLE_JP`
- `CHO_C02_D_STYLE_J`
- `CHO_C02_D_STYLE_P`
**Style Operations**
- `OP_C02_A_STYLE_J`
- `OP_C02_A_STYLE_P`
- `OP_C02_B_STYLE_E`
- `OP_C02_B_STYLE_I`
- `OP_C02_C_STYLE_J`
- `OP_C02_C_STYLE_P`
- `OP_C02_D_STYLE_J`
- `OP_C02_D_STYLE_P`
**A Stat**
- `GATE_C02_A_CRAFT_BASIC`
- `GATE_C02_A_CRAFT_DEEP`
**Result State**
- `RES_C02_A_BASE`
- `RES_C02_A_BASIC`
- `RES_C02_A_DEEP`
- `RES_C02_B_BASE`
- `RES_C02_C_BASE`
- `RES_C02_D_BASE`
- `RES_C02_COMPLETE`
**Completion / Memory**
- `MEM_C02_NAMED_ZONE_COMPLETED`
- `OP_C02_SET_NAMED_ZONE_COMPLETED`
- `OP_C02_WRITE_EVENT_MEMORY`
**New/Current Graph Node**
- `N_C02_A_PREP_J`
- `N_C02_A_PREP_P`
- `N_C02_A_REPAIR_BASE`
- `N_C02_A_CRAFT16_GATE`
- `N_C02_A_CRAFT16_ACTION`
- `N_C02_A_CRAFT28_GATE`
- `N_C02_A_CRAFT28_ACTION`
- `N_C02_A_RESULT_BASE`
- `N_C02_A_RESULT_BASIC`
- `N_C02_A_RESULT_DEEP`
- `N_C02_B_TEAM_SETUP`
- `N_C02_B_EXECUTE_E`
- `N_C02_B_EXECUTE_I`
- `N_C02_B_COORDINATE`
- `N_C02_B_RESULT`
- `N_C02_C_PREP_AM`
- `N_C02_C_PM_ARRIVAL`
- `N_C02_C_EXECUTE_J`
- `N_C02_C_EXECUTE_P`
- `N_C02_C_RESULT`
- `N_C02_D_TEMP_NOTE_AM`
- `N_C02_D_PM_ARRIVAL`
- `N_C02_D_FINAL_PLACEMENT`
- `N_C02_D_RECORD_J`
- `N_C02_D_RECORD_P`
- `N_C02_D_COMPARE`
- `N_C02_D_HANDOFF`
- `N_C02_D_RESULT`
- `N_C02_PM_ARRIVAL_80`
- `N_C02_CLOSE_90`
- `N_C02_COMPLETE_99`
**Scene Cue**
- `CUE_C02_SHELF_WOBBLE`
- `CUE_C02_DAMP_BACK_FLOOR`
- `CUE_C02_OLD_LABELS`
- `CUE_C02_BOXES_IN_AISLE`
- 기존 `CUE_C02_ERASED_MARK_01` 유지
`N_C02_RECONVERGE_90`은 v1 historical graph의 ID로 보존하고 새 콘텐츠에 재사용하지 않는다. v2 공통 마무리는 `N_C02_CLOSE_90`이다.
<callout icon="🟡" color="yellow_bg">
	**OWNER APPROVED / ENUM · STABLE ID REGISTRY v1.0 LOCKED — 2026-09-14**
	<mention-page url="https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec">11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception</mention-page>의 Stable ID 원칙을 실제 구현 Registry로 내린다. 이 문서에서 잠그는 것은 **직업·능력치·Style·CoreMode·NodeType·ResultOperation 등 유한 Enum과 C01\~C20 Event ID, Actor 참조 ID, 공통 Prefix/버전/마이그레이션 규칙**이다. 표시 문구가 바뀌어도 Save·Memory·Callback이 참조하는 ID는 바꾸지 않는다.
</callout>
## 2026-09-20 Owner 승인 — 개인수련 해금 증거와 카드 추가
- Owner가 개인수련 전부 구현을 요청하고, 아래 해금 증거 3개에 “3개 ID 채택 승인”으로 명시 승인했다.
- `BOOK_KNOWLEDGE_PRIMER`: 《기초 학문 입문서》. 기존 PlayerState.InventoryIds에 실제 책 구매가 완료됐을 때만 기록한다.
- `BOOK_OBSERVATION_METHOD`: 《관찰 기록법》. 기존 PlayerState.InventoryIds에 실제 책 구매가 완료됐을 때만 기록한다.
- `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`: 온보딩 이후 실제 일반 생활 대화 1회 완료. 기존 MemoryState.GlobalTags를 사용한다. 첫 촌장 필수 대화와 Core 완료는 제외한다.
- `ACT_TRAIN_SELF_KNOWLEDGE_BASIC` → 읽고 요약하기 / STAT_KNOWLEDGE / 첫 번째 책 소유.
- `ACT_TRAIN_SELF_OBSERVATION_BASIC` → 관찰기록법 따라하기 / STAT_OBSERVATION / 두 번째 책 소유.
- `ACT_TRAIN_SELF_EMPATHY_BASIC` → 대화 되짚어보기 / STAT_EMPATHY / 위 일반 생활 대화 완료 태그.
- `ACT_TRAIN_SELF_CREATIVITY_BASIC` → 짧은 이야기·도안 만들기 / STAT_CREATIVITY / 별도 해금 증거 없음.
- 네 Card는 기존 후보를 이번 개인수련 구현 요청 범위에서 채택한다. 다른 활동 후보의 일괄 승인이 아니다. 기존 체력·기민·재주·집휴식 ID는 유지한다.
- 실제 구매·일반 대화 완료 흐름은 후속 구현이다. 메뉴 열기·카드 클릭·Core 완료로 책/태그를 지급하지 않는다. 해금 검사는 읽기 전용이다.
- ID 추가에 따라 Registry Version은 3. Core Content Schema는 1, RunState 필드 구조는 그대로이므로 SaveVersion은 8 유지.
## 2026-09-20 Owner 승인 — 방문 Card 13개 채택
Owner가 LIFE-04-01 연결표의 ACT_VISIT_\* 13개 채택 질문에 “승인할게 진행하자.”로 승인했다. 아래는 후보에서 승인으로 전환한다. 기존 NPC Stable ID와 동일 접미사로 연결하며 다른 활동 후보를 포함하지 않는다.
- ACT_VISIT_CHIEF → NPC_CHIEF
- ACT_VISIT_GUARD → NPC_GUARD
- ACT_VISIT_SCRIBE → NPC_SCRIBE
- ACT_VISIT_STOREKEEPER → NPC_STOREKEEPER
- ACT_VISIT_MERCHANT → NPC_MERCHANT
- ACT_VISIT_HERBALIST → NPC_HERBALIST
- ACT_VISIT_INNKEEPER → NPC_INNKEEPER
- ACT_VISIT_BLACKSMITH → NPC_BLACKSMITH
- ACT_VISIT_TAILOR → NPC_TAILOR
- ACT_VISIT_INSTRUCTOR → NPC_INSTRUCTOR
- ACT_VISIT_HUNTER → NPC_HUNTER
- ACT_VISIT_MUSICIAN → NPC_MUSICIAN
- ACT_VISIT_COACHMAN → NPC_COACHMAN
방문 기본 흐름은 계획→실행→완료 이력 저장/재개다. 실제 일반 대화 완료·책 구매·Familiarity/Stage Resolver는 별도 후속 기능이며 방문 receipt만으로 승인된 대화 태그/Trust/Stage를 자동 지급하지 않는다. Registry Version4, Core Content Schema1. 기존 저장 구조 사용 시 SaveVersion8 유지.
# 0. 핵심 원칙
1. **Save에 숫자 enum ordinal을 저장하지 않는다.** `0/1/2` 같은 순번은 코드 리팩터링 때 의미가 바뀔 수 있다.
2. Save·데이터 파일·Memory·Callback의 권위값은 **Stable String ID**다.
3. C# enum은 편의 타입이며, 직렬화 시에는 이름/Stable ID로 변환한다.
4. 한 번 실제 Save에 기록된 ID는 표시명·대사·정본 제목이 바뀌어도 재사용하거나 다른 의미로 바꾸지 않는다.
5. 폐기된 ID는 삭제 후 재사용하지 않고 `DEPRECATED` Tombstone 또는 Migration Alias로 보존한다.
6. `C01~C20`, Branch `A/B/C/D`는 서사 위치와 저장 이력이므로 영구 슬롯으로 취급한다.
7. 직업·능력치·Style은 서로 다른 namespace를 사용한다. `LEADER` Job과 `LEADERSHIP` Stat처럼 의미가 가까워도 ID를 공유하지 않는다.
# 1. Registry Version
```plain text
STABLE_ID_REGISTRY_VERSION = 5
CORE_CONTENT_SCHEMA_VERSION = 1
```
- `STABLE_ID_REGISTRY_VERSION`: ID 추가·Alias·폐기 규칙이 바뀔 때 증가.
- `CORE_CONTENT_SCHEMA_VERSION`: CoreEventDefinition의 필드 구조가 바뀔 때 증가.
- 단순 대사/표시문구 수정은 Registry Version을 올리지 않는다.
# 2. Prefix Registry
<table fit-page-width="true" header-row="true">
<tr>
<td>대상</td>
<td>Prefix</td>
<td>예시</td>
</tr>
<tr>
<td>Core/Event</td>
<td>`EV_`</td>
<td>`EV_CORE_C01`</td>
</tr>
<tr>
<td>Graph Node</td>
<td>`N_`</td>
<td>`N_C01_OPEN_00`</td>
</tr>
<tr>
<td>Choice Set</td>
<td>`SET_`</td>
<td>`SET_C01_RESP`</td>
</tr>
<tr>
<td>Choice Option</td>
<td>`CHO_`</td>
<td>`CHO_C01_RESP_A`</td>
</tr>
<tr>
<td>Stat Gate</td>
<td>`GATE_`</td>
<td>`GATE_C01_A_CRAFT_BASIC`</td>
</tr>
<tr>
<td>Result State</td>
<td>`RES_`</td>
<td>`RES_C01_A_DEEP`</td>
</tr>
<tr>
<td>Dialogue Block/Variant</td>
<td>`DLG_`</td>
<td>`DLG_C01_GAIUS_NAME_01`</td>
</tr>
<tr>
<td>Scene Cue</td>
<td>`CUE_`</td>
<td>`CUE_C02_ERASED_MARK_01`</td>
</tr>
<tr>
<td>Result Operation</td>
<td>`OP_`</td>
<td>`OP_C01_A_ADD_JOB`</td>
</tr>
<tr>
<td>Memory Tag</td>
<td>`MEM_`</td>
<td>`MEM_C01_NAME_RECOGNIZED_LOCAL`</td>
</tr>
<tr>
<td>Story/World Flag</td>
<td>`FLAG_`</td>
<td>`FLAG_STORY_C05_ERASURE_CONFIRMED`</td>
</tr>
<tr>
<td>Story Reveal</td>
<td>`REVEAL_`</td>
<td>`REVEAL_C08_APOLOGY_FRAGMENT`</td>
</tr>
<tr>
<td>Cast Definition</td>
<td>`CAST_`</td>
<td>`CAST_C01_MAIN`</td>
</tr>
<tr>
<td>Physical State</td>
<td>`PHY_`</td>
<td>`PHY_C01_WATERWAY_START`</td>
</tr>
<tr>
<td>Participation Context</td>
<td>`PART_`</td>
<td>`PART_C02_WAREHOUSE_MAINTENANCE`</td>
</tr>
<tr>
<td>Location</td>
<td>`LOC_`</td>
<td>`LOC_...` — Location Bible에서 실제 값 등록</td>
</tr>
<tr>
<td>Reward</td>
<td>`REWARD_`</td>
<td>`REWARD_C01_BASE`</td>
</tr>
<tr>
<td>Trust Evidence</td>
<td>`TRUST_`</td>
<td>`TRUST_CORE_C01_SHARED_INCIDENT`</td>
</tr>
<tr>
<td>Promise</td>
<td>`PROMISE_`</td>
<td>`PROMISE_...`</td>
</tr>
<tr>
<td>Localization Text Key</td>
<td>`TXT_`</td>
<td>`TXT_C01_RESP_A`</td>
</tr>
</table>
# 3. JobId — 10직업 Stable Registry
<mention-page url="https://app.notion.com/p/3d65072731a7812d893dc5db5cd7897a"/>의 10직업 정체성을 그대로 사용한다.
<table fit-page-width="true" header-row="true">
<tr>
<td>C# Enum Label</td>
<td>Serialized Stable ID</td>
<td>표시명</td>
</tr>
<tr>
<td>`GUARDIAN`</td>
<td>`JOB_GUARDIAN`</td>
<td>수호자</td>
</tr>
<tr>
<td>`HEALER`</td>
<td>`JOB_HEALER`</td>
<td>치유자</td>
</tr>
<tr>
<td>`PIONEER`</td>
<td>`JOB_PIONEER`</td>
<td>개척자</td>
</tr>
<tr>
<td>`ARTISAN`</td>
<td>`JOB_ARTISAN`</td>
<td>장인</td>
</tr>
<tr>
<td>`INVENTOR`</td>
<td>`JOB_INVENTOR`</td>
<td>발명가</td>
</tr>
<tr>
<td>`TRADER`</td>
<td>`JOB_TRADER`</td>
<td>교역가</td>
</tr>
<tr>
<td>`PROPHET`</td>
<td>`JOB_PROPHET`</td>
<td>예언자</td>
</tr>
<tr>
<td>`MESSENGER`</td>
<td>`JOB_MESSENGER`</td>
<td>전령</td>
</tr>
<tr>
<td>`BARD`</td>
<td>`JOB_BARD`</td>
<td>음유시인</td>
</tr>
<tr>
<td>`LEADER`</td>
<td>`JOB_LEADER`</td>
<td>지도자</td>
</tr>
</table>
**규칙:** UI에는 Stable ID를 노출하지 않는다. 엔딩 이름이 추후 문학적으로 다듬어져도 위 ID는 유지한다.
# 4. StatId — 9능력치 Stable Registry
<mention-page url="https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462"/>의 9능력치 Current Implementation Override를 따른다.
<table fit-page-width="true" header-row="true">
<tr>
<td>C# Enum Label</td>
<td>Serialized Stable ID</td>
<td>표시명</td>
</tr>
<tr>
<td>`STAMINA`</td>
<td>`STAT_STAMINA`</td>
<td>체력(힘)</td>
</tr>
<tr>
<td>`KNOWLEDGE`</td>
<td>`STAT_KNOWLEDGE`</td>
<td>지식(지혜)</td>
</tr>
<tr>
<td>`AGILITY`</td>
<td>`STAT_AGILITY`</td>
<td>기민(민첩)</td>
</tr>
<tr>
<td>`CRAFT`</td>
<td>`STAT_CRAFT`</td>
<td>재주</td>
</tr>
<tr>
<td>`OBSERVATION`</td>
<td>`STAT_OBSERVATION`</td>
<td>관찰(탐구)</td>
</tr>
<tr>
<td>`EMPATHY`</td>
<td>`STAT_EMPATHY`</td>
<td>공감(수완)</td>
</tr>
<tr>
<td>`LEADERSHIP`</td>
<td>`STAT_LEADERSHIP`</td>
<td>통솔</td>
</tr>
<tr>
<td>`CREATIVITY`</td>
<td>`STAT_CREATIVITY`</td>
<td>창의(표현)</td>
</tr>
<tr>
<td>`INTUITION`</td>
<td>`STAT_INTUITION`</td>
<td>직감(판단)</td>
</tr>
</table>
- `JOB_LEADER`와 `STAT_LEADERSHIP`은 의도적으로 별개다.
- `JOB_ARTISAN`과 `STAT_CRAFT`도 별개다.
- 과거 후보 `STR/KNOW/AGI/...` 축약어는 아직 Save에 사용되지 않았으므로 이 Registry 승인 시 폐기한다.
# 5. Style Registry
## StyleAxis
```plain text
AXIS_EI
AXIS_SN
AXIS_TF
AXIS_JP
```
## StyleSide
```plain text
STYLE_E
STYLE_I
STYLE_S
STYLE_N
STYLE_T
STYLE_F
STYLE_J
STYLE_P
```
- Axis와 Side를 하나의 enum으로 합치지 않는다.
- Observation에는 `axis + side`를 같이 저장해 잘못된 조합을 Validator가 잡을 수 있게 한다.
- 유효 조합: EI→E/I, SN→S/N, TF→T/F, JP→J/P.
# 6. CoreMode — LOCKED 값 그대로
```plain text
STANDARD
NARRATIVE_BREAK
FINALE_PAYOFF
```
- C01\~C18 = `STANDARD`.
- C19 = `NARRATIVE_BREAK`.
- C20 = `FINALE_PAYOFF`.
- 새 Mode가 필요해도 기존 값을 재정의하지 않고 추가한다.
# 7. CoreNodeType — LOCKED 값 그대로
```plain text
SCENE
RESPONSIBILITY_CHOICE
STYLE_CHOICE
STAT_GATE_BASIC
STAT_ACTION_BASIC
STAT_GATE_DEEP
STAT_ACTION_DEEP
NARRATIVE_CHOICE
RESULT
RECONVERGE
FINALE_PAYOFF
COMPLETE
```
**권장 C# 규칙:** enum의 첫 값으로 `NONE = 0`을 둘 수 있으나 Save에는 `NONE` ordinal을 저장하지 않는다.
# 8. StatDepthStage
```plain text
NONE
BASIC
DEEP
```
- `NONE`: 2차 Style 이후 Result로 종료되거나 C19처럼 Stat Depth가 없는 경우.
- `BASIC`: Basic Gate 행동까지 실제 수행.
- `DEEP`: 같은 Stat의 Deep 행동까지 실제 수행.
# 9. ResultOperationType — LOCKED Registry
```plain text
ADD_JOB_SELECTION
ADD_STYLE_OBSERVATION
SET_EVENT_RESULT
SET_MEMORY_TAG
SET_NPC_MEMORY_TAG
SET_FRIEND_MEMORY_TAG
ADD_TRUST_EVIDENCE
SET_WORLD_FLAG
SET_STORY_REVEAL
SET_LOCATION_STATE
ADD_REWARD
SET_PROMISE_STATE
WRITE_HISTORY_LOG
```
- Operation 이름은 **무엇을 저장하는지**만 표현한다. 특정 Core명은 OperationType에 넣지 않는다.
- C19/C20에서 `ADD_JOB_SELECTION`, `ADD_STYLE_OBSERVATION` 사용 시 Validator ERROR.
# 10. SceneCue Enum
## SceneCueType
```plain text
AMBIENT
FOCUS
SFX
ACTOR_ACTION
OBJECT_STATE
```
## AttentionPolicy
```plain text
AMBIENT
NORMAL
FOCUS
```
- `cueType`과 `attentionPolicy`는 별개다. 예: `OBJECT_STATE + AMBIENT`가 C02 지워진 흔적.
# 11. EndingResultMode
```plain text
SINGLE_PATH
CLOSE_TWO_PATHS
```
- `SINGLE_PATH`: 최종 1위 직업 하나.
- `CLOSE_TWO_PATHS`: 최고 두 JobAffinity 차이 `≤ 0.015`.
- `CLOSE_TWO_PATHS`는 한 직업을 내부적으로 몰래 승자로 만들지 않는다.
# 12. Core Event Stable IDs — C01\~C20
<mention-page url="https://app.notion.com/p/3da5072731a781159054eb3f87a3aed3"/>의 Core20 현재 제목을 기준으로 등록한다.
<table fit-page-width="true" header-row="true">
<tr>
<td>Core</td>
<td>Stable Event ID</td>
<td>현재 표시 제목</td>
<td>CoreMode</td>
</tr>
<tr>
<td>C01</td>
<td>`EV_CORE_C01`</td>
<td>물이 넘친 날</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C02</td>
<td>`EV_CORE_C02`</td>
<td>내 이름을 걸고</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C03</td>
<td>`EV_CORE_C03`</td>
<td>빠진 노래</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C04</td>
<td>`EV_CORE_C04`</td>
<td>첫눈의 손님</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C05</td>
<td>`EV_CORE_C05`</td>
<td>없어진 목적지</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C06</td>
<td>`EV_CORE_C06`</td>
<td>버려진 원정 쉼터</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C07</td>
<td>`EV_CORE_C07`</td>
<td>꺼진 이름</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C08</td>
<td>`EV_CORE_C08`</td>
<td>돌아오지 않은 편지</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C09</td>
<td>`EV_CORE_C09`</td>
<td>옛 원정대원 하타</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C10</td>
<td>`EV_CORE_C10`</td>
<td>벼랑 아래의 야영지</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C11</td>
<td>`EV_CORE_C11`</td>
<td>한 사람 몫의 식량</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C12</td>
<td>`EV_CORE_C12`</td>
<td>마지막에 남은 사람</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C13</td>
<td>`EV_CORE_C13`</td>
<td>이름 없는 길지기</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C14</td>
<td>`EV_CORE_C14`</td>
<td>없어져야 할 기록</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C15</td>
<td>`EV_CORE_C15`</td>
<td>죽은 사람의 목격담</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C16</td>
<td>`EV_CORE_C16`</td>
<td>두 개의 역사</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C17</td>
<td>`EV_CORE_C17`</td>
<td>누가 책임질 건데?</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C18</td>
<td>`EV_CORE_C18`</td>
<td>내 이름을 지키는 법</td>
<td>STANDARD</td>
</tr>
<tr>
<td>C19</td>
<td>`EV_CORE_C19`</td>
<td>내 이름이 사라진 날</td>
<td>NARRATIVE_BREAK</td>
</tr>
<tr>
<td>C20</td>
<td>`EV_CORE_C20`</td>
<td>길</td>
<td>FINALE_PAYOFF</td>
</tr>
</table>
**중요:** 제목이 나중에 다듬어져도 `EV_CORE_Cxx`는 절대 변경하지 않는다.
# 13. Actor Stable IDs — 기존 12 ID 보존 + 마부 공식 ID 변경
기존 13 NPC 중 **12개 Stable ID는 Character Bible의 값을 그대로 보존**한다. 마부 가이오는 Owner 결정으로 **`NPC_COACHMAN`****을 공식 Stable ID로 사용**한다. 기존 후보 `NPC_MARBU`는 Unity Runtime/Save 구현 전에 폐기된 문서 후보로 취급한다.
<table fit-page-width="true" header-row="true">
<tr>
<td>Stable ID</td>
<td>직책 / 현행 이름</td>
</tr>
<tr>
<td>`NPC_CHIEF`</td>
<td>촌장 이드로</td>
</tr>
<tr>
<td>`NPC_GUARD`</td>
<td>마을경비 브나야</td>
</tr>
<tr>
<td>`NPC_SCRIBE`</td>
<td>서기관 바룩</td>
</tr>
<tr>
<td>`NPC_STOREKEEPER`</td>
<td>창고지기 요안나</td>
</tr>
<tr>
<td>`NPC_MERCHANT`</td>
<td>시장상인 루디아</td>
</tr>
<tr>
<td>`NPC_HERBALIST`</td>
<td>약초사 뵈뵈</td>
</tr>
<tr>
<td>`NPC_INNKEEPER`</td>
<td>여관주인 마르다</td>
</tr>
<tr>
<td>`NPC_BLACKSMITH`</td>
<td>대장장이 후람</td>
</tr>
<tr>
<td>`NPC_TAILOR`</td>
<td>재봉사 다비다</td>
</tr>
<tr>
<td>`NPC_INSTRUCTOR`</td>
<td>교관 디도</td>
</tr>
<tr>
<td>`NPC_HUNTER`</td>
<td>사냥꾼 에단</td>
</tr>
<tr>
<td>`NPC_MUSICIAN`</td>
<td>악사 로다</td>
</tr>
<tr>
<td>`NPC_COACHMAN`</td>
<td>마부 가이오</td>
</tr>
</table>
`NPC_COACHMAN`을 마부 가이오의 **공식 Stable ID**로 사용한다. 기존 후보 `NPC_MARBU`는 구현 전 문서 단계에서 폐기하며 Runtime/Save에 사용하지 않는다.
# 14. Friend Stable IDs — 신규 등록 후보
기존 문서에서 세 친구용 Stable Runtime ID는 별도 LOCK되어 있지 않았으므로 이 단계에서 아래를 최초 등록한다.
```plain text
FRIEND_URIYA
FRIEND_DEBORAH
FRIEND_TIMOTHY
```
- 숫자 관계치가 없는 FriendState의 key로 사용한다.
- 캐릭터 표시명이 바뀌지 않더라도 ID는 영구 식별자로 취급한다.
- Player는 `PLAYER` 예약 ID를 사용하며 NPC/Friend namespace에 넣지 않는다.
# 15. Location Stable IDs — 첫 구현 등록
C01·C02 실제 데이터 샘플 Owner 승인으로 아래 장소 ID를 중앙 Registry에 등록한다.
```plain text
LOC_OUTER_WATERWAY_CROSSING
LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03
```
- `LOC_OUTER_WATERWAY_CROSSING`: C01 외곽 농로·공동 물길 건넘목.
- `LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03`: C02 공동창고 남쪽 일반보관 3구역.
- 표시 이름이나 아트 구성이 나중에 다듬어져도 위 Stable ID는 유지한다.
- 세부 장소 ID는 실제 Runtime 데이터 샘플에서 처음 필요해질 때만 추가하며, 예상만으로 미리 대량 생성하지 않는다.
# 16. Branch Slot Registry
```plain text
BRANCH_A
BRANCH_B
BRANCH_C
BRANCH_D
```
실제 Choice ID에는 축약 슬롯을 유지한다.
```plain text
CHO_C02_RESP_A
CHO_C02_RESP_B
CHO_C02_RESP_C
CHO_C02_RESP_D
```
- A/B/C/D는 **UI 순번이 아니라 저장 슬롯**이다.
- UI에서 카드 순서를 바꿔도 Branch ID는 바꾸지 않는다.
# 17. Migration Alias Contract
```plain text
StableIdAlias
- oldId
- newId
- introducedSaveVersion
- deprecatedAfterVersion?
- reason
```
규칙:
- 출시 전이라도 테스트 Save를 유지해야 하는 시점부터 Alias를 사용한다.
- Alias chain은 한 단계만 허용한다. `A→B→C`가 생기면 즉시 `A→C`, `B→C`로 평탄화한다.
- 이미 다른 의미로 쓰인 ID로 Alias하지 않는다.
- 폐기 ID는 새 콘텐츠에 재사용 금지.
# 18. Build Validator — Registry 단계 필수 검사
1. Stable ID 전체 중복 → **ERROR**.
2. Prefix와 데이터 타입 불일치 → **ERROR**.
3. C01\~C20 Event ID 누락 → **ERROR**.
4. C19 CoreMode가 NARRATIVE_BREAK가 아님 → **ERROR**.
5. C20 CoreMode가 FINALE_PAYOFF가 아님 → **ERROR**.
6. Job 10종 / Stat 9종 / Style Side 8종 누락 → **ERROR**.
7. StyleAxis와 Side 불가능 조합 → **ERROR**.
8. Deep이 Basic과 다른 Stat ID 사용 → **ERROR**.
9. 기존 NPC ID를 이름 기반 새 ID로 중복 등록 → **ERROR**.
10. deprecated ID 재사용 → **ERROR**.
11. enum ordinal만 Save에 기록하는 Serializer → **ERROR**.
# 19. Unity 구현 시 권장 형태 — 아직 코드 LOCK 아님
```plain text
Serialized data/save:
  "jobId": "JOB_ARTISAN"
  "statId": "STAT_CRAFT"
  "axis": "AXIS_JP"
  "side": "STYLE_J"

Runtime typed layer:
  JobId.ARTISAN
  StatId.CRAFT
  StyleAxis.JP
  StyleSide.J
```
**권위값은 위 문자열 Registry다.** enum 숫자는 구현 편의값일 뿐 콘텐츠의 영구 ID가 아니다.
# 20. Step 1 Exit Gate
아래가 모두 PASS하면 Step 1을 LOCK하고 Step 2 `EndingTuningData`로 이동한다.
- 10 Job ID가 현행 직업과 1:1 대응.
- 9 Stat ID가 Current 10\~100 SSOT와 1:1 대응.
- Style Axis/Side 구조가 Style Bible과 일치.
- CoreMode/NodeType/ResultOperation이 11-3-1 Contract와 일치.
- EV_CORE_C01\~C20이 Story Beat 정본과 일치.
- 기존 12 NPC ID를 보존하고, 마부 가이오는 `NPC_COACHMAN`을 공식 ID로 사용.
- 세 친구 Runtime ID를 신규 등록.
- Save가 enum ordinal에 의존하지 않음.
- Migration Alias 정책이 존재.
# Owner Approval — LOCKED
- Job Stable ID는 `JOB_*`, Stat은 `STAT_*`, Style은 `AXIS_* / STYLE_*`로 분리 — **LOCKED**.
- 9 Stat 영문 ID는 `STAMINA / KNOWLEDGE / AGILITY / CRAFT / OBSERVATION / EMPATHY / LEADERSHIP / CREATIVITY / INTUITION` — **LOCKED**.
- 기존 12 NPC Stable ID는 보존하고, 마부 가이오는 `NPC_COACHMAN`으로 변경 — **OWNER OVERRIDE LOCKED**.
- 세 친구는 `FRIEND_URIYA / FRIEND_DEBORAH / FRIEND_TIMOTHY`를 최초 Stable ID로 사용 — **LOCKED**.
- C01\~C20은 `EV_CORE_C01`\~`EV_CORE_C20`을 영구 Event ID로 사용 — **LOCKED**.
- Save/Data의 권위값은 enum ordinal이 아니라 Stable String ID — **LOCKED**.
- **STEP 1 PASS.** 다음 단계는 `EndingTuningData v0.1` 작성.
# 2026-09-14 C19·C20 추가 Stable ID — LOCKED
C19·C20 실제 데이터 샘플 Owner 승인으로 아래 내부 식별값을 추가한다.
```plain text
NPC_HATA
NPC_ERASED_NAME
LOC_OLD_EXPEDITION_SHELTER
LOC_PATHLESS_PLACE
```
- `NPC_HATA`: 옛 원정대원 하타의 Runtime 식별값.
- `NPC_ERASED_NAME`: 본편에서 실명이 공개되지 않는 `지워진 이름` 인물의 내부 식별값. UI 표시명이 아니다.
- `LOC_OLD_EXPEDITION_SHELTER`: C06과 C19에서 사용하는 버려진 옛 원정 쉼터.
- `LOC_PATHLESS_PLACE`: C20 초반 `길이 없는 곳` 장면의 장소 식별값.
- 장면별 장소는 `CoreNode.sceneLocationId` 1칸으로 참조하며, 한 장면에 여러 Location ID를 배열로 넣지 않는다.
# 17. U4-02 C01 Result Stable ID Addendum — OWNER APPROVED / LOCKED — 2026-09-15
<callout icon="🔒" color="green_bg">
	**OWNER APPROVED / C01 U4-02 RESULT IDS LOCKED — 2026-09-15**
	U4-01 Unity End-to-End Audit 결과와 C01 Runtime Data Sample v1.0 LOCKED의 U4-02 Handoff를 반영한다. 아래 ID는 Save·EventMemory·Callback이 참조할 C01 Stable ID로 등록하며 다른 의미로 재사용하지 않는다.
</callout>
## 17-1. Result Node
```plain text
N_C01_B_RESULT_BASIC
```
- `N_C01_B_BASIC_ACTION` 뒤의 체력16 Basic 성공 Result Node.
- 다음: `N_C01_RECOVERY_00`.
## 17-2. Result State
```plain text
RES_C01_A_BASIC
RES_C01_B_STYLE_ONLY
RES_C01_B_BASIC
RES_C01_C_BASE
RES_C01_D_BASE
```
기존 LOCKED Result State인 `RES_C01_A_STYLE_ONLY`, `RES_C01_A_DEEP`와 함께 C01 완료 경로에서 사용한다.
## 17-3. C01 Stat Variant 저장 규칙
```plain text
A Craft<16   → NONE
A Craft16    → RES_C01_A_BASIC
A Craft28    → RES_C01_A_DEEP
B Stamina<16 → NONE
B Stamina16  → RES_C01_B_BASIC
C            → NONE
D            → NONE
```
`statVariantId`와 `resultStateId`가 C01 Basic/Deep에서 동일한 Stable ID를 사용할 수 있다는 기존 Runtime Contract의 중복 허용 해석을 따른다.
# U4-03 Additive Registry — C01 Completion Memory — 2026-09-16
아래 ID를 C01 현행 Unity 구현에서 사용하는 Stable ID로 등록한다.
```plain text
Memory
MEM_C01_WATERWAY_RESPONSIBILITY

ResultOperation
OP_C01_SET_WATERWAY_RESPONSIBILITY
```
- `MEM_C01_NAME_RECOGNIZED_LOCAL`은 기존 정본을 그대로 사용한다.
- 가이오 Branch Memory는 Narrative 표기 `GAIUS_MEM_C01_*`와 이전 Runtime 후보 `MEM_NPC_COACHMAN_C01_*`가 충돌하므로 이번 Registry에는 추가하지 않는다.
- Familiarity/Trust Stage 값은 이 Additive Registry의 대상이 아니다.
# U5-02 Additive Registry — C01 Gaius/NPC Coachman Branch Memory — 2026-09-16
<callout icon="🔒" color="green_bg">
	**OWNER IMPLEMENTATION LOCK — Runtime/Save 권위 Stable ID를 ****`MEM_NPC_COACHMAN_C01_*`****로 통일한다.** Memory Tag Registry의 `MEM_` prefix와 C01 Runtime Actor ID `NPC_COACHMAN`을 따른다.
</callout>
```plain text
NPC Memory Tag
MEM_NPC_COACHMAN_C01_ARTISAN
MEM_NPC_COACHMAN_C01_GUARDIAN
MEM_NPC_COACHMAN_C01_TRADER
MEM_NPC_COACHMAN_C01_MESSENGER

Completion Operation Identity
OP_C01_SET_COACHMAN_BRANCH_MEMORY
```
- Narrative 문서의 `GAIUS_MEM_C01_ARTISAN / GUARDIAN / TRADER / MESSENGER`는 사람이 읽는 **authoring alias**로 보존한다.
- Save, Condition, Callback, Runtime Resolver는 위 `MEM_NPC_COACHMAN_C01_*`만 권위값으로 사용한다.
- Branch Memory는 Job/Style/Stat 점수 보너스가 아니다. 선택한 책임의 구체 기억만 남긴다.
- A의 Style-only/Basic/Deep은 모두 `...ARTISAN`, B의 Style-only/Basic은 모두 `...GUARDIAN`으로 동일하다.
# U5-03 Additive Registry — Gaius C01 History Callback — 2026-09-16
```plain text
Dialogue Block
DLG_COACHMAN_C01_HISTORY_CALLBACK

Dialogue Variant
DLG_COACHMAN_C01_CALLBACK_ARTISAN
DLG_COACHMAN_C01_CALLBACK_GUARDIAN
DLG_COACHMAN_C01_CALLBACK_TRADER
DLG_COACHMAN_C01_CALLBACK_MESSENGER
DLG_COACHMAN_C01_CALLBACK_NONE
```
- 위 ID는 C01 이후 가이오의 History Callback 전용 Stable ID다.
- Branch Memory 권위값은 기존 U5-02 LOCK의 `MEM_NPC_COACHMAN_C01_*`를 그대로 사용한다.
- 표시 문구가 다듬어져도 Save/Condition이 참조하는 Memory Stable ID는 변경하지 않는다.
# U5-04 Additive Registry — Gaius Relation + Memory Integrated Callback — 2026-09-16
```plain text
Dialogue Block
DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK

Dialogue Variant
DLG_COACHMAN_C01_RM_UNKNOWN_NONE
DLG_COACHMAN_C01_RM_KNOWN_NONE
DLG_COACHMAN_C01_RM_ARTISAN_UNKNOWN
DLG_COACHMAN_C01_RM_ARTISAN_KNOWN
DLG_COACHMAN_C01_RM_GUARDIAN_UNKNOWN
DLG_COACHMAN_C01_RM_GUARDIAN_KNOWN
DLG_COACHMAN_C01_RM_TRADER_UNKNOWN
DLG_COACHMAN_C01_RM_TRADER_KNOWN
DLG_COACHMAN_C01_RM_MESSENGER_UNKNOWN
DLG_COACHMAN_C01_RM_MESSENGER_KNOWN
```
- `UNKNOWN/KNOWN`은 가이오 관계 Stage의 이름 기억 상태를 나타내는 Dialogue Variant 식별자일 뿐 관계 점수를 저장하는 ID가 아니다.
- Branch Memory 권위값은 기존 `MEM_NPC_COACHMAN_C01_*`를 그대로 사용한다.
# C02-03 Additive Registry — Responsibility JobEvidence — OWNER APPROVED / LOCKED — 2026-09-18
Owner 승인으로 다음 Result Operation Stable ID 4개를 등록한다. 기존 C02 Responsibility Choice 및 Branch 연결은 변경하지 않는다. ID 추가 시 Registry Version을 증가시키는 §1 규칙에 따라 현행 누적 등록본을 revision 2로 기록한다. 이전 Addendum 원문은 보존하며 Core Content Schema Version 1과 SaveVersion 3은 유지한다.
```plain text
OP_C02_A_ADD_JOB → ADD_JOB_SELECTION / JOB_ARTISAN  / EV_CORE_C02 / CHO_C02_RESP_A / N_C02_A_ENTER
OP_C02_B_ADD_JOB → ADD_JOB_SELECTION / JOB_GUARDIAN / EV_CORE_C02 / CHO_C02_RESP_B / N_C02_B_ENTER
OP_C02_C_ADD_JOB → ADD_JOB_SELECTION / JOB_TRADER   / EV_CORE_C02 / CHO_C02_RESP_C / N_C02_C_ENTER
OP_C02_D_ADD_JOB → ADD_JOB_SELECTION / JOB_INVENTOR / EV_CORE_C02 / CHO_C02_RESP_D / N_C02_D_ENTER
value: ""
```
- 해당 ENTER에서만 JobEvidence를 기록하며 동일 Operation 재적용 및 동일 사건의 중복 Primary Job을 막는다.
- 기존 Operation 타입을 사용한다. 신규 enum, 저장 필드 또는 SaveVersion 변경은 없다. SaveVersion은 3이다.
- Style Choice Set/Choice ID와 최종 대사는 이번 등록에 포함되지 않는다.
- 상세 실행 경계: <mention-page url="https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9"/>의 C02-03 Handoff.
<page url="https://app.notion.com/p/3f25072731a78136b5f5cffbe678f41f">CURRENT C06\~C18·Full18 달력 ID 참조·위임 채택 대장 — 2026-10-07</page>
</content>
</page>
