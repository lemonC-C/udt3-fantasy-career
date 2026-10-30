Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec as of 2026-10-07T05:45:05.797Z:
<page url="https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec" icon="🧩">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543" title="11-3. Runtime Data Contract v2.0 CANDIDATE — Unity 데이터·Resolver·SaveState 구현 정본"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78139983ce184efe937a6" title="11. 콘텐츠 제작 규칙 · 데이터 구조 · 밸런스 기초"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🧩"}</iconMetadata>
<content>
<callout icon="🧩" color="yellow_bg">
	**2026-10-04 RUNTIME MIGRATION REQUIRED — 8직업 정본 확정**
	현재 Narrative/Design Canon은 8직업이지만 이 Runtime/Data Contract의 JobEvidenceState\[10\], JobId 10종, EndingTuningData, C20 payoffSceneVariantId 등은 아직 **10직업 구현 기준선**이다.
	이 페이지의 런타임 배열·Stable ID·Save 구조를 8직업으로 즉시 이름 치환하지 않는다.
	먼저 C01\~C18 8직업 Final Responsibility를 잠근 뒤 **JobId Migration / Save Compatibility / Ending Tuning / Opportunity Count / C20 Payoff**를 별도 Runtime Gate로 갱신한다.
	그 전까지 이 문서의 10직업 필드는 구현 이력/호환 기준선으로 읽고, 새로운 콘텐츠 설계의 직업 정본으로 사용하지 않는다.
</callout>
<callout icon="🔒" color="green_bg">
	**OWNER APPROVED / CORE20 RUNTIME · DATA HANDOFF v1.0 LOCKED — 2026-09-13**
	C01 Full Vertical Slice와 C02\~C20 Production Matrix를 **Unity 코드 작성 전 데이터 계약**으로 번역한 현행 정본이다. 상위 `11-3 Runtime Data Contract v2.0`의 RunState·Calendar·Relation·Activity 구조는 유지하고, Core Event의 ID·Graph·Choice·Style·Stat·Evidence·Memory·Reveal·Result 계약은 이 문서를 우선한다. Owner가 CoreMode 3종, Stable ID, Event Graph, SceneCue, Opportunity 정규화, C19/C20 예외, 가까운 두 길 Finale Payoff를 전부 승인했다.
</callout>
# 0. 이 문서에서 LOCK할 대상과 아직 LOCK하지 않을 대상
## 기존 정본에서 그대로 가져오는 것
- C01\~C18: `Responsibility → Primary Style → 필요한 경우 Basic → 같은 Stat Deep → Result/Reconvergence`.
- C19: Job/Style/Stat 진단 없는 **Narrative Break Core**.
- C20: 새 진단 없이 누적 결과를 회수하는 **Finale Payoff Core**.
- Stat: 시작10·상한100, Gate `16/28 → 30/42 → 40/54 → 48/64 → 56/72`.
- Job 결과: `JobAffinity=(Selected+1)/(Opportunity+4)`.
- `가까운 두 길`: 최고 두 JobAffinity 차이 `Δ ≤ 0.015`.
- 한 Standard Core에서 Primary Style Observation은 1회. C01\~C18 현행 콘텐츠에는 Conditional Bonus Style 없음.
## Owner Approval Lock
- ID 명명 규칙 — **LOCKED**.
- CoreEventDefinition / Node / Choice / StatGate / ResultOperation 필드 경계 — **LOCKED**.
- C19/C20 별도 `coreMode` 처리 — **LOCKED**.
- C02 Visual Seed 같은 **말 없는 환경 연출을 SceneCue로 표현하고 발견 Flag를 남기지 않는 방식 — LOCKED**.
- C20 `가까운 두 길`은 **서로 다른 두 국면에서 두 직업 Payoff를 각각 1회 회수하고 최종 결과에도 두 길을 그대로 표시 — LOCKED**.
# 1. 구현 철학 — 데이터가 내용, 코드는 규칙
Core마다 별도 C# 코드를 만들지 않는다.
```plain text
CoreEventRunner
  → CoreEventDefinition 읽기
  → 시작 조건 검사
  → Scene Node 진행
  → Responsibility 선택
  → Style 선택
  → 필요 시 Stat Gate
  → ResultOperation 적용
  → Reconvergence
  → EventMemory 저장
```
C01의 물길, C02의 공동창고, C09의 증언, C17의 책임 위기처럼 **내용은 데이터가 다르고 실행기는 같다.**
# 2. ID 규칙 v0.1
ID는 Save와 Callback에서 장기간 참조하므로 표시 문구보다 안정성이 우선이다.
## 기본 원칙
- 영문 대문자 + `_` 사용.
- 한번 Save에 쓰인 ID는 문구가 바뀌어도 변경하지 않는다.
- 버전 번호를 ID에 넣지 않는다. 데이터 버전은 별도 필드로 관리한다.
- 직업·Style 결과를 UI에 숨겨도 내부 ID에는 명시 가능하다.
- 삭제/변경이 필요한 출시 후 ID는 Migration Alias로 처리한다.
## 권장 패턴
```plain text
Event        EV_CORE_C01
Node         N_C01_OPEN_00
ChoiceSet    SET_C01_RESP
Choice       CHO_C01_RESP_A
StyleChoice  CHO_C01_A_STYLE_J
StatGate     GATE_C01_A_CRAFT_BASIC
Result       RES_C01_A_DEEP
Dialogue     DLG_C01_GAIUS_NAME_01
SceneCue     CUE_C02_ERASED_MARK_01
Memory       MEM_C01_NAME_RECOGNIZED_LOCAL
StoryFlag    FLAG_STORY_C05_ERASURE_CONFIRMED
Reveal       REVEAL_C08_APOLOGY_FRAGMENT
```
`A/B/C/D`는 Branch의 안정적 슬롯 ID다. UI 정렬이 바뀌어도 기존 Branch ID는 유지한다.
# 3. CoreMode
```plain text
CoreMode
- STANDARD
- NARRATIVE_BREAK
- FINALE_PAYOFF
```
- **STANDARD:** C01\~C18. 진단 Graph 사용.
- **NARRATIVE_BREAK:** C19. 대화·장면·비점수 감정 선택만 허용. Job/Style/Stat Evidence write 금지.
- **FINALE_PAYOFF:** C20. 누적 EndingState를 읽어 장면 Variant를 선택하지만 새 Job/Style 점수를 쓰지 않는다.
# 4. CoreEventDefinition
```plain text
CoreEventDefinition
- eventId
- contentVersion
- coreOrder                 // 1..20
- coreMode
- titleTextKey
- yearIndex                 // 1..5
- allowedWindowRuleId
- oncePerRun
- prerequisiteConditions[]
- locationId
- castDefinitionId
- participationContextId?
- physicalStateId?
- openingNodeId
- reconvergeNodeId?
- completionResultId
- semanticTags[]
- debugOwnerDocId
```
## Runtime에 넣지 않는 것
- NPC Deep Bible 원문.
- `이 NPC가 자연스러운가?` 같은 제작 판단.
- 직업 균형을 위한 설계 메모.
이것들은 Authoring/QA 문서에서 끝내고 Runtime에는 검증된 결과만 넣는다.
# 5. CoreDiagnosticPolicy
CoreMode와 별개로 명시해 잘못된 Evidence write를 차단한다.
```plain text
CoreDiagnosticPolicy
- writesJobEvidence
- writesStyleObservation
- usesStatDepth
- allowsConditionalBonusStyle
- resultUsesEndingState
```
현행:
```plain text
C01~C18: true / true / branch별 / false / false
C19:     false / false / false / false / false
C20:     false / false / false / false / true
```
빌드 Validator는 C19/C20에서 Job/Style write가 있으면 ERROR를 낸다.
# 6. Event Graph Node
```plain text
CoreNode
- nodeId
- nodeType
- sceneLocationId?          // 장면 장소. 비어 있으면 Event의 대표 locationId 사용
- dialogueBlockId?
- sceneCueIds[]
- choiceSetId?
- conditionRoutes[]
- resultOperationIds[]
- nextNodeId?
```
## NodeType
```plain text
SCENE
RESPONSIBILITY_CHOICE
STYLE_CHOICE
STAT_GATE_BASIC
STAT_ACTION_BASIC
STAT_GATE_DEEP
STAT_ACTION_DEEP
NARRATIVE_CHOICE
RESULT
RECONVERGE
FINALE_PAYOFF
COMPLETE
```
`NARRATIVE_CHOICE`는 C19처럼 감정 표현은 가능하지만 진단 점수를 쓰지 않는 선택에 사용한다.
## 장면별 장소 규칙 — 2026-09-14 LOCKED
- 사건 전체에는 대표 장소 `locationId` 1개를 둔다.
- 장소가 바뀌는 장면에만 `sceneLocationId` 1칸을 채운다.
- `sceneLocationId`가 비어 있으면 사건의 대표 `locationId`를 그대로 사용한다.
- **한 장면 = 한 장소**가 기본이다.
- 한 장면 진행 중 실제 장소가 바뀌면 장소 배열을 만들지 않고 장면을 둘 이상으로 나눈다.
- C01/C02처럼 한 장소 중심 사건은 대부분 `sceneLocationId`를 비워도 된다. C20처럼 여러 장소를 이동하는 사건에서만 필요한 장면에 사용한다.
# 7. ResponsibilityChoiceData — 1차 Job
```plain text
ResponsibilityChoiceOption
- choiceId
- branchId                 // A/B/C/D
- displayTextKey
- actionImageTag
- dominantOutputTag
- jobId
- secondaryJobTags[]?
- nextNodeId
```
## Validator
- Stat requirement 금지.
- Style score write 금지.
- 네 Branch가 동일한 World State만 다른 말로 만드는 경우 CONTENT ERROR.
- 실제 UI에는 `jobId`를 표시하지 않는다.
# 8. Primary Style Choice — 2차
```plain text
StyleChoiceSet
- choiceSetId
- branchId
- axis                     // EI/SN/TF/JP
- fitness                  // 현행 콘텐츠는 3 STRONG PASS를 기준
- optionLeft
- optionRight
```
```plain text
StyleChoiceOption
- choiceId
- displayTextKey
- actionDescriptionKey
- styleSide                // E/I/S/N/T/F/J/P
- nextNodeId
```
## 현행 Core20 규칙
- Responsibility는 동일하다.
- 기본 성공 결과는 동등하다.
- Stat requirement 없음.
- 한쪽만 안전·효율·친절·똑똑하게 쓰지 않는다.
- 3\~5초 안에 `나는 이쪽`이 떠오르는 문장.
- C01\~C18에서 EventMemory당 Primary Style Observation 정확히 1개.
# 9. StatDepthData — 3차/4차
```plain text
StatGateData
- gateId
- stage                    // BASIC / DEEP
- statId
- requiredValue
- displayWhenLocked        // 현행 기본 true
- publicRequirementTextKey
- enabledNextNodeId
- lockedNextNodeId
```
## 불변식
- Basic은 선택한 Job/Style을 바꾸지 않는다.
- Deep은 Basic과 **같은 statId**만 허용한다.
- Deep은 Basic을 실제 수행한 Branch에서만 도달 가능하다.
- Gate가 없어도 정상 Branch다.
- Stat이 낮아도 Core 기본 성공·필수 Reveal·이름 가치가 사라지지 않는다.
## 연차 Gate Config
```plain text
Y1 BASIC16 DEEP28
Y2 BASIC30 DEEP42
Y3 BASIC40 DEEP54
Y4 BASIC48 DEEP64
Y5 BASIC56 DEEP72
```
개별 Branch는 해당 연차 기준을 쓸 때 `requiredValue`를 데이터에 명시해 Debug에서 바로 확인 가능하게 한다.
# 10. SceneCueData — 말 없는 환경 연출
C02의 지워진 제작 흔적처럼 **보여주되 설명하지 않는 것**을 Dialogue와 분리한다.
```plain text
SceneCueData
- cueId
- cueType                  // AMBIENT / FOCUS / SFX / ACTOR_ACTION / OBJECT_STATE
- targetObjectId?
- presentationKey
- durationHint?
- attentionPolicy          // AMBIENT / NORMAL / FOCUS
- interactive              // bool
- writesMemory             // bool
- writesStoryFlag          // bool
- logToPlayerJournal       // bool
- debugTag?
```
## C02 Visual Seed
```plain text
CUE_C02_ERASED_MARK_01
- cueType: OBJECT_STATE
- attentionPolicy: AMBIENT
- interactive: false
- writesMemory: false
- writesStoryFlag: false
- logToPlayerJournal: false
- durationHint: 0.5~1.0
```
유저가 실제로 눈치챘는지를 게임이 추적하지 않는다. 이후 사건은 이 Cue를 `발견했다`는 Flag를 요구하지 않는다.
# 11. DialogueBlock / Variant
```plain text
DialogueBlockData
- dialogueBlockId
- variants[]
```
```plain text
DialogueVariant
- variantId
- priority
- conditions[]
- lines[]
```
```plain text
DialogueLine
- speakerId
- textKey
- emotionTag?
- voiceProfileId?
- sceneActionCueId?
```
예: C01 Name Beat는 가이오 Familiarity에 따라 Variant A/B를 고른다. Story 결과는 동일하고 대사만 관계 상태에 맞게 달라진다.
# 12. ResultOperation — 시스템 쓰기 통합
Node가 각 시스템 구현을 직접 알지 않게 Operation으로 분리한다.
```plain text
ResultOperation
- operationId
- type
- key
- value?
- sourceEventId
- sourceChoiceId?
```
## Type 후보
```plain text
ADD_JOB_SELECTION
ADD_STYLE_OBSERVATION
SET_EVENT_RESULT
SET_MEMORY_TAG
SET_NPC_MEMORY_TAG
SET_FRIEND_MEMORY_TAG
ADD_TRUST_EVIDENCE
SET_WORLD_FLAG
SET_STORY_REVEAL
SET_LOCATION_STATE
ADD_REWARD
SET_PROMISE_STATE
WRITE_HISTORY_LOG
```
### 금지
Stat Depth 때문에 `ADD_JOB_SELECTION`을 한 번 더 호출하지 않는다. 한 Standard Core의 Primary Job selection은 **최대 1회**다.
# 13. EventMemoryRecord v3
상위 v2의 `chosenMethodId`를 Style 구조에 맞게 명확히 한다.
```plain text
EventMemoryRecord
- eventId
- coreOrder
- chosenResponsibilityId?
- primaryJobId?
- chosenStyleChoiceId?
- styleAxis?
- styleSide?
- statDepthReached         // NONE/BASIC/DEEP
- statIdUsed?
- statVariantId?
- resultStateId
- notableMemoryTags[]
- storyRevealIds[]
- completedAtHalfMonthIndex
```
C19는 Responsibility/Style/Stat 필드가 null일 수 있다. C20은 Finale Payoff 결과만 별도 기록한다.
# 14. JobEvidenceState v3 — 점수 합산에서 Opportunity 정규화로
기존 v2의 `scoreByJob`를 현행 Core20 최종 판정의 권위값으로 사용하지 않는다.
```plain text
JobEvidenceState
- selectedCountByJob[10]
- evidenceRecordsByJob[10][]
- opportunityConfigVersion
```
## Ending 계산
```plain text
JobAffinity(job) = (selectedCount(job)+1) / (opportunityCount(job)+4)
```
- `opportunityCount`는 Save가 아니라 **EndingTuningData의 LOCKED Production Matrix 값**에서 읽는다.
- 최종 후보가 되려면 서로 다른 Core의 Primary Evidence 최소 2개가 필요하다.
- 최고 2개 차이가 `≤ 0.015`면 `CLOSE_TWO_PATHS`.
- Content Update로 기회 수가 바뀌면 `opportunityConfigVersion`을 올려 Save Migration/결과 재현을 관리한다.
# 15. StyleState v3
```plain text
StyleState
- countsBySide {E,I,S,N,T,F,J,P}
- observations[]
```
```plain text
StyleObservation
- eventId
- axis
- side
- observationKind          // PRIMARY / BONUS
- weight
```
현행 C01\~C18 데이터는 모두 `PRIMARY`, weight=1. C19/C20은 관찰 없음.
## 결과 표현
- 관찰 수가 부족한 축을 강한 글자로 확정하지 않는다.
- 양쪽이 박빙이면 `BALANCED` 표현을 허용한다.
- **정확한 최소 관찰 수·박빙 threshold는 UX/통계 Playtest 전역 튜닝값**으로 `StyleResultConfig`에 두고 코드에 하드코딩하지 않는다.
# 16. StoryRevealState
```plain text
StoryRevealState
- revealIds[]
- majorTruthStage
```
필수 Reveal은 Branch·Stat과 독립적인 Reconvergence 또는 공통 Scene에서 기록한다.
예:
```plain text
REVEAL_C05_CURRENT_ERASURE_CONFIRMED
REVEAL_C08_APOLOGY_FRAGMENT
REVEAL_C13_ROADKEEPER_REVERSAL
REVEAL_C19_ERASED_NAME_ALIVE
```
`SET_STORY_REVEAL`이 Stat node에만 존재하면 Validator ERROR.
# 17. Core Result / Reconvergence
```plain text
CoreResultData
- resultId
- branchResidueCueIds[]
- commonWorldStateOps[]
- branchSpecificOps[]
- dialogueBlockIds[]
- memoryOps[]
- revealOps[]
- rewardOps[]
- nextEventUnlockOps[]
```
Branch별 흔적은 달라도 Story Canon은 공통 Result로 합류할 수 있다.
# 18. C01 Reference Data Skeleton
```plain text
EV_CORE_C01  mode=STANDARD
  N_C01_OPEN_00
  → N_C01_RESP
     A ARTISAN   → SET_C01_A_STYLE_JP → GATE CRAFT16 → GATE CRAFT28 → RESULT_A
     B GUARDIAN  → SET_C01_B_STYLE_SN → GATE STR16               → RESULT_B
     C TRADER    → SET_C01_C_STYLE_JP                            → RESULT_C
     D MESSENGER → SET_C01_D_STYLE_TF                            → RESULT_D
  → N_C01_RECONVERGE
  → Name Recognition Dialogue Variant
  → COMPLETE
```
### C01 저장 예
```plain text
ADD_JOB_SELECTION(ARTISAN)
ADD_STYLE_OBSERVATION(J)
SET_EVENT_RESULT(C01_A_BASIC_OR_DEEP)
SET_MEMORY_TAG(MEM_C01_WATERWAY_RESPONSIBILITY)
SET_MEMORY_TAG(MEM_C01_NAME_RECOGNIZED_LOCAL)
```
가이오가 이름을 이미 아는지 여부는 Dialogue Variant 조건이지 C01 성공 조건이 아니다.
# 19. C02 Reference Data Skeleton
```plain text
EV_CORE_C02  mode=STANDARD
  Opening: 작업표 `[PLAYER_NAME]`
  Common SceneCue: CUE_C02_ERASED_MARK_01
  Responsibility A ARTISAN   → SN → CRAFT16 → CRAFT28
  Responsibility B GUARDIAN  → JP → STR16
  Responsibility C TRADER    → JP → Result
  Responsibility D INVENTOR  → EI → CREATIVE16
  → Common Result: 남쪽 3구역 Ready
  → COMPLETE
```
C01과 달리 친구 Cast가 0명이어도 같은 Runner를 사용한다. Visual Seed도 Graph의 공통 Opening Cue라 Branch와 무관하다.
# 20. C19 — Narrative Break Contract
```plain text
EV_CORE_C19
- coreMode: NARRATIVE_BREAK
- writesJobEvidence: false
- writesStyleObservation: false
- usesStatDepth: false
```
허용:
- Scene.
- Dialogue.
- 비점수 `NARRATIVE_CHOICE`.
- Story Reveal / Memory / World Flag.
금지:
- Responsibility Choice.
- Style Choice.
- Basic/Deep Gate.
- JobAffinity를 바꾸는 Operation.
C06의 익투스와 같은 장소 Callback은 `Story/Memory 조건`으로 연출할 수 있으나, C06에서 문양을 실제로 유저가 봤는지를 별도 발견 Flag로 요구하지 않는다.
# 21. C20 — Finale Payoff Contract
```plain text
EV_CORE_C20
- coreMode: FINALE_PAYOFF
- resultUsesEndingState: true
- writesJobEvidence: false
- writesStyleObservation: false
- usesStatDepth: false
```
C20 시작 전 `EndingPreviewState`를 계산한다.
```plain text
EndingPreviewState
- topJobId
- secondJobId?
- resultMode              // SINGLE / CLOSE_TWO_PATHS
- jobAffinitySnapshot[10]
- representativeEvidenceIds[]
- stylePreview
- friendGrowthFlags
- majorMemoryTags
```
## FinaleJobPayoffData
10직업 각각에 `payoffSceneVariantId`를 둔다. 이 장면은 **점수를 주는 시험이 아니라 이미 살아온 결과의 회수**다.
## 가까운 두 길 권고안
`CLOSE_TWO_PATHS`이면 한 직업을 억지로 승자로 만들지 않는다. C20의 서로 다른 두 국면에 **두 길의 짧은 기여 장면을 각각 1회씩 회수**하고, 최종 결과 화면에서도 두 길을 함께 보여준다. 같은 순간 두 역할을 동시에 수행하는 만능 연출은 피한다.
이 항목은 이번 Owner Review에서 최종 LOCK한다.
# 22. Preconditions
Core 자체의 필수 순서는 단순하고 안정적으로 둔다.
```plain text
EV_CORE_C02 prerequisite:
- EVENT_COMPLETED EV_CORE_C01
- CALENDAR_RESERVATION C02
- NOT EVENT_COMPLETED EV_CORE_C02
```
Familiarity/특정 Stat/특정 Job을 메인 Core 입장 조건으로 사용하지 않는다. 관계는 Dialogue Variant와 일부 추가 깊이를 바꿀 뿐이다.
# 23. Save / Replay 재현 규칙
- 선택 확정 직후 `chosenResponsibilityId` / `chosenStyleChoiceId`를 저장한다.
- Stat Gate 진입 전 현재 Stat을 읽되 결과는 Node 진행과 함께 Save한다.
- Event 완료 뒤 Operation 적용과 EventMemory 저장은 하나의 Transaction처럼 처리한다.
- 강제 종료/크래시 복구 시 마지막 확정 Node부터 재개할 수 있어야 한다.
- 같은 Save에서 이벤트 도중 Load해도 이미 확정한 Random Variant를 다시 추첨하지 않는다.
# 24. Build Validator — Core20 필수 검사
```plain text
ERROR  없는 ID 참조
ERROR  순환 Graph / Result 없는 Branch
ERROR  1차 Choice에 Stat Requirement
ERROR  2차 Style에 Stat Gate
ERROR  Standard Core에서 Job write 0회 또는 2회 이상
ERROR  Deep statId != Basic statId
ERROR  필수 Story Reveal이 Stat-only node에만 존재
ERROR  C19에 Job/Style/Stat diagnostic node 존재
ERROR  C20에 ADD_JOB_SELECTION / ADD_STYLE_OBSERVATION 존재
ERROR  C02 Visual Seed가 interactive/loggable/story-required로 설정됨
WARN   Standard Core에 Primary Style Observation != 1
WARN   특정 Branch만 현저히 긴 Dialogue/Reward 밀도
WARN   Display-locked Stat choice의 publicRequirement 누락
```
# 25. Unity로 넘어가기 전 데이터 제작 순서
1. **Enum/Stable ID 목록** 작성.
2. `EndingTuningData`에 10직업 opportunityCount와 판정 config 입력.
3. C01을 실제 Data Asset/JSON 샘플로 변환.
4. C02를 같은 Runner에 변환해 구조 일반성 검증.
5. C19 Narrative Break 최소 샘플.
6. C20 Finale Payoff 최소 샘플.
7. 네 유형이 같은 EventRuntime에서 통과하면 C03\~C18 일괄 입력.
8. 그 다음에만 Unity UI/Scene 구현으로 들어간다.
# 26. Owner Review Gate
다음 다섯 항목을 승인하면 v1.0 LOCKED로 승격한다.
1. `CoreMode = STANDARD / NARRATIVE_BREAK / FINALE_PAYOFF` 3종.
2. Stable ID 규칙과 CoreEvent/Node/Operation 분리.
3. C02 Environmental Visual Seed는 `SceneCue`, 발견 Flag 없음.
4. Job 결과는 `selectedCount + opportunity normalization`, 구형 scoreByJob는 권위값에서 제외.
5. `가까운 두 길`이면 C20 두 국면에서 두 직업 Payoff를 각각 회수.
<page url="https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910">11-3-2. Enum Stable ID Registry v1.0 LOCKED — Core20 Implementation Data Pack Step 1</page>
<page url="https://app.notion.com/p/3da5072731a781509d9def0989b4ff80">11-3-3. EndingTuningData v1.0 LOCKED — JobAffinity · Opportunity · Close Two Paths</page>
<page url="https://app.notion.com/p/3da5072731a781b6993ae9c80543ace4">11-3-4. C01 Runtime Data Sample v0.1 CANDIDATE — EV_CORE_C01 End-to-End</page>
<page url="https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b">11-3-4. C01 Runtime Data Sample v1.0 LOCKED — EV_CORE_C01 Full Graph</page>
<page url="https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9">11-3-5. C02 Runtime Data Sample v1.0 LOCKED — EV_CORE_C02 Full Graph</page>
<page url="https://app.notion.com/p/3db5072731a78114a7f8dcdfdbee059c">11-3-6. C19·C20 특별 사건 데이터 샘플 v1.0 LOCKED — 진단 중단 · 마지막 결과 회수</page>
<page url="https://app.notion.com/p/3e65072731a781de987ac24e63363ec0">11-3-5B. C02 Runtime Data Sample v2.0 LOCKED — Final Authoring Sync</page>
</content>
</page>
