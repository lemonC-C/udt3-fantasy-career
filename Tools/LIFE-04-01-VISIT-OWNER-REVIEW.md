# LIFE-04-01 — 방문 기본 흐름 / Owner ID 채택 검토

**최신 LIFE-04-01 방문 기본 흐름:** Owner 승인 방문13카드를 추가해 총21카드. 비용 기력10/피로+2/XP0/금액0, 기존 완료 이력·저장 재개 사용. 실제 대화 완료 태그·책 구매·관계 증가/승급은 후속이며 이번 방문 결과만으로 공감 수련을 해금하지 않는다. Save8 유지. [상세](LIFE-04-01-VISIT-HANDOFF.md). 아래8카드/35후보 상태는 이전 이력이다.


2026-09-20. 다음 단계 진행 요청에 따라 CURRENT Notion, 승인 v09, 현재 Runtime/Save를 대조했다. **방문 기획은 승인된 상태이며 아래 13개 영구 Card ID의 채택만 확인이 필요하다.** 이번 검토에서 게임 코드·Catalog·Notion 정본은 수정하지 않았다.

## 승인 전 후보 연결표

아래는 기존 ACTIVITY-CARD-CANDIDATES-v02.csv의 후보를 그대로 가져왔다. 새 문자열을 발명하지 않았다. NPC ID는 기존 LOCKED Registry 값이다. 표시명의 인명은 매핑 식별용이며 실제 UI는 관계 Stage에 맞춘 역할/이름 표시 원칙을 따른다.

| 대상 표시명 후보 | 영구 Card ID 후보 — 승인 전 | LOCKED NPC ID |
| --- | --- | --- |
| 이드로 찾아가기 | `ACT_VISIT_CHIEF` | `NPC_CHIEF` |
| 브나야 찾아가기 | `ACT_VISIT_GUARD` | `NPC_GUARD` |
| 바룩 찾아가기 | `ACT_VISIT_SCRIBE` | `NPC_SCRIBE` |
| 요안나 찾아가기 | `ACT_VISIT_STOREKEEPER` | `NPC_STOREKEEPER` |
| 루디아 찾아가기 | `ACT_VISIT_MERCHANT` | `NPC_MERCHANT` |
| 뵈뵈 찾아가기 | `ACT_VISIT_HERBALIST` | `NPC_HERBALIST` |
| 마르다 찾아가기 | `ACT_VISIT_INNKEEPER` | `NPC_INNKEEPER` |
| 후람 찾아가기 | `ACT_VISIT_BLACKSMITH` | `NPC_BLACKSMITH` |
| 다비다 찾아가기 | `ACT_VISIT_TAILOR` | `NPC_TAILOR` |
| 디도 찾아가기 | `ACT_VISIT_INSTRUCTOR` | `NPC_INSTRUCTOR` |
| 에단 찾아가기 | `ACT_VISIT_HUNTER` | `NPC_HUNTER` |
| 로다 찾아가기 | `ACT_VISIT_MUSICIAN` | `NPC_MUSICIAN` |
| 가이오 찾아가기 | `ACT_VISIT_COACHMAN` | `NPC_COACHMAN` |

개인수련의 책2개·일반 생활 대화 완료 태그 승인과는 별개다. 후보 13개를 채택하면 방문 활동 목록/계획/실행 이력에서 이 ID를 사용한다. 다른 일하기·배우기·탐방·친구휴식·의뢰 후보의 승인을 포함하지 않는다.

## 확인한 확정 규칙

- 대상13명. 공통 방문 설명은 v09 원문 “일이나 수업 없이 잠깐 들러 근황과 이야기를 나눈다.”다.
- 현재 LifeResources_Prototype의 VISIT: 기력10 / 피로+2 / 금액0. CURRENT 방문 XP0, 성장 능력 연결 없음.
- 같은 NPC·같은 반달의1/2회만 Familiarity 및 Story 후보 효과를 받는다.3회부터 해당 효과0. 다른 NPC와 합산하지 않으며 다음 반달에 초기화한다. 기존 기본 피로+2와 기력10 비용은 유지한다.
- 반복 방문으로 Trust 또는 Stage2/3을 지급하지 않는다. NAME_KNOWN은 Stage1 이상이며 이름 공개를 방문1회로 대체하지 않는다.
- 일하기·탐방은 해당 NPC 실제 방문 이후 개방. 메뉴 열기·계획 등록은 방문 이력이 아니다. 배우기는 별도 기존 Stage 규칙을 유지한다.
- 공감 수련은 실제 일반 생활 대화 완료 이후. 첫 촌장 필수대화·Core 완료는 제외한다. 승인 TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED를 사용한다.
- 책 구매는 별도 활동 카드가 아니라 실제 방문 중 선택이다. 시장상인32G, 서기관 Stage1 이상18G. 이미 가진 책/잔액 부족/중복 클릭/재개 중 재차 차감을 막아야 한다.
- v09에 NPC13명의 기본/반복 방문 문장26개와3회차 제한 문구가 존재한다. 새 대사를 작성하지 않고 승인 원문과 최신 Voice 규칙의 충돌을 확인한 뒤 연결한다.

## 구현 단위와 완료 경계

1. 방문 기본 흐름: 승인된 Card→NPC 데이터를 넣고13개 방문 목록→계획 선택→순차 방문 결과→실제 방문 완료→저장/이어하기를 연결한다.13개 전체 콘텐츠의 높이/줄바꿈을 검증하며 임의로 글씨를 줄이거나 스크롤을 추가하지 않는다.
2. 방문 대화 완료: 실행 시작/대화 진행/완료를 구분하고 완료 전에는 일반 대화 태그를 지급하지 않는다. 세 번째 방문의 관계/Story 효과 제한을 반영한다. 신규 온보딩을 완료한 것처럼 가짜 기록을 넣지 않는다.
3. 구매: 방문 중 두 책의 구매→금액 차감+소유 저장→수련 해금을 하나의 검증된 저장 경계로 연결한다. 순차 작업 원칙상 이번 카드 ID 채택이 구매 완료를 의미하지 않는다.

현재 PlanXpSettlement는 활동 자원/XP 정산 후 receipt를 만들고 UI가 저장한다. NPCRelationState는 Familiarity를 읽을 수 있으나 실제 증가 API와 RelationResolver는 아직 없다. Stage 변경 API는 Debug 전용이다. 따라서 Debug Stage 변경을 실제 방문 승급으로 호출하지 않는다.

반복 횟수와 방문 여부는 기존 완료 활동 이력/현재 반달 영수증으로 계산할 수 있는지 먼저 검증한다. 과거 이력이 불명인 구 저장을 방문 안 함/대화 완료로 추정하지 않는다. 대화 진행/구매 중단 지점 등 실제 RunState 구조를 추가할 때만 SaveVersion8을 올리고 이전 저장 이행 검사를 추가한다.

Familiarity +1은 v09 프로토타입 값이지만 CURRENT17-3은 정확한 증가/Stage 수치 계산을 후속 RelationResolver로 남겼다. 프로토타입 설정과 정본 Stage 의미를 구분해 별도 데이터로 다룬다. 임의 숫자를 최종 LOCK으로 기록하거나 Trust 없이 승급시키지 않는다.

## 검증 계획

- NPC별 완료 방문1/2/3/4회, 다른 NPC 혼합, 반달 변경·저장 재개에서 감쇠/횟수가 동일할 것.
- 선택/취소는 자원·방문·대화 기록을 변경하지 않을 것. 완료/재개/중복 입력은 한 번만 정산할 것.
- 일반 방문 완료와 대화 완료를 구별하고, 첫 촌장/Core가 공감 태그를 만들지 않을 것.
- 책 구매 전후 금액·책 소유와 중단 재개가 일치할 것. 서기관 Stage0 구매 불가·Stage1 허용, 시장상인 관계 제한 없음.
- 기존 개인수련/휴식/달력/순차 결과·C01/C02 회귀를 보존할 것.

## 근거

- Notion03-6: https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f
- Notion03-8: https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d
- Notion17-3: https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a
- Registry11-3-2: https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910
- 승인 v09: C:/Users/미디어사역자/Downloads/FF/udt_activity_planning_v09.html (Mode54, 방문카드124, 방문원문274~292, 계산530~542, 구매638~681).
- Tools/ACTIVITY-CARD-CANDIDATES-v02.csv, Tools/LIFE-03-ACTIVITY-OWNER-REVIEW.md.
- Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs, Runtime/PlanXpSettlement.cs, State/NPCRelationState.cs, State/LifeActivityHistoryState.cs, Data/System/LifeResources_Prototype.asset.

Registry 본문에 ACT_VISIT_ 등록이 없고 현재 CSV13행은 CANDIDATE_NOT_APPROVED다. Notion ACT_VISIT_ 검색의 반환 페이지들과 정확 ACT_VISIT_MERCHANT 검색(0건)을 확인했다. 검색0건만으로 절대 부재를 단정하지 않지만, 현재 읽은 정본/저장소에는 이13개 채택 근거가 없다. 초기 Owner 지시의 “LOCKED Stable ID가 없으면 임의로 만들지 말고 Canon Handoff Gap으로 보고 후 승인 대기”를 적용한다.