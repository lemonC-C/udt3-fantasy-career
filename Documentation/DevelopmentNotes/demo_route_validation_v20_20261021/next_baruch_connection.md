# 다음 제작 인계 — 바룩 Stage0 재방문1건의 생산 연결

2026-10-21. **v20을 마무리하며 남기는 v21의 다음 한 단계 명세 초안이다. 연결 구현·새 검수는 아직 하지 않았다.** 생산/clone 수정0, UI/IPC/Editor 조작0, 실제 사용자/QA 저장 경로 접근0이다. 새 의뢰·대사·선택지·보상·ID를 만들지 않았다.

## 1. 다음 한 단계

**기존 바룩 원고1건을 실제 방문 일정에서 선택·완료할 수 있게 연결하고, 현재 정상 대화 완료 규칙의 친밀+4가 한 번만 생기는지 확인한다.** 첫 후보로 `BARUCH-S0A / 날짜도 한 줄`을 권장한다. 이는 선정 제안이며 이 파일이 생산 승격을 완료했다는 뜻은 아니다.

범위는 바룩 한 장면의 로드·실제 적격성·자동 선택·기존 선택 팝업·완료·저장 재개다.13명 전체 재방문, Stage1, Micro,30친밀 신규 의뢰, 추가 보상, 첫해/5년 확장을 함께 만들지 않는다. 승인 원문과 선택3개는 그대로 사용할 수 있어 **현재 발견한 문제를 해결하려고 원문을 다시 쓸 필요는 없다.** 생산 호출 조건과 기존 저장 의미를 먼저 정리해야 한다.

v20 A의 이미 지나간 방문에 친밀4를 소급 지급하거나 기대22를18로 낮추지 않는다. 그 실패 자료는 남기고, v21에서 실제 방문을 다시 진행하는 별도 검수를 한다.

## 2. 확인한 원인과 실제 코드 이름

v20 A의4월후반 바룩 재방문은 해당 반달의 첫 실제 방문이었다. 첫 대화는 이미 완료한 반복 불가 장면이고, 일반 재방문 후보는0이었다. 실제 화면의 “지금은 나눌 수 있는 대화가 없어요.” 안내는 일정을 진행했지만 대화 완료가 아니므로 친밀+4가 생기지 않았다. 이후 실제18/기대22의 차이가 유지됐다.

요청에서 언급한 `RuntimeRoutineDialogueLibrary`라는 이름의 생산 클래스/파일은 현재 `Assets/_UDT3/Scripts` 검색에서 찾지 못했다. 추정해서 수정 대상을 만들면 안 된다. 실제 정의 로드는 다음 메서드다.

- `Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs`의 `LoadRoutineDefinitions`: 기본 `Resources/RoutineDialogues`를 로드한다. 바룩 Stage0 A~D와 Micro는 테스트 flag를 켜야 `Npc13SituationTests`에서 들어온다.
- 같은 파일의 `BindRoutineDialogue`: 저장된 active 대화 복원을 먼저 처리하고, `RoutineDialogueAutoSelector.TrySelectOrdinaryRevisit`를 시도한 뒤 첫 대화/명시 상황 테스트를 처리한다.
- `Runtime/RoutineDialogueSession`: 적격성·상황·선택·완료·재개 검증의 실제 권한자다.
- `State/RoutineDialogueState`: active/완료 발생·선택ID·상황 snapshot·반복 의미를 저장한다.

근거: `validation/baruch_revisit_root_cause_001.md` 및 위 실제 소스. 해당 `.md`는 JSON 형식의 원인 기록이므로 파일 확장자만 보고 일반 Markdown이라고 가정하지 않는다.

## 3. 원문·ID의 확인된 근거

| 항목 | 확인된 값 / 경로 |
|---|---|
| 원문 | `D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json`의 BARUCH-S0A |
| 원문 상태 | RESTORED_APPROVED_SOURCE, 승인근거쪽602. 원문 위치는 남은10NPC 대화집 v0.5 p86 |
| 별도 런타임 연결 상태 | 위 원문 색인에는 runtimeReady=false, SOURCE_MAP_ONLY_RUNTIME_CONTRACT_REQUIRED. 원문 승인과 생산 자동 선택은 별개 |
| ID 채택 근거 | `D:/unity/project/UDT3/UDT3/Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json`: OWNER_DELEGATED_AUTHORITY 아래 Stage0/Micro518개ID 채택. BARUCH-S0A의 장면/노드/선택ID 포함 |
| 현재 런타임 원고 | `Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.json` |
| 기존 sceneId | DLG_SCRIBE_STAGE0_ROUTINE_A |
| 기존 NPC/활동 | NPC_SCRIBE / ACT_VISIT_SCRIBE |
| 첫 대화 근거 | DLG_SCRIBE_FIRST_VISIT |
| 원문 텍스트 hash | e8be6d39840a38aaf91fb3e8292691c758d98732410771c3fb6715aecd6991e2 |
| 현재 런타임 파일 hash | cb02c7690a9aaaef6b8992b2a32faef16f3cc2580c3610681d6764343ac8b7ae |

선택지는 기존3개를 보존한다.

1. 나중에 찾을 때 도움이 되겠네요.
2. 날짜를 모르는 기록은 어떻게 해요?
3. 저도 오늘 본 일을 한 줄 적어보고 싶어요.

각 선택은 기존 `CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_01/02/03`→해당 REPLY_01/02/03→공통 CLOSE로 연결된다. 이미 원고에 있는 분기다.3번을 고른 것이 일하기·수업·새 활동을 자동 수락한 것으로 해석되면 안 된다. 원문 사용 조건도 “방문 중이며 새 행동은 자동 수락하지 않는다”다.

## 4. 왜 테스트 flags나 ordinaryRevisit 한 줄 전환으로 해결하면 안 되는가

현재 Stage0 A~D는 `repeatable=true`, `choiceFree=false`, `ordinaryRevisit=false`, `requiresExplicitSituation=true`, `requiredVisitOrdinal=1`이다. 미기재 bool은 false다. 이 원고는 선택1회·반응3분기·공통 종료를 가진다.

반면 현재 `ordinaryRevisit`는 다음 계약을 강제한다.

- `RoutineDialogueDefinition.Validate`: 반복 가능·선택 없음·첫 대화 선행·별도 상황/방문서수/새 효과 없음.
- `RoutineDialogueProgress/Completion.IsValid`: ordinary인 경우 choiceId가 비어 있어야 하며 situation payload도 없어야 한다.
- 현재 selector는 ordinary 후보를 실제 첫 대화 기록과 신뢰 조건에 맞춰 고른다.

따라서 A의 ordinary flag만 켜면 선택·명시 상황·서수 조건과 충돌하여 검증을 통과하지 않는다. choiceFree까지 바꾸면 기존 선택3개와 저장된 선택 의미를 잃는다. 이 변경은 최소 연결이 아니다.

파일을 RoutineDialogues로 복사하는 것만으로도 해결되지 않는다. 로드되더라도 `RequiresExplicitSituation`은 남고, 생산 `BindRoutineDialogue`는 테스트 flag가 꺼져 있으면 그 후보를 시작하지 않는다. 동일sceneId 파일을 두 폴더에서 로드하면 기존 중복 검사가 실패할 수도 있다.

`enableRoutineSituationTest`/`enableNpc13SituationTest`를 켜면 바룩1건이 아니라67개 명시 상황 장면과 테스트용 상황 선택 UI가 열린다. `enableRoutineAutomaticTest`의 `RoutineAutomaticTestProfile`은 purpose가 **EXPLICIT_TEST_WORLD_ONLY**이며, 반달 cycle과 저장된 확인 문구로 상황을 확인하는 시험 도구다. 이를 실제 날씨·업무·현장 사실로 취급하면 안 된다.

## 5. 확인된 규칙과 v21에서 확정해야 할 규칙

| 영역 | 현재 확인된 규칙 | 생산 연결 전에 결정할 것 |
|---|---|---|
| Stage |A는 requiredStage0, allowHigherStages 미기재=false |처음 범위는 이 Stage0 그대로 유지하는 안을 권장. Stage1까지 자동 확장하지 않음 |
| 첫 대화 기억 |실제 DLG_SCRIBE_FIRST_VISIT 완료 기록이 선행. 첫 대화와 NPC가 일치해야 함 |기록이 없는 과거 저장을 기지인으로 추정하지 않음. 첫 대화 완료 전에는 기존 첫 대화 경로 유지 |
| 방문 위치 |현재 활동 영수증·반달·slot·NPC가 일치해야 함 |새 생산 상황의 장소/업무 적격성을 어떤 실제 입력으로 보장할지 명세. 현재 facts의 NpcPresent/NpcNotUrgent는 시뮬레이션으로 확정된 참이 아님 |
| 반달 내 서수 |A는 해당 반달 첫 대화 가능한 방문ordinal1 |이 최초 연결은1을 보존하는 안을 권장. 모든 방문에서 A를 틀기 위해서수 검사를 제거하지 않음 |
| 반복 |A repeatable=true·avoidImmediateRepeat=false |A 한 건만 연결할 때 다음 반달의 첫 방문에서 같은 A 재사용을 허용할지 생산 정책을 명시. 현재 데이터 자체는 허용하며 무작정1회성으로 바꾸지 않음 |
| 선택 |기존1개 Choice 노드·3개 선택·공통 End |세 분기를 그대로 유지. ordinary의 선택 없음 제한을 우회하지 않음 |
| 완료 친밀 |현재 정상 대화 완료 공통 규칙+4.100상한과 이미 기록한 상호작용 중복 방지 적용 |이는 새 장면 특별 보상 아님. 메타데이터의 No new relation effects를 완료 공통+4까지0으로 해석할지 원문/기존 계약과 명시적으로 대조 |
| 추가 기억/보상 |A completionGlobalTagId는 빈값. scene/choice/opening/situation 완료 원장은 남음 |새 globalTag·Trust·직업/성향·XP·Gold·카드·의뢰를 추가하지 않음 |
| 과거 선택 반영 |A는 requiredPriorChoiceId/OpeningMode가 없음 |첫 대화에서 특정 선택을 했다고 추정해 분기를 제한하거나 새로운 회상 문장을 만들지 않음 |
| 신뢰/의뢰 |바룩 의뢰 등록0건 |친밀30 검증은 원장/저장 일관성·없는 의뢰 도착0을 확인. 새 바룩 의뢰 제작은 범위 밖 |

원문 색인의 conditionSections에는 실행 가능한 predicate가 아직 null이고, 현재 생성된 `situationText`는 사용 조건과 도입 문구를 함께 담는다. 이 문자열을 그대로 복사했다는 이유만으로 실제 현장 적격성이 증명되는 것은 아니다. **내용·ID 채택 권한과 생산 상황을 고르는 운영 정책을 구분해야 한다.**

## 6. 권장 최소 구현 형태 — 후속 v21 범위

1. **선정·조건 계약 고정:** 첫 후보 A와 위 Stage0/첫 대화 완료/반달 첫 방문/실제 활동 소유/현재 만남 정책을 명시한다. A의 현장 연출을 일반 도서관 재방문의 현재 사건으로 시작해도 되는 생산 조건을 기록한다. 없는 날씨·바쁜 업무 종료·특수 기억을 생성하지 않는다.
2. **한 건만 production catalog에 연결:** 기존 원고 파일·scene/노드/선택ID·contentVersion·본문을 유지하고, 생산으로 채택한 리소스 경로를 좁은 목록으로 로드한다.67건 LoadAll이나 flags를 사용하지 않는다. 테스트 flag가 켜진 검수에서도 같은 리소스가 중복 로드되지 않게 경로/장면의 동일 원문은 한 번만 취급하고, 같은ID의 다른 정의는 계속 실패시킨다.
3. **선택을 가진 생산 재방문 연결:** 기존 ordinaryRevisit를 바꾸는 대신, 승인된 한 장면에 한정된 적격성 제공자가 실제 방문/첫 대화 근거를 확인하고 기존 선택형 세션 경로로 보낸다. `RoutineAutomaticTestProfile.Confirm`을 호출하지 않는다. ‘명시 상황’ payload를 생산 문맥에 재사용할 수 있는지와 그 근거 의미는 먼저 정리해야 한다. 현재 class 주석은 test-situation snapshot이므로 이름/주석만 바꾸어 세계 사실로 승격하지 않는다.
4. **기존 graph/session/host 재사용:** 성공하면 기존 TryBeginWithSituation→ChooseRoutineDialogueOption→TryChoose→TryComplete→QueueRoutineDialogueExit→공통 친밀 토스트/ACK→다음 활동을 사용한다. 새 선택 UI·새 완료 보상은 필요 없다.
5. **기존 저장 의미 보존:** 동일한 definition/version/repeatable/ordinary=false/situation snapshot이면 현재 Save23의 선택형 반복 대화 구조가 표현할 수 있다. 기존 테스트/진행 중 저장의 TryRestore는 반드시 검산한다. 정의 필드나 provenance를 새로 저장해야 한다고 결정되면 버전·마이그레이션 검토를 별도 진행하며, 이 인계문서만으로 Save23 유지/변경을 최종 확정하지 않는다.

순서상 **첫 제작 산출물은 A1건의 production 적격성/반복/완료 계약과 읽기 가능한 연결 diff**다. 그 계약과 실제 선택을 시험한 뒤 동일한 원리를 다른 원고에 넓힌다.

## 7. 필요한 파일과 바꾸지 않을 파일

| 파일/역할 | 후속 v21 작업 예상 |
|---|---|
| `Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs` |한 건의 production 로드·복원 우선순위·선택형 생산 후보 시작을 연결. 기존 active restore를 후보 선택보다 우선하는 순서는 보존 |
| 생산 연결 목록/적격성 제공자 |필요하면 작은 새 resolver/정의표를 만든다. 현재 RuntimeRoutineDialogueLibrary가 이미 있다고 가정하지 않음. 파일명은 실제 설계 시 정하며 이 문서에서 신규ID를 채택하지 않음 |
| `Runtime/RoutineDialogueSession.cs` |가능하면 기존 CanBegin/Choose/Complete/Restore를 재사용. 상황 provenance 계약을 바꿔야 할 때만 좁게 검토 |
| `Core/RoutineDialogueDefinition.cs`, `State/RoutineDialogueState.cs` |기존 ordinary 선택 없음/저장 보호를 임의 완화하지 않음. payload 의미 변화가 필요한지 검토 대상으로만 둠 |
| `Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.json` |원문·선택·ID·기존metadata의 역사적 test 맥락을 보존. 원문 수정은 문제 해결의 필수 작업이 아님 |
| `Debug/HalfMonthPlanPlayTest.AuthoredDialogue.cs`, `Resources/DialogueSequences` |기존 routine:scene:node:lines:index 편집키와 사용자 override를 보존. 새 manuscript를 임의 재생성하지 않음. 이번 A키 검색에서는 기존 override가 발견되지 않았으나 후속 시작 시 다시 확인 |
| `Runtime/TrustQuestService.cs`, `State/TrustQuestState.cs` |기존 예정 교류+4 영수증/ACK를 그대로 사용. 새 지급 경로·새 의뢰 정의를 만들지 않음 |
| `HalfMonthPlanPlayTest.VisitGreeting.cs`, `Resources/VisitGreetings/BARUCH-CTX3.json` |반달3번째 이후 안내와 일반 대화 우선순위의 회귀만 확인. 원고는 ‘추가 친밀 없음’인데 기존 greeting 완료 경로가+4를 부를 수 있다는 별도 미검증 소스 불일치는 이1건으로 섞어 고치지 않음 |
| 씬 flags/성장/경제/C01/전투/원고 전문 |변경하지 않음 |

## 8. 완료+4와 기억/저장의 정확한 연결

`RoutineDialogueSession.TryComplete`는 마지막 End의 마지막 줄까지 도달하고 실제 선택ID가 있어야 성공한다. 도입·선택 버튼 클릭·반응 첫 줄·상점 닫기만으로+4를 지급하지 않는다.

상호작용 인덱스는 기존 `반달offset×4+slot`이다. 친밀 source는 `VISIT:<offset>:<slot>:ACT_VISIT_SCRIBE:<sceneId>`다. `TryRecordScheduledAffinity`와 `RoutineDialogue.Commit`이 한 완료에 적용되고 호스트가 ROUTINE_DIALOGUE_COMPLETED로 저장한다. 완료 영수증은 장면ID/버전·소유 반달/slot·선택ID·opening mode·상황 snapshot을 보존한다. 새 Memory global tag는 만들지 않는다.

같은 소유 활동에서 완료/마지막 입력/재개를 반복해도+4와 완료 기록은 한 번이어야 한다. 다른 반달의 새 적격 방문은 별도 occurrence이므로 repeatable 정책이 허용하면 기존 공통+4를 적용한다. 친밀100에서는 실제 증가량0이며 증가 공지도 만들지 않는 기존 원장을 유지한다.

## 9. 최소 대표 검증

| 검증 | 구체적인 통과 조건 |
|---|---|
| 원문 보존 |A의 scene/node/choiceID, 본문/선택3개·분기/공통 종료가 기존과 동일. 제작에 필요한 메타 연결만 차이로 남음 |
| 실제 재방문1회 |정상 첫 대화 완료·Stage0·새 반달 첫 방문에서 A가 자동으로 선택됨. 테스트 상황 선택창·flags 없이 실제 선택 팝업과 해당 한 반응만 표시 |
| 세 선택의 기능 경로 |3개 선택 각각 자기 REPLY로 가고 공통 CLOSE로 합류. 한 사람 한 대사·나레이션 단독 표시의 기존 규칙 유지. 이 좁은 fixture 검수는 자연24활동3회와 구분 |
| 실제 친밀+4 |예컨대 v20 A의4월전반 완료 genuine 상태를 별도 QA namespace에 복제해 실제4월후반 방문을 진행. 방문 직전 바룩10→대화 완료14→뒤 근무16, 반달 종료 기대16을 확인. 기존 A의 실제12를 직접 수정하지 않음 |
| 완료 전 지급0 |선택 후·반응 중 재시작해도 완료 전 친밀/완료기록/토스트가 먼저 생성되지 않음 |
| 완료 후 재개 |마지막 확인 직후/친밀공지 중 재시작. 동일 선택·장면·완료 영수증1개·친밀+4 한 번·ACK 저장 뒤 다음 활동1회. 저장 실패는 입력 차단/재시도 정책 유지 |
| 적격성 거절 |첫 대화 없음/다른NPC·활동·slot/Stage불일치/부재기록/미완료 다른 active 대화/해당 반달ordinal2에는 A를 억지 선택하지 않음 |
| 다음 반달 반복 |확정한 반복 정책대로. 현 A 데이터를 유지한다면 새 반달의 첫 적격 방문에서 같은A 재사용 가능, 같은 owner 중복은 거절. 둘째 방문 Micro를 이번에 자동 승격하지 않음 |
|30친밀 경계 |바룩 친밀30에 이르러도 없는 바룩 의뢰를 발행하지 않음. 기존 가이오/후람/이드로 등록 의뢰의 도착 회귀는 별도 좁은 fixture로 확인 |
| 구 저장 호환 |진행 중 첫 방문, 기존 explicit-situation A active/완료, 일반 가이오 ordinary 방문의 복원·선택ID·situational snapshot 의미가 변하지 않음. 보존/직렬화 전후 대조 |

실제 전체 생활24칸을 새로 진행하지 않고 genuine 사본으로 파생 재검수했다면 그 출처와 범위를 명시한다. 테스트 상태를 준비한 기능 검사, 실제 포인터 입력, 저장 원장 검산을 분리한다. 기존 v20 기대값과 실패 증거는 수정하지 않는다.

## 10. 현재 상태와 종료 기준

**이 인계 준비 완료 / 바룩 생산 연결0%.** v20 종료 작업은 현재 회복 토스트 최종 검수·보존·설정 복원·인계 정리다. 바룩 구현은 후속 v21의 별도 제작 범위로 둔다.

v21 첫 단위의 완료 기준은 A1건의 실제 생산 방문·선택·완료+4·토스트·재개가 좁은 검수로 연결되고, 원문/기존ID/다른NPC/저장 계약이 보존됐다는 검토 가능한 diff와 증거다. 그 다음에 Stage0 나머지 원고, 다른NPC 일반 재방문과 E 첫해·5년 검증 순서를 결정한다.
