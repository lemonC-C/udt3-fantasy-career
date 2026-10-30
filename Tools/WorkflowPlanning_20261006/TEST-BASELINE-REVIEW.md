# 실제 테스트 기준선 검토 — 2026-10-06

대상: `D:/unity/project/UDT3/UDT3`, Unity 6000.6.0f1, Save14. 이번 작업은 파일/Notion 읽기와 기존 로그·파일 해시 대조뿐이다. Unity/Compile/Build를 새로 실행하지 않았고 코드·Asset·Save·Notion을 수정하지 않았다.

## 검증된 범위

| 실제 최종 산출물 | 확인된 수치와 의미 | 확장해서 주장하면 안 되는 범위 |
|---|---|---|
| [생활 요약](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/verification-summary.json) | 최종 Unity 4실행, Play 110화면, 재실행10회, 저장 실패 주입 후 재시도8회, 통합11단위. Save14 | Phase7 전체 Core 반영, 686원고 전부 실행, 자연 관계 성장, 모바일 실기기 |
| [생활 통합 로그](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/final-foundation-02/life-completion-composite.log) | 수업12종/24복원, 판매자2명·책2종/17복원, 구매 마지막 슬롯/Core 전환·중복/잔액 보호, Save13→14, Micro17경로/139복원. 기존 회귀 체인은1회 호출 | C02 최신 책임/방법/결과 완성. 로그 자체가 `C02Style:0`, `C02Completed:False`, `C02:NOT_SCHEDULED`를 명시 |
| 같은 생활 통합 로그의 NPC 회귀 | 자동73장면/566복원/104반달; Stage1 Routine63·Entry36·Memory90복원; 업무도입12명/204복원; 첫방문13명/39경로/454복원 | 실제 업무·비/정리 등의 세계 상황 자동 생성, Familiarity/Trust 자연 획득 계약 |
| [Micro Play](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/micro-play-01/stage1-micro-play.log) | 새3상황,12화면,재실행3,저장 재시도3,달력 복귀3 | 일반 세계가 해당 상황을 자동으로 만드는 기능 |
| [구매 Play](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/purchase-play-04/purchase-play.log) | 가로2크기,20화면,재실행4,저장 재시도2; 책→수련2종→수업2회→달력; 클릭/터치 누출 차단 | 모바일 물리 터치/설치/성능 |
| [NPC 자동 Play](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/npc-auto-play-01/npc-auto-play.log) | 13NPC,일반13+Micro13,78화면,재실행3,저장 재시도3,달력 복귀13; Pause/Focus2회와 남은 release 방지 | NPC13 전체 관계 성장/전체 승인 장면 실행 |
| [최초 T01 요약](D:/unity/project/UDT3/UDT3/Tools/CombatT01_20261004/verification-summary.json) | 당시 계산34,994조건/108공식/21벡터/832독립 기대값 대결/1,028seed,26화면,5결과×2,46턴. 최종은 foundation-02/play-04 | 이 수치가 최신 UI 전수 기준선이라는 주장; c1~c8을 영구 콘텐츠 ID로 등록 |
| [최신 기억/계산 로그](D:/unity/project/UDT3/UDT3/Tools/MemoryFoundation_20261005/foundation-01/combat-t01-foundation.log) | 기억 보유41조건/21합계5분배/같은 요청20회,최초 Imprint 불변,카드 중복·한 장면1장·회차 분리. 전투35,120조건/108공식/832대결/1,028seed도 PASS | 보유함 디스크 저장/복구, 실제 장면의 자격 증명, 본편 카드 지급/편성/Deepening/메타 도감 |
| [최신 전투 UI 로그](D:/unity/project/UDT3/UDT3/Tools/CombatBadge_20261005/play-01/combat-t01-play.log) | 1100×799/800×480,44화면,8장×2 호버,도입/이미지/기록,5결과×2,46턴,확정/홀드/재시작. Save14/저장 불변 | 모바일 호버 대체 동작,본편 조우/보상/전투 중 저장 |

달력120반달/480활동/1225-03~1230-02,능력10~100,활동8모드/33카드,기존 C01 7결과와 C02 4책임 checkpoint는 생활 기준선에서 검증됐다. 현재 일정은 C01 한 개(Y1_M05_H2)이며 120반달 검사 통과가 Core20 World Calendar 구현을 뜻하지 않는다.

## 이번 읽기 검토에서 재확인한 무결성

- 생활 최종4로그와 최초 T01 최종2로그의 SHA-256은 각 `verification-summary.json` 기록과 모두 일치한다. 8개 최종 실행(생활4,최초 T01 2,최신 UI1,기억기반1)의 exit-code는 전부0이고 `error CS`/`warning CS`는0이다. 일반 Licensing error와 의도된 실패 주입/진단 로그는 존재하므로 전체 로그의 모든 Error/Warning이0이라고 쓰지 않는다.
- 실제 PNG 수는 생활12+20+78=110, 최초 T01=26, 최신 Badge=44다. 이 실행들의 수를 합쳐 새로운 전체 통합 QA 회수로 기록하지 않는다.
- [생활 소스 대장](D:/unity/project/UDT3/UDT3/Tools/LifeCompletion_20261004/verified-source-manifest.json): 현재 파일835/835 해시 일치.
- [최신 기억 기반 소스 대장](D:/unity/project/UDT3/UDT3/Tools/MemoryFoundation_20261005/verified-source-manifest.json): 현재 파일898/898 해시 일치.
- [Badge 소스 대장](D:/unity/project/UDT3/UDT3/Tools/CombatBadge_20261005/verified-source-manifest.json):856개 중 현재와1개 차이. `Assets/_UDT3/Scripts/Editor/MemoryCombatRuleAudit.cs`가 이후 `MemoryCollectionAudit.Execute()` 호출을 추가했으며 최신 기억 기반 검증에 포함된다. Badge Play 화면과 기억 기반 계산은 별도 실행의 증거다.

## Notion과 최신 Phase7의 경계

직접 fetch한 [생활 보고](https://app.notion.com/p/3ef5072731a78159966fe9aa69599c61)는 Owner가 생활 두 메뉴를 확인한 기록과 Save14/110화면을 보존한다. 사용자 확인에 별도 로그는 없으며 모바일 확인으로 확대할 수 없다. 이 문서의 당시8직업/HOLD 문구는 최신 Phase7의10직업 승인 사실과 구분해야 한다.

직접 fetch한 [T01 부모](https://app.notion.com/p/3ef5072731a781c9b7d2ccef179ebbb4)는40화면을 적고 있으나, 연결된 [최신 UI 자식](https://app.notion.com/p/3ef5072731a78197a816f6b5841def27) 상단은2026-10-05 Badge44화면을 명시하며 실제 로컬44PNG/로그와 맞는다. 부모 요약의40을 최신 수치로 복사하지 않는다. fetch 응답에 truncation/unknown-block 표시가 없었고 Notion verification은 unverified다. 저장된 최신 순서와 실제 로그를 함께 근거로 사용한다.

[Phase8 identity](D:/unity/project/UDT3/UDT3/Tools/Phase8Intake_20261006/IDENTITY-AUDIT.md), [Registry dry-run](D:/unity/project/UDT3/UDT3/Tools/Phase8Intake_20261006/REGISTRY-DRY-RUN.md), [dry-run JSON](D:/unity/project/UDT3/UDT3/Tools/Phase8Intake_20261006/REGISTRY-DRY-RUN.json)은 **정적 조사**다. 검사392파일,exact ID107개,Tombstone15,미승인 후보12,의미 충돌14,미확인 exact ID3개다. JSON에 compileRun/unityPlayRun/migrationRun=false가 명시됐다. Basic37/Deep12의49개 원문 집계는 실제 Core242경로,Finale100조합,10,000seed QA 통과 증거가 아니다.

## 재사용 가능한 회귀 실행점

현재 [Combat runner](D:/unity/project/UDT3/UDT3/Tools/Run-CombatT01Audit.ps1)는 아래 명령을 지원한다. **이번 검토에서는 실행하지 않았다.** 증거 폴더는 매번 새 경로여야 한다.

```powershell
powershell -NoProfile -File 'D:/unity/project/UDT3/UDT3/Tools/Run-CombatT01Audit.ps1' -Phase foundation -EvidenceDirectory 'D:/CodexData/temp/UDT3-WorkflowRegression-new/foundation'
powershell -NoProfile -File 'D:/unity/project/UDT3/UDT3/Tools/Run-CombatT01Audit.ps1' -Phase play -EvidenceDirectory 'D:/CodexData/temp/UDT3-WorkflowRegression-new/play'
```

이 runner는 정확한 격리 경로 `D:/CodexData/temp/UDT3-STAGE1-20261004/Project`만 허용한다. 그 경로와 Unity executable은 이번 읽기 점검 시 존재했다. 실행 시 원본 Assets/Packages/ProjectSettings를 복사하고 company/product를 `UDT3_AutomatedAudit/C02ResponsibilityConfirm`으로 바꾼다. 잠금/프로세스·새 로그 경로·Owner 저장 해시/수정시각·exit0/PASS를 검사하며 잠금을 삭제하지 않는다. foundation은 현재 `MemoryCollectionAudit`도 호출한다. 현재 RuleAudit에는 Save14 요구 assert가 있으므로 향후 실제 Save15 변경에서는 해당 검증 계약도 변경 범위에 넣어야 한다.

생활 최신11단위에는 별도 PowerShell wrapper가 발견되지 않았지만 아래 실제 Editor 진입점이 있다. 격리 프로젝트를 최신 소스로 준비한 뒤 각각 `-batchmode -projectPath <격리경로> -executeMethod <아래 메서드> -logFile <새 로그>`로 실행하는 하네스다. 렌더링 없는 통합 검사는 `-nographics -quit`, Play 검사는 그래픽 활성/자체 종료와 `-stage0Screenshots <새 절대경로>`가 필요하다.

| 범위 | 실제 메서드 |
|---|---|
| 생활11단위 전체 | `UDT3.EditorTools.LifeCompletionCompositeAudit.Execute` |
| 구매20화면 | `UDT3.EditorTools.VisitPurchasePlayAudit.Execute` |
| Stage1 Micro12화면 | `UDT3.EditorTools.Stage1MicroPlayModeAudit.Execute` |
| NPC 자동78화면 | `UDT3.EditorTools.NpcAutomaticPlayModeAudit.Execute` |

근거: [LifeCompletionCompositeAudit.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/LifeCompletionCompositeAudit.cs), [RoutineDialogueAudit.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/RoutineDialogueAudit.cs), [MemoryCombatRuleAudit.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/MemoryCombatRuleAudit.cs). 모든 위 생활 진입점은 격리 company/product와 batch mode를 요구한다. Composite가 기존 중첩 회귀를1회 호출하므로 개별 하위 suite를 다시 무조건 중복 실행하지 않는다. 원본 프로젝트에서 메서드를 직접 실행하지 않는다.

기존 [Plan Play runner](D:/unity/project/UDT3/UDT3/Tools/Run-PlanPlayTestAudit.ps1)의 `-IncludePresentationAudit`는 일정/자원/저장/Core/성장 회귀와 Plan/Calendar/Resume/Schedule/Presentation Play를 지원한다. 최신 구매/Micro/NPC/수업 통합11단위를 대신하는 wrapper는 아니다. [Plan foundation runner](D:/unity/project/UDT3/UDT3/Tools/Run-PlanFoundationAudit.ps1)는 더 좁은 옛 Plan/Core 기준선이다.

## PC·모바일 빈칸과 첫 구현 단위

PC에서는 Unity Editor Play,1100×799/800×480,실제 입력 큐/가상 마우스 호버·홀드·포커스 복귀·안전영역8조합까지 증거가 있다. PC standalone 패키지,Android/iOS build/install,물리 터치·노치·앱 suspend/resume·성능은 위 산출물로 검증되지 않았다. 전투 카드8장 읽기가 호버에 의존하는 현재 표시의 모바일 터치 접근은 별도 수용 조건이 필요하다.

**첫 안전한 구현 단위: 승인 exact ID에 대한 Registry 분류/참조 Validator와 Schema2 장소 fallback을 작은 독립 단계로 준비한다.** 카드 지급이나 Core 책임을 먼저 고치면 승인 ID·과거 저장 의미를 섞을 수 있다. 이미 [보호 snapshot 기록](D:/unity/project/UDT3/UDT3/Tools/Phase8Intake_20261006/PROTECTION-SNAPSHOT.json)에1001파일/382,390,457원본 바이트·해시 일치 archive가 남아 있으며 ZIP도 존재한다. 실행 전 그 시점 이후 차이를 확인한다. 이 snapshot은 Phase8 외 Tools 테스트 산출물을 제외하므로 로그·소스 대장은 따로 보존한다.

Registry 작업은 미승인12후보·미확인3ID를 확정하지 않고,JOB_INVENTOR를 Tombstone으로 보존하며 Alchemist alias를 만들지 않아야 한다. 현재 C02 참조가 Deprecated이므로 Data를 그대로 두는 Registry 단계의 current-reference Error0는 성립하지 않는다. 오류 대장을 공개하고 C01/C02의 의미/과거 이력 대응을 해소하는 다음 데이터 단계와 완료 조건을 연결해야 한다. 검사 대상에서 C02를 제외하거나 옛ID를 Active로 바꾸어 PASS를 만들지 않는다. Save14 유지 상태의 Registry/Schema 검증 후 C01 의미 연결→C02 완성→각 Core 단위→실제 Save migration→Calendar/Finale→전체 QA 순서가 증거와 맞는다.
