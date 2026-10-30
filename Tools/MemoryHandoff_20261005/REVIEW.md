## 검수 결론 — 2026-10-05
이번 범위는 Owner가 승인한 다음 단계의 첫 작업인 최신 정본·코드 대조다. 실제 카드 지급이나 편성 정책을 임의로 구현하지 않았다. Assets/Packages/ProjectSettings/Save는 변경하지 않았다.
공통 기억 획득 규칙은 LOCKED지만 개별 비Core 카드의 획득 조건·Route·Imprint 연결표는 이번 검색/본문 확인에서 찾지 못했다. 따라서 본편 자동 획득은 Canon Handoff Gap이다. “카드 규칙 전부 미정”도 아니고 “기존 생활 대화 승인 = 카드 지급 승인”도 아니다.

## 중요한 최신 정본 변경
<mention-page url="https://app.notion.com/p/3ef5072731a781ff8a74e1ae6f9073c2"/>는 10직업과 C01~C18 책임72개를 OWNER APPROVED/LOCKED로 명시한다. 연금술사·전령을 독립 복구했다. 전투13-9 상단의 8직업 override와 이전 T01 계약의 8직업 설명은 이 최신 범위에서는 과거 기록이다.
책임72개가 잠겼다는 것이 Method/Style/Stat/Save migration 전체 완료를 뜻하지 않는다. 해당 정본은 Start/Span/Check/Done/Method Trigger → Style72 → Stat → JobId/Save/Ending Migration 순서를 명시한다. 사용자 지시대로 Core 자동 연결은 계속 보류한다. 기억 축을 직업이나 MBTI에서 직접 변환하지 않는다.

## 읽은 주요 정본
- <mention-page url="https://app.notion.com/p/3e65072731a781a0a2bbf79fabae3f35"/>: 본문9~14의 P0-1/Lifecycle, Candidate Library, Capture, P0-1B Resolver, P0-2 Imprint, C01 Reference. 앞부분 ‘미결정’ 목록보다 뒤의 명시적 OWNER LOCK을 우선한다.
- <mention-page url="https://app.notion.com/p/3e65072731a78160a9a5db11e2429642"/>: 전투8장·7턴·종료5결과.
- <mention-page url="https://app.notion.com/p/3ef5072731a7819f9dbfd66b8214f73a"/>: 독립 T01과 본편의 경계.
- <mention-page url="https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910"/>: 영구 문자열 ID Registry. 기존 Memory Tag와 카드 식별값을 혼용하지 않는다.
- <mention-page url="https://app.notion.com/p/3ef5072731a7814f8c10de942cb76f30"/>: 이전 조사와 대조.
- <mention-page url="https://app.notion.com/p/3ef5072731a781a39e8ffff6c22c6983"/>: Calendar integration은 REVIEW이며 카드 지급 데이터가 아니다.
검색어: Memory, 기억 카드, 편성, Capture, MEM_CORE_C01, Imprint, Memory Capture Route. Notion 연결의 ai_search는 plan_required이므로 일반 검색을 사용했다. 검색 결과 부재를 워크스페이스 전체의 절대 부재로 단정하지 않는다.

## 이미 LOCK된 규칙
1. Memory Tag와 Memory Card는 별개다. 완료 횟수·관계 임계·능력 임계만으로 카드를 지급하지 않는다.
2. 실제 기존 장면이 기억으로 남을 조건을 충족했을 때 Capture한다. 완결된 해당 Beat의 카드 획득에는 별도 드롭 RNG를 두지 않는다.
3. 동일 Base Card는 회차당1회. 한 Activity/Event 종료에서 신규 Base Card는 원칙적으로 최대1장.
4. 복수 후보는 Signature > Qualified > Ambient를 우선하며, 일회성 Signature를 보호한다. 동률의 구체 Weight/최근 Family/RunSeed 알고리즘은 추가 인계가 필요하다.
5. 카드 Definition과 Run별 Imprint를 분리한다. 실행/통찰/연결 합계5는 실제 획득 Route에 미리 작성된 값이며 Runtime이 자유 계산하지 않는다.
6. 최초5점 Imprint는 해당 Run에서 보존한다. 반복·관계 상승·직업으로 숫자를 재분배하지 않는다.
7. Y3 첫 일반 조우 이전 목표 약10장, 기술 안전선8장. 부족하다고 가짜 기본 카드를 지급하지 않는다.
8. 회차 목표18~24장은 제작 목표이며 보유 하드 제한이 아니다. 메타 도감은 발견, Run 기억첩은 이번 삶의 Imprint를 저장한다.
9. 본편 일반전은 Y3 이후·Y3~Y5 총6~10회 기준. 전투8장·7턴이며 카드 사용은 해당 전투 내 재사용 금지다.

## 현재 코드와 연결 지점
- State/RunState.cs: SaveVersion14, 생활/대화/Core/관계/Memory 등을 보존하나 전투 카드 보유·편성·진행 중 대결 저장 필드 없음.
- State/MemoryState.cs: globalTags, EventMemoryRecord, NPC/Friend tags, callbackConsumedIds. 이는 카드 보유함이 아니다.
- Core/CombatEncounterDefinition.cs: 이미 결정된 카드8장·행동7개·적 축·초기자원을 받는 독립 계약. 카드 key/title/description/values가 한 계산 입력에 묶여 있다. 이 형태를 본편 카드 Definition/Imprint 저장으로 그대로 승격하지 않는다.
- Runtime/MemoryCombatSession.cs: 계산과 사용 카드 추적만 한다. 실제 카드 획득·영구 삭제·생활 보상·Save를 처리하지 않는다.
- Debug/MemoryCombatPrototype.cs 및 Resources/CombatTests/PrototypeV05.json: testOnly인 예시8장. c1~c8은 본편 Stable ID가 아니다.
- Debug/MemoryCombatPlayTest.cs: 독립 표시, 플레이어 표시 이름 주입 가능. 본편 상태 자동 로딩 없음.
- Runtime/RoutineDialogueSession.cs의 TryComplete 및 Runtime/PlanXpSettlement.cs의 TryApplySlot: 실제 완료 증거/정산이 생기는 관련 경계. 완료했다는 이유만으로 Capture를 넣지 말고, 승인된 장면 조건을 검사하는 별도 층에서 연결해야 한다.

## Canon Handoff Gap — 본편 연결 전 필요한 값
| 항목 | 확정된 범위 | 아직 필요한 인계 |
| --- | --- | --- |
| 첫 비Core 카드 | NPC Memory는 관계+실제 공동 장면 | 승인 카드 ID/제목/설명, 기존 장면 ID, 선택·완료 증거, 관계 조건 |
| Capture Route | 디자이너가 Route별 합계5 작성 | Route 식별값, 정확 eligibility, 실행/통찰/연결 값과 근거 |
| 후보 충돌 | 한 장면1장, Strength 우선순위 | 동률 정책, 최근 Family 범위, Weight/seed 사용 규칙 |
| 저장 | Stable String ID 권위, 최초 Imprint 보존 | 획득 증거/발생 식별자/알림 재개/저장 실패 복구와 migration 계약 |
| 편성 | 전투에8장 | 자동/수동 여부, 선택 시점, 변경 가능 시점,8장 미만 처리 |
| 본편 조우 | Y3+, 기존 활동 안 조우 | 첫 조우의 정확 조건, 날짜/빈도/소모/재개 위치, 영구 ID |
| 종료 복귀 | 결과5종 | 결과별 보상·기절/후퇴 영향·정산 exactly once·생활 복귀/중단복구 |
| Deepening | 최초5점 보존 | 구체 효과, 신규 Capture와 동시 발생 정책 |

MEM_CORE_C01은 전투13-9 §14에 명시되어 있으며 ‘ID가 전혀 없다’고 보고하지 않는다. C01의7경로 Imprint도 명시돼 있다. 다만 중앙 Registry와 Runtime에 카드로 연결되지 않았고 Core 재작성/Method 인계가 진행 중이므로 현재 경로에 자동 지급을 붙이지 않는다. NPC Memory Tag를 이 카드 ID나 다른 카드 ID로 임의 전환하지 않는다.

## 가장 작은 다음 구현 단위
**권장: 본편과 분리한 기억 보유·중복 방지 공통부 기술 검증.**
- 승인된 일반 규칙만 사용: Definition/획득 Imprint 분리, 카드 ID당1회, 최초값 불변, 잘못된 합계/음수 거절.
- 임시 검증용 key는 Save/Registry에 등록하지 않는다. 실제 NPC/선택에 보상을 붙이지 않는다.
- 하나의 장면 완료 요청 재시도, 같은 카드 다른 Route 재요청, 손상 데이터 거절을 검사한다.
- 이 단계는 아직 실제 획득/Save migration/8장 편성/알림 연출의 구현 완료가 아니다.
- 그다음 승인 비Core 카드1장의 연결표가 갖춰지면 ‘실제 완료 → 지급1회 → 저장 → 재실행 → 중복 지급 없음’을 연결한다.
- 본편 저장 필드가 실제 추가될 때 SaveVersion과 migration을 함께 변경한다. 이번 조사에서는 Save14 유지.

## Owner가 확정할 최소 콘텐츠 묶음
첫 카드1장에 대해 기존 공동 장면, 해당 완료/선택 증거, 카드 제목·설명·Stable ID, Capture Route별 조건과3축 Imprint만 있으면 첫 실제 획득 연결을 검수할 수 있다. 대사 전문을 새로 만들거나 NPC13명을 전부 카드화할 필요는 없다. 현재 승인 대화 원고가 존재하는 것과 카드 Capture 연결이 승인된 것은 구별한다.

## 이번 검증과 산출물
소스/정본 읽기와 검색 대조만 수행했다. Unity 기능을 변경하지 않았으므로 신규 Play PASS를 주장하지 않는다. 기존 전투 UI 최신 검증은 CombatBadge_20261005/play-01의44화면 PASS다. 본 보고는 기획 LOCK을 새로 만드는 문서가 아니라 구현 인계의 확정/미정과 작업 순서를 기록한 것이다.

