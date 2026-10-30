# 2026-10-06 CURRENT — C01 Phase7 별도 후보 · 구현 전문 및 Runtime 검증

이 문서는 최신 C01을 기존 생활/전투 테스트와 분리된 후보로 구현하고 격리 Runtime 검증을 마친 현재 상태를 보관한다. 실제 Production Catalog와 기존 Owner Save에는 적용하지 않았다. C02 최신 원고 구현, 기존 저장 이력의 의미 migration, 그래픽 플레이 검수 완료를 주장하지 않는다.

사용자가 채택한 exact ID와 승인 원고를 데이터에 연결했다. 아래 표시 문장은 candidate의 실제 문자열을 그대로 내보낸 전문이다. 문서의 표·제목·검증 설명은 개발 기록이며 게임 대사로 추가되지 않는다. 내용 수정은 없고 Markdown 표 구분자의 escape만 사용한다.

## 1. 현재 확인된 결과

| 항목 | 현재 결과 |
|---|---|
| 후보 Runtime 상태 | C01_PHASE7_CANDIDATE_RUNTIME_PASS / PRODUCTION_IMPORT_HOLD |
| 책임 / 방법 / route / result | 4 / 8 / 14 / 7 |
| 검사 assertion | 4971 |
| Disk Resume | 172 — 실제 자동 checkpoint 56, 검사 도구의 수동 snapshot 116 |
| 참조 Error / Gap | 0 / 0 |
| Location | LOC_OUTER_WATERWAY_CROSSING — Event fallback, 선언 노드 31 |
| SaveVersion / 후보 content schema / revision | 14 / 2 / 2 |
| 기존 회귀 검수 | 기존 C01 7 route 및 기존 C02 4 책임·Disk Resume 통과 — 최신 C02 완성 경로 검수가 아님 |
| 표시 데이터 | presentation text 18, dialogue block 27, 전체 조건 variant의 line 합계 179 |
| 전문 우선권 | Part I·III/IV 우선. 충돌 5개 문장은 원문을 지우지 않고 historical archive에 보존 |
| 신규 영구 대사 / variant / speaker ID | 없음 |
| 실제 Production import | 미적용 / HOLD |

- Candidate SHA256: `64faac62d714aff94eed51dc8c901c2e61ec94baf259dc4e57876c4ff1e10bf2`
- Narrative mapping SHA256: `6f1ef83f4b014f377d6666125076a77091395d431d87178184a70d068f38cfd4`
- Manifest SHA256: `8574a5f1cc8ab09b107a4affcd16a8d34518b86f7bea905c188527d6b1a8a404`
- Runtime 원본 보고서: `Tools/CoreC01Phase7_20261006/audit-01/core-c01-phase7-report.json`
- 원문 provenance: `Tools/CoreC01Phase7_20261006/narrative-mapping.json`

### 수용 범위와 남은 단계

This is data/Runtime QA. Approved source manuscript matching is a separate packet/original check. Graphical dialogue layout, text cursor resume, life integration, old-history migration, C03-C18 and live Catalog application are not declared complete.

Automatic Runtime confirmation checkpoints are checked separately from explicit audit-only saves at ordinary Nodes. A manual audit snapshot does not imply automatic per-Node production persistence.

Player inventory/resources are unchanged and candidate operations contain no Trust/reward grants. RunMemoryCollection has no saved RunState integration; this audit does not claim a Core-to-card grant transaction test.

After candidate verification, the existing C02 responsibility audit independently checks legacy C01 7 routes, C02 4 branches and disk resume using legacy Assets. These are not new C02 completion routes.

현재 Runtime 검증 통과는 별도 후보에 대한 결과다. 승인된 문장과의 독립 대조는 별도 검수이며 실제 UI 줄 길이·대화 cursor 이어하기·생활 통합·기존 이력 migration·C03~C18·실제 Catalog 적용은 완료로 표시하지 않는다. 기존 Owner Save를 읽거나 덮어써 검수한 결과도 아니다.

## 2. 정본 연결과 저장 의미

- Stable Branch A=장인 S/N, B=수호자 J/P, C=상인 J/P, D=전령 T/F를 유지한다. 선택지 표시 순서만 B/A/C/D다.
- 예전 저장의 A J/P 또는 B S/N을 최신 축으로 이름만 바꾸거나 재해석하지 않는다.
- 장인 재주16은 굵은 가지의 실제 제거, 재주28은 실제 Basic 수행 뒤 드러난 기존 가이드/핀 조정이다. 수호자 체력16은 추가 들돌 받침이며 Deep 없음. 상인/전령은 Stat 없음.
- Deep·Basic 여부로 공통 이름 기억/필수 Memory/Job·Style Evidence/Trust/보상을 독점하지 않는다. 자동 Trust·보상·기억카드 지급을 넣지 않았다.
- NAME_BEAT의 ASK/KNOWN 기존 조건과 전문을 유지하고 각 variant 끝에 승인 Closing 4줄을 붙였다. Closing을 끝까지 본 다음 기존 COMPLETE에 들어간다. COMPLETE 입장 후 즉시 완료 callback이 실행될 수 있어 필수 대사를 COMPLETE에 배치하지 않았다.
- 기존 가이오 callback 2개 block의 영구ID, 조건과 원문은 변경하지 않았다.

## 3. 플레이 표시 문구 18개 전문

| 순번 | sourceId | 전문 |
|---|---|---|
| 1 | `CHO_C01_RESP_A` | 물길이 좁아진 곳의 막힌 부분과 수문에 걸린 것을 손봐, 물이 다시 흐르게 해야 한다. |
| 2 | `CHO_C01_RESP_B` | 씻겨 나가는 길의 약한 부분을 받치고, 사람이 밟지 않을 범위를 표시해 더 무너지지 않게 해야 한다. |
| 3 | `CHO_C01_RESP_C` | 통행이 막혀도 필요한 물자가 작업하는 곳에 닿도록, 나눠 보낼 물자와 건넬 자리를 정해야 한다. |
| 4 | `CHO_C01_RESP_D` | 막힌 길과 지나갈 수 있는 범위를 확인해, 들어오는 여행자에게 정확히 알려야 한다. |
| 5 | `CHO_C01_C_STYLE_J` | 필수 물자를 먼저 묶음별로 나누고, 정한 순서대로 건넨다. |
| 6 | `CHO_C01_C_STYLE_P` | 첫 묶음을 먼저 보내고, 실제 쓰이는 양을 보며 다음 물량을 조정한다. |
| 7 | `CHO_C01_D_STYLE_T` | 통과 가능, 금지, 확인 중을 같은 기준과 순서로 나눠 알린다. |
| 8 | `CHO_C01_D_STYLE_F` | 같은 사실을 지키되, 여행자와 마부가 바로 길을 고를 수 있게 필요한 순서부터 알린다. |
| 9 | `GATE_C01_A_CRAFT_BASIC` | [재주16] 현장 지렛대와 받침을 이용해 걸린 힘을 풀고 굵은 가지를 수문 구조를 손상하지 않게 빼낸다. |
| 10 | `GATE_C01_A_CRAFT_DEEP` | [재주28] 수문이 다시 부드럽게 움직이도록 기존 핀과 가이드를 맞춘다. |
| 11 | `GATE_C01_B_STAMINA_BASIC` | [체력16] 큰 들돌을 옮겨 약해진 밑부분 한 곳을 더 받친다. |
| 12 | `CHO_C01_A_STYLE_S` | 가지, 돌, 수문 걸림을 하나씩 확인해, 막고 있는 곳부터 손본다. |
| 13 | `CHO_C01_A_STYLE_N` | 물이 막히는 지점들이 어떻게 이어지는지 보고, 흐름을 끊는 연결부터 손본다. |
| 14 | `CHO_C01_B_STYLE_J` | 지킬 범위를 먼저 정하고, 받침과 표시를 차례대로 놓는다. |
| 15 | `CHO_C01_B_STYLE_P` | 가장 약한 곳부터 받치며, 물살 변화에 맞춰 표시를 이어간다. |
| 16 | `N_C01_A_RESULT_BASIC_SKIPPED` | 지금 상태로 작업을 마무리한다. |
| 17 | `N_C01_A_RESULT_BASIC` | 지금 만든 상태로 마무리한다. |
| 18 | `N_C01_B_RESULT_STYLE_ONLY` | 지금 상태로 작업을 마무리한다. |

## 4. 실제 presentation block 27개 · 전체 line 179줄 전문

동일한 block에 여러 조건 variant가 있으면 한 플레이에서 해당 조건에 맞는 variant만 표시한다. 아래 179줄은 모든 variant와 후속 생활 callback을 합한 데이터 전문이며 한 회차의 line 수가 아니다. `displayRole`과 provenance는 검사/문서 metadata이며 플레이어에게 노출되는 대사가 아니다. 빈 화자 ID의 주민에게 새 NPC ID를 만들지 않았다.

### Block 01 — DLG_C01_OPEN_WALK

- dialogueBlockId: `DLG_C01_OPEN_WALK`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `N_C01_OPEN_00`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 며칠 비가 그친 뒤. 젖은 흙과 물방울이 남은 풀, 평소보다 높은 공동 물길. 네 친구가 농로를 따라 걷는다. | OWNER_LOCKED_PDF physical 14, lines 39~39 |
| 2 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 비는 그쳤는데 물은 아직 많네. | OWNER_LOCKED_PDF physical 14, lines 40~40 |
| 3 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 그러니까 가장자리로 가지 마. | OWNER_LOCKED_PDF physical 14, lines 41~41 |
| 4 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 그 말, 디모데한테 하는 거 맞지? | OWNER_LOCKED_PDF physical 14, lines 42~42 |
| 5 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 나 아직 아무 데도 안 갔거든. | OWNER_LOCKED_PDF physical 14, lines 43~43 |
| 6 | SOURCE_NARRATION | 연출 | `` | 짧은 웃음 뒤 멀리서 수레 방울과 말발굽 소리. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 00, line 36 |

### Block 02 — DLG_C01_SIGNAL_CART_STOPS

- dialogueBlockId: `DLG_C01_SIGNAL_CART_STOPS`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `N_C01_SIGNAL_01`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 앞쪽 가이오의 말이 갑자기 속도를 줄이고 고개를 젖힌다. 수레가 멈춘다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 01, line 38 |
| 2 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 워, 워. 잠깐. | OWNER_LOCKED_PDF physical 14, lines 45~45 |
| 3 | SOURCE_NARRATION | 연출 | `` | 가이오가 고삐를 잡고 내려서 젖은 노면을 본다. 그 순간 물목 쪽에서 둔탁한 소리. 큰 가지가 돌 사이에 더 깊게 끼고 잔가지가 한꺼번에 엉킨다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 01, line 40 |
| 4 | SOURCE_NARRATION | 연출 | `` | 낮은 둑을 넘은 물이 농로 쪽으로 얕게 번진다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 01, line 42 |
| 5 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 어, 잠깐! 뒤로! | OWNER_LOCKED_PDF physical 14, lines 47~47 |
| 6 | SOURCE_NARRATION | 연출 | `` | 아래쪽에서 올라오던 주민 한 명이 발을 헛디딘다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 01, line 44 |
| 7 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 괜찮아요? 잠깐 앉아보세요. 손목부터 볼게요. | OWNER_LOCKED_PDF physical 14, lines 48~48 |
| 8 | SOURCE_NARRATION | 연출 | `` | 가이오는 수레에 고임목을 대고 말을 진정시킨다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 01, line 46 |
| 9 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 말 옆으로 오지 마. 수레는 내가 잡을게. | OWNER_LOCKED_PDF physical 14, lines 49~49 |

### Block 03 — DLG_C01_ACTOR_AUTONOMY

- dialogueBlockId: `DLG_C01_ACTOR_AUTONOMY`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `N_C01_AUTONOMY_02`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 이쪽으로 오세요. 가장자리는 밟지 마세요. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 50 |
| 2 | SOURCE_NARRATION | 연출 | `` | 우리야가 무른 가장자리 쪽으로 가려는 주민을 안쪽으로 보낸다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 51 |
| 3 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 천천히 움직여보세요. 아프면 바로 말하고요. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 52 |
| 4 | SOURCE_NARRATION | 연출 | `` | 드보라가 다친 주민의 손목·무릎을 살핀다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 53 |
| 5 | SOURCE_NARRATION | 연출 | `` | 디모데는 물길 옆 조금 높은 곳으로 몇 걸음 움직여 넘친 물과 주변 홈을 살핀다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 54 |
| 6 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 위쪽 물은 계속 내려오고 있어. 여기서 넘친 물도 아직 흐르고 있고. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 02, line 55 |

### Block 04 — N_C01_RESP_03

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_RESP_03`
- 연결 node: `N_C01_RESP_03`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 아직 손이 필요한 일이 보인다. | APPROVED_EXISTING_NOTION_SCRIPT SCENE 03, line 58 |

### Block 05 — DLG_C01_A_APPROACH

- dialogueBlockId: `DLG_C01_A_APPROACH`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `N_C01_A_APPROACH`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | Player는 물목 쪽으로 간다. 가이오는 수레 쪽에서 한 번 쳐다본다. | APPROVED_EXISTING_NOTION_SCRIPT A-01, line 67 |
| 2 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 수문 쪽은 무리하지 마. 지금 보이는 것부터 해. | APPROVED_EXISTING_NOTION_SCRIPT A-01, line 68 |
| 3 | SOURCE_NARRATION | 연출 | `` | 작은 가지와 잎, 돌 사이로 물이 조금씩 새고 있다. | APPROVED_EXISTING_NOTION_SCRIPT A-01, line 69 |
| 4 | CURRENT_SCENE_TRIGGER | 연출 | `` | 안전한 작업 위치가 확보되고 걸린 가지, 돌, 수문 걸림 상태가 실제로 드러나, 같은 복구 책임 안에서 작업 방식을 고를 수 있는 순간. | OWNER_LOCKED_PDF physical 16, lines 7~8 |

### Block 06 — N_C01_B_APPROACH

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_B_APPROACH`
- 연결 node: `N_C01_B_APPROACH`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | Player가 농로 가장자리 쪽으로 간다. 우리야는 사람 접근을 막고 있지만 직접 보강하지 않는다. | APPROVED_EXISTING_NOTION_SCRIPT B-01, line 102 |
| 2 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 사람은 내가 안쪽으로 보낼게. 가장자리는 계속 깎이고 있어. | APPROVED_EXISTING_NOTION_SCRIPT B-01, line 103 |
| 3 | CURRENT_SCENE_TRIGGER | 연출 | `` | 첫 약한 지점을 받쳐 안전선을 만든 뒤 물살이 옆 구간을 다시 압박. | APPROVED_CURRENT_METHOD_SOURCE rows[0].target.methodExecutionSource.value, line 2 |

### Block 07 — N_C01_C_APPROACH

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_C_APPROACH`
- 연결 node: `N_C01_C_APPROACH`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | Player가 가이오 수레 쪽으로 간다. 가이오는 수레를 계속 고정한 채 표시된 짐을 가리킨다. | APPROVED_EXISTING_NOTION_SCRIPT C-01, line 130 |
| 2 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 오늘 꼭 내려가야 하는 건 저 씨앗하고 생활물자야. 나머진 여기 있어도 돼. | APPROVED_EXISTING_NOTION_SCRIPT C-01, line 131 |
| 3 | SOURCE_NARRATION | 연출 | `` | 건너편에 작은 손수레와 마른 인계 지점이 보인다. | APPROVED_EXISTING_NOTION_SCRIPT C-01, line 132 |
| 4 | CURRENT_SCENE_TRIGGER | 연출 | `` | 지금 꼭 보낼 물자, 건널 수 있는 사람, 손수레, 임시 인계 지점이 모두 확인되어 실제 전달 흐름을 짜야 하는 순간. | OWNER_LOCKED_PDF physical 17, lines 5~6 |

### Block 08 — N_C01_D_APPROACH

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_D_APPROACH`
- 연결 node: `N_C01_D_APPROACH`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | Player가 젖은 구간보다 아래쪽의 안전한 농로로 움직인다. 걸어서 올라오는 주민과 작은 손수레를 끄는 주민이 아직 상황을 모른 채 다가온다. | APPROVED_EXISTING_NOTION_SCRIPT D-01, line 151 |
| 2 | SOURCE_NARRATION | 연출 | `` | 멀리서 가이오가 짧게 외친다. | APPROVED_EXISTING_NOTION_SCRIPT D-01, line 152 |
| 3 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 굽은 데 들어오기 전에 알려줘! 수레는 지금 못 지나가! | APPROVED_EXISTING_NOTION_SCRIPT D-01, line 153 |
| 4 | CURRENT_SCENE_TRIGGER | 연출 | `` | 통행 가능, 금지 범위가 확정되고 서로 다른 방향에서 들어올 첫 수신자들이 확인되어, 같은 사실을 어떤 방식으로 전달할지 정해야 하는 순간. | OWNER_LOCKED_PDF physical 18, lines 5~6 |

### Block 09 — N_C01_A_STYLE_RESULT

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_STYLE_RESULT`
- 연결 node: `N_C01_A_STYLE_RESULT`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_A_STYLE_S` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 수문 앞에서 가지, 느슨한 돌, 걸쇠를 차례로 손으로 흔들어 본다. | OWNER_LOCKED_PDF physical 16, lines 14~14 |
| 2 | ACTION_BEAT | 연출 | `` | 흐름을 막는 돌 이동 | OWNER_LOCKED_PDF physical 16, lines 16~16 |
| 3 | ACTION_BEAT | 연출 | `` | 수문 걸쇠를 직접 움직여 끝까지 열리는지 확인. | OWNER_LOCKED_PDF physical 16, lines 17~17 |
| 4 | SOURCE_NARRATION | 연출 | `` | 좁아졌던 물목이 열리고 물이 정상 방향으로 빠진다. | OWNER_LOCKED_PDF physical 16, lines 19~19 |
| 5 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 오, 내려간다. | APPROVED_EXISTING_NOTION_SCRIPT A-02 공통 Basic Outcome, line 79 |
| 6 | CURRENT_BASIC_TRIGGER | 연출 | `` | 물 흐름이 기본적으로 회복된 뒤에도 굵은 가지 하나가 수문 가이드와 돌 사이에 비스듬히 끼어 있다. | OWNER_LOCKED_PDF physical 112, lines 23~23 |
| 7 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까. | APPROVED_EXISTING_NOTION_SCRIPT A-02 공통 Basic Outcome, line 82 |

#### Variant 2

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_A_STYLE_N` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 수문 바로 앞이 아니라 위, 아래 물높이와 소용돌이를 번갈아 본다. | OWNER_LOCKED_PDF physical 16, lines 26~26 |
| 2 | ACTION_BEAT | 연출 | `` | 가지 묶음이 돌 틈과 수문 모서리를 함께 잡는 연결 확인 | OWNER_LOCKED_PDF physical 16, lines 27~27 |
| 3 | ACTION_BEAT | 연출 | `` | 수문을 조금 움직여 물길 전체가 이어지는지 확인 | OWNER_LOCKED_PDF physical 16, lines 29~29 |
| 4 | ACTION_BEAT | 연출 | `` | 남은 돌 정리. | OWNER_LOCKED_PDF physical 16, lines 30~30 |
| 5 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 여기 하나 풀리니까 저쪽도 같이 내려간다. | OWNER_LOCKED_PDF physical 16, lines 31~31 |
| 6 | SOURCE_NARRATION | 연출 | `` | 물이 정상 물목으로 흐른다. | OWNER_LOCKED_PDF physical 16, lines 32~32 |
| 7 | CURRENT_BASIC_TRIGGER | 연출 | `` | 물 흐름이 기본적으로 회복된 뒤에도 굵은 가지 하나가 수문 가이드와 돌 사이에 비스듬히 끼어 있다. | OWNER_LOCKED_PDF physical 112, lines 23~23 |
| 8 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까. | APPROVED_EXISTING_NOTION_SCRIPT A-02 공통 Basic Outcome, line 82 |

### Block 10 — N_C01_B_BASIC_GATE

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_B_BASIC_GATE`
- 연결 node: `N_C01_B_BASIC_GATE`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_B_STYLE_J` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 단단한 지면에서 무른 가장자리까지 눈으로 선을 잇고, 밟지 않을 끝점을 세 군데 먼저 잡는다. | OWNER_LOCKED_PDF physical 15, lines 21~21 |
| 2 | ACTION_BEAT | 연출 | `` | 위쪽 기준점 표식 | OWNER_LOCKED_PDF physical 15, lines 22~22 |
| 3 | ACTION_BEAT | 연출 | `` | 선 안쪽 약한 지점 보강 | OWNER_LOCKED_PDF physical 15, lines 23~23 |
| 4 | ACTION_BEAT | 연출 | `` | 마지막 표식을 아래쪽 단단한 지면에 놓고 선 전체 확인. | OWNER_LOCKED_PDF physical 15, lines 24~24 |
| 5 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 여기 안쪽은 비워두면 되겠네. | OWNER_LOCKED_PDF physical 15, lines 25~25 |
| 6 | SOURCE_NARRATION | 연출 | `` | 무른 가장자리는 더 무너지지 않고, 주민이 밟지 않을 범위가 한눈에 보인다. | OWNER_LOCKED_PDF physical 15, lines 26~26 |
| 7 | RESIDUE_SHOT | 연출 | `` | 세 표식이 한 줄로 이어지고 그 안쪽에 보강 흔적이 남는다. | OWNER_LOCKED_PDF physical 15, lines 27~27 |
| 8 | CURRENT_BASIC_TRIGGER | 연출 | `` | 안전선과 기본 보강이 이미 완성된 뒤, 안전선 안쪽 아래의 큰 들돌이 추가 받침으로 쓸 수 있게 드러난다. | OWNER_LOCKED_PDF physical 112, lines 11~11 |

#### Variant 2

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_B_STYLE_P` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 새로 깎이는 가장 약한 한 곳에 먼저 몸을 낮추고 받침을 댄다. | OWNER_LOCKED_PDF physical 15, lines 33~33 |
| 2 | ACTION_BEAT | 연출 | `` | 첫 약한 지점 보강 | OWNER_LOCKED_PDF physical 15, lines 34~34 |
| 3 | ACTION_BEAT | 연출 | `` | 물이 옆으로 파고드는 것을 보고 경계표시 이동 | OWNER_LOCKED_PDF physical 15, lines 35~35 |
| 4 | ACTION_BEAT | 연출 | `` | 물살이 잦아드는 방향을 따라 필요한 만큼 다음 받침과 표시 추가. | OWNER_LOCKED_PDF physical 15, lines 36~36 |
| 5 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 좋아, 저쪽은 더 안 먹히네. | OWNER_LOCKED_PDF physical 15, lines 37~37 |
| 6 | SOURCE_NARRATION | 연출 | `` | 약한 가장자리가 버티고, 주민이 피해야 할 범위가 분명해진다. | OWNER_LOCKED_PDF physical 15, lines 38~38 |
| 7 | RESIDUE_SHOT | 연출 | `` | 표식선은 곧지 않지만 실제 물살을 따라 필요한 곳에만 이어져 있다. | OWNER_LOCKED_PDF physical 15, lines 39~39 |
| 8 | CURRENT_BASIC_TRIGGER | 연출 | `` | 안전선과 기본 보강이 이미 완성된 뒤, 안전선 안쪽 아래의 큰 들돌이 추가 받침으로 쓸 수 있게 드러난다. | OWNER_LOCKED_PDF physical 112, lines 11~11 |

### Block 11 — N_C01_C_EXECUTE

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_C_EXECUTE`
- 연결 node: `N_C01_C_EXECUTE`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_C_STYLE_J` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 씨앗, 생활물자, 작업 소모품을 작은 손수레 단위로 먼저 세 묶음으로 나눈다. | OWNER_LOCKED_PDF physical 17, lines 12~12 |
| 2 | ACTION_BEAT | 연출 | `` | 지금 작업에 필요한 묶음에 첫 표식 | OWNER_LOCKED_PDF physical 17, lines 13~13 |
| 3 | ACTION_BEAT | 연출 | `` | 인계 지점 옆에 두 번째, 세 번째 묶음 순서대로 대기 | OWNER_LOCKED_PDF physical 17, lines 14~14 |
| 4 | ACTION_BEAT | 연출 | `` | 첫 손수레 도착 시 정한 차례대로 전달. | OWNER_LOCKED_PDF physical 17, lines 15~15 |
| 5 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 그다음 것도 여기서 받으면 되겠네. | OWNER_LOCKED_PDF physical 17, lines 16~16 |
| 6 | SOURCE_NARRATION | 연출 | `` | 필요한 물자가 작업 구역에 끊기지 않고 전달된다. | OWNER_LOCKED_PDF physical 17, lines 17~17 |
| 7 | RESIDUE_SHOT | 연출 | `` | 인계 지점에 다음 순서가 보이는 작은 묶음들이 남는다. | OWNER_LOCKED_PDF physical 17, lines 18~18 |

#### Variant 2

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_C_STYLE_P` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 가장 급한 씨앗, 소모품만 작은 손수레 한 번 분량으로 먼저 넘긴다. | OWNER_LOCKED_PDF physical 17, lines 24~24 |
| 2 | ACTION_BEAT | 연출 | `` | 첫 묶음이 작업 구역에서 어떻게 나뉘는지 확인 | OWNER_LOCKED_PDF physical 17, lines 25~25 |
| 3 | ACTION_BEAT | 연출 | `` | 예상보다 빨리 쓰이는 품목과 남는 품목 확인 | OWNER_LOCKED_PDF physical 17, lines 26~26 |
| 4 | ACTION_BEAT | 연출 | `` | 두 번째 묶음 수량을 사용량에 맞춰 다시 구성. | OWNER_LOCKED_PDF physical 17, lines 27~27 |
| 5 | SPOKEN_DIALOGUE | 건너편 주민 | `` | 이건 충분해. 끈만 조금 더 있으면 돼. | OWNER_LOCKED_PDF physical 17, lines 28~28 |
| 6 | SOURCE_NARRATION | 연출 | `` | 필요한 물자가 끊기지 않고 이어진다. | OWNER_LOCKED_PDF physical 17, lines 29~29 |
| 7 | RESIDUE_SHOT | 연출 | `` | 인계 지점에는 큰 대기 묶음 대신 다음 전달용으로 다시 묶은 작은 꾸러미가 남는다. | OWNER_LOCKED_PDF physical 17, lines 30~30 |

### Block 12 — N_C01_D_EXECUTE

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_D_EXECUTE`
- 연결 node: `N_C01_D_EXECUTE`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_D_STYLE_T` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 접근하는 주민에게 사람 가능 / 큰 수레 금지 / 재개 시점 확인 중의 세 상태를 분명히 나눈다. | OWNER_LOCKED_PDF physical 18, lines 12~12 |
| 2 | SPOKEN_DIALOGUE | [PLAYER_NAME] | `PLAYER` | 수레는 지금 지나갈 수 없고, 사람은 조심하면 건널 수 있어요. 다시 열리는 시간은 아직 정해지지 않았어요. | APPROVED_EXISTING_NOTION_SCRIPT D-T 실행, line 160 |
| 3 | ACTION_BEAT | 연출 | `` | 첫 수신자에게 같은 순서 | OWNER_LOCKED_PDF physical 18, lines 13~13 |
| 4 | ACTION_BEAT | 연출 | `` | 뒤따르는 사람에게도 동일한 순서로 반복. | OWNER_LOCKED_PDF physical 18, lines 14~14 |
| 5 | SPOKEN_DIALOGUE | 손수레 주민 | `` | 수레는 여기서 멈추고 사람만 가면 되는 거지? | OWNER_LOCKED_PDF physical 18, lines 15~15 |
| 6 | SOURCE_NARRATION | 연출 | `` | 접근하는 사람들이 위험 구간에 잘못 들어가지 않는다. | OWNER_LOCKED_PDF physical 18, lines 16~16 |
| 7 | RESIDUE_SHOT | 연출 | `` | 서로 다른 수신자에게도 같은 세 정보가 동일하게 남는다. | OWNER_LOCKED_PDF physical 18, lines 17~17 |

#### Variant 2

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_STYLE_CHOICE_EQUALS` / key: `CHO_C01_D_STYLE_F` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | SOURCE_NARRATION | 연출 | `` | 먼저 상대가 걸어서 가는지 수레와 함께 가는지 확인한다. | OWNER_LOCKED_PDF physical 18, lines 23~23 |
| 2 | SPOKEN_DIALOGUE | [PLAYER_NAME] | `PLAYER` | 어디로 가세요? 손수레도 같이 건너야 하나요? | APPROVED_EXISTING_NOTION_SCRIPT D-F 실행, line 164 |
| 3 | ACTION_BEAT | 연출 | `` | 보행자에게 통행 가능부터 전달 | OWNER_LOCKED_PDF physical 18, lines 24~24 |
| 4 | ACTION_BEAT | 연출 | `` | 수레 이용자에게 수레 금지부터 전달 | OWNER_LOCKED_PDF physical 18, lines 25~25 |
| 5 | ACTION_BEAT | 연출 | `` | 두 경우 모두 나머지 통행 사실과 재개 미정까지 빠짐없이 전달. | OWNER_LOCKED_PDF physical 18, lines 26~26 |
| 6 | SOURCE_NARRATION | 연출 | `` | 가이오가 멀리서 수레가 안전한 곳에 멈춘 것을 보고 고개만 끄덕인다. | OWNER_LOCKED_PDF physical 18, lines 27~27 |
| 7 | SOURCE_NARRATION | 연출 | `` | 모든 수신자가 같은 사실 범위를 이해하고 안전하게 행동한다. | OWNER_LOCKED_PDF physical 18, lines 28~28 |
| 8 | RESIDUE_SHOT | 연출 | `` | 사람마다 첫 문장은 다르지만 최종적으로 가진 사실은 같다. | OWNER_LOCKED_PDF physical 18, lines 29~29 |

### Block 13 — N_C01_A_BASIC_ACTION

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_BASIC_ACTION`
- 연결 node: `N_C01_A_BASIC_ACTION`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | ACTUAL_BASIC_ACTION | 연출 | `` | 현장 지렛대와 받침을 이용해 걸린 힘을 풀고 굵은 가지를 수문 구조를 손상하지 않게 빼낸다. | OWNER_LOCKED_PDF physical 112, lines 24~24 |
| 2 | SOURCE_NARRATION | 연출 | `` | 물이 한층 더 시원하게 내려간다. | APPROVED_EXISTING_NOTION_SCRIPT A-03, line 88 |
| 3 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 좋아. 수문 쪽은 안 상했네. | APPROVED_EXISTING_NOTION_SCRIPT A-03, line 89 |

### Block 14 — N_C01_A_DEEP_GATE

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_DEEP_GATE`
- 연결 node: `N_C01_A_DEEP_GATE`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | CURRENT_DEEP_CAUSAL_TRIGGER | 연출 | `` | 재주16으로 굵은 가지를 제거한 뒤 수문을 움직여보니, 가지가 눌러 가리고 있던 기존 하단 가이드와 핀 한쪽의 걸림이 비로소 드러난다. | OWNER_LOCKED_PDF physical 112, lines 29~30 |

### Block 15 — N_C01_A_DEEP_ACTION

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_DEEP_ACTION`
- 연결 node: `N_C01_A_DEEP_ACTION`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | ACTUAL_DEEP_ACTION | 연출 | `` | 수문을 짧게 열고 닫아 걸리는 지점을 확인하고, 새 부품 없이 기존 핀·가이드·받침의 맞물림만 조정한 뒤 완전 개폐를 다시 시험한다. | OWNER_LOCKED_PDF physical 112, lines 33~34 |
| 2 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 응. 이 정도면 내일 다시 볼 때도 편하겠어. | APPROVED_EXISTING_NOTION_SCRIPT A-04, line 97 |

### Block 16 — N_C01_B_BASIC_ACTION

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_B_BASIC_ACTION`
- 연결 node: `N_C01_B_BASIC_ACTION`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | ACTUAL_BASIC_ACTION | 연출 | `` | 큰 들돌을 옮겨 약해진 밑부분 한 곳을 더 받친다. | OWNER_LOCKED_PDF physical 112, lines 12~12 |
| 2 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 잠깐, 끝은 같이 맞출게. | APPROVED_EXISTING_NOTION_SCRIPT B-03, line 121 |
| 3 | SOURCE_NARRATION | 연출 | `` | 돌이 자리를 잡는다. | APPROVED_EXISTING_NOTION_SCRIPT B-03, line 123 |
| 4 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 됐다. 이제 여기선 빠져나오자. | APPROVED_EXISTING_NOTION_SCRIPT B-03, line 124 |

### Block 17 — N_C01_A_RESULT_BASIC_SKIPPED

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_RESULT_BASIC_SKIPPED`
- 연결 node: `N_C01_A_RESULT_BASIC_SKIPPED`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_NONE | 연출 | `` | Player는 무리하지 않는다. 주변 잔가지만 정리하고 표시를 남긴다. | APPROVED_EXISTING_NOTION_SCRIPT A-03 재주16 미수행, line 85 |

### Block 18 — N_C01_A_RESULT_BASIC

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_RESULT_BASIC`
- 연결 node: `N_C01_A_RESULT_BASIC`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_BASIC | 연출 | `` | 기본 흐름 위에 물길이 조금 더 시원해지고 수문 구조는 손상되지 않는다. | OWNER_LOCKED_PDF physical 112, lines 26~26 |

### Block 19 — N_C01_A_RESULT_DEEP

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_A_RESULT_DEEP`
- 연결 node: `N_C01_A_RESULT_DEEP`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_DEEP | 연출 | `` | 같은 수문이 기존 가이드 안에서 한 번의 완전 개폐를 부드럽게 마친다. | OWNER_LOCKED_PDF physical 112, lines 35~35 |

### Block 20 — N_C01_B_RESULT_STYLE_ONLY

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_B_RESULT_STYLE_ONLY`
- 연결 node: `N_C01_B_RESULT_STYLE_ONLY`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_NONE | 연출 | `` | 무른 가장자리는 더 무너지지 않고, 주민이 밟지 않을 범위가 한눈에 보인다. | OWNER_LOCKED_PDF physical 15, lines 26~26 |

### Block 21 — N_C01_B_RESULT_BASIC

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_B_RESULT_BASIC`
- 연결 node: `N_C01_B_RESULT_BASIC`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_BASIC | 연출 | `` | 기존 안전선은 그대로 유지되고, 들돌 하나가 밑부분의 추가 받침으로 남는다. | OWNER_LOCKED_PDF physical 112, lines 14~14 |

### Block 22 — N_C01_C_RESULT

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_C_RESULT`
- 연결 node: `N_C01_C_RESULT`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_NONE | 연출 | `` | 필요한 씨앗과 생활물자가 건너편 작은 손수레에 실린다. 손수레가 아래 농경지 쪽으로 다시 움직이기 시작한다. | APPROVED_EXISTING_NOTION_SCRIPT C-02 공통 Basic Outcome, line 144 |
| 2 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 내려갈 건 갔네. 그럼 됐어. | APPROVED_EXISTING_NOTION_SCRIPT C-02 공통 Basic Outcome, line 145 |

### Block 23 — N_C01_D_RESULT

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_D_RESULT`
- 연결 node: `N_C01_D_RESULT`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `0` / fallback: `true`
- condition: `ALWAYS` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | RESULT_NONE | 연출 | `` | 걸어가는 주민은 조심해 건널 수 있음을 알고, 손수레 주민은 젖은 구간에 들어가기 전에 멈춘다. | APPROVED_EXISTING_NOTION_SCRIPT D-02 공통 Basic Outcome, line 167 |
| 2 | SPOKEN_DIALOGUE | 주민 | `` | 알겠어요. 여기서 기다릴게요. | APPROVED_EXISTING_NOTION_SCRIPT D-02 공통 Basic Outcome, line 168 |

### Block 24 — N_C01_RECOVERY_00

- dialogueBlockId: `(빈 값 — SourceNode fallback)`
- sourceNodeId: `N_C01_RECOVERY_00`
- 연결 node: `N_C01_RECOVERY_00`

#### Variant 1

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_RESPONSIBILITY_EQUALS` / key: `CHO_C01_RESP_A` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 우리야가 사람 접근을 막는 동안 주민들이 안쪽에서 단순 돌과 흙을 놓아 큰 유실을 막는다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 176 |
| 2 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 가이오가 표시된 필수 짐을 알려주고 주민들이 몇 묶음씩 나눠 건너편으로 옮긴다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 177 |
| 3 | SOURCE_NARRATION | 연출 | `` | 물소리가 잦아들고 말과 수레가 안정되며 필요한 물자와 통행 정보가 다시 흐르기 시작한다. | OWNER_LOCKED_PDF physical 18, lines 35~36 |
| 4 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요. | OWNER_LOCKED_PDF physical 18, lines 37~37 |
| 5 | SOURCE_NARRATION | 연출 | `` | 주민이 조심스럽게 일어난다. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 183 |
| 6 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 여긴 오늘 수레로 지나가면 안 되겠다. | OWNER_LOCKED_PDF physical 18, lines 38~38 |
| 7 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 아까보다 훨씬 내려갔어. | OWNER_LOCKED_PDF physical 18, lines 39~39 |
| 8 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 물은 다시 빠지네. 저쪽은 내일 한 번 더 봐야겠어. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 189 |

#### Variant 2

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_RESPONSIBILITY_EQUALS` / key: `CHO_C01_RESP_B` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 안전해진 뒤 주민이 눈에 보이는 잔가지와 느슨한 돌을 조금씩 치워 물이 다시 빠진다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 175 |
| 2 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 아래쪽 주민이 현장을 직접 확인한 뒤 뒤따르는 사람에게 `수레는 지금 못 지나간다`고 알려준다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 178 |
| 3 | SOURCE_NARRATION | 연출 | `` | 물소리가 잦아들고 말과 수레가 안정되며 필요한 물자와 통행 정보가 다시 흐르기 시작한다. | OWNER_LOCKED_PDF physical 18, lines 35~36 |
| 4 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요. | OWNER_LOCKED_PDF physical 18, lines 37~37 |
| 5 | SOURCE_NARRATION | 연출 | `` | 주민이 조심스럽게 일어난다. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 183 |
| 6 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 여긴 오늘 수레로 지나가면 안 되겠다. | OWNER_LOCKED_PDF physical 18, lines 38~38 |
| 7 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 아까보다 훨씬 내려갔어. | OWNER_LOCKED_PDF physical 18, lines 39~39 |
| 8 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 가장자리는 버티겠네. 수레는 오늘 무리하지 말자. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 190 |

#### Variant 3

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_RESPONSIBILITY_EQUALS` / key: `CHO_C01_RESP_C` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 안전해진 뒤 주민이 눈에 보이는 잔가지와 느슨한 돌을 조금씩 치워 물이 다시 빠진다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 175 |
| 2 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 우리야가 사람 접근을 막는 동안 주민들이 안쪽에서 단순 돌과 흙을 놓아 큰 유실을 막는다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 176 |
| 3 | SOURCE_NARRATION | 연출 | `` | 물소리가 잦아들고 말과 수레가 안정되며 필요한 물자와 통행 정보가 다시 흐르기 시작한다. | OWNER_LOCKED_PDF physical 18, lines 35~36 |
| 4 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요. | OWNER_LOCKED_PDF physical 18, lines 37~37 |
| 5 | SOURCE_NARRATION | 연출 | `` | 주민이 조심스럽게 일어난다. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 183 |
| 6 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 여긴 오늘 수레로 지나가면 안 되겠다. | OWNER_LOCKED_PDF physical 18, lines 38~38 |
| 7 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 아까보다 훨씬 내려갔어. | OWNER_LOCKED_PDF physical 18, lines 39~39 |
| 8 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 내려갈 짐은 먼저 갔네. 수레는 여기서 기다리고. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 191 |

#### Variant 4

- variantId: `(빈 값 — 신규 영구 Variant ID 없음)`
- priority: `100` / fallback: `false`
- condition: `ACTIVE_RESPONSIBILITY_EQUALS` / key: `CHO_C01_RESP_D` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 안전해진 뒤 주민이 눈에 보이는 잔가지와 느슨한 돌을 조금씩 치워 물이 다시 빠진다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 175 |
| 2 | UNSELECTED_MINIMAL_LIFE_RECOVERY | 연출 | `` | 가이오가 표시된 필수 짐을 알려주고 주민들이 몇 묶음씩 나눠 건너편으로 옮긴다. | APPROVED_EXISTING_NOTION_SCRIPT # 7. COMMON RECOVERY, line 177 |
| 3 | SOURCE_NARRATION | 연출 | `` | 물소리가 잦아들고 말과 수레가 안정되며 필요한 물자와 통행 정보가 다시 흐르기 시작한다. | OWNER_LOCKED_PDF physical 18, lines 35~36 |
| 4 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요. | OWNER_LOCKED_PDF physical 18, lines 37~37 |
| 5 | SOURCE_NARRATION | 연출 | `` | 주민이 조심스럽게 일어난다. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 183 |
| 6 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 여긴 오늘 수레로 지나가면 안 되겠다. | OWNER_LOCKED_PDF physical 18, lines 38~38 |
| 7 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 아까보다 훨씬 내려갔어. | OWNER_LOCKED_PDF physical 18, lines 39~39 |
| 8 | SPOKEN_DIALOGUE | 가이오 | `NPC_COACHMAN` | 아래쪽도 알았으니 괜히 들어오는 수레는 없겠네. | APPROVED_EXISTING_NOTION_SCRIPT # 8. COMMON RECONVERGENCE, line 192 |

### Block 25 — DLG_C01_NAME_BEAT

- dialogueBlockId: `DLG_C01_NAME_BEAT`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `N_C01_NAME_00`

#### Variant 1

- variantId: `DLG_C01_NAME_KNOWN_VARIANT`
- priority: `100` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 주민 | `` | 아까 같이 움직이던 친구, 이름이 뭐였지? | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 213 |
| 2 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | [PLAYER_NAME]. | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 208 |
| 3 | PRESERVED_EXISTING_LINE | 주민 | `` | 아, [PLAYER_NAME]. | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 215 |
| 4 | COMMON_CLOSING | 연출 | `` | 주민이 이름을 한번 되짚은 뒤 자기 짐을 챙긴다. 네 친구도 평소 리듬으로 자리를 떠난다. | OWNER_LOCKED_PDF physical 19, lines 6~6 |
| 5 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 가자. 여기서 더 서 있으면 우리도 길 막겠다. | OWNER_LOCKED_PDF physical 19, lines 7~7 |
| 6 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 그건 맞아. | OWNER_LOCKED_PDF physical 19, lines 8~8 |
| 7 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 다친 사람 두고 먼저 가지만 마. | OWNER_LOCKED_PDF physical 19, lines 9~9 |

#### Variant 2

- variantId: `DLG_C01_NAME_ASK_VARIANT`
- priority: `0` / fallback: `true`
- condition: `(없음)` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 주민 | `` | 아까 같이 움직이던 친구 말이야. | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 204 |
| 2 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 그러고 보니 이름을 제대로 못 물었네. 자네 이름이 뭐였지? | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 206 |
| 3 | PRESERVED_EXISTING_LINE | 이름 | `PLAYER` | [PLAYER_NAME] | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 207 |
| 4 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | [PLAYER_NAME]. 그래, 이제 기억하겠네. | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 208 |
| 5 | PRESERVED_EXISTING_LINE | 주민 | `` | [PLAYER_NAME]… 알겠어. | APPROVED_EXISTING_NOTION_SCRIPT # 10. NAME RECOGNITION BEAT, line 209 |
| 6 | COMMON_CLOSING | 연출 | `` | 주민이 이름을 한번 되짚은 뒤 자기 짐을 챙긴다. 네 친구도 평소 리듬으로 자리를 떠난다. | OWNER_LOCKED_PDF physical 19, lines 6~6 |
| 7 | SPOKEN_DIALOGUE | 디모데 | `FRIEND_TIMOTHY` | 가자. 여기서 더 서 있으면 우리도 길 막겠다. | OWNER_LOCKED_PDF physical 19, lines 7~7 |
| 8 | SPOKEN_DIALOGUE | 우리야 | `FRIEND_URIYA` | 그건 맞아. | OWNER_LOCKED_PDF physical 19, lines 8~8 |
| 9 | SPOKEN_DIALOGUE | 드보라 | `FRIEND_DEBORAH` | 다친 사람 두고 먼저 가지만 마. | OWNER_LOCKED_PDF physical 19, lines 9~9 |

### Block 26 — DLG_COACHMAN_C01_HISTORY_CALLBACK

- dialogueBlockId: `DLG_COACHMAN_C01_HISTORY_CALLBACK`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `후속 생활 callback — 현재 Core graph node에 직접 배치하지 않음`

#### Variant 1

- variantId: `DLG_COACHMAN_C01_CALLBACK_ARTISAN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_ARTISAN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[22].variants[0].lines[0] |

#### Variant 2

- variantId: `DLG_COACHMAN_C01_CALLBACK_GUARDIAN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_GUARDIAN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[22].variants[1].lines[0] |

#### Variant 3

- variantId: `DLG_COACHMAN_C01_CALLBACK_TRADER`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_TRADER`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[22].variants[2].lines[0] |

#### Variant 4

- variantId: `DLG_COACHMAN_C01_CALLBACK_MESSENGER`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_MESSENGER`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[22].variants[3].lines[0] |

#### Variant 5

- variantId: `DLG_COACHMAN_C01_CALLBACK_NONE`
- priority: `0` / fallback: `true`
- condition: `(없음)` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[22].variants[4].lines[0] |

### Block 27 — DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK

- dialogueBlockId: `DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK`
- sourceNodeId: `(빈 값 — 등록된 dialogueBlockId로 연결)`
- 연결 node: `후속 생활 callback — 현재 Core graph node에 직접 배치하지 않음`

#### Variant 1

- variantId: `DLG_COACHMAN_C01_RM_ARTISAN_KNOWN`
- priority: `200` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_ARTISAN`

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 왔네, [PLAYER_NAME]. 지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[0].lines[0] |

#### Variant 2

- variantId: `DLG_COACHMAN_C01_RM_GUARDIAN_KNOWN`
- priority: `200` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_GUARDIAN`

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 왔네, [PLAYER_NAME]. 지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[1].lines[0] |

#### Variant 3

- variantId: `DLG_COACHMAN_C01_RM_TRADER_KNOWN`
- priority: `200` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_TRADER`

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 왔네, [PLAYER_NAME]. 지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[2].lines[0] |

#### Variant 4

- variantId: `DLG_COACHMAN_C01_RM_MESSENGER_KNOWN`
- priority: `200` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_MESSENGER`

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 왔네, [PLAYER_NAME]. 지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[3].lines[0] |

#### Variant 5

- variantId: `DLG_COACHMAN_C01_RM_ARTISAN_UNKNOWN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_ARTISAN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번 물길에서는 수문 쪽을 맡았지. 오늘도 물길이 막히면 먼저 어디가 걸렸는지부터 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[4].lines[0] |

#### Variant 6

- variantId: `DLG_COACHMAN_C01_RM_GUARDIAN_UNKNOWN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_GUARDIAN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번 물길에서는 무너지는 가장자리를 맡았지. 오늘도 사람 설 자리부터 안전한지 보자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[5].lines[0] |

#### Variant 7

- variantId: `DLG_COACHMAN_C01_RM_TRADER_UNKNOWN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_TRADER`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번엔 수레가 멈춰도 내려갈 짐은 이어 보냈지. 오늘도 꼭 가야 하는 짐부터 가리자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[6].lines[0] |

#### Variant 8

- variantId: `DLG_COACHMAN_C01_RM_MESSENGER_UNKNOWN`
- priority: `100` / fallback: `false`
- condition: `NPC_MEMORY_TAG` / key: `NPC_COACHMAN` / value: `MEM_NPC_COACHMAN_C01_MESSENGER`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 지난번엔 다음 수레가 들어오기 전에 길 사정을 알렸지. 오늘도 어디까지 지나갈 수 있는지부터 맞추자. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[7].lines[0] |

#### Variant 9

- variantId: `DLG_COACHMAN_C01_RM_KNOWN_NONE`
- priority: `50` / fallback: `false`
- condition: `NPC_FAMILIARITY_AT_LEAST` / key: `NPC_COACHMAN` / value: `NAME_KNOWN`
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 왔네, [PLAYER_NAME]. 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[8].lines[0] |

#### Variant 10

- variantId: `DLG_COACHMAN_C01_RM_UNKNOWN_NONE`
- priority: `0` / fallback: `true`
- condition: `(없음)` / key: `` / value: ``
- secondaryCondition: `(없음)` / key: `` / value: ``

| 줄 | displayRole | 화자 | speakerId | 전문 | 출처 |
|---|---|---|---|---|---|
| 1 | PRESERVED_EXISTING_LINE | 가이오 | `NPC_COACHMAN` | 오늘 길부터 보자. 말이 먼저 싫어하는 데가 있으면 거기부터 확인하면 돼. | UNCHANGED_APPROVED_EXISTING_CALLBACK dialoguePresentationBlocks[23].variants[9].lines[0] |

## 5. Result 7개 연결 전문

| Result node | ResultState | StatVariant |
|---|---|---|
| `N_C01_A_RESULT_BASIC_SKIPPED` | `RES_C01_A_STYLE_ONLY` | `(빈 값 — 미수행)` |
| `N_C01_A_RESULT_BASIC` | `RES_C01_A_BASIC` | `RES_C01_A_BASIC` |
| `N_C01_A_RESULT_DEEP` | `RES_C01_A_DEEP` | `RES_C01_A_DEEP` |
| `N_C01_B_RESULT_STYLE_ONLY` | `RES_C01_B_STYLE_ONLY` | `(빈 값 — 미수행)` |
| `N_C01_B_RESULT_BASIC` | `RES_C01_B_BASIC` | `RES_C01_B_BASIC` |
| `N_C01_C_RESULT` | `RES_C01_C_BASE` | `(빈 값 — 미수행)` |
| `N_C01_D_RESULT` | `RES_C01_D_BASE` | `(빈 값 — 미수행)` |

## 6. 보관용 하위 자료

- [원문 우선권 및 Historical 충돌 5문장](NOTION-C01-PRECEDENCE-AND-HISTORY.md)
- [승인 PDF/TXT/Notion 원고 전문 보관](NOTION-C01-APPROVED-SOURCE-ARCHIVE.md)
- [이전 C01 presentation 24개 block 전문](NOTION-C01-LEGACY-PRESENTATION-ARCHIVE.md)

Notion 게시 시 이 최신 구현·검증 페이지를 현재 문서의 상단에 두고 보관 자료는 하위 페이지로 둔다. 하위 원문 전문은 최신 candidate와 충돌하면 source-priority 기록의 해당 범위에서 Historical로 읽는다. Root가 실제 게시와 링크 교체를 수행하며 이 export 작업은 Notion을 수정하지 않았다.

## 7. 현재 남아 있는 수용 blocker

- `C01_METHOD_BASIC_DEEP_RESULT_SEMANTIC_AND_RENDER_REVIEW_REQUIRED`
- `C01_14_PATHS_7_RESULTS_RESUME_EXACTLY_ONCE_ACCEPTANCE_PENDING`
- `LIVE_CATALOG_AND_SAVE_MEANING_MIGRATION_NOT_ACCEPTED`

후보 문장 연결에서 새 Canon Gap을 추가로 발견하지 않았다는 기록과 별도로, 위 Runtime·UI·live 적용 단계는 단계별 수용 기록으로 확인한다.
