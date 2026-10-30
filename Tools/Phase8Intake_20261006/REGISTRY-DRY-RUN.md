# Registry v6 대응표 — 2026-10-06 — READ ONLY / REVIEW

이 문서는 Commit A 전 준비 자료다. 새 Stable ID를 확정하거나 Production 코드·Core Asset·SaveVersion을 변경하지 않았다. `REGISTRY-DRY-RUN.json`은 근거/문자열 조사용이며 Runtime import 파일이 아니다.

## 1. 출처와 우선순위

1. `UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt`: 선택 문구·직업·Style·Stat 의미의 최신 승인 정본. 표시 순번을 Stable Branch ID 대응으로 추정하지 않는다.
2. [11-4-C. Registry v6 Migration Spec](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea): 2026-10-05 편집본. 문서 자체가 **v0.1 REVIEW**이며 실제 코드/Validator PASS 전 v6 최종 LOCK 금지.
3. [11-3-2. 기존 Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910): v5 Addendum와 이전 승인 영구 ID/과거 의미를 보존하는 근거. v6과 충돌하는 현행 해석은 v6 목표를 따르되 이력을 삭제하지 않는다.
4. 현재 Unity `Assets/_UDT3/Data/CoreEvents/C01_Test.asset`, `C02_Test.asset`: **현재 구현 사실**. 최신 서사 정본을 덮어쓰는 기획 권위가 아니다.

JSON에는 위 Notion 두 페이지 응답 전문, TXT SHA-256, 검사 대상 Core Asset 해시, 항목별 문자열 출현 위치를 보존했다.

## 2. 상태 구분

| 상태 | 의미 |
|---|---|
| CURRENT_TARGET_CONFIRMED_IN_REVIEW | exact ID가 v6 문서에 명시되어 있음. 구현 목표이지만 v6 최종 승인 완료라는 뜻은 아님 |
| RETAIN_FROM_APPROVED_REGISTRY | 기존 승인 Registry의 exact ID. 이미 승인된 ID를 새 후보로 되돌리지 않음 |
| TOMBSTONE_PRESERVE_NO_ALIAS | 과거 ID/의미를 보존하며 새 콘텐츠 참조와 자동 의미 치환 금지 |
| RETAIN_PREVIOUSLY_CONFIRMED_AS_STATED_BY_V6 | v6가 기존 확정이라고 명시한 exact ID. 상세 원고 연결 검증은 별도 |
| EXPLICIT_V01_PROPOSAL_NOT_APPROVED | v6 §7이 명시적으로 별도 승인 대상으로 남긴 후보. 자동 import/신규 확정 금지 |
| SEMANTIC_COLLISION | 동일 슬롯/기록이 현재 코드와 새 정본에서 다른 책임·축을 뜻함. 확정 이동표 없음 |

참조 수는 **정확한 문자열의 정적 출현 횟수**다. 정의·Operation key·검증 assert가 모두 포함되며 실행 횟수나 graph reachable 판정이 아니다. Runtime code와 Editor/Debug code, 현행 Core Asset과 과거 단수 CoreEvent Asset을 따로 센다. Tools 원고/이력과 Owner Save는 집계 대상에서 제외했다.

## 3. 바로 기계 등록 준비가 가능한 범위

- 현재 Job10 문자열과 표시명, 기존 Stat9/Style4축·8Side/Event20의 namespace 검증 목록. JOB_INVENTOR는 현재 직업 목록에서 제외하고 Tombstone으로 보존한다. **Inventor→Alchemist Alias는 만들지 않는다.**
- C02 A J/P와 D J/P는 exact ID 보존. D의 정확한 5개 문자열은 v5 본문에서 확인했다.
- C02 B T/F와 C E/I의 Set/Choice/Operation 각 5개는 v6에 exact ID가 있다. 등록 자체와 실제 Node/원고 연결은 분리한다.
- 과거 C02 B E/I 5개와 C J/P 5개는 Tombstone 목록에 둘 수 있다. 현재 로컬 C02의 Style list는 비어 있으므로 현재 Data에서 발견된 옛 Style로 오기하지 않는다.
- `OP_C02_B_ADD_JOB_LEADER`, `OP_C02_D_ADD_JOB_MESSENGER`는 2026-09-25 v5에 이미 명시되어 있다. 예전 `OP_C02_B_ADD_JOB`, `OP_C02_D_ADD_JOB`를 새 직업 의미로 재사용할 필요가 없다.
- `PAYOFF_C20_ALCHEMIST_A`, 과거 `PAYOFF_C20_INVENTOR_A`, `PAYOFF_SET_C20_SLOT_1`의 문자열은 v6에 있다. 등록만 준비할 수 있으며 아직 C20 현행 구현과 Job10 전체 mapping을 검증한 것이 아니다.
- Registrar/Validator의 중복 ID·namespace·deprecated 분류 등 공통 규칙을 준비할 수 있다. existing NPC/Life 증분 대장은 별도 보존하며 재승인을 요구하거나 누락하지 않는다.

**단, 이 준비 가능 목록은 Commit A 전체 PASS와 다르다.** 현재 C02 Data/Builder/Audit에는 deprecated 참조가 있으므로 진짜 current-reference Validator는 이를 오류로 보고해야 한다. 오류를 감추려고 C02를 검사 대상에서 제외하거나 Legacy ID를 Active로 허용해서는 안 된다.

## 4. 의미 충돌 — 자동 Mapping 금지

| 대상 | 현재 구현 | 새 정본 | 판정/필요 결정 |
|---|---|---|---|
| C01 장인/수호자 책임 | A=장인, B=수호자 | TXT 순서 1=수호자, 2=장인 | UI 순서는 Stable 슬롯이 아니다. CHO_C01_RESP_A/B 교환을 승인 mapping으로 기록하지 않음 |
| C01 A/B Style | A 장인 J/P, B 수호자 S/N | 장인 S/N, 수호자 J/P | 기존 SET_C01_A_STYLE_JP / SET_C01_B_STYLE_SN와 관찰/결과/Callback의 의미 충돌. 정확한 현행 Branch→ID 표와 과거 이력 제외 정책 필요 |
| C02 B | CHO_C02_RESP_B, N_C02_B_ENTER, OP_C02_B_ADD_JOB → 수호자 | 지도자 T/F, 별도 OP_C02_B_ADD_JOB_LEADER | 새 Job Operation 문자열은 확인됨. 오래된 같은 Choice/Node 문자열의 의미까지 변환해도 된다는 뜻은 아님 |
| C02 D | CHO_C02_RESP_D, N_C02_D_ENTER, OP_C02_D_ADD_JOB → 발명가 | 전령 J/P, 별도 OP_C02_D_ADD_JOB_MESSENGER | 과거 발명가 Evidence를 전령 또는 연금술사로 치환 금지. provenance와 active cursor 처리 필요 |
| C02 과거 문서의 B/C 축 | v5 B E/I, C J/P; 로컬 Style list는 빈 상태 | B T/F, C E/I | 과거 Stage 기록은 보존하고 현재 계산에서 제외. 새축으로 이름만 바꾸지 않음 |

관련 실제 위치:

- `C01_Test.asset:503`: 책임; `:544`: A J/P; `:572`: B S/N; `:657`: 재주16; `:671`: 체력16; `:685`: 재주28.
- `C02_Test.asset:238`: 책임; `:277`: 빈 Style; `:279`: Job Operations; `:296`: JOB_GUARDIAN; `:318`: JOB_INVENTOR; `:338`: 빈 Completion.
- `C02TestDataBuilder.cs:284` 및 `:300`: 과거 책임 validation 기대값. Asset만 고치고 Builder/Audit를 그대로 두면 옛 의미가 재생성될 수 있다.

이번 검사에서는 위 항목의 `approvedReplacementMapping`을 만들지 않았다. Source string 위치만 JSON에 기록했다.

## 5. 아직 원문 연결이 필요한 항목

### C08

v6는 Bard E/I와 AXIS_EI·STYLE_E/I를 명시한다. 새 exact dialogue block ID는 **실제 현행 데이터 naming pattern 확인 후 확정**이라고 문서에서 보류한다. 현재 Assets에서 C08 구현 데이터가 발견되지 않아 새 IDs를 만들지 않았다. 과거 T/F Path가 발견되면 삭제 대신 historical 보존하고 현행 graph reachable 0을 검증해야 한다.

### C20

v6는 `PAYOFF_SET_C20_SLOT_1 / SLOT_2`라고 축약한다. SLOT_2의 full spelling은 해당 문장만으로 exact-ID 확인에 넣지 않았다. JSON에 `PAYOFF_SET_C20_SLOT_2`를 **축약 확장 미확인 항목**으로 분리했으며 채택하지 않았다. 원래 special runtime sample과 나머지 Job9 Payoff mapping/slot2 variant 구조를 확인해야 한다.

### Schema2

- `CoreNode.sceneLocationId`는 이미 존재한다 (`CoreNode.cs:15`, getter :37).
- `CoreEventDefinition.locationId`와 `CORE_CONTENT_SCHEMA_VERSION`은 현재 소스에서 발견되지 않았다.
- 따라서 단순 버전 상수 추가만으로 schema2와 장소 fallback이 구현됐다고 할 수 없다. 대표 장소 필드·기존 빈 값의 처리·scene override→event fallback 경로를 실제 기존 코드에 맞춰 구현/검증해야 한다.
- 이는 SaveVersion15를 올리는 근거가 아니다. 이번 단계에서 Save14를 유지한다.

### Reveal/Story 후보 12개

v6 §7은 아래를 명시적으로 v0.1 후보로 분류한다. exact spelling을 발견한 것과 승인 상태는 별개다.

- REVEAL_C03_PATH_GLYPH
- REVEAL_C04_OUTSIDER_WARNING
- REVEAL_C06_DAMAGED_LEDGER_CONFIRMED
- REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND
- REVEAL_C10_CONFLICTING_FIELD_NOTES
- REVEAL_C11_RECORD_ORDER_ANOMALY
- REVEAL_C12_HE_STAYED_BEHIND
- REVEAL_C14_CURRENT_RECORD_THEFT_CONFIRMED
- REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED
- REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED
- REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING
- FLAG_STORY_C18_SELF_PROOF_PRESSURE

## 6. Commit A 완료 조건의 순서 문제

첨부 인계문은 A에서 Registry/Schema만 바꾸고, B에서 Data Sync를 하며, 동시에 A 종료 시 Deprecated current-reference 오류 0을 요구한다. 현재 소스의 C02 Data가 JOB_INVENTOR 및 과거 B/D Operations를 직접 참조하므로 **A에서 Data를 그대로 둔 채 이 종료 조건을 만족시킬 수 없다.**

먼저 할 수 있는 것은 Registry/Schema 준비와 dry-run error inventory다. A 단독을 PASS로 꾸미지 말고, Data 변경 범위를 B에 유지한 채 A의 current-reference 검증을 '기존 차이로 미통과, B에서 해소'로 명시할지 구현 작업 순서를 확정해야 한다. 이번 문서는 원래 단계 정의를 임의 변경하지 않는다.

## 7. 다음 구현 단위

1. 현재 코드·.meta·ProjectSettings 및 Owner Save 보호 snapshot을 확보한다.
2. exact-ID 확인된 범위로 Registry 기계 목록/Validator를 작성하되 후보 12개와 미확인 C08/C20 ID는 포함하지 않는다.
3. C01/C02 의미 충돌과 A/B 종료 조건의 의존성을 해결한 후 현행 Data 연결 계획을 정한다.
4. schema2의 location field/fallback을 독립 변경으로 검증한다. 저장 구조·Calendar 동작은 이 단계에서 수정하지 않는다.

Compile/Unity 실행/Save 이동/242 Route/Seed Audit는 아직 수행하지 않았다. 이 문서의 집계는 정적 dry-run이며 Phase 8 구현 PASS가 아니다.

## 8. ID별 정적 출현 수

아래 표는 부속 JSON과 동일하게 자동 집계했다. C=현행 C01/C02 Asset, R=Runtime/Core/State 등 코드, E=Editor/Debug 코드, O=기타 Asset/Resources, H=과거 단수 CoreEvent Asset. 모든 값은 문자열 출현 횟수다.

검사 파일 **392개**, exact-ID 항목 **107개**, 그중 Tombstone **15개**, 명시적 미승인 후보 **12개**. 아래 107개는 전역 Registry 전체가 아니라 이번 v6 변경과 핵심 공통 ID의 조사 범위다.

| ID | 분류 | C | R | E | O | H |
|---|---|---:|---:|---:|---:|---:|
| `JOB_GUARDIAN` | v6 현행 목표 | 4 | 0 | 13 | 0 | 1 |
| `JOB_HEALER` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_PIONEER` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_ARTISAN` | v6 현행 목표 | 4 | 0 | 33 | 0 | 1 |
| `JOB_ALCHEMIST` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_TRADER` | v6 현행 목표 | 4 | 0 | 10 | 0 | 1 |
| `JOB_PROPHET` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_MESSENGER` | v6 현행 목표 | 2 | 0 | 5 | 0 | 1 |
| `JOB_BARD` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_LEADER` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `JOB_INVENTOR` | Tombstone 보존 | 2 | 0 | 5 | 0 | 0 |
| `SET_C02_A_STYLE_JP` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_A_STYLE_J` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_A_STYLE_P` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_A_STYLE_J` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_A_STYLE_P` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `SET_C02_B_STYLE_TF` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_B_STYLE_T` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_B_STYLE_F` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_B_STYLE_T` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_B_STYLE_F` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `SET_C02_C_STYLE_EI` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_C_STYLE_E` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_C_STYLE_I` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_C_STYLE_E` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_C_STYLE_I` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `SET_C02_D_STYLE_JP` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_D_STYLE_J` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_D_STYLE_P` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_D_STYLE_J` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_D_STYLE_P` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `SET_C02_B_STYLE_EI` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_B_STYLE_E` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_B_STYLE_I` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_B_STYLE_E` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_B_STYLE_I` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `SET_C02_C_STYLE_JP` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_C_STYLE_J` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `CHO_C02_C_STYLE_P` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_C_STYLE_J` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_C_STYLE_P` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_A_ADD_JOB` | 기존 승인 보존 | 2 | 0 | 4 | 0 | 0 |
| `OP_C02_C_ADD_JOB` | 기존 승인 보존 | 2 | 0 | 4 | 0 | 0 |
| `OP_C02_B_ADD_JOB_LEADER` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_D_ADD_JOB_MESSENGER` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `OP_C02_B_ADD_JOB` | Tombstone 보존 | 2 | 0 | 4 | 0 | 0 |
| `OP_C02_D_ADD_JOB` | Tombstone 보존 | 2 | 0 | 4 | 0 | 0 |
| `N_C02_RECONVERGE_90` | Tombstone 보존 | 1 | 0 | 3 | 0 | 0 |
| `PAYOFF_C20_ALCHEMIST_A` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `PAYOFF_SET_C20_SLOT_1` | v6 현행 목표 | 0 | 0 | 0 | 0 | 0 |
| `PAYOFF_C20_INVENTOR_A` | Tombstone 보존 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C05_CURRENT_ERASURE_CONFIRMED` | 기존 확정(v6 명시) | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C08_APOLOGY_FRAGMENT` | 기존 확정(v6 명시) | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C13_ROADKEEPER_REVERSAL` | 기존 확정(v6 명시) | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C03_PATH_GLYPH` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C04_OUTSIDER_WARNING` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C06_DAMAGED_LEDGER_CONFIRMED` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C10_CONFLICTING_FIELD_NOTES` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C11_RECORD_ORDER_ANOMALY` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C12_HE_STAYED_BEHIND` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C14_CURRENT_RECORD_THEFT_CONFIRMED` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `FLAG_STORY_C18_SELF_PROOF_PRESSURE` | 미승인 후보 | 0 | 0 | 0 | 0 | 0 |
| `STAT_STAMINA` | 기존 승인 보존 | 1 | 1 | 63 | 2 | 0 |
| `STAT_KNOWLEDGE` | 기존 승인 보존 | 0 | 1 | 2 | 2 | 0 |
| `STAT_AGILITY` | 기존 승인 보존 | 0 | 1 | 23 | 3 | 0 |
| `STAT_CRAFT` | 기존 승인 보존 | 2 | 1 | 35 | 2 | 0 |
| `STAT_OBSERVATION` | 기존 승인 보존 | 0 | 1 | 2 | 3 | 0 |
| `STAT_EMPATHY` | 기존 승인 보존 | 0 | 1 | 1 | 2 | 0 |
| `STAT_LEADERSHIP` | 기존 승인 보존 | 0 | 1 | 0 | 0 | 0 |
| `STAT_CREATIVITY` | 기존 승인 보존 | 0 | 1 | 1 | 3 | 0 |
| `STAT_INTUITION` | 기존 승인 보존 | 0 | 1 | 0 | 2 | 0 |
| `AXIS_EI` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `AXIS_SN` | 기존 승인 보존 | 3 | 0 | 3 | 0 | 0 |
| `AXIS_TF` | 기존 승인 보존 | 3 | 0 | 3 | 0 | 0 |
| `AXIS_JP` | 기존 승인 보존 | 6 | 0 | 14 | 0 | 0 |
| `STYLE_E` | 기존 승인 보존 | 0 | 1 | 0 | 0 | 0 |
| `STYLE_I` | 기존 승인 보존 | 0 | 1 | 0 | 0 | 0 |
| `STYLE_S` | 기존 승인 보존 | 2 | 1 | 5 | 0 | 0 |
| `STYLE_N` | 기존 승인 보존 | 2 | 1 | 5 | 0 | 0 |
| `STYLE_T` | 기존 승인 보존 | 2 | 1 | 2 | 0 | 0 |
| `STYLE_F` | 기존 승인 보존 | 2 | 1 | 5 | 0 | 0 |
| `STYLE_J` | 기존 승인 보존 | 4 | 1 | 27 | 0 | 0 |
| `STYLE_P` | 기존 승인 보존 | 4 | 1 | 12 | 0 | 0 |
| `EV_CORE_C01` | 기존 승인 보존 | 15 | 0 | 106 | 2 | 1 |
| `EV_CORE_C02` | 기존 승인 보존 | 5 | 0 | 52 | 0 | 0 |
| `EV_CORE_C03` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C04` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C05` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C06` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C07` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C08` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C09` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C10` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C11` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C12` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C13` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C14` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C15` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C16` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C17` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C18` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C19` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |
| `EV_CORE_C20` | 기존 승인 보존 | 0 | 0 | 0 | 0 | 0 |

### C01/C02 의미 충돌 ID의 현재 두 Core Asset 내 출현 수

| ID | C01 | C02 |
|---|---:|---:|
| `CHO_C01_RESP_A` | 4 | 0 |
| `CHO_C01_RESP_B` | 4 | 0 |
| `SET_C01_A_STYLE_JP` | 2 | 0 |
| `SET_C01_B_STYLE_SN` | 2 | 0 |
| `CHO_C01_A_STYLE_J` | 4 | 0 |
| `CHO_C01_A_STYLE_P` | 4 | 0 |
| `CHO_C01_B_STYLE_S` | 4 | 0 |
| `CHO_C01_B_STYLE_N` | 4 | 0 |
| `OP_C01_A_ADD_JOB` | 2 | 0 |
| `OP_C01_B_ADD_JOB` | 2 | 0 |
| `CHO_C02_RESP_B` | 0 | 3 |
| `CHO_C02_RESP_D` | 0 | 3 |
| `N_C02_B_ENTER` | 0 | 2 |
| `N_C02_D_ENTER` | 0 | 2 |

### 보존할 NPC/Life 증분 대장

아래 대장은 현행 코어 Registry보다 나중의 실제 승인/위임 채택을 포함한다. 이번 107개 검토표로 전체를 대체하지 않는다.

- `Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json` — 상태 `OWNER_APPROVED`, SHA-256 `3ea4d3691fe20161c2f7a7d70cd78b1e83ff787b032b33f49a466eb7f026d563`.
- `Tools/GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json` — 상태 `OWNER_APPROVED`, SHA-256 `617dd61a6a3cd4607932b69342f4961ed30ba450f0c0c8d81796ae3ab50c72ce`.
- `Tools/NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json` — 상태 `OWNER_APPROVED`, SHA-256 `291cefc746a9346f53d459d53c210d01d6eb52de730f8ed60947cea2317677e5`.
- `Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json` — 상태 `ADOPTED_UNDER_OWNER_DELEGATED_AUTHORITY`, SHA-256 `a295647f968a1eac214c21fa012781205d3999a97ca80d227064bd55ea787cf9`.
