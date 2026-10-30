# v23 바룩 A1건 생산 적격성·반복 정책 검토

2026-10-21 읽기 검토. 생산/clone 수정, 사용자·QA 저장/Editor/IPC 접근0. 현행 v22 후 소스와 v20 next_baruch_connection.md를 읽고 연결 조건을 좁혔다. 구현·실제 플레이 검증 결과가 아니다.

## 1. 원문과 ID 대조

BARUCH-S0A / 「날짜도 한 줄」의 현재 JSON SHA256은 `cb02c7690a9aaaef6b8992b2a32faef16f3cc2580c3610681d6764343ac8b7ae`다. Tools 장면별_연결표의 승인 원문(sourceTextSha256 e8be6d39840a38aaf91fb3e8292691c758d98732410771c3fb6715aecd6991e2, 승인쪽602, 원문86쪽)과 발화·선택16문자열을 순서대로 대조해16/16 정확 일치했다. JSON metadata의 원문 hash도 일치한다.

- 기존 scene1+node6+choice3=10개ID는 NPC13-STAGE0-STABLE-ID-ADDENDUM의 BARUCH-S0A10개와 정확히 일치했다.
- 본문13개 발화/나레이션과 선택3개, 선택 이후 PLAYER의 원문 반복·바룩 답변·공통종료를 모두 보존한다.
- 원문 승인/ID 채택은 확인했지만 옛 연결표의 runtimeReady=false는 당시 생산 미연결 이력이다. 이 정보를 생산 적격성 구현이 이미 끝났다는 뜻으로 바꾸지 않는다.
- 비교 근거는 `baruch_source_comparison.json`, 전문 읽기 사본은 `바룩_A_원고_대조사본.txt`에 있다. 원고 파일을 수정하지 않았다.

## 2. 권장 생산 적격성 — 모두 충족

| 항목 | 실제 근거와 판정 |
|---|---|
| 대상 |scene=DLG_SCRIBE_STAGE0_ROUTINE_A, npc=NPC_SCRIBE, activity=ACT_VISIT_SCRIBE만 생산 채택 |
| 활동 소유 |RunState의 현재 halfMonth/slot, 방금 확정된 실제 방문 영수증과 NPC·activity가 일치. slot=Settlement.NextSlotIndex−1. 방문 없이 친밀 숫자만 올려 후보를 열지 않음 |
| 활성대화 우선 |저장된 동일 활동 active가 있으면 TryRestore부터. 다른 활동 미완료 대화는 기존처럼 차단. 새 후보로 덮지 않음 |
| 관계 |현재 RelationStates.GetStageOrDefault(NPC_SCRIBE)==0. SupportsStage 범위를 넓히거나 친밀30을 Stage1로 해석하지 않음 |
| 첫 대화 |실제 완료 DLG_SCRIBE_FIRST_VISIT이 존재하고 같은 NPC·비반복 장면이며 HistoryKnown. HasFirstGeneralConversation의 넓은 bool만으로 정확한 선행scene을 대체하지 않음 |
| 서수 |현재 반달 DialogueVisitOrdinal==1. CountAttempts에서 저장된 실제 부재를 뺀 ‘대화가능 방문 시도’ 서수다. 완료 대화 수와 다름 |
| 현재 만남 정책 |RoutineVisitFacts.CanMeetUnderCurrentPolicy가 true. 저장된 부재가 있으면 false라 차단. NpcPresent=null을 실제 참석확정의 증거로 기록하지 않음 |
| 상황 범위 |선택된 이번 방문 안에서 바룩이 날짜를 적는 승인 연출을 시작함. 실제 알려지지 않은 날씨·긴급업무·과거기억을 새로 만들어 충족시키지 않음 |
| 공통문맥 |현재 일반방문 문맥, Core/온보딩/회복·저장실패 등 기존 차단을 지킴. 새 테스트world profile이나 시험용 명시상황 선택 UI를 열지 않음 |

출처: RoutineVisitFacts.cs29~51/64~88, RoutineDialogueSession.CheckContext272~289/CheckSituation224~255. TryBeginWithSituation가 실제 선행장면·서수·단계·owner를 다시 검증하는 권한자로 남는다. resolver의 bool만 믿고 session 검증을 완화하지 않는다.

원문의 ‘실제 장소·업무 상태’에 대해 현재 시스템이 제공하는 것은 해당 방문 영수증과 부재 기록, 소유자가 승인한 일반방문 가능 정책이다. NpcNotUrgent와 WeatherMatchesScene은 현재 null이다. 둘을 실제 시뮬레이션에서 확인한 true로 만들거나 기록하면 안 된다. A에는 별도 날씨·특수 업무 사건이 없으므로, 기존 CanMeetUnderCurrentPolicy 하의 짧은 승인 연출이라는 운영 정책으로 한정해 시작하는 것이 최소안이다. 더 강한 실제 세계 조건을 충족했다고 주장하지 않는다.

## 3. 반복 정책

원고의 repeatable=true / ordinaryRevisit=false / choiceFree=false / avoidImmediateRepeat=false / requiredVisitOrdinal=1 / allowHigherStages=false를 유지한다.

- 실제 첫 대화를 이번 반달 첫 가능 방문에서 마쳤다면 같은 반달 두 번째 가능 방문은 ordinal2이므로 A를 열지 않는다.
- 다음 반달 Stage0의 첫 가능 방문에서 A를 다시 사용할 수 있다. 다른 반달에도 같은 A가 반복될 수 있다는 뜻이며 이를 한 번만 보는 장면으로 몰래 바꾸지 않는다.
- 해당 반달 첫 시도가 저장된 부재라면 그 시도는 DialogueVisitOrdinal에서 빠진다. 다음 실제 가능 방문이 ordinal1이 될 수 있다.
- 같은 활동 owner(half/slot/activity) 완료는 이미 있으면 다시 시작하지 않는다. 완료 장면 자체를 전체 회차에서 한 번만 제한하는 규칙과 구분한다.
- 이 A1건을 연결해도 ordinal2나 Stage1 이후의 모든 바룩 재방문이 채워지는 것은 아니다. 다음 제작 범위다.

## 4. 로드·snapshot·저장 계약

현재 ordinaryRevisit는 반복·선택없음·상황없음·서수0을 요구한다(RoutineDialogueDefinition86~94, State ordinary 검증). A를 ordinary=true 또는 choiceFree=true로 바꾸는 방식은 금지한다. 기존3선택과 저장 ChoiceId를 그대로 둔다.

생산 로드는 `Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A` 한 경로의 좁은 채택목록으로 처리한다. enableRoutineSituationTest/enableNpc13SituationTest/enableRoutineAutomaticTest를 켜거나67건 LoadAll을 열지 않는다. 검수flag와 좁은 생산목록이 동시에 켜진 경우 같은 TextAsset 경로/객체는 한 번만 읽고, 다른 원문이 같은sceneId를 주장하면 기존 중복 실패를 유지하는 편이 안전하다.

RoutineDialogueSituation에는 `explicitlySelectedForTest`라는 기존 직렬화 bool이 있고 IsValidFor가 true를 요구한다(State230~245). 현재 생성자를 생산에서 무심코 호출하고 ‘실제 시험 세계를 확인했다’고 해석하면 안 된다. 최소 구현은 생산1건의 실제 적격성 검사가 끝난 뒤 호출하는 명시적인 승인방문 factory/adapter와 운영정책을 두는 것이다. 이 경우 기존 wire필드의 역사적인 이름과 저장 payload는 보존하되, 해당 snapshot이 바룩의 승인된 현지 연출을 선택한 근거이며 날씨·긴급업무·역사적 참석 사실이 아니라는 한계를 기록한다. 기존 시험 snapshot을 새 세계 사실로 소급 승격하지 않는다. origin을 저장에서 구분하지 않는다면 이를 구분할 수 있다고 보고하지 않는다. 이 문서는 저장 필드 변경이나 의미 확장을 확정하지 않으며 root가 최종 계약을 정한다.

TryBeginWithSituation→기존 graph/3선택→TryComplete→QueueRoutineDialogueExit→공통친밀toast/ACK→다음활동을 재사용한다. active restore는 현재 저장된 scene/version/choice/situation/owner를 먼저 검증한다. 선택·한 줄 진행·완료마다 기존 SaveLifeProgress를 호출하고 실패 시 기존 입력 차단/재시도 정책을 따른다. 과거에 ‘대화 없음’으로 지나간 v20 방문에 완료나 친밀4를 소급하지 않는다.

## 5. 친밀·보상

RoutineDialogueSession.TryComplete138~173은 한 실제 활동의 interactionIndex=half×slotCount+slot과 `VISIT:<half>:<slot>:<activity>:<scene>` source로 기존 공통 친밀+4를 기록한다. 같은 Progress 완료명령은 기존 완료 영수증을 검산하고 새 보상을 지급하지 않는다. 같은 활동 owner의 다른 중복 대화도 차단한다.

별도 방문 완료 친밀이나 +1을 덧붙이지 않는다. 원문 metadata의 ‘No new relation effects’는 새 장면 전용 관계효과가 없다는 뜻으로, 이번 연결에서 기존 정상 대화 완료+4만 유지하는 운영 계약을 명시한다. 신뢰/Stage/직업/MBTI/XP/Gold/카드/의뢰 보상은 추가하지 않는다. 친밀100에서는 상한으로 실제증가0이며 상승토스트 대기로 정지하지 않도록 기존 동작을 검수한다. 세 번째 선택은 개인 기록 활동·일하기·수업·물품을 자동 수락한 것이 아니다.

## 6. 좁은 검수 권고

1. 실제 첫 대화 미완료/HistoryUnknown/다른NPC 선행/Stage1/저장된부재/ordinal2는 생산 후보를 만들지 않는다. 첫 대화 경로는 그대로다.
2. 실제 첫 대화 완료 후 다음 반달 첫 방문에서 테스트flag없이 A 자동 선택. 원문·선택3개·각Reply·공통Close 모두 정확한ID로 표시.
3. 세 선택 각각의 완료를 따로 확인해 친밀+4 한 번, 다른 보상0, 같은 완료명령·버튼중복+저장재개에 추가증가0.
4. 선택 전·선택 후답변·마지막나레이션·완료후미ACK·ACK후다음활동에서 재개. active우선복원, branch/ChoiceId/snapshot·공통토스트·달력 보존.
5. 같은 반달 두 번째 방문은 A아님, 다음 반달 첫 방문은 원고repeatable 규칙대로 재사용. 저장된 부재 후의 ordinal도 실제자료로 확인.
6. 기존 가이오 ordinary의 choiceFree 계약과 구 explicit-test A active/완료 저장은 불변. 로드경로 중복 허용은 같은 원문만이며 다른scene 충돌은 계속 거절.

검수fixture/API/실제포인터/자연생활 경로를 나누어 보고한다. 이 읽기 작업은 어느 항목도 실행통과로 표시하지 않는다.
