# C02-04 Owner 검토안 — Style 확정·저장 연결과 첫 대사 검토

작성일: 2026-09-18

**최신 Owner 지시: ON HOLD — 시스템 우선 제작.** 분기·대화·대사 작업은 보류한다.
아래 24개 ID와 문구는 승인되지 않았으며, 이 문서의 승인 요청·구현 순서는 보류 상태다.
현재 제작 우선순위는 `Tools/SYSTEM-FIRST-HANDOFF.md`를 따른다.

**상태: CANDIDATE / NOT APPROVED.** 아래 신규 ID·한국어 문구·연출안은 승인 전
후보다. 이 파일을 작성한 것으로 정본에 등록되거나 구현이 승인된 것은 아니다.
Unity 코드·데이터·Save 및 Notion은 이번 검토 작업에서 변경하지 않았다.

이번에 구현 승인을 요청하는 단일 기능은 **Style 선택 → 성향 기록 1회 → 행동
시작점에서 저장·재개**다. 도입·구역 배정 대사는 별도 내용 검토안이며, 이번 기능에
함께 구현하지 않는다. 이미 확정된 책임·Branch·전체 스토리는 유지한다.

## 1. 이미 LOCK된 값과 새 승인 대상

| 분기 | 기존 책임 / Job | 기존 Style 축 / 양쪽 | fitness |
| --- | --- | --- | --- |
| A | 선반 기능 회복 / JOB_ARTISAN | AXIS_SN / STYLE_S, STYLE_N | 3 |
| B | 습기로 인한 물자 손상 방지 / JOB_GUARDIAN | AXIS_JP / STYLE_J, STYLE_P | 3 |
| C | 새 입고를 받을 자리와 흐름 / JOB_TRADER | AXIS_JP / STYLE_J, STYLE_P | 3 |
| D | 눅눅한 뒤쪽의 높임 보관 방식 / JOB_INVENTOR | AXIS_EI / STYLE_E, STYLE_I | 3 |

근거: [C02 Runtime Sample §7–10](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9),
[CURRENT Production Matrix §9](https://app.notion.com/p/3da5072731a781b3a188f49af2fd61c3).
Sample에서 A에만 fitness가 적혀 있지만, Matrix는 모든 채택 축에 3 STRONG PASS를
적용한다. **fitness 3은 기록 가중치 3이 아니다. 관찰 가중치는 기존 규칙대로 1이다.**

C02 정본, Registry, Runtime Contract, Production Matrix, Handoff를 읽고 Notion에서
SET_C02 / CHO_C02 / OP_C02 및 정확한 Style Set 후보 문자열을 검색했다.
확인한 CURRENT 문서에는 아래 Style ID·후속 진입점·최종 문구가 등록되어 있지 않았다.
첨부된 과거 대화 6개에서도 확정 Style Set/Choice ID와 최종 문구를 회수하지 못했다.
검색 결과만으로 전체 workspace의 부재를 단정하지 않으며, 아래는 신규 승인 후보로 다룬다.

## 2. 승인 묶음 A — 최소 Stable ID와 연결안

### Style Choice Set 후보 4개

| 기존 Style Node | 신규 Set 후보 | branchId | axis | 좌 / 우 |
| --- | --- | --- | --- | --- |
| N_C02_A_STYLE | SET_C02_A_STYLE_SN | A | AXIS_SN | S / N |
| N_C02_B_STYLE | SET_C02_B_STYLE_JP | B | AXIS_JP | J / P |
| N_C02_C_STYLE | SET_C02_C_STYLE_JP | C | AXIS_JP | J / P |
| N_C02_D_STYLE | SET_C02_D_STYLE_EI | D | AXIS_EI | E / I |

각 기존 Node의 choiceSetId를 해당 후보 Set에 연결한다. 좌/우 표시는 내부 연결
설명이며, 실제 선택 버튼에는 MBTI 글자·직업명·점수를 표시하지 않는다.

### Choice 후보 8개 + Operation 후보 8개

모든 행은 `type=ADD_STYLE_OBSERVATION`, `sourceEventId=EV_CORE_C02`다.
`sourceChoiceId`는 해당 행의 Choice, `key`는 Axis, `value`는 Style Side다.
Operation은 Style 확정 때 실행하며 다음 Node에 다시 연결하지 않는다.

| 신규 Choice 후보 / sourceChoiceId | 신규 Operation 후보 | key | value | nextNodeId 후보 |
| --- | --- | --- | --- | --- |
| CHO_C02_A_STYLE_S | OP_C02_A_STYLE_S | AXIS_SN | STYLE_S | N_C02_A_STYLE_ACTION |
| CHO_C02_A_STYLE_N | OP_C02_A_STYLE_N | AXIS_SN | STYLE_N | N_C02_A_STYLE_ACTION |
| CHO_C02_B_STYLE_J | OP_C02_B_STYLE_J | AXIS_JP | STYLE_J | N_C02_B_STYLE_ACTION |
| CHO_C02_B_STYLE_P | OP_C02_B_STYLE_P | AXIS_JP | STYLE_P | N_C02_B_STYLE_ACTION |
| CHO_C02_C_STYLE_J | OP_C02_C_STYLE_J | AXIS_JP | STYLE_J | N_C02_C_STYLE_ACTION |
| CHO_C02_C_STYLE_P | OP_C02_C_STYLE_P | AXIS_JP | STYLE_P | N_C02_C_STYLE_ACTION |
| CHO_C02_D_STYLE_E | OP_C02_D_STYLE_E | AXIS_EI | STYLE_E | N_C02_D_STYLE_ACTION |
| CHO_C02_D_STYLE_I | OP_C02_D_STYLE_I | AXIS_EI | STYLE_I | N_C02_D_STYLE_ACTION |

### 저장 가능한 행동 시작점 후보 4개

위 표의 `N_C02_A_STYLE_ACTION`, `N_C02_B_STYLE_ACTION`,
`N_C02_C_STYLE_ACTION`, `N_C02_D_STYLE_ACTION`을 새 `SCENE` Node로 제안한다.
선택한 방식을 실제 행동으로 보여줄 장면의 **진입점**이다. 아직 행동을 수행했다거나
구역 정비·Stat 추가 행동·사건을 완료했다는 뜻이 아니다.

- 각 Node의 resultOperationIds / sceneCueIds / conditionRoutes / choiceSetId는 비운다.
- Node 자체의 nextNodeId는 후반 콘텐츠 승인 전까지 비운다.
- Choice의 nextNodeId는 반드시 위의 실제 존재하는 Node를 가리킨다.
- 도착하면 기존 STYLE_CONFIRMED 체크포인트로 선택·성향·현재 Node를 함께 저장한다.
- Action Anchor에서 이번 구현을 멈춘다. UI는 다음 연결이 없으면 다음 버튼을 표시하지 않는다.
- 후속 구현은 이 Node의 Next에 승인된 행동·Stat·결과 흐름을 연결한다.
- ChosenStyleChoiceId가 남으므로 같은 Node에서도 기존 ACTIVE_STYLE_CHOICE_EQUALS
  조건으로 나중에 두 방식의 행동 대사를 구분할 수 있다.
- Reconverge나 Craft Basic Action으로 바로 보내지 않는다. 그것은 아직 수행하지 않은
  기본 행동 또는 능력치 조건을 건너뛸 수 있다.

이렇게 **Set 4 + Choice 8 + Operation 8 + Node 4 = 신규 ID 24개**가 최소 제안이다.
새 TXT/ACT/저장 이유/NodeType/Flag는 추가하지 않는다. 표시 문구는 기존 C01처럼
Choice ID로 조회하는 PresentationTextEntry에 넣을 수 있다.

기술 근거: CoreEventRunner.SelectStyleOption은 현재 성향을 기록한 뒤 Next를 검사한다.
Choice의 Next가 비면 저장 없이 반환하고, 없는 Node를 지정하면 오류가 난다.
유효한 SCENE 진입점으로 연결하면 기존 저장·재개 경로를 사용할 수 있다.
공통 Runtime의 변경이나 SaveVersion 증가 없이 구현 가능한 범위다.

## 3. 승인 묶음 B — 실제 Style 선택 문구 8개 후보

**모든 문구는 새 창작 초안이다. 아직 LOCKED 대사가 아니다.**
아래 맥락은 검토자가 선택 상황을 이해하기 위한 설명이며, 별도 UI 대사로 승인 요청하는
것은 아니다. 실제 UI에 넣는 문구 후보는 따옴표 안의 여덟 문장이다.

### A — 기존 선반을 다시 쓸 수 있게 하는 방법

공통 맥락: 선반 하단이 조금 움직였다. 두 방법 모두 같은 선반과 받침을 볼 수 있다.

- **A-S / CHO_C02_A_STYLE_S:** “선반을 눌러 보며, 움직이는 곳을 하나씩 확인하고 맞춘다.”
- **A-N / CHO_C02_A_STYLE_N:** “선반을 눌러 보며, 어느 부분의 움직임이 다른 곳까지 이어지는지 짚고 맞춘다.”

검토 기준: 직접 확인한 개별 증상에서 시작하는 방법과 구조의 관계에서 시작하는
방법이 구별되는가. N만 원인을 알아내거나 S만 실제로 수리하는 차등을 만들지 않는다.
높은 재주에서만 가능한 전문 수리·영구 강화까지 문구에 약속하지 않는다.

### B — 새 물자가 눅눅한 곳에 닿지 않게 하는 방법

공통 맥락: 뒤쪽 일부가 눅눅하다. 어느 방법을 택해도 새 물자는 마른 쪽에 둘 수 있어야 한다.

- **B-J / CHO_C02_B_STYLE_J:** “물자를 둘 곳과 비워 둘 곳을 먼저 나눈 뒤, 정한 순서대로 옮긴다.”
- **B-P / CHO_C02_B_STYLE_P:** “마른 자리부터 물자를 옮기고, 작업하며 필요한 만큼 경계를 조정한다.”

검토 기준: 먼저 경계를 정하는가, 안전한 자리부터 확보하며 경계를 조정하는가.
J만 안전하거나 P가 물자를 젖게 방치하는 선택으로 읽혀서는 안 된다.
여기서 옮기는 것은 현재 정비 중인 구역의 물자다. 늦은 오후 새 입고가 벌써 도착한
것으로 시간 순서를 바꾸지 않으며, 무거운 받침 이동은 후속 체력16 행동으로 남긴다.

### C — 새 입고를 받을 자리와 통로를 만드는 방법

공통 맥락: 예약 출고 묶음은 구역 밖에서 요안나가 관리한다. 플레이어는 자기 구역 안의
받을 자리와 이동 흐름을 만든다.

- **C-J / CHO_C02_C_STYLE_J:** “받을 자리와 안쪽으로 옮길 순서를 먼저 정해, 그 흐름대로 통로를 비워 둔다.”
- **C-P / CHO_C02_C_STYLE_P:** “받을 자리를 비워 두고, 작업자들이 오가는 흐름에 맞춰 통로를 조정한다.”

검토 기준: 먼저 정한 흐름을 중심으로 준비하는가, 실제 움직임에 맞춰 배치를 조정하는가.
예약 출고 우선순위·소유·목적지를 바꾸거나 창고 전체 동선을 지휘하지 않는다.
두 방법 모두 늦은 오후 전에 자기 구역의 기본 준비를 끝낸다.

### D — 눅눅한 뒤쪽을 높여 쓰는 방식을 구체화하는 방법

공통 맥락: 새 높임 보관 방식을 생각한다. 옆 작업자는 자기 일을 계속하며 짧게 반응할
수 있는 기존 배경 작업자다. 새 핵심 NPC나 지원 인력을 추가하지 않는다.

- **D-E / CHO_C02_D_STYLE_E:** “옆 작업자에게 생각한 배치를 말해 보고, 돌아오는 반응을 들으며 모양을 잡는다.”
- **D-I / CHO_C02_D_STYLE_I:** “생각한 배치를 머릿속에서 가다듬은 뒤, 옆 작업자에게 설명해 본다.”

검토 기준: 반응을 주고받으며 생각을 구체화하는가, 먼저 안에서 정리한 뒤 밖으로
꺼내는가. 두 선택 모두 다른 사람과 소통할 수 있다. 협력/비협력·용기/소심함으로
평가하지 않는다. 창의16의 추가 안정화 성과를 기본 문구가 선점하지 않는다.

이 문구들은 직업·Stat·Gold·관계 보상을 바꾸지 않는다. 기존 책임의 수행 방식과
Style 관찰만 달라진다. A와 D는 각각 기존 선반 회복 / 새로운 사용 방식으로 구분한다.

## 4. 별도 내용 검토 C — 도입·구역 배정 대사 v0.1

**UNAPPROVED CREATIVE DRAFT.** 대사, 동작과 카메라 지시는 모두 검토용이다.
기존 Node에 대응시키되 새 Dialogue/Variant ID나 조건을 임의 등록하지 않는다.

### 장면 1 — N_C02_OPEN_00 / 공동창고 정비 시작

화면 초안: 두 작업자가 각자 맡은 구역에서 빈 상자와 포장재를 옮긴다.
요안나는 출고 묶음의 끈을 확인하다가 플레이어 쪽을 본다. 모두 자기 일을 하던 중이다.

**요안나 → 작업자:** “나갈 묶음은 이쪽에. 정리할 상자랑 섞지 말고.”

**플레이어:** “저는 어디부터 할까요?”

**요안나:** “작업표부터 보자. 네 자리도 적어뒀어.”

### 장면 2 — N_C02_ASSIGN_01 / 남쪽 3구역 배정

화면 초안: 작업표에 **남쪽 3구역 — [PLAYER_NAME]**이 적혀 있다.
요안나가 작업표에서 해당 구역으로 손을 옮겨 가리킨다.

이름을 이미 아는 버전:

**요안나:** “[PLAYER_NAME], 오늘은 남쪽 3구역 맡아줘.”

작업표에서 이름을 확인하는 버전:

**요안나:** “[PLAYER_NAME]… 맞지? 남쪽 3구역 맡아줘.”

이후 공통:

**플레이어:** “네. 뒤쪽 선반까지요?”

**요안나:** “응. 늦은 오후에 새 포대랑 천이 들어와. 바로 놓을 수 있게 해 줘.”

**플레이어:** “끝나면 말씀드릴게요.”

**요안나:** “그래. 붉은 끈 묶음은 그대로 둬. 그건 내가 볼게.”

화면 초안: 요안나는 예약 출고 묶음 쪽으로 돌아간다. 플레이어는 자기 이름이 적힌
작업표에서 남쪽 3구역으로 시선을 옮긴다. 다음은 기존 N_C02_STATE_02다.

작업표의 이름 → 맡겨진 실제 구역 → 다음 입고를 받을 시각으로 책임을 보여준다.
요안나는 계속 자기 일을 관리하고 플레이어는 제한된 책임 범위를 확인한다.
영웅 대우, 이름·책임에 대한 교훈 설명, 관계 점수 알림은 넣지 않는다.

**아직 확정하지 않는 연결:** DLG_C02_ASSIGN_ZONE은 기존 정본 ID지만,
두 문구의 Variant ID와 정확한 이름 인지 판정은 별도 Handoff가 필요하다.
C01 완료만으로 요안나도 이름을 안다고 처리하지 않으며, 가이오 전용 조건을 복사하지 않는다.
이 대사 내용 승인은 새 ID·조건·친밀도 수치의 승인까지 뜻하지 않는다.

지워진 표식은 이 두 장면에 언급하거나 미리 보여주지 않는다. 기존 STATE 다음
VISUAL_SEED에서 공통 작업 동선으로만 지나간다. 줌인·반짝임·단서음·독백·조사 버튼·
로그·발견 Memory/Flag는 추가하지 않는다.

## 5. 무엇을 확인하고 다음으로 넘어가는가

1. **Owner 문안 검토:** 여덟 버튼이 구체적인 행동으로 읽히는지, 양쪽 모두 납득되는지,
   특히 A의 S/N 차이가 설명 없이 이해되는지 확인한다. 대사는 요안나 말투와 맡겨진
   구역의 크기가 자연스러운지 확인한다. 수정은 A-S, D-I, 장면2처럼 행을 지정하면 된다.
2. **ID·연결 승인:** 묶음 A의 24개 후보와 데이터 의미를 승인한 뒤에만 CURRENT
   C02/Registry에 등록한다. 묶음 B까지 승인되어야 선택 UI 구현을 진행한다.
3. **한 기능 구현:** C02-04 Style 확정·1회 기록·Action Anchor 저장/재개까지만 구현한다.
   도입 대사 반영과 후반 행동/Stat/Completion은 별도 기능으로 진행한다.
4. **자동 검사:** 8개 선택 경로, C02 Style 1회/누적 2회, 선택 Side +1, 중복 없음,
   JobEvidence 불변, ActiveStyle/관찰 출처 일치, C01 상태 보존, SaveVersion 3,
   Action Anchor 디스크 재개 시 재적용 없음, 발견 기록 없음, C02 미완료를 확인한다.
   기존 책임 확정 검사도 새 승인 범위에 맞춰 유지하고 C01 7경로 회귀를 검사한다.
5. **플레이 검토:** PC·모바일의 목표 화면 크기에서 선택지 두 개의 가독성과 줄바꿈,
   대사 호흡을 확인한다. 화면 검토가 끝나기 전에는 연출·대사 품질 PASS로 표시하지 않는다.

대사 후속 검토 단위는 **상태 제시·무언 Visual Seed → 책임 선택·ENTER → 분기별 Style
직후 행동 → Stat 추가 행동·결과 → 공통 합류·완료 → 요안나 후일 대화**다.
모든 장면에서 문안 승인 → 데이터 연결 검사 → 실제 화면 확인 순으로 통과시킨다.

## 6. 근거와 읽은 주요 파일

CURRENT:

- [11-3-5 C02 Runtime Sample](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9)
- [11-3-2 Stable ID Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)
- [11-3-1 Runtime Contract](https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec)
- [14-11 Production Matrix](https://app.notion.com/p/3da5072731a781b3a188f49af2fd61c3)
- [14-10 C02 Foundation](https://app.notion.com/p/3da5072731a781778124f47e11ef6ec8)
- [14-10-1 C02 Event Function Matrix](https://app.notion.com/p/3da5072731a78146bd82c99ff93c1885)
- [요안나 Deep Character Bible](https://app.notion.com/p/3d85072731a781cc8864e59cca068482)
- [요안나 Deployment Contract](https://app.notion.com/p/3d85072731a781e1ad54ed1d5bc164b0)
- [Writing Standard](https://app.notion.com/p/3d75072731a7818ba35bef7364329110)
- [Style Bible](https://app.notion.com/p/3da5072731a78187942de75567f89a9a)

Repository:

- Assets/_UDT3/Data/CoreEvents/C02_Test.asset
- Assets/_UDT3/Scripts/Editor/C02TestDataBuilder.cs
- Assets/_UDT3/Scripts/Editor/C01TestDataBuilder.cs
- Assets/_UDT3/Scripts/Core/StyleChoiceSet.cs / StyleChoiceOption.cs
- Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs
- Assets/_UDT3/Scripts/Runtime/ResultOperationResolver.cs
- Assets/_UDT3/Scripts/State/StyleState.cs
- Assets/_UDT3/Scripts/Runtime/CoreEventResumeValidator.cs
- Assets/_UDT3/Scripts/Runtime/DialoguePresentationResolver.cs
- Assets/_UDT3/Scripts/Runtime/PresentationTextResolver.cs
- Assets/_UDT3/Scripts/UI/CoreEventMinimalUiController.cs

역사 참고: 첨부 C01 설계 대화 message 5·13·29의 명확한 행동 선택지 선호,
message 37의 이름 기억 시스템 문구 제외, message 41의 무언 흔적 연출을 참고했다.
과거 대화나 이 검토안의 신규 창작 문구를 CURRENT LOCKED로 취급하지 않는다.
