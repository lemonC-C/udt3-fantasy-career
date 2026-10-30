# W1 Registry 읽기 전용 검증 실행 준비 — 2026-10-06

이번 자료는 실행 방법과 보호 절차에 대한 조사다. 이 하위 작업에서는 Unity, Compile, Play, Build를 실행하지 않았고 코드·Asset·Save·Notion을 수정하지 않았다. 새 Registry 검증기와 실제 실행은 상위 작업에서 수행한다.

## 1. 가장 작은 검증 실행

현재 프로젝트에는 asmdef/asmref가 없으며 기존 Editor 감사는 `#if UNITY_EDITOR` 안의 정적 `UDT3.EditorTools.*.Execute()` 메서드다. 신규 Registry 감사도 같은 방식으로 구성하면 별도 Test Runner 패키지를 추가하지 않고 Unity가 프로젝트를 Compile한 뒤 동기 Edit Mode 감사를 한 번 실행할 수 있다.

가장 좁은 실행은 다음 형태다. 아래 메서드 이름은 실제 구현에서 정할 기술 진입점 후보이며 Stable Content ID가 아니다.

```powershell
$unityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe'
$isolatedProject = 'D:/CodexData/temp/UDT3-STAGE1-20261004/Project'
$newEvidenceLog = '<새 증거 폴더>/registry-validation.log'
$unityArguments = @('-batchmode', '-nographics', '-quit',
    '-projectPath', ('"' + $isolatedProject + '"'),
    '-executeMethod', 'UDT3.EditorTools.RegistryValidationAudit.Execute',
    '-logFile', ('"' + $newEvidenceLog + '"'))
$registryProcess = Start-Process -FilePath $unityEditor -ArgumentList $unityArguments -WindowStyle Hidden -PassThru
```

신규 감사의 첫 검사는 `RoutineDialogueAudit.RequireIsolated()` 재사용과 `!EditorApplication.isPlayingOrWillChangePlaymode` 확인이다. 읽기 전용 검증에는 Scene 전환, Play Mode, 디스크 저장, 종료 콜백 또는 PNG 촬영이 필요하지 않다. `-quit`은 동기 Execute 반환 후 종료한다. 오류는 예외로 전파하여 Unity 종료 코드와 감사 FAIL로 확인한다.

감사 코드에서 파일로 남길 결과가 있으면 명령행으로 전달한 외부 증거 폴더에만 작성한다. `AssetDatabase.SaveAssets()`, Asset 생성, Data 수정, Scene 저장, `RunStateFileStore.TrySave()` 또는 Owner Save 복원은 호출하지 않는다.

## 2. 재사용할 runner 부분과 재사용하지 않을 부분

기준 파일은 `Tools/Run-CombatT01Audit.ps1`이다. 현재 이 runner의 `foundation`은 `MemoryCombatRuleAudit.Execute()`를 호출하며 기억 보유 검사와 전투 계산까지 포함한다. **W1의 최소 실행은 Combat 전체 감사를 호출하지 않고 신규 Registry Execute만 호출하는 별도 좁은 runner다.** 이 runner에서 다음 보호 절차는 그대로 재사용할 수 있다.

- 원본·격리 프로젝트의 절대 경로가 겹치지 않는지 확인한다.
- `D:/CodexData/temp/UDT3-STAGE1-20261004/Project`의 기존 company/product가 `UDT3_AutomatedAudit/C02ResponsibilityConfirm`인지 확인한다.
- 격리 `Temp/UnityLockfile`과 해당 경로의 Unity.exe 소유 프로세스가 없을 때만 복사한다. 잠금 파일은 제거하지 않는다.
- 원본 `Assets`, `Packages`, `ProjectSettings`만 격리에 복사한다. Library/Temp/Logs/Owner Save/Tools 전체는 복사하지 않는다.
- 복사 후 격리 ProjectSettings의 company/product를 위 전용 값으로 되돌리고 정확히 하나씩 존재하는지 검증한다. 원본 ProjectSettings는 쓰지 않는다.
- 새 증거 폴더를 사용하고 기존 로그를 덮어쓰지 않는다. 실행 전후 Owner 저장 파일 집합·SHA-256·수정 시각을 비교한다.
- `Start-Process -WindowStyle Hidden`을 사용한다. 타임아웃에는 이번 runner가 시작한 PID만 종료한다.
- 종료 코드, 실제 Compile 오류·경고, 감사 PASS/FAIL, 결과 JSON의 상태를 각각 확인한다.

기존 runner가 사용하는 `Copy-Item -Recurse -Force`는 기존 격리 폴더에 파일을 덮어쓰는 복사이며 mirror 삭제가 아니다. 따라서 복사 후 원본 세 폴더와 격리 세 폴더의 파일 집합 및 해시를 확인해야 한다. 예상하지 않은 격리의 추가 파일이 있으면 묵인하거나 자동 삭제하지 말고 해당 감사 실행을 중단하여 원인을 확인한다. 현재 읽기 점검에서는 이런 추가 파일이 없었다.

## 3. 이번 조사에서 실제 확인한 보호 상태

| 항목 | 읽기 전용 확인 결과 |
|---|---|
| Unity 실행 파일 | `D:/unity/6000.6.0f1/Editor/Unity.exe` 존재 |
| 격리 프로젝트 | 위 고정 경로 존재, company/product 정확히 일치 |
| 격리 잠금 | `Temp/UnityLockfile` 없음 |
| 실행 중 Unity | 원본 프로젝트 Editor가 열려 있음. 격리 프로젝트를 사용하는 Unity 프로세스는 발견되지 않음 |
| 원본/격리 비교 | Assets/Packages/ProjectSettings 각각의 전체 파일 집합은 970개로 동일. company/product 때문에 의도적으로 다른 `ProjectSettings/ProjectSettings.asset`을 제외한 969개 모두 SHA-256 일치. 누락·변경·격리 추가 파일 0 |
| 기존 보호 snapshot | `Phase8Backups/20261006_005751_before_runtime/source-and-save.zip`과 manifest 존재. 기존 기록은 전체 1001개·382,390,457바이트·원본/ZIP 해시 일치 |
| 기존 snapshot 재대조 | manifest 중 `project/`와 `owner-save/`에 속한 기존 985개 모두 현재 SHA-256 일치. 변경·누락 0. Owner 저장 13개 포함 |

위 재대조는 조사 시점의 기존 파일에 대한 검사다. 이후 신규 Registry 파일이 생기는 것은 예상 변경이며, 전체 신규 파일 집합은 실행 전후 새 source manifest로 기록해야 한다. 기존 snapshot의 Phase8 외 Tools 제외 범위 때문에 최근 모든 테스트 자료가 ZIP에 포함됐다고 주장할 수 없다.

Owner 저장 경로는 원본 PlayerSettings의 company/product에서 계산해야 한다. 현재 실제 경로는 `C:/Users/미디어사역자/AppData/LocalLow/DefaultCompany/UDT3/UDT3_DebugSave`다. `RunStateFileStore.GetDebugSavePath()`는 해당 폴더의 `u2_debug_slot0.json`만 가리키므로, 외부 runner에서는 이 기본 슬롯 외 `life_slot0.json`, NPC 슬롯 등 전체 `.json/.json.bak/.json.tmp` 집합도 보호한다. 신규/삭제 파일과 수정 시각도 비교한다.

원본 Editor가 열려 있다는 사실만으로 실행을 막을 필요는 없다. 격리 프로젝트만 사용하고 Owner가 동시에 원본 Play 저장을 하지 않는 정적 구간에 검증하는 것이 적절하다. 실행 중 Owner 저장이 변하면 즉시 보존하고 원인을 확인해야 하며 snapshot을 자동 복원하여 최신 사용자 저장을 덮어쓰면 안 된다.

## 4. 검증기 PASS와 현행 데이터 준비 상태를 분리

새 도구 자체의 정상 동작은 현재 Data가 새 정본과 일치한다는 뜻이 아니다. 현재 C02에 `JOB_INVENTOR` 등 새 정본 기준 오류가 남아 있을 수 있으므로 결과는 최소한 다음을 분리한다.

| 판정 | 필요한 의미 |
|---|---|
| `VALIDATOR_SELF_AUDIT=PASS` | 정상 참조·오류 참조·Tombstone·미승인 후보를 정확히 구분하고 읽기 전용 검사 및 보고가 정상 동작 |
| `CURRENT_DATA=PREPARED/DRY_RUN` | 현재 실제 Catalog의 오류를 누락 없이 노출했으며 본편 Import/Registry v6 최종 LOCK 완료로 주장하지 않음 |
| `CURRENT_DATA=PASS` | 실제 current 참조 오류 0과 필요한 승인·의미 호환 조건 충족. W1에서 오류가 남으면 이 상태를 기록하지 않음 |

실제 현행 Catalog 전체를 읽어야 한다. C02를 제외하거나 `JOB_INVENTOR`를 Active로 유지하거나 Alchemist Alias로 바꾸어 PASS를 만드는 방식은 사용할 수 없다. Historical/Tombstone Registry에 옛 ID가 남아 있는 것과 current 콘텐츠가 옛 ID를 참조하는 것은 서로 다른 판정이다.

예상 콘텐츠 오류는 구조화 결과에 실제 severity=Error로 남긴다. 알려진 dry-run 오류 보고를 테스트 실패와 구분하기 위해 stdout는 감사 통과 및 current readiness를 명시할 수 있지만, content error 수를 0으로 기록하거나 `LogError`를 일반 PASS로 치환해 감추면 안 된다. 최종 설명에는 감사 실패/컴파일 실패/의도된 dry-run 진단을 나눠 적는다.

## 5. 의미 있는 최소 감사 사례

아래는 실행 전 설계할 감사 항목이며 아직 통과 수치가 아니다. 테스트 fixture ID는 fixture 전용으로 명시하고 영구 Registry에 등록하지 않는다.

1. 승인된 정상 ID 및 예상 타입 참조는 통과한다.
2. 동일 ID 중복과 Prefix/타입 불일치는 거부한다.
3. Unknown ID와 아직 승인되지 않은 Candidate를 구분한다.
4. Tombstone의 보존 자체는 허용하고 current graph 참조는 오류로 보고한다.
5. `JOB_INVENTOR`에 `JOB_ALCHEMIST` Alias를 만들지 않는다.
6. deprecated C02 B EI/C JP 참조는 숨기지 않는다.
7. Branch slot을 UI 표시 순서로 재할당하지 않는다.
8. 서로 다른 ID의 의미 충돌을 미확인 승인으로 승격하지 않는다.
9. StyleAxis와 Side의 불가능 조합을 보고한다.
10. 같은 입력의 결과를 결정적인 순서로 출력한다.
11. 정상 및 실패 검증 후 입력 자료와 Asset·원본/격리 Save가 불변이다.
12. actual Catalog C01/C02를 모두 스캔하고 fixture 검사 결과와 따로 보고한다.
13. Registry spec에 등장하지만 current Data가 없는 미래 C03~C20 항목은 등록/구현/검증 완료 여부를 별도 상태로 남긴다.

## 6. 완료 시 증거와 회귀 범위

최소 새 증거는 로그, Unity 종료 코드, source manifest, Owner 저장 전후 fingerprint, 구조화된 current dry-run 결과, 검증기 자체 감사 결과다. Compile 오류 0, 경고 수, 예외/FAIL 부재, 실제 PASS marker를 확인한다. 기존 로그에 Licensing 오류가 있을 수 있으므로 무차별적인 전체 문자열 `error` 검색 결과를 C# Compile 실패와 같은 뜻으로 쓰지 않는다.

Editor 검사만 추가하고 runtime/Save/Data를 바꾸지 않는 W1은 우선 이 좁은 실행을 통과시키는 것이 적절하다. 변경이 기존 공통 코드에 영향을 주거나 읽기 전용 계약에 의문이 있으면 기존 회귀를 한 번 실행한다. 그때 생활 회귀의 가장 완전한 동기 진입점은 `UDT3.EditorTools.LifeCompletionCompositeAudit.Execute`다. 이미 기존 Core/Life 하위 검사를 한 번 호출하므로 같은 하위 suite를 겹쳐 실행하지 않는다. 독립 전투 계산은 필요할 때 `Run-CombatT01Audit.ps1 -Phase foundation`으로 실행하며, W1 자체의 증거와 따로 기록한다.

W1은 화면이 없는 도구 단계이므로 Owner에게 반복 Play를 요구할 필요가 없다. 새 C01/C02와 생활 흐름을 연결한 첫 통합 단계에서 Owner 플레이를 준비한다.

## 읽은 주요 근거

- `Tools/Run-CombatT01Audit.ps1`
- `Tools/Run-PlanFoundationAudit.ps1`
- `Assets/_UDT3/Scripts/Editor/RoutineDialogueAudit.cs`
- `Assets/_UDT3/Scripts/Editor/LifeCompletionCompositeAudit.cs`
- `Assets/_UDT3/Scripts/Editor/MemoryCombatRuleAudit.cs`
- `Assets/_UDT3/Scripts/Editor/MemoryCollectionAudit.cs`
- `Assets/_UDT3/Scripts/Runtime/RunStateFileStore.cs`
- `Tools/Phase8Intake_20261006/PROTECTION-SNAPSHOT.json`
- `Phase8Backups/20261006_005751_before_runtime/manifest.json`
- `Tools/WorkflowPlanning_20261006/TEST-BASELINE-REVIEW.md`
- `Tools/Phase8Intake_20261006/REGISTRY-DRY-RUN.json`

