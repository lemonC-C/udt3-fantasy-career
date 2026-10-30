# W1 후보 Registry 출처 대장 검토 — 2026-10-06

**상태: 읽기 전용 근거 정리. 신규 게임 ID 승인·Runtime 등록·Save 이관·Production 구현 완료 보고가 아니다.**

파일: `Tools/RegistryValidation_20261006/canon-source-ledger.json`. 정확한 문자열과 해당 문자열이 승인되었는지를 분리했다. 과거 승인 대장의 ID는 보존하되, 그 ID의 원고·조건·보상·현재 해석이 새 정본으로 자동 승인되었다고 확대하지 않았다.

## 1. 이번 조사 범위

- 기존 `REGISTRY-DRY-RUN.json`의 107개 v6 변경·공통 도메인 항목과 semantic collision / unknown exact ID 기록.
- 같은 JSON에 보존된 11-3-2 Base Registry v5와 11-4-C v6 Migration REVIEW 문서 전문. 이번 에이전트는 보존된 fetch를 읽었으며, 실시간 Notion 재조회·문서 수정은 하지 않았다.
- 가이오·13 NPC 승인 Addendum 네 개의 exact ID 전부, 업무 도입 채택 대장, 개인수련·방문·배우기·Mode·해금 증거의 승인 범위.
- 관련 Production 파일은 현재 관찰 근거로만 읽었다. 파일에 문자열이 출현하는 사실을 승인 근거로 삼지 않았다.

이 대장은 전체 게임의 모든 ID·686개 승인 원고의 전체 실행 그래프를 등록한 것이 아니다. 실행 ID가 아직 없는 원고에 이름을 만들어 넣지 않았다. 기존 C01/C02 Asset 안의 정의·참조와 Runtime / Editor / historical 자산의 검사 범위는 부모 작업의 검증기에서 별도로 판정한다.

## 2. 분류와 우선순위

| status | 권위 범위 |
|---|---|
| `ApprovedExisting` | 기존 exact ID 승인 또는 기존 위임 채택 근거가 있음. 그 조건·원고·저장 의미를 자동 변경할 권한은 아님 |
| `CurrentTargetReview` | v6 REVIEW 문서에 exact 현재 목표가 명시됨. 현재 후보 Registry 검토에 포함하되 최종 v6 LOCK·Runtime 채택 완료라고 보고하지 않음 |
| `Tombstone` | 과거 승인·실제 사용을 보존하나 새 현행 콘텐츠에서 사용 금지. 의미 Alias 금지 |
| `Historical` | 폐기된 문서 후보나 이력. 현행 사용·Alias 금지 |
| `Candidate` | 문서 자체가 미승인 후보라고 명시. exact spelling이 있어도 현행 권위 목록에 승격 금지 |
| `ObservedUnverified` | 관찰 또는 미확인 축약 확장. 승인·정확한 현재 매핑이 확인되지 않음 |

동일 ID가 여러 출처에 있으면 한 항목으로 병합하고 `source`와 `notes`에 모든 근거를 보존한다. 최신 Tombstone / Candidate / Historical 제약을 기존 승인 흔적보다 우선한다. 기존 승인된 ID가 v6 REVIEW 목표에 다시 나온다는 이유만으로 승인을 취소하지 않는다. 그 항목은 `ApprovedExisting`, `currentTargetReview=true`로 보존하며 현재 의미 전환은 별도 검증한다.

## 3. Job10 / Stat9 / Axis4 / Side8 / Event20 exact 문자열

### Job10

현행 직업 목록과 정확한 문자열은 v6 §1이 목표로 제시한다. 아래 9개는 v5에 같은 exact ID의 기존 승인이 있다. `JOB_ALCHEMIST`는 v6 REVIEW에서 확인된 신규 문자열이며 이 대장에서 승인하지 않았다.

| exact ID | 표시명 | ledger 상태 | 근거 |
|---|---|---|---|
| `JOB_GUARDIAN` | 수호자 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_HEALER` | 치유자 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_PIONEER` | 개척자 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_ARTISAN` | 장인 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_ALCHEMIST` | 연금술사 | `CurrentTargetReview` | v6 §1 현행 목표 / v6 문서 자체는 REVIEW |
| `JOB_TRADER` | 상인 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_PROPHET` | 예언자 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_MESSENGER` | 전령 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_BARD` | 음유시인 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |
| `JOB_LEADER` | 지도자 | `ApprovedExisting` | v6 §1 현행 목표 / v5 §3 exact 승인 |

`JOB_INVENTOR`는 별도 Tombstone으로 보존한다. Inventor → Alchemist Alias, 과거 발명가 Evidence → 연금술사 Evidence 자동 이관은 만들지 않는다. `JOB_TRADER` 표시명 변경은 같은 Stable ID를 유지하며 과거 표시명 교역가는 이력으로 보존한다.

### Stat9

| exact ID | 표시명 | 근거 / 범위 |
|---|---|---|
| `STAT_STAMINA` | 체력 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_KNOWLEDGE` | 지식 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_AGILITY` | 기민 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_CRAFT` | 재주 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_OBSERVATION` | 관찰 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_EMPATHY` | 공감 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_LEADERSHIP` | 통솔 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_CREATIVITY` | 창의 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |
| `STAT_INTUITION` | 직감 | v5 §4·Owner Approval의 기존 exact 승인. `PlayerState` 관찰만으로 승인한 것이 아님 |

`JOB_LEADER`와 `STAT_LEADERSHIP`, `JOB_ARTISAN`과 `STAT_CRAFT`는 각기 다른 namespace다. 개인수련 7종이라는 이유로 Stat9를 7종으로 줄이지 않는다. 통솔·직감 수련 카드가 존재하지 않는 것을 신규 수련 카드 추가 근거로 사용하지 않는다.

### StyleAxis4 / StyleSide8

| Axis exact ID | Side exact IDs | 권위 / 검증 |
|---|---|---|
| `AXIS_EI` | `STYLE_E`, `STYLE_I` | v5 §5 기존 승인 / EI에는 E·I만 허용 |
| `AXIS_SN` | `STYLE_S`, `STYLE_N` | v5 §5 기존 승인 / SN에는 S·N만 허용 |
| `AXIS_TF` | `STYLE_T`, `STYLE_F` | v5 §5 기존 승인 / TF에는 T·F만 허용 |
| `AXIS_JP` | `STYLE_J`, `STYLE_P` | v5 §5 기존 승인 / JP에는 J·P만 허용 |

축과 Side의 유효 조합 목록은 정확히 잠겨 있다. 이 목록이 사건별 ChoiceSet/Choice/Operation의 새 매핑까지 승인했다는 뜻은 아니다.

### Core Event20

| 묶음 | exact Stable IDs | 기존 승인 의미 |
|---|---|---|
| C01–C05 | `EV_CORE_C01`, `EV_CORE_C02`, `EV_CORE_C03`, `EV_CORE_C04`, `EV_CORE_C05` | v5 §12·Owner Approval / STANDARD |
| C06–C10 | `EV_CORE_C06`, `EV_CORE_C07`, `EV_CORE_C08`, `EV_CORE_C09`, `EV_CORE_C10` | v5 §12·Owner Approval / STANDARD |
| C11–C15 | `EV_CORE_C11`, `EV_CORE_C12`, `EV_CORE_C13`, `EV_CORE_C14`, `EV_CORE_C15` | v5 §12·Owner Approval / STANDARD |
| C16–C18 | `EV_CORE_C16`, `EV_CORE_C17`, `EV_CORE_C18` | v5 §12·Owner Approval / STANDARD |
| C19 | `EV_CORE_C19` | v5 §12·Owner Approval / NARRATIVE_BREAK |
| C20 | `EV_CORE_C20` | v5 §12·Owner Approval / FINALE_PAYOFF |

C03–C20의 Event ID가 존재한다는 사실은 해당 Production Asset·Calendar 예약·실행 노드가 구현되어 있다는 뜻이 아니다. 표의 ID는 기존 승인 목록에서 직접 추출했으며 `C01~C20` 문구를 보고 새 ID를 생성하지 않았다. C08 제목은 v6에 명시된 새 표시명 「전해지지 못한 편지」를 따를 수 있으나 Event ID는 `EV_CORE_C08`을 유지한다.

## 4. 기존 NPC / Life 승인 대장 보존

| 대장 | 선언 상태 | exact ID 수 | 보존 범위 |
|---|---|---:|---|
| `Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json` | `OWNER_APPROVED` | 312 | Gaius additional 312 exact scene/node/choice IDs; conditions/rewards are not implicitly approved. |
| `Tools/GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json` | `OWNER_APPROVED` | 10 | Gaius first general visit only, 10 new exact IDs. |
| `Tools/NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json` | `OWNER_APPROVED` | 120 | 12 other NPC first general visits only, 120 new exact IDs; mandatory Idro onboarding excluded. |
| `Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json` | `ADOPTED_UNDER_OWNER_DELEGATED_AUTHORITY` | 518 | 518 exact execution IDs under delegated implementation authority; not individual name approval. |

네 Addendum의 합은 **960개이며 중복 없이 960개**다. 모든 항목의 Scene / Node / Choice 종류와 출처를 그대로 보존했다. 승인된 가이오 312개를 다시 후보로 돌리거나, 지금 Resources에 연결된 장면만 추려 나머지 승인을 삭제하지 않는다. 13명 첫 일반 방문 120개 승인은 이드로 필수 온보딩 승인까지 확대하지 않는다. 원고 승인과 첫 Trust·Stage·Cameo·보상 조건의 확정을 구별한다.

추가로 누락되기 쉬운 별도 대장을 포함했다.

| 근거 | 보존한 exact 값 | 주의점 |
|---|---|---|
| `Tools/NpcVisitWork_20261004/source-map.json` | `PRELUDE_*_WORK_FINISH` 정확히 12개 | 기존 업무 도입 기술 영구 ID. 명칭 개별 Owner 승인이라고 표현하지 않고 기존 생활대화 구현 위임 채택으로 기록 |
| `Tools/PLAN-01-APPROVED-HANDOFF.md` | 상위 Mode 8개 / 초기 Card 3개 | Mode와 Card의 namespace를 혼합하지 않음 |
| `Tools/LIFE-03-01-CRAFT-HANDOFF.md` | `ACT_TRAIN_SELF_CRAFT_BASIC` | 재주 카드 하나의 후속 승인. 다른 후보 일괄 승인으로 확대 금지 |
| `Tools/LIFE-03-02-TRAINING-HANDOFF.md` | 개인수련 7개 / 해금 증거 3개 | 해금 판정은 읽기 전용. 실제 구매 / 일반 대화 정상 완료만 기록 |
| Base Registry v5 2026-09-20 방문 Addendum | 방문 Card 13개 | 장소 표시명을 새로운 `LOC_*` 값으로 추정하지 않음 |
| `Tools/LifeCompletion_20261004/learning-content-ledger.json` | 배우기 `ACT_LEARN_*` 12개 | 기존 구현 위임 채택. 촌장 상시 수업은 보류, 실제 Stage·Trust 조건을 제거하지 않음 |

현행 승인 Activity Card는 **수련7 + 배우기12 + 방문13 + 집휴식1 = 33개**다. 옛 후보표의 “43개 중 나머지는 후보” 표기를 현재 승인 대장보다 우선해 이미 채택된 배우기 카드를 다시 후보로 돌리지 않는다. 반대로 옛 43개 후보 전체를 현재 33개 구현 근거로 승인하지도 않는다.

정확한 Mode 목록: `TRAIN_SELF`, `WORK`, `LEARN`, `VISIT`, `REST_HOME`, `REST_FRIEND`, `EXPLORE`, `REQUEST_WORK`.

해금 증거는 `BOOK_KNOWLEDGE_PRIMER`, `BOOK_OBSERVATION_METHOD`, `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`다. 첫 촌장 필수 대화·Core 완료·단순 방문 영수증으로 일반 대화 태그를 생성하지 않는다. CTX3의 `IDRO-CTX3` 등은 원문 라벨·표시 인사 key이며 별도의 영구 DialogueScene ID로 자동 등록하지 않았다.

## 5. 최신 목표와 Tombstone / Candidate

- v6에 새 exact ID가 확인된 C02 B T/F와 C E/I의 Set·Choice·Operation 10개는 `CurrentTargetReview`다. 기존 A J/P·D J/P의 10개는 기존 승인 보존이며, 현재 Style 노드 연결이 완료됐다는 뜻이 아니다.
- 과거 C02 B E/I·C J/P의 10개, 과거 B/D Job Operation 두 개, `N_C02_RECONVERGE_90`, `JOB_INVENTOR`, `PAYOFF_C20_INVENTOR_A`의 총 15개는 Tombstone이다.
- `NPC_MARBU`는 구현 전에 폐기된 문서 후보다. 공식 `NPC_COACHMAN`으로 새 Alias를 만드는 근거가 아니다.
- `PAYOFF_C20_ALCHEMIST_A`, `PAYOFF_SET_C20_SLOT_1`은 v6 REVIEW의 exact 목표다. `PAYOFF_SET_C20_SLOT_2`는 기존 dry-run에 기록된 미확인 축약 확장으로만 보존하며 채택하지 않았다.
- C08 새 Dialogue Block ID는 v6가 실제 naming pattern 확인 뒤 확정하도록 남긴 항목이다. 만들지 않았다.
- Reveal / Story 12개는 v6 §7이 명시적으로 미승인 후보라고 표시한 범위다. `Candidate`를 현행 참조 가능 값으로 바꾸지 않는다.

## 6. Semantic collision과 현재 참조 검사

C01 A/B 책임과 축, C02 B/D 책임과 Job Operation의 옛 의미는 보존한다. 새로운 원고의 UI 표시 순서를 Stable Branch 슬롯으로 해석하지 않는다. `approvedReplacementMapping=null`인 14개 항목은 기존 승인 여부와 별개로 의미 이동이 미확정이다.

특히 C02의 현재 Asset와 Builder/Audit는 과거 `JOB_INVENTOR`, `OP_C02_B_ADD_JOB`, `OP_C02_D_ADD_JOB`, `N_C02_RECONVERGE_90`를 사용한다. W1의 현행 참조 검사에서 이를 오류로 보고해야 한다. Candidate Registry 준비가 통과했다고 해서 Current Catalog가 통과했다고 보고하지 않는다. C02를 검사에서 빼거나 과거 ID를 Active로 바꿔 오류 0을 만들지 않는다.

원본 단수 `Data/CoreEvent` 이력·Tools 근거·Editor 생성기·Runtime 참조·현행 plural CoreEvents Asset는 검사 종류를 분리한다. 과거 기록에 Tombstone 문자열이 남아 있다는 사실과 현행 graph가 그 값을 참조한다는 사실을 같게 처리하지 않는다.

## 7. 기술 Enum과 중복 검사

`enumDomains`에 CoreMode / CoreNodeType / StatDepthStage / ResultOperationType / SceneCueType / AttentionPolicy / EndingResultMode를 별도로 보존했다. 이들은 기술 타입별 유한 값이며 전역 게임 Stable ID 목록에 혼합하지 않는다.

- `FINALE_PAYOFF`는 CoreMode와 CoreNodeType 양쪽에 정본이 선언한다.
- `AMBIENT` / `FOCUS`는 SceneCueType와 AttentionPolicy 양쪽에 정본이 선언한다.
- `NONE`은 통계 깊이의 정식 값이면서 여러 필드의 센티널일 수 있다. 그 문자열을 단일 영구 콘텐츠 ID로 추정하지 않는다.

따라서 기술 enum은 `kind + id`로 검사해야 한다. 동일 게임 namespace의 중복 정의, 다른 종류를 같은 Prefix로 저장한 오류와는 구별한다.

## 8. 결과와 제한

- 근거 대장 항목 1251개, unique ID 1251개. 상태별 수: ApprovedExisting 1197, Historical 1, ObservedUnverified 13, Tombstone 15, CurrentTargetReview 13, Candidate 12.
- 요구 도메인 coverage: Job10 / Stat9 / StyleAxis4 / StyleSide8 / Event20.
- 승인 NPC 대장 960개와 업무 도입 12개, 현행 Activity Card 33개, Mode8·해금3의 coverage 누락 0. 병합 kind 충돌 0.
- 원본 파일은 SHA-256과 선언 상태·정확한 범위를 `sources`에 남겼다. 해시 일치는 승인 검증이지 Unity Compile / Play / 새 Data PASS가 아니다.
- Production C#·Asset·Save·Notion은 이 에이전트가 변경하지 않았다. Unity 실행·저장 이관·새 원고 Route 검사는 수행하지 않았다.

다음은 부모 작업에서 이 근거를 읽는 Editor 전용 후보 Registry와 읽기 전용 정의·참조 검증기를 완성하고, 예상 오류 fixture와 실제 Current Catalog의 오류를 분리해 보고하는 것이다. Registry 준비 PASS와 본편 참조 ERROR가 동시에 존재할 수 있으며, 그 상태를 숨기지 않는다.
