Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543 as of 2026-10-04T03:28:15.033Z:
<page url="https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543" icon="🧱">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a78139983ce184efe937a6" title="11. 콘텐츠 제작 규칙 · 데이터 구조 · 밸런스 기초"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"11-3. Runtime Data Contract v2.0 CANDIDATE — Unity 데이터·Resolver·SaveState 구현 정본"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🧱"}</iconMetadata>
<content>
<callout icon="🧱" color="blue_bg">
	**v2.0 IMPLEMENTATION CONTRACT CANDIDATE / 2026-09-11**
	이 문서는 기획 문장을 Unity 구현 단위로 번역한다. 목표는 `각 이벤트를 코드에 직접 박아 넣는 게임`이 아니라, **공통 Resolver가 데이터와 RunState를 읽어 Activity·Event·Choice·Result·Dialogue Variant를 실행하는 구조**다.
	이 문서의 스키마는 필드 이름까지 최종 API로 LOCK한 것은 아니지만, **책임 분리·데이터 경계·처리 순서·Save에 남겨야 하는 의미**는 구현 정본 후보로 사용한다.
</callout>
<callout icon="🔒" color="green_bg">
	**2026-09-13 CORE20 HANDOFF ADDENDUM — OWNER APPROVED / LOCKED**
	C01\~C20 서사가 모두 Owner 승인된 뒤 Core 전용 세부 계약은 하위 <mention-page url="https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec">11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception</mention-page>을 우선한다. 특히 `CoreMode 3종 / Stable ID / SceneCue / EventMemory v3 / JobAffinity Opportunity 정규화 / C19 진단 중단 / C20 Finale Payoff`가 이 문서의 오래된 `scoreByJob`·일반 C19/C20 표현과 충돌하면 **11-3-1을 Current LOCKED 정본**으로 사용한다.
</callout>
## 0. 가장 중요한 구현 원칙
1. **Authoring Rule과 Runtime Rule을 분리한다.** NPC Deep Bible·Deployment Contract·Network Simulation은 대부분 제작/QA 규칙이며 런타임 AI가 읽어 자유 추론하지 않는다.
2. **데이터가 내용, 코드는 규칙.** `C01의 대사·선택지`는 데이터, `조건 검사→선택→결과 저장`은 공통 코드.
3. **같은 Save는 재현 가능해야 한다.** RunSeed와 Resolver 상태를 Save해 세이브로드 리세마라를 막는다.
4. **Job / Style / Stat / Relation을 별도 필드로 저장한다.** 하나의 선택이 여러 시스템에 결과를 줄 수 있어도 데이터 계층은 섞지 않는다.
5. **미리 작성된 Variant를 고른다.** NPC 대사를 실시간 생성하지 않는다.
6. **물리 상태와 서사 상태를 데이터로 남긴다.** 결과는 단순 점수가 아니라 다음 장면에서 읽을 WorldState가 된다.
## 1. 런타임 모듈 지도
### 1-1. RunInitializer
- 새 RunSeed 생성.
- PlayerState 초기화.
- Calendar 예약 생성.
- Expanded Active Run Pool 생성.
- 프롤로그/첫 이드로 방문 Gate 설정.
### 1-2. HalfMonthPlanner
- 현재 조건을 읽어 8 Activity Mode와 하위 Card를 구성.
- 4개 Activity 선택을 검증.
- 기력·Gold·해금 조건을 확인.
### 1-3. ActivityResolver
- Activity의 XP/Gold/Fatigue/Familiarity/Memory Seed 결과 적용.
- Variant NPC/Location/Season 대사 선택.
- ExpandedCandidate 생성.
### 1-4. ExpandedResolver
- 반달 4 Activity 종료 후 후보 일괄 수집.
- RunPool/조건/Cooldown/NarrativeLoad 검사.
- No Event 포함 결정.
### 1-5. CalendarResolver
- 5년 Calendar의 Core/Seasonal/Return/Combat Window를 Seed로 배치.
- Reservation/Weight/Collision 처리.
### 1-6. EventRuntime
- Event 시작 조건 확인.
- Scene/Branch Node 진행.
- 1차 Job → 2차 Style → 3차 Basic → 4차 Deep → Result 구조 처리.
### 1-7. RelationResolver
- Familiarity와 TrustEvidence 별도 처리.
- Stage 승급 조건 검사.
### 1-8. DialogueVariantResolver
- NPC + Stage + Memory + Year + EventState를 읽어 미리 작성한 Variant 선택.
### 1-9. RewardResolver
- RewardDeck 조건 검사.
- Gold/Item/Access/Knowledge/Promise/Technique 등 결과 적용.
### 1-10. EndingResolver
- JobEvidence / StyleObservation / Stat / Relationship / Memory를 종합.
- 직업 결과 + Style 설명 + Evidence 회고 Variant 결정.
## 2. RunState v2 — 한 세이브가 기억해야 하는 것
```plain text
RunState
- saveVersion
- runId
- runSeed
- currentYear          // 1..5
- currentMonth         // 1..12, 표시상 3월 시작 매핑 가능
- halfMonthIndex       // 0..119
- activitySlotIndex    // 현재 반달 0..3
- onboardingState
- playerState
- calendarState
- relationStates[13]
- friendStates[3]
- jobEvidenceState
- styleState
- memoryState
- worldFlags
- locationStates
- eventStates
- expandedState
- rewardState
- historyLog
- debugVersionStamp
```
### 2-1. SaveVersion
- 데이터 구조 변경 시 반드시 증가.
- 개발 중 ScriptableObject/Data ID가 바뀌어도 Save Migration 가능하도록 ID는 안정적으로 유지.
## 3. PlayerState
```plain text
PlayerState
- gold
- fatigue
- energyBudgetCurrent
- stats[9]
- statXP[9]
- inventoryIds[]
- accessIds[]
- techniqueIds[]
- knowledgeIds[]
- birthday
```
### 3-1. Stat
- stat enum: STR/KNOW/AGI/CRAFT/OBS/EMPATHY/LEAD/CREATIVE/INTUITION 같은 내부 ID 후보.
- 표시명과 내부 ID 분리.
- 10 시작, 100 상한.
### 3-2. XP 계산
`NextXP(S)=8+floor((S-10)/2)`.
- Activity는 statXP를 추가.
- 임계 도달 시 반복 루프로 Stat 증가.
- 100 도달 후 XP overflow 처리 정책은 별도 결정하되 Stat은 100 고정.
## 4. ActivityModeData
```plain text
ActivityModeData
- modeId
- displayName
- description
- sortOrder
- defaultUnlockRule
- childCardQueryTags[]
- uiIconId
```
현행 Mode ID 후보:
- TRAIN_SELF
- WORK
- LEARN
- VISIT
- REST_HOME
- REST_FRIEND
- EXPLORE
- REQUEST_WORK
## 5. ActivityCardData
```plain text
ActivityCardData
- activityId
- modeId
- displayName
- ownerNpcId?
- locationId?
- seasonTags[]
- yearMin / yearMax
- requiredConditions[]
- forbiddenConditions[]
- goldDeltaBase
- energyCost
- fatigueDelta
- primaryStat?
- primaryXP
- secondaryStat?
- secondaryXP?
- familiarityDelta?
- repeatPolicy
- resultVariantSetId
- expandedCandidateIds[]
- rewardPreviewTags[]
- semanticTags[]
```
### 5-1. 중요한 제한
- ActivityCard에 JobEvidence를 기본 필드로 두지 않는다.
- Routine 반복만으로 직업 엔딩을 파밍하지 못하게 한다.
### 5-2. Work
- Gold = base wage × yearDifficultyMultiplier × statEfficiencyMultiplier.
- 반복 감쇠 없음.
### 5-3. Visit
- 같은 NPC 한 반달 1·2회만 Familiarity/Story Candidate 효과.
- 3회차부터 `visitDiminished=true`로 특별 효과 0.
## 6. UnlockCondition 공통형
모든 Activity/Event/Choice/Reward에서 같은 조건 표현을 재사용한다.
```plain text
Condition
- type
- key
- compare
- value
```
Type 후보:
- YEAR / SEASON / HALF_MONTH
- STAT
- GOLD
- FATIGUE
- NPC_STAGE
- FAMILIARITY
- TRUST_EVIDENCE_COUNT
- FLAG
- MEMORY_TAG
- EVENT_COMPLETED
- EVENT_NOT_SEEN
- ITEM
- ACCESS
- TECHNIQUE
- LOCATION_STATE
- CALENDAR_RESERVATION
### 6-1. 조건 설계 원칙
- `조건 불충족` 이유를 Debug Panel에서 설명 가능해야 한다.
- 플레이어 UI에 공개해야 할 Lock은 별도 `publicLockReason`으로 작성.
## 7. NPCRelationState v2
```plain text
NPCRelationState
- npcId
- familiarity
- trustEvidenceIds[]
- stage                 // 0..3
- memoryTags[]
- completedPersonalEventIds[]
- unlockedRewardIds[]
- promiseStates[]
- visitCountThisHalfMonth
- lastMeaningfulInteractionIndex
```
### 7-1. 폐기
- 단일 `relationshipPoints`가 Stage를 자동 결정하는 구조 폐기.
### 7-2. Stage 계산
- 0→1: Familiarity threshold.
- 1→2: Familiarity threshold + TrustEvidence ≥1.
- 2→3: Familiarity threshold + 복수 TrustEvidence 또는 지정 Personal/Promise condition.
- 정확 Familiarity 숫자는 후속 프로토타입에서 LOCK.
### 7-3. TrustEvidence
점수 1칸이 아니라 **근거 ID**를 저장한다.
예:
- TRUST_KEPT_DELIVERY_PROMISE
- TRUST_HANDLED_SHARED_RESOURCE
- TRUST_CORE_C05_RESPONSIBILITY
이 방식은 `왜 Stage2가 됐는지` 디버그·대사 Callback에 쓸 수 있다.
## 8. FriendState — 우리야·드보라·디모데
```plain text
FriendState
- friendId
- memoryTags[]
- growthFlags[]
- completedGrowthEvents[]
- recentSharedMoments[]
```
- relationship numeric field 없음.
- 친밀도 경쟁 없음.
## 9. MemoryState
```plain text
MemoryState
- globalTags[]
- eventMemoryRecords[]
- npcMemoryTagsByNpc
- friendMemoryTagsByFriend
- callbackConsumedIds[]
```
### 9-1. EventMemoryRecord
```plain text
EventMemoryRecord
- eventId
- year
- chosenResponsibilityId
- chosenMethodId
- depthReached       // METHOD/BASIC/DEEP
- primaryJobTag
- secondaryJobTags[]
- styleObservation?
- statUsed?
- resultStateId
- notableMemoryTags[]
```
### 9-2. 목적
- 엔딩 Evidence.
- NPC Callback.
- 후속 Core Variant.
- 플레이어가 실제로 한 행동을 개발자 Debug에서 추적.
## 10. JobEvidenceState
```plain text
JobEvidenceState
- scoreByJob[10]
- evidenceRecordsByJob[10][]
- primaryCountsByJob[10]
- secondaryCountsByJob[10]
```
### 10-1. 현재 주의
- 최종 가중치 수치는 20 Core 전역 감사 전까지 데이터화하되 `TUNING_PENDING` 상태.
- Runtime 구조는 점수와 Evidence Record를 둘 다 저장할 수 있어야 한다.
### 10-2. EvidenceRecord
- eventId.
- responsibilityId.
- resultState.
- primary/secondary weight.
- evidenceStrength.
- shortEndingRecallTextId.
## 11. StyleState
```plain text
StyleState
- counts {E,I,S,N,T,F,J,P}
- observations[]
```
### 11-1. StyleObservation
```plain text
- eventId
- methodId
- axis             // EI/SN/TF/JP
- side             // E or I etc
- weight           // 기본 1 후보
```
- 과거 축당 9회 하드코딩 금지.
- 20 Core Matrix 완성 뒤 Content Audit에서 균형 검증.
## 12. EventData v2
```plain text
EventData
- eventId
- eventType          // CORE/SEASONAL/RETURN/COMBAT/PERSONAL/EXPANDED
- title
- orderIndex?
- requiredYearRange
- allowedSeasonWindows[]
- fixedReservationRule?
- requiredConditions[]
- forbiddenConditions[]
- participationContextId
- physicalStateId
- castDefinitionId
- rootNodeId
- semanticTags[]
- oncePerRun
- calendarPriority
- callbackIds[]
```
### 12-1. EventData에 넣지 말 것
- `EventOwner라서 자동 캐스팅` 로직.
- NPC Bible 전문성 자동 추론.
- 런타임 LLM prompt.
이것은 Authoring 단계에서 검증 후 CastDefinition으로 이미 확정한다.
## 13. ParticipationContextData
```plain text
- whatPlayerWasDoing
- whyPlayerIsPresent
- whyPlayerCannotSimplyIgnore
- familiarityZeroVariantAllowed
- directRequestReason?
```
런타임 연산용이라기보다 QA/대본 데이터로 유지할 수 있다.
## 14. PhysicalStateData
```plain text
- locationId
- actorsInitialActions[]
- objectStates[]
- hazardStates[]
- availableTools[]
- knownFacts[]
- hiddenFacts[]
- escalationTimeline[]
- noActionOutcome
```
### 14-1. 이유
선택지를 만들면서 물리 상태가 변하는 것을 방지한다. Branch는 이 고정된 세계 상태에서 출발한다.
## 15. CastDefinitionData
```plain text
- anchorNpcId?
- supportNpcIds[]
- friendIds[]
- backgroundRoleTags[]
- phasePresenceIds[]?
```
- 일반 Major: Player + Anchor1 + Support0\~2.
- C19/C20은 Phase별 별도 Cast.
## 16. EventNode / Branch Node
공통 Graph를 권장한다.
```plain text
EventNode
- nodeId
- nodeType
- dialogueBlockId?
- choiceSetId?
- conditionBranches[]
- resultOps[]
- nextNodeId?
```
NodeType 후보:
- SCENE
- RESPONSIBILITY_CHOICE
- METHOD_CHOICE
- BASIC_STAT_CHECK
- BASIC_CHOICE
- DEEP_STAT_CHECK
- DEEP_CHOICE
- RESULT
- REWARD
- RECONVERGE
## 17. ResponsibilityChoiceData — 1차 Job
```plain text
ChoiceOption
- optionId
- displayText
- actionImageTag
- responsibilityOutput
- jobPrimary
- jobSecondary[]
- resultPreviewId?
- nextNodeId
```
- Stat requirement 금지.
- Style score 금지.
- 네 선택이 같은 결말의 표현 차이면 QA FAIL.
## 18. MethodChoiceData — 2차 Style
```plain text
- optionId
- displayText
- actionDescription
- styleAxis
- styleSide
- jobNeutral=true
- statGate=None
- nextNodeId
```
- 한 Branch에서 자연스러운 한 축을 우선.
- 기본 목표 4개 2:2이나 네 번째가 억지면 콘텐츠 QA가 우선.
## 19. Basic / Deep Stat Node
```plain text
StatDepthNode
- statId
- gateByYear[5]
- requiredCausalStateId
- passNodeId
- failResultNodeId
```
### 19-1. 핵심
- Gate를 넘었다고 사건에 없던 문제가 생성되지 않는다.
- `requiredCausalStateId`가 true일 때만 Stat 심화 Node에 접근.
- Deep은 Basic과 같은 statId만 허용.
## 20. ResultOperation — 결과를 하나의 공통 명령 목록으로
```plain text
ResultOperation
- opType
- target
- value
```
OpType 후보:
- ADD_GOLD
- ADD_STAT_XP
- ADD_FAMILIARITY
- ADD_TRUST_EVIDENCE
- ADD_MEMORY_TAG
- SET_FLAG
- SET_LOCATION_STATE
- SET_OBJECT_STATE
- ADD_JOB_EVIDENCE
- ADD_STYLE_OBSERVATION
- ADD_ITEM
- ADD_ACCESS
- ADD_TECHNIQUE
- ADD_KNOWLEDGE
- UNLOCK_ACTIVITY
- START_PROMISE
- COMPLETE_PROMISE
- QUEUE_CALLBACK
### 20-1. 장점
대본마다 별도 C# 코드를 쓰지 않고 같은 연산으로 결과를 적용한다.
## 21. WorldFlag / LocationState
### 21-1. WorldFlag
Boolean만으로 부족하면 Enum/StateValue를 허용.
예:
- C01_BRIDGE_STATE = TEMP_REINFORCED
- C05_WELL_STATE = RESTRICTED
- SIGNAL_TOWER_2 = DARK
### 21-2. LocationState
- locationId.
- stateTags\[\].
- discovered.
- temporaryAccess.
- persistentVisualVariantId?.
### 21-3. 목적
다음 방문·배경·Callback이 실제 세계 변화와 맞도록 한다.
## 22. CalendarState
```plain text
CalendarState
- eventPlacements[]
- birthdayReservations[5]
- festivalReservations[5]
- resolvedWindows[120]
```
### 22-1. EventPlacement
```plain text
- eventId
- halfMonthIndex
- placementWeightSnapshot
- placementReasonTags[]
- deferredFrom?
```
### 22-2. Calendar 생성 순서
1. 생일·새봄 Anchor Reservation.
2. Core 20 순서대로 eligible windows 산출.
3. Weight 적용 후 Seed 선택.
4. Seasonal.
5. Return.
6. Combat.
7. 충돌/유예 검증.
### 22-3. C01/C20
- C01 Y1 5월 후반 우선 Reservation.
- C20 Y5 12\~1월, 2월 Finale Aftermath 확보.
## 23. ExpandedState v2
```plain text
ExpandedState
- activeRunPoolIds[]
- dormantIds[]
- seenIds[]
- cooldownUntilById
- lastSelectedByNpc
- resolverHistory[]
```
### 23-1. HalfMonth Expanded Resolver
1. 4 Activity의 candidate union.
2. Conditions.
3. Active Pool.
4. Cooldown.
5. Narrative Load.
6. No Event roll.
7. Weighted selection max 1.
8. Resolver result Save.
## 24. NarrativeLoadBudget
큰 사건이 몰리는 것을 막는 별도 상태.
```plain text
NarrativeLoadState
- halfMonthIndex
- hasCore
- hasSeasonalMajor
- hasBirthdayFull
- hasExpanded
- majorCountThisMonth
```
- Core와 큰 Seasonal이 있으면 Expanded를 억제 가능.
## 25. RewardData
```plain text
RewardData
- rewardId
- category
- displayName
- ownerNpcId?
- requiredConditions[]
- resultOps[]
- usageTags[]
- futureCallbackIds[]
```
Category 후보:
- GOLD
- ITEM
- ACCESS
- KNOWLEDGE
- TECHNIQUE
- PROMISE
- INTRODUCTION
- PREPARATION_OPTION
## 26. DialogueData / Variant
```plain text
DialogueBlock
- blockId
- speakerId
- baseText
- variants[]
```
```plain text
DialogueVariant
- requiredStage?
- requiredMemoryTags[]
- forbiddenMemoryTags[]
- requiredYear?
- requiredFlags[]
- text
- priority
```
### 26-1. Variant Resolution
- 가장 구체적인 조건을 먼저.
- 같은 priority 충돌은 Authoring QA에서 금지.
- 조립식 문장을 런타임에 단어 단위로 합성하기보다 **장면 단위 자연스러운 완성 문장** 사용.
## 27. PromiseState
```plain text
PromiseState
- promiseId
- npcId
- status       // ACTIVE/KEPT/BROKEN/EXPIRED
- startIndex
- deadlineIndex?
- memoryOnResolve[]
```
MVP에서 관계 하락은 일상 취향 차이가 아니라 명시적 약속 처리 같은 제한적 사건에서만 검토.
## 28. HistoryLog — 디버그와 엔딩의 안전망
```plain text
HistoryRecord
- timestampIndex
- sourceType
- sourceId
- summaryKey
- resultOpsApplied[]
```
- 출시 UI 전체 노출이 아니라 Debug/회고 생성의 원자료.
## 29. EndingResolver v2
### 29-1. 입력
- JobEvidenceState.
- StyleState.
- EventMemoryRecord.
- Player Stat/Technique.
- NPC Stage/Memory.
- Friend GrowthFlag.
- Festival/Return/Final flags.
### 29-2. 직업
- 최종 알고리즘 수치는 20 Core JobEvidence Audit 후 LOCK.
- 반드시 점수 외 실제 Evidence record 확인 가능.
- 2직업 진짜 공동 1위 `가까운 두 길` 지원.
### 29-3. Style
- 20 Core Observation Matrix 기반.
- 거의 균형이면 강한 4글자 진단처럼 표현하지 않는다.
### 29-4. 역량
- 능력치/Technique은 직업 종류를 바꾸지 않고 같은 직업 엔딩의 수행 방식·완성도 Variant를 바꿈.
## 30. Authoring Data vs Runtime Data
<table fit-page-width="true" header-row="true">
<tr>
<td>자료</td>
<td>런타임이 직접 읽나?</td>
<td>용도</td>
</tr>
<tr>
<td>NPC Deep Bible</td>
<td>아니오</td>
<td>작가의 행동/Voice 예측</td>
</tr>
<tr>
<td>Deployment Contract</td>
<td>아니오</td>
<td>캐스팅 검증</td>
</tr>
<tr>
<td>Network Simulation</td>
<td>아니오</td>
<td>전역 QA</td>
</tr>
<tr>
<td>EventData</td>
<td>예</td>
<td>실제 장면 실행</td>
</tr>
<tr>
<td>Dialogue Variant</td>
<td>예</td>
<td>현재 상태에 맞는 대사 선택</td>
</tr>
<tr>
<td>MemoryTag/Flag</td>
<td>예</td>
<td>과거 선택 Callback</td>
</tr>
<tr>
<td>Job/Style 기록</td>
<td>예</td>
<td>엔딩 판정</td>
</tr>
</table>
## 31. Debug Panel 필수
개발 빌드에서 최소 다음을 실시간 확인:
- RunSeed.
- 현재 Year/Month/HalfMonth.
- 9 Stat + XP.
- Gold/Fatigue/Energy.
- NPC Familiarity/TrustEvidence/Stage.
- 현재 MemoryTag/WorldFlag.
- JobEvidence 10종 + Evidence source.
- Style E/I/S/N/T/F/J/P.
- 다음 Calendar Event 배치.
- Expanded 후보: Candidate → 탈락 이유 → Selected.
- Choice 잠금/Stat Depth 미진입 이유.
- 예상 Ending 후보.
## 32. 자동 QA 시뮬레이터 입력 Archetype
- 완전 랜덤.
- 균형 생활형.
- 일하기 집중형.
- 배우기 집중형.
- 관계/이야기 집중형.
- 탐방 집중형.
- 한 능력 극단 전문화.
- Gold 최소 소비형.
- Gold 적극 소비형.
### 32-1. 검사값
- 직업별 도달률.
- `가까운 두 길` 빈도.
- Style 축 편향/Job 상관.
- Stat Basic/Deep 실제 진입률.
- Gold 파산/과잉 잔액.
- NPC Stage2/3 도달 분포.
- Event 미노출률.
- Expanded 빈도.
- 특정 NPC 과다 Anchor.
- Save/Load deterministic 재현.
## 33. ID 명명 원칙 후보
- NPC_CHIEF_JETHRO / NPC_STOREKEEPER_JOANNA 같은 ID는 이름 변경 시 Save에 영향을 주므로 **기능 ID 고정**을 권장: `NPC_CHIEF`, `NPC_STOREKEEPER`.
- Event: `CORE_C01`, `SEASON_Y1_SPRING_01`, `EXP_MARTHA_03`.
- Memory: `MEM_C01_PRIORITIZED_SAFETY`.
- Flag: `FLAG_C01_BRIDGE_TEMP_RULE`.
- Reward: `RWD_HURAM_WORKBENCH_ACCESS`.
- Technique: `TECH_CART_LOAD_BALANCE_01`.
## 34. Content Validation before Import
각 데이터 Asset은 import/build 전 검사:
- 없는 ID 참조.
- 순환 nextNode 오류.
- 도달 불가능 Node.
- Result 없는 Branch.
- Style Choice 2:2 위반 경고(강제 에러는 아님).
- Deep stat이 Basic과 다른 능력 사용 → ERROR.
- 1차 Choice에 Stat requirement → ERROR.
- 2차 Choice에 Stat gate → ERROR.
- Expanded에 Core 필수 정보 → CONTENT ERROR.
- 같은 Dialogue priority + 같은 조건 충돌 → ERROR.
- C19/C20 동일 NPC 동시 Phase 배치 → ERROR/WARN.
## 35. 구현 우선순위
1. RunState + SaveVersion.
2. Condition evaluator.
3. ResultOperation executor.
4. ActivityData/Planner.
5. Stat/Gold/Fatigue/Relation.
6. RunSeed deterministic RNG wrapper.
7. Expanded Resolver.
8. Calendar Resolver.
9. Event Graph Runtime.
10. Dialogue Variant Resolver.
11. Job/Style/Memory 기록.
12. Debug Panel.
13. C01 Data Import.
14. Save/Load regression.
## 36. v2.0 EXIT 기준
- C01 전체를 하드코딩 없이 데이터만으로 처음→결과까지 실행 가능.
- 같은 Seed/같은 선택은 같은 Optional/Calendar 결과 재현.
- 1차·2차는 Stat과 독립.
- Basic/Deep 가변 깊이가 공통 Event Graph에서 작동.
- 요안나 Stage/Memory 같은 NPC Variant가 공통 Dialogue Resolver로 선택됨.
- Debug Panel에서 모든 숨은 판정 근거를 설명 가능.
<page url="https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec">11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception</page>
</content>
</page>
