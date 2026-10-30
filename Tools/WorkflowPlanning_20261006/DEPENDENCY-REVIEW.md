# Phase 8 작업 의존성 검토 — 2026-10-06

상태: **READ-ONLY REVIEW / 구현 순서 권고**. Production 코드·Asset·Notion·Owner Save를 수정하지 않았다. 이 문서만 작성했다. Unity compile, route 실행, migration, 새 Validator 실행을 수행하지 않았으므로 구현 PASS를 주장하지 않는다.

**첫 코딩 단위는 후보 Registry와 읽기 전용 Validator다.** 기존 승인 ID와 v6 검토 목표를 구분해 등록하고, 현행 C01/C02의 오류를 실제로 보고한다. 이 결과는 `PREPARED / DRY-RUN`이며 A 전체 PASS가 아니다. 현행 C02의 Tombstone 참조가 남은 상태에서 다음 단계 완료로 승인하면 안 된다. A의 기반 코드와 B의 데이터 수정은 작은 단위로 작성할 수 있지만, **현행 Catalog 전체의 수용 게이트는 하나로 유지**해야 한다.

## 1. 읽은 근거와 권위 범위

- `Tools/Phase8Intake_20261006/IDENTITY-AUDIT.md`: 실제 프로젝트·Save14·C01/C02 참조·현행 소스 확인.
- `Tools/Phase8Intake_20261006/REGISTRY-DRY-RUN.md/.json`: exact ID, 승인 상태, 과거 ID, 의미 충돌, 미확인 문자열.
- `Tools/Phase8Intake_20261006/ABILITY-CORE-COVERAGE.md/.json`: 72책임 / 144방법 / Basic37 / Deep12와 활동 카탈로그의 실제 공백.
- [11-4-C. Registry v6 검토 명세](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea): REVIEW. 문자열이 적혀 있다는 사실은 최종 v6 LOCK과 다르다.
- [11-4-D. Save14→15 검토 명세](https://app.notion.com/p/3f05072731a781d0a357d7f0fd81dafe): Save15 CANDIDATE. rewind 전략과 일부 receipt는 source 확인 전 PENDING.
- [11-4-H. 구현 인계](https://app.notion.com/p/3f05072731a78182ace6f20e733bdc02): 상단 2026-10-06 정정에 따라 source 접근 불가는 해소됨. 본문의 과거 BLOCKED 문장은 현행 source 접근 상태로 인용하지 않는다.
- [Phase 7 전문 정본·배포 허브](https://app.notion.com/p/3f05072731a78123b978c149c4db7800): OWNER APPROVED / LOCKED. 승인된 선택 의미와 World Integration은 유지한다. 문서상 구조 감사0은 Unity 구현 오류0을 뜻하지 않는다.

Notion 네 페이지는 이번 검토에서 직접 fetch해 본문을 읽었다. native verification은 unverified였지만, 승인 범위 판단은 본문의 Owner LOCK / REVIEW / CANDIDATE 구분을 따른다. 수정일만으로 기획 권위를 판단하지 않았다.

추가로 `CoreEventDefinition`, `CoreNode`, `ActiveCoreEventState`, `StyleState`, `JobEvidenceState`, 각 evidence record, `CoreEventRunner`, `CoreEventResumeValidator`, `ResultOperationResolver`, `RunState`, serializer/file store를 읽었다. `PROTECTION-SNAPSHOT.json`에는 기존 source-and-save archive 해시 일치 PASS 기록이 있다. 이번 검토에서 archive 전체를 다시 검증한 것은 아니다. 구현 직전에 해당 manifest와 바뀐 파일을 대조하면 되며 이미 확보된 snapshot을 미완료로 되돌릴 이유는 없다.

## 2. 실제 순서에 영향을 주는 차이

| 대상 | 현재 구현 사실 | 작업에 주는 영향 |
|---|---|---|
| C01 | A=장인/J-P/재주16·28, B=수호자/S-N/체력16 | 최신 정본은 장인 S-N, 수호자 J-P다. TXT의 표시 순번을 A/B ID 교환 명령으로 쓰면 안 된다. 선택·Operation·Result·Callback·과거 observation을 함께 확인해야 한다. |
| C02 | A=장인, B=수호자, C=상인, D=발명가. Style/Gate/Dialogue/Completion 본문이 비어 있음 | B T-F/C E-I 교체만으로 완성되지 않는다. B/D 책임 직업과 ENTER Operation부터 현재 정본으로 연결해야 한다. 현재 로컬에 옛 B E-I/C J-P 그래프가 구현됐다고 보고하면 틀린다. |
| C03~C20 | 현재 runtime Asset/EndingSnapshot 구현을 접수 감사에서 찾지 못함 | H의 B/E는 몇 개 patch만 적용하는 작은 작업이 아니다. 미구현 Core의 실제 제작·연결을 별도 단위로 나눠야 한다. Registry에 Event20을 등록한 것과 Data20을 구현한 것을 구분한다. |
| Schema2 | Node.sceneLocationId는 있으나 event.locationId와 schema version 필드는 없음 | 버전 상수만 추가하면 fallback이 구현되지 않는다. Node override → event fallback과 빈 장소 처리까지 검증해야 한다. 이것만으로 SaveVersion을 올리지 않는다. |
| Save resume | 현재 Validator는 버전·event·node 존재·완료 쌍을 검사 | 같은 node 문자열에 다른 책임/축이 연결돼도 통과할 수 있다. semantic compatibility 검사가 Catalog 전환 전에 필요하다. |
| 중복 방지 | Job/Style record는 Operation ID 및 Event ID 중복을 막음 | 일부 중복 방지는 이미 있다. 그러나 branch rollback, source content version, 전역 Operation receipt 또는 pre-event transaction snapshot을 제공한다는 증거는 없다. 이를 있다고 가정하면 안 된다. |

### D 명세를 현재 코드에 그대로 적용할 수 없는 지점

1. D의 C02 stale 조건은 B E-I와 C J-P다. 현 로컬의 **B 수호자 / D 발명가 Foundation 기록**은 이 조건만으로 잡히지 않는다.
2. D의 “A/D는 축이 같으면 resume 가능”은 graph compatibility 확인이라는 조건이 붙어 있다. 현 로컬 D의 직업은 발명가이므로 D J-P 문자열만 보고 전령 경로로 resume할 수 없다.
3. D에는 현 C01의 장인 J-P / 수호자 S-N 기록을 어떻게 현재 계산에 포함하거나 제외할지 명시돼 있지 않다. C01 raw history를 새 축의 관찰로 바꾸면 안 된다.
4. 기존 `RunState.TryUpgradeLegacyVersion()`은 과거 버전을 `CurrentSaveVersion`으로 직접 올리는 경로가 있다. 상수만 15로 바꾸면 기존 v3~13이 Core 의미 이동을 거치지 않고 15가 될 수 있다. 실제 구현에서는 기존 NPC/Life 이동의 **14 중간 경계**를 먼저 유지하고, 그 뒤 Core 이동을 한 번 실행해야 한다.
5. D가 제안한 HistoryLog/debugVersionStamp 사용을 현재 RunState의 기존 필드로 당연시할 수 없다. 이번에 읽은 RunState에는 그 이름의 직렬화 필드가 없다. migration receipt가 정말 추가 저장 필드를 요구하는지는 source에 맞춰 판단한다. 후보 `MIG15_*` 문자열을 승인된 콘텐츠 Stable ID로 등록하지 않는다.

## 3. 정본 공백과 구현자가 결정할 일을 분리

| 항목 | 분류 | 처리 |
|---|---|---|
| C01 현행 Responsibility/Style/Method/Result의 exact ID 연결 | 정본 연결 근거 필요 | 기존 C01 Runtime Sample·승인 Registry·Phase7 선택 원고를 조합해 표를 만든다. 먼저 자료를 찾는다. 확인되지 않은 새 ID를 승인 상태로 만들거나 기존 A/B를 교환하지 않는다. |
| C01 legacy observation의 current 집계 정책, C02 Foundation B/D의 completed/active 정책 | 기존 D가 다루지 않은 의미 공백 | raw 기록 보존과 자동 의미 치환 금지는 확정적으로 지킨다. 정확한 포함/제외·rewind 대상은 근거를 찾은 뒤 결정한다. 남는 기획 의미 공백만 Owner 결정 대상으로 제시한다. |
| C08 새 E-I Dialogue IDs, C20 SLOT_2 exact ID와 실제 variant 구조, C19/C20 special reveal exact 목록 | 출처 회수/확인 작업 | 기존 special sample과 승인 원문을 찾는다. 축약 문자열 확장을 승인 ID로 취급하지 않는다. |
| v6 §7 Reveal/Story 후보12 | 명시적 별도 승인 대상 | 후보 상태를 유지한다. 승인/충돌검사 전 current import 금지. |
| Registry를 C# 목록 또는 serialized data로 구성, 검사기 구조, 보고서 JSON 형태 | 일반 구현 결정 | 구현자가 현재 프로젝트에 맞게 결정한다. 기존 승인 ID를 재승인 대상으로 돌리지 않는다. |
| staged Catalog, checked importer, fixture 경로, canonical signature 검사 구현 | 일반 구현 결정 | 허용된 코딩 범위에서 진행 가능하다. Player에게 새로운 기획 규칙을 만들지 않는다. |
| rewind를 표현하는 코드와 중복 receipt 처리 방법 | 의미 정책 안에서의 구현 결정 | 책임·축·보존 범위가 확정된 대상은 source 구조에 맞춰 구현한다. 같은 의미의 책임 유지가 불가능한 Foundation B/D까지 이 전략으로 덮지 않는다. |
| 능력 카드1장의 단위·여섯 경험의 능력 일치·최소 시점/마감·경합 우선순위·Imprint 기준 | 미확정 획득 규칙 | Core 동기화와 분리해 Owner가 확정해야 한다. 구현자가 20, 2년차, 4/6 같은 이전 제안값을 임의 채택하지 않는다. |

## 4. A/B 검증 교착을 해소하는 방법

현재 C02는 `JOB_INVENTOR`, 옛 B/D Job Operations와 과거 Foundation 경로를 직접 참조한다. **A에서 Data를 그대로 두면서 current-reference ERROR0을 만드는 방법은 없다.** Job을 Active로 되돌리거나 C02를 검사에서 빼면 Validator가 목적을 잃는다.

사용자의 “Error 하나라도 다음 단계 금지”는 그대로 유지한다. 다음과 같이 **작업 단위와 수용 단계**를 구분하는 것이 맞다.

- Registry 자체 규칙의 개별 검사는 성공/실패를 보고할 수 있다. 그 결과로 전체 A 또는 현행 Catalog를 PASS 처리하지 않는다.
- A 기반 코드, schema, C01 수정, C02 수정, importer/compatibility guard는 동일한 **현행 Core 호환 복원 단계**의 작은 작업 단위다. 개별 단위를 검토하고 임시 fixture에서 실행할 수 있다.
- 현행 C01/C02 Catalog와 그 Data를 생성하는 Builder/Audit가 모두 연결된 상태에서 전체 current-reference 검사를 실행한다. **관련 Error가 하나라도 남으면 이 단계의 완료 승인을 하지 않는다.** 다음 Core 제작/Calendar 단계의 완료로 이동하지 않는다.
- 검사 범위는 시작 전에 적는다. C01 하나의 isolated fixture PASS를 live C01/C02 Catalog PASS로 바꾸지 않는다. Core20 전체 검사를 주장할 때는 C03~C20 미구현도 누락 오류로 포함한다.
- 과거 단수 `Data/CoreEvent/C01_Test.asset` 및 legacy fixture는 명시적으로 historical 근거/목적을 분류한다. 현행 C02를 historical로 숨기지 않는다. Tombstone 정의의 존재와 현행 graph가 그 ID를 사용하는 오류는 다르게 검사한다.
- Builder가 현행 Data를 생성하는지, 시험 코드가 과거 fixture를 검증하는지 구분한다. 단순 텍스트 검색의 출현 횟수를 typed reference/graph reachability 검증으로 취급하지 않는다.

이는 Error 허용 목록을 만드는 권고가 아니다. **준비 단계의 실제 오류를 드러내고 같은 단계 안에서 해소한 뒤 하나의 전체 게이트를 통과**하라는 권고다.

## 5. 작은 구현 순서와 완료 조건

### 준비 단위 1 — Registry 후보 + 읽기 전용 Validator

범위: 중앙 Registry 정의, Active/Historical/Tombstone/승인대기 상태, 출처, 구조화된 검사 결과. SaveVersion14, Core Asset, Calendar 동작을 변경하지 않는다.

기존 승인 Job/Stat/Style/Event/NPC/Life 대장을 보존하고 v6의 exact target을 검토 목표로 등록한다. `JOB_INVENTOR`는 Tombstone이며 `JOB_ALCHEMIST`로 Alias하지 않는다. C01 미확인 교체 ID·Reveal 후보12·C08/C20 미확인 ID를 확정 목록에 넣지 않는다.

개별 검사: ID 중복, namespace/type 불일치, Active Job10·Stat9·축4·Side8·Event20 목록, 유효 axis/side 조합, 폐기 ID 재사용, 기존 NPC/Life 대장 누락. 현재 Data 조사에서는 실제 폐기 참조와 미등록/미해결 연결을 오류로 보고한다. Asset을 재생성하지 않는 명시적 audit 진입점을 둔다.

기대 결과: compile 및 Registry 자체 검사 근거, live current-reference 오류 목록과 경로/ID/원인. **전체 상태 PREPARED/DRY-RUN**. 현행 Data 오류가 있으므로 live Catalog PASS와 v6 최종 LOCK은 아직 금지다.

### 준비 단위 2 — exact 연결표 + checked staging/import

Scope를 C01/C02로 명시하고 responsibility → Job → Style → Method → Gate → Result → Completion → Callback → 사용 ID를 한 표로 연결한다. legacy 기록 분류 표도 함께 만든다. Target Data를 임시 Catalog에 준비하고, import 전 검증이 하나라도 실패하면 live Catalog/기존 Asset GUID를 바꾸지 않게 한다.

C01은 TXT 표시 순서를 Stable ID 대응으로 쓰지 않는다. 과거 장인/수호자의 Result/Gate/Coachman 기억 연결까지 확인한다. C02는 이미 승인된 `OP_C02_B_ADD_JOB_LEADER` / `OP_C02_D_ADD_JOB_MESSENGER`를 쓰는 목표를 검증하며 옛 `OP_C02_B_ADD_JOB` / `OP_C02_D_ADD_JOB`에 새 의미를 넣지 않는다.

기존 Builder를 실행하면 옛 정의가 복원되는 문제도 같은 단계 안에서 고친다. importer는 성공 시에만 전체 참조를 전환하고 실패 시 이전 상태를 보존한다. 임시 Catalog 이름·파일 구조·검증 API는 구현자가 정할 일반 코드 결정이다.

### 준비 단위 3 — Schema2 장소 fallback

`CoreEventDefinition.locationId`, content schema version, 장소 resolver를 source 구조에 맞춰 구현한다. Node가 장소를 주면 그것을 사용하고, 비면 event 장소를 사용한다. 둘 다 없을 때 값을 추측하지 않는다. 해당 event의 승인 장소 연결이 요구되는 검사에서는 미해결로 보고한다.

검사: node override, 빈 node의 event fallback, 등록되지 않은 장소, 둘 다 빈 경우, 기존 Asset deserialization, 장면 이동 시 Node 분리. 이 단위로 SaveVersion을 올리지 않는다. 스키마 상수 추가만으로 schema 전체 PASS를 주장하지 않는다.

### 준비 단위 4 — C01 전체 한 편을 isolated fixture에서 검증

Style 변경 외에도 모든 Method 문구, Gate, Result, Completion/Memory/Callback 연결을 최신 정본과 대조한다. current exact 연결이 확인된 경우에만 staged Data와 Builder를 함께 수정한다.

검사: 네 책임, 방법 진입, 실제 Gate 미달/경계/Deep, 각 결과와 완료, 책임별 Coachman callback, Job·Style·Stat 관찰 횟수. UI에서 수호자가 먼저 표시되는지와 A/B Stable 의미는 별도 항목으로 검사한다. C01 fixture 성공은 live 전체 PASS가 아니다.

### 준비 단위 5 — C02 전체 한 편을 isolated fixture에서 검증

Foundation 직업 변경과 본문/Style/Gate/Completion 추가를 함께 완성한다. 최신 정본의 장인 J-P / 지도자 T-F / 상인 E-I / 전령 J-P 및 재주 Basic16·Deep28을 원고 연결로 확인한다. 현재 없는 옛 Style graph를 먼저 구현했다가 새 것으로 바꾸는 중간 단계를 만들 필요가 없다.

검사: 네 책임과 양 Style, Method 양 진입, Basic/Deep Gate, 공통 완료, Job 한 번·Style 한 번, 동일 Operation 재실행·node 재개 시 추가 쓰기0. 책임 선택 후 바로 저장한 Foundation fixture도 별도 검사한다.

fresh 실행에는 기존 `CoreEventRunner.TryInitializeMemorySession`을 사용할 수 있다. disk round trip이 필요한 fixture는 `TryInitializeOwnedSession`의 caller-owned checkpoint writer와 별도 임시 경로를 사용한다. 실패한 초기화가 Owner 기본 slot으로 fallback하지 않는 것도 검사한다.

### 준비 단위 6 — legacy-save guard와 migration fixture

새 Data가 준비돼도 Owner Save를 새 의미의 graph에 바로 연결하지 않는다. Catalog lookup 이후 node 존재 검사만으로 resume를 허용하지 말고 아래를 검증한다.

- event, 책임, primaryJob, Style choice/axis/side, Operation ID의 **확인된 의미 조합**.
- completed EventMemory와 event state의 일치.
- active state의 진행 지점과 graph의 실제 의미.
- stale 또는 provenance를 확정할 수 없는 Save는 명시적으로 migration 필요 상태로 분류. Save 삭제, reset, 새 값 생성, 자동 저장을 하지 않음.

Save14 숫자가 같다는 사실만으로 old Foundation과 새 current Data를 구분할 수 없다. current-looking v14와 old v14의 혼재가 가능한 staged 디스크 fixture에는 내용 signature/manifest를 명시한다. 같은 문자열의 의미까지 바뀌었거나 분류 근거가 부족하면 자동 resume하지 않는다. 이는 Save15를 조기 도입하는 이유가 아니라 **live 전환 전 호환성을 확인하는 이유**다.

완료된 기록은 raw history·완료·유효 Memory·경제/NPC/Life 값을 보존한다. 새 observation을 합성하지 않는다. `JOB_INVENTOR`를 current affinity에서 제외하는 확정 정책과 C02 B E-I/C J-P 제외는 source에 맞춰 구현한다. 그 외 C01과 Foundation B/D의 정책은 exact 근거 확보가 먼저다.

active rewind에서 특히 검증할 사항:

- 현재 `StyleState.TryAddObservation`은 같은 Event의 **모든** old observation을 보고 중복을 막는다. cached count만 재계산하고 old observation을 남기면 rewind 뒤 새 Style 추가가 계속 거절된다. historical 보존과 current 유효 관찰/중복 판정을 구분해야 한다.
- `JobEvidenceState`도 Event당 한 번을 막는다. 옛 Guardian/Inventor 기록을 그대로 둔 채 새 Leader/Messenger Operation을 실행하는 방식은 안전한 migration이 아니다. 직업 의미가 바뀌는 active fixture는 별도의 승인된 처리 규칙이 필요하다.
- 동일 Job Operation이 duplicate로 판정되면 현재 Resolver는 `ActiveCoreEventState.RecordPrimaryJob`를 다시 쓰지 않는다. rewind 상태는 이미 검증된 Job staging/receipt를 유지해야 하며, 기존 ENTER Operation 재실행으로 복원을 기대하면 안 된다.
- pre-event snapshot은 현재 Save에 있다고 가정할 수 없다. 없는 snapshot을 역산해 restart하지 않는다. 지원 불가능한 legacy active 입력은 원본을 보존하고 안전하게 분류·차단한다.

D의 fixture10종에 C01 old A/B completed/active, C02 Foundation B Guardian/D Inventor의 책임 확인 직후, provenance 불명, duplicate receipt fixture를 추가한다. C08/C20 fixture는 source에서 해당 state를 실제 표현할 수 있는 때 검증한다. 현재 없는 EndingSnapshot 자료형에 대한 검사를 끝냈다고 하지 않는다.

**SaveVersion15 채택 조건:** 실제 RunState 저장 구조가 변경되는 경우에만 버전 증가를 판단한다. 의미 호환 검사나 콘텐츠 수정만으로 증가시키지 않는다. 구조 변경이 필요하다면 기존 chain →14→Core migration, invariant 보존, raw history 보존, 두 번째 실행 no-op, deterministic save→load→save, compatible resume와 unsafe input guard가 검증돼야 한다. 통과한 뒤에만 runtime 상수와 writer를 전환한다. 의미 공백이나 실패 fixture가 있으면 Save14와 기존 live 연결을 유지한다.

### 수용 게이트 — 현행 C01/C02 호환 복원 완료

checked staging의 C01/C02 전체 Catalog, Registry, schema, 최신 Builder/Audit, 참조 및 save compatibility 검사를 함께 실행한다. current Tombstone reference0, unresolved semantic mapping0, graph/link 오류0, compile 오류0, 해당 route/fixture 실패0이어야 한다.

새 Owner 호환 Runtime을 노출하기 전에 migration/guard가 검증돼 있어야 한다. 통과 후 Catalog를 검증된 조합으로 전환하고 동일 게이트를 다시 확인한다. 문서 v6 LOCK도 범위에 맞는 실 구현 Validator 근거가 갖춰진 뒤 판단한다. **오류가 하나라도 남으면 다음 수용 단계로 이동하지 않는다.**

## 6. 이후 Core와 다른 시스템의 순서

현행 C01/C02 수용 후에는 **실제 Life 경로에서 C01 한 편을 먼저 통합 검증**한다. 기존 일정/활동 상태에서 activation → 책임/Style/Gate → 완료 → Life 복귀를 실행하고, 도중 save/reload, 예약 유지, 활동 receipt와 자원/NPC 상태 보존, 완료 후 재활성화/중복 지급0을 검사한다. 메모리 fixture PASS만으로 실제 Life 연결 PASS를 주장하지 않는다. 기존 NPC/Life와 Memory combat baseline도 변경 영향 범위에 맞춰 회귀 확인한다. 이 pilot 오류가 남으면 C03 이후 제작 단계를 완료로 승인하지 않는다.

현행 C01/C02 복원이 끝나면 C03 이후를 한 편씩 실제 데이터 제작 → isolated route 검사 → 전체 현행 Catalog 검사로 확장한다. C03~C18의 마지막 수용 게이트에서는 승인 정본의 책임72 / 방법144 / Basic37 / Deep12, 같은 책임의 같은 능력 Deep12, 결과 및 reveal 연결, 242 route를 검증한다. 원고 파싱 수량 PASS를 runtime 경로 PASS로 쓰지 않는다.

C08 E-I, C14/C15/C17 지도자 장면은 해당 편 제작에 포함한다. C19는 비점수 Reflection, C20은 누적 결과 회수·Job10 payoff·snapshot freeze·Presence Map·save/reload를 별도 단위로 검증한다. Calendar 전체 runtime은 Core order, 완료 진도와 reservation 저장 계약을 확인한 뒤 구현한다. 새 Calendar/Ending 상태가 저장 필드를 요구하면 그 실제 변경 때 호환성을 평가한다. 아직 없는 상태를 모두 Save15에 미리 넣거나 후속 구조 변경을 이미 검증된 Save15가 자동 해결한다고 가정하지 않는다.

Phase7의 Y4 C13 Gate, Y5 Festival→C17 soft preference, post-C20 Winter Aftermath, late-job weight는 승인된 구현 목표다. 새로운 quota나 Core 재개방으로 보완하지 않는다. 1k/10k seed, NPC/Life, Memory combat, Build 검사는 해당 동작 구현 후의 회귀 게이트다.

### 능력 카드 논의로 Core를 막거나 바꾸지 않을 것

- 9능력 모두 Core Basic 기회가 있다. 통솔도 C11/14/16/17에 존재한다. 통솔 성장 활동의 공백을 Core 선택의 부재로 보고하면 안 된다.
- 개인수련의 직감/통솔, 배우기의 통솔, 현재 카탈로그의 일하기·의뢰/공동작업·탐방 카드 공백은 **해당 카탈로그의 구현 공백**이다. 전 기획 원고에 콘텐츠가 없다고 단정하지 않는다.
- 여섯 콘텐츠의 카드 획득 조건은 아직 완성 정본이 아니다. 기본 완료 기록의 어떤 사건이 어떤 능력 경험을 남기는지 조사할 수 있지만, 조사표를 Runtime 획득 규칙으로 import하지 않는다.
- 공감/통솔/창의에는 Deep가 없다. Deep 공통 필수 조건을 만들면 현행 정본으로 충족되지 않는다. 창의의 마지막 Core 기회는 C07, 기민/통솔의 첫 기회는 C10/C11이다. 실제 달력 시점은 달력 정본과 연결해서 판단한다.
- Basic와 Deep는 같은 “이벤트 능력 선택” 종류다. 두 경험 유형으로 세거나 미선택 선택·원고 열람·NPC 방문을 실제 수행으로 세지 않는다.
- 카드 규칙을 위해 Core의 승인 문구·Gate·진단 수를 바꾸지 않는다. 카드 규칙 확인과 다른 활동 콘텐츠 제작은 Core의 확정 부분 구현과 병행할 수 있다.

## 7. 첫 작업이 남겨야 할 구체 결과

1. 후보 Registry source와 출처/승인 상태 표. 기존 승인 NPC/Life 증분 대장 누락0.
2. 변경 없이 실행 가능한 읽기 전용 Validator. ID 정의/참조/역사 fixture/현행 Builder를 구분.
3. Registry 자체 검사 결과와 현행 C01/C02 오류 목록을 분리한 JSON/Markdown report. 검사 범위·입력 hash·오류 경로/ID·상태 `PREPARED/DRY-RUN` 포함.
4. 다음 같은 단계 안에서 고칠 C01/C02 exact 연결 및 save-policy 공백 목록. 사용자 결정이 필요한 미확정 의미와 일반 구현 선택을 구분.
5. Compile 근거 및 검사기 자체가 실제 invalid 입력을 잡는 좁은 fixture: 중복 ID, 잘못된 namespace, Tombstone current reference, 누락 Job/Stat/Style, historical Tombstone 허용. 의미 있는 검사기 검증만 작성한다.

이 첫 단위는 정본 공백을 임의로 채우지 않고도 바로 구현할 수 있고, 뒤의 데이터/이동 작업을 검사할 공통 기반을 만든다. 현행 C02 오류를 없앤 것으로 주장하지 않는 것이 이 단위의 핵심 완료 조건이다.

## 8. 상세 워크플로우 최종 교차 검수 보완

첫 구현 범위와 W4의 Load guard·저장 이행 경계는 현재 코드에 맞는다. SaveVersion은 실제 RunState 저장 구조가 변경될 때만 증가시킨다.

- **C02 생활 일정:** 현재 `LifeCoreSchedule_Test.asset`의 entries는 C01(1년차 5월 후반) 한 개다. resolver는 명시된 고정 일정 예약을 평가한다. W5에 C02의 승인 Window·날짜·선행 조건 회수와 연결, 일정 누락·이미 지난 저장·완료 후 중복 예약 검사를 포함한다. 새로운 날짜나 Stable ID를 지금 확정하지 않는다.
- **Core 대화 재개:** 현재 Core 저장은 노드와 선택 확정 checkpoint 기준이며 문장·글자 커서가 없다. 기본 검수는 해당 checkpoint로 돌아와 본문을 다시 표시해도 Evidence·결과가 중복 적용되지 않는지 확인한다. 정확한 문장 중간 이어보기는 실제 추가 필드·표시 정책을 확인하고, 구조가 변경되면 W4의 저장 이행 범위에 포함한다.

이 두 보완은 제작 순서와 검사 범위를 명확히 한 것이며 해당 Runtime을 새로 구현하거나 실행했다는 의미가 아니다.
