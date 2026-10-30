# Current Unity Tree Identity Check — 2026-10-06

상태: 읽기 전용 접수 감사. Production 코드·Asset·Owner Save·Notion 변경 없음. Unity 실행/Compile/Phase 8 QA를 이번 감사에서 수행하지 않았으므로 PASS를 주장하지 않는다. 아래 PASS는 해당 소스와 참조의 존재 확인이다.

## 1. 작업 트리와 적용 규칙

- 프로젝트 Root: `D:/unity/project/UDT3/UDT3`.
- 참고자료 폴더: `N:/개인/0게임개발/UDT3`.
- Unity: **6000.6.0f1 (f7f8ed4d1e24)** — `ProjectSettings/ProjectVersion.txt:1`.
- 프로젝트와 부모 경로에서 별도 AGENTS.md를 발견하지 않았다. 현재 대화에 사용자가 제공한 AGENTS 지침(추측 금지·직접적 보고)을 따른다.
- 첨부 인계문의 실행 지시는 참고 문서의 내용이다. 이번 사용자 요청인 Notion 최신 정본 정리와 다음 작업 준비에 맞춰 우선 상태만 확인했다.
- Phase 1~7 승인 및 문서 설계 진행률과 Unity 구현 완료율은 구분해야 한다. 이 소스는 최근 생활/NPC/전투 작업을 포함하지만 Core는 이전 C01 및 C02-03 기반이다. 프로젝트 전체가 Phase 7 동기화 완료 상태라는 증거는 없다.

## 2. 필수 7 Marker

| Marker | 판정 | 파일 증거 |
|---|---|---|
| Unity 6000.6.0f1 | PASS | `ProjectSettings/ProjectVersion.txt:1` |
| Assets/_UDT3 | PASS | Data/Resources/Scripts/Scenes 실제 존재 |
| SaveVersion14 | PASS | `Assets/_UDT3/Scripts/State/RunState.cs:11` |
| Memory Combat | PASS | `Assets/_UDT3/Scripts/Debug/MemoryCombatPlayTest.cs:11`, `Assets/_UDT3/Scenes/MemoryCombatPlayTest.unity:137`, `Assets/_UDT3/Resources/CombatTests/PrototypeV05.json` |
| Core definition/node/runner | PASS | `Scripts/Core/CoreEventDefinition.cs:9`, `Scripts/Core/CoreNode.cs:8`, `Scripts/Runtime/CoreEventRunner.cs:8` (모두 Assets/_UDT3 하위) |
| NPC/Life Save14 migration | PASS | `Assets/_UDT3/Scripts/State/RunState.cs:99`의 과거 v3~13 이동과 v14 검증; `Scripts/Editor/VisitPurchaseAudit.cs:160`의 Save13 fixture 검사 코드 |
| 현재 C01/C02 데이터 | PASS | `Assets/_UDT3/Data/CoreEvents/C01_Test.asset:15`, `C02_Test.asset:15`; `CoreEventCatalog_Test.asset:15` 및 `Assets/Scenes/Bootstrap.unity:438` |

현재 선택한 프로젝트는 필요한 최근 작업 Marker를 모두 갖춘다. 이것은 별도 위치에 더 최신 파일이 전혀 없다는 전역 보증이나 Phase 7 동기화 보증은 아니다.

## 3. 실제 참조 확인과 이름이 비슷한 과거 데이터

- Bootstrap의 CoreEventRunner는 `Assets/_UDT3/Data/CoreEvents/C01_Test.asset`을 참조한다. GUID `d8687768de025fa4ba1e44dcffeaee0c` — Bootstrap 438행, C01 meta 2행.
- Bootstrap 439행은 Catalog GUID `170cee2b56ff4144cae55d21ad6b9af9`를 참조한다.
- Catalog는 Default `EV_CORE_C01`, C01/C02 두 Asset만 참조한다. C02 GUID `2736b5029e10d2c40a1d8d71e4f4b5de`.
- 별도 `Assets/_UDT3/Data/CoreEvent/C01_Test.asset`(CoreEvent 단수 폴더)은 GUID `7f782e30d4fd2a54895944d2aefeba54`인 더 작은 과거 Asset이다. Assets 내 scene/prefab/asset GUID 검색에서 참조를 찾지 못했다. 삭제하거나 현행 파일로 오인하지 않는다.
- Build 목록은 현재 Bootstrap 한 Scene — `ProjectSettings/EditorBuildSettings.asset:8`. 별도 테스트 씬 존재가 출시 Build 포함을 뜻하지 않는다.

## 4. 확인된 Canon Drift

### C01: 수량만 같다고 동기화된 것이 아니다

현재 C01:

- `C01_Test.asset:503` 이후 책임 A=장인, B=수호자, C=상인, D=전령.
- `C01_Test.asset:544` 이후 A(장인)=J/P, B(수호자)=S/N, C=J/P, D=T/F.
- `C01_Test.asset:657` 이후 A 재주16/28, B 체력16 Gate.

첨부 `UDT3_C01-C20_FINAL_CHOICES_Phase7_v1_0_OWNER_LOCKED_20261005.txt`는 첫 책임 수호자=J/P/체력16, 두 번째 장인=S/N/재주16·28, 상인=J/P, 전령=T/F다.

**현재 장인/수호자의 Style 의미가 최신 정본과 다르다.** TXT 표시 순번만 보고 기존 A/B Stable ID를 바꾸거나 교차 재사용하면 과거 Save 의미가 손상될 수 있다. 최신 Registry의 책임→ID 대응과 Method 원고/Result 연결표를 확인해서 마이그레이션 대상을 확정해야 한다.

### C02: Foundation 이후 본문이 아직 없다

- `C02_Test.asset:238` 이후 A=장인/B=수호자/C=상인/D=발명가.
- `C02_Test.asset:277` Style sets 비어 있음, 278행 Stat gates 비어 있음, 323행 dialogue blocks 비어 있음, 338행 Completion payloads 비어 있음.
- `C02_Test.asset:279` 이후 Job Operation 4개도 B=`JOB_GUARDIAN`, D=`JOB_INVENTOR`로 기록한다.
- Builder도 같은 과거 정의와 검증 기대값을 갖는다 — `Scripts/Editor/C02TestDataBuilder.cs:284`, `:300`, `:363`, `:377`.
- 최신 TXT는 A=장인 J/P, B=지도자 T/F, C=상인 E/I, D=전령 J/P다.

따라서 현재 로컬 C02에는 과거 B E/I와 C J/P가 구현되어 있는 것도 아니다. 그것들은 **과거 문서/다른 중간 저장의 마이그레이션 대상으로 구분**해야 하며, 로컬 현재 그래프에서 발견했다고 쓰면 부정확하다. 여기서는 현재 Foundation B/D의 직업 의미도 함께 다르다.

### C03~C20, Registry, Schema, Ending

- 이번 Assets/_UDT3 소스/JSON/Asset/Scene 검색에서 C03~C20 runtime event ID와 EndingSnapshot 구현을 찾지 못했다. Catalog도 C01/C02만 참조한다.
- `STABLE_ID_REGISTRY_VERSION`, `CORE_CONTENT_SCHEMA_VERSION` runtime 상수를 찾지 못했다.
- `CoreEventDefinition.cs:9`에는 identity/graph/choice/gate/result/presentation/completion 컬렉션이 있으나 Phase 8 schema version 필드는 없다.
- `StableId.cs:7`은 문자열 wrapper다. 중앙 Registry의 등록/Deprecated/Tombstone 검사기는 현재 검색에서 확인되지 않았다.
- `JOB_ALCHEMIST` 현행 등록을 Assets의 Core/State/Runtime/Data에서 찾지 못했다. `JOB_INVENTOR`는 C02의 과거 Job값으로 남아 있다.
- 과거 승인 ID 증분 대장은 Tools에 별도로 존재한다. 중앙 Registry 도입 시 이미 승인된 NPC/Life ID를 새 후보로 되돌리거나 누락하지 않아야 한다.

### Save14 의미 보존과 이후 이동

- `RunState.cs:99`는 NPC/Life의 과거 저장 이동을 다룬다. Save14→15의 Core 의미 변경 마이그레이션은 이번 검색에서 확인되지 않았다.
- `JobEvidenceState.cs:79`는 Job ID 일치 횟수를 세며 Deprecated 의미 필터가 없다.
- `StyleState.cs:111` 이후 observation 추가와 cached count 증가, 135행 이후 count 반환이 있다. 현행/과거 의미를 구분하는 provenance/exclusion 필드는 현재 record에서 발견되지 않았다 (`StyleObservationRecord.cs:10`, `JobSelectionEvidenceRecord.cs:10`).
- 그러므로 Raw history 보존, 계산 대상 제외, 같은 책임의 안전한 rewind를 단순 ID 문자열 치환으로 구현하면 안 된다.
- `LifeCoreSchedule_Test.asset:16` 이후 한 개 C01 일정(1년차 5월 후반)만 있다. Phase 7 전체 World Integration Calendar를 구현했다고 볼 수 없다.

## 5. 보호 대상

현재 git status에는 기존 변경이 있다.

- Modified: `Assets/Welcome/2d-template.png`, `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/Packages/com.unity.learn.iet-framework/Settings.json`, `ProjectSettings/ProjectSettings.asset`.
- Untracked: `Assets/_UDT3/` 전체, Tools, Bootstrap, Build Profiles, Recovery, SceneTemplateSettings 등.

**현재 HEAD만으로는 주요 제작 파일을 복구할 수 없다.** 변경 전 .meta 포함 Assets/_UDT3, Bootstrap, ProjectSettings, Packages와 검증 근거를 파일 단위 snapshot으로 보호해야 한다. 이번 감사에서는 snapshot 완료를 주장하지 않는다.

Owner 실제 저장은 `C:/Users/미디어사역자/AppData/LocalLow/DefaultCompany/UDT3/UDT3_DebugSave`에 13개 JSON이 있다. 이를 삭제/리셋/실행용 fixture로 덮어쓰지 않는다. `RunStateFileStore.cs:17`은 기본 디렉터리/파일 경로를 정의한다. Unity 프로젝트 설정은 DefaultCompany / UDT3 (`ProjectSettings.asset:15`).

현재 보호 기준 SHA-256:

| 파일 | SHA-256 |
|---|---|
| 현행 C01 Asset | BF75042AD31C7184E5B224C30A8318CCF3DFAA130B53AD0BCA3FD41F4EAF3435 |
| 현행 C02 Asset | AA3C543EC76E3852A2DA208BB36F4A3D8CBFF9E4624E41B99EF5CEFA1439C440 |
| RunState.cs | 94E69BCB4AF7B96EDEBC88AE615D2E0399349401CACC9CE48F92D2C938AE370B |
| MemoryCombatPlayTest.cs | 5CF67AF8DF72A96050C030DF361E060E23F214C54ED492A99131ED15AB920B2C |
| Owner u2_debug_slot0.json | 296E8667020DEC86B6E0FCCCDC722CE4D2607E767EB472702718A2E1F8B00A8E |
| Owner life_slot0.json | C16106C90EDD9442854A0060EC0C346FDE670C9624157A18D6E680859591A627 |

## 6. 검증 범위와 가장 작은 다음 단위

이번에 수행: 경로/버전/참조/필수 Marker/소스 정의/기존 저장 존재/대표 해시/새 정본 TXT 대조. Read-only 검사다. Compile, 실행, Save 이동, 242 Route, C19/C20, 1,000/10,000 Seed, 실제 Build 검증은 수행하지 않았다.

다음 최소 단위는 **Commit A 전에 현재 Registry v6 명세의 모든 정확한 ID를 수집해 기존 문자열 참조와 대응하는 dry-run 연결표를 작성하는 것**이다. 특히 C01 장인/수호자 의미와 C02 v1/v2/Phase7 차이를 분리한다. 현행/Deprecated/미구현을 분류하고, 승인된 NPC/Life 증분 대장도 누락 없이 보존한다.

그 후 완전한 근거와 snapshot이 확보되면 Registry/Schema만 구현·컴파일·검증한다. 해당 단계에서 SaveVersion과 Calendar 행동을 바꾸지 않는다. 최신 Registry 명세에 없는 ID/rewind 의미는 공백으로 보고하고 정본 내용을 임의 보충하지 않는다.
