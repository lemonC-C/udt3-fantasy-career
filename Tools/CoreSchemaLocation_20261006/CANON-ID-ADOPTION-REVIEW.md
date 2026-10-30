# C01/C02 Stable ID 채택·최소 연결안 — Owner 검토 / 2026-10-06

**상태: REVIEW / OWNER 승인 전.** 이 문서는 구체적인 채택 후보를 검토할 자료다. 신규 ID 10개를 제안했으며 기존 문자열 19개의 채택 공백을 함께 정리했다. Registry·코드·Production Asset·Save·Notion에는 등록하지 않았다. 사용자에게서 받은 “계속 진행”을 이 문서의 모든 신규 ID 승인으로 해석하지 않는다.

기존 Owner 지시: “LOCKED Stable ID가 없으면 절대 임의로 만들지 말고 ‘Canon Handoff Gap’으로 보고한 뒤 Owner 승인을 기다려.” 일반 구현·검수 권한을 다시 요청하는 문서가 아니다. **미확정 영구 문자열의 채택과 최신 장면의 정확 연결만 검토**한다. 책임·직업·Style 축·한국어 선택 문구·Basic/Deep 의미는 이미 승인된 원문을 유지한다.

## 1. 무엇을 결정하는가

| 묶음 | 개수 | 현재 상태 | 이번 검토 대상 |
| --- | ---: | --- | --- |
| C01 A 장인 S/N · B 수호자 J/P | 10 | 이 문서에서 처음 제안한 이름, OWNER 승인 전 후보 | Set2 · Choice4 · Style Operation4의 영구 문자열 채택 |
| C01 코드에 사용 중인 문자열 | 9 | 기존 구현 문자열, 조사 범위에서 exact 채택 근거 미회수 | 현행 의미대로 채택 여부를 명시하거나 기존 승인 출처를 보완 |
| C02 B 지도자 T/F · C 상인 E/I | 10 | Registry v6 REVIEW에 이미 나온 exact 후보 | 기존 REVIEW 문자열 채택 |
| 새 Method 실행 연결 | 별도 | 승인 원고 있음, 최신 exact binding 공백 | 공유 Node 재사용 최소안을 검토. 기술 가능성과 Canon 승인을 구분 |

**총29개 영구 문자열 중 이번에 새 이름을 제안한 것은 C01의10개다.** 기존 C01 9개와 C02 REVIEW10개를 모두 신규 생성 ID라고 부르지 않는다. 새 Action Node/Dialogue Block/Variant 이름은 이 문서에서 제안하지 않는다.

## 2. 유지할 기존 identity와 확정 의미

| Core·저장 슬롯 | 최신 UI 순번 | 책임 Choice | Job | 최신 Axis / Side | 능력 추가 |
| --- | ---: | --- | --- | --- | --- |
| C01 A | 2 | `CHO_C01_RESP_A` | `JOB_ARTISAN` | `AXIS_SN` / `STYLE_S`, `STYLE_N` | `STAT_CRAFT`16 → 실제 Basic 수행 뒤28 |
| C01 B | 1 | `CHO_C01_RESP_B` | `JOB_GUARDIAN` | `AXIS_JP` / `STYLE_J`, `STYLE_P` | `STAT_STAMINA`16, Deep 없음 |
| C01 C | 3 | `CHO_C01_RESP_C` | `JOB_TRADER` | `AXIS_JP` / `STYLE_J`, `STYLE_P` | 없음 |
| C01 D | 4 | `CHO_C01_RESP_D` | `JOB_MESSENGER` | `AXIS_TF` / `STYLE_T`, `STYLE_F` | 없음 |
| C02 B | 2 | `CHO_C02_RESP_B` | `JOB_LEADER` | `AXIS_TF` / `STYLE_T`, `STYLE_F` | 없음 |
| C02 C | 3 | `CHO_C02_RESP_C` | `JOB_TRADER` | `AXIS_EI` / `STYLE_E`, `STYLE_I` | 없음 |

C01 표시1=수호자·표시2=장인을 근거로 A/B 저장 슬롯을 교환하지 않는다. 기존 A 장인 J/P·B 수호자 S/N의 과거 기록은 그대로 남긴다. 새 ID 채택은 옛 관찰을 새로운 Style로 변환하거나 과거 선택의 의미를 바꾸는 승인이 아니다.

## 3. C01 신규 영구 ID10개 — 전부 OWNER 승인 전 후보

기존 패턴 `SET_C01_<Branch>_STYLE_<Axis>`, `CHO_C01_<Branch>_STYLE_<Side>`, `OP_C01_<Branch>_STYLE_<Side>`를 그대로 사용한다. A는 장인 identity를 유지한 S/N, B는 수호자 identity를 유지한 J/P다. 현행 `Assets/_UDT3`와 회수한 `CoreCanonStaging_20261006` 출처에서 아래 이름의 승인 기록이나 기존 정의를 찾지 못했다. 이는 이번 조사 범위의 결과이며 모든 외부 문서에 없다고 단정하는 것은 아니다.

| 번호 | 후보 exact ID | 종류 | 채택할 최신 의미 | 상태 |
| --- | --- | --- | --- | --- |
| 1 | `SET_C01_A_STYLE_SN` | Style Choice Set | C01 A 장인, AXIS_SN | 신규 후보 · OWNER 승인 전 |
| 2 | `CHO_C01_A_STYLE_S` | Choice | C01 A 장인, STYLE_S 방법 | 신규 후보 · OWNER 승인 전 |
| 3 | `CHO_C01_A_STYLE_N` | Choice | C01 A 장인, STYLE_N 방법 | 신규 후보 · OWNER 승인 전 |
| 4 | `OP_C01_A_STYLE_S` | Operation | C01 A 장인 S 관찰 | 신규 후보 · OWNER 승인 전 |
| 5 | `OP_C01_A_STYLE_N` | Operation | C01 A 장인 N 관찰 | 신규 후보 · OWNER 승인 전 |
| 6 | `SET_C01_B_STYLE_JP` | Style Choice Set | C01 B 수호자, AXIS_JP | 신규 후보 · OWNER 승인 전 |
| 7 | `CHO_C01_B_STYLE_J` | Choice | C01 B 수호자, STYLE_J 방법 | 신규 후보 · OWNER 승인 전 |
| 8 | `CHO_C01_B_STYLE_P` | Choice | C01 B 수호자, STYLE_P 방법 | 신규 후보 · OWNER 승인 전 |
| 9 | `OP_C01_B_STYLE_J` | Operation | C01 B 수호자 J 관찰 | 신규 후보 · OWNER 승인 전 |
| 10 | `OP_C01_B_STYLE_P` | Operation | C01 B 수호자 P 관찰 | 신규 후보 · OWNER 승인 전 |

### 선택 문구·Operation payload 후보 연결표

아래 한국어는 Phase7 OWNER LOCKED 원문이다. **한국어 문구의 승인과 왼쪽 후보 ID의 채택은 별개**다.

| Choice 후보 | 이미 승인된 선택 문구 전문 | Operation 후보 | key / value |
| --- | --- | --- | --- |
| `CHO_C01_A_STYLE_S` | 가지, 돌, 수문 걸림을 하나씩 확인해, 막고 있는 곳부터 손본다. | `OP_C01_A_STYLE_S` | `AXIS_SN` / `STYLE_S` |
| `CHO_C01_A_STYLE_N` | 물이 막히는 지점들이 어떻게 이어지는지 보고, 흐름을 끊는 연결부터 손본다. | `OP_C01_A_STYLE_N` | `AXIS_SN` / `STYLE_N` |
| `CHO_C01_B_STYLE_J` | 지킬 범위를 먼저 정하고, 받침과 표시를 차례대로 놓는다. | `OP_C01_B_STYLE_J` | `AXIS_JP` / `STYLE_J` |
| `CHO_C01_B_STYLE_P` | 가장 약한 곳부터 받치며, 물살 변화에 맞춰 표시를 이어간다. | `OP_C01_B_STYLE_P` | `AXIS_JP` / `STYLE_P` |

각 후보 Operation 공통 payload: `type=ADD_STYLE_OBSERVATION`, `sourceEventId=EV_CORE_C01`, `sourceChoiceId=같은 행의 Choice 후보`. Style 선택을 확정할 때만 그1개 관찰을 기록한다. Preview·Method 본문 조회·Basic/Deep·Result에서 추가 Style을 만들지 않는다. Set A의 branchId는 기존 A, Set B는 기존 B다. 현재 C01 Builder의 과거 Set에 들어 있는 `fitness=3` 등 다른 필드는 이 문서의 ID 채택만으로 새 정본 수치가 승인되는 것으로 보지 않는다.

## 4. C01 기존 문자열9개 — 새 이름 후보가 아님

실제 현재 Asset/Builder에 정의된 값이다. 최신 책임과 축의 의미는 확정돼 있지만, 조사한 정본·승인 채팅·Addendum에서 이9개 exact 문자열의 채택 근거를 아직 회수하지 못했다. Owner가 기존 승인 출처를 알려주거나 아래 의미대로 채택을 명시하면 그 근거를 대장에 추가할 수 있다. 기존 소스에 존재한다는 사실만으로 LOCKED라고 기록하지 않는다.

| 번호 | 기존 exact ID | 종류 | 유지할 현재/최신 의미 | 현재 기술 연결 |
| --- | --- | --- | --- | --- |
| 1 | `CHO_C01_C_STYLE_J` | Choice | 상인 J: 필수 물자를 먼저 묶음별로 나누고, 정한 순서대로 건넨다. | `N_C01_C_EXECUTE` |
| 2 | `CHO_C01_C_STYLE_P` | Choice | 상인 P: 첫 묶음을 먼저 보내고, 실제 쓰이는 양을 보며 다음 물량을 조정한다. | `N_C01_C_EXECUTE` |
| 3 | `CHO_C01_D_STYLE_T` | Choice | 전령 T: 통과 가능, 금지, 확인 중을 같은 기준과 순서로 나눠 알린다. | `N_C01_D_EXECUTE` |
| 4 | `CHO_C01_D_STYLE_F` | Choice | 전령 F: 같은 사실을 지키되, 여행자와 마부가 바로 길을 고를 수 있게 필요한 순서부터 알린다. | `N_C01_D_EXECUTE` |
| 5 | `OP_C01_C_STYLE_J` | Operation | `ADD_STYLE_OBSERVATION` / `AXIS_JP` / `STYLE_J` | `EV_CORE_C01` / `CHO_C01_C_STYLE_J` |
| 6 | `OP_C01_C_STYLE_P` | Operation | `ADD_STYLE_OBSERVATION` / `AXIS_JP` / `STYLE_P` | `EV_CORE_C01` / `CHO_C01_C_STYLE_P` |
| 7 | `OP_C01_D_STYLE_T` | Operation | `ADD_STYLE_OBSERVATION` / `AXIS_TF` / `STYLE_T` | `EV_CORE_C01` / `CHO_C01_D_STYLE_T` |
| 8 | `OP_C01_D_STYLE_F` | Operation | `ADD_STYLE_OBSERVATION` / `AXIS_TF` / `STYLE_F` | `EV_CORE_C01` / `CHO_C01_D_STYLE_F` |
| 9 | `N_C01_B_BASIC_GATE` | Node | B 수호자 `STAT_GATE_BASIC`, 체력16 Gate | `GATE_C01_B_STAMINA_BASIC`; 실제 추가 수행→`N_C01_B_BASIC_ACTION`, 대안→`N_C01_B_RESULT_STYLE_ONLY` |

Set C=`SET_C01_C_STYLE_JP`, Set D=`SET_C01_D_STYLE_TF`, B의 체력16 Gate 자체는 기존 승인 출처를 회수했다. 이들은 위9개 채택 후보에 다시 포함하지 않는다. 기존 정확 Node 하나를 채택하더라도 B 전체 최신 대사의 연결이나 옛 Save 재해석까지 승인되는 것은 아니다.

## 5. C02 Registry v6 REVIEW exact10개 — 기존 REVIEW 후보 채택

출처는 [Registry v6 REVIEW §3](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea)다. 이 문서는 REVIEW 후보를 보여주며 Registry v6 최종 LOCK이나 실제 콘텐츠 Import PASS를 선언하지 않는다.

| 번호 | 기존 REVIEW exact ID | 종류 | 채택할 최신 의미 |
| --- | --- | --- | --- |
| 1 | `SET_C02_B_STYLE_TF` | Style Choice Set | B 지도자, AXIS_TF |
| 2 | `CHO_C02_B_STYLE_T` | Choice | B 지도자, STYLE_T |
| 3 | `CHO_C02_B_STYLE_F` | Choice | B 지도자, STYLE_F |
| 4 | `OP_C02_B_STYLE_T` | Operation | B 지도자 T 관찰 |
| 5 | `OP_C02_B_STYLE_F` | Operation | B 지도자 F 관찰 |
| 6 | `SET_C02_C_STYLE_EI` | Style Choice Set | C 상인, AXIS_EI |
| 7 | `CHO_C02_C_STYLE_E` | Choice | C 상인, STYLE_E |
| 8 | `CHO_C02_C_STYLE_I` | Choice | C 상인, STYLE_I |
| 9 | `OP_C02_C_STYLE_E` | Operation | C 상인 E 관찰 |
| 10 | `OP_C02_C_STYLE_I` | Operation | C 상인 I 관찰 |

| Choice REVIEW 후보 | 이미 승인된 선택 문구 전문 | Operation REVIEW 후보 | key / value |
| --- | --- | --- | --- |
| `CHO_C02_B_STYLE_T` | 나르기, 받기, 정리 중 막히는 역할부터 찾아 사람을 붙인다. | `OP_C02_B_STYLE_T` | `AXIS_TF` / `STYLE_T` |
| `CHO_C02_B_STYLE_F` | 같은 일을 끝내되, 각 사람이 지금 감당하기 쉬운 몫과 부담을 보고 나눈다. | `OP_C02_B_STYLE_F` | `AXIS_TF` / `STYLE_F` |
| `CHO_C02_C_STYLE_E` | 곧 쓸 물건을 사용하는 사람들과 상자를 하나씩 열어보며, 바로 쓸 묶음과 보관 묶음을 그 자리에서 나눈다. | `OP_C02_C_STYLE_E` | `AXIS_EI` / `STYLE_E` |
| `CHO_C02_C_STYLE_I` | 입고표와 사용 계획으로 먼저 묶음을 가른 뒤, 애매한 상자만 사용하는 사람에게 가져가 확인한다. | `OP_C02_C_STYLE_I` | `AXIS_EI` / `STYLE_I` |

각 Operation의 type=`ADD_STYLE_OBSERVATION`, sourceEventId=`EV_CORE_C02`, sourceChoiceId=같은 행의 Choice다. B/C 둘 다 Stat Basic/Deep이 없으며 추가 보상·Trust·Memory Card를 만들지 않는다.

`OP_C02_B_ADD_JOB_LEADER`, `OP_C02_D_ADD_JOB_MESSENGER`는 승인 출처를 이미 회수했다. 이번 새 채택 목록에서 제외한다. 다른 v6 REVIEW 항목 `JOB_ALCHEMIST`, `PAYOFF_C20_ALCHEMIST_A`, `PAYOFF_SET_C20_SLOT_1`도 이번 C01/C02 Style10개에 섞지 않는다.

## 6. 새 Action Node ID를 줄이는 기술 검토

이 절은 실제 코드·Asset과 기존 승인 graph를 읽어 작성한 **연결 제안**이다. 제안한 edge와 최신 presentation binding은 아직 OWNER 승인값이 아니다. “기존 Node가 승인돼 있다”와 “그 Node에 새 원고를 연결하는 방식이 승인돼 있다”를 구분한다.

### 실제 공통 표시기의 동작

- `CoreEventDefinition.FindDialoguePresentationBlockForNode`: Node에 explicit DialogueBlockId가 있으면 해당 block을 먼저 찾고, 없거나 찾지 못하면 `SourceNodeId == NodeId`인 block을 찾는다.
- SourceNode fallback은 처음 찾은 block을 반환한다. 같은 Node에 T/F 또는 E/I block을 따로2개 붙이면 선택에 따라 둘 중 하나를 자동 탐색하는 구조가 아니다. **그 Node의 block1개 안에 조건 Variant2개**를 둬야 한다.
- `DialoguePresentationResolver`의 `ACTIVE_STYLE_CHOICE_EQUALS`는 `ActiveCoreEventState.ChosenStyleChoiceId`와 conditionKey를 비교한다. 승인된 각 Method 전문을 정확 Choice에 매핑할 수 있다.
- `CoreEventRunner.SelectStyleOption`은 해당 Choice의 `ADD_STYLE_OBSERVATION`을 적용하고 Active Style Choice/Axis/Side를 기록한 뒤 `option.NextNodeId`로 들어간다. 따라서 그 후속 Node의 조건 Variant는 실제 확정한 Choice를 볼 수 있다.
- 공유 block/조건 Variant에 새 영구 Dialogue/Variant ID를 채우는 대신 기존처럼 SourceNode fallback과 conditionKey를 사용하는 방법이 기술적으로 가능하다. 이것이 해당 장면의 exact binding을 스스로 승인하는 것은 아니다.

### C01 A 장인 S/N — 추가 Action ID 없이 연결할 수 있는 기존 구조

**현행 구조:** `N_C01_A_STYLE` → 두 옛 J/P Choice 모두 `N_C01_A_STYLE_RESULT [SCENE]` → `N_C01_A_BASIC_GATE`. 실제 Asset과 Builder에는 `sourceNodeId=N_C01_A_STYLE_RESULT`인 block 하나에 옛 J/P 조건 Variant2개가 이미 있다.

**승인 전 제안:** 새 S/N Choice 두 개의 NextNode를 기존 `N_C01_A_STYLE_RESULT`로 유지하고, 그 block의 조건을 새 `CHO_C01_A_STYLE_S/N`로 연결한다. 최신 승인 S/N 실행 전문은 해당 Variant에 정확히 이식한다. 그 뒤 기존 재주16 Gate → 실제 Basic action → 동일 재주28 Gate의 경로를 유지한다. 새 `N_C01_A_EXECUTE_S/N` 또는 신규 Dialogue ID는 이 안에서는 필요하지 않다.

**남는 원문 연결 검수:** 최신 장인 Method 실행 원문에 이미 큰 가지 제거/중심 가지 해제가 나오며 Craft16 원문도 굵은 가지의 안전 제거를 성취로 삼는다. Method BASE와 실제 Craft16의 성취를 중복해 표시하지 않는 정확한 매핑이 필요하다. 이 문서는 원문을 고치거나 문장을 임의로 삭제하지 않는다. ID10개 채택만으로 이 콘텐츠 의미 검수가 끝나지 않는다.

### C01 B 수호자 J/P — 추가 Action ID 없이 연결할 수 있는 기존 구조

**현행 구조:** `N_C01_B_STYLE` → 두 옛 S/N Choice 모두 `N_C01_B_BASIC_GATE [STAT_GATE_BASIC]`. 실제 Asset과 Builder에는 `sourceNodeId=N_C01_B_BASIC_GATE`인 block 하나에 옛 S/N 실행 조건 Variant2개가 있다. Gate Node 자체에서도 Method 실행을 먼저 표시하는 기존 구조다.

**승인 전 제안:** 새 J/P Choice의 NextNode를 같은 `N_C01_B_BASIC_GATE`로 유지하고, 해당 block 조건만 새 `CHO_C01_B_STYLE_J/P` 및 최신 승인 J/P 실행 전문에 연결한다. Gate Node의 exact 채택 근거는 §4의9개 항목과 함께 닫아야 한다. 대사/연출을 먼저 모두 본 뒤 체력16 선택이 활성화되는 현재 UI 동작은 실제 화면·저장 재개로 검증한다. 새 `N_C01_B_EXECUTE_J/P`는 이 안에서는 필요하지 않다.

### C02 B 지도자 T/F — 승인된 공유 Node를 이용한 후보

[C02 v2 LOCKED §6](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0)은 과거 E/I 실행 Node 두 개 뒤에 공유 `N_C02_B_COORDINATE`를 둔다. 이 Node의 작업 신호·속도 맞추기는 Style 추가 기록이 아니라고 명시한다. 현재 로컬 C02 Asset은 ENTER/STYLE까지만 있으므로 이 공유 Node가 이미 로컬에 구현됐다고 보고하지 않는다.

**승인 전 제안:** 새 T/F Choice 두 개 → 기존 승인 `N_C02_B_COORDINATE`의 SourceNode block1개 → 실제 선택에 맞는 T/F Method 전문 + 필요한 승인 공통 정리 → `N_C02_B_RESULT`. 과거 `N_C02_B_EXECUTE_E/I`를 T/F 의미로 재사용하지 않는다. 새 실행 Node ID 없이 구성할 수 있는 기술 후보이며, 기존 coordinate의 공통 수행과 새 Method 수행을 중복하지 않는 원문 순서 및 exact edge/binding을 검토해야 한다.

### C02 C 상인 E/I — 아직 확정할 수 없는 실행 경계

[C02 v2 LOCKED §7](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0)은 과거 J/P 전용 `N_C02_C_EXECUTE_J/P` 뒤에 `N_C02_C_RESULT`를 둔다. 확보한 graph에는 Style 이후·Result 이전의 별도 중립 Action Node가 없다. `N_C02_C_PM_ARRIVAL`은 Style 선택 이전이므로 후속 E/I 실행을 그곳에 붙일 수 없으며, 입고를 두 번 재생해서도 안 된다.

**최소 ID 후보 방식:** 새 E/I Choice 두 개 → 기존 `N_C02_C_RESULT`의 SourceNode block1개에 E/I Method 전문을 먼저 표시하고 해당 공통 Result·인계 원문을 이어 표시 → 기존 CLOSE. 별도 Action/Dialogue ID를 추가하지 않는 구성 자체는 공통 표시기로 표현할 수 있다.

**이 연결은 아직 수용 불가:** 현재 `CoreEventRunner.EnterNode`는 RESULT 진입 즉시 Active ResultNode를 기록하고 Node Operation을 적용한다. 따라서 Method를 Result block 안에 넣으면 수행 장면을 읽기 전에 결과 checkpoint가 먼저 생길 수 있다. 이 표시·실제 수행·결과 기록 경계를 허용하는 정본 근거와 중단/재개 fixture 검토가 필요하다. “SourceNode fallback이 있다”는 사실만으로 행동이 실제 완료됐다고 간주하지 않는다. 이번 문서에서는 `C02_C_METHOD_ACTION_BINDING = GAP`으로 남긴다.

별도 수행 checkpoint가 정본의 필수 조건이라 확인되면, 그때 C용 공유 Action Node 하나의 정확 ID를 별도 최소 후보로 검토해야 한다. 이 단계에서 새 이름을 미리 생성하지 않았으며, 이 대안까지29개 문자열 채택에 포함된 것으로 보지 않는다.

## 7. 이번 채택으로 결정되지 않는 것

- C01 옛 A J/P·B S/N, C02 로컬 v1 B 수호자/D 발명가, 문서 v2 B E/I·C J/P 저장의 의미 이행·provenance·receipt·active event 재개 정책.
- 과거 Job/Style을 새로운 관찰로 합성하거나 `JOB_INVENTOR`를 지도자·전령·연금술사로 Alias하는 일.
- C01 BASE/BASIC/DEEP 성취의 정확 원문 매핑과 실제14경로/7결과 수용.
- C02 C의 Method action checkpoint·결과 진입 경계, 전체12경로/6결과 수용.
- 선택·문장·글자 단위 Resume의 신규 저장 구조. 현재 checkpoint 복귀와 정확 글자 커서 복귀는 다르다.
- C02 Branch Memory 후보4개, 자동 Familiarity/Trust·카드·Gold·Visual Seed 발견 기록.
- contentVersion의 새 정본 숫자, SaveVersion 증가, 전체 Registry v6 LOCK, Production Catalog 적용.

Schema2 장소 override/fallback의 별도 구현이 통과해도 이 항목의 승인/수용 공백은 그대로 남는다. SaveVersion14를 이 문서 때문에 바꾸지 않는다.

## 8. 승인 범위를 명확히 기록할 문구 예시

아래는 **검토용 문구**이며 실제 Owner 답변이 아니다.

“C01 신규 후보10개를 제시된 A 장인S/N·B 수호자J/P 의미로 채택한다. 기존 C01 문자열9개와 C02 v6 REVIEW의 Style10개도 각 표의 정확 의미로 채택한다. 기존 저장의 의미를 변환하는 승인은 포함하지 않는다. C01의 공유 Node/SourceNode 조건 Variant 연결안과 C02 B의 공유 coordinate 연결안은 최신 원문·실제 경로·중복/재개 검수 후에 수용한다. C02 C의 Method action과 Result 기록 경계는 별도 공백으로 남긴다.”

29개 채택과 exact binding 승인은 분리해 기록할 수 있다. 문구 예시를 노션이나 대장에 실제 Owner 승인으로 옮기지 않는다. C01 최신 연결·기존9개 채택이 닫히면 C02 C의 공백과 별개로 **C01 새 회차 검증용 데이터 한 기능**을 진행할 수 있다. actual staged graph의 독립 승인 binding과14경로·결과7종·원문·재개·exactly-once를 통과해야 한다. 저장 호환 게이트 전 live Catalog를 교체하지 않는다.

## 9. 검토 근거·읽은 파일

원문과 승인 상태:

- [Phase7 최종 선택 TXT](C:/Users/미디어사역자/Downloads/UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt), SHA-256 `5f6d1544c0407cb230638507b1ce790f5d23f75e427dfec9a55102232a77b7d8`.
- [C01 Runtime v1 LOCKED](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b): 기존 저장 identity, 공통 Node·Gate·결과.
- [C02 Runtime v2 LOCKED](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0): 슬롯 유지, 과거 그래프, 공유 coordinate/result.
- [C02 Migration Audit](https://app.notion.com/p/3f05072731a78169aa33eb9457a9bfde): 최신 B TF·C EI, Style Action 교체, 과거 관찰 자동 변환 금지.
- [Registry v6 REVIEW](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea): C02 Style10개 exact 후보.
- [06-7 상위 Method Execution LOCK](https://app.notion.com/p/3f05072731a781888fa4fd1ebc24bc8c), [C01/C02 실행 원문](https://app.notion.com/p/3f05072731a7810ba837d4b232f58a0c):144 Variant 전체 승인과 이번 해당 원문. 하위의 과거 REVIEW 잔존 문구를 최신 승인보다 우선하지 않는다.
- [exact 연결표 전문](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/EXACT-WIRING-REVIEW.md), [원문·셀별 상태 JSON](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/exact-wiring-review.json), [이전 Owner Gap 전문](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/OWNER-HANDOFF-GAPS.md).

현재 실제 구조:

- [C01 현재 Catalog Asset](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/CoreEvents/C01_Test.asset): 기존 Style graph/SourceNode 조건2개. 검토 기준 SHA-256 `bf75042ad31c7184e5b224c30a8318ccf3dfaa130b53ad0bca3fd41f4eaf3435`.
- [C02 현재 Catalog Asset](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/CoreEvents/C02_Test.asset): ENTER/STYLE Foundation, Style Set 및 이후 graph 미구현. 검토 기준 SHA-256 `aa3c543ec76e3852a2da208bb36f4a3d8cbff9e4624e41b99ef5cefa1439c440`.
- [C01TestDataBuilder](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/C01TestDataBuilder.cs:854): Node/Choice next/SourceNode Variant/Style Operation의 실제 기존 정의.
- [CoreEventDefinition](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/CoreEventDefinition.cs): explicit Dialogue ID 후 SourceNode fallback.
- [DialoguePresentationResolver](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/DialoguePresentationResolver.cs:17): 실제 Style Choice 조건 Variant 선택.
- [CoreEventRunner Style 확정](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs:967), [Node 진입](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs): Style 기록 후 Next 진입, RESULT 즉시 기록의 실제 경계.

이 문서의 코드 검토는 읽기 전용이며 새 Unity 실행을 수행하지 않았다. 기존285 자체 검사 PASS를 이29개 후보의 승인 또는 새 target 콘텐츠 PASS로 인용하지 않는다.

## 10. 최신 승인 Method 실행 원문 — 연결 검토용 전문

아래 전문은 `exact-wiring-review.json`의 해당 `methodExecutionSource.value`를 그대로 옮긴다. ID 채택 후보와 별개로 원고 자체의 상위 OWNER LOCK 근거는 확보돼 있다. 연결을 쉽게 만들려고 대사·수행·성취를 새로 쓰거나 원문을 고치지 않는다.


### EV_CORE_C01 / 장인 — 승인 원문 전문

```text
## 2. 장인 — S/N
**Trigger:** 가지·돌·수문 걸림 상태가 실제로 드러남.
### A — 개별 막힘을 직접 확인한다
- **Immediate Action:** 가지·느슨한 돌·걸쇠를 하나씩 흔들어 본다.
- **Execution:** 큰 가지 제거 → 막는 돌 이동 → 수문 걸쇠 작동 확인.
- **Response:** 디모데가 “아까 걸린 건 이제 안 남았어.”라고 확인.
- **Basic Success:** 물목이 열리고 물이 정상 방향으로 흐른다.
- **Residue:** 개별 막힘이 정리되고 각 부품이 제자리에서 움직인다.
### B — 막힘들의 연결을 따라간다
- **Immediate Action:** 수문 앞이 아니라 위·아래 물높이와 소용돌이를 번갈아 본다.
- **Execution:** 가지 묶음이 돌 틈·수문 모서리를 함께 잡는 연결 확인 → 중심 가지 해제 → 수문을 움직여 흐름 전체 확인.
- **Response:** 디모데가 “여기 하나 풀리니까 저쪽도 같이 내려간다.”고 변화만 짚는다.
- **Basic Success:** A와 동일.
- **Guard:** B가 더 영리한 정답처럼 보이지 않게 A도 완전 복구.
```


### EV_CORE_C01 / 수호자 — 승인 원문 전문

```text
## 1. 수호자 — J/P
**Trigger:** 첫 약한 지점을 받쳐 안전선을 만든 뒤 물살이 옆 구간을 다시 압박.
### A — 범위를 먼저 정하고 차례대로 놓는다
- **Immediate Action:** 단단한 지면에서 무른 가장자리까지 피해야 할 끝점을 세 군데 먼저 잡는다.
- **Execution:** 위쪽 표식 → 선 안쪽 약한 지점 보강 → 아래쪽 표식 순으로 진행한다.
- **Response:** 우리야가 선 바깥으로 물러나며 “여기 안쪽은 비워두면 되겠네.”라고 확인.
- **Basic Success:** 약한 가장자리가 더 무너지지 않고, 주민이 밟지 않을 범위가 분명해진다.
- **Residue:** 세 표식이 하나의 연속된 안전선으로 남는다.
### B — 가장 약한 곳부터 받치며 변화에 맞춰 이어간다
- **Immediate Action:** 새로 깎이는 가장 약한 한 곳에 먼저 받침을 댄다.
- **Execution:** 첫 보강 → 옆으로 파고드는 물을 보고 표식 이동 → 필요한 만큼 다음 받침과 표시 추가.
- **Response:** 가이오가 “좋아, 저쪽은 더 안 먹히네.”라고 상태만 확인.
- **Basic Success:** A와 동일.
- **Residue:** 표식선이 실제 물살을 따라 필요한 곳에만 이어져 있다.
- **Guard:** B를 더 위험한 즉흥으로 연출하지 않는다.
```


### EV_CORE_C02 / 지도자 — 승인 원문 전문

```text
## 6. 지도자 — T/F
**Trigger:** 두 작업 흐름이 같은 통로·상자를 동시에 필요로 함.
### A — 막히는 역할부터 채운다
- **Immediate Action:** 통로에 멈춘 상자와 빈 수령 자리를 보고 병목을 짚는다.
- **Execution:** 운반 1명 배치 → 수령 1명 배치 → 플레이어가 정리 흐름 연결.
- **Response:** 작업자 1이 “이제 여기서 안 막히네.”라고 말한다.
- **Basic Success:** 세 작업이 겹치지 않고 계속 이어진다.
- **Residue:** 사람 위치가 기능별로 명확히 나뉜다.
### B — 각 사람이 이어가기 쉬운 몫으로 나눈다
- **Immediate Action:** 두 작업자의 현재 물건과 맡은 구역을 확인한다.
- **Execution:** 이미 운반 중인 사람은 운반 유지 → 선반 위치를 아는 사람은 받기·자리 안내 → 플레이어가 남은 정리.
- **Response:** 작업자 2가 “난 이쪽 자리를 알고 있으니까 받는 쪽 할게.”라고 확인.
- **Basic Success:** A와 동일.
- **Guard:** B가 더 배려 있고 A가 사람을 도구처럼 다루는 연출 금지.
```


### EV_CORE_C02 / 상인 — 승인 원문 전문

```text
## 7. 상인 — E/I
**Trigger:** 오후 물자의 수량·부피·쓰임·빈 보관 자리가 한 화면에 놓임.
### A — 사용자와 상자를 열며 바로 분류한다
- **Immediate Action:** 첫 상자를 열고 사용 담당자에게 내용물을 바로 보여준다.
- **Execution:** 오늘 쓸 것 작업대 → 다음 상자 보관 → 세 번째도 현장 답을 들으며 즉시 결정.
- **Response:** 담당자가 “이 천은 오늘 써. 끈은 보관 쪽으로 가도 돼.”라고 말한다.
- **Basic Success:** 새 물자가 사용/보관 흐름으로 정확히 연결.
- **Residue:** 상자를 열 때마다 바로 목적지가 정해진다.
### B — 입고표로 먼저 가르고 애매한 것만 확인한다
- **Immediate Action:** 입고표와 사용 계획을 나란히 놓고 표식을 읽는다.
- **Execution:** 명확한 보관 묶음 분리 → 즉시 사용 묶음 분리 → 애매한 한 상자만 사용자 확인.
- **Response:** 담당자가 “이건 오늘 절반만 쓰자.”라고 빈칸을 채운다.
- **Basic Success:** A와 동일.
- **Guard:** I가 혼자 다 아는 방식이 아니라 내부 비교 후 필요한 외부 확인을 하는 구조.
```
