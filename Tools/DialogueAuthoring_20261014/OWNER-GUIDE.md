# 공통 대화 원고 Inspector — 2026-10-14

상태: 구현 및 격리 Unity 자동 검증 완료, Owner 실제 화면 확인 대기.
워크플로우: 데모 D1 원고 편집 도구. W7 HOLD. 기존 완료 W0~W6 7/13 ≈54%는 대단계 개수 기준이며 출시 완성률이 아니다.

## 사용법

1. Play를 종료하고 상단 `UDT3 → 대화 원고 → Inspector에서 편집`을 연다.
2. `원고 파일 찾기`로 원고를 고르거나 Project의 원고 파일을 `원고 파일` 칸에 넣는다.
3. 문구 검색/문구 선택/이전·다음으로 원하는 대사, 나레이션 또는 선택지를 찾는다.
4. 본문을 고친다. Enter는 줄바꿈, Ctrl+Z는 저장 전 편집 취소다. 아래에는 읽기용 미리보기가 보인다.
5. `원고 저장`을 누른 후 Play를 다시 시작하여 해당 장면을 확인한다. 이미 출력 중인 대화에는 실시간 적용되지 않는다.

프롤로그는 기존 `UDT3 → 프롤로그 → 원고 편집`을 계속 쓴다. 해당 도구의 장면/배경/초상 기능은 유지된다.

## 원고 위치

- NPC 첫 방문: Resources/RoutineDialogues.
- NPC 반복/관계/상황: RoutineSituationTests, Npc13SituationTests, Stage1EntryTests, Stage1RoutineTests, Stage1MemoryTests, Stage1MicroTests. 기존 폴더명에 Tests가 있어도 실제 로딩되는 콘텐츠가 포함되어 있다. 편집한다고 해금되거나 해당 대화가 강제로 등장하지 않는다.
- 방문 전후/인사: VisitPreludes, VisitGreetings.
- 책 구매 안내: VisitPurchases/Books.json.
- 이드로 온보딩: FlowOnboarding/ChiefOnboarding.json. `이드로 |` 등 화자 접두부는 유지하고 그 뒤 문장을 수정한다.
- 코어 이벤트: Data/CoreEvents/C01_Phase7.asset ~ C18_Phase7.asset. dialoguePresentationBlocks는 대사/나레이션, presentationTexts는 선택지/게이트 표시 문구다. 목록에는 이전 테스트 자료도 있을 수 있으므로 현재 카탈로그가 참조하는 위 파일을 사용한다.
- 활동 설명/결과: Data/System/ActivityPlanCatalog.asset. resultDefinition의 texts와 repeatText는 반복 결과 문구다.
- 독립 전투 원고: Resources/CombatTests/PrototypeV05.json. 편집이 본편 전투 신규 연결을 만드는 것은 아니다.

현재 JSON 편집 대상은 122파일, 편집 가능한 문자열 3,029개다. 대사뿐 아니라 화자 표시명/제목/선택지도 포함한 수치다. 파일별 목록은 editable-json-inventory.csv. 코어/활동 ScriptableObject 문자열은 이 집계와 별도다.

## 보호와 보관

- 공통 편집기는 문자열만 노출한다. Stable ID, 노드 연결, 배열 개수/순서, 보상, 조건, 화자 종류/NPC ID는 수정하지 않는다.
- situationText는 자동 상황 확인 프로필과 일치해야 하는 판정값이어서 보호한다. 대사 본문 text와 구별한다.
- 빈 문장, 새 서식 태그, 온보딩 화자 접두부 변경은 저장을 막는다. 생활 대화/방문 JSON은 기존 스키마 검증도 실행한다.
- 원본 파일 또는 다른 Inspector에서 원고를 바꾸면 충돌을 알리고 덮어쓰지 않는다.
- 저장 전 원본과 저장 후 수정본을 모두 Tools/DialogueAuthoringBackups/날짜시간/원본경로에 보관한다.
- Editor 전용 DialogueManuscriptWorkspace.asset에 편집 초안을 보관한다. 다른 Inspector로 이동할 때 저장된다. 게임 빌드/RunState에 들어가지 않는다. 원고 저장 전에는 실제 게임 문구가 바뀌지 않는다.
- 생성 도구가 원고를 다시 만들 때 Owner 수정본과 반드시 병합해야 한다. 이 도구는 모든 외부 생성기의 쓰기를 차단하는 시스템은 아니다. 덮어쓰기가 생기면 저장 후 백업으로 수정본을 복원할 수 있다.
- 원문 출처 sourceSha256/sourceText는 역사 근거로 유지한다. Inspector 수정은 출처 원고를 재승인하거나 Notion 본문에 자동 동기화하는 동작이 아니다.

## 이번 변경 범위와 제한

대화 원고 문자열을 Inspector에서 수정하는 공통 편집기를 추가했다. 새 장면/선택지 추가, 분기 변경, 줄마다 NPC 교체 및 초상 지정은 이번 공통 편집기에 포함하지 않았다. 기존 프롤로그 전용 편집기에서는 기존 기능대로 가능하다. 아직 구현되지 않은 데모 엔딩 화면/원고는 편집 대상으로 생성하지 않았다. 코드에 고정된 일반 UI 안내·시스템 메시지는 원고 편집 대상이 아니다.

기존 런타임 로더와 SaveVersion18을 유지한다. 게임 원고를 새 문장으로 임의 교체하지 않았다.

## 검증

Unity 6000.6.0f1 격리 복사본에서 컴파일 및 자동 검증 PASS. 검사 항목: Resources JSON 128개(참고 원고 포함)의 무수정 입출력 일치, 한글/줄바꿈/따옴표/역슬래시/이모지 저장, Stable ID 편집 거부, Inspector 편집 Undo, JSON 저장/재로드/기존 RoutineDialogueDefinition 해석, 외부 파일 변경 충돌 거부, C05 복사본 문자열 저장 및 이벤트/시작 노드 보존. 최종 로그에 C# 컴파일 오류/예외 없음. 실제 Inspector 조작과 게임 화면 읽기 확인은 Owner 대상이다.

Owner가 수정한 ReturnDayContent.asset의 작업 전후 SHA256:
73D01B114094B128769F166CB521E6DAA652A2402969777B2933D7D164A6674E
원본을 수정하지 않았으며 ReturnDayContent.owner-backup.asset.txt로 별도 보관했다.

## Owner 확인 3가지

1. NPC 대사 한 문장을 수정·저장하고 해당 방문을 다시 실행한다.
2. Core 선택지 문구 한 곳을 수정하고 해당 이벤트에서 줄바꿈/표시를 확인한다.
3. Inspector를 다른 대상으로 옮겼다가 메뉴로 돌아와 수정 초안이 남는지 확인한다.

문구 확인 후 원래대로 되돌리고 싶다면 저장 전에는 Ctrl+Z, 저장 후에는 이전 원고 백업을 사용한다.
