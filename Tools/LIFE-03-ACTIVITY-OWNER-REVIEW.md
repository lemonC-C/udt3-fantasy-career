# LIFE-03 활동 확장 Owner 검토 — 승인 전 후보와 구현 경계

**최신 LIFE-03-02:** 개인수련7종 + 집휴식1개 연결. 체력·기민·재주·창의는 초기 선택 가능, 지식·관찰·공감은 승인 책/일반 대화 증거로 해금한다. v09 잠금 이유·수련 결과49문장 연결. 실제 구매·일반 대화 완료 흐름은 후속이다. Save8 유지. [승인·구현·검증](LIFE-03-02-TRAINING-HANDOFF.md). 아래4카드/39후보 및 UI18 이전 상태는 이력이다.


**2026-09-20 LIFE-03-01 후속 승인:** 재주 개인수련 ACT_TRAIN_SELF_CRAFT_BASIC1개를 Owner가 채택·실행 연결 승인했다. 현재 승인 카드는4개, 나머지39개는 후보다. [승인·연결 기록](LIFE-03-01-CRAFT-HANDOFF.md). 아래3카드/40후보 및 재주 승인 대기 문구는 이전 검토 이력이다.

2026-09-20. 이번 문서는 `남은 작업 1~4를 적용한 뒤 플레이 테스트` 요청을 수행하기 위한 콘텐츠 승인 자료다.
**이 문서 작성은 승인이나 LOCK 변경이 아니다.** 코드·Catalog·기존 후보 CSV·Notion은 수정하지 않았다.
새로운 Card/Book/Trigger/Memory ID를 만들지 않고 기존 43개 후보와 CURRENT Notion 본문·후속 합의를 대조했다.

## 0. Notion 재감사 반영 — 이미 결정된 기획은 다시 묻지 않는다

Owner의 `노션 기획문서에서 대부분 승인한 것들을 꼼꼼히 확인` 요청에 따라 2026-09-20 재감사했다.
페이지 제목의 CANDIDATE나 오래된 미확정 문장만으로 전체 문서를 미승인으로 처리하지 않았다.
본문의 CURRENT override, 명시적 후속 LOCK, 실제 승인 범위를 각각 확인했다.

- **이미 결정된 것:** 8 Mode와 계층 UI, 7개 개인수련 분야, 8개 상시 일하기 NPC,
  해당 NPC 실제 방문 후 Work/Explore 개방, 교관 기본 수업 예외, 다른 수업 Stage2,
  책 구매 경로·가격, 공감 수련의 실제 일반 상호작용 조건, 방문 3회차 감쇠,
  친구휴식 단일 카드·RunSeed 배정, 실제 원인에 따른 의뢰 생성, Mode별 XP 및 공통 성장식.
  이것들은 재설계하거나 다시 승인받을 항목이 아니다.
- **기존 검토의 표현 정정:** Work/Learn의 능력 연결을 전부 새 제안이라고 묶지 않는다.
  03-6 §3은 `도구날 갈기 → 재주`, `철제 고리 만드는 법 배우기 → 재주`를 직접 제시한다.
  개인수련 7분야의 능력 연결도 정본에 있다. 교관의 체력/기민, 바룩의 지식/관찰 등은
  03-8 §4에 교사 방향으로 명시되어 있다. 해당 방향을 다시 선택해 달라고 요청하지 않는다.
- **아직 별개인 구현 식별자:** 기존 CSV의 추가 40개 `ACT_` 문자열을 실제 영구 Card ID로 채택했다는
  후속 Notion 승인 기록은 이번 검색·본문 확인 범위에서 찾지 못했다.
  이는 활동 기획 40개가 모두 미결정이라는 뜻이 아니다. 기존 세 카드의 대화 기반 승인은 그대로 유효하다.
- **수치가 계속 비어 있는 부분:** 17-3의 2026-09-16 U5-01 Handoff와 최신 13-7은
  Familiarity 증가·정확한 Stage 임계값을 후속 계산으로 남겨 둔다.
  이는 모든 테스트 수치에 Owner 사전 승인이 필요하다는 문구가 아니다.
  13-7 U8/U9 범위의 명시적인 프로토타입 설정·밸런스 검증으로 진행할 수 있다.
  `NAME_KNOWN=Stage>=1` 의미를 바꾸거나 Trust 없이 Stage2/3으로 승급시키지는 않는다.

43개 후보 ID를 각각 따옴표를 붙여 전체 연결 Workspace에서 검색했고, 최종 43/43 정상 응답은 모두 0건이었다.
초기 429 응답은 재시도해 해소했다. `ACT_`, `TRAIN_SELF`, `카드 ID`, `활동 카드`, `BookId`, `BOOK_`, `ITEM_`,
`Familiarity`, `FamiliarityGain`과 최신 허브/후속 합의도 대조했다.
검색 0건만으로 절대 부재를 단정하지 않으며, 아래 명시적 정본·Repository 승인 기록과 함께 판단한다.

## 1. 지금 확정된 범위

- 8개 Mode ID와 `ACT_` Prefix는 PLAN-01 Owner 승인 기록을 유지한다.
- 승인 Card는 맨몸 기초 단련 / 발놀림·균형 연습 / 집에서 쉬기 3개다. 현재 Runtime XP는 각각 8 / 8 / 0이다.
- 원본 후보풀에는 43개가 있으며, 나머지 40개는 **영구 Card ID 채택 승인 근거가 현재 확인되지 않은 후보**다.
- 현재 8개 메뉴가 표시된다는 것과 8개 종류의 활동을 실제 실행할 수 있다는 것은 별개다.
- 현재 계획 Catalog는 ID·표시명·Mode·Primary Stat·XP만 갖는다. 방문 이력·관계·책·Trigger·비용을 정의하는 실행 계약이 아니다.
- 각 활동의 Primary XP는 **개인수련 8 / 일하기 10 / 배우기 20 / 방문 0 / 혼자 쉬기 0 / 친구와 쉬기 5 / 탐방 15 / 의뢰 13**이다.
- Stat/NPC/Friend Stable ID는 기존 Registry를 사용한다. Card → Stat 연결은 정본의 직접 명시와 실제 후보 배분을 구분한다.
- Routine Activity 자체에 JobEvidence·Style·Trust를 자동 지급하지 않는다.

기존 검토 원본: [43개 후보 설명](ACTIVITY-CARD-CANDIDATES-v02.md), [43개 행별 CSV](ACTIVITY-CARD-CANDIDATES-v02.csv),
[3개 승인 기록](PLAN-01-APPROVED-HANDOFF.md), [활동 정본 재확인](ACTIVITY-CANON-RECHECK.md).
CSV의 `OWNER_APPROVED_PLAN_METADATA` 표기는 최초 계획 연결 승인이다. 이후 XP 구현 승인까지 취소하거나 새 승인을 요구한다는 뜻이 아니다.

## 2. 가장 작은 확장 후보

2026-09-20 실행 전 확인 질문은 전체40개 일괄 승인에서 아래 **개인수련2개 ID 채택**으로 좁혔다.
현재 답변 대기이며 코드·Catalog에 등록하지 않았다. 두 ID 승인만으로 나머지38개 후보나 Book/Trigger/Memory ID까지 승인된 것으로 보지 않는다.

다음 두 개는 정본의 개인수련 7분야에 포함되며 책·NPC Stage·의뢰 발생 조건을 새로 요구하지 않는다.
**온보딩 이후라는 공통 경계는 유지한다.** 현재 독립 테스트를 완성된 신규 회차 온보딩으로 간주하지 않는다.

| 승인 전 Card ID | 표시명 후보 | 기존 Stat ID | Primary XP | 승인하면 추가되는 것 |
| --- | --- | --- | ---: | --- |
| `ACT_TRAIN_SELF_CRAFT_BASIC` | 매듭·손기술 연습 | `STAT_CRAFT` | 8 | 개인수련에서 재주 성장, 예정 C01의 재주 Basic 자연 성장 확인 |
| `ACT_TRAIN_SELF_CREATIVITY_BASIC` | 이야기·리듬·도안 만들기 | `STAT_CREATIVITY` | 8 | 개인수련에서 창의 성장 |

재주·창의라는 수련 분야와 XP8은 정본이다. 매듭·손기술, 이야기·리듬·도안이라는 활동 내용도 03-6에 있다.
**위 Card Stable ID를 실제 저장에 쓰는 연결은 승인 근거 미확인**이다. 기존 활동 내용 자체를 다시 설계하지 않는다.
개별 기력·피로 처리와 상한100 초과 XP 정책은 자원·성장 계약과 함께 확인한다.
이 두 개만 추가해도 나머지 6개 활동 종류가 완성되는 것은 아니다.

예정 C01 전 활동은24회다. 현행 성장식에서 재주10→16은54XP로 개인수련7회, 10→28은216XP로27회가 필요하다.
따라서 재주 카드 하나만 추가하면 첫 예정 C01에서 Deep28까지 자연 도달한다고 약속하지 않는다.
Deep은 기존 자동 회귀로 검증하며, 자연 도달 경로는 후속 배움 등 승인 활동 조합과 함께 검증한다. 이를 위해 Gate·XP·C01 날짜를 바꾸지 않는다.

관계 Stage 없이 접근 가능한 추가 수업 후보도 두 개 있다.

| 승인 전 Card ID | 표시명 후보 | Primary 연결 후보 | XP / 기본 비용 | 남은 계약 |
| --- | --- | --- | --- | --- |
| `ACT_LEARN_INSTRUCTOR_STAMINA_BASIC` | 기초 체력훈련 배우기 | `STAT_STAMINA` | 20 / 60G | Card 연결·기력·피로·Familiarity·실행 결과 |
| `ACT_LEARN_INSTRUCTOR_AGILITY_BASIC` | 발놀림·장애물 대응 배우기 | `STAT_AGILITY` | 20 / 60G | Card 연결·기력·피로·Familiarity·실행 결과 |

교관 기본 수업은 Stage2 예외이며, 방문 1회 조건도 추가하지 않는다. 온보딩 완료와 실제 비용 지불은 별개다.

## 3. 전체 8종을 실제로 열기 위해 필요한 계약

| 종류 | 이미 정본인 규칙 | 아직 승인·데이터가 필요한 부분 |
| --- | --- | --- |
| 개인수련 | 체력·지식·기민·재주·관찰·공감·창의 7분야. 통솔·직감 제외. 반복 감쇠 없음 | 미승인 5 Card. 지식·관찰의 Book ID/획득 연결. 공감의 실제 상호작용 이력 |
| 일하기 | 상시 8 NPC. 해당 NPC 실제 방문 1회 후. 반복 제한·감쇠 없음. XP10 | 8 Card와 Primary 연결. NPC별 기본 품삯, 자원·Familiarity·실제 결과 |
| 배우기 | 기본60G / XP20. 교관 기본 수업 Stage 예외. 나머지 Stage2 이상 | 8 Card와 Primary 연결. 테스트 Stage 승급 설정·실제 Trust 근거, 자원·Familiarity |
| 방문 | 13 NPC. 같은 NPC 반달 1·2회까지만 Familiarity/Story 효과. 3회부터 시간·기력은 사용 | 13 Card. 실제 방문/상호작용 완료 경계. Familiarity 수치. 첫 촌장 온보딩의 슬롯·시간 처리 |
| 혼자 쉬기 | 집 휴식 / Gold0 / XP0 / 관계 효과 없음 / 큰 피로 회복 | 정확한 회복·기력 처리 숫자는 후보. 승인된 Card ID는 유지 |
| 친구와 쉬기 | 단일 Card / RunSeed로 세 친구 중 배정 / 5G / XP5 / 숫자 관계 없음 | Card 승인, XP5 대상 Stat 또는 Variant별 배분, 친구 배정 세부 규칙, 실제 기억 Tag/결과 |
| 탐방 | 해당 NPC 실제 방문1회. 0/6/12/18G 준비 선택. 0G도 접근 가능 | 3 Card와 Primary 연결. 실제 경로·장소/결과, 자원·Familiarity. 사냥의 상태별 결과 |
| 의뢰·공동작업 | 실제 Trigger가 있을 때만 생성. XP13. 일상 Optional 계층 | 2 Card와 Primary 연결, 원인·발생조건·기한·반복성, 실제 결과·Trust/Memory 근거 |

### Gate를 생략하면 안 되는 이유

- 새 회차는 `방문 ! → 촌장과 첫 대화`만 열린다. 정확한 슬롯 소비/시간 경계와 완료 콘텐츠가 아직 충분히 계약되지 않았다.
  대사 보류를 이유로 완료 Flag를 가짜로 만들지 않는다.
- 지식·관찰 수련에 필요한 책은 실제 서기관/시장상인 방문 대화의 구매 메뉴로 얻는다.
  책 가격 18G/32G와 구매 경로는 정본이나 Book Stable ID·구매 결과 연결은 이번 후보표에 없다.
- 공감 수련은 온보딩 이후 **실제 일반 생활 상호작용**을 한 번 겪어야 열린다. 첫 촌장 필수 대화는 제외한다.
  빈 방문 화면을 열었다는 사실만으로 실제 대화 완료를 기록하지 않는다.
- Stage2는 Familiarity만으로 오르지 않고 최소 한 개 Trust 근거가 필요하다.
  17-3의 마지막 Unity Handoff도 Familiarity 숫자 임계값은 미LOCK이라고 명시한다.
  후속 RelationResolver의 테스트 수치는 데이터 설정과 시뮬레이션으로 검증한다.
  이름 장면의 `NAME_KNOWN=Stage>=1` 계약을 유지하고 반복 방문만으로 Stage2를 만들지 않는다.
- 친구를 배정한 사실과 특정 공동 기억을 경험한 사실은 다르다. 배정만으로 임의 Memory Tag를 쓰지 않는다.
- 의뢰 2개를 상시 카드로 열거나 C01/C02 완료에 임의로 붙이지 않는다. 통솔 수련이 없다는 이유로 촌장 의뢰를 무한 생성하지 않는다.

## 4. 43개 후보 연결표 — 현재 승인 상태 그대로

아래는 기존 CSV의 ID·표시명·NPC·Primary 후보를 그대로 옮긴 검토표다.
**승인 전 행은 실행 허가가 아니다.** XP 총량은 Mode 정본이며 Secondary XP는 새로 정하지 않았다.
개인수련의 Stat 분야는 정본이다. 대장장이 도구날 갈기/철제 고리 수업의 재주 연결은 03-6 §3에 직접 나온다.
교관 체력·기민/서기관 지식·관찰 등의 교사 방향은 03-8 §4에 명시되어 있으나,
개별 과업마다 단일 Primary를 배분한 실제 Card 계약과 동일시하지 않는다.
나머지 Work/Learn/Explore/Request의 Primary 후보는 아래 CSV 연결이 정확히 승인되었다는 별도 근거가 필요하다.
친구휴식은 XP5만 확정이고 받을 Stat은 미정이다.

### 개인수련 — `TRAIN_SELF`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 기존 승인 | `ACT_TRAIN_SELF_STAMINA_BASIC` | 맨몸 기초 단련 | — | `STAT_STAMINA` / 8 |
| 승인 전 후보 | `ACT_TRAIN_SELF_KNOWLEDGE_BASIC` | 읽고 요약하기 | — | `STAT_KNOWLEDGE` / 8 |
| 기존 승인 | `ACT_TRAIN_SELF_AGILITY_BASIC` | 발놀림·균형 연습 | — | `STAT_AGILITY` / 8 |
| 승인 전 후보 | `ACT_TRAIN_SELF_CRAFT_BASIC` | 매듭·손기술 연습 | — | `STAT_CRAFT` / 8 |
| 승인 전 후보 | `ACT_TRAIN_SELF_OBSERVATION_BASIC` | 관찰기록법 따라하기 | — | `STAT_OBSERVATION` / 8 |
| 승인 전 후보 | `ACT_TRAIN_SELF_EMPATHY_BASIC` | 지난 대화 되짚어보기 | — | `STAT_EMPATHY` / 8 |
| 승인 전 후보 | `ACT_TRAIN_SELF_CREATIVITY_BASIC` | 이야기·리듬·도안 만들기 | — | `STAT_CREATIVITY` / 8 |

### 일하기 — `WORK`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_WORK_HERBALIST_DRY_HERBS` | 약초 말리기 | `NPC_HERBALIST` | `STAT_OBSERVATION` / 10 |
| 승인 전 후보 | `ACT_WORK_BLACKSMITH_SHARPEN_TOOLS` | 도구날 갈기 | `NPC_BLACKSMITH` | `STAT_CRAFT` / 10 |
| 승인 전 후보 | `ACT_WORK_TAILOR_MENDING_ASSIST` | 기본 수선 보조 | `NPC_TAILOR` | `STAT_CRAFT` / 10 |
| 승인 전 후보 | `ACT_WORK_STOREKEEPER_SORT_SHIPMENTS` | 배송물자 분류 | `NPC_STOREKEEPER` | `STAT_OBSERVATION` / 10 |
| 승인 전 후보 | `ACT_WORK_MERCHANT_STALL_PREP` | 가판 정리 | `NPC_MERCHANT` | `STAT_INTUITION` / 10 |
| 승인 전 후보 | `ACT_WORK_INNKEEPER_GUEST_PREP` | 손님 맞이 준비 | `NPC_INNKEEPER` | `STAT_EMPATHY` / 10 |
| 승인 전 후보 | `ACT_WORK_MUSICIAN_STAGE_PREP` | 공연 자리·소품 준비 | `NPC_MUSICIAN` | `STAT_CREATIVITY` / 10 |
| 승인 전 후보 | `ACT_WORK_SCRIBE_COPY_RECORDS` | 문서 베껴쓰기 | `NPC_SCRIBE` | `STAT_KNOWLEDGE` / 10 |

### 배우기 — `LEARN`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_LEARN_INSTRUCTOR_STAMINA_BASIC` | 기초 체력훈련 배우기 | `NPC_INSTRUCTOR` | `STAT_STAMINA` / 20 |
| 승인 전 후보 | `ACT_LEARN_INSTRUCTOR_AGILITY_BASIC` | 발놀림·장애물 대응 배우기 | `NPC_INSTRUCTOR` | `STAT_AGILITY` / 20 |
| 승인 전 후보 | `ACT_LEARN_SCRIBE_READ_RECORDS` | 기록 읽는 법 배우기 | `NPC_SCRIBE` | `STAT_KNOWLEDGE` / 20 |
| 승인 전 후보 | `ACT_LEARN_SCRIBE_COMPARE_SOURCES` | 기록·출처 대조 배우기 | `NPC_SCRIBE` | `STAT_OBSERVATION` / 20 |
| 승인 전 후보 | `ACT_LEARN_BLACKSMITH_MAKE_IRON_RING` | 철제 고리 만드는 법 배우기 | `NPC_BLACKSMITH` | `STAT_CRAFT` / 20 |
| 승인 전 후보 | `ACT_LEARN_INNKEEPER_GUEST_CARE` | 손님 응대 배우기 | `NPC_INNKEEPER` | `STAT_EMPATHY` / 20 |
| 승인 전 후보 | `ACT_LEARN_MUSICIAN_RHYTHM_EXPRESSION` | 리듬·표현 배우기 | `NPC_MUSICIAN` | `STAT_CREATIVITY` / 20 |
| 승인 전 후보 | `ACT_LEARN_MERCHANT_TRADE_JUDGMENT` | 거래·수요 판단 배우기 | `NPC_MERCHANT` | `STAT_INTUITION` / 20 |

### 방문 — `VISIT`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_VISIT_CHIEF` | 이드로 찾아가기 | `NPC_CHIEF` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_GUARD` | 브나야 찾아가기 | `NPC_GUARD` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_SCRIBE` | 바룩 찾아가기 | `NPC_SCRIBE` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_STOREKEEPER` | 요안나 찾아가기 | `NPC_STOREKEEPER` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_MERCHANT` | 루디아 찾아가기 | `NPC_MERCHANT` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_HERBALIST` | 뵈뵈 찾아가기 | `NPC_HERBALIST` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_INNKEEPER` | 마르다 찾아가기 | `NPC_INNKEEPER` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_BLACKSMITH` | 후람 찾아가기 | `NPC_BLACKSMITH` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_TAILOR` | 다비다 찾아가기 | `NPC_TAILOR` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_INSTRUCTOR` | 디도 찾아가기 | `NPC_INSTRUCTOR` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_HUNTER` | 에단 찾아가기 | `NPC_HUNTER` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_MUSICIAN` | 로다 찾아가기 | `NPC_MUSICIAN` | 없음 / 0 |
| 승인 전 후보 | `ACT_VISIT_COACHMAN` | 가이오 찾아가기 | `NPC_COACHMAN` | 없음 / 0 |

### 혼자 쉬기 — `REST_HOME`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 기존 승인 | `ACT_REST_HOME` | 집에서 쉬기 | — | 없음 / 0 |

### 친구와 쉬기 — `REST_FRIEND`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_REST_FRIEND` | 친구와 쉬기 | — | **미정** / 5 |

### 탐방 — `EXPLORE`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_EXPLORE_COACHMAN_NEARBY_ROADS` | 가이오와 주변 탐방 | `NPC_COACHMAN` | `STAT_OBSERVATION` / 15 |
| 승인 전 후보 | `ACT_EXPLORE_GUARD_VILLAGE_PATROL` | 브나야와 마을 순찰 | `NPC_GUARD` | `STAT_AGILITY` / 15 |
| 승인 전 후보 | `ACT_EXPLORE_HUNTER_HUNT` | 에단과 사냥 | `NPC_HUNTER` | `STAT_OBSERVATION` / 15 |

### 의뢰·공동작업 — `REQUEST_WORK`

| 상태 | Card ID | 표시명 | NPC | Primary Stat / XP |
| --- | --- | --- | --- | --- |
| 승인 전 후보 | `ACT_REQUEST_CHIEF_ASSIGN_CREW` | 공동작업 인원 배치 돕기 | `NPC_CHIEF` | `STAT_LEADERSHIP` / 13 |
| 승인 전 후보 | `ACT_REQUEST_BLACKSMITH_WAREHOUSE_FASTENER_REPAIR` | 창고 고정쇠 수리 돕기 | `NPC_BLACKSMITH` | `STAT_CRAFT` / 13 |

## 5. Owner 결정 단위와 권장 순서

이번 전체 작업 요청은 저장·자원 정산·활동 확장·사건 연결의 개발 진행 지시다.
기존 `LOCKED ID가 없으면 임의로 만들지 말고 Canon Handoff Gap으로 보고` 지시는 계속 적용한다.
따라서 다음 결정을 기존의 8분류·XP·Story 재설계와 구별한다.

1. **미등록 Card 식별자 채택:** 위 40행을 영구 Card ID로 연결할 범위를 결정한다.
   표에서 실제로 미확정인 단일 Primary 배분만 함께 정한다.
   기존 승인 3개, Mode 8개, 개인수련 7분야, 명시된 과업·교사 방향과 해금 규칙은 다시 승인받지 않는다.
2. **자원·관계 프로토타입 설정과 검증:** 활동별 기력·피로·Familiarity, Stage 승급 수치,
   개별 품삯 및 필요한 계산 경계를 자원 검토안과 함께 정리한다.
   이미 승인된 수치는 그대로 사용하고, 13-7 U8/U9의 튜닝 대상은 테스트 설정임을 표시해 구현·검증한다.
   `아직 수치 LOCK 전`을 `Owner 명시 승인 전 구현 금지`로 확대하지 않는다.
   평균 품삯12.25G를 모든 Work 카드의 개별 임금으로 복사하지 않는다.
3. **콘텐츠 Gate 계약:** 온보딩 완료 경계, 책 ID/획득 연결, 공감 수련의 실제 상호작용 판정,
   친구휴식 XP 대상·Memory, 실제 의뢰 Trigger/기한/결과를 해당 콘텐츠 단위로 확정한다.
   이 문서는 그 빈칸의 새 ID나 대사를 제안하지 않는다.

**권장 구현 순서:** 저장·자원 공통 처리 → 승인된 재주/창의 수련 → 실제 방문/해금 → 교관 기본 수업·상시 일하기·탐방 →
책/관계 기반 수업 → 친구휴식·실제 의뢰 순서로 좁은 단위를 검증한다.
이는 8종을 축소하는 정본 변경이 아니라 의존성이 적은 순서다.
반달 종료 사건 연결은 완성된 사건 데이터와 날짜 계약을 갖춘 범위에서 병행 준비할 수 있다.

**8종 완료 판정:** 각 Mode 버튼이 보이는 것만으로 PASS하지 않는다.
각 종류의 실제 유효 Card 실행, 조건 미충족 차단/공개 이유, 자원·XP 정확히 한 번 정산,
저장·재진입, 필요한 해금·발생 조건을 통과해야 한다.
대사·분기 보류 범위의 콘텐츠는 보류 상태를 명시하며, 빈 결과를 완성된 만남이나 기억으로 기록하지 않는다.

## 6. 확인한 정본과 충돌 처리

- [03-6 활동 구조·v0.5 해금·마지막 8명 Work 체크포인트](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f)
  — 2026-09-20 직접 fetch. 상단 CURRENT, 하단 명시적 후속 수정 우선.
- [03-8 8 Mode × NPC·장소·해금 CURRENT](https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d)
  — 직접 fetch. Work/Learn Pool은 개념·후보이며 실제 Card ID 목록이 아니다.
- [11-3-2 Stable ID Registry LOCKED](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)
  — 직접 fetch. Stat9/NPC13/Friend3 ID 등록 확인. 최신 C02-03 Addendum까지 추가 Activity Card 등록 없음.
- [17-3 Familiarity·Trust LOCKED / U5-01 Handoff](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a)
  — 직접 fetch. NAME_KNOWN은 Stage1 이상이라는 의미만 LOCK; 숫자 Familiarity 임계·실제 승급 계산은 후속.
- [03-7 P0 BALANCE LOCK](https://app.notion.com/p/3d65072731a7815db452e26b753858d7)
  — 수치 우선 출처. 이번 활동 감사에서는 03-6/03-8 상단 현행 수치 및 기존 시뮬레이터 검토 기록으로 대조했으며,
    정확한 자원 숫자·수식 판정은 별도 자원 감사에서 확인한다.

03-8의 더 넓은 Work Pool은 03-6/03-7의 명시된 상시8명보다 범위를 확대하는 승인으로 해석하지 않았다.
Registry 페이지에 승인 Card3개가 아직 동기화되지 않았더라도 PLAN-01의 대화 기반 Owner 승인은 유효하다.
일반 검색은 유사 단어도 반환하므로 검색 결과 제목만으로 새 Card ID가 LOCK됐다고 결론 내리지 않았다.

### 이번에 확장 확인한 CURRENT·후속 합의

아래 시각은 Notion fetch가 반환한 `page_last_edited_at` UTC다. 편집 시각만으로 승인 우선순위를 정하지 않았다.
본문 후속 합의에 적힌 날짜와 metadata가 다른 페이지는 본문의 명시적 승인 범위를 함께 읽었다.
fetch 결과에 잘림 또는 알려지지 않은 블록 경고는 없었다.

| 직접 확인한 문서 | 확인 절·승인 범위 | 반환 편집 시각(UTC) |
| --- | --- | --- |
| [03 능력치·활동 허브](https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462) | 2026-09-13 CURRENT IMPLEMENTATION OVERRIDE; §6 현행 XP/성장식; §7 반복 감산 없음. 아래 구형 10종/친구 공감+2 표는 Historical이므로 현행 친구휴식 Stat 확정에 사용하지 않음 | 2026-09-13 14:18:49 |
| [03-3 Routine Task·Dialogue Layer](https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0) | v1.2/v1.3 상태·반복·상호작용 규칙. §3의 13×4 Task 표는 본문상 초안이며 52개 Card ID 등록표가 아님 | 2026-09-09 19:52:29 |
| [13-4 통합 LOCKED](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb) | §5 Mode/해금, §6 XP, §7 Gold, §8 기력·피로 역할, §13 관계, §25 Integration Gate A. 기획 확정 범위 유지 | 2026-09-12 18:44:53 |
| [11-3 Runtime Contract](https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543) | 09-13 OWNER APPROVED Core20 후속 계약을 후보 제목보다 우선함. 다만 §5 ActivityCardData는 필드 계약, §7-2 정확 Familiarity는 후속 LOCK. §33 예시 ID는 Card/Book 목록이 아님 | 2026-09-13 15:09:27 |
| [13-7 CURRENT Production](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19) | U8 최소 생활 루프, U5-01의 숫자 임계 미생성, 09-18 C02-03 완료 후속 기록. 활동 Card/Book/Trigger 신규 ID 승인 추가 없음 | 2026-09-18 12:07:43 |
| [13-8 최신 Handoff](https://app.notion.com/p/3df5072731a78135bfa5db367d0d2f6a) | 09-18 C02-03 후속 완료까지 확인. 기존 Canon을 유지하며 구현하는 원칙; 활동 Card 승인으로 범위를 확대하지 않음 | 2026-09-18 12:07:40 |
| [17-2 NPC×능력 커버리지](https://app.notion.com/p/3d65072731a7814cb91dcfa2dcac9a8a) | `현재 확정도`는 수치 검증 통과 기준안·사용자 최종 LOCK 전이라고 명시. 개별 카드 주능력 확정 근거로 사용하지 않음 | 2026-09-09 11:15:45 |
| [17 NPC 허브](https://app.notion.com/p/3d65072731a781939725f5613aca0d99) | 현재 하위 링크를 추적. 실제 17-4는 `13 NPC 성격 대비표·캐릭터 실루엣 v0.1`; Handoff에 적힌 `17-4 NPC 대화 시스템 v1.0 LOCKED`와 제목 불일치 | 2026-09-10 20:50:45 |
| [17-8 Deployment Master](https://app.notion.com/p/3d85072731a781eca4cfd817a2accd63) | 출연·생활 역할의 eligibility 계약. 모든 NPC에 동일 활동을 자동 배정하는 계약이 아님 | 2026-09-11 08:37:12 |
| [바룩 Deep LOCKED](https://app.notion.com/p/3d85072731a781d2b10dfe566f353bce) / [디도 Deep LOCKED](https://app.notion.com/p/3d85072731a7814894a8e6837ffef9f2) | 실제 교습·생활·관계 표현의 역할 근거. Book ID나 Card Primary XP 등록표 없음 | 2026-09-11 05:36:03 / 10:23:38 |
| [18 Reward Deck](https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b) | 보상 가치·실제 사용처 원칙. 구형 E01 보상 후보를 현행 책/의뢰 Trigger ID로 승격하지 않음 | 2026-09-09 10:22:16 |
| [SSOT Root](https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a) / [13 Workflow Hub](https://app.notion.com/p/3d65072731a7812191edc31da302a69a) | CURRENT 설계 종료와 NPC 전원 후속 LOCK을 확인. 캐릭터·세계 승인과 개별 Activity ID 등록 범위는 구분 | 2026-09-14 08:21:26 / 08:21:41 |

### 최종적으로 남는 구체적 공백

- 추가 Card Stable ID 채택 기록, CSV에서 정본 직접 명시를 넘어 배분한 단일 Primary.
- 지식/관찰 책의 실제 Item/Book 식별자와 구매·소유 연결. 18G/32G 가격과 판매자 조건은 재승인 대상 아님.
- Familiarity 활동별 증가량과 Stage 수치의 후속 테스트 설정·검증. 이것은 자동으로 Owner 사전 승인 요청이 되는 공백이 아니다.
  Stage 의미·Trust 필요 조건·방문 감쇠는 재승인 대상 아님.
- 실제 요청별 발생 Trigger/기간/반복/완료 기록, 친구휴식 XP 대상과 실제 Memory 식별자.
- Handoff가 지칭한 NPC 대화 문서의 정확한 연결. 현재 확인한 17-3/03-3/17 허브의 상태 기반 대화 규칙은 그대로 유효하다.

공백이 남은 것을 전체 생활 설계 미승인으로 요약하지 않는다.
정본에 있는 규칙과 허용된 프로토타입 수치부터 구현·검증한다.
새 영구 ID나 명시적으로 보호된 Canon은 실제 연결표를 준비한 뒤 해당 빈칸만 Owner에게 제시한다.
