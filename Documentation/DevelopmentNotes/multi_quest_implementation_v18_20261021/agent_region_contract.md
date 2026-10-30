# v18 대표 의뢰·지역 계약

작성 범위: 정본 자료 읽기, Core 정의 5건, 탐방 상태/엔진/저장 envelope 3파일. 원본 Editor와 사용자 저장은 접근하지 않았다.

## 근거와 확정 범위

- 의뢰 정본: https://app.notion.com/p/3ff5072731a78194ba68d6456a9546de 의 2절(물품·수량·지역), 12절(가이오1 전문).
- 지도 정본: https://app.notion.com/p/3ff5072731a781aea081f13640eabecc 의 경로·v6 수치.
- 수업 원안: https://app.notion.com/p/3ff5072731a7819c82c2f1e8e651e32e 의 9-1~9-4절.
- 로컬 대조: `output/exploration_v6_20261020/quests_catalog.json`, `map_plan.json`, `output/lesson_curriculum_v9_20261020/curriculum_proposal.json`.
- root 위임에 따라 신규 기술 ID 4건/재료 ID 3건/인계 장면 ID 4건을 등록했다. MODEL_* 계산 ID를 기존 생산 ID로 사칭하지 않았다.
- 5건 모두 실제 인계 친밀 +2를 같은 규칙으로 적용한다. 별2라는 이유로 +3/+4로 올리지 않는다.

| 의뢰 | NPC | 친밀·선행 | 지역 | 요구품 | 실제 연결 수업 |
|---|---|---|---|---|---|
| 가이오1 · 말이 쉴 자리 | NPC_COACHMAN | 30 | W1 서쪽 초장 | 부드러운 마른풀 3묶음 | 수레·길 판단 배우기 |
| 가이오2 · 묶는 줄도 닳으니까 | NPC_COACHMAN | 60 + 가이오1 완료 | S2 남쪽 광야 | 두꺼운 섬유줄기 4묶음 | 없음 |
| 후람1 · 손잡이를 다시 잡으려면 | NPC_BLACKSMITH | 30 | E2 동쪽 숲길 | 송진 덩이 2개 | 철제 고리 제작 배우기 |
| 이드로1 · 표지가 바람에 풀리지 않게 | NPC_CHIEF | 30 | S1 남쪽 초장 | 질긴 풀줄기 3묶음 | 없음 |
| 이드로2 · 비 맞는 게시판 | NPC_CHIEF | 60 + 이드로1 완료 | E2 동쪽 숲길 | 송진 덩이 4개 | 없음 |

실제 공유재고는 후람1과 이드로2의 송진 총6개다. 부드러운 마른풀·질긴 풀줄기·두꺼운 섬유줄기는 서로 다른 물품이다.

신규4건은 정본의 물품 요청·상황 설명과 반응 대사 ‘초안’ 한 문장만 확인되며, 가이오1처럼 승인된 전체 대사 원고는 확인되지 않았다. `DialogueResourcePath`와 `CompletionText`를 null로 두어 기존 요청 목록과 시스템 인계 확인만 쓰도록 했다. 가이오1의 기존 JSON·ID·대사 전문은 보존한다.

기본 수업 실제 ID는 `ACT_LEARN_COACHMAN_CART_ROUTE`, `ACT_LEARN_BLACKSMITH_FORGE_RING`이다. v17 Current 프로필은 각각 기민28/관찰6/예측6 및 재주28/관찰6/체력6으로 총40XP, 학비60G다. legacy 가이오는 이미40XP, legacy 후람은 기존 재주20XP다. 기존 프로필과 확정 입력은 변경하지 않았다.

가이오·후람·이드로 전용 중급/고급 활동 ID와 원고·학비는 없다. v9의 ★2 협동·응용/★3 마무리는 제안이며, 현재 없는 수업을 해금으로 표시하지 않는다. 이드로 수업도 추가하지 않았다.

## 대표 지역 엔진

| 지역 | 수집 전 진입 거리 | 대표 발견 묶음 | 통과구간→목표구간 조우율/100타일 |
|---|---:|---:|---|
| W1 | 0 | 마른풀3묶음 | 4%→4% |
| S1 | 0 | 질긴 풀줄기3묶음 | 5%→5% |
| S2 | 80 | 두꺼운 섬유줄기2묶음 | S1 5%→S2 8% |
| E2 | 70 | 송진 덩이2개 | E1 4%→E2 5% |

진입 거리까지는 목표 재료를 발견하지 않으며, 그 다음 타일부터 수집한다. 대표 재료1종씩만 구현했다. 전체14지역의 모든 자원 풀·상자·준비품 노드·중간지역 자원 공급은 이번 범위가 아니다. 별/연차/능력치에 따른 지역 해금 조건도 정본에 없으므로 새로 발명하지 않았다.

배경과 적 원고는 기존 초장/새싹을 임시로 공유한다. 새 지역 전용 적·위협·행동이 구현된 것으로 표시하지 않는다. W1의 시드·난수 호출·수집·기존 전투는 보존했다. 활동 ID는 `ACT_EXPLORE_WEST_PASTURE`를 공통 legacy 키로 유지하며 42개 활동/성장 프로필 해시를 바꾸지 않았다.

출발 시 `TrustQuests.GetExplorationRegion(half,slot)`을 고정한다. 공개 상태는 `RegionId/RegionName/ResourceId/ResourceName/Unit/CollectedQuantity/TargetEntryDistance/TargetMovedTiles`다. `CollectedGrassTotal`은 기존 호출 호환 alias다. 상태에 목표 지역과 그 재료가 맞는지, 실제 계획 지역과 같은지 검증한다.

## 저장 계약

구21/22의 raw 탐방 schema1은 W1이며 새 지역/수량 필드가 존재하면 거절한다. raw 검증 뒤 `ExplorationProgressState.TryUpgradeLegacy(run,originalVersion)`가 원래 W1 수량·이동·시간·난수·전투 결정을 보존하고 명시적으로 지역/재료 메타와 schema2를 붙인다. 구 `collectedGrassTotal`은 새 `collectedQuantity`로 옮긴 뒤0으로 둔다. Save23은 payload에 schema2와 새 필드5개를 모두 요구한다. 빈 상태는 schema0을 유지하되 새 필드도 직렬화한다. 신규 형식의 필드 누락을 구 저장으로 추정해 보충하지 않는다.

XP 최대24, 캠핑6시간, 전투1시간, 후퇴/기절·부분 정산·실제 MemoryCombatSession 연결은 유지한다. 저장 전체 업그레이드·실물 재고 검증·UI 연결은 별도 담당자와 통합한다.

## 검증 범위

- Core 정의 파일을 실제 C# 컴파일러로 단독 컴파일해5건과 SHA256 값을 읽었다. Unity 실행 검증은 아니다.
- `agent_region_arithmetic.py/json`은 독립 Python 수식 검산이다. W1 원래/새 알고리즘의 난수·이동·수집·휴식 prefix 288조건과 새 지역 진입 경계128조건을 비교한다. 조우는 최초 발생에서 중단한다.
- 자연 수집 fixture 후보: 9능력 모두10/96시간/half0/slot0에서 runSeed3 W1=마른풀18, S1=질긴풀18, E2=송진6; runSeed4 S2=섬유8. 네 경로 모두 조우없는 후보이며 실제 Unity에서 별도로 재현해야 한다.
- 실제 Unity 통합·저장 이관·공유재고 두 순서·화면 입력은 테스트 담당자의 후속 검증 전에는 통과로 주장하지 않는다.
