# 13 NPC 일반 방문 연결 검토 — 2026-10-03

> 후속 상태: Owner가 **“120개 ID 채택 승인”**으로 아래 후보 전부를 채택했다. [승인 대장](NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json), [현재 구현 상태](NPC13-IMPLEMENTATION-HANDOFF-20261003.md). 아래는 채택 전 검토 원문이며 CANDIDATE 파일은 검토 이력으로 보존한다.

**신규 영구 ID 120개는 모두 승인 전 후보다. 등록·Unity 반영·Save 쓰기를 하지 않았다.**
대사 콘텐츠는 기존 2026-09-30 전체 승인과 최종 패치를 유지한다. 대사 재승인 요청이 아니라 저장에서 참조할 12장면·72진행 노드·36선택 ID의 채택 대상이다.

## 다음 구현 범위

기존 가이오 첫 일반 방문과 같은 구조로 나머지 12명의 첫 일반 방문을 준비했다. 이드로의 게임 시작 필수 온보딩은 제외하고 `IDRO-1F`만 포함한다. 각 장면은 도입 → 원문 선택3개 → 선택한 응답 하나 → 공통 마무리 순서다.
가장 작은 실제 연결 단위는 뵈뵈 첫 일반 방문 1장면(10개 ID)이다. 12장면 전체 후보는 120개다. 일괄 채택하더라도 1장면 검증 후 같은 형식을 차례로 확장한다.

## 현재 Runtime에서 이미 지원하는 범위

- `RoutineDialogueDefinition`: 선택 노드 정확히1개·End 정확히1개·순환 없음·빈 대사 없음·모든 분기 도달 검사.
- `RoutineDialogueSession`: 활동 정산 receipt 소유권, 실제 Stage0, 알려진 대화 이력, 해당 NPC 첫 대화 여부, 중복 완료 방지, 선택·대사 위치 저장/재개.
- 완료 효과는 기존 `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`만 재사용한다. 메뉴/방문카드 클릭·Core 완료는 대화 완료로 기록하지 않는다.
- 새 Operation·Memory·Trust·전역 NPC ID를 만들지 않는다. 저장 구조를 바꾸지 않는 범위이므로 이 후보는 SaveVersion9 유지다.

## 이미 LOCK된 값과 남은 조건

| 항목 | 판정 |
|---|---|
| 13 NPC 및 방문활동 ID·PLAYER·일반 대화 완료 태그 | 기존 Registry/Owner 승인 재사용 |
| 첫 방문 대사·선택·분기·명시 연출 | 기존 CONTENT LOCK 원문만 사용 |
| 나머지12 첫 방문 Scene/Node/Choice Stable ID | 아래120개 후보, Owner 채택 전 등록 금지 |
| 같은 NPC 방문1·2회 효과,3회부터 효과0 | 관계 정본 LOCK. 이번 첫 방문 runner가 관계 효과를 지급한다는 뜻 아님 |
| Familiarity 정확 threshold·승급식·최초Trust 경로 | 미확정. 새 수치·Core 자동Trust 부여 금지 |
| 첫 필수 온보딩 이후라는 실제 상태·NPC 부재/긴급업무·장면 상황 | 현재 프로토타입은 명시 입력. 최종게임 상태 공급 필요 |
| 이드로·루디아 도입의 주민 발화 | 원문 그대로 보존. `LOCAL:resident`는 그 장면 안의 표시 역할이며 14번째 NPC/영구ID가 아님 |

주민 표시 역할은 `RoutineDialogueLine.speakerId`의 로컬 토큰으로만 둔다. 현재 Save는 definition.npcId와scene/node/choice를 저장하고 행의speakerId를 저장하지 않는다. NPC 관계·기억·초상화 조회에 이 토큰을 사용하지 않는다. 실제 데이터 채택 시 generic 표시 역할 계약을 문서화해야 한다.

## 장면별 후보와 분기 연결

| NPC / 원고 | 후보 Scene | 신규 수 | 원문 출처 |
|---|---|---:|---|
| 이드로 / IDRO-1F | `DLG_CHIEF_FIRST_VISIT` | 10 | 개발 단계 확인 채팅PDF 394,395쪽 |
| 뵈뵈 / PHOEBE-F | `DLG_HERBALIST_FIRST_VISIT` | 10 | 개발 단계 확인 채팅PDF 322,323쪽 |
| 브나야 / BEN-F | `DLG_GUARD_FIRST_VISIT` | 10 | 통합v0.5 PDF 47쪽 |
| 바룩 / BARUCH-F | `DLG_SCRIBE_FIRST_VISIT` | 10 | 통합v0.5 PDF 85쪽 |
| 요안나 / JOANNA-F | `DLG_STOREKEEPER_FIRST_VISIT` | 10 | 통합v0.5 PDF 124쪽 |
| 루디아 / LYDIA-F | `DLG_MERCHANT_FIRST_VISIT` | 10 | 통합v0.5 PDF 7,8쪽 |
| 마르다 / MARTHA-F | `DLG_INNKEEPER_FIRST_VISIT` | 10 | 통합v0.5 PDF 162쪽 |
| 후람 / HURAM-F | `DLG_BLACKSMITH_FIRST_VISIT` | 10 | 통합v0.5 PDF 199쪽 |
| 다비다 / TABITHA-F | `DLG_TAILOR_FIRST_VISIT` | 10 | 통합v0.5 PDF 237쪽 |
| 디도 / TITUS-F | `DLG_INSTRUCTOR_FIRST_VISIT` | 10 | 통합v0.5 PDF 275쪽 |
| 에단 / ETHAN-F | `DLG_HUNTER_FIRST_VISIT` | 10 | 에단v0.6 전문TXT |
| 로다 / RHODA-F | `DLG_MUSICIAN_FIRST_VISIT` | 10 | 통합v0.5 PDF 351쪽 |

### 이드로 — 첫 일반 방문

`N_CHIEF_FIRST_VISIT_OPEN` → `N_CHIEF_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 다들 자기 할 일이 있는 것 같아요.<br>`CH_CHIEF_FIRST_VISIT_VILLAGE_WORK` | `N_CHIEF_FIRST_VISIT_REPLY_01` → `N_CHIEF_FIRST_VISIT_CLOSE` |
| 촌장님은 평소에 무슨 일을 하세요?<br>`CH_CHIEF_FIRST_VISIT_CHIEF_WORK` | `N_CHIEF_FIRST_VISIT_REPLY_02` → `N_CHIEF_FIRST_VISIT_CLOSE` |
| 아직 잘 모르겠어요. 그냥 여기저기 다녀보고 있어요.<br>`CH_CHIEF_FIRST_VISIT_LOOKING_AROUND` | `N_CHIEF_FIRST_VISIT_REPLY_03` → `N_CHIEF_FIRST_VISIT_CLOSE` |

### 뵈뵈 — 문턱에 들어온 풀 향

`N_HERBALIST_FIRST_VISIT_OPEN` → `N_HERBALIST_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| “오늘은 이야기하러 왔어요.”<br>`CH_HERBALIST_FIRST_VISIT_TALK` | `N_HERBALIST_FIRST_VISIT_REPLY_01` → `N_HERBALIST_FIRST_VISIT_CLOSE` |
| “이 풀들은 방금 가져오신 거예요?”<br>`CH_HERBALIST_FIRST_VISIT_FRESH_HERBS` | `N_HERBALIST_FIRST_VISIT_REPLY_02` → `N_HERBALIST_FIRST_VISIT_CLOSE` |
| “구경해도 돼요?”<br>`CH_HERBALIST_FIRST_VISIT_LOOK_AROUND` | `N_HERBALIST_FIRST_VISIT_REPLY_03` → `N_HERBALIST_FIRST_VISIT_CLOSE` |

### 브나야 — 초소의 열린 쪽

`N_GUARD_FIRST_VISIT_OPEN` → `N_GUARD_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 저 안내판은 언제 세우는 거예요?<br>`CH_GUARD_FIRST_VISIT_SIGN` | `N_GUARD_FIRST_VISIT_REPLY_01` → `N_GUARD_FIRST_VISIT_CLOSE` |
| 길에서 이상한 걸 보면 여기에 말씀드리면 되나요?<br>`CH_GUARD_FIRST_VISIT_REPORT` | `N_GUARD_FIRST_VISIT_REPLY_02` → `N_GUARD_FIRST_VISIT_CLOSE` |
| 지금은 지나가는 중이에요.<br>`CH_GUARD_FIRST_VISIT_PASSING` | `N_GUARD_FIRST_VISIT_REPLY_03` → `N_GUARD_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 평상시 첫 일반 방문. 통행 재개가 실제 확인된 길. 플레이어를 외지인이나 기존 말동무로 단정하지 않는다.

### 바룩 — 잉크가 마르는 동안

`N_SCRIBE_FIRST_VISIT_OPEN` → `N_SCRIBE_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 여기에는 어떤 기록이 있어요?<br>`CH_SCRIBE_FIRST_VISIT_RECORDS` | `N_SCRIBE_FIRST_VISIT_REPLY_01` → `N_SCRIBE_FIRST_VISIT_CLOSE` |
| 기록을 찾으려면 무엇부터 말씀드리면 돼요?<br>`CH_SCRIBE_FIRST_VISIT_FIND_RECORDS` | `N_SCRIBE_FIRST_VISIT_REPLY_02` → `N_SCRIBE_FIRST_VISIT_CLOSE` |
| 저 안내문을 가까이서 봐도 되나요?<br>`CH_SCRIBE_FIRST_VISIT_READ_NOTICE` | `N_SCRIBE_FIRST_VISIT_REPLY_03` → `N_SCRIBE_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 초기 안면 수준. 지금 읽을 수 있는 공개 문서만 보여준다. 열람 문의가 구매·활동 등록이 되지 않는다.

### 요안나 — 창고 문 앞에서

`N_STOREKEEPER_FIRST_VISIT_OPEN` → `N_STOREKEEPER_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 물건이 필요한데, 여기서 여쭤보면 되나요?<br>`CH_STOREKEEPER_FIRST_VISIT_ASK_SUPPLIES` | `N_STOREKEEPER_FIRST_VISIT_REPLY_01` → `N_STOREKEEPER_FIRST_VISIT_CLOSE` |
| 안에 있는 걸 조금 구경해도 되나요?<br>`CH_STOREKEEPER_FIRST_VISIT_LOOK_AROUND` | `N_STOREKEEPER_FIRST_VISIT_REPLY_02` → `N_STOREKEEPER_FIRST_VISIT_CLOSE` |
| 상자마다 붙은 표시는 무슨 뜻이에요?<br>`CH_STOREKEEPER_FIRST_VISIT_LABELS` | `N_STOREKEEPER_FIRST_VISIT_REPLY_03` → `N_STOREKEEPER_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 기존 주민이지만 사적인 방문은 낯선 초기 관계. 공개 물자 정보만 안내하고 출고·구매를 자동 처리하지 않는다.

### 루디아 — 구경도 손님

`N_MERCHANT_FIRST_VISIT_OPEN` → `N_MERCHANT_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 저 천은 마을에서 만든 건가요?<br>`CH_MERCHANT_FIRST_VISIT_LOCAL_CLOTH` | `N_MERCHANT_FIRST_VISIT_REPLY_01` → `N_MERCHANT_FIRST_VISIT_CLOSE` |
| 살 건 아직 못 정했어요. 조금 둘러볼게요.<br>`CH_MERCHANT_FIRST_VISIT_BROWSE` | `N_MERCHANT_FIRST_VISIT_REPLY_02` → `N_MERCHANT_FIRST_VISIT_CLOSE` |
| 지금 없는 물건도 부탁드릴 수 있어요?<br>`CH_MERCHANT_FIRST_VISIT_REQUEST_ITEM` | `N_MERCHANT_FIRST_VISIT_REPLY_03` → `N_MERCHANT_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 같은 마을에서 안면은 있을 수 있으나 사적인 대화는 아직 익숙하지 않다.

### 마르다 — 문 안쪽의 자리

`N_INNKEEPER_FIRST_VISIT_OPEN` → `N_INNKEEPER_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 묵지 않아도 식사할 수 있나요?<br>`CH_INNKEEPER_FIRST_VISIT_MEAL` | `N_INNKEEPER_FIRST_VISIT_REPLY_01` → `N_INNKEEPER_FIRST_VISIT_CLOSE` |
| 잠깐 앉았다 가도 괜찮을까요?<br>`CH_INNKEEPER_FIRST_VISIT_SEAT` | `N_INNKEEPER_FIRST_VISIT_REPLY_02` → `N_INNKEEPER_FIRST_VISIT_CLOSE` |
| 여행자들이 많이 머무는 곳인가요?<br>`CH_INNKEEPER_FIRST_VISIT_TRAVELERS` | `N_INNKEEPER_FIRST_VISIT_REPLY_03` → `N_INNKEEPER_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 현재 공용 좌석 여유. 식사·숙박은 별도 서비스 확인 전 구매하지 않는다. 여행자 사생활을 공개하지 않는다.

### 후람 — 불에서 한 걸음 떨어져

`N_BLACKSMITH_FIRST_VISIT_OPEN` → `N_BLACKSMITH_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 저렇게 작은 부품도 만드세요?<br>`CH_BLACKSMITH_FIRST_VISIT_SMALL_PARTS` | `N_BLACKSMITH_FIRST_VISIT_REPLY_01` → `N_BLACKSMITH_FIRST_VISIT_CLOSE` |
| 고장 난 물건은 먼저 보여드리면 되나요?<br>`CH_BLACKSMITH_FIRST_VISIT_REPAIR` | `N_BLACKSMITH_FIRST_VISIT_REPLY_02` → `N_BLACKSMITH_FIRST_VISIT_CLOSE` |
| 일하시는 걸 구경해도 돼요?<br>`CH_BLACKSMITH_FIRST_VISIT_WATCH_WORK` | `N_BLACKSMITH_FIRST_VISIT_REPLY_03` → `N_BLACKSMITH_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 초기 관계. 대장간의 실제 손님 구역. 수리·학습 수락과 결제를 자동 처리하지 않는다.

### 다비다 — 가위보다 먼저 인사

`N_TAILOR_FIRST_VISIT_OPEN` → `N_TAILOR_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 가방도 고치세요?<br>`CH_TAILOR_FIRST_VISIT_BAG_REPAIR` | `N_TAILOR_FIRST_VISIT_REPLY_01` → `N_TAILOR_FIRST_VISIT_CLOSE` |
| 만드시는 걸 구경해도 되나요?<br>`CH_TAILOR_FIRST_VISIT_WATCH_WORK` | `N_TAILOR_FIRST_VISIT_REPLY_02` → `N_TAILOR_FIRST_VISIT_CLOSE` |
| 옷은 고칠 곳을 정해 와야 하나요?<br>`CH_TAILOR_FIRST_VISIT_ALTERATION` | `N_TAILOR_FIRST_VISIT_REPLY_03` → `N_TAILOR_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 첫 일반 방문의 초기 안면 수준. PC 과거 수선·구매·친밀 이력 없음. 타인 의상에 담긴 사적 사연은 공개하지 않는다.

### 디도 — 연습하지 않는 방문

`N_INSTRUCTOR_FIRST_VISIT_OPEN` → `N_INSTRUCTOR_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 여기서는 어떤 걸 배우나요?<br>`CH_INSTRUCTOR_FIRST_VISIT_LESSONS` | `N_INSTRUCTOR_FIRST_VISIT_REPLY_01` → `N_INSTRUCTOR_FIRST_VISIT_CLOSE` |
| 잠깐 구경하고 가도 될까요?<br>`CH_INSTRUCTOR_FIRST_VISIT_WATCH` | `N_INSTRUCTOR_FIRST_VISIT_REPLY_02` → `N_INSTRUCTOR_FIRST_VISIT_CLOSE` |
| 연습하려면 먼저 말씀드리면 되나요?<br>`CH_INSTRUCTOR_FIRST_VISIT_ASK_TRAINING` | `N_INSTRUCTOR_FIRST_VISIT_REPLY_03` → `N_INSTRUCTOR_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.

### 에단 — 문밖의 흙

`N_HUNTER_FIRST_VISIT_OPEN` → `N_HUNTER_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 바깥에 다녀오셨어요?<br>`CH_HUNTER_FIRST_VISIT_OUTSIDE` | `N_HUNTER_FIRST_VISIT_REPLY_01` → `N_HUNTER_FIRST_VISIT_CLOSE` |
| 여기서는 어떤 일을 하세요?<br>`CH_HUNTER_FIRST_VISIT_WORK` | `N_HUNTER_FIRST_VISIT_REPLY_02` → `N_HUNTER_FIRST_VISIT_CLOSE` |
| 손질하시는 걸 잠깐 봐도 될까요?<br>`CH_HUNTER_FIRST_VISIT_WATCH_MAINTENANCE` | `N_HUNTER_FIRST_VISIT_REPLY_03` → `N_HUNTER_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 외곽 작업공간에 에단이 실제로 돌아와 장비를 손질 중이다. 과거 친분·구매·동행은 가정하지 않는다.

### 로다 — 노래 사이의 인사

`N_MUSICIAN_FIRST_VISIT_OPEN` → `N_MUSICIAN_FIRST_VISIT_CHOICE`

| 원문 선택 / ID 후보 | 응답 연결 |
|---|---|
| 방금 연주한 건 어떤 곡이에요?<br>`CH_MUSICIAN_FIRST_VISIT_SONG` | `N_MUSICIAN_FIRST_VISIT_REPLY_01` → `N_MUSICIAN_FIRST_VISIT_CLOSE` |
| 조금 더 듣고 가도 될까요?<br>`CH_MUSICIAN_FIRST_VISIT_LISTEN` | `N_MUSICIAN_FIRST_VISIT_REPLY_02` → `N_MUSICIAN_FIRST_VISIT_CLOSE` |
| 이 악기는 줄마다 소리가 달라요?<br>`CH_MUSICIAN_FIRST_VISIT_STRINGS` | `N_MUSICIAN_FIRST_VISIT_REPLY_03` → `N_MUSICIAN_FIRST_VISIT_CLOSE` |

장면 조건: 첫 일반 방문. 현재 장소와 업무에 맞을 때. 과거 발화·행동은 실제 이력을 확인한다.

## 가이오 보조12편의 좁은 쟁점

본문 자체는 보존돼 있다. `GAIUS-SERVICE`의 “안내된 활동을 계획에 넣는다.” / “지금은 이야기만 나눈다.”는 선택표와 `나` 발화 양쪽에 들어 있다. 이를 플레이어가 말하는 대사로 읽으면 실제 발화와 UI 행동을 분리한다는 후속 기준과 충돌한다.
최소 검토안은 기존 문장을 고치지 않고 UI 행동 문구로만 표시하는 것이다. `나` 발화 행은 원문 부록에 그대로 남기되 게임 발화로 출력하지 않는다는 표시 계약이 필요하다. 새 주인공 대사를 만들거나 기존 행을 조용히 삭제하지 않는다. 이 조정은 이번 첫 방문120개 ID에 포함되지 않으며 실제 활동 내용·진행 시점·비용이 없는 상태에서는 실행 버튼을 만들지 않는다.

## 검증 및 후속 경계

기계 검증 결과는 `NpcRuntimeConnectionReview_20261003/validation.json`에 기록한다. 후보 JSON은 Tools 폴더에만 있으며 Resources에 복사되지 않았다. 파일 안의 `productionEnabled:false` 표지만으로 로더가 차단하는 것은 아니므로 승인 전 Resources 이동은 금지한다.
12장면36분기 도달·원문행 연결·기존 ID 충돌을 검사한다. 실제 Unity 저장/재개와 Core 회귀 검증은 데이터 채택 후 별도로 수행한다. 현재 프로토타입의 NPC present/notUrgent=true를 실제 부재/긴급 상태 확인 완료로 해석하지 않는다.

근거: `Assets/_UDT3/Scripts/Core/RoutineDialogueDefinition.cs`, `Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs`, `Assets/_UDT3/Scripts/State/RoutineDialogueState.cs`, `Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs`, `Tools/GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json`, `Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json`, `Tools/NpcFinalAudit_20261003/notion-relation.json`, `notion-firsttrust.json`, `Tools/NpcApprovedSources/notion-stable-id-registry.json`.

[전체 승인 대장](https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f) · [관계 정본](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a) · [Stable ID Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)
