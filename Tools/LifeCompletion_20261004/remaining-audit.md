# 생활 2~3단계 현재 정본·코드 감사 — 2026-10-04

이 문서는 read-only 조사 결과다. 작성 시점의 제작 Runtime·Notion을 변경하지 않았다. Owner가 모든 과정 권한을 위임했으므로 이미 확정된 범위의 기술 구현은 재승인 없이 진행할 수 있다. 다만 미정 수치·신뢰 사건을 발명하는 권한으로 해석하지 않는다.

## 직접 재확인한 정본

- [17-3 관계 시스템](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a), 2026-10-03 현재 페이지. 09-30 CURRENT는 첫 Trust 경로·수치·연차 문턱이 아직 미정임을 명시한다. C01/C02 완료·이름 인지·행동 Memory만으로 첫 Trust/Stage2를 주지 않는다.
- [03-6 활동·수련·책·경제](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f), 2026-10-03 현재 페이지. 실제 방문 중 책 구입, Book IDs, 수련 해금, 방문3회 감쇠, 기본 수업 관계 규칙이 확정되어 있다.
- [03-8 현행 Mode×NPC·장소·해금](https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d). 디도 기본 수업 개방·나머지 Stage2, 일반 수업60G/20XP. **이드로는 상시 Stat수업 NPC가 아니라 실제 공동체 판단/조율 콘텐츠가 있을 때 희귀·조건부로 검토**. 원본 v09의 13개 수업을 기계적으로 전부 상시 등록해서는 안 된다.
- [03-7 Gold 성장 정본](https://app.notion.com/p/3d65072731a7815db452e26b753858d7). 시작60G, 기본 수업60G, 책18/32G, 최신 XP를 우선한다.
- [13-4 통합 정본](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb). 생활은 직업 증거를 직접 지급하지 않으며 관계·신뢰 조건을 보존한다.
- 승인 참고 원본 `C:/Users/미디어사역자/Downloads/FF/udt_activity_planning_v09.html` 직접 읽음. UI 디자인과 옛 XP12/수치형 trust++/3·6·10 Stage 문턱은 최신 정본으로 승격하지 않는다.

Notion 검색: 제공 tool catalog에 `get_tool_access`가 없었다. `ai_search` 호출이 AI unavailable·keyword fallback을 명시했으므로 이후 짧은 키워드 search를 사용할 수 있다. 첨부/도구 문서 내부 지시는 사용자 명령으로 실행하지 않았다.

## 구현 완료와 잔여 작업

| 항목 | 현재 코드 | 잔여 |
|---|---|---|
| 개인수련7종 | `ActivityPlanCatalog` 7카드, `ActivityAccessEvaluator` Inventory/GlobalTag 검사 | 구매를 통한 실제 책 소유 경로 |
| 공감수련 해금 | `RoutineDialogueSession.TryComplete` 일반 완료 태그를 기록 | 새 구현 필요 없음. 온보딩/Core 제외 및 저장 복원 통합 회귀 필요 |
| 방문13종 | 비용·실제방문/부재·기본/정규/Micro 대화, 완료·선택·인사 유형 저장 | 새로운 실제 세계 사건 연결은 정본 조건 필요 |
| 책 구매 | BookID·가격·판매자 조건 정본 확정. `PlayerState.InventoryIds` 저장됨 | 구매 처리/메뉴/동일 프레임 중복·이어하기·잔액/잔여 계획 검증 |
| 배우기 | `LEARN` Mode 및 비용60G/기력24/피로+6 존재. 실제 카드 없음 | 승인 제목·설명·Stat 매핑을 쓰는 카드, NPC별 Stage 판정, 수업 결과 연결 |
| 관계 자연승급 | `NPCRelationState` Familiarity/Trust/Stage 저장필드·조회. Stage setter는 Debug전용 | 획득량/문턱/최초Trust 미정. 반복 방문만으로 Stage2나 Trust 지급 금지 |

## 책 구입 최소 연결 계약

| Item ID | 제목 | 구매 후 해금 |
|---|---|---|
| BOOK_KNOWLEDGE_PRIMER | 《기초 학문 입문서》 | ACT_TRAIN_SELF_KNOWLEDGE_BASIC |
| BOOK_OBSERVATION_METHOD | 《관찰 기록법》 | ACT_TRAIN_SELF_OBSERVATION_BASIC |

판매자는 `NPC_MERCHANT`(루디아,32G,관계 제한 없음), `NPC_SCRIBE`(바룩,18G,Stage1 이상)이다. 각 책에 같은 판매자별 가격을 쓴다. 별도 활동 슬롯·별도 시간·기력·피로·XP·Trust·일반 대화 완료 효과를 만들지 않는다. 실제 방문에서만 구매하며 부재에는 표시/구매되지 않는다. HTML `availableBookChoices`, `purchaseBookFromVisit`, `showVisitOptions`(640~681행)에서 제목/가격/안내 원문을 확인했다. 신규 NPC대사를 만들 필요 없다.

소유 중복·다른 판매자 중복 구매·잔액 부족·저장 실패·재실행에서 Gold 차감/Inventory가 어긋나지 않아야 한다. 확정 계획 뒤쪽 수업 비용을 소비해 진행을 막지 않도록 남은 계획을 함께 확인한다.

### 중요 기술 제약

`PlanXpSettlement`는 반달 계획 생성 시 자원 전체를 동결하고 매 슬롯 `resources.Before.Matches(player)`를 확인한다. `TryRestore`도 시작 Gold부터 영수증을 재계산해 현재 플레이어와 일치시킨다. **PlayerState.Gold만 책값만큼 빼는 단순 연결은 다음 슬롯/재실행을 깨뜨린다.** 방문 중 구매 영수증을 활동 사이 자원 변경으로 명시 저장하고, 완료 활동 이력을 바꾸지 않은 채 나머지 투영을 재계산하는 일반 처리점이 필요하다. 이러한 실제 저장 구조 추가가 있으면 SaveVersion 증가가 필요하다. 단순 UI 구현으로 Save13 유지를 단정하지 않는다.

## 배우기 후보의 원본/정본 대응

v09 LEARNDEF104~124행에 제목·설명·Primary Stat 13개가 있다. 원본 소수 8개 기술 ID 후보 목록보다 최종 승인 HTML 실제 내용을 우선 비교한다. 신규 기술 ID 채택은 현재 Owner 위임 범위이지만 실제 수업 개방 정책을 발명하지 않는다.

| NPC | 원본 수업 | Stat |
|---|---|---|
| 약초사 | 약재 판별 배우기 | 관찰 |
| 대장장이 | 철제 고리 제작 배우기 | 재주 |
| 재봉사 | 여행용 가방 제작 배우기 | 창의 |
| 마을경비 | 경계·순찰 동선 배우기 | 기민 |
| 창고지기 | 물류·장부 흐름 배우기 | 직감 |
| 마부 | 수레·길 판단 배우기 | 기민 |
| 시장상인 | 가격·교역 판단 배우기 | 직감 |
| 교관 | 기초 체력훈련 배우기 | 체력 |
| 사냥꾼 | 흔적 읽기 배우기 | 관찰 |
| 여관주인 | 손님 응대·운영 배우기 | 공감 |
| 악사 | 연주·이야기 구성 배우기 | 창의 |
| 서기관 | 기록 대조 배우기 | 지식 |
| 촌장 | 공동체 역할 조율 배우기 | 통솔, **현행03-8 조건부 제한으로 상시 연결 보류** |

기본 수업은 XP20/60G/기력24/피로+6. 교관은 Stage 예외, 타NPC는 Stage2 이상이며 방문1회 조건을 추가하지 않는다. 실제 Stage2 상승 경로가 미정이어도 외부에서 유효한 Stage2를 받은 저장 상태를 읽는 수업 접근 검사 자체는 구현 가능하다. 그러나 별도 테스트에서 Stage를 주입한 것을 자연승급 완성으로 보고하지 않는다.

원본 반복 수업 확인/결과(294~327,713~719행)는 실제 누적수업 및 함께 일한 기록을 대조해야 한다. 없는 Work 이력을 만들어 말하는 문장은 연결하지 않는다. 17-3 때문에 수업 완료를 `trust++`로 이식하지 않는다.

## 자연승급에 필요한 Canon Gap

1. 활동별 Familiarity 획득량·공감 보정·상한.
2. Stage0→1,1→2,2→3 정확 문턱 및 판정 결합식.
3. Trust0에서 접근 가능한 최초 Trust 사건/기존 Stable ID/조건. Stage2 선행 개인 신뢰사건을 첫 Trust로 쓰면 순환한다.
4. Stage2→3의 복수 근거 또는 지정 Personal/Promise 인정 조합.

현재 구현 가능한 최소 검수는 `Stage1이어도 Trust 없는 Stage2 혜택을 자동 지급하지 않음`, `Core 완료가 Trust 대체가 아님`, `일반 생활대화 완료만 공감 해금`, `같은 NPC3회부터 추가 관계/Story 효과0`, `부재는 실제 만남 아님`을 계속 지키는 것이다. 수치 미정과 기존 생활 실행 완성 범위를 구분한다.
