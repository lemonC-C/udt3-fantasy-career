# CURRENT W7 착수 — 생활·NPC·세계 반응 연결

2026-10-07. Owner가 C01/C02 대표 플레이와 글꼴 수정 확인 후 다음 단계 진행을 지시했다. 기존 W5/W5.5–W6 대표 플레이 Gate를 종료한다. 완료 W0–W6 = 7/13 = 53.85%. W5.5는 분모에 추가하지 않으며 출시 준비율 또는 남은 시간 비율이 아니다.

## 이번 완료 단위: 원문·연결 계약 감사

현재 코드, 최신 Notion 13-12 및 C03 Result/Memory/Callback Wiring, 원문 읽기 전용 NPC Catalog를 확인했다. Callback 원문 96장면을 출처 쪽·줄번호와 함께 callback-source-inventory.json에 보존했다. 이 수는 원문 장면 수이며 96장면 Runtime 구현 완료가 아니다. source SHA와 로다 두 줄 원문 확인 PASS. 기존 Runtime과 Owner Save는 수정하지 않았다.

## 첫 구현 단위 RHODA-CB4

Notion C03 Wiring: https://app.notion.com/p/3f05072731a781569a29fe549bc10df2

모든 책임 분기에서 C03 실제 완료·로다 참여·사라진 절 미복원인 경우에만 기존 승인 문안을 연결한다. 음유시인 전용 조건을 넣지 않는다. 옛 절을 복원했다거나 지식으로 정답을 찾았다고 회상하지 않는다. 원문 전문:

로다: 그 노래의 빠진 절은 아직 함부로 채우지 않았어.

로다: 남아 있는 부분으로 어떻게 이어갔는지는 따로 남겨뒀고.

출처: UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf p379, rows35/37. 읽기 전용 Catalog 원문으로 대조했다. 문서 제목의 OWNER APPROVED와 본문에 보존된 REVIEW/CANDIDATE 이력을 구분한다. 이번 감사로 모든 후보 조건을 자동 확정하지 않는다.

## 기존 코드와의 접합 경계

RoutineDialogueDefinition의 choiceFree는 repeatable을 요구하고 현재 repeat/explicit 상황에는 선행 생활 장면과 방문 순번1~2 조건이 있다. 따라서 단순히 Callback 원문을 정규 반복 대화에 넣으면 관계 Stage나 최초 방문 선행 조건이 부당하게 추가될 수 있다. RoutineDialogueAutoSelector의 확인 상황은 현재 명시적 테스트 공급이다. 실제 Core 완료 사실 기반 callback 공급과 구분해야 한다. RoutineVisitFacts는 방문 영수증/저장된 대화 사실을 읽고 NPC 참석 null을 실제 만남 증거로 확정하지 않는다. MemoryState에는 기존 callbackConsumedIds가 있지만 이를 새 흐름에서 쓸 때 저장 검증·중단재개 계약을 함께 확인해야 한다.

## 다음 단위의 구현·검증 기준

공통 데이터 기반 Callback 조건/노드 연결을 먼저 구현한다. C03 전용 분기는 공통 Runtime에 넣지 않는다. 실제 완료 Event 기록에서 조건을 읽으며 임의 미스터리 Truth·NPC knowledge를 생성하지 않는다. 기존 방문 첫 대화·반복·부재 우선순위 및 저장 checkpoint와 충돌하지 않도록 연결한다. 신규 ID는 Owner 위임에 따라 기존 Registry 충돌 검사 후 채택한다. 신규 대사·미정 관계 수치를 만드는 권한으로 해석하지 않는다.

검증: C03 미완료면 비노출; 모든 실제 완료 책임 분기에서 동일 승인 원문; 중단/재개·미완성 텍스트 입력 차단; NPC 부재 시 비노출; 같은 기억 재회수로 Trust/Job/Style/XP/Gold 재지급0; 다른NPC·C01/C02·기존 방문 회귀. 저장 구조가 실제 변경되기 전 SaveVersion16을 유지한다. 아직 이 Callback의 Runtime/Play PASS를 보고하지 않는다.

## 이후 순서

로다 Callback 한 기능을 닫고 다른 승인 Core→NPC 연결을 조건별로 확장한다. 실제 공급이 있는 날짜/완료/관계와 미확정 날씨/업무/계절 상황을 분리한다. W7 뒤 실제 카드 획득/보관/편성 W8, 본편 조우·전투·복귀 W9, C19/C20·결과·엔딩 W10, PC/모바일 회차 검수 W11, 아트/사운드/출시 후보 W12로 진행한다. 지금 Owner 추가 플레이는 필요 없다.
