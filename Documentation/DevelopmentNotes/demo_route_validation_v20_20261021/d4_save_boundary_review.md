# D4 — 저장·재개 경계 소스 점검

2026-10-21, 현재 생산 v19/Save23 소스만 읽었다. 원본/clone UI 실행, Editor 조작, IPC 명령 파일 쓰기, 사용자·QA 저장 경로 접근은 하지 않았다. 이 문서는 재개 검수 계획이며 새 재현 PASS 보고가 아니다. 코드·원고·규칙은 변경하지 않았다.

## 우선 판정 기준

- **디스크 재시작과 스크립트 리로드를 구분한다.** v19의 실제 리로드 검증은 전투 native view·여백·메뉴·geometry 경계를 검사한 자료다. 모든 대화 커서의 디스크 재개를 증명하지 않는다.
- 새 게임 A/B의 정상24활동 결과·프로필·실제 능력치가 기준이다. C01 BASIC/DEEP는 그 상태에서 실제 열리는 선택만 사용한다. 현재 C01 v3 에셋은 재주 BASIC16·DEEP28, 체력 BASIC16이며 DEEP는 BASIC의 실제 수행 영수증도 요구한다. 자연 경로에서 열리지 않으면 미도달로 남기고 능력·태그를 주입하지 않는다.
- 카드0/1은 전투 진입 직전의 **장착 수**다. 보유 카드 수나 한 번 선택해본 카드 수가 아니다. `CombatRunSnapshotBuilder`가 장착 카드의 저장 imprint로 전투 정의를 만들고 `RunCombatState.definitionJson`에 고정한다. 전투 중 보관함/능력/난수를 다시 읽어 바꾸는 계약이 아니다.
- 화면의 재등장·타자 처음부터·피격 연출 반복과 수치/영수증 중복을 구분한다. 시각 타이머는 대부분 저장 대상이 아니다.

## 핵심 경계10개

| 경계 | 소스가 보장/허용하는 범위 | 재개 전후 최소 관측 | 근거 |
|---|---|---|---|
| 1. 이드로 온보딩 중간 | `ChooseChiefOnboarding`과 중간 `AdvanceChiefOnboarding`에는 줄·선택별 저장이 없다. 완료 시 친밀 영수증·완료/분기 태그를 저장한다. 새 프로세스 재시작은 미완료 대화의 OPEN 재진입이 현재 한계다. ‘직전 한 줄부터 이어짐’으로 판정하지 않는다. | 완료 전/후 태그, NPC_CHIEF 친밀 영수증 수·친밀값. 중간 재시작 후 완료 전 친밀 선지급0, 최종 완료+1이 한 번인지. | `Debug/HalfMonthPlanPlayTest.ChiefOnboarding.cs:124–185`. 커서는 RunState에 없음. |
| 2. C01 책임·방법 선택 및 노드 내 대사 | 책임/방법 선택과 v3 노드 이동은 owner checkpoint로 저장한다. 표시 중 `lineIndex`는 CorePresentationView의 표시 커서여서 앱 재시작 시 현재 노드의 대사를 다시 볼 수 있다. 표시 줄이 반복돼도 선택·결과 작업을 다시 적용하면 안 된다. | CurrentEventId/CurrentNodeId, ActiveCoreEventState의 책임·방법, JobEvidence/Style 관측 수, 현재 콘텐츠 버전. 같은 노드 내부 첫 줄 재표시는 허용하되 영수증 증가0. | `Runtime/CoreEventRunner.cs:981–1058·1068–1180·972–976`, `UI/CorePresentationView.cs:207–227·249–257`. |
| 3. BASIC/DEEP 선택 직후와 실제 수행 확인 직후 | v3 gate 선택은 USE/SKIP 의도와 다음 노드를 저장한다. BASIC/DEEP 실제 수행·DONE/ACTION 태그와 깊이는 해당 노드의 마지막 표시 프레임을 확인한 뒤 별도 저장한다. 선택만으로 실제 수행 완료가 되면 안 된다. | 노드, DECISION_*_USE/SKIP, DONE_*, ACTION_*, StatDepthReached/StatIdUsed. 선택 직후 재개와 실제 수행 확인 후 재개를 각각 비교. | `CoreEventRunner.cs:46–55·1222–1246`, `Runtime/C01SequentialContent.cs:76–85·99–120`; 최종 표시 확인은 `CorePresentationView.Sequential.cs:63–68`. |
| 4. C01 완료→생활 복귀→전투 생성/입장 문구 ACK | EventMemory와 CompletedEvents가 쌍으로 완료되고 중복 커밋을 막는다. 복귀는 CORE_RETURNED, 전투 생성은 COMBAT_ENTERED, 입장 문구 확인은 별도 태그/저장이다. 입장 문구 ACK 전 재시작하면 문구를 다시 볼 수 있으나 전투 정의·보너스·카드는 바뀌면 안 된다. | 완료 기록 수·해당 event memory, LifeCoreVisitActive, CombatProgress 존재, definitionJson/SourceHalfMonth, 입장 문구 완료 태그. 중복 전투 생성 거절. | `Runtime/CoreCompletionCommitter.cs:40–96`, `Debug/LifeCorePlayTest.cs:263–280`, `UI/DemoCombatFlow.cs:59–68·111–136·225–236`, `State/RunState.cs:103–112`. |
| 5. 카드 선택→강화 예약→결정 전 | 카드 선택과 ‘이 기억으로 강화’는 pendingBoost 예약만 바꾸며 checkpoint가 없다. 재시작하면 미확정 카드/축 선택과 강화 예약이 사라져도 현재 계약상 오류가 아니다. 그 카드가 실제 사용된 것으로 저장돼서는 안 된다. | 장착 카드0/1, session.Cards, pendingBoost/SelectedAxis/SelectedCard, cardUsed·decisions 수. 결정 전 재개에서 사용 수0, 여유/기세 변화0. | `Debug/MemoryCombatPlayTest.FourMenus.cs:82–89`; 예약을 포함해 `ConfigureForRun→ConfigureForAudit`가 표시 선택을 재설정함. |
| 6. 실제 결정 직후·피격/게이지/결과 문구 중 | `CommitDecision`이 실제 axis/cardIndex 영수증을 만든 뒤 COMBAT_TURN으로 저장한다. `awaitingAdvance=true`인 저장은 같은 결과를 재생하고 표시 연출을 다시 보여줄 수 있다. 데미지·카드 소비를 다시 추가하면 안 된다. | turn/completedTurns, AwaitingAdvance, Decisions의 axis/cardIndex, cardUsed, 여유/기세·최종 receipt. 불일치 축의 순수 손실도 한 번만. | `MemoryCombatPlayTest.FourMenus.cs:90–104`, `UI/DemoCombatFlow.cs:193–197`, `State/RunCombatState.cs:51–88`. |
| 7. 턴 결과 종료 후 다음 턴 | 결과 연출이 끝나면 자동으로 `AdvanceTurnCore`가 다음 턴을 저장한다. D4가 추가 Next API를 호출해 두 턴을 진행시키면 안 된다. 저장된 AwaitingAdvance가 false면 재개도 다음 턴이고 이전 카드의 사용 상태는 유지한다. | turn/completedTurns/AwaitingAdvance, 카드 사용 상태, 여유/기세. 결과 직후 저장과 다음 턴 저장을 혼동하지 않음. | `MemoryCombatPlayTest.Motion.cs:60–74`, `MemoryCombatPlayTest.cs:172–179`, `RunCombatState.cs:60–68`. |
| 8. 7턴 종료→2초 검정 퇴장→EndingNarration | 7턴 전투는 일반 결과/달력 이동 대신 종료 fade callback 후 DirectDemoEnding=true·EndingNarration을 저장한다. fade 중 재시작하면 마지막 결과/퇴장 연출을 다시 볼 수 있다. EndingNarration 저장 후에는 전투 결정·보상·달력 전진을 다시 하지 않아야 한다. | completedTurns7, Phase, DirectDemoEnding, SourceHalfMonth와 현재 halfMonth(동일), decisions/cardUsed 불변. `DEMO_SEVEN_TURNS_ENDED` 저장 경계. | `MemoryCombatPlayTest.cs:176`, `MemoryCombatPlayTest.DemoExit.cs:11–23`, `DemoCombatFlow.cs:201–210`, `RunCombatState.cs:30–33·73–78`. |
| 9. EndingNarration→EndingThanks→Completed | 나레이션 확인은 COMBAT_AFTERMATH, 감사 문구5초+fade 뒤 Completed는 DEMO_ENDING_COMPLETED로 저장한다. 감사 문구의 경과 시간은 저장하지 않아 EndingThanks 재개 시5초를 다시 기다릴 수 있다. Completed 재개는 종료 동작일 뿐 새 결과 지급이 아니다. | Phase, DirectDemoEnding, halfMonth·플레이어·이벤트 기록 불변, QuitRequested. 화면 감사 문구·BGM·fade는 별도 렌더 증거. | `DemoCombatFlow.cs:98–108·245–249`, `RunCombatState.cs:138–143`, `Resources/Combat/DemoFlow.json`. |
| 10. 7턴 이전 기절 결과→공지→마르다→다음 반달 | 예컨대 실제6턴 기절이면 일반 결과 확인 후 FaintNotice, 그 확인 후 RecoveryDialogue로 저장한다. 마르다 줄 종료에서 친밀+1을 고유 COMBAT_RECOVERY:<blueprint>:<sourceHalfMonth> 영수증과 FamiliarityGranted로 한 번 기록하고 AdvanceCalendar로 넘어간다. 다음 반달 이동과 EndingNarration phase를 같은 생활 저장에 담는다. | completedTurns6은 그 경로의 관측값이며 공통 고정 규칙이 아님. Phase/RecoveryPage/FamiliarityGranted, NPC_INNKEEPER 친밀·고유 영수증 수, halfMonth=source+1, 실제 정산·건너뛴 칸 수. 공지·마르다 대사 중 재개해도 친밀/달력/임금/XP 중복0. | `DemoCombatFlow.cs:212–218·237–249`, `RunCombatState.cs:89–136`, `Debug/HalfMonthPlanPlayTest.Combat.cs:8–21`, `Runtime/HalfMonthXpProgression.cs:197–223`. |

현재 마르다 원고는1줄이며, `recoveryPage`가 저장된다. 줄을 읽는 도중의 글자 위치까지 저장하는 것은 아니다. 마지막 줄의 완료·친밀 기록·다음 단계가 같은 메모리 변경 뒤 저장되며 저장 실패 때는 입력을 차단한다. 강제 재시작 시험은 마지막 유효 디스크 경계로 돌아올 수 있으므로 저장 성공과 메모리 변경만을 구분한다.

## 기존 도구로 보이는 것 / 현재 빠진 것

현재 기준은 `testing/DemoRouteGuiControl.cs.txt`다. 실행 중 clone의 파일을 이 작업에서 조회하거나 바꾸지 않았다. 담당자가 도구를 별도 개선했다면 그 실제 버전/해시를 증거에 연결한다.

- **기존 도구로 확인 가능:** 실제 GUI 클릭·타자/페이지·화면/PNG·입력 차단, 현재 halfMonth/Gold/Fatigue/nextSlot, runId·seed·프로필, 전체 친밀 영수증 수·가이오 친밀, owned QA disk 해시·역직렬화 결과, `restart`로 같은 QA 실행을 다시 여는 조작. 자동화의 completed 응답은 클릭이 전달됐다는 뜻이며 게임 의미 PASS가 아니다.
- **기존 도구의 데모 전투 관측 공백:** `SummarizeCombatView:609`는 host.ExplorationCombatView만 조회한다. DemoCombatFlow.Battle은 수집하지 않아 `explorationCombat.available=false`가 데모 전투 오류를 뜻하지 않는다. combat session 타입에 필드는 있어도 실제 view를 찾지 못하면 값은 없다.
- **현 status에 없는 중요한 필드:** Core 현재 노드/콘텐츠 버전/선택/깊이/수행 태그·완료 기록 수, 카드 장착/보유/강화 예약, DemoCombatFlow.Phase/EntryNarrationPending/QuitRequested, RunCombatState.RecoveryPage/FamiliarityGranted/DirectDemoEnding/definitionJson/decisions, 마르다 친밀과 회복 고유 영수증. 이 불변을 정확히 판정하려면 담당자가 별도 합의한 **읽기 전용 계측** 또는 이미 승인된 실제 감사 도구의 동등한 증거가 필요하다. 이 작업은 계측을 추가하지 않았다.
- `Editor/C01SequentialDemoAudit.cs`는 owner 상태 복원 시 수행 영수증/작업 재적용이 없는지와 실제 정산→전투 진입의 직렬화 재생을 검사하는 기능 도구다. 비활성/메모리 fixture 조건을 쓰므로 자연 A/B24활동·렌더·전체 엔딩 재개 PASS로 확대하지 않는다.
- `Editor/MemoryCombatFourMenuRuleAudit.cs`·`MemoryCombatRuleAudit.cs`는 예약/카드 소비·규칙·결과를 검사한다. D4의 실제 표시/입력/프로세스 재개를 대신하지 않는다. v19 리로드 자료도 7턴 엔딩·마르다의 전체 디스크 재개 검증은 아니다.

## 최소 실제 D4 표본

1. 온보딩은 미완료 재시작1회로 OPEN 재진입·친밀 선지급0을 확인하고, 완료 이후에는 친밀 중복0을 확인한다. 이미 자연 A/B가 지나간 경계를 재현하려고 그 저장을 되감거나 복원 태그를 조작하지 않는다.
2. 실제 도달한 C01 BASIC/DEEP의 **선택 직후**와 **실제 수행 확인 후**를 분리한다. 둘을 같은 ‘능력 사용 완료’ checkpoint로 세지 않는다. 미도달 DEEP는 미검증으로 남긴다.
3. 카드1 경로는 예약 후 재시작1회(예약 복구를 요구하지 않음), 실제 결정 후 결과 중 재시작1회(사용·손실 한 번)를 우선한다. 카드0 경로는 카드 없는 정의가 그대로 재생되는지 본다.
4. 실제7턴 도달 경로는 fade 전후 또는 EndingNarration 재개로 전투 재생성과 달력 오진행이 없는지 확인한다. EndingThanks 재개는5초 타이머 재시작 허용을 명시한다.
5. 실제6턴 등 조기 기절 경로는 FaintNotice/RecoveryDialogue 중 한 곳, 마르다 마지막 줄 후 또는 달력 전진 후 한 곳을 잡아 친밀 고유 영수증1회·달력+1회만인지 확인한다. A/B에서 기절이 발생하지 않으면 그 경계는 별도 명시 fixture/기능 증거 또는 미검증으로 구분한다.

특히 **예약은 미저장, 결정은 저장 / C01 읽는 줄은 표시 커서, 수행은 별도 저장 / 7턴 직접 엔딩은 달력 이동0, 조기 기절은 회복 뒤 달력+1** 이 세 구분을 우선한다. 정상 경로 재개 검수와 저장 실패 주입 시험은 별도 범위로 기록한다.
