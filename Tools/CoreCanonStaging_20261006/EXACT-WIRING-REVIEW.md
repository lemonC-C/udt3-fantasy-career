# C01/C02 exact 연결표 — 2026-10-06

상태: **REVIEW / 연결 준비 자료**. 새 게임 Stable ID를 만들거나 승인하지 않았다. 이 문서와 부속 JSON만 추가했으며 Runtime·Production Asset·Owner Save·Notion·기존 Registry ledger를 변경하지 않았다. 저장은 SaveVersion14를 유지한다.

최신 책임·방법·Basic/Deep **의미는 8책임 모두 확정**되어 있다. 모든 새 Runtime 연결이 승인·구현되었다는 뜻은 아니다. 기존 exact 문자열의 출처 회수 공백, 새 v6 REVIEW 문자열, 실제 연결 정책 공백을 분리한다.

## 1. 원문 권위와 이번 회수 결과

- [Phase7 Owner Locked 선택 원문](C:/Users/미디어사역자/Downloads/UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt)의 전체 SHA-256: `5f6d1544c0407cb230638507b1ce790f5d23f75e427dfec9a55102232a77b7d8`.
- [C01 Runtime v1.0 LOCKED](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b)는 기존 A=장인/B=수호자 identity, Choice/Entry/Job/Stat/Result/Memory와 과거 JP/SN 축을 확인하는 출처다.
- [C02 Runtime v2.0 LOCKED](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0) §3은 A/B/C/D 슬롯과 기존 CHO 문자열 유지, `contentVersion=2`의 새 책임 의미, 옛 B 수호자/D 발명가 기록 소급 재해석 금지를 명시한다. §4의 지도자/전령 Job Operation은 이미 승인된 값이다.
- [기존 Registry v5](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)는 C02 v2 exact Operation/Set/Choice/Gate/Result/Memory/Graph ID를 명시한다. 페이지 하단 옛 v1 Addendum의 B 수호자/D 발명가 의미는 상단 v5 현행값을 덮어쓰지 않는다.
- [최신 C02 Migration Audit](https://app.notion.com/p/3f05072731a78169aa33eb9457a9bfde)는 v2의 슬롯·Primary Job·Result depth·공통 Memory 유지와 B TF/C EI 교체를 명시한다. 과거 Style Observation 자동 변환은 금지다.
- [Registry v6 REVIEW](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea)는 C02 B TF/C EI의 exact 문자열을 제공하지만 최종 v6 LOCK 문서는 아니다.
- [Wiring 상위 정본](https://app.notion.com/p/3f05072731a7816292c1e3779c65f21d)의 첫 Owner Approved callout이 C01~C18 Result/Reward/Memory/Callback v1.0을 명시적으로 잠근다. [C01 Wiring](https://app.notion.com/p/3f05072731a7815b839be18e2284adb4)·[C02 Wiring](https://app.notion.com/p/3f05072731a7818785fef5be23bdffbd)의 남아 있는 v0.1 REVIEW 제목/말미만으로 최신 승인 의미를 미승인으로 되돌리지 않는다.
- [Y1 Primary Style](https://app.notion.com/p/3ef5072731a781eb9942deaa959f0122)와 [C01/C02 Method Execution](https://app.notion.com/p/3f05072731a7810ba837d4b232f58a0c)의 내용을 회수했다. [06-7 상위](https://app.notion.com/p/3f05072731a781888fa4fd1ebc24bc8c)는 Owner의 “지금까지 작업을 메모리해두고 잠가줘”를 인용해 전체144 Method Variant를 잠근다. 하위의 이전 REVIEW 말미는 작성시점 기록으로 남기되 기존 승인 원문을 새 반응 대사로 임의 덮어쓰지 않는다.

Notion native verification은 가져온 페이지에서 `unverified`로 표시된다. 이는 문서 내부의 명시 Owner 승인 callout과 별개다. 페이지 최신 편집 시각이나 제목만으로 승인 여부를 판단하지 않았다. 부속 JSON은 fetch 전문과 판단 근거를 함께 보존한다.

## 2. 셀 상태

| 상태 | 해석 |
|---|---|
| 의미 LOCK | 최신 책임/Method/Stat/Result 의미가 원문에 있음 |
| 기존 승인 ID | 이미 승인된 exact 문자열. 재승인 후보로 만들지 않음 |
| 기존 ID·최신 연결 미확정 | 과거 identity는 확인했으나 최신 축 교체를 적용할 정확한 연결표가 없음 |
| 구현 문자열·출처 회수 공백 | Asset에는 exact 문자열이 있으나 승인 근거를 추가 회수해야 함. 새 ID 후보와 다름 |
| v6 REVIEW | exact 문자열은 문서에 있으나 최종 Lock/수용을 완료한 값으로 취급하지 않음 |
| 명시 후보 | 원문 자체가 별도 승인 대상이라 지정. 승인 전 저장하지 않음 |
| 없음/해당 없음 | Stat/Deep이 없는 정상 책임. 새 선택을 추가하지 않음 |

## 3. 최신 8책임 요약

| Core·책임 | 최신 표시 순서 | 기존 Stable 슬롯 | Job·최신 Axis/Side | Basic → Deep | 현재와의 차이 |
|---|---:|---|---|---|---|
| C01 수호자 | 1 | B (최신 Style 연결 미확정) | `JOB_GUARDIAN` / `AXIS_JP` / `STYLE_J`, `STYLE_P` | STAT_STAMINA16 → 없음 | 기존 AXIS_SN와 충돌 |
| C01 장인 | 2 | A (최신 Style 연결 미확정) | `JOB_ARTISAN` / `AXIS_SN` / `STYLE_S`, `STYLE_N` | STAT_CRAFT16 → STAT_CRAFT28 | 기존 AXIS_JP와 충돌 |
| C01 상인 | 3 | C 유지 근거 회수 | `JOB_TRADER` / `AXIS_JP` / `STYLE_J`, `STYLE_P` | 없음 → 없음 | 축·능력 의미 유지 |
| C01 전령 | 4 | D 유지 근거 회수 | `JOB_MESSENGER` / `AXIS_TF` / `STYLE_T`, `STYLE_F` | 없음 → 없음 | 축·능력 의미 유지 |
| C02 장인 | 1 | A 유지 근거 회수 | `JOB_ARTISAN` / `AXIS_JP` / `STYLE_J`, `STYLE_P` | STAT_CRAFT16 → STAT_CRAFT28 | Style/Gate/Completion 미구현 |
| C02 지도자 | 2 | B 유지 근거 회수 | `JOB_LEADER` / `AXIS_TF` / `STYLE_T`, `STYLE_F` | 없음 → 없음 | 로컬 JOB_GUARDIAN에서 의미 변경 |
| C02 상인 | 3 | C 유지 근거 회수 | `JOB_TRADER` / `AXIS_EI` / `STYLE_E`, `STYLE_I` | 없음 → 없음 | Style/Gate/Completion 미구현 |
| C02 전령 | 4 | D 유지 근거 회수 | `JOB_MESSENGER` / `AXIS_JP` / `STYLE_J`, `STYLE_P` | 없음 → 없음 | 로컬 JOB_INVENTOR에서 의미 변경 |

**C01 표시1 수호자·표시2 장인 ≠ Branch A/B 이동 승인.** 기존 저장 슬롯 A는 장인, B는 수호자라는 과거 identity를 보존한다. 최신 장인 SN·수호자 JP의 정확한 Set/Choice/Operation 연결을 보기 좋게 순번만 바꾸어 해결하지 않는다.

## 4. JobEvidence exactly once 연결표

| Core·기존 슬롯 | 책임 Choice | 신규 목표 Job | 사용할 Operation | 적용 Entry | 상태 |
|---|---|---|---|---|---|
| C01 B | `CHO_C01_RESP_B` | `JOB_GUARDIAN` | `OP_C01_B_ADD_JOB` | `N_C01_B_APPROACH` | 기존 승인 exact tuple; 최신 Style 연결은 별도 |
| C01 A | `CHO_C01_RESP_A` | `JOB_ARTISAN` | `OP_C01_A_ADD_JOB` | `N_C01_A_APPROACH` | 기존 승인 exact tuple; 최신 Style 연결은 별도 |
| C01 C | `CHO_C01_RESP_C` | `JOB_TRADER` | `OP_C01_C_ADD_JOB` | `N_C01_C_APPROACH` | 기존 승인 exact tuple |
| C01 D | `CHO_C01_RESP_D` | `JOB_MESSENGER` | `OP_C01_D_ADD_JOB` | `N_C01_D_APPROACH` | 기존 승인 exact tuple |
| C02 A | `CHO_C02_RESP_A` | `JOB_ARTISAN` | `OP_C02_A_ADD_JOB` | `N_C02_A_ENTER` | 기존 승인 exact tuple |
| C02 B | `CHO_C02_RESP_B` | `JOB_LEADER` | `OP_C02_B_ADD_JOB_LEADER` | `N_C02_B_ENTER` | 기존 승인 exact tuple |
| C02 C | `CHO_C02_RESP_C` | `JOB_TRADER` | `OP_C02_C_ADD_JOB` | `N_C02_C_ENTER` | 기존 승인 exact tuple |
| C02 D | `CHO_C02_RESP_D` | `JOB_MESSENGER` | `OP_C02_D_ADD_JOB_MESSENGER` | `N_C02_D_ENTER` | 기존 승인 exact tuple |

위 8개 Operation은 모두 `ADD_JOB_SELECTION`, `sourceEventId=해당 Core`, `sourceChoiceId=실제 책임 Choice`, `value=""`다. Entry에서만 Primary Job 1회를 기록한다. Preview·Stat Basic/Deep·Result·공통 회복에서 추가 Job write를 만들지 않는다.

C02 `OP_C02_B_ADD_JOB`는 과거 수호자, `OP_C02_D_ADD_JOB`는 과거 발명가 Tombstone이다. 새 지도자/전령 의미로 재사용하지 않는다. `JOB_INVENTOR`를 `JOB_MESSENGER`나 `JOB_ALCHEMIST`로 Alias하지 않는다.

## 5. Style exact ID 연결 상태

| Core·기존 슬롯 | 최신 Set | Choice 2개 | Style Operation 2개 | 상태 |
|---|---|---|---|---|
| C01 B | 미확정 | 미확정<br>미확정 | 미확정<br>미확정 | 최신 exact 연결 Canon Handoff Gap |
| C01 A | 미확정 | 미확정<br>미확정 | 미확정<br>미확정 | 최신 exact 연결 Canon Handoff Gap |
| C01 C | `SET_C01_C_STYLE_JP` | `CHO_C01_C_STYLE_J`<br>`CHO_C01_C_STYLE_P` | `OP_C01_C_STYLE_J`<br>`OP_C01_C_STYLE_P` | Set 승인; Choice/Operation 출처 회수 공백 |
| C01 D | `SET_C01_D_STYLE_TF` | `CHO_C01_D_STYLE_T`<br>`CHO_C01_D_STYLE_F` | `OP_C01_D_STYLE_T`<br>`OP_C01_D_STYLE_F` | Set 승인; Choice/Operation 출처 회수 공백 |
| C02 A | `SET_C02_A_STYLE_JP` | `CHO_C02_A_STYLE_J`<br>`CHO_C02_A_STYLE_P` | `OP_C02_A_STYLE_J`<br>`OP_C02_A_STYLE_P` | 기존 승인 exact ID |
| C02 B | `SET_C02_B_STYLE_TF` | `CHO_C02_B_STYLE_T`<br>`CHO_C02_B_STYLE_F` | `OP_C02_B_STYLE_T`<br>`OP_C02_B_STYLE_F` | 새 v6 REVIEW10 중 해당5개 |
| C02 C | `SET_C02_C_STYLE_EI` | `CHO_C02_C_STYLE_E`<br>`CHO_C02_C_STYLE_I` | `OP_C02_C_STYLE_E`<br>`OP_C02_C_STYLE_I` | 새 v6 REVIEW10 중 해당5개 |
| C02 D | `SET_C02_D_STYLE_JP` | `CHO_C02_D_STYLE_J`<br>`CHO_C02_D_STYLE_P` | `OP_C02_D_STYLE_J`<br>`OP_C02_D_STYLE_P` | 기존 승인 exact ID |

C01 A/B의 빈 셀을 명명 패턴으로 채우지 않았다. C01 C/D의 Choice/Operation8개는 현행 Asset의 정확한 문자열이며 새 후보가 아니다. 기존 Runtime v1의 C/D 절에는 Set·Pole·공통 실행 Node가 있지만 이8개 exact 문자열의 승인 출처는 추가 회수 대상이다.

C02의 신규 Style exact 대상은 **10개(Set2·Choice4·Operation4)**다. W1의 `CurrentTargetReview13`과 다르다. 나머지3은 `JOB_ALCHEMIST`, `PAYOFF_C20_ALCHEMIST_A`, `PAYOFF_SET_C20_SLOT_1`이다. 과거 B EI의5개와 C JP의5개는 현재 graph에 다시 연결하지 않는다.

Style Operation은 `ADD_STYLE_OBSERVATION`, key=최신 Axis, value=선택 Side, sourceEventId=해당 Core, sourceChoiceId=해당 Method Choice다. 한 Standard Core Primary Style 정확히1회, weight1이며 Basic/Deep으로 추가 관찰하지 않는다.

## 6. 8책임 원문 및 결과·기억 상세

### C01 수호자 — 표시1 / 기존 슬롯B

**책임 원문 — 의미 LOCK:** 씻겨 나가는 길의 약한 부분을 받치고, 사람이 밟지 않을 범위를 표시해 더 무너지지 않게 해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_J`: 지킬 범위를 먼저 정하고, 받침과 표시를 차례대로 놓는다.
- B / `STYLE_P`: 가장 약한 곳부터 받치며, 물살 변화에 맞춰 표시를 이어간다.

**Basic — 의미·기존 Gate 승인:** `GATE_C01_B_STAMINA_BASIC` / `STAT_STAMINA`16. [체력16] 큰 들돌을 옮겨 약해진 밑부분 한 곳을 더 받친다.

대안: 지금 상태로 작업을 마무리한다.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 약한 가장자리 보강 + 사람이 밟지 않을 안전 범위. | `RES_C01_B_STYLE_ONLY` | `N_C01_B_RESULT_STYLE_ONLY` |
| BASIC | 큰 들돌 추가 받침. | `RES_C01_B_BASIC` | `N_C01_B_RESULT_BASIC` |

Result 상태: `ApprovedExistingResultId_LatestBindingRequiresCheck`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C01_WATERWAY_RESPONSIBILITY` · `MEM_C01_NAME_RECOGNIZED_LOCAL`.

**Branch Memory:** `MEM_NPC_COACHMAN_C01_GUARDIAN` — 선택한 책임의 기존 승인 기억1개. Stat 깊이로 차등하지 않는다.

**Graph 확인 상태:** `ApprovedExistingNodes_LatestStyleBindingGap`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C01_B_APPROACH` → `N_C01_B_STYLE` → `N_C01_B_RESULT_STYLE_ONLY` → `N_C01_B_RESULT_BASIC` → `N_C01_RECOVERY_00` → `N_C01_NAME_00` → `N_C01_COMPLETE`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C01 장인 — 표시2 / 기존 슬롯A

**책임 원문 — 의미 LOCK:** 물길이 좁아진 곳의 막힌 부분과 수문에 걸린 것을 손봐, 물이 다시 흐르게 해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_S`: 가지, 돌, 수문 걸림을 하나씩 확인해, 막고 있는 곳부터 손본다.
- B / `STYLE_N`: 물이 막히는 지점들이 어떻게 이어지는지 보고, 흐름을 끊는 연결부터 손본다.

**Basic — 의미·기존 Gate 승인:** `GATE_C01_A_CRAFT_BASIC` / `STAT_CRAFT`16. [재주16] 현장 지렛대와 받침을 이용해 걸린 힘을 풀고 굵은 가지를 수문 구조를 손상하지 않게 빼낸다.

대안: 지금 상태로 작업을 마무리한다.

**Deep — 의미·기존 Gate 승인:** `GATE_C01_A_CRAFT_DEEP` / 동일 `STAT_CRAFT`28. [재주28] 수문이 다시 부드럽게 움직이도록 기존 핀과 가이드를 맞춘다.

대안: 지금 만든 상태로 마무리한다. Basic을 실제 수행해야 Deep에 진입한다.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 막힘·수문 걸림을 손봐 기본 물 흐름 회복. | `RES_C01_A_STYLE_ONLY` | `N_C01_A_RESULT_BASIC_SKIPPED` |
| BASIC | 굵은 가지를 구조 손상 없이 제거. | `RES_C01_A_BASIC` | `N_C01_A_RESULT_BASIC` |
| DEEP | 기존 핀·가이드 맞물림을 바로잡아 수문 반복 개폐성 회복. | `RES_C01_A_DEEP` | `N_C01_A_RESULT_DEEP` |

Result 상태: `ApprovedExistingResultId_LatestBindingRequiresCheck`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C01_WATERWAY_RESPONSIBILITY` · `MEM_C01_NAME_RECOGNIZED_LOCAL`.

**Branch Memory:** `MEM_NPC_COACHMAN_C01_ARTISAN` — 선택한 책임의 기존 승인 기억1개. Stat 깊이로 차등하지 않는다.

**Graph 확인 상태:** `ApprovedExistingNodes_LatestStyleBindingGap`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C01_A_APPROACH` → `N_C01_A_STYLE` → `N_C01_A_RESULT_BASIC_SKIPPED` → `N_C01_A_RESULT_BASIC` → `N_C01_A_RESULT_DEEP` → `N_C01_RECOVERY_00` → `N_C01_NAME_00` → `N_C01_COMPLETE`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C01 상인 — 표시3 / 기존 슬롯C

**책임 원문 — 의미 LOCK:** 통행이 막혀도 필요한 물자가 작업하는 곳에 닿도록, 나눠 보낼 물자와 건넬 자리를 정해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_J`: 필수 물자를 먼저 묶음별로 나누고, 정한 순서대로 건넨다.
- B / `STYLE_P`: 첫 묶음을 먼저 보내고, 실제 쓰이는 양을 보며 다음 물량을 조정한다.

**Basic:** 없음. 두 Method 중 어느 쪽으로 가도 기본 성공으로 정상 종료.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 필수 씨앗·생활물자가 건너편으로 이어져 실제 수요처로 이동. | `RES_C01_C_BASE` | `N_C01_C_RESULT` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C01_WATERWAY_RESPONSIBILITY` · `MEM_C01_NAME_RECOGNIZED_LOCAL`.

**Branch Memory:** `MEM_NPC_COACHMAN_C01_TRADER` — 선택한 책임의 기존 승인 기억1개. Stat 깊이로 차등하지 않는다.

**Graph 확인 상태:** `ApprovedExistingGraph_RecheckLatestMethodContent`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C01_C_APPROACH` → `N_C01_C_STYLE` → `N_C01_C_RESULT` → `N_C01_RECOVERY_00` → `N_C01_NAME_00` → `N_C01_COMPLETE`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C01 전령 — 표시4 / 기존 슬롯D

**책임 원문 — 의미 LOCK:** 막힌 길과 지나갈 수 있는 범위를 확인해, 들어오는 여행자에게 정확히 알려야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_T`: 통과 가능, 금지, 확인 중을 같은 기준과 순서로 나눠 알린다.
- B / `STYLE_F`: 같은 사실을 지키되, 여행자와 마부가 바로 길을 고를 수 있게 필요한 순서부터 알린다.

**Basic:** 없음. 두 Method 중 어느 쪽으로 가도 기본 성공으로 정상 종료.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 큰 수레 통행 중지·보행 가능·재개 시점 미정이 접근자에게 정확히 전달. | `RES_C01_D_BASE` | `N_C01_D_RESULT` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C01_WATERWAY_RESPONSIBILITY` · `MEM_C01_NAME_RECOGNIZED_LOCAL`.

**Branch Memory:** `MEM_NPC_COACHMAN_C01_MESSENGER` — 선택한 책임의 기존 승인 기억1개. Stat 깊이로 차등하지 않는다.

**Graph 확인 상태:** `ApprovedExistingGraph_RecheckLatestMethodContent`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C01_D_APPROACH` → `N_C01_D_STYLE` → `N_C01_D_RESULT` → `N_C01_RECOVERY_00` → `N_C01_NAME_00` → `N_C01_COMPLETE`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C02 장인 — 표시1 / 기존 슬롯A

**책임 원문 — 의미 LOCK:** 흔들리는 선반을 고정시켜 다시 물건을 놓아 쓸 수 있게 해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_J`: 손볼 순서를 먼저 정하고, 고정점을 차례로 조인다.
- B / `STYLE_P`: 가장 크게 흔들리는 곳부터 잡고, 반응을 보며 다음 고정점을 정한다.

**Basic — 의미·기존 Gate 승인:** `GATE_C02_A_CRAFT_BASIC` / `STAT_CRAFT`16. [재주16] 가운데 선반판을 손상 없이 풀어 기존 한 칸 위 받침홈에 안정적으로 맞춘다.

대안: 지금 상태로 작업을 마무리한다.

**Deep — 의미·기존 Gate 승인:** `GATE_C02_A_CRAFT_DEEP` / 동일 `STAT_CRAFT`28. [재주28] 선반 칸 높이를 쉽게 바꿔 쓸 수 있도록 기존 홈과 판 맞물림을 손질한다.

대안: 지금 만든 상태로 마무리한다. Basic을 실제 수행해야 Deep에 진입한다.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 선반이 실제 적재 가능한 안정 상태. | `RES_C02_A_BASE` | `N_C02_A_RESULT_BASE` |
| BASIC | 큰 상자를 위한 한 높이 확보. | `RES_C02_A_BASIC` | `N_C02_A_RESULT_BASIC` |
| DEEP | 기존 여러 높이 조절 기능 회복. | `RES_C02_A_DEEP` | `N_C02_A_RESULT_DEEP` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C02_NAMED_ZONE_COMPLETED`.

**Branch Memory:** `MEM_C02_RESP_ARTISAN` — 원문이 명시한 **승인 전 후보**. 공통 완료를 위해 반드시 필요한 새 Tag가 아니며 저장하지 않는다.

**Graph 확인 상태:** `ApprovedExistingGraph_RecheckLatestMethodContent`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C02_A_ENTER` → `N_C02_A_STYLE` → `N_C02_A_PREP_J | N_C02_A_PREP_P` → `N_C02_A_REPAIR_BASE` → `N_C02_A_CRAFT16_GATE` → `N_C02_A_CRAFT16_ACTION` → `N_C02_A_CRAFT28_GATE` → `N_C02_A_CRAFT28_ACTION` → `N_C02_A_RESULT_BASE | N_C02_A_RESULT_BASIC | N_C02_A_RESULT_DEEP` → `N_C02_PM_ARRIVAL_80` → `N_C02_CLOSE_90` → `N_C02_COMPLETE_99`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C02 지도자 — 표시2 / 기존 슬롯B

**책임 원문 — 의미 LOCK:** 상자를 나를 사람과 받을 사람, 정리할 사람의 몫을 나눠 작업이 막히지 않게 해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_T`: 나르기, 받기, 정리 중 막히는 역할부터 찾아 사람을 붙인다.
- B / `STYLE_F`: 같은 일을 끝내되, 각 사람이 지금 감당하기 쉬운 몫과 부담을 보고 나눈다.

**Basic:** 없음. 두 Method 중 어느 쪽으로 가도 기본 성공으로 정상 종료.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 운반·받기·정리 세 흐름이 겹치지 않고 오전→오후 작업이 이어짐. | `RES_C02_B_BASE` | `N_C02_B_RESULT` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C02_NAMED_ZONE_COMPLETED`.

**Branch Memory:** `MEM_C02_RESP_LEADER` — 원문이 명시한 **승인 전 후보**. 공통 완료를 위해 반드시 필요한 새 Tag가 아니며 저장하지 않는다.

**Graph 확인 상태:** `ApprovedExistingSharedNodes_NewMethodActionExactBindingGap`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C02_B_ENTER` → `N_C02_B_TEAM_SETUP` → `N_C02_B_STYLE` → [최신 Method Action exact 연결 미확정] → `N_C02_B_COORDINATE` → `N_C02_B_RESULT` → `N_C02_PM_ARRIVAL_80` → `N_C02_CLOSE_90` → `N_C02_COMPLETE_99`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C02 상인 — 표시3 / 기존 슬롯C

**책임 원문 — 의미 LOCK:** 새 물자가 들어오자마자 이어지도록 받을 자리와 곧 쓸 묶음을 정해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_E`: 곧 쓸 물건을 사용하는 사람들과 상자를 하나씩 열어보며, 바로 쓸 묶음과 보관 묶음을 그 자리에서 나눈다.
- B / `STYLE_I`: 입고표와 사용 계획으로 먼저 묶음을 가른 뒤, 애매한 상자만 사용하는 사람에게 가져가 확인한다.

**Basic:** 없음. 두 Method 중 어느 쪽으로 가도 기본 성공으로 정상 종료.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 새 입고가 곧 쓸 몫 / 보관할 몫으로 실제 흐름에 연결됨. | `RES_C02_C_BASE` | `N_C02_C_RESULT` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C02_NAMED_ZONE_COMPLETED`.

**Branch Memory:** `MEM_C02_RESP_TRADER` — 원문이 명시한 **승인 전 후보**. 공통 완료를 위해 반드시 필요한 새 Tag가 아니며 저장하지 않는다.

**Graph 확인 상태:** `ApprovedExistingSharedNodes_NewMethodActionExactBindingGap`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C02_C_ENTER` → `N_C02_C_PREP_AM` → `N_C02_C_PM_ARRIVAL` → `N_C02_C_STYLE` → [최신 Method Action exact 연결 미확정] → `N_C02_C_RESULT` → `N_C02_CLOSE_90` → `N_C02_COMPLETE_99`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

### C02 전령 — 표시4 / 기존 슬롯D

**책임 원문 — 의미 LOCK:** 바뀐 물건 위치를 적어, 오후에 일을 이어받는 사람이 바로 찾을 수 있게 전해야 한다.

**Method 원문 — 의미 LOCK:**

- A / `STYLE_J`: 인계할 위치와 주의점을 먼저 순서대로 정리해 한 번에 넘긴다.
- B / `STYLE_P`: 다음 작업자가 먼저 묻는 곳부터 알려주고, 질문에 따라 필요한 정보를 이어준다.

**Basic:** 없음. 두 Method 중 어느 쪽으로 가도 기본 성공으로 정상 종료.

**Deep:** 없음.

| 실제 깊이 | 승인된 결과 의미 | 기존 Result ID | 기존 Result Node |
|---|---|---|---|
| NONE | 최종 물건 위치·주의점이 다음 작업자에게 동일 정보 총량으로 인계됨. | `RES_C02_D_BASE` | `N_C02_D_RESULT` |

Result 상태: `ApprovedExistingResultId_MeaningRetained`. 미수행 Basic/Deep 성과는 결과에 넣지 않는다. Style Pole로 더 좋은 Result/보상을 나누지 않는다.

**공통 Memory — 기존 승인:** `MEM_C02_NAMED_ZONE_COMPLETED`.

**Branch Memory:** `MEM_C02_RESP_MESSENGER` — 원문이 명시한 **승인 전 후보**. 공통 완료를 위해 반드시 필요한 새 Tag가 아니며 저장하지 않는다.

**Graph 확인 상태:** `ApprovedExistingGraph_RecheckLatestMethodContent`. 승인된 과거/공통 Node와 최신 연결이 미확정인 구간을 구분한다.

`N_C02_D_ENTER` → `N_C02_D_TEMP_NOTE_AM` → `N_C02_D_PM_ARRIVAL` → `N_C02_D_FINAL_PLACEMENT` → `N_C02_D_STYLE` → `N_C02_D_RECORD_J | N_C02_D_RECORD_P` → `N_C02_D_COMPARE` → `N_C02_D_HANDOFF` → `N_C02_D_RESULT` → `N_C02_CLOSE_90` → `N_C02_COMPLETE_99`

위 순서는 원문에 존재하는 Anchor 연결을 요약한 것으로, Gate의 성공·계속하기 양쪽을 모두 실행하는 선형 graph가 아니다. 정확한 Route와 Action/Presentation 연결은 staged graph 검수에서 확정한다.

Method 실행 전문은 부속 JSON의 `methodExecutionSource.value`에 원문으로 보존했다. 상위06-7 전체144 Variant 승인 근거를 함께 기록했다.

## 7. 공통 종료 규칙과 Graph 검수

C01은 책임별7 Result depth ×각 Style2개 = **14개 의미 경로**가 목표다. 실제 새 Style ID 연결 전에는 최신14 Route가 구현·통과한 것으로 보고하지 않는다. 공통 회복 → 이름 인지 → 완료를 거치고, 완료 때 실제 Job의 가이오 Memory1개와 공통 Memory2개를 기록한다.

C02는 장인3 Result depth ×Style2 + B/C/D 각Style2 = **12개 의미 경로**가 목표다. A/B는 Result 이후 `N_C02_PM_ARRIVAL_80`의 오후 입고를1회 보고 닫는다. C/D는 Branch 안에서 이미 입고를 보므로 공통 입고로 재진입하지 않고 `N_C02_CLOSE_90`으로 간다. `N_C02_COMPLETE_99`에서 공통 Memory/이력을 완료 Transaction으로 기록한다.

기존 C02 `N_C02_RECONVERGE_90`은 v1 Historical anchor다. 새 마무리의 `N_C02_CLOSE_90`과 혼동하지 않는다. C02 B/C의 옛 Method EXECUTE Node를 새 T/F·E/I 의미로 그대로 이름만 바꾸지 않는다. 공통 Node·SourceNode fallback·선택 Variant를 이용해 새 ID 없이 표현할 수 있는지는 기술 연결 검토 대상이며, 이 자료에서 임의 Node/Dialogue ID를 만들지 않았다.

두 Core 모두 Reward NONE, Core 완료 자동 Card0, 자동 Trust0, 새 Familiarity 지급0이다. C02 지워진 흔적은 Visual Seed만이다. 발견 Memory·StoryFlag·Journal0, zoom/반짝임/단서음/조사/독백을 추가하지 않는다. C02에서 미선택3책임이 완료됐다고 쓰지 않는다.

## 8. 아직 남은 공백 — 출처와 실제 Canon Gap 구분

| 구분 | 남은 항목 | 진행 처리 |
|---|---|---|
| 실제 exact 연결 공백 | C01 장인 SN/수호자 JP의 최신 Set·Choice·Style Operation·Action 연결 | 빈 셀 유지. A/B 표시순번 교환 및 옛 Style observation 재합성 금지 |
| exact 문자열은 있으나 REVIEW | C02 B TF/C EI Style10개 | 후보 staging 가능. 새 문자열 승인 완료 또는 v6 최종 LOCK으로 오기 금지 |
| 실행 연결 공백 | C02 B/C 새 Method Action/Presentation exact binding | 승인된 최신 연출을 기존 방식으로 표현할 때 어떤 ID를 쓰는지 검토. 새 Node/Dialogue 임의 생성 금지 |
| 기존 구현 출처 회수 공백 | C01 C/D Choice4·Operation4 exact 문자열 | 기존 승인 구현 Handoff/Audit/Owner 근거 회수. 새 ID처럼 재작명 금지 |
| 선택적 후보 | C02 Branch History Tag4개 | 공통 Completion Memory와 분리. 채택 전 저장하지 않음 |
| 저장 의미 정책 | Active/completed C01 A/B 및 로컬 C02 v1 B/D 이력 | raw 보존·현재 집계 제외·receipt rollback/restart 정책과 fixture 필요 |
| 구조/출처 구현 공백 | contentVersion/provenance | v2 문서의 CV2를 실제 저장에 이미 존재하는 필드라고 오기하지 않음. 현재 Definition/EventMemoryRecord에는 없음 |
| 콘텐츠 층 경계 | C01 장인 Method의 큰 가지 제거·중심 가지 해제와 Craft16의 굵은 가지 제거 | Method 기본 성공과 Stat 추가 성과를 구체적으로 구분해야 함. 문구/대상을 추측해 변경하지 않음 |

최신 의미와 기존 저장의 충돌은 단순 표시명 갱신이 아니다. 동일 Event Primary Job/Style receipt 중복 방지 때문에 새 Operation을 붙이는 것만으로 옛 선택 receipt를 넘어갈 수 없다. 옛 원고v2의 Common Anchor 재개 후보와 실제 로컬v1 책임 선택 이후의 재시작 정책도 구분한다.

## 9. 가장 작은 다음 단위

승인된 Job/Stat/Result/Memory와 C02 A/D exact ID는 근거를 가진 준비 manifest에 넣을 수 있다. C01 A/B 빈 셀과 C02 B/C REVIEW 셀, Action 연결, 저장 정책을 명시 blocker로 남긴다. graph가 완성되지 않았거나 unresolved/review 참조가 있으면 live Catalog 교체 import를 차단한다.

이번 자료 작성의 확인은8 책임·16 Method·2Basic Craft +1Basic Stamina·2Deep Craft 원문 추출과 실제 Asset 대조다. Unity Compile/Play/Save migration 테스트를 새로 실행한 것으로 보고하지 않는다. 원본 Runtime·Core Assets·Owner Save는 그대로다.
