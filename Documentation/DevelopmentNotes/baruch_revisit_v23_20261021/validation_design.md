# v23 바룩 재방문 A 한 건 — 실제 검수 준비안

상태: 원본 소스 읽기 및 검수 설계. 구현 API 확정 전이며 새 Unity 실행·통과 결과가 아니다. 생산 소스·clone·Editor·원래 저장을 조작하지 않았다. 실행은 `new_content_ui_audit`만 담당한다.

## 검수 대상으로 고정할 내용

`DLG_SCRIBE_STAGE0_ROUTINE_A` / `NPC_SCRIBE` / `ACT_VISIT_SCRIBE` / 원제 「날짜도 한 줄」 한 건이다. 기존 Stage0·반달 첫 대화 가능한 방문 ordinal1·repeatable=true·선택1회/세 갈래·공통 종료를 보존한다. `ordinaryRevisit=false`, `choiceFree=false`를 그대로 둔다. 선택3이 일하기나 수업을 자동 수락하는 뜻이 되면 안 된다.

현재 원고는6노드·13줄이다. 읽은 원본 파일 SHA는 `cb02c7690a9aaaef6b8992b2a32faef16f3cc2580c3610681d6764343ac8b7ae`다. 기존 장면·노드·선택ID와 전체 graph를 `initial_source_oracle.json`에 구현 전 기대 기준으로 보존했다. 기존 생산17개 대화의 ID/파일 SHA와 관련6개 소스 SHA도 함께 기록했다. 이는 원고를 새로 작성한 자료가 아니다.

| 기존 선택ID 끝부분 | 그대로 보존할 문구 | 다음 노드 |
|---|---|---|
| OPTION_01 |나중에 찾을 때 도움이 되겠네요.|REPLY_01|
| OPTION_02 |날짜를 모르는 기록은 어떻게 해요?|REPLY_02|
| OPTION_03 |저도 오늘 본 일을 한 줄 적어보고 싶어요.|REPLY_03|

세 REPLY는 각각 기존 내용만 표시하고 동일 CLOSE로 합류해야 한다. 새 XP·Gold·Trust·직업/성향·카드·의뢰·globalTag를 추가하지 않는다. 정상 방문 대화 완료의 기존 공통 친밀+4는 유지하며, 보상은 선택 직후가 아니라 End의 마지막 줄 완료에서 발생해야 한다.

## 확인한 현재 제약

현재 `RoutineDialogueSession`은 실제 생활 활동 영수증과 cursor를 검증한다. 방문 영수증 자체를 ‘첫 대화를 이미 완료했다’는 기억으로 대신하지 않는다. S0A의 실제 선행은 동일 NPC의 비반복 `DLG_SCRIBE_FIRST_VISIT` 완료다. Stage와 해당 반달 ordinal도 검사한다.

기존 ordinary 계약은 선택이 없는 반복 대화에 한정된다. 기존 Definition/State의 ordinary 제약을 완화해서 S0A를 넣는 방법은 검수 목표와 맞지 않는다. 테스트 flags 전체를 켜거나 `RoutineAutomaticTestProfile`을 생활 세계 사실로 사용하는 것도 이 범위가 아니다.

**생산 provenance는 API 확정이 필요하다.** 현재 `RoutineDialogueSituation` 생성자는 `explicitlySelectedForTest=true`를 저장하며 IsValidFor도 이를 요구한다. 생산 자동 선정에서 이 생성자를 그대로 썼다는 것만으로 ‘실제 상황이 확인됨’을 주장하면 안 된다. `RoutineVisitFacts`의 NpcPresent는 부재 기록이 없으면 null, NpcNotUrgent/Weather는 항상 null이다. `CanMeetUnderCurrentPolicy`는 방문 허용 정책이며 존재·날씨·업무를 실제 측정했다는 증거가 아니다. 새 resolver/호출 경로는 무엇을 저장하고 어떤 기존 payload를 복원하는지 명확히 해야 한다. 옛 explicit S0A의 active/완료 payload 의미도 유지해야 한다.

## 가장 작은 실제 fixture

두 종류를 분리한다.

1. **기능 fixture**: 실제 catalog와 Current profile로 시작하고, 첫 바룩 대화를 기존 RoutineDialogueSession으로 끝까지 완료한다. 새 반달 첫 바룩 방문의 실제 XP/자원 영수증을 만든 뒤 생산 loader/selector/host가 S0A를 고르는지 검사한다. 세 선택 분기와 부정 경계는 이 소유권이 명확한 fixture를 사용한다. 완료 history·선택·affinity를 손으로 삽입해 자연 진행처럼 보고하지 않는다.
2. **genuine QA 파생 fixture**: operator가 N의 `baseline/qa_reference_catalog.json`에 보존한 A042의 방문 전 전체 RunState/status 원문을 출처 hash 확인 후 새 QA namespace로 복제한다. 실제4월후반 첫 방문 바룩10→S0A 완료14→뒤 근무16을 새 실행으로 대조한다. A043의 기존 실제12/기대16과 A049의 실제18/기대22는 과거 실패 증거로 보존하고 고치지 않는다. 이 파생 검수는 첫24활동을 새로 자연 플레이한 시험이 아니다.

호스트 시험은 실제 persistence를 켠 새 QA 파일을 사용한다. `persist=false`이면 SaveLifeProgress가 RunState의 달력 snapshot을 갱신하기 전에 반환하므로, 호스트와 저장된 반달이 일치했다고 잘못 판단하지 않는다. 첫 저장 전 target 부재를 확인하고 user 경로는 열지 않는다.

## 실행할 최소 그룹

| 그룹 | 필요한 증거 |
|---|---|
| 원문·ID 보존 |원본 SHA 및6노드/13줄/선택3/각 REPLY/CLOSE의 이름·화자·본문 exact. 원고 담당자 승인 없이 문장 교정도 하지 않음 |
| 생산 로드 |test flags0에서 A가 정확히1개. flags on에서도 같은 sceneId 중복0이며 다른 원고 중복 방어는 유지. 원래17개 정의와 다른 NPC 내용 불변 |
| 첫 대화 선행 |첫 대화 미완료, 선택만 함, 활동만 완료함, 알려진 초상화/태그만 있음은 모두 재방문 자격으로 대신하지 않음 |
| 실제 조건 |Stage0·실제 source half/slot/활동 영수증·NPC·ordinal1에서만 선정. 다른 NPC/활동/slot/Stage1/ordinal2/부재/미완료 다른 active 대화는 거절 |
| 세 분기 |세 ChoiceID 각각 원래 한 REPLY로만 이동, 다른 REPLY가 섞이지 않고 공통 End에 도착 |
| 완료 보상 |End 이전에는 친밀·완료원장·toast0. End 완료 후 기존+4 한 번, 같은 source/interactionIndex와 실제 완료선택을 기록 |
| 중복·ACK |마지막 입력·완료 API·저장 재개 반복에도 +4/완료1건. 공통 친밀 토스트 ACK 전 다음 활동이 자연스럽게 실행되는지 실제 소유 흐름을 검수 |
| 저장 경계 |OPEN / CHOICE 대기 / 선택한 REPLY / CLOSE 직전 / 완료·토스트 대기 / ACK 후 저장 재개. node/line/choice/opening/situation/정산 cursor를 보존 |
| 다음 반달 반복 |동일 owner 재개는 중복0, 다음 반달 첫 적격 방문은 기존 repeatable 정책으로 다시 A 사용 가능. Micro/나머지 A~D를 함께 승격하지 않음 |
| 저장 실패 |명시적인 소유 QA 실패 경로에서 완료·친밀·ACK·다음 활동 차단/재시도. 이전 원문 보존, 적용 snapshot 재저장으로 보상 중복0 |
| 구 저장 |진행 중 첫 대화, 기존 explicit S0A active/완료, 가이오 ordinary active/완료, genuine20/21/22/23의 의미·선택·provenance 보존 |
| 범위 불변 |Stage/Trust/XP/Gold/직업·성향/카드/의뢰/globalTag/세계 사실에 새 효과0. 바룩30에서도 미등록 바룩 의뢰 발행0 |

## 기존 감사의 재사용 한계

`RoutineDialogueAudit.Execute`는 현재 Save20을 기대하고 일부 친밀+1 전제 및 오래된 성장 resolver를 사용한다. `RoutineSituationAudit` 등도 기존 시험용 상황 선택을 직접 주입한다. 그대로 실행한 뒤 현재 생산 조건을 통과했다고 보고할 수 없다. graph 순회·stale 입력·선택 후 저장 복원·동일 owner 중복·새 반달 반복의 시험 구조만 참고하고, 기존 기대를 조용히 낮추거나 숫자를 바꾸어 원래 감사가 통과한 것처럼 만들지 않는다.

## 실제 화면과 API를 구분

API 기능 시험은 원고 graph와 저장/보상 계약을 확인한다. 실제 선택 팝업의 표시·타자·한 사람 한 대사·나레이션 단독·친밀620×60 토스트·클릭/자동ACK·저장 재시도 레이어는 native 검수다. Repaint/typewriter 영수증을 테스트에서 주입하면 이를 명시하고 화면을 실제 확인했다는 말은 하지 않는다. 현재 v23 native 실행0이다.

초기 도구 계약은 `BaruchRevisitV23Audit.plan.json`에 준비했다. 예정 제품은 `BaruchRevisitV2320261021`, exact clone·회사·EditMode guard, `Run()` bool 및 `LastReportPath`, 짧은 소유 QA persistent/V23/Guid8 출력이다. root의 생산 API 확정 후 실제 C# 소스를 작성하며 실행 담당자가 설치·실행한다.
