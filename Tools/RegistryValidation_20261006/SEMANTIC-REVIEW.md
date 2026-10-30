# W1 C01/C02 semantic review — 2026-10-06

상태: 읽기 전용 소스·정본 대조. Production 코드, Core Asset, Owner Save, Notion을 변경하지 않았다. 이 문서의 분류는 검증 보고용이며 새로운 게임 Stable ID 등록이나 승인 대응표가 아니다. Compile·Unity Play·Save migration을 실행한 결과로 보고하지 않는다.

## 1. 검토 근거

- 프로젝트: D:/unity/project/UDT3/UDT3.
- 현행 Catalog/Bootstrap과 복수 CoreEvents C01/C02 Asset.
- CoreEventDefinition, CoreNode, ResponsibilityChoiceOption/Set, StyleChoiceOption/Set, StatGateData, ResultOperationData, CoreCompletionPayloadData.
- C01TestDataBuilder, C02TestDataBuilder, CoreEventCatalogBuilder.
- RunState, ActiveCoreEventState, EventMemoryRecord, JobEvidenceState/JobSelectionEvidenceRecord, StyleState/StyleObservationRecord, CoreEventResumeValidator, CoreEventRunner.
- Tools/Phase8Intake_20261006/IDENTITY-AUDIT.md 및 REGISTRY-DRY-RUN.md/json.
- Tools/WorkflowPlanning_20261006/WORKFLOW.md 및 DEPENDENCY-REVIEW.md.
- [최신 C01 결과·기억 연결표](https://app.notion.com/p/3f05072731a7815b839be18e2284adb4).
- [최신 C02 결과·기억 연결표](https://app.notion.com/p/3f05072731a7818785fef5be23bdffbd).
- [Save14→15 검토 명세](https://app.notion.com/p/3f05072731a781d0a357d7f0fd81dafe).
- 최신 선택 원문은 기존 Phase8 접수 감사에서 검증한 Phase7 OWNER LOCKED TXT와 대조한다. 표시 순번은 Stable Branch ID로 추정하지 않는다.

## 2. 현행 및 Historical 객체 경계

| 객체 | GUID | 분류·참조 |
|---|---|---|
| Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset | 170cee2b56ff4144cae55d21ad6b9af9 | Bootstrap의 eventCatalog, Default EV_CORE_C01 |
| Assets/_UDT3/Data/CoreEvents/C01_Test.asset | d8687768de025fa4ba1e44dcffeaee0c | Catalog current, Bootstrap coreEvent 및 DebugReader, LifeCoreSchedule_Test.asset의 C01 일정 |
| Assets/_UDT3/Data/CoreEvents/C02_Test.asset | 2736b5029e10d2c40a1d8d71e4f4b5de | Catalog current |
| Assets/_UDT3/Data/CoreEvent/C01_Test.asset | 7f782e30d4fd2a54895944d2aefeba54 | 단수 폴더의 Historical/미참조 초기 샘플. Assets의 scene/prefab/asset GUID 검색에서 참조 없음 |

Bootstrap 438~439행은 복수 폴더 C01과 Catalog를 참조한다. C01 DebugReader 참조는 Bootstrap 151행이다. Catalog의 CoreEvents는 두 객체뿐이다.

AssetDatabase.FindAssets("t:CoreEventDefinition") 전역 탐색에는 Historical C01도 나온다. 이를 EventId 중복 current 오류로 취급하면 오검출이다. 검증기는 **Catalog 기준 current graph**, **명시적인 Historical 객체**, **분류되지 않은 객체**를 별도로 보고해야 한다. 분류되지 않은 객체를 조용히 Historical로 취급해서는 안 된다. Historical 객체의 옛 ID 존재 자체와 current graph의 Tombstone 참조는 다르다.

현재 Historical C01은 8개 Node와 책임 Set 1개만 있으며 Style/Stat/Operation/Dialogue/Completion 컬렉션이 없다. 장래를 위한 보존 대상으로 기록한다. 이번 작업에서 삭제하거나 새 정본으로 덮어쓰지 않는다.

## 3. 실제로 접근 가능한 데이터 컬렉션

| current 객체 | Node | 책임 Set | Style Set | Stat Gate | Operation | Dialogue Block | Presentation Text | Completion Payload |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| C01 | 31 | 1 | 4 | 3 | 14 | 24 | 15 | 7 |
| C02 | 14 | 1 | 0 | 0 | 4 | 0 | 4 | 0 |

현행 C01은 선택·Gate 양쪽을 포함한 구조 탐색에서 31개 Node 전부 Opening에서 도달 가능하다. 참조하는 Node 중 정의가 없는 것은 없었다. C02는 13개 Node가 도달 가능하며, N_C02_RECONVERGE_90은 현행 graph에서 orphan이다. 이 Node는 Registry v5/v6에서 Historical/Tombstone으로 보존하는 옛 공통 종료 anchor다.

C02 Opening→ASSIGN→STATE→VISUAL_SEED→RESP 5개 Node와 책임 A/B/C/D의 ENTER→STYLE 8개 Node까지 도달한다. STYLE은 모두 NodeType=STYLE_CHOICE지만 ChoiceSetId가 비어 있고, Style Set도 없으며 다음 Node도 없다. 따라서 Foundation 책임 체크포인트 완료는 본문 전체 완주를 뜻하지 않는다. 빈 Style Set/Completion은 최신 정본 수용 보고에서 실제 공백으로 남겨야 한다.

C01 Completion Payload SourceResultNode 목록:

- N_C01_A_RESULT_BASIC_SKIPPED
- N_C01_A_RESULT_BASIC
- N_C01_A_RESULT_DEEP
- N_C01_B_RESULT_STYLE_ONLY
- N_C01_B_RESULT_BASIC
- N_C01_C_RESULT
- N_C01_D_RESULT

C01 Node.ResultOperationIds에 직접 들어 있는 Operation은 Job 4개와 공통 Memory 2개다. 나머지 Style Operation 8개는 Style 선택 API에서 sourceChoiceId/type로 조회한다. 직접 Node 참조가 없다는 이유만으로 미사용 또는 누락 Operation으로 판정하면 안 된다.

## 4. C01 현재 의미 tuple

tuple을 다음처럼 읽는다.

(eventId, responsibilityChoiceId, branchId, jobId, styleChoiceSetId, axis, sides, stat depth, result flow)

| current Branch | 책임 Choice → Job | Style Set → Axis/Side | Stat | 책임 진입 |
|---|---|---|---|---|
| A | CHO_C01_RESP_A → JOB_ARTISAN | SET_C01_A_STYLE_JP → AXIS_JP / STYLE_J, STYLE_P | STAT_CRAFT BASIC16, DEEP28 | N_C01_A_APPROACH |
| B | CHO_C01_RESP_B → JOB_GUARDIAN | SET_C01_B_STYLE_SN → AXIS_SN / STYLE_S, STYLE_N | STAT_STAMINA BASIC16, DEEP 없음 | N_C01_B_APPROACH |
| C | CHO_C01_RESP_C → JOB_TRADER | SET_C01_C_STYLE_JP → AXIS_JP / STYLE_J, STYLE_P | 없음 | N_C01_C_APPROACH |
| D | CHO_C01_RESP_D → JOB_MESSENGER | SET_C01_D_STYLE_TF → AXIS_TF / STYLE_T, STYLE_F | 없음 | N_C01_D_APPROACH |

현재 Job Operation tuple은 각 OP_C01_[A/B/C/D]_ADD_JOB / ADD_JOB_SELECTION / 위 Job / EV_CORE_C01 / 위 책임 Choice다.

현재 A Style Operation은 OP_C01_A_STYLE_J/P / ADD_STYLE_OBSERVATION / AXIS_JP / STYLE_J/P / CHO_C01_A_STYLE_J/P다. 현재 B는 OP_C01_B_STYLE_S/N / AXIS_SN / STYLE_S/N / CHO_C01_B_STYLE_S/N다. C/D는 위 Job 의미와 정본 축이 유지된다.

실제 위치: C01 Asset 503행 책임, 543행 Style, 656행 Stat Gate, 699행 Operation, 1962행 이후 Completion Payload. Builder는 BuildResponsibilityChoices 2269행, BuildStyleChoices 2315행, BuildStatGates 2188행, BuildResultOperations 2419행에 대응한다.

## 5. C01 최신 정본 target tuple과 공백

| 책임 의미를 기준으로 비교 | current | 최신 정본 목표 | 판단 |
|---|---|---|---|
| 장인 | JOB_ARTISAN / AXIS_JP / CRAFT16·28 | JOB_ARTISAN / AXIS_SN / CRAFT16·28 | Method 축 충돌 |
| 수호자 | JOB_GUARDIAN / AXIS_SN / STAMINA16 | JOB_GUARDIAN / AXIS_JP / STAMINA16 | Method 축 충돌 |
| 상인 | JOB_TRADER / AXIS_JP / Stat 없음 | 동일 | 의미 유지 |
| 전령 | JOB_MESSENGER / AXIS_TF / Stat 없음 | 동일 | 의미 유지 |

**target의 책임 의미·직업·축·능력치는 확정되어 있지만, 이번 근거에서 최신 장인/수호자를 기존 A/B Stable 문자열에 연결하는 승인 변환표는 발견하지 못했다.** 최신 TXT의 표시 1=수호자·2=장인을 보고 기존 A/B Choice ID를 교환하지 않는다. 기존 장인의 JP 선택 이력을 수호자의 JP 이력으로 해석하거나, 이전 S/N 기록을 새 장인의 선택으로 이름만 바꾸는 것도 금지다.

검증 보고는 Job 의미를 기준으로 current 축과 canon 목표 축을 비교할 수 있다. 다만 target Style Set/Choice/Operation/Node exact ID를 임의 생성하거나 현재 ID의 의미 재사용을 확정하는 것은 W1 범위가 아니다. 현재 CHO_C01_RESP_A/B, SET_C01_A_STYLE_JP, SET_C01_B_STYLE_SN 및 관련 Operation/Result/Callback은 **의미 충돌 보고 대상**이지 전체 Tombstone 선언이 승인된 문자열 목록은 아니다.

결과·기억 층의 확정 규칙:

- 수호자 BASE/BASIC, 장인 BASE/BASIC/DEEP, 상인·전령 BASE만 기록한다.
- 실제 선택한 가이오 Branch Memory 1개만 기록한다.
- 공통 MEM_C01_WATERWAY_RESPONSIBILITY와 MEM_C01_NAME_RECOGNIZED_LOCAL을 유지한다.
- Reward NONE, 자동 Trust/카드 지급 없음.
- 최신 Wiring의 GUARDIAN_BASE 같은 authoring 상태 이름을 새 RES_* Stable ID로 추정하지 않는다.

## 6. C02 현재 의미 tuple와 최신 목표

| Branch | 현재 로컬 tuple | 최신 목표 tuple |
|---|---|---|
| A | CHO_C02_RESP_A / JOB_ARTISAN / OP_C02_A_ADD_JOB / N_C02_A_ENTER / Style·Stat 없음 | 장인 JP / OP_C02_A_ADD_JOB / Craft16·28 |
| B | CHO_C02_RESP_B / JOB_GUARDIAN / OP_C02_B_ADD_JOB / N_C02_B_ENTER / Style 없음 | 지도자 TF / OP_C02_B_ADD_JOB_LEADER / Stat 없음 |
| C | CHO_C02_RESP_C / JOB_TRADER / OP_C02_C_ADD_JOB / N_C02_C_ENTER / Style 없음 | 상인 EI / OP_C02_C_ADD_JOB / Stat 없음 |
| D | CHO_C02_RESP_D / JOB_INVENTOR / OP_C02_D_ADD_JOB / N_C02_D_ENTER / Style 없음 | 전령 JP / OP_C02_D_ADD_JOB_MESSENGER / Stat 없음 |

현재 Job Operation 4개는 모두 Type=ADD_JOB_SELECTION, SourceEvent=EV_CORE_C02, SourceChoice=해당 CHO_C02_RESP_*, Key=위 current Job이며 Value는 빈 문자열이다. 각 ENTER의 ResultOperationIds가 해당 Operation을 참조한다.

정본에 exact spelling이 있는 target Style 목록:

- A: SET_C02_A_STYLE_JP; CHO_C02_A_STYLE_J/P; OP_C02_A_STYLE_J/P.
- B: SET_C02_B_STYLE_TF; CHO_C02_B_STYLE_T/F; OP_C02_B_STYLE_T/F.
- C: SET_C02_C_STYLE_EI; CHO_C02_C_STYLE_E/I; OP_C02_C_STYLE_E/I.
- D: SET_C02_D_STYLE_JP; CHO_C02_D_STYLE_J/P; OP_C02_D_STYLE_J/P.

여기에서 J/P, T/F 등 슬래시는 표의 축약 표현이다. 실제 exact ID 목록은 Registry 원문에 있는 두 개 문자열 각각을 사용하며 슬래시를 포함한 새 ID를 만들지 않는다. B TF/C EI는 v6 REVIEW의 명시 목표, A/D JP와 새 B/D Job Operations는 이전 승인 v5 근거가 있다. W1이 v6 전체를 LOCK하는 것은 아니다.

반드시 분리할 세 시대:

1. 로컬 v1 Foundation: B 수호자, D 발명가, Style list 빈 상태.
2. 이전 v2 문서: B 지도자 EI, C 상인 JP, D 전령 JP.
3. Phase7 최신: B 지도자 TF, C 상인 EI, D 전령 JP.

따라서 v6의 B EI/C JP Tombstone을 로컬 current Asset에서 발견했다고 보고하면 틀리다. 현재 파일에서 실제 발견되는 Tombstone은 OP_C02_B_ADD_JOB, OP_C02_D_ADD_JOB, JOB_INVENTOR, N_C02_RECONVERGE_90이다. JOB_GUARDIAN 자체는 current Job10의 유효 값이며, **C02 B에서 뜻이 달라졌다는 맥락 충돌**이다.

C02 target의 확정 completion은 MEM_C02_NAMED_ZONE_COMPLETED이며 지워진 제작 흔적은 Visual Seed만 남긴다. Branch History Tag 4개는 후보이고, JOANNA-CB4/자동 카드/자동 Trust/Reward를 새로 확정하지 않는다.

## 7. generic Validator가 사용할 실제 API와 함정

| 검증 대상 | 실제 데이터/API |
|---|---|
| current 집합 | CoreEventCatalog.CoreEvents, DefaultEventId, FindEvent / FindDefaultEvent |
| definition 식별·컬렉션 | EventId, CoreOrder, OpeningNodeId, Nodes, ResponsibilityChoiceSets, StyleChoiceSets, StatGates, ResultOperations, DialoguePresentationBlocks, PresentationTexts, CompletionPayloads |
| 책임 참조 | ResponsibilityChoiceSet.Options → ChoiceId, BranchId, JobId, NextNodeId; node.ChoiceSetId가 해당 Set을 참조 |
| Style | StyleChoiceSet.ChoiceSetId, BranchId, Axis, OptionLeft/Right; Option.ChoiceId, StyleSide, NextNodeId |
| Gate | STAT_GATE_*의 node.ConditionRoutes[0] → definition.FindStatGate(); gate.EnabledNextNodeId/LockedNextNodeId가 분기 |
| Operation | FindResultOperation(node.ResultOperationIds[i]) 또는 FindResultOperationBySourceChoice(option.ChoiceId, AddStyleObservation) |
| Dialogue | FindDialoguePresentationBlockForNode(node): DialogueBlockId 우선, 없거나 조회 실패 시 SourceNodeId==node.NodeId fallback |
| Presentation Text | FindPresentationText(sourceId), SourceId/Text. 빈 DisplayTextKey만 보고 모든 선택 문구가 없다고 판정하지 않음 |
| Completion | FindCompletionPayload(sourceResultNodeId) → ResultStateId, StatVariantId, notable/Reveal 목록, NPC memory tuple |
| Stable String | StableId.Value. enum ordinal은 권위값이 아님 |

위 조건들은 Runtime 기존 규칙을 읽어 작성했다. 검증기에 C02 특수 실행 규칙을 넣으라는 제안이 아니다. Canon tuple 기대값과 current/Historical 분류는 별도 content/manifest로 주고 common validator는 비교·분류만 수행하는 방식이 적절하다.

CoreNode.SceneLocationId는 이미 존재한다. CoreEventDefinition.locationId와 중앙 CORE_CONTENT_SCHEMA_VERSION은 아직 발견하지 못했다. W1에서 schema2 fallback이 이미 구현된 것으로 판정하지 않는다.

Assets/_UDT3 검색에서 enumStableIds라는 정확한 필드·클래스·파일은 발견하지 못했다. 실제 finite ID 규칙은 ResultOperationTypeIds/CoreNodeTypeIds와 PlayerState의 AddStat 문자열 목록 같은 분산 코드 및 Notion 중앙 Registry에 있다. W1 새 Registry manifest와 기존 분산 상수의 이름을 혼동하지 않는다.

## 8. Save14의 현재 의미 검사 범위와 공백

RunState.CurrentSaveVersion=14. 현재 TryUpgradeLegacyVersion는 기존 생활/NPC v3~13 이행을 다루며, Phase7 Core 의미 이행은 없다.

CoreEventResumeValidator.TryValidate는 다음만 검사한다.

- definition/state null, SaveVersion 일치
- CurrentEventId와 Definition.EventId, ActiveCore.EventId 일치
- 필수 child state/PlayerName 존재
- CurrentNodeId가 해당 definition에 존재
- EventMemory 존재 여부와 EventCompleted 일치
- COMPLETE Node와 완료 여부 일치

**책임 Choice→Job→Method 축→Stat→Result 의미 일치, Content/Registry version provenance, deprecated Observation 계산 제외는 검사하지 않는다.** 같은 Choice/Node 문자열이 남아 있으면 다른 시대의 의미 저장도 기본 검사만으로 통과할 수 있다.

실제 source record:

- JobSelectionEvidenceRecord: OperationId, EventId, ResponsibilityChoiceId, JobId.
- StyleObservationRecord: OperationId, EventId, StyleChoiceId, Axis, Side, Weight.
- ActiveCoreEventState: 선택 책임·Job·StyleChoice·Axis/Side·StatDepth/StatId·ResultNode.
- EventMemoryRecord: 위 의미 + CoreOrder, StatVariantId, ResultStateId, NotableMemoryTags, StoryRevealIds, CompletedAtHalfMonthIndex.

모든 record에 current calculation eligibility/provenance/version 필드가 있는 것은 아니다. JobEvidenceState.GetSelectedCount는 JobId 일치 record를 단순 집계하고, StyleState.GetCount는 누적 count cache를 읽는다. 현재 불일치 기록을 제외하는 기능이 존재한다고 보고하면 안 된다.

JobEvidenceState는 동일 Operation 및 동일 Event의 두 번째 Primary Job을 막는다. StyleState도 동일 Operation/동일 Event의 두 번째 Style을 막는다. 따라서 옛 C02 B 수호자 receipt를 보존한 채 새 지도자 Operation을 다시 실행하는 것만으로 안전한 이행이 이루어지지 않는다. 새 OperationId여도 EVENT_ALREADY_HAS_PRIMARY_JOB이 된다. branch-local rollback/provenance·현재 계산 제외·receipt 관리 전략이 실제로 필요하다.

Save D는 이전 v2 B EI/C JP와 C08 Bard TF, Inventor 제외를 다루지만 아래 두 로컬 상황은 아직 충분히 닫히지 않았다.

- C01 A 장인 JP/B 수호자 SN의 active/completed 이력 처리.
- 현재 로컬 C02 v1 B 수호자→지도자 및 D 발명가→전령의 책임 의미 변경. A/D 축 동일이라는 v2 기반 규칙을 로컬 v1 D에 그대로 적용할 수 없음.

JOB_INVENTOR를 JOB_ALCHEMIST 또는 JOB_MESSENGER로 자동 alias하지 않는다. Raw history와 완료한 사건/자원/관계를 보존하고 현재 진단 계산에서 유효성만 별도로 판단해야 한다. W1은 fixture 없이 이를 자동변환하지 않는다.

## 9. 격리 검사에 쓸 runner 진입점

실제 공개 API:

- CoreEventRunner.TryInitializeMemorySession(CoreEventDefinition definition, RunState initialState, out string reason).
- CoreEventRunner.TryInitializeOwnedSession(CoreEventDefinition definition, RunState state, bool resume, Func<RunState,string,bool> checkpointWriter, out string reason).

두 API는 inactive·uninitialized GameObject를 요구한다. 신규 in-memory 세션은 clean opening/uncompleted state를 요구하며, owned resume은 Restore의 기존 노드 Operation을 재실행하지 않는다. 가짜 BeginSession API를 사용하거나 Owner Save에 default disk fallback이 연결되게 하지 않는다.

W1의 Editor validator는 이 API 호출 자체가 필요 없는 읽기 전용 객체 검사로 구현할 수 있다. 이후 C01/C02 격리 fixture는 위 실제 API를 사용한다.

## 10. W1 보고·수용 기준

- Registry 구조 중복/namespace/승인·후보·Tombstone 분류 검사는 독립 단위로 검증한다.
- 기존 승인 NPC/Life ID를 107개 dry-run 표 밖이라는 이유로 미승인 또는 삭제 대상으로 되돌리지 않는다.
- current C02의 실제 Tombstone과 graph 공백, C01의 의미 drift를 오류/공백으로 보존한다.
- Historical C01의 미완성 참조는 Historical 진단으로 분리하고 current Catalog 오류 수를 오염시키지 않는다.
- 반대로 current C02를 검사에서 제외하거나 Legacy ID를 Active로 바꾸어 오류 0을 만들지 않는다.
- W1 validator 구현 자체의 검증 성공과 current Data 수용 검증 실패를 각각 보고한다.
- target exact ID/의미 이동 정책이 없는 곳은 Canon Handoff Gap으로 남긴다.
- SaveVersion은 14 유지. Core Data와 Owner Save를 변경하지 않는다.

