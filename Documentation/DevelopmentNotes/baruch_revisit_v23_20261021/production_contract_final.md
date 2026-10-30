# v23 바룩 A 생산 연결 — 최종 조건 계약

2026-10-21. root가 선택한 source provenance 확장안을 반영한 읽기 명세다. 생산 구현·검수 완료 문서가 아니다. 기존 원고/ID 변경0, 생산·clone·사용자저장 접근/조작0.

## 채택 범위

- 원고1건: BARUCH-S0A / 날짜도 한 줄 / Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.
- scene DLG_SCRIBE_STAGE0_ROUTINE_A, contentVersion1, NPC_SCRIBE, ACT_VISIT_SCRIBE, requiredStage0.
- 기존 원문16문자열·기존10개ID·선택3개·graph·원본JSON의 test metadata는 보존한다. 생산 채택은 별도 좁은 경로/운영코드로 표현한다.
- ordinaryRevisit=false, choiceFree=false, repeatable=true, avoidImmediateRepeat=false, requiredVisitOrdinal1을 유지한다. 기존 ordinary 계약과 전체67시험flag는 바꾸지 않는다.

## 생산 적격성

1. 저장된 진행 중 active는 먼저 복원하며 후보 선택으로 덮지 않는다.
2. 현재확정 실제 ACT_VISIT_SCRIBE 영수증이 소유한 half/slot/NPC와 일치하고 일반 대화 가능한 문맥이다.
3. 관계 Stage가 정확히0이다. 친밀을 올렸다는 이유로 Stage나 신뢰를 추정하지 않는다.
4. HistoryKnown이고 실제 완료 DLG_SCRIBE_FIRST_VISIT이 같은NPC의 비반복 첫대화 기록으로 존재한다. 첫대화의 특정 선택은 요구하지 않는다.
5. RoutineVisitFacts.DialogueVisitOrdinal==1이다. 저장된 실제 부재를 제외한 대화가능 방문시도 서수이며 완료횟수와 다르다.
6. RoutineVisitFacts.CanMeetUnderCurrentPolicy가 true다. 실제 저장 부재면 false로 거절한다. NpcPresent=null을 과거 참석 증거로 만들지 않는다.
7. 이 조건하에 이번 방문의 승인된 짧은 연출을 선택한다. 날씨·긴급업무·추정기억·기타 세계사실을 새로 만들어 조건을 통과시키지 않는다.

현재선택·시작권한은 기존 Session.CanBeginWithSituation/TryBeginWithSituation가 다시 검증한다. 생산 resolver는 일반 API 검증을 완화하거나 정의를 고쳐 통과시키지 않는다.

## snapshot provenance — root 선택 계약

RoutineDialogueSituation에 optional serialized int selectionSource를 추가한다.

| 값 | explicitlySelectedForTest | 의미/허용 |
|---|---|---|
|0 또는 구기록 필드없음|true|기존 legacy 시험상황 snapshot. 기존 생성자/구 저장의 의미 보존|
|1|false|v23 승인생산방문 snapshot. A의 정확한 scene+contentVersion1과 좁은 생산적격성검사를 통과한 factory만 생성|

다른 정수, source0+testfalse, source1+testtrue는 무효다. production source1을 A외의 scene/version에 붙여 시험 원고 전체를 생산 승격하지 않는다. 기존 scene/version/원문 SituationText 일치 검증과 owner·선행·서수·선택/완료 검증은 그대로다.

IsValidFor뿐 아니라 Copy/SameAs/active→completion Commit/복원/저장 검증에서도 selectionSource를 보존·비교해야 한다. 기존 Copy가 생성자로 다시 만들면서 source0을 기본으로 쓰면 production source1이 사라질 수 있으므로 특히 검산한다. 같은 source1 대화의 원고복사/재개가 legacy 시험으로 바뀌거나 반대로 구시험이 생산으로 바뀌면 안 된다.

SaveVersion23은 유지하고 genuinely old 상황기록에 selectionSource가 없으면0으로 읽는다. 이 호환은 신규Reader가 구기록을 읽는 방향이다. production source1은 explicitlySelectedForTest=false이므로 구Reader의 IsValidFor가 거절한다. 따라서 이 새 생산대화를 저장한 회차는 이전 실행본으로 다운그레이드해 이어할 수 없다는 한계를 보고한다. SaveVersion번호가 같다는 이유로 양방향호환을 주장하지 않는다.

## 반복/완료/보상

첫대화를 이번반달 첫가능방문에서 마치면 ordinal1은 그방문이 사용하므로 같은반달 두번째에는 A를 열지 않는다. 다음반달 Stage0의 첫가능방문에는 A 반복을 허용한다. A완료 owner가 같은half/slot/activity이면 다시 시작하지 않는다. Stage1 이후나 ordinal2의 나머지 재방문을 이1건이 모두 채우는 것은 아니다.

기존 TryComplete가 interactionIndex와 VISIT source로 기록하는 친밀+4만 한 번 적용한다(100상한). 별도방문친밀·신뢰·Stage·XP·Gold·직업/성향·카드·의뢰·새활동수락을 추가하지 않는다. 세선택의 branchID와 공통Close는 유지한다. 선택/줄/완료를 기존저장하고 친밀toast ACK후 다음활동으로 간다. 실패저장은 입력을 막고 재시도하며 같은 완료를 재실행해 중복지급하지 않는다. v20에서이미지나간 대화없음 방문은 소급보정하지 않는다.

## 실제 첫대화 자료와 사용자 편집 원고 현황

현재 Resources/RoutineDialogues/BaruchFirstVisit.json은 DLG_SCRIBE_FIRST_VISIT / 잉크가 마르는 동안 / contentVersion1 / Stage0 / 비반복이다. metadata는 OWNER_APPROVED_CONTENT_LOCK_20260930, productionEnabled=true이며 기존 첫방문 IDaddendum을 참조한다. 승인 연결표 BARUCH-F의85쪽 원문에 현재17개 발화·선택 문자열이 모두 존재하고 불일치는0이었다. 이는 문자열대조이며 실행완료를 뜻하지 않는다.

현재 Resources/DialogueSequences의350개 에셋을 targetKey로 조사했다. 바룩 첫대화와 A에 대한 직접targetKey는0, CoreSequenceAliases를 경유하는 바룩연결도0이다. 이 두JSON의GUID를 source로 참조하는 .asset도0이었다. 기존 다른350개 에셋은 수정하지 않았다. 따라서 확인한 디스크 자료에서는 이번 두원고를 덮는 별도 사용자 편집 연출에셋을 찾지 못했다. 사용자미저장 Inspector변경이나 과거편집의도를 조사/추정한 것은 아니다.

첫방문JSON SHA e51313869dbdc454580404b6f0485ec0506dea5523bdaaa2d01f3fd506958163.
A JSON SHA cb02c7690a9aaaef6b8992b2a32faef16f3cc2580c3610681d6764343ac8b7ae.
근거: first_visit_and_override_inventory.json / baruch_source_comparison.json.

## 종료 판정 경계

세선택별완료+4once, 실제첫대화미완료/Stage1/부재/ordinal2거절, 다음반달반복, 선택전후·Close·미ACK·ACK후재개, source0구기록보존/source1복사·저장·복원/잘못된조합거절, ordinary가이오회귀를 따로 확인한다. 실제포인터·API fixture·자연생활을 구분해 보고하고 전체NPC재방문완료로 확대하지 않는다.
