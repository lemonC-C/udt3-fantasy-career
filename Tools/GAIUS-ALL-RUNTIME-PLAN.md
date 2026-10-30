# 가이오 전체 원고 — Runtime 확장 검토 계획

작성일: 2026-10-02. 상태: **Owner 검토용 권장 설계. 신규 ID·구현·수치 승인 문서가 아님.**

이 문서는 현재 코드와 승인 원고의 연결 범위를 구분한다. 이번 작성에서 변경한 것은 이 문서뿐이며 Runtime, Save, Unity 장면, Notion은 수정하지 않았다. Unity 컴파일·Play 검사를 새로 실행하지 않았다. 기존 첫 방문 검증 결과는 `GAIUS-FIRST-VISIT-RESULTS.md`에 기록되어 있다.

## 1. 결론과 작업 범위

승인 원고 전체를 카탈로그로 정리하고, 명시적 조건을 사용하는 격리 Unity 리허설에서 모든 장면과 선택 경로를 확인하는 것부터 진행할 수 있다. 이 단계에서는 실제 RunState 저장 구조를 바꾸지 않으므로 **SaveVersion 9를 유지**한다.

현재 집계는 논리 장면 41개이며 Stage1 Routine A의 세 변형을 따로 표시하면 43개 표시 단위다. 장면 수가 신규 Stable ID 수를 의미하지는 않는다. 실제 Scene/Node/Choice ID는 별도 후보 목록과 Owner 승인에 따른다. 첫 방문의 기존 승인 ID와 원문은 보존한다.

‘전체 원고가 재생된다’와 ‘생활 중 모든 콘텐츠가 올바른 조건으로 자동 발생한다’는 완료 기준이 다르다. 관계 승급·첫 Trust 경로·상황 조건·비용·반복 규칙이 비어 있는 장면은 원고 리허설까지 제공하고, 실제 생활 자동 선정과 보상은 활성화하지 않는다.

| 구분 | 현재 확정 사실 | 권장 구현 경계 |
| --- | --- | --- |
| 첫 일반 방문 | Save9에 실제 선택·커서·완료 기록이 구현됨 | 현재 데이터·동작·이어하기를 그대로 보호 |
| Stage1~3 원고 | 승인 문장과 조건은 원문에 존재 | 실제 Stage를 읽어서 사용; 플레이어 Stage를 임의 승급하지 않음 |
| Micro·상황 루틴 | 장면별 상황과 사용 경계가 존재 | 조건 미확인 시 자동 선정 제외; 격리 조건으로 리허설 |
| EV1·EV2 | 초대·참여 확인·실행·결과를 구분해야 함 | 대사 선택을 실제 참가·완수·Trust 지급으로 바꾸지 않음 |
| Callback | 실제 경험과 가이오가 아는 기억이 필요 | 해당 Core의 실제 책임·NPC 기억을 함께 확인 |
| Cameo | 승인된 연출·선택과 효과 방향이 존재 | 미정 수치 적용 금지; 실제 자원 정산 연결은 별도 작업 |

## 2. 현재 코드에서 확인한 제약

아래 경로는 Unity 프로젝트 `D:/unity/project/UDT3/UDT3` 기준이며 줄 번호는 작성 시점 기준이다.

| 파일·근거 | 확인한 사실 | 확장에 미치는 영향 |
| --- | --- | --- |
| [RoutineDialogueDefinition.cs:89](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/RoutineDialogueDefinition.cs:89) | Choice 노드 1개, End 노드 1개를 강제; 종료 전 선택이 필수 | 선택 없는 Micro, 복수 선택 개인 이벤트, 여러 종료 경로를 그대로 수입할 수 없음 |
| [RoutineDialogueSession.cs:40](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:40) | 동일 SceneId의 완료 기록이 있으면 시작 거절 | 같은 루틴의 반복 실행을 지원하지 않음 |
| [RoutineDialogueSession.cs:102](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:102) | 전체 장면에 단일 ChoiceId만 저장 | 두 번째 선택과 경로별 종료를 저장할 수 없음 |
| [RoutineDialogueState.cs:67](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RoutineDialogueState.cs:67) | 완료 SceneId가 전역 유일 | 반복 횟수·반복 장면의 개별 실행을 구별하는 저장 방식 필요 |
| [RoutineDialogueSession.cs:193](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:193) | 현재 반달·활동 슬롯·정산 영수증에 진행을 귀속; Core 진행 중 거절 | 실제 방문 연결에서 유지할 중요한 경계이며 디버그용 우회 인자를 추가하지 않는 편이 좋음 |
| [HalfMonthPlanPlayTest.RoutineDialogue.cs:26](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:26) | Resources/RoutineDialogues의 모든 파일을 읽음 | 미지원/후보 콘텐츠를 이 경로에 바로 넣으면 기존 첫 방문 로더까지 실패할 수 있음 |
| [HalfMonthPlanPlayTest.RoutineDialogue.cs:68](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:68) | 로드된 순서대로 처음 시작 가능한 장면을 사용 | 전체 콘텐츠 연결에는 명시적 선정 규칙이 필요; 파일 열거 순서는 기획 우선순위가 아님 |
| [HalfMonthPlanPlayTest.RoutineDialogue.cs:71](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:71) | NPC 존재·여유를 현재 테스트의 명시적 true 입력으로 전달 | 모든 상황 루틴의 존재·일정 조건이 구현되었다는 뜻이 아님 |
| [HalfMonthPlanPlayTest.cs:1658](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs:1658) | 초상화가 활동의 시각 자료에 연결됨 | 다른 장소 Cameo와 여러 화자가 있는 개인 이벤트는 장면/화자별 표시 연결을 추가 검토해야 함 |

## 3. 최소 공통 구조 — 권장안

### 3.1 원고 카탈로그

기존 첫 방문 Resources 경로와 분리된 카탈로그를 먼저 만든다. 각 항목은 승인 SceneId, 원문 파일·범위·해시, 콘텐츠 버전, 그래프, 조건 설명, 반복 경계, 실행 가능 범위를 가진다. 원고의 제작 메모와 조건표는 대사로 출력하지 않는다.

원고 승인 상태와 실제 생활 연결 상태를 분리한다. ‘승인 원고’라는 사실만으로 자동 재생 가능 상태가 되지 않는다. 조건 없는 장면, 미확정 발동·비용·효과가 있는 장면은 리허설만 가능하도록 명시한다. 이 구분은 권장 프로그램 구조이며 신규 Canon Stable ID를 임의 등록하라는 제안이 아니다.

### 3.2 공통 대화 재생기

- 데이터의 Lines / Choice / End 구조를 유지하되 선택 0개 이상, 여러 선택 노드, 여러 종료 경로를 지원한다.
- 현재 노드·줄, 선택한 경로, 종료 여부를 관리한다. 중복 입력·지난 선택 노드 입력·잘못된 target을 거절한다.
- 조건부 문장과 도입 변형은 한 장면을 시작할 때 확정한다. 재생 도중 조건 변화로 읽던 문장이 바뀌지 않는다.
- 첫 단계에서는 무저장 리허설 어댑터가 사용한다. 기존 Save9 Session은 기존 첫 방문 계약을 유지한다. 후속 실제 저장 어댑터도 같은 그래프 규칙을 사용하여 두 가지 경로 규칙이 따로 생기지 않게 한다.
- 장면 읽기를 마쳤다는 사실, 개인 이벤트를 수락했다는 사실, 실제 실행 결과를 얻었다는 사실을 별개로 취급한다. 대사를 읽었다는 이유로 Trust·경험치·자원을 지급하지 않는다.

### 3.3 실제 생활 선정기 — 후속 연결

조건 입력은 참 / 거짓 / 알 수 없음으로 구분한다. 알 수 없는 조건을 참으로 취급하지 않는다. 실제 관계 Stage, 방문 순서, 과거 선택, 완료 사건, NPC 기억, 장소, 날씨, NPC 일정은 각기 다른 사실이다.

확정된 조건을 충족하는 후보만 선별한 뒤 승인된 우선순위와 반복 규칙을 적용한다. 우선순위 충돌이나 재사용 간격 미정은 후보 목록에 표시하되 임의 순서를 만들지 않는다. 한 방문에 Callback을 몇 개 허용하는지, 본문과 Micro를 함께 재생하는지 등 조합 규칙도 명시적으로 적용한다.

현재 파악한 Canon Gap에는 Callback 우선순위의 서두/§09 충돌, Micro08 빈도, Stage2 대체 회상 원문, Stage 진입 수치·FirstTrust 경로·일부 비용 및 효과 수치가 포함된다. 이 목록은 구현자가 임의 보완하지 않는다. 확정 여부와 최종 해석은 Owner 검토 자료 및 최신 Notion 정본을 따른다.

## 4. 관계·기억·정산 경계

### 관계와 Trust

[NPCRelationState.cs:24](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/NPCRelationState.cs:24)에 Familiarity, TrustEvidenceIds, Stage, 개인 이벤트 완료 및 보상 이력 저장 필드는 있다. 그러나 현재 실제 Stage 변경 함수는 [SetStageForDebug:160](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/NPCRelationState.cs:160)이며, 정상 플레이의 친숙함·첫 Trust·승급 수치 규칙은 구현되어 있지 않다.

일반 대화 완료의 현재 효과는 [RoutineDialogueSession.cs:136](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:136)의 승인된 일반 대화 완료 태그 기록이다. 완료한 대화 수나 특정 선택을 새 승급 조건으로 만들지 않는다. EV1이 Stage2를 요구한다면 그것을 Stage2의 첫 Trust 획득 경로로 역사용하지 않는다.

### Callback의 실제 사실

[EventMemoryRecord.cs:37](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/EventMemoryRecord.cs:37)의 실제 책임·직업 기록과 NPC 기억을 대조한다. C01 완료만으로 네 책임을 전부 수행했다거나 가이오가 플레이어의 모든 행적을 안다고 판단하지 않는다.

[MemoryState.cs:30](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/MemoryState.cs:30)에 Callback 소비 이력 필드가 이미 있지만, 현재 조회 필드가 있다는 것만으로 새 Callback의 선택·반복 정책이 구현된 것은 아니다. 기존 저장 필드의 API 추가와 실제 새로운 저장 필드 추가를 구분하여 버전 변경을 결정한다.

### Cameo의 비용·보상

[PlanXpSettlement.cs:176](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs:176)은 계획에서 미리 계산한 활동 전 자원 상태와 현재 플레이어 상태가 같아야 다음 활동을 정산한다. [같은 파일:380](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs:380)은 저장 재개에서도 이를 검증한다.

따라서 Cameo가 중간에 PlayerState의 피로·골드를 직접 바꾸면 다음 활동 또는 재개가 실패할 수 있다. 예시 수치를 적용하거나 검증을 느슨하게 하는 것으로 해결하지 않는다. 실제 효과 연결 시에는 승인 수치를 받아 활동 정산에 귀속되는 추가 효과 기록과 남은 정산 검증의 계약을 별도 설계한다. 원고 리허설에서는 비용·보상을 적용하지 않는다.

## 5. Save9와 ‘C01 이전 첫 일반 방문’의 해석

원문: [Gaius_Stage1_Dialogue_v1_0_LOCKED.txt:411](/D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Stage1_Dialogue_v1_0_LOCKED.txt:411).

> 1. Stage 1이 된 뒤 처음 일반 방문하는 경우, 01의 진입 장면은 한 번만 사용한다.
> 2. C01 완료 후 일반 방문 자체가 처음인 경우, 이전 승인본의 대체 인사를 사용한다.
> 3. 대체 인사와 01의 이름을 부르는 인사는 이어 붙이지 않는다. 같은 만남을 두 번 소개하지 않는다.
> 4. C01 이전 첫 일반 방문의 선택 이력이 없으면 Routine A의 “처음에 그랬지”는 사용하지 않는다.
> 5. 실제 관계가 Stage 2 이상이면 첫 일반 방문이라는 이유로 Stage 1로 낮추지 않는다.

[같은 원문:451](/D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Stage1_Dialogue_v1_0_LOCKED.txt:451)은 과거 언급에 실제 첫 일반 방문 선택 확인을 요구하고, C01만 경험했거나 이전 대화 이력이 확인되지 않으면 A 대신 다른 주제를 사용하도록 한다. 첫 회수 이후 축약·재사용 간격은 수치·알고리즘이 정해진 것으로 취급하지 않는다.

### 확인된 Save9의 한계

활성 진행에는 [UsesConditionalOpening:104](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RoutineDialogueState.cs:104)이 있지만, [완료 기록:138](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RoutineDialogueState.cs:138)은 ChoiceId만 남기고 입장 변형을 복사하지 않는다. 활성 완료 장면이 정리된 뒤 C01도 완료했다면, 같은 반달 내 두 완료의 순서를 Save9 정보만으로 구별하지 못할 수 있다. 현재 C01 완료=true라는 사실만으로 첫 방문이 C01 이후였다고 판단해도 안 된다.

### C01이 아직 미완료인 정상 회차에 한정한 판단

[EventStateStore.cs:54](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/EventStateStore.cs:54)는 완료 ID를 추가하는 API만 제공하며 제거·미완료 전환 API는 없다. 일반 Runtime의 새 EventStateStore 생성은 [RunState.CreateDebugInitialState:176](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RunState.cs:176)에 있으며 이때 일반 대화 이력과 기억도 함께 새로 생성된다. [CoreCompletionCommitter.cs:145](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreCompletionCommitter.cs:145)는 Core 완료를 기록한다.

따라서 **동일한 정상 회차의 유효한 정식 첫 방문 완료와 실제 ChoiceId가 있고, 현재 C01 미완료이며 C01 EventMemory도 없는 상태**라면 그 첫 방문 완료가 C01 완료 이전이었다는 좁은 판단은 가능하다. 실제 파일을 검증해 이 조건을 확인해야 하며, 활동 영수증이나 예전 한 줄 미리보기만으로 판단하지 않는다. C01 기억은 있는데 완료 표시는 없는 등 상충 상태는 사실 추정으로 보정하지 않는다.

이 문서 작성에서는 Owner의 현재 저장 파일을 다시 읽지 않았다. 부모 작업에서 확인한 파일 대조 결과와 위 조건이 일치하는 경우에만 이 예외를 적용할 수 있다. Editor 감사에는 EventState를 일부러 덮어쓰는 변조 fixture도 있으므로 ‘모든 가능한 JSON 파일에서 무조건 성립’한다고 주장하지 않는다.

권장 이관 순서는 다음과 같다.

1. 동일 완료와 연결된 유효한 활성 진행이 있으면 실제 저장된 입장 변형을 보존한다.
2. 활성 진행이 없더라도 위의 정상 회차·C01 미완료 조건이 검증되면 ‘C01 완료 전 첫 방문’이라는 확인 가능한 사실만 보존한다.
3. 그 외에는 기존 실제 ChoiceId·완료 사실을 유지하고, 확인할 수 없는 입장 변형/선후관계만 미상으로 이관한다. 미상 필드 때문에 첫 방문을 다시 재생하지 않는다.

위 예외는 Stage1 승급을 허용하는 규칙이 아니다. 실제 Stage와 나머지 장면 조건은 별도로 충족해야 한다.

## 6. Save10 — 실제 저장 연결 때만 도입하는 권장안

아래는 영구 콘텐츠 ID 제안이 아니라 기술 저장 필드의 역할 제안이다. 이름과 최종 구조는 구현 직전 검토한다. 카탈로그 추가·무저장 리허설만 하는 단계에는 적용하지 않는다.

| 역할 | 최소 필요한 내용 | 도입 시점 |
| --- | --- | --- |
| 스키마 식별 | 실제 새 대화 상태 스키마 표식 | 새 저장 구조 도입 시 |
| 활성 실행의 소유권 | 기존 SceneId/콘텐츠 버전/반달/슬롯/ActivityId/NpcId 유지, 필요 시 한 활동 내 실행 순번 | 실제 반복/연속 장면 연결 시 |
| 복수 선택 경로 | 선택한 NodeId + ChoiceId의 순서 목록 | 복수 선택 장면을 저장할 때 |
| 진행 위치 | 현재 NodeId와 줄 번호, 종료 확정 여부 | 기존 기능 유지·새 그래프에 확대 |
| 고정된 입장 변형 | 선택된 승인 변형 또는 판단에 사용한 최소 사실과 그 확인 여부 | 조건부 본문을 재개할 때 |
| 개별 완료 기록 | 실행 소유권/순번, SceneId/버전, 실제 선택 경로, 종료 경로 | 반복 장면 완료를 저장할 때 |
| 방문의 장면 순서 | 해당 방문에서 확정한 장면 목록·현재 순번 | Callback 등 여러 장면을 한 방문에 실제 연결할 때만 |
| 참여·결과 사실 | 별도 수락 여부·실제 실행 결과의 승인된 기록 | EV 실제 생활 연결과 비용 계약이 확정된 뒤 |

최소 변경 원칙상 아직 사용하지 않을 퀘스트·날씨·관계 수치 필드를 미리 채우지 않는다. 반복 이력에서 계산 가능한 횟수는 별도 값으로 중복 저장하지 않는 방안을 우선 검토한다. Callback 소비·개인 이벤트 이력처럼 이미 존재하는 저장 영역은 의미와 API를 확인한 뒤 재사용 여부를 결정한다.

이관은 v3~8의 대화 이력 미상 원칙과 Save9의 실제 첫 방문 기록을 보존해야 한다. Save9에서 필수 대화 상태가 없는 파일을 거부했던 검사를 완화하지 않는다. 현재 또는 미래 버전의 저장 필드를 낮은 버전에 섞는 변조도 계속 거절한다.

## 7. 권장 구현 순서와 완료 기준

1. **검토 패키지와 ID 승인:** 원문별 Scene/Node/Choice 연결표, 인용 범위, 조건·수치 Gap을 확정한다. 신규 ID 승인 전에는 실행 데이터에 등록하지 않는다.
2. **공통 그래프 + 격리 리허설:** 승인된 전체 표시 단위를 명시적으로 선택해 재생한다. 기존 첫 방문과 Save9 코드는 보호한다. 조건별 변형과 선택 이후 문장이 원문과 일치해야 한다.
3. **원문·분기 전수 검증:** 원문 해시/출처, 그래프 참조, 도달 가능한 분기, 종료, 대체 문장, 표 머리글·제작 메모 미출력을 확인한다. 중복 선택과 이전 화면 입력도 거절해야 한다.
4. **규칙이 충분한 생활 연결부터:** 승인 조건과 실제 사실 조회가 모두 갖춰진 장면만 연결한다. 조건 미상·실행 규칙 미정인 항목은 리허설 상태로 남긴다. 상충 규칙을 임의 순서로 해결하지 않는다.
5. **새 저장 구조가 필요한 순간 Save10:** 실제 복수 선택/반복/변형 진행 저장을 구현하고, 기존 첫 방문과 구버전 저장 이관을 검증한다.
6. **관계·EV·Cameo 실제 효과:** FirstTrust, Stage 조건, 참가·비용·실패 복귀 및 정산 계약이 승인된 범위에서 한 기능씩 연결한다. 이 단계 완료 전에는 전체 관계 시스템 완성이라고 보고하지 않는다.

## 8. 회귀·플레이 검증 전략

기존 [RoutineDialogueAudit.cs:125](/D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/RoutineDialogueAudit.cs:125)의 세 선택, 디스크 재개, 마지막 줄에서 미완료, 한 번만 완료, 잘못된 슬롯·이전 입력 거절을 보존한다. 구버전 미상 이력, C01 이후 대체 인사, 완료한 마지막 방문 뒤 Core를 실행하고 복귀하는 경계도 유지한다.

| 대상 | 검증할 내용 |
| --- | --- |
| 카탈로그/원문 | 승인 ID만 사용, 참조 누락·중복 없음, 모든 승인 문장과 선택의 출처 확인, 사용 조건·제작 메모가 대사로 섞이지 않음 |
| 그래프 | 선택 없는 장면, 복수 선택, 복수 종료, 합류, 이전 선택 재입력 거절, 선택 전 임의 진행 거절 |
| 조건 | 미상 조건은 불가, 실제 Stage 유지, NPC 부재·급한 출발·잘못된 날씨/장소 거절, Stage1 A의 실제 과거 선택만 회수 |
| 실제 기억 | C01 각 책임별 올바른 Callback, NPC가 모르는 사실 회상 금지, 미구현 Core를 완료한 것으로 추정하지 않음 |
| 격리 리허설 | 정상 저장과 백업 파일 해시 불변, 정상 관계·자원·태그 불변, fixture와 선택 장면이 화면에서 구분됨 |
| 후속 Save10 | v3~9 이관, 선택 직후/분기 합류/마지막 줄/완료 직후 재개, 콘텐츠 버전 불일치 거절, 잘못된 커서 거절 |
| 저장 실패 | 동일 명령의 효과를 다시 적용하지 않고 저장만 재시도; 실패 중 다음 활동·달력·Core 진입 차단 |
| 반복 | 실행별 완료 구분, 첫 방문 재생 금지, 승인 반복 규칙만 적용, 추가 Trust·XP·Gold 임의 지급 없음 |
| 생활/Core | 4활동 정산·자원 고정·반달 전진·Core 진입/복귀·C01 7경로·기존 C02 동작 보존 |
| 화면 | 현재 가로 화면 기준 배경/인물/지문/선택 가독성, 긴 원문·다른 화자·다른 장소, 재실행 후 같은 줄 표시 |

이 문서는 구현 계획이며 위 검사의 신규 PASS를 의미하지 않는다. 실제 변경 후 해당 범위의 검사를 실행하고 증거 경로·실패와 수정 내역을 별도로 기록한다.
