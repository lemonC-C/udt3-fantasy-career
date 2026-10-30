# Schema2 장소 조회·진단 준비 완료 — W1 100% · 워크플로우 15% / 2026-10-06

상태: **CURRENT 실행 결과 / W1 준비 완료 / W2 Canon 연결 확정 대기**. 최신 원고의 책임·직업·방법 축을 다시 설계하지 않고, 미확정 Stable ID에 의존하지 않는 장소 조회 규칙을 한 기능으로 구현했다. 실제 C01/C02 정본 Import와 기존 저장 의미 이행은 아직 HOLD다.

## 1. 현재 단계와 진척도를 보고하는 기준

Owner 요청에 따라 이후 각 보고에는 현재 W단계, 해당 단계 준비 완료율, 전체 워크플로우의 완료 단계 비율을 함께 표시한다.

| 구분 | 이번 완료 시점 |
| --- | --- |
| 이번 작업 단계 | W1 — Registry/Schema 검증·저장 의미 분류 |
| W1 준비 체크포인트 | 5/5, 100% |
| 다음 단계 | W2 — 새 C01 정본 데이터·공통 대화 연결, 정확 ID/binding 확정 대기 |
| 전체 단계 | W0~W12, 총13개 |
| 완료한 대단계 | W0·W1, 2/13 |
| 전체 워크플로우 단계 완료 비율 | 2/13×100=15.38%, 보고에서는 약15% |
| 게임 누적 제작률·출시 준비율 | 이 수치로 대신 계산하지 않음 |

이 비율은 **이번 최신 정본 전환 워크플로우의 검수 단계 완료율**이다. 단계별 작업량이 다르므로 출시까지 남은 시간의15% 완료나 전체 게임 제작15%로 해석하지 않는다. 기존 생활·13NPC·전투·기억 기반의 구현과 검증 성과는 그대로 유지하며 아래 후속 통합에 재사용한다. Phase1~7 원고 LOCK을 출시 구현87.5%로 계산하지 않는다.

W1 준비 체크포인트를 고정했다: ①읽기 전용 Registry·참조 검증, ②오류/Canon Gap 분류·승인 출처 회수, ③Job/Style/Stat/Result와 저장 시대의 의미 분류, ④checked staging 도구·미완성 자료 차단, ⑤Schema2 장소 조회/진단 준비. 기존 검사85·200과 이번 장소 검사145를 근거로 준비5개를 닫았다. 현행 콘텐츠 오류0·실제 Core 수용·Save 이행은 W2~W4의 별도 적용 게이트다.

## 2. C18까지 원고가 완료됐는데 C01/C02부터 적용하는 이유

책임·방법 원고는 C01~C18까지 확정됐고 C19/C20의 특별 서사도 정본 범위다. **전체20Core를 Unity에 적용하는 계획을 유지한다.** 현재 실행 Catalog에는 C01/C02가 있고, 이전 원고로 구현한 선택·저장 의미가 최신 Phase7과 다르다.

C01/C02에서 정확 원문 이식, 선택 결과 exactly-once, 저장·재개, 생활 복귀를 검증해 공통 runner·authoring·QA 기준을 먼저 확정한다. 같은 문제를 후속16Core의 데이터와 저장까지 확산시키지 않기 위한 제작 순서다. 실제 적용은 W2 C01 → W3 C02 → W4 Save/Catalog → W5 생활 통합 → W6 C03~C18 연차별 확장이다. 이후 W10에서 C19/C20 특수 흐름·최종 결과·회고를 연결한다.

W6는 이미 승인한 원고를 다시 기획하는 단계가 아니다. Core마다 내부 원문/경로/저장 검증을 수행하고, Owner 플레이는 대표 기능 묶음이 완성됐을 때 요청한다. 기존 생활·NPC·전투를 처음부터 다시 제작하는 것도 아니다.

## 3. 구현한 한 기능과 승인 출처

장소 규칙은 11-3-6 C19/C20 LOCKED의 마지막 **“Owner 승인 반영 — LOCKED”**에 명시돼 있다: 한 장면=한 장소, 장소가 이동하면 Node를 나누고, Node.sceneLocationId가 비면 Event.locationId를 사용한다. [승인 원문](https://app.notion.com/p/3db5072731a78114a7f8dcdfdbee059c), [Phase8 계약 §5](https://app.notion.com/p/3f05072731a7815a94c2f655d6aea4c4)도 Schema2 목표를 명시한다. 장소 처리 규칙의 재승인은 필요하지 않았다.

- CoreEventDefinition에 콘텐츠 schema/contentVersion과 선택적 대표 장소를 추가했다. 기존 Asset은 schema1/content1 기본값으로 읽는다. 실제 현재 Asset에 새 필드를 저장하거나 schema2로 일괄 승격하지 않았다.
- CoreEventContentSchema는 지원1/2와 현재 authoring 목표2를 분리한다. staging-manifest의 schemaVersion1은 도구 입력 계약이므로 그대로 유지한다.
- 공통 CoreSceneLocationResolver는 실제 Node를 먼저 확인하고 **Node 명시 장소 → Event 대표 장소 → Canon Gap**을 반환한다.
- 없는/중복 Node, 지원하지 않는 Schema, 잘못된 contentVersion, Schema1의 Node override, 잘못된 LOC_ 형식을 거절한다. 잘못된 명시 값을 정상 Event fallback으로 숨기지 않는다. 이전 Node의 장소를 이어받지 않는다.
- Runtime getter는 현재 Event/Node의 장소를 조회할 뿐 상태·Operation·Memory·Flag·Save를 쓰지 않는다.
- Editor validator는 Location의 등록·타입·승인·폐기·Schema와 빈 장소를 읽기 전용으로 검사한다. Runtime의 raw 조회 성공은 Registry 등록 또는 Canon 장면 배치 승인을 뜻하지 않는다.

현재 C01 31개/C02 14개 Node와 대표 장소는 비어 있다. 이45개 위치를 **SCENE_LOCATION_MISSING GAP**으로 드러냈다. 장소 ID45개가 새로 필요한 것이라는 뜻은 아니다. 장소 부재를 현재 Runtime의 새로운 진행 차단 조건으로 적용하지 않아 기존 플레이를 보존했다. 실제 장소 배치와 배경·연출 소비는 W2 이후 콘텐츠 연결 범위다.

## 4. 실제 최종 Unity 검증

최종 근거는 `Tools/CoreSchemaLocation_20261006/audit-02`다.

| 검증 항목 | 최종 실제 결과 |
| --- | --- |
| Unity / 실행 방식 | 6000.6.0f1, 격리 batchmode/nographics |
| exit / C# 컴파일 오류 / 경고 | 0 / 0 / 0 |
| 새 장소 기능 자체 검사 | 145 PASS |
| 기존 Registry / staging 자체 검사 재실행 | 85 / 200 PASS |
| 기존 C01 결과 경로 / C02 책임 경로 | 7/7 / 4/4 PASS |
| 기존 저장·재개·중복 Operation·Visual Seed | 회귀 PASS, Save14 |
| 현재45Node 장소 진단 | ERROR0 / GAP45, 임의 채움0 |
| 기존 Canon current 오류/출처 Gap | ERROR20 / GAP24 참조, 숨기지 않음 |
| actual target 준비 | ERROR50/GAP122 위치 진단, Import=false |
| 최종 실행 보호 source | 1,031파일 전후 SHA 일치 |
| Owner 저장 | 두 실행 모두 지문 UNCHANGED |
| Production Core Asset·RunState 구조 | 동일, SaveVersion14 유지 |

145+85+200=430은 검증 도구/장소 기능 자체 검사 수다. 기존 Core7/4 경로와 합쳐 새 정본 Core 경로 검증 수로 쓰지 않는다. current ERROR20/GAP24와 장소 GAP45도 서로 다른 검사 범위라 합산하지 않는다. 기존 C01의7경로 회귀는 최신 Method14경로 완료를 뜻하지 않으며 C02 책임 checkpoint 회귀도 최신 C02 완주 완료가 아니다.

첫 audit-01은 테스트 fixture 준비가 실패했다. Unity FromJsonOverwrite가 생략된 nested 장소값을 보존해 빈 override fixture가 아니었다. 테스트에서 명시적으로 빈 값으로 만들고 audit-02에서145검사와 모든 회귀를 통과했다. Runtime 규칙을 느슨하게 바꿔 통과시키지 않았다. 첫 실패 로그·지문·원문은 삭제하지 않고 이전 실행으로 보존했다. runner도 미완료 report 파일이 없을 때 원래 실행 실패 진단을 가리지 않도록 보완했다.

배경 표시/모바일 기기/그래픽 Play/새 Core 전체 원고 QA를 이번 batch 실행의 PASS로 기록하지 않는다. 화면과 입력은 바꾸지 않아 Owner 추가 플레이를 요청하지 않는다.

## 5. 검토 파일과 다음 작은 작업

기존 변경2개는 CoreEventDefinition의 메타데이터/대표 장소와 CoreEventRunner의 읽기 조회뿐이다. 새 CoreEventContentSchema·CoreSceneLocationResolver·Editor validator/selftest/audit와 각 meta, guarded `Tools/Run-CoreSceneLocationAudit.ps1`를 추가했다. 기존 CoreNode.sceneLocationId는 재사용하고 C01/C02 전용 규칙을 공통 Runtime에 넣지 않았다.

`pre-change`에 원본2파일과 이전1,021파일 보호 대장을 보존했다. `PRE-CHANGE-SCOPE-VERIFICATION.json`, `SOURCE-PROTECTION-VERIFICATION.json`, `WORKFLOW-PROGRESS.json`, 승인 Notion fetch와 audit-02 전문이 실행 근거다.

다음 W2 진입에 필요한 정확 문자열 검토는 `CANON-ID-ADOPTION-REVIEW.md` 전문에 있다. C01 신규10개 후보, 기존 C01 채택 근거 미회수9개, C02 기존 REVIEW10개를 구분해 **총29개**를 제시했다. 한국어 책임·방법·수행 원고는 승인 원문 그대로이며 신규 이름 채택과 원고 승인을 혼동하지 않는다. 새 Action Node/Dialogue 이름은 추가하지 않았다. C01 공유 Node 재사용과 C02 B 공유 Node 최소안은 후보 binding이며, C02 C의 실제 수행/Result 시점은 수용 전 후속 검토 대상이다.

기존 Owner 지시 **“LOCKED Stable ID가 없으면 절대 임의로 만들지 말고 Canon Handoff Gap으로 보고한 뒤 Owner 승인을 기다려”** 때문에29개 검토 문자열은 Registry/실제 Core에 아직 등록하지 않았다. 일반 구현·검수 권한을 다시 요청하는 것이 아니다. 정확 채택 근거를 확보하면 W2의 새 회차 C01 한 기능부터 원문14경로·결과7종·재개·중복 기록을 검증한다. 저장 의미 이행이 통과하기 전에 live Catalog를 교체하지 않는다.

다음 재실행이 필요할 때는 새 evidence 경로를 사용한다:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Run-CoreSceneLocationAudit.ps1 -EvidenceDirectory D:/unity/project/UDT3/UDT3/Tools/CoreSchemaLocation_20261006/audit-03
```

audit-03은 다음 실행 예시이며 완료 근거는 audit-02다. 이전 실행·원고·검토 전문은 최신 보고의 하위 메뉴에 보존한다.
