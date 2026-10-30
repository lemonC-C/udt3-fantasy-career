# C01/C02 exact ID29개 — Owner 채택 승인 기록 / 2026-10-06

**상태: OwnerApprovedCurrent / exact 문자열과 검토표 의미의 채택 승인.** 직전29개 ID 채택 질문 뒤 Owner가 “좋아. 진행하자.”라고 답한 범위를 기록한다. 승인 원고는 그대로 유지한다. 이 문서는 전체 Registry v6 LOCK, 실제 Core graph 수용, Action timing, Save migration 또는 새29개 외의 문자열을 승인하지 않는다.

## 1. 승인 대화 원문과 해석 범위

**직전 질문 전문:**

> 다음 C01 적용을 위해 [Owner 검토표](https://app.notion.com/p/3f05072731a7818c8797e5b4febc4482)의 영구 ID 29개(C01 신규 후보 10·기존 ID 채택 근거 미확인 9·C02 REVIEW 10)를 표의 의미대로 채택할까요? 승인 원고는 그대로 유지합니다. 과거 저장의 재해석과 C02 장면 연결은 별도 검증합니다. 처음 주신 ‘미확정 Stable ID는 Owner 승인 전 등록 금지’ 지시에 따라 ID 채택만 확인합니다.

**질문에 제시한 선택 항목 전문:**

1. 29개 ID 채택 승인
2. C01의 19개 ID만 먼저 승인
3. 검토표 수정 후 결정

**이어서 받은 Owner 답변 전문:**

> 좋아. 진행하자.

답변은 구조화된 선택항목 응답이 아니라 같은 채팅의 다음 턴 답변이다. 바로 앞 질문이29개 exact ID와 표의 의미를 한정해 제시했으므로 그 범위의 채택 승인으로 기록했다. “모든 과정 위임”이나 일반적인 “다음으로” 문구를 근거로 다른 신규 ID까지 자동 승인하지 않는다. Root가 직전 질문·선택항목·Owner 다음 답변을 그대로 전달했고, 존재하지 않는 message ID·정확 응답 시각·외부 transcript 파일은 만들어 기록하지 않았다.

직전 최종 안내의 Root 전달 문구도 JSON에 보존했다. 승인 질문의 실제 원문과 위 Owner 답변을 권위 증거로 삼는다. [Owner 검토표](https://app.notion.com/p/3f05072731a7818c8797e5b4febc4482)의 [로컬 전문](D:/unity/project/UDT3/UDT3/Tools/CoreSchemaLocation_20261006/CANON-ID-ADOPTION-REVIEW.md) SHA-256은 `079f04f3ff00fbc202654d6a58091341e8ab0f6005c676a5baf94dac9ac8b51b`다.

## 2. 채택29개와 payload

| 묶음 | 채택 개수 | 이전 상태 | 이번 결정 |
| --- | ---: | --- | --- |
| C01 새 장인S/N·수호자J/P | 10 | 신규 후보 | 제시된 exact 이름과 최신 책임/축/Side 의미 채택 |
| C01 기존 사용 문자열 | 9 | 기존 구현, exact 승인 출처 미회수 | 표의 의미로 채택. 과거 구현 존재를 새 대사/Save 승인으로 확대하지 않음 |
| C02 B T/F·C E/I | 10 | v6 REVIEW 후보 | 제시된 exact 이름과 책임/축/Side 의미 채택. v6 나머지는 그대로 |

아래 Owner 상태는 모두 **OwnerApprovedCurrent**다. 기존 typed 검증기의 `RegistryEntry.status`에는 이미 지원하는 승인값 **ApprovedExisting**를 쓴다. 사람에게 보여주는 승인 상태는 `ownerApproval` metadata와 [adoption29.json](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/adoption29.json)에 별도로 보존한다. 새 enum/저장 token이나 검증기 status를 추가하는 작업이 아니다.

| exact ID | 종류 | 승인된 의미/payload | 묶음 |
| --- | --- | --- | --- |
| `SET_C01_A_STYLE_SN` | ChoiceSet | EV_CORE_C01 / Branch A / JOB_ARTISAN / AXIS_SN / CHO_C01_A_STYLE_S, CHO_C01_A_STYLE_N | C01_NEW_10 |
| `CHO_C01_A_STYLE_S` | Choice | EV_CORE_C01 / Branch A / AXIS_SN / STYLE_S / 가지, 돌, 수문 걸림을 하나씩 확인해, 막고 있는 곳부터 손본다. | C01_NEW_10 |
| `CHO_C01_A_STYLE_N` | Choice | EV_CORE_C01 / Branch A / AXIS_SN / STYLE_N / 물이 막히는 지점들이 어떻게 이어지는지 보고, 흐름을 끊는 연결부터 손본다. | C01_NEW_10 |
| `OP_C01_A_STYLE_S` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_S / EV_CORE_C01 / CHO_C01_A_STYLE_S | C01_NEW_10 |
| `OP_C01_A_STYLE_N` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_SN / STYLE_N / EV_CORE_C01 / CHO_C01_A_STYLE_N | C01_NEW_10 |
| `SET_C01_B_STYLE_JP` | ChoiceSet | EV_CORE_C01 / Branch B / JOB_GUARDIAN / AXIS_JP / CHO_C01_B_STYLE_J, CHO_C01_B_STYLE_P | C01_NEW_10 |
| `CHO_C01_B_STYLE_J` | Choice | EV_CORE_C01 / Branch B / AXIS_JP / STYLE_J / 지킬 범위를 먼저 정하고, 받침과 표시를 차례대로 놓는다. | C01_NEW_10 |
| `CHO_C01_B_STYLE_P` | Choice | EV_CORE_C01 / Branch B / AXIS_JP / STYLE_P / 가장 약한 곳부터 받치며, 물살 변화에 맞춰 표시를 이어간다. | C01_NEW_10 |
| `OP_C01_B_STYLE_J` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J / EV_CORE_C01 / CHO_C01_B_STYLE_J | C01_NEW_10 |
| `OP_C01_B_STYLE_P` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P / EV_CORE_C01 / CHO_C01_B_STYLE_P | C01_NEW_10 |
| `CHO_C01_C_STYLE_J` | Choice | EV_CORE_C01 / Branch C / AXIS_JP / STYLE_J / 필수 물자를 먼저 묶음별로 나누고, 정한 순서대로 건넨다. | C01_EXISTING_9 |
| `CHO_C01_C_STYLE_P` | Choice | EV_CORE_C01 / Branch C / AXIS_JP / STYLE_P / 첫 묶음을 먼저 보내고, 실제 쓰이는 양을 보며 다음 물량을 조정한다. | C01_EXISTING_9 |
| `OP_C01_C_STYLE_J` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J / EV_CORE_C01 / CHO_C01_C_STYLE_J | C01_EXISTING_9 |
| `OP_C01_C_STYLE_P` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_P / EV_CORE_C01 / CHO_C01_C_STYLE_P | C01_EXISTING_9 |
| `CHO_C01_D_STYLE_T` | Choice | EV_CORE_C01 / Branch D / AXIS_TF / STYLE_T / 통과 가능, 금지, 확인 중을 같은 기준과 순서로 나눠 알린다. | C01_EXISTING_9 |
| `CHO_C01_D_STYLE_F` | Choice | EV_CORE_C01 / Branch D / AXIS_TF / STYLE_F / 같은 사실을 지키되, 여행자와 마부가 바로 길을 고를 수 있게 필요한 순서부터 알린다. | C01_EXISTING_9 |
| `OP_C01_D_STYLE_T` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T / EV_CORE_C01 / CHO_C01_D_STYLE_T | C01_EXISTING_9 |
| `OP_C01_D_STYLE_F` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F / EV_CORE_C01 / CHO_C01_D_STYLE_F | C01_EXISTING_9 |
| `N_C01_B_BASIC_GATE` | Node | EV_CORE_C01 / Branch B / STAT_GATE_BASIC / GATE_C01_B_STAMINA_BASIC / STAT_STAMINA 16 | C01_EXISTING_9 |
| `SET_C02_B_STYLE_TF` | ChoiceSet | EV_CORE_C02 / Branch B / JOB_LEADER / AXIS_TF / CHO_C02_B_STYLE_T, CHO_C02_B_STYLE_F | C02_REVIEW_10 |
| `CHO_C02_B_STYLE_T` | Choice | EV_CORE_C02 / Branch B / AXIS_TF / STYLE_T / 나르기, 받기, 정리 중 막히는 역할부터 찾아 사람을 붙인다. | C02_REVIEW_10 |
| `CHO_C02_B_STYLE_F` | Choice | EV_CORE_C02 / Branch B / AXIS_TF / STYLE_F / 같은 일을 끝내되, 각 사람이 지금 감당하기 쉬운 몫과 부담을 보고 나눈다. | C02_REVIEW_10 |
| `OP_C02_B_STYLE_T` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_T / EV_CORE_C02 / CHO_C02_B_STYLE_T | C02_REVIEW_10 |
| `OP_C02_B_STYLE_F` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_TF / STYLE_F / EV_CORE_C02 / CHO_C02_B_STYLE_F | C02_REVIEW_10 |
| `SET_C02_C_STYLE_EI` | ChoiceSet | EV_CORE_C02 / Branch C / JOB_TRADER / AXIS_EI / CHO_C02_C_STYLE_E, CHO_C02_C_STYLE_I | C02_REVIEW_10 |
| `CHO_C02_C_STYLE_E` | Choice | EV_CORE_C02 / Branch C / AXIS_EI / STYLE_E / 곧 쓸 물건을 사용하는 사람들과 상자를 하나씩 열어보며, 바로 쓸 묶음과 보관 묶음을 그 자리에서 나눈다. | C02_REVIEW_10 |
| `CHO_C02_C_STYLE_I` | Choice | EV_CORE_C02 / Branch C / AXIS_EI / STYLE_I / 입고표와 사용 계획으로 먼저 묶음을 가른 뒤, 애매한 상자만 사용하는 사람에게 가져가 확인한다. | C02_REVIEW_10 |
| `OP_C02_C_STYLE_E` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_E / EV_CORE_C02 / CHO_C02_C_STYLE_E | C02_REVIEW_10 |
| `OP_C02_C_STYLE_I` | ResultOperation | ADD_STYLE_OBSERVATION / AXIS_EI / STYLE_I / EV_CORE_C02 / CHO_C02_C_STYLE_I | C02_REVIEW_10 |

Operation의 `sourceChoiceId`는 실제 해당 Method Choice이고 `sourceEventId`도 표의 해당 이벤트다. 새 선택 확정 때 Style1회를 기록하며 Preview·Basic/Deep·Result가 추가 Style을 만들지 않는다. 신규 Job Operation은 이29개에 없다. C02 지도자/전령의 기존 `OP_C02_B_ADD_JOB_LEADER`, `OP_C02_D_ADD_JOB_MESSENGER` 승인은 이전 승인 근거를 유지한다.

## 3. 최신 별도 대장의 변화와 이전 근거 보존

파생 [canon-source-ledger.json](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/canon-source-ledger.json)은 기존 `Tools/CoreCanonStaging_20261006/canon-source-ledger.json`을 복제한 뒤 이번29개 승인 근거만 추가했다.

- 기존1,325개 → 새1,344개: 새C01 후보10개·기존미등록C01 문자열9개를 추가했다.
- 기존C02 REVIEW10개는 같은 문자열/종류를 유지하며 승인 상태와 Owner 출처를 추가했다.
- RegistryEntry의 ApprovedExisting은1,312개, CurrentTargetReview는3개다. 나머지 Tombstone15·Candidate12·Historical1·ObservedUnverified1은 그대로다.
- 사람용 `ownerApproval.status=OwnerApprovedCurrent`는 이번29개에만 기록한다.
- 이전1,251/1,325개 대장·검수 로그·원문 파일은 수정하지 않았다. 기존 대장SHA·원문SHA와 이번 채택JSONSHA를 파생 출처에 보존한다.
- 기존 unknownExactIds·폐기값·특별 Reveal/카드 후보를 자동 승인하지 않는다. 이전 미회수9개는 이번 명시 채택으로 닫았으며 다른 Canon 공백의 전체 종료를 선언하지 않는다.

C01 과거 A장인J/P·B수호자S/N의 Set/Choice/Operation entries는 원래 payload·출처·notes·승인 상태를 바꾸지 않고 그대로 유지했다. `semanticCollisionIds.approvedReplacementMapping=null`도 보존했다. 별도 `latestStyleIdBindings`에는 새 authoring에 쓰는 A장인S/N·B수호자J/P와 C02 최신 B/C Style ID만 기록하며, 원시 Save observation을 새 의미로 변환하는 Alias로 사용하지 않는다.

## 4. typed 검증과 C01 A/B 의미 충돌을 해소할 실제 조건

1. `StableIdRegistryValidation`은 동일 문자열1정의·typed namespace·kind·허용 status·출처를 검사한다. 새대장에서는 Owner 승인 근거와 함께 지원되는 ApprovedExisting을 사용하므로 새 status를 코드에 추측 추가하지 않는다.
2. `CheckAxisSides`는 AXIS_SN↔S/N, AXIS_JP↔J/P를 검사한다. 새C01 A Set은S/N 두Choice, B Set은J/P 두Choice로 구성한다.
3. `CheckEvidencePayload`에서 각Style Operation의 Event·Choice·Axis·Side가 실제 선택과 정확히 일치해야 한다. sourceChoiceId를 이전J/P·S/N Choice로 남겨두면 대장 승인과 관계없이 오류다.
4. `StableIdRegistryProjectScan.CheckSemantics`는 책임 Job selector를 정확히1개 찾고 그책임 Branch의 Style Set을 정확히1개 찾는다. 최신 격리C01에 A의새SN Set1개·B의새JP Set1개만 둬야 한다. 같은candidate의 Branch에 과거Set까지 함께 추가하면 ambiguity로 STYLE_MEANING_CONFLICT가 남는다.
5. 책임 Choice/Job은 기존 `CHO_C01_RESP_A→JOB_ARTISAN`, `CHO_C01_RESP_B→JOB_GUARDIAN` identity를 유지한다. UI 표시순번1수호자/2장인을 이유로 저장슬롯A/B를 서로 교환하지 않는다.
6. 오래된 Production Catalog와 최신candidate Catalog는 검사범위를 분리한다. Owner 승인대장을 읽었다고 Production의 옛Style graph가 최신으로 고쳐지지 않는다. 원래Catalog의 기존축 conflict는 그대로 진단하고, 새candidate만 최신정본/일치payload/closure로 검증한다.
7. `CoreCanonStagingValidation.Id`의 ApprovedExisting gate를 통과하는 것은 exact 채택 검사다. sourceSHA·독립binding·경로·완료·원문·Basic→Deep 검증은 별도이며29개 ID 승인으로 graphAccepted=true를 설정하지 않는다.

## 5. 승인에 포함되지 않은 후속 수용 조건

- C01 최신 Method→Basic/Deep→Result 성취의 정확한 원문/binding 검수. 특히 장인 Method 수행과Craft16의 큰가지 제거 성취 중복은 승인원문을 임의 변경하지 않고 검토해야 한다.
- C02 C의Style 이후 실제 Method 수행과RESULT 진입 시점. SourceNode fallback의 기술 가능성만으로 결과를 먼저 기록해도 된다고 승인하지 않는다.
- C01/C02 새회차14/12경로·7/6결과 전체 수용과 본편 Catalog 적용.
- C01 옛A/B 및 C02 로컬v1 B/D·문서v2 B/C raw history, contentVersion, 유효 Evidence, receipt, Active Event 재개의 이행.
- SaveVersion 증가, NPC 관계 변화, 보상/자동카드, C02Visual Seed 발견 기록, 후보Branch Memory4개.
- 전체Registry v6 LOCK: 이번밖의 JOB_ALCHEMIST·C20Payoff REVIEW3개는 REVIEW로 남긴다.

SaveVersion14를 유지한다. 이번 채택은Owner 저장을 읽거나 변경하지 않았고새Unity/그래픽검사를실행한근거도아니다. 이후root가W2의C01한기능을구현하여최신14경로/7결과·원문·재개·exactly-once를검증한다.

## 6. 산출물과 재현 근거

- 승인 원문·한정범위·29payload: [adoption29.json](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/adoption29.json).
- 최신별도Registry출처대장: [canon-source-ledger.json](D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/canon-source-ledger.json).
- 이전출처대장: [CoreCanonStaging 대장](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/canon-source-ledger.json), SHA-256 `d9435b3cd9522e22bf1d1c5d833f25b30d1f4a37ac34acfe9cba62a52cae39a9`.
- 기존최신책임·Method·셀별상태전문: [exact-wiring-review.json](D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/exact-wiring-review.json), SHA-256 `7aab702a2d793ef8eb529a0200fe0646e0f3e5e8302a22ecfe6b625d9ae708ed`.
- 이Markdown과채택JSON은SourceEvidence이며새Runtime게임ID를문서관리상태나검사코드에서추가생성하지않는다.
