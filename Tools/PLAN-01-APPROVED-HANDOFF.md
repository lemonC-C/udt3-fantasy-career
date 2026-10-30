# PLAN-01 Owner 승인 기록 · 구현 연결

**2026-09-20 LIFE-03-01 후속 승인:** 재주 개인수련 ACT_TRAIN_SELF_CRAFT_BASIC1개를 Owner가 채택·실행 연결 승인했다. 현재 승인 카드는4개, 나머지39개는 후보다. [승인·연결 기록](LIFE-03-01-CRAFT-HANDOFF.md). 아래3카드/40후보 및 재주 승인 대기 문구는 이전 검토 이력이다.

후속 기록: GROWTH-01에서 CURRENT XP8/8/0을 **성장 미리보기** 입력으로 추가했다.
아래 PLAN-01 원래 승인 범위는 보존한다. 현재 후속 구현·Canon Gap은 `GROWTH-01-HANDOFF.md`를 참조한다.

2026-09-19 구현 반영. Owner는 최소 연결안을 안내받은 뒤 **“좋아. 테스트 전까지 작업해줘.”**라고 진행을 승인했다.
같은 승인에 대해 재확인을 요구하지 않고 아래 범위의 Unity Play 제작·검증을 진행한다.

## 승인 범위

- 상위 Mode 8개: `TRAIN_SELF`, `WORK`, `LEARN`, `VISIT`, `REST_HOME`, `REST_FRIEND`, `EXPLORE`, `REQUEST_WORK`.
- Activity Card Prefix: `ACT_`.
- 카드 3개의 ID·표시명·상위 연결과 기존 Stat 참조:

| 승인 Card ID | 표시명 | Mode | 기존 Stat 참조 |
| --- | --- | --- | --- |
| `ACT_TRAIN_SELF_STAMINA_BASIC` | 맨몸 기초 단련 | `TRAIN_SELF` | `STAT_STAMINA` / 체력 |
| `ACT_TRAIN_SELF_AGILITY_BASIC` | 발놀림·균형 연습 | `TRAIN_SELF` | `STAT_AGILITY` / 기민 |
| `ACT_REST_HOME` | 집에서 쉬기 | `REST_HOME` | 없음 |

이는 8종 분류 표시·최소3카드의 4칸 선택/교체/삭제/확정/재편집을 연결하는 승인이다.
추가 40개 Card 후보, 새 대사·의뢰 Trigger·XP 지급·비용·피로·해금 예외·Save 변경을 승인한 것으로 확대하지 않는다.
최소3카드의 Stat 참조는 활동의 의미를 나타내며 이번 화면에서 XP를 지급하지 않는다.

## 정본 기록 위치

이 기록은 **현재 대화의 Owner 승인**을 저장한 Repository Handoff다.
Notion Registry는 이번 작업에서 편집하지 않는다. 기존 Notion version을 임의로 바꾸거나 동기화됐다고 주장하지 않는다.
Notion의 후보 표기와 현재 Repository의 승인된 최소 연결 범위가 다르면 이 승인 기록과 대화 내용을 함께 확인한다.
Runtime은 숫자 순번 대신 실제 문자열 ID로 카드 선택을 보관하며, 이 테스트의 상태는 디스크에 저장하지 않는다.
SaveVersion은 3을 유지한다.

## 구현 형태

- `ActivityPlanCatalog`: 계획 화면에 필요한 Mode/Card/표시명/Stat 참조만 담는 ScriptableObject.
- `HalfMonthPlan`: 외부 catalog와 슬롯 수로 선택·확정을 처리하는 기존 공통 코드.
- `HalfMonthPlanPlayTest`: 독립 씬의 UI. 모든 활동 이름과 ID를 catalog에서 읽는다.
- `HalfMonthPlanPlayTestMenu`: 이전 Play 시작 씬을 보존·복원한다.

ActivityPlanCatalog는 실행용 ActivityCardData 전체 스키마를 LOCK하는 것이 아니다.
정산·원인 기반 결과·기력·피로·NPC 관계·생활 Save 통합은 각각 후속 단계다.

## 경계

- 새 회차의 첫 촌장 방문 Gate를 삭제하거나 완료 Flag를 가짜로 만들지 않는다.
- 이번 화면은 독립 계획 조작 테스트다. RunState·Core 진행·사용자 Save를 읽거나 쓰지 않는다.
- 상위 Mode가 비어 있는 이유는 이번 테스트의 미연결 상태다. 가짜 관계/책/방문 부족 문구로 표시하지 않는다.
- 반복 배치를 허용한다. 빈칸을 자동 휴식으로 채우지 않는다.
- 확정 화면은 선택 요약이며 활동 실행·날짜 진행을 의미하지 않는다.
- Play 재진입 시 빈 계획으로 초기화한다.

검증 결과와 Owner 실행 절차는 `PLAN-01-RESULTS.md`, `PLAN-01-PLAYTEST.md`에 기록한다.
