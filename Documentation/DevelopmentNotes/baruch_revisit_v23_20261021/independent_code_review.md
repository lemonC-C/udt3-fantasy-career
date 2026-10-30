# v23 생산4파일 독립 정적 리뷰

2026-10-21. baseline/production_scripts의4원문과 현 생산4파일을 diff 비교했다. 생산/clone/Editor/사용자·QA 저장 조작0. 코드 실행·컴파일·API실행·화면 통과 판정이 아니다.

## 발견1 — 시험 모드에서 생산 A가 기존 상황 선택을 선점함

심각도: 기존 검수 도구의 기능 회귀. 테스트flag를 끈 일반 생산 흐름의 차단 결함으로 보고하지 않는다.

HalfMonthPlanPlayTest.RoutineDialogue.cs의 새 TrySelectProductionRevisit 호출이 시험flag와 무관하게 ordinary 뒤·explicit 시험후보 수집보다 먼저 실행된다. 바룩 Stage0/실제첫대화완료/ordinal1에서 생산 A/source1을 시작한 뒤 반환하므로 기존 명시상황 시험의 A/B/C/D 후보를 표시하지 않는다.

Npc13SituationPlayTest.unity290~291은 enableRoutineSituationTest=1, enableNpc13SituationTest=1이다. Npc13Stage0PlayModeAudit89~99는 IsAwaitingRoutineSituation&&SituationCandidates.Count==4&&RoutineDialogue==null을 요구하고 실제 ChooseRoutineSituation으로 지정 장면을 선택한다. 새 우선순위는 바룩의 B/C/D 및 source0 UI 시작을 막는다. NpcAutomaticPlayModeAudit90은 confirmed된 특정 장면 자동 선택을 요구하므로 이 시험에서도 production A가 선점할 수 있다.

권장 최소수정: 신규 생산 자동선택에만 명시 수동/자동 시험 모드 제외 조건을 둔다. active복원 우선, A단일 리소스로드, sameasset dedup, 기존 explicit-test source0 경로와 production source1 계약은 유지한다. 전체flag를 제거하거나 시험 기대값을 production A로 바꿔 통과시키지 않는다. root에 즉시 전달했으며 이 리뷰에서 수정하지 않았다.

## 그 외 확인한 범위

- source0은 explicitlySelectedForTest=true, source1은 false+정확한 A/version1만 유효하다. 알 수 없는 source와 잘못된 조합은 IsValidFor에서 거절된다. 구 필드누락은 int기본0으로 기존 source0 의미를 유지한다.
- HasPayload에 source를 포함했고 Copy와 SameAs가 selectionSource를 보존·비교한다. Progress 생성/Completion Commit가 Copy를 사용하므로 원장으로 넘어가며 source1이0으로 바뀌는 경로는 보이지 않는다.
- source1 TryRestore는 기존 owner/version/choice/상황문구 일치 검증에 더해 승인된 단일definition과 HistoryKnown을 확인한다. 일반 미완료/완료 복원 보호와 기존 ordinary/choiceFree 계약을 완화하지 않았다.
- selector는 실제 facts의 half/slot/NPC/activity/HistoryKnown/현재CanMeet 정책과 저장된 first evidence를 확인한다. 실제 ordinal·stage·owner·첫scene은 Session의 CanBeginWithSituation에서 다시 검증한다. facts가 오래된 경우에도 Session의 현재 저장된 부재/영수증·단계·서수 검증이 남아 있다.
- loader는 TextAsset instanceID로 동일 에셋만 한 번 로드한다. 다른 에셋이 같은sceneId를 갖는 경우 기존 scenes 중복 실패를 유지한다. 파일내용이 같다는 이유로 다른에셋까지 조용히 허용하지 않는다.
- 활성 대화 복원은 새 생산선택보다 앞이며 첫 대화 미완료면 생산 A는 선행조건에 걸려 기존 첫방문 경로를 유지한다. +4 TryComplete/선택저장/완료저장/Exit/친밀ACK는 기존 경로를 재사용하며 새 별도보상을 추가하지 않았다.
- 기존 원문JSON을 바꾸거나 전체67개 시험원고를 항상 로드하는 변경은 없다. A만 별도 지정했다. 기존 시험flags가 켜질 때의 로드 범위는 원래대로다.

## 범위·보류

세 선택 실제포인터, source0/1 직렬화재개·정상API거절, 중복완료+4once·친밀toastACK는 별도 실행검수가 필요하다. source1 저장은 구Reader가 거절하여 다운그레이드 불가라는 계약은 유지한다. 원문/에셋 보존 최종 판정은 전체preservation 검사의 결과를 참조한다. 기존 모든 NPC 재방문이나 ordinal2/Stage1 이후를 이1건으로 해결했다고 주장하지 않는다.

## 후속 — 시험모드 선점 보완 확인

root 수정 후 host의 생산 후보 선정 앞에 `!enableRoutineSituationTest && !enableRoutineAutomaticTest`가 추가된 것을 재확인했다. 따라서 이 새 생산 selector는 수동/자동 시험 모드에서 선점하지 않고 기존 source0 시험 선택 경로로 이어진다. 원래 발견 기록은 변경 이력으로 보존한다.

이것은 소스 보완 반영 확인이며 B/C/D 시험 화면·기존 자동선정·source0/1 저장 재개가 실제로 통과했다는 판정이 아니다. harness 실행검수 결과를 기다린다. A 단일scene/version1만 생산 연결한다는 범위는 유지되며 전체67상황·다른NPC·모든바룩재방문을 생산화했다는 주장은 추가되지 않았다. 이 후속에서는 지시한 host 조건만 읽고 추가 정적 검토를 반복하지 않았다.

후속 host SHA256: `d8ab740609b265bd634bb978764606a65a0e69805a77ef92ec01c1e6485c8c91`.
생산/clone/저장 조작0.
