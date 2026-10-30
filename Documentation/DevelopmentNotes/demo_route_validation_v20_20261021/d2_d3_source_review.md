# D2 / D3 — 자연 육성 24활동과 데모 전투 독립 검산

기준일: 2026-10-21. 생산 소스·데이터 읽기와 별도 Python 정수 계산으로 작성했다. 실제 Unity 실행, clone 조작, 사용자 저장 열기·쓰기, 능력·태그·돈·난수 주입은 하지 않았다. 이 문서는 화면 플레이 PASS 보고서가 아니라, 실제 입력 검수의 기대값과 범위표다. 상위 및 작업 경로의 AGENTS.md 파일을 확인했고 별도 파일은 발견하지 못했다. 사용자 제공 지침을 따른다.

## 1. 실제 새 게임 기준

- `Scenes/GameFlow/04_InGame.unity`는 `requireChiefOnboarding: 1`, `startingGold: 0`, `enableVisitAbsenceTest: 0`이다. `HalfMonthPlanPlayTest.CreateInitialPlayer`는 이 실제 온보딩 회차에 Current를 바인딩한다. 기본 debug factory의 Legacy/60G를 새 게임 기준으로 사용하면 안 된다.
- Current는 `current_v17`, hash `a13ae74c7df413dd0cbb4ed6b9414140bdde78ca73ff701c1c6aecb8bbf0bf27`, 9능력 시작10, 다음 레벨 비용 `6 + floor((현재능력−10)/5)`다. 능력100 초과 XP는 Discard한다. 아래 두 경로는 상한과 무관하다.
- `LifeCalendar.asset`: 1225년 3월부터, 반달4칸. 실제 씬이 연결한 `LifeCoreSchedule_Full18.asset`의 C01은 첫해5월후반, 완료한 계획 뒤에 들어간다. 따라서 offset0~5, 6반달×4=24활동이다. 이드로 온보딩 방문은 이24칸과 별도이며 친밀+1만 한 번 기록한다.
- 첫 반달의 첫 두 칸은 사람먼저=방문→수련, 혼자준비=수련→방문이다. 첫 방문은 일자리 제공8명으로 제한된다. 바룩은 허용된 `ACT_VISIT_SCRIBE`이고, 실제 만남 완료 후 다음 반달부터 바룩 일하기가 열린다.
- 둘째 반달은 일하기0번칸→배우기1번칸이다. 실제 배우기 목록 진입 때 체험60G를 한 번 지급한다. 디도 기초체력 수업은 요구별0/추가 선행없음이다. 잠긴 다른 NPC 수업을 가정하지 않았다.
- 앞 두 칸 확정 잠금과 자유 두 칸 안내, 실제 입력·팝업 완료, 기억카드 가이드는 D1 실제 플레이로 검증해야 한다. 완료 태그를 직접 넣는 것은 이 경로의 증거가 아니다.

근거: `Scripts/Debug/HalfMonthPlanPlayTest.cs`, `.ChiefOnboarding.cs`, `.ChiefGuide.cs`, `.EconomyGuide.cs`; `Scripts/Runtime/ProgressionProfile.cs`, `StatGrowthCalculator.cs`, `ProgressionActivityRules.cs`; `Resources/Growth/ProgressionCurriculumV17.json`; `Data/System/LifeCalendar.asset`, `LifeCoreSchedule_Full18.asset`.

## 2. 두 대표 경로에서 사용하는 실제 활동

활동은 구매 없이 초기 해금된 수련, 정상 방문으로 열린 바룩 일하기, 별0 디도 수업만 사용한다. 방문 대화는 끝까지 완료하고 구매는 하지 않는다. 같은 NPC를 한 반달3회 방문하는 제한 사례를 피했다. 첫 가이드 바룩 방문과 이후 예정 방문에서는 NPC 부재용 테스트 옵션을 사용하지 않는다. 생산 일반 방문의 부재는 임의 난수로 생성되지 않는다.

| 기호 | 실제 activity ID / 표시 | Current XP | 기력 / 피로 / Gold | 친밀 |
|---|---|---|---|---|
| V | ACT_VISIT_SCRIBE / 도서관 바룩 방문 | 0 | −10 / +2 / 0 | 바룩+4, 실제 대화 완료 시 |
| I | ACT_VISIT_INNKEEPER / 여관 마르다 방문 | 0 | −10 / +2 / 0 | 마르다+4, 실제 대화 완료 시 |
| C | ACT_TRAIN_SELF_CRAFT_BASIC / 매듭·손기술 연습 | 재주8·창의4·관찰4 | −18 / +4 / 0 | 0 |
| S | ACT_TRAIN_SELF_STAMINA_BASIC / 맨몸 기초 단련 | 체력8·기민4·예측4 | −18 / +4 / 0 | 0 |
| A | ACT_TRAIN_SELF_AGILITY_BASIC / 발놀림·균형 연습 | 기민8·창의4·체력4 | −18 / +4 / 0 | 0 |
| W | ACT_WORK_SCRIBE_DOCUMENT_COPY / 문서 분류·필사 보조 | 지식10·관찰4 | −23 / +4 / +11G¹ | 바룩+2 |
| L | ACT_LEARN_INSTRUCTOR_STAMINA_BASIC / 기초 체력훈련 배우기 | 체력28·기민6·관찰6 | −24 / +6 / −60G | 디도+4 |
| R | ACT_REST_HOME / 집에서 푹 쉬기 | 0 | 0 / −50, 하한0 / 0 | 0 |

¹ 아래 경로의 모든 바룩 근무는 지급 직전 지식이20 미만이어서 첫해 기본임금11G다. 사람먼저 경로 마지막 근무 뒤에는 지식20이 되지만, 실제 자원 계산은 해당 슬롯 XP 지급 전 능력으로 임금을 계산한다. 마지막 임금을12G로 잡으면 잘못된 계산이다. 기력 예산은 반달 시작 피로에 의해100/90/80/70으로 고정하며, 같은 반달 중 휴식이 소비한 기력을 되돌려 주지는 않는다.

근거: `Data/System/ActivityPlanCatalog.asset`, `LifeResources_Prototype.asset`; `Runtime/ActivityResourceRules.cs`, `PlanXpSettlement.cs`; `Runtime/RoutineDialogueSession.cs:138`의 완료+4; `Debug/HalfMonthPlanPlayTest.cs`의 WORK+2/LEARN+4 기록. 일반 방문 대화의 선택은 completion tag를 남기지만 별도 XP·Gold 보상을 만들지 않는다.

## 3. A — 사람먼저, 생활·일·수련 균형 경로

| offset / 날짜 | 1→4 활동 | 시작 기력→지출→잔여 | 시작 피로→종료 | 종료 Gold | 누적 XP |
|---|---|---|---|---|---|
| 0 / 3월전반 | V → C → S → R | 100→46→54 | 0→0 | 0 | 32 |
| 1 / 3월후반 | W → L → C → R | 100→65→35 | 0→0 | 11 | 102 |
| 2 / 4월전반 | W → W → C → R | 100→64→36 | 0→0 | 33 | 146 |
| 3 / 4월후반 | V → W → S → R | 100→51→49 | 0→0 | 44 | 176 |
| 4 / 5월전반 | W → W → C → R | 100→64→36 | 0→0 | 66 | 220 |
| 5 / 5월후반 | I → W → A → R | 100→51→49 | 0→0 | 77 | 250 |

24칸 구성: 방문3, 일7, 배우기1, 수련7, 휴식6. Gold `0+체험60+7×11−수업60=77`. 모든 편성의 기력·Gold 선결제가 합법이다. 계획 확정 전 당일 방문으로 같은 반달 일을 새로 여는 가정은 없다.

| 능력 | 누적 지급 XP | C01 직전 능력 | 다음 레벨을 향한 잔여 XP |
|---|---|---|---|
| 체력 | 48 | 17 | 4 |
| 기민 | 22 | 13 | 4 |
| 재주 | 32 | 15 | 2 |
| 지식 | 70 | 20 | 5 |
| 관찰 | 50 | 17 | 6 |
| 예측 | 8 | 11 | 2 |
| 공감 | 0 | 10 | 0 |
| 통솔 | 0 | 10 | 0 |
| 창의 | 20 | 13 | 2 |

친밀: 이드로1, 바룩22(방문2×4+일7×2), 마르다4, 디도4, 다른 NPC0. 신뢰 의뢰의 친밀30에는 이르지 않으므로 의뢰 완료·별·수업 해금·추가 보상은 계산하지 않았다. 정상 C01 이름 교환은 가이오 친밀을 임의로 올리지 않는다.

C01 기대: B 수호자 선택에서 체력17이므로 `[체력16]` BASIC을 실제 육성으로 사용할 수 있다. A 재주 선택은15로 잠긴다. 10→16에는37XP가 필요하므로 이 경로 재주32XP는5XP 부족하다. 능력값만 강제16으로 지정한 기존 감사와 구별한다.

전투 환산: 실행 `(17+13+15)/30=1.5→2`, 통찰 `(20+17+11)/30=1.6→2`, 연결 `(10+10+13)/30=1.1→1`, 여유 `floor(126/9)=14`. 실행2는 반올림 경계값 자체를 검증한다.

## 4. B — 혼자준비, 매듭 집중 DEEP 자연 도달 경로

| offset / 날짜 | 1→4 활동 | 시작 기력→지출→잔여 | 시작 피로→종료 | 종료 Gold | 누적 XP |
|---|---|---|---|---|---|
| 0 / 3월전반 | C → V → C → C | 100→64→36 | 0→14 | 0 | 48 |
| 1 / 3월후반 | W → L → C → R | 100→65→35 | 14→0 | 11 | 118 |
| 2 / 4월전반 | C → C → C → C | 100→72→28 | 0→16 | 11 | 182 |
| 3 / 4월후반 | C → C → C → C | 100→72→28 | 16→32 | 11 | 246 |
| 4 / 5월전반 | C → C → C → C | 90→72→18 | 32→48 | 11 | 310 |
| 5 / 5월후반 | C → C → C → R | 90→54→36 | 48→10 | 11 | 358 |

24칸 구성: 수련19, 방문1, 일1, 배우기1, 휴식2. Gold `0+체험60+11−60=11`이다. 5월에는 피로 때문에 시작 기력이90이지만 필요한72/54를 충분히 지불한다. 마지막 휴식은 피로60에서10으로 내리며, 같은 반달 기력 잔여는36 그대로다.

| 능력 | 누적 지급 XP | C01 직전 능력 | 잔여 XP |
|---|---|---|---|
| 체력 | 28 | 14 | 4 |
| 기민 | 6 | 11 | 0 |
| 재주 | 152 | 30 | 2 |
| 지식 | 10 | 11 | 4 |
| 관찰 | 86 | 22 | 5 |
| 예측 | 0 | 10 | 0 |
| 공감 | 0 | 10 | 0 |
| 통솔 | 0 | 10 | 0 |
| 창의 | 76 | 21 | 3 |

친밀: 이드로1, 바룩6(방문4+일2), 디도4, 마르다0, 나머지0. 신뢰·의뢰 보상은 없다.

C01 기대: A 장인 선택에서 `[재주16]` 뒤 `[재주28]`을 둘 다 실제 육성으로 사용할 수 있다. 10→28 필요XP132, 지급152이므로 충분하다. 5월전반 끝에는 재주27/잔여5이며, 5월후반 첫 매듭에서28이 된다. B 체력14는 BASIC에 미달한다. 기존 C01의 분기·임계값·원고를 바꾸지 않았다.

전투 환산: 실행 `(14+11+30)/30→2`, 통찰 `(11+22+10)/30→1`, 연결 `(10+10+21)/30→1`, 여유 `floor(139/9)=15`.

## 5. 카드0/1장의 의미와 실제 검수 분기

`ReturnDay.json`: `CARD_PROLOGUE_RETURN_DAY`, 귀환의 날, 저장 imprint 실행2/통찰2/연결2. 프롤로그 완료 요청이 실제 생활 생성에 연결되어 소유1장을 지급한다. 소유0장으로 숫자를 강제 조작하는 경로를 정상 새 게임이라고 부르면 안 된다.

- 기억카드 가이드는 첫 편성 가이드가 끝난 뒤 실제 홈을 처음 표시하는 시점에 발동한다. 태그 이름 APRIL이 남아 있어도 4월로 고정된 규칙은 아니다.
- 가이드 중에는 카드 등록→저장이 필요하므로 완료 직후 장착1장이다.
- 가이드 완료 후 같은 메뉴에서 실제 클릭으로 해제하고 저장하면 소유1·장착0이 합법이다. 이 추가 입력을 기록한 분기에서만 0장 전투를 주장할 수 있다.
- 1장 경로는 장착 상태를 그대로 보존한다. 새 전투는 실제 장착 목록만 복사하고 소유함 전체를 가져오지 않는다. 카드 사용은 카드 소유·편성을 삭제하지 않는다.
- 전투 중 카드 선택·강화 연출은 해당 턴 대기 상태다. 실제 행동 결정을 확정할 때 cardIndex가 턴 영수증에 들어가며 한 번 사용된다. 강화만 누르고 아직 행동 미확정 상태에서 종료하면 선택 UI가 재개되지 않을 수 있지만, 소모하지 않은 카드가 소모된 것으로 복원되면 안 된다.

근거: `Debug/HalfMonthPlanPlayTest.MemoryCards.cs`, `Runtime/CombatRunSnapshotBuilder.cs`, `Debug/MemoryCombatPlayTest.FourMenus.cs:82–100`, `State/RunCombatState.cs:45–85`.

## 6. C01 완료와 전투의 정확한 계약

### 사건 완료

새 진입은 `C01ContentVersionResolver`로 `Resources/CoreEvents/C01_SequentialV3.asset`을 선택한다. 책임4종, J/P 두 방법, A 재주16/28 및 B 체력16 수동 사용 여부를 유지한다. 과거 v2의 S/N·T/F는 saved resolver로 보존한다.

v3 seed/asset의 결과 작업은 직업 증거, J/P 관찰, 수행/결과/이름·가이오 기억을 기록한다. XP·Gold·신뢰·기억카드 지급 작업은 없다. `C01SequentialDemoAudit.SettlementAndCombat`도 완료 전후 player 값 불변을 기대한다. 따라서 위 C01 직전 능력·Gold는 전투 스냅샷에도 그대로다. 사용자의 원고 생략·페이지 편집을 seed 원문으로 덮어쓰지 않았다.

`DemoCombatFlow.Update`는 C01완료, 완료기록의 동일 반달, 생활4칸 정산완료, 사건퇴장 완료 뒤에 한 번 전투를 만든다. 실제 전투 진입 나레이션 완료 태그와 전투 가이드0~4도 저장한다.

### 전투 규칙과 독립 계산

- 상대 위협5, 비공개 실제 분배3/1/1. 순서 실행·실행·통찰·실행·실행·연결·실행, 최대7턴을 유지한다.
- 기세는 여유+b이며 b=0~3. 실제 RunSeed/반달/blueprint ID를 섞어 한 번 선택한 뒤 완성된 전투 정의를 저장한다. 실제 UI에서 생성된 RunSeed를 읽지 않은 본 검산은 b의 정확한 값이나 확률을 새로 주장하지 않는다.
- 같은 축은 `(플레이어 기본축+해당턴 카드축)−상대 행동축`의 차이만큼 한쪽 게이지를 깎는다. 다른 축은 플레이어 수치가0으로 처리되어 상대 행동축 전부를 여유에서 깎는다. 높은 다른 축/카드를 골라도 대응하지 못한다.
- 카드+2/+2/+2는 그 턴의 대응값만 높이며 한 전투에 한 번 사용한다. 카드가 없는 경우도 정상이다.

아래는 모든 턴에서 상대 축에 정확히 대응했을 때의 기대값이다. 다른 경로를 계산하지 않은 상태에서 모든 가능한 육성의 승률이라고 확대 해석하면 안 된다.

| 육성 경로 / 카드 사용 | 7턴 뒤 여유 | 7턴 뒤 기세 | 계산기 판정 |
|---|---|---|---|
| A, 장착0 또는 미사용 | 9 | 13+b | Retreat |
| A, 실행 턴에1장 사용 | 10 | 12+b | Retreat |
| A, 통찰 또는 연결 턴에1장 사용 | 9 | 11+b | Retreat |
| B, 장착0 또는 미사용 | 10 | 15+b | Retreat |
| B, 실행 턴에1장 사용 | 11 | 14+b | Retreat |
| B, 통찰 또는 연결 턴에1장 사용 | 10 | 13+b | Retreat |

두 대표 경로는 위협5를 바꾸지 않아도 맞대응 시7턴까지 생존하며 기세를0으로 만들지는 못한다. 가장 높은 다른 축으로 대응하면 이보다 불리하다. A에서 모든 턴을 틀린 축으로 대응하면 순수피해3,3,1,3,3,1로 **6턴에 여유14→0**이 된다. B에서 모두 틀리면3,3,1,3,3,1,3으로 **7턴에15→0**이다. 카드 사용을 그릇된 축에 확정하면 소모되지만 순수피해를 막지 못한다.

### 7턴 / 후퇴 / 기절은 같은 흐름이 아니다

`MemoryCombatSession.ResolveOutcome`에서 Retreat는 7턴이 끝났을 때 여유<기세인 결과다. 그러나 **현재 데모의 `DemoCombatFlow.FinishBattle`는 완료턴7 조건을 결과보다 먼저 검사한다.**

1. 정상 맞대응의 Retreat: 7턴도달 → 화면퇴장2초 → `BeginDirectDemoEnding` → 현재 원고의 엔딩. 홈의 후퇴 안내·반달 이동은 생략한다.
2. A처럼 7턴 전에 Faint: 기절 안내 → 마르다1페이지 회복대사 → 친밀+1을 영수증으로 한 번 기록 → 다음 반달(offset6/6월전반) → 엔딩. A의 마르다 친밀은 기존4에서5가 된다. B를 별도 능력조작으로 early Faint시키는 것은 이 자연 경로의 증거가 아니다.
3. B처럼 7턴째 Faint: 턴7 우선 분기 때문에 여관 회복보다 직접 엔딩이 먼저다. 현재 코드 계약을 숨기지 않고 별도 확인해야 한다.
4. 범용 `RunCombatState.BeginAftermath`에는 RetreatNotice → AdvanceCalendar가 구현되어 있다. 이 상태를 직접 넣어 보는 것은 범용 API 경계 검수이며, 현재 C01 데모의 자연 후퇴 동선 검증과 구별해야 한다. 전투 도중 임의 후퇴 버튼은 현재 데모 UI에 없다.

일반 interruption은 이미 정산한 활동만 이력에 넣고 남은 슬롯의 XP·Gold·비용·방문을 지급하지 않는다. 그러나 이번 C01 후 전투는 이미24칸을 전부 완료한 뒤이므로 early Faint에서 추가로 스킵할 당반달 활동은0칸이다. ‘첫 활동에서 후퇴하여3칸 스킵’을 이 C01 자연경로로 검증했다고 쓰면 안 된다. 그 경계는 탐방 조우 등 별도 시스템 검사다.

현재 `Resources/Combat/DemoFlow.json` 엔딩 나레이션은 **“아직 배울 게 많네...”**다. 과거 채팅의 “아직 준비가 부족해...”로 임의 복구하지 않는다. 감사표에는 현재 승인 에셋 문자열을 비교한다. 다음 입력 후 감사문구5초, 퇴장1초, 완료저장 후 종료다. 전투 이후 새 XP·Gold·Trust·카드를 지급하는 코드가 없으며 `resultRewardPolicyConfirmed`는 허용 여부 플래그이지 지급 영수증이 아니다.

근거: `Runtime/MemoryCombatSession.cs:115–179`, `CombatStatConverter.cs`, `CombatRunSnapshotBuilder.cs`; `UI/DemoCombatFlow.cs:67–139·194–211·234–268`; `State/RunCombatState.cs`; `Debug/HalfMonthPlanPlayTest.Combat.cs`; `Runtime/HalfMonthXpProgression.cs:190–279`.

## 7. 저장·재개에서 확인해야 할 불변값

현재 Save23은 회차 profile ID/hash를 먼저 바인딩하고, 생활·카드·전투·의뢰·탐방 envelope를 엄격 검사한다. 실제 직전 QA 저장의 이어하기/종료는 담당 감사자가 소유한 별도 제품명에서만 한다. 사용자 저장이나 다른 회차를 준비물로 사용하지 않는다.

| 재개 경계 | 유지해야 할 값 / 부작용 금지 |
|---|---|
| 첫 가이드·일하기·배우기 | 선택 분기/현재가이드/확정칸 잠금 유지. 완료태그를 다시 만들어 다른 분기로 바꾸지 않음 |
| 체험60G 지급 후 수업 실행 전 | receipt1개, Gold 재지급0. 아직 미실행 수업의 −60G/40XP/친밀4를 선지급하지 않음 |
| 계획확정·활동도중 | 이미 확정한 reward/resource 입력·영수증·다음슬롯 유지. 적용된 XP/임금/친밀/방문완료 중복0 |
| 마지막24칸 완료→C01 전 | 두 표의 능력/잔여XP/돈/피로/편성 일치. 현재 half5를 임의로6으로 넘기지 않음 |
| C01 사용선택 직전·직후 | 같은v3 그래프/분기/사용기록/결과·이름 기억. 완료직업증거와JP 관찰 각각1회 |
| 전투진입 나레이션 / 가이드 | 동일 고정기세·기본축·0/1장목록, 나레이션 반복 여부와 guide step복원 |
| 카드 강화만 확인, 행동 미확정 | committed decision/used card는 아직0. pending 선택 UI가 초기화돼도 중복소모·수치증가 없음 |
| 행동확정 후 결과연출·다음턴 전 | decisions·awaitingAdvance·outcomeShown·used card exact replay. 새 난수/추가피해/카드재사용 없음 |
| early Faint 회복대사·마지막입력 후 | 마르다 친밀영수증1개(+1), 반달5→6 한 번, 돈/XP 변화0 |
| 7턴 직후·직접엔딩 | `directDemoEnding=true`, half5 유지. 재개 시 결과창/회복/새전투를 임의 재생하지 않음 |
| 엔딩완료 | thanks표시/완료 phase보존, 추가재화/성장없음. 감사 도구가 게임 종료보다 먼저 결과를 기록할 준비 필요 |

프레임마다 지나간 애니메이션 시간까지 저장하는 계약은 없다. 시각 연출이 재시작하더라도 정산·피해·사용카드·친밀·완료가 중복되지 않는 것을 우선 판정한다. domain reload에서 v19의 기존 소유자 재연결 코드가 실제 이 저장경계와 함께 정상인지 별도로 확인한다.

## 8. 재사용할 감사와 새 최소 검수 단위

| 기존 감사 | 재사용 가능한 범위 | 자연24활동 증거로 사용할 수 없는 이유 |
|---|---|---|
| C01SequentialDemoAudit | v3 분기·16/28 경계·완료중복·구v2기록보존·전투진입스냅샷 재개 | 다수 fixture가 능력을10/16/28로 지정한다. SettlementAndCombat은 Legacy debug player와4수련으로 만든 메모리 전용 integration이며 새 게임 Current24칸/강제가이드가 아님 |
| C01SequentialDemoPlayAudit | 대표8분기의 실제 표시·pointer·나레이션/인물 단독표시·UI 회귀 | 시작능력 fixture가 주입되어 자연 육성 도달을 입증하지 않음 |
| ProgressionProfileAudit | Current벡터/성장곡선/엄격 profile envelope/상한/일회성 지급 단위검사 | GuideGrant는 가이드·방문기록을 준비한다. 일부 기존 감사는 Save22 assert라 Save23의 현재검수에 그대로PASS근거로 쓰지 않음 |
| CombatStatConversionAudit / CombatMatchingAxisAudit | 9능력 환산·다른축 순수피해·턴 replay | 계산 fixture 또는 definition 직접구성. 실제 새 게임 동선/전투연출/엔딩검수와 다름 |
| MemoryCombatFourMenuRuleAudit / MemoryCombatRuleAudit | 카드한번사용·결과판정·잘못된명령거절 | standalone combat definition이며 실제RunState와데모흐름을 일부 생략 |
| MemoryCardPersistenceAudit | imprint·0~8장 deck·저장 envelope | 실제 프롤로그/가이드/소유1·해제입력 경로와 구별 |
| ChiefOnboardingPlayAudit | 현재 기획과 불일치해 D1에서 신규증거로 제외 | 과거3×3선택/친밀0/가이드없는자유편성을 기대하는 코드가 남음 |

최소 실제 입력 검수 제안:

1. D1이 새로 생성한 사람먼저/혼자준비 두 회차를 그대로 이어서 위24칸을 진행한다. 카드1장 자연회차를 먼저 보존하고, 0장 분기는 카드 가이드 완료 뒤 실제 카드 클릭·저장으로 해제한 사실을 남긴다. 초기 능력/가이드 태그/Gold/난수 fixture나 진행 서비스 직접호출은 금지한다.
2. 각 반달 확정 전4 activity ID와 projection을 읽고, 각 활동 완료 때 receipt별 XP벡터/Gold/기력/피로, 실제 방문완료·친밀 영수증을 관찰한다. 화면 위치나 카드 인덱스를 구UI에 고정하지 않고 현재 native controls와 실제 enabled/raycast를 사용한다.
3. A는 B수호자 체력BASIC, B는 A장인 재주BASIC→DEEP를 실제 클릭한다. C01 entry前/능력선택直前/완료직후를 저장·재개하고 현 원고의 선택텍스트/표시·단독발화 규칙을 확인한다. 상세14조합/28경로 전체재실행은 이 자연대표2경로 완료와 다른 범위로 명시한다.
4. 동회차 C01후 저장에서 정상축대응7턴(0/1장)과 A 잘못된축6턴기절을 각각 실제 입력으로 수행한다. B7턴기절 경계는 추가1경로로 명시한다. 같은 실제 저장을 새 QA 제품명으로 복사하면 복사·파생 검수임을 기록하며, 새 자연육성을 처음부터 한 것으로 집계하지 않는다.
5. 카드확정/피격연출/턴넘김/가이드중 domain reload 또는 재시작을 넣고, actual replay snapshot을 대조한다. menu가 열리지 않거나 zero-card 행동이 막히는지, 한 번 쓴 카드 재사용/상대축과 다른 대응 피해를 확인한다.
6. 7턴 result=Retreat라도 데모는 직접엔딩이라는 기대를 사용한다. 홈후퇴 안내·다음반달을 강제 기대해서 현 구현을 실패로 오판하거나, 반대로 범용 aftermath fixture를 자연데모검수로 과장하지 않는다. 해당 정책을 바꿀지는 root/사용자 결정 영역이며 본 감사에서는 변경하지 않았다.

범위 결론: **산술상 합법인 대표2경로와 자연BASIC/DEEP 도달 기대값을 확보했다. 실제 UI로24칸을 완료했다는 증거, 0/1장 분기·저장재개·연출 완주 결과는 clone 담당의 실제 실행이 남아 있다.** 어떤 파일도 생산/clone에 추가·수정하지 않았다. root 추가 요청에 따라 `routes_expected.json`도 만들었다. 실제 activity ID, 계획 단계의 체험60G, 48개 활동 전후의 능력/잔여XP/기력/피로/금액/친밀, 확정·실행 XP벡터와 cost, 프로필ID/hash 및 전투 턴별 기대값을 담았다. 실제 Unity 실행 결과와 구별한다.

## 9. 주요 읽기 자료의 SHA256

| 자료 (Assets/_UDT3/ 기준) | SHA256 |
|---|---|
| Resources/Growth/ProgressionCurriculumV17.json | 7fc4a840d00bce1dfde63af8965b830dd572f4ffaf4fc4c9b2bbfec2d328840d |
| Data/System/LifeResources_Prototype.asset | d5b77b192a0bafc439b3d0eb44c355d354671deaa1de0a137e0c8402417af3fd |
| Resources/Combat/DemoFirstEncounter.json | 892ab028e8f76f4269f5afae10b6864b7cee7b299a93a2587698470dec91fa60 |
| Resources/Combat/OwnerStatConversionV1.json | 61476009d1f626d7e1c69295aba664e1e7e9ba0b5cec9fcaf772152893d7e36c |
| Resources/Combat/DemoFlow.json | 0ebf1634c771f0d368eb20cc08c2bbc8ccd7f59c0041a2afd773dc58bf00161a |
| Resources/MemoryCards/ReturnDay.json | 3d8eb6cf61556607990b95196f779d394203fb023173a8c6c97ce3a4218bed21 |
| Resources/CoreEvents/C01_SequentialV3.asset | 9a6e46dadd9b755f8a2b88c94ab3487b6e1e3f885e5ac46090c7849589c9a0c8 |
| Resources/CoreEvents/C01_SequentialV3.seed.json | bcace3b5083fad3c66ce9041c28974ac269c408c4b0e3af3cec5258695045eb2 |
| Scripts/UI/DemoCombatFlow.cs | 9a772e2eb2e6b644fbfd74458274902910c1afe859ca348bb0dcd6327ea24c2a |
| Scripts/State/RunCombatState.cs | 6e00dda1582388f7ea1675f09dba46d2dd848dcd8e99a8383a18b27ce718af48 |

profile DefinitionHash는 등록규칙 계약 hash이고 위 표는 파일 원문 hash다. 서로 같은 종류로 비교하지 않는다. 본 감사는 해당 자료를 읽은 시점의 검산이며, root가 보완한 `CanCopyPreviousSchedule`은 가이드 진행 중 또는 현재 반달 잠긴 칸이 하나라도 있으면 mutation 이전에 거절한다. 자유 반달의 복사 기능은 유지하며, 개별선택하는 두 대표경로 산술에는 영향0이다. 이 가드는 읽기 검토만 했고 API 실행은 하지 않았다.
