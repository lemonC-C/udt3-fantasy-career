# 활동 카드 ID 후보 v02 — 3개 시뮬레이터·9스탯 대조

**최신 LIFE-04-01 방문 기본 흐름:** Owner 승인 방문13카드를 추가해 총21카드. 비용 기력10/피로+2/XP0/금액0, 기존 완료 이력·저장 재개 사용. 실제 대화 완료 태그·책 구매·관계 증가/승급은 후속이며 이번 방문 결과만으로 공감 수련을 해금하지 않는다. Save8 유지. [상세](LIFE-04-01-VISIT-HANDOFF.md). 아래8카드/35후보 상태는 이전 이력이다.


**최신 LIFE-03-02:** 개인수련7종 + 집휴식1개 연결. 체력·기민·재주·창의는 초기 선택 가능, 지식·관찰·공감은 승인 책/일반 대화 증거로 해금한다. v09 잠금 이유·수련 결과49문장 연결. 실제 구매·일반 대화 완료 흐름은 후속이다. Save8 유지. [승인·구현·검증](LIFE-03-02-TRAINING-HANDOFF.md). 아래4카드/39후보 및 UI18 이전 상태는 이력이다.


**2026-09-20 LIFE-03-01 후속 승인:** 재주 개인수련 ACT_TRAIN_SELF_CRAFT_BASIC1개를 Owner가 채택·실행 연결 승인했다. 현재 승인 카드는4개, 나머지39개는 후보다. [승인·연결 기록](LIFE-03-01-CRAFT-HANDOFF.md). 아래3카드/40후보 및 재주 승인 대기 문구는 이전 검토 이력이다.

**전체 후보풀의 검토 기록. 후속 승인으로 최소 3개 카드의 계획 화면 연결만 OWNER APPROVED가 되었다.**
승인된 카드는 `ACT_TRAIN_SELF_STAMINA_BASIC`, `ACT_TRAIN_SELF_AGILITY_BASIC`, `ACT_REST_HOME`이다.
8 Mode ID와 ACT_도 이번 최소 연결 범위에서 승인되었다. 나머지 40개 카드는 계속 후보이며,
실행·정산·대사·새 의뢰 조건 승인은 포함하지 않는다. `Tools/PLAN-01-APPROVED-HANDOFF.md`를 현재 승인 기록으로 사용한다.
아래 각 표의 후보 표현은 최초 전체 검토 때의 상태이며, CSV는 위 3행의 현재 승인 상태를 별도 표시한다.

Owner 요청은 첨부 세 파일과 스탯을 확인해 카드 ID 후보를 만드는 것이다.
이전 3개 표본에서 전체 활동 구조를 검토할 수 있도록 43개 후보로 확장했다.
43개 전부를 다음 기능에 구현하거나 모든 내용이 LOCK됐다는 뜻이 아니다.
후보 한국어 제목은 활동을 구별하기 위한 검토명이며, 대사·결과 문장은 작성하지 않았다.

## 1. 확인 결과와 정본 우선순위

- 성장 v03과 Gold/Gate v06의 기본 Primary XP는 현행 8종 기준과 일치한다.
- 두 파일은 전체 XP에 집중률을 곱해 대표 능력 1개를 계산한다. 9스탯별 Card→XP 연결표는 없다.
- 달력 v03에는 스탯·활동 Card가 없다. 과거 Core 제목·구 배치 점수·엔딩 예약 문제도 있으므로 콘텐츠 정본으로 사용하지 않는다.
- 카드 후보의 의미는 CURRENT 03-6/03-8, 명시된 Task 방향은 03-3 초안, Stat/NPC 문자열은 11-3-2 Registry로 대조했다.
- 첨부 파일 이름의 locked 또는 문서 전체 제목의 LOCKED만 보고 내부 후보·과거 표까지 승인값으로 올리지 않았다.
- 상세 계산과 불일치는 `Tools/ACTIVITY-SIMULATORS-REVIEW.md`에 별도로 기록했다.

## 2. 9스탯: 공식 ID와 후보 성장 경로

| 능력 | 기존 LOCKED Stable ID | 개인수련 | 이 후보풀의 추가 성장 경로 |
| --- | --- | --- | --- |
| 체력(힘) | `STAT_STAMINA` | 있음 | 교관 기초 체력훈련 |
| 지식(지혜) | `STAT_KNOWLEDGE` | 책 필요 | 서기관 기록 읽기·문서 작업 |
| 기민(민첩) | `STAT_AGILITY` | 있음 | 교관 대응 훈련·경비 순찰 |
| 재주 | `STAT_CRAFT` | 있음 | 대장장이·재봉사 작업, 제작 수업 |
| 관찰(탐구) | `STAT_OBSERVATION` | 책 필요 | 약초·물자 상태 구분, 기록 대조, 탐방 |
| 공감(수완) | `STAT_EMPATHY` | 온보딩 이후 실제 상호작용 필요 | 손님 맞이·응대 수업 |
| 통솔 | `STAT_LEADERSHIP` | **없음** | 실제 공동작업 인원 배치 의뢰 — 발생 계약 미확정 |
| 창의(표현) | `STAT_CREATIVITY` | 있음 | 공연 준비·리듬과 표현 수업 |
| 직감(판단) | `STAT_INTUITION` | **없음** | 시장 일과 거래 판단 수업 — Primary 연결 후보 |

Stat ID 9개는 Unity `PlayerState.InitializeCanonicalStats`와 일치한다.
각 Stat은 현재 디버그 초기화에서 value=10, xp=0이다. `StatStateEntry`에 XP 저장 필드는 있으나,
활동 XP 지급·단계 상승·상한 처리는 아직 Runtime에 구현되지 않았다.

위 경로는 **카드 배분 제안**이다. 특히 Work/Learn/Explore/Request의 Primary Stat은 새 승인 대상이다.
개인수련 7종의 분야는 정본에 명시되어 있지만 실제 activityId와 데이터 연결은 아직 후보이다.

### 보상 스탯과 판정 입력을 구별한다

- 사냥 결과에 체력·현재 피로가 영향을 준다는 규칙은, 사냥 XP를 체력에 준다는 뜻이 아니다.
  이번 후보는 사냥 Primary를 관찰로 제안하고, 체력/피로는 결과 필터 입력으로 분리했다. 최종 XP 대상은 확인이 필요하다.
- 직감이 Gold 효율에 쓰인다는 규칙도, 해당 일거리의 XP가 자동으로 직감에 들어간다는 뜻이 아니다.
  시장 일의 직감 Primary는 생활 판단을 실제로 수행하는 콘텐츠와 함께 확인해야 한다.
- 손님 맞이 준비의 공감·공연 준비의 창의 역시 실제 Task가 해당 능력을 사용하는지 콘텐츠 단계에서 확인한다.
- 친구휴식의 Primary XP5는 LOCK이지만 받을 Stat은 충분히 LOCK되어 있지 않다.
  친구를 골랐다는 이유만으로 공감·통솔 등에 자동 배분하지 않고 이번 표에서는 **미정**으로 남겼다.
- 통솔은 개인수련에서 제외되어 있으므로, 조건부 의뢰를 아직 실제로 만들지 않은 상태에서
  통솔의 성장 빈도·도달 가능성이 검증되었다고 할 수 없다. 촌장을 상시 능력치 수업 NPC로 바꾸지 않았다.

## 3. 모든 후보에 적용하는 경계

1. `ACT_` Prefix와 아래 43개 Card ID는 모두 신규 후보다. 영어 접미사는 의미 식별용이며 UI에는 한국어 제목을 사용한다.
2. Mode 문자열 `TRAIN_SELF/WORK/LEARN/VISIT/REST_HOME/REST_FRIEND/EXPLORE/REQUEST_WORK`도
   11-3에서는 아직 후보다. 상위 8분류가 확정된 것과 문자열 등록을 구별한다.
3. 표의 XP는 Mode별 **Primary XP 총량**이다. 활동 한 번에 9능력 모두에게 지급하거나,
   과거 +2/+1 또는 집중률 18/28/42/75%를 실제 지급 규칙으로 사용하지 않는다.
4. Secondary Stat/XP는 이번 자료에 확정값이 없어 비워 두었다. 미정은 정본상 영구 0이라는 뜻이 아니다.
5. Card별 Gold·기력·피로·Familiarity·장소·Book·Trigger·결과 ID가 비어 있으면 실제 실행 가능한 데이터가 아니다.
   특히 평균 품삯 12.25G를 8개 Work 모두의 개별 품삯으로 복사하지 않는다.
6. 기본 배우기 60G·친구휴식 5G·탐방 준비 0/6/12/18G는 정본 전역 기준이다.
   HTML의 연차별 평균 탐방비 1/2/4/6/8G·수동 할인율은 카드 비용으로 이식하지 않는다.
7. 새 회차 첫 촌장 방문 규칙을 유지한다. 후보 목록에 있다고 처음부터 모든 카드가 활성인 것은 아니다.
   첫 필수 대화의 슬롯/시간 처리와 일반 촌장 방문의 관계는 별도 계약이 필요하다.
8. 같은 Activity 반복 자체는 허용하며 기본 XP 감산을 만들지 않는다. 방문은 같은 NPC 반달 3회차부터
   Familiarity/Story 후보 효과가 0인 별도 규칙을 따른다.
9. 책 구매는 방문 중 대화 메뉴, 축제·생일·Core·Return은 사건 계층이다.
   전투도 별도 아홉 번째 활동으로 추가하지 않는다. 이런 항목의 Card ID를 억지로 만들지 않았다.
10. 활동 자체에 JobEvidence·Style 관측·Trust 증거를 자동 지급하지 않는다.
    Trust/Memory가 필요한 실제 결과는 원인과 콘텐츠 계약을 별도로 갖춰야 한다.

## 4. 전체 후보 연결표 — 43개

| Mode | 후보 수 | 성장 대상 상태 |
| --- | ---: | --- |
| 개인수련 | 7 | 정본에 7개 분야 명시, 실제 Card 연결 후보 |
| 일하기 | 8 | 정본 상시 대상 8명, Primary 연결은 제안 |
| 배우기 | 8 | 현재 수업 방향에서 선정한 초기 후보, 전체 수업 수 확정 아님 |
| 방문 | 13 | 마을 NPC 13명, XP0 |
| 혼자 쉬기 | 1 | XP0 |
| 친구와 쉬기 | 1 | XP5, 대상 Stat 미정 |
| 탐방 | 3 | 명시된 역할 3갈래, Primary 우선순위는 제안 |
| 의뢰·공동작업 | 2 | 정본의 Task/예시 기반, Trigger 미확정으로 실행 연결 보류 |

### 개인수련 7개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_TRAIN_SELF_STAMINA_BASIC` | 맨몸 기초 단련 | — | 체력 / 8 | 온보딩 이후 일반 활동 개방. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_KNOWLEDGE_BASIC` | 읽고 요약하기 | — | 지식 / 8 | 관련 책 소유; 온보딩 이후. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_AGILITY_BASIC` | 발놀림·균형 연습 | — | 기민 / 8 | 온보딩 이후 일반 활동 개방. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_CRAFT_BASIC` | 매듭·손기술 연습 | — | 재주 / 8 | 온보딩 이후 일반 활동 개방. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_OBSERVATION_BASIC` | 관찰기록법 따라하기 | — | 관찰 / 8 | 관련 책 소유; 온보딩 이후. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_EMPATHY_BASIC` | 지난 대화 되짚어보기 | — | 공감 / 8 | 온보딩 이후 실제 일반 상호작용 1회; 첫 촌장 필수 대화 제외. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |
| `ACT_TRAIN_SELF_CREATIVITY_BASIC` | 이야기·리듬·도안 만들기 | — | 창의 / 8 | 온보딩 이후 일반 활동 개방. 정본의 수련 분야와 일치; 카드 연결 자체는 승인 전 |

### 일하기 8개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_WORK_HERBALIST_DRY_HERBS` | 약초 말리기 | `NPC_HERBALIST` | 관찰 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_BLACKSMITH_SHARPEN_TOOLS` | 도구날 갈기 | `NPC_BLACKSMITH` | 재주 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_TAILOR_MENDING_ASSIST` | 기본 수선 보조 | `NPC_TAILOR` | 재주 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_STOREKEEPER_SORT_SHIPMENTS` | 배송물자 분류 | `NPC_STOREKEEPER` | 관찰 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_MERCHANT_STALL_PREP` | 가판 정리 | `NPC_MERCHANT` | 직감 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_INNKEEPER_GUEST_PREP` | 손님 맞이 준비 | `NPC_INNKEEPER` | 공감 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_MUSICIAN_STAGE_PREP` | 공연 자리·소품 준비 | `NPC_MUSICIAN` | 창의 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |
| `ACT_WORK_SCRIBE_COPY_RECORDS` | 문서 베껴쓰기 | `NPC_SCRIBE` | 지식 / 10 | 해당 NPC 실제 방문 1회; 반복 감쇠 없음. Primary 연결 제안 |

### 배우기 8개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_LEARN_INSTRUCTOR_STAMINA_BASIC` | 기초 체력훈련 배우기 | `NPC_INSTRUCTOR` | 체력 / 20 | 기본 수업 관계 Stage 예외; 온보딩 이후. Primary 연결 제안 |
| `ACT_LEARN_INSTRUCTOR_AGILITY_BASIC` | 발놀림·장애물 대응 배우기 | `NPC_INSTRUCTOR` | 기민 / 20 | 기본 수업 관계 Stage 예외; 온보딩 이후. Primary 연결 제안 |
| `ACT_LEARN_SCRIBE_READ_RECORDS` | 기록 읽는 법 배우기 | `NPC_SCRIBE` | 지식 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |
| `ACT_LEARN_SCRIBE_COMPARE_SOURCES` | 기록·출처 대조 배우기 | `NPC_SCRIBE` | 관찰 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |
| `ACT_LEARN_BLACKSMITH_MAKE_IRON_RING` | 철제 고리 만드는 법 배우기 | `NPC_BLACKSMITH` | 재주 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |
| `ACT_LEARN_INNKEEPER_GUEST_CARE` | 손님 응대 배우기 | `NPC_INNKEEPER` | 공감 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |
| `ACT_LEARN_MUSICIAN_RHYTHM_EXPRESSION` | 리듬·표현 배우기 | `NPC_MUSICIAN` | 창의 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |
| `ACT_LEARN_MERCHANT_TRADE_JUDGMENT` | 거래·수요 판단 배우기 | `NPC_MERCHANT` | 직감 / 20 | 해당 NPC Stage2 이상; 방문 1회 별도 조건 추가 안 함. Primary 연결 제안 |

### 방문 13개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_VISIT_CHIEF` | 이드로 찾아가기 | `NPC_CHIEF` | 없음 / 0 | 첫 계획의 촌장 방문 대상; 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_GUARD` | 브나야 찾아가기 | `NPC_GUARD` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_SCRIBE` | 바룩 찾아가기 | `NPC_SCRIBE` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_STOREKEEPER` | 요안나 찾아가기 | `NPC_STOREKEEPER` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_MERCHANT` | 루디아 찾아가기 | `NPC_MERCHANT` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_HERBALIST` | 뵈뵈 찾아가기 | `NPC_HERBALIST` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_INNKEEPER` | 마르다 찾아가기 | `NPC_INNKEEPER` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_BLACKSMITH` | 후람 찾아가기 | `NPC_BLACKSMITH` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_TAILOR` | 다비다 찾아가기 | `NPC_TAILOR` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_INSTRUCTOR` | 디도 찾아가기 | `NPC_INSTRUCTOR` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_HUNTER` | 에단 찾아가기 | `NPC_HUNTER` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_MUSICIAN` | 로다 찾아가기 | `NPC_MUSICIAN` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |
| `ACT_VISIT_COACHMAN` | 가이오 찾아가기 | `NPC_COACHMAN` | 없음 / 0 | 첫 촌장 대화 이후 일반 방문. XP0; 성장 스탯 없음 |

### 혼자 쉬기 1개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_REST_HOME` | 집에서 쉬기 | — | 없음 / 0 | 온보딩 이후 일반 활동 개방. XP0; 성장 스탯 없음 |

### 친구와 쉬기 1개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_REST_FRIEND` | 친구와 쉬기 | — | 미정 / 5 | 카드 하나; RunSeed로 우리야/드보라/디모데 배정; 친구 선택 없음. XP5 확정; 대상 Stat 미확정 |

### 탐방 3개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_EXPLORE_COACHMAN_NEARBY_ROADS` | 가이오와 주변 탐방 | `NPC_COACHMAN` | 관찰 / 15 | 가이오 방문 1회; 준비비 0G도 접근 가능. 관찰/기민 방향 명시; 관찰 Primary는 제안 |
| `ACT_EXPLORE_GUARD_VILLAGE_PATROL` | 브나야와 마을 순찰 | `NPC_GUARD` | 기민 / 15 | 브나야 방문 1회; 준비비 0G도 접근 가능. 기민/관찰 방향 명시; 기민 Primary는 제안 |
| `ACT_EXPLORE_HUNTER_HUNT` | 에단과 사냥 | `NPC_HUNTER` | 관찰 / 15 | 에단 방문 1회; 준비비 0G도 접근 가능. 관찰 XP는 신규 제안; 체력은 결과 판정 입력 |

### 의뢰·공동작업 2개

| 신규 Card ID 후보 | 표시명 후보 | 기존 NPC 참조 | Primary Stat / XP | 조건·미확정 경계 |
| --- | --- | --- | --- | --- |
| `ACT_REQUEST_CHIEF_ASSIGN_CREW` | 공동작업 인원 배치 돕기 | `NPC_CHIEF` | 통솔 / 13 | 실제 공동작업·요청이 발생했을 때만 후보; 상시 아님. 통솔 성장 경로 제안; 발생 빈도/확정 카드 없음 |
| `ACT_REQUEST_BLACKSMITH_WAREHOUSE_FASTENER_REPAIR` | 창고 고정쇠 수리 돕기 | `NPC_BLACKSMITH` | 재주 / 13 | 실제 손상과 수리 부탁 발생 시에만 후보; C01/C02에 임의 연결 안 함. 정본의 의뢰 예시에서 가져온 카드/Primary 후보 |

## 5. 남아 있는 Canon Handoff Gap

| 필요한 결정 | 이미 확인된 범위 | 아직 비어 있는 것 |
| --- | --- | --- |
| ID 등록 | Stat/NPC는 기존 Registry 사용 | 8 Mode·ACT_·43개 Card는 후보 |
| 카드 성장 | Mode Primary XP, 개인수련 7분야 | Work/Learn/Explore/Request Primary 승인, 친구휴식 Stat, Secondary 계약 |
| 통솔 성장 경로 | 개인수련 제외, 실제 공동 책임/조율에 사용 | 의뢰 Trigger·반복 가능성·연간 XP 획득 기회 |
| 개별 일거리 | 상시 8명 기준 보존 | 개별 품삯, 03-8의 제외 NPC Work 예시와 불일치 |
| 책 수련 | 지식·관찰 책 해금 | Book Stable ID·구매 결과 연결 |
| 첫 방문 | 첫 계획에서 촌장 대화만 활성 | 소모 슬롯·시간 경계·일반 방문 전환 |
| 자원·결과 | 기본 수업비 등 전역 숫자 | 개별 기력·피로·Familiarity·실제 보상/결과 ID |
| Seed Calendar | 같은 Save 재현, 반달 Window, 현행 가중치 | 엔딩 예약 우선 처리, 최신 사건 데이터, 저장 연결 |

이전 최소 3개 후보 `ACT_TRAIN_SELF_STAMINA_BASIC`, `ACT_TRAIN_SELF_AGILITY_BASIC`,
`ACT_REST_HOME`은 이번 후보풀에도 같은 의미로 유지했다. 이번 요청을 이들의 승인으로 간주하지 않는다.
43개를 한꺼번에 구현할 필요는 없으며, 실제 구현에 사용하는 행만 의미·ID·성장 연결을 승인하고 진행한다.
후보 문서 작성으로 SaveVersion이나 Registry Version을 올리지 않는다.

## 6. 출처와 산출물

- [03 능력치 CURRENT Override](https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462)
- [03-6 활동 8분류·7수련·8명 일하기](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f)
- [03-7 P0 BALANCE LOCK](https://app.notion.com/p/3d65072731a7815db452e26b753858d7)
- [03-8 NPC·Mode 연결](https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d)
- [03-3 실제 Task 초안·상태 대화 QA](https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0)
- [11-3-2 Stat·Actor Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)
- [11-3 ActivityCard 필드 후보](https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543)
- 세 원본 HTML은 `Tools/ACTIVITY-SIMULATORS-REVIEW.md`에 경로·검사 결과를 기록했다.
- 함께 제공한 `ACTIVITY-CARD-CANDIDATES-v02.csv`는 행별 조건·미확정 항목을 담은 **검토표**다.
  런타임 import 파일이나 승인된 콘텐츠 manifest가 아니다.
